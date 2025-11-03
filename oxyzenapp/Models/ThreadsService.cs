using Google.Apis.YouTube.v3.Data;
using iTextSharp.text.pdf.qrcode;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;
using System.Web;
using Tweetinvi.Core.Models.Properties;
using static System.Net.Mime.MediaTypeNames;

namespace oxyzenapp.Models
{
    public class ThreadsService
    {
        private readonly string _appId = "852925817059043";
        private readonly string _appSecret = "8ff0490cdb9df42d3889797ba694414f";
        private readonly string _redirectUri = "https://www.grapevine.work/Grapevine/Index.html?LoginFrom=Threads";
        private readonly HttpClient _http = new HttpClient();

        /// Step 1: Build the login URL (send user here)
        public string GetLoginUrl()
        {
            //var scopes = "threads_basic,threads_content_publish,instagram_basic";
            //return $"https://www.facebook.com/v18.0/dialog/oauth?client_id={_appId}&redirect_uri={_redirectUri}&scope={scopes}&response_type=code&state=LoginFrom%3DThreads";

            string scopes = "threads_basic,threads_content_publish"; // adjust as needed

            var loginUrl =
                $"https://threads.net/oauth/authorize?client_id={_appId}" +
                $"&redirect_uri={Uri.EscapeDataString(_redirectUri)}" +
                $"&scope={Uri.EscapeDataString(scopes)}" +
                $"&response_type=code";

            return loginUrl;
        }

        /// Step 2: Exchange code for short-lived access token
        public async Task<string> ExchangeCodeForTokenAsync(string code)
        {
            var url = $"https://graph.threads.net/oauth/access_token" +
                      $"?client_id={_appId}&client_secret={_appSecret}&grant_type=authorization_code&redirect_uri={_redirectUri}&code={code}";

            var response = await _http.GetStringAsync(url);
            return response; // contains access_token, token_type, expires_in
                
        }

        public async Task<string> GetLoggedInUserAsync(string accessToken)
        {
            string fields = "id,username,display_name,profile_picture_url";
            using (var http = new HttpClient())
            {
                var url = $"https://graph.threads.net/me?fields=id,username&access_token={accessToken}";
                return await http.GetStringAsync(url);
            }
            
        }

        public async Task<string> PostImageThreadAsync(string userId, string accessToken, string imageUrl, string caption)
        {
            // STEP 1 — Create media container
            var createUrl = $"https://graph.threads.net/v1.0/{userId}/threads";
            caption = caption.Truncate(500);
            var createParams = new Dictionary<string, string>
            {
                { "image_url", imageUrl },
                { "text", caption },
                { "media_type", "IMAGE" },
                { "access_token", accessToken }
            };

            var createResponse = await _http.PostAsync(createUrl, new FormUrlEncodedContent(createParams));
            var createResult = await createResponse.Content.ReadAsStringAsync();

            // Parse creation_id (you can use JSON parser like Newtonsoft.Json)
            var creationId = ExtractCreationId(createResult); // helper method below

            // STEP 2 — Publish the media container
            var publishUrl = $"https://graph.threads.net/v1.0/{userId}/threads_publish";
            var publishParams = new Dictionary<string, string>
            {
                { "creation_id", creationId },
                { "access_token", accessToken }
            };

            var publishResponse = await _http.PostAsync(publishUrl, new FormUrlEncodedContent(publishParams));
            var publishResult = await publishResponse.Content.ReadAsStringAsync();
            var postId = JObject.Parse(publishResult)?["id"]?.ToString();
            if (postId == null)
            {
                postId = "0!" + publishResult;
            }
            else
            {
                postId = "1!" + postId;
            }
            return postId;
        }
        public async Task<string> PostVideoThreadAsync(string userId, string accessToken, string videoUrl, string caption)
        {
            // STEP 1: Create video container
            var createUrl = $"https://graph.threads.net/v1.0/{userId}/threads";
            caption = caption.Truncate(500);
            var createParams = new Dictionary<string, string>
        {
            { "video_url", videoUrl },
            { "text", caption },
            { "media_type", "VIDEO" },
            { "access_token", accessToken }
        };

            var createResponse = await _http.PostAsync(createUrl, new FormUrlEncodedContent(createParams));
            var createJson = await createResponse.Content.ReadAsStringAsync();

            Console.WriteLine("Create response: " + createJson);

            var createObj = JObject.Parse(createJson);
            if (createObj["id"] == null)
                throw new Exception("Video container creation failed: " + createJson);

            var creationId = createObj["id"].ToString();

            int attempt = 0;
            int maxAttempts = 10;
            int delaySeconds = 5;
            string postId = null;

            while (attempt < maxAttempts && postId == null)
            {
                var publishUrl = $"https://graph.threads.net/v1.0/{userId}/threads_publish";
                var publishParams = new Dictionary<string, string>
                    {
                        { "creation_id", creationId },
                        { "access_token", accessToken }
                    };

                var publishResponse = await _http.PostAsync(publishUrl, new FormUrlEncodedContent(publishParams));
                 createJson = await publishResponse.Content.ReadAsStringAsync();
                
                postId = JObject.Parse(createJson)?["id"]?.ToString();
                if (String.IsNullOrEmpty(postId))
                {
                    await Task.Delay(delaySeconds * 1000);
                    attempt++;
                }

            }

            if (postId == null)
            {
                postId = "0!" + createJson;
            }
            else
            {
                postId = "1!" + postId;
            }
            // Step B: Publish container


            return postId;

        }

