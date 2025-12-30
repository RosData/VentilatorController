using nanoFramework.WebServer;
using System;
using System.Collections;
using System.Diagnostics;
using System.Net;

namespace VentilatorController.Web
{
    public class VentilatorWebServer : IDisposable
    {
        private WebServer server;

        public VentilatorWebServer()
        {
            this.server = new WebServer(80, HttpProtocol.Http);

            // Add a handler for commands that are received by the server.
            server.CommandReceived += ServerCommandReceived;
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

            switch (request.HttpMethod)
            {
                case "GET":
                    
                    //response.ContentType = "text/html";
                    
                    responseString = GetMainHtml();

                    OutPutResponse(response, responseString);
                    break;

                case "POST":
                    try
                    {
                        if (urlParts.Length > 0 && urlParts[urlParts.Length - 1] == "restart")
                        {
                            OutPutResponse(response, "RESTART");
                        }

                        Debug.WriteLine($"request.InputStream: {request.InputStream.Length}");
                        Debug.WriteLine($"request.ContentLength64: {request.ContentLength64}");
                                              

                        OutPutResponse(response, $"url:{url}");
                    }
                    catch (Exception ex)
                    {
                        
                        
                        OutPutResponse(response, "ERROR");
                    }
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

        private string GetMainHtml()
        {
            return Resources.GetString(Resources.StringResources.main);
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
