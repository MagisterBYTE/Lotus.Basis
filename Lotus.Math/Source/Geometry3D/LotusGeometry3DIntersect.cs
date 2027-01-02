using System;

namespace Lotus.Maths
{
    /** \addtogroup MathGeometry3D
	*@{*/
    /// <summary>
    /// Тип пересечения в 3D пространстве.
    /// </summary>
    public enum TIntersectType3D
    {
        /// <summary>
        /// Пересечения нет.
        /// </summary>
        None,

        /// <summary>
        /// Пересечения представляет собой точку.
        /// Обычно пересечения луча с геометрическими объектами.
        /// </summary>
        Point,

        /// <summary>
        /// Пересечения представляет собой сегмент.
        /// </summary>
        Segment,

        /// <summary>
        /// Пересечения представляет собой луч.
        /// </summary>
        Ray,

        /// <summary>
        /// Пересечения представляет собой линию.
        /// </summary>
        Line,

        /// <summary>
        /// Пересечения представляет собой полигон.
        /// </summary>
        Polygon,

        /// <summary>
        /// Пересечения представляет собой плоскость.
        /// </summary>
        Plane,

        /// <summary>
        /// Другой тип пересечения.
        /// </summary>
        Other
    }

    /// <summary>
    /// Структура для хранения информации о пересечении в 3D пространстве.
    /// </summary>
    public struct TIntersectHit3D
    {
        #region Fields
        /// <summary>
        /// Дистанция.
        /// </summary>
        public double Distance;

        /// <summary>
        /// Барицентрические координаты.
        /// </summary>
        public Vector3d BarycentricCoordinate;

        /// <summary>
        /// Первая точка попадания.
        /// </summary>
        public Vector3d Point1;

        /// <summary>
        /// Вторая точка попадания.
        /// </summary>
        public Vector3d Point2;

        /// <summary>
        /// Тип пересечения.
        /// </summary>
        public TIntersectType3D IntersectType;
        #endregion
    }

    /// <summary>
    /// Структура для хранения информации о пересечении в 3D пространстве.
    /// </summary>
    public struct TIntersectHit3Df
    {
        #region Static methods
        /// <summary>
        /// Нет пересечения.
        /// </summary>
        /// <returns>Информация о пересечении.</returns>
        public static TIntersectHit3Df None()
        {
            var hit = new TIntersectHit3Df
            {
                IntersectType = TIntersectType3D.None
            };
            return hit;
        }

        /// <summary>
        /// Пересечения представляет собой точку.
        /// </summary>
        /// <param name="point">Точка пересечения.</param>
        /// <returns>Информация о пересечении.</returns>
        public static TIntersectHit3Df Point(in Vector3f point)
        {
            var hit = new TIntersectHit3Df
            {
                IntersectType = TIntersectType3D.Point,
                Point1 = point
            };
            return hit;
        }

        /// <summary>
        /// Пересечения представляет собой точку.
        /// </summary>
        /// <param name="point">Точка пересечения.</param>
        /// <param name="distance">Дистанция пересечения.</param>
        /// <returns>Информация о пересечении.</returns>
        public static TIntersectHit3Df Point(in Vector3f point, float distance)
        {
            var hit = new TIntersectHit3Df
            {
                IntersectType = TIntersectType3D.Point,
                Point1 = point,
                Distance = distance
            };
            return hit;
        }

        /// <summary>
        /// Пересечения представляет собой отрезок.
        /// </summary>
        /// <param name="point1">Первая точка пересечения.</param>
        /// <param name="point2">Вторая точка пересечения.</param>
        /// <returns>Информация о пересечении.</returns>
        public static TIntersectHit3Df Segment(in Vector3f point1, in Vector3f point2)
        {
            var hit = new TIntersectHit3Df
            {
                IntersectType = TIntersectType3D.Segment,
                Point1 = point1,
                Point2 = point2
            };
            return hit;
        }
        #endregion

        #region Fields
        /// <summary>
        /// Тип пересечения.
        /// </summary>
        public TIntersectType3D IntersectType;

