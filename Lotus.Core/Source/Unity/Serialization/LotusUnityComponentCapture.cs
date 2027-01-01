#if UNITY_2017_1_OR_NEWER
using System;
using System.Collections.Generic;
using System.Text.Json;

using UnityEngine;
using UnityEngine.UI;

namespace Lotus.Core.Serialization
{
    /** \addtogroup CoreSerialization
     * @{
     */

    /// <summary>
    /// Runtime-состояние компонента <see cref="Renderer"/>.
    /// </summary>
    public sealed class UnityRendererState
    {
        /// <summary>
        /// Включён ли рендерер.
        /// </summary>
        public bool Enabled { get; set; } = true;

        /// <summary>
        /// Режим отбрасывания теней.
        /// </summary>
        public int ShadowCastingMode { get; set; }

        /// <summary>
        /// Принимает ли рендерер тени.
        /// </summary>
        public bool ReceiveShadows { get; set; } = true;
    }

    /// <summary>
    /// Runtime-состояние компонента <see cref="Light"/>.
    /// </summary>
    public sealed class UnityLightState
    {
        /// <summary>
        /// Включён ли источник света.
        /// </summary>
        public bool Enabled { get; set; } = true;

        /// <summary>
        /// Цвет света.
        /// </summary>
        public Color Color { get; set; } = Color.white;

        /// <summary>
        /// Интенсивность света.
        /// </summary>
        public float Intensity { get; set; } = 1f;

        /// <summary>
        /// Дальность света.
        /// </summary>
        public float Range { get; set; } = 10f;

        /// <summary>
        /// Угол пятна прожектора.
        /// </summary>
        public float SpotAngle { get; set; } = 30f;
    }

    /// <summary>
    /// Runtime-состояние компонента <see cref="Camera"/>.
    /// </summary>
    public sealed class UnityCameraState
    {
        /// <summary>
        /// Включена ли камера.
        /// </summary>
        public bool Enabled { get; set; } = true;

        /// <summary>
        /// Поле зрения.
        /// </summary>
        public float FieldOfView { get; set; } = 60f;

        /// <summary>
        /// Ближняя плоскость отсечения.
        /// </summary>
        public float NearClipPlane { get; set; } = 0.3f;

        /// <summary>
        /// Дальняя плоскость отсечения.
        /// </summary>
        public float FarClipPlane { get; set; } = 1000f;

        /// <summary>
        /// Ортографическая ли камера.
        /// </summary>
        public bool Orthographic { get; set; }

        /// <summary>
        /// Ортографический размер.
        /// </summary>
        public float OrthographicSize { get; set; } = 5f;
    }

    /// <summary>
    /// Runtime-состояние физического тела.
    /// </summary>
    public sealed class UnityRigidbodyState
    {
        /// <summary>
        /// Масса тела.
        /// </summary>
        public float Mass { get; set; } = 1f;

        /// <summary>
        /// Линейное демпфирование.
        /// </summary>
        public float LinearDamping { get; set; }

        /// <summary>
        /// Угловое демпфирование.
        /// </summary>
        public float AngularDamping { get; set; } = 0.05f;

        /// <summary>
        /// Используется ли гравитация.
        /// </summary>
        public bool UseGravity { get; set; } = true;

        /// <summary>
        /// Масштаб гравитации для двухмерного тела.
        /// </summary>
        public float GravityScale { get; set; } = 1f;

        /// <summary>
        /// Является ли тело кинематическим.
        /// </summary>
        public bool IsKinematic { get; set; }

        /// <summary>
        /// Ограничения движения.
        /// </summary>
        public int Constraints { get; set; }
    }

    /// <summary>
    /// Runtime-состояние коллайдера.
    /// </summary>
    public sealed class UnityColliderState
    {
        /// <summary>
        /// Включён ли коллайдер.
        /// </summary>
        public bool Enabled { get; set; } = true;

        /// <summary>
        /// Является ли коллайдер триггером.
        /// </summary>
        public bool IsTrigger { get; set; }

