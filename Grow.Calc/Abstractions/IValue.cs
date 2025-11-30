using System;
using System.Collections.Generic;
using System.Text;

namespace Grow.Calc.Core.Abstractions
{
    /// <summary>
    /// 式エンジンが扱う値のインターフェース。
    /// 実装（Value クラス）は Evaluation 側に置く。
    /// </summary>
    public interface IValue
    {
        ValueKind Kind { get; }

        double AsNumber();
        bool AsBoolean();
        string AsString();
    }
}
