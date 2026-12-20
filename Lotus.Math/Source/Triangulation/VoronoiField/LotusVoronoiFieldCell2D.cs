using System;

namespace Lotus.Maths
{
    /** \addtogroup MathTriangulation
    *@{*/
    /// <summary>
    /// Ссылка на ячейку <see cref="VoronoiField2D"/> по индексу (без копирования топологии).
    /// </summary>
    public readonly struct VoronoiFieldCell2D : IEquatable<VoronoiFieldCell2D>
    {
        #region Properties
        /// <summary>
        /// Владеющее поле.
        /// </summary>
        public VoronoiField2D Field { get; }

        /// <summary>
        /// Индекс ячейки (= индекс сайта).
        /// </summary>
        public int Id { get; }

        /// <summary>
        /// Стабильный идентификатор ячейки.
        /// </summary>
        public int StableId =>
            Id >= 0 && Id < Field.Cells.StableIds.Length
                ? Field.Cells.StableIds[Id]
                : Id;

        /// <summary>
        /// Центр ячейки (сайт).
        /// </summary>
        public Vector2D Site => Field.Sites[Id];

        /// <summary>
        /// Индексы вершин полигона ячейки.
        /// </summary>
        public int[] VertexIds =>
            Id >= 0 && Id < Field.Cells.VertexIds.Length
                ? Field.Cells.VertexIds[Id]
                : [];

        /// <summary>
        /// Индексы соседних ячеек.
        /// </summary>
        public int[] Neighbors =>
            Id >= 0 && Id < Field.Cells.Neighbors.Length
                ? Field.Cells.Neighbors[Id]
                : [];

        /// <summary>
        /// Признак граничной ячейки (<c>1</c> — на границе).
        /// </summary>
        public int Border =>
            Id >= 0 && Id < Field.Cells.Border.Length
                ? Field.Cells.Border[Id]
                : 0;

        /// <summary>
        /// Статус граничной ячейки.
        /// </summary>
        public bool IsBorder => Border != 0;

        /// <summary>
        /// Высота ячейки; <c>0</c>, если массив не задан.
        /// </summary>
        public float Height =>
            Id >= 0 && Id < Field.Cells.Height.Length
                ? Field.Cells.Height[Id]
                : 0f;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует ссылку на ячейку.
        /// </summary>
        /// <param name="field">Поле Вороного.</param>
        /// <param name="id">Индекс ячейки.</param>
        public VoronoiFieldCell2D(VoronoiField2D field, int id)
        {
            Field = field ?? throw new ArgumentNullException(nameof(field));
            Id = id;
        }
        #endregion

        #region System methods
        /// <inheritdoc />
        public bool Equals(VoronoiFieldCell2D other) =>
            Id == other.Id && ReferenceEquals(Field, other.Field);

        /// <inheritdoc />
        public override bool Equals(object? obj) =>
            obj is VoronoiFieldCell2D other && Equals(other);

        /// <inheritdoc />
        public override int GetHashCode() => HashCode.Combine(Field, Id);

        /// <inheritdoc />
        public override string ToString() => $"Cell #{Id}";
        #endregion

        #region Operators
        /// <summary>
        /// Проверка равенства ссылок на ячейку.
        /// </summary>
        public static bool operator ==(VoronoiFieldCell2D left, VoronoiFieldCell2D right) => left.Equals(right);

        /// <summary>
        /// Проверка неравенства ссылок на ячейку.
        /// </summary>
        public static bool operator !=(VoronoiFieldCell2D left, VoronoiFieldCell2D right) => !left.Equals(right);
        #endregion

        #region Main methods
        /// <summary>
        /// Возвращает координаты вершин полигона ячейки.
        /// </summary>
        /// <returns>Массив позиций.</returns>
        public Vector2D[] GetPolygon()
        {
            var ids = VertexIds;
            var positions = Field.Vertices.Positions;
            if (ids.Length == 0 || positions.Length == 0)
            {
                return [];
            }

            var result = new Vector2D[ids.Length];
            for (var i = 0; i < ids.Length; i++)
            {
                var vi = ids[i];
                result[i] = vi >= 0 && vi < positions.Length ? positions[vi] : default;
            }

            return result;
        }

        /// <summary>
        /// Вычисляет площадь полигона ячейки.
        /// </summary>
        /// <returns>Площадь.</returns>
        public double ComputeArea()
        {
            var ids = VertexIds;
            var positions = Field.Vertices.Positions;
            var count = ids.Length;
            if (count < 3 || positions.Length == 0)
            {
                return 0.0;
            }

            var sum = 0.0;
            for (var i = 0; i < count; i++)
            {
                var a = GetVertex(positions, ids[i]);
                var b = GetVertex(positions, ids[(i + 1) % count]);
                sum += (a.X * b.Y) - (b.X * a.Y);
            }

            return Math.Abs(sum) * 0.5;
        }

        /// <summary>
        /// Вычисляет периметр полигона ячейки.
        /// </summary>
        /// <returns>Периметр.</returns>
        public double ComputePerimeter()
        {
            var ids = VertexIds;
            var positions = Field.Vertices.Positions;
            var count = ids.Length;
            if (count < 2 || positions.Length == 0)
            {
                return 0.0;
            }

            var sum = 0.0;
            for (var i = 0; i < count; i++)
            {
                var a = GetVertex(positions, ids[i]);
                var b = GetVertex(positions, ids[(i + 1) % count]);
                var dx = b.X - a.X;
                var dy = b.Y - a.Y;
                sum += Math.Sqrt((dx * dx) + (dy * dy));
            }

            return sum;
        }
        #endregion

        #region Service methods
        /// <summary>
        /// Безопасное чтение позиции вершины.
        /// </summary>
        private static Vector2D GetVertex(Vector2D[] positions, int vertexId)
        {
            if (vertexId < 0 || vertexId >= positions.Length)
            {
                return Vector2D.Zero;
            }

            return positions[vertexId];
        }
        #endregion
    }
    /**@}*/
}
