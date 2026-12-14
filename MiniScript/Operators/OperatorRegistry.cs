namespace MiniScript;

public class OperatorRegistry
{
    private readonly Dictionary<string, BinaryOperator> operators = new();

    public OperatorRegistry()
    {
        Register(new AddOperator());
        Register(new SubtractOperator());
        Register(new MultiplyOperator());
        Register(new DivideOperator());
        foreach (string symbol in new[] { "<", "<=", ">", ">=", "==", "!=" })
            Register(new ComparisonOperator(symbol));
    }

    public void Register(BinaryOperator operation)
    {
        operators.Add(operation.Symbol, operation);
    }

    public BinaryOperator Lookup(string symbol) => operators[symbol];
}
