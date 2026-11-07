using System;
using System.Text;

namespace VentilatorController.Business.Configurations
{
    public class AppConfig
    {
        public VentilatorRunnerConfig VentilatorRunner { get; set; } = new VentilatorRunnerConfig();
        public LiveIndicatorConfiguration LiveIndicatorConfig { get; set; } = new LiveIndicatorConfiguration();
    }
}
