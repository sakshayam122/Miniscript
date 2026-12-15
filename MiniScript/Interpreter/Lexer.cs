namespace MiniScript;

public class Lexer
{
    public List<Token> Tokenize(string source)
    {
        var tokens = new List<Token>();
        int position = 0;
        int line = 1;
        while (position < source.Length)
        {
            int start = position;
            char current = source[position++];
            // Count a Windows line break as one newline.
            if (current == '\n' || (current == '\r' && (position == source.Length || source[position] != '\n')))
                line++;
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
                kind = source[start..position] switch
                {
                    "print" => TokenType.Print,
                    "if" => TokenType.If,
                    "while" => TokenType.While,
                    "else" => TokenType.Else,
                    _ => TokenType.Identifier
                };
            }
            else
            {
                bool followedByEquals = position < source.Length && source[position] == '=';
                kind = current switch
                {
                    '+' => TokenType.Plus,
                    '-' => TokenType.Minus,
                    '*' => TokenType.Multiply,
                    '/' => TokenType.Divide,
                    '(' => TokenType.LeftParen,
                    ')' => TokenType.RightParen,
                    '{' => TokenType.LeftBrace,
                    '}' => TokenType.RightBrace,
                    '=' when followedByEquals => TokenType.EqualEqual,
                    '!' when followedByEquals => TokenType.NotEqual,
                    '<' when followedByEquals => TokenType.LessEqual,
                    '>' when followedByEquals => TokenType.GreaterEqual,
                    '<' => TokenType.Less,
                    '>' => TokenType.Greater,
                    '=' => TokenType.Equals,
                    ';' => TokenType.Semicolon,
                    _ => throw new FormatException($"Unexpected character '{current}' on line {line}.")
                };
                if (kind is TokenType.EqualEqual or TokenType.NotEqual or TokenType.LessEqual or TokenType.GreaterEqual)
                    position++;
            }

            // Keep the original character position as well as the line.
            tokens.Add(new Token(kind, source[start..position], start + 1, line));
        }
        tokens.Add(new Token(TokenType.EndOfFile, "", source.Length + 1, line));
        return tokens;
    }
}
