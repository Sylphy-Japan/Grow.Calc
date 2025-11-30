using System;
using System.Collections.Generic;
using System.Text;

namespace Grow.Calc.Core.Ast.Nodes
{
    internal sealed class IdentifierNode : AstNode
    {
        public string Name { get; }

        public IdentifierNode(string name, int position)
            : base(position)
        {
            Name = name;
        }
    }
}
