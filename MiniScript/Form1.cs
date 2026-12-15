namespace MiniScript;

public partial class Form1 : Form
{
    private readonly Interpreter interpreter = new Interpreter();

    public Form1()
    {
        InitializeComponent();
        codeEditor.Text = """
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
    }

    private void RunButton_Click(object? sender, EventArgs e)
    {
        outputBox.Clear();
        codeTree.Nodes.Clear();
        try
        {
            BlockStatement program = interpreter.Parse(codeEditor.Text);
            codeTree.Nodes.Add(BuildTree(program));
            codeTree.ExpandAll();
            codeTree.TopNode = codeTree.Nodes[0];
            outputBox.Text = interpreter.Execute(program);
        }
        catch (OverflowException)
        {
            outputBox.Text = "Error: The result is outside the 32-bit integer range.";
        }
        catch (Exception error) when (error is FormatException or InvalidOperationException)
        {
            outputBox.Text = "Error: " + error.Message;
        }
    }

    private TreeNode BuildTree(AstNode node)
    {
        var treeNode = new TreeNode(node.Label);
        foreach (AstNode child in node.Children)
            treeNode.Nodes.Add(BuildTree(child));
        return treeNode;
    }
}
