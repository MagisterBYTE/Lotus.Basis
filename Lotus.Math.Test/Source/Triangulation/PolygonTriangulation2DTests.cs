using System;

using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace Lotus.Maths
{
    [TestFixture]
    public class PolygonTriangulation2DTests
    {
        #region Preprocessor
        [Test]
        public void XPolygonPreprocessor_Process_DeduplicatesAndForcesWinding()
        {
            // Arrange: CW outer with duplicate closing vertex, CCW hole (should become CW)
            var input = new PolygonTriangulationInput2D();
            input.SetOuterContour(
            [
                new Vector2D(0, 0),
                new Vector2D(0, 4),
                new Vector2D(4, 4),
                new Vector2D(4, 0),
                new Vector2D(0, 0)
            ]);
            input.AddHole(
            [
                new Vector2D(1, 1),
                new Vector2D(2, 1),
                new Vector2D(1, 2)
            ]);

            // Act
            var prepared = XPolygonPreprocessor.Process(input, 1e-9);

            // Assert
            ClassicAssert.AreEqual(4, prepared.OuterContour.Count);
            ClassicAssert.Greater(XPolygonPreprocessor.ComputeSignedArea(prepared.OuterContour), 0.0);
            ClassicAssert.AreEqual(1, prepared.CountHoles);
            ClassicAssert.Less(XPolygonPreprocessor.ComputeSignedArea(prepared.Holes[0]), 0.0);
        }

        [Test]
        public void XPolygonPreprocessor_Process_DropsDegenerateHole()
        {
            // Arrange
            var input = new PolygonTriangulationInput2D(
            [
                new Vector2D(0, 0),
                new Vector2D(3, 0),
                new Vector2D(0, 3)
            ]);
            input.AddHole(
            [
                new Vector2D(1, 1),
                new Vector2D(1, 1),
                new Vector2D(1, 1)
            ]);

            // Act
            var prepared = XPolygonPreprocessor.Process(input, 1e-9);

            // Assert
            ClassicAssert.AreEqual(0, prepared.CountHoles);
        }

        [Test]
        public void XPolygonPreprocessor_Process_WithDegenerateOuter_Throws()
        {
            // Arrange
            var input = new PolygonTriangulationInput2D(
            [
                new Vector2D(0, 0),
                new Vector2D(1, 0),
                new Vector2D(0.5, 0)
            ]);

            // Act & Assert
            Assert.Throws<ArgumentException>(() => XPolygonPreprocessor.Process(input, 1e-9));
        }
        #endregion

        #region Triangulation
        [Test]
        public void XPolygonTriangulator2D_Triangulate_ConvexQuad_ReturnsTwoTriangles()
        {
            // Arrange
            var input = new PolygonTriangulationInput2D(
            [
                new Vector2D(0, 0),
                new Vector2D(2, 0),
                new Vector2D(2, 2),
                new Vector2D(0, 2)
            ]);

            // Act
            var mesh = XPolygonTriangulator2D.Triangulate(input, 1e-9);

            // Assert
            ClassicAssert.AreEqual(2, mesh.CountTriangles);
            ClassicAssert.AreEqual(4.0, mesh.ComputeTotalArea(), 1e-9);
        }

        [Test]
        public void XPolygonTriangulator2D_Triangulate_ConcaveArrow_MatchesPolygonArea()
        {
            // Arrange: concave quad (arrow notch)
            var input = new PolygonTriangulationInput2D(
            [
                new Vector2D(0, 0),
                new Vector2D(3, 0),
                new Vector2D(1, 1),
                new Vector2D(3, 2),
                new Vector2D(0, 2)
            ]);
            var expectedArea = Math.Abs(XPolygonPreprocessor.ComputeSignedArea(input.OuterContour));

            // Act
            var mesh = XTriangulation2D.TriangulatePolygon(input);

            // Assert
            ClassicAssert.GreaterOrEqual(mesh.CountTriangles, 3);
            ClassicAssert.AreEqual(expectedArea, mesh.ComputeTotalArea(), 1e-8);
        }

        [Test]
        public void XPolygonTriangulator2D_Triangulate_WithHole_SubtractsHoleArea()
        {
            // Arrange: unit square with smaller square hole
            var input = new PolygonTriangulationInput2D(
            [
                new Vector2D(0, 0),
                new Vector2D(4, 0),
                new Vector2D(4, 4),
                new Vector2D(0, 4)
            ]);
            input.AddHole(
            [
                new Vector2D(1, 1),
                new Vector2D(1, 2),
                new Vector2D(2, 2),
                new Vector2D(2, 1)
            ]);

            // Act
            var mesh = XTriangulation2D.TriangulatePolygon(input);

            // Assert
            ClassicAssert.AreEqual(15.0, mesh.ComputeTotalArea(), 1e-8);
            ClassicAssert.GreaterOrEqual(mesh.CountTriangles, 8);
        }

        [Test]
        public void XPolygonTriangulator2D_Triangulate_StarLikeConcave_Succeeds()
        {
            // Arrange: simple concave "C" / comb-like polygon
            var input = new PolygonTriangulationInput2D(
            [
                new Vector2D(0, 0),
                new Vector2D(5, 0),
                new Vector2D(5, 1),
                new Vector2D(1, 1),
                new Vector2D(1, 2),
                new Vector2D(5, 2),
                new Vector2D(5, 3),
                new Vector2D(0, 3)
            ]);
            var expectedArea = Math.Abs(XPolygonPreprocessor.ComputeSignedArea(input.OuterContour));

            // Act
            var mesh = XTriangulation2D.TriangulatePolygon(input);

            // Assert
            ClassicAssert.AreEqual(expectedArea, mesh.ComputeTotalArea(), 1e-8);
            ClassicAssert.GreaterOrEqual(mesh.CountTriangles, 6);
        }

        [Test]
        public void XPolygonTriangulator2D_Triangulate_WithSteinerPoint_IncreasesTriangleCount()
        {
            // Arrange
            var input = new PolygonTriangulationInput2D(
            [
                new Vector2D(0, 0),
                new Vector2D(2, 0),
                new Vector2D(2, 2),
                new Vector2D(0, 2)
            ]);
            input.AddSteinerPoint(new Vector2D(1, 1));

            // Act
            var mesh = XTriangulation2D.TriangulatePolygon(input);

            // Assert
            ClassicAssert.AreEqual(5, mesh.CountVertices);
            ClassicAssert.AreEqual(4, mesh.CountTriangles);
            ClassicAssert.AreEqual(4.0, mesh.ComputeTotalArea(), 1e-8);
        }

        [Test]
        public void XPolygonTriangulator2D_Triangulate_NestedHole_Works()
        {
            // Arrange: outer + one hole (nested holes as separate contours)
            var input = new PolygonTriangulationInput2D(
            [
                new Vector2D(0, 0),
                new Vector2D(6, 0),
                new Vector2D(6, 6),
                new Vector2D(0, 6)
            ]);
            input.AddHole(
            [
                new Vector2D(2, 2),
                new Vector2D(2, 4),
                new Vector2D(4, 4),
                new Vector2D(4, 2)
            ]);

            // Act
            var mesh = XTriangulation2D.TriangulatePolygon(input);

            // Assert
            ClassicAssert.AreEqual(32.0, mesh.ComputeTotalArea(), 1e-8);
        }
        #endregion
    }
}
