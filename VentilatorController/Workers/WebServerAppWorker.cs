using Microsoft.Extensions.Hosting;
using System.Threading;
using VentilatorController.Business.Factories;
using VentilatorController.Business.Services;
using VentilatorController.Web;

namespace VentilatorController.Workers
{
    public class WebServerAppWorker : BackgroundService
    {
        private VentilatorWebServer ventilatorWebServer;
        private LiveIndicatorAppWorker indicatorAppWorker;

        private readonly IAppConfigurationService appConfigurationService;
        private readonly IDeviceService deviceService;
        private readonly IGpioControllerFactory gpioControllerFactory;

        public WebServerAppWorker(IAppConfigurationService appConfigurationService, IDeviceService deviceService, IGpioControllerFactory gpioControllerFactory)
        {
            this.appConfigurationService = appConfigurationService;
            this.deviceService = deviceService;
            this.gpioControllerFactory = gpioControllerFactory;
        }

        public override void StartAsync(CancellationToken cancellationToken)
        {
            ventilatorWebServer = new VentilatorWebServer(appConfigurationService, deviceService);
            indicatorAppWorker = new LiveIndicatorAppWorker(this.gpioControllerFactory);

            // creates thread
            base.StartAsync(cancellationToken);
        }

        protected override void ExecuteAsync(CancellationToken stoppingToken)
        {
            if(ventilatorWebServer.Start())
            {
                // start blinking to indicate web live
                indicatorAppWorker.StartAsync(stoppingToken);
            }            
        }

        public override void StopAsync(CancellationToken cancellationToken)
        {
            ventilatorWebServer.Stop();
            ventilatorWebServer.Dispose();
            indicatorAppWorker.StopAsync(cancellationToken);
        }
    }
}
