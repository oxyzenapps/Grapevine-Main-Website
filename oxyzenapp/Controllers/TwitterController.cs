using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using oxyzenapp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Net.Http.Headers;
using System.Text;
using System.Data;
using System.Drawing;
using OxyzenHomes;

namespace oxyzenapp.Controllers
{
    public class TwitterAuthController : Controller
    {
        private string ConsumerKey = "";
        private string ConsumerSecret = "";
        //private const string CallbackUrl = "http://localhost:58980/Grapevine/Index.html?LoginFrom=X";
        private const string CallbackUrl = "https://www.grapevine.work/Grapevine/Index.html?LoginFrom=X";

        //private readonly TwitterService _twitterService;
        private ConnnectionMaster con = new ConnnectionMaster();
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
        public async Task<ActionResult> Login()
        {
            try
            {
                string result = GetClientSecrets("3");
                string[] obj = result.Split('|');
                ConsumerKey = obj[0];
                ConsumerSecret = obj[1];

                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var client = new HttpClient();
                var oauth = new OAuth1Helper(ConsumerKey, ConsumerSecret);
                var oauthHeader = oauth.GetOAuthHeader("POST", "https://api.twitter.com/oauth/request_token", CallbackUrl);

                client.DefaultRequestHeaders.Add("Authorization", oauthHeader);

                var response = await client.PostAsync("https://api.twitter.com/oauth/request_token",
                                                       new StringContent(""));
                var content = await response.Content.ReadAsStringAsync();

                var queryParams = HttpUtility.ParseQueryString(content);
                var oauthToken = queryParams["oauth_token"];
                var oauthTokenSecret = queryParams["oauth_token_secret"];

                // Save token secret in session
                Session["OAuthTokenSecret"] = oauthTokenSecret;

                return Json($"https://api.twitter.com/oauth/authorize?oauth_token={oauthToken}", JsonRequestBehavior.AllowGet);
            }
            catch(Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
            
            //return Redirect($"https://api.twitter.com/oauth/authorize?oauth_token={oauthToken}");
        }

        public async Task<ActionResult> Callback(string oauth_token, string oauth_verifier)
        {
            string result = GetClientSecrets("3");
            string[] obj = result.Split('|');
            ConsumerKey = obj[0];
            ConsumerSecret = obj[1];

            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            var tokenSecret = Session["OAuthTokenSecret"]?.ToString();
            var oauth = new OAuth1Helper(ConsumerKey, ConsumerSecret, oauth_token, tokenSecret);
            var oauthHeader = oauth.GetOAuthHeader("POST", "https://api.twitter.com/oauth/access_token", null, oauth_verifier);

            var client = new HttpClient();
            client.DefaultRequestHeaders.Add("Authorization", oauthHeader);

            var response = await client.PostAsync("https://api.twitter.com/oauth/access_token",
                                                   new StringContent(""));
            var content = await response.Content.ReadAsStringAsync();

            var queryParams = HttpUtility.ParseQueryString(content);
            var accessToken = queryParams["oauth_token"];
            var accessTokenSecret = queryParams["oauth_token_secret"];
            var screenName = queryParams["screen_name"];

            //await PostTweetWithMedia(accessToken, accessTokenSecret, "https://cdn.grapevine.work/grapevine.work/12998563/140597/VID-10042024_00_23_49_295856.mp4", "Hello from OAuth1!");
            //await PostTweetWithMedia(accessToken, accessTokenSecret, "https://cdn.grapevine.work/grapevine.work/Attendence/IMG-07022025_01_10_01_891109.png", "Hello from OAuth1!");

            // You can store accessToken & accessTokenSecret for API access
            //return Content($"Logged in as @{screenName}");

            return Json(content, JsonRequestBehavior.AllowGet);
        }

        //public async Task<string> RefreshAccessTokenAsync(string refreshToken)
        //{
        //    var obj = await _twitterService.RefreshAccessTokenAsync(refreshToken);
        //    return obj.ToString(); 
        //}
        public async Task<string> UploadMediaOAuth1(string accessToken, string accessTokenSecret, byte[] fileBytes, string mimeType)
        {
            var uploadUrl = "https://upload.twitter.com/1.1/media/upload.json";
            string result1 = GetClientSecrets("3");
            string[] obj = result1.Split('|');
            ConsumerKey = obj[0];
            ConsumerSecret = obj[1];
            // Prepare OAuth 1.0a header
            var oauth = new OAuth1Helper(ConsumerKey, ConsumerSecret, accessToken, accessTokenSecret);
            var authHeader = oauth.GetOAuthHeader("POST", uploadUrl);

            var client = new HttpClient();
            client.DefaultRequestHeaders.Add("Authorization", authHeader);

            var content = new MultipartFormDataContent();
            var fileContent = new ByteArrayContent(fileBytes);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue(mimeType);
            content.Add(fileContent, "media");

            var response = await client.PostAsync(uploadUrl, content);
            var result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Upload failed: {result}");

            var json = JsonConvert.DeserializeObject<JObject>(result);
            return json["media_id_string"]?.ToString();
        }

        public async Task<string> PostTweetWithMedia(string accessToken, string accessTokenSecret,string filePath, string tweetText)
        {
            //var url = "https://api.twitter.com/1.1/statuses/update.json";
            string mediaId = "";
            using (var webClient = new WebClient())
            {

                byte[] videoBytes = webClient.DownloadData(filePath);
                mediaId = await UploadMediaOAuth1(accessToken, accessTokenSecret, videoBytes, "image/png");
                //var media = await userClient.Upload.UploadTweetImageAsync(videoBytes);
                //var tweet = await userClient.Tweets.PublishTweetAsync(new PublishTweetParameters(tweetText) { Medias = { media } });

            }

            var url = "https://api.twitter.com/2/tweets";

            var payload = new
            {
                text = tweetText,
                media = new
                {
                    media_ids = new[] { mediaId }
                }
            };

            var jsonPayload = JsonConvert.SerializeObject(payload);

            var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            var response = await client.PostAsync(url, content);
            var result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Tweet failed: {result}");

            return result;


            //        var parameters = new Dictionary<string, string>
            //{
            //    { "status", tweetText },
            //    { "media_ids", mediaId }
            //};

            //        var oauth = new OAuth1Helper(ConsumerKey, ConsumerSecret, accessToken, accessTokenSecret);
            //        var authHeader = oauth.GetOAuthHeader("POST", url, null, "", parameters);

            //        var client = new HttpClient();
            //        client.DefaultRequestHeaders.Add("Authorization", authHeader);

            //        var content = new FormUrlEncodedContent(parameters);
            //        var response = await client.PostAsync(url, content);
            //        var result = await response.Content.ReadAsStringAsync();

            //        if (!response.IsSuccessStatusCode)
            //            throw new Exception($"Tweet failed: {result}");

            //        return result;
        }

        public async Task<string> PostTweetOAuth2(string accessToken, string text, string mediaId)
        {
            var url = "https://api.twitter.com/2/tweets";
            var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var payload = new
            {
                text,
                media = new { media_ids = new[] { mediaId } }
            };

            var resp = await client.PostAsync(
                url,
                new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json")
            );
            var txt = await resp.Content.ReadAsStringAsync();
            if (!resp.IsSuccessStatusCode)
                throw new Exception($"Tweet failed: {txt}");
            return txt;
        }

        public async Task<string> UploadMediaOAuth2(string accessToken, byte[] fileBytes, string filename, string mimeType)
        {
            var url = "https://upload.twitter.com/1.1/media/upload.json";
            var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var content = new MultipartFormDataContent();
            var file = new ByteArrayContent(fileBytes);
            file.Headers.ContentType = new MediaTypeHeaderValue(mimeType);
            file.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
            {
                Name = "\"media\"",
                FileName = $"\"{filename}\""
            };
            content.Add(file, "media");

            var res = await client.PostAsync(url, content);
            var json = await res.Content.ReadAsStringAsync();
            if (!res.IsSuccessStatusCode)
                throw new Exception($"Media upload failed: {json}");

            return JObject.Parse(json)["media_id_string"]?.ToString();
        }

        public async Task<ActionResult> Compose(string accessToken, string filePath)
        {
            //var token = /* retrieve saved OAuth2 access token */;
            
            try
            {
                using (var webClient = new WebClient())
                {

                    byte[] videoBytes = webClient.DownloadData(filePath);

                    var mediaId = await UploadMediaOAuth2(accessToken, videoBytes, "image.png", "image/png");

                    var tweetResult = await PostTweetOAuth2(accessToken, "Hi from MVC + OAuth2!", mediaId);
                    //var media = await userClient.Upload.UploadTweetImageAsync(videoBytes);
                    //var tweet = await userClient.Tweets.PublishTweetAsync(new PublishTweetParameters(tweetText) { Medias = { media } });
                    return Content(tweetResult);
                }
            }
            catch(Exception ex)
            {

            }
           
            
            return Json("",JsonRequestBehavior.AllowGet);
        }


        public async Task<ActionResult> RevokeTwitterTokenAsync(string accessToken, string clientId)
        {
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

                var content = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("token", accessToken),
                    new KeyValuePair<string, string>("client_id", clientId),
                    new KeyValuePair<string, string>("token_type_hint", "access_token")
                });

                var response = await client.PostAsync("https://api.twitter.com/2/oauth2/revoke", content);

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine("Token successfully revoked. User logged out from app.");
                    return Json("Token successfully revoked. User logged out from app.", JsonRequestBehavior.AllowGet);
                }
                else
                {
                    Console.WriteLine($"Failed to revoke token: {response.StatusCode}");
                    return Json($"Failed to revoke token: {response.StatusCode}", JsonRequestBehavior.AllowGet);
                }
            }
        }

    }

}