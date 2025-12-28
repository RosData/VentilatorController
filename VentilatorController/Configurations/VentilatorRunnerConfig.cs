using System;
using System.Text;

namespace VentilatorController.Configurations
{
    public class VentilatorRunnerConfig
    {
        public int PowerPin { get; set; }

        public ScheduleConfig Scheduling { get; set; } = new ScheduleConfig();
    }
}
