using Grow.Calc.Core.Abstractions;
using Grow.Calc.Core.Ast.Nodes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Grow.Calc.Core.Rpn
{
    internal sealed class RpnGenerator : IRpnGenerator
    {
        private readonly Func<double, IValue> _numberFactory;

        public RpnGenerator(Func<double, IValue> numberFactory)
        {
            _numberFactory = numberFactory ?? throw new ArgumentNullException(nameof(numberFactory));
        }

        public IReadOnlyList<RpnToken> Generate(IAstNode root)
        {
            if (root is null) throw new ArgumentNullException(nameof(root));

            var list = new List<RpnToken>();
            EmitNode(root, list);
            return list;
        }

        private void EmitNode(IAstNode node, List<RpnToken> output)
        {
            switch (node)
            {
                case NumberLiteralNode num:
                    EmitNumber(num, output);
                    break;

                case BinaryExpressionNode bin:
                    EmitBinary(bin, output);
                    break;

                // まだ変数・関数などは対応しない
                default:
                    throw new NotSupportedException(
                        $"RPN generation for {node.GetType().Name} is not supported yet.");
            }
        }

        private void EmitNumber(NumberLiteralNode node, List<RpnToken> output)
        {
            var value = _numberFactory(node.Value);
            output.Add(new RpnToken(RpnOpCode.PushConstant, value));
        }

        private void EmitBinary(BinaryExpressionNode node, List<RpnToken> output)
        {
            // 左 → 右 → 演算子 の順で出力（RPN）
            EmitNode(node.Left, output);
            EmitNode(node.Right, output);

            var opCode = node.OpText switch
            {
                "+" => RpnOpCode.Add,
                "-" => RpnOpCode.Subtract,
                "*" => RpnOpCode.Multiply,
                "/" => RpnOpCode.Divide,
                _ => throw new NotSupportedException($"Unknown binary operator '{node.OpText}'.")
            };

            output.Add(new RpnToken(opCode));
        }
    }
}
