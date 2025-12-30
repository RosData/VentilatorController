using VentilatorController.Business.Configurations;

namespace VentilatorController.Configurations
{
    public class AppConfiguration
    {        
        public WifiConfiguration WifiConfig { get; set; } = new WifiConfiguration();

        public VentilatorRunnerConfig VentilatorConfig { get; set; } = new VentilatorRunnerConfig();

        //public ScheduleConfig RunnerConfig { get; set; } = new ScheduleConfig();
    }
}
