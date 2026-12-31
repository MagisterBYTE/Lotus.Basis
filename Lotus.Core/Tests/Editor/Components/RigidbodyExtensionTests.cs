using NUnit.Framework;

using UnityEngine;

namespace Lotus.Core.Components
{
    /// <summary>
    /// Тесты <see cref="XRigidbodyExtension"/> в режиме редактора.
    /// </summary>
    public class RigidbodyExtensionTests
    {
        #region Fields
        private Rigidbody _rigidbody;
        #endregion

        #region Setup methods
        /// <summary>
        /// Создание физического тела перед каждым тестом.
        /// </summary>
        [SetUp]
        public void SetUp()
        {
            _rigidbody = new GameObject("Body").AddComponent<Rigidbody>();
        }

        /// <summary>
        /// Удаление физического тела после каждого теста.
        /// </summary>
        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_rigidbody.gameObject);
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Фиксируются все оси перемещения и вращения.
        /// </summary>
        [Test]
        public void FreezeAll_FreezesAllAxes()
        {
            _rigidbody.FreezeAll();

            Assert.That(_rigidbody.constraints, Is.EqualTo(RigidbodyConstraints.FreezeAll));
        }

        /// <summary>
        /// Фиксируются только оси перемещения.
        /// </summary>
        [Test]
        public void FreezePosition_FreezesPositionAxes()
        {
            _rigidbody.FreezePosition();

            Assert.That(_rigidbody.constraints, Is.EqualTo(RigidbodyConstraints.FreezePosition));
        }

        /// <summary>
        /// Фиксируются только оси вращения.
        /// </summary>
        [Test]
        public void FreezeRotation_FreezesRotationAxes()
        {
            _rigidbody.FreezeRotation();

            Assert.That(_rigidbody.constraints, Is.EqualTo(RigidbodyConstraints.FreezeRotation));
        }

        /// <summary>
        /// Исключённые оси остаются свободными.
        /// </summary>
        [Test]
        public void FreezeAllExcept_KeepsExcludedAxesFree()
        {
            _rigidbody.FreezeAllExcept(RigidbodyConstraints.FreezeRotation);

            Assert.That(_rigidbody.constraints, Is.EqualTo(RigidbodyConstraints.FreezePosition));
        }
        #endregion
    }
}
