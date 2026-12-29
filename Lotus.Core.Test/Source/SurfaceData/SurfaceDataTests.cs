using System;
using Xunit;
using Lotus.Core;

namespace Lotus.Core.SurfaceData
{
    public class SurfaceDataTests
    {
        #region SurfaceData<T> Base Tests
        [Fact]
        public void Constructors_InitializeProperly()
        {
            var defaultSurface = new SurfaceData<int>();
            Assert.Equal(1, defaultSurface.Width);
            Assert.Equal(1, defaultSurface.Height);
            Assert.Equal(1, defaultSurface.Rank);
            Assert.Equal(0, defaultSurface[0]);

            var sizedSurface = new SurfaceData<int>(4, 3, 7);
            Assert.Equal(4, sizedSurface.Width);
            Assert.Equal(3, sizedSurface.Height);
            Assert.Equal(2, sizedSurface.Rank);
            Assert.Equal(12, sizedSurface.Count);
            Assert.All(sizedSurface.Data, v => Assert.Equal(7, v));

            var raw = new[] { 1, 2, 3, 4, 5, 6 };
            var fromData = new SurfaceData<int>(raw, 3, 2);
            Assert.Equal(3, fromData.Width);
            Assert.Equal(2, fromData.Height);
            Assert.Equal(5, fromData[1, 1]);

            var copy = new SurfaceData<int>(fromData);
            copy[1, 1] = 99;
            Assert.Equal(5, fromData[1, 1]);
            Assert.Equal(99, copy[1, 1]);
        }

