using Grow.Calc.Core.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Grow.Calc.Core.Ast.Nodes
{
    internal sealed class BinaryExpressionNode : AstNode
    {
        public IAstNode Left { get; }
        public string OpText { get; } // "+", "-", "*", "/" など
        public IAstNode Right { get; }

        public BinaryExpressionNode(
            IAstNode left,
            string opText,
            IAstNode right,
            int position)
            : base(position)
        {
            Left = left;
            OpText = opText;
            Right = right;
        }
    }
}
