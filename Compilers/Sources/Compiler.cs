namespace TinyLisps.Compilers;

using System.Text;

/// <summary>
/// 这是模拟https://github.com/jamiebuilds/the-super-tiny-compiler实现的一个Lisp到C#的极简编译器.
/// 这里会使用几个函数来代替最佳实践形式里的类型.
/// 该项目仅能处理函数调用, 整数字面量和字符串字面量. 合法的Lisp代码会被翻译为一个嵌套的C#语句, 或者说C系语言里这个语句都是合法的.
/// </summary>
public class Compiler
{
    /// <summary>
    /// 将Lisp源代码转换为Token列表.
    /// </summary>
    /// <param name="input">Lisp源代码.</param>
    /// <returns>经过分词得到的Token列表.</returns>
    /// <exception cref="InvalidDataException">非法字符, 无法识别为任何Token.</exception>
    public static List<Token> Tokenize(string input)
    {
        var position = 0;
        List<Token> tokens = [];
        while (position < input.Length)
        {
            var current = input[position];
            if (current is '(')
            {
                tokens.Add(new Token(ElementKind.LeftParen, "("));
                position++;
                continue;
            }
            if (current is ')')
            {
                tokens.Add(new Token(ElementKind.RightParen, ")"));
                position++;
                continue;
            }
            if (char.IsWhiteSpace(current))
            {
                position++;
                continue;
            }
            if (char.IsDigit(current))
            {
                var value = new StringBuilder();
                while (char.IsDigit(current))
                {
                    value.Append(current);
                    position++;
                    current = input[position];
                }
                tokens.Add(new Token(ElementKind.NumberLiteral, value.ToString()));
                continue;
            }
            if (current is '\"')
            {
                var value = new StringBuilder();
                // 跳过"
                position++;
                current = input[position];
                while (current != '"')
                {
                    value.Append(current);
                    position++;
                    current = input[position];
                }
                tokens.Add(new Token(ElementKind.StringLiteral, value.ToString()));
                // 跳过"
                position++;
                current = input[position];
                continue;
            }
            if (char.IsLetter(current))
            {
                var value = new StringBuilder();
                while (char.IsLetter(current))
                {
                    value.Append(current);
                    position++;
                    current = input[position];
                }
                tokens.Add(new Token(ElementKind.Name, value.ToString()));
                continue;
            }
            throw new InvalidDataException($"WTF is this: {current}");
        }
        return tokens;
    }

    /// <summary>
    /// 将Token列表转换为抽象语法树(Abstract Syntax Tree). 抽象的意思是, 丢弃了所有语义无关的Token, 将剩下具有语义功能的Token组织成的树.
    /// 这里是用了一个递归函数walk()实现的, 在最佳实践中应该是从一个入口开始的递归下降解析器类型.
    /// 这里能这么写是因为Lisp代码结构只有一种, 一个被括号包围的三元组, 所有只需要在走到两个参数时递归即可.
    /// </summary>
    /// <param name="tokens">Token列表.</param>
    /// <returns>抽象语法树.</returns>
    /// <exception cref="InvalidDataException">处理不了的意外Token.</exception>
    public static Node Parse(List<Token> tokens)
    {
        var position = 0;
        Node walk()
        {
            var token = tokens[position];
            if (token.Kind == ElementKind.NumberLiteral)
            {
                position++;
                return new Node.NumberLiteral(int.Parse(token.Value));
            }
            if (token.Kind == ElementKind.StringLiteral)
            {
                position++;
                return new Node.StringLiteral(token.Value);
            }
            if (token.Kind == ElementKind.LeftParen)
            {
                // 跳过`(`
                position++;
                token = tokens[position];
                var call = new Node.FunctionCall(token.Value, []);
                // 跳过函数名
                position++;
                token = tokens[position];
                while (token.Kind != ElementKind.RightParen)
                {
                    var argument = walk();
                    call.Arguments.Add(argument);
                    // walk()内部会更新第一行, 这里是不需要的, 否则会跳过第二个参数.
                    // walk()不会更新第二行, 第二行去掉会导致在`)`处抛出异常.
                    // position++;
                    token = tokens[position];
                }
                // 跳过右括号
                position++;
                return call;
            }
            throw new InvalidDataException($"WTF is this: {token.Kind}");
        }
        var ast = new Node.Program([]);
        while (position < tokens.Count)
        {
            var node = walk();
            ast.Body.Add(node);
        }
        return ast;
    }