        /// <summary>
        /// Дистанция.
        /// </summary>
        public float Distance;

        /// <summary>
        /// Барицентрические координаты.
        /// </summary>
        public Vector3f BarycentricCoordinate;

        /// <summary>
        /// Первая точка попадания.
        /// </summary>
        public Vector3f Point1;

        /// <summary>
        /// Вторая точка попадания.
        /// </summary>
        public Vector3f Point2;
        #endregion
    }

    /// <summary>
    /// Статический класс реализующий методы для работы с пересечением в 3D.
    /// </summary>
    public static class XIntersect3D
    {
        #region Point - Line 
        /// <summary>
        /// Проверка нахождения точки на линии.
        /// </summary>
        /// <param name="point">Проверяемая точка.</param>
        /// <param name="line">Линия.</param>
        /// <returns>Статус нахождения.</returns>
        public static bool PointLine(Vector3f point, Line3f line)
        {
            return PointLine(point, line.Position, line.Direction);
        }

        /// <summary>
        /// Проверка нахождения точки на линии.
        /// </summary>
        /// <param name="point">Проверяемая точка.</param>
        /// <param name="linePos">Позиция линии.</param>
        /// <param name="lineDir">Направление линии.</param>
        /// <returns>Статус нахождения.</returns>
        public static bool PointLine(Vector3f point, Vector3f linePos, Vector3f lineDir)
        {
            return XDistance3D.PointLine(point, linePos, lineDir) < XGeometry3D.Epsilon_f;
        }
        #endregion

        #region Point - Ray 
        /// <summary>
        /// Проверка на пересечении/нахождении некоторой точки на луче.
        /// </summary>
        /// <param name="point">Проверяемая точка.</param>
        /// <param name="ray">Луч.</param>
        /// <param name="length">Длина до этой точке, если она находится на луче.</param>
        /// <returns>Тип пересечения.</returns>
        public static TIntersectType3D PointRay(in Vector3d point, in Ray3d ray, out double length)
        {
            var delta = point - ray.Position;
            var tim = new Vector3d(delta.X / ray.Direction.X, delta.Y / ray.Direction.Y,
                delta.Z / ray.Direction.Z);

            // Сравниваем по компонентно
            if (XMath.Approximately(tim.X, tim.Y) && XMath.Approximately(tim.Y, tim.Z))
            {
                length = tim.X;
                return TIntersectType3D.None;
            }
            else
            {
                length = 0;
                return TIntersectType3D.Point;
            }
        }

        /// <summary>
        /// Проверка на нахождение точки на луче.
        /// </summary>
        /// <param name="point">Проверяемая точка.</param>
        /// <param name="ray">Луч.</param>
        /// <returns>Статус нахождения.</returns>
        public static bool PointRay(Vector3f point, Ray3f ray)
        {
            return PointRay(point, ray.Position, ray.Direction);
        }

        /// <summary>
        /// Проверка на нахождение точки на луче.
        /// </summary>
        /// <param name="point">Проверяемая точка.</param>
        /// <param name="rayPos">Позиция луча.</param>
        /// <param name="rayDir">Направление луча.</param>
        /// <returns>Статус нахождения.</returns>
        public static bool PointRay(Vector3f point, Vector3f rayPos, Vector3f rayDir)
        {
            return XDistance3D.PointRay(point, rayPos, rayDir) < XGeometry3D.Epsilon_f;
        }
        #endregion

        #region Point - Segment 
        /// <summary>
        /// Проверка нахождения точки на отрезке.
        /// </summary>
        /// <param name="point">Проверяемая точка.</param>
        /// <param name="segment">Отрезок.</param>
        /// <returns>Статус нахождения.</returns>
        public static bool PointSegment(in Vector3f point, in Segment3f segment)
        {
            return PointSegment(in point, in segment.Start, in segment.End);
        }

        /// <summary>
        /// Проверка нахождения точки на отрезке.
        /// </summary>
        /// <param name="point">Проверяемая точка.</param>
        /// <param name="start">Начало отрезка.</param>
        /// <param name="end">Конец отрезка.</param>
        /// <returns>Статус нахождения.</returns>
        public static bool PointSegment(in Vector3f point, in Vector3f start, in Vector3f end)
        {
            return XDistance3D.PointSegment(point, start, end) < XGeometry3D.Epsilon_f;
        }
        #endregion

