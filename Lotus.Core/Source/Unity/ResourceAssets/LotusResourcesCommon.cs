#if UNITY_2017_1_OR_NEWER
using System;

using UnityEngine;
namespace Lotus.Core
{
    /**
     * \defgroup CoreUnityResource Подсистема ресурсов Unity
     * \ingroup Core
     * \brief Подсистема ресурсов для загрузки доступных и управления существующими ресурсами. Работу с ресурсами в
        Unity нельзя назвать простой и понятной, особенно это касается ресурсов созданных/подгруженных или добавленных
        уже в готовое приложение. Тем более большинство ресурсов имеет закрытый формат файла.
     * \details
        //## Описание
        Запроектировано, во-первых, создать единый идентификатор для всех стандартных и собственных ресурсов, который будет
        содержать данные необходимые для динамического связывания ресурса, во-вторых, создать систему идентификации ресурса,
        которая будет включать источник создания ресурса, поддерживаемые способы загрузки/сохранения и некоторые другие параметры.

        Также подсистема содержит методы расширения для стандартных ресурсов.
     * @{
     */
    /// <summary>
    /// Источник создания ресурса
    /// </summary>
    /// <remarks>
    /// Источник создания ресурса определяет, каким образом ресурс оказался доступен в приложении, а также возможные
    /// операции, которые могут быть применены к нему
    /// </remarks>
    public enum TResourceCreation
    {
        /// <summary>
        /// Ресурс импортирован непосредственно в сборку.
        /// Поиск и доступ к ресурсу возможен только при его автоматической подгрузке и только по имени
        /// </summary>
        Directly,

        /// <summary>
        /// Ресурс импортирован в сборку, но находится в директории "Resources".
        /// Поиск и доступ к ресурсу возможен по имени относительно директории "Resources" сборки.
        /// Возможна самостоятельная динамическая подгрузка через класс Resources
        /// </summary>
        Internal,

        /// <summary>
        /// Ресурс создан во внешней среде или программно в приложении с параметром сохранения.
        /// Обязательно должен быть в папке "ResourcesData" рабочей директории приложения при его загрузке
        /// </summary>
        External,

        /// <summary>
        /// Константный ресурс — ресурс, созданный программно или загруженный из специальных источников, который доступен всегда.
        /// Доступ к ресурсу возможен по имени
        /// </summary>
        Const,

        /// <summary>
        /// Временный ресурс, доступный только во время работы приложения.
        /// Динамическое связывание, сохранение идентификатора для таких ресурсов нецелесообразно
        /// </summary>
        Temp
    }

    /// <summary>
    /// Поддерживаемые режимы загрузки ресурса из внешних источников
    /// </summary>
    public enum TResourceSupportLoad
    {
        /// <summary>
        /// Ресурс нельзя загрузить напрямую из внешних источников
        /// </summary>
        None,

        /// <summary>
        /// Ресурс поддерживает только синхронную загрузку
        /// </summary>
        Sync,

        /// <summary>
        /// Ресурс поддерживает синхронную и асинхронную загрузку
        /// </summary>
        SyncAndAsync
    }

    /// <summary>
    /// Режим загрузки ресурса
    /// </summary>
    public enum TResourceLoad
    {
        /// <summary>
        /// Синхронная загрузка ресурса
        /// </summary>
        Sync,

        /// <summary>
        /// Асинхронная загрузка ресурса (через UnityWebRequest / async-await)
        /// </summary>
        Async
    }

    /// <summary>
    /// Универсальный идентификатор ресурсов Unity, которые возможно загрузить во время работы приложения
    /// </summary>
    /// <remarks>
    /// Данный идентификатор содержит все сведения для идентификации и динамического связывания любого доступного ресурса в Unity.
    /// Если компонент/игровой объект ссылается на ресурс, то ему будет достаточно сохранить идентификатор этого ресурса.
    /// В дальнейшем путём использования диспетчера соответствующего ресурса возможна загрузка и повторное
    /// динамическое связывание любого доступного ресурса в Unity
    /// </remarks>
    [Serializable]
    public class CResourceId : IComparable<CResourceId>, IEquatable<CResourceId>
    {
        #region Constants
        /// <summary>
        /// Имя элемента узла XML, представляющего данный тип
        /// </summary>
        public const string XmlNameElement = "ResourceId";
        #endregion

        #region Fields
        [SerializeField]
        internal string _name;

        [SerializeField]
        internal string _path;

        [SerializeField]
        internal int _index;

        [SerializeField]
        internal EntityId _id;

        [SerializeField]
        internal TResourceCreation _creation;
        #endregion

        #region Properties
        /// <summary>
        /// Имя ресурса
        /// </summary>
        public string Name => _name;

        /// <summary>
        /// Путь к ресурсу
        /// </summary>
        public string Path => _path;

        /// <summary>
        /// Имя источника ресурса, по которому данный ресурс можно корректно загрузить/восстановить.
        /// Может быть:
        /// - совпадать с именем ресурса, если он используется непосредственно внутри сборки или константный
        /// - путь относительно директории "Resources" сборки
        /// - полный путь в формате URL, если требуется загрузить асинхронно
        /// - относительный/абсолютный путь файла, если требуется загрузить синхронно
        /// </summary>
        public string SourceName => _path;

