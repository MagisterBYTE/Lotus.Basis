using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Lotus.Core
{
    /** \addtogroup CoreECS
     *@{*/
    /// <summary>
    /// Делегат для записи компонента в бинарный поток.
    /// </summary>
    /// <typeparam name="TComponent">Тип компонента.</typeparam>
    /// <param name="writer">Бинарный писатель.</param>
    /// <param name="component">Экземпляр компонента.</param>
    public delegate void EcsComponentWriter<TComponent>(BinaryWriter writer, in TComponent component) where TComponent : struct;

    /// <summary>
    /// Делегат для чтения компонента из бинарного потока.
    /// </summary>
    /// <typeparam name="TComponent">Тип компонента.</typeparam>
    /// <param name="reader">Бинарный читатель.</param>
    /// <returns>Считанный экземпляр компонента.</returns>
    public delegate TComponent EcsComponentReader<TComponent>(BinaryReader reader) where TComponent : struct;

    /// <summary>
    /// Интерфейс пула хранения взаимосвязанного списка сущностей и компонента определённого типа.
    /// </summary>
    public interface ILotusEcsComponentData
    {
        /// <summary>
        /// Тип хранимого компонента.
        /// </summary>
        Type ComponentType { get; }

        /// <summary>
        /// Текущее количество компонентов в пуле.
        /// </summary>
        int Count { get; }

        /// <summary>
        /// Проверка наличия компонента для указанного индекса сущности.
        /// </summary>
        /// <param name="entityIndex">Индекс слота сущности.</param>
        /// <returns>Статус наличия компонента.</returns>
        bool HasEntity(int entityIndex);

        /// <summary>
        /// Удаление компонента для указанного индекса сущности.
        /// </summary>
        /// <param name="entityIndex">Индекс слота сущности.</param>
        /// <returns>True, если компонент был найден и удалён.</returns>
        bool RemoveEntity(int entityIndex);

        /// <summary>
        /// Получить срез индексов сущностей, владеющих данным компонентом.
        /// </summary>
        /// <returns>Срез индексов сущностей.</returns>
        ReadOnlySpan<int> GetEntitiesSpan();

        /// <summary>
        /// Очистить все компоненты в пуле.
        /// </summary>
        void Clear();

        /// <summary>
        /// Сохранить данные пула компонентов в бинарный поток.
        /// </summary>
        /// <param name="writer">Бинарный писатель.</param>
        void Serialize(BinaryWriter writer);

        /// <summary>
        /// Загрузить данные пула компонентов из бинарного потока.
        /// </summary>
        /// <param name="reader">Бинарный читатель.</param>
        void Deserialize(BinaryReader reader);
    }

    /// <summary>
    /// Пул хранения взаимосвязанного списка сущностей и компонента определённого типа на базе разреженного множества.
    /// </summary>
    /// <typeparam name="TComponent">Тип компонента.</typeparam>
    public class CEcsComponentData<TComponent> : ILotusEcsComponentData where TComponent : struct
    {
        #region Fields
        protected internal CEcsWorld? _world;
        protected internal SparseSet<TComponent> _components;
        protected internal EcsComponentWriter<TComponent>? _customWriter;
        protected internal EcsComponentReader<TComponent>? _customReader;
        #endregion

        #region Properties
        /// <summary>
        /// Мир, которому принадлежит пул.
        /// </summary>
        public CEcsWorld? World
        {
            get => _world;
            set => _world = value;
        }

        /// <summary>
        /// Тип хранимого компонента.
        /// </summary>
        public Type ComponentType => typeof(TComponent);

        /// <summary>
        /// Текущее количество компонентов в пуле.
        /// </summary>
        public int Count => _components.Count;

        /// <summary>
        /// Внутреннее разреженное множество компонентов.
        /// </summary>
        public SparseSet<TComponent> Components => _components;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию инициализирует пул предустановленными размерами.
        /// </summary>
        public CEcsComponentData()
        {
            _components = new SparseSet<TComponent>(24, 64);
        }

        /// <summary>
        /// Конструктор инициализирует пул с учётом начальных настроек мира.
        /// </summary>
        /// <param name="configs">Конфигурация начальных настроек мира.</param>
        public CEcsComponentData(CEcsWorldConfigs? configs)
        {
            var denseCapacity = configs?.ComponentCacheSize ?? 64;
            var sparseCapacity = configs?.EntityCacheSize ?? 512;
            _components = new SparseSet<TComponent>(denseCapacity, sparseCapacity);
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Настроить пользовательские делегаты бинарной сериализации (для компонентов с управляемыми ссылками).
        /// </summary>
        /// <param name="writer">Делегат записи.</param>
        /// <param name="reader">Делегат чтения.</param>
        public void SetSerializer(EcsComponentWriter<TComponent> writer, EcsComponentReader<TComponent> reader)
        {
            _customWriter = writer;
            _customReader = reader;
        }

        /// <summary>
        /// Добавить компонент для указанного индекса сущности.
        /// </summary>
        /// <param name="entityIndex">Индекс слота сущности.</param>
        /// <returns>Ссылка на созданный компонент.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ref TComponent AddEntity(int entityIndex)
        {
            _components.TryAdd(entityIndex, default);
            if (_world != null)
            {
                _world.IncrementComponentCount(entityIndex);
            }
            return ref _components.GetValue(entityIndex);
        }

        /// <summary>
        /// Получить существующий или добавить новый компонент для указанного индекса сущности.
        /// </summary>
        /// <param name="entityIndex">Индекс слота сущности.</param>
        /// <returns>Ссылка на компонент.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ref TComponent GetOrAddEntity(int entityIndex)
        {
            if (_components.Contains(entityIndex))
            {
                return ref _components.GetValue(entityIndex);
            }

            _components.TryAdd(entityIndex, default);
            if (_world != null)
            {
                _world.IncrementComponentCount(entityIndex);
            }
            return ref _components.GetValue(entityIndex);
        }

        /// <summary>
        /// Проверка наличия компонента для указанного индекса сущности.
        /// </summary>
        /// <param name="entityIndex">Индекс слота сущности.</param>
        /// <returns>Статус наличия компонента.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool HasEntity(int entityIndex)
        {
            return _components.Contains(entityIndex);
        }

        /// <summary>
        /// Удаление компонента для указанного индекса сущности.
        /// </summary>
        /// <param name="entityIndex">Индекс слота сущности.</param>
        /// <returns>True, если компонент существовал и был удалён.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool RemoveEntity(int entityIndex)
        {
            if (_components.Remove(entityIndex))
            {
                if (_world != null)
                {
                    _world.DecrementComponentCount(entityIndex);
                }
                return true;
            }
            return false;
        }

        /// <summary>
        /// Получить ссылку на компонент для указанного индекса сущности.
        /// </summary>
        /// <param name="entityIndex">Индекс слота сущности.</param>
        /// <returns>Ссылка на компонент.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ref TComponent GetValue(int entityIndex)
        {
            return ref _components.GetValue(entityIndex);
        }

        /// <summary>
        /// Установить или обновить значение компонента для указанного индекса сущности.
        /// </summary>
        /// <param name="entityIndex">Индекс слота сущности.</param>
        /// <param name="value">Значение компонента.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void SetValue(int entityIndex, in TComponent value)
        {
            var isNew = !_components.Contains(entityIndex);
            _components.AddOrUpdate(entityIndex, in value);
            if (isNew && _world != null)
            {
                _world.IncrementComponentCount(entityIndex);
            }
        }

        /// <summary>
        /// Получить срез индексов сущностей, владеющих данным компонентом.
        /// </summary>
        /// <returns>Срез индексов сущностей.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ReadOnlySpan<int> GetEntitiesSpan()
        {
            return _components.GetSparseIndexesSpan();
        }

        /// <summary>
        /// Получить срез плотного массива компонентов.
        /// </summary>
        /// <returns>Срез компонентов.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Span<TComponent> GetComponentsSpan()
        {
            return _components.GetItemsSpan();
        }

        /// <summary>
        /// Очистить все компоненты в пуле.
        /// </summary>
        public void Clear()
        {
            _components.Clear();
        }
        #endregion

        #region Serialization methods
        /// <summary>
        /// Сохранить данные пула компонентов в бинарный поток.
        /// </summary>
        /// <param name="writer">Бинарный писатель.</param>
        public void Serialize(BinaryWriter writer)
        {
            var count = _components.Count;
            writer.Write(count);

            if (count == 0)
            {
                return;
            }

            // 1. Записываем индексы сущностей единым блоком байтов
            var entityIndices = _components.GetSparseIndexesSpan();
            writer.Write(MemoryMarshal.AsBytes(entityIndices));

            // 2. Записываем компоненты
            var items = _components.GetItemsSpan();
            if (_customWriter != null)
            {
                for (var i = 0; i < count; i++)
                {
                    _customWriter(writer, in items[i]);
                }
            }
            else if (!RuntimeHelpers.IsReferenceOrContainsReferences<TComponent>())
            {
                // Быстрый прямой дамп памяти для неуправляемых структур (unmanaged / blittable)
                writer.Write(MemoryMarshal.AsBytes(items));
            }
            else
            {
                throw new InvalidOperationException(
                    $"Component '{typeof(TComponent).Name}' contains managed references and requires custom BinaryWriter/BinaryReader delegates via SetSerializer().");
            }
        }

        /// <summary>
        /// Загрузить данные пула компонентов из бинарного потока.
        /// </summary>
        /// <param name="reader">Бинарный читатель.</param>
        public void Deserialize(BinaryReader reader)
        {
            _components.Clear();

            var count = reader.ReadInt32();
            if (count <= 0)
            {
                return;
            }

            // 1. Считываем индексы сущностей
            var entityIndices = new int[count];
            var indicesBytes = MemoryMarshal.AsBytes(entityIndices.AsSpan());
            reader.BaseStream.ReadExactly(indicesBytes);

            // 2. Считываем компоненты и восстанавливаем связи
            if (_customReader != null)
            {
                for (var i = 0; i < count; i++)
                {
                    var item = _customReader(reader);
                    _components.TryAdd(entityIndices[i], in item);
                    if (_world != null)
                    {
                        _world.IncrementComponentCount(entityIndices[i]);
                    }
                }
            }
            else if (!RuntimeHelpers.IsReferenceOrContainsReferences<TComponent>())
            {
                var items = new TComponent[count];
                var itemsBytes = MemoryMarshal.AsBytes(items.AsSpan());
                reader.BaseStream.ReadExactly(itemsBytes);

                for (var i = 0; i < count; i++)
                {
                    _components.TryAdd(entityIndices[i], in items[i]);
                    if (_world != null)
                    {
                        _world.IncrementComponentCount(entityIndices[i]);
                    }
                }
            }
            else
            {
                throw new InvalidOperationException(
                    $"Component '{typeof(TComponent).Name}' contains managed references and requires custom BinaryWriter/BinaryReader delegates via SetSerializer().");
            }
        }
        #endregion
    }
    /**@}*/
}
