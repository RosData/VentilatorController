using Microsoft.Extensions.Hosting;
using System.Threading;
using VentilatorController.Web;
using VentilatorController.Web.Wireless;

namespace VentilatorController.Workers
{
    public class WebServerAppWorker : BackgroundService
    {
        private readonly VentilatorWebServer ventilatorWebServer;
        private readonly LiveIndicatorAppWorker indicatorAppWorker;
        //private readonly KeepWebAliveAppWorker keepWebAliveAppWorker;

        public WebServerAppWorker(
            VentilatorWebServer ventilatorWebServer, 
            LiveIndicatorAppWorker indicatorAppWorker
            /*KeepWebAliveAppWorker keepWebAliveAppWorker*/)
        {
            this.ventilatorWebServer = ventilatorWebServer;
            this.indicatorAppWorker = indicatorAppWorker;
            //this.keepWebAliveAppWorker = keepWebAliveAppWorker;
        }

        public override void StartAsync(CancellationToken cancellationToken)
        {            
            // creates thread
            base.StartAsync(cancellationToken);
        }

        protected override void ExecuteAsync(CancellationToken stoppingToken)
        {
            // set up AP
            WirelessAP.SetWifiAp();
            // temp solution
            bool _wifiApMode = true;// Wireless80211.ConnectOrSetAp();

            if (_wifiApMode)
            {
                if (ventilatorWebServer.Start())
                {
                    // start blinking to indicate web live
                    indicatorAppWorker.StartAsync(stoppingToken);
                    //// ping regulary
                    //keepWebAliveAppWorker.StartAsync(stoppingToken);
                }
            }
            else
            {
                this.StopAsync(stoppingToken);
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
