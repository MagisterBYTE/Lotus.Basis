using NUnit.Framework;

using UnityEngine;

namespace Lotus.Core.Helpers
{
    /// <summary>
    /// Тесты <see cref="XUnityLayerMask"/>.
    /// </summary>
    public class CommonHelperTests
    {
        #region Main methods
        /// <summary>
        /// Маска собирается по именам и индексам слоев.
        /// </summary>
        [Test]
        public void NamesAndNumbers_BuildMask()
        {
            var ui = LayerMask.NameToLayer("UI");
            var water = LayerMask.NameToLayer("Water");

            Assert.That(XUnityLayerMask.NamesToMask(new[] { "UI", "Water" }).value,
                Is.EqualTo((1 << ui) | (1 << water)));
            Assert.That(XUnityLayerMask.LayerNumbersToMask(new[] { ui, water }).value,
                Is.EqualTo((1 << ui) | (1 << water)));
        }

        /// <summary>
        /// Устаревшие методы создания маски совпадают с текущим API.
        /// </summary>
        [Test]
        public void Create_MatchesCurrentApi()
        {
            var names = new[] { "UI", "Water" };
            var numbers = new[] { LayerMask.NameToLayer("UI"), LayerMask.NameToLayer("Water") };

#pragma warning disable CS0618
            Assert.That(XUnityLayerMask.Create(names).value, Is.EqualTo(XUnityLayerMask.NamesToMask(names).value));
            Assert.That(XUnityLayerMask.Create(numbers).value, Is.EqualTo(XUnityLayerMask.LayerNumbersToMask(numbers).value));
#pragma warning restore CS0618
        }

        /// <summary>
        /// Объект преобразуется в маску слоев по фактическому типу.
        /// </summary>
        [Test]
        public void ToLayerMask_ConvertsSupportedValues()
        {
            LayerMask mask = LayerMask.GetMask("UI");

            Assert.That(XUnityLayerMask.ToLayerMask(mask).value, Is.EqualTo(mask.value));
            Assert.That(XUnityLayerMask.ToLayerMask("UI").value, Is.EqualTo(LayerMask.NameToLayer("UI")));
            Assert.That(XUnityLayerMask.ToLayerMask(7).value, Is.EqualTo(7));
            Assert.That(XUnityLayerMask.ToLayerMask(null).value, Is.EqualTo(0));
        }
        #endregion
    }
}
