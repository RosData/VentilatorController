using System;


namespace VentilatorController.Business.Configurations
{
    public class WebServerLiveIndicatorGpioConfiguration
    {
        public int Pin { get; set; } = 2;

        /// <summary>
        /// In milliseconds
        /// </summary>
        public int BlinkDelay { get; set; } = 100;
    }
}
