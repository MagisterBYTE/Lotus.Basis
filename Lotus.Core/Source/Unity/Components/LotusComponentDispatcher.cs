#if UNITY_2017_1_OR_NEWER
using System;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.SceneManagement;

namespace Lotus.Core
{
    /**
     * \defgroup CoreUnityComponent Подсистема компонентов Unity
     * \ingroup Core
     * \brief Подсистема компонентов содержит функциональность для работы с компонентами.
     * \details Подсистема компонентов направлена на достижение более эффективной работы с компонентами, в особенности
        эффективного поиска и получения компонентов по различным критериям, кэширования определенных типов компонент,
        упрощения типовых действий с компонентами, а также получения интерфейсов.

        Также подсистема содержит методы расширения для стандартных и пользовательских компонентов.
     * @{
     */
    /// <summary>
    /// Центральный диспетчер компонентов
    /// </summary>
    /// <remarks>
    /// <para>
    /// Центральный диспетчер компонентов обеспечивает более удобный и расширенный функционал для работы с компонентами,
    /// включая эффективный поиск компонентов по различным критериям, кэширование определенных компонентов, получение
    /// интерфейсов.
    /// </para>
    /// <para>
    /// Управляется центральным диспетчером <see cref="LotusSystemDispatcher"/>.
    /// Если центральный диспетчер не используется, то методы нужно вызывать вручную в соответствующих местах.
    /// </para>
    /// </remarks>
    public static class XComponentDispatcher
    {
        #region Fields
        private static Dictionary<Type, List<Component>> _cachedComponents;
        #endregion

        #region Properties
        /// <summary>
        /// Список кэшированных компонентов, сгруппированных по типу
        /// </summary>
        public static Dictionary<Type, List<Component>> CachedComponents
        {
            get
            {
                if (_cachedComponents == null)
                {
                    _cachedComponents = new Dictionary<Type, List<Component>>(100);
                }

                return _cachedComponents;
            }
        }
        #endregion

        #region Dispatcher methods
        /// <summary>
        /// Очистка кэша при перезагрузке домена / Fast Enter Play Mode в Unity 7.0
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            _cachedComponents?.Clear();
        }

        /// <summary>
        /// Перезапуск данных центрального диспетчера компонентов в режиме редактора
        /// </summary>
        public static void OnResetEditor()
        {
            _cachedComponents?.Clear();
        }

