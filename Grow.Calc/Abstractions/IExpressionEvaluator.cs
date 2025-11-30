using System;
using System.Collections.Generic;
using System.Text;

namespace Grow.Calc.Core.Abstractions
{
    /// <summary>
    ///  逆ポーランド記法（RPN）の命令列を評価して結果の値を返すコンポーネントのインターフェース。
    ///<summary>
    public interface IExpressionEvaluator
    {
        IValue Evaluate(
            IReadOnlyList<RpnToken> rpn,
            ISymbolTable? symbols = null);
    }
}
