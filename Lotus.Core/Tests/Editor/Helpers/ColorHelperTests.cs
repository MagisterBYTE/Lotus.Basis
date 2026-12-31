using NUnit.Framework;

using UnityEngine;
using UnityEngine.TestTools.Utils;

namespace Lotus.Core.Helpers
{
    /// <summary>
    /// Тесты <see cref="XUnityColor"/> и <see cref="XUnityColor32"/>.
    /// </summary>
    public class ColorHelperTests
    {
        #region Main methods
        /// <summary>
        /// Упакованное значение AARRGGBB разбирается на каналы цвета.
        /// </summary>
        [Test]
        public void FromBGRA_UnpacksChannels()
        {
            var color = XUnityColor.FromBGRA(0x80402010);

            Assert.That(color, Is.EqualTo(new Color(0x40 / 255f, 0x20 / 255f, 0x10 / 255f, 0x80 / 255f))
                .Using(ColorEqualityComparer.Instance));
            Assert.That(XUnityColor.Red, Is.EqualTo(Color.red).Using(ColorEqualityComparer.Instance));
            Assert.That(XUnityColor.White, Is.EqualTo(Color.white).Using(ColorEqualityComparer.Instance));
            Assert.That(XUnityColor.Transparent, Is.EqualTo(Color.clear).Using(ColorEqualityComparer.Instance));
            Assert.That(XUnityColor.AliceBlue, Is.EqualTo(new Color(0xF0 / 255f, 0xF8 / 255f, 1f, 1f))
                .Using(ColorEqualityComparer.Instance));
        }

        /// <summary>
        /// Новое значение записывается только при отличии каналов.
        /// </summary>
        [Test]
        public void SetColor_UpdatesOnlyWhenChanged()
        {
            var current = Color.red;

            Assert.That(XUnityColor.SetColor(ref current, Color.red), Is.False);
            Assert.That(current, Is.EqualTo(Color.red));
            Assert.That(XUnityColor.SetColor(ref current, Color.blue), Is.True);
            Assert.That(current, Is.EqualTo(Color.blue));
        }

        /// <summary>
        /// Цвет читается из строки с байтовыми каналами через запятую.
        /// </summary>
        [Test]
        public void DeserializeFromString_ReadsByteChannels()
        {
            Assert.That(XUnityColor.DeserializeFromString("255,0,128,255"),
                Is.EqualTo(new Color(1f, 0f, 128 / 255f, 1f)).Using(ColorEqualityComparer.Instance));
            Assert.That(XUnityColor32.DeserializeFromString("10,20,30,40"), Is.EqualTo(new Color32(10, 20, 30, 40)));
        }

        /// <summary>
        /// Объект преобразуется в цвет по фактическому типу.
        /// </summary>
        [Test]
        public void ToColor_ConvertsSupportedValues()
        {
            Assert.That(XUnityColor.ToColor(Color.green), Is.EqualTo(Color.green));
            Assert.That(XUnityColor.ToColor("255,0,0,255"), Is.EqualTo(Color.red).Using(ColorEqualityComparer.Instance));
            Assert.That(XUnityColor.ToColor(0xFFFF0000u), Is.EqualTo(Color.red).Using(ColorEqualityComparer.Instance));
            Assert.That(XUnityColor.ToColor(null), Is.EqualTo(XUnityColor.White));
            Assert.That(XUnityColor.ToColor(12), Is.EqualTo(XUnityColor.White));
        }
        #endregion
    }
}
