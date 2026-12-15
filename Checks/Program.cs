using MiniScript;

// Build the same tree the parser should produce for the sample program.
var program = new BlockStatement();
program.Add(new AssignStatement("x", new NumberExpression(10)));
program.Add(new AssignStatement("y", new BinaryExpression(
    new VariableExpression("x"), new AddOperator(), new NumberExpression(5))));
program.Add(new PrintStatement(new VariableExpression("y")));
program.Add(new PrintStatement(new BinaryExpression(
    new VariableExpression("y"), new SubtractOperator(), new NumberExpression(3))));

var context = new RuntimeContext();
program.Execute(context);
if (context.Output != $"15{Environment.NewLine}12{Environment.NewLine}")
    throw new Exception("Expected 15 and 12 on separate lines.");

AstNode sum = program.Children[1].Children[0];
if (program.Label != "Program" || program.Children.Count != 4 ||
    sum.Label != "+" || sum.Children[0].Label != "Variable: x" ||
    sum.Children[1].Label != "Number: 5")
    throw new Exception("Unexpected tree structure.");

new AssignStatement("x", new NumberExpression(20)).Execute(context);
if (context.GetVariable("x") != 20)
    throw new Exception("Reassignment failed.");

Console.Write(context.Output);
Console.WriteLine("Tree and reassignment checks passed.");

var interpreter = new Interpreter();
string Run(string source) => interpreter.Execute(interpreter.Parse(source));

void ExpectOutput(string source, string expected)
{
    if (Run(source) != expected)
        throw new Exception($"Unexpected output for {source}");
}

void ExpectError(string source, string message)
{
    try
    {
        Run(source);
    }
    catch (Exception error) when (error.Message.Contains(message))
    {
        return;
    }
    throw new Exception($"Expected {message} for {source}");
}

string newline = Environment.NewLine;
// Run both demos from source so the lexer and parser are tested together.
ExpectOutput("x = 10; y = x + 5; print y; print y - 3;", $"15{newline}12{newline}");
string demo = """
    x = 2;
    while (x <= 5) {
        if (x == 3) {
            print x * 10;
        } else {
            print (x + 1) * 2;
        }
        x = x + 1;
    }
    print x;
    """;
ExpectOutput(demo, $"6{newline}30{newline}10{newline}12{newline}6{newline}");

AstNode loop = interpreter.Parse(demo).Children[1];
if (loop.Label != "While" || loop.Children.Count != 2 ||
    loop.Children[0].Label != "<=" || loop.Children[1].Label != "Body" ||
    loop.Children[1].Children[0].Label != "If")
    throw new Exception("Expected a loop with a condition and a nested if statement.");

ExpectOutput("if (0) { print 1 / 0; } else { result = 7; } print result;", "7" + newline);
ExpectError("x = 9; print 1 / 0;", "Cannot divide by zero");
ExpectError("print x;", "Undefined variable");
Console.WriteLine("Both demos, nested tree and fresh-run checks passed.");

ExpectOutput("", "");
ExpectOutput("print 5;", "5" + newline);
ExpectOutput("print (2 + 3) * 4;", "20" + newline);
ExpectOutput("print -5 + 2;", "-3" + newline);
ExpectOutput("print -(2 + 3);", "-5" + newline);
ExpectOutput("print 3 * -2;", "-6" + newline);
ExpectOutput("x = 3; print 1 - --x;", "-2" + newline);
ExpectOutput("print ((2 + 3) * 4) / -3;", "-6" + newline);
ExpectError("print (2 + 3;", "Expected ')'");
ExpectError("print -;", "Expected a number or variable");

AstNode negation = interpreter.Parse("print -(2 + 3);").Children[0].Children[0];
if (negation.Label != "Negate" || negation.Children.Count != 1 || negation.Children[0].Label != "+")
    throw new Exception("Expected the sum to be the child of the negation.");
ExpectOutput("print 2 * 3;", "6" + newline);
ExpectOutput("print 8 / 2;", "4" + newline);
ExpectOutput("print 7 / 2;", "3" + newline);
ExpectOutput("print 2 + 3 * 4;", "14" + newline);
ExpectOutput("print 20 / 2 / 2;", "5" + newline);
ExpectOutput("x = 0 - 7; print x / 2;", "-3" + newline);
ExpectError("print 5 / 0;", "Cannot divide by zero");
ExpectOutput("print 5 + 3;", "8" + newline);
ExpectOutput("print 10 - 3 + 2;", "9" + newline);
ExpectOutput("print 3 - 5;", "-2" + newline);
ExpectOutput("x = 10; print x;", "10" + newline);
ExpectOutput("x = 5; y = x + 2; print y;", "7" + newline);
ExpectOutput("x = 1; x = x + 2; print x;", "3" + newline);
ExpectOutput("_a2 = 4;\nPrint = _a2; print Print;", "4" + newline);

