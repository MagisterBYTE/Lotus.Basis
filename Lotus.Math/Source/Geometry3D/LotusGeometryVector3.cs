using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json.Serialization;

namespace Lotus.Maths
{
    /** \addtogroup MathGeometry3D
	*@{*/
    /// <summary>
    /// Трехмерный вектор.
    /// </summary>
    /// <remarks>
    /// Унифицированная неизменяемая реализация трехмерного вектора на базе Generic Math.
    /// Внутренние вычисления выполняются с повышенной точностью (<see cref="double"/>),
    /// а скалярные и векторные результаты возвращаются в типе <typeparamref name="TNumber"/>.
    /// </remarks>
    /// <typeparam name="TNumber">Числовой тип компонентов вектора.</typeparam>
    [Serializable]
    [StructLayout(LayoutKind.Sequential)]
    [JsonConverter(typeof(Vector3JsonConverterFactory))]
    public readonly struct Vector3<TNumber> :
        IEquatable<Vector3<TNumber>>,
        IComparable<Vector3<TNumber>>,
        ISpanFormattable,
        ISpanParsable<Vector3<TNumber>>
        where TNumber : unmanaged, INumber<TNumber>
    {
        #region Const
        /// <summary>
        /// Единичный вектор (1, 1, 1).
        /// </summary>
        public static readonly Vector3<TNumber> One = new(TNumber.One, TNumber.One, TNumber.One);

        /// <summary>
        /// Вектор — право (1, 0, 0).
        /// </summary>
        public static readonly Vector3<TNumber> Right = new(TNumber.One, TNumber.Zero, TNumber.Zero);

        /// <summary>
        /// Вектор — влево (-1, 0, 0).
        /// </summary>
        public static readonly Vector3<TNumber> Left = new(-TNumber.One, TNumber.Zero, TNumber.Zero);

        /// <summary>
        /// Вектор — вверх (0, 1, 0).
        /// </summary>
        public static readonly Vector3<TNumber> Up = new(TNumber.Zero, TNumber.One, TNumber.Zero);

        /// <summary>
        /// Вектор — вниз (0, -1, 0).
        /// </summary>
        public static readonly Vector3<TNumber> Down = new(TNumber.Zero, -TNumber.One, TNumber.Zero);

        /// <summary>
        /// Вектор — вперед (0, 0, 1).
        /// </summary>
        public static readonly Vector3<TNumber> Forward = new(TNumber.Zero, TNumber.Zero, TNumber.One);

        /// <summary>
        /// Вектор — назад (0, 0, -1).
        /// </summary>
        public static readonly Vector3<TNumber> Back = new(TNumber.Zero, TNumber.Zero, -TNumber.One);

        /// <summary>
        /// Нулевой вектор (0, 0, 0).
        /// </summary>
        public static readonly Vector3<TNumber> Zero = new(TNumber.Zero, TNumber.Zero, TNumber.Zero);
        #endregion

        #region Static fields
        /// <summary>
        /// Формат отображения компонентов вектора по умолчанию.
        /// </summary>
        public const string DefaultFormat = "F2";
        #endregion

        #region Static methods
        /// <summary>
        /// Сложение векторов.
        /// </summary>
        /// <param name="a">Первый вектор.</param>
        /// <param name="b">Второй вектор.</param>
        /// <returns>Сумма векторов.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3<TNumber> Add(in Vector3<TNumber> a, in Vector3<TNumber> b)
        {
            return new Vector3<TNumber>(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        }

        /// <summary>
        /// Разность векторов.
        /// </summary>
        /// <param name="a">Первый вектор.</param>
        /// <param name="b">Второй вектор.</param>
        /// <returns>Разность векторов.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3<TNumber> Subtract(in Vector3<TNumber> a, in Vector3<TNumber> b)
        {
            return new Vector3<TNumber>(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        }

        /// <summary>
        /// Покомпонентное масштабирование вектора.
        /// </summary>
        /// <param name="vector">Исходный вектор.</param>
        /// <param name="scale">Вектор масштаба.</param>
        /// <returns>Масштабированный вектор.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3<TNumber> Scale(in Vector3<TNumber> vector, in Vector3<TNumber> scale)
        {
            return new Vector3<TNumber>(vector.X * scale.X, vector.Y * scale.Y, vector.Z * scale.Z);
        }

        /// <summary>
        /// Косинус угла между векторами.
        /// </summary>
        /// <param name="from">Начальный вектор.</param>
        /// <param name="to">Конечный вектор.</param>
        /// <returns>Косинус угла в диапазоне [-1, 1] или 0 для нулевого вектора.</returns>
        public static TNumber Cos(in Vector3<TNumber> from, in Vector3<TNumber> to)
        {
            var fx = double.CreateChecked(from.X);
            var fy = double.CreateChecked(from.Y);
            var fz = double.CreateChecked(from.Z);

            var tx = double.CreateChecked(to.X);
            var ty = double.CreateChecked(to.Y);
            var tz = double.CreateChecked(to.Z);

            var lenSqrFrom = (fx * fx) + (fy * fy) + (fz * fz);
            var lenSqrTo = (tx * tx) + (ty * ty) + (tz * tz);
            var denom = Math.Sqrt(lenSqrFrom * lenSqrTo);

            if (denom <= XMathConstants.ZeroTolerance_D)
            {
                return TNumber.Zero;
            }

            var dot = (fx * tx) + (fy * ty) + (fz * tz);
            var cos = Math.Clamp(dot / denom, -1.0, 1.0);
            return TNumber.CreateChecked(cos);
        }

        /// <summary>
        /// Угол между двумя векторами (в градусах в диапазоне [0, 180]).
        /// </summary>
        /// <param name="from">Начальный вектор.</param>
        /// <param name="to">Конечный вектор.</param>
        /// <returns>Угол в градусах.</returns>
        public static TNumber Angle(in Vector3<TNumber> from, in Vector3<TNumber> to)
        {
            var fx = double.CreateChecked(from.X);
            var fy = double.CreateChecked(from.Y);
            var fz = double.CreateChecked(from.Z);

            var tx = double.CreateChecked(to.X);
            var ty = double.CreateChecked(to.Y);
            var tz = double.CreateChecked(to.Z);

            var lenSqrFrom = (fx * fx) + (fy * fy) + (fz * fz);
            var lenSqrTo = (tx * tx) + (ty * ty) + (tz * tz);
            var denom = Math.Sqrt(lenSqrFrom * lenSqrTo);

            if (denom <= XMathConstants.ZeroTolerance_D)
            {
                return TNumber.Zero;
            }

            var dot = (fx * tx) + (fy * ty) + (fz * tz);
            var cos = Math.Clamp(dot / denom, -1.0, 1.0);
            var angleDeg = Math.Acos(cos) * XMathConstants.RadianToDegree_D;
            return TNumber.CreateChecked(angleDeg);
        }

        /// <summary>
        /// Расстояние между двумя векторами.
        /// </summary>
        /// <param name="a">Первый вектор.</param>
        /// <param name="b">Второй вектор.</param>
        /// <returns>Расстояние между двумя векторами.</returns>
        public static TNumber Distance(in Vector3<TNumber> a, in Vector3<TNumber> b)
        {
            var dx = double.CreateChecked(b.X) - double.CreateChecked(a.X);
            var dy = double.CreateChecked(b.Y) - double.CreateChecked(a.Y);
            var dz = double.CreateChecked(b.Z) - double.CreateChecked(a.Z);

            var dist = Math.Sqrt((dx * dx) + (dy * dy) + (dz * dz));
            return TNumber.CreateChecked(dist);
        }

        /// <summary>
        /// Квадрат расстояния между двумя векторами.
        /// </summary>
        /// <param name="a">Первый вектор.</param>
        /// <param name="b">Второй вектор.</param>
        /// <returns>Квадрат расстояния между двумя векторами.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TNumber SqrDistance(in Vector3<TNumber> a, in Vector3<TNumber> b)
        {
            var dx = b.X - a.X;
            var dy = b.Y - a.Y;
            var dz = b.Z - a.Z;

            return (dx * dx) + (dy * dy) + (dz * dz);
        }

        /// <summary>
        /// Нормализация вектора.
        /// </summary>
        /// <param name="vector">Вектор.</param>
        /// <returns>Нормализованный вектор или <see cref="Zero"/>, если длина близка к нулю.</returns>
        public static Vector3<TNumber> Normalize(in Vector3<TNumber> vector)
        {
            return vector.Normalized;
        }

        /// <summary>
        /// Скалярное произведение векторов.
        /// </summary>
        /// <param name="a">Первый вектор.</param>
        /// <param name="b">Второй вектор.</param>
        /// <returns>Скалярное произведение.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TNumber Dot(in Vector3<TNumber> a, in Vector3<TNumber> b)
        {
            var ax = double.CreateChecked(a.X);
            var ay = double.CreateChecked(a.Y);
            var az = double.CreateChecked(a.Z);

            var bx = double.CreateChecked(b.X);
            var by = double.CreateChecked(b.Y);
            var bz = double.CreateChecked(b.Z);

            return TNumber.CreateChecked((ax * bx) + (ay * by) + (az * bz));
        }

        /// <summary>
        /// Векторное произведение векторов.
        /// </summary>
        /// <param name="left">Левый вектор.</param>
        /// <param name="right">Правый вектор.</param>
        /// <returns>Вектор, перпендикулярный обоим векторам.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3<TNumber> Cross(in Vector3<TNumber> left, in Vector3<TNumber> right)
        {
            var lx = double.CreateChecked(left.X);
            var ly = double.CreateChecked(left.Y);
            var lz = double.CreateChecked(left.Z);

            var rx = double.CreateChecked(right.X);
            var ry = double.CreateChecked(right.Y);
            var rz = double.CreateChecked(right.Z);

            return new Vector3<TNumber>(
                TNumber.CreateChecked((ly * rz) - (lz * ry)),
                TNumber.CreateChecked((lz * rx) - (lx * rz)),
                TNumber.CreateChecked((lx * ry) - (ly * rx)));
        }

        /// <summary>
        /// Векторное произведение с нормализацией результата.
        /// </summary>
        /// <param name="left">Левый вектор.</param>
        /// <param name="right">Правый вектор.</param>
        /// <returns>Нормализованный перпендикулярный вектор.</returns>
        public static Vector3<TNumber> CrossNormalize(in Vector3<TNumber> left, in Vector3<TNumber> right)
        {
            var lx = double.CreateChecked(left.X);
            var ly = double.CreateChecked(left.Y);
            var lz = double.CreateChecked(left.Z);

            var rx = double.CreateChecked(right.X);
            var ry = double.CreateChecked(right.Y);
            var rz = double.CreateChecked(right.Z);

            var cx = (ly * rz) - (lz * ry);
            var cy = (lz * rx) - (lx * rz);
            var cz = (lx * ry) - (ly * rx);

            var lenSqr = (cx * cx) + (cy * cy) + (cz * cz);
            if (lenSqr <= XMathConstants.ZeroToleranceSqr_D)
            {
                return Zero;
            }

            var invLen = 1.0 / Math.Sqrt(lenSqr);
            return new Vector3<TNumber>(
                TNumber.CreateChecked(cx * invLen),
                TNumber.CreateChecked(cy * invLen),
                TNumber.CreateChecked(cz * invLen));
        }

        /// <summary>
        /// Линейная интерполяция векторов.
        /// </summary>
        /// <param name="from">Начальный вектор.</param>
        /// <param name="to">Конечный вектор.</param>
        /// <param name="time">Параметр интерполяции (обычно от 0 до 1).</param>
        /// <returns>Интерполированный вектор.</returns>
        public static Vector3<TNumber> Lerp(in Vector3<TNumber> from, in Vector3<TNumber> to, TNumber time)
        {
            var t = double.CreateChecked(time);

            var fx = double.CreateChecked(from.X);
            var fy = double.CreateChecked(from.Y);
            var fz = double.CreateChecked(from.Z);

            var tx = double.CreateChecked(to.X);
            var ty = double.CreateChecked(to.Y);
            var tz = double.CreateChecked(to.Z);

            return new Vector3<TNumber>(
                TNumber.CreateChecked(fx + ((tx - fx) * t)),
                TNumber.CreateChecked(fy + ((ty - fy) * t)),
                TNumber.CreateChecked(fz + ((tz - fz) * t)));
        }

        /// <summary>
        /// Покомпонентный максимум из двух векторов.
        /// </summary>
        /// <param name="a">Первый вектор.</param>
        /// <param name="b">Второй вектор.</param>
        /// <returns>Вектор с наибольшими компонентами.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3<TNumber> Max(in Vector3<TNumber> a, in Vector3<TNumber> b)
        {
            return new Vector3<TNumber>(
                a.X > b.X ? a.X : b.X,
                a.Y > b.Y ? a.Y : b.Y,
                a.Z > b.Z ? a.Z : b.Z);
        }

        /// <summary>
        /// Покомпонентный минимум из двух векторов.
        /// </summary>
        /// <param name="a">Первый вектор.</param>
        /// <param name="b">Второй вектор.</param>
        /// <returns>Вектор с наименьшими компонентами.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3<TNumber> Min(in Vector3<TNumber> a, in Vector3<TNumber> b)
        {
            return new Vector3<TNumber>(
                a.X < b.X ? a.X : b.X,
                a.Y < b.Y ? a.Y : b.Y,
                a.Z < b.Z ? a.Z : b.Z);
        }

        /// <summary>
        /// Аппроксимация равенства значений векторов.
        /// </summary>
        /// <param name="left">Левый вектор.</param>
        /// <param name="right">Правый вектор.</param>
        /// <param name="epsilon">Допустимая погрешность.</param>
        /// <returns>Статус равенства значений векторов.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Approximately(in Vector3<TNumber> left, in Vector3<TNumber> right, TNumber epsilon)
        {
            return TNumber.Abs(left.X - right.X) <= epsilon &&
                   TNumber.Abs(left.Y - right.Y) <= epsilon &&
                   TNumber.Abs(left.Z - right.Z) <= epsilon;
        }

        /// <summary>
        /// Получение вектора из сферических координат.
        /// </summary>
        /// <remarks>
        /// Экватор расположен в плоскости XZ, высота по координате Y.
        /// Вертикальная ось в плоскости экватора — Z, горизонтальная — X.
        /// </remarks>
        /// <param name="radius">Радиус.</param>
        /// <param name="theta">Угол между осью Y и отрезком, соединяющим начало координат и точку, в градусах [0, 180].</param>
        /// <param name="phi">Угол между осью Z и проекцией отрезка на плоскость XZ, в градусах [0, 360).</param>
        /// <returns>Вектор в декартовых координатах.</returns>
        public static Vector3<TNumber> FromSpherical(TNumber radius, TNumber theta, TNumber phi)
        {
            var r = double.CreateChecked(radius);
            var radianTheta = double.CreateChecked(theta) * XMathConstants.DegreeToRadian_D;
            var radianPhi = double.CreateChecked(phi) * XMathConstants.DegreeToRadian_D;

            var sinTheta = Math.Sin(radianTheta);
            var x = sinTheta * Math.Sin(radianPhi) * r;
            var y = Math.Cos(radianTheta) * r;
            var z = sinTheta * Math.Cos(radianPhi) * r;

            return new Vector3<TNumber>(
                TNumber.CreateChecked(x),
                TNumber.CreateChecked(y),
                TNumber.CreateChecked(z));
        }

        /// <summary>
        /// Получение вектора из географических координат.
        /// </summary>
        /// <param name="radius">Радиус.</param>
        /// <param name="latitude">Широта в градусах [0, 180].</param>
        /// <param name="longitude">Долгота в градусах [0, 360).</param>
        /// <returns>Вектор в декартовых координатах.</returns>
        public static Vector3<TNumber> FromGeographicCoordSystem(TNumber radius, TNumber latitude, TNumber longitude)
        {
            return FromSpherical(radius, latitude, longitude);
        }

        /// <summary>
        /// Получение нормали (перпендикулярного вектора) для указанной координатной плоскости.
        /// </summary>
        /// <param name="planeType">Тип плоскости.</param>
        /// <returns>Единичный вектор нормали.</returns>
        public static Vector3<TNumber> GetPerpendicularPlane(TDimensionPlane planeType)
        {
            return planeType switch
            {
                TDimensionPlane.XZ => Up,
                TDimensionPlane.ZY => Right,
                _ => Forward
            };
        }

        /// <summary>
        /// Десериализация трехмерного вектора из строки формата "X;Y;Z".
        /// </summary>
        /// <param name="data">Строка данных.</param>
        /// <returns>Трехмерный вектор.</returns>
        public static Vector3<TNumber> DeserializeFromString(string data)
        {
            return Parse(data, CultureInfo.InvariantCulture);
        }
        #endregion

        #region Fields
        /// <summary>
        /// Координата X.
        /// </summary>
        public readonly TNumber X;

        /// <summary>
        /// Координата Y.
        /// </summary>
        public readonly TNumber Y;

        /// <summary>
        /// Координата Z.
        /// </summary>
        public readonly TNumber Z;
        #endregion

        #region Properties
        /// <summary>
        /// Квадрат длины вектора.
        /// </summary>
        public TNumber SqrLength
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                var x = double.CreateChecked(X);
                var y = double.CreateChecked(Y);
                var z = double.CreateChecked(Z);
                return TNumber.CreateChecked((x * x) + (y * y) + (z * z));
            }
        }

        /// <summary>
        /// Длина вектора.
        /// </summary>
        public TNumber Length
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                var x = double.CreateChecked(X);
                var y = double.CreateChecked(Y);
                var z = double.CreateChecked(Z);
                return TNumber.CreateChecked(Math.Sqrt((x * x) + (y * y) + (z * z)));
            }
        }

        /// <summary>
        /// Нормализованный вектор.
        /// </summary>
        public Vector3<TNumber> Normalized
        {
            get
            {
                var x = double.CreateChecked(X);
                var y = double.CreateChecked(Y);
                var z = double.CreateChecked(Z);

                var lenSqr = (x * x) + (y * y) + (z * z);
                if (lenSqr <= XMathConstants.ZeroToleranceSqr_D)
                {
                    return Zero;
                }

                var invLength = 1.0 / Math.Sqrt(lenSqr);
                return new Vector3<TNumber>(
                    TNumber.CreateChecked(x * invLength),
                    TNumber.CreateChecked(y * invLength),
                    TNumber.CreateChecked(z * invLength));
            }
        }

        /// <summary>
        /// Проверка, является ли вектор нулевым (с учетом погрешности).
        /// </summary>
        public bool IsZero
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                var x = double.CreateChecked(X);
                var y = double.CreateChecked(Y);
                var z = double.CreateChecked(Z);
                return ((x * x) + (y * y) + (z * z)) <= XMathConstants.ZeroToleranceSqr_D;
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует вектор указанными параметрами.
        /// </summary>
        /// <param name="x">Координата X.</param>
        /// <param name="y">Координата Y.</param>
        /// <param name="z">Координата Z.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector3(TNumber x, TNumber y, TNumber z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        /// <summary>
        /// Конструктор инициализирует все компоненты вектора одним значением.
        /// </summary>
        /// <param name="value">Значение для всех координат.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector3(TNumber value)
        {
            X = value;
            Y = value;
            Z = value;
        }

        /// <summary>
        /// Конструктор инициализирует вектор из двухмерного вектора и координаты Z.
        /// </summary>
        /// <param name="xy">Двухмерный вектор (X, Y).</param>
        /// <param name="z">Координата Z.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector3(Vector2<TNumber> xy, TNumber z)
        {
            X = xy.X;
            Y = xy.Y;
            Z = z;
        }

        /// <summary>
        /// Конструктор инициализирует вектор указанным вектором.
        /// </summary>
        /// <param name="source">Исходный вектор.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector3(Vector3<TNumber> source)
        {
            X = source.X;
            Y = source.Y;
            Z = source.Z;
        }
        #endregion

        #region System methods
        /// <summary>
        /// Проверяет, равен ли текущий объект другому объекту того же типа.
        /// </summary>
        /// <param name="obj">Сравниваемый объект.</param>
        /// <returns>Статус равенства объектов.</returns>
        public override bool Equals([NotNullWhen(true)] object? obj)
        {
            return obj is Vector3<TNumber> vector && Equals(vector);
        }

        /// <summary>
        /// Проверка равенства векторов по значению.
        /// </summary>
        /// <param name="other">Сравниваемый вектор.</param>
        /// <returns>Статус равенства векторов.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(Vector3<TNumber> other)
        {
            return X == other.X && Y == other.Y && Z == other.Z;
        }

        /// <summary>
        /// Строгое лексикографическое сравнение векторов для упорядочивания.
        /// </summary>
        /// <param name="other">Вектор.</param>
        /// <returns>Результат сравнения (-1, 0, 1).</returns>
        public int CompareTo(Vector3<TNumber> other)
        {
            var cmpX = X.CompareTo(other.X);
            if (cmpX != 0)
            {
                return cmpX;
            }

            var cmpY = Y.CompareTo(other.Y);
            if (cmpY != 0)
            {
                return cmpY;
            }

            return Z.CompareTo(other.Z);
        }

        /// <summary>
        /// Получение хеш-кода вектора.
        /// </summary>
        /// <returns>Хеш-код вектора.</returns>
        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y, Z);
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Текстовое представление вектора.</returns>
        public override string ToString()
        {
            return ToString(DefaultFormat, CultureInfo.CurrentCulture);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с указанием формата компонентов.
        /// </summary>
        /// <param name="format">Формат отображения компонентов.</param>
        /// <returns>Текстовое представление вектора.</returns>
        public string ToString(string? format)
        {
            return ToString(format, CultureInfo.CurrentCulture);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с учетом формата и провайдера культуры.
        /// </summary>
        /// <param name="format">Формат отображения компонентов.</param>
        /// <param name="formatProvider">Провайдер формата.</param>
        /// <returns>Текстовое представление вектора.</returns>
        public string ToString(string? format, IFormatProvider? formatProvider)
        {
            var fmt = string.IsNullOrEmpty(format) ? DefaultFormat : format;
            return string.Create(formatProvider, $"X = {X.ToString(fmt, formatProvider)}; Y = {Y.ToString(fmt, formatProvider)}; Z = {Z.ToString(fmt, formatProvider)}");
        }

        /// <summary>
        /// Преобразование только значений компонентов к текстовому представлению.
        /// </summary>
        /// <param name="format">Формат отображения компонентов.</param>
        /// <param name="formatProvider">Провайдер формата.</param>
        /// <returns>Строка значений компонентов.</returns>
        public string ToStringValue(string? format = DefaultFormat, IFormatProvider? formatProvider = null)
        {
            var provider = formatProvider ?? CultureInfo.CurrentCulture;
            var fmt = string.IsNullOrEmpty(format) ? DefaultFormat : format;
            return string.Create(provider, $"{X.ToString(fmt, provider)}; {Y.ToString(fmt, provider)}; {Z.ToString(fmt, provider)}");
        }

        /// <summary>
        /// Попытка форматирования вектора в буфер символов без аллокаций.
        /// </summary>
        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        {
            var fmt = format.IsEmpty ? DefaultFormat.AsSpan() : format;
            return destination.TryWrite(provider, $"X = {X.ToString(fmt.ToString(), provider)}; Y = {Y.ToString(fmt.ToString(), provider)}; Z = {Z.ToString(fmt.ToString(), provider)}", out charsWritten);
        }

        /// <summary>
        /// Разбор вектора из строки формата "X;Y;Z" или "X = ...; Y = ...; Z = ...".
        /// </summary>
        public static Vector3<TNumber> Parse(string s, IFormatProvider? provider)
        {
            ArgumentNullException.ThrowIfNull(s);
            return Parse(s.AsSpan(), provider);
        }

        /// <summary>
        /// Попытка разбора вектора из строки.
        /// </summary>
        public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out Vector3<TNumber> result)
        {
            if (s is null)
            {
                result = Zero;
                return false;
            }
            return TryParse(s.AsSpan(), provider, out result);
        }

        /// <summary>
        /// Разбор вектора из диапазона символов.
        /// </summary>
        public static Vector3<TNumber> Parse(ReadOnlySpan<char> s, IFormatProvider? provider)
        {
            if (!TryParse(s, provider, out var result))
            {
                throw new FormatException($"Невозможно преобразовать '{s}' в Vector3<{typeof(TNumber).Name}>.");
            }
            return result;
        }

        /// <summary>
        /// Попытка разбора вектора из диапазона символов.
        /// </summary>
        public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out Vector3<TNumber> result)
        {
            result = Zero;
            var firstSep = s.IndexOf(';');
            if (firstSep < 0)
            {
                return false;
            }

            var rest = s[(firstSep + 1)..];
            var secondSep = rest.IndexOf(';');
            if (secondSep < 0)
            {
                return false;
            }

            var spanX = ExtractNumberSpan(s[..firstSep]);
            var spanY = ExtractNumberSpan(rest[..secondSep]);
            var spanZ = ExtractNumberSpan(rest[(secondSep + 1)..]);

            if (TNumber.TryParse(spanX, NumberStyles.Any, provider, out var x) &&
                TNumber.TryParse(spanY, NumberStyles.Any, provider, out var y) &&
                TNumber.TryParse(spanZ, NumberStyles.Any, provider, out var z))
            {
                result = new Vector3<TNumber>(x, y, z);
                return true;
            }

            return false;
        }

        private static ReadOnlySpan<char> ExtractNumberSpan(ReadOnlySpan<char> token)
        {
            var eqIndex = token.IndexOf('=');
            if (eqIndex >= 0)
            {
                token = token[(eqIndex + 1)..];
            }
            return token.Trim();
        }
        #endregion

        #region Operators
        /// <summary>
        /// Сложение векторов.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3<TNumber> operator +(Vector3<TNumber> left, Vector3<TNumber> right)
        {
            return new Vector3<TNumber>(left.X + right.X, left.Y + right.Y, left.Z + right.Z);
        }

        /// <summary>
        /// Вычитание векторов.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3<TNumber> operator -(Vector3<TNumber> left, Vector3<TNumber> right)
        {
            return new Vector3<TNumber>(left.X - right.X, left.Y - right.Y, left.Z - right.Z);
        }

        /// <summary>
        /// Умножение скаляра на вектор.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3<TNumber> operator *(TNumber scalar, Vector3<TNumber> vector)
        {
            return new Vector3<TNumber>(scalar * vector.X, scalar * vector.Y, scalar * vector.Z);
        }

        /// <summary>
        /// Умножение вектора на скаляр.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3<TNumber> operator *(Vector3<TNumber> vector, TNumber scalar)
        {
            return new Vector3<TNumber>(vector.X * scalar, vector.Y * scalar, vector.Z * scalar);
        }

        /// <summary>
        /// Покомпонентное умножение векторов.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3<TNumber> operator *(Vector3<TNumber> left, Vector3<TNumber> right)
        {
            return new Vector3<TNumber>(left.X * right.X, left.Y * right.Y, left.Z * right.Z);
        }

        /// <summary>
        /// Деление вектора на скаляр.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3<TNumber> operator /(Vector3<TNumber> vector, TNumber scalar)
        {
            return new Vector3<TNumber>(vector.X / scalar, vector.Y / scalar, vector.Z / scalar);
        }

        /// <summary>
        /// Покомпонентное деление скаляра на вектор.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3<TNumber> operator /(TNumber scalar, Vector3<TNumber> vector)
        {
            return new Vector3<TNumber>(scalar / vector.X, scalar / vector.Y, scalar / vector.Z);
        }

        /// <summary>
        /// Покомпонентное деление векторов.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3<TNumber> operator /(Vector3<TNumber> left, Vector3<TNumber> right)
        {
            return new Vector3<TNumber>(left.X / right.X, left.Y / right.Y, left.Z / right.Z);
        }

        /// <summary>
        /// Умножение вектора на матрицу 3x3 (Lotus.Maths).
        /// </summary>
        public static Vector3<TNumber> operator *(Vector3<TNumber> vector, Matrix3x3<TNumber> matrix)
        {
            return vector.Transform(in matrix);
        }

        /// <summary>
        /// Умножение вектора на матрицу 4x4 (Lotus.Maths).
        /// </summary>
        public static Vector3<TNumber> operator *(Vector3<TNumber> vector, Matrix4x4<TNumber> matrix)
        {
            return vector.TransformAsPoint(in matrix);
        }

        /// <summary>
        /// Умножение вектора на матрицу <see cref="System.Numerics.Matrix4x4"/>.
        /// </summary>
        public static Vector3<TNumber> operator *(Vector3<TNumber> vector, Matrix4x4 matrix)
        {
            return vector.TransformAsPoint(in matrix);
        }

        /// <summary>
        /// Сравнение векторов на равенство.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator ==(Vector3<TNumber> left, Vector3<TNumber> right)
        {
            return left.X == right.X && left.Y == right.Y && left.Z == right.Z;
        }

        /// <summary>
        /// Сравнение векторов на неравенство.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator !=(Vector3<TNumber> left, Vector3<TNumber> right)
        {
            return left.X != right.X || left.Y != right.Y || left.Z != right.Z;
        }

        /// <summary>
        /// Реализация лексикографического порядка отношений векторов (меньше).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <(Vector3<TNumber> left, Vector3<TNumber> right)
        {
            return left.X < right.X ||
                   (left.X == right.X && left.Y < right.Y) ||
                   (left.X == right.X && left.Y == right.Y && left.Z < right.Z);
        }

        /// <summary>
        /// Реализация лексикографического порядка отношений векторов (больше).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >(Vector3<TNumber> left, Vector3<TNumber> right)
        {
            return left.X > right.X ||
                   (left.X == right.X && left.Y > right.Y) ||
                   (left.X == right.X && left.Y == right.Y && left.Z > right.Z);
        }

        /// <summary>
        /// Реализация лексикографического порядка отношений векторов (меньше или равно).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <=(Vector3<TNumber> left, Vector3<TNumber> right)
        {
            return left.CompareTo(right) <= 0;
        }

        /// <summary>
        /// Реализация лексикографического порядка отношений векторов (больше или равно).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >=(Vector3<TNumber> left, Vector3<TNumber> right)
        {
            return left.CompareTo(right) >= 0;
        }

        /// <summary>
        /// Обратный вектор.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3<TNumber> operator -(Vector3<TNumber> vector)
        {
            return new Vector3<TNumber>(-vector.X, -vector.Y, -vector.Z);
        }

        /// <summary>
        /// Унарный плюс.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3<TNumber> operator +(Vector3<TNumber> vector)
        {
            return vector;
        }
        #endregion

        #region Operators conversion
        /// <summary>
        /// Неявное преобразование в <see cref="System.Numerics.Vector3"/>.
        /// </summary>
        public static implicit operator System.Numerics.Vector3(Vector3<TNumber> vector)
        {
            return new System.Numerics.Vector3(
                float.CreateTruncating(vector.X),
                float.CreateTruncating(vector.Y),
                float.CreateTruncating(vector.Z));
        }

        /// <summary>
        /// Явное преобразование из <see cref="System.Numerics.Vector3"/>.
        /// </summary>
        public static explicit operator Vector3<TNumber>(System.Numerics.Vector3 vector)
        {
            return new Vector3<TNumber>(
                TNumber.CreateTruncating(vector.X),
                TNumber.CreateTruncating(vector.Y),
                TNumber.CreateTruncating(vector.Z));
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Неявное преобразование в <see cref="UnityEngine.Vector3"/>.
        /// </summary>
        public static implicit operator UnityEngine.Vector3(Vector3<TNumber> vector)
        {
            return new UnityEngine.Vector3(
                float.CreateTruncating(vector.X),
                float.CreateTruncating(vector.Y),
                float.CreateTruncating(vector.Z));
        }

        /// <summary>
        /// Явное преобразование из <see cref="UnityEngine.Vector3"/>.
        /// </summary>
        public static explicit operator Vector3<TNumber>(UnityEngine.Vector3 vector)
        {
            return new Vector3<TNumber>(
                TNumber.CreateTruncating(vector.X),
                TNumber.CreateTruncating(vector.Y),
                TNumber.CreateTruncating(vector.Z));
        }

        /// <summary>
        /// Явное преобразование в <see cref="UnityEngine.Vector3Int"/>.
        /// </summary>
        public static explicit operator UnityEngine.Vector3Int(Vector3<TNumber> vector)
        {
            return new UnityEngine.Vector3Int(
                int.CreateTruncating(vector.X),
                int.CreateTruncating(vector.Y),
                int.CreateTruncating(vector.Z));
        }

        /// <summary>
        /// Неявное преобразование из <see cref="UnityEngine.Vector3Int"/>.
        /// </summary>
        public static implicit operator Vector3<TNumber>(UnityEngine.Vector3Int vector)
        {
            return new Vector3<TNumber>(
                TNumber.CreateChecked(vector.X),
                TNumber.CreateChecked(vector.Y),
                TNumber.CreateChecked(vector.Z));
        }
#endif
        #endregion

        #region Indexer
        /// <summary>
        /// Доступ к компонентам вектора по индексу (0 — X, 1 — Y, 2 — Z).
        /// </summary>
        /// <param name="index">Индекс компонента.</param>
        /// <returns>Компонент вектора.</returns>
        public TNumber this[int index]
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => index switch
            {
                0 => X,
                1 => Y,
                2 => Z,
                _ => throw new ArgumentOutOfRangeException(nameof(index), "Индекс компонента Vector3 должен быть в диапазоне [0..2].")
            };
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Возвращает копию вектора с измененной координатой X.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector3<TNumber> WithX(TNumber x) => new(x, Y, Z);

        /// <summary>
        /// Возвращает копию вектора с измененной координатой Y.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector3<TNumber> WithY(TNumber y) => new(X, y, Z);

        /// <summary>
        /// Возвращает копию вектора с измененной координатой Z.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector3<TNumber> WithZ(TNumber z) => new(X, Y, z);

        /// <summary>
        /// Возвращает вектор, смещенный на заданные приращения.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector3<TNumber> Offset(TNumber dx, TNumber dy, TNumber dz) => new(X + dx, Y + dy, Z + dz);

        /// <summary>
        /// Возвращает вектор, смещенный на заданный вектор.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector3<TNumber> Offset(in Vector3<TNumber> delta) => new(X + delta.X, Y + delta.Y, Z + delta.Z);

        /// <summary>
        /// Вычисление расстояния до указанного вектора.
        /// </summary>
        /// <param name="vector">Целевой вектор.</param>
        /// <returns>Расстояние до вектора.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber Distance(in Vector3<TNumber> vector)
        {
            return Distance(in this, in vector);
        }

        /// <summary>
        /// Вычисление квадрата расстояния до указанного вектора.
        /// </summary>
        /// <param name="vector">Целевой вектор.</param>
        /// <returns>Квадрат расстояния до вектора.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber SqrDistance(in Vector3<TNumber> vector)
        {
            return SqrDistance(in this, in vector);
        }

        /// <summary>
        /// Вычисление скалярного произведения с указанным вектором.
        /// </summary>
        /// <param name="vector">Второй вектор.</param>
        /// <returns>Скалярное произведение.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber Dot(in Vector3<TNumber> vector)
        {
            return Dot(in this, in vector);
        }

        /// <summary>
        /// Вычисление векторного произведения с указанным вектором.
        /// </summary>
        /// <param name="vector">Второй вектор.</param>
        /// <returns>Векторное произведение.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector3<TNumber> Cross(in Vector3<TNumber> vector)
        {
            return Cross(in this, in vector);
        }

        /// <summary>
        /// Трансформация вектора матрицей 3x3 (Lotus.Maths).
        /// </summary>
        public Vector3<TNumber> Transform(in Matrix3x3<TNumber> matrix)
        {
            var x = double.CreateChecked(X);
            var y = double.CreateChecked(Y);
            var z = double.CreateChecked(Z);

            var m11 = double.CreateChecked(matrix.M11);
            var m12 = double.CreateChecked(matrix.M12);
            var m13 = double.CreateChecked(matrix.M13);
            var m21 = double.CreateChecked(matrix.M21);
            var m22 = double.CreateChecked(matrix.M22);
            var m23 = double.CreateChecked(matrix.M23);
            var m31 = double.CreateChecked(matrix.M31);
            var m32 = double.CreateChecked(matrix.M32);
            var m33 = double.CreateChecked(matrix.M33);

            return new Vector3<TNumber>(
                TNumber.CreateChecked((x * m11) + (y * m21) + (z * m31)),
                TNumber.CreateChecked((x * m12) + (y * m22) + (z * m32)),
                TNumber.CreateChecked((x * m13) + (y * m23) + (z * m33)));
        }

        /// <summary>
        /// Трансформация вектора как точки матрицей 4x4 (Lotus.Maths) с учетом переноса.
        /// </summary>
        public Vector3<TNumber> TransformAsPoint(in Matrix4x4<TNumber> matrix)
        {
            var x = double.CreateChecked(X);
            var y = double.CreateChecked(Y);
            var z = double.CreateChecked(Z);

            var m11 = double.CreateChecked(matrix.M11);
            var m12 = double.CreateChecked(matrix.M12);
            var m13 = double.CreateChecked(matrix.M13);
            var m21 = double.CreateChecked(matrix.M21);
            var m22 = double.CreateChecked(matrix.M22);
            var m23 = double.CreateChecked(matrix.M23);
            var m31 = double.CreateChecked(matrix.M31);
            var m32 = double.CreateChecked(matrix.M32);
            var m33 = double.CreateChecked(matrix.M33);
            var m41 = double.CreateChecked(matrix.M41);
            var m42 = double.CreateChecked(matrix.M42);
            var m43 = double.CreateChecked(matrix.M43);

            return new Vector3<TNumber>(
                TNumber.CreateChecked((x * m11) + (y * m21) + (z * m31) + m41),
                TNumber.CreateChecked((x * m12) + (y * m22) + (z * m32) + m42),
                TNumber.CreateChecked((x * m13) + (y * m23) + (z * m33) + m43));
        }

        /// <summary>
        /// Трансформация вектора как направления матрицей 4x4 (Lotus.Maths) без учета переноса.
        /// </summary>
        public Vector3<TNumber> TransformAsVector(in Matrix4x4<TNumber> matrix)
        {
            var x = double.CreateChecked(X);
            var y = double.CreateChecked(Y);
            var z = double.CreateChecked(Z);

            var m11 = double.CreateChecked(matrix.M11);
            var m12 = double.CreateChecked(matrix.M12);
            var m13 = double.CreateChecked(matrix.M13);
            var m21 = double.CreateChecked(matrix.M21);
            var m22 = double.CreateChecked(matrix.M22);
            var m23 = double.CreateChecked(matrix.M23);
            var m31 = double.CreateChecked(matrix.M31);
            var m32 = double.CreateChecked(matrix.M32);
            var m33 = double.CreateChecked(matrix.M33);

            return new Vector3<TNumber>(
                TNumber.CreateChecked((x * m11) + (y * m21) + (z * m31)),
                TNumber.CreateChecked((x * m12) + (y * m22) + (z * m32)),
                TNumber.CreateChecked((x * m13) + (y * m23) + (z * m33)));
        }

        /// <summary>
        /// Трансформация вектора как точки матрицей <see cref="System.Numerics.Matrix4x4"/> с учетом переноса.
        /// </summary>
        public Vector3<TNumber> TransformAsPoint(in Matrix4x4 matrix)
        {
            var x = double.CreateChecked(X);
            var y = double.CreateChecked(Y);
            var z = double.CreateChecked(Z);

            return new Vector3<TNumber>(
                TNumber.CreateChecked((x * matrix.M11) + (y * matrix.M21) + (z * matrix.M31) + matrix.M41),
                TNumber.CreateChecked((x * matrix.M12) + (y * matrix.M22) + (z * matrix.M32) + matrix.M42),
                TNumber.CreateChecked((x * matrix.M13) + (y * matrix.M23) + (z * matrix.M33) + matrix.M43));
        }

        /// <summary>
        /// Трансформация вектора как направления матрицей <see cref="System.Numerics.Matrix4x4"/> без учета переноса.
        /// </summary>
        public Vector3<TNumber> TransformAsVector(in Matrix4x4 matrix)
        {
            var x = double.CreateChecked(X);
            var y = double.CreateChecked(Y);
            var z = double.CreateChecked(Z);

            return new Vector3<TNumber>(
                TNumber.CreateChecked((x * matrix.M11) + (y * matrix.M21) + (z * matrix.M31)),
                TNumber.CreateChecked((x * matrix.M12) + (y * matrix.M22) + (z * matrix.M32)),
                TNumber.CreateChecked((x * matrix.M13) + (y * matrix.M23) + (z * matrix.M33)));
        }

        /// <summary>
        /// Аппроксимация равенства значений векторов.
        /// </summary>
        /// <param name="other">Сравниваемый вектор.</param>
        /// <param name="epsilon">Допустимая погрешность.</param>
        /// <returns>Статус равенства значений векторов.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Approximately(in Vector3<TNumber> other, TNumber epsilon)
        {
            return Approximately(in this, in other, epsilon);
        }

        /// <summary>
        /// Сериализация вектора в строку формата "X;Y;Z".
        /// </summary>
        /// <returns>Строка данных.</returns>
        public string SerializeToString()
        {
            return string.Create(CultureInfo.InvariantCulture, $"{X};{Y};{Z}");
        }

        /// <summary>
        /// Деконструкция вектора на компоненты.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Deconstruct(out TNumber x, out TNumber y, out TNumber z)
        {
            x = X;
            y = Y;
            z = Z;
        }
        #endregion

        #region Convert methods
        /// <summary>
        /// Преобразование в вектор другого числового типа.
        /// </summary>
        /// <typeparam name="TTarget">Целевой числовой тип.</typeparam>
        /// <returns>Трехмерный вектор целевого типа.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector3<TTarget> Cast<TTarget>() where TTarget : unmanaged, INumber<TTarget>
        {
            return new Vector3<TTarget>(
                TTarget.CreateTruncating(X),
                TTarget.CreateTruncating(Y),
                TTarget.CreateTruncating(Z));
        }

        /// <summary>
        /// Преобразование в двухмерный вектор с нулевой Y-компонентой (X, 0).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> ToVector2X() => new(X, TNumber.Zero);

        /// <summary>
        /// Преобразование в двухмерный вектор с нулевой X-компонентой (0, Y).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> ToVector2Y() => new(TNumber.Zero, Y);

        /// <summary>
        /// Преобразование в двухмерный вектор плоскости XY.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> ToVector2XY() => new(X, Y);

        /// <summary>
        /// Преобразование в двухмерный вектор плоскости XZ.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> ToVector2XZ() => new(X, Z);

        /// <summary>
        /// Преобразование в двухмерный вектор плоскости YZ.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> ToVector2YZ() => new(Y, Z);

        /// <summary>
        /// Преобразование в трехмерный вектор только с компонентой X (X, 0, 0).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector3<TNumber> ToVector3X() => new(X, TNumber.Zero, TNumber.Zero);

        /// <summary>
        /// Преобразование в трехмерный вектор только с компонентой Y (0, Y, 0).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector3<TNumber> ToVector3Y() => new(TNumber.Zero, Y, TNumber.Zero);

        /// <summary>
        /// Преобразование в трехмерный вектор только с компонентой Z (0, 0, Z).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector3<TNumber> ToVector3Z() => new(TNumber.Zero, TNumber.Zero, Z);

        /// <summary>
        /// Преобразование в трехмерный вектор плоскости XY (X, Y, 0).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector3<TNumber> ToVector3XY() => new(X, Y, TNumber.Zero);

        /// <summary>
        /// Преобразование в трехмерный вектор плоскости XZ (X, 0, Z).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector3<TNumber> ToVector3XZ() => new(X, TNumber.Zero, Z);

        /// <summary>
        /// Преобразование в трехмерный вектор плоскости YZ (0, Y, Z).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector3<TNumber> ToVector3YZ() => new(TNumber.Zero, Y, Z);
        #endregion
    }
    /**@}*/
}