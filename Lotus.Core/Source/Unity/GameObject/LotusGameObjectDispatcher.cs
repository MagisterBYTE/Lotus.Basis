#if UNITY_2017_1_OR_NEWER
using System;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;

namespace Lotus.Core
{
    /** \addtogroup CoreUnityGameObject
    *@{*/
    /// <summary>
    /// Центральный диспетчер игровых объектов
    /// </summary>
    /// <remarks>
    /// <para>
    /// Центральный диспетчер игровых объектов обеспечивает унифицированный поиск и предоставление всех доступных
    /// игровых объектов, включая неактивные объекты, которые находятся на сцене.
    /// </para>
    /// <para>
    /// Управляется центральным диспетчером <see cref="LotusSystemDispatcher"/>.
    /// Если центральный диспетчер не используется, то методы нужно вызывать вручную в соответствующих местах.
    /// </para>
    /// </remarks>
    public static class XGameObjectDispatcher
    {
        #region Fields
        private static Dictionary<string, List<GameObject>> _cachedGameObjects;
        #endregion

        #region Properties
        /// <summary>
        /// Список кэшированных игровых объектов на сцене, сгруппированных по тегу
        /// </summary>
        public static Dictionary<string, List<GameObject>> CachedGameObjects
        {
            get
            {
                if (_cachedGameObjects == null)
                {
                    _cachedGameObjects = new Dictionary<string, List<GameObject>>(100);
                }

                return _cachedGameObjects;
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
            _cachedGameObjects?.Clear();
        }

        /// <summary>
        /// Перезапуск данных центрального диспетчера игровых объектов в режиме редактора
        /// </summary>
        public static void OnResetEditor()
        {
            _cachedGameObjects?.Clear();
            XComponentDispatcher.OnResetEditor();
        }

        /// <summary>
        /// Первичная инициализация центрального диспетчера игровых объектов
        /// </summary>
        public static void OnInit()
        {
            UpdateCached();
            XComponentDispatcher.OnInit();
        }

        /// <summary>
        /// Добавление игрового объекта в кэш текущей сцены
        /// </summary>
        /// <param name="go">Игровой объект</param>
        public static void OnGameObjectAdded(GameObject go)
        {
            if (!go.IsValidSceneObject())
            {
                return;
            }

            if (CachedGameObjects.TryGetValue(go.tag, out var list))
            {
                if (!list.Contains(go))
                {
                    list.Add(go);
                }
            }
            else
            {
                CachedGameObjects.Add(go.tag, new List<GameObject> { go });
            }
        }

        /// <summary>
        /// Удаление игрового объекта из кэша текущей сцены
        /// </summary>
        /// <param name="go">Игровой объект</param>
        public static void OnGameObjectRemoved(GameObject go)
        {
            if (go == null || _cachedGameObjects == null)
            {
                return;
            }

            if (_cachedGameObjects.TryGetValue(go.tag, out var list))
            {
                list.Remove(go);
            }
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Уничтожение игрового объекта
        /// </summary>
        /// <remarks>
        /// Обеспечивается корректное удаление игрового объекта в режиме редактора и в режиме игры
        /// </remarks>
        /// <param name="go">Игровой объект</param>
        public static void Destroy(GameObject go)
        {
            if (go == null)
            {
                return;
            }

            OnGameObjectRemoved(go);

#if UNITY_EDITOR
            if (UnityEditor.EditorApplication.isPlaying)
            {
                UnityEngine.Object.Destroy(go);
            }
            else
            {
                UnityEngine.Object.DestroyImmediate(go);
            }
#else
            UnityEngine.Object.Destroy(go);
#endif
        }

        /// <summary>
        /// Построение иерархии объектов по указанному списку данных для хранения иерархической связи
        /// </summary>
        /// <param name="hierarchy">Список объектов</param>
        public static void BuildHierarchy(List<TGameObjectHierarchy> hierarchy)
        {
            if (hierarchy == null || hierarchy.Count == 0)
            {
                return;
            }

            var byId = new Dictionary<EntityId, int>(hierarchy.Count);
            for (var i = 0; i < hierarchy.Count; i++)
            {
                byId[hierarchy[i].Id] = i;
            }

            for (var i = 0; i < hierarchy.Count; i++)
            {
                var parentId = hierarchy[i].ParentId;
                if (parentId == EntityId.None)
                {
                    continue;
                }

                if (!byId.TryGetValue(parentId, out var parentIndex))
                {
                    continue;
                }

                var child = hierarchy[i].Object;
                var parent = hierarchy[parentIndex].Object;
                if (child != null && parent != null)
                {
                    child.SetParent(parent, false);
                }
            }
        }

        /// <summary>
        /// Обновление данных о кэшированных игровых объектах на сцене
        /// </summary>
        public static void UpdateCached()
        {
            CachedGameObjects.Clear();
            var gameObjects = UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include);
            for (var i = 0; i < gameObjects.Length; i++)
            {
                var go = gameObjects[i];
                if (!go.IsValidSceneObject())
                {
                    continue;
                }

                if (CachedGameObjects.TryGetValue(go.tag, out var list))
                {
                    list.Add(go);
                }
                else
                {
                    CachedGameObjects.Add(go.tag, new List<GameObject> { go });
                }
            }
        }
        #endregion

        #region Search methods
        /// <summary>
        /// Поиск игрового объекта по идентификатору EntityId за O(1)
        /// </summary>
        /// <param name="id">Идентификатор игрового объекта</param>
        /// <returns>Найденный игровой объект или null</returns>
        public static GameObject Find(EntityId id)
        {
            if (id == EntityId.None)
            {
                return null;
            }

            var gameObject = Resources.EntityIdToObject(id) as GameObject;
            if (gameObject != null && gameObject.IsValidSceneObject())
            {
                return gameObject;
            }

            return null;
        }

        /// <summary>
        /// Поиск игрового объекта по идентификатору EntityId и его имени
        /// </summary>
        /// <param name="id">Идентификатор игрового объекта</param>
        /// <param name="name">Имя игрового объекта</param>
        /// <returns>Найденный игровой объект или null</returns>
        public static GameObject Find(EntityId id, string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return null;
            }

            var gameObject = Find(id);
            if (gameObject != null && gameObject.name == name)
            {
                return gameObject;
            }

            return null;
        }