ExpectOutput("print 3 < 5;", "1" + newline);
ExpectOutput("print 4 >= 4;", "1" + newline);
ExpectOutput("print 5 != 5;", "0" + newline);
ExpectOutput("print 2 + 3 == 5;", "1" + newline);
ExpectOutput("print 3 > 7;", "0" + newline);
ExpectOutput("x = 3; print x == 3;", "1" + newline);
ExpectOutput("x=2<=2; print x;", "1" + newline);
ExpectOutput("print 0 == 3 < 2;", "1" + newline);
ExpectOutput("print 3 < 2 < 1;", "1" + newline);
ExpectOutput("print -2 * 3 >= 1 - 4;", "0" + newline);
ExpectError("print 3 ! 4;", "Unexpected character");
ExpectError("print 3 == ;", "Expected a number or variable");

ExpectOutput("if (2 < 3) { print 1; } else { print missing; }", "1" + newline);
ExpectOutput("if (0) { print missing; } else { print 7; }", "7" + newline);
ExpectOutput("if (0) { print 99; }", "");
ExpectOutput("if (-1) { print 1; }", "1" + newline);
ExpectOutput("x = 2; if (x) { if (x == 2) { x = 5; } } print x;", "5" + newline);
ExpectOutput("if (1) {} else {} print 4;", "4" + newline);
ExpectOutput("iffy = 1; elsewhere = 2; print iffy + elsewhere;", "3" + newline);
ExpectError("if (1) { print 1;", "Expected '}'");
ExpectError("if (1) print 1;", "Expected '{'");
ExpectError("else { print 1; }", "Unexpected 'else'");

AstNode decision = interpreter.Parse("if (1) { print 2; } else { print 3; }").Children[0];
if (decision.Label != "If" || decision.Children.Count != 3 ||
    decision.Children[0].Label != "Number: 1" || decision.Children[1].Label != "Then" ||
    decision.Children[2].Label != "Else")
    throw new Exception("Expected a condition and both branches in the tree.");

ExpectOutput("x = 0; while (x < 3) { print x; x = x + 1; }", $"0{newline}1{newline}2{newline}");
ExpectOutput("while (0) { print missing; }", "");
ExpectOutput("whileCount = 2; print whileCount;", "2" + newline);
ExpectOutput("x = 2; while (x) { if (x == 1) { print x; } x = x - 1; } print x;", $"1{newline}0{newline}");
ExpectError("while (1) { }", "Step limit");
ExpectError("while (1) { print 1; }", "Step limit");
ExpectError("while 1 { }", "Expected '('");
ExpectError("while (0) {", "Expected '}'");

ExpectError("print 1;\r\nprint @;", "on line 2");
ExpectError("print 1\nprint 2;", "Line 1: Expected ';'");
ExpectError("print 1;\nprint 2 + ;", "Line 2: Expected a number");
ExpectError("print 1;\rprint 2147483648;", "on line 2");
ExpectError("print z;", "Undefined variable");
ExpectError("print 5", "Expected ';'");
ExpectError("print 5 + ;", "Expected a number or variable");
ExpectError("print @;", "Unexpected character");
ExpectError("print 1; junk", "Expected '='");
ExpectError("print 2147483648;", "Number too large");
ExpectOutput("x = 5;", "");
ExpectError("print x;", "Undefined variable");

try
{
    interpreter.MaxSteps = 0;
    throw new Exception("Zero should be rejected.");
}
catch (ArgumentOutOfRangeException)
{
    Console.WriteLine("Zero step limit rejected.");
}

// One assignment, one loop iteration and one update use exactly three steps.
string countdown = "x = 1; while (x) { x = x - 1; }";
interpreter.MaxSteps = 3;
ExpectOutput(countdown, "");
interpreter.MaxSteps = 2;
ExpectError(countdown, "Step limit of 2 exceeded");
ExpectError("while (1) {}", "Step limit of 2 exceeded");
ExpectOutput("print 1; print 2;", $"1{newline}2{newline}");

interpreter.MaxSteps = 1;
ExpectError("while (1) { print 1; }", "Step limit of 1 exceeded");
ExpectOutput("print 1;", "1" + newline);
ExpectError("print 1; print 2;", "Step limit");
ExpectError("x = 1; print x;", "Step limit");
Console.WriteLine("Source, error and step limit checks passed.");
