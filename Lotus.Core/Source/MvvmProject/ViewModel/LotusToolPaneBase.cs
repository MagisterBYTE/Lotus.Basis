using System;
using System.Collections.Generic;
using System.Text;

namespace Lotus.Core.MvvmProject
{
    /// <summary>
    /// Базовая реализация инструментальной панели рабочей среды (Обозреватель проекта, Инспектор свойств, Лог и т.д.).
    /// </summary>
    public abstract class LotusToolPaneBase : LotusDockableItemBase, ILotusToolPane
    {
        private LotusDockSide _preferredSide;
        private double _preferredWidth;
        private double _preferredHeight;
        private bool _isVisible;
        private bool _isAutoHidden;

        /// <summary>
        /// Инициализирует новый экземпляр инструментальной панели.
        /// </summary>
        /// <param name="contentId">Фиксированный уникальный идентификатор панели для сохранения раскладки.</param>
        /// <param name="title">Отображаемый заголовок панели.</param>
        /// <param name="preferredSide">Предпочитаемая сторона прикрепления по умолчанию.</param>
        /// <param name="preferredWidth">Начальная ширина панели в пикселях (для Left / Right).</param>
        /// <param name="preferredHeight">Начальная высота панели в пикселях (для Top / Bottom).</param>
        /// <param name="isVisible">Видима ли панель при старте.</param>
        protected LotusToolPaneBase(
            string contentId,
            string title,
            LotusDockSide preferredSide = LotusDockSide.Left,
            double preferredWidth = 280.0,
            double preferredHeight = 200.0,
            bool isVisible = true)
            : base(contentId, title)
        {
            _preferredSide = preferredSide;
            _preferredWidth = preferredWidth;
            _preferredHeight = preferredHeight;
            _isVisible = isVisible;

            // По умолчанию системные инструментальные панели при закрытии пользователем скрываются (IsVisible = false),
            // а не удаляются из рабочей среды окончательно.
            CanClose = false;
        }

        /// <inheritdoc />
        public LotusDockSide PreferredSide
        {
            get => _preferredSide;
            protected set => SetProperty(ref _preferredSide, value);
        }

        /// <inheritdoc />
        public double PreferredWidth
        {
            get => _preferredWidth;
            protected set => SetProperty(ref _preferredWidth, value);
        }

        /// <inheritdoc />
        public double PreferredHeight
        {
            get => _preferredHeight;
            protected set => SetProperty(ref _preferredHeight, value);
        }

        /// <inheritdoc />
        public virtual bool IsVisible
        {
            get => _isVisible;
            set
            {
                if (SetProperty(ref _isVisible, value))
                {
                    OnVisibilityChanged(_isVisible);
                }
            }
        }

        /// <inheritdoc />
        public virtual bool IsAutoHidden
        {
            get => _isAutoHidden;
            set => SetProperty(ref _isAutoHidden, value);
        }

        /// <summary>
        /// Делает панель видимой, разворачивает её из свернутого состояния и переводит в фокус.
        /// </summary>
        public virtual void Show()
        {
            IsVisible = true;
            IsAutoHidden = false;
            IsSelected = true;
            IsActive = true;
        }

        /// <summary>
        /// Скрывает панель в интерфейсе.
        /// </summary>
        public virtual void Hide()
        {
            IsActive = false;
            IsVisible = false;
        }

        /// <summary>
        /// Вызывается при изменении видимости панели.
        /// </summary>
        protected virtual void OnVisibilityChanged(bool isVisible)
        {
        }
    }
}
