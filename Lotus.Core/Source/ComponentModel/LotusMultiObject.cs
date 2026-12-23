using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

using Lotus.Core.Inspector;

namespace Lotus.Core
{
    /** 
     * \defgroup CoreComponentModel Подсистема компонентной модели
     * \ingroup Core
     * \brief Подсистема компонентной модели реализует типы и структуры данных для адаптации к пользовательскому интерфейсу.
     * @{
     */
    /// <summary>
    /// Кроссплатформенный агрегатор для группы объектов, позволяющий редактировать их общие свойства одновременно,
    /// отслеживать изменения и собирать ошибки валидации.
    /// </summary>
    public class MultiObject : CustomTypeDescriptor,
        INotifyPropertyChanged,
        IDataErrorInfo,
        INotifyDataErrorInfo,
        ILotusSupportViewInspector,
        ILotusSupportEditInspector,
        IDisposable
    {
        #region Fields
        private readonly IReadOnlyList<object> _targets;
        private readonly Dictionary<int, PropertyDescriptorCollection> _propertiesCache = new();
        private bool _isDisposed;
        #endregion

        #region Properties
        /// <summary>
        /// Список целевых объектов, которыми управляет данный экземпляр.
        /// </summary>
        public IReadOnlyList<object> Targets => _targets;

        /// <summary>
        /// Количество выбранных объектов.
        /// </summary>
        public int Count => _targets.Count;
        #endregion

        #region ILotusSupportViewInspector
        /// <inheritdoc />
        public string InspectorTypeName
        {
            get
            {
                if (_targets.Count == 0) return string.Empty;

                var distinctTypes = _targets
                    .Select(t => t is ILotusSupportViewInspector view ? view.InspectorTypeName : t.GetType().Name)
                    .Distinct()
                    .ToArray();

                return distinctTypes.Length == 1
                    ? $"{distinctTypes[0]} ({_targets.Count})"
                    : $"Разные типы ({_targets.Count})";
            }
        }

        /// <inheritdoc />
        public string InspectorObjectName => $"Выбрано объектов: {_targets.Count}";
        #endregion

        #region Constructor
        /// <summary>
        /// Инициализирует новый экземпляр <see cref="MultiObject"/> на основе перечисления объектов.
        /// </summary>
        /// <param name="targets">Перечисление целевых объектов.</param>
        public MultiObject(IEnumerable<object> targets)
        {
            _targets = targets?
                .Where(t => t is not null)
                .Distinct()
                .ToArray() ?? Array.Empty<object>();

            SubscribeTargets();
        }

        /// <summary>
        /// Инициализирует новый экземпляр <see cref="MultiObject"/> на основе нетипизированной коллекции.
        /// </summary>
        /// <param name="targets">Коллекция целевых объектов.</param>
        public MultiObject(IEnumerable targets)
            : this(targets?.Cast<object>() ?? Enumerable.Empty<object>())
        {
        }
        #endregion

        #region IDisposable
        /// <inheritdoc />
        public void Dispose()
        {
            if (_isDisposed) return;
            _isDisposed = true;

            UnsubscribeTargets();
            _propertiesCache.Clear();
            GC.SuppressFinalize(this);
        }
        #endregion

        #region Subscriptions
        /// <summary>
        /// Подписка на события изменения свойств и ошибок всех целевых объектов.
        /// </summary>
        private void SubscribeTargets()
        {
            for (var i = 0; i < _targets.Count; i++)
            {
                if (_targets[i] is INotifyPropertyChanged npc)
                {
                    npc.PropertyChanged += OnTargetPropertyChanged;
                }
                if (_targets[i] is INotifyDataErrorInfo ndei)
                {
                    ndei.ErrorsChanged += OnTargetErrorsChanged;
                }
            }
        }

        /// <summary>
        /// Отписка от событий изменения свойств и ошибок всех целевых объектов.
        /// </summary>
        private void UnsubscribeTargets()
        {
            for (var i = 0; i < _targets.Count; i++)
            {
                if (_targets[i] is INotifyPropertyChanged npc)
                {
                    npc.PropertyChanged -= OnTargetPropertyChanged;
                }
                if (_targets[i] is INotifyDataErrorInfo ndei)
                {
                    ndei.ErrorsChanged -= OnTargetErrorsChanged;
                }
            }
        }

        /// <summary>
        /// Обработчик события изменения свойств целевого объекта.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void OnTargetPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            PropertyChanged?.Invoke(this, e);
        }

        /// <summary>
        /// Обработчик события изменения ошибок целевого объекта.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void OnTargetErrorsChanged(object? sender, DataErrorsChangedEventArgs e)
        {
            ErrorsChanged?.Invoke(this, e);
        }
        #endregion

