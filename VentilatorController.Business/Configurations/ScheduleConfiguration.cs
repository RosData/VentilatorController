using nanoFramework.Json;
using System;

namespace VentilatorController.Business.Configurations
{
    public class ScheduleConfiguration
    {
        /// <summary>
        /// When true -> run according conditions, false -> Off
        /// </summary>
        public bool MainSwitchOnOff { get; set; } = false;

        /// <summary>
        /// When trrue ignore the scheduling and run
        /// </summary>
        public bool AlwaysRunning { get; set; } = false;

        public DateTime RunFrom { get; set; }

        public DateTime RunTo { get; set; }

        public TimeSpan RunningTime { get; set; }

        // each hour, minute etc
        public TimeSpan WaitingTime { get; set; }

        public string SaveToJson()
        {
            return JsonConvert.SerializeObject(this);
        }

        public static ScheduleConfiguration GetFromJson(string json)
        {
            return (ScheduleConfiguration)JsonConvert.DeserializeObject(json, typeof(ScheduleConfiguration));
        }
    }
}
