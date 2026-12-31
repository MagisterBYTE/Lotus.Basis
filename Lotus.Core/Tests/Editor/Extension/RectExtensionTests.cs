using NUnit.Framework;

using UnityEngine;

namespace Lotus.Core.Extension
{
    /// <summary>
    /// Тесты <see cref="XUnityRectExtension"/> и <see cref="XUnityRectIntExtension"/>.
    /// </summary>
    public class RectExtensionTests
    {
        #region Fields
        private readonly Rect _rect = new Rect(10f, 20f, 100f, 50f);
        private readonly RectInt _rectInt = new RectInt(10, 20, 100, 50);
        #endregion

        #region Main methods
        /// <summary>
        /// Прямоугольники записываются в строку и читаются обратно.
        /// </summary>
        [Test]
        public void SerializeToString_RoundTrips()
        {
            var rect = new Rect(0.1f, -2.5f, 100.3f, 50f);

            Assert.That(_rect.SerializeToString(), Is.EqualTo("10;20;100;50"));
            Assert.That(_rectInt.SerializeToString(), Is.EqualTo("10;20;100;50"));
            Assert.That(XUnityRect.DeserializeFromString(rect.SerializeToString()), Is.EqualTo(rect));
            Assert.That(XUnityRectInt.DeserializeFromString(_rectInt.SerializeToString()), Is.EqualTo(_rectInt));
        }

        /// <summary>
        /// Пересечение возвращает общую область или пустой прямоугольник.
        /// </summary>
        [Test]
        public void Intersect_ReturnsOverlap()
        {
            Assert.That(_rect.Intersect(new Rect(60f, 40f, 100f, 100f)), Is.EqualTo(new Rect(60f, 40f, 50f, 30f)));
            Assert.That(_rect.Intersect(new Rect(500f, 500f, 1f, 1f)), Is.EqualTo(Rect.zero));

            Assert.That(_rectInt.Intersect(new RectInt(60, 40, 100, 100)), Is.EqualTo(new RectInt(60, 40, 50, 30)));
            Assert.That(_rectInt.Intersect(new RectInt(500, 500, 1, 1)), Is.EqualTo(new RectInt()));
        }

        /// <summary>
        /// Объединение охватывает оба прямоугольника.
        /// </summary>
        [Test]
        public void Union_ReturnsBoundingRect()
        {
            Assert.That(_rect.Union(new Rect(0f, 30f, 20f, 100f)), Is.EqualTo(new Rect(0f, 20f, 110f, 110f)));
            Assert.That(_rectInt.Union(new RectInt(0, 30, 20, 100)), Is.EqualTo(new RectInt(0, 20, 110, 110)));
        }

        /// <summary>
        /// Размер меняется симметрично относительно центра.
        /// </summary>
        [Test]
        public void Inflate_ExpandsFromCenter()
        {
            Assert.That(_rect.Inflate(5f, 2f), Is.EqualTo(new Rect(5f, 18f, 110f, 54f)));
            Assert.That(_rectInt.Inflate(5, 2), Is.EqualTo(new RectInt(5, 18, 110, 54)));
        }

        /// <summary>
        /// Столбцы и строки делят прямоугольник на равные части.
        /// </summary>
        [Test]
        public void GetFromIndex_SplitsEvenly()
        {
            Assert.That(_rect.GetColumnFromIndex(4, 1), Is.EqualTo(new Rect(35f, 20f, 25f, 50f)));
            Assert.That(_rect.GetRowFromIndex(5, 2), Is.EqualTo(new Rect(10f, 40f, 100f, 10f)));
            Assert.That(_rectInt.GetColumnFromIndex(4, 1), Is.EqualTo(new RectInt(35, 20, 25, 50)));
            Assert.That(_rectInt.GetRowFromIndex(5, 2), Is.EqualTo(new RectInt(10, 40, 100, 10)));
        }

        /// <summary>
        /// Два столбца делят ширину в заданных долях.
        /// </summary>
        [Test]
        public void GetColumns_SplitsByFraction()
        {
            Rect one = default, two = default;

            _rect.GetColumns(0.25f, ref one, 0.75f, ref two, 0f, 0f);

            Assert.That(one, Is.EqualTo(new Rect(10f, 20f, 25f, 50f)));
            Assert.That(two, Is.EqualTo(new Rect(35f, 20f, 75f, 50f)));

            _rect.GetColumns(0.5f, ref one, 0.5f, ref two, 10f, 30f);
            Assert.That(one, Is.EqualTo(new Rect(20f, 20f, 30f, 50f)));
            Assert.That(two, Is.EqualTo(new Rect(50f, 20f, 30f, 50f)));
        }

