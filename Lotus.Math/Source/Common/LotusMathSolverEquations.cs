using System;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace Lotus.Maths
{
    /** \addtogroup MathCommon
    *@{*/
    /// <summary>
    /// Статический класс, реализующий обобщённые численные и аналитические методы решения уравнений.
    /// </summary>
    public static class XMathSolverEquations
    {
        #region Linear & Quadratic equations
        /// <summary>
        /// Решение линейного уравнения ax + b = 0.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип коэффициентов.</typeparam>
        /// <param name="a">Коэффициент при x.</param>
        /// <param name="b">Свободный член.</param>
        /// <param name="x">Найденный корень уравнения (0, если решений нет или их бесконечно много).</param>
        /// <returns>
        /// -1 — решений нет (a == 0, b != 0);
        ///  0 — бесконечно много решений (a == 0, b == 0);
        ///  1 — один единственный корень.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int SolveLinearEquation<TNumber>(TNumber a, TNumber b, out double x)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var da = double.CreateChecked(a);
            var db = double.CreateChecked(b);

            if (Math.Abs(da) <= XMathConstants<TNumber>.ZeroTolerance)
            {
                x = 0.0;
                return Math.Abs(db) <= XMathConstants<TNumber>.ZeroTolerance ? 0 : -1;
            }

            x = -db / da;
            return 1;
        }

        /// <summary>
        /// Решение квадратного уравнения ax² + bx + c = 0.
        /// </summary>
        /// <remarks>
        /// Обрабатывает вырожденный случай a == 0 (сведение к линейному уравнению) и использует
        /// численно устойчивую формулу Виета для предотвращения потери точности при b² >> 4ac.
        /// </remarks>
        /// <typeparam name="TNumber">Числовой тип коэффициентов.</typeparam>
        /// <param name="a">Коэффициент при x².</param>
        /// <param name="b">Коэффициент при x.</param>
        /// <param name="c">Свободный член.</param>
        /// <param name="x1">Первый вещественный корень уравнения (меньший при двух корнях).</param>
        /// <param name="x2">Второй вещественный корень уравнения (больший при двух корнях).</param>
        /// <returns>
        /// -1 — вещественных корней нет (или бесконечно много при a = b = c = 0);
        ///  0 — один вещественный корень (кратный или линейный);
        ///  1 — два различных вещественных корня.
        /// </returns>
        public static int SolveQuadraticEquation<TNumber>(TNumber a, TNumber b, TNumber c, out double x1, out double x2)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var da = double.CreateChecked(a);
            var db = double.CreateChecked(b);
            var dc = double.CreateChecked(c);

            // Вырожденный случай: линейное уравнение bx + c = 0
            if (Math.Abs(da) <= XMathConstants<TNumber>.ZeroTolerance)
            {
                var linearStatus = SolveLinearEquation(db, dc, out x1);
                if (linearStatus == 1)
                {
                    x2 = x1;
                    return 0;
                }

                x1 = 0.0;
                x2 = 0.0;
                return -1;
            }

            // Дискриминант
            var d = (db * db) - (4.0 * da * dc);

            if (Math.Abs(d) <= XMathConstants<TNumber>.ZeroTolerance)
            {
                x1 = -db / (2.0 * da);
                x2 = x1;
                return 0;
            }

            if (d < 0.0)
            {
                x1 = 0.0;
                x2 = 0.0;
                return -1;
            }

            // Численно устойчивый расчёт корней (исключает катастрофическую потерю значащих цифр при -b ± sqrt(D))
            var sqrtD = Math.Sqrt(d);
            var q = -0.5 * (db + Math.CopySign(sqrtD, db));

            var r1 = q / da;
            var r2 = Math.Abs(q) > XMathConstants<TNumber>.ZeroTolerance ? dc / q : (-db + sqrtD) / (2.0 * da);

            if (r1 <= r2)
            {
                x1 = r1;
                x2 = r2;
            }
            else
            {
                x1 = r2;
                x2 = r1;
            }

            return 1;
        }
        #endregion

        #region Cubic & Biquadratic equations
        /// <summary>
        /// Решение кубического уравнения ax³ + bx² + cx + d = 0 (метод Виета-Кардано).
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип коэффициентов.</typeparam>
        /// <param name="a">Коэффициент при x³.</param>
        /// <param name="b">Коэффициент при x².</param>
        /// <param name="c">Коэффициент при x.</param>
        /// <param name="d">Свободный член.</param>
        /// <param name="x1">Первый вещественный корень.</param>
        /// <param name="x2">Второй вещественный корень (если существует).</param>
        /// <param name="x3">Третий вещественный корень (если существует).</param>
        /// <returns>Количество найденных вещественных корней (от 0 до 3).</returns>
        public static int SolveCubicEquation<TNumber>(TNumber a, TNumber b, TNumber c, TNumber d,
            out double x1, out double x2, out double x3)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var da = double.CreateChecked(a);
            var db = double.CreateChecked(b);
            var dc = double.CreateChecked(c);
            var dd = double.CreateChecked(d);

            x1 = 0.0;
            x2 = 0.0;
            x3 = 0.0;

            // Сведение к квадратному уравнению при a == 0
            if (Math.Abs(da) <= XMathConstants<TNumber>.ZeroTolerance)
            {
                var quadStatus = SolveQuadraticEquation(db, dc, dd, out x1, out x2);
                return quadStatus switch
                {
                    0 => 1,
                    1 => 2,
                    _ => 0
                };
            }

            // Приведение к каноническому виду t³ + p*t + q = 0, где x = t - b / (3a)
            var invA = 1.0 / da;
            var a1 = db * invA;
            var a2 = dc * invA;
            var a3 = dd * invA;

            var a1Sqr = a1 * a1;
            var p = (3.0 * a2 - a1Sqr) / 3.0;
            var q = ((2.0 * a1Sqr * a1) - (9.0 * a1 * a2) + (27.0 * a3)) / 27.0;

            var halfQ = q * 0.5;
            var thirdP = p / 3.0;
            var discriminant = (halfQ * halfQ) + (thirdP * thirdP * thirdP);
            var offset = a1 / 3.0;

            if (Math.Abs(discriminant) <= XMathConstants<TNumber>.ZeroTolerance)
            {
                if (Math.Abs(halfQ) <= XMathConstants<TNumber>.ZeroTolerance)
                {
                    // Тройной вещественный корень
                    x1 = -offset;
                    x2 = x1;
                    x3 = x1;
                    return 1;
                }

                // Один однократный и один двукратный вещественный корень
                var u = Math.Cbrt(-halfQ);
                var r1 = (2.0 * u) - offset;
                var r2 = -u - offset;

                if (r1 <= r2)
                {
                    x1 = r1;
                    x2 = r2;
                }
                else
                {
                    x1 = r2;
                    x2 = r1;
                }

                return 2;
            }

            if (discriminant > 0.0)
            {
                // Один вещественный корень (формула Кардано через Cbrt)
                var sqrtDisc = Math.Sqrt(discriminant);
                var u = Math.Cbrt(-halfQ + sqrtDisc);
                var v = Math.Cbrt(-halfQ - sqrtDisc);
                x1 = (u + v) - offset;
                return 1;
            }
            else
            {
                // Три различных вещественных корня (тригонометрическая формула Виета)
                var r = Math.Sqrt(-thirdP * thirdP * thirdP);
                var cosPhi = Math.Clamp(-halfQ / r, -1.0, 1.0);
                var phi = Math.Acos(cosPhi);
                var twoSqrtNegThirdP = 2.0 * Math.Sqrt(-thirdP);

                var r1 = (twoSqrtNegThirdP * Math.Cos(phi / 3.0)) - offset;
                var r2 = (twoSqrtNegThirdP * Math.Cos((phi + (2.0 * Math.PI)) / 3.0)) - offset;
                var r3 = (twoSqrtNegThirdP * Math.Cos((phi + (4.0 * Math.PI)) / 3.0)) - offset;

                // Сортировка корней по возрастанию x1 <= x2 <= x3
                if (r1 > r2) (r1, r2) = (r2, r1);
                if (r2 > r3) (r2, r3) = (r3, r2);
                if (r1 > r2) (r1, r2) = (r2, r1);

                x1 = r1;
                x2 = r2;
                x3 = r3;
                return 3;
            }
        }

        /// <summary>
        /// Решение биквадратного уравнения ax⁴ + bx² + c = 0.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип коэффициентов.</typeparam>
        /// <param name="a">Коэффициент при x⁴.</param>
        /// <param name="b">Коэффициент при x².</param>
        /// <param name="c">Свободный член.</param>
        /// <param name="roots">Буфер для записи найденных вещественных корней (длиной не менее 4).</param>
        /// <returns>Количество найденных вещественных корней (от 0 до 4).</returns>
        public static int SolveBiquadraticEquation<TNumber>(TNumber a, TNumber b, TNumber c, Span<double> roots)
            where TNumber : unmanaged, INumber<TNumber>
        {
            if (roots.Length < 4)
            {
                throw new ArgumentException("Длина буфера корней должна быть не менее 4.", nameof(roots));
            }

            var quadStatus = SolveQuadraticEquation(a, b, c, out var t1, out var t2);
            if (quadStatus < 0)
            {
                return 0;
            }

            var count = 0;

            static void AddRootsForT(double t, Span<double> buffer, ref int currentCount)
            {
                if (Math.Abs(t) <= XMathConstants<TNumber>.ZeroTolerance)
                {
                    buffer[currentCount++] = 0.0;
                }
                else if (t > 0.0)
                {
                    var s = Math.Sqrt(t);
                    buffer[currentCount++] = -s;
                    buffer[currentCount++] = s;
                }
            }

            AddRootsForT(t1, roots, ref count);
            if (quadStatus == 1 && Math.Abs(t2 - t1) > XMathConstants<TNumber>.ZeroTolerance)
            {
                AddRootsForT(t2, roots, ref count);
            }

            roots[..count].Sort();
            return count;
        }
        #endregion

        #region Systems of linear equations (SLAE)
        /// <summary>
        /// Решение системы двух линейных уравнений с двумя неизвестными (метод Крамера):
        /// a1*x + b1*y = c1
        /// a2*x + b2*y = c2.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип коэффициентов.</typeparam>
        /// <returns><c>true</c>, если система имеет единственное решение; иначе <c>false</c> (вырожденная система).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool SolveLinearSystem2x2<TNumber>(
            TNumber a1, TNumber b1, TNumber c1,
            TNumber a2, TNumber b2, TNumber c2,
            out double x, out double y)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var da1 = double.CreateChecked(a1);
            var db1 = double.CreateChecked(b1);
            var dc1 = double.CreateChecked(c1);
            var da2 = double.CreateChecked(a2);
            var db2 = double.CreateChecked(b2);
            var dc2 = double.CreateChecked(c2);

            var det = (da1 * db2) - (db1 * da2);
            if (Math.Abs(det) <= XMathConstants<TNumber>.ZeroTolerance)
            {
                x = 0.0;
                y = 0.0;
                return false;
            }

            var invDet = 1.0 / det;
            x = ((dc1 * db2) - (db1 * dc2)) * invDet;
            y = ((da1 * dc2) - (dc1 * da2)) * invDet;
            return true;
        }

        /// <summary>
        /// Решение системы трёх линейных уравнений с тремя неизвестными (метод Крамера):
        /// a1*x + b1*y + c1*z = d1
        /// a2*x + b2*y + c2*z = d2
        /// a3*x + b3*y + c3*z = d3.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип коэффициентов.</typeparam>
        /// <returns><c>true</c>, если система имеет единственное решение; иначе <c>false</c> (вырожденная система).</returns>
        public static bool SolveLinearSystem3x3<TNumber>(
            TNumber a1, TNumber b1, TNumber c1, TNumber d1,
            TNumber a2, TNumber b2, TNumber c2, TNumber d2,
            TNumber a3, TNumber b3, TNumber c3, TNumber d3,
            out double x, out double y, out double z)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var m11 = double.CreateChecked(a1); var m12 = double.CreateChecked(b1); var m13 = double.CreateChecked(c1); var r1 = double.CreateChecked(d1);
            var m21 = double.CreateChecked(a2); var m22 = double.CreateChecked(b2); var m23 = double.CreateChecked(c2); var r2 = double.CreateChecked(d2);
            var m31 = double.CreateChecked(a3); var m32 = double.CreateChecked(b3); var m33 = double.CreateChecked(c3); var r3 = double.CreateChecked(d3);

            var c11 = (m22 * m33) - (m23 * m32);
            var c12 = -((m21 * m33) - (m23 * m31));
            var c13 = (m21 * m32) - (m22 * m31);

            var det = (m11 * c11) + (m12 * c12) + (m13 * c13);
            if (Math.Abs(det) <= XMathConstants<TNumber>.ZeroTolerance)
            {
                x = 0.0;
                y = 0.0;
                z = 0.0;
                return false;
            }

            var detX = (r1 * c11)
                     - (m12 * ((r2 * m33) - (m23 * r3)))
                     + (m13 * ((r2 * m32) - (m22 * r3)));

            var detY = (m11 * ((r2 * m33) - (m23 * r3)))
                     - (r1 * ((m21 * m33) - (m23 * m31)))
                     + (m13 * ((m21 * r3) - (r2 * m31)));

            var detZ = (m11 * ((m22 * r3) - (r2 * m32)))
                     - (m12 * ((m21 * r3) - (r2 * m31)))
                     + (r1 * c13);

            var invDet = 1.0 / det;
            x = detX * invDet;
            y = detY * invDet;
            z = detZ * invDet;
            return true;
        }
        #endregion

        #region Numerical root finding
        /// <summary>
        /// Численный поиск корня уравнения f(x) = 0 на отрезке [left, right] методом бисекции (деления пополам).
        /// </summary>
        /// <param name="func">Непрерывная функция f(x).</param>
        /// <param name="left">Левая граница отрезка (знаки f(left) и f(right) должны быть противоположны).</param>
        /// <param name="right">Правая граница отрезка.</param>
        /// <param name="root">Найденный корень уравнения.</param>
        /// <param name="tolerance">Точность поиска корня.</param>
        /// <param name="maxIterations">Максимальное число итераций.</param>
        /// <returns><c>true</c>, если корень успешно найден; иначе <c>false</c>.</returns>
        public static bool TryFindRootBisection(Func<double, double> func, double left, double right,
            out double root, double tolerance = XMathConstants.ZeroTolerance_D, int maxIterations = 100)
        {
            ArgumentNullException.ThrowIfNull(func);

            var fLeft = func(left);
            var fRight = func(right);

            if (Math.Abs(fLeft) <= tolerance)
            {
                root = left;
                return true;
            }

            if (Math.Abs(fRight) <= tolerance)
            {
                root = right;
                return true;
            }

            if (Math.Sign(fLeft) == Math.Sign(fRight))
            {
                root = 0.0;
                return false;
            }

            var a = left;
            var b = right;

            for (var i = 0; i < maxIterations; i++)
            {
                var mid = a + ((b - a) * 0.5);
                var fMid = func(mid);

                if (Math.Abs(fMid) <= tolerance || Math.Abs(b - a) * 0.5 <= tolerance)
                {
                    root = mid;
                    return true;
                }

                if (Math.Sign(fLeft) == Math.Sign(fMid))
                {
                    a = mid;
                    fLeft = fMid;
                }
                else
                {
                    b = mid;
                }
            }

            root = a + ((b - a) * 0.5);
            return true;
        }

        /// <summary>
        /// Численный поиск корня уравнения f(x) = 0 методом Ньютона-Рафсона (методом касательных).
        /// </summary>
        /// <param name="func">Функция f(x).</param>
        /// <param name="derivative">Производная функции f'(x).</param>
        /// <param name="initialGuess">Начальное приближение x₀.</param>
        /// <param name="root">Найденный корень уравнения.</param>
        /// <param name="tolerance">Точность поиска корня.</param>
        /// <param name="maxIterations">Максимальное число итераций.</param>
        /// <returns><c>true</c>, если метод сошёлся к корню; иначе <c>false</c>.</returns>
        public static bool TryFindRootNewton(Func<double, double> func, Func<double, double> derivative,
            double initialGuess, out double root, double tolerance = XMathConstants.ZeroTolerance_D, int maxIterations = 64)
        {
            ArgumentNullException.ThrowIfNull(func);
            ArgumentNullException.ThrowIfNull(derivative);

            var x = initialGuess;

            for (var i = 0; i < maxIterations; i++)
            {
                var fx = func(x);
                if (Math.Abs(fx) <= tolerance)
                {
                    root = x;
                    return true;
                }

                var dfx = derivative(x);
                if (Math.Abs(dfx) <= XMathConstants.ZeroTolerance_D)
                {
                    root = x;
                    return false;
                }

                var nextX = x - (fx / dfx);
                if (Math.Abs(nextX - x) <= tolerance)
                {
                    root = nextX;
                    return true;
                }

                x = nextX;
            }

            root = x;
            return Math.Abs(func(x)) <= tolerance;
        }
        #endregion
    }
    /**@}*/
}