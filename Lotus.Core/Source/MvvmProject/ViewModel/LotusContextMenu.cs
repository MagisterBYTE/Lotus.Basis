using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Lotus.Core.MvvmProject
{
    /// <summary>
    /// Реализация логической сущности контекстного меню (заменяет устаревший CUIContextMenu).
    /// </summary>
    public class LotusContextMenu : LotusCommandBarElementBase, ILotusContextMenu
    {
        private object? _targetContext;

        /// <summary>
        /// Инициализирует новый экземпляр контекстного меню.
        /// </summary>
        public LotusContextMenu(string? id = null, object? targetContext = null)
        {
            Id = string.IsNullOrWhiteSpace(id) ? $"ContextMenu_{Guid.NewGuid():N}" : id;
            Items = new ObservableCollection<ILotusCommandItem>();
            TargetContext = targetContext;
        }

        /// <inheritdoc />
        public string Id { get; }

        /// <inheritdoc />
        public object? TargetContext
        {
            get => _targetContext;
            set
            {
                if (SetProperty(ref _targetContext, value))
                {
                    PropagateContext(Items, value);
                }
            }
        }

        /// <inheritdoc />
        public ObservableCollection<ILotusCommandItem> Items { get; }

        /// <inheritdoc />
        public ILotusContextMenu AddItem(ILotusCommandItem item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            if (_targetContext != null && item.CommandParameter == null)
            {
                item.CommandParameter = _targetContext;
            }

            var index = 0;
            while (index < Items.Count && Items[index].Order <= item.Order)
            {
                index++;
            }

            Items.Insert(index, item);
            return this;
        }

        /// <inheritdoc />
        public ILotusContextMenu AddSeparator(int order = 0)
        {
            return AddItem(LotusCommandItem.CreateSeparator(order));
        }

        /// <inheritdoc />
        public void Clear()
        {
            Items.Clear();
        }

        private static void PropagateContext(IEnumerable<ILotusCommandItem> items, object? context)
        {
            foreach (var item in items)
            {
                item.CommandParameter = context;
                if (item.Children.Count > 0)
                {
                    PropagateContext(item.Children, context);
                }
            }
        }
    }
}