        /// <summary>
        /// Первичная инициализация данных центрального диспетчера компонентов
        /// </summary>
        public static void OnInit()
        {
            _cachedComponents?.Clear();
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Удаление компонента
        /// </summary>
        /// <remarks>
        /// Обеспечивается корректное удаление компонента в режиме редактора и в режиме игры
        /// </remarks>
        /// <param name="behaviour">Компонент</param>
        public static void Destroy(Behaviour behaviour)
        {
            if (behaviour == null)
            {
                return;
            }

            if (_cachedComponents != null && _cachedComponents.TryGetValue(behaviour.GetType(), out var list))
            {
                list.Remove(behaviour);
            }

#if UNITY_EDITOR
            if (UnityEditor.EditorApplication.isPlaying)
            {
                behaviour.enabled = false;
                UnityEngine.Object.Destroy(behaviour);
            }
            else
            {
                UnityEngine.Object.DestroyImmediate(behaviour);
            }
#else
            behaviour.enabled = false;
            UnityEngine.Object.Destroy(behaviour);
#endif
        }

        /// <summary>
        /// Кэширование компонентов указанного типа на сцене (включая неактивные)
        /// </summary>
        /// <typeparam name="TComponent">Тип компонента</typeparam>
        public static void SetCachedComponents<TComponent>() where TComponent : Component
        {
            var scripts = UnityEngine.Object.FindObjectsByType<TComponent>(FindObjectsInactive.Include);
            var type = typeof(TComponent);

            if (CachedComponents.TryGetValue(type, out var listComponents))
            {
                listComponents.Clear();
            }
            else
            {
                listComponents = new List<Component>(scripts.Length);
                CachedComponents.Add(type, listComponents);
            }

            for (var i = 0; i < scripts.Length; i++)
            {
                var script = scripts[i];
                if (script != null && script.gameObject.IsValidSceneObject())
                {
                    listComponents.Add(script);
                }
            }
        }

        /// <summary>
        /// Получение списка всех компонент на сцене (включая неактивные)
        /// </summary>
        /// <typeparam name="TComponent">Тип компонента</typeparam>
        /// <returns>Список всех компонентов на сцене</returns>
        public static List<TComponent> GetAll<TComponent>() where TComponent : Component
        {
            var scripts = UnityEngine.Object.FindObjectsByType<TComponent>(FindObjectsInactive.Include);
            var list = new List<TComponent>(scripts.Length);

            for (var i = 0; i < scripts.Length; i++)
            {
                var script = scripts[i];
                if (script != null && script.gameObject.IsValidSceneObject())
                {
                    list.Add(script);
                }
            }

            return list;
        }

        /// <summary>
        /// Получение списка всех компонент во всех загруженных сценах (включая неактивные) с реализацией указанного интерфейса
        /// </summary>
        /// <typeparam name="TInterface">Тип интерфейса</typeparam>
        /// <returns>Список всех компонентов с указанным интерфейсом</returns>
        public static List<TInterface> GetAllOfInterface<TInterface>() where TInterface : class
        {
            var list = new List<TInterface>();
            var sceneCount = SceneManager.sceneCount;

            for (var s = 0; s < sceneCount; s++)
            {
                var scene = SceneManager.GetSceneAt(s);
                if (!scene.isLoaded)
                {
                    continue;
                }

                var rootObjs = scene.GetRootGameObjects();
                for (var i = 0; i < rootObjs.Length; i++)
                {
                    list.AddRange(rootObjs[i].GetComponentsInChildren<TInterface>(true));
                }
            }

            return list;
        }

        /// <summary>
        /// Получение списка всех компонент на сцене, удовлетворяющих условию предиката (включая неактивные)
        /// </summary>
        /// <typeparam name="TComponent">Тип компонента</typeparam>
        /// <param name="match">Предикат</param>
        /// <returns>Список всех компонентов на сцене</returns>
        public static List<TComponent> GetAll<TComponent>(Predicate<TComponent> match) where TComponent : Component
        {
            if (match == null)
            {
                return GetAll<TComponent>();
            }

            var scripts = UnityEngine.Object.FindObjectsByType<TComponent>(FindObjectsInactive.Include);
            var list = new List<TComponent>(scripts.Length);

            for (var i = 0; i < scripts.Length; i++)
            {
                var script = scripts[i];
                if (script != null && script.gameObject.IsValidSceneObject() && match(script))
                {
                    list.Add(script);
                }
            }

            return list;
        }

        /// <summary>
        /// Получение списка всех компонент в указанном списке
        /// </summary>
        /// <typeparam name="TComponent">Тип компонента</typeparam>
        /// <param name="list">Список компонент или игровых объектов</param>
        /// <returns>Список всех компонентов в указанном списке</returns>
        public static List<TComponent> GetAll<TComponent>(IList list) where TComponent : Component
        {
            if (list == null || list.Count == 0)
            {
                return new List<TComponent>();
            }

            var listResult = new List<TComponent>(list.Count);
            var seen = new HashSet<TComponent>();

            for (var i = 0; i < list.Count; i++)
            {
                TComponent comp = null;
                if (list[i] is TComponent directComp)
                {
                    comp = directComp;
                }
                else if (list[i] is GameObject go)
                {
                    comp = go.GetComponent<TComponent>();
                }
                else if (list[i] is Component otherComp)
                {
                    comp = otherComp.GetComponent<TComponent>();
                }

                if (comp != null && seen.Add(comp))
                {
                    listResult.Add(comp);
                }
            }

            return listResult;
        }
        #endregion

        #region Search methods
        /// <summary>
        /// Поиск компонента на сцене (включая неактивные)
        /// </summary>
        /// <typeparam name="TComponent">Тип компонента</typeparam>
        /// <returns>Найденный компонент или null</returns>
        public static TComponent Find<TComponent>() where TComponent : Component
        {
            var found = UnityEngine.Object.FindAnyObjectByType<TComponent>(FindObjectsInactive.Include);
            if (found != null && found.gameObject.IsValidSceneObject())
            {
                return found;
            }

            var scripts = UnityEngine.Object.FindObjectsByType<TComponent>(FindObjectsInactive.Include);
            for (var i = 0; i < scripts.Length; i++)
            {
                var script = scripts[i];
                if (script != null && script.gameObject.IsValidSceneObject())
                {
                    return script;
                }
            }

            return null;
        }

        /// <summary>
        /// Поиск компонента по идентификатору EntityId игрового объекта или самого компонента
        /// </summary>
        /// <typeparam name="TComponent">Тип компонента</typeparam>
        /// <param name="id">Идентификатор игрового объекта или компонента</param>
        /// <returns>Найденный компонент или null</returns>
        public static TComponent Find<TComponent>(EntityId id) where TComponent : Component
        {
            if (id == EntityId.None)
            {
                return null;
            }

            var obj = Resources.EntityIdToObject(id);
            if (obj is TComponent directComponent && directComponent.gameObject.IsValidSceneObject())
            {
                return directComponent;
            }

            if (obj is GameObject go && go.IsValidSceneObject())
            {
                return go.GetComponent<TComponent>();
            }

            return null;
        }

        /// <summary>
        /// Поиск компонента по имени игрового объекта
        /// </summary>
        /// <typeparam name="TComponent">Тип компонента</typeparam>
        /// <param name="name">Имя игрового объекта</param>
        /// <returns>Найденный компонент или null</returns>
        public static TComponent Find<TComponent>(string name) where TComponent : Component
        {
            var goElement = XGameObjectDispatcher.Find(name);
            return goElement != null ? goElement.GetComponent<TComponent>() : null;
        }

        /// <summary>
        /// Поиск компонента по вхождению имени игрового объекта
        /// </summary>
        /// <typeparam name="TComponent">Тип компонента</typeparam>
        /// <param name="name">Часть имени игрового объекта</param>
        /// <returns>Найденный компонент или null</returns>
        public static TComponent FindMatch<TComponent>(string name) where TComponent : Component
        {
            var goElement = XGameObjectDispatcher.FindMatch(name);
            return goElement != null ? goElement.GetComponent<TComponent>() : null;
        }

        /// <summary>
        /// Поиск компонента по имени игрового объекта в указанном списке
        /// </summary>
        /// <typeparam name="TComponent">Тип компонента</typeparam>
        /// <param name="name">Имя игрового объекта</param>
        /// <param name="list">Список компонент или игровых объектов</param>
        /// <returns>Найденный компонент или null</returns>
        public static TComponent FindInList<TComponent>(string name, IList list) where TComponent : Component
        {
            if (list == null || string.IsNullOrEmpty(name))
            {
                return null;
            }

            for (var i = 0; i < list.Count; i++)
            {
                if (list[i] is Component comp)
                {
                    if (comp.gameObject.name == name)
                    {
                        return comp as TComponent ?? comp.GetComponent<TComponent>();
                    }
                }
                else if (list[i] is GameObject go && go.name == name)
                {
                    return go.GetComponent<TComponent>();
                }
            }

            return null;
        }

        /// <summary>
        /// Поиск компонента по идентификатору EntityId игрового объекта в указанном списке
        /// </summary>
        /// <typeparam name="TComponent">Тип компонента</typeparam>
        /// <param name="id">Идентификатор игрового объекта</param>
        /// <param name="list">Список компонент или игровых объектов</param>
        /// <returns>Найденный компонент или null</returns>
        public static TComponent FindInList<TComponent>(EntityId id, IList list) where TComponent : Component
        {
            if (list == null || id == EntityId.None)
            {
                return null;
            }

            for (var i = 0; i < list.Count; i++)
            {
                if (list[i] is Component comp)
                {
                    if (comp.gameObject.GetEntityId() == id)
                    {
                        return comp as TComponent ?? comp.GetComponent<TComponent>();
                    }
                }
                else if (list[i] is GameObject go && go.GetEntityId() == id)
                {
                    return go.GetComponent<TComponent>();
                }
            }

            return null;
        }
        #endregion
    }
    /**@}*/
}
#endif