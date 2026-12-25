
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Collections.ObjectModel;

namespace Lotus.Core
{
    /** \addtogroup CoreTreeNode
    *@{*/
    /// <summary>
    /// Статический класс, реализующий методы расширения для типов <see cref="ILotusTreeNode"/> и <see cref="ILotusTreeNodeState"/>.
    /// </summary>
    public static class XTreeNodeExtension
    {
        #region Comparers
        /// <summary>
        /// Компаратор для сравнения узлов дерева по свойству <see cref="ILotusTreeNode.Order"/>.
        /// </summary>
        public sealed class TreeNodeOrderComparer : IComparer<ILotusTreeNode>, IComparer
        {
            /// <summary>
            /// Сравнение узлов дерева по свойству <see cref="ILotusTreeNode.Order"/>.
            /// </summary>
            /// <param name="x">Первый узел.</param>
            /// <param name="y">Второй узел.</param>
            /// <returns>Результат сравнения.</returns>
            public int Compare(ILotusTreeNode? x, ILotusTreeNode? y)
            {
                if (ReferenceEquals(x, y)) return 0;
                if (x is null) return -1;
                if (y is null) return 1;
                return x.Order.CompareTo(y.Order);
            }

            /// <summary>
            /// Сравнение узлов дерева по свойству <see cref="ILotusTreeNode.Order"/>.
            /// </summary>
            /// <param name="x">Первый узел.</param>
            /// <param name="y">Второй узел.</param>
            /// <returns>Результат сравнения.</returns>
            public int Compare(object? x, object? y)
            {
                return Compare(x as ILotusTreeNode, y as ILotusTreeNode);
            }
        }

        /// <summary>
        /// Глобальный компаратор для сравнения узлов по их порядку <see cref="ILotusTreeNode.Order"/>.
        /// </summary>
        public static readonly TreeNodeOrderComparer CompareByOrder = new();
        #endregion

        #region State operations (ILotusTreeNodeState)
        /// <summary>
        /// Итеративное раскрытие текущего узла и всех его потомков.
        /// </summary>
        /// <param name="this">Текущий узел.</param>
        public static void ExpandAll(this ILotusTreeNodeState @this)
        {
            ArgumentNullException.ThrowIfNull(@this);

            @this.IsExpanded = true;
            @this.VisitDescendants(node =>
            {
                if (node is ILotusTreeNodeState stateNode)
                {
                    stateNode.IsExpanded = true;
                }
            });
        }

        /// <summary>
        /// Итеративное сворачивание текущего узла и всех его потомков.
        /// </summary>
        /// <param name="this">Текущий узел.</param>
        public static void CollapseAll(this ILotusTreeNodeState @this)
        {
            ArgumentNullException.ThrowIfNull(@this);

            @this.IsExpanded = false;
            @this.VisitDescendants(node =>
            {
                if (node is ILotusTreeNodeState stateNode)
                {
                    stateNode.IsExpanded = false;
                }
            });
        }

        /// <summary>
        /// Итеративное выделение текущего узла и всех его потомков флажком.
        /// </summary>
        /// <param name="this">Текущий узел.</param>
        public static void CheckAll(this ILotusTreeNodeState @this)
        {
            ArgumentNullException.ThrowIfNull(@this);

            @this.IsChecked = true;
            @this.VisitDescendants(node =>
            {
                if (node is ILotusTreeNodeState stateNode)
                {
                    stateNode.IsChecked = true;
                }
            });
        }

        /// <summary>
        /// Итеративное снятие флажка выделения с текущего узла и всех его потомков.
        /// </summary>
        /// <param name="this">Текущий узел.</param>
        public static void UncheckAll(this ILotusTreeNodeState @this)
        {
            ArgumentNullException.ThrowIfNull(@this);

            @this.IsChecked = false;
            @this.VisitDescendants(node =>
            {
                if (node is ILotusTreeNodeState stateNode)
                {
                    stateNode.IsChecked = false;
                }
            });
        }

