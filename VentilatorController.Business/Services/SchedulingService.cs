using System;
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
        private DateTime startedTime = DateTime.MinValue;
        private DateTime waitingTimeStarted = DateTime.MinValue;

        public bool IsRunning()
        {
            return isRunning;
        }

        /// <summary>
        /// Running longer or equal to config.RunningTime returns true.
        /// Or is running but now is after timeRunTo
        /// </summary>
        /// <returns></returns>
        public bool IsToStop()
        {
            var now = timeService.GetLocalTime();
            DateTime runTo = ParseNowButTimeFromSource(now, scheduleConfig.RunTo);

            TimeSpan elapsedFromStart = now - startedTime;
            // elapsed time from started?
            return elapsedFromStart >= scheduleConfig.RunningTime || now > runTo;           
        }

        public bool IsToStart() 
        {
            DateTime now = timeService.GetLocalTime();
            DateTime runFrom = ParseNowButTimeFromSource(now, scheduleConfig.RunFrom);
            DateTime runTo = ParseNowButTimeFromSource(now, scheduleConfig.RunTo);
            
            bool nowIsBetweenFromTo = now >= runFrom && now < runTo;
            TimeSpan elapsedFromWaiting = now - waitingTimeStarted;
            bool waitingTimeExceeded = elapsedFromWaiting >= scheduleConfig.WaitingTime;

            return nowIsBetweenFromTo && waitingTimeExceeded;
        }

        public void Start() {
            startedTime = timeService.GetLocalTime();
            isRunning = true;
        }

        public void Wait()
        {
            waitingTimeStarted = timeService.GetLocalTime();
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

        public DateTime GetStartedTime() {  return startedTime; }
        public DateTime GetWaitingTimeStarted() { return waitingTimeStarted; }
    }
}
