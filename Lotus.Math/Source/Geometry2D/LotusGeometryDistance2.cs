using System;
using System.Numerics;

namespace Lotus.Maths
{
    /** \addtogroup MathGeometry2D
    *@{*/
    /// <summary>
    /// Статический класс, реализующий обобщённые методы вычисления расстояний между геометрическими примитивами в 2D.
    /// </summary>
    /// <remarks>
    /// Минимальное расстояние между двумя фигурами — это длина кратчайшего отрезка,
    /// соединяющего точку первой фигуры с точкой второй.
    /// Если фигуры пересекаются, касаются или совпадают, это расстояние равно нулю.
    /// Для окружностей в методах <see cref="LineCircle"/>, <see cref="RayCircle"/> и <see cref="SegmentCircle"/>
    /// нуль означает пересечение с кругом (включая внутренность).
    /// Метод <see cref="CircleCircle"/> возвращает знаковое расстояние между контурами:
    /// положительное при раздельном положении и отрицательное при пересечении.
    /// Расстояния от точки до одиночных примитивов
    /// реализованы непосредственно как методы <c>DistanceToPoint</c> / <c>SignedDistance</c> соответствующих структур.
    /// </remarks>
    public static class XDistance2
    {
        #region Line - Line
        /// <summary>
        /// Вычисление минимального расстояния между двумя прямыми.
        /// </summary>
        /// <remarks>
        /// На плоскости две непараллельные прямые всегда пересекаются, поэтому расстояние между ними равно нулю.
        /// Для параллельных прямых результат равен длине общего перпендикуляра — постоянному зазору между ними.
        /// Если прямые совпадают, расстояние равно нулю.
        /// </remarks>
        /// <typeparam name="TNumber">Числовой тип координат.</typeparam>
        /// <param name="lineA">Первая прямая.</param>
        /// <param name="lineB">Вторая прямая.</param>
        /// <returns>Минимальное расстояние между двумя прямыми.</returns>
        public static TNumber LineLine<TNumber>(in Line2<TNumber> lineA, in Line2<TNumber> lineB)
            where TNumber : unmanaged, INumber<TNumber>
        {
            if (Math.Abs(Vector2<TNumber>.DotPerp(in lineA.Direction, in lineB.Direction)) > XMathConstants<TNumber>.ZeroTolerance)
            {
                return TNumber.Zero;
            }

            return lineB.DistanceToPoint(in lineA.Position);
        }
        #endregion

        #region Line - Ray
        /// <summary>
        /// Вычисление минимального расстояния между прямой и лучом.
        /// </summary>
        /// <remarks>
        /// Результат — расстояние между ближайшей точкой на прямой и ближайшей точкой на луче.
        /// Если луч пересекает прямую, в том числе своим началом, расстояние равно нулю.
        /// Луч ограничен началом, поэтому пересечение прямой с продолжением луча назад не считается:
        /// ближайшей точкой луча тогда становится его начало, а на прямой — проекция этого начала.
        /// Если луч параллелен прямой, расстояние постоянно вдоль луча и равно расстоянию от начала луча до прямой.
        /// </remarks>
        /// <typeparam name="TNumber">Числовой тип координат.</typeparam>
        /// <param name="line">Прямая.</param>
        /// <param name="ray">Луч.</param>
        /// <returns>Минимальное расстояние между прямой и лучом (0, если пересекаются).</returns>
        public static double LineRay<TNumber>(in Line2<TNumber> line, in Ray2<TNumber> ray)
            where TNumber : unmanaged, INumber<TNumber>
        {
            XClosest2.LineRay(in line, in ray, out var linePoint, out var rayPoint);
            return double.CreateChecked(Vector2<TNumber>.Distance(in linePoint, in rayPoint));
        }
        #endregion

        #region Line - Segment
        /// <summary>
        /// Вычисление минимального расстояния между прямой и отрезком.
        /// </summary>
        /// <remarks>
        /// Результат — расстояние между ближайшей точкой на прямой и ближайшей точкой на отрезке.
        /// Если отрезок пересекает прямую, касается её или лежит на ней, расстояние равно нулю.
        /// Если отрезок целиком лежит по одну сторону от прямой, ближайшей точкой отрезка является тот его конец,
        /// который расположен ближе к прямой; на прямой берётся проекция этого конца.
        /// </remarks>
        /// <typeparam name="TNumber">Числовой тип координат.</typeparam>
        /// <param name="line">Прямая.</param>
        /// <param name="segment">Отрезок.</param>
        /// <returns>Минимальное расстояние между прямой и отрезком.</returns>
        public static double LineSegment<TNumber>(in Line2<TNumber> line, in Segment2<TNumber> segment)
            where TNumber : unmanaged, INumber<TNumber>
        {
            XClosest2.LineSegment(in line, in segment, out var linePoint, out var segmentPoint);
            return double.CreateChecked(Vector2<TNumber>.Distance(in linePoint, in segmentPoint));
        }
        #endregion

