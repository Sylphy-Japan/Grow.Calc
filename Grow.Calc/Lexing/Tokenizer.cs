using System;
using System.Collections.Generic;
using System.Text;
using Grow.Calc.Core.Abstractions;
using Grow.Calc.Core.Internal;

namespace Grow.Calc.Core.Lexing;

/// <summary>
/// テーブル駆動のトークナイザ実装。
/// </summary>
internal sealed class Tokenizer : ITokenizer
{
    // 状態数（Done はテーブルの行に含めないので 3 ）
    private const int StateCount = (int)LexerState.Done;

    // 文字クラス数（Unknown までなので +1）
    private const int CharClassCount = (int)CharClass.Unknown + 1;

    private static readonly Transition[,] s_table = BuildTable();

    public IReadOnlyList<Token> Tokenize(string expression)
    {
        if (expression is null) throw new ArgumentNullException(nameof(expression));

        var tokens = new List<Token>();
        var buffer = new StringBuilder();
        var state = LexerState.Start;
        var tokenPos = 0;
        var hasDotInNumber = false; // 数値リテラルに . が既に出たかどうか

        for (int i = 0; i <= expression.Length; i++)
        {
            char ch = (i == expression.Length) ? '\0' : expression[i];

            CharClass charClass = (i == expression.Length)
                ? CharClass.EndOfInput
                : CharClassifier.Classify(ch);

            bool reprocess;
            do
            {
                reprocess = false;

                if ((int)state >= StateCount)
                {
                    throw new Exception($"Unexpected lexer state {state} at position {i}.");
                }

                var transition = s_table[(int)state, (int)charClass];

                // 未定義（= エラー）の遷移かどうかチェック
                if (transition.Action == LexerAction.None &&
                    transition.NextState == 0 && // デフォルト値
                    state != LexerState.Start)    // Start の None は合法
                {
                    if (charClass == CharClass.Unknown)
                    {
                        throw new Exception($"Unknown character '{ch}' at position {i}.");
                    }

                    throw new Exception(
                        $"Invalid character '{ch}' in state {state} at position {i}.");
                }

                switch (transition.Action)
                {
                    case LexerAction.None:
                        // 何もしない（空白とか、EndOfInput で Done へ、など）
                        state = transition.NextState;
                        break;

                    case LexerAction.StartToken:
                        buffer.Clear();
                        tokenPos = i;
                        hasDotInNumber = (charClass == CharClass.Dot);
                        buffer.Append(ch);
                        state = transition.NextState;
                        break;

                    case LexerAction.Append:
                        if (state == LexerState.Number && charClass == CharClass.Dot)
                        {
                            if (hasDotInNumber)
                            {
                                throw new Exception(
                                    $"Multiple '.' in number literal at position {i}.");
                            }
                            hasDotInNumber = true;
                        }
                        buffer.Append(ch);
                        state = transition.NextState;
                        break;

                    case LexerAction.EmitBuffered:
                        EmitBufferedToken(tokens, state, buffer, tokenPos);
                        buffer.Clear();
                        hasDotInNumber = false;
                        state = transition.NextState;
                        break;

                    case LexerAction.EmitBufferedAndReprocess:
                        EmitBufferedToken(tokens, state, buffer, tokenPos);
                        buffer.Clear();
                        hasDotInNumber = false;
                        state = transition.NextState;
                        reprocess = true; // 同じ char を Start 状態から再処理
                        break;

                    case LexerAction.EmitSingleCharToken:
                        EmitSingleCharToken(tokens, charClass, ch, i);
                        state = transition.NextState;
                        break;

                    default:
                        throw new Exception($"Unhandled lexer action {transition.Action}.");
                }

            } while (reprocess);
        }

        // 最後に EndOfInput トークンを明示的に追加
        tokens.Add(new Token(TokenKind.EndOfInput, string.Empty, expression.Length));
        return tokens;
    }

    // ========= テーブル構築 =========

