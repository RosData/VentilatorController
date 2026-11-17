namespace VentilatorController.Business.Configurations
{
    public class CustomPinWatcherConfiguration
    {
        public int InputGpio { get; set; }
        public int OutputGpio { get; set; }
        /// <summary>
        /// Miliseconds
        /// </summary>
        public int LongPressTimeout { get; set; }

        /// <summary>
        /// Timer callBack interval in miliseconds.
        /// </summary>
        public int TimePeriod { get; set; }
    }
}
