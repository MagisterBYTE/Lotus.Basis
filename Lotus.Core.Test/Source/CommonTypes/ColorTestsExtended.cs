using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;

namespace Lotus.Core.CommonTypes
{
    public class ColorTestsExtended
    {
        #region Constructors & Components
        [Fact]
        public void Constructors_InitializeComponentsCorrectly()
        {
            var gray = new TColor(128, 128, 128, 128);
            Assert.Equal((128, 128, 128, 128), (gray.R, gray.G, gray.B, gray.A));

            var rgb = new TColor(10, 20, 30);
            Assert.Equal((10, 20, 30, 255), (rgb.R, rgb.G, rgb.B, rgb.A));

            var rgba = new TColor(10, 20, 30, 40);
            Assert.Equal((10, 20, 30, 40), (rgba.R, rgba.G, rgba.B, rgba.A));

            var norm = new TColor(1.0f, 0.5f, 0.0f, 0.25f);
            Assert.Equal(255, norm.R);
            Assert.Equal(128, norm.G); // Round(0.5 * 255) = 128
            Assert.Equal(0, norm.B);
            Assert.Equal(64, norm.A);  // Round(0.25 * 255) = 64
        }

        [Fact]
        public void NormalizedProperties_GetAndSet_ClampAndRoundProperly()
        {
            var color = new TColor(0, 0, 0, 0)
            {
                RedComponent = 1.5f,
                GreenComponent = -0.2f,
                BlueComponent = 0.5f,
                AlphaComponent = 1.0f
            };

            Assert.Equal(255, color.R);
            Assert.Equal(0, color.G);
            Assert.Equal(128, color.B);
            Assert.Equal(255, color.A);

            Assert.Equal(1.0f, color.RedComponent, 3);
            Assert.Equal(0.0f, color.GreenComponent, 3);
            Assert.Equal(128 / 255.0f, color.BlueComponent, 4);
            Assert.Equal(1.0f, color.AlphaComponent, 3);
        }

        [Fact]
        public void Indexer_GetAndSet_WorksAndThrowsOutOfRange()
        {
            var color = new TColor(11, 22, 33, 44);
            Assert.Equal(11, color[0]);
            Assert.Equal(22, color[1]);
            Assert.Equal(33, color[2]);
            Assert.Equal(44, color[3]);

            color[0] = 55;
            color[1] = 66;
            color[2] = 77;
            color[3] = 88;
            Assert.Equal(new TColor(55, 66, 77, 88), color);

            Assert.Throws<ArgumentOutOfRangeException>(() => _ = color[-1]);
            Assert.Throws<ArgumentOutOfRangeException>(() => _ = color[4]);
            Assert.Throws<ArgumentOutOfRangeException>(() => color[4] = 1);
        }
        #endregion

        #region Packed Formats (RGBA, BGRA, ARGB, ABGR)
        [Fact]
        public void PackedRGBA_ConstructorToRGBAAndFromRGBA_AreConsistent()
        {
            var original = new TColor(0x11, 0x22, 0x33, 0x44);
            int packed = original.ToRGBA();

            Assert.Equal(0x11223344, packed);
            Assert.Equal(original, new TColor(packed));
            Assert.Equal(original, TColor.FromRGBA(packed));
        }

        [Fact]
        public void PackedBGRA_ToBGRAAndFromBGRA_AreConsistent()
        {
            var original = new TColor(0x11, 0x22, 0x33, 0x44); // R=11, G=22, B=33, A=44
            int packed = original.ToBGRA();

            Assert.Equal(0x33221144, packed);
            Assert.Equal(original, TColor.FromBGRA(packed));
            Assert.Equal(original, TColor.FromBGRA(0x33221144u));
        }

        [Fact]
        public void PackedARGB_ToARGBAndFromARGB_AreConsistent()
        {
            var original = new TColor(0x11, 0x22, 0x33, 0x44);
            int packed = original.ToARGB();

            Assert.Equal(0x44112233, packed);
            Assert.Equal(original, TColor.FromARGB(packed));
        }

        [Fact]
        public void PackedABGR_FromABGR_UnpacksCorrectly()
        {
            // 0xAABBGGRR -> A=0x44, B=0x33, G=0x22, R=0x11
            var unpacked = TColor.FromABGR(0x44332211);
            Assert.Equal(new TColor(0x11, 0x22, 0x33, 0x44), unpacked);
        }
        #endregion