        #region Point - Sphere 
        /// <summary>
        /// Проверка на попадание точки в область сферы.
        /// </summary>
        /// <param name="point">Проверяемая точка.</param>
        /// <param name="sphere">Сфера.</param>
        /// <returns>Статус попадания.</returns>
        public static bool PointSphere(in Vector3f point, in Sphere3f sphere)
        {
            return PointSphere(in point, in sphere.Center, sphere.Radius);
        }

        /// <summary>
        /// Проверка на попадание точки в область сферы.
        /// </summary>
        /// <param name="point">Проверяемая точка.</param>
        /// <param name="sphereCenter">Центр сферы.</param>
        /// <param name="sphereRadius">Радиус сферы.</param>
        /// <returns>Статус попадания.</returns>
        public static bool PointSphere(in Vector3f point, in Vector3f sphereCenter, float sphereRadius)
        {
            // For points on the sphere's surface magnitude is more stable than SqrLength
            return (point - sphereCenter).SqrLength < (sphereRadius * sphereRadius) + XGeometry3D.Epsilon_f;
        }
        #endregion

        #region Line - Line 
        /// <summary>
        /// Проверка пересечения двух линий.
        /// </summary>
        /// <param name="lineA">Первая линия.</param>
        /// <param name="lineB">Вторая линия.</param>
        /// <returns>Статус пересечения линий.</returns>
        public static bool LineLine(in Line3f lineA, in Line3f lineB)
        {
            return LineLine(in lineA.Position, in lineA.Direction, in lineB.Position, in lineB.Direction, out _);
        }

        /// <summary>
        /// Проверка пересечения двух линий.
        /// </summary>
        /// <param name="lineA">Первая линия.</param>
        /// <param name="lineB">Вторая линия.</param>
        /// <param name="hit">Точка пересечения линий если они пересекаются.</param>
        /// <returns>Статус пересечения линий.</returns>
        public static bool LineLine(in Line3f lineA, in Line3f lineB, out Vector3f hit)
        {
            return LineLine(in lineA.Position, in lineA.Direction, in lineB.Position, in lineB.Direction, out hit);
        }

        /// <summary>
        /// Проверка пересечения двух линий.
        /// </summary>
        /// <param name="posA">Позиция первой линии.</param>
        /// <param name="dirA">Направление первой линии.</param>
        /// <param name="posB">Позиция второй линии.</param>
        /// <param name="dirB">Направление второй линии.</param>
        /// <returns>Статус пересечения линий.</returns>
        public static bool LineLine(in Vector3f posA, in Vector3f dirA, in Vector3f posB, in Vector3f dirB)
        {
            return LineLine(in posA, in dirA, in posB, in dirB, out _);
        }

        /// <summary>
        /// Проверка пересечения двух линий.
        /// </summary>
        /// <param name="posA">Позиция первой линии.</param>
        /// <param name="dirA">Направление первой линии.</param>
        /// <param name="posB">Позиция второй линии.</param>
        /// <param name="dirB">Направление второй линии.</param>
        /// <param name="hit">Точка пересечения линий если они пересекаются.</param>
        /// <returns>Статус пересечения линий.</returns>
        public static bool LineLine(in Vector3f posA, in Vector3f dirA, in Vector3f posB, in Vector3f dirB,
            out Vector3f hit)
        {
            var sqrLengthA = dirA.SqrLength;
            var sqrLengthB = dirB.SqrLength;
            var dotAB = Vector3f.Dot(in dirA, in dirB);

            var denominator = (sqrLengthA * sqrLengthB) - (dotAB * dotAB);
            var posBToA = posA - posB;
            var a = Vector3f.Dot(in dirA, in posBToA);
            var b = Vector3f.Dot(in dirB, in posBToA);

            Vector3f closestPointA;
            Vector3f closestPointB;
            if (Math.Abs(denominator) < XGeometry3D.Epsilon_f)
            {
                // Parallel
                var distanceB = dotAB > sqrLengthB ? a / dotAB : b / sqrLengthB;

                closestPointA = posA;
                closestPointB = posB + (dirB * distanceB);
            }
            else
            {
                // Not parallel
                var distanceA = ((sqrLengthA * b) - (dotAB * a)) / denominator;
                var distanceB = ((dotAB * b) - (sqrLengthB * a)) / denominator;

                closestPointA = posA + (dirA * distanceA);
                closestPointB = posB + (dirB * distanceB);
            }

            if ((closestPointB - closestPointA).SqrLength < XGeometry3D.Epsilon_f)
            {
                hit = closestPointA;
                return true;
            }
            hit = Vector3f.Zero;
            return false;
        }
        #endregion

