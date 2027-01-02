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
    /// Структура окружности (круга) в двухмерном пространстве.
    /// </summary>
    /// <typeparam name="TNumber">Числовой тип координат центра и радиуса.</typeparam>
    /// <remarks>
    /// Неизменяемая обобщённая реализация окружности в двухмерном пространстве на базе Generic Math,
    /// содержащая геометрические свойства, проверки попадания, пересечения и вспомогательные операции.
    /// </remarks>
    [Serializable]
    [StructLayout(LayoutKind.Sequential)]
    public readonly struct Circle2<TNumber> : IEquatable<Circle2<TNumber>>, IComparable<Circle2<TNumber>>, ISpanFormattable
        where TNumber : unmanaged, INumber<TNumber>
    {
        #region Const
        /// <summary>
        /// Единичная окружность с центром в начале координат и радиусом 1.
        /// </summary>
        public static readonly Circle2<TNumber> Unit = new(Vector2<TNumber>.Zero, TNumber.One);

        /// <summary>
        /// Пустая окружность в начале координат с нулевым радиусом.
        /// </summary>
        public static readonly Circle2<TNumber> Empty = new(Vector2<TNumber>.Zero, TNumber.Zero);
        #endregion

        #region Static fields
        /// <summary>
        /// Текстовый формат отображения параметров окружности.
        /// </summary>
        public static string ToStringFormat = "Center = {0:0.00}, {1:0.00}; Radius = {2:0.00}";

        /// <summary>
        /// Текстовый формат отображения только значений параметров окружности.
        /// </summary>
        public static string ToStringFormatValue = "{0:0.00}; {1:0.00}; {2:0.00}";
        #endregion

        #region Static methods
        /// <summary>
        /// Создание окружности по двум диаметрально противоположным точкам.
        /// </summary>
        /// <param name="a">Первая диаметрально противоположная точка.</param>
        /// <param name="b">Вторая диаметрально противоположная точка.</param>
        /// <returns>Окружность, проходящая через две диаметрально противоположные точки.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Circle2<TNumber> FromDiameter(in Vector2<TNumber> a, in Vector2<TNumber> b)
        {
            var cx = (double.CreateChecked(a.X) + double.CreateChecked(b.X)) * 0.5;
            var cy = (double.CreateChecked(a.Y) + double.CreateChecked(b.Y)) * 0.5;
            var r = double.CreateChecked(Vector2<TNumber>.Distance(in a, in b)) * 0.5;

            return new Circle2<TNumber>(
                new Vector2<TNumber>(TNumber.CreateChecked(cx), TNumber.CreateChecked(cy)),
                TNumber.CreateChecked(r));
        }

        /// <summary>
        /// Создание описанной окружности вокруг прямоугольника.
        /// </summary>
        /// <param name="rect">Прямоугольник для проверки.</param>
        /// <returns>Окружность, описанная вокруг прямоугольника.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Circle2<TNumber> FromRect(in Rect2<TNumber> rect)
        {
            var center = rect.Center;
            var radius = double.CreateChecked(rect.Diagonal) * 0.5;

            return new Circle2<TNumber>(
                new Vector2<TNumber>(TNumber.CreateChecked(center.X), TNumber.CreateChecked(center.Y)),
                TNumber.CreateChecked(radius));
        }

        /// <summary>
        /// Создание окружности, проходящей через три неколлинеарные точки.
        /// </summary>
        /// <param name="p1">Первая точка.</param>
        /// <param name="p2">Вторая точка.</param>
        /// <param name="p3">Третья точка.</param>
        /// <param name="result">Результат создания окружности.</param>
        /// <returns>Признак успешности создания окружности.</returns>
        public static bool TryFromThreePoints(in Vector2<TNumber> p1, in Vector2<TNumber> p2, in Vector2<TNumber> p3, out Circle2<TNumber> result)
        {
            var x1 = double.CreateChecked(p1.X);
            var y1 = double.CreateChecked(p1.Y);
            var x2 = double.CreateChecked(p2.X);
            var y2 = double.CreateChecked(p2.Y);
            var x3 = double.CreateChecked(p3.X);
            var y3 = double.CreateChecked(p3.Y);

            var d = 2.0 * ((x1 * (y2 - y3)) + (x2 * (y3 - y1)) + (x3 * (y1 - y2)));
            if (Math.Abs(d) <= double.Epsilon)
            {
                result = Empty;
                return false;
            }

            var p1Sq = (x1 * x1) + (y1 * y1);
            var p2Sq = (x2 * x2) + (y2 * y2);
            var p3Sq = (x3 * x3) + (y3 * y3);

            var ux = ((p1Sq * (y2 - y3)) + (p2Sq * (y3 - y1)) + (p3Sq * (y1 - y2))) / d;
            var uy = ((p1Sq * (x3 - x2)) + (p2Sq * (x1 - x3)) + (p3Sq * (x2 - x1))) / d;

            var dx = x1 - ux;
            var dy = y1 - uy;
            var radius = Math.Sqrt((dx * dx) + (dy * dy));

            result = new Circle2<TNumber>(
                new Vector2<TNumber>(TNumber.CreateChecked(ux), TNumber.CreateChecked(uy)),
                TNumber.CreateChecked(radius));
            return true;
        }

        /// <summary>
        /// Линейная интерполяция двух окружностей.
        /// </summary>
        /// <param name="from">Исходная окружность.</param>
        /// <param name="to">Целевая окружность.</param>
        /// <param name="time">Время интерполяции (0.0 - исходная окружность, 1.0 - целевая окружность).</param>
        /// <returns>Интерполированная окружность.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Circle2<TNumber> Lerp(in Circle2<TNumber> from, in Circle2<TNumber> to, double time)
        {
            var center = Vector2<TNumber>.Lerp(in from.Center, in to.Center, time);
            var rFrom = double.CreateChecked(from.Radius);
            var rTo = double.CreateChecked(to.Radius);
            var radius = TNumber.CreateChecked(rFrom + ((rTo - rFrom) * time));

            return new Circle2<TNumber>(center, radius);
        }

        /// <summary>
        /// Аппроксимация равенства двух окружностей.
        /// </summary>
        /// <param name="a">Первая окружность.</param>
        /// <param name="b">Вторая окружность.</param>
        /// <param name="epsilon">Погрешность.</param>
        /// <returns>Признак приблизительного равенства двух окружностей.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Approximately(in Circle2<TNumber> a, in Circle2<TNumber> b, double epsilon = 0.001)
        {
            return Vector2<TNumber>.Approximately(in a.Center, in b.Center, epsilon) &&
                   Math.Abs(double.CreateChecked(a.Radius) - double.CreateChecked(b.Radius)) < epsilon;
        }

        /// <summary>
        /// Десериализация окружности из строки формата "CenterX;CenterY;Radius".
        /// </summary>
        /// <param name="data">Строка формата "CenterX;CenterY;Radius".</param>
        /// <returns>Окружность, десериализованная из строки.</returns>
        /// <exception cref="FormatException">Выбрасывается, если строка имеет некорректный формат.</exception>
        public static Circle2<TNumber> DeserializeFromString(ReadOnlySpan<char> data)
        {
            if (data.IsEmpty)
            {
                return Empty;
            }

            Span<Range> ranges = stackalloc Range[4];
            var count = data.Split(ranges, ';', StringSplitOptions.TrimEntries);
            if (count != 3)
            {
                throw new FormatException($"Некорректный формат строки окружности: '{data}'. Ожидалось 3 значения через ';'.");
            }

            var x = TNumber.Parse(data[ranges[0]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var y = TNumber.Parse(data[ranges[1]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var radius = TNumber.Parse(data[ranges[2]], NumberStyles.Any, CultureInfo.InvariantCulture);

            return new Circle2<TNumber>(new Vector2<TNumber>(x, y), radius);
        }
        #endregion

        #region Static methods: Closest, Distance and Intersect
        /// <summary>
        /// Проверка пересечения двух окружностей с возвратом точек касания или пересечения контуров.
        /// </summary>
        public static bool TryIntersect(in Circle2<TNumber> circleA, in Circle2<TNumber> circleB,
            out TIntersectHit2D<TNumber> hit)
        {
            var fromBToA = circleA.Center - circleB.Center;
            var sqrDist = double.CreateChecked(fromBToA.SqrLength);
            var rA = double.CreateChecked(circleA.Radius);
            var rB = double.CreateChecked(circleB.Radius);
            if (sqrDist <= XMathConstants.ZeroTolerance_D)
            {
                hit = Math.Abs(rA - rB) <= XMathConstants<TNumber>.Epsilon
                ? TIntersectHit2D<TNumber>.Parallel()
                : TIntersectHit2D<TNumber>.None();
                return true;
            }
            var dist = Math.Sqrt(sqrDist);
            var sumRadii = rA + rB;
            if (dist > sumRadii + XMathConstants<TNumber>.Epsilon)
            {
                hit = TIntersectHit2D<TNumber>.None();
                return false;
            }
            if (Math.Abs(dist - sumRadii) <= XMathConstants<TNumber>.Epsilon)
            {
                hit = TIntersectHit2D<TNumber>.Point(circleB.Center + (fromBToA * (rB / sumRadii)));
                return true;
            }
            var diffRadii = rA - rB;
            var absDiffRadii = Math.Abs(diffRadii);
            if (Math.Abs(dist - absDiffRadii) <= XMathConstants<TNumber>.Epsilon)
            {
                var dirUnit = fromBToA.Normalized;
                var sign = rA >= rB ? -1.0 : 1.0;
                hit = TIntersectHit2D<TNumber>.Point(circleB.Center + (dirUnit * (rB * sign)));
                return true;
            }
            if (dist < absDiffRadii)
            {
                hit = TIntersectHit2D<TNumber>.None();
                return true;
            }
            var rASqr = rA * rA;
            var distToMiddle = (0.5 * (rASqr - (rB * rB)) / sqrDist) + 0.5;
            var middle = circleA.Center - (fromBToA * distToMiddle);
            var discriminant = Math.Max(0.0, (rASqr / sqrDist) - (distToMiddle * distToMiddle));
            var offset = fromBToA.PerpToCCW() * Math.Sqrt(discriminant);
            hit = TIntersectHit2D<TNumber>.Segment(middle + offset, middle - offset);
            return true;
        }

        /// <summary>
        /// Поиск ближайших точек между двумя окружностями.
        /// </summary>
        public static void ClosestPoints(in Circle2<TNumber> circleA, in Circle2<TNumber> circleB,
            out Vector2<TNumber> pointA, out Vector2<TNumber> pointB)
        {
            var diff = circleA.Center - circleB.Center;
            var dist = double.CreateChecked(diff.Length);
            var rA = double.CreateChecked(circleA.Radius);
            var rB = double.CreateChecked(circleB.Radius);
            if (dist <= XMathConstants.ZeroTolerance_D)
            {
                pointA = new Vector2<TNumber>(
                    TNumber.CreateChecked(double.CreateChecked(circleA.Center.X) + rA),
                    circleA.Center.Y);
                pointB = new Vector2<TNumber>(
                    TNumber.CreateChecked(double.CreateChecked(circleB.Center.X) + rB),
                    circleB.Center.Y);
                return;
            }
            var dirX = double.CreateChecked(diff.X) / dist;
            var dirY = double.CreateChecked(diff.Y) / dist;
            pointA = new Vector2<TNumber>(
                TNumber.CreateChecked(double.CreateChecked(circleA.Center.X) - (dirX * rA)),
                TNumber.CreateChecked(double.CreateChecked(circleA.Center.Y) - (dirY * rA)));
            pointB = new Vector2<TNumber>(
                TNumber.CreateChecked(double.CreateChecked(circleB.Center.X) + (dirX * rB)),
                TNumber.CreateChecked(double.CreateChecked(circleB.Center.Y) + (dirY * rB)));
        }

        /// <summary>
        /// Вычисление знакового расстояния между двумя окружностями.
        /// </summary>
        public static double Distance(in Circle2<TNumber> circleA, in Circle2<TNumber> circleB)
        {
            return double.CreateChecked(Vector2<TNumber>.Distance(in circleA.Center, in circleB.Center))
                 - double.CreateChecked(circleA.Radius)
                 - double.CreateChecked(circleB.Radius);
        }
        #endregion

        #region Fields
        /// <summary>
        /// Центр окружности.
        /// </summary>
        public readonly Vector2<TNumber> Center;

        /// <summary>
        /// Радиус окружности.
        /// </summary>
        public readonly TNumber Radius;
        #endregion

        #region Properties
        /// <summary>
        /// Признак пустой (вырожденной) окружности с нулевым или отрицательным радиусом.
        /// </summary>
        public bool IsEmpty
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Radius <= TNumber.Zero;
        }

        /// <summary>
        /// Длина окружности (2 * π * R).
        /// </summary>
        public TNumber Circumference
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => TNumber.CreateChecked(2.0 * Math.PI * double.CreateChecked(Radius));
        }

        /// <summary>
        /// Диаметр окружности (2 * R).
        /// </summary>
        public TNumber Diameter
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => TNumber.CreateChecked(2.0 * double.CreateChecked(Radius));
        }

        /// <summary>
        /// Площадь круга (π * R²).
        /// </summary>
        public TNumber Area
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                var r = double.CreateChecked(Radius);
                return TNumber.CreateChecked(Math.PI * r * r);
            }
        }

        /// <summary>
        /// Ограничивающий прямоугольник (AABB) окружности.
        /// </summary>
        public Bounds2<TNumber> Bounds
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                var extents = new Vector2<TNumber>(Radius, Radius);
                return Bounds2<TNumber>.FromCenterAndExtents(in Center, in extents);
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует окружность указанным центром и радиусом.
        /// </summary>
        /// <param name="center">Центр окружности.</param>
        /// <param name="radius">Радиус окружности.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Circle2(Vector2<TNumber> center, TNumber radius)
        {
            Center = center;
            Radius = radius;
        }

        /// <summary>
        /// Конструктор инициализирует окружность координатами центра и радиусом.
        /// </summary>
        /// <param name="x">Координата X центра.</param>
        /// <param name="y">Координата Y центра.</param>
        /// <param name="radius">Радиус окружности.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Circle2(TNumber x, TNumber y, TNumber radius)
        {
            Center = new Vector2<TNumber>(x, y);
            Radius = radius;
        }

        /// <summary>
        /// Конструктор инициализирует окружность копированием другой окружности.
        /// </summary>
        /// <param name="source">Исходная окружность.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Circle2(Circle2<TNumber> source)
        {
            Center = source.Center;
            Radius = source.Radius;
        }

        /// <summary>
        /// Конструктор инициализирует окружность из центра <see cref="System.Numerics.Vector2"/> и радиуса.
        /// </summary>
        /// <param name="center">Центр окружности.</param>
        /// <param name="radius">Радиус окружности.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Circle2(System.Numerics.Vector2 center, TNumber radius)
        {
            Center = new Vector2<TNumber>(center);
            Radius = radius;
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Конструктор инициализирует окружность из центра <see cref="UnityEngine.Vector2"/> и радиуса.
        /// </summary>
        /// <param name="center">Центр окружности.</param>
        /// <param name="radius">Радиус окружности.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Circle2(UnityEngine.Vector2 center, TNumber radius)
        {
            Center = new Vector2<TNumber>(center);
            Radius = radius;
        }
#endif
        #endregion

        #region System methods
        /// <summary>
        /// Проверяет, равен ли текущий объект другому объекту того же типа.
        /// </summary>
        /// <param name="obj">Объект для сравнения.</param>
        /// <returns>Признак равенства текущего объекта другому объекту того же типа.</returns>
        public override bool Equals(object? obj)
        {
            return obj is Circle2<TNumber> circle && Equals(circle);
        }

        /// <summary>
        /// Проверка равенства окружностей по значению.
        /// </summary>
        /// <param name="other">Другая окружность для сравнения.</param>
        /// <returns>Признак равенства текущей окружности другой окружности.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(Circle2<TNumber> other)
        {
            return Center == other.Center && Radius == other.Radius;
        }

        /// <summary>
        /// Лексикографическое сравнение окружностей (сначала по центру, затем по радиусу).
        /// </summary>
        /// <param name="other">Другая окружность для сравнения.</param>
        /// <returns>Результат лексикографического сравнения окружностей (0 - равны, 1 - больше, -1 - меньше).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CompareTo(Circle2<TNumber> other)
        {
            var cmpCenter = Center.CompareTo(other.Center);
            return cmpCenter != 0 ? cmpCenter : Radius.CompareTo(other.Radius);
        }

        /// <summary>
        /// Получение хеш-кода окружности.
        /// </summary>
        /// <returns>Хеш-код окружности.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override int GetHashCode()
        {
            return HashCode.Combine(Center, Radius);
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Текстовое представление окружности.</returns>
        public override string ToString()
        {
            return string.Format(CultureInfo.InvariantCulture, ToStringFormat, Center.X, Center.Y, Radius);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с указанным форматом компонент.
        /// </summary>
        /// <param name="format">Формат компонент.</param>
        /// <param name="formatProvider">Поставщик формата.</param>
        /// <returns>Текстовое представление окружности с указанным форматом компонент.</returns>
        public string ToString(string? format, IFormatProvider? formatProvider = null)
        {
            var provider = formatProvider ?? CultureInfo.InvariantCulture;
            return $"Center = {Center.X.ToString(format, provider)}, {Center.Y.ToString(format, provider)}; Radius = {Radius.ToString(format, provider)}";
        }

        /// <summary>
        /// Форматирование окружности в буфер символов без аллокаций.
        /// </summary>
        /// <param name="destination">Буфер символов.</param>
        /// <param name="charsWritten">Количество записанных символов.</param>
        /// <param name="format">Формат компонент.</param>
        /// <param name="provider">Поставщик формата.</param>
        /// <returns>Признак успешности форматирования.</returns>
        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null)
        {
            var fmtProvider = provider ?? CultureInfo.InvariantCulture;
            var fmt = format.IsEmpty ? null : format.ToString();
            return destination.TryWrite(fmtProvider,
                $"Center = {Center.X.ToString(fmt, fmtProvider)}, {Center.Y.ToString(fmt, fmtProvider)}; Radius = {Radius.ToString(fmt, fmtProvider)}",
                out charsWritten);
        }

        /// <summary>
        /// Преобразование к текстовому представлению только значений параметров.
        /// </summary>
        /// <returns>Текстовое представление только значений параметров окружности.</returns>
        public string ToStringValue()
        {
            return string.Format(CultureInfo.InvariantCulture, ToStringFormatValue, Center.X, Center.Y, Radius);
        }

        /// <summary>
        /// Преобразование к текстовому представлению только значений параметров с указанным форматом.
        /// </summary>
        /// <param name="format">Формат компонент.</param>
        /// <returns>Текстовое представление только значений параметров окружности с указанным форматом.</returns>
        public string ToStringValue(string format)
        {
            var provider = CultureInfo.InvariantCulture;
            return $"{Center.X.ToString(format, provider)}; {Center.Y.ToString(format, provider)}; {Radius.ToString(format, provider)}";
        }
        #endregion

        #region Operators
        /// <summary>
        /// Сравнение окружностей на равенство.
        /// </summary>
        /// <param name="left">Левая окружность для сравнения.</param>
        /// <param name="right">Правая окружность для сравнения.</param>
        /// <returns>Признак равенства левой окружности правой окружности.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator ==(Circle2<TNumber> left, Circle2<TNumber> right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Сравнение окружностей на неравенство.
        /// </summary>
        /// <param name="left">Левая окружность для сравнения.</param>
        /// <param name="right">Правая окружность для сравнения.</param>
        /// <returns>Признак неравенства левой окружности правой окружности.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator !=(Circle2<TNumber> left, Circle2<TNumber> right)
        {
            return !left.Equals(right);
        }

        /// <summary>
        /// Лексикографическое сравнение "меньше".
        /// </summary>
        /// <param name="left">Левая окружность для сравнения.</param>
        /// <param name="right">Правая окружность для сравнения.</param>
        /// <returns>Признак меньшести левой окружности правой окружности.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <(Circle2<TNumber> left, Circle2<TNumber> right)
        {
            return left.CompareTo(right) < 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "больше".
        /// </summary>
        /// <param name="left">Левая окружность для сравнения.</param>
        /// <param name="right">Правая окружность для сравнения.</param>
        /// <returns>Признак большести левой окружности правой окружности.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >(Circle2<TNumber> left, Circle2<TNumber> right)
        {
            return left.CompareTo(right) > 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "меньше или равно".
        /// </summary>
        /// <param name="left">Левая окружность для сравнения.</param>
        /// <param name="right">Правая окружность для сравнения.</param>
        /// <returns>Признак меньшести или равенства левой окружности правой окружности.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <=(Circle2<TNumber> left, Circle2<TNumber> right)
        {
            return left.CompareTo(right) <= 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "больше или равно".
        /// </summary>
        /// <param name="left">Левая окружность для сравнения.</param>
        /// <param name="right">Правая окружность для сравнения.</param>
        /// <returns>Признак большести или равенства левой окружности правой окружности.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >=(Circle2<TNumber> left, Circle2<TNumber> right)
        {
            return left.CompareTo(right) >= 0;
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Возвращает копию окружности с изменённым центром.
        /// </summary>
        /// <param name="center">Новый центр окружности.</param>
        /// <returns>Копию окружности с изменённым центром.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Circle2<TNumber> WithCenter(in Vector2<TNumber> center) => new(center, Radius);

        /// <summary>
        /// Возвращает копию окружности с изменённым радиусом.
        /// </summary>
        /// <param name="radius">Новый радиус окружности.</param>
        /// <returns>Копию окружности с изменённым радиусом.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Circle2<TNumber> WithRadius(TNumber radius) => new(Center, radius);

        /// <summary>
        /// Возвращает окружность, смещённую на заданный вектор.
        /// </summary>
        /// <param name="offset">Вектор смещения.</param>
        /// <returns>Окружность, смещённую на заданный вектор.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Circle2<TNumber> Offset(in Vector2<TNumber> offset) => new(Center + offset, Radius);

        /// <summary>
        /// Возвращает окружность, смещённую на заданные значения.
        /// </summary>
        /// <param name="dx">Величина смещения по оси X.</param>
        /// <param name="dy">Величина смещения по оси Y.</param>
        /// <returns>Окружность, смещённую на заданные значения.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Circle2<TNumber> Offset(TNumber dx, TNumber dy) => new(Center.Offset(dx, dy), Radius);

        /// <summary>
        /// Возвращает окружность с радиусом, изменённым на заданную величину.
        /// </summary>
        /// <param name="deltaRadius">Величина изменения радиуса.</param>
        /// <returns>Окружность с радиусом, изменённым на заданную величину.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Circle2<TNumber> Inflate(TNumber deltaRadius) => new(Center, Radius + deltaRadius);

        /// <summary>
        /// Вычисление точки на контуре окружности по заданному углу в радианах.
        /// </summary>
        /// <param name="angleRadians">Угол в радианах.</param>
        /// <returns>Точка на контуре окружности по заданному углу в радианах.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> GetPointAtAngle(double angleRadians)
        {
            var (sin, cos) = Math.SinCos(angleRadians);
            var r = double.CreateChecked(Radius);

            return new Vector2<TNumber>(
                (Center.X) + TNumber.CreateChecked(r * cos),
                (Center.Y) + TNumber.CreateChecked(r * sin));
        }

        /// <summary>
        /// Возвращает окружность, расширенную так, чтобы включать указанную точку.
        /// </summary>
        /// <param name="point">Точка для проверки.</param>
        /// <returns>Окружность, расширенную так, чтобы включать указанную точку.</returns>
        public Circle2<TNumber> Encapsulate(in Vector2<TNumber> point)
        {
            var dist = double.CreateChecked(Vector2<TNumber>.Distance(in Center, in point));
            var r = double.CreateChecked(Radius);

            if (dist <= r)
            {
                return this;
            }

            var newRadius = (r + dist) * 0.5;
            var t = (newRadius - r) / dist;
            var newCenter = Vector2<TNumber>.Lerp(in Center, in point, t);

            return new Circle2<TNumber>(newCenter, TNumber.CreateChecked(newRadius));
        }

        /// <summary>
        /// Аппроксимация равенства двух окружностей.
        /// </summary>
        /// <param name="other">Другая окружность для проверки.</param>
        /// <param name="epsilon">Погрешность.</param>
        /// <returns>Признак приблизительного равенства двух окружностей.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Approximately(in Circle2<TNumber> other, double epsilon = 0.001)
        {
            return Approximately(in this, in other, epsilon);
        }

        /// <summary>
        /// Сериализация окружности в строку формата "CenterX;CenterY;Radius".
        /// </summary>
        /// <returns>Строка формата "CenterX;CenterY;Radius".</returns>
        public string SerializeToString()
        {
            return string.Create(CultureInfo.InvariantCulture, $"{Center.X};{Center.Y};{Radius}");
        }
        #endregion

        #region Closest, Distance and Intersect methods
        /// <summary>
        /// Проверка на попадание точки внутрь круга (включая границу окружности).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(in Vector2<TNumber> point)
        {
            var r = double.CreateChecked(Radius);
            return double.CreateChecked(Vector2<TNumber>.SqrDistance(in Center, in point)) <= (r * r);
        }

        /// <summary>
        /// Проверка нахождение точки строго на контуре окружности с заданной погрешностью.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsOnCircumference(in Vector2<TNumber> point, double epsilon = 0.001)
        {
            var dist = double.CreateChecked(Vector2<TNumber>.Distance(in Center, in point));
            return Math.Abs(dist - double.CreateChecked(Radius)) <= epsilon;
        }

        /// <summary>
        /// Проверка на полное вхождение другой окружности внутрь текущей.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(in Circle2<TNumber> other)
        {
            var r1 = double.CreateChecked(Radius);
            var r2 = double.CreateChecked(other.Radius);
            if (r2 > r1)
            {
                return false;
            }

            var dist = double.CreateChecked(Vector2<TNumber>.Distance(in Center, in other.Center));
            return dist + r2 <= r1;
        }

        /// <summary>
        /// Проверка пересечения или касания с другой окружностью.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IntersectsWith(in Circle2<TNumber> other)
        {
            var sumR = double.CreateChecked(Radius) + double.CreateChecked(other.Radius);
            return double.CreateChecked(Vector2<TNumber>.SqrDistance(in Center, in other.Center)) <= (sumR * sumR);
        }

        /// <summary>
        /// Проверка пересечения окружности (круга) с прямоугольником.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IntersectsWith(in Rect2<TNumber> rect)
        {
            var cx = double.CreateChecked(Center.X);
            var cy = double.CreateChecked(Center.Y);
            var closestX = Math.Clamp(cx, double.CreateChecked(rect.Left), double.CreateChecked(rect.Right));
            var closestY = Math.Clamp(cy, double.CreateChecked(rect.Top), double.CreateChecked(rect.Bottom));

            var dx = cx - closestX;
            var dy = cy - closestY;
            var r = double.CreateChecked(Radius);

            return ((dx * dx) + (dy * dy)) <= (r * r);
        }

        /// <summary>
        /// Вычисление ближайшей точки на круге (внутри или на границе) к заданной точке.
        /// </summary>
        public Vector2<TNumber> ClosestPoint(in Vector2<TNumber> point)
        {
            var cx = double.CreateChecked(Center.X);
            var cy = double.CreateChecked(Center.Y);
            var px = double.CreateChecked(point.X);
            var py = double.CreateChecked(point.Y);

            var dx = px - cx;
            var dy = py - cy;
            var sqrDist = (dx * dx) + (dy * dy);
            var r = double.CreateChecked(Radius);

            if (sqrDist <= (r * r) || sqrDist <= XMathConstants<TNumber>.ZeroToleranceSqr)
            {
                return point;
            }

            var invDist = r / Math.Sqrt(sqrDist);
            return new Vector2<TNumber>(
                TNumber.CreateChecked(cx + (dx * invDist)),
                TNumber.CreateChecked(cy + (dy * invDist)));
        }

        /// <summary>
        /// Вычисление знакового расстояния от точки до границы окружности (отрицательное — внутри, положительное — снаружи).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber SignedDistance(in Vector2<TNumber> point)
        {
            return TNumber.CreateChecked(double.CreateChecked(Vector2<TNumber>.Distance(in Center, in point)) - double.CreateChecked(Radius));
        }

        /// <summary>
        /// Поиск ближайших точек между этой окружностью и другой окружностью.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ClosestPoints(in Circle2<TNumber> other, out Vector2<TNumber> thisPoint, out Vector2<TNumber> otherPoint)
            => ClosestPoints(in this, in other, out thisPoint, out otherPoint);

        /// <summary>
        /// Вычисление знакового расстояния между этой окружностью и другой окружностью.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public double Distance(in Circle2<TNumber> other) => Distance(in this, in other);

        /// <summary>
        /// Проверка пересечения этой окружности с другой окружностью с возвратом полной информации.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryIntersect(in Circle2<TNumber> other, out TIntersectHit2D<TNumber> hit)
            => TryIntersect(in this, in other, out hit);
        #endregion

        #region Convert methods
        /// <summary>
        /// Конвертация окружности в другой числовой тип <typeparamref name="TTarget"/>.
        /// </summary>
        /// <typeparam name="TTarget">Числовой тип для преобразования.</typeparam>
        /// <returns>Окружность, преобразованную в другой числовой тип.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Circle2<TTarget> Cast<TTarget>()
            where TTarget : unmanaged, INumber<TTarget>
        {
            return new Circle2<TTarget>(Center.Cast<TTarget>(), TTarget.CreateChecked(Radius));
        }
        #endregion
    }
    /**@}*/
}