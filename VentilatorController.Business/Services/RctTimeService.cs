using System;
using System.Text;
using VentilatorController.Business.Utils;

namespace VentilatorController.Business.Services
{
    public class RctTimeService : ITimeService
    {
        public RctTimeService()
        {
            DateTime startTime = new DateTime(2026, 1, 4, 14, 15, 1);
            RtcTimer.SetSystemTime(startTime);
        }

        public DateTime GetLocalTime()
        {
            return RtcTimer.GetSystemTime();
        }
    }
}
