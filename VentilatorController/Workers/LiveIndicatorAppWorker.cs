using Microsoft.Extensions.Hosting;
using System;
using System.Device.Gpio;
using System.Text;
using System.Threading;

namespace VentilatorController.Workers
{
    public class LiveIndicatorAppWorker : BackgroundService
    {
        private GpioController s_GpioController;
        private GpioPin ledPin;

        public override void StartAsync(CancellationToken cancellationToken)
        {
            s_GpioController = new GpioController();

            ledPin = s_GpioController.OpenPin(13, PinMode.Output);
            ledPin.Write(PinValue.Low);

            // creates thread
            base.StartAsync(cancellationToken);
        }

        protected override void ExecuteAsync(CancellationToken stoppingToken)
        {            
            while (!stoppingToken.IsCancellationRequested)
            {

                ledPin.Toggle();
                Thread.Sleep(TimeSpan.FromMilliseconds(800));
            }
        }

        public override void StopAsync(CancellationToken cancellationToken)
        {
            ledPin.Write(PinValue.Low);
            ledPin.Dispose();
            s_GpioController.Dispose();
        }
    }
}
