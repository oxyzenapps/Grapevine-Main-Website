using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json;
using System.Collections.Generic;
using System.Text;
using System.Security.Cryptography;
using iTextSharp.tool.xml.css;
using System.Web.Script.Serialization;
using System.Security.Policy;
using System.Text.RegularExpressions;
namespace oxyzenapp.Models
{

    public class WhatsAppService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;
        private readonly JsonSerializerOptions _jsonOptions;
        private readonly Dictionary<string, TokenInfo> _activeTokens;
        public JavaScriptSerializer jss = new JavaScriptSerializer();
        public WhatsAppService(string baseUrl = "http://localhost:3000")
        {
            _baseUrl = baseUrl;
            _httpClient = new HttpClient();
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        private bool ValidateToken(string token, string instanceId)
        {
            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(instanceId))
                return false;

            if (!_activeTokens.TryGetValue(token, out var tokenInfo))
                return false;

            if (tokenInfo.InstanceId != instanceId || tokenInfo.Expiry < DateTime.UtcNow)
            {
                _activeTokens.Remove(token);
                return false;
            }

            return true;
        }

        /// <summary>
        /// Creates a new WhatsApp instance
        /// </summary>
        public async Task<string> CreateInstance()
        {
            try
            {
                var response = await _httpClient.PostAsync($"{_baseUrl}/createInstance", null);
                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();
                var result = jss.Deserialize<CreateInstanceResponse>(content);
                //var result = JsonSerializer.Deserialize<CreateInstanceResponse>(content, _jsonOptions);
                
                return result.InstanceId;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to create instance: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets the QR code for the current instance
        /// </summary>

        public async Task<QRCodeResponse> GetQRCode(string instanceId, string token)
        {
            try
            {
                var request = new { instanceId, token };
                var json = jss.Serialize(request);
                //var json = JsonSerializer.Serialize(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_baseUrl}/get_qrcode", content);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                return jss.Deserialize<QRCodeResponse>(responseContent);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to get QR code: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets the status of the current instance
        /// </summary>
        public async Task<InstanceStatusResponse> GetInstanceStatus(string instanceId, string token,string webhookUrl)
        {
            try
            {
                try
                {
                    var resWebhook = await getWebhook(instanceId, token);
                    if (resWebhook.success && string.IsNullOrEmpty(resWebhook.url))
                    {
                        await SetWebhook(instanceId, token, webhookUrl);
                    }
                    else
                    {
                        Console.WriteLine("No webhook is set.");
                    }
                }
                catch(Exception ex)
                {

                }
                
                //instanceId = "1752066253039";
                var request = new { instanceId, token };
                var json = jss.Serialize(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_baseUrl}/instances/{instanceId}/status", content);
                bool statusCode = response.IsSuccessStatusCode;
                //var responseContent1 = await response.Content.ReadAsStringAsync();
                //response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                return jss.Deserialize<InstanceStatusResponse>(responseContent);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to get instance status: {ex.Message}");
            }
        }



        /// <summary>
        /// Sends a text message to a specific chat
        /// </summary>
        public async Task<MessageResponse> SendMessage(string instanceId, string token, string mobileNumber, string content)
        {
            try
            {
                var request = new { instanceId, token, mobileNumber, content };
                var json = jss.Serialize(request);
                json = Regex.Unescape(json);
                var stringContent = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PostAsync($"{_baseUrl}/instances/{instanceId}/messages", stringContent);
                response.EnsureSuccessStatusCode();
                
                var responseContent = await response.Content.ReadAsStringAsync();
                return jss.Deserialize<MessageResponse>(responseContent);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to send message: {ex.Message}");
            }
        }

        public async Task<MessageResponse> CreateGroup(string instanceId, string token, string groupName, List<string> participantIds)
        {
            try
            {
                var request = new { instanceId, token, groupName, participantIds };
                var json = jss.Serialize(request);
                json = Regex.Unescape(json);
                var stringContent = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_baseUrl}/instances/{instanceId}/createGroup", stringContent);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                return jss.Deserialize<MessageResponse>(responseContent);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to send message: {ex.Message}");
            }
        }

        public async Task<MessageResponse> CreateChannel(string instanceId, string token, string channelName, string description)
        {
            try
            {
                var request = new { instanceId, token, channelName, description };
                var json = jss.Serialize(request);
                json = Regex.Unescape(json);
                var stringContent = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_baseUrl}/instances/{instanceId}/createChannel", stringContent);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                return jss.Deserialize<MessageResponse>(responseContent);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to send message: {ex.Message}");
            }
        }

