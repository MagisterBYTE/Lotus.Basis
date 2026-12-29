#if UNITY_2017_1_OR_NEWER
using System;
using System.Collections.Generic;

using UnityEngine;

namespace Lotus.Core
{
    /** \addtogroup CoreUnity
    *@{*/
    /// <summary>
    /// Режим поведения при дублировании экземпляров объектов
    /// </summary>
    public enum TSingletonDestroyMode
    {
        /// <summary>
        /// Ничего не делать
        /// </summary>
        None,

        /// <summary>
        /// Удалить полностью игровой объект, на котором находится компонент экземпляра
        /// </summary>
        GameObject,

        /// <summary>
        /// Удалить только компонент экземпляра
        /// </summary>
        Component
    }

    /// <summary>
    /// Определение интерфейса паттерна Singleton
    /// </summary>
    public interface ILotusSingleton
    {
        /// <summary>
        /// Статус основного экземпляра
        /// </summary>
        /// <remarks>
        /// <para>
        /// Статус имеет значение только если используется несколько объектов (например, при аддитивной загрузке сцен).
        /// Позволяет определить, какой объект является основным, а какие дубликаты подлежат удалению.
        /// </para>
        /// </remarks>
        bool IsMainInstance { get; set; }

        /// <summary>
        /// Режим удаления при обнаружении дубликата
        /// </summary>
        TSingletonDestroyMode DestroyMode { get; set; }

        /// <summary>
        /// Не удалять объект при загрузке новой сцены
        /// </summary>
        bool IsDontDestroy { get; set; }
    }

    /// <summary>
    /// Сброс статических полей наследников <see cref="LotusSystemSingleton{TMonoBehaviour}"/>.
    /// </summary>
    /// <remarks>
    /// <see cref="RuntimeInitializeOnLoadMethodAttribute"/> нельзя объявлять в обобщённом типе,
    /// поэтому каждый закрытый тип регистрирует свой сброс здесь.
    /// </remarks>
    internal static class XSystemSingletonReset
    {
        #region Fields
        private static readonly List<Action> _resets = new List<Action>();
        #endregion

        #region Main methods
        /// <summary>
        /// Регистрация сброса статических полей закрытого типа синглтона.
        /// </summary>
        /// <param name="onReset">Метод сброса.</param>
        internal static void Register(Action onReset)
        {
            if (onReset != null && _resets.Contains(onReset) == false)
            {
                _resets.Add(onReset);
            }
        }

        /// <summary>
        /// Сброс всех зарегистрированных синглтонов при входе в Play Mode без Domain Reload.
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetAll()
        {
            for (var i = 0; i < _resets.Count; i++)
            {
                _resets[i]();
            }
        }
        #endregion
    }