        #region HEX & String Parsing / Formatting
        [Theory]
        [InlineData("#FF8000", 255, 128, 0, 255)]
        [InlineData("#FF800080", 255, 128, 0, 128)]
        [InlineData("ff800040", 255, 128, 0, 64)]
        [InlineData("#F80", 255, 136, 0, 255)]
        [InlineData("#F80C", 255, 136, 0, 204)]
        [InlineData("  #12345678  ", 0x12, 0x34, 0x56, 0x78)]
        public void TryParseHex_ValidStrings_ReturnsExpectedColor(string input, byte r, byte g, byte b, byte a)
        {
            Assert.True(TColor.TryParseHex(input, out var color));
            Assert.Equal(new TColor(r, g, b, a), color);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("#")]
        [InlineData("#12")]
        [InlineData("#12345")]
        [InlineData("#1234567")]
        [InlineData("#123456789")]
        [InlineData("#GGGGGG")]
        public void TryParseHex_InvalidStrings_ReturnsFalse(string? input)
        {
            Assert.False(TColor.TryParseHex(input, out _));
        }

        [Theory]
        [InlineData("10,20,30", 10, 20, 30, 255)]
        [InlineData("10, 20, 30, 40", 10, 20, 30, 40)]
        [InlineData("#AABBCCDD", 0xAA, 0xBB, 0xCC, 0xDD)]
        public void TryParse_SupportsBothHexAndCsv(string input, byte r, byte g, byte b, byte a)
        {
            Assert.True(TColor.TryParse(input, out var color));
            Assert.Equal(new TColor(r, g, b, a), color);
            Assert.Equal(color, TColor.DeserializeFromString(input));
        }

        [Fact]
        public void DeserializeFromString_InvalidInput_ThrowsFormatException()
        {
            Assert.Throws<FormatException>(() => TColor.DeserializeFromString("invalid_color"));
            Assert.Throws<FormatException>(() => TColor.DeserializeFromString("300,10,10"));
        }

        [Fact]
        public void HexFormatting_ProducesExpectedStrings()
        {
            var color = new TColor(0x1A, 0x2B, 0x3C, 0x4D);

            Assert.Equal("#1A2B3C", color.ToHexRgb());
            Assert.Equal("#1A2B3C4D", color.ToHexRgba());
            Assert.Equal("1a2b3c4d", color.ToStringHEX());
            Assert.Equal("1A,2B,3C,4D", $"{color.R:X2},{color.G:X2},{color.B:X2},{color.A:X2}");
            Assert.Equal("26,43,60,77", color.SerializeToString());
            Assert.Equal("#1A2B3C4D", color.ToString("HEX", CultureInfo.InvariantCulture));
            Assert.Equal("#1A2B3C", color.ToString("RGB", CultureInfo.InvariantCulture));
            Assert.Equal("26,43,60,77", color.ToString("CSV", CultureInfo.InvariantCulture));
        }
        #endregion

        #region Arithmetic & Color Operations
        [Fact]
        public void Add_ClampsAt255_InBothOverloads()
        {
            var a = new TColor(200, 100, 250, 255);
            var b = new TColor(100, 50, 10, 10);
            var expected = new TColor(255, 150, 255, 255);

            Assert.Equal(expected, a + b);
            Assert.Equal(expected, TColor.Add(a, b));

            TColor.Add(in a, in b, out var outResult);
            Assert.Equal(expected, outResult);
        }

        [Fact]
        public void Subtract_ClampsAt0_InBothOverloads()
        {
            var a = new TColor(50, 100, 10, 0);
            var b = new TColor(100, 40, 20, 10);
            var expected = new TColor(0, 60, 0, 0);

            Assert.Equal(expected, a - b);
            Assert.Equal(expected, TColor.Subtract(a, b));

            TColor.Subtract(in a, in b, out var outResult);
            Assert.Equal(expected, outResult);
        }

        [Fact]
        public void Modulate_MultipliesChannelsProperly()
        {
            var white = new TColor(255, 255, 255, 255);
            var half = new TColor(128, 128, 128, 255);
            var color = new TColor(200, 100, 50, 255);

            Assert.Equal(color, color * white);

            var modulated = color * half;
            Assert.Equal(new TColor((200 * 128) / 255, (100 * 128) / 255, (50 * 128) / 255, 255), modulated);

            TColor.Modulate(in color, in half, out var outResult);
            Assert.Equal(modulated, outResult);
        }

