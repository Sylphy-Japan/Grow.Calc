using Grow.Calc.Core.Abstractions;
using Grow.Calc.Core.Lexing;

namespace Grow.Calc.Tests
{
    public class LexingTests
    {
        private static Tokenizer CreateTokenizer() => new();

        private static void AssertTokens(
            string expression,
            params (TokenKind Kind, string Text)[] expected)
        {
            var tokenizer = CreateTokenizer();
            var tokens = tokenizer.Tokenize(expression);

            // 最後は必ず EndOfInput
            Assert.True(tokens.Count >= 1);
            Assert.Equal(TokenKind.EndOfInput, tokens[^1].Kind);

            // 期待しているトークン数 + EndOfInput
            Assert.Equal(expected.Length + 1, tokens.Count);

            for (int i = 0; i < expected.Length; i++)
            {
                Assert.Equal(expected[i].Kind, tokens[i].Kind);
                Assert.Equal(expected[i].Text, tokens[i].Text);
            }
        }

        [Fact]
        public void Tokenize_NumberOnly()
        {
            AssertTokens(
                "123",
                (TokenKind.Number, "123")
            );
        }

        [Fact]
        public void Tokenize_DecimalNumber()
        {
            AssertTokens(
                "3.14",
                (TokenKind.Number, "3.14")
            );
        }

        [Fact]
        public void Tokenize_SimpleBinaryExpression()
        {
            AssertTokens(
                "1+2",
                (TokenKind.Number, "1"),
                (TokenKind.Operator, "+"),
                (TokenKind.Number, "2")
            );
        }

        [Fact]
        public void Tokenize_ExpressionWithSpaces()
        {
            AssertTokens(
                "  1 +  2 * 3 ",
                (TokenKind.Number, "1"),
                (TokenKind.Operator, "+"),
                (TokenKind.Number, "2"),
                (TokenKind.Operator, "*"),
                (TokenKind.Number, "3")
            );
        }

        [Fact]
        public void Tokenize_FunctionCallWithIdentifierAndComma()
        {
            AssertTokens(
                "max(a, 10)",
                (TokenKind.Identifier, "max"),
                (TokenKind.LeftParen, "("),
                (TokenKind.Identifier, "a"),
                (TokenKind.Comma, ","),
                (TokenKind.Number, "10"),
                (TokenKind.RightParen, ")")
            );
        }

        [Fact]
        public void Tokenize_MixedIdentifiersNumbersAndOperators()
        {
            AssertTokens(
                "sin(pi/2)+x",
                (TokenKind.Identifier, "sin"),
                (TokenKind.LeftParen, "("),
                (TokenKind.Identifier, "pi"),
                (TokenKind.Operator, "/"),
                (TokenKind.Number, "2"),
                (TokenKind.RightParen, ")"),
                (TokenKind.Operator, "+"),
                (TokenKind.Identifier, "x")
            );
        }

        [Fact]
        public void Tokenize_EmptyString_ReturnsOnlyEndOfInput()
        {
            var tokenizer = CreateTokenizer();
            var tokens = tokenizer.Tokenize(string.Empty);

            Assert.Single(tokens);
            Assert.Equal(TokenKind.EndOfInput, tokens[0].Kind);
        }

    }
}
