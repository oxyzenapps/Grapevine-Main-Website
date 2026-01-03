using Google.Apis.Auth.OAuth2;
using Newtonsoft.Json.Linq;
using OxyzenHomes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Tweetinvi.Core.Events;

namespace oxyzenapp.Models
{
    public class ZoomService
    {
        private readonly string _redirectUri = "https://www.grapevine.work/Grapevine/Index.html?LoginFrom=Zoom";
        private readonly HttpClient _http = new HttpClient();
        private ConnnectionMaster con = new ConnnectionMaster();

        public string GetLoginUrl(string _clientId)
        {
            var loginUrl =
                $"https://zoom.us/oauth/authorize?response_type=code&client_id={_clientId}&redirect_uri={_redirectUri}";

            return loginUrl;
        }

        public async Task<string> GetAccessTokenAsync(string authCode,string _clientId,string _clientSecret)
        {
            using (var client = new HttpClient())
            {
                // Prepare Basic Auth header
                string authHeader = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_clientId}:{_clientSecret}"));
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", authHeader);

                // Build URL with query params
                var url = $"https://zoom.us/oauth/token?grant_type=authorization_code&code={authCode}&redirect_uri={Uri.EscapeDataString(_redirectUri)}";

                // Send POST
                var response = await client.PostAsync(url, null);
                string content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Error: {response.StatusCode}");
                    Console.WriteLine(content);
                    throw new Exception("Failed to retrieve access token from Zoom.");
                }

                // Parse and return JSON
                return content;
            }
        }

        public async Task<string> GetZoomUserAsync(string accessToken)
        {
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", accessToken);

                var response = await client.GetAsync("https://api.zoom.us/v2/users/me");
                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Error: {response.StatusCode}");
                    Console.WriteLine(content);
                    throw new Exception("Failed to retrieve user details from Zoom.");
                }

                return content;
            }
        }

        public async Task<string> RefreshAccessTokenAsync(string refreshToken,string _clientId,string _clientSecret)
        {
            using (var client = new HttpClient())
            {
                // 1️⃣ Encode client credentials in Base64
                string credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_clientId}:{_clientSecret}"));
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);

                // 2️⃣ Build URL
                string url = $"https://zoom.us/oauth/token?grant_type=refresh_token&refresh_token={refreshToken}";

                // 3️⃣ Make POST request (Zoom expects no JSON body)
                var response = await client.PostAsync(url, null);
                string content = await response.Content.ReadAsStringAsync();
                var json = JObject.Parse(content);
                string accessToken = json["access_token"]?.ToString();
                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Error: {response.StatusCode}");
                    Console.WriteLine(content);
                    throw new Exception("Failed to refresh Zoom access token");
                }
                if (string.IsNullOrEmpty(accessToken))
                    throw new Exception("Access token not found in Zoom response.");
                // 4️⃣ Parse and return response JSON
                return accessToken;
            }
        }
        public string GetClientSecrets(string Social_Media_Id)
        {
            string result = "";
            DataTable dt = con.GetRecordWithDataTable("select AppSecret,APPID from Websites_SocialMedia_ID where website_id=9 and Social_Media_Id='" + Social_Media_Id + "' ");
            if (dt.Rows.Count > 0)
            {
                result = dt.Rows[0]["APPID"].ToString() + "|" + dt.Rows[0]["AppSecret"].ToString();
            }
            return result;
        }
        public async Task<string> CreateZoomMeetingAsync(string refreshAccessToken, string start_time, string topic,string duration,string mpassword)
        {
            string result = GetClientSecrets("26");
            string _appId = "";
            string _appSecret = "";
            if (!string.IsNullOrEmpty(result))
            {
                var arr = result.Split('|');
                _appId = arr[0];
                _appSecret = arr[1];
            }
            string accessToken = await RefreshAccessTokenAsync(refreshAccessToken, _appId, _appSecret);
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", accessToken);

                var body = new
                {
                    topic = topic,
                    type = 2, // 2 = Scheduled meeting
                    start_time = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-ddTHH:mm:ssZ"),
                    duration = int.Parse(duration),
                    timezone = "UTC",
                    password = mpassword, // 👈 meeting password
                    settings = new
                    {
                        join_before_host = false,
                        waiting_room = true,
                        approval_type = 0,
                        encryption_type = "enhanced_encryption"
                    }
                };

                var jsonBody = new StringContent(
                    Newtonsoft.Json.JsonConvert.SerializeObject(body),
                    Encoding.UTF8,
                    "application/json"
                );

                var response = await client.PostAsync("https://api.zoom.us/v2/users/me/meetings", jsonBody);
                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"❌ Error: {response.StatusCode}");
                    Console.WriteLine(content);
                    throw new Exception("Failed to create password-protected Zoom meeting.");
                }
                var json = JObject.Parse(content);
                string join_url = json["join_url"]?.ToString();
                string[] meetingUrl = join_url.Split('?');
                join_url = meetingUrl[0];
                return join_url;
            }
        }
    }
}