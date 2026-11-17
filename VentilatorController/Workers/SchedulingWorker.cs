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
        private readonly SchedulingWorkerConfiguration schedulingWorkerConfiguration;

        private bool isRunning = false;

        private GpioPin ledPin;

        public SchedulingWorker(
            ISchedulingService schedulingService, 
            IGpioControllerFactory gpioControllerFactory,
            SchedulingWorkerConfiguration schedulingWorkerConfiguration)
        {
            this.schedulingService = schedulingService;
            this.gpioControllerFactory = gpioControllerFactory;
            this.schedulingWorkerConfiguration = schedulingWorkerConfiguration;
        }
        public override void StartAsync(CancellationToken cancellationToken)
        {
            isRunning = true;
            ledPin = gpioControllerFactory.GetGpioController().OpenPin(schedulingWorkerConfiguration.Pin, PinMode.Output);
            ledPin.Write(PinValue.Low);
            // creates thread
            base.StartAsync(cancellationToken);
        }

        protected override void ExecuteAsync(CancellationToken stoppingToken)
        {
            // runs in a loop until the service is stopped
            while (!stoppingToken.IsCancellationRequested && isRunning)
            {
                schedulingService.Run();

                ledPin.Toggle();
                Thread.Sleep(schedulingWorkerConfiguration.ScanInterval);
            }
        }

        public override void StopAsync(CancellationToken cancellationToken)
        {
            isRunning = false;
            ledPin.Dispose();
            schedulingService.Stop();
        }
    }
}
