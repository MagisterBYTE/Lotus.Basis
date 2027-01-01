#if UNITY_EDITOR
using Lotus.Core.Serialization;

using UnityEditor;
using UnityEngine;

namespace Lotus.Editor
{
    /** \addtogroup CoreUnityEditor
    *@{*/
    /// <summary>
    /// Инспектор компонента <see cref="LotusSerializableEntity"/>.
    /// </summary>
    [CustomEditor(typeof(LotusSerializableEntity))]
    public class LotusSerializableEntityEditor : UnityEditor.Editor
    {
        #region Fields
        private LotusSerializableEntity _entity = null!;
        #endregion

        #region Unity events
        /// <summary>
        /// Кэширует целевой компонент при открытии инспектора.
        /// </summary>
        public void OnEnable()
        {
            _entity = (LotusSerializableEntity)target;
        }

        /// <summary>
        /// Рисует идентификатор сериализации, флаги системных компонентов и кнопку назначения.
        /// </summary>
        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.Space(4.0f);
            EditorGUILayout.BeginHorizontal();
            {
                EditorGUILayout.LabelField("SerializationId", _entity.SerializationId.ToString());
                if (GUILayout.Button("Ensure", GUILayout.Width(70f)))
                {
                    Undo.RecordObject(_entity, "Ensure Serialization Id");
                    _entity.EnsureSerializationId();
                    EditorUtility.SetDirty(_entity);
                }
            }
            EditorGUILayout.EndHorizontal();

            var volumeProperty = serializedObject.FindProperty("_serializationVolume");
            if (volumeProperty != null)
            {
                EditorGUILayout.PropertyField(volumeProperty, new GUIContent("Serialization Volume"));
            }

            serializedObject.ApplyModifiedProperties();
            EditorGUILayout.Space(2.0f);
        }
        #endregion
    }
    /**@}*/
}
#endif