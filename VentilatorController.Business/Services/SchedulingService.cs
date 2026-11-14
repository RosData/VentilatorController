namespace VentilatorController.Business.Services
{
    public class SchedulingService : ISchedulingService
    {        
        private readonly IScheduler scheduler;
        private readonly IVentilatorRunner ventilatorRunner;

        public SchedulingService(IScheduler scheduler, IVentilatorRunner ventilatorRunner)
        {
            this.scheduler = scheduler;
            this.ventilatorRunner = ventilatorRunner;
        }        

        public void Run()
        {
            if (!scheduler.IsMainOnOff())
            {
                if (ventilatorRunner.IsRunning())
                {
                    ventilatorRunner.Stop();
                    scheduler.Wait();
                }
            }

            if (scheduler.IsRunning())
            {
                if (scheduler.IsToStop())
                {
                    ventilatorRunner.Stop();
                    scheduler.Wait();
                }
            }
            else if (scheduler.IsToStart())
            {
                ventilatorRunner.Run();
                scheduler.Start();
            }
        }

        public void Refresh()
        {
            scheduler.Refresh();
        }

        public void Stop()
        {
            ventilatorRunner.Stop();            
        }
    }
}
