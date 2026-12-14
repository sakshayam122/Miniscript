namespace MiniScript;

public class WhileStatement : Statement
{
    public Expression Condition { get; }
    public BlockStatement Body { get; }
    public override string Label => "While";
    public override IReadOnlyList<AstNode> Children => new AstNode[] { Condition, Body };

    public WhileStatement(Expression condition, BlockStatement body)
    {
        Condition = condition;
        Body = body;
    }

    public override void Execute(RuntimeContext context)
    {
        while (Condition.Evaluate(context) != 0)
        {
            // Even an empty loop must eventually hit the step limit.
            context.CountStep();
            Body.Execute(context);
        }
    }
}
