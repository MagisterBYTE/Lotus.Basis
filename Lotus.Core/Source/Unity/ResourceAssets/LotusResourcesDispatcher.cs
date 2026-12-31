#if UNITY_2017_1_OR_NEWER
using System;
using System.IO;

using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Lotus.Core
{
    /** \addtogroup CoreUnityResource
    *@{*/
    /// <summary>
    /// Центральный диспетчер ресурсов
    /// </summary>
    /// <remarks>
    /// <para>
    /// Центральный диспетчер ресурсов унифицирует работу со всеми доступными ресурсами в Unity. Он обеспечивает
    /// единую технологию для поиска, доступа, загрузки, динамического связывания и сохранения ресурса.
    /// </para>
    /// <para>
    /// Управляется центральным диспетчером <see cref="LotusSystemDispatcher"/>.
    /// Если центральный диспетчер не используется, то методы нужно вызывать вручную в соответствующих местах.
    /// </para>
    /// </remarks>
    public static class XResourcesDispatcher
    {
        #region Dispatcher methods
        /// <summary>
        /// Перезапуск данных центрального диспетчера ресурсов в режиме редактора
        /// </summary>
        public static void OnResetEditor()
        {
        }

        /// <summary>
        /// Первичная инициализация данных центрального диспетчера ресурсов
        /// </summary>
        public static void OnInit()
        {
        }

        /// <summary>
        /// Выгрузка сцены — здесь происходит асинхронная выгрузка неиспользуемых ресурсов
        /// </summary>
        /// <param name="sceneName">Имя сцены</param>
        /// <returns>Асинхронная операция выгрузки ресурсов</returns>
        public static AsyncOperation OnSceneUnload(string sceneName)
        {
            return Resources.UnloadUnusedAssets();
        }
        #endregion

        #region Search methods
        /// <summary>
        /// Поиск ресурса по идентификатору ID
        /// </summary>
        /// <typeparam name="TResource">Тип ресурса</typeparam>
        /// <param name="id">Идентификатор ресурса</param>
        /// <returns>Найденный ресурс или null</returns>
        public static TResource Find<TResource>(EntityId id) where TResource : UnityEngine.Object
        {
            return Find(id, typeof(TResource)) as TResource;
        }

        /// <summary>
        /// Поиск ресурса по идентификатору ID
        /// </summary>
        /// <param name="id">Идентификатор ресурса</param>
        /// <param name="resourceType">Тип ресурса</param>
        /// <returns>Найденный ресурс или null</returns>
        public static UnityEngine.Object Find(EntityId id, Type resourceType)
        {
            if (id == EntityId.None || resourceType == null)
            {
                return null;
            }

            var directObj = Resources.EntityIdToObject(id);
            if (directObj != null && resourceType.IsInstanceOfType(directObj))
            {
                return directObj;
            }

            var resources = Resources.FindObjectsOfTypeAll(resourceType);
            for (var i = 0; i < resources.Length; i++)
            {
                if (resources[i].GetEntityId() == id)
                {
                    return resources[i];
                }
            }

#if UNITY_EDITOR
            var assetPath = AssetDatabase.GetAssetPath(id);
            if (!string.IsNullOrEmpty(assetPath))
            {
                var resource = AssetDatabase.LoadAssetAtPath(assetPath, resourceType);
                if (resource != null)
                {
                    Debug.LogFormat("Resource <{0}> found by ID - loaded from assets", resource.name);
                    return resource;
                }
            }
#endif
            return null;
        }

        /// <summary>
        /// Поиск ресурса по идентификатору ID и имени
        /// </summary>
        /// <typeparam name="TResource">Тип ресурса</typeparam>
        /// <param name="id">Идентификатор ресурса</param>
        /// <param name="name">Имя ресурса</param>
        /// <returns>Найденный ресурс или null</returns>
        public static TResource Find<TResource>(EntityId id, string name) where TResource : UnityEngine.Object
        {
            return Find(id, name, typeof(TResource)) as TResource;
        }

        /// <summary>
        /// Поиск ресурса по идентификатору ID и имени
        /// </summary>
        /// <param name="id">Идентификатор ресурса</param>
        /// <param name="name">Имя ресурса</param>
        /// <param name="resourceType">Тип ресурса</param>
        /// <returns>Найденный ресурс или null</returns>
        public static UnityEngine.Object Find(EntityId id, string name, Type resourceType)
        {
            if (resourceType == null)
            {
                return null;
            }

            if (id != EntityId.None)
            {
                var directObj = Resources.EntityIdToObject(id);
                if (directObj != null && resourceType.IsInstanceOfType(directObj) && directObj.name == name)
                {
                    return directObj;
                }
            }

            if (string.IsNullOrEmpty(name))
            {
                return id != EntityId.None ? Find(id, resourceType) : null;
            }

            var resources = Resources.FindObjectsOfTypeAll(resourceType);
            UnityEngine.Object findFromName = null;
            for (var i = 0; i < resources.Length; i++)
            {
                if (resources[i].name == name)
                {
                    findFromName = resources[i];
                    if (id != EntityId.None && resources[i].GetEntityId() == id)
                    {
                        return resources[i];
                    }
                }
            }

            if (findFromName != null)
            {
                return findFromName;
            }

#if UNITY_EDITOR
            if (id != EntityId.None)
            {
                var assetPath = AssetDatabase.GetAssetPath(id);
                if (!string.IsNullOrEmpty(assetPath))
                {
                    var resource = AssetDatabase.LoadAssetAtPath(assetPath, resourceType);
                    if (resource != null && resource.name == name)
                    {
                        Debug.LogFormat("Resource <{0}> found by ID/NAME - loaded from assets", resource.name);
                        return resource;
                    }
                }
            }

            return FindInAssetDatabase(name, resourceType, exactMatch: true);
#else
            return null;
#endif
        }

        /// <summary>
        /// Поиск ресурса по имени
        /// </summary>
        /// <typeparam name="TResource">Тип ресурса</typeparam>
        /// <param name="name">Имя ресурса</param>
        /// <returns>Найденный ресурс или null</returns>
        public static TResource Find<TResource>(string name) where TResource : UnityEngine.Object
        {
            return Find(name, typeof(TResource)) as TResource;
        }

        /// <summary>
        /// Поиск ресурса по имени
        /// </summary>
        /// <param name="name">Имя ресурса</param>
        /// <param name="resourceType">Тип ресурса</param>
        /// <returns>Найденный ресурс или null</returns>
        public static UnityEngine.Object Find(string name, Type resourceType)
        {
            if (string.IsNullOrEmpty(name) || resourceType == null)
            {
                return null;
            }

            var resources = Resources.FindObjectsOfTypeAll(resourceType);
            for (var i = 0; i < resources.Length; i++)
            {
                if (resources[i].name == name)
                {
                    return resources[i];
                }
            }

#if UNITY_EDITOR
            return FindInAssetDatabase(name, resourceType, exactMatch: true);
#else
            return null;
#endif
        }

        /// <summary>
        /// Поиск ресурса по вхождению имени
        /// </summary>
        /// <typeparam name="TResource">Тип ресурса</typeparam>
        /// <param name="name">Часть имени ресурса</param>
        /// <param name="comparison">Режим сравнения строк</param>
        /// <returns>Найденный ресурс или null</returns>
        public static TResource FindMatch<TResource>(string name, StringComparison comparison = StringComparison.OrdinalIgnoreCase)
            where TResource : UnityEngine.Object
        {
            if (string.IsNullOrEmpty(name))
            {
                return null;
            }

            var resources = Resources.FindObjectsOfTypeAll<TResource>();
            for (var i = 0; i < resources.Length; i++)
            {
                if (resources[i].name.Contains(name, comparison))
                {
                    return resources[i];
                }
            }

#if UNITY_EDITOR
            return FindInAssetDatabase(name, typeof(TResource), exactMatch: false, comparison) as TResource;
#else
            return null;
#endif
        }
        #endregion

        #region Private methods
#if UNITY_EDITOR
        /// <summary>
        /// Поиск ресурса в Asset Database
        /// </summary>
        /// <param name="name">Имя ресурса</param>
        /// <param name="resourceType">Тип ресурса</param>
        /// <param name="exactMatch">Статус точного совпадения имени</param>
        /// <param name="comparison">Режим сравнения строк</param>
        /// <returns>Найденный ресурс или null</returns>
        private static UnityEngine.Object FindInAssetDatabase(
            string name,
            Type resourceType,
            bool exactMatch,
            StringComparison comparison = StringComparison.Ordinal)
        {
            var guids = AssetDatabase.FindAssets($"{name} t:{resourceType.Name}");
            for (var i = 0; i < guids.Length; i++)
            {
                var path = AssetDatabase.GUIDToAssetPath(guids[i]);
                var resource = AssetDatabase.LoadAssetAtPath(path, resourceType);
                if (resource == null)
                {
                    continue;
                }

                var isMatch = exactMatch
                    ? string.Equals(resource.name, name, comparison)
                    : resource.name.Contains(name, comparison);

                if (isMatch)
                {
                    Debug.LogFormat("Resource <{0}> found by NAME - loaded from assets", resource.name);
                    return resource;
                }
            }

            return null;
        }
#endif
        #endregion
    }
    /**@}*/
}
#endif