        /// <summary>
        /// Центр трёхмерного коллайдера.
        /// </summary>
        public Vector3 Center { get; set; }

        /// <summary>
        /// Смещение двухмерного коллайдера.
        /// </summary>
        public Vector2 Offset { get; set; }

        /// <summary>
        /// Размер коллайдера.
        /// </summary>
        public Vector3 Size { get; set; } = Vector3.one;

        /// <summary>
        /// Радиус коллайдера.
        /// </summary>
        public float Radius { get; set; } = 0.5f;

        /// <summary>
        /// Высота капсулы или контроллера персонажа.
        /// </summary>
        public float Height { get; set; } = 2f;

        /// <summary>
        /// Направление капсулы.
        /// </summary>
        public int Direction { get; set; } = 1;

        /// <summary>
        /// Выпуклый ли сеточный коллайдер.
        /// </summary>
        public bool Convex { get; set; }
    }

    /// <summary>
    /// Runtime-состояние физического сочленения.
    /// </summary>
    public sealed class UnityJointState
    {
        /// <summary>
        /// Разрешено ли столкновение связанных тел.
        /// </summary>
        public bool EnableCollision { get; set; }

        /// <summary>
        /// Сила разрыва.
        /// </summary>
        public float BreakForce { get; set; } = float.PositiveInfinity;

        /// <summary>
        /// Крутящий момент разрыва.
        /// </summary>
        public float BreakTorque { get; set; } = float.PositiveInfinity;

        /// <summary>
        /// Идентификатор связанной сущности или 0.
        /// </summary>
        public long ConnectedEntityId { get; set; }
    }

    /// <summary>
    /// Runtime-состояние компонента <see cref="AudioSource"/>.
    /// </summary>
    public sealed class UnityAudioSourceState
    {
        /// <summary>
        /// Включён ли источник звука.
        /// </summary>
        public bool Enabled { get; set; } = true;

        /// <summary>
        /// Выключен ли звук.
        /// </summary>
        public bool Mute { get; set; }

        /// <summary>
        /// Громкость.
        /// </summary>
        public float Volume { get; set; } = 1f;

        /// <summary>
        /// Высота тона.
        /// </summary>
        public float Pitch { get; set; } = 1f;

        /// <summary>
        /// Зациклено ли воспроизведение.
        /// </summary>
        public bool Loop { get; set; }
    }

    /// <summary>
    /// Runtime-состояние компонента <see cref="AudioListener"/>.
    /// </summary>
    public sealed class UnityAudioListenerState
    {
        /// <summary>
        /// Включён ли слушатель.
        /// </summary>
        public bool Enabled { get; set; } = true;
    }

    /// <summary>
    /// Runtime-состояние компонента <see cref="RectTransform"/>.
    /// </summary>
    public sealed class UnityRectTransformState
    {
        /// <summary>
        /// Минимальный якорь.
        /// </summary>
        public Vector2 AnchorMin { get; set; }

        /// <summary>
        /// Максимальный якорь.
        /// </summary>
        public Vector2 AnchorMax { get; set; } = Vector2.one;

        /// <summary>
        /// Точка опоры.
        /// </summary>
        public Vector2 Pivot { get; set; } = new(0.5f, 0.5f);

        /// <summary>
        /// Размер прямоугольника.
        /// </summary>
        public Vector2 SizeDelta { get; set; }

        /// <summary>
        /// Смещение относительно якорей.
        /// </summary>
        public Vector2 AnchoredPosition { get; set; }
    }

    /// <summary>
    /// Runtime-состояние компонента <see cref="Canvas"/>.
    /// </summary>
    public sealed class UnityCanvasState
    {
        /// <summary>
        /// Включён ли холст.
        /// </summary>
        public bool Enabled { get; set; } = true;
    }

