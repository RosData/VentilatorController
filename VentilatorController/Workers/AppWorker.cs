using Microsoft.Extensions.Hosting;
using System.Threading;
using VentilatorController.Web.Wireless;

namespace VentilatorController.Workers
{
    public class AppWorker : BackgroundService
    {       
        private readonly SchedulingWorker schedulingWorker;

        public AppWorker(
            SchedulingWorker schedulingWorker)
        {
            this.schedulingWorker = schedulingWorker;
        }

        public override void StartAsync(CancellationToken cancellationToken)
        {           
            // creates thread
            base.StartAsync(cancellationToken);            
        }

        protected override void ExecuteAsync(CancellationToken stoppingToken)
        {
            // start Wifi AP nebo scheduler worker
            schedulingWorker.StartAsync(stoppingToken);
            
            //WirelessAP.SetWifiAp(pointConfiguration);
            //// temp solution
            //bool _wifiApMode = true;// Wireless80211.ConnectOrSetAp();

            //if (_wifiApMode)
            //{
            //    webServerAppWorker.StartAsync(stoppingToken);
            //}
            //else
            //{
            //    //cele do Scheduler App workeru, 
            //    schedulingWorker.StartAsync(stoppingToken);
            //}            
        }

        public override void StopAsync(CancellationToken cancellationToken)
        {
            schedulingWorker.StopAsync(cancellationToken);
        }        
    }
}
