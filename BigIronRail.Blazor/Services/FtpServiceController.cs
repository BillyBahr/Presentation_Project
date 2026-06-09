//using System.Threading;
//using System.Threading.Tasks;
//using BigIronRail.Blazor.Data.Repository;

//namespace BigIronRail.Blazor.Services
//{
//    public class FtpServiceController
//    {
//        private readonly FtpMonitorService _ftpMonitor;
//        private readonly IRepository _repository;
//        private CancellationTokenSource? _cts;
//        private Task? _runningTask;

//        private readonly ILogger<FtpServiceController> _logger;
//        public bool IsRunning => _runningTask != null && !_runningTask.IsCompleted;

//        public FtpServiceController(FtpMonitorService ftpMonitor, IRepository repository, ILogger<FtpServiceController> logger)
//        {
//            _ftpMonitor = ftpMonitor;
//            _repository = repository;
//            _logger = logger;
//        }

//        public async Task StartAsync()
//        {
//            if (IsRunning) return;

//            _logger.LogInformation("Starting  FTP ...");

//            _cts = new CancellationTokenSource();
//            _runningTask = _ftpMonitor.CheckFtpDirectoryAsync(_cts.Token);

//            await _repository.SetFTPStatus(true);
//        }

//        public async Task StopAsync()
//        {
//            if (_cts != null)
//            {
//                _logger.LogInformation("Stopping  FTP ...");

//                _cts.Cancel();
//                _cts.Dispose();
//                _cts = null;

//                await _repository.SetFTPStatus(false);
//            }
//        }

//        public async Task<bool> GetStatusAsync()
//        {
//            return await _repository.GetFTPStatus();
//        }
//    }
//}
