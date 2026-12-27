using System;

namespace Lotus.Core
{
    /** \addtogroup CoreSurfaceData
    *@{*/
    /// <summary>
    /// Поверхность данных для вещественных значений одинарной точности.
    /// </summary>
    public class SurfaceFloat : SurfaceData<float>
    {
        #region Constructors
        /// <summary>
        /// Конструктор инициализирует поверхность минимального размера 1x1 со значением по умолчанию.
        /// </summary>
        public SurfaceFloat()
        {
        }

        /// <summary>
        /// Конструктор инициализирует двухмерную поверхность указанного размера.
        /// </summary>
        /// <param name="width">Ширина поверхности.</param>
        /// <param name="height">Высота поверхности.</param>
        public SurfaceFloat(int width, int height) : base(width, height)
        {
        }

        /// <summary>
        /// Конструктор инициализирует двухмерную поверхность указанного размера и заполняет ее заданным значением.
        /// </summary>
        /// <param name="width">Ширина поверхности.</param>
        /// <param name="height">Высота поверхности.</param>
        /// <param name="fillValue">Начальное значение всех ячеек.</param>
        public SurfaceFloat(int width, int height, float fillValue) : base(width, height, fillValue)
        {
        }

        /// <summary>
        /// Конструктор инициализирует одномерную поверхность копией указанного массива.
        /// </summary>
        /// <param name="data">Исходный массив данных.</param>
        public SurfaceFloat(float[] data) : base(data)
        {
        }

        /// <summary>
        /// Конструктор инициализирует двухмерную поверхность копией указанного массива и размерами.
        /// </summary>
        /// <param name="data">Исходный массив данных.</param>
        /// <param name="width">Ширина поверхности.</param>
        /// <param name="height">Высота поверхности.</param>
        public SurfaceFloat(float[] data, int width, int height) : base(data, width, height)
        {
        }

        /// <summary>
        /// Конструктор копирования.
        /// </summary>
        /// <param name="source">Исходная поверхность.</param>
        public SurfaceFloat(SurfaceData<float> source) : base(source)
        {
        }
        #endregion

        #region Math & Normalization Methods
        /// <summary>
        /// Находит минимальное и максимальное значения среди всех элементов поверхности.
        /// </summary>
        /// <param name="min">Минимальное значение.</param>
        /// <param name="max">Максимальное значение.</param>
        public void GetMinMax(out float min, out float max)
        {
            if (_data.Length == 0)
            {
                min = 0f;
                max = 0f;
                return;
            }

            min = _data[0];
            max = _data[0];

            for (var i = 1; i < _data.Length; i++)
            {
                var value = _data[i];
                if (value < min)
                    min = value;
                if (value > max)
                    max = value;
            }
        }

        /// <summary>
        /// Приводит все значения поверхности к нормализованному диапазону [0..1].
        /// </summary>
        public void Normalize()
        {
            if (_data.Length == 0)
                return;

            GetMinMax(out var min, out var max);
            var range = max - min;

            if (range <= 0f)
            {
                Array.Clear(_data);
                return;
            }

            var invRange = 1.0f / range;
            for (var i = 0; i < _data.Length; i++)
            {
                _data[i] = (_data[i] - min) * invRange;
            }
        }

        /// <summary>
        /// Прибавляет указанное смещение ко всем элементам поверхности.
        /// </summary>
        /// <param name="value">Величина смещения.</param>
        public void Add(float value)
        {
            for (var i = 0; i < _data.Length; i++)
            {
                _data[i] += value;
            }
        }

        /// <summary>
        /// Умножает все элементы поверхности на указанный коэффициент.
        /// </summary>
        /// <param name="factor">Коэффициент масштабирования.</param>
        public void Multiply(float factor)
        {
            for (var i = 0; i < _data.Length; i++)
            {
                _data[i] *= factor;
            }
        }

        /// <summary>
        /// Ограничивает все элементы поверхности указанным диапазоном [min..max].
        /// </summary>
        /// <param name="min">Минимально допустимое значение.</param>
        /// <param name="max">Максимально допустимое значение.</param>
        public void Clamp(float min, float max)
        {
            for (var i = 0; i < _data.Length; i++)
            {
                _data[i] = Math.Clamp(_data[i], min, max);
            }
        }
        #endregion

        #region 2D Operations (Crop, Blit, Flip, Rotate)
        /// <summary>
        /// Вырезает прямоугольную область поверхности в новый экземпляр <see cref="SurfaceFloat"/>.
        /// </summary>
        /// <param name="x">Координата X.</param>
        /// <param name="y">Координата Y.</param>
        /// <param name="width">Ширина.</param>
        /// <param name="height">Высота.</param>
        /// <returns>Новый экземпляр поверхности того же типа.</returns>
        public new SurfaceFloat SubSurface(int x, int y, int width, int height)
        {
            return (SurfaceFloat)base.SubSurface(x, y, width, height);
        }

        /// <summary>
        /// Поворачивает поверхность на 90 градусов и возвращает новый экземпляр <see cref="SurfaceFloat"/>.
        /// </summary>
        /// <param name="clockwise">Направление вращения.</param>
        /// <returns>Новый экземпляр поверхности того же типа.</returns>
        public new SurfaceFloat Rotate90(bool clockwise = true)
        {
            return (SurfaceFloat)base.Rotate90(clockwise);
        }
        #endregion

        #region Sampling & Resizing
        /// <summary>
        /// Создает новую поверхность указанного размера, не изменяя текущую.
        /// </summary>
        /// <param name="newWidth">Новая ширина.</param>
        /// <param name="newHeight">Новая высота.</param>
        /// <param name="useBilinear">Использовать билинейную интерполяцию.</param>
        /// <returns>Новый экземпляр поверхности того же типа.</returns>
        public new SurfaceFloat Resized(int newWidth, int newHeight, bool useBilinear = false)
        {
            return (SurfaceFloat)base.Resized(newWidth, newHeight, useBilinear);
        }

        /// <summary>
        /// Линейная интерполяция между двумя вещественными значениями.
        /// </summary>
        /// <param name="a">Начальное значение.</param>
        /// <param name="b">Конечное значение.</param>
        /// <param name="t">Коэффициент интерполяции [0..1].</param>
        /// <returns>Интерполированное значение.</returns>
        protected override float Lerp(float a, float b, double t)
        {
            return (float)(a + ((b - a) * t));
        }

        /// <summary>
        /// Создает новый экземпляр поверхности того же типа.
        /// </summary>
        /// <param name="width">Ширина.</param>
        /// <param name="height">Высота.</param>
        /// <returns>Новый экземпляр поверхности того же типа.</returns>
        protected override SurfaceData<float> CreateSameType(int width, int height)
        {
            return new SurfaceFloat(width, height);
        }
        #endregion

        #region System methods
        /// <summary>
        /// Создает полную копию поверхности.
        /// </summary>
        /// <returns>Полная копия поверхности.</returns>
        public override SurfaceFloat Clone() => new(this);
        #endregion
    }
    /**@}*/
}
