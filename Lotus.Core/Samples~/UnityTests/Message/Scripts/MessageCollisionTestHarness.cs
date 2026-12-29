using System.Collections.Generic;
using System.Text;

using UnityEngine;

namespace Lotus.Core.UnityTests
{
    /// <summary>
    /// Arena with rolling balls and cubes that exchange pooled messages.
    /// </summary>
    public sealed class MessageCollisionTestHarness : MonoBehaviour, ILotusMessageHandler<TouchInfo>
    {
        private const float ArenaHalfWidth = 12f;
        private const float ArenaHalfDepth = 8f;
        private const float StatsInterval = 0.25f;
        private const float PeakWindow = 1f;
        private const int BurstSize = 50;
        private const string MessageBurst = "Burst";

        [Range(10, 15)]
        [SerializeField] private int _ballCount = 12;
        [Range(5, 9)]
        [SerializeField] private int _cubeCount = 7;
        [SerializeField] private float _ballSpeed = 4f;
        [SerializeField] private bool _logTouches = true;
        [SerializeField] private Material _material;

        private readonly List<Vector3> _placed = new List<Vector3>();
        private readonly StringBuilder _statsBuilder = new StringBuilder(512);
        private PhysicsMaterial _physicsMaterial;
        private Material _runtimeMaterial;
        private GUIStyle _statsStyle;
        private GUIStyle _buttonStyle;
        private GUIContent _statsContent;
        private float _nextStatsTime;
        private int _sentCount;
        private int _receivedCount;
        private int _peakActiveCount;
        private PeakTracker _touchPeak;
        private PeakTracker _basePeak;
        private PeakTracker _queuePeak;

        /// <summary>
        /// Keeps the highest value observed during the last second.
        /// </summary>
        private struct PeakTracker
        {
            private int _current;
            private int _previous;
            private float _windowEnd;

            public void Track(int value)
            {
                Roll();
                _current = Mathf.Max(_current, value);
            }

            public int Value
            {
                get
                {
                    Roll();
                    return Mathf.Max(_current, _previous);
                }
            }

            private void Roll()
            {
                var now = Time.unscaledTime;
                if (now < _windowEnd)
                {
                    return;
                }

                _previous = now < _windowEnd + PeakWindow ? _current : 0;
                _current = 0;
                _windowEnd = now + PeakWindow;
            }
        }

        private void Awake()
        {
            _physicsMaterial = new PhysicsMaterial("MessageDemo")
            {
                bounciness = 1f,
                dynamicFriction = 0f,
                staticFriction = 0f,
                frictionCombine = PhysicsMaterialCombine.Minimum,
                bounceCombine = PhysicsMaterialCombine.Maximum
            };

            if (_material != null)
            {
                _runtimeMaterial = new Material(_material);
            }
            else
            {
                var shader = Shader.Find("Universal Render Pipeline/Lit");
                _runtimeMaterial = new Material(shader != null ? shader : Shader.Find("Standard"));
            }

            BuildArena();
        }

        private void OnEnable()
        {
            XMessageDispatcher.RegisterMessageHandler(MessageDemoBody.MessageTouch, this);
        }

        private void OnDisable()
        {
            XMessageDispatcher.UnRegisterMessageHandler(MessageDemoBody.MessageTouch, this);
        }

        private void OnDestroy()
        {
            Destroy(_physicsMaterial);
            Destroy(_runtimeMaterial);
        }

        private void Update()
        {
            if (Time.unscaledTime < _nextStatsTime)
            {
                return;
            }

            _nextStatsTime = Time.unscaledTime + StatsInterval;
            UpdateStats();
        }

        private void OnGUI()
        {
            if (_statsStyle == null)
            {
                _statsStyle = new GUIStyle(GUI.skin.box)
                {
                    fontSize = 14,
                    alignment = TextAnchor.UpperLeft,
                    wordWrap = false,
                    richText = true,
                    padding = new RectOffset(10, 10, 8, 8)
                };
                _statsStyle.normal.textColor = Color.white;

                _buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 14 };
            }

            if (_statsContent == null)
            {
                return;
            }

            var size = _statsStyle.CalcSize(_statsContent);
            var rect = new Rect(5f, 40f, size.x, size.y);
            GUI.Box(rect, _statsContent, _statsStyle);

            if (GUI.Button(new Rect(rect.x, rect.yMax + 4f, rect.width, 26f), "Send burst: 50 messages per pool", _buttonStyle))
            {
                SendBurst();
                UpdateStats();
            }
        }

        public void SendTouch(MessageDemoBody source, MessageDemoBody target)
        {
            XMessageDispatcher.SendMessage<TouchInfo>(MessageDemoBody.MessageTouch, new TouchInfo(source, target), source);
            _sentCount++;
            TrackPools();
        }

        private void SendBurst()
        {
            for (var i = 0; i < BurstSize; i++)
            {
                XMessageDispatcher.SendMessage<TouchInfo>(MessageBurst, default, this);
                XMessageDispatcher.SendMessage(MessageBurst, (object)null, this);
            }

            TrackPools();
        }

        private void TrackPools()
        {
            var publisher = XMessageDispatcher.Default;
            var touchPool = publisher.GetTypedMessageArgsPool<TouchInfo>();
            if (touchPool != null)
            {
                var active = touchPool.ActiveCount;
                _peakActiveCount = Mathf.Max(_peakActiveCount, active);
                _touchPeak.Track(active);
            }

            _basePeak.Track(publisher.MessageArgsPools.ActiveCount);
            _queuePeak.Track(publisher.QueueMessages.Count);
        }

