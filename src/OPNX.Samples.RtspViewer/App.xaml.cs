using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using System.Windows;

namespace OPNX.Samples.RtspViewer;

public partial class App : Application
{
    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        string destination = Path.Combine(AppContext.BaseDirectory, "FFMpeg", "Lib", "x64");
        string downloadUrl = "";
        try
        {
            using var manifest = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Build", "ffmpeg-runtime.json")));
            var runtime = manifest.RootElement;
            downloadUrl = runtime.GetProperty("url").GetString()!;
            var files = runtime.GetProperty("files").EnumerateObject().ToArray();
            if (files.Any(file => !File.Exists(Path.Combine(destination, file.Name))))
            {
                if (MessageBox.Show("FFmpeg is required to play RTSP video. Download the verified Windows x64 runtime from its publisher now?\n\nChoose No if you need offline setup instructions.", "RtspViewer · FFmpeg", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                {
                    ShowManualSetup(downloadUrl, destination);
                    Shutdown();
                    return;
                }

                await Task.Run(async () =>
                {
                    using var client = new HttpClient { Timeout = TimeSpan.FromMinutes(3) };
                    using var archive = new MemoryStream(await client.GetByteArrayAsync(downloadUrl).ConfigureAwait(false), writable: false);
                    if (!Convert.ToHexString(SHA256.HashData(archive)).Equals(runtime.GetProperty("archiveSha256").GetString(), StringComparison.OrdinalIgnoreCase))
                        throw new InvalidDataException("Archive SHA-256 verification failed.");

                    archive.Position = 0;
                    using var zip = new ZipArchive(archive);
                    string prefix = runtime.GetProperty("archiveRoot").GetString() + "/bin/";
                    Directory.CreateDirectory(destination);
                    foreach (var file in files)
                    {
                        var entry = zip.GetEntry(prefix + file.Name) ?? throw new InvalidDataException($"Missing {file.Name} in FFmpeg archive.");
                        string target = Path.Combine(destination, file.Name);
                        string temporary = target + "." + Guid.NewGuid().ToString("N") + ".tmp";
                        try
                        {
                            entry.ExtractToFile(temporary);
                            using (var stream = File.OpenRead(temporary))
                                if (!Convert.ToHexString(SHA256.HashData(stream)).Equals(file.Value.GetString(), StringComparison.OrdinalIgnoreCase))
                                    throw new InvalidDataException($"SHA-256 verification failed for {file.Name}.");

                            File.Move(temporary, target, overwrite: true);
                        }
                        finally
                        {
                            File.Delete(temporary);
                        }
                    }
                });
            }
        }
        catch (Exception error)
        {
            ShowManualSetup(downloadUrl, destination, error.Message);
            Shutdown(1);
            return;
        }

        SampleTheme.Apply("OPNX.V Dark", "Blue");
        MainWindow = new MainWindow();
        MainWindow.Show();
    }

    private static void ShowManualSetup(string downloadUrl, string destination, string? error = null)
    {
        string message = "FFmpeg setup is required. Download the pinned archive on a connected PC and verify its SHA-256 using Build/ffmpeg-runtime.json. Copy the seven listed DLLs from the archive's bin folder to the path below, then reopen RtspViewer.\n\n"
            + downloadUrl + "\n\n" + destination;
        if (error is not null)
            message = "FFmpeg setup failed.\n" + error + "\n\n" + message;

        MessageBox.Show(message, "RtspViewer · FFmpeg", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
