using System;
using System.Device.Gpio;
using System.Threading;
using VentilatorController.Business.Configurations;


namespace VentilatorController.Business.Services
{
    public class VentilatorRunner : IVentilatorRunner
    {
        private readonly INetworkTimeService timeService;
     
        private ScheduleConfig scheduleConfig;
        private GpioController s_GpioController;
        private GpioPin ledPin;

        public VentilatorRunner(INetworkTimeService timeService, IAppConfigurationService appConfigurationService)
        {
            VentilatorRunnerConfig ventilatorRunnerConfig = appConfigurationService.GetVentilatorRunnerConfig();

            this.timeService = timeService;
            this.scheduleConfig = ventilatorRunnerConfig.Scheduling;

            s_GpioController = new GpioController();

            ledPin = s_GpioController.OpenPin(ventilatorRunnerConfig.PowerPin, PinMode.Output);
            ledPin.Write(PinValue.Low);
        }
        
        public void RunWhenScheduled()
        {            
            if (scheduleConfig == null)
            {
                SetPinLow();
                return;
            }

            //ON/OFF
            if (!scheduleConfig.MainSwitchOnOff)
            {
                SetPinLow();
                return;
            }

            //run always
            if (scheduleConfig.AlwaysRunning) {
                SetPinHigh();
                return;
            }

            var now = timeService.GetNetworkLocalTime();

            DateTime startTime = new DateTime(now.Year, now.Month, now.Day,
                this.scheduleConfig.RunFrom.Hour,
                this.scheduleConfig.RunFrom.Minute, 0);
            DateTime endTime = new DateTime(now.Year, now.Month, now.Day,
                this.scheduleConfig.RunTo.Hour,
                this.scheduleConfig.RunTo.Minute, 0);


            if (now >= startTime && now <= endTime)
            {
                SetPinHigh();
                Thread.Sleep(scheduleConfig.RunningTime);

                SetPinLow();

                //do dalsiho intervalu
                Thread.Sleep(scheduleConfig.WaitingTime);
            }
        }

        public void CleanUp()
        {
            SetPinLow();
            s_GpioController.Dispose();
            ledPin.Dispose();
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
