using System;
using System.Globalization;
using System.Numerics;
using System.Text;

namespace Lotus.Maths
{
    /** \addtogroup MathCommon
    *@{*/
    /// <summary>
    /// Статический класс, реализующий математические константы и шкалу допусков точности (IEEE 754).
    /// </summary>
    public static class XMathConstants
    {
        #region Precision & Tolerances (Шкала допусков точности)
        /// <summary>
        /// Порог нуля для чисел двойной точности (1e-9).
        /// </summary>
        /// <remarks>
        /// Где применять: защита от деления на ноль (<c>IsZero</c>, <c>InvSqrt</c>, нормализация векторов),
        /// проверка вырожденности матриц (<c>Determinant</c>) и параллельности осей в 3D-геометрии.
        /// </remarks>
        public const double ZeroTolerance_D = 1e-9;

        /// <summary>
        /// Порог нуля для чисел одинарной точности (1e-6f).
        /// </summary>
        /// <remarks>
        /// Где применять: защита от деления на ноль (<c>IsZero</c>, <c>InvSqrt</c>, нормализация векторов),
        /// проверка вырожденности матриц (<c>Determinant</c>) и отсечение микро-полигонов (меньше 1 мкм при масштабе 1 юнит = 1 м).
        /// </remarks>
        public const float ZeroTolerance_F = 1e-6f;

        /// <summary>
        /// Порог нуля для квадратов длин, расстояний и площадей в двойной точности (1e-18).
        /// </summary>
        /// <remarks>
        /// Где применять: сравнение квадратов величин (<c>SqrLength</c>, <c>SqrDistance</c>, скалярное произведение),
        /// чтобы избежать лишнего извлечения квадратного корня без потери точности.
        /// </remarks>
        public const double ZeroToleranceSqr_D = 1e-18;

        /// <summary>
        /// Порог нуля для квадратов длин, расстояний и площадей в одинарной точности (1e-12f).
        /// </summary>
        /// <remarks>
        /// Где применять: сравнение квадратов длин (<c>SqrLength</c>, <c>SqrDistance</c>).
        /// Обычный <see cref="ZeroTolerance_F"/> (1e-6f) для квадратов слишком велик, так как отбрасывает векторы длиной до 0.001f (1 мм).
        /// </remarks>
        public const float ZeroToleranceSqr_F = 1e-12f;

        /// <summary>
        /// Рабочий геометрический эпсилон для чисел двойной точности (1e-7).
        /// </summary>
        /// <remarks>
        /// Где применять: приближённое сравнение координат (<c>Approximately</c>), проверка попадания точки на плоскость,
        /// прямую или грань после цепочки матричных трансформаций и тригонометрических вычислений.
        /// </remarks>
        public const double Epsilon_D = 1e-7;

        /// <summary>
        /// Рабочий геометрический эпсилон для чисел одинарной точности (1e-5f).
        /// </summary>
        /// <remarks>
        /// Где применять: приближённое сравнение векторов, кватернионов и углов (<c>Approximately</c>),
        /// рейкасты (пересечения лучей с треугольниками и AABB) и сшивка вершин мешей.
        /// </remarks>
        public const float Epsilon_F = 1e-5f;

        /// <summary>
        /// Грубый пользовательский допуск для чисел двойной точности (1e-3).
        /// </summary>
        /// <remarks>
        /// Где применять: интерфейс пользователя (UI), слайдеры, инспекторы свойств,
        /// визуальная привязка к сетке (snapping) и сравнение значений с округлением до миллиметров/тысячных.
        /// </remarks>
        public const double Epsilon3_D = 1e-3;

        /// <summary>
        /// Грубый пользовательский допуск для чисел одинарной точности (1e-3f).
        /// </summary>
        /// <remarks>
        /// Где применять: интерфейс пользователя (UI), слайдеры, гизмо в редакторе,
        /// анимационные переходы и визуальная остановка объектов (например, завершение твина).
        /// </remarks>
        public const float Epsilon3_F = 1e-3f;
        #endregion

