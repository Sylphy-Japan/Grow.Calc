using System;
using System.Collections.Generic;
using System.Text;

namespace Grow.Calc.Core.Abstractions
{
    /// <summary>
    /// 関数呼び出しで使うデリゲート。
    /// </summary>
    public delegate IValue ExpressionFunction(IReadOnlyList<IValue> arguments);

    /// <summary>
    /// 変数・定数・関数を解決するためのシンボルテーブル。
    /// </summary>
    public interface ISymbolTable
    {
        bool TryResolveValue(string name, out IValue value);

        bool TryResolveFunction(string name, out ExpressionFunction function);
    }
}
