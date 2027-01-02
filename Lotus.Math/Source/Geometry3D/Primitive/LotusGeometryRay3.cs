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
    /// Структура луча в трехмерном пространстве.
    /// </summary>
    /// <typeparam name="TNumber">Числовой тип координат начала и направления луча.</typeparam>
    /// <remarks>
    /// Неизменяемая обобщенная реализация луча в трехмерном пространстве на базе Generic Math,
    /// задаваемая начальной точкой (<see cref="Position"/>) и вектором направления (<see cref="Direction"/>),
    /// луч содержит точки <c>Position + Direction * t</c> для <c>t &gt;= 0</c>.
    /// Внутренние вычисления выполняются с повышенной точностью (<see cref="double"/>).
    /// </remarks>
    [Serializable]
    [StructLayout(LayoutKind.Sequential)]
    public readonly struct Ray3<TNumber> : IEquatable<Ray3<TNumber>>, IComparable<Ray3<TNumber>>, ISpanFormattable
        where TNumber : unmanaged, INumber<TNumber>
    {
        #region Const
        /// <summary>
        /// Луч вдоль положительной оси X из начала координат.
        /// </summary>
        public static readonly Ray3<TNumber> XAxisPositive = new(Vector3<TNumber>.Zero, Vector3<TNumber>.Right);

        /// <summary>
        /// Луч вдоль положительной оси Y из начала координат.
        /// </summary>
        public static readonly Ray3<TNumber> YAxisPositive = new(Vector3<TNumber>.Zero, Vector3<TNumber>.Up);

        /// <summary>
        /// Луч вдоль положительной оси Z из начала координат.
        /// </summary>
        public static readonly Ray3<TNumber> ZAxisPositive = new(Vector3<TNumber>.Zero, Vector3<TNumber>.Forward);

        /// <summary>
        /// Луч вдоль отрицательной оси X из начала координат.
        /// </summary>
        public static readonly Ray3<TNumber> XAxisNegative = new(Vector3<TNumber>.Zero, Vector3<TNumber>.Left);

        /// <summary>
        /// Луч вдоль отрицательной оси Y из начала координат.
        /// </summary>
        public static readonly Ray3<TNumber> YAxisNegative = new(Vector3<TNumber>.Zero, Vector3<TNumber>.Down);

        /// <summary>
        /// Луч вдоль отрицательной оси Z из начала координат.
        /// </summary>
        public static readonly Ray3<TNumber> ZAxisNegative = new(Vector3<TNumber>.Zero, Vector3<TNumber>.Back);
        #endregion

        #region Static fields
        /// <summary>
        /// Формат отображения компонент луча по умолчанию.
        /// </summary>
        public const string DefaultFormat = "F2";
        #endregion

        #region Static methods
        /// <summary>
        /// Создание луча по начальной точке и точке, через которую он проходит (с нормализацией направления).
        /// </summary>
        /// <param name="startPoint">Начальная точка луча.</param>
        /// <param name="throughPoint">Точка, через которую проходит луч.</param>
        /// <returns>Луч из начальной точки через заданную точку.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Ray3<TNumber> FromPoints(in Vector3<TNumber> startPoint, in Vector3<TNumber> throughPoint)
        {
            return new Ray3<TNumber>(startPoint, (throughPoint - startPoint).Normalized);
        }

        /// <summary>
        /// Линейная интерполяция двух лучей.
        /// </summary>
        /// <param name="from">Исходный луч.</param>
        /// <param name="to">Целевой луч.</param>
        /// <param name="time">Время интерполяции (0 — исходный луч, 1 — целевой луч).</param>
        /// <returns>Интерполированный луч с нормализованным направлением.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Ray3<TNumber> Lerp(in Ray3<TNumber> from, in Ray3<TNumber> to, TNumber time)
        {
            var position = Vector3<TNumber>.Lerp(in from.Position, in to.Position, time);
            var direction = Vector3<TNumber>.Lerp(in from.Direction, in to.Direction, time).Normalized;
            return new Ray3<TNumber>(position, direction);
        }

        /// <summary>
        /// Аппроксимация равенства двух лучей.
        /// </summary>
        /// <param name="a">Первый луч.</param>
        /// <param name="b">Второй луч.</param>
        /// <param name="epsilon">Погрешность.</param>
        /// <returns>Признак приблизительного равенства двух лучей.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Approximately(in Ray3<TNumber> a, in Ray3<TNumber> b, TNumber epsilon)
        {
            return Vector3<TNumber>.Approximately(in a.Position, in b.Position, epsilon) &&
                   Vector3<TNumber>.Approximately(in a.Direction, in b.Direction, epsilon);
        }

        /// <summary>
        /// Десериализация луча из строки формата "PosX;PosY;PosZ;DirX;DirY;DirZ".
        /// </summary>
        /// <param name="data">Строка формата "PosX;PosY;PosZ;DirX;DirY;DirZ".</param>
        /// <returns>Луч, десериализованный из строки, или <see cref="XAxisPositive"/> для пустой строки.</returns>
        /// <exception cref="FormatException">Строка имеет некорректный формат.</exception>
        public static Ray3<TNumber> DeserializeFromString(ReadOnlySpan<char> data)
        {
            if (data.IsEmpty)
            {
                return XAxisPositive;
            }

            Span<Range> ranges = stackalloc Range[7];
            var count = data.Split(ranges, ';', StringSplitOptions.TrimEntries);
            if (count != 6)
            {
                throw new FormatException($"Invalid ray format <{data}>. Expected 6 values separated by ';'.");
            }

            var px = TNumber.Parse(data[ranges[0]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var py = TNumber.Parse(data[ranges[1]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var pz = TNumber.Parse(data[ranges[2]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var dx = TNumber.Parse(data[ranges[3]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var dy = TNumber.Parse(data[ranges[4]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var dz = TNumber.Parse(data[ranges[5]], NumberStyles.Any, CultureInfo.InvariantCulture);

            return new Ray3<TNumber>(px, py, pz, dx, dy, dz);
        }
        #endregion

        #region Static methods: Closest, Distance and Intersect
        /// <summary>
        /// Поиск ближайших точек проекции луча и сферы.
        /// </summary>
        /// <param name="ray">Луч.</param>
        /// <param name="sphere">Сфера.</param>
        /// <param name="rayPoint">Точка проекции на луче.</param>
        /// <param name="spherePoint">Точка проекции на сфере.</param>
        public static void ClosestPoints(in Ray3<TNumber> ray, in Sphere3<TNumber> sphere,
            out Vector3<TNumber> rayPoint, out Vector3<TNumber> spherePoint)
        {
            var closestOnRay = ray.ClosestPoint(in sphere.Center);
            var toCenter = sphere.Center - ray.Position;
            var dirUnit = ray.Direction.Normalized;
            var centerProjection = dirUnit == Vector3<TNumber>.Zero
                ? 0.0
                : double.CreateChecked(Vector3<TNumber>.Dot(in dirUnit, in toCenter));
            var radius = double.CreateChecked(sphere.Radius);

            if (centerProjection + radius < -XMathConstants<TNumber>.Epsilon)
            {
                rayPoint = ray.Position;
                spherePoint = sphere.ClosestPoint(in ray.Position);
                return;
            }

            var dist = double.CreateChecked(Vector3<TNumber>.Distance(in closestOnRay, in sphere.Center));
            if (dist > radius + XMathConstants<TNumber>.Epsilon)
            {
                rayPoint = closestOnRay;
                spherePoint = sphere.ClosestPoint(in closestOnRay);
                return;
            }

            if (TryIntersect(in ray, in sphere, out TIntersectHit3D<TNumber> hit))
            {
                rayPoint = hit.Point1;
                spherePoint = hit.Point1;
                return;
            }

            rayPoint = closestOnRay;
            spherePoint = sphere.ClosestPoint(in closestOnRay);
        }

        /// <summary>
        /// Вычисление минимального расстояния между лучом и сферой (0, если пересекаются).
        /// </summary>
        /// <param name="ray">Луч.</param>
        /// <param name="sphere">Сфера.</param>
        /// <returns>Расстояние между самыми близкими точками на луче и сфере.</returns>
        public static TNumber Distance(in Ray3<TNumber> ray, in Sphere3<TNumber> sphere)
        {
            ClosestPoints(in ray, in sphere, out var rayPoint, out var spherePoint);
            return Vector3<TNumber>.Distance(in rayPoint, in spherePoint);
        }

        /// <summary>
        /// Проверка на пересечении/совпадения лучей.
        /// </summary>
        /// <param name="ray1">Первый луч.</param>
        /// <param name="ray2">Второй луч.</param>
        /// <param name="point">Точка пересечения лучей, если они пересекаются.</param>
        /// <returns>Тип пересечения.</returns>
        public static TIntersectType3D TryIntersect(in Ray3<TNumber> ray1, in Ray3<TNumber> ray2, out Vector3<TNumber> point)
        {
            var line1 = ray1.ToLine3();
            var line2 = ray2.ToLine3();
            if (Line3<TNumber>.TryIntersect(in line1, in line2, out Vector3<TNumber> intersection))
            {
                var t1 = double.CreateChecked(line1.ProjectParameter(in intersection));
                var t2 = double.CreateChecked(line2.ProjectParameter(in intersection));
                if (t1 >= -XMathConstants<TNumber>.Epsilon && t2 >= -XMathConstants<TNumber>.Epsilon)
                {
                    point = intersection;
                    return TIntersectType3D.Point;
                }
            }

            point = Vector3<TNumber>.Zero;
            return TIntersectType3D.None;
        }

        /// <summary>
        /// Проверка на пересечение луча и плоскости.
        /// </summary>
        /// <param name="ray">Луч.</param>
        /// <param name="plane">Плоскость.</param>
        /// <param name="point">Точка пересечения, если они пересекаются.</param>
        /// <param name="distance">Параметр точки пересечения вдоль направления луча или ноль.</param>
        /// <returns><see langword="true"/>, если луч пересекает плоскость в одной точке при <c>t &gt;= 0</c>; иначе <see langword="false"/>.</returns>
        public static bool TryIntersect(in Ray3<TNumber> ray, in Plane3<TNumber> plane, out Vector3<TNumber> point, out TNumber distance)
        {
            if (plane.TryIntersectLine(ray.ToLine3(), out point, out distance) && distance >= TNumber.Zero)
            {
                return true;
            }

            point = Vector3<TNumber>.Zero;
            distance = TNumber.Zero;
            return false;
        }

        /// <summary>
        /// Поиск ближайшей точки пересечения луча со сферой.
        /// </summary>
        /// <remarks>
        /// Если начало луча находится внутри сферы, возвращается точка выхода луча из сферы.
        /// </remarks>
        /// <param name="ray">Луч.</param>
        /// <param name="sphere">Сфера.</param>
        /// <param name="point">Точка пересечения или <see cref="Vector3{TNumber}.Zero"/>.</param>
        /// <param name="distance">Параметр точки пересечения вдоль направления луча или ноль.</param>
        /// <returns><see langword="true"/>, если луч пересекает сферу или касается ее; иначе <see langword="false"/>.</returns>
        public static bool TryIntersect(in Ray3<TNumber> ray, in Sphere3<TNumber> sphere, out Vector3<TNumber> point, out TNumber distance)
        {
            var dx = double.CreateChecked(ray.Direction.X);
            var dy = double.CreateChecked(ray.Direction.Y);
            var dz = double.CreateChecked(ray.Direction.Z);

            var mx = double.CreateChecked(ray.Position.X) - double.CreateChecked(sphere.Center.X);
            var my = double.CreateChecked(ray.Position.Y) - double.CreateChecked(sphere.Center.Y);
            var mz = double.CreateChecked(ray.Position.Z) - double.CreateChecked(sphere.Center.Z);

            var r = double.CreateChecked(sphere.Radius);
            var a = (dx * dx) + (dy * dy) + (dz * dz);
            var b = (mx * dx) + (my * dy) + (mz * dz);
            var c = (mx * mx) + (my * my) + (mz * mz) - (r * r);

            // Направление вырождено либо начало снаружи сферы и луч направлен от нее.
            var isMissed = a <= XMathConstants.ZeroToleranceSqr_D || (c > 0.0 && b > 0.0);

            var discriminant = (b * b) - (a * c);
            if (isMissed || discriminant < 0.0)
            {
                point = Vector3<TNumber>.Zero;
                distance = TNumber.Zero;
                return false;
            }

            var sqrtDiscriminant = Math.Sqrt(discriminant);
            var t = (-b - sqrtDiscriminant) / a;
            if (t < 0.0)
            {
                t = (-b + sqrtDiscriminant) / a;
            }

            point = ray.ComputePoint(t);
            distance = TNumber.CreateChecked(t);
            return true;
        }

        /// <summary>
        /// Проверка на пересечения луча и сферы.
        /// </summary>
        /// <param name="ray">Луч.</param>
        /// <param name="sphere">Сфера.</param>
        /// <param name="hit">Информация о пересечении.</param>
        /// <returns>Статус пересечения.</returns>
        public static bool TryIntersect(in Ray3<TNumber> ray, in Sphere3<TNumber> sphere, out TIntersectHit3D<TNumber> hit)
        {
            var dirUnit = ray.Direction.Normalized;
            if (dirUnit == Vector3<TNumber>.Zero)
            {
                hit = TIntersectHit3D<TNumber>.None();
                return false;
            }

            var posToCenter = sphere.Center - ray.Position;
            var centerProjection = double.CreateChecked(Vector3<TNumber>.Dot(in dirUnit, in posToCenter));
            var radius = double.CreateChecked(sphere.Radius);
            if (centerProjection + radius < -XMathConstants<TNumber>.Epsilon)
            {
                hit = TIntersectHit3D<TNumber>.None();
                return false;
            }

            var sqrDistanceToLine = double.CreateChecked(posToCenter.SqrLength) - (centerProjection * centerProjection);
            var sqrDistanceToIntersection = (radius * radius) - sqrDistanceToLine;
            if (sqrDistanceToIntersection < -XMathConstants<TNumber>.ZeroToleranceSqr)
            {
                hit = TIntersectHit3D<TNumber>.None();
                return false;
            }

            if (sqrDistanceToIntersection <= XMathConstants<TNumber>.ZeroToleranceSqr)
            {
                if (centerProjection < -XMathConstants<TNumber>.Epsilon)
                {
                    hit = TIntersectHit3D<TNumber>.None();
                    return false;
                }

                var point = ray.Position + (dirUnit * TNumber.CreateChecked(centerProjection));
                hit = TIntersectHit3D<TNumber>.Point(in point, TNumber.CreateChecked(centerProjection));
                return true;
            }

            var distanceToIntersection = Math.Sqrt(sqrDistanceToIntersection);
            var distanceA = centerProjection - distanceToIntersection;
            var distanceB = centerProjection + distanceToIntersection;

            if (distanceA < -XMathConstants<TNumber>.Epsilon)
            {
                if (distanceB < -XMathConstants<TNumber>.Epsilon)
                {
                    hit = TIntersectHit3D<TNumber>.None();
                    return false;
                }

                var pointB = ray.Position + (dirUnit * TNumber.CreateChecked(distanceB));
                hit = TIntersectHit3D<TNumber>.Point(in pointB, TNumber.CreateChecked(distanceB));
                return true;
            }

            var pointA = ray.Position + (dirUnit * TNumber.CreateChecked(distanceA));
            var pointB2 = ray.Position + (dirUnit * TNumber.CreateChecked(distanceB));
            hit = TIntersectHit3D<TNumber>.Segment(in pointA, in pointB2, TNumber.CreateChecked(distanceA), TNumber.CreateChecked(distanceB));
            return true;
        }
        #endregion

        #region Fields
        /// <summary>
        /// Начальная точка (позиция) луча.
        /// </summary>
        public readonly Vector3<TNumber> Position;

        /// <summary>
        /// Вектор направления луча.
        /// </summary>
        public readonly Vector3<TNumber> Direction;
        #endregion

        #region Properties
        /// <summary>
        /// Признак корректности луча (вектор направления не является нулевым).
        /// </summary>
        public bool IsValid
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => !Direction.SqrLength.IsZeroWithToleranceSqr();
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует луч указанными позицией и направлением.
        /// </summary>
        /// <param name="position">Начальная точка луча.</param>
        /// <param name="direction">Вектор направления луча.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ray3(Vector3<TNumber> position, Vector3<TNumber> direction)
        {
            Position = position;
            Direction = direction;
        }

        /// <summary>
        /// Конструктор инициализирует луч координатами начала и направления.
        /// </summary>
        /// <param name="posX">Координата X начальной точки луча.</param>
        /// <param name="posY">Координата Y начальной точки луча.</param>
        /// <param name="posZ">Координата Z начальной точки луча.</param>
        /// <param name="dirX">Координата X направления луча.</param>
        /// <param name="dirY">Координата Y направления луча.</param>
        /// <param name="dirZ">Координата Z направления луча.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ray3(TNumber posX, TNumber posY, TNumber posZ, TNumber dirX, TNumber dirY, TNumber dirZ)
        {
            Position = new Vector3<TNumber>(posX, posY, posZ);
            Direction = new Vector3<TNumber>(dirX, dirY, dirZ);
        }

        /// <summary>
        /// Конструктор инициализирует луч из векторов <see cref="System.Numerics.Vector3"/>.
        /// </summary>
        /// <param name="position">Вектор начальной точки луча.</param>
        /// <param name="direction">Вектор направления луча.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ray3(System.Numerics.Vector3 position, System.Numerics.Vector3 direction)
        {
            Position = (Vector3<TNumber>)position;
            Direction = (Vector3<TNumber>)direction;
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Конструктор инициализирует луч из векторов <see cref="UnityEngine.Vector3"/>.
        /// </summary>
        /// <param name="position">Вектор начальной точки луча.</param>
        /// <param name="direction">Вектор направления луча.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ray3(UnityEngine.Vector3 position, UnityEngine.Vector3 direction)
        {
            Position = (Vector3<TNumber>)position;
            Direction = (Vector3<TNumber>)direction;
        }

        /// <summary>
        /// Конструктор инициализирует луч из <see cref="UnityEngine.Ray"/>.
        /// </summary>
        /// <param name="ray">Луч Unity.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ray3(UnityEngine.Ray ray)
            : this(ray.origin, ray.direction)
        {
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
            return obj is Ray3<TNumber> ray && Equals(ray);
        }

        /// <summary>
        /// Проверка равенства лучей по значению.
        /// </summary>
        /// <param name="other">Луч для сравнения.</param>
        /// <returns>Признак равенства лучей.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(Ray3<TNumber> other)
        {
            return Position == other.Position && Direction == other.Direction;
        }

        /// <summary>
        /// Лексикографическое сравнение лучей (сначала по позиции, затем по направлению).
        /// </summary>
        /// <param name="other">Луч для сравнения.</param>
        /// <returns>Результат сравнения (0 — равны, 1 — больше, -1 — меньше).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CompareTo(Ray3<TNumber> other)
        {
            var cmpPos = Position.CompareTo(other.Position);
            return cmpPos != 0 ? cmpPos : Direction.CompareTo(other.Direction);
        }

        /// <summary>
        /// Получение хеш-кода луча.
        /// </summary>
        /// <returns>Хеш-код луча.</returns>
        public override int GetHashCode()
        {
            return HashCode.Combine(Position, Direction);
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Текстовое представление луча.</returns>
        public override string ToString()
        {
            return ToString(DefaultFormat, CultureInfo.CurrentCulture);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с указанным форматом компонент.
        /// </summary>
        /// <param name="format">Формат компонент.</param>
        /// <returns>Текстовое представление луча.</returns>
        public string ToString(string? format)
        {
            return ToString(format, CultureInfo.CurrentCulture);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с учетом формата и провайдера культуры.
        /// </summary>
        /// <param name="format">Формат компонент.</param>
        /// <param name="formatProvider">Провайдер культуры.</param>
        /// <returns>Текстовое представление луча.</returns>
        public string ToString(string? format, IFormatProvider? formatProvider)
        {
            var fmt = string.IsNullOrEmpty(format) ? DefaultFormat : format;
            return string.Create(formatProvider,
                $"Pos = {Position.X.ToString(fmt, formatProvider)}, {Position.Y.ToString(fmt, formatProvider)}, {Position.Z.ToString(fmt, formatProvider)}; " +
                $"Dir = {Direction.X.ToString(fmt, formatProvider)}, {Direction.Y.ToString(fmt, formatProvider)}, {Direction.Z.ToString(fmt, formatProvider)}");
        }

        /// <summary>
        /// Форматирование луча в буфер символов.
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
                $"Pos = {Position.X.ToString(fmt, provider)}, {Position.Y.ToString(fmt, provider)}, {Position.Z.ToString(fmt, provider)}; " +
                $"Dir = {Direction.X.ToString(fmt, provider)}, {Direction.Y.ToString(fmt, provider)}, {Direction.Z.ToString(fmt, provider)}",
                out charsWritten);
        }
        #endregion

        #region Operators
        /// <summary>
        /// Сравнение лучей на равенство.
        /// </summary>
        /// <param name="left">Первый луч.</param>
        /// <param name="right">Второй луч.</param>
        /// <returns>Признак равенства лучей.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator ==(Ray3<TNumber> left, Ray3<TNumber> right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Сравнение лучей на неравенство.
        /// </summary>
        /// <param name="left">Первый луч.</param>
        /// <param name="right">Второй луч.</param>
        /// <returns>Признак неравенства лучей.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator !=(Ray3<TNumber> left, Ray3<TNumber> right)
        {
            return !left.Equals(right);
        }

        /// <summary>
        /// Лексикографическое сравнение «меньше».
        /// </summary>
        /// <param name="left">Первый луч.</param>
        /// <param name="right">Второй луч.</param>
        /// <returns>Признак того, что первый луч меньше второго.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <(Ray3<TNumber> left, Ray3<TNumber> right)
        {
            return left.CompareTo(right) < 0;
        }

        /// <summary>
        /// Лексикографическое сравнение «больше».
        /// </summary>
        /// <param name="left">Первый луч.</param>
        /// <param name="right">Второй луч.</param>
        /// <returns>Признак того, что первый луч больше второго.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >(Ray3<TNumber> left, Ray3<TNumber> right)
        {
            return left.CompareTo(right) > 0;
        }

        /// <summary>
        /// Лексикографическое сравнение «меньше или равно».
        /// </summary>
        /// <param name="left">Первый луч.</param>
        /// <param name="right">Второй луч.</param>
        /// <returns>Признак того, что первый луч меньше второго или равен ему.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <=(Ray3<TNumber> left, Ray3<TNumber> right)
        {
            return left.CompareTo(right) <= 0;
        }

        /// <summary>
        /// Лексикографическое сравнение «больше или равно».
        /// </summary>
        /// <param name="left">Первый луч.</param>
        /// <param name="right">Второй луч.</param>
        /// <returns>Признак того, что первый луч больше второго или равен ему.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >=(Ray3<TNumber> left, Ray3<TNumber> right)
        {
            return left.CompareTo(right) >= 0;
        }

        /// <summary>
        /// Обратный луч (с противоположным направлением из той же точки).
        /// </summary>
        /// <param name="ray">Исходный луч.</param>
        /// <returns>Обратный луч.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Ray3<TNumber> operator -(Ray3<TNumber> ray)
        {
            return new Ray3<TNumber>(ray.Position, -ray.Direction);
        }
        #endregion

        #region Operators conversion
        /// <summary>
        /// Неявное преобразование луча в прямую <see cref="Line3{TNumber}"/>.
        /// </summary>
        /// <param name="ray">Луч.</param>
        /// <returns>Прямая, содержащая луч.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator Line3<TNumber>(Ray3<TNumber> ray)
        {
            return new Line3<TNumber>(ray.Position, ray.Direction);
        }

        /// <summary>
        /// Явное преобразование прямой <see cref="Line3{TNumber}"/> в луч.
        /// </summary>
        /// <param name="line">Прямая.</param>
        /// <returns>Луч из опорной точки прямой в направлении прямой.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static explicit operator Ray3<TNumber>(Line3<TNumber> line)
        {
            return new Ray3<TNumber>(line.Position, line.Direction);
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Неявное преобразование в <see cref="UnityEngine.Ray"/>.
        /// </summary>
        /// <param name="ray">Луч.</param>
        /// <returns>Луч Unity.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator UnityEngine.Ray(Ray3<TNumber> ray)
        {
            return new UnityEngine.Ray(ray.Position, ray.Direction);
        }

        /// <summary>
        /// Явное преобразование из <see cref="UnityEngine.Ray"/>.
        /// </summary>
        /// <param name="ray">Луч Unity.</param>
        /// <returns>Луч, преобразованный из луча Unity.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static explicit operator Ray3<TNumber>(UnityEngine.Ray ray)
        {
            return new Ray3<TNumber>(ray);
        }
#endif
        #endregion

        #region Main methods
        /// <summary>
        /// Возвращает копию луча с измененной позицией.
        /// </summary>
        /// <param name="position">Новая начальная точка луча.</param>
        /// <returns>Копия луча с измененной позицией.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ray3<TNumber> WithPosition(in Vector3<TNumber> position) => new(position, Direction);

        /// <summary>
        /// Возвращает копию луча с измененным направлением.
        /// </summary>
        /// <param name="direction">Новое направление луча.</param>
        /// <returns>Копия луча с измененным направлением.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ray3<TNumber> WithDirection(in Vector3<TNumber> direction) => new(Position, direction);

        /// <summary>
        /// Возвращает луч с нормализованным вектором направления.
        /// </summary>
        /// <returns>Луч с нормализованным вектором направления.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ray3<TNumber> Normalized() => new(Position, Direction.Normalized);

        /// <summary>
        /// Возвращает луч с противоположным направлением.
        /// </summary>
        /// <returns>Луч с противоположным направлением.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ray3<TNumber> Reversed() => new(Position, -Direction);

        /// <summary>
        /// Возвращает луч, смещенный на заданный вектор.
        /// </summary>
        /// <param name="offset">Вектор смещения.</param>
        /// <returns>Смещенный луч.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ray3<TNumber> Offset(in Vector3<TNumber> offset) => new(Position + offset, Direction);

        /// <summary>
        /// Получение точки на луче по параметру смещения от <see cref="Position"/>.
        /// </summary>
        /// <param name="distance">Смещение вдоль вектора направления (расстояние, если <see cref="Direction"/> единичный).</param>
        /// <returns>Точка на луче.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector3<TNumber> GetPoint(TNumber distance)
        {
            return ComputePoint(double.CreateChecked(distance));
        }

        /// <summary>
        /// Вычисление неотрицательного параметра проекции точки на луч.
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Параметр проекции, ограниченный снизу нулем, или ноль, если луч вырожден.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber ProjectParameter(in Vector3<TNumber> point)
        {
            return TNumber.CreateChecked(ComputeProjectParameter(in point));
        }

        /// <summary>
        /// Трансформация луча аффинной матрицей (позиция — с учетом переноса, направление — без переноса).
        /// </summary>
        /// <param name="matrix">Матрица трансформации.</param>
        /// <returns>Трансформированный луч.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ray3<TNumber> Transform(in Matrix4x4<TNumber> matrix)
        {
            return new Ray3<TNumber>(matrix.TransformPoint(in Position), matrix.TransformVector(in Direction));
        }

        /// <summary>
        /// Аппроксимация равенства двух лучей.
        /// </summary>
        /// <param name="other">Луч для сравнения.</param>
        /// <param name="epsilon">Погрешность.</param>
        /// <returns>Признак приблизительного равенства двух лучей.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Approximately(in Ray3<TNumber> other, TNumber epsilon)
        {
            return Approximately(in this, in other, epsilon);
        }

        /// <summary>
        /// Аппроксимация равенства двух лучей с рабочим геометрическим эпсилоном (<c>Epsilon</c>).
        /// </summary>
        /// <param name="other">Луч для сравнения.</param>
        /// <returns>Признак приблизительного равенства двух лучей.</returns>
        public bool ApproximatelyWithEpsilon(in Ray3<TNumber> other)
        {
            return Position.X.ApproximatelyWithEpsilon(other.Position.X) &&
                   Position.Y.ApproximatelyWithEpsilon(other.Position.Y) &&
                   Position.Z.ApproximatelyWithEpsilon(other.Position.Z) &&
                   Direction.X.ApproximatelyWithEpsilon(other.Direction.X) &&
                   Direction.Y.ApproximatelyWithEpsilon(other.Direction.Y) &&
                   Direction.Z.ApproximatelyWithEpsilon(other.Direction.Z);
        }

        /// <summary>
        /// Сериализация луча в строку формата "PosX;PosY;PosZ;DirX;DirY;DirZ".
        /// </summary>
        /// <returns>Строка формата "PosX;PosY;PosZ;DirX;DirY;DirZ".</returns>
        public string SerializeToString()
        {
            return string.Create(CultureInfo.InvariantCulture,
                $"{Position.X};{Position.Y};{Position.Z};{Direction.X};{Direction.Y};{Direction.Z}");
        }

        /// <summary>
        /// Вычисление неотрицательного параметра проекции точки на луч.
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Параметр проекции, ограниченный снизу нулем, или ноль, если луч вырожден.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private double ComputeProjectParameter(in Vector3<TNumber> point)
        {
            var dx = double.CreateChecked(Direction.X);
            var dy = double.CreateChecked(Direction.Y);
            var dz = double.CreateChecked(Direction.Z);

            var dirSqrLength = (dx * dx) + (dy * dy) + (dz * dz);
            if (dirSqrLength <= XMathConstants.ZeroToleranceSqr_D)
            {
                return 0.0;
            }

            var vx = double.CreateChecked(point.X) - double.CreateChecked(Position.X);
            var vy = double.CreateChecked(point.Y) - double.CreateChecked(Position.Y);
            var vz = double.CreateChecked(point.Z) - double.CreateChecked(Position.Z);

            return Math.Max(0.0, ((vx * dx) + (vy * dy) + (vz * dz)) / dirSqrLength);
        }

        /// <summary>
        /// Вычисление точки на луче по параметру смещения от <see cref="Position"/>.
        /// </summary>
        /// <param name="distance">Смещение вдоль вектора направления.</param>
        /// <returns>Точка на луче.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private Vector3<TNumber> ComputePoint(double distance)
        {
            return new Vector3<TNumber>(
                TNumber.CreateChecked(double.CreateChecked(Position.X) + (double.CreateChecked(Direction.X) * distance)),
                TNumber.CreateChecked(double.CreateChecked(Position.Y) + (double.CreateChecked(Direction.Y) * distance)),
                TNumber.CreateChecked(double.CreateChecked(Position.Z) + (double.CreateChecked(Direction.Z) * distance)));
        }
        #endregion

        #region Closest, Distance and Intersect methods
        /// <summary>
        /// Вычисление ближайшей точки на луче к заданной точке.
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Ближайшая точка на луче или <see cref="Position"/>, если проекция лежит позади начала луча.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector3<TNumber> ClosestPoint(in Vector3<TNumber> point)
        {
            return ComputePoint(ComputeProjectParameter(in point));
        }

        /// <summary>
        /// Вычисление квадрата кратчайшего расстояния от точки до луча.
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Квадрат расстояния от точки до луча.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber SqrDistanceToPoint(in Vector3<TNumber> point)
        {
            var closest = ClosestPoint(in point);
            return Vector3<TNumber>.SqrDistance(in point, in closest);
        }

        /// <summary>
        /// Вычисление кратчайшего расстояния от точки до луча.
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Расстояние от точки до луча.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber DistanceToPoint(in Vector3<TNumber> point)
        {
            return TNumber.CreateChecked(Math.Sqrt(double.CreateChecked(SqrDistanceToPoint(in point))));
        }

        /// <summary>
        /// Проверка принадлежности точки лучу с заданной погрешностью.
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <param name="epsilon">Допустимое расстояние от точки до луча.</param>
        /// <returns>Признак принадлежности точки лучу.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(in Vector3<TNumber> point, TNumber epsilon)
        {
            return SqrDistanceToPoint(in point) <= epsilon * epsilon;
        }

        /// <summary>
        /// Поиск ближайших точек между этим лучом и сферой.
        /// </summary>
        /// <param name="sphere">Сфера.</param>
        /// <param name="rayPoint">Точка проекции на луче.</param>
        /// <param name="spherePoint">Точка проекции на сфере.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ClosestPoints(in Sphere3<TNumber> sphere, out Vector3<TNumber> rayPoint, out Vector3<TNumber> spherePoint)
            => ClosestPoints(in this, in sphere, out rayPoint, out spherePoint);

        /// <summary>
        /// Вычисление минимального расстояния между этим лучом и сферой.
        /// </summary>
        /// <param name="sphere">Сфера.</param>
        /// <returns>Минимальное расстояние между этим лучом и сферой.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber Distance(in Sphere3<TNumber> sphere) => Distance(in this, in sphere);

        /// <summary>
        /// Проверка на пересечении/совпадения этого луча с другим лучом.
        /// </summary>
        /// <param name="other">Второй луч.</param>
        /// <param name="point">Точка пересечения лучей, если они пересекаются.</param>
        /// <returns>Тип пересечения.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TIntersectType3D TryIntersect(in Ray3<TNumber> other, out Vector3<TNumber> point)
            => TryIntersect(in this, in other, out point);

        /// <summary>
        /// Поиск точки пересечения луча с плоскостью.
        /// </summary>
        /// <param name="plane">Плоскость.</param>
        /// <param name="point">Точка пересечения или <see cref="Vector3{TNumber}.Zero"/>.</param>
        /// <param name="distance">Параметр точки пересечения вдоль направления луча или ноль.</param>
        /// <returns><see langword="true"/>, если луч пересекает плоскость в одной точке при <c>t &gt;= 0</c>; иначе <see langword="false"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryIntersectPlane(in Plane3<TNumber> plane, out Vector3<TNumber> point, out TNumber distance)
            => TryIntersect(in this, in plane, out point, out distance);

        /// <summary>
        /// Поиск ближайшей точки пересечения луча со сферой.
        /// </summary>
        /// <remarks>
        /// Если начало луча находится внутри сферы, возвращается точка выхода луча из сферы.
        /// </remarks>
        /// <param name="sphere">Сфера.</param>
        /// <param name="point">Точка пересечения или <see cref="Vector3{TNumber}.Zero"/>.</param>
        /// <param name="distance">Параметр точки пересечения вдоль направления луча или ноль.</param>
        /// <returns><see langword="true"/>, если луч пересекает сферу или касается ее; иначе <see langword="false"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryIntersectSphere(in Sphere3<TNumber> sphere, out Vector3<TNumber> point, out TNumber distance)
            => TryIntersect(in this, in sphere, out point, out distance);

        /// <summary>
        /// Проверка пересечения этого луча со сферой с возвратом полной информации.
        /// </summary>
        /// <param name="sphere">Сфера.</param>
        /// <param name="hit">Полная информация о пересечении.</param>
        /// <returns>Признак пересечения этого луча со сферой.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryIntersect(in Sphere3<TNumber> sphere, out TIntersectHit3D<TNumber> hit)
            => TryIntersect(in this, in sphere, out hit);
        #endregion

        #region Convert methods
        /// <summary>
        /// Преобразование в луч другого числового типа.
        /// </summary>
        /// <typeparam name="TTarget">Целевой числовой тип.</typeparam>
        /// <returns>Луч с координатами типа <typeparamref name="TTarget"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ray3<TTarget> Cast<TTarget>() where TTarget : unmanaged, INumber<TTarget>
        {
            return new Ray3<TTarget>(Position.Cast<TTarget>(), Direction.Cast<TTarget>());
        }

        /// <summary>
        /// Преобразование луча в прямую <see cref="Line3{TNumber}"/>.
        /// </summary>
        /// <returns>Прямая, содержащая луч.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line3<TNumber> ToLine3()
        {
            return new Line3<TNumber>(Position, Direction);
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Преобразование в луч <see cref="UnityEngine.Ray"/>.
        /// </summary>
        /// <returns>Луч Unity.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public UnityEngine.Ray ToUnityRay()
        {
            return new UnityEngine.Ray(Position, Direction);
        }
#endif
        #endregion
    }
    /**@}*/
}
