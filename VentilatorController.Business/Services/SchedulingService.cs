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
            DateTime now = timeService.GetLocalTime();
            DateTime runFrom = ParseNowButTimeFromSource(now, scheduleConfig.RunFrom);
            DateTime runTo = ParseNowButTimeFromSource(now, scheduleConfig.RunTo);
            
            return now >= runFrom && now < runTo;
        }

        public void Start() { 
            isRunning = true;
        }

        public void Wait()
        {
            isRunning = false;
        }

        public DateTime ParseNowButTimeFromSource(DateTime now, DateTime timeSource)
        {
            // now.Hour and now.Minute fails on real device, so must parse
            string hhmm = timeSource.ToString("HH:mm");
            string[] timeParts = hhmm.Split(':');

            int hh = int.Parse(timeParts[0]);
            int mm = int.Parse(timeParts[1]);
                                                
            return new DateTime(now.Year, now.Month, now.Day, hh, mm, 0);
        }
    }
}
