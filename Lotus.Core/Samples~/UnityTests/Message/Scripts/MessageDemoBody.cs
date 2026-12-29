using System.Globalization;

using UnityEngine;

namespace Lotus.Core.UnityTests
{
    /// <summary>
    /// Data of a touch between two demo bodies.
    /// </summary>
    public readonly struct TouchInfo
    {
        public readonly MessageDemoBody Source;
        public readonly MessageDemoBody Target;

        public TouchInfo(MessageDemoBody source, MessageDemoBody target)
        {
            Source = source;
            Target = target;
        }
    }

    /// <summary>
    /// Ball or cube that sends touch messages and reacts to demo messages.
    /// </summary>
    public sealed class MessageDemoBody : MonoBehaviour, ILotusMessageHandler
    {
        public const string MessageTouch = "Touch";
        public const string MessageBalls = "Balls";
        public const string MessageSpeed = "Speed";
        public const string MessageCubes = "Cubes";
        public const string MessageColor = "Color";

        private const float FlashDuration = 0.25f;
        private const float TouchCooldown = 0.15f;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");

        private MessageCollisionTestHarness _owner;
        private Rigidbody _rigidbody;
        private Renderer _renderer;
        private Collider _collider;
        private MaterialPropertyBlock _properties;
        private Color _color;
        private float _flashTime;
        private float _nextTouchTime;
        private float _speed;
        private bool _isMoving = true;
        private Vector3 _direction;

        public bool IsBall { get; private set; }
        public int Index { get; private set; }

        public void Initialize(MessageCollisionTestHarness owner, bool isBall, int index, Color color, float speed)
        {
            _owner = owner;
            IsBall = isBall;
            Index = index;
            _color = color;
            _speed = speed;
            _rigidbody = GetComponent<Rigidbody>();
            _renderer = GetComponent<Renderer>();
            _collider = GetComponent<Collider>();
            _properties = new MaterialPropertyBlock();
            _direction = RandomDirection();
            ApplyColor(_color);
        }

        private void OnEnable()
        {
            XMessageDispatcher.RegisterMessageHandler(this);
        }

        private void OnDisable()
        {
            XMessageDispatcher.UnRegisterMessageHandler(this);
        }

        private void Update()
        {
            if (_flashTime <= 0f)
            {
                return;
            }

            _flashTime = Mathf.Max(0f, _flashTime - Time.deltaTime);
            ApplyColor(Color.Lerp(_color, Color.white, _flashTime / FlashDuration));
        }

        private void FixedUpdate()
        {
            if (!IsBall || _rigidbody == null)
            {
                return;
            }

            if (!_isMoving)
            {
                _rigidbody.linearVelocity = Vector3.zero;
                return;
            }

            var velocity = _rigidbody.linearVelocity;
            velocity.y = 0f;
            if (velocity.sqrMagnitude > 0.01f)
            {
                _direction = velocity.normalized;
            }

            _rigidbody.linearVelocity = _direction * _speed;
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (!IsBall || !_isMoving)
            {
                return;
            }

            var normal = collision.GetContact(0).normal;
            normal.y = 0f;
            if (normal.sqrMagnitude > 0.001f)
            {
                normal.Normalize();
                if (Vector3.Dot(_direction, normal) < 0f)
                {
                    _direction = Vector3.Reflect(_direction, normal).normalized;
                    _rigidbody.linearVelocity = _direction * _speed;
                }
            }

            if (!collision.collider.TryGetComponent(out MessageDemoBody other))
            {
                return;
            }

            // Both balls receive the collision callback, so only one of them reports it.
            if (other.IsBall && other.Index < Index)
            {
                return;
            }

            if (Time.time < _nextTouchTime)
            {
                return;
            }

            _nextTouchTime = Time.time + TouchCooldown;
            _owner.SendTouch(this, other);
        }

        public int OnMessageHandler(MessageArgs args)
        {
            if (args is MessageArgs<TouchInfo> touch)
            {
                var info = touch.TypedData;
                if (!MessageTouch.Equals(args.Name) || (info.Source != this && info.Target != this))
                {
                    return XMessageHandlerResultCode.NOT_PROCESSED;
                }

                _flashTime = FlashDuration;
                return XMessageHandlerResultCode.PROCESSED;
            }

            var messageName = args.Name;
            if (IsBall)
            {
                if (MessageBalls.EqualIgnoreCase(messageName))
                {
                    _isMoving = XBooleanConverter.ToBoolean(args.Data);
                    return XMessageHandlerResultCode.PROCESSED;
                }

                if (MessageSpeed.EqualIgnoreCase(messageName) && TryGetFloat(args.Data, out var speed))
                {
                    _speed = Mathf.Clamp(speed, 0.5f, 20f);
                    return XMessageHandlerResultCode.PROCESSED;
                }

                return XMessageHandlerResultCode.NOT_PROCESSED;
            }

            if (MessageCubes.EqualIgnoreCase(messageName))
            {
                var isVisible = XBooleanConverter.ToBoolean(args.Data);
                _renderer.enabled = isVisible;
                _collider.enabled = isVisible;
                return XMessageHandlerResultCode.PROCESSED;
            }

            if (MessageColor.EqualIgnoreCase(messageName) && TryGetColor(args.Data, out var color))
            {
                _color = color;
                ApplyColor(_color);
                return XMessageHandlerResultCode.PROCESSED;
            }

            return XMessageHandlerResultCode.NOT_PROCESSED;
        }

        private void ApplyColor(Color color)
        {
            _properties.SetColor(BaseColorId, color);
            _properties.SetColor(ColorId, color);
            _renderer.SetPropertyBlock(_properties);
        }

        private static Vector3 RandomDirection()
        {
            var angle = Random.Range(0f, Mathf.PI * 2f);
            return new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
        }

        private static bool TryGetFloat(object data, out float value)
        {
            switch (data)
            {
                case float floatValue:
                    value = floatValue;
                    return true;
                case int intValue:
                    value = intValue;
                    return true;
                case string text:
                    return float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
                default:
                    value = 0f;
                    return false;
            }
        }

        private static bool TryGetColor(object data, out Color color)
        {
            switch (data)
            {
                case Color colorValue:
                    color = colorValue;
                    return true;
                case string text:
                    return ColorUtility.TryParseHtmlString(text, out color);
                default:
                    color = default;
                    return false;
            }
        }
    }
}
