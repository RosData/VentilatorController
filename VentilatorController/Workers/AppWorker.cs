using Microsoft.Extensions.Hosting;
using System.Threading;
using VentilatorController.Business.Configurations;
using VentilatorController.Business.Wireless;

namespace VentilatorController.Workers
{
    public class AppWorker : BackgroundService
    {       
        private readonly SchedulingWorker schedulingWorker;
        private readonly WebServerAppWorker webServerAppWorker;
        private readonly WifiAccesPointConfiguration pointConfiguration;

        public AppWorker(
            SchedulingWorker schedulingWorker, 
            WebServerAppWorker webServerAppWorker, 
            WifiAccesPointConfiguration pointConfiguration)
        {
            this.schedulingWorker = schedulingWorker;
            this.webServerAppWorker = webServerAppWorker;
            this.pointConfiguration = pointConfiguration;
        }

        public override void StartAsync(CancellationToken cancellationToken)
        {           
            // creates thread
            base.StartAsync(cancellationToken);            
        }

        protected override void ExecuteAsync(CancellationToken stoppingToken)
        {
            // start Wifi AP nebo scheduler worker
           // schedulingWorker.StartAsync(stoppingToken);
            
            //WirelessAP.SetWifiAp(pointConfiguration);
            //// temp solution
            bool _wifiApMode = Wireless80211.ConnectOrSetAp(pointConfiguration);

            if (_wifiApMode)
            {
                webServerAppWorker.StartAsync(stoppingToken);
            }
            else
            {
                //cele do Scheduler App workeru, 
                schedulingWorker.StartAsync(stoppingToken);
            }
        }

        public override void StopAsync(CancellationToken cancellationToken)
        {
            schedulingWorker.StopAsync(cancellationToken);
        }        
    }
}
