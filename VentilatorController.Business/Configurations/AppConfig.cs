using System;
using System.Text;

namespace VentilatorController.Business.Configurations
{
    public class AppConfig
    {
        public VentilatorRunnerConfig VentilatorRunner { get; set; } = new VentilatorRunnerConfig();
        public LiveIndicatorConfig LiveIndicator { get; set; } = new LiveIndicatorConfig();
    }
}
