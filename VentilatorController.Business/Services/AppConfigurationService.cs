using nanoFramework.Json;
using System.IO;
using VentilatorController.Business.Configurations;

namespace VentilatorController.Business.Services
{
    public class AppConfigurationService : IAppConfigurationService
    {
        // local disk on ESP32
        private const string ScheduleFileInternalPath = "I:\\schedulefileinternal.txt";

        private AppConfig appConfig;

        public AppConfig GetAppConfig()
        {            
            return appConfig ?? GetAppConfigInternal();
        }       

        public VentilatorRunnerConfiguration GetVentilatorRunnerConfig()
        {
            ScheduleConfig schedule = GetScheduleConfig();
            return new VentilatorRunnerConfiguration
            {
                PowerPin = GetAppConfig().VentilatorRunnerConfig.PowerPin,
                Scheduling = schedule
            };
        }       

        public ScheduleConfig GetScheduleConfig()
        {
            if (File.Exists(ScheduleFileInternalPath)) { 
                string json = File.ReadAllText(ScheduleFileInternalPath);
                return ScheduleConfig.GetFromJson(json);
            }

            return null;
        }

        public void SaveScheduleConfig(ScheduleConfig config)
        {
            string json = config.SaveToJson();
            File.WriteAllText(ScheduleFileInternalPath, json);
        }

        private AppConfig GetAppConfigInternal()
        {
            string json = Resources.GetString(Resources.StringResources.appsettings);

            AppConfig config = (AppConfig)JsonConvert.DeserializeObject(json, typeof(AppConfig));

            return config;
        }
    }
}
