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
    /// Структура сферы (шара) в трехмерном пространстве.
    /// </summary>
    /// <typeparam name="TNumber">Числовой тип координат центра и радиуса.</typeparam>
    /// <remarks>
    /// Неизменяемая обобщенная реализация сферы в трехмерном пространстве на базе Generic Math,
    /// задаваемая центром (<see cref="Center"/>) и радиусом (<see cref="Radius"/>).
    /// Внутренние вычисления выполняются с повышенной точностью (<see cref="double"/>).
    /// </remarks>
    [Serializable]
    [StructLayout(LayoutKind.Sequential)]
    public readonly struct Sphere3<TNumber> : IEquatable<Sphere3<TNumber>>, IComparable<Sphere3<TNumber>>, ISpanFormattable
        where TNumber : unmanaged, INumber<TNumber>
    {
        #region Const
        /// <summary>
        /// Единичная сфера с центром в начале координат и радиусом 1.
        /// </summary>
        public static readonly Sphere3<TNumber> Unit = new(Vector3<TNumber>.Zero, TNumber.One);

        /// <summary>
        /// Пустая сфера в начале координат с нулевым радиусом.
        /// </summary>
        public static readonly Sphere3<TNumber> Empty = new(Vector3<TNumber>.Zero, TNumber.Zero);
        #endregion

        #region Static fields
        /// <summary>
        /// Формат отображения компонент сферы по умолчанию.
        /// </summary>
        public const string DefaultFormat = "F2";
        #endregion

        #region Static methods
        /// <summary>
        /// Создание сферы по двум диаметрально противоположным точкам.
        /// </summary>
        /// <param name="a">Первая диаметрально противоположная точка.</param>
        /// <param name="b">Вторая диаметрально противоположная точка.</param>
        /// <returns>Сфера, проходящая через две диаметрально противоположные точки.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Sphere3<TNumber> FromDiameter(in Vector3<TNumber> a, in Vector3<TNumber> b)
        {
            var center = new Vector3<TNumber>(
                TNumber.CreateChecked((double.CreateChecked(a.X) + double.CreateChecked(b.X)) * 0.5),
                TNumber.CreateChecked((double.CreateChecked(a.Y) + double.CreateChecked(b.Y)) * 0.5),
                TNumber.CreateChecked((double.CreateChecked(a.Z) + double.CreateChecked(b.Z)) * 0.5));
            var radius = TNumber.CreateChecked(double.CreateChecked(Vector3<TNumber>.Distance(in a, in b)) * 0.5);

            return new Sphere3<TNumber>(center, radius);
        }

        /// <summary>
        /// Линейная интерполяция двух сфер.
        /// </summary>
        /// <param name="from">Исходная сфера.</param>
        /// <param name="to">Целевая сфера.</param>
        /// <param name="time">Время интерполяции (0 — исходная сфера, 1 — целевая сфера).</param>
        /// <returns>Интерполированная сфера.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Sphere3<TNumber> Lerp(in Sphere3<TNumber> from, in Sphere3<TNumber> to, TNumber time)
        {
            var center = Vector3<TNumber>.Lerp(in from.Center, in to.Center, time);
            var radius = from.Radius + ((to.Radius - from.Radius) * time);
            return new Sphere3<TNumber>(center, radius);
        }

        /// <summary>
        /// Аппроксимация равенства двух сфер.
        /// </summary>
        /// <param name="a">Первая сфера.</param>
        /// <param name="b">Вторая сфера.</param>
        /// <param name="epsilon">Погрешность.</param>
        /// <returns>Признак приблизительного равенства двух сфер.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Approximately(in Sphere3<TNumber> a, in Sphere3<TNumber> b, TNumber epsilon)
        {
            return Vector3<TNumber>.Approximately(in a.Center, in b.Center, epsilon) &&
                   TNumber.Abs(a.Radius - b.Radius) <= epsilon;
        }

        /// <summary>
        /// Десериализация сферы из строки формата "CenterX;CenterY;CenterZ;Radius".
        /// </summary>
        /// <param name="data">Строка формата "CenterX;CenterY;CenterZ;Radius".</param>
        /// <returns>Сфера, десериализованная из строки, или <see cref="Empty"/> для пустой строки.</returns>
        /// <exception cref="FormatException">Строка имеет некорректный формат.</exception>
        public static Sphere3<TNumber> DeserializeFromString(ReadOnlySpan<char> data)
        {
            if (data.IsEmpty)
            {
                return Empty;
            }

            Span<Range> ranges = stackalloc Range[5];
            var count = data.Split(ranges, ';', StringSplitOptions.TrimEntries);
            if (count != 4)
            {
                throw new FormatException($"Invalid sphere format <{data}>. Expected 4 values separated by ';'.");
            }

            var x = TNumber.Parse(data[ranges[0]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var y = TNumber.Parse(data[ranges[1]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var z = TNumber.Parse(data[ranges[2]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var radius = TNumber.Parse(data[ranges[3]], NumberStyles.Any, CultureInfo.InvariantCulture);

            return new Sphere3<TNumber>(x, y, z, radius);
        }
        #endregion

        #region Static methods: Closest, Distance and Intersect
        /// <summary>
        /// Поиск ближайших точек проекции двух сфер.
        /// </summary>
        /// <param name="sphereA">Первая сфера.</param>
        /// <param name="sphereB">Вторая сфера.</param>
        /// <param name="pointA">Точка проекции на первую сферу.</param>
        /// <param name="pointB">Точка проекции на вторую сферу.</param>
        public static void ClosestPoints(in Sphere3<TNumber> sphereA, in Sphere3<TNumber> sphereB,
            out Vector3<TNumber> pointA, out Vector3<TNumber> pointB)
        {
            var fromBToA = sphereA.Center - sphereB.Center;
            var dist = double.CreateChecked(fromBToA.Length);
            if (dist <= XMathConstants.ZeroTolerance_D)
            {
                pointA = sphereA.Center + new Vector3<TNumber>(sphereA.Radius, TNumber.Zero, TNumber.Zero);
                pointB = sphereB.Center + new Vector3<TNumber>(sphereB.Radius, TNumber.Zero, TNumber.Zero);
                return;
            }

            var dir = fromBToA.Normalized;
            pointA = sphereA.Center - (dir * sphereA.Radius);
            pointB = sphereB.Center + (dir * sphereB.Radius);
        }

        /// <summary>
        /// Вычисление расстояния между самыми близкими точками на сферах.
        /// </summary>
        /// <param name="sphereA">Первая сфера.</param>
        /// <param name="sphereB">Вторая сфера.</param>
        /// <returns>
        /// Положительное значение, если сферы не пересекаются, отрицательное иначе.
        /// Отрицательная величина может быть интерпретирована как глубина проникновения.
        /// </returns>
        public static TNumber Distance(in Sphere3<TNumber> sphereA, in Sphere3<TNumber> sphereB)
        {
            return Vector3<TNumber>.Distance(in sphereA.Center, in sphereB.Center) - sphereA.Radius - sphereB.Radius;
        }
        #endregion

        #region Fields
        /// <summary>
        /// Центр сферы.
        /// </summary>
        public readonly Vector3<TNumber> Center;

        /// <summary>
        /// Радиус сферы.
        /// </summary>
        public readonly TNumber Radius;
        #endregion

        #region Properties
        /// <summary>
        /// Признак пустой (вырожденной) сферы с нулевым или отрицательным радиусом.
        /// </summary>
        public bool IsEmpty
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Radius <= TNumber.Zero;
        }

        /// <summary>
        /// Диаметр сферы (2 * R).
        /// </summary>
        public TNumber Diameter
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Radius + Radius;
        }

        /// <summary>
        /// Площадь поверхности сферы (4 * π * R²).
        /// </summary>
        public TNumber SurfaceArea
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                var r = double.CreateChecked(Radius);
                return TNumber.CreateChecked(4.0 * Math.PI * r * r);
            }
        }

        /// <summary>
        /// Объем шара (4/3 * π * R³).
        /// </summary>
        public TNumber Volume
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                var r = double.CreateChecked(Radius);
                return TNumber.CreateChecked(4.0 / 3.0 * Math.PI * r * r * r);
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует сферу указанными центром и радиусом.
        /// </summary>
        /// <param name="center">Центр сферы.</param>
        /// <param name="radius">Радиус сферы.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Sphere3(Vector3<TNumber> center, TNumber radius)
        {
            Center = center;
            Radius = radius;
        }

        /// <summary>
        /// Конструктор инициализирует сферу координатами центра и радиусом.
        /// </summary>
        /// <param name="x">Координата X центра.</param>
        /// <param name="y">Координата Y центра.</param>
        /// <param name="z">Координата Z центра.</param>
        /// <param name="radius">Радиус сферы.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Sphere3(TNumber x, TNumber y, TNumber z, TNumber radius)
        {
            Center = new Vector3<TNumber>(x, y, z);
            Radius = radius;
        }

        /// <summary>
        /// Конструктор инициализирует сферу из центра <see cref="System.Numerics.Vector3"/> и радиуса.
        /// </summary>
        /// <param name="center">Центр сферы.</param>
        /// <param name="radius">Радиус сферы.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Sphere3(System.Numerics.Vector3 center, TNumber radius)
        {
            Center = (Vector3<TNumber>)center;
            Radius = radius;
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Конструктор инициализирует сферу из центра <see cref="UnityEngine.Vector3"/> и радиуса.
        /// </summary>
        /// <param name="center">Центр сферы.</param>
        /// <param name="radius">Радиус сферы.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Sphere3(UnityEngine.Vector3 center, TNumber radius)
        {
            Center = (Vector3<TNumber>)center;
            Radius = radius;
        }

        /// <summary>
        /// Конструктор инициализирует сферу из <see cref="UnityEngine.BoundingSphere"/>.
        /// </summary>
        /// <param name="sphere">Ограничивающая сфера Unity.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Sphere3(UnityEngine.BoundingSphere sphere)
        {
            Center = (Vector3<TNumber>)sphere.position;
            Radius = TNumber.CreateChecked(sphere.radius);
        }
#endif
        #endregion

        #region System methods
        /// <summary>
        /// Проверяет, равен ли текущий объект другому объекту того же типа.
        /// </summary>
        /// <param name="obj">Объект для сравнения.</param>
        /// <returns>Признак равенства объектов.</returns>
        public override bool Equals(object? obj)
        {
            return obj is Sphere3<TNumber> sphere && Equals(sphere);
        }

        /// <summary>
        /// Проверка равенства сфер по значению.
        /// </summary>
        /// <param name="other">Сфера для сравнения.</param>
        /// <returns>Признак равенства сфер.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(Sphere3<TNumber> other)
        {
            return Center == other.Center && Radius == other.Radius;
        }

        /// <summary>
        /// Лексикографическое сравнение сфер (сначала по центру, затем по радиусу).
        /// </summary>
        /// <param name="other">Сфера для сравнения.</param>
        /// <returns>Результат сравнения (0 — равны, 1 — больше, -1 — меньше).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CompareTo(Sphere3<TNumber> other)
        {
            var cmpCenter = Center.CompareTo(other.Center);
            return cmpCenter != 0 ? cmpCenter : Radius.CompareTo(other.Radius);
        }

        /// <summary>
        /// Получение хеш-кода сферы.
        /// </summary>
        /// <returns>Хеш-код сферы.</returns>
        public override int GetHashCode()
        {
            return HashCode.Combine(Center, Radius);
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Текстовое представление сферы.</returns>
        public override string ToString()
        {
            return ToString(DefaultFormat, CultureInfo.CurrentCulture);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с указанным форматом компонент.
        /// </summary>
        /// <param name="format">Формат компонент.</param>
        /// <returns>Текстовое представление сферы.</returns>
        public string ToString(string? format)
        {
            return ToString(format, CultureInfo.CurrentCulture);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с учетом формата и провайдера культуры.
        /// </summary>
        /// <param name="format">Формат компонент.</param>
        /// <param name="formatProvider">Провайдер культуры.</param>
        /// <returns>Текстовое представление сферы.</returns>
        public string ToString(string? format, IFormatProvider? formatProvider)
        {
            var fmt = string.IsNullOrEmpty(format) ? DefaultFormat : format;
            return string.Create(formatProvider,
                $"Center = {Center.X.ToString(fmt, formatProvider)}, {Center.Y.ToString(fmt, formatProvider)}, {Center.Z.ToString(fmt, formatProvider)}; " +
                $"Radius = {Radius.ToString(fmt, formatProvider)}");
        }

        /// <summary>
        /// Форматирование сферы в буфер символов.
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
                $"Center = {Center.X.ToString(fmt, provider)}, {Center.Y.ToString(fmt, provider)}, {Center.Z.ToString(fmt, provider)}; " +
                $"Radius = {Radius.ToString(fmt, provider)}",
                out charsWritten);
        }
        #endregion

        #region Operators
        /// <summary>
        /// Сравнение сфер на равенство.
        /// </summary>
        /// <param name="left">Первая сфера.</param>
        /// <param name="right">Вторая сфера.</param>
        /// <returns>Признак равенства сфер.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator ==(Sphere3<TNumber> left, Sphere3<TNumber> right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Сравнение сфер на неравенство.
        /// </summary>
        /// <param name="left">Первая сфера.</param>
        /// <param name="right">Вторая сфера.</param>
        /// <returns>Признак неравенства сфер.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator !=(Sphere3<TNumber> left, Sphere3<TNumber> right)
        {
            return !left.Equals(right);
        }

        /// <summary>
        /// Лексикографическое сравнение «меньше».
        /// </summary>
        /// <param name="left">Первая сфера.</param>
        /// <param name="right">Вторая сфера.</param>
        /// <returns>Признак того, что первая сфера меньше второй.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <(Sphere3<TNumber> left, Sphere3<TNumber> right)
        {
            return left.CompareTo(right) < 0;
        }

        /// <summary>
        /// Лексикографическое сравнение «больше».
        /// </summary>
        /// <param name="left">Первая сфера.</param>
        /// <param name="right">Вторая сфера.</param>
        /// <returns>Признак того, что первая сфера больше второй.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >(Sphere3<TNumber> left, Sphere3<TNumber> right)
        {
            return left.CompareTo(right) > 0;
        }

        /// <summary>
        /// Лексикографическое сравнение «меньше или равно».
        /// </summary>
        /// <param name="left">Первая сфера.</param>
        /// <param name="right">Вторая сфера.</param>
        /// <returns>Признак того, что первая сфера меньше второй или равна ей.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <=(Sphere3<TNumber> left, Sphere3<TNumber> right)
        {
            return left.CompareTo(right) <= 0;
        }

        /// <summary>
        /// Лексикографическое сравнение «больше или равно».
        /// </summary>
        /// <param name="left">Первая сфера.</param>
        /// <param name="right">Вторая сфера.</param>
        /// <returns>Признак того, что первая сфера больше второй или равна ей.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >=(Sphere3<TNumber> left, Sphere3<TNumber> right)
        {
            return left.CompareTo(right) >= 0;
        }
        #endregion

        #region Operators conversion
#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Неявное преобразование в <see cref="UnityEngine.BoundingSphere"/>.
        /// </summary>
        /// <param name="sphere">Сфера.</param>
        /// <returns>Ограничивающая сфера Unity.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator UnityEngine.BoundingSphere(Sphere3<TNumber> sphere)
        {
            return new UnityEngine.BoundingSphere(sphere.Center, float.CreateChecked(sphere.Radius));
        }

        /// <summary>
        /// Явное преобразование из <see cref="UnityEngine.BoundingSphere"/>.
        /// </summary>
        /// <param name="sphere">Ограничивающая сфера Unity.</param>
        /// <returns>Сфера, преобразованная из ограничивающей сферы Unity.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static explicit operator Sphere3<TNumber>(UnityEngine.BoundingSphere sphere)
        {
            return new Sphere3<TNumber>(sphere);
        }
#endif
        #endregion

        #region Main methods
        /// <summary>
        /// Возвращает копию сферы с измененным центром.
        /// </summary>
        /// <param name="center">Новый центр сферы.</param>
        /// <returns>Копия сферы с измененным центром.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Sphere3<TNumber> WithCenter(in Vector3<TNumber> center) => new(center, Radius);

        /// <summary>
        /// Возвращает копию сферы с измененным радиусом.
        /// </summary>
        /// <param name="radius">Новый радиус сферы.</param>
        /// <returns>Копия сферы с измененным радиусом.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Sphere3<TNumber> WithRadius(TNumber radius) => new(Center, radius);

        /// <summary>
        /// Возвращает сферу, смещенную на заданный вектор.
        /// </summary>
        /// <param name="offset">Вектор смещения.</param>
        /// <returns>Смещенная сфера.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Sphere3<TNumber> Offset(in Vector3<TNumber> offset) => new(Center + offset, Radius);

        /// <summary>
        /// Возвращает сферу с радиусом, измененным на заданную величину.
        /// </summary>
        /// <param name="deltaRadius">Величина изменения радиуса.</param>
        /// <returns>Сфера с измененным радиусом.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Sphere3<TNumber> Inflate(TNumber deltaRadius) => new(Center, Radius + deltaRadius);

        /// <summary>
        /// Получение точки на поверхности сферы в географической системе координат.
        /// </summary>
        /// <remarks>
        /// Экватор расположен в плоскости XZ, высота — по координате Y, нулевая долгота — направление оси Z.
        /// </remarks>
        /// <param name="horizontalAngle">Горизонтальный угол (долгота) в градусах [0, 360).</param>
        /// <param name="verticalAngle">Вертикальный угол (широта) в градусах [-90, 90].</param>
        /// <returns>Точка на поверхности сферы.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector3<TNumber> GetPointOnSurface(TNumber horizontalAngle, TNumber verticalAngle)
        {
            return Center + XGeometry3.GetPointOnSphere(Radius, horizontalAngle, verticalAngle);
        }

        /// <summary>
        /// Возвращает минимальную сферу, содержащую текущую сферу и указанную точку.
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Расширенная сфера или текущая сфера, если точка уже внутри.</returns>
        public Sphere3<TNumber> Encapsulate(in Vector3<TNumber> point)
        {
            var distance = Math.Sqrt(ComputeSqrDistanceToCenter(in point));
            var r = double.CreateChecked(Radius);
            if (distance <= r)
            {
                return this;
            }

            var newRadius = (r + distance) * 0.5;
            var newCenter = ComputePointTowards(in point, (newRadius - r) / distance);
            return new Sphere3<TNumber>(newCenter, TNumber.CreateChecked(newRadius));
        }

        /// <summary>
        /// Аппроксимация равенства двух сфер.
        /// </summary>
        /// <param name="other">Сфера для сравнения.</param>
        /// <param name="epsilon">Погрешность.</param>
        /// <returns>Признак приблизительного равенства двух сфер.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Approximately(in Sphere3<TNumber> other, TNumber epsilon)
        {
            return Approximately(in this, in other, epsilon);
        }

        /// <summary>
        /// Аппроксимация равенства двух сфер с рабочим геометрическим эпсилоном (<c>Epsilon</c>).
        /// </summary>
        /// <param name="other">Сфера для сравнения.</param>
        /// <returns>Признак приблизительного равенства двух сфер.</returns>
        public bool ApproximatelyWithEpsilon(in Sphere3<TNumber> other)
        {
            return Center.X.ApproximatelyWithEpsilon(other.Center.X) &&
                   Center.Y.ApproximatelyWithEpsilon(other.Center.Y) &&
                   Center.Z.ApproximatelyWithEpsilon(other.Center.Z) &&
                   Radius.ApproximatelyWithEpsilon(other.Radius);
        }

        /// <summary>
        /// Сериализация сферы в строку формата "CenterX;CenterY;CenterZ;Radius".
        /// </summary>
        /// <returns>Строка формата "CenterX;CenterY;CenterZ;Radius".</returns>
        public string SerializeToString()
        {
            return string.Create(CultureInfo.InvariantCulture, $"{Center.X};{Center.Y};{Center.Z};{Radius}");
        }

        /// <summary>
        /// Вычисление квадрата расстояния от точки до центра сферы.
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Квадрат расстояния.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private double ComputeSqrDistanceToCenter(in Vector3<TNumber> point)
        {
            var dx = double.CreateChecked(point.X) - double.CreateChecked(Center.X);
            var dy = double.CreateChecked(point.Y) - double.CreateChecked(Center.Y);
            var dz = double.CreateChecked(point.Z) - double.CreateChecked(Center.Z);
            return (dx * dx) + (dy * dy) + (dz * dz);
        }

        /// <summary>
        /// Вычисление точки на отрезке от центра сферы к заданной точке.
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <param name="factor">Доля пути от центра (0 — центр, 1 — заданная точка).</param>
        /// <returns>Точка на отрезке.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private Vector3<TNumber> ComputePointTowards(in Vector3<TNumber> point, double factor)
        {
            var cx = double.CreateChecked(Center.X);
            var cy = double.CreateChecked(Center.Y);
            var cz = double.CreateChecked(Center.Z);
            return new Vector3<TNumber>(
                TNumber.CreateChecked(cx + ((double.CreateChecked(point.X) - cx) * factor)),
                TNumber.CreateChecked(cy + ((double.CreateChecked(point.Y) - cy) * factor)),
                TNumber.CreateChecked(cz + ((double.CreateChecked(point.Z) - cz) * factor)));
        }
        #endregion

        #region Closest, Distance and Intersect methods
        /// <summary>
        /// Проверка попадания точки внутрь шара (включая поверхность сферы).
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Признак попадания точки внутрь шара.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(in Vector3<TNumber> point)
        {
            var r = double.CreateChecked(Radius);
            return ComputeSqrDistanceToCenter(in point) <= r * r;
        }

        /// <summary>
        /// Проверка полного вхождения другой сферы внутрь текущей.
        /// </summary>
        /// <param name="other">Сфера для проверки.</param>
        /// <returns>Признак полного вхождения другой сферы внутрь текущей.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(in Sphere3<TNumber> other)
        {
            var dr = double.CreateChecked(Radius) - double.CreateChecked(other.Radius);
            if (dr < 0.0)
            {
                return false;
            }

            return ComputeSqrDistanceToCenter(in other.Center) <= dr * dr;
        }

        /// <summary>
        /// Проверка нахождения точки на поверхности сферы с заданной погрешностью.
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <param name="epsilon">Допустимое отклонение расстояния до центра от радиуса.</param>
        /// <returns>Признак нахождения точки на поверхности сферы.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsOnSurface(in Vector3<TNumber> point, TNumber epsilon)
        {
            var distance = Math.Sqrt(ComputeSqrDistanceToCenter(in point));
            return Math.Abs(distance - double.CreateChecked(Radius)) <= double.CreateChecked(epsilon);
        }

        /// <summary>
        /// Проверка пересечения или касания с другой сферой.
        /// </summary>
        /// <param name="other">Сфера для проверки.</param>
        /// <returns>Признак пересечения или касания сфер.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IntersectsWith(in Sphere3<TNumber> other)
        {
            var sumR = double.CreateChecked(Radius) + double.CreateChecked(other.Radius);
            return ComputeSqrDistanceToCenter(in other.Center) <= sumR * sumR;
        }

        /// <summary>
        /// Проверка пересечения или касания сферы с плоскостью.
        /// </summary>
        /// <param name="plane">Плоскость для проверки.</param>
        /// <returns>Признак пересечения или касания сферы с плоскостью.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IntersectsWith(in Plane3<TNumber> plane)
        {
            return plane.DistanceToPoint(in Center) <= Radius;
        }

        /// <summary>
        /// Вычисление знакового расстояния от точки до поверхности сферы.
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Знаковое расстояние (отрицательное — внутри, положительное — снаружи).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber SignedDistanceToPoint(in Vector3<TNumber> point)
        {
            return TNumber.CreateChecked(Math.Sqrt(ComputeSqrDistanceToCenter(in point)) - double.CreateChecked(Radius));
        }

        /// <summary>
        /// Вычисление ближайшей точки шара (внутри или на поверхности) к заданной точке.
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Сама точка, если она внутри шара, иначе ее проекция на поверхность сферы.</returns>
        public Vector3<TNumber> ClosestPoint(in Vector3<TNumber> point)
        {
            var sqrDistance = ComputeSqrDistanceToCenter(in point);
            var r = double.CreateChecked(Radius);
            if (sqrDistance <= r * r)
            {
                return point;
            }

            return ComputePointTowards(in point, r / Math.Sqrt(sqrDistance));
        }

        /// <summary>
        /// Поиск ближайших точек между этой сферой и другой сферой.
        /// </summary>
        /// <param name="other">Другая сфера.</param>
        /// <param name="thisPoint">Точка проекции на этой сфере.</param>
        /// <param name="otherPoint">Точка проекции на другой сфере.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ClosestPoints(in Sphere3<TNumber> other, out Vector3<TNumber> thisPoint, out Vector3<TNumber> otherPoint)
            => ClosestPoints(in this, in other, out thisPoint, out otherPoint);

        /// <summary>
        /// Вычисление расстояния между этой сферой и другой сферой.
        /// </summary>
        /// <param name="other">Другая сфера.</param>
        /// <returns>
        /// Положительное значение, если сферы не пересекаются, отрицательное иначе.
        /// Отрицательная величина может быть интерпретирована как глубина проникновения.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber Distance(in Sphere3<TNumber> other) => Distance(in this, in other);
        #endregion

        #region Convert methods
        /// <summary>
        /// Преобразование в сферу другого числового типа.
        /// </summary>
        /// <typeparam name="TTarget">Целевой числовой тип.</typeparam>
        /// <returns>Сфера с компонентами типа <typeparamref name="TTarget"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Sphere3<TTarget> Cast<TTarget>() where TTarget : unmanaged, INumber<TTarget>
        {
            return new Sphere3<TTarget>(Center.Cast<TTarget>(), TTarget.CreateTruncating(Radius));
        }
        #endregion
    }
    /**@}*/
}
