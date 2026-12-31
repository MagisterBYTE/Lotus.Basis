#if UNITY_2017_1_OR_NEWER
using System;

using UnityEngine;

namespace Lotus.Core
{
    /**
     * \defgroup CoreUnityInput Подсистема ввода Unity
     * \ingroup Core
     * \brief Подсистема ввода поддерживает абстрактный ввод независимо от источника данных и платформы
        (пользовательский ввод от мыши, клавиатуры, геймпада, сенсорного экрана или интерфейса пользователя).
        Также подсистема ввода поддерживает событийное информирование о событиях ввода через интерфейсы оповещения.
     * @{
     */
    /// <summary>
    /// Перечисление кнопок мыши для управления
    /// </summary>
    public enum TMouseButtonInput
    {
        /// <summary>
        /// Нет данных
        /// </summary>
        None = -1,

        /// <summary>
        /// Левая кнопка мыши
        /// </summary>
        Left = 0,

        /// <summary>
        /// Правая кнопка мыши
        /// </summary>
        Right = 1,

        /// <summary>
        /// Средняя кнопка мыши
        /// </summary>
        Middle = 2,

        /// <summary>
        /// Дополнительная кнопка «Вперёд» (Mouse 3)
        /// </summary>
        Forward = 3,

        /// <summary>
        /// Дополнительная кнопка «Назад» (Mouse 4)
        /// </summary>
        Back = 4
    }

    /// <summary>
    /// Тип последнего активного устройства ввода
    /// </summary>
    public enum TInputDeviceType
    {
        /// <summary>
        /// Не определено
        /// </summary>
        None,

        /// <summary>
        /// Клавиатура и/или мышь
        /// </summary>
        KeyboardMouse,

        /// <summary>
        /// Сенсорный экран
        /// </summary>
        Touch,

        /// <summary>
        /// Геймпад
        /// </summary>
        Gamepad
    }

    /// <summary>
    /// Фаза события указателя
    /// </summary>
    public enum TPointerPhase
    {
        /// <summary>
        /// Нажатие указателя
        /// </summary>
        Down,

        /// <summary>
        /// Удерживание указателя
        /// </summary>
        Press,

        /// <summary>
        /// Перемещение указателя
        /// </summary>
        Move,

        /// <summary>
        /// Отпускание указателя
        /// </summary>
        Up,

        /// <summary>
        /// Прокрутка колёсика / пинч
        /// </summary>
        Scroll
    }

    /// <summary>
    /// Данные события указателя (мышь или касание)
    /// </summary>
    public readonly struct TPointerEventData
    {
        /// <summary>
        /// Идентификатор указателя (0/1/2 для кнопок мыши или индекс/ID касания)
        /// </summary>
        public readonly int PointerId;

        /// <summary>
        /// Позиция указателя в экранных координатах (начало координат — верхний левый угол экрана)
        /// </summary>
        public readonly Vector2 Position;

        /// <summary>
        /// Нативная позиция указателя в экранных координатах Unity (начало координат — нижний левый угол экрана)
        /// </summary>
        public readonly Vector2 ScreenPosition;

        /// <summary>
        /// Смещение указателя за текущий кадр (в экранных координатах с началом в верхнем левом углу)
        /// </summary>
        public readonly Vector2 Delta;

        /// <summary>
        /// Дельта прокрутки (колёсико мыши или масштабирование)
        /// </summary>
        public readonly Vector2 ScrollDelta;

        /// <summary>
        /// Фаза события указателя
        /// </summary>
        public readonly TPointerPhase Phase;

        /// <summary>
        /// Признак того, что событие порождено сенсорным экраном
        /// </summary>
        public readonly bool IsTouch;

        /// <summary>
        /// Признак того, что указатель в момент события находился над элементом UI
        /// </summary>
        public readonly bool IsOverUI;

        /// <summary>
        /// Конструктор данных события указателя
        /// </summary>
        public TPointerEventData(
            int pointerId,
            Vector2 position,
            Vector2 screenPosition,
            Vector2 delta,
            TPointerPhase phase,
            bool isTouch = false,
            bool isOverUI = false,
            Vector2 scrollDelta = default)
        {
            PointerId = pointerId;
            Position = position;
            ScreenPosition = screenPosition;
            Delta = delta;
            ScrollDelta = scrollDelta;
            Phase = phase;
            IsTouch = isTouch;
            IsOverUI = isOverUI;
        }
    }

