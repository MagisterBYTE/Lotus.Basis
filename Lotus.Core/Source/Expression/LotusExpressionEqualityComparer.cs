using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq.Expressions;

namespace Lotus.Core
{
    /** \addtogroup CoreExpression
     *@{*/
    /// <summary>
    /// Компаратор для структурного сравнения деревьев выражений и вычисления их хэш-кодов.
    /// Позволяет кэшировать эквивалентные по структуре выражения независимо от их ссылок и имён параметров.
    /// </summary>
    public sealed class ExpressionEqualityComparer : IEqualityComparer<Expression>
    {
        #region Static fields
        /// <summary>
        /// Экземпляр компаратора по умолчанию.
        /// </summary>
        public static readonly ExpressionEqualityComparer Instance = new();
        #endregion

        #region Constructors
        private ExpressionEqualityComparer()
        {
        }
        #endregion

        #region Interface IEqualityComparer
        /// <inheritdoc />
        public bool Equals(Expression? x, Expression? y)
        {
            if (ReferenceEquals(x, y)) return true;
            if (x is null || y is null) return false;
            if (x.NodeType != y.NodeType || x.Type != y.Type) return false;

            var paramMap = new Dictionary<ParameterExpression, ParameterExpression>();
            return AreEqual(x, y, paramMap);
        }

        /// <inheritdoc />
        public int GetHashCode(Expression obj)
        {
            ArgumentNullException.ThrowIfNull(obj);

            var hash = new HashCode();
            var paramIndex = new Dictionary<ParameterExpression, int>();
            ComputeHash(obj, ref hash, paramIndex);
            return hash.ToHashCode();
        }
        #endregion

        #region Equality methods
        private static bool AreEqual(
            Expression? x,
            Expression? y,
            Dictionary<ParameterExpression, ParameterExpression> paramMap)
        {
            if (ReferenceEquals(x, y)) return true;
            if (x is null || y is null) return false;
            if (x.NodeType != y.NodeType || x.Type != y.Type) return false;

            switch (x)
            {
                case BinaryExpression bx when y is BinaryExpression by:
                    return bx.Method == by.Method
                        && bx.IsLifted == by.IsLifted
                        && bx.IsLiftedToNull == by.IsLiftedToNull
                        && AreEqual(bx.Left, by.Left, paramMap)
                        && AreEqual(bx.Right, by.Right, paramMap)
                        && AreEqual(bx.Conversion, by.Conversion, paramMap);

                case UnaryExpression ux when y is UnaryExpression uy:
                    return ux.Method == uy.Method
                        && ux.IsLifted == uy.IsLifted
                        && ux.IsLiftedToNull == uy.IsLiftedToNull
                        && AreEqual(ux.Operand, uy.Operand, paramMap);

                case ConstantExpression cx when y is ConstantExpression cy:
                    return Equals(cx.Value, cy.Value);

                case ParameterExpression px when y is ParameterExpression py:
                    if (paramMap.TryGetValue(px, out var mapped))
                        return mapped == py;
                    return px == py;

                case MemberExpression mx when y is MemberExpression my:
                    return mx.Member == my.Member
                        && AreEqual(mx.Expression, my.Expression, paramMap);

                case MethodCallExpression mcx when y is MethodCallExpression mcy:
                    return mcx.Method == mcy.Method
                        && AreEqual(mcx.Object, mcy.Object, paramMap)
                        && AreListsEqual(mcx.Arguments, mcy.Arguments, paramMap);

                case LambdaExpression lx when y is LambdaExpression ly:
                    if (lx.Parameters.Count != ly.Parameters.Count) return false;
                    for (var i = 0; i < lx.Parameters.Count; i++)
                    {
                        if (lx.Parameters[i].Type != ly.Parameters[i].Type) return false;
                        paramMap[lx.Parameters[i]] = ly.Parameters[i];
                    }
                    return AreEqual(lx.Body, ly.Body, paramMap);

                case ConditionalExpression condX when y is ConditionalExpression condY:
                    return AreEqual(condX.Test, condY.Test, paramMap)
                        && AreEqual(condX.IfTrue, condY.IfTrue, paramMap)
                        && AreEqual(condX.IfFalse, condY.IfFalse, paramMap);

                case NewExpression nx when y is NewExpression ny:
                    return nx.Constructor == ny.Constructor
                        && AreListsEqual(nx.Arguments, ny.Arguments, paramMap);

                case NewArrayExpression nax when y is NewArrayExpression nay:
                    return AreListsEqual(nax.Expressions, nay.Expressions, paramMap);

                case InvocationExpression ix when y is InvocationExpression iy:
                    return AreEqual(ix.Expression, iy.Expression, paramMap)
                        && AreListsEqual(ix.Arguments, iy.Arguments, paramMap);

                case TypeBinaryExpression tbx when y is TypeBinaryExpression tby:
                    return tbx.TypeOperand == tby.TypeOperand
                        && AreEqual(tbx.Expression, tby.Expression, paramMap);

                case ListInitExpression lix when y is ListInitExpression liy:
                    if (!AreEqual(lix.NewExpression, liy.NewExpression, paramMap)) return false;
                    if (lix.Initializers.Count != liy.Initializers.Count) return false;
                    for (var i = 0; i < lix.Initializers.Count; i++)
                    {
                        if (lix.Initializers[i].AddMethod != liy.Initializers[i].AddMethod) return false;
                        if (!AreListsEqual(lix.Initializers[i].Arguments, liy.Initializers[i].Arguments, paramMap)) return false;
                    }
                    return true;

                case MemberInitExpression mix when y is MemberInitExpression miy:
                    if (!AreEqual(mix.NewExpression, miy.NewExpression, paramMap)) return false;
                    if (mix.Bindings.Count != miy.Bindings.Count) return false;
                    for (var i = 0; i < mix.Bindings.Count; i++)
                    {
                        if (!AreBindingsEqual(mix.Bindings[i], miy.Bindings[i], paramMap)) return false;
                    }
                    return true;

                default:
                    return x.Equals(y);
            }
        }

