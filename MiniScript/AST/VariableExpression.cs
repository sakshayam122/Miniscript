namespace MiniScript;

public class VariableExpression : Expression
{
    public string Name { get; }
    public override string Label => $"Variable: {Name}";

    public VariableExpression(string name)
    {
        Name = name;
    }

    public override int Evaluate(RuntimeContext context) => context.GetVariable(Name);
}
