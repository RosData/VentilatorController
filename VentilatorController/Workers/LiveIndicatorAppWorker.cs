using Microsoft.Extensions.Hosting;
using nanoFramework.Networking;
using System;
using System.Device.Gpio;
using System.Threading;
using VentilatorController.Business.Configurations;
using VentilatorController.Business.Factories;
using VentilatorController.Business.Services;

namespace VentilatorController.Workers
{
    public class LiveIndicatorAppWorker : BackgroundService
    {
        private readonly IGpioControllerFactory gpioControllerFactory;        
        private readonly LiveIndicatorConfiguration liveIndicatorConfig;

        public LiveIndicatorAppWorker(IGpioControllerFactory gpioControllerFactory, IAppConfigurationService configurationService)
        {
            this.gpioControllerFactory = gpioControllerFactory;
            liveIndicatorConfig = configurationService.GetAppConfig().LiveIndicatorConfig;
        }
                
        private GpioPin ledPin;

        public override void StartAsync(CancellationToken cancellationToken)
        {            
            ledPin = gpioControllerFactory.GetGpioController().OpenPin(liveIndicatorConfig.Pin, PinMode.Output);
            ledPin.Write(PinValue.Low);

            // creates thread
            base.StartAsync(cancellationToken);
        }

        protected override void ExecuteAsync(CancellationToken stoppingToken)
        {            
            while (!stoppingToken.IsCancellationRequested)
            {

                ledPin.Toggle();
                Thread.Sleep(TimeSpan.FromMilliseconds(liveIndicatorConfig.BlinkDelay));
            }
        }

        public override void StopAsync(CancellationToken cancellationToken)
        {
            ledPin.Write(PinValue.Low);
            ledPin.Dispose();            
        }
    }
}
