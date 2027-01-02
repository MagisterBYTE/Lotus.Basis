using System;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Lotus.Maths.Extensions;

namespace Lotus.Maths
{
    /** \addtogroup MathGeometry3D
	*@{*/
    /// <summary>
    /// Структура плоскости в трехмерном пространстве.
    /// </summary>
    /// <typeparam name="TNumber">Числовой тип компонент плоскости.</typeparam>
    /// <remarks>
    /// Неизменяемая обобщенная реализация плоскости на базе Generic Math, заданной уравнением
    /// <c>Normal · p + Distance = 0</c> (совпадает с <see cref="System.Numerics.Plane"/> и <c>UnityEngine.Plane</c>).
    /// Положительное полупространство находится со стороны нормали.
    /// Внутренние вычисления выполняются с повышенной точностью (<see cref="double"/>).
    /// </remarks>
    [Serializable]
    [StructLayout(LayoutKind.Sequential)]
    public readonly struct Plane3<TNumber> : IEquatable<Plane3<TNumber>>, ISpanFormattable
        where TNumber : unmanaged, INumber<TNumber>
    {
        #region Const
        /// <summary>
        /// Плоскость XZ, проходящая через начало координат (нормаль (0, 1, 0)).
        /// </summary>
        public static readonly Plane3<TNumber> XZ = new(Vector3<TNumber>.Up, TNumber.Zero);

        /// <summary>
        /// Плоскость ZY, проходящая через начало координат (нормаль (1, 0, 0)).
        /// </summary>
        public static readonly Plane3<TNumber> ZY = new(Vector3<TNumber>.Right, TNumber.Zero);

        /// <summary>
        /// Плоскость XY, проходящая через начало координат (нормаль (0, 0, 1)).
        /// </summary>
        public static readonly Plane3<TNumber> XY = new(Vector3<TNumber>.Forward, TNumber.Zero);
        #endregion

        #region Static fields
        /// <summary>
        /// Формат отображения компонент плоскости по умолчанию.
        /// </summary>
        public const string DefaultFormat = "F2";
        #endregion

        #region Static methods
        /// <summary>
        /// Создание координатной плоскости, проходящей через начало координат.
        /// </summary>
        /// <param name="planeType">Тип координатной плоскости.</param>
        /// <returns>Координатная плоскость.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Plane3<TNumber> FromDimensionPlane(TDimensionPlane planeType)
        {
            return new Plane3<TNumber>(Vector3<TNumber>.GetPerpendicularPlane(planeType), TNumber.Zero);
        }

        /// <summary>
        /// Нормализация плоскости (приведение нормали к единичной длине с масштабированием расстояния).
        /// </summary>
        /// <param name="plane">Плоскость.</param>
        /// <returns>Нормализованная плоскость или исходная плоскость, если нормаль нулевая.</returns>
        public static Plane3<TNumber> Normalize(in Plane3<TNumber> plane)
        {
            var nx = double.CreateChecked(plane.Normal.X);
            var ny = double.CreateChecked(plane.Normal.Y);
            var nz = double.CreateChecked(plane.Normal.Z);

            var sqrLength = (nx * nx) + (ny * ny) + (nz * nz);
            if (sqrLength <= XMathConstants.ZeroToleranceSqr_D)
            {
                return plane;
            }

            var invLength = 1.0 / Math.Sqrt(sqrLength);
            return new Plane3<TNumber>(
                TNumber.CreateChecked(nx * invLength),
                TNumber.CreateChecked(ny * invLength),
                TNumber.CreateChecked(nz * invLength),
                TNumber.CreateChecked(double.CreateChecked(plane.Distance) * invLength));
        }

        /// <summary>
        /// Трансформация плоскости матрицей (точки плоскости преобразуются как <c>v * M</c>).
        /// </summary>
        /// <param name="plane">Плоскость.</param>
        /// <param name="matrix">Матрица трансформации.</param>
        /// <returns>Трансформированная плоскость или исходная плоскость, если матрица вырождена.</returns>
        public static Plane3<TNumber> Transform(in Plane3<TNumber> plane, in Matrix4x4<TNumber> matrix)
        {
            if (!Matrix4x4<TNumber>.TryInvert(in matrix, out var inv))
            {
                return plane;
            }

            var a = double.CreateChecked(plane.Normal.X);
            var b = double.CreateChecked(plane.Normal.Y);
            var c = double.CreateChecked(plane.Normal.Z);
            var d = double.CreateChecked(plane.Distance);

            // Плоскость как вектор-столбец преобразуется обратной матрицей: p' = M^-1 * p.
            return new Plane3<TNumber>(
                TNumber.CreateChecked((double.CreateChecked(inv.M11) * a) + (double.CreateChecked(inv.M12) * b) + (double.CreateChecked(inv.M13) * c) + (double.CreateChecked(inv.M14) * d)),
                TNumber.CreateChecked((double.CreateChecked(inv.M21) * a) + (double.CreateChecked(inv.M22) * b) + (double.CreateChecked(inv.M23) * c) + (double.CreateChecked(inv.M24) * d)),
                TNumber.CreateChecked((double.CreateChecked(inv.M31) * a) + (double.CreateChecked(inv.M32) * b) + (double.CreateChecked(inv.M33) * c) + (double.CreateChecked(inv.M34) * d)),
                TNumber.CreateChecked((double.CreateChecked(inv.M41) * a) + (double.CreateChecked(inv.M42) * b) + (double.CreateChecked(inv.M43) * c) + (double.CreateChecked(inv.M44) * d)));
        }

        /// <summary>
        /// Аппроксимация равенства двух плоскостей.
        /// </summary>
        /// <param name="a">Первая плоскость.</param>
        /// <param name="b">Вторая плоскость.</param>
        /// <param name="epsilon">Погрешность.</param>
        /// <returns>Признак приблизительного равенства двух плоскостей.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Approximately(in Plane3<TNumber> a, in Plane3<TNumber> b, TNumber epsilon)
        {
            return Vector3<TNumber>.Approximately(in a.Normal, in b.Normal, epsilon) &&
                   TNumber.Abs(a.Distance - b.Distance) <= epsilon;
        }
        #endregion

        #region Static methods: Closest, Distance and Intersect
        /// <summary>
        /// Поиск точки пересечения прямой с плоскостью.
        /// </summary>
        /// <param name="plane">Плоскость.</param>
        /// <param name="line">Прямая.</param>
        /// <param name="point">Точка пересечения или <see cref="Vector3{TNumber}.Zero"/>.</param>
        /// <param name="distance">Параметр точки пересечения вдоль направления прямой или ноль.</param>
        /// <returns><see langword="true"/>, если прямая пересекает плоскость в одной точке; иначе <see langword="false"/>.</returns>
        public static bool TryIntersect(in Plane3<TNumber> plane, in Line3<TNumber> line, out Vector3<TNumber> point, out TNumber distance)
        {
            var denom = double.CreateChecked(Vector3<TNumber>.Dot(in plane.Normal, in line.Direction));
            var scale = Math.Sqrt(double.CreateChecked(plane.Normal.SqrLength) * double.CreateChecked(line.Direction.SqrLength));
            if (Math.Abs(denom) <= XMathConstants.ZeroTolerance_D * scale)
            {
                point = Vector3<TNumber>.Zero;
                distance = TNumber.Zero;
                return false;
            }

            var t = -plane.ComputeDotCoordinate(in line.Position) / denom;
            distance = TNumber.CreateChecked(t);
            point = new Vector3<TNumber>(
                TNumber.CreateChecked(double.CreateChecked(line.Position.X) + (double.CreateChecked(line.Direction.X) * t)),
                TNumber.CreateChecked(double.CreateChecked(line.Position.Y) + (double.CreateChecked(line.Direction.Y) * t)),
                TNumber.CreateChecked(double.CreateChecked(line.Position.Z) + (double.CreateChecked(line.Direction.Z) * t)));
            return true;
        }

        /// <summary>
        /// Поиск прямой пересечения двух плоскостей.
        /// </summary>
        /// <param name="plane">Первая плоскость.</param>
        /// <param name="other">Вторая плоскость.</param>
        /// <param name="line">Прямая пересечения (направление — векторное произведение нормалей) или <see cref="Line3{TNumber}.XAxis"/>.</param>
        /// <returns><see langword="true"/>, если плоскости пересекаются по прямой; <see langword="false"/>, если они параллельны или совпадают.</returns>
        public static bool TryIntersect(in Plane3<TNumber> plane, in Plane3<TNumber> other, out Line3<TNumber> line)
        {
            var n1x = double.CreateChecked(plane.Normal.X);
            var n1y = double.CreateChecked(plane.Normal.Y);
            var n1z = double.CreateChecked(plane.Normal.Z);

            var n2x = double.CreateChecked(other.Normal.X);
            var n2y = double.CreateChecked(other.Normal.Y);
            var n2z = double.CreateChecked(other.Normal.Z);

            var dx = (n1y * n2z) - (n1z * n2y);
            var dy = (n1z * n2x) - (n1x * n2z);
            var dz = (n1x * n2y) - (n1y * n2x);

            var dirSqr = (dx * dx) + (dy * dy) + (dz * dz);
            var n1Sqr = (n1x * n1x) + (n1y * n1y) + (n1z * n1z);
            var n2Sqr = (n2x * n2x) + (n2y * n2y) + (n2z * n2z);
            if (dirSqr <= XMathConstants.ZeroToleranceSqr_D * n1Sqr * n2Sqr)
            {
                line = Line3<TNumber>.XAxis;
                return false;
            }

            // Для плоскостей n·x = h точка пересечения: (h1 * (n2 × dir) + h2 * (dir × n1)) / |dir|².
            var h1 = -double.CreateChecked(plane.Distance);
            var h2 = -double.CreateChecked(other.Distance);

            var px = ((h1 * ((n2y * dz) - (n2z * dy))) + (h2 * ((dy * n1z) - (dz * n1y)))) / dirSqr;
            var py = ((h1 * ((n2z * dx) - (n2x * dz))) + (h2 * ((dz * n1x) - (dx * n1z)))) / dirSqr;
            var pz = ((h1 * ((n2x * dy) - (n2y * dx))) + (h2 * ((dx * n1y) - (dy * n1x)))) / dirSqr;

            line = new Line3<TNumber>(
                new Vector3<TNumber>(TNumber.CreateChecked(px), TNumber.CreateChecked(py), TNumber.CreateChecked(pz)),
                new Vector3<TNumber>(TNumber.CreateChecked(dx), TNumber.CreateChecked(dy), TNumber.CreateChecked(dz)));
            return true;
        }
        #endregion

        #region Fields
        /// <summary>
        /// Вектор нормали плоскости (компоненты A, B, C уравнения плоскости).
        /// </summary>
        public readonly Vector3<TNumber> Normal;

        /// <summary>
        /// Свободный член уравнения плоскости (компонента D).
        /// </summary>
        /// <remarks>
        /// Для нормализованной плоскости — знаковое расстояние от начала координат до плоскости, взятое с обратным знаком.
        /// </remarks>
        public readonly TNumber Distance;
        #endregion

        #region Properties
        /// <summary>
        /// Признак корректности плоскости (вектор нормали не является нулевым).
        /// </summary>
        public bool IsValid
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => !Normal.SqrLength.IsZeroWithToleranceSqr();
        }

