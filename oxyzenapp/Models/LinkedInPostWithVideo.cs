using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace oxyzenapp.Models
{
    public class LinkedInPostWithVideo
    {
        public static async Task<string> CreatePostWithVideo(string accessToken, string authorUrn, string assetUrn, string text)
        {
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var postPayload = new UGCPostRequest
                {
                    Author = authorUrn,
                    LifecycleState = "PUBLISHED",
                    SpecificContent = new SpecificContent
                    {
                        ShareContent = new ShareContent
                        {
                            ShareCommentary = new ShareCommentary
                            {
                                Text = text
                            },
                            ShareMediaCategory = "VIDEO",
                            media = new[]
                                {
                                new ShareMedia
                                {
                                    status = "READY",
                                    description = new ImageDescription
                                    {
                                        text = "Video Description"
                                    },
                                    media = assetUrn // Replace assetUrn with the actual URN
                                }
                            }
                        }
                    },


                    Visibility = new Visibility
                    {
                        MemberNetworkVisibility = "PUBLIC"
                    }
                };


                var postContent = new StringContent(JsonConvert.SerializeObject(postPayload), Encoding.UTF8, "application/json");
                var response = await client.PostAsync("https://api.linkedin.com/v2/ugcPosts", postContent);

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception($"Failed to create post: {response.Content.ReadAsStringAsync().Result}");
                }

                return await response.Content.ReadAsStringAsync();
            }
        }
    }
}