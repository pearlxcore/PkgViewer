using DarkUI.Controls;
using DarkUI.Forms;
using PkgViewer.Core.Models;

namespace PkgViewer.Forms;

internal sealed class FileHashForm : DarkForm
{
    private readonly CancellationTokenSource _cancellation = new();
    private readonly DarkLabel _status = new() { Dock = DockStyle.Fill, Text = "Preparing..." };
    private readonly ProgressBar _progress = new() { Dock = DockStyle.Fill, Maximum = 100 };
    private readonly DarkTextBox _digest = new() { Dock = DockStyle.Fill, ReadOnly = true };
    private readonly DarkButton _copy = new() { Text = "Copy SHA-256", AutoSize = true, Enabled = false };
    private readonly DarkButton _close = new() { Text = "Cancel", AutoSize = true };
    private bool _running;
    private bool _closeRequested;

    public FileHashForm(string path, long size, Func<Stream> openFile)
    {
        AppIcon.Apply(this);
        Text = "Calculate SHA-256";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(680, 245);
        MinimumSize = new Size(510, 240);

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(16), ColumnCount = 1, RowCount = 5 };
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 25));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        layout.Controls.Add(new DarkLabel
        {
            Dock = DockStyle.Fill,
            Text = $"{path}\n{size:N0} bytes\nSHA-256 of the readable file contents (no extraction)."
        }, 0, 0);
        layout.Controls.Add(_status, 0, 1);
        layout.Controls.Add(_progress, 0, 2);
        layout.Controls.Add(_digest, 0, 3);
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false };
        buttons.Controls.Add(_close);
        buttons.Controls.Add(_copy);
        layout.Controls.Add(buttons, 0, 4);
        Controls.Add(layout);

        _copy.Click += (_, _) =>
        {
            try { Clipboard.SetText(_digest.Text); _status.Text = "SHA-256 copied."; }
            catch (System.Runtime.InteropServices.ExternalException) { _status.Text = "Clipboard unavailable; select the hash to copy it."; }
        };
        _close.Click += (_, _) => Close();
        CancelButton = _close;
        Shown += async (_, _) => await CalculateAsync(size, openFile);
        FormClosing += (_, e) =>
        {
            if (!_running) return;
            e.Cancel = true;
            _closeRequested = true;
            _close.Enabled = false;
            _status.Text = "Cancelling...";
            _cancellation.Cancel();
        };
        Disposed += (_, _) => _cancellation.Dispose();
    }

    private async Task CalculateAsync(long size, Func<Stream> openFile)
    {
        _running = true;
        CancellationToken token = _cancellation.Token;
        var progress = new Progress<long>(bytes =>
        {
            if (!_running || _closeRequested || IsDisposed) return;
            _progress.Value = size == 0 ? 100 : (int)Math.Clamp(100.0 * bytes / size, 0, 100);
            _status.Text = $"Read {bytes:N0} of {size:N0} bytes";
        });
        try
        {
            _digest.Text = await Task.Run(() =>
            {
                token.ThrowIfCancellationRequested();
                using Stream input = openFile();
                return FileContentHash.ComputeSha256(input, size, token, progress);
            }, token);
            _progress.Value = 100;
            _status.Text = "SHA-256 complete.";
            _copy.Enabled = true;
        }
        catch (OperationCanceledException) { _status.Text = "Cancelled."; }
        catch (Exception ex)
        {
            _status.Text = "Could not calculate SHA-256.";
            if (!_closeRequested) DarkMessageBox.ShowError(ex.Message, Text);
        }
        finally
        {
            _running = false;
            _close.Text = "Close";
            _close.Enabled = true;
            if (_closeRequested) Close();
        }
    }
}
