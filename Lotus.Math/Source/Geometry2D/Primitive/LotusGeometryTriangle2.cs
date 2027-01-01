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
    /// Структура треугольника в двухмерном пространстве.
    /// </summary>
    /// <typeparam name="TNumber">Числовой тип координат вершин треугольника.</typeparam>
    /// <remarks>
    /// Неизменяемая обобщённая реализация треугольника в двухмерном пространстве на базе Generic Math,
    /// задаваемая тремя вершинами (<see cref="A"/>, <see cref="B"/>, <see cref="C"/>).
    /// </remarks>
    [Serializable]
    [StructLayout(LayoutKind.Sequential)]
    public readonly struct Triangle2<TNumber> : IEquatable<Triangle2<TNumber>>, IComparable<Triangle2<TNumber>>, ISpanFormattable
        where TNumber : unmanaged, INumber<TNumber>
    {
        #region Const
        /// <summary>
        /// Вырожденный нулевой треугольник в начале координат.
        /// </summary>
        public static readonly Triangle2<TNumber> Zero = new(Vector2<TNumber>.Zero, Vector2<TNumber>.Zero, Vector2<TNumber>.Zero);
        #endregion

        #region Static fields
        /// <summary>
        /// Текстовый формат отображения параметров треугольника.
        /// </summary>
        public static string ToStringFormat = "A = ({0:0.00}, {1:0.00}); B = ({2:0.00}, {3:0.00}); C = ({4:0.00}, {5:0.00})";

        /// <summary>
        /// Текстовый формат отображения только значений параметров треугольника.
        /// </summary>
        public static string ToStringFormatValue = "{0:0.00}; {1:0.00}; {2:0.00}; {3:0.00}; {4:0.00}; {5:0.00}";
        #endregion

        #region Static methods
        /// <summary>
        /// Создание правильного (равностороннего) треугольника по центру, радиусу описанной окружности и углу поворота (в радианах).
        /// </summary>
        /// <param name="center">Центр треугольника.</param>
        /// <param name="circumradius">Радиус описанной окружности.</param>
        /// <param name="angleRadians">Угол поворота в радианах.</param>
        /// <returns>Равносторонний треугольник.</returns>
        public static Triangle2<TNumber> CreateEquilateral(in Vector2<TNumber> center, double circumradius, double angleRadians = 0.0)
        {
            var cx = double.CreateChecked(center.X);
            var cy = double.CreateChecked(center.Y);

            var step = (2.0 * Math.PI) / 3.0;
            var (sinA, cosA) = Math.SinCos(angleRadians);
            var (sinB, cosB) = Math.SinCos(angleRadians + step);
            var (sinC, cosC) = Math.SinCos(angleRadians + (2.0 * step));

            var a = new Vector2<TNumber>(TNumber.CreateChecked(cx + (circumradius * cosA)), TNumber.CreateChecked(cy + (circumradius * sinA)));
            var b = new Vector2<TNumber>(TNumber.CreateChecked(cx + (circumradius * cosB)), TNumber.CreateChecked(cy + (circumradius * sinB)));
            var c = new Vector2<TNumber>(TNumber.CreateChecked(cx + (circumradius * cosC)), TNumber.CreateChecked(cy + (circumradius * sinC)));

            return new Triangle2<TNumber>(a, b, c);
        }

        /// <summary>
        /// Линейная интерполяция двух треугольников по их вершинам.
        /// </summary>
        /// <param name="from">Исходный треугольник.</param>
        /// <param name="to">Целевой треугольник.</param>
        /// <param name="time">Время интерполяции (0..1).</param>
        /// <returns>Интерполированный треугольник.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Triangle2<TNumber> Lerp(in Triangle2<TNumber> from, in Triangle2<TNumber> to, double time)
        {
            return new Triangle2<TNumber>(
                Vector2<TNumber>.Lerp(in from.A, in to.A, time),
                Vector2<TNumber>.Lerp(in from.B, in to.B, time),
                Vector2<TNumber>.Lerp(in from.C, in to.C, time));
        }

        /// <summary>
        /// Аппроксимация равенства двух треугольников.
        /// </summary>
        /// <param name="first">Первый треугольник для проверки.</param>
        /// <param name="second">Второй треугольник для проверки.</param>
        /// <param name="epsilon">Погрешность.</param>
        /// <returns>Признак аппроксимации двух треугольников с заданной погрешностью.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Approximately(in Triangle2<TNumber> first, in Triangle2<TNumber> second, double epsilon = 0.001)
        {
            return Vector2<TNumber>.Approximately(in first.A, in second.A, epsilon) &&
                   Vector2<TNumber>.Approximately(in first.B, in second.B, epsilon) &&
                   Vector2<TNumber>.Approximately(in first.C, in second.C, epsilon);
        }

        /// <summary>
        /// Десериализация треугольника из строки формата "AX;AY;BX;BY;CX;CY".
        /// </summary>
        /// <param name="data">Строка для десериализации.</param>
        /// <returns>Десериализованный треугольник.</returns>
        public static Triangle2<TNumber> DeserializeFromString(ReadOnlySpan<char> data)
        {
            if (data.IsEmpty)
            {
                return Zero;
            }

            Span<Range> ranges = stackalloc Range[7];
            var count = data.Split(ranges, ';', StringSplitOptions.TrimEntries);
            if (count != 6)
            {
                throw new FormatException($"Некорректный формат строки треугольника: '{data}'. Ожидалось 6 значений через ';'.");
            }

            var ax = TNumber.Parse(data[ranges[0]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var ay = TNumber.Parse(data[ranges[1]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var bx = TNumber.Parse(data[ranges[2]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var by = TNumber.Parse(data[ranges[3]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var cx = TNumber.Parse(data[ranges[4]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var cy = TNumber.Parse(data[ranges[5]], NumberStyles.Any, CultureInfo.InvariantCulture);

            return new Triangle2<TNumber>(
                new Vector2<TNumber>(ax, ay),
                new Vector2<TNumber>(bx, by),
                new Vector2<TNumber>(cx, cy));
        }
        #endregion

        #region Fields
        /// <summary>
        /// Первая вершина треугольника (A).
        /// </summary>
        public readonly Vector2<TNumber> A;

        /// <summary>
        /// Вторая вершина треугольника (B).
        /// </summary>
        public readonly Vector2<TNumber> B;

        /// <summary>
        /// Третья вершина треугольника (C).
        /// </summary>
        public readonly Vector2<TNumber> C;
        #endregion

        #region Properties
        /// <summary>
        /// Сторона AB (от вершины A к B).
        /// </summary>
        public Segment2<TNumber> EdgeAB
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(A, B);
        }

        /// <summary>
        /// Сторона BC (от вершины B к C).
        /// </summary>
        public Segment2<TNumber> EdgeBC
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(B, C);
        }

        /// <summary>
        /// Сторона CA (от вершины C к A).
        /// </summary>
        public Segment2<TNumber> EdgeCA
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(C, A);
        }

        /// <summary>
        /// Длина стороны a (противолежащей вершине A, отрезок BC).
        /// </summary>
        public TNumber SideA
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => TNumber.CreateChecked(Vector2<TNumber>.Distance(in B, in C));
        }

        /// <summary>
        /// Длина стороны b (противолежащей вершине B, отрезок CA).
        /// </summary>
        public TNumber SideB
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => TNumber.CreateChecked(Vector2<TNumber>.Distance(in C, in A));
        }

        /// <summary>
        /// Длина стороны c (противолежащей вершине C, отрезок AB).
        /// </summary>
        public TNumber SideC
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => TNumber.CreateChecked(Vector2<TNumber>.Distance(in A, in B));
        }

        /// <summary>
        /// Периметр треугольника.
        /// </summary>
        public TNumber Perimeter
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => SideA + SideB + SideC;
        }

        /// <summary>
        /// Полупериметр треугольника.
        /// </summary>
        public TNumber SemiPerimeter
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Perimeter * TNumber.CreateChecked(0.5);
        }

        /// <summary>
        /// Знаковая удвоенная площадь треугольника: (B.X - A.X)*(C.Y - A.Y) - (B.Y - A.Y)*(C.X - A.X).
        /// Положительна при обходе вершин против часовой стрелки (CCW).
        /// </summary>
        public TNumber SignedDoubleArea
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                var abX = double.CreateChecked(B.X) - double.CreateChecked(A.X);
                var abY = double.CreateChecked(B.Y) - double.CreateChecked(A.Y);
                var acX = double.CreateChecked(C.X) - double.CreateChecked(A.X);
                var acY = double.CreateChecked(C.Y) - double.CreateChecked(A.Y);
                return TNumber.CreateChecked((abX * acY) - (abY * acX));
            }
        }

        /// <summary>
        /// Площадь треугольника.
        /// </summary>
        public TNumber Area
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => TNumber.Abs(SignedDoubleArea) * TNumber.CreateChecked(0.5);
        }

        /// <summary>
        /// Признак вырожденного треугольника (все три вершины лежат на одной прямой или совпадают).
        /// </summary>
        public bool IsDegenerate
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => TNumber.Abs(SignedDoubleArea) <= TNumber.CreateChecked(XMathConstants<TNumber>.ZeroTolerance);
        }

        /// <summary>
        /// Признак обхода вершин против часовой стрелки (CCW).
        /// </summary>
        public bool IsCounterClockwise
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => SignedDoubleArea > TNumber.Zero;
        }

        /// <summary>
        /// Центроид (центр тяжести / точка пересечения медиан) треугольника.
        /// </summary>
        public Vector2<TNumber> Centroid
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(
                TNumber.CreateChecked((double.CreateChecked(A.X) + double.CreateChecked(B.X) + double.CreateChecked(C.X)) / 3.0),
                TNumber.CreateChecked((double.CreateChecked(A.Y) + double.CreateChecked(B.Y) + double.CreateChecked(C.Y)) / 3.0));
        }

        /// <summary>
        /// Инцентр (центр вписанной окружности / точка пересечения биссектрис) треугольника.
        /// </summary>
        public Vector2<TNumber> Incenter
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                var a = SideA;
                var b = SideB;
                var c = SideC;
                var p = a + b + c;
                if (p <= TNumber.CreateChecked(XMathConstants<TNumber>.ZeroTolerance))
                {
                    return Centroid;
                }

                return new Vector2<TNumber>(
                    ((a * TNumber.CreateChecked(A.X)) + (b * TNumber.CreateChecked(B.X)) + (c * TNumber.CreateChecked(C.X))) / p,
                    ((a * TNumber.CreateChecked(A.Y)) + (b * TNumber.CreateChecked(B.Y)) + (c * TNumber.CreateChecked(C.Y))) / p);
            }
        }

        /// <summary>
        /// Радиус вписанной окружности (r = Area / SemiPerimeter).
        /// </summary>
        public TNumber Inradius
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                var s = SemiPerimeter;
                return s <= TNumber.CreateChecked(XMathConstants<TNumber>.ZeroTolerance) ? TNumber.Zero : Area / s;
            }
        }

        /// <summary>
        /// Вписанная окружность треугольника.
        /// </summary>
        public Circle2<TNumber> InscribedCircle
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(Incenter, Inradius);
        }

        /// <summary>
        /// Описанная окружность треугольника (возвращает <see cref="Circle2{T}.Empty"/> для вырожденного треугольника).
        /// </summary>
        public Circle2<TNumber> CircumscribedCircle
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Circle2<TNumber>.TryFromThreePoints(in A, in B, in C, out var circle)
                ? circle.ToCircle2<TNumber>()
                : Circle2<TNumber>.Empty;
        }

        /// <summary>
        /// Угол при вершине A в радианах.
        /// </summary>
        public TNumber AngleARadians
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                var b = double.CreateChecked(SideB);
                var c = double.CreateChecked(SideC);
                var denom = 2.0 * b * c;
                if (denom <= double.Epsilon) return TNumber.Zero;
                var a = double.CreateChecked(SideA);
                return TNumber.CreateChecked(Math.Acos(Math.Clamp(((b * b) + (c * c) - (a * a)) / denom, -1.0, 1.0)));
            }
        }

        /// <summary>
        /// Угол при вершине B в радианах.
        /// </summary>
        public TNumber AngleBRadians
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                var a = double.CreateChecked(SideA);
                var c = double.CreateChecked(SideC);
                var denom = 2.0 * a * c;
                if (denom <= double.Epsilon) return TNumber.Zero;
                var b = double.CreateChecked(SideB);
                return TNumber.CreateChecked(Math.Acos(Math.Clamp(((a * a) + (c * c) - (b * b)) / denom, -1.0, 1.0)));
            }
        }

        /// <summary>
        /// Угол при вершине C в радианах.
        /// </summary>
        public TNumber AngleCRadians
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                var a = double.CreateChecked(SideA);
                var b = double.CreateChecked(SideB);
                var denom = 2.0 * a * b;
                if (denom <= double.Epsilon) return TNumber.Zero;
                var c = double.CreateChecked(SideC);
                return TNumber.CreateChecked(Math.Acos(Math.Clamp(((a * a) + (b * b) - (c * c)) / denom, -1.0, 1.0)));
            }
        }

        /// <summary>
        /// Угол при вершине A в градусах.
        /// </summary>
        public TNumber AngleADegrees =>  AngleARadians * TNumber.CreateChecked(180.0 / Math.PI);

        /// <summary>
        /// Угол при вершине B в градусах.
        /// </summary>
        public TNumber AngleBDegrees => AngleBRadians * TNumber.CreateChecked(180.0 / Math.PI);

        /// <summary>
        /// Угол при вершине C в градусах.
        /// </summary>
        public TNumber AngleCDegrees => AngleCRadians * TNumber.CreateChecked(180.0 / Math.PI);

        /// <summary>
        /// Ограничивающий прямоугольник (AABB) треугольника.
        /// </summary>
        public Bounds2<TNumber> Bounds
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                var minX = TNumber.Min(A.X, TNumber.Min(B.X, C.X));
                var minY = TNumber.Min(A.Y, TNumber.Min(B.Y, C.Y));
                var maxX = TNumber.Max(A.X, TNumber.Max(B.X, C.X));
                var maxY = TNumber.Max(A.Y, TNumber.Max(B.Y, C.Y));
                return new Bounds2<TNumber>(minX, minY, maxX, maxY);
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует треугольник тремя вершинами.
        /// </summary>
        /// <param name="a">Первая вершина треугольника.</param>
        /// <param name="b">Вторая вершина треугольника.</param>
        /// <param name="c">Третья вершина треугольника.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Triangle2(Vector2<TNumber> a, Vector2<TNumber> b, Vector2<TNumber> c)
        {
            A = a;
            B = b;
            C = c;
        }

        /// <summary>
        /// Конструктор инициализирует треугольник координатами трёх вершин.
        /// </summary>
        /// <param name="ax">X-координата первой вершины треугольника.</param>
        /// <param name="ay">Y-координата первой вершины треугольника.</param>
        /// <param name="bx">X-координата второй вершины треугольника.</param>
        /// <param name="by">Y-координата второй вершины треугольника.</param>
        /// <param name="cx">X-координата третьей вершины треугольника.</param>
        /// <param name="cy">Y-координата третьей вершины треугольника.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Triangle2(TNumber ax, TNumber ay, TNumber bx, TNumber by, TNumber cx, TNumber cy)
        {
            A = new Vector2<TNumber>(ax, ay);
            B = new Vector2<TNumber>(bx, by);
            C = new Vector2<TNumber>(cx, cy);
        }

        /// <summary>
        /// Конструктор инициализирует треугольник копированием другого треугольника.
        /// </summary>
        /// <param name="source">Исходный треугольник.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Triangle2(Triangle2<TNumber> source)
        {
            A = source.A;
            B = source.B;
            C = source.C;
        }

        /// <summary>
        /// Конструктор инициализирует треугольник из векторов <see cref="System.Numerics.Vector2"/>.
        /// </summary>
        /// <param name="a">Первая вершина треугольника.</param>
        /// <param name="b">Вторая вершина треугольника.</param>
        /// <param name="c">Третья вершина треугольника.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Triangle2(System.Numerics.Vector2 a, System.Numerics.Vector2 b, System.Numerics.Vector2 c)
        {
            A = new Vector2<TNumber>(a);
            B = new Vector2<TNumber>(b);
            C = new Vector2<TNumber>(c);
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Конструктор инициализирует треугольник из векторов <see cref="UnityEngine.Vector2"/>.
        /// </summary>
        /// <param name="a">Первая вершина треугольника.</param>
        /// <param name="b">Вторая вершина треугольника.</param>
        /// <param name="c">Третья вершина треугольника.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Triangle2(UnityEngine.Vector2 a, UnityEngine.Vector2 b, UnityEngine.Vector2 c)
        {
            A = new Vector2<TNumber>(a);
            B = new Vector2<TNumber>(b);
            C = new Vector2<TNumber>(c);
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
            return obj is Triangle2<TNumber> triangle && Equals(triangle);
        }

        /// <summary>
        /// Проверка равенства треугольников по значению.
        /// </summary>
        /// <param name="other">Другой треугольник для сравнения.</param>
        /// <returns>Признак равенства текущего треугольника другому треугольнику.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(Triangle2<TNumber> other)
        {
            return A == other.A && B == other.B && C == other.C;
        }

        /// <summary>
        /// Лексикографическое сравнение треугольников (последовательно по вершинам A, B и C).
        /// </summary>
        /// <param name="other">Другой треугольник для сравнения.</param>
        /// <returns>Результат лексикографического сравнения треугольников.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CompareTo(Triangle2<TNumber> other)
        {
            var cmpA = A.CompareTo(other.A);
            if (cmpA != 0) return cmpA;

            var cmpB = B.CompareTo(other.B);
            return cmpB != 0 ? cmpB : C.CompareTo(other.C);
        }

        /// <summary>
        /// Получение хеш-кода треугольника.
        /// </summary>
        /// <returns>Хеш-код треугольника.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override int GetHashCode()
        {
            return HashCode.Combine(A, B, C);
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Текстовое представление треугольника.</returns>
        public override string ToString()
        {
            return string.Format(CultureInfo.InvariantCulture, ToStringFormat, A.X, A.Y, B.X, B.Y, C.X, C.Y);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с указанным форматом компонент.
        /// </summary>
        /// <param name="format">Формат компонент.</param>
        /// <param name="formatProvider">Поставщик формата.</param>
        /// <returns>Текстовое представление треугольника с указанным форматом компонент.</returns>
        public string ToString(string? format, IFormatProvider? formatProvider = null)
        {
            var provider = formatProvider ?? CultureInfo.InvariantCulture;
            return $"A = ({A.X.ToString(format, provider)}, {A.Y.ToString(format, provider)}); " +
                   $"B = ({B.X.ToString(format, provider)}, {B.Y.ToString(format, provider)}); " +
                   $"C = ({C.X.ToString(format, provider)}, {C.Y.ToString(format, provider)})";
        }

        /// <summary>
        /// Форматирование треугольника в буфер символов без аллокаций.
        /// </summary>
        /// <param name="destination">Буфер для результата.</param>
        /// <param name="charsWritten">Количество записанных символов.</param>
        /// <param name="format">Формат компонент.</param>
        /// <param name="provider">Поставщик формата.</param>
        /// <returns>Признак успешности форматирования.</returns>
        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null)
        {
            var fmtProvider = provider ?? CultureInfo.InvariantCulture;
            var fmt = format.IsEmpty ? null : format.ToString();
            return destination.TryWrite(fmtProvider,
                $"A = ({A.X.ToString(fmt, fmtProvider)}, {A.Y.ToString(fmt, fmtProvider)}); " +
                $"B = ({B.X.ToString(fmt, fmtProvider)}, {B.Y.ToString(fmt, fmtProvider)}); " +
                $"C = ({C.X.ToString(fmt, fmtProvider)}, {C.Y.ToString(fmt, fmtProvider)})",
                out charsWritten);
        }

        /// <summary>
        /// Преобразование к текстовому представлению только значений координат вершин.
        /// </summary>
        /// <returns>Текстовое представление только значений координат вершин.</returns>
        public string ToStringValue()
        {
            return string.Format(CultureInfo.InvariantCulture, ToStringFormatValue, A.X, A.Y, B.X, B.Y, C.X, C.Y);
        }

        /// <summary>
        /// Преобразование к текстовому представлению только значений координат вершин с указанным форматом.
        /// </summary>
        /// <param name="format">Формат компонент.</param>
        /// <returns>Текстовое представление только значений координат вершин с указанным форматом.</returns>
        public string ToStringValue(string format)
        {
            var provider = CultureInfo.InvariantCulture;
            return $"{A.X.ToString(format, provider)}; {A.Y.ToString(format, provider)}; " +
                   $"{B.X.ToString(format, provider)}; {B.Y.ToString(format, provider)}; " +
                   $"{C.X.ToString(format, provider)}; {C.Y.ToString(format, provider)}";
        }
        #endregion

        #region Operators
        /// <summary>
        /// Сравнение треугольников на равенство.
        /// </summary>
        /// <param name="left">Левый треугольник для сравнения.</param>
        /// <param name="right">Правый треугольник для сравнения.</param>
        /// <returns>Признак равенства левого и правого треугольников.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator ==(Triangle2<TNumber> left, Triangle2<TNumber> right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Сравнение треугольников на неравенство.
        /// </summary>
        /// <param name="left">Левый треугольник для сравнения.</param>
        /// <param name="right">Правый треугольник для сравнения.</param>
        /// <returns>Признак неравенства левого и правого треугольников.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator !=(Triangle2<TNumber> left, Triangle2<TNumber> right)
        {
            return !left.Equals(right);
        }

        /// <summary>
        /// Лексикографическое сравнение "меньше".
        /// </summary>
        /// <param name="left">Левый треугольник для сравнения.</param>
        /// <param name="right">Правый треугольник для сравнения.</param>
        /// <returns>Признак меньшести левого и правого треугольников.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <(Triangle2<TNumber> left, Triangle2<TNumber> right)
        {
            return left.CompareTo(right) < 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "больше".
        /// </summary>
        /// <param name="left">Левый треугольник для сравнения.</param>
        /// <param name="right">Правый треугольник для сравнения.</param>
        /// <returns>Признак большести левого и правого треугольников.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >(Triangle2<TNumber> left, Triangle2<TNumber> right)
        {
            return left.CompareTo(right) > 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "меньше или равно".
        /// </summary>
        /// <param name="left">Левый треугольник для сравнения.</param>
        /// <param name="right">Правый треугольник для сравнения.</param>
        /// <returns>Признак меньшести или равенства левого и правого треугольников.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <=(Triangle2<TNumber> left, Triangle2<TNumber> right)
        {
            return left.CompareTo(right) <= 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "больше или равно".
        /// </summary>
        /// <param name="left">Левый треугольник для сравнения.</param>
        /// <param name="right">Правый треугольник для сравнения.</param>
        /// <returns>Признак большести или равенства левого и правого треугольников.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >=(Triangle2<TNumber> left, Triangle2<TNumber> right)
        {
            return left.CompareTo(right) >= 0;
        }
        #endregion

        #region Indexer
        /// <summary>
        /// Доступ к вершинам треугольника по индексу (0 — A, 1 — B, 2 — C).
        /// </summary>
        /// <param name="index">Индекс вершины треугольника (0 — A, 1 — B, 2 — C).</param>
        /// <returns>Вершина треугольника по индексу.</returns>
        public Vector2<TNumber> this[int index]
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => index switch
            {
                0 => A,
                1 => B,
                2 => C,
                _ => throw new ArgumentOutOfRangeException(nameof(index), "Индекс вершины Triangle2 должен быть от 0 до 2.")
            };
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Возвращает копию треугольника с изменённой вершиной A.
        /// </summary>
        /// <param name="a">Новая вершина A.</param>
        /// <returns>Копия треугольника с изменённой вершиной A.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Triangle2<TNumber> WithA(in Vector2<TNumber> a) => new(a, B, C);

        /// <summary>
        /// Возвращает копию треугольника с изменённой вершиной B.
        /// </summary>
        /// <param name="b">Новая вершина B.</param>
        /// <returns>Копия треугольника с изменённой вершиной B.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Triangle2<TNumber> WithB(in Vector2<TNumber> b) => new(A, b, C);

        /// <summary>
        /// Возвращает копию треугольника с изменённой вершиной C.
        /// </summary>
        /// <param name="c">Новая вершина C.</param>
        /// <returns>Копия треугольника с изменённой вершиной C.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Triangle2<TNumber> WithC(in Vector2<TNumber> c) => new(A, B, c);

        /// <summary>
        /// Возвращает треугольник с противоположным порядком обхода вершин (A, C, B).
        /// </summary>
        /// <returns>Копия треугольника с противоположным порядком обхода вершин (A, C, B).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Triangle2<TNumber> Reversed() => new(A, C, B);

        /// <summary>
        /// Возвращает треугольник с гарантированным обходом вершин против часовой стрелки (CCW).
        /// </summary>
        /// <returns>Копия треугольника с гарантированным обходом вершин против часовой стрелки (CCW).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Triangle2<TNumber> EnsureCounterClockwise() => SignedDoubleArea < TNumber.Zero ? Reversed() : this;

        /// <summary>
        /// Возвращает треугольник с гарантированным обходом вершин по часовой стрелке (CW).
        /// </summary>
        /// <returns>Копия треугольника с гарантированным обходом вершин по часовой стрелке (CW).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Triangle2<TNumber> EnsureClockwise() => SignedDoubleArea > TNumber.Zero ? Reversed() : this;

        /// <summary>
        /// Возвращает треугольник, смещённый на заданный вектор.
        /// </summary>
        /// <param name="offset">Вектор смещения.</param>
        /// <returns>Копия треугольника, смещённого на заданный вектор.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Triangle2<TNumber> Offset(in Vector2<TNumber> offset) => new(A + offset, B + offset, C + offset);

        /// <summary>
        /// Возвращает треугольник, смещённый на заданные значения.
        /// </summary>
        /// <param name="dx">Значение смещения по X.</param>
        /// <param name="dy">Значение смещения по Y.</param>
        /// <returns>Копия треугольника, смещённого на заданные значения.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Triangle2<TNumber> Offset(TNumber dx, TNumber dy) => new(A.Offset(dx, dy), B.Offset(dx, dy), C.Offset(dx, dy));

        /// <summary>
        /// Вычисление барицентрических координат (u, v, w) точки относительно треугольника (u + v + w = 1).
        /// </summary>
        /// <param name="point">Точка для вычисления барицентрических координат.</param>
        /// <returns>Барицентрические координаты точки относительно треугольника (u, v, w).</returns>
        public (TNumber U, TNumber V, TNumber W) GetBarycentric(in Vector2<TNumber> point)
        {
            var ax = double.CreateChecked(A.X);
            var ay = double.CreateChecked(A.Y);
            var bx = double.CreateChecked(B.X);
            var by = double.CreateChecked(B.Y);
            var cx = double.CreateChecked(C.X);
            var cy = double.CreateChecked(C.Y);
            var px = double.CreateChecked(point.X);
            var py = double.CreateChecked(point.Y);

            var v0x = bx - ax;
            var v0y = by - ay;
            var v1x = cx - ax;
            var v1y = cy - ay;
            var v2x = px - ax;
            var v2y = py - ay;

            var denom = (v0x * v1y) - (v1x * v0y);
            if (Math.Abs(denom) <= double.Epsilon)
            {
                return (TNumber.One / TNumber.CreateChecked(3.0), 
                        TNumber.One / TNumber.CreateChecked(3.0), 
                        TNumber.One / TNumber.CreateChecked(3.0));
            }

            var v = ((v2x * v1y) - (v1x * v2y)) / denom;
            var w = ((v0x * v2y) - (v2x * v0y)) / denom;
            var u = 1.0 - v - w;

            return (TNumber.CreateChecked(u), TNumber.CreateChecked(v), TNumber.CreateChecked(w));
        }

        /// <summary>
        /// Получение точки по её барицентрическим координатам (u, v, w): u*A + v*B + w*C.
        /// </summary>
        /// <param name="u">Барицентрическая координата u.</param>
        /// <param name="v">Барицентрическая координата v.</param>
        /// <param name="w">Барицентрическая координата w.</param>
        /// <returns>Точка по барицентрическим координатам (u, v, w).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> FromBarycentric(double u, double v, double w)
        {
            return new Vector2<TNumber>(
                TNumber.CreateChecked((u * double.CreateChecked(A.X)) + (v * double.CreateChecked(B.X)) + (w * double.CreateChecked(C.X))),
                TNumber.CreateChecked((u * double.CreateChecked(A.Y)) + (v * double.CreateChecked(B.Y)) + (w * double.CreateChecked(C.Y))));
        }

        /// <summary>
        /// Проверка попадания точки внутрь треугольника (включая границы).
        /// </summary>
        /// <param name="point">Точка для проверки попадания внутрь треугольника.</param>
        /// <param name="epsilon">Порог точности.</param>
        /// <returns>Признак попадания точки внутрь треугольника.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(in Vector2<TNumber> point, double epsilon = 1e-9)
        {
            var (u, v, w) = GetBarycentric(in point);
            return u >= -TNumber.CreateChecked(epsilon) && 
                    v >= -TNumber.CreateChecked(epsilon) && 
                    w >= -TNumber.CreateChecked(epsilon);
        }

        /// <summary>
        /// Проверка полного вхождения другого треугольника внутрь текущего.
        /// </summary>
        /// <param name="other">Другой треугольник для проверки полного вхождения внутрь текущего.</param>
        /// <param name="epsilon">Порог точности.</param>
        /// <returns>Признак полного вхождения другого треугольника внутрь текущего.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(in Triangle2<TNumber> other, double epsilon = 1e-9)
        {
            return Contains(in other.A, epsilon) &&
                   Contains(in other.B, epsilon) &&
                   Contains(in other.C, epsilon);
        }

        /// <summary>
        /// Проверка пересечения с отрезком.
        /// </summary>
        /// <param name="segment">Отрезок для проверки пересечения с треугольником.</param>
        /// <returns>Признак пересечения отрезка с треугольником.</returns>
        public bool IntersectsWith(in Segment2<TNumber> segment)
        {
            if (Contains(in segment.Start) || Contains(in segment.End))
            {
                return true;
            }

            return EdgeAB.IntersectsWith(in segment) ||
                   EdgeBC.IntersectsWith(in segment) ||
                   EdgeCA.IntersectsWith(in segment);
        }

        /// <summary>
        /// Проверка пересечения или наложения двух треугольников.
        /// </summary>
        /// <param name="other">Другой треугольник для проверки пересечения или наложения.</param>
        /// <returns>Признак пересечения или наложения двух треугольников.</returns>
        public bool IntersectsWith(in Triangle2<TNumber> other)
        {
            if (!Bounds.IntersectsWith(other.Bounds))
            {
                return false;
            }

            if (Contains(in other.A) || Contains(in other.B) || Contains(in other.C) ||
                other.Contains(in A) || other.Contains(in B) || other.Contains(in C))
            {
                return true;
            }

            return EdgeAB.IntersectsWith(other.EdgeAB) || EdgeAB.IntersectsWith(other.EdgeBC) || EdgeAB.IntersectsWith(other.EdgeCA) ||
                   EdgeBC.IntersectsWith(other.EdgeAB) || EdgeBC.IntersectsWith(other.EdgeBC) || EdgeBC.IntersectsWith(other.EdgeCA) ||
                   EdgeCA.IntersectsWith(other.EdgeAB) || EdgeCA.IntersectsWith(other.EdgeBC) || EdgeCA.IntersectsWith(other.EdgeCA);
        }

        /// <summary>
        /// Проверка пересечения треугольника с окружностью (кругом).
        /// </summary>
        /// <param name="circle">Окружность для проверки пересечения с треугольником.</param>
        /// <returns>Признак пересечения треугольника с окружностью (кругом).</returns>
        public bool IntersectsWith(in Circle2<TNumber> circle)
        {
            if (Contains(in circle.Center))
            {
                return true;
            }

            return EdgeAB.IntersectsWith(in circle) ||
                   EdgeBC.IntersectsWith(in circle) ||
                   EdgeCA.IntersectsWith(in circle);
        }

        /// <summary>
        /// Проверка пересечения треугольника с прямоугольником.
        /// </summary>
        /// <param name="rect">Прямоугольник для проверки пересечения с треугольником.</param>
        /// <returns>Признак пересечения треугольника с прямоугольником.</returns>
        public bool IntersectsWith(in Rect2<TNumber> rect)
        {
            var rectBounds = new Bounds2<TNumber>(rect);
            if (!Bounds.IntersectsWith(in rectBounds))
            {
                return false;
            }

            if (rect.Contains(in A) || rect.Contains(in B) || rect.Contains(in C) ||
                Contains(rect.PointTopLeft) || Contains(rect.PointTopRight) ||
                Contains(rect.PointBottomLeft) || Contains(rect.PointBottomRight))
            {
                return true;
            }

            return EdgeAB.IntersectsWith(in rect) ||
                   EdgeBC.IntersectsWith(in rect) ||
                   EdgeCA.IntersectsWith(in rect);
        }

        /// <summary>
        /// Вычисление ближайшей точки на треугольнике (внутри или на сторонах) к заданной точке.
        /// </summary>
        /// <param name="point">Точка для вычисления ближайшей точки на треугольнике.</param>
        /// <returns>Ближайшая точка на треугольнике (внутри или на сторонах) к заданной точке.</returns>
        public Vector2<TNumber> ClosestPoint(in Vector2<TNumber> point)
        {
            if (Contains(in point))
            {
                return new Vector2<TNumber>(TNumber.CreateChecked(point.X), TNumber.CreateChecked(point.Y));
            }

            var target = new Vector2<double>(double.CreateChecked(point.X), double.CreateChecked(point.Y));

            var pAB = EdgeAB.ClosestPoint(in point).ToVector2<double>();
            var pBC = EdgeBC.ClosestPoint(in point).ToVector2<double>();
            var pCA = EdgeCA.ClosestPoint(in point).ToVector2<double>();

            var dAB = Vector2<double>.SqrDistance(in pAB, in target);
            var dBC = Vector2<double>.SqrDistance(in pBC, in target);
            var dCA = Vector2<double>.SqrDistance(in pCA, in target);

            if (dAB <= dBC && dAB <= dCA) return pAB.ToVector2<TNumber>();
            if (dBC <= dCA) return pBC.ToVector2<TNumber>();
            return pCA.ToVector2<TNumber>();
        }

        /// <summary>
        /// Вычисление кратчайшего расстояния от точки до треугольника (0, если точка внутри).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber DistanceToPoint(in Vector2<TNumber> point)
        {
            var closest = ClosestPoint(in point).ToVector2<double>();
            var target = new Vector2<double>(double.CreateChecked(point.X), double.CreateChecked(point.Y));
            return TNumber.CreateChecked(Vector2<double>.Distance(in closest, in target));
        }

        /// <summary>
        /// Трансформация треугольника матрицей <see cref="Matrix3x2{TNumber}"/>.
        /// </summary>
        /// <param name="matrix">Матрица трансформации.</param>
        /// <returns>Трансформированный треугольник.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Triangle2<TNumber> Transform(in Matrix3x2<TNumber> matrix)
        {
            return new Triangle2<TNumber>(
                A.TransformAsPoint(in matrix),
                B.TransformAsPoint(in matrix),
                C.TransformAsPoint(in matrix));
        }

        /// <summary>
        /// Аппроксимация равенства двух треугольников.
        /// </summary>
        /// <param name="other">Другой треугольник для проверки аппроксимации равенства.</param>
        /// <param name="epsilon">Порог точности.</param>
        /// <returns>Признак аппроксимации равенства двух треугольников.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Approximately(in Triangle2<TNumber> other, double epsilon = 0.001)
        {
            return Approximately(in this, in other, epsilon);
        }

        /// <summary>
        /// Сериализация треугольника в строку формата "AX;AY;BX;BY;CX;CY".
        /// </summary>
        /// <returns>Строковое представление треугольника в формате "AX;AY;BX;BY;CX;CY".</returns>
        public string SerializeToString()
        {
            return string.Create(CultureInfo.InvariantCulture, $"{A.X};{A.Y};{B.X};{B.Y};{C.X};{C.Y}");
        }

        /// <summary>
        /// Конвертация треугольника в другой числовой тип <typeparamref name="TTarget"/>.
        /// </summary>
        /// <typeparam name="TTarget">Тип числового формата.</typeparam>
        /// <returns>Треугольник в другом числовом формате.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Triangle2<TTarget> ToTriangle2<TTarget>()
            where TTarget : unmanaged, INumber<TTarget>
        {
            return new Triangle2<TTarget>(
                A.ToVector2<TTarget>(),
                B.ToVector2<TTarget>(),
                C.ToVector2<TTarget>());
        }
        #endregion
    }
    /**@}*/
}
