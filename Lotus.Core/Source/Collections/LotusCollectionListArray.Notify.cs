using System.Collections.Specialized;
using System.ComponentModel;

namespace Lotus.Core
{
    public partial class ListArray<TItem>
    {
        #region Notify methods
        /// <summary>
        /// Вспомогательный метод для нотификации о переустановке коллекции.
        /// </summary>
        public void NotifyCollectionReset()
        {
            PropertyChanged?.Invoke(this, PropertyArgsCount);
            PropertyChanged?.Invoke(this, PropertyArgsIndexer);
            CollectionChanged?.Invoke(this, CollectionArgsReset);
        }

        /// <summary>
        /// Вспомогательный метод для нотификации об очистки коллекции.
        /// </summary>
        public void NotifyCollectionClear()
        {
            NotifyCollectionReset();
        }

        /// <summary>
        /// Уведомление об изменении количества элементов и зависящих от него свойств.
        /// </summary>
        /// <param name="oldCount">Прежнее количество элементов.</param>
        /// <param name="oldMaxCount">Прежнее максимальное количество элементов.</param>
        private void NotifyCountChanged(int oldCount, int oldMaxCount)
        {
            if (!_isNotify) return;

            PropertyChanged?.Invoke(this, PropertyArgsCount);
            PropertyChanged?.Invoke(this, PropertyArgsIndexer);
            NotifyStateChanged(oldCount, oldMaxCount);
        }

        /// <summary>
        /// Уведомление об изменении свойств <see cref="IsEmpty"/> и <see cref="IsFill"/>, если их значение изменилось.
        /// </summary>
        /// <param name="oldCount">Прежнее количество элементов.</param>
        /// <param name="oldMaxCount">Прежнее максимальное количество элементов.</param>
        private void NotifyStateChanged(int oldCount, int oldMaxCount)
        {
            if (!_isNotify) return;

            var isEmptyChanged = (oldCount == 0) != IsEmpty;
            var isFillChanged = (oldCount == oldMaxCount) != IsFill;

            if (isEmptyChanged)
            {
                PropertyChanged?.Invoke(this, PropertyArgsIsEmpty);
            }

            if (isFillChanged)
            {
                PropertyChanged?.Invoke(this, PropertyArgsIsFill);
            }
        }

        /// <summary>
        /// Уведомление о переустановке коллекции с изменением количества элементов.
        /// </summary>
        /// <param name="oldCount">Прежнее количество элементов.</param>
        /// <param name="oldMaxCount">Прежнее максимальное количество элементов.</param>
        private void NotifyReset(int oldCount, int oldMaxCount)
        {
            if (!_isNotify) return;

            NotifyCountChanged(oldCount, oldMaxCount);
            CollectionChanged?.Invoke(this, CollectionArgsReset);
        }

        /// <summary>
        /// Уведомление о добавлении одного элемента.
        /// </summary>
        /// <param name="item">Элемент.</param>
        /// <param name="index">Индекс элемента.</param>
        /// <param name="oldMaxCount">Прежнее максимальное количество элементов.</param>
        private protected void NotifyAdded(TItem? item, int index, int oldMaxCount)
        {
            if (!_isNotify) return;

            NotifyCountChanged(_count - 1, oldMaxCount);
            NotifyCollectionChanged(NotifyCollectionChangedAction.Add, item, index);
        }

        /// <summary>
        /// Уведомление об удалении одного элемента.
        /// </summary>
        /// <param name="item">Элемент.</param>
        /// <param name="index">Прежний индекс элемента.</param>
        private protected void NotifyRemoved(TItem? item, int index)
        {
            if (!_isNotify) return;

            NotifyCountChanged(_count + 1, _maxCount);
            NotifyCollectionChanged(NotifyCollectionChangedAction.Remove, item, index);
        }

        /// <summary>
        /// Уведомление о замене элемента.
        /// </summary>
        /// <param name="oldItem">Прежний элемент.</param>
        /// <param name="newItem">Новый элемент.</param>
        /// <param name="index">Индекс элемента.</param>
        private protected void NotifyReplaced(TItem? oldItem, TItem? newItem, int index)
        {
            if (!_isNotify) return;

            NotifyPropertyChanged(PropertyArgsIndexer);
            NotifyCollectionChanged(NotifyCollectionChangedAction.Replace, oldItem, newItem, index);
        }
        #endregion

        #region Interface INotifyPropertyChanged
        /// <summary>
        /// Событие срабатывает ПОСЛЕ изменения свойства.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Вспомогательный метод для нотификации изменений свойства.
        /// </summary>
        /// <param name="propertyName">Имя свойства.</param>
        public void NotifyPropertyChanged(string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Вспомогательный метод для нотификации изменений свойства.
        /// </summary>
        /// <param name="args">Аргументы события.</param>
        public void NotifyPropertyChanged(PropertyChangedEventArgs args)
        {
            PropertyChanged?.Invoke(this, args);
        }
        #endregion

        #region Interface INotifyCollectionChanged
        /// <summary>
        /// Событие для информирование событий коллекций.
        /// </summary>
        public event NotifyCollectionChangedEventHandler? CollectionChanged;

        /// <summary>
        /// Вспомогательный метод для нотификации изменений коллекции.
        /// </summary>
        /// <param name="action">Действие с коллекцией.</param>
        /// <param name="item">Элемент коллекции.</param>
        /// <param name="index">Индекс элемента.</param>
        protected void NotifyCollectionChanged(NotifyCollectionChangedAction action, object? item, int index)
        {
            CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(action, item, index));
        }

        /// <summary>
        /// Вспомогательный метод для нотификации изменений коллекции.
        /// </summary>
        /// <param name="action">Действие с коллекцией.</param>
        /// <param name="item">Элемент коллекции.</param>
        /// <param name="index">Индекс элемента.</param>
        /// <param name="oldIndex">Предыдущий индекс элемента.</param>
        protected void NotifyCollectionChanged(NotifyCollectionChangedAction action, object? item, int index, int oldIndex)
        {
            CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(action, item, index, oldIndex));
        }

        /// <summary>
        /// Вспомогательный метод для нотификации изменений коллекции.
        /// </summary>
        /// <param name="action">Действие с коллекцией.</param>
        /// <param name="oldItem">Элемент коллекции.</param>
        /// <param name="newItem">Элемент коллекции.</param>
        /// <param name="index">Индекс элемента.</param>
        protected void NotifyCollectionChanged(NotifyCollectionChangedAction action, object? oldItem, object? newItem, int index)
        {
            CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(action, newItem, oldItem, index));
        }
        #endregion
    }
}
