using Grow.Calc.Core.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Grow.Calc.Core.Ast.Nodes
{
    internal abstract class AstNode : IAstNode
    {
        public int Position { get; }

        protected AstNode(int position)
        {
            Position = position;
        }
    }
}