        #region INotifyPropertyChanged
        /// <inheritdoc />
        public event PropertyChangedEventHandler? PropertyChanged;
        #endregion

        #region IDataErrorInfo & INotifyDataErrorInfo
        /// <summary>
        /// Возвращает общую ошибку по объекту. В данной реализации всегда <see cref="string.Empty"/>.
        /// </summary>
        public string Error => string.Empty;

        /// <summary>
        /// Возвращает агрегированную строку ошибок для указанного свойства со всех целевых объектов.
        /// </summary>
        /// <param name="columnName">Имя проверяемого свойства.</param>
        public string this[string columnName]
        {
            get
            {
                if (_targets.Count == 0) return string.Empty;

                var errors = new StringBuilder();
                for (var i = 0; i < _targets.Count; i++)
                {
                    if (_targets[i] is IDataErrorInfo info)
                    {
                        var error = info[columnName];
                        if (!string.IsNullOrEmpty(error))
                        {
                            errors.AppendLine(error);
                        }
                    }
                }
                return errors.Length > 0 ? errors.ToString().Trim() : string.Empty;
            }
        }

        /// <inheritdoc />
        public bool HasErrors => _targets.OfType<INotifyDataErrorInfo>().Any(e => e.HasErrors);

        /// <inheritdoc />
        public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

        /// <inheritdoc />
        public IEnumerable GetErrors(string? propertyName)
        {
            var result = new List<object>();
            for (var i = 0; i < _targets.Count; i++)
            {
                if (_targets[i] is INotifyDataErrorInfo ndei)
                {
                    foreach (var err in ndei.GetErrors(propertyName))
                    {
                        if (err is not null && !result.Contains(err))
                        {
                            result.Add(err);
                        }
                    }
                }
            }
            return result;
        }
        #endregion

        #region ILotusSupportEditInspector
        /// <summary>
        /// Возвращает объединенные описания общих свойств для инспектора.
        /// </summary>
        public CPropertyDesc[] GetPropertiesDesc()
        {
            if (_targets.Count == 0) return Array.Empty<CPropertyDesc>();

            var inspectors = _targets.OfType<ILotusSupportEditInspector>().ToArray();
            if (inspectors.Length == 0) return Array.Empty<CPropertyDesc>();

            var firstDescs = inspectors[0].GetPropertiesDesc();
            if (firstDescs is null || firstDescs.Length == 0) return Array.Empty<CPropertyDesc>();

            var otherMaps = new List<Dictionary<string, CPropertyDesc>>(inspectors.Length - 1);
            for (var i = 1; i < inspectors.Length; i++)
            {
                var descs = inspectors[i].GetPropertiesDesc() ?? Array.Empty<CPropertyDesc>();
                var map = new Dictionary<string, CPropertyDesc>(StringComparer.Ordinal);
                for (var j = 0; j < descs.Length; j++)
                {
                    var desc = descs[j];
                    if (desc is not null && !string.IsNullOrEmpty(desc.PropertyName) && !map.ContainsKey(desc.PropertyName))
                    {
                        map[desc.PropertyName] = desc;
                    }
                }
                otherMaps.Add(map);
            }

            var result = new List<CPropertyDesc>(firstDescs.Length);
            for (var i = 0; i < firstDescs.Length; i++)
            {
                var source = firstDescs[i];
                if (source is null || string.IsNullOrEmpty(source.PropertyName))
                {
                    continue;
                }

                var isCommon = true;
                var isHideInspector = source.IsHideInspector;
                var isReadOnly = source.IsReadOnly;
                var nestedMode = source.NestedMode;
                for (var mapIndex = 0; mapIndex < otherMaps.Count; mapIndex++)
                {
                    if (!otherMaps[mapIndex].TryGetValue(source.PropertyName, out var other))
                    {
                        isCommon = false;
                        break;
                    }

                    isHideInspector |= other.IsHideInspector;
                    isReadOnly |= other.IsReadOnly;
                    nestedMode = MergeNestedMode(nestedMode, other.NestedMode);
                }

                if (!isCommon)
                {
                    continue;
                }

                var copy = CopyPropertyDesc(source);
                copy.IsHideInspector = isHideInspector;
                copy.IsReadOnly = isReadOnly;
                copy.NestedMode = nestedMode;
                result.Add(copy);
            }

            return result.ToArray();
        }
        #endregion

