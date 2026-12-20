using System;
using System.Collections.Generic;

using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace Lotus.Maths
{
    [TestFixture]
    public class Mesh2DTests
    {
        #region FromArrays
        [Test]
        public void Mesh2D_FromArrays_WithCoordsAndTriangles_CreatesMesh()
        {
            // Arrange
            double[] coords = [0, 0, 1, 0, 0, 1];
            int[] triangles = [0, 1, 2];

            // Act
            var mesh = Mesh2D.FromArrays(coords, triangles);

            // Assert
            ClassicAssert.AreEqual(3, mesh.CountVertices);
            ClassicAssert.AreEqual(1, mesh.CountTriangles);
            ClassicAssert.AreEqual(new Vector2D(0, 0), mesh.Vertices[0]);
            ClassicAssert.AreEqual(new Vector2D(1, 0), mesh.Vertices[1]);
            ClassicAssert.AreEqual(new Vector2D(0, 1), mesh.Vertices[2]);
            ClassicAssert.AreEqual(new Mesh2DTriangle(0, 1, 2), mesh.Triangles[0]);
        }

        [Test]
        public void Mesh2D_FromArrays_WithPoints_CreatesMesh()
        {
            // Arrange
            Vector2D[] points =
            [
                new Vector2D(0, 0),
                new Vector2D(2, 0),
                new Vector2D(0, 2),
                new Vector2D(2, 2)
            ];
            int[] triangles = [0, 1, 2, 1, 3, 2];

            // Act
            var mesh = Mesh2D.FromArrays(points, triangles);

            // Assert
            ClassicAssert.AreEqual(4, mesh.CountVertices);
            ClassicAssert.AreEqual(2, mesh.CountTriangles);
            ClassicAssert.AreEqual(4.0, mesh.ComputeTotalArea(), 1e-9);
        }

        [Test]
        public void Mesh2D_FromArrays_WithOddCoordsLength_Throws()
        {
            // Arrange
            double[] coords = [0, 0, 1];
            int[] triangles = [0, 1, 2];

            // Act & Assert
            Assert.Throws<ArgumentException>(() => Mesh2D.FromArrays(coords, triangles));
        }

        [Test]
        public void Mesh2D_FromArrays_WithInvalidTriangleLength_Throws()
        {
            // Arrange
            double[] coords = [0, 0, 1, 0, 0, 1];
            int[] triangles = [0, 1];

            // Act & Assert
            Assert.Throws<ArgumentException>(() => Mesh2D.FromArrays(coords, triangles));
        }

        [Test]
        public void Mesh2D_FromArrays_WithOutOfRangeIndex_Throws()
        {
            // Arrange
            double[] coords = [0, 0, 1, 0, 0, 1];
            int[] triangles = [0, 1, 5];

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => Mesh2D.FromArrays(coords, triangles));
        }

        [Test]
        public void Mesh2D_FromArrays_WithHalfedges_StoresCopy()
        {
            // Arrange
            double[] coords = [0, 0, 1, 0, 0, 1];
            int[] triangles = [0, 1, 2];
            int[] halfedges = [-1, -1, -1];

            // Act
            var mesh = Mesh2D.FromArrays(coords, triangles, halfedges);
            halfedges[0] = 99;

            // Assert
            ClassicAssert.IsNotNull(mesh.Halfedges);
            ClassicAssert.AreEqual(-1, mesh.Halfedges![0]);
        }
        #endregion

        #region Operations
        [Test]
        public void Mesh2D_AddVertexAndTriangle_UpdatesCounts()
        {
            // Arrange
            var mesh = new Mesh2D();

            // Act
            var i0 = mesh.AddVertex(new Vector2D(0, 0));
            var i1 = mesh.AddVertex(new Vector2D(1, 0));
            var i2 = mesh.AddVertex(new Vector2D(0, 1));
            var triangleIndex = mesh.AddTriangle(i0, i1, i2);

            // Assert
            ClassicAssert.AreEqual(0, i0);
            ClassicAssert.AreEqual(1, i1);
            ClassicAssert.AreEqual(2, i2);
            ClassicAssert.AreEqual(0, triangleIndex);
            ClassicAssert.AreEqual(3, mesh.CountVertices);
            ClassicAssert.AreEqual(1, mesh.CountTriangles);
        }

        [Test]
        public void Mesh2D_Move_OffsetsAllVertices()
        {
            // Arrange
            var mesh = Mesh2D.FromArrays(
                new Vector2D[] { new(0, 0), new(1, 0), new(0, 1) },
                [0, 1, 2]);

            // Act
            mesh.Move(new Vector2D(10, -5));

            // Assert
            ClassicAssert.AreEqual(new Vector2D(10, -5), mesh.Vertices[0]);
            ClassicAssert.AreEqual(new Vector2D(11, -5), mesh.Vertices[1]);
            ClassicAssert.AreEqual(new Vector2D(10, -4), mesh.Vertices[2]);
        }

        [Test]
        public void Mesh2D_Flip_ReversesTriangleOrientation()
        {
            // Arrange
            var mesh = Mesh2D.FromArrays(
                new Vector2D[] { new(0, 0), new(1, 0), new(0, 1) },
                [0, 1, 2]);
            var areaBefore = mesh.Triangles[0].GetSignedArea(mesh.Vertices);

            // Act
            mesh.Flip();
            var areaAfter = mesh.Triangles[0].GetSignedArea(mesh.Vertices);

            // Assert
            ClassicAssert.AreEqual(new Mesh2DTriangle(0, 2, 1), mesh.Triangles[0]);
            ClassicAssert.AreEqual(-areaBefore, areaAfter, 1e-12);
        }

        [Test]
        public void Mesh2D_Duplicate_CreatesIndependentCopy()
        {
            // Arrange
            var mesh = Mesh2D.FromArrays(
                new Vector2D[] { new(0, 0), new(1, 0), new(0, 1) },
                [0, 1, 2]);

            // Act
            var copy = mesh.Duplicate();
            mesh.Move(new Vector2D(1, 1));

            // Assert
            ClassicAssert.AreEqual(new Vector2D(0, 0), copy.Vertices[0]);
            ClassicAssert.AreEqual(new Vector2D(1, 1), mesh.Vertices[0]);
            ClassicAssert.AreEqual(1, copy.CountTriangles);
        }

        [Test]
        public void Mesh2D_Clear_ResetsState()
        {
            // Arrange
            var mesh = Mesh2D.FromArrays(
                new Vector2D[] { new(0, 0), new(1, 0), new(0, 1) },
                [0, 1, 2],
                [-1, -1, -1]);

            // Act
            mesh.Clear();

            // Assert
            ClassicAssert.AreEqual(0, mesh.CountVertices);
            ClassicAssert.AreEqual(0, mesh.CountTriangles);
            ClassicAssert.IsNull(mesh.Halfedges);
        }

        [Test]
        public void Mesh2D_ComputeLocalBoundingBox_ReturnsExpectedRect()
        {
            // Arrange
            var mesh = Mesh2D.FromArrays(
                new Vector2D[] { new(-1, 2), new(3, 2), new(3, 5) },
                [0, 1, 2]);

            // Act
            mesh.ComputeLocalBoundingBox();
            var bounds = mesh.Bounds;

            // Assert
            ClassicAssert.AreEqual(-1.0, bounds.X, 1e-12);
            ClassicAssert.AreEqual(2.0, bounds.Y, 1e-12);
            ClassicAssert.AreEqual(4.0, bounds.Width, 1e-12);
            ClassicAssert.AreEqual(3.0, bounds.Height, 1e-12);
        }
        #endregion

        #region Edges
        [Test]
        public void Mesh2D_ComputeEdges_BuildsSharedAndOuterEdges()
        {
            // Arrange: two triangles sharing an edge
            var mesh = Mesh2D.FromArrays(
                new Vector2D[]
                {
                    new(0, 0),
                    new(1, 0),
                    new(0, 1),
                    new(1, 1)
                },
                [0, 1, 2, 1, 3, 2]);

            // Act
            mesh.ComputeEdges();
            var outer = mesh.GetOuterEdges();

            // Assert
            ClassicAssert.AreEqual(5, mesh.Edges.Count);
            ClassicAssert.AreEqual(4, outer.Count);

            var sharedFound = false;
            foreach (var edge in mesh.Edges)
            {
                if (edge.ContainsVertex(1) && edge.ContainsVertex(2))
                {
                    ClassicAssert.IsTrue(edge.IsShared);
                    sharedFound = true;
                }
            }

            ClassicAssert.IsTrue(sharedFound);
        }
        #endregion

        #region Copy
        [Test]
        public void Mesh2D_CopyCoordsAndTriangles_WritesFlatArrays()
        {
            // Arrange
            var mesh = Mesh2D.FromArrays(
                new Vector2D[] { new(0, 0), new(1, 0), new(0, 1) },
                [0, 1, 2]);
            var coords = new double[6];
            var triangles = new int[3];

            // Act
            var coordsWritten = mesh.CopyCoordsTo(coords);
            var trianglesWritten = mesh.CopyTrianglesTo(triangles);

            // Assert
            ClassicAssert.AreEqual(6, coordsWritten);
            ClassicAssert.AreEqual(3, trianglesWritten);
            CollectionAssert.AreEqual(new double[] { 0, 0, 1, 0, 0, 1 }, coords);
            CollectionAssert.AreEqual(new int[] { 0, 1, 2 }, triangles);
        }
        #endregion

        #region Element types
        [Test]
        public void Mesh2DTriangle_Flip_SwapsSecondAndThird()
        {
            // Arrange
            var triangle = new Mesh2DTriangle(1, 2, 3);

            // Act
            triangle.Flip();

            // Assert
            ClassicAssert.AreEqual(1, triangle.IndexVertex0);
            ClassicAssert.AreEqual(3, triangle.IndexVertex1);
            ClassicAssert.AreEqual(2, triangle.IndexVertex2);
        }

        [Test]
        public void Mesh2DEdge_Equals_IgnoresDirection()
        {
            // Arrange
            var outer = new Mesh2DEdge(1, 4, 0);
            var shared = new Mesh2DEdge(4, 1, 0, 1);

            // Act & Assert
            ClassicAssert.IsTrue(outer.Equals(shared));
            ClassicAssert.IsTrue(outer.IsOuter);
            ClassicAssert.IsTrue(shared.IsShared);
            ClassicAssert.IsFalse(shared.IsOuter);
        }

        [Test]
        public void Mesh2DVertex_Equals_ComparesPosition()
        {
            // Arrange
            var a = new Mesh2DVertex(0, 1.0, 2.0);
            var b = new Mesh2DVertex(5, 1.0, 2.0);
            var c = new Mesh2DVertex(0, 1.0, 3.0);

            // Act & Assert
            ClassicAssert.IsTrue(a.Equals(b));
            ClassicAssert.IsFalse(a.Equals(c));
            ClassicAssert.AreEqual(TMeshElement2D.Vertex, a.MeshElement);
        }
        #endregion
    }
}
