#if UNITY_2017_1_OR_NEWER
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Tilemaps;


#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Lotus.Core
{
    /** \addtogroup CoreUnityResource
    *@{*/
    /// <summary>
    /// Статический класс, реализующий дополнительные методы, константные данные и инструменты редактора при работе со спрайтами
    /// </summary>
    public static class XSprite
    {
        #region Constants
        /// <summary>
        /// Имя спрайта по умолчанию
        /// </summary>
        public const string DEFAULT_NAME = "UISprite";

        /// <summary>
        /// Имя фонового спрайта
        /// </summary>
        public const string BACKGROUND_NAME = "Background";

        /// <summary>
        /// Имя спрайта маски
        /// </summary>
        public const string MASK_NAME = "UIMask";

        /// <summary>
        /// Имя спрайта Knob
        /// </summary>
        public const string KNOB_NAME = "Knob";

        /// <summary>
        /// Имя спрайта Checkmark
        /// </summary>
        public const string CHECKMARK_NAME = "Checkmark";

        private static readonly Regex NaturalNumberRegex = new(@"\d+", RegexOptions.Compiled);
        #endregion

        #region Fields
        private static Sprite _default;
        private static Sprite _background;
        private static Sprite _mask;
        private static Sprite _knob;
        private static Sprite _checkmark;
        private static Sprite _whiteFallback;
        private static Texture2D _whiteFallbackTexture;
        private static bool _defaultLoadAttempted;
        #endregion

        #region Properties
        /// <summary>
        /// Спрайт по умолчанию (при отсутствии встроенных UI-спрайтов возвращает программный белый спрайт)
        /// </summary>
        public static Sprite Default
        {
            get
            {
                if (_default == null && !_defaultLoadAttempted)
                {
                    LoadDefault();
                }

                return _default != null ? _default : White;
            }
        }

        /// <summary>
        /// Спрайт фонового изображения
        /// </summary>
        public static Sprite Background
        {
            get
            {
                if (_background == null && !_defaultLoadAttempted)
                {
                    LoadDefault();
                }

                return _background;
            }
        }

        /// <summary>
        /// Спрайт маски
        /// </summary>
        public static Sprite Mask
        {
            get
            {
                if (_mask == null && !_defaultLoadAttempted)
                {
                    LoadDefault();
                }

                return _mask;
            }
        }

        /// <summary>
        /// Спрайт Knob
        /// </summary>
        public static Sprite Knob
        {
            get
            {
                if (_knob == null && !_defaultLoadAttempted)
                {
                    LoadDefault();
                }

                return _knob;
            }
        }

        /// <summary>
        /// Спрайт Checkmark
        /// </summary>
        public static Sprite Checkmark
        {
            get
            {
                if (_checkmark == null && !_defaultLoadAttempted)
                {
                    LoadDefault();
                }

                return _checkmark;
            }
        }

        /// <summary>
        /// Гарантированный программный белый спрайт 4x4 (не зависит от наличия пакета uGUI и не выгружается при смене сцены)
        /// </summary>
        public static Sprite White
        {
            get
            {
                if (_whiteFallback == null)
                {
                    CreateWhiteFallback();
                }

                return _whiteFallback;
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
            _default = null;
            _background = null;
            _mask = null;
            _knob = null;
            _checkmark = null;
            _defaultLoadAttempted = false;

            if (_whiteFallback != null)
            {
                UnityEngine.Object.DestroyImmediate(_whiteFallback);
                _whiteFallback = null;
            }

            if (_whiteFallbackTexture != null)
            {
                UnityEngine.Object.DestroyImmediate(_whiteFallbackTexture);
                _whiteFallbackTexture = null;
            }
        }

        /// <summary>
        /// Загрузка встроенных спрайтов по умолчанию
        /// </summary>
        internal static void LoadDefault()
        {
            _defaultLoadAttempted = true;

            var sprites = Resources.FindObjectsOfTypeAll<Sprite>();
            for (var i = 0; i < sprites.Length; i++)
            {
                var sprite = sprites[i];
                if (sprite == null)
                {
                    continue;
                }

                if (_default == null && string.Equals(sprite.name, DEFAULT_NAME, StringComparison.Ordinal))
                {
                    _default = sprite;
                }
                else if (_background == null && string.Equals(sprite.name, BACKGROUND_NAME, StringComparison.Ordinal))
                {
                    _background = sprite;
                }
                else if (_mask == null && string.Equals(sprite.name, MASK_NAME, StringComparison.Ordinal))
                {
                    _mask = sprite;
                }
                else if (_knob == null && string.Equals(sprite.name, KNOB_NAME, StringComparison.Ordinal))
                {
                    _knob = sprite;
                }
                else if (_checkmark == null && string.Equals(sprite.name, CHECKMARK_NAME, StringComparison.Ordinal))
                {
                    _checkmark = sprite;
                }
            }

#if UNITY_EDITOR
            _default ??= AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            _background ??= AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");
            _mask ??= AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UIMask.psd");
            _knob ??= AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
            _checkmark ??= AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Checkmark.psd");
#endif
        }

        private static void CreateWhiteFallback()
        {
            _whiteFallbackTexture = new Texture2D(4, 4, TextureFormat.RGBA32, false)
            {
                name = "XSprite_WhiteFallbackTex",
                hideFlags = HideFlags.HideAndDontSave
            };

            var pixels = new Color[16];
            for (var i = 0; i < pixels.Length; i++)
            {
                pixels[i] = Color.white;
            }

            _whiteFallbackTexture.SetPixels(pixels);
            _whiteFallbackTexture.Apply();

            _whiteFallback = Sprite.Create(
                _whiteFallbackTexture,
                new Rect(0f, 0f, 4f, 4f),
                new Vector2(0.5f, 0.5f),
                100f);

            _whiteFallback.name = "XSprite_WhiteFallback";
            _whiteFallback.hideFlags = HideFlags.HideAndDontSave;
        }
        #endregion

        #region Search & Runtime methods
        /// <summary>
        /// Поиск ресурса спрайта по точному имени
        /// </summary>
        /// <param name="name">Имя спрайта</param>
        /// <returns>Найденный ресурс спрайта или null</returns>
        public static Sprite Find(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return null;
            }

            var sprites = Resources.FindObjectsOfTypeAll<Sprite>();
            for (var i = 0; i < sprites.Length; i++)
            {
                if (sprites[i] != null && string.Equals(sprites[i].name, name, StringComparison.Ordinal))
                {
                    return sprites[i];
                }
            }

#if UNITY_EDITOR
            return FindInAssetDatabase(name, exactMatch: true, StringComparison.Ordinal);
#else
            return null;
#endif
        }

        /// <summary>
        /// Поиск ресурса спрайта по вхождению имени
        /// </summary>
        /// <param name="name">Часть имени спрайта</param>
        /// <param name="comparison">Режим сравнения строк</param>
        /// <returns>Найденный ресурс спрайта или null</returns>
        public static Sprite FindMatch(string name, StringComparison comparison = StringComparison.OrdinalIgnoreCase)
        {
            if (string.IsNullOrEmpty(name))
            {
                return null;
            }

            var sprites = Resources.FindObjectsOfTypeAll<Sprite>();
            for (var i = 0; i < sprites.Length; i++)
            {
                if (sprites[i] != null && sprites[i].name.Contains(name, comparison))
                {
                    return sprites[i];
                }
            }

#if UNITY_EDITOR
            return FindInAssetDatabase(name, exactMatch: false, comparison);
#else
            return null;
#endif
        }

        /// <summary>
        /// Создание рантайм-спрайта из текстуры
        /// </summary>
        /// <param name="texture">Исходная текстура</param>
        /// <param name="pivot">Опорная точка (по умолчанию центр 0.5, 0.5)</param>
        /// <param name="pixelsPerUnit">Количество пикселей на единицу мира</param>
        /// <returns>Созданный спрайт или null</returns>
        public static Sprite CreateFromTexture(Texture2D texture, Vector2? pivot = null, float pixelsPerUnit = 100f)
        {
            if (texture == null)
            {
                return null;
            }

            var actualPivot = pivot ?? new Vector2(0.5f, 0.5f);
            var sprite = Sprite.Create(
                texture,
                new Rect(0f, 0f, texture.width, texture.height),
                actualPivot,
                Mathf.Max(0.01f, pixelsPerUnit));

            sprite.name = texture.name;
            return sprite;
        }

        /// <summary>
        /// Натуральная сортировка коллекции спрайтов по имени (например: frame_2 перед frame_10)
        /// </summary>
        /// <param name="sprites">Коллекция спрайтов</param>
        /// <returns>Отсортированный массив спрайтов</returns>
        public static Sprite[] SortByNaturalName(IEnumerable<Sprite> sprites)
        {
            if (sprites == null)
            {
                return Array.Empty<Sprite>();
            }

            return sprites
                .Where(s => s != null)
                .OrderBy(s => NaturalNumberRegex.Replace(s.name, m => m.Value.PadLeft(6, '0')), StringComparer.OrdinalIgnoreCase)
                .ToArray();
        }
        #endregion

#if UNITY_EDITOR
        #region Editor Asset & Slicing methods
        /// <summary>
        /// Получение всех нарезанных спрайтов из текстуры-ассета в проекте
        /// </summary>
        /// <param name="sourceTexture">Исходная текстура</param>
        /// <param name="naturalSort">Сортировать кадры в натуральном порядке имён</param>
        /// <returns>Массив спрайтов внутри текстуры</returns>
        public static Sprite[] GetSpritesFromTexture(Texture2D sourceTexture, bool naturalSort = true)
        {
            if (sourceTexture == null)
            {
                return Array.Empty<Sprite>();
            }

            var texPath = AssetDatabase.GetAssetPath(sourceTexture);
            if (string.IsNullOrEmpty(texPath))
            {
                return Array.Empty<Sprite>();
            }

            var assets = AssetDatabase.LoadAllAssetsAtPath(texPath);
            var sprites = assets.OfType<Sprite>();

            return naturalSort ? SortByNaturalName(sprites) : sprites.ToArray();
        }

        /// <summary>
        /// Автоматически нарезает текстуру на спрайты по сетке, полностью игнорируя пустые (прозрачные) области
        /// </summary>
        /// <param name="sourceTexture">Исходная текстура для нарезки</param>
        /// <param name="cellSize">Размер ячейки сетки в пикселях (например, 16, 32, 64)</param>
        /// <param name="alphaThreshold">Порог прозрачности пикселя (по умолчанию 0.005)</param>
        /// <returns>Количество созданных спрайтов</returns>
        public static int SliceByGridSmart(Texture2D sourceTexture, int cellSize, float alphaThreshold = 0.005f)
        {
            if (sourceTexture == null || cellSize <= 0)
            {
                return 0;
            }

            var path = AssetDatabase.GetAssetPath(sourceTexture);
            if (AssetImporter.GetAtPath(path) is not TextureImporter importer)
            {
                return 0;
            }

            var previousReadable = importer.isReadable;
            if (!previousReadable)
            {
                importer.isReadable = true;
                importer.SaveAndReimport();
            }

            var columns = sourceTexture.width / cellSize;
            var rows = sourceTexture.height / cellSize;

            var metaDataList = new List<SpriteMetaData>();
            var filename = Path.GetFileNameWithoutExtension(path);
            var spriteIndex = 0;

            for (var y = rows - 1; y >= 0; y--)
            {
                for (var x = 0; x < columns; x++)
                {
                    var pixelX = x * cellSize;
                    var pixelY = y * cellSize;

                    var blockPixels = sourceTexture.GetPixels(pixelX, pixelY, cellSize, cellSize);
                    var hasGraphics = false;
                    for (var i = 0; i < blockPixels.Length; i++)
                    {
                        if (blockPixels[i].a > alphaThreshold)
                        {
                            hasGraphics = true;
                            break;
                        }
                    }

                    if (!hasGraphics)
                    {
                        continue;
                    }

                    var meta = new SpriteMetaData
                    {
                        rect = new Rect(pixelX, pixelY, cellSize, cellSize),
                        name = $"{filename}_{spriteIndex}",
                        alignment = (int)SpriteAlignment.Center,
                        pivot = new Vector2(0.5f, 0.5f)
                    };

                    metaDataList.Add(meta);
                    spriteIndex++;
                }
            }

#pragma warning disable CS0618
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = cellSize;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.filterMode = FilterMode.Point;
            importer.mipmapEnabled = false;
            importer.spritesheet = metaDataList.ToArray();
#pragma warning restore CS0618

            if (!previousReadable)
            {
                importer.isReadable = false;
            }

            EditorUtility.SetDirty(importer);
            importer.SaveAndReimport();

            Debug.Log($"[XSprite] Текстура '{filename}' нарезана. Создано уникальных спрайтов: {spriteIndex} (пустые пропущены).");
            return spriteIndex;
        }

        /// <summary>
        /// Поворачивает и отражает нарезанные спрайты текстуры, сохраняя результат в новый PNG-файл с переносом нарезки и 9-slice границ
        /// </summary>
        /// <param name="sourceTexture">Исходная текстура (Sprite Mode: Multiple)</param>
        /// <param name="rotationAngle">Угол поворота по часовой стрелке (0, 90, 180, 270)</param>
        /// <param name="flipHorizontal">Отразить по горизонтали</param>
        /// <param name="flipVertical">Отразить по вертикали</param>
        /// <returns>Asset-путь созданного файла или null при ошибке</returns>
        public static string TransformAndSaveSprites(
            Texture2D sourceTexture,
            int rotationAngle,
            bool flipHorizontal,
            bool flipVertical)
        {
            if (sourceTexture == null)
            {
                Debug.LogWarning("[XSprite] Исходная текстура не задана.");
                return null;
            }

            var path = AssetDatabase.GetAssetPath(sourceTexture);
            if (AssetImporter.GetAtPath(path) is not TextureImporter sourceImporter)
            {
                return null;
            }

            var previousReadable = sourceImporter.isReadable;
            if (!previousReadable)
            {
                sourceImporter.isReadable = true;
                sourceImporter.SaveAndReimport();
            }

#pragma warning disable CS0618
            var sourceMetaData = sourceImporter.spritesheet;
#pragma warning restore CS0618

            if (sourceMetaData == null || sourceMetaData.Length == 0)
            {
                if (!previousReadable)
                {
                    sourceImporter.isReadable = false;
                    sourceImporter.SaveAndReimport();
                }

                Debug.LogWarning($"[XSprite] На текстуре '{sourceTexture.name}' не найдено нарезанных спрайтов (требуется Sprite Mode: Multiple).");
                return null;
            }

            var isSwapped = rotationAngle == 90 || rotationAngle == 270;
            var newWidth = isSwapped ? sourceTexture.height : sourceTexture.width;
            var newHeight = isSwapped ? sourceTexture.width : sourceTexture.height;

            var targetTexture = new Texture2D(newWidth, newHeight, TextureFormat.RGBA32, false);
            try
            {
                var clearColors = new Color[newWidth * newHeight];
                targetTexture.SetPixels(clearColors);

                var newMetaDataList = new List<SpriteMetaData>(sourceMetaData.Length);

                foreach (var oldMeta in sourceMetaData)
                {
                    var oldRect = oldMeta.rect;
                    var xMin = Mathf.RoundToInt(oldRect.x);
                    var yMin = Mathf.RoundToInt(oldRect.y);
                    var spriteW = Mathf.RoundToInt(oldRect.width);
                    var spriteH = Mathf.RoundToInt(oldRect.height);

                    var spritePixels = sourceTexture.GetPixels(xMin, yMin, spriteW, spriteH);

                    var targetSpriteW = isSwapped ? spriteH : spriteW;
                    var targetSpriteH = isSwapped ? spriteW : spriteH;
                    var transformedPixels = new Color[spritePixels.Length];

                    for (var y = 0; y < spriteH; y++)
                    {
                        for (var x = 0; x < spriteW; x++)
                        {
                            var srcIndex = y * spriteW + x;

                            var currentX = flipHorizontal ? (spriteW - 1 - x) : x;
                            var currentY = flipVertical ? (spriteH - 1 - y) : y;

                            var targetX = currentX;
                            var targetY = currentY;

                            if (rotationAngle == 90)
                            {
                                targetX = currentY;
                                targetY = spriteW - 1 - currentX;
                            }
                            else if (rotationAngle == 180)
                            {
                                targetX = spriteW - 1 - currentX;
                                targetY = spriteH - 1 - currentY;
                            }
                            else if (rotationAngle == 270)
                            {
                                targetX = spriteH - 1 - currentY;
                                targetY = currentX;
                            }

                            var destIndex = targetY * targetSpriteW + targetX;
                            transformedPixels[destIndex] = spritePixels[srcIndex];
                        }
                    }

                    var newXMin = 0;
                    var newYMin = 0;

                    if (rotationAngle == 0)
                    {
                        newXMin = flipHorizontal ? (sourceTexture.width - xMin - spriteW) : xMin;
                        newYMin = flipVertical ? (sourceTexture.height - yMin - spriteH) : yMin;
                    }
                    else if (rotationAngle == 90)
                    {
                        newXMin = yMin;
                        newYMin = sourceTexture.width - xMin - spriteW;
                    }
                    else if (rotationAngle == 180)
                    {
                        newXMin = sourceTexture.width - xMin - spriteW;
                        newYMin = sourceTexture.height - yMin - spriteH;
                    }
                    else if (rotationAngle == 270)
                    {
                        newXMin = sourceTexture.height - yMin - spriteH;
                        newYMin = xMin;
                    }

                    targetTexture.SetPixels(newXMin, newYMin, targetSpriteW, targetSpriteH, transformedPixels);

                    var newMeta = new SpriteMetaData
                    {
                        name = oldMeta.name + "_T",
                        alignment = oldMeta.alignment,
                        pivot = oldMeta.pivot,
                        border = oldMeta.border,
                        rect = new Rect(newXMin, newYMin, targetSpriteW, targetSpriteH)
                    };
                    newMetaDataList.Add(newMeta);
                }

                targetTexture.Apply();

                var bytes = targetTexture.EncodeToPNG();
                var directory = Path.GetDirectoryName(path) ?? "Assets";
                var filename = Path.GetFileNameWithoutExtension(path);
                var suffix = $"_R{rotationAngle}" + (flipHorizontal ? "_FX" : string.Empty) + (flipVertical ? "_FY" : string.Empty);
                var newPath = Path.Combine(directory, filename + suffix + ".png").Replace('\\', '/');

                File.WriteAllBytes(newPath, bytes);
                AssetDatabase.ImportAsset(newPath, ImportAssetOptions.ForceUpdate);

                if (AssetImporter.GetAtPath(newPath) is TextureImporter targetImporter)
                {
#pragma warning disable CS0618
                    targetImporter.spriteImportMode = SpriteImportMode.Multiple;
                    targetImporter.spritesheet = newMetaDataList.ToArray();
#pragma warning restore CS0618
                    targetImporter.textureCompression = TextureImporterCompression.Uncompressed;
                    targetImporter.filterMode = sourceImporter.filterMode;
                    targetImporter.spritePixelsPerUnit = sourceImporter.spritePixelsPerUnit;

                    targetImporter.SaveAndReimport();
                }

                Debug.Log($"[XSprite] Трансформированный атлас сохранён и нарезан: {newPath}");
                return newPath;
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(targetTexture);

                if (!previousReadable)
                {
                    sourceImporter.isReadable = false;
                    sourceImporter.SaveAndReimport();
                }
            }
        }

        /// <summary>
        /// Переименовывает все нарезанные спрайты внутри исходного файла по шаблону "ИмяФайла_Индекс"
        /// </summary>
        /// <param name="sourceTexture">Исходная текстура</param>
        /// <returns>Количество переименованных спрайтов</returns>
        public static int RenameSpritesInTexture(Texture2D sourceTexture)
        {
            if (sourceTexture == null)
            {
                return 0;
            }

            var path = AssetDatabase.GetAssetPath(sourceTexture);
            if (AssetImporter.GetAtPath(path) is not TextureImporter importer)
            {
                return 0;
            }

#pragma warning disable CS0618
            var sheet = importer.spritesheet;
            if (sheet == null || sheet.Length == 0)
            {
                Debug.LogWarning($"[XSprite] На текстуре '{sourceTexture.name}' нет нарезанных спрайтов.");
                return 0;
            }

            var filename = Path.GetFileNameWithoutExtension(path);
            for (var i = 0; i < sheet.Length; i++)
            {
                sheet[i].name = $"{filename}_{i}";
            }

            importer.spritesheet = sheet;
#pragma warning restore CS0618

            EditorUtility.SetDirty(importer);
            importer.SaveAndReimport();

            Debug.Log($"[XSprite] Переименовано спрайтов: {sheet.Length} внутри файла {filename}");
            return sheet.Length;
        }
        #endregion

        #region Editor Tilemap methods
        /// <summary>
        /// Создаёт обычные ассеты Tile из всех нарезанных спрайтов текстуры
        /// </summary>
        /// <param name="sourceTexture">Исходная текстура</param>
        /// <param name="overwriteExisting">Перезаписывать ли существующие тайлы без диалогового окна</param>
        /// <returns>Количество созданных тайлов</returns>
        public static int CreateTilesFromTexture(Texture2D sourceTexture, bool overwriteExisting = false)
        {
            var sortedSprites = GetSpritesFromTexture(sourceTexture, naturalSort: true);
            if (sortedSprites.Length == 0)
            {
                Debug.LogWarning($"[XSprite] В текстуре '{sourceTexture?.name}' не найдено нарезанных спрайтов (Sprite Mode: Multiple).");
                return 0;
            }

            var texPath = AssetDatabase.GetAssetPath(sourceTexture);
            var directory = Path.GetDirectoryName(texPath) ?? "Assets";
            var createdCount = 0;

            using (new AssetDatabase.AssetEditingScope())
            {
                foreach (var sprite in sortedSprites)
                {
                    var tilePath = Path.Combine(directory, sprite.name + ".asset").Replace('\\', '/');

                    if (File.Exists(tilePath))
                    {
                        if (!overwriteExisting &&
                            !EditorUtility.DisplayDialog("Файл уже существует", $"Тайл {Path.GetFileName(tilePath)} уже есть в этой папке. Перезаписать?", "Да", "Нет"))
                        {
                            continue;
                        }

                        AssetDatabase.DeleteAsset(tilePath);
                    }

                    var simpleTile = ScriptableObject.CreateInstance<Tile>();
                    simpleTile.sprite = sprite;

                    AssetDatabase.CreateAsset(simpleTile, tilePath);
                    createdCount++;
                }
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"[XSprite] Из текстуры '{sourceTexture.name}' создано тайлов: {createdCount}");
            return createdCount;
        }

#if LOTUS_TILEMAP_EXTRAS
        /// <summary>
        /// Создаёт один общий AnimatedTile, собирая все нарезанные спрайты из списка текстур
        /// </summary>
        /// <param name="sourceTextures">Коллекция текстур с кадрами анимации</param>
        /// <param name="speed">Скорость воспроизведения (FPS)</param>
        /// <param name="overwriteExisting">Перезаписывать существующий файл без запроса</param>
        /// <returns>Созданный AnimatedTile или null</returns>
        public static AnimatedTile CreateCombinedAnimatedTile(
            IEnumerable<Texture2D> sourceTextures,
            float speed = 10f,
            bool overwriteExisting = false)
        {
            if (sourceTextures == null)
            {
                return null;
            }

            var validTextures = sourceTextures.Where(t => t != null).ToList();
            if (validTextures.Count == 0)
            {
                Debug.LogWarning("[XSprite] Список текстур пуст.");
                return null;
            }

            var collectedSprites = new List<Sprite>();
            foreach (var texture in validTextures)
            {
                collectedSprites.AddRange(GetSpritesFromTexture(texture, naturalSort: false));
            }

            var sortedSprites = SortByNaturalName(collectedSprites);
            if (sortedSprites.Length == 0)
            {
                Debug.LogWarning("[XSprite] В указанных текстурах не найдено нарезанных спрайтов.");
                return null;
            }

            var firstTexture = validTextures[0];
            var firstTexPath = AssetDatabase.GetAssetPath(firstTexture);
            var directory = Path.GetDirectoryName(firstTexPath) ?? "Assets";
            var tilePath = Path.Combine(directory, firstTexture.name + "_Anim_Tile.asset").Replace('\\', '/');

            if (File.Exists(tilePath))
            {
                if (!overwriteExisting &&
                    !EditorUtility.DisplayDialog("Файл уже существует", $"Тайл {Path.GetFileName(tilePath)} уже есть в этой папке. Перезаписать?", "Да", "Нет"))
                {
                    return null;
                }

                AssetDatabase.DeleteAsset(tilePath);
            }

            var animatedTile = ScriptableObject.CreateInstance<AnimatedTile>();
            animatedTile.m_AnimatedSprites = sortedSprites;
            animatedTile.m_MinSpeed = speed;
            animatedTile.m_MaxSpeed = speed;

            AssetDatabase.CreateAsset(animatedTile, tilePath);
            AssetDatabase.SaveAssets();

            Selection.activeObject = animatedTile;
            Debug.Log($"[XSprite] Анимированный тайл создан из {sortedSprites.Length} кадров: {tilePath}");
            return animatedTile;
        }

        /// <summary>
        /// Создаёт отдельный AnimatedTile для каждой текстуры из списка (одна текстура = одна анимация)
        /// </summary>
        /// <param name="sourceTextures">Коллекция текстур</param>
        /// <param name="speed">Скорость воспроизведения (FPS)</param>
        /// <returns>Количество созданных анимированных тайлов</returns>
        public static int CreateAnimatedTilesPerTexture(IEnumerable<Texture2D> sourceTextures, float speed = 10f)
        {
            if (sourceTextures == null)
            {
                return 0;
            }

            var validTextures = sourceTextures.Where(t => t != null).ToList();
            if (validTextures.Count == 0)
            {
                Debug.LogWarning("[XSprite] Список текстур пуст.");
                return 0;
            }

            var createdCount = 0;

            using (new AssetDatabase.AssetEditingScope())
            {
                foreach (var texture in validTextures)
                {
                    var sortedSprites = GetSpritesFromTexture(texture, naturalSort: true);
                    if (sortedSprites.Length == 0)
                    {
                        Debug.LogWarning($"[XSprite] В текстуре '{texture.name}' не найдено нарезанных спрайтов. Пропущено.");
                        continue;
                    }

                    var texPath = AssetDatabase.GetAssetPath(texture);
                    var directory = Path.GetDirectoryName(texPath) ?? "Assets";
                    var tilePath = Path.Combine(directory, texture.name + ".asset").Replace('\\', '/');

                    if (File.Exists(tilePath))
                    {
                        AssetDatabase.DeleteAsset(tilePath);
                    }

                    var animatedTile = ScriptableObject.CreateInstance<AnimatedTile>();
                    animatedTile.m_AnimatedSprites = sortedSprites;
                    animatedTile.m_MinSpeed = speed;
                    animatedTile.m_MaxSpeed = speed;

                    AssetDatabase.CreateAsset(animatedTile, tilePath);
                    createdCount++;
                }
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"[XSprite] Массовая генерация завершена! Создано анимированных тайлов: {createdCount}");
            return createdCount;
        }
#endif
        #endregion

        #region Private Editor methods
        /// <summary>
        /// Поиск спрайта в Asset Database
        /// </summary>
        /// <param name="name">Имя спрайта</param>
        /// <param name="exactMatch">Статус точного совпадения имени</param>
        /// <param name="comparison">Режим сравнения строк</param>
        /// <returns>Найденный спрайт или null</returns>
        private static Sprite FindInAssetDatabase(string name, bool exactMatch, StringComparison comparison)
        {
            var guids = AssetDatabase.FindAssets($"{name} t:Sprite");
            for (var i = 0; i < guids.Length; i++)
            {
                var path = AssetDatabase.GUIDToAssetPath(guids[i]);
                var assets = AssetDatabase.LoadAllAssetsAtPath(path);
                for (var j = 0; j < assets.Length; j++)
                {
                    if (assets[j] is not Sprite sprite)
                    {
                        continue;
                    }

                    var isMatch = exactMatch
                        ? string.Equals(sprite.name, name, comparison)
                        : sprite.name.Contains(name, comparison);

                    if (isMatch)
                    {
                        return sprite;
                    }
                }
            }

            return null;
        }
        #endregion
#endif
    }
    /**@}*/
}
#endif
