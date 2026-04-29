namespace TinyLisps.Compilers;

public abstract class Node : IVisitor
{
    public abstract Node? Visit(Node node, Node? parent);
    public abstract Node? Exit(Node node, Node? parent);

    public sealed class NumberLiteral : Node
    {
        public int Value;
        public NumberLiteral(int value) { Value = value; }

        public override Node? Visit(Node node, Node? parent) => this;
        public override Node? Exit(Node node, Node? parent) => this;
    }

    public sealed class StringLiteral : Node
    {
        public string Value;
        public StringLiteral(string value) { Value = value; }

        public override Node? Visit(Node node, Node? parent) => this;
        public override Node? Exit(Node node, Node? parent) => this;
    }

    public sealed class FunctionCall : Node
    {
        public string Name;
        public List<Node> Arguments;
        public FunctionCall(string name, List<Node> arguments)
        {
            Name = name;
            Arguments = arguments;
        }

        public override Node? Visit(Node node, Node? parent) => this;
        public override Node? Exit(Node node, Node? parent) => this;
    }

    public sealed class Program : Node
    {
        public List<Node> Body;
        public Program(List<Node> body) { Body = body; }

        public override Node? Visit(Node node, Node? parent) => this;
        public override Node? Exit(Node node, Node? parent) => this;
    }
}
