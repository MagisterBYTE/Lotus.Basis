using System;
using System.ComponentModel;
using Lotus.Core;
using Xunit;

namespace Lotus.Core.Extensions
{
    public class EnumExtensionTests
    {
        [Flags]
        private enum TestPermissions
        {
            None = 0,
            Read = 1 << 0,
            Write = 1 << 1,
            Execute = 1 << 2,
            Delete = 1 << 3,
            ReadWrite = Read | Write,
            All = Read | Write | Execute | Delete
        }

        [Flags]
        private enum BigFlags : ulong
        {
            None = 0,
            LowBit = 1UL << 0,
            HighBit = 1UL << 63
        }

        private enum ByteEnum : byte
        {
            Zero = 0,
            One = 1,
            Max = 255
        }

        private enum SourceStatus
        {
            Idle = 1,
            Running = 2,
            OnlyInSource = 3
        }

        private enum TargetStatus
        {
            Idle = 100,
            running = 200
        }

        private enum AttributedEnum
        {
            [Description("Первый элемент")]
            First = 1,

            Second = 2
        }

        #region Flags Tests
        [Fact]
        public void IsFlagSet_ChecksAllBitsInCompositeFlags()
        {
            var perms = TestPermissions.Read | TestPermissions.Execute;

            Assert.True(perms.IsFlagSet(TestPermissions.Read));
            Assert.True(perms.IsFlagSet(TestPermissions.Execute));
            Assert.True(perms.IsFlagSet(TestPermissions.Read | TestPermissions.Execute));

            // Составной флаг ReadWrite требует ОБА бита (Read и Write)
            Assert.False(perms.IsFlagSet(TestPermissions.ReadWrite));
            Assert.False(perms.IsFlagSet(TestPermissions.Write));
        }

        [Fact]
        public void HasAnyFlag_ChecksIntersectionOfFlags()
        {
            var perms = TestPermissions.Read;

            Assert.True(perms.HasAnyFlag(TestPermissions.ReadWrite));
            Assert.True(perms.HasAnyFlag(TestPermissions.Read | TestPermissions.Delete));
            Assert.False(perms.HasAnyFlag(TestPermissions.Write | TestPermissions.Delete));
        }

        [Fact]
        public void SetFlags_ClearFlags_ToggleFlags_ModifyMaskWithoutBoxing()
        {
            var perms = TestPermissions.None;

            perms = perms.SetFlags(TestPermissions.Read);
            Assert.Equal(TestPermissions.Read, perms);

            perms = perms.SetFlags(TestPermissions.Write | TestPermissions.Execute, true);
            Assert.Equal(TestPermissions.Read | TestPermissions.Write | TestPermissions.Execute, perms);

            perms = perms.ClearFlags(TestPermissions.Write);
            Assert.Equal(TestPermissions.Read | TestPermissions.Execute, perms);

            perms = perms.SetFlags(TestPermissions.Read, false);
            Assert.Equal(TestPermissions.Execute, perms);

            // Toggle
            perms = perms.ToggleFlags(TestPermissions.Execute | TestPermissions.Delete);
            Assert.Equal(TestPermissions.Delete, perms);
        }

        [Fact]
        public void BigFlagsUlong_HandlesHighestBitWithoutOverflowException()
        {
            var flags = BigFlags.None;
            flags = flags.SetFlags(BigFlags.HighBit);

            Assert.True(flags.IsFlagSet(BigFlags.HighBit));
            Assert.False(flags.IsFlagSet(BigFlags.LowBit));

            flags = flags.ClearFlags(BigFlags.HighBit);
            Assert.Equal(BigFlags.None, flags);
        }

        [Fact]
        public void ByteEnum_ZeroAllocationBitOpsWorkFor1ByteEnums()
        {
            var val = ByteEnum.One;
            Assert.True(val.IsFlagSet(ByteEnum.One));
            Assert.Equal(ByteEnum.Max, val.SetFlags(ByteEnum.Max));
        }
        #endregion

