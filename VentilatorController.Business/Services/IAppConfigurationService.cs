using VentilatorController.Business.Configurations;

namespace VentilatorController.Business.Services
{
    public interface IAppConfigurationService
    {
        AppConfig GetAppConfig();

        VentilatorRunnerConfig GetVentilatorRunnerConfig();
        ScheduleConfig GetScheduleConfig();
        void SaveScheduleConfig(ScheduleConfig config);        
    }
}
