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
