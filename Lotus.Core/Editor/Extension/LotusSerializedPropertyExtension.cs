#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

using Lotus.Core;

using UnityEditor;
using UnityEditor.SceneManagement;

using UnityEngine;
namespace Lotus.Editor
{
    /** \addtogroup CoreUnityEditor
    *@{*/
    /// <summary>
    /// Статический класс реализующий методы расширения класса SerializedProperty
    /// </summary>
    /// <remarks>
    /// Только для режима редактора Unity
    /// </remarks>
    public static class XSerializedPropertyExtension
    {
        #region Constants
        /// <summary>
        /// Имя внутреннего массива для всех типов коллекций системы Lotus
        /// </summary>
        public const string NAME_LOTUS_ARRAY = nameof(ListArray<int>._arrayOfItems);

        /// <summary>
        /// Имя суффикса массива
        /// </summary>
        public const string NAME_SUFFIX_ARRAY = ".Array.data[";
        #endregion

        #region Main methods
        /// <summary>
        /// Проверка на свойство скрипта
        /// </summary>
        /// <param name="property">Сериализируемое свойство</param>
        /// <returns>Статус скрипта</returns>
        public static bool IsScript(this SerializedProperty property)
        {
            if (property == null)
            {
                return false;
            }

            return property.name.Equals("m_Script", StringComparison.Ordinal) &&
                   property.type.Equals("PPtr<MonoScript>", StringComparison.Ordinal) &&
                   property.propertyType == SerializedPropertyType.ObjectReference &&
                   property.propertyPath.Equals("m_Script", StringComparison.Ordinal);
        }

        /// <summary>
        /// Проверка на свойство первого/корневого уровня
        /// </summary>
        /// <remarks>
        /// Первый/корневой уровень означает, что свойство объявлено непосредственно в компоненте
        /// </remarks>
        /// <param name="property">Сериализируемое свойство</param>
        /// <returns>Статус свойства первого/корневого уровня</returns>
        public static bool IsRoot(this SerializedProperty property)
        {
            if (property == null || string.IsNullOrEmpty(property.propertyPath))
            {
                return false;
            }

            return property.propertyPath.IndexOf('.') == -1;
        }

        /// <summary>
        /// Получение объекта, которому принадлежит указанное сериализуемое свойство
        /// </summary>
        /// <param name="property">Сериализируемое свойство</param>
        /// <returns>Объект</returns>
        public static object GetInstance(this SerializedProperty property)
        {
            return property?.serializedObject?.targetObject;
        }

        /// <summary>
        /// Получение поля данных, которое формирует указанное сериализуемое свойство
        /// </summary>
        /// <param name="property">Сериализируемое свойство</param>
        /// <returns>Поле данных свойства</returns>
        public static FieldInfo GetFieldInfo(this SerializedProperty property)
        {
            if (property == null || property.serializedObject == null)
            {
                return null;
            }

            object instance = property.serializedObject.targetObject;
            if (instance == null)
            {
                return null;
            }

            FieldInfo fieldInfo = null;

            if (property.IsRoot())
            {
                fieldInfo = XReflection.GetField(instance, property.propertyPath);
            }
            else
            {
                var path = property.propertyPath.Replace(NAME_SUFFIX_ARRAY, "[");
                var elements = path.Split('.');

                for (var i = 0; i < elements.Length; i++)
                {
                    if (instance == null)
                    {
                        break;
                    }

                    var element = elements[i];
                    if (element.Contains("["))
                    {
                        var elementName = element.Substring(0, element.IndexOf('['));
                        var index = element.ExtractNumberLast();
                        instance = XReflection.GetFieldValue(instance, elementName, index, out fieldInfo);
                    }
                    else
                    {
                        instance = XReflection.GetFieldValue(instance, element, out fieldInfo);
                    }
                }
            }

            return fieldInfo;
        }

