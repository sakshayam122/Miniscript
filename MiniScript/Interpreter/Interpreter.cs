namespace MiniScript;

public class Interpreter
{
    private int maxSteps = 1000;

    public int MaxSteps
    {
        get => maxSteps;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(MaxSteps), "Step limit must be positive.");
            maxSteps = value;
        }
    }

    public BlockStatement Parse(string source)
    {
        var lexer = new Lexer();
        var parser = new Parser(lexer.Tokenize(source));
        return parser.Parse();
    }

    public string Execute(BlockStatement program)
    {
        // Each click starts with empty variables and output.
        var context = new RuntimeContext(MaxSteps);
        program.Execute(context);
        return context.Output;
    }
}
