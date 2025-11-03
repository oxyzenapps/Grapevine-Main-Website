using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace oxyzenapp.Models
{
    public class OAuth1Helper
    {
        private readonly string _consumerKey, _consumerSecret, _token, _tokenSecret;

        public OAuth1Helper(string consumerKey, string consumerSecret, string token = "", string tokenSecret = "")
        {
            _consumerKey = consumerKey;
            _consumerSecret = consumerSecret;
            _token = token;
            _tokenSecret = tokenSecret;
        }

        //public string GetOAuthHeader(string method, string url, string callback = "", string verifier = "")
        //{
        //    var nonce = Guid.NewGuid().ToString("N");
        //    var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();

        //    var parameters = new SortedDictionary<string, string>
        //{
        //    {"oauth_consumer_key", _consumerKey},
        //    {"oauth_nonce", nonce},
        //    {"oauth_signature_method", "HMAC-SHA1"},
        //    {"oauth_timestamp", timestamp},
        //    {"oauth_version", "1.0"}
        //};

        //    if (!string.IsNullOrEmpty(_token)) parameters.Add("oauth_token", _token);
        //    if (!string.IsNullOrEmpty(callback)) parameters.Add("oauth_callback", callback);
        //    if (!string.IsNullOrEmpty(verifier)) parameters.Add("oauth_verifier", verifier);

        //    var paramString = string.Join("&", parameters.Select(kv => $"{Uri.EscapeDataString(kv.Key)}={Uri.EscapeDataString(kv.Value)}"));
        //    var signatureBase = $"{method.ToUpper()}&{Uri.EscapeDataString(url)}&{Uri.EscapeDataString(paramString)}";

        //    var signingKey = $"{Uri.EscapeDataString(_consumerSecret)}&{Uri.EscapeDataString(_tokenSecret ?? "")}";
        //    var hasher = new HMACSHA1(Encoding.ASCII.GetBytes(signingKey));
        //    var hash = hasher.ComputeHash(Encoding.ASCII.GetBytes(signatureBase));
        //    var signature = Convert.ToBase64String(hash);

        //    parameters.Add("oauth_signature", signature);

        //    var header = "OAuth " + string.Join(", ", parameters
        //        .Where(p => p.Key.StartsWith("oauth_"))
        //        .Select(p => $"{p.Key}=\"{Uri.EscapeDataString(p.Value)}\""));
        //    return header;
        //}

        public string GetOAuthHeader(
    string method,
    string url,
    string callbackUrl = null,
    string oauthVerifier = null,
    Dictionary<string, string> extraParams = null)
        {
            var oauthNonce = Guid.NewGuid().ToString("N");
            var oauthTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();

            var parameters = new SortedDictionary<string, string>
    {
        { "oauth_consumer_key", _consumerKey },
        { "oauth_nonce", oauthNonce },
        { "oauth_signature_method", "HMAC-SHA1" },
        { "oauth_timestamp", oauthTimestamp },
        { "oauth_version", "1.0" }
    };

            if (!string.IsNullOrEmpty(_token))
                parameters.Add("oauth_token", _token);

            if (!string.IsNullOrEmpty(callbackUrl))
                parameters.Add("oauth_callback", callbackUrl);

            if (!string.IsNullOrEmpty(oauthVerifier))
                parameters.Add("oauth_verifier", oauthVerifier);

            if (extraParams != null)
            {
                foreach (var kv in extraParams)
                {
                    parameters[kv.Key] = kv.Value;
                }
            }

            // 1. Construct the signature base string
            var encodedParams = parameters
                .Select(kv => $"{Uri.EscapeDataString(kv.Key)}={Uri.EscapeDataString(kv.Value)}")
                .ToList();

            var paramString = string.Join("&", encodedParams);
            var signatureBase = $"{method.ToUpper()}&{Uri.EscapeDataString(url)}&{Uri.EscapeDataString(paramString)}";

            // 2. Create signing key
            var signingKey = $"{Uri.EscapeDataString(_consumerSecret)}&{Uri.EscapeDataString(_tokenSecret ?? "")}";

            // 3. Compute HMAC-SHA1 signature
            var hasher = new HMACSHA1(Encoding.ASCII.GetBytes(signingKey));
            var hash = hasher.ComputeHash(Encoding.ASCII.GetBytes(signatureBase));
            var signature = Convert.ToBase64String(hash);

            // 4. Add signature to parameters
            parameters["oauth_signature"] = signature;

            // 5. Build Authorization header
            var headerParams = parameters
                .Where(kv => kv.Key.StartsWith("oauth_"))
                .Select(kv => $"{Uri.EscapeDataString(kv.Key)}=\"{Uri.EscapeDataString(kv.Value)}\"");

            var authHeader = "OAuth " + string.Join(", ", headerParams);

            return authHeader;
        }

    }

}