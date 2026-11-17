using nanoFramework.Runtime.Native;
using nanoFramework.WebServer;
using System;
using System.Collections;
using System.Diagnostics;
using System.Net;
using System.Threading;
using VentilatorController.Business.Services;
using VentilatorController.Business.Wireless;
using VentilatorController.Web.Helpers;

namespace VentilatorController.Web
{
    public class VentilatorWebServer : IDisposable
    {
        private readonly WebServer server;
        private readonly IAppConfigurationService appConfigurationService;
        private readonly ISchedulingService schedulingService;
        private readonly IWirelessManager wirelessManager;

        private bool isRunning = false;

        public VentilatorWebServer(
            IAppConfigurationService appConfigurationService, 
            ISchedulingService deviceService,
            IWirelessManager wirelessManager)
        {
            this.server = new WebServer(80, HttpProtocol.Http);
            this.appConfigurationService = appConfigurationService;

            // Add a handler for commands that are received by the server.
            server.CommandReceived += ServerCommandReceived;
            this.schedulingService = deviceService;
            this.wirelessManager = wirelessManager;
        }

        public bool Start() { 
            isRunning = true;
            return this.server.Start(); 
        }

        public void Stop() { 
            isRunning = false;
            this.server.Stop(); 
        }

        public bool IsRunning()
        {
            return isRunning;
        }

        private void ServerCommandReceived(object source, WebServerEventArgs e)
        {
            string wifiPath = "wifi";
            string schedulerPath = "scheduler";

            var url = e.Context.Request.RawUrl;
            string[] urlParts = url.Split('/');

            Debug.WriteLine($"Command received: {url}, Method: {e.Context.Request.HttpMethod}");

            string responseString = string.Empty;            
            var request = e.Context.Request;
            var response = e.Context.Response;            

            response.ContentType = "text/html";
            
            switch (request.HttpMethod)
            {                
                case "GET":

                    string ssidGet = wirelessManager.GetWifiSsid();                    

                    if (urlParts.Length > 1 && urlParts[urlParts.Length - 1] == wifiPath)
                    {
                        responseString = GetHtml(Resources.StringResources.wifi_set_up);
                        responseString = CustomHtmlHelper.ReplacePlaceholder(responseString, "{ssid}", ssidGet);
                        response.StatusCode = (int)HttpStatusCode.OK;
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(ssidGet))
                        {
                            response.RedirectLocation = $"/{wifiPath}";
                            response.StatusCode = (int)HttpStatusCode.Redirect;
                        }
                        else
                        {
                            responseString = GetHtml(Resources.StringResources.main);
                            var config = appConfigurationService.GetScheduleConfigOrDefault();
                            responseString = CustomHtmlHelper.ReplaceParameters(responseString, config);
                            response.StatusCode = (int)HttpStatusCode.OK;
                        }
                    }
                     
                    OutPutResponse(response, responseString);
                    break;

                case "POST":

                    int contentLength = (int)request.ContentLength64;
                    Hashtable formHashPars = CustomHtmlHelper.ParseFormUrlEncoded(request.InputStream, contentLength);

                    try
                    {
                        if (urlParts.Length > 1 && urlParts[urlParts.Length - 1] == "reboot")
                        {
                            responseString = "Rebooting - going offline";                            

                            // Disable the Soft AP
                            wirelessManager.DisableAp();
                            Thread.Sleep(200);
                            Power.RebootDevice();
                        }
                        else if (urlParts.Length > 0 && urlParts[urlParts.Length - 1] == wifiPath)
                        {                            
                            // wifi html
                            responseString = GetHtml(Resources.StringResources.wifi_set_up);
                            string ssid = (string)formHashPars["ssid"];
                            string password = (string)formHashPars["password"];
                            bool success = wirelessManager.SaveWifiConfiguration(ssid, password);

                            string msg = success ? Resources.GetString(Resources.StringResources.msgSuccess) : $"Chyba:wifi";
                            responseString = CustomHtmlHelper.ReplaceMessage(responseString, msg, isError: !success);
                            if (success)
                            {
                                responseString = CustomHtmlHelper.ReplacePlaceholder(responseString, "{ssid}", ssid);
                            }                            
                        }
                        else
                        {
                            responseString = GetHtml(Resources.StringResources.main);
                                                        
                            var scheduleConfig = CustomHtmlHelper.ToScheduleConfig(formHashPars);                            

                            // save
                            appConfigurationService.SaveScheduleConfig(scheduleConfig);
                            
                            // to apply
                            schedulingService.Refresh();

                            responseString = CustomHtmlHelper.ReplaceMessage(responseString, GetSuccessMsg());
                            responseString = CustomHtmlHelper.ReplaceParameters(responseString, scheduleConfig);                            
                        }                            
                    }
                    catch (Exception ex)
                    {
                        string errorMsg = $"Chyba:{ex}";
                        responseString = CustomHtmlHelper.ReplaceMessage(responseString, errorMsg, isError: true);                       
                    }

                    OutPutResponse(response, responseString);

                    break;
            }

            response.Close();
        }
                

        static void OutPutResponse(HttpListenerResponse response, string responseString)
        {
            var responseBytes = System.Text.Encoding.UTF8.GetBytes(responseString);
            response.ContentLength64 = responseBytes.Length;
            response.OutputStream.Write(responseBytes, 0, responseBytes.Length);            
        }        

        private string GetHtml(Resources.StringResources id)
        {
            return Resources.GetString(id);
        }

        private string GetSuccessMsg()
        {
            return Resources.GetString(Resources.StringResources.msgSuccess);
        }

        public void Dispose()
        {
            if (this.server != null)
            {
                this.server.Dispose();
            }
        }
    }
}