    /// <summary>
    /// Runtime-состояние компонента <see cref="CanvasGroup"/>.
    /// </summary>
    public sealed class UnityCanvasGroupState
    {
        /// <summary>
        /// Прозрачность группы.
        /// </summary>
        public float Alpha { get; set; } = 1f;

        /// <summary>
        /// Доступна ли группа для взаимодействия.
        /// </summary>
        public bool Interactable { get; set; } = true;

        /// <summary>
        /// Блокирует ли группа лучи.
        /// </summary>
        public bool BlocksRaycasts { get; set; } = true;

        /// <summary>
        /// Игнорирует ли группа родительские группы.
        /// </summary>
        public bool IgnoreParentGroups { get; set; }
    }

    /// <summary>
    /// Runtime-состояние графического элемента интерфейса.
    /// </summary>
    public sealed class UnityGraphicState
    {
        /// <summary>
        /// Включён ли элемент.
        /// </summary>
        public bool Enabled { get; set; } = true;

        /// <summary>
        /// Цвет элемента.
        /// </summary>
        public Color Color { get; set; } = Color.white;

        /// <summary>
        /// Принимает ли элемент лучи.
        /// </summary>
        public bool RaycastTarget { get; set; } = true;
    }

    /// <summary>
    /// Захват и восстановление runtime-состояния системных компонентов Unity.
    /// </summary>
    public static class XUnityComponentCapture
    {
        #region Const
        /// <summary>
        /// Префикс ключа системного компонента в снимке сцены.
        /// </summary>
        public const string KeyPrefix = "Unity.";
        #endregion

        #region Static methods
        /// <summary>
        /// Проверяет, что ключ принадлежит системному компоненту Unity.
        /// </summary>
        /// <param name="componentKey">Ключ компонента.</param>
        /// <returns><c>true</c>, если ключ системный.</returns>
        public static bool IsUnityComponentKey(string componentKey)
        {
            return !string.IsNullOrEmpty(componentKey) &&
                   componentKey.StartsWith(KeyPrefix, StringComparison.Ordinal);
        }

        /// <summary>
        /// Добавляет в снимок runtime-состояние системных компонентов по флагам сущности.
        /// </summary>
        /// <param name="entity">Сущность сцены.</param>
        /// <param name="snapshot">Снимок сущности.</param>
        /// <param name="serializeState">Функция записи состояния в JSON.</param>
        /// <param name="context">Контекст текущей операции сериализации.</param>
        public static void Capture(
            LotusSerializableEntity entity,
            SceneEntitySnapshot snapshot,
            Func<object?, JsonElement> serializeState,
            SerializationContext context)
        {
            ArgumentNullException.ThrowIfNull(entity);
            ArgumentNullException.ThrowIfNull(snapshot);
            ArgumentNullException.ThrowIfNull(serializeState);
            ArgumentNullException.ThrowIfNull(context);

            var volume = entity.SerializationVolume;
            if (volume == TSceneSerializationVolume.None || volume == TSceneSerializationVolume.Transform)
            {
                return;
            }

            var components = entity.GetComponents<Component>();
            var typeCounts = new Dictionary<Type, int>();
            for (var i = 0; i < components.Length; i++)
            {
                var component = components[i];
                if (component == null || !TryGetVolume(component, out var componentVolume))
                {
                    continue;
                }

                if ((volume & componentVolume) == 0)
                {
                    continue;
                }

                var state = CaptureState(component, context);
                if (state == null)
                {
                    continue;
                }

                var type = component.GetType();
                typeCounts.TryGetValue(type, out var index);
                typeCounts[type] = index + 1;
                snapshot.Components.Add(new SceneComponentSnapshot
                {
                    ComponentKey = BuildKey(type, index),
                    State = serializeState(state)
                });
            }
        }

