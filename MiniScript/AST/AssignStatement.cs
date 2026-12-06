namespace MiniScript;

public class AssignStatement : Statement
{
    private readonly string name;
    private readonly Expression value;
    public override string Label => $"Assign: {name}";
    public override IReadOnlyList<AstNode> Children => new AstNode[] { value };

    public AssignStatement(string name, Expression value)
    {
        this.name = name;
        this.value = value;
    }

    public override void Execute(RuntimeContext context)
    {
        context.CountStep();
        context.SetVariable(name, value.Evaluate(context));
    }
}
