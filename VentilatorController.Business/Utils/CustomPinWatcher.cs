using System;
using System.Device.Gpio;
using System.Diagnostics;
using System.Threading;
using VentilatorController.Business.Factories;

namespace VentilatorController.Business.Utils
{
    public class CustomPinWatcher : ITriggerWatcher
    {
        private const int TICK_LENGTH_MILLISECOND = 1000;

        private GpioPin inputGpio;
        private GpioPin outputGpio;
        private readonly TimeSpan _longPressTimeout;
        private readonly IGpioControllerFactory gpioControllerFactory;
        private readonly Stopwatch stopWatch;
        private Thread _watcherThread;
        private Timer tickerTimer = null;

        public event ThresholdReachedEventHandler ThresholdReached;

        public CustomPinWatcher(IGpioControllerFactory gpioControllerFactory)
        {            
            // create and start 2nd thread
            //var sleepingThread2 = new Thread(RunIndefinitely);
            //sleepingThread2.Start();
            //_longPressTimeout = longPressTimeout;

            stopWatch = new Stopwatch();
            _longPressTimeout = TimeSpan.FromSeconds(5);

            this.gpioControllerFactory = gpioControllerFactory;
        }

        public void Start()
        {
            inputGpio = gpioControllerFactory.GetGpioController().OpenPin(35, PinMode.Input); // Replace 2 with the actual pin number
            outputGpio = gpioControllerFactory.GetGpioController().OpenPin(27, PinMode.Output); // Replace 3 with the actual pin number
            outputGpio.Write(PinValue.High); // Set the output pin to HIGH initially

            //_watcherThread = new Thread(RunIndefinitely);
            //_watcherThread.Start();

            if (tickerTimer == null)
            {
                tickerTimer = new Timer(TimerCallBack, null, 0, TICK_LENGTH_MILLISECOND);
            }            

            StartTimer();            
        }

        public void Stop()
        {
            StopTimer();
            // _watcherThread.Suspend(); // Wait for the thread to finish
            if (tickerTimer != null)
            {
                tickerTimer.Dispose();
                tickerTimer = null;
            }
            inputGpio.Dispose();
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

                if (elapsed >= _longPressTimeout)
                {
                    Console.WriteLine("Long press detected. Doing long press work...");
                    // Add any additional logic you want to execute on long press
                    // Simulate doing some work when the pin is high
                    OnThresholdReached(new PinValueChangedEventArgs(PinEventTypes.Rising, inputGpio.PinNumber));
                }
                else
                {
                    Console.WriteLine("Pin is HIGH. Doing work...");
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

            // let us wait a bit before checking the pin value again to avoid busy waiting
            //System.Threading.Thread.Sleep(1000);
        }
        

        private void RunIndefinitely()
        {
            while (true)
            {
                PinValue pinValue = ReadPinValue();

                if (pinValue == PinValue.High)
                {
                    var elapsed = GetElapsedTime();

                    if (elapsed >= _longPressTimeout)
                    {
                        Console.WriteLine("Long press detected. Doing long press work...");
                        // Add any additional logic you want to execute on long press
                        // Simulate doing some work when the pin is high
                        OnThresholdReached(new PinValueChangedEventArgs(PinEventTypes.Rising, inputGpio.PinNumber));
                    }
                    else
                    {
                        Console.WriteLine("Pin is HIGH. Doing work...");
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

                // let us wait a bit before checking the pin value again to avoid busy waiting
                System.Threading.Thread.Sleep(1000);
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
