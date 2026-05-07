using PersonalFinanceApp.Core;

namespace PersonalFinanceApp.Services;

public sealed class RecurringScheduler : IDisposable
{
    public event Action<int, IReadOnlyList<string>, bool>? DueTransactionsProcessed;

    private readonly RecurringService        _svc;
    private readonly SynchronizationContext? _syncCtx;
    private System.Threading.Timer?          _timer;

    private DateTime       _lastProcessedDate = DateTime.MinValue;
    private readonly object _dateLock         = new();

    public RecurringScheduler()
    {
        _svc     = new RecurringService();
        _syncCtx = SynchronizationContext.Current; // captured on UI thread
    }

    // ── Public API ─────────────────────────────────────────────────────

    public async Task RunNowAsync()
    {
        if (!TryClaimToday()) return;
        await ExecuteAsync(isBackground: false);
    }

    public void Start() => ScheduleNext();

    public void Dispose()
    {
        _timer?.Dispose();
        _timer = null;
    }

    // ── Core logic ─────────────────────────────────────────────────────

    private bool TryClaimToday()
    {
        lock (_dateLock)
        {
            if (_lastProcessedDate.Date == DateTime.Today) return false;
            _lastProcessedDate = DateTime.Today;
            return true;
        }
    }

    private async Task ExecuteAsync(bool isBackground)
    {
        AppLogger.Info($"RecurringScheduler: processing due transactions (background={isBackground})");
        var (created, errors) = await _svc.ProcessDueAsync();
        AppLogger.Info($"RecurringScheduler: created={created}, errors={errors.Count}");

        foreach (var err in errors)
            AppLogger.Warn($"RecurringScheduler: {err}");

        if (created > 0 || errors.Count > 0)
            RaiseOnUiThread(created, errors, isBackground);
    }

    private void RaiseOnUiThread(int created, List<string> errors, bool isBackground)
    {
        var snapshot = (IReadOnlyList<string>)errors.AsReadOnly();

        if (_syncCtx is not null)
            _syncCtx.Post(_ => DueTransactionsProcessed?.Invoke(created, snapshot, isBackground), null);
        else
            DueTransactionsProcessed?.Invoke(created, snapshot, isBackground); // fallback
    }

    // ── Timer management ───────────────────────────────────────────────

    private void ScheduleNext()
    {
        var nextRun = DateTime.Today.AddDays(1).AddMinutes(1);
        var delay   = nextRun - DateTime.Now;

        // Guard against sub-zero delay (clock edge case)
        if (delay <= TimeSpan.Zero)
            delay = TimeSpan.FromMinutes(2);

        _timer?.Dispose();
        _timer = new System.Threading.Timer(
            OnTimerFired, null, delay, Timeout.InfiniteTimeSpan);

        AppLogger.Info($"RecurringScheduler: next daily run at {nextRun:HH:mm dd/MM/yyyy}");
    }

    private async void OnTimerFired(object? _)
    {
        try
        {
            if (TryClaimToday())
                await ExecuteAsync(isBackground: true);
        }
        catch (Exception ex)
        {
            AppLogger.Error("RecurringScheduler: background run error", ex);
        }
        finally
        {
            // Always re-arm for the next day, even if this run failed.
            ScheduleNext();
        }
    }
}
