using Grow.Calc.Core.Evaluation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Grow.Calc.Tests
{
    public class ExpressionEngineTests
    {
        [Fact]
        public void Evaluate_SimpleExpression_ReturnsExpectedNumber()
        {
            var engine = new ExpressionEngine();

            var value = engine.Evaluate("1 + 2 * 3");

            Assert.Equal(7.0, value.AsNumber(), precision: 10);
        }

        [Fact]
        public void Evaluate_Parentheses_ChangePrecedence()
        {
            var engine = new ExpressionEngine();

            var value = engine.Evaluate("(1 + 2) * 3");

            Assert.Equal(9.0, value.AsNumber(), precision: 10);
        }

        [Fact]
        public void Evaluate_DecimalNumbers_Work()
        {
            var engine = new ExpressionEngine();

            var value = engine.Evaluate("0.5 + 1.25");

            Assert.Equal(1.75, value.AsNumber(), precision: 10);
        }
    }
}