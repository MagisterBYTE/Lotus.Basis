using UnityEngine;

namespace Lotus.Core.UnityTests
{
    /// <summary>
    /// Starts sample Lotus tween components.
    /// </summary>
    public sealed class TweenTestHarness : LotusCoreTestHud
    {
        [SerializeField] private LotusTweenVector3D _vector3D;
        [SerializeField] private LotusTweenColor _color;
        [SerializeField] private LotusTweenSingle _single;
        [SerializeField] private LotusTweenSpriteRender _spriteRender;

        private void Start()
        {
            SetTitle("02_Tween");
            SetInstructions("Cube should move/scale/color-animate. Space = restart animations.");

            if (FindAnyObjectByType<LotusTweenDispatcher>() == null)
            {
                Fail("LotusTweenDispatcher missing");
                return;
            }

            StartAll();
            Ok("Tween animations started");
        }

        private void Update()
        {
            if (XInputDispatcher.GetKeyDown(KeyCode.Space))
            {
                StartAll();
                Ok("Tween animations restarted");
            }
        }

        private void StartAll()
        {
            if (_vector3D != null)
            {
                _vector3D.UseTransform = true;
                _vector3D.Parameter = TTweenTransformParameterType.LocalPosition;
                _vector3D.StartValue = Vector3.zero;
                _vector3D.TargetValue = new Vector3(2f, 1f, 0f);
                _vector3D.Duration = 2f;
                _vector3D.WrapMode = TTweenWrapMode.PingPong;
                _vector3D.StartAnimation();
            }

            if (_color != null)
            {
                _color.StartValue = Color.white;
                _color.TargetValue = Color.cyan;
                _color.Duration = 1.5f;
                _color.WrapMode = TTweenWrapMode.PingPong;
                _color.UseMaterial = true;
                _color.StartAnimation();
            }

            if (_single != null)
            {
                _single.UseTransform = true;
                _single.Parameter = TTweenTransformParameterType.Scale;
                _single.StartValue = 1f;
                _single.TargetValue = 1.5f;
                _single.Duration = 1f;
                _single.WrapMode = TTweenWrapMode.PingPong;
                _single.StartAnimation();
            }

            if (_spriteRender != null)
            {
                _spriteRender.IsUpdate = true;
            }
        }
    }
}
