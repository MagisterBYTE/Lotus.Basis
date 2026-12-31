using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

using NUnit.Framework;

using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.TestTools.Utils;

namespace Lotus.Core.Components
{
    /// <summary>
    /// Тесты анимаций <see cref="XTransformExtension"/> в игровом режиме.
    /// </summary>
    public class TransformExtensionPlayModeTests
    {
        #region Const
        private const float Tolerance = 0.01f;
        private const float TargetAngle = 60f;
        #endregion

        #region Static fields
        private static readonly Vector3 TargetPosition = new Vector3(10f, -4f, 6f);
        private static readonly Quaternion TargetRotation = Quaternion.Euler(30f, 60f, 45f);
        private static readonly Vector3 StartAngles = new Vector3(10f, 15f, 20f);
        #endregion

        #region Static properties
        private static IEnumerable<TEasingType> EasingTypes => (TEasingType[])Enum.GetValues(typeof(TEasingType));
        #endregion

        #region Fields
        private LotusTestBehaviour _host;
        private Transform _target;
        #endregion

        #region Setup methods
        /// <summary>
        /// Создание объектов перед каждым тестом.
        /// </summary>
        /// <returns>Перечислитель шагов подготовки.</returns>
        [UnitySetUp]
        public IEnumerator SetUp()
        {
            _host = new GameObject("Host").AddComponent<LotusTestBehaviour>();
            _target = new GameObject("Target").transform;
            while (Time.unscaledDeltaTime <= 0f)
            {
                yield return null;
            }
        }

        /// <summary>
        /// Удаление объектов после каждого теста.
        /// </summary>
        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.Destroy(_host.gameObject);
            UnityEngine.Object.Destroy(_target.gameObject);
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Непрерывное вращение поворачивает объект только вокруг своей оси.
        /// </summary>
        [Test]
        public void Rotate_AdvancesSingleAxis()
        {
            var duration = Time.unscaledDeltaTime * 36f;

            _target.RotateX(duration);
            AssertRotation(_target, Quaternion.Euler(10f, 0f, 0f));

            _target.rotation = Quaternion.identity;
            _target.RotateY(duration);
            AssertRotation(_target, Quaternion.Euler(0f, 10f, 0f));

            _target.rotation = Quaternion.identity;
            _target.RotateZ(duration);
            AssertRotation(_target, Quaternion.Euler(0f, 0f, 10f));
        }

        /// <summary>
        /// Корутина перемещения использует свою функцию скорости и доходит до цели.
        /// </summary>
        /// <param name="easing">Тип функции скорости.</param>
        [TestCaseSource(nameof(EasingTypes))]
        public void MoveToIteration_ReachesTarget(TEasingType easing)
        {
            CheckIteration("MoveTo", easing, TargetPosition,
                () => _target.position = Vector3.zero,
                t => AssertPosition(_target, new Vector3(
                    Ease(easing, 0f, TargetPosition.x, t),
                    Ease(easing, 0f, TargetPosition.y, t),
                    Ease(easing, 0f, TargetPosition.z, t))),
                () => AssertPosition(_target, TargetPosition));
        }

        /// <summary>
        /// Корутина поворота использует свою функцию скорости и доходит до цели.
        /// </summary>
        /// <param name="easing">Тип функции скорости.</param>
        [TestCaseSource(nameof(EasingTypes))]
        public void RotationToIteration_ReachesTarget(TEasingType easing)
        {
            CheckIteration("RotationTo", easing, TargetRotation,
                () => _target.rotation = Quaternion.identity,
                t => AssertRotation(_target, Quaternion.Lerp(Quaternion.identity, TargetRotation, Ease(easing, 0f, 1f, t))),
                () => AssertRotation(_target, TargetRotation));
        }

        /// <summary>
        /// Корутины поворота по одной оси используют свою функцию скорости и доходят до цели.
        /// </summary>
        /// <param name="easing">Тип функции скорости.</param>
        [TestCaseSource(nameof(EasingTypes))]
        public void RotationToAxisIteration_ReachesTarget(TEasingType easing)
        {
            var axes = new[] { "X", "Y", "Z" };
            for (var i = 0; i < axes.Length; i++)
            {
                var axis = i;
                var target = StartAngles;
                target[axis] = TargetAngle;

                CheckIteration("RotationTo" + axes[axis], easing, TargetAngle,
                    () => _target.eulerAngles = StartAngles,
                    t =>
                    {
                        var expected = StartAngles;
                        expected[axis] = Ease(easing, StartAngles[axis], TargetAngle, t);
                        AssertRotation(_target, Quaternion.Euler(expected));
                    },
                    () => AssertRotation(_target, Quaternion.Euler(target)));
            }
        }

