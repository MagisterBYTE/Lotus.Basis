using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text.Json;
using Lotus.Core;
using Xunit;

namespace Lotus.Core.CommonTypes
{
    public class ObservedTests
    {
        #region Notifications & Events (OnChanged / PropertyChanged)
        [Fact]
        public void ValueSetter_WhenValueChanges_InvokesOnChangedAndPropertyChanged()
        {
            int? callbackValue = null;
            var changedProperties = new List<string?>();

            var observed = new ValueObserved<int>(10, v => callbackValue = v);
            observed.PropertyChanged += (_, e) => changedProperties.Add(e.PropertyName);

            observed.Value = 42;

            Assert.Equal(42, observed.Value);
            Assert.Equal(42, callbackValue);
            Assert.Single(changedProperties);
            Assert.Equal(nameof(ValueObserved<int>.Value), changedProperties[0]);
        }

        [Fact]
        public void ValueSetter_WhenSameValueAssigned_DoesNotInvokeEvents()
        {
            var callCount = 0;
            var propChangedCount = 0;

            var observed = new ValueObserved<string>("hello", _ => callCount++);
            observed.PropertyChanged += (_, _) => propChangedCount++;

            observed.Value = "hello";

            Assert.Equal(0, callCount);
            Assert.Equal(0, propChangedCount);
        }

        [Fact]
        public void ReferenceSemantics_PassingToMethod_PreservesSubscribers()
        {
            var received = 0;
            var counter = new IntObserved(0, v => received = v);

            void Increment(IntObserved target) => target.Value += 5;

            Increment(counter);

            Assert.Equal(5, counter.Value);
            Assert.Equal(5, received);
        }

        [Fact]
        public void NotifyValueChanged_ForcesNotificationWithoutValueChange()
        {
            var callCount = 0;
            var observed = new BoolObserved(true, _ => callCount++);

            observed.NotifyValueChanged();

            Assert.Equal(1, callCount);
        }
        #endregion

        #region SetValue Behavior
        [Fact]
        public void SetValue_WithNotifyFalse_UpdatesValueSilently()
        {
            var callCount = 0;
            var propChangedCount = 0;

            var observed = new SingleObserved(1.5f, _ => callCount++);
            observed.PropertyChanged += (_, _) => propChangedCount++;

            observed.SetValue(9.75f, notify: false);

            Assert.Equal(9.75f, observed.Value);
            Assert.Equal(0, callCount);
            Assert.Equal(0, propChangedCount);
        }

        [Fact]
        public void SetValue_WithNotifyTrue_UpdatesValueAndInvokesEvents()
        {
            float? lastValue = null;
            var propChangedCount = 0;

            var observed = new SingleObserved(1.5f, v => lastValue = v);
            observed.PropertyChanged += (_, _) => propChangedCount++;

            observed.SetValue(3.25f, notify: true);

            Assert.Equal(3.25f, observed.Value);
            Assert.Equal(3.25f, lastValue);
            Assert.Equal(1, propChangedCount);
        }

        [Fact]
        public void SetValue_WhenValueUnchanged_DoesNotNotifyEvenIfNotifyTrue()
        {
            var callCount = 0;
            var observed = new IntObserved(100, _ => callCount++);

            observed.SetValue(100, notify: true);

            Assert.Equal(0, callCount);
        }
        #endregion

        #region Concrete Subclasses, Cloning, Equality & Comparison
        [Fact]
        public void ConcreteSubclasses_ConstructorsAndConversions_WorkProperly()
        {
            var b = new BoolObserved(true);
            bool bVal = b;
            Assert.True(bVal);
            Assert.Equal(new BoolObserved(true), (BoolObserved)true);

            var i = new IntObserved(77);
            int iVal = i;
            Assert.Equal(77, iVal);
            Assert.Equal(new IntObserved(77), (IntObserved)77);

            var f = new SingleObserved(2.5f);
            float fVal = f;
            Assert.Equal(2.5f, fVal);
            Assert.Equal(new SingleObserved(2.5f), (SingleObserved)2.5f);

            var s = new StringObserved("test");
            string sVal = s;
            Assert.Equal("test", sVal);
            Assert.Equal(new StringObserved("test"), (StringObserved)"test");

            var defaultStr = new StringObserved();
            Assert.Equal(string.Empty, defaultStr.Value);
        }

        [Fact]
        public void Clone_CopiesValueWithoutCopyingSubscribers()
        {
            var originalCalls = 0;
            var original = new IntObserved(15, _ => originalCalls++);

            var clone = original.Clone();
            Assert.Equal(15, clone.Value);
            Assert.Null(clone.OnChanged);

            clone.Value = 30;
            Assert.Equal(15, original.Value);
            Assert.Equal(0, originalCalls);
        }

