using System;
using System.Text;
using VentilatorController.Business.Configurations;

namespace VentilatorController.Business.Wireless
{
    public interface IWirelessConnector
    {
        bool ConnectOrSetAp(WifiAccesPointConfiguration pointConfiguration);
        void Disconnect();
    }
}