    /// <summary>
    /// Интерфейс для эмуляции клавиши или кнопки
    /// </summary>
    /// <remarks>
    /// Указанный интерфейс должен реализовать элемент пользовательского интерфейса для того, чтобы иметь возможность
    /// эмулировать ввод данных с клавиатуры или кнопок мыши
    /// </remarks>
    public interface ILotusVirtualButton
    {
        #region Properties
        /// <summary>
        /// Имя виртуальной кнопки
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Статус удержания нажатой кнопки
        /// </summary>
        bool IsButtonPressed { get; }

        /// <summary>
        /// Статус нажатия кнопки
        /// </summary>
        bool IsButtonDown { get; }

        /// <summary>
        /// Статус отпускания кнопки
        /// </summary>
        bool IsButtonUp { get; }
        #endregion
    }

    /// <summary>
    /// Интерфейс для эмуляции смещения/перемещения по одномерной оси
    /// </summary>
    /// <remarks>
    /// Указанный интерфейс должен реализовать элемент пользовательского интерфейса для того, чтобы иметь возможность
    /// эмулировать ввод данных с одномерных линейных перемещений (скролл мыши)
    /// </remarks>
    public interface ILotusVirtualAxis
    {
        #region Properties
        /// <summary>
        /// Имя виртуальной оси
        /// </summary>
        string Name { get; }
        #endregion

        #region Main methods
        /// <summary>
        /// Получение смещения/перемещения по оси
        /// </summary>
        /// <remarks>
        /// Перемещение/смещение всегда указывается в относительных единицах в диапазоне от [-1; 1]
        /// </remarks>
        /// <returns>Смещение/перемещение по оси</returns>
        float GetAxis();
        #endregion
    }

    /// <summary>
    /// Интерфейс для эмуляции смещения/перемещения по двумерной оси
    /// </summary>
    /// <remarks>
    /// Указанный интерфейс должен реализовать элемент пользовательского интерфейса для того, чтобы иметь возможность
    /// эмулировать ввод данных с двухмерных линейных перемещений (курсор мыши, гироскоп, виртуальный стик)
    /// </remarks>
    public interface ILotusVirtualJoystick
    {
        #region Properties
        /// <summary>
        /// Имя виртуального джойстика
        /// </summary>
        string Name { get; }
        #endregion

        #region Main methods
        /// <summary>
        /// Получение смещения/перемещения по осям
        /// </summary>
        /// <remarks>
        /// Перемещение/смещение всегда указывается в относительных единицах в диапазоне от [-1; 1]
        /// </remarks>
        /// <returns>Смещение/перемещение по осям</returns>
        Vector2 GetAxis();

        /// <summary>
        /// Получение смещения/перемещения по горизонтальной оси
        /// </summary>
        /// <returns>Смещение/перемещение по горизонтальной оси</returns>
        float GetAxisHorizontal();

        /// <summary>
        /// Получение смещения/перемещения по вертикальной оси
        /// </summary>
        /// <returns>Смещение/перемещение по вертикальной оси</returns>
        float GetAxisVertical();
        #endregion
    }

    /// <summary>
    /// Интерфейс для оповещения о нажатии указателя
    /// </summary>
    public interface ILotusPointerDown
    {
        /// <summary>
        /// Событие нажатия
        /// </summary>
        /// <param name="eventData">Данные события указателя</param>
        void PointerDown(in TPointerEventData eventData);
    }

    /// <summary>
    /// Интерфейс для оповещения о перемещении указателя
    /// </summary>
    public interface ILotusPointerMove
    {
        /// <summary>
        /// Событие перемещения
        /// </summary>
        /// <param name="eventData">Данные события указателя</param>
        void PointerMove(in TPointerEventData eventData);
    }

    /// <summary>
    /// Интерфейс для оповещения об удерживании указателя
    /// </summary>
    public interface ILotusPointerPress
    {
        /// <summary>
        /// Событие удерживания
        /// </summary>
        /// <param name="eventData">Данные события указателя</param>
        void PointerPress(in TPointerEventData eventData);
    }

    /// <summary>
    /// Интерфейс для оповещения об отпускании указателя
    /// </summary>
    public interface ILotusPointerUp
    {
        /// <summary>
        /// Событие отпускания
        /// </summary>
        /// <param name="eventData">Данные события указателя</param>
        void PointerUp(in TPointerEventData eventData);
    }

    /// <summary>
    /// Интерфейс для оповещения о прокрутке указателя (колёсико мыши)
    /// </summary>
    public interface ILotusPointerScroll
    {
        /// <summary>
        /// Событие прокрутки
        /// </summary>
        /// <param name="eventData">Данные события указателя</param>
        void PointerScroll(in TPointerEventData eventData);
    }
    /**@}*/
}
#endif
