using System.Device.Gpio;
using VentilatorController.Business.Configurations;
using VentilatorController.Business.Factories;


namespace VentilatorController.Business.Services
{
    public class VentilatorRunner : IVentilatorRunner
    {                             
        private GpioPin ledPin;
        private bool isRunning = false;

        public VentilatorRunner(IAppConfigurationService appConfigurationService, IGpioControllerFactory gpioControllerFactory)
        {
            VentilatorRunnerConfiguration ventilatorRunnerConfig = appConfigurationService.GetVentilatorRunnerConfig();                            

            ledPin = gpioControllerFactory.GetGpioController().OpenPin(ventilatorRunnerConfig.PowerPin, PinMode.Output);
            ledPin.Write(PinValue.Low);            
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
            ledPin.Write(PinValue.High);
        }

        private void SetPinLow()
        {
            ledPin.Write(PinValue.Low);
        }
    }
}
