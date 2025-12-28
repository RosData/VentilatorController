using System;

namespace VentilatorController.Business.Services
{
    public interface INetworkTimeService
    {
        DateTime GetNetworkLocalTime();
    }
}
