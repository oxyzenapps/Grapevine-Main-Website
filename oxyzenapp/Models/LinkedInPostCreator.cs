using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using static oxyzenapp.Controllers.workplaceController;

namespace oxyzenapp.Models
{
    public class UGCPostRequest
    {
        [JsonProperty("author")]
        public string Author { get; set; }

        [JsonProperty("lifecycleState")]
        public string LifecycleState { get; set; }

        [JsonProperty("specificContent")]
        public SpecificContent SpecificContent { get; set; }

        [JsonProperty("visibility")]
        public Visibility Visibility { get; set; }
    }

    
    public class SpecificContent
    {
        [JsonProperty("com.linkedin.ugc.ShareContent")]
        public ShareContent ShareContent { get; set; }

    }

    public class ShareContentText
    {
        [JsonProperty("shareCommentary")]
        public ShareCommentary ShareCommentary { get; set; }

        [JsonProperty("shareMediaCategory")]
        public string ShareMediaCategory { get; set; }

    }
    public class ShareContent
    {
        [JsonProperty("shareCommentary")]
        public ShareCommentary ShareCommentary { get; set; }

        [JsonProperty("shareMediaCategory")]
        public string ShareMediaCategory { get; set; }

        [JsonProperty("media", NullValueHandling = NullValueHandling.Ignore)]
        public ShareMedia[] media { get; set; }
    }

    public class ShareCommentary
    {
        [JsonProperty("text")]
        public string Text { get; set; }
    }

    public class Visibility
    {
        [JsonProperty("com.linkedin.ugc.MemberNetworkVisibility")]
        public string MemberNetworkVisibility { get; set; }
    }

    public class ShareMedia
    {
        public string status { get; set; }
        public ImageDescription description { get; set; }
        public string media { get; set; }

    }
    public class ImageDescription
    {
        public string text { get; set; }
    }
    public class LinkedInPostCreator
    {
        public static async Task<string> CreatePost(string accessToken, string authorUrn, string assetUrn, string text)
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
                            ShareMediaCategory = "IMAGE",
                            media = new[]
                                {
                                new ShareMedia
                                {
                                    status = "READY",
                                    description = new ImageDescription
                                    {
                                        text = "Image Description"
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
                // UGC Post Payload
                //var postPayload = new
                //{
                //    author = authorUrn,
                //    lifecycleState = "PUBLISHED",
                //    specificContent = new
                //    {
                //        com_linkedin_ugc_ShareContent = new
                //        {
                //            shareCommentary = new { text },
                //            shareMediaCategory = "IMAGE",
                //            media = new[]
                //            {
                //            new { status = "READY", description = new { text = "Image Description" }, media = assetUrn }
                //        }
                //        }
                //    },
                //    visibility = new
                //    {
                //        com_linkedin_ugc_MemberNetworkVisibility = "PUBLIC"
                //    }
                //};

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