        #region Line - Sphere 
        /// <summary>
        /// Проверка на пересечения линии и сферы.
        /// </summary>
        /// <param name="line">Линия.</param>
        /// <param name="sphere">Сфера.</param>
        /// <returns>Статус пересечения.</returns>
        public static bool LineSphere(in Line3f line, in Sphere3f sphere)
        {
            return LineSphere(in line.Position, in line.Direction, in sphere.Center, sphere.Radius, out _);
        }

        /// <summary>
        /// Проверка на пересечения линии и сферы.
        /// </summary>
        /// <param name="line">Линия.</param>
        /// <param name="sphere">Сфера.</param>
        /// <param name="hit">Информация о пересечении.</param>
        /// <returns>Статус пересечения.</returns>
        public static bool LineSphere(in Line3f line, in Sphere3f sphere, out TIntersectHit3Df hit)
        {
            return LineSphere(in line.Position, in line.Direction, in sphere.Center, sphere.Radius, out hit);
        }

        /// <summary>
        /// Проверка на пересечения линии и сферы.
        /// </summary>
        /// <param name="linePos">Позиция линии.</param>
        /// <param name="lineDir">Направление линии.</param>
        /// <param name="sphereCenter">Центр сферы.</param>
        /// <param name="sphereRadius">Радиус сферы.</param>
        /// <returns>Статус пересечения.</returns>
        public static bool LineSphere(in Vector3f linePos, in Vector3f lineDir, in Vector3f sphereCenter, float sphereRadius)
        {
            return LineSphere(in linePos, in lineDir, in sphereCenter, sphereRadius, out _);
        }

        /// <summary>
        /// Проверка на пересечения линии и сферы.
        /// </summary>
        /// <param name="linePos">Позиция линии.</param>
        /// <param name="lineDir">Направление линии.</param>
        /// <param name="sphereCenter">Центр сферы.</param>
        /// <param name="sphereRadius">Радиус сферы.</param>
        /// <param name="hit">Информация о пересечении.</param>
        /// <returns>Статус пересечения.</returns>
        public static bool LineSphere(in Vector3f linePos, in Vector3f lineDir, in Vector3f sphereCenter, float sphereRadius,
            out TIntersectHit3Df hit)
        {
            var posToCenter = sphereCenter - linePos;
            var centerProjection = Vector3f.Dot(in lineDir, in posToCenter);
            var sqrDistanceToLine = posToCenter.SqrLength - (centerProjection * centerProjection);

            var sqrDistanceToIntersection = (sphereRadius * sphereRadius) - sqrDistanceToLine;
            if (sqrDistanceToIntersection < -XGeometry3D.Epsilon_f)
            {
                hit = TIntersectHit3Df.None();
                return false;
            }
            if (sqrDistanceToIntersection < XGeometry3D.Epsilon_f)
            {
                hit = TIntersectHit3Df.Point(linePos + (lineDir * centerProjection));
                return true;
            }

            var distanceToIntersection = XMath.Sqrt(sqrDistanceToIntersection);
            var distanceA = centerProjection - distanceToIntersection;
            var distanceB = centerProjection + distanceToIntersection;

            var pointA = linePos + (lineDir * distanceA);
            var pointB = linePos + (lineDir * distanceB);
            hit = TIntersectHit3Df.Segment(pointA, pointB);
            return true;
        }
        #endregion Line-Sphere

