using System;

namespace Lotus.Maths
{
    /** \addtogroup MathTriangulation
    *@{*/
    /// <summary>
    /// Фасад двухмерной триангуляции.
    /// </summary>
    /// <remarks>
    /// Единая точка входа для триангуляции облака точек, полигонов с отверстиями и построения диаграммы Вороного.
    /// </remarks>
    public static class XTriangulation2D
    {
        #region Main methods
        /// <summary>
        /// Выполняет триангуляцию Делоне по плоскому массиву координат XY.
        /// </summary>
        /// <param name="coords">Чередующиеся координаты XY.</param>
        /// <param name="options">Параметры триангуляции.</param>
        /// <returns>Результирующая сетка.</returns>
        public static Mesh2D TriangulatePoints(ReadOnlySpan<double> coords, in TriangulationOptions2D options = default)
        {
            ValidatePointCoords(coords);
            var epsilon = ResolveEpsilon(in options);
            var result = XDelaunator2D.Triangulate(coords, epsilon);
            var mesh = XDelaunator2D.ToMesh(coords, result);
            return MaybeRefine(mesh, in options);
        }

        /// <summary>
        /// Выполняет триангуляцию Делоне по набору точек.
        /// </summary>
        /// <param name="points">Точки.</param>
        /// <param name="options">Параметры триангуляции.</param>
        /// <returns>Результирующая сетка.</returns>
        public static Mesh2D TriangulatePoints(ReadOnlySpan<Vector2d> points, in TriangulationOptions2D options = default)
        {
            ValidatePointCount(points.Length);

            var coords = new double[points.Length * 2];
            for (var i = 0; i < points.Length; i++)
            {
                coords[i * 2] = points[i].X;
                coords[(i * 2) + 1] = points[i].Y;
            }

            return TriangulatePoints(coords, in options);
        }

        /// <summary>
        /// Выполняет триангуляцию Делоне с переиспользуемыми буферами.
        /// </summary>
        /// <param name="coords">Чередующиеся координаты XY.</param>
        /// <param name="buffers">Переиспользуемые буферы.</param>
        /// <param name="options">Параметры триангуляции.</param>
        /// <returns>Результирующая сетка.</returns>
        public static Mesh2D TriangulatePoints(ReadOnlySpan<double> coords, TriangulationBuffers2D buffers, in TriangulationOptions2D options = default)
        {
            if (buffers == null)
            {
                throw new ArgumentNullException(nameof(buffers));
            }

            ValidatePointCoords(coords);
            var epsilon = ResolveEpsilon(in options);
            var result = XDelaunator2D.Triangulate(coords, buffers, epsilon);
            var mesh = XDelaunator2D.ToMesh(coords, result);
            return MaybeRefine(mesh, in options);
        }

        /// <summary>
        /// Выполняет триангуляцию полигона с отверстиями и внутренними точками.
        /// </summary>
        /// <param name="input">Входные данные полигона.</param>
        /// <param name="options">Параметры триангуляции.</param>
        /// <returns>Результирующая сетка.</returns>
        public static Mesh2D TriangulatePolygon(PolygonTriangulationInput2D input, in TriangulationOptions2D options = default)
        {
            if (input == null)
            {
                throw new ArgumentNullException(nameof(input));
            }

            if (input.OuterContour.Count < 3)
            {
                throw new ArgumentException(
                    "<input.OuterContour> must contain at least 3 points. Code: XTriangulation2D.TriangulatePolygon.01",
                    nameof(input));
            }

            var epsilon = ResolveEpsilon(in options);
            var mesh = XPolygonTriangulator2D.Triangulate(input, epsilon);
            return MaybeRefine(mesh, in options);
        }

        /// <summary>
        /// Строит диаграмму Вороного по результату триангуляции Делоне.
        /// </summary>
        /// <param name="mesh">Сетка триангуляции.</param>
        /// <param name="clipBounds">Прямоугольник обрезки граничных ячеек. Если null — используется bounding box сетки.</param>
        /// <returns>Диаграмма Вороного.</returns>
        public static VoronoiDiagram2D BuildVoronoi(Mesh2D mesh, Rect2d? clipBounds = null)
        {
            if (mesh == null)
            {
                throw new ArgumentNullException(nameof(mesh));
            }

            if (mesh.CountTriangles == 0)
            {
                throw new ArgumentException("<mesh> must contain at least one triangle. Code: XTriangulation2D.BuildVoronoi.01", nameof(mesh));
            }

            return XVoronoi2D.Build(mesh, clipBounds);
        }

        /// <summary>
        /// Улучшает качество существующей сетки.
        /// </summary>
        /// <param name="mesh">Исходная сетка.</param>
        /// <param name="options">Параметры качества.</param>
        /// <returns>Улучшенная сетка.</returns>
        public static Mesh2D Refine(Mesh2D mesh, in TriangulationOptions2D options)
        {
            if (mesh == null)
            {
                throw new ArgumentNullException(nameof(mesh));
            }

            if (mesh.CountTriangles == 0)
            {
                throw new ArgumentException("<mesh> must contain at least one triangle. Code: XTriangulation2D.Refine.01", nameof(mesh));
            }

            return XMeshQuality2D.Refine(mesh, in options);
        }
        #endregion

        #region Service methods
        /// <summary>
        /// Применяет улучшение качества при необходимости.
        /// </summary>
        private static Mesh2D MaybeRefine(Mesh2D mesh, in TriangulationOptions2D options)
        {
            if (!options.ShouldRefine)
            {
                return mesh;
            }

            return XMeshQuality2D.Refine(mesh, in options);
        }

        /// <summary>
        /// Проверяет корректность плоского массива координат точек.
        /// </summary>
        private static void ValidatePointCoords(ReadOnlySpan<double> coords)
        {
            if (coords.Length % 2 != 0)
            {
                throw new ArgumentException("<coords> length must be even (interleaved XY). Code: XTriangulation2D.ValidatePointCoords.01", nameof(coords));
            }

            ValidatePointCount(coords.Length / 2);
        }

        /// <summary>
        /// Проверяет минимальное число точек для триангуляции.
        /// </summary>
        private static void ValidatePointCount(int pointCount)
        {
            if (pointCount < 3)
            {
                throw new ArgumentException("<points> must contain at least 3 points. Code: XTriangulation2D.ValidatePointCount.01");
            }
        }

        /// <summary>
        /// Возвращает допуск из опций или значение по умолчанию.
        /// </summary>
        private static double ResolveEpsilon(in TriangulationOptions2D options)
        {
            if (options.Epsilon > 0.0)
            {
                return options.Epsilon;
            }

            return TriangulationOptions2D.Default.Epsilon > 0.0
                ? TriangulationOptions2D.Default.Epsilon
                : XMathConstants.Epsilon_D;
        }
        #endregion
    }
    /**@}*/
}
