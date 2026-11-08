using System;
using System.Text;

namespace VentilatorController.Business.Configurations
{
    public class AppConfig
    {
        public VentilatorGpioConfig VentilatorRunnerConfig { get; set; } = new VentilatorGpioConfig();
        public LiveIndicatorConfiguration LiveIndicatorConfig { get; set; } = new LiveIndicatorConfiguration();
    }
}
