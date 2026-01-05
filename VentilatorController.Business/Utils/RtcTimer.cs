using System;
using System.Threading;

namespace VentilatorController.Business.Utils
{
    // ESP32 does not have internal clock, so I do my own
    public static class RtcTimer
    {
        private const int TICK_LENGTH_MILLISECOND = 1000;        
        private static Timer tickerTimer = null;

        private static DateTime currentTime = DateTime.MinValue;

        public static void SetSystemTime(DateTime time)
        {
            currentTime = time;

            // start timer
            if (tickerTimer == null) {
                tickerTimer = new Timer(IncrementCurrentTime, null, 0, TICK_LENGTH_MILLISECOND);
            }            
        }

        public static DateTime GetSystemTime()
        {
            return currentTime;
        }

        public static void Stop()
        {            
            if (tickerTimer != null) {
                tickerTimer.Dispose();
                tickerTimer = null;
            }                   
        }        

        private static void IncrementCurrentTime(object state)
        {
            currentTime = currentTime.AddMilliseconds(TICK_LENGTH_MILLISECOND);            
        }
    }
}
