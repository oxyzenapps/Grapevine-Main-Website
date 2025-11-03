using grapevine.io.Models;
using Newtonsoft.Json;
using OxyzenHomes;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using Tweetinvi.Core.Models.Properties;

namespace oxyzenapp.Controllers
{
    public class ExotelController : ApiController
    {
        private ConnnectionMaster con = new ConnnectionMaster();
        private static string App_ID = "10";
        // GET api/<controller>
        [HttpGet]
        public HttpResponseMessage Get()
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>();

            parameters = HttpContext.Current.Request.QueryString.Keys.Cast<string>().ToDictionary(k => k, v => HttpContext.Current.Request.QueryString[v]);
            string json = JsonConvert.SerializeObject(parameters);
            JsonObj Result = JsonConvert.DeserializeObject<JsonObj>(json);
            var guid = Guid.NewGuid();
            var type = "Exotel" + guid.ToString();
            con.InsertUpdateCommand("insert into glivebooks.dbo.ExotelWebhookTestData values('" + json + "',getdate(),'" + type + "')");
            if (Result.OutgoingPhoneNumber != null)
            {
                string AppListingID = Result.OutgoingPhoneNumber.ToString();
                 
                type= "ExotelNumber" + guid.ToString();
                var datanumber = Result.Legs0Number.ToString();
                con.InsertUpdateCommand("insert into glivebooks.dbo.ExotelWebhookTestData values('" + datanumber + "',getdate(),'" + type + "')");
                string AssociateFeedchannel = Get_feedchannel_phone(Result.Legs0Number.ToString());
                if (AppListingID == null)
                {
                    AppListingID = "";
                }
                type = "ExotelID" + guid.ToString();
                con.InsertUpdateCommand("insert into glivebooks.dbo.ExotelWebhookTestData values('" + AssociateFeedchannel + "',getdate(),'" + type + "')");
                DataTable dtH = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.[OH_Get_Lead_App_Project ] @Action='GetProject',@AppID='"+ App_ID + "',@AppAccountID='0',@AppListingID ='" + AppListingID + @"',
                                    @AppProjectID='',@AppProjectName='',@AppProjectCity='',@AppProjectLocality='',@AssociateEmailID='',@AssociateFeedchannelID='"+ AssociateFeedchannel + @"',
                                    @AssociatePhoneNo='" + datanumber + "'");

                type = "ExotelProcID" + guid.ToString();
                for (int p = 0; p < dtH.Rows.Count; p++)
                {
                    string AppAccountID = dtH.Rows[0]["AppAccountID"].ToString();
                    string ProjectID = dtH.Rows[0]["Project_ID"].ToString();
                    string AppProjectID = dtH.Rows[0]["App_ProjectID"].ToString();
                    string AssociateFeedChannelID = dtH.Rows[0]["AssociateFeedChannelID"].ToString();
                    con.InsertUpdateCommand("insert into glivebooks.dbo.ExotelWebhookTestData values('" + AssociateFeedChannelID + "',getdate(),'" + type + "')");

                    string EntityFeedChannelID = dtH.Rows[0]["EntityFeedChannelID"].ToString();
                    if (ProjectID != "0" && ProjectID != "")
                    {
                        DataTable dataTable = new DataTable("LeadsData");
                        dataTable.Columns.Add("ProjectID", typeof(string));
                        dataTable.Columns.Add("Leadformno", typeof(string));
                        dataTable.Columns.Add("LeadId", typeof(string));
                        dataTable.Columns.Add("fullname", typeof(string));
                        dataTable.Columns.Add("MobileCountryCode", typeof(string));
                        dataTable.Columns.Add("phoneno", typeof(string));
                        dataTable.Columns.Add("email", typeof(string));
                        dataTable.Columns.Add("City", typeof(string));
                        dataTable.Columns.Add("finalizetime", typeof(string));
                        dataTable.Columns.Add("createddate", typeof(string));
                        dataTable.Columns.Add("Message", typeof(string));
                        dataTable.Columns.Add("SourceType", typeof(string));
                        dataTable.Columns.Add("ThirdPartyAppID", typeof(string));
                        dataTable.Columns.Add("ThirdPartyProjectid", typeof(string));
                        dataTable.Columns.Add("Customeraddress", typeof(string));
                        dataTable.Columns.Add("Customerlocality", typeof(string));
                        dataTable.Columns.Add("ThirdPartyLeadAppID", typeof(string));
                        dataTable.Columns.Add("EntityFeedChannelID", typeof(string));
                        dataTable.Columns.Add("FacebookUserID", typeof(string));
                        dataTable.Columns.Add("AssociateFeedChannelID", typeof(string));
                        dataTable.Columns.Add("ADID", typeof(string));
                        dataTable.Columns.Add("MediaURL", typeof(string));

                        var ob = Result;
                        string Leads_FormNo = ob.OutgoingPhoneNumber;
                        string LeadID = ob.CallSid;
                        string full_name = "Change Name";

                        string country_code = "+91";
                        string From = ob.From;
                        string res = From.Substring(0, 1);
                        if (res == "0")
                        {
                            From = From.Remove(0, 1);
                        }
                        string lead_phone = ob.From;
                        string email = From + "@grapevine.work";
                        string message = "";
                        var MediaURL = ob.RecordingUrl;
                        var finalizetime = ob.EndTime;
                        var Created_Date = ob.StartTime;
                        dataTable.Rows.Add(ProjectID, Leads_FormNo, LeadID, full_name, country_code, lead_phone, email, "", finalizetime, Created_Date, message, dtH.Rows[0]["SourceType"].ToString(), App_ID, AppProjectID, "", "", "", EntityFeedChannelID, "", AssociateFeedChannelID, "", MediaURL);
                        try
                        {
                            int ds = con.ExecuteLeads(dataTable);
                            con.InsertUpdateCommand("exec oxyzen_homes.dbo.[crm_syncleads] @EntityFeedChannelID='" + EntityFeedChannelID + "',@ProjectID='" + ProjectID + @"',
                                    @MobileCountryCode='" + country_code + "',@Phone_Number='" + lead_phone + "',@AssociateFeedChannelID='" + AssociateFeedChannelID + "' ");
                        }
                        catch (Exception ex)
                        {
                        }
                    }
                }

            }
            else
            {
                con.InsertUpdateCommand("insert into glivebooks.dbo.MyOperatorWebhook values('Error',getdate())");
                return new HttpResponseMessage(HttpStatusCode.OK);
            }
                return null;
        }
        public string Get_feedchannel_phone(string MobileNo)
        {
            string FeedChannelID = "";
            DataTable dt = con.GetRecordWithDataTable("select glivebooks.dbo.crm_feed_get_feedchannel_from_phone('" + MobileNo + "')");
            if (dt.Rows.Count > 0)
            {
                FeedChannelID = dt.Rows[0][0].ToString();
            }
            return FeedChannelID;
        }
        public class JsonObj
        {
            public string CallSid { get; set; }
            public string CallFrom { get; set; }
            public string CallTo { get; set; }
            public string Direction { get; set; }
            public string ForwardedFrom { get; set; }
            public string Created { get; set; }
            public string DialCallDuration { get; set; }
            public string RecordingUrl { get; set; }
            public string StartTime { get; set; }
            public string EndTime { get; set; }
            public string DialCallStatus { get; set; }
            public string CallType { get; set; }
            public string DialWhomNumber { get; set; }
            public string ProcessStatus { get; set; }
            public string flow_id { get; set; }
            public string tenant_id { get; set; }
            public string From { get; set; }
            public string To { get; set; }
            public string CurrentTime { get; set; }
            public string OutgoingPhoneNumber { get; set; }

