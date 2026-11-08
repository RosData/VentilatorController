using System.IO;
using VentilatorController.Business.Configurations;

namespace VentilatorController.Business.Services
{
    // ESP32 has a local disk, so we can use a file to store the schedule configuration
    public class AppConfigurationFileService : IAppConfigurationService
    {
        // local disk on ESP32
        private const string ScheduleFileInternalPath = "I:\\schedulefileinternal.txt";                               

        public ScheduleConfiguration GetScheduleConfigOrDefault()
        {
            if (File.Exists(ScheduleFileInternalPath)) { 
                string json = File.ReadAllText(ScheduleFileInternalPath);
                return ScheduleConfiguration.GetFromJson(json);
            }

            return new ScheduleConfiguration();
        }

        public void SaveScheduleConfig(ScheduleConfiguration config)
        {
            string json = config.SaveToJson();
            File.WriteAllText(ScheduleFileInternalPath, json);
        }       
    }
}
