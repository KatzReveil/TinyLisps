namespace TinyLisps.Compilers;

public interface IVisitor
{
    Node? Visit(Node node, Node? parent);
    Node? Exit(Node node, Node? parent);
}

public class TransformerVisitor : IVisitor
{
    public Node? Visit(Node node, Node? parent)
    {
        return node;
    }

    public Node? Exit(Node node, Node? parent)
    {
        if (node is Node.NumberLiteral n)
            return new Node.NumberLiteral(n.Value);

        if (node is Node.StringLiteral s)
            return new Node.StringLiteral(s.Value);

        if (node is Node.FunctionCall call)
            return new Node.FunctionCall(call.Name, call.Arguments);

        if (node is Node.Program program)
            return new Node.Program(program.Body);

        return node;
    }
}
