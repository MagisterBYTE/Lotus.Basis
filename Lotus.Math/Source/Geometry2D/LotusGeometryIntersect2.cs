using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Lotus.Maths
{
    /** \addtogroup MathGeometry2D
    *@{*/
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
    /// Статический класс, реализующий геометрические предикаты и методы поиска пересечений в 2D.
    /// </summary>
    /// <remarks>
    /// Простые проверки попадания точки (<c>Contains</c>) и пересечений (<c>IntersectsWith</c> / <c>TryIntersect</c>)
    /// реализованы непосредственно в структурах <c>Line2</c>, <c>Ray2</c>, <c>Segment2</c>, <c>Circle2</c>, <c>Rect2</c> и <c>Bounds2</c>.
    /// </remarks>
    public static class XIntersect2
    {
        #region Geometric Predicates (Предикаты вычислительной геометрии)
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
            var ax = double.CreateChecked(a.X);
            var ay = double.CreateChecked(a.Y);
            var bx = double.CreateChecked(b.X);
            var by = double.CreateChecked(b.Y);
            var cx = double.CreateChecked(c.X);
            var cy = double.CreateChecked(c.Y);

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
            var px = double.CreateChecked(point.X);
            var py = double.CreateChecked(point.Y);

            var dx = double.CreateChecked(a.X) - px;
            var dy = double.CreateChecked(a.Y) - py;
            var ex = double.CreateChecked(b.X) - px;
            var ey = double.CreateChecked(b.Y) - py;
            var fx = double.CreateChecked(c.X) - px;
            var fy = double.CreateChecked(c.Y) - py;

            var ap = (dx * dx) + (dy * dy);
            var bp = (ex * ex) + (ey * ey);
            var cp = (fx * fx) + (fy * fy);

            var det = (dx * ((ey * cp) - (bp * fy)))
                    - (dy * ((ex * cp) - (bp * fx)))
                    + (ap * ((ex * fy) - (ey * fx)));

            return det > 0.0;
        }
        #endregion

        #region Line - Line
        /// <summary>
        /// Проверка пересечения двух прямых с возвратом полной информации.
        /// </summary>
        /// <typeparam name="TNumber">Тип числа.</typeparam>
        /// <param name="lineA">Первая прямая.</param>
        /// <param name="lineB">Вторая прямая.</param>
        /// <param name="hit">Результат пересечения.</param>
        /// <returns>Признак пересечения двух прямых.</returns>
        public static bool LineLine<TNumber>(in Line2<TNumber> lineA, in Line2<TNumber> lineB, out TIntersectHit2D<TNumber> hit)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var diff = lineA.Position - lineB.Position;
            var denom = Vector2<TNumber>.DotPerp(in lineA.Direction, in lineB.Direction);
            var perpDotB = Vector2<TNumber>.DotPerp(in lineB.Direction, in diff);

            if (Math.Abs(denom) <= XMathConstants<TNumber>.ZeroTolerance)
            {
                var perpDotA = Vector2<TNumber>.DotPerp(in lineA.Direction, in diff);
                if (Math.Abs(perpDotA) > XMathConstants<TNumber>.Epsilon || Math.Abs(perpDotB) > XMathConstants<TNumber>.Epsilon)
                {
                    hit = TIntersectHit2D<TNumber>.None();
                    return false;
                }

                hit = TIntersectHit2D<TNumber>.Parallel();
                return true;
            }

            var distA = TNumber.CreateChecked(perpDotB / denom);
            hit = TIntersectHit2D<TNumber>.Point(lineA.GetPoint(distA), distA);
            return true;
        }
        #endregion

        #region Line - Ray
        /// <summary>
        /// Проверка пересечения прямой и луча с возвратом полной информации.
        /// </summary>
        /// <typeparam name="TNumber">Тип числа.</typeparam>
        /// <param name="line">Прямая.</param>
        /// <param name="ray">Луч.</param>
        /// <param name="hit">Результат пересечения.</param>
        /// <returns>Признак пересечения прямой и луча.</returns>
        public static bool LineRay<TNumber>(in Line2<TNumber> line, in Ray2<TNumber> ray, out TIntersectHit2D<TNumber> hit)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var diff = line.Position - ray.Position;
            var denom = Vector2<TNumber>.DotPerp(in line.Direction, in ray.Direction);
            var perpDotLine = Vector2<TNumber>.DotPerp(in line.Direction, in diff);

            if (Math.Abs(denom) <= XMathConstants<TNumber>.ZeroTolerance)
            {
                var perpDotRay = Vector2<TNumber>.DotPerp(in ray.Direction, in diff);
                if (Math.Abs(perpDotLine) > XMathConstants<TNumber>.Epsilon || Math.Abs(perpDotRay) > XMathConstants<TNumber>.Epsilon)
                {
                    hit = TIntersectHit2D<TNumber>.None();
                    return false;
                }

                hit = TIntersectHit2D<TNumber>.Parallel();
                return true;
            }

            var rayDistance = perpDotLine / denom;
            if (rayDistance >= -XMathConstants<TNumber>.Epsilon)
            {
                hit = TIntersectHit2D<TNumber>.Point(ray.GetPoint(TNumber.CreateChecked(rayDistance)), TNumber.CreateChecked(rayDistance));
                return true;
            }
            hit = TIntersectHit2D<TNumber>.None();
            return false;
        }
        #endregion

        #region Line - Segment
        /// <summary>
        /// Проверка пересечения прямой и отрезка с возвратом полной информации.
        /// </summary>
        /// <typeparam name="TNumber">Тип числа.</typeparam>
        /// <param name="line">Прямая.</param>
        /// <param name="segment">Отрезок.</param>
        /// <param name="hit">Результат пересечения.</param>
        /// <returns>Признак пересечения прямой и отрезка.</returns>
        public static bool LineSegment<TNumber>(in Line2<TNumber> line, in Segment2<TNumber> segment, out TIntersectHit2D<TNumber> hit)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var startToPos = line.Position - segment.Start;
            var segDir = segment.Direction;
            var denom = Vector2<TNumber>.DotPerp(in line.Direction, in segDir);
            var perpDotStart = Vector2<TNumber>.DotPerp(in line.Direction, in startToPos);
            if (Math.Abs(denom) <= XMathConstants<TNumber>.ZeroTolerance)
            {
                var perpDotEnd = Vector2<TNumber>.DotPerp(segDir.Normalized, in startToPos);
                if (Math.Abs(perpDotStart) > XMathConstants<TNumber>.Epsilon || Math.Abs(perpDotEnd) > XMathConstants<TNumber>.Epsilon)
                {
                    hit = TIntersectHit2D<TNumber>.None();
                    return false;
                }
                if (segment.IsDegenerate)
                {
                    hit = TIntersectHit2D<TNumber>.Point(in segment.Start);
                    return true;
                }
                var codirected = double.CreateChecked(Vector2<TNumber>.Dot(in line.Direction, in segDir)) >= 0.0;
                hit = codirected
                ? TIntersectHit2D<TNumber>.Segment(in segment.Start, in segment.End)
                : TIntersectHit2D<TNumber>.Segment(in segment.End, in segment.Start);
                return true;
            }
            var t = perpDotStart / denom;
            if (t >= -XMathConstants<TNumber>.Epsilon && t <= 1.0 + XMathConstants<TNumber>.Epsilon)
            {
                hit = TIntersectHit2D<TNumber>.Point(segment.GetPoint(t), TNumber.CreateChecked(t));
                return true;
            }
            hit = TIntersectHit2D<TNumber>.None();
            return false;
        }
        #endregion

        #region Line - Circle
        /// <summary>
        /// Проверка пересечения прямой и окружности (возвращает 1 точку при касании или 2 точки хорды).
        /// </summary>
        /// <typeparam name="TNumber">Тип числа.</typeparam>
        /// <param name="line">Прямая.</param>
        /// <param name="circle">Окружность.</param>
        /// <param name="hit">Результат пересечения.</param>
        /// <returns>Признак пересечения прямой и окружности.</returns>
        public static bool LineCircle<TNumber>(in Line2<TNumber> line, in Circle2<TNumber> circle, out TIntersectHit2D<TNumber> hit)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var dirUnit = line.Direction.Normalized;
            if (dirUnit == Vector2<TNumber>.Zero)
            {
                hit = TIntersectHit2D<TNumber>.None();
                return false;
            }
            var posToCenter = circle.Center - line.Position;
            var centerProjection = double.CreateChecked(Vector2<TNumber>.Dot(in dirUnit, in posToCenter));
            var sqrDistToLine = double.CreateChecked(posToCenter.SqrLength) - (centerProjection * centerProjection);
            var radius = double.CreateChecked(circle.Radius);
            var sqrDistToIntersection = (radius * radius) - sqrDistToLine;
            if (sqrDistToIntersection < -XMathConstants<TNumber>.ZeroToleranceSqr)
            {
                hit = TIntersectHit2D<TNumber>.None();
                return false;
            }
            if (sqrDistToIntersection <= XMathConstants<TNumber>.ZeroToleranceSqr)
            {
                hit = TIntersectHit2D<TNumber>.Point(line.Position + (dirUnit * centerProjection), TNumber.CreateChecked(centerProjection));
                return true;
            }
            var halfChord = Math.Sqrt(sqrDistToIntersection);
            var distA = centerProjection - halfChord;
            var distB = centerProjection + halfChord;
            var pointA = line.Position + (dirUnit * distA);
            var pointB = line.Position + (dirUnit * distB);
            hit = TIntersectHit2D<TNumber>.Segment(in pointA, in pointB, TNumber.CreateChecked(distA), TNumber.CreateChecked(distB));
            return true;
        }
        #endregion

        #region Ray - Ray
        /// <summary>
        /// Проверка пересечения двух лучей с возвратом полной информации.
        /// </summary>
        /// <typeparam name="TNumber">Тип числа.</typeparam>
        /// <param name="rayPos1">Позиция первого луча.</param>
        /// <param name="rayDir1">Направление первого луча.</param>
        /// <param name="rayPos2">Позиция второго луча.</param>
        /// <param name="rayDir2">Направление второго луча.</param>
        /// <param name="hit">Результат пересечения.</param>
        /// <returns>Признак пересечения двух лучей.</returns>
        public static TIntersectType2D RayToRay<TNumber>(in Vector2<TNumber> rayPos1, in Vector2<TNumber> rayDir1,
            in Vector2<TNumber> rayPos2, in Vector2<TNumber> rayDir2, out TIntersectHit2D<TNumber> hit)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var diff = rayPos2 - rayPos1;
            var dotPerpD1D2 = Vector2<TNumber>.DotPerp(in rayDir1, in rayDir2);
            if (Math.Abs(dotPerpD1D2) > XMathConstants<TNumber>.ZeroTolerance)
            {
                var invDet = 1.0 / dotPerpD1D2;
                var d1 = Vector2<TNumber>.DotPerp(in diff, in rayDir2) * invDet;
                var d2 = Vector2<TNumber>.DotPerp(in diff, in rayDir1) * invDet;
                var p1 = rayPos1 + (rayDir1 * d1);
                if (d1 >= -XMathConstants<TNumber>.Epsilon && d2 >= -XMathConstants<TNumber>.Epsilon)
                {
                    hit = new TIntersectHit2D<TNumber>(TIntersectType2D.Point, p1, TNumber.CreateChecked(d1), Vector2<TNumber>.Zero, TNumber.CreateChecked(d2));
                    return TIntersectType2D.Point;
                }
                hit = new TIntersectHit2D<TNumber>(TIntersectType2D.None, p1, TNumber.CreateChecked(d1), Vector2<TNumber>.Zero, TNumber.CreateChecked(d2));
                return TIntersectType2D.None;
            }
            var diffNorm = diff.Normalized;
            if (Math.Abs(Vector2<TNumber>.DotPerp(in diffNorm, in rayDir2)) <= XMathConstants<TNumber>.Epsilon)
            {
                hit = TIntersectHit2D<TNumber>.Parallel();
                return TIntersectType2D.Parallel;
            }
            hit = TIntersectHit2D<TNumber>.None();
            return TIntersectType2D.None;
        }

        /// <summary>
        /// Проверка пересечения двух лучей с возвратом полной информации.
        /// </summary>
        /// <typeparam name="TNumber">Тип числа.</typeparam>
        /// <param name="rayA">Первый луч.</param>
        /// <param name="rayB">Второй луч.</param>
        /// <param name="hit">Результат пересечения.</param>
        /// <returns>Признак пересечения двух лучей.</returns>
        public static bool RayRay<TNumber>(in Ray2<TNumber> rayA, in Ray2<TNumber> rayB, out TIntersectHit2D<TNumber> hit)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var posBToA = rayA.Position - rayB.Position;
            var denom = Vector2<TNumber>.DotPerp(in rayA.Direction, in rayB.Direction);
            var perpDotA = Vector2<TNumber>.DotPerp(in rayA.Direction, in posBToA);
            var perpDotB = Vector2<TNumber>.DotPerp(in rayB.Direction, in posBToA);
            if (Math.Abs(denom) <= XMathConstants<TNumber>.ZeroTolerance)
            {
                if (Math.Abs(perpDotA) > XMathConstants<TNumber>.Epsilon || Math.Abs(perpDotB) > XMathConstants<TNumber>.Epsilon)
                {
                    hit = TIntersectHit2D<TNumber>.None();
                    return false;
                }
                var codirected = double.CreateChecked(Vector2<TNumber>.Dot(in rayA.Direction, in rayB.Direction)) >= 0.0;
                if (codirected)
                {
                    hit = TIntersectHit2D<TNumber>.Parallel();
                    return true;
                }
                var posBProj = -double.CreateChecked(Vector2<TNumber>.Dot(in rayA.Direction, in posBToA));
                if (posBProj < -XMathConstants<TNumber>.Epsilon)
                {
                    hit = TIntersectHit2D<TNumber>.None();
                    return false;
                }
                hit = posBProj <= XMathConstants<TNumber>.Epsilon
                ? TIntersectHit2D<TNumber>.Point(in rayA.Position)
                : TIntersectHit2D<TNumber>.Segment(in rayA.Position, in rayB.Position);
                return true;
            }
            var distA = perpDotB / denom;
            var distB = perpDotA / denom;
            if (distA < -XMathConstants<TNumber>.Epsilon || distB < -XMathConstants<TNumber>.Epsilon)
            {
                hit = TIntersectHit2D<TNumber>.None();
                return false;
            }
            hit = new TIntersectHit2D<TNumber>(TIntersectType2D.Point, rayA.GetPoint(distA), TNumber.CreateChecked(distA), Vector2<TNumber>.Zero, TNumber.CreateChecked(distB));
            return true;
        }
        #endregion

        #region Ray - Segment
        /// <summary>
        /// Проверка пересечения луча и отрезка с возвратом полной информации.
        /// </summary>
        /// <typeparam name="TNumber">Тип числа.</typeparam>
        /// <param name="ray">Луч.</param>
        /// <param name="segment">Отрезок.</param>
        /// <param name="hit">Результат пересечения.</param>
        /// <returns>Признак пересечения луча и отрезка.</returns>
        public static bool RaySegment<TNumber>(in Ray2<TNumber> ray, in Segment2<TNumber> segment, out TIntersectHit2D<TNumber> hit)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var startToPos = ray.Position - segment.Start;
            var segDir = segment.Direction;
            var denom = Vector2<TNumber>.DotPerp(in ray.Direction, in segDir);
            var perpDotStart = Vector2<TNumber>.DotPerp(in ray.Direction, in startToPos);
            if (Math.Abs(denom) <= XMathConstants<TNumber>.ZeroTolerance)
            {
                var perpDotEnd = Vector2<TNumber>.DotPerp(segDir.Normalized, in startToPos);
                if (Math.Abs(perpDotStart) > XMathConstants<TNumber>.Epsilon || Math.Abs(perpDotEnd) > XMathConstants<TNumber>.Epsilon)
                {
                    hit = TIntersectHit2D<TNumber>.None();
                    return false;
                }
                var startProj = double.CreateChecked(Vector2<TNumber>.Dot(in ray.Direction, segment.Start - ray.Position));
                if (segment.IsDegenerate)
                {
                    if (startProj >= -XMathConstants<TNumber>.Epsilon)
                    {
                        hit = TIntersectHit2D<TNumber>.Point(in segment.Start, TNumber.CreateChecked(Math.Max(0.0, startProj)));
                        return true;
                    }
                    hit = TIntersectHit2D<TNumber>.None();
                    return false;
                }
                var endProj = double.CreateChecked(Vector2<TNumber>.Dot(in ray.Direction, segment.End - ray.Position));
                if (startProj < -XMathConstants<TNumber>.Epsilon && endProj < -XMathConstants<TNumber>.Epsilon)
                {
                    hit = TIntersectHit2D<TNumber>.None();
                    return false;
                }
                var p1 = startProj >= 0.0 ? segment.Start : ray.Position;
                var p2 = endProj >= 0.0 ? segment.End : ray.Position;
                hit = p1 == p2
                ? TIntersectHit2D<TNumber>.Point(in p1)
                : TIntersectHit2D<TNumber>.Segment(in p1, in p2);
                return true;
            }
            var rayDist = Vector2<TNumber>.DotPerp(in segDir, in startToPos) / denom;
            var segT = perpDotStart / denom;
            if (rayDist >= -XMathConstants<TNumber>.Epsilon && segT >= -XMathConstants<TNumber>.Epsilon && segT <= 1.0 + XMathConstants<TNumber>.Epsilon)
            {
                hit = new TIntersectHit2D<TNumber>(TIntersectType2D.Point, segment.GetPoint(segT), TNumber.CreateChecked(rayDist), Vector2<TNumber>.Zero, TNumber.CreateChecked(segT));
                return true;
            }
            hit = TIntersectHit2D<TNumber>.None();
            return false;
        }
        #endregion

        #region Ray - Circle
        /// <summary>
        /// Проверка пересечения луча и окружности (возвращает точку входа, касание или отрезок хорды).
        /// </summary>
        /// <typeparam name="TNumber">Тип числа.</typeparam>
        /// <param name="ray">Луч.</param>
        /// <param name="circle">Окружность.</param>
        /// <param name="hit">Результат пересечения.</param>
        /// <returns>Признак пересечения луча и окружности.</returns>
        public static bool RayCircle<TNumber>(in Ray2<TNumber> ray, in Circle2<TNumber> circle, out TIntersectHit2D<TNumber> hit)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var dirUnit = ray.Direction.Normalized;
            if (dirUnit == Vector2<TNumber>.Zero)
            {
                hit = TIntersectHit2D<TNumber>.None();
                return false;
            }
            var posToCenter = circle.Center - ray.Position;
            var centerProj = double.CreateChecked(Vector2<TNumber>.Dot(in dirUnit, in posToCenter));
            var radius = double.CreateChecked(circle.Radius);
            if (centerProj + radius < -XMathConstants<TNumber>.Epsilon)
            {
                hit = TIntersectHit2D<TNumber>.None();
                return false;
            }
            var sqrDistToLine = double.CreateChecked(posToCenter.SqrLength) - (centerProj * centerProj);
            var sqrDistToIntersection = (radius * radius) - sqrDistToLine;
            if (sqrDistToIntersection < -XMathConstants<TNumber>.ZeroToleranceSqr)
            {
                hit = TIntersectHit2D<TNumber>.None();
                return false;
            }
            if (sqrDistToIntersection <= XMathConstants<TNumber>.ZeroToleranceSqr)
            {
                if (centerProj < -XMathConstants<TNumber>.Epsilon)
                {
                    hit = TIntersectHit2D<TNumber>.None();
                    return false;
                }
                hit = TIntersectHit2D<TNumber>.Point(ray.Position + (dirUnit * centerProj), TNumber.CreateChecked(centerProj));
                return true;
            }
            var halfChord = Math.Sqrt(sqrDistToIntersection);
            var distA = centerProj - halfChord;
            var distB = centerProj + halfChord;
            if (distA < -XMathConstants<TNumber>.Epsilon)
            {
                if (distB < -XMathConstants<TNumber>.Epsilon)
                {
                    hit = TIntersectHit2D<TNumber>.None();
                    return false;
                }
                hit = TIntersectHit2D<TNumber>.Point(ray.Position + (dirUnit * distB), TNumber.CreateChecked(distB));
                return true;
            }
            var pointA = ray.Position + (dirUnit * distA);
            var pointB = ray.Position + (dirUnit * distB);
            hit = TIntersectHit2D<TNumber>.Segment(in pointA, in pointB, TNumber.CreateChecked(distA), TNumber.CreateChecked(distB));
            return true;
        }
        #endregion

        #region Segment - Segment
        /// <summary>
        /// Проверка пересечения двух отрезков с возвратом полной информации (точка или перекрывающийся отрезок).
        /// </summary>
        /// <typeparam name="TNumber">Тип числа.</typeparam>
        /// <param name="segment1">Первый отрезок.</param>
        /// <param name="segment2">Второй отрезок.</param>
        /// <param name="hit">Результат пересечения.</param>
        /// <returns>Признак пересечения двух отрезков.</returns>
        public static bool SegmentSegment<TNumber>(in Segment2<TNumber> segment1, in Segment2<TNumber> segment2,
            out TIntersectHit2D<TNumber> hit)
            where TNumber : unmanaged, INumber<TNumber>
        {
            if (Segment2<TNumber>.TryIntersect(in segment1, in segment2, out var point))
            {
                hit = TIntersectHit2D<TNumber>.Point(point.ToVector2<TNumber>());
                return true;
            }
            // Проверка наложения коллинеарных отрезков
            var dir1 = segment1.Direction;
            var dir2 = segment2.Direction;
            var denom = Vector2<TNumber>.DotPerp(in dir1, in dir2);
            var diff = segment1.Start - segment2.Start;
            if (Math.Abs(denom) <= XMathConstants<TNumber>.ZeroTolerance &&
            Math.Abs(Vector2<TNumber>.DotPerp(in dir1, in diff)) <= XMathConstants<TNumber>.Epsilon &&
            !segment1.IsDegenerate && !segment2.IsDegenerate)
            {
                var dir1Unit = dir1.Normalized;
                var len1 = double.CreateChecked(segment1.Length);
                var t2Start = double.CreateChecked(Vector2<TNumber>.Dot(in dir1Unit, segment2.Start - segment1.Start));
                var t2End = double.CreateChecked(Vector2<TNumber>.Dot(in dir1Unit, segment2.End - segment1.Start));
                var min2 = Math.Min(t2Start, t2End);
                var max2 = Math.Max(t2Start, t2End);
                var overlapStart = Math.Max(0.0, min2);
                var overlapEnd = Math.Min(len1, max2);
                if (overlapEnd - overlapStart > XMathConstants<TNumber>.Epsilon)
                {
                    var p1 = segment1.Start + (dir1Unit * overlapStart);
                    var p2 = segment1.Start + (dir1Unit * overlapEnd);
                    hit = TIntersectHit2D<TNumber>.Segment(in p1, in p2);
                    return true;
                }
                if (Math.Abs(overlapEnd - overlapStart) <= XMathConstants<TNumber>.Epsilon && overlapStart >= -XMathConstants<TNumber>.Epsilon && overlapStart <= len1 + XMathConstants<TNumber>.Epsilon)
                {
                    hit = TIntersectHit2D<TNumber>.Point(segment1.Start + (dir1Unit * overlapStart));
                    return true;
                }
            }
            hit = TIntersectHit2D<TNumber>.None();
            return false;
        }
        #endregion

        #region Segment - Circle
        /// <summary>
        /// Проверка пересечения отрезка и окружности с возвратом точек пересечения.
        /// </summary>
        /// <typeparam name="TNumber">Тип числа.</typeparam>
        /// <param name="segment">Отрезок.</param>
        /// <param name="circle">Окружность.</param>
        /// <param name="hit">Результат пересечения.</param>
        /// <returns>Признак пересечения отрезка и окружности.</returns>
        public static bool SegmentCircle<TNumber>(in Segment2<TNumber> segment, in Circle2<TNumber> circle,
            out TIntersectHit2D<TNumber> hit)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var segLen = double.CreateChecked(segment.Length);
            if (segLen <= XMathConstants<TNumber>.ZeroTolerance)
            {
                if (circle.IsOnCircumference(in segment.Start))
                {
                    hit = TIntersectHit2D<TNumber>.Point(in segment.Start);
                    return true;
                }
                hit = TIntersectHit2D<TNumber>.None();
                return circle.Contains(in segment.Start);
            }
            var ray = segment.ToRay2();
            if (!RayCircle(in ray, in circle, out var rayHit))
            {
                hit = TIntersectHit2D<TNumber>.None();
                return false;
            }
            if (rayHit.IntersectType == TIntersectType2D.Point)
            {
                if (double.CreateChecked(rayHit.Distance1) <= segLen + XMathConstants<TNumber>.Epsilon)
                {
                    hit = TIntersectHit2D<TNumber>.Point(in rayHit.Point1, rayHit.Distance1);
                    return true;
                }
                hit = TIntersectHit2D<TNumber>.None();
                return false;
            }
            var in1 = double.CreateChecked(rayHit.Distance1) >= -XMathConstants<TNumber>.Epsilon && double.CreateChecked(rayHit.Distance1) <= segLen + XMathConstants<TNumber>.Epsilon;
            var in2 = double.CreateChecked(rayHit.Distance2) >= -XMathConstants<TNumber>.Epsilon && double.CreateChecked(rayHit.Distance2) <= segLen + XMathConstants<TNumber>.Epsilon;
            if (in1 && in2)
            {
                hit = rayHit;
                return true;
            }
            if (in1)
            {
                hit = TIntersectHit2D<TNumber>.Point(in rayHit.Point1, rayHit.Distance1);
                return true;
            }
            if (in2)
            {
                hit = TIntersectHit2D<TNumber>.Point(in rayHit.Point2, rayHit.Distance2);
                return true;
            }
            // Отрезок полностью внутри круга
            hit = TIntersectHit2D<TNumber>.None();
            return double.CreateChecked(rayHit.Distance1) < 0.0 && double.CreateChecked(rayHit.Distance2) > segLen;
        }
        #endregion

        #region Circle - Circle
        /// <summary>
        /// Проверка пересечения двух окружностей с возвратом точек касания или пересечения контуров.
        /// </summary>
        /// <typeparam name="TNumber">Тип числа.</typeparam>
        /// <param name="circleA">Первая окружность.</param>
        /// <param name="circleB">Вторая окружность.</param>
        /// <param name="hit">Результат пересечения.</param>
        /// <returns>Признак пересечения двух окружностей.</returns>
        public static bool CircleCircle<TNumber>(in Circle2<TNumber> circleA, in Circle2<TNumber> circleB,
            out TIntersectHit2D<TNumber> hit)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var fromBToA = circleA.Center - circleB.Center;
            var sqrDist = double.CreateChecked(fromBToA.SqrLength);
            var rA = double.CreateChecked(circleA.Radius);
            var rB = double.CreateChecked(circleB.Radius);
            if (sqrDist <= XMathConstants.ZeroTolerance_D)
            {
                hit = Math.Abs(rA - rB) <= XMathConstants<TNumber>.Epsilon
                ? TIntersectHit2D<TNumber>.Parallel()
                : TIntersectHit2D<TNumber>.None();
                return true;
            }
            var dist = Math.Sqrt(sqrDist);
            var sumRadii = rA + rB;
            if (dist > sumRadii + XMathConstants<TNumber>.Epsilon)
            {
                hit = TIntersectHit2D<TNumber>.None();
                return false;
            }
            if (Math.Abs(dist - sumRadii) <= XMathConstants<TNumber>.Epsilon)
            {
                hit = TIntersectHit2D<TNumber>.Point(circleB.Center + (fromBToA * (rB / sumRadii)));
                return true;
            }
            var diffRadii = rA - rB;
            var absDiffRadii = Math.Abs(diffRadii);
            if (Math.Abs(dist - absDiffRadii) <= XMathConstants<TNumber>.Epsilon)
            {
                var dirUnit = fromBToA.Normalized;
                var sign = rA >= rB ? -1.0 : 1.0;
                hit = TIntersectHit2D<TNumber>.Point(circleB.Center + (dirUnit * (rB * sign)));
                return true;
            }
            if (dist < absDiffRadii)
            {
                // Одна окружность полностью внутри другой
                hit = TIntersectHit2D<TNumber>.None();
                return true;
            }
            // Две точки пересечения контуров
            var rASqr = rA * rA;
            var distToMiddle = (0.5 * (rASqr - (rB * rB)) / sqrDist) + 0.5;
            var middle = circleA.Center - (fromBToA * distToMiddle);
            var discriminant = Math.Max(0.0, (rASqr / sqrDist) - (distToMiddle * distToMiddle));
            var offset = fromBToA.PerpToCCW() * Math.Sqrt(discriminant);
            hit = TIntersectHit2D<TNumber>.Segment(middle + offset, middle - offset);
            return true;
        }
        #endregion
    }
    /**@}*/
}
