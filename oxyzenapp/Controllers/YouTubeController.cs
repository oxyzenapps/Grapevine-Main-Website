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
using oxyzenapp.Models;
using Google.Apis.Auth.OAuth2.Responses;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.X509;
using System.IO;
using Newtonsoft.Json.Linq;
using OxyzenHomes;
using System.Data;

namespace oxyzenapp.Controllers
{
    public class YouTubeController : Controller
    {
        // GET api/<controller>
        private ConnnectionMaster con = new ConnnectionMaster();
        public async Task<ActionResult> GoogleLogin()
        {
            string result = GetClientSecrets("6");
            string[] obj = result.Split('|');
            var clientId = obj[0];
            var redirectUri = YouTubeAuthConfig.redirectUri; // Your app's redirect URI

            var scope = YouTubeAuthConfig.scope;
            var responseType = YouTubeAuthConfig.responseType;
            var accessType = YouTubeAuthConfig.accessType; // Important to get a refresh token

            var authUrl = $"https://accounts.google.com/o/oauth2/v2/auth?" +
                          $"client_id={clientId}&" +
                          $"redirect_uri={Uri.EscapeDataString(redirectUri)}&" +
                          $"response_type={responseType}&" +
                          $"scope={Uri.EscapeDataString(scope)}&" +
                          $"access_type={accessType}&" +
                          $"prompt=consent";

            //return Redirect(authUrl);
            return Json(authUrl, JsonRequestBehavior.AllowGet);
        }

        public string GetClientSecrets(string Social_Media_Id)
        {
            string result = "";
            DataTable dt = con.GetRecordWithDataTable("select AppSecret,APPID from Websites_SocialMedia_ID where website_id=9 and Social_Media_Id='"+ Social_Media_Id + "' ");
            if (dt.Rows.Count > 0)
            {
                result = dt.Rows[0]["APPID"].ToString() + "|" + dt.Rows[0]["AppSecret"].ToString();
            }
            return result;
        }

        public async Task<ActionResult> AuthCallback(string code)
        {
            string result = GetClientSecrets("6");
            string[] obj = result.Split('|');

            var clientId = obj[0];
            var clientSecret = obj[1];
            var redirectUri = YouTubeAuthConfig.redirectUri;

            try
            {
                using (var httpClient = new HttpClient())
                {
                    var tokenResponse = await httpClient.PostAsync("https://oauth2.googleapis.com/token", new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    {"code", code},
                    {"client_id", clientId},
                    {"client_secret", clientSecret},
                    {"redirect_uri", redirectUri},
                    {"grant_type", "authorization_code"}
                }));

                    var content = await tokenResponse.Content.ReadAsStringAsync();
                    return Json(content, JsonRequestBehavior.AllowGet);
                }

            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
           
            // Parse access_token and refresh_token here

            //return Content($"OAuth response: {content}");
        }

