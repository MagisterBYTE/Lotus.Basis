using System;
using System.Buffers;
using System.Collections.Generic;

namespace Lotus.Maths
{
    /** \addtogroup MathTriangulation
    *@{*/
    /// <summary>
    /// Входные данные триангуляции полигона: внешний контур, отверстия и внутренние точки.
    /// </summary>
    [Serializable]
    public sealed class PolygonTriangulationInput2D
    {
        #region Fields
        private readonly List<Vector2d> _outerContour;
        private readonly List<List<Vector2d>> _holes;
        private readonly List<Vector2d> _steinerPoints;
        #endregion

        #region Properties
        /// <summary>
        /// Внешний контур полигона.
        /// </summary>
        public IReadOnlyList<Vector2d> OuterContour => _outerContour;

        /// <summary>
        /// Контуры отверстий.
        /// </summary>
        public IReadOnlyList<IReadOnlyList<Vector2d>> Holes => _holes;

        /// <summary>
        /// Внутренние (Steiner) точки.
        /// </summary>
        public IReadOnlyList<Vector2d> SteinerPoints => _steinerPoints;

        /// <summary>
        /// Количество отверстий.
        /// </summary>
        public int CountHoles => _holes.Count;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию инициализирует пустой вход.
        /// </summary>
        public PolygonTriangulationInput2D()
        {
            _outerContour = [];
            _holes = [];
            _steinerPoints = [];
        }

        /// <summary>
        /// Конструктор инициализирует вход указанным внешним контуром.
        /// </summary>
        /// <param name="outerContour">Внешний контур.</param>
        public PolygonTriangulationInput2D(IEnumerable<Vector2d> outerContour)
            : this()
        {
            if (outerContour == null)
            {
                throw new ArgumentNullException(nameof(outerContour));
            }

            _outerContour.AddRange(outerContour);
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Задаёт внешний контур.
        /// </summary>
        /// <param name="points">Точки контура.</param>
        public void SetOuterContour(IEnumerable<Vector2d> points)
        {
            if (points == null)
            {
                throw new ArgumentNullException(nameof(points));
            }

            _outerContour.Clear();
            _outerContour.AddRange(points);
        }

        /// <summary>
        /// Задаёт внешний контур из плоского массива XY.
        /// </summary>
        /// <param name="coords">Чередующиеся координаты XY.</param>
        public void SetOuterContour(ReadOnlySpan<double> coords)
        {
            FillFromCoords(_outerContour, coords, nameof(coords), "PolygonTriangulationInput2D.SetOuterContour.01");
        }

        /// <summary>
        /// Добавляет отверстие.
        /// </summary>
        /// <param name="points">Точки контура отверстия.</param>
        /// <returns>Индекс отверстия.</returns>
        public int AddHole(IEnumerable<Vector2d> points)
        {
            if (points == null)
            {
                throw new ArgumentNullException(nameof(points));
            }

            var hole = new List<Vector2d>(points);
            _holes.Add(hole);
            return _holes.Count - 1;
        }

        /// <summary>
        /// Добавляет отверстие из плоского массива XY.
        /// </summary>
        /// <param name="coords">Чередующиеся координаты XY.</param>
        /// <returns>Индекс отверстия.</returns>
        public int AddHole(ReadOnlySpan<double> coords)
        {
            var hole = new List<Vector2d>();
            FillFromCoords(hole, coords, nameof(coords), "PolygonTriangulationInput2D.AddHole.01");
            _holes.Add(hole);
            return _holes.Count - 1;
        }

        /// <summary>
        /// Добавляет внутреннюю точку.
        /// </summary>
        /// <param name="point">Точка.</param>
        public void AddSteinerPoint(in Vector2d point)
        {
            _steinerPoints.Add(point);
        }

        /// <summary>
        /// Добавляет набор внутренних точек.
        /// </summary>
        /// <param name="points">Точки.</param>
        public void AddSteinerPoints(IEnumerable<Vector2d> points)
        {
            if (points == null)
            {
                throw new ArgumentNullException(nameof(points));
            }

            _steinerPoints.AddRange(points);
        }

        /// <summary>
        /// Очищает все входные данные.
        /// </summary>
        public void Clear()
        {
            _outerContour.Clear();
            _holes.Clear();
            _steinerPoints.Clear();
        }
        #endregion

        #region Service methods
        /// <summary>
        /// Заполняет список точек из плоского массива координат.
        /// </summary>
        private static void FillFromCoords(List<Vector2d> target, ReadOnlySpan<double> coords, string paramName, string code)
        {
            if (coords.Length % 2 != 0)
            {
                throw new ArgumentException($"<{paramName}> length must be even (interleaved XY). Code: {code}", paramName);
            }

            target.Clear();
            var count = coords.Length / 2;
            target.Capacity = Math.Max(target.Capacity, count);
            for (var i = 0; i < count; i++)
            {
                target.Add(new Vector2d(coords[i * 2], coords[(i * 2) + 1]));
            }
        }
        #endregion
    }