        /// <summary>
        /// Поиск игрового объекта по имени или иерархическому пути (включая неактивные)
        /// </summary>
        /// <remarks>
        /// Поддерживает как поиск по имени ("Player"), так и по пути ("Root/Child" или "/Root/Child").
        /// </remarks>
        /// <param name="name">Имя или путь игрового объекта</param>
        /// <returns>Найденный игровой объект или null</returns>
        public static GameObject Find(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return null;
            }

            var gameObject = GameObject.Find(name);
            if (gameObject != null)
            {
                return gameObject;
            }

            var isPath = name.IndexOf('/') >= 0;
            var normalizedPath = isPath && name[0] == '/' ? name.Substring(1) : name;

            foreach (var list in CachedGameObjects.Values)
            {
                for (var i = 0; i < list.Count; i++)
                {
                    var go = list[i];
                    if (!go.IsValidSceneObject())
                    {
                        continue;
                    }

                    if (isPath)
                    {
                        if (go.GetPathScene() == normalizedPath)
                        {
                            return go;
                        }
                    }
                    else if (go.name == name)
                    {
                        return go;
                    }
                }
            }

            var sceneObjects = UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include);
            for (var i = 0; i < sceneObjects.Length; i++)
            {
                var go = sceneObjects[i];
                if (!go.IsValidSceneObject())
                {
                    continue;
                }

                if (isPath)
                {
                    if (go.GetPathScene() == normalizedPath)
                    {
                        return go;
                    }
                }
                else if (go.name == name)
                {
                    return go;
                }
            }

