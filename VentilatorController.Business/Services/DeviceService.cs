using nanoFramework.Runtime.Native;

namespace VentilatorController.Business.Services
{
    public class DeviceService : IDeviceService
    {
        public void RebootDevice()
        {
            Power.RebootDevice();
        }
    }
}
