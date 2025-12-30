using System;
using System.Text;
using VentilatorController.Configurations;

namespace VentilatorController.Business.Services
{
    public interface IAppConfigurationService
    {
        VentilatorRunnerConfig GetVentilatorRunnerConfig();
        void SaveVentilatorRunnerConfig(VentilatorRunnerConfig config);
    }
}
