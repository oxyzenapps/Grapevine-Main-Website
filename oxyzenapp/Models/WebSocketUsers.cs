using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;

namespace oxyzenapp.Models
{
    public class WebSocketUsers
    {
        public WebSocketUsers()
        {

        }
        public int ProcessID { get; set; }
        public Process process { get; set; }
        public string ObjectID { get; set; }
    }

    public class HereNow
    {
        public List<Channels> _Channels { get; set; }

    }
    public class Channel
    {
        public string name { get; set; }
        public int occupancy { get; set; }
        public List<occupants> occupants { get;set;}

    }
    public class occupants
    {
        public string state { get; set; }
        public string uuid { get; set; }
    }
    public class Channels
    {

    }
    //public class Root
    //{
    //    public int totalchannels { get; set; }
    //    public string totalOccupancy { get; set; }
    //    public List<Channels> Channels { get; set; }
    //}
}