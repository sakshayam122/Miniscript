namespace MiniScript;

public class Token
{
    public TokenType Kind { get; }
    public string Text { get; }
    public int Position { get; }
    public int Line { get; }

    public Token(TokenType kind, string text, int position, int line = 1)
    {
        Kind = kind;
        Text = text;
        Position = position;
        Line = line;
    }
}
