using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace oxyzenapp.Models
{

    public class LinkedInImageUploader
    {
        public static async Task<string> UploadImage(string accessToken, string imagePath, string authorUrn)
        {
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

                // Step 1: Register the image upload
                var registerPayload = new
                {
                    registerUploadRequest = new
                    {
                        owner = authorUrn,
                        recipes = new[] { "urn:li:digitalmediaRecipe:feedshare-image" },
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
                    throw new Exception($"Failed to register image upload: {registerResponse.Content.ReadAsStringAsync().Result}");
                }

                string uploadUrl = registerResult.value.uploadMechanism["com.linkedin.digitalmedia.uploading.MediaUploadHttpRequest"].uploadUrl;
                string assetUrn = registerResult.value.asset;
                using (var webClient = new WebClient())
                {
                    byte[] imageBytes = webClient.DownloadData(imagePath);
                    //var imageContent = new ByteArrayContent(imageBytes);
                    using (var imageContent = new ByteArrayContent(imageBytes))
                    {
                        imageContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
                        var uploadResponse = await client.PutAsync(uploadUrl, imageContent);

                        if (!uploadResponse.IsSuccessStatusCode)
                        {
                            throw new Exception($"Failed to upload image: {uploadResponse.Content.ReadAsStringAsync().Result}");
                        }
                    }
                }
                // Step 2: Upload the image binary
               

                return assetUrn;
            }
        }
    }
}