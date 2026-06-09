using BigIronRail.Blazor.Data.Repository;
using BigIronRail.Blazor.HelperClasses;

public class FtpServiceController
{
    private readonly FtpMonitorService _ftpMonitor;
    private readonly IRepository _repository;
    private readonly AppSettingsWriter _settingsWriter;
    private readonly ILogger<FtpServiceController> _logger;

    private CancellationTokenSource? _cts;
    private Task? _runningTask;

    public bool IsRunning => _runningTask is { IsCompleted: false };

    public FtpServiceController(FtpMonitorService ftpMonitor, IRepository repository, AppSettingsWriter settingsWriter, ILogger<FtpServiceController> logger)
    {
        _ftpMonitor = ftpMonitor;
        _repository = repository;
        _settingsWriter = settingsWriter;
        _logger = logger;
    }

    public async Task StartAsync()
    {
        if (IsRunning)
        {
            _logger.LogInformation("Monitor already running.");
            return;
        }

        await _settingsWriter.UpdateTimerStatusAsync("Started");
        await _repository.SetFTPStatus(true);

        _cts = new CancellationTokenSource();
        _runningTask = MonitorWrapper(_cts.Token);
    }

    public async Task StopAsync()
    {
        if (!IsRunning || _cts == null)
        {
            _logger.LogInformation("Monitor already stopped.");
            return;
        }

        _cts.Cancel();
        _cts.Dispose();
        _cts = null;

        await _settingsWriter.UpdateTimerStatusAsync("Stopped");
        await _repository.SetFTPStatus(false);

        try
        {
            await _runningTask!;
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("FTP monitor canceled.");
        }

        _runningTask = null;
    }

    private async Task MonitorWrapper(CancellationToken token)
    {
        try
        {
            await _ftpMonitor.CheckDirectoryAsync(token);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Monitor encountered an unhandled exception.");
        }
    }

    public async Task<bool> GetStatusAsync() => await _repository.GetFTPStatus();

    public Task<int> GetProcessedFileCountAsync() => Task.FromResult(_ftpMonitor.ProcessedFiles);
}
