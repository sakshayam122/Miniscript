namespace MiniScript;

public abstract class AstNode
{
    public abstract string Label { get; }
    // A leaf, such as a number, has no child nodes.
    public virtual IReadOnlyList<AstNode> Children => Array.Empty<AstNode>();
}
