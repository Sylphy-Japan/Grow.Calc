using System;
using System.Collections.Generic;
using System.Text;

namespace Grow.Calc.Core.Ast.Nodes
{
    internal sealed class NumberLiteralNode : AstNode
    {
        public double Value { get; }

        public NumberLiteralNode(double value, int position)
            : base(position)
        {
            Value = value;
        }
    }
}
