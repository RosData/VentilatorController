using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Device.Gpio;
using System.Diagnostics;
using System.Threading;
using VentilatorController.Business.Factories;
using VentilatorController.Business.Providers;
using VentilatorController.Business.Services;
using VentilatorController.Business.Utils;
using VentilatorController.Configurations;
using VentilatorController.Web;
using VentilatorController.Workers;

namespace VentilatorController
{
    public class Program
    {
        //not in appsettings.json, when error reading the resource we need to blink the error pin
        private static int ERROR_PIN = 14;             

        public static void Main()
        {
            Debug.WriteLine("Hello from nanoFramework!");            

            var wifiConfig = GetWifiConfiguration();

            try
            {
                //var appConfig = new AppConfigurationService().GetAppConfig(); // load appsettings.json from resources

                var pripojeno = new WifiConnector(wifiConfig).ConnectWifi();
                if (pripojeno == false) throw new Exception("WIFI Error");               

                //DI
                var host = CreateHostBuilder().Build();
                // runs hosted services
                host.Run();
            }
            catch (Exception)
            {                
                ErrorBlink(ERROR_PIN);                
            }            
        }

        public static IHostBuilder CreateHostBuilder() =>
            Host.CreateDefaultBuilder()
            .ConfigureServices(services =>
            {                       
                services.AddSingleton(typeof(INetworkTimeService), typeof(NetworkTimeService));
                services.AddSingleton(typeof(ITimeService), typeof(RctTimeService));
                services.AddSingleton(typeof(IRtcTimeTicker), typeof(RtcTimeTicker));
             

                services.AddSingleton(typeof(IVentilatorRunner), typeof(VentilatorRunner));
                services.AddSingleton(typeof(IAppConfigurationService), typeof(AppConfigurationService));                
                services.AddSingleton(typeof(IGpioControllerFactory), typeof(GpioControllerFactory));
                services.AddSingleton(typeof(ISchedulingService), typeof(SchedulingService));

                services.AddSingleton(typeof(VentilatorWebServer));
                services.AddSingleton(typeof(LiveIndicatorAppWorker));
                services.AddSingleton(typeof(KeepWebAliveAppWorker));
                
                // background services infinite running
                services.AddHostedService(typeof(AppWorker));
                services.AddHostedService(typeof(WebServerAppWorker));                
            });

        private static WifiConfiguration GetWifiConfiguration()
        {
            return new WifiConfiguration
            {
                Ssid = "Strynclova",
                Password = "36214327"
            };
        }

        private static void ErrorBlink(int errorPin) {
            //blink three times quickly
            int blinkCount = 3;

            using (GpioController s_GpioController = new GpioController())
            {
                using (GpioPin led = s_GpioController.OpenPin(errorPin, PinMode.Output))
                {
                    led.Write(PinValue.Low);

                    for (int i = 0; i < blinkCount; i++)
                    {
                        led.Toggle();
                        Thread.Sleep(TimeSpan.FromMilliseconds(500));                        
                    }

                    led.Write(PinValue.Low);

                    //led.Write(PinValue.High);
                    //Thread.Sleep(TimeSpan.FromMilliseconds(500));
                    //led.Write(PinValue.Low);
                    //Thread.Sleep(TimeSpan.FromMilliseconds(500));
                    //led.Write(PinValue.High);
                    //Thread.Sleep(TimeSpan.FromMilliseconds(500));
                    //led.Write(PinValue.Low);
                    //Thread.Sleep(TimeSpan.FromMilliseconds(500));
                    //led.Write(PinValue.High);
                    //led.Write(PinValue.Low);
                }                               
            }
        }
    }
}