        public async Task<MessageResponse> removeParticipants(string instanceId, string token, string groupId, List<string> participantIds)
        {
            try
            {
                var request = new { instanceId, token, groupId, participantIds };
                var json = jss.Serialize(request);
                json = Regex.Unescape(json);
                var stringContent = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_baseUrl}/instances/{instanceId}/removeParticipants", stringContent);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                return jss.Deserialize<MessageResponse>(responseContent);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to send message: {ex.Message}");
            }
        }

        public async Task<MessageResponse> addParticipants(string instanceId, string token, string groupId, List<string> participantIds)
        {
            try
            {
                var request = new { instanceId, token, groupId, participantIds };
                var json = jss.Serialize(request);
                json = Regex.Unescape(json);
                var stringContent = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_baseUrl}/instances/{instanceId}/addParticipants", stringContent);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                return jss.Deserialize<MessageResponse>(responseContent);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to send message: {ex.Message}");
            }
        }

        public async Task<MessageResponse> setProfilePicture(string instanceId, string token, string groupId, string imageUrl)
        {
            try
            {
                var request = new { instanceId, token, groupId, imageUrl };
                var json = jss.Serialize(request);
                json = Regex.Unescape(json);
                var stringContent = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_baseUrl}/instances/{instanceId}/setProfilePicture", stringContent);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                return jss.Deserialize<MessageResponse>(responseContent);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to send message: {ex.Message}");
            }
        }
        public async Task<MessageResponse> DeleteMedia(string instanceId, string mediaUrl, string token)
        {
            try
            {
                var requestPayload = new { instanceId, token, mediaUrl };
                var json = jss.Serialize(requestPayload);
                json = Regex.Unescape(json);

                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Delete,
                    RequestUri = new Uri($"{_baseUrl}/instances/{instanceId}/deleteMedia"),
                    Content = new StringContent(json, Encoding.UTF8, "application/json")
                };

                var response = await _httpClient.SendAsync(request);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                return jss.Deserialize<MessageResponse>(responseContent);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to delete media: {ex.Message}");
            }
        }

        //public async Task<MessageResponse> DeleteMedia(string instanceId,string mediaUrl,string token)
        //{
        //    try
        //    {
        //        var request = new { instanceId, token, mediaUrl };
        //        var json = jss.Serialize(request);
        //        json = Regex.Unescape(json);
        //        var stringContent = new StringContent(json, Encoding.UTF8, "application/json");

        //        var response = await _httpClient.DeleteAsync($"{_baseUrl}/instances/{instanceId}/deleteMedia", stringContent);
        //        response.EnsureSuccessStatusCode();

        //        var responseContent = await response.Content.ReadAsStringAsync();
        //        return jss.Deserialize<MessageResponse>(responseContent);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception($"Failed to send message: {ex.Message}");
        //    }
        //}

        public async Task<MessageResponse> SendLocation(string instanceId, string token, string mobileNumber,
            double latitude, double longitude, string description,string groupName)
        {
            try
            {
                var request = new { instanceId, token, mobileNumber, latitude, longitude,description, groupName };
                var json = jss.Serialize(request);
                var stringContent = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_baseUrl}/instances/{instanceId}/location", stringContent);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                return jss.Deserialize<MessageResponse>(responseContent);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to send message: {ex.Message}");
            }
        }

        public async Task<MessageResponse> SendContact(string instanceId, string token, string mobileNumber, string contactNumber,
            string contactName, string groupName, string vCardString)
        {
            try
            {
                var request = new { instanceId, token, mobileNumber, contactNumber, contactName, groupName, vCardString };
                var json = jss.Serialize(request);
                var stringContent = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_baseUrl}/instances/{instanceId}/location", stringContent);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                return jss.Deserialize<MessageResponse>(responseContent);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to send message: {ex.Message}");
            }
        }

        /// <summary>
        /// Sends a media message to a specific chat
        /// </summary>
        public async Task<MessageResponse> SendMedia(string instanceId, string token, string mobileNumber, string mediaUrl, string caption = null)
        {
            try
            {
                var request = new { instanceId, token, mobileNumber, mediaUrl, caption };
                var json = jss.Serialize(request);
                json = Regex.Unescape(json);
                var stringContent = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PostAsync($"{_baseUrl}/instances/{instanceId}/media", stringContent);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                return jss.Deserialize<MessageResponse>(responseContent);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to send media: {ex.Message}");
            }
        }

        /// <summary>
        /// Sends a location message to a specific chat
        /// </summary>
        public async Task<MessageResponse> SendLocation(string instanceId, string token, string mobileNumber, double latitude, double longitude, string description = null)
        {
            try
            {
                var request = new { instanceId, token, mobileNumber, latitude, longitude, description };
                var json = jss.Serialize(request);
                var stringContent = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_baseUrl}/instances/{instanceId}/location", stringContent);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                return jss.Deserialize<MessageResponse>(responseContent);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to send location: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets user information for the current instance
        /// </summary>
        public async Task<UserInfoResponse> GetUserInfo(string instanceId, string token)
        {
            try
            {
                var request = new { instanceId, token };
                var json = jss.Serialize(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_baseUrl}/instances/{instanceId}/user", content);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                return jss.Deserialize<UserInfoResponse>(responseContent);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to get user info: {ex.Message}");
            }
        }

        public async Task<UserDetailsResponse> GetUserDetailsAsync(string instanceId, string token)
        {
            try
            {
                var request = new { instanceId, token };
                var json = jss.Serialize(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PostAsync($"{_baseUrl}/instances/{instanceId}/user", content);
                
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    return jss.Deserialize<UserDetailsResponse>(responseContent);
                }

                return new UserDetailsResponse
                {
                    Success = false,
                    Error = $"Failed to get user details. Status code: {response.StatusCode}"
                };
            }
            catch (Exception ex)
            {
                return new UserDetailsResponse
                {
                    Success = false,
                    Error = $"Error getting user details: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Removes an instance and logs out from WhatsApp Web
        /// </summary>
       

        public async Task<RemoveInstanceResponse> RemoveInstance(string instanceId, string token)
        {
            try
            {
                var request = new { instanceId, token };
                var json = jss.Serialize(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_baseUrl}/instances/{instanceId}/remove", content);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                return jss.Deserialize<RemoveInstanceResponse>(responseContent);
            }
            catch (Exception ex)
            {
                return new RemoveInstanceResponse
                {
                    Success = false,
                    Error = $"Failed to remove instance: {ex.Message}"
                };
            }
        }

        public async Task<SendChannelMessageResponse> SendChannelMessage(string instanceId, string token, string channelName, string message)
        {
            try
            {
                var request = new { instanceId, token, channelName, message };
                var json = jss.Serialize(request);
                json = Regex.Unescape(json);
                var stringContent = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_baseUrl}/instances/{instanceId}/channel-message", stringContent);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                return jss.Deserialize<SendChannelMessageResponse>(responseContent);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to send message: {ex.Message}");
            }
        }

        public async Task<ChannelsResponse> GetChannelsList(string instanceId, string token)
        {
            try
            {
                var request = new { instanceId, token };
                var json = jss.Serialize(request);
                json = Regex.Unescape(json);
                var stringContent = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_baseUrl}/instances/{instanceId}/channels", stringContent);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                return jss.Deserialize<ChannelsResponse>(responseContent);
            }
            catch (Exception ex)
            {
                return new ChannelsResponse
                {
                    Success = false,
                    Error = $"Failed to fetch channels: {ex.Message}"
                };
            }
        }

        public async Task<LoginResponse> LoginAsync(string instanceId)
        {
            try
            {
                var response = await _httpClient.PostAsync($"{_baseUrl}/instances/{instanceId}/login", null);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var loginResponse = jss.Deserialize<LoginResponse>(content);

                    if (loginResponse.Success)
                    {
                        loginResponse.AuthToken = GenerateAuthToken(instanceId);
                        loginResponse.TokenExpiry = DateTime.UtcNow.AddHours(24);

                        // Store token information
                        _activeTokens[loginResponse.AuthToken] = new TokenInfo
                        {
                            InstanceId = instanceId,
                            Expiry = loginResponse.TokenExpiry
                        };
                    }

                    return loginResponse;
                }

                return new LoginResponse
                {
                    Success = false,
                    Error = $"Failed to login. Status code: {response.StatusCode}"
                };
            }
            catch (Exception ex)
            {
                return new LoginResponse
                {
                    Success = false,
                    Error = $"Error during login: {ex.Message}"
                };
            }
        }

        public async Task<MessageResponse> SetWebhook(string instanceId, string token, string url)
        {
            try
            {
                var request = new { instanceId, token, url};
                var json = jss.Serialize(request);
                var stringContent = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_baseUrl}/webhook/set/", stringContent);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                return jss.Deserialize<MessageResponse>(responseContent);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to send media: {ex.Message}");
            }
        }

        public async Task<webhookResponse> getWebhook(string instanceId, string token)
        {
            try
            {
                var request = new { instanceId, token };
                string apiUrl = $"{_baseUrl}/webhook/get" +
                         $"?instanceId={Uri.EscapeDataString(instanceId)}" +
                         $"&token={Uri.EscapeDataString(token)}";
                var json = jss.Serialize(request);
                var stringContent = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.GetAsync(apiUrl);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                return jss.Deserialize<webhookResponse>(responseContent);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to send media: {ex.Message}");
            }
        }

        /// <summary>
        /// Generates a unique authentication token for the instance
        /// </summary>
        private string GenerateAuthToken(string instanceId)
        {
            var tokenData = $"{instanceId}:{DateTime.UtcNow.Ticks}:{Guid.NewGuid()}";
            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(tokenData));
                return Convert.ToBase64String(hashBytes);
            }
        }
    }

    // Response Models

    public class SendChannelMessageResponse
    {
        public bool Success { get; set; }
        public ChannelMessageData Data { get; set; }
    }

    public class ChannelMessageData
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string SentMessage { get; set; }
        public string ChannelName { get; set; }
    }
    public class ChannelsResponse
    {
        public bool Success { get; set; }
        public string Error { get; set; }
        public ChannelData Data { get; set; }
    }

    public class ChannelData
    {
        public List<string> Channels { get; set; }
        public int TotalChannels { get; set; }
    }
    public class CreateInstanceResponse
    {
        public bool Success { get; set; }
        public string InstanceId { get; set; }
    }

    public class QRCodeResponse
    {
        public bool Success { get; set; }
        public string QRCode { get; set; }
    }

    public class InstanceStatusResponse
    {
        public bool Success { get; set; }
        public InstanceState State { get; set; }
    }

    public class webhookResponse
    {
        public bool success { get; set; }
        public string url { get; set; }
    }

    public class MessageResponse
    {
        public bool Success { get; set; }
        public object Data { get; set; }
    }

    public class UserInfoResponse
    {
        public bool Success { get; set; }
        public UserInfo User { get; set; }
    }

    public class InstanceState
    {
        public string Status { get; set; }
        public string QRCode { get; set; }
        public string Error { get; set; }
    }

    public class UserInfo
    {
        public string Name { get; set; }
        public string Number { get; set; }
    }

    public class UserDetailsResponse
    {
        public bool Success { get; set; }
        public UserDetailsData Data { get; set; }
        public string Error { get; set; }
    }

    public class UserDetailsData
    {
        public string WhatsAppId { get; set; }
        public string Username { get; set; }
        public string PhoneNumber { get; set; }
        public string Platform { get; set; }
        public string Status { get; set; }
        public object BusinessHours { get; set; }
        public string VerifiedName { get; set; }
    }

    public class RemoveInstanceResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string Error { get; set; }
    }

    public class LoginResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string Error { get; set; }
        public string QRCode { get; set; }
        public string AuthToken { get; set; }
        public DateTime TokenExpiry { get; set; }
    }

    public class TokenInfo
    {
        public string InstanceId { get; set; }
        public DateTime Expiry { get; set; }
    }
}