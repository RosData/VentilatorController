using System;
using System.Text;

namespace VentilatorController.Business.Domain.Scheduling
{
    public class SchedulingEventArgs
    {
        private readonly SchedulingEventType eventType;

        public SchedulingEventArgs(SchedulingEventType eventType)
        {
            this.eventType = eventType;
        }

        public SchedulingEventType EventType => eventType;
    }
}
