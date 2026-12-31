using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Lotus.Core.MvvmProject
{
    /// <summary>
    /// Реализация информационного слота в правой части строки состояния.
    /// </summary>
    public class LotusStatusSlot : ILotusStatusSlot
    {
        private string _text;
        private string? _toolTip;
        private string? _iconKey;
        private bool _isVisible = true;

        /// <summary>
        /// Инициализирует новый экземпляр информационного слота.
        /// </summary>
        public LotusStatusSlot(string id, string text = "", int order = 0)
        {
            Id = id ?? throw new ArgumentNullException(nameof(id));
            _text = text;
            Order = order;
        }

        /// <inheritdoc />
        public string Id { get; }

        /// <inheritdoc />
        public string Text
        {
            get => _text;
            set => SetProperty(ref _text, value);
        }

        /// <inheritdoc />
        public string? ToolTip
        {
            get => _toolTip;
            set => SetProperty(ref _toolTip, value);
        }

        /// <inheritdoc />
        public string? IconKey
        {
            get => _iconKey;
            set => SetProperty(ref _iconKey, value);
        }

        /// <inheritdoc />
        public int Order { get; }

        /// <inheritdoc />
        public bool IsVisible
        {
            get => _isVisible;
            set => SetProperty(ref _isVisible, value);
        }

        /// <inheritdoc />
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Устанавливает значение свойства и уведомляет подписчиков.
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
    }

    /// <summary>
    /// Реализация сервиса управления строкой состояния рабочей среды.
    /// </summary>
    public class LotusStatusBarService : ILotusStatusBarService
    {
        private LotusStatusBarMode _mode = LotusStatusBarMode.Ready;
        private string _message = "Готово";
        private bool _isProgressVisible;
        private bool _isProgressIndeterminate;
        private double _progressValue;

        /// <summary>
        /// Инициализирует новый экземпляр сервиса строки состояния.
        /// </summary>
        public LotusStatusBarService()
        {
            Slots = new ObservableCollection<ILotusStatusSlot>();
        }

        /// <inheritdoc />
        public LotusStatusBarMode Mode
        {
            get => _mode;
            set => SetProperty(ref _mode, value);
        }

        /// <inheritdoc />
        public string Message
        {
            get => _message;
            set => SetProperty(ref _message, value);
        }

        /// <inheritdoc />
        public bool IsProgressVisible
        {
            get => _isProgressVisible;
            set => SetProperty(ref _isProgressVisible, value);
        }

        /// <inheritdoc />
        public bool IsProgressIndeterminate
        {
            get => _isProgressIndeterminate;
            set => SetProperty(ref _isProgressIndeterminate, value);
        }

        /// <inheritdoc />
        public double ProgressValue
        {
            get => _progressValue;
            set => SetProperty(ref _progressValue, Math.Clamp(value, 0.0, 100.0));
        }

        /// <inheritdoc />
        public ObservableCollection<ILotusStatusSlot> Slots { get; }

        /// <inheritdoc />
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <inheritdoc />
        public void SetStatus(string message, LotusStatusBarMode mode = LotusStatusBarMode.Ready)
        {
            Message = message;
            Mode = mode;
        }

        /// <inheritdoc />
        public void ReportProgress(double value, string? message = null)
        {
            IsProgressIndeterminate = false;
            IsProgressVisible = true;
            ProgressValue = value;
            Mode = LotusStatusBarMode.Busy;

            if (!string.IsNullOrWhiteSpace(message))
            {
                Message = message;
            }
        }

        /// <inheritdoc />
        public void ClearProgress(string readyMessage = "Готово")
        {
            IsProgressVisible = false;
            IsProgressIndeterminate = false;
            ProgressValue = 0.0;
            Message = readyMessage;
            Mode = LotusStatusBarMode.Ready;
        }

        /// <inheritdoc />
        public ILotusStatusSlot GetOrCreateSlot(string id, string initialText = "", int order = 0)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("Идентификатор слота не может быть пустым.", nameof(id));
            }

            var existing = Slots.FirstOrDefault(s => string.Equals(s.Id, id, StringComparison.OrdinalIgnoreCase));
            if (existing != null)
            {
                if (!string.IsNullOrEmpty(initialText))
                {
                    existing.Text = initialText;
                }

                return existing;
            }

            var slot = new LotusStatusSlot(id, initialText, order);
            var index = 0;
            while (index < Slots.Count && Slots[index].Order <= order)
            {
                index++;
            }

            Slots.Insert(index, slot);
            return slot;
        }

        /// <inheritdoc />
        public void RemoveSlot(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return;
            }

            var existing = Slots.FirstOrDefault(s => string.Equals(s.Id, id, StringComparison.OrdinalIgnoreCase));
            if (existing != null)
            {
                Slots.Remove(existing);
            }
        }

        /// <summary>
        /// Устанавливает значение свойства и уведомляет подписчиков.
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
    }
}
