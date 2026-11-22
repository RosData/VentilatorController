using Microsoft.Extensions.Hosting;
using System.Threading;
using VentilatorController.Business.Configurations;
using VentilatorController.Business.Services;

namespace VentilatorController.Workers
{
    public class SchedulingWorker : BackgroundService
    {
        private readonly ISchedulingService schedulingService;        
        private readonly IVentilatorRunner ventilatorRunner;
        private readonly SchedulingWorkerConfiguration schedulingWorkerConfiguration;
        private readonly SchedulingLiveIndicatorWorker liveIndicatorWorker;

        private bool isRunning = false;

        public SchedulingWorker(
            ISchedulingService schedulingService,            
            SchedulingWorkerConfiguration schedulingWorkerConfiguration,
            IVentilatorRunner ventilatorRunner,
            SchedulingLiveIndicatorWorker liveIndicatorWorker)
        {
            this.schedulingService = schedulingService;            
            this.schedulingWorkerConfiguration = schedulingWorkerConfiguration;
            this.ventilatorRunner = ventilatorRunner;
            this.liveIndicatorWorker = liveIndicatorWorker;
        }
        public override void StartAsync(CancellationToken cancellationToken)
        {
            isRunning = true;           

            //subscribe
            schedulingService.SchedulingEventOccurred += SchedulingService_SchedulingEventOccurred;

            //live incicator
            liveIndicatorWorker.StartAsync(cancellationToken);

            // creates thread
            base.StartAsync(cancellationToken);
        }        

        protected override void ExecuteAsync(CancellationToken stoppingToken)
        {
            // runs in a loop until the service is stopped
            while (!stoppingToken.IsCancellationRequested && isRunning)
            {
                schedulingService.AskScheduler();
                
                Thread.Sleep(schedulingWorkerConfiguration.ScanInterval);
            }
        }

        public override void StopAsync(CancellationToken cancellationToken)
        {
            isRunning = false;
            liveIndicatorWorker.StopAsync(cancellationToken);
            ventilatorRunner.Stop();
        }

        /// <summary>
        /// Scheduling service raises events, we decide what todo.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SchedulingService_SchedulingEventOccurred(object sender, Business.Domain.Scheduling.SchedulingEventArgs e)
        {
            switch (e.EventType)
            {
                case Business.Domain.Scheduling.SchedulingEventType.MainOff:
                    ventilatorRunner.Stop();
                    break;
                case Business.Domain.Scheduling.SchedulingEventType.IsToStart:
                    ventilatorRunner.Run();
                    break;
                case Business.Domain.Scheduling.SchedulingEventType.IsToStop:
                    ventilatorRunner.Stop();
                    break;
            }
        }
    }
}
