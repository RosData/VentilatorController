namespace VentilatorController.Business.Configurations
{
    public class AppConfiguration
    {
        public VentilatorGpioConfiguration VentilatorGpioConfig { get; set; } = new VentilatorGpioConfiguration();
        public LiveIndicatorGpioConfiguration LiveIndicatorGpioConfig { get; set; } = new LiveIndicatorGpioConfiguration();
        public WifiAccesPointConfiguration WifiAccesPointConfig { get; set; } = new WifiAccesPointConfiguration();
    }
}
