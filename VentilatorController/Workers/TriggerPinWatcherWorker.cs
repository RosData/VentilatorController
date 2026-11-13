

using Microsoft.Extensions.Hosting;
using System;
using System.Threading;

namespace VentilatorController.Workers
{
    public class TriggerPinWatcherWorker : BackgroundService
    {
        public override void StartAsync(CancellationToken cancellationToken)
        {
            // creates thread
            base.StartAsync(cancellationToken);
        }

        protected override void ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
               // ledPin.Toggle();
               // Thread.Sleep(TimeSpan.FromMilliseconds(liveIndicatorConfig.BlinkDelay));
            }
        }
    }
}