        #region Angle conversion (Преобразование углов)
        /// <summary>
        /// Коэффициент для преобразования радианов в градусы (180 / π) с полной точностью double.
        /// </summary>
        /// <remarks>
        /// Где применять: перевод результатов тригонометрических функций (<c>Atan2</c>, <c>Acos</c>, <c>Asin</c>) в градусы для UI и инспектора.
        /// </remarks>
        public const double RadianToDegree_D = 180.0 / Math.PI;

        /// <summary>
        /// Коэффициент для преобразования радианов в градусы (180 / π) с точностью float.
        /// </summary>
        /// <remarks>
        /// Где применять: перевод радианов в градусы в 3D-рендеринге, шейдерных параметрах и компонентах Unity.
        /// </remarks>
        public const float RadianToDegree_F = 180.0f / MathF.PI;

        /// <summary>
        /// Коэффициент для преобразования градусов в радианы (π / 180) с полной точностью double.
        /// </summary>
        /// <remarks>
        /// Где применять: подготовка углов, заданных пользователем в градусах, перед передачей в <c>Math.Sin</c>, <c>Math.Cos</c> и матрицы поворота.
        /// </remarks>
        public const double DegreeToRadian_D = Math.PI / 180.0;

        /// <summary>
        /// Коэффициент для преобразования градусов в радианы (π / 180) с точностью float.
        /// </summary>
        /// <remarks>
        /// Где применять: подготовка углов в градусах перед передачей в <c>MathF.Sin</c>, <c>MathF.Cos</c>, кватернионы и матрицы <c>float</c>.
        /// </remarks>
        public const float DegreeToRadian_F = MathF.PI / 180.0f;
        #endregion

        #region Logarithmic & Exponential constants (Экспонента и логарифмы)
        /// <summary>
        /// Число Эйлера (e) с полной точностью double.
        /// </summary>
        /// <remarks>
        /// Где применять: экспоненциальное затухание, расчёт кривых роста, функция Гаусса и физические симуляции.
        /// </remarks>
        public const double Exponent_D = Math.E;

        /// <summary>
        /// Число Эйлера (e) с точностью float.
        /// </summary>
        /// <remarks>
        /// Где применять: шейдерные эффекты затухания, плавное демпфирование камеры и частиц.
        /// </remarks>
        public const float Exponent_F = MathF.E;

        /// <summary>
        /// Двоичный логарифм числа e: Log2(e).
        /// </summary>
        /// <remarks>
        /// Где применять: быстрая замена натуральной экспоненты через степень двойки (<c>Math.Pow(2, x * Log2E)</c>) и расчёт мип-уровней текстур.
        /// </remarks>
        public const double Log2E_D = 1.44269504088896340736;

        /// <summary>
        /// Двоичный логарифм числа e: Log2(e) с точностью float.
        /// </summary>
        /// <remarks>
        /// Где применять: расчёт уровней детализации (LOD / MipMap) и оптимизация экспоненциальных кривых.
        /// </remarks>
        public const float Log2E_F = 1.44269504f;

        /// <summary>
        /// Десятичный логарифм числа e: Log10(e).
        /// </summary>
        /// <remarks>
        /// Где применять: перевод натуральных логарифмов в десятичные (децибелы звука, логарифмические шкалы графиков).
        /// </remarks>
        public const double Log10E_D = 0.43429448190325182765;

        /// <summary>
        /// Десятичный логарифм числа e: Log10(e) с точностью float.
        /// </summary>
        /// <remarks>
        /// Где применять: перевод натуральных логарифмов в десятичные для аудио-микшеров и UI-шкал.
        /// </remarks>
        public const float Log10E_F = 0.43429448f;

        /// <summary>
        /// Натуральный логарифм числа 2: Ln(2).
        /// </summary>
        /// <remarks>
        /// Где применять: расчёт периода полураспада, октав в процедурном шуме (Perlin/Simplex noise) и экспоненциального сглаживания.
        /// </remarks>
        public const double Ln2_D = 0.69314718055994530942;

