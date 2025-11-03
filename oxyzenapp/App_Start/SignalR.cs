using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Routing;
using Microsoft.AspNet.SignalR;
//[assembly: WebActivatorEx.PreApplicationStartMethod(typeof(oxyzenapp.App_Start.RegisterHubs), "Start")]
namespace oxyzenapp.App_Start
{
    public class SignalR : Hub
    {
        public void Hello()
        {
            Clients.All.hello();
        }
      
    }
}