        #region CustomTypeDescriptor overrides
        /// <summary>
        /// Динамически формирует и кэширует список общих свойств для всех объектов в наборе.
        /// Свойства считаются общими, если совпадают их имена и типы данных.
        /// </summary>
        public override PropertyDescriptorCollection GetProperties(Attribute[]? attributes)
        {
            if (_targets.Count == 0) return PropertyDescriptorCollection.Empty;

            var cacheKey = ComputeAttributesHash(attributes);
            if (_propertiesCache.TryGetValue(cacheKey, out var cached))
            {
                return cached;
            }

            var firstProps = TypeDescriptor.GetProperties(_targets[0], attributes)
                .Cast<PropertyDescriptor>()
                .ToList();

            if (firstProps.Count == 0)
            {
                _propertiesCache[cacheKey] = PropertyDescriptorCollection.Empty;
                return PropertyDescriptorCollection.Empty;
            }

            // Предварительно собираем словари свойств для всех остальных объектов
            var otherMaps = new List<Dictionary<string, PropertyDescriptor>>(_targets.Count - 1);
            for (var i = 1; i < _targets.Count; i++)
            {
                var props = TypeDescriptor.GetProperties(_targets[i], attributes)
                    .Cast<PropertyDescriptor>()
                    .ToDictionary(p => p.Name, p => p, StringComparer.Ordinal);
                otherMaps.Add(props);
            }

            var result = new List<MultiPropertyDescriptor>(firstProps.Count);
            foreach (var primaryProp in firstProps)
            {
                var targetPairs = new List<MultiPropertyDescriptor.TargetProperty>(_targets.Count)
                {
                    new(_targets[0], primaryProp)
                };
                var isCommon = true;
                for (var i = 0; i < otherMaps.Count; i++)
                {
                    if (!otherMaps[i].TryGetValue(primaryProp.Name, out var matchProp) ||
                        matchProp.PropertyType != primaryProp.PropertyType)
                    {
                        isCommon = false;
                        break;
                    }
                    targetPairs.Add(new MultiPropertyDescriptor.TargetProperty(_targets[i + 1], matchProp));
                }
                if (isCommon)
                {
                    result.Add(new MultiPropertyDescriptor(primaryProp, targetPairs));
                }
            }
            var collection = new PropertyDescriptorCollection(result.ToArray());
            _propertiesCache[cacheKey] = collection;
            return collection;
        }

        /// <summary>
        /// Возвращает коллекцию свойств для всех целевых объектов.
        /// </summary>
        /// <returns>Коллекция свойств.</returns>
        public override PropertyDescriptorCollection GetProperties() => GetProperties(null);

        /// <summary>
        /// Возвращает владельца свойства.
        /// </summary>
        /// <param name="pd">Свойство.</param>
        /// <returns>Владелец свойства.</returns>
        public override object GetPropertyOwner(PropertyDescriptor? pd) => this;
        
        /// <summary>
        /// Создаёт копию описания свойства, чтобы не изменять исходные объекты первого инспектора.
        /// </summary>
        /// <param name="source">Исходное описание свойства.</param>
        /// <returns>Копия описания свойства.</returns>
        private static CPropertyDesc CopyPropertyDesc(CPropertyDesc source)
        {
            return new CPropertyDesc
            {
                PropertyName = source.PropertyName,
                DisplayName = source.DisplayName,
                Description = source.Description,
                PropertyOrder = source.PropertyOrder,
                Category = source.Category,
                CategoryOrder = source.CategoryOrder,
                IsHideInspector = source.IsHideInspector,
                IsReadOnly = source.IsReadOnly,
                DefaultValue = source.DefaultValue,
                ListValues = source.ListValues,
                NestedMode = source.NestedMode
            };
        }

        /// <summary>
        /// Объединяет режимы вложенности: более строгий режим имеет приоритет.
        /// </summary>
        /// <param name="left">Первый режим.</param>
        /// <param name="right">Второй режим.</param>
        /// <returns>Итоговый режим.</returns>
        private static TInspectorNestedMode MergeNestedMode(TInspectorNestedMode left, TInspectorNestedMode right)
        {
            return GetNestedModeRank(left) >= GetNestedModeRank(right) ? left : right;
        }

        /// <summary>
        /// Возвращает строгость режима вложенности.
        /// </summary>
        /// <param name="mode">Режим показа.</param>
        /// <returns>Ранг строгости.</returns>
        private static int GetNestedModeRank(TInspectorNestedMode mode)
        {
            return mode switch
            {
                TInspectorNestedMode.Editor => 3,
                TInspectorNestedMode.Reference => 2,
                TInspectorNestedMode.Expand => 1,
                _ => 0
            };
        }

        /// <summary>
        /// Вычисляет хэш атрибутов.
        /// </summary>
        /// <param name="attributes">Атрибуты.</param>
        /// <returns>Хэш атрибутов.</returns>
        private static int ComputeAttributesHash(Attribute[]? attributes)
        {
            if (attributes is null || attributes.Length == 0) return 0;
            var hash = new HashCode();
            for (var i = 0; i < attributes.Length; i++)
            {
                hash.Add(attributes[i]);
            }
            return hash.ToHashCode();
        }
        #endregion
    }
    /**@}*/
}