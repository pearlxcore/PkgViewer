using DarkUI.Controls;
using DarkUI.Forms;

namespace PkgViewer.Forms;

internal enum ExtractionConflictChoice
{
    Replace,
    Skip,
    KeepBoth,
    Cancel
}

/// <summary>
/// Asks how to handle a destination that already exists during extraction. Offers an "apply to all"
/// option so a large selection only prompts once.
/// </summary>
internal sealed class ExtractionConflictForm : DarkForm
{
    private readonly DarkCheckBox _applyToAll = new();

    public ExtractionConflictForm(string destinationName, bool allowApplyToAll)
    {
        AppIcon.Apply(this);
        Text = "File already exists";
        FormBorderStyle = FormBorderStyle.Sizable;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = true;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(680, 280);
        MinimumSize = new Size(590, 270);

        var message = new DarkTextBox
        {
            Text = $"The destination already contains:\n\n{destinationName}\n\nHow should it be handled?",
            Location = new Point(16, 16),
            Size = new Size(648, 174),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            Multiline = true,
            ReadOnly = true,
            WordWrap = true,
            ScrollBars = ScrollBars.Vertical
        };

        _applyToAll.Text = "Apply to all remaining conflicts";
        _applyToAll.Location = new Point(16, 202);
        _applyToAll.Size = new Size(300, 24);
        _applyToAll.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        _applyToAll.Visible = allowApplyToAll;

        var replace = new DarkButton { Text = "Replace", Location = new Point(16, 238), Size = new Size(110, 30), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
        var skip = new DarkButton { Text = "Skip", Location = new Point(134, 238), Size = new Size(110, 30), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
        var keepBoth = new DarkButton { Text = "Keep both", Location = new Point(252, 238), Size = new Size(110, 30), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
        var cancel = new DarkButton { Text = "Cancel", Location = new Point(554, 238), Size = new Size(110, 30), Anchor = AnchorStyles.Bottom | AnchorStyles.Right };

        replace.Click += (_, _) => Finish(ExtractionConflictChoice.Replace);
        skip.Click += (_, _) => Finish(ExtractionConflictChoice.Skip);
        keepBoth.Click += (_, _) => Finish(ExtractionConflictChoice.KeepBoth);
        cancel.Click += (_, _) => Finish(ExtractionConflictChoice.Cancel);

        AcceptButton = replace;
        CancelButton = cancel;
        Controls.AddRange([message, _applyToAll, replace, skip, keepBoth, cancel]);
    }

    public ExtractionConflictChoice Choice { get; private set; } = ExtractionConflictChoice.Cancel;

    public bool ApplyToAll => _applyToAll.Checked;

    private void Finish(ExtractionConflictChoice choice)
    {
        Choice = choice;
        DialogResult = choice == ExtractionConflictChoice.Cancel ? DialogResult.Cancel : DialogResult.OK;
        Close();
    }
}
