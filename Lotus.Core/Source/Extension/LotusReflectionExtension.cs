using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace Lotus.Core
{
    /** \addtogroup CoreExtension
    *@{*/
    /// <summary>
    /// Статический класс, реализующий методы расширений для типа <see cref="Type"/>.
    /// </summary>
    public static class XReflectionTypeExtension
    {
        #region Const
        //
        // ИМЕНА ТИПОВ ШАБЛОННЫХ КОНТЕЙНЕРОВ
        //
        /// <summary>
        /// Интерфейс <see cref="ICollection{T}"/>.
        /// </summary>
        public const string ICOLLECTION1 = "ICollection`1";

        /// <summary>
        /// Интерфейс <see cref="IList{T}"/>.
        /// </summary>
        public const string ILIST1 = "IList`1";

        /// <summary>
        /// Класс <see cref="Collection{T}"/>.
        /// </summary>
        public const string COLLECTION1 = "Collection`1";

        /// <summary>
        /// Класс <see cref="List{T}"/>.
        /// </summary>
        public const string LIST1 = "List`1";

        /// <summary>
        /// Класс <see cref="ListArray{T}"/>.
        /// </summary>
        public const string LIST_ARRAY1 = "ListArray`1";

        /// <summary>
        /// Класс <see cref="ObservableCollection{T}"/>.
        /// </summary>
        public const string OBSERVABLE_COLLECTION1 = "ObservableCollection`1";

        /// <summary>
        /// Интерфейс <see cref="IDictionary{TKey, TValue}"/>.
        /// </summary>
        public const string IDICTIONARY2 = "IDictionary`2";

        /// <summary>
        /// Интерфейс <see cref="IReadOnlyDictionary{TKey, TValue}"/>.
        /// </summary>
        public const string IREADONLY_DICTIONARY2 = "IReadOnlyDictionary`2";

        /// <summary>
        /// Класс <see cref="Dictionary{TKey, TValue}"/>.
        /// </summary>
        public const string DICTIONARY2 = "Dictionary`2";

        /// <summary>
        /// Список имён шаблонных коллекций.
        /// </summary>
        public static readonly string[] COLLECTION_TEMPLATE_NAMES =
        [
            ICOLLECTION1,
            ILIST1,
            COLLECTION1,
            LIST1,
            LIST_ARRAY1,
            OBSERVABLE_COLLECTION1
        ];

        /// <summary>
        /// Список имён шаблонных словарей.
        /// </summary>
        public static readonly string[] DICTIONARY_TEMPLATE_NAMES =
        [
            IDICTIONARY2,
            IREADONLY_DICTIONARY2,
            DICTIONARY2
        ];

        /// <summary>
        /// Префикс имени для модулей и сборок платформы Lotus.
        /// </summary>
        public const string LOTUS_PREFIX_NAME = "Lotus";

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Префикс имени для модулей и сборок Unity.
        /// </summary>
        public const string UNITY_PREFIX = "UnityEngine";
#endif
        #endregion

        #region Type characteristics methods
        /// <summary>
        /// Проверка на примитивный тип (включая <see cref="Enum"/>, <see cref="string"/>, <see cref="Guid"/>, <see cref="DateTime"/>, <see cref="DateTimeOffset"/>, <see cref="TimeSpan"/>, <see cref="decimal"/>).
        /// </summary>
        /// <param name="type">Тип.</param>
        /// <returns>Статус проверки.</returns>
        public static bool IsPrimitiveType(this Type type)
        {
            ArgumentNullException.ThrowIfNull(type);

            return type.IsPrimitive
                || type.IsEnum
                || type == typeof(string)
                || type == typeof(decimal)
                || type == typeof(Guid)
                || type == typeof(DateTime)
                || type == typeof(DateTimeOffset)
                || type == typeof(TimeSpan);
        }

        /// <summary>
        /// Проверка на примитивный тип или на <see cref="Nullable{T}"/> от примитивного типа.
        /// </summary>
        /// <param name="type">Тип.</param>
        /// <returns>Статус проверки.</returns>
        public static bool IsPrimitiveOrNullableType(this Type type)
        {
            ArgumentNullException.ThrowIfNull(type);

            if (type.IsPrimitiveType())
            {
                return true;
            }

            var underlyingType = Nullable.GetUnderlyingType(type);
            return underlyingType != null && underlyingType.IsPrimitiveType();
        }

        /// <summary>
        /// Проверка на числовой тип (целочисленные и с плавающей точкой, исключая <see cref="bool"/> и <see cref="char"/>).
        /// </summary>
        /// <param name="type">Тип.</param>
        /// <param name="includeNullable">Учитывать ли <see cref="Nullable{T}"/> числовые типы.</param>
        /// <returns>Статус проверки.</returns>
        public static bool IsNumericType(this Type type, bool includeNullable = false)
        {
            ArgumentNullException.ThrowIfNull(type);

            var targetType = includeNullable
                ? Nullable.GetUnderlyingType(type) ?? type
                : type;

            if (targetType.IsEnum)
            {
                return false;
            }

            return Type.GetTypeCode(targetType) switch
            {
                TypeCode.Byte or
                TypeCode.SByte or
                TypeCode.UInt16 or
                TypeCode.UInt32 or
                TypeCode.UInt64 or
                TypeCode.Int16 or
                TypeCode.Int32 or
                TypeCode.Int64 or
                TypeCode.Decimal or
                TypeCode.Double or
                TypeCode.Single => true,
                _ => false
            };
        }

        /// <summary>
        /// Проверка на тип пользовательской структуры.
        /// </summary>
        /// <param name="type">Тип.</param>
        /// <returns>Статус проверки.</returns>
        public static bool IsStructType(this Type type)
        {
            ArgumentNullException.ThrowIfNull(type);

            return type.IsValueType && !type.IsPrimitiveType() && !type.IsGenericType;
        }

        /// <summary>
        /// Проверка на статический класс.
        /// </summary>
        /// <param name="type">Тип.</param>
        /// <returns>Статус проверки.</returns>
        public static bool IsStaticType(this Type type)
        {
            ArgumentNullException.ThrowIfNull(type);

            return type.IsClass && type.IsAbstract && type.IsSealed;
        }

        /// <summary>
        /// Проверка на обычный ссылочный тип класса (исключая массивы, открытые/закрытые generic-типы и <see cref="object"/>).
        /// </summary>
        /// <param name="type">Тип.</param>
        /// <returns>Статус проверки.</returns>
        public static bool IsClassType(this Type type)
        {
            ArgumentNullException.ThrowIfNull(type);

#if UNITY_2017_1_OR_NEWER
            return type.IsClass && !type.IsArray && !type.IsGenericType &&
                   type != typeof(object) && type != typeof(UnityEngine.Object) &&
                   !type.IsSubclassOf(typeof(UnityEngine.Object));
#else
            return type.IsClass && !type.IsArray && !type.IsGenericType && type != typeof(object);
#endif
        }

        /// <summary>
        /// Проверка на принадлежность типа к платформе Lotus.
        /// </summary>
        /// <param name="type">Тип.</param>
        /// <returns>Статус проверки.</returns>
        public static bool IsLotusPlatformType(this Type type)
        {
            ArgumentNullException.ThrowIfNull(type);

            var fullName = type.FullName ?? type.Namespace;
            return fullName != null && fullName.Contains(LOTUS_PREFIX_NAME, StringComparison.Ordinal);
        }

        /// <summary>
        /// Проверка типа на поддержку указанного интерфейса.
        /// </summary>
        /// <typeparam name="TInterface">Тип интерфейса.</typeparam>
        /// <param name="type">Тип.</param>
        /// <returns>Статус поддержки интерфейса.</returns>
        public static bool IsSupportInterface<TInterface>(this Type type) where TInterface : class
        {
            ArgumentNullException.ThrowIfNull(type);

            return typeof(TInterface).IsAssignableFrom(type);
        }

        /// <summary>
        /// Проверка на классический обобщённый тип коллекции.
        /// </summary>
        /// <param name="type">Тип.</param>
        /// <returns>Статус проверки.</returns>
        private static bool IsGenericCollectionType(Type type)
        {
            return type.IsGenericType && COLLECTION_TEMPLATE_NAMES.Contains(type.Name);
        }

        /// <summary>
        /// Поиск первого типа в цепочке наследования (не глубже <paramref name="maxDepth"/> уровней),
        /// удовлетворяющего предикату.
        /// </summary>
        /// <param name="type">Тип.</param>
        /// <param name="predicate">Предикат.</param>
        /// <param name="maxDepth">Максимальная глубина поиска.</param>
        /// <returns>Тип или <see langword="null"/>.</returns>
        private static Type? FindInHierarchy(Type type, Func<Type, bool> predicate, int maxDepth = 4)
        {
            var depth = 0;
            for (var current = type; current != null && depth < maxDepth; current = current.BaseType, depth++)
            {
                if (predicate(current))
                {
                    return current;
                }
            }

            return null;
        }
        #endregion

        #region Type collection methods
        /// <summary>
        /// Проверка на тип коллекции (<see cref="ICollection{T}"/> или <see cref="Collection{T}"/>) не глубже 4 уровней наследования.
        /// </summary>
        /// <param name="type">Тип.</param>
        /// <returns>Статус проверки.</returns>
        public static bool IsCollectionType(this Type type)
        {
            ArgumentNullException.ThrowIfNull(type);

            return FindInHierarchy(type, static t =>
                t.IsGenericType && (t.Name == ICOLLECTION1 || t.Name == COLLECTION1)) != null;
        }

        /// <summary>
        /// Проверка на тип списка (<see cref="IList{T}"/> или <see cref="List{T}"/>) не глубже 4 уровней наследования.
        /// </summary>
        /// <param name="type">Тип.</param>
        /// <returns>Статус проверки.</returns>
        public static bool IsListType(this Type type)
        {
            ArgumentNullException.ThrowIfNull(type);

            return FindInHierarchy(type, static t =>
                t.IsGenericType && (t.Name == ILIST1 || t.Name == LIST1)) != null;
        }

        /// <summary>
        /// Проверка на тип списка <see cref="ListArray{T}"/> не глубже 4 уровней наследования.
        /// </summary>
        /// <param name="type">Тип.</param>
        /// <returns>Статус проверки.</returns>
        public static bool IsListLotusType(this Type type)
        {
            ArgumentNullException.ThrowIfNull(type);

            return FindInHierarchy(type, static t =>
                t.IsGenericType && t.Name == LIST_ARRAY1) != null;
        }

        /// <summary>
        /// Проверка на специальный тип наблюдаемой коллекции <see cref="ObservableCollection{T}"/> не глубже 4 уровней наследования.
        /// </summary>
        /// <param name="type">Тип.</param>
        /// <returns>Статус проверки.</returns>
        public static bool IsObservableCollectionType(this Type type)
        {
            ArgumentNullException.ThrowIfNull(type);

            return FindInHierarchy(type, static t =>
                t.IsGenericType && t.Name == OBSERVABLE_COLLECTION1) != null;
        }

        /// <summary>
        /// Проверка на классический тип коллекции не глубже 4 уровней наследования.
        /// </summary>
        /// <param name="type">Тип.</param>
        /// <returns>Статус проверки.</returns>
        public static bool IsClassicCollectionType(this Type type)
        {
            ArgumentNullException.ThrowIfNull(type);

            if (type.IsArray)
            {
                return true;
            }

            return FindInHierarchy(type, IsGenericCollectionType) != null;
        }

        /// <summary>
        /// Проверка на тип словаря (<see cref="IDictionary{TKey, TValue}"/>, <see cref="IReadOnlyDictionary{TKey, TValue}"/>,
        /// <see cref="Dictionary{TKey, TValue}"/> или <see cref="IDictionary"/>).
        /// </summary>
        /// <param name="type">Тип.</param>
        /// <returns>Статус проверки.</returns>
        public static bool IsDictionaryType(this Type type)
        {
            ArgumentNullException.ThrowIfNull(type);

            if (type.IsGenericType && DICTIONARY_TEMPLATE_NAMES.Contains(type.Name))
            {
                return true;
            }

            if (typeof(IDictionary).IsAssignableFrom(type))
            {
                return true;
            }

            var interfaces = type.GetInterfaces();
            for (var i = 0; i < interfaces.Length; i++)
            {
                var iface = interfaces[i];
                if (iface.IsGenericType)
                {
                    var genDef = iface.GetGenericTypeDefinition();
                    if (genDef == typeof(IDictionary<,>) || genDef == typeof(IReadOnlyDictionary<,>))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Получение типов ключа и значения словаря, если тип реализует <see cref="IDictionary{TKey, TValue}"/> или <see cref="IReadOnlyDictionary{TKey, TValue}"/>.
        /// </summary>
        /// <param name="type">Тип словаря.</param>
        /// <returns>Кортеж <c>(KeyType, ValueType)</c> или <see langword="null"/>, если тип не является обобщённым словарём.</returns>
        public static (Type KeyType, Type ValueType)? GetDictionaryTypes(this Type type)
        {
            ArgumentNullException.ThrowIfNull(type);

            if (type.IsGenericType)
            {
                var genDef = type.GetGenericTypeDefinition();
                if (genDef == typeof(IDictionary<,>) ||
                    genDef == typeof(IReadOnlyDictionary<,>) ||
                    genDef == typeof(Dictionary<,>))
                {
                    var args = type.GetGenericArguments();
                    return (args[0], args[1]);
                }
            }

            var interfaces = type.GetInterfaces();
            for (var i = 0; i < interfaces.Length; i++)
            {
                var iface = interfaces[i];
                if (iface.IsGenericType)
                {
                    var genDef = iface.GetGenericTypeDefinition();
                    if (genDef == typeof(IDictionary<,>) || genDef == typeof(IReadOnlyDictionary<,>))
                    {
                        var args = iface.GetGenericArguments();
                        return (args[0], args[1]);
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Получение типа элемента классической коллекции не глубже 4 уровней наследования.
        /// </summary>
        /// <param name="type">Тип.</param>
        /// <returns>Тип элемента коллекции или <see langword="null"/>.</returns>
        public static Type? GetClassicCollectionItemType(this Type type)
        {
            ArgumentNullException.ThrowIfNull(type);

            if (type.IsArray)
            {
                return type.GetElementType();
            }

            var matched = FindInHierarchy(type, IsGenericCollectionType, maxDepth: 4);
            return matched?.GetGenericArguments()[0];
        }

        /// <summary>
        /// Получение типа элемента классической коллекции не глубже 2 уровней наследования или возврат текущего типа.
        /// </summary>
        /// <param name="type">Тип.</param>
        /// <returns>Тип элемента коллекции или исходный тип.</returns>
        public static Type GetClassicCollectionItemTypeOrThisType(this Type type)
        {
            ArgumentNullException.ThrowIfNull(type);

            if (type.IsArray)
            {
                return type.GetElementType() ?? type;
            }

            var matched = FindInHierarchy(type, IsGenericCollectionType, maxDepth: 2);
            return matched != null ? matched.GetGenericArguments()[0] : type;
        }
        #endregion

        #region Unity methods
#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Проверка на принадлежность типа к модулю Unity.
        /// </summary>
        /// <param name="type">Тип.</param>
        /// <returns>Статус проверки.</returns>
        public static bool IsUnityModule(this Type type)
        {
            ArgumentNullException.ThrowIfNull(type);

            var fullName = type.FullName ?? type.Namespace;
            return fullName != null && fullName.Contains(UNITY_PREFIX, StringComparison.Ordinal);
        }

        /// <summary>
        /// Проверка на тип структуры Unity.
        /// </summary>
        /// <param name="type">Тип.</param>
        /// <returns>Статус проверки.</returns>
        public static bool IsUnityStructType(this Type type)
        {
            ArgumentNullException.ThrowIfNull(type);

            if (type.IsUnityModule())
            {
                return type.IsValueType && !type.IsPrimitive && !type.IsEnum && !type.IsGenericType;
            }
            return false;
        }

        /// <summary>
        /// Проверка на тип класса Unity (не наследующегося от <see cref="UnityEngine.Object"/>).
        /// </summary>
        /// <param name="type">Тип.</param>
        /// <returns>Статус проверки.</returns>
        public static bool IsUnityClassType(this Type type)
        {
            ArgumentNullException.ThrowIfNull(type);

            if (type.IsUnityModule())
            {
                return type.IsClass && !type.IsArray && !type.IsGenericType &&
                       type != typeof(UnityEngine.Object) && !type.IsSubclassOf(typeof(UnityEngine.Object));
            }
            return false;
        }

        /// <summary>
        /// Проверка на наследника <see cref="UnityEngine.Object"/>.
        /// </summary>
        /// <param name="type">Тип.</param>
        /// <returns>Статус проверки.</returns>
        public static bool IsUnityObjectType(this Type type)
        {
            ArgumentNullException.ThrowIfNull(type);
            return type.IsSubclassOf(typeof(UnityEngine.Object));
        }

        /// <summary>
        /// Проверка на принадлежность типа к <see cref="UnityEngine.GameObject"/>.
        /// </summary>
        /// <param name="type">Тип.</param>
        /// <returns>Статус принадлежности.</returns>
        public static bool IsUnityGameObjectType(this Type type)
        {
            ArgumentNullException.ThrowIfNull(type);
            return type == typeof(UnityEngine.GameObject);
        }

        /// <summary>
        /// Проверка на наследника <see cref="UnityEngine.Component"/>.
        /// </summary>
        /// <param name="type">Тип.</param>
        /// <returns>Статус принадлежности.</returns>
        public static bool IsUnityComponentType(this Type type)
        {
            ArgumentNullException.ThrowIfNull(type);
            return type.IsSubclassOf(typeof(UnityEngine.Component));
        }

        /// <summary>
        /// Проверка на тип ресурса Unity (наследник <see cref="UnityEngine.Object"/>, но не GameObject и не Component).
        /// </summary>
        /// <param name="type">Тип.</param>
        /// <returns>Статус принадлежности.</returns>
        public static bool IsUnityResourceType(this Type type)
        {
            ArgumentNullException.ThrowIfNull(type);

            return type.IsSubclassOf(typeof(UnityEngine.Object)) &&
                   type != typeof(UnityEngine.GameObject) &&
                   !type.IsSubclassOf(typeof(UnityEngine.Component));
        }
#endif
        #endregion

        #region Static methods
        /// <summary>
        /// Получение метаданных публичного статического поля по указанному имени.
        /// </summary>
        /// <param name="type">Тип.</param>
        /// <param name="fieldName">Имя поля.</param>
        /// <returns>Метаданные поля или <see langword="null"/>.</returns>
        public static FieldInfo? GetStaticField(this Type type, string fieldName)
        {
            ArgumentNullException.ThrowIfNull(type);
            ArgumentNullException.ThrowIfNull(fieldName);

            return type.GetField(fieldName, BindingFlags.Public | BindingFlags.Static);
        }

        /// <summary>
        /// Получение значения публичного статического поля по указанному имени.
        /// </summary>
        /// <typeparam name="TValue">Тип значения поля.</typeparam>
        /// <param name="type">Тип.</param>
        /// <param name="fieldName">Имя поля.</param>
        /// <returns>Значение поля или <see langword="default"/>.</returns>
        public static TValue? GetStaticFieldValue<TValue>(this Type type, string fieldName)
        {
            var fieldInfo = type.GetStaticField(fieldName);
            if (fieldInfo != null)
            {
                return (TValue?)fieldInfo.GetValue(null);
            }

            return default;
        }

        /// <summary>
        /// Получение метаданных публичного статического свойства по указанному имени.
        /// </summary>
        /// <param name="type">Тип.</param>
        /// <param name="propertyName">Имя свойства.</param>
        /// <returns>Метаданные свойства или <see langword="null"/>.</returns>
        public static PropertyInfo? GetStaticProperty(this Type type, string propertyName)
        {
            ArgumentNullException.ThrowIfNull(type);
            ArgumentNullException.ThrowIfNull(propertyName);

            return type.GetProperty(propertyName, BindingFlags.Public | BindingFlags.Static);
        }

        /// <summary>
        /// Получение значения публичного статического свойства по указанному имени.
        /// </summary>
        /// <typeparam name="TValue">Тип значения свойства.</typeparam>
        /// <param name="type">Тип.</param>
        /// <param name="propertyName">Имя свойства.</param>
        /// <returns>Значение свойства или <see langword="default"/>.</returns>
        public static TValue? GetStaticPropertyValue<TValue>(this Type type, string propertyName)
        {
            var propertyInfo = type.GetStaticProperty(propertyName);
            if (propertyInfo != null)
            {
                return (TValue?)propertyInfo.GetValue(null, null);
            }

            return default;
        }
        #endregion

        #region Attribute methods
        /// <summary>
        /// Проверка наличия атрибута указанного типа.
        /// </summary>
        /// <typeparam name="TAttribute">Тип атрибута.</typeparam>
        /// <param name="type">Тип.</param>
        /// <param name="inherit">Искать ли в базовых классах.</param>
        /// <returns>Статус наличия атрибута.</returns>
        public static bool HasAttribute<TAttribute>(this Type type, bool inherit = true) where TAttribute : Attribute
        {
            ArgumentNullException.ThrowIfNull(type);
            return Attribute.IsDefined(type, typeof(TAttribute), inherit);
        }

        /// <summary>
        /// Получение атрибута указанного типа.
        /// </summary>
        /// <typeparam name="TAttribute">Тип атрибута.</typeparam>
        /// <param name="type">Тип.</param>
        /// <param name="inherit">Искать ли в базовых классах.</param>
        /// <returns>Экземпляр атрибута или <see langword="null"/>.</returns>
        public static TAttribute? GetAttribute<TAttribute>(this Type type, bool inherit = true) where TAttribute : Attribute
        {
            ArgumentNullException.ThrowIfNull(type);
            return Attribute.GetCustomAttribute(type, typeof(TAttribute), inherit) as TAttribute;
        }

        /// <summary>
        /// Получение массива атрибутов указанного типа.
        /// </summary>
        /// <typeparam name="TAttribute">Тип атрибута.</typeparam>
        /// <param name="type">Тип.</param>
        /// <param name="inherit">Искать ли в базовых классах.</param>
        /// <returns>Массив атрибутов или пустой массив, если атрибуты не найдены.</returns>
        public static TAttribute[] GetAttributes<TAttribute>(this Type type, bool inherit = true) where TAttribute : Attribute
        {
            ArgumentNullException.ThrowIfNull(type);
            return (TAttribute[])Attribute.GetCustomAttributes(type, typeof(TAttribute), inherit);
        }
        #endregion
    }

    /// <summary>
    /// Статический класс, реализующий методы расширений для перечисления <see cref="TypeCode"/>.
    /// </summary>
    public static class XReflectionTypeCodeExtension
    {
        /// <summary>
        /// Преобразование кода типа в соответствующий <see cref="Type"/>.
        /// </summary>
        /// <param name="typeCode">Код типа объекта.</param>
        /// <returns>Соответствующий <see cref="Type"/> или <see langword="null"/> для <see cref="TypeCode.Empty"/>.</returns>
        public static Type? ToType(this TypeCode typeCode)
        {
            return typeCode switch
            {
                TypeCode.Boolean => typeof(bool),
                TypeCode.Byte => typeof(byte),
                TypeCode.Char => typeof(char),
                TypeCode.DateTime => typeof(DateTime),
                TypeCode.DBNull => typeof(DBNull),
                TypeCode.Decimal => typeof(decimal),
                TypeCode.Double => typeof(double),
                TypeCode.Empty => null,
                TypeCode.Int16 => typeof(short),
                TypeCode.Int32 => typeof(int),
                TypeCode.Int64 => typeof(long),
                TypeCode.Object => typeof(object),
                TypeCode.SByte => typeof(sbyte),
                TypeCode.Single => typeof(float),
                TypeCode.String => typeof(string),
                TypeCode.UInt16 => typeof(ushort),
                TypeCode.UInt32 => typeof(uint),
                TypeCode.UInt64 => typeof(ulong),
                _ => null
            };
        }
    }

    /// <summary>
    /// Статический класс, реализующий методы расширений для типа <see cref="MemberInfo"/>.
    /// </summary>
    public static class XReflectionMemberExtension
    {
        #region Type characteristics methods
        /// <summary>
        /// Проверка метаданных члена объекта на наличие атрибута <see cref="ObsoleteAttribute"/>.
        /// </summary>
        /// <param name="member">Метаданные члена объекта.</param>
        /// <returns>Статус устаревшего члена.</returns>
        public static bool IsObsolete(this MemberInfo member)
        {
            ArgumentNullException.ThrowIfNull(member);
            return Attribute.IsDefined(member, typeof(ObsoleteAttribute));
        }

        /// <summary>
        /// Проверка метаданных члена объекта на принадлежность к типу делегата.
        /// </summary>
        /// <param name="member">Метаданные члена объекта.</param>
        /// <returns>Статус типа делегата.</returns>
        public static bool IsDelegateType(this MemberInfo member)
        {
            ArgumentNullException.ThrowIfNull(member);

            var memberType = member.GetMemberType();
            return memberType != null && typeof(Delegate).IsAssignableFrom(memberType);
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Получение полного пути метаданных члена объекта с учётом вложенных классов.
        /// </summary>
        /// <param name="member">Метаданные члена объекта.</param>
        /// <returns>Путь метаданных члена объекта.</returns>
        public static string GetMemberPath(this MemberInfo member)
        {
            ArgumentNullException.ThrowIfNull(member);

            var declaringType = member.DeclaringType;
            if (declaringType == null)
            {
                return member.Name;
            }

            if (declaringType.DeclaringType == null)
            {
                return $"{declaringType.Name}.{member.Name}";
            }

            var parts = new List<string>(4) { member.Name };
            for (var current = declaringType; current != null; current = current.DeclaringType)
            {
                parts.Add(current.Name);
            }

            parts.Reverse();
            return string.Join('.', parts);
        }

        /// <summary>
        /// Получение типа метаданных члена объекта (для методов возвращается тип возвращаемого значения).
        /// </summary>
        /// <param name="member">Метаданные члена объекта.</param>
        /// <returns>Соответствующий <see cref="Type"/> или <see langword="null"/>.</returns>
        public static Type? GetMemberType(this MemberInfo member)
        {
            ArgumentNullException.ThrowIfNull(member);

            return member switch
            {
                FieldInfo field => field.FieldType,
                PropertyInfo property => property.PropertyType,
                MethodInfo method => method.ReturnType,
                EventInfo eventInfo => eventInfo.EventHandlerType,
                Type type => type,
                _ => null
            };
        }

        /// <summary>
        /// Получение типа параметра метаданных члена объекта (для методов возвращается тип первого аргумента).
        /// </summary>
        /// <param name="member">Метаданные члена объекта.</param>
        /// <returns>Соответствующий <see cref="Type"/> или <see langword="null"/>.</returns>
        public static Type? GetParameterType(this MemberInfo member)
        {
            ArgumentNullException.ThrowIfNull(member);

            return member switch
            {
                FieldInfo field => field.FieldType,
                PropertyInfo property => property.PropertyType,
                MethodInfo method => method.GetParameters().FirstOrDefault()?.ParameterType,
                _ => null
            };
        }

        /// <summary>
        /// Получение значения метаданных члена объекта (поля, свойства или метода без параметров).
        /// </summary>
        /// <param name="member">Метаданные члена объекта.</param>
        /// <param name="instance">Экземпляр объекта (может быть <see langword="null"/> для статических членов).</param>
        /// <returns>Значение.</returns>
        public static object? GetMemberValue(this MemberInfo member, object? instance)
        {
            ArgumentNullException.ThrowIfNull(member);

            return member switch
            {
                FieldInfo field => field.GetValue(instance),
                PropertyInfo property => property.GetValue(instance, null),
                MethodInfo method => method.Invoke(instance, null),
                _ => null
            };
        }

        /// <summary>
        /// Получение типизированного значения метаданных члена объекта.
        /// </summary>
        /// <typeparam name="TType">Ожидаемый тип значения.</typeparam>
        /// <param name="member">Метаданные члена объекта.</param>
        /// <param name="instance">Экземпляр объекта.</param>
        /// <returns>Значение указанного типа.</returns>
        public static TType? GetMemberValue<TType>(this MemberInfo member, object? instance)
        {
            return (TType?)GetMemberValue(member, instance);
        }

        /// <summary>
        /// Потокобезопасная установка значения метаданных члена объекта (поля, свойства, индексатора или метода).
        /// </summary>
        /// <param name="member">Метаданные члена объекта.</param>
        /// <param name="instance">Экземпляр объекта (может быть <see langword="null"/> для статических членов).</param>
        /// <param name="value">Устанавливаемое значение.</param>
        /// <param name="index">Индекс при обращении к индексированному свойству (или <c>-1</c> для обычного свойства).</param>
        public static void SetMemberValue(this MemberInfo member, object? instance, object? value, int index = -1)
        {
            ArgumentNullException.ThrowIfNull(member);

            var isStatic = member switch
            {
                FieldInfo f => f.IsStatic,
                PropertyInfo p => p.IsStatic(),
                MethodInfo m => m.IsStatic,
                _ => false
            };

            if (instance == null && !isStatic)
            {
                var error = $"Instance = NULL, Member name: [{member.Name}] = Value: [{value ?? "null"}]";
#if UNITY_2017_1_OR_NEWER
                UnityEngine.Debug.LogError(error);
#else
                XLogger.LogError(error);
#endif
                return;
            }

            switch (member)
            {
                case FieldInfo field:
                    field.SetValue(instance, value);
                    break;

                case MethodInfo method:
                    if (method.GetParameters().Length != 0)
                    {
                        method.Invoke(instance, [value]);
                    }
                    else
                    {
                        method.Invoke(instance, null);
                    }
                    break;

                case PropertyInfo property:
                    if (index < 0)
                    {
                        property.SetValue(instance, value, null);
                    }
                    else
                    {
                        property.SetValue(instance, value, [index]);
                    }
                    break;
            }
        }
        #endregion

        #region Attribute methods
        /// <summary>
        /// Проверка наличия атрибута указанного типа.
        /// </summary>
        /// <typeparam name="TAttribute">Тип атрибута.</typeparam>
        /// <param name="member">Метаданные члена объекта.</param>
        /// <param name="inherit">Искать ли в базовых классах.</param>
        /// <returns>Статус наличия атрибута.</returns>
        public static bool HasAttribute<TAttribute>(this MemberInfo member, bool inherit = true) where TAttribute : Attribute
        {
            ArgumentNullException.ThrowIfNull(member);
            return Attribute.IsDefined(member, typeof(TAttribute), inherit);
        }

        /// <summary>
        /// Получение атрибута указанного типа.
        /// </summary>
        /// <typeparam name="TAttribute">Тип атрибута.</typeparam>
        /// <param name="member">Метаданные члена объекта.</param>
        /// <param name="inherit">Искать ли в базовых классах.</param>
        /// <returns>Экземпляр атрибута или <see langword="null"/>.</returns>
        public static TAttribute? GetAttribute<TAttribute>(this MemberInfo member, bool inherit = true) where TAttribute : Attribute
        {
            ArgumentNullException.ThrowIfNull(member);
            return Attribute.GetCustomAttribute(member, typeof(TAttribute), inherit) as TAttribute;
        }

        /// <summary>
        /// Получение массива атрибутов указанного типа.
        /// </summary>
        /// <typeparam name="TAttribute">Тип атрибута.</typeparam>
        /// <param name="member">Метаданные члена объекта.</param>
        /// <param name="inherit">Искать ли в базовых классах.</param>
        /// <returns>Массив атрибутов или пустой массив.</returns>
        public static TAttribute[] GetAttributes<TAttribute>(this MemberInfo member, bool inherit = true) where TAttribute : Attribute
        {
            ArgumentNullException.ThrowIfNull(member);
            return (TAttribute[])Attribute.GetCustomAttributes(member, typeof(TAttribute), inherit);
        }
        #endregion
    }

    /// <summary>
    /// Статический класс, реализующий методы расширений для типа <see cref="PropertyInfo"/>.
    /// </summary>
    public static class XReflectionPropertyExtension
    {
        /// <summary>
        /// Безопасная проверка метаданных свойства на статичность (поддерживает read-only, write-only и non-public свойства).
        /// </summary>
        /// <param name="property">Метаданные свойства объекта.</param>
        /// <returns><see langword="true"/>, если свойство статическое; иначе <see langword="false"/>.</returns>
        public static bool IsStatic(this PropertyInfo property)
        {
            ArgumentNullException.ThrowIfNull(property);

            var accessor = property.GetGetMethod(nonPublic: true) ?? property.GetSetMethod(nonPublic: true);
            return accessor != null && accessor.IsStatic;
        }

        /// <summary>
        /// Проверка метаданных свойства объекта на индексатор.
        /// </summary>
        /// <param name="property">Метаданные свойства объекта.</param>
        /// <returns>Статус индексатора.</returns>
        public static bool IsIndexer(this PropertyInfo property)
        {
            ArgumentNullException.ThrowIfNull(property);

            var indexParams = property.GetIndexParameters();
            return indexParams.Length > 0;
        }
    }

    /// <summary>
    /// Статический класс, реализующий методы расширений для типа <see cref="MethodInfo"/>.
    /// </summary>
    public static class XReflectionMethodExtension
    {
        /// <summary>
        /// Создание закрытого делегата из метаданных метода (для статических методов без привязки к экземпляру).
        /// </summary>
        /// <typeparam name="TFunction">Тип делегата.</typeparam>
        /// <param name="method">Метаданные метода.</param>
        /// <returns>Делегат или <see langword="null"/>.</returns>
        public static TFunction? MakeFunction<TFunction>(this MethodInfo method) where TFunction : Delegate
        {
            ArgumentNullException.ThrowIfNull(method);
            return Delegate.CreateDelegate(typeof(TFunction), method, throwOnBindFailure: false) as TFunction;
        }

        /// <summary>
        /// Создание открытого делегата для статического метода из метаданных.
        /// </summary>
        /// <typeparam name="TFunction">Тип делегата.</typeparam>
        /// <param name="method">Метаданные метода.</param>
        /// <returns>Делегат или <see langword="null"/>.</returns>
        public static TFunction? MakeStaticFunction<TFunction>(this MethodInfo method) where TFunction : Delegate
        {
            ArgumentNullException.ThrowIfNull(method);
            return Delegate.CreateDelegate(typeof(TFunction), null, method, throwOnBindFailure: false) as TFunction;
        }

        /// <summary>
        /// Компиляция быстрого делегата вызова метода без параметров с передачей экземпляра через <see cref="object"/>
        /// (корректно поддерживает как ссылочные типы, так и структуры через <see cref="Expression.Unbox"/>).
        /// </summary>
        /// <typeparam name="TFunction">Тип делегата (например, <c>Action&lt;object&gt;</c> или <c>Func&lt;object, TResult&gt;</c>).</typeparam>
        /// <param name="method">Метаданные метода.</param>
        /// <returns>Скомпилированный делегат.</returns>
        public static TFunction MakeFunctionGenericThis<TFunction>(this MethodInfo method) where TFunction : Delegate
        {
            ArgumentNullException.ThrowIfNull(method);

            var declaringType = method.DeclaringType
                ?? throw new InvalidOperationException($"Метод '{method.Name}' не имеет DeclaringType.");

            var objParam = Expression.Parameter(typeof(object), "obj");
            var instanceExpr = declaringType.IsValueType
                ? Expression.Unbox(objParam, declaringType)
                : Expression.Convert(objParam, declaringType);

            var call = Expression.Call(instanceExpr, method);
            var lambda = Expression.Lambda<TFunction>(call, objParam);
            return lambda.Compile();
        }

        /// <summary>
        /// Компиляция быстрого делегата вызова метода с одним параметром через <see cref="object"/>
        /// (корректно поддерживает как ссылочные типы, так и структуры через <see cref="Expression.Unbox"/>).
        /// </summary>
        /// <typeparam name="TFunction">Тип делегата (например, <c>Action&lt;object, object&gt;</c> или <c>Func&lt;object, object, TResult&gt;</c>).</typeparam>
        /// <param name="method">Метаданные метода.</param>
        /// <returns>Скомпилированный делегат.</returns>
        public static TFunction MakeFunctionGenericInput<TFunction>(this MethodInfo method) where TFunction : Delegate
        {
            ArgumentNullException.ThrowIfNull(method);

            var declaringType = method.DeclaringType
                ?? throw new InvalidOperationException($"Метод '{method.Name}' не имеет DeclaringType.");

            var parameters = method.GetParameters();
            if (parameters.Length == 0)
            {
                throw new InvalidOperationException($"Метод '{method.Name}' не принимает параметров.");
            }

            var objParam = Expression.Parameter(typeof(object), "obj");
            var instanceExpr = declaringType.IsValueType
                ? Expression.Unbox(objParam, declaringType)
                : Expression.Convert(objParam, declaringType);

            var inputParam = Expression.Parameter(typeof(object), "input");
            var argExpr = Expression.Convert(inputParam, parameters[0].ParameterType);

            var call = Expression.Call(instanceExpr, method, argExpr);
            var lambda = Expression.Lambda<TFunction>(call, objParam, inputParam);
            return lambda.Compile();
        }
    }
    /**@}*/
}