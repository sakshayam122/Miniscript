namespace MiniScript;

public class ComparisonOperator : BinaryOperator
{
    public override string Symbol { get; }

    public ComparisonOperator(string symbol)
    {
        Symbol = symbol;
    }

    public override int Apply(int left, int right)
    {
        // Comparisons produce integers so their results can be printed or stored.
        bool result = Symbol switch
        {
            "==" => left == right,
            "!=" => left != right,
            "<" => left < right,
            ">" => left > right,
            "<=" => left <= right,
            ">=" => left >= right,
            _ => throw new InvalidOperationException("Unknown comparison " + Symbol)
        };
        return result ? 1 : 0;
    }
}
