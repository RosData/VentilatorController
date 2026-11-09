using Microsoft.Extensions.Hosting;
using System.Threading;
using VentilatorController.Business.Services;

namespace VentilatorController.Workers
{
    public class AppWorker : BackgroundService
    {       
        private readonly IVentilatorRunner ventilatorRunner;
        private readonly ISchedulingService schedulingService;

        public AppWorker(IVentilatorRunner ventilatorRunner, ISchedulingService schedulingService)
        {
            this.ventilatorRunner = ventilatorRunner;
            this.schedulingService = schedulingService;
        }

        public override void StartAsync(CancellationToken cancellationToken)
        {           
            // creates thread
            base.StartAsync(cancellationToken);            
        }

        protected override void ExecuteAsync(CancellationToken stoppingToken)
        {


            //cele do Scheduler App workeru, 
            InfiniteLoop(stoppingToken);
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
