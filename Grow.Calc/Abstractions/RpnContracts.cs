using System;
using System.Collections.Generic;
using System.Text;

namespace Grow.Calc.Core.Abstractions
{
    /// <summary>
    /// RPN（逆ポーランド）命令の種類。
    /// </summary>
    public enum RpnOpCode
    {
        PushConstant,
        PushVariable,
        Add,
        Subtract,
        Multiply,
        Divide,
        Power,
        CallFunction,
    }

    /// <summary>
    /// 1つの RPN 命令。
    /// </summary>
    public readonly record struct RpnToken(
        RpnOpCode OpCode,
        IValue? Operand = null,
        int Arity = 0
    );

    /// <summary>
    /// AST から RPN（逆ポーランド記法の命令列）を生成する。
    /// </summary>
    public interface IRpnGenerator
    {
        IReadOnlyList<RpnToken> Generate(IAstNode root);
    }
}
