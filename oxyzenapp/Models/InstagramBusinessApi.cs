
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Tweetinvi.Core.Events;


namespace oxyzenapp.Models
{
    public class InstagramBusinessApi
    {
        private readonly string _appId = "860265559611233";
        private readonly string _appSecret = "94e1e6565c5b4b902df50a57b47d2f4e";
        private readonly string _redirectUri = "https://www.grapevine.work/";
        private readonly HttpClient _http = new HttpClient();

        /// Step 1: Build the login URL (send user here)
        public string GetLoginUrl()
        {
            var scopes = "pages_show_list,instagram_business_basic,instagram_business_manage_comments,instagram_business_manage_messages,instagram_business_manage_insights,instagram_content_publish";
            scopes = "instagram_basic,pages_show_list";
            return $"https://www.facebook.com/v18.0/dialog/oauth?client_id={_appId}&redirect_uri={_redirectUri}&scope={scopes}&response_type=code&state=LoginFrom%3DInstagram";
        }

        /// Step 2: Exchange code for short-lived access token
        public async Task<string> ExchangeCodeForTokenAsync(string code)
        {
            var url = $"https://graph.facebook.com/v18.0/oauth/access_token" +
                      $"?client_id={_appId}&client_secret={_appSecret}&redirect_uri={_redirectUri}&code={code}";

            var response = await _http.GetStringAsync(url);
            return response; // contains access_token, token_type, expires_in
        }

        /// Step 3: Get user’s FB Pages and find Instagram business account
        public async Task<string> GetInstagramBusinessAccountIdAsync(string userAccessToken,string pageId)
        {
            // Get pages
            //var pagesResponse = await _http.GetStringAsync($"https://graph.facebook.com/v18.0/me/accounts?access_token={userAccessToken}");
            //var pages = JObject.Parse(pagesResponse)["data"];

            //if (pages == null || !pages.HasValues)
            //    throw new Exception("No pages found.");

            //string pageId = pages[0]["id"].ToString();

            // Get Instagram account linked to page
            var igResponse = await _http.GetStringAsync($"https://graph.facebook.com/v18.0/{pageId}?fields=instagram_business_account&access_token={userAccessToken}");
            var igId = JObject.Parse(igResponse)?["instagram_business_account"]?["id"]?.ToString();

            if (string.IsNullOrEmpty(igId))
                throw new Exception("No Instagram business account linked.");

            return igId;
        }

        public async Task<string> GetFacebookPageIdAsync(string userAccessToken)
        {
            // Get pages
            var pagesResponse = await _http.GetStringAsync($"https://graph.facebook.com/v18.0/me/accounts?access_token={userAccessToken}");
            var pages = JObject.Parse(pagesResponse)["data"];

            if (pages == null || !pages.HasValues)
                throw new Exception("No pages found.");

            string pageId = pages[0]["id"].ToString();
            return pageId;
        }

        /// Step 4: Get Instagram business user details
        public async Task<string> GetInstagramUserDetailsAsync(string igUserId, string accessToken)
        {
            var url = $"https://graph.facebook.com/v18.0/{igUserId}?fields=id,username,media_count,profile_picture_url&access_token={accessToken}";
            return await _http.GetStringAsync(url);
        }

        /// Step 5: Create a post (image with caption)
        public async Task<string> CreatePostAsync(string igUserId, string accessToken, string imageUrl, string caption,string MediaType)
        {
            // Step A: Create media container
            string mediaUrl = "";
            if (MediaType == "Image")
            {
                mediaUrl = $"https://graph.facebook.com/v18.0/{igUserId}/media?image_url={Uri.EscapeDataString(imageUrl)}&caption={Uri.EscapeDataString(caption)}&access_token={accessToken}";
            }
            else if(MediaType == "Video")
            {
                mediaUrl = $"https://graph.facebook.com/v18.0/{igUserId}/media?media_type=REELS&video_url={Uri.EscapeDataString(imageUrl)}&caption={Uri.EscapeDataString(caption)}&access_token={accessToken}";
            }
            //var mediaUrl = $"https://graph.facebook.com/v18.0/{igUserId}/media?image_url={Uri.EscapeDataString(imageUrl)}&caption={Uri.EscapeDataString(caption)}&access_token={accessToken}";
            var mediaResponse = await _http.PostAsync(mediaUrl, null);
            var mediaContent = await mediaResponse.Content.ReadAsStringAsync();
            var creationId = JObject.Parse(mediaContent)?["id"]?.ToString();

            if (string.IsNullOrEmpty(creationId))
                throw new Exception("Media creation failed: " + mediaContent);
            //if (MediaType == "Video")
            //    Thread.Sleep(20000);

            int attempt = 0;
            int maxAttempts = 10;
            int delaySeconds = 5;
            string postId = null;

            while (attempt < maxAttempts && postId == null)
            {
                var publishUrl = $"https://graph.facebook.com/v18.0/{igUserId}/media_publish?creation_id={creationId}&access_token={accessToken}";
                var publishResponse = await _http.PostAsync(publishUrl, null);
                mediaContent = await publishResponse.Content.ReadAsStringAsync();
                postId = JObject.Parse(mediaContent)?["id"]?.ToString();
                if (String.IsNullOrEmpty(postId))
                {
                    await Task.Delay(delaySeconds * 1000);
                    attempt++;
                }

            }

            if (postId == null)
            {
                postId = "0!" + mediaContent;
            }
            else
            {
                postId = "1!" + postId;
            }
            // Step B: Publish container
            
            
            return postId;
        }

        public async Task<string> CreateImageMediaObjectAsync(string accessToken, string Ig_User_Id, string imageUrl, string caption)
        {
            string url = $"https://graph.facebook.com/v19.0/{Ig_User_Id}/media?image_url={Uri.EscapeDataString(imageUrl)}&caption={caption}&access_token={accessToken}";
            var response = await _http.PostAsync(url, null);
            var content = await response.Content.ReadAsStringAsync();

            var creationId = JObject.Parse(content)?["id"]?.ToString();
            return creationId;
        }

        public async Task<string> CreateVideoMediaObjectAsync(string accessToken, string Ig_User_Id, string videoUrl, string caption)
        {
            string url = $"https://graph.facebook.com/v19.0/{Ig_User_Id}/media?video_url={Uri.EscapeDataString(videoUrl)}&caption={caption}&access_token={accessToken}";
            var response = await _http.PostAsync(url, null);
            var content = await response.Content.ReadAsStringAsync();

            var creationId = JObject.Parse(content)?["id"]?.ToString();
            return creationId;
        }
        public async Task<bool> PublishMediaObjectAsync(string creationId, string accessToken,string Ig_User_Id)
        {
            string url = $"https://graph.facebook.com/v19.0/{Ig_User_Id}/media_publish?creation_id={creationId}&access_token={accessToken}";
            var response = await _http.PostAsync(url, null);
            return response.IsSuccessStatusCode;
        }
    }

}