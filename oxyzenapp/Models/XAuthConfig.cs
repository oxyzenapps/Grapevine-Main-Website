using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace oxyzenapp.Models
{
    public static class XAuthConfig
    {
        public const string ClientId = "YTZzQW9BNy1Fbk8zd2k0cXFLNWI6MTpjaQ";
        public const string ClientSecret = "T0R3TcyRH9jWUbdbzB3XOHhWbyLo3QNJPqowt5OFkT9vq7z6Z1";
        public const string RedirectUri = "https://www.grapevine.work/Grapevine/Index.html?LoginFrom=X";
        //public const string RedirectUri = "http://localhost:58980/Grapevine/Index.html?LoginFrom=X";
        public const string AuthUrl = "https://twitter.com/i/oauth2/authorize";
        public const string TokenUrl = "https://api.twitter.com/2/oauth2/token";
        public const string Scopes = "tweet.read tweet.write users.read offline.access media.write"; // Adjust scopes as needed

    }

}