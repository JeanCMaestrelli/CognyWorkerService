using System;
using System.Timers;
using CognyWorkerService.Services.Jobs;
using CognyWorkerService.Services.Schedulers;
using NCrontab;

namespace CognyWorkerServiceService
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly QultureScheduler _QultureScheduler;
        private readonly LearningScheduler _LearningScheduler;


        public Worker(ILogger<Worker> logger, QultureScheduler QultureScheduler, LearningScheduler LearningScheduler)
        {
            _logger = logger;
            _QultureScheduler = QultureScheduler;
            _LearningScheduler = LearningScheduler;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("\n****** Cogny Worker running at: {time} ******\n", DateTimeOffset.Now.ToString("dd/MM/yyyy HH:mm"));

            while (!stoppingToken.IsCancellationRequested)
            { 
                _logger.LogInformation("Rodando: {time}", DateTimeOffset.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                //_QultureScheduler.Scheduler();
                _LearningScheduler.Scheduler();
                await Task.Delay(1000, stoppingToken);
            }
        }
    }
}
