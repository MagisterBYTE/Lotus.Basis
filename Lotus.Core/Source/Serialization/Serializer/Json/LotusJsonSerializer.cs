using System;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using System.Threading;
using System.Threading.Tasks;

namespace Lotus.Core.Serialization
{
    /** \addtogroup CoreSerialization
    *@{*/
    /// <summary>
    /// Потокобезопасный сервис сериализации в формат JSON на базе <see cref="System.Text.Json"/>.
    /// </summary>
    /// <remarks>
    /// Не хранит мутабельного состояния между вызовами. Поддерживает сохранение графа ссылок через
    /// <see cref="SerializationContext"/>, полиморфизм (<see cref="JsonDerivedTypeAttribute"/>),
    /// генераторы исходного кода (<see cref="JsonSerializerContext"/>) и обновление существующих объектов (<see cref="Populate"/>).
    /// </remarks>
    public class JsonSerializerService : BaseSerializer
    {
        #region Fields
        private readonly JsonSerializerOptions _baseOptions;
        private readonly JsonSerializerOptions _populateBaseOptions;
        private readonly bool _preserveReferencesByDefault;
        #endregion

        #region Properties
        /// <inheritdoc />
        public override SerializationFormat Format => SerializationFormat.Json;

        /// <summary>
        /// Базовые настройки сериализатора JSON.
        /// </summary>
        /// <remarks>
        /// Настройки следует конфигурировать до начала многопоточного использования сериализатора.
        /// </remarks>
        public JsonSerializerOptions Options => _baseOptions;
        #endregion

        #region Constructors
        /// <summary>
        /// Создает экземпляр JSON-сериализатора с настройками по умолчанию для Lotus.Core.
        /// </summary>
        /// <param name="name">Имя сериализатора.</param>
        /// <param name="writeIndented">Форматировать JSON с отступами для читаемости.</param>
        /// <param name="preserveReferences">Автоматически сохранять и восстанавливать ссылки при передаче <see cref="SerializationContext"/>.</param>
        /// <param name="typeInfoResolver">Необязательный резолвер метаданных (например, <see cref="JsonSerializerContext"/> для AOT/WASM).</param>
        public JsonSerializerService(
            string name = "JsonSerializer",
            bool writeIndented = true,
            bool preserveReferences = true,
            IJsonTypeInfoResolver? typeInfoResolver = null)
            : base(name)
        {
            _preserveReferencesByDefault = preserveReferences;
            _baseOptions = CreateDefaultOptions(writeIndented, typeInfoResolver, populateExistingObjects: false);
            _populateBaseOptions = CreateDefaultOptions(writeIndented, typeInfoResolver, populateExistingObjects: true);
        }

        /// <summary>
        /// Создает экземпляр JSON-сериализатора на основе пользовательских настроек.
        /// </summary>
        /// <param name="options">Пользовательские настройки <see cref="JsonSerializerOptions"/>.</param>
        /// <param name="name">Имя сериализатора.</param>
        /// <param name="preserveReferences">Автоматически сохранять и восстанавливать ссылки при передаче <see cref="SerializationContext"/>.</param>
        public JsonSerializerService(
            JsonSerializerOptions options,
            string name = "JsonSerializer",
            bool preserveReferences = true)
            : base(name)
        {
            if (options is null)
            {
                throw new ArgumentNullException(nameof(options));
            }

            _preserveReferencesByDefault = preserveReferences;
            _baseOptions = new JsonSerializerOptions(options);
            _populateBaseOptions = new JsonSerializerOptions(options)
            {
                PreferredObjectCreationHandling = JsonObjectCreationHandling.Populate
            };
        }
        #endregion

        #region Configuration methods
        /// <summary>
        /// Регистрирует пользовательский конвертер JSON.
        /// </summary>
        /// <param name="converter">Конвертер типов.</param>
        public void AddConverter(JsonConverter converter)
        {
            if (converter == null)
            {
                throw new ArgumentNullException(nameof(converter));
            }

            _baseOptions.Converters.Add(converter);
            _populateBaseOptions.Converters.Add(converter);
        }

        /// <summary>
        /// Создает стандартную конфигурацию <see cref="JsonSerializerOptions"/>.
        /// </summary>
        /// <param name="writeIndented">Форматировать JSON с отступами для читаемости.</param>
        /// <param name="typeInfoResolver">Необязательный резолвер метаданных (например, <see cref="JsonSerializerContext"/> для AOT/WASM).</param>
        /// <param name="populateExistingObjects">Автоматически создавать новые объекты при десериализации.</param>
        /// <returns>Стандартные настройки <see cref="JsonSerializerOptions"/>.</returns>
        private static JsonSerializerOptions CreateDefaultOptions(
            bool writeIndented,
            IJsonTypeInfoResolver? typeInfoResolver,
            bool populateExistingObjects)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = writeIndented,
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                IncludeFields = true,
                ReadCommentHandling = JsonCommentHandling.Skip,
                AllowTrailingCommas = true,
                NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                TypeInfoResolver = typeInfoResolver ?? new DefaultJsonTypeInfoResolver(),
                PreferredObjectCreationHandling = populateExistingObjects
                    ? JsonObjectCreationHandling.Populate
                    : JsonObjectCreationHandling.Replace
            };

