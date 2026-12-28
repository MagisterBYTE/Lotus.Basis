using System;
using Lotus.Core;
using Xunit;

namespace Lotus.Core.Extensions
{
    public class ObjectExtensionTests
    {
        private sealed class SampleConfig
        {
            public string Host { get; set; } = string.Empty;
            public int Port { get; set; }
        }

        private sealed class BrokenEqualsClass
        {
            // Имитация класса с неаккуратным Equals без проверки на null
            public override bool Equals(object? obj)
            {
                return obj!.GetHashCode() == GetHashCode();
            }

            public override int GetHashCode() => 42;
        }

        #region Null Checks Tests
        [Fact]
        public void IsObjectNull_And_IsObjectNotNull_WorkCorrectlyForReferenceTypes()
        {
            SampleConfig? nullObj = null;
            Assert.True(nullObj.IsObjectNull());
            Assert.False(nullObj.IsObjectNotNull());

            var validObj = new SampleConfig { Host = "localhost", Port = 8080 };
            Assert.False(validObj.IsObjectNull());
            Assert.True(validObj.IsObjectNotNull());

            // Проверка работы анализатора nullability (без предупреждений CS8602)
            if (validObj.IsObjectNotNull())
            {
                Assert.Equal("localhost", validObj.Host);
            }
        }

        [Fact]
        public void IsObjectNull_DoesNotInvokeCustomEqualsOnPlainCSharpClasses()
        {
            var obj = new BrokenEqualsClass();

            // В старой реализации вызов obj.Equals(null) внутри BrokenEqualsClass выбросил бы NullReferenceException
            Assert.False(obj.IsObjectNull());
            Assert.True(obj.IsObjectNotNull());
        }

        [Fact]
        public void OrNull_ReturnsNullForNullAndInstanceForValidObject()
        {
            SampleConfig? nullObj = null;
            Assert.Null(nullObj.OrNull());

            var validObj = new SampleConfig { Port = 9000 };
            Assert.Same(validObj, validObj.OrNull());
        }
        #endregion

        #region Fluent Helpers Tests
        [Fact]
        public void With_ConfiguresObjectAndReturnsSameInstance()
        {
            var config = new SampleConfig()
                .With(c => c.Host = "127.0.0.1")
                .With(c => c.Port = 5000);

            Assert.Equal("127.0.0.1", config.Host);
            Assert.Equal(5000, config.Port);
        }

        [Fact]
        public void With_NullArguments_ThrowsArgumentNullException()
        {
            SampleConfig? nullObj = null;
            Assert.Throws<ArgumentNullException>(() => nullObj!.With(_ => { }));

            var validObj = new SampleConfig();
            Assert.Throws<ArgumentNullException>(() => validObj.With(null!));
        }

        [Fact]
        public void Map_TransformsObjectToTargetType()
        {
            var config = new SampleConfig { Host = "example.com", Port = 443 };
            var url = config.Map(c => $"https://{c.Host}:{c.Port}");

            Assert.Equal("https://example.com:443", url);
        }

        [Fact]
        public void AsOrNull_CastsSafelyWithoutThrowing()
        {
            object obj = new SampleConfig { Host = "api.local" };
            var casted = obj.AsOrNull<SampleConfig>();
            Assert.NotNull(casted);
            Assert.Equal("api.local", casted.Host);

            Assert.Null(obj.AsOrNull<string>());
            Assert.Null(((object?)null).AsOrNull<SampleConfig>());
        }
        #endregion
    }
}