        /// <summary>
        /// Натуральный логарифм числа 2: Ln(2) с точностью float.
        /// </summary>
        /// <remarks>
        /// Где применять: генерация октав процедурного шума и фрейм-независимое сглаживание (<c>1 - exp(-lambda * dt)</c>).
        /// </remarks>
        public const float Ln2_F = 0.69314718f;

        /// <summary>
        /// Натуральный логарифм числа 10: Ln(10).
        /// </summary>
        /// <remarks>
        /// Где применять: перевод значений из десятичных степеней в натуральные экспоненты.
        /// </remarks>
        public const double Ln10_D = 2.30258509299404568402;

        /// <summary>
        /// Натуральный логарифм числа 10: Ln(10) с точностью float.
        /// </summary>
        /// <remarks>
        /// Где применять: перевод значений из десятичных степеней в натуральные экспоненты в расчётах одинарной точности.
        /// </remarks>
        public const float Ln10_F = 2.30258509f;
        #endregion

        #region Pi constants (Константы числа π)
        /// <summary>
        /// Полный оборот окружности: 2π (Tau) с полной точностью double.
        /// </summary>
        /// <remarks>
        /// Где применять: нормализация углов в радианах в диапазоне [0, 2π), генерация замкнутых контуров, окружностей и сфер.
        /// </remarks>
        public const double PI2_D = Math.Tau;

        /// <summary>
        /// Полный оборот окружности: 2π (Tau) с точностью float.
        /// </summary>
        /// <remarks>
        /// Где применять: нормализация углов в радианах, периодические функции и генерация 3D-примитивов (цилиндры, торы, сферы).
        /// </remarks>
        public const float PI2_F = MathF.Tau;

        /// <summary>
        /// Число π (180°) с полной точностью double.
        /// </summary>
        /// <remarks>
        /// Где применять: высокоточные геометрические расчёты площадей, объёмов, дуг и нормализация углов в диапазоне (-π, π].
        /// </remarks>
        public const double PI_D = Math.PI;

        /// <summary>
        /// Число π (180°) с точностью float.
        /// </summary>
        /// <remarks>
        /// Где применять: базовые тригонометрические расчёты и повороты на 180° в 3D-графике.
        /// </remarks>
        public const float PI_F = MathF.PI;

        /// <summary>
        /// Половина числа π: π/2 (90°) с полной точностью double.
        /// </summary>
        /// <remarks>
        /// Где применять: ортогональные повороты на 90°, синусоидальная интерполяция (<c>Sinerp</c>/<c>Coserp</c>) и ограничение углов наклона камеры (Pitch).
        /// </remarks>
        public const double PI_2_D = Math.PI / 2.0;

        /// <summary>
        /// Половина числа π: π/2 (90°) с точностью float.
        /// </summary>
        /// <remarks>
        /// Где применять: ограничение вертикального угла обзора камеры (±90°), ортогональные проекции и интерполяция.
        /// </remarks>
        public const float PI_2_F = MathF.PI / 2.0f;

        /// <summary>
        /// Треть числа π: π/3 (60°) с полной точностью double.
        /// </summary>
        /// <remarks>
        /// Где применять: построение правильных треугольников, гексагональных сеток (Hex-grids) и кубических уравнений (метод Виета).
        /// </remarks>
        public const double PI_3_D = Math.PI / 3.0;

        /// <summary>
        /// Треть числа π: π/3 (60°) с точностью float.
        /// </summary>
        /// <remarks>
        /// Где применять: гексагональные карты, секторы обзора 60° и равносторонние примитивы.
        /// </remarks>
        public const float PI_3_F = MathF.PI / 3.0f;

        /// <summary>
        /// Четверть числа π: π/4 (45°) с полной точностью double.
        /// </summary>
        /// <remarks>
        /// Где применять: диагональные направления, стандартный угол обзора камеры (FOV 45°/90°) и изометрические проекции.
        /// </remarks>
        public const double PI_4_D = Math.PI / 4.0;

