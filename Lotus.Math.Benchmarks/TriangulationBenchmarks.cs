using System;

using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;

using Lotus.Maths;

namespace Lotus.Maths.Benchmarks
{
    /// <summary>
    /// Бенчмарки триангуляции облака точек (Delaunay).
    /// </summary>
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    public class TriangulationPointsBenchmarks
    {
        private double[] _coords = [];

        [Params(1_000, 10_000, 100_000)]
        public int PointCount { get; set; }

        [GlobalSetup]
        public void Setup()
        {
            _coords = CreateRandomCoords(PointCount, seed: 12345);
        }

        [Benchmark(Description = "XTriangulation2D.TriangulatePoints")]
        public Mesh2D TriangulatePoints()
        {
            return XTriangulation2D.TriangulatePoints(_coords);
        }

        [Benchmark(Description = "XDelaunator2D.Triangulate")]
        public DelaunatorResult2D DelaunatorOnly()
        {
            return XDelaunator2D.Triangulate(_coords);
        }

        private static double[] CreateRandomCoords(int pointCount, int seed)
        {
            var random = new Random(seed);
            var coords = new double[pointCount * 2];
            for (var i = 0; i < pointCount; i++)
            {
                coords[i * 2] = random.NextDouble() * 1000.0;
                coords[(i * 2) + 1] = random.NextDouble() * 1000.0;
            }

            return coords;
        }
    }

    /// <summary>
    /// Бенчмарки триангуляции полигона с отверстием.
    /// </summary>
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    public class TriangulationPolygonBenchmarks
    {
        private PolygonTriangulationInput2D _input = null!;

        [Params(64, 256, 1024)]
        public int OuterVertexCount { get; set; }

        [GlobalSetup]
        public void Setup()
        {
            _input = CreatePolygonWithHole(OuterVertexCount);
        }

        [Benchmark(Description = "XTriangulation2D.TriangulatePolygon")]
        public Mesh2D TriangulatePolygon()
        {
            return XTriangulation2D.TriangulatePolygon(_input);
        }

        private static PolygonTriangulationInput2D CreatePolygonWithHole(int outerCount)
        {
            var input = new PolygonTriangulationInput2D();
            var outer = new Vector2D[outerCount];
            for (var i = 0; i < outerCount; i++)
            {
                var angle = (Math.PI * 2.0 * i) / outerCount;
                outer[i] = new Vector2D(Math.Cos(angle) * 10.0, Math.Sin(angle) * 10.0);
            }

            input.SetOuterContour(outer);

            var holeCount = Math.Max(8, outerCount / 8);
            var hole = new Vector2D[holeCount];
            for (var i = 0; i < holeCount; i++)
            {
                var angle = (Math.PI * 2.0 * i) / holeCount;
                // CW hole
                hole[holeCount - 1 - i] = new Vector2D(Math.Cos(angle) * 3.0, Math.Sin(angle) * 3.0);
            }

            input.AddHole(hole);
            return input;
        }
    }
}
