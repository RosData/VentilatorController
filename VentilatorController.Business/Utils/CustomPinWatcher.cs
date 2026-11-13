using System;

namespace VentilatorController.Business.Utils
{
    public class CustomPinWatcher : ITriggerWatcher
    {
        public event ThresholdReachedEventHandler ThresholdReached;

        public void Start()
        {
            throw new NotImplementedException();
        }

        public void Stop()
        {
            throw new NotImplementedException();
        }
    }
}
