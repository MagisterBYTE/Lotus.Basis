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
    /// Структура прямой (бесконечной линии) в трехмерном пространстве.
    /// </summary>
    /// <typeparam name="TNumber">Числовой тип координат позиции и направления.</typeparam>
    /// <remarks>
    /// Неизменяемая обобщенная реализация прямой в трехмерном пространстве на базе Generic Math,
    /// задаваемая опорной точкой (<see cref="Position"/>) и вектором направления (<see cref="Direction"/>) в обе стороны.
    /// Внутренние вычисления выполняются с повышенной точностью (<see cref="double"/>).
    /// </remarks>
    [Serializable]
    [StructLayout(LayoutKind.Sequential)]
    public readonly struct Line3<TNumber> : IEquatable<Line3<TNumber>>, IComparable<Line3<TNumber>>, ISpanFormattable
        where TNumber : unmanaged, INumber<TNumber>
    {
        #region Const
        /// <summary>
        /// Ось X (начало в (0, 0, 0), направление (1, 0, 0)).
        /// </summary>
        public static readonly Line3<TNumber> XAxis = new(Vector3<TNumber>.Zero, Vector3<TNumber>.Right);

        /// <summary>
        /// Ось Y (начало в (0, 0, 0), направление (0, 1, 0)).
        /// </summary>
        public static readonly Line3<TNumber> YAxis = new(Vector3<TNumber>.Zero, Vector3<TNumber>.Up);

        /// <summary>
        /// Ось Z (начало в (0, 0, 0), направление (0, 0, 1)).
        /// </summary>
        public static readonly Line3<TNumber> ZAxis = new(Vector3<TNumber>.Zero, Vector3<TNumber>.Forward);
        #endregion

        #region Static fields
        /// <summary>
        /// Формат отображения компонент прямой по умолчанию.
        /// </summary>
        public const string DefaultFormat = "F2";
        #endregion

        #region Static methods
        /// <summary>
        /// Создание прямой по двум точкам с нормализацией вектора направления.
        /// </summary>
        /// <param name="startPoint">Начальная точка.</param>
        /// <param name="endPoint">Конечная точка.</param>
        /// <returns>Прямая, проходящая через две точки.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Line3<TNumber> FromPoints(in Vector3<TNumber> startPoint, in Vector3<TNumber> endPoint)
        {
            return new Line3<TNumber>(startPoint, (endPoint - startPoint).Normalized);
        }

        /// <summary>
        /// Проверка параллельности (или совпадения) двух прямых с порогом <c>ZeroTolerance</c>.
        /// </summary>
        /// <param name="a">Первая прямая.</param>
        /// <param name="b">Вторая прямая.</param>
        /// <returns>Признак параллельности двух прямых.</returns>
        public static bool AreParallel(in Line3<TNumber> a, in Line3<TNumber> b)
        {
            var d1x = double.CreateChecked(a.Direction.X);
            var d1y = double.CreateChecked(a.Direction.Y);
            var d1z = double.CreateChecked(a.Direction.Z);

            var d2x = double.CreateChecked(b.Direction.X);
            var d2y = double.CreateChecked(b.Direction.Y);
            var d2z = double.CreateChecked(b.Direction.Z);

            var cx = (d1y * d2z) - (d1z * d2y);
            var cy = (d1z * d2x) - (d1x * d2z);
            var cz = (d1x * d2y) - (d1y * d2x);

            var crossSqr = (cx * cx) + (cy * cy) + (cz * cz);
            var len1Sqr = (d1x * d1x) + (d1y * d1y) + (d1z * d1z);
            var len2Sqr = (d2x * d2x) + (d2y * d2y) + (d2z * d2z);

            return crossSqr <= XMathConstants.ZeroToleranceSqr_D * len1Sqr * len2Sqr;
        }

        /// <summary>
        /// Проверка перпендикулярности двух прямых с порогом <c>ZeroTolerance</c>.
        /// </summary>
        /// <param name="a">Первая прямая.</param>
        /// <param name="b">Вторая прямая.</param>
        /// <returns>Признак перпендикулярности двух прямых.</returns>
        public static bool ArePerpendicular(in Line3<TNumber> a, in Line3<TNumber> b)
        {
            var dot = double.CreateChecked(Vector3<TNumber>.Dot(in a.Direction, in b.Direction));
            var len1Sqr = double.CreateChecked(a.Direction.SqrLength);
            var len2Sqr = double.CreateChecked(b.Direction.SqrLength);

            return dot * dot <= XMathConstants.ZeroToleranceSqr_D * len1Sqr * len2Sqr;
        }

        /// <summary>
        /// Вычисление угла между двумя прямыми в градусах в диапазоне [0, 90].
        /// </summary>
        /// <param name="a">Первая прямая.</param>
        /// <param name="b">Вторая прямая.</param>
        /// <returns>Угол между прямыми в градусах или ноль, если одна из прямых вырождена.</returns>
        public static TNumber AngleBetween(in Line3<TNumber> a, in Line3<TNumber> b)
        {
            var lengths = Math.Sqrt(double.CreateChecked(a.Direction.SqrLength) * double.CreateChecked(b.Direction.SqrLength));
            if (lengths <= XMathConstants.ZeroTolerance_D)
            {
                return TNumber.Zero;
            }

            var cos = Math.Abs(double.CreateChecked(Vector3<TNumber>.Dot(in a.Direction, in b.Direction))) / lengths;
            return TNumber.CreateChecked(Math.Acos(Math.Clamp(cos, 0.0, 1.0)) * XMathConstants.RadianToDegree_D);
        }

        /// <summary>
        /// Линейная интерполяция двух прямых.
        /// </summary>
        /// <param name="from">Исходная прямая.</param>
        /// <param name="to">Целевая прямая.</param>
        /// <param name="time">Время интерполяции (0 — исходная прямая, 1 — целевая прямая).</param>
        /// <returns>Интерполированная прямая с нормализованным направлением.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Line3<TNumber> Lerp(in Line3<TNumber> from, in Line3<TNumber> to, TNumber time)
        {
            var position = Vector3<TNumber>.Lerp(in from.Position, in to.Position, time);
            var direction = Vector3<TNumber>.Lerp(in from.Direction, in to.Direction, time).Normalized;
            return new Line3<TNumber>(position, direction);
        }

        /// <summary>
        /// Аппроксимация равенства двух прямых.
        /// </summary>
        /// <param name="a">Первая прямая.</param>
        /// <param name="b">Вторая прямая.</param>
        /// <param name="epsilon">Погрешность.</param>
        /// <returns>Признак приблизительного равенства двух прямых.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Approximately(in Line3<TNumber> a, in Line3<TNumber> b, TNumber epsilon)
        {
            return Vector3<TNumber>.Approximately(in a.Position, in b.Position, epsilon) &&
                   Vector3<TNumber>.Approximately(in a.Direction, in b.Direction, epsilon);
        }

        /// <summary>
        /// Десериализация прямой из строки формата "PosX;PosY;PosZ;DirX;DirY;DirZ".
        /// </summary>
        /// <param name="data">Строка формата "PosX;PosY;PosZ;DirX;DirY;DirZ".</param>
        /// <returns>Прямая, десериализованная из строки, или <see cref="XAxis"/> для пустой строки.</returns>
        /// <exception cref="FormatException">Строка имеет некорректный формат.</exception>
        public static Line3<TNumber> DeserializeFromString(ReadOnlySpan<char> data)
        {
            if (data.IsEmpty)
            {
                return XAxis;
            }

            Span<Range> ranges = stackalloc Range[7];
            var count = data.Split(ranges, ';', StringSplitOptions.TrimEntries);
            if (count != 6)
            {
                throw new FormatException($"Invalid line format <{data}>. Expected 6 values separated by ';'.");
            }

            var px = TNumber.Parse(data[ranges[0]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var py = TNumber.Parse(data[ranges[1]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var pz = TNumber.Parse(data[ranges[2]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var dx = TNumber.Parse(data[ranges[3]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var dy = TNumber.Parse(data[ranges[4]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var dz = TNumber.Parse(data[ranges[5]], NumberStyles.Any, CultureInfo.InvariantCulture);

            return new Line3<TNumber>(px, py, pz, dx, dy, dz);
        }
        #endregion

        #region Static methods: Closest, Distance and Intersect
        /// <summary>
        /// Поиск ближайших точек на двух прямых (корректно для скрещивающихся и параллельных прямых).
        /// </summary>
        /// <param name="a">Первая прямая.</param>
        /// <param name="b">Вторая прямая.</param>
        /// <param name="pointOnA">Ближайшая точка на первой прямой.</param>
        /// <param name="pointOnB">Ближайшая точка на второй прямой.</param>
        /// <returns>
        /// <see langword="true"/>, если прямые не параллельны и решение единственно;
        /// <see langword="false"/>, если прямые параллельны или вырождены (тогда возвращается одна из пар ближайших точек).
        /// </returns>
        public static bool ClosestPoints(
            in Line3<TNumber> a,
            in Line3<TNumber> b,
            out Vector3<TNumber> pointOnA,
            out Vector3<TNumber> pointOnB)
        {
            var uX = double.CreateChecked(a.Direction.X);
            var uY = double.CreateChecked(a.Direction.Y);
            var uZ = double.CreateChecked(a.Direction.Z);

            var vX = double.CreateChecked(b.Direction.X);
            var vY = double.CreateChecked(b.Direction.Y);
            var vZ = double.CreateChecked(b.Direction.Z);

            var wX = double.CreateChecked(a.Position.X) - double.CreateChecked(b.Position.X);
            var wY = double.CreateChecked(a.Position.Y) - double.CreateChecked(b.Position.Y);
            var wZ = double.CreateChecked(a.Position.Z) - double.CreateChecked(b.Position.Z);

            var uu = (uX * uX) + (uY * uY) + (uZ * uZ);
            var uv = (uX * vX) + (uY * vY) + (uZ * vZ);
            var vv = (vX * vX) + (vY * vY) + (vZ * vZ);
            var uw = (uX * wX) + (uY * wY) + (uZ * wZ);
            var vw = (vX * wX) + (vY * wY) + (vZ * wZ);

            if (vv <= XMathConstants.ZeroToleranceSqr_D)
            {
                pointOnB = b.Position;
                pointOnA = a.ClosestPoint(in b.Position);
                return false;
            }

            var denom = (uu * vv) - (uv * uv);
            if (denom <= XMathConstants.ZeroToleranceSqr_D * uu * vv)
            {
                pointOnA = a.Position;
                pointOnB = b.ClosestPoint(in a.Position);
                return false;
            }

            var s = ((uv * vw) - (vv * uw)) / denom;
            var t = ((uu * vw) - (uv * uw)) / denom;

            pointOnA = a.ComputePoint(s);
            pointOnB = b.ComputePoint(t);
            return true;
        }

        /// <summary>
        /// Поиск ближайших точек проекции линии и сферы.
        /// </summary>
        /// <param name="line">Линия.</param>
        /// <param name="sphere">Сфера.</param>
        /// <param name="linePoint">Точка проекции на линии.</param>
        /// <param name="spherePoint">Точка проекции на сфере.</param>
        public static void ClosestPoints(in Line3<TNumber> line, in Sphere3<TNumber> sphere,
            out Vector3<TNumber> linePoint, out Vector3<TNumber> spherePoint)
        {
            var closestOnLine = line.ClosestPoint(in sphere.Center);
            var dist = double.CreateChecked(Vector3<TNumber>.Distance(in closestOnLine, in sphere.Center));
            var radius = double.CreateChecked(sphere.Radius);

            if (dist <= XMathConstants.ZeroTolerance_D)
            {
                linePoint = closestOnLine;
                spherePoint = sphere.Center + (line.Direction.Normalized * sphere.Radius);
                return;
            }

            if (dist > radius + XMathConstants<TNumber>.Epsilon)
            {
                linePoint = closestOnLine;
                spherePoint = sphere.ClosestPoint(in closestOnLine);
                return;
            }

            if (dist >= radius - XMathConstants<TNumber>.Epsilon)
            {
                linePoint = closestOnLine;
                spherePoint = closestOnLine;
                return;
            }

            var dirUnit = line.Direction.Normalized;
            var halfChord = Math.Sqrt(Math.Max(0.0, (radius * radius) - (dist * dist)));
            linePoint = closestOnLine - (dirUnit * TNumber.CreateChecked(halfChord));
            spherePoint = linePoint;
        }

        /// <summary>
        /// Вычисление минимального расстояния между прямой и сферой (0, если пересекаются).
        /// </summary>
        /// <param name="line">Линия.</param>
        /// <param name="sphere">Сфера.</param>
        /// <returns>Расстояние между самыми близкими точками на линии и сфере.</returns>
        public static TNumber Distance(in Line3<TNumber> line, in Sphere3<TNumber> sphere)
        {
            var dist = double.CreateChecked(line.DistanceToPoint(in sphere.Center)) - double.CreateChecked(sphere.Radius);
            return TNumber.CreateChecked(dist <= 0.0 ? 0.0 : dist);
        }

        /// <summary>
        /// Поиск точки пересечения двух прямых с рабочим геометрическим эпсилоном (<c>Epsilon</c>).
        /// </summary>
        /// <param name="a">Первая прямая.</param>
        /// <param name="b">Вторая прямая.</param>
        /// <param name="intersection">Точка пересечения (середина общего перпендикуляра) или <see cref="Vector3{TNumber}.Zero"/>.</param>
        /// <returns><see langword="true"/>, если прямые не параллельны и расстояние между ними в пределах <c>Epsilon</c>; иначе <see langword="false"/>.</returns>
        public static bool TryIntersect(in Line3<TNumber> a, in Line3<TNumber> b, out Vector3<TNumber> intersection)
        {
            if (ClosestPoints(in a, in b, out var pointOnA, out var pointOnB) &&
                pointOnA.X.ApproximatelyWithEpsilon(pointOnB.X) &&
                pointOnA.Y.ApproximatelyWithEpsilon(pointOnB.Y) &&
                pointOnA.Z.ApproximatelyWithEpsilon(pointOnB.Z))
            {
                intersection = new Vector3<TNumber>(
                    TNumber.CreateChecked((double.CreateChecked(pointOnA.X) + double.CreateChecked(pointOnB.X)) * 0.5),
                    TNumber.CreateChecked((double.CreateChecked(pointOnA.Y) + double.CreateChecked(pointOnB.Y)) * 0.5),
                    TNumber.CreateChecked((double.CreateChecked(pointOnA.Z) + double.CreateChecked(pointOnB.Z)) * 0.5));
                return true;
            }

            intersection = Vector3<TNumber>.Zero;
            return false;
        }

        /// <summary>
        /// Проверка пересечения двух прямых с возвратом полной информации.
        /// </summary>
        /// <param name="lineA">Первая линия.</param>
        /// <param name="lineB">Вторая линия.</param>
        /// <param name="hit">Точка пересечения линий если они пересекаются.</param>
        /// <returns>Статус пересечения линий.</returns>
        public static bool TryIntersect(in Line3<TNumber> lineA, in Line3<TNumber> lineB, out TIntersectHit3D<TNumber> hit)
        {
            if (TryIntersect(in lineA, in lineB, out Vector3<TNumber> intersection))
            {
                hit = TIntersectHit3D<TNumber>.Point(in intersection, lineA.ProjectParameter(in intersection));
                return true;
            }

            if (AreParallel(in lineA, in lineB) && lineA.Contains(in lineB.Position, TNumber.CreateChecked(XMathConstants<TNumber>.Epsilon)))
            {
                hit = TIntersectHit3D<TNumber>.Parallel();
                return true;
            }

            hit = TIntersectHit3D<TNumber>.None();
            return false;
        }

        /// <summary>
        /// Проверка на пересечения линии и сферы.
        /// </summary>
        /// <param name="line">Линия.</param>
        /// <param name="sphere">Сфера.</param>
        /// <param name="hit">Информация о пересечении.</param>
        /// <returns>Статус пересечения.</returns>
        public static bool TryIntersect(in Line3<TNumber> line, in Sphere3<TNumber> sphere, out TIntersectHit3D<TNumber> hit)
        {
            var dirUnit = line.Direction.Normalized;
            if (dirUnit == Vector3<TNumber>.Zero)
            {
                hit = TIntersectHit3D<TNumber>.None();
                return false;
            }

            var posToCenter = sphere.Center - line.Position;
            var centerProjection = double.CreateChecked(Vector3<TNumber>.Dot(in dirUnit, in posToCenter));
            var sqrDistanceToLine = double.CreateChecked(posToCenter.SqrLength) - (centerProjection * centerProjection);
            var radius = double.CreateChecked(sphere.Radius);
            var sqrDistanceToIntersection = (radius * radius) - sqrDistanceToLine;
            if (sqrDistanceToIntersection < -XMathConstants<TNumber>.ZeroToleranceSqr)
            {
                hit = TIntersectHit3D<TNumber>.None();
                return false;
            }

            if (sqrDistanceToIntersection <= XMathConstants<TNumber>.ZeroToleranceSqr)
            {
                var point = line.Position + (dirUnit * TNumber.CreateChecked(centerProjection));
                hit = TIntersectHit3D<TNumber>.Point(in point, TNumber.CreateChecked(centerProjection));
                return true;
            }

            var distanceToIntersection = Math.Sqrt(sqrDistanceToIntersection);
            var distanceA = centerProjection - distanceToIntersection;
            var distanceB = centerProjection + distanceToIntersection;
            var pointA = line.Position + (dirUnit * TNumber.CreateChecked(distanceA));
            var pointB = line.Position + (dirUnit * TNumber.CreateChecked(distanceB));
            hit = TIntersectHit3D<TNumber>.Segment(in pointA, in pointB, TNumber.CreateChecked(distanceA), TNumber.CreateChecked(distanceB));
            return true;
        }
        #endregion

        #region Fields
        /// <summary>
        /// Опорная точка (позиция) прямой.
        /// </summary>
        public readonly Vector3<TNumber> Position;

        /// <summary>
        /// Вектор направления прямой.
        /// </summary>
        public readonly Vector3<TNumber> Direction;
        #endregion

        #region Properties
        /// <summary>
        /// Признак корректности прямой (вектор направления не является нулевым).
        /// </summary>
        public bool IsValid
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => !Direction.SqrLength.IsZeroWithToleranceSqr();
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует прямую указанными позицией и направлением.
        /// </summary>
        /// <param name="position">Позиция точки на прямой.</param>
        /// <param name="direction">Вектор направления прямой.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line3(Vector3<TNumber> position, Vector3<TNumber> direction)
        {
            Position = position;
            Direction = direction;
        }

        /// <summary>
        /// Конструктор инициализирует прямую координатами позиции и направления.
        /// </summary>
        /// <param name="posX">Координата X позиции точки на прямой.</param>
        /// <param name="posY">Координата Y позиции точки на прямой.</param>
        /// <param name="posZ">Координата Z позиции точки на прямой.</param>
        /// <param name="dirX">Координата X направления прямой.</param>
        /// <param name="dirY">Координата Y направления прямой.</param>
        /// <param name="dirZ">Координата Z направления прямой.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line3(TNumber posX, TNumber posY, TNumber posZ, TNumber dirX, TNumber dirY, TNumber dirZ)
        {
            Position = new Vector3<TNumber>(posX, posY, posZ);
            Direction = new Vector3<TNumber>(dirX, dirY, dirZ);
        }

        /// <summary>
        /// Конструктор инициализирует прямую из векторов <see cref="System.Numerics.Vector3"/>.
        /// </summary>
        /// <param name="position">Вектор позиции точки на прямой.</param>
        /// <param name="direction">Вектор направления прямой.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line3(System.Numerics.Vector3 position, System.Numerics.Vector3 direction)
        {
            Position = (Vector3<TNumber>)position;
            Direction = (Vector3<TNumber>)direction;
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Конструктор инициализирует прямую из векторов <see cref="UnityEngine.Vector3"/>.
        /// </summary>
        /// <param name="position">Вектор позиции точки на прямой.</param>
        /// <param name="direction">Вектор направления прямой.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line3(UnityEngine.Vector3 position, UnityEngine.Vector3 direction)
        {
            Position = (Vector3<TNumber>)position;
            Direction = (Vector3<TNumber>)direction;
        }

        /// <summary>
        /// Конструктор инициализирует прямую из луча <see cref="UnityEngine.Ray"/>.
        /// </summary>
        /// <param name="ray">Луч для инициализации прямой.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line3(UnityEngine.Ray ray)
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
            return obj is Line3<TNumber> line && Equals(line);
        }

        /// <summary>
        /// Проверка равенства прямых по значению.
        /// </summary>
        /// <param name="other">Прямая для сравнения.</param>
        /// <returns>Признак равенства прямых.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(Line3<TNumber> other)
        {
            return Position == other.Position && Direction == other.Direction;
        }

        /// <summary>
        /// Лексикографическое сравнение прямых (сначала по позиции, затем по направлению).
        /// </summary>
        /// <param name="other">Прямая для сравнения.</param>
        /// <returns>Результат сравнения (0 — равны, 1 — больше, -1 — меньше).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CompareTo(Line3<TNumber> other)
        {
            var cmpPos = Position.CompareTo(other.Position);
            return cmpPos != 0 ? cmpPos : Direction.CompareTo(other.Direction);
        }

        /// <summary>
        /// Получение хеш-кода прямой.
        /// </summary>
        /// <returns>Хеш-код прямой.</returns>
        public override int GetHashCode()
        {
            return HashCode.Combine(Position, Direction);
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Текстовое представление прямой.</returns>
        public override string ToString()
        {
            return ToString(DefaultFormat, CultureInfo.CurrentCulture);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с указанным форматом компонент.
        /// </summary>
        /// <param name="format">Формат компонент.</param>
        /// <returns>Текстовое представление прямой.</returns>
        public string ToString(string? format)
        {
            return ToString(format, CultureInfo.CurrentCulture);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с учетом формата и провайдера культуры.
        /// </summary>
        /// <param name="format">Формат компонент.</param>
        /// <param name="formatProvider">Провайдер культуры.</param>
        /// <returns>Текстовое представление прямой.</returns>
        public string ToString(string? format, IFormatProvider? formatProvider)
        {
            var fmt = string.IsNullOrEmpty(format) ? DefaultFormat : format;
            return string.Create(formatProvider,
                $"Pos = {Position.X.ToString(fmt, formatProvider)}, {Position.Y.ToString(fmt, formatProvider)}, {Position.Z.ToString(fmt, formatProvider)}; " +
                $"Dir = {Direction.X.ToString(fmt, formatProvider)}, {Direction.Y.ToString(fmt, formatProvider)}, {Direction.Z.ToString(fmt, formatProvider)}");
        }

        /// <summary>
        /// Форматирование прямой в буфер символов.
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
        /// Сравнение прямых на равенство.
        /// </summary>
        /// <param name="left">Первая прямая.</param>
        /// <param name="right">Вторая прямая.</param>
        /// <returns>Признак равенства прямых.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator ==(Line3<TNumber> left, Line3<TNumber> right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Сравнение прямых на неравенство.
        /// </summary>
        /// <param name="left">Первая прямая.</param>
        /// <param name="right">Вторая прямая.</param>
        /// <returns>Признак неравенства прямых.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator !=(Line3<TNumber> left, Line3<TNumber> right)
        {
            return !left.Equals(right);
        }

        /// <summary>
        /// Лексикографическое сравнение «меньше».
        /// </summary>
        /// <param name="left">Первая прямая.</param>
        /// <param name="right">Вторая прямая.</param>
        /// <returns>Признак того, что первая прямая меньше второй.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <(Line3<TNumber> left, Line3<TNumber> right)
        {
            return left.CompareTo(right) < 0;
        }

        /// <summary>
        /// Лексикографическое сравнение «больше».
        /// </summary>
        /// <param name="left">Первая прямая.</param>
        /// <param name="right">Вторая прямая.</param>
        /// <returns>Признак того, что первая прямая больше второй.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >(Line3<TNumber> left, Line3<TNumber> right)
        {
            return left.CompareTo(right) > 0;
        }

        /// <summary>
        /// Лексикографическое сравнение «меньше или равно».
        /// </summary>
        /// <param name="left">Первая прямая.</param>
        /// <param name="right">Вторая прямая.</param>
        /// <returns>Признак того, что первая прямая меньше второй или равна ей.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <=(Line3<TNumber> left, Line3<TNumber> right)
        {
            return left.CompareTo(right) <= 0;
        }

        /// <summary>
        /// Лексикографическое сравнение «больше или равно».
        /// </summary>
        /// <param name="left">Первая прямая.</param>
        /// <param name="right">Вторая прямая.</param>
        /// <returns>Признак того, что первая прямая больше второй или равна ей.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >=(Line3<TNumber> left, Line3<TNumber> right)
        {
            return left.CompareTo(right) >= 0;
        }
        #endregion

        #region Operators conversion
#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Неявное преобразование в <see cref="UnityEngine.Ray"/>.
        /// </summary>
        /// <param name="line">Прямая.</param>
        /// <returns>Луч, преобразованный из прямой.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator UnityEngine.Ray(Line3<TNumber> line)
        {
            return new UnityEngine.Ray(line.Position, line.Direction);
        }

        /// <summary>
        /// Явное преобразование из <see cref="UnityEngine.Ray"/>.
        /// </summary>
        /// <param name="ray">Луч.</param>
        /// <returns>Прямая, преобразованная из луча.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static explicit operator Line3<TNumber>(UnityEngine.Ray ray)
        {
            return new Line3<TNumber>(ray);
        }
#endif
        #endregion

        #region Main methods
        /// <summary>
        /// Возвращает копию прямой с измененной позицией.
        /// </summary>
        /// <param name="position">Новая позиция точки на прямой.</param>
        /// <returns>Копия прямой с измененной позицией.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line3<TNumber> WithPosition(in Vector3<TNumber> position) => new(position, Direction);

        /// <summary>
        /// Возвращает копию прямой с измененным направлением.
        /// </summary>
        /// <param name="direction">Новое направление прямой.</param>
        /// <returns>Копия прямой с измененным направлением.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line3<TNumber> WithDirection(in Vector3<TNumber> direction) => new(Position, direction);

        /// <summary>
        /// Возвращает прямую с нормализованным вектором направления.
        /// </summary>
        /// <returns>Прямая с нормализованным вектором направления.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line3<TNumber> Normalized() => new(Position, Direction.Normalized);

        /// <summary>
        /// Возвращает прямую с противоположным направлением.
        /// </summary>
        /// <returns>Прямая с противоположным направлением.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line3<TNumber> Reversed() => new(Position, -Direction);

        /// <summary>
        /// Возвращает прямую, смещенную на заданный вектор.
        /// </summary>
        /// <param name="offset">Вектор смещения.</param>
        /// <returns>Смещенная прямая.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line3<TNumber> Offset(in Vector3<TNumber> offset) => new(Position + offset, Direction);

        /// <summary>
        /// Получение точки на прямой по параметру смещения от <see cref="Position"/>.
        /// </summary>
        /// <param name="distance">Смещение вдоль вектора направления (может быть отрицательным).</param>
        /// <returns>Точка на прямой.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector3<TNumber> GetPoint(TNumber distance)
        {
            return ComputePoint(double.CreateChecked(distance));
        }

        /// <summary>
        /// Вычисление параметра проекции точки на прямую (расстояния вдоль направления от <see cref="Position"/>,
        /// если <see cref="Direction"/> единичный).
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Параметр проекции или ноль, если прямая вырождена.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber ProjectParameter(in Vector3<TNumber> point)
        {
            return TNumber.CreateChecked(ComputeProjectParameter(in point));
        }

        /// <summary>
        /// Отражение точки относительно прямой.
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Отраженная точка.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector3<TNumber> ReflectPoint(in Vector3<TNumber> point)
        {
            var closest = ClosestPoint(in point);
            return closest + closest - point;
        }

        /// <summary>
        /// Трансформация прямой аффинной матрицей (позиция — с учетом переноса, направление — без переноса).
        /// </summary>
        /// <param name="matrix">Матрица трансформации.</param>
        /// <returns>Трансформированная прямая.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line3<TNumber> Transform(in Matrix4x4<TNumber> matrix)
        {
            return new Line3<TNumber>(matrix.TransformPoint(in Position), matrix.TransformVector(in Direction));
        }

        /// <summary>
        /// Аппроксимация равенства двух прямых.
        /// </summary>
        /// <param name="other">Прямая для сравнения.</param>
        /// <param name="epsilon">Погрешность.</param>
        /// <returns>Признак приблизительного равенства двух прямых.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Approximately(in Line3<TNumber> other, TNumber epsilon)
        {
            return Approximately(in this, in other, epsilon);
        }

        /// <summary>
        /// Аппроксимация равенства двух прямых с рабочим геометрическим эпсилоном (<c>Epsilon</c>).
        /// </summary>
        /// <param name="other">Прямая для сравнения.</param>
        /// <returns>Признак приблизительного равенства двух прямых.</returns>
        public bool ApproximatelyWithEpsilon(in Line3<TNumber> other)
        {
            return Position.X.ApproximatelyWithEpsilon(other.Position.X) &&
                   Position.Y.ApproximatelyWithEpsilon(other.Position.Y) &&
                   Position.Z.ApproximatelyWithEpsilon(other.Position.Z) &&
                   Direction.X.ApproximatelyWithEpsilon(other.Direction.X) &&
                   Direction.Y.ApproximatelyWithEpsilon(other.Direction.Y) &&
                   Direction.Z.ApproximatelyWithEpsilon(other.Direction.Z);
        }

        /// <summary>
        /// Сериализация прямой в строку формата "PosX;PosY;PosZ;DirX;DirY;DirZ".
        /// </summary>
        /// <returns>Строка формата "PosX;PosY;PosZ;DirX;DirY;DirZ".</returns>
        public string SerializeToString()
        {
            return string.Create(CultureInfo.InvariantCulture,
                $"{Position.X};{Position.Y};{Position.Z};{Direction.X};{Direction.Y};{Direction.Z}");
        }

        /// <summary>
        /// Вычисление параметра проекции точки на прямую (расстояния вдоль направления от <see cref="Position"/>,
        /// если <see cref="Direction"/> единичный).
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Параметр проекции или ноль, если прямая вырождена.</returns>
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

            return ((vx * dx) + (vy * dy) + (vz * dz)) / dirSqrLength;
        }

        /// <summary>
        /// Вычисление точки на прямой по параметру смещения от <see cref="Position"/>.
        /// </summary>
        /// <param name="distance">Смещение вдоль вектора направления (может быть отрицательным).</param>
        /// <returns>Точка на прямой.</returns>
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
        /// Вычисление ближайшей точки на прямой (ортогональной проекции) к заданной точке.
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Проекция точки на прямую или <see cref="Position"/>, если прямая вырождена.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector3<TNumber> ClosestPoint(in Vector3<TNumber> point)
        {
            return ComputePoint(ComputeProjectParameter(in point));
        }

        /// <summary>
        /// Вычисление квадрата кратчайшего расстояния от точки до прямой.
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Квадрат расстояния от точки до прямой.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber SqrDistanceToPoint(in Vector3<TNumber> point)
        {
            var closest = ClosestPoint(in point);
            return Vector3<TNumber>.SqrDistance(in point, in closest);
        }

        /// <summary>
        /// Вычисление кратчайшего (перпендикулярного) расстояния от точки до прямой.
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Расстояние от точки до прямой.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber DistanceToPoint(in Vector3<TNumber> point)
        {
            return TNumber.CreateChecked(Math.Sqrt(double.CreateChecked(SqrDistanceToPoint(in point))));
        }

        /// <summary>
        /// Вычисление квадрата кратчайшего расстояния между прямыми.
        /// </summary>
        /// <param name="other">Вторая прямая.</param>
        /// <returns>Квадрат расстояния между прямыми.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber SqrDistanceToLine(in Line3<TNumber> other)
        {
            ClosestPoints(in this, in other, out var pointOnThis, out var pointOnOther);
            return Vector3<TNumber>.SqrDistance(in pointOnThis, in pointOnOther);
        }

        /// <summary>
        /// Вычисление кратчайшего расстояния между прямыми.
        /// </summary>
        /// <param name="other">Вторая прямая.</param>
        /// <returns>Расстояние между прямыми.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber DistanceToLine(in Line3<TNumber> other)
        {
            return TNumber.CreateChecked(Math.Sqrt(double.CreateChecked(SqrDistanceToLine(in other))));
        }

        /// <summary>
        /// Проверка принадлежности точки прямой с заданной погрешностью.
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <param name="epsilon">Допустимое расстояние от точки до прямой.</param>
        /// <returns>Признак принадлежности точки прямой.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(in Vector3<TNumber> point, TNumber epsilon)
        {
            return SqrDistanceToPoint(in point) <= epsilon * epsilon;
        }

        /// <summary>
        /// Поиск ближайших точек между этой прямой и другой прямой.
        /// </summary>
        /// <param name="other">Другая прямая.</param>
        /// <param name="thisPoint">Первая ближайшая точка.</param>
        /// <param name="otherPoint">Вторая ближайшая точка.</param>
        /// <returns>
        /// <see langword="true"/>, если прямые не параллельны и решение единственно;
        /// <see langword="false"/>, если прямые параллельны или вырождены.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ClosestPoints(in Line3<TNumber> other, out Vector3<TNumber> thisPoint, out Vector3<TNumber> otherPoint)
            => ClosestPoints(in this, in other, out thisPoint, out otherPoint);

        /// <summary>
        /// Поиск ближайших точек между этой прямой и сферой.
        /// </summary>
        /// <param name="sphere">Сфера.</param>
        /// <param name="linePoint">Точка проекции на линии.</param>
        /// <param name="spherePoint">Точка проекции на сфере.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ClosestPoints(in Sphere3<TNumber> sphere, out Vector3<TNumber> linePoint, out Vector3<TNumber> spherePoint)
            => ClosestPoints(in this, in sphere, out linePoint, out spherePoint);

        /// <summary>
        /// Вычисление минимального расстояния между этой прямой и сферой.
        /// </summary>
        /// <param name="sphere">Сфера.</param>
        /// <returns>Минимальное расстояние между этой прямой и сферой.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber Distance(in Sphere3<TNumber> sphere) => Distance(in this, in sphere);

        /// <summary>
        /// Проверка пересечения этой прямой с другой прямой.
        /// </summary>
        /// <param name="other">Другая прямая.</param>
        /// <param name="intersection">Точка пересечения.</param>
        /// <returns>Признак пересечения этой прямой с другой прямой.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryIntersect(in Line3<TNumber> other, out Vector3<TNumber> intersection)
            => TryIntersect(in this, in other, out intersection);

        /// <summary>
        /// Проверка пересечения этой прямой с другой прямой с возвратом полной информации.
        /// </summary>
        /// <param name="other">Другая прямая.</param>
        /// <param name="hit">Полная информация о пересечении.</param>
        /// <returns>Признак пересечения этой прямой с другой прямой.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryIntersect(in Line3<TNumber> other, out TIntersectHit3D<TNumber> hit)
            => TryIntersect(in this, in other, out hit);

        /// <summary>
        /// Проверка пересечения этой прямой со сферой с возвратом полной информации.
        /// </summary>
        /// <param name="sphere">Сфера.</param>
        /// <param name="hit">Полная информация о пересечении.</param>
        /// <returns>Признак пересечения этой прямой со сферой.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryIntersect(in Sphere3<TNumber> sphere, out TIntersectHit3D<TNumber> hit)
            => TryIntersect(in this, in sphere, out hit);
        #endregion

        #region Convert methods
        /// <summary>
        /// Преобразование в прямую другого числового типа.
        /// </summary>
        /// <typeparam name="TTarget">Целевой числовой тип.</typeparam>
        /// <returns>Прямая с координатами типа <typeparamref name="TTarget"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line3<TTarget> Cast<TTarget>() where TTarget : unmanaged, INumber<TTarget>
        {
            return new Line3<TTarget>(Position.Cast<TTarget>(), Direction.Cast<TTarget>());
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Преобразование в луч <see cref="UnityEngine.Ray"/>.
        /// </summary>
        /// <returns>Луч, преобразованный из прямой.</returns>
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
