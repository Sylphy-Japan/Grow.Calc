using System;
using System.Collections.Generic;
using System.Text;

namespace Grow.Calc.Core.Abstractions
{
    /// <summary>
    /// 「文字列表現の式を評価して Value を返す」
    /// ライブラリ側の入口。
    /// </summary>
    public interface IExpressionEngine
    {
        IValue Evaluate(string expression, ISymbolTable? symbols = null);
    }
}
