using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;
using Tweetinvi.Core.Models.Properties;

namespace oxyzenapp.Models
{
    public class InstagramService
    {
        private readonly HttpClient _httpClient;
        private readonly string _clientId = "1015430783715326";
        //private readonly string _clientId = "860265559611233";
        private readonly string _clientSecret = "fc0ebb1a22ee60e468fd058575eb6eea";
        private readonly string _redirectUri = "https://www.grapevine.work/Grapevine/Index.html";

        public InstagramService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public string GetLoginUrl()
        {
            //return $"https://www.facebook.com/v18.0/dialog/oauth?client_id={_clientId}&redirect_uri={_redirectUri}&scope=pages_show_list,instagram_business_basic,instagram_business_manage_messages,instagram_business_manage_comments,instagram_business_manage_insights,instagram_content_publish&response_type=code&state=LoginFrom%3DInstagram";
            return $"https://www.instagram.com/oauth/authorize?force_reauth=true&state=LoginFrom%3DInstagram&client_id={_clientId}&redirect_uri={_redirectUri}&scope=instagram_business_basic%2Cinstagram_business_manage_messages%2Cinstagram_business_manage_comments%2Cinstagram_business_content_publish%2Cinstagram_business_manage_insights&response_type=code";
            //return $"https://api.instagram.com/oauth/authorize?client_id={_clientId}&redirect_uri={_redirectUri}&scope=user_profile,user_media&response_type=code";
        }


        public async Task<string> GetAccessTokenAsync(string code)
        {
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            var values = new Dictionary<string, string>
        {
            { "client_id", _clientId },
            { "client_secret", _clientSecret },
            { "grant_type", "authorization_code" },
            { "redirect_uri", _redirectUri },
            { "code", code }
        };

            var response = await _httpClient.PostAsync("https://www.instagram.com/oauth/access_token", new FormUrlEncodedContent(values));
            var content = await response.Content.ReadAsStringAsync();
            return content;
            //var json = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(content);
            //return json["access_token"].GetString();
        }

        public async Task<string> GetUserIdAsync(string accessToken)
        {
            var response = await _httpClient.GetAsync($"https://graph.instagram.com/me?fields=id,username&access_token={accessToken}");
            var content = await response.Content.ReadAsStringAsync();

            var json = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(content);
            return json["id"].GetString();
        }

        

        // Instagram Messaging is limited to approved apps with Business Messaging access
    }

}