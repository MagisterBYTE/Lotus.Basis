using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Lotus.Maths
{
    /**
     * \defgroup MathGeometry2D Подсистема 2D геометрии
     * \ingroup Math
     * \brief Подсистема 2D геометрии реализует работу с геометрическими данными в 2D пространстве.
     * \details Сюда входит математические структуры данных для работы в 2D пространстве, алгоритмы поиска и нахождения 
        ближайших точек проекции, пересечения и вычисления дистанции для основных геометрических тел/примитивов.
     * @{
     */
    /// <summary>
    /// Тип пересечения в 2D-пространстве.
    /// </summary>
    public enum TIntersectType2D
    {
        /// <summary>
        /// Пересечения нет.
        /// </summary>
        None,

        /// <summary>
        /// Линии, лучи или отрезки параллельны / коллинеарны.
        /// </summary>
        Parallel,

        /// <summary>
        /// Пересечение представляет собой одну точку.
        /// </summary>
        Point,

        /// <summary>
        /// Пересечение представляет собой отрезок, образованный двумя точками.
        /// </summary>
        Segment
    }

    /// <summary>
    /// Обобщённая структура для хранения информации о пересечении в 2D-пространстве.
    /// </summary>
    /// <typeparam name="TNumber">Числовой тип координат.</typeparam>
    [Serializable]
    [StructLayout(LayoutKind.Sequential)]
    public readonly struct TIntersectHit2D<TNumber> : IEquatable<TIntersectHit2D<TNumber>>
        where TNumber : unmanaged, INumber<TNumber>
    {
        #region Static methods
        /// <summary>
        /// Нет пересечения.
        /// </summary>
        public static TIntersectHit2D<TNumber> None() => new(TIntersectType2D.None, Vector2<TNumber>.Zero, TNumber.Zero, Vector2<TNumber>.Zero, default);

        /// <summary>
        /// Линии или лучи параллельны / совпадают.
        /// </summary>
        public static TIntersectHit2D<TNumber> Parallel() => new(TIntersectType2D.Parallel, Vector2<TNumber>.Zero, TNumber.Zero, Vector2<TNumber>.Zero, default);

        /// <summary>
        /// Пересечение в одной точке.
        /// </summary>
        public static TIntersectHit2D<TNumber> Point(in Vector2<TNumber> point, TNumber distance = default)
            => new(TIntersectType2D.Point, point, distance, Vector2<TNumber>.Zero, TNumber.Zero);

        /// <summary>
        /// Пересечение по отрезку (две точки пересечения).
        /// </summary>
        public static TIntersectHit2D<TNumber> Segment(in Vector2<TNumber> point1, in Vector2<TNumber> point2,
            TNumber distance1 = default, TNumber distance2 = default)
            => new(TIntersectType2D.Segment, point1, distance1, point2, distance2);
        #endregion

        #region Fields
        /// <summary>
        /// Тип пересечения.
        /// </summary>
        public readonly TIntersectType2D IntersectType;

        /// <summary>
        /// Первая точка пересечения.
        /// </summary>
        public readonly Vector2<TNumber> Point1;

        /// <summary>
        /// Первая дистанция (параметр вдоль луча/прямой).
        /// </summary>
        public readonly TNumber Distance1;

        /// <summary>
        /// Вторая точка пересечения.
        /// </summary>
        public readonly Vector2<TNumber> Point2;

        /// <summary>
        /// Вторая дистанция (параметр вдоль луча/прямой).
        /// </summary>
        public readonly TNumber Distance2;
        #endregion

        #region Properties
        /// <summary>
        /// Признак наличия пересечения (точка, отрезок или совпадение параллельных прямых).
        /// </summary>
        public bool HasIntersection => IntersectType != TIntersectType2D.None;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует информацию о пересечении.
        /// </summary>
        /// <param name="intersectType">Тип пересечения.</param>
        /// <param name="point1">Первая точка пересечения.</param>
        /// <param name="distance1">Первая дистанция (параметр вдоль луча/прямой).</param>
        /// <param name="point2">Вторая точка пересечения.</param>
        /// <param name="distance2">Вторая дистанция (параметр вдоль луча/прямой).</param>
        public TIntersectHit2D(TIntersectType2D intersectType, Vector2<TNumber> point1, TNumber distance1,
            Vector2<TNumber> point2, TNumber distance2)
        {
            IntersectType = intersectType;
            Point1 = point1;
            Distance1 = distance1;
            Point2 = point2;
            Distance2 = distance2;
        }
        #endregion

        #region System methods
        /// <summary>
        /// Проверяет равенство двух структур пересечения.
        /// </summary>
        /// <param name="other">Другая структура пересечения для сравнения.</param>
        /// <returns>Признак равенства двух структур пересечения.</returns>
        public bool Equals(TIntersectHit2D<TNumber> other)
            => IntersectType == other.IntersectType
            && Point1 == other.Point1
            && Point2 == other.Point2
            && Distance1.Equals(other.Distance1)
            && Distance2.Equals(other.Distance2);

        /// <summary>
        /// Проверяет равенство двух структур пересечения.
        /// </summary>
        /// <param name="obj">Объект для сравнения.</param>
        /// <returns>Признак равенства двух структур пересечения.</returns>
        public override bool Equals(object? obj) => obj is TIntersectHit2D<TNumber> other && Equals(other);

        /// <summary>
        /// Возвращает хэш-код структуры пересечения.
        /// </summary>
        /// <returns>Хэш-код структуры пересечения.</returns>
        public override int GetHashCode() => HashCode.Combine(IntersectType, Point1, Distance1, Point2, Distance2);
        #endregion

        #region Operators
        /// <summary>
        /// Проверяет равенство двух структур пересечения.
        /// </summary>
        /// <param name="left">Левая структура пересечения для сравнения.</param>
        /// <param name="right">Правая структура пересечения для сравнения.</param>
        /// <returns>Признак равенства двух структур пересечения.</returns>
        public static bool operator ==(TIntersectHit2D<TNumber> left, TIntersectHit2D<TNumber> right) => left.Equals(right);

        /// <summary>
        /// Проверяет неравенство двух структур пересечения.
        /// </summary>
        /// <param name="left">Левая структура пересечения для сравнения.</param>
        /// <param name="right">Правая структура пересечения для сравнения.</param>
        /// <returns>Признак неравенства двух структур пересечения.</returns>
        public static bool operator !=(TIntersectHit2D<TNumber> left, TIntersectHit2D<TNumber> right) => !left.Equals(right);
        #endregion
    }

    /// <summary>
    /// Статический класс для реализации вспомогательных методов для работы с 2D пространством.
    /// </summary>
    public static class XGeometry2
    {
        #region Main methods
        /// <summary>
        /// Вычисляет знаковую ориентацию тройки точек (удвоенную знаковую площадь треугольника ABC).
        /// </summary>
        /// <typeparam name="TNumber">Тип числа.</typeparam>
        /// <param name="a">Первая точка.</param>
        /// <param name="b">Вторая точка.</param>
        /// <param name="c">Третья точка.</param>
        /// <returns>
        /// Положительное значение — поворот против часовой стрелки (CCW);
        /// отрицательное — по часовой стрелке (CW); ноль — точки коллинеарны.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double Orient2D<TNumber>(in Vector2<TNumber> a, in Vector2<TNumber> b, in Vector2<TNumber> c)
            where TNumber : unmanaged, INumber<TNumber>
        {
            return Orient2D(
                double.CreateChecked(a.X), double.CreateChecked(a.Y),
                double.CreateChecked(b.X), double.CreateChecked(b.Y),
                double.CreateChecked(c.X), double.CreateChecked(c.Y));
        }

        /// <summary>
        /// Вычисляет знаковую ориентацию тройки точек, заданных координатами.
        /// </summary>
        /// <param name="ax">Координата X первой точки.</param>
        /// <param name="ay">Координата Y первой точки.</param>
        /// <param name="bx">Координата X второй точки.</param>
        /// <param name="by">Координата Y второй точки.</param>
        /// <param name="cx">Координата X третьей точки.</param>
        /// <param name="cy">Координата Y третьей точки.</param>
        /// <returns>
        /// Положительное значение — поворот против часовой стрелки (CCW);
        /// отрицательное — по часовой стрелке (CW); ноль — точки коллинеарны.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double Orient2D(double ax, double ay, double bx, double by, double cx, double cy)
        {
            return ((bx - ax) * (cy - ay)) - ((by - ay) * (cx - ax));
        }

        /// <summary>
        /// Проверяет, лежит ли точка строго внутри описанной окружности треугольника ABC (предикат Делоне).
        /// </summary>
        /// <typeparam name="TNumber">Тип числа.</typeparam>
        /// <param name="a">Первая точка.</param>
        /// <param name="b">Вторая точка.</param>
        /// <param name="c">Третья точка.</param>
        /// <param name="point">Точка для проверки.</param>
        /// <remarks>
        /// Вершины треугольника <paramref name="a"/>, <paramref name="b"/>, <paramref name="c"/> должны быть заданы против часовой стрелки.
        /// </remarks>
        public static bool InCircle<TNumber>(in Vector2<TNumber> a, in Vector2<TNumber> b, in Vector2<TNumber> c,
            in Vector2<TNumber> point)
            where TNumber : unmanaged, INumber<TNumber>
        {
            return InCircle(
                double.CreateChecked(a.X), double.CreateChecked(a.Y),
                double.CreateChecked(b.X), double.CreateChecked(b.Y),
                double.CreateChecked(c.X), double.CreateChecked(c.Y),
                double.CreateChecked(point.X), double.CreateChecked(point.Y));
        }

        /// <summary>
        /// Проверяет, лежит ли точка строго внутри описанной окружности треугольника, заданного координатами.
        /// </summary>
        /// <param name="ax">Координата X первой вершины.</param>
        /// <param name="ay">Координата Y первой вершины.</param>
        /// <param name="bx">Координата X второй вершины.</param>
        /// <param name="by">Координата Y второй вершины.</param>
        /// <param name="cx">Координата X третьей вершины.</param>
        /// <param name="cy">Координата Y третьей вершины.</param>
        /// <param name="px">Координата X проверяемой точки.</param>
        /// <param name="py">Координата Y проверяемой точки.</param>
        /// <returns>Признак того, что точка лежит строго внутри описанной окружности.</returns>
        public static bool InCircle(double ax, double ay, double bx, double by, double cx, double cy, double px, double py)
        {
            var dx = ax - px;
            var dy = ay - py;
            var ex = bx - px;
            var ey = by - py;
            var fx = cx - px;
            var fy = cy - py;

            var ap = (dx * dx) + (dy * dy);
            var bp = (ex * ex) + (ey * ey);
            var cp = (fx * fx) + (fy * fy);

            var det = (dx * ((ey * cp) - (bp * fy)))
                    - (dy * ((ex * cp) - (bp * fx)))
                    + (ap * ((ex * fy) - (ey * fx)));

            return det > 0.0;
        }
        #endregion
    }
    /**@}*/
}