        public int OnMessageHandler(MessageArgs<TouchInfo> args)
        {
            _receivedCount++;
            if (_logTouches)
            {
                var info = args.TypedData;
                XLogger.Log(new LogMessage("Touch", info.Source.name + " touched " + info.Target.name, TLogType.Info));
            }

            return XMessageHandlerResultCode.PROCESSED;
        }

        private void BuildArena()
        {
            var floor = CreatePrimitive(PrimitiveType.Cube, "Floor", new Vector3(0f, -0.5f, 0f),
                new Vector3(ArenaHalfWidth * 2f, 1f, ArenaHalfDepth * 2f));
            var floorProperties = new MaterialPropertyBlock();
            var floorColor = new Color(0.22f, 0.24f, 0.28f);
            floorProperties.SetColor("_BaseColor", floorColor);
            floorProperties.SetColor("_Color", floorColor);
            floor.GetComponent<Renderer>().SetPropertyBlock(floorProperties);

            CreateWall("WallLeft", new Vector3(-ArenaHalfWidth - 0.5f, 1f, 0f), new Vector3(1f, 2f, ArenaHalfDepth * 2f + 2f));
            CreateWall("WallRight", new Vector3(ArenaHalfWidth + 0.5f, 1f, 0f), new Vector3(1f, 2f, ArenaHalfDepth * 2f + 2f));
            CreateWall("WallTop", new Vector3(0f, 1f, ArenaHalfDepth + 0.5f), new Vector3(ArenaHalfWidth * 2f + 2f, 2f, 1f));
            CreateWall("WallBottom", new Vector3(0f, 1f, -ArenaHalfDepth - 0.5f), new Vector3(ArenaHalfWidth * 2f + 2f, 2f, 1f));

            for (var i = 0; i < _cubeCount; i++)
            {
                var cube = CreatePrimitive(PrimitiveType.Cube, $"Cube {i + 1:00}", FindFreePosition(0.75f, 3f),
                    Vector3.one * 1.5f);
                cube.AddComponent<MessageDemoBody>().Initialize(this, false, i, new Color(0.85f, 0.35f, 0.25f), 0f);
            }

            for (var i = 0; i < _ballCount; i++)
            {
                var ball = CreatePrimitive(PrimitiveType.Sphere, $"Ball {i + 1:00}", FindFreePosition(0.5f, 2f),
                    Vector3.one);
                var body = ball.AddComponent<Rigidbody>();
                body.useGravity = false;
                body.constraints = RigidbodyConstraints.FreezePositionY;
                body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
                body.interpolation = RigidbodyInterpolation.Interpolate;
                ball.AddComponent<MessageDemoBody>().Initialize(this, true, i, new Color(0.25f, 0.6f, 0.95f), _ballSpeed);
            }
        }

        private GameObject CreatePrimitive(PrimitiveType type, string objectName, Vector3 position, Vector3 scale)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = objectName;
            go.transform.SetParent(transform, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = _runtimeMaterial;
            go.GetComponent<Collider>().sharedMaterial = _physicsMaterial;
            return go;
        }

        private void CreateWall(string objectName, Vector3 position, Vector3 size)
        {
            var wall = new GameObject(objectName);
            wall.transform.SetParent(transform, false);
            wall.transform.localPosition = position;
            var wallCollider = wall.AddComponent<BoxCollider>();
            wallCollider.size = size;
            wallCollider.sharedMaterial = _physicsMaterial;
        }

        private Vector3 FindFreePosition(float height, float minDistance)
        {
            var position = Vector3.zero;
            for (var attempt = 0; attempt < 100; attempt++)
            {
                position = new Vector3(
                    Random.Range(-ArenaHalfWidth + 1.5f, ArenaHalfWidth - 1.5f),
                    height,
                    Random.Range(-ArenaHalfDepth + 1.5f, ArenaHalfDepth - 1.5f));

                var isFree = true;
                for (var i = 0; i < _placed.Count; i++)
                {
                    var offset = _placed[i] - position;
                    offset.y = 0f;
                    if (offset.sqrMagnitude < minDistance * minDistance)
                    {
                        isFree = false;
                        break;
                    }
                }

                if (isFree)
                {
                    break;
                }
            }

            _placed.Add(position);
            return position;
        }

        private void UpdateStats()
        {
            var publisher = XMessageDispatcher.Default;
            _statsBuilder.Clear();
            _statsBuilder.Append("<b>Message pool</b>\n");
            AppendPool("Touch", publisher.GetTypedMessageArgsPool<TouchInfo>(), _touchPeak.Value);
            AppendPool("Base", publisher.MessageArgsPools, _basePeak.Value);
            _statsBuilder.Append("Queue: ").Append(publisher.QueueMessages.Count)
                .Append(", peak 1s ").Append(_queuePeak.Value).Append('\n');
            _statsBuilder.Append("Sent: ").Append(_sentCount)
                .Append("  Received: ").Append(_receivedCount)
                .Append("  Peak active: ").Append(_peakActiveCount).Append('\n');
            _statsBuilder.Append("Console messages: Balls 0|1, Speed 5, Cubes 0|1, Color red");
            _statsContent ??= new GUIContent();
            _statsContent.text = _statsBuilder.ToString();
        }

        private void AppendPool(string poolName, ILotusPoolManager pool, int recentPeak)
        {
            _statsBuilder.Append(poolName).Append(": ");
            if (pool == null)
            {
                _statsBuilder.Append("not created\n");
                return;
            }

            _statsBuilder.Append("capacity ").Append(pool.Capacity)
                .Append(", available ").Append(pool.AvailableCount)
                .Append(", active ").Append(pool.ActiveCount)
                .Append(", peak 1s ").Append(recentPeak)
                .Append('\n');
        }
    }
}
