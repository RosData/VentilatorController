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
            return new AppConfig
            {
                VentilatorRunner = GetVentilatorRunnerConfig(),
                LiveIndicatorConfig = new LiveIndicatorConfiguration
                {
                    Pin = 2,
                    BlinkDelay = 100
                }
            };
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
