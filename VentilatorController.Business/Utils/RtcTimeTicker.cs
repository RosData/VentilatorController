using System;

namespace VentilatorController.Business.Utils
{
    public class RtcTimeTicker : IRtcTimeTicker
    {
        public void SetSystemTime(DateTime time)
        {
            RtcTimer.SetSystemTime(time);
        }

        public DateTime GetSystemTime()
        {
            return RtcTimer.GetSystemTime();
        }

        public void Stop()
        {
            RtcTimer.Stop();
        }
    }
}
