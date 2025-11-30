using System;
using System.Collections.Generic;
using System.Text;

namespace Grow.Calc.Core.Internal
{
    /// <summary>
    /// トークナイザで使う文字クラス（どんな種類の文字か）
    /// テーブル駆動にするための“列”
    /// </summary>
    internal enum CharClass
    {
        EndOfInput = 0, // 入力の終わり（\0 の代わり）
        WhiteSpace = 1,
        Digit = 2,
        Letter = 3,
        Dot = 4,
        Operator = 5,
        LeftParen = 6,
        RightParen = 7,
        Comma = 8,
        Unknown = 9,
    }

    /// <summary>
    /// char を CharClass に分類するヘルパ。
    /// </summary>
    internal static class CharClassifier
    {
        public static CharClass Classify(char ch)
        {
            if (char.IsWhiteSpace(ch)) return CharClass.WhiteSpace;
            if (char.IsDigit(ch)) return CharClass.Digit;
            if (char.IsLetter(ch) || ch == '_') return CharClass.Letter;

            return ch switch
            {
                '.' => CharClass.Dot,
                '+' or '-' or '*' or '/' or '^' => CharClass.Operator,
                '(' => CharClass.LeftParen,
                ')' => CharClass.RightParen,
                ',' => CharClass.Comma,
                _ => CharClass.Unknown,
            };
        }
    }
}