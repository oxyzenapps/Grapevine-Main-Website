using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Mvc;
using oxyzenapp.Models;
using OxyzenHomes.Models;
using System.Data;
using OxyzenHomes;
using OxyzenHomes.Framework;
using L4sms;
using oxyzenapp.Framework;
using oxyzenapp.Helpers;
using System.Net.Mail;
using System.IO;
using Facebook;
using System.Net.Mime;
using SendGrid;
using SendGrid.Helpers.Mail;
using System.Text;
using System.Web.Script.Serialization;
//using SelectPdf;
using OxyzenHomes.App_Start;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;
using System.Security.Cryptography;
using System.Collections.Specialized;
using System.Xml.Linq;
using System.Globalization;
using System.Data.SqlClient;
using HtmlAgilityPack;
using System.Web;
using System.Data.OleDb;
using Microsoft.Reporting.WebForms;
using System.Configuration;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Dynamic;
using static oxyzenapp.Framework.Leads;
using System.Threading;
using static System.Net.Mime.MediaTypeNames;
using System.Web.DynamicData;
using static iTextSharp.text.pdf.PdfDocument;

namespace oxyzenapp.Controllers
{
    public class OxyzenCRMController : Controller
    {
        public smslabella _objsms = new smslabella();
        public const string Oxyzenapplicant_id = "Oxyzen.Applicant_id";
        public const string OxyzenUserType = "Oxyzen.UserType";
        public const string OxyzenUserTypeID = "Oxyzen.UserTypeID";
        public const string OxyzenUserEntityFeedChannelID = "Oxyzen.UserEntityFeedChannelID";
        private cookies _cookies = new cookies();
        private ConnnectionMaster con = new ConnnectionMaster();
        AmazonUploader myUploader = new AmazonUploader();
        CustomerEntity obj = new CustomerEntity();
        workplaceController _workplace = new workplaceController();
        ExotelController _exotel = new ExotelController();
        private static readonly HttpClient httpClient = new HttpClient();
        FacebookTokenService _tokenService = new FacebookTokenService();

        // GET api/<controller>
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        public ActionResult LeadIndex()
        {
            return View();
        }
        public ActionResult PaymentLedger()
        {
            return View();
        }

        public ActionResult ReturnPartial(string PageName)
        {
            if (PageName != "" && PageName != null)
            {
                return PartialView(PageName);
            }
            else
            {
                return Json("", JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult GetLoginUserDetail()
        {
            var EntityTypeID = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(OxyzenUserTypeID));
            var EntityID = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(OxyzenUserType));
            var ssn = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id));
            var UserEntityFeedChannelID = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(OxyzenUserEntityFeedChannelID));
            LoginUser _LoginUser = new LoginUser();
            _LoginUser.ContactID = ssn;
            _LoginUser.EntityTypeID = EntityTypeID;
            _LoginUser.EntityID = EntityID;
            _LoginUser.EntityFeedChannelID = UserEntityFeedChannelID;
            //_LoginUser.LoginFeedChannelID = _workplace.GetFeedChannelID(ssn);
            List<Framework.loginInfo> loginInfo = new List<Framework.loginInfo>();
            loginInfo = obj.retrivelogininfo();
            if (loginInfo.Count > 0)
            {
                _LoginUser.LoginFeedChannelID = loginInfo[0].FeedChannelID;
            }
            _LoginUser._ListLoginInfo = loginInfo;
            return Json(_LoginUser, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetProjectLead(string search, string leadtagvalue,
            string date, string date1, string associate_id, string campaignId, string mediaid, string source,
            string EntityFeedChannelID, string AssociateFeedChannelID, string PageID, string PageSize,
            string LoginFeedChannelID, string PipelineThreshold1, string PipelineThreshold2,
            string StageID, string StatusID, string project_typeid, string locality_id, string city_id, string PeriodType,
            string AgencyFeedChannelID = "0", string AgencyContactFeedChannelID = "0")
        {
            if (campaignId == null)
            {
                campaignId = "";
            }
            if (mediaid == null)
            {
                mediaid = "";
            }
            if (source == null)
            {
                source = "";
            }
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            //DataTable dt= con.GetRecordWithDataTable("exec oxyzen_homes.dbo.[getLeads] @applicant_id='" + applicant_id + "', @searchtext='"+ search + "',@Leadtagvalue='"+ leadtagvalue + @"'
            //        ,@date='"+ date + "', @date1='"+ date1 + "',@associateID='"+ associate_id + "', @projecttypeID='"+ project_typeid + "',@LocalityID='"+ locality_id + @"'
            //        ,@CampaignId='"+ campaignId + "',@Mediaid='"+ mediaid + "',@Source='"+ source + "',@agencyId='"+ agency + "',  @developerId='"+ developer + @"'
            //        ,@city_id='"+ city_id + "',@PeriodType ='"+ PeriodType + "',@EntityFeedChannelID  = '"+ EntityFeedChannelID + "',@AssociateFeedChannelID='"+ AssociateFeedChannelID + @"'
            //        ,@PageID='"+ PageID + "',@PageSize='"+ PageSize + "',@LoginFeedChannelID='"+ LoginFeedChannelID + "',@PipelineThreshold1='"+ PipelineThreshold1 + @"',
            //        @PipelineThreshold2='"+ PipelineThreshold2 + "',@StageID='"+ StageID + "',@StatusID='"+ StatusID + "'");
            DataTable dt = con.GetRecordWithDataTable("exec  glivebooks.dbo.[crm_get_Leads] @searchtext='" + search + "',@Leadtagvalue='" + leadtagvalue + @"',
                        @date='" + date + "',@date1='" + date1 + "',@associateID='" + associate_id + "',@projecttypeID='" + project_typeid + "',@LocalityID='" + locality_id + @"',
                        @CampaignId='" + campaignId + "',@Mediaid='" + mediaid + "',@Source='" + source + "',@city_id='" + city_id + "',@PeriodType='" + PeriodType + @"',
                        @StatusID='" + StatusID + "',@StageID='" + StageID + "',@LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + @"',
                        @AssociateFeedChannelID='" + AssociateFeedChannelID + "',@PipelineThreshold1='" + PipelineThreshold1 + "',@PipelineThreshold2='" + PipelineThreshold2 + @"',
                        @PageID='" + PageID + "',@PageSize='" + PageSize + "',@AgencyFeedChannelID='" + AgencyFeedChannelID + "',@AgencyContactFeedChannelID='" + AgencyContactFeedChannelID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult OH_Delete_Agency(string AgencyFeedChannelID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataSet dt = con.GetRecordWithDataset(@"declare @acount int=0, @ErrorMessage nvarchar(50); exec  oxyzen_homes.dbo.[OH_Delete_Agency] @AgencyFeedChannelID='" + AgencyFeedChannelID + @"'
                        ,@acount=@acount output,@ErrorMessage=@ErrorMessage output; select isnull(@ErrorMessage,'') as ErrorMessage, isnull(@acount,'') as acount");
            DataTable ds = new DataTable();
            if (dt.Tables.Count > 0)
            {
                ds = dt.Tables[dt.Tables.Count - 1];
            }
            var jsondata = JsonHelper.ConvertDataTableToJsonString(ds);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetAllleadschild(string Leadtagvalue, string search_text,  string date,
            string associateID, string date1, string stage, string CampaignID, string MediaID, string Source,
            string city_id,  string StatusID, string StageID,
            string LoginFeedChannelID, string EntityFeedChannelID, string AssociateFeedChannelID, string PipelineThreshold1, string PipelineThreshold2, string LeadThreadID,
            string AgencyFeedChannelID = "0", string AgencyContactFeedChannelID = "0", string PageID = "1", string PageSize="20")
        {
            if (CampaignID == null)
            {
                CampaignID = "";
            }
            if (MediaID == null)
            {
                MediaID = "";
            }
            if (Source == null)
            {
                Source = "";
            }
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            //            DataTable dt = con.GetRecordWithDataTable(@"exec  oxyzen_homes.dbo.[getLeadschild] @applicant_id ='" + applicant_id + "',@status ='" + status + @"',
            //                @Leadtagvalue='" + Leadtagvalue + "',@search_text = '" + search_text + "', @PageID = '" + PageID + "', @date ='" + date + "', @associateID ='" + associateID + @"',
            //                @date1 ='" + date1 + "',@stage = '" + stage + "', @CampaignID = '" + CampaignID + "', @MediaID = '" + MediaID + "', @Source = '" + Source + @"',
            //                @agencyID = '" + agencyID + "', @developerID = '" + developerID + "', @city_id = '" + city_id + "', @PageSize = '" + PageSize + "',@LoginFeedChannelID = '" + LoginFeedChannelID + @"'
            //                , @EntityFeedChannelID = '" + EntityFeedChannelID + "', @AssociateFeedChannelID = '" + AssociateFeedChannelID + "',@PipelineThreshold1='"+ PipelineThreshold1 + @"',
            //@PipelineThreshold2='" + PipelineThreshold2 + "'");
           DataTable dt = con.GetRecordWithDataTable(@"exec glivebooks.dbo.[crm_get_Lead_Project] @LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + @"',
                    @AssociateFeedChannelID='" + AssociateFeedChannelID + "',@status='" + StatusID + "',@Leadtagvalue='" + Leadtagvalue + "',@search_text='" + search_text + @"',
                    @date='" + date + "',@associateID='" + associateID + "',@date1='" + date1 + "',@stage='" + StageID + "',@CampaignID='" + CampaignID + @"',
                    @MediaID='" + MediaID + "',@Source='" + Source + "',@PipelineThreshold1='" + PipelineThreshold1 + "',@PipelineThreshold2='" + PipelineThreshold2 + @"',
                    @Index=0,@PageID='" + PageID + "',@PageSize='" + PageSize + "',@LeadThreadID='" + LeadThreadID + "',@AgencyFeedChannelID='" + AgencyFeedChannelID + @"',
                    @AgencyContactFeedChannelID='" + AgencyContactFeedChannelID + "'");

            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;

        }

        public ActionResult crm_get_Lead_Project_summary(string LoginFeedChannelID, string EntityFeedChannelID, string AssociateFeedChannelID, string Leadtagvalue,
            string status, string LeadThreadID, string search_text, string date, string date1, string stage, string CampaignID, string MediaID, string Source,
            string PipelineThreshold1, string PipelineThreshold2, string Index, string AgencyFeedChannelID, string AgencyContactFeedChannelID, string PageID, string PageSize)
        {
            if (date != null && date != "null" && date != "" && date != "undefined")
            {
                var fd = DateTime.Parse(date);
                date = fd.ToString("yyyy-MM-dd");
            }
            if (date1 != null && date1 != "null" && date1 != "" && date1 != "undefined")
            {
                var d = DateTime.Parse(date1);
                date1 = d.ToString("yyyy-MM-dd");
            }
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.[crm_get_Lead_Project_summary] @LoginFeedChannelID='" + LoginFeedChannelID + @"',
                        @EntityFeedChannelID='" + EntityFeedChannelID + "',@AssociateFeedChannelID='" + AssociateFeedChannelID + @"',
                        @Leadtagvalue='" + Leadtagvalue + "',@status='" + status + "',@LeadThreadID='" + LeadThreadID + @"',
                        @search_text='" + search_text + "',@date='" + date + "',@date1='" + date1 + "', @stage='" + stage + "',@CampaignID='" + CampaignID + "',@MediaID='" + MediaID + @"',
                        @Source='" + Source + "',@PipelineThreshold1='" + PipelineThreshold1 + "',@PipelineThreshold2='" + PipelineThreshold2 + @"',
                        @Index='" + Index + "',@AgencyFeedChannelID='" + AgencyFeedChannelID + "',@AgencyContactFeedChannelID='" + AgencyContactFeedChannelID + @"',
                        @PageID='" + PageID + "',@PageSize='" + PageSize + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GET_CP_tagging_parameters(string EntityFeedChannelID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_insert_lead_CP_tagging_parameters @Action='Get',@EntityFeedChannelID='" + EntityFeedChannelID + @"',
                            @TagExpiryPeriod='',@TagSiteVisitExpiryPeriod='',@CustomerDetailShareProgress=''");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult insert_lead_CP_tagging(string ActionType, string EntityFeedChannelID, string TagExpiryPeriod, string TagSiteVisitExpiryPeriod, string CustomerDetailShareProgress)
        {
            int i = con.InsertUpdateCommand("exec glivebooks.dbo.crm_insert_lead_CP_tagging_parameters @Action='" + ActionType + "',@EntityFeedChannelID='" + EntityFeedChannelID + @"',
                            @TagExpiryPeriod='" + TagExpiryPeriod + "',@TagSiteVisitExpiryPeriod='" + TagSiteVisitExpiryPeriod + "',@CustomerDetailShareProgress='" + CustomerDetailShareProgress + "'");

            return Json("", JsonRequestBehavior.AllowGet);
        }
        public ActionResult ShowChannels()
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_show_salesChannels");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult RE_getMediaType(string EntityFeedChannelID, string applicant_id)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataSet dt = con.GetRecordWithDataset("exec glivebooks.dbo.[crm_Get_FilterValueGlive] '" + EntityFeedChannelID + "','" + applicant_id + "'");
            var jsondata = JsonHelper.ConvertDataSetToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult crm_Get_FilterValuesOxyzen(string EntityFeedChannelID, string applicant_id)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataSet dt = con.GetRecordWithDataset("exec glivebooks.dbo.[crm_Get_FilterValuesOxyzen] '" + EntityFeedChannelID + "','" + applicant_id + "'");
            var jsondata = JsonHelper.ConvertDataSetToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult Crm_ShowInactiveReason(string LeadThreadID, string WebsiteID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(" exec glivebooks.dbo.crm_showlead_desciption @LeadThreadID='" + LeadThreadID + "',@WebsiteID='" + WebsiteID + "' ");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);

        }

        public ActionResult ShowProjects(string SearchString,string EntityFeedChannelID,string StakeholderTypeID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_get_project_list @SearchString='" + SearchString + "',@EntityFeedChannelID='"+ EntityFeedChannelID + "',@StakeholderTypeID='"+ StakeholderTypeID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult ShowAssociateDetails(int project_id, string EntityFeedChannelID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.crm_get_Associate_details @project_id='" + project_id + "',@EntityFeedChannelID='" + EntityFeedChannelID + "' ");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_get_activity_calendar(string action, string EntityFeedChannelID, string AssociateFeedChannelID, string calMonth, string SlotsDate="")
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_get_activity_calendar @Action='" + action + "',@EntityFeedChannelID='" + EntityFeedChannelID + @"',@AssociateFeedChannelID='" + AssociateFeedChannelID + "', @calMonth='" + calMonth + "', @SlotsDate='" + SlotsDate +"' ");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_get_workteam_members(int project_id, string EntityFeedChannelID, string Onroll, string WorkteamID = "0",string RoleLevel="1")
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_get_feed_workteam_members @project_id='" + project_id + "',@EntityFeedChannelID='" + EntityFeedChannelID + @"',
                                @WorkteamID='" + WorkteamID + "', @RoleLevel='" + RoleLevel + "',@Onroll='" + Onroll + "' ");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_get_activity_start_date_time(string AssociateFeedChannelID, string ActivitySubTypeID,string ActivityChannelID, string Startdate, string StartTime)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("select * from glivebooks.dbo.crm_get_activity_start_date_time('" + AssociateFeedChannelID + "','" + ActivitySubTypeID + "','" + ActivityChannelID + "', '" + Startdate + "', '" + StartTime + "')");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult OH_Insert_ADData(string ActionType,string EntityFeedChannelID, string ThirdPartyAppID ,string ADID, string BusinessPortfolioID, string AccountID, string CampaignID,
            string ADSetID, string LeadThreadID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.OH_Insert_ADData @Action='" + ActionType + "', @EntityFeedChannelID='" + EntityFeedChannelID + @"'
                                ,@ThirdPartyAppID='" + ThirdPartyAppID + "', @ADID='" + ADID + "',@BusinessPortfolioID='"+ BusinessPortfolioID + @"'
                                ,@AccountID='" + AccountID + "', @CampaignID='" + CampaignID + @"'
                                ,@ADSetID='" + ADSetID + "', @LeadThreadID='" + LeadThreadID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult OH_insert_Lead_source_datasets(string ActionType,string EntityFeedChannelID, string ThirdPartyAppID ,string DatasetID
            , string ConversionAPIToken, string AppAccountID, string DatasetName, string DatasetType, string WebsiteURL, string AdSourceAppID
            , string FBMessaging, string AccountID, string FBBusinessPortfolio, string FBAccountID, string CampaignID, string ProjectSubTypeID
            , string DestinationID, string LeadThreadID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.OH_insert_Lead_source_datasets @Action='" + ActionType + @"'
                    , @EntityFeedChannelID='" + EntityFeedChannelID + "',@ThirdPartyAppID='" + ThirdPartyAppID + "', @DatasetID='" + DatasetID + @"'
                    , @ConversionAPIToken='" + ConversionAPIToken + "', @AppAccountID='" + AppAccountID + "', @DatasetName='" + DatasetName + @"'
                    , @DatasetType='" + DatasetType + "', @WebsiteURL='" + WebsiteURL + "', @AdSourceAppID='" + AdSourceAppID + "', @FBMessaging='" + FBMessaging + @"'
                    , @AccountID='" + AccountID + "', @FBBusinessPortfolio='" + FBBusinessPortfolio + "', @FBAccountID='" + FBAccountID + @"'
                    , @FBCampaignID='" + CampaignID + "',@ProjectSubTypeID='" + ProjectSubTypeID + "', @DestinationID='" + DestinationID + @"'
                    , @LeadThreadID='"+ LeadThreadID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        //public ActionResult OH_insert_Lead_source_datasets(string ActionType, string EntityFeedChannelID, string ThirdPartyAppID
        //    , string DatasetID, string ConversionAPIToken, string AppAccountID, string DatasetName, string DatasetType, string WebsiteURL
        //    , string AdSourceAppID, string FBMessaging, string AccountID, string FBBusinessPortfolio, string FBAccountID, string CampaignID,
        //    string ProjectSubTypeID, string DestinationID)
        //{
        //    UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
        //    DataTable dt = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.OH_insert_Lead_source_datasets @Action='" + ActionType + @"'
        //                        , @DatasetID='" + DatasetID + "', @ConversionAPIToken='" + ConversionAPIToken + "', @AppAccountID='" + AppAccountID + @"'
        //                        ,@DatasetName='" + DatasetName + "', @DatasetType='" + DatasetType + @"', @WebsiteURL='" + WebsiteURL + @"'
        //                        ,@AdSourceAppID='" + AdSourceAppID + "', @FBMessaging='" + FBMessaging + @"', @AccountID='" + AccountID + @"'
        //                        ,@FBBusinessPortfolio='" + FBBusinessPortfolio + "', @FBAccountID='" + FBAccountID + @"'
        //                        ,@CampaignID='" + CampaignID + "', @ProjectSubTypeID='" + ProjectSubTypeID + "', @DestinationID='" + DestinationID + "'");
        //    var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
        //    actionResult.result.Add(jsondata);

        //    var result = new { ActionResult = actionResult };
        //    return Json(result, JsonRequestBehavior.AllowGet);
        //}

        public ActionResult ForLeadAssociate(int project_id, string EntityFeedChannelID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.[crm_insert_feed_lead_assignment] @Action='Get members',@ProjectID='" + project_id + "',@CompanyFeedChannelID='" + EntityFeedChannelID + "' ");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult crm_showLeadThreadTagType(string LeadThreadID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_showLeadThreadTagType @leadthreadid='" + LeadThreadID + "' ");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_lead_UpdateNewAssociates(string ProjectID, string NewProjectID, string AssociateFeedChannelID, string NewAssociateFeedChannelID,
            string EntityFeedChannelID, string NewEntityFeedChannelID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.[crm_Update_lead_NewAssociates] @ProjectID='" + ProjectID + "',@NewProjectID='" + NewProjectID + @"',
                            @AssociateFeedChannelID='" + AssociateFeedChannelID + "',@NewAssociateFeedChannelID='" + NewAssociateFeedChannelID + @"',
                            @EntityFeedChannelID = '" + EntityFeedChannelID + @"', @NewEntityFeedChannelID = '" + NewEntityFeedChannelID + "' ");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult CRM_LEAD_Reassign(string WebsiteID, string LeadThreadID, string NewTagTypeID, string NewTagValueID, string AssociateID, string AgencyFor, string Developer_id, string Agency_id, string EntityFeedChannelID)
        {
            CRM crmparameter = new CRM();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.CRM_LEAD_Reassign @EntityFeedChannelID='" + EntityFeedChannelID + "',@LeadThreadID='" + LeadThreadID + @"',
                                @NewTagTypeID='" + NewTagTypeID + "',@NewTagValueID='" + NewTagValueID + "',@AssociateID='" + AssociateID + "'");
            if (dt.Rows.Count > 0)
            {
                crmparameter.LeadThreadID = dt.Rows[0][0].ToString();
            }
            else
            {
                crmparameter.LeadThreadID = "";
            }
            return Json(crmparameter.LeadThreadID, JsonRequestBehavior.AllowGet);



        }

        public ActionResult UpdateStatus(string threadID, string ThreadStatusID, string Targetdate, string WhyInactive, string InactiveReasonID)
        {
            try
            {
                string str = "";

                if (ThreadStatusID == "LTST3")
                {
                    str += @" exec glivebooks.dbo.crm_update_leadthread_makeinactive '" + threadID + "'";
                }
                else
                {
                    if (InactiveReasonID != "0" && InactiveReasonID != null)
                    {
                        str += ("exec glivebooks.[dbo].[crm_updateleadStatus] @WebsiteID = 3,@Leadthreadid='" + threadID + "',@ThreadStatusID='" + ThreadStatusID + "' ,@InactiveReasonID='" + InactiveReasonID + "' ,@WhyInactive='" + WhyInactive + "' ,@Targetconversiondate='" + Targetdate + "'");

                    }
                    else
                    {
                        str += ("exec glivebooks.[dbo].[crm_updateleadStatus] @WebsiteID = 3,@Leadthreadid='" + threadID + "',@ThreadStatusID='" + ThreadStatusID + "' ,@InactiveReasonID='" + InactiveReasonID + "' ,@WhyInactive='" + WhyInactive + "' ,@Targetconversiondate='" + Targetdate + "'");

                    }
                }

                con.InsertUpdateCommand(str);


            }
            catch (Exception ex)
            {

            }

            return Json("success", JsonRequestBehavior.AllowGet);
        }
        public ActionResult Crm_InactiveReason()
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("select * from [glivebooks].dbo.crm_InactiveReason");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_get_lead_thread_status(string AutoID, string Color)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_get_lead_thread_status @AutoID='" + AutoID + "',@Color='" + Color + "' ");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Re_crm_lead_thread_stage(string leadthreadid)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.getstagepersentage '" + leadthreadid + "' ");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult crm_updateleadstage(string threadstageid, string Targetconversiondate, string Leadthreadid)
        {
            var Model = new Relationshipdetail();

            string msg = "";
            int i = con.InsertUpdateCommand("exec glivebooks.dbo.crm_updateleadstage '" + threadstageid + "','" + Targetconversiondate + "','" + Leadthreadid + "'");
            DataTable dtpush = con.GetRecordWithDataTable(" exec glivebooks.dbo.sendFeednotification @LeadThreadID='" + Leadthreadid + "',@Target_ID='" + Leadthreadid + "',@SystemFeedEventType_ID='7'");
            if (dtpush.Rows.Count > 0)
            {
                for (int j = 0; j < dtpush.Rows.Count; j++)
                {
                    DataTable dt1 = con.GetRecordWithDataTable("select DeviceID from ode.dbo.contactalertkey where websiteid='3' and ContactID='" + dtpush.Rows[j]["Associate_ID"].ToString() + "'");
                    if (dt1.Rows.Count > 0)
                    {
                        for (int k = 0; k < dt1.Rows.Count; k++)
                        {
                            //sendnotification(dt1.Rows[k]["DeviceID"].ToString(), dtpush.Rows[j]["FeedFormattedText"].ToString());
                        }
                    }
                    //sendnotification(dtpush.Rows[j]["AppTokenkey"].ToString(), dtpush.Rows[j]["FeedFormattedText"].ToString());
                }
            }
            DataTable dtpush1 = con.GetRecordWithDataTable(" exec glivebooks.dbo.sendFeednotification @LeadThreadID='" + Leadthreadid + "',@Target_ID='" + Leadthreadid + "',@SystemFeedEventType_ID='13'");
            if (dtpush1.Rows.Count > 0)
            {
                for (int j = 0; j < dtpush1.Rows.Count; j++)
                {
                    DataTable dt1 = con.GetRecordWithDataTable("select DeviceID from ode.dbo.contactalertkey where websiteid='3' and ContactID='" + dtpush.Rows[j]["Associate_ID"].ToString() + "'");
                    if (dt1.Rows.Count > 0)
                    {
                        for (int k = 0; k < dt1.Rows.Count; k++)
                        {
                            //sendnotification(dt1.Rows[k]["DeviceID"].ToString(), dtpush.Rows[j]["FeedFormattedText"].ToString());
                        }
                    }
                    //sendnotification(dtpush1.Rows[j]["AppTokenkey"].ToString(), dtpush1.Rows[j]["FeedFormattedText"].ToString());
                }
            }

            if (i > 0)
            {
                msg = "success";
            }
            else
            {
                msg = "Error";

            }

            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_get_Campaign(string CampaignID, string FeedChannelID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_get_Campaign @CampaignID='" + CampaignID + "',@FeedChannelID='" + FeedChannelID + "' ");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_get_LeadThread_Tag_OptionList(string EntityFeedChannelID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_get_LeadThread_Tag_OptionList @EntityFeedChannelID ='" + EntityFeedChannelID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }



        public ActionResult crm_get_LeadThreadTagType(string EntityFeedChannelID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_get_LeadThreadTagType @EntityFeedChannelID ='" + EntityFeedChannelID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }



        public ActionResult crm_update_DisplayFormDetail(string LeadThreadID, string WebsiteID, string CampaignID, string SalesChannelID,
             string salutation, string fname, string mname, string lname,
            string Full_Name, string email, string mobile, string country_code, int MediaID, string Source, string AgencyFeedChannelID,
            string AgencyContactFeedChannelID, string AssociateFeedChannelID, string WorkteamID = "0", string WorkteamConfigID = "0")
        {
            string msg = "";
            int i = con.InsertUpdateCommand(@" exec glivebooks.dbo.crm_update_Lead @LeadThreadID='" + LeadThreadID + "', @WebsiteID='" + WebsiteID + @"', 
                @CampaignID='" + CampaignID + "', @SalesChannelID='" + SalesChannelID + "',@fullname='" + Full_Name + @"',
                @salutation='" + salutation + @"', @fname='" + fname + "', @mname='" + mname + "', @lname='" + lname + @"',
                @email='" + email + "', @mobile='" + mobile + @"', @country_code='" + country_code + "',@source='" + Source + "',@MediaID='" + MediaID + @"',
                @AgencyFeedChannelID='" + AgencyFeedChannelID + "',@AgencyContactFeedChannelID='" + AgencyContactFeedChannelID + "',@WorkteamID = '" + WorkteamID + @"',
                @AssociateFeedChannelID='" + AssociateFeedChannelID + "',@WorkteamConfigID='" + WorkteamConfigID + "'");
            if (i > 0)
            {
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }
        public ActionResult CreateLead(string WebsiteID, string project_id, string FirstName, string LastName, string Email, string country_code, string Mobile, string Tagtypedata,
            int SalesChannelID, string AssociateFeedChannelID, string Source, string MediaID, string EntityFeedChannelID, string AgencyFeedChannelID, string AgencyContactFeedChanelID,
            string Salutation="",string LeadFeedChannelID = "",string Language = "",string MessageText = "")
        {
            string Name = FirstName + " " + LastName;

            var data = senddata(WebsiteID, "", "10", "", "CRM", "12", "Center", MessageText, Tagtypedata, Mobile, "", "", "", Name, Email, "", "", "", "", "", "", project_id
                , country_code, "", "", "", "", AssociateFeedChannelID, SalesChannelID.ToString(), "", Source, MediaID, EntityFeedChannelID
                , "", "", "", "", "", "", "", "", "", "", AgencyFeedChannelID, AgencyContactFeedChanelID, Salutation, LeadFeedChannelID, Language);
            //DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.update_SalesChannelID_MediaTypeID @LeadThreadID='" + data.LeadThreadID + "',@SalesChannelID='" + SalesChannelID + "',@MediaTypeID='" + MediaTypeID + "'");


            return Json(data.LeadThreadID, JsonRequestBehavior.AllowGet);

        }

        public ActionResult AddLeadManual(string WebsiteID, string project_id, string Salutation, string FirstName, string LastName, string Email, string country_code, string Mobile, string Tagtypedata, int SalesChannelID, int MediaTypeID, string AssociateFeedChannelID, string Source, string MediaID, string EntityFeedChannelID, string AgencyFeedChannelID, string AgencyContactFeedChanelID)
        {
            string Name = FirstName + " " + LastName;

            var data = senddata(WebsiteID, "", "10", "", "CRM", "12", "Center", "", Tagtypedata, Mobile, "", "", "", Name, Email, "", "", "", "", "", "", project_id
                , country_code, "", "", "", "", AssociateFeedChannelID, SalesChannelID.ToString(), "", Source, MediaID, EntityFeedChannelID
                , "", "", "", "", "", "", "", "", "", "", AgencyFeedChannelID, AgencyContactFeedChanelID);
            //DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.update_SalesChannelID_MediaTypeID @LeadThreadID='" + data.LeadThreadID + "',@SalesChannelID='" + SalesChannelID + "',@MediaTypeID='" + MediaTypeID + "'");


            return Json(data.LeadThreadID, JsonRequestBehavior.AllowGet);

        }
        public CRM senddata(string WebsiteID, string ContactID, string Interaction_TypeID, string URL, string PageName, string Form_ButtonID, string Placement
            , string Interaction_Message, string Tagtypedata, string CallerPhoneNumber, string ThreadTitle, string ContactText, string RatingParameter, string Name
            , string Email, string ReceiverContactID, string CallStatus, string CallDuration, string Calltoken, string CallRecordingURL, string NextThreadID
            , string project_id, string country_code, string WishlistName, string PrivacySetting, string ThreadType, string RootNode, string AssociateFeedChannelID
            , string LeadSalesChannelID, string fbid, string Source, string MediaID, string EntityFeedChannelID, string ActivitySubTypeID, string ActivityChannelID
            , string ActivityDescription, string ActivityStatusID, string schedule_date, string StartTime, string EndTime, string ActivityThreadScheduling_StatusID
            , string Enddate, string ActivityTagtypedata, string AgencyFeedChannelID, string AgencyContactFeedChanelID, string Salutation = ""
            , string LeadFeedChannelID = "", string Language = "", string PropertyID = null, string ListingID = null
            , string Seperator = null, string Triplet_Separator = null)
        {
            if (Seperator == "" || Seperator == null)
            {
                Seperator = "-";
            }
            if (Triplet_Separator == "" || Triplet_Separator == null)
            {
                Triplet_Separator = ",";
            }

            if (fbid == null)
            {
                fbid = "";
            }
            if (Name != null)
            {
                Name = Name.Replace("'", "");
            }
            if (Email != null && Email != "")
            {
                Email = Email.Replace("'", "").Trim();
            }
            if (CallerPhoneNumber != null && CallerPhoneNumber != "")
            {
                CallerPhoneNumber = CallerPhoneNumber.Replace("'", "").Trim();
            }
            if (country_code == null || country_code == "")
            {
                country_code = "+91";
            }
            CRM crmParameter = new CRM();
            email em = new email();
            if (ContactID != "" && ContactID != null)
            {
                if (ContactID.Substring(0, 4).ToString().ToUpper() != "APL-")
                {
                    ContactID = cookies.StringEncryptor.Decrypt(ContactID);
                }
            }
            else
            {
                ContactID = cookies.StringEncryptor.Decrypt(ContactID);
            }
            if (EntityFeedChannelID == null || EntityFeedChannelID == "null")
            {
                EntityFeedChannelID = "0";
            }

            if (AssociateFeedChannelID == null || AssociateFeedChannelID == "null")
            {
                AssociateFeedChannelID = "0";
            }


            DataSet ds = con.GetRecordWithDataset(@"declare @LeadThreadID varchar(100),@ApplicantId varchar(100),
                    @LeadthreadMsg varchar(100),@activitythreadID varchar(100); 
                        exec oxyzen_homes.dbo.CreateLead  @triplet_separator='" + Triplet_Separator + "',@separator='" + Seperator + @"',
                    @Property_ID='" + PropertyID + "',@listing_ID='" + ListingID + "',@WebsiteID='" + WebsiteID + "',@ContactID='" + ContactID + @"',
                    @Interaction_TypeID='" + Interaction_TypeID + "',@URL='" + URL + "',@PageName='" + PageName + "',@Form_ButtonID='" + Form_ButtonID + @"',
                    @Placement='" + Placement + "',@Interaction_Message='" + Interaction_Message + "',@Tagtypedata='" + Tagtypedata + @"',
                    @CallerPhoneNumber='" + CallerPhoneNumber + "',@ThreadTitle='" + ThreadTitle + "',@ContactText='" + ContactText + @"',
                    @RatingParameter='" + RatingParameter + "',@Name=N'" + Name.Replace("'", "''") + "',@Email='" + Email + "',@ReceiverContactID='" + ReceiverContactID + @"',
                    @CallStatus='" + CallStatus + "',@CallDuration='" + CallDuration + "',@Calltoken='" + Calltoken + "',@CallRecordingURL='" + CallRecordingURL + @"',
                    @NextThreadID='" + NextThreadID + "',@project_id='" + project_id + "',@country_code='" + country_code + "',@WishlistName='" + WishlistName + @"',
                    @PrivacySetting='" + PrivacySetting + "',@ThreadType='" + ThreadType + "',@RootNode='" + RootNode + "',@AssociateFeedChannelID='" + AssociateFeedChannelID + @"',
                    @LeadSalesChannelID='" + LeadSalesChannelID + "',@fbid='" + fbid + "',@Source='" + Source.Replace("'", "''") + @"',
                    @MediaID='" + MediaID + @"',@EntityFeedChannelID='" + EntityFeedChannelID + "',@AgencyFeedChannelID='" + AgencyFeedChannelID + @"',
                    @AgencyContactFeedChanelID='" + AgencyContactFeedChanelID + @"',

                    @ActivitySubTypeID='" + ActivitySubTypeID + "',@ActivityChannelID='" + ActivityChannelID + "',@ActivityDescription='" + ActivityDescription + @"',
                    @ActivityStatusID='" + ActivityStatusID + "',@schedule_date='" + schedule_date + "',@StartTime='" + StartTime + "',@EndTime='" + EndTime + @"',
                    @ActivityThreadScheduling_StatusID='" + ActivityThreadScheduling_StatusID + "',@Enddate='" + Enddate + @"',
                    @Salutation='" + Salutation + "',@LeadFeedChannelID='" + LeadFeedChannelID + "',@language='" + Language + @"',

                    @ActivityTagtypedata='" + ActivityTagtypedata + @"',@LeadThreadID=@LeadThreadID output,
                    @ApplicantId=@ApplicantId output,@LeadthreadMsg=@LeadthreadMsg output,@activitythreadID=@activitythreadID output ;
                    select isnull(@LeadThreadID,''),isnull(@ApplicantId,'') ,isnull(@LeadthreadMsg,''),
                    isnull(@activitythreadID,'')as activitythreadID");
            int length = ds.Tables.Count - 1;
            DataTable dt = ds.Tables[length];
            if (dt.Rows.Count > 0)
            {
                string ApplicantID = "";
                ////int h = con.InsertUpdateCommand("exec ode.dbo.inserttestingdata @WebsiteID='" + WebsiteID + "',@ContactID='" + ContactID + "',@Interaction_TypeID='" + Interaction_TypeID + "',@PageName='" + PageName + "',@Tagtypedata='" + Tagtypedata + "'");
                //if (Interaction_TypeID == "19")
                //{
                //    crmParameter.ChannelID = dt.Rows[0][5].ToString();
                //}
                //else
                //{
                //    crmParameter.InteractionID = dt.Rows[0][0].ToString();
                //    crmParameter.LeadThreadID = dt.Rows[0][1].ToString();
                //    ApplicantID = crmParameter.ApplicantId = dt.Rows[0][2].ToString().Trim();
                //    crmParameter.LeadThreadMsg = dt.Rows[0][3].ToString();
                //    crmParameter.ActivityThreadID = dt.Rows[0][4].ToString();
                //}
                crmParameter.LeadThreadID = dt.Rows[0][0].ToString();
                ApplicantID = crmParameter.ApplicantId = dt.Rows[0][1].ToString().Trim();
                crmParameter.LeadThreadMsg = dt.Rows[0][2].ToString();
                crmParameter.ActivityThreadID = dt.Rows[0][3].ToString();


                //if (ApplicantID != null && ApplicantID != "")
                //{
                //    DataTable dtlogin = con.GetRecordWithDataTable(" select email from ode.dbo.contact_information where applicant_id='" + ApplicantID + "' ");
                //    if (dtlogin.Rows.Count > 0)
                //    {
                //        _cookies.SetCookies(dtlogin.Rows[0][0].ToString().Trim(), CustomerID.ToString());
                //        _cookies.SetCookies((ApplicantID), CustomerAppId);
                //    }

                //}
                if (crmParameter.LeadThreadID != null && crmParameter.LeadThreadID != "")
                {
                    DataTable dtpush = con.GetRecordWithDataTable(" exec glivebooks.dbo.sendnotification @LeadThreadID='" + crmParameter.LeadThreadID + "'; update glivebooks.dbo.crm_SystemFeed set Sts='Y' where LeadThreadID='" + crmParameter.LeadThreadID + "' and SystemFeedEventType_ID in(1,2) and Sts is null");
                    if (dtpush.Rows.Count > 0)
                    {
                        for (int i = 0; i < dtpush.Rows.Count; i++)
                        {
                            DataTable dt1 = con.GetRecordWithDataTable("select DeviceID from ode.dbo.contactalertkey where websiteid='3' and ContactID='" + dtpush.Rows[i]["Associate_ID"].ToString() + "'");
                            if (dt1.Rows.Count > 0)
                            {
                                for (int j = 0; j < dt1.Rows.Count; j++)
                                {
                                    em.sendnotification(dt1.Rows[j]["DeviceID"].ToString(), "New Lead : " + dtpush.Rows[i]["FeedFormattedText"].ToString());
                                }
                            }

                        }
                    }
                }
            }
            return crmParameter;
        }
        [ValidateInput(false)]
        public ActionResult InsertLeadThreadTagdata(string ActionType, string LeadThreadID, string LoginFeedChannelID, string LeadThreadTagTypeID, string LeadThreadTagValue, string SystemDate)
        {
            if (SystemDate != null && SystemDate != "null" && SystemDate != "" && SystemDate != "undefined")
            {
                var fd = DateTime.Parse(SystemDate);
                SystemDate = fd.ToString("yyyy-MM-dd HH:mm:ss");
            }
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable ds = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_insertLeadThreadTagdata @action='" + ActionType + "' ,@LeadThreadID='" + LeadThreadID + @"',
                            @LoginFeedChannelID='" + LoginFeedChannelID + "' ,@LeadThreadTagTypeID ='" + LeadThreadTagTypeID + @"',
                            @LeadThreadTagValue='" + LeadThreadTagValue + "',@SystemDate='" + SystemDate + "' ");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(ds);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_insertLeadThreadTagdata(string LeadThreadID, string EntityFeedChannelID, string LeadThreadTagTypeID, string LeadThreadTagValue, string ApplicationID)
        {
            string msg = "";
            int i = con.InsertUpdateCommand(" exec glivebooks.dbo.crm_insertLeadThreadTagdata @LeadThreadID='" + LeadThreadID + @"',
                            @EntityFeedChannelID='" + EntityFeedChannelID + "' ,@LeadThreadTagTypeID ='" + LeadThreadTagTypeID + @"',
                            @LeadThreadTagValue='" + LeadThreadTagValue + "' ");
            if (i > 0)
            {
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);

        }
        public ActionResult get_LoginUser_detail(string FeedChannelID)
        {
            LoginUser_detail _LoginUser_detail = new LoginUser_detail();
            _LoginUser_detail = _workplace.get_LoginUser_detail(FeedChannelID);
            return Json(_LoginUser_detail, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_feed_Get_leadthread_from_mobile(string AssociateMobileNo, string LeadMobileNo)
        {
            string LeadThreadID = "";
            DataTable dt = con.GetRecordWithDataTable("select * from dbo.crm_feed_Get_leadthread_from_mobile('" + AssociateMobileNo + "','" + LeadMobileNo + "')");
            if (dt.Rows.Count > 0)
            {
                LeadThreadID = dt.Rows[0][0].ToString();
            }
            return Json(LeadThreadID, JsonRequestBehavior.AllowGet);
        }
        public ActionResult ode_is_company_attendance_admin(string CompanyFeedChannelID, string ExecutiveFeedChannelID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("select ode.dbo.ode_is_company_attendance_admin(" + CompanyFeedChannelID + "," + ExecutiveFeedChannelID + ")");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Associates(string Associate_id)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.getallassociate @applicant_id='" + Associate_id + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Crm_Get_ProjectTypes()
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("select * from oxyzen_homes.dbo.Project_Types");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult ShowLists(string Applicant_ID, string EntityFeedChannelID, string PageID, string PageSize, string SearchText, string ListNameID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();


            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.[Crm_GetLists] @EntityFeedChannelID='" + EntityFeedChannelID + "',@LoginFeedChannelID='" + Applicant_ID + @"',
                            @PageID='" + PageID + "',@PageSize='" + PageSize + "',@ListNameID='" + ListNameID + "',@SearchString='"+ SearchText + "' ");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            var jsonresult = Json(result, JsonRequestBehavior.AllowGet);

            jsonresult.MaxJsonLength = int.MaxValue;
            return jsonresult;
        }
        public ActionResult CreateListname(string NameDescription, string ListCreatorID, string ListSourceID, string SourceText, string FileName, 
            string EntityFeedChannelID, string ListNameID,string ListCreatorFeedChannelID)
        {

            string msg = "";
            DataTable dt = con.GetRecordWithDataTable(@"declare @ReturnMessage varchar(100),@ListNameID int='" + ListNameID + @"'; 
                    exec glivebooks.dbo.[crm_createListname] @NameDescription='" + NameDescription + @"',
                    @ListCreatorID='" + ListCreatorID + "',@ListSourceID= '" + ListSourceID + "',@SourceText='" + SourceText + @"',
                     @FileName='" + FileName + "',@ListCreatorFeedChannelID='"+ ListCreatorFeedChannelID + @"',
                    @EntityFeedChannelID='" + EntityFeedChannelID + @"',@ReturnMessage=@ReturnMessage output,@ListNameID=@ListNameID output;
                    select isnull(@ListNameID,0)as ListNameID,isnull(@ReturnMessage,'')as ReturnMessage");

            if (dt.Rows.Count > 0)
            {
                msg = dt.Rows[0][0].ToString();
            }


            return Json(msg, JsonRequestBehavior.AllowGet);
        }
        public ActionResult crm_insert_ListMembers(string ListNameID, string ClearPreviousData)
        {
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_insert_ListMembers @ListNameID='" + ListNameID + "',@ClearPreviousData ='" + ClearPreviousData + "'");
            string i = "";
            if (dt.Rows.Count > 0)
            {
                i = dt.Rows[0][0].ToString();
            }
            return Json(i, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_insert_SalesTeamRevenue_Distribution(string ActionType, string EntityFeedChannelID, string ApplicationID, string CommissionRoleID, string PercentageShare)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.[crm_insert_Sales_Team_Revenue_Distribution] @Action = '" + ActionType + "',@EntityFeedChannelID='" + EntityFeedChannelID + @"',
                        @ApplicationID='" + ApplicationID + "',@CommissionRoleID='" + CommissionRoleID + "',@PercentageShare='" + PercentageShare + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult crm_insert_SalesTeamRevenue_Share(string ActionType, string EntityFeedChannelID, string WorkteamID, string WorkteamConfigID, string SalesTeamRevenueShare,
            string IncludeCPCommission, string CalculationCycle, string SearchString = "")
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.[crm_insert_Sales_Team_Revenue_Share] @Action = '" + ActionType + "',@EntityFeedChannelID='" + EntityFeedChannelID + @"',
                        @WorkteamID='" + WorkteamID + "',@WorkteamConfigID='" + WorkteamConfigID + "',@SalesTeamRevenueShare='" + SalesTeamRevenueShare + @"',
                        @IncludeCPCommission='" + IncludeCPCommission + "',@CalculationCycle='" + CalculationCycle + "',@SearchString='" + SearchString + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult crm_insert_lead_cp_tag_log(string ActionType, string LoginFeedChannelID, string AgencyFeedChannelID, string ProjectID, string EntityFeedChannelID, string AssociateFeedChannelID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.[crm_insert_lead_cp_tag_log] @Action = '" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + @"',
                        @AgencyFeedChannelID='" + AgencyFeedChannelID + "',@ProjectID='" + ProjectID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@AssociateFeedChannelID='" + AssociateFeedChannelID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult CreateListQuery(string ListNameID, string FilterName, string Filtervalue1, string Filtervalue2)
        {
            string msg = "";
            int i = 0;
            //string[] ProjectID;
            //string[] AssociateID;
            //string[] Projecttype;
            //string[] LeadThreadStageID;
            //string[] LocalityID;
            //string[] MediaTypeID;


            if (FilterName == "Date")
            {
                //string[] date = Filtervalue1.Split('-');
                //string finaldate = "";
                //string[] date1 = Filtervalue2.Split('-');
                //string finaldate1 = "";
                //if (int.Parse(date[0]) < 10)
                //{
                //    date[0] = "0" + date[0];
                //    finaldate = date[2] + "-" + date[1] + "-" + date[0];
                //}
                //else
                //{
                //    finaldate = date[2] + "-" + date[1] + "-" + date[0];
                //}
                //if (int.Parse(date1[0]) < 10)
                //{
                //    date1[0] = "0" + date1[0];
                //    finaldate1 = date1[2] + "-" + date1[1] + "-" + date1[0];
                //}
                //else
                //{
                //    finaldate1 = date1[2] + "-" + date1[1] + "-" + date1[0];
                //}
                i = con.InsertUpdateCommand("exec glivebooks.dbo.crm_Insert_List_QueryLines @ListNameID='" + ListNameID + "',@ListParameterName='" + FilterName + "',@ListFilterParameterValue1='" + Filtervalue1 + "',@ListFilterParameterValue2='" + Filtervalue2 + "'");
            }
            else
            {
                i = con.InsertUpdateCommand("exec glivebooks.dbo.crm_Insert_List_QueryLines @ListNameID='" + ListNameID + "',@ListParameterName='" + FilterName + "',@ListFilterParameterValue1='" + Filtervalue1 + "',@ListFilterParameterValue2='" + Filtervalue2 + "'");
            }


            //int i = con.InsertUpdateCommand("insert into glivebooks.dbo.crm_listquery(ListNameID,ListFilterParameter,ListFilterParametervalue,ListFilterParametervalue1)values('" + ListNameID + "','" + FilterName + "','" + Filtervalue1 + "','" + Filtervalue2 + "')");
            if (i > 0)
            {
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetCampaign_purpose()
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();


            DataTable dt = con.GetRecordWithDataTable("select ListCampaignPurpose_ID,ListCampaignPurpose from glivebooks.dbo.crm_ListCampaignPurpose");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);

        }
        public ActionResult Crm_GetActivitySubtype()
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();


            DataTable dt = con.GetRecordWithDataTable("select * from glivebooks.dbo.crm_activity_Sub_Type");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);

        }
        public ActionResult Crm_ShowAssociateProjectsTargets(string EntityFeedChannelID, string Applicant_ID, string SearchString, string PageID, string PageSize)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();


            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.[Crm_GetListCampignTargetTags] @EntityFeedChannelID='" + EntityFeedChannelID + @"',
                                @SearchString='" + SearchString + "',@PageID='" + PageID + "',@PageSize='" + PageSize + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);

        }

        public ActionResult Crm_Get_List_Campaigns(string EntityFeedChannelID, string Applicant_ID, string ListID, string SearchString)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();


            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.[Crm_Get_List_Campaigns] @ListID='" + ListID + @"',
                                @EntityFeedChannelID='" + EntityFeedChannelID + "' ,@LoginID='" + Applicant_ID + "',@SearchString='" + SearchString + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);

        }

        public ActionResult Crm_ShowAssociateTelecallers(string EntityFeedChannelID, string SearchString, string LoginFeedChannelID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();


            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.[Crm_GetListTelecallers] @LoginFeedChannelID='" + LoginFeedChannelID + @"',
                            @EntityFeedChannelID='" + EntityFeedChannelID + "' ,@SearchString='" + SearchString + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);

        }


        public ActionResult crm_get_list_Campaign_assignments(string ListCampaignID, string EntityFeedChannelID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();


            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.[crm_get_list_Campaign_assignments] @ListCampaignID='" + ListCampaignID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);

        }

        public ActionResult ode_get_Company_employees(string CompanyFeedChannelID,string ManagerFeedChannelID,string YearMonth)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("select * from ode.dbo.ode_get_Company_employees('"+ CompanyFeedChannelID + "','" + ManagerFeedChannelID + "','" + YearMonth + "')");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_insert_Delete_listshare(string ListNameID, string ShareToFeedChannelID, string ShareToEntityFeedChannelID, string ActionType)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataSet dt = con.GetRecordWithDataset("exec glivebooks.dbo.[crm_insert_Delete_listshare] @WebsiteID =9, @ListNameID='" + ListNameID + @"',
                            @ShareToFeedChannelID ='" + ShareToFeedChannelID + "',@ShareToEntityFeedChannelID ='" + ShareToEntityFeedChannelID + @"',
                            @Action='" + ActionType + "'");
            var jsondata = JsonHelper.ConvertDataSetToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_insert_lead_reminders(string ActionType, string LoginFeedChannelID, string LeadThreadID, string ReminderDateTime, string ReminderTitle,
            string ActivitySubTypeID, string ActivityChannel, string GetDateString, string FromDate, string ToDate, string PageID, string PageSize, string EntityFeedChannelID)
        {
            //this action   used in TaskBoard App 
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataSet dt = con.GetRecordWithDataset("exec glivebooks.dbo.crm_insert_lead_reminders @Action='" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + @"',
                                        @LeadThreadID='" + LeadThreadID + "', @ReminderDateTime='" + ReminderDateTime + "' ,@ReminderTitle='" + ReminderTitle + @"' ,
                                        @ActivitySubTypeID='" + ActivitySubTypeID + "' ,@ActivityChannel='" + ActivityChannel + "',@GetDateString='" + GetDateString + @"',
                                        @FromDate='" + FromDate + "',@ToDate='" + ToDate + "',@PageID='" + PageID + "',@PageSize='" + PageSize + @"',
                                        @EntityFeedChannelID='" + EntityFeedChannelID + "'");
            var jsondata = JsonHelper.ConvertDataSetToJsonString(dt);
            actionResult.result.Add(jsondata);
            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_getListNextCallRecord(string ListCampaignID, string TeleCallerID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();


            DataSet dt = crm_getListNextCallRecord_DataSet(ListCampaignID, TeleCallerID);
            var jsondata = JsonHelper.ConvertDataSetToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);

        }
        public ActionResult crm_insert_media_expenses(string ActionType,string AppID, string LoginFeedChannelID, string EntityFeedChannelID, string AppAccountID, string fromDate, string AdID, string YearMonth)
        {
            string Todate = "";
            if (fromDate != "")
            {
                var st = DateTime.Parse(fromDate);
                fromDate = st.ToString("yyyy-MM-dd");
                DateTime dr = DateTime.Parse(fromDate);

                DateTime endOfMonth = new DateTime(dr.Year, dr.Month, 1).AddMonths(1).AddDays(-1);
                Todate = endOfMonth.ToString("yyyy-MM-dd");
            }
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataSet dt = con.GetRecordWithDataset("exec glivebooks.dbo.[crm_insert_media_expenses] @Action='" + ActionType + "',@AppID='"+ AppID + "',@LoginFeedChannelID='" + LoginFeedChannelID + @"',
                                @EntityFeedChannelID='" + EntityFeedChannelID + "',@AppAccountID='" + AppAccountID + "',@fromDate='" + fromDate + "',@Todate='" + Todate + "',@AdID='"+ AdID + @"',
                                @YearMonth='"+ YearMonth + "'");
            var jsondata = JsonHelper.ConvertDataSetToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);

        }
        public DataSet crm_getListNextCallRecord_DataSet(string ListCampaignID, string TeleCallerID)
        {
            DataSet dt = con.GetRecordWithDataset("declare @ReturnValue int=0;exec glivebooks.dbo.[crm_get_List_NextCallRecord] @ListCampaignID='" + ListCampaignID + @"',
                                @TeleCallerID='" + TeleCallerID + "',@ReturnValue=@ReturnValue output;select @ReturnValue as ReturnValue");
            return dt;
        }
        public ActionResult Insert_Update_Crm_ListCampaignAssignment(string EntityFeedChannelID, string ListCampaignID, string loggedInUserID, string InsertDeleteFlag, string TelecallerID, string Active)
        {
            int i = 0;

            i = con.InsertUpdateCommand("exec glivebooks.dbo.[crm_Insert_Update_ListCampaignAssignment] @EntityFeedChannelID='" + EntityFeedChannelID + @"',
                        @ListCampaignID='" + ListCampaignID + "' ,@loggedInUserID='" + loggedInUserID + "',@InsertDeleteFlag='" + InsertDeleteFlag + @"',
                    @TelecallerID='" + TelecallerID + "',@Active='" + Active + "'");


            return Json(i, JsonRequestBehavior.AllowGet);

        }
        public class objList
        {
            public string type { get; set; }
            public string text { get; set; }
        }

        public ActionResult BindApplicationTypes()
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.BindApplicationTypes");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_Insert_Update_ListCampaignMessages(string ActionType,string EntityFeedChannelID,string ListCampaignID,
            string LoginFeedChannelID,string LanguageID,string Message,string MessagesFeedID,string URLMessage,
            string URLToOpen,string CallBackNumber,string MediaIDs,string ListMemberRecNo,string ReplyButtonText,string CallBackMessage,
            string TemplateID,string TemplateStatusID,string HeaderText,string FooterText,string TemplateName,
            string ProjectID,string MessagePurposeID,string AppAccountID,string AppListingID,string ViewLocationText,string vlLat,string vlLng,
            string ShareLocationText,string slLat,string slLng,string CreateCalEventText,string ActivityID,string EventTitle,string EventDescription,
            string EventStartDateTime,string EventEndDateTime,string ProjectMessageTemplatesOnly,string MessageTemplateID,
            string LeadThreadID,string MessageToFeedChannelID,string MediaType,string ActivityChannelID, string FormName,
            string ListHeader, string OptionsTextList,string EmbeddedFormUrl,string RequestLocationText, string BOTID, string ChatSessionID,
            string RequestAddressText,string ApplicationID,string BOTMessageTemplatesOnly,string ApplicationMessageTemplatesOnly)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataSet dt = crm_Insert_Update_ListCampaignMessages_DataTable(ActionType, EntityFeedChannelID, ListCampaignID,
             LoginFeedChannelID, LanguageID, Message, MessagesFeedID, URLMessage,
             URLToOpen, CallBackNumber, MediaIDs, ListMemberRecNo, ReplyButtonText, CallBackMessage,
             TemplateID, TemplateStatusID, HeaderText, FooterText, TemplateName,
             ProjectID, MessagePurposeID, AppAccountID, AppListingID, ViewLocationText, vlLat, vlLng,
             ShareLocationText, slLat, slLng, CreateCalEventText, ActivityID, EventTitle, EventDescription,
             EventStartDateTime, EventEndDateTime, ProjectMessageTemplatesOnly, MessageTemplateID, LeadThreadID,
             MessageToFeedChannelID, MediaType, ActivityChannelID,FormName, ListHeader, OptionsTextList, EmbeddedFormUrl,
             RequestLocationText, BOTID, ChatSessionID, RequestAddressText, ApplicationID, BOTMessageTemplatesOnly, ApplicationMessageTemplatesOnly);
            var jsondata = JsonHelper.ConvertDataSetToJsonString(dt);
            actionResult.result.Add(jsondata);
            actionResult.Length = dt.Tables.Count;

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public DataSet crm_Insert_Update_ListCampaignMessages_DataTable(string ActionType, string EntityFeedChannelID, string ListCampaignID,
            string LoginFeedChannelID, string LanguageID, string Message, string MessagesFeedID, string URLMessage,
            string URLToOpen, string CallBackNumber, string MediaIDs, string ListMemberRecNo, string ReplyButtonText, string CallBackMessage,
            string TemplateID, string TemplateStatusID, string HeaderText, string FooterText, string TemplateName,
            string ProjectID, string MessagePurposeID, string AppAccountID, string AppListingID, string ViewLocationText, string vlLat, string vlLng,
            string ShareLocationText, string slLat, string slLng, string CreateCalEventText, string ActivityID, string EventTitle, string EventDescription,
            string EventStartDateTime, string EventEndDateTime, string ProjectMessageTemplatesOnly, string MessageTemplateID,
            string LeadThreadID,string MessageToFeedChannelID,string MediaType,string ActivityChannelID,string FormName,
            string ListHeader, string OptionsTextList,string EmbeddedFormUrl,string RequestLocationText,string BOTID,string ChatSessionID,
            string RequestAddressText,string ApplicationID, string BOTMessageTemplatesOnly, string ApplicationMessageTemplatesOnly)
        {
            DataSet dt = con.GetRecordWithDataset(@"declare @MessageTemplateID int='"+MessageTemplateID+@"';exec glivebooks.dbo.crm_Insert_Update_ListCampaignMessages @Action = '" + ActionType + @"',
	                    @EntityFeedChannelID ='" + EntityFeedChannelID + "',@ProjectID  = '" + ProjectID + "',@ListCampaignID='" + ListCampaignID + @"',
                        @LoginFeedChannelID = '" + LoginFeedChannelID + "',@MessagePurposeID = '" + MessagePurposeID + "',@LanguageID ='" + LanguageID + @"',
                        @AppAccountID = '" + AppAccountID + "',@AppListingID ='" + AppListingID + @"',
                        @HeaderText =N'" + HeaderText + "',@FooterText =N'" + FooterText + "',@Message =N'" + Message + "',@MessagesFeedID ='" + MessagesFeedID + @"',
                        @ReplyButtonText =N'" + ReplyButtonText + "',@URLText =N'" + URLMessage + "', @URLToOpen=N'" + URLToOpen + @"',
	                    @CallBackText=N'" + CallBackMessage + "',@CallBackNumber =N'" + CallBackNumber + @"',
                        @ViewLocationText =N'" + ViewLocationText + "',@vlLat ='" + vlLat + "',@vlLng ='" + vlLng + @"',
	                    @ShareLocationText =N'" + ShareLocationText + "',@slLat ='" + slLat + "',@slLng ='" + slLng + @"',
                        @CreateCalEventText =N'" + CreateCalEventText + "',@ActivityID  ='" + ActivityID + @"',
	                    @EventTitle  =N'" + EventTitle + "',@EventDescription =N'" + EventDescription + @"',
	                    @EventStartDateTime  ='" + EventStartDateTime + "', @EventEndDateTime = '" + EventEndDateTime + @"',	
	                    @TemplateID =N'" + TemplateID + "',@TemplateStatusID = N'" + TemplateStatusID + @"',@TemplateName =N'" + TemplateName + @"',
                        @MediaID = '" + MediaIDs + "',@ListMemberRecNo='" + ListMemberRecNo + "',@ProjectMessageTemplatesOnly='" + ProjectMessageTemplatesOnly + @"',
                        @MessageTemplateID=@MessageTemplateID output,@LeadThreadID='" + LeadThreadID + "',@MessageToFeedChannelID='"+ MessageToFeedChannelID + @"',
                        @MediaType='" + MediaType + "',@ActivityChannelID='" + ActivityChannelID + "',@FormName='" + FormName + @"',@ListHeader='" + ListHeader + @"',
                        @OptionsTextList='"+ OptionsTextList + @"',@EmbeddedFormUrl='"+ EmbeddedFormUrl + "',@RequestLocationText='"+ RequestLocationText + @"',
                        @BOTID='"+ BOTID + @"',@RequestAddressText='"+ RequestAddressText + "',@ApplicationID='"+ ApplicationID + "',@BOTMessageTemplatesOnly='"+ BOTMessageTemplatesOnly + @"',
                        @ApplicationMessageTemplatesOnly='"+ ApplicationMessageTemplatesOnly + @"';
                        select @MessageTemplateID as MessageTemplateID");
            return dt;
        }

        public ActionResult crm_insert_feed_BOT(string ActionType)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = crm_insert_feed_BOT_DataTable(ActionType);
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public DataTable crm_insert_feed_BOT_DataTable(string ActionType)
        {
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_insert_feed_BOT @Action='" + ActionType + "'");
            return dt;
        }

        public ActionResult crm_get_feed_message_alert_open_mode(string FeedID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_get_feed_message_alert_open_mode @FeedID='"+ FeedID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult CreateActivityCampaign(string EntityFeedChannelID, string CampaignDescription, string ListCampaignPurpose_Id,
            string CampaignStatus_ID, string Fromdate, string todate, string TargetTagValues, string TargetActivitySubtype, string CampaignCreatorID,
            string ListNameID, string ListCampaignID, string Project_Thread_Tag_Type_ID,string TargetActivityChannel)
        {
            string msg = "";


            DataTable dt = con.GetRecordWithDataTable(@"declare @ReturnMessage varchar(100);exec glivebooks.dbo.[Crm_Insert_Update_ListCampaigns]  @EntityFeedChannelID='" + EntityFeedChannelID + @"',
                        @CampaignCreatorID='" + CampaignCreatorID + "',@ListNameID='" + ListNameID + "' ,@ListCampaignID='" + ListCampaignID + "' ,@CampaignDescription='" + CampaignDescription + @"',
                    @ListCampaignPurpose_Id='" + ListCampaignPurpose_Id + "',@CampaignStatus_ID='" + CampaignStatus_ID + "',@Fromdate='" + Fromdate + @"',
                    @todate='" + todate + @"',@TargetActivitySubtype='" + TargetActivitySubtype + "',@TargetActivityChannel='"+ TargetActivityChannel + @"'
                    , @ReturnMessage = @ReturnMessage output;select isnull(@ReturnMessage,'')as ReturnMessage");



            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0][0].ToString() != "Campaign Already Exists")
                {
                    ListCampaignID = dt.Rows[0][0].ToString();
                    con.InsertUpdateCommand(@"exec glivebooks.dbo.crm_insert_list_target_tags @Action= 'Insert',
                                                @ListNameID='" + ListNameID + "', @ListCampaignID='" + ListCampaignID + @"' ,
                                                @ListTargetTagTypeID = '" + Project_Thread_Tag_Type_ID + "', @Tagvalue='" + TargetTagValues + "'");
                    //con.InsertUpdateCommand("insert into glivebooks.dbo.crm_ListTargettags(ListNameID,ListCampaignID,ListTargerTagTypeID,Tagvalue)values('" + ListNameID + "','" + dt.Rows[0][0].ToString() + "','ProjectID','" + TargetTagValues + "')");
                }
                else
                {
                    msg = "Campaign Already Exists";
                }

            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Update_crm_calllog(string CallLogID, string ActionID, string VoiceFile, string Comments, string NextDateTime,string EntityFeedChannelID)
        {
            int i = 0;
            string msg = "";
            i = Update_crm_calllog_Command(CallLogID, ActionID, VoiceFile, Comments, NextDateTime, EntityFeedChannelID);
            if (i < 0)
            {
                msg = "success";
            }
            else
            {
                msg = "error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }
        public int Update_crm_calllog_Command(string CallLogID, string ActionID, string VoiceFile, string Comments, string NextDateTime, string EntityFeedChannelID)
        {
            int i= con.InsertUpdateCommand("exec glivebooks.dbo.crm_Update_Calllog @CallLogID='" + CallLogID + "' ,@ActionID='" + ActionID + @"',
                    @VoiceFile='" + VoiceFile + "' ,@Comments='" + Comments + "' ,@NextDateTime='" + NextDateTime + "',@EntityFeedChannelID='" + EntityFeedChannelID + "'");
            return i;
        }
        public ActionResult Spinnercrm_ListAction(string ActionOn)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();


            DataSet dt = con.GetRecordWithDataset("exec glivebooks.dbo.[crm_SpinnerListAction] @ActionOn='" + ActionOn + "'");
            var jsondata = JsonHelper.ConvertDataSetToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);

        }
        public ActionResult Crm_find_list_campaign(string ListCampaignID, string searchtext, string EntityFeedChannelID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();


            DataSet dt = con.GetRecordWithDataset("exec glivebooks.dbo.[Crm_find_list_campaign] @EntityFeedChannelID='" + EntityFeedChannelID + "',@listCampaignID='" + ListCampaignID + "',@SearchText='" + searchtext + "'");
            var jsondata = JsonHelper.ConvertDataSetToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);

        }
        public ActionResult crm_show_ListCampaign_Analysis(string ListCampaignID, string LevelNo, string TeleCallerID, string ActionID, string CallLogiD)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();


            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_show_ListCampaign_Analysis '" + ListCampaignID + "',@LevelNo='" + LevelNo + @"',
                                @TeleCallerID='" + TeleCallerID + "',@ActionID='" + ActionID + "',@CallLogiD='" + CallLogiD + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);

        }
        public ActionResult crm_insert_knowledge_base_initial_share(string ActionType, string EntityFeedChannelID, string ProjectID, string AssociateFeedChannelID, string ArticleID,
            string FeedID, string SortOrder, string ShareWhat = "2", string SearchString = "",string PageID="1")
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();


            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_insert_knowledge_base_initial_share @Action='" + ActionType + @"',
                    @EntityFeedChannelID='" + EntityFeedChannelID + "',@ProjectID='" + ProjectID + "',@AssociateFeedChannelID='" + AssociateFeedChannelID + @"',
                    @ArticleID='" + ArticleID + "',@FeedID='" + FeedID + "',@SortOrder='" + SortOrder + @"',
                    @ShareWhat='" + ShareWhat + "',@SearchString='" + SearchString + @"',
                    @PageID='" + PageID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult crm_get_lead_channelpartners_principals(string LoginMode, string EntityAgencyFeedChannelID, string LoginFeedChannelID, string ProjectID, string ApplicationID,
            string SearchString, string PageID, string PageSize)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_get_lead_channelpartners_principals @LoginMode='" + LoginMode + @"',
                    @EntityAgencyFeedChannelID='" + EntityAgencyFeedChannelID + "',@LoginFeedChannelID='" + LoginFeedChannelID + "',@ProjectID='" + ProjectID + @"',
                    @ApplicationID='" + ApplicationID + "',@SearchString='" + SearchString + "',@PageID ='" + PageID + "',@PageSize ='" + PageSize + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_insert_lead_upload(string ActionType,string EntityFeedChannelID,string WorkteamID,string FilePath,string UploadByFeedChannelID,
            string SessionID,string LeadDataID,string Salutation,string Name,string Email,string Mobile,string MobileCountryCode,string Source,string XMLData)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataSet ds = con.GetRecordWithDataset(@"declare @SessionID int='" + SessionID + @"',@LeadDataID int='" + LeadDataID + @"';
                            exec glivebooks.dbo.crm_insert_lead_upload @Action = '" + ActionType + @"',
                            @EntityFeedChannelID = '" + EntityFeedChannelID + "', @WorkteamID = '" + WorkteamID + "', @FilePath ='" + FilePath + @"',
                            @UploadByFeedChannelID='" + UploadByFeedChannelID + @"',@SessionID = @SessionID output, @LeadDataID= @LeadDataID output,
                            @Salutation = '" + Salutation + "', @Name = '" + Name + "', @Email = '" + Email + "', @Mobile = '" + Mobile + @"',
                            @MobileCountryCode = '" + MobileCountryCode + "', @Source = '" + Source + "', @XMLData='" + XMLData + @"';
                            select @SessionID as SessionID,@LeadDataID as LeadDataID");

            var jsondata = JsonHelper.ConvertDataSetToJsonString(ds);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_insert_channel_partner_assignments(string ActionType, string LoginFeedChannelID, string EntityFeedChannelID, string EntityContactFeedChannelID,
            string FilterOnLeadTagValue, string FilterOnAssociateFeedChannelID, string CPFeedChannelID, string CPContactFeedChannelID, string WorkteamID, string WorkteamConfigID,
            string InviteStatus, string InvitedDate, string JoiningDate, string SalesCommissionID, string FromDate, string CalculateOnID, string AddGST, string GSTInvoice, string TDS,
            string NewEntityContactFeedChannelID, string PageNo , string PageSize , string SearchString ,string PivotOption,string LevelNo, string TeleCallerSupport, string ShareLeads,
            string SendCustomers, string SendExecutivewithCustomers, string AssociateVisitRequired, string VisitFrequencyDays, string Tags, string DataFromDate, string DataToDate,
            string CPAddressID, string RTCPFeedChannelID, string RTCPAddressID, string RTCPContactFeedChannelID)
        {
            // also used in Sales.Net
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            if (FromDate != "")
            {
                var fd = DateTime.Parse(FromDate);
                FromDate = fd.ToString("yyyy-MM-dd HH:mm:ss");
            }
            DataSet ds = con.GetRecordWithDataset("exec glivebooks.dbo.crm_insert_channel_partner_assignments @Action='" + ActionType + @"',
                    @LoginFeedChannelID='" + LoginFeedChannelID + "', @EntityFeedChannelID='" + EntityFeedChannelID + "',@EntityContactFeedChannelID='" + EntityContactFeedChannelID + @"',
                    @FilterOnLeadTagValue='" + FilterOnLeadTagValue + "', @FilterOnAssociateFeedChannelID='" + FilterOnAssociateFeedChannelID + @"',
                    @CPFeedChannelID='" + CPFeedChannelID + "',@CPAddressID='"+ CPAddressID + "', @CPContactFeedChannelID='" + CPContactFeedChannelID + @"',
                    @RTCPFeedChannelID='" + RTCPFeedChannelID + "',@RTCPAddressID='" + RTCPAddressID + "', @RTCPContactFeedChannelID='" + RTCPContactFeedChannelID + @"',
                    @WorkteamID ='" + WorkteamID + "', @WorkteamConfigID ='" + WorkteamConfigID + "', @InviteStatus ='" + InviteStatus + "',@InvitedDate ='" + InvitedDate + @"',
                    @JoiningDate='" + JoiningDate + "',@SalesCommissionID='" + SalesCommissionID + "',@FromDate='" + FromDate + "',@CalculateOnID='"+ CalculateOnID + @"',
                    @AddGST='" + AddGST + "',@GSTInvoice='" + GSTInvoice + "',@TDS='" + TDS + "',@NewEntityContactFeedChannelID='" + NewEntityContactFeedChannelID + @"',
                    @PageID='"+ PageNo + "',@PageSize='"+ PageSize + "',@SearchString='"+ SearchString + "',@PivotOption='"+ PivotOption + @"',
                    @TeleCallerSupport='" + TeleCallerSupport + "',@ShareLeads='" + ShareLeads + "',@SendCustomers='" + SendCustomers + "',@SendExecutivewithCustomers='" + SendExecutivewithCustomers + @"',
                    @AssociateVisitRequired='" + AssociateVisitRequired + "',@VisitFrequencyDays='" + VisitFrequencyDays + "',@Tags='" + Tags + "',@LevelNo='" + LevelNo + @"',
                    @DataFromDate='" + DataFromDate + "',@DataToDate='" + DataToDate + "'");

            var jsondata = JsonHelper.ConvertDataSetToJsonString(ds);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            //return Json(result, JsonRequestBehavior.AllowGet);

            var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        public ActionResult crm_insert_sales_commission(string ActionType, string EntityFeedChannelID, string SalesCommissionID, string SalesCommissionName,
            string CommissionBasis, string SlabPeriodMonths, string StartMonth, string Active, string SlabID, string SortOrder, string CalculationMethodID, string Currency,
            string FromBasisValue, string ToBasisValue, string CommissionValue, string WorkteamID, string workteamConfigID, string CommissionDirection, string ChannelPartnerFeedChannelID,
            string FromDate, string CalculateOnID, string GSTInvoice, string AddGST,string TDS,string PageID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            if (FromDate != "")
            {
                var fd = DateTime.Parse(FromDate);
                FromDate = fd.ToString("yyyy-MM-dd HH:mm:ss");
            }
            //DataSet ds = con.GetRecordWithDataset("declare @SalesCommissionID int='" + SalesCommissionID + "';exec glivebooks.dbo.crm_insert_sales_commission @Action='" + ActionType + "',@EntityFeedChannelID='" + EntityFeedChannelID + @"',
            //        @SalesCommissionName='" + SalesCommissionName + "',@CommissionBasis='" + CommissionBasis + @"',
            //        @SlabPeriodMonths='" + SlabPeriodMonths + "',@Active ='" + Active + "',@SlabID ='" + SlabID + @"',
            //        @SortOrder='" + SortOrder + "',@CalculationMethodID='" + CalculationMethodID + "',@Currency ='" + Currency + "',@FromBasisValue ='" + FromBasisValue + @"',
            //        @ToBasisValue='" + ToBasisValue + "',@CommissionValue='" + CommissionValue + "',@ProjectID ='" + ProjectID + "',@CommissionDirection ='" + CommissionDirection + @"',
            //        @ChannelPartnerFeedChannelID='" + ChannelPartnerFeedChannelID + "',@SalesChannelID='" + SalesChannelID + "',@WorkspaceID ='" + WorkspaceID + "',@SpaceID ='" + SpaceID + @"',
            //        @ApplicationID='"+ ApplicationnID + "',@FromDate='" + FromDate + "',@CalculateOnID='"+ CalculateOnID + "',@SalesCommissionID=@SalesCommissionID output;select @SalesCommissionID as SalesCommissionID");
            DataSet ds = con.GetRecordWithDataset("declare @SalesCommissionID int='" + SalesCommissionID + "';exec glivebooks.dbo.crm_insert_sales_commission @Action='" + ActionType + "',@EntityFeedChannelID='" + EntityFeedChannelID + @"',
                    @SalesCommissionName='" + SalesCommissionName + "',@CommissionBasis='" + CommissionBasis + @"',
                    @SlabPeriodMonths='" + SlabPeriodMonths + "',@Active ='" + Active + "',@SlabID ='" + SlabID + @"',
                    @SortOrder='" + SortOrder + "',@CalculationMethodID='" + CalculationMethodID + "',@Currency ='" + Currency + "',@FromBasisValue ='" + FromBasisValue + @"',
                    @ToBasisValue='" + ToBasisValue + "',@CommissionValue='" + CommissionValue + "',@WorkteamID ='" + WorkteamID + "',@workteamConfigID='" + workteamConfigID + @"',
                    @CommissionDirection ='" + CommissionDirection + @"',@ChannelPartnerFeedChannelID='" + ChannelPartnerFeedChannelID + "',@FromDate='" + FromDate + @"',
                    @CalculateOnID='" + CalculateOnID + "',@GSTInvoice='" + GSTInvoice + "',@AddGST='" + AddGST + "',@TDS='" + TDS + "',@PageID='"+ PageID + "',@SalesCommissionID=@SalesCommissionID output;select @SalesCommissionID as SalesCommissionID");
            if (ActionType == "Insert")
            {
                DataTable dt = new DataTable();
                if (ds.Tables.Count > 0)
                {
                    dt = ds.Tables[ds.Tables.Count - 1];
                }
                var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
                actionResult.result.Add(jsondata);
            }
            else
            {
                var jsondata = JsonHelper.ConvertDataSetToJsonString(ds);
                actionResult.result.Add(jsondata);
            }
            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult crm_show_knowledgebase(string Leadthreadid)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();


            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_show_knowledgebase '" + Leadthreadid + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult ode_insert_company_Executive_workteam(string ActionType, string CompanyFeedChannelID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();


            DataSet dt = con.GetRecordWithDataset("exec ode.dbo.ode_insert_company_Executive_workteam @Action='" + ActionType + "', @CompanyFeedChannelID='" + CompanyFeedChannelID + "'");
            var jsondata = JsonHelper.ConvertDataSetToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult bind_PaymentChannel()
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec ode.dbo.bind_PaymentChannel");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult crm_get_Sales_commissions(string LoginFeedChannelID, string EntityFeedChannelID, string AssociateFeedChannelID, string LeadTagValue, string LeadFeedChannelID,
            string LeadThreadID, string LeadStatusID, string date, string date1, string Due, string SalesBillID, string AgencyFeedChannelID, string AgencyContactFeedChannelID,
            string PageID, string PageSize, string OnlyCP,string Unbilled)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataSet ds = con.GetRecordWithDataset("exec glivebooks.dbo.crm_get_Sales_commissions @LoginFeedChannelID= '" + LoginFeedChannelID + "',@EntityFeedChannelID = '" + EntityFeedChannelID + @"',
                @AssociateFeedChannelID ='" + AssociateFeedChannelID + "',@LeadTagValue='" + LeadTagValue + "',@LeadFeedChannelID='" + LeadFeedChannelID + "',@LeadThreadID='" + LeadThreadID + @"',
                @LeadStatusID ='" + LeadStatusID + "',@date='" + date + "',@date1='" + date1 + "',@Due='" + Due + "',@Unbilled='" + Unbilled + "',@SalesBillID='" + SalesBillID + @"',
                @AgencyFeedChannelID ='" + AgencyFeedChannelID + "',@AgencyContactFeedChannelID='" + AgencyContactFeedChannelID + "',@PageID='" + PageID + "',@PageSize='" + PageSize + @"',
                @OnlyCPSalesCommisisons ='" + OnlyCP + "'");
            var jsondata = JsonHelper.ConvertDataSetToJsonString(ds);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_insert_commission_billing_setup(string ActionType, string EntityFeedChannelID, string BillingThroughFeedChannelID, string FromDate, string Currency, string FYBillingLimit, string GSTInvoice)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataSet ds = con.GetRecordWithDataset("exec glivebooks.dbo.[crm_insert_sales_commission_billing_setup] @Action='" + ActionType + "',@EntityFeedChannelID='" + EntityFeedChannelID + @"',
 @BillingThroughFeedChannelID='" + BillingThroughFeedChannelID + "',@FromDate='" + FromDate + "',@Currency='" + Currency + "',@FYBillingLimit='" + @FYBillingLimit + "',@GSTInvoice='" + GSTInvoice + "'");
            var jsondata = JsonHelper.ConvertDataSetToJsonString(ds);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult crm_insert_Commission_ledger(string ActionType, string EntityFeedChannelID, string SalesBillID, string commissionTypeID, string Due, string CommissionFeedChannelID,
            string LoginFeedChannelID, string ProjectID, string commissionLedgerID = "0", string SalesTeamCommision = "1", string WorkteamID = "0", string WorkteamConfigID = "0", string UnBilled = "0")
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_insert_Commission_ledger @Action= '" + ActionType + "',@EntityFeedChannelID = '" + EntityFeedChannelID + @"',
                @SalesBillID ='" + SalesBillID + "',@commissionTypeID='" + commissionTypeID + "',@Due='" + Due + "',@CommissionFeedChannelID='" + CommissionFeedChannelID + @"',
                @LoginFeedChannelID ='" + LoginFeedChannelID + "',@commissionLedgerID='" + commissionLedgerID + "', @LeadTagValue ='" + ProjectID + "',@SalesTeamCommision='" + SalesTeamCommision + @"',
                @WorkteamID ='" + WorkteamID + "',@WorkteamConfigID='" + WorkteamConfigID + "',@UnBilled='" + UnBilled + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult crm_insert_Sales_Commission_bills(string ActionType, string BillNumber, string EntityFeedChannelID, string BillByFeedChannelID, string BillToFeedChannelID, string BillDateTime,
            string BillDocumentPath, string FromCommissionLedgerID, string ToCommissionLedgerID, string Currency, string Amount, string getCommissionLedgerID, string LedgerFeedChannelID,
            string PayrollTeamID,string BillDirection, string BillByAddressID, string BillToAddressID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataSet ds = con.GetRecordWithDataset("declare @BillNumber nvarchar(50)='" + BillNumber + "',@ReturnValue int=0;exec glivebooks.dbo.crm_insert_Sales_Commission_bills @Action= '" + ActionType + @"',
                @EntityFeedChannelID = '" + EntityFeedChannelID + "', @BillByFeedChannelID ='" + BillByFeedChannelID + "',@BillToFeedChannelID='" + BillToFeedChannelID + @"',
                @BillDateTime='" + BillDateTime + "', @BillDocumentPath ='" + BillDocumentPath + "',@BillDirection='"+ BillDirection + "',@FromCommissionLedgerID='" + FromCommissionLedgerID + @"',
                @ToCommissionLedgerID ='" + ToCommissionLedgerID + "',@getCommissionLedgerID ='" + getCommissionLedgerID + "',@Currency='" + Currency + @"',
                @Amount ='" + Amount + "',@BillByAddressID ='" + BillByAddressID + "',@BillToAddressID ='" + BillToAddressID + @"',
                @LedgerFeedChannelID ='" + LedgerFeedChannelID + "',@PayrollTeamID ='" + PayrollTeamID + "',@BillNumber=@BillNumber output,@ReturnValue=@ReturnValue output;select @BillNumber as BillNumber,@ReturnValue as ReturnValue");
            if (ActionType == "Insert")
            {
                DataTable dt = new DataTable();
                if (ds.Tables.Count > 0)
                {
                    dt = ds.Tables[ds.Tables.Count - 1];
                }
                var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
                actionResult.result.Add(jsondata);
            }
            else
            {
                var jsondata = JsonHelper.ConvertDataSetToJsonString(ds);
                actionResult.result.Add(jsondata);
            }

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult crm_insert_general_ledger(string ActionType, string EntityFeedChannelID, string DocumentTypeID, string DocumentID, string DocumentDateTime, string Description,
           string PayrollTeamID, string PayYearMonth, string ExpenseDistributionRecID, string SalesExpensesTransactionID, string Approved, string PaymentSettlementStatusID, string DocumentDirection,
           string ByFeedChannelID,string ToFeedChannelID,string Currency,string Amount, string LedgerFeedChannelID, string OnlyDebits , string OnlyCredits, string Pending)
        {
            // also using in Attendance Module
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT(); // Action use also: Attendence
            DataSet ds = con.GetRecordWithDataset("exec glivebooks.dbo.crm_insert_general_ledger @Action= '" + ActionType + "',@EntityFeedChannelID='"+ EntityFeedChannelID + @"',
                @DocumentTypeID = '" + DocumentTypeID + "', @DocumentID ='" + DocumentID + "',@DocumentDateTime='" + DocumentDateTime + "',@Description='" + Description + @"',
                @PayrollTeamID='" + PayrollTeamID + "', @PayYearMonth ='" + PayYearMonth + "',@ExpenseDistributionRecID='" + ExpenseDistributionRecID + @"',
                @SalesExpensesTransactionID ='" + SalesExpensesTransactionID + "',@Approved ='" + Approved + "',@PaymentSettlementStatusID='" + PaymentSettlementStatusID + @"',
                @DocumentDirection ='" + DocumentDirection + "',@ByFeedChannelID ='" + ByFeedChannelID + "',@ToFeedChannelID ='" + ToFeedChannelID + @"',
                @Currency ='" + Currency + "',@Amount ='" + Amount + "',@LedgerFeedChannelID ='" + LedgerFeedChannelID + "',@OnlyDebits='"+ OnlyDebits + @"',
                @OnlyCredits ='" + OnlyCredits + "', @Pending ='" + Pending + "'");

            var jsondata = JsonHelper.ConvertDataSetToJsonString(ds);
            actionResult.result.Add(jsondata);            

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult crm_get_sales_commission_Bills(string LoginFeedChannelID, string EntityFeedChannelID, string AssociateFeedChannelID, string LeadTagValue,
            string LeadFeedChannelID, string SalesBillID, string BillNumber, string BillToFeedChannelID, string BillByFeedChannelID,string FromYearMonth,string ToYearMonth,
            string AgencyFeedChannelID, string AgencyContactFeedChannelID, string PaymentSettlementStatusID, string SearchString,string BillList,string Billage, string Balances,
            string PageID, string PageSize)
        {
            if (FromYearMonth != "" && FromYearMonth != "undefined" && FromYearMonth != null)
            {
                var td = DateTime.Parse(FromYearMonth);
                FromYearMonth = td.ToString("yyyy-MM-dd HH:mm:ss");
            }
            if (ToYearMonth != "" && ToYearMonth != "undefined" && ToYearMonth != null)
            {
                var td = DateTime.Parse(ToYearMonth);
                ToYearMonth = td.ToString("yyyy-MM-dd HH:mm:ss");
            }
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataSet ds = con.GetRecordWithDataset("exec glivebooks.dbo.crm_get_sales_commission_Bills @LoginFeedChannelID= '" + LoginFeedChannelID + @"',
                @EntityFeedChannelID = '" + EntityFeedChannelID + "', @AssociateFeedChannelID ='" + AssociateFeedChannelID + "',@LeadTagValue='" + LeadTagValue + @"',
                @LeadFeedChannelID='" + LeadFeedChannelID + "',@SalesBillID='" + SalesBillID + "',@BillNumber ='" + BillNumber + @"',
                @BillToFeedChannelID='" + BillToFeedChannelID + "',@BillByFeedChannelID='" + BillByFeedChannelID + "',@FromYearMonth='"+ FromYearMonth + "',@ToYearMonth='"+ ToYearMonth + @"',
                @AgencyFeedChannelID ='" + AgencyFeedChannelID + "',@AgencyContactFeedChannelID ='" + AgencyContactFeedChannelID + @"',
                @PaymentSettlementStatusID ='" + PaymentSettlementStatusID + "',@SearchString ='" + SearchString + @"',
                @BillList='"+ BillList + "',@Billage='" + Billage + "',@Balances='"+ Balances + @"',
                @PageID ='" + PageID + "',@PageSize ='" + PageSize + "'");

            var jsondata = JsonHelper.ConvertDataSetToJsonString(ds);
            actionResult.result.Add(jsondata);
            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult re_insert_Booking_Loan_Details(string ActionType, string BookingID, string FIFeedChnnelID, string FIAddressID, string FISchemeID, string LAN,
            string SanctionDate, string Validity, string Currency, string AppliedLoanAmount, string ProfileEligibilityAmount, string AssetEligibilityAmount, string FinalSanctionedAmount,
            string InterestRate, string InterestTypeID, string LoanDurationMonths, string EMI, string LoanStatusID, string InUse, string ApplicationDate, string AgreementSigningDate)
        {
            if (SanctionDate != "" && SanctionDate != "undefined" && SanctionDate != null)
            {
                var sd = DateTime.Parse(SanctionDate);
                SanctionDate = sd.ToString("yyyy-MM-dd");
            }
            if (Validity != "" && Validity != "undefined" && Validity != null)
            {
                var vd = DateTime.Parse(Validity);
                Validity = vd.ToString("yyyy-MM-dd");
            }
            if (ApplicationDate != "" && ApplicationDate != "undefined" && ApplicationDate != null)
            {
                var sd = DateTime.Parse(ApplicationDate);
                ApplicationDate = sd.ToString("yyyy-MM-dd");
            }
            if (AgreementSigningDate != "" && AgreementSigningDate != "undefined" && AgreementSigningDate != null)
            {
                var vd = DateTime.Parse(AgreementSigningDate);
                AgreementSigningDate = vd.ToString("yyyy-MM-dd");
            }
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.[re_insert_Booking_Loan_Details] @Action= '" + ActionType + "',@BookingID = '" + BookingID + @"',
                @FIFeedChnnelID ='" + FIFeedChnnelID + "',@FIAddressID='" + FIAddressID + "',@FISchemeID='" + FISchemeID + "',@LAN='" + LAN + @"',
                @SanctionDate ='" + SanctionDate + "',@Validity='" + Validity + "',@Currency='" + Currency + "',@AppliedLoanAmount='" + AppliedLoanAmount + @"',
                @ProfileEligibilityAmount ='" + ProfileEligibilityAmount + "',@AssetEligibilityAmount='" + AssetEligibilityAmount + "',@FinalSanctionedAmount='" + FinalSanctionedAmount + @"',
                @InterestRate = '" + InterestRate + "',@InterestTypeID = '" + InterestTypeID + "',@LoanDurationMonths ='" + LoanDurationMonths + "', @EMI = '" + EMI + @"',
                @LoanStatusID = '" + LoanStatusID + "',@InUse ='" + InUse + "',@ApplicationDate= '" + ApplicationDate + "',@AgreementSigningDate ='" + AgreementSigningDate + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult re_insert_Booking_Registration_Details(string ActionType, string BookingID, string RegistrationNumber, string RegirstrationDate, string RegistrationOffice, string RegistrationType)
        {
            if (RegirstrationDate != "" && RegirstrationDate != "undefined" && RegirstrationDate != null)
            {
                var vd = DateTime.Parse(RegirstrationDate);
                RegirstrationDate = vd.ToString("yyyy-MM-dd");
            }
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.[re_insert_Booking_Registration_Details] @Action= '" + ActionType + "',@BookingID = '" + BookingID + @"',
                @RegistrationNumber ='" + RegistrationNumber + "',@RegirstrationDate ='" + RegirstrationDate + "',@RegistrationOffice ='" + RegistrationOffice + "',@RegistrationType ='" + RegistrationType + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult re_insert_salesbooking_commissions(string EntityFeedChannelID, string BookingID = "")
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.re_insert_salesbooking_commissions @Action= 'Insert',@EntityFeedChannelID = '" + EntityFeedChannelID + "',@BookingID ='" + BookingID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult crm_insert_Sales_bill_commission_role_assignment(string ActionType, string EntityFeedChannelID, string ApplicationID, string CommissionRoleID,
            string FeedChannelID, string PercentageShare, string SalesBillID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_insert_Sales_bill_commission_role_assignment @Action= '" + ActionType + "',@FeedChannelID='" + FeedChannelID + @"',
                        @EntityFeedChannelID='" + EntityFeedChannelID + "', @ApplicationID='" + ApplicationID + "',@CommissionRoleID='" + CommissionRoleID + @"', 
                        @PercentageShare='" + PercentageShare + "',@SalesBillID= '" + SalesBillID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult crm_show_knowledgebaseoverall(string ProjectID, string ID, string KnowledgeBaseID = "1")
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();


            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.[crm_get_knowledgebase_articles] @KnowledgeBaseID='" + KnowledgeBaseID + "', @projectID='" + ProjectID + "',@parent='" + ID + "'");
            //DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_knowledgebase_record @projectID='" + KnowledgeBaseContentID + "',@parent='" + ID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Show_crm_projectPipeline(string date, string date1, string Leadtagvalue, string associateID,
            string projecttypeID, string stage, string status, string City_ID, string Locality_Id, string CampaignId, string Mediaid, string Source, string search,
            string PipelineThreshold1, string PipelineThreshold2, string LoginFeedChannelID, string EntityFeedChannelID, string AssociateFeedChannelID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();


            DataTable dt = con.GetRecordWithDataTable(@"exec glivebooks.dbo.crm_get_pipeline_projects @LoginFeedChannelID='" + LoginFeedChannelID + @"',
                                            @EntityFeedChannelID='" + EntityFeedChannelID + "',@AssociateFeedChannelID='" + AssociateFeedChannelID + @"',
                                            @date='" + date + "',@date1='" + date1 + "',@Leadtagvalue='" + Leadtagvalue + "',@associateID='" + associateID + @"',
                                            @projecttypeID='" + projecttypeID + "',@stage='" + stage + "',@status='" + status + "',@City_ID='" + City_ID + @"',
                                            @Locality_Id='" + Locality_Id + "',@CampaignId='" + CampaignId + "',@Mediaid='" + Mediaid + "',@Source='" + Source + @"',
                                            @search='" + search + "',@PipelineThreshold1='" + PipelineThreshold1 + "',@PipelineThreshold2='" + PipelineThreshold2 + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_sendWhatsappto_Leadthread(string LeadThreadID, string KnowledgeBaseContentDescription, string Project_ID, string ShareWhat,string EntityFeedChannelID)
        {
            Add_crm_send_documentonwhatsapp Model = new Add_crm_send_documentonwhatsapp();
            List<crm_showmobile> list = new List<crm_showmobile>();
            DataSet dt;
            int ProjectID = 0;
            string mobile_no = "";

            //dt = con.GetRecordWithDataset("exec glivebooks.dbo.crm_leadthreademailid @LeadThreadID = '" + LeadThreadID + "'");
            //if (dt.Tables[0].Rows.Count > 0)
            //{
            //    mobile_no = dt.Tables[0].Rows[0]["mobile_no"].ToString();
            //}
            //if (Project_ID == null || Project_ID == "")
            //{
            //    if (dt.Tables[1].Rows.Count > 0)
            //    {
            //        ProjectID = int.Parse(dt.Tables[1].Rows[0]["projectID"].ToString());
            //    }
            //}
            //else
            //{
            //    ProjectID = int.Parse(Project_ID);
            //}

            List<crm_show_docpath> list1 = new List<crm_show_docpath>();
            DataTable dt1;
            //dt1 = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_sendmail_knowledgebase '" + KnowledgeBaseContentDescription + "','" + ProjectID + "'");
            dt1 = con.GetRecordWithDataTable("exec glivebooks.dbo.[crm_insert_knowledge_base_initial_share] @Action='Get',@ProjectID='" + Project_ID + @"',
                                                @LeadThreadID='" + LeadThreadID + "',@ShareWhat='" + ShareWhat + "',@EntityFeedChannelID='"+ EntityFeedChannelID + "'");
            if (dt1.Rows.Count > 0)
            {
                for (int i = 0; i < dt1.Rows.Count; i++)
                {
                    if (ShareWhat != "5")
                    {
                        if (dt1.Rows[i]["FINALPATH"].ToString() != "")
                        {
                            list1.Add(new crm_show_docpath()
                            {
                                ArticleFilePath = dt1.Rows[i]["FINALPATH"].ToString().Replace("C://inetpub/wwwroot/admin.oxyzen-homes.com/", "")
                            });
                        }
                    }
                    else
                    {
                        if (dt1.Rows[i]["FeedText"].ToString() != "")
                        {
                            list1.Add(new crm_show_docpath()
                            {
                                ArticleFilePath = dt1.Rows[i]["FeedText"].ToString(),
                            });
                        }
                    }

                }
            }

            string msg = "";
            int l = con.InsertUpdateCommand(" exec glivebooks.dbo.saveLeadthreadposturl  @LeadThreadID = '" + LeadThreadID + "',@KnowledgeBaseContentDescription='" + KnowledgeBaseContentDescription + "'");
            if (l > 0)
            {
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }

            Model._crm_showmobile = list;
            Model._crm_show_docpath = list1;
            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_sendmailto_Leadthread(string LeadThreadID, string KnowledgeBaseContentDescription,string EntityFeedChannelID)
        {
            MailMessage mail = new MailMessage();
            string SendTo = "harshit@inventive.in";
            string TemplateId = "d-ae8b5130b0594ccc880a23f32ae9ee86";
            string sendgridkey = "";
            DataTable dt12 = con.GetRecordWithDataTable("Exec ode.[dbo].[ode_get_sms_email_accounts] '3','Transactional'");
            if (dt12.Rows.Count > 0)
            {
                sendgridkey = dt12.Rows[0]["AccessKey"].ToString();
            }
            sendgridkey = sendgridkey.Trim().ToString();
            var sendGridClient = new SendGridClient(sendgridkey);
            var sendGridMessage = new SendGridMessage();
            string email = "";
            string name = "";
            string Associate_name = "";
            string Associate_email = "";
            string Associate_mobile = "";
            string Project_name = "";
            int ProjectID = 0;
            var message = "";
            var bodymsg1 = "";
            DataSet dt;
            //dt = con.GetRecordWithDataset("exec glivebooks.dbo.crm_leadthreademailid @LeadThreadID = '" + LeadThreadID + "'");
            //if (dt.Tables[0].Rows.Count > 0)
            //{
            //    email = dt.Tables[0].Rows[0]["email"].ToString();
            //    name = dt.Tables[0].Rows[0]["name"].ToString();
            //}
            //if (dt.Tables[1].Rows.Count > 0)
            //{
            //    Project_name = dt.Tables[1].Rows[0]["name"].ToString();
            //    ProjectID = int.Parse(dt.Tables[1].Rows[0]["projectID"].ToString());
            //}

            DataTable dt2;
            //dt2 = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_getassociatedetails @LeadThreadID = '" + LeadThreadID + "'");
            //if (dt2.Rows.Count > 0)
            //{
            //    Associate_name = dt2.Rows[0]["full_name"].ToString();
            //    Associate_mobile = dt2.Rows[0]["mobile"].ToString();
            //    Associate_email = dt2.Rows[0]["email"].ToString();
            //}
            string msg = "";
            //int l = con.InsertUpdateCommand(" exec glivebooks.dbo.saveLeadthreadposturl  @LeadThreadID = '" + LeadThreadID + "',@KnowledgeBaseContentDescription='" + KnowledgeBaseContentDescription + "'");
            //if (l > 0)
            //{
            //    msg = "Success";
            //}
            //else
            //{
            //    msg = "Error";
            //}

            DataSet dt1;
            //dt1 = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_sendmail_knowledgebase '" + KnowledgeBaseContentDescription + "'," + ProjectID + "");
            dt1 = con.GetRecordWithDataset(@"exec glivebooks.dbo.crm_insert_knowledge_base_initial_share @Action='Get',@ProjectID='" + ProjectID + @"',
                                                @LeadThreadID = '" + LeadThreadID + "', @ShareWhat = '1,2,3,4',@EntityFeedChannelID='"+ EntityFeedChannelID + "'");
            dt2 = dt1.Tables[0];
            for (int i = 0; i < dt2.Rows.Count; i++)
            {
                if (i <= 28)
                {
                    string filename = "";
                    string Url = dt2.Rows[i]["FINALPATH"].ToString();
                    Project_name = dt2.Rows[i]["title"].ToString();
                    filename = Path.GetFileName(new Uri(Url).AbsolutePath);

                    try
                    {
                        HttpWebRequest req = (HttpWebRequest)WebRequest.Create(Url);
                        using (HttpWebResponse HttpWResp = (HttpWebResponse)req.GetResponse())
                        using (Stream responseStream = HttpWResp.GetResponseStream())
                        using (MemoryStream ms = new MemoryStream())
                        {
                            responseStream.CopyTo(ms);
                            ms.Seek(0, SeekOrigin.Begin);
                            var bytes = ms.ToArray();
                            var file = Convert.ToBase64String(bytes);
                            sendGridMessage.AddAttachment(filename, file);

                        }
                    }
                    catch (Exception ex)
                    {

                    }
                }
                

            }
            dt2 = dt1.Tables[1];
            if (dt2.Rows.Count > 0)
            {
                email = dt2.Rows[0]["email"].ToString();
                name = dt2.Rows[0]["title"].ToString();
            }
            dt2 = dt1.Tables[2];
            if (dt2.Rows.Count > 0)
            {
                Associate_name = dt2.Rows[0]["title"].ToString();
                Associate_mobile = dt2.Rows[0]["mobile_Country_Code"].ToString() + " " + dt2.Rows[0]["mobile"].ToString();
                Associate_email = dt2.Rows[0]["email"].ToString();
            }


            DataTable dt11;
            dt11 = con.GetRecordWithDataTable(@"exec glivebooks.dbo.crm_insert_knowledge_base_initial_share @Action='Get',@ProjectID='" + ProjectID + @"',
                                                @LeadThreadID = '" + LeadThreadID + "', @ShareWhat = '5'");
            List<Body> _Body = new List<Body>();
            if (dt11.Rows.Count > 0)
            {
                for (int j = 0; j < dt11.Rows.Count; j++)
                {
                    Project_name = dt11.Rows[j]["title"].ToString();
                    _Body.Add(new Body()
                    {
                        name = dt11.Rows[j]["FeedText"].ToString(),
                    });
                }
            }
            try
            {
                string Subject = Project_name + " - Information, Documents and Details. ";

                sendGridMessage.SetTemplateData(new Crm_Share_File_Data
                {
                    Name = name,
                    Body = _Body,
                    AssociateName = Associate_name,
                    Associate_Mobile = Associate_mobile,
                    Subject = Subject,
                    ProjectName = Project_name
                });
                List<EmailAddress> _emails = new List<EmailAddress>();
                var email1 = new EmailAddress();
                email1.Email = "goyal.udai@gmail.com";
                email1.Name = "Udai Goyal";
                _emails.Add(email1);
                var email2 = new EmailAddress();
                email2.Email = Associate_email;
                email2.Name = Associate_name;
                _emails.Add(email2);

                sendGridMessage.SetFrom(Associate_email, Associate_name);
                sendGridMessage.AddTo(email, name);
                sendGridMessage.AddBccs(_emails);

                sendGridMessage.SetTemplateId(TemplateId);

                var response = sendGridClient.SendEmailAsync(sendGridMessage).Result;
                if (response.StatusCode == System.Net.HttpStatusCode.Accepted)
                {
                    message = response.StatusCode.ToString();
                    Console.WriteLine("Email sent");
                }
                else
                {
                    message = response.StatusCode.ToString();
                }


            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }


            return Json(message, JsonRequestBehavior.AllowGet);
        }

        public class Crm_Share_File_Data
        {
            public string Name { get; set; }
            public string ProjectName { get; set; }
            public List<Body> Body { get; set; }
            public string AssociateName { get; set; }
            public string Associate_Mobile { get; set; }
            public string Subject { get; set; }
        }
        public class Body
        {
            public string name { get; set; }
        }
        public ActionResult SendMailPriceSheet(string Url, string Project_name, string email, string name)
        {
            MailMessage mail = new MailMessage();
            string TemplateId = "d-ae8b5130b0594ccc880a23f32ae9ee86";
            string sendgridkey = "";
            DataTable dt12 = con.GetRecordWithDataTable("Exec ode.[dbo].[ode_get_sms_email_accounts] 9,'Transactional'");
            //DataTable dt12 = con.GetRecordWithDataTable("Exec ode.[dbo].[ode_get_sms_email_accounts] '3','Transactional'");
            if (dt12.Rows.Count > 0)
            {
                sendgridkey = dt12.Rows[0]["AccessKey"].ToString();
            }
            sendgridkey = sendgridkey.Trim().ToString();
            var sendGridClient = new SendGridClient(sendgridkey);
            var sendGridMessage = new SendGridMessage();


            var message = "";
            string filename = "";
            filename = Path.GetFileName(new Uri(Url).AbsolutePath);


            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(Url);
            using (HttpWebResponse HttpWResp = (HttpWebResponse)req.GetResponse())
            using (Stream responseStream = HttpWResp.GetResponseStream())
            using (MemoryStream ms = new MemoryStream())
            {
                responseStream.CopyTo(ms);
                ms.Seek(0, SeekOrigin.Begin);
                var bytes = ms.ToArray();
                var file = Convert.ToBase64String(bytes);
                sendGridMessage.AddAttachment(filename, file);

            }
            try
            {
                string Subject = Project_name + " - Price Sheet. ";

                sendGridMessage.SetTemplateData(new Crm_Share_File_Data
                {
                    Name = name,
                    AssociateName = "",
                    Associate_Mobile = "",
                    Subject = Subject,
                    ProjectName = Project_name
                });
                //List<EmailAddress> _emails = new List<EmailAddress>();
                //var email1 = new EmailAddress();
                //email1.Email = "goyal.udai@gmail.com";
                //email1.Name = "Udai Goyal";
                //_emails.Add(email1);
                //var email2 = new EmailAddress();
                //email2.Email = Associate_email;
                //email2.Name = Associate_name;
                //_emails.Add(email2);

                sendGridMessage.SetFrom("udai@oxyzenhomes.com", "GrapeVine.work");
                sendGridMessage.AddTo(email, name);
                //sendGridMessage.AddTo("divyanshsinha7@gmail.com", "Divyansh");
                //sendGridMessage.AddTo("goyal.udai@gmail.com", "Udai Goyal");
                //sendGridMessage.AddBccs(_emails);

                sendGridMessage.SetTemplateId(TemplateId);

                var response = sendGridClient.SendEmailAsync(sendGridMessage).Result;
                if (response.StatusCode == System.Net.HttpStatusCode.Accepted)
                {
                    message = response.StatusCode.ToString();
                    Console.WriteLine("Email sent");
                }
                else
                {
                    message = response.StatusCode.ToString();
                }


            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }


            return Json(message, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ShowQuotes(string LeadThreadID, string QuoteID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();


            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_get_quotes @LeadThreadID='" + LeadThreadID + "',@QuoteID='" + QuoteID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult buildingname(int project_id)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();


            DataTable dt = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.buil_name_bind @project_id='" + project_id + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult re_insert_salesbooking_loan_management(string BookingID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.re_insert_salesbooking_loan_management @BookingID='" + BookingID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult re_insert_salesbooking_accounting(string BookingID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.re_insert_salesbooking_accounting @BookingID='" + BookingID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult inventorywithgenerate_bind(string project_id, string Building_Id)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();


            DataTable dt = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.OH_get_Inventory_Details @project_id='" + project_id + "',@Building_Id='" + Building_Id + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_insert_lead_activity_shortlisted_assets(string ActionType, string LeadThreadID, string ActivityThreadID, string AssetID,
            string InventoryUnitID, string ConfigID1, string ConfigID2, string UnitDescription, string Spec1, string Spec2, string Spec3,
            string Quantity, string QuantityUnit, string CurrencySymbol, string Amount, string Priority, string ShortListID, string QuoteID,
            string EntityFeedChannelID, string LeadTagValue, string AssociateFeedChannelID, string Date1, string Date2)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();


            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_insert_lead_activity_shortlisted_assets @Action = '" + ActionType + @"',
                                @LeadThreadID = '" + LeadThreadID + "', @ActivityThreadID = '" + ActivityThreadID + "',@AssetID = '" + AssetID + @"',
                                @InventoryUnitID = '" + InventoryUnitID + "',@ConfigID1 = '" + ConfigID1 + "', @ConfigID2 = '" + ConfigID2 + @"',
                                @UnitDescription = '" + UnitDescription + "',@Spec1 = '" + Spec1 + "', @Spec2 = '" + Spec2 + "', @Spec3 = '" + Spec3 + @"',
                                @Quantity = '" + Quantity + "', @QuantityUnit = '" + QuantityUnit + "', @Currency = '" + CurrencySymbol + @"',
                                @Amount ='" + Amount + "', @Priority='" + Priority + "',@ShortListID='" + ShortListID + "',@QuoteID='" + QuoteID + @"',
                                @EntityFeedChannelID = '" + EntityFeedChannelID + "',@LeadTagValue = '" + LeadTagValue + "',@AssociateFeedChannelID ='" + AssociateFeedChannelID + @"',
	                            @Date1  ='" + Date1 + "',@Date2='" + Date2 + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Oh_get_buildings_details(string project_id, string Building_Id)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();


            //DataTable dt = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.Oh_get_buildings_details @ProjectID='" + project_id + "',@Building_Id='" + Building_Id + "'");
            DataTable dt = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.[OH_insert_Buildings] @Action = 'Get', @Project_ID = '" + project_id + "',@Building_ID = '" + Building_Id + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult OH_Get_wingdetail(string project_id, string Building_Id)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();


            DataTable dt = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.OH_Get_wingdetail @project_id='" + project_id + "',@Building_ID='" + Building_Id + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult OH_get_bhknames(string project_id, string Project_Type)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();


            DataTable dt = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.OH_get_bhknames @ProjectID='" + project_id + "',@Project_Type='" + Project_Type + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult PLCRate_ApplicableArea()
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.bindPLCApplicableArea");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult OH_get_project_config_applicable_areas(string ProjectConfigID, string InventoryID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.OH_get_project_config_applicable_areas @ProjectConfigID='" + ProjectConfigID + "',@InventoryID='" + InventoryID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Crm_ShowArea_Rate(int project_id, int Inventory_ID, int Project_config_ID, int areatypeid)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();


            //DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.[crm_showarearate] @project_id='" + project_id + "',@Inventory_ID='" + Inventory_ID + "',@Project_config_ID='" + Project_config_ID + "',@InputAreaTypeID='" + areatypeid + "'");
            DataTable dt = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.[OH_Get_UnitOrConfig_Rate] @project_id='" + project_id + @"',
                            @Inventory_ID='" + Inventory_ID + "',@Project_config_ID='" + Project_config_ID + "',@InputAreaTypeID='" + areatypeid + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);

        }

        public ActionResult Crm_showtotalrate(int Inventory_ID, int Project_config_ID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();


            DataTable dt = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.OH_get_UnitConfig_Totalrate @Inventory_ID='" + Inventory_ID + "',@Project_config_ID='" + Project_config_ID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult get_salablewithproject(string Inventory_ID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();


            DataTable dt = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.get_salablewithproject @Inventory_ID='" + Inventory_ID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult Projectconfiguration(int project_id)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataSet dt = con.GetRecordWithDataset("exec oxyzen_homes.dbo.OH_get_project_configuration @project_id = '" + project_id + "', @ReraID ='0'");
            var jsondata = JsonHelper.ConvertDataSetToJsonString(dt);
            //DataTable dt = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.OH_get_Project_Configs @project_id='" + project_id + "'");
            //var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult InsertQuotes(string LeadThreadID, string Project_ID, string Building_ID, string Wing_ID, string UnitNumber,
            string WebsiteID, string Inventory_ID, string Project_Config_ID, string CRM_InventoryID, string QuotationRevisionNumber,
            string BaseRate, string TotalAmount, string type, string AssociateID, string AreatypeId, string landrate, string ModifiedArea,
            string ModifiedLandArea, string UnitReadyStatus, string VaryWhichRate)
        {
            Getquote _Getquote = new Getquote();
            DataTable dt = new DataTable();
            string baserate = "";
            if (type == "Sales")
            {
                //DataTable dtprice = con.GetRecordWithDataTable(" exec oxyzen_homes.dbo.FindTotalValue @ProjectID='" + Project_ID + "',@Building_Id='" + Building_ID + @"',
                //                            @Wing_ID='" + Wing_ID + "',@Floor_LayoutID='',@UnitID='',@FloorID='',@InventoryID='" + Inventory_ID + @"',
                //                            @Project_Config_Id='" + Project_Config_ID + "',@Totalvalue='" + TotalAmount + "',@BasicAreaTypeID='" + AreatypeId + @"',
                //                            @Tax_GroupID=0,@landrate=" + landrate + "  ");
                //if (dtprice.Rows.Count > 0)
                //{
                //    baserate = dtprice.Rows[0]["salesprice"].ToString();
                //}
            }
            if (landrate == "")
            {
                landrate = "0.00";
            }
            if (type == "Sales")
            {
                BaseRate = "0";
            }
            else
            {
                TotalAmount = "0";
            }
            DataSet ds = con.GetRecordWithDataset("declare @ReturnValue int=0,@CRM_InventoryID varchar(100)='" + CRM_InventoryID + "',@QuotationRevisionNumber varchar(100)='" + QuotationRevisionNumber + @"',@QuoteID int;
                exec glivebooks.dbo.crm_insert_quotes @LeadThreadID='" + LeadThreadID + "',@Building_ID='" + Building_ID + @"',
                @Wing_ID='" + Wing_ID + "',@UnitNumber='" + UnitNumber + "',@Inventory_ID='" + Inventory_ID + "',@Project_Config_ID='" + Project_Config_ID + @"',
                @BaseRate=" + BaseRate + @", @AreatypeId='" + AreatypeId + "',@landrate='" + landrate + "',@TotalAmount='" + TotalAmount + "',@ModifiedArea='" + ModifiedArea + @"',
                @ModifiedLandArea='" + ModifiedLandArea + "',@UnitReadyStatus ='" + UnitReadyStatus + "',@VaryWhichRate ='" + VaryWhichRate + @"'
                ,@CRM_InventoryID=@CRM_InventoryID output,@QuotationRevisionNumber=@QuotationRevisionNumber output,@QuoteID=@QuoteID output,@ReturnValue=@ReturnValue output;
                select @CRM_InventoryID as CRM_InventoryID,@QuotationRevisionNumber as QuotationRevisionNumber,@QuoteID as QuoteID,@ReturnValue as ReturnValue");
            if (ds.Tables.Count > 1)
            {
                dt = ds.Tables[ds.Tables.Count - 1];
            }
            else if (ds.Tables.Count > 0)
            {
                dt = ds.Tables[0];
            }

            if (dt.Rows.Count > 0)
            {
                _Getquote.CRM_InventoryID = dt.Rows[0]["CRM_InventoryID"].ToString();
                _Getquote.QuotationRevisionNumber = dt.Rows[0]["QuotationRevisionNumber"].ToString();
                _Getquote.QuoteID = dt.Rows[0]["QuoteID"].ToString();
                _Getquote.ReturnValue = int.Parse(dt.Rows[0]["ReturnValue"].ToString());
                DataTable dtpush = con.GetRecordWithDataTable(" exec glivebooks.dbo.sendFeednotification @LeadThreadID='" + LeadThreadID + "',@Target_ID='" + dt.Rows[0]["CRM_InventoryID"].ToString() + "',@SystemFeedEventType_ID=3");
                if (dtpush.Rows.Count > 0)
                {
                    for (int i = 0; i < dtpush.Rows.Count; i++)
                    {
                        DataTable dt1 = con.GetRecordWithDataTable("select DeviceID from ode.dbo.contactalertkey where websiteid='3' and ContactID='" + dtpush.Rows[i]["Associate_ID"].ToString() + "'");
                        if (dt1.Rows.Count > 0)
                        {
                            for (int k = 0; k < dt1.Rows.Count; k++)
                            {
                                //sendnotification(dt1.Rows[k]["DeviceID"].ToString(), dtpush.Rows[i]["FeedFormattedText"].ToString());
                            }
                        }
                    }
                }
            }

            return Json(_Getquote, JsonRequestBehavior.AllowGet);
        }
        public ActionResult Re_CreateBookingAcceptQuote(string LeadThreadID, string WebsiteID, string CRM_InventoryID, string QuotationRevisionNumber)
        {
            var Model = new Relationshipdetail();

            string msg = "";
            int i = con.InsertUpdateCommand("exec glivebooks.dbo.[Re_CreateBookingAcceptQuote] '" + LeadThreadID + "','" + CRM_InventoryID + "','" + QuotationRevisionNumber + "'");
            if (i > 0)
            {
                msg = "success";
            }
            else
            {
                msg = "Error";

            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_lead_thread_quotation_update(string LeadThreadID, string WebsiteID, string CRM_InventoryID, string QuotationRevisionNumber, string BaseRate,
            int UpdateStatus, string type, string LandPrice, string salesprice, string VaryWhichRate)
        {
            string msg = "";
            if (LandPrice == "")
            {
                LandPrice = "0.00";
            }

            DataTable dtq = con.GetRecordWithDataTable(" exec glivebooks.dbo.crm_update_lead_thread_quotation  @LeadThreadID='" + LeadThreadID + @"',
                @CRM_InventoryID='" + CRM_InventoryID + @"',@QuotationRevisionNumber='" + QuotationRevisionNumber + "',@BaseRate='" + BaseRate + @"',
                @updatestatus='" + UpdateStatus + "',@type='" + type + "',@LandRate=" + LandPrice + ",@TotalAmount='" + salesprice + "',@VaryWhichRate='" + VaryWhichRate + "'");
            DataTable dtpush = con.GetRecordWithDataTable(" exec glivebooks.dbo.sendFeednotification @LeadThreadID='" + LeadThreadID + "',@Target_ID='" + CRM_InventoryID + "',@SystemFeedEventType_ID=4");
            if (dtpush.Rows.Count > 0)
            {
                for (int j = 0; j < dtpush.Rows.Count; j++)
                {
                    DataTable dt1 = con.GetRecordWithDataTable("select DeviceID from ode.dbo.contactalertkey where websiteid='3' and ContactID='" + dtpush.Rows[j]["Associate_ID"].ToString() + "'");
                    if (dt1.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt1.Rows.Count; i++)
                        {
                            //sendnotification(dt1.Rows[i]["DeviceID"].ToString(), dtpush.Rows[j]["FeedFormattedText"].ToString());
                        }
                    }
                }
            }
            if (dtq.Rows.Count > 0)
            {
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Crm_ShowPrice_Details(string LeadThreadID, string CRM_InventoryID, string QuotationRevisionNumber)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataSet ds = con.GetRecordWithDataset(@"exec glivebooks.dbo.[crm_get_quote_price_details] @LeadThreadID='" + LeadThreadID + @"',
                            @CRM_InventoryID='" + CRM_InventoryID + "',@QuotationRevisionNumber='" + QuotationRevisionNumber + @"';
                            exec glivebooks.dbo.[crm_get_quote_share_details] @QuotationRevisionNumber = '" + QuotationRevisionNumber + @"',
@CRM_InventoryID = '" + CRM_InventoryID + @"';
                            ");
            var jsondata = JsonHelper.ConvertDataSetToJsonString(ds);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        //public ActionResult QuotesMail(int ProjectID, int? Building_Id, int? Wing_ID, int? Floor_LayoutID, int? FloorID, string UnitID, int? InventoryID, int? Project_Config_Id, decimal? SalesPrice, string CRM_InventoryID, string QuotationRevisionNumber, string Applicant_id)
        //{
        //    if (SalesPrice == null)
        //    {
        //        SalesPrice = 0;
        //    }
        //    var _pricesheetdata = new OxyzenHomes.Models.pricesheetdata();
        //    string BasicAreaTypeID = "3";
        //    DataTable dtareatype = con.GetRecordWithDataTable(" select AreaType_ID from  glivebooks.dbo.crm_lead_thread_quotation_component where CRM_InventoryID ='" + CRM_InventoryID + "' and QuotationRevisionNumber ='" + QuotationRevisionNumber + "' and  BasicValue_ComponentID = 2");
        //    if (dtareatype.Rows.Count > 0)
        //    {
        //        BasicAreaTypeID = dtareatype.Rows[0]["AreaType_ID"].ToString();
        //    }

        //    //DataSet dt = con.GetRecordWithDataset(" exec oxyzen_homes.dbo.bindpricesheetConfiguration @ProjectID=" + ProjectID + ",@Building_Id='" + Building_Id + "',@Wing_ID='" + Wing_ID + "',@Floor_LayoutID='" + Floor_LayoutID + "', @UnitID='" + UnitID + "',@FloorID='" + FloorID + "' ,@InventoryID='" + InventoryID + "', @Project_Config_Id='" + Project_Config_Id + "', @SalesPrice=" + SalesPrice + ",@BasicAreaTypeID='" + BasicAreaTypeID + "',@Tax_GroupID=''");
        //    DataSet dt = con.GetRecordWithDataset(" exec oxyzen_homes.dbo.[Bind_PriceSheet_PriceCalc] @ProjectID=" + ProjectID + ",@Building_Id='" + Building_Id + @"',
        //            @Wing_ID='" + Wing_ID + "',@Layout_ID='" + Floor_LayoutID + "', @UnitID='" + UnitID + "',@FloorID='" + FloorID + "' ,@InventoryID='" + InventoryID + @"',
        //            @Project_Config_Id='" + Project_Config_Id + "', @SalesPrice=" + SalesPrice + ",@BasicAreaTypeID='" + BasicAreaTypeID + "',@Tax_GroupID='',@landrate=0");

        //    if (dt.Tables[0].Rows.Count > 0)
        //    {
        //        _pricesheetdata.Project_id = int.Parse(dt.Tables[0].Rows[0]["Projectid"].ToString());
        //        _pricesheetdata.name = dt.Tables[0].Rows[0]["name"].ToString();
        //        _pricesheetdata.Project_Config_Id = int.Parse(dt.Tables[0].Rows[0]["Project_Config_Id"].ToString());
        //        _pricesheetdata.Carpet_Area = dt.Tables[0].Rows[0]["Carpet_Area"].ToString();
        //        _pricesheetdata.CARPET_AREA_RERA = dt.Tables[0].Rows[0]["CARPET_AREA_RERA"].ToString();
        //        _pricesheetdata.Salable_Area = dt.Tables[0].Rows[0]["Salable_Area"].ToString();
        //        _pricesheetdata.bhk_details = dt.Tables[0].Rows[0]["bhk_details"].ToString();
        //        _pricesheetdata.Generate_Unit_Name = dt.Tables[0].Rows[0]["Generate_Unit_Name"].ToString();
        //        _pricesheetdata.Unit_Code = dt.Tables[0].Rows[0]["Unit_Code"].ToString();
        //        _pricesheetdata.FloorNumber = dt.Tables[0].Rows[0]["FloorNumber"].ToString();
        //        _pricesheetdata.Building_Name = dt.Tables[0].Rows[0]["Building_Name"].ToString();
        //        _pricesheetdata.Wing_Name = dt.Tables[0].Rows[0]["Wing_Name"].ToString();
        //        _pricesheetdata.booking_amount = dt.Tables[0].Rows[0]["booking_amount"].ToString();
        //        _pricesheetdata.city_name = dt.Tables[0].Rows[0]["city_name"].ToString();
        //        _pricesheetdata.region_name = dt.Tables[0].Rows[0]["region_name"].ToString();
        //        _pricesheetdata.locality_name = dt.Tables[0].Rows[0]["locality_name"].ToString();
        //        _pricesheetdata.unit_name = dt.Tables[0].Rows[0]["unit_name"].ToString();
        //        _pricesheetdata.Project_Terms_And_Condition = dt.Tables[0].Rows[0]["Project_Terms_And_Condition"].ToString();
        //        _pricesheetdata.currentdate = dt.Tables[0].Rows[0]["currentdate"].ToString();
        //        _pricesheetdata.booking_currency = dt.Tables[0].Rows[0]["booking_currency"].ToString().Replace("`", "<i class='fa fa-inr' aria-hidden='true' style='font-size:15px;'></i>");
        //        _pricesheetdata.project_logo = dt.Tables[0].Rows[0]["project_logo"].ToString().Replace(@"\", @"/");
        //        _pricesheetdata.developer_logo = dt.Tables[0].Rows[0]["developer_logo"].ToString().Replace(@"\", @"/");
        //        _pricesheetdata.PLCvalue = dt.Tables[0].Rows[0]["PLCvalue"].ToString();
        //        _pricesheetdata.plc_currency = dt.Tables[0].Rows[0]["plc_currency"].ToString().Replace("`", "<i class='fa fa-inr' aria-hidden='true' style='font-size:14px;'></i>");
        //        _pricesheetdata.plc_areaunit = dt.Tables[0].Rows[0]["plc_areaunit"].ToString();
        //        _pricesheetdata.building_id = int.Parse(dt.Tables[0].Rows[0]["Building_Id"].ToString());
        //        _pricesheetdata.Inventory_ID = int.Parse(dt.Tables[0].Rows[0]["Inventory_ID"].ToString());
        //        _pricesheetdata.rera_carpet_rate = dt.Tables[0].Rows[0]["rera_carpet_rate"].ToString();
        //        _pricesheetdata.ExtenSION_Area_RERA = dt.Tables[0].Rows[0]["ExtenSION_Area_RERA"].ToString();
        //        _pricesheetdata.UsableArea = dt.Tables[0].Rows[0]["UsableArea"].ToString();

        //    }
        //    if (dt.Tables[1].Rows.Count > 0)
        //    {
        //        List<pricesheet> list = new List<pricesheet>();

        //        for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
        //        {
        //            list.Add(new pricesheet()
        //            {
        //                ProjectPrice_SheetDetailsid = int.Parse(dt.Tables[1].Rows[i]["ProjectPrice_SheetDetailsid"].ToString()),

        //                VersionNo = dt.Tables[1].Rows[i]["VersionNo"].ToString(),
        //                Charge_type = dt.Tables[1].Rows[i]["Charge_type"].ToString(),
        //                Charges_ID = int.Parse(dt.Tables[1].Rows[i]["Charges_ID"].ToString()),
        //                chargename = dt.Tables[1].Rows[i]["chargename"].ToString(),
        //                Tax_TypeID = int.Parse(dt.Tables[1].Rows[i]["Tax_TypeID"].ToString()),
        //                Tax_Name = dt.Tables[1].Rows[i]["Tax_Name"].ToString(),
        //                PLCType_ID = int.Parse(dt.Tables[1].Rows[i]["PLCType_ID"].ToString()),
        //                CalculationType_ID = int.Parse(dt.Tables[1].Rows[i]["CalculationType_ID"].ToString()),
        //                Calculation = dt.Tables[1].Rows[i]["Calculation"].ToString(),
        //                AreaType_ID = int.Parse(dt.Tables[1].Rows[i]["AreaType_ID"].ToString()),
        //                Area_Description = dt.Tables[1].Rows[i]["Area_Description"].ToString(),
        //                Value = decimal.Parse(dt.Tables[1].Rows[i]["Value"].ToString()),
        //                Includein_AgreementValue = bool.Parse(dt.Tables[1].Rows[i]["Includein_AgreementValue"].ToString()),
        //                GST = dt.Tables[1].Rows[i]["GST"].ToString(),
        //                Surcharge1 = decimal.Parse(dt.Tables[1].Rows[i]["Surcharge1"].ToString()),
        //                Surcharge2 = decimal.Parse(dt.Tables[1].Rows[i]["Surcharge2"].ToString()),
        //                Total_GST = decimal.Parse(dt.Tables[1].Rows[i]["Total_GST"].ToString()),
        //                Total_Value = dt.Tables[1].Rows[i]["Total_Value"].ToString(),
        //                Includein_CommissionPayment = bool.Parse(dt.Tables[1].Rows[i]["Includein_CommissionPayment"].ToString()),
        //                Rate = dt.Tables[1].Rows[i]["Rate"].ToString(),
        //                paymentStage_Description = dt.Tables[1].Rows[i]["paymentStage_Description"].ToString(),
        //                SalesPrice = decimal.Parse(dt.Tables[1].Rows[i]["SalesPrice"].ToString()),
        //                SalesPrice_areaunit = dt.Tables[1].Rows[i]["SalesPrice_areaunit"].ToString(),
        //                SalesPrice_currency = dt.Tables[1].Rows[i]["SalesPrice_currency"].ToString(),
        //                priceCurrency = dt.Tables[1].Rows[i]["priceCurrency"].ToString(),
        //                Area_Unit_name = dt.Tables[1].Rows[i]["Area_Unit_name"].ToString(),
        //                area = dt.Tables[1].Rows[i]["area"].ToString(),
        //                final_value = dt.Tables[1].Rows[i]["final_value"].ToString(),
        //                salespriceareatypeid = int.Parse(dt.Tables[1].Rows[i]["salespriceareatypeid"].ToString())
        //            });
        //        }
        //        _pricesheetdata._pricesheet = list;
        //    }

        //    if (dt.Tables[2].Rows.Count > 0)
        //    {
        //        List<pricepaymentschedule> listpaymentschedule = new List<pricepaymentschedule>();

        //        for (int i = 0; i < dt.Tables[2].Rows.Count; i++)
        //        {
        //            listpaymentschedule.Add(new pricepaymentschedule()
        //            {
        //                stageno = int.Parse(dt.Tables[2].Rows[i]["stageno"].ToString()),
        //                Stage_Description = dt.Tables[2].Rows[i]["Stage_Description"].ToString(),
        //                Payment_Stage = dt.Tables[2].Rows[i]["Payment_Stage"].ToString(),
        //                Percentage = decimal.Parse(dt.Tables[2].Rows[i]["Percentage"].ToString()),
        //                Cumulative_Percentage = decimal.Parse(dt.Tables[2].Rows[i]["Cumulative_Percentage"].ToString()),
        //                Amount = decimal.Parse(dt.Tables[2].Rows[i]["Amount"].ToString()),
        //                per_amount = dt.Tables[2].Rows[i]["per_amount"].ToString(),
        //                cumu_peramt = dt.Tables[2].Rows[i]["cumu_peramt"].ToString(),
        //                Currency = dt.Tables[2].Rows[i]["Currency"].ToString()
        //            });
        //        }
        //        _pricesheetdata._pricepaymentschedule = listpaymentschedule;
        //    }

        //    var type = new JavaScriptSerializer().Serialize(_pricesheetdata);

        //    var Result = Formatter.RenderRazorViewToString(this, "_pricesheetapp", _pricesheetdata);
        //    StringBuilder sb = new StringBuilder();
        //    sb.Append(@"<html><head><title></title><meta charset='utf-8' /></head><body>");
        //    sb.Append(Result);
        //    sb.Append(@"</body></html>");
        //    HtmlToPdf converter = new HtmlToPdf();
        //    SelectPdf.PdfDocument doc = converter.ConvertHtmlString(sb.ToString());

        //    // create memory stream to save PDF
        //    MemoryStream pdfStream = new MemoryStream();
        //    string s = "~/PriceSheet/" + "Q." + CRM_InventoryID + "." + QuotationRevisionNumber + ".pdf";
        //    string attchsubject = "Q." + CRM_InventoryID + "." + QuotationRevisionNumber + ".pdf";
        //    // save pdf document into a MemoryStream
        //    doc.Save(pdfStream);
        //    System.IO.File.WriteAllBytes(Server.MapPath(s), pdfStream.ToArray());


        //    string subject = "";
        //    DataTable dtleadthread = con.GetRecordWithDataTable("exec  glivebooks.dbo.[crm_get_quote_share_details]  @CRM_InventoryID='" + CRM_InventoryID + "', @QuotationRevisionNumber='" + QuotationRevisionNumber + "'");
        //    if (dtleadthread.Rows.Count > 0)
        //    {
        //        string Associate_name = dtleadthread.Rows[0]["associatename"].ToString();
        //        string Associate_Mobile = dtleadthread.Rows[0]["associatemobile"].ToString();
        //        string Associate_Email = dtleadthread.Rows[0]["associateemail"].ToString();
        //        string User_Email = dtleadthread.Rows[0]["email"].ToString();
        //        string User_FullName = dtleadthread.Rows[0]["full_name"].ToString();
        //        string LeadThreadID = dtleadthread.Rows[0]["LeadThreadID"].ToString();
        //        string bodymsg = @"<div dir='auto'>Dear " + dtleadthread.Rows[0]["full_name"].ToString() + " , <br><br>Greetings from OxyzenHomes.com<br><br><br><br>Please find requested quotation attached for unit mentioned in the subject above. <br><br><br>If you want to go ahead with this quotation, please click <span>here for <a href='http://13.126.57.225/oxyzenapp/crm_UpdateQuote_Response?LeadThreadID=" + dtleadthread.Rows[0]["LeadThreadID"].ToString() + "&WebsiteID=3&CRM_InventoryID=" + CRM_InventoryID + "&QuotationRevisionNumber=" + QuotationRevisionNumber + "&type1=accept' > Accept</a></span>" +
        //", otherwise click here for <a href='http://13.126.57.225/oxyzenapp/crm_UpdateQuote_Response?LeadThreadID=" + dtleadthread.Rows[0]["LeadThreadID"].ToString() + " &WebsiteID=3&CRM_InventoryID=" + CRM_InventoryID + "&QuotationRevisionNumber=" + QuotationRevisionNumber + "&type1=reject'>Reject</a>" +
        //".<br><br>Thanks, " +
        //"<br>" + dtleadthread.Rows[0]["associatename"].ToString() + "<br>" + dtleadthread.Rows[0]["associatemobile"].ToString() + " </div><div class='adL'><span class='im'><br><br>24x7 Customer Support | Easy to Use <br></span></div>" +
        //"</div>";
        //        pdfStream.Position = 0;
        //        string mailfrom = dtleadthread.Rows[0]["associateemail"].ToString();
        //        var mailto = dtleadthread.Rows[0]["email"].ToString();
        //        DataTable dt5 = con.GetRecordWithDataTable(" exec glivebooks.dbo.Crm_showMailHeaderquote @LeadThreadID='" + dtleadthread.Rows[0]["LeadThreadID"].ToString() + "',@CRM_InventoryID='" + CRM_InventoryID + "'");
        //        if (dt5.Rows.Count > 0)
        //        {
        //            subject = dt5.Rows[0]["Name"].ToString();


        //        }
        //        try
        //        {
        //            MailMessage mail = new MailMessage();
        //            string SendTo = "harshit@inventive.in";
        //            string TemplateId = "d-20a979cf54874edc8715ad1a73895d86";
        //            string sendgridkey = "";
        //            DataTable dt12 = con.GetRecordWithDataTable("Exec ode.[dbo].[ode_get_sms_email_accounts] '3','Transactional'");
        //            if (dt12.Rows.Count > 0)
        //            {
        //                sendgridkey = dt12.Rows[0]["AccessKey"].ToString();
        //            }
        //            sendgridkey = sendgridkey.Trim().ToString();
        //            var sendGridClient = new SendGridClient(sendgridkey);
        //            var sendGridMessage = new SendGridMessage();

        //            var message = "";

        //            var bytes = pdfStream.ToArray();
        //            var file = Convert.ToBase64String(bytes);
        //            sendGridMessage.AddAttachment(attchsubject, file);

        //            try
        //            {

        //                sendGridMessage.SetTemplateData(new Crm_Share_Quote_Detail()
        //                {
        //                    User_FullName = User_FullName,
        //                    LeadThreadID = LeadThreadID,
        //                    CRM_InventoryID = CRM_InventoryID,
        //                    QuotationRevisionNumber = QuotationRevisionNumber,
        //                    Associate_name = Associate_name,
        //                    Associate_Mobile = Associate_Mobile
        //                });
        //                sendGridMessage.SetFrom("udai@oxyzenhomes.com", "Udai Goyal");
        //                sendGridMessage.AddTo(SendTo, Associate_name);

        //                sendGridMessage.SetTemplateId(TemplateId);

        //                var response = sendGridClient.SendEmailAsync(sendGridMessage).Result;
        //                if (response.StatusCode == System.Net.HttpStatusCode.Accepted)
        //                {
        //                    message = response.StatusCode.ToString();
        //                    Console.WriteLine("Email sent");
        //                }
        //                else
        //                {
        //                    message = response.StatusCode.ToString();
        //                }


        //            }
        //            catch (Exception ex)
        //            {
        //                return Json(ex.Message, JsonRequestBehavior.AllowGet);
        //            }


        //            return Json(message, JsonRequestBehavior.AllowGet);
        //            //  MailMessage mail = new MailMessage();
        //            //  mail.From = new MailAddress(mailfrom);
        //            //  mail.To.Add(mailto);
        //            //  mail.CC.Add(dtleadthread.Rows[0]["LoginIdMail"].ToString());
        //            //  mail.CC.Add(mailfrom);
        //            //  mail.Subject = subject;
        //            //  mail.Body = bodymsg;
        //            //  mail.Attachments.Add(new Attachment(pdfStream, attchsubject));
        //            //  mail.IsBodyHtml = true;
        //            //  mail.Priority = MailPriority.High;
        //            //  SmtpClient smtp = new SmtpClient();
        //            //  smtp.Host = "email-smtp.us-east-1.amazonaws.com"; //Host name
        //            //  smtp.Port = 587;
        //            //  smtp.Credentials = new System.Net.NetworkCredential
        //            //("AKIAID4CTM6TAZP5NX7Q", "Akx+muLlF5UnPGms8c39Jx/YZapLKvDntPoMR9DCx9TJ");
        //            //  smtp.Send(mail);
        //        }
        //        catch (Exception)
        //        {
        //            throw;
        //        }
        //    }
        //    return Json(s, JsonRequestBehavior.AllowGet);

        //}


        public class Crm_Share_Quote_Detail
        {
            public string Associate_name { get; set; }
            public string Associate_Mobile { get; set; }
            public string Associate_Email { get; set; }
            public string User_Email { get; set; }
            public string User_FullName { get; set; }
            public string LeadThreadID { get; set; }
            public string CRM_InventoryID { get; set; }
            public string QuotationRevisionNumber { get; set; }
        }
        public ActionResult TestingPartial()
        {
            return PartialView("_Testing");
        }
        public ActionResult MusicPage_Partial()
        {
            //Feed_Channel_List Feed_Channel_List = new Feed_Channel_List();
            //List<Framework.loginInfo> loginInfo = new List<Framework.loginInfo>();
            //loginInfo = obj.retrivelogininfo();
            //Feed_Channel_List.loginInfo = loginInfo;
            return PartialView("~/Views/workplace/MusicPagePartial.cshtml");
        }
        public ActionResult GetMessagePartial()
        {
            Feed_Channel_List Feed_Channel_List = new Feed_Channel_List();
            List<Framework.loginInfo> loginInfo = new List<Framework.loginInfo>();
            loginInfo = obj.retrivelogininfo();
            Feed_Channel_List.loginInfo = loginInfo;
            return PartialView("~/Views/workplace/_ChatMessagePartial.cshtml", Feed_Channel_List);
        }
        public ActionResult SingleUserStoriesPartial()
        {
            Feed_Channel_List Feed_Channel_List = new Feed_Channel_List();
            List<Framework.loginInfo> loginInfo = new List<Framework.loginInfo>();
            loginInfo = obj.retrivelogininfo();
            Feed_Channel_List.loginInfo = loginInfo;
            return PartialView("~/Views/workplace/_SingleUserStoriesPartial.cshtml", Feed_Channel_List);

        }
        public ActionResult GetFeedPopUpsPartial()
        {
            Feed_Channel_List Feed_Channel_List = new Feed_Channel_List();
            List<Framework.loginInfo> loginInfo = new List<Framework.loginInfo>();
            loginInfo = obj.retrivelogininfo();
            Feed_Channel_List.loginInfo = loginInfo;
            Feed_Channel_List._List_Crm_FeedVisiblity = _workplace.Get_Crm_FeedVisiblity();
            return PartialView("~/Views/workplace/_FeedPopUps.cshtml", Feed_Channel_List);
        }
        public ActionResult Crm_Activity_Type(string CRMActivityTypeID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_show_activity_type @CRMActivityTypeID='" + CRMActivityTypeID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult Crm_Activity_Sub_Type(string CRMActivityTypeID, string OnlySchedule)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_show_activity_Sub_Type @CRMActivityTypeID='" + CRMActivityTypeID + "',@OnlySchedule='" + OnlySchedule + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult Crm_ShowWorkFlowSetUp()
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.show_crm_WorkflowSet_up");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult Crm_Activity_Channel(string CRMActivityTypeID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_show_Activity_Channel @ActivityTypeID='" + CRMActivityTypeID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult crm_lead_check_tags(string EntityFeedChannelID, string ProjectID, string TagName, string TagMobileCountryCode, string TagMobile)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataSet dt = con.GetRecordWithDataset(@"declare @Message varchar(100),@CreateLead int=0 ;
                            exec glivebooks.dbo.crm_lead_check_tags @EntityFeedChannelID='" + EntityFeedChannelID + "',@ProjectID='" + ProjectID + @"', 
                            @TagName=N'" + TagName.Replace("'", "''") + "', @TagMobileCountryCode='" + TagMobileCountryCode + "', @TagMobile='" + TagMobile + @"',
                            @Message =@Message output,@CreateLead =@CreateLead output; select @Message as Message,@CreateLead as CreateLead;");
            DataTable ds = new DataTable();
            if (dt.Tables.Count > 0)
            {
                ds = dt.Tables[dt.Tables.Count - 1];
            }

            var jsondata = JsonHelper.ConvertDataTableToJsonString(ds);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult Crm_Add_Activity(string LeadThreadID, string OldActivityThreadID, string ActivitySubTypeID, string ActivityChannelID,
            string ActivityDescription, string schedule_date, string Schedule_Enddate, string AssociateID, string ActivityReport, string OldActivityReport,
            string Enddatetime, string ActivityTagtypedata, string ActivityLocationTypeID, string ActualStart, string ActualEnd, string ActivityStatusID, string InviteeEmails)
        {
            if (ActualStart == null)
            {
                ActualStart = "";
            }
            if (ActualEnd == null)
            {
                ActualEnd = "";
            }
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataSet dt = con.GetRecordWithDataset(@"declare @ActivityThreadID varchar(100) ;
                            exec glivebooks.dbo.Crm_Add_Activity @LeadThreadID='" + LeadThreadID + "',@OldActivityThreadID='" + OldActivityThreadID + @"', 
                            @ActivitySubTypeID='" + ActivitySubTypeID + "', @ActivityChannelID='" + ActivityChannelID + "', @ActivityDescription='" + ActivityDescription + @"',
                            @schedule_date='" + schedule_date + "', @Schedule_Enddate='" + Schedule_Enddate + @"',@AssociateID='" + AssociateID + @"',
                            @ActivityReport='" + ActivityReport + "', @OldActivityReport='" + OldActivityReport + @"',
                            @ActivityTagtypedata='" + ActivityTagtypedata + "', @ActivityLocationTypeID='" + ActivityLocationTypeID + @"',
                            @ActualStart='" + ActualStart + "',@ActualEnd='" + ActualEnd + "',@ActivityStatusID='" + ActivityStatusID + @"',
                            @ActivityInvitees='" +InviteeEmails + @"' ,
                            @ActivityThreadID =@ActivityThreadID output; select @ActivityThreadID as ActivityThreadID;");
            DataTable ds = new DataTable();
            if (dt.Tables.Count > 0)
            {
                ds = dt.Tables[dt.Tables.Count - 1];
            }

            var jsondata = JsonHelper.ConvertDataTableToJsonString(ds);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult crm_ActivityThreadTag_optionList_Progress()
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_ActivityThreadTag_optionList_Progress");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_insert_activity_media(string ActionType, string ActivityThreadID, string MediaCaption,
            string Mediaurl, string MediaDuration, string TimeToLiveInDays,string LeadThreadID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_insert_activity_media @Action='" + ActionType + @"',
                            @ActivityThreadID='" + ActivityThreadID + "',@MediaCaption ='" + MediaCaption + "', @Mediaurl ='" + Mediaurl + @"',
                            @MediaDuration ='" + MediaDuration + "', @TimeToLiveInDays='" + TimeToLiveInDays + "',@LeadThreadID='"+ LeadThreadID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_insert_drip_campaigns(string ActionType,string EntityFeedChannelID,string DripCampaignID,string CampaignName,string ScheduleTypeID,string Frequency,
            string DayoftheWeek,string DayoftheMonth, string ScheduleDate,string ScheduleTime,string DripID,string StakeHolderTypeID,string WorkteamID,string WorkteamConfigID,
            string EntityContactFeedChannelID,string LeadThreadStatusID,string FromLeadThreadStageID,string ToLeadThreadStageID,string SourceText,string MediaID,string FeedID,
            string CampaignText,string MessageTemplateID,string RunID,string ToFeedChannelID,string IsActive,string ActivityChannelID, string ActivityLookBackDays, string LeadLookBackDays, string LookBackStartDays, string ActivitySubTypeID, string RepeatCount)
        {
            DataSet ds = con.GetRecordWithDataset(@"declare @ReturnValue int=0;exec glivebooks.dbo.crm_insert_drip_campaigns @Action = '" + ActionType + @"',@EntityFeedChannelID = '"+ EntityFeedChannelID + @"',
                            @DripCampaignID = '"+ DripCampaignID + "',@CampaignName = '"+ CampaignName + "',@ScheduleTypeID  ='"+ ScheduleTypeID + @"',
                            @Frequency ='"+ Frequency + "',@DayoftheWeek ='"+ DayoftheWeek + "',@DayoftheMonth ='"+ DayoftheMonth + "',@ScheduleDate = '"+ ScheduleDate + @"',
                            @ScheduleTime ='"+ ScheduleTime + "',@DripID ='"+ DripID + "',@StakeHolderTypeID ='"+ StakeHolderTypeID + "',@WorkteamID ='"+ WorkteamID + @"',
                @WorkteamConfigID='"+ WorkteamConfigID + "',@EntityContactFeedChannelID ='"+ EntityContactFeedChannelID + "',@LeadThreadStatusID='"+ LeadThreadStatusID + @"',
                       @FromLeadThreadStageID ='"+ FromLeadThreadStageID + "',@ToLeadThreadStageID ='"+ ToLeadThreadStageID + "',@Source ='"+ SourceText + @"',
                            @MediaID ='"+ MediaID + "',@FeedID ='"+ FeedID + "',@CampaignText ='"+ CampaignText + "',@MessageTemplateID ='"+ MessageTemplateID + @"',
	                        @RunID ='"+ RunID + "',@ToFeedChannelID ='"+ ToFeedChannelID + "',@Active='"+IsActive+ "',@ActivityChannelID='"+ ActivityChannelID + @"',
            @ActivityLookBackDays ='"+ ActivityLookBackDays + "',@LeadLookBackDays ='"+ LeadLookBackDays + "',@LookBackStartDays='"+ LookBackStartDays + @"',@ActivitySubTypes='" + ActivitySubTypeID + "',@RepeatCount='"+RepeatCount+ @"',
                            @ReturnValue=@ReturnValue output;select @ReturnValue as ReturnValue");
            var jsondata = JsonHelper.ConvertDataSetToJsonString(ds);
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_activity_channel_data()
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_show_Activity_Channel ");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult crm_activity_sub_type_data()
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_get_activity_Sub_Type ");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult get_template_data(string EntityFeedChannelID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_Insert_Update_ListCampaignMessages @Action = 'Get',@EntityFeedChannelID = '" + EntityFeedChannelID + "',@ApplicationMessageTemplatesOnly =1,@ApplicationID = 1 ");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_get_lead_activity(string LeadThreadID, string ActivityThreadID,
            string CRMActivityTypeID, string CRMActivitySubTypeID,string CRMActivityChannelID, string CRMActivitystatusID, string LeadTagValue
            ,   string Fromdate, string Todate, string AssociateFeedChannelID, string PageSize = "20", string PageID = "1",
            string AgencyFeedChannelID = "0", string AgencyContactFeedChannelID = "0", string RowNum = "1", string LoginFeedChannelID = "0", string EntityFeedChannelID = "0")
        {
            // also used  in Sale.Net App
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_get_lead_activity @LeadThreadID ='" + LeadThreadID + "',@ActivityThreadID ='" + ActivityThreadID + @"',@CRMActivityTypeID='" + CRMActivityTypeID + "',@CRMActivitySubTypeID ='" + CRMActivitySubTypeID + "',@CRMActivityChannelID ='" + CRMActivityChannelID + "', @CRMActivitystatusID='" + CRMActivitystatusID + @"',
                            @LeadTagValue='" + LeadTagValue + "',@PageID='" + PageID + "',@PageSize='" + PageSize + @"',
                            @Fromdate='" + Fromdate + "',@Todate='" + Todate + "',@AssociateFeedChannelID='" + AssociateFeedChannelID + @"',
                            @AgencyFeedChannelID='" + AgencyFeedChannelID + "',@AgencyContactFeedChannelID='" + AgencyContactFeedChannelID + "',@RowNum='" + RowNum + @"',
                            @EntityFeedChannelID='" + EntityFeedChannelID + "',@loginFeedChannelID='" + LoginFeedChannelID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_get_lead_quotes(string LoginFeedChannelID, string EntityFeedChannelID, string AssociateFeedChannelID, string LeadTagValue,
           string LeadStatusID, string date, string date1, string LeadFeedChannelID, string DealStatusID, string Buildingid, string Unitid, string ConfigurationID,
           string city_id, string LocalityID, string QuoteID, string AgencyFeedChannelID = "0", string AgencyContactFeedChannelID = "0")
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataSet dt = con.GetRecordWithDataset(@"Exec glivebooks.dbo.crm_get_lead_quotes @LoginFeedChannelID='" + LoginFeedChannelID + @"',
                            @EntityFeedChannelID  = '" + EntityFeedChannelID + "',@AssociateFeedChannelID  = '" + AssociateFeedChannelID + @"',
                            @LeadTagValue ='" + LeadTagValue + "',@LeadStatusID ='" + LeadStatusID + "',@date ='" + date + "',@date1 ='" + date1 + @"',
                            @LeadFeedChannelID ='" + LeadFeedChannelID + "',@DealStatusID ='" + DealStatusID + "',@Buildingid ='" + Buildingid + "',@Unitid ='" + Unitid + @"',
                            @ConfigurationID ='" + ConfigurationID + "',@city_id ='" + city_id + "',@LocalityID ='" + LocalityID + "',@QuoteID='" + QuoteID + @"',
                            @AgencyFeedChannelID='" + AgencyFeedChannelID + "',@AgencyContactFeedChannelID='" + AgencyContactFeedChannelID + "'");
            var jsondata = JsonHelper.ConvertDataSetToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult showInteraction(string LeadThreadID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_get_lead_history @LeadThreadID='" + LeadThreadID + "' ");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_insert_activity_schedule(string ActionType, string ActivityThreadID, string scheduledStart,
            string scheduledEnd, string ReSchedule_ReasonID, string Reason_Description, string SerialNumber, string ActualStart,
            string ActualEnd, string AssociateFeedChannelID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"exec glivebooks.dbo.[crm_insert_activity_schedule] @Action = '" + ActionType + @"',
                                @ActivityThreadID='" + ActivityThreadID + @"',
                                @scheduledStart ='" + scheduledStart + "', @scheduledEnd ='" + scheduledEnd + @"',
                                @ReSchedule_ReasonID ='" + ReSchedule_ReasonID + "', @Reason_Description ='" + Reason_Description + @"',
                                @SerialNumber='" + SerialNumber + "',@ActualStart='" + ActualStart + "',@ActualEnd='" + ActualEnd + @"',
                                @AssociateFeedChannelID='" + AssociateFeedChannelID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_insert_activity_thread_scheduling_confirmation(string ActionType, string ActivityThreadID, string SerialNumber,
            string AssociateFeedChannelID, string Confirmation_Report, string Confirmed)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"exec glivebooks.dbo.crm_insert_activity_thread_scheduling_confirmation @Action = '" + ActionType + @"',
                                @ActivityThreadID='" + ActivityThreadID + "' ,	@SerialNumber='" + SerialNumber + "' ,@AssociateFeedChannelID='" + AssociateFeedChannelID + @"' ,
                                @Confirmation_Report='" + Confirmation_Report + "' ,@Confirmed ='" + Confirmed + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult crm_update_activity(string ActionType, string ActivityThreadID, string Purpose, string Outcome)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_update_activity @Action='" + ActionType + "',@ActivityThreadID='" + ActivityThreadID + @"',
                            @ActivityDescription='" + Purpose + "',@ActivityReport='" + Outcome + "' ");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_insert_activity_thread_reviews(string ActionType, string ActivityThreadID, string ActivityReviewedByFeedChannelID, string ReviewRecommendations)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"exec glivebooks.dbo.crm_insert_activity_thread_reviews @Action = '" + ActionType + @"',
                                              @ActivityThreadID='" + ActivityThreadID + "',	@ActivityReviewedByFeedChannelID ='" + ActivityReviewedByFeedChannelID + @"',
                                                @ReviewRecommendations='" + ReviewRecommendations + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_insert_Activity_ThreadData(string ActionType, string ActivityThreadID, string ActivityThreadTagTypeID, string ActivityThreadTagValue)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"exec glivebooks.dbo.crm_insert_Activity_ThreadData @Action = '" + ActionType + @"',
                            @ActivityThreadID='" + ActivityThreadID + "', @ActivityThreadTagTypeID='" + ActivityThreadTagTypeID + @"',
                            @ActivityThreadTagValue='" + ActivityThreadTagValue + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_get_ActivityThreadTag_optionList(string EntityFeedChannelID, string ApplicationID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"exec glivebooks.dbo.crm_get_ActivityThreadTag_optionList @EntityFeedChannelID='" + EntityFeedChannelID + @"',
                                @ApplicationID='" + ApplicationID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult crm_get_ActivityThreadTagType(string EntityFeedChannelID, string ApplicationID, string ActivitySubTypeID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"exec glivebooks.dbo.crm_get_ActivityThreadTagType @EntityFeedChannelID='" + EntityFeedChannelID + @"',
                                @ApplicationID='" + ApplicationID + "',@ActivitySubTypeID='" + ActivitySubTypeID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_get_lead_activity_project(string Level, string Fromdate, string Todate, string EntityFeedChannelID, string loginFeedChannelID, string AssociateFeedChannelID,
            string LeadFeedChannelID, string LeadTagValue, string ActivityTypeID, string ActivitySubTypeID, string ActivityStatusID, string ActivityThreadSchedulingStatusID,
            string Leadstage, string LeadStatus, string CityID, string LocalityID, string PageID, string PageSize, string AgencyFeedChannelID = "0", string AgencyContactFeedChannelID = "0")
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"exec glivebooks.dbo.crm_get_lead_activity_project @Level  = '" + Level + "',@Fromdate ='" + Fromdate + @"',
                        @Todate ='" + Todate + "',@EntityFeedChannelID ='" + EntityFeedChannelID + "',@loginFeedChannelID='" + loginFeedChannelID + @"' ,
                        @AssociateFeedChannelID ='" + AssociateFeedChannelID + "',@LeadFeedChannelID ='" + LeadFeedChannelID + "',@LeadTagValue  ='" + LeadTagValue + @"',
                        @ActivityTypeID ='" + ActivityTypeID + "', @ActivitySubTypeID ='" + ActivitySubTypeID + "',@ActivityStatusID ='" + ActivityStatusID + @"',
                        @ActivityThreadSchedulingStatusID ='" + ActivityThreadSchedulingStatusID + "',@Leadstage ='" + Leadstage + "',@LeadStatus ='" + LeadStatus + @"',
                        @CityID  ='" + CityID + "',@LocalityID  = '" + LocalityID + "',@PageID='" + PageID + "',@PageSize='" + PageSize + @"',
                        @AgencyFeedChannelID='" + AgencyFeedChannelID + "',@AgencyContactFeedChannelID='" + AgencyContactFeedChannelID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_Dealstatus()
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_showdealstatus");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ConfigurationFiltername(string projectid)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.ConfigureFilter @project_id='" + projectid + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult UnitFiltername(string projectid)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.UnitFilter @projectid='" + projectid + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult buildingFiltername(string projectid)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.BuildingName @projectid='" + projectid + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult crm_get_activity_status(string AutoID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_get_activity_status @AutoID='" + AutoID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult crm_get_ActivityThreadSchedulingStatus(string AutoID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_get_ActivityThreadSchedulingStatus @AutoID='" + AutoID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult crm_get_activity_type(string AutoID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_get_activity_type @AutoID='" + AutoID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult crm_get_activity_Sub_Type(string AutoID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_get_activity_Sub_Type @AutoID='" + AutoID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult crm_get_activity_Channel(string AutoID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_show_Activity_Channel");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult bind_workflowTypeID()
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.bind_workflowTypeID");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        //public ActionResult Re_insert_salesbooking(string ProjectID,string EntityFeedChannelID,string BuyerFeedChannelID,string LeadThreadID,string BookingDateTime,
        //    string Pre_sales_associate_FeedChannelID,string Sales_associate_FeedChannelID,string Post_Sales_Associate_FeedChannelID,string AgencyFeedChannelID,
        //    string SalesChannelID,string QuoteID,string InventoryID,string ProjectConfigID,string HousingUnitConfigID,string Building,string Wing,string Floorno,
        //    string UnitCode,string GeneratedUnitNO,string Entrydirection,string Directiontext,string Viewtext,string ShiftedBookedID,string CommissiontypeID,
        //    string Sourcetype,string SourceText,string Mediaid,string Status,string BuildingID,string WingID,string BookingID)
        //{
        //    UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
        //    DataTable dt = con.GetRecordWithDataTable(@"declare @BookingID  varchar(100)='"+ BookingID + @"';exec glivebooks.dbo.Re_insert_salesbooking 
        //                    @ProjectID='" + ProjectID + "',@EntityFeedChannelID='"+ EntityFeedChannelID + "' ,@BuyerFeedChannelID='"+ BuyerFeedChannelID + @"',
        //                    @LeadThreadID='"+ LeadThreadID + "',@BookingDateTime='"+ BookingDateTime + "',@Pre_sales_associate_FeedChannelID ='"+ Pre_sales_associate_FeedChannelID + @"',
        //                    @Sales_associate_FeedChannelID='"+ Sales_associate_FeedChannelID + "',@Post_Sales_Associate_FeedChannelID  ='"+ Post_Sales_Associate_FeedChannelID + @"',
        //                 @AgencyFeedChannelID  = '"+ AgencyFeedChannelID + "', @SalesChannelID  = '"+ SalesChannelID + "',@QuoteID='"+ QuoteID + @"',
        //                    @InventoryID ='"+ InventoryID + "',@ProjectConfigID  ='"+ ProjectConfigID + "', @HousingUnitConfigID ='"+ HousingUnitConfigID + @"',
        //                 @Building ='"+ Building + "',@Wing ='"+ Wing + "',@Floorno ='"+ Floorno + "',@UnitCode ='"+ UnitCode + "',@GeneratedUnitNO='"+ GeneratedUnitNO + @"' ,
        //                    @Entrydirection ='"+ Entrydirection + "',@Directiontext ='"+ Directiontext + "',@Viewtext  ='"+ Viewtext + "',@ShiftedBookedID='"+ ShiftedBookedID + @"',
        //                    @CommissiontypeID='"+ CommissiontypeID + "',@Sourcetype ='"+ Sourcetype + "',@SourceText ='"+ SourceText + "',@Mediaid ='"+ Mediaid + @"',
        //                    @Status  = '"+ Status + @"',@BuildingID='"+ BuildingID + "',@WingID='"+ WingID + @"',@BookingID  = @BookingID output;
        //                    select @BookingID as BookingID");
        //    var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
        //    actionResult.result.Add(jsondata);

        //    var result = new { ActionResult = actionResult };
        //    return Json(result, JsonRequestBehavior.AllowGet);
        //}

        public ActionResult Re_insert_salesbooking(string BookingID, string QuoteID, string BookingDateTime, string BuildingID, string Building, string WingID, string Wing, string Floorno,
            string UnitCode, string GeneratedUnitNo, string Entrydirection, string Directiontext, string Viewtext, string leadThreadID, string ProjectConfigID, string InventoryID,
            string Currency, string BasicValue, string LandValue, string UnitValue, string DevelopmentAndOtherCharges, string GovernmentTaxes, string AllInclusiveValue,
            string DocumentValue, string DeveloperCommissionValue, string AgencyCommissionValue, string Sales_associate_FeedChannelID, string DeveloperFeedChannelID,
            string AgencyFeedChannelID, string AgencyContactFeedChannelID, string Pre_sales_associate_FeedChannelID, string Post_Sales_Associate_FeedChannelID, string ShiftedBookedID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataSet ds = con.GetRecordWithDataset(@"declare @BookingID  varchar(100)='" + BookingID + "';exec glivebooks.dbo.Re_insert_salesbooking @QuoteID='" + QuoteID + @"',
                @BookingDateTime='" + BookingDateTime + "',@BuildingID='" + BuildingID + "',@Building ='" + Building + "',@WingID='" + WingID + "',@Wing ='" + Wing + @"',
                @Floorno ='" + Floorno + "', @UnitCode = '" + UnitCode + "',@GeneratedUnitNo = '" + GeneratedUnitNo + "', @Entrydirection = '" + Entrydirection + @"', 
                @Directiontext = '" + Directiontext + "', @Viewtext = '" + Viewtext + "',@leadThreadID = '" + leadThreadID + "', @ProjectConfigID = '" + ProjectConfigID + @"',
                @InventoryID = '" + InventoryID + "', @Currency = '" + Currency + "',@BasicValue = '" + BasicValue + "',@LandValue = '" + LandValue + @"',
                @UnitValue = '" + UnitValue + "', @DevelopmentAndOtherCharges = '" + DevelopmentAndOtherCharges + @"',
                @GovernmentTaxes = '" + GovernmentTaxes + "', @AllInclusiveValue = '" + AllInclusiveValue + "',@DocumentValue = '" + DocumentValue + @"', 
                @DeveloperCommissionValue = '" + DeveloperCommissionValue + "', @AgencyCommissionValue = '" + AgencyCommissionValue + @"',
                @Sales_associate_FeedChannelID = '" + Sales_associate_FeedChannelID + "', @DeveloperFeedChannelID = '" + DeveloperFeedChannelID + "',@AgencyFeedChannelID = '" + AgencyFeedChannelID + @"',
                @AgencyContactFeedChannelID = '" + AgencyContactFeedChannelID + "', @Pre_sales_associate_FeedChannelID = '" + Pre_sales_associate_FeedChannelID + @"',
                @Post_Sales_Associate_FeedChannelID = '" + Post_Sales_Associate_FeedChannelID + "', @ShiftedBookedID = '" + ShiftedBookedID + "', @BookingID = @BookingID output; select @BookingID as BookingID");

            DataTable dt = new DataTable();
            if (ds.Tables.Count > 0)
            {
                dt = ds.Tables[ds.Tables.Count - 1];
            }
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);

        }
        public ActionResult re_Delete_SalesBooking(string BookingID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"exec glivebooks.dbo.re_Delete_SalesBooking @BookingId='" + BookingID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult OH_show_availability(string project_id, string BuildingID, string WingID, string FloorNo, string UnitCode, string Project_Config_Id
            , string RERAID, string UnitStatusID, string ViewText, string Generated_Unit_Name, string InventoryID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();

            DataSet ds = con.GetRecordWithDataset(@"exec oxyzen_homes.dbo.[OH_show_availability] @project_id ='" + project_id + "',@BuildingID  = '" + BuildingID + @"',
                        @WingID  ='" + WingID + "',@FloorNo  = '" + FloorNo + "', @UnitCode = '" + UnitCode + "',@Project_Config_Id  ='" + Project_Config_Id + @"',
                        @RERAID ='" + RERAID + "',@UnitStatusID  = '" + UnitStatusID + "',@ViewText ='" + ViewText + "',@Generated_Unit_Name='" + Generated_Unit_Name + @"',
                        @InventoryID='" + InventoryID + "'");
            var jsondata = JsonHelper.ConvertDataSetToJsonString(ds);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult re_get_Sales_bookings(string LoginFeedChannelID, string EntityFeedChannelID, string AssociateFeedChannelID, string LeadTagValue,
            string LeadFeedChannelID, string LeadThreadID, string LeadStatusID, string date, string date1, string BookingStatusID, string GeneratedUnitNumber,
            string BuildingID, string Wing, string Floor, string UnitCode, string ProjectConfigID, string HousingUnitConfigID, string City_ID, string LocalityID,
            string PageID, string PageSize, string AgencyFeedChannelID = "0", string AgencyContactFeedChannelID = "0", string SalesBookingID = "", string LoanStatusID = "0",
            string RegistrationStatusID = "0", string DeveloperFeedChannelID = "0", string SearchString = "",string PayrollTeamID="0")
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();

            if (date != null && date != "null" && date != "" && date != "undefined")
            {
                var cd = DateTime.Parse(date);
                date = cd.ToString("yyyy-MM-dd");
            }
            if (date1 != null && date1 != "null" && date1 != "" && date1 != "undefined")
            {
                var pd = DateTime.Parse(date1);
                date1 = pd.ToString("yyyy-MM-dd");
            }
            DataSet dt = con.GetRecordWithDataset(@"exec glivebooks.dbo.re_get_Sales_bookings 
                            @LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@AssociateFeedChannelID='" + AssociateFeedChannelID + @"',
                            @LeadTagValue ='" + LeadTagValue + "',@LeadFeedChannelID  ='" + LeadFeedChannelID + "',@LeadThreadID ='" + LeadThreadID + "',@SalesBookingID='" + SalesBookingID + @"',
                            @LeadStatusID ='" + LeadStatusID + "',@date ='" + date + "',@date1 ='" + date1 + "',@BookingStatusID ='" + BookingStatusID + @"',
                            @GeneratedUnitNumber  = '" + GeneratedUnitNumber + "',@BuildingID ='" + BuildingID + "',@Wing  = '" + Wing + "',@Floor ='" + Floor + @"',
                            @UnitCode ='" + UnitCode + "',@ProjectConfigID  = '" + ProjectConfigID + "',@HousingUnitConfigID  = '" + HousingUnitConfigID + @"',
                            @City_ID  ='" + City_ID + "',@LocalityID  = '" + LocalityID + "',@PageID  = '" + PageID + "',@PageSize='" + PageSize + @"',
                            @AgencyFeedChannelID='" + AgencyFeedChannelID + "',@AgencyContactFeedChannelID='" + AgencyContactFeedChannelID + "',@LoanStatusID='" + LoanStatusID + @"',
                            @RegistrationStatusID='" + RegistrationStatusID + "',@DeveloperFeedChannelID='" + DeveloperFeedChannelID + "',@SearchString='" + SearchString + @"',
                            @PayrollTeamID='" + PayrollTeamID + "'");

            var jsondata = JsonHelper.ConvertDataSetToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult re_get_sales_booking_Values(string QuoteID, string InventoryID, string ProjectConfigID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"exec glivebooks.dbo.re_get_sales_booking_Values @QuoteID='" + QuoteID + "',@InventoryID='" + InventoryID + "',@ProjectConfigID='" + ProjectConfigID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetFormattedAmount(string Value)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("select format(cast('" + Value + "' as decimal(18,2)),'N0','en-IN') as Amount");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        public ActionResult re_insert_demand_details(string ActionType, string BookingID, string PaymentStageID, string ScheduleStageIDs, string DemandIssuedate,
                string txtCurrency, string PreviousBalacne, string Interest, string DemandID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataSet dt = con.GetRecordWithDataset(@"declare @DemandID varchar(100)='" + DemandID + @"';exec glivebooks.dbo.re_insert_demand_details @Action = '" + ActionType + @"',
                            @BookingID='" + BookingID + "',@PaymentStageID='" + PaymentStageID + "',@ScheduleStageIDs='" + ScheduleStageIDs + @"',
                            @DemandIssuedate  = '" + DemandIssuedate + "' ,@PreviousBalacne = '" + PreviousBalacne + @"',
                            @Interest = '" + Interest + @"',@DemandID =@DemandID output;select @DemandID as DemandID");
            var jsondata = JsonHelper.ConvertDataSetToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);

        }
        public ActionResult crm_get_sales_team_pnl(string ActionType, string LoginFeedChannelID, string EntityFeedChannelID, string AssociateFeedChannelID, string FromYearMonth,
                string ToYearMonth, string PayrollTeamID, string WorkteamID, string CommissionFeedChannelID, string CommissionFeedChannelAddressID, string PivotOption, string PageID, string PageSize)
        {
            if (FromYearMonth != null && FromYearMonth != "null" && FromYearMonth != "" && FromYearMonth != "undefined")
            {
                var cd = DateTime.Parse(FromYearMonth);
                FromYearMonth = cd.ToString("yyyy-MM-dd");
            }
            if (ToYearMonth != null && ToYearMonth != "null" && ToYearMonth != "" && ToYearMonth != "undefined")
            {
                var pd = DateTime.Parse(ToYearMonth);
                ToYearMonth = pd.ToString("yyyy-MM-dd");
            }
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataSet dt = con.GetRecordWithDataset(@"exec glivebooks.dbo.crm_get_sales_team_pnl @Action = '" + ActionType + @"',
                            @LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@AssociateFeedChannelID='" + AssociateFeedChannelID + @"',
                            @FromYearMonth='" + FromYearMonth + "',@ToYearMonth='" + ToYearMonth + "',@PayrollTeamID='" + PayrollTeamID + "',@WorkteamID='" + WorkteamID + @"',
                            @CommissionFeedChannelID='" + CommissionFeedChannelID + "',@CommissionFeedChannelAddressID='" + CommissionFeedChannelAddressID + @"',
                            @PivotOption='" + PivotOption + "',@PageID='" + PageID + "', @PageSize = '" + PageSize + "'");
            var jsondata = JsonHelper.ConvertDataSetToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);

        }
        public ActionResult crm_insert_sales_commisison_employee_month_bill(string EntityFeedChannelID, string PayrollTeamID,string ExecutiveFeedChannelID, string FromYearMonth,
                string ToYearMonth, string PostAllCommissionLedgers)
        {
            if (FromYearMonth != null && FromYearMonth != "null" && FromYearMonth != "" && FromYearMonth != "undefined")
            {
                var cd = DateTime.Parse(FromYearMonth);
                FromYearMonth = cd.ToString("yyyy-MM-dd");
            }
            if (ToYearMonth != null && ToYearMonth != "null" && ToYearMonth != "" && ToYearMonth != "undefined")
            {
                var pd = DateTime.Parse(ToYearMonth);
                ToYearMonth = pd.ToString("yyyy-MM-dd");
            }
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataSet dt = con.GetRecordWithDataset(@"exec glivebooks.dbo.crm_insert_sales_commisison_employee_month_bill @EntityFeedChannelID = '" + EntityFeedChannelID + @"',
                            @PayrollTeamID='" + PayrollTeamID + "',@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID + "',@FromYearMonth='" + FromYearMonth + @"',
                            @ToYearMonth='" + ToYearMonth + "',@PostAllCommissionLedgers='" + PostAllCommissionLedgers + "'");
            var jsondata = JsonHelper.ConvertDataSetToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);

        }
        public ActionResult crm_get_sales_team_balances(string ActionType, string LoginFeedChannelID, string EntityFeedChannelID, string AssociateFeedChannelID, string FromYearMonth,
                string ToYearMonth, string PayrollTeamID, string WorkteamID, string CommissionFeedChannelID, string CommissionFeedChannelAddressID, string PivotOption, string PageID, string PageSize)
        {
            if (FromYearMonth != null && FromYearMonth != "null" && FromYearMonth != "" && FromYearMonth != "undefined")
            {
                var cd = DateTime.Parse(FromYearMonth);
                FromYearMonth = cd.ToString("yyyy-MM-dd");
            }
            if (ToYearMonth != null && ToYearMonth != "null" && ToYearMonth != "" && ToYearMonth != "undefined")
            {
                var pd = DateTime.Parse(ToYearMonth);
                ToYearMonth = pd.ToString("yyyy-MM-dd");
            }
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataSet dt = con.GetRecordWithDataset(@"exec glivebooks.dbo.crm_get_sales_team_balances @Action = '" + ActionType + @"',
                            @LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@AssociateFeedChannelID='" + AssociateFeedChannelID + @"',
                            @FromYearMonth='" + FromYearMonth + "',@ToYearMonth='" + ToYearMonth + "',@PayrollTeamID='" + PayrollTeamID + "',@WorkteamID='" + WorkteamID + @"',
                            @CommissionFeedChannelID='" + CommissionFeedChannelID + "',@CommissionFeedChannelAddressID='" + CommissionFeedChannelAddressID + @"',
                            @PageID='" + PageID + "', @PageSize = '" + PageSize + "'");
            var jsondata = JsonHelper.ConvertDataSetToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);

        }
        public ActionResult crm_get_sales_gross_revenue(string ActionType, string LoginFeedChannelID, string EntityFeedChannelID, string AssociateFeedChannelID, string FromYearMonth,
                string ToYearMonth, string PayrollTeamID, string WorkteamID,string SalesBillID, string CommissionFeedChannelID, string CommissionFeedChannelAddressID,
                string PivotOption, string PageID, string PageSize)
        {
            if (FromYearMonth != null && FromYearMonth != "null" && FromYearMonth != "" && FromYearMonth != "undefined")
            {
                var cd = DateTime.Parse(FromYearMonth);
                FromYearMonth = cd.ToString("yyyy-MM-dd");
            }
            if (ToYearMonth != null && ToYearMonth != "null" && ToYearMonth != "" && ToYearMonth != "undefined")
            {
                var pd = DateTime.Parse(ToYearMonth);
                ToYearMonth = pd.ToString("yyyy-MM-dd");
            }
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataSet dt = con.GetRecordWithDataset(@"exec glivebooks.dbo.crm_get_sales_gross_revenue @Action = '" + ActionType + @"',
                            @LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@AssociateFeedChannelID='" + AssociateFeedChannelID + @"',
                            @FromYearMonth='" + FromYearMonth + "',@ToYearMonth='" + ToYearMonth + "',@PayrollTeamID='" + PayrollTeamID + "',@WorkteamID='" + WorkteamID + @"',
                            @SalesBillID='"+ SalesBillID + "',@CommissionFeedChannelID='" + CommissionFeedChannelID + "',@CommissionFeedChannelAddressID='" + CommissionFeedChannelAddressID + @"',
                            @PivotOption='" + PivotOption + "',@PageID='" + PageID + "', @PageSize = '" + PageSize + "'");
            var jsondata = JsonHelper.ConvertDataSetToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);

        }
        public ActionResult crm_get_sales_commission_payments(string ActionType, string LoginFeedChannelID, string EntityFeedChannelID, string AssociateFeedChannelID, string FromYearMonth,
                string ToYearMonth, string PayrollTeamID, string PaymentToFeedChannelID, string PaymentToContactFeedChannelID, string PageID, string PageSize)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataSet dt = con.GetRecordWithDataset(@"exec glivebooks.dbo.crm_get_sales_commission_payments @Action = '" + ActionType + @"',
                            @LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@AssociateFeedChannelID='" + AssociateFeedChannelID + @"',
                            @FromYearMonth='" + FromYearMonth + "',@ToYearMonth='" + ToYearMonth + "',@PayrollTeamID='" + PayrollTeamID + @"',
                            @PaymentToFeedChannelID='" + PaymentToFeedChannelID + "',@PaymentToContactFeedChannelID='" + PaymentToContactFeedChannelID + @"',
                            @PageID='" + PageID + "', @PageSize = '" + PageSize + "'");
            var jsondata = JsonHelper.ConvertDataSetToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);

        }
        public ActionResult crm_get_Lead_messages(string LoginFeedChannelID, string EntityFeedChannelID, string AssociateFeedChannelID, string searchText,
                string Leadtagvalue, string date, string date1, string associateID, string projecttypeID, string CampaignId,string Mediaid,string Source,
                string city_id, string LocalityID, string StatusID, string StageID, string AgencyFeedChannelID, string AgencyContactFeedChannelID, string PipelineThreshold1, string PipelineThreshold2,string PageID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataSet dt = con.GetRecordWithDataset(@"exec glivebooks.dbo.crm_get_Lead_messages @LoginFeedChannelID = '" + LoginFeedChannelID + @"',
                            @EntityFeedChannelID='" + EntityFeedChannelID + "',@AssociateFeedChannelID='" + AssociateFeedChannelID + @"',
                            @searchText='" + searchText + "',@Leadtagvalue='" + Leadtagvalue + "',@date='" + date + "',@date1='" + date1 + @"',
                            @associateID='" + associateID + "',@projecttypeID='" + projecttypeID + "',@CampaignId='" + CampaignId + @"',
                            @Mediaid='" + Mediaid + "', @Source = '" + Source + "',@city_id='" + city_id + "', @LocalityID = '" + LocalityID + @"',
                            @StatusID='" + StatusID + "', @StageID = '" + StageID + "',@AgencyFeedChannelID='" + AgencyFeedChannelID + @"',
                            @AgencyContactFeedChannelID = '" + AgencyContactFeedChannelID + "',@PipelineThreshold1 = '" + PipelineThreshold1 + "',@PipelineThreshold2 = '" + PipelineThreshold2 + @"',
                            @PageID='"+ PageID + "'");
            var jsondata = JsonHelper.ConvertDataSetToJsonString(dt);
            actionResult.result.Add(jsondata);
            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);

        }
     
        public ActionResult crm_get_Lead_messages_project(string searchtext, string Leadtagvalue, string date, string date1, string associateID, string projecttypeID, string LocalityID, string CampaignId, string Mediaid, string Source, string city_id,
               string StatusID, string StageID, string LoginFeedChannelID, string EntityFeedChannelID, string AssociateFeedChannelID, string PipelineThreshold1, string PipelineThreshold2, string AgencyFeedChannelID, string AgencyContactFeedChannelID,
              string PageID, string PageSize,string LeadFeedchannelID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            Feed_Channel_List Feed_Channel_List = new Feed_Channel_List();
            List<Feed_Channel_List> _Feed_Channel_List = new List<Feed_Channel_List>();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_get_Lead_messages_project @searchText='"+ searchtext + "',@Leadtagvalue='" + Leadtagvalue + "',@date='" + date + @"',
                @date1='" + date1 + "',@LeadFeedchannelID='" + LeadFeedchannelID + "',@projecttypeID='" + projecttypeID + "',@LocalityID='" + LocalityID + "',@CampaignId='" + CampaignId + @"',
                @Mediaid = '" + Mediaid + "', @Source = '" + Source + "', @city_id = '" + city_id + "', @StatusID = '" + StatusID + "', @StageID = '" + StageID + @"',
                @LoginFeedChannelID = '" + LoginFeedChannelID + "', @EntityFeedChannelID = '" + EntityFeedChannelID + @"',
                @AssociateFeedChannelID = '" + AssociateFeedChannelID + "',@PipelineThreshold1 = '" + PipelineThreshold1 + "', @PipelineThreshold2 = '" + PipelineThreshold2 +@"',
                @AgencyFeedChannelID = '"+AgencyFeedChannelID+"', @AgencyContactFeedChannelID = '"+AgencyContactFeedChannelID+@"',
                @PageID = '"+PageID+"', @PageSize = '"+PageSize+"'");

                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        _Feed_Channel_List.Add(new Feed_Channel_List()
                        {
                            FeedChannel_ID = dt.Rows[i]["PageFeedChannelID"].ToString(),
                            FilterOnFeedChannelID = dt.Rows[i]["LeadFeedChannelID"].ToString(),
                            AgentFeedChannelID = dt.Rows[i]["AgentFeedChannelID"].ToString(),
                            FeedChannelParticiapntTypeID = dt.Rows[i]["FeedChannelParticiapntTypeID"].ToString(),
                            FeedChannelParticipantGroupID = "",
                            FeedChannelLogo = dt.Rows[i]["Pic"].ToString(),
                            FeedChannelBanner = dt.Rows[i]["FeedChannelBanner"].ToString(),
                            FeedChannelTitle = dt.Rows[i]["Title"].ToString(),
                            FeedChannelStatusID = "",
                            WorkTeamID = dt.Rows[i]["WorkteamID"].ToString(),
                            FeedChannelParticipantTypeDescription = dt.Rows[i]["FeedChannelParticipantTypeDescription"].ToString(),
                            LastSeenName = dt.Rows[i]["LastSeenName"].ToString(),
                            UnreadFeedCount = int.Parse(dt.Rows[i]["UnreadFeedCount"].ToString()),
                            Seen = int.Parse(dt.Rows[i]["Seen"].ToString()),
                            ShowTick = int.Parse(dt.Rows[i]["ShowTick"].ToString()),
                            IsBlocked = int.Parse(dt.Rows[i]["IsBlocked"].ToString()),
                            LastSeen = dt.Rows[i]["LastSeen"].ToString(),
                            FeedText = dt.Rows[i]["FeedText"].ToString(),
                            FeedID = dt.Rows[i]["MaxFeedID"].ToString(),
                            CRMActivityChannelID = dt.Rows[i]["CRMActivityChannelID"].ToString(),
                            AgentMode = "true",
                            DisappearingMessages = "",
                            PageNo = PageID,
                        });
                    }
                }
            

            Feed_Channel_List._Feed_Channel_List = _Feed_Channel_List;

            var jsonResult = Json(Feed_Channel_List, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;

        }

        public ActionResult OH_Get_Lead_App_Project(string ProjectID,string AssociateFeedchannelID,string ActionType,string AppAccountID,string AppListingID,
            string AppProjectID,string AppProjectName,string AppProjectCity,string AppProjectLocality,string AssociateEmailID,string ToDateTime,
            string EntityFeedChannelID,string PageFeedChannelID,string MessageToFeedChannelID,string CRMActivityChannelID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataSet dt = con.GetRecordWithDataset(@"declare @ProjectID int='"+ ProjectID + "',@AssociateFeedchannelID int='"+ AssociateFeedchannelID + @"';
                            exec oxyzen_homes.dbo.OH_Get_Lead_App_Project @Action = '" + ActionType + "',@AppAccountID = '"+ AppAccountID + @"',
	                        @AppListingID='"+ AppListingID + "',@AppProjectID='"+ AppProjectID + "',@AppProjectName='"+ AppProjectName + @"',
                            @AppProjectCity='"+ AppProjectCity + "',@AppProjectLocality='"+ AppProjectLocality + "',@AssociateEmailID='"+ AssociateEmailID + @"',
	                        @ToDateTime='"+ ToDateTime + "',@EntityFeedChannelID='"+ EntityFeedChannelID + "',@PageFeedChannelID='"+ PageFeedChannelID + @"',
                            @MessageToFeedChannelID= '"+ MessageToFeedChannelID + "',@CRMActivityChannelID= '"+ CRMActivityChannelID + @"',
	                        @ProjectID= @ProjectID output,@AssociateFeedchannelID=@AssociateFeedchannelID output;
                            Select @ProjectID as ProjectID,@AssociateFeedchannelID as AssociateFeedchannelID");
            var jsondata = JsonHelper.ConvertDataSetToJsonString(dt);
            actionResult.result.Add(jsondata);
            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_insert_sales_team_expenses(string ActionType, string EntityFeedChannelID, string CompanyPayrollTeamID, string WorkteamiD, string WorkTeamConfigID,
                string MediaID, string ExecutiveFeedChannelID, string ExpenseDateTime, string ExpenseAccountHead, string Currency, string Expenses,
                string Description, string SalesTeamExpenseTransactionID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            if (ExpenseDateTime != "" && ExpenseDateTime != "undefined" && ExpenseDateTime != null)
            {
                var dd = DateTime.Parse(ExpenseDateTime);
                ExpenseDateTime = dd.ToString("yyyy-MM-dd");
            }
            DataSet dt = con.GetRecordWithDataset(@"exec glivebooks.dbo.crm_insert_sales_team_expenses @Action = '" + ActionType + @"',
                            @EntityFeedChannelID='" + EntityFeedChannelID + "',@CompanyPayrollTeamID='" + CompanyPayrollTeamID + "',@WorkteamiD='" + WorkteamiD + @"',
                            @WorkTeamConfigID='" + WorkTeamConfigID + "',@MediaID='" + MediaID + "',@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID + @"',
                            @ExpenseDateTime='" + ExpenseDateTime + "',@ExpenseAccountHead='" + ExpenseAccountHead + @"',
                            @Currency='" + Currency + "', @Expenses  = '" + Expenses + "' ,@Description='" + Description + @"',
                            @SalesTeamExpenseTransactionID='" + SalesTeamExpenseTransactionID + "'");
            var jsondata = JsonHelper.ConvertDataSetToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);

        }

        public DataTable ode_insert_application_getKey(string ActionType, string EntityFeedChannelID, string ApplicationID)
        {
            DataTable dt = con.GetRecordWithDataTable(@"exec ode.dbo.ode_insert_application @Action='" + ActionType + "',@EntityFeedChannelID='" + EntityFeedChannelID + @"',
                                                        @ApplicationID='" + ApplicationID + "'");
            return dt;
        }

        public string GrpvPaymentGateway(string EntityFeedChannelID)
        {
            //  dynamic stringobj = JsonConvert.DeserializeObject(obj);
            //   stringobj.paymode = "payout";
            var xs = 1;
            if (xs == 1)
            {
                string clientid = "";
                string secretkey = "";
                string token = "";
                DataTable dt = ode_insert_application_getKey("get application key", EntityFeedChannelID, "11");
                if (dt.Rows.Count > 0)
                {
                    clientid = dt.Rows[0]["APIKey"].ToString();
                    secretkey = dt.Rows[0]["Secret"].ToString();
                }
                var PaymentApiurl = "https://payout-gamma.cashfree.com/payout/v1/authorize";


                //request to get the access token
                //clientid = Convert.ToBase64String(Encoding.UTF8.GetBytes(string.Format("{0}", clientid)));
                //secretkey = Convert.ToBase64String(Encoding.UTF8.GetBytes(string.Format("{0}", secretkey)));
                var encode_clientid_clientsecret = Convert.ToBase64String(Encoding.UTF8.GetBytes(string.Format("{0}:{1}", clientid, secretkey)));
                HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create(PaymentApiurl);
                webRequest.Method = "POST";
                webRequest.ContentType = "application/x-www-form-urlencoded";
                webRequest.Accept = "application/json";
                //webRequest.Headers.Add("Authorization: Basic " + encode_clientid_clientsecret);
                webRequest.Headers.Add("X-Client-Secret", secretkey);
                webRequest.Headers.Add("X-Client-Id", clientid);
                //webRequest.Headers.Add("Authorization: Basic " + encode_clientid_clientsecret);
                var request = ("grant_type=client_credentials");
                byte[] req_bytes = Encoding.ASCII.GetBytes(request);
                webRequest.ContentLength = req_bytes.Length;
                Stream strm = webRequest.GetRequestStream();
                strm.Write(req_bytes, 0, req_bytes.Length);
                strm.Close();
                HttpWebResponse resp = (HttpWebResponse)webRequest.GetResponse();
                
                try
                {

                    string json = "";
                    using (Stream respStr = resp.GetResponseStream())
                    {
                        using (StreamReader rdr = new StreamReader(respStr, Encoding.UTF8))
                        {
                            //should get back a string i can then turn to json and parse for accesstoken
                            json = rdr.ReadToEnd();
                            dynamic stringobj = JsonConvert.DeserializeObject(json);
                            //dynamic data = JObject.Parse(json);

                            token = stringobj.data.token;

                            //token = json;
                            rdr.Close();
                        }
                    }

                    return token;

                }
                catch (Exception ex)
                {
                    return ex.Message;
                }



            }
            else
            {
                return "1";
            }


        }

        public string GetBeneficiaryID(string FeedChannelID)
        {
            string Response = "";
            try
            {
                var UserEntityFeedChannelID = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(OxyzenUserEntityFeedChannelID));
                string Token = GrpvPaymentGateway(UserEntityFeedChannelID);
                string AccountNumber = "";
                string IFSC = "";
                DataTable dt = GetBankAccountOverFeedChannelID(FeedChannelID,"1");
                if (dt.Rows.Count > 0)
                {

                    AccountNumber = dt.Rows[0]["account_no"].ToString();
                    IFSC = dt.Rows[0]["ifsc_code"].ToString();
                }
                string PaymentApiurl = "https://payout-gamma.cashfree.com/payout/v1/getBeneId?bankAccount=" + AccountNumber + "&ifsc=" + IFSC;
                WriteToFile("Beneficiary Token:" + Token);
                WriteToFile("Beneficiary PaymentApiurl:" + PaymentApiurl);
                HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create(PaymentApiurl);
                webRequest.Method = "GET";
                webRequest.ContentType = "application/x-www-form-urlencoded";
                webRequest.Accept = "application/json";
                webRequest.Headers.Add("Authorization", "Bearer " + Token);
                //webRequest.Headers.Add("Authorization: Basic " + token);

                //var serializer = new JavaScriptSerializer();
                //var json = serializer.Serialize(payload);
                //Byte[] byteArray = Encoding.UTF8.GetBytes(json);
                //WriteToFile("Beneficiary Account Json:" + json);
                //webRequest.ContentLength = byteArray.Length;

                HttpWebResponse resp = (HttpWebResponse)webRequest.GetResponse();


                string json = "";
                using (Stream respStr = resp.GetResponseStream())
                {
                    using (StreamReader rdr = new StreamReader(respStr, Encoding.UTF8))
                    {
                        //should get back a string i can then turn to json and parse for accesstoken
                        json = rdr.ReadToEnd();
                        
                        dynamic stringobj = JsonConvert.DeserializeObject(json);
                        //dynamic data = JObject.Parse(json);

                        if (stringobj.status == "SUCCESS")
                        {
                            Response = stringobj.data.beneId;
                        }
                        else
                        {
                            Response = "0";
                        }

                        WriteToFile("Beneficiary Account Response:" + Response);

                        //token = json;
                        rdr.Close();
                    }
                }

                return Response;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }

        }

        public string CreateBeneficiary(string token, string beneId, string name, string email,
            string phone, string bankAccount, string ifsc, string address1, string city, string state, string pincode)
        {
            string Response = "";
            try
            {
                string PaymentApiurl = "https://payout-gamma.cashfree.com/payout/v1/addBeneficiary";
                HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create(PaymentApiurl);
                webRequest.Method = "POST";
                webRequest.ContentType = "application/x-www-form-urlencoded";
                webRequest.Accept = "application/json";
                webRequest.Headers.Add("Authorization", "Bearer " + token);
                //webRequest.Headers.Add("Authorization: Basic " + token);

                var payload = new
                {
                    beneId = beneId,
                    name = name,
                    email = email,
                    phone = phone,
                    bankAccount = bankAccount,
                    ifsc = ifsc,
                    address1 = address1,
                    city = city,
                    state = state,
                    pincode = pincode
                };
                var serializer = new JavaScriptSerializer();
                var json = serializer.Serialize(payload);
                Byte[] byteArray = Encoding.UTF8.GetBytes(json);
                WriteToFile("Beneficiary Account Json:" + json);
                webRequest.ContentLength = byteArray.Length;
                using (Stream dataStream = webRequest.GetRequestStream())
                {
                    dataStream.Write(byteArray, 0, byteArray.Length);
                    using (WebResponse tResponse = webRequest.GetResponse())
                    {
                        using (Stream dataStreamResponse = tResponse.GetResponseStream())
                        {
                            if (dataStreamResponse != null) using (StreamReader tReader = new StreamReader(dataStreamResponse))
                                {
                                    String sResponseFromServer = tReader.ReadToEnd();
                                    Response = sResponseFromServer;
                                    WriteToFile("Beneficiary Account Response:"+ Response);
                                }
                        }
                    }
                }
                return Response;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public ActionResult PaymentTesting(string FeedChannelID, string AccountTypeID, string PageID, string Currency, string Amount)
        {
            string FinalResult = "";
            var UserEntityFeedChannelID = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(OxyzenUserEntityFeedChannelID));
            DataTable dt = ode_insert_FeedChannel_Non_Bank_Accounts("Get", FeedChannelID, "", "0", PageID, "0", AccountTypeID, "", "",
                "", "", "0", "0", "", "0", "", "0", "", "", "", "", "");
            if (dt.Rows.Count == 0)
            {
                string Name = "";
                string Email = "";
                string Phone = "";
                string Bankaccount = "";
                string IFSC = "";
                string Address1 = "";
                string City = "";
                string State = "";
                string PinCode = "";
                
                string Token = GrpvPaymentGateway(UserEntityFeedChannelID);
                string BeneId = RandomNumber();
                List<FeedChannelAddress> _FeedChannelAddress = Get_FeedChannel_Addresses(FeedChannelID, "0");
                if (_FeedChannelAddress.Count > 0)
                {
                    Address1 = _FeedChannelAddress[0].AddressLine1;
                    City = _FeedChannelAddress[0].city;
                    State = _FeedChannelAddress[0].state_name;
                    PinCode = _FeedChannelAddress[0].PinCode;
                }
                LoginUser_detail _LoginUser_detail = _workplace.get_LoginUser_detail(FeedChannelID);
                if (_LoginUser_detail != null)
                {

                    Name = _LoginUser_detail.full_name;
                    Email = _LoginUser_detail.email;
                    Phone = _LoginUser_detail.mobile;
                }
                dt = GetBankAccountOverFeedChannelID(FeedChannelID,"1");
                if (dt.Rows.Count > 0)
                {
                    Name = dt.Rows[0]["accountname"].ToString();
                    Bankaccount = dt.Rows[0]["account_no"].ToString();
                    IFSC = dt.Rows[0]["ifsc_code"].ToString();


                    string bene_detail = CreateBeneficiary(Token, BeneId, Name, Email,
             Phone, Bankaccount, IFSC, Address1, City, State, PinCode);
                    dynamic stringobj = JsonConvert.DeserializeObject(bene_detail);


                    if (stringobj.status == "SUCCESS")
                    {

                        string AddressID = "0";
                        string CompanyID = "0";
                        string AccountName = Name;
                        string OpenedSince = "";
                        string OperationInstructions = "";
                        string OperationTypeID = "0";
                        string MinCount = "0";
                        string PrimaryAccount = "1";
                        string AccountStatusID = "1";
                        string ContactFeedChannelID = "0";
                        string CompanyRoleID = "0";
                        string CompanyDesignationID = "0";
                        string Cumpulsory = "0";

                        string AccountLimit = "0";
                        string LimitType = "0";
                        string ApplicantID = "";


                        //FeedChannelID = "1300";
                        //NonBankCompanyFeedChannelID = "156859";
                        //AccountTypeID = "5";
                        //AccountName = "Seema Gaddam";
                        //ApplicantID = "";
                        //Currency = "INR";
                        OpenedSince = DateTime.Now.ToString("MM/dd/yyyy hh:mm tt");

                        ode_insert_FeedChannel_Non_Bank_Accounts("Insert", FeedChannelID, ApplicantID, CompanyID,
                 PageID, AddressID, AccountTypeID, BeneId, AccountName, OpenedSince,
                 OperationInstructions, OperationTypeID, MinCount, PrimaryAccount, AccountStatusID, ContactFeedChannelID,
                 CompanyRoleID, CompanyDesignationID, Cumpulsory, Currency, AccountLimit, LimitType);
                        
                        Token = GrpvPaymentGateway(UserEntityFeedChannelID);
                        string TransferId = "GRPV" + RandomNumber();
                        string CashFreeResponse = CashFreeTransfer(BeneId, Amount, TransferId, Token);
                        FinalResult = "Json-" + CashFreeResponse;
                    }
                    else
                    {
                        FinalResult = stringobj.status + "_" + bene_detail;
                    }
                }

            }
            else
            {
                string Token = GrpvPaymentGateway(UserEntityFeedChannelID);
                string BeneId = dt.Rows[0]["account_no"].ToString();
                string TransferId = "GRPV" + RandomNumber();
                string CashFreeResponse = CashFreeTransfer(BeneId, Amount, TransferId, Token);
                FinalResult = "Else-Json-" + CashFreeResponse;
            }
            return Json(FinalResult, JsonRequestBehavior.AllowGet);
        }

        public ActionResult PayAmount(string PaymentToFeedChannelID, string AccountTypeID,string AcquirerFeedchannelID, string Currency,string Amount,
            string EntityFeedChannelID,string PaymentDateTime,string PaymentChannelID,string PaymentInstrumentTypeID,string PaymentDescription,
            string PaymentByFeedChannelID,string PaymentforDocumentTypeID,string PayrollTeamID)
        {
            string FinalResult = "";
            var UserEntityFeedChannelID = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(OxyzenUserEntityFeedChannelID));
            if (AccountTypeID==null || AccountTypeID == "")
            {
                AccountTypeID = "5";
            }
            if(PaymentChannelID=="" || PaymentChannelID == null)
            {
                PaymentChannelID = "4";
            }
            if (PaymentInstrumentTypeID == "" || PaymentInstrumentTypeID == null)
            {
                PaymentInstrumentTypeID = "3";
            }
            if (Currency == "" || Currency == null)
            {
                Currency = "INR";
            }
            if (Amount == "" || Amount == null)
            {
                FinalResult = "Invalid Amount";
            }
            if (FinalResult == "")
            {                
                DataTable dt = ode_insert_FeedChannel_Non_Bank_Accounts("Get", PaymentToFeedChannelID, "", "0", AcquirerFeedchannelID, "0", AccountTypeID, "", "",
                    "", "", "0", "0", "", "0", "", "0", "", "", "", "", "");
                
                if (dt.Rows.Count == 0)
                {
                    string Name = "";
                    string Email = "";
                    string Phone = "";
                    string Bankaccount = "";
                    string IFSC = "";
                    string Address1 = "";
                    string City = "";
                    string State = "";
                    string PinCode = "";

                    string Token = GrpvPaymentGateway(UserEntityFeedChannelID);
                    string BeneId = RandomNumber();

                    List<FeedChannelAddress> _FeedChannelAddress = Get_FeedChannel_Addresses(PaymentToFeedChannelID, "0");
                    if (_FeedChannelAddress.Count > 0)
                    {
                        Address1 = _FeedChannelAddress[0].AddressLine1;
                        City = _FeedChannelAddress[0].city;
                        State = _FeedChannelAddress[0].state_name;
                        PinCode = _FeedChannelAddress[0].PinCode;
                    }
                    LoginUser_detail _LoginUser_detail = _workplace.get_LoginUser_detail(PaymentToFeedChannelID);
                    if (_LoginUser_detail != null)
                    {

                        Name = _LoginUser_detail.full_name;
                        Email = _LoginUser_detail.email;
                        Phone = _LoginUser_detail.mobile;
                    }
                    dt = GetBankAccountOverFeedChannelID(PaymentToFeedChannelID,"1");
                    if (dt.Rows.Count > 0)
                    {
                        Name = dt.Rows[0]["accountname"].ToString();
                        Bankaccount = dt.Rows[0]["account_no"].ToString();
                        IFSC = dt.Rows[0]["ifsc_code"].ToString();

                        string BeneficiaryID = GetBeneficiaryID(PaymentToFeedChannelID);
                        bool isOk = false;
                        if (BeneficiaryID == "0")
                        {
                            string bene_detail = CreateBeneficiary(Token, BeneId, Name, Email,
                 Phone, Bankaccount, IFSC, Address1, City, State, PinCode);
                            dynamic stringobj = JsonConvert.DeserializeObject(bene_detail);
                            if(stringobj.status == "SUCCESS")
                            {
                                isOk = true;
                            }
                            else
                            {
                                isOk = false;
                            }
                        }
                        else
                        {
                            BeneId = BeneficiaryID;
                            isOk = true;
                        }
                        
                        if (isOk)
                        {

                            string AddressID = "0";
                            string CompanyID = "0";
                            string AccountName = Name;
                            string OpenedSince = "";
                            string OperationInstructions = "";
                            string OperationTypeID = "0";
                            string MinCount = "0";
                            string PrimaryAccount = "1";
                            string AccountStatusID = "1";
                            string ContactFeedChannelID = "0";
                            string CompanyRoleID = "0";
                            string CompanyDesignationID = "0";
                            string Cumpulsory = "0";

                            string AccountLimit = "0";
                            string LimitType = "0";
                            string ApplicantID = "";


                            //FeedChannelID = "1300";
                            //NonBankCompanyFeedChannelID = "156859";
                            //AccountTypeID = "5";
                            //AccountName = "Seema Gaddam";
                            //ApplicantID = "";
                            //Currency = "INR";
                            OpenedSince = DateTime.Now.ToString("MM/dd/yyyy hh:mm tt");

                            ode_insert_FeedChannel_Non_Bank_Accounts("Insert", PaymentToFeedChannelID, ApplicantID, CompanyID,
                     AcquirerFeedchannelID, AddressID, AccountTypeID, BeneId, AccountName, OpenedSince,
                     OperationInstructions, OperationTypeID, MinCount, PrimaryAccount, AccountStatusID, ContactFeedChannelID,
                     CompanyRoleID, CompanyDesignationID, Cumpulsory, Currency, AccountLimit, LimitType);

                            Token = GrpvPaymentGateway(UserEntityFeedChannelID);
                            string TransferId = "GRPV" + RandomNumber();
                            string CashFreeResponse = CashFreeTransfer(BeneId, Amount, TransferId, Token);
                            FinalResult = "Json-" + CashFreeResponse;
                            dynamic stringobj1 = JsonConvert.DeserializeObject(CashFreeResponse);
                            string PaymentStatusID = "15";
                            string InstrumentID = "";
                            if (stringobj1.subCode == "200")
                            {
                                PaymentStatusID = "10";
                                InstrumentID = stringobj1.data.referenceId;
                            }
                            //else
                            //{
                            //    PaymentStatusID = "15";
                            //}

                            string PaymentLedgerID = "";
                            
                            string NegotiatingBankFeedChannelID = AcquirerFeedchannelID;
                            
                            //string PaymentToFeedChannelID = FeedChannelID;
                            string PaymentToContactFeedChannelID = "";
                            string PaymentTypeID = "-1";
                            
                            string UniversalTransactionID = "";
                            string SCommissionLedgerID = "";
                            string SPaymentLedgerID = "";
                            string AutoSettle = "";
                            string SalesBillID = "";
                            string TDS = "";
                            string InstrumentImage = "";
                            string sDocumentTypeID = "";
                            string sDocumentID = "";
                            string Shortage = "";
                            //string DocumentTypeID = "3";
                            string PendingPayment = "";
                            string PageID1 = "";
                            string SearchString = "";
                            string FromYearMonth = "";
                            string ToYearMonth = "";
                            string StatusText = stringobj1.message;
                            FinalResult = InsertPaymentLedger("Insert", PaymentLedgerID, EntityFeedChannelID, PaymentDateTime, EntityFeedChannelID,
                         PaymentChannelID, PaymentInstrumentTypeID, InstrumentID, NegotiatingBankFeedChannelID, PayrollTeamID, PaymentToFeedChannelID,
                         PaymentToContactFeedChannelID, PaymentTypeID, Currency, Amount, PaymentDescription, PaymentStatusID,
                             UniversalTransactionID, SCommissionLedgerID, SPaymentLedgerID, AutoSettle, SalesBillID, TDS, InstrumentImage,
                             sDocumentTypeID, sDocumentID, Shortage, PaymentforDocumentTypeID, PendingPayment, PageID1, SearchString, FromYearMonth,
                             ToYearMonth, StatusText);
                            //FinalResult = "Message-Payment Transferred";
                        }
                        else
                        {
                            FinalResult = "Message-Beneficiary Account Not Created";
                        }
                    }
                    else
                    {
                        FinalResult = "Message-Bank Details Not Exists";
                    }

                }
                else
                {
                    string Token = GrpvPaymentGateway(UserEntityFeedChannelID);
                    WriteToFile("API Token-" + Token);
                    string BeneId = dt.Rows[0]["account_no"].ToString();
                    string TransferId = "GRPV" + RandomNumber();
                    FinalResult = BeneId + "_" + TransferId;
                    string CashFreeResponse = CashFreeTransfer(BeneId, Amount, TransferId, Token);
                    WriteToFile("API Response-" + CashFreeResponse);
                    FinalResult = "Json-" + CashFreeResponse;
                    dynamic stringobj = JsonConvert.DeserializeObject(CashFreeResponse);
                    string PaymentStatusID = "15";
                    string InstrumentID = "";
                    if (stringobj.subCode == "200" || stringobj.subCode == "201")
                    {
                        PaymentStatusID = "10";
                        InstrumentID = stringobj.data.referenceId;
                    }
                    //else
                    //{
                    //    PaymentStatusID = "15";
                    //}

                    string PaymentLedgerID = "";
                    
                    string NegotiatingBankFeedChannelID = AcquirerFeedchannelID;
                    
                    //string PaymentToFeedChannelID = FeedChannelID;
                    string PaymentToContactFeedChannelID = "";
                    string PaymentTypeID = "-1";

                    
                    string UniversalTransactionID = "";
                    string SCommissionLedgerID = "";
                    string SPaymentLedgerID = "";
                    string AutoSettle = "";
                    string SalesBillID = "";
                    string TDS = "";
                    string InstrumentImage = "";
                    string sDocumentTypeID = "";
                    string sDocumentID = "";
                    string Shortage = "";
                    //string DocumentTypeID = "3";
                    string PendingPayment = "";
                    string PageID1 = "";
                    string SearchString = "";
                    string FromYearMonth = "";
                    string ToYearMonth = "";
                    string Statustext = stringobj.message;
                    FinalResult = InsertPaymentLedger("Insert", PaymentLedgerID, EntityFeedChannelID, PaymentDateTime, EntityFeedChannelID,
                 PaymentChannelID, PaymentInstrumentTypeID, InstrumentID, NegotiatingBankFeedChannelID, PayrollTeamID, PaymentToFeedChannelID,
                 PaymentToContactFeedChannelID, PaymentTypeID, Currency, Amount, PaymentDescription, PaymentStatusID,
                     UniversalTransactionID, SCommissionLedgerID, SPaymentLedgerID, AutoSettle, SalesBillID, TDS, InstrumentImage,
                     sDocumentTypeID, sDocumentID, Shortage, PaymentforDocumentTypeID, PendingPayment, PageID1, SearchString, FromYearMonth,
                     ToYearMonth, Statustext);
                    //FinalResult = "Message-Payment Transferred";
                }
            }
            return Json(FinalResult, JsonRequestBehavior.AllowGet);
        }

        public void WriteToFile(string Message)
        {
            
            var RunningProcessPaths = ProcessFileNameFinderClass.GetAllRunningProcessFilePaths();
            string path = AppDomain.CurrentDomain.BaseDirectory + "\\Logs";
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            string filepath = AppDomain.CurrentDomain.BaseDirectory + "\\Logs\\CRM_ServiceLog_" + DateTime.Now.Date.ToShortDateString().Replace('/', '_') + ".txt";

            //if (RunningProcessPaths.Contains("firefox.exe"))
            //{
            //    //firefox is running
            //    Debug.WriteLine("firefox is rufnning");
            //}
            using (StreamWriter sw = System.IO.File.AppendText(filepath))
            {
                sw.WriteLine(Message);
            }



        }

        public string InsertPaymentLedger(string ActionType, string PaymentLedgerID, string EntityFeedChannelID, string PaymentDateTime, string PaymentByFeedChannelID,
            string PaymentChannelID, string PaymentInstrumentTypeID, string InstrumentID, string NegotiatingBankFeedChannelID, string PayrollTeamID, string PaymentToFeedChannelID,
            string PaymentToContactFeedChannelID, string PaymentTypeID, string Currency, string Amount, string PaymentDescription, string PaymentStatusID,
                string UniversalTransactionID, string SCommissionLedgerID, string SPaymentLedgerID, string AutoSettle, string TDS, string InstrumentImage,
                string sDocumentTypeID, string sDocumentID, string Shortage, string DocumentTypeID, string PendingPayment, string PageID, string SearchString, string FromYearMonth,
                string ToYearMonth,string StatusText, string SalesBillID="")
        {
            string result = "";
            DataSet ds = con.GetRecordWithDataset(@"declare @PaymentLedgerID nvarchar(50)='" + PaymentLedgerID + @"',@ReturnValue smallint=0;
                            exec glivebooks.dbo.Crm_Insert_payment_ledger @Action= '" + ActionType + @"',
                            @EntityFeedChannelID='" + EntityFeedChannelID + "',@PaymentDateTime='" + PaymentDateTime + "',@PaymentByFeedChannelID='" + PaymentByFeedChannelID + @"',
                            @PaymentChannelID='" + PaymentChannelID + "',@PaymentInstrumentTypeID='" + PaymentInstrumentTypeID + "',@InstrumentID='" + InstrumentID + @"',
                            @NegotiatingBankFeedChannelID='" + NegotiatingBankFeedChannelID + "',@PayrollTeamID='" + PayrollTeamID + "',@PaymentToFeedChannelID='" + PaymentToFeedChannelID + @"',
                            @PaymentToContactFeedChannelID='" + PaymentToContactFeedChannelID + "', @PaymentTypeID  = '" + PaymentTypeID + "' ,@Currency='" + Currency + @"',
                            @Amount='" + Amount + "',@TDS='" + TDS + "', @Shortage='" + Shortage + "',@DocumentTypeID='" + DocumentTypeID + "', @PaymentDescription  = '" + PaymentDescription + @"' ,
                            @PaymentStatusID='" + PaymentStatusID + "', @UniversalTransactionID='" + UniversalTransactionID + "', @InstrumentImage='" + InstrumentImage + @"',
                            @sDocumentTypeID='" + sDocumentTypeID + "', @sDocumentID='" + sDocumentID + "',@sPaymentLedgerID='" + SPaymentLedgerID + "', @AutoSettle='" + AutoSettle + @"',
                            @PendingPayment='" + PendingPayment + "',@PageID='" + PageID + "',@SearchString='" + SearchString + "',@FromYearMonth='" + FromYearMonth + @"',@StatusText='"+ StatusText + @"',
                            @ToYearMonth='" + ToYearMonth + @"',@PaymentLedgerID =@PaymentLedgerID output,@ReturnValue =@ReturnValue output;
                            select @PaymentLedgerID as PaymentLedgerID,@ReturnValue as ReturnValue");
            if (ds.Tables.Count > 0)
            {
                int ind = ds.Tables.Count - 1;
                if (ind < 0)
                {
                    ind = 0;
                }
                result = ds.Tables[ind].Rows[0]["PaymentLedgerID"].ToString();

            }
            return result;
        }

        public string CashFreeTransfer(string BeneId, string Amount, string TransferId, string token)
        {
            string Response = "";
            try
            {
                string PaymentApiurl = "https://payout-gamma.cashfree.com/payout/v1/requestTransfer";
                HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create(PaymentApiurl);
                webRequest.Method = "POST";
                webRequest.ContentType = "application/x-www-form-urlencoded";
                webRequest.Accept = "application/json";
                webRequest.Headers.Add("Authorization", "Bearer " + token);
                //webRequest.Headers.Add("Authorization: Basic " + token);

                var payload = new
                {
                    beneId = BeneId,
                    amount = Amount,
                    transferId = TransferId
                };
                var serializer = new JavaScriptSerializer();
                var json = serializer.Serialize(payload);
                Byte[] byteArray = Encoding.UTF8.GetBytes(json);
                webRequest.ContentLength = byteArray.Length;
                using (Stream dataStream = webRequest.GetRequestStream())
                {
                    dataStream.Write(byteArray, 0, byteArray.Length);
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
                }
                return Response;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public DataTable GetBankAccountOverFeedChannelID(string FeedChannelID,string PrimaryAccount)
        {
            if(PrimaryAccount==null || PrimaryAccount == "")
            {
                PrimaryAccount = "0";
            }
            DataTable dt = con.GetRecordWithDataTable(@"exec ode.[dbo].[ode_insert_FeedChannel_Bank_Accounts] @Action='get',@FeedChannelID='" + FeedChannelID + "',@IFSC_code='',@AccountTypeID='0',@AccountNumber=''");
            return dt;
        }

        public string RandomNumber()
        {
            Random r = new Random();
            int randNum = r.Next(1000000);
            string sixDigitNumber = randNum.ToString("D6");
            return sixDigitNumber;
        }

        public DataTable ode_insert_FeedChannel_Non_Bank_Accounts(string ActionType, string FeedChannelID, string ApplicantID, string CompanyID,
            string NonBankCompanyFeedChannelID, string AddressID, string AccountTypeID, string AccountNumber, string AccountName, string OpenedSince,
            string OperationInstructions, string OperationTypeID, string MinCount, string PrimaryAccount, string AccountStatusID, string ContactFeedChannelID,
            string CompanyRoleID, string CompanyDesignationID, string Cumpulsory, string Currency, string AccountLimit, string LimitType )
        {
            DataTable dt = con.GetRecordWithDataTable(@"exec ode.dbo.ode_insert_FeedChannel_Non_Bank_Accounts  @Action = '" + ActionType + @"',
                            @FeedChannelID ='" + FeedChannelID + "',@ApplicantID ='" + ApplicantID + "',@CompanyID  ='" + CompanyID + @"',
                            @NonBankCompanyFeedChannelID = '" + NonBankCompanyFeedChannelID + "',@AddressID  = '" + AddressID + @"',  
                            @AccountTypeID ='" + AccountTypeID + "', @AccountNumber ='" + AccountNumber + "',@AccountName ='" + AccountName + @"',
                            @OpenedSince  = '" + OpenedSince + "',@OperationInstructions ='" + OperationInstructions + "',@OperationTypeID  = '" + OperationTypeID + @"',
                            @MinCount  = '" + MinCount + "',@PrimaryAccount  = '" + PrimaryAccount + "', @AccountStatusID  = '" + AccountStatusID + @"',
                            @ContactFeedChannelID  ='" + ContactFeedChannelID + "', @CompanyRoleID  ='" + CompanyRoleID + @"',
                            @CompanyDesignationID  ='" + CompanyDesignationID + "',@Cumpulsory  = '" + Cumpulsory + "',@Currency  = '" + Currency + @"',
                            @AccountLimit  = '" + AccountLimit + "',@LimitType  = '" + LimitType + "'");
            
            return dt;
        }

        public ActionResult Crm_Insert_payment_ledger(string ActionType, string PaymentLedgerID, string EntityFeedChannelID, string PaymentDateTime, string PaymentByFeedChannelID,
            string PaymentChannelID, string PaymentInstrumentTypeID, string InstrumentID, string NegotiatingBankFeedChannelID, string PayrollTeamID, string PaymentToFeedChannelID,
            string PaymentToContactFeedChannelID, string PaymentTypeID, string Currency, string Amount, string PaymentDescription, string PaymentStatusID,
                string UniversalTransactionID, string SCommissionLedgerID, string SPaymentLedgerID, string AutoSettle, string SalesBillID, string TDS, string InstrumentImage,
                string sDocumentTypeID, string sDocumentID, string Shortage, string DocumentTypeID,string PendingPayment,string PageID, string SearchString,string FromYearMonth,
                string ToYearMonth,string ByBankFeedChannelID="0",string ToBankFeedChannelID="0", string BankCharges="")
        {
              // this action  also used in Attendence
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            if (PaymentDateTime != "" && PaymentDateTime != "undefined" && PaymentDateTime != null)
            {
                var dd = DateTime.Parse(PaymentDateTime);
                PaymentDateTime = dd.ToString("yyyy-MM-dd");
            }
            if (FromYearMonth != "" && FromYearMonth != "undefined" && FromYearMonth != null)
            {
                var ff = DateTime.Parse(FromYearMonth);
                FromYearMonth = ff.ToString("yyyy-MM-dd");
            }
            if (ToYearMonth != "" && ToYearMonth != "undefined" && ToYearMonth != null)
            {
                var to = DateTime.Parse(ToYearMonth);
                ToYearMonth = to.ToString("yyyy-MM-dd");
            }
            DataSet ds = con.GetRecordWithDataset(@"declare @PaymentLedgerID nvarchar(50)='" + PaymentLedgerID + "',@ReturnValue smallint=0;exec glivebooks.dbo.Crm_Insert_payment_ledger @Action= '" + ActionType + @"',
                            @EntityFeedChannelID='" + EntityFeedChannelID + "',@PaymentDateTime='" + PaymentDateTime + "',@PaymentByFeedChannelID='" + PaymentByFeedChannelID + @"',
                            @PaymentChannelID='" + PaymentChannelID + "',@PaymentInstrumentTypeID='" + PaymentInstrumentTypeID + "',@InstrumentID='" + InstrumentID + @"',
                            @NegotiatingBankFeedChannelID='" + NegotiatingBankFeedChannelID + "',@PayrollTeamID='" + PayrollTeamID + "',@PaymentToFeedChannelID='" + PaymentToFeedChannelID + @"',
                            @PaymentToContactFeedChannelID='" + PaymentToContactFeedChannelID + "', @PaymentTypeID  = '" + PaymentTypeID + "' ,@Currency='" + Currency + @"',
                            @Amount='" + Amount + "',@TDS='" + TDS + "', @Shortage='" + Shortage + "',@DocumentTypeID='" + DocumentTypeID + "', @PaymentDescription  =N'" + PaymentDescription.Replace("'", @"''") + @"' ,
                            @PaymentStatusID='" + PaymentStatusID + "', @UniversalTransactionID='" + UniversalTransactionID + "', @InstrumentImage='" + InstrumentImage + @"',
                            @sDocumentTypeID='" + sDocumentTypeID + "', @sDocumentID='" + sDocumentID + "',@sPaymentLedgerID='" + SPaymentLedgerID + "', @AutoSettle='" + AutoSettle + @"',
                            @PendingPayment='" + PendingPayment + "',@PageID='" + PageID + "',@SearchString='" + SearchString + "',@FromYearMonth='"+ FromYearMonth + "',@SalesBillID='"+ SalesBillID + @"',
                            @ToYearMonth='" + ToYearMonth + "',@ByBankFeedChannelID='" + ByBankFeedChannelID + "',@ToBankFeedChannelID='" + ToBankFeedChannelID + "',@BankCharges='" + BankCharges + @"',
                            @PaymentLedgerID =@PaymentLedgerID output,@ReturnValue =@ReturnValue output;select @PaymentLedgerID as PaymentLedgerID,@ReturnValue as ReturnValue");
            if (ActionType == "Insert" || ActionType == "Add Settlement")
            {
                DataTable dt = new DataTable();
                if (ds.Tables.Count > 0)
                {
                    dt = ds.Tables[ds.Tables.Count - 1];
                }
                var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
                actionResult.result.Add(jsondata);
            }
            else
            {
                var jsondata = JsonHelper.ConvertDataSetToJsonString(ds);
                actionResult.result.Add(jsondata);
            }
            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);

        }

        public ActionResult crm_Insert_payment_settlement(string ActionType, string EntityFeedChannelID, string currency, string AutoSettle, string FeedChannelID,
            string sDocumentTypeID1, string SDocumentID1, string s1Amount, string s1Direction, string sDocumentTypeID2, string SDocumentID2, string s2Amount,
            string s2Direction, string sDocumentTypeID, string SDocumentID,string PayrollTeamID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_Insert_payment_settlement @Action= '" + ActionType + "',@EntityFeedChannelID = '" + EntityFeedChannelID + @"',
                @currency ='" + currency + "',@AutoSettle='" + AutoSettle + "',@FeedChannelID='" + FeedChannelID + "',@PayrollTeamID='" + PayrollTeamID + @"',
                @sDocumentTypeID1='" + sDocumentTypeID1 + "',@SDocumentID1 ='" + SDocumentID1 + "',@s1Amount='" + s1Amount + "', @s1Direction ='" + s1Direction + @"',
                @sDocumentTypeID2='" + sDocumentTypeID2 + "',@SDocumentID2 ='" + SDocumentID2 + "',@s2Amount='" + s2Amount + "', @s2Direction ='" + s2Direction + @"',
                @sDocumentTypeID='" + sDocumentTypeID + @"',@SDocumentID='" + SDocumentID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult crm_delete_quote(string LeadThreadID, string CRM_InventoryID, string QuotationRevisionNumber)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_delete_quote @LeadThreadID='" + LeadThreadID + "',@CRM_InventoryID='" + CRM_InventoryID + @"',
                @QuotationRevisionNumber='" + QuotationRevisionNumber + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ode_get_PaymentStatus(string PaymentStatusID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec ode.dbo.ode_get_PaymentStatus @PaymentStatusID='" + PaymentStatusID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult re_insert_Booking_Paymentrecipt(string ActionType, string BookingID, string InstrumentTypeID, string InstrumentIFSC, string InstrumentNumber,
            string InstrumentDate, string CurrencyType, string Amount, string PaymentStatusID, string Declinereason, string PaymentByID, string LoanFIID, string LoanSchemeID,
            string DemandID, string SettleAmount, string PaymentID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@" declare @PaymentID varchar(30)='" + PaymentID + @"';
                            exec glivebooks.[dbo].[re_insert_Booking_Paymentrecipt] @Action = '" + ActionType + @"',@BookingID='" + BookingID + @"' ,
                            @InstrumentTypeID='" + InstrumentTypeID + "' ,@InstrumentIFSC='" + InstrumentIFSC + "'  ,@InstrumentNumber='" + InstrumentNumber + @"' ,
                            @InstrumentDate ='" + InstrumentDate + "',@Currency='" + CurrencyType + "' ,@Amount='" + Amount + "' ,@PaymentStatusID  = '" + PaymentStatusID + @"',
                            @Declinereason ='" + Declinereason + @"',@PaymentByID  ='" + PaymentByID + "',@LoanFIID ='" + LoanFIID + "',@LoanSchemeID ='" + LoanSchemeID + @"',
                            @DemandID  = '" + DemandID + "',@SettleAmount  = '" + SettleAmount + "',@PaymentID =@PaymentID output;select @PaymentID as PaymentID");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult bind_Payment_instrumentType(string PaymentChannelID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec ode.dbo.bind_Payment_instrumentType @PaymentChannelID='"+ PaymentChannelID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult get_BankAccountType(string BankAccountTypeID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec ode.dbo.get_BankAccountType @BankAccountTypeID='" + BankAccountTypeID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ode_get_bank_details(string SearchString, string PageID, string PageSize)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec ode.dbo.ode_get_bank_details @SearchString='" + SearchString + "',@PageID='" + PageID + "',@PageSize='" + PageSize + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };

            var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        public ActionResult BindPaymentInstrumentChannel()
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec ode.dbo.BindPaymentInstrumentChannel");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult bind_Currency()
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec ode.dbo.bind_Currency");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult bind_CountryCode()
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec ode.dbo.bind_CountryCode");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        public ActionResult re_get_BookingStatus(string BookingStatusID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.re_get_BookingStatus @BookingStatusID='" + BookingStatusID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult re_get_LoanStatus(string LoanStatusID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.re_get_LoanStatus @LoanStatusiD='" + LoanStatusID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult re_update_sales_booking(string Bookingid, string BookingStatusID, string RegistrationStatusFlag, string RegistrationStatusID, string LoanStatusID,
            string AddtoLoanMagaementTaskBoard = "0", string AddtoAccount = "0",string UpdateUnitFlatPlotNo="0",string UnitFlatPlotNo="",string EntityFeedChannelID="0")
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"exec glivebooks.dbo.re_update_sales_booking @EntityFeedChannelID='"+ EntityFeedChannelID + "',@Bookingid='" + Bookingid + @"',
                            @BookingStatusID ='" + BookingStatusID + "',@RegistrationStatusFlag  = '" + RegistrationStatusFlag + "',@RegistrationStatusID  = '" + RegistrationStatusID + @"',
                            @LoanStatusID='" + LoanStatusID + "',@AddtoLoanMagaementTaskBoard  = '" + AddtoLoanMagaementTaskBoard + "',@AddtoAccount  = '" + AddtoAccount + @"',
                            @UpdateUnitFlatPlotNo  = '" + UpdateUnitFlatPlotNo + "',@UnitFlatPlotNo  = '" + UnitFlatPlotNo + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Re_insert_buyers(string ActionType, string BuyersetID, string BuyerFeedChannelID, string AuthorizedSignatoryFeedChannelID, string Authorizeletter,
            string Boardresolution, string OperateThroughPOA, string POAHolderFeedChannelID, string POA, string POATypeID, string SigningOrder, string RelationshipID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"exec glivebooks.dbo.Re_insert_buyers @Action='" + ActionType + "',@BuyersetID='" + BuyersetID + @"',
                            @BuyerFeedChannelID='" + BuyerFeedChannelID + "',@AuthorizedSignatoryFeedChannelID ='" + AuthorizedSignatoryFeedChannelID + @"',
                            @Authorizeletter ='" + Authorizeletter + "',@Boardresolution ='" + Boardresolution + "',@OperateThroughPOA  = '" + OperateThroughPOA + @"',
                            @POAHolderFeedChannelID = '" + POAHolderFeedChannelID + "',@POA ='" + POA + "',@POATypeID ='" + POATypeID + "',@SigningOrder='" + SigningOrder + @"',
                            @RelationshipID='" + RelationshipID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult show_Relationships()
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"exec ode.dbo.show_Relationships");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult re_insert_payment_schedule(string ActionType, string BookingID, string PaymentStageID, string ScheduleStageID, string DueDate, string DueStatusID = "0")
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"exec glivebooks.dbo.re_insert_payment_schedule @Action = '" + ActionType + "',@BookingID='" + BookingID + @"' ,
	                        @PaymentStageID  = '" + PaymentStageID + "',@ScheduleStageID  ='" + ScheduleStageID + "',@DueDate='" + DueDate + "',@DueStatusID='" + DueStatusID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ode_get_date_periods()
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"exec ode.dbo.ode_get_date_periods");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult UDF_DateRange(string SearchType, string MinDate, string MaxDate, string Count)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"Select * from glivebooks.[dbo].[UDF_DateRange] ('" + SearchType + "','" + MinDate + "','" + MaxDate + "','" + Count + "')");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult crm_get_channel_partner_data(string EntityFeedChannelID, string EntityContactFeedChannelID, string WorkTeamID, string CPFeedChannelID,
            string DataFromDate, string DataToDate, string LeadsOnly="0")
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"Select * from glivebooks.[dbo].[crm_get_channel_partner_data] ('" + EntityFeedChannelID + "','" + EntityContactFeedChannelID + "','" + WorkTeamID + "','" + CPFeedChannelID + "','" + DataFromDate + "','" + DataToDate + "','"+ LeadsOnly + "')");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult ode_get_feedchannelID_from_Phone_email(string CountryCode, string PhoneNumber, string Email)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"Select ode.[dbo].[ode_get_feedchannelID_from_Phone_email] ('" + CountryCode + "','" + PhoneNumber + "','" + Email + "')");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_get_dashboard(string LoginFeedChannelID, string EntityFeedChannelID, string Date, string Date1, string AgencyFeedChannelID = "0", string AgencyContactFeedChannelID = "0")
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataSet dt = con.GetRecordWithDataset(@"exec glivebooks.[dbo].[crm_get_dashboard] @LoginFeedChannelID  ='" + LoginFeedChannelID + @"',
                            @EntityFeedChannelID = '" + EntityFeedChannelID + "',@Date ='" + Date + "',@Date1 ='" + Date1 + @"',
                            @AgencyFeedChannelID='" + AgencyFeedChannelID + "',@AgencyContactFeedChannelID='" + AgencyContactFeedChannelID + "'");
            var jsondata = JsonHelper.ConvertDataSetToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult crm_get_dashboard_team_performance(string ActionType, string LoginFeedChannelID, string EntityFeedChannelID, string Date,
            string Date1, string LeadtagValue, string AssociateFeedChannelID, string AgencyFeedChannelID = "0", string AgencyContactFeedChannelID = "0")
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataSet dt = con.GetRecordWithDataset(@"exec glivebooks.[dbo].[crm_get_dashboard_team_performance] @Action='" + ActionType + @"',
                        @LoginFeedChannelID='" + LoginFeedChannelID + @"',@EntityFeedChannelID = '" + EntityFeedChannelID + "',@Date ='" + Date + @"',
                        @Date1 ='" + Date1 + "',@LeadtagValue='" + LeadtagValue + "',@AssociateFeedChannelID='" + AssociateFeedChannelID + @"',
                        @AgencyFeedChannelID='" + AgencyFeedChannelID + "',@AgencyContactFeedChannelID='" + AgencyContactFeedChannelID + "'");
            var jsondata = JsonHelper.ConvertDataSetToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Re_Print_receipt(string Bookingid, string PaymentID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataSet dt = con.GetRecordWithDataset(@"exec glivebooks.[dbo].[Re_Print_receipt] @Bookingid  ='" + Bookingid + @"',
                            @PaymentID = '" + PaymentID + "'");
            var jsondata = JsonHelper.ConvertDataSetToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_get_activity_location_type()
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"exec glivebooks.[dbo].[crm_get_activity_location_type]");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_get_ReScheduleReason(string AutoID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"exec glivebooks.[dbo].[crm_get_ReScheduleReason] @AutoID='" + AutoID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        public ActionResult crm_insert_feed_lead_assignment(string ActionType = "Insert", string CompanyFeedChannelID = "", string ApplicationID = "", string WorkSpaceID = "", string SpaceID = "", string ProjectID = "", string CityID = "", string RegionID = "", string LocalityID = "", string FeedChannelID = "", string Active = "1", string RecID = "", string SearchString = "", string NewFeedChannelID = "", string PageID = "1", string PageSize = "20")
        {
            int Response = 0;
            LeadAssign leads = new LeadAssign();
            List<LeadAssign> _Lead_List = new List<LeadAssign>();
            List<LeadAssign> _MemberList = new List<LeadAssign>();
            string LoginFeedChannelID = "";
            var ssn = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id));
            if (LoginFeedChannelID == null || LoginFeedChannelID == "" || LoginFeedChannelID == " ")
            {
                LoginFeedChannelID = GetFeedChannelID(ssn);
            }
            if (ActionType == "Insert" || ActionType == "Delete" || ActionType == "update" || ActionType == "Delete Members" || ActionType == "Delete" || ActionType == "ActiveUpdate" || ActionType == "Replace Member")
            {
                Response = con.InsertUpdateCommand("declare @RecID int='" + RecID + "'; exec glivebooks.[dbo].[crm_insert_feed_lead_assignment] @Action='" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + "',@CompanyFeedChannelID='" + CompanyFeedChannelID + "',@ApplicationID='" + ApplicationID + "',@WorkSpaceID='" + WorkSpaceID + "',@SpaceID='" + SpaceID + "',@ProjectID='" + ProjectID + "',@CityID='" + CityID + "',@RegionID='" + RegionID + "',@LocalityID='" + LocalityID + "',@FeedChannelID='" + FeedChannelID + "',@Active='" + Active + "',@NewFeedChannelID='" + NewFeedChannelID + "',@PageID='" + PageID + "',@PageSize='" + PageSize + "',@RecID=@RecID output select @RecID as RecID");

            }
            else if (ActionType == "Get")
            {
                DataSet ds = con.GetRecordWithDataset("declare @RecID int='" + RecID + "'; exec glivebooks.[dbo].[crm_insert_feed_lead_assignment] @Action='" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + "',@CompanyFeedChannelID='" + CompanyFeedChannelID + "',@ApplicationID='" + ApplicationID + "',@WorkSpaceID='" + WorkSpaceID + "',@SpaceID='" + SpaceID + "',@ProjectID='" + ProjectID + "',@CityID='" + CityID + "',@RegionID='" + RegionID + "',@LocalityID='" + LocalityID + "',@FeedChannelID='" + FeedChannelID + "',@Active='" + Active + "',@SearchString='" + SearchString + "',@PageID='" + PageID + "',@PageSize='" + PageSize + "',@RecID=@RecID output select @RecID as RecID");
                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {

                            _Lead_List.Add(new LeadAssign()
                            {
                                RECID = ds.Tables[0].Rows[i]["RECID"].ToString(),
                                CompanyFeedChannelID = ds.Tables[0].Rows[i]["CompanyFeedChannelID"].ToString(),
                                ApplicationID = ds.Tables[0].Rows[i]["ApplicationID"].ToString(),
                                WorkSpaceID = ds.Tables[0].Rows[i]["WorkSpaceID"].ToString(),
                                SpaceID = ds.Tables[0].Rows[i]["SpaceID"].ToString(),
                                ProjectID = ds.Tables[0].Rows[i]["ProjectID"].ToString(),
                                CityID = ds.Tables[0].Rows[i]["CityID"].ToString(),
                                RegionID = ds.Tables[0].Rows[i]["RegionID"].ToString(),
                                LocalityID = ds.Tables[0].Rows[i]["LocalityID"].ToString(),
                                Active = ds.Tables[0].Rows[i]["Active"].ToString(),
                                Locality = ds.Tables[0].Rows[i]["Locality"].ToString(),
                                Region = ds.Tables[0].Rows[i]["Region"].ToString(),
                                City = ds.Tables[0].Rows[i]["City"].ToString(),
                                StateID = ds.Tables[0].Rows[i]["StateID"].ToString(),
                                State = ds.Tables[0].Rows[i]["State"].ToString(),
                                CountryID = ds.Tables[0].Rows[i]["CountryID"].ToString(),
                                Country = ds.Tables[0].Rows[i]["Country"].ToString(),
                                CompanyName = ds.Tables[0].Rows[i]["CompanyName"].ToString(),
                                WorkSpace = ds.Tables[0].Rows[i]["WorkSpace"].ToString(),
                                Space = ds.Tables[0].Rows[i]["Space"].ToString(),
                                Project_Name = ds.Tables[0].Rows[i]["Project_Name"].ToString(),
                                counts = int.Parse(ds.Tables[0].Rows[i]["counts"].ToString()),
                                ApplicationDescription = ds.Tables[0].Rows[i]["ApplicationDescription"].ToString(),
                                ApplicationLogo = ds.Tables[0].Rows[i]["ApplicationLogo"].ToString(),
                                ProjectLogo = ds.Tables[0].Rows[i]["ProjectLogo"].ToString(),
                            });
                        }
                    }
                }

                leads._Lead_List = _Lead_List;
            }
            else if (ActionType == "Get members")
            {
                DataSet ds = con.GetRecordWithDataset("declare @RecID int='" + RecID + "'; exec glivebooks.[dbo].[crm_insert_feed_lead_assignment] @Action='" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + "',@CompanyFeedChannelID='" + CompanyFeedChannelID + "',@ApplicationID='" + ApplicationID + "',@WorkSpaceID='" + WorkSpaceID + "',@SpaceID='" + SpaceID + "',@ProjectID='" + ProjectID + "',@CityID='" + CityID + "',@RegionID='" + RegionID + "',@LocalityID='" + LocalityID + "',@FeedChannelID='" + FeedChannelID + "',@Active='" + Active + "',@PageID='" + PageID + "',@PageSize='" + PageSize + "',@RecID=@RecID output select @RecID as RecID");
                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {

                            _MemberList.Add(new LeadAssign()
                            {
                                RECID = ds.Tables[0].Rows[i]["RECID"].ToString(),
                                Pic = ds.Tables[0].Rows[i]["Pic"].ToString(),
                                Name = ds.Tables[0].Rows[i]["Name"].ToString(),
                                ReportingToPic = ds.Tables[0].Rows[i]["ReportingToPic"].ToString(),
                                ReportingToName = ds.Tables[0].Rows[i]["ReportingToName"].ToString(),
                                FeedChannelID = ds.Tables[0].Rows[i]["FeedChannelID"].ToString(),
                                RoleName = ds.Tables[0].Rows[i]["RoleName"].ToString(),
                                ReportingToRoleName = ds.Tables[0].Rows[i]["ReportingToRoleName"].ToString(),
                            });
                        }
                    }
                }

                leads._MemberList = _MemberList;
                leads._Lead_List = _Lead_List;
            }
            return Json(leads, JsonRequestBehavior.AllowGet);
        }


        public ActionResult GetAllEntities()
        {
            var ContactID = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id));
            List<EntityList> _List_EntityList = new List<EntityList>();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_get_feed_WorkteamEntities @LoginID='" + ContactID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _List_EntityList.Add(new EntityList()
                    {
                        EntityName = dt.Rows[i]["EntityName"].ToString(),
                        EntityLogo = dt.Rows[i]["EntityLogo"].ToString(),
                        EntityFeedChannelID = dt.Rows[i]["EntityFeedChannelID"].ToString(),
                        CanEdit = dt.Rows[i]["CanEdit"].ToString(),
                    });
                }
            }
            return Json(_List_EntityList, JsonRequestBehavior.AllowGet);
        }
        public ActionResult ShowThirdPartyRealEstateApps(string EntityFeedChannelID = "0")
        {
            var ContactID = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id));
            List<Integrations> _APP_Listigs = new List<Integrations>();
            DataTable dt = con.GetRecordWithDataTable("exec  oxyzen_homes.[dbo].[ShowThirdPartyRealEstateApps]");
            //DataTable dt = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.OH_Get_App_account @AppID=0,@EntityFeedChannelID='"+ EntityFeedChannelID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _APP_Listigs.Add(new Integrations()
                    {
                        //EntityFeedChannelID = dt.Rows[i]["EntityFeedChannelID"].ToString(),
                        //App_Name = dt.Rows[i]["App_Name"].ToString(),
                        //AppAccountID = dt.Rows[i]["AppAccountID"].ToString(),
                        //App_ID = dt.Rows[i]["App_ID"].ToString(),
                        //Active = dt.Rows[i]["Active"].ToString(),
                        //AppIcon = dt.Rows[i]["AppIcon"].ToString(),
                        //Login = dt.Rows[i]["Login"].ToString(),
                        //Password = dt.Rows[i]["Password"].ToString(),
                        //AccountNumber = dt.Rows[i]["AccountNumber"].ToString(),
                        //Accesstoken = dt.Rows[i]["Accesstoken"].ToString(),
                        //appurl = dt.Rows[i]["appurl"].ToString(),
                        //Frequencyinmin = dt.Rows[i]["Frequencyinmin"].ToString(),
                        //LastRundateTime = dt.Rows[i]["LastRundateTime"].ToString(),
                        //ToDateTime = dt.Rows[i]["ToDateTime"].ToString(),
                        App_id = dt.Rows[i]["App_id"].ToString(),
                        App_Name = dt.Rows[i]["App_Name"].ToString(),
                        //Authorization_string = dt.Rows[i]["Authorization_string"].ToString(),
                        AppURL = dt.Rows[i]["AppURL"].ToString(),
                        AppTypeID = dt.Rows[i]["AppTypeID"].ToString(),
                        AppType = dt.Rows[i]["AppType"].ToString(),
                        SocialMediaTypeID = dt.Rows[i]["SocialMediaTypeID"].ToString(),
                        Social_Media_Name = dt.Rows[i]["Social_Media_Name"].ToString(),
                        AppIcon = dt.Rows[i]["AppIcon"].ToString(),
                    });
                }
            }
            return Json(_APP_Listigs, JsonRequestBehavior.AllowGet);
        }
        public ActionResult OH_Get_App_account(string EntityFeedChannelID = "0")
        {
            var ContactID = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id));
            List<Integrations> _APP_Listigs = new List<Integrations>();
            //DataTable dt = con.GetRecordWithDataTable("exec  oxyzen_homes.[dbo].[ShowThirdPartyRealEstateApps]");
            DataTable dt = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.OH_Get_App_account @AppID=0,@EntityFeedChannelID='" + EntityFeedChannelID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _APP_Listigs.Add(new Integrations()
                    {
                        EntityFeedChannelID = dt.Rows[i]["EntityFeedChannelID"].ToString(),
                        App_Name = dt.Rows[i]["App_Name"].ToString(),
                        AppAccountID = dt.Rows[i]["AppAccountID"].ToString(),
                        App_ID = dt.Rows[i]["App_ID"].ToString(),
                        Active = dt.Rows[i]["Active"].ToString(),
                        AppIcon = dt.Rows[i]["AppIcon"].ToString(),
                        Login = dt.Rows[i]["Login"].ToString(),
                        Password = dt.Rows[i]["Password"].ToString(),
                        AccountNumber = dt.Rows[i]["AccountNumber"].ToString(),
                        Accesstoken = dt.Rows[i]["Accesstoken"].ToString(),
                        appurl = dt.Rows[i]["appurl"].ToString(),
                        Frequencyinmin = dt.Rows[i]["Frequencyinmin"].ToString(),
                        LastRundateTime = dt.Rows[i]["LastRundateTime"].ToString(),
                        ToDateTime = dt.Rows[i]["ToDateTime"].ToString(),
                        FromDateTime = dt.Rows[i]["FromDateTime"].ToString(),
                        LookBackPeriod = dt.Rows[i]["LookBackPeriod"].ToString(),

                    });
                }
            }
            return Json(_APP_Listigs, JsonRequestBehavior.AllowGet);
        }
        public ActionResult ReturnToDateAppAccount(string AppID, string EntityFeedChannelID = "0", string FromDate = "")
        {
            if (FromDate != "")
            {
                var d = DateTime.Parse(FromDate);
                FromDate = d.ToString("yyyy-MM-dd HH:mm:ss");
            }

            Integrations _APP_Listigs = new Integrations();
            DataTable dt = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.OH_Get_App_account @AppID='" + AppID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@FromDate='" + FromDate + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    var s = DateTime.Parse(dt.Rows[i]["LastRundateTime"].ToString());
                    _APP_Listigs.LastRundateTime = s.ToString("MMM dd,yyyy-hh:mm tt");
                    var f = DateTime.Parse(dt.Rows[i]["FromDateTime"].ToString());
                    _APP_Listigs.FromDateTime = f.ToString("MMM dd,yyyy-hh:mm tt");
                    var n = DateTime.Parse(dt.Rows[i]["ToDateTime"].ToString());
                    _APP_Listigs.ToDateTime = n.ToString("MMM dd,yyyy-hh:mm tt");
                }
            }
            return Json(_APP_Listigs, JsonRequestBehavior.AllowGet);
        }

        public ActionResult OH_Get_App_accountList(string App_ID, string EntityFeedChannelID, string ActiveStatus)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"exec oxyzen_homes.dbo.OH_Get_App_account @AppID='" + App_ID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@FromDate='',@Active='" + ActiveStatus + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public int OH_insert_AppAccounts_ReplaceExecutive(string ActionType, string EntityFeedChannelID,
            string AppAccountID, string AssociateFeedChannelID, string ReplaceWithAssociateFeedChannelID)
        {
            string LoginFeedChannelID = "";
            var ssn = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id));
            if (LoginFeedChannelID == null || LoginFeedChannelID == "" || LoginFeedChannelID == " ")
            {
                LoginFeedChannelID = GetFeedChannelID(ssn);
            }
            int oj = con.InsertUpdateCommand(@"exec oxyzen_homes.dbo.[OH_insert_AppAccounts] @Action='" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + @"',
                @EntityFeedChannelID ='" + EntityFeedChannelID + "',@App_ID='',@AppAccountID='" + AppAccountID + @"',
                @AssociateFeedChannelID='" + AssociateFeedChannelID + "',@ReplaceWithAssociateFeedChannelID='" + ReplaceWithAssociateFeedChannelID + "'");
            return oj;
        }



        public ActionResult OH_insert_AppAccounts(string ActionType = "Insert", string EntityFeedChannelID = "", 
            string App_ID = "", string Description = "", string AccountNumber = "", string login = "", 
            string Password = "", string AccessToken = "", string FrequencyInMinutes = "", string Active = "",
            string ProjectID = "", string AppProjectID = "", string AssociateFeedChannelID = "0", string SearchString = "",
            string PageID = "1", string PageSize = "50", string AppAccountID = "0", string ConversionAPIAccessToken = "", string PixelID = "",
            string AppMediaAccountID="",string AppMediaADID="",string AccountID="")
        {
            int Response = 0;
            Integrations leads = new Integrations();
            List<Integrations> _APP_Details = new List<Integrations>();
            string LoginFeedChannelID = "";
            var ssn = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id));
            if (LoginFeedChannelID == null || LoginFeedChannelID == "" || LoginFeedChannelID == " ")
            {
                LoginFeedChannelID = GetFeedChannelID(ssn);
            }
            if (ActionType == "Insert" || ActionType == "Delete" || ActionType == "insert lookup" || ActionType == "Delete lookup" || ActionType == "Active")
            {
                Response = con.InsertUpdateCommand("exec oxyzen_homes.[dbo].[OH_insert_AppAccounts] @Action='" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + @"',
                    @App_ID='" + App_ID + "',@Description='" + Description + "',@AccountNumber='" + AccountNumber + "',@login='" + login + "',@Password='" + Password + @"',
                    @AccessToken='" + AccessToken + "',@FrequencyInMinutes='" + FrequencyInMinutes + "',@Active='" + Active + "',@ProjectID='" + ProjectID + @"',
                    @AppProjectID='" + AppProjectID + "',@AssociateFeedChannelID='" + AssociateFeedChannelID + "',@AppAccountID='" + AppAccountID + @"',
                    @ConversionAPIAccessToken='" + ConversionAPIAccessToken + "',@PixelID='" + PixelID + "',@AppMediaAccountID='" + AppMediaAccountID + @"',
                    @AppMediaADID='" + AppMediaADID + "',@AccountID='" + AccountID + "'");

            }
            else if (ActionType == "Get")
            {
                DataSet ds = con.GetRecordWithDataset("exec oxyzen_homes.[dbo].[OH_insert_AppAccounts] @Action='" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@App_ID='" + App_ID + "',@Description='" + Description + "',@AccountNumber='" + AccountNumber + "',@login='" + login + "',@Password='" + Password + "',@AccessToken='" + AccessToken + "',@FrequencyInMinutes='" + FrequencyInMinutes + "',@Active='" + Active + "',@ProjectID='" + ProjectID + "',@AppProjectID='" + AppProjectID + "'");
                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            _APP_Details.Add(new Integrations()
                            {
                                EntityFeedChannelID = ds.Tables[0].Rows[i]["EntityFeedChannelID"].ToString(),
                                App_Name = ds.Tables[0].Rows[i]["App_Name"].ToString(),
                                AppAccountID = ds.Tables[0].Rows[i]["AppAccountID"].ToString(),
                                Description = ds.Tables[0].Rows[i]["Description"].ToString(),
                                App_ID = ds.Tables[0].Rows[i]["App_ID"].ToString(),
                                Login = ds.Tables[0].Rows[i]["Login"].ToString(),
                                Password = ds.Tables[0].Rows[i]["Password"].ToString(),
                                AccountNumber = ds.Tables[0].Rows[i]["AccountNumber"].ToString(),
                                Accesstoken = ds.Tables[0].Rows[i]["Accesstoken"].ToString(),
                                Active = ds.Tables[0].Rows[i]["Active"].ToString(),
                                appurl = ds.Tables[0].Rows[i]["appurl"].ToString(),
                                Frequencyinmin = ds.Tables[0].Rows[i]["FrequencyInMinutes"].ToString(),
                                FBConversionApiToken = ds.Tables[0].Rows[i]["ConversionApiToken"].ToString(),
                                FBPixelID = ds.Tables[0].Rows[i]["PixelID"].ToString(),
                                AccountID = ds.Tables[0].Rows[i]["AccountID"].ToString(),

                            });
                        }
                    }
                }
                leads._APP_Details = _APP_Details;

            }
            else if (ActionType == "Get lookup")
            {
                DataSet ds = con.GetRecordWithDataset("exec oxyzen_homes.[dbo].[OH_insert_AppAccounts] @Action='" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + @"',
                            @EntityFeedChannelID ='" + EntityFeedChannelID + "',@App_ID='" + App_ID + "',@Description='" + Description + @"',
                            @AccountNumber='" + AccountNumber + "',@login='" + login + "',@Password='" + Password + "',@AccessToken='" + AccessToken + @"',
                            @FrequencyInMinutes='" + FrequencyInMinutes + "',@Active='" + Active + "',@ProjectID='" + ProjectID + @"',
                            @AppProjectID='" + AppProjectID + "',@SearchString='" + SearchString + "',@PageID='" + PageID + "',@PageSize='" + PageSize + @"',
                            @AppAccountID='" + AppAccountID + "'");
                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {

                            _APP_Details.Add(new Integrations()
                            {
                                Name = ds.Tables[0].Rows[i]["Name"].ToString(),
                                Logo = ds.Tables[0].Rows[i]["Logo"].ToString(),
                                App_ID = ds.Tables[0].Rows[i]["App_ID"].ToString(),
                                App_ProjectId = ds.Tables[0].Rows[i]["App_ProjectId"].ToString(),
                                Project_Id = ds.Tables[0].Rows[i]["Project_Id"].ToString(),
                                AppAccountID = ds.Tables[0].Rows[i]["AppAccountID"].ToString(),
                                AssociateFeedChannelID = ds.Tables[0].Rows[i]["AssociateFeedChannelID"].ToString(),
                                AssociateName = ds.Tables[0].Rows[i]["AssociateName"].ToString(),
                                AssociatePic = ds.Tables[0].Rows[i]["AssociatePic"].ToString(),
                                AppMediaAccountID = ds.Tables[0].Rows[i]["AppMediaAccountID"].ToString(),
                                AppMediaADID = ds.Tables[0].Rows[i]["AppMediaADID"].ToString(),
                            });
                        }
                    }
                }

                leads._APP_Details = _APP_Details;
            }
            else if (ActionType == "Listings Performance Summary")
            {
                DataSet ds = con.GetRecordWithDataset("exec oxyzen_homes.[dbo].[OH_insert_AppAccounts] @Action='" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + @"',
                            @EntityFeedChannelID ='" + EntityFeedChannelID + "',@App_ID='" + App_ID + "',@Description='" + Description + @"',
                            @AccountNumber='" + AccountNumber + "',@login='" + login + "',@Password='" + Password + "',@AccessToken='" + AccessToken + @"',
                            @FrequencyInMinutes='" + FrequencyInMinutes + "',@Active='" + Active + "',@ProjectID='" + ProjectID + @"',
                            @AppProjectID='" + AppProjectID + "',@SearchString='" + SearchString + "',@PageID='" + PageID + "',@PageSize='" + PageSize + @"',
                            @AppAccountID='" + AppAccountID + "'");

                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {

                            _APP_Details.Add(new Integrations()
                            {
                                Name = ds.Tables[0].Rows[i]["title"].ToString(),
                                Logo = ds.Tables[0].Rows[i]["logo"].ToString(),
                                App_ProjectId = ds.Tables[0].Rows[i]["AppProjectID"].ToString(),
                                AssociateFeedChannelID = ds.Tables[0].Rows[i]["AssociateFeedChannelID"].ToString(),
                                ProjectName = ds.Tables[0].Rows[i]["ProjectName"].ToString(),
                                Count = ds.Tables[0].Rows[i]["RecordCount"].ToString(),
                                LastRundateTime = ds.Tables[0].Rows[i]["LastDate"].ToString(),
                                ListingCount = ds.Tables[0].Rows[i]["ListingCount"].ToString()
                            });
                        }
                    }
                }
                leads._APP_Details = _APP_Details;
            }

            else if (ActionType == "Listings Performance")
            {
                DataSet ds = con.GetRecordWithDataset("exec oxyzen_homes.[dbo].[OH_insert_AppAccounts] @Action='" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + @"',
                            @EntityFeedChannelID ='" + EntityFeedChannelID + "',@App_ID='" + App_ID + "',@Description='" + Description + @"',
                            @AccountNumber='" + AccountNumber + "',@login='" + login + "',@Password='" + Password + "',@AccessToken='" + AccessToken + @"',
                            @FrequencyInMinutes='" + FrequencyInMinutes + "',@Active='" + Active + "',@ProjectID='" + ProjectID + @"',
                            @AppProjectID='" + AppProjectID + "',@SearchString='" + SearchString + "',@PageID='" + PageID + "',@PageSize='" + PageSize + @"',
                            @AppAccountID='" + AppAccountID + "', @AssociateFeedChannelID = '" + AssociateFeedChannelID + "'");

                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {

                            _APP_Details.Add(new Integrations()
                            {
                                Name = ds.Tables[0].Rows[i]["title"].ToString(),
                                Mobile = ds.Tables[0].Rows[i]["mobile"].ToString(),
                                Created_Date = ds.Tables[0].Rows[i]["Created_date"].ToString()
                                
                            });
                        }
                    }
                }
                leads._APP_Details = _APP_Details;


            }


            leads.PageID = PageID;
            return Json(leads, JsonRequestBehavior.AllowGet);
        }


        public ActionResult get_projects(string ProjectName = "", string ProjectTypeID = "", string CHSRWAID = "", string CityID = "", string LocalityID = "", string PageID = "1", string PageSize = "20")
        {
            OxyProjects model = new OxyProjects();
            List<OxyProjects> Project_List = new List<OxyProjects>();
            DataSet ds = con.GetRecordWithDataset("exec oxyzen_homes.[dbo].[OH_get_projects] @ProjectName='" + ProjectName + "',@ProjectTypeID='" + ProjectTypeID + "',@CHSRWAID='" + CHSRWAID + "',@CityID='" + CityID + "',@LocalityID='" + LocalityID + "',@PageID='" + PageID + "',@PageSize='" + PageSize + "'");
            if (ds.Tables.Count > 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        Project_List.Add(new OxyProjects()
                        {

                            Project_id = ds.Tables[0].Rows[i]["Project_id"].ToString(),
                            Project_Name = ds.Tables[0].Rows[i]["Project_Name"].ToString(),
                            Project_SubType = ds.Tables[0].Rows[i]["Project_SubType"].ToString(),
                            City_Id = ds.Tables[0].Rows[i]["City_Id"].ToString(),
                            Locality_Id = ds.Tables[0].Rows[i]["Locality_Id"].ToString(),
                            Pincode = ds.Tables[0].Rows[i]["Pincode"].ToString(),
                            Longitude = ds.Tables[0].Rows[i]["Longitude"].ToString(),
                            Lattitude = ds.Tables[0].Rows[i]["Lattitude"].ToString(),
                            Site_Address = ds.Tables[0].Rows[i]["Site_Address"].ToString(),
                            Developer_Id = ds.Tables[0].Rows[i]["Developer_Id"].ToString(),
                            Locality = ds.Tables[0].Rows[i]["Locality"].ToString(),
                            City = ds.Tables[0].Rows[i]["City"].ToString(),
                            ProjectLogo = ds.Tables[0].Rows[i]["ProjectLogo"].ToString(),
                            ProjectBanner = ds.Tables[0].Rows[i]["ProjectBanner"].ToString(),
                        });
                    }
                }
            }
            model.Project_List = Project_List;
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        [ValidateInput(false)]
        public ActionResult GeneratePaymentReceipt(string Htmltext, string paymentid)
        {

            byte[] pdf;
            string FilePath = "";
            StringReader sr = new StringReader(Htmltext);
            // PdfContentByte waterMark;
            using (var memoryStream = new MemoryStream())
            {
                var document = new Document(PageSize.A4, 10, 10, 10, 25);
                var writer = PdfWriter.GetInstance(document, memoryStream);

                document.Open();

                XMLWorkerHelper.GetInstance().ParseXHtml(writer, document, sr);
                document.Close();
                pdf = memoryStream.ToArray();
                BaseFont baseFont = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.WINANSI, BaseFont.EMBEDDED);
                //pdf = AddWatermark(pdf, baseFont, "HOME CENTER");
                FilePath = "receipt_" + paymentid + ".pdf";
                string path = System.Web.HttpContext.Current.Server.MapPath("~/PaymentReceipt/");
                System.IO.File.WriteAllBytes(path + FilePath, pdf);
            }

            //DataTable dt = UpdateInspPath(user_id, inspection_id, style_no.Replace(" ", "").Replace("&", "_"));
            return Json(Convert.ToString("PaymentReceipt/" + FilePath), JsonRequestBehavior.AllowGet);
        }

        public ActionResult DeletePaymentReceipt(string FileName)
        {
            string Message = "";
            string path = System.Web.HttpContext.Current.Server.MapPath("~/PaymentReceipt/" + FileName);
            FileInfo file = new FileInfo(path);
            if (file.Exists)//check file exsit or not  
            {
                file.Delete();
                Message = "File deleted successfully";
            }
            else
            {
                Message = FileName + " This file does not exists ";

            }
            return Json(Message, JsonRequestBehavior.AllowGet);
        }

        public string GetFeedChannelID(string ssn)
        {
            if (ssn == "" || ssn == null)
            {
                ssn = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id));
            }
            string FeedChannelID = "";
            //DataSet ds = con.GetRecordWithDataset("exec glivebooks.[dbo].[crm_get_feed_login_details] '','" + ssn + "'");
            DataSet ds = con.GetRecordWithDataset("exec glivebooks.[dbo].[crm_get_feed_login_details] @LoginFeedChannelID='" + ssn + "'");
            if (ds.Tables[0].Rows.Count > 0)
            {
                FeedChannelID = ds.Tables[0].Rows[0]["FeedChannel_ID"].ToString();
            }
            return FeedChannelID;
        }
        //public ActionResult ExotelIntegration()
        //{
        //    var accountSid = "oxyzenhomes1";
        //    var url = "https://api.exotel.com/v2/accounts/" + accountSid + "/campaigns";
        //    var apiKEY = "3a1876f7e9f085850c7619235d3dc4f0d0aecdeac71a5ef6";
        //    var apiTOKEN = "4149738b60a1eeead57f7d53c04314f48c56afb766b09acb";

        //    return Json("", JsonRequestBehavior.AllowGet);
        //}
        private static DateTime Epoch2UTCNow(int epoch)
        {
            return new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds(epoch);
        }
        private static string CalcHMACSHA256Hash(string plaintext, string salt)
        {
            string result = "";
            var enc = Encoding.Default;
            byte[]
            baText2BeHashed = enc.GetBytes(plaintext),
            baSalt = enc.GetBytes(salt);
            System.Security.Cryptography.HMACSHA256 hasher = new HMACSHA256(baSalt);
            byte[] baHashedText = hasher.ComputeHash(baText2BeHashed);
            result = string.Join("", baHashedText.ToList().Select(b => b.ToString("x2")).ToArray());
            return result;
        }
        public ActionResult HousingIntegration(string StartDate, string EndDate, string App_ID, string AppAccountIDHousing, string EntityFeedChannelID, string Mode)
        {
            string FromDate = "";
            string FinalStopDate = "";
            int AccountNumber = 0;
            string Accesstoken = "";
            int Loop = 1;//loop will work on 1 only
            if (Mode == "DateRange")
            {
                FromDate = StartDate;
                FinalStopDate = EndDate;
            }
            else
            {
                DateTime now = DateTime.Now;
                FinalStopDate = now.ToString();
            }
            for (int a = 0; a < 50; a++)
            {
                string FromDateTime = "";
                string ToDateTime = "";
                if (Loop > 0)
                {
                    var fdt = DateTime.Parse(StartDate);
                    string FrDateTime = fdt.ToString("yyyy-MM-dd HH:mm:ss");
                    DataTable dtt = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.OH_Get_App_account @AppID='" + App_ID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@FromDate='" + FrDateTime + "'");
                    if (dtt.Rows.Count > 0)
                    {
                        AccountNumber = int.Parse(dtt.Rows[0]["AccountNumber"].ToString());
                        Accesstoken = dtt.Rows[0]["Accesstoken"].ToString();
                        var s = DateTime.Parse(dtt.Rows[0]["FromDateTime"].ToString());
                        //FromDateTime = s.ToString("MMM dd,yyyy-hh:mm tt");
                        var n = DateTime.Parse(dtt.Rows[0]["ToDateTime"].ToString());
                        ToDateTime = n.ToString("MMM dd,yyyy hh:mm tt");
                        fdt = fdt.AddMinutes(-5);
                        var f = DateTime.Parse(FinalStopDate);
                        if (fdt <= f)
                        {
                            var sd = DateTime.Parse(StartDate);
                            StartDate = sd.ToString("yyyy-MM-dd HH:mm:ss");
                            DateTime dr = DateTime.Parse(StartDate);
                            DateTime unixTime = dr.ToUniversalTime();
                            TimeSpan t = unixTime - new DateTime(1970, 1, 1);
                            int StartDatesecondsSinceEpoch = (int)t.TotalSeconds;
                            var StartTime = StartDatesecondsSinceEpoch.ToString();

                            EndDate = n.ToString("yyyy-MM-dd HH:mm:ss");
                            DateTime Enddr = DateTime.Parse(EndDate);
                            DateTime endunixTime = Enddr.ToUniversalTime();
                            TimeSpan endt = endunixTime - new DateTime(1970, 1, 1);
                            int EndDatesecondsSinceEpoch = (int)endt.TotalSeconds;
                            var endTime = EndDatesecondsSinceEpoch.ToString();

                            TimeSpan ts = DateTime.UtcNow - new DateTime(1970, 1, 1);
                            int secondsSinceEpoch = (int)ts.TotalSeconds;
                            string CurrentTime = secondsSinceEpoch.ToString();

                            try
                            {
                                //string HashCode = CalcHMACSHA256Hash(CurrentTime, "c38e90f9259937406538b0ba65f30004");
                                string HashCode = CalcHMACSHA256Hash(CurrentTime, Accesstoken);
                                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                                // Or multiple options:
                                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls13;
                                using (WebClient client = new WebClient())
                                {
                                    string url = "https://leads.housing.com/api/v0/get-builder-leads?start_date=" + StartTime + "&end_date=" + endTime + "&current_time=" + CurrentTime + "&hash=" + HashCode + "&id="+ AccountNumber;
                                    var data = client.DownloadString(url);
                                    var Result = Newtonsoft.Json.JsonConvert.DeserializeObject<List<housing_datalist>>(data);

                                    //con.InsertUpdateCommand("insert into glivebooks.dbo.Housing_com_Webhook values('" + data + "',getdate())");
                                    //var Result = rec.data;
                                    StartDate = n.ToString();
                                    for (int h = 0; h < Result.Count; h++)
                                    {
                                        //if (Result[h].flat_id != null && Result[h].project_name !=0 null)
                                        if (Result[h].flat_id != null || Result[h].project_id != null)
                                        {
                                            string AppListingID = Result[h].flat_id.ToString();
                                            string AppProjectName = Result[h].project_name;
                                            var Api_ProjectID = Result[h].project_id;
                                            if (Api_ProjectID == null)
                                            {
                                                Api_ProjectID = "";
                                            }
                                            if (AppListingID == null)
                                            {
                                                AppListingID = "";
                                            }
                                            if (AppProjectName == null)
                                            {
                                                AppProjectName = "";
                                            }
                                            string AppProjectCity = Result[h].city_name;
                                            string AppProjectLocality = Result[h].locality_name;
                                            DataTable dtH = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.[OH_Get_Lead_App_Project] @Action='GetProject',@AppAccountID='" + AppAccountIDHousing + "',@AppListingID='" + AppListingID + "',@AppProjectID='" + Api_ProjectID + "',@AppProjectName='" + AppProjectName + @"',
                                        @AppProjectCity='" + AppProjectCity + "',@AppProjectLocality='" + AppProjectLocality + "',@AssociateEmailID=''");
                                            for (int p = 0; p < dtH.Rows.Count; p++)
                                            {
                                                string ProjectID = dtH.Rows[0]["Project_ID"].ToString();
                                                string AppProjectID = dtH.Rows[0]["App_ProjectID"].ToString();
                                                string AssociateFeedChannelID = dtH.Rows[0]["AssociateFeedChannelID"].ToString();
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

                                                    string service_type = Result[h].service_type;
                                                    string category_type = Result[h].category_type;
                                                    string locality_name = Result[h].locality_name;
                                                    string city_name = Result[h].city_name;
                                                    string project_name = Result[h].project_name;
                                                    string property_field = "";
                                                    if (Result[h].property_field != null)
                                                    {
                                                        property_field = Result[h].property_field[0];
                                                    }
                                                    //string max_area = "";
                                                    //string min_area = "";
                                                    //if (Result[h].max_area != null)
                                                    //{
                                                    //    max_area = Result[h].max_area.ToString();
                                                    //}
                                                    //if (Result[h].min_area != null)
                                                    //{
                                                    //    min_area = Result[h].min_area.ToString();
                                                    //}
                                                    string max_area = Result[h].max_area;
                                                    string min_area = Result[h].min_area;
                                                    string min_price = Result[h].min_price.ToString();
                                                    string max_price = Result[h].max_price.ToString();
                                                    string message = "service_type:" + service_type + ",category_type:" + category_type + ",locality_name:" + locality_name + ",city_name:" + city_name + ",project_name:" + project_name + ",property_field:" + property_field + ",max_area:" + max_area + ",min_area:" + min_area + ",min_price:" + min_price + ",max_price:" + max_price;

                                                    string Leads_FormNo = Result[h].flat_id.ToString();
                                                    string country_code = Result[h].country_code;
                                                    string email = Result[h].lead_email;
                                                    string full_name = Result[h].lead_name;
                                                    string lead_phone = Result[h].lead_phone;
                                                    string lead_phoneLead = "";
                                                    if (lead_phone != "")
                                                    {
                                                        lead_phoneLead = lead_phone.Replace("+", "");
                                                    }
                                                    var Created_Date2 = Epoch2UTCNow(Result[h].lead_date);
                                                    string timestamp = Created_Date2.ToString("yyyyMMddHHmmss");
                                                    string LeadID = lead_phoneLead + "_" + timestamp;

                                                    string Created_Date = Created_Date2.ToString("yyyy-MM-dd HH:mm:ss");
                                                    dataTable.Rows.Add(ProjectID, Leads_FormNo, LeadID, full_name, country_code, lead_phone, email, "", Created_Date, Created_Date, message, dtH.Rows[0]["SourceType"].ToString(), App_ID, AppProjectID, "", "", "", EntityFeedChannelID, "", AssociateFeedChannelID, "", "");
                                                    try
                                                    {
                                                        int ds = con.ExecuteLeads(dataTable);

                                                    }
                                                    catch (Exception ex)
                                                    {
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    DataTable dtUp = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.[OH_insert_AppAccounts] @Action='Update To Date Time',@AppAccountID='" + AppAccountIDHousing + @"',
                                            @EntityFeedChannelID=0,@App_ID=0,@ToDateTime='" + ToDateTime + "'");
                                    string StopFinal = f.ToString("MMM dd,yyyy");
                                    string StopStartDate = n.ToString("MMM dd,yyyy");
                                    if (StopFinal == StopStartDate)
                                    {
                                        Loop = 0;
                                        a = 49;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                            }
                        }
                        else
                        {
                            Loop = 0;
                            a = 49;
                        }
                    }
                }
            }
            return Json("", JsonRequestBehavior.AllowGet);
        }
        public ActionResult FacebookIntegration(string StartDate, string EndDate, string App_ID, string AppAccountID, string EntityFeedChannelID, string Accesstoken, string Mode)
        {
            string FromDate = "";
            string FinalStopDate = "";
            int Loop = 1;//loop will work on 1 only
            if (Mode == "DateRange")
            {
                FromDate = StartDate;
                FinalStopDate = EndDate;
            }
            else
            {
                DateTime now = DateTime.Now;
                FinalStopDate = now.ToString();
            }
            for (int a = 0; a < 50; a++)
            {
                var setn = "";
                var setf = "";
                var sets = "";
                string FromDateTime = "";
                string ToDateTime = "";
                if (Loop > 0)
                {
                    var fdt = DateTime.Parse(StartDate);
                    string FrDateTime = fdt.ToString("yyyy-MM-dd HH:mm:ss");
                    DataTable dtt = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.OH_Get_App_account @AppID='" + App_ID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@FromDate='" + FrDateTime + "'");
                    if (dtt.Rows.Count > 0)
                    {
                        for (int i = 0; i < dtt.Rows.Count; i++)
                        {
                            if (dtt.Rows[i]["Active"].ToString() == "True")
                            {
                                AppAccountID = dtt.Rows[i]["AppAccountID"].ToString();
                                Accesstoken = dtt.Rows[i]["Accesstoken"].ToString();
                                var sd = DateTime.Parse(dtt.Rows[i]["FromDateTime"].ToString());
                                //FromDateTime = s.ToString("MMM dd,yyyy-hh:mm tt");
                                var n = DateTime.Parse(dtt.Rows[i]["ToDateTime"].ToString());
                                ToDateTime = n.ToString("MMM dd,yyyy hh:mm tt");
                                fdt = fdt.AddMinutes(-15);
                                var f = DateTime.Parse(FinalStopDate);
                                if (fdt <= f)
                                {
                                    string getn = n.ToString("MMM dd,yyyy");
                                    string getf = f.ToString("MMM dd,yyyy");
                                    setn = getn;
                                    setf = getf;

                                    sets = n.ToString();

                                    var en = DateTime.Parse(EndDate);

                                    EndDate = en.ToString("yyyy-MM-dd");
                                    DateTime Enddr = DateTime.Parse(EndDate);

                                    var st = DateTime.Parse(StartDate);
                                    StartDate = st.ToString("yyyy-MM-dd HH:mm:ss");
                                    DateTime dr = DateTime.Parse(StartDate);
                                    DateTime unixTime = dr.ToUniversalTime();
                                    TimeSpan t = unixTime - new DateTime(1970, 1, 1);
                                    int StartDatesecondsSinceEpoch = (int)t.TotalSeconds;
                                    string ADID = string.Empty;
                                    string PrevADID = string.Empty;
                                    //EndDate = n.ToString("yyyy-MM-dd HH:mm:ss");
                                    //DateTime Enddr = DateTime.Parse(EndDate);
                                    //DateTime endunixTime = Enddr.ToUniversalTime();
                                    //TimeSpan endt = endunixTime - new DateTime(1970, 1, 1);
                                    //int EndDatesecondsSinceEpoch = (int)endt.TotalSeconds;
                                    try
                                    {
                                        DataTable dt = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.[OH_Get_Lead_App_Project] @Action='GetAllProjects',@AppAccountID='" + AppAccountID + "'");
                                        for (int s = 0; s < dt.Rows.Count; s++)
                                        {
                                            try
                                            {
                                                string Leads_FormNo = dt.Rows[s]["App_ProjectId"].ToString();
                                                string url = "https://graph.facebook.com/v11.0/" + Leads_FormNo + "/leads?filtering=[{'field':'time_created','operator':'GREATER_THAN','value':" + StartDatesecondsSinceEpoch + "}]&fields=id,created_time,ad_id,adset_id,campaign_id,field_data&access_token=" + Accesstoken;
                                                int count = 0;
                                                for (int fi = 0; fi == count; fi++)
                                                {
                                                    using (WebClient client = new WebClient())
                                                    {

                                                        NameValueCollection vals = new NameValueCollection();

                                                        //client.Headers.Add("user-agent", "ASP.NET WebClient");
                                                        client.Proxy.Credentials = System.Net.CredentialCache.DefaultCredentials;
                                                        //string url = "https://graph.facebook.com/v11.0/3017068055282304/leads?filtering=[{'field':'time_created','operator':'GREATER_THAN','value':1611573145}]&access_token=EAAXsxWkjVWkBAFkAEXy6qLunE8IKK38VHkIo3kEqTKXPcPErUAjQ5oMJ9oXnwl0e1G0GCN959ZAqmx0oYJAKf9FkXCWR2DXW4seYVErR3J4V5eQbzNaSsdKUHyTqR9D54CLJeaJmJMnYvpvZBndoXZAvy8YZC0iSACKhLhbHEpDI9ZBNrBNXxGRUKbGyeQU8ZD";

                                                        ServicePointManager.Expect100Continue = true;
                                                        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                                                        var data = client.DownloadString(url);

                                                        var xdoc = Newtonsoft.Json.JsonConvert.DeserializeObject<Dataobject>(data);
                                                        if (xdoc.paging != null)
                                                        {
                                                            var Paging = xdoc.paging;
                                                            if (Paging.next != "undefined" && Paging.next != null)
                                                            {
                                                                url = url.Replace("\u0025", "%");
                                                                url = Paging.next.ToString();
                                                                count++;
                                                            }
                                                        }
                                                        DataTable dataTable = new DataTable();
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

                                                        foreach (var kvp in xdoc.Data)
                                                        {
                                                            string email = "", message = "", full_name = "", city = "", phone_number = "", FacebookUserID = "";
                                                            FacebookUserID = kvp.id;

                                                            foreach (var item in kvp.field_data)
                                                            {
                                                                if (item.name == "email")
                                                                {
                                                                    email = item.values.ToString().Replace("[", "").Replace("]", "").Replace(System.Environment.NewLine, "").Replace("\"", string.Empty).TrimStart().TrimEnd();
                                                                }
                                                                else if (item.name == "when_are_you_planning_to_finalize?")
                                                                {
                                                                    message = item.values.ToString().Replace("[", "").Replace("]", "").Replace(System.Environment.NewLine, "").Replace("\"", string.Empty).TrimStart().TrimEnd();
                                                                }
                                                                else if (item.name == "full_name")
                                                                {
                                                                    full_name = item.values.ToString().Replace("[", "").Replace("]", "").Replace(System.Environment.NewLine, "").Replace("\"", string.Empty).TrimStart().TrimEnd();
                                                                }
                                                                else if (item.name == "city")
                                                                {
                                                                    city = item.values.ToString().Replace("[", "").Replace("]", "").Replace(System.Environment.NewLine, "").Replace("\"", string.Empty).TrimStart().TrimEnd();
                                                                }
                                                                else if (item.name == "phone_number")
                                                                {
                                                                    phone_number = item.values.ToString().Replace("[", "").Replace("]", "").Replace(System.Environment.NewLine, "").Replace("\"", string.Empty).TrimStart().TrimEnd();
                                                                }
                                                            }
                                                            var CrD = DateTime.Parse(kvp.created_time);
                                                            string DateCreated = CrD.ToString("yyyy-MM-dd HH:mm:ss");
                                                            ADID = kvp.ad_id;
                                                            //string DateCreated = Datea.ToString("yyyy-MM-dd HH:mm:ss");
                                                            //dataTable.Rows.Add(dt.Rows[s]["Project_id"].ToString(), Leads_FormNo, kvp.id, full_name, phone_number, email, city, kvp.created_time, kvp.created_time, message, "facebook", dtfacebook.Rows[i][0].ToString(), "", "", "", "", dtfacebook.Rows[i][4].ToString(), dtfacebook.Rows[i][2].ToString(), dtfacebook.Rows[i][3].ToString(), FacebookUserID);
                                                            dataTable.Rows.Add(dt.Rows[s]["Project_Id"].ToString(), Leads_FormNo, kvp.id, full_name, "", phone_number, email, city, DateCreated, DateCreated, message, "facebook", App_ID, "", "", "", "", EntityFeedChannelID, FacebookUserID, "0", ADID, "");
                                                            if (PrevADID == "" || PrevADID != ADID)
                                                            {
                                                                PrevADID = ADID;
                                                                FetchAndStoreFacebookData(ADID, EntityFeedChannelID, App_ID, Accesstoken);
                                                            }
                                                            try
                                                            {
                                                                //DataSet ds = con.GetRecordWithDataset("exec oxyzen_homes.dbo.AddLeads @TVP='" + dataTable + "'");
                                                                int ds = con.ExecuteLeads(dataTable);

                                                            }
                                                            catch (Exception ex)
                                                            {
                                                            }
                                                        }
                                                        //                    DataTable dtUp = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.[OH_insert_AppAccounts] @Action='Update To Date Time',@AppAccountID='" + AppAccountID + @"',
                                                        //@EntityFeedChannelID=0,@App_ID=0,@ToDateTime='" + ToDateTime + "'");

                                                    }

                                                }

                                            }
                                            catch (Exception ex)
                                            {
                                            }
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        //Console.WriteLine("something Wrong for" + " facebook leads");
                                        // Console.WriteLine(ex.ToString() + " facebook");
                                        //MyMethod();
                                    }
                                }
                                else
                                {
                                    Loop = 0;
                                    a = 49;
                                }
                            }
                        }
                        string StopFinal = setf.ToString();
                        string StopStartDate = setn.ToString();
                        StartDate = sets.ToString();
                        if (StopFinal == StopStartDate)
                        {
                            Loop = 0;
                            a = 49;
                        }
                    }
                }

            }
            return Json("", JsonRequestBehavior.AllowGet);
        }
        public ActionResult MagicBricksIntegration(string StartDate, string EndDate, string App_ID, string AppAccountID, string EntityFeedChannelID, string Accesstoken, string appurl, string Mode)
        {
            string FromDate = "";
            string FinalStopDate = "";
            int Loop = 1;//loop will work on 1 only
            if (Mode == "DateRange")
            {
                FromDate = StartDate;
                FinalStopDate = EndDate;
            }
            else
            {
                DateTime now = DateTime.Now;
                FinalStopDate = now.ToString();
            }
            for (int a = 0; a < 50; a++)
            {
                string FromDateTime = "";
                string ToDateTime = "";
                if (Loop > 0)
                {
                    var fdt = DateTime.Parse(StartDate);
                    string FrDateTime = fdt.ToString("yyyy-MM-dd HH:mm:ss");
                    DataTable dtt = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.OH_Get_App_account @AppID='" + App_ID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@FromDate='" + FrDateTime + "'");
                    if (dtt.Rows.Count > 0)
                    {
                        var s = DateTime.Parse(dtt.Rows[0]["FromDateTime"].ToString());
                        //FromDateTime = s.ToString("MMM dd,yyyy-hh:mm tt");
                        var n = DateTime.Parse(dtt.Rows[0]["ToDateTime"].ToString());
                        ToDateTime = n.ToString("MMM dd,yyyy hh:mm tt");
                        fdt = fdt.AddMinutes(-5);
                        var f = DateTime.Parse(FinalStopDate);
                        if (fdt <= f)
                        {
                            //var edt = DateTime.Parse(EndDate);
                            //string EndDateTime = edt.ToString("yyyy-MM-dd HH:mm:ss");
                            //EndDate = DateTime.Parse(StartDate).AddDays(5).ToString("yyyyMMdd");
                            string EndDateUrl = n.ToString("yyyyMMdd");
                            var sd = DateTime.Parse(StartDate);
                            string StartDateUrl = sd.ToString("yyyyMMdd");
                            //var ed = DateTime.Parse(EndDate);
                            //EndDate = ed.ToString("yyyyMMdd");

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

                            using (WebClient client = new WebClient())
                            {
                                NameValueCollection vals = new NameValueCollection();

                                vals.Add("xml", "");
                                //client.Headers.Add("user-agent", "ASP.NET WebClient");
                                client.Proxy.Credentials = System.Net.CredentialCache.DefaultCredentials;
                                string url = appurl + "?key=" + Accesstoken + "&startDate=" + StartDateUrl + "&endDate=" + EndDateUrl;
                                string res = "";
                                try
                                {
                                    var data = client.UploadValues(url, vals);
                                    res = System.Text.Encoding.ASCII.GetString(data);

                                    var xdoc = XDocument.Parse(res);
                                    var items = xdoc.Descendants("response").Descendants("leads").Descendants("lead").ToList();
                                    StartDate = n.ToString();
                                    foreach (var kvp in items)
                                    {
                                        var city = kvp.Element("city") != null ? kvp.Element("city").Value : "";
                                        var locality = kvp.Element("locality") != null ? kvp.Element("locality").Value : "";
                                        var pid = kvp.Element("pid") != null ? kvp.Element("pid").Value : "";
                                        var project = kvp.Element("project") != null ? kvp.Element("project").Value : "";

                                        DataTable dtMag = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.[OH_Get_Lead_App_Project] @Action='GetProject',@AppAccountID='" + AppAccountID + "',@AppListingID='" + pid + "',@AppProjectID='" + pid + "',@AppProjectName='" + project + @"',
                                        @AppProjectCity='" + city + "',@AppProjectLocality='" + locality + "',@AssociateEmailID=''");
                                        if (dtMag.Rows.Count > 0)
                                        {
                                            string ProjectID = dtMag.Rows[0]["Project_ID"].ToString();
                                            string AppProjectID = dtMag.Rows[0]["App_ProjectID"].ToString();
                                            string AssociateFeedChannelID = dtMag.Rows[0]["AssociateFeedChannelID"].ToString();
                                            var dt = kvp.Element("dt") != null ? kvp.Element("dt").Value : "";
                                            var email = kvp.Element("email") != null ? kvp.Element("email").Value : "";
                                            var id = kvp.Element("id") != null ? kvp.Element("id").Value : "";
                                            var isd = kvp.Element("isd") != null ? kvp.Element("isd").Value : "";
                                            var loginid = kvp.Element("loginid") != null ? kvp.Element("loginid").Value : "";
                                            var mobile = kvp.Element("mobile") != null ? kvp.Element("mobile").Value : "";
                                            var msg = kvp.Element("msg") != null ? kvp.Element("msg").Value : "";
                                            var name = kvp.Element("name") != null ? kvp.Element("name").Value : "";
                                            var subject = kvp.Element("subject") != null ? kvp.Element("subject").Value : "";
                                            var time = kvp.Element("time") != null ? kvp.Element("time").Value : "";
                                            var tranType = kvp.Element("tranType") != null ? kvp.Element("tranType").Value : "";
                                            var VTime = kvp.Element("VTime") != null ? kvp.Element("VTime").Value : "";
                                            var vdate = kvp.Element("vdate") != null ? kvp.Element("vdate").Value : "";
                                            var address = kvp.Element("address") != null ? kvp.Element("address").Value : "";
                                            //if (isd != "")
                                            //{
                                            //    isd = "+" + isd;
                                            //    //mobile = isd + mobile;
                                            //}
                                            string year = dt != null ? dt.Substring(0, 4) : DateTime.Now.Year.ToString();
                                            string month = dt != null ? dt.Substring(4, 2) : DateTime.Now.Month.ToString();
                                            string day = dt != null ? dt.Substring(6, 2) : DateTime.Now.Day.ToString();
                                            dataTable.Rows.Add(ProjectID, "", id, name, isd,  mobile, email, city, year + "-" + month + "-" + day, year + "-" + month + "-" + day, msg, dtMag.Rows[0]["SourceType"].ToString(), App_ID, pid, "", "", "", EntityFeedChannelID, "", AssociateFeedChannelID, "", "");
                                            //dataTable.Rows.Add(ProjectID, "", id, name, isd, isd + mobile, email, city, year + "-" + month + "-" + day, year + "-" + month + "-" + day, msg, dtMag.Rows[0]["SourceType"].ToString(), App_ID, pid, "", "", "", EntityFeedChannelID, "", AssociateFeedChannelID, "", "");
                                            if (ProjectID != "0")
                                            {
                                                try
                                                {
                                                    //DataSet ds = con.GetRecordWithDataset("exec oxyzen_homes.dbo.AddLeads @TVP='" + dataTable + "'");
                                                    int ds = con.ExecuteLeads(dataTable);

                                                }
                                                catch (Exception ex)
                                                {
                                                }

                                            }
                                        }
                                    }
                                    DataTable dtUp = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.[OH_insert_AppAccounts] @Action='Update To Date Time',@AppAccountID='" + AppAccountID + @"',
                        @EntityFeedChannelID=0,@App_ID=0,@ToDateTime='" + ToDateTime + "'");
                                    string StopFinal = f.ToString("MMM dd,yyyy");
                                    string StopStartDate = n.ToString("MMM dd,yyyy");
                                    if (StopFinal == StopStartDate)
                                    {
                                        Loop = 0;
                                        a = 49;
                                    }
                                }
                                catch (Exception ex)
                                {
                                }
                                //dataTable.Clear();
                            }

                        }
                        else
                        {
                            Loop = 0;
                            a = 49;

                        }
                    }
                }

            }
            return Json("", JsonRequestBehavior.AllowGet);
        }
        public ActionResult AcresIntegration(string StartDate, string EndDate, string App_ID, string AppAccountID, string EntityFeedChannelID, string Login, string Password, string Mode)
        {
            Login = "";
            Password = "";
            string ReturnMsg = "";
            string FromDate = "";
            string FinalStopDate = "";
            int Loop = 1;//loop will work on 1 only
            if (Mode == "DateRange")
            {
                FromDate = StartDate;
                FinalStopDate = EndDate;
            }
            else
            {
                DateTime now = DateTime.Now;
                FinalStopDate = now.ToString();
            }
            for (int a = 0; a < 15; a++)
            {
                string FromDateTime = "";
                string ToDateTime = "";
                string StartNewDate = "";
                if (Loop > 0)
                {
                    var fdt = DateTime.Parse(StartDate);
                    string FrDateTime = fdt.ToString("yyyy-MM-dd HH:mm:ss");
                    DataTable dtt = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.OH_Get_App_account @AppID='" + App_ID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@FromDate='" + FrDateTime + "'");
                    if (dtt.Rows.Count > 0)
                    {
                        for (int i = 0; i < dtt.Rows.Count; i++)
                        {
                            var s = DateTime.Parse(dtt.Rows[i]["FromDateTime"].ToString());
                            //FromDateTime = s.ToString("MMM dd,yyyy-hh:mm tt");
                            var n = DateTime.Parse(dtt.Rows[i]["ToDateTime"].ToString());
                            ToDateTime = n.ToString("MMM dd,yyyy hh:mm tt");
                            StartNewDate = n.ToString();
                            var f = DateTime.Parse(FinalStopDate);
                            if (n <= f)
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

                                using (WebClient client = new WebClient())
                                {
                                    string StartAcredatetime = "";
                                    string EndAcredatetime = "";
                                    NameValueCollection vals = new NameValueCollection();

                                    //client.Headers.Add("user-agent", "ASP.NET WebClient");
                                    client.Proxy.Credentials = System.Net.CredentialCache.DefaultCredentials;

                                    DateTime sDate = Convert.ToDateTime(StartDate);

                                    StartAcredatetime = sDate.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

                                    //StartAcredatetime = sDate.ToString("yyyy-MM-dd H:M:s");
                                    DateTime EDate = Convert.ToDateTime(ToDateTime);
                                    EndAcredatetime = EDate.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

                                    //var mydata = new NameValueCollection();
                                    //mydata.Add("user_name", Login);
                                    //mydata.Add("pswd", Password);
                                    //mydata.Add("start_date", StartAcredatetime);
                                    //mydata.Add("end_date", EndAcredatetime);

                                    //var result = new XElement("query",
                                    //                            mydata.AllKeys.Select(o => new XElement(o, mydata[o]))
                                    //                         );
                                    Login = dtt.Rows[i]["Login"].ToString();
                                    Password = dtt.Rows[i]["Password"].ToString();
                                    vals.Add("xml", "<?xml version='1.0'?><query><user_name>" + Login + "</user_name><pswd>" + Password + "</pswd><start_date>" + StartAcredatetime + "</start_date><end_date>" + EndAcredatetime + "</end_date></query>");
                                    //vals.Add("xml", result.ToString());
                                    client.Headers["User-Agent"] = "Mozilla/4.0 (Compatible; Windows NT 5.1; MSIE 6.0) " +
                                                                        "(compatible; MSIE 6.0; Windows NT 5.1; " +
                                                                        ".NET CLR 1.1.4322; .NET CLR 2.0.50727)";
                                    ServicePointManager.Expect100Continue = true;
                                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                                    var data = client.UploadValues("https://www.99acres.com/99api/v1/getmy99Response/OeAuXClO43hwseaXEQ/uid/", vals);

                                    string res = System.Text.Encoding.ASCII.GetString(data);

                                    HtmlDocument doc = new HtmlDocument();
                                    doc.LoadHtml(res);
                                    String title = (from x in doc.DocumentNode.Descendants()
                                                    where x.Name.ToLower() == "xml"
                                                    && x.Attributes["ActionStatus"] != null

                                                    select x.Attributes["ActionStatus"].Value).FirstOrDefault();
                                    var xdoc = XDocument.Parse(res);
                                    var items = xdoc.Descendants("Resp").ToList();

                                    //string dat = xdoc.DescendantNode.DocumentNode.Descendants("ActionStatus").ToString();
                                    if (title == "false")
                                    {
                                        var Messagedds = xdoc.Descendants("Message").FirstOrDefault().ToString().Replace("<Message>", "").Replace("</Message>", "");
                                        if (Messagedds == "")
                                        {
                                            var rd = DateTime.Parse(StartAcredatetime);
                                            var RdDate = rd.ToString("MMM dd,yyyy hh:mm tt");
                                            ReturnMsg = "Synced upto" + RdDate + ".Try after one hour starting from this date";
                                        }

                                    }
                                    foreach (var kvp in items)
                                    {
                                        var listing = kvp.Descendants("QryDtl").ToList();
                                        string id = listing.Descendants("ProjId") != null ? listing.Descendants("ProjId").FirstOrDefault().ToString().Replace("<ProjId><![CDATA[", "").Replace("]]></ProjId>", "") : "0";
                                        string pid = listing.Descendants("PROPERTY_CODE") != null ? listing.Descendants("PROPERTY_CODE").FirstOrDefault().ToString().Replace("<PROPERTY_CODE><![CDATA[", "").Replace("]]></PROPERTY_CODE>", "") : "";
                                        string SubUserName = listing.Descendants("SubUserName") != null ? listing.Descendants("SubUserName").FirstOrDefault().ToString().Replace("<SubUserName><![CDATA[", "").Replace("]]></SubUserName>", "") : "";
                                        string ProjName = listing.Descendants("ProjName") != null ? listing.Descendants("ProjName").FirstOrDefault().ToString().Replace("<ProjName><![CDATA[", "").Replace("]]></ProjName>", "") : "0";

                                        DataTable dtMag = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.[OH_Get_Lead_App_Project] @Action='GetProject',@AppAccountID='" + AppAccountID + "',@AppListingID='" + pid + "',@AppProjectID='" + id + "',@AppProjectName='" + ProjName + @"',
                                        @AppProjectCity='',@AppProjectLocality='',@AssociateEmailID='" + SubUserName + "'");

                                        if (dtMag.Rows.Count > 0)
                                        {
                                            string ProjectID = dtMag.Rows[0]["Project_ID"].ToString();
                                            string AppProjectID = dtMag.Rows[0]["App_ProjectID"].ToString();
                                            string AssociateFeedChannelID = dtMag.Rows[0]["AssociateFeedChannelID"].ToString();
                                            var contact = kvp.Descendants("CntctDtl").ToList();
                                            string leadid = listing.Attributes("QueryId").FirstOrDefault().ToString().Replace("QueryId=", "").Replace("\"", "");
                                            var address = listing.Descendants("CmpctLabl") != null ? listing.Descendants("CmpctLabl").FirstOrDefault().ToString().Replace("<CmpctLabl><![CDATA[", "").Replace("]]></CmpctLabl>", "") : null;
                                            string city = "";
                                            string dt = listing.Descendants("RcvdOn") != null ? listing.Descendants("RcvdOn").FirstOrDefault().ToString().Replace("<RcvdOn><![CDATA[", "").Replace("]]></RcvdOn>", "") : "0";
                                            string email = contact.Descendants("Email") != null ? contact.Descendants("Email").FirstOrDefault().ToString().Replace("<Email><![CDATA[", "").Replace("]]></Email>", "") : "0";
                                            string isd = kvp.Element("isd") != null ? kvp.Element("isd").ToString().Replace("<isd>", "").Replace("</isd>", "") : "";
                                            string locality = "";
                                            string loginid = "";
                                            string mobile = contact.Descendants("Phone") != null ? contact.Descendants("Phone").FirstOrDefault().ToString().Replace("<Phone><![CDATA[", "").Replace("]]></Phone>", "") : "0";
                                            string msg = listing.Descendants("QryInfo") != null ? listing.Descendants("QryInfo").FirstOrDefault().ToString().Replace("<QryInfo><![CDATA[", "").Replace("]]></QryInfo>", "") : "";
                                            string name = contact.Descendants("Name") != null ? contact.Descendants("Name").FirstOrDefault().ToString().Replace("<Name><![CDATA[", "").Replace("]]></Name>", "") : "0";

                                            dataTable.Rows.Add(ProjectID, "", leadid, name, isd, mobile, email, city, dt, dt, msg, dtMag.Rows[0]["SourceType"].ToString(), App_ID, pid, address, locality, loginid, EntityFeedChannelID, "", AssociateFeedChannelID, "", "");

                                            if (ProjectID != "0")
                                            {
                                                try
                                                {
                                                    int ds = con.ExecuteLeads(dataTable);
                                                }
                                                catch (Exception ex)
                                                {
                                                }
                                            }
                                        }
                                    }
                                    DataTable dtUp = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.[OH_insert_AppAccounts] @Action='Update To Date Time',@AppAccountID='" + AppAccountID + @"',
                        @EntityFeedChannelID=0,@App_ID=0,@ToDateTime='" + ToDateTime + "'");
                                    string StopFinal = f.ToString("MMM dd,yyyy");
                                    string StopStartDate = n.ToString("MMM dd,yyyy");
                                    if (StopFinal == StopStartDate)
                                    {
                                        Loop = 0;
                                        a = 49;
                                    }
                                }
                            }
                            else
                            {
                                Loop = 0;
                                a = 14;
                            }
                        }
                        StartDate = StartNewDate;

                    }
                }
            }
            return Json(ReturnMsg, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> MyOperatorIntegration(string StartDate, string EndDate, string App_ID, string AppAccountID, string EntityFeedChannelID, string Mode)
        {
            string FromDate = "";
            string FinalStopDate = "";
            int Loop = 1;//loop will work on 1 only
            if (Mode == "DateRange")
            {
                FromDate = StartDate;
                FinalStopDate = EndDate;
            }
            else
            {
                DateTime now = DateTime.Now;
                FinalStopDate = now.ToString();
            }
            for (int a = 0; a < 50; a++)
            {
                string FromDateTime = "";
                string ToDateTime = "";
                if (Loop > 0)
                {
                    var fdt = DateTime.Parse(StartDate);
                    string FrDateTime = fdt.ToString("yyyy-MM-dd HH:mm:ss");
                    DataTable dtt = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.OH_Get_App_account @AppID='" + App_ID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@FromDate='" + FrDateTime + "'");
                    if (dtt.Rows.Count > 0)
                    {
                        string Accesstoken = dtt.Rows[0]["Accesstoken"].ToString();
                        var s = DateTime.Parse(dtt.Rows[0]["FromDateTime"].ToString());
                        //FromDateTime = s.ToString("MMM dd,yyyy-hh:mm tt");
                        var n = DateTime.Parse(dtt.Rows[0]["ToDateTime"].ToString());
                        ToDateTime = n.ToString("MMM dd,yyyy hh:mm tt");
                        fdt = fdt.AddMinutes(-5);
                        var f = DateTime.Parse(FinalStopDate);
                        if (fdt <= f)
                        {
                            var sd = DateTime.Parse(StartDate);
                            StartDate = sd.ToString("yyyy-MM-dd HH:mm:ss");
                            DateTime dr = DateTime.Parse(StartDate);
                            DateTime unixTime = dr.ToUniversalTime();
                            TimeSpan t = unixTime - new DateTime(1970, 1, 1);
                            int StartDatesecondsSinceEpoch = (int)t.TotalSeconds;
                            var StartTime = StartDatesecondsSinceEpoch.ToString();

                            EndDate = n.ToString("yyyy-MM-dd HH:mm:ss");
                            DateTime Enddr = DateTime.Parse(EndDate);
                            DateTime endunixTime = Enddr.ToUniversalTime();
                            TimeSpan endt = endunixTime - new DateTime(1970, 1, 1);
                            int EndDatesecondsSinceEpoch = (int)endt.TotalSeconds;
                            var endTime = EndDatesecondsSinceEpoch.ToString();
                            int PageNo = 0;
                            double totalcount = 1;
                            try
                            {
                                for (int i = 0; i <= totalcount; i++)
                                {
                                    using (HttpClient httpClient = new HttpClient())
                                    using (MultipartFormDataContent formDataContent = new MultipartFormDataContent())
                                    {
                                        // Create Form Values
                                        KeyValuePair<string, string>[] keyValuePairs = new[]
                                        {
                                        new KeyValuePair<string, string>("token", Accesstoken),
                                        new KeyValuePair<string, string>("from", StartTime),
                                        new KeyValuePair<string, string>("to", endTime),
                                        new KeyValuePair<string, string>("log_from", PageNo.ToString()),
                                        new KeyValuePair<string, string>("page_size", "50")
                                    };
                                        PageNo = PageNo + 50;

                                        // Loop Each KeyValuePair Item And Add It To The MultipartFormDataContent.
                                        foreach (var keyValuePair in keyValuePairs)
                                        {
                                            formDataContent.Add(new StringContent(keyValuePair.Value), keyValuePair.Key);
                                        }
                                        string url = "https://developers.myoperator.co/search/";
                                        HttpResponseMessage httpResponseMessage = await httpClient.PostAsync(url, formDataContent);

                                        // Check If Successful Or Not.
                                        if (httpResponseMessage.IsSuccessStatusCode)
                                        {
                                            // Return Byte Array To The Caller.
                                            string data = await httpResponseMessage.Content.ReadAsStringAsync();

                                            RootJson myDeserializedClass = JsonConvert.DeserializeObject<RootJson>(data);
                                            double TotalRecordCount = myDeserializedClass.data.total;
                                            if (totalcount == 1)
                                            {
                                                totalcount = TotalRecordCount / 50;

                                            }

                                            StartDate = n.ToString();

                                            var Result = myDeserializedClass.data.hits;
                                            if (Result.Count == 0)
                                            {
                                                break;
                                            }
                                            for (int h = 0; h < Result.Count; h++)
                                            {
                                                if (Result[h]._source.department_id != null)
                                                {
                                                    string AppListingID = Result[h]._source.department_id.ToString();
                                                    if (AppListingID == null)
                                                    {
                                                        AppListingID = "";
                                                    }
                                                    DataTable dtH = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.[OH_Get_Lead_App_Project] @Action='GetProject',@AppAccountID='" + AppAccountID + @"',
                                                @AppListingID='" + AppListingID + @"',@AppProjectID='',@AppProjectName='',
                                                @AppProjectCity='',@AppProjectLocality='',@AssociateEmailID=''");
                                                    for (int p = 0; p < dtH.Rows.Count; p++)
                                                    {
                                                        string ProjectID = dtH.Rows[0]["Project_ID"].ToString();
                                                        string AppProjectID = dtH.Rows[0]["App_ProjectID"].ToString();
                                                        string AssociateFeedChannelID = dtH.Rows[0]["AssociateFeedChannelID"].ToString();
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

                                                            var ob = Result[h]._source;
                                                            string Leads_FormNo = ob.department_id;
                                                            //string LeadID = Result[h].user_id.ToString()+":"+ ob.start_time;
                                                            string LeadID = ob.allcaller_id + ":" + ob.start_time;
                                                            string full_name = "Change Name";
                                                            string country_code = ob.country;
                                                            string lead_phone = ob.caller_number_raw;
                                                            string email = ob.caller_number_raw + "@grapevine.work";
                                                            //string message = "department_id:" + ob.department_id + ",department_name:" + ob.department_name + ",state:" + ob.state;
                                                            string message = "";
                                                            var MediaURL = ob.fileurl;
                                                            //if (MediaURL != "")
                                                            //{
                                                            //HttpWebRequest myHttpWebRequest = (HttpWebRequest)WebRequest.Create("http://app.myoperator.co/audio/bd2f2689a4d2062a7b2b96690c067419d60635cc307a96b5fe1e1d5c513b19f78bf3f5fad3ba7251-v2");
                                                            //myHttpWebRequest.MaximumAutomaticRedirections = 1;
                                                            //myHttpWebRequest.AllowAutoRedirect = true;
                                                            //HttpWebResponse myHttpWebResponse = (HttpWebResponse)myHttpWebRequest.GetResponse();
                                                            //var path = myHttpWebResponse;
                                                            //using (WebClient client = new WebClient())
                                                            //{

                                                            //    var data2 = client.DownloadString(MediaURL);

                                                            //}

                                                            //}
                                                            var Created_Date2 = Epoch2UTCNow(ob.start_time);
                                                            string Created_Date = Created_Date2.ToString("yyyy-MM-dd HH:mm:ss");
                                                            dataTable.Rows.Add(ProjectID, Leads_FormNo, LeadID, full_name, country_code, lead_phone, email, "", Created_Date, Created_Date, message, dtH.Rows[0]["SourceType"].ToString(), App_ID, AppProjectID, "", "", "", EntityFeedChannelID, "", AssociateFeedChannelID, "", MediaURL);
                                                            try
                                                            {
                                                                int ds = con.ExecuteLeads(dataTable);
                                                            }
                                                            catch (Exception ex)
                                                            {
                                                            }
                                                        }
                                                        else
                                                        {
                                                            string x = "";
                                                        }
                                                    }
                                                }
                                            }
                                            DataTable dtUp = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.[OH_insert_AppAccounts] @Action='Update To Date Time',@AppAccountID='" + AppAccountID + @"',
                                                @EntityFeedChannelID=0,@App_ID=0,@ToDateTime='" + ToDateTime + "'");
                                            string StopFinal = f.ToString("MMM dd,yyyy");
                                            string StopStartDate = n.ToString("MMM dd,yyyy");
                                            if (StopFinal == StopStartDate)
                                            {
                                                Loop = 0;
                                                a = 49;
                                            }
                                        }
                                    }
                                }

                            }
                            catch (Exception ex)
                            {
                                Loop = 0;
                                a = 49;
                            }
                        }
                        else
                        {
                            Loop = 0;
                            a = 49;
                        }
                    }
                }
            }
            return Json("", JsonRequestBehavior.AllowGet);
        }
        public ActionResult FacebookCost(string StartDate, string EndDate, string App_ID, string EntityFeedChannelID)
        {
            string FromDate = "";
            string FinalStopDate = "";
            string AppAccountID = "";
            string Accesstoken = "";
            int Loop = 1;//loop will work on 1 only
            DateTime now = DateTime.Now;
            FinalStopDate = now.ToString();
            for (int a = 0; a < 50; a++)
            {
                var setn = "";
                var setf = "";
                var sets = "";
                string FromDateTime = "";
                string ToDateTime = "";
                string LeadID = "";
                var xdocData = "";
                if (Loop > 0)
                {
                    var fdt = DateTime.Parse(StartDate);
                    string FrDateTime = fdt.ToString("yyyy-MM-dd HH:mm:ss");
                    DataTable dtt = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.OH_Get_App_account @AppID='" + App_ID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@FromDate='" + FrDateTime + "'");
                    if (dtt.Rows.Count > 0)
                    {
                        for (int i = 0; i < dtt.Rows.Count; i++)
                        {
                            if (dtt.Rows[i]["Active"].ToString() == "True")
                            {
                                AppAccountID = dtt.Rows[i]["AppAccountID"].ToString();
                                Accesstoken = dtt.Rows[i]["Accesstoken"].ToString();
                                var sd = DateTime.Parse(dtt.Rows[i]["FromDateTime"].ToString());
                                //FromDateTime = s.ToString("MMM dd,yyyy-hh:mm tt");
                                var n = DateTime.Parse(dtt.Rows[i]["ToDateTime"].ToString());
                                ToDateTime = n.ToString("MMM dd,yyyy hh:mm tt");
                                fdt = fdt.AddMinutes(-15);
                                var f = DateTime.Parse(FinalStopDate);
                                if (fdt <= f)
                                {
                                    //string getn = n.ToString("MMM dd,yyyy");
                                    //string getf = f.ToString("MMM dd,yyyy");
                                    //setn = getn;
                                    //setf = getf;
                                    //sets = n.ToString();
                                    //var en = DateTime.Parse(EndDate);
                                    //EndDate = en.ToString("yyyy-MM-dd");
                                    //DateTime Enddr = DateTime.Parse(EndDate);

                                    var st = DateTime.Parse(StartDate);
                                    StartDate = st.ToString("yyyy-MM-dd");
                                    DateTime dr = DateTime.Parse(StartDate);
                                    //DateTime unixTime = dr.ToUniversalTime();
                                    //TimeSpan t = unixTime - new DateTime(1970, 1, 1);
                                    //int StartDatesecondsSinceEpoch = (int)t.TotalSeconds;

                                    DateTime endOfMonth = new DateTime(dr.Year, dr.Month, 1).AddMonths(1).AddDays(-1);
                                    EndDate = endOfMonth.ToString("yyyy-MM-dd");
                                    try
                                    {
                                        using (WebClient client = new WebClient())
                                        {
                                            NameValueCollection vals = new NameValueCollection();
                                            client.Proxy.Credentials = System.Net.CredentialCache.DefaultCredentials;
                                            string url = "https://graph.facebook.com/v16.0/me/adaccounts?access_token=" + Accesstoken;
                                            ServicePointManager.Expect100Continue = true;
                                            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                                            var data = client.DownloadString(url);
                                            var xdoc = Newtonsoft.Json.JsonConvert.DeserializeObject<DataobjectAccount>(data);
                                            
                                            foreach (var db in xdoc.data)
                                            {
                                                try
                                                {
                                                    using (WebClient client1 = new WebClient())
                                                    {
                                                        client1.Proxy.Credentials = System.Net.CredentialCache.DefaultCredentials;
                                                        string url1 = "https://graph.facebook.com/v16.0/act_" + db.account_id 
                                                            + "/insights?level=ad&time_range={'since':'"+ StartDate + "','until':'"+ EndDate + "'}&fields=objective,account_id,ad_id,campaign_id,adset_id,impressions,spend,campaign_name,adset_name,account_name,ad_name,clicks,reach,cpc,cpm,cpp,ctr&access_token=" + Accesstoken;

                                                        var data1 = client.DownloadString(url1);
                                                        var xdoc1 = Newtonsoft.Json.JsonConvert.DeserializeObject<DataobjectAdSpend>(data1);
                                                        con.InsertUpdateCommand("insert into glivebooks.dbo.ExotelWebhookTestData values('" + data1 + "',getdate(),'WhatsAppExpense')");

                                                        foreach (var db1 in xdoc1.data)
                                                        {
                                                            if (db1.objective == "OUTCOME_LEADS" && App_ID=="4")
                                                            {
                                                                try
                                                                {
                                                                    using (WebClient client2 = new WebClient())
                                                                    {
                                                                        client2.Proxy.Credentials = System.Net.CredentialCache.DefaultCredentials;
                                                                        string url2 = "https://graph.facebook.com/v16.0/" + db1.ad_id + "/leads?access_token=" + Accesstoken;

                                                                        var data2 = client.DownloadString(url2);
                                                                        var xdoc2 = Newtonsoft.Json.JsonConvert.DeserializeObject<DataobjectAdSpend>(data2);
                                                                        if (xdoc2.data.Count > 0)
                                                                        {
                                                                            try
                                                                            {
                                                                                using (WebClient client3 = new WebClient())
                                                                                {
                                                                                    client3.Proxy.Credentials = System.Net.CredentialCache.DefaultCredentials;
                                                                                    string url3 = "https://graph.facebook.com/v16.0/" + xdoc2.data[0].id + "?fields=form_id&access_token=" + Accesstoken;
                                                                                    try
                                                                                    {
                                                                                        var data3 = client.DownloadString(url3);
                                                                                        var xdoc3 = Newtonsoft.Json.JsonConvert.DeserializeObject<DataLeadForm>(data3);
                                                                                        if (xdoc3.form_id != null)
                                                                                        {
                                                                                            var AppProjectID = xdoc3.form_id;
                                                                                            DataTable dtds = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.OH_Get_Lead_App_Project @Action='GetProject',@AppID='4',@AppListingID='" + AppProjectID + "'");
                                                                                            if (dtds.Rows.Count > 0)
                                                                                            {
                                                                                                string WorkteamID = dtds.Rows[0]["WorkteamID"].ToString();
                                                                                                string MediaID = dtds.Rows[0]["MediaID"].ToString();
                                                                                                var Results = xdoc1.data.Count;
                                                                                                InsertExpenses(EntityFeedChannelID, AppAccountID, WorkteamID, MediaID, AppProjectID, StartDate, EndDate,
                                                                                                    db1.account_id, db1.account_name, db1.campaign_id, db1.campaign_name, db1.adset_id, db1.adset_name, db1.ad_id, db1.ad_name,
                                                                                                    db1.objective, Results.ToString(), db1.clicks, db1.reach, "", "", db1.cpc, db1.cpm, db1.cpp, db1.ctr, "", "", "", "", "", db1.frequency, "", "", db1.impressions,
                                                                                                    "INR", db1.spend, "", StartDate);
                                                                                            }
                                                                                            
                                                                                        }
                                                                                    }
                                                                                    catch (Exception ex)
                                                                                    {

                                                                                    }
                                                                                }
                                                                            }
                                                                            catch (Exception ex)
                                                                            {

                                                                            }
                                                                        }
                                                                    }
                                                                    //using (WebClient client2 = new WebClient())
                                                                    //{
                                                                    //    client2.Proxy.Credentials = System.Net.CredentialCache.DefaultCredentials;
                                                                    //    string url2 = "https://graph.facebook.com/v15.0/" + db1.ad_id + "/adcreatives?access_token=" + Accesstoken;

                                                                    //    var data2 = client.DownloadString(url2);
                                                                    //    var xdoc2 = Newtonsoft.Json.JsonConvert.DeserializeObject<DataobjectAdSpend>(data2);

                                                                    //    foreach (var db2 in xdoc2.data)
                                                                    //    {
                                                                    //        try
                                                                    //        {
                                                                    //            using (WebClient client3 = new WebClient())
                                                                    //            {
                                                                    //                client3.Proxy.Credentials = System.Net.CredentialCache.DefaultCredentials;
                                                                    //                string url3 = "https://graph.facebook.com/v15.0/" + db2.id + "?fields=object_story_spec&access_token=" + Accesstoken;
                                                                    //                try
                                                                    //                {
                                                                    //                    var data3 = client.DownloadString(url3);
                                                                    //                    var xdoc3 = Newtonsoft.Json.JsonConvert.DeserializeObject<DataLeadForm>(data3);
                                                                    //                    if (xdoc3.object_story_spec != null)
                                                                    //                    {
                                                                    //                        if (xdoc3.object_story_spec.link_data != null)
                                                                    //                        {
                                                                    //                            var AppProjectID = xdoc3.object_story_spec.link_data.call_to_action.value.lead_gen_form_id;
                                                                    //                            DataTable dtds = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.OH_Get_Lead_App_Project @Action='GetProject',@AppID='4',@AppListingID='" + AppProjectID + "'");
                                                                    //                            if (dtds.Rows.Count > 0)
                                                                    //                            {
                                                                    //                                string WorkteamID = dtds.Rows[0]["WorkteamID"].ToString();
                                                                    //                                string MediaID = dtds.Rows[0]["MediaID"].ToString();
                                                                    //                                var Results = xdoc1.data.Count;
                                                                    //                                InsertExpenses(EntityFeedChannelID, AppAccountID, WorkteamID, MediaID, AppProjectID, StartDate, EndDate,
                                                                    //                                    db1.account_id, db1.account_name, db1.campaign_id, db1.campaign_name, db1.adset_id, db1.adset_name, db1.ad_id, db1.ad_name,
                                                                    //                                    db1.objective, Results.ToString(), db1.clicks, db1.reach, "", "", db1.cpc, db1.cpm, db1.cpp, db1.ctr, "", "", "", "", "", db1.frequency, "", "", db1.impressions,
                                                                    //                                    "INR", db1.spend, "", StartDate);
                                                                    //                            }
                                                                    //                        }
                                                                    //                    }
                                                                    //                }
                                                                    //                catch (Exception ex)
                                                                    //                {

                                                                    //                }
                                                                    //            }
                                                                    //        }
                                                                    //        catch (Exception ex)
                                                                    //        {

                                                                    //        }
                                                                    //    }

                                                                    //}
                                                                }
                                                                catch (Exception ex)
                                                                {

                                                                }
                                                            }
                                                            else if (db1.objective == "OUTCOME_SALES" && App_ID == "12")
                                                            {
                                                                //string test= JsonConvert.SerializeObject(db1);
                                                                //con.InsertUpdateCommand("insert into glivebooks.dbo.ExotelWebhookTestData values('" + test + "',getdate(),'WhatsAppExpense')");
                                                                //WriteToFile(test);
                                                                try
                                                                {
                                                                    con.InsertUpdateCommand("insert into glivebooks.dbo.ExotelWebhookTestData values('11',getdate(),'WhatsAppExpense')");

                                                                    DataTable dtw = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.OH_Get_Lead_App_Project @Action='Get Project from ADID', @AppAccountID='" + AppAccountID + "',@ADID='" + db1.ad_id + "'");
                                                                    if (dtw.Rows.Count > 0)
                                                                    {
                                                                        string WorkteamID = dtw.Rows[0]["WorkteamID"].ToString();
                                                                        string MediaID = dtw.Rows[0]["MediaID"].ToString();
                                                                        string AppProjectID = dtw.Rows[0]["App_ProjectID"].ToString();
                                                                        var Results = xdoc1.data.Count;
                                                                        con.InsertUpdateCommand("insert into glivebooks.dbo.ExotelWebhookTestData values('22',getdate(),'WhatsAppExpense')");


                                                                        var execdata = "exec glivebooks.dbo.crm_insert_media_expenses @Action='Insert',@EntityFeedChannelID='" + EntityFeedChannelID + "',@AppAccountID='" + AppAccountID + @"',
                                                                                            @WorkteamID='" + WorkteamID + "',@MediaID='" + MediaID + "',@LeadFormID='" + AppProjectID + "',@fromDate='" + StartDate + "',@Todate='" + EndDate + @"',
                                                                                            @AccountID='" + db1.account_id + "',@AccountName='" + db1.account_name + "',@CampaingID='" + db1.campaign_id + "',@CampaignName='" + db1.campaign_name + @"',
                                                                                            @AdSetID='" + db1.adset_id + "',@AdSetName='" + db1.adset_name + "',@ADID='" + db1.ad_id + "',@AdName='" + db1.ad_name + @"',
                                                                                            @CampaignObjective='" + db1.objective + "',@Results='" + Results.ToString() + "',@LinkClicks='" + db1.clicks + "',@Reach='" + db1.reach + @"',
                                                                                            @Leads='',@MessagingConversation='',@CPC='" + db1.cpc + "',@CPM='" + db1.cpm + "',@CPP='" + db1.cpp + "',@CTR='" + db1.ctr + @"',
                                                                                            @Conversions='',@ConversionValue='',@ConversionProductQuantity='', @ConversionProductValue='',@CostPerConversion='',@Frequency='" + db1.frequency + @"',
                                                                                            @FullViewImpressions='',@FullViewReach='',@Impressions='" + db1.impressions + @"',
                                                                                            @Currency='INR',@Amount='" + db1.spend + "',@UpdatedOn='',@YearMonth='" + StartDate + "'";
                                                                        //con.InsertUpdateCommand("insert into glivebooks.dbo.ExotelWebhookTestData values('" + execdata + "',getdate(),'WhatsAppExpense')");

                                                                        InsertExpenses(EntityFeedChannelID, AppAccountID, WorkteamID, MediaID, AppProjectID, StartDate, EndDate,
                                                                            db1.account_id, db1.account_name, db1.campaign_id, db1.campaign_name, db1.adset_id, db1.adset_name, db1.ad_id, db1.ad_name,
                                                                            db1.objective, Results.ToString(), db1.clicks, db1.reach, "", "", db1.cpc, db1.cpm, db1.cpp, db1.ctr, "", "", "", "", "", "", "", "", db1.impressions,
                                                                            "INR", db1.spend, "", StartDate);
                                                                        //con.InsertUpdateCommand(execdata);
                                                                    }
                                                                }
                                                                catch (Exception ex)
                                                                {
                                                                    con.InsertUpdateCommand("insert into glivebooks.dbo.ExotelWebhookTestData values('" + ex.Message + "',getdate(),'WhatsAppExpense')");
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                                catch (Exception ex)
                                                {

                                                }
                                            }
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                    }
                                }
                                else
                                {
                                    Loop = 0;
                                    a = 49;
                                }
                            }
                        }
                        string StopFinal = setf.ToString();
                        string StopStartDate = setn.ToString();
                        StartDate = sets.ToString();
                        if (StopFinal == StopStartDate)
                        {
                            Loop = 0;
                            a = 49;
                        }
                    }
                }

            }
            return Json("", JsonRequestBehavior.AllowGet);
        }

        public void InsertExpenses(string EntityFeedChannelID,string AppAccountID, string WorkteamID, string MediaID, string LeadFormID, string fromDate,string Todate,
            string AccountID, string AccountName, string CampaingID, string CampaignName, string AdSetID, string AdSetName, string ADID,string AdName,
            string CampaignObjective, string Results, string LinkClicks, string Reach, string Leads, string MessagingConversation, string CPC, string CPM, string CPP, string CTR,
            string Conversions, string ConversionValue, string ConversionProductQuantity, string ConversionProductValue, string CostPerConversion, string Frequency,
            string FullViewImpressions, string FullViewReach, string Impressions, string Currency, string Amount, string UpdatedOn, string YearMonth)
        {
            int i = con.InsertUpdateCommand("exec glivebooks.dbo.crm_insert_media_expenses @Action='Insert',@EntityFeedChannelID='" + EntityFeedChannelID + "',@AppAccountID='"+ AppAccountID + @"',
                            @WorkteamID='" + WorkteamID + "',@MediaID='" + MediaID + "',@LeadFormID='" + LeadFormID + "',@fromDate='" + fromDate + "',@Todate='" + Todate + @"',
                            @AccountID='" + AccountID + "',@AccountName=N'" + AccountName.Replace("'", "''") + "',@CampaingID='" + CampaingID + "',@CampaignName=N'" + CampaignName.Replace("'", "''") + @"',
                            @AdSetID='" + AdSetID + "',@AdSetName=N'" + AdSetName.Replace("'", "''") + "',@ADID='" + ADID + "',@AdName=N'" + AdName.Replace("'", "''") + @"',
                            @CampaignObjective='" + CampaignObjective + "',@Results='" + Results + "',@LinkClicks='" + LinkClicks + "',@Reach='" + Reach + @"',
                            @Leads='" + Leads + "',@MessagingConversation='" + MessagingConversation + "',@CPC='" + CPC + "',@CPM='" + CPM + "',@CPP='" + CPP + "',@CTR='" + CTR + @"',
                            @Conversions='" + Conversions + "',@ConversionValue='" + ConversionValue + "',@ConversionProductQuantity='" + ConversionProductQuantity + @"',
                            @ConversionProductValue='" + ConversionProductValue + "',@CostPerConversion='" + CostPerConversion + "',@Frequency='" + Frequency + @"',
                            @FullViewImpressions='" + FullViewImpressions + "',@FullViewReach='" + FullViewReach + "',@Impressions='" + Impressions + @"',
                            @Currency='" + Currency + "',@Amount='" + Amount + "',@UpdatedOn='" + UpdatedOn + "',@YearMonth='" + YearMonth + "'");
        }
        

        public ActionResult DownLoadFile()
        {
            HttpWebRequest myHttpWebRequest = (HttpWebRequest)WebRequest.Create("http://app.myoperator.co/audio/bd2f2689a4d2062a7b2b96690c067419d60635cc307a96b5fe1e1d5c513b19f78bf3f5fad3ba7251-v2");
            myHttpWebRequest.MaximumAutomaticRedirections = 1;
            myHttpWebRequest.AllowAutoRedirect = true;
            HttpWebResponse myHttpWebResponse = (HttpWebResponse)myHttpWebRequest.GetResponse();
            var path = myHttpWebResponse;
            //WebClient mywebClient = new WebClient();
            //mywebClient.DownloadFile("http://app.myoperator.co/audio/bd2f2689a4d2062a7b2b96690c067419d60635cc307a96b5fe1e1d5c513b19f78bf3f5fad3ba7251-v2", @"bd2f2689a4d2062a7b2b96690c067419d60635cc307a96b5fe1e1d5c513b19f78bf3f5fad3ba7251-v2.mp3");
            return Json(JsonRequestBehavior.AllowGet);
            }
        public async Task<ActionResult> ExotelIntegration(string StartDate, string EndDate, string App_ID,string AppAccountID, string EntityFeedChannelID, string Mode)
        {
            string FromDate = "";
            string FinalStopDate = "";
            int Loop = 1;//loop will work on 1 only
            if (Mode == "DateRange")
            {
                FromDate = StartDate;
                FinalStopDate = EndDate;
            }
            else
            {
                DateTime now = DateTime.Now;
                FinalStopDate = now.ToString();
            }
            for (int a = 0; a < 50; a++)
            {
                string FromDateTime = "";
                string ToDateTime = "";
                string ApiKey = "";
                string ApiToken = "";
                if (Loop > 0)
                {
                    var fdt = DateTime.Parse(StartDate);
                    string FrDateTime = fdt.ToString("yyyy-MM-dd HH:mm:ss");
                    DataTable dtt = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.OH_Get_App_account @AppID='" + App_ID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@FromDate='" + FrDateTime + "'");
                    if (dtt.Rows.Count > 0)
                    {
                        ApiKey = dtt.Rows[0]["Login"].ToString();
                        ApiToken = dtt.Rows[0]["Accesstoken"].ToString();
                        var s = DateTime.Parse(dtt.Rows[0]["FromDateTime"].ToString());
                        //FromDateTime = s.ToString("MMM dd,yyyy-hh:mm tt");
                        var n = DateTime.Parse(dtt.Rows[0]["ToDateTime"].ToString());
                        ToDateTime = n.ToString("MMM dd,yyyy hh:mm tt");
                        fdt = fdt.AddMinutes(-5);
                        var f = DateTime.Parse(FinalStopDate);
                        if (fdt <= f)
                        {
                            var sd = DateTime.Parse(StartDate);
                            StartDate = sd.ToString("yyyy-MM-dd HH:mm:ss");
                            DateTime dr = DateTime.Parse(StartDate);
                            DateTime unixTime = dr.ToUniversalTime();
                            TimeSpan t = unixTime - new DateTime(1970, 1, 1);
                            int StartDatesecondsSinceEpoch = (int)t.TotalSeconds;
                            var StartTime = StartDatesecondsSinceEpoch.ToString();

                            EndDate = n.ToString("yyyy-MM-dd HH:mm:ss");
                            DateTime Enddr = DateTime.Parse(EndDate);
                            DateTime endunixTime = Enddr.ToUniversalTime();
                            TimeSpan endt = endunixTime - new DateTime(1970, 1, 1);
                            int EndDatesecondsSinceEpoch = (int)endt.TotalSeconds;
                            var endTime = EndDatesecondsSinceEpoch.ToString();

                            TimeSpan ts = DateTime.UtcNow - new DateTime(1970, 1, 1);
                            int secondsSinceEpoch = (int)ts.TotalSeconds;
                            string CurrentTime = secondsSinceEpoch.ToString();

                            int PageNo = 0;
                            int totalcount = 1;
                            var url = "/v1/Accounts/oxyzenhomes1/Calls.json?Direction=inbound&PageSize=50";
                            try
                            {
                                for (int i = 1; i == totalcount; i++)
                                {
                                    var data = "";
                                    var MainUrl = "https://api.exotel.com"+url;
                                    var username = dtt.Rows[0]["Login"].ToString();
                                    var password = dtt.Rows[0]["Accesstoken"].ToString();
                                    string encoded = System.Convert.ToBase64String(Encoding.GetEncoding("ISO-8859-1")
                                                                               .GetBytes(username + ":" + password));
                                    var httpWebRequest = (HttpWebRequest)WebRequest.Create(MainUrl);
                                    httpWebRequest.ContentType = "application/json";
                                    httpWebRequest.Accept = "application/json";
                                    httpWebRequest.Headers.Add("Authorization", "Basic " + encoded);
                                    //httpWebRequest.Headers.Add("Authorization: "+ dtt.Rows[i]["Password"].ToString());
                                    httpWebRequest.Method = "GET";
                                    ServicePointManager.Expect100Continue = true;
                                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

                                    var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                                    using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                                    {
                                        data = streamReader.ReadToEnd();
                                    }
                                    var obj = Newtonsoft.Json.JsonConvert.DeserializeObject<ExotelModel>(data);
                                    //PageNo = PageNo + 50;
                                    if (obj.Metadata == null)
                                    {
                                        totalcount = 0;
                                        break;
                                    }
                                    else
                                    {
                                        totalcount = totalcount + 1;
                                    }
                                    url = obj.Metadata.NextPageUri;
                                    var totalrec = obj.Metadata.Total;
                                    double TotalRecordCount =double.Parse(totalrec);
                                    
                                    var Result = obj.Calls;
                                    for (int h = 0; h < Result.Count; h++)
                                    {
                                        if (Result[h].PhoneNumber != null)
                                        {
                                            string AppListingID = Result[h].PhoneNumber.ToString();
                                            if (AppListingID == null)
                                            {
                                                AppListingID = "";
                                            }
                                            string AssociateFeedchannel = _exotel.Get_feedchannel_phone(Result[h].To.ToString());
                                            DataTable dtH = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.[OH_Get_Lead_App_Project] @Action='GetProject',@AppAccountID='" + AppAccountID + @"',
                                                @AppListingID='" + AppListingID + @"',@AppProjectID='',@AppProjectName='',
                                                @AppProjectCity='',@AppProjectLocality='',@AssociateEmailID='',@AssociateFeedchannelID='"+ AssociateFeedchannel + "'");
                                            for (int p = 0; p < dtH.Rows.Count; p++)
                                            {
                                                string ProjectID = dtH.Rows[0]["Project_ID"].ToString();
                                                string AppProjectID = dtH.Rows[0]["App_ProjectID"].ToString();
                                                string AssociateFeedChannelID = dtH.Rows[0]["AssociateFeedChannelID"].ToString();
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

                                                    var ob = Result[h];
                                                    string Leads_FormNo = ob.PhoneNumber;
                                                    string LeadID = ob.Sid;
                                                    string full_name = ob.CallerName;
                                                    if (full_name=="")
                                                    {
                                                        full_name = "Change Name";
                                                    }
                                                    string country_code = "";
                                                    string From = ob.From;
                                                    string res = From.Substring(0, 1);
                                                    if (res == "0") {
                                                        From= From.Remove(0, 1);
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

                                                    }
                                                    catch (Exception ex)
                                                    {
                                                    }
                                                }
                                            }
                                        }
                                    }
                                            
                                }
                                DataTable dtUp = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.[OH_insert_AppAccounts] @Action='Update To Date Time',@AppAccountID='" + AppAccountID + @"',
                                        @EntityFeedChannelID=0,@App_ID=0,@ToDateTime='" + ToDateTime + "'");
                                string StopFinal = f.ToString("MMM dd,yyyy");
                                string StopStartDate = n.ToString("MMM dd,yyyy");
                                StartDate = n.ToString();

                                if (StopFinal == StopStartDate)
                                {
                                    Loop = 0;
                                    a = 49;
                                }
                            }
                            catch (Exception ex)
                            {
                            }
                        }
                        else
                        {
                            Loop = 0;
                            a = 49;
                        }
                    }
                }
            }
            return Json("", JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> ExotelStatusIntegration(string StartDate, string EndDate, string App_ID, string AppAccountID, string EntityFeedChannelID, string Mode)
        {
            var data = "";
            var url = "/v1/Accounts/oxyzenhomes1/Calls/connect?From=08976161987&To=02248964870&CallerId=4df3253cc4f715677f52a91910c516ar&StatusCallbackEvents[0]=terminal&StatusCallbackContentType=application/json&StatusCallback=https://www.grapevine.work/api/MyOperator";

            try
            {

                var MainUrl = "https://api.exotel.com" + url;
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(MainUrl);
                httpWebRequest.Headers.Add("Authorization: Basic M2ExODc2ZjdlOWYwODU4NTBjNzYxOTIzNWQzZGM0ZjBkMGFlY2RlYWM3MWE1ZWY2OjQxNDk3MzhiNjBhMWVlZWFkNTdmN2Q1M2MwNDMxNGY0OGM1NmFmYjc2NmIwOWFjYg==");
                //httpWebRequest.Headers.Add("StatusCallback", "http://grapevine.work/OxyzenCRM/WebhookExotel/exotel-callback");
                //httpWebRequest.Headers.Add("StatusCallback", "http://www.grapevine.work/api/MyOperator/exotel-callback");
                //httpWebRequest.Headers.Add("StatusCallbackEvents[0]","terminal");
                //httpWebRequest.Headers.Add("StatusCallbackContentType:application/json");
                httpWebRequest.Method = "POST";

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    data = streamReader.ReadToEnd();
                }
            }
            catch (Exception ex)
            {

            }
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        //public async Task<ActionResult> WebhookExotel(string StartDate, string EndDate, string App_ID, string AppAccountID, string EntityFeedChannelID, string Mode)
        //{
        //    string FromDate = "";
        //    string FinalStopDate = "";
        //    int Loop = 1;//loop will work on 1 only
        //    if (Mode == "DateRange")
        //    {
        //        FromDate = StartDate;
        //        FinalStopDate = EndDate;
        //    }
        //    else
        //    {
        //        DateTime now = DateTime.Now;
        //        FinalStopDate = now.ToString();
        //    }
        //    for (int a = 0; a < 50; a++)
        //    {
        //        string FromDateTime = "";
        //        string ToDateTime = "";
        //        string ApiKey = "";
        //        string ApiToken = "";
        //        if (Loop > 0)
        //        {
        //            var fdt = DateTime.Parse(StartDate);
        //            string FrDateTime = fdt.ToString("yyyy-MM-dd HH:mm:ss");
        //            DataTable dtt = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.OH_Get_App_account @AppID='" + App_ID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@FromDate='" + FrDateTime + "'");
        //            if (dtt.Rows.Count > 0)
        //            {
        //                ApiKey = dtt.Rows[0]["Login"].ToString();
        //                ApiToken = dtt.Rows[0]["Accesstoken"].ToString();
        //                var s = DateTime.Parse(dtt.Rows[0]["FromDateTime"].ToString());
        //                //FromDateTime = s.ToString("MMM dd,yyyy-hh:mm tt");
        //                var n = DateTime.Parse(dtt.Rows[0]["ToDateTime"].ToString());
        //                ToDateTime = n.ToString("MMM dd,yyyy hh:mm tt");
        //                fdt = fdt.AddMinutes(-5);
        //                var f = DateTime.Parse(FinalStopDate);
        //                if (fdt <= f)
        //                {
        //                    var sd = DateTime.Parse(StartDate);
        //                    StartDate = sd.ToString("yyyy-MM-dd HH:mm:ss");
        //                    DateTime dr = DateTime.Parse(StartDate);
        //                    DateTime unixTime = dr.ToUniversalTime();
        //                    TimeSpan t = unixTime - new DateTime(1970, 1, 1);
        //                    int StartDatesecondsSinceEpoch = (int)t.TotalSeconds;
        //                    var StartTime = StartDatesecondsSinceEpoch.ToString();

        //                    EndDate = n.ToString("yyyy-MM-dd HH:mm:ss");
        //                    DateTime Enddr = DateTime.Parse(EndDate);
        //                    DateTime endunixTime = Enddr.ToUniversalTime();
        //                    TimeSpan endt = endunixTime - new DateTime(1970, 1, 1);
        //                    int EndDatesecondsSinceEpoch = (int)endt.TotalSeconds;
        //                    var endTime = EndDatesecondsSinceEpoch.ToString();

        //                    TimeSpan ts = DateTime.UtcNow - new DateTime(1970, 1, 1);
        //                    int secondsSinceEpoch = (int)ts.TotalSeconds;
        //                    string CurrentTime = secondsSinceEpoch.ToString();

        //                    int PageNo = 0;
        //                    int totalcount = 1;
        //                    var url = "/v1/Accounts/oxyzenhomes1/Calls.json?Direction=inbound&PageSize=50";
        //                    try
        //                    {
        //                        for (int i = 1; i == totalcount; i++)
        //                        {
        //                            var data = "";
        //                            var MainUrl = "https://api.exotel.com" + url;
        //                            var httpWebRequest = (HttpWebRequest)WebRequest.Create(MainUrl);
        //                            httpWebRequest.Headers.Add("Authorization: Basic M2ExODc2ZjdlOWYwODU4NTBjNzYxOTIzNWQzZGM0ZjBkMGFlY2RlYWM3MWE1ZWY2OjQxNDk3MzhiNjBhMWVlZWFkNTdmN2Q1M2MwNDMxNGY0OGM1NmFmYjc2NmIwOWFjYg==");
        //                            httpWebRequest.Headers.Add("StatusCallback", "http://grapevine.work/OxyzenCRM/WebhookExotel/exotel-callback");
        //                            httpWebRequest.Headers.Add("StatusCallbackEvents[0]", "terminal");
        //                            httpWebRequest.Headers.Add("StatusCallbackContentType", "application/json");

        //                            var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
        //                            using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
        //                            {
        //                                data = streamReader.ReadToEnd();
        //                            }
        //                            var obj = Newtonsoft.Json.JsonConvert.DeserializeObject<ExotelModel>(data);
        //                            //PageNo = PageNo + 50;
        //                            if (obj.Metadata == null)
        //                            {
        //                                totalcount = 0;
        //                                break;
        //                            }
        //                            else
        //                            {
        //                                totalcount = totalcount + 1;
        //                            }
        //                            url = obj.Metadata.NextPageUri;
        //                            var totalrec = obj.Metadata.Total;
        //                            double TotalRecordCount = double.Parse(totalrec);

        //                            var Result = obj.Calls;
        //                            StartDate = n.ToString();
        //                            for (int h = 0; h < Result.Count; h++)
        //                            {
        //                                if (Result[h].PhoneNumber != null)
        //                                {
        //                                    string AppListingID = Result[h].PhoneNumber.ToString();
        //                                    if (AppListingID == null)
        //                                    {
        //                                        AppListingID = "";
        //                                    }
        //                                    DataTable dtH = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.[OH_Get_Lead_App_Project] @Action='GetProject',@AppAccountID='" + AppAccountID + @"',
        //                                        @AppListingID='" + AppListingID + @"',@AppProjectID='',@AppProjectName='',
        //                                        @AppProjectCity='',@AppProjectLocality='',@AssociateEmailID=''");
        //                                    for (int p = 0; p < dtH.Rows.Count; p++)
        //                                    {
        //                                        string ProjectID = dtH.Rows[0]["Project_ID"].ToString();
        //                                        string AppProjectID = dtH.Rows[0]["App_ProjectID"].ToString();
        //                                        string AssociateFeedChannelID = dtH.Rows[0]["AssociateFeedChannelID"].ToString();
        //                                        if (ProjectID != "0" && ProjectID != "")
        //                                        {
        //                                            DataTable dataTable = new DataTable("LeadsData");
        //                                            dataTable.Columns.Add("ProjectID", typeof(string));
        //                                            dataTable.Columns.Add("Leadformno", typeof(string));
        //                                            dataTable.Columns.Add("LeadId", typeof(string));
        //                                            dataTable.Columns.Add("fullname", typeof(string));
        //                                            dataTable.Columns.Add("MobileCountryCode", typeof(string));
        //                                            dataTable.Columns.Add("phoneno", typeof(string));
        //                                            dataTable.Columns.Add("email", typeof(string));
        //                                            dataTable.Columns.Add("City", typeof(string));
        //                                            dataTable.Columns.Add("finalizetime", typeof(string));
        //                                            dataTable.Columns.Add("createddate", typeof(string));
        //                                            dataTable.Columns.Add("Message", typeof(string));
        //                                            dataTable.Columns.Add("SourceType", typeof(string));
        //                                            dataTable.Columns.Add("ThirdPartyAppID", typeof(string));
        //                                            dataTable.Columns.Add("ThirdPartyProjectid", typeof(string));
        //                                            dataTable.Columns.Add("Customeraddress", typeof(string));
        //                                            dataTable.Columns.Add("Customerlocality", typeof(string));
        //                                            dataTable.Columns.Add("ThirdPartyLeadAppID", typeof(string));
        //                                            dataTable.Columns.Add("EntityFeedChannelID", typeof(string));
        //                                            dataTable.Columns.Add("FacebookUserID", typeof(string));
        //                                            dataTable.Columns.Add("AssociateFeedChannelID", typeof(string));
        //                                            dataTable.Columns.Add("ADID", typeof(string));
        //                                            dataTable.Columns.Add("MediaURL", typeof(string));

        //                                            var ob = Result[h];
        //                                            string Leads_FormNo = ob.PhoneNumber;
        //                                            string LeadID = ob.Sid;
        //                                            string full_name = ob.CallerName;
        //                                            if (full_name == "")
        //                                            {
        //                                                full_name = "Change Name";
        //                                            }
        //                                            string country_code = "+91";
        //                                            string From = ob.From;
        //                                            string res = From.Substring(0, 1);
        //                                            if (res == "0")
        //                                            {
        //                                                From = From.Remove(0, 1);
        //                                            }
        //                                            string lead_phone = ob.From;
        //                                            string email = From + "@grapevine.work";
        //                                            string message = "";
        //                                            var MediaURL = ob.RecordingUrl;
        //                                            var finalizetime = ob.EndTime;
        //                                            var Created_Date = ob.StartTime;
        //                                            dataTable.Rows.Add(ProjectID, Leads_FormNo, LeadID, full_name, country_code, lead_phone, email, "", finalizetime, Created_Date, message, dtH.Rows[0]["SourceType"].ToString(), App_ID, AppProjectID, "", "", "", EntityFeedChannelID, "", AssociateFeedChannelID, "", MediaURL);
        //                                            try
        //                                            {
        //                                                int ds = con.ExecuteLeads(dataTable);

        //                                            }
        //                                            catch (Exception ex)
        //                                            {
        //                                            }
        //                                        }
        //                                    }
        //                                }
        //                            }

        //                        }
        //                        //DataTable dtUp = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.[OH_insert_AppAccounts] @Action='Update To Date Time',@AppAccountID='" + AppAccountIDHousing + @"',
        //                        //        @EntityFeedChannelID=0,@App_ID=0,@ToDateTime='" + ToDateTime + "'");
        //                        string StopFinal = f.ToString("MMM dd,yyyy");
        //                        string StopStartDate = n.ToString("MMM dd,yyyy");
        //                        if (StopFinal == StopStartDate)
        //                        {
        //                            Loop = 0;
        //                            a = 49;
        //                        }
        //                    }
        //                    catch (Exception ex)
        //                    {
        //                    }
        //                }
        //                else
        //                {
        //                    Loop = 0;
        //                    a = 49;
        //                }
        //            }
        //        }
        //    }
        //    return Json("", JsonRequestBehavior.AllowGet);
        //}

        public ActionResult CheckAcres()
        {

            using (WebClient client = new WebClient())
            {

                NameValueCollection vals = new NameValueCollection();
                vals.Add("xml", "<?xml version='1.0'?><query><user_name>OXYZEN</user_name><pswd>Oxyzen@123</pswd><start_date>2022-04-15 11:09:23</start_date><end_date>2022-04-16 11:09:23</end_date></query>");
                var data = client.UploadValues("https://www.99acres.com/99api/v1/getmy99Response/OeAuXClO43hwseaXEQ/uid/", vals);
                //Console.WriteLine(data + " Thank You!  ");
                string res = System.Text.Encoding.ASCII.GetString(data);
                //Console.WriteLine(":)" + res);
                //Console.ReadLine();
            }
            return Json("", JsonRequestBehavior.AllowGet);
        }

        public ActionResult SyncLeads(string AppAccountID)
        {
            string StartDate = "";
            string EndDate = "";
            string FromDate = "";
            string FinalStopDate = "";

            int AccountNumber = 0;
            string Accesstoken = "";
            int Loop = 1;//loop will work on 1 only

            DateTime now = DateTime.Now;
            FinalStopDate = now.ToString();
            for (int a = 0; a < 50; a++)
            {
                string FromDateTime = "";
                string ToDateTime = "";
                if (Loop > 0)
                {
                    string FrDateTime = "";
                    if (StartDate == "")
                    {
                        FrDateTime = "";
                    }
                    else
                    {
                        var fdt = DateTime.Parse(StartDate);
                        FrDateTime = fdt.ToString("yyyy-MM-dd HH:mm:ss");
                    }
                    DataTable dtt = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.OH_Get_App_account @AppID='0',@EntityFeedChannelID='0',@FromDate='" + FrDateTime + "',@AppAccountID='"+ AppAccountID + "'");
                    if (dtt.Rows.Count > 0)
                    {
                        for (int i = 0; i < dtt.Rows.Count; i++)
                        {
                            if (dtt.Rows[i]["App_ID"].ToString() == "4")
                            {
                                if (AppAccountID == dtt.Rows[i]["AppAccountID"].ToString())
                                {
                                    var sd = DateTime.Parse(dtt.Rows[i]["FromDateTime"].ToString());
                                    //var fdt = DateTime.Parse(dtt.Rows[i]["FromDateTime"].ToString());
                                    StartDate = sd.ToString("yyyy-MM-dd HH:mm:ss");
                                    var n = DateTime.Parse(dtt.Rows[i]["ToDateTime"].ToString());
                                    ToDateTime = n.ToString("MMM dd,yyyy hh:mm tt");
                                    var fdt = DateTime.Parse(StartDate);
                                    fdt = fdt.AddMinutes(-5);
                                    var f = DateTime.Parse(FinalStopDate);
                                    if (fdt <= f)
                                    {
                                        var st = DateTime.Parse(StartDate);
                                        StartDate = st.ToString("yyyy-MM-dd HH:mm:ss");
                                        DateTime dr = DateTime.Parse(StartDate);
                                        DateTime unixTime = dr.ToUniversalTime();
                                        TimeSpan t = unixTime - new DateTime(1970, 1, 1);
                                        int StartDatesecondsSinceEpoch = (int)t.TotalSeconds;

                                        try
                                        {
                                            DataTable dt = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.[OH_Get_Lead_App_Project] @Action='GetAllProjects',@AppAccountID='" + AppAccountID + "'");
                                            for (int s = 0; s < dt.Rows.Count; s++)
                                            {
                                                try
                                                {
                                                    string Leads_FormNo = dt.Rows[s]["App_ProjectId"].ToString();

                                                    using (WebClient client = new WebClient())
                                                    {

                                                        NameValueCollection vals = new NameValueCollection();
                                                        ServicePointManager.Expect100Continue = true;
                                                        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                                                        //client.Headers.Add("user-agent", "ASP.NET WebClient");
                                                        client.Proxy.Credentials = System.Net.CredentialCache.DefaultCredentials;
                                                        string url = "https://graph.facebook.com/v11.0/" + Leads_FormNo + "/leads?filtering=[{'field':'time_created','operator':'GREATER_THAN','value':" + StartDatesecondsSinceEpoch + "}]&access_token=" + dtt.Rows[i]["Accesstoken"].ToString();
                                                        //string url = "https://graph.facebook.com/v11.0/3017068055282304/leads?filtering=[{'field':'time_created','operator':'GREATER_THAN','value':1611573145}]&access_token=EAAXsxWkjVWkBAFkAEXy6qLunE8IKK38VHkIo3kEqTKXPcPErUAjQ5oMJ9oXnwl0e1G0GCN959ZAqmx0oYJAKf9FkXCWR2DXW4seYVErR3J4V5eQbzNaSsdKUHyTqR9D54CLJeaJmJMnYvpvZBndoXZAvy8YZC0iSACKhLhbHEpDI9ZBNrBNXxGRUKbGyeQU8ZD";


                                                        var data = client.DownloadString(url);

                                                        var xdoc = Newtonsoft.Json.JsonConvert.DeserializeObject<Dataobject>(data);
                                                        StartDate = n.ToString();
                                                        DataTable dataTable = new DataTable();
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

                                                        foreach (var kvp in xdoc.Data)
                                                        {
                                                            string email = "", message = "", full_name = "", city = "", phone_number = "", FacebookUserID = "";
                                                            FacebookUserID = kvp.id;

                                                            foreach (var item in kvp.field_data)
                                                            {
                                                                if (item.name == "email")
                                                                {
                                                                    email = item.values.ToString().Replace("[", "").Replace("]", "").Replace(System.Environment.NewLine, "").Replace("\"", string.Empty).TrimStart().TrimEnd();
                                                                }
                                                                else if (item.name == "when_are_you_planning_to_finalize?")
                                                                {
                                                                    message = item.values.ToString().Replace("[", "").Replace("]", "").Replace(System.Environment.NewLine, "").Replace("\"", string.Empty).TrimStart().TrimEnd();
                                                                }
                                                                else if (item.name == "full_name")
                                                                {
                                                                    full_name = item.values.ToString().Replace("[", "").Replace("]", "").Replace(System.Environment.NewLine, "").Replace("\"", string.Empty).TrimStart().TrimEnd();
                                                                }
                                                                else if (item.name == "city")
                                                                {
                                                                    city = item.values.ToString().Replace("[", "").Replace("]", "").Replace(System.Environment.NewLine, "").Replace("\"", string.Empty).TrimStart().TrimEnd();
                                                                }
                                                                else if (item.name == "phone_number")
                                                                {
                                                                    phone_number = item.values.ToString().Replace("[", "").Replace("]", "").Replace(System.Environment.NewLine, "").Replace("\"", string.Empty).TrimStart().TrimEnd();
                                                                }
                                                            }
                                                            var CrD = DateTime.Parse(kvp.created_time);
                                                            string DateCreated = CrD.ToString("yyyy-MM-dd HH:mm:ss");

                                                            string ADID = "";
                                                            //string DateCreated = Datea.ToString("yyyy-MM-dd HH:mm:ss");
                                                            //dataTable.Rows.Add(dt.Rows[s]["Project_id"].ToString(), Leads_FormNo, kvp.id, full_name, phone_number, email, city, kvp.created_time, kvp.created_time, message, "facebook", dtfacebook.Rows[i][0].ToString(), "", "", "", "", dtfacebook.Rows[i][4].ToString(), dtfacebook.Rows[i][2].ToString(), dtfacebook.Rows[i][3].ToString(), FacebookUserID);
                                                            dataTable.Rows.Add(dt.Rows[s]["Project_Id"].ToString(), Leads_FormNo, kvp.id, full_name, "", phone_number, email, city, DateCreated, DateCreated, message, "facebook", dtt.Rows[i]["App_ID"].ToString(), "", "", "", "", dtt.Rows[i]["EntityFeedChannelID"].ToString(), FacebookUserID, "0", ADID,"");
                                                            try
                                                            {
                                                                //DataSet ds = con.GetRecordWithDataset("exec oxyzen_homes.dbo.AddLeads @TVP='" + dataTable + "'");
                                                                int ds = con.ExecuteLeads(dataTable);

                                                            }
                                                            catch (Exception ex)
                                                            {
                                                            }
                                                        }
                                                        DataTable dtUp = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.[OH_insert_AppAccounts] @Action='Update To Date Time',@AppAccountID='" + AppAccountID + @"',
                        @EntityFeedChannelID=0,@App_ID=0,@ToDateTime='" + ToDateTime + "'");

                                                    }


                                                }
                                                catch (Exception ex)
                                                {
                                                }
                                            }
                                            string StopFinal = f.ToString("MMM dd,yyyy");
                                            string StopStartDate = n.ToString("MMM dd,yyyy");
                                            if (StopFinal == StopStartDate)
                                            {
                                                Loop = 0;
                                                a = 49;
                                            }

                                        }
                                        catch (Exception ex)
                                        {
                                            //Console.WriteLine("something Wrong for" + " facebook leads");
                                            // Console.WriteLine(ex.ToString() + " facebook");
                                            //MyMethod();
                                        }
                                    }
                                    else
                                    {
                                        Loop = 0;
                                        a = 49;
                                    }
                                }
                            }

                            else if (dtt.Rows[i]["App_ID"].ToString() == "8")
                            {
                                if (AppAccountID == dtt.Rows[i]["AppAccountID"].ToString())
                                {
                                    AccountNumber = int.Parse(dtt.Rows[i]["AccountNumber"].ToString());
                                    Accesstoken = dtt.Rows[i]["Accesstoken"].ToString();
                                    var s = DateTime.Parse(dtt.Rows[i]["FromDateTime"].ToString());
                                    StartDate = s.ToString("yyyy-MM-dd HH:mm:ss");
                                    var n = DateTime.Parse(dtt.Rows[i]["ToDateTime"].ToString());
                                    ToDateTime = n.ToString("MMM dd,yyyy hh:mm tt");
                                    var fdt = DateTime.Parse(StartDate);
                                    fdt = fdt.AddMinutes(-5);
                                    var f = DateTime.Parse(FinalStopDate);
                                    if (fdt <= f)
                                    {
                                        var sd = DateTime.Parse(StartDate);
                                        StartDate = sd.ToString("yyyy-MM-dd HH:mm:ss");
                                        DateTime dr = DateTime.Parse(StartDate);
                                        DateTime unixTime = dr.ToUniversalTime();
                                        TimeSpan t = unixTime - new DateTime(1970, 1, 1);
                                        int StartDatesecondsSinceEpoch = (int)t.TotalSeconds;
                                        var StartTime = StartDatesecondsSinceEpoch.ToString();

                                        EndDate = n.ToString("yyyy-MM-dd HH:mm:ss");
                                        DateTime Enddr = DateTime.Parse(EndDate);
                                        DateTime endunixTime = Enddr.ToUniversalTime();
                                        TimeSpan endt = endunixTime - new DateTime(1970, 1, 1);
                                        int EndDatesecondsSinceEpoch = (int)endt.TotalSeconds;
                                        var endTime = EndDatesecondsSinceEpoch.ToString();

                                        TimeSpan ts = DateTime.UtcNow - new DateTime(1970, 1, 1);
                                        int secondsSinceEpoch = (int)ts.TotalSeconds;
                                        string CurrentTime = secondsSinceEpoch.ToString();

                                        try
                                        {
                                            string HashCode = CalcHMACSHA256Hash(CurrentTime, Accesstoken);
                                            using (WebClient client = new WebClient())
                                            {
                                                //string url = "https://leads.housing.com/api/v0/get-builder-leads?start_date=" + StartTime + "&end_date=" + endTime + "&current_time=" + CurrentTime + "&hash=" + HashCode + "&id="+ AccountNumber;
                                                string url = "https://pahal.housing.com/api/v0/get-builder-leads?start_date=" + StartTime + "&end_date=" + endTime + "&current_time=" + CurrentTime + "&hash=" + HashCode + "&id="+ AccountNumber;
                                                var data = client.DownloadString(url);
                                                var Result = Newtonsoft.Json.JsonConvert.DeserializeObject<List<housing_datalist>>(data);
                                                //var Result = rec.data;
                                                StartDate = n.ToString();
                                                for (int h = 0; h < Result.Count; h++)
                                                {
                                                    //if (Result[h].flat_id != null && Result[h].project_name != null)
                                                    if (Result[h].flat_id != null || Result[h].project_id != null)
                                                    {
                                                        string AppListingID = Result[h].flat_id.ToString();
                                                        string AppProjectName = Result[h].project_name;
                                                        var Api_ProjectID = Result[h].project_id;
                                                        if (Api_ProjectID == null)
                                                        {
                                                            Api_ProjectID = "";
                                                        }
                                                        if (AppListingID == null)
                                                        {
                                                            AppListingID = "";
                                                        }
                                                        if (AppProjectName == null)
                                                        {
                                                            AppProjectName = "";
                                                        }
                                                        string AppProjectCity = Result[h].city_name;
                                                        string AppProjectLocality = Result[h].locality_name;
                                                        DataTable dtH = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.[OH_Get_Lead_App_Project] @Action='GetProject',@AppAccountID='" + AppAccountID + "',@AppListingID='" + AppListingID + "',@AppProjectID='',@AppProjectName='" + AppProjectName + @"',
                                        @AppProjectCity='" + AppProjectCity + "',@AppProjectLocality='" + AppProjectLocality + "',@AssociateEmailID=''");
                                                        for (int p = 0; p < dtH.Rows.Count; p++)
                                                        {
                                                            string ProjectID = dtH.Rows[0]["Project_ID"].ToString();
                                                            string AppProjectID = dtH.Rows[0]["App_ProjectID"].ToString();
                                                            string AssociateFeedChannelID = dtH.Rows[0]["AssociateFeedChannelID"].ToString();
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

                                                                string service_type = Result[h].service_type;
                                                                string category_type = Result[h].category_type;
                                                                string locality_name = Result[h].locality_name;
                                                                string city_name = Result[h].city_name;
                                                                string project_name = Result[h].project_name;
                                                                string property_field = "";
                                                                if (Result[h].property_field != null)
                                                                {
                                                                    property_field = Result[h].property_field[0];
                                                                }
                                                                string max_area = Result[h].max_area;
                                                                string min_area = Result[h].min_area;
                                                                string min_price = Result[h].min_price.ToString();
                                                                string max_price = Result[h].max_price.ToString();
                                                                string message = "service_type:" + service_type + ",category_type:" + category_type + ",locality_name:" + locality_name + ",city_name:" + city_name + ",project_name:" + project_name + ",property_field:" + property_field + ",max_area:" + max_area + ",min_area:" + min_area + ",min_price:" + min_price + ",max_price:" + max_price;

                                                                string Leads_FormNo = Result[h].flat_id.ToString();
                                                                string country_code = Result[h].country_code;
                                                                string email = Result[h].lead_email;
                                                                string full_name = Result[h].lead_name;
                                                                string lead_date = Result[h].lead_date.ToString();
                                                                string lead_phone = Result[h].lead_phone;
                                                                //string lead_phone = country_code + Result[h].lead_phone;
                                                                string lead_phoneLead = "";
                                                                if (lead_phone != "")
                                                                {
                                                                    lead_phoneLead = lead_phone.Replace("+", "");
                                                                }
                                                                string LeadID = lead_date + lead_phoneLead;
                                                                //DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(epochSeconds);
                                                                var Created_Date2 = Epoch2UTCNow(Result[h].lead_date);
                                                                string Created_Date = Created_Date2.ToString("yyyy-MM-dd HH:mm:ss");
                                                                dataTable.Rows.Add(ProjectID, Leads_FormNo, LeadID, full_name, country_code, lead_phone, email, "", Created_Date, Created_Date, message, dtH.Rows[0]["SourceType"].ToString(), dtt.Rows[i]["App_ID"].ToString(), AppProjectID, "", "", "", dtt.Rows[i]["EntityFeedChannelID"].ToString(), "", AssociateFeedChannelID, "","");
                                                                try
                                                                {
                                                                    int ds = con.ExecuteLeads(dataTable);

                                                                }
                                                                catch (Exception ex)
                                                                {
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                                DataTable dtUp = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.[OH_insert_AppAccounts] @Action='Update To Date Time',@AppAccountID='" + AppAccountID + @"',
                                                @EntityFeedChannelID=0,@App_ID=0,@ToDateTime='" + ToDateTime + "'");
                                                string StopFinal = f.ToString("MMM dd,yyyy");
                                                string StopStartDate = n.ToString("MMM dd,yyyy");
                                                if (StopFinal == StopStartDate)
                                                {
                                                    Loop = 0;
                                                    a = 49;
                                                }
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                        }
                                    }
                                    else
                                    {
                                        Loop = 0;
                                        a = 49;
                                    }
                                }
                            }

                            else if (dtt.Rows[i]["App_ID"].ToString() == "2")
                            {
                                if (AppAccountID == dtt.Rows[i]["AppAccountID"].ToString())
                                {
                                    var s = DateTime.Parse(dtt.Rows[i]["FromDateTime"].ToString());
                                    StartDate = s.ToString("yyyy-MM-dd HH:mm:ss");
                                    var n = DateTime.Parse(dtt.Rows[i]["ToDateTime"].ToString());
                                    ToDateTime = n.ToString("MMM dd,yyyy hh:mm tt");
                                    var fdt = DateTime.Parse(StartDate);
                                    fdt = fdt.AddMinutes(-5);
                                    var f = DateTime.Parse(FinalStopDate);
                                    if (fdt <= f)
                                    {
                                        //var edt = DateTime.Parse(EndDate);
                                        //string EndDateTime = edt.ToString("yyyy-MM-dd HH:mm:ss");
                                        //EndDate = DateTime.Parse(StartDate).AddDays(5).ToString("yyyyMMdd");
                                        string EndDateUrl = n.ToString("yyyyMMdd");
                                        var sd = DateTime.Parse(StartDate);
                                        string StartDateUrl = sd.ToString("yyyyMMdd");
                                        //var ed = DateTime.Parse(EndDate);
                                        //EndDate = ed.ToString("yyyyMMdd");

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

                                        using (WebClient client = new WebClient())
                                        {
                                            NameValueCollection vals = new NameValueCollection();

                                            vals.Add("xml", "");
                                            //client.Headers.Add("user-agent", "ASP.NET WebClient");
                                            client.Proxy.Credentials = System.Net.CredentialCache.DefaultCredentials;
                                            string url = dtt.Rows[i]["appurl"].ToString() + "?key=" + dtt.Rows[i]["Accesstoken"].ToString() + "&startDate=" + StartDateUrl + "&endDate=" + EndDateUrl;
                                            string res = "";
                                            try
                                            {
                                                var data = client.UploadValues(url, vals);
                                                res = System.Text.Encoding.ASCII.GetString(data);

                                                var xdoc = XDocument.Parse(res);
                                                var items = xdoc.Descendants("response").Descendants("leads").Descendants("lead").ToList();
                                                StartDate = n.ToString();
                                                foreach (var kvp in items)
                                                {
                                                    var city = kvp.Element("city") != null ? kvp.Element("city").Value : "";
                                                    var locality = kvp.Element("locality") != null ? kvp.Element("locality").Value : "";
                                                    var pid = kvp.Element("pid") != null ? kvp.Element("pid").Value : "";
                                                    var project = kvp.Element("project") != null ? kvp.Element("project").Value : "";

                                                    DataTable dtMag = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.[OH_Get_Lead_App_Project] @Action='GetProject',@AppAccountID='" + AppAccountID + "',@AppListingID='" + pid + "',@AppProjectID='" + pid + "',@AppProjectName='" + project + @"',
                                        @AppProjectCity='" + city + "',@AppProjectLocality='" + locality + "',@AssociateEmailID=''");
                                                    if (dtMag.Rows.Count > 0)
                                                    {
                                                        string ProjectID = dtMag.Rows[0]["Project_ID"].ToString();
                                                        string AppProjectID = dtMag.Rows[0]["App_ProjectID"].ToString();
                                                        string AssociateFeedChannelID = dtMag.Rows[0]["AssociateFeedChannelID"].ToString();
                                                        var dt = kvp.Element("dt") != null ? kvp.Element("dt").Value : "";
                                                        var email = kvp.Element("email") != null ? kvp.Element("email").Value : "";
                                                        var id = kvp.Element("id") != null ? kvp.Element("id").Value : "";
                                                        var isd = kvp.Element("isd") != null ? kvp.Element("isd").Value : "";
                                                        var loginid = kvp.Element("loginid") != null ? kvp.Element("loginid").Value : "";
                                                        var mobile = kvp.Element("mobile") != null ? kvp.Element("mobile").Value : "";
                                                        var msg = kvp.Element("msg") != null ? kvp.Element("msg").Value : "";
                                                        var name = kvp.Element("name") != null ? kvp.Element("name").Value : "";
                                                        var subject = kvp.Element("subject") != null ? kvp.Element("subject").Value : "";
                                                        var time = kvp.Element("time") != null ? kvp.Element("time").Value : "";
                                                        var tranType = kvp.Element("tranType") != null ? kvp.Element("tranType").Value : "";
                                                        var VTime = kvp.Element("VTime") != null ? kvp.Element("VTime").Value : "";
                                                        var vdate = kvp.Element("vdate") != null ? kvp.Element("vdate").Value : "";
                                                        var address = kvp.Element("address") != null ? kvp.Element("address").Value : "";
                                                        //if (isd != "")
                                                        //{
                                                        //    isd = "+" + isd;
                                                        //    //mobile = isd + mobile;
                                                        //}
                                                        string year = dt != null ? dt.Substring(0, 4) : DateTime.Now.Year.ToString();
                                                        string month = dt != null ? dt.Substring(4, 2) : DateTime.Now.Month.ToString();
                                                        string day = dt != null ? dt.Substring(6, 2) : DateTime.Now.Day.ToString();
                                                        //dataTable.Rows.Add(ProjectID, "", id, name, isd, isd + mobile, email, city, year + "-" + month + "-" + day, year + "-" + month + "-" + day, msg, dtMag.Rows[0]["SourceType"].ToString(), dtt.Rows[i]["App_ID"].ToString(), pid, "", "", "", dtt.Rows[i]["EntityFeedChannelID"].ToString(), "", AssociateFeedChannelID, "","");
                                                        dataTable.Rows.Add(ProjectID, "", id, name, isd, mobile, email, city, year + "-" + month + "-" + day, year + "-" + month + "-" + day, msg, dtMag.Rows[0]["SourceType"].ToString(), dtt.Rows[i]["App_ID"].ToString(), pid, "", "", "", dtt.Rows[i]["EntityFeedChannelID"].ToString(), "", AssociateFeedChannelID, "","");
                                                        if (ProjectID != "0")
                                                        {
                                                            try
                                                            {
                                                                //DataSet ds = con.GetRecordWithDataset("exec oxyzen_homes.dbo.AddLeads @TVP='" + dataTable + "'");
                                                                int ds = con.ExecuteLeads(dataTable);

                                                            }
                                                            catch (Exception ex)
                                                            {
                                                            }

                                                        }
                                                    }
                                                }
                                                DataTable dtUp = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.[OH_insert_AppAccounts] @Action='Update To Date Time',@AppAccountID='" + AppAccountID + @"',
                        @EntityFeedChannelID=0,@App_ID=0,@ToDateTime='" + ToDateTime + "'");
                                                string StopFinal = f.ToString("MMM dd,yyyy");
                                                string StopStartDate = n.ToString("MMM dd,yyyy");
                                                if (StopFinal == StopStartDate)
                                                {
                                                    Loop = 0;
                                                    a = 49;
                                                }
                                            }
                                            catch (Exception ex)
                                            {
                                            }
                                            //dataTable.Clear();
                                        }

                                    }
                                    else
                                    {
                                        Loop = 0;
                                        a = 49;

                                    }
                                }
                            }

                            else if (dtt.Rows[i]["App_ID"].ToString() == "1")
                            {
                                if (AppAccountID == dtt.Rows[i]["AppAccountID"].ToString())
                                {
                                    string ReturnMsg = "";
                                    var s = DateTime.Parse(dtt.Rows[i]["FromDateTime"].ToString());
                                    StartDate = s.ToString("yyyy-MM-dd HH:mm:ss");
                                    var n = DateTime.Parse(dtt.Rows[i]["ToDateTime"].ToString());
                                    ToDateTime = n.ToString("MMM dd,yyyy hh:mm tt");

                                    var f = DateTime.Parse(FinalStopDate);
                                    if (n <= f)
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

                                        using (WebClient client = new WebClient())
                                        {
                                            string StartAcredatetime = "";
                                            string EndAcredatetime = "";
                                            NameValueCollection vals = new NameValueCollection();

                                            //client.Headers.Add("user-agent", "ASP.NET WebClient");
                                            client.Proxy.Credentials = System.Net.CredentialCache.DefaultCredentials;

                                            DateTime sDate = Convert.ToDateTime(StartDate);

                                            StartAcredatetime = sDate.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

                                            //StartAcredatetime = sDate.ToString("yyyy-MM-dd H:M:s");
                                            DateTime EDate = Convert.ToDateTime(ToDateTime);
                                            EndAcredatetime = EDate.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                                            vals.Add("xml", "<?xml version='1.0'?><query><user_name>" + dtt.Rows[i]["Login"].ToString() + "</user_name><pswd>" + dtt.Rows[i]["Password"].ToString() + "</pswd><start_date>" + StartAcredatetime + "</start_date><end_date>" + EndAcredatetime + "</end_date></query>");

                                            client.Headers["User-Agent"] = "Mozilla/4.0 (Compatible; Windows NT 5.1; MSIE 6.0) " +
                                                                                "(compatible; MSIE 6.0; Windows NT 5.1; " +
                                                                                ".NET CLR 1.1.4322; .NET CLR 2.0.50727)";

                                            var data = client.UploadValues("https://www.99acres.com/99api/v1/getmy99Response/OeAuXClO43hwseaXEQ/uid/", vals);

                                            string res = System.Text.Encoding.ASCII.GetString(data);

                                            HtmlDocument doc = new HtmlDocument();
                                            doc.LoadHtml(res);
                                            String title = (from x in doc.DocumentNode.Descendants()
                                                            where x.Name.ToLower() == "xml"
                                                            && x.Attributes["ActionStatus"] != null

                                                            select x.Attributes["ActionStatus"].Value).FirstOrDefault();
                                            var xdoc = XDocument.Parse(res);
                                            var items = xdoc.Descendants("Resp").ToList();
                                            StartDate = n.ToString();
                                            //string dat = xdoc.DescendantNode.DocumentNode.Descendants("ActionStatus").ToString();
                                            if (title == "false")
                                            {
                                                var Messagedds = xdoc.Descendants("Message").FirstOrDefault().ToString().Replace("<Message>", "").Replace("</Message>", "");
                                                if (Messagedds == "")
                                                {
                                                    var rd = DateTime.Parse(StartAcredatetime);
                                                    var RdDate = rd.ToString("MMM dd,yyyy hh:mm tt");
                                                    ReturnMsg = "Synced upto" + RdDate + ".Try after one hour starting from this date";
                                                }

                                            }
                                            foreach (var kvp in items)
                                            {
                                                var listing = kvp.Descendants("QryDtl").ToList();
                                                string id = listing.Descendants("ProjId") != null ? listing.Descendants("ProjId").FirstOrDefault().ToString().Replace("<ProjId><![CDATA[", "").Replace("]]></ProjId>", "") : "0";
                                                string pid = listing.Descendants("PROPERTY_CODE") != null ? listing.Descendants("PROPERTY_CODE").FirstOrDefault().ToString().Replace("<PROPERTY_CODE><![CDATA[", "").Replace("]]></PROPERTY_CODE>", "") : "";
                                                string SubUserName = listing.Descendants("SubUserName") != null ? listing.Descendants("SubUserName").FirstOrDefault().ToString().Replace("<SubUserName><![CDATA[", "").Replace("]]></SubUserName>", "") : "";
                                                string ProjName = listing.Descendants("ProjName") != null ? listing.Descendants("ProjName").FirstOrDefault().ToString().Replace("<ProjName><![CDATA[", "").Replace("]]></ProjName>", "") : "0";

                                                DataTable dtMag = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.[OH_Get_Lead_App_Project] @Action='GetProject',@AppAccountID='" + AppAccountID + "',@AppListingID='" + pid + "',@AppProjectID='" + id + "',@AppProjectName='" + ProjName + @"',
                                        @AppProjectCity='',@AppProjectLocality='',@AssociateEmailID='" + SubUserName + "'");

                                                if (dtMag.Rows.Count > 0)
                                                {
                                                    string ProjectID = dtMag.Rows[0]["Project_ID"].ToString();
                                                    string AppProjectID = dtMag.Rows[0]["App_ProjectID"].ToString();
                                                    string AssociateFeedChannelID = dtMag.Rows[0]["AssociateFeedChannelID"].ToString();
                                                    var contact = kvp.Descendants("CntctDtl").ToList();
                                                    string leadid = listing.Attributes("QueryId").FirstOrDefault().ToString().Replace("QueryId=", "").Replace("\"", "");
                                                    var address = listing.Descendants("CmpctLabl") != null ? listing.Descendants("CmpctLabl").FirstOrDefault().ToString().Replace("<CmpctLabl><![CDATA[", "").Replace("]]></CmpctLabl>", "") : null;
                                                    string city = "";
                                                    string dt = listing.Descendants("RcvdOn") != null ? listing.Descendants("RcvdOn").FirstOrDefault().ToString().Replace("<RcvdOn><![CDATA[", "").Replace("]]></RcvdOn>", "") : "0";
                                                    string email = contact.Descendants("Email") != null ? contact.Descendants("Email").FirstOrDefault().ToString().Replace("<Email><![CDATA[", "").Replace("]]></Email>", "") : "0";
                                                    string isd = kvp.Element("isd") != null ? kvp.Element("isd").ToString().Replace("<isd>", "").Replace("</isd>", "") : "";
                                                    string locality = "";
                                                    string loginid = "";
                                                    string mobile = contact.Descendants("Phone") != null ? contact.Descendants("Phone").FirstOrDefault().ToString().Replace("<Phone><![CDATA[", "").Replace("]]></Phone>", "") : "0";
                                                    string msg = listing.Descendants("QryInfo") != null ? listing.Descendants("QryInfo").FirstOrDefault().ToString().Replace("<QryInfo><![CDATA[", "").Replace("]]></QryInfo>", "") : "";
                                                    string name = contact.Descendants("Name") != null ? contact.Descendants("Name").FirstOrDefault().ToString().Replace("<Name><![CDATA[", "").Replace("]]></Name>", "") : "0";

                                                    dataTable.Rows.Add(ProjectID, "", leadid, name, isd, mobile, email, city, dt, dt, msg, dtMag.Rows[0]["SourceType"].ToString(), dtt.Rows[i]["App_ID"].ToString(), pid, address, locality, loginid, dtt.Rows[i]["EntityFeedChannelID"].ToString(), "", AssociateFeedChannelID, "","");

                                                    if (ProjectID != "0")
                                                    {
                                                        try
                                                        {
                                                            int ds = con.ExecuteLeads(dataTable);
                                                        }
                                                        catch (Exception ex)
                                                        {
                                                        }
                                                    }
                                                }
                                            }
                                            DataTable dtUp = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.[OH_insert_AppAccounts] @Action='Update To Date Time',@AppAccountID='" + AppAccountID + @"',
                        @EntityFeedChannelID=0,@App_ID=0,@ToDateTime='" + ToDateTime + "'");
                                            string StopFinal = f.ToString("MMM dd,yyyy");
                                            string StopStartDate = n.ToString("MMM dd,yyyy");
                                            if (StopFinal == StopStartDate)
                                            {
                                                Loop = 0;
                                                a = 49;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        Loop = 0;
                                        a = 49;
                                    }
                                }
                            }

                            else if (dtt.Rows[i]["App_ID"].ToString() == "10")
                            {
                                if (AppAccountID == dtt.Rows[i]["AppAccountID"].ToString())
                                {
                                    var s = DateTime.Parse(dtt.Rows[i]["FromDateTime"].ToString());
                                    //var fdt = DateTime.Parse(dtt.Rows[i]["FromDateTime"].ToString());
                                    StartDate = s.ToString("yyyy-MM-dd HH:mm:ss");
                                    var n = DateTime.Parse(dtt.Rows[i]["ToDateTime"].ToString());
                                    ToDateTime = n.ToString("MMM dd,yyyy hh:mm tt");
                                    var fdt = DateTime.Parse(StartDate);
                                    fdt = fdt.AddMinutes(-5);
                                    var f = DateTime.Parse(FinalStopDate);
                                    if (fdt <= f)
                                    {
                                        var sd = DateTime.Parse(StartDate);
                                        StartDate = sd.ToString("yyyy-MM-dd HH:mm:ss");
                                        DateTime dr = DateTime.Parse(StartDate);
                                        DateTime unixTime = dr.ToUniversalTime();
                                        TimeSpan t = unixTime - new DateTime(1970, 1, 1);
                                        int StartDatesecondsSinceEpoch = (int)t.TotalSeconds;
                                        var StartTime = StartDatesecondsSinceEpoch.ToString();

                                        EndDate = n.ToString("yyyy-MM-dd HH:mm:ss");
                                        DateTime Enddr = DateTime.Parse(EndDate);
                                        DateTime endunixTime = Enddr.ToUniversalTime();
                                        TimeSpan endt = endunixTime - new DateTime(1970, 1, 1);
                                        int EndDatesecondsSinceEpoch = (int)endt.TotalSeconds;
                                        var endTime = EndDatesecondsSinceEpoch.ToString();

                                        TimeSpan ts = DateTime.UtcNow - new DateTime(1970, 1, 1);
                                        int secondsSinceEpoch = (int)ts.TotalSeconds;
                                        string CurrentTime = secondsSinceEpoch.ToString();

                                        int PageNo = 0;
                                        int totalcount = 1;
                                        var url = "/v1/Accounts/oxyzenhomes1/Calls.json?Direction=inbound&PageSize=50";
                                        try
                                        {
                                            for (int k = 1; k == totalcount; k++)
                                            {
                                                var data = "";
                                                var MainUrl = "https://api.exotel.com" + url;
                                                var username = dtt.Rows[i]["Login"].ToString();
                                                var password = dtt.Rows[i]["Accesstoken"].ToString();
                                                string encoded = System.Convert.ToBase64String(Encoding.GetEncoding("ISO-8859-1")
                                                                               .GetBytes(username + ":" + password));
                                                var httpWebRequest = (HttpWebRequest)WebRequest.Create(MainUrl);
                                                httpWebRequest.ContentType = "application/json";
                                                httpWebRequest.Accept = "application/json";
                                                httpWebRequest.Headers.Add("Authorization", "Basic " + encoded);
                                                //httpWebRequest.Headers.Add("Authorization: " + dtt.Rows[i]["Password"].ToString());
                                                httpWebRequest.Method = "GET";
                                                ServicePointManager.Expect100Continue = true;
                                                ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

                                                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                                                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                                                {
                                                    data = streamReader.ReadToEnd();
                                                }
                                                var obj = Newtonsoft.Json.JsonConvert.DeserializeObject<ExotelModel>(data);
                                                //PageNo = PageNo + 50;
                                                if (obj.Metadata == null)
                                                {
                                                    totalcount = 0;
                                                    break;
                                                }
                                                else
                                                {
                                                    totalcount = totalcount + 1;
                                                }
                                                url = obj.Metadata.NextPageUri;
                                                var totalrec = obj.Metadata.Total;
                                                double TotalRecordCount = double.Parse(totalrec);

                                                var Result = obj.Calls;
                                                for (int h = 0; h < Result.Count; h++)
                                                {
                                                    if (Result[h].PhoneNumber != null)
                                                    {
                                                        string AppListingID = Result[h].PhoneNumber.ToString();
                                                        if (AppListingID == null)
                                                        {
                                                            AppListingID = "";
                                                        }
                                                        DataTable dtH = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.[OH_Get_Lead_App_Project] @Action='GetProject',@AppAccountID='" + AppAccountID + @"',
                                                @AppListingID='" + AppListingID + @"',@AppProjectID='',@AppProjectName='',
                                                @AppProjectCity='',@AppProjectLocality='',@AssociateEmailID=''");
                                                        for (int p = 0; p < dtH.Rows.Count; p++)
                                                        {
                                                            string ProjectID = dtH.Rows[0]["Project_ID"].ToString();
                                                            string AppProjectID = dtH.Rows[0]["App_ProjectID"].ToString();
                                                            string AssociateFeedChannelID = dtH.Rows[0]["AssociateFeedChannelID"].ToString();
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

                                                                var ob = Result[h];
                                                                string Leads_FormNo = ob.PhoneNumber;
                                                                string LeadID = ob.Sid;
                                                                string full_name = ob.CallerName;
                                                                if (full_name == "")
                                                                {
                                                                    full_name = "Change Name";
                                                                }
                                                                string country_code = "";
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
                                                                dataTable.Rows.Add(ProjectID, Leads_FormNo, LeadID, full_name, country_code, lead_phone, email, "", finalizetime, Created_Date, message, dtH.Rows[0]["SourceType"].ToString(), dtt.Rows[i]["App_ID"].ToString(), AppProjectID, "", "", "", dtt.Rows[i]["EntityFeedChannelID"].ToString(), "", AssociateFeedChannelID, "", MediaURL);
                                                                try
                                                                {
                                                                    int ds = con.ExecuteLeads(dataTable);

                                                                }
                                                                catch (Exception ex)
                                                                {
                                                                }
                                                            }
                                                        }
                                                    }
                                                }

                                            }
                                            DataTable dtUp = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.[OH_insert_AppAccounts] @Action='Update To Date Time',@AppAccountID='" + AppAccountID + @"',
                                        @EntityFeedChannelID=0,@App_ID=0,@ToDateTime='" + ToDateTime + "'");
                                            string StopFinal = f.ToString("MMM dd,yyyy");
                                            string StopStartDate = n.ToString("MMM dd,yyyy");
                                            StartDate = n.ToString();

                                            if (StopFinal == StopStartDate)
                                            {
                                                Loop = 0;
                                                a = 49;
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                        }
                                    }
                                    else
                                    {
                                        Loop = 0;
                                        a = 49;
                                    }
                                }
                            }
                        }
                    }
                }

            }
            return Json("", JsonRequestBehavior.AllowGet);
        }
        private DataTable StripEmptyRows(DataTable dt)
        {
            List<int> rowIndexesToBeDeleted = new List<int>();
            int indexCount = 0;
            foreach (var row in dt.Rows)
            {
                var r = (DataRow)row;
                int emptyCount = 0;
                int itemArrayCount = r.ItemArray.Length;
                foreach (var i in r.ItemArray) if (string.IsNullOrWhiteSpace(i.ToString())) emptyCount++;

                if (emptyCount == itemArrayCount) rowIndexesToBeDeleted.Add(indexCount);

                indexCount++;
            }

            int count = 0;
            foreach (var i in rowIndexesToBeDeleted)
            {
                dt.Rows.RemoveAt(i - count);
                count++;
            }

            return dt;

        }
        public ActionResult CreateLeadExcelFile(string file, string File_Name, string EntityFeedChannelID, string WorkteamID,
            string UploadByFeedChannelID,string SessionID,string LeadDataID,string Salutation,string Source)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            System.Data.DataTable dtdata = new System.Data.DataTable();
            System.Data.DataTable dtdataCol = new System.Data.DataTable();
            System.Data.DataTable dtdataColumn = new System.Data.DataTable();
            System.Data.DataTable dtExcelColumn = new System.Data.DataTable();
            
            try
            {
                if (System.IO.File.Exists(file))
                {

                    //OleDbConnection connection = new OleDbConnection((@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + file + ";Extended Properties=\"Excel 12.0 Xml;HDR=YES;IMEX=1;\";"));
                    OleDbConnection connection = new OleDbConnection((@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + file + ";Extended Properties=\"Excel 12.0 Xml;HDR=YES;IMEX=1\";"));
                    //OleDbConnection connection = new OleDbConnection((@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + file + ";Extended Properties='Excel 12.0 xml;HDR=YES;IMEX=1;'"));
                    connection.Open();
                    DataTable sheets = connection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                    string FName = sheets.Rows[0]["TABLE_NAME"].ToString().Replace("'", "");
                    string query = "SELECT * FROM [" + FName + "] WHERE (SELECT COUNT(*) FROM [" + FName + "])>0";
                    var adapter = new OleDbDataAdapter(query, connection);
                    var ds = new DataSet();
                    adapter.Fill(ds, "DtListDetails");
                    //adapter.Fill(ds, "DtOrderDetails").ToString().Replace("#", "");
                    dtdata = ds.Tables["DtListDetails"];
                    if (dtdata.Rows.Count < 1)
                    {
                        actionResult.ErrMsg = "Unable to read file. Please contact to support.";
                    }

                    else
                    {
                        dtdata = StripEmptyRows(dtdata);

                        string errMsg = string.Empty;
                        string userMsg = string.Empty;
                       
                        string xmlfile = JsonHelper.ConvertDatatableToXML(dtdata);

                        crm_insert_lead_upload("Insert data", EntityFeedChannelID, WorkteamID, File_Name, UploadByFeedChannelID,
             SessionID, LeadDataID, Salutation, "", "", "", "", Source, xmlfile);


                        DataTable dt = new DataTable();

                        actionResult.ErrMsg = errMsg;
                        actionResult.ErrMsgType = ErrMsgType.success;
                        actionResult.success = true;

                        var jsonData = JsonHelper.ConvertDataTableToJsonString(dt);
                        actionResult.result.Add(jsonData);


                    }
                }
                var result = new { ActionResult = actionResult };
                var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                //co.LogException("UploadExcel(ConvertExcelToDatatable)", "IMPORTORDER", io.User_ID, ex.Message);
                actionResult.ErrMsg = ex.Message;
                //actionResult.ErrMsgType = ErrMsgType.danger;
                actionResult.success = false;
                var result = new { ActionResult = actionResult };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }
        
        public string FormatAmount(double Amount)
        {
            string FormatedAmount = "";
            DataTable ds = con.GetRecordWithDataTable("select dbo.FormatAmount('" + Amount + "','en-IN','yes')");
            if (ds.Rows.Count > 0)
            {
                for (int i = 0; i < ds.Rows.Count; i++)
                {
                    FormatedAmount = ds.Rows[0][0].ToString();
                }
            }
            return FormatedAmount;
        }
        public ActionResult Sale_Bill_Invoice(string EntityFeedChannelID, string BillNumber, string getCommissionLedgerID)
        {
            double TotalTaxAmount = 0;
            double TotalAmount = 0;
            double AmountDirections = 0;
            double TotalTaxPercentage = 0;
            string LoginFeedChannelID = "0";
            string EntityFromFeedChannelID = "";
            string ToFeedChannelID = "";
            int LineNo = 0;
            int TotalInQty = 0;
            int TotalOutQty = 0;
            double TotalInAmount = 0;
            double TotalOutAMount = 0;
            VaucherPrint transacrion = new VaucherPrint();
            List<VaucherPrint> hk_transactions = new List<VaucherPrint>();
            List<VaucherPrint> hk_transaction_ledger = new List<VaucherPrint>();
            List<VaucherPrint> DueDatesList = new List<VaucherPrint>();
            List<VaucherPrint> PaymentTermsDetailsLines = new List<VaucherPrint>();
            List<VaucherPrint> DimensionValues = new List<VaucherPrint>();
            List<VaucherPrint> PaymentDetails = new List<VaucherPrint>();
            //List<VaucherPrint> GstLines = new List<VaucherPrint>();
            List<VaucherPrint> ItemLine = new List<VaucherPrint>();
            List<VaucherPrint> DimensionLines = new List<VaucherPrint>();
            InvoiceBill Invoice = new InvoiceBill();
            List<InvoiceBill> Billdata = new List<InvoiceBill>();
            List<InvoiceBill> BillData2 = new List<InvoiceBill>();
            List<GSTInvoiceBill> GstLines = new List<GSTInvoiceBill>();
            List<GSTInvoiceBill> GstLines2 = new List<GSTInvoiceBill>();
            List<BankDetail> BankDetail = new List<BankDetail>();

            string TransactionPrintID = "";
            string TransactionType = "";
            string FormattedTtransactionDate = "";
            string FormatTime = "";
            string Mobile = "";
            string Email = "";
            string AmountInWords = "";
            string FromAdressString = "";
            string FeedChannelTitle = "";
            string ToAddress = "";
            string OrderNo = "";
            string OrderDateTime = "";
            string PaymentBankAccountNumber = "";
            string DeliveryNoteNo = "";
            string DeliveryDateTime = "";
            string PartyReferences = "";
            string OtherReferences = "";
            string DispatchDocumentNo = "";
            string DispatchThrough = "";
            string PaymentTermName = "";
            string PaymentChannel = "";
            string FormatOrderDateTime = "";
            string FormatDeliveryDateTime = "";
            string locality_name = "";
            string TermsofDelivery = "";
            string AccountHeadDescription = "";
            string BankCode = "";
            string BankAccountNumber = "";
            string FromAddarCard = "";
            string ToAdharCard = "";
            string FromPancard = "";
            string ToPancard = "";
            string EntityFeedChannel = "";
            string TAmountInWords = "";
            var ssn = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id));
            if (LoginFeedChannelID == null || LoginFeedChannelID == "" || LoginFeedChannelID == " ")
            {
                LoginFeedChannelID = GetFeedChannelID(ssn);
            }
            DataSet ds = con.GetRecordWithDataset("exec glivebooks.dbo.crm_insert_Sales_Commission_bills @Action= 'Get',@EntityFeedChannelID = '" + EntityFeedChannelID + @"',
                @BillNumber='" + BillNumber + @"',@getCommissionLedgerID ='" + getCommissionLedgerID + "'");

            //DataSet ds = con.GetRecordWithDataset("exec glivebooks.dbo.crm_insert_Sales_Commission_bills @Action= 'Get',@EntityFeedChannelID = '94096',@BillNumber ='CB-108723-2022-00001',@getCommissionLedgerID ='0'");
            if (ds.Tables.Count > 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        LineNo = LineNo + 1;
                        var Bill = new InvoiceBill();
                        //Billdata.Add(new InvoiceBill()
                        //{
                        Bill.fbillDateTime = ds.Tables[0].Rows[i]["fbillDateTime"].ToString();
                        Bill.BillNumber = ds.Tables[0].Rows[i]["BillNumber"].ToString();
                        Bill.SalesBillID = ds.Tables[0].Rows[i]["SalesBillID"].ToString();
                        Bill.ItemDescription = ds.Tables[0].Rows[i]["ItemDescription"].ToString();
                        Bill.BillByTitle = ds.Tables[0].Rows[i]["BillByTitle"].ToString();
                        Bill.BillByLogo = ds.Tables[0].Rows[i]["BillByLogo"].ToString();
                        Bill.BillToTitle = ds.Tables[0].Rows[i]["BillToTitle"].ToString();
                        Bill.BilltoLogo = ds.Tables[0].Rows[i]["BilltoLogo"].ToString();
                        Bill.fSalesbillDateTime = ds.Tables[0].Rows[i]["fSalesbillDateTime"].ToString();

                        Bill.BillByCompanyReg = GetCompanyReg(ds.Tables[0].Rows[i]["BillByFeedChannelID"].ToString(), ds.Tables[0].Rows[i]["BillByAddressID"].ToString());
                        Bill.BillByAddress = Get_FeedChannel_Addresses(ds.Tables[0].Rows[i]["BillByFeedChannelID"].ToString(), ds.Tables[0].Rows[i]["BillByAddressID"].ToString());
                        Bill.BilltoCompanyReg = GetCompanyReg(ds.Tables[0].Rows[i]["BillToFeedChannelID"].ToString(), ds.Tables[0].Rows[i]["BillToAddressID"].ToString());
                        Bill.BillToAddress = Get_FeedChannel_Addresses(ds.Tables[0].Rows[i]["BillToFeedChannelID"].ToString(), ds.Tables[0].Rows[i]["BillToAddressID"].ToString());
                        for (int j = 0; j < Bill.BillByCompanyReg.Count; j++)
                        {
                            if (Bill.BillByCompanyReg[j].RegistrationTypeID.ToString() == "GSTIN")
                            {
                                Bill.BillByGST = Bill.BillByCompanyReg[j].RegistrationNumber.ToString();
                            }
                            if (Bill.BillByCompanyReg[j].RegistrationTypeID.ToString() == "PAN")
                            {
                                Bill.BillByPAN = Bill.BillByCompanyReg[j].RegistrationNumber.ToString();
                            }
                        }
                        for (int j = 0; j < Bill.BilltoCompanyReg.Count; j++)
                        {
                            if (Bill.BilltoCompanyReg[j].RegistrationTypeID.ToString() == "GSTIN")
                            {
                                Bill.BillToGST = Bill.BilltoCompanyReg[j].RegistrationNumber.ToString();
                            }
                            if (Bill.BilltoCompanyReg[j].RegistrationTypeID.ToString() == "PAN")
                            {
                                Bill.BillToPAN = Bill.BilltoCompanyReg[j].RegistrationNumber.ToString();
                            }
                        }
                        for (int j = 0; j < Bill.BillByAddress.Count; j++)
                        {
                            Bill.ByAddress = Bill.BillByAddress[j].AddressLine1.ToString() + " " + Bill.BillByAddress[j].AddressLine2.ToString();
                            Bill.ByState_name = Bill.BillByAddress[j].state_name.ToString();
                            Bill.ByPinCode = Bill.BillByAddress[j].PinCode.ToString();
                        }
                        for (int j = 0; j < Bill.BillToAddress.Count; j++)
                        {
                            Bill.ToAddress = Bill.BillToAddress[j].AddressLine1.ToString() + " " + Bill.BillToAddress[j].AddressLine2.ToString();
                            Bill.ToState_name = Bill.BillToAddress[j].state_name.ToString();
                            Bill.ToPinCode = Bill.BillToAddress[j].PinCode.ToString();
                        }
                        Bill.BillToFeedChannelID = ds.Tables[0].Rows[i]["BillToFeedChannelID"].ToString();
                        Bill.BillByFeedChannelID = ds.Tables[0].Rows[i]["BillByFeedChannelID"].ToString();
                        Bill.BillByAddressID = ds.Tables[0].Rows[i]["BillByAddressID"].ToString();
                        Bill.BillToAddressID = ds.Tables[0].Rows[i]["BillToAddressID"].ToString();

                        Bill.Particulars = ds.Tables[0].Rows[i]["Particulars"].ToString();
                        Bill.UnitValue = ds.Tables[0].Rows[i]["UnitValue"].ToString();
                        Bill.PercentageRate = ds.Tables[0].Rows[i]["PercentageRate"].ToString();
                        Bill.fBillLineAmount = ds.Tables[0].Rows[i]["NBillLineAmount"].ToString();

                        Bill.LineNo = LineNo;
                        //});
                        Billdata.Add(Bill);
                    }
                }
                if (ds.Tables[1].Rows.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                    {
                        LineNo = LineNo + 1;
                        GstLines.Add(new GSTInvoiceBill()
                        {
                            TaxCode = ds.Tables[1].Rows[i]["ShortName"].ToString(),
                            HSNSAC = ds.Tables[1].Rows[i]["HSNSAC"].ToString(),
                            TaxComponentType = ds.Tables[1].Rows[i]["TaxComponentType"].ToString(),
                            fsTaxableValue = ds.Tables[1].Rows[i]["fsTaxableValue"].ToString(),
                            TaxPercentage = ds.Tables[1].Rows[i]["TaxPercentage"].ToString(),
                            fsAmount = ds.Tables[1].Rows[i]["fsAmount"].ToString(),
                            fTaxTotal = ds.Tables[1].Rows[i]["fTaxTotal"].ToString(),
                            LineNo = LineNo,
                            index = i,
                        });
                    }
                }
                if (ds.Tables[2].Rows.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[2].Rows.Count; i++)
                    {
                        LineNo = LineNo + 1;
                        GstLines2.Add(new GSTInvoiceBill()
                        {
                            TaxCode = ds.Tables[2].Rows[i]["ShortName"].ToString(),
                            HSNSAC = ds.Tables[2].Rows[i]["HSNSAC"].ToString(),
                            TaxComponentType = ds.Tables[2].Rows[i]["TaxComponentType"].ToString(),
                            fsTaxableValue = ds.Tables[2].Rows[i]["fsTaxableValue"].ToString(),
                            TaxPercentage = ds.Tables[2].Rows[i]["TaxPercentage"].ToString(),
                            fsAmount = ds.Tables[2].Rows[i]["fsAmount"].ToString(),
                            fTaxTotal = ds.Tables[2].Rows[i]["fTaxTotal"].ToString(),
                            LineNo = LineNo,
                            
                        });
                    }
                }
                if (ds.Tables[3].Rows.Count > 0)
                {
                    LineNo = 0;
                    for (int i = 0; i < ds.Tables[3].Rows.Count; i++)
                    {
                        LineNo = LineNo + 1;
                        BillData2.Add(new InvoiceBill()
                        {
                            fNetAmount = ds.Tables[3].Rows[i]["fNetAmount"].ToString(),
                            AmountInwords = ds.Tables[3].Rows[i]["AmountInwords"].ToString(),
                            fbillDateTime = ds.Tables[3].Rows[i]["fBillDateTime"].ToString(),
                            LineNo = LineNo,
                        });
                    }
                }

            }
            DataTable dt = con.GetRecordWithDataTable("exec ode.dbo.[ode_insert_FeedChannel_Bank_Accounts] @Action= 'Get',@FeedChannelID = '"+ Billdata[0].BillByFeedChannelID + "'");
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i <dt.Rows.Count; i++)
                    {
                        BankDetail.Add(new BankDetail()
                        {
                            Account_No = dt.Rows[i]["Account_No"].ToString(),
                            BANK = dt.Rows[i]["BANK"].ToString(),
                            BRANCH = dt.Rows[i]["BRANCH"].ToString(),
                            IFSC = dt.Rows[i]["IFSC"].ToString(),
                        });
                    }
                }
            }

            //hk_transactions.Add(new VaucherPrint()
            //{
            //    //BillBy= BillBy,
            //    TransactionPrintID = TransactionPrintID,
            //    TransactionType = TransactionType,
            //    FormattedTtransactionDate = FormattedTtransactionDate,
            //    FormatTime = FormatTime,
            //    Mobile = Mobile,
            //    Email = Email,
            //    AmountInWords = AmountInWords,
            //    FromAdressString = FromAdressString,
            //    FeedChannelTitle = FeedChannelTitle,
            //    ToAddress = ToAddress,
            //    OrderNo = OrderNo,
            //    OrderDateTime = OrderDateTime,
            //    PaymentBankAccountNumber = PaymentBankAccountNumber,
            //    DeliveryNoteNo = DeliveryNoteNo,
            //    DeliveryDateTime = DeliveryDateTime,
            //    PartyReferences = PartyReferences,
            //    OtherReferences = OtherReferences,
            //    DispatchDocumentNo = DispatchDocumentNo,
            //    DispatchThrough = DispatchThrough,
            //    PaymentTermName = PaymentTermName,
            //    PaymentChannel = PaymentChannel,
            //    FormatOrderDateTime = FormatOrderDateTime,
            //    FormatDeliveryDateTime = FormatDeliveryDateTime,
            //    locality_name = locality_name,
            //    TermsofDelivery = TermsofDelivery,
            //    AccountHeadDescription = AccountHeadDescription,
            //    BankCode = BankCode,
            //    BankAccountNumber = BankAccountNumber,
            //    FromAddarCard = FromAddarCard,
            //    ToAdharCard = ToAdharCard,
            //    FromPancard = FromPancard,
            //    ToPancard = ToPancard,
            //    Title = EntityFeedChannel,
            //    TAmountInWords = TAmountInWords,
            //    TotalTaxPercentage = TotalTaxPercentage.ToString(),
            //    TotalTaxAmounts = FormatAmount(TotalTaxAmount).Replace("Db", "").Replace("Cr", ""),
            //    TotalAmount = FormatAmount(TotalAmount).Replace("Db", "").Replace("Cr", "").ToString(),
            //});

            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/HkReport/CRM"), "TaxVoucher.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            ReportDataSource datasource1 = new ReportDataSource("DataSet1", Billdata);
            ReportDataSource datasource2 = new ReportDataSource("DataSet2", GstLines);
            ReportDataSource datasource4 = new ReportDataSource("DataSet4", GstLines2);
            ReportDataSource datasource3 = new ReportDataSource("DataSet3", BillData2);
            ReportDataSource datasource5 = new ReportDataSource("Bank", BankDetail);
            //string fileName = TransactionType + "Vaucher";
            //fileName = fileName.Trim().ToString();
            Warning[] warnings;
            string[] streamIds;
            string mimeType = string.Empty;
            string encoding = string.Empty;
            string extension = string.Empty;
            //string fileName = "PriceSheet";
            string id = "pdf";
            string Extension = "pdf";
            //string filename = fileName + "." + id;
            string filename = "BillReport" + DateTime.Now.ToString("ddMMyyyyhhmmss") + "." + Extension;

            string RDLCFilesLink = ConfigurationManager.AppSettings["RDLCFilesLink"].ToString();
            extension = id;
            ReportViewer viewer = new ReportViewer();
            viewer.ProcessingMode = ProcessingMode.Local;
            viewer.LocalReport.ReportPath = path;
            viewer.LocalReport.DataSources.Add(datasource1);
            viewer.LocalReport.DataSources.Add(datasource2);
            viewer.LocalReport.DataSources.Add(datasource3);
            viewer.LocalReport.DataSources.Add(datasource4);
            viewer.LocalReport.DataSources.Add(datasource5);
            viewer.LocalReport.EnableExternalImages = true;
            string Path1 = System.Web.HttpContext.Current.Server.MapPath("~/RDLCFiles/");
            byte[] bytes = viewer.LocalReport.Render(id, null, out mimeType, out encoding, out extension, out streamIds, out warnings);
            Path1 = Path1 + filename;
            RDLCFilesLink = RDLCFilesLink + filename;
            System.IO.File.WriteAllBytes(Path1, bytes);
            return Json(RDLCFilesLink, JsonRequestBehavior.AllowGet);
            //return Json("", JsonRequestBehavior.AllowGet);
        }
        public ActionResult Sale_Bill_InvoiceNew(string EntityFeedChannelID, string BillNumber, string getCommissionLedgerID)
        {
            int LineNo = 0;
            string LoginFeedChannelID = "0";

            InvoiceBill Invoice = new InvoiceBill();
            List<InvoiceBill> Billdata = new List<InvoiceBill>();
            List<InvoiceBill> BillData2 = new List<InvoiceBill>();
            List<GSTInvoiceBill> GstLines = new List<GSTInvoiceBill>();
            List<GSTInvoiceBill> GstLines2 = new List<GSTInvoiceBill>();
            List<BankDetail> BankDetail = new List<BankDetail>();

            DataSet ds = con.GetRecordWithDataset("exec glivebooks.dbo.crm_insert_Sales_Commission_bills @Action= 'Get',@EntityFeedChannelID = '" + EntityFeedChannelID + @"',
                @BillNumber='" + BillNumber + @"',@getCommissionLedgerID ='" + getCommissionLedgerID + "'");
            if (ds.Tables.Count > 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        LineNo = LineNo + 1;
                        var Bill = new InvoiceBill();
                        Bill.fbillDateTime = ds.Tables[0].Rows[i]["fbillDateTime"].ToString();
                        Bill.BillNumber = ds.Tables[0].Rows[i]["BillNumber"].ToString();
                        Bill.SalesBillID = ds.Tables[0].Rows[i]["SalesBillID"].ToString();
                        Bill.ItemDescription = ds.Tables[0].Rows[i]["ItemDescription"].ToString();
                        Bill.BillByTitle = ds.Tables[0].Rows[i]["BillByTitle"].ToString();
                        Bill.BillByLogo = ds.Tables[0].Rows[i]["BillByLogo"].ToString();
                        Bill.BillToTitle = ds.Tables[0].Rows[i]["BillToTitle"].ToString();
                        Bill.BilltoLogo = ds.Tables[0].Rows[i]["BilltoLogo"].ToString();
                        Bill.fSalesbillDateTime = ds.Tables[0].Rows[i]["fSalesbillDateTime"].ToString();

                        Bill.BillByCompanyReg = GetCompanyReg(ds.Tables[0].Rows[i]["BillByFeedChannelID"].ToString(), ds.Tables[0].Rows[i]["BillByAddressID"].ToString());
                        Bill.BillByAddress = Get_FeedChannel_Addresses(ds.Tables[0].Rows[i]["BillByFeedChannelID"].ToString(), ds.Tables[0].Rows[i]["BillByAddressID"].ToString());
                        Bill.BilltoCompanyReg = GetCompanyReg(ds.Tables[0].Rows[i]["BillToFeedChannelID"].ToString(), ds.Tables[0].Rows[i]["BillToAddressID"].ToString());
                        Bill.BillToAddress = Get_FeedChannel_Addresses(ds.Tables[0].Rows[i]["BillToFeedChannelID"].ToString(), ds.Tables[0].Rows[i]["BillToAddressID"].ToString());
                        for (int j = 0; j < Bill.BillByCompanyReg.Count; j++)
                        {
                            if (Bill.BillByCompanyReg[j].RegistrationTypeID.ToString() == "GSTIN")
                            {
                                Bill.BillByGST = Bill.BillByCompanyReg[j].RegistrationNumber.ToString();
                            }
                            if (Bill.BillByCompanyReg[j].RegistrationTypeID.ToString() == "PAN")
                            {
                                Bill.BillByPAN = Bill.BillByCompanyReg[j].RegistrationNumber.ToString();
                            }
                        }
                        for (int j = 0; j < Bill.BilltoCompanyReg.Count; j++)
                        {
                            if (Bill.BilltoCompanyReg[j].RegistrationTypeID.ToString() == "GSTIN")
                            {
                                Bill.BillToGST = Bill.BilltoCompanyReg[j].RegistrationNumber.ToString();
                            }
                            if (Bill.BilltoCompanyReg[j].RegistrationTypeID.ToString() == "PAN")
                            {
                                Bill.BillToPAN = Bill.BilltoCompanyReg[j].RegistrationNumber.ToString();
                            }
                        }
                        for (int j = 0; j < Bill.BillByAddress.Count; j++)
                        {
                            Bill.ByAddress = Bill.BillByAddress[j].AddressLine1.ToString() + " " + Bill.BillByAddress[j].AddressLine2.ToString();
                            Bill.ByState_name = Bill.BillByAddress[j].state_name.ToString();
                            Bill.ByPinCode = Bill.BillByAddress[j].PinCode.ToString();
                        }
                        for (int j = 0; j < Bill.BillToAddress.Count; j++)
                        {
                            Bill.ToAddress = Bill.BillToAddress[j].AddressLine1.ToString() + " " + Bill.BillToAddress[j].AddressLine2.ToString();
                            Bill.ToState_name = Bill.BillToAddress[j].state_name.ToString();
                            Bill.ToPinCode = Bill.BillToAddress[j].PinCode.ToString();
                        }
                        Bill.BillToFeedChannelID = ds.Tables[0].Rows[i]["BillToFeedChannelID"].ToString();
                        Bill.BillByFeedChannelID = ds.Tables[0].Rows[i]["BillByFeedChannelID"].ToString();
                        Bill.BillByAddressID = ds.Tables[0].Rows[i]["BillByAddressID"].ToString();
                        Bill.BillToAddressID = ds.Tables[0].Rows[i]["BillToAddressID"].ToString();

                        Bill.Particulars = ds.Tables[0].Rows[i]["Particulars"].ToString();
                        Bill.UnitValue = ds.Tables[0].Rows[i]["UnitValue"].ToString();
                        Bill.PercentageRate = ds.Tables[0].Rows[i]["PercentageRate"].ToString();
                        Bill.fBillLineAmount = ds.Tables[0].Rows[i]["NBillLineAmount"].ToString();

                        Bill.LineNo = LineNo;
                        Billdata.Add(Bill);
                    }
                }
                if (ds.Tables[1].Rows.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                    {
                        LineNo = LineNo + 1;
                        GstLines.Add(new GSTInvoiceBill()
                        {
                            TaxCode = ds.Tables[1].Rows[i]["ShortName"].ToString(),
                            HSNSAC = ds.Tables[1].Rows[i]["HSNSAC"].ToString(),
                            TaxComponentType = ds.Tables[1].Rows[i]["TaxComponentType"].ToString(),
                            fsTaxableValue = ds.Tables[1].Rows[i]["fsTaxableValue"].ToString(),
                            TaxPercentage = ds.Tables[1].Rows[i]["TaxPercentage"].ToString(),
                            fsAmount = ds.Tables[1].Rows[i]["fsAmount"].ToString(),
                            fTaxTotal = ds.Tables[1].Rows[i]["fTaxTotal"].ToString(),
                            LineNo = LineNo,
                            index = i,
                        });
                    }
                }
                if (ds.Tables[2].Rows.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[2].Rows.Count; i++)
                    {
                        LineNo = LineNo + 1;
                        GstLines2.Add(new GSTInvoiceBill()
                        {
                            TaxCode = ds.Tables[2].Rows[i]["ShortName"].ToString(),
                            HSNSAC = ds.Tables[2].Rows[i]["HSNSAC"].ToString(),
                            TaxComponentType = ds.Tables[2].Rows[i]["TaxComponentType"].ToString(),
                            fsTaxableValue = ds.Tables[2].Rows[i]["fsTaxableValue"].ToString(),
                            TaxPercentage = ds.Tables[2].Rows[i]["TaxPercentage"].ToString(),
                            fsAmount = ds.Tables[2].Rows[i]["fsAmount"].ToString(),
                            fTaxTotal = ds.Tables[2].Rows[i]["fTaxTotal"].ToString(),
                            LineNo = LineNo,

                        });
                    }
                }
                if (ds.Tables[3].Rows.Count > 0)
                {
                    LineNo = 0;
                    for (int i = 0; i < ds.Tables[3].Rows.Count; i++)
                    {
                        LineNo = LineNo + 1;
                        BillData2.Add(new InvoiceBill()
                        {
                            fNetAmount = ds.Tables[3].Rows[i]["fNetAmount"].ToString(),
                            AmountInwords = ds.Tables[3].Rows[i]["AmountInwords"].ToString(),
                            fbillDateTime = ds.Tables[3].Rows[i]["fBillDateTime"].ToString(),
                            LineNo = LineNo,
                        });
                    }
                }

            }
            DataTable dt = con.GetRecordWithDataTable("exec ode.dbo.[ode_insert_FeedChannel_Bank_Accounts] @Action= 'Get',@FeedChannelID = '" + Billdata[0].BillByFeedChannelID + "'");
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        BankDetail.Add(new BankDetail()
                        {
                            Account_No = dt.Rows[i]["Account_No"].ToString(),
                            BANK = dt.Rows[i]["BANK"].ToString(),
                            BRANCH = dt.Rows[i]["BRANCH"].ToString(),
                            IFSC = dt.Rows[i]["IFSC"].ToString(),
                        });
                    }
                }
            }


            LocalReport lr = new LocalReport();
            string path = Path.Combine(Server.MapPath("~/HkReport/CRM"), "TaxVoucher.rdlc");
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }
            ReportDataSource datasource1 = new ReportDataSource("DataSet1", Billdata);
            ReportDataSource datasource2 = new ReportDataSource("DataSet2", GstLines);
            ReportDataSource datasource4 = new ReportDataSource("DataSet4", GstLines2);
            ReportDataSource datasource3 = new ReportDataSource("DataSet3", BillData2);
            ReportDataSource datasource5 = new ReportDataSource("Bank", BankDetail);
            //string fileName = TransactionType + "Vaucher";
            //fileName = fileName.Trim().ToString();
            Warning[] warnings;
            string[] streamIds;
            string mimeType = string.Empty;
            string encoding = string.Empty;
            string extension = string.Empty;
            //string fileName = "PriceSheet";
            string id = "pdf";
            string Extension = "pdf";
            //string filename = fileName + "." + id;
            string filename = "BillReport" + DateTime.Now.ToString("ddMMyyyyhhmmss") + "." + Extension;

            string RDLCFilesLink = ConfigurationManager.AppSettings["RDLCFilesLink"].ToString();
            extension = id;
            ReportViewer viewer = new ReportViewer();
            viewer.ProcessingMode = ProcessingMode.Local;
            viewer.LocalReport.ReportPath = path;
            viewer.LocalReport.DataSources.Add(datasource1);
            viewer.LocalReport.DataSources.Add(datasource2);
            viewer.LocalReport.DataSources.Add(datasource3);
            viewer.LocalReport.DataSources.Add(datasource4);
            viewer.LocalReport.DataSources.Add(datasource5);
            viewer.LocalReport.EnableExternalImages = true;
            string Path1 = System.Web.HttpContext.Current.Server.MapPath("~/RDLCFiles/");
            byte[] bytes = viewer.LocalReport.Render(id, null, out mimeType, out encoding, out extension, out streamIds, out warnings);
            Path1 = Path1 + filename;
            RDLCFilesLink = RDLCFilesLink + filename;
            System.IO.File.WriteAllBytes(Path1, bytes);
            return Json(RDLCFilesLink, JsonRequestBehavior.AllowGet);
            //return Json("", JsonRequestBehavior.AllowGet);
        }

        //===================--------------------GetOtherIntegrationsettings----------------================

        public ActionResult ode_insert_application(string ActionType, string EntityFeedChannelID, string ApplicationID, string ApplicationFeedChannelID, string APIKey, string Secret,
           string LoginID, string Password)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec ode.dbo.ode_insert_application @Action='" + ActionType + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@ApplicationID='" + ApplicationID + "',@ApplicationFeedChannelID='" + ApplicationFeedChannelID + "',@APIKey='" + APIKey + "',@Secret='" + Secret + "',@LoginID='" + LoginID + "',@Password='" + Password + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        //===================--------------------GetOtherIntegrationsettings----------------================

        public List<CompanyReg> GetCompanyReg(string CompanyFeedChannelID, string FeedChannelAddressID)
        {
            DataTable dt = con.GetRecordWithDataTable("select * from glivebooks.dbo.crm_feed_Get_FeedChannel_registrations ('" + CompanyFeedChannelID + "','"+ FeedChannelAddressID + "')");
            //DataTable dt = con.GetRecordWithDataTable("exec ode.dbo.[crm_feed_Get_FeedChannel_registrations] @Action='get',@CompanyFeedChannelID='" + CompanyFeedChannelID + @"',
            //    @FeedChannelAddressID='"+ FeedChannelAddressID + "'");
            List<CompanyReg> _CompanyReg = new List<CompanyReg>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _CompanyReg.Add(new CompanyReg()
                    {
                        RegistrationTypeID = dt.Rows[i]["ShortName"].ToString(),
                        RegistrationNumber = dt.Rows[i]["ID_number"].ToString(),
                        AddressName = dt.Rows[i]["Government_ID_Description"].ToString(),
                    });
                }
            }
            return _CompanyReg;
        }
        public List<FeedChannelAddress> Get_FeedChannel_Addresses(string FeedChannelID, string AddressID = "0")
        {
            DataTable dt = con.GetRecordWithDataTable("select * from [crm_feed_Get_FeedChannel_Addresses] ('" + FeedChannelID + "','" + AddressID + "',1)");
            List<FeedChannelAddress> _FeedChannelAddress = new List<FeedChannelAddress>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _FeedChannelAddress.Add(new FeedChannelAddress()
                    {
                        AddressLine1 = dt.Rows[i]["AddressLine1"].ToString(),
                        AddressLine2 = dt.Rows[i]["AddressLine2"].ToString(),
                        city = dt.Rows[i]["city"].ToString(),
                        state_name = dt.Rows[i]["state_name"].ToString(),
                        PinCode = dt.Rows[i]["PinCode"].ToString(),
                    });
                }
            }
            return _FeedChannelAddress;
        }

        public ActionResult ode_get_location_search(string SearchString,string CityIDRequired,
            string localityIDRequired,string LandMarkIDRequired,string RegionIDRequired, string CityID="0")
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            List<location_search> _location_search = new List<location_search>();
            DataTable ds = con.GetRecordWithDataTable(@"exec ode.dbo.ode_get_location_search @SearchString='" + SearchString + "',@CityID='" + CityID + @"',
                                @CityIDRequired='"+ CityIDRequired + "',@localityIDRequired  = '"+ localityIDRequired + @"',
                                @LandMarkIDRequired='"+ LandMarkIDRequired + "',@RegionIDRequired="+ RegionIDRequired);
            var jsondata = JsonHelper.ConvertDataTableToJsonString(ds);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);

        }
        public ActionResult GetTallyRecords(string EntityFeedChannelID, string OnlyPaymentJournal, string OnlyNonPaymentJournal, string StartDate, string EndDate, string CompanyFeedChannelID,
            string FilteronFeedChannelID, string DocumentTypeID, string DocumentID, string PayrollJournals, string ExpenseJournals)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            List<location_search> _location_search = new List<location_search>();
            DataTable ds = con.GetRecordWithDataTable(@"Exec [dbo].[crm_insert_general_ledger] @Action = 'Get',@EntityFeedChannelID= '" + EntityFeedChannelID + @"',
	            @OnlyPaymentJournal='" + OnlyPaymentJournal + "',@OnlyNonPaymentJournal='" + OnlyNonPaymentJournal + "',@StartDate='" + StartDate + "',@DocumentTypeID = '" + DocumentTypeID + @"',
                @EndDate='" + EndDate + "', @CompanyFeedChannelID = '" + CompanyFeedChannelID + "', @FilteronFeedChannelID= '" + FilteronFeedChannelID + @"',
                @DocumentID='" + DocumentID + "', @PayrollJournals = '" + PayrollJournals + "', @ExpenseJournals= '" + ExpenseJournals + "'");

            var jsondata = JsonHelper.ConvertDataTableToJsonString(ds);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);

        }
        public string GetTallyRecordFile(string EntityFeedChannelID,string OnlyPaymentJournal, string OnlyNonPaymentJournal, string StartDate, string EndDate, string CompanyFeedChannelID,
            string FilteronFeedChannelID,string DocumentTypeID,string DocumentID, string PayrollJournals, string ExpenseJournals)
        {
            var text = "";
            string filename = "";
            DataSet ds = con.GetRecordWithDataset(@"Exec [dbo].[crm_insert_general_ledger] @Action = 'Get',@EntityFeedChannelID= '"+ EntityFeedChannelID + @"',
	            @OnlyPaymentJournal='"+ OnlyPaymentJournal + "',@OnlyNonPaymentJournal='" + OnlyNonPaymentJournal + "',@StartDate='" + StartDate + "',@DocumentTypeID = '" + DocumentTypeID + @"',
                @EndDate='" + EndDate + "', @CompanyFeedChannelID = '"+ CompanyFeedChannelID + "', @FilteronFeedChannelID= '"+ FilteronFeedChannelID + @"',
                @DocumentID='" + DocumentID + "', @PayrollJournals = '" + PayrollJournals + "', @ExpenseJournals= '" + ExpenseJournals + "'");
            if (ds.Tables.Count > 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    filename = ds.Tables[0].Rows[0]["FileName"].ToString();
                    text = ds.Tables[0].Rows[0]["TallyExportXML"].ToString();
                }
            }
            string TallyFilesLink = ConfigurationManager.AppSettings["TallyFilesLink"].ToString();
            string Path1 = System.Web.HttpContext.Current.Server.MapPath("~/TallyXML/");
            Path1 = Path1 + filename;
            using (System.IO.StreamWriter file = new System.IO.StreamWriter(Path1, true))
            {
                file.WriteLine(text.ToString());
            }
            TallyFilesLink = TallyFilesLink + filename;
            return TallyFilesLink+"&"+ filename;
        }

        public ActionResult getStakeholderDropdowndata()
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.get_stakeholder_dropdowndata");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);

        }
        public async Task<ActionResult> GetAccessToken(string ActionType, string EntityFeedChannelID, string App_ID, string AppAccountID)
        {
            string client_id = string.Empty;
            string client_secret = string.Empty;
            string fb_exchange_token = string.Empty;
            DataSet ds = con.GetRecordWithDataset("exec oxyzen_homes.[dbo].[OH_Get_App_account] @EntityFeedChannelID='" + EntityFeedChannelID + @"'
                                ,@AppID='" + App_ID + "',@AppAccountID='" + AppAccountID + "'");
            if (ds.Tables.Count > 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    client_id = ds.Tables[0].Rows[0]["ClientID"].ToString();
                    client_secret = ds.Tables[0].Rows[0]["ClientSecret"].ToString();
                    fb_exchange_token = ds.Tables[0].Rows[0]["Accesstoken"].ToString();
                }
            }
            var tokenResponse = await _tokenService.GetLongLivedAccessTokenAsync(client_id, client_secret, fb_exchange_token).ConfigureAwait(false);

            if (tokenResponse != null)
            {
                string accessToken = tokenResponse.access_token ?? "";
                DataTable dt = con.GetRecordWithDataTable("exec oxyzen_homes.[dbo].[OH_insert_AppAccounts] @Action='Update Access Token',@AppAccountID='" + AppAccountID + @"',
                        @EntityFeedChannelID='" + EntityFeedChannelID + "',@AccessToken='" + accessToken + "'");
                return Json(tokenResponse, JsonRequestBehavior.AllowGet);
            }

            return Json(new { message = "Unable to retrieve token." }, JsonRequestBehavior.AllowGet);
        }
        public void FetchAndStoreFacebookData(string ADID, string EntityFeedChannelID, string ThirdPartyAppID, string access_token)
        {
            try
            {
                string url = "https://graph.facebook.com/v21.0/" + ADID + "?fields=id,name,adset{id,name},campaign{id,name},account_id,adcreatives{id,object_story_spec}&access_token=" + access_token;
                using (WebClient client = new WebClient())
                {

                    NameValueCollection vals = new NameValueCollection();
                    client.Proxy.Credentials = System.Net.CredentialCache.DefaultCredentials;

                    ServicePointManager.Expect100Continue = true;
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    var data = client.DownloadString(url);
                    XNode xmlNode = JsonConvert.DeserializeXNode(data, "ds");
                    int result = con.InsertXmlData(xmlNode, ADID, EntityFeedChannelID, ThirdPartyAppID, "AdID");

                    if (result == 1)
                    {
                        // Parse account_id from JSON
                        var jObj = JObject.Parse(data);
                        string accountID = jObj["account_id"]?.ToString();
                        string image_hash = GetImageHash(jObj);

                        // Call account function with extracted accountID
                        if (!string.IsNullOrEmpty(accountID))
                        {
                            AccountDataFB(ADID, accountID, EntityFeedChannelID, ThirdPartyAppID, access_token);
                        }
                        // Call account function with extracted accountID
                        if (!string.IsNullOrEmpty(image_hash))
                        {
                            ImageFB(ADID, accountID, EntityFeedChannelID, ThirdPartyAppID, image_hash, access_token);
                        }
                    }
                }
                
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
        public void AccountDataFB(string ADID, string accountID, string EntityFeedChannelID, string ThirdPartyAppID, string access_token)
        {
            try
            {
                string url = "https://graph.facebook.com/v21.0/act_" + accountID + "?fields=account_id,name,business{id,name}&access_token=" + access_token;
                using (WebClient client = new WebClient())
                {

                    NameValueCollection vals = new NameValueCollection();
                    client.Proxy.Credentials = System.Net.CredentialCache.DefaultCredentials;

                    ServicePointManager.Expect100Continue = true;
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    var data = client.DownloadString(url);
                    XNode xmlNode = JsonConvert.DeserializeXNode(data, "AdAccount");
                    con.InsertXmlToDatabase(xmlNode, ADID, EntityFeedChannelID, ThirdPartyAppID, "AccountID", accountID);

                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
        public void ImageFB(string ADID, string accountID, string EntityFeedChannelID, string ThirdPartyAppID, string image_hash, string access_token)
        {
            try
            {
                string url = "https://graph.facebook.com/v21.0/act_" + accountID + "/adimages?fields=hash,url,account_id&hashes=['" + image_hash + "']&access_token=" + access_token;
                using (WebClient client = new WebClient())
                {
                    NameValueCollection vals = new NameValueCollection();
                    client.Proxy.Credentials = System.Net.CredentialCache.DefaultCredentials;

                    ServicePointManager.Expect100Continue = true;
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    var data = client.DownloadString(url);
                    XNode xmlNode = JsonConvert.DeserializeXNode(data, "AccountImage");
                    con.InsertXmlToDatabase(xmlNode, ADID, EntityFeedChannelID, ThirdPartyAppID, "AccountImage", accountID);

                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
        public string GetImageHash(JToken token)
        {
            if (token == null) return null;

            if (token.Type == JTokenType.Property && ((JProperty)token).Name == "image_hash")
                return ((JProperty)token).Value.ToString();

            foreach (var child in token.Children())
            {
                string result = GetImageHash(child);
                if (!string.IsNullOrEmpty(result))
                    return result;
            }

            return null;
        }
        

    }

}