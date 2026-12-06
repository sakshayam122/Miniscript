namespace MiniScript;

public abstract class Expression : AstNode
{
    public abstract int Evaluate(RuntimeContext context);
}
