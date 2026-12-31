using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Lotus.Core.MvvmProject
{
    /// <summary>
    /// Базовый интерфейс для любого прикрепляемого элемента рабочей области (документа или инструментальной панели).
    /// </summary>
    public interface ILotusDockableItem : INotifyPropertyChanged, IDisposable
    {
        /// <summary>
        /// Уникальный идентификатор экземпляра элемента в рамках сессии или раскладки.
        /// </summary>
        string ContentId { get; }

        /// <summary>
        /// Отображаемый заголовок вкладки.
        /// </summary>
        string Title { get; set; }

        /// <summary>
        /// Всплывающая подсказка при наведении на вкладку (например, полный путь к файлу).
        /// </summary>
        string? ToolTip { get; set; }

        /// <summary>
        /// Ключ или ресурс иконки (платформенно-независимый идентификатор для резолвинга в WPF/Avalonia).
        /// </summary>
        string? IconKey { get; set; }

        /// <summary>
        /// Признак того, что элемент в данный момент активен (в фокусе).
        /// </summary>
        bool IsActive { get; set; }

        /// <summary>
        /// Признак того, что элемент выбран в своей группе вкладок.
        /// </summary>
        bool IsSelected { get; set; }

        /// <summary>
        /// Разрешено ли пользователю закрывать этот элемент.
        /// </summary>
        bool CanClose { get; }

        /// <summary>
        /// Вызывается перед закрытием элемента. Возвращает false, если закрытие нужно отменить 
        /// (например, пользователь нажал «Отмена» в диалоге сохранения).
        /// </summary>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <returns>True, если элемент можно безопасно закрыть; иначе False.</returns>
        Task<bool> CanCloseAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Вызывается при окончательном закрытии элемента для освобождения ресурсов и отписки от событий.
        /// </summary>
        void OnClosed();
    }
}
