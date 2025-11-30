using System;
using System.Collections.Generic;
using System.Text;


namespace Grow.Calc.Core.Abstractions
{
    /// <summary>
    /// トークンの種類。
    /// </summary>
    public enum TokenKind
    {
        Unknown,

        Number,        // 数値リテラル: 123, 3.14
        Identifier,    // 変数名・関数名: x, sin
        Operator,      // + - * / ^
        LeftParen,     // (
        RightParen,    // )
        Comma,         // ,
        EndOfInput,    // 入力の終わり（番兵）
    }


    /// <summary>
    /// 字句解析後の1つのトークン。
    /// Kind と実際の文字列、位置情報を持たせておく。
    /// </summary>
    public readonly record struct Token(
        TokenKind Kind,
        string Text,
        int Position
    );
}