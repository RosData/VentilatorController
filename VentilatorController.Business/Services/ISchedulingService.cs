namespace VentilatorController.Business.Services
{
    public interface ISchedulingService
    {
        void Initialize();
        bool IsRunning();
        bool IsToStart();
        bool IsToStop();
        void Start();
        void Wait();
    }
}