using System;
using System.Collections.Generic;
using System.Text;

namespace Grow.Calc.Core.Abstractions
{
    /// <summary>
    /// Token 列から AST（抽象構文木）を構築するパーサ。
    /// </summary>
    public interface IParser
    {
        IAstNode Parse(IReadOnlyList<Token> tokens);
    }
}
