using nanoFramework.WebServer;
using System;
using System.Collections;
using System.Diagnostics;
using System.Net;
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

        
        private void ServerCommandReceived(object source, WebServerEventArgs e)
        {
            var url = e.Context.Request.RawUrl;
            string[] urlParts = url.Split('/');

            Debug.WriteLine($"Command received: {url}, Method: {e.Context.Request.HttpMethod}");

            string responseString = string.Empty;
            string message;
            var request = e.Context.Request;
            var response = e.Context.Response;

            response.ContentType = "text/html";
            
            switch (request.HttpMethod)
            {
                case "GET":

                    if (urlParts.Length > 0 && urlParts[urlParts.Length - 1] == "wifi")
                    {
                        responseString = GetHtml(Resources.StringResources.wifi_set_up);
                        
                    }
                    else
                    {
                        responseString = GetHtml(Resources.StringResources.main);
                        var config = appConfigurationService.GetScheduleConfigOrDefault();

                        responseString = CustomHtmlHelper.ReplaceMessage(responseString, "");
                        responseString = CustomHtmlHelper.ReplaceParameters(responseString, config);
                    }

                    
                    OutPutResponse(response, responseString);
                    break;

                case "POST":
                    
                    try
                    {                        
                        if (urlParts.Length > 0 && urlParts[urlParts.Length - 1] == "wifi")
                        {
                            //schedulingService.Refresh();
                            // wifi html
                            responseString = GetHtml(Resources.StringResources.wifi_set_up);
                        }
                        else
                        {
                            responseString = GetHtml(Resources.StringResources.main);

                            int contentLength = (int)request.ContentLength64;
                            Hashtable form = CustomHtmlHelper.ParseFormUrlEncoded(request.InputStream, contentLength);                                               

                            var scheduleConfig = CustomHtmlHelper.ToScheduleConfig(form);                            

                            // save
                            appConfigurationService.SaveScheduleConfig(scheduleConfig);
                            
                            // to apply
                            schedulingService.Refresh();

                            responseString = CustomHtmlHelper.ReplaceMessage(responseString, GetSuccessMsg());
                            responseString = CustomHtmlHelper.ReplaceParameters(responseString, scheduleConfig);

                            //OutPutResponse(response, responseString);
                        }                            
                    }
                    catch (Exception ex)
                    {
                        string errorMsg = $"Chyba:{ex}";
                        responseString = CustomHtmlHelper.ReplaceMessage(responseString, errorMsg, isError: true);
                       // OutPutResponse(response, responseString);
                    }

                    OutPutResponse(response, responseString);

                    break;
            }           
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
