using System;

namespace Lotus.Core
{
    /** \addtogroup CoreSurfaceData
    *@{*/
    /// <summary>
    /// Поверхность данных для вещественных значений двойной точности (<see cref="double"/>).
    /// </summary>
    public class SurfaceDouble : SurfaceData<double>
    {
        #region Constructors
        /// <summary>
        /// Конструктор инициализирует поверхность минимального размера 1x1 со значением по умолчанию.
        /// </summary>
        public SurfaceDouble()
        {
        }

        /// <summary>
        /// Конструктор инициализирует двухмерную поверхность указанного размера.
        /// </summary>
        /// <param name="width">Ширина поверхности.</param>
        /// <param name="height">Высота поверхности.</param>
        public SurfaceDouble(int width, int height) : base(width, height)
        {
        }

        /// <summary>
        /// Конструктор инициализирует двухмерную поверхность указанного размера и заполняет ее заданным значением.
        /// </summary>
        /// <param name="width">Ширина поверхности.</param>
        /// <param name="height">Высота поверхности.</param>
        /// <param name="fillValue">Начальное значение всех ячеек.</param>
        public SurfaceDouble(int width, int height, double fillValue) : base(width, height, fillValue)
        {
        }

        /// <summary>
        /// Конструктор инициализирует одномерную поверхность копией указанного массива.
        /// </summary>
        /// <param name="data">Исходный массив данных.</param>
        public SurfaceDouble(double[] data) : base(data)
        {
        }

        /// <summary>
        /// Конструктор инициализирует двухмерную поверхность копией указанного массива и размерами.
        /// </summary>
        /// <param name="data">Исходный массив данных.</param>
        /// <param name="width">Ширина поверхности.</param>
        /// <param name="height">Высота поверхности.</param>
        public SurfaceDouble(double[] data, int width, int height) : base(data, width, height)
        {
        }

        /// <summary>
        /// Конструктор копирования.
        /// </summary>
        /// <param name="source">Исходная поверхность.</param>
        public SurfaceDouble(SurfaceData<double> source) : base(source)
        {
        }
        #endregion

        #region Math & Normalization Methods
        /// <summary>
        /// Находит минимальное и максимальное значения среди всех ячеек поверхности.
        /// </summary>
        /// <param name="min">Минимальное значение.</param>
        /// <param name="max">Максимальное значение.</param>
        public void GetMinMax(out double min, out double max)
        {
            if (_data.Length == 0)
            {
                min = 0.0;
                max = 0.0;
                return;
            }

            min = _data[0];
            max = _data[0];

            for (var i = 1; i < _data.Length; i++)
            {
                var val = _data[i];
                if (val < min)
                    min = val;
                if (val > max)
                    max = val;
            }
        }

        /// <summary>
        /// Нормализует все значения поверхности в диапазон [0..1].
        /// Если все значения одинаковы, заполняет поверхность нулями.
        /// </summary>
        public void Normalize()
        {
            if (_data.Length == 0)
                return;

            GetMinMax(out var min, out var max);
            var range = max - min;

            if (range <= double.Epsilon)
            {
                Array.Clear(_data);
                return;
            }

            var invRange = 1.0 / range;
            for (var i = 0; i < _data.Length; i++)
            {
                _data[i] = (_data[i] - min) * invRange;
            }
        }

        /// <summary>
        /// Прибавляет указанное смещение ко всем элементам поверхности.
        /// </summary>
        /// <param name="value">Величина смещения.</param>
        public void Add(double value)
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
        public void Multiply(double factor)
        {
            for (var i = 0; i < _data.Length; i++)
            {
                _data[i] *= factor;
            }
        }

        /// <summary>
        /// Ограничивает все элементы поверхности заданным диапазоном [min..max].
        /// </summary>
        /// <param name="min">Минимальное допустимое значение.</param>
        /// <param name="max">Максимальное допустимое значение.</param>
        public void Clamp(double min, double max)
        {
            for (var i = 0; i < _data.Length; i++)
            {
                var val = _data[i];
                _data[i] = val < min ? min : val > max ? max : val;
            }
        }
        #endregion

        #region 2D Operations (Crop, Blit, Flip, Rotate)
        /// <summary>
        /// Вырезает прямоугольную область поверхности в новый экземпляр <see cref="SurfaceDouble"/>.
        /// </summary>
        /// <param name="x">Координата X.</param>
        /// <param name="y">Координата Y.</param>
        /// <param name="width">Ширина.</param>
        /// <param name="height">Высота.</param>
        /// <returns>Новый экземпляр поверхности того же типа.</returns>
        public new SurfaceDouble SubSurface(int x, int y, int width, int height)
        {
            return (SurfaceDouble)base.SubSurface(x, y, width, height);
        }

        /// <summary>
        /// Поворачивает поверхность на 90 градусов и возвращает новый экземпляр <see cref="SurfaceDouble"/>.
        /// </summary>
        /// <param name="clockwise">Направление вращения.</param>
        /// <returns>Новый экземпляр поверхности того же типа.</returns>
        public new SurfaceDouble Rotate90(bool clockwise = true)
        {
            return (SurfaceDouble)base.Rotate90(clockwise);
        }
        #endregion

        #region Sampling & Resizing
        /// <summary>
        /// Создает новую поверхность указанного размера типа <see cref="SurfaceDouble"/>, не изменяя текущую.
        /// </summary>
        /// <param name="newWidth">Новая ширина.</param>
        /// <param name="newHeight">Новая высота.</param>
        /// <param name="useBilinear">Использовать билинейную интерполяцию.</param>
        /// <returns>Новый экземпляр поверхности того же типа.</returns>
        public new SurfaceDouble Resized(int newWidth, int newHeight, bool useBilinear = false)
        {
            return (SurfaceDouble)base.Resized(newWidth, newHeight, useBilinear);
        }

        /// <summary>
        /// Линейная интерполяция между двумя вещественными значениями.
        /// </summary>
        /// <param name="a">Начальное значение.</param>
        /// <param name="b">Конечное значение.</param>
        /// <param name="t">Коэффициент интерполяции [0..1].</param>
        /// <returns>Интерполированное значение.</returns>
        protected override double Lerp(double a, double b, double t)
        {
            return a + ((b - a) * t);
        }

        /// <summary>
        /// Создает новый экземпляр поверхности того же типа.
        /// </summary>
        /// <param name="width">Ширина.</param>
        /// <param name="height">Высота.</param>
        /// <returns>Новый экземпляр поверхности того же типа.</returns>
        protected override SurfaceData<double> CreateSameType(int width, int height)
        {
            return new SurfaceDouble(width, height);
        }
        #endregion

        #region System methods
        /// <summary>
        /// Создает полную копию поверхности.
        /// </summary>
        /// <returns>Полная копия поверхности.</returns>
        public override SurfaceDouble Clone() => new(this);
        #endregion
    }
    /**@}*/
}
