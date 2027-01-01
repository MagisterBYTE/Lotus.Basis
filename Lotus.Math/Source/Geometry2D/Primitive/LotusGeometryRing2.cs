using System;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Lotus.Maths
{
    /** \addtogroup MathGeometry2D
    *@{*/
    /// <summary>
    /// Структура кольца (аннулуса) в двухмерном пространстве.
    /// </summary>
    /// <typeparam name="TNumber">Числовой тип координат центра и диаметров.</typeparam>
    /// <remarks>
    /// Неизменяемая обобщённая реализация кольца в двухмерном пространстве на базе Generic Math,
    /// задаваемая центром (<see cref="Center"/>), внутренним (<see cref="InnerDiameter"/>) и внешним (<see cref="OuterDiameter"/>) диаметрами.
    /// </remarks>
    [Serializable]
    [StructLayout(LayoutKind.Sequential)]
    public readonly struct Ring2<TNumber> : IEquatable<Ring2<TNumber>>, IComparable<Ring2<TNumber>>, ISpanFormattable
        where TNumber : unmanaged, INumber<TNumber>
    {
        #region Const
        /// <summary>
        /// Единичное кольцо с центром в начале координат, внутренним диаметром 1 и внешним диаметром 2.
        /// </summary>
        public static readonly Ring2<TNumber> Unit = new(Vector2<TNumber>.Zero, TNumber.One, TNumber.CreateChecked(2));

        /// <summary>
        /// Пустое кольцо в начале координат с нулевыми диаметрами.
        /// </summary>
        public static readonly Ring2<TNumber> Empty = new(Vector2<TNumber>.Zero, TNumber.Zero, TNumber.Zero);
        #endregion

        #region Static fields
        /// <summary>
        /// Текстовый формат отображения параметров кольца.
        /// </summary>
        public static string ToStringFormat = "Center = {0:0.00}, {1:0.00}; InnerD = {2:0.00}; OuterD = {3:0.00}";

        /// <summary>
        /// Текстовый формат отображения только значений параметров кольца.
        /// </summary>
        public static string ToStringFormatValue = "{0:0.00}; {1:0.00}; {2:0.00}; {3:0.00}";
        #endregion

        #region Static methods
        /// <summary>
        /// Создание кольца по центру, внутреннему и внешнему радиусам.
        /// </summary>
        /// <param name="center">Центр кольца.</param>
        /// <param name="innerRadius">Внутренний радиус кольца.</param>
        /// <param name="outerRadius">Внешний радиус кольца.</param>
        /// <returns>Кольцо, созданное по центру, внутреннему и внешнему радиусам.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Ring2<TNumber> FromRadii(in Vector2<TNumber> center, TNumber innerRadius, TNumber outerRadius)
        {
            var two = TNumber.CreateChecked(2);
            return new Ring2<TNumber>(center, innerRadius * two, outerRadius * two);
        }

        /// <summary>
        /// Создание кольца по центру, внутреннему диаметру и толщине стенки.
        /// </summary>
        /// <param name="center">Центр кольца.</param>
        /// <param name="innerDiameter">Внутренний диаметр кольца.</param>
        /// <param name="thickness">Толщина стенки кольца.</param>
        /// <returns>Кольцо, созданное по центру, внутреннему диаметру и толщине стенки.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Ring2<TNumber> FromInnerDiameterAndThickness(in Vector2<TNumber> center, TNumber innerDiameter, TNumber thickness)
        {
            var two = TNumber.CreateChecked(2);
            return new Ring2<TNumber>(center, innerDiameter, innerDiameter + (two * thickness));
        }

        /// <summary>
        /// Создание кольца по центру, внешнему диаметру и толщине стенки.
        /// </summary>
        /// <param name="center">Центр кольца.</param>
        /// <param name="outerDiameter">Внешний диаметр кольца.</param>
        /// <param name="thickness">Толщина стенки кольца.</param>
        /// <returns>Кольцо, созданное по центру, внешнему диаметру и толщине стенки.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Ring2<TNumber> FromOuterDiameterAndThickness(in Vector2<TNumber> center, TNumber outerDiameter, TNumber thickness)
        {
            var two = TNumber.CreateChecked(2);
            var innerDiameter = TNumber.Max(TNumber.Zero, outerDiameter - (two * thickness));
            return new Ring2<TNumber>(center, innerDiameter, outerDiameter);
        }

        /// <summary>
        /// Создание кольца из двух концентрических окружностей (меньшая становится внутренней, большая — внешней).
        /// </summary>
        /// <param name="a">Первая окружность.</param>
        /// <param name="b">Вторая окружность.</param>
        /// <returns>Кольцо, созданное из двух концентрических окружностей.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Ring2<TNumber> FromCircles(in Circle2<TNumber> a, in Circle2<TNumber> b)
        {
            var two = TNumber.CreateChecked(2);
            var minR = TNumber.Min(a.Radius, b.Radius);
            var maxR = TNumber.Max(a.Radius, b.Radius);
            return new Ring2<TNumber>(a.Center, minR * two, maxR * two);
        }

        /// <summary>
        /// Линейная интерполяция двух колец.
        /// </summary>
        /// <param name="from">Начальное кольцо.</param>
        /// <param name="to">Конечное кольцо.</param>
        /// <param name="time">Время интерполяции (0.0 - 1.0).</param>
        /// <returns>Интерполированное кольцо.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Ring2<TNumber> Lerp(in Ring2<TNumber> from, in Ring2<TNumber> to, double time)
        {
            var center = Vector2<TNumber>.Lerp(in from.Center, in to.Center, time);
            var inFrom = double.CreateChecked(from.InnerDiameter);
            var inTo = double.CreateChecked(to.InnerDiameter);
            var outFrom = double.CreateChecked(from.OuterDiameter);
            var outTo = double.CreateChecked(to.OuterDiameter);

            return new Ring2<TNumber>(
                center,
                TNumber.CreateChecked(inFrom + ((inTo - inFrom) * time)),
                TNumber.CreateChecked(outFrom + ((outTo - outFrom) * time)));
        }

        /// <summary>
        /// Аппроксимация равенства двух колец.
        /// </summary>
        /// <param name="a">Первое кольцо для сравнения.</param>
        /// <param name="b">Второе кольцо для сравнения.</param>
        /// <param name="epsilon">Погрешность.</param>
        /// <returns>Признак приблизительного равенства двух колец.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Approximately(in Ring2<TNumber> a, in Ring2<TNumber> b, double epsilon = 0.001)
        {
            return Vector2<TNumber>.Approximately(in a.Center, in b.Center, epsilon) &&
                   Math.Abs(double.CreateChecked(a.InnerDiameter) - double.CreateChecked(b.InnerDiameter)) < epsilon &&
                   Math.Abs(double.CreateChecked(a.OuterDiameter) - double.CreateChecked(b.OuterDiameter)) < epsilon;
        }

        /// <summary>
        /// Десериализация кольца из строки формата "CenterX;CenterY;InnerDiameter;OuterDiameter".
        /// </summary>
        /// <param name="data">Строка для десериализации.</param>
        /// <returns>Кольцо, десериализованное из строки.</param>
        /// <exception cref="FormatException">Выбрасывается, если строка имеет некорректный формат.</exception>
        public static Ring2<TNumber> DeserializeFromString(ReadOnlySpan<char> data)
        {
            if (data.IsEmpty)
            {
                return Empty;
            }

            Span<Range> ranges = stackalloc Range[5];
            var count = data.Split(ranges, ';', StringSplitOptions.TrimEntries);
            if (count != 4)
            {
                throw new FormatException($"Некорректный формат строки кольца: '{data}'. Ожидалось 4 значения через ';'.");
            }

            var cx = TNumber.Parse(data[ranges[0]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var cy = TNumber.Parse(data[ranges[1]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var innerD = TNumber.Parse(data[ranges[2]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var outerD = TNumber.Parse(data[ranges[3]], NumberStyles.Any, CultureInfo.InvariantCulture);

            return new Ring2<TNumber>(new Vector2<TNumber>(cx, cy), innerD, outerD);
        }
        #endregion

        #region Fields
        /// <summary>
        /// Центр кольца.
        /// </summary>
        public readonly Vector2<TNumber> Center;

        /// <summary>
        /// Внутренний диаметр кольца.
        /// </summary>
        public readonly TNumber InnerDiameter;

        /// <summary>
        /// Внешний диаметр кольца.
        /// </summary>
        public readonly TNumber OuterDiameter;
        #endregion

        #region Properties
        /// <summary>
        /// Внутренний радиус кольца (InnerDiameter / 2).
        /// </summary>
        public TNumber InnerRadius
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => TNumber.CreateChecked(double.CreateChecked(InnerDiameter) * 0.5);
        }

        /// <summary>
        /// Внешний радиус кольца (OuterDiameter / 2).
        /// </summary>
        public TNumber OuterRadius
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => TNumber.CreateChecked(double.CreateChecked(OuterDiameter) * 0.5);
        }

        /// <summary>
        /// Средний диаметр кольца ((InnerDiameter + OuterDiameter) / 2).
        /// </summary>
        public TNumber MeanDiameter
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => TNumber.CreateChecked((double.CreateChecked(InnerDiameter) + double.CreateChecked(OuterDiameter)) * 0.5);
        }

        /// <summary>
        /// Средний радиус кольца ((InnerRadius + OuterRadius) / 2).
        /// </summary>
        public TNumber MeanRadius
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => TNumber.CreateChecked(double.CreateChecked(MeanDiameter) * 0.5);
        }

        /// <summary>
        /// Толщина (ширина) стенки кольца: (OuterDiameter - InnerDiameter) / 2.
        /// </summary>
        public TNumber Thickness
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => TNumber.CreateChecked((double.CreateChecked(OuterDiameter) - double.CreateChecked(InnerDiameter)) * 0.5);
        }

        /// <summary>
        /// Признак вырожденного (пустого) кольца (толщина &lt;= 0 или внешний диаметр &lt;= 0).
        /// </summary>
        public bool IsEmpty
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => OuterDiameter <= TNumber.Zero || OuterDiameter <= InnerDiameter;
        }

        /// <summary>
        /// Длина внутренней окружности (π * InnerDiameter).
        /// </summary>
        public TNumber InnerCircumference
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => TNumber.CreateChecked(Math.PI * double.CreateChecked(InnerDiameter));
        }

        /// <summary>
        /// Длина внешней окружности (π * OuterDiameter).
        /// </summary>
        public TNumber OuterCircumference
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => TNumber.CreateChecked(Math.PI * double.CreateChecked(OuterDiameter));
        }

        /// <summary>
        /// Суммарный периметр кольца (внутренняя + внешняя окружности).
        /// </summary>
        public TNumber TotalPerimeter
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => TNumber.CreateChecked(Math.PI * (double.CreateChecked(InnerDiameter) + double.CreateChecked(OuterDiameter)));
        }

        /// <summary>
        /// Площадь кольца: π * (OuterRadius² - InnerRadius²) = (π / 4) * (OuterDiameter² - InnerDiameter²).
        /// </summary>
        public TNumber Area
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                var dOut = double.CreateChecked(OuterDiameter);
                var dIn = double.CreateChecked(InnerDiameter);
                return TNumber.CreateChecked((Math.PI * 0.25) * ((dOut * dOut) - (dIn * dIn)));
            }
        }

        /// <summary>
        /// Внутренняя ограничивающая окружность.
        /// </summary>
        public Circle2<TNumber> InnerCircle
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(Center, TNumber.CreateChecked(InnerRadius));
        }

        /// <summary>
        /// Внешняя ограничивающая окружность.
        /// </summary>
        public Circle2<TNumber> OuterCircle
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(Center, TNumber.CreateChecked(OuterRadius));
        }

        /// <summary>
        /// Ограничивающий прямоугольник (AABB) по внешнему диаметру кольца.
        /// </summary>
        public Bounds2<TNumber> Bounds
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                var rOut = TNumber.CreateChecked(OuterRadius);
                var extents = new Vector2<TNumber>(rOut, rOut);
                return Bounds2<TNumber>.FromCenterAndExtents(in Center, in extents);
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует кольцо указанным центром, внутренним и внешним диаметрами.
        /// </summary>
        /// <param name="center">Центр кольца.</param>
        /// <param name="innerDiameter">Внутренний диаметр.</param>
        /// <param name="outerDiameter">Внешний диаметр.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ring2(Vector2<TNumber> center, TNumber innerDiameter, TNumber outerDiameter)
        {
            Center = center;
            InnerDiameter = innerDiameter;
            OuterDiameter = outerDiameter;
        }

        /// <summary>
        /// Конструктор инициализирует кольцо координатами центра, внутренним и внешним диаметрами.
        /// </summary>
        /// <param name="centerX">Координата X центра кольца.</param>
        /// <param name="centerY">Координата Y центра кольца.</param>
        /// <param name="innerDiameter">Внутренний диаметр кольца.</param>
        /// <param name="outerDiameter">Внешний диаметр кольца.</param>
        /// <returns>Кольцо, созданное по координатам центра, внутреннему и внешнему диаметрам.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ring2(TNumber centerX, TNumber centerY, TNumber innerDiameter, TNumber outerDiameter)
        {
            Center = new Vector2<TNumber>(centerX, centerY);
            InnerDiameter = innerDiameter;
            OuterDiameter = outerDiameter;
        }

        /// <summary>
        /// Конструктор инициализирует кольцо копированием другого кольца.
        /// </summary>
        /// <param name="source">Другое кольцо для копирования.</param>
        /// <returns>Кольцо, созданное копированием другого кольца.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ring2(Ring2<TNumber> source)
        {
            Center = source.Center;
            InnerDiameter = source.InnerDiameter;
            OuterDiameter = source.OuterDiameter;
        }

        /// <summary>
        /// Конструктор инициализирует кольцо из центра <see cref="System.Numerics.Vector2"/> и диаметров.
        /// </summary>
        /// <param name="center">Центр кольца.</param>
        /// <param name="innerDiameter">Внутренний диаметр кольца.</param>
        /// <param name="outerDiameter">Внешний диаметр кольца.</param>
        /// <returns>Кольцо, созданное из центра <see cref="System.Numerics.Vector2"/> и диаметров.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ring2(System.Numerics.Vector2 center, TNumber innerDiameter, TNumber outerDiameter)
        {
            Center = new Vector2<TNumber>(center);
            InnerDiameter = innerDiameter;
            OuterDiameter = outerDiameter;
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Конструктор инициализирует кольцо из центра <see cref="UnityEngine.Vector2"/> и диаметров.
        /// </summary>
        /// <param name="center">Центр кольца.</param>
        /// <param name="innerDiameter">Внутренний диаметр кольца.</param>
        /// <param name="outerDiameter">Внешний диаметр кольца.</param>
        /// <returns>Кольцо, созданное из центра <see cref="UnityEngine.Vector2"/> и диаметров.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ring2(UnityEngine.Vector2 center, TNumber innerDiameter, TNumber outerDiameter)
        {
            Center = new Vector2<TNumber>(center);
            InnerDiameter = innerDiameter;
            OuterDiameter = outerDiameter;
        }
#endif
        #endregion

        #region System methods
        /// <summary>
        /// Проверяет, равен ли текущий объект другому объекту того же типа.
        /// </summary>
        /// <param name="obj">Другой объект для сравнения.</param>
        /// <returns>Признак равенства текущего объекта другому объекту того же типа.</returns>
        public override bool Equals(object? obj)
        {
            return obj is Ring2<TNumber> ring && Equals(ring);
        }

        /// <summary>
        /// Проверка равенства колец по значению.
        /// </summary>
        /// <param name="other">Другое кольцо для сравнения.</param>
        /// <returns>Признак равенства текущего кольца другому кольцу.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(Ring2<TNumber> other)
        {
            return Center == other.Center &&
                   InnerDiameter == other.InnerDiameter &&
                   OuterDiameter == other.OuterDiameter;
        }

        /// <summary>
        /// Лексикографическое сравнение колец (центр -> внешний диаметр -> внутренний диаметр).
        /// </summary>
        /// <param name="other">Другое кольцо для сравнения.</param>
        /// <returns>Результат сравнения (отрицательное значение, если текущее кольцо меньше, положительное значение, если больше, и 0, если равно).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CompareTo(Ring2<TNumber> other)
        {
            var cmpCenter = Center.CompareTo(other.Center);
            if (cmpCenter != 0) return cmpCenter;

            var cmpOuter = OuterDiameter.CompareTo(other.OuterDiameter);
            return cmpOuter != 0 ? cmpOuter : InnerDiameter.CompareTo(other.InnerDiameter);
        }

        /// <summary>
        /// Получение хеш-кода кольца.
        /// </summary>
        /// <returns>Хеш-код кольца.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override int GetHashCode()
        {
            return HashCode.Combine(Center, InnerDiameter, OuterDiameter);
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Текстовое представление кольца.</returns>
        public override string ToString()
        {
            return string.Format(CultureInfo.InvariantCulture, ToStringFormat, Center.X, Center.Y, InnerDiameter, OuterDiameter);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с указанным форматом компонент.
        /// </summary>
        /// <param name="format">Формат компонент.</param>
        /// <param name="formatProvider">Поставщик формата.</param>
        /// <returns>Текстовое представление кольца с указанным форматом компонент.</returns>
        public string ToString(string? format, IFormatProvider? formatProvider = null)
        {
            var provider = formatProvider ?? CultureInfo.InvariantCulture;
            return $"Center = {Center.X.ToString(format, provider)}, {Center.Y.ToString(format, provider)}; " +
                   $"InnerD = {InnerDiameter.ToString(format, provider)}; OuterD = {OuterDiameter.ToString(format, provider)}";
        }

        /// <summary>
        /// Форматирование кольца в буфер символов без аллокаций.
        /// </summary>
        /// <param name="destination">Буфер для хранения результата.</param>
        /// <param name="charsWritten">Количество записанных символов.</param>
        /// <param name="format">Формат компонент.</param>
        /// <param name="provider">Поставщик формата.</param>
        /// <returns>Признак успешности форматирования.</returns>
        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null)
        {
            var fmtProvider = provider ?? CultureInfo.InvariantCulture;
            var fmt = format.IsEmpty ? null : format.ToString();
            return destination.TryWrite(fmtProvider,
                $"Center = {Center.X.ToString(fmt, fmtProvider)}, {Center.Y.ToString(fmt, fmtProvider)}; " +
                $"InnerD = {InnerDiameter.ToString(fmt, fmtProvider)}; OuterD = {OuterDiameter.ToString(fmt, fmtProvider)}",
                out charsWritten);
        }

        /// <summary>
        /// Преобразование к текстовому представлению только значений параметров.
        /// </summary>
        /// <returns>Текстовое представление только значений параметров.</returns>
        public string ToStringValue()
        {
            return string.Format(CultureInfo.InvariantCulture, ToStringFormatValue, Center.X, Center.Y, InnerDiameter, OuterDiameter);
        }

        /// <summary>
        /// Преобразование к текстовому представлению только значений параметров с указанным форматом.
        /// </summary>
        /// <param name="format">Формат компонент.</param>
        /// <returns>Текстовое представление только значений параметров с указанным форматом.</returns>
        public string ToStringValue(string format)
        {
            var provider = CultureInfo.InvariantCulture;
            return $"{Center.X.ToString(format, provider)}; {Center.Y.ToString(format, provider)}; " +
                   $"{InnerDiameter.ToString(format, provider)}; {OuterDiameter.ToString(format, provider)}";
        }
        #endregion

        #region Operators
        /// <summary>
        /// Сравнение колец на равенство.
        /// </summary>
        /// <param name="left">Левый операнд сравнения.</param>
        /// <param name="right">Правый операнд сравнения.</param>
        /// <returns>Признак равенства левого и правого операндов.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator ==(Ring2<TNumber> left, Ring2<TNumber> right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Сравнение колец на неравенство.
        /// </summary>
        /// <param name="left">Левый операнд сравнения.</param>
        /// <param name="right">Правый операнд сравнения.</param>
        /// <returns>Признак неравенства левого и правого операндов.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator !=(Ring2<TNumber> left, Ring2<TNumber> right)
        {
            return !left.Equals(right);
        }

        /// <summary>
        /// Лексикографическое сравнение "меньше".
        /// </summary>
        /// <param name="left">Левый операнд сравнения.</param>
        /// <param name="right">Правый операнд сравнения.</param>
        /// <returns>Признак меньшести левого и правого операндов.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <(Ring2<TNumber> left, Ring2<TNumber> right)
        {
            return left.CompareTo(right) < 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "больше".
        /// </summary>
        /// <param name="left">Левый операнд сравнения.</param>
        /// <param name="right">Правый операнд сравнения.</param>
        /// <returns>Признак большести левого и правого операндов.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >(Ring2<TNumber> left, Ring2<TNumber> right)
        {
            return left.CompareTo(right) > 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "меньше или равно".
        /// </summary>
        /// <param name="left">Левый операнд сравнения.</param>
        /// <param name="right">Правый операнд сравнения.</param>
        /// <returns>Признак меньшести или равенства левого и правого операндов.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <=(Ring2<TNumber> left, Ring2<TNumber> right)
        {
            return left.CompareTo(right) <= 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "больше или равно".
        /// </summary>
        /// <param name="left">Левый операнд сравнения.</param>
        /// <param name="right">Правый операнд сравнения.</param>
        /// <returns>Признак большести или равенства левого и правого операндов.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >=(Ring2<TNumber> left, Ring2<TNumber> right)
        {
            return left.CompareTo(right) >= 0;
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Возвращает копию кольца с изменённым центром.
        /// </summary>
        /// <param name="center">Новый центр кольца.</param>
        /// <returns>Кольцо с изменённым центром.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ring2<TNumber> WithCenter(in Vector2<TNumber> center) => new(center, InnerDiameter, OuterDiameter);

        /// <summary>
        /// Возвращает копию кольца с изменённым внутренним диаметром.
        /// </summary>
        /// <param name="innerDiameter">Новый внутренний диаметр кольца.</param>
        /// <returns>Кольцо с изменённым внутренним диаметром.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ring2<TNumber> WithInnerDiameter(TNumber innerDiameter) => new(Center, innerDiameter, OuterDiameter);

        /// <summary>
        /// Возвращает копию кольца с изменённым внешним диаметром.
        /// </summary>
        /// <param name="outerDiameter">Новый внешний диаметр кольца.</param>
        /// <returns>Кольцо с изменённым внешним диаметром.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ring2<TNumber> WithOuterDiameter(TNumber outerDiameter) => new(Center, InnerDiameter, outerDiameter);

        /// <summary>
        /// Возвращает копию кольца с изменёнными диаметрами.
        /// </summary>
        /// <param name="innerDiameter">Новый внутренний диаметр кольца.</param>
        /// <param name="outerDiameter">Новый внешний диаметр кольца.</param>
        /// <returns>Кольцо с изменёнными диаметрами.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ring2<TNumber> WithDiameters(TNumber innerDiameter, TNumber outerDiameter) => new(Center, innerDiameter, outerDiameter);

        /// <summary>
        /// Возвращает кольцо, смещённое на заданный вектор.
        /// </summary>
        /// <param name="offset">Вектор смещения.</param>
        /// <returns>Кольцо, смещённое на заданный вектор.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ring2<TNumber> Offset(in Vector2<TNumber> offset) => new(Center + offset, InnerDiameter, OuterDiameter);

        /// <summary>
        /// Возвращает кольцо, смещённое на заданные значения.
        /// </summary>
        /// <param name="dx">Смещение по оси X.</param>
        /// <param name="dy">Смещение по оси Y.</param>
        /// <returns>Кольцо, смещённое на заданные значения.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ring2<TNumber> Offset(TNumber dx, TNumber dy) => new(Center.Offset(dx, dy), InnerDiameter, OuterDiameter);

        /// <summary>
        /// Возвращает кольцо с расширенными или суженными диаметрами на заданные величины.
        /// </summary>
        /// <param name="deltaInnerDiameter">Изменение внутреннего диаметра.</param>
        /// <param name="deltaOuterDiameter">Изменение внешнего диаметра.</param>
        /// <returns>Кольцо с расширенными или суженными диаметрами на заданные величины.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ring2<TNumber> Inflate(TNumber deltaInnerDiameter, TNumber deltaOuterDiameter)
        {
            return new Ring2<TNumber>(
                Center,
                TNumber.Max(TNumber.Zero, InnerDiameter + deltaInnerDiameter),
                TNumber.Max(TNumber.Zero, OuterDiameter + deltaOuterDiameter));
        }

        /// <summary>
        /// Проверка на попадание точки внутрь тела кольца (между внутренним и внешним диаметрами включительно).
        /// </summary>
        /// <param name="point">Точка для проверки.</param>
        /// <returns>Признак попадания точки внутрь тела кольца.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(in Vector2<TNumber> point)
        {
            var sqrDist = double.CreateChecked(Vector2<TNumber>.SqrDistance(in Center, in point));
            var rIn =  double.CreateChecked(InnerRadius);
            var rOut = double.CreateChecked(OuterRadius);
            return sqrDist >= (rIn * rIn) && sqrDist <= (rOut * rOut);
        }

        /// <summary>
        /// Проверка на попадание точки строго во внутреннее отверстие кольца (меньше внутреннего радиуса).
        /// </summary>
        /// <param name="point">Точка для проверки.</param>
        /// <returns>Признак попадания точки строго во внутреннее отверстие кольца.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsInHole(in Vector2<TNumber> point)
        {
            var rIn = double.CreateChecked(InnerRadius);
            return double.CreateChecked(Vector2<TNumber>.SqrDistance(in Center, in point)) < (rIn * rIn);
        }

        /// <summary>
        /// Проверка нахождение точки на внутреннем или внешнем контуре кольца с заданной погрешностью.
        /// </summary>
        /// <param name="point">Точка для проверки.</param>
        /// <param name="epsilon">Погрешность.</param>
        /// <returns>Признак нахождения точки на внутреннем или внешнем контуре кольца с заданной погрешностью.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsOnBoundary(in Vector2<TNumber> point, double epsilon = 0.001)
        {
            var dist = double.CreateChecked(Vector2<TNumber>.Distance(in Center, in point));
            return Math.Abs(dist - double.CreateChecked(InnerRadius)) <= epsilon || Math.Abs(dist - double.CreateChecked(OuterRadius)) <= epsilon;
        }

        /// <summary>
        /// Проверка на полное вхождение другого кольца в тело текущего кольца.
        /// </summary>
        /// <param name="other">Другое кольцо для проверки.</param>
        /// <returns>Признак полной вхождения другого кольца в тело текущего кольца.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(in Ring2<TNumber> other)
        {
            var dist = double.CreateChecked(Vector2<TNumber>.Distance(in Center, in other.Center));
            return (dist + double.CreateChecked(other.OuterRadius)) <= double.CreateChecked(OuterRadius) &&
                   (double.CreateChecked(InnerRadius) + dist) <= double.CreateChecked(other.InnerRadius);
        }

        /// <summary>
        /// Проверка пересечения или касания тела кольца с окружностью (кругом).
        /// </summary>
        /// <param name="circle">Окружность для проверки.</param>
        /// <returns>Признак пересечения или касания тела кольца с окружностью.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IntersectsWith(in Circle2<TNumber> circle)
        {
            var dist = double.CreateChecked(Vector2<TNumber>.Distance(in Center, in circle.Center));
            var cRadius = double.CreateChecked(circle.Radius);

            // Не пересекаются, если круг полностью снаружи внешнего контура или полностью внутри отверстия
            if (dist > double.CreateChecked(OuterRadius) + double.CreateChecked(cRadius))
            {
                return false;
            }

            if (dist + cRadius < double.CreateChecked(InnerRadius))
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Проверка пересечения или касания тел двух колец.
        /// </summary>
        /// <param name="other">Другое кольцо для проверки.</param>
        /// <returns>Признак пересечения или касания тел двух колец.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IntersectsWith(in Ring2<TNumber> other)
        {
            var dist = double.CreateChecked(Vector2<TNumber>.Distance(in Center, in other.Center));

            // Внешние окружности не пересекаются
            if (dist > double.CreateChecked(OuterRadius) + double.CreateChecked(other.OuterRadius))
            {
                return false;
            }

            // Другое кольцо целиком находится внутри отверстия текущего
            if (dist + double.CreateChecked(other.OuterRadius) < double.CreateChecked(InnerRadius))
            {
                return false;
            }

            // Текущее кольцо целиком находится внутри отверстия другого
            if (dist + double.CreateChecked(OuterRadius) < double.CreateChecked(other.InnerRadius))
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Получение точки на внутреннем контуре кольца по углу в радианах.
        /// </summary>
        /// <param name="angleRadians">Угол в радианах.</param>
        /// <returns>Точка на внутреннем контуре кольца по углу в радианах.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<double> GetInnerPointAtAngle(double angleRadians)
        {
            var (sin, cos) = Math.SinCos(angleRadians);
            var r = double.CreateChecked(InnerRadius);
            return new Vector2<double>(
                double.CreateChecked(Center.X) + (r * cos),
                double.CreateChecked(Center.Y) + (r * sin));
        }

        /// <summary>
        /// Получение точки на внешнем контуре кольца по углу в радианах.
        /// </summary>
        /// <param name="angleRadians">Угол в радианах.</param>
        /// <returns>Точка на внешнем контуре кольца по углу в радианах.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<double> GetOuterPointAtAngle(double angleRadians)
        {
            var (sin, cos) = Math.SinCos(angleRadians);
            var r = double.CreateChecked(OuterRadius);
            return new Vector2<double>(
                double.CreateChecked(Center.X) + (r * cos),
                double.CreateChecked(Center.Y) + (r * sin));
        }

        /// <summary>
        /// Получение точки внутри тела кольца по углу (в радианах) и нормализованному радиальному фактору <paramref name="radialFactor"/> (0 — внутренний контур, 1 — внешний контур).
        /// </summary>
        /// <param name="angleRadians">Угол в радианах.</param>
        /// <param name="radialFactor">Нормализованный радиальный фактор.</param>
        /// <returns>Точка внутри тела кольца по углу (в радианах) и нормализованному радиальному фактору.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> GetPoint(double angleRadians, double radialFactor)
        {
            var (sin, cos) = Math.SinCos(angleRadians);
            var rIn = double.CreateChecked(InnerRadius);
            var rOut = double.CreateChecked(OuterRadius);
            var r = rIn + ((rOut - rIn) * radialFactor);

            return new Vector2<TNumber>(
                TNumber.CreateChecked(double.CreateChecked(Center.X) + (r * cos)),
                TNumber.CreateChecked(double.CreateChecked(Center.Y) + (r * sin)));
        }

        /// <summary>
        /// Вычисление ближайшей точки на теле кольца (внутри стенки или на контурах) к заданной точке.
        /// </summary>
        /// <param name="point">Точка для вычисления ближайшей точки на теле кольца.</param>
        /// <returns>Ближайшая точка на теле кольца (внутри стенки или на контурах) к заданной точке.</returns>
        public Vector2<TNumber> ClosestPoint(in Vector2<TNumber> point)
        {
            var cx = double.CreateChecked(Center.X);
            var cy = double.CreateChecked(Center.Y);
            var px = double.CreateChecked(point.X);
            var py = double.CreateChecked(point.Y);

            var dx = px - cx;
            var dy = py - cy;
            var dist = Math.Sqrt((dx * dx) + (dy * dy));
            var rIn = double.CreateChecked(InnerRadius);
            var rOut = double.CreateChecked(OuterRadius);

            if (dist <= double.Epsilon)
            {
                return new Vector2<TNumber>(TNumber.CreateChecked(double.CreateChecked(cx + rIn)), TNumber.CreateChecked(double.CreateChecked(cy)));
            }

            if (dist < rIn)
            {
                var scale = rIn / dist;
                return new Vector2<TNumber>(TNumber.CreateChecked(double.CreateChecked(cx + (dx * scale))), TNumber.CreateChecked(double.CreateChecked(cy + (dy * scale))));
            }

            if (dist > rOut)
            {
                var scale = rOut / dist;
                return new Vector2<TNumber>(TNumber.CreateChecked(double.CreateChecked(cx + (dx * scale))), TNumber.CreateChecked(double.CreateChecked(cy + (dy * scale))));
            }

            return new Vector2<TNumber>(TNumber.CreateChecked(double.CreateChecked(px)), TNumber.CreateChecked(double.CreateChecked(py)));
        }

        /// <summary>
        /// Вычисление знакового расстояния от точки до тела кольца (отрицательное — внутри тела кольца, 0 — на границах, положительное — снаружи или в отверстии).
        /// </summary>
        /// <param name="point">Точка для вычисления знакового расстояния до тела кольца.</param>
        /// <returns>Знаковое расстояние от точки до тела кольца (отрицательное — внутри тела кольца, 0 — на границах, положительное — снаружи или в отверстии).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public double SignedDistance(in Vector2<TNumber> point)
        {
            var dist = double.CreateChecked(Vector2<TNumber>.Distance(in Center, in point));
            var meanR = MeanRadius;
            var halfThickness = double.CreateChecked(Thickness) * double.CreateChecked(0.5);
            return Math.Abs(dist - double.CreateChecked(meanR)) - halfThickness;
        }

        /// <summary>
        /// Аппроксимация равенства двух колец.
        /// </summary>
        /// <param name="other">Другое кольцо для проверки.</param>
        /// <param name="epsilon">Погрешность.</param>
        /// <returns>Признак аппроксимации двух колец с заданной погрешностью.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Approximately(in Ring2<TNumber> other, double epsilon = 0.001)
        {
            return Approximately(in this, in other, epsilon);
        }

        /// <summary>
        /// Сериализация кольца в строку формата "CenterX;CenterY;InnerDiameter;OuterDiameter".
        /// </summary>
        /// <returns>Строковое представление кольца в формате "CenterX;CenterY;InnerDiameter;OuterDiameter".</returns>
        public string SerializeToString()
        {
            return string.Create(CultureInfo.InvariantCulture, $"{Center.X};{Center.Y};{InnerDiameter};{OuterDiameter}");
        }

        /// <summary>
        /// Конвертация кольца в другой числовой тип <typeparamref name="TTarget"/>.
        /// </summary>
        /// <typeparam name="TTarget">Тип числа для конвертации.</typeparam>
        /// <returns>Кольцо в другом числовом типе.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ring2<TTarget> ToRing2<TTarget>()
            where TTarget : unmanaged, INumber<TTarget>
        {
            return new Ring2<TTarget>(
                Center.ToVector2<TTarget>(),
                TTarget.CreateChecked(InnerDiameter),
                TTarget.CreateChecked(OuterDiameter));
        }
        #endregion
    }
    /**@}*/
}