        /// <summary>
        /// Восстанавливает runtime-состояние существующего системного компонента.
        /// </summary>
        /// <param name="entity">Сущность сцены.</param>
        /// <param name="componentKey">Ключ компонента.</param>
        /// <param name="stateElement">JSON-состояние компонента.</param>
        /// <param name="options">Настройки JSON-сериализатора.</param>
        /// <param name="context">Контекст текущей операции десериализации.</param>
        /// <returns><c>true</c>, если компонент найден и состояние применено.</returns>
        public static bool Restore(
            LotusSerializableEntity entity,
            string componentKey,
            JsonElement stateElement,
            JsonSerializerOptions options,
            SerializationContext context)
        {
            ArgumentNullException.ThrowIfNull(entity);
            ArgumentNullException.ThrowIfNull(options);
            ArgumentNullException.ThrowIfNull(context);

            if (!TryParseKey(componentKey, out var typeName, out var index))
            {
                return false;
            }

            var component = FindComponent(entity, typeName, index);
            if (component == null)
            {
                return false;
            }

            RestoreState(component, stateElement, options, context);
            return true;
        }
        #endregion

        #region Private methods
        private static string BuildKey(Type type, int index)
        {
            return KeyPrefix + type.Name + ":" + index;
        }

        private static bool TryParseKey(string componentKey, out string typeName, out int index)
        {
            typeName = string.Empty;
            index = 0;
            if (!IsUnityComponentKey(componentKey))
            {
                return false;
            }

            var payload = componentKey.Substring(KeyPrefix.Length);
            var separator = payload.LastIndexOf(':');
            if (separator <= 0 || separator == payload.Length - 1)
            {
                typeName = payload;
                return !string.IsNullOrEmpty(typeName);
            }

            typeName = payload.Substring(0, separator);
            return int.TryParse(payload.Substring(separator + 1), out index) && index >= 0;
        }

        private static Component? FindComponent(LotusSerializableEntity entity, string typeName, int index)
        {
            var components = entity.GetComponents<Component>();
            var current = 0;
            for (var i = 0; i < components.Length; i++)
            {
                var component = components[i];
                if (component == null ||
                    !string.Equals(component.GetType().Name, typeName, StringComparison.Ordinal))
                {
                    continue;
                }

                if (current == index)
                {
                    return component;
                }

                current++;
            }

            return null;
        }

        private static bool TryGetVolume(Component component, out TSceneSerializationVolume volume)
        {
            switch (component)
            {
                case LotusSerializableEntity:
                case Transform when component is not RectTransform:
                case MeshFilter:
                case SkinnedMeshRenderer:
                    volume = component is SkinnedMeshRenderer
                        ? TSceneSerializationVolume.Renderer
                        : TSceneSerializationVolume.None;
                    return volume != TSceneSerializationVolume.None;
                case RectTransform:
                    volume = TSceneSerializationVolume.UI;
                    return true;
                case Camera:
                    volume = TSceneSerializationVolume.Camera;
                    return true;
                case Light:
                    volume = TSceneSerializationVolume.Light;
                    return true;
                case Renderer:
                    volume = TSceneSerializationVolume.Renderer;
                    return true;
                case Joint:
                    volume = TSceneSerializationVolume.Joint3D;
                    return true;
                case Joint2D:
                    volume = TSceneSerializationVolume.Joint2D;
                    return true;
                case Rigidbody:
                    volume = TSceneSerializationVolume.Physics3D;
                    return true;
                case Rigidbody2D:
                    volume = TSceneSerializationVolume.Physics2D;
                    return true;
                case Collider:
                    volume = TSceneSerializationVolume.Collider3D;
                    return true;
                case Collider2D:
                    volume = TSceneSerializationVolume.Collider2D;
                    return true;
                case AudioSource:
                case AudioListener:
                    volume = TSceneSerializationVolume.Audio;
                    return true;
                case Canvas:
                case CanvasGroup:
                case Graphic:
                    volume = TSceneSerializationVolume.UI;
                    return true;
                default:
                    volume = TSceneSerializationVolume.None;
                    return false;
            }
        }

