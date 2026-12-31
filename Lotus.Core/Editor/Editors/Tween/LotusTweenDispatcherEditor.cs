#if UNITY_EDITOR
using Lotus.Core;

using UnityEditor;
using UnityEngine;

namespace Lotus.Editor
{
    /** \addtogroup CoreUnityEditor
    *@{*/
    /// <summary>
    /// Редактор центрального диспетчера для хранения и управления ресурсами анимации
    /// </summary>
    [CustomEditor(typeof(LotusTweenDispatcher))]
    public class LotusTweenDispatcherEditor : UnityEditor.Editor
    {
        #region Static methods
        /// <summary>
        /// Создание основного сервиса для хранения и управления ресурсами анимации
        /// </summary>
        [MenuItem(XCoreSettingsEditor.MenuPathTween + "Create Tween Dispatcher", false, XCoreSettingsEditor.MenuOrderTween)]
        public static void Create()
        {
            _ = LotusTweenDispatcher.Instance;
        }

        /// <summary>
        /// Создание или выбор системного хранилища анимационных кривых
        /// </summary>
        [MenuItem(XCoreSettingsEditor.MenuPathTween + "Create Tween Curve Storage", false, XCoreSettingsEditor.MenuOrderTween + 1)]
        public static void CreateCurveStorage()
        {
            CreateOrSelectStorage(
                LotusTweenCurveStorage.TWEEN_CURVE_STORAGE_NAME,
                () =>
                {
                    var asset = ScriptableObject.CreateInstance<LotusTweenCurveStorage>();
                    asset.Create();
                    return asset;
                });
        }

        /// <summary>
        /// Создание или выбор системного хранилища анимационных спрайтов
        /// </summary>
        [MenuItem(XCoreSettingsEditor.MenuPathTween + "Create Tween Sprite Storage", false, XCoreSettingsEditor.MenuOrderTween + 2)]
        public static void CreateSpriteStorage()
        {
            CreateOrSelectStorage(
                LotusTweenSpriteStorage.TWEEN_SPRITE_STORAGE_NAME,
                () =>
                {
                    var asset = ScriptableObject.CreateInstance<LotusTweenSpriteStorage>();
                    asset.Create();
                    return asset;
                });
        }

        private static void CreateOrSelectStorage<TStorage>(string assetName, System.Func<TStorage> factory)
            where TStorage : ScriptableObject
        {
            const string folder = "Packages/com.lotus.core/Runtime/Resources/Tween";
            var path = folder + "/" + assetName + ".asset";
            var existing = AssetDatabase.LoadAssetAtPath<TStorage>(path);
            if (existing != null)
            {
                Selection.activeObject = existing;
                EditorGUIUtility.PingObject(existing);
                return;
            }

            if (AssetDatabase.IsValidFolder(folder) == false)
            {
                if (AssetDatabase.IsValidFolder("Packages/com.lotus.core/Runtime/Resources") == false)
                {
                    AssetDatabase.CreateFolder("Packages/com.lotus.core/Runtime", "Resources");
                }

                AssetDatabase.CreateFolder("Packages/com.lotus.core/Runtime/Resources", "Tween");
            }

            var instance = factory();
            AssetDatabase.CreateAsset(instance, path);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Selection.activeObject = instance;
            EditorGUIUtility.PingObject(instance);
        }
        #endregion

        #region Fields
        private LotusTweenDispatcher _dispatcher;
        #endregion

        #region Unity events
        /// <summary>
        /// Включение скрипта в инспекторе объектов
        /// </summary>
        public void OnEnable()
        {
            _dispatcher = target as LotusTweenDispatcher;
        }

        /// <summary>
        /// Рисование в инспекторе объектов
        /// </summary>
        public override void OnInspectorGUI()
        {
            EditorGUI.BeginChangeCheck();
            {
                GUILayout.Space(4.0f);
                XEditorInspector.DrawGroup("Singleton settings");
                {
                    GUILayout.Space(2.0f);
                    _dispatcher.IsMainInstance = XEditorInspector.PropertyBoolean(
                        nameof(_dispatcher.IsMainInstance), _dispatcher.IsMainInstance);

                    GUILayout.Space(2.0f);
                    EditorGUI.BeginDisabledGroup(_dispatcher.IsMainInstance);
                    {
                        _dispatcher.DestroyMode = XEditorInspector.PropertyEnum(
                            nameof(_dispatcher.DestroyMode), _dispatcher.DestroyMode);
                    }
                    EditorGUI.EndDisabledGroup();

                    GUILayout.Space(2.0f);
                    _dispatcher.IsDontDestroy = XEditorInspector.PropertyBoolean(
                        nameof(_dispatcher.IsDontDestroy), _dispatcher.IsDontDestroy);
                }

                XEditorInspector.DrawGroup("Tween settings");
                {
                    GUILayout.Space(2.0f);
                    _dispatcher._curveStorage = XEditorInspector.PropertyResource(
                        nameof(LotusTweenDispatcher.CurveStorage), _dispatcher._curveStorage);
                    if (_dispatcher._curveStorage == null)
                    {
                        EditorGUILayout.HelpBox(
                            "Curve storage is empty. The system resource Resources/Tween/TweenCurveStorage will be used.",
                            MessageType.Info);
                    }

                    GUILayout.Space(2.0f);
                    _dispatcher._spriteStorage = XEditorInspector.PropertyResource(
                        nameof(LotusTweenDispatcher.SpriteStorage), _dispatcher._spriteStorage);
                    if (_dispatcher._spriteStorage == null)
                    {
                        EditorGUILayout.HelpBox(
                            "Sprite storage is empty. The system resource Resources/Tween/TweenSpriteStorage will be used.",
                            MessageType.Info);
                    }
                }
            }
            if (EditorGUI.EndChangeCheck())
            {
                _dispatcher.SaveInEditor();
            }

            GUILayout.Space(2.0f);
        }
        #endregion
    }
    /**@}*/
}
#endif
