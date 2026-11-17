using System;
using VentilatorController.Business.Configurations;

namespace VentilatorController.Business.Wireless
{
    /// <summary>
    /// Wraps two static classes Wireless80211 and WirelessAP.
    /// Manages conenction to Wifi or sets the Access Point mode.
    /// </summary>
    public class WirelessManager : IWirelessManager
    {
        public bool ConnectOrSetAp(WifiAccesPointConfiguration pointConfiguration)
        {
            return Wireless80211.ConnectOrSetAp(pointConfiguration);
        }

        public void Disconnect()
        {
            Wireless80211.Disconnect();
        }

        public void SetWifiAp(WifiAccesPointConfiguration pointConfiguration)
        {
            WirelessAP.SetWifiAp(pointConfiguration);
        } 

        public void DisableAp()
        {
            WirelessAP.Disable();
        }

        public bool SaveWifiConfiguration(string ssid, string password)
        {
            return Wireless80211.Configure(ssid, password);
        }

        public string GetWifiSsid()
        {
            var config = Wireless80211.GetConfiguration();
            return config == null ? string.Empty : config.Ssid;
        }
    }
}
