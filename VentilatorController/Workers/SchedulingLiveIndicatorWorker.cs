using Microsoft.Extensions.Hosting;
using System;
using System.Device.Gpio;
using System.Text;
using System.Threading;
using VentilatorController.Business.Configurations;
using VentilatorController.Business.Factories;

namespace VentilatorController.Workers
{
    public class SchedulingLiveIndicatorWorker : BackgroundService
    {
        private GpioPin ledPin;

        public SchedulingLiveIndicatorWorker(IGpioControllerFactory gpioControllerFactory, SchedulingWorkerConfiguration schedulingWorkerConfiguration)
        {
            this.gpioControllerFactory = gpioControllerFactory;
            this.schedulingWorkerConfiguration = schedulingWorkerConfiguration;
        }

        private readonly IGpioControllerFactory gpioControllerFactory;
        private readonly SchedulingWorkerConfiguration schedulingWorkerConfiguration;

        public override void StartAsync(CancellationToken cancellationToken)
        {
            ledPin = gpioControllerFactory.GetGpioController().OpenPin(schedulingWorkerConfiguration.Pin, PinMode.Output);
            ledPin.Write(PinValue.Low);

            // creates thread
            base.StartAsync(cancellationToken);
        }

        protected override void ExecuteAsync(CancellationToken stoppingToken)
        {
            // runs in a loop until the service is stopped
            // blink pattern: 2x short blink, 1x long pause, repeat
            while (!stoppingToken.IsCancellationRequested)
            {
                ledPin.Toggle();
                Thread.Sleep(schedulingWorkerConfiguration.ScanInterval);
            }
        }

        public override void StopAsync(CancellationToken cancellationToken)
        {
            ledPin.Write(PinValue.Low);
            ledPin.Dispose();
        }
    }
}
