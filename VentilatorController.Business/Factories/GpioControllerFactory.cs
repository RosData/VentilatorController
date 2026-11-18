using System;
using System.Device.Gpio;

namespace VentilatorController.Business.Factories
{
    public class GpioControllerFactory : IGpioControllerFactory, IDisposable
    {
        private static GpioController GpioControllerInstance;

        public GpioController GetGpioController()
        {
            if (GpioControllerInstance == null)
            {
                GpioControllerInstance = new GpioController();
            }

            return GpioControllerInstance;
        }

        public void Dispose()
        {
            GpioControllerInstance?.Dispose();
        }
    }
}
