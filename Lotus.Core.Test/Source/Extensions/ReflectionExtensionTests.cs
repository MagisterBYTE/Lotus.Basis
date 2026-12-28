using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reflection;
using Lotus.Core;
using Xunit;

namespace Lotus.Core.Extensions
{
    public class ReflectionExtensionTests
    {
        [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
        private sealed class SampleTagAttribute(string tag) : Attribute
        {
            public string Tag { get; } = tag;
        }

        private static class StaticSample
        {
            public static int Counter = 10;
            public static string Title => "LotusCore";
        }

        private struct SampleStruct
        {
            public int Value;
            public void Increment() => Value++;
            public int Add(int delta) => Value += delta;
        }

        [SampleTag("Base")]
        private class SampleModel
        {
            private readonly List<string> _items = ["zero", "one", "two"];

            public int Id { get; set; }
            public string ReadOnlyProp => "Fixed";
            public static string StaticReadOnlyProp => "StaticFixed";
            private static int PrivateStaticProp { get; set; } = 77;

            [Obsolete("Deprecated")]
            public Action? OnAction;

            public event EventHandler? Changed;

            public string this[int index]
            {
                get => _items[index];
                set => _items[index] = value;
            }

            public void SetId(int id) => Id = id;
            public int GetDoubleId() => Id * 2;
            public static int Multiply(int a, int b) => a * b;

            public sealed class NestedChild
            {
                public int LeafField;
            }
        }

        private sealed class CustomList : List<int> { }
        private class Level2List : List<int> { }
        private sealed class Level3List : Level2List { }

        #region Type Characteristics Tests
        [Fact]
        public void IsPrimitiveType_And_IsPrimitiveOrNullableType_CheckAccurately()
        {
            Assert.True(typeof(int).IsPrimitiveType());
            Assert.True(typeof(string).IsPrimitiveType());
            Assert.True(typeof(Guid).IsPrimitiveType());
            Assert.True(typeof(DateTime).IsPrimitiveType());
            Assert.True(typeof(DayOfWeek).IsPrimitiveType());
            Assert.False(typeof(SampleModel).IsPrimitiveType());

            Assert.True(typeof(int?).IsPrimitiveOrNullableType());
            Assert.True(typeof(Guid?).IsPrimitiveOrNullableType());
            Assert.False(typeof(SampleModel).IsPrimitiveOrNullableType());
        }

        [Fact]
        public void IsNumericType_ExcludesBooleanAndChar_AndSupportsNullable()
        {
            Assert.True(typeof(int).IsNumericType());
            Assert.True(typeof(double).IsNumericType());
            Assert.True(typeof(decimal).IsNumericType());
            Assert.True(typeof(byte).IsNumericType());

            // Баг в оригинале: bool считался числовым типом
            Assert.False(typeof(bool).IsNumericType());
            Assert.False(typeof(char).IsNumericType());
            Assert.False(typeof(DayOfWeek).IsNumericType());

            Assert.False(typeof(int?).IsNumericType(includeNullable: false));
            Assert.True(typeof(int?).IsNumericType(includeNullable: true));
        }

        [Fact]
        public void IsStructType_IsStaticType_IsClassType_IsLotusPlatformType_WorkCorrectly()
        {
            Assert.True(typeof(SampleStruct).IsStructType());
            Assert.False(typeof(int).IsStructType());
            Assert.False(typeof(int?).IsStructType());

            Assert.True(typeof(StaticSample).IsStaticType());
            Assert.False(typeof(SampleModel).IsStaticType());

            Assert.True(typeof(SampleModel).IsClassType());
            Assert.False(typeof(object).IsClassType());
            Assert.False(typeof(int[]).IsClassType());
            Assert.False(typeof(List<int>).IsClassType());

            Assert.True(typeof(XReflectionTypeExtension).IsLotusPlatformType());
            // Открытый generic-параметр имеет FullName == null (не должно быть NullReferenceException)
            var genericParam = typeof(List<>).GetGenericArguments()[0];
            Assert.False(genericParam.IsLotusPlatformType());
        }
        #endregion

        #region Collections & Dictionaries Tests
        [Fact]
        public void CollectionTypeChecks_DetectListsCollectionsAndHierarchy()
        {
            // Исправленная константа ILIST1 = "IList`1"
            Assert.True(typeof(IList<int>).IsListType());
            Assert.True(typeof(List<int>).IsListType());
            Assert.True(typeof(CustomList).IsListType());
            Assert.True(typeof(Level3List).IsListType());

            Assert.True(typeof(ICollection<string>).IsCollectionType());
            Assert.True(typeof(Collection<string>).IsCollectionType());
            Assert.True(typeof(ObservableCollection<int>).IsObservableCollectionType());

            Assert.True(typeof(int[]).IsClassicCollectionType());
            Assert.True(typeof(IList<int>).IsClassicCollectionType());
            Assert.True(typeof(Level3List).IsClassicCollectionType());

            Assert.Equal(typeof(int), typeof(int[]).GetClassicCollectionItemType());
            Assert.Equal(typeof(int), typeof(Level3List).GetClassicCollectionItemType());
            Assert.Equal(typeof(string), typeof(string).GetClassicCollectionItemTypeOrThisType());
        }

        [Fact]
        public void IsDictionaryType_And_GetDictionaryTypes_IdentifyAllDictionaryVariants()
        {
            Assert.True(typeof(Dictionary<string, int>).IsDictionaryType());
            Assert.True(typeof(IDictionary<string, int>).IsDictionaryType());
            Assert.True(typeof(IReadOnlyDictionary<Guid, SampleModel>).IsDictionaryType());
            Assert.True(typeof(System.Collections.Hashtable).IsDictionaryType());
            Assert.False(typeof(List<int>).IsDictionaryType());

            var types = typeof(Dictionary<string, int>).GetDictionaryTypes();
            Assert.NotNull(types);
            Assert.Equal(typeof(string), types.Value.KeyType);
            Assert.Equal(typeof(int), types.Value.ValueType);
        }
        #endregion

        #region Static & Attributes Tests
        [Fact]
        public void StaticFieldAndPropertyHelpers_RetrieveValues()
        {
            Assert.Equal(10, typeof(StaticSample).GetStaticFieldValue<int>(nameof(StaticSample.Counter)));
            Assert.Equal("LotusCore", typeof(StaticSample).GetStaticPropertyValue<string>(nameof(StaticSample.Title)));
            Assert.Null(typeof(StaticSample).GetStaticField("MissingField"));
        }

        [Fact]
        public void AttributeHelpers_RetrieveSingleAndMultipleAttributes()
        {
            Assert.True(typeof(SampleModel).HasAttribute<SampleTagAttribute>());
            var attr = typeof(SampleModel).GetAttribute<SampleTagAttribute>();
            Assert.NotNull(attr);
            Assert.Equal("Base", attr.Tag);

            var allAttrs = typeof(SampleModel).GetAttributes<SampleTagAttribute>();
            Assert.Single(allAttrs);
        }
        #endregion

        #region MemberInfo & PropertyInfo Tests
        [Fact]
        public void PropertyInfo_IsStatic_HandlesReadOnlyAndPrivatePropertiesWithoutThrowing()
        {
            var readOnlyProp = typeof(SampleModel).GetProperty(nameof(SampleModel.ReadOnlyProp))!;
            Assert.False(readOnlyProp.IsStatic());

            var staticReadOnlyProp = typeof(SampleModel).GetProperty(nameof(SampleModel.StaticReadOnlyProp))!;
            Assert.True(staticReadOnlyProp.IsStatic());

            var privateStaticProp = typeof(SampleModel).GetProperty("PrivateStaticProp", BindingFlags.NonPublic | BindingFlags.Static)!;
            Assert.True(privateStaticProp.IsStatic());
        }

        [Fact]
        public void MemberInfo_GetAndSetMemberValue_SupportsFieldsPropertiesMethodsAndIndexers()
        {
            var model = new SampleModel();

            var idProp = typeof(SampleModel).GetProperty(nameof(SampleModel.Id))!;
            idProp.SetMemberValue(model, 21);
            Assert.Equal(21, idProp.GetMemberValue<int>(model));

            var getDoubleMethod = typeof(SampleModel).GetMethod(nameof(SampleModel.GetDoubleId))!;
            Assert.Equal(42, getDoubleMethod.GetMemberValue<int>(model));

            var setIdMethod = typeof(SampleModel).GetMethod(nameof(SampleModel.SetId))!;
            setIdMethod.SetMemberValue(model, 55);
            Assert.Equal(55, model.Id);

            // Проверка индексированного свойства (в оригинале туда записывался value вместо index)
            var indexerProp = typeof(SampleModel).GetProperty("Item")!;
            Assert.True(indexerProp.IsIndexer());
            indexerProp.SetMemberValue(model, "UPDATED", index: 1);
            Assert.Equal("UPDATED", model[1]);
        }

        [Fact]
        public void MemberInfo_InspectionMethods_ReturnExpectedMetadata()
        {
            var field = typeof(SampleModel).GetField(nameof(SampleModel.OnAction))!;
            Assert.True(field.IsObsolete());
            Assert.True(field.IsDelegateType());

            var evt = typeof(SampleModel).GetEvent(nameof(SampleModel.Changed))!;
            Assert.True(evt.IsDelegateType());

            var leaf = typeof(SampleModel.NestedChild).GetField(nameof(SampleModel.NestedChild.LeafField))!;
            Assert.Equal("ReflectionExtensionTests.SampleModel.NestedChild.LeafField", leaf.GetMemberPath());
        }
        #endregion

        #region MethodInfo Delegate Compilation Tests
        [Fact]
        public void MakeFunction_And_ExpressionCompilers_WorkForClassesAndStructs()
        {
            var multiplyMethod = typeof(SampleModel).GetMethod(nameof(SampleModel.Multiply))!;
            var multiplyFunc = multiplyMethod.MakeStaticFunction<Func<int, int, int>>();
            Assert.NotNull(multiplyFunc);
            Assert.Equal(12, multiplyFunc(3, 4));

            // Проверка Expression.Unbox для структур (мутация должна менять boxed-экземпляр)
            object boxedStruct = new SampleStruct { Value = 5 };
            var incMethod = typeof(SampleStruct).GetMethod(nameof(SampleStruct.Increment))!;
            var incDelegate = incMethod.MakeFunctionGenericThis<Action<object>>();
            incDelegate(boxedStruct);
            Assert.Equal(6, ((SampleStruct)boxedStruct).Value);

            var addMethod = typeof(SampleStruct).GetMethod(nameof(SampleStruct.Add))!;
            var addDelegate = addMethod.MakeFunctionGenericInput<Func<object, object, int>>();
            var result = addDelegate(boxedStruct, 10);
            Assert.Equal(16, result);
            Assert.Equal(16, ((SampleStruct)boxedStruct).Value);
        }
        #endregion
    }
}
