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
        public const string clientId = "658878703943-h27gt1eibf8q1btncbv7kc58fk2mbkb8.apps.googleusercontent.com";
        //public const string redirectUri = "http://localhost:58980/Grapevine/Index.html?LoginFrom=YouTube";
        public const string redirectUri = "https://www.grapevine.work/Grapevine/Index.html?LoginFrom=YouTube";
        public const string scope = "openid email profile https://www.googleapis.com/auth/youtube.upload";
        public const string responseType = "code";
        public const string accessType = "offline";
        public const string prompt = "consent";
        public const string clientSecret = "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";
    }

    public static class GoogleAuthConfig
    {
        public const string clientId = "658878703943-h27gt1eibf8q1btncbv7kc58fk2mbkb8.apps.googleusercontent.com";
        //public const string redirectUri = "http://localhost:58980/workplace/GrapevineLogin?LoginFrom=Google";
        public const string redirectUri = "https://www.grapevine.work/workplace/GrapevineLogin?LoginFrom=Google";
        public const string scope = "openid email profile https://www.googleapis.com/auth/business.manage";
        public const string responseType = "code";
        public const string accessType = "offline";
        public const string prompt = "consent";
        public const string clientSecret = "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";
    }

    public static class GoogleProfileAuthConfig
    {
        public const string clientId = "658878703943-h27gt1eibf8q1btncbv7kc58fk2mbkb8.apps.googleusercontent.com";
        //public const string redirectUri = "http://localhost:58980/Grapevine/Index.html?LoginFrom=Google";
        public const string redirectUri = "https://www.grapevine.work/Grapevine/Index.html?LoginFrom=Google";
        public const string scope = "openid email profile https://www.googleapis.com/auth/business.manage";
        public const string responseType = "code";
        public const string accessType = "offline";
        public const string prompt = "consent";
        public const string clientSecret = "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";
    }
}