        /// <summary>
        /// Запуск перемещения через компонент выполняет корутину для каждой функции скорости.
        /// </summary>
        /// <returns>Перечислитель шагов теста.</returns>
        [UnityTest]
        public IEnumerator MoveTo_StartsCoroutineForEveryEasing()
        {
            foreach (var easing in EasingTypes)
            {
                yield return CheckStart(easing,
                    (host, duration) => host.MoveTo(duration, TargetPosition, easing),
                    (host, duration, done) => host.MoveTo(duration, TargetPosition, easing, done),
                    (host, target, duration) => host.MoveTo(target, duration, TargetPosition, easing),
                    (host, target, duration, done) => host.MoveTo(target, duration, TargetPosition, easing, done),
                    target => AssertPosition(target, TargetPosition));
            }
        }

        /// <summary>
        /// Запуск поворота через компонент выполняет корутину для каждой функции скорости.
        /// </summary>
        /// <returns>Перечислитель шагов теста.</returns>
        [UnityTest]
        public IEnumerator RotationTo_StartsCoroutineForEveryEasing()
        {
            foreach (var easing in EasingTypes)
            {
                yield return CheckStart(easing,
                    (host, duration) => host.RotationTo(duration, TargetRotation, easing),
                    (host, duration, done) => host.RotationTo(duration, TargetRotation, easing, done),
                    (host, target, duration) => host.RotationTo(target, duration, TargetRotation, easing),
                    (host, target, duration, done) => host.RotationTo(target, duration, TargetRotation, easing, done),
                    target => AssertRotation(target, TargetRotation));
            }
        }

        /// <summary>
        /// Запуск поворота по оси X через компонент выполняет корутину для каждой функции скорости.
        /// </summary>
        /// <returns>Перечислитель шагов теста.</returns>
        [UnityTest]
        public IEnumerator RotationToX_StartsCoroutineForEveryEasing()
        {
            foreach (var easing in EasingTypes)
            {
                yield return CheckStart(easing,
                    (host, duration) => host.RotationToX(duration, TargetAngle, easing),
                    (host, duration, done) => host.RotationToX(duration, TargetAngle, easing, done),
                    (host, target, duration) => host.RotationToX(target, duration, TargetAngle, easing),
                    (host, target, duration, done) => host.RotationToX(target, duration, TargetAngle, easing, done),
                    target => AssertRotation(target, Quaternion.Euler(TargetAngle, 0f, 0f)));
            }
        }

        /// <summary>
        /// Запуск поворота по оси Y через компонент выполняет корутину для каждой функции скорости.
        /// </summary>
        /// <returns>Перечислитель шагов теста.</returns>
        [UnityTest]
        public IEnumerator RotationToY_StartsCoroutineForEveryEasing()
        {
            foreach (var easing in EasingTypes)
            {
                yield return CheckStart(easing,
                    (host, duration) => host.RotationToY(duration, TargetAngle, easing),
                    (host, duration, done) => host.RotationToY(duration, TargetAngle, easing, done),
                    (host, target, duration) => host.RotationToY(target, duration, TargetAngle, easing),
                    (host, target, duration, done) => host.RotationToY(target, duration, TargetAngle, easing, done),
                    target => AssertRotation(target, Quaternion.Euler(0f, TargetAngle, 0f)));
            }
        }

        /// <summary>
        /// Запуск поворота по оси Z через компонент выполняет корутину для каждой функции скорости.
        /// </summary>
        /// <returns>Перечислитель шагов теста.</returns>
        [UnityTest]
        public IEnumerator RotationToZ_StartsCoroutineForEveryEasing()
        {
            foreach (var easing in EasingTypes)
            {
                yield return CheckStart(easing,
                    (host, duration) => host.RotationToZ(duration, TargetAngle, easing),
                    (host, duration, done) => host.RotationToZ(duration, TargetAngle, easing, done),
                    (host, target, duration) => host.RotationToZ(target, duration, TargetAngle, easing),
                    (host, target, duration, done) => host.RotationToZ(target, duration, TargetAngle, easing, done),
                    target => AssertRotation(target, Quaternion.Euler(0f, 0f, TargetAngle)));
            }
        }