        #region Attributes & Metadata Tests
        [Fact]
        public void GetAttributeOfType_ReturnsAttributeAndCachesResult()
        {
            var attr1 = AttributedEnum.First.GetAttributeOfType<DescriptionAttribute>();
            var attr2 = AttributedEnum.First.GetAttributeOfType<DescriptionAttribute>();

            Assert.NotNull(attr1);
            Assert.Equal("Первый элемент", attr1.Description);
            Assert.Same(attr1, attr2); // Проверка кэширования

            Assert.Null(AttributedEnum.Second.GetAttributeOfType<DescriptionAttribute>());
        }

        [Fact]
        public void GetAttributeOfType_UndefinedOrCompositeValue_ReturnsNullInsteadOfThrowing()
        {
            var undefined = (AttributedEnum)999;
            Assert.Null(undefined.GetAttributeOfType<DescriptionAttribute>());

            var composite = TestPermissions.Read | TestPermissions.Write;
            Assert.Null(composite.GetAttributeOfType<DescriptionAttribute>());
        }
        #endregion

        #region Conversion & Validation Tests
        [Fact]
        public void Cast_And_TryCast_ConvertByNameAccurately()
        {
            Assert.Equal(TargetStatus.Idle, SourceStatus.Idle.Cast<SourceStatus, TargetStatus>());

            // Проверка ignoreCase
            Assert.Throws<InvalidOperationException>(() => SourceStatus.Running.Cast<SourceStatus, TargetStatus>(ignoreCase: false));
            Assert.Equal(TargetStatus.running, SourceStatus.Running.Cast<SourceStatus, TargetStatus>(ignoreCase: true));

            // Отсутствующий член в целевом Enum
            Assert.False(SourceStatus.OnlyInSource.TryCast<SourceStatus, TargetStatus>(out var missing));
            Assert.Equal(default, missing);
            Assert.Throws<InvalidOperationException>(() => SourceStatus.OnlyInSource.Cast<SourceStatus, TargetStatus>());
        }

        [Fact]
        public void ToInt_ToLong_IsDefined_ReturnExpectedValues()
        {
            Assert.Equal(100, TargetStatus.Idle.ToInt());
            Assert.Equal(255, ByteEnum.Max.ToInt());
            Assert.Equal(255L, ByteEnum.Max.ToLong());

            Assert.True(SourceStatus.Idle.IsDefined());
            Assert.False(((SourceStatus)777).IsDefined());
        }

        [Fact]
        public void GetDescriptionOrName_ReturnsDescriptionNameOrFlagsText()
        {
            Assert.Equal("Первый элемент", AttributedEnum.First.GetDescriptionOrName());
            Assert.Equal(nameof(AttributedEnum.Second), AttributedEnum.Second.GetDescriptionOrName());
            Assert.Equal((TestPermissions.Read | TestPermissions.Write).ToString(),
                (TestPermissions.Read | TestPermissions.Write).GetDescriptionOrName());
        }

        [Fact]
        public void GetDescriptions_ReturnsDescriptionsInEnumOrder()
        {
            var descriptions = XEnumExtension.GetDescriptions<AttributedEnum>();

            Assert.Equal(2, descriptions.Count);
            Assert.Equal("Первый элемент", descriptions[0]);
            Assert.Equal(nameof(AttributedEnum.Second), descriptions[1]);
            Assert.Equal(descriptions, XEnumExtension.GetDescriptions(typeof(AttributedEnum)));
        }

        [Fact]
        public void TryParseDescriptionOrName_MatchesDescriptionNameAndIgnoreCase()
        {
            Assert.True(XEnumExtension.TryParseDescriptionOrName<AttributedEnum>("Первый элемент", out var byDescription));
            Assert.Equal(AttributedEnum.First, byDescription);

            Assert.True(XEnumExtension.TryParseDescriptionOrName<AttributedEnum>("second", out var byName));
            Assert.Equal(AttributedEnum.Second, byName);

            Assert.True(XEnumExtension.TryParseDescriptionOrName(typeof(AttributedEnum), "  Первый элемент  ", out var byType));
            Assert.Equal(AttributedEnum.First, byType);

            Assert.False(XEnumExtension.TryParseDescriptionOrName<AttributedEnum>("missing", out _));
            Assert.False(XEnumExtension.TryParseDescriptionOrName(typeof(AttributedEnum), " ", out _));
        }
        #endregion
    }
}
