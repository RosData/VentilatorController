using System;
using System.Device.Gpio;
using System.Diagnostics;
using System.Threading;
using VentilatorController.Business.Configurations;
using VentilatorController.Business.Factories;

namespace VentilatorController.Business.Utils
{
    /// <summary>
    /// Watches the inputGpio, when high durates longPressTimeout the event ThresholdReached is reised 
    /// with Rising pin event type, when low the event is raised with Falling pin event type.
    /// </summary>
    public class CustomPinWatcher : ITriggerWatcher
    {
        // The Timer period in milliseconds
        private const int TIMER_PERIOD_MILLISECOND = 200;

        // GPIO pin to set the output to HIGH
        private GpioPin outputGpio;

        // GPIO pin to read the input from outputGpio
        private GpioPin inputGpio;

        
        private readonly IGpioControllerFactory gpioControllerFactory;
        private readonly CustomPinWatcherConfiguration pinWatcherConfiguration;

        private readonly TimeSpan longPressTimeout;
        private readonly Stopwatch stopWatch;        
        private Timer tickerTimer = null;

        public event ThresholdReachedEventHandler ThresholdReached;

        public CustomPinWatcher(IGpioControllerFactory gpioControllerFactory, CustomPinWatcherConfiguration pinWatcherConfiguration)
        {
            stopWatch = new Stopwatch();
            longPressTimeout = TimeSpan.FromMilliseconds(pinWatcherConfiguration.LongPressTimeout);

            this.gpioControllerFactory = gpioControllerFactory;
            this.pinWatcherConfiguration = pinWatcherConfiguration;
        }

        public void Start()
        {
            inputGpio = gpioControllerFactory.GetGpioController().OpenPin(pinWatcherConfiguration.InputGpio, PinMode.Input);
            outputGpio = gpioControllerFactory.GetGpioController().OpenPin(pinWatcherConfiguration.OutputGpio, PinMode.Output);
            outputGpio.Write(PinValue.High); // Set the output pin to HIGH initially            

            if (tickerTimer == null)
            {
                tickerTimer = new Timer(TimerCallBack, null, 0, TIMER_PERIOD_MILLISECOND);
            }            

            StartTimer();            
        }

        public void Stop()
        {
            StopTimer();
            
            if (tickerTimer != null)
            {
                tickerTimer.Dispose();
                tickerTimer = null;
            }
            inputGpio.Dispose();
            outputGpio.Write(PinValue.Low);
            outputGpio.Dispose();
        }

        // Protected virtual method for raising the event
        protected virtual void OnThresholdReached(PinValueChangedEventArgs e)
        {
            // Use ?.Invoke to check if there are any subscribers
            ThresholdReached?.Invoke(this, e);
        }

        private void TimerCallBack(object state)
        {
            Console.WriteLine("TimerCallBack...");

            PinValue pinValue = ReadPinValue();

            if (pinValue == PinValue.High)
            {
                var elapsed = GetElapsedTime();

                if (elapsed >= longPressTimeout)
                {
                    Console.WriteLine("Long press detected. Doing long press work...");

                    // event reised with Rising pin event type
                    OnThresholdReached(new PinValueChangedEventArgs(PinEventTypes.Rising, inputGpio.PinNumber));
                }
                else
                {
                    Console.WriteLine("Pin is HIGH. Start timer ...");
                    StartTimer();
                }
            }
            else
            {
                // Simulate doing some work when the pin is low
                Console.WriteLine("Pin is LOW. Doing work...");
                OnThresholdReached(new PinValueChangedEventArgs(PinEventTypes.Falling, inputGpio.PinNumber));

                StopTimer();
                ResetTimer();
            }           
        }
        

        private PinValue ReadPinValue()
        {
            return inputGpio.Read();
        }

        private void StartTimer()
        {
            if (!stopWatch.IsRunning)
            {
                stopWatch.Restart();
            }
        }

        private void StopTimer()
        {
            if (stopWatch.IsRunning)
            {
                stopWatch.Stop();
            }
        }

        private void ResetTimer()
        {
            stopWatch.Reset();
        }

        private TimeSpan GetElapsedTime()
        {
            return stopWatch.Elapsed;
        }
    }
}
