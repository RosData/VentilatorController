using System;
using System.Text;
using VentilatorController.Business.Configurations;

namespace VentilatorController.Business.Services
{
    public class SchedulingService
    {
        private readonly ScheduleConfig scheduleConfig;

        public SchedulingService(IAppConfigurationService appConfigurationService)
        {
            scheduleConfig = appConfigurationService.GetScheduleConfig();
        }

        public bool IsRunning()
        {
            return false;
        }

        public bool IsTostop()
        {
            return false;
        }

        public bool IsTostart() 
        { 
            return false;
        }

        public void Start() { 
        }


    }
}
