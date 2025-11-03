using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using OxyzenHomes;
using Newtonsoft.Json;
using System.Data;
using System.IO;

namespace oxyzenapp.Controllers
{
    public class GrapevineWhatsappMessageAPIController : ApiController
    {
        //static string Path1 = System.Web.HttpContext.Current.Server.MapPath("~/WhatsAppAPIMedia/");

        private ConnnectionMaster con = new ConnnectionMaster();
        private workplaceController workplace = new workplaceController();
        [System.Web.Mvc.HttpGet]
        public HttpResponseMessage Get()
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(HttpContext.Current.Request.QueryString["hub.challenge"])
            };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("text/plain");
            return response;
        }
        // GET api/<controller>/5
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<controller>
        //public void Post([FromBody]string value)
        //{
        //}
        public async Task<HttpResponseMessage> Post([FromBody] object data)
        {
            try
            {
                //con.InsertUpdateCommand("insert into glivebooks.dbo.ExotelWebhookTestData values('InsertWhatsapp',getdate(),'WhatsApp')");
                con.InsertUpdateCommand("insert into glivebooks.dbo.ExotelWebhookTestData values('" + data + "',getdate(),'WhatsApp')");
                string json = JsonConvert.SerializeObject(data);

                JsonObj Obj = JsonConvert.DeserializeObject<JsonObj>(json);
                var Result= Obj.entry[0].changes[0].value;
                var Field= Obj.entry[0].changes[0].field;
                if (Field == "message_template_status_update")
                {
                    var eventName = Result.@event;
                    var message_template_name = Result.message_template_name;
                    con.InsertUpdateCommand("exec glivebooks.dbo.[crm_Insert_Update_ListCampaignMessages] @Action='Update Template Status',@TemplateStatusID='" + eventName + @"',
                            @TemplateName ='" + message_template_name + "'");
                }
                else
                {
                    if (Result.statuses != null)
                    {
                        if (Result.statuses.Count > 0)
                        {
                            for (int i = 0; i < Result.statuses.Count; i++)
                            {
                                var date = Epoch2UTCNow(int.Parse(Result.statuses[i].timestamp));
                                string StatusDateTime = date.ToString();
                                var dd = DateTime.Parse(StatusDateTime);
                                StatusDateTime = dd.ToString("yyyy-MM-dd HH:mm:ss");
                                con.InsertUpdateCommand(@"exec glivebooks.dbo.crm_insert_feed_message_app_reference @Action='Update status',@FeedID='0',@ActivityChannelID='CHN-4',@MessageID='" + Result.statuses[i].id + @"',
                                @Status='" + Result.statuses[i].status + "',@ReceipentID='" + Result.statuses[i].recipient_id + "',@StatusDateTime='" + StatusDateTime + "'");
                            }
                        }
                    }                    
                    else
                    {
                        if (Result.metadata.phone_number_id != null)
                        {
                            var AppListingID = Result.metadata.phone_number_id;
                            if (AppListingID == null)
                            {
                                AppListingID = "";
                            }
                            DataTable dtH = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.[OH_Get_Lead_App_Project] @Action='GetProject',@AppID='12',@AppAccountID='0',@AppListingID ='" + AppListingID + @"',
                                    @AppProjectID='',@AppProjectName='',@AppProjectCity='',@AppProjectLocality='',@AssociateEmailID=''");
                            for (int p = 0; p < dtH.Rows.Count; p++)
                            {
                                string AppAccountID = dtH.Rows[0]["AppAccountID"].ToString();
                                string ProjectID = dtH.Rows[0]["Project_ID"].ToString();
                                string AppProjectID = dtH.Rows[0]["App_ProjectID"].ToString();
                                string AssociateFeedChannelID = dtH.Rows[0]["AssociateFeedChannelID"].ToString();
                                string EntityFeedChannelID = dtH.Rows[0]["EntityFeedChannelID"].ToString();
                                string PageFeedChannelID = dtH.Rows[0]["PageFeedChannelID"].ToString();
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
                                    string Lead_AssociateFeedChannelID = "";
                                    string LeadFeedChannelID = "";

                                    var ob = Result;
                                    foreach (var da in ob.messages)
                                    {
                                        //DataTable dtp = con.GetRecordWithDataTable("exec oxyzen_homes.[dbo].[OH_get_projects] @ProjectID='" + ProjectID + @"',
                                        //@ProjectName='',@FeedID='0',@ProjectTypeID='0',@CHSRWAID='0',@CityID='0',@LocalityID='0',@PageID='1',@PageSize='1'");
                                        //if (dtp.Rows.Count > 0)
                                        //{
                                        //    Project_FeedChannelID = dtp.Rows[0]["FeedChannelID"].ToString();
                                        //}
                                        string lead_phone = da.from;
                                        string full_name = ob.contacts[0].profile.name;
                                        string email = lead_phone + "@grapevine.work";
                                        var FacebookUserID = ob.contacts[0].wa_id;
                                        string message = "";
                                        var type = da.type;
                                        string Media_ID = "";
                                        var Docfilename = "";
                                        var latitude = "";
                                        var longitude = "";
                                        var LocationName = "";
                                        var LocationUrl = "";
                                        if (type == "image")
                                        {
                                            if (da.image.caption != null && da.image.caption != "undefined" && da.image.caption != "null")
                                            {
                                                message = da.image.caption;
                                            }
                                            Media_ID = da.image.id;
                                        }
                                        else if (type == "video")
                                        {
                                            if (da.video.caption != null && da.video.caption != "undefined" && da.video.caption != "null")
                                            {
                                                message = da.video.caption;
                                            }
                                            Media_ID = da.video.id;
                                        }
                                        else if (type == "text")
                                        {
                                            message = da.text.body;
                                        }
                                        else if (type == "document")
                                        {
                                            if (da.document.caption != null && da.document.caption != "undefined" && da.document.caption != "null")
                                            {
                                                message = da.document.caption;
                                            }
                                            Media_ID = da.document.id;
                                            Docfilename = da.document.filename;
                                        }
                                        else if (type == "location")
                                        {
                                            latitude = da.location.latitude;
                                            longitude = da.location.longitude;
                                            LocationName = da.location.name;
                                            LocationUrl = da.location.url;
                                        }
                                        string search_text = "";
                                        string country_code = "";
                                        DataTable dtm = con.GetRecordWithDataTable("select * from ode.dbo.UDF_Parse_Mobile_Number('','" + lead_phone + "')");
                                        if (dtm.Rows.Count > 0)
                                        {
                                            country_code = dtm.Rows[0]["Country_Code"].ToString();
                                            search_text = dtm.Rows[0]["Phone_Number"].ToString();

                                        }
                                        DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.[crm_get_Lead_Project] @LoginFeedChannelID='',@EntityFeedChannelID='" + EntityFeedChannelID + @"',
                                            @AssociateFeedChannelID = '', @status = '', @Leadtagvalue = '" + ProjectID + "', @search_text = '" + search_text + @"',
                                            @date = '', @associateID = '', @date1 = '', @stage = '', @CampaignID = '',
                                            @MediaID = '', @Source = '', @PipelineThreshold1 = '0', @PipelineThreshold2 = '100',
                                            @Index = 0, @PageID = '1', @PageSize = '1', @LeadThreadID = '', @AgencyFeedChannelID = '0',
                                            @AgencyContactFeedChannelID = ''");
                                        if (dt.Rows.Count > 0)
                                        {
                                            Lead_AssociateFeedChannelID = dt.Rows[0]["AssociateFeedChannelID"].ToString();
                                            LeadFeedChannelID = dt.Rows[0]["FeedChannelID"].ToString();
                                            if (message.ToLower() == "stop")
                                            {
                                                con.InsertUpdateCommand("exec glivebooks.dbo.[crm_Insert_Update_ListCampaignMessages] @Action='STOP',@ActivityChannelID='CHN-4',@ReceipentID='" + FacebookUserID + @"',
                                                         @EntityFeedChannelID ='" + EntityFeedChannelID + "',@PageFeedChannelID ='" + PageFeedChannelID + "'");
                                                var ReturnText = "Hey, you have successfully unsubscribed and won’t receive any further messages from us.";
                                                var resultStop = workplace.SendMediaMessage(AppAccountID, AppListingID, EntityFeedChannelID,
                                                                            "CHN-4", LeadFeedChannelID, PageFeedChannelID,
                                                                            "text", "", ReturnText, "0","0","","","12","");

                                                return null;
                                            }
                                        }
                                        else
                                        {
                                            string Leads_FormNo = ob.metadata.phone_number_id;
                                            string LeadID = da.id;
                                            string From = lead_phone;
                                            string res = From.Substring(0, 1);
                                            if (res == "0")
                                            {
                                                From = From.Remove(0, 1);
                                            }
                                            //string email = From + "@grapevine.work";

                                            var MediaURL = "";
                                            var date = Epoch2UTCNow(int.Parse(da.timestamp));
                                            string DateNew = date.ToString();
                                            var dd = DateTime.Parse(DateNew);
                                            DateNew = dd.ToString("yyyy-MM-dd HH:mm:ss");
                                            var finalizetime = DateNew;
                                            var Created_Date = DateNew;
                                            var App_ID = "12";
                                            dataTable.Rows.Add(ProjectID, Leads_FormNo, LeadID, full_name, "", lead_phone, email, "", finalizetime, Created_Date, message, dtH.Rows[0]["SourceType"].ToString(), App_ID, AppProjectID, "", "", "", EntityFeedChannelID, FacebookUserID, AssociateFeedChannelID, "", MediaURL);
                                            try
                                            {
                                                int ds = con.ExecuteLeads(dataTable);
                                                con.InsertUpdateCommand("exec oxyzen_homes.dbo.[crm_syncleads] @EntityFeedChannelID='" + EntityFeedChannelID + "',@ProjectID='" + ProjectID + @"',
                                                        @MobileCountryCode='" + country_code + "',@Phone_Number='" + lead_phone + "',@AssociateFeedChannelID='" + Lead_AssociateFeedChannelID + "'");
                                                            DataTable dt2 = con.GetRecordWithDataTable("exec glivebooks.dbo.[crm_get_Lead_Project] @LoginFeedChannelID='',@EntityFeedChannelID='" + EntityFeedChannelID + @"',
                                                        @AssociateFeedChannelID = '', @status = '', @Leadtagvalue = '" + ProjectID + "', @search_text = '" + search_text + @"',
                                                        @date = '', @associateID = '', @date1 = '', @stage = '', @CampaignID = '',
                                                        @MediaID = '', @Source = '', @PipelineThreshold1 = '0', @PipelineThreshold2 = '100',
                                                        @Index = 0, @PageID = '1', @PageSize = '1', @LeadThreadID = '', @AgencyFeedChannelID = '0',
                                                        @AgencyContactFeedChannelID = ''");
                                                if (dt2.Rows.Count > 0)
                                                {
                                                    Lead_AssociateFeedChannelID = dt2.Rows[0]["AssociateFeedChannelID"].ToString();
                                                    LeadFeedChannelID = dt2.Rows[0]["FeedChannelID"].ToString();
                                                }
                                                string MediaLink = "";
                                                string MediaType = "";
                                                string Location_Contact_Details = "";
                                                ProjectDetail Proj = new ProjectDetail();
                                                for (int i = 1; i <= 5; i++)
                                                {
                                                    DataTable dtw = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_insert_knowledge_base_initial_share @Action='Get', @EntityFeedChannelID='" + EntityFeedChannelID + @"',
                                                    @ProjectID = '" + ProjectID + "', @ShareWhat = '" + i + "'");
                                                    if (dtw.Rows.Count > 0)
                                                    {
                                                        for (int j = 0; j < dtw.Rows.Count; j++)
                                                        {
                                                            if (i == 1)
                                                            {
                                                                MediaType = "image";
                                                                MediaLink = dtw.Rows[j]["FINALPATH"].ToString();
                                                            }
                                                            else if (i == 2)
                                                            {
                                                                MediaType = "document";
                                                                MediaLink = dtw.Rows[j]["FINALPATH"].ToString();
                                                            }
                                                            else if (i == 3)
                                                            {
                                                                MediaType = "video";
                                                                MediaLink = dtw.Rows[j]["FINALPATH"].ToString();
                                                            }
                                                            else if (i == 4)
                                                            {
                                                                MediaType = "audio";
                                                                MediaLink = dtw.Rows[j]["FINALPATH"].ToString();
                                                            }
                                                            else if (i == 5)
                                                            {
                                                                MediaType = "text";
                                                                MediaLink = dtw.Rows[j]["FINALPATH"].ToString();
                                                                Location_Contact_Details = dtw.Rows[j]["FeedText"].ToString();
                                                            }
                                                            var result2 = workplace.SendMediaMessage(AppAccountID, AppListingID, EntityFeedChannelID,
                                                                            "CHN-4", LeadFeedChannelID, PageFeedChannelID,
                                                                            MediaType, MediaLink, Location_Contact_Details, "0", "0", "","","12", "");

                                                            //var result2 = workplace.SendMediaMessage( MediaLink, MediaType, Location_Contact_Details,
                                                            //    LeadFeedChannelID, EntityFeedChannelID, "CHN-4", PageFeedChannelID, "", "", "", "0");
                                                        }
                                                    }
                                                }
                                                string CodeUrl = "";
                                                string CodedUrl = "";
                                                var Url = "https://www.grapevine.work/Home/Projects?ProjectID=" + ProjectID + "&From=ProjectPage";
                                                DataTable dtsh = con.GetRecordWithDataTable("declare @CodedUrl Varchar(max)='" + CodeUrl + @"';exec glivebooks.dbo.crm_insert_feed_Short_url @Action='Insert',
                                                        @Url='" + Url + "',@CodedUrl=@CodedUrl output;select @CodedUrl as CodedUrl ");
                                                if (dtsh.Rows.Count > 0)
                                                {
                                                    CodedUrl = dtsh.Rows[0]["CodedUrl"].ToString();
                                                    var ShortUrlresult = workplace.SendMediaMessage(AppAccountID, AppListingID, EntityFeedChannelID,
                                                                            "CHN-4", LeadFeedChannelID, PageFeedChannelID,
                                                                            "text", "", CodedUrl, "0", "0", "","","12", "");

                                                    //var ShortUrlresult = workplace.SendMediaMessage("", "text", CodedUrl,
                                                    //        LeadFeedChannelID, EntityFeedChannelID, "CHN-4", PageFeedChannelID, "", "", "", "", "0");
                                                }

                                                DataTable dtpr = con.GetRecordWithDataTable("exec oxyzen_homes.[dbo].[OH_get_projects] @ProjectID='" + ProjectID + @"',
                                                    @ProjectName='',@FeedID='0',@ProjectTypeID='0',@CHSRWAID='0',@CityID='0',@LocalityID='0',@PageID='1',@PageSize='1'");
                                                if (dtpr.Rows.Count > 0)
                                                {
                                                    //PageFeedChannelID = dtpr.Rows[0]["FeedChannelID"].ToString();
                                                    Proj.Project_Name = dtpr.Rows[0]["Project_Name"].ToString();
                                                    Proj.Site_Address = dtpr.Rows[0]["Site_Address"].ToString();
                                                    Proj.Longitude = dtpr.Rows[0]["Longitude"].ToString();
                                                    Proj.Lattitude = dtpr.Rows[0]["Lattitude"].ToString();
                                                    var obj = new
                                                    {
                                                        longitude = Proj.Longitude,
                                                        latitude = Proj.Lattitude,
                                                        name = Proj.Project_Name,
                                                        address = Proj.Site_Address
                                                    };
                                                    Location_Contact_Details = JsonConvert.SerializeObject(obj);
                                                    var result = workplace.SendMediaMessage(AppAccountID, AppListingID, EntityFeedChannelID,
                                                                            "CHN-4", LeadFeedChannelID, PageFeedChannelID,
                                                                            "location", MediaLink, Location_Contact_Details, "0", "0", "","","12", "");

                                                    //var result = workplace.SendMediaMessage( MediaLink, "location", Location_Contact_Details,
                                                    //    LeadFeedChannelID, EntityFeedChannelID, "CHN-4", PageFeedChannelID, "", "", "", "", "0");
                                                }
                                                string city = "";
                                                string country = "";
                                                string countrycode = "";
                                                string state = "";
                                                string street = "";
                                                DataTable dt_c = con.GetRecordWithDataTable("select * from  glivebooks.dbo.[crm_feed_Get_FeedChannel_Details] (" + Lead_AssociateFeedChannelID + ")");
                                                if (dt_c.Rows.Count > 0)
                                                {
                                                    for (int i = 0; i < dt_c.Rows.Count; i++)
                                                    {
                                                        Proj.ContactID = dt_c.Rows[i]["applicant_id"].ToString();
                                                        Proj.dob_formatted = dt_c.Rows[i]["dob_formatted"].ToString();
                                                        Proj.email = dt_c.Rows[i]["email"].ToString();
                                                        Proj.full_name = dt_c.Rows[i]["title"].ToString();
                                                        Proj.mobile = dt_c.Rows[i]["mobile"].ToString();
                                                    }
                                                    DataSet dt_ld = con.GetRecordWithDataset(@"exec glivebooks.dbo.crm_get_feed_login_details  '" + Proj.ContactID + "'");
                                                    if (dt_ld.Tables[1].Rows.Count > 0)
                                                    {
                                                        for (int i = 0; i < dt_ld.Tables[1].Rows.Count; i++)
                                                        {
                                                            city = dt_ld.Tables[1].Rows[i]["district_name"].ToString();
                                                            country = dt_ld.Tables[1].Rows[i]["Country"].ToString();
                                                            countrycode = dt_ld.Tables[1].Rows[i]["Country_Code"].ToString();
                                                            state = dt_ld.Tables[1].Rows[i]["State"].ToString();
                                                            street = dt_ld.Tables[1].Rows[i]["Locality"].ToString();
                                                        }
                                                    }
                                                    var obj2 = new[]
                                                    {
                                                        new
                                                        {
                                                            addresses = new[]
                                                            {
                                                                new
                                                                {
                                                                    city = city,
                                                                    country = country,
                                                                    country_code = country_code,
                                                                    state = state,
                                                                    street = street,
                                                                    type = "",
                                                                    zip = ""
                                                                },
                                                            },
                                                            birthday = Proj.dob_formatted,
                                                            emails = new[]
                                                            {
                                                                new
                                                                {
                                                                    email = Proj.email,
                                                                    type = ""
                                                                },
                                                            },
                                                            name = new
                                                                {
                                                                    first_name = Proj.full_name,
                                                                    formatted_name = Proj.full_name,
                                                                    last_name = Proj.full_name
                                                                },
                                                            phones = new[]
                                                            {
                                                                new
                                                                {
                                                                    phone = Proj.mobile
                                                                },
                                                            },
                                                        }
                                                    };
                                                    Location_Contact_Details = JsonConvert.SerializeObject(obj2);
                                                    var result3 = workplace.SendMediaMessage(AppAccountID, AppListingID, EntityFeedChannelID,
                                                                            "CHN-4", LeadFeedChannelID, PageFeedChannelID,
                                                                            "contacts", MediaLink, Location_Contact_Details, "0", "0", "","","12", "");

                                                    //var result3 = workplace.SendMediaMessage( MediaLink, "contacts", Location_Contact_Details,
                                                    //            LeadFeedChannelID, EntityFeedChannelID, "CHN-4", PageFeedChannelID, "", "", "", "", "0");
                                                }                                                
                                            }
                                            catch (Exception ex)
                                            {
                                            }
                                        }
                                        con.InsertUpdateCommand("exec ode.dbo.ode_Insert_SocialMediaContact @Action='insert',@Contact_Social_Media_ID='" + email + @"',
                                                @FeedChannelID='0',@Social_Media_ID='14', @Contact_Social_Media_Name='" + full_name + @"', 
                                                @IsConnect='0', @SocialMediaSystemID = '" + FacebookUserID + "'");
                                        
                                        var FeedObjectTypeID = "1";
                                        string FeedID = "0";
                                        if (type == "image" || type == "video" || type == "document")
                                        {
                                            FeedObjectTypeID = "31";
                                        }
                                        else if (type == "location")
                                        {
                                            FeedObjectTypeID = "4";
                                        }
                                        else if (type == "contacts")
                                        {
                                            FeedObjectTypeID = "3";
                                        }
                                        if (da.context != null)
                                        {
                                            var C_from = da.context.from;
                                            var C_id = da.context.id;
                                            DataTable dtc = con.GetRecordWithDataTable("exec glivebooks.dbo.[crm_insert_feed_message_app_reference] @Action='Get Message Template'," +
                                                "@ActivityChannelID ='CHN-4',@SenderID='" + lead_phone + @"', @ReplyToMessageID = '" + C_id + "'");
                                            if (dt.Rows.Count > 0)
                                            {
                                                string ResponseByFeedChannelID = dtc.Rows[0]["ResponseByFeedChannelID"].ToString();
                                                FeedID = dtc.Rows[0]["FeedID"].ToString();
                                                if (FeedID !="" && FeedID !="0")
                                                {
                                                    workplace.Insert_Crm_Feed_Share(FeedID, message, PageFeedChannelID, "3", "", "", "", "1", Lead_AssociateFeedChannelID, "true",
                                                       ResponseByFeedChannelID);
                                                }
                                                
                                            }

                                        }
                                        else
                                        {
                                            DataTable dt3 = con.GetRecordWithDataTable("exec glivebooks.dbo.[crm_Insert_Feed] @FeedChannelID='" + PageFeedChannelID + @"'
                                         ,@FormatText=N'" + message.Replace("'", @"''") + @"',@FeedObjectTypeID='" + FeedObjectTypeID + "',@FeedByFeedChannelID='" + LeadFeedChannelID + @"'
                                         ,@CRMActivityChannelID='CHN-4',@FeedVisibilityID='4', @Target_Object_ID='" + Lead_AssociateFeedChannelID + @"', @IsMessageFeed='1',@IsPosted='1',@FeedID=0");

                                            FeedID = dt3.Rows[0][0].ToString();
                                        }
                                        if (FeedID != "" && FeedID != "0")
                                        {
                                            var alert = workplace.SendMessageNotification(LeadFeedChannelID, "", "0", PageFeedChannelID, "Message", FeedID, "", "", "", "");
                                            if (type == "image" || type == "video" || type == "document")
                                            {
                                                string Accesstoken = "";
                                                string Response = "";
                                                string Response2 = "";
                                                DataTable dta = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.OH_Get_App_account @AppID=12,@EntityFeedChannelID='" + EntityFeedChannelID + "'");
                                                if (dta.Rows.Count > 0)
                                                {
                                                    Accesstoken = dta.Rows[0]["Accesstoken"].ToString();
                                                }
                                                string url = "https://graph.facebook.com/v15.0/" + Media_ID;
                                                HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create(url);
                                                webRequest.Method = "GET";
                                                webRequest.ContentType = "application/json";
                                                webRequest.Accept = "*/*";
                                                webRequest.Headers.Add("Authorization", "Bearer " + Accesstoken);

                                                using (WebResponse tResponse = webRequest.GetResponse())
                                                {
                                                    using (Stream dataStreamResponse = tResponse.GetResponseStream())
                                                    {
                                                        if (dataStreamResponse != null) using (StreamReader tReader = new StreamReader(dataStreamResponse))
                                                            {
                                                                String sResponseFromServer = tReader.ReadToEnd();
                                                                Response = sResponseFromServer;
                                                            }
                                                    }
                                                }
                                                if (Response != "")
                                                {
                                                    string Path1 = System.Web.HttpContext.Current.Server.MapPath("~/WhatsAppAPIMedia/");
                                                    var xdoc = Newtonsoft.Json.JsonConvert.DeserializeObject<DataObject>(Response);
                                                    string url2 = xdoc.url;
                                                    HttpWebRequest webRequest2 = (HttpWebRequest)WebRequest.Create(url2);
                                                    webRequest2.Method = "GET";
                                                    webRequest2.ContentType = xdoc.mime_type;

                                                    webRequest2.Accept = xdoc.mime_type;
                                                    webRequest2.Headers.Add("Authorization", "Bearer " + Accesstoken);

                                                    //Path1 = Path1 + "ABC.jpeg";
                                                    //webRequest2.BeginGetResponse(new AsyncCallback(PlayResponeAsync), webRequest2);
                                                    HttpClient _httpClient = new HttpClient();
                                                    Uri uri = new Uri(url2);
                                                    var fileName = "";
                                                    if (xdoc.mime_type == "image/jpeg")
                                                    {
                                                        fileName = $"{DateTime.Now.ToString("yyyyMMddhhmmss")}.jpeg";
                                                    }
                                                    else if (xdoc.mime_type == "video/mp4" || xdoc.mime_type == "video/3gp")
                                                    {
                                                        fileName = $"{DateTime.Now.ToString("yyyyMMddhhmmss")}.mp4";
                                                    }
                                                    else if (type == "document")
                                                    {
                                                        fileName = Docfilename;
                                                    }
                                                    string filePath = $"Files\\{fileName}";

                                                    // NOTE: to save bandwidth, request compressed content
                                                    _httpClient.DefaultRequestHeaders.AcceptEncoding.Clear();
                                                    _httpClient.DefaultRequestHeaders.AcceptEncoding.Add(new StringWithQualityHeaderValue("gzip"));
                                                    _httpClient.DefaultRequestHeaders.AcceptEncoding.Add(new StringWithQualityHeaderValue("deflate"));
                                                    _httpClient.DefaultRequestHeaders.AcceptEncoding.Add(new StringWithQualityHeaderValue("br"));

                                                    // NOTE: accept all languages
                                                    _httpClient.DefaultRequestHeaders.AcceptLanguage.Clear();
                                                    _httpClient.DefaultRequestHeaders.AcceptLanguage.Add(new StringWithQualityHeaderValue("*"));

                                                    // NOTE: accept all media types
                                                    _httpClient.DefaultRequestHeaders.Accept.Clear();
                                                    _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("*/*"));

                                                    _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("image/jpeg"));

                                                    var productValue = new ProductInfoHeaderValue("ScraperBot", "1.0");
                                                    var commentValue = new ProductInfoHeaderValue("(+http://www.API.com/ScraperBot.html)");
                                                    _httpClient.DefaultRequestHeaders.UserAgent.Add(productValue);
                                                    _httpClient.DefaultRequestHeaders.UserAgent.Add(commentValue);

                                                    _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Accesstoken);

                                                    HttpResponseMessage response = await _httpClient.GetAsync(uri);
                                                    response.EnsureSuccessStatusCode();
                                                    var mediaType = response?.Content?.Headers?.ContentType?.MediaType ?? string.Empty;

                                                    Path1 = Path1 + fileName;
                                                    var folder = Path1.Replace(@"\", @"/").Split('/').Last();
                                                    string FeedObjectFilePath = "/" + PageFeedChannelID + "/" + folder;
                                                    string ftp = "ftp://cdn.grapevine.work/grapevine.work";
                                                    string userName = "";
                                                    string UserPassword = "";
                                                    dt = con.GetRecordWithDataTable("select * from ode.dbo.websites where website_id=9");
                                                    if (dt.Rows.Count > 0)
                                                    {
                                                        userName = dt.Rows[0]["login"].ToString();
                                                        UserPassword = dt.Rows[0]["password"].ToString();
                                                        //ftp = dt.Rows[0]["CDN_Path"].ToString().Replace("https:", "ftp:");
                                                    }
                                                    var imageBytes = await response.Content.ReadAsByteArrayAsync();

                                                    Stream stream = new MemoryStream(imageBytes);
                                                    bool checkdir = workplace.DoesFtpDirectoryExistYesNo(ftp, PageFeedChannelID, userName, UserPassword);

                                                    FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftp + FeedObjectFilePath);
                                                    request.Method = WebRequestMethods.Ftp.UploadFile;

                                                    //Enter FTP Server credentials.
                                                    request.Credentials = new NetworkCredential(userName, UserPassword);

                                                    request.UsePassive = true;
                                                    request.UseBinary = true;

                                                    request.EnableSsl = false;

                                                    using (Stream requestStream = request.GetRequestStream())
                                                    {

                                                        stream.CopyTo(requestStream);

                                                    }
                                                    FtpWebResponse response1 = (FtpWebResponse)request.GetResponse();
                                                    response1.Close();
                                                    var ObjectTypeID = "5";
                                                    if (type == "document")
                                                    {
                                                        ObjectTypeID = "10";
                                                    }
                                                    if (type == "video")
                                                    {
                                                        workplace.crm_insert_feed_objects(9, FeedID, FeedObjectFilePath, PageFeedChannelID, "0", "6", "0", "", "0", "", "300", "300", "");
                                                    }
                                                    else
                                                    {
                                                        workplace.crm_insert_feed_objects(9, FeedID, FeedObjectFilePath, PageFeedChannelID, "0", ObjectTypeID);
                                                    }
                                                }
                                            }
                                            else if (type == "location")
                                            {
                                                var Get_PlaceID = await workplace.GetPlaceID(latitude, longitude, "", "", "", "0", "");
                                                string PlaceID = ((System.Web.Mvc.JsonResult)Get_PlaceID).Data.ToString();
                                                workplace.crm_insert_feed_location(FeedID, latitude, longitude, "", "", PlaceID, "1", LocationName, "0", "CurrentLocationMode", "0", "4");
                                            }
                                            else if (type == "contacts")
                                            {
                                                string ContactNo = "";
                                                var cob = da.contacts[0];
                                                string number = cob.phones[0].wa_id;

                                                DataTable dtc = con.GetRecordWithDataTable("select * from ode.dbo.UDF_Parse_Mobile_Number('','" + number + "')");
                                                if (dtm.Rows.Count > 0)
                                                {
                                                    ContactNo = dtc.Rows[0]["Phone_Number"].ToString();

                                                }
                                                string Contactid = "";
                                                string ContactName = cob.name.formatted_name;
                                                string ContactEmail = ContactNo + "@grapevine.work";

                                                var Vcard = "BEGIN:VCARD\r!" + "VERSION:3.0\r!";
                                                Vcard = Vcard + "FN:" + ContactName;
                                                Vcard = Vcard + "!TEL;TYPE=WORK,VOICE:" + ContactNo;
                                                Vcard = Vcard + "!EMAIL:" + ContactEmail + "!";
                                                Vcard = Vcard + "!END:VCARD";
                                                workplace.InsertContactDetails(PageFeedChannelID, Lead_AssociateFeedChannelID, PageFeedChannelID, Contactid, ContactNo, ContactName, ContactEmail, Vcard, FeedID);
                                            }
                                        }
                                    }
                                }
                            }

                        }
                        else
                        {
                            con.InsertUpdateCommand("insert into glivebooks.dbo.ExotelWebhookTestData values('Error',getdate(),'WhatsApp')");
                            return new HttpResponseMessage(HttpStatusCode.OK);
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                string message = ex.Message;
                con.InsertUpdateCommand("insert into glivebooks.dbo.ExotelWebhookTestData values('WhatsAppMessage:" + message + "',getdate(),'WhatsApp')");
            }
            

            return new HttpResponseMessage(HttpStatusCode.OK);

        }

        //private static void PlayResponeAsync(IAsyncResult asyncResult)
        //{
        //    long total = 0;
        //    long received = 0;
        //    HttpWebRequest webRequest = (HttpWebRequest)asyncResult.AsyncState;

        //    try
        //    {
        //        using (HttpWebResponse webResponse = (HttpWebResponse)webRequest.EndGetResponse(asyncResult))
        //        {
        //            byte[] buffer = new byte[1024];
        //            //string Path1 = System.Web.HttpContext.Current.Server.MapPath("~/RDLCFiles/");
        //            Path1 = Path1 + "ABC.jpeg";

        //            //FileStream fileStream = File.OpenWrite("ABC.jpeg");
        //            //using (Stream input = webResponse.GetResponseStream())
        //            //{
        //            //    total = input.Length;

        //            //    int size = input.Read(buffer, 0, buffer.Length);
        //            //    while (size > 0)
        //            //    {
        //            //        fileStream.Write(buffer, 0, size);
        //            //        received += size;

        //            //        size = input.Read(buffer, 0, buffer.Length);
        //            //    }
        //            //}

        //            //fileStream.Flush();
        //            //fileStream.Close();

        //            using (Stream input = webResponse.GetResponseStream())
        //            {
        //                int size = input.Read(buffer, 0, buffer.Length);
        //                while (size > 0)
        //                {
        //                    input.Write(buffer, 0, size);
        //                    received += size;

        //                    size = input.Read(buffer, 0, buffer.Length);
        //                }
        //            }
        //            File.WriteAllBytes(Path1, buffer);

        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //    }
        //}
        public class DataObject
        {
            public string url { get; set; }
            public string mime_type { get; set; }
            public string sha256 { get; set; }
            public string file_size { get; set; }
            public string id { get; set; }
            public string messaging_product { get; set; }
        }
        private static DateTime Epoch2UTCNow(int epoch)
        {
            return new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds(epoch).ToLocalTime();
        }

        // PUT api/<controller>/5
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE api/<controller>/5
        public void Delete(int id)
        {
        }
        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
        public class Change
        {
            public Value value { get; set; }
            public string field { get; set; }
        }

        public class Contact
        {
            public Profile profile { get; set; }
            public string wa_id { get; set; }
        }

        public class Entry
        {
            public string id { get; set; }
            public List<Change> changes { get; set; }
        }

        public class Error
        {
            public int code { get; set; }
            public string title { get; set; }
        }

        public class Message
        {
            public string from { get; set; }
            public string id { get; set; }
            public string timestamp { get; set; }
            public List<Error> errors { get; set; }
            public string type { get; set; }
            public Texts text { get; set; }
            public Context context { get; set; }
            public Files image { get; set; }
            public Files video { get; set; }
            public Files document { get; set; }
            public Files location { get; set; }
            public List<Contacts> contacts { get; set; }
        }
        
        public class Texts
        {
            public string body { get; set; }
        }
        public class Context
        {
            public string from { get; set; }
            public string id { get; set; }
        }
        public class Files
        {
            public string caption { get; set; }
            public string id { get; set; }
            public string sha256 { get; set; }
            public string mime_type { get; set; }
            public string filename { get; set; }
            public string latitude { get; set; }
            public string longitude { get; set; }
            public string name { get; set; }
            public string url { get; set; }
            
        }
        public class ProjectDetail
        {
            public string Project_Name { get; set; }
            public string Site_Address { get; set; }
            public string Lattitude { get; set; }
            public string Longitude { get; set; }
            public string ContactID { get; set; }
            public string dob_formatted { get; set; }
            public string email { get; set; }
            public string full_name { get; set; }
            public string mobile { get; set; }

        }
        public class Contacts
        {
            public List<ContactPhone> phones { get; set; }
            public ContactName name { get; set; }
            public ContactOrg org { get; set; }
        }
        public class ContactPhone
        {
            public string phone { get; set; }
            public string wa_id { get; set; }
            public string type { get; set; }
        }
        public class ContactName
        {
            public string first_name { get; set; }
            public string last_name { get; set; }
            public string formatted_name { get; set; }
        }
        public class ContactOrg
        {
            public string company { get; set; }
        }
        public class Metadata
        {
            public string display_phone_number { get; set; }
            public string phone_number_id { get; set; }
        }

        public class Profile
        {
            public string name { get; set; }
        }

        public class JsonObj
        {
            public string @object { get; set; }
            public List<Entry> entry { get; set; }
        }

        public class Value
        {
            public string messaging_product { get; set; }
            public string @event { get; set; }
            public string message_template_id { get; set; }
            public string message_template_name { get; set; }
            public string message_template_language { get; set; }
            public string reason { get; set; }
            public Metadata metadata { get; set; }
            public List<Contact> contacts { get; set; }
            public List<Message> messages { get; set; }
            public List<statuses> statuses { get; set; }
        }
        public class statuses
        {
            public string id { get; set; }
            public string status { get; set; }
            public string timestamp { get; set; }
            public string recipient_id { get; set; }
        }


    }
}