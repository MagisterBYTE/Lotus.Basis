using System;
using System.Collections.Generic;

namespace Lotus.Core.Typedef
{
    /// <summary>
    /// Тесты API Typedef: константный объект, локализуемое имя, реестр и локализатор.
    /// </summary>
    [Collection("Typedef")]
    public class TypedefTests : IDisposable
    {
        private readonly Func<string, string?>? _previousLocalizer;

        public TypedefTests()
        {
            _previousLocalizer = XTypedefLocalizer.Localizer;
            XTypedefLocalizer.Localizer = null;
        }

        public void Dispose()
        {
            XTypedefLocalizer.Localizer = _previousLocalizer;
        }

        private enum TTestValue
        {
            None,
            First,
            Second
        }

        private enum TRegistryValue
        {
            Alpha,
            Beta,
            Missing
        }

        private enum TDuplicateValue
        {
            Same
        }

        private sealed class SampleObject : TypedefObject<TTestValue>
        {
            public SampleObject()
            {
            }

            public SampleObject(TTestValue type)
                : base(type)
            {
            }
        }

        private sealed class SampleName : TypedefObjectName<TTestValue>
        {
            public SampleName()
            {
            }

            public SampleName(TTestValue type)
                : base(type)
            {
            }

            public SampleName(TTestValue type, string defaultName)
                : base(type, defaultName)
            {
            }

            public SampleName(TTestValue type, string defaultName, string nameKey)
                : base(type, defaultName, nameKey)
            {
            }
        }

        private sealed class SampleRegistry : TypedefRegistry<SampleRegistry, TRegistryValue>
        {
            public static readonly SampleRegistry Alpha = new SampleRegistry(TRegistryValue.Alpha, "Alpha default", "Sample.Alpha");
            public static readonly SampleRegistry Beta = new SampleRegistry(TRegistryValue.Beta);

            public SampleRegistry(TRegistryValue type)
                : base(type)
            {
            }

            public SampleRegistry(TRegistryValue type, string defaultName, string nameKey)
                : base(type, defaultName, nameKey)
            {
            }
        }

        private sealed class NamedRegistry : TypedefRegistry<NamedRegistry, TRegistryValue>
        {
            public static readonly NamedRegistry Alpha = new NamedRegistry(TRegistryValue.Alpha, "Named alpha");

            public NamedRegistry(TRegistryValue type, string defaultName)
                : base(type, defaultName)
            {
            }
        }

        private sealed class DuplicateRegistry : TypedefRegistry<DuplicateRegistry, TDuplicateValue>
        {
            public static readonly DuplicateRegistry First = new DuplicateRegistry(TDuplicateValue.Same, "First");
            public static readonly DuplicateRegistry Second = new DuplicateRegistry(TDuplicateValue.Same, "Second");

            public DuplicateRegistry(TDuplicateValue type, string defaultName)
                : base(type, defaultName)
            {
            }
        }

        /// <summary>
        /// Тест TypedefObject - конструкторы и init свойства Type.
        /// </summary>
        [Fact]
        public void TypedefObject_Constructors_SetType()
        {
            var empty = new SampleObject();
            Assert.Equal(TTestValue.None, empty.Type);
            Assert.Equal("Type: None", empty.ToString());

            var initialized = new SampleObject { Type = TTestValue.Second };
            Assert.Equal(TTestValue.Second, initialized.Type);

            var typed = new SampleObject(TTestValue.First);
            Assert.Equal(TTestValue.First, typed.Type);
            Assert.Equal(typed.GetHashCode(), new SampleObject(TTestValue.First).GetHashCode());
        }

        /// <summary>
        /// Тест TypedefObject - неявное преобразование в перечисление, null дает default.
        /// </summary>
        [Fact]
        public void TypedefObject_ImplicitConversion_ReturnsEnumOrDefault()
        {
            var obj = new SampleObject(TTestValue.First);
            TTestValue value = obj;
            Assert.Equal(TTestValue.First, value);

            TTestValue fromNull = (SampleObject?)null;
            Assert.Equal(TTestValue.None, fromNull);
        }

