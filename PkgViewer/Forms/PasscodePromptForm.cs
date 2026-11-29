using System.Text;
using DarkUI.Controls;
using DarkUI.Forms;

namespace PkgViewer.Forms;

/// <summary>
/// Asks for a package passcode or lets the user continue without one. A debug passcode is exactly 32
/// printable ASCII characters; "no passcode / unknown retail key" opens metadata only.
/// </summary>
internal sealed class PasscodePromptForm : DarkForm
{
    private readonly DarkTextBox _input = new();
    private readonly DarkCheckBox _noPasscode = new();
    private readonly DarkCheckBox _show = new();
    private readonly DarkLabel _validation = new();
    private readonly DarkButton _ok = new();

    public PasscodePromptForm(string? initial = null)
    {
        AppIcon.Apply(this);
        Text = "Package passcode";
        FormBorderStyle = FormBorderStyle.Sizable;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(640, 270);
        MinimumSize = new Size(580, 300);

        var prompt = new DarkLabel
        {
            Text = "This package may be protected by a passcode. Enter the 32-character debug passcode to "
                 + "read its contents, or continue without one to see metadata only.",
            Location = new Point(16, 14),
            Size = new Size(608, 72),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };

        _input.Location = new Point(16, 92);
        _input.Size = new Size(552, 24);
        _input.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _input.MaxLength = 64;
        _input.UseSystemPasswordChar = true;
        if (!string.IsNullOrEmpty(initial)) _input.Text = initial;

        _show.Text = "Show";
        _show.Location = new Point(576, 94);
        _show.Size = new Size(56, 24);
        _show.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _show.CheckedChanged += (_, _) => _input.UseSystemPasswordChar = !_show.Checked;

        _noPasscode.Text = "Continue without a passcode (metadata only)";
        _noPasscode.Location = new Point(16, 128);
        _noPasscode.Size = new Size(320, 24);
        _noPasscode.CheckedChanged += (_, _) =>
        {
            _input.Enabled = !_noPasscode.Checked;
            _show.Enabled = !_noPasscode.Checked;
            UpdateValidation();
        };

        _validation.Location = new Point(16, 158);
        _validation.Size = new Size(608, 46);
        _validation.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _validation.ForeColor = Color.FromArgb(230, 160, 160);
        _validation.Text = string.Empty;

        _ok.Text = "OK";
        _ok.Location = new Point(448, 228);
        _ok.Size = new Size(80, 28);
        _ok.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        _ok.Click += OnOk;

        var cancel = new DarkButton { Text = "Cancel", Location = new Point(536, 228), Size = new Size(88, 28), Anchor = AnchorStyles.Bottom | AnchorStyles.Right };
        cancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        AcceptButton = _ok;
        CancelButton = cancel;
        _input.TextChanged += (_, _) => UpdateValidation();

        Controls.AddRange([prompt, _input, _show, _noPasscode, _validation, _ok, cancel]);
        UpdateValidation();
    }

    /// <summary>The entered passcode (not trimmed), or empty when "no passcode" is chosen.</summary>
    public string? Passcode => _noPasscode.Checked ? string.Empty : _input.Text;

    public bool IsNoPasscode => _noPasscode.Checked;

    private void UpdateValidation()
    {
        if (_noPasscode.Checked)
        {
            _validation.Text = string.Empty;
            _ok.Enabled = true;
            return;
        }

        string value = _input.Text;
        if (value.Length == 0)
        {
            _validation.Text = "Enter a passcode, or choose to continue without one.";
            _ok.Enabled = false;
            return;
        }

        bool valid = value.Length == 32 && Encoding.ASCII.GetByteCount(value) == 32 &&
                     value.All(character => character is >= (char)0x20 and <= (char)0x7E);
        _validation.Text = valid
            ? string.Empty
            : $"{value.Length} character(s); a passcode must be exactly 32 printable ASCII characters.";
        _ok.Enabled = valid;
    }

    private void OnOk(object? sender, EventArgs e)
    {
        if (_noPasscode.Checked)
        {
            DialogResult = DialogResult.OK;
            Close();
            return;
        }
        if (!_ok.Enabled)
        {
            DarkMessageBox.ShowWarning(
                "Enter a 32-character passcode, or choose to continue without one.", "PkgViewer");
            return;
        }
        DialogResult = DialogResult.OK;
        Close();
    }
}
