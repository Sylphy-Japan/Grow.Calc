using System;
using System.Collections.Generic;
using System.Text;

namespace Grow.Calc.Core.Lexing
{
    /// <summary>
    /// 状態遷移ごとに何をするか、という「アクション」。
    /// </summary>
    internal enum LexerAction
    {
        None,                   // 何もしない（スキップなど）
        StartToken,             // 新しいトークンを開始（バッファをクリアして1文字入れる）
        Append,                 // 現在のトークンに文字を追加
        EmitBuffered,           // バッファのトークンを確定して、次の状態へ
        EmitBufferedAndReprocess, // バッファを確定→同じ文字を Start 状態からもう一度処理
        EmitSingleCharToken,    // 1文字トークン（+,-,(,) など）を即座に発行
    }
}
