using Grow.Calc.Core.Abstractions;

using Grow.Calc.Core.Ast.Nodes;
using Grow.Calc.Core.Lexing;
using Grow.Calc.Core.Parsing;
using System;
using System.Collections.Generic;
using System.Text;

namespace Grow.Calc.Tests
{
    public class ParserTests
    {
        private static Tokenizer CreateTokenizer() => new();
        private static IParser CreateParser() => new Parser();

        private static IAstNode Parse(string expr)
        {
            var tokenizer = CreateTokenizer();
            var parser = CreateParser();

            var tokens = tokenizer.Tokenize(expr);
            return parser.Parse(tokens);
        }

        // ======== ヘルパ ========

        private static NumberLiteralNode AssertNumber(IAstNode node, double expected)
        {
            var n = Assert.IsType<NumberLiteralNode>(node);
            Assert.Equal(expected, n.Value, precision: 10);
            return n;
        }

        private static IdentifierNode AssertIdentifier(IAstNode node, string expectedName)
        {
            var id = Assert.IsType<IdentifierNode>(node);
            Assert.Equal(expectedName, id.Name);
            return id;
        }

        private static BinaryExpressionNode AssertBinary(IAstNode node, string expectedOp)
        {
            var bin = Assert.IsType<BinaryExpressionNode>(node);
            Assert.Equal(expectedOp, bin.OpText);
            return bin;
        }

        // ======== テスト本体 ========

        [Fact]
        public void Parse_NumberLiteral()
        {
            var root = Parse("123");

            AssertNumber(root, 123);
        }

        [Fact]
        public void Parse_SimpleAddition()
        {
            var root = Parse("1+2");

            var bin = AssertBinary(root, "+");
            AssertNumber(bin.Left, 1);
            AssertNumber(bin.Right, 2);
        }

        [Fact]
        public void Parse_MultiplicationHasHigherPrecedence()
        {
            var root = Parse("1+2*3");

            // 1 + (2 * 3)
            var plus = AssertBinary(root, "+");
            AssertNumber(plus.Left, 1);

            var mul = AssertBinary(plus.Right, "*");
            AssertNumber(mul.Left, 2);
            AssertNumber(mul.Right, 3);
        }

        [Fact]
        public void Parse_ParenthesesChangePrecedence()
        {
            var root = Parse("(1+2)*3");

            // (1 + 2) * 3
            var mul = AssertBinary(root, "*");
            AssertNumber(mul.Right, 3);

            var plus = AssertBinary(mul.Left, "+");
            AssertNumber(plus.Left, 1);
            AssertNumber(plus.Right, 2);
        }

        [Fact]
        public void Parse_IdentifierPlusNumber()
        {
            var root = Parse("x+1");

            var plus = AssertBinary(root, "+");
            AssertIdentifier(plus.Left, "x");
            AssertNumber(plus.Right, 1);
        }

        [Fact]
        public void Parse_FunctionLikeExpression_AsIdentifierAndParen()
        {
            var root = Parse("sin(pi)");
        }
    }
}
