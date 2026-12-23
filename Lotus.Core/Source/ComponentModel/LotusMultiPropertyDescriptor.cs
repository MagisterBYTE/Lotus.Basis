using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Lotus.Core
{
    /** \addtogroup CoreComponentModel
	*@{*/
    /// <summary>
    /// Дескриптор свойства для одновременного чтения, изменения и сброса значения одного и того же свойства у группы объектов.
    /// Поддерживает разнородные типы объектов за счет привязки индивидуального <see cref="PropertyDescriptor"/> к каждому объекту.
    /// </summary>
    public class MultiPropertyDescriptor : PropertyDescriptor
    {
        #region Inner types
        /// <summary>
        /// Связка целевого объекта и его дескриптора свойства.
        /// </summary>
        public readonly record struct TargetProperty(object Target, PropertyDescriptor Descriptor);
        #endregion

        #region Fields
        private readonly PropertyDescriptor _primaryDescriptor;
        private readonly IReadOnlyList<TargetProperty> _targets;
        private readonly bool _isReadOnly;
        #endregion

        #region Properties
        /// <summary>
        /// Возвращает <see langword="true"/>, если у целевых объектов значения данного свойства различаются.
        /// </summary>
        public bool HasDifferentValues
        {
            get
            {
                if (_targets.Count <= 1) return false;

                var firstValue = _targets[0].Descriptor.GetValue(_targets[0].Target);
                for (var i = 1; i < _targets.Count; i++)
                {
                    var currentValue = _targets[i].Descriptor.GetValue(_targets[i].Target);
                    if (!MultiValueComparer.Equals(firstValue, currentValue))
                    {
                        return true;
                    }
                }
                return false;
            }
        }

        /// <summary>
        /// Список целевых объектов и их дескрипторов свойств.
        /// </summary>
        public IReadOnlyList<TargetProperty> Targets => _targets;
        #endregion

        #region Override properties
        /// <inheritdoc />
        public override Type ComponentType => typeof(MultiObject);

        /// <inheritdoc />
        public override bool IsReadOnly => _isReadOnly;

        /// <inheritdoc />
        public override bool SupportsChangeEvents => true;

        /// <inheritdoc />
        public override Type PropertyType => _primaryDescriptor.PropertyType;

        /// <inheritdoc />
        public override string Category => _primaryDescriptor.Category;

        /// <inheritdoc />
        public override string DisplayName => _primaryDescriptor.DisplayName;

        /// <inheritdoc />
        public override string Description => _primaryDescriptor.Description;

        /// <inheritdoc />
        public override TypeConverter Converter => _primaryDescriptor.Converter;
        #endregion

        #region Constructor
        /// <summary>
        /// Инициализирует новый экземпляр <see cref="MultiPropertyDescriptor"/>.
        /// </summary>
        /// <param name="primaryDescriptor">Основной дескриптор свойства (для метаданных и атрибутов).</param>
        /// <param name="targets">Список пар (целевой объект, его дескриптор свойства).</param>
        public MultiPropertyDescriptor(
            PropertyDescriptor primaryDescriptor,
            IReadOnlyList<TargetProperty> targets)
            : base(
                primaryDescriptor?.Name ?? throw new ArgumentNullException(nameof(primaryDescriptor)),
                primaryDescriptor.Attributes.Cast<Attribute>().ToArray())
        {
            _primaryDescriptor = primaryDescriptor;
            _targets = targets ?? throw new ArgumentNullException(nameof(targets));
            _isReadOnly = _targets.Count == 0 || _targets.Any(t => t.Descriptor.IsReadOnly);
        }
        #endregion

        #region Override methods
        /// <summary>
        /// Возвращает общее значение свойства. Если значения у объектов различаются, возвращает <see langword="null"/>.
        /// </summary>
        /// <param name="component">Компонент-владелец (игнорируется, используются внутренние целевые объекты).</param>
        /// <returns>Общее значение свойства или <see langword="null"/> при расхождении значений.</returns>
        public override object? GetValue(object? component)
        {
            if (_targets.Count == 0) return null;

            var firstValue = _targets[0].Descriptor.GetValue(_targets[0].Target);
            for (var i = 1; i < _targets.Count; i++)
            {
                var currentValue = _targets[i].Descriptor.GetValue(_targets[i].Target);
                if (!MultiValueComparer.Equals(firstValue, currentValue))
                {
                    return null;
                }
            }

            return firstValue;
        }

        /// <summary>
        /// Устанавливает новое значение свойства для всех целевых объектов.
        /// </summary>
        /// <param name="component">Компонент-владелец.</param>
        /// <param name="value">Новое значение свойства.</param>
        public override void SetValue(object? component, object? value)
        {
            if (_isReadOnly) return;

            for (var i = 0; i < _targets.Count; i++)
            {
                var (target, descriptor) = _targets[i];
                if (!descriptor.IsReadOnly)
                {
                    descriptor.SetValue(target, value);
                }
            }

            OnValueChanged(component, EventArgs.Empty);
        }

        /// <summary>
        /// Определяет, можно ли сбросить значение свойства для всех целевых объектов.
        /// </summary>
        /// <param name="component">Компонент-владелец.</param>
        public override bool CanResetValue(object component)
        {
            if (_isReadOnly || _targets.Count == 0) return false;

            for (var i = 0; i < _targets.Count; i++)
            {
                var (target, descriptor) = _targets[i];
                if (!descriptor.IsReadOnly && descriptor.CanResetValue(target))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Сбрасывает значение свойства к состоянию по умолчанию для всех целевых объектов.
        /// </summary>
        /// <param name="component">Компонент-владелец.</param>
        public override void ResetValue(object component)
        {
            if (_isReadOnly) return;

            for (var i = 0; i < _targets.Count; i++)
            {
                var (target, descriptor) = _targets[i];
                if (descriptor.CanResetValue(target))
                {
                    descriptor.ResetValue(target);
                }
            }

            OnValueChanged(component, EventArgs.Empty);
        }

        /// <summary>
        /// Определяет, должно ли значение свойства сериализоваться.
        /// </summary>
        /// <param name="component">Проверяемый объект.</param>
        /// <returns>Всегда <see langword="false"/> для исключения дублирования данных.</returns>
        public override bool ShouldSerializeValue(object component) => false;
        #endregion
    }
    /**@}*/
}