using System.Device.Gpio;

namespace VentilatorController.Business.Factories
{
    public interface IGpioControllerFactory
    {
        GpioController GetGpioController();
    }
}