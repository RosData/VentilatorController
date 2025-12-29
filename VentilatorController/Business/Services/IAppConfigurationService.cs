using System;
using System.Text;
using VentilatorController.Configurations;

namespace VentilatorController.Business.Services
{
    public interface IAppConfigurationService
    {
        ScheduleConfig GetScheduleConfig();
        void SaveScheduleConfig(ScheduleConfig config);
    }
}