    /// <summary>
    /// Переиспользуемые буферы для триангуляции в горячих сценариях.
    /// </summary>
    public sealed class TriangulationBuffers2D : IDisposable
    {
        #region Fields
        private double[]? _coords;
        private int[]? _triangles;
        private int[]? _halfedges;
        private bool _rentedCoords;
        private bool _rentedTriangles;
        private bool _rentedHalfedges;
        private bool _disposed;
        #endregion

        #region Properties
        /// <summary>
        /// Буфер координат XY.
        /// </summary>
        public double[]? Coords => _coords;

        /// <summary>
        /// Буфер индексов треугольников.
        /// </summary>
        public int[]? Triangles => _triangles;

        /// <summary>
        /// Буфер полурёбер.
        /// </summary>
        public int[]? Halfedges => _halfedges;
        #endregion

        #region Main methods
        /// <summary>
        /// Обеспечивает ёмкость буфера координат.
        /// </summary>
        /// <param name="minimumLength">Минимальная длина.</param>
        /// <returns>Буфер координат.</returns>
        public double[] EnsureCoords(int minimumLength)
        {
            ThrowIfDisposed();
            _coords = EnsureArray(_coords, minimumLength, ref _rentedCoords);
            return _coords;
        }

        /// <summary>
        /// Обеспечивает ёмкость буфера треугольников.
        /// </summary>
        /// <param name="minimumLength">Минимальная длина.</param>
        /// <returns>Буфер треугольников.</returns>
        public int[] EnsureTriangles(int minimumLength)
        {
            ThrowIfDisposed();
            _triangles = EnsureArray(_triangles, minimumLength, ref _rentedTriangles);
            return _triangles;
        }

        /// <summary>
        /// Обеспечивает ёмкость буфера полурёбер.
        /// </summary>
        /// <param name="minimumLength">Минимальная длина.</param>
        /// <returns>Буфер полурёбер.</returns>
        public int[] EnsureHalfedges(int minimumLength)
        {
            ThrowIfDisposed();
            _halfedges = EnsureArray(_halfedges, minimumLength, ref _rentedHalfedges);
            return _halfedges;
        }

        /// <summary>
        /// Возвращает арендованные массивы в пул.
        /// </summary>
        public void Return()
        {
            ReturnArray(ref _coords, ref _rentedCoords);
            ReturnArray(ref _triangles, ref _rentedTriangles);
            ReturnArray(ref _halfedges, ref _rentedHalfedges);
        }

        /// <summary>
        /// Освобождает ресурсы буферов.
        /// </summary>
        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            Return();
            _disposed = true;
            GC.SuppressFinalize(this);
        }
        #endregion

        #region Service methods
        /// <summary>
        /// Обеспечивает массив нужной ёмкости через ArrayPool.
        /// </summary>
        private static T[] EnsureArray<T>(T[]? current, int minimumLength, ref bool rented)
        {
            if (minimumLength < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(minimumLength), "<minimumLength> must be non-negative. Code: TriangulationBuffers2D.EnsureArray.01");
            }

            if (current != null && current.Length >= minimumLength)
            {
                return current;
            }

            if (current != null && rented)
            {
                ArrayPool<T>.Shared.Return(current);
            }

            var next = ArrayPool<T>.Shared.Rent(minimumLength);
            rented = true;
            return next;
        }

        /// <summary>
        /// Возвращает массив в пул при необходимости.
        /// </summary>
        private static void ReturnArray<T>(ref T[]? array, ref bool rented)
        {
            if (array != null && rented)
            {
                ArrayPool<T>.Shared.Return(array);
            }

            array = null;
            rented = false;
        }

        /// <summary>
        /// Проверяет, что объект не освобождён.
        /// </summary>
        private void ThrowIfDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(TriangulationBuffers2D));
            }
        }
        #endregion
    }
    /**@}*/
}
