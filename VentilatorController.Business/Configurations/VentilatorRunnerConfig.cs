namespace VentilatorController.Business.Configurations
{
    public class VentilatorRunnerConfig
    {
        public int PowerPin { get; set; }

        public ScheduleConfig Scheduling { get; set; } = new ScheduleConfig();
    }
}
