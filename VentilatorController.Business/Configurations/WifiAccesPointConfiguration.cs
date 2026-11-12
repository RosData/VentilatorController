using System;
using System.Text;

namespace VentilatorController.Business.Configurations
{
    public class WifiAccesPointConfiguration
    {
        /// <summary>
        /// IP address of web server
        /// </summary>
        public string SoftApIP { get; set; }

        /// <summary>
        /// Gets or sets the SSID of the Soft AP.
        /// </summary>
        public string SoftApSsid { get; set; }
    }
}
