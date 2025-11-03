using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OxyzenHomes.Models
{
    public class CityModel
    {
        public int CityID { get; set; }
        public int Status { get; set; }
        public string CityName { get; set; }
    }
    public class regionModel
    {
        public int region_id { get; set; }
        public string region_name { get; set; }
    }
    public class LocalityModel
    {
        public int locality_id { get; set; }
        public string locality_name { get; set; }
    }
    public class loginInfo1
    {
        public string name { get; set; }
        public string image { get; set; }
        public string mobile_verified { get; set; }
        public string email_verified { get; set; }
        public string email { get; set; }
        public string mobile { get; set; }
        public string wishlistcount { get; set; }
        public string dob_verified { get; set; }
        public string supportno { get; set; }
        public string gooleMapsApi { get; set; }
    }

}