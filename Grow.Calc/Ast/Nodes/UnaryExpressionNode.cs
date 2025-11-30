using Grow.Calc.Core.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Grow.Calc.Core.Ast.Nodes
{
    internal sealed class UnaryExpressionNode : AstNode
    {
        public string OpText { get; }
        public IAstNode Operand { get; }

        public UnaryExpressionNode(string opText, IAstNode operand, int position)
            : base(position)
        {
            OpText = opText;
            Operand = operand;
        }
    }
}
