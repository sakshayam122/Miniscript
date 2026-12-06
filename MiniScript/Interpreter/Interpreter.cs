namespace MiniScript;

public class Interpreter
{
    public BlockStatement Parse(string source)
    {
        var lexer = new Lexer();
        var parser = new Parser(lexer.Tokenize(source));
        return parser.Parse();
    }

    public string Execute(BlockStatement program)
    {
        // Each click starts with empty variables and output.
        var context = new RuntimeContext();
        program.Execute(context);
        return context.Output;
    }
}
