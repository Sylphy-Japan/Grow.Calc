using System;
using System.Collections.Generic;
using System.Text;

namespace Grow.Calc.Core.Lexing
{

    /// <summary>
    /// トークナイザの状態。
    /// テーブルの「行」になる。
    /// </summary>
    internal enum LexerState
    {
        Start = 0,      // 何も読んでない・トークン外
        Number = 1,     // 数値トークン読んでる
        Identifier = 2, // 識別子（変数名・関数名）読んでる
        Done = 3,       // 入力の終わりに到達（テーブルでは使わない）
    }
}
