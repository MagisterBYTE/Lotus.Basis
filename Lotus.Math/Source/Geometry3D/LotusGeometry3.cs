using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Lotus.Maths
{
    /**
     * \defgroup MathGeometry3D Подсистема 3D геометрии
     * \ingroup Math
     * \brief Подсистема 3D геометрии реализует работу с геометрическими данными в 3D пространстве.
     * \details Сюда входят математические структуры данных для работы в 3D пространстве, алгоритмы поиска
        ближайших точек, проекции, пересечения и вычисления дистанции для основных геометрических тел/примитивов.
     * @{
     */
    /// <summary>
    /// Тип пересечения в 3D пространстве.
    /// </summary>
    public enum TIntersectType3D
    {
        /// <summary>
        /// Пересечения нет.
        /// </summary>
        None,

        /// <summary>
        /// Линии, лучи или отрезки параллельны / коллинеарны.
        /// </summary>
        Parallel,

        /// <summary>
        /// Пересечения представляет собой точку.
        /// Обычно пересечения луча с геометрическими объектами.
        /// </summary>
        Point,

        /// <summary>
        /// Пересечения представляет собой сегмент.
        /// </summary>
        Segment,

        /// <summary>
        /// Пересечения представляет собой луч.
        /// </summary>
        Ray,

        /// <summary>
        /// Пересечения представляет собой линию.
        /// </summary>
        Line,

        /// <summary>
        /// Пересечения представляет собой полигон.
        /// </summary>
        Polygon,

        /// <summary>
        /// Пересечения представляет собой плоскость.
        /// </summary>
        Plane,

        /// <summary>
        /// Другой тип пересечения.
        /// </summary>
        Other
    }

    /// <summary>
    /// Обобщённая структура для хранения информации о пересечении в 3D пространстве.
    /// </summary>
    /// <typeparam name="TNumber">Числовой тип координат.</typeparam>
    [Serializable]
    [StructLayout(LayoutKind.Sequential)]
    public readonly struct TIntersectHit3D<TNumber> : IEquatable<TIntersectHit3D<TNumber>>
        where TNumber : unmanaged, INumber<TNumber>
    {
        #region Static methods
        /// <summary>
        /// Нет пересечения.
        /// </summary>
        /// <returns>Информация о пересечении.</returns>
        public static TIntersectHit3D<TNumber> None()
            => new(TIntersectType3D.None, Vector3<TNumber>.Zero, TNumber.Zero, Vector3<TNumber>.Zero, TNumber.Zero, Vector3<TNumber>.Zero);

        /// <summary>
        /// Линии, лучи или отрезки параллельны / совпадают.
        /// </summary>
        /// <returns>Информация о пересечении.</returns>
        public static TIntersectHit3D<TNumber> Parallel()
            => new(TIntersectType3D.Parallel, Vector3<TNumber>.Zero, TNumber.Zero, Vector3<TNumber>.Zero, TNumber.Zero, Vector3<TNumber>.Zero);

        /// <summary>
        /// Пересечения представляет собой точку.
        /// </summary>
        /// <param name="point">Точка пересечения.</param>
        /// <param name="distance">Дистанция пересечения.</param>
        /// <returns>Информация о пересечении.</returns>
        public static TIntersectHit3D<TNumber> Point(in Vector3<TNumber> point, TNumber distance = default)
            => new(TIntersectType3D.Point, point, distance, Vector3<TNumber>.Zero, TNumber.Zero, Vector3<TNumber>.Zero);

        /// <summary>
        /// Пересечения представляет собой отрезок.
        /// </summary>
        /// <param name="point1">Первая точка пересечения.</param>
        /// <param name="point2">Вторая точка пересечения.</param>
        /// <param name="distance1">Первая дистанция (параметр вдоль луча/прямой).</param>
        /// <param name="distance2">Вторая дистанция (параметр вдоль луча/прямой).</param>
        /// <returns>Информация о пересечении.</returns>
        public static TIntersectHit3D<TNumber> Segment(in Vector3<TNumber> point1, in Vector3<TNumber> point2,
            TNumber distance1 = default, TNumber distance2 = default)
            => new(TIntersectType3D.Segment, point1, distance1, point2, distance2, Vector3<TNumber>.Zero);
        #endregion

        #region Fields
        /// <summary>
        /// Тип пересечения.
        /// </summary>
        public readonly TIntersectType3D IntersectType;

        /// <summary>
        /// Первая точка попадания.
        /// </summary>
        public readonly Vector3<TNumber> Point1;

        /// <summary>
        /// Первая дистанция (параметр вдоль луча/прямой).
        /// </summary>
        public readonly TNumber Distance1;

        /// <summary>
        /// Вторая точка попадания.
        /// </summary>
        public readonly Vector3<TNumber> Point2;

        /// <summary>
        /// Вторая дистанция (параметр вдоль луча/прямой).
        /// </summary>
        public readonly TNumber Distance2;

        /// <summary>
        /// Барицентрические координаты.
        /// </summary>
        public readonly Vector3<TNumber> BarycentricCoordinate;
        #endregion

        #region Properties
        /// <summary>
        /// Признак наличия пересечения.
        /// </summary>
        public bool HasIntersection => IntersectType != TIntersectType3D.None;

        /// <summary>
        /// Дистанция.
        /// </summary>
        public TNumber Distance => Distance1;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует информацию о пересечении.
        /// </summary>
        /// <param name="intersectType">Тип пересечения.</param>
        /// <param name="point1">Первая точка пересечения.</param>
        /// <param name="distance1">Первая дистанция (параметр вдоль луча/прямой).</param>
        /// <param name="point2">Вторая точка пересечения.</param>
        /// <param name="distance2">Вторая дистанция (параметр вдоль луча/прямой).</param>
        /// <param name="barycentricCoordinate">Барицентрические координаты.</param>
        public TIntersectHit3D(TIntersectType3D intersectType, Vector3<TNumber> point1, TNumber distance1,
            Vector3<TNumber> point2, TNumber distance2, Vector3<TNumber> barycentricCoordinate)
        {
            IntersectType = intersectType;
            Point1 = point1;
            Distance1 = distance1;
            Point2 = point2;
            Distance2 = distance2;
            BarycentricCoordinate = barycentricCoordinate;
        }
        #endregion

        #region System methods
        /// <summary>
        /// Проверяет равенство двух структур пересечения.
        /// </summary>
        /// <param name="other">Другая структура пересечения для сравнения.</param>
        /// <returns>Признак равенства двух структур пересечения.</returns>
        public bool Equals(TIntersectHit3D<TNumber> other)
            => IntersectType == other.IntersectType
            && Point1 == other.Point1
            && Point2 == other.Point2
            && Distance1.Equals(other.Distance1)
            && Distance2.Equals(other.Distance2)
            && BarycentricCoordinate == other.BarycentricCoordinate;

        /// <summary>
        /// Проверяет равенство двух структур пересечения.
        /// </summary>
        /// <param name="obj">Объект для сравнения.</param>
        /// <returns>Признак равенства двух структур пересечения.</returns>
        public override bool Equals(object? obj) => obj is TIntersectHit3D<TNumber> other && Equals(other);

        /// <summary>
        /// Возвращает хэш-код структуры пересечения.
        /// </summary>
        /// <returns>Хэш-код структуры пересечения.</returns>
        public override int GetHashCode()
            => HashCode.Combine(IntersectType, Point1, Distance1, Point2, Distance2, BarycentricCoordinate);
        #endregion

        #region Operators
        /// <summary>
        /// Проверяет равенство двух структур пересечения.
        /// </summary>
        /// <param name="left">Левая структура пересечения для сравнения.</param>
        /// <param name="right">Правая структура пересечения для сравнения.</param>
        /// <returns>Признак равенства двух структур пересечения.</returns>
        public static bool operator ==(TIntersectHit3D<TNumber> left, TIntersectHit3D<TNumber> right) => left.Equals(right);

        /// <summary>
        /// Проверяет неравенство двух структур пересечения.
        /// </summary>
        /// <param name="left">Левая структура пересечения для сравнения.</param>
        /// <param name="right">Правая структура пересечения для сравнения.</param>
        /// <returns>Признак неравенства двух структур пересечения.</returns>
        public static bool operator !=(TIntersectHit3D<TNumber> left, TIntersectHit3D<TNumber> right) => !left.Equals(right);
        #endregion
    }

    /// <summary>
    /// Статический класс для реализации вспомогательных методов для работы с 3D пространством.
    /// </summary>
    /// <remarks>
    /// <para>
    /// При генерации точек на координатных плоскостях вид на плоскость выбирается так, чтобы соответствующие
    /// координатные оси увеличивались снизу вверх и слева направо (система координат Unity).
    /// </para>
    /// <para>
    /// Все угловые параметры задаются в градусах, вращение осуществляется против часовой стрелки.
    /// </para>
    /// <para>
    /// Первый блок — общие методы на базе Generic Math, второй — методы для типов Unity (обертки над общими методами).
    /// </para>
    /// </remarks>
    public static class XGeometry3
    {
        #region Main methods
        /// <summary>
        /// Знаковый угол между двумя векторами в проекции на плоскость, перпендикулярную оси.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="dirA">Вектор A.</param>
        /// <param name="dirB">Вектор B.</param>
        /// <param name="axis">Ось проекции.</param>
        /// <returns>Угол в градусах [-180, 180] (положительный — поворот от A к B против часовой стрелки, если смотреть с конца оси) или ноль при вырожденных данных.</returns>
        public static TNumber AngleAroundAxis<TNumber>(in Vector3<TNumber> dirA, in Vector3<TNumber> dirB, in Vector3<TNumber> axis)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var ax = double.CreateChecked(axis.X);
            var ay = double.CreateChecked(axis.Y);
            var az = double.CreateChecked(axis.Z);

            var axisSqr = (ax * ax) + (ay * ay) + (az * az);
            if (axisSqr <= XMathConstants.ZeroToleranceSqr_D)
            {
                return TNumber.Zero;
            }

            var invAxis = 1.0 / Math.Sqrt(axisSqr);
            ax *= invAxis;
            ay *= invAxis;
            az *= invAxis;

            var x1 = double.CreateChecked(dirA.X);
            var y1 = double.CreateChecked(dirA.Y);
            var z1 = double.CreateChecked(dirA.Z);
            var dotA = (x1 * ax) + (y1 * ay) + (z1 * az);
            x1 -= dotA * ax;
            y1 -= dotA * ay;
            z1 -= dotA * az;

            var x2 = double.CreateChecked(dirB.X);
            var y2 = double.CreateChecked(dirB.Y);
            var z2 = double.CreateChecked(dirB.Z);
            var dotB = (x2 * ax) + (y2 * ay) + (z2 * az);
            x2 -= dotB * ax;
            y2 -= dotB * ay;
            z2 -= dotB * az;

            var cx = (y1 * z2) - (z1 * y2);
            var cy = (z1 * x2) - (x1 * z2);
            var cz = (x1 * y2) - (y1 * x2);

            var sin = (cx * ax) + (cy * ay) + (cz * az);
            var cos = (x1 * x2) + (y1 * y2) + (z1 * z2);

            return TNumber.CreateChecked(Math.Atan2(sin, cos) * XMathConstants.RadianToDegree_D);
        }

        /// <summary>
        /// Проверка на пересечение луча и треугольника.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="ray">Луч.</param>
        /// <param name="p1">Первая вершина треугольника.</param>
        /// <param name="p2">Вторая вершина треугольника.</param>
        /// <param name="p3">Третья вершина треугольника.</param>
        /// <param name="rayHit">Информация о пересечении.</param>
        /// <returns>Тип пересечения.</returns>
        public static TIntersectType3D RayToTriangle<TNumber>(in Ray3<TNumber> ray, in Vector3<TNumber> p1, in Vector3<TNumber> p2,
            in Vector3<TNumber> p3, out TIntersectHit3D<TNumber> rayHit)
            where TNumber : unmanaged, INumber<TNumber>
        {
            rayHit = TIntersectHit3D<TNumber>.None();

            // Find vectors for two edges sharing vert0
            var edge1 = p2 - p1;
            var edge2 = p3 - p1;

            // Begin calculating determinant - also used to calculate U parameter
            var pvec = Vector3<TNumber>.Cross(in ray.Direction, in edge2);

            // If determinant is near zero, ray lies in plane of triangle
            var det = double.CreateChecked(Vector3<TNumber>.Dot(in edge1, in pvec));

            Vector3<TNumber> tvec;
            if (det > 0.0)
            {
                tvec = ray.Position - p1;
            }
            else
            {
                tvec = p1 - ray.Position;
                det = -det;
            }

            if (det < XMathConstants<TNumber>.Epsilon)
            {
                return TIntersectType3D.None;
            }

            // Calculate U parameter and test bounds
            var u = double.CreateChecked(Vector3<TNumber>.Dot(in tvec, in pvec));
            if (u < 0.0 || u > det)
            {
                return TIntersectType3D.None;
            }

            // Prepare to test V parameter
            var qvec = Vector3<TNumber>.Cross(in tvec, in edge1);

            // Calculate V parameter and test bounds
            var v = double.CreateChecked(Vector3<TNumber>.Dot(in ray.Direction, in qvec));
            if (v < 0.0 || u + v > det)
            {
                return TIntersectType3D.None;
            }

            // Calculate t, scale parameters, ray intersects triangle
            var t = double.CreateChecked(Vector3<TNumber>.Dot(in edge2, in qvec));
            var invertT = 1.0 / det;
            t *= invertT;
            u *= invertT;
            v *= invertT;

            rayHit = new TIntersectHit3D<TNumber>(
                TIntersectType3D.Point,
                ray.GetPoint(TNumber.CreateChecked(t)),
                TNumber.CreateChecked(t),
                Vector3<TNumber>.Zero,
                TNumber.Zero,
                new Vector3<TNumber>(TNumber.CreateChecked(u), TNumber.CreateChecked(v), TNumber.Zero));

            return TIntersectType3D.Point;
        }
        #endregion

        #region Generating points on circle
        /// <summary>
        /// Получение точки на окружности в указанной координатной плоскости.
        /// </summary>
        /// <remarks>
        /// Горизонтальная и вертикальная оси проекции: XZ — X и Z, ZY — Z и Y, XY — X и Y.
        /// </remarks>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="planeType">Координатная плоскость.</param>
        /// <param name="radius">Радиус окружности.</param>
        /// <param name="angle">Угол в градусах.</param>
        /// <returns>Точка на окружности.</returns>
        public static Vector3<TNumber> GetPointOnCircle<TNumber>(TDimensionPlane planeType, TNumber radius, TNumber angle)
            where TNumber : unmanaged, INumber<TNumber>
        {
            return ComputePointOnCircle<TNumber>(planeType, double.CreateChecked(radius), double.CreateChecked(angle));
        }

        /// <summary>
        /// Получение точки на окружности в плоскости XZ (вид сверху).
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="radius">Радиус окружности.</param>
        /// <param name="angle">Угол в градусах.</param>
        /// <returns>Точка на окружности.</returns>
        public static Vector3<TNumber> GetPointOnCircleXZ<TNumber>(TNumber radius, TNumber angle)
            where TNumber : unmanaged, INumber<TNumber>
        {
            return GetPointOnCircle(TDimensionPlane.XZ, radius, angle);
        }

        /// <summary>
        /// Получение точки на окружности в плоскости ZY (вид справа).
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="radius">Радиус окружности.</param>
        /// <param name="angle">Угол в градусах.</param>
        /// <returns>Точка на окружности.</returns>
        public static Vector3<TNumber> GetPointOnCircleZY<TNumber>(TNumber radius, TNumber angle)
            where TNumber : unmanaged, INumber<TNumber>
        {
            return GetPointOnCircle(TDimensionPlane.ZY, radius, angle);
        }

        /// <summary>
        /// Получение точки на окружности в плоскости XY (вид спереди).
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="radius">Радиус окружности.</param>
        /// <param name="angle">Угол в градусах.</param>
        /// <returns>Точка на окружности.</returns>
        public static Vector3<TNumber> GetPointOnCircleXY<TNumber>(TNumber radius, TNumber angle)
            where TNumber : unmanaged, INumber<TNumber>
        {
            return GetPointOnCircle(TDimensionPlane.XY, radius, angle);
        }

        /// <summary>
        /// Получение списка точек на окружности в указанной координатной плоскости.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="planeType">Координатная плоскость.</param>
        /// <param name="radius">Радиус окружности.</param>
        /// <param name="segments">Количество сегментов окружности.</param>
        /// <param name="startAngle">Начальный угол в градусах.</param>
        /// <returns>Список точек.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Количество сегментов меньше или равно нулю.</exception>
        public static List<Vector3<TNumber>> GeneratePointsOnCircle<TNumber>(TDimensionPlane planeType, TNumber radius,
            int segments, TNumber startAngle = default)
            where TNumber : unmanaged, INumber<TNumber>
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(segments);

            var r = double.CreateChecked(radius);
            var start = double.CreateChecked(startAngle);
            var segmentAngle = 360.0 / segments;

            var points = new List<Vector3<TNumber>>(segments);
            for (var i = 0; i < segments; i++)
            {
                points.Add(ComputePointOnCircle<TNumber>(planeType, r, start + (i * segmentAngle)));
            }

            return points;
        }

        /// <summary>
        /// Получение списка точек на окружности в плоскости XZ (вид сверху).
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="radius">Радиус окружности.</param>
        /// <param name="segments">Количество сегментов окружности.</param>
        /// <param name="startAngle">Начальный угол в градусах.</param>
        /// <returns>Список точек.</returns>
        public static List<Vector3<TNumber>> GeneratePointsOnCircleXZ<TNumber>(TNumber radius, int segments, TNumber startAngle = default)
            where TNumber : unmanaged, INumber<TNumber>
        {
            return GeneratePointsOnCircle(TDimensionPlane.XZ, radius, segments, startAngle);
        }

        /// <summary>
        /// Получение списка точек на окружности в плоскости ZY (вид справа).
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="radius">Радиус окружности.</param>
        /// <param name="segments">Количество сегментов окружности.</param>
        /// <param name="startAngle">Начальный угол в градусах.</param>
        /// <returns>Список точек.</returns>
        public static List<Vector3<TNumber>> GeneratePointsOnCircleZY<TNumber>(TNumber radius, int segments, TNumber startAngle = default)
            where TNumber : unmanaged, INumber<TNumber>
        {
            return GeneratePointsOnCircle(TDimensionPlane.ZY, radius, segments, startAngle);
        }

        /// <summary>
        /// Получение списка точек на окружности в плоскости XY (вид спереди).
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="radius">Радиус окружности.</param>
        /// <param name="segments">Количество сегментов окружности.</param>
        /// <param name="startAngle">Начальный угол в градусах.</param>
        /// <returns>Список точек.</returns>
        public static List<Vector3<TNumber>> GeneratePointsOnCircleXY<TNumber>(TNumber radius, int segments, TNumber startAngle = default)
            where TNumber : unmanaged, INumber<TNumber>
        {
            return GeneratePointsOnCircle(TDimensionPlane.XY, radius, segments, startAngle);
        }

        /// <summary>
        /// Вычисление точки на окружности в указанной координатной плоскости.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="planeType">Координатная плоскость.</param>
        /// <param name="radius">Радиус окружности.</param>
        /// <param name="angle">Угол в градусах.</param>
        /// <returns>Точка на окружности.</returns>
        private static Vector3<TNumber> ComputePointOnCircle<TNumber>(TDimensionPlane planeType, double radius, double angle)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var (sin, cos) = Math.SinCos(angle * XMathConstants.DegreeToRadian_D);
            var horizontal = TNumber.CreateChecked(radius * cos);
            var vertical = TNumber.CreateChecked(radius * sin);

            return planeType switch
            {
                TDimensionPlane.XZ => new Vector3<TNumber>(horizontal, TNumber.Zero, vertical),
                TDimensionPlane.ZY => new Vector3<TNumber>(TNumber.Zero, vertical, horizontal),
                TDimensionPlane.XY => new Vector3<TNumber>(horizontal, vertical, TNumber.Zero),
                _ => throw new ArgumentOutOfRangeException(nameof(planeType), $"The plane type <{planeType}> is not supported.")
            };
        }
        #endregion

        #region Generating points on sphere
        /// <summary>
        /// Получение точки на сфере в географической системе координат.
        /// </summary>
        /// <remarks>
        /// Экватор расположен в плоскости XZ, высота — по координате Y, нулевая долгота — направление оси Z.
        /// </remarks>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="radius">Радиус сферы.</param>
        /// <param name="horizontalAngle">Горизонтальный угол (долгота) в градусах [0, 360).</param>
        /// <param name="verticalAngle">Вертикальный угол (широта) в градусах [-90, 90].</param>
        /// <returns>Точка на сфере.</returns>
        public static Vector3<TNumber> GetPointOnSphere<TNumber>(TNumber radius, TNumber horizontalAngle, TNumber verticalAngle)
            where TNumber : unmanaged, INumber<TNumber>
        {
            return GetPointOnSpheroid(radius, radius, horizontalAngle, verticalAngle);
        }

        /// <summary>
        /// Получение точки на сфероиде в географической системе координат.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="radius">Экваториальный радиус сфероида.</param>
        /// <param name="height">Полярная полуось (высота) сфероида.</param>
        /// <param name="horizontalAngle">Горизонтальный угол (долгота) в градусах [0, 360).</param>
        /// <param name="verticalAngle">Вертикальный угол (широта) в градусах [-90, 90].</param>
        /// <returns>Точка на сфероиде.</returns>
        public static Vector3<TNumber> GetPointOnSpheroid<TNumber>(TNumber radius, TNumber height, TNumber horizontalAngle, TNumber verticalAngle)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var (sinHorizontal, cosHorizontal) = Math.SinCos(double.CreateChecked(horizontalAngle) * XMathConstants.DegreeToRadian_D);
            var (sinVertical, cosVertical) = Math.SinCos(double.CreateChecked(verticalAngle) * XMathConstants.DegreeToRadian_D);
            var r = double.CreateChecked(radius);

            return new Vector3<TNumber>(
                TNumber.CreateChecked(r * sinHorizontal * cosVertical),
                TNumber.CreateChecked(double.CreateChecked(height) * sinVertical),
                TNumber.CreateChecked(r * cosHorizontal * cosVertical));
        }

        /// <summary>
        /// Получение точки на каплевидной поверхности в географической системе координат.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="radius">Радиус.</param>
        /// <param name="height">Высота.</param>
        /// <param name="horizontalAngle">Горизонтальный угол (долгота) в градусах [0, 360).</param>
        /// <param name="verticalAngle">Вертикальный угол (широта) в градусах [-90, 90].</param>
        /// <returns>Точка на каплевидной поверхности.</returns>
        public static Vector3<TNumber> GetPointOnTeardrop<TNumber>(TNumber radius, TNumber height, TNumber horizontalAngle, TNumber verticalAngle)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var (sinHorizontal, cosHorizontal) = Math.SinCos(double.CreateChecked(horizontalAngle) * XMathConstants.DegreeToRadian_D);
            var (sinVertical, cosVertical) = Math.SinCos(double.CreateChecked(verticalAngle) * XMathConstants.DegreeToRadian_D);
            var teardrop = (1.0 - sinVertical) * cosVertical * 0.5;
            var r = double.CreateChecked(radius);

            return new Vector3<TNumber>(
                TNumber.CreateChecked(r * sinHorizontal * teardrop),
                TNumber.CreateChecked(double.CreateChecked(height) * sinVertical),
                TNumber.CreateChecked(r * cosHorizontal * teardrop));
        }
        #endregion

        #region Generating texture coordinates
        /// <summary>
        /// Получение координат текстурной развертки на окружности.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="angle">Угол в градусах.</param>
        /// <returns>Текстурные координаты в диапазоне [0, 1].</returns>
        public static Vector2<TNumber> GetMapUVOnCircle<TNumber>(TNumber angle)
            where TNumber : unmanaged, INumber<TNumber>
        {
            return ComputeMapUVOnCircle<TNumber>(double.CreateChecked(angle));
        }

        /// <summary>
        /// Получение списка координат текстурной развертки на окружности.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="segments">Количество сегментов окружности.</param>
        /// <param name="startAngle">Начальный угол в градусах.</param>
        /// <returns>Список текстурных координат.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Количество сегментов меньше или равно нулю.</exception>
        public static List<Vector2<TNumber>> GetMapUVsOnCircle<TNumber>(int segments, TNumber startAngle = default)
            where TNumber : unmanaged, INumber<TNumber>
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(segments);

            var start = double.CreateChecked(startAngle);
            var segmentAngle = 360.0 / segments;

            var uvs = new List<Vector2<TNumber>>(segments);
            for (var i = 0; i < segments; i++)
            {
                uvs.Add(ComputeMapUVOnCircle<TNumber>(start + (i * segmentAngle)));
            }

            return uvs;
        }

        /// <summary>
        /// Получение координат текстурной развертки из сферических координат.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="theta">Угол между осью Y и отрезком от начала координат до точки в градусах [0, 180].</param>
        /// <param name="phi">Угол между осью Z и проекцией отрезка на плоскость XZ в градусах [0, 360).</param>
        /// <returns>Текстурные координаты в диапазоне [0, 1].</returns>
        public static Vector2<TNumber> GetMapUVFromSpherical<TNumber>(TNumber theta, TNumber phi)
            where TNumber : unmanaged, INumber<TNumber>
        {
            return new Vector2<TNumber>(
                TNumber.CreateChecked(double.CreateChecked(phi) / 360.0),
                TNumber.CreateChecked(double.CreateChecked(theta) / 180.0));
        }

        /// <summary>
        /// Вычисление текстурных координат на окружности.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="angle">Угол в градусах.</param>
        /// <returns>Текстурные координаты в диапазоне [0, 1].</returns>
        private static Vector2<TNumber> ComputeMapUVOnCircle<TNumber>(double angle)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var (sin, cos) = Math.SinCos(angle * XMathConstants.DegreeToRadian_D);
            return new Vector2<TNumber>(
                TNumber.CreateChecked((0.5 * sin) + 0.5),
                TNumber.CreateChecked((0.5 * cos) + 0.5));
        }
        #endregion

