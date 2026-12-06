namespace MiniScript;

public class BinaryExpression : Expression
{
    public Expression Left { get; }
    public Expression Right { get; }
    public BinaryOperator Operator { get; }
    public override string Label => Operator.Symbol;
    public override IReadOnlyList<AstNode> Children => new AstNode[] { Left, Right };

    public BinaryExpression(Expression left, BinaryOperator operation, Expression right)
    {
        Left = left;
        Operator = operation;
        Right = right;
    }

    public override int Evaluate(RuntimeContext context)
    {
        // Each side can be another expression, so evaluate both before applying the operator.
        int left = Left.Evaluate(context);
        int right = Right.Evaluate(context);
        return Operator.Apply(left, right);
    }
}
