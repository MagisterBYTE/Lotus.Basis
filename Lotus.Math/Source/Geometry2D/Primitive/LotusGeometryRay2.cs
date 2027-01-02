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
    /// Структура луча в двухмерном пространстве.
    /// </summary>
    /// <typeparam name="TNumber">Числовой тип координат начала и направления луча.</typeparam>
    /// <remarks>
    /// Неизменяемая обобщённая реализация луча в двухмерном пространстве на базе Generic Math,
    /// задаваемая начальной точкой (<see cref="Position"/>) и вектором направления (<see cref="Direction"/>) в положительную полуось (t >= 0).
    /// </remarks>
    [Serializable]
    [StructLayout(LayoutKind.Sequential)]
    public readonly struct Ray2<TNumber> : IEquatable<Ray2<TNumber>>, IComparable<Ray2<TNumber>>, ISpanFormattable
        where TNumber : unmanaged, INumber<TNumber>
    {
        #region Const
        /// <summary>
        /// Луч вдоль положительной оси X из начала координат.
        /// </summary>
        public static readonly Ray2<TNumber> XAxisPositive = new(Vector2<TNumber>.Zero, Vector2<TNumber>.Right);

        /// <summary>
        /// Луч вдоль положительной оси Y из начала координат.
        /// </summary>
        public static readonly Ray2<TNumber> YAxisPositive = new(Vector2<TNumber>.Zero, Vector2<TNumber>.Up);

        /// <summary>
        /// Луч вдоль отрицательной оси X из начала координат.
        /// </summary>
        public static readonly Ray2<TNumber> XAxisNegative = new(Vector2<TNumber>.Zero, Vector2<TNumber>.Left);

        /// <summary>
        /// Луч вдоль отрицательной оси Y из начала координат.
        /// </summary>
        public static readonly Ray2<TNumber> YAxisNegative = new(Vector2<TNumber>.Zero, Vector2<TNumber>.Down);
        #endregion

        #region Static fields
        /// <summary>
        /// Текстовый формат отображения параметров луча.
        /// </summary>
        public static string ToStringFormat = "Pos = {0:0.00}, {1:0.00}; Dir = {2:0.00}, {3:0.00}";

        /// <summary>
        /// Текстовый формат отображения только значений параметров луча.
        /// </summary>
        public static string ToStringFormatValue = "{0:0.00}; {1:0.00}; {2:0.00}; {3:0.00}";
        #endregion

        #region Static methods
        /// <summary>
        /// Создание луча по начальной точке и точке, через которую он проходит (с нормализацией направления).
        /// </summary>
        /// <param name="startPoint">Начальная точка луча.</param>
        /// <param name="throughPoint">Точка, через которую проходит луч.</param>
        /// <returns>Луч, созданный из начальной точки и точки, через которую он проходит.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Ray2<TNumber> FromPoints(in Vector2<TNumber> startPoint, in Vector2<TNumber> throughPoint)
        {
            var dir = (throughPoint - startPoint).Normalized;
            return new Ray2<TNumber>(startPoint, dir);
        }

        /// <summary>
        /// Создание луча из начальной точки и угла направления в радианах (от оси X против часовой стрелки).
        /// </summary>
        /// <param name="position">Начальная точка луча.</param>
        /// <param name="angleRadians">Угол направления в радианах (от оси X против часовой стрелки).</param>
        /// <returns>Луч, созданный из начальной точки и угла направления.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Ray2<TNumber> FromAngle(in Vector2<TNumber> position, double angleRadians)
        {
            var (sin, cos) = Math.SinCos(angleRadians);
            var dir = new Vector2<TNumber>(TNumber.CreateChecked(cos), TNumber.CreateChecked(sin));
            return new Ray2<TNumber>(position, dir);
        }

        /// <summary>
        /// Линейная интерполяция двух лучей.
        /// </summary>
        /// <param name="from">Начальный луч.</param>
        /// <param name="to">Конечный луч.</param>
        /// <param name="time">Время интерполяции (0.0 - 1.0).</param>
        /// <returns>Интерполированный луч.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Ray2<TNumber> Lerp(in Ray2<TNumber> from, in Ray2<TNumber> to, double time)
        {
            var pos = Vector2<TNumber>.Lerp(in from.Position, in to.Position, time);
            var dir = Vector2<TNumber>.Lerp(in from.Direction, in to.Direction, time).Normalized;
            return new Ray2<TNumber>(pos, dir);
        }

        /// <summary>
        /// Аппроксимация равенства двух лучей.
        /// </summary>
        /// <param name="a">Первый луч для проверки.</param>
        /// <param name="b">Второй луч для проверки.</param>
        /// <param name="epsilon">Погрешность.</param>
        /// <returns>Признак приблизительного равенства двух лучей.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Approximately(in Ray2<TNumber> a, in Ray2<TNumber> b, double epsilon = 0.001)
        {
            return Vector2<TNumber>.Approximately(in a.Position, in b.Position, epsilon) &&
                   Vector2<TNumber>.Approximately(in a.Direction, in b.Direction, epsilon);
        }

        /// <summary>
        /// Десериализация луча из строки формата "PosX;PosY;DirX;DirY".
        /// </summary>
        /// <param name="data">Строка для десериализации.</param>
        /// <returns>Луч, десериализованный из строки.</returns>
        /// <exception cref="FormatException">Выбрасывается, если строка имеет некорректный формат.</exception>
        public static Ray2<TNumber> DeserializeFromString(ReadOnlySpan<char> data)
        {
            if (data.IsEmpty)
            {
                return XAxisPositive;
            }

            Span<Range> ranges = stackalloc Range[5];
            var count = data.Split(ranges, ';', StringSplitOptions.TrimEntries);
            if (count != 4)
            {
                throw new FormatException($"Некорректный формат строки луча: '{data}'. Ожидалось 4 значения через ';'.");
            }

            var px = TNumber.Parse(data[ranges[0]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var py = TNumber.Parse(data[ranges[1]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var dx = TNumber.Parse(data[ranges[2]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var dy = TNumber.Parse(data[ranges[3]], NumberStyles.Any, CultureInfo.InvariantCulture);

            return new Ray2<TNumber>(new Vector2<TNumber>(px, py), new Vector2<TNumber>(dx, dy));
        }
        #endregion

        #region Static methods: Closest, Distance and Intersect
        /// <summary>
        /// Поиск точки пересечения двух лучей (учитывается только направление вперёд t >= 0, u >= 0).
        /// </summary>
        /// <param name="a">Первый луч.</param>
        /// <param name="b">Второй луч.</param>
        /// <param name="intersection">Точка пересечения.</param>
        /// <param name="epsilon">Погрешность.</param>
        /// <returns>Признак пересечения двух лучей.</returns>
        public static bool TryIntersect(in Ray2<TNumber> a, in Ray2<TNumber> b, out Vector2<TNumber> intersection, double epsilon = 1e-9)
        {
            var denom = Vector2<TNumber>.DotPerp(in a.Direction, in b.Direction);
            if (Math.Abs(denom) <= epsilon)
            {
                intersection = Vector2<TNumber>.Zero;
                return false;
            }

            var diffX = double.CreateChecked(b.Position.X) - double.CreateChecked(a.Position.X);
            var diffY = double.CreateChecked(b.Position.Y) - double.CreateChecked(a.Position.Y);

            var aDirX = double.CreateChecked(a.Direction.X);
            var aDirY = double.CreateChecked(a.Direction.Y);
            var bDirX = double.CreateChecked(b.Direction.X);
            var bDirY = double.CreateChecked(b.Direction.Y);

            var t = ((diffX * bDirY) - (diffY * bDirX)) / denom;
            var u = ((diffX * aDirY) - (diffY * aDirX)) / denom;

            if (t < -epsilon || u < -epsilon)
            {
                intersection = Vector2<TNumber>.Zero;
                return false;
            }

            t = Math.Max(0.0, t);
            intersection = new Vector2<TNumber>(
                TNumber.CreateChecked(double.CreateChecked(a.Position.X) + (aDirX * t)),
                TNumber.CreateChecked(double.CreateChecked(a.Position.Y) + (aDirY * t)));
            return true;
        }

        /// <summary>
        /// Поиск точки пересечения луча с окружностью (возвращает ближайшую точку пересечения при t >= 0).
        /// </summary>
        /// <param name="ray">Луч.</param>
        /// <param name="circle">Окружность.</param>
        /// <param name="intersection">Точка пересечения.</param>
        /// <returns>Признак пересечения луча с окружностью.</returns>
        public static bool TryIntersect(in Ray2<TNumber> ray, in Circle2<TNumber> circle, out Vector2<TNumber> intersection)
        {
            var dirLen = double.CreateChecked(ray.Direction.Length);
            if (dirLen <= double.Epsilon)
            {
                intersection = Vector2<TNumber>.Zero;
                return false;
            }

            var ox = double.CreateChecked(ray.Position.X);
            var oy = double.CreateChecked(ray.Position.Y);
            var dx = double.CreateChecked(ray.Direction.X) / dirLen;
            var dy = double.CreateChecked(ray.Direction.Y) / dirLen;

            var cx = double.CreateChecked(circle.Center.X);
            var cy = double.CreateChecked(circle.Center.Y);
            var r = double.CreateChecked(circle.Radius);

            var mx = ox - cx;
            var my = oy - cy;
            var b = (mx * dx) + (my * dy);
            var c = (mx * mx) + (my * my) - (r * r);

            if (c > 0.0 && b > 0.0)
            {
                intersection = Vector2<TNumber>.Zero;
                return false;
            }

            var discr = (b * b) - c;
            if (discr < 0.0)
            {
                intersection = Vector2<TNumber>.Zero;
                return false;
            }

            var t = -b - Math.Sqrt(discr);
            if (t < 0.0)
            {
                t = -b + Math.Sqrt(discr);
                if (t < 0.0)
                {
                    intersection = Vector2<TNumber>.Zero;
                    return false;
                }
            }

            intersection = new Vector2<TNumber>(TNumber.CreateChecked(double.CreateChecked(ox) + (dx * t)),
                                                TNumber.CreateChecked(double.CreateChecked(oy) + (dy * t)));
            return true;
        }

        /// <summary>
        /// Поиск точки пересечения луча с прямоугольником (AABB).
        /// </summary>
        /// <param name="ray">Луч.</param>
        /// <param name="rect">Прямоугольник.</param>
        /// <param name="intersection">Точка пересечения.</param>
        /// <returns>Признак пересечения луча с прямоугольником.</returns>
        public static bool TryIntersect(in Ray2<TNumber> ray, in Rect2<TNumber> rect, out Vector2<TNumber> intersection)
        {
            var ox = double.CreateChecked(ray.Position.X);
            var oy = double.CreateChecked(ray.Position.Y);
            var dx = double.CreateChecked(ray.Direction.X);
            var dy = double.CreateChecked(ray.Direction.Y);

            var minX = double.CreateChecked(rect.Left);
            var maxX = double.CreateChecked(rect.Right);
            var minY = double.CreateChecked(rect.Top);
            var maxY = double.CreateChecked(rect.Bottom);

            var tMin = 0.0;
            var tMax = double.PositiveInfinity;

            if (Math.Abs(dx) <= double.Epsilon)
            {
                if (ox < minX || ox > maxX)
                {
                    intersection = Vector2<TNumber>.Zero;
                    return false;
                }
            }
            else
            {
                var invDx = 1.0 / dx;
                var tx1 = (minX - ox) * invDx;
                var tx2 = (maxX - ox) * invDx;
                tMin = Math.Max(tMin, Math.Min(tx1, tx2));
                tMax = Math.Min(tMax, Math.Max(tx1, tx2));
            }

            if (Math.Abs(dy) <= double.Epsilon)
            {
                if (oy < minY || oy > maxY)
                {
                    intersection = Vector2<TNumber>.Zero;
                    return false;
                }
            }
            else
            {
                var invDy = 1.0 / dy;
                var ty1 = (minY - oy) * invDy;
                var ty2 = (maxY - oy) * invDy;
                tMin = Math.Max(tMin, Math.Min(ty1, ty2));
                tMax = Math.Min(tMax, Math.Max(ty1, ty2));
            }

            if (tMax < tMin || tMax < 0.0)
            {
                intersection = Vector2<TNumber>.Zero;
                return false;
            }

            intersection = new Vector2<TNumber>(TNumber.CreateChecked(double.CreateChecked(ox) + (dx * tMin)),
                                                TNumber.CreateChecked(double.CreateChecked(oy) + (dy * tMin)));
            return true;
        }

        /// <summary>
        /// Проверка пересечения двух лучей, заданных позицией и направлением.
        /// </summary>
        /// <param name="rayPos1">Позиция первого луча.</param>
        /// <param name="rayDir1">Направление первого луча.</param>
        /// <param name="rayPos2">Позиция второго луча.</param>
        /// <param name="rayDir2">Направление второго луча.</param>
        /// <param name="hit">Полная информация о пересечении.</param>
        /// <returns>Тип пересечения.</returns>
        public static TIntersectType2D RayToRay(in Vector2<TNumber> rayPos1, in Vector2<TNumber> rayDir1,
            in Vector2<TNumber> rayPos2, in Vector2<TNumber> rayDir2, out TIntersectHit2D<TNumber> hit)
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
        /// <param name="rayA">Первый луч.</param>
        /// <param name="rayB">Второй луч.</param>
        /// <param name="hit">Полная информация о пересечении.</param>
        /// <returns>Признак пересечения двух лучей.</returns>
        public static bool TryIntersect(in Ray2<TNumber> rayA, in Ray2<TNumber> rayB, out TIntersectHit2D<TNumber> hit)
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

        /// <summary>
        /// Проверка пересечения луча и отрезка с возвратом полной информации.
        /// </summary>
        /// <param name="ray">Луч.</param>
        /// <param name="segment">Отрезок.</param>
        /// <param name="hit">Полная информация о пересечении.</param>
        /// <returns>Признак пересечения луча и отрезка.</returns>
        public static bool TryIntersect(in Ray2<TNumber> ray, in Segment2<TNumber> segment, out TIntersectHit2D<TNumber> hit)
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

        /// <summary>
        /// Проверка пересечения луча и окружности (возвращает точку входа, касание или отрезок хорды).
        /// </summary>
        /// <param name="ray">Луч.</param>
        /// <param name="circle">Окружность.</param>
        /// <param name="hit">Полная информация о пересечении.</param>
        /// <returns>Признак пересечения луча и окружности.</returns>
        public static bool TryIntersect(in Ray2<TNumber> ray, in Circle2<TNumber> circle, out TIntersectHit2D<TNumber> hit)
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

        /// <summary>
        /// Поиск ближайших точек между двумя лучами.
        /// </summary>
        /// <param name="rayA">Первый луч.</param>
        /// <param name="rayB">Второй луч.</param>
        /// <param name="pointA">Первая ближайшая точка.</param>
        /// <param name="pointB">Вторая ближайшая точка.</param>
        public static void ClosestPoints(in Ray2<TNumber> rayA, in Ray2<TNumber> rayB,
            out Vector2<TNumber> pointA, out Vector2<TNumber> pointB)
        {
            if (TryIntersect(in rayA, in rayB, out Vector2<TNumber> intersection))
            {
                pointA = intersection;
                pointB = intersection;
                return;
            }

            var pAOnB = rayB.ClosestPoint(in rayA.Position);
            var pBOnA = rayA.ClosestPoint(in rayB.Position);

            var d1 = Vector2<TNumber>.SqrDistance(in rayA.Position, in pAOnB);
            var d2 = Vector2<TNumber>.SqrDistance(in rayB.Position, in pBOnA);

            if (d1 <= d2)
            {
                pointA = rayA.Position;
                pointB = pAOnB;
            }
            else
            {
                pointA = pBOnA;
                pointB = rayB.Position;
            }
        }

        /// <summary>
        /// Поиск ближайших точек между лучом и отрезком.
        /// </summary>
        /// <param name="ray">Луч.</param>
        /// <param name="segment">Отрезок.</param>
        /// <param name="rayPoint">Первая ближайшая точка.</param>
        /// <param name="segmentPoint">Вторая ближайшая точка.</param>
        public static void ClosestPoints(in Ray2<TNumber> ray, in Segment2<TNumber> segment,
            out Vector2<TNumber> rayPoint, out Vector2<TNumber> segmentPoint)
        {
            var segDir = segment.Direction;
            var denom = Vector2<TNumber>.DotPerp(in ray.Direction, in segDir);
            if (Math.Abs(denom) > XMathConstants<TNumber>.ZeroTolerance)
            {
                var diff = segment.Start - ray.Position;
                var tRay = Vector2<TNumber>.DotPerp(in diff, in segDir) / denom;
                var tSeg = Vector2<TNumber>.DotPerp(in diff, in ray.Direction) / denom;

                if (tRay >= -XMathConstants<TNumber>.ZeroTolerance && tSeg is >= 0.0 and <= 1.0)
                {
                    var intersection = segment.GetPoint(tSeg);
                    rayPoint = intersection;
                    segmentPoint = intersection;
                    return;
                }
            }

            var c1Seg = segment.ClosestPoint(in ray.Position);
            var d1 = Vector2<TNumber>.SqrDistance(in ray.Position, in c1Seg);

            var c2Ray = ray.ClosestPoint(in segment.Start);
            var d2 = Vector2<TNumber>.SqrDistance(in c2Ray, in segment.Start);

            var c3Ray = ray.ClosestPoint(in segment.End);
            var d3 = Vector2<TNumber>.SqrDistance(in c3Ray, in segment.End);

            if (d1 <= d2 && d1 <= d3)
            {
                rayPoint = ray.Position;
                segmentPoint = c1Seg;
            }
            else if (d2 <= d3)
            {
                rayPoint = c2Ray;
                segmentPoint = segment.Start;
            }
            else
            {
                rayPoint = c3Ray;
                segmentPoint = segment.End;
            }
        }

        /// <summary>
        /// Поиск ближайших точек между лучом и окружностью.
        /// </summary>
        /// <param name="ray">Луч.</param>
        /// <param name="circle">Окружность.</param>
        /// <param name="rayPoint">Первая ближайшая точка.</param>
        /// <param name="circlePoint">Вторая ближайшая точка.</param>
        public static void ClosestPoints(in Ray2<TNumber> ray, in Circle2<TNumber> circle,
            out Vector2<TNumber> rayPoint, out Vector2<TNumber> circlePoint)
        {
            if (TryIntersect(in ray, in circle, out Vector2<TNumber> intersection))
            {
                rayPoint = intersection;
                circlePoint = intersection;
                return;
            }

            var closestOnRay = ray.ClosestPoint(in circle.Center);
            rayPoint = closestOnRay;
            circlePoint = circle.ClosestPoint(in closestOnRay);
        }

        /// <summary>
        /// Вычисление минимального расстояния между двумя лучами.
        /// </summary>
        /// <param name="rayA">Первый луч.</param>
        /// <param name="rayB">Второй луч.</param>
        /// <returns>Минимальное расстояние между двумя лучами.</returns>
        public static double Distance(in Ray2<TNumber> rayA, in Ray2<TNumber> rayB)
        {
            ClosestPoints(in rayA, in rayB, out var pointA, out var pointB);
            return double.CreateChecked(Vector2<TNumber>.Distance(in pointA, in pointB));
        }

        /// <summary>
        /// Вычисление минимального расстояния между лучом и отрезком.
        /// </summary>
        /// <param name="ray">Луч.</param>
        /// <param name="segment">Отрезок.</param>
        /// <returns>Минимальное расстояние между лучом и отрезком.</returns>
        public static double Distance(in Ray2<TNumber> ray, in Segment2<TNumber> segment)
        {
            ClosestPoints(in ray, in segment, out var rayPoint, out var segmentPoint);
            return double.CreateChecked(Vector2<TNumber>.Distance(in rayPoint, in segmentPoint));
        }

        /// <summary>
        /// Вычисление минимального расстояния между лучом и окружностью (0, если пересекаются).
        /// </summary>
        /// <param name="ray">Луч.</param>
        /// <param name="circle">Окружность.</param>
        /// <returns>Минимальное расстояние между лучом и окружностью.</returns>
        public static double Distance(in Ray2<TNumber> ray, in Circle2<TNumber> circle)
        {
            var dist = double.CreateChecked(ray.DistanceToPoint(in circle.Center)) - double.CreateChecked(circle.Radius);
            return dist <= 0.0 ? 0.0 : dist;
        }
        #endregion

        #region Fields
        /// <summary>
        /// Начальная точка (позиция) луча.
        /// </summary>
        public readonly Vector2<TNumber> Position;

        /// <summary>
        /// Вектор направления луча.
        /// </summary>
        public readonly Vector2<TNumber> Direction;
        #endregion

        #region Properties
        /// <summary>
        /// Признак корректности луча (вектор направления не является нулевым).
        /// </summary>
        public bool IsValid
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => double.CreateChecked(Direction.SqrLength) > XMathConstants.ZeroTolerance_D;
        }

        /// <summary>
        /// Нормаль к лучу (перпендикулярный вектор против часовой стрелки).
        /// </summary>
        public Vector2<TNumber> Normal
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Direction.PerpToCCW();
        }

        /// <summary>
        /// Единичная нормаль к лучу (против часовой стрелки).
        /// </summary>
        public Vector2<TNumber> UnitNormal
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Direction.UnitPerpToCCW();
        }

        /// <summary>
        /// Угол направления луча в радианах относительно оси X в диапазоне [-π, π].
        /// </summary>
        public TNumber AngleRadians
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => TNumber.CreateChecked(Math.Atan2(double.CreateChecked(Direction.Y), double.CreateChecked(Direction.X)));
        }

        /// <summary>
        /// Угол направления луча в градусах относительно оси X в диапазоне [-180, 180].
        /// </summary>
        public TNumber AngleDegrees
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => AngleRadians * TNumber.CreateChecked(double.CreateChecked(180.0 / Math.PI));
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует луч указанными позицией и направлением.
        /// </summary>
        /// <param name="position">Начальная точка луча.</param>
        /// <param name="direction">Вектор направления луча.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ray2(Vector2<TNumber> position, Vector2<TNumber> direction)
        {
            Position = position;
            Direction = direction;
        }

        /// <summary>
        /// Конструктор инициализирует луч координатами начала и направления.
        /// </summary>
        /// <param name="posX">Координата X начальной точки луча.</param>
        /// <param name="posY">Координата Y начальной точки луча.</param>
        /// <param name="dirX">Координата X вектора направления луча.</param>
        /// <param name="dirY">Координата Y вектора направления луча.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ray2(TNumber posX, TNumber posY, TNumber dirX, TNumber dirY)
        {
            Position = new Vector2<TNumber>(posX, posY);
            Direction = new Vector2<TNumber>(dirX, dirY);
        }

        /// <summary>
        /// Конструктор инициализирует луч копированием другого луча.
        /// </summary>
        /// <param name="source">Другой луч для копирования.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ray2(Ray2<TNumber> source)
        {
            Position = source.Position;
            Direction = source.Direction;
        }

        /// <summary>
        /// Конструктор инициализирует луч из векторов <see cref="System.Numerics.Vector2"/>.
        /// </summary>
        /// <param name="position">Вектор начальной точки луча.</param>
        /// <param name="direction">Вектор направления луча.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ray2(System.Numerics.Vector2 position, System.Numerics.Vector2 direction)
        {
            Position = new Vector2<TNumber>(position);
            Direction = new Vector2<TNumber>(direction);
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Конструктор инициализирует луч из векторов <see cref="UnityEngine.Vector2"/>.
        /// </summary>
        /// <param name="position">Вектор начальной точки луча.</param>
        /// <param name="direction">Вектор направления луча.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ray2(UnityEngine.Vector2 position, UnityEngine.Vector2 direction)
        {
            Position = new Vector2<TNumber>(position);
            Direction = new Vector2<TNumber>(direction);
        }

        /// <summary>
        /// Конструктор инициализирует луч из <see cref="UnityEngine.Ray2D"/>.
        /// </summary>
        /// <param name="source">Другой луч для копирования.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ray2(UnityEngine.Ray2D source)
        {
            Position = new Vector2<TNumber>(source.origin);
            Direction = new Vector2<TNumber>(source.direction);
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
            return obj is Ray2<TNumber> ray && Equals(ray);
        }

        /// <summary>
        /// Проверка равенства лучей по значению.
        /// </summary>
        /// <param name="other">Другой луч для сравнения.</param>
        /// <returns>Признак равенства текущего луча другому лучу.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(Ray2<TNumber> other)
        {
            return Position == other.Position && Direction == other.Direction;
        }

        /// <summary>
        /// Лексикографическое сравнение лучей (сначала по позиции, затем по направлению).
        /// </summary>
        /// <param name="other">Другой луч для сравнения.</param>
        /// <returns>Результат сравнения: <c>0</c> — лучи равны, <c>1</c> — текущий луч больше, <c>-1</c> — текущий луч меньше.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CompareTo(Ray2<TNumber> other)
        {
            var cmpPos = Position.CompareTo(other.Position);
            return cmpPos != 0 ? cmpPos : Direction.CompareTo(other.Direction);
        }

        /// <summary>
        /// Получение хеш-кода луча.
        /// </summary>
        /// <returns>Хеш-код луча.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override int GetHashCode()
        {
            return HashCode.Combine(Position, Direction);
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Текстовое представление луча.</returns>
        public override string ToString()
        {
            return string.Format(CultureInfo.InvariantCulture, ToStringFormat, Position.X, Position.Y, Direction.X, Direction.Y);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с указанным форматом компонент.
        /// </summary>
        /// <param name="format">Формат компонент.</param>
        /// <param name="formatProvider">Поставщик формата.</param>
        /// <returns>Текстовое представление луча с указанным форматом.</returns>
        public string ToString(string? format, IFormatProvider? formatProvider = null)
        {
            var provider = formatProvider ?? CultureInfo.InvariantCulture;
            return $"Pos = {Position.X.ToString(format, provider)}, {Position.Y.ToString(format, provider)}; Dir = {Direction.X.ToString(format, provider)}, {Direction.Y.ToString(format, provider)}";
        }

        /// <summary>
        /// Форматирование луча в буфер символов без аллокаций.
        /// </summary>
        /// <param name="destination">Буфер для хранения результата.</param>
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
        /// <returns>Текстовое представление только значений параметров луча.</returns>
        public string ToStringValue()
        {
            return string.Format(CultureInfo.InvariantCulture, ToStringFormatValue, Position.X, Position.Y, Direction.X, Direction.Y);
        }

        /// <summary>
        /// Преобразование к текстовому представлению только значений параметров с указанным форматом.
        /// </summary>
        /// <param name="format">Формат компонент.</param>
        /// <returns>Текстовое представление только значений параметров луча с указанным форматом.</returns>
        public string ToStringValue(string format)
        {
            var provider = CultureInfo.InvariantCulture;
            return $"{Position.X.ToString(format, provider)}; {Position.Y.ToString(format, provider)}; {Direction.X.ToString(format, provider)}; {Direction.Y.ToString(format, provider)}";
        }
        #endregion

        #region Operators
        /// <summary>
        /// Сравнение лучей на равенство.
        /// </summary>
        /// <param name="left">Левый луч для сравнения.</param>
        /// <param name="right">Правый луч для сравнения.</param>
        /// <returns>Признак равенства двух лучей.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator ==(Ray2<TNumber> left, Ray2<TNumber> right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Сравнение лучей на неравенство.
        /// </summary>
        /// <param name="left">Левый луч для сравнения.</param>
        /// <param name="right">Правый луч для сравнения.</param>
        /// <returns>Признак неравенства двух лучей.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator !=(Ray2<TNumber> left, Ray2<TNumber> right)
        {
            return !left.Equals(right);
        }

        /// <summary>
        /// Лексикографическое сравнение "меньше".
        /// </summary>
        /// <param name="left">Левый луч для сравнения.</param>
        /// <param name="right">Правый луч для сравнения.</param>
        /// <returns>Признак "меньше" двух лучей.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <(Ray2<TNumber> left, Ray2<TNumber> right)
        {
            return left.CompareTo(right) < 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "больше".
        /// </summary>
        /// <param name="left">Левый луч для сравнения.</param>
        /// <param name="right">Правый луч для сравнения.</param>
        /// <returns>Признак "больше" двух лучей.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >(Ray2<TNumber> left, Ray2<TNumber> right)
        {
            return left.CompareTo(right) > 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "меньше или равно".
        /// </summary>
        /// <param name="left">Левый луч для сравнения.</param>
        /// <param name="right">Правый луч для сравнения.</param>
        /// <returns>Признак "меньше или равно" двух лучей.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <=(Ray2<TNumber> left, Ray2<TNumber> right)
        {
            return left.CompareTo(right) <= 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "больше или равно".
        /// </summary>
        /// <param name="left">Левый луч для сравнения.</param>
        /// <param name="right">Правый луч для сравнения.</param>
        /// <returns>Признак "больше или равно" двух лучей.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >=(Ray2<TNumber> left, Ray2<TNumber> right)
        {
            return left.CompareTo(right) >= 0;
        }

        /// <summary>
        /// Обратный луч (с противоположным направлением из той же точки).
        /// </summary>
        /// <param name="ray">Луч для инвертирования.</param>
        /// <returns>Инвертированный луч.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Ray2<TNumber> operator -(Ray2<TNumber> ray)
        {
            return new Ray2<TNumber>(ray.Position, -ray.Direction);
        }
        #endregion

        #region Operators conversion
        /// <summary>
        /// Неявное преобразование луча в бесконечную прямую <see cref="Line2{TNumber}"/>.
        /// </summary>
        /// <param name="ray">Луч для преобразования.</param>
        /// <returns>Бесконечная прямая, соответствующая лучу.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator Line2<TNumber>(Ray2<TNumber> ray)
        {
            return new Line2<TNumber>(ray.Position, ray.Direction);
        }

        /// <summary>
        /// Явное преобразование прямой <see cref="Line2{TNumber}"/> в луч.
        /// </summary>
        /// <param name="line">Прямая для преобразования.</param>
        /// <returns>Луч, соответствующий прямой.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static explicit operator Ray2<TNumber>(Line2<TNumber> line)
        {
            return new Ray2<TNumber>(line.Position, line.Direction);
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Неявное преобразование в <see cref="UnityEngine.Ray2D"/>.
        /// </summary>
        /// <param name="ray">Луч для преобразования.</param>
        /// <returns>Ray2D, соответствующий лучу.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator UnityEngine.Ray2D(Ray2<TNumber> ray)
        {
            return new UnityEngine.Ray2D(ray.Position.ToUnityVector2(), ray.Direction.ToUnityVector2());
        }

        /// <summary>
        /// Явное преобразование из <see cref="UnityEngine.Ray2D"/>.
        /// </summary>
        /// <param name="ray">Ray2D для преобразования.</param>
        /// <returns>Луч, соответствующий Ray2D.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static explicit operator Ray2<TNumber>(UnityEngine.Ray2D ray)
        {
            return new Ray2<TNumber>(ray);
        }
#endif
        #endregion

        #region Main methods
        /// <summary>
        /// Возвращает копию луча с изменённой позицией.
        /// </summary>
        /// <param name="position">Новая позиция луча.</param>
        /// <returns>Копию луча с изменённой позицией.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ray2<TNumber> WithPosition(in Vector2<TNumber> position) => new(position, Direction);

        /// <summary>
        /// Возвращает копию луча с изменённым направлением.
        /// </summary>
        /// <param name="direction">Новое направление луча.</param>
        /// <returns>Копию луча с изменённым направлением.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ray2<TNumber> WithDirection(in Vector2<TNumber> direction) => new(Position, direction);

        /// <summary>
        /// Возвращает луч с нормализованным вектором направления.
        /// </summary>
        /// <returns>Луч с нормализованным вектором направления.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ray2<TNumber> Normalized() => new(Position, Direction.Normalized);

        /// <summary>
        /// Возвращает луч с противоположным направлением.
        /// </summary>
        /// <returns>Луч с противоположным направлением.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ray2<TNumber> Reversed() => new(Position, -Direction);

        /// <summary>
        /// Возвращает луч, смещённый на заданный вектор.
        /// </summary>
        /// <param name="offset">Вектор смещения.</param>
        /// <returns>Луч, смещённый на заданный вектор.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ray2<TNumber> Offset(in Vector2<TNumber> offset) => new(Position + offset, Direction);

        /// <summary>
        /// Получение точки на луче по параметру расстояния от <see cref="Position"/> (для t >= 0).
        /// </summary>
        /// <param name="distance">Расстояние от <see cref="Position"/>.</param>
        /// <returns>Точка на луче по параметру расстояния от <see cref="Position"/> (для t >= 0).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> GetPoint(TNumber distance)
        {
            return GetPoint(double.CreateChecked(distance));
        }

        /// <summary>
        /// Получение точки на луче по параметру расстояния от <see cref="Position"/> (для t >= 0).
        /// </summary>
        /// <param name="distance">Расстояние от <see cref="Position"/>.</param>
        /// <returns>Точка на луче по параметру расстояния от <see cref="Position"/> (для t >= 0).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> GetPoint(double distance)
        {
            return new Vector2<TNumber>(
                TNumber.CreateChecked(double.CreateChecked(Position.X) + (double.CreateChecked(Direction.X) * distance)),
                TNumber.CreateChecked(double.CreateChecked(Position.Y) + (double.CreateChecked(Direction.Y) * distance)));
        }

        /// <summary>
        /// Вычисление неотрицательного параметра проекции точки на луч (t >= 0).
        /// </summary>
        /// <param name="point">Точка для проверки.</param>
        /// <returns>Неотрицательный параметр проекции точки на луч (t >= 0).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber ProjectParameter(in Vector2<TNumber> point)
        {
            var sqrLen = double.CreateChecked(Direction.SqrLength);
            if (sqrLen <= XMathConstants.ZeroTolerance_D)
            {
                return TNumber.CreateChecked(0.0);
            }

            var diffX = double.CreateChecked(point.X) - double.CreateChecked(Position.X);
            var diffY = double.CreateChecked(point.Y) - double.CreateChecked(Position.Y);
            var dirX = double.CreateChecked(Direction.X);
            var dirY = double.CreateChecked(Direction.Y);

            var t = ((diffX * dirX) + (diffY * dirY)) / sqrLen;
            return TNumber.CreateChecked(Math.Max(0.0, t));
        }

        /// <summary>
        /// Трансформация луча матрицей <see cref="Matrix3x2{TNumber}"/>.
        /// </summary>
        /// <param name="matrix">Матрица трансформации.</param>
        /// <returns>Трансформированный луч.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ray2<TNumber> Transform(in Matrix3x2<TNumber> matrix)
        {
            var newPos = Position.TransformAsPoint(in matrix);
            var newDir = Position == Vector2<TNumber>.Zero
                ? Direction.TransformAsVector(in matrix)
                : ((Position + Direction).TransformAsPoint(in matrix) - newPos);
            return new Ray2<TNumber>(newPos, newDir);
        }

        /// <summary>
        /// Аппроксимация равенства двух лучей.
        /// </summary>
        /// <param name="other">Другой луч для проверки.</param>
        /// <param name="epsilon">Погрешность.</param>
        /// <returns>Признак приблизительного равенства двух лучей.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Approximately(in Ray2<TNumber> other, double epsilon = 0.001)
        {
            return Approximately(in this, in other, epsilon);
        }

        /// <summary>
        /// Сериализация луча в строку формата "PosX;PosY;DirX;DirY".
        /// </summary>
        /// <returns>Строка, содержащая сериализованные значения луча.</returns>
        public string SerializeToString()
        {
            return string.Create(CultureInfo.InvariantCulture, $"{Position.X};{Position.Y};{Direction.X};{Direction.Y}");
        }
        #endregion

        #region Closest, Distance and Intersect methods
        /// <summary>
        /// Вычисление ближайшей точки на луче (учитывая ограничение t >= 0) к заданной точке.
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Ближайшая точка на луче (учитывая ограничение t >= 0) к заданной точке.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> ClosestPoint(in Vector2<TNumber> point)
        {
            var t = ProjectParameter(in point);
            return GetPoint(t);
        }

        /// <summary>
        /// Вычисление кратчайшего расстояния от точки до луча.
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Кратчайшее расстояние от точки до луча.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber DistanceToPoint(in Vector2<TNumber> point)
        {
            var closest = ClosestPoint(in point);
            var target = new Vector2<TNumber>(TNumber.CreateChecked(point.X), TNumber.CreateChecked(point.Y));
            return Vector2<TNumber>.Distance(in closest, in target);
        }

        /// <summary>
        /// Проверка принадлежности точки лучу (с учётом направления t >= 0) с заданной погрешностью.
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <param name="epsilon">Погрешность.</param>
        /// <returns>Признак принадлежности точки лучу с заданной погрешностью.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(in Vector2<TNumber> point, double epsilon = 0.001)
        {
            return DistanceToPoint(in point) <= TNumber.CreateChecked(epsilon);
        }

        /// <summary>
        /// Проверка пересечения с другим лучом (возвращает <see cref="TIntersectType2D"/>).
        /// </summary>
        /// <param name="ray">Другой луч.</param>
        /// <returns>Тип пересечения.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TIntersectType2D IntersectRay(in Ray2<TNumber> ray)
        {
            return RayToRay(in Position, in Direction, in ray.Position, in ray.Direction, out _);
        }

        /// <summary>
        /// Поиск ближайших точек между этим лучом и другим лучом.
        /// </summary>
        /// <param name="other">Другой луч.</param>
        /// <param name="thisPoint">Первая ближайшая точка.</param>
        /// <param name="otherPoint">Вторая ближайшая точка.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ClosestPoints(in Ray2<TNumber> other, out Vector2<TNumber> thisPoint, out Vector2<TNumber> otherPoint)
            => ClosestPoints(in this, in other, out thisPoint, out otherPoint);

        /// <summary>
        /// Поиск ближайших точек между этим лучом и отрезком.
        /// </summary>
        /// <param name="segment">Отрезок.</param>
        /// <param name="rayPoint">Первая ближайшая точка.</param>
        /// <param name="segmentPoint">Вторая ближайшая точка.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ClosestPoints(in Segment2<TNumber> segment, out Vector2<TNumber> rayPoint, out Vector2<TNumber> segmentPoint)
            => ClosestPoints(in this, in segment, out rayPoint, out segmentPoint);

        /// <summary>
        /// Поиск ближайших точек между этим лучом и окружностью.
        /// </summary>
        /// <param name="circle">Окружность.</param>
        /// <param name="rayPoint">Первая ближайшая точка.</param>
        /// <param name="circlePoint">Вторая ближайшая точка.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ClosestPoints(in Circle2<TNumber> circle, out Vector2<TNumber> rayPoint, out Vector2<TNumber> circlePoint)
            => ClosestPoints(in this, in circle, out rayPoint, out circlePoint);

        /// <summary>
        /// Вычисление минимального расстояния между этим лучом и другим лучом.
        /// </summary>
        /// <param name="other">Другой луч.</param>
        /// <returns>Минимальное расстояние между этим лучом и другим лучом.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public double Distance(in Ray2<TNumber> other) => Distance(in this, in other);

        /// <summary>
        /// Вычисление минимального расстояния между этим лучом и отрезком.
        /// </summary>
        /// <param name="segment">Отрезок.</param>
        /// <returns>Минимальное расстояние между этим лучом и отрезком.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public double Distance(in Segment2<TNumber> segment) => Distance(in this, in segment);

        /// <summary>
        /// Вычисление минимального расстояния между этим лучом и окружностью.
        /// </summary>
        /// <param name="circle">Окружность.</param>
        /// <returns>Минимальное расстояние между этим лучом и окружностью.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public double Distance(in Circle2<TNumber> circle) => Distance(in this, in circle);

        /// <summary>
        /// Проверка пересечения этого луча с другим лучом.
        /// </summary>
        /// <param name="other">Другой луч.</param>
        /// <param name="intersection">Точка пересечения.</param>
        /// <param name="epsilon">Погрешность.</param>
        /// <returns>Признак пересечения этого луча с другим лучом.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryIntersect(in Ray2<TNumber> other, out Vector2<TNumber> intersection, double epsilon = 1e-9)
            => TryIntersect(in this, in other, out intersection, epsilon);

        /// <summary>
        /// Проверка пересечения этого луча с другим лучом с возвратом полной информации.
        /// </summary>
        /// <param name="other">Другой луч.</param>
        /// <param name="hit">Полная информация о пересечении.</param>
        /// <returns>Признак пересечения этого луча с другим лучом.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryIntersect(in Ray2<TNumber> other, out TIntersectHit2D<TNumber> hit)
            => TryIntersect(in this, in other, out hit);

        /// <summary>
        /// Проверка пересечения этого луча с отрезком с возвратом полной информации.
        /// </summary>
        /// <param name="segment">Отрезок.</param>
        /// <param name="hit">Полная информация о пересечении.</param>
        /// <returns>Признак пересечения этого луча с отрезком.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryIntersect(in Segment2<TNumber> segment, out TIntersectHit2D<TNumber> hit)
            => TryIntersect(in this, in segment, out hit);

        /// <summary>
        /// Проверка пересечения этого луча с окружностью.
        /// </summary>
        /// <param name="circle">Окружность.</param>
        /// <param name="intersection">Точка пересечения.</param>
        /// <returns>Признак пересечения этого луча с окружностью.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryIntersect(in Circle2<TNumber> circle, out Vector2<TNumber> intersection)
            => TryIntersect(in this, in circle, out intersection);

        /// <summary>
        /// Проверка пересечения этого луча с окружностью с возвратом полной информации.
        /// </summary>
        /// <param name="circle">Окружность.</param>
        /// <param name="hit">Полная информация о пересечении.</param>
        /// <returns>Признак пересечения этого луча с окружностью.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryIntersect(in Circle2<TNumber> circle, out TIntersectHit2D<TNumber> hit)
            => TryIntersect(in this, in circle, out hit);

        /// <summary>
        /// Проверка пересечения этого луча с прямоугольником.
        /// </summary>
        /// <param name="rect">Прямоугольник.</param>
        /// <param name="intersection">Точка пересечения.</param>
        /// <returns>Признак пересечения этого луча с прямоугольником.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryIntersect(in Rect2<TNumber> rect, out Vector2<TNumber> intersection)
            => TryIntersect(in this, in rect, out intersection);
        #endregion

        #region Convert methods
        /// <summary>
        /// Конвертация луча в другой числовой тип <typeparamref name="TTarget"/>.
        /// </summary>
        /// <typeparam name="TTarget">Числовой тип для конвертации.</typeparam>
        /// <returns>Луч, конвертированный в другой числовой тип <typeparamref name="TTarget"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ray2<TTarget> Cast<TTarget>()
            where TTarget : unmanaged, INumber<TTarget>
        {
            return new Ray2<TTarget>(Position.Cast<TTarget>(), Direction.Cast<TTarget>());
        }

        /// <summary>
        /// Преобразование луча в бесконечную прямую <see cref="Line2{TNumber}"/>.
        /// </summary>
        /// <returns>Бесконечная прямая, соответствующая лучу.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line2<TNumber> ToLine2()
        {
            return new Line2<TNumber>(Position, Direction);
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Преобразование в луч <see cref="UnityEngine.Ray2D"/>.
        /// </summary>
        /// <returns>Луч, преобразованный в <see cref="UnityEngine.Ray2D"/>.</returns>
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