        #region Ray - Ray 
        /// <summary>
        /// Проверка на пересечении/совпадения лучей.
        /// </summary>
        /// <param name="ray1">Первый луч.</param>
        /// <param name="ray2">Второй луч.</param>
        /// <param name="point">Точка пересечения лучей, если они пересекаются.</param>
        /// <returns>Тип пересечения.</returns>
        public static TIntersectType3D RayToRay(in Ray3d ray1, in Ray3d ray2, out Vector3d point)
        {
            point = Vector3d.Zero;
            return TIntersectType3D.None;
        }
        #endregion

        #region Ray - Plane 
        /// <summary>
        /// Проверка на пересечение луча и плоскости.
        /// </summary>
        /// <param name="ray">Луч.</param>
        /// <param name="plane">Плоскость.</param>
        /// <param name="point">Точка пересечения, если они пересекаются.</param>
        /// <returns>Тип пересечения.</returns>
        public static TIntersectType3D RayToPlane(in Ray3d ray, in Plane3d plane, out Vector3d point)
        {
            var dot = Vector3d.Dot(in ray.Direction, in plane.Normal);
            var distance = plane.GetDistanceToPoint(in ray.Position);

            // Не должно быть равным нулю
            if (XMath.Approximately(dot, 0) == false)
            {
                // Направление луча не параллельно плоскости. Пересечение есть
                // Точка пересечения
                point = ray.Position + (ray.Direction * (distance / dot));

                return TIntersectType3D.Point;
            }

            point = Vector3d.Zero;

            // А может на луч лежит плоскости
            if (XMath.Approximately(distance, XGeometry3D.Epsilon_d))
            {
                return TIntersectType3D.Line;
            }

            return TIntersectType3D.None;
        }
        #endregion

        #region Ray - Sphere 
        /// <summary>
        /// Проверка на пересечение луча и сферы. Используется аналитическое решение.
        /// </summary>
        /// <param name="ray">Луч.</param>
        /// <param name="position">Позиция центра сферы.</param>
        /// <param name="radius">Радиус сферы.</param>
        /// <param name="point">Точка пересечения, если они пересекаются.</param>
        /// <returns>Тип пересечения.</returns>
        public static TIntersectType3D RayToSphere(in Ray3d ray, in Vector3d position, float radius, out Vector3d point)
        {
            point = Vector3d.Zero;

            var l = ray.Direction.X;
            var m = ray.Direction.Y;
            var n = ray.Direction.Z;

            var dx = ray.Position.X - position.X;
            var dy = ray.Position.Y - position.Y;
            var dz = ray.Position.Z - position.Z;

            var a = (l * l) + (m * m) + (n * n);
            var b = (2 * dx * l) + (2 * dy * m) + (2 * dz * n);
            var c = (dx * dx) + (dy * dy * dz * dz) - (radius * radius);

            var result = XMathSolverEquations.SolveQuadraticEquation(a, b, c, out var t1, out var t2);
            if (result == -1)
            {
                return TIntersectType3D.None;
            }
            else
            {
                if (result == 0)
                {
                    point = ray.GetPoint(t1);
                    return TIntersectType3D.Point;
                }
                else
                {
                    double value = 0;
                    if (t1 > 0)
                    {
                        if (t2 < 0)
                        {
                            value = t1;
                        }
                        else
                        {
                            if (t1 < t2)
                            {
                                value = t1;
                            }
                            else
                            {
                                value = t2;
                            }
                        }
                    }
                    if (t2 > 0)
                    {
                        if (t1 < 0)
                        {
                            value = t2;
                        }
                        else
                        {
                            if (t2 < t1)
                            {
                                value = t2;
                            }
                            else
                            {
                                value = t1;
                            }
                        }
                    }
                    point = ray.GetPoint(value);
                    return TIntersectType3D.Point;
                }
            }
        }

