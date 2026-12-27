using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Lotus.Core
{
    /** \addtogroup CoreCommonTypes
    *@{*/
    /// <summary>
    /// Двухмерная поверхность данных для хранения и обработки цветов <see cref="TColor"/>.
    /// </summary>
    /// <remarks>
    /// Поддерживает прямую работу с байтовыми и целочисленными буферами (RGBA, BGRA, ARGB),
    /// интеграцию с Unity (Color32, Texture2D), билинейную интерполяцию через <see cref="TColor.Lerp"/>, 
    /// тонирование и замену цвета.
    /// </remarks>
    public class SurfaceColor : SurfaceData<TColor>
    {
        #region Constructors
        /// <summary>
        /// Конструктор инициализирует поверхность минимального размера 1x1.
        /// </summary>
        public SurfaceColor() : base()
        {
        }

        /// <summary>
        /// Конструктор инициализирует двухмерную цветовую поверхность указанного размера.
        /// </summary>
        /// <param name="width">Ширина поверхности.</param>
        /// <param name="height">Высота поверхности.</param>
        public SurfaceColor(int width, int height) : base(width, height)
        {
        }

        /// <summary>
        /// Конструктор инициализирует двухмерную цветовую поверхность и заполняет ее указанным цветом.
        /// </summary>
        /// <param name="width">Ширина поверхности.</param>
        /// <param name="height">Высота поверхности.</param>
        /// <param name="fillColor">Начальный цвет всех пикселей.</param>
        public SurfaceColor(int width, int height, TColor fillColor) : base(width, height, fillColor)
        {
        }

        /// <summary>
        /// Конструктор инициализирует одномерную цветовую поверхность копией указанного массива.
        /// </summary>
        /// <param name="data">Исходный массив цветов.</param>
        public SurfaceColor(TColor[] data) : base(data)
        {
        }

        /// <summary>
        /// Конструктор инициализирует двухмерную цветовую поверхность копией указанного массива и размерами.
        /// </summary>
        /// <param name="data">Исходный массив цветов.</param>
        /// <param name="width">Ширина поверхности.</param>
        /// <param name="height">Высота поверхности.</param>
        public SurfaceColor(TColor[] data, int width, int height) : base(data, width, height)
        {
        }

        /// <summary>
        /// Конструктор копирования.
        /// </summary>
        /// <param name="source">Исходная цветовая поверхность.</param>
        public SurfaceColor(SurfaceColor source) : base(source)
        {
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Конструктор инициализирует одномерную цветовую поверхность из массива <see cref="UnityEngine.Color32"/>.
        /// </summary>
        /// <param name="data">Массив цветов Unity.</param>
        public SurfaceColor(UnityEngine.Color32[] data)
        {
            SetFromData(data);
        }

        /// <summary>
        /// Конструктор инициализирует двухмерную цветовую поверхность из текстуры <see cref="UnityEngine.Texture2D"/>.
        /// </summary>
        /// <param name="texture">Текстура Unity.</param>
        public SurfaceColor(UnityEngine.Texture2D? texture)
        {
            if (texture != null)
            {
                SetFromData(texture);
            }
            else
            {
                _data = new TColor[] { TColor.FromBGRA(0xFFFFFFFF) };
                _width = 1;
                _height = 1;
                _rank = 1;
            }
        }
#endif
        #endregion

        #region Span & Bounds Methods
        /// <summary>
        /// Возвращает прямую проекцию буфера цветов в виде <see cref="Span{Byte}"/> в порядке RGBA без выделения памяти.
        /// </summary>
        /// <returns>Прямая проекция буфера цветов в виде <see cref="Span{Byte}"/> в порядке RGBA без выделения памяти.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Span<byte> AsByteSpanRGBA()
        {
            return MemoryMarshal.AsBytes(_data.AsSpan());
        }
        #endregion

        #region Buffer Management
        /// <summary>
        /// Копирует пиксели поверхности в целевой байтовый буфер в формате RGBA (4 байта на пиксель).
        /// </summary>
        /// <param name="destination">Целевой буфер (длина не менее Count * 4).</param>
        public void CopyToBytesRGBA(Span<byte> destination)
        {
            var requiredLength = _data.Length * 4;
            if (destination.Length < requiredLength)
                throw new ArgumentException($"Размер целевого буфера ({destination.Length}) меньше требуемого ({requiredLength}).", nameof(destination));

            AsByteSpanRGBA().CopyTo(destination);
        }

        /// <summary>
        /// Загружает пиксели поверхности из байтового буфера в формате RGBA (4 байта на пиксель).
        /// </summary>
        /// <param name="source">Исходный байтовый буфер.</param>
        /// <param name="width">Ширина поверхности.</param>
        /// <param name="height">Высота поверхности.</param>
        public void SetFromBytesRGBA(ReadOnlySpan<byte> source, int width, int height)
        {
            if (width <= 0)
                throw new ArgumentOutOfRangeException(nameof(width));
            if (height <= 0)
                throw new ArgumentOutOfRangeException(nameof(height));

            var requiredLength = width * height * 4;
            if (source.Length < requiredLength)
                throw new ArgumentException($"Размер исходного буфера ({source.Length}) меньше требуемого ({requiredLength}).", nameof(source));

            Allocate(width, height);
            source[..requiredLength].CopyTo(AsByteSpanRGBA());
        }

        /// <summary>
        /// Копирует пиксели поверхности в целевой байтовый буфер в формате BGRA (стандарт WPF / Avalonia / SkiaSharp).
        /// </summary>
        /// <param name="destination">Целевой буфер (длина не менее Count * 4).</param>
        public void CopyToBytesBGRA(Span<byte> destination)
        {
            var requiredLength = _data.Length * 4;
            if (destination.Length < requiredLength)
                throw new ArgumentException($"Размер целевого буфера ({destination.Length}) меньше требуемого ({requiredLength}).", nameof(destination));

            for (var i = 0; i < _data.Length; i++)
            {
                var c = _data[i];
                var offset = i * 4;
                destination[offset] = c.B;
                destination[offset + 1] = c.G;
                destination[offset + 2] = c.R;
                destination[offset + 3] = c.A;
            }
        }

        /// <summary>
        /// Загружает пиксели поверхности из байтового буфера в формате BGRA (стандарт WPF / Avalonia / SkiaSharp).
        /// </summary>
        /// <param name="source">Исходный байтовый буфер.</param>
        /// <param name="width">Ширина поверхности.</param>
        /// <param name="height">Высота поверхности.</param>
        public void SetFromBytesBGRA(ReadOnlySpan<byte> source, int width, int height)
        {
            if (width <= 0)
                throw new ArgumentOutOfRangeException(nameof(width));
            if (height <= 0)
                throw new ArgumentOutOfRangeException(nameof(height));

            var requiredLength = width * height * 4;
            if (source.Length < requiredLength)
                throw new ArgumentException($"Размер исходного буфера ({source.Length}) меньше требуемого ({requiredLength}).", nameof(source));

            Allocate(width, height);
            for (var i = 0; i < _data.Length; i++)
            {
                var offset = i * 4;
                _data[i] = new TColor(
                    source[offset + 2],
                    source[offset + 1],
                    source[offset],
                    source[offset + 3]);
            }
        }

        /// <summary>
        /// Копирует пиксели поверхности в целочисленный буфер в упакованном формате ARGB (0xAARRGGBB).
        /// </summary>
        /// <param name="destination">Целевой буфер (длина не менее Count).</param>
        public void CopyToIntARGB(Span<int> destination)
        {
            if (destination.Length < _data.Length)
                throw new ArgumentException($"Размер целевого буфера ({destination.Length}) меньше требуемого ({_data.Length}).", nameof(destination));

            for (var i = 0; i < _data.Length; i++)
            {
                destination[i] = _data[i].ToARGB();
            }
        }

        /// <summary>
        /// Загружает пиксели поверхности из целочисленного буфера в упакованном формате ARGB (0xAARRGGBB).
        /// </summary>
        /// <param name="source">Исходный буфер.</param>
        /// <param name="width">Ширина поверхности.</param>
        /// <param name="height">Высота поверхности.</param>
        public void SetFromIntARGB(ReadOnlySpan<int> source, int width, int height)
        {
            if (width <= 0)
                throw new ArgumentOutOfRangeException(nameof(width));
            if (height <= 0)
                throw new ArgumentOutOfRangeException(nameof(height));

            var requiredLength = width * height;
            if (source.Length < requiredLength)
                throw new ArgumentException($"Размер исходного буфера ({source.Length}) меньше требуемого ({requiredLength}).", nameof(source));

            Allocate(width, height);
            for (var i = 0; i < requiredLength; i++)
            {
                _data[i] = TColor.FromARGB(source[i]);
            }
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Загружает пиксели из массива <see cref="UnityEngine.Color32"/>.
        /// </summary>
        /// <param name="data">Массив цветов Unity.</param>
        public void SetFromData(UnityEngine.Color32[] data)
        {
            ArgumentNullException.ThrowIfNull(data);

            _data = new TColor[data.Length];
            for (var i = 0; i < _data.Length; i++)
            {
                var c = data[i];
                _data[i] = new TColor(c.r, c.g, c.b, c.a);
            }
            _width = data.Length;
            _height = data.Length > 0 ? 1 : 0;
            _rank = 1;
        }

        /// <summary>
        /// Загружает пиксели и размеры из текстуры <see cref="UnityEngine.Texture2D"/>.
        /// </summary>
        /// <param name="texture">Текстура Unity.</param>
        public void SetFromData(UnityEngine.Texture2D texture)
        {
            ArgumentNullException.ThrowIfNull(texture);

            var pixels = texture.GetPixels32();
            _data = new TColor[pixels.Length];
            for (var i = 0; i < _data.Length; i++)
            {
                var c = pixels[i];
                _data[i] = new TColor(c.r, c.g, c.b, c.a);
            }
            _width = texture.width;
            _height = texture.height;
            _rank = 2;
        }
#endif
        #endregion

        #region Unity Integration
#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Экспортирует данные поверхности в новый массив <see cref="UnityEngine.Color32"/>.
        /// </summary>
        /// <returns>Массив цветов Unity.</returns>
        public UnityEngine.Color32[] ToColor32Array()
        {
            var result = new UnityEngine.Color32[_data.Length];
            for (var i = 0; i < _data.Length; i++)
            {
                var c = _data[i];
                result[i] = new UnityEngine.Color32(c.R, c.G, c.B, c.A);
            }
            return result;
        }

        /// <summary>
        /// Создает новую текстуру <see cref="UnityEngine.Texture2D"/> из данных поверхности.
        /// </summary>
        /// <param name="mipChain">Создавать ли мип-уровни.</param>
        /// <param name="linear">Линейное цветовое пространство.</param>
        /// <returns>Текстура Unity.</returns>
        public UnityEngine.Texture2D ToTexture2D(bool mipChain = false, bool linear = false)
        {
            var texture = new UnityEngine.Texture2D(_width, _height, UnityEngine.TextureFormat.RGBA32, mipChain, linear);
            texture.SetPixels32(ToColor32Array());
            texture.Apply(updateMipmaps: mipChain);
            return texture;
        }
#endif
        #endregion

        #region Image Operations
        /// <summary>
        /// Заменяет все пиксели, совпадающие с <paramref name="oldColor"/> (с учетом допуска), на <paramref name="newColor"/>.
        /// </summary>
        /// <param name="oldColor">Искомый цвет.</param>
        /// <param name="newColor">Новый цвет.</param>
        /// <param name="tolerance">Допустимое отклонение по каналам RGB [0..255].</param>
        /// <returns>Количество замененных пикселей.</returns>
        public int ReplaceColor(TColor oldColor, TColor newColor, int tolerance = 0)
        {
            var replaced = 0;
            if (tolerance <= 0)
            {
                for (var i = 0; i < _data.Length; i++)
                {
                    if (_data[i].Equals(oldColor))
                    {
                        _data[i] = newColor;
                        replaced++;
                    }
                }
            }
            else
            {
                for (var i = 0; i < _data.Length; i++)
                {
                    if (TColor.Approximately(_data[i], oldColor, tolerance))
                    {
                        _data[i] = newColor;
                        replaced++;
                    }
                }
            }

            return replaced;
        }

        /// <summary>
        /// Модулирует (тонирует) все пиксели поверхности указанным цветом.
        /// </summary>
        /// <param name="tintColor">Цвет тонирования.</param>
        public void Tint(TColor tintColor)
        {
            for (var i = 0; i < _data.Length; i++)
            {
                _data[i] = TColor.Modulate(_data[i], tintColor);
            }
        }

        /// <summary>
        /// Устанавливает заданное значение альфа-канала для всех пикселей поверхности.
        /// </summary>
        /// <param name="alpha">Значение прозрачности [0..255].</param>
        public void SetAlpha(byte alpha)
        {
            for (var i = 0; i < _data.Length; i++)
            {
                _data[i].A = alpha;
            }
        }
        #endregion

        #region 2D Operations (Crop, Blit, Flip, Rotate)
        /// <summary>
        /// Вырезает прямоугольную область цветовой поверхности в новый экземпляр <see cref="SurfaceColor"/>.
        /// </summary>
        /// <param name="x">Координата X начала области.</param>
        /// <param name="y">Координата Y начала области.</param>
        /// <param name="width">Ширина области.</param>
        /// <param name="height">Высота области.</param>
        /// <returns>Вырезанная область цветовой поверхности.</returns>
        public new SurfaceColor SubSurface(int x, int y, int width, int height)
        {
            return (SurfaceColor)base.SubSurface(x, y, width, height);
        }

        /// <summary>
        /// Поворачивает цветовую поверхность на 90 градусов и возвращает новый экземпляр <see cref="SurfaceColor"/>.
        /// </summary>
        /// <param name="clockwise">Направление вращения.</param>
        /// <returns>Повернутая область цветовой поверхности.</returns>
        public new SurfaceColor Rotate90(bool clockwise = true)
        {
            return (SurfaceColor)base.Rotate90(clockwise);
        }
        #endregion

        #region Sampling & Resizing
        /// <summary>
        /// Создает новую масштабированную цветовую поверхность <see cref="SurfaceColor"/>.
        /// </summary>
        /// <param name="newWidth">Новая ширина.</param>
        /// <param name="newHeight">Новая высота.</param>
        /// <param name="useBilinear">Использовать билинейную интерполяцию.</param>
        /// <returns>Новая масштабированная область цветовой поверхности.</returns>
        public new SurfaceColor Resized(int newWidth, int newHeight, bool useBilinear = false)
        {
            return (SurfaceColor)base.Resized(newWidth, newHeight, useBilinear);
        }

        /// <summary>
        /// Линейная интерполяция между двумя цветами.
        /// </summary>
        /// <param name="a">Начальный цвет.</param>
        /// <param name="b">Конечный цвет.</param>
        /// <param name="t">Коэффициент интерполяции [0..1].</param>
        /// <returns>Интерполированный цвет.</returns>
        protected override TColor Lerp(TColor a, TColor b, double t)
        {
            return TColor.Lerp(a, b, (float)t);
        }

        /// <summary>
        /// Создает новый экземпляр поверхности того же типа.
        /// </summary>
        /// <param name="width">Ширина.</param>
        /// <param name="height">Высота.</param>
        /// <returns>Новый экземпляр поверхности того же типа.</returns>
        protected override SurfaceData<TColor> CreateSameType(int width, int height)
        {
            return new SurfaceColor(width, height);
        }
        #endregion

        #region System methods
        /// <summary>
        /// Создает полную копию цветовой поверхности.
        /// </summary>
        /// <returns>Полная копия цветовой поверхности.</returns>
        public new SurfaceColor Clone() => new(this);
        #endregion
    }
    /**@}*/
}
