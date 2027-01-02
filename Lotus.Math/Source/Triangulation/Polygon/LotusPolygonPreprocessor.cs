using System;
using System.Collections.Generic;

namespace Lotus.Maths
{
    /** \addtogroup MathTriangulation
    *@{*/
    /// <summary>
    /// Результат предобработки полигона для триангуляции.
    /// </summary>
    public sealed class PolygonPreprocessResult2D
    {
        #region Fields
        private readonly List<Vector2d> _outerContour;
        private readonly List<List<Vector2d>> _holes;
        private readonly List<Vector2d> _steinerPoints;
        #endregion

        #region Properties
        /// <summary>
        /// Очищенный внешний контур (CCW).
        /// </summary>
        public IReadOnlyList<Vector2d> OuterContour => _outerContour;

        /// <summary>
        /// Очищенные контуры отверстий (CW).
        /// </summary>
        public IReadOnlyList<IReadOnlyList<Vector2d>> Holes => _holes;

        /// <summary>
        /// Очищенные внутренние точки.
        /// </summary>
        public IReadOnlyList<Vector2d> SteinerPoints => _steinerPoints;

        /// <summary>
        /// Количество отверстий.
        /// </summary>
        public int CountHoles => _holes.Count;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует результат предобработки.
        /// </summary>
        /// <param name="outerContour">Внешний контур.</param>
        /// <param name="holes">Отверстия.</param>
        /// <param name="steinerPoints">Внутренние точки.</param>
        public PolygonPreprocessResult2D(
            List<Vector2d> outerContour,
            List<List<Vector2d>> holes,
            List<Vector2d> steinerPoints)
        {
            _outerContour = outerContour ?? throw new ArgumentNullException(nameof(outerContour));
            _holes = holes ?? throw new ArgumentNullException(nameof(holes));
            _steinerPoints = steinerPoints ?? throw new ArgumentNullException(nameof(steinerPoints));
        }
        #endregion
    }

    /// <summary>
    /// Статический класс предобработки полигонов перед триангуляцией.
    /// </summary>
    /// <remarks>
    /// Выполняет дедупликацию вершин, нормализацию направления обхода и отсечение вырожденных контуров.
    /// </remarks>
    public static class XPolygonPreprocessor
    {
        #region Main methods
        /// <summary>
        /// Выполняет предобработку входных данных полигона.
        /// </summary>
        /// <param name="input">Исходный ввод.</param>
        /// <param name="epsilon">Допуск совпадения точек.</param>
        /// <returns>Очищенные контуры и точки.</returns>
        public static PolygonPreprocessResult2D Process(PolygonTriangulationInput2D input, double epsilon)
        {
            if (input == null)
            {
                throw new ArgumentNullException(nameof(input));
            }

            if (epsilon < 0.0)
            {
                throw new ArgumentOutOfRangeException(nameof(epsilon), "<epsilon> must be non-negative. Code: XPolygonPreprocessor.Process.01");
            }

            if (epsilon == 0.0)
            {
                epsilon = XMathConstants.Epsilon_D;
            }

            var outer = CleanContour(input.OuterContour, epsilon, requireCounterClockwise: true, contourName: "outer");
            if (outer.Count < 3)
            {
                throw new ArgumentException(
                    "<input.OuterContour> is degenerate after cleanup (less than 3 vertices). Code: XPolygonPreprocessor.Process.02",
                    nameof(input));
            }

            var outerArea = Math.Abs(ComputeSignedArea(outer));
            if (outerArea <= epsilon * epsilon)
            {
                throw new ArgumentException(
                    "<input.OuterContour> has near-zero area after cleanup. Code: XPolygonPreprocessor.Process.03",
                    nameof(input));
            }

            var holes = new List<List<Vector2d>>();
            for (var holeIndex = 0; holeIndex < input.Holes.Count; holeIndex++)
            {
                var hole = CleanContour(input.Holes[holeIndex], epsilon, requireCounterClockwise: false, contourName: $"hole[{holeIndex}]");
                if (hole.Count < 3)
                {
                    continue;
                }

                var holeArea = Math.Abs(ComputeSignedArea(hole));
                if (holeArea <= epsilon * epsilon)
                {
                    continue;
                }

                holes.Add(hole);
            }

            var steiner = new List<Vector2d>();
            for (var i = 0; i < input.SteinerPoints.Count; i++)
            {
                var point = input.SteinerPoints[i];
                if (IsNearAny(point, outer, epsilon) || IsNearAnyInHoles(point, holes, epsilon) || IsNearAny(point, steiner, epsilon))
                {
                    continue;
                }

                steiner.Add(point);
            }

            return new PolygonPreprocessResult2D(outer, holes, steiner);
        }

