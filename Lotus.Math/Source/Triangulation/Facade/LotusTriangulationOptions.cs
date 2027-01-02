using System;

namespace Lotus.Maths
{
    /** \addtogroup MathTriangulation
    *@{*/
    /// <summary>
    /// Режим триангуляции.
    /// </summary>
    public enum TTriangulationMode
    {
        /// <summary>
        /// Триангуляция облака точек (Delaunay).
        /// </summary>
        Points,

        /// <summary>
        /// Триангуляция полигона с ограничениями.
        /// </summary>
        Polygon
    }

    /// <summary>
    /// Параметры триангуляции и контроля качества сетки.
    /// </summary>
    [Serializable]
    public struct TriangulationOptions2D : IEquatable<TriangulationOptions2D>
    {
        #region Const
        /// <summary>
        /// Параметры по умолчанию.
        /// </summary>
        public static readonly TriangulationOptions2D Default = new()
        {
            Epsilon = XMathConstants.Epsilon_D,
            MinimumAngle = 0.0,
            MaximumArea = 0.0,
            MaximumEdgeLength = 0.0,
            MaxSteinerPoints = 0,
            EnforceQuality = false
        };

        /// <summary>
        /// Лимит точек Штейнера по умолчанию, если MaxSteinerPoints = 0 при включённом качестве.
        /// </summary>
        public const int DefaultSteinerLimit = 500;
        #endregion

        #region Fields
        /// <summary>
        /// Допуск для дедупликации и вырожденности.
        /// </summary>
        public double Epsilon;

        /// <summary>
        /// Минимальный угол треугольника в градусах. Ноль — без ограничения.
        /// </summary>
        public double MinimumAngle;

        /// <summary>
        /// Максимальная площадь треугольника. Ноль — без ограничения.
        /// </summary>
        public double MaximumArea;

        /// <summary>
        /// Максимальная длина ребра. Ноль — без ограничения.
        /// </summary>
        public double MaximumEdgeLength;

        /// <summary>
        /// Максимальное число точек Штейнера. Ноль при EnforceQuality — используется <see cref="DefaultSteinerLimit"/>.
        /// </summary>
        public int MaxSteinerPoints;

        /// <summary>
        /// Статус принудительного улучшения качества сетки.
        /// </summary>
        public bool EnforceQuality;
        #endregion

        #region Properties
        /// <summary>
        /// Статус наличия ограничений по качеству.
        /// </summary>
        public readonly bool HasQualityConstraints =>
            MinimumAngle > 0.0 || MaximumArea > 0.0 || MaximumEdgeLength > 0.0;

        /// <summary>
        /// Статус необходимости запуска улучшения качества.
        /// </summary>
        public readonly bool ShouldRefine => EnforceQuality || HasQualityConstraints;
        #endregion

        #region System methods
        /// <summary>
        /// Проверяет равен ли текущий объект другому объекту того же типа.
        /// </summary>
        /// <param name="obj">Сравниваемый объект.</param>
        /// <returns>Статус равенства объектов.</returns>
        public override readonly bool Equals(object? obj)
        {
            if (obj is TriangulationOptions2D options)
            {
                return Equals(options);
            }

            return false;
        }

        /// <summary>
        /// Проверка равенства параметров.
        /// </summary>
        /// <param name="other">Сравниваемые параметры.</param>
        /// <returns>Статус равенства.</returns>
        public readonly bool Equals(TriangulationOptions2D other)
        {
            return Epsilon == other.Epsilon
                && MinimumAngle == other.MinimumAngle
                && MaximumArea == other.MaximumArea
                && MaximumEdgeLength == other.MaximumEdgeLength
                && MaxSteinerPoints == other.MaxSteinerPoints
                && EnforceQuality == other.EnforceQuality;
        }

        /// <summary>
        /// Получает хеш-код объекта.
        /// </summary>
        /// <returns>Хеш-код.</returns>
        public override readonly int GetHashCode()
        {
            return HashCode.Combine(Epsilon, MinimumAngle, MaximumArea, MaximumEdgeLength, MaxSteinerPoints, EnforceQuality);
        }
        #endregion

        #region Operators
        /// <summary>
        /// Проверка равенства параметров.
        /// </summary>
        public static bool operator ==(TriangulationOptions2D left, TriangulationOptions2D right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Проверка неравенства параметров.
        /// </summary>
        public static bool operator !=(TriangulationOptions2D left, TriangulationOptions2D right)
        {
            return !left.Equals(right);
        }
        #endregion
    }
    /**@}*/
}
