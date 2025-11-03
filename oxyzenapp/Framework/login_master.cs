using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace oxyzenapp.Framework
{
    public class login_master
    {
        public int id { get; set; }
        public string applicant_id { get; set; }
        public string email { get; set; }
        public string mobile_no { get; set; }
        public string name { get; set; }
        public string password { get; set; }
        public string medium { get; set; }
        public string status { get; set; }
        public Nullable<System.DateTime> created_date { get; set; }
        public string gender { get; set; }
        public Nullable<System.DateTime> dob { get; set; }
        public string country_code { get; set; }
        public string fb_id { get; set; }
        public string lastname { get; set; }
        public string firstname { get; set; }
        public string fb_idapnaweekedn { get; set; }
    }
    public class loginInfo
    {
        public string name { get; set; }
        public string image { get; set; }
        public string DeviceID { get; set; }
        public string mobile_verified { get; set; }
        public string email_verified { get; set; }
        public string email { get; set; }
        public string mobile { get; set; }
        public string wishlistcount { get; set; }
        public string dob_verified { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string Address { get; set; }
        public string FeedChannelID { get; set; }
        public string EducationalDetail { get; set; }
        public string StatusText { get; set; }
        public string GoogleApiKey { get; set; }
        public string ContactID { get; set; }
        public string gender { get; set; }
        public string CDN_ROOT_PATH { get; set; }
        public string ffmpegpath { get; set; }
        public string CityID { get; set; }
        public string AndroidDeviceTokens { get; set; }
        public string AppleDeviceTokens { get; set; }
        public string FeedChannelStatusText { get; set; }

    }
}