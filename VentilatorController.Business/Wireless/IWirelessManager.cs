using System;
using System.Text;
using VentilatorController.Business.Configurations;

namespace VentilatorController.Business.Wireless
{
    public interface IWirelessManager
    {
        bool ConnectOrSetAp(WifiAccesPointConfiguration pointConfiguration);
        void Disconnect();
        void SetWifiAp(WifiAccesPointConfiguration pointConfiguration);
        void DisableAp();
        bool SaveWifiConfiguration(string ssid, string password);
        string GetWifiSsid();
    }
}
