using Microsoft.Extensions.Hosting;
using System.Device.Gpio;
using System.Diagnostics;
using System.Threading;
using VentilatorController.Business.Configurations;
using VentilatorController.Business.Utils;
using VentilatorController.Business.Wireless;

namespace VentilatorController.Workers
{
    public class AppWorker : BackgroundService
    {       
        private readonly SchedulingWorker schedulingWorker;
        private readonly WebServerAppWorker webServerAppWorker;
        private readonly WifiAccesPointConfiguration pointConfiguration;
        private readonly ITriggerWatcher triggerWatcher;
        private readonly IWirelessConnector wirelessConnector;

        public AppWorker(
            SchedulingWorker schedulingWorker,
            WebServerAppWorker webServerAppWorker,
            WifiAccesPointConfiguration pointConfiguration,
            ITriggerWatcher triggerWatcher,
            IWirelessConnector wirelessConnector)
        {
            this.schedulingWorker = schedulingWorker;
            this.webServerAppWorker = webServerAppWorker;
            this.pointConfiguration = pointConfiguration;
            this.triggerWatcher = triggerWatcher;
            this.wirelessConnector = wirelessConnector;
        }

        public override void StartAsync(CancellationToken cancellationToken)
        {
            // Subscribe to the ThresholdReached event of the triggerWatcher
            triggerWatcher.ThresholdReached += treashHoldReached;

            // creates thread
            base.StartAsync(cancellationToken);            
        }

        protected override void ExecuteAsync(CancellationToken stoppingToken)
        {
            // připojit k wifi a scheduler worker nebo start Wifi AP          
            bool _wifiApMode = wirelessConnector.ConnectOrSetAp(pointConfiguration);

            if (_wifiApMode)
            {
                webServerAppWorker.StartAsync(stoppingToken);
            }
            else
            {
                //cele do Scheduler App workeru, 
                schedulingWorker.StartAsync(stoppingToken);
                triggerWatcher.Start();
            }            
        }

        public override void StopAsync(CancellationToken cancellationToken)
        {
            schedulingWorker.StopAsync(cancellationToken);
            triggerWatcher.Stop();
        }

        private void treashHoldReached(object sender, PinValueChangedEventArgs e)
        {
            Debug.WriteLine("CustomPinWatcher threshold reached.");

            // Set the Wi-Fi AP and stop the scheduling worker when the threshold is reached
            if (e.ChangeType == PinEventTypes.Rising)
            {
                schedulingWorker.StopAsync(CancellationToken.None);
                wirelessConnector.Disconnect();
                WirelessAP.SetWifiAp(pointConfiguration);
                triggerWatcher.Stop();
                // start the web server app worker to serve the configuration page
                webServerAppWorker.StartAsync(CancellationToken.None);                
            }            
        }
    }
}
