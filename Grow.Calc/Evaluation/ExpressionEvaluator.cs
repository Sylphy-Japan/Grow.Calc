using Grow.Calc.Core.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Grow.Calc.Core.Evaluation
{
    internal sealed class ExpressionEvaluator : IExpressionEvaluator
    {
        private readonly Func<double, IValue> _numberFactory;

        public ExpressionEvaluator(Func<double, IValue> numberFactory)
        {
            _numberFactory = numberFactory ?? throw new ArgumentNullException(nameof(numberFactory));
        }

        public IValue Evaluate(
            IReadOnlyList<RpnToken> rpn,
            ISymbolTable? symbols = null)
        {
            if (rpn is null) throw new ArgumentNullException(nameof(rpn));

            var stack = new Stack<IValue>();

            foreach (var token in rpn)
            {
                switch (token.OpCode)
                {
                    case RpnOpCode.PushConstant:
                        if (token.Operand is null)
                            throw new InvalidOperationException("PushConstant without operand.");
                        stack.Push(token.Operand);
                        break;

                    case RpnOpCode.Add:
                    case RpnOpCode.Subtract:
                    case RpnOpCode.Multiply:
                    case RpnOpCode.Divide:
                        if (stack.Count < 2)
                            throw new InvalidOperationException($"Not enough values for {token.OpCode}.");

                        var right = stack.Pop();
                        var left = stack.Pop();

                        var l = left.AsNumber();
                        var r = right.AsNumber();

                        double resultNumber = token.OpCode switch
                        {
                            RpnOpCode.Add => l + r,
                            RpnOpCode.Subtract => l - r,
                            RpnOpCode.Multiply => l * r,
                            RpnOpCode.Divide => l / r,
                            _ => throw new InvalidOperationException()
                        };

                        stack.Push(_numberFactory(resultNumber));
                        break;

                    default:
                        throw new NotSupportedException(
                            $"OpCode {token.OpCode} is not supported yet.");
                }
            }

            if (stack.Count != 1)
                throw new InvalidOperationException("RPN did not reduce to a single value.");

            return stack.Pop();
        }
    }
}
