using System.Device.Gpio;
using VentilatorController.Business.Domain.Scheduling;
using VentilatorController.Business.Utils;

namespace VentilatorController.Business.Services
{
    public interface ISchedulingService
    {
        void Run();
        void Refresh();
        void Stop();

        event SchedulingEventHandler SchedulingEventOccurred;
    }

    public delegate void SchedulingEventHandler(object sender, SchedulingEventArgs e);
}