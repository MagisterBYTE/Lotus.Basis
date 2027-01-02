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
    /// Структура прямой (бесконечной линии) в двухмерном пространстве.
    /// </summary>
    /// <typeparam name="TNumber">Числовой тип координат позиции и направления.</typeparam>
    /// <remarks>
    /// Неизменяемая обобщённая реализация прямой в двухмерном пространстве на базе Generic Math,
    /// задаваемая опорной точкой (<see cref="Position"/>) и вектором направления (<see cref="Direction"/>) в обе стороны.
    /// </remarks>
    [Serializable]
    [StructLayout(LayoutKind.Sequential)]
    public readonly struct Line2<TNumber> : IEquatable<Line2<TNumber>>, IComparable<Line2<TNumber>>, ISpanFormattable
        where TNumber : unmanaged, INumber<TNumber>
    {
        #region Const
        /// <summary>
        /// Горизонтальная ось X (начало в (0, 0), направление (1, 0)).
        /// </summary>
        public static readonly Line2<TNumber> XAxis = new(Vector2<TNumber>.Zero, Vector2<TNumber>.Right);

        /// <summary>
        /// Вертикальная ось Y (начало в (0, 0), направление (0, 1)).
        /// </summary>
        public static readonly Line2<TNumber> YAxis = new(Vector2<TNumber>.Zero, Vector2<TNumber>.Up);
        #endregion

        #region Static fields
        /// <summary>
        /// Текстовый формат отображения параметров линии.
        /// </summary>
        public static string ToStringFormat = "Pos = {0:0.00}, {1:0.00}; Dir = {2:0.00}, {3:0.00}";

        /// <summary>
        /// Текстовый формат отображения только значений параметров линии.
        /// </summary>
        public static string ToStringFormatValue = "{0:0.00}; {1:0.00}; {2:0.00}; {3:0.00}";
        #endregion

        #region Static methods
        /// <summary>
        /// Создание прямой по двум точкам с нормализацией вектора направления.
        /// </summary>
        /// <param name="startPoint">Начальная точка.</param>
        /// <param name="endPoint">Конечная точка.</param>
        /// <returns>Прямая, проходящая через две точки.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Line2<TNumber> FromPoints(in Vector2<TNumber> startPoint, in Vector2<TNumber> endPoint)
        {
            var dir = (endPoint - startPoint).Normalized;
            return new Line2<TNumber>(startPoint, dir);
        }

        /// <summary>
        /// Создание прямой из точки и угла направления в радианах (от оси X против часовой стрелки).
        /// </summary>
        /// <param name="position">Позиция точки на прямой.</param>
        /// <param name="angleRadians">Угол направления в радианах (от оси X против часовой стрелки).</param>
        /// <returns>Прямая, проходящая через точку и направленная под углом.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Line2<TNumber> FromAngle(in Vector2<TNumber> position, double angleRadians)
        {
            var (sin, cos) = Math.SinCos(angleRadians);
            var dir = new Vector2<TNumber>(TNumber.CreateChecked(cos), TNumber.CreateChecked(sin));
            return new Line2<TNumber>(position, dir);
        }

        /// <summary>
        /// Поиск точки пересечения двух прямых. Возвращает <c>false</c>, если прямые параллельны или совпадают.
        /// </summary>
        /// <param name="a">Первая прямая.</param>
        /// <param name="b">Вторая прямая.</param>
        /// <param name="intersection">Точка пересечения.</param>
        /// <param name="epsilon">Погрешность.</param>
        /// <returns>Признак успешности поиска точки пересечения.</returns>
        public static bool TryIntersect(in Line2<TNumber> a, in Line2<TNumber> b, out Vector2<TNumber> intersection, double epsilon = 1e-9)
        {
            var denom = Vector2<TNumber>.DotPerp(in a.Direction, in b.Direction);
            if (Math.Abs(denom) <= epsilon)
            {
                intersection = Vector2<TNumber>.Zero;
                return false;
            }

            var diff = new Vector2<double>(
                double.CreateChecked(b.Position.X) - double.CreateChecked(a.Position.X),
                double.CreateChecked(b.Position.Y) - double.CreateChecked(a.Position.Y));

            var bDirX = double.CreateChecked(b.Direction.X);
            var bDirY = double.CreateChecked(b.Direction.Y);
            var t = ((diff.X * bDirY) - (diff.Y * bDirX)) / denom;

            intersection = new Vector2<TNumber>(
                TNumber.CreateChecked(a.Position.X) + (TNumber.CreateChecked(a.Direction.X) * TNumber.CreateChecked(t)),
                TNumber.CreateChecked(a.Position.Y) + (TNumber.CreateChecked(a.Direction.Y) * TNumber.CreateChecked(t)));
            return true;
        }

        /// <summary>
        /// Вычисление угла между двумя прямыми в градусах в диапазоне [0, 90].
        /// </summary>
        /// <param name="a">Первая прямая.</param>
        /// <param name="b">Вторая прямая.</param>
        /// <returns>Угол между двумя прямыми в градусах в диапазоне [0, 90].</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double AngleBetween(in Line2<TNumber> a, in Line2<TNumber> b)
        {
            var cos = Math.Abs(double.CreateChecked(Vector2<TNumber>.Cos(in a.Direction, in b.Direction)));
            return Math.Acos(Math.Clamp(cos, 0.0, 1.0)) * (180.0 / Math.PI);
        }

        /// <summary>
        /// Проверка параллельности двух прямых.
        /// </summary>
        /// <param name="a">Первая прямая.</param>
        /// <param name="b">Вторая прямая.</param>
        /// <param name="epsilon">Погрешность.</param>
        /// <returns>Признак параллельности двух прямых.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool AreParallel(in Line2<TNumber> a, in Line2<TNumber> b, double epsilon = 1e-6)
        {
            return Math.Abs(Vector2<TNumber>.DotPerp(in a.Direction, in b.Direction)) <= epsilon;
        }

        /// <summary>
        /// Проверка перпендикулярности двух прямых.
        /// </summary>
        /// <param name="a">Первая прямая.</param>
        /// <param name="b">Вторая прямая.</param>
        /// <param name="epsilon">Погрешность.</param>
        /// <returns>Признак перпендикулярности двух прямых.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool ArePerpendicular(in Line2<TNumber> a, in Line2<TNumber> b, double epsilon = 1e-6)
        {
            return Math.Abs(double.CreateChecked(Vector2<TNumber>.Dot(in a.Direction, in b.Direction))) <= epsilon;
        }

        /// <summary>
        /// Линейная интерполяция двух прямых.
        /// </summary>
        /// <param name="from">Исходная прямая.</param>
        /// <param name="to">Целевая прямая.</param>
        /// <param name="time">Время интерполяции (0.0 - исходная прямая, 1.0 - целевая прямая).</param>
        /// <returns>Интерполированная прямая.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Line2<TNumber> Lerp(in Line2<TNumber> from, in Line2<TNumber> to, double time)
        {
            var pos = Vector2<TNumber>.Lerp(in from.Position, in to.Position, time);
            var dir = Vector2<TNumber>.Lerp(in from.Direction, in to.Direction, time).Normalized;
            return new Line2<TNumber>(pos, dir);
        }

        /// <summary>
        /// Аппроксимация равенства двух прямых.
        /// </summary>
        /// <param name="a">Первая прямая.</param>
        /// <param name="b">Вторая прямая.</param>
        /// <param name="epsilon">Погрешность.</param>
        /// <returns>Признак приблизительного равенства двух прямых.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Approximately(in Line2<TNumber> a, in Line2<TNumber> b, double epsilon = 0.001)
        {
            return Vector2<TNumber>.Approximately(in a.Position, in b.Position, epsilon) &&
                   Vector2<TNumber>.Approximately(in a.Direction, in b.Direction, epsilon);
        }

        /// <summary>
        /// Десериализация прямой из строки формата "PosX;PosY;DirX;DirY".
        /// </summary>
        /// <param name="data">Строка формата "PosX;PosY;DirX;DirY".</param>
        /// <returns>Прямая, десериализованная из строки.</returns>
        /// <exception cref="FormatException">Выбрасывается, если строка имеет некорректный формат.</exception>
        public static Line2<TNumber> DeserializeFromString(ReadOnlySpan<char> data)
        {
            if (data.IsEmpty)
            {
                return XAxis;
            }

            Span<Range> ranges = stackalloc Range[5];
            var count = data.Split(ranges, ';', StringSplitOptions.TrimEntries);
            if (count != 4)
            {
                throw new FormatException($"Некорректный формат строки прямой: '{data}'. Ожидалось 4 значения через ';'.");
            }

            var px = TNumber.Parse(data[ranges[0]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var py = TNumber.Parse(data[ranges[1]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var dx = TNumber.Parse(data[ranges[2]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var dy = TNumber.Parse(data[ranges[3]], NumberStyles.Any, CultureInfo.InvariantCulture);

            return new Line2<TNumber>(new Vector2<TNumber>(px, py), new Vector2<TNumber>(dx, dy));
        }
        #endregion

        #region Fields
        /// <summary>
        /// Опорная точка (позиция) линии.
        /// </summary>
        public readonly Vector2<TNumber> Position;

        /// <summary>
        /// Вектор направления линии.
        /// </summary>
        public readonly Vector2<TNumber> Direction;
        #endregion

        #region Properties
        /// <summary>
        /// Признак корректности прямой (вектор направления не является нулевым).
        /// </summary>
        public bool IsValid
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => double.CreateChecked(Direction.SqrLength) > XMathConstants.ZeroTolerance_D;
        }

        /// <summary>
        /// Нормаль к прямой (перпендикулярный вектор против часовой стрелки).
        /// </summary>
        public Vector2<TNumber> Normal
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Direction.PerpToCCW();
        }

        /// <summary>
        /// Единичная нормаль к прямой (против часовой стрелки).
        /// </summary>
        public Vector2<TNumber> UnitNormal
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Direction.UnitPerpToCCW();
        }

        /// <summary>
        /// Угол направления прямой в радианах относительно оси X в диапазоне [-π, π].
        /// </summary>
        public double AngleRadians
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Math.Atan2(double.CreateChecked(Direction.Y), double.CreateChecked(Direction.X));
        }

        /// <summary>
        /// Угол направления прямой в градусах относительно оси X в диапазоне [-180, 180].
        /// </summary>
        public double AngleDegrees
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => AngleRadians * (180.0 / Math.PI);
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует прямую указанными позицией и направлением.
        /// </summary>
        /// <param name="position">Позиция точки на прямой.</param>
        /// <param name="direction">Вектор направления линии.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line2(Vector2<TNumber> position, Vector2<TNumber> direction)
        {
            Position = position;
            Direction = direction;
        }

        /// <summary>
        /// Конструктор инициализирует прямую координатами позиции и направления.
        /// </summary>
        /// <param name="posX">Координата X позиции точки на прямой.</param>
        /// <param name="posY">Координата Y позиции точки на прямой.</param>
        /// <param name="dirX">Координата X направления линии.</param>
        /// <param name="dirY">Координата Y направления линии.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line2(TNumber posX, TNumber posY, TNumber dirX, TNumber dirY)
        {
            Position = new Vector2<TNumber>(posX, posY);
            Direction = new Vector2<TNumber>(dirX, dirY);
        }

        /// <summary>
        /// Конструктор инициализирует прямую копированием другой прямой.
        /// </summary>
        /// <param name="source">Другая прямая для копирования.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line2(Line2<TNumber> source)
        {
            Position = source.Position;
            Direction = source.Direction;
        }

        /// <summary>
        /// Конструктор инициализирует прямую из векторов <see cref="System.Numerics.Vector2"/>.
        /// </summary>
        /// <param name="position">Вектор позиции точки на прямой.</param>
        /// <param name="direction">Вектор направления линии.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line2(System.Numerics.Vector2 position, System.Numerics.Vector2 direction)
        {
            Position = new Vector2<TNumber>(position);
            Direction = new Vector2<TNumber>(direction);
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Конструктор инициализирует прямую из векторов <see cref="UnityEngine.Vector2"/>.
        /// </summary>
        /// <param name="position">Вектор позиции точки на прямой.</param>
        /// <param name="direction">Вектор направления линии.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line2(UnityEngine.Vector2 position, UnityEngine.Vector2 direction)
        {
            Position = new Vector2<TNumber>(position);
            Direction = new Vector2<TNumber>(direction);
        }

        /// <summary>
        /// Конструктор инициализирует прямую из луча <see cref="UnityEngine.Ray2D"/>.
        /// </summary>
        /// <param name="ray">Луч для инициализации прямой.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line2(UnityEngine.Ray2D ray)
        {
            Position = new Vector2<TNumber>(ray.origin);
            Direction = new Vector2<TNumber>(ray.direction);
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
            return obj is Line2<TNumber> line && Equals(line);
        }

        /// <summary>
        /// Проверка равенства прямых по значению.
        /// </summary>
        /// <param name="other">Другая прямая для сравнения.</param>
        /// <returns>Признак равенства текущей прямой другой прямой.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(Line2<TNumber> other)
        {
            return Position == other.Position && Direction == other.Direction;
        }

        /// <summary>
        /// Лексикографическое сравнение прямых (сначала по позиции, затем по направлению).
        /// </summary>
        /// <param name="other">Другая прямая для сравнения.</param>
        /// <returns>Результат лексикографического сравнения прямых (0 - равны, 1 - больше, -1 - меньше).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CompareTo(Line2<TNumber> other)
        {
            var cmpPos = Position.CompareTo(other.Position);
            return cmpPos != 0 ? cmpPos : Direction.CompareTo(other.Direction);
        }

        /// <summary>
        /// Получение хеш-кода прямой.
        /// </summary>
        /// <returns>Хеш-код прямой.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override int GetHashCode()
        {
            return HashCode.Combine(Position, Direction);
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Текстовое представление прямой.</returns>
        public override string ToString()
        {
            return string.Format(CultureInfo.InvariantCulture, ToStringFormat, Position.X, Position.Y, Direction.X, Direction.Y);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с указанным форматом компонент.
        /// </summary>
        /// <param name="format">Формат компонент.</param>
        /// <param name="formatProvider">Поставщик формата.</param>
        /// <returns>Текстовое представление прямой с указанным форматом компонент.</returns>
        public string ToString(string? format, IFormatProvider? formatProvider = null)
        {
            var provider = formatProvider ?? CultureInfo.InvariantCulture;
            return $"Pos = {Position.X.ToString(format, provider)}, {Position.Y.ToString(format, provider)}; Dir = {Direction.X.ToString(format, provider)}, {Direction.Y.ToString(format, provider)}";
        }

        /// <summary>
        /// Форматирование прямой в буфер символов без аллокаций.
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
                $"Pos = {Position.X.ToString(fmt, fmtProvider)}, {Position.Y.ToString(fmt, fmtProvider)}; Dir = {Direction.X.ToString(fmt, fmtProvider)}, {Direction.Y.ToString(fmt, fmtProvider)}",
                out charsWritten);
        }

        /// <summary>
        /// Преобразование к текстовому представлению только значений параметров.
        /// </summary>
        /// <returns>Текстовое представление только значений параметров прямой.</returns>
        public string ToStringValue()
        {
            return string.Format(CultureInfo.InvariantCulture, ToStringFormatValue, Position.X, Position.Y, Direction.X, Direction.Y);
        }

        /// <summary>
        /// Преобразование к текстовому представлению только значений параметров с указанным форматом.
        /// </summary>
        /// <param name="format">Формат компонент.</param>
        /// <returns>Текстовое представление только значений параметров прямой с указанным форматом.</returns>
        public string ToStringValue(string format)
        {
            var provider = CultureInfo.InvariantCulture;
            return $"{Position.X.ToString(format, provider)}; {Position.Y.ToString(format, provider)}; {Direction.X.ToString(format, provider)}; {Direction.Y.ToString(format, provider)}";
        }
        #endregion

        #region Operators
        /// <summary>
        /// Сравнение прямых на равенство.
        /// </summary>
        /// <param name="left">Левая прямая для сравнения.</param>
        /// <param name="right">Правая прямая для сравнения.</param>
        /// <returns>Признак равенства левой прямой правой прямой.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator ==(Line2<TNumber> left, Line2<TNumber> right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Сравнение прямых на неравенство.
        /// </summary>
        /// <param name="left">Левая прямая для сравнения.</param>
        /// <param name="right">Правая прямая для сравнения.</param>
        /// <returns>Признак неравенства левой прямой правой прямой.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator !=(Line2<TNumber> left, Line2<TNumber> right)
        {
            return !left.Equals(right);
        }

        /// <summary>
        /// Лексикографическое сравнение "меньше".
        /// </summary>
        /// <param name="left">Левая прямая для сравнения.</param>
        /// <param name="right">Правая прямая для сравнения.</param>
        /// <returns>Признак меньшести левой прямой правой прямой.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <(Line2<TNumber> left, Line2<TNumber> right)
        {
            return left.CompareTo(right) < 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "больше".
        /// </summary>
        /// <param name="left">Левая прямая для сравнения.</param>
        /// <param name="right">Правая прямая для сравнения.</param>
        /// <returns>Признак большести левой прямой правой прямой.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >(Line2<TNumber> left, Line2<TNumber> right)
        {
            return left.CompareTo(right) > 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "меньше или равно".
        /// </summary>
        /// <param name="left">Левая прямая для сравнения.</param>
        /// <param name="right">Правая прямая для сравнения.</param>
        /// <returns>Признак меньшести или равенства левой прямой правой прямой.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <=(Line2<TNumber> left, Line2<TNumber> right)
        {
            return left.CompareTo(right) <= 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "больше или равно".
        /// </summary>
        /// <param name="left">Левая прямая для сравнения.</param>
        /// <param name="right">Правая прямая для сравнения.</param>
        /// <returns>Признак большести или равенства левой прямой правой прямой.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >=(Line2<TNumber> left, Line2<TNumber> right)
        {
            return left.CompareTo(right) >= 0;
        }
        #endregion

        #region Operators conversion
#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Неявное преобразование в <see cref="UnityEngine.Ray2D"/>.
        /// </summary>
        /// <param name="line">Прямая для преобразования.</param>
        /// <returns>Луч, преобразованный из прямой.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator UnityEngine.Ray2D(Line2<TNumber> line)
        {
            return new UnityEngine.Ray2D(line.Position.ToUnityVector2(), line.Direction.ToUnityVector2());
        }

        /// <summary>
        /// Явное преобразование из <see cref="UnityEngine.Ray2D"/>.
        /// </summary>
        /// <param name="ray">Луч для преобразования.</param>
        /// <returns>Прямая, преобразованная из луча.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static explicit operator Line2<TNumber>(UnityEngine.Ray2D ray)
        {
            return new Line2<TNumber>(ray);
        }
#endif
        #endregion

        #region Main methods
        /// <summary>
        /// Возвращает копию прямой с изменённой позицией.
        /// </summary>
        /// <param name="position">Новая позиция точки на прямой.</param>
        /// <returns>Копию прямой с изменённой позицией.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line2<TNumber> WithPosition(in Vector2<TNumber> position) => new(position, Direction);

        /// <summary>
        /// Возвращает копию прямой с изменённым направлением.
        /// </summary>
        /// <param name="direction">Новое направление линии.</param>
        /// <returns>Копию прямой с изменённым направлением.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line2<TNumber> WithDirection(in Vector2<TNumber> direction) => new(Position, direction);

        /// <summary>
        /// Возвращает прямую с нормализованным вектором направления.
        /// </summary>
        /// <returns>Прямую с нормализованным вектором направления.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line2<TNumber> Normalized() => new(Position, Direction.Normalized);

        /// <summary>
        /// Возвращает прямую с противоположным направлением.
        /// </summary>
        /// <returns>Прямую с противоположным направлением.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line2<TNumber> Reversed() => new(Position, -Direction);

        /// <summary>
        /// Возвращает прямую, смещённую на заданный вектор.
        /// </summary>
        /// <param name="offset">Вектор смещения.</param>
        /// <returns>Прямую, смещённую на заданный вектор.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line2<TNumber> Offset(in Vector2<TNumber> offset) => new(Position + offset, Direction);

        /// <summary>
        /// Возвращает прямую, смещённую вдоль её нормали на указанное расстояние.
        /// </summary>
        /// <param name="distance">Расстояние смещения вдоль нормали.</param>
        /// <returns>Прямую, смещённую вдоль её нормали на указанное расстояние.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line2<TNumber> OffsetAlongNormal(double distance)
        {
            var normal = UnitNormal;
            var shift = new Vector2<TNumber>(
                TNumber.CreateChecked(double.CreateChecked(normal.X) * distance),
                TNumber.CreateChecked(double.CreateChecked(normal.Y) * distance));
            return new Line2<TNumber>(Position + shift, Direction);
        }

        /// <summary>
        /// Получение точки на прямой по параметру смещения от <see cref="Position"/>.
        /// </summary>
        /// <param name="distance">Расстояние смещения от позиции точки на прямой.</param>
        /// <returns>Точка на прямой по параметру смещения от <see cref="Position"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> GetPoint(TNumber distance)
        {
            return GetPoint(double.CreateChecked(distance));
        }

        /// <summary>
        /// Получение точки на прямой по параметру смещения от <see cref="Position"/>.
        /// </summary>
        /// <param name="distance">Расстояние смещения от позиции точки на прямой.</param>
        /// <returns>Точка на прямой по параметру смещения от <see cref="Position"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> GetPoint(double distance)
        {
            return new Vector2<TNumber>(
                TNumber.CreateChecked(double.CreateChecked(Position.X) + (double.CreateChecked(Direction.X) * distance)),
                TNumber.CreateChecked(double.CreateChecked(Position.Y) + (double.CreateChecked(Direction.Y) * distance)));
        }

        /// <summary>
        /// Вычисление параметра проекции точки на прямую (расстояния вдоль направления от <see cref="Position"/>, если <see cref="Direction"/> единичный).
        /// </summary>
        /// <param name="point">Точка для проверки.</param>
        /// <returns>Параметр проекции точки на прямую (расстояния вдоль направления от <see cref="Position"/>, если <see cref="Direction"/> единичный).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber ProjectParameter(in Vector2<TNumber> point)
        {
            var sqrLen = double.CreateChecked(Direction.SqrLength);
            if (sqrLen <= XMathConstants.ZeroTolerance_D)
            {
                return TNumber.CreateChecked(0.0);
            }

            var diff = new Vector2<TNumber>(
                TNumber.CreateChecked(point.X) - TNumber.CreateChecked(Position.X),
                TNumber.CreateChecked(point.Y) - TNumber.CreateChecked(Position.Y));
            var dir = new Vector2<TNumber>(
                TNumber.CreateChecked(Direction.X),
                TNumber.CreateChecked(Direction.Y));

            return Vector2<TNumber>.Dot(in diff, in dir) / TNumber.CreateChecked(sqrLen);
        }

        /// <summary>
        /// Вычисление ближайшей точки на прямой (ортогональной проекции) к заданной точке.
        /// </summary>
        /// <param name="point">Точка для проверки.</param>
        /// <returns>Ближайшая точка на прямой (ортогональной проекции) к заданной точке.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> ClosestPoint(in Vector2<TNumber> point)
        {
            var t = ProjectParameter(in point);
            return GetPoint(t);
        }

        /// <summary>
        /// Вычисление кратчайшего (перпендикулярного) расстояния от точки до прямой.
        /// </summary>
        /// <param name="point">Точка для проверки.</param>
        /// <returns>Кратчайшее (перпендикулярное) расстояние от точки до прямой.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber DistanceToPoint(in Vector2<TNumber> point)
        {
            var closest = ClosestPoint(in point);
            var target = new Vector2<TNumber>(TNumber.CreateChecked(point.X), TNumber.CreateChecked(point.Y));
            return Vector2<TNumber>.Distance(in closest, in target);
        }

        /// <summary>
        /// Вычисление знакового расстояния от точки до прямой (положительное — слева от направления, отрицательное — справа).
        /// </summary>
        /// <param name="point">Точка для проверки.</param>
        /// <returns>Знаковое расстояние от точки до прямой (положительное — слева от направления, отрицательное — справа).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber SignedDistanceToPoint(in Vector2<TNumber> point)
        {
            var len = double.CreateChecked(Direction.Length);
            if (len <= XMathConstants.ZeroTolerance_D)
            {
                return TNumber.Zero;
            }

            var diffX = double.CreateChecked(point.X) - double.CreateChecked(Position.X);
            var diffY = double.CreateChecked(point.Y) - double.CreateChecked(Position.Y);
            var dirX = double.CreateChecked(Direction.X);
            var dirY = double.CreateChecked(Direction.Y);

            return TNumber.CreateChecked(((dirX * diffY) - (dirY * diffX)) / len);
        }

        /// <summary>
        /// Определение, с какой стороны от прямой находится точка:
        /// <c>1</c> — слева, <c>-1</c> — справа, <c>0</c> — на прямой (в пределах <paramref name="epsilon"/>).
        /// </summary>
        /// <param name="point">Точка для проверки.</param>
        /// <param name="epsilon">Погрешность.</param>
        /// <returns>Определение, с какой стороны от прямой находится точка: <c>1</c> — слева, <c>-1</c> — справа, <c>0</c> — на прямой (в пределах <paramref name="epsilon"/>).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int GetSide(in Vector2<TNumber> point, double epsilon = 1e-6)
        {
            var signedDist = SignedDistanceToPoint(in point);
            if (double.CreateChecked(signedDist) > epsilon) return 1;
            if (double.CreateChecked(signedDist) < -epsilon) return -1;
            return 0;
        }

        /// <summary>
        /// Проверка принадлежности точки прямой с заданной погрешностью.
        /// </summary>
        /// <param name="point">Точка для проверки.</param>
        /// <param name="epsilon">Погрешность.</param>
        /// <returns>Признак принадлежности точки прямой с заданной погрешностью.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(in Vector2<TNumber> point, double epsilon = 0.001)
        {
            return DistanceToPoint(in point) <= TNumber.CreateChecked(epsilon);
        }

        /// <summary>
        /// Отражение точки относительно данной прямой.
        /// </summary>
        /// <param name="point">Точка для отражения.</param>
        /// <returns>Отражённая точка относительно данной прямой.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> ReflectPoint(in Vector2<TNumber> point)
        {
            var closest = ClosestPoint(in point);
            return new Vector2<TNumber>(
                (TNumber.CreateChecked(2.0) * closest.X) - TNumber.CreateChecked(point.X),
                (TNumber.CreateChecked(2.0) * closest.Y) - TNumber.CreateChecked(point.Y));
        }

        /// <summary>
        /// Трансформация прямой матрицей <see cref="Matrix3x2{TNumber}"/>.
        /// </summary>
        /// <param name="matrix">Матрица трансформации.</param>
        /// <returns>Прямая, трансформированная матрицей <see cref="Matrix3x2{TNumber}"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line2<TNumber> Transform(in Matrix3x2<TNumber> matrix)
        {
            var newPos = Position.TransformAsPoint(in matrix);
            var newDir = Position == Vector2<TNumber>.Zero
                ? Direction.TransformAsVector(in matrix)
                : ((Position + Direction).TransformAsPoint(in matrix) - newPos);
            return new Line2<TNumber>(newPos, newDir);
        }

        /// <summary>
        /// Аппроксимация равенства двух прямых.
        /// </summary>
        /// <param name="other">Другая прямая для проверки.</param>
        /// <param name="epsilon">Погрешность.</param>
        /// <returns>Признак приблизительного равенства двух прямых.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Approximately(in Line2<TNumber> other, double epsilon = 0.001)
        {
            return Approximately(in this, in other, epsilon);
        }

        /// <summary>
        /// Сериализация прямой в строку формата "PosX;PosY;DirX;DirY".
        /// </summary>
        /// <returns>Строка формата "PosX;PosY;DirX;DirY".</returns>
        public string SerializeToString()
        {
            return string.Create(CultureInfo.InvariantCulture, $"{Position.X};{Position.Y};{Direction.X};{Direction.Y}");
        }

        /// <summary>
        /// Конвертация прямой в другой числовой тип <typeparamref name="TTarget"/>.
        /// </summary>
        /// <typeparam name="TTarget">Числовой тип для преобразования.</typeparam>
        /// <returns>Прямую, преобразованную в другой числовой тип.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line2<TTarget> ToLine2<TTarget>()
            where TTarget : unmanaged, INumber<TTarget>
        {
            return new Line2<TTarget>(Position.ToVector2<TTarget>(), Direction.ToVector2<TTarget>());
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Преобразование в луч <see cref="UnityEngine.Ray2D"/>.
        /// </summary>
        /// <returns>Луч <see cref="UnityEngine.Ray2D"/>, преобразованный из прямой.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public UnityEngine.Ray2D ToUnityRay2D()
        {
            return new UnityEngine.Ray2D(Position.ToUnityVector2(), Direction.ToUnityVector2());
        }
#endif
        #endregion
    }
    /**@}*/
}