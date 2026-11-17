using System.Device.Gpio;
using VentilatorController.Business.Configurations;
using VentilatorController.Business.Factories;


namespace VentilatorController.Business.Services
{
    public class VentilatorRunner : IVentilatorRunner
    {                             
        private GpioPin powerPin;
        private bool isRunning = false;

        public VentilatorRunner(
            VentilatorGpioConfiguration ventilatorRunnerConfig, 
            IGpioControllerFactory gpioControllerFactory)
        {            
            powerPin = gpioControllerFactory.GetGpioController().OpenPin(ventilatorRunnerConfig.PowerPin, PinMode.Output);
            powerPin.Write(PinValue.Low);            
        }

        public void Run()
        {
            SetPinHigh();
            isRunning = true;
        }

        public void Stop() 
        { 
            SetPinLow();
            isRunning = false;
        }

        public bool IsRunning()
        {
            return isRunning;
        }

        private void SetPinHigh()
        {
            powerPin.Write(PinValue.High);
        }

        private void SetPinLow()
        {
            powerPin.Write(PinValue.Low);
        }
    }
}