    /// <summary>
    /// Базовая реализация паттерна Singleton для компонентов Unity
    /// </summary>
    /// <remarks>
    /// Обеспечивает единство экземпляра на уровне приложения, корректно обрабатывает
    /// отключение Domain Reload (Fast Enter Play Mode) и управление жизненным циклом между сценами.
    /// </remarks>
    /// <typeparam name="TMonoBehaviour">Тип компонента-наследника</typeparam>
    [Serializable]
    public class LotusSystemSingleton<TMonoBehaviour> : MonoBehaviour, ILotusSingleton
        where TMonoBehaviour : LotusSystemSingleton<TMonoBehaviour>
    {
        #region Static fields
        internal static TMonoBehaviour _instance;
        internal static bool _isQuitting;
        #endregion

        #region Static properties
        /// <summary>
        /// Глобальный экземпляр
        /// </summary>
        public static TMonoBehaviour Instance
        {
            get
            {
                if (_isQuitting)
                {
                    return null;
                }

                if (_instance == null)
                {
                    CreateInstance();
                }

                return _instance;
            }
        }

        /// <summary>
        /// Статус создания глобального экземпляра
        /// </summary>
        public static bool IsCreatedInstance
        {
            get { return _instance != null; }
        }
        #endregion

        #region Static methods
        /// <summary>
        /// Регистрация сброса статических полей этого закрытого типа.
        /// </summary>
        static LotusSystemSingleton()
        {
            XSystemSingletonReset.Register(ResetStaticState);
        }

        /// <summary>
        /// Сброс статических полей при отключенном Domain Reload (Fast Enter Play Mode).
        /// </summary>
        private static void ResetStaticState()
        {
            _instance = null;
            _isQuitting = false;
        }

        /// <summary>
        /// Выбор основного экземпляра и удаление дубликатов
        /// </summary>
        /// <param name="instances">Массив найденных на сцене экземпляров</param>
        protected static void SetInstance(TMonoBehaviour[] instances)
        {
            if (instances == null || instances.Length == 0)
            {
                return;
            }

            // 1. Определяем победителя: либо уже назначенный _instance, либо первый с IsMainInstance, либо просто первый элемент
            TMonoBehaviour primary = _instance;

            if (primary == null)
            {
                for (var i = 0; i < instances.Length; i++)
                {
                    if (instances[i] != null && instances[i].IsMainInstance)
                    {
                        primary = instances[i];
                        break;
                    }
                }
            }

            if (primary == null)
            {
                for (var i = 0; i < instances.Length; i++)
                {
                    if (instances[i] != null)
                    {
                        primary = instances[i];
                        break;
                    }
                }
            }

            _instance = primary;

            // 2. Обрабатываем все остальные экземпляры как дубликаты
            var monoName = typeof(TMonoBehaviour).Name;
            for (var i = 0; i < instances.Length; i++)
            {
                var current = instances[i];
                if (current == null || ReferenceEquals(current, primary))
                {
                    continue;
                }

                switch (current.DestroyMode)
                {
                    case TSingletonDestroyMode.None:
                        {
                            Debug.LogWarningFormat("Instance: {0} > 1, object: {1}", monoName,
                                current.gameObject.name);
                        }
                        break;
                    case TSingletonDestroyMode.GameObject:
                        {
                            Debug.LogWarningFormat("Instance: {0} > 1, delete the object: {1}", monoName,
                                current.gameObject.name);

                            Destroy(current.gameObject);
                        }
                        break;
                    case TSingletonDestroyMode.Component:
                        {
                            Debug.LogWarningFormat("Instance: {0} > 1, delete the component: {1}", monoName,
                                current.gameObject.name);

                            Destroy(current);
                        }
                        break;
                    default:
                        break;
                }
            }
        }

        /// <summary>
        /// Поиск или создание глобального экземпляра
        /// </summary>
        protected static void CreateInstance()
        {
            if (_instance != null)
            {
                return;
            }

            // Ищем среди активных объектов
            var instances = FindSceneInstances(false);
            if (instances.Length > 0)
            {
                SetInstance(instances);
                ApplyDontDestroyIfNeeded(_instance);
                return;
            }

            // Ищем среди неактивных объектов
            instances = FindSceneInstances(true);
            if (instances.Length > 0)
            {
                SetInstance(instances);
                ApplyDontDestroyIfNeeded(_instance);
                return;
            }

            // Создаем новый корневой объект на сцене
            var typeSingleton = typeof(TMonoBehaviour);
            var go = new GameObject(typeSingleton.Name.Replace("Lotus", ""), typeSingleton);
            _instance = go.GetComponent<TMonoBehaviour>();
            ApplyDontDestroyIfNeeded(_instance);
        }

        /// <summary>
        /// Проверка и удаление дубликатов. Возвращает true, если текущий экземпляр признан дубликатом
        /// </summary>
        /// <returns>True, если текущий экземпляр является дубликатом и будет удален</returns>
        protected bool CheckDuplicate()
        {
            if (_instance != null && !ReferenceEquals(_instance, this))
            {
                SetInstance(new TMonoBehaviour[] { _instance, (TMonoBehaviour)this });
                return true;
            }

            var instances = FindSceneInstances(false);
            if (instances.Length > 1)
            {
                SetInstance(instances);
                return !ReferenceEquals(_instance, this);
            }

            if (_instance == null)
            {
                _instance = (TMonoBehaviour)this;
            }

            return false;
        }

        /// <summary>
        /// Применение DontDestroyOnLoad к корневому объекту при необходимости
        /// </summary>
        /// <param name="target">Целевой экземпляр</param>
        protected static void ApplyDontDestroyIfNeeded(TMonoBehaviour target)
        {
            if (target != null && target.IsDontDestroy && Application.isPlaying)
            {
                if (target.transform.parent != null)
                {
                    target.transform.SetParent(null);
                }

                DontDestroyOnLoad(target.gameObject);
            }
        }

        /// <summary>
        /// Поиск экземпляров компонента на сцене
        /// </summary>
        /// <param name="includeInactive">Включать ли неактивные объекты</param>
        /// <returns>Массив найденных экземпляров</returns>
        private static TMonoBehaviour[] FindSceneInstances(bool includeInactive)
        {
            return UnityEngine.Object.FindObjectsByType<TMonoBehaviour>(
                includeInactive ? FindObjectsInactive.Include : FindObjectsInactive.Exclude,
                FindObjectsSortMode.None);
        }
        #endregion

        #region Fields
        [SerializeField]
        internal bool _isMainInstance;
        [SerializeField]
        internal TSingletonDestroyMode _destroyMode = TSingletonDestroyMode.GameObject;
        [SerializeField]
        internal bool _isDontDestroy = true;
        #endregion

        #region ILotusSingleton properties
        /// <summary>
        /// Статус основного экземпляра
        /// </summary>
        public bool IsMainInstance
        {
            get { return _isMainInstance; }
            set { _isMainInstance = value; }
        }

        /// <summary>
        /// Режим удаления при обнаружении дубликата
        /// </summary>
        public TSingletonDestroyMode DestroyMode
        {
            get { return _destroyMode; }
            set { _destroyMode = value; }
        }

        /// <summary>
        /// Не удалять объект при загрузке новой сцены
        /// </summary>
        public bool IsDontDestroy
        {
            get { return _isDontDestroy; }
            set { _isDontDestroy = value; }
        }
        #endregion

        #region Unity events
        /// <summary>
        /// Инициализация синглтона при пробуждении объекта
        /// </summary>
        protected virtual void Awake()
        {
            if (CheckDuplicate())
            {
                return;
            }

            ApplyDontDestroyIfNeeded((TMonoBehaviour)this);
        }

        /// <summary>
        /// Очистка ссылки при уничтожении экземпляра
        /// </summary>
        protected virtual void OnDestroy()
        {
            if (ReferenceEquals(_instance, this))
            {
                _instance = null;
            }
        }

        /// <summary>
        /// Фиксация завершения работы приложения для предотвращения создания объектов при выходе
        /// </summary>
        protected virtual void OnApplicationQuit()
        {
            _isQuitting = true;
        }
        #endregion
    }
    /**@}*/
}
#endif
