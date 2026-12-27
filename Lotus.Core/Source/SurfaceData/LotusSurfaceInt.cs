using System;

namespace Lotus.Core
{
    /** \addtogroup CoreSurfaceData
    *@{*/
    /// <summary>
    /// Поверхность данных для целочисленных значений (<see cref="int"/>).
    /// </summary>
    public class SurfaceInt : SurfaceData<int>
    {
        #region Constructors
        /// <summary>
        /// Конструктор инициализирует поверхность минимального размера 1x1.
        /// </summary>
        public SurfaceInt()
        {
        }

        /// <summary>
        /// Конструктор инициализирует двухмерную поверхность указанного размера.
        /// </summary>
        /// <param name="width">Ширина поверхности.</param>
        /// <param name="height">Высота поверхности.</param>
        public SurfaceInt(int width, int height) : base(width, height)
        {
        }

        /// <summary>
        /// Конструктор инициализирует двухмерную поверхность указанного размера и заполняет ее заданным значением.
        /// </summary>
        /// <param name="width">Ширина поверхности.</param>
        /// <param name="height">Высота поверхности.</param>
        /// <param name="fillValue">Начальное значение всех ячеек.</param>
        public SurfaceInt(int width, int height, int fillValue) : base(width, height, fillValue)
        {
        }

        /// <summary>
        /// Конструктор инициализирует одномерную поверхность копией указанного массива.
        /// </summary>
        /// <param name="data">Исходный массив данных.</param>
        public SurfaceInt(int[] data) : base(data)
        {
        }

        /// <summary>
        /// Конструктор инициализирует двухмерную поверхность копией указанного массива и размерами.
        /// </summary>
        /// <param name="data">Исходный массив данных.</param>
        /// <param name="width">Ширина поверхности.</param>
        /// <param name="height">Высота поверхности.</param>
        public SurfaceInt(int[] data, int width, int height) : base(data, width, height)
        {
        }

        /// <summary>
        /// Конструктор копирования.
        /// </summary>
        /// <param name="source">Исходная поверхность.</param>
        public SurfaceInt(SurfaceData<int> source) : base(source)
        {
        }
        #endregion

        #region Math & Analysis Methods
        /// <summary>
        /// Находит минимальное и максимальное значения среди всех элементов поверхности.
        /// </summary>
        /// <param name="min">Минимальное значение.</param>
        /// <param name="max">Максимальное значение.</param>
        public void GetMinMax(out int min, out int max)
        {
            if (_data.Length == 0)
            {
                min = 0;
                max = 0;
                return;
            }

            min = _data[0];
            max = _data[0];

            for (var i = 1; i < _data.Length; i++)
            {
                var val = _data[i];
                if (val < min) min = val;
                if (val > max) max = val;
            }
        }

        /// <summary>
        /// Прибавляет указанное смещение ко всем элементам поверхности.
        /// </summary>
        /// <param name="value">Величина смещения.</param>
        public void Add(int value)
        {
            if (value == 0)
                return;

            for (var i = 0; i < _data.Length; i++)
            {
                _data[i] += value;
            }
        }

        /// <summary>
        /// Умножает все элементы поверхности на указанный коэффициент (с математическим округлением).
        /// </summary>
        /// <param name="factor">Коэффициент масштабирования.</param>
        public void Multiply(double factor)
        {
            for (var i = 0; i < _data.Length; i++)
            {
                _data[i] = (int)Math.Round(_data[i] * factor);
            }
        }

        /// <summary>
        /// Ограничивает все элементы поверхности заданным диапазоном [min..max].
        /// </summary>
        /// <param name="min">Нижняя граница.</param>
        /// <param name="max">Верхняя граница.</param>
        public void Clamp(int min, int max)
        {
            if (min > max)
                throw new ArgumentException("Минимальное значение не может превышать максимальное.", nameof(min));

            for (var i = 0; i < _data.Length; i++)
            {
                var val = _data[i];
                if (val < min) _data[i] = min;
                else if (val > max) _data[i] = max;
            }
        }
        #endregion

        #region 2D Operations (Crop, Blit, Flip, Rotate)
        /// <summary>
        /// Создает новый экземпляр поверхности того же типа.
        /// </summary>
        /// <param name="x">Координата X.</param>
        /// <param name="y">Координата Y.</param>
        /// <param name="width">Ширина.</param>
        /// <param name="height">Высота.</param>
        /// <returns>Новый экземпляр поверхности того же типа.</returns>
        public new SurfaceInt SubSurface(int x, int y, int width, int height)
        {
            return (SurfaceInt)base.SubSurface(x, y, width, height);
        }

        /// <summary>
        /// Создает новый экземпляр поверхности того же типа.
        /// </summary>
        /// <param name="clockwise">Направление вращения.</param>
        /// <returns>Новый экземпляр поверхности того же типа.</returns>
        public new SurfaceInt Rotate90(bool clockwise = true)
        {
            return (SurfaceInt)base.Rotate90(clockwise);
        }
        #endregion

        #region Sampling & Resizing
        /// <summary>
        /// Создает новый экземпляр поверхности того же типа.
        /// </summary>
        /// <param name="newWidth">Новая ширина.</param>
        /// <param name="newHeight">Новая высота.</param>
        /// <param name="useBilinear">Использовать билинейную интерполяцию.</param>
        /// <returns>Новый экземпляр поверхности того же типа.</returns>
        public new SurfaceInt Resized(int newWidth, int newHeight, bool useBilinear = false)
        {
            return (SurfaceInt)base.Resized(newWidth, newHeight, useBilinear);
        }

        /// <summary>
        /// Линейная интерполяция между двумя целыми значениями с математическим округлением.
        /// </summary>
        /// <param name="a">Начальное значение.</param>
        /// <param name="b">Конечное значение.</param>
        /// <param name="t">Коэффициент интерполяции [0..1].</param>
        /// <returns>Интерполированное значение.</returns>
        protected override int Lerp(int a, int b, double t)
        {
            return (int)Math.Round(a + ((b - a) * t));
        }

        /// <summary>
        /// Создает новый экземпляр поверхности того же типа.
        /// </summary>
        /// <param name="width">Ширина.</param>
        /// <param name="height">Высота.</param>
        /// <returns>Новый экземпляр поверхности того же типа.</returns>
        protected override SurfaceData<int> CreateSameType(int width, int height)
        {
            return new SurfaceInt(width, height);
        }
        #endregion

        #region System methods
        /// <summary>
        /// Создает полную копию поверхности.
        /// </summary>
        /// <returns>Полная копия поверхности.</returns>
        public override SurfaceInt Clone() => new(this);
        #endregion
    }
    /**@}*/
}
