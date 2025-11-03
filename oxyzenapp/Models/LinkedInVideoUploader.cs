using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace oxyzenapp.Models
{
    public class LinkedInVideoUploader
    {
        public static async Task<string> UploadVideo(string accessToken, string videoPath, string authorUrn)
        {
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

                var registerPayload = new
                {
                    registerUploadRequest = new
                    {
                        owner = authorUrn,
                        recipes = new[] { "urn:li:digitalmediaRecipe:feedshare-video" },
                        serviceRelationships = new[]
                        {
                        new { identifier = "urn:li:userGeneratedContent", relationshipType = "OWNER" }
                    }
                    }
                };

                var registerContent = new StringContent(JsonConvert.SerializeObject(registerPayload), Encoding.UTF8, "application/json");
                var registerResponse = await client.PostAsync("https://api.linkedin.com/v2/assets?action=registerUpload", registerContent);
                var registerResult = JsonConvert.DeserializeObject<dynamic>(await registerResponse.Content.ReadAsStringAsync());

                if (!registerResponse.IsSuccessStatusCode)
                {
                    throw new Exception($"Failed to register video upload: {registerResponse.Content.ReadAsStringAsync().Result}");
                }

                string uploadUrl = registerResult.value.uploadMechanism["com.linkedin.digitalmedia.uploading.MediaUploadHttpRequest"].uploadUrl;
                string assetUrn = registerResult.value.asset;
                using (var webClient = new WebClient())
                {
                    byte[] videoBytes = webClient.DownloadData(videoPath);
                    using (var videoContent = new ByteArrayContent(videoBytes))
                    {
                        videoContent.Headers.ContentType = new MediaTypeHeaderValue("video/mp4");
                        var uploadResponse = await client.PutAsync(uploadUrl, videoContent);

                        if (!uploadResponse.IsSuccessStatusCode)
                        {
                            throw new Exception($"Failed to upload video: {uploadResponse.Content.ReadAsStringAsync().Result}");
                        }
                    }
                }
                return assetUrn;
            }
        }
    }
}