using System;
using VentilatorController.Business.Utils;

namespace VentilatorController.Business.Services
{
    public class RctTimeService : ITimeService
    {
        private const int WINTER_TIME_OFFSET_HOURS = 1;
        private const int SUMMER_TIME_OFFSET_HOURS = 2;
        private static int SUMMER_MONTH_START = 3;
        private static int SUMMER_DAY_START = 29;

        private static int SUMMER_MONTH_END = 10;
        private static int SUMMER_DAY_END = 26;

        private bool systemTimeSet = false;

        private readonly IRtcTimeTicker rtcTimeTicker;
        private readonly INetworkTimeService networkTimeService;

        public RctTimeService(IRtcTimeTicker rtcTimeTicker, INetworkTimeService networkTimeService)
        {
            this.rtcTimeTicker = rtcTimeTicker;
            this.networkTimeService = networkTimeService;
        }

        public DateTime GetLocalTime()
        {
            // first time get time from network
            if (!systemTimeSet)
            {
                var utcTime = networkTimeService.GetUtcDateTime();
                DateTime localTime = ToLocalTime(utcTime);
                //set my RCT ticker
                rtcTimeTicker.SetSystemTime(localTime);
                systemTimeSet = true;
            }            

            return rtcTimeTicker.GetSystemTime();
        }

        //private DateTime TryToGetNetworkTime()
        //{
        //    DateTime utcTime;
        //    try
        //    {
        //        utcTime = networkTimeService.GetUtcDateTime();
        //    }
        //    catch (Exception)
        //    {
                
        //    }
        //}

        private static DateTime ToLocalTime(DateTime utcTime)
        {
            int timeOffset;

            int month = utcTime.Month;
            int day = utcTime.Day;

            DateTime summerTimeStart = new DateTime(utcTime.Year, SUMMER_MONTH_START, SUMMER_DAY_START);
            DateTime summerTimeEnd = new DateTime(utcTime.Year, SUMMER_MONTH_END, SUMMER_DAY_END);

            if (utcTime >= summerTimeStart && utcTime <= summerTimeEnd)
            {
                timeOffset = SUMMER_TIME_OFFSET_HOURS;
            }
            else
            {
                timeOffset = WINTER_TIME_OFFSET_HOURS;
            }


            return ToLocalTime(utcTime, timeOffset);
        }

        private int GetOffestToUtc(DateTime utcTime)
        {
            int timeOffset;

            int month = utcTime.Month;
            int day = utcTime.Day;

            DateTime summerTimeStart = new DateTime(utcTime.Year, SUMMER_MONTH_START, SUMMER_DAY_START);
            DateTime summerTimeEnd = new DateTime(utcTime.Year, SUMMER_MONTH_END, SUMMER_DAY_END);

            if (utcTime >= summerTimeStart && utcTime <= summerTimeEnd)
            {
                timeOffset = SUMMER_TIME_OFFSET_HOURS;
            }
            else
            {
                timeOffset = WINTER_TIME_OFFSET_HOURS;
            }

            return timeOffset;
        }

        private static DateTime ToLocalTime(DateTime utcTime, int offsetHours)
        {
            // Create a TimeSpan for the offset
            TimeSpan offset = new TimeSpan(offsetHours, minutes: 0, 0);

            // Add the offset to UTC time
            return utcTime.Add(offset);
        }
    }
}