            options.Converters.Add(new JsonStringEnumConverter());
            return options;
        }

        /// <summary>
        /// Возвращает актуальные опции с привязанным <see cref="LotusReferenceHandler"/>, если используется контекст ссылок.
        /// </summary>
        /// <param name="context">Контекст ссылок.</param>
        /// <param name="forPopulate">True, если опции используются для заполнения существующих объектов; False, если используются для сериализации.</param>
        /// <returns>Актуальные опции с привязанным <see cref="LotusReferenceHandler"/>, если используется контекст ссылок.</returns>
        private JsonSerializerOptions ResolveEffectiveOptions(SerializationContext? context, bool forPopulate)
        {
            var sourceOptions = forPopulate ? _populateBaseOptions : _baseOptions;

            if (context == null || !_preserveReferencesByDefault)
            {
                return sourceOptions;
            }

            var effectiveOptions = new JsonSerializerOptions(sourceOptions)
            {
                ReferenceHandler = new SerializationReferenceHandler(context)
            };

            return effectiveOptions;
        }
        #endregion

        #region Serialize methods
        /// <inheritdoc />
        public override void Serialize(Stream stream, object? instance, SerializationContext? context = null)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            if (instance is ILotusSerializableObject serializable && context != null)
            {
                context.Register(serializable);
            }

            context?.NotifyBeforeSave(instance);

            var options = ResolveEffectiveOptions(context, forPopulate: false);
            var targetType = instance?.GetType() ?? typeof(object);
            JsonSerializer.Serialize(stream, instance, targetType, options);

            context?.NotifyAfterSave(instance);
        }

        /// <inheritdoc />
        public override async Task SerializeAsync(
            Stream stream,
            object? instance,
            SerializationContext? context = null,
            CancellationToken cancellationToken = default)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            if (instance is ILotusSerializableObject serializable && context != null)
            {
                context.Register(serializable);
            }

            context?.NotifyBeforeSave(instance);

            var options = ResolveEffectiveOptions(context, forPopulate: false);
            var targetType = instance?.GetType() ?? typeof(object);
            await JsonSerializer.SerializeAsync(stream, instance, targetType, options, cancellationToken).ConfigureAwait(false);

            context?.NotifyAfterSave(instance);
        }
        #endregion

        #region Deserialize methods
        /// <inheritdoc />
        public override object? Deserialize(Stream stream, Type targetType, SerializationContext? context = null)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            if (targetType == null)
            {
                throw new ArgumentNullException(nameof(targetType));
            }

            context?.NotifyBeforeLoad(null);

            var options = ResolveEffectiveOptions(context, forPopulate: false);
            var result = JsonSerializer.Deserialize(stream, targetType, options);

            if (result is ILotusSerializableObject serializable && context != null)
            {
                context.Register(serializable);
            }

            context?.NotifyAfterLoad(result);
            return result;
        }

        /// <inheritdoc />
        public override TResult? Deserialize<TResult>(Stream stream, SerializationContext? context = null)
            where TResult : default
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            context?.NotifyBeforeLoad(null);

            var options = ResolveEffectiveOptions(context, forPopulate: false);
            var result = JsonSerializer.Deserialize<TResult>(stream, options);

            if (result is ILotusSerializableObject serializable && context != null)
            {
                context.Register(serializable);
            }

            context?.NotifyAfterLoad(result);
            return result;
        }

        /// <inheritdoc />
        public override async Task<TResult?> DeserializeAsync<TResult>(
            Stream stream,
            SerializationContext? context = null,
            CancellationToken cancellationToken = default)
            where TResult : default
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            context?.NotifyBeforeLoad(null);

            var options = ResolveEffectiveOptions(context, forPopulate: false);
            var result = await JsonSerializer.DeserializeAsync<TResult>(stream, options, cancellationToken).ConfigureAwait(false);

            if (result is ILotusSerializableObject serializable && context != null)
            {
                context.Register(serializable);
            }

            context?.NotifyAfterLoad(result);
            return result;
        }
        #endregion

        #region Populate methods
        /// <inheritdoc />
        public override void Populate(object instance, Stream stream, SerializationContext? context = null)
        {
            if (instance == null)
            {
                throw new ArgumentNullException(nameof(instance));
            }

            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            if (instance is ILotusSerializableObject serializable && context != null)
            {
                context.Register(serializable);
            }

            context?.NotifyBeforeLoad(instance);

            var options = ResolveEffectiveOptions(context, forPopulate: true);
            PopulateInternal(instance, stream, options);

            context?.NotifyAfterLoad(instance);
        }

        /// <inheritdoc />
        public override async Task PopulateAsync(
            object instance,
            Stream stream,
            SerializationContext? context = null,
            CancellationToken cancellationToken = default)
        {
            if (instance == null)
            {
                throw new ArgumentNullException(nameof(instance));
            }

            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            if (instance is ILotusSerializableObject serializable && context != null)
            {
                context.Register(serializable);
            }

            context?.NotifyBeforeLoad(instance);

            var options = ResolveEffectiveOptions(context, forPopulate: true);
            using var buffer = new MemoryStream();
            await stream.CopyToAsync(buffer, cancellationToken).ConfigureAwait(false);
            buffer.Position = 0;

            PopulateInternal(instance, buffer, options);

            context?.NotifyAfterLoad(instance);
        }

        /// <summary>
        /// Заполняет свойства и поля существующего корневого экземпляра без создания нового объекта.
        /// </summary>
        private static void PopulateInternal(object targetInstance, Stream stream, JsonSerializerOptions options)
        {
            var targetType = targetInstance.GetType();
            var typeInfo = options.GetTypeInfo(targetType);

            if (typeInfo.Kind == JsonTypeInfoKind.Object)
            {
                var originalCreator = typeInfo.CreateObject;
                try
                {
                    typeInfo.CreateObject = () => targetInstance;
                    JsonSerializer.Deserialize(stream, typeInfo);
                }
                finally
                {
                    typeInfo.CreateObject = originalCreator;
                }
            }
            else
            {
                JsonSerializer.Deserialize(stream, typeInfo);
            }
        }
        #endregion
    }
    /**@}*/
}