        [Fact]
        public void Constructors_InvalidArguments_Throw()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new SurfaceData<int>(0, 5));
            Assert.Throws<ArgumentOutOfRangeException>(() => new SurfaceData<int>(5, -1));
            Assert.Throws<ArgumentException>(() => new SurfaceData<int>(new[] { 1, 2, 3 }, 2, 2));
        }

        [Fact]
        public void Bounds_And_SafeAccess_WorkCorrectly()
        {
            var surface = new SurfaceData<int>(3, 2);
            surface[2, 1] = 42;

            Assert.True(surface.Contains(2, 1));
            Assert.False(surface.Contains(3, 1));
            Assert.False(surface.Contains(-1, 0));

            Assert.True(surface.TryGet(2, 1, out var val));
            Assert.Equal(42, val);

            Assert.False(surface.TryGet(5, 5, out var outOfBoundsVal));
            Assert.Equal(0, outOfBoundsVal);

            Assert.True(surface.TrySet(0, 0, 15));
            Assert.Equal(15, surface[0, 0]);
            Assert.False(surface.TrySet(0, 2, 99));
        }

        [Fact]
        public void Span_And_GetRowSpan_WorkCorrectly()
        {
            var surface = new SurfaceData<int>(new[]
            {
                1, 2, 3,
                4, 5, 6
            }, 3, 2);

            var row1 = surface.GetRowSpan(1);
            Assert.Equal(3, row1.Length);
            Assert.Equal(4, row1[0]);
            Assert.Equal(6, row1[2]);

            row1[1] = 50;
            Assert.Equal(50, surface[1, 1]);

            surface.AsSpan().Fill(9);
            Assert.All(surface.Data, x => Assert.Equal(9, x));
        }

        [Fact]
        public void SubSurface_ExtractsRegionCorrectly()
        {
            var surface = new SurfaceInt(new[]
            {
                1,  2,  3,  4,
                5,  6,  7,  8,
                9, 10, 11, 12
            }, 4, 3);

            var sub = surface.SubSurface(1, 1, 2, 2);
            Assert.IsType<SurfaceInt>(sub);
            Assert.Equal(2, sub.Width);
            Assert.Equal(2, sub.Height);
            Assert.Equal(6, sub[0, 0]);
            Assert.Equal(7, sub[1, 0]);
            Assert.Equal(10, sub[0, 1]);
            Assert.Equal(11, sub[1, 1]);
        }

        [Fact]
        public void Blit_CopiesWithClipping()
        {
            var dest = new SurfaceInt(4, 4, 0);
            var src = new SurfaceInt(new[]
            {
                1, 2,
                3, 4
            }, 2, 2);

            // Вставка с отрицательным смещением (обрезается верхний левый угол src)
            dest.Blit(src, -1, -1);
            Assert.Equal(4, dest[0, 0]);
            Assert.Equal(0, dest[1, 0]);

            // Вставка за правый нижний край
            dest.Blit(src, 3, 3);
            Assert.Equal(1, dest[3, 3]);
        }

        [Fact]
        public void Flip_And_Rotate90_TransformCorrectly()
        {
            var surface = new SurfaceInt(new[]
            {
                1, 2,
                3, 4
            }, 2, 2);

            var flipH = (SurfaceInt)surface.Clone();
            flipH.FlipHorizontal();
            Assert.Equal(new[] { 2, 1, 4, 3 }, flipH.Data);

            var flipV = (SurfaceInt)surface.Clone();
            flipV.FlipVertical();
            Assert.Equal(new[] { 3, 4, 1, 2 }, flipV.Data);

            var rotCw = surface.Rotate90(clockwise: true);
            Assert.IsType<SurfaceInt>(rotCw);
            Assert.Equal(new[] { 3, 1, 4, 2 }, rotCw.Data);

            var rotCcw = surface.Rotate90(clockwise: false);
            Assert.Equal(new[] { 2, 4, 1, 3 }, rotCcw.Data);
        }
        #endregion

        #region SurfaceInt Tests
        [Fact]
        public void SurfaceInt_BilinearSample_And_MathOperations()
        {
            var surface = new SurfaceInt(new[]
            {
                0, 10,
                20, 30
            }, 2, 2);

            // Центр 2x2: среднее (0 + 10 + 20 + 30) / 4 = 15
            Assert.Equal(15, surface.Sample(0.5, 0.5, useBilinear: true));

            var resized = surface.Resized(4, 4, useBilinear: true);
            Assert.IsType<SurfaceInt>(resized);
            Assert.Equal(4, resized.Width);
            Assert.Equal(4, resized.Height);
            Assert.Equal(2, surface.Width); // оригинал не изменен

            surface.GetMinMax(out var min, out var max);
            Assert.Equal(0, min);
            Assert.Equal(30, max);

            surface.Add(5);
            Assert.Equal(new[] { 5, 15, 25, 35 }, surface.Data);

            surface.Multiply(2.0);
            Assert.Equal(new[] { 10, 30, 50, 70 }, surface.Data);

            surface.Clamp(20, 50);
            Assert.Equal(new[] { 20, 30, 50, 50 }, surface.Data);
        }
        #endregion

        #region SurfaceFloat & SurfaceDouble Tests
        [Fact]
        public void SurfaceFloat_Normalize_And_Sample()
        {
            var surface = new SurfaceFloat(new[] { 10f, 20f, 30f, 50f }, 2, 2);

            Assert.Equal(27.5f, surface.Sample(0.5, 0.5, useBilinear: true), 3);

            surface.Normalize();
            Assert.Equal(0.0f, surface[0, 0], 4);
            Assert.Equal(0.25f, surface[1, 0], 4);
            Assert.Equal(0.5f, surface[0, 1], 4);
            Assert.Equal(1.0f, surface[1, 1], 4);
        }

        [Fact]
        public void SurfaceDouble_Normalize_And_Sample()
        {
            var surface = new SurfaceDouble(new[] { -10.0, 0.0, 10.0, 30.0 }, 2, 2);

            Assert.Equal(7.5, surface.Sample(0.5, 0.5, useBilinear: true), 6);

            surface.Normalize();
            Assert.Equal(0.0, surface[0, 0], 6);
            Assert.Equal(0.25, surface[1, 0], 6);
            Assert.Equal(0.5, surface[0, 1], 6);
            Assert.Equal(1.0, surface[1, 1], 6);
        }
        #endregion

        #region SurfaceColor Tests
        [Fact]
        public void SurfaceColor_Buffers_RGBA_BGRA_ARGB()
        {
            var c1 = new TColor(10, 20, 30, 255);
            var c2 = new TColor(40, 50, 60, 128);
            var surface = new SurfaceColor(new[] { c1, c2 }, 2, 1);

            // Прямой доступ как Span<byte> (RGBA)
            var rgbaSpan = surface.AsByteSpanRGBA();
            Assert.Equal(8, rgbaSpan.Length);
            Assert.Equal(10, rgbaSpan[0]);
            Assert.Equal(20, rgbaSpan[1]);
            Assert.Equal(30, rgbaSpan[2]);
            Assert.Equal(255, rgbaSpan[3]);

            // BGRA буфер (WPF / Avalonia / Skia)
            var bgra = new byte[8];
            surface.CopyToBytesBGRA(bgra);
            Assert.Equal(30, bgra[0]); // B
            Assert.Equal(20, bgra[1]); // G
            Assert.Equal(10, bgra[2]); // R
            Assert.Equal(255, bgra[3]); // A

            var restoredFromBgra = new SurfaceColor(2, 1);
            restoredFromBgra.SetFromBytesBGRA(bgra, 2, 1);
            Assert.Equal(c1, restoredFromBgra[0]);
            Assert.Equal(c2, restoredFromBgra[1]);

            // Int ARGB буфер
            var argb = new int[2];
            surface.CopyToIntARGB(argb);
            var restoredFromArgb = new SurfaceColor(2, 1);
            restoredFromArgb.SetFromIntARGB(argb, 2, 1);
            Assert.Equal(c1, restoredFromArgb[0]);
            Assert.Equal(c2, restoredFromArgb[1]);
        }

        [Fact]
        public void SurfaceColor_BilinearSample_And_ColorOperations()
        {
            var black = new TColor(0, 0, 0, 255);
            var white = new TColor(255, 255, 255, 255);
            var surface = new SurfaceColor(new[] { black, white }, 2, 1);

            var mid = surface.Sample(0.5, 0.0, useBilinear: true);
            Assert.InRange(mid.R, 127, 128);
            Assert.InRange(mid.G, 127, 128);
            Assert.InRange(mid.B, 127, 128);
            Assert.Equal(255, mid.A);

            var red = new TColor(200, 100, 50, 255);
            var target = new TColor(10, 20, 30, 255);
            var colorSurface = new SurfaceColor(new[] { red, target }, 2, 1);

            var replaced = colorSurface.ReplaceColor(red, new TColor(0, 255, 0, 255));
            Assert.Equal(1, replaced);
            Assert.Equal(new TColor(0, 255, 0, 255), colorSurface[0]);

            colorSurface.SetAlpha(128);
            Assert.Equal(128, colorSurface[0].A);
            Assert.Equal(128, colorSurface[1].A);

            colorSurface.Tint(new TColor(255, 0, 255, 255));
            Assert.Equal(0, colorSurface[0].G);
        }
        #endregion

        #region SurfaceOklabColor Tests
        [Fact]
        public void SurfaceOklabColor_Buffers_And_SurfaceColorConversion()
        {
            var c1 = new TColor(10, 20, 30, 255);
            var c2 = new TColor(40, 50, 60, 128);
            var source = new SurfaceColor(new[] { c1, c2 }, 2, 1);
            var surface = new SurfaceOklabColor(source);

            Assert.Equal(2, surface.Count);
            Assert.Equal(TOklabColor.FromColor(c1), surface[0]);
            Assert.Equal(TOklabColor.FromColor(c2), surface[1]);

            var floatSpan = surface.AsFloatSpan();
            Assert.Equal(6, floatSpan.Length);
            Assert.Equal(surface[0].L, floatSpan[0]);
            Assert.Equal(surface[0].A, floatSpan[1]);
            Assert.Equal(surface[0].B, floatSpan[2]);

            var floats = new float[6];
            surface.CopyToFloats(floats);
            var restoredFromFloats = new SurfaceOklabColor(2, 1);
            restoredFromFloats.SetFromFloats(floats, 2, 1);
            Assert.Equal(surface[0], restoredFromFloats[0]);
            Assert.Equal(surface[1], restoredFromFloats[1]);

            var bytes = new byte[24];
            surface.CopyToBytes(bytes);
            var restoredFromBytes = new SurfaceOklabColor(2, 1);
            restoredFromBytes.SetFromBytes(bytes, 2, 1);
            Assert.Equal(surface[0], restoredFromBytes[0]);
            Assert.Equal(surface[1], restoredFromBytes[1]);

            var restoredColor = surface.ToSurfaceColor();
            Assert.Equal(255, restoredColor[0].A);
            Assert.Equal(255, restoredColor[1].A);
            Assert.InRange(Math.Abs(restoredColor[0].R - c1.R), 0, 1);
            Assert.InRange(Math.Abs(restoredColor[0].G - c1.G), 0, 1);
            Assert.InRange(Math.Abs(restoredColor[0].B - c1.B), 0, 1);
        }

        [Fact]
        public void SurfaceOklabColor_ReplaceColor_And_Span()
        {
            var red = TOklabColor.FromColor(new TColor(200, 40, 40, 255));
            var blue = TOklabColor.FromColor(new TColor(40, 40, 200, 255));
            var surface = new SurfaceOklabColor(new[] { red, blue }, 2, 1);

            var span = surface.AsSpan();
            Assert.Equal(2, span.Length);
            Assert.Equal(red, span[0]);

            var replaced = surface.ReplaceColor(red, blue);
            Assert.Equal(1, replaced);
            Assert.Equal(blue, surface[0]);
        }
        #endregion
    }

    public class ColorGradingTests
    {
        [Fact]
        public void Apply_PreservesAlpha_AndWritesDestination()
        {
            var target = new SurfaceColor(new[]
            {
                new TColor(180, 40, 40, 200),
                new TColor(40, 40, 180, 128)
            }, 2, 1);
            var reference = new SurfaceColor(new[]
            {
                new TColor(40, 180, 40, 255),
                new TColor(180, 180, 40, 255)
            }, 2, 1);
            var destination = new SurfaceColor(2, 1);

            XColorGrading.Apply(target, reference, destination);

            Assert.Equal(200, destination[0].A);
            Assert.Equal(128, destination[1].A);
        }

        [Fact]
        public void Apply_DestinationSmallerThanTarget_Throws()
        {
            var target = new TColor[] { new TColor(10, 20, 30), new TColor(40, 50, 60) };
            var reference = new TColor[] { new TColor(70, 80, 90) };
            var destination = new TColor[1];

            Assert.Throws<ArgumentException>(() => XColorGrading.Apply(target, reference, destination));
        }
    }
}
