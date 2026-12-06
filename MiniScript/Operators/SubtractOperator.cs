namespace MiniScript;

public class SubtractOperator : BinaryOperator
{
    public override string Symbol => "-";
    public override int Apply(int left, int right) => checked(left - right);
}
