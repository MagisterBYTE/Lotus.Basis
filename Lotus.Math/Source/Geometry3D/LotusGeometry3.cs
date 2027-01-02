using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;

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