        /// <summary>
        /// Вычисляет знаковую площадь контура (положительная — CCW).
        /// </summary>
        /// <param name="contour">Контур.</param>
        /// <returns>Знаковая площадь.</returns>
        public static double ComputeSignedArea(IReadOnlyList<Vector2d> contour)
        {
            if (contour == null)
            {
                throw new ArgumentNullException(nameof(contour));
            }

            if (contour.Count < 3)
            {
                return 0.0;
            }

            var area2 = 0.0;
            for (var i = 0; i < contour.Count; i++)
            {
                var a = contour[i];
                var b = contour[(i + 1) % contour.Count];
                area2 += (a.X * b.Y) - (b.X * a.Y);
            }

            return area2 * 0.5;
        }

        /// <summary>
        /// Проверяет, находится ли точка внутри контура (ray casting).
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <param name="contour">Контур.</param>
        /// <returns>Статус нахождения внутри.</returns>
        public static bool IsPointInsideContour(in Vector2d point, IReadOnlyList<Vector2d> contour)
        {
            if (contour == null)
            {
                throw new ArgumentNullException(nameof(contour));
            }

            if (contour.Count < 3)
            {
                return false;
            }

            var inside = false;
            var j = contour.Count - 1;
            for (var i = 0; i < contour.Count; j = i++)
            {
                var pi = contour[i];
                var pj = contour[j];
                var intersect = ((pi.Y > point.Y) != (pj.Y > point.Y))
                    && (point.X < (((pj.X - pi.X) * (point.Y - pi.Y) / (pj.Y - pi.Y)) + pi.X));
                if (intersect)
                {
                    inside = !inside;
                }
            }

            return inside;
        }
        #endregion

        #region Service methods
        /// <summary>
        /// Очищает контур: удаляет дубликаты, обеспечивает нужный winding.
        /// </summary>
        private static List<Vector2d> CleanContour(
            IReadOnlyList<Vector2d> source,
            double epsilon,
            bool requireCounterClockwise,
            string contourName)
        {
            if (source == null)
            {
                throw new ArgumentException($"<{contourName}> contour is null. Code: XPolygonPreprocessor.CleanContour.01");
            }

            var cleaned = new List<Vector2d>(source.Count);
            for (var i = 0; i < source.Count; i++)
            {
                var point = source[i];
                if (cleaned.Count > 0 && AreNear(cleaned[^1], point, epsilon))
                {
                    continue;
                }

                cleaned.Add(point);
            }

            if (cleaned.Count >= 2 && AreNear(cleaned[0], cleaned[^1], epsilon))
            {
                cleaned.RemoveAt(cleaned.Count - 1);
            }

            // Remove near-collinear micro spikes by collapsing almost-duplicate non-adjacent runs is out of scope;
            // ensure no consecutive duplicates remain after closing.
            RemoveNearDuplicateRuns(cleaned, epsilon);

            if (cleaned.Count < 3)
            {
                return cleaned;
            }

            var signedArea = ComputeSignedArea(cleaned);
            var isCcw = signedArea > 0.0;
            if (requireCounterClockwise != isCcw)
            {
                cleaned.Reverse();
            }

            return cleaned;
        }

        /// <summary>
        /// Удаляет подряд идущие почти совпадающие вершины.
        /// </summary>
        private static void RemoveNearDuplicateRuns(List<Vector2d> contour, double epsilon)
        {
            if (contour.Count < 2)
            {
                return;
            }

            var write = 1;
            for (var read = 1; read < contour.Count; read++)
            {
                if (!AreNear(contour[write - 1], contour[read], epsilon))
                {
                    contour[write++] = contour[read];
                }
            }

            contour.RemoveRange(write, contour.Count - write);

            if (contour.Count >= 2 && AreNear(contour[0], contour[^1], epsilon))
            {
                contour.RemoveAt(contour.Count - 1);
            }
        }

        /// <summary>
        /// Проверяет близость двух точек.
        /// </summary>
        private static bool AreNear(in Vector2d a, in Vector2d b, double epsilon)
        {
            var dx = a.X - b.X;
            var dy = a.Y - b.Y;
            return ((dx * dx) + (dy * dy)) <= (epsilon * epsilon);
        }

        /// <summary>
        /// Проверяет близость точки к любой вершине списка.
        /// </summary>
        private static bool IsNearAny(in Vector2d point, IReadOnlyList<Vector2d> points, double epsilon)
        {
            for (var i = 0; i < points.Count; i++)
            {
                if (AreNear(point, points[i], epsilon))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Проверяет близость точки к вершинам отверстий.
        /// </summary>
        private static bool IsNearAnyInHoles(in Vector2d point, List<List<Vector2d>> holes, double epsilon)
        {
            for (var i = 0; i < holes.Count; i++)
            {
                if (IsNearAny(point, holes[i], epsilon))
                {
                    return true;
                }
            }

            return false;
        }
        #endregion
    }
    /**@}*/
}
