using System.Device.Gpio;
using VentilatorController.Business.Domain.Scheduling;
using VentilatorController.Business.Utils;

namespace VentilatorController.Business.Services
{
    public interface ISchedulingService
    {
        void AskScheduler();
        void Refresh();        

        event SchedulingEventHandler SchedulingEventOccurred;
    }

    public delegate void SchedulingEventHandler(object sender, SchedulingEventArgs e);
}