        #region Line - Circle
        /// <summary>
        /// Вычисление минимального расстояния между прямой и окружностью (0, если пересекаются).
        /// </summary>
        /// <remarks>
        /// Результат — зазор между прямой и контуром окружности.
        /// Если прямая пересекает круг, касается окружности или проходит через внутренность круга, расстояние равно нулю.
        /// Если прямая целиком лежит снаружи круга, расстояние равно разности
        /// между расстоянием от центра окружности до прямой и радиусом.
        /// </remarks>
        /// <typeparam name="TNumber">Числовой тип координат.</typeparam>
        /// <param name="line">Прямая.</param>
        /// <param name="circle">Окружность.</param>
        /// <returns>Минимальное расстояние между прямой и окружностью.</returns>
        public static TNumber LineCircle<TNumber>(in Line2<TNumber> line, in Circle2<TNumber> circle)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var dist = double.CreateChecked(line.DistanceToPoint(in circle.Center)) - double.CreateChecked(circle.Radius);
            return TNumber.CreateChecked(dist <= 0.0 ? 0.0 : dist);
        }
        #endregion

        #region Ray - Ray
        /// <summary>
        /// Вычисление минимального расстояния между двумя лучами.
        /// </summary>
        /// <remarks>
        /// Результат — расстояние между ближайшей точкой первого луча и ближайшей точкой второго луча.
        /// Если лучи пересекаются, касаются началами или один луч проходит через начало другого, расстояние равно нулю.
        /// Если лучи не пересекаются, кратчайший отрезок соединяет начало одного луча с ближайшей точкой другого луча.
        /// Продолжения лучей назад от их начал в расчёт не входят.
        /// </remarks>
        /// <typeparam name="TNumber">Числовой тип координат.</typeparam>
        /// <param name="rayA">Первый луч.</param>
        /// <param name="rayB">Второй луч.</param>
        /// <returns>Минимальное расстояние между двумя лучами (0, если пересекаются).</returns>
        public static double RayRay<TNumber>(in Ray2<TNumber> rayA, in Ray2<TNumber> rayB)
            where TNumber : unmanaged, INumber<TNumber>
        {
            XClosest2.RayRay(in rayA, in rayB, out var pointA, out var pointB);
            return double.CreateChecked(Vector2<TNumber>.Distance(in pointA, in pointB));
        }
        #endregion

        #region Ray - Segment
        /// <summary>
        /// Вычисление минимального расстояния между лучом и отрезком.
        /// </summary>
        /// <remarks>
        /// Результат — расстояние между ближайшей точкой на луче и ближайшей точкой на отрезке.
        /// Если луч и отрезок пересекаются, касаются или начало луча лежит на отрезке, расстояние равно нулю.
        /// Если пересечения нет, кратчайший отрезок соединяет либо начало луча с отрезком,
        /// либо один из концов отрезка с лучом.
        /// Продолжение луча назад от начала в расчёт не входит.
        /// </remarks>
        /// <typeparam name="TNumber">Числовой тип координат.</typeparam>
        /// <param name="ray">Луч.</param>
        /// <param name="segment">Отрезок.</param>
        /// <returns>Минимальное расстояние между лучом и отрезком (0, если пересекаются).</returns>
        public static double RaySegment<TNumber>(in Ray2<TNumber> ray, in Segment2<TNumber> segment)
            where TNumber : unmanaged, INumber<TNumber>
        {
            XClosest2.RaySegment(in ray, in segment, out var rayPoint, out var segmentPoint);
            return double.CreateChecked(Vector2<TNumber>.Distance(in rayPoint, in segmentPoint));
        }
        #endregion

