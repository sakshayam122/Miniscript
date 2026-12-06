namespace MiniScript;

public class PrintStatement : Statement
{
    private readonly Expression value;
    public override string Label => "Print";
    public override IReadOnlyList<AstNode> Children => new AstNode[] { value };

    public PrintStatement(Expression value)
    {
        this.value = value;
    }

    public override void Execute(RuntimeContext context)
    {
        context.CountStep();
        context.WriteLine(value.Evaluate(context));
    }
}