        /// <summary>
        /// Четверть числа π: π/4 (45°) с точностью float.
        /// </summary>
        /// <remarks>
        /// Где применять: стандартные углы обзора камер (FOV), диагональные отсечения и конусы света.
        /// </remarks>
        public const float PI_4_F = MathF.PI / 4.0f;

        /// <summary>
        /// Шестая часть числа π: π/6 (30°) с полной точностью double.
        /// </summary>
        /// <remarks>
        /// Где применять: гексагональные сетки (угол поворота вершины), радиальные шкалы и тригонометрические таблицы.
        /// </remarks>
        public const double PI_6_D = Math.PI / 6.0;

        /// <summary>
        /// Шестая часть числа π: π/6 (30°) с точностью float.
        /// </summary>
        /// <remarks>
        /// Где применять: гексагональные сетки, узкие конусы прожекторов и UI-циферблаты.
        /// </remarks>
        public const float PI_6_F = MathF.PI / 6.0f;

        /// <summary>
        /// Квадратный корень из 2 (√2) с полной точностью double.
        /// </summary>
        /// <remarks>
        /// Где применять: длина диагонали единичного квадрата, нормализация диагональных векторов и размер описанной окружности квадрата.
        /// </remarks>
        public const double Sqrt2_D = 1.41421356237309504880;

        /// <summary>
        /// Квадратный корень из 2 (√2) с точностью float.
        /// </summary>
        /// <remarks>
        /// Где применять: диагональные сдвиги на 2D/3D сетках и вычисление радиуса описанной сферы куба.
        /// </remarks>
        public const float Sqrt2_F = 1.41421356f;

        /// <summary>
        /// Обратный квадратный корень из 2 (1/√2 = √2/2) с полной точностью double.
        /// </summary>
        /// <remarks>
        /// Где применять: компоненты единичного вектора под углом 45° (<c>sin(45°) = cos(45°)</c>) и кватернионы поворота на 90°.
        /// </remarks>
        public const double InvSqrt2_D = 0.70710678118654752440;

        /// <summary>
        /// Обратный квадратный корень из 2 (1/√2 = √2/2) с точностью float.
        /// </summary>
        /// <remarks>
        /// Где применять: быстрая нормализация диагональных направлений и построение кватернионов поворота на 90°.
        /// </remarks>
        public const float InvSqrt2_F = 0.70710678f;

        /// <summary>
        /// Квадратный корень из 3 (√3) с полной точностью double.
        /// </summary>
        /// <remarks>
        /// Где применять: высота равностороннего треугольника, диагональ единичного куба и расчёты гексагональных сеток.
        /// </remarks>
        public const double Sqrt3_D = 1.73205080756887729353;

        /// <summary>
        /// Квадратный корень из 3 (√3) с точностью float.
        /// </summary>
        /// <remarks>
        /// Где применять: гексагональные сетки, правильные тетраэдры и ограничивающие сферы кубов.
        /// </remarks>
        public const float Sqrt3_F = 1.73205081f;
        #endregion
    }

