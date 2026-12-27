using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Lotus.Core
{
    /**
     * \defgroup CoreSurfaceData Подсистема поверхности данных
     * \ingroup Core
     * \brief Подсистема поверхности данных реализует двухмерную поверхность поверх одномерного массива данных
     * @{
     */
    /// <summary>
    /// Базовый класс, реализующий двухмерную поверхность поверх одномерного массива данных.
    /// </summary>
    /// <remarks>
    /// Поддерживает построчный доступ через Span, вырезание, вставку (Blit), отражение, поворот,
    /// UV-сэмплирование и изменение размеров с интерполяцией.
    /// </remarks>
    /// <typeparam name="TNumber">Тип элементов поверхности.</typeparam>
    public class SurfaceData<TNumber> : ICloneable
        where TNumber : struct, IEquatable<TNumber>
    {
        #region Fields
        protected internal TNumber[] _data;
        protected internal int _width;
        protected internal int _height;
        protected internal int _rank;
        #endregion

        #region Properties
        /// <summary>
        /// Внутренний массив данных поверхности (построчное хранение: index = x + y * Width).
        /// </summary>
        public TNumber[] Data => _data;

        /// <summary>
        /// Общее количество элементов в поверхности.
        /// </summary>
        public int Count => _data.Length;

        /// <summary>
        /// Ширина поверхности при двухмерной организации данных.
        /// </summary>
        public int Width
        {
            get => _width;
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Ширина не может быть отрицательной.");
                _width = value;
            }
        }

        /// <summary>
        /// Высота поверхности при двухмерной организации данных.
        /// </summary>
        public int Height
        {
            get => _height;
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Высота не может быть отрицательной.");
                _height = value;
            }
        }

        /// <summary>
        /// Размерность поверхности (1 — линейный буфер, 2 — двухмерная сетка).
        /// </summary>
        public int Rank
        {
            get => _rank;
            set => _rank = value;
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует поверхность минимального размера 1x1 со значением по умолчанию.
        /// </summary>
        public SurfaceData()
        {
            _data = new TNumber[1];
            _width = 1;
            _height = 1;
            _rank = 1;
        }

        /// <summary>
        /// Конструктор инициализирует двухмерную поверхность указанного размера.
        /// </summary>
        /// <param name="width">Ширина поверхности.</param>
        /// <param name="height">Высота поверхности.</param>
        public SurfaceData(int width, int height)
        {
            if (width <= 0)
                throw new ArgumentOutOfRangeException(nameof(width), "Ширина должна быть больше нуля.");
            if (height <= 0)
                throw new ArgumentOutOfRangeException(nameof(height), "Высота должна быть больше нуля.");

            _width = width;
            _height = height;
            _rank = 2;
            _data = new TNumber[width * height];
        }

        /// <summary>
        /// Конструктор инициализирует двухмерную поверхность указанного размера и заполняет ее заданным значением.
        /// </summary>
        /// <param name="width">Ширина поверхности.</param>
        /// <param name="height">Высота поверхности.</param>
        /// <param name="fillValue">Начальное значение всех ячеек.</param>
        public SurfaceData(int width, int height, TNumber fillValue) : this(width, height)
        {
            Array.Fill(_data, fillValue);
        }

        /// <summary>
        /// Конструктор инициализирует одномерную поверхность копией указанного массива.
        /// </summary>
        /// <param name="data">Исходный массив данных.</param>
        public SurfaceData(TNumber[] data)
        {
            ArgumentNullException.ThrowIfNull(data);

            _data = new TNumber[data.Length];
            Array.Copy(data, _data, data.Length);
            _width = data.Length;
            _height = data.Length > 0 ? 1 : 0;
            _rank = 1;
        }

        /// <summary>
        /// Конструктор инициализирует двухмерную поверхность копией указанного массива и размерами.
        /// </summary>
        /// <param name="data">Исходный массив данных.</param>
        /// <param name="width">Ширина поверхности.</param>
        /// <param name="height">Высота поверхности.</param>
        public SurfaceData(TNumber[] data, int width, int height)
        {
            ArgumentNullException.ThrowIfNull(data);
            if (width <= 0)
                throw new ArgumentOutOfRangeException(nameof(width), "Ширина должна быть больше нуля.");
            if (height <= 0)
                throw new ArgumentOutOfRangeException(nameof(height), "Высота должна быть больше нуля.");
            if (data.Length != width * height)
                throw new ArgumentException($"Длина массива ({data.Length}) не соответствует размерам {width}x{height}.", nameof(data));

            _data = new TNumber[data.Length];
            Array.Copy(data, _data, data.Length);
            _width = width;
            _height = height;
            _rank = 2;
        }

        /// <summary>
        /// Конструктор копирования.
        /// </summary>
        /// <param name="source">Исходная поверхность.</param>
        public SurfaceData(SurfaceData<TNumber> source)
        {
            ArgumentNullException.ThrowIfNull(source);

            _data = new TNumber[source._data.Length];
            Array.Copy(source._data, _data, _data.Length);
            _width = source._width;
            _height = source._height;
            _rank = source._rank;
        }
        #endregion

        #region Indexer
        /// <summary>
        /// Индексация элементов поверхности по линейному индексу.
        /// </summary>
        /// <param name="index">Линейный индекс элемента.</param>
        /// <returns>Элемент поверхности.</returns>
        public TNumber this[int index]
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => _data[index];
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            set => _data[index] = value;
        }

        /// <summary>
        /// Индексация элементов поверхности по двумерным координатам.
        /// </summary>
        /// <param name="x">Координата X (столбец).</param>
        /// <param name="y">Координата Y (строка).</param>
        /// <returns>Элемент поверхности.</returns>
        public TNumber this[int x, int y]
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => _data[x + (y * _width)];
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            set => _data[x + (y * _width)] = value;
        }
        #endregion

        #region Span & Bounds Methods
        /// <summary>
        /// Возвращает представление всего буфера поверхности в виде <see cref="Span{T}"/>.
        /// </summary>
        /// <returns>Представление всего буфера поверхности в виде <see cref="Span{T}"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Span<TNumber> AsSpan() => _data.AsSpan();

        /// <summary>
        /// Возвращает представление указанной строки Y в виде <see cref="Span{T}"/>.
        /// </summary>
        /// <param name="y">Индекс строки [0..Height-1].</param>
        /// <returns>Представление указанной строки в виде <see cref="Span{T}"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Span<TNumber> GetRowSpan(int y)
        {
            if ((uint)y >= (uint)_height)
                throw new ArgumentOutOfRangeException(nameof(y));

            return _data.AsSpan(y * _width, _width);
        }

        /// <summary>
        /// Проверяет, находятся ли координаты (x, y) в пределах поверхности.
        /// </summary>
        /// <param name="x">Координата X.</param>
        /// <param name="y">Координата Y.</param>
        /// <returns>True, если координаты находятся в пределах поверхности, false в противном случае.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(int x, int y) => (uint)x < (uint)_width && (uint)y < (uint)_height;

        /// <summary>
        /// Безопасное чтение элемента по координатам (x, y) с проверкой границ.
        /// </summary>
        /// <param name="x">Координата X.</param>
        /// <param name="y">Координата Y.</param>
        /// <param name="value">Значение элемента.</param>
        /// <returns>True, если элемент успешно прочитан, false в противном случае.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryGet(int x, int y, out TNumber value)
        {
            if (Contains(x, y))
            {
                value = _data[x + (y * _width)];
                return true;
            }

            value = default;
            return false;
        }

        /// <summary>
        /// Безопасная запись элемента по координатам (x, y) с проверкой границ.
        /// </summary>
        /// <param name="x">Координата X.</param>
        /// <param name="y">Координата Y.</param>
        /// <param name="value">Значение элемента.</param>
        /// <returns>True, если элемент успешно записан, false в противном случае.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TrySet(int x, int y, TNumber value)
        {
            if (Contains(x, y))
            {
                _data[x + (y * _width)] = value;
                return true;
            }

            return false;
        }
        #endregion

        #region Buffer Management
        /// <summary>
        /// Заполняет всю поверхность указанным значением.
        /// </summary>
        /// <param name="value">Значение заполнения.</param>
        public void Fill(TNumber value)
        {
            Array.Fill(_data, value);
        }

        /// <summary>
        /// Очищает поверхность, заполняя ее значением по умолчанию.
        /// </summary>
        public void Clear()
        {
            Array.Clear(_data);
        }

        /// <summary>
        /// Изменяет размер линейного буфера с опциональным сохранением старых данных.
        /// </summary>
        /// <param name="count">Новое количество элементов.</param>
        /// <param name="saveOldData">Сохранять ли существующие данные.</param>
        public void Set(int count, bool saveOldData)
        {
            if (count < 0)
                throw new ArgumentOutOfRangeException(nameof(count), "Количество элементов не может быть отрицательным.");

            if (saveOldData)
            {
                var data = new TNumber[count];
                var countCopy = Math.Min(count, _data.Length);
                if (countCopy > 0)
                {
                    Array.Copy(_data, data, countCopy);
                }
                _data = data;
            }
            else
            {
                _data = new TNumber[count];
            }
        }

        /// <summary>
        /// Перевыделяет буфер под новые двухмерные размеры (без интерполяции).
        /// </summary>
        /// <param name="width">Новая ширина.</param>
        /// <param name="height">Новая высота.</param>
        public void Allocate(int width, int height)
        {
            if (width <= 0)
                throw new ArgumentOutOfRangeException(nameof(width), "Ширина должна быть больше нуля.");
            if (height <= 0)
                throw new ArgumentOutOfRangeException(nameof(height), "Высота должна быть больше нуля.");

            var requiredLength = width * height;
            if (_data.Length != requiredLength)
            {
                _data = new TNumber[requiredLength];
            }
            else
            {
                Array.Clear(_data);
            }

            _width = width;
            _height = height;
            _rank = 2;
        }

        /// <summary>
        /// Копирует данные из одномерного массива.
        /// </summary>
        /// <param name="data">Исходный массив данных.</param>
        public void SetFromData(TNumber[] data)
        {
            ArgumentNullException.ThrowIfNull(data);

            _data = new TNumber[data.Length];
            Array.Copy(data, _data, data.Length);
            _width = data.Length;
            _height = data.Length > 0 ? 1 : 0;
            _rank = 1;
        }

        /// <summary>
        /// Копирует данные из одномерного массива с заданием двухмерных размеров.
        /// </summary>
        /// <param name="data">Исходный массив данных.</param>
        /// <param name="width">Ширина поверхности.</param>
        /// <param name="height">Высота поверхности.</param>
        public void SetFromData(TNumber[] data, int width, int height)
        {
            ArgumentNullException.ThrowIfNull(data);
            if (width <= 0)
                throw new ArgumentOutOfRangeException(nameof(width));
            if (height <= 0)
                throw new ArgumentOutOfRangeException(nameof(height));
            if (data.Length != width * height)
                throw new ArgumentException($"Длина массива ({data.Length}) не соответствует размерам {width}x{height}.", nameof(data));

            _data = new TNumber[data.Length];
            Array.Copy(data, _data, data.Length);
            _width = width;
            _height = height;
            _rank = 2;
        }
        #endregion

        #region 2D Operations (Crop, Blit, Flip, Rotate)
        /// <summary>
        /// Вырезает прямоугольную область поверхности в новый экземпляр.
        /// </summary>
        /// <param name="x">Начальная координата X.</param>
        /// <param name="y">Начальная координата Y.</param>
        /// <param name="width">Ширина вырезаемой области.</param>
        /// <param name="height">Высота вырезаемой области.</param>
        /// <returns>Новая поверхность с вырезанной областью.</returns>
        public SurfaceData<TNumber> SubSurface(int x, int y, int width, int height)
        {
            if (width <= 0)
                throw new ArgumentOutOfRangeException(nameof(width));
            if (height <= 0)
                throw new ArgumentOutOfRangeException(nameof(height));
            if (x < 0 || y < 0 || x + width > _width || y + height > _height)
                throw new ArgumentOutOfRangeException(nameof(x), "Вырезаемая область выходит за пределы поверхности.");

            var result = CreateSameType(width, height);
            for (var row = 0; row < height; row++)
            {
                var srcRow = _data.AsSpan(((y + row) * _width) + x, width);
                var dstRow = result._data.AsSpan(row * width, width);
                srcRow.CopyTo(dstRow);
            }

            return result;
        }

        /// <summary>
        /// Копирует содержимое другой поверхности в текущую по указанным координатам (с автоматическим отсечением по краям).
        /// </summary>
        /// <param name="source">Поверхность-источник.</param>
        /// <param name="destX">Координата X назначения.</param>
        /// <param name="destY">Координата Y назначения.</param>
        public void Blit(SurfaceData<TNumber> source, int destX, int destY)
        {
            ArgumentNullException.ThrowIfNull(source);

            var srcStartX = destX < 0 ? -destX : 0;
            var srcStartY = destY < 0 ? -destY : 0;
            var dstStartX = Math.Max(0, destX);
            var dstStartY = Math.Max(0, destY);

            var copyWidth = Math.Min(source._width - srcStartX, _width - dstStartX);
            var copyHeight = Math.Min(source._height - srcStartY, _height - dstStartY);

            if (copyWidth <= 0 || copyHeight <= 0)
                return;

            for (var row = 0; row < copyHeight; row++)
            {
                var srcSpan = source._data.AsSpan(((srcStartY + row) * source._width) + srcStartX, copyWidth);
                var dstSpan = _data.AsSpan(((dstStartY + row) * _width) + dstStartX, copyWidth);
                srcSpan.CopyTo(dstSpan);
            }
        }

        /// <summary>
        /// Отражает поверхность по горизонтали (слева направо) на месте.
        /// </summary>
        public void FlipHorizontal()
        {
            for (var y = 0; y < _height; y++)
            {
                GetRowSpan(y).Reverse();
            }
        }

        /// <summary>
        /// Отражает поверхность по вертикали (сверху вниз) на месте.
        /// </summary>
        public void FlipVertical()
        {
            var halfHeight = _height / 2;
            var tempRow = new TNumber[_width];
            var tempSpan = tempRow.AsSpan();

            for (var y = 0; y < halfHeight; y++)
            {
                var topRow = GetRowSpan(y);
                var bottomRow = GetRowSpan(_height - 1 - y);

                topRow.CopyTo(tempSpan);
                bottomRow.CopyTo(topRow);
                tempSpan.CopyTo(bottomRow);
            }
        }

        /// <summary>
        /// Поворачивает поверхность на 90 градусов и возвращает новый экземпляр.
        /// </summary>
        /// <param name="clockwise">Если true — по часовой стрелке, иначе — против часовой.</param>
        /// <returns>Новая повернутая поверхность.</returns>
        public SurfaceData<TNumber> Rotate90(bool clockwise = true)
        {
            var result = CreateSameType(_height, _width);

            if (clockwise)
            {
                for (var y = 0; y < _height; y++)
                {
                    var dstX = _height - 1 - y;
                    var srcRowOffset = y * _width;
                    for (var x = 0; x < _width; x++)
                    {
                        result._data[dstX + (x * _height)] = _data[srcRowOffset + x];
                    }
                }
            }
            else
            {
                for (var y = 0; y < _height; y++)
                {
                    var srcRowOffset = y * _width;
                    for (var x = 0; x < _width; x++)
                    {
                        var dstY = _width - 1 - x;
                        result._data[y + (dstY * _height)] = _data[srcRowOffset + x];
                    }
                }
            }

            return result;
        }
        #endregion

        #region Sampling & Resizing
        /// <summary>
        /// Выборка значения по нормализованным координатам UV [0..1].
        /// </summary>
        /// <param name="u">Нормализованная координата по горизонтали [0..1].</param>
        /// <param name="v">Нормализованная координата по вертикали [0..1].</param>
        /// <param name="useBilinear">Использовать билинейную интерполяцию.</param>
        /// <returns>Значение в указанной точке.</returns>
        public TNumber Sample(double u, double v, bool useBilinear = true)
        {
            if (_width <= 0 || _height <= 0 || _data.Length == 0)
                return default;

            u = u < 0.0 ? 0.0 : u > 1.0 ? 1.0 : u;
            v = v < 0.0 ? 0.0 : v > 1.0 ? 1.0 : v;

            if (!useBilinear || (_width == 1 && _height == 1))
            {
                var x = Math.Min((int)(u * _width), _width - 1);
                var y = Math.Min((int)(v * _height), _height - 1);
                return _data[x + (y * _width)];
            }

            var fx = u * (_width - 1);
            var fy = v * (_height - 1);

            var x0 = (int)Math.Floor(fx);
            var y0 = (int)Math.Floor(fy);
            var x1 = Math.Min(x0 + 1, _width - 1);
            var y1 = Math.Min(y0 + 1, _height - 1);

            var tx = fx - x0;
            var ty = fy - y0;

            var c00 = _data[x0 + (y0 * _width)];
            var c10 = _data[x1 + (y0 * _width)];
            var c01 = _data[x0 + (y1 * _width)];
            var c11 = _data[x1 + (y1 * _width)];

            var top = Lerp(c00, c10, tx);
            var bottom = Lerp(c01, c11, tx);
            return Lerp(top, bottom, ty);
        }

        /// <summary>
        /// Изменяет размеры поверхности на месте с использованием интерполяции ближайшего соседа.
        /// </summary>
        /// <param name="newWidth">Новая ширина.</param>
        /// <param name="newHeight">Новая высота.</param>
        public void Resize(int newWidth, int newHeight)
        {
            Resize(newWidth, newHeight, useBilinear: false);
        }

        /// <summary>
        /// Изменяет размеры поверхности на месте с выбором алгоритма интерполяции.
        /// </summary>
        /// <param name="newWidth">Новая ширина.</param>
        /// <param name="newHeight">Новая высота.</param>
        /// <param name="useBilinear">Использовать билинейную интерполяцию.</param>
        public void Resize(int newWidth, int newHeight, bool useBilinear)
        {
            if (newWidth <= 0)
                throw new ArgumentOutOfRangeException(nameof(newWidth), "Новая ширина должна быть больше нуля.");
            if (newHeight <= 0)
                throw new ArgumentOutOfRangeException(nameof(newHeight), "Новая высота должна быть больше нуля.");

            if (newWidth == _width && newHeight == _height && _rank == 2)
                return;

            _data = BuildResizedBuffer(newWidth, newHeight, useBilinear);
            _width = newWidth;
            _height = newHeight;
            _rank = 2;
        }

        /// <summary>
        /// Создает новую поверхность указанного размера, не изменяя текущую.
        /// </summary>
        /// <param name="newWidth">Новая ширина.</param>
        /// <param name="newHeight">Новая высота.</param>
        /// <param name="useBilinear">Использовать билинейную интерполяцию.</param>
        /// <returns>Новая масштабированная поверхность.</returns>
        public SurfaceData<TNumber> Resized(int newWidth, int newHeight, bool useBilinear = false)
        {
            if (newWidth <= 0)
                throw new ArgumentOutOfRangeException(nameof(newWidth), "Новая ширина должна быть больше нуля.");
            if (newHeight <= 0)
                throw new ArgumentOutOfRangeException(nameof(newHeight), "Новая высота должна быть больше нуля.");

            var result = CreateSameType(newWidth, newHeight);
            if (newWidth == _width && newHeight == _height && _rank == 2)
            {
                Array.Copy(_data, result._data, _data.Length);
            }
            else
            {
                result._data = BuildResizedBuffer(newWidth, newHeight, useBilinear);
            }

            return result;
        }

        /// <summary>
        /// Создает новый буфер поверхности указанного размера с использованием интерполяции.
        /// </summary>
        /// <param name="newWidth">Новая ширина.</param>
        /// <param name="newHeight">Новая высота.</param>
        /// <param name="useBilinear">Использовать билинейную интерполяцию.</param>
        /// <returns>Новый буфер поверхности.</returns>
        private TNumber[] BuildResizedBuffer(int newWidth, int newHeight, bool useBilinear)
        {
            var tempData = new TNumber[newWidth * newHeight];
            var factorX = _width / (double)newWidth;
            var factorY = _height / (double)newHeight;

            if (useBilinear)
            {
                // Построчный обход (внешний цикл по Y) для максимальной локальности кеша CPU
                for (var y = 0; y < newHeight; y++)
                {
                    var srcY = y * factorY;
                    var floorY = (int)Math.Floor(srcY);
                    var ceilY = Math.Min(floorY + 1, _height - 1);
                    var fractionY = srcY - floorY;

                    var rowOffset0 = floorY * _width;
                    var rowOffset1 = ceilY * _width;
                    var dstRowOffset = y * newWidth;

                    for (var x = 0; x < newWidth; x++)
                    {
                        var srcX = x * factorX;
                        var floorX = (int)Math.Floor(srcX);
                        var ceilX = Math.Min(floorX + 1, _width - 1);
                        var fractionX = srcX - floorX;

                        var c1 = _data[rowOffset0 + floorX];
                        var c2 = _data[rowOffset0 + ceilX];
                        var c3 = _data[rowOffset1 + floorX];
                        var c4 = _data[rowOffset1 + ceilX];

                        var b1 = Lerp(c1, c2, fractionX);
                        var b2 = Lerp(c3, c4, fractionX);
                        tempData[dstRowOffset + x] = Lerp(b1, b2, fractionY);
                    }
                }
            }
            else
            {
                for (var y = 0; y < newHeight; y++)
                {
                    var gy = Math.Min((int)Math.Floor(y * factorY), _height - 1);
                    var srcRowOffset = gy * _width;
                    var dstRowOffset = y * newWidth;

                    for (var x = 0; x < newWidth; x++)
                    {
                        var gx = Math.Min((int)Math.Floor(x * factorX), _width - 1);
                        tempData[dstRowOffset + x] = _data[srcRowOffset + gx];
                    }
                }
            }

            return tempData;
        }

        /// <summary>
        /// Линейная интерполяция между двумя значениями.
        /// Базовая реализация выполняет ступенчатую интерполяцию (ближайший сосед); переопределяется в наследниках.
        /// </summary>
        /// <param name="a">Начальное значение.</param>
        /// <param name="b">Конечное значение.</param>
        /// <param name="t">Коэффициент интерполяции [0..1].</param>
        /// <returns>Интерполированное значение.</returns>
        protected virtual TNumber Lerp(TNumber a, TNumber b, double t)
        {
            return t < 0.5 ? a : b;
        }

        /// <summary>
        /// Фабричный метод создания экземпляра того же типа заданного размера.
        /// Переопределяется в наследниках для сохранения конкретного типа при операциях SubSurface, Rotate90 и Resized.
        /// </summary>
        /// <param name="width">Ширина.</param>
        /// <param name="height">Высота.</param>
        /// <returns>Новый экземпляр поверхности того же типа.</returns>
        protected virtual SurfaceData<TNumber> CreateSameType(int width, int height)
        {
            return new SurfaceData<TNumber>(width, height);
        }
        #endregion

        #region System methods
        /// <summary>
        /// Создает полную копию поверхности.
        /// </summary>
        /// <returns>Полная копия поверхности.</returns>
        public virtual SurfaceData<TNumber> Clone() => new(this);

        /// <summary>
        /// Создает полную копию поверхности.
        /// </summary>
        /// <returns>Полная копия поверхности.</returns>
        object ICloneable.Clone() => Clone();
        #endregion
    }
    /**@}*/
}