        /// <summary>
        /// Тест XTypedefLocalizer.Resolve - без локализатора, с переводом и с пустым переводом.
        /// </summary>
        [Fact]
        public void TypedefLocalizer_Resolve_UsesLocalizerOrDefault()
        {
            Assert.Equal("fallback", XTypedefLocalizer.Resolve("Key", "fallback"));

            XTypedefLocalizer.Localizer = key => key == "Key" ? "Localized" : null;
            Assert.Equal("Localized", XTypedefLocalizer.Resolve("Key", "fallback"));
            Assert.Equal("fallback", XTypedefLocalizer.Resolve("Other", "fallback"));

            XTypedefLocalizer.Localizer = _ => string.Empty;
            Assert.Equal("fallback", XTypedefLocalizer.Resolve("Key", "fallback"));

            XTypedefLocalizer.Localizer = _ => "Ignored";
            Assert.Equal("fallback", XTypedefLocalizer.Resolve(string.Empty, "fallback"));
        }

        /// <summary>
        /// Тест XTypedefLocalizer.NotifyLanguageChanged - событие получают подписчики.
        /// </summary>
        [Fact]
        public void TypedefLocalizer_NotifyLanguageChanged_RaisesEvent()
        {
            var calls = 0;
            Action handler = () => calls++;
            XTypedefLocalizer.LanguageChanged += handler;

            try
            {
                XTypedefLocalizer.NotifyLanguageChanged();
                Assert.Equal(1, calls);
            }
            finally
            {
                XTypedefLocalizer.LanguageChanged -= handler;
            }
        }

        /// <summary>
        /// Тест TypedefObjectName - автоматический ключ, имя по умолчанию и ToString.
        /// </summary>
        [Fact]
        public void TypedefObjectName_DefaultConstruction_BuildsNameKeyAndName()
        {
            var unnamed = new SampleName(TTestValue.First);
            Assert.Equal("TTestValue.First", unnamed.NameKey);
            Assert.Equal(string.Empty, unnamed.DefaultName);
            Assert.Equal("TTestValue.First", unnamed.Name);
            Assert.Equal("TTestValue.First (First)", unnamed.ToString());

            var named = new SampleName(TTestValue.Second, "Second name");
            Assert.Equal("TTestValue.Second", named.NameKey);
            Assert.Equal("Second name", named.DefaultName);
            Assert.Equal("Second name", named.Name);
            Assert.Equal("Second name (Second)", named.ToString());
        }

        /// <summary>
        /// Тест TypedefObjectName - явный ключ локализации и перевод через Localizer.
        /// </summary>
        [Fact]
        public void TypedefObjectName_Name_UsesLocalizerWhenAvailable()
        {
            var named = new SampleName(TTestValue.First, "Default", "Custom.Key");
            Assert.Equal("Custom.Key", named.NameKey);
            Assert.Equal("Default", named.Name);

            XTypedefLocalizer.Localizer = key => key == "Custom.Key" ? "Перевод" : null;
            Assert.Equal("Перевод", named.Name);
            Assert.Equal("Перевод (First)", named.ToString());

            XTypedefLocalizer.Localizer = _ => null;
            Assert.Equal("Default", named.Name);
        }

        /// <summary>
        /// Тест TypedefObjectName - setter Name обновляет DefaultName и уведомляет об изменении.
        /// </summary>
        [Fact]
        public void TypedefObjectName_NameSetter_UpdatesDefaultNameAndRaisesPropertyChanged()
        {
            var named = new SampleName(TTestValue.First, "Old");
            var changed = new List<string>();
            named.PropertyChanged += (_, e) => changed.Add(e.PropertyName!);

            named.Name = "New";
            Assert.Equal("New", named.Name);
            Assert.Equal("New", named.DefaultName);
            Assert.Contains(nameof(SampleName.Name), changed);
            Assert.Contains(nameof(SampleName.DefaultName), changed);

            changed.Clear();
            named.Name = "New";
            Assert.Empty(changed);

            named.Name = null!;
            Assert.Equal(string.Empty, named.DefaultName);
            Assert.Equal("TTestValue.First", named.Name);
        }

        /// <summary>
        /// Тест TypedefObjectName - смена языка поднимает PropertyChanged для Name.
        /// </summary>
        [Fact]
        public void TypedefObjectName_LanguageChanged_RaisesNamePropertyChanged()
        {
            var named = new SampleName(TTestValue.First, "Default");
            var changed = new List<string>();
            named.PropertyChanged += (_, e) => changed.Add(e.PropertyName!);

            XTypedefLocalizer.NotifyLanguageChanged();

            Assert.Contains(nameof(SampleName.Name), changed);
        }

