using VentilatorController.Web;
using VentilatorController.Workers;

namespace VentilatorController.Managers
{
    public class WebServerManager : IWebServerManager
    {
        private readonly VentilatorWebServer ventilatorWebServer;
        private readonly WebServerLiveIndicatorWorker indicatorAppWorker;

        public WebServerManager(VentilatorWebServer ventilatorWebServer, WebServerLiveIndicatorWorker indicatorAppWorker)
        {
            this.ventilatorWebServer = ventilatorWebServer;
            this.indicatorAppWorker = indicatorAppWorker;
        }

        public bool Start()
        {
            if (!ventilatorWebServer.IsRunning() && ventilatorWebServer.Start())
            {
                // start blinking to indicate web live
                indicatorAppWorker.StartAsync(new System.Threading.CancellationToken());
                return true;
            }
            return false;
        }

        public void Stop()
        {
            ventilatorWebServer.Stop();
            ventilatorWebServer.Dispose();
            indicatorAppWorker.StopAsync(new System.Threading.CancellationToken());
        }
    }
}
