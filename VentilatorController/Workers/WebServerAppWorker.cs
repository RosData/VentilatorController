using Microsoft.Extensions.Hosting;
using System;
using System.Device.Gpio;
using System.Text;
using System.Threading;
using VentilatorController.Business.Services;
using VentilatorController.Web;

namespace VentilatorController.Workers
{
    public class WebServerAppWorker : BackgroundService
    {
        private VentilatorWebServer ventilatorWebServer;
        private LiveIndicatorAppWorker indicatorAppWorker;

        private readonly IAppConfigurationService appConfigurationService;

        public WebServerAppWorker(IAppConfigurationService appConfigurationService)
        {
            this.appConfigurationService = appConfigurationService;
        }

        public override void StartAsync(CancellationToken cancellationToken)
        {
            ventilatorWebServer = new VentilatorWebServer(appConfigurationService);
            indicatorAppWorker = new LiveIndicatorAppWorker();

            // creates thread
            base.StartAsync(cancellationToken);
        }

        protected override void ExecuteAsync(CancellationToken stoppingToken)
        {
            ventilatorWebServer.Start();
            // start blinking to indicate web live
            indicatorAppWorker.StartAsync(stoppingToken);
        }

        public override void StopAsync(CancellationToken cancellationToken)
        {
            ventilatorWebServer.Stop();
            ventilatorWebServer.Dispose();
            indicatorAppWorker.StopAsync(cancellationToken);
        }
    }
}
