using nanoFramework.Json;
using System;
using System.Text;


namespace VentilatorController.Configurations
{
    public class ScheduleConfig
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
            //StringBuilder sb = new StringBuilder();
            //sb.AppendLine($"MainSwitchOnOff:{BoolToString(MainSwitchOnOff)}");
            
            //return sb.ToString();
            return JsonConvert.SerializeObject(this);
        }

        public static ScheduleConfig GetFromJson(string json)
        {
            return (ScheduleConfig)JsonConvert.DeserializeObject(json, typeof(ScheduleConfig));
        }
    }
}
