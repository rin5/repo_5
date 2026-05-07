using System.Threading.Channels;

namespace PersonalFinanceApp.Core;

public static class AppLogger
{
    private static readonly string LogDir = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "PersonalFinanceApp", "logs");

    private static string LogFile =>
        Path.Combine(LogDir, $"app_{DateTime.Today:yyyy-MM-dd}.log");

    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB
    private const int  KeepDays         = 7;

    private static readonly Channel<string> _channel =
        Channel.CreateBounded<string>(new BoundedChannelOptions(4096)
        {
            FullMode    = BoundedChannelFullMode.DropOldest,
            SingleReader = true,
            SingleWriter = false
        });

    static AppLogger()
    {
        var thread = new Thread(DrainLoop)
        {
            IsBackground = true,
            Name         = "AppLogger.Drain"
        };
        thread.Start();

        AppDomain.CurrentDomain.ProcessExit += (_, _) =>
        {
            _channel.Writer.TryComplete();
            thread.Join(millisecondsTimeout: 2_000);
        };
    }

    // ── Public API ─────────────────────────────────────────────────────

    public static void Info(string message)  => Enqueue("INFO",  message);
    public static void Warn(string message)  => Enqueue("WARN",  message);

    public static void Error(string message, Exception? ex = null)
        => Enqueue("ERROR", ex is null ? message : $"{message}\n{ex}");

    // ── Internal ────────────────────────────────────────────────────────

    private static void Enqueue(string level, string message)
    {
        var entry = $"[{DateTime.Now:HH:mm:ss.fff}] [{level}] {message}{Environment.NewLine}";
        _channel.Writer.TryWrite(entry);   
    }

    private static void DrainLoop()
    {
        var reader = _channel.Reader;
        try
        {
            Directory.CreateDirectory(LogDir);
        }
        catch { return; }

        while (true)
        {
            try
            {
                if (!reader.WaitToReadAsync().AsTask().GetAwaiter().GetResult())
                    break;

                while (reader.TryRead(out var entry))
                {
                    WriteEntry(entry);
                }
            }
            catch {  }
        }

        while (reader.TryRead(out var remaining))
            WriteEntry(remaining);
    }

    private static void WriteEntry(string entry)
    {
        try
        {
            var path = LogFile;

            if (File.Exists(path) && new FileInfo(path).Length >= MaxFileSizeBytes)
            {
                var rotated = Path.Combine(LogDir,
                    $"app_{DateTime.Today:yyyy-MM-dd}_{DateTime.Now:HHmmss}.log");
                File.Move(path, rotated);
            }

            File.AppendAllText(path, entry);
            PurgeOldLogs();
        }
        catch {  }
    }

    private static DateTime _lastPurge = DateTime.MinValue;

    private static void PurgeOldLogs()
    {
        if ((DateTime.Now - _lastPurge).TotalHours < 1) return;
        _lastPurge = DateTime.Now;

        try
        {
            var cutoff = DateTime.Today.AddDays(-KeepDays);
            foreach (var file in Directory.EnumerateFiles(LogDir, "app_*.log"))
            {
                if (File.GetCreationTime(file) < cutoff)
                    File.Delete(file);
            }
        }
        catch { }
    }
}