        /// <summary>
        /// Ближайшая к началу координат точка плоскости.
        /// </summary>
        public Vector3<TNumber> Origin
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => ClosestPoint(Vector3<TNumber>.Zero);
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует плоскость компонентами уравнения <c>A·x + B·y + C·z + D = 0</c>.
        /// </summary>
        /// <param name="a">Компонента X нормали.</param>
        /// <param name="b">Компонента Y нормали.</param>
        /// <param name="c">Компонента Z нормали.</param>
        /// <param name="d">Свободный член уравнения.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Plane3(TNumber a, TNumber b, TNumber c, TNumber d)
        {
            Normal = new Vector3<TNumber>(a, b, c);
            Distance = d;
        }

        /// <summary>
        /// Конструктор инициализирует плоскость вектором нормали и свободным членом уравнения.
        /// </summary>
        /// <param name="normal">Вектор нормали.</param>
        /// <param name="distance">Свободный член уравнения.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Plane3(Vector3<TNumber> normal, TNumber distance)
        {
            Normal = normal;
            Distance = distance;
        }

        /// <summary>
        /// Конструктор инициализирует плоскость точкой, принадлежащей плоскости, и вектором нормали.
        /// </summary>
        /// <param name="point">Точка, принадлежащая плоскости.</param>
        /// <param name="normal">Вектор нормали.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Plane3(in Vector3<TNumber> point, in Vector3<TNumber> normal)
        {
            Normal = normal;
            Distance = -Vector3<TNumber>.Dot(in normal, in point);
        }