        /// <summary>
        /// Получение строкового значения сериализуемого свойства
        /// </summary>
        /// <param name="property">Сериализируемое свойство</param>
        /// <returns>Строковое значение</returns>
        public static string AsString(this SerializedProperty property)
        {
            if (property == null)
            {
                return string.Empty;
            }

            var result = string.Empty;
            switch (property.propertyType)
            {
                case SerializedPropertyType.Generic:
                case SerializedPropertyType.FixedBufferSize:
                    break;

                case SerializedPropertyType.Integer:
                    result = property.type == "long" ? property.longValue.ToString() : property.intValue.ToString();
                    break;

                case SerializedPropertyType.Boolean:
                    result = property.boolValue.ToString();
                    break;

                case SerializedPropertyType.Float:
                    result = property.type == "double" ? property.doubleValue.ToString() : property.floatValue.ToString();
                    break;

                case SerializedPropertyType.String:
                case SerializedPropertyType.Character:
                    result = property.stringValue;
                    break;

                case SerializedPropertyType.Color:
                    result = property.colorValue.ToString();
                    break;

                case SerializedPropertyType.ObjectReference:
                case SerializedPropertyType.ExposedReference:
                    if (property.objectReferenceValue != null)
                    {
                        result = property.objectReferenceValue.name;
                    }
                    break;

                case SerializedPropertyType.LayerMask:
                    result = LayerMask.LayerToName(property.intValue);
                    break;

                case SerializedPropertyType.RenderingLayerMask:
                    result = property.uintValue.ToString();
                    break;

                case SerializedPropertyType.Enum:
                    var index = property.enumValueIndex;
                    if (index >= 0 && index < property.enumDisplayNames.Length)
                    {
                        result = property.enumDisplayNames[index];
                    }
                    else
                    {
                        result = property.enumValueFlag.ToString();
                    }
                    break;

                case SerializedPropertyType.Vector2:
                    result = property.vector2Value.ToString();
                    break;

                case SerializedPropertyType.Vector3:
                    result = property.vector3Value.ToString();
                    break;

                case SerializedPropertyType.Vector4:
                    result = property.vector4Value.ToString();
                    break;

                case SerializedPropertyType.Rect:
                    result = property.rectValue.ToString();
                    break;

                case SerializedPropertyType.ArraySize:
                    result = property.arraySize.ToString();
                    break;

                case SerializedPropertyType.AnimationCurve:
                    result = property.animationCurveValue != null ? property.animationCurveValue.ToString() : string.Empty;
                    break;

                case SerializedPropertyType.Bounds:
                    result = property.boundsValue.ToString();
                    break;

                case SerializedPropertyType.Gradient:
                    result = property.gradientValue != null ? property.gradientValue.ToString() : string.Empty;
                    break;

                case SerializedPropertyType.Quaternion:
                    result = property.quaternionValue.ToString();
                    break;

                case SerializedPropertyType.Vector2Int:
                    result = property.vector2IntValue.ToString();
                    break;

                case SerializedPropertyType.Vector3Int:
                    result = property.vector3IntValue.ToString();
                    break;

                case SerializedPropertyType.RectInt:
                    result = property.rectIntValue.ToString();
                    break;

                case SerializedPropertyType.BoundsInt:
                    result = property.boundsIntValue.ToString();
                    break;

                case SerializedPropertyType.Hash128:
                    result = property.hash128Value.ToString();
                    break;

                case SerializedPropertyType.ManagedReference:
                    result = property.managedReferenceFullTypename;
                    break;
            }

            return result;
        }

        /// <summary>
        /// Получение списка дочерних свойств
        /// </summary>
        /// <param name="property">Сериализируемое свойство</param>
        /// <returns>Список дочерних свойств</returns>
        public static List<SerializedProperty> GetChildrenProperties(this SerializedProperty property)
        {
            var result = new List<SerializedProperty>();
            if (property == null)
            {
                return result;
            }
            var prop = property.Copy();
            var depth = prop.depth;
            var enter = true;
            while (prop.NextVisible(enter) && prop.depth > depth)
            {
                result.Add(prop.Copy());
                enter = false;
            }
            return result;
        }

        /// <summary>
        /// Сохранение сериализуемого свойства с поддержкой мультивыделения, сцен, Prefab Stage и ассетов
        /// </summary>
        /// <param name="property">Сериализируемое свойство</param>
        public static void Save(this SerializedProperty property)
        {
            if (property?.serializedObject == null)
            {
                return;
            }
            var targets = property.serializedObject.targetObjects;
            if (targets == null || targets.Length == 0)
            {
                return;
            }
            for (var i = 0; i < targets.Length; i++)
            {
                var target = targets[i];
                if (target == null)
                {
                    continue;
                }
                EditorUtility.SetDirty(target);
                if (EditorApplication.isPlaying || EditorUtility.IsPersistent(target))
                {
                    continue;
                }
                if (target is Component component)
                {
                    var prefabStage = PrefabStageUtility.GetPrefabStage(component.gameObject);
                    if (prefabStage != null)
                    {
                        EditorSceneManager.MarkSceneDirty(prefabStage.scene);
                        continue;
                    }
                    var scene = component.gameObject.scene;
                    if (scene.IsValid())
                    {
                        EditorSceneManager.MarkSceneDirty(scene);
                    }
                }
            }
        }
        #endregion
        
