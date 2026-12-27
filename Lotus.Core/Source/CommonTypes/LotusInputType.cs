using System;

namespace Lotus.Core
{
    /** \addtogroup CoreCommonTypes
    *@{*/
    /// <summary>
    /// Тип кнопки у мыши.
    /// </summary>
    public enum TMouseButton
    {
        /// <summary>
        /// Левая кнопка мыши.
        /// </summary>
        Left = 1,

        /// <summary>
        /// Правая кнопка мыши.
        /// </summary>
        Right = 2,

        /// <summary>
        /// Средняя кнопка мыши.
        /// </summary>
        Middle = 4
    }

    /// <summary>
    /// Выбор типа кнопки у мыши.
    /// </summary>
    public enum TMouseButtonSelect
    {
        /// <summary>
        /// Выбор отсутствует.
        /// </summary>
        None = 0,

        /// <summary>
        /// Левая кнопка мыши.
        /// </summary>
        Left = 1,

        /// <summary>
        /// Правая кнопка мыши.
        /// </summary>
        Right = 2,

        /// <summary>
        /// Средняя кнопка мыши.
        /// </summary>
        Middle = 4
    }

    /// <summary>
    /// Набор кнопок у мыши.
    /// </summary>
    [Flags]
    public enum TMouseButtonSet
    {
        /// <summary>
        /// Выбор отсутствует.
        /// </summary>
        None = 0,

        /// <summary>
        /// Левая кнопка мыши.
        /// </summary>
        Left = 1,

        /// <summary>
        /// Правая кнопка мыши.
        /// </summary>
        Right = 2,

        /// <summary>
        /// Средняя кнопка мыши.
        /// </summary>
        Middle = 4
    }

    /// <summary>
    /// Курсор.
    /// </summary>
    public enum TCursor
    {
        /// <summary>
        /// Обычная стрелка.
        /// </summary>
        Arrow,

        /// <summary>
        /// Крестик.
        /// </summary>
        Cross,

        /// <summary>
        /// Рука.
        /// </summary>
        Hand,

        /// <summary>
        /// Помощь.
        /// </summary>
        Help,

        /// <summary>
        /// Курсор который указывает на недоступность определенной области для данной операции.
        /// </summary>
        No,

        /// <summary>
        /// Специальный невидимый курсор.
        /// </summary>
        None,

        /// <summary>
        /// Курсор в виде ручки.
        /// </summary>
        Pen,

        /// <summary>
        /// Курсор изменения размера, состоящий из четырех соединенных стрелок, указывающих вверх, вниз, влево и вправо.
        /// </summary>
        SizeAll,

        /// <summary>
        /// Курсор двунаправленный (северо-восток — юго-запад) изменения размера.
        /// </summary>
        SizeNESW,

        /// <summary>
        /// Курсор двунаправленный (вверх-вниз) изменения размера.
        /// </summary>
        SizeNS,

        /// <summary>
        /// Курсор двунаправленный (северо-запад — юго-восток) изменения размера.
        /// </summary>
        SizeNWSE,

        /// <summary>
        /// Курсор двунаправленный (влево-вправо) изменения размера.
        /// </summary>
        SizeWE
    }

    /// <summary>
    /// Клавиша клавиатуры.
    /// </summary>
    public enum TKey
    {
        /// <summary>
        /// Клавиша A.
        /// </summary>
        A,

        /// <summary>
        /// Клавиша B.
        /// </summary>
        B,

        /// <summary>
        /// Клавиша C.
        /// </summary>
        C,

        /// <summary>
        /// Клавиша D.
        /// </summary>
        D,

        /// <summary>
        /// Клавиша E.
        /// </summary>
        E,

        /// <summary>
        /// Клавиша F.
        /// </summary>
        F,

        /// <summary>
        /// Клавиша G.
        /// </summary>
        G,

        /// <summary>
        /// Клавиша H.
        /// </summary>
        H,

        /// <summary>
        /// Клавиша I.
        /// </summary>
        I,

        /// <summary>
        /// Клавиша J.
        /// </summary>
        J,

        /// <summary>
        /// Клавиша K.
        /// </summary>
        K,

        /// <summary>
        /// Клавиша L.
        /// </summary>
        L,

        /// <summary>
        /// Клавиша M.
        /// </summary>
        M,

        /// <summary>
        /// Клавиша N.
        /// </summary>
        N,

        /// <summary>
        /// Клавиша O.
        /// </summary>
        O,

        /// <summary>
        /// Клавиша P.
        /// </summary>
        P,

        /// <summary>
        /// Клавиша Q.
        /// </summary>
        Q,

        /// <summary>
        /// Клавиша R.
        /// </summary>
        R,

        /// <summary>
        /// Клавиша S.
        /// </summary>
        S,

        /// <summary>
        /// Клавиша T.
        /// </summary>
        T,

        /// <summary>
        /// Клавиша U.
        /// </summary>
        U,

        /// <summary>
        /// Клавиша V.
        /// </summary>
        V,

        /// <summary>
        /// Клавиша W.
        /// </summary>
        W,

        /// <summary>
        /// Клавиша X.
        /// </summary>
        X,

        /// <summary>
        /// Клавиша Y.
        /// </summary>
        Y,

