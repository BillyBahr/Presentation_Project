//namespace BigIronRail.Blazor.Services
//{
//    public class FtpMonitorService
//    {
//        private readonly ILogger<FtpMonitorService> _logger;

//        public FtpMonitorService(ILogger<FtpMonitorService> logger)
//        {
//            _logger = logger;
//        }

//        public async Task CheckFtpDirectoryAsync(CancellationToken token)
//        {

//            int ctr = 0;  // for testing 

//            while (!token.IsCancellationRequested)
//            {
//                ctr++;

//                if (ctr == 10)
//                    return;

//                _logger.LogInformation($"Checking FTP directory...{ctr}");

//                // Your FTP reading logic here
//                // using FluentFTP or FtpWebRequest

//                await Task.Delay(TimeSpan.FromSeconds(4), token);
//            }
//        }
//    }

//}
