using System;

using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace Lotus.Maths
{
    [TestFixture]
    public class MeshQuality2DTests
    {
        #region Metrics / options
        [Test]
        public void TriangulationOptions2D_HasQualityConstraints_IncludesEdgeLength()
        {
            // Arrange
            var options = TriangulationOptions2D.Default;
            options.MaximumEdgeLength = 1.5;

            // Act & Assert
            ClassicAssert.IsTrue(options.HasQualityConstraints);
            ClassicAssert.IsTrue(options.ShouldRefine);
        }

        [Test]
        public void XMeshQuality2D_ComputeTriangleMetrics_ReturnsExpectedValues()
        {
            // Arrange: right triangle 3-4-5
            var a = new Vector2d(0, 0);
            var b = new Vector2d(3, 0);
            var c = new Vector2d(0, 4);

            // Act
            XMeshQuality2D.ComputeTriangleMetrics(a, b, c, out var minAngle, out var area, out var maxEdge);

            // Assert
            ClassicAssert.AreEqual(6.0, area, 1e-9);
            ClassicAssert.AreEqual(5.0, maxEdge, 1e-9);
            ClassicAssert.AreEqual(Math.Atan2(3, 4) * XMathConstants.RadianToDegree_D, minAngle, 1e-6);
        }
        #endregion

        #region Refine
        [Test]
        public void XMeshQuality2D_Refine_WithMaximumArea_IncreasesTriangleCount()
        {
            // Arrange: large square → two big triangles
            var input = new PolygonTriangulationInput2D(
            [
                new Vector2d(0, 0),
                new Vector2d(4, 0),
                new Vector2d(4, 4),
                new Vector2d(0, 4)
            ]);
            var mesh = XTriangulation2D.TriangulatePolygon(input);
            var options = TriangulationOptions2D.Default;
            options.MaximumArea = 2.0;
            options.MaxSteinerPoints = 64;
            options.EnforceQuality = true;

            // Act
            var refined = XTriangulation2D.Refine(mesh, options);
            var validation = XMesh2DValidator.Validate(refined, options);

            // Assert
            ClassicAssert.Greater(refined.CountTriangles, mesh.CountTriangles);
            ClassicAssert.AreEqual(0, validation.BadAreaTriangles);
            ClassicAssert.AreEqual(16.0, refined.ComputeTotalArea(), 1e-6);
        }

        [Test]
        public void XMeshQuality2D_Refine_WithMaximumEdgeLength_SplitsLongEdges()
        {
            // Arrange
            double[] coords = [0, 0, 10, 0, 0, 10];
            var mesh = XTriangulation2D.TriangulatePoints(coords);
            var options = TriangulationOptions2D.Default;
            options.MaximumEdgeLength = 3.0;
            options.MaxSteinerPoints = 128;

            // Act
            var refined = XMeshQuality2D.Refine(mesh, options);
            var validation = XMesh2DValidator.Validate(refined, options);

            // Assert
            ClassicAssert.Greater(refined.CountTriangles, 1);
            ClassicAssert.AreEqual(0, validation.BadEdgeTriangles);
        }

        [Test]
        public void XTriangulation2D_TriangulatePoints_WithEnforceQuality_AppliesRefine()
        {
            // Arrange
            double[] coords = [0, 0, 6, 0, 0, 6, 6, 6];
            var options = TriangulationOptions2D.Default;
            options.MaximumArea = 1.0;
            options.MaxSteinerPoints = 64;
            options.EnforceQuality = true;

            // Act
            var mesh = XTriangulation2D.TriangulatePoints(coords, options);
            var validation = XMesh2DValidator.Validate(mesh, options);

            // Assert
            ClassicAssert.Greater(mesh.CountTriangles, 2);
            ClassicAssert.AreEqual(0, validation.BadAreaTriangles);
        }

        [Test]
        public void XMesh2DValidator_IsConsistent_WithDelaunayMesh_ReturnsTrue()
        {
            // Arrange
            double[] coords = [0, 0, 1, 0, 1, 1, 0, 1, 0.5, 0.5];
            var mesh = XTriangulation2D.TriangulatePoints(coords);

            // Act
            var ok = XMesh2DValidator.IsConsistent(mesh);

            // Assert
            ClassicAssert.IsTrue(ok);
        }
        #endregion
    }
}
