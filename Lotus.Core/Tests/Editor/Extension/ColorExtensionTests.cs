using NUnit.Framework;

using UnityEngine;
using UnityEngine.TestTools.Utils;

namespace Lotus.Core.Extension
{
    /// <summary>
    /// Тесты <see cref="XUnityColorExtension"/> и <see cref="XUnityColor32Extension"/>.
    /// </summary>
    public class ColorExtensionTests
    {
        #region Main methods
        /// <summary>
        /// Цвет записывается байтовыми каналами через запятую.
        /// </summary>
        [Test]
        public void SerializeToString_FormatsChannels()
        {
            var color = new Color(1f, 0f, 0.5f, 1f);
            var color32 = new Color32(10, 20, 30, 40);

            Assert.That(color.SerializeToString(), Is.EqualTo("255,0,128,255"));
            Assert.That(color32.SerializeToString(), Is.EqualTo("10,20,30,40"));
            Assert.That(XUnityColor.DeserializeFromString(Color.red.SerializeToString()), Is.EqualTo(Color.red));
            Assert.That(XUnityColor32.DeserializeFromString(color32.SerializeToString()), Is.EqualTo(color32));
        }

        /// <summary>
        /// Каналы упаковываются в целое число в порядке RGBA.
        /// </summary>
        [Test]
        public void ToRGBA_PacksChannels()
        {
            var color32 = new Color32(0x12, 0x34, 0x56, 0x78);

            Assert.That(color32.ToRGBA(), Is.EqualTo(0x12345678));
            Assert.That(color32.ToColor().ToRGBA(), Is.EqualTo(0x12345678));
        }

        /// <summary>
        /// Значения каналов вне диапазона ограничиваются.
        /// </summary>
        [Test]
        public void ToRGBA_ClampsChannels()
        {
            Assert.That(new Color(2f, -1f, 2f, -1f).ToRGBA(), Is.EqualTo(unchecked((int)0xFF00FF00)));
        }

        /// <summary>
        /// Цвет переводится в байтовые представления и обратно.
        /// </summary>
        [Test]
        public void Conversions_PreserveChannels()
        {
            var color = new Color(1f, 0f, 0.5f, 1f);

            Assert.That(color.ToColor32(), Is.EqualTo(new Color32(255, 0, 128, 255)));
            Assert.That(new Color(2f, -1f, 2f, -1f).ToColor32(), Is.EqualTo(new Color32(255, 0, 255, 0)));

            var tColor = color.ToTColor();
            Assert.That(tColor.R, Is.EqualTo(255));
            Assert.That(tColor.G, Is.EqualTo(0));
            Assert.That(tColor.B, Is.EqualTo(128));
            Assert.That(tColor.A, Is.EqualTo(255));

            Assert.That(new Color32(255, 0, 51, 255).ToColor(),
                Is.EqualTo(new Color(1f, 0f, 0.2f, 1f)).Using(ColorEqualityComparer.Instance));
        }

        /// <summary>
        /// Обычное сравнение не учитывает альфа-канал, а сравнение с альфой учитывает.
        /// </summary>
        [Test]
        public void Approximately_ComparesChannels()
        {
            var color = new Color(0.5f, 0.5f, 0.5f, 1f);
            var transparent = new Color(0.5f, 0.5f, 0.5f, 0f);

            Assert.That(color.Approximately(transparent, 0.01f), Is.True);
            Assert.That(color.ApproximatelyWithAlpha(transparent, 0.01f), Is.False);
            Assert.That(color.ApproximatelyWithAlpha(new Color(0.505f, 0.5f, 0.5f, 1f), 0.01f), Is.True);
            Assert.That(color.Approximately(new Color(0.6f, 0.5f, 0.5f, 1f), 0.01f), Is.False);
            Assert.That(color.Approximately(new Color(0.5f, 0.6f, 0.5f, 1f), 0.01f), Is.False);
            Assert.That(color.Approximately(new Color(0.5f, 0.5f, 0.6f, 1f), 0.01f), Is.False);
        }

        /// <summary>
        /// Инверсия меняет цвет и сохраняет альфа-канал.
        /// </summary>
        [Test]
        public void Inverted_KeepsAlpha()
        {
            Assert.That(new Color(1f, 0f, 0.25f, 0.5f).Inverted(),
                Is.EqualTo(new Color(0f, 1f, 0.75f, 0.5f)).Using(ColorEqualityComparer.Instance));
        }

        /// <summary>
        /// Каждый метод With меняет только свой канал.
        /// </summary>
        [Test]
        public void With_ChangesSingleChannel()
        {
            var color = new Color(0.1f, 0.2f, 0.3f, 0.4f);

            Assert.That(color.WithRed(1f), Is.EqualTo(new Color(1f, 0.2f, 0.3f, 0.4f)));
            Assert.That(color.WithGreen(1f), Is.EqualTo(new Color(0.1f, 1f, 0.3f, 0.4f)));
            Assert.That(color.WithBlue(1f), Is.EqualTo(new Color(0.1f, 0.2f, 1f, 0.4f)));
            Assert.That(color.WithAlpha(1f), Is.EqualTo(new Color(0.1f, 0.2f, 0.3f, 1f)));
        }
        #endregion
    }
}
