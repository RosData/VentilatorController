using VentilatorController.Business.Configurations;

namespace VentilatorController.Business.Services
{
    public interface IAppConfigurationService
    {
        AppConfig GetAppConfig();

        VentilatorRunnerConfiguration GetVentilatorRunnerConfig();
        ScheduleConfig GetScheduleConfig();
        void SaveScheduleConfig(ScheduleConfig config);        
    }
}
