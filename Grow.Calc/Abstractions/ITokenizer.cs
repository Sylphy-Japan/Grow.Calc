using System;
using System.Collections.Generic;
using System.Text;

namespace Grow.Calc.Core.Abstractions
{
    /// <summary>
    /// 文字列を Token 列に分解するトークナイザ。
    /// </summary>
    internal interface ITokenizer
    {
        IReadOnlyList<Token> Tokenize(string expression);
    }
}
