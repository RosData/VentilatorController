using System;


namespace VentilatorController.Configurations
{
    public class ScheduleConfig
    {
        public DateTime RunFrom { get; set; }

        public DateTime RunTo { get; set; }

        public TimeSpan RunningTime { get; set; }

        // each hour, minute etc
        public TimeSpan WaitingTime { get; set; }
    }
}