        /// <summary>
        /// Проверка на пересечения луча и сферы.
        /// </summary>
        /// <param name="ray">Луч.</param>
        /// <param name="sphere">Сфера.</param>
        /// <returns>Статус пересечения.</returns>
        public static bool RaySphere(in Ray3f ray, in Sphere3f sphere)
        {
            return RaySphere(in ray.Position, in ray.Direction, in sphere.Center, sphere.Radius, out _);
        }

        /// <summary>
        /// Проверка на пересечения луча и сферы.
        /// </summary>
        /// <param name="ray">Луч.</param>
        /// <param name="sphere">Сфера.</param>
        /// <param name="hit">Информация о пересечении.</param>
        /// <returns>Статус пересечения.</returns>
        public static bool RaySphere(in Ray3f ray, in Sphere3f sphere, out TIntersectHit3Df hit)
        {
            return RaySphere(in ray.Position, in ray.Direction, in sphere.Center, sphere.Radius, out hit);
        }

        /// <summary>
        /// Проверка на пересечения луча и сферы.
        /// </summary>
        /// <param name="rayPos">Позиция луча.</param>
        /// <param name="rayDir">Направление луча.</param>
        /// <param name="sphereCenter">Центр сферы.</param>
        /// <param name="sphereRadius">Радиус сферы.</param>
        /// <returns>Статус пересечения.</returns>
        public static bool RaySphere(in Vector3f rayPos, in Vector3f rayDir, in Vector3f sphereCenter, float sphereRadius)
        {
            return RaySphere(in rayPos, in rayDir, in sphereCenter, sphereRadius, out _);
        }

        /// <summary>
        /// Проверка на пересечения луча и сферы.
        /// </summary>
        /// <param name="rayPos">Позиция луча.</param>
        /// <param name="rayDir">Направление луча.</param>
        /// <param name="sphereCenter">Центр сферы.</param>
        /// <param name="sphereRadius">Радиус сферы.</param>
        /// <param name="hit">Информация о пересечении.</param>
        /// <returns>Статус пересечения.</returns>
        public static bool RaySphere(in Vector3f rayPos, in Vector3f rayDir, in Vector3f sphereCenter, float sphereRadius,
            out TIntersectHit3Df hit)
        {
            var posToCenter = sphereCenter - rayPos;
            var centerProjection = Vector3f.Dot(in rayDir, in posToCenter);
            if (centerProjection + sphereRadius < -XGeometry3D.Epsilon_f)
            {
                hit = TIntersectHit3Df.None();
                return false;
            }

            var sqrDistanceToLine = posToCenter.SqrLength - (centerProjection * centerProjection);
            var sqrDistanceToIntersection = (sphereRadius * sphereRadius) - sqrDistanceToLine;
            if (sqrDistanceToIntersection < -XGeometry3D.Epsilon_f)
            {
                hit = TIntersectHit3Df.None();
                return false;
            }
            if (sqrDistanceToIntersection < XGeometry3D.Epsilon_f)
            {
                if (centerProjection < -XGeometry3D.Epsilon_f)
                {
                    hit = TIntersectHit3Df.None();
                    return false;
                }
                hit = TIntersectHit3Df.Point(rayPos + (rayDir * centerProjection));
                return true;
            }

            // Line hit
            var distanceToIntersection = XMath.Sqrt(sqrDistanceToIntersection);
            var distanceA = centerProjection - distanceToIntersection;
            var distanceB = centerProjection + distanceToIntersection;

            if (distanceA < -XGeometry3D.Epsilon_f)
            {
                if (distanceB < -XGeometry3D.Epsilon_f)
                {
                    hit = TIntersectHit3Df.None();
                    return false;
                }
                hit = TIntersectHit3Df.Point(rayPos + (rayDir * distanceB));
                return true;
            }

            var pointA = rayPos + (rayDir * distanceA);
            var pointB = rayPos + (rayDir * distanceB);
            hit = TIntersectHit3Df.Segment(pointA, pointB);
            return true;
        }
        #endregion