    /// <summary>
    /// Обобщённый статический класс допусков точности для Generic Math (<typeparamref name="TNumber"/>).
    /// </summary>
    /// <typeparam name="TNumber">Числовой тип.</typeparam>
    /// <remarks>
    /// Автоматически подбирает оптимальный порог точности под конкретный тип (<c>float</c>, <c>double</c>, <c>Half</c>, целые числа).
    /// JIT-компилятор .NET 10 сворачивает обращения к полям этого класса в константы на этапе компиляции.
    /// </remarks>
    public static class XMathConstants<TNumber>
        where TNumber : unmanaged, INumber<TNumber>
    {
        #region Fields
        /// <summary>
        /// Порог нуля для типа <typeparamref name="TNumber"/> (1e-6 для float, 1e-9 для double, 0 для целых типов).
        /// </summary>
        /// <remarks>
        /// Где применять: в обобщённых методах для проверки деления на ноль (<c>IsZero</c>, <c>InvSqrt</c>, нормализация).
        /// </remarks>
        public static readonly double ZeroTolerance = GetZeroTolerance();

        /// <summary>
        /// Порог нуля для квадратов длин и площадей типа <typeparamref name="TNumber"/> (1e-12 для float, 1e-18 для double, 0 для целых типов).
        /// </summary>
        /// <remarks>
        /// Где применять: в обобщённых геометрических структурах при сравнении <c>SqrLength</c> и <c>SqrDistance</c>.
        /// </remarks>
        public static readonly double ZeroToleranceSqr = GetZeroToleranceSqr();

        /// <summary>
        /// Рабочий геометрический эпсилон для типа <typeparamref name="TNumber"/> (1e-5 для float, 1e-7 для double, 0 для целых типов).
        /// </summary>
        /// <remarks>
        /// Где применять: в обобщённых методах <c>Approximately</c> и проверках попадания точек на геометрические примитивы.
        /// </remarks>
        public static readonly double Epsilon = GetEpsilon();

        /// <summary>
        /// Грубый пользовательский допуск (1e-3 для дробных типов, 0 для целых типов).
        /// </summary>
        /// <remarks>
        /// Где применять: для UI, слайдеров и визуальной привязки к сетке в обобщённых компонентах.
        /// </remarks>
        public static readonly double Epsilon3 = GetEpsilon3();
        #endregion

        #region Methods
        /// <summary>
        /// Получение порога нуля для типа <typeparamref name="TNumber"/>.
        /// </summary>
        /// <returns>Порог нуля для типа <typeparamref name="TNumber"/>.</returns>
        private static double GetZeroTolerance()
        {
            if (typeof(TNumber) == typeof(float)) return XMathConstants.ZeroTolerance_F;
            if (typeof(TNumber) == typeof(double) || typeof(TNumber) == typeof(decimal)) return XMathConstants.ZeroTolerance_D;
            if (typeof(TNumber) == typeof(Half)) return 1e-3;
            return 0.0;
        }

        /// <summary>
        /// Получение порога нуля для квадратов длин и площадей типа <typeparamref name="TNumber"/>.
        /// </summary>
        /// <returns>Порог нуля для квадратов длин и площадей типа <typeparamref name="TNumber"/>.</returns>
        private static double GetZeroToleranceSqr()
        {
            if (typeof(TNumber) == typeof(float)) return XMathConstants.ZeroToleranceSqr_F;
            if (typeof(TNumber) == typeof(double) || typeof(TNumber) == typeof(decimal)) return XMathConstants.ZeroToleranceSqr_D;
            if (typeof(TNumber) == typeof(Half)) return 1e-6;
            return 0.0;
        }

        /// <summary>
        /// Получение рабочего геометрического эпсилона для типа <typeparamref name="TNumber"/>.
        /// </summary>
        /// <returns>Рабочий геометрический эпсилон для типа <typeparamref name="TNumber"/>.</returns>
        private static double GetEpsilon()
        {
            if (typeof(TNumber) == typeof(float)) return XMathConstants.Epsilon_F;
            if (typeof(TNumber) == typeof(double) || typeof(TNumber) == typeof(decimal)) return XMathConstants.Epsilon_D;
            if (typeof(TNumber) == typeof(Half)) return 1e-2;
            return 0.0;
        }

        /// <summary>
        /// Получение грубого пользовательского допуска для типа <typeparamref name="TNumber"/>.
        /// </summary>
        /// <returns>Грубый пользовательский допуска для типа <typeparamref name="TNumber"/>.</returns>
        private static double GetEpsilon3()
        {
            if (typeof(TNumber) == typeof(float)) return XMathConstants.Epsilon3_F;
            if (typeof(TNumber) == typeof(double) || typeof(TNumber) == typeof(decimal)) return XMathConstants.Epsilon3_D;
            if (typeof(TNumber) == typeof(Half)) return 1e-2;
            return 0.0;
        }
        #endregion
    }
    /**@}*/
}