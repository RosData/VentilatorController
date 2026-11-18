using Microsoft.Extensions.Hosting;
using System.Device.Gpio;
using System.Diagnostics;
using System.Threading;
using VentilatorController.Business.Configurations;
using VentilatorController.Business.Utils;
using VentilatorController.Business.Wireless;
using VentilatorController.Managers;

namespace VentilatorController.Workers
{
    public class AppWorker : BackgroundService
    {       
        private readonly SchedulingWorker schedulingWorker;      
        private readonly IWebServerManager webServerManager;
        private readonly WifiAccesPointConfiguration configurationAP;
        private readonly ITriggerWatcher triggerWatcher;
        private readonly IWirelessManager wirelessManager;

        public AppWorker(
            SchedulingWorker schedulingWorker,           
            WifiAccesPointConfiguration pointConfiguration,
            ITriggerWatcher triggerWatcher,
            IWirelessManager wirelessManager,
            IWebServerManager webServerManager)
        {
            this.schedulingWorker = schedulingWorker;            
            this.configurationAP = pointConfiguration;
            this.triggerWatcher = triggerWatcher;
            this.wirelessManager = wirelessManager;
            this.webServerManager = webServerManager;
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
            bool _wifiApMode = wirelessManager.ConnectOrSetAp(configurationAP);

            if (_wifiApMode)
            {
                webServerManager.Start();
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
                triggerWatcher.Stop();
                schedulingWorker.StopAsync(CancellationToken.None);
                wirelessManager.Disconnect();
                wirelessManager.SetWifiAp(configurationAP);
                
                // start the web server app worker to serve the configuration page
                webServerManager.Start();
            }            
        }
    }
}
