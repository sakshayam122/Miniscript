namespace MiniScript;

public class IfStatement : Statement
{
    public Expression Condition { get; }
    public BlockStatement ThenBlock { get; }
    public BlockStatement? ElseBlock { get; }
    public override string Label => "If";
    public override IReadOnlyList<AstNode> Children => ElseBlock == null
        ? new AstNode[] { Condition, ThenBlock }
        : new AstNode[] { Condition, ThenBlock, ElseBlock };

    public IfStatement(Expression condition, BlockStatement thenBlock, BlockStatement? elseBlock)
    {
        Condition = condition;
        ThenBlock = thenBlock;
        ElseBlock = elseBlock;
    }

    public override void Execute(RuntimeContext context)
    {
        context.CountStep();
        if (Condition.Evaluate(context) != 0)
            ThenBlock.Execute(context);
        else
            ElseBlock?.Execute(context);
    }
}