#if UNITY_2017_1_OR_NEWER
        #region Unity methods
        /// <summary>
        /// Знаковый угол между двумя векторами в проекции на плоскость, перпендикулярную оси.
        /// </summary>
        /// <param name="dirA">Вектор A.</param>
        /// <param name="dirB">Вектор B.</param>
        /// <param name="axis">Ось проекции.</param>
        /// <returns>Угол в градусах [-180, 180] (положительный — поворот от A к B против часовой стрелки, если смотреть с конца оси) или ноль при вырожденных данных.</returns>
        public static float AngleAroundAxis(UnityEngine.Vector3 dirA, UnityEngine.Vector3 dirB, UnityEngine.Vector3 axis)
        {
            return AngleAroundAxis((Vector3<float>)dirA, (Vector3<float>)dirB, (Vector3<float>)axis);
        }

        /// <summary>
        /// Вращение вектора на окружности в плоскости XZ (вид сверху).
        /// </summary>
        /// <param name="radius">Радиус окружности.</param>
        /// <param name="angle">Угол в градусах.</param>
        /// <returns>Точка на окружности.</returns>
        public static UnityEngine.Vector3 RotationVectorXZ(float radius, float angle)
        {
            return GetPointOnCircle(TDimensionPlane.XZ, radius, angle);
        }

        /// <summary>
        /// Вращение вектора на окружности в плоскости ZY (вид справа).
        /// </summary>
        /// <param name="radius">Радиус окружности.</param>
        /// <param name="angle">Угол в градусах.</param>
        /// <returns>Точка на окружности.</returns>
        public static UnityEngine.Vector3 RotationVectorZY(float radius, float angle)
        {
            return GetPointOnCircle(TDimensionPlane.ZY, radius, angle);
        }

        /// <summary>
        /// Вращение вектора на окружности в плоскости XY (вид спереди).
        /// </summary>
        /// <param name="radius">Радиус окружности.</param>
        /// <param name="angle">Угол в градусах.</param>
        /// <returns>Точка на окружности.</returns>
        public static UnityEngine.Vector3 RotationVectorXY(float radius, float angle)
        {
            return GetPointOnCircle(TDimensionPlane.XY, radius, angle);
        }
        #endregion
#endif
    }
    /**@}*/
}
