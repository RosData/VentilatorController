namespace VentilatorController.Business.Services
{
    public interface ISchedulingService
    {
        void Run();
        void Refresh();
        void Stop();
    }
}