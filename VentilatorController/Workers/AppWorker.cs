using Microsoft.Extensions.Hosting;
using System.Threading;
using VentilatorController.Business.Configurations;
using VentilatorController.Business.Services;
using VentilatorController.Web.Wireless;

namespace VentilatorController.Workers
{
    public class AppWorker : BackgroundService
    {       
        private readonly IVentilatorRunner ventilatorRunner;
        private readonly ISchedulingService schedulingService;
        private readonly WebServerAppWorker webServerAppWorker;
        private readonly WifiAccesPointConfiguration pointConfiguration;

        public AppWorker(
            IVentilatorRunner ventilatorRunner,
            ISchedulingService schedulingService,
            WebServerAppWorker webServerAppWorker,
            WifiAccesPointConfiguration pointConfiguration)
        {
            this.ventilatorRunner = ventilatorRunner;
            this.schedulingService = schedulingService;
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
            // set up AP
            InfiniteLoop(stoppingToken);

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
            //    InfiniteLoop(stoppingToken);
            //}


            //while (true)
            //{
            //    if (!schedulingService.IsMainOnOff()) { 
            //        if (ventilatorRunner.IsRunning())
            //        {
            //            ventilatorRunner.Stop();
            //            schedulingService.Wait();
            //        }
            //    }

            //    if (schedulingService.IsRunning())
            //    {
            //        if (schedulingService.IsToStop())
            //        {
            //            ventilatorRunner.Stop();
            //            schedulingService.Wait();
            //        }
            //    }
            //    else if (schedulingService.IsToStart())
            //    {
            //        ventilatorRunner.Run();
            //        schedulingService.Start();
            //    }               

            //    Thread.Sleep(1000);
            //}
        }

        public override void StopAsync(CancellationToken cancellationToken)
        {            
            ventilatorRunner.Stop();
        }

        private void InfiniteLoop(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                {
                    if (!schedulingService.IsMainOnOff())
                    {
                        if (ventilatorRunner.IsRunning())
                        {
                            ventilatorRunner.Stop();
                            schedulingService.Wait();
                        }
                    }

                    if (schedulingService.IsRunning())
                    {
                        if (schedulingService.IsToStop())
                        {
                            ventilatorRunner.Stop();
                            schedulingService.Wait();
                        }
                    }
                    else if (schedulingService.IsToStart())
                    {
                        ventilatorRunner.Run();
                        schedulingService.Start();
                    }

                    Thread.Sleep(1000);
                }
            }
        }
    }
}
