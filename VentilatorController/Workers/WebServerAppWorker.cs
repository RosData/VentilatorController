using Microsoft.Extensions.Hosting;
using System.Threading;
using VentilatorController.Web;

namespace VentilatorController.Workers
{
    public class WebServerAppWorker : BackgroundService
    {
        private readonly VentilatorWebServer ventilatorWebServer;
        private readonly WebServerLiveIndicatorWorker indicatorAppWorker;        

        public WebServerAppWorker(
            VentilatorWebServer ventilatorWebServer, 
            WebServerLiveIndicatorWorker indicatorAppWorker)
        {
            this.ventilatorWebServer = ventilatorWebServer;
            this.indicatorAppWorker = indicatorAppWorker;            
        }

        public override void StartAsync(CancellationToken cancellationToken)
        {            
            // creates thread
            base.StartAsync(cancellationToken);
        }

        protected override void ExecuteAsync(CancellationToken stoppingToken)
        {
            if (!ventilatorWebServer.IsRunning() && ventilatorWebServer.Start())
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