        #region Invoke methods
        /// <summary>
        /// Вызов метода из родительского свойства или текущего свойства
        /// </summary>
        /// <param name="property">Сериализируемое свойство</param>
        /// <param name="methodName">Имя метода</param>
        /// <returns>Результат вызова метода</returns>
        public static object Invoke(this SerializedProperty property, string methodName)
        {
            var parent = property.GetParentValue<object>();
            if (parent != null && XReflection.ContainsMethod(parent, methodName))
            {
                return XReflection.InvokeMethod(parent, methodName);
            }
            var value = property.GetValue<object>();
            if (value != null && XReflection.ContainsMethod(value, methodName))
            {
                return XReflection.InvokeMethod(value, methodName);
            }
            return null;
        }
        
        /// <summary>
        /// Вызов метода из родительского свойства или текущего свойства с одним аргументом
        /// </summary>
        /// <param name="property">Сериализируемое свойство</param>
        /// <param name="methodName">Имя метода</param>
        /// <param name="arg">Аргумент метода</param>
        /// <returns>Результат вызова метода</returns>
        public static object Invoke(this SerializedProperty property, string methodName, object arg)
        {
            var parent = property.GetParentValue<object>();
            if (parent != null && XReflection.ContainsMethod(parent, methodName))
            {
                return XReflection.InvokeMethod(parent, methodName, arg);
            }
            var value = property.GetValue<object>();
            if (value != null && XReflection.ContainsMethod(value, methodName))
            {
                return XReflection.InvokeMethod(value, methodName, arg);
            }
            return null;
        }

        /// <summary>
        /// Вызов метода из родительского свойства или текущего свойства с двумя аргументами
        /// </summary>
        /// <param name="property">Сериализируемое свойство</param>
        /// <param name="methodName">Имя метода</param>
        /// <param name="arg1">Первый аргумент метода</param>
        /// <param name="arg2">Второй аргумент метода</param>
        /// <returns>Результат вызова метода</returns>
        public static object Invoke(this SerializedProperty property, string methodName, object arg1, object arg2)
        {
            var parent = property.GetParentValue<object>();
            if (parent != null && XReflection.ContainsMethod(parent, methodName))
            {
                return XReflection.InvokeMethod(parent, methodName, arg1, arg2);
            }
            var value = property.GetValue<object>();
            if (value != null && XReflection.ContainsMethod(value, methodName))
            {
                return XReflection.InvokeMethod(value, methodName, arg1, arg2);
            }
            return null;
        }
        #endregion

        #region Value methods
        /// <summary>
        /// Получение значения сериализуемого свойства через рефлексию
        /// </summary>
        /// <param name="property">Сериализируемое свойство</param>
        /// <returns>Значение сериализуемого свойства</returns>
        public static TValue GetValue<TValue>(this SerializedProperty property)
        {
            if (property?.serializedObject == null)
            {
                return default;
            }
            object instance = property.serializedObject.targetObject;
            var path = property.propertyPath.Replace(NAME_SUFFIX_ARRAY, "[");
            var elements = path.Split('.');
            for (var i = 0; i < elements.Length; i++)
            {
                if (instance == null)
                {
                    return default;
                }
                var element = elements[i];
                if (element.Contains("["))
                {
                    var elementName = element.Substring(0, element.IndexOf('['));
                    var index = element.ExtractNumberLast();
                    instance = XReflection.GetFieldValue(instance, elementName, index);
                }
                else
                {
                    instance = XReflection.GetFieldValue(instance, element);
                }
            }
            return instance is TValue value ? value : default;
        }
        
        /// <summary>
        /// Получение значения сериализуемого свойства напрямую без использования рефлексии
        /// </summary>
        /// <param name="property">Сериализируемое свойство</param>
        /// <returns>Значение сериализуемого свойства</returns>
        public static object GetValueDirect(this SerializedProperty property)
        {
            if (property == null)
            {
                return null;
            }
            return property.propertyType switch
            {
                SerializedPropertyType.Integer => property.type == "long" ? property.longValue : property.intValue,
                SerializedPropertyType.Boolean => property.boolValue,
                SerializedPropertyType.Float => property.type == "double" ? property.doubleValue : property.floatValue,
                SerializedPropertyType.String or SerializedPropertyType.Character => property.stringValue,
                SerializedPropertyType.Color => property.colorValue,
                SerializedPropertyType.ObjectReference => property.objectReferenceValue,
                SerializedPropertyType.ExposedReference => property.exposedReferenceValue,
                SerializedPropertyType.LayerMask or SerializedPropertyType.RenderingLayerMask => property.uintValue,
                SerializedPropertyType.Enum => property.enumValueFlag,
                SerializedPropertyType.Vector2 => property.vector2Value,
                SerializedPropertyType.Vector3 => property.vector3Value,
                SerializedPropertyType.Vector4 => property.vector4Value,
                SerializedPropertyType.Rect => property.rectValue,
                SerializedPropertyType.ArraySize => property.arraySize,
                SerializedPropertyType.AnimationCurve => property.animationCurveValue,
                SerializedPropertyType.Bounds => property.boundsValue,
                SerializedPropertyType.Gradient => property.gradientValue,
                SerializedPropertyType.Quaternion => property.quaternionValue,
                SerializedPropertyType.Vector2Int => property.vector2IntValue,
                SerializedPropertyType.Vector3Int => property.vector3IntValue,
                SerializedPropertyType.RectInt => property.rectIntValue,
                SerializedPropertyType.BoundsInt => property.boundsIntValue,
                SerializedPropertyType.Hash128 => property.hash128Value,
                SerializedPropertyType.ManagedReference => property.managedReferenceValue,
                _ => null
            };
        }
        
