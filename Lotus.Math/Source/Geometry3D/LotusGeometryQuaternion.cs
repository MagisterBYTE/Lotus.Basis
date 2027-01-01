using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Lotus.Maths
{
    /** \addtogroup MathGeometry3D
    *@{*/
    /// <summary>
    /// Кватернион для представления вращения в трехмерном пространстве.
    /// </summary>
    /// <remarks>
    /// Унифицированная неизменяемая реализация кватерниона на базе Generic Math.
    /// Внутренние вычисления выполняются с повышенной точностью (<see cref="double"/>),
    /// а скалярные и векторные результаты возвращаются в типе <typeparamref name="TNumber"/>.
    /// Все угловые методы используют градусы.
    /// </remarks>
    /// <typeparam name="TNumber">Числовой тип компонентов кватерниона.</typeparam>
    [Serializable]
    [StructLayout(LayoutKind.Sequential)]
    public readonly struct Quaternion<TNumber> :
        IEquatable<Quaternion<TNumber>>,
        IComparable<Quaternion<TNumber>>,
        ISpanFormattable,
        ISpanParsable<Quaternion<TNumber>>
        where TNumber : unmanaged, INumber<TNumber>
    {
        #region Const
        /// <summary>
        /// Единичный кватернион (0, 0, 0, 1) — отсутствие вращения.
        /// </summary>
        public static readonly Quaternion<TNumber> Identity = new(TNumber.Zero, TNumber.Zero, TNumber.Zero, TNumber.One);

        /// <summary>
        /// Нулевой кватернион (0, 0, 0, 0).
        /// </summary>
        public static readonly Quaternion<TNumber> Zero = new(TNumber.Zero, TNumber.Zero, TNumber.Zero, TNumber.Zero);
        #endregion

        #region Static fields
        /// <summary>
        /// Формат отображения компонентов кватерниона по умолчанию.
        /// </summary>
        public const string DefaultFormat = "F3";
        #endregion

        #region Static methods
        /// <summary>
        /// Создание кватерниона по оси и углу поворота.
        /// </summary>
        /// <param name="axis">Ось поворота.</param>
        /// <param name="angle">Угол поворота в градусах.</param>
        /// <returns>Кватернион вращения.</returns>
        public static Quaternion<TNumber> FromAxisAngle(in Vector3<TNumber> axis, TNumber angle)
        {
            var ax = double.CreateChecked(axis.X);
            var ay = double.CreateChecked(axis.Y);
            var az = double.CreateChecked(axis.Z);

            var lenSqr = (ax * ax) + (ay * ay) + (az * az);
            if (lenSqr <= XMathConstants.ZeroToleranceSqr_D)
            {
                return Identity;
            }

            var invLen = 1.0 / Math.Sqrt(lenSqr);
            var halfRad = double.CreateChecked(angle) * 0.5 * XMathConstants.DegreeToRadian_D;
            var sinA = Math.Sin(halfRad);
            var cosA = Math.Cos(halfRad);

            return new Quaternion<TNumber>(
                TNumber.CreateChecked(ax * invLen * sinA),
                TNumber.CreateChecked(ay * invLen * sinA),
                TNumber.CreateChecked(az * invLen * sinA),
                TNumber.CreateChecked(cosA));
        }

        /// <summary>
        /// Создание кватерниона поворота от одного направления до другого по кратчайшей дуге.
        /// </summary>
        /// <param name="fromDirection">Начальное направление.</param>
        /// <param name="toDirection">Требуемое направление.</param>
        /// <returns>Кватернион вращения.</returns>
        public static Quaternion<TNumber> FromToRotation(in Vector3<TNumber> fromDirection, in Vector3<TNumber> toDirection)
        {
            var fx = double.CreateChecked(fromDirection.X);
            var fy = double.CreateChecked(fromDirection.Y);
            var fz = double.CreateChecked(fromDirection.Z);

            var tx = double.CreateChecked(toDirection.X);
            var ty = double.CreateChecked(toDirection.Y);
            var tz = double.CreateChecked(toDirection.Z);

            var fromLenSqr = (fx * fx) + (fy * fy) + (fz * fz);
            var toLenSqr = (tx * tx) + (ty * ty) + (tz * tz);
            if (fromLenSqr <= XMathConstants.ZeroToleranceSqr_D || toLenSqr <= XMathConstants.ZeroToleranceSqr_D)
            {
                return Identity;
            }

            var invFromLen = 1.0 / Math.Sqrt(fromLenSqr);
            var invToLen = 1.0 / Math.Sqrt(toLenSqr);

            fx *= invFromLen;
            fy *= invFromLen;
            fz *= invFromLen;

            tx *= invToLen;
            ty *= invToLen;
            tz *= invToLen;

            var dot = (fx * tx) + (fy * ty) + (fz * tz);

            // Векторы противоположны (угол ~180 градусов)
            if (dot <= -1.0 + XMathConstants.ZeroTolerance_D)
            {
                // Выбираем ортогональную ось
                double ax, ay, az;
                if (Math.Abs(fx) < Math.Abs(fz))
                {
                    ax = 0.0;
                    ay = -fz;
                    az = fy;
                }
                else
                {
                    ax = -fy;
                    ay = fx;
                    az = 0.0;
                }

                var invAxisLen = 1.0 / Math.Sqrt((ax * ax) + (ay * ay) + (az * az));
                return new Quaternion<TNumber>(
                    TNumber.CreateChecked(ax * invAxisLen),
                    TNumber.CreateChecked(ay * invAxisLen),
                    TNumber.CreateChecked(az * invAxisLen),
                    TNumber.Zero);
            }

            // Векторы сонаправлены
            if (dot >= 1.0 - XMathConstants.ZeroTolerance_D)
            {
                return Identity;
            }

            var cx = (fy * tz) - (fz * ty);
            var cy = (fz * tx) - (fx * tz);
            var cz = (fx * ty) - (fy * tx);
            var w = 1.0 + dot;

            var invNorm = 1.0 / Math.Sqrt((cx * cx) + (cy * cy) + (cz * cz) + (w * w));
            return new Quaternion<TNumber>(
                TNumber.CreateChecked(cx * invNorm),
                TNumber.CreateChecked(cy * invNorm),
                TNumber.CreateChecked(cz * invNorm),
                TNumber.CreateChecked(w * invNorm));
        }

        /// <summary>
        /// Создание кватерниона поворота по направлению взгляда и вектору "вверх".
        /// </summary>
        /// <param name="forward">Вектор направления взгляда.</param>
        /// <param name="up">Вектор "вверх".</param>
        /// <returns>Кватернион ориентации.</returns>
        public static Quaternion<TNumber> LookRotation(in Vector3<TNumber> forward, in Vector3<TNumber> up)
        {
            var fx = double.CreateChecked(forward.X);
            var fy = double.CreateChecked(forward.Y);
            var fz = double.CreateChecked(forward.Z);

            var fLenSqr = (fx * fx) + (fy * fy) + (fz * fz);
            if (fLenSqr <= XMathConstants.ZeroToleranceSqr_D)
            {
                return Identity;
            }

            var invFLen = 1.0 / Math.Sqrt(fLenSqr);
            fx *= invFLen;
            fy *= invFLen;
            fz *= invFLen;

            var ux = double.CreateChecked(up.X);
            var uy = double.CreateChecked(up.Y);
            var uz = double.CreateChecked(up.Z);

            // right = cross(up, forward)
            var rx = (uy * fz) - (uz * fy);
            var ry = (uz * fx) - (ux * fz);
            var rz = (ux * fy) - (uy * fx);

            var rLenSqr = (rx * rx) + (ry * ry) + (rz * rz);
            if (rLenSqr <= XMathConstants.ZeroToleranceSqr_D)
            {
                // Если up параллелен forward, берем запасную ось
                if (Math.Abs(fy) < 0.999)
                {
                    rx = fz;
                    ry = 0.0;
                    rz = -fx;
                }
                else
                {
                    rx = 0.0;
                    ry = -fz;
                    rz = fy;
                }
                rLenSqr = (rx * rx) + (ry * ry) + (rz * rz);
            }

            var invRLen = 1.0 / Math.Sqrt(rLenSqr);
            rx *= invRLen;
            ry *= invRLen;
            rz *= invRLen;

            // compUp = cross(forward, right)
            var cux = (fy * rz) - (fz * ry);
            var cuy = (fz * rx) - (fx * rz);
            var cuz = (fx * ry) - (fy * rx);

            // Прямое преобразование ортонормированного базиса (right, compUp, forward) в кватернион
            var trace = rx + cuy + fz;
            double qx, qy, qz, qw;

            if (trace > 0.0)
            {
                var s = Math.Sqrt(trace + 1.0) * 2.0;
                qw = 0.25 * s;
                qx = (cuz - fy) / s;
                qy = (fx - rz) / s;
                qz = (ry - cux) / s;
            }
            else if (rx > cuy && rx > fz)
            {
                var s = Math.Sqrt(1.0 + rx - cuy - fz) * 2.0;
                qw = (cuz - fy) / s;
                qx = 0.25 * s;
                qy = (cux + ry) / s;
                qz = (fx + rz) / s;
            }
            else if (cuy > fz)
            {
                var s = Math.Sqrt(1.0 + cuy - rx - fz) * 2.0;
                qw = (fx - rz) / s;
                qx = (cux + ry) / s;
                qy = 0.25 * s;
                qz = (fy + cuz) / s;
            }
            else
            {
                var s = Math.Sqrt(1.0 + fz - rx - cuy) * 2.0;
                qw = (ry - cux) / s;
                qx = (fx + rz) / s;
                qy = (fy + cuz) / s;
                qz = 0.25 * s;
            }

            var invNorm = 1.0 / Math.Sqrt((qx * qx) + (qy * qy) + (qz * qz) + (qw * qw));
            return new Quaternion<TNumber>(
                TNumber.CreateChecked(qx * invNorm),
                TNumber.CreateChecked(qy * invNorm),
                TNumber.CreateChecked(qz * invNorm),
                TNumber.CreateChecked(qw * invNorm));
        }

        /// <summary>
        /// Создание кватерниона из матрицы вращения 3x3 (Lotus.Maths).
        /// </summary>
        /// <param name="matrix">Матрица вращения 3x3.</param>
        /// <returns>Кватернион вращения.</returns>
        public static Quaternion<TNumber> FromRotationMatrix(in Matrix3x3<TNumber> matrix)
        {
            var m11 = double.CreateChecked(matrix.M11);
            var m12 = double.CreateChecked(matrix.M12);
            var m13 = double.CreateChecked(matrix.M13);
            var m21 = double.CreateChecked(matrix.M21);
            var m22 = double.CreateChecked(matrix.M22);
            var m23 = double.CreateChecked(matrix.M23);
            var m31 = double.CreateChecked(matrix.M31);
            var m32 = double.CreateChecked(matrix.M32);
            var m33 = double.CreateChecked(matrix.M33);

            var trace = m11 + m22 + m33;
            double qx, qy, qz, qw;

            if (trace > 0.0)
            {
                var sqrt = Math.Sqrt(trace + 1.0);
                qw = sqrt * 0.5;
                var inv = 0.5 / sqrt;

                qx = (m23 - m32) * inv;
                qy = (m31 - m13) * inv;
                qz = (m12 - m21) * inv;
            }
            else if (m11 >= m22 && m11 >= m33)
            {
                var sqrt = Math.Sqrt(1.0 + m11 - m22 - m33);
                var half = 0.5 / sqrt;

                qx = 0.5 * sqrt;
                qy = (m12 + m21) * half;
                qz = (m13 + m31) * half;
                qw = (m23 - m32) * half;
            }
            else if (m22 > m33)
            {
                var sqrt = Math.Sqrt(1.0 + m22 - m11 - m33);
                var half = 0.5 / sqrt;

                qx = (m21 + m12) * half;
                qy = 0.5 * sqrt;
                qz = (m32 + m23) * half;
                qw = (m31 - m13) * half;
            }
            else
            {
                var sqrt = Math.Sqrt(1.0 + m33 - m11 - m22);
                var half = 0.5 / sqrt;

                qx = (m31 + m13) * half;
                qy = (m32 + m23) * half;
                qz = 0.5 * sqrt;
                qw = (m12 - m21) * half;
            }

            return new Quaternion<TNumber>(
                TNumber.CreateChecked(qx),
                TNumber.CreateChecked(qy),
                TNumber.CreateChecked(qz),
                TNumber.CreateChecked(qw));
        }

        /// <summary>
        /// Создание кватерниона из углов Эйлера: рыскание (Yaw, Y), тангаж (Pitch, X) и крен (Roll, Z) в градусах.
        /// </summary>
        /// <param name="yaw">Угол рыскания вокруг оси Y (в градусах).</param>
        /// <param name="pitch">Угол тангажа вокруг оси X (в градусах).</param>
        /// <param name="roll">Угол крена вокруг оси Z (в градусах).</param>
        /// <returns>Кватернион вращения.</returns>
        public static Quaternion<TNumber> FromYawPitchRoll(TNumber yaw, TNumber pitch, TNumber roll)
        {
            var halfRoll = double.CreateChecked(roll) * 0.5 * XMathConstants.DegreeToRadian_D;
            var halfPitch = double.CreateChecked(pitch) * 0.5 * XMathConstants.DegreeToRadian_D;
            var halfYaw = double.CreateChecked(yaw) * 0.5 * XMathConstants.DegreeToRadian_D;

            var sinRoll = Math.Sin(halfRoll);
            var cosRoll = Math.Cos(halfRoll);
            var sinPitch = Math.Sin(halfPitch);
            var cosPitch = Math.Cos(halfPitch);
            var sinYaw = Math.Sin(halfYaw);
            var cosYaw = Math.Cos(halfYaw);

            var x = (cosYaw * sinPitch * cosRoll) + (sinYaw * cosPitch * sinRoll);
            var y = (sinYaw * cosPitch * cosRoll) - (cosYaw * sinPitch * sinRoll);
            var z = (cosYaw * cosPitch * sinRoll) - (sinYaw * sinPitch * cosRoll);
            var w = (cosYaw * cosPitch * cosRoll) + (sinYaw * sinPitch * sinRoll);

            return new Quaternion<TNumber>(
                TNumber.CreateChecked(x),
                TNumber.CreateChecked(y),
                TNumber.CreateChecked(z),
                TNumber.CreateChecked(w));
        }

        /// <summary>
        /// Создание кватерниона из вектора углов Эйлера (X — Pitch, Y — Yaw, Z — Roll) в градусах.
        /// </summary>
        /// <param name="eulerAngles">Углы Эйлера в градусах.</param>
        /// <returns>Кватернион вращения.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Quaternion<TNumber> FromEuler(in Vector3<TNumber> eulerAngles)
        {
            return FromYawPitchRoll(eulerAngles.Y, eulerAngles.X, eulerAngles.Z);
        }

        /// <summary>
        /// Скалярное произведение двух кватернионов.
        /// </summary>
        /// <param name="a">Первый кватернион.</param>
        /// <param name="b">Второй кватернион.</param>
        /// <returns>Скалярное произведение.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TNumber Dot(in Quaternion<TNumber> a, in Quaternion<TNumber> b)
        {
            var ax = double.CreateChecked(a.X);
            var ay = double.CreateChecked(a.Y);
            var az = double.CreateChecked(a.Z);
            var aw = double.CreateChecked(a.W);

            var bx = double.CreateChecked(b.X);
            var by = double.CreateChecked(b.Y);
            var bz = double.CreateChecked(b.Z);
            var bw = double.CreateChecked(b.W);

            return TNumber.CreateChecked((ax * bx) + (ay * by) + (az * bz) + (aw * bw));
        }

        /// <summary>
        /// Угол поворота между двумя кватернионами (в градусах в диапазоне [0, 180]).
        /// </summary>
        /// <param name="a">Первый кватернион.</param>
        /// <param name="b">Второй кватернион.</param>
        /// <returns>Угол в градусах.</returns>
        public static TNumber Angle(in Quaternion<TNumber> a, in Quaternion<TNumber> b)
        {
            var ax = double.CreateChecked(a.X);
            var ay = double.CreateChecked(a.Y);
            var az = double.CreateChecked(a.Z);
            var aw = double.CreateChecked(a.W);

            var bx = double.CreateChecked(b.X);
            var by = double.CreateChecked(b.Y);
            var bz = double.CreateChecked(b.Z);
            var bw = double.CreateChecked(b.W);

            var dot = Math.Abs((ax * bx) + (ay * by) + (az * bz) + (aw * bw));
            var cos = Math.Clamp(dot, 0.0, 1.0);
            var angleDeg = 2.0 * Math.Acos(cos) * XMathConstants.RadianToDegree_D;
            return TNumber.CreateChecked(angleDeg);
        }

        /// <summary>
        /// Линейная интерполяция кватернионов без нормализации.
        /// </summary>
        /// <param name="from">Начальный кватернион.</param>
        /// <param name="to">Конечный кватернион.</param>
        /// <param name="time">Параметр интерполяции (от 0 до 1).</param>
        /// <returns>Интерполированный кватернион.</returns>
        public static Quaternion<TNumber> Lerp(in Quaternion<TNumber> from, in Quaternion<TNumber> to, TNumber time)
        {
            var t = double.CreateChecked(time);

            var fx = double.CreateChecked(from.X);
            var fy = double.CreateChecked(from.Y);
            var fz = double.CreateChecked(from.Z);
            var fw = double.CreateChecked(from.W);

            var tx = double.CreateChecked(to.X);
            var ty = double.CreateChecked(to.Y);
            var tz = double.CreateChecked(to.Z);
            var tw = double.CreateChecked(to.W);

            return new Quaternion<TNumber>(
                TNumber.CreateChecked(fx + ((tx - fx) * t)),
                TNumber.CreateChecked(fy + ((ty - fy) * t)),
                TNumber.CreateChecked(fz + ((tz - fz) * t)),
                TNumber.CreateChecked(fw + ((tw - fw) * t)));
        }

        /// <summary>
        /// Нормализованная линейная интерполяция кватернионов по кратчайшему пути.
        /// </summary>
        /// <param name="from">Начальный кватернион.</param>
        /// <param name="to">Конечный кватернион.</param>
        /// <param name="time">Параметр интерполяции (от 0 до 1).</param>
        /// <returns>Нормализованный интерполированный кватернион.</returns>
        public static Quaternion<TNumber> Nlerp(in Quaternion<TNumber> from, in Quaternion<TNumber> to, TNumber time)
        {
            var t = double.CreateChecked(time);

            var fx = double.CreateChecked(from.X);
            var fy = double.CreateChecked(from.Y);
            var fz = double.CreateChecked(from.Z);
            var fw = double.CreateChecked(from.W);

            var tx = double.CreateChecked(to.X);
            var ty = double.CreateChecked(to.Y);
            var tz = double.CreateChecked(to.Z);
            var tw = double.CreateChecked(to.W);

            // Выбор кратчайшей дуги
            var dot = (fx * tx) + (fy * ty) + (fz * tz) + (fw * tw);
            if (dot < 0.0)
            {
                tx = -tx;
                ty = -ty;
                tz = -tz;
                tw = -tw;
            }

            var rx = fx + ((tx - fx) * t);
            var ry = fy + ((ty - fy) * t);
            var rz = fz + ((tz - fz) * t);
            var rw = fw + ((tw - fw) * t);

            var lenSqr = (rx * rx) + (ry * ry) + (rz * rz) + (rw * rw);
            if (lenSqr <= XMathConstants.ZeroToleranceSqr_D)
            {
                return Identity;
            }

            var invLen = 1.0 / Math.Sqrt(lenSqr);
            return new Quaternion<TNumber>(
                TNumber.CreateChecked(rx * invLen),
                TNumber.CreateChecked(ry * invLen),
                TNumber.CreateChecked(rz * invLen),
                TNumber.CreateChecked(rw * invLen));
        }

        /// <summary>
        /// Сферическая линейная интерполяция кватернионов по кратчайшему пути.
        /// </summary>
        /// <param name="from">Начальный кватернион.</param>
        /// <param name="to">Конечный кватернион.</param>
        /// <param name="time">Параметр интерполяции (от 0 до 1).</param>
        /// <returns>Интерполированный единичный кватернион.</returns>
        public static Quaternion<TNumber> Slerp(in Quaternion<TNumber> from, in Quaternion<TNumber> to, TNumber time)
        {
            var t = double.CreateChecked(time);

            var fx = double.CreateChecked(from.X);
            var fy = double.CreateChecked(from.Y);
            var fz = double.CreateChecked(from.Z);
            var fw = double.CreateChecked(from.W);

            var tx = double.CreateChecked(to.X);
            var ty = double.CreateChecked(to.Y);
            var tz = double.CreateChecked(to.Z);
            var tw = double.CreateChecked(to.W);

            var cosOmega = (fx * tx) + (fy * ty) + (fz * tz) + (fw * tw);
            if (cosOmega < 0.0)
            {
                cosOmega = -cosOmega;
                tx = -tx;
                ty = -ty;
                tz = -tz;
                tw = -tw;
            }

            double scaleFrom, scaleTo;
            if (cosOmega > 1.0 - XMathConstants.ZeroTolerance_D)
            {
                scaleFrom = 1.0 - t;
                scaleTo = t;
            }
            else
            {
                var omega = Math.Acos(Math.Clamp(cosOmega, -1.0, 1.0));
                var invSinOmega = 1.0 / Math.Sin(omega);
                scaleFrom = Math.Sin((1.0 - t) * omega) * invSinOmega;
                scaleTo = Math.Sin(t * omega) * invSinOmega;
            }

            var rx = (scaleFrom * fx) + (scaleTo * tx);
            var ry = (scaleFrom * fy) + (scaleTo * ty);
            var rz = (scaleFrom * fz) + (scaleTo * tz);
            var rw = (scaleFrom * fw) + (scaleTo * tw);

            var lenSqr = (rx * rx) + (ry * ry) + (rz * rz) + (rw * rw);
            if (lenSqr <= XMathConstants.ZeroToleranceSqr_D)
            {
                return Identity;
            }

            var invLen = 1.0 / Math.Sqrt(lenSqr);
            return new Quaternion<TNumber>(
                TNumber.CreateChecked(rx * invLen),
                TNumber.CreateChecked(ry * invLen),
                TNumber.CreateChecked(rz * invLen),
                TNumber.CreateChecked(rw * invLen));
        }

        /// <summary>
        /// Десериализация кватерниона из строки формата "X;Y;Z;W".
        /// </summary>
        /// <param name="data">Строка данных.</param>
        /// <returns>Кватернион.</returns>
        public static Quaternion<TNumber> DeserializeFromString(string data)
        {
            return Parse(data, CultureInfo.InvariantCulture);
        }
        #endregion

        #region Fields
        /// <summary>
        /// Компонент X (мнимая часть i).
        /// </summary>
        public readonly TNumber X;

        /// <summary>
        /// Компонент Y (мнимая часть j).
        /// </summary>
        public readonly TNumber Y;

        /// <summary>
        /// Компонент Z (мнимая часть k).
        /// </summary>
        public readonly TNumber Z;

        /// <summary>
        /// Компонент W (вещественная скалярная часть).
        /// </summary>
        public readonly TNumber W;
        #endregion

        #region Properties
        /// <summary>
        /// Квадрат нормы (длины) кватерниона.
        /// </summary>
        public TNumber SqrLength
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                var x = double.CreateChecked(X);
                var y = double.CreateChecked(Y);
                var z = double.CreateChecked(Z);
                var w = double.CreateChecked(W);
                return TNumber.CreateChecked((x * x) + (y * y) + (z * z) + (w * w));
            }
        }

        /// <summary>
        /// Норма (длина) кватерниона.
        /// </summary>
        public TNumber Length
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                var x = double.CreateChecked(X);
                var y = double.CreateChecked(Y);
                var z = double.CreateChecked(Z);
                var w = double.CreateChecked(W);
                return TNumber.CreateChecked(Math.Sqrt((x * x) + (y * y) + (z * z) + (w * w)));
            }
        }

        /// <summary>
        /// Нормализованный кватернион.
        /// </summary>
        public Quaternion<TNumber> Normalized
        {
            get
            {
                var x = double.CreateChecked(X);
                var y = double.CreateChecked(Y);
                var z = double.CreateChecked(Z);
                var w = double.CreateChecked(W);

                var lenSqr = (x * x) + (y * y) + (z * z) + (w * w);
                if (lenSqr <= XMathConstants.ZeroToleranceSqr_D)
                {
                    return Identity;
                }

                var invLength = 1.0 / Math.Sqrt(lenSqr);
                return new Quaternion<TNumber>(
                    TNumber.CreateChecked(x * invLength),
                    TNumber.CreateChecked(y * invLength),
                    TNumber.CreateChecked(z * invLength),
                    TNumber.CreateChecked(w * invLength));
            }
        }

        /// <summary>
        /// Сопряженный кватернион (-X, -Y, -Z, W).
        /// </summary>
        public Quaternion<TNumber> Conjugated
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(-X, -Y, -Z, W);
        }

        /// <summary>
        /// Обратный (инверсный) кватернион: q* / ||q||^2.
        /// </summary>
        public Quaternion<TNumber> Inversed
        {
            get
            {
                var x = double.CreateChecked(X);
                var y = double.CreateChecked(Y);
                var z = double.CreateChecked(Z);
                var w = double.CreateChecked(W);

                var lenSqr = (x * x) + (y * y) + (z * z) + (w * w);
                if (lenSqr <= XMathConstants.ZeroToleranceSqr_D)
                {
                    return Identity;
                }

                var invLenSqr = 1.0 / lenSqr;
                return new Quaternion<TNumber>(
                    TNumber.CreateChecked(-x * invLenSqr),
                    TNumber.CreateChecked(-y * invLenSqr),
                    TNumber.CreateChecked(-z * invLenSqr),
                    TNumber.CreateChecked(w * invLenSqr));
            }
        }

        /// <summary>
        /// Проверка, является ли кватернион единичным (с учетом погрешности).
        /// </summary>
        public bool IsIdentity
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                var x = double.CreateChecked(X);
                var y = double.CreateChecked(Y);
                var z = double.CreateChecked(Z);
                var w = double.CreateChecked(W) - 1.0;
                return ((x * x) + (y * y) + (z * z) + (w * w)) <= XMathConstants.ZeroToleranceSqr_D;
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует кватернион указанными компонентами.
        /// </summary>
        /// <param name="x">Компонент X.</param>
        /// <param name="y">Компонент Y.</param>
        /// <param name="z">Компонент Z.</param>
        /// <param name="w">Компонент W.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Quaternion(TNumber x, TNumber y, TNumber z, TNumber w)
        {
            X = x;
            Y = y;
            Z = z;
            W = w;
        }

        /// <summary>
        /// Конструктор инициализирует кватернион из векторной и скалярной частей.
        /// </summary>
        /// <param name="vectorPart">Векторная часть (X, Y, Z).</param>
        /// <param name="scalarPart">Скалярная часть (W).</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Quaternion(Vector3<TNumber> vectorPart, TNumber scalarPart)
        {
            X = vectorPart.X;
            Y = vectorPart.Y;
            Z = vectorPart.Z;
            W = scalarPart;
        }

        /// <summary>
        /// Конструктор инициализирует кватернион по оси и углу поворота в градусах.
        /// </summary>
        /// <param name="axis">Ось поворота.</param>
        /// <param name="angle">Угол поворота в градусах.</param>
        public Quaternion(Vector3<TNumber> axis, TNumber angle)
        {
            this = FromAxisAngle(in axis, angle);
        }

        /// <summary>
        /// Конструктор инициализирует кватернион указанным кватернионом.
        /// </summary>
        /// <param name="source">Исходный кватернион.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Quaternion(Quaternion<TNumber> source)
        {
            X = source.X;
            Y = source.Y;
            Z = source.Z;
            W = source.W;
        }
        #endregion

        #region System methods
        /// <summary>
        /// Проверяет, равен ли текущий объект другому объекту того же типа.
        /// </summary>
        public override bool Equals([NotNullWhen(true)] object? obj)
        {
            return obj is Quaternion<TNumber> quaternion && Equals(quaternion);
        }

        /// <summary>
        /// Проверка равенства кватернионов по значению.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(Quaternion<TNumber> other)
        {
            return X == other.X && Y == other.Y && Z == other.Z && W == other.W;
        }

        /// <summary>
        /// Строгое лексикографическое сравнение кватернионов для упорядочивания.
        /// </summary>
        public int CompareTo(Quaternion<TNumber> other)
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

            var cmpZ = Z.CompareTo(other.Z);
            if (cmpZ != 0)
            {
                return cmpZ;
            }

            return W.CompareTo(other.W);
        }

        /// <summary>
        /// Получение хеш-кода кватерниона.
        /// </summary>
        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y, Z, W);
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        public override string ToString()
        {
            return ToString(DefaultFormat, CultureInfo.CurrentCulture);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с указанием формата компонентов.
        /// </summary>
        public string ToString(string? format)
        {
            return ToString(format, CultureInfo.CurrentCulture);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с учетом формата и провайдера культуры.
        /// </summary>
        public string ToString(string? format, IFormatProvider? formatProvider)
        {
            var fmt = string.IsNullOrEmpty(format) ? DefaultFormat : format;
            return string.Create(formatProvider, $"X = {X.ToString(fmt, formatProvider)}; Y = {Y.ToString(fmt, formatProvider)}; Z = {Z.ToString(fmt, formatProvider)}; W = {W.ToString(fmt, formatProvider)}");
        }

        /// <summary>
        /// Попытка форматирования кватерниона в буфер символов без аллокаций.
        /// </summary>
        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        {
            var fmt = format.IsEmpty ? DefaultFormat.AsSpan() : format;
            return destination.TryWrite(provider, $"X = {X.ToString(fmt.ToString(), provider)}; Y = {Y.ToString(fmt.ToString(), provider)}; Z = {Z.ToString(fmt.ToString(), provider)}; W = {W.ToString(fmt.ToString(), provider)}", out charsWritten);
        }

        /// <summary>
        /// Разбор кватерниона из строки формата "X;Y;Z;W" или "X = ...; Y = ...; Z = ...; W = ...".
        /// </summary>
        public static Quaternion<TNumber> Parse(string s, IFormatProvider? provider)
        {
            ArgumentNullException.ThrowIfNull(s);
            return Parse(s.AsSpan(), provider);
        }

        /// <summary>
        /// Попытка разбора кватерниона из строки.
        /// </summary>
        public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out Quaternion<TNumber> result)
        {
            if (s is null)
            {
                result = Identity;
                return false;
            }
            return TryParse(s.AsSpan(), provider, out result);
        }

        /// <summary>
        /// Разбор кватерниона из диапазона символов.
        /// </summary>
        public static Quaternion<TNumber> Parse(ReadOnlySpan<char> s, IFormatProvider? provider)
        {
            if (!TryParse(s, provider, out var result))
            {
                throw new FormatException($"Невозможно преобразовать '{s}' в Quaternion<{typeof(TNumber).Name}>.");
            }
            return result;
        }

        /// <summary>
        /// Попытка разбора кватерниона из диапазона символов.
        /// </summary>
        public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out Quaternion<TNumber> result)
        {
            result = Identity;
            var sep1 = s.IndexOf(';');
            if (sep1 < 0)
            {
                return false;
            }

            var rest1 = s[(sep1 + 1)..];
            var sep2 = rest1.IndexOf(';');
            if (sep2 < 0)
            {
                return false;
            }

            var rest2 = rest1[(sep2 + 1)..];
            var sep3 = rest2.IndexOf(';');
            if (sep3 < 0)
            {
                return false;
            }

            var spanX = ExtractNumberSpan(s[..sep1]);
            var spanY = ExtractNumberSpan(rest1[..sep2]);
            var spanZ = ExtractNumberSpan(rest2[..sep3]);
            var spanW = ExtractNumberSpan(rest2[(sep3 + 1)..]);

            if (TNumber.TryParse(spanX, NumberStyles.Any, provider, out var x) &&
                TNumber.TryParse(spanY, NumberStyles.Any, provider, out var y) &&
                TNumber.TryParse(spanZ, NumberStyles.Any, provider, out var z) &&
                TNumber.TryParse(spanW, NumberStyles.Any, provider, out var w))
            {
                result = new Quaternion<TNumber>(x, y, z, w);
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
        /// Сложение кватернионов.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Quaternion<TNumber> operator +(Quaternion<TNumber> left, Quaternion<TNumber> right)
        {
            return new Quaternion<TNumber>(left.X + right.X, left.Y + right.Y, left.Z + right.Z, left.W + right.W);
        }

        /// <summary>
        /// Вычитание кватернионов.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Quaternion<TNumber> operator -(Quaternion<TNumber> left, Quaternion<TNumber> right)
        {
            return new Quaternion<TNumber>(left.X - right.X, left.Y - right.Y, left.Z - right.Z, left.W - right.W);
        }

        /// <summary>
        /// Умножение скаляра на кватернион.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Quaternion<TNumber> operator *(TNumber scalar, Quaternion<TNumber> quaternion)
        {
            return new Quaternion<TNumber>(scalar * quaternion.X, scalar * quaternion.Y, scalar * quaternion.Z, scalar * quaternion.W);
        }

        /// <summary>
        /// Умножение кватерниона на скаляр.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Quaternion<TNumber> operator *(Quaternion<TNumber> quaternion, TNumber scalar)
        {
            return new Quaternion<TNumber>(quaternion.X * scalar, quaternion.Y * scalar, quaternion.Z * scalar, quaternion.W * scalar);
        }

        /// <summary>
        /// Деление кватерниона на скаляр.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Quaternion<TNumber> operator /(Quaternion<TNumber> quaternion, TNumber scalar)
        {
            return new Quaternion<TNumber>(quaternion.X / scalar, quaternion.Y / scalar, quaternion.Z / scalar, quaternion.W / scalar);
        }

        /// <summary>
        /// Произведение Гамильтона двух кватернионов (композиция вращений).
        /// </summary>
        public static Quaternion<TNumber> operator *(Quaternion<TNumber> left, Quaternion<TNumber> right)
        {
            var lx = double.CreateChecked(left.X);
            var ly = double.CreateChecked(left.Y);
            var lz = double.CreateChecked(left.Z);
            var lw = double.CreateChecked(left.W);

            var rx = double.CreateChecked(right.X);
            var ry = double.CreateChecked(right.Y);
            var rz = double.CreateChecked(right.Z);
            var rw = double.CreateChecked(right.W);

            return new Quaternion<TNumber>(
                TNumber.CreateChecked((lw * rx) + (lx * rw) + (ly * rz) - (lz * ry)),
                TNumber.CreateChecked((lw * ry) + (ly * rw) + (lz * rx) - (lx * rz)),
                TNumber.CreateChecked((lw * rz) + (lz * rw) + (lx * ry) - (ly * rx)),
                TNumber.CreateChecked((lw * rw) - (lx * rx) - (ly * ry) - (lz * rz)));
        }

        /// <summary>
        /// Вращение трехмерного вектора кватернионом.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3<TNumber> operator *(Quaternion<TNumber> rotation, Vector3<TNumber> vector)
        {
            return rotation.TransformVector(in vector);
        }

        /// <summary>
        /// Сравнение кватернионов на равенство.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator ==(Quaternion<TNumber> left, Quaternion<TNumber> right)
        {
            return left.X == right.X && left.Y == right.Y && left.Z == right.Z && left.W == right.W;
        }

        /// <summary>
        /// Сравнение кватернионов на неравенство.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator !=(Quaternion<TNumber> left, Quaternion<TNumber> right)
        {
            return left.X != right.X || left.Y != right.Y || left.Z != right.Z || left.W != right.W;
        }

        /// <summary>
        /// Противоположный по знаку кватернион (-X, -Y, -Z, -W).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Quaternion<TNumber> operator -(Quaternion<TNumber> quaternion)
        {
            return new Quaternion<TNumber>(-quaternion.X, -quaternion.Y, -quaternion.Z, -quaternion.W);
        }
        #endregion

        #region Operators conversion
        /// <summary>
        /// Неявное преобразование в <see cref="System.Numerics.Quaternion"/>.
        /// </summary>
        public static implicit operator System.Numerics.Quaternion(Quaternion<TNumber> quaternion)
        {
            return new System.Numerics.Quaternion(
                float.CreateTruncating(quaternion.X),
                float.CreateTruncating(quaternion.Y),
                float.CreateTruncating(quaternion.Z),
                float.CreateTruncating(quaternion.W));
        }

        /// <summary>
        /// Явное преобразование из <see cref="System.Numerics.Quaternion"/>.
        /// </summary>
        public static explicit operator Quaternion<TNumber>(System.Numerics.Quaternion quaternion)
        {
            return new Quaternion<TNumber>(
                TNumber.CreateTruncating(quaternion.X),
                TNumber.CreateTruncating(quaternion.Y),
                TNumber.CreateTruncating(quaternion.Z),
                TNumber.CreateTruncating(quaternion.W));
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Неявное преобразование в <see cref="UnityEngine.Quaternion"/>.
        /// </summary>
        public static implicit operator UnityEngine.Quaternion(Quaternion<TNumber> quaternion)
        {
            return new UnityEngine.Quaternion(
                float.CreateTruncating(quaternion.X),
                float.CreateTruncating(quaternion.Y),
                float.CreateTruncating(quaternion.Z),
                float.CreateTruncating(quaternion.W));
        }

        /// <summary>
        /// Явное преобразование из <see cref="UnityEngine.Quaternion"/>.
        /// </summary>
        public static explicit operator Quaternion<TNumber>(UnityEngine.Quaternion quaternion)
        {
            return new Quaternion<TNumber>(
                TNumber.CreateTruncating(quaternion.X),
                TNumber.CreateTruncating(quaternion.Y),
                TNumber.CreateTruncating(quaternion.Z),
                TNumber.CreateTruncating(quaternion.W));
        }
#endif
        #endregion

        #region Indexer
        /// <summary>
        /// Доступ к компонентам кватерниона по индексу (0 — X, 1 — Y, 2 — Z, 3 — W).
        /// </summary>
        public TNumber this[int index]
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => index switch
            {
                0 => X,
                1 => Y,
                2 => Z,
                3 => W,
                _ => throw new ArgumentOutOfRangeException(nameof(index), "Индекс компонента Quaternion должен быть в диапазоне [0..3].")
            };
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Поворот трехмерного вектора кватернионом.
        /// </summary>
        /// <param name="vector">Исходный вектор.</param>
        /// <returns>Повернутый вектор.</returns>
        public Vector3<TNumber> TransformVector(in Vector3<TNumber> vector)
        {
            var qx = double.CreateChecked(X);
            var qy = double.CreateChecked(Y);
            var qz = double.CreateChecked(Z);
            var qw = double.CreateChecked(W);

            var vx = double.CreateChecked(vector.X);
            var vy = double.CreateChecked(vector.Y);
            var vz = double.CreateChecked(vector.Z);

            // t = 2 * cross(q.xyz, v)
            var tx = 2.0 * ((qy * vz) - (qz * vy));
            var ty = 2.0 * ((qz * vx) - (qx * vz));
            var tz = 2.0 * ((qx * vy) - (qy * vx));

            // v' = v + qw * t + cross(q.xyz, t)
            var rx = vx + (qw * tx) + ((qy * tz) - (qz * ty));
            var ry = vy + (qw * ty) + ((qz * tx) - (qx * tz));
            var rz = vz + (qw * tz) + ((qx * ty) - (qy * tx));

            return new Vector3<TNumber>(
                TNumber.CreateChecked(rx),
                TNumber.CreateChecked(ry),
                TNumber.CreateChecked(rz));
        }

        /// <summary>
        /// Извлечение оси и угла поворота (в градусах) из кватерниона.
        /// </summary>
        /// <param name="axis">Нормализованная ось поворота.</param>
        /// <param name="angle">Угол поворота в градусах [0, 360).</param>
        public void ToAxisAngle(out Vector3<TNumber> axis, out TNumber angle)
        {
            var norm = Normalized;
            var qx = double.CreateChecked(norm.X);
            var qy = double.CreateChecked(norm.Y);
            var qz = double.CreateChecked(norm.Z);
            var qw = Math.Clamp(double.CreateChecked(norm.W), -1.0, 1.0);

            var angleRad = 2.0 * Math.Acos(qw);
            var sinHalf = Math.Sqrt(Math.Max(0.0, 1.0 - (qw * qw)));

            if (sinHalf <= XMathConstants.ZeroTolerance_D)
            {
                axis = Vector3<TNumber>.UnitX;
                angle = TNumber.Zero;
            }
            else
            {
                var invSin = 1.0 / sinHalf;
                axis = new Vector3<TNumber>(
                    TNumber.CreateChecked(qx * invSin),
                    TNumber.CreateChecked(qy * invSin),
                    TNumber.CreateChecked(qz * invSin));
                angle = TNumber.CreateChecked(angleRad * XMathConstants.RadianToDegree_D);
            }
        }

        /// <summary>
        /// Преобразование кватерниона в углы Эйлера (X — Pitch, Y — Yaw, Z — Roll) в градусах.
        /// </summary>
        /// <returns>Вектор углов Эйлера в градусах.</returns>
        public Vector3<TNumber> ToEuler()
        {
            var norm = Normalized;
            var qx = double.CreateChecked(norm.X);
            var qy = double.CreateChecked(norm.Y);
            var qz = double.CreateChecked(norm.Z);
            var qw = double.CreateChecked(norm.W);

            // Pitch (X)
            var sinP = 2.0 * ((qw * qx) - (qy * qz));
            double pitchRad;
            if (Math.Abs(sinP) >= 1.0 - XMathConstants.ZeroTolerance_D)
            {
                pitchRad = Math.CopySign(Math.PI * 0.5, sinP);
            }
            else
            {
                pitchRad = Math.Asin(sinP);
            }

            // Yaw (Y)
            var sinY = 2.0 * ((qw * qy) + (qx * qz));
            var cosY = 1.0 - (2.0 * ((qx * qx) + (qy * qy)));
            var yawRad = Math.Atan2(sinY, cosY);

            // Roll (Z)
            var sinR = 2.0 * ((qw * qz) + (qx * qy));
            var cosR = 1.0 - (2.0 * ((qx * qx) + (qz * qz)));
            var rollRad = Math.Atan2(sinR, cosR);

            return new Vector3<TNumber>(
                TNumber.CreateChecked(pitchRad * XMathConstants.RadianToDegree_D),
                TNumber.CreateChecked(yawRad * XMathConstants.RadianToDegree_D),
                TNumber.CreateChecked(rollRad * XMathConstants.RadianToDegree_D));
        }

        /// <summary>
        /// Аппроксимация равенства значений кватернионов.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Approximately(in Quaternion<TNumber> other, TNumber epsilon)
        {
            return TNumber.Abs(X - other.X) <= epsilon &&
                   TNumber.Abs(Y - other.Y) <= epsilon &&
                   TNumber.Abs(Z - other.Z) <= epsilon &&
                   TNumber.Abs(W - other.W) <= epsilon;
        }

        /// <summary>
        /// Сериализация кватерниона в строку формата "X;Y;Z;W".
        /// </summary>
        public string SerializeToString()
        {
            return string.Create(CultureInfo.InvariantCulture, $"{X};{Y};{Z};{W}");
        }

        /// <summary>
        /// Деконструкция кватерниона на компоненты.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Deconstruct(out TNumber x, out TNumber y, out TNumber z, out TNumber w)
        {
            x = X;
            y = Y;
            z = Z;
            w = W;
        }
        #endregion

        #region Convert methods
        /// <summary>
        /// Преобразование в кватернион другого числового типа.
        /// </summary>
        /// <typeparam name="TTarget">Целевой числовой тип.</typeparam>
        /// <returns>Кватернион целевого типа.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Quaternion<TTarget> Cast<TTarget>() where TTarget : unmanaged, INumber<TTarget>
        {
            return new Quaternion<TTarget>(
                TTarget.CreateTruncating(X),
                TTarget.CreateTruncating(Y),
                TTarget.CreateTruncating(Z),
                TTarget.CreateTruncating(W));
        }

        /// <summary>
        /// Преобразование в четырехмерный вектор (X, Y, Z, W).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector4<TNumber> ToVector4() => new(X, Y, Z, W);
        #endregion
    }
    /**@}*/
}