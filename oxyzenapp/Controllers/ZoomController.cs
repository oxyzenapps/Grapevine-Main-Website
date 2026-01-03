using iTextSharp.text.pdf.qrcode;
using Newtonsoft.Json.Linq;
using oxyzenapp.Models;
using OxyzenHomes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Mvc;

namespace oxyzenapp.Controllers
{
    public class ZoomController : Controller
    {
        private readonly ZoomService _zoomService;
        private ConnnectionMaster con = new ConnnectionMaster();
        public ZoomController()
        {
            //_instagramService = new InstagramService(new HttpClient()); // Replace with DI if you're using it
            _zoomService = new ZoomService(); // Replace with DI if you're using it
        }

        public string GetClientSecrets(string Social_Media_Id)
        {
            string result = "";
            DataTable dt = con.GetRecordWithDataTable("select AppSecret,APPID from Websites_SocialMedia_ID where website_id=9 and Social_Media_Id='" + Social_Media_Id + "' ");
            if (dt.Rows.Count > 0)
            {
                result = dt.Rows[0]["APPID"].ToString() + "|" + dt.Rows[0]["AppSecret"].ToString();
            }
            return result;
        }
        // Step 1: Redirect to Instagram login
        public ActionResult Login()
        {
            string result = GetClientSecrets("26");
            string _appId = "";
            if (!string.IsNullOrEmpty(result))
            {
                var arr = result.Split('|');
                _appId = arr[0];
            }
            var loginUrl = _zoomService.GetLoginUrl(_appId);
            return Json(loginUrl, JsonRequestBehavior.AllowGet); // Return JSON for AJAX call
                                                                 //return Redirect(loginUrl);
        }

        // Step 2: Callback from Instagram with ?code=xxxx
        public async Task<ActionResult> Callback(string code)
        {
            string result = GetClientSecrets("26");
            string _appId = "";
            string _appSecret = "";
            if (!string.IsNullOrEmpty(result))
            {
                var arr = result.Split('|');
                _appId = arr[0];
                _appSecret = arr[1];
            }
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
            if (string.IsNullOrEmpty(code))
            {
                return RedirectToAction("Error");
            }

            var token = await _zoomService.GetAccessTokenAsync(code,_appId,_appSecret);


            return Json(token, JsonRequestBehavior.AllowGet);  // Create a view to show success or token
        }

        public async Task<ActionResult> GetZoomUserAsync(string accessToken)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            if (string.IsNullOrEmpty(accessToken))
            {
                return RedirectToAction("Error");
            }

            var token = await _zoomService.GetZoomUserAsync(accessToken);


            return Json(token, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> CreateZoomMeetingAsync(string refreshAccessToken,string startTime, string topic, string duration, string password)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            if (string.IsNullOrEmpty(refreshAccessToken))
            {
                return RedirectToAction("Error");
            }

            var response = await _zoomService.CreateZoomMeetingAsync(refreshAccessToken,startTime, topic, duration, password);
            
            return Json(response, JsonRequestBehavior.AllowGet);
        }

        //public async Task<ActionResult> ExchangeForLongLivedTokenAsync(string token)
        //{
        //    System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
        //    if (string.IsNullOrEmpty(token))
        //    {
        //        return RedirectToAction("Error");
        //    }

        //    token = await _threadsService.ExchangeForLongLivedTokenAsync(token);


        //    return Json(token, JsonRequestBehavior.AllowGet);  // Create a view to show success or token
        //}
    }
}