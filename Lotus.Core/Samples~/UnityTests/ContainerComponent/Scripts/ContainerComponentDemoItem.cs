using System;
using UnityEngine;

namespace Lotus.Core.UnityTests
{
    /// <summary>
    /// Visual item stored in <see cref="ContainerComponent{TItem}"/> by <see cref="ContainerComponentDemo"/>.
    /// </summary>
    public sealed class ContainerComponentDemoItem : MonoBehaviour, IComparable<ContainerComponentDemoItem>
    {
        [SerializeField] private string _title = "Item";
        [SerializeField] private int _value;
        [SerializeField] private Color _tint = Color.white;
        [SerializeField] private SpriteRenderer _background;
        [SerializeField] private TextMesh _label;

        public string Title => _title;
        public int Value => _value;
        public Color Tint => _tint;

        public void Setup(string title, int value, Color tint)
        {
            _title = title;
            _value = value;
            _tint = tint;
            Refresh();
        }

        public int CompareTo(ContainerComponentDemoItem other)
        {
            return other == null ? 1 : _value.CompareTo(other._value);
        }

        private void OnValidate()
        {
            Refresh();
        }

        private void Refresh()
        {
            if (_background != null)
            {
                _background.color = _tint;
            }

            if (_label != null)
            {
                _label.text = $"{_title}  [{_value}]";
            }
        }
    }
}