        /// <summary>
        /// Конструктор инициализирует плоскость тремя точками с нормализацией нормали.
        /// </summary>
        /// <remarks>
        /// Нормаль направлена так, что обход <paramref name="p1"/> → <paramref name="p2"/> → <paramref name="p3"/>
        /// виден против часовой стрелки со стороны нормали (правило правой руки).
        /// </remarks>
        /// <param name="p1">Первая точка.</param>
        /// <param name="p2">Вторая точка.</param>
        /// <param name="p3">Третья точка.</param>
        public Plane3(in Vector3<TNumber> p1, in Vector3<TNumber> p2, in Vector3<TNumber> p3)
        {
            var normal = Vector3<TNumber>.Cross(p2 - p1, p3 - p1).Normalized;
            Normal = normal;
            Distance = -Vector3<TNumber>.Dot(in normal, in p1);
        }

        /// <summary>
        /// Конструктор инициализирует плоскость из диапазона четырех компонент (A, B, C, D).
        /// </summary>
        /// <param name="values">Диапазон компонент.</param>
        /// <exception cref="ArgumentException">Диапазон содержит менее 4 элементов.</exception>
        public Plane3(ReadOnlySpan<TNumber> values)
        {
            if (values.Length < 4)
            {
                throw new ArgumentException($"The span length <{values.Length}> must be at least <4>.", nameof(values));
            }

            Normal = new Vector3<TNumber>(values[0], values[1], values[2]);
            Distance = values[3];
        }
        #endregion

