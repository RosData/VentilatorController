using System;
using VentilatorController.Business.Configurations;

namespace VentilatorController.Business.Services
{
    public class SchedulingService : ISchedulingService
    {
        private readonly ITimeService timeService;
        private readonly IAppConfigurationService appConfigurationService;

        private ScheduleConfig scheduleConfig;

        public SchedulingService(IAppConfigurationService appConfigurationService, ITimeService timeService)
        {
            this.appConfigurationService = appConfigurationService;
            this.timeService = timeService;

            Refresh();
        }

        private bool isRunning = false;
        private DateTime runningStartedTime = DateTime.MinValue;
        private DateTime waitingStartedTime = DateTime.MinValue;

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
            // want to stop always
            if (scheduleConfig.MainSwitchOnOff == false) return true;

            if (scheduleConfig.AlwaysRunning == true) return false;

            var now = timeService.GetLocalTime();
            DateTime runTo = ParseNowButTimeFromSource(now, scheduleConfig.RunTo);

            TimeSpan elapsedFromStart = now - runningStartedTime;
            // elapsed time from started?
            return elapsedFromStart >= scheduleConfig.RunningTime || now > runTo;
        }

        public bool IsToStart()
        {
            // never start
            if (scheduleConfig.MainSwitchOnOff == false) return false;

            if (scheduleConfig.AlwaysRunning == true) return true;

            DateTime now = timeService.GetLocalTime();
            DateTime runFrom = ParseNowButTimeFromSource(now, scheduleConfig.RunFrom);
            DateTime runTo = ParseNowButTimeFromSource(now, scheduleConfig.RunTo);

            bool nowIsBetweenFromTo = now >= runFrom && now < runTo;
            TimeSpan elapsedFromWaiting = now - waitingStartedTime;
            bool waitingTimeExceeded = elapsedFromWaiting >= scheduleConfig.WaitingTime;

            return nowIsBetweenFromTo && waitingTimeExceeded;
        }

        public void Start()
        {
            runningStartedTime = timeService.GetLocalTime();
            isRunning = true;
        }

        public void Wait()
        {
            waitingStartedTime = timeService.GetLocalTime();
            isRunning = false;
        }

        public void Refresh()
        {
            isRunning = false;
            runningStartedTime = DateTime.MinValue;
            waitingStartedTime = DateTime.MinValue;
            scheduleConfig = appConfigurationService.GetScheduleConfig();
        }

        public bool IsMainOnOff()
        {
            return scheduleConfig.MainSwitchOnOff;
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

        public DateTime GetRunningStartedTime() { return runningStartedTime; }
        public DateTime GetWaitingStartedTime() { return waitingStartedTime; }
    }
}
