#if UNITY_EDITOR
using Lotus.Core;

using UnityEditor;
using UnityEngine;

namespace Lotus.Editor
{
    /** \addtogroup CoreUnityEditor
    *@{*/
    /// <summary>
    /// Редактор основного системного диспетчера Lotus
    /// </summary>
    [CustomEditor(typeof(LotusSystemDispatcher))]
    public class LotusSystemDispatcherEditor : UnityEditor.Editor
    {
        #region Static methods
        /// <summary>
        /// Добавление системного диспетчера в сцену
        /// </summary>
        [MenuItem(XCoreSettingsEditor.MenuPath + "Create SystemDispatcher", false, XCoreSettingsEditor.MenuOrderLast + 1)]
        public static void CreateSystemDispatcher()
        {
            var dispatcher = LotusSystemDispatcher.Instance;
            if (dispatcher != null)
            {
                dispatcher.gameObject.layer = XLayer.DefaultId;
                Selection.activeGameObject = dispatcher.gameObject;
            }
        }
        #endregion

        #region Fields
        private LotusSystemDispatcher _dispatcher;
        #endregion

        #region Unity events
        /// <summary>
        /// Включение скрипта в инспекторе объектов
        /// </summary>
        public void OnEnable()
        {
            _dispatcher = target as LotusSystemDispatcher;
        }

        /// <summary>
        /// Рисование в инспекторе объектов
        /// </summary>
        public override void OnInspectorGUI()
        {
            if (_dispatcher == null)
            {
                return;
            }

            serializedObject.Update();

            EditorGUI.BeginChangeCheck();
            Undo.RecordObject(_dispatcher, "Modify LotusSystemDispatcher");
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

                GUILayout.Space(4.0f);
                XEditorInspector.DrawGroup("Settings 2D Core");
                {
                    GUILayout.Space(2.0f);
                    _dispatcher.UseIMGUI = XEditorInspector.PropertyBoolean(
                        nameof(_dispatcher.UseIMGUI), _dispatcher.UseIMGUI);

                    if (_dispatcher.UseIMGUI)
                    {
                        GUILayout.Space(2.0f);
                        _dispatcher.CurrentSkin = XEditorInspector.PropertyResource(
                            nameof(_dispatcher.CurrentSkin), _dispatcher.CurrentSkin);
                    }
                }

                GUILayout.Space(4.0f);
                XEditorInspector.DrawGroup("Parameters console");
                {
                    GUILayout.Space(2.0f);
                    _dispatcher.ConsoleVisible = XEditorInspector.PropertyBoolean(
                        nameof(_dispatcher.ConsoleVisible), _dispatcher.ConsoleVisible);

                    GUILayout.Space(2.0f);
                    _dispatcher.ConsoleHeight = XEditorInspector.PropertyFloat(
                        nameof(_dispatcher.ConsoleHeight), _dispatcher.ConsoleHeight);
                }

                GUILayout.Space(4.0f);
                XEditorInspector.DrawGroup("Parameters fps");
                {
                    GUILayout.Space(2.0f);
                    _dispatcher.IsFpsShow = XEditorInspector.PropertyBoolean(
                        nameof(_dispatcher.IsFpsShow), _dispatcher.IsFpsShow);

                    GUILayout.Space(2.0f);
                    _dispatcher.FpsUpdateInterval = XEditorInspector.PropertyFloatSlider(
                        nameof(_dispatcher.FpsUpdateInterval), _dispatcher.FpsUpdateInterval, 0.1f, 2.0f);

                    GUILayout.Space(2.0f);
                    _dispatcher.FpsPosition = XEditorInspector.PropertyRect(
                        nameof(_dispatcher.FpsPosition), _dispatcher.FpsPosition);
                }

                GUILayout.Space(4.0f);
                XEditorInspector.DrawGroup("Parameters info");
                {
                    GUILayout.Space(2.0f);
                    _dispatcher.IsInfoShow = XEditorInspector.PropertyBoolean(
                        nameof(_dispatcher.IsInfoShow), _dispatcher.IsInfoShow);

                    GUILayout.Space(2.0f);
                    _dispatcher.InfoPosition = XEditorInspector.PropertyRect(
                        nameof(_dispatcher.InfoPosition), _dispatcher.InfoPosition);
                }
            }
            if (EditorGUI.EndChangeCheck())
            {
                EditorUtility.SetDirty(_dispatcher);
                serializedObject.Save();
            }

            if (Application.isPlaying)
            {
                GUILayout.Space(4.0f);
                XEditorInspector.DrawGroup("Runtime monitor");
                {
                    GUILayout.Space(2.0f);
                    EditorGUILayout.LabelField("Current FPS", _dispatcher.FPS.ToString("F2"));
                    EditorGUILayout.LabelField("Min FPS", _dispatcher.FPSMin.ToString("F2"));

                    GUILayout.Space(2.0f);
                    if (GUILayout.Button("Reset Min FPS"))
                    {
                        _dispatcher.ResetFPSMin();
                    }
                }

                Repaint();
            }

            GUILayout.Space(2.0f);
        }
        #endregion
    }
    /**@}*/
}
#endif