        /// <summary>
        /// Клавиша Z.
        /// </summary>
        Z,

        /// <summary>
        /// Цифра 0 основного блока.
        /// </summary>
        D0,

        /// <summary>
        /// Цифра 1 основного блока.
        /// </summary>
        D1,

        /// <summary>
        /// Цифра 2 основного блока.
        /// </summary>
        D2,

        /// <summary>
        /// Цифра 3 основного блока.
        /// </summary>
        D3,

        /// <summary>
        /// Цифра 4 основного блока.
        /// </summary>
        D4,

        /// <summary>
        /// Цифра 5 основного блока.
        /// </summary>
        D5,

        /// <summary>
        /// Цифра 6 основного блока.
        /// </summary>
        D6,

        /// <summary>
        /// Цифра 7 основного блока.
        /// </summary>
        D7,

        /// <summary>
        /// Цифра 8 основного блока.
        /// </summary>
        D8,

        /// <summary>
        /// Цифра 9 основного блока.
        /// </summary>
        D9,

        /// <summary>
        /// Цифра 0 цифровой клавиатуры.
        /// </summary>
        NumPad0,

        /// <summary>
        /// Цифра 1 цифровой клавиатуры.
        /// </summary>
        NumPad1,

        /// <summary>
        /// Цифра 2 цифровой клавиатуры.
        /// </summary>
        NumPad2,

        /// <summary>
        /// Цифра 3 цифровой клавиатуры.
        /// </summary>
        NumPad3,

        /// <summary>
        /// Цифра 4 цифровой клавиатуры.
        /// </summary>
        NumPad4,

        /// <summary>
        /// Цифра 5 цифровой клавиатуры.
        /// </summary>
        NumPad5,

        /// <summary>
        /// Цифра 6 цифровой клавиатуры.
        /// </summary>
        NumPad6,

        /// <summary>
        /// Цифра 7 цифровой клавиатуры.
        /// </summary>
        NumPad7,

        /// <summary>
        /// Цифра 8 цифровой клавиатуры.
        /// </summary>
        NumPad8,

        /// <summary>
        /// Цифра 9 цифровой клавиатуры.
        /// </summary>
        NumPad9,

        /// <summary>
        /// Функциональная клавиша F1.
        /// </summary>
        F1,

        /// <summary>
        /// Функциональная клавиша F2.
        /// </summary>
        F2,

        /// <summary>
        /// Функциональная клавиша F3.
        /// </summary>
        F3,

        /// <summary>
        /// Функциональная клавиша F4.
        /// </summary>
        F4,

        /// <summary>
        /// Функциональная клавиша F5.
        /// </summary>
        F5,

        /// <summary>
        /// Функциональная клавиша F6.
        /// </summary>
        F6,

        /// <summary>
        /// Функциональная клавиша F7.
        /// </summary>
        F7,

        /// <summary>
        /// Функциональная клавиша F8.
        /// </summary>
        F8,

        /// <summary>
        /// Функциональная клавиша F9.
        /// </summary>
        F9,

        /// <summary>
        /// Функциональная клавиша F10.
        /// </summary>
        F10,

        /// <summary>
        /// Функциональная клавиша F11.
        /// </summary>
        F11,

        /// <summary>
        /// Функциональная клавиша F12.
        /// </summary>
        F12,

        /// <summary>
        /// Клавиша Escape.
        /// </summary>
        Escape,

        /// <summary>
        /// Клавиша Tab.
        /// </summary>
        Tab,

        /// <summary>
        /// Клавиша ввод.
        /// </summary>
        Enter,

        /// <summary>
        /// Пробел.
        /// </summary>
        Space,

        /// <summary>
        /// Клавиша Backspace.
        /// </summary>
        Backspace,

        /// <summary>
        /// Клавиша Insert.
        /// </summary>
        Insert,

        /// <summary>
        /// Клавиша Delete.
        /// </summary>
        Delete,

        /// <summary>
        /// Клавиша Home.
        /// </summary>
        Home,

        /// <summary>
        /// Клавиша End.
        /// </summary>
        End,

        /// <summary>
        /// Клавиша PageUp.
        /// </summary>
        PageUp,

        /// <summary>
        /// Клавиша PageDown.
        /// </summary>
        PageDown,

        /// <summary>
        /// Стрелка влево.
        /// </summary>
        LeftArrow,

        /// <summary>
        /// Стрелка вправо.
        /// </summary>
        RightArrow,

        /// <summary>
        /// Стрелка вверх.
        /// </summary>
        UpArrow,

        /// <summary>
        /// Стрелка вниз.
        /// </summary>
        DownArrow,

        /// <summary>
        /// Левый контрол.
        /// </summary>
        LeftControl,

        /// <summary>
        /// Правый контрол.
        /// </summary>
        RightControl,

        /// <summary>
        /// Левый Shift.
        /// </summary>
        LeftShift,

        /// <summary>
        /// Правый Shift.
        /// </summary>
        RightShift,

        /// <summary>
        /// Левый Alt.
        /// </summary>
        LeftAlt,

        /// <summary>
        /// Правый Alt.
        /// </summary>
        RightAlt
    }
    /**@}*/
}