            [JsonProperty("Legs[0][Number]")]
            public string Legs0Number { get; set; }

            [JsonProperty("Legs[0][Type]")]
            public string Legs0Type { get; set; }

            [JsonProperty("Legs[0][OnCallDuration]")]
            public string Legs0OnCallDuration { get; set; }

            [JsonProperty("Legs[0][CallerId]")]
            public string Legs0CallerId { get; set; }

            [JsonProperty("Legs[0][CauseCode]")]
            public string Legs0CauseCode { get; set; }

            [JsonProperty("Legs[0][Cause]")]
            public string Legs0Cause { get; set; }
        }


        [HttpPost]
        // POST api/<controller>
        public async Task<HttpResponseMessage> Post([FromBody] object data)
        {
            //string json = null;
            //json = HttpContext.Request.Form["json"];
            con.InsertUpdateCommand("insert into glivebooks.dbo.ExotelWebhookTestData values('InsertExotel',getdate())");

            //string json = JsonConvert.SerializeObject(data);
            con.InsertUpdateCommand("insert into glivebooks.dbo.ExotelWebhookTestData values('" + data + "',getdate())");

            string json = JsonConvert.SerializeObject(data);
            //JsonObj Result = JsonConvert.DeserializeObject<JsonObj>(json);

            //if (Result._di != null)
            //{
            //    string AppListingID = Result._di.ToString();
            //    if (AppListingID == null)
            //    {
            //        AppListingID = "";
            //    }
            //    DataTable dtH = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.[OH_Get_Lead_App_Project] @Action='GetProject',@AppAccountID='42',@AppListingID ='" + AppListingID + @"',
            //                        @AppProjectID='',@AppProjectName='',@AppProjectCity='',@AppProjectLocality='',@AssociateEmailID=''");
            //    for (int p = 0; p < dtH.Rows.Count; p++)
            //    {
            //        string ProjectID = dtH.Rows[0]["Project_ID"].ToString();
            //        string AppProjectID = dtH.Rows[0]["App_ProjectID"].ToString();
            //        string AssociateFeedChannelID = dtH.Rows[0]["AssociateFeedChannelID"].ToString();
            //        string EntityFeedChannelID = dtH.Rows[0]["EntityFeedChannelID"].ToString();
            //        if (ProjectID != "0" && ProjectID != "")
            //        {
            //            DataTable dataTable = new DataTable("LeadsData");
            //            dataTable.Columns.Add("ProjectID", typeof(string));
            //            dataTable.Columns.Add("Leadformno", typeof(string));
            //            dataTable.Columns.Add("LeadId", typeof(string));
            //            dataTable.Columns.Add("fullname", typeof(string));
            //            dataTable.Columns.Add("MobileCountryCode", typeof(string));
            //            dataTable.Columns.Add("phoneno", typeof(string));
            //            dataTable.Columns.Add("email", typeof(string));
            //            dataTable.Columns.Add("City", typeof(string));
            //            dataTable.Columns.Add("finalizetime", typeof(string));
            //            dataTable.Columns.Add("createddate", typeof(string));
            //            dataTable.Columns.Add("Message", typeof(string));
            //            dataTable.Columns.Add("SourceType", typeof(string));
            //            dataTable.Columns.Add("ThirdPartyAppID", typeof(string));
            //            dataTable.Columns.Add("ThirdPartyProjectid", typeof(string));
            //            dataTable.Columns.Add("Customeraddress", typeof(string));
            //            dataTable.Columns.Add("Customerlocality", typeof(string));
            //            dataTable.Columns.Add("ThirdPartyLeadAppID", typeof(string));
            //            dataTable.Columns.Add("EntityFeedChannelID", typeof(string));
            //            dataTable.Columns.Add("FacebookUserID", typeof(string));
            //            dataTable.Columns.Add("AssociateFeedChannelID", typeof(string));
            //            dataTable.Columns.Add("ADID", typeof(string));
            //            dataTable.Columns.Add("MediaURL", typeof(string));

            //            var ob = Result;
            //            string Leads_FormNo = ob._di;
            //            string LeadID = ob._ai + ":" + ob._st;
            //            string full_name = "Change Name";
            //            string country_code = ob._cy;
            //            string lead_phone = ob._cl;
            //            string email = ob._cr + "@grapevine.work";
            //            //string message = "department_id:" + ob.department_id + ",department_name:" + ob.department_name + ",state:" + ob.state;
            //            string message = "";
            //            var MediaURL = ob._fu;
            //            var Created_Date2 = Epoch2UTCNow(ob._st);
            //            //var Created_Date = "2022-10-28 00:38:48.877";
            //            string Created_Date = Created_Date2.ToString("yyyy-MM-dd HH:mm:ss");
            //            var st = Leads_FormNo + "," + LeadID + "," + full_name + "," + country_code + "," + lead_phone + "," + email + "," + MediaURL + "," + Created_Date;
            //            var App_ID = "9";
            //            //con.InsertUpdateCommand("insert into glivebooks.dbo.ExotelWebhookTestData values('" + MediaURL + "',getdate())");

            //            dataTable.Rows.Add(ProjectID, Leads_FormNo, LeadID, full_name, country_code, lead_phone, email, "", Created_Date, Created_Date, message, dtH.Rows[0]["SourceType"].ToString(), App_ID, AppProjectID, "", "", "", EntityFeedChannelID, "", AssociateFeedChannelID, "", MediaURL);
            //            try
            //            {
            //                int ds = con.ExecuteLeads(dataTable);

            //                con.InsertUpdateCommand("exec oxyzen_homes.dbo.[crm_syncleads] @EntityFeedChannelID='" + EntityFeedChannelID + "',@ProjectID='" + ProjectID + @"',
            //                        @MobileCountryCode='" + country_code + "',@Phone_Number='" + lead_phone + "'");
            //                //con.InsertUpdateCommand("insert into glivebooks.dbo.ExotelWebhookTestData values('" + st + "',getdate())");
            //            }
            //            catch (Exception ex)
            //            {
            //            }
            //        }
            //        else
            //        {
            //            string x = "";
            //        }

            //    }
            //    return new HttpResponseMessage(HttpStatusCode.OK);
            //}
            //else
            //{
            //    con.InsertUpdateCommand("insert into glivebooks.dbo.ExotelWebhookTestData values('Error',getdate())");
            //    return new HttpResponseMessage(HttpStatusCode.OK);
            //}
            return new HttpResponseMessage(HttpStatusCode.OK);

        }


        // PUT api/<controller>/5
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<controller>/5
        public void Delete(int id)
        {
        }
    }
}