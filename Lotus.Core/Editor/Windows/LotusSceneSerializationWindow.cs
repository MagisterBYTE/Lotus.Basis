#if UNITY_EDITOR
using System;
using System.IO;

using Lotus.Core.Serialization;

using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Lotus.Editor
{
    /** \addtogroup CoreUnityEditor
     * @{
     */

    /// <summary>
    /// Окно редактора Unity и команды верхнего меню для быстрого сохранения,
    /// восстановления и проверки снимков сцены (<see cref="SceneSnapshot"/>).
    /// </summary>
    public class LotusSceneSerializationWindow : EditorWindow
    {
        #region Constants
        private const string PREFS_KEY_LAST_PATH = "Lotus.Core.Serialization.LastSceneSnapshotPath";
        private const string PREFS_KEY_COMPACT_VECTORS = "Lotus.Core.Serialization.CompactVectors";
        private const string PREFS_KEY_DESTROY_MISSING = "Lotus.Core.Serialization.DestroyMissing";
        #endregion

        #region Fields
        private string _snapshotPath = string.Empty;
        private bool _compactVectors = true;
        private bool _destroyMissingEntities;
        private int _cachedEntityCount;
        private Vector2 _scrollPosition;
        private string _statusMessage = string.Empty;
        private MessageType _statusType = MessageType.None;
        #endregion

        #region Menu Items
        /// <summary>
        /// Открывает окно управления сериализацией сцены.
        /// </summary>
        [MenuItem(XCoreSettingsEditor.MenuPathSerialization + "Scene Snapshot Window", false, XCoreSettingsEditor.MenuOrderSerialization + 1)]
        public static void ShowWindow()
        {
            var window = GetWindow<LotusSceneSerializationWindow>("Scene Serialization");
            window.minSize = new Vector2(400f, 290f);
            window.Show();
        }

        /// <summary>
        /// Быстрое сохранение снимка активной сцены в JSON-файл.
        /// </summary>
        [MenuItem(XCoreSettingsEditor.MenuPathSerialization + "Quick Save Scene Snapshot", false, XCoreSettingsEditor.MenuOrderSerialization + 2)]
        public static void QuickSaveSceneSnapshot()
        {
            var scene = SceneManager.GetActiveScene();
            var defaultName = string.IsNullOrEmpty(scene.name) ? "SceneSnapshot" : $"{scene.name}_Snapshot";
            var path = EditorUtility.SaveFilePanel(
                "Сохранить снимок сцены",
                GetDefaultDirectory(),
                defaultName,
                "json");

            if (string.IsNullOrEmpty(path))
            {
                return;
            }

            SaveSnapshotToFile(path, compactVectors: true);
            EditorPrefs.SetString(PREFS_KEY_LAST_PATH, path);
        }

        /// <summary>
        /// Быстрое восстановление снимка активной сцены из JSON-файла.
        /// </summary>
        [MenuItem(XCoreSettingsEditor.MenuPathSerialization + "Quick Load Scene Snapshot", false, XCoreSettingsEditor.MenuOrderSerialization + 3)]
        public static void QuickLoadSceneSnapshot()
        {
            var path = EditorUtility.OpenFilePanel(
                "Загрузить снимок сцены",
                GetDefaultDirectory(),
                "json");

            if (string.IsNullOrEmpty(path))
            {
                return;
            }

            RestoreSnapshotFromFile(path, destroyMissing: false);
            EditorPrefs.SetString(PREFS_KEY_LAST_PATH, path);
        }

        /// <summary>
        /// Сканирует сцену и исправляет дубликаты или нулевые значения <see cref="LotusSerializableEntity.SerializationId"/>.
        /// </summary>
        [MenuItem(XCoreSettingsEditor.MenuPathSerialization + "Validate Scene Entity IDs", false, XCoreSettingsEditor.MenuOrderSerialization + 4)]
        public static void ValidateSceneEntityIds()
        {
            var entities = SceneSerializationRegistry.CollectAllSceneEntities();
            if (!Application.isPlaying)
            {
                EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            }

            Debug.Log($"[Lotus.Serialization] Проверено сериализуемых сущностей на сцене: {entities.Count}.");
        }
        #endregion

        #region Unity Editor Lifecycle
        private void OnEnable()
        {
            _compactVectors = EditorPrefs.GetBool(PREFS_KEY_COMPACT_VECTORS, true);
            _destroyMissingEntities = EditorPrefs.GetBool(PREFS_KEY_DESTROY_MISSING, false);

            var savedPath = EditorPrefs.GetString(PREFS_KEY_LAST_PATH, string.Empty);
            if (!string.IsNullOrEmpty(savedPath))
            {
                _snapshotPath = savedPath;
            }
            else
            {
                var sceneName = SceneManager.GetActiveScene().name;
                if (string.IsNullOrEmpty(sceneName))
                {
                    sceneName = "SceneSnapshot";
                }

                _snapshotPath = Path.Combine(GetDefaultDirectory(), $"{sceneName}_Snapshot.json");
            }

            RefreshSceneStats();
        }

        private void OnFocus()
        {
            RefreshSceneStats();
        }

        private void OnGUI()
        {
            _scrollPosition = EditorGUILayout.BeginScrollView(_scrollPosition);

            var activeScene = SceneManager.GetActiveScene();
            EditorGUILayout.LabelField("Активная сцена", EditorStyles.boldLabel);
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                EditorGUILayout.LabelField("Имя сцены:", string.IsNullOrEmpty(activeScene.name) ? "<Без имени>" : activeScene.name);
                EditorGUILayout.LabelField("Режим работы:", Application.isPlaying ? "Runtime (Play Mode)" : "Editor Mode");
                EditorGUILayout.LabelField("Сущностей (LotusSerializableEntity):", _cachedEntityCount.ToString());
            }

            EditorGUILayout.Space(8f);
            EditorGUILayout.LabelField("Файл снимка", EditorStyles.boldLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                _snapshotPath = EditorGUILayout.TextField(_snapshotPath);
                if (GUILayout.Button("Обзор...", GUILayout.Width(75f)))
                {
                    var selected = EditorUtility.SaveFilePanel(
                        "Выберите файл снимка сцены",
                        Path.GetDirectoryName(_snapshotPath) ?? GetDefaultDirectory(),
                        Path.GetFileNameWithoutExtension(_snapshotPath),
                        "json");

                    if (!string.IsNullOrEmpty(selected))
                    {
                        _snapshotPath = selected;
                        EditorPrefs.SetString(PREFS_KEY_LAST_PATH, _snapshotPath);
                    }
                }
            }

            EditorGUILayout.Space(8f);
            EditorGUILayout.LabelField("Параметры сериализации", EditorStyles.boldLabel);
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                var newCompact = EditorGUILayout.ToggleLeft(
                    new GUIContent(
                        "Компактный формат векторов и цветов (\"x;y;z\")",
                        "Записывает Vector2/3/4, Quaternion и Color одной строкой через ';', уменьшая размер файла."),
                    _compactVectors);

                if (newCompact != _compactVectors)
                {
                    _compactVectors = newCompact;
                    EditorPrefs.SetBool(PREFS_KEY_COMPACT_VECTORS, _compactVectors);
                }

                var newDestroyMissing = EditorGUILayout.ToggleLeft(
                    new GUIContent(
                        "Удалять отсутствующие в снимке объекты при загрузке",
                        "Если включено, объекты с LotusSerializableEntity, которых нет в загружаемом файле, будут удалены со сцены."),
                    _destroyMissingEntities);

                if (newDestroyMissing != _destroyMissingEntities)
                {
                    _destroyMissingEntities = newDestroyMissing;
                    EditorPrefs.SetBool(PREFS_KEY_DESTROY_MISSING, _destroyMissingEntities);
                }
            }

            EditorGUILayout.Space(10f);
            using (new EditorGUILayout.HorizontalScope())
            {
                GUI.backgroundColor = new Color(0.65f, 0.9f, 0.65f);
                if (GUILayout.Button("Сохранить снимок сцены", GUILayout.Height(32f)))
                {
                    ExecuteSave();
                }

                GUI.backgroundColor = new Color(0.65f, 0.82f, 1f);
                if (GUILayout.Button("Восстановить сцену", GUILayout.Height(32f)))
                {
                    ExecuteRestore();
                }

                GUI.backgroundColor = Color.white;
            }

            EditorGUILayout.Space(6f);
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Проверить ID на сцене"))
                {
                    ValidateSceneEntityIds();
                    RefreshSceneStats();
                    SetStatus($"Проверка завершена. Найдено сущностей: {_cachedEntityCount}.", MessageType.Info);
                }

                if (GUILayout.Button("Открыть папку файла"))
                {
                    OpenSnapshotFolder();
                }
            }

            if (!string.IsNullOrEmpty(_statusMessage))
            {
                EditorGUILayout.Space(8f);
                EditorGUILayout.HelpBox(_statusMessage, _statusType);
            }

            EditorGUILayout.EndScrollView();
        }
        #endregion

        #region Execution Helpers
        private void ExecuteSave()
        {
            if (string.IsNullOrWhiteSpace(_snapshotPath))
            {
                SetStatus("Укажите путь к файлу снимка.", MessageType.Warning);
                return;
            }

            try
            {
                var count = SaveSnapshotToFile(_snapshotPath, _compactVectors);
                EditorPrefs.SetString(PREFS_KEY_LAST_PATH, _snapshotPath);
                RefreshSceneStats();
                SetStatus($"Снимок успешно сохранен ({count} объектов):\n{_snapshotPath}", MessageType.Info);
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
                SetStatus($"Ошибка сохранения: {ex.Message}", MessageType.Error);
            }
        }

        private void ExecuteRestore()
        {
            if (string.IsNullOrWhiteSpace(_snapshotPath) || !File.Exists(_snapshotPath))
            {
                SetStatus("Файл снимка не найден по указанному пути.", MessageType.Warning);
                return;
            }

            try
            {
                var count = RestoreSnapshotFromFile(_snapshotPath, _destroyMissingEntities);
                EditorPrefs.SetString(PREFS_KEY_LAST_PATH, _snapshotPath);
                RefreshSceneStats();
                SetStatus($"Сцена восстановлена из снимка ({count} записей).", MessageType.Info);
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
                SetStatus($"Ошибка восстановления: {ex.Message}", MessageType.Error);
            }
        }

        private void RefreshSceneStats()
        {
            _cachedEntityCount = SceneSerializationRegistry.CollectAllSceneEntities().Count;
        }

        private void SetStatus(string message, MessageType type)
        {
            _statusMessage = message;
            _statusType = type;
            Repaint();
        }

        private void OpenSnapshotFolder()
        {
            var directory = Path.GetDirectoryName(_snapshotPath);
            if (string.IsNullOrEmpty(directory))
            {
                directory = GetDefaultDirectory();
            }

            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            EditorUtility.RevealInFinder(File.Exists(_snapshotPath) ? _snapshotPath : directory);
        }

        private static string GetDefaultDirectory()
        {
            var projectRoot = Directory.GetParent(Application.dataPath)?.FullName ?? Application.persistentDataPath;
            var snapshotsFolder = Path.Combine(projectRoot, "SceneSnapshots");
            if (!Directory.Exists(snapshotsFolder))
            {
                Directory.CreateDirectory(snapshotsFolder);
            }

            return snapshotsFolder;
        }

        private static JsonSerializerService CreateConfiguredSerializer(bool compactVectors)
        {
            var serializer = new JsonSerializerService();
            serializer.AddUnityConverters(compactStrings: compactVectors);
            return serializer;
        }

        private static int SaveSnapshotToFile(string filePath, bool compactVectors)
        {
            var serializer = CreateConfiguredSerializer(compactVectors);
            var scene = SceneManager.GetActiveScene();
            var snapshot = SceneSerializationRegistry.CaptureScene(scene.name, serializer);

            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            serializer.SaveToFile(filePath, snapshot);
            return snapshot.Entities.Count;
        }

        private static int RestoreSnapshotFromFile(string filePath, bool destroyMissing)
        {
            var serializer = CreateConfiguredSerializer(compactVectors: true);
            var snapshot = serializer.LoadFromFile<SceneSnapshot>(filePath);
            if (snapshot == null)
            {
                throw new InvalidDataException("Не удалось десериализовать снимок сцены из файла.");
            }

            Func<SceneEntitySnapshot, LotusSerializableEntity?> prefabFactory = entitySnapshot =>
            {
                if (string.IsNullOrEmpty(entitySnapshot.PrefabKey))
                {
                    return null;
                }

                // Попытка загрузить префаб по пути ассета (Assets/...) в редакторе или через Resources
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(entitySnapshot.PrefabKey)
                             ?? Resources.Load<GameObject>(entitySnapshot.PrefabKey);

                if (prefab == null)
                {
                    Debug.LogWarning($"[Lotus.Serialization] Не найден префаб по ключу '{entitySnapshot.PrefabKey}' для объекта '{entitySnapshot.Name}'.");
                    return null;
                }

                var instance = Application.isPlaying
                    ? UnityEngine.Object.Instantiate(prefab)
                    : (GameObject)PrefabUtility.InstantiatePrefab(prefab);

                return instance.GetComponent<LotusSerializableEntity>() ?? instance.AddComponent<LotusSerializableEntity>();
            };

            SceneSerializationRegistry.RestoreScene(
                snapshot,
                serializer,
                entityFactory: prefabFactory,
                destroyMissingEntities: destroyMissing);

            if (!Application.isPlaying)
            {
                EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            }

            return snapshot.Entities.Count;
        }
        #endregion
    }

    /**@}*/
}
#endif