namespace MiniScript;

public class BlockStatement : Statement
{
    private readonly List<Statement> statements = new();
    public override string Label { get; }

    public BlockStatement(string label = "Program")
    {
        Label = label;
    }

    public override IReadOnlyList<AstNode> Children => statements.AsReadOnly();

    public void Add(Statement statement) => statements.Add(statement);

    public override void Execute(RuntimeContext context)
    {
        // Later statements can read values saved by earlier ones.
        foreach (Statement statement in statements)
            statement.Execute(context);
    }
}
