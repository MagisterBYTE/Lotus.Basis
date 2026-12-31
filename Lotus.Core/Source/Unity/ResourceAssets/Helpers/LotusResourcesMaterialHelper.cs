#if UNITY_2017_1_OR_NEWER
using System;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Rendering;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Lotus.Core
{
    /** \addtogroup CoreUnityResource
    *@{*/
    /// <summary>
    /// Статический класс, реализующий дополнительные методы и константные данные при работе с материалами
    /// </summary>
    public static class XMaterial
    {
        #region Constants
        /// <summary>
        /// Имя стандартного материала по умолчанию
        /// </summary>
        public const string DEFAULT_NAME = "Default-Material";

        /// <summary>
        /// Имя стандартного материала для рисования линий
        /// </summary>
        public const string DEFAULT_LINE_NAME = "Default-Line";

        /// <summary>
        /// Имя стандартного unlit-материала (для гизмо, GL и дебаг-отрисовки)
        /// </summary>
        public const string DEFAULT_UNLIT_NAME = "Default-Unlit";

        /// <summary>
        /// Имя обычного материала красного цвета
        /// </summary>
        public const string DIFFUSE_RED_NAME = "DiffuseRed";

        /// <summary>
        /// Имя обычного материала зелёного цвета
        /// </summary>
        public const string DIFFUSE_GREEN_NAME = "DiffuseGreen";

        /// <summary>
        /// Имя обычного материала синего цвета
        /// </summary>
        public const string DIFFUSE_BLUE_NAME = "DiffuseBlue";

        /// <summary>
        /// Имя обычного материала белого цвета
        /// </summary>
        public const string DIFFUSE_WHITE_NAME = "DiffuseWhite";

        /// <summary>
        /// Имя обычного материала чёрного цвета
        /// </summary>
        public const string DIFFUSE_BLACK_NAME = "DiffuseBlack";

        /// <summary>
        /// Имя обычного материала жёлтого цвета
        /// </summary>
        public const string DIFFUSE_YELLOW_NAME = "DiffuseYellow";

        private static readonly int BaseColorPropertyId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorPropertyId = Shader.PropertyToID("_Color");
        #endregion

        #region Fields
        private static Material _default;
        private static Material _defaultLine;
        private static Material _defaultUnlit;
        private static Material _diffuseRed;
        private static Material _diffuseGreen;
        private static Material _diffuseBlue;
        private static Material _diffuseWhite;
        private static Material _diffuseBlack;
        private static Material _diffuseYellow;

        private static readonly Dictionary<(Color32 color, bool unlit), Material> _colorMaterialsCache = new();
        #endregion

        #region Properties
        /// <summary>
        /// Материал по умолчанию
        /// </summary>
        public static Material Default
        {
            get
            {
                if (_default == null)
                {
                    EnsureDefaultMaterial();
                }

                return _default;
            }
        }

        /// <summary>
        /// Материал для рисования линий
        /// </summary>
        public static Material DefaultLine
        {
            get
            {
                if (_defaultLine == null)
                {
                    EnsureDefaultLineMaterial();
                }

                return _defaultLine;
            }
        }

        /// <summary>
        /// Базовый unlit-материал без освещения (для GL, гизмо и отладочной геометрии)
        /// </summary>
        public static Material DefaultUnlit
        {
            get
            {
                if (_defaultUnlit == null)
                {
                    EnsureDefaultUnlitMaterial();
                }

                return _defaultUnlit;
            }
        }

        /// <summary>
        /// Материал красного цвета
        /// </summary>
        public static Material DiffuseRed => _diffuseRed ??= CreateColoredMaterial(Default, DIFFUSE_RED_NAME, Color.red);

        /// <summary>
        /// Материал зелёного цвета
        /// </summary>
        public static Material DiffuseGreen => _diffuseGreen ??= CreateColoredMaterial(Default, DIFFUSE_GREEN_NAME, Color.green);

        /// <summary>
        /// Материал синего цвета
        /// </summary>
        public static Material DiffuseBlue => _diffuseBlue ??= CreateColoredMaterial(Default, DIFFUSE_BLUE_NAME, Color.blue);

        /// <summary>
        /// Материал белого цвета
        /// </summary>
        public static Material DiffuseWhite => _diffuseWhite ??= CreateColoredMaterial(Default, DIFFUSE_WHITE_NAME, Color.white);

        /// <summary>
        /// Материал чёрного цвета
        /// </summary>
        public static Material DiffuseBlack => _diffuseBlack ??= CreateColoredMaterial(Default, DIFFUSE_BLACK_NAME, Color.black);

        /// <summary>
        /// Материал жёлтого цвета
        /// </summary>
        public static Material DiffuseYellow => _diffuseYellow ??= CreateColoredMaterial(Default, DIFFUSE_YELLOW_NAME, Color.yellow);
        #endregion

        #region Initialization & Reset
#if UNITY_EDITOR
        [InitializeOnLoadMethod]
#endif
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            DestroyMaterialSafe(ref _default);
            DestroyMaterialSafe(ref _defaultLine);
            DestroyMaterialSafe(ref _defaultUnlit);
            DestroyMaterialSafe(ref _diffuseRed);
            DestroyMaterialSafe(ref _diffuseGreen);
            DestroyMaterialSafe(ref _diffuseBlue);
            DestroyMaterialSafe(ref _diffuseWhite);
            DestroyMaterialSafe(ref _diffuseBlack);
            DestroyMaterialSafe(ref _diffuseYellow);

            foreach (var material in _colorMaterialsCache.Values)
            {
                if (material != null)
                {
                    UnityEngine.Object.DestroyImmediate(material);
                }
            }

            _colorMaterialsCache.Clear();
        }

        /// <summary>
        /// Предварительная загрузка стандартных материалов по умолчанию
        /// </summary>
        internal static void LoadDefault()
        {
            EnsureDefaultMaterial();
            EnsureDefaultLineMaterial();
            EnsureDefaultUnlitMaterial();

            _ = DiffuseRed;
            _ = DiffuseGreen;
            _ = DiffuseBlue;
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Получение кэшированного одноцветного материала (без создания дубликатов в памяти)
        /// </summary>
        /// <param name="color">Цвет материала</param>
        /// <param name="unlit">Использовать unlit-шейдер без освещения (удобно для гизмо и GL)</param>
        /// <returns>Кэшированный экземпляр материала</returns>
        public static Material GetSolidColor(Color color, bool unlit = true)
        {
            Color32 keyColor = color;
            var key = (keyColor, unlit);

            if (_colorMaterialsCache.TryGetValue(key, out var cached) && cached != null)
            {
                return cached;
            }

            var template = unlit ? DefaultUnlit : Default;
            var prefix = unlit ? "SolidUnlit" : "SolidLit";
            var materialName = $"{prefix}_{keyColor.r:X2}{keyColor.g:X2}{keyColor.b:X2}{keyColor.a:X2}";

            var created = CreateColoredMaterial(template, materialName, color);
            _colorMaterialsCache[key] = created;
            return created;
        }

        /// <summary>
        /// Установка основного цвета материала с учётом URP (_BaseColor) и Built-in (_Color)
        /// </summary>
        /// <param name="material">Целевой материал</param>
        /// <param name="color">Цвет</param>
        public static void SetMaterialColor(Material material, Color color)
        {
            if (material == null)
            {
                return;
            }

            if (material.HasProperty(BaseColorPropertyId))
            {
                material.SetColor(BaseColorPropertyId, color);
            }

            if (material.HasProperty(ColorPropertyId))
            {
                material.SetColor(ColorPropertyId, color);
            }
        }
        #endregion

        #region Private methods
        /// <summary>
        /// Убеждаемся, что материал по умолчанию загружен
        /// </summary>
        private static void EnsureDefaultMaterial()
        {
            if (_default != null)
            {
                return;
            }

            // 1. Приоритет: дефолтный материал текущего Render Pipeline (URP / HDRP в Unity 6/7)
            var pipelineAsset = GraphicsSettings.currentRenderPipeline;
            if (pipelineAsset != null && pipelineAsset.defaultMaterial != null)
            {
                _default = CloneProtectedMaterial(pipelineAsset.defaultMaterial, DEFAULT_NAME);
                return;
            }

            // 2. Поиск среди уже загруженных встроенных материалов
            var builtinDefault = FindLoadedMaterialByName(DEFAULT_NAME);
            if (builtinDefault != null)
            {
                _default = CloneProtectedMaterial(builtinDefault, DEFAULT_NAME);
                return;
            }

            // 3. Резервный поиск шейдера
            var shader = FindFirstValidShader(
                "Universal Render Pipeline/Lit",
                "Standard",
                "Diffuse",
                "Hidden/Internal-Colored");

            _default = CreateProtectedMaterial(shader, DEFAULT_NAME);
        }

        /// <summary>
        /// Убеждаемся, что материал для рисования линий загружен
        /// </summary>
        private static void EnsureDefaultLineMaterial()
        {
            if (_defaultLine != null)
            {
                return;
            }

            var pipelineAsset = GraphicsSettings.currentRenderPipeline;
            if (pipelineAsset != null && pipelineAsset.defaultLineMaterial != null)
            {
                _defaultLine = CloneProtectedMaterial(pipelineAsset.defaultLineMaterial, DEFAULT_LINE_NAME);
                return;
            }

            var builtinLine = FindLoadedMaterialByName(DEFAULT_LINE_NAME);
            if (builtinLine != null)
            {
                _defaultLine = CloneProtectedMaterial(builtinLine, DEFAULT_LINE_NAME);
                return;
            }

            var lineShader = FindFirstValidShader(
                "Hidden/Internal-Colored",
                "Sprites/Default",
                "Universal Render Pipeline/Unlit");

            _defaultLine = CreateProtectedMaterial(lineShader != null ? lineShader : Default.shader, DEFAULT_LINE_NAME);
        }

        /// <summary>
        /// Убеждаемся, что базовый unlit-материал без освещения загружен
        /// </summary>
        private static void EnsureDefaultUnlitMaterial()
        {
            if (_defaultUnlit != null)
            {
                return;
            }

            var unlitShader = FindFirstValidShader(
                "Hidden/Internal-Colored",
                "Universal Render Pipeline/Unlit",
                "Unlit/Color",
                "Sprites/Default");

            _defaultUnlit = CreateProtectedMaterial(unlitShader != null ? unlitShader : Default.shader, DEFAULT_UNLIT_NAME);
        }

        /// <summary>
        /// Поиск загруженного материала по имени
        /// </summary>
        /// <param name="materialName">Имя материала</param>
        /// <returns>Найденный материал или null</returns>
        private static Material FindLoadedMaterialByName(string materialName)
        {
            var materials = Resources.FindObjectsOfTypeAll<Material>();
            for (var i = 0; i < materials.Length; i++)
            {
                if (materials[i] != null && string.Equals(materials[i].name, materialName, StringComparison.Ordinal))
                {
                    return materials[i];
                }
            }

            return null;
        }

        /// <summary>
        /// Поиск первого доступного шейдера из списка кандидатов
        /// </summary>
        /// <param name="shaderNames">Массив имён шейдеров по приоритету</param>
        /// <returns>Найденный шейдер или null</returns>
        private static Shader FindFirstValidShader(params string[] shaderNames)
        {
            for (var i = 0; i < shaderNames.Length; i++)
            {
                var shader = Shader.Find(shaderNames[i]);
                if (shader != null && shader.isSupported)
                {
                    return shader;
                }
            }

            return null;
        }

        /// <summary>
        /// Создание защищённого материала
        /// </summary>
        /// <param name="shader">Шейдер</param>
        /// <param name="name">Имя материала</param>
        /// <returns>Созданный материал</returns>
        private static Material CreateProtectedMaterial(Shader shader, string name)
        {
            var material = shader != null ? new Material(shader) : new Material(Shader.Find("Hidden/InternalErrorShader"));
            material.name = name;
            material.hideFlags = HideFlags.HideAndDontSave;
            return material;
        }

        /// <summary>
        /// Клонирование защищённого материала
        /// </summary>
        /// <param name="source">Исходный материал</param>
        /// <param name="name">Имя материала</param>
        /// <returns>Клонированный материал</returns>
        private static Material CloneProtectedMaterial(Material source, string name)
        {
            var material = new Material(source)
            {
                name = name,
                hideFlags = HideFlags.HideAndDontSave
            };
            return material;
        }

        /// <summary>
        /// Создание цветного материала
        /// </summary>
        /// <param name="source">Исходный материал</param>
        /// <param name="name">Имя материала</param>
        /// <param name="color">Цвет материала</param>
        /// <returns>Созданный материал</returns>
        private static Material CreateColoredMaterial(Material source, string name, Color color)
        {
            var material = CloneProtectedMaterial(source, name);
            SetMaterialColor(material, color);
            return material;
        }

        /// <summary>
        /// Безопасное уничтожение материала
        /// </summary>
        /// <param name="material">Материал</param>
        private static void DestroyMaterialSafe(ref Material material)
        {
            if (material != null)
            {
                UnityEngine.Object.DestroyImmediate(material);
                material = null;
            }
        }
        #endregion
    }
    /**@}*/
}
#endif
