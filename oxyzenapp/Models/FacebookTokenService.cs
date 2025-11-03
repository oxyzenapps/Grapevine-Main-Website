using System.Net.Http;
using System.Threading.Tasks;
using Google.Apis.Auth.OAuth2;
using Newtonsoft.Json;

public class FacebookTokenService
{
    private readonly string _graphApiVersion = "v23.0";  // Example version
    private readonly string _appId = "399082958862212";
    private readonly string _appSecret = "1e1be1f64df5b301026b69b504b4e68e";
    //private readonly string _shortLivedToken = "EAAFq9r3ZCt4QBPQRNOpXZCZBOXZCgn6AZB4b8NAIc0JKy3pSuNitbRKvIufoBse5VlZBA2whyonbCVCukKUmOXW5n24JZBTXIgAwYQK1b9vEVFHD0R8FQrco2AtbepMWchXM5GXoZBTVxcFPMBg9QBPdVaxO4Qfzx5lUMkZCAcdM2oSlbX26gIE9PtxkBBOufnyq11bGybNLFk5ZAqzVZCCc3LLxGyfTJciZBZBcoVawANK6aAbvW5uTy7icHmDleWFMm8AZDZD";
    private readonly string _shortLivedToken = "EAAFq9r3ZCt4QBPQmiry36ZBHVOqfx2AIdGbY5pY3FQf4nc6aRX9QiaTKYbqkk2hPRFnT5i6pEXPZCZB446tDOzxDMVhU0s1B0mYI8lna59RTxajPGenEyxnBYEnn91Y9gQuMXloiQtm5kWrZCJyHb05RjNmYA5kMZAPRV2RZBI61XhmTtg71rjqOg81umVsGLK1daK3CdBZCmjqO";

    public async Task<FacebookTokenResponse> GetLongLivedAccessTokenAsync(string client_id, string client_secret, string fb_exchange_token)
    {
        using (HttpClient client = new HttpClient())
        {
            string url = $"https://graph.facebook.com/{_graphApiVersion}/oauth/access_token" +
                         $"?grant_type=fb_exchange_token" +
                         $"&client_id={client_id}" +
                         $"&client_secret={client_secret}" +
                         $"&fb_exchange_token={fb_exchange_token}";

            HttpResponseMessage response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();

            string responseContent = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<FacebookTokenResponse>(responseContent);
        }
    }
    public class FacebookTokenResponse
    {
        public string access_token { get; set; }
        public string token_type { get; set; }
        public int expires_in { get; set; }
    }
}
