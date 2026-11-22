using VentilatorController.Business.Domain.Scheduling;

namespace VentilatorController.Business.Services
{
    /// <summary>
    /// Just raises event accroding sheduler state.
    /// </summary>
    public class SchedulingService : ISchedulingService
    {        
        private readonly IScheduler scheduler;        
        public event SchedulingEventHandler SchedulingEventOccurred;

        public SchedulingService(IScheduler scheduler)
        {
            this.scheduler = scheduler;            
        }        

        public void AskScheduler()
        {
            SchedulingEventType eventType = SchedulingEventType.Idle;

            if (!scheduler.IsMainOn())
            {
                eventType = SchedulingEventType.MainOff;
                scheduler.Wait();                
            } 
            else if (scheduler.IsRunning())
            {
                if (scheduler.IsToStop())
                {
                    eventType = SchedulingEventType.IsToStop;                                        
                    scheduler.Wait();
                }
            }
            else if (scheduler.IsToStart())
            {
                eventType = SchedulingEventType.IsToStart;                
                scheduler.Start();
            }

            OnSchedulingEventOccurred(new SchedulingEventArgs(eventType));
        }

        public void Refresh()
        {
            scheduler.Refresh();
        }        

        // Protected virtual method for raising the event
        protected virtual void OnSchedulingEventOccurred(SchedulingEventArgs e)
        {
            // Use ?.Invoke to check if there are any subscribers
            SchedulingEventOccurred?.Invoke(this, e);
        }
    }
}
