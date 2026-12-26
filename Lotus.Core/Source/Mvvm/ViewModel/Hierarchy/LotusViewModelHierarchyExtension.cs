using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Lotus.Core
{
    /** \addtogroup CoreViewModel
    *@{*/
    /// <summary>
    /// Статический класс, реализующий методы расширения для типа <see cref="ILotusViewModelHierarchy"/>
    /// по аналогии с <see cref="XTreeNodeExtension"/>.
    /// </summary>
    public static class XViewModelHierarchyExtension
    {
        #region Comparers
        /// <summary>
        /// Компаратор для сравнения элементов ViewModel иерархии по свойству <see cref="ILotusTreeNode.Order"/> их модели.
        /// </summary>
        public sealed class ViewModelHierarchyOrderComparer : IComparer<ILotusViewModelHierarchy>, IComparer
        {
            /// <summary>
            /// Сравнение элементов ViewModel иерархии по свойству <see cref="ILotusTreeNode.Order"/> их модели.
            /// </summary>
            /// <param name="x">Первый элемент ViewModel.</param>
            /// <param name="y">Второй элемент ViewModel.</param>
            /// <returns>Результат сравнения.</returns>
            public int Compare(ILotusViewModelHierarchy? x, ILotusViewModelHierarchy? y)
            {
                if (ReferenceEquals(x, y)) return 0;
                if (x is null) return -1;
                if (y is null) return 1;

                var orderX = x.Model is ILotusTreeNode nodeX ? nodeX.Order : int.MaxValue;
                var orderY = y.Model is ILotusTreeNode nodeY ? nodeY.Order : int.MaxValue;
                return orderX.CompareTo(orderY);
            }

            /// <summary>
            /// Сравнение элементов ViewModel иерархии по свойству <see cref="ILotusTreeNode.Order"/> их модели.
            /// </summary>
            /// <param name="x">Первый элемент ViewModel.</param>
            /// <param name="y">Второй элемент ViewModel.</param>
            /// <returns>Результат сравнения.</returns>
            public int Compare(object? x, object? y)
            {
                return Compare(x as ILotusViewModelHierarchy, y as ILotusViewModelHierarchy);
            }
        }

        /// <summary>
        /// Глобальный компаратор для сравнения элементов ViewModel иерархии по порядку <see cref="ILotusTreeNode.Order"/> их модели.
        /// </summary>
        public static readonly ViewModelHierarchyOrderComparer CompareByOrder = new();
        #endregion

        #region State operations
        /// <summary>
        /// Итеративное раскрытие текущего элемента ViewModel и всех его потомков.
        /// </summary>
        /// <param name="this">Текущий элемент ViewModel.</param>
        public static void ExpandAll(this ILotusViewModelHierarchy @this)
        {
            ArgumentNullException.ThrowIfNull(@this);

            @this.IsExpanded = true;
            @this.VisitDescendants(vm => vm.IsExpanded = true);
        }

        /// <summary>
        /// Итеративное сворачивание текущего элемента ViewModel и всех его потомков.
        /// </summary>
        /// <param name="this">Текущий элемент ViewModel.</param>
        public static void CollapseAll(this ILotusViewModelHierarchy @this)
        {
            ArgumentNullException.ThrowIfNull(@this);

            @this.IsExpanded = false;
            @this.VisitDescendants(vm => vm.IsExpanded = false);
        }

        /// <summary>
        /// Итеративное выделение текущего элемента ViewModel и всех его потомков флажком.
        /// </summary>
        /// <param name="this">Текущий элемент ViewModel.</param>
        public static void CheckAll(this ILotusViewModelHierarchy @this)
        {
            ArgumentNullException.ThrowIfNull(@this);

            @this.IsChecked = true;
            @this.VisitDescendants(vm => vm.IsChecked = true);
        }

        /// <summary>
        /// Итеративное снятие флажка выделения с текущего элемента ViewModel и всех его потомков.
        /// </summary>
        /// <param name="this">Текущий элемент ViewModel.</param>
        public static void UncheckAll(this ILotusViewModelHierarchy @this)
        {
            ArgumentNullException.ThrowIfNull(@this);

            @this.IsChecked = false;
            @this.VisitDescendants(vm => vm.IsChecked = false);
        }

        /// <summary>
        /// Итеративно обновляет <see cref="ILotusViewModel.IsChecked"/> всех родителей текущего элемента вверх по иерархии.
        /// Устанавливает true, если все дочерние элементы отмечены; null — если отмечен хотя бы один; false — если не отмечен ни один.
        /// </summary>
        /// <param name="this">Текущий элемент ViewModel.</param>
        public static void UpdateParentsCheck(this ILotusViewModelHierarchy @this)
        {
            ArgumentNullException.ThrowIfNull(@this);

            var visited = new HashSet<ILotusViewModelHierarchy> { @this };
            var current = @this.IParent;

            while (current != null && visited.Add(current))
            {
                var children = current.IViewModels;
                if (children == null || children.Count == 0)
                {
                    break;
                }

                var hasAnyCheckedOrIndeterminate = false;
                var allChecked = true;
                var hasChildren = false;

                for (var i = 0; i < children.Count; i++)
                {
                    if (children[i] is ILotusViewModelHierarchy childVm)
                    {
                        hasChildren = true;
                        if (childVm.IsChecked != false)
                        {
                            hasAnyCheckedOrIndeterminate = true;
                        }
                        if (childVm.IsChecked != true)
                        {
                            allChecked = false;
                        }
                    }
                }

                if (!hasChildren)
                {
                    break;
                }

                if (hasAnyCheckedOrIndeterminate)
                {
                    current.IsChecked = allChecked ? true : null;
                }
                else
                {
                    current.IsChecked = false;
                }

                current = current.IParent;
            }
        }
        #endregion

        #region State multi selected operations
        /// <summary>
        /// Итеративное выделение текущего элемента ViewModel и всех его потомков.
        /// </summary>
        /// <param name="this">Текущий элемент ViewModel.</param>
        public static void SelectAll(this ILotusViewModelHierarchy @this)
        {
            ArgumentNullException.ThrowIfNull(@this);

            if (@this.CanSelect())
            {
                @this.IsSelected = true;
            }

            @this.VisitDescendants(vm =>
            {
                if (vm.CanSelect())
                {
                    vm.IsSelected = true;
                }
            });
        }

        /// <summary>
        /// Итеративное снятие выделения с текущего элемента ViewModel и всех его потомков.
        /// </summary>
        /// <param name="this">Текущий элемент ViewModel.</param>
        public static void UnselectAll(this ILotusViewModelHierarchy @this)
        {
            ArgumentNullException.ThrowIfNull(@this);

            @this.IsSelected = false;
            @this.VisitDescendants(vm => vm.IsSelected = false);
        }

        /// <summary>
        /// Итеративное получение всех выделенных дочерних элементов ViewModel в поддереве.
        /// </summary>
        /// <param name="this">Текущий элемент ViewModel.</param>
        /// <param name="includeSelf">Включать ли сам текущий элемент в результат, если он выделен.</param>
        /// <returns>Список выделенных элементов ViewModel.</returns>
        public static List<ILotusViewModelHierarchy> GetSelectedDescendants(this ILotusViewModelHierarchy @this, bool includeSelf = false)
        {
            ArgumentNullException.ThrowIfNull(@this);

            var result = new List<ILotusViewModelHierarchy>();
            if (includeSelf && @this.IsSelected)
            {
                result.Add(@this);
            }

            @this.VisitDescendants(vm =>
            {
                if (vm.IsSelected)
                {
                    result.Add(vm);
                }
            });

            return result;
        }

        /// <summary>
        /// Проверка наличия хотя бы одного выделенного потомка у текущего элемента ViewModel.
        /// </summary>
        /// <param name="this">Текущий элемент ViewModel.</param>
        /// <returns><c>true</c>, если среди потомков есть хотя бы один выделенный элемент.</returns>
        public static bool HasSelectedDescendants(this ILotusViewModelHierarchy @this)
        {
            ArgumentNullException.ThrowIfNull(@this);

            return @this.FindDescendants(vm => !ReferenceEquals(vm, @this) && vm.IsSelected) != null;
        }
        #endregion

        #region Hierarchy & Collection operations
        /// <summary>
        /// Проверка, является ли текущий элемент предком (или совпадает) для указанного элемента ViewModel (защита от циклов).
        /// </summary>
        /// <param name="this">Потенциальный предок.</param>
        /// <param name="viewModel">Проверяемый элемент ViewModel.</param>
        /// <returns>True, если элемент является потомком или совпадает с текущим.</returns>
        public static bool IsAncestorOf(this ILotusViewModelHierarchy @this, ILotusViewModelHierarchy? viewModel)
        {
            ArgumentNullException.ThrowIfNull(@this);

            var current = viewModel;
            var visited = new HashSet<ILotusViewModelHierarchy>();

            while (current != null && visited.Add(current))
            {
                if (ReferenceEquals(current, @this))
                {
                    return true;
                }
                current = current.IParent;
            }

            return false;
        }

        /// <summary>
        /// Фильтрация коллекции элементов ViewModel с оставлением только верхнеуровневых узлов
        /// (исключаются <c>null</c>, дубликаты и узлы, чей предок уже присутствует в исходной коллекции).
        /// Сохраняет исходный относительный порядок элементов.
        /// </summary>
        /// <param name="nodes">Исходная коллекция элементов ViewModel.</param>
        /// <returns>Список верхнеуровневых элементов ViewModel.</returns>
        public static List<ILotusViewModelHierarchy> FilterTopLevelNodes(this IEnumerable<ILotusViewModelHierarchy?> nodes)
        {
            ArgumentNullException.ThrowIfNull(nodes);

            var uniqueNodes = new List<ILotusViewModelHierarchy>();
            var nodeSet = new HashSet<ILotusViewModelHierarchy>();

            foreach (var node in nodes)
            {
                if (node != null && nodeSet.Add(node))
                {
                    uniqueNodes.Add(node);
                }
            }

            if (uniqueNodes.Count <= 1)
            {
                return uniqueNodes;
            }

            var result = new List<ILotusViewModelHierarchy>(uniqueNodes.Count);
            for (var i = 0; i < uniqueNodes.Count; i++)
            {
                var candidate = uniqueNodes[i];
                var hasAncestorInSelection = false;
                var visitedAncestors = new HashSet<ILotusViewModelHierarchy> { candidate };
                var currentParent = candidate.IParent;

                while (currentParent != null && visitedAncestors.Add(currentParent))
                {
                    if (nodeSet.Contains(currentParent))
                    {
                        hasAncestorInSelection = true;
                        break;
                    }
                    currentParent = currentParent.IParent;
                }

                if (!hasAncestorInSelection)
                {
                    result.Add(candidate);
                }
            }

            return result;
        }

        /// <summary>
        /// Получение индекса расположения элемента ViewModel в коллекции дочерних элементов родителя.
        /// </summary>
        /// <param name="this">Текущий элемент ViewModel.</param>
        /// <returns>Индекс расположения или -1.</returns>
        public static int GetIndexViewModel(this ILotusViewModelHierarchy @this)
        {
            ArgumentNullException.ThrowIfNull(@this);

            if (@this.IParent?.IViewModels is IList listViewModels)
            {
                return listViewModels.IndexOf(@this);
            }

            return -1;
        }

        /// <summary>
        /// Перемещение элемента ViewModel в новое положение внутри текущего родителя с корректным учётом сдвига индексов.
        /// </summary>
        /// <param name="this">Текущий элемент ViewModel.</param>
        /// <param name="newIndex">Целевой индекс расположения.</param>
        public static void MoveViewModel(this ILotusViewModelHierarchy @this, int newIndex)
        {
            ArgumentNullException.ThrowIfNull(@this);

            var listViewModels = @this.IParent?.IViewModels;
            if (listViewModels == null || newIndex < 0 || newIndex >= listViewModels.Count) return;

            var currentIndex = listViewModels.IndexOf(@this);
            if (currentIndex == -1 || currentIndex == newIndex) return;

            var item = listViewModels[currentIndex];
            listViewModels.RemoveAt(currentIndex);

            // Если удаляли элемент до целевой позиции, целевой индекс сдвигается на 1 влево
            var targetIndex = currentIndex < newIndex ? newIndex - 1 : newIndex;
            if (targetIndex > listViewModels.Count)
            {
                targetIndex = listViewModels.Count;
            }

            listViewModels.Insert(targetIndex, item);
        }

        /// <summary>
        /// Очистить и добавить дочерние элементы ViewModel из коллекции.
        /// </summary>
        /// <param name="this">Текущий элемент ViewModel.</param>
        /// <param name="list">Коллекция добавляемых элементов ViewModel.</param>
        public static void ClearAndAddViewModels(this ILotusViewModelHierarchy @this, IEnumerable<ILotusViewModelHierarchy> list)
        {
            ArgumentNullException.ThrowIfNull(@this);
            ArgumentNullException.ThrowIfNull(list);

            var listViewModels = @this.IViewModels;
            if (listViewModels == null) return;

            for (var i = 0; i < listViewModels.Count; i++)
            {
                if (listViewModels[i] is ILotusViewModelHierarchy existing)
                {
                    existing.IParent = null;
                }
            }

            listViewModels.Clear();

            foreach (var vm in list)
            {
                if (vm == null || vm.IsAncestorOf(@this)) continue;

                vm.IParent = @this;
                vm.IOwner = @this.IOwner;
                vm.Level = @this.Level + 1;
                listViewModels.Add(vm);
            }
        }

        /// <summary>
        /// Добавить дочерние элементы ViewModel из коллекции.
        /// </summary>
        /// <param name="this">Текущий элемент ViewModel.</param>
        /// <param name="list">Коллекция добавляемых элементов ViewModel.</param>
        public static void AddViewModels(this ILotusViewModelHierarchy @this, IEnumerable<ILotusViewModelHierarchy> list)
        {
            ArgumentNullException.ThrowIfNull(@this);
            ArgumentNullException.ThrowIfNull(list);

            var listViewModels = @this.IViewModels;
            if (listViewModels == null) return;

            foreach (var vm in list)
            {
                if (vm == null || vm.IsAncestorOf(@this)) continue;

                vm.IParent = @this;
                vm.IOwner = @this.IOwner;
                vm.Level = @this.Level + 1;
                listViewModels.Add(vm);
            }
        }

        /// <summary>
        /// Удалить дочерние элементы ViewModel по коллекции.
        /// </summary>
        /// <param name="this">Текущий элемент ViewModel.</param>
        /// <param name="list">Коллекция удаляемых элементов ViewModel.</param>
        public static void RemoveViewModels(this ILotusViewModelHierarchy @this, IEnumerable<ILotusViewModelHierarchy> list)
        {
            ArgumentNullException.ThrowIfNull(@this);
            ArgumentNullException.ThrowIfNull(list);

            var listViewModels = @this.IViewModels;
            if (listViewModels == null) return;

            foreach (var vm in list.ToArray())
            {
                if (vm == null) continue;

                if (listViewModels.Contains(vm))
                {
                    listViewModels.Remove(vm);
                    vm.IParent = null;
                }
            }
        }

        /// <summary>
        /// Добавить дочерний элемент ViewModel.
        /// </summary>
        /// <param name="this">Текущий элемент ViewModel.</param>
        /// <param name="viewModel">Добавляемый элемент ViewModel.</param>
        public static void AddViewModel(this ILotusViewModelHierarchy @this, ILotusViewModelHierarchy viewModel)
        {
            ArgumentNullException.ThrowIfNull(@this);
            ArgumentNullException.ThrowIfNull(viewModel);

            if (viewModel.IsAncestorOf(@this))
            {
                throw new InvalidOperationException("Невозможно добавить предка в качестве дочернего элемента (обнаружена циклическая ссылка).");
            }

            var listViewModels = @this.IViewModels;
            if (listViewModels != null)
            {
                viewModel.IParent = @this;
                viewModel.IOwner = @this.IOwner;
                viewModel.Level = @this.Level + 1;
                listViewModels.Add(viewModel);
            }
        }

        /// <summary>
        /// Вставить дочерний элемент ViewModel по указанному индексу.
        /// </summary>
        /// <param name="this">Текущий элемент ViewModel.</param>
        /// <param name="viewModel">Вставляемый элемент ViewModel.</param>
        /// <param name="index">Индекс вставки.</param>
        public static void InsertViewModel(this ILotusViewModelHierarchy @this, ILotusViewModelHierarchy viewModel, int index)
        {
            ArgumentNullException.ThrowIfNull(@this);
            ArgumentNullException.ThrowIfNull(viewModel);

            if (viewModel.IsAncestorOf(@this))
            {
                throw new InvalidOperationException("Невозможно вставить предка в качестве дочернего элемента (обнаружена циклическая ссылка).");
            }

            var listViewModels = @this.IViewModels;
            if (listViewModels != null)
            {
                var clampedIndex = Math.Clamp(index, 0, listViewModels.Count);
                viewModel.IParent = @this;
                viewModel.IOwner = @this.IOwner;
                viewModel.Level = @this.Level + 1;
                listViewModels.Insert(clampedIndex, viewModel);
            }
        }

        /// <summary>
        /// Удалить дочерний элемент ViewModel.
        /// </summary>
        /// <param name="this">Текущий элемент ViewModel.</param>
        /// <param name="viewModel">Удаляемый элемент ViewModel.</param>
        public static void RemoveViewModel(this ILotusViewModelHierarchy @this, ILotusViewModelHierarchy viewModel)
        {
            ArgumentNullException.ThrowIfNull(@this);
            ArgumentNullException.ThrowIfNull(viewModel);

            var listViewModels = @this.IViewModels;
            if (listViewModels != null && listViewModels.Contains(viewModel))
            {
                listViewModels.Remove(viewModel);
                viewModel.IParent = null;
            }
        }
        #endregion

        #region Traversal & Search (Iterative)
        /// <summary>
        /// Итеративно преобразовать в линейный список все дочерние элементы ViewModel и их потомков (прямой обход Pre-Order).
        /// </summary>
        /// <typeparam name="TViewModel">Целевой тип элемента в результирующем списке.</typeparam>
        /// <param name="this">Текущий элемент ViewModel.</param>
        /// <param name="transform">Опциональный преобразователь элементов.</param>
        /// <returns>Линейный список потомков.</returns>
        public static List<TViewModel> ToFlatListDescendants<TViewModel>(this ILotusViewModelHierarchy @this,
            Converter<ILotusViewModelHierarchy, TViewModel>? transform = null)
            where TViewModel : ILotusViewModelHierarchy
        {
            ArgumentNullException.ThrowIfNull(@this);

            var result = new List<TViewModel>();
            @this.VisitDescendants(vm =>
            {
                result.Add(transform != null ? transform(vm) : (TViewModel)vm);
            });
            return result;
        }

        /// <summary>
        /// Итеративно преобразовать в линейный список текущий элемент ViewModel и всех его потомков (прямой обход Pre-Order).
        /// </summary>
        /// <typeparam name="TViewModel">Целевой тип элемента в результирующем списке.</typeparam>
        /// <param name="this">Текущий элемент ViewModel.</param>
        /// <param name="transform">Опциональный преобразователь элементов.</param>
        /// <returns>Линейный список элементов.</returns>
        public static List<TViewModel> ToFlatListSelfAndDescendants<TViewModel>(this ILotusViewModelHierarchy @this,
            Converter<ILotusViewModelHierarchy, TViewModel>? transform = null)
            where TViewModel : ILotusViewModelHierarchy
        {
            ArgumentNullException.ThrowIfNull(@this);

            var result = new List<TViewModel>
            {
                transform != null ? transform(@this) : (TViewModel)@this
            };

            @this.VisitDescendants(vm =>
            {
                result.Add(transform != null ? transform(vm) : (TViewModel)vm);
            });

            return result;
        }

        /// <summary>
        /// Итеративный поиск в текущем элементе ViewModel и его потомках первого элемента, удовлетворяющего предикату (Pre-Order DFS).
        /// </summary>
        /// <param name="this">Текущий элемент ViewModel.</param>
        /// <param name="predicate">Предикат поиска.</param>
        /// <returns>Найденный элемент ViewModel или null.</returns>
        public static ILotusViewModelHierarchy? FindDescendants(this ILotusViewModelHierarchy @this, Predicate<ILotusViewModelHierarchy> predicate)
        {
            ArgumentNullException.ThrowIfNull(@this);
            ArgumentNullException.ThrowIfNull(predicate);

            if (predicate(@this))
            {
                return @this;
            }

            var stack = new Stack<ILotusViewModelHierarchy>();
            var visited = new HashSet<ILotusViewModelHierarchy> { @this };
            PushChildrenReverse(@this, stack);

            while (stack.Count > 0)
            {
                var current = stack.Pop();
                if (!visited.Add(current)) continue;

                if (predicate(current))
                {
                    return current;
                }

                PushChildrenReverse(current, stack);
            }

            return null;
        }

        /// <summary>
        /// Итеративный поиск в предках (включая текущий элемент ViewModel) первого элемента, удовлетворяющего предикату.
        /// </summary>
        /// <param name="this">Текущий элемент ViewModel.</param>
        /// <param name="predicate">Предикат поиска.</param>
        /// <returns>Найденный элемент ViewModel или null.</returns>
        public static ILotusViewModelHierarchy? FindAncestors(this ILotusViewModelHierarchy @this, Predicate<ILotusViewModelHierarchy> predicate)
        {
            ArgumentNullException.ThrowIfNull(@this);
            ArgumentNullException.ThrowIfNull(predicate);

            var visited = new HashSet<ILotusViewModelHierarchy>();
            var current = @this;

            while (current != null && visited.Add(current))
            {
                if (predicate(current))
                {
                    return current;
                }
                current = current.IParent;
            }

            return null;
        }

        /// <summary>
        /// Итеративное посещение каждого дочернего элемента ViewModel и его потомков в прямом порядке (Pre-Order DFS).
        /// </summary>
        /// <param name="this">Текущий элемент ViewModel.</param>
        /// <param name="callback">Действие над элементом ViewModel.</param>
        public static void VisitDescendants(this ILotusViewModelHierarchy @this, Action<ILotusViewModelHierarchy> callback)
        {
            ArgumentNullException.ThrowIfNull(@this);
            ArgumentNullException.ThrowIfNull(callback);

            if (@this.IViewModels == null || @this.IViewModels.Count == 0) return;

            var stack = new Stack<ILotusViewModelHierarchy>();
            var visited = new HashSet<ILotusViewModelHierarchy> { @this };
            PushChildrenReverse(@this, stack);

            while (stack.Count > 0)
            {
                var current = stack.Pop();
                if (!visited.Add(current)) continue;

                callback(current);
                PushChildrenReverse(current, stack);
            }
        }

        /// <summary>
        /// Итеративное посещение текущего элемента ViewModel и каждого его предка вверх по иерархии.
        /// </summary>
        /// <param name="this">Текущий элемент ViewModel.</param>
        /// <param name="callback">Действие над элементом ViewModel.</param>
        public static void VisitAncestors(this ILotusViewModelHierarchy @this, Action<ILotusViewModelHierarchy> callback)
        {
            ArgumentNullException.ThrowIfNull(@this);
            ArgumentNullException.ThrowIfNull(callback);

            var visited = new HashSet<ILotusViewModelHierarchy>();
            var current = @this;

            while (current != null && visited.Add(current))
            {
                callback(current);
                current = current.IParent;
            }
        }

        /// <summary>
        /// Добавление дочерних элементов ViewModel в стек в обратном порядке.
        /// </summary>
        /// <param name="viewModel">Текущий элемент ViewModel.</param>
        /// <param name="stack">Стек дочерних элементов.</param>
        private static void PushChildrenReverse(ILotusViewModelHierarchy viewModel, Stack<ILotusViewModelHierarchy> stack)
        {
            var children = viewModel.IViewModels;
            if (children == null) return;

            for (var i = children.Count - 1; i >= 0; i--)
            {
                if (children[i] is ILotusViewModelHierarchy child)
                {
                    stack.Push(child);
                }
            }
        }
        #endregion

        #region Maintenance & Sorting
        /// <summary>
        /// Итеративное восстановление ссылок <see cref="ILotusViewModelHierarchy.IParent"/>,
        /// <see cref="ILotusOwnedObject.IOwner"/> и уровней вложенности <see cref="ILotusViewModelHierarchy.Level"/> у всех потомков.
        /// </summary>
        /// <param name="this">Текущий элемент ViewModel.</param>
        public static void UpdateParentsDescendants(this ILotusViewModelHierarchy @this)
        {
            ArgumentNullException.ThrowIfNull(@this);

            if (@this.IViewModels == null || @this.IViewModels.Count == 0) return;

            var stack = new Stack<ILotusViewModelHierarchy>();
            var visited = new HashSet<ILotusViewModelHierarchy> { @this };
            stack.Push(@this);

            while (stack.Count > 0)
            {
                var parent = stack.Pop();
                var children = parent.IViewModels;
                if (children == null) continue;

                for (var i = 0; i < children.Count; i++)
                {
                    if (children[i] is not ILotusViewModelHierarchy child || !visited.Add(child)) continue;

                    child.IParent = parent;
                    child.IOwner = parent.IOwner;
                    child.Level = parent.Level + 1;
                    stack.Push(child);
                }
            }
        }

        /// <summary>
        /// Итеративное присваивание моделям (<see cref="ILotusTreeNode.Order"/>) всех дочерних элементов ViewModel и их потомков индекса в соответствии с позицией в списке.
        /// </summary>
        /// <param name="this">Текущий элемент ViewModel.</param>
        public static void UpdateOrderDescendants(this ILotusViewModelHierarchy @this)
        {
            ArgumentNullException.ThrowIfNull(@this);

            if (@this.IViewModels == null || @this.IViewModels.Count == 0) return;

            var stack = new Stack<ILotusViewModelHierarchy>();
            var visited = new HashSet<ILotusViewModelHierarchy> { @this };
            stack.Push(@this);

            while (stack.Count > 0)
            {
                var parent = stack.Pop();
                var children = parent.IViewModels;
                if (children == null) continue;

                for (var i = 0; i < children.Count; i++)
                {
                    if (children[i] is not ILotusViewModelHierarchy child || !visited.Add(child)) continue;

                    if (child.Model is ILotusTreeNode treeNode)
                    {
                        treeNode.Order = i;
                    }
                    stack.Push(child);
                }
            }
        }

        /// <summary>
        /// Сортировка непосредственных дочерних элементов ViewModel по свойству <see cref="ILotusTreeNode.Order"/> их модели (либо по переданному компаратору).
        /// </summary>
        /// <param name="this">Текущий элемент ViewModel.</param>
        /// <param name="comparer">Опциональный компаратор (по умолчанию <see cref="CompareByOrder"/>).</param>
        public static void SortChilds(this ILotusViewModelHierarchy @this, IComparer<ILotusViewModelHierarchy>? comparer = null)
        {
            ArgumentNullException.ThrowIfNull(@this);

            var listViewModels = @this.IViewModels;
            if (listViewModels == null || listViewModels.Count <= 1) return;

            var activeComparer = comparer ?? CompareByOrder;

            if (listViewModels is ArrayList arrayList)
            {
                arrayList.Sort(activeComparer as IComparer ?? CompareByOrder);
                return;
            }

            var sorted = listViewModels.Cast<ILotusViewModelHierarchy>()
                .OrderBy(vm => vm, activeComparer)
                .ToArray();

            var listType = listViewModels.GetType();
            var moveMethod = listType.GetMethod("Move", [typeof(int), typeof(int)]);

            if (moveMethod != null)
            {
                // Оптимальная перестановка для ObservableCollection / ListArray (сохраняет привязки и генерирует Move вместо Reset)
                for (var targetIndex = 0; targetIndex < sorted.Length; targetIndex++)
                {
                    var currentIndex = listViewModels.IndexOf(sorted[targetIndex]);
                    if (currentIndex != -1 && currentIndex != targetIndex)
                    {
                        moveMethod.Invoke(listViewModels, [currentIndex, targetIndex]);
                    }
                }
            }
            else
            {
                for (var i = 0; i < sorted.Length; i++)
                {
                    if (!ReferenceEquals(listViewModels[i], sorted[i]))
                    {
                        listViewModels[i] = sorted[i];
                    }
                }
            }
        }

        /// <summary>
        /// Итеративная сортировка всех дочерних элементов ViewModel и их потомков.
        /// </summary>
        /// <param name="this">Текущий элемент ViewModel.</param>
        /// <param name="comparer">Опциональный компаратор (по умолчанию <see cref="CompareByOrder"/>).</param>
        public static void SortDescendants(this ILotusViewModelHierarchy @this, IComparer<ILotusViewModelHierarchy>? comparer = null)
        {
            ArgumentNullException.ThrowIfNull(@this);

            @this.SortChilds(comparer);
            @this.VisitDescendants(vm => vm.SortChilds(comparer));
        }
        #endregion
    }
    /**@}*/
}
