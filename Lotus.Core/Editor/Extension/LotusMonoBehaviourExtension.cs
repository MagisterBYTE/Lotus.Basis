#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Lotus.Editor
{
    /** \addtogroup CoreUnityEditor
    *@{*/
    /// <summary>
    /// Статический класс, реализующий методы расширения базового компонента логики MonoBehaviour
    /// </summary>
    /// <remarks>
    /// Только для режима редактора Unity
    /// </remarks>
    public static class XMonoBehaviourEditorExtension
    {
        #region Main methods
        /// <summary>
        /// Сохранение данных компонента в режиме редактора с поддержкой сцен, Prefab Stage и ассетов префабов
        /// </summary>
        /// <param name="monoBehaviour">Базовый компонент логики</param>
        public static void SaveInEditor(this MonoBehaviour monoBehaviour)
        {
            if (monoBehaviour == null)
            {
                return;
            }

            EditorUtility.SetDirty(monoBehaviour);

            if (EditorApplication.isPlaying || EditorUtility.IsPersistent(monoBehaviour))
            {
                return;
            }

            var prefabStage = PrefabStageUtility.GetPrefabStage(monoBehaviour.gameObject);
            if (prefabStage != null)
            {
                EditorSceneManager.MarkSceneDirty(prefabStage.scene);
                return;
            }

            var scene = monoBehaviour.gameObject.scene;
            if (scene.IsValid())
            {
                EditorSceneManager.MarkSceneDirty(scene);
            }
        }
        #endregion
    }
    /**@}*/
}
#endif
