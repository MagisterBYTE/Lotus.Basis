

using System.Collections.ObjectModel;
using System.ComponentModel;

namespace Lotus.Core.MvvmProject
{
    /// <summary>
    /// Визуальный режим строки состояния для цветовой индикации состояния приложения (по аналогии с Visual Studio).
    /// </summary>
    public enum LotusStatusBarMode
    {
        /// <summary>
        /// Обычный режим ожидания / готовности (нейтральный или базовый акцентный цвет).
        /// </summary>
        Ready = 0,

        /// <summary>
        /// Выполнение длительной операции, фонового расчета или загрузки (акцентный/оранжевый цвет).
        /// </summary>
        Busy = 1,

        /// <summary>
        /// Режим активного редактирования, отладки или симуляции.
        /// </summary>
        Active = 2,

        /// <summary>
        /// Предупреждение или наличие некритичных проблем.
        /// </summary>
        Warning = 3,

        /// <summary>
        /// Критическая ошибка в проекте или расчетах (красный цвет).
        /// </summary>
        Error = 4
    }

    /// <summary>
    /// Контракт дополнительного информационного слота в правой части строки состояния 
    /// (например, координаты курсора, масштаб, кодировка, количество выделенных элементов).
    /// </summary>
    public interface ILotusStatusSlot : INotifyPropertyChanged
    {
        /// <summary>
        /// Уникальный идентификатор слота (например, "Zoom", "CursorPosition", "SelectionCount").
        /// </summary>
        string Id { get; }

        /// <summary>
        /// Отображаемый текст в слоте.
        /// </summary>
        string Text { get; set; }

        /// <summary>
        /// Всплывающая подсказка при наведении на слот.
        /// </summary>
        string? ToolTip { get; set; }

        /// <summary>
        /// Ключ иконки (опционально).
        /// </summary>
        string? IconKey { get; set; }

        /// <summary>
        /// Порядок отображения слота слева направо в правой секции.
        /// </summary>
        int Order { get; }

        /// <summary>
        /// Видимость слота.
        /// </summary>
        bool IsVisible { get; set; }
    }

    /// <summary>
    /// Сервис управления строкой состояния рабочей среды.
    /// </summary>
    public interface ILotusStatusBarService : INotifyPropertyChanged
    {
        /// <summary>
        /// Текущий визуальный режим строки состояния (определяет цветовую схему фона/текста в UI).
        /// </summary>
        LotusStatusBarMode Mode { get; set; }

        /// <summary>
        /// Основной текст статуса в левой части панели (по умолчанию "Готово").
        /// </summary>
        string Message { get; set; }

        /// <summary>
        /// Признак отображения индикатора прогресса.
        /// </summary>
        bool IsProgressVisible { get; set; }

        /// <summary>
        /// Неопределенный прогресс (бегущая полоса, когда точный процент неизвестен).
        /// </summary>
        bool IsProgressIndeterminate { get; set; }

        /// <summary>
        /// Текущее значение прогресса (от 0.0 до 100.0).
        /// </summary>
        double ProgressValue { get; set; }

        /// <summary>
        /// Коллекция дополнительных информационных слотов в правой части строки состояния.
        /// </summary>
        ObservableCollection<ILotusStatusSlot> Slots { get; }

        /// <summary>
        /// Устанавливает сообщение и визуальный режим строки состояния.
        /// </summary>
        /// <param name="message">Текст сообщения.</param>
        /// <param name="mode">Визуальный режим раскраски.</param>
        void SetStatus(string message, LotusStatusBarMode mode = LotusStatusBarMode.Ready);

        /// <summary>
        /// Обновляет прогресс выполнения операции.
        /// </summary>
        /// <param name="value">Значение от 0 до 100.</param>
        /// <param name="message">Опциональное сообщение статуса.</param>
        void ReportProgress(double value, string? message = null);

        /// <summary>
        /// Скрывает прогресс-бар и возвращает строку состояния в режим Ready.
        /// </summary>
        /// <param name="readyMessage">Итоговое сообщение (по умолчанию "Готово").</param>
        void ClearProgress(string readyMessage = "Готово");

        /// <summary>
        /// Находит или создает информационный слот в правой части строки состояния.
        /// </summary>
        ILotusStatusSlot GetOrCreateSlot(string id, string initialText = "", int order = 0);

        /// <summary>
        /// Удаляет информационный слот по идентификатору.
        /// </summary>
        void RemoveSlot(string id);
    }
}

