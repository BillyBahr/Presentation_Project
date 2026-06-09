// FtpMonitorService.cs
using BigIronRail.Blazor.Data.Repository;
using BigIronRail.Blazor.HelperClasses;
 

public class FtpMonitorService
{
    private readonly ILogger<FtpMonitorService> _logger;
    private readonly IConfiguration _config;
    private readonly AppSettingsWriter _settingsWriter;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly string _directory = @"C:\\Temp\\Kleinschmidt";

    private bool _isRunning;
    public int ProcessedFiles { get; private set; }

    public FtpMonitorService(
        ILogger<FtpMonitorService> logger,
        IConfiguration config,
        AppSettingsWriter settingsWriter,
        IServiceScopeFactory scopeFactory)
    {
        _logger = logger;
        _config = config;
        _settingsWriter = settingsWriter;
        _scopeFactory = scopeFactory;
    }


    public async Task CheckDirectoryAsync(CancellationToken token)
    {
        if (_isRunning)
        {
            _logger.LogWarning("Monitor is already running. Skipping.");
            return;
        }

        _isRunning = true;
        try
        {
            const int defaultDelaySec = 5;
            const string defaultStatus = "Stopped";

            string? delaySetting = _config["Appsettings:TimerDelay"];
            string? status = _config["Appsettings:TimerStatus"];

            int delaySec = int.TryParse(delaySetting, out var parsedDelay) ? parsedDelay : defaultDelaySec;
            status ??= defaultStatus;

            while (!token.IsCancellationRequested && status == "Started")
            {
                try
                {
                    var files = Directory.GetFiles(_directory, "*.txt");

                    foreach (var file in files)
                    {
                        if (token.IsCancellationRequested) break;

                        // Extract companyId from first 5 characters of the file name
                        var fileName = Path.GetFileName(file);
                        int companyId = 0;
                        if (!string.IsNullOrWhiteSpace(fileName) && fileName.Length >= 5)
                        {
                            int.TryParse(fileName.Substring(0, 5), out companyId);
                        }

                        _logger.LogInformation($"Processing file: {file} with CompanyId: {companyId}");
                        await ProcessFileLazyAsync(file, companyId);
                        ProcessedFiles++;
                        File.Delete(file);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing files. Retrying in 10 seconds.");
                    await Task.Delay(TimeSpan.FromSeconds(10), token);
                }

                status = _config["Appsettings:TimerStatus"] ?? defaultStatus;
                await Task.Delay(TimeSpan.FromSeconds(delaySec), token);
            }

            _logger.LogInformation("FTP monitor exited loop.");
        }
        finally
        {
            _isRunning = false;
        }
    }

    private async Task ProcessFileLazyAsync(string file, int companyId)
    {
        if (companyId <= 0) return;

        using var scope = _scopeFactory.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IRepository>();

        int records = await repository.InsertTransactionFromFileAsync(file, companyId);

        if (records >= 0)
        {
            _logger.LogInformation($"Inserted {records} transaction(s) from file: {Path.GetFileName(file)}");
        }
        else
        {
            _logger.LogWarning($"Failed to process file: {Path.GetFileName(file)}");
        }
    }

}
