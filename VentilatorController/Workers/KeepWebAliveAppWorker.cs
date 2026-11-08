using Microsoft.Extensions.Hosting;
using System;
using System.Net;
using System.Net.NetworkInformation;
using System.Threading;

namespace VentilatorController.Workers
{
    ///// <summary>
    ///// Tohle nepouziju, web server pobeyi jen kdyz bude WiFiAPMode.
    ///// </summary>
    //public class KeepWebAliveAppWorker : BackgroundService
    //{        
    //    private IPAddress serverAddress;
    //    private String healthCheckUrl;

    //    public override void StartAsync(CancellationToken cancellationToken)
    //    {
    //        serverAddress = IPGlobalProperties.GetIPAddress();
    //        healthCheckUrl = String.Concat("http://", serverAddress, "/health");

    //        // creates thread
    //        base.StartAsync(cancellationToken);
    //    }

    //    protected override void ExecuteAsync(CancellationToken stoppingToken)
    //    {            
    //        while (!stoppingToken.IsCancellationRequested)
    //        {
    //            using var httpWebRequest = (HttpWebRequest)WebRequest.Create(healthCheckUrl);
    //            httpWebRequest.Method = "GET";
    //            using var httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();

    //            Thread.Sleep(TimeSpan.FromSeconds(10));
    //        }
    //    }       
    //}
}