        /// <summary>
        /// Установка значения сериализуемого свойства через рефлексию
        /// </summary>
        /// <param name="property">Сериализируемое свойство</param>
        /// <param name="value">Значение сериализуемого свойства</param>
        public static void SetValue<TValue>(this SerializedProperty property, TValue value)
        {
            if (property?.serializedObject == null)
            {
                return;
            }
            object instance = property.serializedObject.targetObject;
            var path = property.propertyPath.Replace(NAME_SUFFIX_ARRAY, "[");
            var elements = path.Split('.');
            foreach (var element in elements.Take(elements.Length - 1))
            {
                if (instance == null)
                {
                    return;
                }
                if (element.Contains("["))
                {
                    var elementName = element.Substring(0, element.IndexOf('['));
                    var index = element.ExtractNumberLast();
                    instance = XReflection.GetFieldValue(instance, elementName, index);
                }
                else
                {
                    instance = XReflection.GetFieldValue(instance, element);
                }
            }
            if (ReferenceEquals(instance, null))
            {
                return;
            }
            try
            {
                var element = elements.Last();
                if (element.Contains("["))
                {
                    var elementName = element.Substring(0, element.IndexOf('['));
                    var index = element.ExtractNumberLast();
                    XReflection.SetFieldValue(instance, elementName, value, index);
                }
                else
                {
                    XReflection.SetFieldValue(instance, element, value);
                }
            }
            catch
            {
                // Игнорируем несовместимые поля
            }
        }
        
        /// <summary>
        /// Установить значение сериализуемого свойства напрямую без использования рефлексии
        /// </summary>
        /// <param name="property">Сериализируемое свойство</param>
        /// <param name="value">Значение сериализуемого свойства</param>
        public static void SetValueDirect(this SerializedProperty property, object value)
        {
            if (property?.serializedObject == null)
            {
                return;
            }
            property.serializedObject.Update();
            switch (property.propertyType)
            {
                case SerializedPropertyType.Integer:
                    if (property.type == "long")
                    {
                        property.longValue = Convert.ToInt64(value);
                    }
                    else
                    {
                        property.intValue = Convert.ToInt32(value);
                    }
                    break;
                case SerializedPropertyType.Boolean:
                    property.boolValue = Convert.ToBoolean(value);
                    break;
                case SerializedPropertyType.Float:
                    if (property.type == "double")
                    {
                        property.doubleValue = Convert.ToDouble(value);
                    }
                    else
                    {
                        property.floatValue = Convert.ToSingle(value);
                    }
                    break;
                case SerializedPropertyType.String:
                    property.stringValue = Convert.ToString(value);
                    break;
                case SerializedPropertyType.Color:
                    property.colorValue = XUnityColor.ToColor(value);
                    break;
                case SerializedPropertyType.ObjectReference:
                    property.objectReferenceValue = value as UnityEngine.Object;
                    break;
                case SerializedPropertyType.ExposedReference:
                    property.exposedReferenceValue = value as UnityEngine.Object;
                    break;
                case SerializedPropertyType.LayerMask:
                    property.intValue = XUnityLayerMask.ToLayerMask(value);
                    break;
                case SerializedPropertyType.RenderingLayerMask:
                    property.uintValue = Convert.ToUInt32(value);
                    break;
                case SerializedPropertyType.Enum:
                    property.SetEnumValue(value);
                    break;
                case SerializedPropertyType.Vector2:
                    property.vector2Value = XUnityVector2.ToVector(value);
                    break;
                case SerializedPropertyType.Vector3:
                    property.vector3Value = XUnityVector3.ToVector(value);
                    break;
                case SerializedPropertyType.Vector4:
                    property.vector4Value = XUnityVector4.ToVector(value);
                    break;
                case SerializedPropertyType.Rect:
                    property.rectValue = XUnityRect.ToRect(value);
                    break;
                case SerializedPropertyType.AnimationCurve:
                    if (value is AnimationCurve animationCurve)
                    {
                        property.animationCurveValue = animationCurve;
                    }
                    break;
                case SerializedPropertyType.Bounds:
                    property.boundsValue = XUnityBounds.ToBounds(value);
                    break;
                case SerializedPropertyType.Gradient:
                    if (value is Gradient gradient)
                    {
                        property.gradientValue = gradient;
                    }
                    break;
                case SerializedPropertyType.Quaternion:
                    property.quaternionValue = XUnityQuaternion.ToQuaternion(value);
                    break;
                case SerializedPropertyType.Vector2Int:
                    property.vector2IntValue = XUnityVector2Int.ToVector(value);
                    break;
                case SerializedPropertyType.Vector3Int:
                    property.vector3IntValue = XUnityVector3Int.ToVector(value);
                    break;
                case SerializedPropertyType.RectInt:
                    property.rectIntValue = XUnityRectInt.ToRect(value);
                    break;
                case SerializedPropertyType.BoundsInt:
                    property.boundsIntValue = XUnityBoundsInt.ToBounds(value);
                    break;
                case SerializedPropertyType.Hash128:
                    if (value is Hash128 hash)
                    {
                        property.hash128Value = hash;
                    }
                    else if (value is string hashString)
                    {
                        property.hash128Value = Hash128.Parse(hashString);
                    }
                    break;
                case SerializedPropertyType.ManagedReference:
                    property.managedReferenceValue = value;
                    break;
            }
            if (property.serializedObject.ApplyModifiedProperties())
            {
                property.Save();
            }
        }
        
