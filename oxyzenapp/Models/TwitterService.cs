using Google.Apis.Auth.OAuth2;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace oxyzenapp.Models
{
    public class TwitterService
    {
        private const string clientId = "t8ZrnEB93CrTaK4yoJ3f3NOiE";
        private const string clientSecret = "olj4uqfsYZWpmQicBWJRJNk0o3XldQS6sT5gBr1irgPtrefIkL";
        //private const string CallbackUrl = "http://localhost:58980/Grapevine/Index.html?LoginFrom=X";
        private const string CallbackUrl = "https://www.grapevine.work/Grapevine/Index.html?LoginFrom=X";


        public async Task<JObject> RefreshAccessTokenAsync(string refreshToken)
        {
            using (var client = new HttpClient())
            {
                string authHeader = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{clientId}:{clientSecret}"));
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", authHeader);

                var requestUrl = $"https://zoom.us/oauth/token?grant_type=refresh_token&refresh_token={refreshToken}";
                var response = await client.PostAsync(requestUrl, null);

                string responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Error: {response.StatusCode}");
                    Console.WriteLine(responseContent);
                    throw new Exception("Failed to refresh access token");
                }

                return JObject.Parse(responseContent);
            }
        }
    }
}