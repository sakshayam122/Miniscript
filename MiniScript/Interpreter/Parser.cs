namespace MiniScript;

public class Parser
{
    private readonly IReadOnlyList<Token> tokens;
    private readonly OperatorRegistry operators = new();
    private int position;
    private Token Current => tokens[position];

    public Parser(IReadOnlyList<Token> tokens)
    {
        this.tokens = tokens;
    }

    public BlockStatement Parse()
    {
        var program = new BlockStatement();
        while (Current.Kind != TokenType.EndOfFile)
            program.Add(ParseStatement());
        return program;
    }

    private Statement ParseStatement()
    {
        if (Match(TokenType.If))
            return ParseIfStatement();
        if (Match(TokenType.While))
            return new WhileStatement(ParseCondition("while"), ParseBlock("Body"));
        if (Current.Kind == TokenType.Else)
            throw new FormatException($"Unexpected 'else' on line {Current.Line}.");

        Statement statement;
        if (Match(TokenType.Print))
        {
            statement = new PrintStatement(ParseExpression());
        }
        else
        {
            Token name = Consume(TokenType.Identifier, "Expected an assignment, 'print', 'if' or 'while'");
            Consume(TokenType.Equals, "Expected '=' after the variable name");
            statement = new AssignStatement(name.Text, ParseExpression());
        }

        Consume(TokenType.Semicolon, "Expected ';' after the statement");
        return statement;
    }

    private Expression ParseCondition(string keyword)
    {
        Consume(TokenType.LeftParen, $"Expected '(' after '{keyword}'");
        Expression condition = ParseExpression();
        Consume(TokenType.RightParen, "Expected ')' after the condition");
        return condition;
    }

    private IfStatement ParseIfStatement()
    {
        Expression condition = ParseCondition("if");
        BlockStatement thenBlock = ParseBlock("Then");
        BlockStatement? elseBlock = Match(TokenType.Else) ? ParseBlock("Else") : null;
        return new IfStatement(condition, thenBlock, elseBlock);
    }

    private BlockStatement ParseBlock(string label)
    {
        Consume(TokenType.LeftBrace, "Expected '{' to start the block");
        var block = new BlockStatement(label);
        while (Current.Kind != TokenType.RightBrace && Current.Kind != TokenType.EndOfFile)
            block.Add(ParseStatement());
        Consume(TokenType.RightBrace, "Expected '}' to close the block");
        return block;
    }

    private Expression ParseExpression()
    {
        Expression left = ParseComparison();
        while (Current.Kind == TokenType.EqualEqual || Current.Kind == TokenType.NotEqual)
        {
            BinaryOperator operation = operators.Lookup(Current.Text);
            position++;
            left = new BinaryExpression(left, operation, ParseComparison());
        }
        return left;
    }

    private Expression ParseComparison()
    {
        Expression left = ParseAddition();
        while (Current.Kind is TokenType.Less or TokenType.LessEqual or TokenType.Greater or TokenType.GreaterEqual)
        {
            BinaryOperator operation = operators.Lookup(Current.Text);
            position++;
            left = new BinaryExpression(left, operation, ParseAddition());
        }
        return left;
    }

    private Expression ParseAddition()
    {
        Expression left = ParseTerm();
        // Each new operator uses the whole expression built so far on its left.
        while (Current.Kind == TokenType.Plus || Current.Kind == TokenType.Minus)
        {
            BinaryOperator operation = operators.Lookup(Current.Text);
            position++;
            left = new BinaryExpression(left, operation, ParseTerm());
        }
        return left;
    }

    private Expression ParseTerm()
    {
        Expression left = ParseUnary();
        while (Current.Kind == TokenType.Multiply || Current.Kind == TokenType.Divide)
        {
            BinaryOperator operation = operators.Lookup(Current.Text);
            position++;
            left = new BinaryExpression(left, operation, ParseUnary());
        }
        return left;
    }

    private Expression ParseUnary()
    {
        if (Match(TokenType.Minus))
            return new UnaryExpression(ParseUnary());
        return ParsePrimary();
    }

    private Expression ParsePrimary()
    {
        Token token = Current;
        if (Match(TokenType.LeftParen))
        {
            Expression expression = ParseExpression();
            Consume(TokenType.RightParen, "Expected ')' after the expression");
            return expression;
        }

        if (Match(TokenType.Number))
        {
            if (!int.TryParse(token.Text, out int value))
                throw new FormatException($"Number too large on line {token.Line}. The largest integer literal is 2147483647.");
            return new NumberExpression(value);
        }

        Consume(TokenType.Identifier, "Expected a number or variable, '(' or unary '-'");
        return new VariableExpression(token.Text);
    }

    private bool Match(TokenType kind)
    {
        if (Current.Kind != kind)
            return false;
        position++;
        return true;
    }

    private Token Consume(TokenType kind, string message)
    {
        Token token = Current;
        if (!Match(kind))
        {
            // A missing semicolon belongs to the statement that just ended.
            int line = kind == TokenType.Semicolon ? tokens[position - 1].Line : token.Line;
            string found = token.Kind == TokenType.EndOfFile ? "end of input" : $"'{token.Text}'";
            throw new FormatException($"Line {line}: {message}. Found {found}.");
        }
        return token;
    }
}