        /// <summary>
        /// Ограничение значения сериализуемого свойства по максимуму
        /// </summary>
        /// <param name="property">Сериализируемое свойство</param>
        /// <param name="maxValue">Значение максимума</param>
        public static void SetValueDirectMaximum(this SerializedProperty property, object maxValue)
        {
            if (property?.serializedObject == null)
            {
                return;
            }
            property.serializedObject.Update();
            switch (property.propertyType)
            {
                case SerializedPropertyType.Integer:
                    if (property.type == "long")
                    {
                        var max = Convert.ToInt64(maxValue);
                        if (property.longValue > max) property.longValue = max;
                    }
                    else
                    {
                        var max = Convert.ToInt32(maxValue);
                        if (property.intValue > max) property.intValue = max;
                    }
                    break;
                case SerializedPropertyType.Float:
                    if (property.type == "double")
                    {
                        var max = Convert.ToDouble(maxValue);
                        if (property.doubleValue > max) property.doubleValue = max;
                    }
                    else
                    {
                        var max = Convert.ToSingle(maxValue);
                        if (property.floatValue > max) property.floatValue = max;
                    }
                    break;
            }
            if (property.serializedObject.ApplyModifiedProperties())
            {
                property.Save();
            }
        }
        
        /// <summary>
        /// Ограничение значения сериализуемого свойства по минимуму
        /// </summary>
        /// <param name="property">Сериализируемое свойство</param>
        /// <param name="minValue">Значение минимума</param>
        public static void SetValueDirectMinimum(this SerializedProperty property, object minValue)
        {
            if (property?.serializedObject == null)
            {
                return;
            }
            property.serializedObject.Update();
            switch (property.propertyType)
            {
                case SerializedPropertyType.Integer:
                    if (property.type == "long")
                    {
                        var min = Convert.ToInt64(minValue);
                        if (property.longValue < min) property.longValue = min;
                    }
                    else
                    {
                        var min = Convert.ToInt32(minValue);
                        if (property.intValue < min) property.intValue = min;
                    }
                    break;
                case SerializedPropertyType.Float:
                    if (property.type == "double")
                    {
                        var min = Convert.ToDouble(minValue);
                        if (property.doubleValue < min) property.doubleValue = min;
                    }
                    else
                    {
                        var min = Convert.ToSingle(minValue);
                        if (property.floatValue < min) property.floatValue = min;
                    }
                    break;
            }
            if (property.serializedObject.ApplyModifiedProperties())
            {
                property.Save();
            }
        }
        
