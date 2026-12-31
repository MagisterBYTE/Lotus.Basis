using NUnit.Framework;

using UnityEngine;

namespace Lotus.Core.Extension
{
    /// <summary>
    /// Тесты расширений <see cref="RectOffset"/>, <see cref="Bounds"/>, <see cref="BoundsInt"/> и <see cref="LayerMask"/>.
    /// </summary>
    public class CommonExtensionTests
    {
        #region Main methods
        /// <summary>
        /// RectOffset записывается в порядке left, top, right, bottom.
        /// </summary>
        [Test]
        public void RectOffset_SerializeToString_RoundTrips()
        {
            var offset = new RectOffset(1, 3, 2, 4);
            var text = offset.SerializeToString();

            Assert.That(text, Is.EqualTo("1;2;3;4"));
            Assert.That(XUnityRectOffset.DeserializeFromString(text).ToBorderDefault(), Is.EqualTo(new Vector4(1f, 2f, 3f, 4f)));
        }

        /// <summary>
        /// Границы спрайта переносятся в RectOffset и обратно.
        /// </summary>
        [Test]
        public void RectOffset_BorderSprite_RoundTrips()
        {
            var border = new Vector4(1f, 2f, 3f, 4f);
            var offset = new RectOffset();

            offset.SetFromBorderSprite(border);

            Assert.That(offset.left, Is.EqualTo(1));
            Assert.That(offset.bottom, Is.EqualTo(2));
            Assert.That(offset.right, Is.EqualTo(3));
            Assert.That(offset.top, Is.EqualTo(4));
            Assert.That(offset.ToBorderSprite(), Is.EqualTo(border));
            Assert.That(offset.ToBorderDefault(), Is.EqualTo(new Vector4(1f, 4f, 3f, 2f)));
        }

        /// <summary>
        /// Bounds записывается центром и половинами размеров.
        /// </summary>
        [Test]
        public void Bounds_SerializeToString_RoundTrips()
        {
            var bounds = new Bounds(new Vector3(1f, 2f, 3f), new Vector3(4f, 6f, 8f));
            var fractional = new Bounds(new Vector3(0.1f, -0.2f, 1e10f), new Vector3(0.3f, 0.7f, 1e-6f));

            Assert.That(bounds.SerializeToString(), Is.EqualTo("1;2;3;2;3;4"));
            Assert.That(XUnityBounds.DeserializeFromString(fractional.SerializeToString()), Is.EqualTo(fractional));
        }

        /// <summary>
        /// Возвращается наибольшая половина стороны объема.
        /// </summary>
        [Test]
        public void Bounds_GetMaxExtents_ReturnsLargestAxis()
        {
            Assert.That(new Bounds(Vector3.zero, new Vector3(6f, 2f, 4f)).GetMaxExtents(), Is.EqualTo(3f));
            Assert.That(new Bounds(Vector3.zero, new Vector3(2f, 8f, 4f)).GetMaxExtents(), Is.EqualTo(4f));
            Assert.That(new Bounds(Vector3.zero, new Vector3(2f, 4f, 10f)).GetMaxExtents(), Is.EqualTo(5f));
        }

        /// <summary>
        /// BoundsInt записывается позицией и размером.
        /// </summary>
        [Test]
        public void BoundsInt_SerializeToString_RoundTrips()
        {
            var bounds = new BoundsInt(-1, 2, 3, 4, 5, 6);
            var text = bounds.SerializeToString();

            Assert.That(text, Is.EqualTo("-1;2;3;4;5;6"));
            Assert.That(XUnityBoundsInt.DeserializeFromString(text), Is.EqualTo(bounds));
        }

        /// <summary>
        /// Возвращается наибольшая половина стороны целочисленного объема.
        /// </summary>
        [Test]
        public void BoundsInt_GetMaxExtents_ReturnsLargestHalfSide()
        {
            Assert.That(new BoundsInt(100, 0, 0, 2, 6, 4).GetMaxExtents(), Is.EqualTo(3f));
            Assert.That(new BoundsInt(0, 0, 0, 8, 2, 4).GetMaxExtents(), Is.EqualTo(4f));
            Assert.That(new BoundsInt(0, 0, 0, 2, 4, 10).GetMaxExtents(), Is.EqualTo(5f));
        }

        /// <summary>
        /// Инверсия маски меняет все биты.
        /// </summary>
        [Test]
        public void LayerMask_Inverse_FlipsBits()
        {
            LayerMask mask = 1;

            Assert.That(mask.Inverse().value, Is.EqualTo(~1));
        }

        /// <summary>
        /// Слои добавляются по имени и удаляются по имени или индексу.
        /// </summary>
        [Test]
        public void LayerMask_AddAndRemove_ChangeBits()
        {
            var ui = LayerMask.NameToLayer("UI");
            var water = LayerMask.NameToLayer("Water");
            LayerMask empty = 0;

            var mask = empty.AddToMask(new[] { "UI", "Water" });

            Assert.That(mask.value, Is.EqualTo((1 << ui) | (1 << water)));
            Assert.That(mask.RemoveFromMask(new[] { "UI" }).value, Is.EqualTo(1 << water));
            Assert.That(mask.RemoveFromMask(new[] { water }).value, Is.EqualTo(1 << ui));
        }

        /// <summary>
        /// Удаление по индексу работает для слоя без имени и пропускает недопустимые индексы.
        /// </summary>
        [Test]
        public void LayerMask_RemoveFromMask_HandlesUnnamedLayers()
        {
            var layer = 0;
            while (layer < 31 && !string.IsNullOrEmpty(LayerMask.LayerToName(layer)))
            {
                layer++;
            }

            Assume.That(string.IsNullOrEmpty(LayerMask.LayerToName(layer)), Is.True);
            LayerMask mask = -1;

            Assert.That(mask.RemoveFromMask(new[] { layer }).value, Is.EqualTo(~(1 << layer)));
            Assert.That(mask.RemoveFromMask(new[] { -1, 32 }).value, Is.EqualTo(-1));
        }

        /// <summary>
        /// Маска выводится списком имен слоев.
        /// </summary>
        [Test]
        public void LayerMask_ToNames_ListsLayers()
        {
            LayerMask mask = LayerMask.GetMask("Default", "UI");

            Assert.That(mask.MaskToNames(), Is.EqualTo(new[] { "Default", "UI" }));
            Assert.That(mask.MaskToString(), Is.EqualTo("Default, UI"));
            Assert.That(mask.MaskToString("|"), Is.EqualTo("Default|UI"));
            Assert.That(((LayerMask)0).MaskToNames(), Is.Empty);
        }
        #endregion
    }
}