        [Fact]
        public void EqualityAndComparison_CompareByValueOnly()
        {
            var a = new IntObserved(10, _ => { });
            var b = new IntObserved(10);
            var c = new IntObserved(20);

            Assert.Equal(a, b);
            Assert.True(a == b);
            Assert.Equal(a.GetHashCode(), b.GetHashCode());

            Assert.NotEqual(a, c);
            Assert.True(a != c);
            Assert.True(a < c);
            Assert.True(c > a);
            Assert.True(a <= b);
            Assert.True(a >= b);
        }
        #endregion

        #region System.Text.Json Serialization (ValueObservedJsonConverterFactory)
        private sealed class SettingsDto
        {
            public BoolObserved IsEnabled { get; set; } = new();
            public IntObserved MaxRetries { get; set; } = new();
            public SingleObserved Volume { get; set; } = new();
            public StringObserved UserName { get; set; } = new();
            public ValueObserved<DateTime> LastSync { get; set; } = new();
        }

        [Fact]
        public void JsonSerialization_SerializesAsFlatPrimitives()
        {
            Assert.Equal("true", JsonSerializer.Serialize(new BoolObserved(true)));
            Assert.Equal("42", JsonSerializer.Serialize(new IntObserved(42)));
            Assert.Equal("0.5", JsonSerializer.Serialize(new SingleObserved(0.5f)));
            Assert.Equal("\"admin\"", JsonSerializer.Serialize(new StringObserved("admin")));
            Assert.Equal("123", JsonSerializer.Serialize(new ValueObserved<int>(123)));
        }

        [Fact]
        public void JsonDeserialization_ReadsFlatPrimitivesAndLegacyObjectFormat()
        {
            // Чтение плоских примитивов
            var boolVal = JsonSerializer.Deserialize<BoolObserved>("true");
            var intVal = JsonSerializer.Deserialize<IntObserved>("99");
            var floatVal = JsonSerializer.Deserialize<SingleObserved>("1.25");
            var strVal = JsonSerializer.Deserialize<StringObserved>("\"player1\"");
            var genericVal = JsonSerializer.Deserialize<ValueObserved<long>>("1000000");

            Assert.NotNull(boolVal);
            Assert.True(boolVal.Value);

            Assert.NotNull(intVal);
            Assert.Equal(99, intVal.Value);

            Assert.NotNull(floatVal);
            Assert.Equal(1.25f, floatVal.Value);

            Assert.NotNull(strVal);
            Assert.Equal("player1", strVal.Value);

            Assert.NotNull(genericVal);
            Assert.Equal(1000000L, genericVal.Value);

            // Обратная совместимость: чтение старого формата { "value": ... }
            var legacyInt = JsonSerializer.Deserialize<IntObserved>("""{"value": 555}""");
            Assert.NotNull(legacyInt);
            Assert.Equal(555, legacyInt.Value);

            // Чтение null
            var nullObj = JsonSerializer.Deserialize<IntObserved>("null");
            Assert.Null(nullObj);
        }

        [Fact]
        public void JsonSerialization_InsideComplexDto_RoundTripsCleanly()
        {
            var syncDate = new DateTime(2026, 12, 27, 15, 0, 0, DateTimeKind.Utc);
            var dto = new SettingsDto
            {
                IsEnabled = new BoolObserved(true),
                MaxRetries = new IntObserved(3),
                Volume = new SingleObserved(0.75f),
                UserName = new StringObserved("Tester"),
                LastSync = new ValueObserved<DateTime>(syncDate)
            };

            var json = JsonSerializer.Serialize(dto);

            // Проверяем, что в JSON записаны плоские значения, а не вложенные объекты
            using var doc = JsonDocument.Parse(json);
            Assert.Equal(JsonValueKind.True, doc.RootElement.GetProperty(nameof(SettingsDto.IsEnabled)).ValueKind);
            Assert.Equal(3, doc.RootElement.GetProperty(nameof(SettingsDto.MaxRetries)).GetInt32());
            Assert.Equal(0.75f, doc.RootElement.GetProperty(nameof(SettingsDto.Volume)).GetSingle());
            Assert.Equal("Tester", doc.RootElement.GetProperty(nameof(SettingsDto.UserName)).GetString());

            var restored = JsonSerializer.Deserialize<SettingsDto>(json);
            Assert.NotNull(restored);
            Assert.True(restored.IsEnabled.Value);
            Assert.Equal(3, restored.MaxRetries.Value);
            Assert.Equal(0.75f, restored.Volume.Value);
            Assert.Equal("Tester", restored.UserName.Value);
            Assert.Equal(syncDate, restored.LastSync.Value);
        }
        #endregion
    }
}
