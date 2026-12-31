#if UNITY_EDITOR
using System;

using Lotus.Core;

using UnityEditor;
using UnityEngine;

namespace Lotus.Editor
{
    /** \addtogroup CoreUnityEditor
    *@{*/
    /// <summary>
    /// Редактор компонента трансформации с поддержкой стиля Unity 7 (цветные оси X/Y/Z, переключатель Local/World) и утилит Lotus
    /// </summary>
    [CustomEditor(typeof(Transform))]
    [CanEditMultipleObjects]
    public class InspectorTransformEditor : UnityEditor.Editor
    {
        #region Enums
        /// <summary>
        /// Режим пространства координат
        /// </summary>
        private enum TransformSpaceMode
        {
            Local = 0,
            World = 1
        }
        #endregion

        #region Constants
        private const string PREFS_SPACE_MODE = "Lotus.InspectorTransformEditor.SpaceMode";
        private const string PREFS_STEP_MOVE = "Lotus.InspectorTransformEditor.ShowStepMove";
        private const string PREFS_STEP_VALUE = "Lotus.InspectorTransformEditor.StepValue";

        /// <summary>
        /// Минимальная ширина области значений поля
        /// </summary>
        private const float FIELD_WIDTH = 212.0f;

        /// <summary>
        /// Расстояние между ячейками осей X / Y / Z
        /// </summary>
        private const float AXIS_SPACING = 4.0f;

        /// <summary>
        /// Максимальное рекомендуемое значение мировой позиции
        /// </summary>
        private const float MAX_VALUE_POS = 100000.0f;

        private static readonly GUIContent ContentPositionLocal = new("Position", "Локальная позиция объекта относительно родителя");
        private static readonly GUIContent ContentPositionWorld = new("Position", "Мировая позиция объекта в глобальных координатах");

        private static readonly GUIContent ContentRotationLocal = new("Rotation", "Локальный поворот объекта относительно родителя (углы Эйлера)");
        private static readonly GUIContent ContentRotationWorld = new("Rotation", "Мировой поворот объекта в глобальных координатах (углы Эйлера)");

        private static readonly GUIContent ContentScaleLocal = new("Scale", "Локальный масштаб объекта относительно родителя");
        private static readonly GUIContent ContentScaleWorld = new("Scale (Lossy)", "Результирующий мировой масштаб объекта (только чтение при наличии родителя)");

        private static readonly GUIContent ContentButtonZero = new("X", "Сбросить значение по умолчанию");
        private static readonly GUIContent ContentStepLabel = new("Step", "Размер шага для пошагового смещения по осям");

        private static readonly GUIContent[] SpaceToolbarLabels =
        {
            new("Local", "Редактирование трансформации в локальных координатах родителя"),
            new("World", "Редактирование трансформации в мировых координатах сцены")
        };

        // Цветные метки осей в стиле Unity 7 (X - красный, Y - зелёный, Z - синий)
        private static readonly GUIContent[] ColoredAxisLabels =
        {
            new("<color=#E64C4C><b>X</b></color>"),
            new("<color=#59C24C><b>Y</b></color>"),
            new("<color=#4C94E6><b>Z</b></color>")
        };

        private static readonly string WarningTextPos =
            "Due to floating-point precision limitations, it is recommended to bring the world coordinates of the GameObject within a smaller range.";
        #endregion

        #region Fields
        protected Transform _transform;
        protected Transform[] _transforms = Array.Empty<Transform>();

        protected SerializedProperty _positionProperty;
        protected SerializedProperty _rotationProperty;
        protected SerializedProperty _scaleProperty;

        protected bool _showStepMove;
        protected Vector3 _stepMove = Vector3.one;
        private TransformSpaceMode _spaceMode = TransformSpaceMode.Local;

        private Rect _lastVectorControlRect;
        private static GUIStyle _coloredAxisLabelStyle;
        private readonly float[] _axisBuffer = new float[3];
        #endregion

