using System;

using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace Lotus.Maths
{
    [TestFixture]
    public class Delaunator2DTests
    {
        #region Basic triangulation
        [Test]
        public void XDelaunator2D_Triangulate_WithThreePoints_ReturnsOneTriangle()
        {
            // Arrange
            double[] coords = [0, 0, 1, 0, 0, 1];

            // Act
            var result = XDelaunator2D.Triangulate(coords);
            var mesh = XDelaunator2D.ToMesh(coords, result);

            // Assert
            ClassicAssert.AreEqual(3, result.Triangles.Length);
            ClassicAssert.AreEqual(3, result.Halfedges.Length);
            ClassicAssert.AreEqual(3, result.Hull.Length);
            ClassicAssert.AreEqual(1, mesh.CountTriangles);
            ClassicAssert.AreEqual(0.5, mesh.ComputeTotalArea(), 1e-9);
        }

        [Test]
        public void XDelaunator2D_Triangulate_WithSquare_ReturnsTwoTriangles()
        {
            // Arrange
            double[] coords = [0, 0, 1, 0, 1, 1, 0, 1];

            // Act
            var result = XDelaunator2D.Triangulate(coords);
            var mesh = XDelaunator2D.ToMesh(coords, result);

            // Assert
            ClassicAssert.AreEqual(6, result.Triangles.Length);
            ClassicAssert.AreEqual(2, mesh.CountTriangles);
            ClassicAssert.AreEqual(1.0, mesh.ComputeTotalArea(), 1e-9);
            AssertHalfedgesConsistent(result.Halfedges);
        }

        [Test]
        public void XDelaunator2D_Triangulate_WithGrid_ProducesExpectedTriangleCount()
        {
            // Arrange: 3x3 grid = 9 points
            var coords = CreateGridCoords(3, 3, 1.0);

            // Act
            var result = XDelaunator2D.Triangulate(coords);
            var mesh = XDelaunator2D.ToMesh(coords, result);

            // Assert: for n points in general position, triangles ~= 2n - 2 - h
            ClassicAssert.AreEqual(9, mesh.CountVertices);
            ClassicAssert.GreaterOrEqual(mesh.CountTriangles, 8);
            ClassicAssert.AreEqual(4.0, mesh.ComputeTotalArea(), 1e-6);
            AssertHalfedgesConsistent(result.Halfedges);
            AssertTrianglesCcwOrCwConsistent(mesh);
        }

        [Test]
        public void XTriangulation2D_TriangulatePoints_WithVector2D_Works()
        {
            // Arrange
            Vector2d[] points =
            [
                new(0, 0),
                new(2, 0),
                new(1, 1.5),
                new(0.5, 0.5)
            ];

            // Act
            var mesh = XTriangulation2D.TriangulatePoints(points);

            // Assert
            ClassicAssert.AreEqual(4, mesh.CountVertices);
            ClassicAssert.GreaterOrEqual(mesh.CountTriangles, 2);
            ClassicAssert.IsNotNull(mesh.Halfedges);
        }

        [Test]
        public void XTriangulation2D_TriangulatePoints_WithBuffers_Works()
        {
            // Arrange
            double[] coords = [0, 0, 1, 0, 1, 1, 0, 1, 0.5, 0.5];
            using var buffers = new TriangulationBuffers2D();

            // Act
            var mesh = XTriangulation2D.TriangulatePoints(coords, buffers);

            // Assert
            ClassicAssert.AreEqual(5, mesh.CountVertices);
            ClassicAssert.GreaterOrEqual(mesh.CountTriangles, 3);
        }
        #endregion

        #region Edge cases
        [Test]
        public void XDelaunator2D_Triangulate_WithCollinearPoints_Throws()
        {
            // Arrange
            double[] coords = [0, 0, 1, 1, 2, 2, 3, 3];

            // Act & Assert
            Assert.Throws<ArgumentException>(() => XDelaunator2D.Triangulate(coords));
        }

        [Test]
        public void XDelaunator2D_Triangulate_WithDuplicates_SkipsNearDuplicates()
        {
            // Arrange
            double[] coords =
            [
                0, 0,
                1, 0,
                0, 1,
                1, 0, // exact duplicate of second point
                0, 0  // exact duplicate of first point
            ];

            // Act
            var result = XDelaunator2D.Triangulate(coords);
            var mesh = XDelaunator2D.ToMesh(coords, result);

            // Assert — still a valid triangulation of the unique geometric points
            ClassicAssert.AreEqual(1, mesh.CountTriangles);
            ClassicAssert.AreEqual(0.5, mesh.ComputeTotalArea(), 1e-9);
        }

        [Test]
        public void XTriangulation2D_TriangulatePoints_WithLessThanThreePoints_Throws()
        {
            // Arrange
            double[] coords = [0, 0, 1, 0];

            // Act & Assert
            Assert.Throws<ArgumentException>(() => XTriangulation2D.TriangulatePoints(coords));
        }
        #endregion

        #region Helpers
        private static double[] CreateGridCoords(int columns, int rows, double step)
        {
            var coords = new double[columns * rows * 2];
            var index = 0;
            for (var y = 0; y < rows; y++)
            {
                for (var x = 0; x < columns; x++)
                {
                    coords[index++] = x * step;
                    coords[index++] = y * step;
                }
            }

            return coords;
        }

        private static void AssertHalfedgesConsistent(int[] halfedges)
        {
            for (var i = 0; i < halfedges.Length; i++)
            {
                var opposite = halfedges[i];
                if (opposite == -1)
                {
                    continue;
                }

                ClassicAssert.GreaterOrEqual(opposite, 0);
                ClassicAssert.Less(opposite, halfedges.Length);
                ClassicAssert.AreEqual(i, halfedges[opposite], $"Halfedge pair broken at {i}");
            }
        }

        private static void AssertTrianglesCcwOrCwConsistent(Mesh2D mesh)
        {
            // All triangles from Delaunator seed are CW; after flips orientation stays consistent within mesh.
            var firstSign = Math.Sign(mesh.Triangles[0].GetSignedArea2(mesh.Vertices));
            ClassicAssert.AreNotEqual(0, firstSign);
            for (var i = 0; i < mesh.CountTriangles; i++)
            {
                var sign = Math.Sign(mesh.Triangles[i].GetSignedArea2(mesh.Vertices));
                ClassicAssert.AreEqual(firstSign, sign, $"Triangle {i} orientation mismatch");
            }
        }
        #endregion
    }
}
