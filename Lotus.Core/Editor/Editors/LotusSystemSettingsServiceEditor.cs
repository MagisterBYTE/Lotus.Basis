#if UNITY_EDITOR
using System.IO;

using Lotus.Core;

using UnityEditor;
using UnityEngine;

namespace Lotus.Editor
{
    /** \addtogroup CoreUnityEditor
    *@{*/
    /// <summary>
    /// Редактор сервиса для хранения глобальных системных и пользовательских настроек системы Lotus
    /// </summary>
    [CustomEditor(typeof(LotusSystemSettingsService))]
    public class LotusSystemSettingsServiceEditor : UnityEditor.Editor
    {
        #region Constants
        /// <summary>
        /// Описание сервиса
        /// </summary>
        public const string DESCRIPTION_SERVICE =
            "Сервис для хранения глобальных системных и пользовательских настроек системы Lotus";

        /// <summary>
        /// Путь файла сервиса
        /// </summary>
        public const string SYSTEM_SETTINGS_SERVICE_PATH = XEditorSettings.ResourcesDataPath;
        #endregion

        #region Fields
        private LotusSystemSettingsService _systemSettingsService;
        private string _designScreenSizeText;
        #endregion

        #region Static methods
        /// <summary>
        /// Создание сервиса для хранения глобальных системных и пользовательских настроек
        /// </summary>
        [MenuItem(XCoreSettingsEditor.MenuPath + "Create System Settings Service", false,
            XCoreSettingsEditor.MenuOrderLast + 20)]
        public static void Create()
        {
            var path = SYSTEM_SETTINGS_SERVICE_PATH + LotusSystemSettingsService.SYSTEM_SETTINGS_SERVICE_NAME + ".asset";

            // Проверяем, не создан ли ассет ранее, чтобы избежать случайной перезаписи настроек
            var existing = AssetDatabase.LoadAssetAtPath<LotusSystemSettingsService>(path);
            if (existing != null)
            {
                Selection.activeObject = existing;
                EditorGUIUtility.PingObject(existing);
                EditorUtility.DisplayDialog("System settings service already exists", "Path" + path, "OK");
                return;
            }

            // Создаем сервис
            var instance = ScriptableObject.CreateInstance<LotusSystemSettingsService>();
            instance.Create();

            // Создаем директорию и ресурс для хранения сервиса
            if (!Directory.Exists(SYSTEM_SETTINGS_SERVICE_PATH))
            {
                Directory.CreateDirectory(SYSTEM_SETTINGS_SERVICE_PATH);
            }

            AssetDatabase.CreateAsset(instance, path);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh(ImportAssetOptions.Default);

            Selection.activeObject = instance;
            EditorGUIUtility.PingObject(instance);
            EditorUtility.DisplayDialog("System settings service successfully created", "Path" + path, "OK");
        }
        #endregion

        #region Unity events
        /// <summary>
        /// Включение скрипта в инспекторе объектов
        /// </summary>
        public void OnEnable()
        {
            _systemSettingsService = target as LotusSystemSettingsService;
            UpdateDesignScreenSizeText();
        }

        /// <summary>
        /// Рисование в инспекторе объектов
        /// </summary>
        public override void OnInspectorGUI()
        {
            if (_systemSettingsService == null)
            {
                return;
            }

            serializedObject.Update();

            GUILayout.Space(4.0f);
            EditorGUILayout.HelpBox(DESCRIPTION_SERVICE, MessageType.Info);

            // Параметры разработки
            DrawDesign();

            GUILayout.Space(2.0f);
        }
        #endregion

        #region Draw methods
        /// <summary>
        /// Рисование параметров разработки
        /// </summary>
        public void DrawDesign()
        {
            XEditorInspector.DrawCaption("Параметры разработки");

            EditorGUI.BeginChangeCheck();
            Undo.RecordObject(_systemSettingsService, "Modify LotusSystemSettingsService");
            {
                GUILayout.Space(2.0f);
                _systemSettingsService.DesignWidth = Mathf.Max(1, XEditorInspector.PropertyInt(
                    "Design Width", _systemSettingsService.DesignWidth));

                GUILayout.Space(2.0f);
                _systemSettingsService.DesignHeight = Mathf.Max(1, XEditorInspector.PropertyInt(
                    "Design Height", _systemSettingsService.DesignHeight));

                GUILayout.Space(4.0f);
                GUILayout.BeginHorizontal();
                {
                    if (GUILayout.Button("H:1600x1000"))
                    {
                        ApplyPreset(1600, 1000, "H:1600x1000");
                    }

                    if (GUILayout.Button("H:1600x900"))
                    {
                        ApplyPreset(1600, 900, "H:1600x900");
                    }

                    if (GUILayout.Button("V:1000x1600"))
                    {
                        ApplyPreset(1000, 1600, "V:1000x1600");
                    }

                    if (GUILayout.Button("V:900x1600"))
                    {
                        ApplyPreset(900, 1600, "V:900x1600");
                    }
                }
                GUILayout.EndHorizontal();

                GUILayout.BeginHorizontal();
                {
                    if (GUILayout.Button("H:1920x1080"))
                    {
                        ApplyPreset(1920, 1080, "H:1920x1080");
                    }

                    if (GUILayout.Button("V:1080x1920"))
                    {
                        ApplyPreset(1080, 1920, "V:1080x1920");
                    }
                }
                GUILayout.EndHorizontal();
            }
            if (EditorGUI.EndChangeCheck())
            {
                UpdateDesignScreenSizeText();
                EditorUtility.SetDirty(_systemSettingsService);
                serializedObject.Save();
            }

            GUILayout.Space(4.0f);
            GUILayout.BeginHorizontal();
            {
                if (GUILayout.Button("Apply to game screen"))
                {
                    if (string.IsNullOrEmpty(_designScreenSizeText))
                    {
                        UpdateDesignScreenSizeText();
                    }

                    //XEditorGameView.ApplyCustomSize(TGameViewSizeType.AspectRatio,
                    //    EditorUserBuildSettings.activeBuildTarget,
                    //    _systemSettingsService.DesignWidth, _systemSettingsService.DesignHeight,
                    //    _designScreenSizeText);
                }
            }
            GUILayout.EndHorizontal();
        }
        #endregion

        #region Private methods
        /// <summary>
        /// Применение пресета разрешения разработки
        /// </summary>
        /// <param name="width">Ширина экрана</param>
        /// <param name="height">Высота экрана</param>
        /// <param name="label">Название пресета</param>
        private void ApplyPreset(int width, int height, string label)
        {
            _systemSettingsService.DesignWidth = width;
            _systemSettingsService.DesignHeight = height;
            _designScreenSizeText = label;
        }

        /// <summary>
        /// Формирование текстовой метки разрешения на основе текущих DesignWidth и DesignHeight
        /// </summary>
        private void UpdateDesignScreenSizeText()
        {
            if (_systemSettingsService == null)
            {
                return;
            }

            var width = _systemSettingsService.DesignWidth;
            var height = _systemSettingsService.DesignHeight;
            var prefix = width >= height ? "H:" : "V:";
            _designScreenSizeText = string.Format("{0}{1}x{2}", prefix, width, height);
        }
        #endregion
    }
    /**@}*/
}
#endif