    private static Transition[,] BuildTable()
    {
        var table = new Transition[StateCount, CharClassCount];

        // 1. すべてエラー（無効遷移）で初期化
        for (int s = 0; s < StateCount; s++)
        {
            for (int c = 0; c < CharClassCount; c++)
            {
                table[s, c] = new Transition(default, default);
            }
        }

        // --- Start 状態の行 ---
        Set(table, LexerState.Start, CharClass.WhiteSpace,
            LexerState.Start, LexerAction.None);

        Set(table, LexerState.Start, CharClass.Digit,
            LexerState.Number, LexerAction.StartToken);

        // ".5" みたいな小数も許す場合
        Set(table, LexerState.Start, CharClass.Dot,
            LexerState.Number, LexerAction.StartToken);

        Set(table, LexerState.Start, CharClass.Letter,
            LexerState.Identifier, LexerAction.StartToken);

        // 単体トークンたち
        Set(table, LexerState.Start, CharClass.Operator,
            LexerState.Start, LexerAction.EmitSingleCharToken);

        Set(table, LexerState.Start, CharClass.LeftParen,
            LexerState.Start, LexerAction.EmitSingleCharToken);

        Set(table, LexerState.Start, CharClass.RightParen,
            LexerState.Start, LexerAction.EmitSingleCharToken);

        Set(table, LexerState.Start, CharClass.Comma,
            LexerState.Start, LexerAction.EmitSingleCharToken);

        // 入力終端
        Set(table, LexerState.Start, CharClass.EndOfInput,
            LexerState.Done, LexerAction.None);

        // --- Number 状態の行 ---
        Set(table, LexerState.Number, CharClass.Digit,
            LexerState.Number, LexerAction.Append);

        Set(table, LexerState.Number, CharClass.Dot,
            LexerState.Number, LexerAction.Append);

        Set(table, LexerState.Number, CharClass.WhiteSpace,
            LexerState.Start, LexerAction.EmitBuffered);

        Set(table, LexerState.Number, CharClass.Operator,
            LexerState.Start, LexerAction.EmitBufferedAndReprocess);

        Set(table, LexerState.Number, CharClass.LeftParen,
            LexerState.Start, LexerAction.EmitBufferedAndReprocess);

        Set(table, LexerState.Number, CharClass.RightParen,
            LexerState.Start, LexerAction.EmitBufferedAndReprocess);

        Set(table, LexerState.Number, CharClass.Comma,
            LexerState.Start, LexerAction.EmitBufferedAndReprocess);

        // "123abc" → "123", "abc" と分けてくれる
        Set(table, LexerState.Number, CharClass.Letter,
            LexerState.Start, LexerAction.EmitBufferedAndReprocess);

        Set(table, LexerState.Number, CharClass.EndOfInput,
            LexerState.Done, LexerAction.EmitBuffered);

        // --- Identifier 状態の行 ---
        Set(table, LexerState.Identifier, CharClass.Letter,
            LexerState.Identifier, LexerAction.Append);

        Set(table, LexerState.Identifier, CharClass.Digit,
            LexerState.Identifier, LexerAction.Append);

        Set(table, LexerState.Identifier, CharClass.WhiteSpace,
            LexerState.Start, LexerAction.EmitBuffered);

        Set(table, LexerState.Identifier, CharClass.Operator,
            LexerState.Start, LexerAction.EmitBufferedAndReprocess);

        Set(table, LexerState.Identifier, CharClass.LeftParen,
            LexerState.Start, LexerAction.EmitBufferedAndReprocess);

        Set(table, LexerState.Identifier, CharClass.RightParen,
            LexerState.Start, LexerAction.EmitBufferedAndReprocess);

        Set(table, LexerState.Identifier, CharClass.Comma,
            LexerState.Start, LexerAction.EmitBufferedAndReprocess);

        Set(table, LexerState.Identifier, CharClass.Dot,
            LexerState.Start, LexerAction.EmitBufferedAndReprocess);

        Set(table, LexerState.Identifier, CharClass.EndOfInput,
            LexerState.Done, LexerAction.EmitBuffered);

        return table;
    }

    private static void Set(
        Transition[,] table,
        LexerState state,
        CharClass @class,
        LexerState next,
        LexerAction action)
    {
        table[(int)state, (int)@class] = new Transition(next, action);
    }

    // ========= トークン確定系ヘルパ =========

    private static void EmitBufferedToken(
        List<Token> tokens,
        LexerState state,
        StringBuilder buffer,
        int position)
    {
        if (buffer.Length == 0) return;

        var text = buffer.ToString();

        Token token = state switch
        {
            LexerState.Number =>
                new Token(TokenKind.Number, text, position),

            LexerState.Identifier =>
                new Token(TokenKind.Identifier, text, position),

            _ => throw new Exception($"Cannot emit buffered token in state {state}.")
        };

        tokens.Add(token);
    }

    private static void EmitSingleCharToken(
        List<Token> tokens,
        CharClass @class,
        char ch,
        int position)
    {
        Token token = @class switch
        {
            CharClass.Operator => new Token(TokenKind.Operator, ch.ToString(), position),
            CharClass.LeftParen => new Token(TokenKind.LeftParen, ch.ToString(), position),
            CharClass.RightParen => new Token(TokenKind.RightParen, ch.ToString(), position),
            CharClass.Comma => new Token(TokenKind.Comma, ch.ToString(), position),
            _ => throw new Exception($"Invalid CharClass {@class} for single-char token.")
        };

        tokens.Add(token);
    }
}