        #region System methods
        /// <summary>
        /// Проверяет, равен ли текущий объект другому объекту того же типа.
        /// </summary>
        /// <param name="obj">Объект для сравнения.</param>
        /// <returns>Признак равенства объектов.</returns>
        public override bool Equals(object? obj)
        {
            return obj is Plane3<TNumber> plane && Equals(plane);
        }

        /// <summary>
        /// Проверка равенства плоскостей по значению.
        /// </summary>
        /// <param name="other">Плоскость для сравнения.</param>
        /// <returns>Признак равенства плоскостей.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(Plane3<TNumber> other)
        {
            return Normal == other.Normal && Distance == other.Distance;
        }

        /// <summary>
        /// Получение хеш-кода плоскости.
        /// </summary>
        /// <returns>Хеш-код плоскости.</returns>
        public override int GetHashCode()
        {
            return HashCode.Combine(Normal, Distance);
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Текстовое представление плоскости.</returns>
        public override string ToString()
        {
            return ToString(DefaultFormat, CultureInfo.CurrentCulture);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с указанным форматом компонент.
        /// </summary>
        /// <param name="format">Формат компонент.</param>
        /// <returns>Текстовое представление плоскости.</returns>
        public string ToString(string? format)
        {
            return ToString(format, CultureInfo.CurrentCulture);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с учетом формата и провайдера культуры.
        /// </summary>
        /// <param name="format">Формат компонент.</param>
        /// <param name="formatProvider">Провайдер культуры.</param>
        /// <returns>Текстовое представление плоскости.</returns>
        public string ToString(string? format, IFormatProvider? formatProvider)
        {
            var fmt = string.IsNullOrEmpty(format) ? DefaultFormat : format;
            return string.Create(formatProvider,
                $"A = {Normal.X.ToString(fmt, formatProvider)}; B = {Normal.Y.ToString(fmt, formatProvider)}; " +
                $"C = {Normal.Z.ToString(fmt, formatProvider)}; D = {Distance.ToString(fmt, formatProvider)}");
        }

        /// <summary>
        /// Форматирование плоскости в буфер символов.
        /// </summary>
        /// <param name="destination">Буфер символов.</param>
        /// <param name="charsWritten">Количество записанных символов.</param>
        /// <param name="format">Формат компонент.</param>
        /// <param name="provider">Провайдер культуры.</param>
        /// <returns>Признак успешности форматирования.</returns>
        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        {
            var fmt = format.IsEmpty ? DefaultFormat : format.ToString();
            return destination.TryWrite(provider,
                $"A = {Normal.X.ToString(fmt, provider)}; B = {Normal.Y.ToString(fmt, provider)}; " +
                $"C = {Normal.Z.ToString(fmt, provider)}; D = {Distance.ToString(fmt, provider)}",
                out charsWritten);
        }
        #endregion

        #region Operators
        /// <summary>
        /// Сравнение плоскостей на равенство.
        /// </summary>
        /// <param name="left">Первая плоскость.</param>
        /// <param name="right">Вторая плоскость.</param>
        /// <returns>Признак равенства плоскостей.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator ==(Plane3<TNumber> left, Plane3<TNumber> right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Сравнение плоскостей на неравенство.
        /// </summary>
        /// <param name="left">Первая плоскость.</param>
        /// <param name="right">Вторая плоскость.</param>
        /// <returns>Признак неравенства плоскостей.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator !=(Plane3<TNumber> left, Plane3<TNumber> right)
        {
            return !left.Equals(right);
        }

        /// <summary>
        /// Плоскость с противоположной ориентацией (та же плоскость, полупространства меняются местами).
        /// </summary>
        /// <param name="plane">Плоскость.</param>
        /// <returns>Плоскость с противоположной нормалью.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Plane3<TNumber> operator -(Plane3<TNumber> plane)
        {
            return new Plane3<TNumber>(-plane.Normal, -plane.Distance);
        }
        #endregion

        #region Operators conversion
        /// <summary>
        /// Неявное преобразование в <see cref="System.Numerics.Plane"/>.
        /// </summary>
        /// <param name="plane">Плоскость.</param>
        /// <returns>Плоскость <see cref="System.Numerics.Plane"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator System.Numerics.Plane(Plane3<TNumber> plane)
        {
            return new System.Numerics.Plane(
                float.CreateChecked(plane.Normal.X),
                float.CreateChecked(plane.Normal.Y),
                float.CreateChecked(plane.Normal.Z),
                float.CreateChecked(plane.Distance));
        }

        /// <summary>
        /// Явное преобразование из <see cref="System.Numerics.Plane"/>.
        /// </summary>
        /// <param name="plane">Плоскость <see cref="System.Numerics.Plane"/>.</param>
        /// <returns>Плоскость <see cref="Plane3{TNumber}"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static explicit operator Plane3<TNumber>(System.Numerics.Plane plane)
        {
            return new Plane3<TNumber>(
                TNumber.CreateChecked(plane.Normal.X),
                TNumber.CreateChecked(plane.Normal.Y),
                TNumber.CreateChecked(plane.Normal.Z),
                TNumber.CreateChecked(plane.D));
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Неявное преобразование в <see cref="UnityEngine.Plane"/>.
        /// </summary>
        /// <param name="plane">Плоскость.</param>
        /// <returns>Плоскость <see cref="UnityEngine.Plane"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator UnityEngine.Plane(Plane3<TNumber> plane)
        {
            return new UnityEngine.Plane(plane.Normal, float.CreateChecked(plane.Distance));
        }

        /// <summary>
        /// Явное преобразование из <see cref="UnityEngine.Plane"/>.
        /// </summary>
        /// <param name="plane">Плоскость <see cref="UnityEngine.Plane"/>.</param>
        /// <returns>Плоскость <see cref="Plane3{TNumber}"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static explicit operator Plane3<TNumber>(UnityEngine.Plane plane)
        {
            return new Plane3<TNumber>((Vector3<TNumber>)plane.normal, TNumber.CreateChecked(plane.distance));
        }
#endif
        #endregion

        #region Indexer
        /// <summary>
        /// Доступ к компонентам уравнения плоскости по индексу (0 — A, 1 — B, 2 — C, 3 — D).
        /// </summary>
        /// <param name="index">Индекс компоненты.</param>
        /// <returns>Компонента уравнения плоскости.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Индекс вне диапазона [0..3].</exception>
        public TNumber this[int index]
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => index switch
            {
                0 => Normal.X,
                1 => Normal.Y,
                2 => Normal.Z,
                3 => Distance,
                _ => throw new ArgumentOutOfRangeException(nameof(index), $"The component index <{index}> must be in range [0..3].")
            };
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Возвращает плоскость с нормализованным вектором нормали.
        /// </summary>
        /// <returns>Нормализованная плоскость.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Plane3<TNumber> Normalized() => Normalize(in this);

        /// <summary>
        /// Вычисление значения уравнения плоскости для точки (<c>Normal · point + Distance</c>).
        /// </summary>
        /// <remarks>
        /// Ноль — точка лежит на плоскости, больше нуля — в положительном полупространстве (со стороны нормали),
        /// меньше нуля — в отрицательном. Для нормализованной плоскости равно знаковому расстоянию.
        /// </remarks>
        /// <param name="point">Точка.</param>
        /// <returns>Значение уравнения плоскости.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber DotCoordinate(in Vector3<TNumber> point)
        {
            return Vector3<TNumber>.Dot(in Normal, in point) + Distance;
        }

        /// <summary>
        /// Скалярное произведение нормали плоскости и вектора (<c>Normal · vector</c>).
        /// </summary>
        /// <remarks>
        /// Ноль — вектор параллелен плоскости, больше нуля — направлен в сторону нормали, меньше нуля — против нее.
        /// </remarks>
        /// <param name="vector">Вектор.</param>
        /// <returns>Скалярное произведение.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber DotNormal(in Vector3<TNumber> vector)
        {
            return Vector3<TNumber>.Dot(in Normal, in vector);
        }

        /// <summary>
        /// Определение, с какой стороны от плоскости находится точка.
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns><c>1</c> — со стороны нормали, <c>-1</c> — с обратной стороны, <c>0</c> — на плоскости (в пределах <c>ZeroTolerance</c>).</returns>
        public int GetSide(in Vector3<TNumber> point)
        {
            var signedDistance = SignedDistanceToPoint(in point);
            if (signedDistance.IsZeroWithTolerance())
            {
                return 0;
            }

            return signedDistance > TNumber.Zero ? 1 : -1;
        }

        /// <summary>
        /// Отражение точки относительно плоскости.
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Отраженная точка или сама точка, если плоскость вырождена.</returns>
        public Vector3<TNumber> ReflectPoint(in Vector3<TNumber> point)
        {
            var sqrLength = double.CreateChecked(Normal.SqrLength);
            if (sqrLength <= XMathConstants.ZeroToleranceSqr_D)
            {
                return point;
            }

            return ComputeOffsetAlongNormal(in point, -2.0 * ComputeDotCoordinate(in point) / sqrLength);
        }

        /// <summary>
        /// Проекция вектора на плоскость (удаление составляющей вдоль нормали).
        /// </summary>
        /// <param name="vector">Вектор.</param>
        /// <returns>Проекция вектора или сам вектор, если плоскость вырождена.</returns>
        public Vector3<TNumber> ProjectVector(in Vector3<TNumber> vector)
        {
            var sqrLength = double.CreateChecked(Normal.SqrLength);
            if (sqrLength <= XMathConstants.ZeroToleranceSqr_D)
            {
                return vector;
            }

            var dot = double.CreateChecked(Vector3<TNumber>.Dot(in Normal, in vector));
            return ComputeOffsetAlongNormal(in vector, -dot / sqrLength);
        }

        /// <summary>
        /// Трансформация плоскости матрицей (точки плоскости преобразуются как <c>v * M</c>).
        /// </summary>
        /// <param name="matrix">Матрица трансформации.</param>
        /// <returns>Трансформированная плоскость или исходная плоскость, если матрица вырождена.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Plane3<TNumber> Transform(in Matrix4x4<TNumber> matrix) => Transform(in this, in matrix);

        /// <summary>
        /// Аппроксимация равенства двух плоскостей.
        /// </summary>
        /// <param name="other">Плоскость для сравнения.</param>
        /// <param name="epsilon">Погрешность.</param>
        /// <returns>Признак приблизительного равенства двух плоскостей.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Approximately(in Plane3<TNumber> other, TNumber epsilon)
        {
            return Approximately(in this, in other, epsilon);
        }

        /// <summary>
        /// Аппроксимация равенства двух плоскостей с рабочим геометрическим эпсилоном (<c>Epsilon</c>).
        /// </summary>
        /// <param name="other">Плоскость для сравнения.</param>
        /// <returns>Признак приблизительного равенства двух плоскостей.</returns>
        public bool ApproximatelyWithEpsilon(in Plane3<TNumber> other)
        {
            return Normal.X.ApproximatelyWithEpsilon(other.Normal.X) &&
                   Normal.Y.ApproximatelyWithEpsilon(other.Normal.Y) &&
                   Normal.Z.ApproximatelyWithEpsilon(other.Normal.Z) &&
                   Distance.ApproximatelyWithEpsilon(other.Distance);
        }

        /// <summary>
        /// Вычисление значения уравнения плоскости для точки (<c>Normal · point + Distance</c>).
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Значение уравнения плоскости.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private double ComputeDotCoordinate(in Vector3<TNumber> point)
        {
            return (double.CreateChecked(Normal.X) * double.CreateChecked(point.X)) +
                   (double.CreateChecked(Normal.Y) * double.CreateChecked(point.Y)) +
                   (double.CreateChecked(Normal.Z) * double.CreateChecked(point.Z)) +
                   double.CreateChecked(Distance);
        }

        /// <summary>
        /// Вычисление смещения точки вдоль нормали плоскости.
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <param name="factor">Фактор смещения.</param>
        /// <returns>Смещенная точка.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private Vector3<TNumber> ComputeOffsetAlongNormal(in Vector3<TNumber> point, double factor)
        {
            return new Vector3<TNumber>(
                TNumber.CreateChecked(double.CreateChecked(point.X) + (double.CreateChecked(Normal.X) * factor)),
                TNumber.CreateChecked(double.CreateChecked(point.Y) + (double.CreateChecked(Normal.Y) * factor)),
                TNumber.CreateChecked(double.CreateChecked(point.Z) + (double.CreateChecked(Normal.Z) * factor)));
        }
        #endregion

        #region Closest, Distance and Intersect methods
        /// <summary>
        /// Вычисление знакового расстояния от точки до плоскости (корректно и для ненормализованной плоскости).
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Знаковое расстояние (положительное — со стороны нормали) или ноль, если плоскость вырождена.</returns>
        public TNumber SignedDistanceToPoint(in Vector3<TNumber> point)
        {
            var length = Math.Sqrt(double.CreateChecked(Normal.SqrLength));
            if (length <= XMathConstants.ZeroTolerance_D)
            {
                return TNumber.Zero;
            }

            return TNumber.CreateChecked(ComputeDotCoordinate(in point) / length);
        }

        /// <summary>
        /// Вычисление расстояния от точки до плоскости.
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Расстояние от точки до плоскости.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber DistanceToPoint(in Vector3<TNumber> point)
        {
            return TNumber.Abs(SignedDistanceToPoint(in point));
        }

        /// <summary>
        /// Вычисление ближайшей точки плоскости (ортогональной проекции) к заданной точке.
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Проекция точки на плоскость или сама точка, если плоскость вырождена.</returns>
        public Vector3<TNumber> ClosestPoint(in Vector3<TNumber> point)
        {
            var sqrLength = double.CreateChecked(Normal.SqrLength);
            if (sqrLength <= XMathConstants.ZeroToleranceSqr_D)
            {
                return point;
            }

            return ComputeOffsetAlongNormal(in point, -ComputeDotCoordinate(in point) / sqrLength);
        }

        /// <summary>
        /// Проверка принадлежности точки плоскости с заданной погрешностью.
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <param name="epsilon">Допустимое расстояние от точки до плоскости.</param>
        /// <returns>Признак принадлежности точки плоскости.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(in Vector3<TNumber> point, TNumber epsilon)
        {
            return DistanceToPoint(in point) <= epsilon;
        }

        /// <summary>
        /// Поиск точки пересечения прямой с плоскостью.
        /// </summary>
        /// <param name="line">Прямая.</param>
        /// <param name="point">Точка пересечения или <see cref="Vector3{TNumber}.Zero"/>.</param>
        /// <param name="distance">Параметр точки пересечения вдоль направления прямой или ноль.</param>
        /// <returns><see langword="true"/>, если прямая пересекает плоскость в одной точке; иначе <see langword="false"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryIntersectLine(in Line3<TNumber> line, out Vector3<TNumber> point, out TNumber distance)
            => TryIntersect(in this, in line, out point, out distance);

        /// <summary>
        /// Поиск прямой пересечения двух плоскостей.
        /// </summary>
        /// <param name="other">Вторая плоскость.</param>
        /// <param name="line">Прямая пересечения (направление — векторное произведение нормалей) или <see cref="Line3{TNumber}.XAxis"/>.</param>
        /// <returns><see langword="true"/>, если плоскости пересекаются по прямой; <see langword="false"/>, если они параллельны или совпадают.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryIntersectPlane(in Plane3<TNumber> other, out Line3<TNumber> line)
            => TryIntersect(in this, in other, out line);
        #endregion

        #region Convert methods
        /// <summary>
        /// Преобразование в плоскость другого числового типа.
        /// </summary>
        /// <typeparam name="TTarget">Целевой числовой тип.</typeparam>
        /// <returns>Плоскость с компонентами типа <typeparamref name="TTarget"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Plane3<TTarget> Cast<TTarget>() where TTarget : unmanaged, INumber<TTarget>
        {
            return new Plane3<TTarget>(Normal.Cast<TTarget>(), TTarget.CreateTruncating(Distance));
        }

        /// <summary>
        /// Преобразование в массив компонент уравнения плоскости (A, B, C, D).
        /// </summary>
        /// <returns>Массив из 4 компонент.</returns>
        public TNumber[] ToArray()
        {
            return [Normal.X, Normal.Y, Normal.Z, Distance];
        }
        #endregion
    }
    /**@}*/
}
