using System.Collections.Generic;

namespace SQLQueryParserValidator.AST
{
    // One node of the Abstract Syntax Tree.
    public class AstNode
    {
        public string Label { get; private set; }
        public List<AstNode> Children { get; private set; }

        public AstNode(string label)
        {
            Label = label;
            Children = new List<AstNode>();
        }

        public AstNode Add(string label)
        {
            AstNode child = new AstNode(label);
            Children.Add(child);
            return child;
        }

        public void Add(AstNode child)
        {
            Children.Add(child);
        }
    }
}
