using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace oxyzenapp.Models
{
    public static class XAuthConfig
    {
        public const string RedirectUri = "https://www.grapevine.work/Grapevine/Index.html?LoginFrom=X";
        //public const string RedirectUri = "http://localhost:58980/Grapevine/Index.html?LoginFrom=X";
        public const string AuthUrl = "https://twitter.com/i/oauth2/authorize";
        public const string TokenUrl = "https://api.twitter.com/2/oauth2/token";
        public const string Scopes = "tweet.read tweet.write users.read offline.access media.write"; // Adjust scopes as needed

    }

}