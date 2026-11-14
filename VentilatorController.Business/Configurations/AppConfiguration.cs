namespace VentilatorController.Business.Configurations
{
    public class AppConfiguration
    {
        public VentilatorGpioConfiguration VentilatorGpioConfig { get; set; } = new VentilatorGpioConfiguration();
        public WebServerLiveIndicatorGpioConfiguration WebServerLiveIndicatorGpioConfig { get; set; } = new WebServerLiveIndicatorGpioConfiguration();
        public WifiAccesPointConfiguration WifiAccesPointConfig { get; set; } = new WifiAccesPointConfiguration();
        public CustomPinWatcherConfiguration CustomPinWatcherConfig { get; set; } = new CustomPinWatcherConfiguration();
        public SchedulingWorkerConfiguration SchedulingWorkerConfig { get; set; } = new SchedulingWorkerConfiguration();
    }
}
