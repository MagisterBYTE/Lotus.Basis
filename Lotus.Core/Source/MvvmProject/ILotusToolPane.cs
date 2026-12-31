using System;
using System.Collections.Generic;
using System.Text;

namespace Lotus.Core.MvvmProject
{
    /// <summary>
    /// Предпочитаемая сторона прикрепления инструментальной панели при первичной инициализации раскладки.
    /// </summary>
    public enum LotusDockSide
    {
        /// <summary>
        /// Левая панель (обычно для обозревателя проекта или палитры элементов).
        /// </summary>
        Left = 0,

        /// <summary>
        /// Правая панель (обычно для инспектора свойств).
        /// </summary>
        Right = 1,

        /// <summary>
        /// Нижняя панель (обычно для лога, вывода или списка ошибок).
        /// </summary>
        Bottom = 2,

        /// <summary>
        /// Верхняя панель.
        /// </summary>
        Top = 3,

        /// <summary>
        /// Плавающее окно.
        /// </summary>
        Floating = 4
    }

    /// <summary>
    /// Интерфейс инструментальной панели рабочей среды (Обозреватель проекта, Инспектор свойств, Лог и т.д.).
    /// </summary>
    public interface ILotusToolPane : ILotusDockableItem
    {
        /// <summary>
        /// Сторона прикрепления по умолчанию (используется при создании дефолтной раскладки).
        /// </summary>
        LotusDockSide PreferredSide { get; }

        /// <summary>
        /// Желаемая начальная ширина панели в пикселях (для Left / Right).
        /// </summary>
        double PreferredWidth { get; }

        /// <summary>
        /// Желаемая начальная высота панели в пикселях (для Top / Bottom).
        /// </summary>
        double PreferredHeight { get; }

        /// <summary>
        /// Видима ли панель в интерфейсе в данный момент (позволяет скрывать/показывать через меню «Вид»).
        /// </summary>
        bool IsVisible { get; set; }

        /// <summary>
        /// Находится ли панель в свернутом состоянии (AutoHide / прикреплена к краю окна).
        /// </summary>
        bool IsAutoHidden { get; set; }
    }
}
