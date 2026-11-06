using Microsoft.Extensions.Hosting;
using nanoFramework.Networking;
using System;
using System.Device.Gpio;
using System.Threading;
using VentilatorController.Business.Factories;

namespace VentilatorController.Workers
{
    public class LiveIndicatorAppWorker : BackgroundService
    {
        private readonly IGpioControllerFactory gpioControllerFactory;

        public LiveIndicatorAppWorker(IGpioControllerFactory gpioControllerFactory)
        {
            this.gpioControllerFactory = gpioControllerFactory;
        }
                
        private GpioPin ledPin;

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

                ledPin.Toggle();
                Thread.Sleep(TimeSpan.FromMilliseconds(800));
            }
        }

        public override void StopAsync(CancellationToken cancellationToken)
        {
            ledPin.Write(PinValue.Low);
            ledPin.Dispose();            
        }
    }
}
