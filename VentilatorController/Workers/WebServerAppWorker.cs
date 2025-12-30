using Microsoft.Extensions.Hosting;
using System;
using System.Device.Gpio;
using System.Text;
using System.Threading;
using VentilatorController.Web;

namespace VentilatorController.Workers
{
    public class WebServerAppWorker : BackgroundService
    {
        private VentilatorWebServer ventilatorWebServer;

        public override void StartAsync(CancellationToken cancellationToken)
        {
            ventilatorWebServer = new VentilatorWebServer();
            // creates thread
            base.StartAsync(cancellationToken);
        }

        protected override void ExecuteAsync(CancellationToken stoppingToken)
        {
            ventilatorWebServer.Start();
        }

        public override void StopAsync(CancellationToken cancellationToken)
        {
            ventilatorWebServer.Stop();
            ventilatorWebServer.Dispose();
        }
    }
}