    /// <summary>
    /// 它相当于最佳实践中的TreeWalker, 它是负责从根节点遍历AST的.
    /// 访问者模式实际上就是直接对一个实例进行操作, 区别有两点:
    /// 1. 它在类型内部实现visit和exit方法, 因此它的访问权限是最高级别.
    /// 2. 它相当于打桩, 在出入节点时执行额外的一些操作, 因此它是可替换的, 你也可以写个LogVisitor, 它只是输出每个节点的类型.
    /// 在ADT风格的AST中, 你不需要访问者模式, 取而代之的是每种Visitor对应一个函数, 函数里通过模式匹配进行多态分发.
    /// 由于ADT语言通常是模块内全公开的, 因此它规避了访问私有成员这个问题.
    ///
    /// 这里这个WalkTree是最简单的Walker实现, 它在进入有子节点列表的节点时递归一次, 按顺序visit每个子节点, 在叶节点上它就visit一次就退出.
    /// </summary>
    /// <param name="astRoot">AST的根节点.</param>
    /// <param name="visitor">访问者模式接口的一个实现.</param>
    /// <exception cref="InvalidDataException">处理不了的意外节点.</exception>
    public static void WalkTree(Node astRoot, IVisitor visitor)
    {
        void WalkNodes(IEnumerable<Node> nodes, Node parent)
        {
            foreach (var node in nodes)
            {
                WalkNode(node, parent);
            }
        }

        void WalkNode(Node node, Node? parent)
        {
            visitor.Visit(node, parent);

            switch (node)
            {
                case Node.Program program:
                    WalkNodes(program.Body, program);
                    break;
                case Node.FunctionCall functionCall:
                    WalkNodes(functionCall.Arguments, functionCall);
                    break;
                case Node.NumberLiteral:
                case Node.StringLiteral:
                    break;
                default:
                    throw new InvalidDataException($"WTF is this: {node.GetType().Name}");
            }

            visitor.Exit(node, parent);
        }

        WalkNode(astRoot, null);
    }

    /// <summary>
    /// 将AST转换为C#代码. 这里是一个简单的递归函数, 通过模式匹配对不同类型的节点进行处理.
    /// </summary>
    /// <param name="node">要转换的AST节点.</param>
    /// <returns>转换后的C#代码.</returns>
    /// <exception cref="InvalidDataException">处理不了的意外节点.</exception>
    public static string GenerateCode(Node node)
    {
        switch (node)
        {
            case Node.Program program:
                var lines = new List<string>();
                foreach (var stmt in program.Body)
                {
                    lines.Add(GenerateCode(stmt));
                }
                return string.Join('\n', lines);

            case Node.FunctionCall call:
                var callee = call.Name;
                var args = new List<string>();
                foreach (var arg in call.Arguments)
                {
                    args.Add(GenerateCode(arg));
                }
                return $"{callee}({string.Join(", ", args)})";

            case Node.NumberLiteral number:
                return number.Value.ToString();

            case Node.StringLiteral str:
                return $"\"{str.Value}\"";

            default:
                throw new InvalidDataException($"WTF is this: {node.GetType().Name}");
        }
    }
    public static string ConvertLispToCSharp(string lispCode)
    {
        var tokens = Tokenize(lispCode);
        var ast = Parse(tokens);

        var transformer = new TransformerVisitor();
        WalkTree(ast, transformer);

        var csharpCode = GenerateCode(ast);
        return csharpCode;
    }
}



