using PubnubApi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using static Google.Apis.YouTube.v3.YouTubeService;
using Twilio.TwiML.Voice;

namespace oxyzenapp.Models
{
    public static class YouTubeAuthConfig
    {
        //public const string redirectUri = "http://localhost:58980/Grapevine/Index.html?LoginFrom=YouTube";
        public const string redirectUri = "https://www.grapevine.work/Grapevine/Index.html?LoginFrom=YouTube";
        public const string scope = "openid email profile https://www.googleapis.com/auth/youtube.upload";
        public const string responseType = "code";
        public const string accessType = "offline";
        public const string prompt = "consent";
    }

    public static class GoogleAuthConfig
    {
        //public const string redirectUri = "http://localhost:58980/workplace/GrapevineLogin?LoginFrom=Google";
        public const string redirectUri = "https://www.grapevine.work/workplace/GrapevineLogin?LoginFrom=Google";
        public const string scope = "openid email profile https://www.googleapis.com/auth/business.manage";
        public const string responseType = "code";
        public const string accessType = "offline";
        public const string prompt = "consent";
    }

    public static class GoogleProfileAuthConfig
    {
        //public const string redirectUri = "http://localhost:58980/Grapevine/Index.html?LoginFrom=Google";
        public const string redirectUri = "https://www.grapevine.work/Grapevine/Index.html?LoginFrom=Google";
        public const string scope = "openid email profile https://www.googleapis.com/auth/business.manage";
        public const string responseType = "code";
        public const string accessType = "offline";
        public const string prompt = "consent";
        
    }
}