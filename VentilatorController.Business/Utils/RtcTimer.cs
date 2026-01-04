using System;
using System.Text;
using System.Threading;

namespace VentilatorController.Business.Utils
{
    public static class RtcTimer
    {
        private const int TICK_LENGTH_MILLISECOND = 1000;
        private static Thread ticker = null;
        private static bool run = false;
        private static Timer tickerTimer = null;

        private static DateTime currentTime = DateTime.MinValue;

        public static void SetSystemTime(DateTime time)
        {
            currentTime = time;

            if (tickerTimer == null) {
                tickerTimer = new Timer(RunTimeTicker, null, 0, TICK_LENGTH_MILLISECOND);
            }

            //if (ticker == null)
            //{
            //    run = true;
            //    // ThreadStart delegate.
            //    ticker = new Thread(
            //        new ThreadStart(RunTimeTicker));

            //    // Start the thread.
            //    ticker.Start();
            //}
        }

        public static DateTime GetSystemTime()
        {
            return currentTime;
        }

        public static void Stop()
        {
            run = false;
            if (tickerTimer != null) {
                tickerTimer.Dispose();
                tickerTimer = null;
            }

            //// Optionally wait a bit for clean exit
            //if (ticker != null)
            //{
            //    ticker.Join(200);
            //    ticker = null;
            //}            
        }        

        private static void RunTimeTicker(object state)
        {
            currentTime = currentTime.AddMilliseconds(TICK_LENGTH_MILLISECOND);
            //while (run)
            //{                
            //    Thread.Sleep(TICK_LENGTH_MILLISECOND);

            //    currentTime = currentTime.AddMilliseconds(TICK_LENGTH_MILLISECOND);                
            //}
        }
    }
}
