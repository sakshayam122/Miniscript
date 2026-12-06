namespace MiniScript;

public abstract class BinaryOperator
{
    public abstract string Symbol { get; }
    public abstract int Apply(int left, int right);
}
