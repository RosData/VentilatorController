using Microsoft.Extensions.Hosting;
using System.Device.Gpio;
using System.Threading;
using VentilatorController.Business.Configurations;
using VentilatorController.Business.Factories;
using VentilatorController.Business.Services;

namespace VentilatorController.Workers
{
    public class SchedulingWorker : BackgroundService
    {
        private readonly ISchedulingService schedulingService;
        private readonly IGpioControllerFactory gpioControllerFactory;
        private readonly IVentilatorRunner ventilatorRunner;
        private readonly SchedulingWorkerConfiguration schedulingWorkerConfiguration;

        private bool isRunning = false;

        private GpioPin ledPin;

        public SchedulingWorker(
            ISchedulingService schedulingService,
            IGpioControllerFactory gpioControllerFactory,
            SchedulingWorkerConfiguration schedulingWorkerConfiguration,
            IVentilatorRunner ventilatorRunner)
        {
            this.schedulingService = schedulingService;
            this.gpioControllerFactory = gpioControllerFactory;
            this.schedulingWorkerConfiguration = schedulingWorkerConfiguration;
            this.ventilatorRunner = ventilatorRunner;
        }
        public override void StartAsync(CancellationToken cancellationToken)
        {
            isRunning = true;
            ledPin = gpioControllerFactory.GetGpioController().OpenPin(schedulingWorkerConfiguration.Pin, PinMode.Output);
            ledPin.Write(PinValue.Low);

            //subscribe
            schedulingService.SchedulingEventOccurred += SchedulingService_SchedulingEventOccurred;

            // creates thread
            base.StartAsync(cancellationToken);
        }        

        protected override void ExecuteAsync(CancellationToken stoppingToken)
        {
            // runs in a loop until the service is stopped
            while (!stoppingToken.IsCancellationRequested && isRunning)
            {
                schedulingService.AskScheduler();

                ledPin.Toggle();
                Thread.Sleep(schedulingWorkerConfiguration.ScanInterval);
            }
        }

        public override void StopAsync(CancellationToken cancellationToken)
        {
            isRunning = false;
            ledPin.Dispose();            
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
