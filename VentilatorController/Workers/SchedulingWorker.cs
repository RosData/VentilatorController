using Microsoft.Extensions.Hosting;
using System.Threading;
using VentilatorController.Business.Services;
using VentilatorController.Business.Utils;

namespace VentilatorController.Workers
{
    public class SchedulingWorker : BackgroundService
    {
        private readonly ISchedulingService schedulingService;
        public SchedulingWorker(ISchedulingService schedulingService)
        {
            this.schedulingService = schedulingService;
        }
        public override void StartAsync(CancellationToken cancellationToken)
        {
            // creates thread
            base.StartAsync(cancellationToken);
        }
        protected override void ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                schedulingService.Run();
                Thread.Sleep(1000);
            }
        }

        public override void StopAsync(CancellationToken cancellationToken)
        {
            schedulingService.Stop();
        }
    }
}
