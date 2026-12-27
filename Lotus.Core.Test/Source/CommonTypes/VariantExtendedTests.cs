using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text.Json;

namespace Lotus.Core.CommonTypes
{
    public class VariantExtendedTests
    {
        private enum SampleEnum
        {
            None = 0,
            First = 1,
            Second = 2
        }

        private sealed class DummyOwner : ILotusOwnerObject
        {
            public string? LastPropertyName { get; private set; }
            public object? LastValue { get; private set; }
            public int NotifyCount { get; private set; }

            public void AttachOwnedObject(ILotusOwnedObject ownedObject, bool add)
            {
                throw new NotImplementedException();
            }

            public void DetachOwnedObject(ILotusOwnedObject ownedObject, bool remove)
            {
                throw new NotImplementedException();
            }

            public void OnNotifyUpdated(ILotusOwnedObject source, object? value, string memberName)
            {
                NotifyCount++;
                LastValue = value;
                LastPropertyName = memberName;
            }

            public bool OnNotifyUpdating(ILotusOwnedObject ownedObject, object data, string dataName)
            {
                throw new NotImplementedException();
            }

            public void UpdateOwnedObjects()
            {
                throw new NotImplementedException();
            }
        }

        [Fact]
        public void DefaultConstructor_InitializesVoid()
        {
            var variant = new CVariant();

            Assert.Equal(TValueType.Void, variant.ValueType);
            Assert.Null(variant.Get());
            Assert.Equal("Void", variant.ToString());
            Assert.Equal("Void", variant.GetAsString());
        }

        [Fact]
        public void PrimitiveValues_SetAndGet_WorkCorrectly()
        {
            var variant = new CVariant();

            variant.BooleanValue = true;
            Assert.Equal(TValueType.Boolean, variant.ValueType);
            Assert.True(variant.BooleanValue);
            Assert.Equal(true, variant.Get());

            variant.IntegerValue = -42;
            Assert.Equal(TValueType.Integer, variant.ValueType);
            Assert.Equal(-42, variant.IntegerValue);
            Assert.Equal(-42, variant.Get());

            variant.FloatValue = 3.5f;
            Assert.Equal(TValueType.Float, variant.ValueType);
            Assert.Equal(3.5f, variant.FloatValue, 5);

            variant.StringValue = "Hello Lotus";
            Assert.Equal(TValueType.String, variant.ValueType);
            Assert.Equal("Hello Lotus", variant.StringValue);
            Assert.Equal("Hello Lotus", variant.ToString());

            var dt = new DateTime(2026, 12, 27, 16, 25, 0, DateTimeKind.Utc);
            variant.DateTimeValue = dt;
            Assert.Equal(TValueType.DateTime, variant.ValueType);
            Assert.Equal(dt, variant.DateTimeValue);
        }

        [Fact]
        public void EnumValue_ViaConstructorAndProperty_SetsCorrectValueType()
        {
            var fromCtor = new CVariant(SampleEnum.Second);
            Assert.Equal(TValueType.Enum, fromCtor.ValueType);
            Assert.Equal(SampleEnum.Second, fromCtor.EnumValue);
            Assert.Equal("Second", fromCtor.ToString());

            var viaProp = new CVariant { EnumValue = SampleEnum.First };
            Assert.Equal(TValueType.Enum, viaProp.ValueType);
            Assert.Equal(SampleEnum.First, viaProp.EnumValue);
        }

        [Fact]
        public void VectorsAndColor_WorkCorrectly()
        {
            var variant = new CVariant();

            var v2 = new Vector2(1.5f, -2.5f);
            variant.Vector2DValue = v2;
            Assert.Equal(TValueType.Vector2D, variant.ValueType);
            Assert.Equal(v2, variant.Vector2DValue);

            var v3 = new Vector3(1f, 2f, 3f);
            variant.Vector3DValue = v3;
            Assert.Equal(TValueType.Vector3D, variant.ValueType);
            Assert.Equal(v3, variant.Vector3DValue);

            var v4 = new Vector4(4f, 5f, 6f, 7f);
            variant.Vector4DValue = v4;
            Assert.Equal(TValueType.Vector4D, variant.ValueType);
            Assert.Equal(v4, variant.Vector4DValue);

            var color = new TColor(100, 150, 200, 255);
            variant.ColorValue = color;
            Assert.Equal(TValueType.Color, variant.ValueType);
            Assert.Equal(color, variant.ColorValue);
        }

