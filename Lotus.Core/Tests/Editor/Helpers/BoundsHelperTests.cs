using NUnit.Framework;

using UnityEngine;

namespace Lotus.Core.Helpers
{
    /// <summary>
    /// Тесты <see cref="XUnityBounds"/> и <see cref="XUnityBoundsInt"/>.
    /// </summary>
    public class BoundsHelperTests
    {
        #region Main methods
        /// <summary>
        /// Bounds читается центром и половинами размеров.
        /// </summary>
        [Test]
        public void Bounds_DeserializeFromString_ReadsCenterAndExtents()
        {
            var bounds = XUnityBounds.DeserializeFromString("1;2;3;2;3;4");

            Assert.That(bounds.center, Is.EqualTo(new Vector3(1f, 2f, 3f)));
            Assert.That(bounds.extents, Is.EqualTo(new Vector3(2f, 3f, 4f)));
        }

        /// <summary>
        /// Объект преобразуется в Bounds по фактическому типу.
        /// </summary>
        [Test]
        public void Bounds_ToBounds_ConvertsSupportedValues()
        {
            var bounds = new Bounds(new Vector3(1f, 2f, 3f), new Vector3(4f, 6f, 8f));
            var boundsInt = new BoundsInt(-1, 2, 3, 4, 5, 6);

            Assert.That(XUnityBounds.ToBounds(bounds), Is.EqualTo(bounds));
            Assert.That(XUnityBounds.ToBounds("1;2;3;2;3;4"), Is.EqualTo(bounds));
            Assert.That(XUnityBounds.ToBounds(boundsInt), Is.EqualTo(new Bounds(boundsInt.center, boundsInt.size)));
            Assert.That(XUnityBounds.ToBounds(null), Is.EqualTo(new Bounds()));
        }

        /// <summary>
        /// BoundsInt читается позицией и размером.
        /// </summary>
        [Test]
        public void BoundsInt_DeserializeFromString_ReadsPositionAndSize()
        {
            var bounds = XUnityBoundsInt.DeserializeFromString("-1;2;3;4;5;6");

            Assert.That(bounds, Is.EqualTo(new BoundsInt(-1, 2, 3, 4, 5, 6)));
        }

        /// <summary>
        /// Объект преобразуется в BoundsInt по фактическому типу.
        /// </summary>
        [Test]
        public void BoundsInt_ToBounds_ConvertsSupportedValues()
        {
            var boundsInt = new BoundsInt(-1, 2, 3, 4, 5, 6);
            var bounds = new Bounds(new Vector3(1.9f, 2.9f, 3.9f), new Vector3(4.9f, 5.9f, 6.9f));

            Assert.That(XUnityBoundsInt.ToBounds(boundsInt), Is.EqualTo(boundsInt));
            Assert.That(XUnityBoundsInt.ToBounds("-1;2;3;4;5;6"), Is.EqualTo(boundsInt));
            Assert.That(XUnityBoundsInt.ToBounds(bounds),
                Is.EqualTo(new BoundsInt(bounds.center.ToInt(), bounds.size.ToInt())));
            Assert.That(XUnityBoundsInt.ToBounds(null), Is.EqualTo(new BoundsInt()));
        }
        #endregion
    }
}
