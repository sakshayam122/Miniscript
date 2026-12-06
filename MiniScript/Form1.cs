namespace MiniScript;

public partial class Form1 : Form
{
    private readonly Interpreter interpreter = new Interpreter();

    public Form1()
    {
        InitializeComponent();
        codeEditor.Text = "x = 10;\r\ny = x + 5;\r\nprint y;\r\nprint y - 3;";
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
