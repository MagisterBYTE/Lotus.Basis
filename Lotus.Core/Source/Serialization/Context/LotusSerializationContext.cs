using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Lotus.Core.Serialization
{
    /** \addtogroup CoreSerialization
    *@{*/
    /// <summary>
    /// Изолированный контекст одной операции сериализации или десериализации.
    /// </summary>
    /// <remarks>
    /// Хранит реестр известных объектов графа по их идентификаторам, пользовательские параметры
    /// и управляет безопасным вызовом событий жизненного цикла.
    /// </remarks>
    public class SerializationContext : IDisposable
    {
        #region Fields
        private readonly Dictionary<long, ILotusSerializableObject> _objectsById;
        private readonly Dictionary<object, long> _idsByObject;
        private readonly HashSet<object> _processedLifecycleObjects;
        private long _nextAutoId;
        private bool _disposed;
        #endregion

        #region Properties
        /// <summary>
        /// Пользовательские параметры, передаваемые в обработчики жизненного цикла.
        /// </summary>
        public CParameters? Parameters { get; set; }

        /// <summary>
        /// Словарь зарегистрированных объектов графа, индексированный по их <see cref="ILotusSerializableObject.SerializationId"/>.
        /// </summary>
        public IReadOnlyDictionary<long, ILotusSerializableObject> Objects => _objectsById;

        /// <summary>
        /// Флаг, указывающий, нужно ли автоматически назначать <see cref="ILotusSerializableObject.SerializationId"/>
        /// объектам с нулевым идентификатором при сохранении.
        /// </summary>
        public bool AutoAssignIds { get; set; } = true;
        #endregion

        #region Constructors
        /// <summary>
        /// Создает новый изолированный контекст сериализации.
        /// </summary>
        /// <param name="parameters">Необязательные параметры операции.</param>
        /// <param name="initialCapacity">Начальная емкость внутреннего реестра объектов.</param>
        public SerializationContext(CParameters? parameters = null, int initialCapacity = 64)
        {
            Parameters = parameters;
            _objectsById = new Dictionary<long, ILotusSerializableObject>(initialCapacity);
            _idsByObject = new Dictionary<object, long>(initialCapacity, ReferenceEqualityComparer.Instance);
            _processedLifecycleObjects = new HashSet<object>(ReferenceEqualityComparer.Instance);
            _nextAutoId = 1;
        }
        #endregion

        #region Object Registry methods
        /// <summary>
        /// Регистрирует объект в контексте для последующего разрешения ссылок или обновления состояния.
        /// </summary>
        /// <param name="serializableObject">Объект, поддерживающий идентификацию при сериализации.</param>
        public void Register(ILotusSerializableObject serializableObject)
        {
            if (serializableObject == null)
            {
                throw new ArgumentNullException(nameof(serializableObject));
            }

            if (serializableObject.SerializationId == 0 && AutoAssignIds)
            {
                while (_objectsById.ContainsKey(_nextAutoId))
                {
                    _nextAutoId++;
                }

                serializableObject.SerializationId = _nextAutoId++;
            }

            if (serializableObject.SerializationId != 0)
            {
                _objectsById[serializableObject.SerializationId] = serializableObject;
                _idsByObject[serializableObject] = serializableObject.SerializationId;
            }
        }

        /// <summary>
        /// Регистрирует коллекцию объектов в контексте.
        /// </summary>
        /// <param name="objects">Перечисление объектов для регистрации.</param>
        public void RegisterRange(IEnumerable<ILotusSerializableObject> objects)
        {
            if (objects == null)
            {
                throw new ArgumentNullException(nameof(objects));
            }

            foreach (var item in objects)
            {
                if (item != null)
                {
                    Register(item);
                }
            }
        }

        /// <summary>
        /// Пытается найти зарегистрированный объект по его идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор объекта.</param>
        /// <param name="serializableObject">Найденный объект или null.</param>
        /// <returns>True, если объект найден в контексте.</returns>
        public bool TryGetObject(long id, out ILotusSerializableObject? serializableObject)
        {
            return _objectsById.TryGetValue(id, out serializableObject);
        }

        /// <summary>
        /// Пытается получить идентификатор уже зарегистрированного экземпляра объекта.
        /// </summary>
        /// <param name="instance">Экземпляр объекта.</param>
        /// <param name="id">Найденный идентификатор.</param>
        /// <returns>True, если объект зарегистрирован в контексте.</returns>
        public bool TryGetId(object instance, out long id)
        {
            return _idsByObject.TryGetValue(instance, out id);
        }

        /// <summary>
        /// Очищает реестры объектов и историю вызовов жизненного цикла.
        /// </summary>
        public void Clear()
        {
            _objectsById.Clear();
            _idsByObject.Clear();
            _processedLifecycleObjects.Clear();
            _nextAutoId = 1;
        }
        #endregion

        #region Lifecycle methods
        /// <summary>
        /// Уведомляет корневой объект и все зарегистрированные объекты перед началом сохранения.
        /// </summary>
        /// <param name="rootInstance">Корневой сериализуемый объект.</param>
        public void NotifyBeforeSave(object? rootInstance)
        {
            _processedLifecycleObjects.Clear();

            if (rootInstance is ILotusBeforeSave rootHook && _processedLifecycleObjects.Add(rootInstance))
            {
                rootHook.OnBeforeSave(Parameters);
            }

            if (_objectsById.Count == 0)
            {
                return;
            }

            var snapshot = new List<ILotusSerializableObject>(_objectsById.Values);
            for (var i = 0; i < snapshot.Count; i++)
            {
                var item = snapshot[i];
                if (item is ILotusBeforeSave hook && _processedLifecycleObjects.Add(item))
                {
                    hook.OnBeforeSave(Parameters);
                }
            }
        }

        /// <summary>
        /// Уведомляет корневой объект и все зарегистрированные объекты после завершения сохранения.
        /// </summary>
        /// <param name="rootInstance">Корневой сериализуемый объект.</param>
        public void NotifyAfterSave(object? rootInstance)
        {
            _processedLifecycleObjects.Clear();

            if (rootInstance is ILotusAfterSave rootHook && _processedLifecycleObjects.Add(rootInstance))
            {
                rootHook.OnAfterSave(Parameters);
            }

            if (_objectsById.Count == 0)
            {
                return;
            }

            var snapshot = new List<ILotusSerializableObject>(_objectsById.Values);
            for (var i = 0; i < snapshot.Count; i++)
            {
                var item = snapshot[i];
                if (item is ILotusAfterSave hook && _processedLifecycleObjects.Add(item))
                {
                    hook.OnAfterSave(Parameters);
                }
            }
        }

        /// <summary>
        /// Уведомляет целевой объект и все зарегистрированные объекты перед началом загрузки или обновления.
        /// </summary>
        /// <param name="targetInstance">Целевой объект (если обновляется существующий экземпляр).</param>
        public void NotifyBeforeLoad(object? targetInstance)
        {
            _processedLifecycleObjects.Clear();

            if (targetInstance is ILotusBeforeLoad targetHook && _processedLifecycleObjects.Add(targetInstance))
            {
                targetHook.OnBeforeLoad(Parameters);
            }

            if (_objectsById.Count == 0)
            {
                return;
            }

            var snapshot = new List<ILotusSerializableObject>(_objectsById.Values);
            for (var i = 0; i < snapshot.Count; i++)
            {
                var item = snapshot[i];
                if (item is ILotusBeforeLoad hook && _processedLifecycleObjects.Add(item))
                {
                    hook.OnBeforeLoad(Parameters);
                }
            }
        }

        /// <summary>
        /// Уведомляет загруженный объект и все зарегистрированные объекты после завершения десериализации.
        /// </summary>
        /// <param name="loadedInstance">Загруженный или обновленный объект.</param>
        public void NotifyAfterLoad(object? loadedInstance)
        {
            _processedLifecycleObjects.Clear();

            if (loadedInstance is ILotusAfterLoad loadedHook && _processedLifecycleObjects.Add(loadedInstance))
            {
                loadedHook.OnAfterLoad(Parameters);
            }

            if (_objectsById.Count == 0)
            {
                return;
            }

            var snapshot = new List<ILotusSerializableObject>(_objectsById.Values);
            for (var i = 0; i < snapshot.Count; i++)
            {
                var item = snapshot[i];
                if (item is ILotusAfterLoad hook && _processedLifecycleObjects.Add(item))
                {
                    hook.OnAfterLoad(Parameters);
                }
            }
        }
        #endregion

        #region IDisposable
        /// <summary>
        /// Освобождает ссылки на объекты в контексте для предотвращения утечек памяти.
        /// </summary>
        public void Dispose()
        {
            if (!_disposed)
            {
                Clear();
                Parameters = null;
                _disposed = true;
            }

            GC.SuppressFinalize(this);
        }
        #endregion
    }
    /**@}*/
}
