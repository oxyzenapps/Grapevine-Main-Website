using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace oxyzenapp.App_Start
{
    public class ShowVersionCheck
    {
       public ShowVersionCheck()
        {
            _Version_Check = new List<Version_Check>();
        }
        public List<Version_Check> _Version_Check { get; set; }
    }
    public class Version_Check
    {
        public int version_id { get; set; }
        public string project_name { get; set; }
        public string version_name { get; set; }
        public string Creation_Date { get; set; }
    }
}