        private static object? CaptureState(Component component, SerializationContext context)
        {
            switch (component)
            {
                case RectTransform rectTransform:
                    return new UnityRectTransformState
                    {
                        AnchorMin = rectTransform.anchorMin,
                        AnchorMax = rectTransform.anchorMax,
                        Pivot = rectTransform.pivot,
                        SizeDelta = rectTransform.sizeDelta,
                        AnchoredPosition = rectTransform.anchoredPosition
                    };
                case Camera camera:
                    return new UnityCameraState
                    {
                        Enabled = camera.enabled,
                        FieldOfView = camera.fieldOfView,
                        NearClipPlane = camera.nearClipPlane,
                        FarClipPlane = camera.farClipPlane,
                        Orthographic = camera.orthographic,
                        OrthographicSize = camera.orthographicSize
                    };
                case Light light:
                    return new UnityLightState
                    {
                        Enabled = light.enabled,
                        Color = light.color,
                        Intensity = light.intensity,
                        Range = light.range,
                        SpotAngle = light.spotAngle
                    };
                case Renderer renderer:
                    return new UnityRendererState
                    {
                        Enabled = renderer.enabled,
                        ShadowCastingMode = (int)renderer.shadowCastingMode,
                        ReceiveShadows = renderer.receiveShadows
                    };
                case Joint joint:
                    return CaptureJoint(joint.enableCollision, joint.breakForce, joint.breakTorque, joint.connectedBody, context);
                case Joint2D joint2D:
                    return CaptureJoint(joint2D.enableCollision, joint2D.breakForce, joint2D.breakTorque, joint2D.connectedBody, context);
                case Rigidbody rigidbody:
                    return CaptureRigidbody(rigidbody);
                case Rigidbody2D rigidbody2D:
                    return CaptureRigidbody2D(rigidbody2D);
                case Collider collider:
                    return CaptureCollider(collider);
                case Collider2D collider2D:
                    return CaptureCollider2D(collider2D);
                case AudioSource audioSource:
                    return new UnityAudioSourceState
                    {
                        Enabled = audioSource.enabled,
                        Mute = audioSource.mute,
                        Volume = audioSource.volume,
                        Pitch = audioSource.pitch,
                        Loop = audioSource.loop
                    };
                case AudioListener audioListener:
                    return new UnityAudioListenerState
                    {
                        Enabled = audioListener.enabled
                    };
                case Canvas canvas:
                    return new UnityCanvasState
                    {
                        Enabled = canvas.enabled
                    };
                case CanvasGroup canvasGroup:
                    return new UnityCanvasGroupState
                    {
                        Alpha = canvasGroup.alpha,
                        Interactable = canvasGroup.interactable,
                        BlocksRaycasts = canvasGroup.blocksRaycasts,
                        IgnoreParentGroups = canvasGroup.ignoreParentGroups
                    };
                case Graphic graphic:
                    return new UnityGraphicState
                    {
                        Enabled = graphic.enabled,
                        Color = graphic.color,
                        RaycastTarget = graphic.raycastTarget
                    };
                default:
                    return null;
            }
        }

