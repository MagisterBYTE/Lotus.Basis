#if UNITY_2017_1_OR_NEWER
using System;
using UnityEngine;

namespace Lotus.Core
{
    /** \addtogroup CoreObjectPool
     * @{ */
    /// <summary>
    /// Базовый менеджер для управления пулом игровых объектов Unity (<see cref="MonoBehaviour"/>).
    /// </summary>
    /// <remarks>
    /// При взятии из пула игровой объект автоматически активируется (<c>SetActive(true)</c>),
    /// при возврате в пул — деактивируется (<c>SetActive(false)</c>) и перемещается в родительский контейнер <see cref="Parent"/>.
    /// </remarks>
    /// <typeparam name="TPoolObject">Тип компонента Unity.</typeparam>
    public class PoolManagerUnityBase<TPoolObject> : PoolManagerBase<TPoolObject>
        where TPoolObject : MonoBehaviour
    {
        #region Fields
        /// <summary>
        /// Префаб для инстанцирования объектов пула.
        /// </summary>
        protected TPoolObject? _prefab;

        /// <summary>
        /// Родительский трансформ-контейнер для неактивных объектов пула.
        /// </summary>
        protected Transform? _parent;
        #endregion

        #region Properties
        /// <summary>
        /// Префаб для инстанцирования объектов пула.
        /// </summary>
        public TPoolObject? Prefab
        {
            get => _prefab;
            set => _prefab = value;
        }

        /// <summary>
        /// Родительский трансформ-контейнер для неактивных объектов пула.
        /// </summary>
        public Transform? Parent
        {
            get => _parent;
            set => _parent = value;
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию.
        /// </summary>
        public PoolManagerUnityBase()
            : base(DefaultCapacity, false)
        {
        }

        /// <summary>
        /// Конструктор с указанием вместимости.
        /// </summary>
        /// <param name="initialCapacity">Начальная вместимость пула.</param>
        public PoolManagerUnityBase(int initialCapacity)
            : base(initialCapacity, false)
        {
        }

        /// <summary>
        /// Конструктор с указанием вместимости и фабрики.
        /// </summary>
        /// <param name="initialCapacity">Начальная вместимость пула.</param>
        /// <param name="constructor">Пользовательская фабрика создания объектов.</param>
        /// <param name="maxCapacity">Максимальный лимит объектов (0 — без лимита).</param>
        public PoolManagerUnityBase(int initialCapacity, Func<TPoolObject>? constructor, int maxCapacity = 0)
            : base(initialCapacity, constructor, maxCapacity, false)
        {
        }

        /// <summary>
        /// Конструктор с указанием вместимости, префаба и родительского контейнера.
        /// </summary>
        /// <param name="initialCapacity">Начальная вместимость пула.</param>
        /// <param name="prefab">Префаб объекта.</param>
        /// <param name="parent">Родительский трансформ-контейнер (необязательно).</param>
        /// <param name="maxCapacity">Максимальный лимит объектов (0 — без лимита).</param>
        public PoolManagerUnityBase(
            int initialCapacity,
            TPoolObject prefab,
            Transform? parent = null,
            int maxCapacity = 0)
            : base(0, null, maxCapacity, false)
        {
            _prefab = prefab;
            _parent = parent;
            _capacity = Math.Max(0, initialCapacity);

            if (_capacity > 0)
            {
                Prewarm(_capacity);
            }
        }
        #endregion

        #region Protected methods
        /// <inheritdoc/>
        /// <exception cref="InvalidOperationException">Выбрасывается, если не заданы ни префаб, ни фабрика.</exception>
        protected override TPoolObject CreateInstance()
        {
            TPoolObject instance;

            if (_prefab != null)
            {
                instance = _parent != null
                    ? UnityEngine.Object.Instantiate(_prefab, _parent, false)
                    : UnityEngine.Object.Instantiate(_prefab);
            }
            else if (_constructor != null)
            {
                instance = _constructor();
                if (_parent != null)
                {
                    instance.transform.SetParent(_parent, false);
                }
            }
            else
            {
                throw new InvalidOperationException(
                    $"Unity pool <{_name}> ({typeof(TPoolObject).Name}) is empty: neither Prefab nor Constructor is set. Code: PoolManagerUnityBase.CreateInstance.MissingSource.");
            }

            instance.gameObject.SetActive(false);
            return instance;
        }

        /// <inheritdoc/>
        protected override void DestroyInstance(TPoolObject poolObject)
        {
            base.DestroyInstance(poolObject);

            if (poolObject != null && poolObject.gameObject != null)
            {
#if UNITY_EDITOR
                if (!Application.isPlaying)
                {
                    UnityEngine.Object.DestroyImmediate(poolObject.gameObject);
                    return;
                }
#endif
                UnityEngine.Object.Destroy(poolObject.gameObject);
            }
        }

        /// <inheritdoc/>
        protected override void OnBeforeTake(TPoolObject poolObject)
        {
            if (poolObject != null && !poolObject.gameObject.activeSelf)
            {
                poolObject.gameObject.SetActive(true);
            }
        }

        /// <inheritdoc/>
        protected override void OnBeforeRelease(TPoolObject poolObject)
        {
            if (poolObject != null)
            {
                if (poolObject.gameObject.activeSelf)
                {
                    poolObject.gameObject.SetActive(false);
                }

                if (_parent != null && poolObject.transform.parent != _parent)
                {
                    poolObject.transform.SetParent(_parent, false);
                }
            }
        }
        #endregion

        #region Unity specific methods
        /// <summary>
        /// Взять готовый объект из пула и задать ему родителя, позицию и вращение.
        /// </summary>
        /// <param name="parent">Новый родительский трансформ.</param>
        /// <param name="position">Мировая позиция.</param>
        /// <param name="rotation">Мировое вращение.</param>
        /// <param name="worldPositionStays">Сохранять ли мировые координаты при смене родителя.</param>
        /// <returns>Активированный объект из пула.</returns>
        public TPoolObject Take(
            Transform? parent,
            Vector3 position,
            Quaternion rotation,
            bool worldPositionStays = false)
        {
            var poolObject = Take();
            var tr = poolObject.transform;
            tr.SetParent(parent, worldPositionStays);
            tr.SetPositionAndRotation(position, rotation);
            return poolObject;
        }

        /// <summary>
        /// Взять готовый объект из пула и задать ему позицию и вращение без смены родителя.
        /// </summary>
        /// <param name="position">Мировая позиция.</param>
        /// <param name="rotation">Мировое вращение.</param>
        /// <returns>Активированный объект из пула.</returns>
        public TPoolObject Take(Vector3 position, Quaternion rotation)
        {
            var poolObject = Take();
            poolObject.transform.SetPositionAndRotation(position, rotation);
            return poolObject;
        }
        #endregion
    }

    /// <summary>
    /// Менеджер для управления пулом игровых объектов Unity, поддерживающих интерфейс <see cref="ILotusPoolObject"/>.
    /// </summary>
    /// <typeparam name="TPoolObject">Тип компонента Unity, реализующего <see cref="ILotusPoolObject"/>.</typeparam>
    public class PoolManagerUnity<TPoolObject> : PoolManagerUnityBase<TPoolObject>
        where TPoolObject : MonoBehaviour, ILotusPoolObject
    {
        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию.
        /// </summary>
        public PoolManagerUnity()
            : base()
        {
        }

        /// <summary>
        /// Конструктор с указанием вместимости.
        /// </summary>
        /// <param name="initialCapacity">Начальная вместимость пула.</param>
        public PoolManagerUnity(int initialCapacity)
            : base(initialCapacity)
        {
        }

        /// <summary>
        /// Конструктор с указанием вместимости и фабрики.
        /// </summary>
        /// <param name="initialCapacity">Начальная вместимость пула.</param>
        /// <param name="constructor">Пользовательская фабрика создания объектов.</param>
        /// <param name="maxCapacity">Максимальный лимит объектов (0 — без лимита).</param>
        public PoolManagerUnity(int initialCapacity, Func<TPoolObject>? constructor, int maxCapacity = 0)
            : base(initialCapacity, constructor, maxCapacity)
        {
        }

        /// <summary>
        /// Конструктор с указанием вместимости, префаба и родительского контейнера.
        /// </summary>
        /// <param name="initialCapacity">Начальная вместимость пула.</param>
        /// <param name="prefab">Префаб объекта.</param>
        /// <param name="parent">Родительский трансформ-контейнер (необязательно).</param>
        /// <param name="maxCapacity">Максимальный лимит объектов (0 — без лимита).</param>
        public PoolManagerUnity(
            int initialCapacity,
            TPoolObject prefab,
            Transform? parent = null,
            int maxCapacity = 0)
            : base(initialCapacity, prefab, parent, maxCapacity)
        {
        }
        #endregion

        #region Protected methods
        /// <inheritdoc/>
        protected override void OnBeforeTake(TPoolObject poolObject)
        {
            base.OnBeforeTake(poolObject);
            poolObject.OnPoolTake();
        }

        /// <inheritdoc/>
        protected override void OnBeforeRelease(TPoolObject poolObject)
        {
            poolObject.OnPoolRelease();
            base.OnBeforeRelease(poolObject);
        }
        #endregion
    }
    /**@}*/
}
#endif
