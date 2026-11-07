namespace VentilatorController.Business.Configurations
{
    public class VentilatorRunnerConfiguration
    {
        public int PowerPin { get; set; }

        public ScheduleConfig Scheduling { get; set; } = new ScheduleConfig();
    }
}
