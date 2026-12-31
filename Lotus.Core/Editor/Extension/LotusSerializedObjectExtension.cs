#if UNITY_EDITOR
using System;

using Lotus.Core;

using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Lotus.Editor
{
    /** \addtogroup CoreUnityEditor
    *@{*/
    /// <summary>
    /// Статический класс, реализующий методы расширения класса <see cref="SerializedObject"/>
    /// </summary>
    /// <remarks>
    /// Только для режима редактора Unity
    /// </remarks>
    public static class XSerializedObjectExtension
    {
        #region Main methods
        /// <summary>
        /// Сохранение сериализуемого объекта
        /// </summary>
        /// <remarks>
        /// Помечает объект и сцену (или Prefab Stage) как изменённые для возможности сохранить данные на диск
        /// </remarks>
        /// <param name="serializedObject">Сериализуемый объект</param>
        public static void Save(this SerializedObject serializedObject)
        {
            if (serializedObject == null)
            {
                return;
            }

            var targetObjects = serializedObject.targetObjects;
            if (targetObjects != null && targetObjects.Length > 0)
            {
                for (var i = 0; i < targetObjects.Length; i++)
                {
                    if (targetObjects[i] != null)
                    {
                        MarkTargetDirty(targetObjects[i]);
                    }
                }

                return;
            }

            if (serializedObject.targetObject != null)
            {
                MarkTargetDirty(serializedObject.targetObject);
            }
        }

        /// <summary>
        /// Получение значения указанного члена данных
        /// </summary>
        /// <typeparam name="TValue">Тип значения</typeparam>
        /// <param name="serializedObject">Сериализуемый объект</param>
        /// <param name="memberName">Имя члена данных</param>
        /// <param name="memberType">Тип члена объекта для атрибутов поддержки инспектора свойств</param>
        /// <returns>Значение члена данных</returns>
        public static TValue GetValueFromMember<TValue>(this SerializedObject serializedObject, string memberName,
            TInspectorMemberType memberType)
        {
            if (serializedObject == null || serializedObject.targetObject == null)
            {
                return default;
            }

            object instance = serializedObject.targetObject;
            object result = null;

            switch (memberType)
            {
                case TInspectorMemberType.Field:
                    result = XReflection.GetFieldValue(instance, memberName);
                    break;
                case TInspectorMemberType.Property:
                    result = XReflection.GetPropertyValue(instance, memberName);
                    break;
                case TInspectorMemberType.Method:
                    result = XReflection.InvokeMethod(instance, memberName);
                    break;
            }

            if (result is TValue value)
            {
                return value;
            }

            Debug.LogErrorFormat("Could not cast type {0} to the correct type for data member {1}",
                typeof(TValue).Name, memberName);
            return default;
        }
        #endregion

        #region Editor prefs methods
        /// <summary>
        /// Получение идентификатора текущей сессии редактора, привязанного к конкретному объекту (<see cref="EntityId"/>)
        /// </summary>
        /// <param name="obj">Сериализуемый объект</param>
        /// <returns>Уникальное имя в рамках текущей сессии</returns>
        public static string GetHashNameInstance(this SerializedObject obj)
        {
            if (obj == null || obj.targetObject == null)
            {
                return string.Empty;
            }

            return obj.targetObject.GetEntityId().ToString();
        }

        /// <summary>
        /// Получение стабильного глобального идентификатора объекта (<see cref="GlobalObjectId"/>), сохраняющегося между перезапусками редактора
        /// </summary>
        /// <param name="obj">Сериализуемый объект</param>
        /// <returns>Стабильный строковый идентификатор объекта</returns>
        public static string GetGlobalHashName(this SerializedObject obj)
        {
            if (obj == null || obj.targetObject == null)
            {
                return string.Empty;
            }

            return GlobalObjectId.GetGlobalObjectIdSlow(obj.targetObject).ToString();
        }

        /// <summary>
        /// Сохранение булева значения в <see cref="EditorPrefs"/> для конкретного экземпляра объекта
        /// </summary>
        /// <param name="obj">Сериализуемый объект</param>
        /// <param name="prefix">Префикс имени</param>
        /// <param name="value">Значение</param>
        public static void SaveBoolEditor(this SerializedObject obj, string prefix, bool value)
        {
            var key = obj.GetHashNameInstance();
            if (!string.IsNullOrEmpty(key))
            {
                EditorPrefs.SetBool(key + prefix, value);
            }
        }

        /// <summary>
        /// Загрузка булева значения из <see cref="EditorPrefs"/> для конкретного экземпляра объекта
        /// </summary>
        /// <param name="obj">Сериализуемый объект</param>
        /// <param name="prefix">Префикс имени</param>
        /// <param name="defaultValue">Значение по умолчанию</param>
        /// <returns>Значение</returns>
        public static bool LoadEditorBool(this SerializedObject obj, string prefix, bool defaultValue = true)
        {
            var key = obj.GetHashNameInstance();
            if (string.IsNullOrEmpty(key))
            {
                return defaultValue;
            }

            return EditorPrefs.GetBool(key + prefix, defaultValue);
        }
        #endregion

        #region Private methods
        /// <summary>
        /// Помечает объект как изменённый
        /// </summary>
        /// <param name="target">Объект для помечания</param>
        private static void MarkTargetDirty(UnityEngine.Object target)
        {
            EditorUtility.SetDirty(target);

            if (EditorApplication.isPlaying || EditorUtility.IsPersistent(target))
            {
                return;
            }

            var gameObject = target switch
            {
                Component component => component.gameObject,
                GameObject go => go,
                _ => null
            };

            if (gameObject == null)
            {
                return;
            }

            var prefabStage = PrefabStageUtility.GetPrefabStage(gameObject);
            if (prefabStage != null)
            {
                EditorSceneManager.MarkSceneDirty(prefabStage.scene);
                return;
            }

            var scene = gameObject.scene;
            if (scene.IsValid())
            {
                EditorSceneManager.MarkSceneDirty(scene);
            }
        }
        #endregion
    }
    /**@}*/
}
#endif
