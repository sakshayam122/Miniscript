namespace MiniScript;

public class DivideOperator : BinaryOperator
{
    public override string Symbol => "/";
    public override int Apply(int left, int right)
    {
        if (right == 0)
            throw new InvalidOperationException("Cannot divide by zero.");
        return left / right;
    }
}
