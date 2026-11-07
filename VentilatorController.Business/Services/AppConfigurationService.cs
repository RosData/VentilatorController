using nanoFramework.Json;
using System.IO;
using VentilatorController.Business.Configurations;

namespace VentilatorController.Business.Services
{
    public class AppConfigurationService : IAppConfigurationService
    {
        // local disk on ESP32
        private const string ScheduleFileInternalPath = "I:\\schedulefileinternal.txt";

        public AppConfig GetAppConfig()
        {
            string json = Resources.GetString(Resources.StringResources.appsettings);

            AppConfig config = (AppConfig)JsonConvert.DeserializeObject(json, typeof(AppConfig));

            return config;
        }       

        public VentilatorRunnerConfig GetVentilatorRunnerConfig()
        {
            ScheduleConfig schedule = GetScheduleConfig();
            return new VentilatorRunnerConfig
            {
                PowerPin = 12,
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
    }
}
