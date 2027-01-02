using System;

namespace Lotus.Maths
{
    /** \addtogroup MathTriangulation
    *@{*/
    /// <summary>
    /// Результат проверки качества и топологии сетки.
    /// </summary>
    public readonly struct Mesh2DValidationResult
    {
        #region Fields
        /// <summary>
        /// Статус успешной проверки.
        /// </summary>
        public readonly bool IsValid;

        /// <summary>
        /// Количество вырожденных треугольников.
        /// </summary>
        public readonly int DegenerateTriangles;

        /// <summary>
        /// Количество треугольников с неверной ориентацией.
        /// </summary>
        public readonly int InconsistentOrientation;

        /// <summary>
        /// Количество нарушений полурёбер.
        /// </summary>
        public readonly int BrokenHalfedges;

        /// <summary>
        /// Количество треугольников ниже минимального угла.
        /// </summary>
        public readonly int BadAngleTriangles;

        /// <summary>
        /// Количество треугольников выше максимальной площади.
        /// </summary>
        public readonly int BadAreaTriangles;

        /// <summary>
        /// Количество треугольников с слишком длинным ребром.
        /// </summary>
        public readonly int BadEdgeTriangles;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует результат проверки.
        /// </summary>
        public Mesh2DValidationResult(
            bool isValid,
            int degenerateTriangles,
            int inconsistentOrientation,
            int brokenHalfedges,
            int badAngleTriangles,
            int badAreaTriangles,
            int badEdgeTriangles)
        {
            IsValid = isValid;
            DegenerateTriangles = degenerateTriangles;
            InconsistentOrientation = inconsistentOrientation;
            BrokenHalfedges = brokenHalfedges;
            BadAngleTriangles = badAngleTriangles;
            BadAreaTriangles = badAreaTriangles;
            BadEdgeTriangles = badEdgeTriangles;
        }
        #endregion
    }

    /// <summary>
    /// Статический класс валидации двухмерной сетки.
    /// </summary>
    public static class XMesh2DValidator
    {
        #region Main methods
        /// <summary>
        /// Проверяет топологическую согласованность сетки.
        /// </summary>
        /// <param name="mesh">Сетка.</param>
        /// <param name="epsilon">Допуск площади.</param>
        /// <returns>Статус согласованности.</returns>
        public static bool IsConsistent(Mesh2D mesh, double epsilon = XMathConstants.Epsilon_D)
        {
            var result = Validate(mesh, TriangulationOptions2D.Default, epsilon);
            return result.IsValid
                && result.DegenerateTriangles == 0
                && result.InconsistentOrientation == 0
                && result.BrokenHalfedges == 0;
        }

        /// <summary>
        /// Выполняет полную проверку топологии и ограничений качества.
        /// </summary>
        /// <param name="mesh">Сетка.</param>
        /// <param name="options">Ограничения качества.</param>
        /// <param name="epsilon">Допуск.</param>
        /// <returns>Результат проверки.</returns>
        public static Mesh2DValidationResult Validate(Mesh2D mesh, in TriangulationOptions2D options, double epsilon = XMathConstants.Epsilon_D)
        {
            if (mesh == null)
            {
                throw new ArgumentNullException(nameof(mesh));
            }

            if (mesh.CountTriangles == 0)
            {
                return new Mesh2DValidationResult(true, 0, 0, 0, 0, 0, 0);
            }

            var degenerate = 0;
            var orientation = 0;
            var badAngle = 0;
            var badArea = 0;
            var badEdge = 0;

            var firstSign = 0;
            for (var i = 0; i < mesh.CountTriangles; i++)
            {
                var triangle = mesh.Triangles[i];
                var area2 = triangle.GetSignedArea2(mesh.Vertices);
                if (Math.Abs(area2) <= epsilon)
                {
                    degenerate++;
                    continue;
                }

                var sign = Math.Sign(area2);
                if (firstSign == 0)
                {
                    firstSign = sign;
                }
                else if (sign != firstSign)
                {
                    orientation++;
                }

                XMeshQuality2D.ComputeTriangleMetrics(
                    mesh.Vertices[triangle.IndexVertex0],
                    mesh.Vertices[triangle.IndexVertex1],
                    mesh.Vertices[triangle.IndexVertex2],
                    out var minAngleDegrees,
                    out var area,
                    out var maxEdgeLength);

                if (options.MinimumAngle > 0.0 && minAngleDegrees + 1e-9 < options.MinimumAngle)
                {
                    badAngle++;
                }

                if (options.MaximumArea > 0.0 && area > options.MaximumArea + 1e-12)
                {
                    badArea++;
                }

                if (options.MaximumEdgeLength > 0.0 && maxEdgeLength > options.MaximumEdgeLength + 1e-12)
                {
                    badEdge++;
                }
            }

            var brokenHalfedges = 0;
            var halfedges = mesh.Halfedges;
            if (halfedges != null)
            {
                if (halfedges.Length != mesh.CountTriangles * 3)
                {
                    brokenHalfedges = halfedges.Length;
                }
                else
                {
                    for (var i = 0; i < halfedges.Length; i++)
                    {
                        var opposite = halfedges[i];
                        if (opposite == -1)
                        {
                            continue;
                        }

                        if (opposite < 0 || opposite >= halfedges.Length || halfedges[opposite] != i)
                        {
                            brokenHalfedges++;
                        }
                    }
                }
            }

            var isValid = degenerate == 0 && orientation == 0 && brokenHalfedges == 0;
            return new Mesh2DValidationResult(
                isValid,
                degenerate,
                orientation,
                brokenHalfedges,
                badAngle,
                badArea,
                badEdge);
        }
        #endregion
    }
    /**@}*/
}
