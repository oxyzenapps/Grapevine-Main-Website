using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Web.Configuration;
using System.Collections.Generic;
using System.Net.Http.Headers;
using Newtonsoft.Json;
using oxyzenapp.Models;
using WebSocketSharp;

namespace oxyzenapp.Controllers
{
    public class WhatsAppController : Controller
    {
        private readonly string _apiBaseUrl;
        private static readonly HttpClient _httpClient = new HttpClient();
        private WhatsAppService _whatsAppService=new WhatsAppService("http://localhost:3000");

        public WhatsAppController()
        {
            _apiBaseUrl = WebConfigurationManager.AppSettings["WhatsAppApi:BaseUrl"] ?? "http://localhost:3000";
        }

        // Create instance action
        [HttpPost]
        public async Task<JsonResult> CreateInstance()
        {
            try
            {
                var response = await _whatsAppService.CreateInstance();
                if (!response.IsNullOrEmpty())
                {
                    //var result = JsonConvert.DeserializeObject<CreateInstanceResponse>(await response.Content.ReadAsStringAsync());
                    return Json(new { success = true, instanceId = response }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { success = false, message = "Failed to create instance" },JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // Get QR code action
        [HttpPost]
        public async Task<JsonResult> GetQRCode(QRCodeRequest request)
        {
            try
            {
                var response = await _whatsAppService.GetQRCode(request.InstanceId,"");
                string QrCode = response.QRCode;
                if (!QrCode.IsNullOrEmpty())
                {
                    return Json(new { success = true, qrCode = QrCode }, JsonRequestBehavior.AllowGet);
                }
                //var content = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json");
                //var response = await _httpClient.PostAsync($"{_apiBaseUrl}/get_qrcode", content);

                //if (response.IsSuccessStatusCode)
                //{
                //    var result = JsonConvert.DeserializeObject<QRCodeResponse>(await response.Content.ReadAsStringAsync());
                //    return Json(result, JsonRequestBehavior.AllowGet);
                //}
                return Json(new { success = false, message = "Failed to get QR code" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // Check instance status
        [HttpGet]
        public async Task<JsonResult> CheckInstanceStatus(string instanceId)
        {
            try
            {
                var result  = await _whatsAppService.GetInstanceStatus(instanceId,"", WAWebCallBackUrl + instanceId);
                if(result != null)
                {
                    return Json(new { success = true, status = result }, JsonRequestBehavior.AllowGet);
                }   
                //var response = await _httpClient.GetAsync($"{_apiBaseUrl}/instances/{instanceId}");
                //if (response.IsSuccessStatusCode)
                //{
                //    var result = JsonConvert.DeserializeObject<InstanceStatusResponse>(await response.Content.ReadAsStringAsync());
                //    return Json(result, JsonRequestBehavior.AllowGet);
                //}
                return Json(new { success = false, message = "Failed to get instance status" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // Send message action
        [HttpPost]
        public async Task<JsonResult> SendMessage(MessageRequest request)
        {
            try
            {
                var content = new StringContent(JsonConvert.SerializeObject(new { chatId = request.ChatId, content = request.Message }),
                    Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"{_apiBaseUrl}/instances/{request.InstanceId}/messages", content);

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonConvert.DeserializeObject<MessageResponse>(await response.Content.ReadAsStringAsync());
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
                return Json(new { success = false, message = "Failed to send message" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // Send media action
        [HttpPost]
        public async Task<JsonResult> SendMedia(MediaRequest request)
        {
            try
            {
                var content = new StringContent(JsonConvert.SerializeObject(new
                {
                    chatId = request.ChatId,
                    mediaUrl = request.MediaUrl,
                    caption = request.Caption
                }), Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"{_apiBaseUrl}/instances/{request.InstanceId}/media", content);

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonConvert.DeserializeObject<MessageResponse>(await response.Content.ReadAsStringAsync());
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
                return Json(new { success = false, message = "Failed to send media" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // Send location action
        [HttpPost]
        public async Task<JsonResult> SendLocation(LocationRequest request)
        {
            try
            {
                var content = new StringContent(JsonConvert.SerializeObject(new
                {
                    chatId = request.ChatId,
                    latitude = request.Latitude,
                    longitude = request.Longitude,
                    description = request.Description
                }), Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"{_apiBaseUrl}/instances/{request.InstanceId}/location", content);

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonConvert.DeserializeObject<MessageResponse>(await response.Content.ReadAsStringAsync());
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
                return Json(new { success = false, message = "Failed to send location" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // Get user info action
        [HttpGet]
        public async Task<JsonResult> GetUserInfo(string instanceId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/instances/{instanceId}/user");
                if (response.IsSuccessStatusCode)
                {
                    var result = JsonConvert.DeserializeObject<UserInfoResponse>(await response.Content.ReadAsStringAsync());
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
                return Json(new { success = false, message = "Failed to get user info" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
    }

    // Request models
    public class QRCodeRequest
    {
        public string InstanceId { get; set; }
    }

    public class MessageRequest
    {
        public string InstanceId { get; set; }
        public string ChatId { get; set; }
        public string Message { get; set; }
    }

    public class MediaRequest
    {
        public string InstanceId { get; set; }
        public string ChatId { get; set; }
        public string MediaUrl { get; set; }
        public string Caption { get; set; }
    }

    public class LocationRequest
    {
        public string InstanceId { get; set; }
        public string ChatId { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string Description { get; set; }
    }

    // Response models
    public class CreateInstanceResponse
    {
        public bool Success { get; set; }
        public string InstanceId { get; set; }
        public string Message { get; set; }
    }

    public class QRCodeResponse
    {
        public bool Success { get; set; }
        public string QRCode { get; set; }
    }

    public class MessageResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public object Data { get; set; }
    }

    public class InstanceStatusResponse
    {
        public bool Success { get; set; }
        public InstanceState State { get; set; }
    }

    public class InstanceState
    {
        public string Status { get; set; }
        public string QRCode { get; set; }
        public string Error { get; set; }
    }

    public class UserInfoResponse
    {
        public bool Success { get; set; }
        public UserInfo User { get; set; }
    }

    public class UserInfo
    {
        public string Name { get; set; }
        public string Number { get; set; }
        public string Status { get; set; }
    }
}