        /// <summary>
        /// Тест TypedefObjectName - null в конструкторе имени нормализуется в пустую строку.
        /// </summary>
        [Fact]
        public void TypedefObjectName_NullDefaultName_IsNormalized()
        {
            var named = new SampleName(TTestValue.First, null!);
            Assert.Equal(string.Empty, named.DefaultName);
            Assert.Equal("TTestValue.First", named.Name);

            var initialized = new SampleName
            {
                DefaultName = null!,
                NameKey = "Manual.Key"
            };
            Assert.Equal(string.Empty, initialized.DefaultName);
            Assert.Equal("Manual.Key", initialized.NameKey);
        }

        /// <summary>
        /// Тест TypedefRegistry - регистрация статических экземпляров и поиск по перечислению.
        /// </summary>
        [Fact]
        public void TypedefRegistry_Lookup_ReturnsRegisteredInstances()
        {
            Assert.Equal(2, SampleRegistry.All.Count);
            Assert.Same(SampleRegistry.Alpha, SampleRegistry.All[0]);
            Assert.Same(SampleRegistry.Beta, SampleRegistry.All[1]);

            Assert.Same(SampleRegistry.Alpha, SampleRegistry.FromEnum(TRegistryValue.Alpha));
            Assert.True(SampleRegistry.TryFromEnum(TRegistryValue.Beta, out var beta));
            Assert.Same(SampleRegistry.Beta, beta);
            Assert.True(SampleRegistry.Contains(TRegistryValue.Alpha));

            Assert.False(SampleRegistry.TryFromEnum(TRegistryValue.Missing, out var missing));
            Assert.Null(missing);
            Assert.False(SampleRegistry.Contains(TRegistryValue.Missing));
            Assert.Throws<KeyNotFoundException>(() => SampleRegistry.FromEnum(TRegistryValue.Missing));
        }

        /// <summary>
        /// Тест TypedefRegistry - конструкторы сохраняют имя и ключ локализации.
        /// </summary>
        [Fact]
        public void TypedefRegistry_Constructors_PreserveNameMetadata()
        {
            Assert.Equal(TRegistryValue.Alpha, SampleRegistry.Alpha.Type);
            Assert.Equal("Alpha default", SampleRegistry.Alpha.DefaultName);
            Assert.Equal("Sample.Alpha", SampleRegistry.Alpha.NameKey);
            Assert.Equal("Alpha default", SampleRegistry.Alpha.Name);

            Assert.Equal(TRegistryValue.Beta, SampleRegistry.Beta.Type);
            Assert.Equal(string.Empty, SampleRegistry.Beta.DefaultName);
            Assert.Equal("TRegistryValue.Beta", SampleRegistry.Beta.NameKey);
            Assert.Equal("TRegistryValue.Beta", SampleRegistry.Beta.Name);

            Assert.Equal("Named alpha", NamedRegistry.Alpha.DefaultName);
            Assert.Equal("Named alpha", NamedRegistry.Alpha.Name);
        }

        /// <summary>
        /// Тест TypedefRegistry - неявное преобразование из перечисления возвращает зарегистрированный объект.
        /// </summary>
        [Fact]
        public void TypedefRegistry_ImplicitConversionFromEnum_ReturnsRegisteredInstance()
        {
            TypedefRegistry<SampleRegistry, TRegistryValue> fromEnum = TRegistryValue.Alpha;
            Assert.Same(SampleRegistry.Alpha, fromEnum);

            Assert.Throws<KeyNotFoundException>(() =>
            {
                TypedefRegistry<SampleRegistry, TRegistryValue> _ = TRegistryValue.Missing;
            });
        }

        /// <summary>
        /// Тест TypedefRegistry - повторная регистрация одного значения перечисления запрещена.
        /// </summary>
        [Fact]
        public void TypedefRegistry_DuplicateRegistration_ThrowsInvalidOperation()
        {
            var exception = Assert.Throws<TypeInitializationException>(() => _ = DuplicateRegistry.First);
            Assert.IsType<InvalidOperationException>(exception.InnerException);
        }
    }
}
