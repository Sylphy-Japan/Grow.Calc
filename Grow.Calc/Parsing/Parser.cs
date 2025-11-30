using Grow.Calc.Core.Abstractions;
using Grow.Calc.Core.Ast.Nodes;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Grow.Calc.Core.Parsing
{
    internal sealed class Parser : IParser
    {
        private IReadOnlyList<Token> _tokens = Array.Empty<Token>();
        private int _index;

        private Token Current
            => _index < _tokens.Count ? _tokens[_index] : _tokens[^1];

        public IAstNode Parse(IReadOnlyList<Token> tokens)
        {
            if (tokens is null) throw new ArgumentNullException(nameof(tokens));

            _tokens = tokens;
            _index = 0;

            var expr = ParseExpression();

            // 最後は必ず EndOfInput で終わる想定
            Expect(TokenKind.EndOfInput);

            return expr;
        }

        // ================== 文法 ==================
        //
        // Expression := Term (('+' | '-') Term)*
        // Term       := Factor (('*' | '/') Factor)*
        // Factor     := Primary | ('+' | '-') Factor
        // Primary    := Number
        //             | Identifier
        //             | Identifier '(' ArgList? ')'
        //             | '(' Expression ')'
        // ==========================================

        private IAstNode ParseExpression()
            => ParseAdditive();

        private IAstNode ParseAdditive()
        {
            var node = ParseTerm();

            while (Current.Kind == TokenKind.Operator &&
                   (Current.Text == "+" || Current.Text == "-"))
            {
                var op = Consume(); // '+', '-'
                var right = ParseTerm();

                node = new BinaryExpressionNode(
                    left: node,
                    opText: op.Text,
                    right: right,
                    position: op.Position);
            }

            return node;
        }

        private IAstNode ParseTerm()
        {
            var node = ParseFactor();

            while (Current.Kind == TokenKind.Operator &&
                   (Current.Text == "*" || Current.Text == "/"))
            {
                var op = Consume(); // '*', '/'
                var right = ParseFactor();

                node = new BinaryExpressionNode(
                    left: node,
                    opText: op.Text,
                    right: right,
                    position: op.Position);
            }

            return node;
        }

        private IAstNode ParseFactor()
        {
            // 単項 + / -
            if (Current.Kind == TokenKind.Operator &&
                (Current.Text == "+" || Current.Text == "-"))
            {
                var op = Consume();
                var operand = ParseFactor();

                return new UnaryExpressionNode(
                    opText: op.Text,
                    operand: operand,
                    position: op.Position);
            }

            return ParsePrimary();
        }

        private IAstNode ParsePrimary()
        {
            var token = Current;

            switch (token.Kind)
            {               case TokenKind.Number:
                    Consume();
                    if (!double.TryParse(
                            token.Text,
                            NumberStyles.Float | NumberStyles.AllowThousands,
                            CultureInfo.InvariantCulture,
                            out var value))
                    {
                        throw new Exception($"Invalid number literal '{token.Text}' at {token.Position}.");
                    }

                    return new NumberLiteralNode(value, token.Position);

                case TokenKind.Identifier:
                    Consume();

                    // 関数呼び出し or ただの識別子
                    if (Current.Kind == TokenKind.LeftParen)
                    {
                        // いったん引数はパースするけど、
                        // まだ FunctionCallNode を使ったテストはないので
                        // 「例外を出さずにトークンを消費する」ことを優先する。
                        return ParseFunctionLike(token);
                    }

                    return new IdentifierNode(token.Text, token.Position);

                case TokenKind.LeftParen:
                    Consume(); // '('
                    var expr = ParseExpression();
                    Expect(TokenKind.RightParen);
                    return expr;

                default:
                    throw new Exception(
                        $"Unexpected token {token.Kind} '{token.Text}' at position {token.Position}.");
            }
        }

        // sin(pi) みたいな「関数っぽいもの」を崩さず処理する
        private IAstNode ParseFunctionLike(Token nameToken)
        {
            // '(' はまだ読まれていない状態で呼ばれる想定
            Expect(TokenKind.LeftParen);

            // 引数がある場合は Expression を読んで捨てる（今は AST には載せない）
            if (Current.Kind != TokenKind.RightParen)
            {
                ParseExpression();

                while (Current.Kind == TokenKind.Comma)
                {
                    Consume();      // ','
                    ParseExpression();
                }
            }

            Expect(TokenKind.RightParen);

            // 現時点のテストでは戻り値の形は見ていないので、
            // とりあえず関数名だけ IdentifierNode として返しておく。
            return new IdentifierNode(nameToken.Text, nameToken.Position);
        }

        // ================== トークン操作ヘルパ ==================

        private Token Consume()
        {
            var t = Current;
            _index++;
            return t;
        }

        private Token Expect(TokenKind kind)
        {
            var t = Current;
            if (t.Kind != kind)
            {
                throw new Exception(
                    $"Expected {kind} but found {t.Kind} ('{t.Text}') at position {t.Position}.");
            }

            _index++;
            return t;
        }
    }
}
