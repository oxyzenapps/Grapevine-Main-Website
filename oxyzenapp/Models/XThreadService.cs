using System.Threading.Tasks;
using Tweetinvi;
using Tweetinvi.Parameters;

namespace XApiService
{
    public class XThreadService
    {
        private readonly TwitterClient _client;
        private long? _userId;

        public XThreadService()
        {
            // Replace with your actual keys and tokens
            var consumerKey = "JxAIhyGXbE92oXpjEz3M4OXtxNCRJRZwDcSvNDwymiME7ImAAO";
            var consumerSecret = "1871388375296643072-dUynuckeWfVx6d8xlFkfIPjoNVBA1n";
            var accessToken = "jU6PhiAhyNcvOULocVlkKJ9tWbvTEMScpkHc6PuZj3lGV";
            var accessTokenSecret = "YTZzQW9BNy1Fbk8zd2k0cXFLNWI6MTpjaQ";
            _client = new TwitterClient(consumerKey, consumerSecret, accessToken, accessTokenSecret);
        }

        // Login and get user id
        public async Task<long> LoginAsync()
        {
            var user = await _client.Users.GetAuthenticatedUserAsync();
            _userId = user.Id;
            return user.Id;
        }

        // Post a tweet with text only
        public async Task<string> CreatePostAsync(string text)
        {
            var tweet = await _client.Tweets.PublishTweetAsync(text);
            return tweet?.IdStr;
        }

        // Post a tweet with text and media
        public async Task<string> CreatePostWithMediaAsync(string text, string mediaFilePath)
        {
            var uploadedMedia = await _client.Upload.UploadTweetImageAsync(System.IO.File.ReadAllBytes(mediaFilePath));
            var tweet = await _client.Tweets.PublishTweetAsync(new PublishTweetParameters(text)
            {
                Medias = { uploadedMedia }
            });
            return tweet?.IdStr;
        }
    }
}