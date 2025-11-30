using Grow.Calc.Core.Abstractions;
using Grow.Calc.Core.Lexing;
using Grow.Calc.Core.Parsing;
using Grow.Calc.Core.Rpn;
using System;
using System.Collections.Generic;
using System.Text;

namespace Grow.Calc.Tests
{
    public class RpnGeneratorTests
    {
        private static Tokenizer CreateTokenizer() => new();
        private static IParser CreateParser() => new Parser();

        // number(double) から IValue を作るファクトリを渡す
        private static IRpnGenerator CreateRpnGenerator()
            => new RpnGenerator(number => TestValue.FromNumber(number));

        /// <summary>
        /// 文字列 → Tokenize → Parse → RPN まで流すヘルパ
        /// </summary>
        private static RpnToken[] Generate(string expr)
        {
            var tokenizer = CreateTokenizer();
            var parser = CreateParser();
            var rpnGen = CreateRpnGenerator();

            var tokens = tokenizer.Tokenize(expr);
            var ast = parser.Parse(tokens);

            return rpnGen.Generate(ast).ToArray();
        }

        [Fact]
        public void Generate_SimpleAddition()
        {
            // 1 + 2 → 1 2 +
            var rpn = Generate("1+2");

            Assert.Equal(3, rpn.Length);

            Assert.Equal(RpnOpCode.PushConstant, rpn[0].OpCode);
            Assert.Equal(1.0, rpn[0].Operand!.AsNumber());

            Assert.Equal(RpnOpCode.PushConstant, rpn[1].OpCode);
            Assert.Equal(2.0, rpn[1].Operand!.AsNumber());

            Assert.Equal(RpnOpCode.Add, rpn[2].OpCode);
        }

        [Fact]
        public void Generate_MultiplicationHasHigherPrecedence()
        {
            // 1 + 2 * 3 → 1 2 3 * +
            var rpn = Generate("1+2*3");

            Assert.Equal(5, rpn.Length);

            Assert.Equal(RpnOpCode.PushConstant, rpn[0].OpCode);
            Assert.Equal(1.0, rpn[0].Operand!.AsNumber());

            Assert.Equal(RpnOpCode.PushConstant, rpn[1].OpCode);
            Assert.Equal(2.0, rpn[1].Operand!.AsNumber());

            Assert.Equal(RpnOpCode.PushConstant, rpn[2].OpCode);
            Assert.Equal(3.0, rpn[2].Operand!.AsNumber());

            Assert.Equal(RpnOpCode.Multiply, rpn[3].OpCode);
            Assert.Equal(RpnOpCode.Add, rpn[4].OpCode);
        }

        [Fact]
        public void Generate_ParenthesesChangePrecedence()
        {
            // (1 + 2) * 3 → 1 2 + 3 *
            var rpn = Generate("(1+2)*3");

            Assert.Equal(5, rpn.Length);

            Assert.Equal(RpnOpCode.PushConstant, rpn[0].OpCode);
            Assert.Equal(1.0, rpn[0].Operand!.AsNumber());

            Assert.Equal(RpnOpCode.PushConstant, rpn[1].OpCode);
            Assert.Equal(2.0, rpn[1].Operand!.AsNumber());

            Assert.Equal(RpnOpCode.Add, rpn[2].OpCode);

            Assert.Equal(RpnOpCode.PushConstant, rpn[3].OpCode);
            Assert.Equal(3.0, rpn[3].Operand!.AsNumber());

            Assert.Equal(RpnOpCode.Multiply, rpn[4].OpCode);
        }
    }
}