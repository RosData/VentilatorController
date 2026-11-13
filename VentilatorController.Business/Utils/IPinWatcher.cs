using System;
using System.Device.Gpio;
using System.Text;

namespace VentilatorController.Business.Utils
{
    public interface IPinWatcher
    {
        void Start();
        void Stop();
        event ThresholdReachedEventHandler ThresholdReached;
    }

    // 1. Define the delegate (signature for handlers)
    public delegate void ThresholdReachedEventHandler(object sender, PinValueChangedEventArgs e);
}