            return null;
        }

        /// <summary>
        /// Поиск игрового объекта по имени и тегу
        /// </summary>
        /// <param name="name">Имя игрового объекта</param>
        /// <param name="tag">Тег игрового объекта</param>
        /// <returns>Найденный игровой объект или null</returns>
        public static GameObject Find(string name, string tag)
        {
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(tag))
            {
                return null;
            }

            if (CachedGameObjects.TryGetValue(tag, out var listTag))
            {
                for (var i = 0; i < listTag.Count; i++)
                {
                    var go = listTag[i];
                    if (!go.IsValidSceneObject())
                    {
                        continue;
                    }

                    if (go.name == name)
                    {
                        return go;
                    }
                }
            }

            var sceneObjects = UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include);
            for (var i = 0; i < sceneObjects.Length; i++)
            {
                var go = sceneObjects[i];
                if (go.IsValidSceneObject() && go.name == name && go.CompareTag(tag))
                {
                    return go;
                }
            }

            return null;
        }

        /// <summary>
        /// Поиск игрового объекта по пути, имени и тегу
        /// </summary>
        /// <param name="path">Путь игрового объекта</param>
        /// <param name="name">Имя игрового объекта</param>
        /// <param name="tag">Тег игрового объекта</param>
        /// <returns>Найденный игровой объект или null</returns>
        public static GameObject Find(string path, string name, string tag)
        {
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(tag))
            {
                return null;
            }

            var normalizedPath = !string.IsNullOrEmpty(path) && path[0] == '/' ? path.Substring(1) : path;

            if (CachedGameObjects.TryGetValue(tag, out var listTag))
            {
                for (var i = 0; i < listTag.Count; i++)
                {
                    var go = listTag[i];
                    if (!go.IsValidSceneObject())
                    {
                        continue;
                    }

                    if (go.name == name && go.GetPathScene() == normalizedPath)
                    {
                        return go;
                    }
                }
            }

            var sceneObjects = UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include);
            for (var i = 0; i < sceneObjects.Length; i++)
            {
                var go = sceneObjects[i];
                if (go.IsValidSceneObject() && go.name == name && go.CompareTag(tag) && go.GetPathScene() == normalizedPath)
                {
                    return go;
                }
            }

            return null;
        }

        /// <summary>
        /// Поиск игрового объекта по идентификатору EntityId, пути, имени и тегу
        /// </summary>
        /// <param name="id">Идентификатор игрового объекта</param>
        /// <param name="path">Путь игрового объекта</param>
        /// <param name="name">Имя игрового объекта</param>
        /// <param name="tag">Тег игрового объекта</param>
        /// <returns>Найденный игровой объект или null</returns>
        public static GameObject Find(EntityId id, string path, string name, string tag)
        {
            var byId = Find(id);
            if (byId != null && byId.name == name)
            {
                return byId;
            }

            return Find(path, name, tag);
        }

        /// <summary>
        /// Поиск игрового объекта по вхождению имени
        /// </summary>
        /// <param name="name">Часть имени игрового объекта</param>
        /// <returns>Найденный игровой объект или null</returns>
        public static GameObject FindMatch(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return null;
            }

            foreach (var list in CachedGameObjects.Values)
            {
                for (var i = 0; i < list.Count; i++)
                {
                    var go = list[i];
                    if (!go.IsValidSceneObject())
                    {
                        continue;
                    }

                    if (go.name.IndexOf(name, StringComparison.Ordinal) >= 0)
                    {
                        return go;
                    }
                }
            }

            var sceneObjects = UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include);
            for (var i = 0; i < sceneObjects.Length; i++)
            {
                var go = sceneObjects[i];
                if (go.IsValidSceneObject() && go.name.IndexOf(name, StringComparison.Ordinal) >= 0)
                {
                    return go;
                }
            }

            return null;
        }

        /// <summary>
        /// Поиск игрового объекта по идентификатору EntityId в указанном списке
        /// </summary>
        /// <param name="id">Идентификатор игрового объекта</param>
        /// <param name="list">Список игровых объектов</param>
        /// <returns>Найденный игровой объект или null</returns>
        public static GameObject FindInList(EntityId id, IList list)
        {
            if (list == null || id == EntityId.None)
            {
                return null;
            }

            for (var i = 0; i < list.Count; i++)
            {
                if (list[i] is GameObject go && go.GetEntityId() == id)
                {
                    return go;
                }
            }

            return null;
        }

        /// <summary>
        /// Поиск игрового объекта по имени в указанном списке
        /// </summary>
        /// <param name="name">Имя игрового объекта</param>
        /// <param name="list">Список игровых объектов</param>
        /// <returns>Найденный игровой объект или null</returns>
        public static GameObject FindInList(string name, IList list)
        {
            if (list == null || string.IsNullOrEmpty(name))
            {
                return null;
            }

            for (var i = 0; i < list.Count; i++)
            {
                if (list[i] is GameObject go && go.name == name)
                {
                    return go;
                }
            }

            return null;
        }

        /// <summary>
        /// Поиск игрового объекта по вхождению имени в указанном списке
        /// </summary>
        /// <param name="name">Часть имени игрового объекта</param>
        /// <param name="list">Список игровых объектов</param>
        /// <returns>Найденный игровой объект или null</returns>
        public static GameObject FindInListMatch(string name, IList list)
        {
            if (list == null || string.IsNullOrEmpty(name))
            {
                return null;
            }

            for (var i = 0; i < list.Count; i++)
            {
                if (list[i] is GameObject go && go.name.IndexOf(name, StringComparison.Ordinal) >= 0)
                {
                    return go;
                }
            }

            return null;
        }
        #endregion
    }
    /**@}*/
}
#endif