        private static void RestoreState(
            Component component,
            JsonElement stateElement,
            JsonSerializerOptions options,
            SerializationContext context)
        {
            switch (component)
            {
                case RectTransform rectTransform:
                    var rectState = stateElement.Deserialize<UnityRectTransformState>(options);
                    if (rectState == null)
                    {
                        return;
                    }

                    rectTransform.anchorMin = rectState.AnchorMin;
                    rectTransform.anchorMax = rectState.AnchorMax;
                    rectTransform.pivot = rectState.Pivot;
                    rectTransform.sizeDelta = rectState.SizeDelta;
                    rectTransform.anchoredPosition = rectState.AnchoredPosition;
                    break;
                case Camera camera:
                    var cameraState = stateElement.Deserialize<UnityCameraState>(options);
                    if (cameraState == null)
                    {
                        return;
                    }

                    camera.enabled = cameraState.Enabled;
                    camera.fieldOfView = cameraState.FieldOfView;
                    camera.nearClipPlane = cameraState.NearClipPlane;
                    camera.farClipPlane = cameraState.FarClipPlane;
                    camera.orthographic = cameraState.Orthographic;
                    camera.orthographicSize = cameraState.OrthographicSize;
                    break;
                case Light light:
                    var lightState = stateElement.Deserialize<UnityLightState>(options);
                    if (lightState == null)
                    {
                        return;
                    }

                    light.enabled = lightState.Enabled;
                    light.color = lightState.Color;
                    light.intensity = lightState.Intensity;
                    light.range = lightState.Range;
                    light.spotAngle = lightState.SpotAngle;
                    break;
                case Renderer renderer:
                    var rendererState = stateElement.Deserialize<UnityRendererState>(options);
                    if (rendererState == null)
                    {
                        return;
                    }

                    renderer.enabled = rendererState.Enabled;
                    renderer.shadowCastingMode = (UnityEngine.Rendering.ShadowCastingMode)rendererState.ShadowCastingMode;
                    renderer.receiveShadows = rendererState.ReceiveShadows;
                    break;
                case Joint joint:
                    RestoreJoint(joint, stateElement, options, context);
                    break;
                case Joint2D joint2D:
                    RestoreJoint2D(joint2D, stateElement, options, context);
                    break;
                case Rigidbody rigidbody:
                    RestoreRigidbody(rigidbody, stateElement, options);
                    break;
                case Rigidbody2D rigidbody2D:
                    RestoreRigidbody2D(rigidbody2D, stateElement, options);
                    break;
                case Collider collider:
                    RestoreCollider(collider, stateElement, options);
                    break;
                case Collider2D collider2D:
                    RestoreCollider2D(collider2D, stateElement, options);
                    break;
                case AudioSource audioSource:
                    var audioState = stateElement.Deserialize<UnityAudioSourceState>(options);
                    if (audioState == null)
                    {
                        return;
                    }

                    audioSource.enabled = audioState.Enabled;
                    audioSource.mute = audioState.Mute;
                    audioSource.volume = audioState.Volume;
                    audioSource.pitch = audioState.Pitch;
                    audioSource.loop = audioState.Loop;
                    break;
                case AudioListener audioListener:
                    var listenerState = stateElement.Deserialize<UnityAudioListenerState>(options);
                    if (listenerState != null)
                    {
                        audioListener.enabled = listenerState.Enabled;
                    }

                    break;
                case Canvas canvas:
                    var canvasState = stateElement.Deserialize<UnityCanvasState>(options);
                    if (canvasState != null)
                    {
                        canvas.enabled = canvasState.Enabled;
                    }

                    break;
                case CanvasGroup canvasGroup:
                    var groupState = stateElement.Deserialize<UnityCanvasGroupState>(options);
                    if (groupState == null)
                    {
                        return;
                    }

                    canvasGroup.alpha = groupState.Alpha;
                    canvasGroup.interactable = groupState.Interactable;
                    canvasGroup.blocksRaycasts = groupState.BlocksRaycasts;
                    canvasGroup.ignoreParentGroups = groupState.IgnoreParentGroups;
                    break;
                case Graphic graphic:
                    var graphicState = stateElement.Deserialize<UnityGraphicState>(options);
                    if (graphicState == null)
                    {
                        return;
                    }

                    graphic.enabled = graphicState.Enabled;
                    graphic.color = graphicState.Color;
                    graphic.raycastTarget = graphicState.RaycastTarget;
                    break;
            }
        }

        private static UnityRigidbodyState CaptureRigidbody(Rigidbody rigidbody)
        {
            return new UnityRigidbodyState
            {
                Mass = rigidbody.mass,
#if UNITY_6000_0_OR_NEWER
                LinearDamping = rigidbody.linearDamping,
                AngularDamping = rigidbody.angularDamping,
#else
                LinearDamping = rigidbody.drag,
                AngularDamping = rigidbody.angularDrag,
#endif
                UseGravity = rigidbody.useGravity,
                IsKinematic = rigidbody.isKinematic,
                Constraints = (int)rigidbody.constraints
            };
        }