        public async Task<ActionResult> GetGoogleUserInfo(string accessToken)
        {
            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", accessToken);

                var response = await httpClient.GetAsync("https://www.googleapis.com/oauth2/v3/userinfo");
                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();
                return Json(content, JsonRequestBehavior.AllowGet);
            }
                
        }
        public async Task<string> UploadYouTubeVideoAsync(string refreshToken, string videoFilePath, string title, string description)
        {
            try
            {
                string result = GetClientSecrets("6");
                string[] obj = result.Split('|');

                var clientId = obj[0];
                var clientSecret = obj[1];
                using (var httpClient = new HttpClient())
                {
                    string accessToken = await GetAccessTokenFromRefreshTokenAsync(
                                            refreshToken: refreshToken,
                                            clientId: clientId,
                                            clientSecret: clientSecret
                                            );

                    // Now use this access token in API calls
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

                    // Step 1: Create video metadata
                    var videoMetadata = new
                    {
                        snippet = new
                        {
                            title = title,
                            description = description,
                            tags = new[] { "sample", "upload" },
                            categoryId = "22"
                        },
                        status = new
                        {
                            privacyStatus = "private"
                        }
                    };

                    var metadataJson = JsonConvert.SerializeObject(videoMetadata);
                    var metadataContent = new StringContent(metadataJson, Encoding.UTF8, "application/json");

                    // Step 2: Initiate upload session
                    var initiateRequest = new HttpRequestMessage(HttpMethod.Post,
                        "https://www.googleapis.com/upload/youtube/v3/videos?uploadType=resumable&part=snippet,status");
                    initiateRequest.Content = metadataContent;
                    initiateRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                    initiateRequest.Headers.Add("X-Upload-Content-Type", "video/*");

                    var initiateResponse = await httpClient.SendAsync(initiateRequest);
                    if (!initiateResponse.IsSuccessStatusCode)
                    {
                        var errorText = await initiateResponse.Content.ReadAsStringAsync();
                        throw new Exception($"Upload initiation failed: {errorText}");
                    }

                    var uploadUrl = initiateResponse.Headers.Location?.ToString();
                    if (string.IsNullOrEmpty(uploadUrl))
                        throw new Exception("Upload URL not returned in response header.");

                    // Step 3: Read video content
                    var videoStreamContent = await GetStreamContentFromUrlAsync(videoFilePath);
                    videoStreamContent.Headers.ContentType = new MediaTypeHeaderValue("video/mp4");

                    // Step 4: Upload the video
                    var uploadRequest = new HttpRequestMessage(HttpMethod.Put, uploadUrl)
                    {
                        Content = videoStreamContent
                    };
                    uploadRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

                    var uploadResponse = await httpClient.SendAsync(uploadRequest);
                    if (uploadResponse.IsSuccessStatusCode)
                    {
                        var videoResponse = await uploadResponse.Content.ReadAsStringAsync();
                        return videoResponse;
                    }

                    var errorDetails = await uploadResponse.Content.ReadAsStringAsync();
                    throw new Exception($"Upload failed: {errorDetails}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"YouTube upload error: {ex.Message}", ex);
            }
        }

        public async Task<StreamContent> GetFileStreamContentAsync(string filePath)
        {
            var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            var streamContent = new StreamContent(fileStream);
            streamContent.Headers.ContentType = new MediaTypeHeaderValue("video/mp4");
            return streamContent;
        }

        public async Task<StreamContent> GetStreamContentFromUrlAsync(string fileUrl, string mimeType = "application/octet-stream")
        {
            using (var httpClient = new HttpClient())
            {
                // Step 1: Download file stream from the URL
                var fileStream = await httpClient.GetStreamAsync(fileUrl);

                // Step 2: Wrap stream into StreamContent
                var streamContent = new StreamContent(fileStream);
                streamContent.Headers.ContentType = new MediaTypeHeaderValue(mimeType);

                return streamContent;
            }
        }


        public async Task<string> GetAccessTokenFromRefreshTokenAsync(string refreshToken, string clientId, string clientSecret)
        {
            using (var httpClient = new HttpClient())
            {
                var requestParams = new Dictionary<string, string>
                 {
                    { "grant_type", "refresh_token" },
                    { "refresh_token", refreshToken },
                    { "client_id", clientId },
                    { "client_secret", clientSecret }
                 };

                var requestContent = new FormUrlEncodedContent(requestParams);
                var response = await httpClient.PostAsync("https://oauth2.googleapis.com/token", requestContent);

                if (!response.IsSuccessStatusCode)
                {
                    // Add logging or error-handling here
                    throw new Exception($"Token refresh failed: {response.StatusCode}");
                }

                var jsonString = await response.Content.ReadAsStringAsync();
                var jsonObject = JsonConvert.DeserializeObject<JObject>(jsonString);
                var accessToken = jsonObject["access_token"]?.ToString();

                return accessToken;
            }
        }

        public async Task<ActionResult> LogoutFromYouTubeAsync(string accessToken)
        {
            using (var client = new HttpClient())
            {
                var revokeUrl = $"https://accounts.google.com/o/oauth2/revoke?token={accessToken}";
                var response = await client.GetAsync(revokeUrl);

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine("Successfully logged out.");
                    return Json("Successfully logged out.", JsonRequestBehavior.AllowGet);
                }
                else
                {
                    Console.WriteLine($"Logout failed: {response.StatusCode}");
                    return Json($"Logout failed: {response.StatusCode}", JsonRequestBehavior.AllowGet);
                }
            }
        }


    }
}