        #region Ray - Triangle 
        /// <summary>
        /// Проверка на пересечение луча и треугольника.
        /// </summary>
        /// <param name="ray">Луч.</param>
        /// <param name="p1">Первая вершина треугольника.</param>
        /// <param name="p2">Вторая вершина треугольника.</param>
        /// <param name="p3">Третья вершина треугольника.</param>
        /// <param name="rayHit">Информация о пересечении.</param>
        /// <returns>Тип пересечения.</returns>
        public static TIntersectType3D RayToTriangle(in Ray3d ray, in Vector3d p1, in Vector3d p2, Vector3d p3,
            out TIntersectHit3D rayHit)
        {
            rayHit = new TIntersectHit3D();

            // Find vectors for two edges sharing vert0
            var edge1 = p2 - p1;
            var edge2 = p3 - p1;

            // Begin calculating determinant - also used to calculate U parameter
            var pvec = Vector3d.Cross(in ray.Direction, in edge2);

            // If determinant is near zero, ray lies in plane of triangle
            var det = Vector3d.Dot(in edge1, in pvec);

            Vector3d tvec;
            if (det > 0)
            {
                tvec = ray.Position - p1;
            }
            else
            {
                tvec = p1 - ray.Position;
                det = -det;
            }

            if (det < XGeometry3D.Epsilon_d)
            {
                return TIntersectType3D.None;
            }

            // Calculate U parameter and test bounds
            var u = Vector3d.Dot(in tvec, in pvec);
            if (u < 0.0 || u > det)
            {
                return TIntersectType3D.None;
            }

            // Prepare to test V parameter
            var qvec = Vector3d.Cross(in tvec, in edge1);

            // Calculate V parameter and test bounds
            var v = Vector3d.Dot(in ray.Direction, in qvec);
            if (v < 0.0 || u + v > det)
            {
                return TIntersectType3D.None;
            }

            // Calculate t, scale parameters, ray intersects triangle
            var t = Vector3d.Dot(in edge2, in qvec);
            var invertT = 1.0 / det;
            t *= invertT;
            u *= invertT;
            v *= invertT;

            // Сохраняем данные
            rayHit.IntersectType = TIntersectType3D.Point;
            rayHit.Distance = t;
            rayHit.BarycentricCoordinate = new Vector3d(u, v, 0.0);
            rayHit.Point1 = ray.GetPoint(t);

            return TIntersectType3D.Point;
        }
        #endregion

        #region Segment - Sphere 
        /// <summary>
        /// Проверка на пересечения отрезка и сферы.
        /// </summary>
        /// <param name="segment">Отрезок.</param>
        /// <param name="sphere">Сфера.</param>
        /// <returns>Статус пересечения.</returns>
        public static bool SegmentSphere(in Segment3f segment, in Sphere3f sphere)
        {
            return SegmentSphere(in segment.Start, in segment.End, in sphere.Center, sphere.Radius, out _);
        }

        /// <summary>
        /// Проверка на пересечения отрезка и сферы.
        /// </summary>
        /// <param name="segment">Отрезок.</param>
        /// <param name="sphere">Сфера.</param>
        /// <param name="hit">Информация о пересечении.</param>
        /// <returns>Статус пересечения.</returns>
        public static bool SegmentSphere(Segment3f segment, Sphere3f sphere, out TIntersectHit3Df hit)
        {
            return SegmentSphere(in segment.Start, in segment.End, in sphere.Center, sphere.Radius, out hit);
        }

        /// <summary>
        /// Проверка на пересечения отрезка и сферы.
        /// </summary>
        /// <param name="start">Начало отрезка.</param>
        /// <param name="end">Конец отрезка.</param>
        /// <param name="sphereCenter">Центр сферы.</param>
        /// <param name="sphereRadius">Радиус сферы.</param>
        /// <returns>Статус пересечения.</returns>
        public static bool SegmentSphere(in Vector3f start, in Vector3f end, in Vector3f sphereCenter, float sphereRadius)
        {
            return SegmentSphere(in start, in end, in sphereCenter, sphereRadius, out _);
        }