        private static UnityRigidbodyState CaptureRigidbody2D(Rigidbody2D rigidbody)
        {
            return new UnityRigidbodyState
            {
                Mass = rigidbody.mass,
#if UNITY_6000_0_OR_NEWER
                LinearDamping = rigidbody.linearDamping,
                AngularDamping = rigidbody.angularDamping,
#else
                LinearDamping = rigidbody.drag,
                AngularDamping = rigidbody.angularDrag,
#endif
                GravityScale = rigidbody.gravityScale,
                Constraints = (int)rigidbody.constraints
            };
        }

        private static void RestoreRigidbody(Rigidbody rigidbody, JsonElement stateElement, JsonSerializerOptions options)
        {
            var state = stateElement.Deserialize<UnityRigidbodyState>(options);
            if (state == null)
            {
                return;
            }

            rigidbody.mass = state.Mass;
#if UNITY_6000_0_OR_NEWER
            rigidbody.linearDamping = state.LinearDamping;
            rigidbody.angularDamping = state.AngularDamping;
#else
            rigidbody.drag = state.LinearDamping;
            rigidbody.angularDrag = state.AngularDamping;
#endif
            rigidbody.useGravity = state.UseGravity;
            rigidbody.isKinematic = state.IsKinematic;
            rigidbody.constraints = (RigidbodyConstraints)state.Constraints;
        }

        private static void RestoreRigidbody2D(Rigidbody2D rigidbody, JsonElement stateElement, JsonSerializerOptions options)
        {
            var state = stateElement.Deserialize<UnityRigidbodyState>(options);
            if (state == null)
            {
                return;
            }

            rigidbody.mass = state.Mass;
#if UNITY_6000_0_OR_NEWER
            rigidbody.linearDamping = state.LinearDamping;
            rigidbody.angularDamping = state.AngularDamping;
#else
            rigidbody.drag = state.LinearDamping;
            rigidbody.angularDrag = state.AngularDamping;
#endif
            rigidbody.gravityScale = state.GravityScale;
            rigidbody.constraints = (RigidbodyConstraints2D)state.Constraints;
        }

        private static UnityColliderState CaptureCollider(Collider collider)
        {
            var state = new UnityColliderState
            {
                Enabled = collider.enabled,
                IsTrigger = collider.isTrigger
            };

            switch (collider)
            {
                case BoxCollider box:
                    state.Center = box.center;
                    state.Size = box.size;
                    break;
                case SphereCollider sphere:
                    state.Center = sphere.center;
                    state.Radius = sphere.radius;
                    break;
                case CapsuleCollider capsule:
                    state.Center = capsule.center;
                    state.Radius = capsule.radius;
                    state.Height = capsule.height;
                    state.Direction = capsule.direction;
                    break;
                case MeshCollider mesh:
                    state.Convex = mesh.convex;
                    break;
                case CharacterController character:
                    state.Center = character.center;
                    state.Radius = character.radius;
                    state.Height = character.height;
                    break;
            }

            return state;
        }

        private static UnityColliderState CaptureCollider2D(Collider2D collider)
        {
            var state = new UnityColliderState
            {
                Enabled = collider.enabled,
                IsTrigger = collider.isTrigger,
                Offset = collider.offset
            };

            switch (collider)
            {
                case BoxCollider2D box:
                    state.Size = box.size;
                    break;
                case CircleCollider2D circle:
                    state.Radius = circle.radius;
                    break;
                case CapsuleCollider2D capsule:
                    state.Size = capsule.size;
                    state.Direction = (int)capsule.direction;
                    break;
            }

            return state;
        }

