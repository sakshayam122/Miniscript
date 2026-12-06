namespace MiniScript;

partial class Form1
{
    private readonly TextBox codeEditor = new TextBox();
    private readonly TreeView codeTree = new TreeView();
    private readonly TextBox outputBox = new TextBox();
    private readonly Button runButton = new Button();

    private void InitializeComponent()
    {
        var layout = new TableLayoutPanel();
        var editorGroup = new GroupBox();
        var treeGroup = new GroupBox();
        var outputGroup = new GroupBox();
        SuspendLayout();

        layout.Dock = DockStyle.Fill;
        layout.Padding = new Padding(8);
        layout.ColumnCount = 2;
        layout.RowCount = 3;
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 72));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 28));

        runButton.Text = "Run";
        runButton.AutoSize = true;
        runButton.Enabled = false; // Run is enabled when the interpreter is connected.
        layout.Controls.Add(runButton, 0, 0);

        editorGroup.Text = "Code editor";
        editorGroup.Dock = DockStyle.Fill;
        codeEditor.AccessibleName = "Code editor";
        codeEditor.Multiline = true;
        codeEditor.ScrollBars = ScrollBars.Both;
        codeEditor.WordWrap = false;
        codeEditor.Dock = DockStyle.Fill;
        editorGroup.Controls.Add(codeEditor);
        layout.Controls.Add(editorGroup, 0, 1);

        treeGroup.Text = "Code tree";
        treeGroup.Dock = DockStyle.Fill;
        codeTree.AccessibleName = "Code tree";
        codeTree.Dock = DockStyle.Fill;
        treeGroup.Controls.Add(codeTree);
        layout.Controls.Add(treeGroup, 1, 1);

        outputGroup.Text = "Output";
        outputGroup.Dock = DockStyle.Fill;
        outputBox.AccessibleName = "Output";
        outputBox.Multiline = true;
        outputBox.ReadOnly = true;
        outputBox.ScrollBars = ScrollBars.Vertical;
        outputBox.Dock = DockStyle.Fill;
        outputGroup.Controls.Add(outputBox);
        layout.Controls.Add(outputGroup, 0, 2);
        layout.SetColumnSpan(outputGroup, 2);

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 500);
        MinimumSize = new Size(480, 320);
        Text = "MiniScript";
        Controls.Add(layout);
        ResumeLayout();
    }
}
