namespace VentilatorController.Business.Services
{
    public interface IVentilatorRunner
    {
        void Run();
        void Stop();

        bool IsRunning();
    }
}