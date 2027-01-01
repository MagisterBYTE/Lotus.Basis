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
    /// Структура кругового сектора (площадной фигуры) в двухмерном пространстве.
    /// </summary>
    /// <typeparam name="TNumber">Числовой тип координат центра и радиуса сектора.</typeparam>
    /// <remarks>
    /// Неизменяемая обобщённая реализация кругового сектора в двухмерном пространстве на базе Generic Math,
    /// задаваемая центром (<see cref="Center"/>), радиусом (<see cref="Radius"/>), начальным углом (<see cref="StartAngle"/>)
    /// и углом раствора (<see cref="SweepAngle"/>) в радианах.
    /// </remarks>
    [Serializable]
    [StructLayout(LayoutKind.Sequential)]
    public readonly struct Sector2<TNumber> : IEquatable<Sector2<TNumber>>, IComparable<Sector2<TNumber>>, ISpanFormattable
        where TNumber : unmanaged, INumber<TNumber>
    {
        #region Const
        /// <summary>
        /// Пустой сектор в начале координат.
        /// </summary>
        public static readonly Sector2<TNumber> Empty = new(Vector2<TNumber>.Zero, TNumber.Zero, 0.0, 0.0);

        /// <summary>
        /// Полный единичный круг в виде сектора [0..2π].
        /// </summary>
        public static readonly Sector2<TNumber> FullUnit = new(Vector2<TNumber>.Zero, TNumber.One, 0.0, Math.PI * 2.0);
        #endregion

        #region Static fields
        /// <summary>
        /// Текстовый формат отображения параметров сектора.
        /// </summary>
        public static string ToStringFormat = "Center = {0:0.00}, {1:0.00}; Radius = {2:0.00}; Start = {3:0.00} rad; Sweep = {4:0.00} rad";

        /// <summary>
        /// Текстовый формат отображения только значений параметров сектора.
        /// </summary>
        public static string ToStringFormatValue = "{0:0.00}; {1:0.00}; {2:0.00}; {3:0.00}; {4:0.00}";
        #endregion

        #region Static methods
        /// <summary>
        /// Создание сектора из позиции, вектора взгляда (направления), угла обзора (FOV в радианах) и дальности обзора.
        /// </summary>
        /// <param name="position">Точка наблюдателя (центр сектора).</param>
        /// <param name="lookDirection">Вектор взгляда (направление центральной оси сектора).</param>
        /// <param name="fovRadians">Полный угол обзора в радианах.</param>
        /// <param name="viewDistance">Дальность обзора (радиус сектора).</param>
        /// <returns>Сформированный круговой сектор.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Sector2<TNumber> FromViewCone(in Vector2<TNumber> position, in Vector2<TNumber> lookDirection, double fovRadians, TNumber viewDistance)
        {
            var centerAngle = Math.Atan2(double.CreateChecked(lookDirection.Y), double.CreateChecked(lookDirection.X));
            var halfFov = fovRadians * 0.5;
            return new Sector2<TNumber>(position, viewDistance, centerAngle - halfFov, fovRadians);
        }

        /// <summary>
        /// Создание сектора из позиции, вектора взгляда (направления), угла обзора (FOV в градусах) и дальности обзора.
        /// </summary>
        /// <param name="position">Точка наблюдателя (центр сектора).</param>
        /// <param name="lookDirection">Вектор взгляда (направление центральной оси сектора).</param>
        /// <param name="fovDegrees">Полный угол обзора в градусах.</param>
        /// <param name="viewDistance">Дальность обзора (радиус сектора).</param>
        /// <returns>Сформированный круговой сектор.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Sector2<TNumber> FromViewConeDegrees(in Vector2<TNumber> position, in Vector2<TNumber> lookDirection, double fovDegrees, TNumber viewDistance)
        {
            return FromViewCone(in position, in lookDirection, fovDegrees * (Math.PI / 180.0), viewDistance);
        }

        /// <summary>
        /// Создание сектора по центру, радиусу, начальному и конечному углам в радианах (против часовой стрелки).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Sector2<TNumber> FromStartEndAngles(in Vector2<TNumber> center, TNumber radius, double startAngleRadians, double endAngleRadians)
        {
            var sweep = NormalizeAnglePositive(endAngleRadians - startAngleRadians);
            return new Sector2<TNumber>(center, radius, startAngleRadians, sweep);
        }

        /// <summary>
        /// Создание сектора по центру, радиусу, начальному углу и углу раствора в градусах.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Sector2<TNumber> FromDegrees(in Vector2<TNumber> center, TNumber radius, double startAngleDegrees, double sweepAngleDegrees)
        {
            const double degToRad = Math.PI / 180.0;
            return new Sector2<TNumber>(center, radius, startAngleDegrees * degToRad, sweepAngleDegrees * degToRad);
        }

        /// <summary>
        /// Создание сектора по центру и двум граничным точкам (радиус вычисляется по первой точке, угол — от первой ко второй против часовой стрелки).
        /// </summary>
        public static Sector2<TNumber> FromPoints(in Vector2<TNumber> center, in Vector2<TNumber> startPoint, in Vector2<TNumber> endPoint)
        {
            var r = Vector2<TNumber>.Distance(in center, in startPoint);
            var startAngle = Math.Atan2(
                double.CreateChecked(startPoint.Y) - double.CreateChecked(center.Y),
                double.CreateChecked(startPoint.X) - double.CreateChecked(center.X));
            var endAngle = Math.Atan2(
                double.CreateChecked(endPoint.Y) - double.CreateChecked(center.Y),
                double.CreateChecked(endPoint.X) - double.CreateChecked(center.X));

            var sweep = NormalizeAnglePositive(endAngle - startAngle);
            return new Sector2<TNumber>(center, TNumber.CreateChecked(r), startAngle, sweep);
        }

        /// <summary>
        /// Линейная интерполяция двух секторов.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Sector2<TNumber> Lerp(in Sector2<TNumber> from, in Sector2<TNumber> to, double time)
        {
            var center = Vector2<TNumber>.Lerp(in from.Center, in to.Center, time);
            var rFrom = double.CreateChecked(from.Radius);
            var rTo = double.CreateChecked(to.Radius);

            return new Sector2<TNumber>(
                center,
                TNumber.CreateChecked(rFrom + ((rTo - rFrom) * time)),
                from.StartAngle + ((to.StartAngle - from.StartAngle) * time),
                from.SweepAngle + ((to.SweepAngle - from.SweepAngle) * time));
        }

        /// <summary>
        /// Аппроксимация равенства двух секторов.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Approximately(in Sector2<TNumber> a, in Sector2<TNumber> b, double epsilon = 0.001)
        {
            return Vector2<TNumber>.Approximately(in a.Center, in b.Center, epsilon) &&
                   Math.Abs(double.CreateChecked(a.Radius) - double.CreateChecked(b.Radius)) < epsilon &&
                   Math.Abs(a.StartAngle - b.StartAngle) < epsilon &&
                   Math.Abs(a.SweepAngle - b.SweepAngle) < epsilon;
        }

        /// <summary>
        /// Десериализация сектора из строки формата "CenterX;CenterY;Radius;StartAngleRad;SweepAngleRad".
        /// </summary>
        public static Sector2<TNumber> DeserializeFromString(ReadOnlySpan<char> data)
        {
            if (data.IsEmpty)
            {
                return Empty;
            }

            Span<Range> ranges = stackalloc Range[6];
            var count = data.Split(ranges, ';', StringSplitOptions.TrimEntries);
            if (count != 5)
            {
                throw new FormatException($"Некорректный формат строки сектора: '{data}'. Ожидалось 5 значений через ';'.");
            }

            var cx = TNumber.Parse(data[ranges[0]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var cy = TNumber.Parse(data[ranges[1]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var r = TNumber.Parse(data[ranges[2]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var start = double.Parse(data[ranges[3]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var sweep = double.Parse(data[ranges[4]], NumberStyles.Any, CultureInfo.InvariantCulture);

            return new Sector2<TNumber>(new Vector2<TNumber>(cx, cy), r, start, sweep);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static double NormalizeAnglePositive(double angle)
        {
            const double twoPi = Math.PI * 2.0;
            var res = angle % twoPi;
            return res < 0.0 ? res + twoPi : res;
        }
        #endregion

        #region Fields
        /// <summary>
        /// Центр (вершина) сектора.
        /// </summary>
        public readonly Vector2<TNumber> Center;

        /// <summary>
        /// Радиус сектора.
        /// </summary>
        public readonly TNumber Radius;

        /// <summary>
        /// Начальный угол сектора в радианах относительно оси X.
        /// </summary>
        public readonly double StartAngle;

        /// <summary>
        /// Угол раствора (дуги) сектора в радианах (положительный — против часовой стрелки, отрицательный — по часовой).
        /// </summary>
        public readonly double SweepAngle;
        #endregion

        #region Properties
        /// <summary>
        /// Конечный угол сектора в радианах (StartAngle + SweepAngle).
        /// </summary>
        public double EndAngle
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => StartAngle + SweepAngle;
        }

        /// <summary>
        /// Биссектриса (средний угол направления) сектора в радианах (StartAngle + SweepAngle / 2).
        /// </summary>
        public double CenterAngle
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => StartAngle + (SweepAngle * 0.5);
        }

        /// <summary>
        /// Начальный угол в градусах.
        /// </summary>
        public double StartAngleDegrees
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => StartAngle * (180.0 / Math.PI);
        }

        /// <summary>
        /// Угол раствора (FOV) в градусах.
        /// </summary>
        public double SweepAngleDegrees
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => SweepAngle * (180.0 / Math.PI);
        }

        /// <summary>
        /// Конечный угол в градусах.
        /// </summary>
        public double EndAngleDegrees
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => EndAngle * (180.0 / Math.PI);
        }

        /// <summary>
        /// Абсолютный угол раствора в радианах, ограниченный полным кругом [0..2π].
        /// </summary>
        public double ClampedSweepRadians
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Math.Min(Math.Abs(SweepAngle), Math.PI * 2.0);
        }

        /// <summary>
        /// Единичный вектор направления центральной оси (взгляда) сектора.
        /// </summary>
        public Vector2<double> LookDirection
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                var (sin, cos) = Math.SinCos(CenterAngle);
                return new Vector2<double>(cos, sin);
            }
        }

        /// <summary>
        /// Единичный вектор начального луча сектора.
        /// </summary>
        public Vector2<double> StartDirection
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                var (sin, cos) = Math.SinCos(StartAngle);
                return new Vector2<double>(cos, sin);
            }
        }

        /// <summary>
        /// Единичный вектор конечного луча сектора.
        /// </summary>
        public Vector2<double> EndDirection
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                var (sin, cos) = Math.SinCos(EndAngle);
                return new Vector2<double>(cos, sin);
            }
        }

        /// <summary>
        /// Начальная точка дуги сектора.
        /// </summary>
        public Vector2<double> StartPoint
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => GetArcPoint(0.0);
        }

        /// <summary>
        /// Средняя точка дуги сектора (на оси взгляда).
        /// </summary>
        public Vector2<double> MidArcPoint
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => GetArcPoint(0.5);
        }

        /// <summary>
        /// Конечная точка дуги сектора.
        /// </summary>
        public Vector2<double> EndPoint
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => GetArcPoint(1.0);
        }

        /// <summary>
        /// Начальный радиальный отрезок (от центра к началу дуги).
        /// </summary>
        public Segment2<double> StartEdge
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(Center.ToVector2<double>(), StartPoint);
        }

        /// <summary>
        /// Конечный радиальный отрезок (от центра к концу дуги).
        /// </summary>
        public Segment2<double> EndEdge
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(Center.ToVector2<double>(), EndPoint);
        }

        /// <summary>
        /// Признак пустого (вырожденного) сектора (радиус <= 0 или угол раствора == 0).
        /// </summary>
        public bool IsEmpty
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Radius <= TNumber.Zero || Math.Abs(SweepAngle) <= double.Epsilon;
        }

        /// <summary>
        /// Признак того, что сектор охватывает полный круг (|SweepAngle| >= 2π).
        /// </summary>
        public bool IsFullCircle
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Math.Abs(SweepAngle) >= (Math.PI * 2.0) - 1e-9;
        }

        /// <summary>
        /// Длина дуги сектора (R * θ).
        /// </summary>
        public double ArcLength
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => double.CreateChecked(Radius) * ClampedSweepRadians;
        }

        /// <summary>
        /// Длина хорды между начальной и конечной точками дуги: 2 * R * sin(θ / 2).
        /// </summary>
        public double ChordLength
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => 2.0 * double.CreateChecked(Radius) * Math.Sin(ClampedSweepRadians * 0.5);
        }

        /// <summary>
        /// Периметр сектора (2 * R + ArcLength, либо длина окружности при полном круге).
        /// </summary>
        public double Perimeter
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => IsFullCircle
                ? (2.0 * Math.PI * double.CreateChecked(Radius))
                : ((2.0 * double.CreateChecked(Radius)) + ArcLength);
        }

        /// <summary>
        /// Площадь сектора: 0.5 * R² * θ.
        /// </summary>
        public double Area
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                var r = double.CreateChecked(Radius);
                return 0.5 * r * r * ClampedSweepRadians;
            }
        }

        /// <summary>
        /// Геометрический центроид (центр масс) плоского сектора.
        /// </summary>
        public Vector2<double> Centroid
        {
            get
            {
                var cx = double.CreateChecked(Center.X);
                var cy = double.CreateChecked(Center.Y);
                var theta = ClampedSweepRadians;

                if (theta <= double.Epsilon || IsFullCircle)
                {
                    return new Vector2<double>(cx, cy);
                }

                var r = double.CreateChecked(Radius);
                var distFromCenter = (4.0 * r * Math.Sin(theta * 0.5)) / (3.0 * theta);
                var (sin, cos) = Math.SinCos(CenterAngle);

                return new Vector2<double>(cx + (distFromCenter * cos), cy + (distFromCenter * sin));
            }
        }

        /// <summary>
        /// Полная ограничивающая окружность сектора.
        /// </summary>
        public Circle2<TNumber> BoundingCircle
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(Center, Radius);
        }

        /// <summary>
        /// Точный ограничивающий прямоугольник (AABB) сектора.
        /// </summary>
        public Rect2<double> Bounds
        {
            get
            {
                var cx = double.CreateChecked(Center.X);
                var cy = double.CreateChecked(Center.Y);
                var r = double.CreateChecked(Radius);

                if (r <= 0.0)
                {
                    return new Rect2<double>(cx, cy, 0.0, 0.0);
                }

                if (IsFullCircle)
                {
                    return new Rect2<double>(cx - r, cy - r, 2.0 * r, 2.0 * r);
                }

                var pStart = StartPoint;
                var pEnd = EndPoint;

                var minX = Math.Min(cx, Math.Min(pStart.X, pEnd.X));
                var maxX = Math.Max(cx, Math.Max(pStart.X, pEnd.X));
                var minY = Math.Min(cy, Math.Min(pStart.Y, pEnd.Y));
                var maxY = Math.Max(cy, Math.Max(pStart.Y, pEnd.Y));

                if (ContainsAngle(0.0)) maxX = Math.Max(maxX, cx + r);
                if (ContainsAngle(Math.PI * 0.5)) maxY = Math.Max(maxY, cy + r);
                if (ContainsAngle(Math.PI)) minX = Math.Min(minX, cx - r);
                if (ContainsAngle(Math.PI * 1.5)) minY = Math.Min(minY, cy - r);

                return new Rect2<double>(minX, minY, maxX - minX, maxY - minY);
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует сектор указанным центром, радиусом, начальным углом и углом раствора (в радианах).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Sector2(Vector2<TNumber> center, TNumber radius, double startAngle, double sweepAngle)
        {
            Center = center;
            Radius = radius;
            StartAngle = startAngle;
            SweepAngle = sweepAngle;
        }

        /// <summary>
        /// Конструктор инициализирует сектор координатами центра, радиусом, начальным углом и углом раствора (в радианах).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Sector2(TNumber centerX, TNumber centerY, TNumber radius, double startAngle, double sweepAngle)
        {
            Center = new Vector2<TNumber>(centerX, centerY);
            Radius = radius;
            StartAngle = startAngle;
            SweepAngle = sweepAngle;
        }

        /// <summary>
        /// Конструктор инициализирует сектор из позиции, вектора взгляда, угла обзора (в радианах) и дальности обзора.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Sector2(Vector2<TNumber> position, Vector2<TNumber> lookDirection, double fovRadians, TNumber viewDistance)
        {
            Center = position;
            Radius = viewDistance;
            var centerAngle = Math.Atan2(double.CreateChecked(lookDirection.Y), double.CreateChecked(lookDirection.X));
            StartAngle = centerAngle - (fovRadians * 0.5);
            SweepAngle = fovRadians;
        }

        /// <summary>
        /// Конструктор инициализирует сектор копированием другого сектора.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Sector2(Sector2<TNumber> source)
        {
            Center = source.Center;
            Radius = source.Radius;
            StartAngle = source.StartAngle;
            SweepAngle = source.SweepAngle;
        }

        /// <summary>
        /// Конструктор инициализирует сектор из центра <see cref="System.Numerics.Vector2"/>, радиуса и углов в радианах.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Sector2(System.Numerics.Vector2 center, TNumber radius, double startAngle, double sweepAngle)
        {
            Center = new Vector2<TNumber>(center);
            Radius = radius;
            StartAngle = startAngle;
            SweepAngle = sweepAngle;
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Конструктор инициализирует сектор из центра <see cref="UnityEngine.Vector2"/>, радиуса и углов в радианах.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Sector2(UnityEngine.Vector2 center, TNumber radius, double startAngle, double sweepAngle)
        {
            Center = new Vector2<TNumber>(center);
            Radius = radius;
            StartAngle = startAngle;
            SweepAngle = sweepAngle;
        }
#endif
        #endregion

        #region System methods
        /// <summary>
        /// Проверяет, равен ли текущий объект другому объекту того же типа.
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Sector2<TNumber> sector && Equals(sector);
        }

        /// <summary>
        /// Проверка равенства секторов по значению.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(Sector2<TNumber> other)
        {
            return Center == other.Center &&
                   Radius == other.Radius &&
                   StartAngle == other.StartAngle &&
                   SweepAngle == other.SweepAngle;
        }

        /// <summary>
        /// Лексикографическое сравнение секторов (Center -> Radius -> StartAngle -> SweepAngle).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CompareTo(Sector2<TNumber> other)
        {
            var cmpCenter = Center.CompareTo(other.Center);
            if (cmpCenter != 0) return cmpCenter;

            var cmpRadius = Radius.CompareTo(other.Radius);
            if (cmpRadius != 0) return cmpRadius;

            var cmpStart = StartAngle.CompareTo(other.StartAngle);
            return cmpStart != 0 ? cmpStart : SweepAngle.CompareTo(other.SweepAngle);
        }

        /// <summary>
        /// Получение хеш-кода сектора.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override int GetHashCode()
        {
            return HashCode.Combine(Center, Radius, StartAngle, SweepAngle);
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        public override string ToString()
        {
            return string.Format(CultureInfo.InvariantCulture, ToStringFormat, Center.X, Center.Y, Radius, StartAngle, SweepAngle);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с указанным форматом компонент.
        /// </summary>
        public string ToString(string? format, IFormatProvider? formatProvider = null)
        {
            var provider = formatProvider ?? CultureInfo.InvariantCulture;
            return $"Center = {Center.X.ToString(format, provider)}, {Center.Y.ToString(format, provider)}; " +
                   $"Radius = {Radius.ToString(format, provider)}; " +
                   $"Start = {StartAngle.ToString(format, provider)} rad; Sweep = {SweepAngle.ToString(format, provider)} rad";
        }

        /// <summary>
        /// Форматирование сектора в буфер символов без аллокаций.
        /// </summary>
        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null)
        {
            var fmtProvider = provider ?? CultureInfo.InvariantCulture;
            var fmt = format.IsEmpty ? null : format.ToString();
            return destination.TryWrite(fmtProvider,
                $"Center = {Center.X.ToString(fmt, fmtProvider)}, {Center.Y.ToString(fmt, fmtProvider)}; " +
                $"Radius = {Radius.ToString(fmt, fmtProvider)}; " +
                $"Start = {StartAngle.ToString(fmt, fmtProvider)} rad; Sweep = {SweepAngle.ToString(fmt, fmtProvider)} rad",
                out charsWritten);
        }

        /// <summary>
        /// Преобразование к текстовому представлению только значений параметров.
        /// </summary>
        public string ToStringValue()
        {
            return string.Format(CultureInfo.InvariantCulture, ToStringFormatValue, Center.X, Center.Y, Radius, StartAngle, SweepAngle);
        }

        /// <summary>
        /// Преобразование к текстовому представлению только значений параметров с указанным форматом.
        /// </summary>
        public string ToStringValue(string format)
        {
            var provider = CultureInfo.InvariantCulture;
            return $"{Center.X.ToString(format, provider)}; {Center.Y.ToString(format, provider)}; " +
                   $"{Radius.ToString(format, provider)}; {StartAngle.ToString(format, provider)}; {SweepAngle.ToString(format, provider)}";
        }
        #endregion

        #region Operators
        /// <summary>
        /// Сравнение секторов на равенство.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator ==(Sector2<TNumber> left, Sector2<TNumber> right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Сравнение секторов на неравенство.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator !=(Sector2<TNumber> left, Sector2<TNumber> right)
        {
            return !left.Equals(right);
        }

        /// <summary>
        /// Лексикографическое сравнение "меньше".
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <(Sector2<TNumber> left, Sector2<TNumber> right)
        {
            return left.CompareTo(right) < 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "больше".
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >(Sector2<TNumber> left, Sector2<TNumber> right)
        {
            return left.CompareTo(right) > 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "меньше или равно".
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <=(Sector2<TNumber> left, Sector2<TNumber> right)
        {
            return left.CompareTo(right) <= 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "больше или равно".
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >=(Sector2<TNumber> left, Sector2<TNumber> right)
        {
            return left.CompareTo(right) >= 0;
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Возвращает копию сектора с изменённым центром.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Sector2<TNumber> WithCenter(in Vector2<TNumber> center) => new(center, Radius, StartAngle, SweepAngle);

        /// <summary>
        /// Возвращает копию сектора с изменённым радиусом.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Sector2<TNumber> WithRadius(TNumber radius) => new(Center, radius, StartAngle, SweepAngle);

        /// <summary>
        /// Возвращает копию сектора с изменёнными углами в радианах.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Sector2<TNumber> WithAngles(double startAngle, double sweepAngle) => new(Center, Radius, startAngle, sweepAngle);

        /// <summary>
        /// Возвращает сектор, повёрнутый на заданный угол в радианах вокруг его центра.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Sector2<TNumber> Rotate(double deltaAngleRadians) => new(Center, Radius, StartAngle + deltaAngleRadians, SweepAngle);

        /// <summary>
        /// Возвращает сектор, сориентированный по новому вектору взгляда с сохранением радиуса и угла раствора.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Sector2<TNumber> LookAt(in Vector2<TNumber> lookDirection)
        {
            return FromViewCone(in Center, in lookDirection, SweepAngle, Radius);
        }

        /// <summary>
        /// Возвращает сектор, смещённый на заданный вектор.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Sector2<TNumber> Offset(in Vector2<TNumber> offset) => new(Center + offset, Radius, StartAngle, SweepAngle);

        /// <summary>
        /// Возвращает сектор с радиусом, изменённым на заданную величину.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Sector2<TNumber> Inflate(TNumber deltaRadius)
        {
            return new Sector2<TNumber>(Center, TNumber.Max(TNumber.Zero, Radius + deltaRadius), StartAngle, SweepAngle);
        }

        /// <summary>
        /// Проверка попадания угла (в радианах) в угловой диапазон сектора.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAngle(double angleRadians, double epsilon = 1e-9)
        {
            if (IsFullCircle)
            {
                return true;
            }

            if (SweepAngle >= 0.0)
            {
                var diff = NormalizeAnglePositive(angleRadians - StartAngle);
                return diff <= SweepAngle + epsilon || diff >= (Math.PI * 2.0) - epsilon;
            }
            else
            {
                var diff = NormalizeAnglePositive(StartAngle - angleRadians);
                return diff <= -SweepAngle + epsilon || diff >= (Math.PI * 2.0) - epsilon;
            }
        }

        /// <summary>
        /// Проверка попадания точки внутрь кругового сектора (включая границы).
        /// </summary>
        public bool Contains(in Vector2<TNumber> point, double epsilon = 1e-9)
        {
            var r = double.CreateChecked(Radius);
            if (r <= 0.0)
            {
                return false;
            }

            var dx = double.CreateChecked(point.X) - double.CreateChecked(Center.X);
            var dy = double.CreateChecked(point.Y) - double.CreateChecked(Center.Y);
            var sqrDist = (dx * dx) + (dy * dy);

            if (sqrDist > (r + epsilon) * (r + epsilon))
            {
                return false;
            }

            if (sqrDist <= double.Epsilon || IsFullCircle)
            {
                return true;
            }

            var angle = Math.Atan2(dy, dx);
            return ContainsAngle(angle, epsilon);
        }

        /// <summary>
        /// Проверка пересечения или касания кругового сектора с окружностью (кругом).
        /// </summary>
        public bool IntersectsWith(in Circle2<TNumber> circle)
        {
            var rSector = double.CreateChecked(Radius);
            var rCircle = double.CreateChecked(circle.Radius);
            var sumR = rSector + rCircle;

            // Быстрая отсечка по ограничивающей окружности сектора
            if (Vector2<TNumber>.SqrDistance(in Center, in circle.Center) > (sumR * sumR))
            {
                return false;
            }

            // Центр круга находится внутри сектора
            if (Contains(in circle.Center))
            {
                return true;
            }

            // Пересечение круга с боковыми радиальными отрезками сектора
            var centerD = new Vector2<double>(double.CreateChecked(Center.X), double.CreateChecked(Center.Y));
            var circleD = new Circle2<double>(
                new Vector2<double>(double.CreateChecked(circle.Center.X), double.CreateChecked(circle.Center.Y)),
                rCircle);

            var edgeStart = new Segment2<double>(centerD, StartPoint);
            if (edgeStart.IntersectsWith(in circleD))
            {
                return true;
            }

            var edgeEnd = new Segment2<double>(centerD, EndPoint);
            return edgeEnd.IntersectsWith(in circleD);
        }

        /// <summary>
        /// Получение точки на внешней дуге сектора по нормализованному параметру <paramref name="t"/> (0 — начало дуги, 1 — конец дуги).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<double> GetArcPoint(double t)
        {
            var angle = StartAngle + (SweepAngle * t);
            var (sin, cos) = Math.SinCos(angle);
            var r = double.CreateChecked(Radius);

            return new Vector2<double>(
                double.CreateChecked(Center.X) + (r * cos),
                double.CreateChecked(Center.Y) + (r * sin));
        }

        /// <summary>
        /// Получение точки внутри сектора по нормализованному угловому параметру <paramref name="angleT"/> [0..1]
        /// и радиальному параметру <paramref name="radialT"/> [0..1].
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<double> GetPoint(double angleT, double radialT)
        {
            var angle = StartAngle + (SweepAngle * angleT);
            var (sin, cos) = Math.SinCos(angle);
            var r = double.CreateChecked(Radius) * radialT;

            return new Vector2<double>(
                double.CreateChecked(Center.X) + (r * cos),
                double.CreateChecked(Center.Y) + (r * sin));
        }

        /// <summary>
        /// Вычисление ближайшей точки на секторе (внутри области, на дуге или на боковых рёбрах) к заданной точке.
        /// </summary>
        public Vector2<double> ClosestPoint(in Vector2<TNumber> point)
        {
            var px = double.CreateChecked(point.X);
            var py = double.CreateChecked(point.Y);
            var target = new Vector2<double>(px, py);

            if (Contains(in point))
            {
                return target;
            }

            var cx = double.CreateChecked(Center.X);
            var cy = double.CreateChecked(Center.Y);
            var dx = px - cx;
            var dy = py - cy;
            var angle = Math.Atan2(dy, dx);

            // Если точка лежит в угловом диапазоне сектора, ближайшая точка находится на дуге
            if (ContainsAngle(angle))
            {
                var r = double.CreateChecked(Radius);
                var (sin, cos) = Math.SinCos(angle);
                return new Vector2<double>(cx + (r * cos), cy + (r * sin));
            }

            // Иначе ближайшая точка лежит на одном из двух радиальных отрезков
            var centerD = new Vector2<double>(cx, cy);
            var edgeStart = new Segment2<double>(centerD, StartPoint);
            var edgeEnd = new Segment2<double>(centerD, EndPoint);

            var p1 = edgeStart.ClosestPoint(in target);
            var p2 = edgeEnd.ClosestPoint(in target);

            return Vector2<double>.SqrDistance(in p1, in target) <= Vector2<double>.SqrDistance(in p2, in target) ? p1 : p2;
        }

        /// <summary>
        /// Вычисление кратчайшего расстояния от точки до сектора (0, если точка находится внутри сектора).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public double DistanceToPoint(in Vector2<TNumber> point)
        {
            var closest = ClosestPoint(in point);
            var target = new Vector2<double>(double.CreateChecked(point.X), double.CreateChecked(point.Y));
            return Vector2<double>.Distance(in closest, in target);
        }

        /// <summary>
        /// Аппроксимация равенства двух секторов.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Approximately(in Sector2<TNumber> other, double epsilon = 0.001)
        {
            return Approximately(in this, in other, epsilon);
        }

        /// <summary>
        /// Сериализация сектора в строку формата "CenterX;CenterY;Radius;StartAngleRad;SweepAngleRad".
        /// </summary>
        public string SerializeToString()
        {
            return string.Create(CultureInfo.InvariantCulture, $"{Center.X};{Center.Y};{Radius};{StartAngle};{SweepAngle}");
        }

        /// <summary>
        /// Конвертация сектора в другой числовой тип <typeparamref name="TTarget"/>.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Sector2<TTarget> ToSector2<TTarget>()
            where TTarget : unmanaged, INumber<TTarget>
        {
            return new Sector2<TTarget>(
                Center.ToVector2<TTarget>(),
                TTarget.CreateChecked(Radius),
                StartAngle,
                SweepAngle);
        }
        #endregion
    }
    /**@}*/
}
