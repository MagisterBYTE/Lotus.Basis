using System;
using System.Collections.Generic;
using System.Linq;

namespace Lotus.Core
{
    /** \addtogroup CoreTreeNode
    *@{*/
    /// <summary>
    /// Статический класс для построения и фильтрации иерархических деревьев.
    /// </summary>
    public static class LotusTreeNodeBuilder
    {
        /// <summary>
        /// Построение отфильтрованной копии дерева по указанному предикату.
        /// Если ни один узел в поддереве не удовлетворяет фильтру, возвращается <c>null</c>.
        /// </summary>
        /// <param name="rootNode">Исходный корневой узел.</param>
        /// <param name="filter">Предикат фильтрации узлов.</param>
        /// <param name="transform">Функция создания нового узла на основе исходного.</param>
        /// <returns>Отфильтрованный корневой узел или <c>null</c>, если совпадений нет.</returns>
        public static ILotusTreeNode? ByFilter(
            ILotusTreeNode rootNode,
            Predicate<ILotusTreeNode> filter,
            Converter<ILotusTreeNode, ILotusTreeNode?> transform)
        {
            ArgumentNullException.ThrowIfNull(rootNode);
            ArgumentNullException.ThrowIfNull(filter);
            ArgumentNullException.ThrowIfNull(transform);

            return ByFilterInternal(rootNode, filter, transform, new HashSet<ILotusTreeNode>());
        }

        /// <summary>
        /// Внутренняя реализация построения отфильтрованной копии дерева по указанному предикату.
        /// </summary>
        /// <param name="current">Текущий узел.</param>
        /// <param name="filter">Предикат фильтрации узлов.</param>
        /// <param name="transform">Функция создания нового узла на основе исходного.</param>
        /// <param name="visited">Множество посещенных узлов.</param>
        /// <returns>Отфильтрованный корневой узел или <c>null</c>, если совпадений нет.</returns>
        private static ILotusTreeNode? ByFilterInternal(
            ILotusTreeNode current,
            Predicate<ILotusTreeNode> filter,
            Converter<ILotusTreeNode, ILotusTreeNode?> transform,
            HashSet<ILotusTreeNode> visited)
        {
            if (!visited.Add(current))
            {
                return null;
            }

            var isSelfMatched = filter(current);
            List<ILotusTreeNode>? matchedChildren = null;

            if (current.IChildNodes != null)
            {
                foreach (var child in current.IChildNodes)
                {
                    if (child == null) continue;

                    var filteredChild = ByFilterInternal(child, filter, transform, visited);
                    if (filteredChild != null)
                    {
                        matchedChildren ??= [];
                        matchedChildren.Add(filteredChild);
                    }
                }
            }

            // Если ни сам узел, ни один из его потомков не прошли фильтр — ветка отбрасывается
            if (!isSelfMatched && matchedChildren == null)
            {
                return null;
            }

            var newNode = transform(current);
            if (newNode == null)
            {
                return null;
            }

            if (matchedChildren != null)
            {
                newNode.AddTreeNodes(matchedChildren);
            }

            return newNode;
        }

        /// <summary>
        /// Построить иерархию дочерних узлов по переданному линейному списку (поддержка <see cref="Guid"/>).
        /// </summary>
        /// <param name="rootNode">Корневой узел дерева.</param>
        /// <param name="list">Плоский список узлов.</param>
        /// <param name="transform">Опциональный преобразователь узлов.</param>
        /// <param name="keySelectorParentId">Опциональный селектор идентификатора родителя.</param>
        public static void ByFlatList(
            ILotusTreeNode<Guid> rootNode,
            IEnumerable<ILotusTreeNode<Guid>> list,
            Converter<ILotusTreeNode<Guid>, ILotusTreeNode<Guid>>? transform = null,
            Func<ILotusTreeNode<Guid>, Guid?>? keySelectorParentId = null)
        {
            ByFlatList<ILotusTreeNode<Guid>, Guid>(
                rootNode,
                list,
                node => node.Id,
                node =>
                {
                    if (keySelectorParentId != null)
                    {
                        var parentId = keySelectorParentId(node);
                        return parentId.HasValue ? (true, parentId.Value) : (false, Guid.Empty);
                    }

                    if (node.ParentId != Guid.Empty)
                    {
                        return (true, node.ParentId);
                    }

                    if (node.IParentTreeNode is ILotusIdentifierId<Guid> parentWithId)
                    {
                        return (true, parentWithId.Id);
                    }

                    return (false, Guid.Empty);
                },
                transform);
        }

        /// <summary>
        /// Обобщённое построение иерархии дочерних узлов по переданному линейному списку для любого типа ключа <typeparamref name="TKey"/>.
        /// </summary>
        /// <typeparam name="TNode">Тип узла дерева.</typeparam>
        /// <typeparam name="TKey">Тип идентификатора узла.</typeparam>
        /// <param name="rootNode">Корневой узел дерева.</param>
        /// <param name="list">Плоский список элементов.</param>
        /// <param name="keySelectorId">Селектор идентификатора узла.</param>
        /// <param name="keySelectorParentId">Селектор идентификатора родителя (возвращает кортеж: есть ли родитель и его ключ).</param>
        /// <param name="transform">Опциональный преобразователь элемента в целевой узел.</param>
        public static void ByFlatList<TNode, TKey>(
            TNode rootNode,
            IEnumerable<TNode> list,
            Func<TNode, TKey> keySelectorId,
            Func<TNode, (bool HasParent, TKey ParentId)> keySelectorParentId,
            Converter<TNode, TNode>? transform = null)
            where TNode : class, ILotusTreeNode
            where TKey : notnull, IEquatable<TKey>
        {
            ArgumentNullException.ThrowIfNull(rootNode);
            ArgumentNullException.ThrowIfNull(list);
            ArgumentNullException.ThrowIfNull(keySelectorId);
            ArgumentNullException.ThrowIfNull(keySelectorParentId);

            var rootId = keySelectorId(rootNode);
            var entries = new List<(TKey Id, bool HasParent, TKey ParentId, TNode TargetNode)>();

            // Сначала извлекаем ключи из исходных элементов ДО вызова transform,
            // чтобы не потерять исходный ParentId / IParentTreeNode при создании новых экземпляров
            foreach (var sourceItem in list)
            {
                if (sourceItem == null) continue;

                var id = keySelectorId(sourceItem);
                var (hasParent, parentId) = keySelectorParentId(sourceItem);
                var targetNode = transform != null ? transform(sourceItem) : sourceItem;

                if (targetNode != null)
                {
                    entries.Add((id, hasParent, parentId, targetNode));
                }
            }

            // Группируем дочерние узлы по ключу родителя
            var childrenByParent = entries
                .Where(e => e.HasParent)
                .ToLookup(e => e.ParentId, e => (ILotusTreeNode)e.TargetNode);

            // Привязываем детей к корневому узлу один раз вне цикла
            if (childrenByParent.Contains(rootId))
            {
                rootNode.ClearAndAddTreeNodes(childrenByParent[rootId]);
            }
            else
            {
                rootNode.ClearAndAddTreeNodes(Array.Empty<ILotusTreeNode>());
            }

            // Привязываем детей ко всем остальным узлам
            foreach (var entry in entries)
            {
                if (entry.Id.Equals(rootId)) continue;

                if (childrenByParent.Contains(entry.Id))
                {
                    entry.TargetNode.ClearAndAddTreeNodes(childrenByParent[entry.Id]);
                }
            }
        }
    }
    /**@}*/
}