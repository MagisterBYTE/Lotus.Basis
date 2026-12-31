#if UNITY_2017_1_OR_NEWER
using System;
using System.Collections.Generic;
using System.Text;

using UnityEngine;

namespace Lotus.Core
{
    /** \addtogroup CoreUnityGameObject
    *@{*/
    /// <summary>
    /// Статический класс реализующий методы расширений игрового объекта Unity
    /// </summary>
    public static class XGameObjectExtension
    {
        #region Main methods
        /// <summary>
        /// Проверка, является ли игровой объект префабом-ассетом или частью открытого Prefab Stage
        /// </summary>
        /// <param name="this">Игровой объект</param>
        /// <returns>Статус префаба игрового объекта</returns>
        public static bool IsPrefab(this GameObject @this)
        {
            if (@this == null)
            {
                return false;
            }

            if (!@this.scene.IsValid())
            {
                return true;
            }

#if UNITY_EDITOR
            var prefabStage = UnityEditor.SceneManagement.PrefabStageUtility.GetCurrentPrefabStage();
            if (prefabStage != null && prefabStage.IsPartOfPrefabContents(@this))
            {
                return true;
            }
#endif
            return false;
        }

        /// <summary>
        /// Проверка, является ли игровой объект валидным объектом сцены (не скрытым и не префабом)
        /// </summary>
        /// <param name="this">Игровой объект</param>
        /// <returns>Статус валидности объекта сцены</returns>
        public static bool IsValidSceneObject(this GameObject @this)
        {
            if (@this == null)
            {
                return false;
            }

            if ((@this.hideFlags & (HideFlags.NotEditable | HideFlags.HideAndDontSave)) != 0)
            {
                return false;
            }

            return !@this.IsPrefab();
        }

        /// <summary>
        /// Получение полного пути игрового объекта в иерархии сцены
        /// </summary>
        /// <param name="this">Игровой объект</param>
        /// <returns>Полный путь в формате "Root/Child/Target"</returns>
        public static string GetPathScene(this GameObject @this)
        {
            if (@this == null)
            {
                return string.Empty;
            }

            var current = @this.transform;
            if (current.parent == null)
            {
                return current.name;
            }

            var path = new StringBuilder(64);
            path.Append(current.name);

            while (current.parent != null)
            {
                current = current.parent;
                path.Insert(0, '/');
                path.Insert(0, current.name);
            }

            return path.ToString();
        }

        /// <summary>
        /// Получение полного пути игрового объекта в иерархии сцены с ведущим слешем
        /// </summary>
        /// <param name="this">Игровой объект</param>
        /// <returns>Полный путь в формате "/Root/Child/Target"</returns>
        public static string GetFullPathScene(this GameObject @this)
        {
            if (@this == null)
            {
                return string.Empty;
            }

            return "/" + @this.GetPathScene();
        }

        /// <summary>
        /// Гарантированное получение или добавление компонента на игровой объект
        /// </summary>
        /// <param name="this">Игровой объект</param>
        /// <param name="typeComponent">Тип компонента</param>
        /// <returns>Добавленный или существующий компонент</returns>
        public static Component EnsureComponent(this GameObject @this, Type typeComponent)
        {
            if (@this == null || typeComponent == null)
            {
                return null;
            }

            if (!@this.TryGetComponent(typeComponent, out var component))
            {
                component = @this.AddComponent(typeComponent);
            }

            return component;
        }

        /// <summary>
        /// Гарантированное получение или добавление компонента на игровой объект
        /// </summary>
        /// <typeparam name="TComponent">Тип компонента</typeparam>
        /// <param name="this">Игровой объект</param>
        /// <returns>Добавленный или существующий компонент</returns>
        public static TComponent EnsureComponent<TComponent>(this GameObject @this) where TComponent : Component
        {
            if (@this == null)
            {
                return null;
            }

            if (!@this.TryGetComponent<TComponent>(out var component))
            {
                component = @this.AddComponent<TComponent>();
            }

            return component;
        }
        #endregion

        #region Search methods
        /// <summary>
        /// Поиск дочернего игрового объекта по имени (на первом уровне или рекурсивно по всей иерархии)
        /// </summary>
        /// <param name="this">Игровой объект</param>
        /// <param name="childName">Имя дочернего игрового объекта</param>
        /// <param name="recursive">Искать рекурсивно во всех вложенных дочерних объектах</param>
        /// <returns>Найденный игровой объект или null</returns>
        public static GameObject FindInChildren(this GameObject @this, string childName, bool recursive = false)
        {
            if (@this == null || string.IsNullOrEmpty(childName))
            {
                return null;
            }

            var rootTransform = @this.transform;
            var childCount = rootTransform.childCount;

            for (var i = 0; i < childCount; i++)
            {
                var child = rootTransform.GetChild(i);
                if (child.name == childName)
                {
                    return child.gameObject;
                }
            }

            if (!recursive)
            {
                return null;
            }

            var stack = new Stack<Transform>(childCount);
            for (var i = childCount - 1; i >= 0; i--)
            {
                var child = rootTransform.GetChild(i);
                if (child.childCount > 0)
                {
                    stack.Push(child);
                }
            }

            while (stack.Count > 0)
            {
                var current = stack.Pop();
                var count = current.childCount;
                for (var i = 0; i < count; i++)
                {
                    var child = current.GetChild(i);
                    if (child.name == childName)
                    {
                        return child.gameObject;
                    }

                    if (child.childCount > 0)
                    {
                        stack.Push(child);
                    }
                }
            }

            return null;
        }
        #endregion
    }
    /**@}*/
}
#endif
