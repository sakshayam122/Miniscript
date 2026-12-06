namespace MiniScript;

public abstract class Statement : AstNode
{
    public abstract void Execute(RuntimeContext context);
}
