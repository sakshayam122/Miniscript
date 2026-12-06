namespace MiniScript;

public class RuntimeContext
{
    // Each run keeps its own variables and printed results.
    private readonly Dictionary<string, int> variables = new();
    private readonly System.Text.StringBuilder output = new();
    public string Output => output.ToString();
    private readonly int maxSteps;
    private int steps;

    public RuntimeContext(int maxSteps = 1000)
    {
        if (maxSteps <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxSteps), "Step limit must be positive.");
        this.maxSteps = maxSteps;
    }

    // Only assignments and prints count. The program block just groups them.
    public void CountStep()
    {
        if (steps >= maxSteps)
            throw new InvalidOperationException($"Step limit of {maxSteps} exceeded.");
        steps++;
    }

    public int GetVariable(string name)
    {
        if (!variables.TryGetValue(name, out int value))
            throw new InvalidOperationException($"Undefined variable '{name}'.");
        return value;
    }

    public void SetVariable(string name, int value) => variables[name] = value;
    public void WriteLine(int value) => output.AppendLine(value.ToString());
}
