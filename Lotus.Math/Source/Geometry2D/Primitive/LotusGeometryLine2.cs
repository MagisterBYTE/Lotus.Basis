using System;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

using static System.Runtime.InteropServices.JavaScript.JSType;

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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Line2<TNumber> FromPoints(in Vector2<TNumber> startPoint, in Vector2<TNumber> endPoint)
        {
            var dir = (endPoint - startPoint).Normalized;
            return new Line2<TNumber>(startPoint, dir);
        }

        /// <summary>
        /// Создание прямой из точки и угла направления в радианах (от оси X против часовой стрелки).
        /// </summary>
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double AngleBetween(in Line2<TNumber> a, in Line2<TNumber> b)
        {
            var cos = Math.Abs(Vector2<TNumber>.Cos(in a.Direction, in b.Direction));
            return Math.Acos(Math.Clamp(cos, 0.0, 1.0)) * (180.0 / Math.PI);
        }

        /// <summary>
        /// Проверка параллельности двух прямых.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool AreParallel(in Line2<TNumber> a, in Line2<TNumber> b, double epsilon = 1e-6)
        {
            return Math.Abs(Vector2<TNumber>.DotPerp(in a.Direction, in b.Direction)) <= epsilon;
        }

        /// <summary>
        /// Проверка перпендикулярности двух прямых.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool ArePerpendicular(in Line2<TNumber> a, in Line2<TNumber> b, double epsilon = 1e-6)
        {
            return Math.Abs(Vector2<TNumber>.Dot(in a.Direction, in b.Direction)) <= epsilon;
        }

        /// <summary>
        /// Линейная интерполяция двух прямых.
        /// </summary>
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Approximately(in Line2<TNumber> a, in Line2<TNumber> b, double epsilon = 0.001)
        {
            return Vector2<TNumber>.Approximately(in a.Position, in b.Position, epsilon) &&
                   Vector2<TNumber>.Approximately(in a.Direction, in b.Direction, epsilon);
        }

        /// <summary>
        /// Десериализация прямой из строки формата "PosX;PosY;DirX;DirY".
        /// </summary>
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
            get => Direction.SqrLength > double.Epsilon;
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line2(Vector2<TNumber> position, Vector2<TNumber> direction)
        {
            Position = position;
            Direction = direction;
        }

        /// <summary>
        /// Конструктор инициализирует прямую координатами позиции и направления.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line2(TNumber posX, TNumber posY, TNumber dirX, TNumber dirY)
        {
            Position = new Vector2<TNumber>(posX, posY);
            Direction = new Vector2<TNumber>(dirX, dirY);
        }

        /// <summary>
        /// Конструктор инициализирует прямую копированием другой прямой.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line2(Line2<TNumber> source)
        {
            Position = source.Position;
            Direction = source.Direction;
        }

        /// <summary>
        /// Конструктор инициализирует прямую из векторов <see cref="System.Numerics.Vector2"/>.
        /// </summary>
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line2(UnityEngine.Vector2 position, UnityEngine.Vector2 direction)
        {
            Position = new Vector2<TNumber>(position);
            Direction = new Vector2<TNumber>(direction);
        }

        /// <summary>
        /// Конструктор инициализирует прямую из луча <see cref="UnityEngine.Ray2D"/>.
        /// </summary>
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
        public override bool Equals(object? obj)
        {
            return obj is Line2<TNumber> line && Equals(line);
        }

        /// <summary>
        /// Проверка равенства прямых по значению.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(Line2<TNumber> other)
        {
            return Position == other.Position && Direction == other.Direction;
        }

        /// <summary>
        /// Лексикографическое сравнение прямых (сначала по позиции, затем по направлению).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CompareTo(Line2<TNumber> other)
        {
            var cmpPos = Position.CompareTo(other.Position);
            return cmpPos != 0 ? cmpPos : Direction.CompareTo(other.Direction);
        }

        /// <summary>
        /// Получение хеш-кода прямой.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override int GetHashCode()
        {
            return HashCode.Combine(Position, Direction);
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        public override string ToString()
        {
            return string.Format(CultureInfo.InvariantCulture, ToStringFormat, Position.X, Position.Y, Direction.X, Direction.Y);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с указанным форматом компонент.
        /// </summary>
        public string ToString(string? format, IFormatProvider? formatProvider = null)
        {
            var provider = formatProvider ?? CultureInfo.InvariantCulture;
            return $"Pos = {Position.X.ToString(format, provider)}, {Position.Y.ToString(format, provider)}; Dir = {Direction.X.ToString(format, provider)}, {Direction.Y.ToString(format, provider)}";
        }

        /// <summary>
        /// Форматирование прямой в буфер символов без аллокаций.
        /// </summary>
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
        public string ToStringValue()
        {
            return string.Format(CultureInfo.InvariantCulture, ToStringFormatValue, Position.X, Position.Y, Direction.X, Direction.Y);
        }

        /// <summary>
        /// Преобразование к текстовому представлению только значений параметров с указанным форматом.
        /// </summary>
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator ==(Line2<TNumber> left, Line2<TNumber> right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Сравнение прямых на неравенство.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator !=(Line2<TNumber> left, Line2<TNumber> right)
        {
            return !left.Equals(right);
        }

        /// <summary>
        /// Лексикографическое сравнение "меньше".
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <(Line2<TNumber> left, Line2<TNumber> right)
        {
            return left.CompareTo(right) < 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "больше".
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >(Line2<TNumber> left, Line2<TNumber> right)
        {
            return left.CompareTo(right) > 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "меньше или равно".
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <=(Line2<TNumber> left, Line2<TNumber> right)
        {
            return left.CompareTo(right) <= 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "больше или равно".
        /// </summary>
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator UnityEngine.Ray2D(Line2<TNumber> line)
        {
            return new UnityEngine.Ray2D(line.Position.ToUnityVector2(), line.Direction.ToUnityVector2());
        }

        /// <summary>
        /// Явное преобразование из <see cref="UnityEngine.Ray2D"/>.
        /// </summary>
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line2<TNumber> WithPosition(in Vector2<TNumber> position) => new(position, Direction);

        /// <summary>
        /// Возвращает копию прямой с изменённым направлением.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line2<TNumber> WithDirection(in Vector2<TNumber> direction) => new(Position, direction);

        /// <summary>
        /// Возвращает прямую с нормализованным вектором направления.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line2<TNumber> Normalized() => new(Position, Direction.Normalized);

        /// <summary>
        /// Возвращает прямую с противоположным направлением.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line2<TNumber> Reversed() => new(Position, -Direction);

        /// <summary>
        /// Возвращает прямую, смещённую на заданный вектор.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line2<TNumber> Offset(in Vector2<TNumber> offset) => new(Position + offset, Direction);

        /// <summary>
        /// Возвращает прямую, смещённую вдоль её нормали на указанное расстояние.
        /// </summary>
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> GetPoint(TNumber distance)
        {
            return new Vector2<TNumber>(
                TNumber.CreateChecked(Position.X) + (TNumber.CreateChecked(Direction.X) * distance),
                TNumber.CreateChecked(Position.Y) + (TNumber.CreateChecked(Direction.Y) * distance));
        }

        /// <summary>
        /// Вычисление параметра проекции точки на прямую (расстояния вдоль направления от <see cref="Position"/>, если <see cref="Direction"/> единичный).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber ProjectParameter(in Vector2<TNumber> point)
        {
            var sqrLen = Direction.SqrLength;
            if (sqrLen <= XMathConstants<TNumber>.ZeroTolerance)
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> ClosestPoint(in Vector2<TNumber> point)
        {
            var t = ProjectParameter(in point);
            return GetPoint(t);
        }

        /// <summary>
        /// Вычисление кратчайшего (перпендикулярного) расстояния от точки до прямой.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber DistanceToPoint(in Vector2<TNumber> point)
        {
            var closest = ClosestPoint(in point);
            var target = new Vector2<double>(double.CreateChecked(point.X), double.CreateChecked(point.Y));
            return Vector2<TNumber>.Distance(in closest, in target);
        }

        /// <summary>
        /// Вычисление знакового расстояния от точки до прямой (положительное — слева от направления, отрицательное — справа).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public double SignedDistanceToPoint(in Vector2<TNumber> point)
        {
            var len = Direction.Length;
            if (len <= double.Epsilon)
            {
                return 0.0;
            }

            var diffX = double.CreateChecked(point.X) - double.CreateChecked(Position.X);
            var diffY = double.CreateChecked(point.Y) - double.CreateChecked(Position.Y);
            var dirX = double.CreateChecked(Direction.X);
            var dirY = double.CreateChecked(Direction.Y);

            return ((dirX * diffY) - (dirY * diffX)) / len;
        }

        /// <summary>
        /// Определение, с какой стороны от прямой находится точка:
        /// <c>1</c> — слева, <c>-1</c> — справа, <c>0</c> — на прямой (в пределах <paramref name="epsilon"/>).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int GetSide(in Vector2<TNumber> point, double epsilon = 1e-6)
        {
            var signedDist = SignedDistanceToPoint(in point);
            if (signedDist > epsilon) return 1;
            if (signedDist < -epsilon) return -1;
            return 0;
        }

        /// <summary>
        /// Проверка принадлежности точки прямой с заданной погрешностью.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(in Vector2<TNumber> point, double epsilon = 0.001)
        {
            return DistanceToPoint(in point) <= TNumber.CreateChecked(epsilon);
        }

        /// <summary>
        /// Отражение точки относительно данной прямой.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> ReflectPoint(in Vector2<TNumber> point)
        {
            var closest = ClosestPoint(in point);
            return new Vector2<TNumber>(
                (TNumber.CreateChecked(2.0) * closest.X) - TNumber.CreateChecked(point.X),
                (TNumber.CreateChecked(2.0) * closest.Y)) - TNumber.CreateChecked(point.Y));
        }

        /// <summary>
        /// Трансформация прямой матрицей <see cref="Matrix3x2{TNumber}"/>.
        /// </summary>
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Approximately(in Line2<TNumber> other, double epsilon = 0.001)
        {
            return Approximately(in this, in other, epsilon);
        }

        /// <summary>
        /// Сериализация прямой в строку формата "PosX;PosY;DirX;DirY".
        /// </summary>
        public string SerializeToString()
        {
            return string.Create(CultureInfo.InvariantCulture, $"{Position.X};{Position.Y};{Direction.X};{Direction.Y}");
        }

        /// <summary>
        /// Конвертация прямой в другой числовой тип <typeparamref name="TTarget"/>.
        /// </summary>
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