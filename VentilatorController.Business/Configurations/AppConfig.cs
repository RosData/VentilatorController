using System;
using System.Text;

namespace VentilatorController.Business.Configurations
{
    public class AppConfig
    {
        public VentilatorRunnerConfiguration VentilatorRunnerConfig { get; set; } = new VentilatorRunnerConfiguration();
        public LiveIndicatorConfiguration LiveIndicatorConfig { get; set; } = new LiveIndicatorConfiguration();
    }
}
