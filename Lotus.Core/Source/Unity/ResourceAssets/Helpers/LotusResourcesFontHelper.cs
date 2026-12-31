#if UNITY_2017_1_OR_NEWER
using System;

using UnityEngine;
using System.Collections.Generic;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Lotus.Core
{
    /** \addtogroup CoreUnityResource
    *@{*/
    /// <summary>
    /// Статический класс, реализующий дополнительные методы и константные данные при работе со шрифтами и IMGUI
    /// </summary>
    public static class XFont
    {
        #region Constants
        /// <summary>
        /// Имя стандартного шрифта (Unity 2019.3+ / Unity 6 / Unity 7)
        /// </summary>
        public const string DEFAULT_NAME = "LegacyRuntime";

        /// <summary>
        /// Путь для загрузки стандартного шрифта (замена устаревшего Arial.ttf)
        /// </summary>
        public const string DEFAULT_PATH = "LegacyRuntime.ttf";

        /// <summary>
        /// Размер шрифта по умолчанию для расчётов IMGUI
        /// </summary>
        public const int DEFAULT_SIZE = 12;

        /// <summary>
        /// Список предпочитаемых системных моноширинных шрифтов по приоритету
        /// </summary>
        public static readonly string[] MonospaceFontCandidates =
        {
            "JetBrains Mono",
            "Consolas",
            "Cascadia Mono",
            "Menlo",
            "Monaco",
            "DejaVu Sans Mono",
            "Liberation Mono",
            "Courier New"
        };
        #endregion

        #region Fields
        private static Font _default;
        private static bool _defaultLoadAttempted;

        private static Font _monospace;
        private static bool _monospaceLoadAttempted;

        private static readonly Dictionary<(string name, int size), Font> _osFontsCache = new();
        private static GUIStyle _measureStyle;
        private static GUIContent _measureContent;
        #endregion

        #region Properties
        /// <summary>
        /// Стандартный встроенный шрифт Unity
        /// </summary>
        public static Font Default
        {
            get
            {
                if (_default == null && !_defaultLoadAttempted)
                {
                    LoadDefault();
                }

                return _default;
            }
        }

        /// <summary>
        /// Моноширинный шрифт (для консолей, логов, счётчиков FPS и таблиц в IMGUI).
        /// При отсутствии системных моноширинных шрифтов возвращает <see cref="Default"/>
        /// </summary>
        public static Font Monospace
        {
            get
            {
                if (_monospace == null && !_monospaceLoadAttempted)
                {
                    LoadMonospace();
                }

                return _monospace != null ? _monospace : Default;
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
            _defaultLoadAttempted = false;

            _monospace = null;
            _monospaceLoadAttempted = false;

            foreach (var font in _osFontsCache.Values)
            {
                if (font != null)
                {
                    UnityEngine.Object.DestroyImmediate(font);
                }
            }

            _osFontsCache.Clear();
            _measureStyle = null;
            _measureContent = null;
        }

        /// <summary>
        /// Загрузка стандартного встроенного шрифта
        /// </summary>
        internal static void LoadDefault()
        {
            _defaultLoadAttempted = true;
            _default = Resources.GetBuiltinResource<Font>(DEFAULT_PATH);
        }

        /// <summary>
        /// Загрузка системного моноширинного шрифта
        /// </summary>
        internal static void LoadMonospace(int size = DEFAULT_SIZE)
        {
            _monospaceLoadAttempted = true;
            _monospace = CreateOSFontInternal(MonospaceFontCandidates, size);
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Получение кэшированного системного шрифта ОС по имени
        /// </summary>
        /// <param name="fontName">Имя шрифта в системе</param>
        /// <param name="size">Размер шрифта</param>
        /// <returns>Шрифт ОС или <see cref="Default"/>, если шрифт не найден</returns>
        public static Font GetOSFont(string fontName, int size = DEFAULT_SIZE)
        {
            if (string.IsNullOrEmpty(fontName))
            {
                return Default;
            }

            size = Math.Max(1, size);
            var key = (fontName, size);

            if (_osFontsCache.TryGetValue(key, out var cached) && cached != null)
            {
                return cached;
            }

            var font = CreateOSFontInternal(new[] { fontName }, size);
            if (font != null)
            {
                _osFontsCache[key] = font;
                return font;
            }

            return Default;
        }

        /// <summary>
        /// Получение кэшированного системного шрифта ОС из списка кандидатов (первый доступный)
        /// </summary>
        /// <param name="fontNames">Массив имён шрифтов по приоритету</param>
        /// <param name="size">Размер шрифта</param>
        /// <returns>Первый найденный шрифт ОС или <see cref="Default"/></returns>
        public static Font GetOSFont(string[] fontNames, int size = DEFAULT_SIZE)
        {
            if (fontNames == null || fontNames.Length == 0)
            {
                return Default;
            }

            size = Math.Max(1, size);
            var compositeKey = string.Join("|", fontNames);
            var key = (compositeKey, size);

            if (_osFontsCache.TryGetValue(key, out var cached) && cached != null)
            {
                return cached;
            }

            var font = CreateOSFontInternal(fontNames, size);
            if (font != null)
            {
                _osFontsCache[key] = font;
                return font;
            }

            return Default;
        }

        /// <summary>
        /// Предварительный прогрев глифов в текстуре динамического шрифта (устраняет мерцание при первом рендере)
        /// </summary>
        /// <param name="font">Целевой шрифт (если null — используется <see cref="Default"/>)</param>
        /// <param name="characters">Строка символов для предзагрузки</param>
        /// <param name="size">Размер шрифта</param>
        /// <param name="style">Начертание шрифта</param>
        public static void PrewarmCharacters(Font font, string characters, int size = DEFAULT_SIZE, FontStyle style = FontStyle.Normal)
        {
            var targetFont = font != null ? font : Default;
            if (targetFont == null || string.IsNullOrEmpty(characters))
            {
                return;
            }

            targetFont.RequestCharactersInTexture(characters, Math.Max(1, size), style);
        }
        #endregion

        #region IMGUI Measurement methods
        /// <summary>
        /// Расчёт размеров текста (ширины и высоты) в пикселях для IMGUI без создания нового GUIStyle
        /// </summary>
        /// <param name="text">Измеряемый текст</param>
        /// <param name="font">Шрифт (если null — используется <see cref="Default"/>)</param>
        /// <param name="fontSize">Размер шрифта (если 0 — используется размер по умолчанию)</param>
        /// <param name="style">Начертание шрифта</param>
        /// <returns>Габариты текста в пикселях</returns>
        public static Vector2 CalcSize(string text, Font font = null, int fontSize = 0, FontStyle style = FontStyle.Normal)
        {
            if (string.IsNullOrEmpty(text))
            {
                return Vector2.zero;
            }

            var measureStyle = PrepareMeasureStyle(font, fontSize, style, wordWrap: false);
            _measureContent.text = text;
            return measureStyle.CalcSize(_measureContent);
        }

        /// <summary>
        /// Расчёт ширины однострочного текста в пикселях для IMGUI
        /// </summary>
        /// <param name="text">Измеряемый текст</param>
        /// <param name="font">Шрифт (если null — используется <see cref="Default"/>)</param>
        /// <param name="fontSize">Размер шрифта (если 0 — используется размер по умолчанию)</param>
        /// <param name="style">Начертание шрифта</param>
        /// <returns>Ширина текста в пикселях</returns>
        public static float CalcWidth(string text, Font font = null, int fontSize = 0, FontStyle style = FontStyle.Normal)
        {
            return CalcSize(text, font, fontSize, style).x;
        }

        /// <summary>
        /// Расчёт высоты многострочного текста с переносом слов при заданной ширине контейнера в IMGUI
        /// </summary>
        /// <param name="text">Измеряемый текст</param>
        /// <param name="width">Максимальная ширина области в пикселях</param>
        /// <param name="font">Шрифт (если null — используется <see cref="Default"/>)</param>
        /// <param name="fontSize">Размер шрифта (если 0 — используется размер по умолчанию)</param>
        /// <param name="style">Начертание шрифта</param>
        /// <returns>Высота блока текста в пикселях</returns>
        public static float CalcHeight(string text, float width, Font font = null, int fontSize = 0, FontStyle style = FontStyle.Normal)
        {
            if (string.IsNullOrEmpty(text) || width <= 0f)
            {
                return 0f;
            }

            var measureStyle = PrepareMeasureStyle(font, fontSize, style, wordWrap: true);
            _measureContent.text = text;
            return measureStyle.CalcHeight(_measureContent, width);
        }
        #endregion

        #region Private methods
        /// <summary>
        /// Создание системного шрифта из списка кандидатов
        /// </summary>
        /// <param name="candidates">Массив имён шрифтов по приоритету</param>
        /// <param name="size">Размер шрифта</param>
        /// <returns>Созданный шрифт или null</returns>
        private static Font CreateOSFontInternal(string[] candidates, int size)
        {
            try
            {
                var installedFonts = Font.GetOSInstalledFontNames();
                if (installedFonts == null || installedFonts.Length == 0)
                {
                    return null;
                }

                for (var i = 0; i < candidates.Length; i++)
                {
                    var candidate = candidates[i];
                    if (string.IsNullOrEmpty(candidate))
                    {
                        continue;
                    }

                    for (var j = 0; j < installedFonts.Length; j++)
                    {
                        if (string.Equals(installedFonts[j], candidate, StringComparison.OrdinalIgnoreCase))
                        {
                            return Font.CreateDynamicFontFromOSFont(installedFonts[j], size);
                        }
                    }
                }
            }
            catch (Exception)
            {
                // На некоторых платформах (например, WebGL или headless) доступ к шрифтам ОС не поддерживается
            }

            return null;
        }

        /// <summary>
        /// Подготовка стиля для измерения размеров текста
        /// </summary>
        /// <param name="font">Шрифт</param>
        /// <param name="fontSize">Размер шрифта</param>
        /// <param name="style">Начертание шрифта</param>
        /// <param name="wordWrap">Статус переноса слов</param>
        /// <returns>Подготовленный стиль</returns>
        private static GUIStyle PrepareMeasureStyle(Font font, int fontSize, FontStyle style, bool wordWrap)
        {
            _measureStyle ??= new GUIStyle(GUIStyle.none)
            {
                richText = false
            };

            _measureContent ??= new GUIContent();

            _measureStyle.font = font != null ? font : Default;
            _measureStyle.fontSize = fontSize > 0 ? fontSize : DEFAULT_SIZE;
            _measureStyle.fontStyle = style;
            _measureStyle.wordWrap = wordWrap;

            return _measureStyle;
        }
        #endregion
    }
    /**@}*/
}
#endif
