using System;

using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace Lotus.Maths
{
    [TestFixture]
    public class TriangulationFacadeTests
    {
        #region Options / Input
        [Test]
        public void TriangulationOptions2D_Default_HasExpectedValues()
        {
            // Arrange & Act
            var options = TriangulationOptions2D.Default;

            // Assert
            ClassicAssert.AreEqual(XMathConstants.Epsilon_D, options.Epsilon);
            ClassicAssert.AreEqual(0.0, options.MinimumAngle);
            ClassicAssert.AreEqual(0.0, options.MaximumArea);
            ClassicAssert.AreEqual(0, options.MaxSteinerPoints);
            ClassicAssert.IsFalse(options.EnforceQuality);
            ClassicAssert.IsFalse(options.HasQualityConstraints);
        }

        [Test]
        public void TriangulationOptions2D_HasQualityConstraints_WhenAngleOrAreaSet()
        {
            // Arrange
            var byAngle = TriangulationOptions2D.Default;
            byAngle.MinimumAngle = 20.0;
            var byArea = TriangulationOptions2D.Default;
            byArea.MaximumArea = 1.5;

            // Act & Assert
            ClassicAssert.IsTrue(byAngle.HasQualityConstraints);
            ClassicAssert.IsTrue(byArea.HasQualityConstraints);
        }

        [Test]
        public void PolygonTriangulationInput2D_SetOuterAndHole_StoresContours()
        {
            // Arrange
            var input = new PolygonTriangulationInput2D();

            // Act
            input.SetOuterContour(
            [
                new Vector2d(0, 0),
                new Vector2d(4, 0),
                new Vector2d(4, 4),
                new Vector2d(0, 4)
            ]);
            var holeIndex = input.AddHole(
            [
                new Vector2d(1, 1),
                new Vector2d(2, 1),
                new Vector2d(1, 2)
            ]);
            input.AddSteinerPoint(new Vector2d(3, 3));

            // Assert
            ClassicAssert.AreEqual(4, input.OuterContour.Count);
            ClassicAssert.AreEqual(0, holeIndex);
            ClassicAssert.AreEqual(1, input.CountHoles);
            ClassicAssert.AreEqual(3, input.Holes[0].Count);
            ClassicAssert.AreEqual(1, input.SteinerPoints.Count);
        }

        [Test]
        public void PolygonTriangulationInput2D_SetOuterContour_FromCoords_ParsesInterleavedXY()
        {
            // Arrange
            var input = new PolygonTriangulationInput2D();
            double[] coords = [0, 0, 1, 0, 0, 1];

            // Act
            input.SetOuterContour(coords);

            // Assert
            ClassicAssert.AreEqual(3, input.OuterContour.Count);
            ClassicAssert.AreEqual(new Vector2d(1, 0), input.OuterContour[1]);
        }

        [Test]
        public void PolygonTriangulationInput2D_SetOuterContour_WithOddLength_Throws()
        {
            // Arrange
            var input = new PolygonTriangulationInput2D();
            double[] coords = [0, 0, 1];

            // Act & Assert
            Assert.Throws<ArgumentException>(() => input.SetOuterContour(coords));
        }

        [Test]
        public void TriangulationBuffers2D_Ensure_GrowsAndReturns()
        {
            // Arrange
            using var buffers = new TriangulationBuffers2D();

            // Act
            var coords = buffers.EnsureCoords(8);
            var triangles = buffers.EnsureTriangles(12);
            var halfedges = buffers.EnsureHalfedges(12);

            // Assert
            ClassicAssert.GreaterOrEqual(coords.Length, 8);
            ClassicAssert.GreaterOrEqual(triangles.Length, 12);
            ClassicAssert.GreaterOrEqual(halfedges.Length, 12);

            buffers.Return();
            ClassicAssert.IsNull(buffers.Coords);
            ClassicAssert.IsNull(buffers.Triangles);
            ClassicAssert.IsNull(buffers.Halfedges);
        }
        #endregion

        #region Facade validation
        [Test]
        public void XTriangulation2D_TriangulatePoints_WithLessThanThreePoints_Throws()
        {
            // Arrange
            double[] coords = [0, 0, 1, 0];

            // Act & Assert
            Assert.Throws<ArgumentException>(() => XTriangulation2D.TriangulatePoints(coords));
        }

        [Test]
        public void XTriangulation2D_TriangulatePoints_WithOddCoords_Throws()
        {
            // Arrange
            double[] coords = [0, 0, 1, 0, 0];

            // Act & Assert
            Assert.Throws<ArgumentException>(() => XTriangulation2D.TriangulatePoints(coords));
        }

        [Test]
        public void XTriangulation2D_TriangulatePoints_WithValidInput_ReturnsMesh()
        {
            // Arrange
            double[] coords = [0, 0, 1, 0, 0, 1];

            // Act
            var mesh = XTriangulation2D.TriangulatePoints(coords);

            // Assert
            ClassicAssert.AreEqual(3, mesh.CountVertices);
            ClassicAssert.AreEqual(1, mesh.CountTriangles);
            ClassicAssert.AreEqual(0.5, mesh.ComputeTotalArea(), 1e-9);
        }

        [Test]
        public void XTriangulation2D_TriangulatePolygon_WithNull_Throws()
        {
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => XTriangulation2D.TriangulatePolygon(null!));
        }

        [Test]
        public void XTriangulation2D_TriangulatePolygon_WithTooFewOuterPoints_Throws()
        {
            // Arrange
            var input = new PolygonTriangulationInput2D(
            [
                new Vector2d(0, 0),
                new Vector2d(1, 0)
            ]);

            // Act & Assert
            Assert.Throws<ArgumentException>(() => XTriangulation2D.TriangulatePolygon(input));
        }

        [Test]
        public void XTriangulation2D_TriangulatePolygon_WithValidInput_ReturnsMesh()
        {
            // Arrange
            var input = new PolygonTriangulationInput2D(
            [
                new Vector2d(0, 0),
                new Vector2d(1, 0),
                new Vector2d(0, 1)
            ]);

            // Act
            var mesh = XTriangulation2D.TriangulatePolygon(input);

            // Assert
            ClassicAssert.AreEqual(3, mesh.CountVertices);
            ClassicAssert.AreEqual(1, mesh.CountTriangles);
            ClassicAssert.AreEqual(0.5, mesh.ComputeTotalArea(), 1e-9);
        }

        [Test]
        public void XTriangulation2D_BuildVoronoi_WithEmptyMesh_Throws()
        {
            // Arrange
            var mesh = new Mesh2D();

            // Act & Assert
            Assert.Throws<ArgumentException>(() => XTriangulation2D.BuildVoronoi(mesh));
        }

        [Test]
        public void XTriangulation2D_Refine_WithEmptyMesh_Throws()
        {
            // Arrange
            var mesh = new Mesh2D();

            // Act & Assert
            Assert.Throws<ArgumentException>(() => XTriangulation2D.Refine(mesh, TriangulationOptions2D.Default));
        }
        #endregion

        #region Voronoi shell
        [Test]
        public void VoronoiDiagram2D_AddCell_StoresCell()
        {
            // Arrange
            var diagram = new VoronoiDiagram2D();
            var cell = new VoronoiCell2D(0, [new Vector2d(0, 0), new Vector2d(1, 0), new Vector2d(0, 1)]);

            // Act
            diagram.AddCell(cell);
            diagram.SetClipBounds(new Rect2d(0, 0, 10, 10));

            // Assert
            ClassicAssert.AreEqual(1, diagram.CountCells);
            ClassicAssert.AreEqual(0, diagram.Cells[0].SiteIndex);
            ClassicAssert.AreEqual(10.0, diagram.ClipBounds.Width);
        }
        #endregion
    }
}
