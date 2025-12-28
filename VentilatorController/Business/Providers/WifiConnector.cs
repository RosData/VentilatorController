using nanoFramework.Networking;
using System;
using System.Diagnostics;
using System.Threading;
using VentilatorController.Configurations;

namespace VentilatorController.Business.Providers
{
    public class WifiConnector
    {
        const int CONNECTION_TIMEOUT = 30000;

        private string ssid;
        private string password;

        public WifiConnector(WifiConfiguration wifiConfiguration)
        {
            this.ssid = wifiConfiguration.Ssid;
            this.password = wifiConfiguration.Password;
        }

        public bool ConnectWifi(int maxAttampts = 1)
        {
            return TryConnectSeveralTimes(maxAttampts);
        }

        private bool TryConnectSeveralTimes(int maxAttampts)
        {
            int attampts = 0;

            bool keepTrying = true;
            bool success = false;

            while (keepTrying)
            {
                using CancellationTokenSource cs = new(CONNECTION_TIMEOUT);

                success = WifiNetworkHelper.ConnectDhcp(ssid, password, requiresDateTime: false, token: cs.Token);
                if (!success)
                {
                    // Something went wrong, you can get details with the ConnectionError property:
                    Debug.WriteLine($"Can't connect to the network, error: {WifiNetworkHelper.Status}");
                    if (WifiNetworkHelper.HelperException != null)
                    {
                        Debug.WriteLine($"ex: {WifiNetworkHelper.HelperException}");
                    }
                }

                keepTrying = false;
            }

            return success;
        }
    }
}
