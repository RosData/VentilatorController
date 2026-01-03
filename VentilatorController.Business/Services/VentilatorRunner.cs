using System;
using System.Device.Gpio;
using System.Threading;
using VentilatorController.Business.Configurations;
using VentilatorController.Business.Factories;


namespace VentilatorController.Business.Services
{
    public class VentilatorRunner : IVentilatorRunner
    {                             
        private GpioPin ledPin;

        public VentilatorRunner(IAppConfigurationService appConfigurationService, IGpioControllerFactory gpioControllerFactory)
        {
            VentilatorRunnerConfig ventilatorRunnerConfig = appConfigurationService.GetVentilatorRunnerConfig();

            //this.timeService = timeService;
            //this.scheduleConfig = ventilatorRunnerConfig.Scheduling;                       

            ledPin = gpioControllerFactory.GetGpioController().OpenPin(ventilatorRunnerConfig.PowerPin, PinMode.Output);
            ledPin.Write(PinValue.Low);            
        }

        public void Run()
        {
            SetPinHigh();
        }

        public void Stop() 
        { 
            SetPinLow();
        }

        //public void RunWhenScheduled()
        //{            
        //    if (scheduleConfig == null)
        //    {
        //        SetPinLow();
        //        return;
        //    }

        //    //ON/OFF
        //    if (!scheduleConfig.MainSwitchOnOff)
        //    {
        //        SetPinLow();
        //        return;
        //    }

        //    //run always
        //    if (scheduleConfig.AlwaysRunning) {
        //        SetPinHigh();
        //        return;
        //    }

        //    var now = timeService.GetLocalTime();

        //    DateTime startTime = new DateTime(now.Year, now.Month, now.Day,
        //        this.scheduleConfig.RunFrom.Hour,
        //        this.scheduleConfig.RunFrom.Minute, 0);
        //    DateTime endTime = new DateTime(now.Year, now.Month, now.Day,
        //        this.scheduleConfig.RunTo.Hour,
        //        this.scheduleConfig.RunTo.Minute, 0);


        //    if (now >= startTime && now <= endTime)
        //    {
        //        SetPinHigh();
        //        Thread.Sleep(scheduleConfig.RunningTime);

        //        SetPinLow();

        //        //do dalsiho intervalu
        //        Thread.Sleep(scheduleConfig.WaitingTime);
        //    }
        //}

        //public void CleanUp()
        //{
        //    SetPinLow();            
        //    ledPin.Dispose();
        //}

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
