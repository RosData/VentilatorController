using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using nanoFramework.Json;
using System;
using System.Device.Gpio;
using System.Diagnostics;
using System.Threading;
using VentilatorController.Business.Configurations;
using VentilatorController.Business.Factories;
using VentilatorController.Business.Services;
using VentilatorController.Business.Utils;
using VentilatorController.Business.Wireless;
using VentilatorController.Managers;
using VentilatorController.Web;
using VentilatorController.Workers;

namespace VentilatorController
{
    public class Program
    {
        //not in appsettings.json, when error reading the resource we need to blink the error pin
        private static int ERROR_PIN = 14;

        // Browse our samples repository: https://github.com/nanoframework/samples
        // Check our documentation online: https://docs.nanoframework.net/
        // Join our lively Discord community: https://discord.gg/gCyBu8T
        // when msbuild locks: Stop-Process -Id 5360 -Force

        public static void Main()
        {
            Debug.WriteLine("Hello from nanoFramework!");

            ErrorPinLow();

            try
            {                                                           
                //DI
                var host = CreateHostBuilder().Build();
                // runs hosted services
                host.Run();
            }
            catch (Exception)
            {                
                ErrorBlink();                
            }            
        }

        public static IHostBuilder CreateHostBuilder() =>
            Host.CreateDefaultBuilder()
            .ConfigureServices(services =>
            {
                //configurations
                services.AddSingleton(typeof(WebServerLiveIndicatorGpioConfiguration), implementationFactory: provider =>
                {
                    return GetAppConfig().WebServerLiveIndicatorGpioConfig;
                });
                services.AddSingleton(typeof(VentilatorGpioConfiguration), implementationFactory: provider =>
                {
                    return GetAppConfig().VentilatorGpioConfig;
                });
                services.AddSingleton(typeof(WifiAccesPointConfiguration), implementationFactory: provider =>
                {
                    return GetAppConfig().WifiAccesPointConfig;
                });
                services.AddSingleton(typeof(CustomPinWatcherConfiguration), implementationFactory: provider =>
                {
                    return GetAppConfig().CustomPinWatcherConfig;
                });
                services.AddSingleton(typeof(SchedulingWorkerConfiguration), implementationFactory: provider =>
                {
                    return GetAppConfig().SchedulingWorkerConfig;
                });
                

                services.AddTransient(typeof(INetworkTimeService), typeof(NetworkTimeService));
                services.AddTransient(typeof(IWirelessManager), typeof(WirelessManager));

                services.AddSingleton(typeof(ITimeService), typeof(RctTimeService));
                services.AddSingleton(typeof(IRtcTimeTicker), typeof(RtcTimeTicker));               
                services.AddSingleton(typeof(IVentilatorRunner), typeof(VentilatorRunner));
                services.AddSingleton(typeof(IAppConfigurationService), typeof(AppConfigurationFileService));                
                services.AddSingleton(typeof(IGpioControllerFactory), typeof(GpioControllerFactory));
                services.AddSingleton(typeof(IScheduler), typeof(Scheduler));
                services.AddSingleton(typeof(ISchedulingService), typeof(SchedulingService));
                services.AddTransient(typeof(ITriggerWatcher), typeof(CustomPinWatcher));

                services.AddSingleton(typeof(VentilatorWebServer));                
                services.AddSingleton(typeof(IWebServerManager), typeof(WebServerManager));

                //workers - BackgroundService
                services.AddSingleton(typeof(SchedulingWorker));
                services.AddSingleton(typeof(WebServerLiveIndicatorWorker));
                services.AddSingleton(typeof(SchedulingLiveIndicatorWorker));
                
                // background services starts automatically when the host is run
                services.AddHostedService(typeof(AppWorker));                       
            });        

        private static void ErrorBlink() {
            //blink three times quickly
            int blinkCount = 3;

            using (GpioController s_GpioController = new GpioController())
            {
                using (GpioPin led = s_GpioController.OpenPin(ERROR_PIN, PinMode.Output))
                {
                    led.Write(PinValue.Low);

                    for (int i = 0; i < blinkCount; i++)
                    {
                        led.Toggle();
                        Thread.Sleep(TimeSpan.FromMilliseconds(500));                        
                    }

                    led.Write(PinValue.Low);                    
                }                               
            }
        }

        private static void ErrorPinLow()
        {                    
            using (GpioController s_GpioController = new GpioController())
            {
                using (GpioPin led = s_GpioController.OpenPin(ERROR_PIN, PinMode.Output))
                {
                    led.Write(PinValue.Low);                    
                }
            }
        }

        /// <summary>
        /// Loading from /AppSettingsSource/appsettings.json resource file
        /// </summary>
        private static AppConfiguration appConfig;
        private static AppConfiguration GetAppConfig()
        {
            return appConfig ?? (appConfig = loadAppConfigFromResources());

            // local function
            AppConfiguration loadAppConfigFromResources()
            {
                string json = Resources.GetString(Resources.StringResources.appsettings);

                AppConfiguration config = (AppConfiguration)JsonConvert.DeserializeObject(json, typeof(AppConfiguration));

                return config;
            }
        }        
    }
}
