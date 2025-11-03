using oxyzenapp.Models;
using Microsoft.Web.WebSockets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace oxyzenapp
{
    /// <summary>
    /// Summary description for GrapevineConnectionSocket
    /// </summary>
    public class webSocketServer : IHttpHandler
    {

        List<MicrosoftWebSockets> _MicrosoftWebSockets = new List<MicrosoftWebSockets>();

        public void ProcessRequest(HttpContext context)
        {
            if (context.IsWebSocketRequest)
            {
                context.AcceptWebSocketRequest(new MicrosoftWebSockets());
            }
            else
            {
                context.Response.ContentType = "text/plain";
                context.Response.Write("Just Simple and test text response");
                context.Response.End();
            }
          
        }

        public bool IsReusable
        {
            get
            {
                return false;
            }
        }
    }
}