        /// <summary>
        /// Изменение значения сериализуемого свойства (прибавление)
        /// </summary>
        /// <param name="property">Сериализируемое свойство</param>
        /// <param name="deltaValue">Значение прибавления</param>
        public static void SetValueDirectAdd(this SerializedProperty property, object deltaValue)
        {
            if (property?.serializedObject == null)
            {
                return;
            }
            property.serializedObject.Update();
            switch (property.propertyType)
            {
                case SerializedPropertyType.Integer:
                    if (property.type == "long")
                    {
                        property.longValue += Convert.ToInt64(deltaValue);
                    }
                    else
                    {
                        property.intValue += Convert.ToInt32(deltaValue);
                    }
                    break;
                case SerializedPropertyType.Float:
                    if (property.type == "double")
                    {
                        property.doubleValue += Convert.ToDouble(deltaValue);
                    }
                    else
                    {
                        property.floatValue += Convert.ToSingle(deltaValue);
                    }
                    break;
            }
            if (property.serializedObject.ApplyModifiedProperties())
            {
                property.Save();
            }
        }
        
        /// <summary>
        /// Изменение значения сериализуемого свойства (уменьшение)
        /// </summary>
        /// <param name="property">Сериализируемое свойство</param>
        /// <param name="deltaValue">Значение уменьшения</param>
        public static void SetValueDirectSubtract(this SerializedProperty property, object deltaValue)
        {
            if (property?.serializedObject == null)
            {
                return;
            }
            property.serializedObject.Update();
            switch (property.propertyType)
            {
                case SerializedPropertyType.Integer:
                    if (property.type == "long")
                    {
                        property.longValue -= Convert.ToInt64(deltaValue);
                    }
                    else
                    {
                        property.intValue -= Convert.ToInt32(deltaValue);
                    }
                    break;
                case SerializedPropertyType.Float:
                    if (property.type == "double")
                    {
                        property.doubleValue -= Convert.ToDouble(deltaValue);
                    }
                    else
                    {
                        property.floatValue -= Convert.ToSingle(deltaValue);
                    }
                    break;
            }
            if (property.serializedObject.ApplyModifiedProperties())
            {
                property.Save();
            }
        }
        #endregion
        
        #region Enum methods
        /// <summary>
        /// Установить значение сериализуемого свойства указанного типа перечисления
        /// </summary>
        /// <param name="property">Сериализируемое свойство</param>
        /// <param name="value">Значение сериализуемого свойства</param>
        public static void SetEnumValue<TEnum>(this SerializedProperty property, TEnum value) where TEnum : struct
        {
            if (property == null)
            {
                return;
            }
            if (property.propertyType == SerializedPropertyType.Enum)
            {
                property.enumValueFlag = Convert.ToInt32(value);
            }
            else
            {
                Debug.LogErrorFormat("SerializedProperty <{0}> is not an enumeration type", property.name);
            }
        }

        /// <summary>
        /// Установить значение сериализуемого свойства перечислением
        /// </summary>
        /// <param name="property">Сериализируемое свойство</param>
        /// <param name="value">Значение сериализуемого свойства</param>
        public static void SetEnumValue(this SerializedProperty property, Enum value)
        {
            if (property == null)
            {
                return;
            }
            if (property.propertyType == SerializedPropertyType.Enum)
            {
                if (value == null)
                {
                    property.enumValueIndex = 0;
                }
                else
                {
                    property.enumValueFlag = Convert.ToInt32(value);
                }
            }
            else
            {
                Debug.LogErrorFormat("SerializedProperty <{0}> is not an enumeration type", property.name);
            }
        }

        /// <summary>
        /// Установить значение сериализуемого свойства базовым объектом
        /// </summary>
        /// <param name="property">Сериализируемое свойство</param>
        /// <param name="value">Значение сериализуемого свойства</param>
        public static void SetEnumValue(this SerializedProperty property, object value)
        {
            if (property == null)
            {
                return;
            }
            if (property.propertyType == SerializedPropertyType.Enum)
            {
                if (value == null)
                {
                    property.enumValueIndex = 0;
                }
                else
                {
                    property.enumValueFlag = Convert.ToInt32(value);
                }
            }
            else
            {
                Debug.LogErrorFormat("SerializedProperty <{0}> is not an enumeration type", property.name);
            }
        }

        /// <summary>
        /// Получить значение сериализуемого свойства указанного типа перечисления
        /// </summary>
        /// <param name="property">Сериализируемое свойство</param>
        /// <returns>Значение сериализуемого свойства</returns>
        public static TEnum GetEnumValue<TEnum>(this SerializedProperty property) where TEnum : struct, Enum
        {
            if (property == null)
            {
                return default;
            }
            if (property.propertyType == SerializedPropertyType.Enum)
            {
                try
                {
                    return XEnumConverter.ToEnum<TEnum>(property.enumValueFlag);
                }
                catch
                {
                    return default;
                }
            }
            Debug.LogErrorFormat("SerializedProperty <{0}> is not an enumeration type", property.name);
            return default;
        }

