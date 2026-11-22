using System.Device.Gpio;

namespace VentilatorController.Business.Utils
{
    public interface ITriggerWatcher
    {
        void Start();
        void Stop();
        event ThresholdReachedEventHandler ThresholdReached;
    }

    // 1. Define the delegate (signature for handlers)
    public delegate void ThresholdReachedEventHandler(object sender, PinValueChangedEventArgs e);
}
