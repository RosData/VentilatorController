using nanoFramework.WebServer;
using System;
using System.Collections;
using System.Diagnostics;
using System.Net;
using VentilatorController.Business.Configurations;
using VentilatorController.Business.Services;
using VentilatorController.Web.Helpers;

namespace VentilatorController.Web
{
    public class VentilatorWebServer : IDisposable
    {
        private readonly WebServer server;
        private readonly IAppConfigurationService appConfigurationService;
        private readonly ISchedulingService schedulingService;

        public VentilatorWebServer(IAppConfigurationService appConfigurationService, ISchedulingService deviceService)
        {
            this.server = new WebServer(80, HttpProtocol.Http);
            this.appConfigurationService = appConfigurationService;

            // Add a handler for commands that are received by the server.
            server.CommandReceived += ServerCommandReceived;
            this.schedulingService = deviceService;
        }

        public bool Start() { return this.server.Start(); }

        public void Stop() {  this.server.Stop(); }

        // Browse our samples repository: https://github.com/nanoframework/samples
        // Check our documentation online: https://docs.nanoframework.net/
        // Join our lively Discord community: https://discord.gg/gCyBu8T

        private void ServerCommandReceived(object source, WebServerEventArgs e)
        {
            var url = e.Context.Request.RawUrl;
            string[] urlParts = url.Split('/');

            Debug.WriteLine($"Command received: {url}, Method: {e.Context.Request.HttpMethod}");

            string responseString;
            string message;
            var request = e.Context.Request;
            var response = e.Context.Response;

            response.ContentType = "text/html";
            responseString = GetMainHtml();

            switch (request.HttpMethod)
            {
                case "GET":

                    if (urlParts.Length > 0 && urlParts[urlParts.Length - 1] == "health")
                    {
                        response.StatusCode = 204;
                        break;
                    }

                    var config = LoadScheduleConfigOrDefault();
                   
                    responseString = CustomHtmlHelper.ReplaceMessage(responseString, "");                    
                    responseString = CustomHtmlHelper.ReplaceParameters(responseString, config);

                    OutPutResponse(response, responseString);
                    break;

                case "POST":
                    
                    try
                    {                        
                        if (urlParts.Length > 0 && urlParts[urlParts.Length - 1] == "restart")
                        {
                            schedulingService.Refresh();                            
                        }
                        else
                        {
                            int contentLength = (int)request.ContentLength64;
                            Hashtable form = CustomHtmlHelper.ParseFormUrlEncoded(request.InputStream, contentLength);                                               

                            var scheduleConfig = CustomHtmlHelper.ToScheduleConfig(form);                            

                            // save
                            appConfigurationService.SaveScheduleConfig(scheduleConfig);
                            
                            // to apply
                            schedulingService.Refresh();

                            responseString = CustomHtmlHelper.ReplaceMessage(responseString, GetSuccessMsg());
                            responseString = CustomHtmlHelper.ReplaceParameters(responseString, scheduleConfig);

                            OutPutResponse(response, responseString);
                        }                            
                    }
                    catch (Exception ex)
                    {
                        string errorMsg = $"Chyba:{ex}";
                        responseString = CustomHtmlHelper.ReplaceMessage(responseString, errorMsg, isError: true);
                        OutPutResponse(response, responseString);
                    }
                    break;

            }           
        }

        private ScheduleConfig LoadScheduleConfigOrDefault()
        {
            var config = appConfigurationService.GetScheduleConfig();
            return config?? new ScheduleConfig();
        }

        static void OutPutResponse(HttpListenerResponse response, string responseString)
        {
            var responseBytes = System.Text.Encoding.UTF8.GetBytes(responseString);
            OutPutByteResponse(response, System.Text.Encoding.UTF8.GetBytes(responseString));
        }
        static void OutPutByteResponse(HttpListenerResponse response, Byte[] responseBytes)
        {
            response.ContentLength64 = responseBytes.Length;
            response.OutputStream.Write(responseBytes, 0, responseBytes.Length);
        }

        private string GetMainHtml()
        {
            return Resources.GetString(Resources.StringResources.main);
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