        /// <summary>
        /// Получить значение сериализуемого свойства указанного типа перечисления
        /// </summary>
        /// <param name="property">Сериализируемое свойство</param>
        /// <param name="enumType">Тип перечисления</param>
        /// <returns>Значение сериализуемого свойства</returns>
        public static Enum GetEnumValue(this SerializedProperty property, Type enumType)
        {
            if (property == null || enumType == null)
            {
                return null;
            }
            if (!enumType.IsEnum)
            {
                Debug.LogErrorFormat("Type <{0}> must be an enumerated type", enumType.Name);
                return null;
            }
            if (property.propertyType == SerializedPropertyType.Enum)
            {
                try
                {
                    return XEnumConverter.ToEnumOfType(enumType, property.enumValueFlag);
                }
                catch
                {
                    return Enum.GetValues(enumType).Cast<Enum>().FirstOrDefault();
                }
            }
            Debug.LogErrorFormat("SerializedProperty <{0}> is not an enumeration type", property.name);
            return null;
        }
        #endregion

        #region Parent methods
        /// <summary>
        /// Получение пути родительского свойства
        /// </summary>
        /// <param name="property">Сериализируемое свойство</param>
        /// <returns>Путь родительского свойства</returns>
        public static string GetParentPath(this SerializedProperty property)
        {
            if (property == null || string.IsNullOrEmpty(property.propertyPath))
            {
                return string.Empty;
            }
            var lastDot = property.propertyPath.LastIndexOf('.');
            return lastDot == -1 ? string.Empty : property.propertyPath.Substring(0, lastDot);
        }

        /// <summary>
        /// Получение родительского свойства
        /// </summary>
        /// <param name="property">Сериализируемое свойство</param>
        /// <returns>Родительское свойство</returns>
        public static SerializedProperty GetParentProperty(this SerializedProperty property)
        {
            if (property?.serializedObject == null)
            {
                return null;
            }
            var lastDot = property.propertyPath.LastIndexOf('.');
            if (lastDot == -1)
            {
                return property;
            }
            var parentPath = property.propertyPath.Substring(0, lastDot);
            return property.serializedObject.FindProperty(parentPath);
        }
        
        /// <summary>
        /// Получение значения родительского свойства или непосредственно компонента сериализуемого свойства
        /// </summary>
        /// <param name="property">Сериализируемое свойство</param>
        /// <returns>Значение родительского свойства или непосредственно компонента сериализуемого свойства</returns>
        public static TValue GetParentValue<TValue>(this SerializedProperty property)
        {
            if (property?.serializedObject == null)
            {
                return default;
            }
            object instance = property.serializedObject.targetObject;
            var path = property.propertyPath.Replace(NAME_SUFFIX_ARRAY, "[");
            var elements = path.Split('.');
            foreach (var element in elements.Take(elements.Length - 1))
            {
                if (instance == null)
                {
                    return default;
                }
                if (element.Contains("["))
                {
                    var elementName = element.Substring(0, element.IndexOf('['));
                    var index = element.ExtractNumberLast();
                    instance = XReflection.GetFieldValue(instance, elementName, index);
                }
                else
                {
                    instance = XReflection.GetFieldValue(instance, element);
                }
            }
            return instance is TValue value ? value : default;
        }
        #endregion
        
        #region Editor prefs methods
        /// <summary>
        /// Получение имени свойства, привязанного к конкретному компоненту в текущей сессии (EntityId)
        /// </summary>
        /// <param name="property">Сериализируемое свойство</param>
        /// <returns>Имя свойства</returns>
        public static string GetHashNameInstance(this SerializedProperty property)
        {
            return $"{property.propertyPath}_{property.serializedObject.targetObject.GetEntityId()}";
        }

        /// <summary>
        /// Получение стабильного глобального имени свойства, сохраняющегося между перезапусками редактора (GlobalObjectId)
        /// </summary>
        /// <param name="property">Сериализируемое свойство</param>
        /// <returns>Имя свойства</returns>
        public static string GetGlobalHashName(this SerializedProperty property)
        {
            var globalId = GlobalObjectId.GetGlobalObjectIdSlow(property.serializedObject.targetObject);
            return $"{property.propertyPath}_{globalId}";
        }