        private void CheckIteration<TValue>(string prefix, TEasingType easing, TValue value,
            Action reset, Action<float> assertStep, Action assertEnd)
        {
            var methodName = prefix + easing + "Iteration";
            var delta = Time.unscaledDeltaTime;
            var duration = delta * 2f;
            var step = delta / duration;

            reset();
            var plain = CreateIteration(methodName, new[] { typeof(Transform), typeof(float), typeof(TValue) },
                _target, duration, value);
            Assert.That(plain.MoveNext(), Is.True, methodName);
            assertStep(step);
            while (plain.MoveNext())
            {
            }

            assertEnd();

            reset();
            var completed = 0;
            Action onCompleted = () => completed++;
            var withCallback = CreateIteration(methodName,
                new[] { typeof(Transform), typeof(float), typeof(TValue), typeof(Action) },
                _target, duration, value, onCompleted);
            Assert.That(withCallback.MoveNext(), Is.True, methodName);
            assertStep(step);
            Assert.That(completed, Is.Zero, methodName);
            while (withCallback.MoveNext())
            {
            }

            assertEnd();
            Assert.That(completed, Is.EqualTo(1), methodName);
        }

        private IEnumerator CheckStart(TEasingType easing,
            Action<MonoBehaviour, float> start,
            Action<MonoBehaviour, float, Action> startWithCallback,
            Action<MonoBehaviour, Transform, float> startOnTarget,
            Action<MonoBehaviour, Transform, float, Action> startOnTargetWithCallback,
            Action<Transform> assertEnd)
        {
            var hosts = new LotusTestBehaviour[4];
            var targets = new Transform[4];
            for (var i = 0; i < hosts.Length; i++)
            {
                hosts[i] = new GameObject("Host" + i).AddComponent<LotusTestBehaviour>();
                hosts[i].transform.SetParent(_host.transform, false);
                targets[i] = i < 2 ? hosts[i].transform : new GameObject("Target" + i).transform;
                if (i >= 2)
                {
                    targets[i].SetParent(_target, false);
                }
            }

            var completed = 0;
            Action onCompleted = () => completed++;
            var duration = Time.unscaledDeltaTime * 0.5f;
            start(hosts[0], duration);
            startWithCallback(hosts[1], duration, onCompleted);
            startOnTarget(hosts[2], targets[2], duration);
            startOnTargetWithCallback(hosts[3], targets[3], duration, onCompleted);

            yield return null;
            yield return null;

            try
            {
                Assert.That(completed, Is.EqualTo(2), easing.ToString());
                for (var i = 0; i < targets.Length; i++)
                {
                    assertEnd(targets[i]);
                }

                AssertPosition(hosts[2].transform, Vector3.zero);
                AssertRotation(hosts[2].transform, Quaternion.identity);
            }
            finally
            {
                for (var i = 0; i < hosts.Length; i++)
                {
                    UnityEngine.Object.Destroy(hosts[i].gameObject);
                }

                UnityEngine.Object.Destroy(targets[2].gameObject);
                UnityEngine.Object.Destroy(targets[3].gameObject);
            }
        }

        private static IEnumerator CreateIteration(string methodName, Type[] parameters, params object[] arguments)
        {
            var method = typeof(XTransformExtension).GetMethod(methodName, BindingFlags.Public | BindingFlags.Static,
                null, parameters, null);
            Assert.That(method, Is.Not.Null, methodName);
            return (IEnumerator)method.Invoke(null, arguments);
        }

        private static float Ease(TEasingType easing, float start, float end, float time)
        {
            var method = typeof(XEasing).GetMethod(easing.ToString(), new[] { typeof(float), typeof(float), typeof(float) });
            Assert.That(method, Is.Not.Null, easing.ToString());
            return (float)method.Invoke(null, new object[] { start, end, time });
        }

        private static void AssertPosition(Transform target, Vector3 expected)
        {
            Assert.That(target.position, Is.EqualTo(expected).Using(new Vector3EqualityComparer(Tolerance)));
        }

        private static void AssertRotation(Transform target, Quaternion expected)
        {
            Assert.That(Quaternion.Angle(target.rotation, expected), Is.LessThan(0.05f),
                $"Expected {expected.eulerAngles}, but was {target.eulerAngles}.");
        }
        #endregion
    }
}