        #region Ray - Circle
        /// <summary>
        /// Вычисление минимального расстояния между лучом и окружностью (0, если пересекаются).
        /// </summary>
        /// <remarks>
        /// Результат — зазор между лучом и контуром окружности.
        /// Если луч пересекает круг, касается окружности или начинается внутри круга, расстояние равно нулю.
        /// Если луч целиком лежит снаружи круга, расстояние равно разности
        /// между расстоянием от центра окружности до луча и радиусом.
        /// Ближайшей точкой луча в этом случае является либо его начало, либо проекция центра окружности на луч.
        /// </remarks>
        /// <typeparam name="TNumber">Числовой тип координат.</typeparam>
        /// <param name="ray">Луч.</param>
        /// <param name="circle">Окружность.</param>
        /// <returns>Минимальное расстояние между лучом и окружностью.</returns>
        public static double RayCircle<TNumber>(in Ray2<TNumber> ray, in Circle2<TNumber> circle)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var dist = double.CreateChecked(ray.DistanceToPoint(in circle.Center)) - double.CreateChecked(circle.Radius);
            return dist <= 0.0 ? 0.0 : dist;
        }
        #endregion

        #region Segment - Segment
        /// <summary>
        /// Вычисление минимального расстояния между двумя отрезками.
        /// </summary>
        /// <remarks>
        /// Результат — расстояние между ближайшей точкой первого отрезка и ближайшей точкой второго отрезка.
        /// Если отрезки пересекаются, касаются концами или частично совпадают, расстояние равно нулю.
        /// Если пересечения нет, кратчайший отрезок соединяет конец одного отрезка с ближайшей точкой другого отрезка.
        /// </remarks>
        /// <typeparam name="TNumber">Числовой тип координат.</typeparam>
        /// <param name="segment1">Первый отрезок.</param>
        /// <param name="segment2">Второй отрезок.</param>
        /// <returns>Минимальное расстояние между двумя отрезками (0, если пересекаются).</returns>
        public static double SegmentSegment<TNumber>(in Segment2<TNumber> segment1, in Segment2<TNumber> segment2)
            where TNumber : unmanaged, INumber<TNumber>
        {
            XClosest2.SegmentSegment(in segment1, in segment2, out var point1, out var point2);
            return double.CreateChecked(Vector2<TNumber>.Distance(in point1, in point2));
        }
        #endregion

        #region Segment - Circle
        /// <summary>
        /// Вычисление минимального расстояния между отрезком и окружностью (0, если пересекаются).
        /// </summary>
        /// <remarks>
        /// Результат — зазор между отрезком и контуром окружности.
        /// Если отрезок пересекает круг, касается окружности или целиком лежит внутри круга, расстояние равно нулю.
        /// Если отрезок целиком лежит снаружи круга, расстояние равно разности
        /// между расстоянием от центра окружности до отрезка и радиусом.
        /// Ближайшей точкой отрезка в этом случае является либо один из его концов, либо проекция центра окружности на отрезок.
        /// </remarks>
        /// <typeparam name="TNumber">Числовой тип координат.</typeparam>
        /// <param name="segment">Отрезок.</param>
        /// <param name="circle">Окружность.</param>
        /// <returns>Минимальное расстояние между отрезком и окружностью.</returns>
        public static TNumber SegmentCircle<TNumber>(in Segment2<TNumber> segment, in Circle2<TNumber> circle)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var dist = double.CreateChecked(segment.DistanceToPoint(in circle.Center)) - double.CreateChecked(circle.Radius);
            return TNumber.CreateChecked(dist <= 0.0 ? 0.0 : dist);
        }
        #endregion

        #region Circle - Circle
        /// <summary>
        /// Вычисление знакового расстояния между двумя окружностями.
        /// </summary>
        /// <remarks>
        /// Результат равен расстоянию между центрами минус оба радиуса.
        /// Положительное значение — длина зазора между контурами, когда круги лежат раздельно.
        /// Нуль — внешнее касание окружностей.
        /// Отрицательное значение — круги пересекаются, касаются внутренне или один лежит внутри другого;
        /// модуль этого значения показывает, насколько нужно раздвинуть центры, чтобы контуры перестали пересекаться.
        /// </remarks>
        /// <typeparam name="TNumber">Числовой тип координат.</typeparam>
        /// <param name="circleA">Первая окружность.</param>
        /// <param name="circleB">Вторая окружность.</param>
        /// <returns>
        /// Положительное значение, если окружности не пересекаются;
        /// отрицательное (глубина проникновения), если пересекаются.
        /// </returns>
        public static double CircleCircle<TNumber>(in Circle2<TNumber> circleA, in Circle2<TNumber> circleB)
            where TNumber : unmanaged, INumber<TNumber>
        {
            return double.CreateChecked(Vector2<TNumber>.Distance(in circleA.Center, in circleB.Center))
                 - double.CreateChecked(circleA.Radius)
                 - double.CreateChecked(circleB.Radius);
        }
        #endregion
    }
    /**@}*/
}
