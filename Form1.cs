namespace RelayDesktop;

public partial class Form1 : Form
{
    private readonly TextBox goal = new();
    private readonly TextBox progress = new();
    private readonly TextBox next = new();
    private readonly ComboBox source = new();
    private readonly ComboBox target = new();
    private readonly Label status = new();

    public Form1()
    {
        Text = "Relay — AI task handoff"; Width = 920; Height = 760; MinimumSize = new Size(760, 620);
        BackColor = Color.FromArgb(17, 20, 27); ForeColor = Color.FromArgb(235, 239, 246); Font = new Font("Segoe UI", 10);
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(28), ColumnCount = 1, RowCount = 0, AutoScroll = true };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); Controls.Add(root);
        root.Controls.Add(Title("RELAY   /   TASK CONTINUITY", 11, Color.FromArgb(180, 242, 120)));
        root.Controls.Add(Title("Keep the task moving.", 26, Color.White));
        root.Controls.Add(Title("When one free AI chat reaches its limit, continue in another using the provider’s official export or import options.", 11, Color.FromArgb(165, 172, 186)));
        root.Controls.Add(Title("This app does not sign in as you or read private chats automatically.", 10, Color.FromArgb(180, 242, 120)));
        root.Controls.Add(Title("1   TASK GOAL", 11, Color.FromArgb(180, 242, 120)));
        goal.Multiline = true; goal.Height = 68; goal.PlaceholderText = "What are you trying to accomplish?"; Style(goal); root.Controls.Add(goal);
        var row = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 72, FlowDirection = FlowDirection.LeftToRight };
        source.Items.AddRange(new object[] { "Claude", "ChatGPT", "Gemini", "Cursor", "Other" }); target.Items.AddRange(new object[] { "ChatGPT", "Claude", "Gemini", "Cursor", "Other" }); source.SelectedIndex = 0; target.SelectedIndex = 0;
        row.Controls.Add(Field("FROM", source)); row.Controls.Add(Field("CONTINUE IN", target)); root.Controls.Add(row);
        root.Controls.Add(Title("2   PREVIOUS CHAT OR EXPORTED HISTORY", 11, Color.FromArgb(180, 242, 120)));
        progress.Multiline = true; progress.Height = 250; progress.ScrollBars = ScrollBars.Vertical; progress.PlaceholderText = "Paste the conversation, an official export, or a progress note. It stays on this device."; Style(progress); root.Controls.Add(progress);
        var import = Button("Open exported chat…", false); import.Click += (_, _) => ImportChat(); root.Controls.Add(import);
        root.Controls.Add(Title("3   NEXT STEP", 11, Color.FromArgb(180, 242, 120)));
        next.Multiline = true; next.Height = 58; next.PlaceholderText = "What should the next agent do next?"; Style(next); root.Controls.Add(next);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48 };
        var copy = Button("Copy continuation prompt", true); copy.Click += (_, _) => CopyPrompt(); actions.Controls.Add(copy);
        var save = Button("Save handoff file…", false); save.Click += (_, _) => SavePrompt(); actions.Controls.Add(save); root.Controls.Add(actions);
        status.AutoSize = true; status.ForeColor = Color.FromArgb(180, 242, 120); root.Controls.Add(status);
        root.Controls.Add(Title("Limits are not automatically detectable across consumer chat accounts. This version prepares the handoff; provider import/export availability varies.", 9, Color.FromArgb(145, 153, 169)));
    }

    private static Label Title(string text, float size, Color color) => new() { Text = text, AutoSize = true, Font = new Font("Segoe UI", size, FontStyle.Regular), ForeColor = color, Padding = new Padding(0, 8, 0, 8) };
    private static void Style(TextBox b) { b.Dock = DockStyle.Top; b.BackColor = Color.FromArgb(27, 31, 40); b.ForeColor = Color.White; b.BorderStyle = BorderStyle.FixedSingle; b.Font = new Font("Segoe UI", 10); }
    private static Control Field(string label, ComboBox box) { var p = new Panel { Width = 240, Height = 64 }; p.Controls.Add(new Label { Text = label, ForeColor = Color.Silver, Dock = DockStyle.Top, Height = 22 }); box.Dock = DockStyle.Top; box.DropDownStyle = ComboBoxStyle.DropDownList; p.Controls.Add(box); return p; }
    private static Button Button(string text, bool primary) => new() { Text = text, AutoSize = true, Height = 38, FlatStyle = FlatStyle.Flat, BackColor = primary ? Color.FromArgb(180, 242, 120) : Color.FromArgb(43, 48, 60), ForeColor = primary ? Color.FromArgb(22, 28, 18) : Color.White, Margin = new Padding(0, 4, 12, 4), Padding = new Padding(12, 4, 12, 4) };
    private void ImportChat() { using var d = new OpenFileDialog { Title = "Choose an official chat export or text file", Filter = "Chat exports and text|*.json;*.txt;*.md;*.html|All files|*.*" }; if (d.ShowDialog() == DialogResult.OK) { progress.Text = File.ReadAllText(d.FileName); status.Text = "Loaded locally: " + Path.GetFileName(d.FileName); } }
    private string Prompt() => $"Continue my task from {source.Text} in {target.Text}.\r\n\r\nTASK GOAL\r\n{goal.Text}\r\n\r\nPREVIOUS CHAT / PROGRESS\r\n{progress.Text}\r\n\r\nNEXT STEP\r\n{next.Text}\r\n\r\nPlease read the prior context, preserve decisions already made, avoid repeating completed work, and continue with the next step. If anything needed is missing, ask me.";
    private void CopyPrompt() { if (string.IsNullOrWhiteSpace(goal.Text)) { status.Text = "Add the task goal first."; return; } Clipboard.SetText(Prompt()); status.Text = "Continuation prompt copied. Paste it in the other AI chat."; }
    private void SavePrompt() { if (string.IsNullOrWhiteSpace(goal.Text)) { status.Text = "Add the task goal first."; return; } using var d = new SaveFileDialog { FileName = "relay-handoff.txt", Filter = "Text file|*.txt" }; if (d.ShowDialog() == DialogResult.OK) { File.WriteAllText(d.FileName, Prompt()); status.Text = "Handoff saved on this device."; } }
}
