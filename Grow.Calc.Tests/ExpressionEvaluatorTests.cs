using Grow.Calc.Core.Abstractions;
using Grow.Calc.Core.Evaluation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Grow.Calc.Tests
{
    public class ExpressionEvaluatorTests
    {
        private static IExpressionEvaluator CreateEvaluator()
            => new ExpressionEvaluator(n => TestValue.FromNumber(n));
        // ExpressionEvaluator のコンストラクタは
        // Func<double, IValue> を受け取る想定

        private static RpnToken Const(double v)
            => new RpnToken(RpnOpCode.PushConstant, TestValue.FromNumber(v));

        [Fact]
        public void Evaluate_NumberOnly_ReturnsSameValue()
        {
            var evaluator = CreateEvaluator();
            var rpn = new[]
            {
            Const(42.0),
        };

            var result = evaluator.Evaluate(rpn);

            Assert.Equal(42.0, result.AsNumber());
        }

        [Fact]
        public void Evaluate_SimpleAddition_ReturnsSum()
        {
            // 1 2 +  => 3
            var evaluator = CreateEvaluator();
            var rpn = new[]
            {
            Const(1.0),
            Const(2.0),
            new RpnToken(RpnOpCode.Add),
        };

            var result = evaluator.Evaluate(rpn);

            Assert.Equal(3.0, result.AsNumber(), precision: 10);
        }

        [Fact]
        public void Evaluate_MixedOperations_RespectsRpnOrder()
        {
            // 1 2 3 * +  => 7
            var evaluator = CreateEvaluator();
            var rpn = new[]
            {
            Const(1.0),
            Const(2.0),
            Const(3.0),
            new RpnToken(RpnOpCode.Multiply),
            new RpnToken(RpnOpCode.Add),
        };

            var result = evaluator.Evaluate(rpn);

            Assert.Equal(7.0, result.AsNumber(), precision: 10);
        }
    }
}