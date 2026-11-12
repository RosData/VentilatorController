namespace VentilatorController.Business.Services
{
    public interface IScheduler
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