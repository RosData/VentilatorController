namespace VentilatorController.Business.Configurations
{
    public class SchedulingWorkerConfiguration
    {
        public int Pin { get; set; }        

        /// <summary>
        /// In milliseconds
        /// </summary>
        public int ScanInterval { get; set; }
    }
}
