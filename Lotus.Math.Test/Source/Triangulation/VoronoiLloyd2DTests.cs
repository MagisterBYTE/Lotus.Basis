using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace Lotus.Maths
{
    [TestFixture]
    public class VoronoiLloyd2DTests
    {
        #region Voronoi
        [Test]
        public void XVoronoi2D_Build_WithSquare_CreatesCells()
        {
            // Arrange
            double[] coords = [0, 0, 1, 0, 1, 1, 0, 1];
            var mesh = XTriangulation2D.TriangulatePoints(coords);

            // Act
            var diagram = XTriangulation2D.BuildVoronoi(mesh);

            // Assert
            ClassicAssert.GreaterOrEqual(diagram.CountCells, 4);
            ClassicAssert.IsFalse(diagram.ClipBounds.IsEmpty);
        }

        [Test]
        public void XVoronoi2D_ComputeCellCentroid_ForTriangleCell_ReturnsInteriorPoint()
        {
            // Arrange
            var cell = new VoronoiCell2D(0,
            [
                new Vector2D(0, 0),
                new Vector2D(2, 0),
                new Vector2D(0, 2)
            ]);

            // Act
            var centroid = XVoronoi2D.ComputeCellCentroid(cell);

            // Assert
            ClassicAssert.AreEqual(2.0 / 3.0, centroid.X, 1e-9);
            ClassicAssert.AreEqual(2.0 / 3.0, centroid.Y, 1e-9);
        }
        #endregion

        #region Lloyd
        [Test]
        public void XLloydRelaxation_Relax_WithRandomLikePoints_ReturnsValidMesh()
        {
            // Arrange
            Vector2D[] points =
            [
                new(0.1, 0.2),
                new(0.8, 0.15),
                new(0.9, 0.85),
                new(0.2, 0.9),
                new(0.45, 0.5),
                new(0.55, 0.35)
            ];
            var bounds = new Rect2D(0, 0, 1, 1);

            // Act
            var mesh = XLloydRelaxation.Relax(points, iterations: 3, bounds: bounds);

            // Assert
            ClassicAssert.AreEqual(points.Length, mesh.CountVertices);
            ClassicAssert.GreaterOrEqual(mesh.CountTriangles, 4);
            ClassicAssert.Greater(mesh.ComputeTotalArea(), 0.0);
        }
        #endregion
    }
}
