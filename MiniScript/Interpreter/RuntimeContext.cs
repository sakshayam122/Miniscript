namespace MiniScript;

public class RuntimeContext
{
    // Each run keeps its own variables and printed results.
    private readonly Dictionary<string, int> variables = new();
    private readonly System.Text.StringBuilder output = new();
    public string Output => output.ToString();

    public int GetVariable(string name)
    {
        if (!variables.TryGetValue(name, out int value))
            throw new InvalidOperationException($"Undefined variable '{name}'.");
        return value;
    }

    public void SetVariable(string name, int value) => variables[name] = value;
    public void WriteLine(int value) => output.AppendLine(value.ToString());
}
