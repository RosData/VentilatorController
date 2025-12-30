using System;
using System.IO;
using System.Text;
using VentilatorController.Business.Configurations;

namespace VentilatorController.Business.Services
{
    public class AppConfigurationService : IAppConfigurationService
    {
        private const string ScheduleFileInternalPath = "I:\\schedulefileinternal.txt";

        public VentilatorRunnerConfig GetVentilatorRunnerConfig()
        {
            ScheduleConfig schedule = GetScheduleConfig();
            return new VentilatorRunnerConfig
            {
                PowerPin = 12,
                Scheduling = schedule
            };
        }

        //public void SaveVentilatorRunnerConfig(VentilatorRunnerConfig config)
        //{
        //    SaveScheduleConfig(config.Scheduling);
        //}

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
