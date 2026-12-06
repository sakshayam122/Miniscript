namespace MiniScript;

public class Token
{
    public TokenType Kind { get; }
    public string Text { get; }
    public int Position { get; }

    public Token(TokenType kind, string text, int position)
    {
        Kind = kind;
        Text = text;
        Position = position;
    }
}
