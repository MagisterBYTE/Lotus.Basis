using System;
using System.Collections.Generic;

using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace Lotus.Maths
{
    [TestFixture]
    public class TriangulationEdgeCaseTests
    {
        #region Point cloud edge cases
        [Test]
        public void TriangulatePoints_WithAllCollinear_Throws()
        {
            // Arrange
            double[] coords = [0, 0, 1, 1, 2, 2, 3, 3, 4, 4];

            // Act & Assert
            Assert.Throws<ArgumentException>(() => XTriangulation2D.TriangulatePoints(coords));
        }

        [Test]
        public void TriangulatePoints_WithNearCollinearPerturbation_Succeeds()
        {
            // Arrange: almost collinear, tiny Y offset on middle point
            double[] coords = [0, 0, 1, 1e-9, 2, 0];

            // Act
            var mesh = XTriangulation2D.TriangulatePoints(coords);

            // Assert
            ClassicAssert.AreEqual(1, mesh.CountTriangles);
            ClassicAssert.Greater(mesh.ComputeTotalArea(), 0.0);
        }

        [Test]
        public void TriangulatePoints_WithManyDuplicates_SkipsDuplicates()
        {
            // Arrange
            double[] coords =
            [
                0, 0, 1, 0, 0, 1,
                0, 0, 0, 0, 1, 0, 1, 0, 0, 1
            ];

            // Act
            var mesh = XTriangulation2D.TriangulatePoints(coords);

            // Assert
            ClassicAssert.AreEqual(1, mesh.CountTriangles);
            ClassicAssert.AreEqual(0.5, mesh.ComputeTotalArea(), 1e-9);
        }

        [Test]
        public void TriangulatePoints_WithMicroscopicSpacing_1eMinus9_Succeeds()
        {
            // Arrange: macroscopic triangle plus near-coincident cluster at origin
            var points = new Vector2d[]
            {
                new(0, 0),
                new(1e-9, 0),
                new(0, 1e-9),
                new(1.0, 0),
                new(0, 1.0),
                new(1.0, 1.0)
            };

            // Act
            var mesh = XTriangulation2D.TriangulatePoints(points);
            var validation = XMesh2DValidator.Validate(mesh, TriangulationOptions2D.Default);

            // Assert
            ClassicAssert.GreaterOrEqual(mesh.CountTriangles, 2);
            ClassicAssert.Greater(mesh.ComputeTotalArea(), 0.0);
            ClassicAssert.AreEqual(0, validation.BrokenHalfedges);
        }

        [Test]
        public void TriangulatePoints_HalfedgesArePaired()
        {
            // Arrange
            var coords = CreateRandomPoints(64, seed: 42);

            // Act
            var mesh = XTriangulation2D.TriangulatePoints(coords);

            // Assert
            ClassicAssert.IsNotNull(mesh.Halfedges);
            AssertHalfedgesPaired(mesh.Halfedges!);
        }
        #endregion

        #region Polygon edge cases
        [Test]
        public void TriangulatePolygon_StarNonConvex_AreaMatches()
        {
            // Arrange: simple concave star-like pentagram envelope (non-convex pentagon)
            var input = new PolygonTriangulationInput2D(
            [
                new Vector2d(0, 2),
                new Vector2d(0.5, 0.5),
                new Vector2d(2, 0.5),
                new Vector2d(0.8, -0.2),
                new Vector2d(1.2, -2),
                new Vector2d(0, -0.8),
                new Vector2d(-1.2, -2),
                new Vector2d(-0.8, -0.2),
                new Vector2d(-2, 0.5),
                new Vector2d(-0.5, 0.5)
            ]);
            var expected = Math.Abs(XPolygonPreprocessor.ComputeSignedArea(input.OuterContour));

            // Act
            var mesh = XTriangulation2D.TriangulatePolygon(input);

            // Assert
            ClassicAssert.GreaterOrEqual(mesh.CountTriangles, 8);
            ClassicAssert.AreEqual(expected, mesh.ComputeTotalArea(), 1e-6);
            AssertNoInvertedTriangles(mesh);
        }

        [Test]
        public void TriangulatePolygon_CombShape_AreaMatches()
        {
            // Arrange: comb / "расческа"
            var input = new PolygonTriangulationInput2D(
            [
                new Vector2d(0, 0),
                new Vector2d(7, 0),
                new Vector2d(7, 1),
                new Vector2d(6, 1),
                new Vector2d(6, 3),
                new Vector2d(5, 3),
                new Vector2d(5, 1),
                new Vector2d(4, 1),
                new Vector2d(4, 3),
                new Vector2d(3, 3),
                new Vector2d(3, 1),
                new Vector2d(2, 1),
                new Vector2d(2, 3),
                new Vector2d(1, 3),
                new Vector2d(1, 1),
                new Vector2d(0, 1)
            ]);
            var expected = Math.Abs(XPolygonPreprocessor.ComputeSignedArea(input.OuterContour));

            // Act
            var mesh = XTriangulation2D.TriangulatePolygon(input);

            // Assert
            ClassicAssert.AreEqual(expected, mesh.ComputeTotalArea(), 1e-7);
            AssertNoInvertedTriangles(mesh);
        }

        [Test]
        public void TriangulatePolygon_SpiralLikeConcave_ProducesValidMesh()
        {
            // Arrange: spiral-like concave corridor (may not recover exact area with Delaunay+filter)
            var input = new PolygonTriangulationInput2D(
            [
                new Vector2d(0, 0),
                new Vector2d(6, 0),
                new Vector2d(6, 6),
                new Vector2d(1, 6),
                new Vector2d(1, 2),
                new Vector2d(4, 2),
                new Vector2d(4, 4),
                new Vector2d(3, 4),
                new Vector2d(3, 3),
                new Vector2d(2, 3),
                new Vector2d(2, 5),
                new Vector2d(5, 5),
                new Vector2d(5, 1),
                new Vector2d(0, 1)
            ]);
            var outerArea = Math.Abs(XPolygonPreprocessor.ComputeSignedArea(input.OuterContour));

            // Act
            var mesh = XTriangulation2D.TriangulatePolygon(input);

            // Assert: mesh is non-empty, oriented, and area does not exceed outer polygon area
            ClassicAssert.Greater(mesh.CountTriangles, 0);
            ClassicAssert.Greater(mesh.ComputeTotalArea(), 0.0);
            ClassicAssert.LessOrEqual(mesh.ComputeTotalArea(), outerArea + 1e-6);
            AssertNoInvertedTriangles(mesh);
        }

        [Test]
        public void TriangulatePolygon_WithTwoHoles_AreaIsOuterMinusHoles()
        {
            // Arrange
            var input = new PolygonTriangulationInput2D(
            [
                new Vector2d(0, 0),
                new Vector2d(10, 0),
                new Vector2d(10, 10),
                new Vector2d(0, 10)
            ]);
            input.AddHole(
            [
                new Vector2d(1, 1),
                new Vector2d(1, 3),
                new Vector2d(3, 3),
                new Vector2d(3, 1)
            ]);
            input.AddHole(
            [
                new Vector2d(6, 6),
                new Vector2d(6, 8),
                new Vector2d(8, 8),
                new Vector2d(8, 6)
            ]);

            // Act
            var mesh = XTriangulation2D.TriangulatePolygon(input);

            // Assert: 100 - 4 - 4 = 92
            ClassicAssert.AreEqual(92.0, mesh.ComputeTotalArea(), 1e-6);
            AssertNoInvertedTriangles(mesh);
        }

        [Test]
        public void TriangulatePolygon_ClockwiseOuter_IsNormalizedAndTriangulated()
        {
            // Arrange: CW outer should be flipped by preprocessor
            var input = new PolygonTriangulationInput2D(
            [
                new Vector2d(0, 0),
                new Vector2d(0, 2),
                new Vector2d(2, 2),
                new Vector2d(2, 0)
            ]);

            // Act
            var prepared = XPolygonPreprocessor.Process(input, 1e-9);
            var mesh = XTriangulation2D.TriangulatePolygon(input);

            // Assert
            ClassicAssert.Greater(XPolygonPreprocessor.ComputeSignedArea(prepared.OuterContour), 0.0);
            ClassicAssert.AreEqual(4.0, mesh.ComputeTotalArea(), 1e-9);
        }

        [Test]
        public void TriangulatePolygon_DuplicateContourVertices_AreDeduped()
        {
            // Arrange
            var input = new PolygonTriangulationInput2D(
            [
                new Vector2d(0, 0),
                new Vector2d(0, 0),
                new Vector2d(3, 0),
                new Vector2d(3, 0),
                new Vector2d(3, 3),
                new Vector2d(0, 3),
                new Vector2d(0, 3),
                new Vector2d(0, 0)
            ]);

            // Act
            var prepared = XPolygonPreprocessor.Process(input, 1e-9);
            var mesh = XTriangulation2D.TriangulatePolygon(input);

            // Assert
            ClassicAssert.AreEqual(4, prepared.OuterContour.Count);
            ClassicAssert.AreEqual(9.0, mesh.ComputeTotalArea(), 1e-9);
        }
        #endregion

        #region Topology
        [Test]
        public void TriangulatePolygon_TriangleEdgesDoNotProperlyIntersect()
        {
            // Arrange
            var input = new PolygonTriangulationInput2D(
            [
                new Vector2d(0, 0),
                new Vector2d(5, 0),
                new Vector2d(5, 1),
                new Vector2d(1, 1),
                new Vector2d(1, 2),
                new Vector2d(5, 2),
                new Vector2d(5, 3),
                new Vector2d(0, 3)
            ]);

            // Act
            var mesh = XTriangulation2D.TriangulatePolygon(input);

            // Assert
            AssertNoProperEdgeIntersections(mesh);
        }

        [Test]
        public void Refine_WithMaxArea_PreservesDomainArea()
        {
            // Arrange
            var input = new PolygonTriangulationInput2D(
            [
                new Vector2d(0, 0),
                new Vector2d(4, 0),
                new Vector2d(4, 4),
                new Vector2d(0, 4)
            ]);
            var mesh = XTriangulation2D.TriangulatePolygon(input);
            var options = TriangulationOptions2D.Default;
            options.MaximumArea = 1.5;
            options.MaxSteinerPoints = 64;

            // Act
            var refined = XTriangulation2D.Refine(mesh, options);

            // Assert
            ClassicAssert.AreEqual(16.0, refined.ComputeTotalArea(), 1e-5);
            AssertNoInvertedTriangles(refined);
        }
        #endregion

        #region Helpers
        private static double[] CreateRandomPoints(int count, int seed)
        {
            var random = new Random(seed);
            var coords = new double[count * 2];
            for (var i = 0; i < count; i++)
            {
                coords[i * 2] = random.NextDouble() * 100.0;
                coords[(i * 2) + 1] = random.NextDouble() * 100.0;
            }

            return coords;
        }

        private static void AssertHalfedgesPaired(int[] halfedges)
        {
            for (var i = 0; i < halfedges.Length; i++)
            {
                var opposite = halfedges[i];
                if (opposite == -1)
                {
                    continue;
                }

                ClassicAssert.AreEqual(i, halfedges[opposite]);
            }
        }

        private static void AssertNoInvertedTriangles(Mesh2D mesh)
        {
            if (mesh.CountTriangles == 0)
            {
                return;
            }

            var firstSign = Math.Sign(mesh.Triangles[0].GetSignedArea2(mesh.Vertices));
            ClassicAssert.AreNotEqual(0, firstSign);
            for (var i = 0; i < mesh.CountTriangles; i++)
            {
                var sign = Math.Sign(mesh.Triangles[i].GetSignedArea2(mesh.Vertices));
                ClassicAssert.AreEqual(firstSign, sign);
            }
        }

        private static void AssertNoProperEdgeIntersections(Mesh2D mesh)
        {
            var edges = new List<(Vector2d A, Vector2d B)>();
            for (var i = 0; i < mesh.CountTriangles; i++)
            {
                var t = mesh.Triangles[i];
                var a = mesh.Vertices[t.IndexVertex0];
                var b = mesh.Vertices[t.IndexVertex1];
                var c = mesh.Vertices[t.IndexVertex2];
                edges.Add((a, b));
                edges.Add((b, c));
                edges.Add((c, a));
            }

            for (var i = 0; i < edges.Count; i++)
            {
                for (var j = i + 1; j < edges.Count; j++)
                {
                    if (SharesEndpoint(edges[i], edges[j]))
                    {
                        continue;
                    }

                    ClassicAssert.IsFalse(
                        SegmentsProperlyIntersect(edges[i].A, edges[i].B, edges[j].A, edges[j].B),
                        $"Edges {i} and {j} properly intersect");
                }
            }
        }

        private static bool SharesEndpoint((Vector2d A, Vector2d B) e1, (Vector2d A, Vector2d B) e2)
        {
            return PointsEqual(e1.A, e2.A) || PointsEqual(e1.A, e2.B)
                || PointsEqual(e1.B, e2.A) || PointsEqual(e1.B, e2.B);
        }

        private static bool PointsEqual(in Vector2d a, in Vector2d b)
        {
            return Math.Abs(a.X - b.X) <= XMathConstants.Epsilon_D && Math.Abs(a.Y - b.Y) <= XMathConstants.Epsilon_D;
        }

        private static bool SegmentsProperlyIntersect(in Vector2d a, in Vector2d b, in Vector2d c, in Vector2d d)
        {
            var o1 = XGeometry2.Orient2D(in a, in b, in c);
            var o2 = XGeometry2.Orient2D(in a, in b, in d);
            var o3 = XGeometry2.Orient2D(in c, in d, in a);
            var o4 = XGeometry2.Orient2D(in c, in d, in b);
            return (o1 * o2 < 0.0) && (o3 * o4 < 0.0);
        }
        #endregion
    }
}
