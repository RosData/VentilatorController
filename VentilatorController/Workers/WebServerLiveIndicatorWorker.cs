using Microsoft.Extensions.Hosting;
using System;
using System.Device.Gpio;
using System.Threading;
using VentilatorController.Business.Configurations;
using VentilatorController.Business.Factories;

namespace VentilatorController.Workers
{
    public class WebServerLiveIndicatorWorker : BackgroundService
    {
        private readonly IGpioControllerFactory gpioControllerFactory;        
        private readonly WebServerLiveIndicatorGpioConfiguration liveIndicatorConfig;

        public WebServerLiveIndicatorWorker(
            IGpioControllerFactory gpioControllerFactory,
            WebServerLiveIndicatorGpioConfiguration liveIndicatorConfig)
        {
            this.gpioControllerFactory = gpioControllerFactory;
            this.liveIndicatorConfig = liveIndicatorConfig;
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
            // runs in a loop until the service is stopped
            // blink pattern: 2x short blink, 1x long pause, repeat
            while (!stoppingToken.IsCancellationRequested)
            {
                ledPin.Write(PinValue.High);
                Thread.Sleep(TimeSpan.FromMilliseconds(liveIndicatorConfig.LightDelay));
                ledPin.Write(PinValue.Low);

                Thread.Sleep(TimeSpan.FromMilliseconds(liveIndicatorConfig.BetweenLightDelay));

                ledPin.Write(PinValue.High);
                Thread.Sleep(TimeSpan.FromMilliseconds(liveIndicatorConfig.LightDelay));
                ledPin.Write(PinValue.Low);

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
