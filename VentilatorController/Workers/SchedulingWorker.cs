using Microsoft.Extensions.Hosting;
using System.Device.Gpio;
using System.Threading;
using VentilatorController.Business.Factories;
using VentilatorController.Business.Services;

namespace VentilatorController.Workers
{
    public class SchedulingWorker : BackgroundService
    {
        private readonly ISchedulingService schedulingService;
        private readonly IGpioControllerFactory gpioControllerFactory;

        private GpioPin ledPin;

        public SchedulingWorker(ISchedulingService schedulingService, IGpioControllerFactory gpioControllerFactory)
        {
            this.schedulingService = schedulingService;
            this.gpioControllerFactory = gpioControllerFactory;
        }
        public override void StartAsync(CancellationToken cancellationToken)
        {
            ledPin = gpioControllerFactory.GetGpioController().OpenPin(13, PinMode.Output);
            ledPin.Write(PinValue.Low);
            // creates thread
            base.StartAsync(cancellationToken);
        }
        protected override void ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                schedulingService.Run();

                ledPin.Toggle();
                Thread.Sleep(1000);
            }
        }

        public override void StopAsync(CancellationToken cancellationToken)
        {
            ledPin.Dispose();
            schedulingService.Stop();
        }
    }
}