        /// <summary>
        /// Целочисленные столбцы делят ширину в заданных долях с учетом смещений.
        /// </summary>
        [Test]
        public void GetColumns_RectInt_SplitsByFraction()
        {
            RectInt one = default, two = default;

            _rectInt.GetColumns(0.25f, ref one, 0.75f, ref two, 0, 0);
            Assert.That(one, Is.EqualTo(new RectInt(10, 20, 25, 50)));
            Assert.That(two, Is.EqualTo(new RectInt(35, 20, 75, 50)));

            _rectInt.GetColumns(0.5f, ref one, 0.5f, ref two, 10, 30);
            Assert.That(one, Is.EqualTo(new RectInt(20, 20, 30, 50)));
            Assert.That(two, Is.EqualTo(new RectInt(50, 20, 30, 50)));

            _rectInt.GetColumnsWithOffset(0.5f, ref one, 0.5f, ref two, 10, 30);
            Assert.That(one, Is.EqualTo(new RectInt(20, 20, 30, 50)));
            Assert.That(two, Is.EqualTo(new RectInt(50, 20, 30, 50)));

            _rectInt.GetColumnsWithOffsetRight(0.5f, ref one, 0.5f, ref two, 20);
            Assert.That(one, Is.EqualTo(new RectInt(10, 20, 40, 50)));
            Assert.That(two, Is.EqualTo(new RectInt(50, 20, 40, 50)));

            _rectInt.GetColumnsWithOffsetLeft(0.5f, ref one, 0.5f, ref two, 20);
            Assert.That(one, Is.EqualTo(new RectInt(30, 20, 40, 50)));
            Assert.That(two, Is.EqualTo(new RectInt(70, 20, 40, 50)));
        }

        /// <summary>
        /// Смещения уменьшают доступную для столбцов ширину.
        /// </summary>
        [Test]
        public void GetColumnsWithOffsets_RespectOffsets()
        {
            Rect one = default, two = default;

            _rect.GetColumnsWithOffset(0.5f, ref one, 0.5f, ref two, 10f, 30f);
            Assert.That(one, Is.EqualTo(new Rect(20f, 20f, 30f, 50f)));
            Assert.That(two, Is.EqualTo(new Rect(50f, 20f, 30f, 50f)));

            _rect.GetColumnsWithOffsetRight(0.5f, ref one, 0.5f, ref two, 20f);
            Assert.That(one, Is.EqualTo(new Rect(10f, 20f, 40f, 50f)));
            Assert.That(two, Is.EqualTo(new Rect(50f, 20f, 40f, 50f)));

            _rect.GetColumnsWithOffsetLeft(0.5f, ref one, 0.5f, ref two, 20f);
            Assert.That(one, Is.EqualTo(new Rect(30f, 20f, 40f, 50f)));
            Assert.That(two, Is.EqualTo(new Rect(70f, 20f, 40f, 50f)));
        }

        /// <summary>
        /// Смещение меняет позицию и сохраняет размер.
        /// </summary>
        [Test]
        public void GetFromOffset_MovesRect()
        {
            Assert.That(_rect.GetFromOffset(1f, 2f), Is.EqualTo(new Rect(11f, 22f, 100f, 50f)));
            Assert.That(_rect.GetFromOffsetX(1f), Is.EqualTo(new Rect(11f, 20f, 100f, 50f)));
            Assert.That(_rect.GetFromOffsetY(2f), Is.EqualTo(new Rect(10f, 22f, 100f, 50f)));

            Assert.That(_rectInt.GetFromOffset(1, 2), Is.EqualTo(new RectInt(11, 22, 100, 50)));
            Assert.That(_rectInt.GetFromOffsetX(1), Is.EqualTo(new RectInt(11, 20, 100, 50)));
            Assert.That(_rectInt.GetFromOffsetY(2), Is.EqualTo(new RectInt(10, 22, 100, 50)));
        }
        #endregion
    }
}
