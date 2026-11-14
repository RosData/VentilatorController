using System;


namespace VentilatorController.Business.Configurations
{
    public class WebServerLiveIndicatorGpioConfiguration
    {
        public int Pin { get; set; }

        /// <summary>
        /// In milliseconds diode High time, when blinking
        /// </summary>
        public int LightDelay { get; set; }

        /// <summary>
        /// In milliseconds diode low before High time, when blinking
        /// </summary>
        public int BetweenLightDelay { get; set; }

        /// <summary>
        /// In milliseconds
        /// </summary>
        public int BlinkDelay { get; set; }
    }
}