        /// <summary>
        /// Итеративно обновляет <see cref="ILotusTreeNodeState.IsChecked"/> всех родителей текущего узла вверх по дереву.
        /// Устанавливает true, если все вложенные узлы отмечены; null — если отмечен хотя бы один; false — если не отмечен ни один.
        /// </summary>
        /// <param name="this">Текущий узел.</param>
        public static void UpdateParentsCheck(this ILotusTreeNodeState @this)
        {
            ArgumentNullException.ThrowIfNull(@this);

            var visited = new HashSet<ILotusTreeNode> { @this };
            var current = @this.IParentTreeNode;

            while (current != null && visited.Add(current))
            {
                if (current is not ILotusTreeNodeState parentState || current.IChildNodes == null)
                {
                    current = current.IParentTreeNode;
                    continue;
                }

                var hasAnyCheckedOrIndeterminate = false;
                var allChecked = true;
                var hasChildren = false;

                foreach (var child in current.IChildNodes)
                {
                    if (child is ILotusTreeNodeState childState)
                    {
                        hasChildren = true;
                        if (childState.IsChecked != false)
                        {
                            hasAnyCheckedOrIndeterminate = true;
                        }
                        if (childState.IsChecked != true)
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
                    parentState.IsChecked = allChecked ? true : null;
                }
                else
                {
                    parentState.IsChecked = false;
                }

                current = current.IParentTreeNode;
            }
        }
        #endregion

        #region Hierarchy & Collection operations
        /// <summary>
        /// Проверка, является ли текущий узел предком (или совпадает) для указанного узла (защита от циклов).
        /// </summary>
        /// <param name="this">Потенциальный предок.</param>
        /// <param name="node">Проверяемый узел.</param>
        /// <returns>True, если узел является потомком или совпадает с текущим.</returns>
        public static bool IsAncestorOf(this ILotusTreeNode @this, ILotusTreeNode? node)
        {
            ArgumentNullException.ThrowIfNull(@this);

            var current = node;
            var visited = new HashSet<ILotusTreeNode>();

            while (current != null && visited.Add(current))
            {
                if (ReferenceEquals(current, @this))
                {
                    return true;
                }
                current = current.IParentTreeNode;
            }

            return false;
        }

        /// <summary>
        /// Получение индекса расположения узла в коллекции дочерних узлов родителя.
        /// </summary>
        /// <param name="this">Текущий узел.</param>
        /// <returns>Индекс расположения или -1.</returns>
        public static int GetIndexTreeNode(this ILotusTreeNode @this)
        {
            ArgumentNullException.ThrowIfNull(@this);

            if (@this.IParentTreeNode?.IChildNodes is IList listNodes)
            {
                return listNodes.IndexOf(@this);
            }

            if (@this.IParentTreeNode?.IChildNodes != null)
            {
                var index = 0;
                foreach (var item in @this.IParentTreeNode.IChildNodes)
                {
                    if (ReferenceEquals(item, @this))
                    {
                        return index;
                    }
                    index++;
                }
            }

            return -1;
        }

        /// <summary>
        /// Перемещение узла дерева в новое положение внутри текущего родителя с корректным учётом сдвига индексов.
        /// </summary>
        /// <param name="this">Текущий узел.</param>
        /// <param name="newIndex">Целевой индекс расположения.</param>
        public static void MoveTreeNode(this ILotusTreeNode @this, int newIndex)
        {
            ArgumentNullException.ThrowIfNull(@this);

            if (@this.IParentTreeNode?.IChildNodes is not IList listNodes) return;
            if (newIndex < 0 || newIndex >= listNodes.Count) return;

            var currentIndex = listNodes.IndexOf(@this);
            if (currentIndex == -1 || currentIndex == newIndex) return;

            var item = listNodes[currentIndex];
            listNodes.RemoveAt(currentIndex);

            // Если удаляли элемент до целевой позиции, целевой индекс сдвигается на 1 влево
            var targetIndex = currentIndex < newIndex ? newIndex - 1 : newIndex;
            if (targetIndex > listNodes.Count)
            {
                targetIndex = listNodes.Count;
            }

            listNodes.Insert(targetIndex, item);
        }

        /// <summary>
        /// Очистить и добавить дочерние узлы из коллекции.
        /// </summary>
        /// <param name="this">Текущий узел.</param>
        /// <param name="list">Коллекция добавляемых узлов.</param>
        public static void ClearAndAddTreeNodes(this ILotusTreeNode @this, IEnumerable<ILotusTreeNode> list)
        {
            ArgumentNullException.ThrowIfNull(@this);
            ArgumentNullException.ThrowIfNull(list);

            if (@this.IChildNodes is not IList listNodes) return;

            foreach (var existing in listNodes.OfType<ILotusTreeNode>())
            {
                existing.IParentTreeNode = null;
            }

            listNodes.Clear();

            foreach (var node in list)
            {
                if (node == null || node.IsAncestorOf(@this)) continue;

                node.IParentTreeNode = @this;
                listNodes.Add(node);
            }
        }

        /// <summary>
        /// Добавить дочерние узлы из коллекции.
        /// </summary>
        /// <param name="this">Текущий узел.</param>
        /// <param name="list">Коллекция добавляемых узлов.</param>
        public static void AddTreeNodes(this ILotusTreeNode @this, IEnumerable<ILotusTreeNode> list)
        {
            ArgumentNullException.ThrowIfNull(@this);
            ArgumentNullException.ThrowIfNull(list);

            if (@this.IChildNodes is not IList listNodes) return;

            foreach (var node in list)
            {
                if (node == null || node.IsAncestorOf(@this)) continue;

                node.IParentTreeNode = @this;
                listNodes.Add(node);
            }
        }

        /// <summary>
        /// Удалить дочерние узлы по коллекции.
        /// </summary>
        /// <param name="this">Текущий узел.</param>
        /// <param name="list">Коллекция удаляемых узлов.</param>
        public static void RemoveTreeNodes(this ILotusTreeNode @this, IEnumerable<ILotusTreeNode> list)
        {
            ArgumentNullException.ThrowIfNull(@this);
            ArgumentNullException.ThrowIfNull(list);

            if (@this.IChildNodes is not IList listNodes) return;

            foreach (var node in list.ToArray())
            {
                if (node == null) continue;

                if (listNodes.Contains(node))
                {
                    listNodes.Remove(node);
                    node.IParentTreeNode = null;
                }
            }
        }

        /// <summary>
        /// Добавить дочерний узел.
        /// </summary>
        /// <param name="this">Текущий узел.</param>
        /// <param name="node">Добавляемый узел.</param>
        public static void AddTreeNode(this ILotusTreeNode @this, ILotusTreeNode node)
        {
            ArgumentNullException.ThrowIfNull(@this);
            ArgumentNullException.ThrowIfNull(node);

            if (node.IsAncestorOf(@this))
            {
                throw new InvalidOperationException("Невозможно добавить предка в качестве дочернего узла (обнаружена циклическая ссылка).");
            }

            if (@this.IChildNodes is IList listNodes)
            {
                node.IParentTreeNode = @this;
                listNodes.Add(node);
            }
        }

        /// <summary>
        /// Вставить дочерний узел по указанному индексу.
        /// </summary>
        /// <param name="this">Текущий узел.</param>
        /// <param name="node">Вставляемый узел.</param>
        /// <param name="index">Индекс вставки.</param>
        public static void InsertTreeNode(this ILotusTreeNode @this, ILotusTreeNode node, int index)
        {
            ArgumentNullException.ThrowIfNull(@this);
            ArgumentNullException.ThrowIfNull(node);

            if (node.IsAncestorOf(@this))
            {
                throw new InvalidOperationException("Невозможно вставить предка в качестве дочернего узла (обнаружена циклическая ссылка).");
            }

            if (@this.IChildNodes is IList listNodes)
            {
                var clampedIndex = Math.Clamp(index, 0, listNodes.Count);
                node.IParentTreeNode = @this;
                listNodes.Insert(clampedIndex, node);
            }
        }

        /// <summary>
        /// Удалить дочерний узел.
        /// </summary>
        /// <param name="this">Текущий узел.</param>
        /// <param name="node">Удаляемый узел.</param>
        public static void RemoveTreeNode(this ILotusTreeNode @this, ILotusTreeNode node)
        {
            ArgumentNullException.ThrowIfNull(@this);
            ArgumentNullException.ThrowIfNull(node);

            if (@this.IChildNodes is IList listNodes && listNodes.Contains(node))
            {
                listNodes.Remove(node);
                node.IParentTreeNode = null;
            }
        }
        #endregion

        #region Traversal & Search (Iterative)
        /// <summary>
        /// Итеративно преобразовать в линейный список все дочерние узлы и их потомков (прямой обход Pre-Order).
        /// </summary>
        /// <typeparam name="TTreeNode">Целевой тип узла в результирующем списке.</typeparam>
        /// <param name="this">Текущий узел.</param>
        /// <param name="transform">Опциональный преобразователь узлов.</param>
        /// <returns>Линейный список потомков.</returns>
        public static List<TTreeNode> ToFlatListDescendants<TTreeNode>(this ILotusTreeNode @this,
            Converter<ILotusTreeNode, TTreeNode>? transform = null)
            where TTreeNode : ILotusTreeNode
        {
            ArgumentNullException.ThrowIfNull(@this);

            var result = new List<TTreeNode>();
            @this.VisitDescendants(node =>
            {
                result.Add(transform != null ? transform(node) : (TTreeNode)node);
            });
            return result;
        }

        /// <summary>
        /// Итеративно преобразовать в линейный список текущий узел и всех его потомков (прямой обход Pre-Order).
        /// </summary>
        /// <typeparam name="TTreeNode">Целевой тип узла в результирующем списке.</typeparam>
        /// <param name="this">Текущий узел.</param>
        /// <param name="transform">Опциональный преобразователь узлов.</param>
        /// <returns>Линейный список узлов.</returns>
        public static List<TTreeNode> ToFlatListSelfAndDescendants<TTreeNode>(this ILotusTreeNode @this,
            Converter<ILotusTreeNode, TTreeNode>? transform = null)
            where TTreeNode : ILotusTreeNode
        {
            ArgumentNullException.ThrowIfNull(@this);

            var result = new List<TTreeNode>
            {
                transform != null ? transform(@this) : (TTreeNode)@this
            };

            @this.VisitDescendants(node =>
            {
                result.Add(transform != null ? transform(node) : (TTreeNode)node);
            });

            return result;
        }

        /// <summary>
        /// Итеративный поиск в текущем узле и его потомках первого узла, удовлетворяющего предикату (Pre-Order DFS).
        /// </summary>
        /// <param name="this">Текущий узел.</param>
        /// <param name="predicate">Предикат поиска.</param>
        /// <returns>Найденный узел или null.</returns>
        public static ILotusTreeNode? FindDescendants(this ILotusTreeNode @this, Predicate<ILotusTreeNode> predicate)
        {
            ArgumentNullException.ThrowIfNull(@this);
            ArgumentNullException.ThrowIfNull(predicate);

            if (predicate(@this))
            {
                return @this;
            }

            var stack = new Stack<ILotusTreeNode>();
            var visited = new HashSet<ILotusTreeNode> { @this };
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
        /// Итеративный поиск в предках (включая текущий узел) первого узла, удовлетворяющего предикату.
        /// </summary>
        /// <param name="this">Текущий узел.</param>
        /// <param name="predicate">Предикат поиска.</param>
        /// <returns>Найденный узел или null.</returns>
        public static ILotusTreeNode? FindAncestors(this ILotusTreeNode @this, Predicate<ILotusTreeNode> predicate)
        {
            ArgumentNullException.ThrowIfNull(@this);
            ArgumentNullException.ThrowIfNull(predicate);

            var visited = new HashSet<ILotusTreeNode>();
            var current = @this;

            while (current != null && visited.Add(current))
            {
                if (predicate(current))
                {
                    return current;
                }
                current = current.IParentTreeNode;
            }

            return null;
        }

        /// <summary>
        /// Итеративное посещение каждого дочернего узла и его потомков в прямом порядке (Pre-Order DFS).
        /// </summary>
        /// <param name="this">Текущий узел.</param>
        /// <param name="callback">Действие над узлом.</param>
        public static void VisitDescendants(this ILotusTreeNode @this, Action<ILotusTreeNode> callback)
        {
            ArgumentNullException.ThrowIfNull(@this);
            ArgumentNullException.ThrowIfNull(callback);

            if (@this.IChildNodes == null) return;

            var stack = new Stack<ILotusTreeNode>();
            var visited = new HashSet<ILotusTreeNode> { @this };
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
        /// Итеративное посещение текущего узла и каждого его предка вверх по дереву.
        /// </summary>
        /// <param name="this">Текущий узел.</param>
        /// <param name="callback">Действие над узлом.</param>
        public static void VisitAncestors(this ILotusTreeNode @this, Action<ILotusTreeNode> callback)
        {
            ArgumentNullException.ThrowIfNull(@this);
            ArgumentNullException.ThrowIfNull(callback);

            var visited = new HashSet<ILotusTreeNode>();
            var current = @this;

            while (current != null && visited.Add(current))
            {
                callback(current);
                current = current.IParentTreeNode;
            }
        }

        /// <summary>
        /// Добавление дочерних узлов в стек в обратном порядке.
        /// </summary>
        /// <param name="node">Текущий узел.</param>
        /// <param name="stack">Стек дочерних узлов.</param>
        private static void PushChildrenReverse(ILotusTreeNode node, Stack<ILotusTreeNode> stack)
        {
            if (node.IChildNodes == null) return;

            if (node.IChildNodes is IList list)
            {
                for (var i = list.Count - 1; i >= 0; i--)
                {
                    if (list[i] is ILotusTreeNode child)
                    {
                        stack.Push(child);
                    }
                }
            }
            else
            {
                var buffer = node.IChildNodes.ToArray();
                for (var i = buffer.Length - 1; i >= 0; i--)
                {
                    if (buffer[i] != null)
                    {
                        stack.Push(buffer[i]);
                    }
                }
            }
        }
        #endregion

        #region Maintenance & Sorting
        /// <summary>
        /// Итеративное восстановление ссылок <see cref="ILotusTreeNode.IParentTreeNode"/> у всех потомков.
        /// </summary>
        /// <param name="this">Текущий узел.</param>
        public static void UpdateParentsDescendants(this ILotusTreeNode @this)
        {
            ArgumentNullException.ThrowIfNull(@this);

            if (@this.IChildNodes == null) return;

            var stack = new Stack<ILotusTreeNode>();
            var visited = new HashSet<ILotusTreeNode> { @this };
            stack.Push(@this);

            while (stack.Count > 0)
            {
                var parent = stack.Pop();
                if (parent.IChildNodes == null) continue;

                foreach (var child in parent.IChildNodes)
                {
                    if (child == null || !visited.Add(child)) continue;

                    child.IParentTreeNode = parent;
                    stack.Push(child);
                }
            }
        }

        /// <summary>
        /// Итеративное присваивание каждому дочернему узлу и его потомкам индекса <see cref="ILotusTreeNode.Order"/> в соответствии с позицией в списке.
        /// </summary>
        /// <param name="this">Текущий узел.</param>
        public static void UpdateOrderDescendants(this ILotusTreeNode @this)
        {
            ArgumentNullException.ThrowIfNull(@this);

            if (@this.IChildNodes == null) return;

            var stack = new Stack<ILotusTreeNode>();
            var visited = new HashSet<ILotusTreeNode> { @this };
            stack.Push(@this);

            while (stack.Count > 0)
            {
                var parent = stack.Pop();
                if (parent.IChildNodes == null) continue;

                var index = 0;
                foreach (var child in parent.IChildNodes)
                {
                    if (child == null || !visited.Add(child)) continue;

                    child.Order = index++;
                    stack.Push(child);
                }
            }
        }

        /// <summary>
        /// Сортировка непосредственных дочерних узлов по свойству <see cref="ILotusTreeNode.Order"/>.
        /// Корректно работает с <see cref="List{T}"/>, <see cref="ObservableCollection{T}"/> и любыми <see cref="IList"/>.
        /// </summary>
        /// <param name="this">Текущий узел.</param>
        public static void SortChilds(this ILotusTreeNode @this)
        {
            ArgumentNullException.ThrowIfNull(@this);

            if (@this.IChildNodes is not IList listNodes || listNodes.Count <= 1) return;

            if (listNodes is ArrayList arrayList)
            {
                arrayList.Sort(CompareByOrder);
                return;
            }

            // Извлекаем, сортируем и переупорядочиваем на месте без пересоздания коллекции
            var sorted = listNodes.Cast<ILotusTreeNode>()
                .OrderBy(n => n?.Order ?? int.MaxValue)
                .ToArray();

            var listType = listNodes.GetType();
            var moveMethod = listType.GetMethod("Move", [typeof(int), typeof(int)]);

            if (moveMethod != null)
            {
                // Оптимальная перестановка для ObservableCollection<T> (сохраняет привязки и генерирует Move вместо Reset)
                for (var targetIndex = 0; targetIndex < sorted.Length; targetIndex++)
                {
                    var currentIndex = listNodes.IndexOf(sorted[targetIndex]);
                    if (currentIndex != -1 && currentIndex != targetIndex)
                    {
                        moveMethod.Invoke(listNodes, [currentIndex, targetIndex]);
                    }
                }
            }
            else
            {
                for (var i = 0; i < sorted.Length; i++)
                {
                    if (!ReferenceEquals(listNodes[i], sorted[i]))
                    {
                        listNodes[i] = sorted[i];
                    }
                }
            }
        }

        /// <summary>
        /// Итеративная сортировка по свойству <see cref="ILotusTreeNode.Order"/> всех дочерних узлов и их потомков.
        /// </summary>
        /// <param name="this">Текущий узел.</param>
        public static void SortDescendants(this ILotusTreeNode @this)
        {
            ArgumentNullException.ThrowIfNull(@this);

            @this.SortChilds();
            @this.VisitDescendants(node => node.SortChilds());
        }
        #endregion
    }
    /**@}*/
}