        private static void RestoreCollider(Collider collider, JsonElement stateElement, JsonSerializerOptions options)
        {
            var state = stateElement.Deserialize<UnityColliderState>(options);
            if (state == null)
            {
                return;
            }

            collider.enabled = state.Enabled;
            collider.isTrigger = state.IsTrigger;
            switch (collider)
            {
                case BoxCollider box:
                    box.center = state.Center;
                    box.size = state.Size;
                    break;
                case SphereCollider sphere:
                    sphere.center = state.Center;
                    sphere.radius = state.Radius;
                    break;
                case CapsuleCollider capsule:
                    capsule.center = state.Center;
                    capsule.radius = state.Radius;
                    capsule.height = state.Height;
                    capsule.direction = state.Direction;
                    break;
                case MeshCollider mesh:
                    mesh.convex = state.Convex;
                    break;
                case CharacterController character:
                    character.center = state.Center;
                    character.radius = state.Radius;
                    character.height = state.Height;
                    break;
            }
        }

        private static void RestoreCollider2D(Collider2D collider, JsonElement stateElement, JsonSerializerOptions options)
        {
            var state = stateElement.Deserialize<UnityColliderState>(options);
            if (state == null)
            {
                return;
            }

            collider.enabled = state.Enabled;
            collider.isTrigger = state.IsTrigger;
            collider.offset = state.Offset;
            switch (collider)
            {
                case BoxCollider2D box:
                    box.size = state.Size;
                    break;
                case CircleCollider2D circle:
                    circle.radius = state.Radius;
                    break;
                case CapsuleCollider2D capsule:
                    capsule.size = state.Size;
                    capsule.direction = (CapsuleDirection2D)state.Direction;
                    break;
            }
        }

        private static UnityJointState CaptureJoint(
            bool enableCollision,
            float breakForce,
            float breakTorque,
            Component? connectedBody,
            SerializationContext context)
        {
            return new UnityJointState
            {
                EnableCollision = enableCollision,
                BreakForce = breakForce,
                BreakTorque = breakTorque,
                ConnectedEntityId = ResolveEntityId(connectedBody, context)
            };
        }

        private static void RestoreJoint(
            Joint joint,
            JsonElement stateElement,
            JsonSerializerOptions options,
            SerializationContext context)
        {
            var state = stateElement.Deserialize<UnityJointState>(options);
            if (state == null)
            {
                return;
            }

            joint.enableCollision = state.EnableCollision;
            joint.breakForce = state.BreakForce;
            joint.breakTorque = state.BreakTorque;
            joint.connectedBody = ResolveRigidbody(state.ConnectedEntityId, context);
        }

        private static void RestoreJoint2D(
            Joint2D joint,
            JsonElement stateElement,
            JsonSerializerOptions options,
            SerializationContext context)
        {
            var state = stateElement.Deserialize<UnityJointState>(options);
            if (state == null)
            {
                return;
            }

            joint.enableCollision = state.EnableCollision;
            joint.breakForce = state.BreakForce;
            joint.breakTorque = state.BreakTorque;
            joint.connectedBody = ResolveRigidbody2D(state.ConnectedEntityId, context);
        }

        private static long ResolveEntityId(Component? connectedBody, SerializationContext context)
        {
            if (connectedBody == null)
            {
                return 0;
            }

            var entity = connectedBody.GetComponent<LotusSerializableEntity>();
            if (entity == null)
            {
                return 0;
            }

            entity.EnsureSerializationId();
            context.Register(entity);
            return entity.SerializationId;
        }

        private static Rigidbody? ResolveRigidbody(long entityId, SerializationContext context)
        {
            if (entityId == 0 ||
                !context.TryGetObject(entityId, out var resolved) ||
                resolved is not LotusSerializableEntity entity)
            {
                return null;
            }

            return entity.GetComponent<Rigidbody>();
        }

        private static Rigidbody2D? ResolveRigidbody2D(long entityId, SerializationContext context)
        {
            if (entityId == 0 ||
                !context.TryGetObject(entityId, out var resolved) ||
                resolved is not LotusSerializableEntity entity)
            {
                return null;
            }

            return entity.GetComponent<Rigidbody2D>();
        }
        #endregion
    }

    /**@}*/
}
#endif
