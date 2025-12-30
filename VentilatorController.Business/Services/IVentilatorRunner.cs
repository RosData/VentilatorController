namespace VentilatorController.Business.Services
{
    public interface IVentilatorRunner
    {
        void CleanUp();
        void RunWhenScheduled();
    }
}