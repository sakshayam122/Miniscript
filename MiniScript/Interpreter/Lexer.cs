namespace MiniScript;

public class Lexer
{
    public List<Token> Tokenize(string source)
    {
        var tokens = new List<Token>();
        int position = 0;
        while (position < source.Length)
        {
            int start = position;
            char current = source[position++];
            if (char.IsWhiteSpace(current))
                continue;

            TokenType kind;
            if (char.IsAsciiDigit(current))
            {
                while (position < source.Length && char.IsAsciiDigit(source[position]))
                    position++;
                kind = TokenType.Number;
            }
            else if (char.IsLetter(current) || current == '_')
            {
                while (position < source.Length &&
                    (char.IsLetterOrDigit(source[position]) || source[position] == '_'))
                    position++;
                kind = source[start..position] == "print" ? TokenType.Print : TokenType.Identifier;
            }
            else
            {
                kind = current switch
                {
                    '+' => TokenType.Plus,
                    '-' => TokenType.Minus,
                    '*' => TokenType.Multiply,
                    '/' => TokenType.Divide,
                    '(' => TokenType.LeftParen,
                    ')' => TokenType.RightParen,
                    '=' => TokenType.Equals,
                    ';' => TokenType.Semicolon,
                    _ => throw new FormatException($"Unexpected character '{current}' at position {start + 1}.")
                };
            }

            // Positions in error messages start at 1.
            tokens.Add(new Token(kind, source[start..position], start + 1));
        }
        tokens.Add(new Token(TokenType.EndOfFile, "", source.Length + 1));
        return tokens;
    }
}