        #region Unity events
        /// <summary>
        /// Инициализация инспектора при выделении объекта
        /// </summary>
        public void OnEnable()
        {
            _transform = target as Transform;
            _transforms = new Transform[targets.Length];
            for (var i = 0; i < targets.Length; i++)
            {
                _transforms[i] = targets[i] as Transform;
            }

            _positionProperty = serializedObject.FindProperty("m_LocalPosition");
            _rotationProperty = serializedObject.FindProperty("m_LocalRotation");
            _scaleProperty = serializedObject.FindProperty("m_LocalScale");

            _spaceMode = (TransformSpaceMode)EditorPrefs.GetInt(PREFS_SPACE_MODE, (int)TransformSpaceMode.Local);
            _showStepMove = EditorPrefs.GetBool(PREFS_STEP_MOVE, false);

            var stepVal = EditorPrefs.GetFloat(PREFS_STEP_VALUE, 1.0f);
            _stepMove = new Vector3(stepVal, stepVal, stepVal);
        }

        /// <summary>
        /// Отрисовка пользовательского инспектора Transform
        /// </summary>
        public override void OnInspectorGUI()
        {
            if (_transform == null)
            {
                return;
            }

            EnsureStyles();

            var prevWideMode = EditorGUIUtility.wideMode;
            var prevLabelWidth = EditorGUIUtility.labelWidth;

            try
            {
                EditorGUIUtility.wideMode = true;
                if (EditorGUIUtility.currentViewWidth - EditorGUIUtility.labelWidth < FIELD_WIDTH)
                {
                    EditorGUIUtility.labelWidth = Mathf.Max(60f, EditorGUIUtility.currentViewWidth - FIELD_WIDTH);
                }

                serializedObject.Update();

                DrawHeaderToolbar();

                PositionPropertyField();
                if (_showStepMove)
                {
                    DrawStepMoveButtonsRow();
                }

                RotationPropertyField();
                ScalePropertyField();

                DrawStepMoveSettingsRow();
                DrawInfoAndValidation();

                serializedObject.ApplyModifiedProperties();
            }
            finally
            {
                EditorGUIUtility.wideMode = prevWideMode;
                EditorGUIUtility.labelWidth = prevLabelWidth;
            }
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Установка стилей для осей X/Y/Z
        /// </summary>
        private static void EnsureStyles()
        {
            if (_coloredAxisLabelStyle == null)
            {
                _coloredAxisLabelStyle = new GUIStyle(EditorStyles.miniLabel)
                {
                    richText = true,
                    alignment = TextAnchor.MiddleCenter,
                    padding = new RectOffset(0, 0, 0, 0),
                    margin = new RectOffset(0, 0, 0, 0)
                };
            }
        }

        /// <summary>
        /// Проверка на выход мировой позиции за рекомендуемые пределы точности float
        /// </summary>
        /// <param name="position">Позиция для проверки</param>
        /// <returns>true, если позиция в пределах рекомендуемых пределов точности float, иначе false</returns>
        private bool ValidatePosition(Vector3 position)
        {
            return Mathf.Abs(position.x) <= MAX_VALUE_POS &&
                   Mathf.Abs(position.y) <= MAX_VALUE_POS &&
                   Mathf.Abs(position.z) <= MAX_VALUE_POS;
        }

        /// <summary>
        /// Установка нулевой позиции с поддержкой Undo и режима Local/World
        /// </summary>
        /// <remarks>
        /// Сбрасывает позицию объектов на нулевую с поддержкой Undo и режима Local/World
        /// </remarks>
        private void SetPositionZero()
        {
            Undo.RecordObjects(_transforms, "Reset Position");

            for (var i = 0; i < _transforms.Length; i++)
            {
                if (_transforms[i] == null)
                {
                    continue;
                }

                if (_spaceMode == TransformSpaceMode.Local)
                {
                    _transforms[i].localPosition = Vector3.zero;
                }
                else
                {
                    _transforms[i].position = Vector3.zero;
                }

                EditorUtility.SetDirty(_transforms[i]);
            }

            _positionProperty.serializedObject.SetIsDifferentCacheDirty();
        }

        /// <summary>
        /// Смещение объектов на указанный шаг с поддержкой Undo и режима Local/World
        /// </summary>
        /// <param name="x">Смещение по оси X</param>
        /// <param name="y">Смещение по оси Y</param>
        /// <param name="z">Смещение по оси Z</param>
        private void OffsetPosition(float x, float y, float z)
        {
            Undo.RecordObjects(_transforms, "Step Move Position");
            var delta = new Vector3(x, y, z);

            for (var i = 0; i < _transforms.Length; i++)
            {
                if (_transforms[i] == null)
                {
                    continue;
                }

                if (_spaceMode == TransformSpaceMode.Local)
                {
                    _transforms[i].localPosition += delta;
                }
                else
                {
                    _transforms[i].position += delta;
                }

                EditorUtility.SetDirty(_transforms[i]);
            }

            _positionProperty.serializedObject.SetIsDifferentCacheDirty();
        }

        /// <summary>
        /// Сброс вращения объектов на нулевое значение с поддержкой Undo и режима Local/World
        /// </summary>
        /// <remarks>
        /// Сбрасывает вращение объектов на нулевое значение с поддержкой Undo и режима Local/World
        /// </remarks>
        private void SetRotationZero()
        {
            Undo.RecordObjects(_transforms, "Reset Rotation");

            for (var i = 0; i < _transforms.Length; i++)
            {
                if (_transforms[i] == null)
                {
                    continue;
                }

                if (_spaceMode == TransformSpaceMode.Local)
                {
                    _transforms[i].localRotation = Quaternion.identity;
                }
                else
                {
                    _transforms[i].rotation = Quaternion.identity;
                }

                EditorUtility.SetDirty(_transforms[i]);
            }

            _rotationProperty.serializedObject.SetIsDifferentCacheDirty();
        }

        /// <summary>
        /// Установка масштаба объектов на единичный значение с поддержкой Undo и режима Local/World
        /// </summary>
        /// <remarks>
        /// Устанавливает масштаб объектов на единичный значение с поддержкой Undo и режима Local/World
        /// </remarks>
        private void SetScaleOne()
        {
            Undo.RecordObjects(_transforms, "Reset Scale");

            for (var i = 0; i < _transforms.Length; i++)
            {
                if (_transforms[i] == null)
                {
                    continue;
                }

                _transforms[i].localScale = Vector3.one;
                EditorUtility.SetDirty(_transforms[i]);
            }

            _scaleProperty.serializedObject.SetIsDifferentCacheDirty();
        }
        #endregion

        #region Draw methods
        /// <summary>
        /// Шапка инспектора с переключателем пространства координат Local / World
        /// </summary>
        private void DrawHeaderToolbar()
        {
            EditorGUILayout.BeginHorizontal();
            {
                EditorGUILayout.LabelField("Custom Inspector Lotus", EditorStyles.centeredGreyMiniLabel);

                EditorGUI.BeginChangeCheck();
                var newMode = (TransformSpaceMode)GUILayout.Toolbar(
                    (int)_spaceMode,
                    SpaceToolbarLabels,
                    EditorStyles.miniButton,
                    GUILayout.Width(110f));

                if (EditorGUI.EndChangeCheck())
                {
                    _spaceMode = newMode;
                    EditorPrefs.SetInt(PREFS_SPACE_MODE, (int)_spaceMode);
                }
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(2f);
        }

        /// <summary>
        /// Редактор свойства позиции игрового объекта (Local / World + цветные оси)
        /// </summary>
        protected void PositionPropertyField()
        {
            var isLocal = _spaceMode == TransformSpaceMode.Local;
            var label = isLocal ? ContentPositionLocal : ContentPositionWorld;
            var basePos = isLocal ? _transform.localPosition : _transform.position;

            var mixedX = false;
            var mixedY = false;
            var mixedZ = false;
            for (var i = 1; i < _transforms.Length; i++)
            {
                if (_transforms[i] == null)
                {
                    continue;
                }

                var otherPos = isLocal ? _transforms[i].localPosition : _transforms[i].position;
                if (!Mathf.Approximately(basePos.x, otherPos.x)) mixedX = true;
                if (!Mathf.Approximately(basePos.y, otherPos.y)) mixedY = true;
                if (!Mathf.Approximately(basePos.z, otherPos.z)) mixedZ = true;
            }

            EditorGUILayout.BeginHorizontal();
            {
                if (DrawColoredVector3Field(label, basePos, mixedX, mixedY, mixedZ, out var newPos, out var controlRect))
                {
                    Undo.RecordObjects(_transforms, "Position Changed");
                    for (var i = 0; i < _transforms.Length; i++)
                    {
                        if (_transforms[i] == null)
                        {
                            continue;
                        }

                        var current = isLocal ? _transforms[i].localPosition : _transforms[i].position;
                        if (!mixedX || !Mathf.Approximately(basePos.x, newPos.x)) current.x = newPos.x;
                        if (!mixedY || !Mathf.Approximately(basePos.y, newPos.y)) current.y = newPos.y;
                        if (!mixedZ || !Mathf.Approximately(basePos.z, newPos.z)) current.z = newPos.z;

                        if (isLocal)
                        {
                            _transforms[i].localPosition = current;
                        }
                        else
                        {
                            _transforms[i].position = current;
                        }

                        EditorUtility.SetDirty(_transforms[i]);
                    }

                    _positionProperty.serializedObject.SetIsDifferentCacheDirty();
                }

                if (controlRect.width > 0f)
                {
                    _lastVectorControlRect = controlRect;
                }

                if (GUILayout.Button(ContentButtonZero, EditorStyles.miniButtonRight, GUILayout.Width(XInspectorViewParams.BUTTON_MINI_WIDTH)))
                {
                    SetPositionZero();
                }
            }
            EditorGUILayout.EndHorizontal();
        }

        /// <summary>
        /// Отрисовка кнопок пошагового смещения строго под каждой соответствующей ячейкой X / Y / Z
        /// </summary>
        private void DrawStepMoveButtonsRow()
        {
            var rowRect = EditorGUILayout.GetControlRect(false, EditorGUIUtility.singleLineHeight);
            if (_lastVectorControlRect.width <= 0f)
            {
                return;
            }

            var cellWidth = (_lastVectorControlRect.width - AXIS_SPACING * 2f) / 3f;
            var halfWidth = cellWidth * 0.5f;

            for (var axis = 0; axis < 3; axis++)
            {
                var cellX = _lastVectorControlRect.x + axis * (cellWidth + AXIS_SPACING);
                var leftRect = new Rect(cellX, rowRect.y, halfWidth, rowRect.height);
                var rightRect = new Rect(cellX + halfWidth, rowRect.y, halfWidth, rowRect.height);

                if (GUI.Button(leftRect, XStringHelper.TriangleLeft, EditorStyles.miniButtonLeft))
                {
                    if (axis == 0) OffsetPosition(-_stepMove.x, 0f, 0f);
                    else if (axis == 1) OffsetPosition(0f, -_stepMove.y, 0f);
                    else OffsetPosition(0f, 0f, -_stepMove.z);
                }

                if (GUI.Button(rightRect, XStringHelper.TriangleRight, EditorStyles.miniButtonRight))
                {
                    if (axis == 0) OffsetPosition(_stepMove.x, 0f, 0f);
                    else if (axis == 1) OffsetPosition(0f, _stepMove.y, 0f);
                    else OffsetPosition(0f, 0f, _stepMove.z);
                }
            }
        }

        /// <summary>
        /// Редактор свойства вращения игрового объекта (Local / World + цветные оси)
        /// </summary>
        protected void RotationPropertyField()
        {
            var isLocal = _spaceMode == TransformSpaceMode.Local;
            var label = isLocal ? ContentRotationLocal : ContentRotationWorld;
            var baseEuler = isLocal ? _transform.localEulerAngles : _transform.eulerAngles;

            var mixedX = false;
            var mixedY = false;
            var mixedZ = false;
            for (var i = 1; i < _transforms.Length; i++)
            {
                if (_transforms[i] == null)
                {
                    continue;
                }

                var otherEuler = isLocal ? _transforms[i].localEulerAngles : _transforms[i].eulerAngles;
                if (!Mathf.Approximately(baseEuler.x, otherEuler.x)) mixedX = true;
                if (!Mathf.Approximately(baseEuler.y, otherEuler.y)) mixedY = true;
                if (!Mathf.Approximately(baseEuler.z, otherEuler.z)) mixedZ = true;
            }

            EditorGUILayout.BeginHorizontal();
            {
                if (DrawColoredVector3Field(label, baseEuler, mixedX, mixedY, mixedZ, out var newEuler, out _))
                {
                    Undo.RecordObjects(_transforms, "Rotation Changed");
                    for (var i = 0; i < _transforms.Length; i++)
                    {
                        if (_transforms[i] == null)
                        {
                            continue;
                        }

                        var current = isLocal ? _transforms[i].localEulerAngles : _transforms[i].eulerAngles;
                        if (!mixedX || !Mathf.Approximately(baseEuler.x, newEuler.x)) current.x = newEuler.x;
                        if (!mixedY || !Mathf.Approximately(baseEuler.y, newEuler.y)) current.y = newEuler.y;
                        if (!mixedZ || !Mathf.Approximately(baseEuler.z, newEuler.z)) current.z = newEuler.z;

                        if (isLocal)
                        {
                            _transforms[i].localEulerAngles = current;
                        }
                        else
                        {
                            _transforms[i].eulerAngles = current;
                        }

                        EditorUtility.SetDirty(_transforms[i]);
                    }

                    _rotationProperty.serializedObject.SetIsDifferentCacheDirty();
                }

                if (GUILayout.Button(ContentButtonZero, EditorStyles.miniButtonRight, GUILayout.Width(XInspectorViewParams.BUTTON_MINI_WIDTH)))
                {
                    SetRotationZero();
                }
            }
            EditorGUILayout.EndHorizontal();
        }

        /// <summary>
        /// Редактор свойства масштаба игрового объекта (Local / Lossy World + цветные оси)
        /// </summary>
        protected void ScalePropertyField()
        {
            var isLocal = _spaceMode == TransformSpaceMode.Local;
            var hasParent = _transform.parent != null;
            var isWorldReadOnly = !isLocal && hasParent;

            var label = isLocal ? ContentScaleLocal : ContentScaleWorld;
            var baseScale = isLocal ? _transform.localScale : _transform.lossyScale;

            var mixedX = false;
            var mixedY = false;
            var mixedZ = false;
            for (var i = 1; i < _transforms.Length; i++)
            {
                if (_transforms[i] == null)
                {
                    continue;
                }

                var otherScale = isLocal ? _transforms[i].localScale : _transforms[i].lossyScale;
                if (!Mathf.Approximately(baseScale.x, otherScale.x)) mixedX = true;
                if (!Mathf.Approximately(baseScale.y, otherScale.y)) mixedY = true;
                if (!Mathf.Approximately(baseScale.z, otherScale.z)) mixedZ = true;
            }

            EditorGUILayout.BeginHorizontal();
            {
                using (new EditorGUI.DisabledScope(isWorldReadOnly))
                {
                    if (DrawColoredVector3Field(label, baseScale, mixedX, mixedY, mixedZ, out var newScale, out _))
                    {
                        Undo.RecordObjects(_transforms, "Scale Changed");
                        for (var i = 0; i < _transforms.Length; i++)
                        {
                            if (_transforms[i] == null)
                            {
                                continue;
                            }

                            var current = _transforms[i].localScale;
                            if (!mixedX || !Mathf.Approximately(baseScale.x, newScale.x)) current.x = newScale.x;
                            if (!mixedY || !Mathf.Approximately(baseScale.y, newScale.y)) current.y = newScale.y;
                            if (!mixedZ || !Mathf.Approximately(baseScale.z, newScale.z)) current.z = newScale.z;

                            _transforms[i].localScale = current;
                            EditorUtility.SetDirty(_transforms[i]);
                        }

                        _scaleProperty.serializedObject.SetIsDifferentCacheDirty();
                    }

                    if (GUILayout.Button(ContentButtonZero, EditorStyles.miniButtonRight, GUILayout.Width(XInspectorViewParams.BUTTON_MINI_WIDTH)))
                    {
                        SetScaleOne();
                    }
                }
            }
            EditorGUILayout.EndHorizontal();
        }

        /// <summary>
        /// Отрисовка Vector3 с цветными подписями осей X/Y/Z в стиле Unity 7 и индивидуальным MixedValue по каждой оси
        /// </summary>
        /// <param name="label">Текстовое содержимое для подписи</param>
        /// <param name="value">Значение вектора для отображения</param>
        /// <param name="mixedX">true, если значение оси X смешано</param>
        /// <param name="mixedY">true, если значение оси Y смешано</param>
        /// <param name="mixedZ">true, если значение оси Z смешано</param>
        /// <param name="result">Результирующее значение вектора</param>
        /// <param name="outControlRect">Выходной прямоугольник для контроля</param>
        /// <returns>true, если значение вектора изменилось, иначе false</returns>
        private bool DrawColoredVector3Field(
            GUIContent label,
            Vector3 value,
            bool mixedX,
            bool mixedY,
            bool mixedZ,
            out Vector3 result,
            out Rect outControlRect)
        {
            result = value;
            var changed = false;

            var totalRect = EditorGUILayout.GetControlRect(true, EditorGUIUtility.singleLineHeight);
            var controlRect = EditorGUI.PrefixLabel(totalRect, label);
            outControlRect = controlRect;

            var prevIndent = EditorGUI.indentLevel;
            EditorGUI.indentLevel = 0;

            const float axisLabelWidth = 13f;
            var fieldWidth = (controlRect.width - AXIS_SPACING * 2f) / 3f;

            _axisBuffer[0] = value.x;
            _axisBuffer[1] = value.y;
            _axisBuffer[2] = value.z;

            var mixedFlags = new[] { mixedX, mixedY, mixedZ };

            for (var axis = 0; axis < 3; axis++)
            {
                var cellRect = new Rect(
                    controlRect.x + axis * (fieldWidth + AXIS_SPACING),
                    controlRect.y,
                    fieldWidth,
                    controlRect.height);

                var labelRect = new Rect(cellRect.x, cellRect.y, axisLabelWidth, cellRect.height);
                var inputRect = new Rect(cellRect.x + axisLabelWidth, cellRect.y, Mathf.Max(10f, cellRect.width - axisLabelWidth), cellRect.height);

                var controlId = GUIUtility.GetControlID(FocusType.Passive, labelRect);
                EditorGUI.HandlePrefixLabel(cellRect, labelRect, GUIContent.none, controlId);
                GUI.Label(labelRect, ColoredAxisLabels[axis], _coloredAxisLabelStyle);

                EditorGUI.showMixedValue = mixedFlags[axis];
                EditorGUI.BeginChangeCheck();
                var updated = EditorGUI.FloatField(inputRect, _axisBuffer[axis]);
                if (EditorGUI.EndChangeCheck())
                {
                    _axisBuffer[axis] = updated;
                    changed = true;
                }
            }

            EditorGUI.showMixedValue = false;
            EditorGUI.indentLevel = prevIndent;

            if (changed)
            {
                result = new Vector3(_axisBuffer[0], _axisBuffer[1], _axisBuffer[2]);
            }

            return changed;
        }

        /// <summary>
        /// Строка включения пошагового смещения и настройки величины шага
        /// </summary>
        /// <remarks>
        /// Отрисовывает строку включения пошагового смещения и настройки величины шага
        /// </remarks>
        private void DrawStepMoveSettingsRow()
        {
            EditorGUILayout.BeginHorizontal();
            {
                EditorGUI.BeginChangeCheck();
                var newShowStep = XEditorInspector.PropertyBoolean("Step move", _showStepMove);
                if (EditorGUI.EndChangeCheck())
                {
                    _showStepMove = newShowStep;
                    EditorPrefs.SetBool(PREFS_STEP_MOVE, _showStepMove);
                }

                if (_showStepMove)
                {
                    GUILayout.FlexibleSpace();
                    EditorGUILayout.LabelField(ContentStepLabel, GUILayout.Width(32f));
                    EditorGUI.BeginChangeCheck();
                    var stepScalar = EditorGUILayout.FloatField(_stepMove.x, GUILayout.Width(52f));
                    if (EditorGUI.EndChangeCheck())
                    {
                        stepScalar = Mathf.Max(0.001f, stepScalar);
                        _stepMove = new Vector3(stepScalar, stepScalar, stepScalar);
                        EditorPrefs.SetFloat(PREFS_STEP_VALUE, stepScalar);
                    }
                }
            }
            EditorGUILayout.EndHorizontal();
        }

        /// <summary>
        /// Отрисовка сводной информации (Sibling Index, World Position, Lossy Scale) и предупреждения о больших координатах
        /// </summary>
        private void DrawInfoAndValidation()
        {
            var text = $"I: {_transform.GetSiblingIndex()}, WP: {_transform.position}, LS: {_transform.lossyScale}";
            EditorGUILayout.HelpBox(text, MessageType.None);

            if (!ValidatePosition(_transform.position))
            {
                EditorGUILayout.HelpBox(WarningTextPos, MessageType.Warning);
            }
        }
        #endregion
    }
    /**@}*/
}
#endif
