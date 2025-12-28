using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Device.Gpio;
using System.Diagnostics;
using System.Threading;
using VentilatorController.Business.Providers;
using VentilatorController.Business.Services;
using VentilatorController.Configurations;
using VentilatorController.Workers;

namespace VentilatorController
{
    public class Program
    {
        private static int ERROR_PIN = 14; 
        private static AppConfiguration appConfiguration;      

        public static void Main()
        {
            Debug.WriteLine("Hello from nanoFramework!");

            appConfiguration = GetAppConfiguration();
           
            try
            {
                var pripojeno = new WifiConnector(appConfiguration.WifiConfig).ConnectWifi();
                if (pripojeno == false) throw new Exception("WIFI Error");               

                //DI
                var host = CreateHostBuilder().Build();
                // runs hosted service
                host.Run();
            }
            catch (Exception)
            {                
                ErrorBlink(ERROR_PIN);                
            }

            // Thread.Sleep(Timeout.Infinite);

            // Browse our samples repository: https://github.com/nanoframework/samples
            // Check our documentation online: https://docs.nanoframework.net/
            // Join our lively Discord community: https://discord.gg/gCyBu8T
        }

        public static IHostBuilder CreateHostBuilder() =>
            Host.CreateDefaultBuilder()
            .ConfigureServices(services =>
            {
                // configurations
                services.AddSingleton(typeof(VentilatorRunnerConfig), implementationFactory: provider =>
                {
                    return appConfiguration.VentilatorConfig;
                });
                
                services.AddSingleton(typeof(INetworkTimeService), typeof(NetworkTimeService));
                services.AddSingleton(typeof(IVentilatorRunner), typeof(VentilatorRunner));
                
                //main service infinite running
                services.AddHostedService(typeof(AppWorker));
            });

        private static AppConfiguration GetAppConfiguration()
        {
            var appConfiguration = new AppConfiguration();
            appConfiguration.WifiConfig.Password = "36214327";
            appConfiguration.WifiConfig.Ssid = "Strynclova";

            //intervals
            // pobezi kazdou hodinu
            appConfiguration.VentilatorConfig.Scheduling.WaitingTime = TimeSpan.FromMinutes(50);
            //appConfiguration.VentilatorConfig.Scheduling.WaitingTime = TimeSpan.FromSeconds(5);
            //delka behu
            appConfiguration.VentilatorConfig.Scheduling.RunningTime = TimeSpan.FromMinutes(10);
            //appConfiguration.VentilatorConfig.Scheduling.RunningTime = TimeSpan.FromSeconds(2);
            // from 9:00
            appConfiguration.VentilatorConfig.Scheduling.RunFrom = new DateTime(2000, 1, 1, 9, 0, 0);
            // to 22:00
            appConfiguration.VentilatorConfig.Scheduling.RunTo = new DateTime(2000, 1, 1, 22, 0, 0);
            appConfiguration.VentilatorConfig.PowerPin = 12;

            return appConfiguration;
        }

        private static void ErrorBlink(int errorPin) {
            //blink thriee times quickly
            using (GpioController s_GpioController = new GpioController())
            {
                using (GpioPin led = s_GpioController.OpenPin(errorPin, PinMode.Output))
                {
                    led.Write(PinValue.Low);

                    led.Write(PinValue.High);
                    Thread.Sleep(TimeSpan.FromMilliseconds(500));
                    led.Write(PinValue.Low);
                    Thread.Sleep(TimeSpan.FromMilliseconds(500));
                    led.Write(PinValue.High);
                    Thread.Sleep(TimeSpan.FromMilliseconds(500));
                    led.Write(PinValue.Low);
                    Thread.Sleep(TimeSpan.FromMilliseconds(500));
                    led.Write(PinValue.High);
                    led.Write(PinValue.Low);
                }                               
            }
        }
    }
}
