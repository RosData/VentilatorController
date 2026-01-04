using System;

namespace VentilatorController.Business.Utils
{
    public interface IRtcTimeTicker
    {
        DateTime GetSystemTime();
        void SetSystemTime(DateTime time);
    }
}