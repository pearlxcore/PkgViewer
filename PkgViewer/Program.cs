using DarkUI.Forms;
using PkgViewer.Core.Models;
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
                using var hashDialog = new FileHashForm("smoke.txt", 3, () => new MemoryStream("abc"u8.ToArray()));
                hashDialog.CreateControl();
                SmokeFileHash();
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

    private static string? ResolvePackagePath(string[] args)
    {
        if (args.Length >= 2 && args[0] is "--open" or "-o") return args[1];
        if (args.Length >= 1 && !args[0].StartsWith('-')) return args[0];
        return null;
    }

    private static void SmokeFileHash()
    {
        static void Check(byte[] data, string expected)
        {
            using var input = new MemoryStream(data);
            string result = FileContentHash.ComputeSha256(input, data.LongLength, CancellationToken.None);
            if (!string.Equals(result, expected, StringComparison.Ordinal))
                throw new InvalidOperationException("File hash smoke test did not match the expected SHA-256.");
        }

        Check([], "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855");
        Check("abc"u8.ToArray(), "ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad");
        byte[] multiChunk = new byte[3 * 1024 * 1024 + 17];
        new Random(42).NextBytes(multiChunk);
        Check(multiChunk, Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(multiChunk)).ToLowerInvariant());

        using var truncated = new MemoryStream("abc"u8.ToArray());
        try
        {
            FileContentHash.ComputeSha256(truncated, 4, CancellationToken.None);
            throw new InvalidOperationException("A truncated stream was incorrectly accepted.");
        }
        catch (IOException) { }

        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();
        using var inputCancelled = new MemoryStream();
        try
        {
            FileContentHash.ComputeSha256(inputCancelled, 0, cancelled.Token);
            throw new InvalidOperationException("A cancelled hash operation was incorrectly accepted.");
        }
        catch (OperationCanceledException) { }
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
