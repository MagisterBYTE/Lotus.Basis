#if UNITY_2017_1_OR_NEWER
using System;
using System.Collections.Generic;

using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Lotus.Core
{
    /** \addtogroup CoreUnityResource
    *@{*/
      /// <summary>
    /// Статический класс, реализующий дополнительные методы, константные данные и интеграцию с <see cref="SurfaceColor"/> при работе с двухмерными текстурами
    /// </summary>
    public static class XTexture2D
    {
        #region Fields
        private static Texture2D _transparent;
        private static Texture2D _whiteAlpha25;
        private static Texture2D _whiteAlpha50;
        private static Texture2D _whiteAlpha75;
        private static Texture2D _white3x3Alpha10;
        private static Texture2D _white3x3Alpha25;
        private static Texture2D _blackAlpha25;
        private static Texture2D _blackAlpha50;
        private static Texture2D _blackAlpha75;
        private static Texture2D _checkerboard;

        private static readonly Dictionary<(Color32 color, FilterMode filter), Texture2D> _solidColorsCache = new();
        #endregion

        #region Properties
        /// <summary>
        /// Встроенная белая текстура Unity
        /// </summary>
        public static Texture2D White => Texture2D.whiteTexture;

        /// <summary>
        /// Встроенная чёрная текстура Unity
        /// </summary>
        public static Texture2D Black => Texture2D.blackTexture;

        /// <summary>
        /// Встроенная серая текстура Unity
        /// </summary>
        public static Texture2D Gray => Texture2D.grayTexture;

        /// <summary>
        /// Полностью прозрачная текстура 1x1
        /// </summary>
        public static Texture2D Transparent => _transparent ??= CreateProtectedSolid(1, 1, Color.clear, "XTexture2D_Transparent");

        /// <summary>
        /// Белая текстура с прозрачностью 25%
        /// </summary>
        public static Texture2D WhiteAlpha25 => _whiteAlpha25 ??= CreateProtectedSolid(1, 1, new Color(1f, 1f, 1f, 0.25f), "XTexture2D_WhiteAlpha25");

        /// <summary>
        /// Белая текстура с прозрачностью 50%
        /// </summary>
        public static Texture2D WhiteAlpha50 => _whiteAlpha50 ??= CreateProtectedSolid(1, 1, new Color(1f, 1f, 1f, 0.5f), "XTexture2D_WhiteAlpha50");

        /// <summary>
        /// Белая текстура с прозрачностью 75%
        /// </summary>
        public static Texture2D WhiteAlpha75 => _whiteAlpha75 ??= CreateProtectedSolid(1, 1, new Color(1f, 1f, 1f, 0.75f), "XTexture2D_WhiteAlpha75");

        /// <summary>
        /// Белая текстура размером 3x3 с прозрачностью на краях 10%
        /// </summary>
        /// <remarks>
        /// Заполнение текстуры (степень прозрачности):
        /// (0.1) (0.1) (0.1)
        /// (1.0) (1.0) (1.0)
        /// (0.1) (0.1) (0.1)
        /// </remarks>
        public static Texture2D White3x3Alpha10 => _white3x3Alpha10 ??= CreateWhite3x3Edge(0.1f, "XTexture2D_White3x3Alpha10");

        /// <summary>
        /// Белая текстура размером 3x3 с прозрачностью на краях 25%
        /// </summary>
        /// <remarks>
        /// Заполнение текстуры (степень прозрачности):
        /// (0.25) (0.25) (0.25)
        /// (1.0) (1.0) (1.0)
        /// (0.25) (0.25) (0.25)
        /// </remarks>
        public static Texture2D White3x3Alpha25 => _white3x3Alpha25 ??= CreateWhite3x3Edge(0.25f, "XTexture2D_White3x3Alpha25");

        /// <summary>
        /// Чёрная текстура с прозрачностью 25%
        /// </summary>
        public static Texture2D BlackAlpha25 => _blackAlpha25 ??= CreateProtectedSolid(1, 1, new Color(0f, 0f, 0f, 0.25f), "XTexture2D_BlackAlpha25");

        /// <summary>
        /// Чёрная текстура с прозрачностью 50%
        /// </summary>
        public static Texture2D BlackAlpha50 => _blackAlpha50 ??= CreateProtectedSolid(1, 1, new Color(0f, 0f, 0f, 0.5f), "XTexture2D_BlackAlpha50");

        /// <summary>
        /// Чёрная текстура с прозрачностью 75%
        /// </summary>
        public static Texture2D BlackAlpha75 => _blackAlpha75 ??= CreateProtectedSolid(1, 1, new Color(0f, 0f, 0f, 0.75f), "XTexture2D_BlackAlpha75");

        /// <summary>
        /// Стандартная шахматная текстура 16x16 для подложки прозрачных изображений в IMGUI и инспекторах
        /// </summary>
        public static Texture2D Checkerboard
        {
            get
            {
                if (_checkerboard == null)
                {
                    _checkerboard = CreateCheckerboard(16, 16, 4);
                    _checkerboard.name = "XTexture2D_Checkerboard";
                    _checkerboard.hideFlags = HideFlags.HideAndDontSave;
                }

                return _checkerboard;
            }
        }
        #endregion

        #region Initialization & Reset
#if UNITY_EDITOR
        [InitializeOnLoadMethod]
#endif
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            DestroyTextureSafe(ref _transparent);
            DestroyTextureSafe(ref _whiteAlpha25);
            DestroyTextureSafe(ref _whiteAlpha50);
            DestroyTextureSafe(ref _whiteAlpha75);
            DestroyTextureSafe(ref _white3x3Alpha10);
            DestroyTextureSafe(ref _white3x3Alpha25);
            DestroyTextureSafe(ref _blackAlpha25);
            DestroyTextureSafe(ref _blackAlpha50);
            DestroyTextureSafe(ref _blackAlpha75);
            DestroyTextureSafe(ref _checkerboard);

            foreach (var texture in _solidColorsCache.Values)
            {
                if (texture != null)
                {
                    UnityEngine.Object.DestroyImmediate(texture);
                }
            }

            _solidColorsCache.Clear();
        }
        #endregion

        #region SurfaceColor Integration
        /// <summary>
        /// Обновляет существующую <see cref="Texture2D"/> данными из <see cref="SurfaceColor"/> без промежуточных аллокаций.
        /// Если размеры или формат не совпадают — автоматически переинициализирует текстуру в формат RGBA32
        /// </summary>
        /// <param name="texture">Целевая текстура Unity</param>
        /// <param name="surface">Источник пиксельных данных</param>
        /// <param name="updateMipmaps">Обновлять ли мип-уровни</param>
        /// <param name="makeNoLongerReadable">Освободить системную память после загрузки в GPU</param>
        public static void UpdateFromSurface(
            this Texture2D texture,
            SurfaceColor surface,
            bool updateMipmaps = false,
            bool makeNoLongerReadable = false)
        {
            ArgumentNullException.ThrowIfNull(texture);
            ArgumentNullException.ThrowIfNull(surface);

            if (texture.width != surface.Width ||
                texture.height != surface.Height ||
                texture.format != TextureFormat.RGBA32)
            {
                texture.Reinitialize(surface.Width, surface.Height, TextureFormat.RGBA32, texture.mipmapCount > 1);
            }

            var rawBytes = surface.AsByteSpanRGBA();
            var nativeBuffer = texture.GetRawTextureData<byte>();

            if (nativeBuffer.Length >= rawBytes.Length)
            {
                rawBytes.CopyTo(nativeBuffer.AsSpan()[..rawBytes.Length]);
            }
            else
            {
                texture.SetPixels32(surface.ToColor32Array());
            }

            texture.Apply(updateMipmaps, makeNoLongerReadable);
        }

        /// <summary>
        /// Создаёт новую <see cref="Texture2D"/> (RGBA32) из <see cref="SurfaceColor"/> без лишних аллокаций
        /// </summary>
        /// <param name="surface">Источник пиксельных данных</param>
        /// <param name="mipChain">Создавать ли мип-уровни</param>
        /// <param name="linear">Использовать ли линейное цветовое пространство (важно для карт высот, нормалей и splat-карт)</param>
        /// <param name="filterMode">Режим фильтрации текстуры</param>
        /// <param name="wrapMode">Режим повторения краёв</param>
        /// <returns>Новая текстура Unity</returns>
        public static Texture2D CreateFromSurface(
            SurfaceColor surface,
            bool mipChain = false,
            bool linear = false,
            FilterMode filterMode = FilterMode.Point,
            TextureWrapMode wrapMode = TextureWrapMode.Clamp)
        {
            ArgumentNullException.ThrowIfNull(surface);

            var texture = new Texture2D(surface.Width, surface.Height, TextureFormat.RGBA32, mipChain, linear)
            {
                filterMode = filterMode,
                wrapMode = wrapMode
            };

            texture.UpdateFromSurface(surface, updateMipmaps: mipChain, makeNoLongerReadable: false);
            return texture;
        }

        /// <summary>
        /// Копирует пиксели из <see cref="Texture2D"/> в существующий экземпляр <see cref="SurfaceColor"/> без создания нового объекта
        /// </summary>
        /// <param name="texture">Исходная текстура (должна быть читаемой, либо будет использована временная GPU-копия)</param>
        /// <param name="destination">Целевая поверхность данных</param>
        public static void CopyToSurface(this Texture2D texture, SurfaceColor destination)
        {
            ArgumentNullException.ThrowIfNull(texture);
            ArgumentNullException.ThrowIfNull(destination);

            if (texture.isReadable)
            {
                if (texture.format == TextureFormat.RGBA32)
                {
                    var rawData = texture.GetRawTextureData<byte>();
                    destination.SetFromBytesRGBA(rawData.AsReadOnlySpan(), texture.width, texture.height);
                }
                else
                {
                    destination.SetFromData(texture);
                }

                return;
            }

            var readableCopy = texture.ToReadableCopy();
            try
            {
                var rawData = readableCopy.GetRawTextureData<byte>();
                destination.SetFromBytesRGBA(rawData.AsReadOnlySpan(), readableCopy.width, readableCopy.height);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(readableCopy);
            }
        }
        #endregion

        #region Factory & Utility methods
        /// <summary>
        /// Получение кэшированной одноцветной текстуры 1x1 (защищена от выгрузки при смене сцены, безопасна для OnGUI)
        /// </summary>
        /// <param name="color">Цвет текстуры</param>
        /// <param name="filterMode">Режим фильтрации</param>
        /// <returns>Кэшированная текстура 1x1</returns>
        public static Texture2D GetSolidColor(Color color, FilterMode filterMode = FilterMode.Point)
        {
            Color32 keyColor = color;
            var key = (keyColor, filterMode);

            if (_solidColorsCache.TryGetValue(key, out var cached) && cached != null)
            {
                return cached;
            }

            var textureName = $"SolidTex_{keyColor.r:X2}{keyColor.g:X2}{keyColor.b:X2}{keyColor.a:X2}";
            var texture = CreateProtectedSolid(1, 1, color, textureName, filterMode);
            _solidColorsCache[key] = texture;
            return texture;
        }

        /// <summary>
        /// Создаёт новую одноцветную текстуру заданного размера
        /// </summary>
        /// <param name="width">Ширина текстуры</param>
        /// <param name="height">Высота текстуры</param>
        /// <param name="color">Цвет заполнения</param>
        /// <param name="filterMode">Режим фильтрации</param>
        /// <param name="makeNoLongerReadable">Освободить системную память после загрузки в GPU</param>
        /// <returns>Новая одноцветная текстура</returns>
        public static Texture2D CreateSolid(
            int width,
            int height,
            Color color,
            FilterMode filterMode = FilterMode.Point,
            bool makeNoLongerReadable = false)
        {
            width = Math.Max(1, width);
            height = Math.Max(1, height);

            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                filterMode = filterMode,
                wrapMode = TextureWrapMode.Clamp
            };

            var count = width * height;
            var pixels = new Color32[count];
            Color32 fill = color;
            for (var i = 0; i < count; i++)
            {
                pixels[i] = fill;
            }

            texture.SetPixels32(pixels);
            texture.Apply(false, makeNoLongerReadable);
            return texture;
        }

        /// <summary>
        /// Создаёт процедурную шахматную текстуру (для фона превью прозрачности)
        /// </summary>
        /// <param name="width">Ширина текстуры</param>
        /// <param name="height">Высота текстуры</param>
        /// <param name="cellSize">Размер одной клетки в пикселях</param>
        /// <param name="colorA">Первый цвет клетки (по умолчанию светло-серый)</param>
        /// <param name="colorB">Второй цвет клетки (по умолчанию тёмно-серый)</param>
        /// <returns>Шахматная текстура</returns>
        public static Texture2D CreateCheckerboard(
            int width = 16,
            int height = 16,
            int cellSize = 4,
            Color? colorA = null,
            Color? colorB = null)
        {
            width = Math.Max(2, width);
            height = Math.Max(2, height);
            cellSize = Math.Max(1, cellSize);

            Color32 c1 = colorA ?? new Color32(190, 190, 190, 255);
            Color32 c2 = colorB ?? new Color32(128, 128, 128, 255);

            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Repeat
            };

            var pixels = new Color32[width * height];
            for (var y = 0; y < height; y++)
            {
                var rowOdd = (y / cellSize) & 1;
                for (var x = 0; x < width; x++)
                {
                    var colOdd = (x / cellSize) & 1;
                    pixels[y * width + x] = (rowOdd ^ colOdd) == 0 ? c1 : c2;
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply(false, false);
            return texture;
        }

        /// <summary>
        /// Создаёт горизонтальный градиент от левого цвета к правому
        /// </summary>
        /// <param name="width">Ширина текстуры</param>
        /// <param name="leftColor">Цвет слева</param>
        /// <param name="rightColor">Цвет справа</param>
        /// <returns>Текстура градиента (width x 1)</returns>
        public static Texture2D CreateHorizontalGradient(int width, Color leftColor, Color rightColor)
        {
            width = Math.Max(2, width);
            var texture = new Texture2D(width, 1, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            var pixels = new Color[width];
            var inv = 1f / (width - 1);
            for (var x = 0; x < width; x++)
            {
                pixels[x] = Color.Lerp(leftColor, rightColor, x * inv);
            }

            texture.SetPixels(pixels);
            texture.Apply(false, false);
            return texture;
        }

        /// <summary>
        /// Создаёт вертикальный градиент от нижнего цвета к верхнему
        /// </summary>
        /// <param name="height">Высота текстуры</param>
        /// <param name="bottomColor">Цвет снизу</param>
        /// <param name="topColor">Цвет сверху</param>
        /// <returns>Текстура градиента (1 x height)</returns>
        public static Texture2D CreateVerticalGradient(int height, Color bottomColor, Color topColor)
        {
            height = Math.Max(2, height);
            var texture = new Texture2D(1, height, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            var pixels = new Color[height];
            var inv = 1f / (height - 1);
            for (var y = 0; y < height; y++)
            {
                pixels[y] = Color.Lerp(bottomColor, topColor, y * inv);
            }

            texture.SetPixels(pixels);
            texture.Apply(false, false);
            return texture;
        }

        /// <summary>
        /// Создаёт читаемую копию (RGBA32) из любой текстуры (включая сжатые и с выключенным Read/Write) через GPU Blit
        /// </summary>
        /// <param name="source">Исходная текстура</param>
        /// <param name="linear">Линейное цветовое пространство</param>
        /// <returns>Читаемая копия текстуры (не забудьте уничтожить через Destroy/DestroyImmediate после использования)</returns>
        public static Texture2D ToReadableCopy(this Texture2D source, bool linear = false)
        {
            ArgumentNullException.ThrowIfNull(source);

            var readWrite = linear ? RenderTextureReadWrite.Linear : RenderTextureReadWrite.sRGB;
            var rt = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.ARGB32, readWrite);
            var previousActive = RenderTexture.active;

            try
            {
                Graphics.Blit(source, rt);
                RenderTexture.active = rt;

                var copy = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false, linear)
                {
                    name = source.name + "_ReadableCopy",
                    filterMode = source.filterMode,
                    wrapMode = source.wrapMode
                };

                copy.ReadPixels(new Rect(0, 0, source.width, source.height), 0, 0);
                copy.Apply(false, false);
                return copy;
            }
            finally
            {
                RenderTexture.active = previousActive;
                RenderTexture.ReleaseTemporary(rt);
            }
        }
        #endregion

        #region Private methods
        /// <summary>
        /// Создаёт защищённую одноцветную текстуру (защищена от выгрузки при смене сцены, безопасна для OnGUI)
        /// </summary>
        /// <param name="width">Ширина текстуры</param>
        /// <param name="height">Высота текстуры</param>
        /// <param name="color">Цвет текстуры</param>
        /// <param name="name">Имя текстуры</param>
        /// <param name="filterMode">Режим фильтрации</param>
        /// <returns>Защищённая одноцветная текстура</returns>
        private static Texture2D CreateProtectedSolid(
            int width,
            int height,
            Color color,
            string name,
            FilterMode filterMode = FilterMode.Point)
        {
            var texture = CreateSolid(width, height, color, filterMode, makeNoLongerReadable: true);
            texture.name = name;
            texture.hideFlags = HideFlags.HideAndDontSave;
            return texture;
        }

        /// <summary>
        /// Создаёт текстуру 3x3 с прозрачностью на краях
        /// </summary>
        /// <param name="edgeOpacity">Прозрачность на краях</param>
        /// <param name="name">Имя текстуры</param>
        /// <returns>Текстура 3x3 с прозрачностью на краях</returns>
        private static Texture2D CreateWhite3x3Edge(float edgeOpacity, string name)
        {
            var texture = new Texture2D(3, 3, TextureFormat.RGBA32, false)
            {
                name = name,
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };

            var edge = new Color(1f, 1f, 1f, edgeOpacity);
            for (var x = 0; x < 3; x++)
            {
                texture.SetPixel(x, 0, edge);
                texture.SetPixel(x, 1, Color.white);
                texture.SetPixel(x, 2, edge);
            }

            texture.Apply(false, true);
            return texture;
        }

        /// <summary>
        /// Уничтожает текстуру безопасно, не вызывая ошибок при null
        /// </summary>
        /// <param name="texture">Текстура для уничтожения</param>
        private static void DestroyTextureSafe(ref Texture2D texture)
        {
            if (texture != null)
            {
                UnityEngine.Object.DestroyImmediate(texture);
                texture = null;
            }
        }
        #endregion
    }
    /**@}*/
}
#endif
