using DarkUI.Forms;
using PkgViewer.Forms;
using PkgViewer.Infrastructure;
using PkgViewer.Shell;

namespace PkgViewer;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        Application.ThreadException += (_, e) => HandleFatal("UI thread", e.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, e) => HandleFatal("AppDomain", e.ExceptionObject as Exception);
        TaskScheduler.UnobservedTaskException += (_, e) =>
        {
            Logger.Exception("Unobserved task", e.Exception);
            e.SetObserved();
        };

        try
        {
            Run(args);
        }
        catch (Exception ex)
        {
            HandleFatal("Startup", ex);
        }
    }

    private static void Run(string[] args)
    {
        if (args.Length > 0 && args[0] is "--register" or "--unregister" or "--uninstall")
        {
            try
            {
                if (args[0] == "--register")
                {
                    PackageShellIntegration.Install();
                    Logger.Info("File-type integration installed.");
                }
                else
                {
                    PackageShellIntegration.Uninstall();
                    Logger.Info("File-type integration removed.");
                }
            }
            catch (Exception ex)
            {
                Logger.Exception("Shell registration", ex);
                DarkMessageBox.ShowError(ex.Message, "PkgViewer");
            }
            return;
        }

        if (args.Length > 0 && args[0] is "--help" or "-h" or "/?")
        {
            DarkMessageBox.ShowInformation(
                "PkgViewer - quick viewer for PS4 and PS5 packages\n\n" +
                "Usage:\n  PkgViewer.exe <package file>\n  PkgViewer.exe --open <package file>\n" +
                "  PkgViewer.exe --register\n  PkgViewer.exe --unregister (or --uninstall)\n\n" +
                "Supported: .pkg (PS4 and PS5), .ffpfsc, .ffpkg, .exfat",
                "PkgViewer");
            return;
        }

        if (args.Length > 0 && args[0] == "--smoke")
        {
            // Headless construction check for the viewer form (no package is opened).
            try
            {
                using var form = new PackageViewerForm(Path.Combine(Path.GetTempPath(), "pkgviewer-smoke.pkg"));
                form.CreateControl();
                using var about = new AboutForm("1.2.0");
                about.CreateControl();
                using var update = new UpdateAvailableForm(
                    new UpdateCheck("9.9.9", "https://example.com", "### Fixes\n\n- Smoke test note."), "1.2.0");
                update.CreateControl();
                CheckMessageLayout("Extract 1 file(s) into:\nC:\\Users\\test\\OneDrive - Long Organization Name\\Desktop\n\nEach file is written under its package-relative folder.");
                CheckMessageLayout(string.Join("\n", Enumerable.Range(1, 50).Select(i => $"Long diagnostic message line {i}")));
                Logger.Info("Smoke: OK");
                Environment.ExitCode = 0;
            }
            catch (Exception ex)
            {
                Logger.Exception("Smoke", ex);
                Environment.ExitCode = 1;
            }
            return;
        }

        string? path = ResolvePackagePath(args);

        if (args.Length == 0)
        {
            // Bare launch: show how to make .pkg open with PkgViewer. Nothing here changes the
            // association; "Not now" continues to the picker.
            using var prompt = new IntegrationPromptForm();
            prompt.ShowDialog();
            if (!prompt.OpenFilePicker) return;
        }

        if (path is null)
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Open PS4/PS5 package",
                Filter = "Package files|*.pkg;*.ffpfsc;*.ffpkg;*.exfat|All files|*.*",
                CheckFileExists = true
            };
            if (dialog.ShowDialog() != DialogResult.OK) return;
            path = dialog.FileName;
        }

        if (!File.Exists(path))
        {
            DarkMessageBox.ShowError($"The file does not exist:\n\n{path}", "PkgViewer");
            return;
        }

        Logger.Info($"Opening '{path}'.");
        Application.Run(new PackageViewerForm(path));
    }

    private static void CheckMessageLayout(string message)
    {
        using var dialog = new DarkMessageBox(message, "Extract", DarkMessageBoxIcon.Warning, DarkDialogButton.YesNo);
        dialog.Show();
        Application.DoEvents();

        void Validate()
        {
            var footer = dialog.Controls.Find("pnlFooter", true).Single();
            var label = dialog.Controls.Find("lblText", true).Single();
            var content = label.Parent!;
            if (dialog.FormBorderStyle != FormBorderStyle.Sizable ||
                dialog.ClientSize.Width < Math.Round(420 * dialog.DeviceDpi / 96.0) ||
                content.Bottom > footer.Top)
                throw new InvalidOperationException("Message content overlaps the dialog footer.");
            var buttons = footer.Controls.Cast<Control>()
                .SelectMany(c => c.Controls.Count == 0 ? new[] { c } : c.Controls.Cast<Control>())
                .Where(c => c.Visible).ToArray();
            if (!buttons.Any(c => c.Text == "Yes") || !buttons.Any(c => c.Text == "No") ||
                !buttons.Any(c => c.Text == "Copy"))
                throw new InvalidOperationException("The confirmation buttons are not all visible.");
            var rectangles = buttons.Select(c => dialog.RectangleToClient(c.RectangleToScreen(c.ClientRectangle))).ToArray();
            for (int i = 0; i < rectangles.Length; i++)
            {
                if (!footer.Bounds.Contains(rectangles[i]))
                    throw new InvalidOperationException("A confirmation button is outside the footer.");
                for (int j = i + 1; j < rectangles.Length; j++)
                    if (rectangles[i].IntersectsWith(rectangles[j]))
                        throw new InvalidOperationException("Confirmation buttons overlap.");
            }
        }

        Validate();
        dialog.Size = dialog.MinimumSize;
        Application.DoEvents();
        Validate();
        dialog.Close();
    }

    private static string? ResolvePackagePath(string[] args)
    {
        if (args.Length >= 2 && args[0] is "--open" or "-o") return args[1];
        if (args.Length >= 1 && !args[0].StartsWith('-')) return args[0];
        return null;
    }

    private static void HandleFatal(string context, Exception? exception)
    {
        Logger.Exception(context, exception ?? new Exception("Unknown error"));
        try
        {
            DarkMessageBox.ShowError(
                (exception?.Message ?? "An unknown error occurred.") +
                $"\n\nA log was written to:\n{Logger.LogPath}",
                "PkgViewer error");
        }
        catch (Exception)
        {
            // Nothing more can be done while handling a fatal error.
        }
    }
}
