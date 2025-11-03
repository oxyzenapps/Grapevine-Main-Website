using oxyzenapp.Models;
using OxyzenHomes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Mvc;

namespace oxyzenapp.Controllers
{
    public class OnlineMeetingController : Controller
    {
        private readonly ZoomService _zoomService;
        private ConnnectionMaster con = new ConnnectionMaster();
        public OnlineMeetingController()
        {
            //_instagramService = new InstagramService(new HttpClient()); // Replace with DI if you're using it
            _zoomService = new ZoomService(); // Replace with DI if you're using it
        }
        public async Task<ActionResult> CreateMeeting(string MeetingName, string HostFeedchannelID,string ActivityChannel,string Password,string StartDate,
            string StartTime,string Duration)
        {
            string SocialMediaID = "";
            string ChannelName = "";
            DataTable dt = con.GetRecordWithDataTable("select * from glivebooks.dbo.crm_activity_channel where ActivityChannelID='"+ ActivityChannel + "'");
            if (dt.Rows.Count > 0)
            {
                SocialMediaID = dt.Rows[0]["SocialMediaID"].ToString();
                ChannelName = dt.Rows[0]["Channel_Description"].ToString();
            }
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            if(ChannelName == "Zoom Meet")
            {
                dt = con.GetRecordWithDataTable(@"exec ode.dbo.[ode_Insert_SocialMediaContact] @Action = 'Get', @FeedChannelID = '" + HostFeedchannelID + @"', 
                                                    @SocialMediaSystemID = '',@Social_Media_Id='" + SocialMediaID + "'");
                if (dt.Rows.Count > 0)
                {
                    string refreshAccessToken = dt.Rows[0]["Contact_Social_Access_Token"].ToString();
                    // Combine both into a DateTime object
                    DateTime localDateTime = DateTime.Parse($"{StartDate} {StartTime}");

                    // Convert to UTC (Zoom requires UTC time)
                    DateTime utcDateTime = localDateTime.ToUniversalTime();

                    // Format as Zoom expects (ISO 8601 with Z)
                    string zoomStartTime = utcDateTime.ToString("yyyy-MM-ddTHH:mm:ssZ");
                    var zoomTokenResponse = await _zoomService.CreateZoomMeetingAsync(refreshAccessToken, zoomStartTime, MeetingName, Duration, Password);
                    return Json(zoomTokenResponse, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    throw new Exception("Zoom account not found!");
                }
                
            }
            else
            {
                return Json("", JsonRequestBehavior.AllowGet);
            }
        }
    }
}