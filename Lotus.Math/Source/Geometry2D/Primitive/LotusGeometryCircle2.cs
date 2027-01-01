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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Circle2<TNumber> FromDiameter(in Vector2<TNumber> a, in Vector2<TNumber> b)
        {
            var cx = (double.CreateChecked(a.X) + double.CreateChecked(b.X)) * 0.5;
            var cy = (double.CreateChecked(a.Y) + double.CreateChecked(b.Y)) * 0.5;
            var r = Vector2<TNumber>.Distance(in a, in b) * 0.5;

            return new Circle2<TNumber>(
                new Vector2<TNumber>(TNumber.CreateChecked(cx), TNumber.CreateChecked(cy)),
                TNumber.CreateChecked(r));
        }

        /// <summary>
        /// Создание описанной окружности вокруг прямоугольника.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Circle2<TNumber> FromRect(in Rect2<TNumber> rect)
        {
            var center = rect.Center;
            var radius = rect.Diagonal * 0.5;

            return new Circle2<TNumber>(
                new Vector2<TNumber>(TNumber.CreateChecked(center.X), TNumber.CreateChecked(center.Y)),
                TNumber.CreateChecked(radius));
        }

        /// <summary>
        /// Создание окружности, проходящей через три неколлинеарные точки.
        /// </summary>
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Approximately(in Circle2<TNumber> a, in Circle2<TNumber> b, double epsilon = 0.001)
        {
            return Vector2<TNumber>.Approximately(in a.Center, in b.Center, epsilon) &&
                   Math.Abs(double.CreateChecked(a.Radius) - double.CreateChecked(b.Radius)) < epsilon;
        }

        /// <summary>
        /// Десериализация окружности из строки формата "CenterX;CenterY;Radius".
        /// </summary>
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
        public double Circumference
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => 2.0 * Math.PI * double.CreateChecked(Radius);
        }

        /// <summary>
        /// Диаметр окружности (2 * R).
        /// </summary>
        public double Diameter
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => 2.0 * double.CreateChecked(Radius);
        }

        /// <summary>
        /// Площадь круга (π * R²).
        /// </summary>
        public double Area
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                var r = double.CreateChecked(Radius);
                return Math.PI * r * r;
            }
        }

        /// <summary>
        /// Ограничивающий прямоугольник (AABB) окружности.
        /// </summary>
        public Rect2<TNumber> Bounds
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                var diameter = Radius + Radius;
                return new Rect2<TNumber>(Center.X - Radius, Center.Y - Radius, diameter, diameter);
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
        public override bool Equals(object? obj)
        {
            return obj is Circle2<TNumber> circle && Equals(circle);
        }

        /// <summary>
        /// Проверка равенства окружностей по значению.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(Circle2<TNumber> other)
        {
            return Center == other.Center && Radius == other.Radius;
        }

        /// <summary>
        /// Лексикографическое сравнение окружностей (сначала по центру, затем по радиусу).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CompareTo(Circle2<TNumber> other)
        {
            var cmpCenter = Center.CompareTo(other.Center);
            return cmpCenter != 0 ? cmpCenter : Radius.CompareTo(other.Radius);
        }

        /// <summary>
        /// Получение хеш-кода окружности.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override int GetHashCode()
        {
            return HashCode.Combine(Center, Radius);
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        public override string ToString()
        {
            return string.Format(CultureInfo.InvariantCulture, ToStringFormat, Center.X, Center.Y, Radius);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с указанным форматом компонент.
        /// </summary>
        public string ToString(string? format, IFormatProvider? formatProvider = null)
        {
            var provider = formatProvider ?? CultureInfo.InvariantCulture;
            return $"Center = {Center.X.ToString(format, provider)}, {Center.Y.ToString(format, provider)}; Radius = {Radius.ToString(format, provider)}";
        }

        /// <summary>
        /// Форматирование окружности в буфер символов без аллокаций.
        /// </summary>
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
        public string ToStringValue()
        {
            return string.Format(CultureInfo.InvariantCulture, ToStringFormatValue, Center.X, Center.Y, Radius);
        }

        /// <summary>
        /// Преобразование к текстовому представлению только значений параметров с указанным форматом.
        /// </summary>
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator ==(Circle2<TNumber> left, Circle2<TNumber> right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Сравнение окружностей на неравенство.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator !=(Circle2<TNumber> left, Circle2<TNumber> right)
        {
            return !left.Equals(right);
        }

        /// <summary>
        /// Лексикографическое сравнение "меньше".
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <(Circle2<TNumber> left, Circle2<TNumber> right)
        {
            return left.CompareTo(right) < 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "больше".
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >(Circle2<TNumber> left, Circle2<TNumber> right)
        {
            return left.CompareTo(right) > 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "меньше или равно".
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <=(Circle2<TNumber> left, Circle2<TNumber> right)
        {
            return left.CompareTo(right) <= 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "больше или равно".
        /// </summary>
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Circle2<TNumber> WithCenter(in Vector2<TNumber> center) => new(center, Radius);

        /// <summary>
        /// Возвращает копию окружности с изменённым радиусом.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Circle2<TNumber> WithRadius(TNumber radius) => new(Center, radius);

        /// <summary>
        /// Возвращает окружность, смещённую на заданный вектор.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Circle2<TNumber> Offset(in Vector2<TNumber> offset) => new(Center + offset, Radius);

        /// <summary>
        /// Возвращает окружность, смещённую на заданные значения.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Circle2<TNumber> Offset(TNumber dx, TNumber dy) => new(Center.Offset(dx, dy), Radius);

        /// <summary>
        /// Возвращает окружность с радиусом, изменённым на заданную величину.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Circle2<TNumber> Inflate(TNumber deltaRadius) => new(Center, Radius + deltaRadius);

        /// <summary>
        /// Проверка на попадание точки внутрь круга (включая границу окружности).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(in Vector2<TNumber> point)
        {
            var r = double.CreateChecked(Radius);
            return Vector2<TNumber>.SqrDistance(in Center, in point) <= TNumber.CreateChecked(r * r);
        }

        /// <summary>
        /// Проверка нахождение точки строго на контуре окружности с заданной погрешностью.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsOnCircumference(in Vector2<TNumber> point, double epsilon = 0.001)
        {
            var dist = Vector2<TNumber>.Distance(in Center, in point);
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

            var dist = Vector2<TNumber>.Distance(in Center, in other.Center);
            return dist + r2 <= r1;
        }

        /// <summary>
        /// Проверка пересечения или касания с другой окружностью.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IntersectsWith(in Circle2<TNumber> other)
        {
            var sumR = double.CreateChecked(Radius) + double.CreateChecked(other.Radius);
            return Vector2<TNumber>.SqrDistance(in Center, in other.Center) <= TNumber.CreateChecked(sumR * sumR);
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
        /// Вычисление точки на контуре окружности по заданному углу в радианах.
        /// </summary>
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
        public double SignedDistance(in Vector2<TNumber> point)
        {
            return Vector2<TNumber>.Distance(in Center, in point) - double.CreateChecked(Radius);
        }

        /// <summary>
        /// Возвращает окружность, расширенную так, чтобы включать указанную точку.
        /// </summary>
        public Circle2<TNumber> Encapsulate(in Vector2<TNumber> point)
        {
            var dist = Vector2<TNumber>.Distance(in Center, in point);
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Approximately(in Circle2<TNumber> other, double epsilon = 0.001)
        {
            return Approximately(in this, in other, epsilon);
        }

        /// <summary>
        /// Сериализация окружности в строку формата "CenterX;CenterY;Radius".
        /// </summary>
        public string SerializeToString()
        {
            return string.Create(CultureInfo.InvariantCulture, $"{Center.X};{Center.Y};{Radius}");
        }

        /// <summary>
        /// Конвертация окружности в другой числовой тип <typeparamref name="TTarget"/>.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Circle2<TTarget> ToCircle2<TTarget>()
            where TTarget : unmanaged, INumber<TTarget>
        {
            return new Circle2<TTarget>(Center.ToVector2<TTarget>(), TTarget.CreateChecked(Radius));
        }
        #endregion
    }
    /**@}*/
}