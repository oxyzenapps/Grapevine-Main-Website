using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace oxyzenapp
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            routes.MapRoute(
               name: "AppBots",
               url: "GrapevineBots",
               defaults: new { controller = "workplace", action = "GrapevineApp" }
           );
            routes.MapRoute(
                name: "AppSalesDotNet",
                url: "GrapevineSalesDotNet",
                defaults: new { controller = "workplace", action = "GrapevineApp"}
            );
            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "workplace", action = "GrapevineLogin", id = UrlParameter.Optional }
            );
         
        }
    }
}