        /// <summary>
        /// Проверка на пересечения отрезка и сферы.
        /// </summary>
        /// <param name="start">Начало отрезка.</param>
        /// <param name="end">Конец отрезка.</param>
        /// <param name="sphereCenter">Центр сферы.</param>
        /// <param name="sphereRadius">Радиус сферы.</param>
        /// <param name="hit">Информация о пересечении.</param>
        /// <returns>Статус пересечения.</returns>
        public static bool SegmentSphere(in Vector3f start, in Vector3f end, in Vector3f sphereCenter, float sphereRadius,
            out TIntersectHit3Df hit)
        {
            var segmentStartToCenter = sphereCenter - start;
            var fromStartToEnd = end - start;
            var segmentLength = fromStartToEnd.Length;
            if (segmentLength < XGeometry3D.Epsilon_f)
            {
                var distanceToPoint = segmentStartToCenter.Length;
                if (distanceToPoint < sphereRadius + XGeometry3D.Epsilon_f)
                {
                    if (distanceToPoint > sphereRadius - XGeometry3D.Epsilon_f)
                    {
                        hit = TIntersectHit3Df.Point(start);
                        return true;
                    }
                    hit = TIntersectHit3Df.None();
                    return true;
                }
                hit = TIntersectHit3Df.None();
                return false;
            }

            var segmentDirection = fromStartToEnd.Normalized;
            var centerProjection = Vector3f.Dot(segmentDirection, segmentStartToCenter);
            if (centerProjection + sphereRadius < -XGeometry3D.Epsilon_f ||
                centerProjection - sphereRadius > segmentLength + XGeometry3D.Epsilon_f)
            {
                hit = TIntersectHit3Df.None();
                return false;
            }

            var sqrDistanceToLine = segmentStartToCenter.SqrLength - (centerProjection * centerProjection);
            var sqrDistanceToIntersection = (sphereRadius * sphereRadius) - sqrDistanceToLine;
            if (sqrDistanceToIntersection < -XGeometry3D.Epsilon_f)
            {
                hit = TIntersectHit3Df.None();
                return false;
            }

            if (sqrDistanceToIntersection < XGeometry3D.Epsilon_f)
            {
                if (centerProjection < -XGeometry3D.Epsilon_f ||
                    centerProjection > segmentLength + XGeometry3D.Epsilon_f)
                {
                    hit = TIntersectHit3Df.None();
                    return false;
                }
                hit = TIntersectHit3Df.Point(start + (segmentDirection * centerProjection));
                return true;
            }

            // Line hit
            var distanceToIntersection = XMath.Sqrt(sqrDistanceToIntersection);
            var distanceA = centerProjection - distanceToIntersection;
            var distanceB = centerProjection + distanceToIntersection;

            var pointAIsAfterSegmentStart = distanceA > -XGeometry3D.Epsilon_f;
            var pointBIsBeforeSegmentEnd = distanceB < segmentLength + XGeometry3D.Epsilon_f;

            if (pointAIsAfterSegmentStart && pointBIsBeforeSegmentEnd)
            {
                var pointA = start + (segmentDirection * distanceA);
                var pointB = start + (segmentDirection * distanceB);
                hit = TIntersectHit3Df.Segment(in pointA, in pointB);
                return true;
            }
            if (!pointAIsAfterSegmentStart && !pointBIsBeforeSegmentEnd)
            {
                // The segment is inside, but no hit
                hit = TIntersectHit3Df.None();
                return true;
            }

            var pointAIsBeforeSegmentEnd = distanceA < segmentLength + XGeometry3D.Epsilon_f;
            if (pointAIsAfterSegmentStart && pointAIsBeforeSegmentEnd)
            {
                // Point A hit
                hit = TIntersectHit3Df.Point(start + (segmentDirection * distanceA));
                return true;
            }
            var pointBIsAfterSegmentStart = distanceB > -XGeometry3D.Epsilon_f;
            if (pointBIsAfterSegmentStart && pointBIsBeforeSegmentEnd)
            {
                // Point B hit
                hit = TIntersectHit3Df.Point(start + (segmentDirection * distanceB));
                return true;
            }

            hit = TIntersectHit3Df.None();
            return false;
        }
        #endregion
    }
    /**@}*/
}