using System;
using System.Text;
using VentilatorController.Business.Configurations;

namespace VentilatorController.Business.Services
{
    public class SchedulingService
    {        
        private readonly ITimeService timeService;

        private readonly ScheduleConfig scheduleConfig;

        public SchedulingService(IAppConfigurationService appConfigurationService, ITimeService timeService)
        {
            scheduleConfig = appConfigurationService.GetScheduleConfig();
            this.timeService = timeService;
        }

        private bool isRunning = false;

        public bool IsRunning()
        {
            return isRunning;
        }

        public bool IsToStop()
        {
            return false;
        }

        public bool IsToStart() 
        { 
            return false;
        }

        public void Start() { 
            isRunning = true;
        }

        public void Wait()
        {
            isRunning = false;
        }
    }
}
