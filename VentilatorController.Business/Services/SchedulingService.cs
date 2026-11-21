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
                    OnSchedulingEventOccurred(new SchedulingEventArgs(SchedulingEventType.MainOff));
                    ventilatorRunner.Stop();

                    scheduler.Wait();
                }
            } 
            else if (scheduler.IsRunning())
            {
                if (scheduler.IsToStop())
                {
                    OnSchedulingEventOccurred(new SchedulingEventArgs(SchedulingEventType.IsToStop));
                    ventilatorRunner.Stop();

                    scheduler.Wait();
                }
            }
            else if (scheduler.IsToStart())
            {
                OnSchedulingEventOccurred(new SchedulingEventArgs(SchedulingEventType.IsToStart));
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
            OnSchedulingEventOccurred(new SchedulingEventArgs(SchedulingEventType.IsToStop));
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
