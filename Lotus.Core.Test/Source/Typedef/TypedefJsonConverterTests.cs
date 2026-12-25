using System;
using System.Collections.Generic;
using System.Text.Json;

namespace Lotus.Core.Typedef
{
    /// <summary>
    /// Тесты JSON-конвертера константных объектов реестра.
    /// </summary>
    [Collection("Typedef")]
    public class TypedefJsonConverterTests
    {
        private enum TJsonColor
        {
            Red,
            Blue,
            Hidden
        }

        [Flags]
        private enum TJsonBits
        {
            None = 0,
            A = 1,
            B = 2
        }

        private sealed class JsonColor : TypedefRegistry<JsonColor, TJsonColor>
        {
            public static readonly JsonColor Red = new JsonColor(TJsonColor.Red, "Red");
            public static readonly JsonColor Blue = new JsonColor(TJsonColor.Blue, "Blue");

            public JsonColor(TJsonColor type, string defaultName)
                : base(type, defaultName)
            {
            }
        }

        private sealed class JsonBits : TypedefRegistry<JsonBits, TJsonBits>
        {
            public static readonly JsonBits Combined = new JsonBits((TJsonBits)3);

            public JsonBits(TJsonBits type)
                : base(type)
            {
            }
        }

        private sealed class PlainObject
        {
        }

        private static JsonSerializerOptions CreateOptions()
        {
            var options = new JsonSerializerOptions();
            options.Converters.Add(new TypedefJsonConverterFactory());
            return options;
        }

        /// <summary>
        /// Тест TypedefJsonConverterFactory - CanConvert принимает только CRTP-наследника реестра.
        /// </summary>
        [Fact]
        public void Factory_CanConvert_AcceptsOnlyRegistrySelfType()
        {
            var factory = new TypedefJsonConverterFactory();

            Assert.True(factory.CanConvert(typeof(JsonColor)));
            Assert.False(factory.CanConvert(typeof(PlainObject)));
            Assert.False(factory.CanConvert(typeof(TypedefObject<TJsonColor>)));
            Assert.False(factory.CanConvert(typeof(TypedefRegistry<JsonColor, TJsonColor>)));
        }

        /// <summary>
        /// Тест TypedefJsonConverterFactory.CreateConverter - создает типизированный конвертер и отвергает чужой тип.
        /// </summary>
        [Fact]
        public void Factory_CreateConverter_ReturnsTypedConverter()
        {
            var factory = new TypedefJsonConverterFactory();
            var converter = factory.CreateConverter(typeof(JsonColor), new JsonSerializerOptions());

            Assert.IsType<TypedefJsonConverter<JsonColor, TJsonColor>>(converter);
            Assert.Throws<NotSupportedException>(() => factory.CreateConverter(typeof(PlainObject), new JsonSerializerOptions()));
        }

        /// <summary>
        /// Тест JSON - константный объект сериализуется в имя перечисления и восстанавливается из реестра.
        /// </summary>
        [Fact]
        public void Converter_Roundtrip_UsesEnumNameAndRegistryInstance()
        {
            var options = CreateOptions();

            var json = JsonSerializer.Serialize(JsonColor.Red, options);
            Assert.Equal("\"Red\"", json);

            var restored = JsonSerializer.Deserialize<JsonColor>(json, options);
            Assert.Same(JsonColor.Red, restored);

            var caseInsensitive = JsonSerializer.Deserialize<JsonColor>("\"blue\"", options);
            Assert.Same(JsonColor.Blue, caseInsensitive);
        }

        /// <summary>
        /// Тест JSON - null сериализуется и десериализуется как null.
        /// </summary>
        [Fact]
        public void Converter_Null_RoundtripsAsNull()
        {
            var options = CreateOptions();

            Assert.Equal("null", JsonSerializer.Serialize<JsonColor?>(null, options));
            Assert.Null(JsonSerializer.Deserialize<JsonColor?>("null", options));
        }

        /// <summary>
        /// Тест JSON - некорректные входные данные дают JsonException.
        /// </summary>
        [Fact]
        public void Converter_InvalidPayload_ThrowsJsonException()
        {
            var options = CreateOptions();

            Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<JsonColor>("1", options));
            Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<JsonColor>("\"\"", options));
            Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<JsonColor>("\"   \"", options));
            Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<JsonColor>("\"Unknown\"", options));
            Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<JsonColor>("\"Hidden\"", options));
        }

        /// <summary>
        /// Тест JSON - объект без строкового имени перечисления нельзя сериализовать.
        /// </summary>
        [Fact]
        public void Converter_Write_UndefinedEnumName_ThrowsJsonException()
        {
            var options = CreateOptions();
            Assert.Throws<JsonException>(() => JsonSerializer.Serialize(JsonBits.Combined, options));
        }

        /// <summary>
        /// Тест JSON - константный объект можно использовать как ключ словаря.
        /// </summary>
        [Fact]
        public void Converter_DictionaryKey_UsesEnumName()
        {
            var options = CreateOptions();
            var source = new Dictionary<JsonColor, int>
            {
                [JsonColor.Red] = 1,
                [JsonColor.Blue] = 2
            };

            var json = JsonSerializer.Serialize(source, options);
            Assert.Contains("\"Red\":1", json);
            Assert.Contains("\"Blue\":2", json);

            var restored = JsonSerializer.Deserialize<Dictionary<JsonColor, int>>(json, options);
            Assert.NotNull(restored);
            Assert.Equal(1, restored[JsonColor.Red]);
            Assert.Equal(2, restored[JsonColor.Blue]);
        }

        /// <summary>
        /// Тест JSON - некорректный ключ словаря дает JsonException.
        /// </summary>
        [Fact]
        public void Converter_DictionaryKey_InvalidName_ThrowsJsonException()
        {
            var options = CreateOptions();
            Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<Dictionary<JsonColor, int>>("{\"\":1}", options));
            Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<Dictionary<JsonColor, int>>("{\"Unknown\":1}", options));
        }
    }
}
