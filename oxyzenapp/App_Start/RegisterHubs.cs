using System.Web;
using System.Web.Routing;
using Microsoft.AspNet.SignalR;

[assembly: WebActivatorEx.PreApplicationStartMethod(typeof(oxyzenapp.App_Start.RegisterHubs), "Start")]

namespace oxyzenapp.App_Start
{
    public static class RegisterHubs
    {
        public static void Start()
        {
            // Register the default hubs route: ~/signalr/hubs
            
           // RouteTable.Routes.MapHubs();
        }
    }
}