namespace TinyLisps.Compilers;

internal static class Entrypoint
{
    private static void Main(string[] args)
    {
        var code = "(minus 2 (add 1 (multiply 2 3)))";
        var csharpCode = Compiler.ConvertLispToCSharp(code);
        Console.WriteLine(csharpCode);
    }
}