        [Fact]
        public void Scale_ScalesAndClamps_InBothOverloads()
        {
            var color = new TColor(100, 200, 50, 100);
            var expected = new TColor(200, 255, 100, 200);

            Assert.Equal(expected, color * 2.0f);
            Assert.Equal(expected, color * 2.0d);

            TColor.Scale(in color, 2.0f, out var outResult);
            Assert.Equal(expected, outResult);
        }

        [Fact]
        public void Lerp_InterpolatesAndClampsT()
        {
            var black = new TColor(0, 0, 0, 0);
            var white = new TColor(200, 100, 50, 250);

            Assert.Equal(black, TColor.Lerp(black, white, -0.5f));
            Assert.Equal(white, TColor.Lerp(black, white, 1.5f));
            Assert.Equal(new TColor(100, 50, 25, 125), TColor.Lerp(black, white, 0.5f));
        }

        [Fact]
        public void Negate_And_Clamp_WorkAsExpected()
        {
            var color = new TColor(10, 200, 255, 50);
            var negated = TColor.Negate(color);
            Assert.Equal(new TColor(245, 55, 0, 205), negated);

            TColor.Clamp(
                new TColor(5, 250, 120, 30),
                new TColor(10, 50, 100, 40),
                new TColor(200, 200, 150, 200),
                out var clamped);

            Assert.Equal(new TColor(10, 200, 120, 40), clamped);
        }

        [Fact]
        public void HsbConversion_RoundTrip_PreservesColor()
        {
            var original = new TColor(220, 110, 45, 180);
            var h = original.GetHSB_Hue();
            var s = original.GetHSB_Saturation();
            var b = original.GetHSB_Brightness();
            var restored = TColor.FromHsb(h, s, b, original.A);

            Assert.True(TColor.Approximately(original, restored, epsilon: 1, includeAlpha: true));
        }
        #endregion

        #region Equality & Comparison
        [Fact]
        public void CompareTo_ProvidesStrictWeakOrdering()
        {
            var list = new List<TColor>
            {
                new(10, 20, 30, 40),
                new(10, 20, 30, 10),
                new(10, 20, 10, 255),
                new(10, 5, 255, 255),
                new(5, 255, 255, 255)
            };

            list.Sort();

            Assert.Equal(new TColor(5, 255, 255, 255), list[0]);
            Assert.Equal(new TColor(10, 5, 255, 255), list[1]);
            Assert.Equal(new TColor(10, 20, 10, 255), list[2]);
            Assert.Equal(new TColor(10, 20, 30, 10), list[3]);
            Assert.Equal(new TColor(10, 20, 30, 40), list[4]);
        }
        #endregion

        #region System.Text.Json Serialization
        private sealed class ThemeDto
        {
            public TColor Primary { get; set; }
            public TColor Secondary { get; set; }
        }

        [Fact]
        public void JsonSerialization_SerializesAsHexRgba_AndDeserializesFromHexCsvAndObject()
        {
            var color = new TColor(0x12, 0x34, 0x56, 0x78);

            // Сериализация
            var json = JsonSerializer.Serialize(color);
            Assert.Equal("\"#12345678\"", json);

            // Десериализация из HEX
            var fromHex = JsonSerializer.Deserialize<TColor>(json);
            Assert.Equal(color, fromHex);

            // Десериализация из CSV-строки
            var fromCsv = JsonSerializer.Deserialize<TColor>("\"18,52,86,120\"");
            Assert.Equal(color, fromCsv);

            // Десериализация из JSON-объекта
            var fromObj = JsonSerializer.Deserialize<TColor>("""{"r": 18, "g": 52, "b": 86, "a": 120}""");
            Assert.Equal(color, fromObj);
        }

        [Fact]
        public void JsonSerialization_InsideDto_WorksCorrectly()
        {
            var dto = new ThemeDto
            {
                Primary = new TColor(255, 0, 128, 255),
                Secondary = new TColor(0, 255, 64, 128)
            };

            var json = JsonSerializer.Serialize(dto);
            var restored = JsonSerializer.Deserialize<ThemeDto>(json);

            Assert.NotNull(restored);
            Assert.Equal(dto.Primary, restored.Primary);
            Assert.Equal(dto.Secondary, restored.Secondary);
        }
        #endregion
    }
}
