using System;
using System.Text;
using VentilatorController.Business.Configurations;

namespace VentilatorController.Business.Services
{
    public interface IAppConfigurationService
    {
        VentilatorRunnerConfig GetVentilatorRunnerConfig();
        ScheduleConfig GetScheduleConfig();
        void SaveScheduleConfig(ScheduleConfig config);
        //void SaveVentilatorRunnerConfig(VentilatorRunnerConfig config);
    }
}
