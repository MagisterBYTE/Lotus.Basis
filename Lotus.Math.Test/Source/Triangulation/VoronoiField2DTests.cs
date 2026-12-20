using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace Lotus.Maths
{
    [TestFixture]
    public class VoronoiField2DTests
    {
        [Test]
        public void VoronoiField2D_Rebuild_BuildsCellsWithNeighbors()
        {
            // Arrange
            var field = new VoronoiField2D
            {
                Width = 10,
                Height = 10,
                Sites =
                [
                    new Vector2D(2, 2),
                    new Vector2D(8, 2),
                    new Vector2D(5, 8),
                    new Vector2D(5, 5)
                ],
                Boundary =
                [
                    new Vector2D(0, 0),
                    new Vector2D(10, 0),
                    new Vector2D(10, 10),
                    new Vector2D(0, 10)
                ]
            };

            // Act
            field.Rebuild(new XDelaunayBuilder2D());
            var cell = field.GetCell(0);

            // Assert
            ClassicAssert.AreEqual(4, field.CellCount);
            ClassicAssert.Greater(cell.VertexIds.Length, 0);
            ClassicAssert.Greater(cell.ComputeArea(), 0.0);
            ClassicAssert.AreEqual(field.Sites[0], cell.Site);
        }

        [Test]
        public void XDelaunayBuilder2D_Build_ImplementsIDelaunay()
        {
            // Arrange
            IDelaunayBuilder builder = new XDelaunayBuilder2D();
            Vector2D[] points =
            [
                new(0, 0),
                new(1, 0),
                new(0, 1),
                new(1, 1)
            ];

            // Act
            var delaunay = builder.Build(points);

            // Assert
            ClassicAssert.AreEqual(0, delaunay.Triangles.Length % 3);
            ClassicAssert.AreEqual(delaunay.Triangles.Length, delaunay.Halfedges.Length);
        }

        [Test]
        public void VoronoiCell2D_ComputeAreaAndPerimeter_ForTriangle()
        {
            // Arrange
            var cell = new VoronoiCell2D(0,
            [
                new Vector2D(0, 0),
                new Vector2D(2, 0),
                new Vector2D(0, 2)
            ])
            {
                Height = 12.5f
            };

            // Act & Assert
            ClassicAssert.AreEqual(2.0, cell.ComputeArea(), 1e-9);
            ClassicAssert.AreEqual(2.0 + 2.0 + System.Math.Sqrt(8.0), cell.ComputePerimeter(), 1e-9);
            ClassicAssert.AreEqual(12.5f, cell.Height);
        }
    }
}
