using System;
using System.Collections.Generic;

namespace Lotus.Maths
{
    /** \addtogroup MathTriangulation
    *@{*/
    /// <summary>
    /// Реализация <see cref="IDelaunayBuilder"/> на базе <see cref="XDelaunator2D"/>.
    /// </summary>
    public sealed class XDelaunayBuilder2D : IDelaunayBuilder
    {
        #region Fields
        private readonly double _epsilon;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию.
        /// </summary>
        public XDelaunayBuilder2D()
            : this(XMathConstants.Epsilon_D)
        {
        }

        /// <summary>
        /// Конструктор с допуском совпадения точек.
        /// </summary>
        /// <param name="epsilon">Допуск.</param>
        public XDelaunayBuilder2D(double epsilon)
        {
            if (epsilon < 0.0)
            {
                throw new ArgumentOutOfRangeException(nameof(epsilon), "<epsilon> must be non-negative. Code: XDelaunayBuilder2D.ctor.01");
            }

            _epsilon = epsilon > 0.0 ? epsilon : XMathConstants.Epsilon_D;
        }
        #endregion

        #region Main methods
        /// <inheritdoc />
        public IDelaunay Build(IReadOnlyList<Vector2d> points)
        {
            if (points == null)
            {
                throw new ArgumentNullException(nameof(points));
            }

            if (points.Count < 3)
            {
                return new DelaunatorResult2D([], [], []);
            }

            var coords = new double[points.Count * 2];
            for (var i = 0; i < points.Count; i++)
            {
                coords[i * 2] = points[i].X;
                coords[(i * 2) + 1] = points[i].Y;
            }

            return XDelaunator2D.Triangulate(coords, _epsilon);
        }
        #endregion
    }
    /**@}*/
}