        private static bool AreListsEqual(
            ReadOnlyCollection<Expression> a,
            ReadOnlyCollection<Expression> b,
            Dictionary<ParameterExpression, ParameterExpression> paramMap)
        {
            if (a.Count != b.Count) return false;
            for (var i = 0; i < a.Count; i++)
            {
                if (!AreEqual(a[i], b[i], paramMap)) return false;
            }
            return true;
        }

        private static bool AreBindingsEqual(
            MemberBinding a,
            MemberBinding b,
            Dictionary<ParameterExpression, ParameterExpression> paramMap)
        {
            if (a.BindingType != b.BindingType || a.Member != b.Member) return false;

            return a switch
            {
                MemberAssignment ma when b is MemberAssignment mb =>
                    AreEqual(ma.Expression, mb.Expression, paramMap),
                MemberListBinding mla when b is MemberListBinding mlb =>
                    mla.Initializers.Count == mlb.Initializers.Count && AreElementInitsEqual(mla.Initializers, mlb.Initializers, paramMap),
                MemberMemberBinding mma when b is MemberMemberBinding mmb =>
                    mma.Bindings.Count == mmb.Bindings.Count && AreMemberBindingListsEqual(mma.Bindings, mmb.Bindings, paramMap),
                _ => false
            };
        }

        private static bool AreElementInitsEqual(
            ReadOnlyCollection<ElementInit> a,
            ReadOnlyCollection<ElementInit> b,
            Dictionary<ParameterExpression, ParameterExpression> paramMap)
        {
            for (var i = 0; i < a.Count; i++)
            {
                if (a[i].AddMethod != b[i].AddMethod || !AreListsEqual(a[i].Arguments, b[i].Arguments, paramMap))
                    return false;
            }
            return true;
        }

        private static bool AreMemberBindingListsEqual(
            ReadOnlyCollection<MemberBinding> a,
            ReadOnlyCollection<MemberBinding> b,
            Dictionary<ParameterExpression, ParameterExpression> paramMap)
        {
            for (var i = 0; i < a.Count; i++)
            {
                if (!AreBindingsEqual(a[i], b[i], paramMap))
                    return false;
            }
            return true;
        }
        #endregion

        #region Hash methods
        private static void ComputeHash(
            Expression? node,
            ref HashCode hash,
            Dictionary<ParameterExpression, int> paramIndex)
        {
            if (node is null) return;

            hash.Add(node.NodeType);
            hash.Add(node.Type);

            switch (node)
            {
                case BinaryExpression b:
                    hash.Add(b.Method);
                    ComputeHash(b.Left, ref hash, paramIndex);
                    ComputeHash(b.Right, ref hash, paramIndex);
                    ComputeHash(b.Conversion, ref hash, paramIndex);
                    break;

                case UnaryExpression u:
                    hash.Add(u.Method);
                    ComputeHash(u.Operand, ref hash, paramIndex);
                    break;

                case ConstantExpression c:
                    hash.Add(c.Value);
                    break;

                case ParameterExpression p:
                    if (!paramIndex.TryGetValue(p, out var idx))
                    {
                        idx = paramIndex.Count;
                        paramIndex[p] = idx;
                    }
                    hash.Add(idx);
                    break;

                case MemberExpression m:
                    hash.Add(m.Member);
                    ComputeHash(m.Expression, ref hash, paramIndex);
                    break;

                case MethodCallExpression mc:
                    hash.Add(mc.Method);
                    ComputeHash(mc.Object, ref hash, paramIndex);
                    for (var i = 0; i < mc.Arguments.Count; i++)
                        ComputeHash(mc.Arguments[i], ref hash, paramIndex);
                    break;

                case LambdaExpression l:
                    for (var i = 0; i < l.Parameters.Count; i++)
                    {
                        paramIndex[l.Parameters[i]] = paramIndex.Count;
                        hash.Add(l.Parameters[i].Type);
                    }
                    ComputeHash(l.Body, ref hash, paramIndex);
                    break;

                case ConditionalExpression cond:
                    ComputeHash(cond.Test, ref hash, paramIndex);
                    ComputeHash(cond.IfTrue, ref hash, paramIndex);
                    ComputeHash(cond.IfFalse, ref hash, paramIndex);
                    break;

                case NewExpression n:
                    hash.Add(n.Constructor);
                    for (var i = 0; i < n.Arguments.Count; i++)
                        ComputeHash(n.Arguments[i], ref hash, paramIndex);
                    break;

                case NewArrayExpression na:
                    for (var i = 0; i < na.Expressions.Count; i++)
                        ComputeHash(na.Expressions[i], ref hash, paramIndex);
                    break;

                case InvocationExpression inv:
                    ComputeHash(inv.Expression, ref hash, paramIndex);
                    for (var i = 0; i < inv.Arguments.Count; i++)
                        ComputeHash(inv.Arguments[i], ref hash, paramIndex);
                    break;

                case TypeBinaryExpression tb:
                    hash.Add(tb.TypeOperand);
                    ComputeHash(tb.Expression, ref hash, paramIndex);
                    break;
            }
        }
        #endregion
    }
    /**@}*/
}
