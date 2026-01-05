namespace VentilatorController.Business.Services
{
    public interface ISchedulingService
    {
        void Refresh();
        bool IsRunning();
        bool IsToStart();
        bool IsToStop();
        void Start();
        void Wait();

        bool IsMainOnOff();
    }
}