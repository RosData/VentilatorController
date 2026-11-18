namespace VentilatorController.Managers
{
    public interface IWebServerManager
    {
        bool Start();
        void Stop();
    }
}