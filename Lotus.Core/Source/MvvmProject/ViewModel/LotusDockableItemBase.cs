using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Lotus.Core.MvvmProject
{

    /// <summary>
    /// Базовая реализация прикрепляемого элемента рабочей области (документа или инструментальной панели).
    /// </summary>
    public abstract class LotusDockableItemBase : ILotusDockableItem
    {
        private string _title;
        private string? _toolTip;
        private string? _iconKey;
        private bool _isActive;
        private bool _isSelected;
        private bool _canClose = true;
        private bool _isDisposed;

        /// <summary>
        /// Инициализирует новый экземпляр прикрепляемого элемента.
        /// </summary>
        /// <param name="contentId">Уникальный идентификатор для раскладки (если null — генерируется автоматически).</param>
        /// <param name="title">Отображаемый заголовок вкладки.</param>
        protected LotusDockableItemBase(string? contentId = null, string title = "")
        {
            ContentId = string.IsNullOrWhiteSpace(contentId)
                ? $"{GetType().Name}_{Guid.NewGuid():N}"
                : contentId;
            _title = title;
        }

        /// <inheritdoc />
        public string ContentId { get; }

        /// <inheritdoc />
        public virtual string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        /// <inheritdoc />
        public virtual string? ToolTip
        {
            get => _toolTip;
            set => SetProperty(ref _toolTip, value);
        }

        /// <inheritdoc />
        public virtual string? IconKey
        {
            get => _iconKey;
            set => SetProperty(ref _iconKey, value);
        }

        /// <inheritdoc />
        public virtual bool IsActive
        {
            get => _isActive;
            set
            {
                if (SetProperty(ref _isActive, value))
                {
                    if (_isActive)
                    {
                        OnActivated();
                    }
                    else
                    {
                        OnDeactivated();
                    }
                }
            }
        }

        /// <inheritdoc />
        public virtual bool IsSelected
        {
            get => _isSelected;
            set => SetProperty(ref _isSelected, value);
        }

        /// <inheritdoc />
        public virtual bool CanClose
        {
            get => _canClose;
            protected set => SetProperty(ref _canClose, value);
        }

        /// <summary>
        /// Признак того, что объект уже освобожден.
        /// </summary>
        protected bool IsDisposed => _isDisposed;

        /// <inheritdoc />
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <inheritdoc />
        public virtual Task<bool> CanCloseAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult(CanClose);
        }

        /// <inheritdoc />
        public virtual void OnClosed()
        {
            Dispose();
        }

        /// <summary>
        /// Вызывается при получении фокуса элементом (IsActive == true).
        /// </summary>
        protected virtual void OnActivated()
        {
        }

        /// <summary>
        /// Вызывается при потере фокуса элементом (IsActive == false).
        /// </summary>
        protected virtual void OnDeactivated()
        {
        }

        /// <summary>
        /// Устанавливает значение свойства и уведомляет подписчиков об изменении.
        /// </summary>
        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
            {
                return false;
            }

            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        /// <summary>
        /// Вызывает событие <see cref="PropertyChanged"/>.
        /// </summary>
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Освобождает управляемые и неуправляемые ресурсы.
        /// </summary>
        protected virtual void Dispose(bool disposing)
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;
        }

        /// <inheritdoc />
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