        public async Task<string> PostTextThreadAsync(string userId, string accessToken, string text)
        {
            // Step 1 — Create container
            var createUrl = $"https://graph.threads.net/v1.0/{userId}/threads";
            text = text.Truncate(500);
            var createParams = new Dictionary<string, string>
            {
                { "text", text },
                { "media_type", "TEXT" },
                { "access_token", accessToken }
            };

            var createResponse = await _http.PostAsync(createUrl, new FormUrlEncodedContent(createParams));
            var createJson = await createResponse.Content.ReadAsStringAsync();

            var creationId = ExtractCreationId(createJson);
            if (string.IsNullOrEmpty(creationId))
                return $"Failed to create container: {createJson}";

            // Step 2 — Publish
            var publishUrl = $"https://graph.threads.net/v1.0/{userId}/threads_publish";
            var publishParams = new Dictionary<string, string>
             {
                 { "creation_id", creationId },
                 { "access_token", accessToken }
             };

            var publishResponse = await _http.PostAsync(publishUrl, new FormUrlEncodedContent(publishParams));
            var publishResult = await publishResponse.Content.ReadAsStringAsync();
            var postId = JObject.Parse(publishResult)?["id"]?.ToString();
            if (postId == null)
            {
                postId = "0!" + publishResult;
            }
            else
            {
                postId = "1!" + postId;
            }
            return postId;
        }

        public async Task<string> ExchangeForLongLivedTokenAsync(string shortLivedToken)
        {
            var url = $"https://graph.threads.net/access_token" +
                      $"?client_secret={_appSecret}&grant_type=th_exchange_token&access_token={Uri.EscapeDataString(shortLivedToken)}";

            var response = await _http.GetStringAsync(url);
            return response;
        }

        private string ExtractCreationId(string json)
        {
            var marker = "\"id\":\"";
            var start = json.IndexOf(marker);
            if (start == -1) return string.Empty;

            start += marker.Length;
            var end = json.IndexOf("\"", start);
            if (end == -1) return string.Empty;

            return json.Substring(start, end - start);
        }
    }

    public static class StringExtensions
    {
        public static string Truncate(this string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return value;
            return value.Length <= maxLength ? value : value.Substring(0, maxLength);
        }
    }
}