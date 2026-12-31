using NUnit.Framework;

using UnityEngine;

namespace Lotus.Core.Helpers
{
    /// <summary>
    /// Тесты <see cref="XUnityRect"/>, <see cref="XUnityRectInt"/>, <see cref="XUnityRectOffset"/> и <see cref="TRectSetH"/>.
    /// </summary>
    public class RectHelperTests
    {
        #region Fields
        private readonly Rect _rect = new Rect(10f, 20f, 100f, 50f);
        private readonly RectInt _rectInt = new RectInt(10, 20, 100, 50);
        #endregion

        #region Main methods
        /// <summary>
        /// Прямоугольники читаются из строки с разделителем точка с запятой.
        /// </summary>
        [Test]
        public void DeserializeFromString_ReadsComponents()
        {
            Assert.That(XUnityRect.DeserializeFromString("10;20;100;50"), Is.EqualTo(_rect));
            Assert.That(XUnityRectInt.DeserializeFromString("10;20;100;50"), Is.EqualTo(_rectInt));

            var offset = XUnityRectOffset.DeserializeFromString("1;2;3;4");
            Assert.That(offset.left, Is.EqualTo(1));
            Assert.That(offset.top, Is.EqualTo(2));
            Assert.That(offset.right, Is.EqualTo(3));
            Assert.That(offset.bottom, Is.EqualTo(4));
        }

        /// <summary>
        /// Пересечение возвращает общую область или пустой прямоугольник.
        /// </summary>
        [Test]
        public void IntersectRect_ReturnsOverlap()
        {
            Assert.That(XUnityRect.IntersectRect(_rect, new Rect(60f, 40f, 100f, 100f)),
                Is.EqualTo(new Rect(60f, 40f, 50f, 30f)));
            Assert.That(XUnityRect.IntersectRect(_rect, new Rect(500f, 500f, 1f, 1f)), Is.EqualTo(Rect.zero));

            Assert.That(XUnityRectInt.IntersectRect(_rectInt, new RectInt(60, 40, 100, 100)),
                Is.EqualTo(new RectInt(60, 40, 50, 30)));
            Assert.That(XUnityRectInt.IntersectRect(_rectInt, new RectInt(500, 500, 1, 1)), Is.EqualTo(new RectInt()));
        }

        /// <summary>
        /// Объединение охватывает оба прямоугольника.
        /// </summary>
        [Test]
        public void UnionRect_ReturnsBoundingRect()
        {
            Assert.That(XUnityRect.UnionRect(_rect, new Rect(0f, 30f, 20f, 100f)),
                Is.EqualTo(new Rect(0f, 20f, 110f, 110f)));
            Assert.That(XUnityRectInt.UnionRect(_rectInt, new RectInt(0, 30, 20, 100)),
                Is.EqualTo(new RectInt(0, 20, 110, 110)));
        }

        /// <summary>
        /// Объект преобразуется в прямоугольник по фактическому типу.
        /// </summary>
        [Test]
        public void ToRect_ConvertsSupportedValues()
        {
            Assert.That(XUnityRect.ToRect(_rect), Is.EqualTo(_rect));
            Assert.That(XUnityRect.ToRect("10;20;100;50"), Is.EqualTo(_rect));
            Assert.That(XUnityRect.ToRect(_rectInt), Is.EqualTo(_rect));
            Assert.That(XUnityRect.ToRect(null), Is.EqualTo(Rect.zero));

            Assert.That(XUnityRectInt.ToRect(_rectInt), Is.EqualTo(_rectInt));
            Assert.That(XUnityRectInt.ToRect("10;20;100;50"), Is.EqualTo(_rectInt));
            Assert.That(XUnityRectInt.ToRect(new Rect(10.9f, 20.9f, 100.9f, 50.9f)), Is.EqualTo(_rectInt));
            Assert.That(XUnityRectInt.ToRect(null), Is.EqualTo(new RectInt(0, 0, 0, 0)));
        }

        /// <summary>
        /// Конструктор по процентам делит ширину и ставит зазор в один пиксель.
        /// </summary>
        [Test]
        public void RectSetH_Constructor_SplitsByPercent()
        {
            var set = new TRectSetH(new Rect(10f, 20f, 100f, 30f), 25f, 75f);

            Assert.That(set.Count, Is.EqualTo(2));
            Assert.That(set[0], Is.EqualTo(new Rect(10f, 20f, 25f, 30f)));
            Assert.That(set[1], Is.EqualTo(new Rect(36f, 20f, 75f, 30f)));
            Assert.That(set.X, Is.EqualTo(10f));
            Assert.That(set.Y, Is.EqualTo(20f));
            Assert.That(set.Height, Is.EqualTo(30f));
            Assert.That(set.Width, Is.EqualTo(101f));
        }

        /// <summary>
        /// Разбивка для колонок резервирует место под индекс и учитывает число элементов.
        /// </summary>
        [Test]
        public void RectSetH_CreateForColumnsFromPercent_AddsIndexColumn()
        {
            var set = TRectSetH.CreateForColumnsFromPercent(new Rect(0f, 0f, 200f, 20f), 2, 50f, 50f);

            Assert.That(set.Count, Is.EqualTo(3));
            Assert.That(set[0], Is.EqualTo(new Rect(0f, 0f, 12f, 20f)));
            Assert.That(set[1].x, Is.EqualTo(13f));
            Assert.That(set[1].width, Is.EqualTo(93f));
            Assert.That(set[2].x, Is.EqualTo(107f));
            Assert.That(set[2].width, Is.EqualTo(93f));

            var wideIndex = TRectSetH.CreateForColumnsFromPercent(new Rect(0f, 0f, 200f, 20f), 10, 100f);
            Assert.That(wideIndex[0].width, Is.EqualTo(16f));

            var fallback = TRectSetH.CreateForColumnsFromPercent(new Rect(10f, 20f, 100f, 30f), 0, 25f, 75f);
            Assert.That(fallback.Count, Is.EqualTo(2));
            Assert.That(fallback[0], Is.EqualTo(new Rect(10f, 20f, 25f, 30f)));
        }

        /// <summary>
        /// Свойства и индексатор сдвигают набор и меняют выбранный прямоугольник.
        /// </summary>
        [Test]
        public void RectSetH_PropertiesAndIndexer_UpdateRects()
        {
            var set = new TRectSetH(new Rect(10f, 20f, 100f, 30f), 25f, 75f);

            set.X = 0f;
            Assert.That(set[0].x, Is.EqualTo(0f));
            Assert.That(set[1].x, Is.EqualTo(25f));

            set.Y = 5f;
            Assert.That(set[0].y, Is.EqualTo(5f));
            Assert.That(set[1].y, Is.EqualTo(5f));

            set.Height = 40f;
            Assert.That(set[0].height, Is.EqualTo(40f));
            Assert.That(set[1].height, Is.EqualTo(40f));

            var width = set.Width;
            set.Width = 10f;
            Assert.That(set.Width, Is.EqualTo(width));

            set[1] = new Rect(50f, 8f, 20f, 12f);
            Assert.That(set[1], Is.EqualTo(new Rect(50f, 8f, 20f, 12f)));
            Assert.That(set.ToString(), Is.EqualTo("X:0,Y:5,W:70,H:40"));
        }
        #endregion
    }
}
