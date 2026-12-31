using NUnit.Framework;

using UnityEngine;
using UnityEngine.TestTools.Utils;

namespace Lotus.Core.Components
{
    /// <summary>
    /// Тесты <see cref="XTransformExtension"/> в режиме редактора.
    /// </summary>
    public class TransformExtensionTests
    {
        #region Fields
        private Transform _root;
        #endregion

        #region Setup methods
        /// <summary>
        /// Создание корневого объекта перед каждым тестом.
        /// </summary>
        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Root").transform;
        }

        /// <summary>
        /// Удаление корневого объекта после каждого теста.
        /// </summary>
        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_root.gameObject);
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Каждая координата позиции меняется независимо от остальных.
        /// </summary>
        [Test]
        public void SetPosition_ChangesSingleAxis()
        {
            _root.position = new Vector3(1f, 2f, 3f);

            _root.SetX(10f);
            Assert.That(_root.position, Is.EqualTo(new Vector3(10f, 2f, 3f)));

            _root.SetY(20f);
            Assert.That(_root.position, Is.EqualTo(new Vector3(10f, 20f, 3f)));

            _root.SetZ(30f);
            Assert.That(_root.position, Is.EqualTo(new Vector3(10f, 20f, 30f)));
        }

        /// <summary>
        /// Каждый угол поворота меняется независимо от остальных.
        /// </summary>
        [Test]
        public void SetRotation_ChangesSingleAxis()
        {
            _root.eulerAngles = new Vector3(10f, 20f, 30f);

            _root.SetPitch(40f);
            Assert.That(_root.rotation, Is.EqualTo(Quaternion.Euler(40f, 20f, 30f)).Using(QuaternionEqualityComparer.Instance));

            _root.SetYaw(50f);
            Assert.That(_root.rotation, Is.EqualTo(Quaternion.Euler(40f, 50f, 30f)).Using(QuaternionEqualityComparer.Instance));

            _root.SetRoll(60f);
            Assert.That(_root.rotation, Is.EqualTo(Quaternion.Euler(40f, 50f, 60f)).Using(QuaternionEqualityComparer.Instance));
        }

        /// <summary>
        /// В редакторе вызов на отсутствующем объекте игнорируется.
        /// </summary>
        [Test]
        public void Setters_WithNullTransform_DoNothing()
        {
            Transform missing = null;

            Assert.DoesNotThrow(() =>
            {
                missing.SetX(1f);
                missing.SetY(1f);
                missing.SetZ(1f);
                missing.SetPitch(1f);
                missing.SetYaw(1f);
                missing.SetRoll(1f);
            });
        }

        /// <summary>
        /// Глубина равна числу предков объекта.
        /// </summary>
        /// <param name="depth">Ожидаемая глубина.</param>
        [TestCase(0)]
        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        [TestCase(8)]
        [TestCase(12)]
        public void AbsoluteDepth_ReturnsAncestorCount(int depth)
        {
            var current = _root;
            for (var i = 0; i < depth; i++)
            {
                current = CreateChild(current);
            }

            Assert.That(current.AbsoluteDepth(), Is.EqualTo(depth));
        }

        /// <summary>
        /// Компонент ищется только у непосредственного родителя.
        /// </summary>
        [Test]
        public void GetComponentFromParent_ReturnsParentComponent()
        {
            var collider = _root.gameObject.AddComponent<BoxCollider>();
            var child = CreateChild(_root);
            var nested = CreateChild(child);

            Assert.That(child.GetComponentFromParent<BoxCollider>(), Is.SameAs(collider));
            Assert.That(nested.GetComponentFromParent<BoxCollider>() == null, Is.True);
            Assert.That(_root.GetComponentFromParent<BoxCollider>(), Is.Null);
        }

        /// <summary>
        /// Компонент ищется у родителя и у его родителя.
        /// </summary>
        [Test]
        public void GetComponentFromParentOrHisParent_SearchesTwoLevels()
        {
            var collider = _root.gameObject.AddComponent<BoxCollider>();
            var child = CreateChild(_root);
            var nested = CreateChild(child);
            var deep = CreateChild(nested);

            Assert.That(child.GetComponentFromParentOrHisParent<BoxCollider>(), Is.SameAs(collider));
            Assert.That(nested.GetComponentFromParentOrHisParent<BoxCollider>(), Is.SameAs(collider));
            Assert.That(deep.GetComponentFromParentOrHisParent<BoxCollider>() == null, Is.True);
            Assert.That(child.GetComponentFromParentOrHisParent<SphereCollider>(), Is.Null);
            Assert.That(_root.GetComponentFromParentOrHisParent<BoxCollider>(), Is.Null);
        }

        private static Transform CreateChild(Transform parent)
        {
            var child = new GameObject("Child").transform;
            child.SetParent(parent, false);
            return child;
        }
        #endregion
    }
}
