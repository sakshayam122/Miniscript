namespace MiniScript;

public class NumberExpression : Expression
{
    public int Value { get; }
    public override string Label => $"Number: {Value}";

    public NumberExpression(int value)
    {
        Value = value;
    }

    public override int Evaluate(RuntimeContext context) => Value;
}
