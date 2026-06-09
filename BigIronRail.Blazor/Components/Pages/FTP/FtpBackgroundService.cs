public class FtpBackgroundService : BackgroundService
{
    private readonly ILogger<FtpBackgroundService> _logger;
    private readonly FtpMonitorService _monitor;

    private CancellationTokenSource? _cts;
    private Task? _runningTask;

    public bool IsRunning => _runningTask is { IsCompleted: false };

    public FtpBackgroundService(FtpMonitorService monitor, ILogger<FtpBackgroundService> logger)
    {
        _monitor = monitor;
        _logger = logger;
    }

    // 🧘 Passive loop — not used to start anything on its own
    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("FtpBackgroundService is running passively.");
        return Task.CompletedTask;
    }

    public void StartMonitoring()
    {
        if (IsRunning)
        {
            _logger.LogInformation("Monitor already running.");
            return;
        }

        _cts = new CancellationTokenSource();
        _runningTask = _monitor.CheckDirectoryAsync(_cts.Token);
        _logger.LogInformation("Monitoring started by admin.");
    }

    public async Task StopMonitoringAsync()
    {
        if (!IsRunning || _cts == null)
        {
            _logger.LogInformation("Monitor already stopped.");
            return;
        }

        _cts.Cancel();
        try { await _runningTask!; } catch (OperationCanceledException) { }

        _cts.Dispose();
        _cts = null;
        _runningTask = null;

        _logger.LogInformation("Monitoring stopped by admin.");
    }

    public bool GetStatus() => IsRunning;
}
