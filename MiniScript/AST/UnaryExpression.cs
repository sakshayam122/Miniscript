namespace MiniScript;

public class UnaryExpression : Expression
{
    public Expression Operand { get; }
    public override string Label => "Negate";
    public override IReadOnlyList<AstNode> Children => new AstNode[] { Operand };

    public UnaryExpression(Expression operand)
    {
        Operand = operand;
    }

    public override int Evaluate(RuntimeContext context) => checked(-Operand.Evaluate(context));
}
