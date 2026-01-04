using System;
using System.Text;
using System.Threading;

namespace VentilatorController.Business.Utils
{
    public static class RtcTimer
    {
        private const int TICK_LENGTH_MILLISECOND = 1000;
        private static Thread staticCallerThread = null;

        private static DateTime currentTime = DateTime.MinValue;

        public static void SetSystemTime(DateTime time)
        {
            currentTime = time;
            RunTimer();
        }

        public static DateTime GetSystemTime()
        {
            return currentTime;
        }

        private static void RunTimer()
        {
            if (staticCallerThread == null) {
                // ThreadStart delegate.
                staticCallerThread = new Thread(
                    new ThreadStart(RunTimeTicker));

                // Start the thread.
                staticCallerThread.Start();
            }
        }

        private static void RunTimeTicker()
        {
            while (true)
            {                
                Thread.Sleep(TICK_LENGTH_MILLISECOND);

                currentTime = currentTime.AddMilliseconds(TICK_LENGTH_MILLISECOND);                
            }
        }
    }
}