        /// <summary>
        /// Индекс ресурса. Обычное значение ноль.
        /// При пакетной загрузке ресурсов обозначает номер/позицию ресурса в массиве ресурсов
        /// </summary>
        public int Index => _index;

        /// <summary>
        /// Идентификатор ресурса.
        /// Предназначен для более быстрого поиска ресурса в памяти или базе данных
        /// </summary>
        public EntityId ID => _id;

        /// <summary>
        /// Источник создания ресурса
        /// </summary>
        public TResourceCreation Creation => _creation;

        /// <summary>
        /// Признак валидности идентификатора (задан путь, имя или EntityId)
        /// </summary>
        public bool IsValid => _id != EntityId.None || !string.IsNullOrEmpty(_path) || !string.IsNullOrEmpty(_name);
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует данные идентификатора ресурса значениями по умолчанию
        /// </summary>
        public CResourceId()
        {
            _name = string.Empty;
            _path = string.Empty;
            _index = 0;
            _id = EntityId.None;
            _creation = TResourceCreation.Internal;
        }

        /// <summary>
        /// Конструктор инициализирует идентификатор ресурса указанными параметрами
        /// </summary>
        /// <param name="name">Имя ресурса</param>
        /// <param name="path">Путь к ресурсу</param>
        /// <param name="creation">Источник создания ресурса</param>
        /// <param name="index">Индекс ресурса при пакетной загрузке</param>
        public CResourceId(string name, string path, TResourceCreation creation = TResourceCreation.Internal, int index = 0)
        {
            _name = name ?? string.Empty;
            _path = path ?? string.Empty;
            _index = index;
            _id = EntityId.None;
            _creation = creation;
        }

        /// <summary>
        /// Конструктор инициализирует идентификатор ресурса по объекту Unity
        /// </summary>
        /// <param name="unityObject">Объект ресурса Unity</param>
        /// <param name="path">Путь к ресурсу</param>
        /// <param name="creation">Источник создания ресурса</param>
        /// <param name="index">Индекс ресурса</param>
        public CResourceId(UnityEngine.Object unityObject, string path = "", TResourceCreation creation = TResourceCreation.Internal, int index = 0)
        {
            if (unityObject != null)
            {
                _name = unityObject.name;
                _id = unityObject.GetEntityId();
            }
            else
            {
                _name = string.Empty;
                _id = EntityId.None;
            }

            _path = path ?? string.Empty;
            _index = index;
            _creation = creation;
        }
        #endregion

        #region System methods
        /// <summary>
        /// Сравнение идентификаторов ресурсов для упорядочивания
        /// </summary>
        /// <param name="other">Идентификатор ресурса</param>
        /// <returns>Статус сравнения идентификаторов ресурсов</returns>
        public int CompareTo(CResourceId other)
        {
            if (ReferenceEquals(this, other))
            {
                return 0;
            }

            if (other is null)
            {
                return 1;
            }

            var idCompare = _id.CompareTo(other._id);
            if (idCompare != 0)
            {
                return idCompare;
            }

            var pathCompare = string.CompareOrdinal(_path, other._path);
            if (pathCompare != 0)
            {
                return pathCompare;
            }

            return _index.CompareTo(other._index);
        }

        /// <summary>
        /// Проверка равенства идентификаторов ресурсов
        /// </summary>
        /// <param name="other">Другой идентификатор ресурса</param>
        /// <returns>Статус равенства</returns>
        public bool Equals(CResourceId other)
        {
            if (ReferenceEquals(this, other))
            {
                return true;
            }

            if (other is null)
            {
                return false;
            }

            return _id == other._id
                && _index == other._index
                && _creation == other._creation
                && string.Equals(_path, other._path, StringComparison.Ordinal)
                && string.Equals(_name, other._name, StringComparison.Ordinal);
        }

        /// <summary>
        /// Проверка равенства с произвольным объектом
        /// </summary>
        /// <param name="obj">Объект для сравнения</param>
        /// <returns>Статус равенства</returns>
        public override bool Equals(object obj)
        {
            return Equals(obj as CResourceId);
        }

        /// <summary>
        /// Получение хеш-кода идентификатора ресурса
        /// </summary>
        /// <returns>Хеш-код</returns>
        public override int GetHashCode()
        {
            return HashCode.Combine(_id, _path, _name, _index, _creation);
        }

        /// <summary>
        /// Оператор равенства
        /// </summary>
        /// <param name="left">Левый идентификатор ресурса</param>
        /// <param name="right">Правый идентификатор ресурса</param>
        /// <returns>Статус равенства</returns>
        public static bool operator ==(CResourceId left, CResourceId right)
        {
            if (ReferenceEquals(left, right))
            {
                return true;
            }

            if (left is null)
            {
                return false;
            }

            return left.Equals(right);
        }

        /// <summary>
        /// Оператор неравенства
        /// </summary>
        /// <param name="left">Левый идентификатор ресурса</param>
        /// <param name="right">Правый идентификатор ресурса</param>
        /// <returns>Статус неравенства</returns>
        public static bool operator !=(CResourceId left, CResourceId right)
        {
            return !(left == right);
        }

        /// <summary>
        /// Преобразование к текстовому представлению
        /// </summary>
        /// <returns>Текстовое представление идентификатора ресурса с указанием источника ресурса</returns>
        public override string ToString()
        {
            return !string.IsNullOrEmpty(SourceName) ? SourceName : _name;
        }
        #endregion
    }
    /**@}*/
}
#endif
