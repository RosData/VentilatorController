using Microsoft.Extensions.Hosting;
using System;
using System.Threading;
using VentilatorController.Business.Services;

namespace VentilatorController.Workers
{
    public class AppWorker : BackgroundService
    {       
        private readonly IVentilatorRunner ventilatorRunner;

        public AppWorker(IVentilatorRunner ventilatorRunner)
        {            
            this.ventilatorRunner = ventilatorRunner;
        }

        public override void StartAsync(CancellationToken cancellationToken)
        {
            //s_GpioController = new GpioController();

            //ledPin = s_GpioController.OpenPin(12, PinMode.Output);
            //ledPin.Write(PinValue.Low);

            // creates thread
            base.StartAsync(cancellationToken);            
        }

        protected override void ExecuteAsync(CancellationToken stoppingToken)
        {
            while (true)
            {
                ventilatorRunner.RunWhenScheduled();

                Thread.Sleep(TimeSpan.FromSeconds(10));

                //var now = timeService.GetNetworkLocalTime();                

                //DateTime startTime = new DateTime(now.Year, now.Month, now.Day, 
                //    this.scheduleConfig.RunFrom.Hour, 
                //    this.scheduleConfig.RunFrom.Minute, 0);
                //DateTime endTime = new DateTime(now.Year, now.Month, now.Day,
                //    this.scheduleConfig.RunTo.Hour,
                //    this.scheduleConfig.RunTo.Minute, 0);

                
                //if (now >= startTime && now <= endTime)
                //{
                //    ledPin.Write(PinValue.High);
                //    Thread.Sleep(scheduleConfig.RunningTime);

                //    ledPin.Write(PinValue.Low);

                //    //do dalsiho intervalu
                //    Thread.Sleep(scheduleConfig.WaitingTime);
                //}
                //else
                //{
                //    Thread.Sleep(TimeSpan.FromMinutes(1));
                //}                
            }
        }

        public override void StopAsync(CancellationToken cancellationToken)
        {            
            ventilatorRunner.CleanUp();
        }
    }
}