        /// <summary>
        /// Получение имени свойства, привязанного к типу
        /// </summary>
        /// <param name="property">Сериализируемое свойство</param>
        /// <returns>Имя свойства</returns>
        public static string GetHashNameType(this SerializedProperty property)
        {
            var typeName = property.serializedObject.targetObject.GetType().FullName;
            if (property.propertyPath.IndexOf(NAME_SUFFIX_ARRAY, StringComparison.Ordinal) > -1)
            {
                var propertyPath = property.propertyPath.Replace(NAME_SUFFIX_ARRAY, "[");
                return typeName + '.' + propertyPath.RemoveAllBetweenSymbolWithSymbols('[', ']');
            }
            return typeName + '.' + property.propertyPath;
        }

        /// <summary>
        /// Сохранение булева значения в EditorPrefs по имени свойства
        /// </summary>
        /// <param name="property">Сериализируемое свойство</param>
        /// <param name="prefix">Префикс имени свойства</param>
        /// <param name="value">Значение булева свойства</param>
        public static void SaveBoolEditor(this SerializedProperty property, string prefix, bool value)
        {
            EditorPrefs.SetBool(property.GetHashNameInstance() + prefix, value);
        }

        /// <summary>
        /// Загрузка булева значения из EditorPrefs по имени свойства
        /// </summary>
        /// <param name="property">Сериализируемое свойство</param>
        /// <param name="prefix">Префикс имени свойства</param>
        /// <param name="defaultValue">Значение по умолчанию</param>
        /// <returns>Значение булева свойства</returns>
        public static bool LoadEditorBool(this SerializedProperty property, string prefix, bool defaultValue = true)
        {
            return EditorPrefs.GetBool(property.GetHashNameInstance() + prefix, defaultValue);
        }
        #endregion

        #region Collection methods
        /// <summary>
        /// Проверка свойства на тип коллекции (стандартные и коллекции системы Lotus)
        /// </summary>
        /// <param name="property">Сериализируемое свойство</param>
        /// <returns>true, если свойство является коллекцией, иначе false</returns>
        public static bool IsCollection(this SerializedProperty property)
        {
            if (property == null)
            {
                return false;
            }
            if (property.isArray && property.propertyType != SerializedPropertyType.String)
            {
                return true;
            }
            return property.propertyType == SerializedPropertyType.Generic &&
            property.FindPropertyRelative(NAME_LOTUS_ARRAY) != null;
        }

        /// <summary>
        /// Проверка на элемент коллекции
        /// </summary>
        /// <param name="property">Сериализируемое свойство</param>
        /// <returns>true, если свойство является элементом коллекции, иначе false</returns>
        public static bool IsElementCollection(this SerializedProperty property)
        {
            return property != null &&
            !string.IsNullOrEmpty(property.propertyPath) &&
            property.propertyPath.EndsWith("]", StringComparison.Ordinal);
        }

        /// <summary>
        /// Проверка свойства на тип стандартной коллекции: Array или List
        /// </summary>
        /// <param name="property">Сериализируемое свойство</param>
        /// <returns>true, если свойство является стандартной коллекцией, иначе false</returns>
        public static bool IsStandardCollection(this SerializedProperty property)
        {
            return property != null && property.isArray && property.propertyType != SerializedPropertyType.String;
        }

        /// <summary>
        /// Проверка свойства на тип коллекции Lotus: производные коллекции от
        /// </summary>
        /// <param name="property">Сериализируемое свойство</param>
        /// <returns>true, если свойство является коллекцией Lotus, иначе false</returns>
        public static bool IsLotusCollection(this SerializedProperty property)
        {
            return property != null &&
            property.propertyType == SerializedPropertyType.Generic &&
            property.FindPropertyRelative(NAME_LOTUS_ARRAY) != null;
        }

        /// <summary>
        /// Получение сериализуемого свойства внутреннего массива данных от коллекции Lotus
        /// </summary>
        /// <param name="property">Сериализируемое свойство</param>
        /// <returns>Сериализируемое свойство внутреннего массива данных от коллекции Lotus</returns>
        public static SerializedProperty GetLotusInnerCollection(this SerializedProperty property)
        {
            return property?.FindPropertyRelative(NAME_LOTUS_ARRAY);
        }
        #endregion
        
        #region Attribute methods
        /// <summary>
        /// Получение атрибута
        /// </summary>
        /// <typeparam name="TAttribute">Тип атрибута</typeparam>
        /// <param name="property">Сериализируемое свойство</param>
        /// <returns>Атрибут</returns>
        public static TAttribute GetAttribute<TAttribute>(this SerializedProperty property) where TAttribute : Attribute
        {
            if (property == null)
            {
                return null;
            }

            return XEditorCachedData.GetMember(property)?.GetAttribute<TAttribute>();
        }
        #endregion
    }
    /**@}*/
}
#endif
