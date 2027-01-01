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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Ring2<TNumber> FromRadii(in Vector2<TNumber> center, TNumber innerRadius, TNumber outerRadius)
        {
            var two = TNumber.CreateChecked(2);
            return new Ring2<TNumber>(center, innerRadius * two, outerRadius * two);
        }

        /// <summary>
        /// Создание кольца по центру, внутреннему диаметру и толщине стенки.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Ring2<TNumber> FromInnerDiameterAndThickness(in Vector2<TNumber> center, TNumber innerDiameter, TNumber thickness)
        {
            var two = TNumber.CreateChecked(2);
            return new Ring2<TNumber>(center, innerDiameter, innerDiameter + (two * thickness));
        }

        /// <summary>
        /// Создание кольца по центру, внешнему диаметру и толщине стенки.
        /// </summary>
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
        public double InnerRadius
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => double.CreateChecked(InnerDiameter) * 0.5;
        }

        /// <summary>
        /// Внешний радиус кольца (OuterDiameter / 2).
        /// </summary>
        public double OuterRadius
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => double.CreateChecked(OuterDiameter) * 0.5;
        }

        /// <summary>
        /// Средний диаметр кольца ((InnerDiameter + OuterDiameter) / 2).
        /// </summary>
        public double MeanDiameter
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => (double.CreateChecked(InnerDiameter) + double.CreateChecked(OuterDiameter)) * 0.5;
        }

        /// <summary>
        /// Средний радиус кольца ((InnerRadius + OuterRadius) / 2).
        /// </summary>
        public double MeanRadius
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => MeanDiameter * 0.5;
        }

        /// <summary>
        /// Толщина (ширина) стенки кольца: (OuterDiameter - InnerDiameter) / 2.
        /// </summary>
        public double Thickness
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => (double.CreateChecked(OuterDiameter) - double.CreateChecked(InnerDiameter)) * 0.5;
        }

        /// <summary>
        /// Признак вырожденного (пустого) кольца (толщина <= 0 или внешний диаметр <= 0).
        /// </summary>
        public bool IsEmpty
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => OuterDiameter <= TNumber.Zero || OuterDiameter <= InnerDiameter;
        }

        /// <summary>
        /// Длина внутренней окружности (π * InnerDiameter).
        /// </summary>
        public double InnerCircumference
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Math.PI * double.CreateChecked(InnerDiameter);
        }

        /// <summary>
        /// Длина внешней окружности (π * OuterDiameter).
        /// </summary>
        public double OuterCircumference
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Math.PI * double.CreateChecked(OuterDiameter);
        }

        /// <summary>
        /// Суммарный периметр кольца (внутренняя + внешняя окружности).
        /// </summary>
        public double TotalPerimeter
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Math.PI * (double.CreateChecked(InnerDiameter) + double.CreateChecked(OuterDiameter));
        }

        /// <summary>
        /// Площадь кольца: π * (OuterRadius² - InnerRadius²) = (π / 4) * (OuterDiameter² - InnerDiameter²).
        /// </summary>
        public double Area
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                var dOut = double.CreateChecked(OuterDiameter);
                var dIn = double.CreateChecked(InnerDiameter);
                return (Math.PI * 0.25) * ((dOut * dOut) - (dIn * dIn));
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
        public Rect2<TNumber> Bounds
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                var rOut = TNumber.CreateChecked(OuterRadius);
                return new Rect2<TNumber>(Center.X - rOut, Center.Y - rOut, OuterDiameter, OuterDiameter);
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
        public override bool Equals(object? obj)
        {
            return obj is Ring2<TNumber> ring && Equals(ring);
        }

        /// <summary>
        /// Проверка равенства колец по значению.
        /// </summary>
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override int GetHashCode()
        {
            return HashCode.Combine(Center, InnerDiameter, OuterDiameter);
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        public override string ToString()
        {
            return string.Format(CultureInfo.InvariantCulture, ToStringFormat, Center.X, Center.Y, InnerDiameter, OuterDiameter);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с указанным форматом компонент.
        /// </summary>
        public string ToString(string? format, IFormatProvider? formatProvider = null)
        {
            var provider = formatProvider ?? CultureInfo.InvariantCulture;
            return $"Center = {Center.X.ToString(format, provider)}, {Center.Y.ToString(format, provider)}; " +
                   $"InnerD = {InnerDiameter.ToString(format, provider)}; OuterD = {OuterDiameter.ToString(format, provider)}";
        }

        /// <summary>
        /// Форматирование кольца в буфер символов без аллокаций.
        /// </summary>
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
        public string ToStringValue()
        {
            return string.Format(CultureInfo.InvariantCulture, ToStringFormatValue, Center.X, Center.Y, InnerDiameter, OuterDiameter);
        }

        /// <summary>
        /// Преобразование к текстовому представлению только значений параметров с указанным форматом.
        /// </summary>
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator ==(Ring2<TNumber> left, Ring2<TNumber> right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Сравнение колец на неравенство.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator !=(Ring2<TNumber> left, Ring2<TNumber> right)
        {
            return !left.Equals(right);
        }

        /// <summary>
        /// Лексикографическое сравнение "меньше".
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <(Ring2<TNumber> left, Ring2<TNumber> right)
        {
            return left.CompareTo(right) < 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "больше".
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >(Ring2<TNumber> left, Ring2<TNumber> right)
        {
            return left.CompareTo(right) > 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "меньше или равно".
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <=(Ring2<TNumber> left, Ring2<TNumber> right)
        {
            return left.CompareTo(right) <= 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "больше или равно".
        /// </summary>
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ring2<TNumber> WithCenter(in Vector2<TNumber> center) => new(center, InnerDiameter, OuterDiameter);

        /// <summary>
        /// Возвращает копию кольца с изменённым внутренним диаметром.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ring2<TNumber> WithInnerDiameter(TNumber innerDiameter) => new(Center, innerDiameter, OuterDiameter);

        /// <summary>
        /// Возвращает копию кольца с изменённым внешним диаметром.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ring2<TNumber> WithOuterDiameter(TNumber outerDiameter) => new(Center, InnerDiameter, outerDiameter);

        /// <summary>
        /// Возвращает копию кольца с изменёнными диаметрами.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ring2<TNumber> WithDiameters(TNumber innerDiameter, TNumber outerDiameter) => new(Center, innerDiameter, outerDiameter);

        /// <summary>
        /// Возвращает кольцо, смещённое на заданный вектор.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ring2<TNumber> Offset(in Vector2<TNumber> offset) => new(Center + offset, InnerDiameter, OuterDiameter);

        /// <summary>
        /// Возвращает кольцо, смещённое на заданные значения.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ring2<TNumber> Offset(TNumber dx, TNumber dy) => new(Center.Offset(dx, dy), InnerDiameter, OuterDiameter);

        /// <summary>
        /// Возвращает кольцо с расширенными или суженными диаметрами на заданные величины.
        /// </summary>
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(in Vector2<TNumber> point)
        {
            var sqrDist = Vector2<TNumber>.SqrDistance(in Center, in point);
            var rIn = InnerRadius;
            var rOut = OuterRadius;
            return sqrDist >= (rIn * rIn) && sqrDist <= (rOut * rOut);
        }

        /// <summary>
        /// Проверка на попадание точки строго во внутреннее отверстие кольца (меньше внутреннего радиуса).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsInHole(in Vector2<TNumber> point)
        {
            var rIn = InnerRadius;
            return Vector2<TNumber>.SqrDistance(in Center, in point) < (rIn * rIn);
        }

        /// <summary>
        /// Проверка нахождение точки на внутреннем или внешнем контуре кольца с заданной погрешностью.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsOnBoundary(in Vector2<TNumber> point, double epsilon = 0.001)
        {
            var dist = Vector2<TNumber>.Distance(in Center, in point);
            return Math.Abs(dist - InnerRadius) <= epsilon || Math.Abs(dist - OuterRadius) <= epsilon;
        }

        /// <summary>
        /// Проверка на полное вхождение другого кольца в тело текущего кольца.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(in Ring2<TNumber> other)
        {
            var dist = Vector2<TNumber>.Distance(in Center, in other.Center);
            return (dist + other.OuterRadius) <= OuterRadius &&
                   (InnerRadius + dist) <= other.InnerRadius;
        }

        /// <summary>
        /// Проверка пересечения или касания тела кольца с окружностью (кругом).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IntersectsWith(in Circle2<TNumber> circle)
        {
            var dist = Vector2<TNumber>.Distance(in Center, in circle.Center);
            var cRadius = double.CreateChecked(circle.Radius);

            // Не пересекаются, если круг полностью снаружи внешнего контура или полностью внутри отверстия
            if (dist > OuterRadius + cRadius)
            {
                return false;
            }

            if (dist + cRadius < InnerRadius)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Проверка пересечения или касания тел двух колец.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IntersectsWith(in Ring2<TNumber> other)
        {
            var dist = Vector2<TNumber>.Distance(in Center, in other.Center);

            // Внешние окружности не пересекаются
            if (dist > OuterRadius + other.OuterRadius)
            {
                return false;
            }

            // Другое кольцо целиком находится внутри отверстия текущего
            if (dist + other.OuterRadius < InnerRadius)
            {
                return false;
            }

            // Текущее кольцо целиком находится внутри отверстия другого
            if (dist + OuterRadius < other.InnerRadius)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Получение точки на внутреннем контуре кольца по углу в радианах.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<double> GetInnerPointAtAngle(double angleRadians)
        {
            var (sin, cos) = Math.SinCos(angleRadians);
            var r = InnerRadius;
            return new Vector2<double>(
                double.CreateChecked(Center.X) + (r * cos),
                double.CreateChecked(Center.Y) + (r * sin));
        }

        /// <summary>
        /// Получение точки на внешнем контуре кольца по углу в радианах.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<double> GetOuterPointAtAngle(double angleRadians)
        {
            var (sin, cos) = Math.SinCos(angleRadians);
            var r = OuterRadius;
            return new Vector2<double>(
                double.CreateChecked(Center.X) + (r * cos),
                double.CreateChecked(Center.Y) + (r * sin));
        }

        /// <summary>
        /// Получение точки внутри тела кольца по углу (в радианах) и нормализованному радиальному фактору <paramref name="radialFactor"/> (0 — внутренний контур, 1 — внешний контур).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<double> GetPoint(double angleRadians, double radialFactor)
        {
            var (sin, cos) = Math.SinCos(angleRadians);
            var rIn = InnerRadius;
            var rOut = OuterRadius;
            var r = rIn + ((rOut - rIn) * radialFactor);

            return new Vector2<double>(
                double.CreateChecked(Center.X) + (r * cos),
                double.CreateChecked(Center.Y) + (r * sin));
        }

        /// <summary>
        /// Вычисление ближайшей точки на теле кольца (внутри стенки или на контурах) к заданной точке.
        /// </summary>
        public Vector2<double> ClosestPoint(in Vector2<TNumber> point)
        {
            var cx = double.CreateChecked(Center.X);
            var cy = double.CreateChecked(Center.Y);
            var px = double.CreateChecked(point.X);
            var py = double.CreateChecked(point.Y);

            var dx = px - cx;
            var dy = py - cy;
            var dist = Math.Sqrt((dx * dx) + (dy * dy));
            var rIn = InnerRadius;
            var rOut = OuterRadius;

            if (dist <= double.Epsilon)
            {
                return new Vector2<double>(cx + rIn, cy);
            }

            if (dist < rIn)
            {
                var scale = rIn / dist;
                return new Vector2<double>(cx + (dx * scale), cy + (dy * scale));
            }

            if (dist > rOut)
            {
                var scale = rOut / dist;
                return new Vector2<double>(cx + (dx * scale), cy + (dy * scale));
            }

            return new Vector2<double>(px, py);
        }

        /// <summary>
        /// Вычисление знакового расстояния от точки до тела кольца (отрицательное — внутри тела кольца, 0 — на границах, положительное — снаружи или в отверстии).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public double SignedDistance(in Vector2<TNumber> point)
        {
            var dist = Vector2<TNumber>.Distance(in Center, in point);
            var meanR = MeanRadius;
            var halfThickness = Thickness * 0.5;
            return Math.Abs(dist - meanR) - halfThickness;
        }

        /// <summary>
        /// Аппроксимация равенства двух колец.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Approximately(in Ring2<TNumber> other, double epsilon = 0.001)
        {
            return Approximately(in this, in other, epsilon);
        }

        /// <summary>
        /// Сериализация кольца в строку формата "CenterX;CenterY;InnerDiameter;OuterDiameter".
        /// </summary>
        public string SerializeToString()
        {
            return string.Create(CultureInfo.InvariantCulture, $"{Center.X};{Center.Y};{InnerDiameter};{OuterDiameter}");
        }

        /// <summary>
        /// Конвертация кольца в другой числовой тип <typeparamref name="TTarget"/>.
        /// </summary>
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
