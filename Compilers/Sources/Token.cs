namespace TinyLisps.Compilers;

public class Token
{
    public ElementKind Kind;
    public string Value;
    public Token(ElementKind kind, string value)
    {
        Kind = kind;
        Value = value;
    }
}
