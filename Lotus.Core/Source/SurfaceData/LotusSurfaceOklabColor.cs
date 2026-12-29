using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Lotus.Core
{
    /** \addtogroup CoreSurfaceData
    *@{*/
    /// <summary>
    /// Двухмерная поверхность данных для хранения и обработки цветов <see cref="TOklabColor"/>.
    /// </summary>
    /// <remarks>
    /// Поддерживает прямую работу с буферами float и byte в порядке L, A, B,
    /// преобразование из <see cref="SurfaceColor"/> и обратно, билинейную интерполяцию
    /// через <see cref="TOklabColor.Lerp"/> и замену цвета.
    /// Альфа-канал в модели Oklab не хранится: при обратном преобразовании в <see cref="TColor"/> используется значение 255.
    /// </remarks>
    public class SurfaceOklabColor : SurfaceData<TOklabColor>
    {
        #region Constructors
        /// <summary>
        /// Конструктор инициализирует поверхность минимального размера 1x1.
        /// </summary>
        public SurfaceOklabColor() : base()
        {
        }

        /// <summary>
        /// Конструктор инициализирует двухмерную цветовую поверхность указанного размера.
        /// </summary>
        /// <param name="width">Ширина поверхности.</param>
        /// <param name="height">Высота поверхности.</param>
        public SurfaceOklabColor(int width, int height) : base(width, height)
        {
        }

        /// <summary>
        /// Конструктор инициализирует двухмерную цветовую поверхность и заполняет ее указанным цветом.
        /// </summary>
        /// <param name="width">Ширина поверхности.</param>
        /// <param name="height">Высота поверхности.</param>
        /// <param name="fillColor">Начальный цвет всех пикселей.</param>
        public SurfaceOklabColor(int width, int height, TOklabColor fillColor) : base(width, height, fillColor)
        {
        }

        /// <summary>
        /// Конструктор инициализирует одномерную цветовую поверхность копией указанного массива.
        /// </summary>
        /// <param name="data">Исходный массив цветов.</param>
        public SurfaceOklabColor(TOklabColor[] data) : base(data)
        {
        }

        /// <summary>
        /// Конструктор инициализирует двухмерную цветовую поверхность копией указанного массива и размерами.
        /// </summary>
        /// <param name="data">Исходный массив цветов.</param>
        /// <param name="width">Ширина поверхности.</param>
        /// <param name="height">Высота поверхности.</param>
        public SurfaceOklabColor(TOklabColor[] data, int width, int height) : base(data, width, height)
        {
        }

        /// <summary>
        /// Конструктор копирования.
        /// </summary>
        /// <param name="source">Исходная цветовая поверхность.</param>
        public SurfaceOklabColor(SurfaceOklabColor source) : base(source)
        {
        }

        /// <summary>
        /// Конструктор инициализирует поверхность преобразованием цветов из <see cref="SurfaceColor"/>.
        /// </summary>
        /// <param name="source">Исходная поверхность в формате RGBA.</param>
        public SurfaceOklabColor(SurfaceColor source)
        {
            SetFromSurfaceColor(source);
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Конструктор инициализирует одномерную цветовую поверхность из массива <see cref="UnityEngine.Color32"/>.
        /// </summary>
        /// <param name="data">Массив цветов Unity.</param>
        public SurfaceOklabColor(UnityEngine.Color32[] data)
        {
            SetFromData(data);
        }

        /// <summary>
        /// Конструктор инициализирует двухмерную цветовую поверхность из текстуры <see cref="UnityEngine.Texture2D"/>.
        /// </summary>
        /// <param name="texture">Текстура Unity.</param>
        public SurfaceOklabColor(UnityEngine.Texture2D? texture)
        {
            if (texture != null)
            {
                SetFromData(texture);
            }
            else
            {
                _data = new TOklabColor[] { TOklabColor.FromColor(TColor.FromBGRA(0xFFFFFFFF)) };
                _width = 1;
                _height = 1;
                _rank = 1;
            }
        }
#endif
        #endregion

        #region Span & Bounds Methods
        /// <summary>
        /// Возвращает прямую проекцию буфера цветов в виде <see cref="Span{Byte}"/> в порядке L, A, B без выделения памяти.
        /// </summary>
        /// <returns>Прямая проекция буфера цветов в виде <see cref="Span{Byte}"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Span<byte> AsByteSpan()
        {
            return MemoryMarshal.AsBytes(_data.AsSpan());
        }

        /// <summary>
        /// Возвращает прямую проекцию буфера цветов в виде <see cref="Span{Single}"/> в порядке L, A, B без выделения памяти.
        /// </summary>
        /// <returns>Прямая проекция буфера цветов в виде <see cref="Span{Single}"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Span<float> AsFloatSpan()
        {
            return MemoryMarshal.Cast<TOklabColor, float>(_data.AsSpan());
        }
        #endregion

        #region Buffer Management
        /// <summary>
        /// Копирует пиксели поверхности в целевой буфер float в порядке L, A, B (3 значения на пиксель).
        /// </summary>
        /// <param name="destination">Целевой буфер (длина не менее Count * 3).</param>
        public void CopyToFloats(Span<float> destination)
        {
            var requiredLength = _data.Length * 3;
            if (destination.Length < requiredLength)
                throw new ArgumentException($"Размер целевого буфера ({destination.Length}) меньше требуемого ({requiredLength}).", nameof(destination));

            AsFloatSpan().CopyTo(destination);
        }

        /// <summary>
        /// Загружает пиксели поверхности из буфера float в порядке L, A, B (3 значения на пиксель).
        /// </summary>
        /// <param name="source">Исходный буфер.</param>
        /// <param name="width">Ширина поверхности.</param>
        /// <param name="height">Высота поверхности.</param>
        public void SetFromFloats(ReadOnlySpan<float> source, int width, int height)
        {
            if (width <= 0)
                throw new ArgumentOutOfRangeException(nameof(width));
            if (height <= 0)
                throw new ArgumentOutOfRangeException(nameof(height));

            var requiredLength = width * height * 3;
            if (source.Length < requiredLength)
                throw new ArgumentException($"Размер исходного буфера ({source.Length}) меньше требуемого ({requiredLength}).", nameof(source));

            Allocate(width, height);
            source[..requiredLength].CopyTo(AsFloatSpan());
        }

        /// <summary>
        /// Копирует пиксели поверхности в целевой байтовый буфер в порядке L, A, B (12 байт на пиксель).
        /// </summary>
        /// <param name="destination">Целевой буфер (длина не менее Count * 12).</param>
        public void CopyToBytes(Span<byte> destination)
        {
            var requiredLength = _data.Length * 12;
            if (destination.Length < requiredLength)
                throw new ArgumentException($"Размер целевого буфера ({destination.Length}) меньше требуемого ({requiredLength}).", nameof(destination));

            AsByteSpan().CopyTo(destination);
        }

        /// <summary>
        /// Загружает пиксели поверхности из байтового буфера в порядке L, A, B (12 байт на пиксель).
        /// </summary>
        /// <param name="source">Исходный байтовый буфер.</param>
        /// <param name="width">Ширина поверхности.</param>
        /// <param name="height">Высота поверхности.</param>
        public void SetFromBytes(ReadOnlySpan<byte> source, int width, int height)
        {
            if (width <= 0)
                throw new ArgumentOutOfRangeException(nameof(width));
            if (height <= 0)
                throw new ArgumentOutOfRangeException(nameof(height));

            var requiredLength = width * height * 12;
            if (source.Length < requiredLength)
                throw new ArgumentException($"Размер исходного буфера ({source.Length}) меньше требуемого ({requiredLength}).", nameof(source));

            Allocate(width, height);
            source[..requiredLength].CopyTo(AsByteSpan());
        }

        /// <summary>
        /// Загружает пиксели преобразованием из поверхности <see cref="SurfaceColor"/>.
        /// </summary>
        /// <param name="source">Исходная поверхность в формате RGBA.</param>
        public void SetFromSurfaceColor(SurfaceColor source)
        {
            ArgumentNullException.ThrowIfNull(source);

            Allocate(source.Width, source.Height);
            _rank = source.Rank;

            var src = source.AsSpan();
            for (var i = 0; i < _data.Length; i++)
            {
                _data[i] = TOklabColor.FromColor(src[i]);
            }
        }

        /// <summary>
        /// Создает поверхность <see cref="SurfaceColor"/> преобразованием текущих цветов Oklab.
        /// </summary>
        /// <returns>Поверхность в формате RGBA.</returns>
        public SurfaceColor ToSurfaceColor()
        {
            var result = new SurfaceColor(_width, _height);
            var dst = result.AsSpan();
            for (var i = 0; i < _data.Length; i++)
            {
                dst[i] = _data[i].ToColor();
            }

            return result;
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Загружает пиксели из массива <see cref="UnityEngine.Color32"/>.
        /// </summary>
        /// <param name="data">Массив цветов Unity.</param>
        public void SetFromData(UnityEngine.Color32[] data)
        {
            ArgumentNullException.ThrowIfNull(data);

            _data = new TOklabColor[data.Length];
            for (var i = 0; i < _data.Length; i++)
            {
                var c = data[i];
                _data[i] = TOklabColor.FromSrgb(c.r, c.g, c.b);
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
            _data = new TOklabColor[pixels.Length];
            for (var i = 0; i < _data.Length; i++)
            {
                var c = pixels[i];
                _data[i] = TOklabColor.FromSrgb(c.r, c.g, c.b);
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
                var c = _data[i].ToColor();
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
        /// <param name="tolerance">Допустимое отклонение по компонентам L, A, B.</param>
        /// <returns>Количество замененных пикселей.</returns>
        public int ReplaceColor(TOklabColor oldColor, TOklabColor newColor, float tolerance = 0f)
        {
            var replaced = 0;
            if (tolerance <= 0f)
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
                    var color = _data[i];
                    if (Math.Abs(color.L - oldColor.L) <= tolerance &&
                        Math.Abs(color.A - oldColor.A) <= tolerance &&
                        Math.Abs(color.B - oldColor.B) <= tolerance)
                    {
                        _data[i] = newColor;
                        replaced++;
                    }
                }
            }

            return replaced;
        }
        #endregion

        #region 2D Operations (Crop, Blit, Flip, Rotate)
        /// <summary>
        /// Вырезает прямоугольную область цветовой поверхности в новый экземпляр <see cref="SurfaceOklabColor"/>.
        /// </summary>
        /// <param name="x">Координата X начала области.</param>
        /// <param name="y">Координата Y начала области.</param>
        /// <param name="width">Ширина области.</param>
        /// <param name="height">Высота области.</param>
        /// <returns>Вырезанная область цветовой поверхности.</returns>
        public new SurfaceOklabColor SubSurface(int x, int y, int width, int height)
        {
            return (SurfaceOklabColor)base.SubSurface(x, y, width, height);
        }

        /// <summary>
        /// Поворачивает цветовую поверхность на 90 градусов и возвращает новый экземпляр <see cref="SurfaceOklabColor"/>.
        /// </summary>
        /// <param name="clockwise">Направление вращения.</param>
        /// <returns>Повернутая область цветовой поверхности.</returns>
        public new SurfaceOklabColor Rotate90(bool clockwise = true)
        {
            return (SurfaceOklabColor)base.Rotate90(clockwise);
        }
        #endregion

        #region Sampling & Resizing
        /// <summary>
        /// Создает новую масштабированную цветовую поверхность <see cref="SurfaceOklabColor"/>.
        /// </summary>
        /// <param name="newWidth">Новая ширина.</param>
        /// <param name="newHeight">Новая высота.</param>
        /// <param name="useBilinear">Использовать билинейную интерполяцию.</param>
        /// <returns>Новая масштабированная область цветовой поверхности.</returns>
        public new SurfaceOklabColor Resized(int newWidth, int newHeight, bool useBilinear = false)
        {
            return (SurfaceOklabColor)base.Resized(newWidth, newHeight, useBilinear);
        }

        /// <summary>
        /// Линейная интерполяция между двумя цветами Oklab.
        /// </summary>
        /// <param name="a">Начальный цвет.</param>
        /// <param name="b">Конечный цвет.</param>
        /// <param name="t">Коэффициент интерполяции [0..1].</param>
        /// <returns>Интерполированный цвет.</returns>
        protected override TOklabColor Lerp(TOklabColor a, TOklabColor b, double t)
        {
            return TOklabColor.Lerp(a, b, (float)t);
        }

        /// <summary>
        /// Создает новый экземпляр поверхности того же типа.
        /// </summary>
        /// <param name="width">Ширина.</param>
        /// <param name="height">Высота.</param>
        /// <returns>Новый экземпляр поверхности того же типа.</returns>
        protected override SurfaceData<TOklabColor> CreateSameType(int width, int height)
        {
            return new SurfaceOklabColor(width, height);
        }
        #endregion

        #region System methods
        /// <summary>
        /// Создает полную копию цветовой поверхности.
        /// </summary>
        /// <returns>Полная копия цветовой поверхности.</returns>
        public new SurfaceOklabColor Clone() => new(this);
        #endregion
    }
    /**@}*/
}