        [Fact]
        public void Clear_And_TypeSwitch_ResetOldStorage()
        {
            var variant = new CVariant();
            variant.StringValue = "SensitiveData";
            variant.SysObject = new object();

            variant.IntegerValue = 10;
            Assert.Equal(TValueType.Integer, variant.ValueType);
            Assert.Equal(string.Empty, variant.StringValue);
            Assert.Null(variant.SysObject);
            Assert.Equal(TValueType.SysObject, variant.ValueType);

            variant.Clear();
            Assert.Equal(TValueType.Void, variant.ValueType);
            Assert.Null(variant.Get());
            Assert.Equal(string.Empty, variant.StringValue);
        }

        [Fact]
        public void OwnerNotifications_And_Clone_WorkProperly()
        {
            var owner = new DummyOwner();
            var variant = new CVariant { IOwner = owner };

            variant.IntegerValue = 77;
            Assert.Equal(1, owner.NotifyCount);
            Assert.Equal(nameof(CVariant.IntegerValue), owner.LastPropertyName);
            Assert.Equal(77, owner.LastValue);

            var clone = (CVariant)variant.Clone();
            Assert.Equal(variant, clone);
            Assert.Null(clone.IOwner);

            clone.IntegerValue = 88;
            Assert.Equal(1, owner.NotifyCount);
        }

        [Fact]
        public void Equality_And_CompareTo_FollowContract()
        {
            var a = new CVariant(10);
            var b = new CVariant(10);
            var c = new CVariant(25);
            var str = new CVariant("abc");

            Assert.True(a == b);
            Assert.False(a != b);
            Assert.Equal(a.GetHashCode(), b.GetHashCode());
            Assert.True(a != c);
            Assert.True(a != str);

            Assert.Equal(0, a.CompareTo(b));
            Assert.True(a.CompareTo(c) < 0);
            Assert.True(c.CompareTo(a) > 0);

            var list = new List<CVariant> { new CVariant(30), new CVariant(10), new CVariant(20) };
            list.Sort();
            Assert.Equal(10, list[0].IntegerValue);
            Assert.Equal(20, list[1].IntegerValue);
            Assert.Equal(30, list[2].IntegerValue);
        }

        [Fact]
        public void SetByType_InitializesTypeWithoutValue()
        {
            var variant = new CVariant();

            variant.Set(typeof(float));
            Assert.Equal(TValueType.Float, variant.ValueType);
            Assert.Equal(0f, variant.FloatValue);

            variant.Set(typeof(SampleEnum));
            Assert.Equal(TValueType.Enum, variant.ValueType);
            Assert.Null(variant.EnumValue);
        }

        [Fact]
        public void JsonSerialization_RoundTrip_AllSupportedTypes()
        {
            // Void
            var voidVar = new CVariant();
            var voidRestored = JsonSerializer.Deserialize<CVariant>(JsonSerializer.Serialize(voidVar));
            Assert.NotNull(voidRestored);
            Assert.Equal(TValueType.Void, voidRestored!.ValueType);

            // Boolean
            var boolVar = new CVariant(true);
            var boolRestored = JsonSerializer.Deserialize<CVariant>(JsonSerializer.Serialize(boolVar));
            Assert.Equal(boolVar, boolRestored);

            // Integer
            var intVar = new CVariant(12345);
            var intRestored = JsonSerializer.Deserialize<CVariant>(JsonSerializer.Serialize(intVar));
            Assert.Equal(intVar, intRestored);

            // Float
            var floatVar = new CVariant(12.75f);
            var floatRestored = JsonSerializer.Deserialize<CVariant>(JsonSerializer.Serialize(floatVar));
            Assert.Equal(floatVar, floatRestored);

            // DateTime
            var dtVar = new CVariant(new DateTime(2026, 5, 1, 10, 30, 0, DateTimeKind.Utc));
            var dtRestored = JsonSerializer.Deserialize<CVariant>(JsonSerializer.Serialize(dtVar));
            Assert.Equal(dtVar, dtRestored);

            // String
            var strVar = new CVariant("Test JSON");
            var strRestored = JsonSerializer.Deserialize<CVariant>(JsonSerializer.Serialize(strVar));
            Assert.Equal(strVar, strRestored);

            // Enum
            var enumVar = new CVariant(SampleEnum.Second);
            var enumRestored = JsonSerializer.Deserialize<CVariant>(JsonSerializer.Serialize(enumVar));
            Assert.Equal(enumVar, enumRestored);

            // Color
            var colorVar = new CVariant(new TColor(10, 20, 30, 40));
            var colorRestored = JsonSerializer.Deserialize<CVariant>(JsonSerializer.Serialize(colorVar));
            Assert.Equal(colorVar, colorRestored);

            // Vector3D
            var vec3Var = new CVariant(new Vector3(1f, 2f, 3f));
            var vec3Restored = JsonSerializer.Deserialize<CVariant>(JsonSerializer.Serialize(vec3Var));
            Assert.Equal(vec3Var, vec3Restored);
        }
    }
}
