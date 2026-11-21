using System.Device.Gpio;
using VentilatorController.Business.Domain.Scheduling;

namespace VentilatorController.Business.Services
{
    public class SchedulingService : ISchedulingService
    {        
        private readonly IScheduler scheduler;
        private readonly IVentilatorRunner ventilatorRunner;

        public event SchedulingEventHandler SchedulingEventOccurred;

        public SchedulingService(IScheduler scheduler, IVentilatorRunner ventilatorRunner)
        {
            this.scheduler = scheduler;
            this.ventilatorRunner = ventilatorRunner;
        }        

        public void Run()
        {
            if (!scheduler.IsMainOn())
            {
                if (ventilatorRunner.IsRunning())
                {
                    ventilatorRunner.Stop();
                    scheduler.Wait();
                }
            } 
            else if (scheduler.IsRunning())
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

        // Protected virtual method for raising the event
        protected virtual void OnSchedulingEventOccurred(SchedulingEventArgs e)
        {
            // Use ?.Invoke to check if there are any subscribers
            SchedulingEventOccurred?.Invoke(this, e);
        }
    }
}
