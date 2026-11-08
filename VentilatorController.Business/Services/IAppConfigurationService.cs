using VentilatorController.Business.Configurations;

namespace VentilatorController.Business.Services
{
    public interface IAppConfigurationService
    {               
        ScheduleConfiguration GetScheduleConfigOrDefault();
        void SaveScheduleConfig(ScheduleConfiguration config);        
    }
}
