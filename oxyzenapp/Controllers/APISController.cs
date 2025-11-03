using Newtonsoft.Json.Linq;
using OxyzenHomes;
using OxyzenHomes.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http.Cors;
using System.Web.Mvc;

namespace oxyzenapp.Controllers
{
    //[EnableCors(origins: "http://43.242.212.17", headers: "*", methods: "*")]
    public class APISController : Controller
    {
        //
        // GET: /API/
        private ConnnectionMaster con = new ConnnectionMaster();
        [HttpGet]
        public async Task<ActionResult> Associates()
        {
            var Model = new ReassignModel();
            DataTable dt = await con.GetRecord("exec showAssociatesAPP");
            List<ReassignAssociates> list = new List<ReassignAssociates>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new ReassignAssociates() { AssociateId = dt.Rows[i]["AssociateId"].ToString(), name = dt.Rows[i]["name"].ToString() });
                }
            }
            Model._ReassignAssociates = list;
            return Json(Model, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> Projects(string @AssociateId)
        {
            var Model = new ReassignModel();
            DataTable dt = await con.GetRecord("exec showprojectsapp @AssociateId='"+ AssociateId + "'");
            List<ReassignProjects> list = new List<ReassignProjects>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new ReassignProjects() { Project_id =int.Parse(dt.Rows[i]["Project_id"].ToString()), Project_name = dt.Rows[i]["Project_name"].ToString() });
                }
            }
            Model._ReassignProjects = list;
            return Json(Model, JsonRequestBehavior.AllowGet);
        }


        public ActionResult crm_Insert_feed_api_key(string ActionType = "Insert", string FeedChannelID = "", string APIKey = "")
        {           
            ApiKeys Api = new ApiKeys();
            DataSet dt;
            string CheckStatus = "";
            if (ActionType == "Insert")
            {
                dt = con.GetRecordWithDataset("exec glivebooks.dbo.crm_Insert_feed_api_key @Action='" + ActionType + "',@FeedChannelID='" + FeedChannelID + "',@APIKey='" + APIKey + "'");
                if (dt.Tables.Count > 0)
                {
                    if (dt.Tables[dt.Tables.Count - 1].Rows.Count > 0)
                    {
                        APIKey = dt.Tables[dt.Tables.Count - 1].Rows[0][0].ToString();
                    }
                }                        
            }
            else if (ActionType == "Get")
            {
                DataTable items =con.GetRecordWithDataTable("exec glivebooks.dbo.crm_Insert_feed_api_key @Action='" + ActionType + "',@FeedChannelID='" + FeedChannelID + "',@APIKey='" + APIKey + "'");
                if (items.Rows.Count > 0)
                {
                    if (items.Rows.Count > 0)
                    {
                        for (int i = 0; i < items.Rows.Count; i++)
                        {
                            Api.FeedChannelID = items.Rows[i]["FeedChannelID"].ToString();
                            Api.APIKey = items.Rows[i]["APIKey"].ToString();
                            Api.APIKeyGenerationDateTime = items.Rows[i]["APIKeyGenerationDateTime"].ToString();
                        }
                    }

                }
            }
            else if (ActionType == "Verify")
            {
                DataTable items =con.GetRecordWithDataTable("exec glivebooks.dbo.crm_Insert_feed_api_key @Action='" + ActionType + "',@FeedChannelID='" + FeedChannelID + "',@APIKey='" + APIKey + "'");
                if (items.Rows.Count > 0)
                {
                    if (items.Rows.Count > 0)
                    {
                          CheckStatus = items.Rows[0][0].ToString();
                                        
                    }

                }
            }
            if (ActionType == "Insert")
            {
                return Json(APIKey, JsonRequestBehavior.AllowGet);
            }
           else if (ActionType == "Verify")
            {
                return Json(CheckStatus, JsonRequestBehavior.AllowGet);
            }
            else 
            {
                return Json(Api, JsonRequestBehavior.AllowGet);
            }
                  
        }
        public ActionResult  gvOpenConnection(string ActionType = "Insert", string FeedChannelID = "",string APIKey="", string ConnectionID = "", string EndPointName = "")
        {
            DataSet dt;
            string CheckStatus = "";
            if (ActionType == "Insert")
            {
                dt = con.GetRecordWithDataset("declare @ConnectionID nvarchar(100)='" + ConnectionID + "'; exec glivebooks.dbo.crm_insert_feed_api_connection @Action='" + ActionType + "',@APIKey='"+ APIKey + "',@FeedChannelID='" + FeedChannelID + "',@EndPointName='" + EndPointName + "',@ConnectionID=@ConnectionID output ; select @ConnectionID as ConnectionID");
                if (dt.Tables.Count > 0)
                {
                    if (dt.Tables[dt.Tables.Count-1].Rows.Count > 0)
                    {
                            CheckStatus = dt.Tables[dt.Tables.Count - 1].Rows[0]["ConnectionID"].ToString();                       
                    }
                }               
            }
            else if(ActionType =="verify") 
            {
                DataTable items =con.GetRecordWithDataTable("exec glivebooks.dbo.crm_insert_feed_api_connection @Action='" + ActionType + "',@FeedChannelID='" + FeedChannelID + "',@APIKey='" + APIKey + "',@ConnectionID='" + ConnectionID + "',@EndPointName='" + EndPointName + "'");
                if (items.Rows.Count > 0)
                {                    
                        for (int i = 0; i < items.Rows.Count; i++)
                        {
                            CheckStatus = items.Rows[i]["CheckStatus"].ToString();
                        }                    
                }
            }
            return Json(CheckStatus, JsonRequestBehavior.AllowGet);
        }
        public ActionResult gvPages(string ActionType = "Create", string WebsiteID = "", string loginID = "", string PageName = "",string PageDescription = "",string PageFolder = "",string WebsiteAddress = "1",string PageWebsite = "",string PageTypeID = "",string PageCategoryID = "",string PhysicalAddress="1",string LegalEntityID = "0", string Pagelogo = "",string PageBanner = "",string ParentPageID = "0",string LogoWebsiteID = "9",string BannerWebsiteID = "9",string Place_ID = "", string PageID = "", string FeedChannelID = "", string PageFeedID = "")
        {
            int Response = 0;
            DataSet dt;
            gvPages Api = new gvPages();
            if (ActionType == "Create")
            {           
                dt = con.GetRecordWithDataset("declare @PageFeedID int='" + PageFeedID + "', @PageID int='" + PageID + "', @FeedChannelID int= '" + FeedChannelID + "';exec glivebooks.[dbo].[crm_insert_Feed_page] @WebsiteID='" + WebsiteID + "',@loginID='" + loginID + "',@PageName='" + PageName + "',@PageDescription='" + PageDescription + "', @PageFolder='" + PageFolder + "',@WebsiteAddress='" + WebsiteAddress + "', @PageWebsite='" + PageWebsite + "', @PageTypeID='" + PageTypeID + "',@PageCategoryID='" + PageCategoryID + "',@PhysicalAddress='" + PhysicalAddress + "',@LegalEntityID='" + LegalEntityID + "', @Pagelogo='" + Pagelogo + "', @PageBanner='" + PageBanner + "',@ParentPageID='" + ParentPageID + "', @LogoWebsiteID='" + LogoWebsiteID + "', @BannerWebsiteID='" + BannerWebsiteID + "', @Place_ID='" + Place_ID + "',@PageID=@PageID output, @FeedChannelID = @FeedChannelID output,@PageFeedID=@PageFeedID output; select @PageID as PageID, @FeedChannelID as FeedChannelID, @PageFeedID as PageFeedID");
                if (dt.Tables.Count > 0)
                {
                    if (dt.Tables[dt.Tables.Count - 1].Rows.Count > 0)
                    {
                        Api.PageID = dt.Tables[dt.Tables.Count - 1].Rows[0]["PageID"].ToString();
                        Api.FeedChannelID = dt.Tables[dt.Tables.Count - 1].Rows[0]["FeedChannelID"].ToString();
                        Api.PageFeedID = dt.Tables[dt.Tables.Count - 1].Rows[0]["PageFeedID"].ToString();
                    }
                }
            }
            else if (ActionType == "Get")
            {

            }
            else if (ActionType == "Update") 
            {
                dt = con.GetRecordWithDataset("declare @PageFeedID int='" + PageFeedID + "', @PageID int='" + PageID + "', @FeedChannelID int= '" + FeedChannelID + "';exec glivebooks.[dbo].[crm_insert_Feed_page] @WebsiteID='" + WebsiteID + "',@loginID='" + loginID + "',@PageName='" + PageName + "',@PageDescription='" + PageDescription + "', @PageFolder='" + PageFolder + "',@WebsiteAddress='" + WebsiteAddress + "', @PageWebsite='" + PageWebsite + "', @PageTypeID='" + PageTypeID + "',@PageCategoryID='" + PageCategoryID + "',@PhysicalAddress='" + PhysicalAddress + "',@LegalEntityID='" + LegalEntityID + "', @Pagelogo='" + Pagelogo + "', @PageBanner='" + PageBanner + "',@ParentPageID='" + ParentPageID + "', @LogoWebsiteID='" + LogoWebsiteID + "', @BannerWebsiteID='" + BannerWebsiteID + "', @Place_ID='" + Place_ID + "',@PageID=@PageID output, @FeedChannelID = @FeedChannelID output,@PageFeedID=@PageFeedID output; select @PageID as PageID, @FeedChannelID as FeedChannelID, @PageFeedID as PageFeedID");
                if (dt.Tables.Count > 0)
                {
                    if (dt.Tables[dt.Tables.Count - 1].Rows.Count > 0)
                    {
                        Api.PageID = dt.Tables[dt.Tables.Count - 1].Rows[0]["PageID"].ToString();
                        Api.FeedChannelID = dt.Tables[dt.Tables.Count - 1].Rows[0]["FeedChannelID"].ToString();
                        Api.PageFeedID = dt.Tables[dt.Tables.Count - 1].Rows[0]["PageFeedID"].ToString();
                    }
                }
            }
            return Json(Response, JsonRequestBehavior.AllowGet);
        }
        public ActionResult gvGroups(string ActionType = "Create", string CommunityGroupID = "", string FeedChannelID = "", string LocationFeedID = "", string WebsiteID = "9", string loginID = "", string GroupName = "", string GroupDescription = "", string GroupTypeID = "", string GroupPrivacyTypeID = "", string PageID = "", string Grouplogo = "", string GroupBanner = "", string GroupCategories = "")
        {
            int Response = 0;
            DataSet dt;
            gvGroups Api = new gvGroups();
            if (ActionType == "Create")
            {
                dt = con.GetRecordWithDataset("declare @CommunityGroupID int='"+ CommunityGroupID + "',@FeedChannelID int='"+ FeedChannelID + "',@LocationFeedID int='"+ LocationFeedID + "' ; exec glivebooks.dbo.crm_insert_Feed_Group @WebsiteID='"+ WebsiteID + "',@loginID='"+ loginID + "',@GroupName ='"+ GroupName + "',@GroupDescription='"+ GroupDescription + "',@GroupTypeID='"+ GroupTypeID + "' ,@GroupPrivacyTypeID='"+ GroupPrivacyTypeID + "' ,@PageID='"+ PageID + "' ,@Grouplogo='"+ Grouplogo + "',@GroupBanner='"+ GroupBanner + "',@GroupCategories='"+ GroupCategories + "',@CommunityGroupID=@CommunityGroupID output, @FeedChannelID = @FeedChannelID output,@LocationFeedID=@LocationFeedID output; select @CommunityGroupID as CommunityGroupID, @FeedChannelID as FeedChannelID, @LocationFeedID as LocationFeedID");
                if (dt.Tables.Count > 0)
                {
                    if (dt.Tables[dt.Tables.Count - 1].Rows.Count > 0)
                    {
                        Api.CommunityGroupID = dt.Tables[dt.Tables.Count - 1].Rows[0]["CommunityGroupID"].ToString();
                        Api.FeedChannelID = dt.Tables[dt.Tables.Count - 1].Rows[0]["FeedChannelID"].ToString();
                        Api.LocationFeedID = dt.Tables[dt.Tables.Count - 1].Rows[0]["LocationFeedID"].ToString();
                    }
                }
            }
            else if (ActionType == "Get")
            {

            }
            else if (ActionType == "Update")
            {
                dt = con.GetRecordWithDataset("declare @CommunityGroupID int='" + CommunityGroupID + "',@FeedChannelID int='" + FeedChannelID + "',@LocationFeedID int='" + LocationFeedID + "' ; exec glivebooks.dbo.crm_insert_Feed_Group @WebsiteID='" + WebsiteID + "',@loginID='" + loginID + "',@GroupName ='" + GroupName + "',@GroupDescription='" + GroupDescription + "',@GroupTypeID='" + GroupTypeID + "' ,@GroupPrivacyTypeID='" + GroupPrivacyTypeID + "' ,@PageID='" + PageID + "' ,@Grouplogo='" + Grouplogo + "',@GroupBanner='" + GroupBanner + "',@GroupCategories='" + GroupCategories + "',@CommunityGroupID=@CommunityGroupID output, @FeedChannelID = @FeedChannelID output,@LocationFeedID=@LocationFeedID output; select @CommunityGroupID as CommunityGroupID, @FeedChannelID as FeedChannelID, @LocationFeedID as LocationFeedID");
                if (dt.Tables.Count > 0)
                {
                    if (dt.Tables[dt.Tables.Count - 1].Rows.Count > 0)
                    {
                        Api.CommunityGroupID = dt.Tables[dt.Tables.Count - 1].Rows[0]["CommunityGroupID"].ToString();
                        Api.FeedChannelID = dt.Tables[dt.Tables.Count - 1].Rows[0]["FeedChannelID"].ToString();
                        Api.LocationFeedID = dt.Tables[dt.Tables.Count - 1].Rows[0]["LocationFeedID"].ToString();
                    }
                }
            }
            return Json(Response, JsonRequestBehavior.AllowGet);
        }
        public ActionResult gvWorkTeams(string ActionType = "Create", string WorkteamID = "", string FeedChannelID = "", string LocationFeedID = "", string WebsiteID = "9", string loginID = "", string WorkteamName = "", string WorkteamDescription = "", string WorkTeamTypeID = "", string workTeamlogo = "", string workTeamBanner = "", string LogoWebsiteID = "", string BannerWebsiteID = "", string EntityFeedChannelID = "", string CityID = "", string LocalityID = "")
        {
            int Response = 0;
            DataSet dt;
            gvWorkTeams Api = new gvWorkTeams();
            if (ActionType == "Create")
            {
                dt = con.GetRecordWithDataset("declare @WorkteamID int='"+ WorkteamID + "',@FeedChannelID int='"+ FeedChannelID + "'; exec glivebooks.dbo.crm_insert_Feed_Workteam @WebsiteID='"+ WebsiteID + "',@loginID='"+ loginID + "',@WorkteamName ='"+ WorkteamName + "',@WorkteamDescription='"+ WorkteamDescription + "',@WorkTeamTypeID='"+ WorkTeamTypeID + "' ,@workTeamlogo='"+ workTeamlogo + "' ,@workTeamBanner='"+ workTeamBanner + "' ,@LogoWebsiteID='"+ LogoWebsiteID + "',@BannerWebsiteID='"+ BannerWebsiteID + "',@EntityFeedChannelID='"+ EntityFeedChannelID + "',@CityID='"+ CityID + "',@LocalityID='"+ LocalityID + "',@WorkteamID=@WorkteamID output, @FeedChannelID = @FeedChannelID output; select @WorkteamID as WorkteamID, @FeedChannelID as FeedChannelID");
                if (dt.Tables.Count > 0)
                {
                    if (dt.Tables[dt.Tables.Count - 1].Rows.Count > 0)
                    {
                        Api.WorkteamID = dt.Tables[dt.Tables.Count - 1].Rows[0]["WorkteamID"].ToString();
                        Api.FeedChannelID = dt.Tables[dt.Tables.Count - 1].Rows[0]["FeedChannelID"].ToString();
             
                    }
                }
            }
            else if (ActionType == "Get")
            {

            }
            else if (ActionType == "Update")
            {
                dt = con.GetRecordWithDataset("declare @WorkteamID int='" + WorkteamID + "',@FeedChannelID int='" + FeedChannelID + "'; exec glivebooks.dbo.crm_insert_Feed_Workteam @WebsiteID='" + WebsiteID + "',@loginID='" + loginID + "',@WorkteamName ='" + WorkteamName + "',@WorkteamDescription='" + WorkteamDescription + "',@WorkTeamTypeID='" + WorkTeamTypeID + "' ,@workTeamlogo='" + workTeamlogo + "' ,@workTeamBanner='" + workTeamBanner + "' ,@LogoWebsiteID='" + LogoWebsiteID + "',@BannerWebsiteID='" + BannerWebsiteID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@CityID='" + CityID + "',@LocalityID='" + LocalityID + "',@WorkteamID=@WorkteamID output, @FeedChannelID = @FeedChannelID output; select @WorkteamID as WorkteamID, @FeedChannelID as FeedChannelID");
                if (dt.Tables.Count > 0)
                {
                    if (dt.Tables[dt.Tables.Count - 1].Rows.Count > 0)
                    {
                        Api.WorkteamID = dt.Tables[dt.Tables.Count - 1].Rows[0]["WorkteamID"].ToString();
                        Api.FeedChannelID = dt.Tables[dt.Tables.Count - 1].Rows[0]["FeedChannelID"].ToString();

                    }
                }
            }
            return Json(Response, JsonRequestBehavior.AllowGet);
        }
        public ActionResult gvActivity(string ActionType = "Create", string FeedID = "", string ActivityID = "", string Website_ID = "", string LoginID = "9", string ActivityTypeID = "", string FeedChannelID = "", string ActivityDescription = "", string ActivityDetails = "", string FormatText = "", string ActivityQuestion = "", string GuestCanInviteFriends = "", string CoHostsFeedChannelID = "", string Attendees = "", string PaidActivity = "", string Currency = "", string ParticipationAmount = "", string ScheduleDateTime = "", string ExpiryDateTime = "", string AllowMultipleAnswers = "",string AddOptionbyOthers = "",string FeedVisibilityID = "",string VisibilityExceptFriendList = "",string CustomFriendListID = "",string ActivityCategoryID = "",string TicketLink = "",string OnlyAdminCanPost = "",string PostToBeApprovedByAdmin = "",string ReferenceFeedChannelID = "",string OtherInformation = "",string IsPosted = "",string Password = "",string CoHostOption = "")
        {
            int Response = 0;
            DataSet dt;
            gvActivity Api = new gvActivity();
            if (ActionType == "Create")
            {
                dt = con.GetRecordWithDataset("declare @FeedID int='"+ FeedID + "',@ActivityID int='"+ ActivityID + "'; exec glivebooks.dbo.crm_insert_feed_Activities @Website_ID='"+ Website_ID + "',@LoginID='"+ LoginID + "',@FeedChannelID ='"+ FeedChannelID + "',@ActivityDescription='"+ ActivityDescription + "' ,@ActivityDetails='"+ ActivityDetails + "' ,@FormatText='"+ FormatText + "' ,@ActivityQuestion='"+ ActivityQuestion + "',@GuestCanInviteFriends='"+ GuestCanInviteFriends + "',@CoHostsFeedChannelID='"+ CoHostsFeedChannelID + "',@Attendees='"+ Attendees + "',@PaidActivity='"+ PaidActivity + "',@Currency='"+ Currency + "' ,@ParticipationAmount='"+ ParticipationAmount + "' ,@ScheduleDateTime='"+ ScheduleDateTime + "' ,@ExpiryDateTime='"+ ExpiryDateTime + "',@AllowMultipleAnswers='"+ AllowMultipleAnswers + "',@AddOptionbyOthers='"+ AddOptionbyOthers + "',@FeedVisibilityID='"+ FeedVisibilityID + "',@VisibilityExceptFriendList='"+ VisibilityExceptFriendList + "',@CustomFriendListID='"+ CustomFriendListID + "' ,@ActivityCategoryID='"+ ActivityCategoryID + "' ,@TicketLink='"+ TicketLink + "' ,@OnlyAdminCanPost='"+ OnlyAdminCanPost + "',@PostToBeApprovedByAdmin='"+ PostToBeApprovedByAdmin + "',@ReferenceFeedChannelID='"+ ReferenceFeedChannelID + "',@OtherInformation='"+ OtherInformation + "',@IsPosted='"+ IsPosted + "',@Password='"+ Password + "' ,@CoHostOption='"+ CoHostOption + "' ,@FeedID = @FeedID,@ActivityID = @ActivityID output; select @FeedID as FeedID, @ActivityID as ActivityID");
                if (dt.Tables.Count > 0)
                {
                    if (dt.Tables[dt.Tables.Count - 1].Rows.Count > 0)
                    {
                        Api.FeedID = dt.Tables[dt.Tables.Count - 1].Rows[0]["FeedID"].ToString();
                        Api.ActivityID = dt.Tables[dt.Tables.Count - 1].Rows[0]["ActivityID"].ToString();

                    }
                }
            }
            else if (ActionType == "Get")
            {

            }
            else if (ActionType == "Update")
            {
                dt = con.GetRecordWithDataset("declare @FeedID int='" + FeedID + "',@ActivityID int='" + ActivityID + "'; exec glivebooks.dbo.crm_insert_feed_Activities @Website_ID='" + Website_ID + "',@LoginID='" + LoginID + "',@FeedChannelID ='" + FeedChannelID + "',@ActivityDescription='" + ActivityDescription + "' ,@ActivityDetails='" + ActivityDetails + "' ,@FormatText='" + FormatText + "' ,@ActivityQuestion='" + ActivityQuestion + "',@GuestCanInviteFriends='" + GuestCanInviteFriends + "',@CoHostsFeedChannelID='" + CoHostsFeedChannelID + "',@Attendees='" + Attendees + "',@PaidActivity='" + PaidActivity + "',@Currency='" + Currency + "' ,@ParticipationAmount='" + ParticipationAmount + "' ,@ScheduleDateTime='" + ScheduleDateTime + "' ,@ExpiryDateTime='" + ExpiryDateTime + "',@AllowMultipleAnswers='" + AllowMultipleAnswers + "',@AddOptionbyOthers='" + AddOptionbyOthers + "',@FeedVisibilityID='" + FeedVisibilityID + "',@VisibilityExceptFriendList='" + VisibilityExceptFriendList + "',@CustomFriendListID='" + CustomFriendListID + "' ,@ActivityCategoryID='" + ActivityCategoryID + "' ,@TicketLink='" + TicketLink + "' ,@OnlyAdminCanPost='" + OnlyAdminCanPost + "',@PostToBeApprovedByAdmin='" + PostToBeApprovedByAdmin + "',@ReferenceFeedChannelID='" + ReferenceFeedChannelID + "',@OtherInformation='" + OtherInformation + "',@IsPosted='" + IsPosted + "',@Password='" + Password + "' ,@CoHostOption='" + CoHostOption + "' ,@FeedID = @FeedID,@ActivityID = @ActivityID output; select @FeedID as FeedID, @ActivityID as ActivityID");
                if (dt.Tables.Count > 0)
                {
                    if (dt.Tables[dt.Tables.Count - 1].Rows.Count > 0)
                    {
                        Api.FeedID = dt.Tables[dt.Tables.Count - 1].Rows[0]["FeedID"].ToString();
                        Api.ActivityID = dt.Tables[dt.Tables.Count - 1].Rows[0]["ActivityID"].ToString();

                    }
                }
            }
            return Json(Response, JsonRequestBehavior.AllowGet);
        }
        public ActionResult gvAccountHeads(string ActionType = "Create", string AccountHeadNumber = "", string ReturnCode = "", string LoginFeedChannelID = "", string EntityFeedChannelID = "", string ParentAccountGroupNumber = "", string AccountHeadDescription = "", string AccountHeadDigits = "3", string ControlAccount = "NA", string ReconcileTransactions = "", string AccountHeadPic = "", string BankCode = "", string BankAccountNumber = "", string OldAccountHeadNumber = "", string SearchString = "")
        {
            DataSet dt;
            ACHeads Api = new ACHeads();
            List<ACHeads> AC_Head_Lsit = new List<ACHeads>();            
            if (ActionType == "Create")
            {
                ActionType = "Insert";

                
                dt = con.GetRecordWithDataset("declare @AccountHeadNumber nvarchar(100)='" + AccountHeadNumber + "',@ReturnCode nvarchar(100)='" + ReturnCode + "'; exec glivebooks.dbo.crm_insert_feed_hk_account_head @Action='" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@ParentAccountGroupNumber='" + ParentAccountGroupNumber + "',@AccountHeadDescription='" + AccountHeadDescription + "',@AccountHeadDigits='" + AccountHeadDigits + "',@ControlAccount='" + ControlAccount + "',@ReconcileTransactions='" + ReconcileTransactions + "',@AccountHeadPic='" + AccountHeadPic + "',@BankCode='" + BankCode + "',@BankAccountNumber='" + BankAccountNumber + "',@OldAccountHeadNumber='" + OldAccountHeadNumber + "',@SearchString='" + SearchString + "',@AccountHeadNumber=@AccountHeadNumber output,@ReturnCode=@ReturnCode output ; select @AccountHeadNumber as AccountHeadNumber,@ReturnCode as ReturnCode");
                if (dt.Tables.Count > 0)
                {
                    if (dt.Tables[dt.Tables.Count - 1].Rows.Count > 0)
                    {
                        Api.AccountHeadNumber = dt.Tables[dt.Tables.Count - 1].Rows[0]["AccountHeadNumber"].ToString();
                        Api.ReturnCode = dt.Tables[dt.Tables.Count - 1].Rows[0]["ReturnCode"].ToString();
                    }
                }
            }
            else if (ActionType == "update")
            {
                dt = con.GetRecordWithDataset("declare @AccountHeadNumber nvarchar(100)='" + AccountHeadNumber + "',@ReturnCode nvarchar(100)='" + ReturnCode + "'; exec glivebooks.dbo.crm_insert_feed_hk_account_head @Action='" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@ParentAccountGroupNumber='" + ParentAccountGroupNumber + "',@AccountHeadDescription='" + AccountHeadDescription + "',@AccountHeadDigits='" + AccountHeadDigits + "',@ControlAccount='" + ControlAccount + "',@ReconcileTransactions='" + ReconcileTransactions + "',@AccountHeadPic='" + AccountHeadPic + "',@BankCode='" + BankCode + "',@BankAccountNumber='" + BankAccountNumber + "',@OldAccountHeadNumber='" + OldAccountHeadNumber + "',@SearchString='" + SearchString + "',@AccountHeadNumber=@AccountHeadNumber output,@ReturnCode=@ReturnCode output ; select @AccountHeadNumber as AccountHeadNumber,@ReturnCode as ReturnCode");
                if (dt.Tables.Count > 0)
                {
                    if (dt.Tables[dt.Tables.Count - 1].Rows.Count > 0)
                    {
                        Api.AccountHeadNumber = dt.Tables[dt.Tables.Count - 1].Rows[0]["AccountHeadNumber"].ToString();
                        Api.ReturnCode = dt.Tables[dt.Tables.Count - 1].Rows[0]["ReturnCode"].ToString();
                    }
                }
            }
            else if (ActionType == "Delete")
            {
                dt = con.GetRecordWithDataset("declare @AccountHeadNumber nvarchar(100)='" + AccountHeadNumber + "',@ReturnCode nvarchar(100)='" + ReturnCode + "'; exec glivebooks.dbo.crm_insert_feed_hk_account_head @Action='" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@ParentAccountGroupNumber='" + ParentAccountGroupNumber + "',@AccountHeadDescription='" + AccountHeadDescription + "',@AccountHeadDigits='" + AccountHeadDigits + "',@ControlAccount='" + ControlAccount + "',@ReconcileTransactions='" + ReconcileTransactions + "',@AccountHeadPic='" + AccountHeadPic + "',@BankCode='" + BankCode + "',@BankAccountNumber='" + BankAccountNumber + "',@OldAccountHeadNumber='" + OldAccountHeadNumber + "',@SearchString='" + SearchString + "',@AccountHeadNumber=@AccountHeadNumber output,@ReturnCode=@ReturnCode output ; select @AccountHeadNumber as AccountHeadNumber,@ReturnCode as ReturnCode");
                if (dt.Tables.Count > 0)
                {
                    if (dt.Tables[dt.Tables.Count - 1].Rows.Count > 0)
                    {
                        Api.AccountHeadNumber = dt.Tables[dt.Tables.Count - 1].Rows[0]["AccountHeadNumber"].ToString();
                        Api.ReturnCode = dt.Tables[dt.Tables.Count - 1].Rows[0]["ReturnCode"].ToString();
                    }
                }
            }
            else if (ActionType == "Get")
            {
                DataSet Entri = con.GetRecordWithDataset("exec glivebooks.dbo.crm_insert_feed_hk_account_head @Action='" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@ParentAccountGroupNumber='" + ParentAccountGroupNumber + "',@AccountHeadDescription='" + AccountHeadDescription + "',@AccountHeadDigits='" + AccountHeadDigits + "',@ControlAccount='" + ControlAccount + "',@ReconcileTransactions='" + ReconcileTransactions + "',@AccountHeadPic='" + AccountHeadPic + "',@BankCode='" + BankCode + "',@BankAccountNumber='" + BankAccountNumber + "',@OldAccountHeadNumber='" + OldAccountHeadNumber + "',@SearchString='" + SearchString + "',@AccountHeadNumber='" + AccountHeadNumber + "',@ReturnCode='" + ReturnCode + "'");
                if (Entri.Tables.Count > 0)
                {
                    if (Entri.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < Entri.Tables[0].Rows.Count; i++)
                        {
                            AC_Head_Lsit.Add(new ACHeads()
                            {                            
                                EntityFeedChannelID= Entri.Tables[0].Rows[i]["EntityFeedChannelID"].ToString(),
                                AccountHeadDescription = Entri.Tables[0].Rows[i]["AccountHeadDescription"].ToString(),
                                AccountHeadDigits = Entri.Tables[0].Rows[i]["AccountHeadDigits"].ToString(),
                                AccountHeadNumber = Entri.Tables[0].Rows[i]["AccountHeadNumber"].ToString(),
                                ControlAccount = Entri.Tables[0].Rows[i]["ControlAccount"].ToString(),
                                AccountGroupNumber = Entri.Tables[0].Rows[i]["AccountGroupNumber"].ToString(),
                                AccountHeadPic = Entri.Tables[0].Rows[i]["AccountHeadPic"].ToString(),
                                AccountGroupTypeNumber = Entri.Tables[0].Rows[i]["AccountGroupTypeNumber"].ToString(),
                                ReconcileTransactions = Entri.Tables[0].Rows[i]["ReconcileTransactions"].ToString(),
                                BankCode = Entri.Tables[0].Rows[i]["BankCode"].ToString(),
                                BankAccountNumber = Entri.Tables[0].Rows[i]["BankAccountNumber"].ToString(),
                                EntityFeedchannelID = Entri.Tables[0].Rows[i]["EntityFeedchannelID"].ToString(),
                                AccountGroupDescription = Entri.Tables[0].Rows[i]["AccountGroupDescription"].ToString(),
                                AccountGroupDigits = Entri.Tables[0].Rows[i]["AccountGroupDigits"].ToString(),                            
                                AccountGroupPic = Entri.Tables[0].Rows[i]["AccountGroupPic"].ToString(),                              
                                AccountHeadPicImage = Entri.Tables[0].Rows[i]["AccountHeadPicImage"].ToString(),
                             
                            });
                        }
                    }
                }
                Api.AC_Head_Lsit = AC_Head_Lsit;
            }
            return Json(Api, JsonRequestBehavior.AllowGet);
        }
        public ActionResult gvAccountGroups(string ActionType = "Create", string AccountGroupNumber = "", string ReturnCode = "", string LoginFeedChannelID = "", string EntityFeedChannelID = "", string ParentAccountGroupNumber = "", string AccountGroupDescription = "", string AccountGroupDigits = "2", string AccountGroupPic = "", string SearchString = "")
        {
            DataSet dt;
            ACHeads Api = new ACHeads();
            List<ACHeads> AC_Head_Lsit = new List<ACHeads>();
            if (ActionType == "Create")
            {
                ActionType = "Insert";
                dt = con.GetRecordWithDataset("declare @AccountGroupNumber nvarchar(100)='" + AccountGroupNumber + "',@ReturnCode nvarchar(100)='" + ReturnCode + "'; exec glivebooks.dbo.crm_insert_feed_hk_account_groups @Action='" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@ParentAccountGroupNumber='" + ParentAccountGroupNumber + "',@AccountGroupDescription='" + AccountGroupDescription + "',@AccountGroupDigits='" + AccountGroupDigits + "',@AccountGroupPic='" + AccountGroupPic + "',@SearchString='" + @SearchString + "',@AccountHeadNumber=@AccountHeadNumber output,@ReturnCode=@ReturnCode output ; select @AccountGroupNumber as AccountGroupNumber,@ReturnCode as ReturnCode");
                if (dt.Tables.Count > 0)
                {
                    if (dt.Tables[dt.Tables.Count - 1].Rows.Count > 0)
                    {
                        Api.AccountHeadNumber = dt.Tables[dt.Tables.Count - 1].Rows[0]["AccountHeadNumber"].ToString();
                        Api.ReturnCode = dt.Tables[dt.Tables.Count - 1].Rows[0]["ReturnCode"].ToString();
                    }
                }
            }       
            else if (ActionType == "Delete")
            {
                dt = con.GetRecordWithDataset("declare @AccountGroupNumber nvarchar(100)='" + AccountGroupNumber + "',@ReturnCode nvarchar(100)='" + ReturnCode + "'; exec glivebooks.dbo.crm_insert_feed_hk_account_groups @Action='" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@ParentAccountGroupNumber='" + ParentAccountGroupNumber + "',@AccountGroupDescription='" + AccountGroupDescription + "',@AccountGroupDigits='" + AccountGroupDigits + "',@AccountGroupPic='" + AccountGroupPic + "',@SearchString='" + @SearchString + "',@AccountHeadNumber=@AccountHeadNumber output,@ReturnCode=@ReturnCode output ; select @AccountGroupNumber as AccountGroupNumber,@ReturnCode as ReturnCode");
                if (dt.Tables.Count > 0)
                {
                    if (dt.Tables[dt.Tables.Count - 1].Rows.Count > 0)
                    {
                        Api.AccountHeadNumber = dt.Tables[dt.Tables.Count - 1].Rows[0]["AccountHeadNumber"].ToString();
                        Api.ReturnCode = dt.Tables[dt.Tables.Count - 1].Rows[0]["ReturnCode"].ToString();
                    }
                }
            }
            else if (ActionType == "Get All")
            {
                DataSet Entri = con.GetRecordWithDataset("declare @AccountGroupNumber nvarchar(100)='" + AccountGroupNumber + "',@ReturnCode nvarchar(100)='" + ReturnCode + "'; exec glivebooks.dbo.crm_insert_feed_hk_account_groups @Action='" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@ParentAccountGroupNumber='" + ParentAccountGroupNumber + "',@AccountGroupDescription='" + AccountGroupDescription + "',@AccountGroupDigits='" + AccountGroupDigits + "',@AccountGroupPic='" + AccountGroupPic + "',@SearchString='" + @SearchString + "'");
                if (Entri.Tables.Count > 0)
                {
                    if (Entri.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < Entri.Tables[0].Rows.Count; i++)
                        {
                            AC_Head_Lsit.Add(new ACHeads()
                            {
                                EntityFeedChannelID = Entri.Tables[0].Rows[i]["EntityFeedChannelID"].ToString(),
                                AccountGroupDescription = Entri.Tables[0].Rows[i]["AccountGroupDescription"].ToString(),
                                AccountGroupDigits = Entri.Tables[0].Rows[i]["AccountGroupDigits"].ToString(),
                                AccountGroupNumber = Entri.Tables[0].Rows[i]["AccountGroupNumber"].ToString(),
                                AccountGroupPic = Entri.Tables[0].Rows[i]["AccountGroupPic"].ToString(),
                                AccountGroupTypeNumber = Entri.Tables[0].Rows[i]["AccountGroupTypeNumber"].ToString(),
                            });
                        }
                    }
                }
                Api.AC_Head_Lsit = AC_Head_Lsit;
            }
            return Json(Api, JsonRequestBehavior.AllowGet);
        }
        public ActionResult gvItemGroupTypes(string ActionType = "Create", string EntityFeedChannelID = "", string ItemGroupType = "", string ItemGroupTypeDigits = "", string RequireWarehouse = "", string ConsumptionPosting = "", string SearchString = "", string ItemGroupTypeNumber = "", string EntitySetID = "")
        {
            int Response = 0;
          
            string LoginFeedChannelID = "";
            IGroupsType itemsGroups = new IGroupsType();
            List<IGroupsType> _ItemGroupTypes = new List<IGroupsType>();       
            if (ActionType == "Create")
            {
                ActionType = "Insert";
                Response = con.InsertUpdateCommand("exec glivebooks.dbo.crm_insert_feed_hk_item_group_type @Action='" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@ItemGroupType='" + ItemGroupType + "',@ItemGroupTypeDigits='" + ItemGroupTypeDigits + "',@RequireWarehouse='" + RequireWarehouse + "',@ConsumptionPosting='" + ConsumptionPosting + "',@SearchString='" + SearchString + "',@ItemGroupTypeNumber='" + ItemGroupTypeNumber + "',@EntitySetID='" + EntitySetID + "'");

                itemsGroups.ItemGroupType = Response.ToString();

            }
            else if (ActionType == "Delete")
            {
                Response = con.InsertUpdateCommand("exec glivebooks.dbo.crm_insert_feed_hk_item_group_type @Action='" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@ItemGroupType='" + ItemGroupType + "',@ItemGroupTypeDigits='" + ItemGroupTypeDigits + "',@RequireWarehouse='" + RequireWarehouse + "',@ConsumptionPosting='" + ConsumptionPosting + "',@SearchString='" + SearchString + "',@ItemGroupTypeNumber='" + ItemGroupTypeNumber + "',@EntitySetID='" + EntitySetID + "'");
                itemsGroups.ItemGroupType = Response.ToString();
            }
            else if (ActionType == "Get All")
            {
                DataTable items = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_insert_feed_hk_item_group_type @Action='" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@ItemGroupType='" + ItemGroupType + "',@ItemGroupTypeDigits='" + ItemGroupTypeDigits + "',@RequireWarehouse='" + RequireWarehouse + "',@ConsumptionPosting='" + ConsumptionPosting + "',@SearchString='" + SearchString + "',@ItemGroupTypeNumber='" + ItemGroupTypeNumber + "',@EntitySetID='" + EntitySetID + "'");
                if (items.Rows.Count > 0)
                {
                    for (int i = 0; i < items.Rows.Count; i++)
                    {
                        _ItemGroupTypes.Add(new IGroupsType()
                        {
                            EntityFeedChannelID = items.Rows[i]["EntityFeedChannelID"].ToString(),
                            ItemGroupType = items.Rows[i]["ItemGroupType"].ToString(),
                            ItemGroupTypeNumber = items.Rows[i]["ItemGroupTypeNumber"].ToString(),
                            ItemGroupTypeDigits = items.Rows[i]["ItemGroupTypeDigits"].ToString(),
                            RequireWarehouse = items.Rows[i]["RequireWarehouse"].ToString(),
                            ConsumptionPosting = items.Rows[i]["ConsumptionPosting"].ToString(),
                            EntitySetID = items.Rows[i]["EntitySetID"].ToString(),
                            EntitySetName = items.Rows[i]["EntitySetName"].ToString(),
                        });
                    }
                }                                  
            }
            return Json(itemsGroups, JsonRequestBehavior.AllowGet);
        }
        public ActionResult gvItemGroups(string ActionType = "Create", string EntityFeedChannelID = "", string ParentItemGroupNumber = "", string ItemGroupDescrption = "", string ItemGroupDigits = "", string ItemGroupPic = "", string SearchString = "", string ItemGroupNumber = "", string ItemGroupTypeID = "", string MesurementUnitID = "", string HarmonicCode = "", string AlternativeUnitID = "", string ReturnCode = "", string DimensionSetID = "", string ItemInventoryCostingMethodID = "", string DimensionPresetWiseCosting = "", string WarehouseWiseCosting = "", string EntitySetID = "0")
        {
            int Response = 0;
            string LoginFeedChannelID = "";
            IGroups itemsGroups = new IGroups();
            List<IGroups> _item_groups = new List<IGroups>();

            if (ActionType == "Create")
            {
                ActionType = "Insert";
                Response = con.InsertUpdateCommand("exec glivebooks.dbo.crm_insert_feed_hk_item_group @Action='" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@ParentItemGroupNumber='" + ParentItemGroupNumber + "',@ItemGroupDescrption='" + ItemGroupDescrption + "',@ItemGroupDigits='" + ItemGroupDigits + "',@ItemGroupPic='" + ItemGroupPic + "',@SearchString='" + SearchString + "',@ItemGroupNumber='" + ItemGroupNumber + "',@MesurementUnitID='" + MesurementUnitID + "',@HarmonicCode='" + HarmonicCode + "',@AlternativeUnitID='" + AlternativeUnitID + "',@ReturnCode='" + ReturnCode + "',@DimensionSetID='" + DimensionSetID + "',@ItemInventoryCostingMethodID='" + ItemInventoryCostingMethodID + "',@DimensionPresetWiseCosting='" + DimensionPresetWiseCosting + "',@WarehouseWiseCosting='" + WarehouseWiseCosting + "',@EntitySetID='" + EntitySetID + "'");
                itemsGroups.ItemGroupNumber = Response.ToString();
            }
            else if (ActionType == "Delete" || ActionType == "Delete All")
            {
                Response = con.InsertUpdateCommand("exec glivebooks.dbo.crm_insert_feed_hk_item_group @Action='" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@ParentItemGroupNumber='" + ParentItemGroupNumber + "',@ItemGroupDescrption='" + ItemGroupDescrption + "',@ItemGroupDigits='" + ItemGroupDigits + "',@ItemGroupPic='" + ItemGroupPic + "',@SearchString='" + SearchString + "',@ItemGroupNumber='" + ItemGroupNumber + "',@MesurementUnitID='" + MesurementUnitID + "',@HarmonicCode='" + HarmonicCode + "',@AlternativeUnitID='" + AlternativeUnitID + "',@ReturnCode='" + ReturnCode + "',@DimensionSetID='" + DimensionSetID + "',@ItemInventoryCostingMethodID='" + ItemInventoryCostingMethodID + "',@DimensionPresetWiseCosting='" + DimensionPresetWiseCosting + "',@WarehouseWiseCosting='" + WarehouseWiseCosting + "',@EntitySetID='" + EntitySetID + "'");
                itemsGroups.ItemGroupNumber = Response.ToString();
            }
            else if (ActionType == "Get All")
            {
                DataTable items = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_insert_feed_hk_item_group @Action='" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@ParentItemGroupNumber='" + ParentItemGroupNumber + "',@ItemGroupDescrption='" + ItemGroupDescrption + "',@ItemGroupDigits='" + ItemGroupDigits + "',@ItemGroupPic='" + ItemGroupPic + "',@SearchString='" + SearchString + "',@ItemGroupNumber='" + ItemGroupNumber + "',@MesurementUnitID='" + MesurementUnitID + "',@HarmonicCode='" + HarmonicCode + "',@AlternativeUnitID='" + AlternativeUnitID + "',@ReturnCode='" + ReturnCode + "',@DimensionSetID='" + DimensionSetID + "',@ItemInventoryCostingMethodID='" + ItemInventoryCostingMethodID + "',@DimensionPresetWiseCosting='" + DimensionPresetWiseCosting + "',@WarehouseWiseCosting='" + WarehouseWiseCosting + "',@EntitySetID='" + EntitySetID + "'");
                if (items.Rows.Count > 0)
                {
                    for (int i = 0; i < items.Rows.Count; i++)
                    {
                        _item_groups.Add(new IGroups()
                        {
                            EntityFeedChannelID = items.Rows[i]["EntityFeedChannelID"].ToString(),
                            ItemGroupTypeID = items.Rows[i]["ItemGroupTypeNumber"].ToString(),
                            ItemGroupDescrption = items.Rows[i]["ItemGroupDescrption"].ToString(),
                            ItemGroupDigits = items.Rows[i]["ItemGroupDigits"].ToString(),
                            ItemGroupNumber = items.Rows[i]["ItemGroupNumber"].ToString(),
                            ItemGroupPic = items.Rows[i]["ItemGroupPic"].ToString(),
                            MesurementUnitID = items.Rows[i]["MesurementUnitID"].ToString(),
                            AlternativeUnitID = items.Rows[i]["AlternativeUnitID"].ToString(),
                            HarmonicCode = items.Rows[i]["HarmonicCode"].ToString(),
                            MesurementUnit = items.Rows[i]["MesurementUnit"].ToString(),
                            AlternativeUnit = items.Rows[i]["AlternativeUnit"].ToString(),
                            ItemGroupType = items.Rows[i]["ItemGroupType"].ToString(),
                            Setdescription = items.Rows[i]["Setdescription"].ToString(),
                            DimensionSetID = items.Rows[i]["DimensionSetID"].ToString(),
                            ItemInventoryCostingMethod = items.Rows[i]["ItemInventoryCostingMethod"].ToString(),
                            ItemInventoryCostingMethodID = items.Rows[i]["ItemInventoryCostingMethodID"].ToString(),
                            DimensionPresetWiseCosting = items.Rows[i]["DimensionPresetWiseCosting"].ToString(),
                            WarehouseWiseCosting = items.Rows[i]["WarehouseWiseCosting"].ToString(),

                        });
                    }
                }
                itemsGroups._item_groups = _item_groups;
            }                 
            return Json(itemsGroups, JsonRequestBehavior.AllowGet);
        }
        public ActionResult gvItems(string ActionType = "Create", string EntityFeedChannelID = "", string ParentAccountGroupNumber = "", string ItemShortName = "", string ItemDescription = "", string ItemDigits = "", string ItemGroupNumber = "", string ItemGroupTypeNumber = "", string ItemWt = "", string ItemWtUnit = "", string ItemLength = "", string ItemBreadth = "", string ItemHeight = "", string ItemLengthUnit = "", string LinkedtoStockUnitID = "", string SearchString = "", string ItemNumber = "", string ReturnCode = "", string ItemImages = "", string EntitySetID = "0", string TrasnactionTypeID = "0")
        {
            int Response = 0;
            string LoginFeedChannelID = "";
            gvItems itemsGroups = new gvItems();
            List<gvItems> _item_groups = new List<gvItems>();
            if (ActionType == "Create")
            {
                ActionType = "Insert";
                Response = con.InsertUpdateCommand("exec glivebooks.dbo.crm_insert_feed_hk_item @Action='" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@ParentAccountGroupNumber='" + ParentAccountGroupNumber + "',@ItemShortName='" + ItemShortName + "',@ItemDescription='" + ItemDescription + "',@ItemDigits='" + ItemDigits + "',@ItemGroupNumber='" + ItemGroupNumber + "',@ItemGroupTypeNumber='" + ItemGroupTypeNumber + "',@ItemWt='" + ItemWt + "',@ItemWtUnit='" + ItemWtUnit + "',@ItemLength='" + ItemLength + "',@ItemBreadth='" + ItemBreadth + "',@ItemHeight='" + ItemHeight + "',@ItemLengthUnit='" + ItemLengthUnit + "',@SearchString='" + SearchString + "',@LinkedtoStockUnitID='" + LinkedtoStockUnitID + "',@ItemNumber='" + ItemNumber + "',@ReturnCode='" + ReturnCode + "',@ItemImages='" + ItemImages + "',@EntitySetID='" + EntitySetID + "',@TrasnactionTypeID='" + TrasnactionTypeID + "'");
                itemsGroups.ItemNumber = Response.ToString();
            }
            else if (ActionType == "Delete")
            {
                Response = con.InsertUpdateCommand("exec glivebooks.dbo.crm_insert_feed_hk_item @Action='" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@ParentAccountGroupNumber='" + ParentAccountGroupNumber + "',@ItemShortName='" + ItemShortName + "',@ItemDescription='" + ItemDescription + "',@ItemDigits='" + ItemDigits + "',@ItemGroupNumber='" + ItemGroupNumber + "',@ItemGroupTypeNumber='" + ItemGroupTypeNumber + "',@ItemWt='" + ItemWt + "',@ItemWtUnit='" + ItemWtUnit + "',@ItemLength='" + ItemLength + "',@ItemBreadth='" + ItemBreadth + "',@ItemHeight='" + ItemHeight + "',@ItemLengthUnit='" + ItemLengthUnit + "',@SearchString='" + SearchString + "',@LinkedtoStockUnitID='" + LinkedtoStockUnitID + "',@ItemNumber='" + ItemNumber + "',@ReturnCode='" + ReturnCode + "',@ItemImages='" + ItemImages + "',@EntitySetID='" + EntitySetID + "',@TrasnactionTypeID='" + TrasnactionTypeID + "'");
                itemsGroups.ItemNumber = Response.ToString();
            }
            else if (ActionType == "Get")
            {
                DataTable items = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_insert_feed_hk_item @Action='" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@ParentAccountGroupNumber='" + ParentAccountGroupNumber + "',@ItemShortName='" + ItemShortName + "',@ItemDescription='" + ItemDescription + "',@ItemDigits='" + ItemDigits + "',@ItemGroupNumber='" + ItemGroupNumber + "',@ItemGroupTypeNumber='" + ItemGroupTypeNumber + "',@ItemWt='" + ItemWt + "',@ItemWtUnit='" + ItemWtUnit + "',@ItemLength='" + ItemLength + "',@ItemBreadth='" + ItemBreadth + "',@ItemHeight='" + ItemHeight + "',@ItemLengthUnit='" + ItemLengthUnit + "',@SearchString='" + SearchString + "',@LinkedtoStockUnitID='" + LinkedtoStockUnitID + "',@ItemNumber='" + ItemNumber + "',@ReturnCode='" + ReturnCode + "',@ItemImages='" + ItemImages + "',@EntitySetID='" + EntitySetID + "',@TrasnactionTypeID='" + TrasnactionTypeID + "'");
                if (items.Rows.Count > 0)
                {
                    for (int i = 0; i < items.Rows.Count; i++)
                    {
                        _item_groups.Add(new gvItems()
                        {
                            EntityFeedChannelID = items.Rows[i]["EntityFeedChannelID"].ToString(),
                            ItemShortName = items.Rows[i]["ItemShortName"].ToString(),
                            ItemDescription = items.Rows[i]["ItemDescription"].ToString(),
                            ItemDigits = items.Rows[i]["ItemDigits"].ToString(),
                            ItemNumber = items.Rows[i]["ItemNumber"].ToString(),
                            ItemGroupNumber = items.Rows[i]["ItemGroupNumber"].ToString(),
                            ItemGroupTypeNumber = items.Rows[i]["ItemGroupTypeNumber"].ToString(),
                            ItemWt = items.Rows[i]["ItemWt"].ToString(),
                            ItemWtUnit = items.Rows[i]["ItemWtUnit"].ToString(),
                            ItemLength = items.Rows[i]["ItemLength"].ToString(),
                            ItemBreadth = items.Rows[i]["ItemBreadth"].ToString(),
                            ItemHeight = items.Rows[i]["ItemHeight"].ToString(),
                            ItemLengthUnit = items.Rows[i]["ItemLengthUnit"].ToString(),
                            LinkedtoStockUnitID = items.Rows[i]["LinkedtoStockUnitID"].ToString(),
                            FeedID = items.Rows[i]["FeedID"].ToString(),
                            ItemGroupDescrption = items.Rows[i]["ItemGroupDescrption"].ToString(),
                            ItemGroupType = items.Rows[i]["ItemGroupType"].ToString(),
                            EntitySetID = items.Rows[i]["EntitySetID"].ToString(),
                            ItemQUnitName = items.Rows[i]["ItemQUnitName"].ToString(),
                            ItemWtUnitName = items.Rows[i]["ItemWtUnitName"].ToString(),
                            ItemLengthUnitName = items.Rows[i]["ItemLengthUnitName"].ToString(),
                            SetDescription = items.Rows[i]["SetDescription"].ToString(),
                            StockUnitName = items.Rows[i]["StockUnitName"].ToString(),
                            TotalPrice = items.Rows[i]["TotalPrice"].ToString(),
                            Currency = items.Rows[i]["Currency"].ToString(),
                            ItemQuantityUnitName = items.Rows[i]["ItemQuantityUnitName"].ToString(),
                            QuantityUnitID = items.Rows[i]["QuantityUnitID"].ToString(),
                            DimensionSetID = items.Rows[i]["DimensionSetID"].ToString(),
                        });
                    }
                }
                itemsGroups._item_groups = _item_groups;
            }
                                        
            return Json(itemsGroups, JsonRequestBehavior.AllowGet);
        }

        public ActionResult gvaddPageMember(string PageFeedChannelID = "", string FriendContactID = "",string FriendFeedChannelID="")
        {
            string LoginID = "";
            int Response = 0;
            string ResponseStatus = "";            
                Response = con.InsertUpdateCommand("exec glivebooks.dbo.crm_feed_invite_friends @LoginID='" + LoginID + "',@FeedChannelID='" + PageFeedChannelID + "',@FriendContactID='" + FriendContactID + "',@FriendFeedChannelID='" + FriendFeedChannelID + "'");
                ResponseStatus = "Member Add";                          
            return Json(ResponseStatus, JsonRequestBehavior.AllowGet);
        }
        public ActionResult gvaddGroupsworkteam( string LoginID = "", string GroupWorkTeamFeedChannelID = "",  string FriendFeedChannelID = "")
        {
            int Response = 0;
            string ResponseStatus = "";
            string FriendContactID = "";
            Response = con.InsertUpdateCommand("exec glivebooks.dbo.crm_feed_invite_friends @LoginID='" + LoginID + "',@FeedChannelID='" + GroupWorkTeamFeedChannelID + "',@FriendContactID='" + FriendContactID + "',@FriendFeedChannelID='" + FriendFeedChannelID + "'");
            ResponseStatus = "Member Add";
            return Json(ResponseStatus, JsonRequestBehavior.AllowGet);
        }
        public ActionResult gvAddFriend(string LoginID = "", string LoginFeedChannelID = "", string FriendFeedChannelID = "")
        {
            int Response = 0;
            string ResponseStatus = "";
            string FriendContactID = "";
            Response = con.InsertUpdateCommand("exec glivebooks.dbo.crm_feed_invite_friends @LoginID='" + LoginID + "',@FeedChannelID='" + LoginFeedChannelID + "',@FriendContactID='" + FriendContactID + "',@FriendFeedChannelID='" + FriendFeedChannelID + "'");
            ResponseStatus = "Add Member";
            return Json(ResponseStatus, JsonRequestBehavior.AllowGet);
        }


        public ActionResult gv_create_user(string applicantid = "", string Name = "", string MobileNo = "", string Email = "", string DOB = "", string Password = "", string FirstName = "", string LastName = "")
        {
            ApiKeys Api = new ApiKeys();
            DataSet dt;
             applicantid = "";
                dt = con.GetRecordWithDataset("declare @applicantid nvarchar(100)='"+ applicantid + "'; exec ode.dbo.Appregistration_final @Gender='',@Name='"+ Name + "',@mobile_no='"+ MobileNo + "',@Email='"+ Email + "',@dob='"+ DOB + "',@bankid='',@country_code='',@medium='',@password='"+ Password + "',@fbid='',@fname='"+ FirstName + "',@lname='"+ LastName + "',@statusquery='',@Income_typeid='',@Citizenship_typeid='',@emailcheck='',@applicantid=@applicantid output;select @applicantid as applicantid");
                if (dt.Tables.Count > 0)
                {
                if (dt.Tables[dt.Tables.Count - 1].Rows.Count > 0)                    
                {
                    Api.ApplicantId = dt.Tables[dt.Tables.Count - 1].Rows[0]["applicantid"].ToString();
                    applicantid = dt.Tables[dt.Tables.Count - 1].Rows[0]["applicantid"].ToString();
                }
                }        
            DataSet ds = con.GetRecordWithDataset("exec glivebooks.[dbo].[crm_get_feed_login_details] '" + applicantid + "'");
            if (ds.Tables[0].Rows.Count > 0)
            {
                Api.FeedChannelID = ds.Tables[0].Rows[0]["FeedChannel_ID"].ToString();
            }
            return Json(Api, JsonRequestBehavior.AllowGet);
        }


        public ActionResult gvTransaction(string ActionType = "", string LoginFeedChannelID = "", string EntityFeedChannelID = "", string TransactionTypeID = "", string InterCompanyTransaction = "", string InterCompanyUniversalTransactionID = "", string TransactionDateTime = "", string LineID = "", string AccountHeadNumber = "", string FeedChannelID = "", string Currency = "", string Amount = "", string UniversalTransactionID = "", string NotesID = "", string Notes = "", string DueDate = "", string Confirmed = "", string PostInterCompany = "", string DueDateID = "", string ReminderID = "", string ReminderMessage = "", string PaymentTermID = "0", string DimensionSetID = "", string PresetID = "", string DimensionID = "", string DimensionValueID = "", string PaymentInstrumentChannelID = "", string InstrumentAcquirerID = "", string InstrumentID = "", string InstrumentDate = "", string PaymentStatusID = "", string InstrumentNotes = "", string Reconciled = "", string RecoNote = "", string RecoDateTime = "", string PostingTypeID = "0", string AddressID = "0", string TaxCode = "", string TaxPercentage = "", string TaxAddressID = "", string TaxSectionCode = "", string TaxForLineID = "0", string DimensionIDs = "", string DimensionValueIDs = "")
        {

            GvTransaction T_Lines = new GvTransaction();
            List<GvTransaction> _Transaction_Header_Lines = new List<GvTransaction>();
            List<GvTransaction> _Transaction_Details_Lines = new List<GvTransaction>();
            List<GvTransaction> _Transaction_Entity_Details = new List<GvTransaction>();
            List<GvTransaction> _Transaction_Notes = new List<GvTransaction>();
            List<GvTransaction> _Transaction_Gst_Lines = new List<GvTransaction>();
            List<GvTransaction> _Transaction_Item_Lines = new List<GvTransaction>();
            DataSet dt;
            if (TransactionDateTime == null || TransactionDateTime == "")
            {
                TransactionDateTime = "";
            }
            else
            {
                DateTime oDate = Convert.ToDateTime(TransactionDateTime);
                TransactionDateTime = oDate.ToString("MM/dd/yyyy hh:mm tt");
            }
            if (DueDate == null || DueDate == "")
            {
                DueDate = "";
            }
            else
            {
                DateTime oDate = Convert.ToDateTime(DueDate);
                DueDate = oDate.ToString("MM/dd/yyyy hh:mm tt");
            }
            if (InstrumentDate == null || InstrumentDate == "")
            {
                InstrumentDate = "";
            }
            else
            {
                DateTime Dates = Convert.ToDateTime(InstrumentDate);
                InstrumentDate = Dates.ToString("MM/dd/yyyy hh:mm tt");
            }

            if (RecoDateTime == null || RecoDateTime == "")
            {
                RecoDateTime = "";
            }
            else
            {
                DateTime Datesss = Convert.ToDateTime(RecoDateTime);
                RecoDateTime = Datesss.ToString("MM/dd/yyyy hh:mm tt");
            }
            if (ActionType == "DeleteAllLines")
            {
                ActionType = "Delete";
            }

            if (ActionType == "Post")
            {
                ActionType = "Post";
                dt = con.GetRecordWithDataset("declare @ReturnValue int=0,@UniversalTransactionID int='" + UniversalTransactionID + "' exec glivebooks.[dbo].[crm_insert_feed_hk_transaction] @Action='" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@TransactionTypeID='" + TransactionTypeID + "',@InterCompanyUniversalTransactionID='" + InterCompanyUniversalTransactionID + "',@TransactionDateTime='" + TransactionDateTime + "',@LineID='" + LineID + "',@AccountHeadNumber='" + AccountHeadNumber + "',@FeedChannelID='" + FeedChannelID + "',@Currency='" + Currency + "',@Amount='" + Amount + "',@UniversalTransactionID='" + UniversalTransactionID + "',@NotesID='" + NotesID + "',@Notes='" + Notes + "',@PostInterCompany='" + PostInterCompany + "',@Confirmed='" + Confirmed + "',@DueDate='" + DueDate + "',@DueDateID='" + DueDateID + "',@ReminderID='" + ReminderID + "',@ReminderMessage='" + ReminderMessage + "',@PaymentTermID='" + PaymentTermID + "',@DimensionSetID='" + DimensionSetID + "',@PresetID='" + PresetID + "',@DimensionID='" + DimensionID + "',@DimensionValueID='" + DimensionValueID + "',@PaymentInstrumentChannelID='" + PaymentInstrumentChannelID + "',@InstrumentAcquirerID='" + InstrumentAcquirerID + "',@InstrumentID='" + InstrumentID + "',@InstrumentDate='" + InstrumentDate + "',@PaymentStatusID='" + PaymentStatusID + "',@InstrumentNotes='" + InstrumentNotes + "',@Reconciled='" + Reconciled + "',@RecoNote='" + RecoNote + "',@RecoDateTime='" + RecoDateTime + "',@PostingTypeID='" + PostingTypeID + "',@AddressID='" + AddressID + "',@TaxCode='" + TaxCode + "',@TaxPercentage='" + TaxPercentage + "',@TaxAddressID='" + TaxAddressID + "',@TaxSectionCode='" + TaxSectionCode + "',@TaxForLineID='" + TaxForLineID + "',@DimensionIDs='" + DimensionIDs + "',@DimensionValueIDs='" + DimensionValueIDs + "',@ReturnValue=@ReturnValue output,@UniversalTransactionID=@UniversalTransactionID output select @ReturnValue as ReturnValue,select @UniversalTransactionID as UniversalTransactionID");
                if (dt.Tables.Count > 0)
                {
                    if (dt.Tables[dt.Tables.Count - 1].Rows.Count > 0)
                    {
                        T_Lines.ReturnValue = dt.Tables[dt.Tables.Count - 1].Rows[0]["ReturnValue"].ToString();
                        T_Lines.UniversalTransactionID = dt.Tables[dt.Tables.Count - 1].Rows[0]["UniversalTransactionID"].ToString();
                    }
                }
                if(T_Lines.ReturnValue == "-1")
                {
                    T_Lines.ResponseStatus = "Credits, Debits  are different";
                }
                else 
                {
                    T_Lines.ResponseStatus = "Posted";
                }
                return Json(T_Lines, JsonRequestBehavior.AllowGet);
            }
            if (ActionType == "Create")
            {
                ActionType = "Insert";
                dt = con.GetRecordWithDataset("declare @ReturnValue int=0,@UniversalTransactionID int='" + UniversalTransactionID + "' exec glivebooks.[dbo].[crm_insert_feed_hk_transaction] @Action='" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@TransactionTypeID='" + TransactionTypeID + "',@InterCompanyUniversalTransactionID='" + InterCompanyUniversalTransactionID + "',@TransactionDateTime='" + TransactionDateTime + "',@LineID='" + LineID + "',@AccountHeadNumber='" + AccountHeadNumber + "',@FeedChannelID='" + FeedChannelID + "',@Currency='" + Currency + "',@Amount='" + Amount + "',@UniversalTransactionID='" + UniversalTransactionID + "',@NotesID='" + NotesID + "',@Notes='" + Notes + "',@PostInterCompany='" + PostInterCompany + "',@Confirmed='" + Confirmed + "',@DueDate='" + DueDate + "',@DueDateID='" + DueDateID + "',@ReminderID='" + ReminderID + "',@ReminderMessage='" + ReminderMessage + "',@PaymentTermID='" + PaymentTermID + "',@DimensionSetID='" + DimensionSetID + "',@PresetID='" + PresetID + "',@DimensionID='" + DimensionID + "',@DimensionValueID='" + DimensionValueID + "',@PaymentInstrumentChannelID='" + PaymentInstrumentChannelID + "',@InstrumentAcquirerID='" + InstrumentAcquirerID + "',@InstrumentID='" + InstrumentID + "',@InstrumentDate='" + InstrumentDate + "',@PaymentStatusID='" + PaymentStatusID + "',@InstrumentNotes='" + InstrumentNotes + "',@Reconciled='" + Reconciled + "',@RecoNote='" + RecoNote + "',@RecoDateTime='" + RecoDateTime + "',@PostingTypeID='" + PostingTypeID + "',@AddressID='" + AddressID + "',@TaxCode='" + TaxCode + "',@TaxPercentage='" + TaxPercentage + "',@TaxAddressID='" + TaxAddressID + "',@TaxSectionCode='" + TaxSectionCode + "',@TaxForLineID='" + TaxForLineID + "',@DimensionIDs='" + DimensionIDs + "',@DimensionValueIDs='" + DimensionValueIDs + "',@ReturnValue=@ReturnValue output,@UniversalTransactionID=@UniversalTransactionID output select @ReturnValue as ReturnValue,select @UniversalTransactionID as UniversalTransactionID");
                if (dt.Tables.Count > 0)
                {
                    if (dt.Tables[dt.Tables.Count - 1].Rows.Count > 0)
                    {
                        T_Lines.ReturnValue = dt.Tables[dt.Tables.Count - 1].Rows[0]["ReturnValue"].ToString();
                        T_Lines.UniversalTransactionID = dt.Tables[dt.Tables.Count - 1].Rows[0]["UniversalTransactionID"].ToString();
                    }
                }
                return Json(T_Lines, JsonRequestBehavior.AllowGet);
            }
            else if (ActionType == "Delete" || ActionType == "Delete All")
            {
                dt = con.GetRecordWithDataset("declare @ReturnValue int=0,@UniversalTransactionID int='" + UniversalTransactionID + "' exec glivebooks.[dbo].[crm_insert_feed_hk_transaction] @Action='" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@TransactionTypeID='" + TransactionTypeID + "',@InterCompanyUniversalTransactionID='" + InterCompanyUniversalTransactionID + "',@TransactionDateTime='" + TransactionDateTime + "',@LineID='" + LineID + "',@AccountHeadNumber='" + AccountHeadNumber + "',@FeedChannelID='" + FeedChannelID + "',@Currency='" + Currency + "',@Amount='" + Amount + "',@UniversalTransactionID='" + UniversalTransactionID + "',@NotesID='" + NotesID + "',@Notes='" + Notes + "',@PostInterCompany='" + PostInterCompany + "',@Confirmed='" + Confirmed + "',@DueDate='" + DueDate + "',@DueDateID='" + DueDateID + "',@ReminderID='" + ReminderID + "',@ReminderMessage='" + ReminderMessage + "',@PaymentTermID='" + PaymentTermID + "',@DimensionSetID='" + DimensionSetID + "',@PresetID='" + PresetID + "',@DimensionID='" + DimensionID + "',@DimensionValueID='" + DimensionValueID + "',@PaymentInstrumentChannelID='" + PaymentInstrumentChannelID + "',@InstrumentAcquirerID='" + InstrumentAcquirerID + "',@InstrumentID='" + InstrumentID + "',@InstrumentDate='" + InstrumentDate + "',@PaymentStatusID='" + PaymentStatusID + "',@InstrumentNotes='" + InstrumentNotes + "',@Reconciled='" + Reconciled + "',@RecoNote='" + RecoNote + "',@RecoDateTime='" + RecoDateTime + "',@PostingTypeID='" + PostingTypeID + "',@AddressID='" + AddressID + "',@TaxCode='" + TaxCode + "',@TaxPercentage='" + TaxPercentage + "',@TaxAddressID='" + TaxAddressID + "',@TaxSectionCode='" + TaxSectionCode + "',@TaxForLineID='" + TaxForLineID + "',@DimensionIDs='" + DimensionIDs + "',@DimensionValueIDs='" + DimensionValueIDs + "',@ReturnValue=@ReturnValue output,@UniversalTransactionID=@UniversalTransactionID output select @ReturnValue as ReturnValue,select @UniversalTransactionID as UniversalTransactionID");
                if (dt.Tables.Count > 0)
                {
                    if (dt.Tables[dt.Tables.Count - 1].Rows.Count > 0)
                    {
                        T_Lines.ReturnValue = dt.Tables[dt.Tables.Count - 1].Rows[0]["ReturnValue"].ToString();
                        T_Lines.UniversalTransactionID = dt.Tables[dt.Tables.Count - 1].Rows[0]["UniversalTransactionID"].ToString();
                    }
                }
                return Json(T_Lines, JsonRequestBehavior.AllowGet);
            }
            else if (ActionType == "Get")
            {
                DataSet Transac_Lines = con.GetRecordWithDataset("declare @ReturnValue int=0,@UniversalTransactionID int='" + UniversalTransactionID + "' exec glivebooks.[dbo].[crm_insert_feed_hk_transaction] @Action='" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@TransactionTypeID='" + TransactionTypeID + "',@InterCompanyUniversalTransactionID='" + InterCompanyUniversalTransactionID + "',@TransactionDateTime='" + TransactionDateTime + "',@LineID='" + LineID + "',@AccountHeadNumber='" + AccountHeadNumber + "',@FeedChannelID='" + FeedChannelID + "',@Currency='" + Currency + "',@Amount='" + Amount + "',@UniversalTransactionID='" + UniversalTransactionID + "',@NotesID='" + NotesID + "',@Notes='" + Notes + "',@PostInterCompany='" + PostInterCompany + "',@Confirmed='" + Confirmed + "',@DueDate='" + DueDate + "',@DueDateID='" + DueDateID + "',@ReminderID='" + ReminderID + "',@ReminderMessage='" + ReminderMessage + "',@PaymentTermID='" + PaymentTermID + "',@DimensionSetID='" + DimensionSetID + "',@PresetID='" + PresetID + "',@DimensionID='" + DimensionID + "',@DimensionValueID='" + DimensionValueID + "',@PaymentInstrumentChannelID='" + PaymentInstrumentChannelID + "',@InstrumentAcquirerID='" + InstrumentAcquirerID + "',@InstrumentID='" + InstrumentID + "',@InstrumentDate='" + InstrumentDate + "',@PaymentStatusID='" + PaymentStatusID + "',@InstrumentNotes='" + InstrumentNotes + "',@Reconciled='" + Reconciled + "',@RecoNote='" + RecoNote + "',@RecoDateTime='" + RecoDateTime + "',@PostingTypeID='" + PostingTypeID + "',@AddressID='" + AddressID + "',@TaxCode='" + TaxCode + "',@TaxPercentage='" + TaxPercentage + "',@TaxAddressID='" + TaxAddressID + "',@TaxSectionCode='" + TaxSectionCode + "',@TaxForLineID='" + TaxForLineID + "',@DimensionIDs='" + DimensionIDs + "',@DimensionValueIDs='" + DimensionValueIDs + "',@ReturnValue=@ReturnValue output,@UniversalTransactionID=@UniversalTransactionID output select @ReturnValue as ReturnValue,select @UniversalTransactionID as UniversalTransactionID");
                if (Transac_Lines.Tables.Count > 0)
                {
                    if (Transac_Lines.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < Transac_Lines.Tables[0].Rows.Count; i++)
                        {
                            _Transaction_Header_Lines.Add(new GvTransaction()
                            {
                                EntityFeedChannelID = Transac_Lines.Tables[0].Rows[i]["EntityFeedChannelID"].ToString(),
                                UniversalTransactionID = Transac_Lines.Tables[0].Rows[i]["UniversalTransactionID"].ToString(),
                                TransactionDateTIme = Transac_Lines.Tables[0].Rows[i]["TransactionDateTIme"].ToString(),
                                TransactionTypeID = Transac_Lines.Tables[0].Rows[i]["TransactionTypeID"].ToString(),
                                TransacionSeriesVar = Transac_Lines.Tables[0].Rows[i]["TransacionSeriesVar"].ToString(),
                                TransactionID = Transac_Lines.Tables[0].Rows[i]["TransactionID"].ToString(),
                                TransactionPrintID = Transac_Lines.Tables[0].Rows[i]["TransactionPrintID"].ToString(),
                                OriginatingUTID = Transac_Lines.Tables[0].Rows[i]["OriginatingUTID"].ToString(),
                                TransactionStatusID = Transac_Lines.Tables[0].Rows[i]["TransactionStatusID"].ToString(),
                                PresetID = Transac_Lines.Tables[0].Rows[i]["PresetID"].ToString(),
                                Confirmed = Transac_Lines.Tables[0].Rows[i]["Confirmed"].ToString(),
                                PostingTypeID = Transac_Lines.Tables[0].Rows[i]["PostingTypeID"].ToString(),
                                AddressID = Transac_Lines.Tables[0].Rows[i]["AddressID"].ToString(),
                                TransactionType = Transac_Lines.Tables[0].Rows[i]["TransactionType"].ToString(),
                                TransactionTypeLogo = Transac_Lines.Tables[0].Rows[i]["TransactionTypeLogo"].ToString(),
                                TransactionTypeAction = Transac_Lines.Tables[0].Rows[i]["TransactionTypeAction"].ToString(),
                                FormattedTtransactionDate = Transac_Lines.Tables[0].Rows[i]["FormattedTtransactionDate"].ToString(),
                                FormatTime = Transac_Lines.Tables[0].Rows[i]["FormatTime"].ToString(),
                                Title = Transac_Lines.Tables[0].Rows[i]["Title"].ToString(),
                                Mobile = Transac_Lines.Tables[0].Rows[i]["Mobile"].ToString(),
                                Email = Transac_Lines.Tables[0].Rows[i]["Email"].ToString(),
                                Amount = Transac_Lines.Tables[0].Rows[i]["Amount"].ToString(),
                                AmountInWords = Transac_Lines.Tables[0].Rows[i]["AmountInWords"].ToString(),
                                ReturnValue = Transac_Lines.Tables[0].Rows[i]["ReturnValue"].ToString(),

                            });
                        }
                    }
                    if (Transac_Lines.Tables[1].Rows.Count > 0)
                    {
                        for (int i = 0; i < Transac_Lines.Tables[1].Rows.Count; i++)
                        {
                            _Transaction_Details_Lines.Add(new GvTransaction()
                            {
                                EntityFeedChannelID = Transac_Lines.Tables[1].Rows[i]["EntityFeedChannelID"].ToString(),
                                UniversalTransactionID = Transac_Lines.Tables[1].Rows[i]["UniversalTransactionID"].ToString(),
                                LineID = Transac_Lines.Tables[1].Rows[i]["LineID"].ToString(),
                                AccountHeadNumber = Transac_Lines.Tables[1].Rows[i]["AccountHeadNumber"].ToString(),
                                Currency = Transac_Lines.Tables[1].Rows[i]["Currency"].ToString(),
                                Amount = Transac_Lines.Tables[1].Rows[i]["Amount"].ToString(),
                                TransactionLineStatusID = Transac_Lines.Tables[1].Rows[i]["TransactionLineStatusID"].ToString(),
                                Reconciled = Transac_Lines.Tables[1].Rows[i]["Reconciled"].ToString(),
                                RecoNote = Transac_Lines.Tables[1].Rows[i]["RecoNote"].ToString(),
                                TaxCode = Transac_Lines.Tables[1].Rows[i]["TaxCode"].ToString(),
                                TaxPercentage = Transac_Lines.Tables[1].Rows[i]["TaxPercentage"].ToString(),
                                TaxAddressID = Transac_Lines.Tables[1].Rows[i]["TaxAddressID"].ToString(),
                                TaxSectionCode = Transac_Lines.Tables[1].Rows[i]["TaxSectionCode"].ToString(),
                                RecoDateTime = Transac_Lines.Tables[1].Rows[i]["RecoDateTime"].ToString(),
                                ItemLineID = Transac_Lines.Tables[1].Rows[i]["ItemLineID"].ToString(),
                                TaxForLineID = Transac_Lines.Tables[1].Rows[i]["TaxForLineID"].ToString(),
                                AccountHeadDescription = Transac_Lines.Tables[1].Rows[i]["AccountHeadDescription"].ToString(),
                                AccountHeadDigits = Transac_Lines.Tables[1].Rows[i]["AccountHeadDigits"].ToString(),
                                ControlAccount = Transac_Lines.Tables[1].Rows[i]["ControlAccount"].ToString(),
                                AccountGroupNumber = Transac_Lines.Tables[1].Rows[i]["AccountGroupNumber"].ToString(),
                                AccountHeadPic = Transac_Lines.Tables[1].Rows[i]["AccountHeadPic"].ToString(),
                                AccountGroupTypeNumber = Transac_Lines.Tables[1].Rows[i]["AccountGroupTypeNumber"].ToString(),
                                ReconcileTransactions = Transac_Lines.Tables[1].Rows[i]["ReconcileTransactions"].ToString(),
                                BankCode = Transac_Lines.Tables[1].Rows[i]["BankCode"].ToString(),
                                BankAccountNumber = Transac_Lines.Tables[1].Rows[i]["BankAccountNumber"].ToString(),
                                AccoountOrEntity = Transac_Lines.Tables[1].Rows[i]["AccoountOrEntity"].ToString(),
                                AccountGroupDescription = Transac_Lines.Tables[1].Rows[i]["AccountGroupDescription"].ToString(),
                                TransactionStatusID = Transac_Lines.Tables[1].Rows[i]["TransactionStatusID"].ToString(),
                                FormattedAmount = Transac_Lines.Tables[1].Rows[i]["FormattedAmount"].ToString(),
                                AmountInWords = Transac_Lines.Tables[1].Rows[i]["AmountInWords"].ToString(),
                                FormatAmount = Transac_Lines.Tables[1].Rows[i]["FormatAmount"].ToString(),
                                FAmount = Transac_Lines.Tables[1].Rows[i]["FAmount"].ToString(),
                                Direction = Transac_Lines.Tables[1].Rows[i]["Direction"].ToString(),
                                Directions = Transac_Lines.Tables[1].Rows[i]["Directions"].ToString(),
                                FeedChannel_ID = Transac_Lines.Tables[1].Rows[i]["FeedChannel_ID"].ToString(),
                                Title = Transac_Lines.Tables[1].Rows[i]["Title"].ToString(),
                                ProfilePic = Transac_Lines.Tables[1].Rows[i]["ProfilePic"].ToString(),
                            });
                        }
                    }

                    if (Transac_Lines.Tables[2].Rows.Count > 0)
                    {
                        for (int i = 0; i < Transac_Lines.Tables[2].Rows.Count; i++)
                        {
                            _Transaction_Entity_Details.Add(new GvTransaction()
                            {
                                EntityFeedChannelID = Transac_Lines.Tables[2].Rows[i]["EntityFeedChannelID"].ToString(),
                                UniversalTransactionID = Transac_Lines.Tables[2].Rows[i]["UniversalTransactionID"].ToString(),
                                LineID = Transac_Lines.Tables[2].Rows[i]["LineID"].ToString(),
                                FeedChannelID = Transac_Lines.Tables[2].Rows[i]["FeedChannelID"].ToString(),
                                Currency = Transac_Lines.Tables[2].Rows[i]["Currency"].ToString(),
                                Amount = Transac_Lines.Tables[2].Rows[i]["Amount"].ToString(),
                                Title = Transac_Lines.Tables[2].Rows[i]["Title"].ToString(),
                                ProfilePic = Transac_Lines.Tables[2].Rows[i]["ProfilePic"].ToString(),
                                FormattedAmount = Transac_Lines.Tables[2].Rows[i]["FormattedAmount"].ToString(),
                                Direction = Transac_Lines.Tables[2].Rows[i]["Direction"].ToString(),
                                Directions = Transac_Lines.Tables[2].Rows[i]["Directions"].ToString(),
                                FormatAmount = Transac_Lines.Tables[2].Rows[i]["FormatAmount"].ToString(),
                            });
                        }
                    }
                    if (Transac_Lines.Tables[3].Rows.Count > 0)
                    {
                        for (int i = 0; i < Transac_Lines.Tables[3].Rows.Count; i++)
                        {
                            _Transaction_Notes.Add(new GvTransaction()
                            {
                                EntityFeedChannelID = Transac_Lines.Tables[3].Rows[i]["EntityFeedChannelID"].ToString(),
                                UniversalTransactionID = Transac_Lines.Tables[3].Rows[i]["UniversalTransactionID"].ToString(),
                                NotesID = Transac_Lines.Tables[3].Rows[i]["NotesID"].ToString(),
                                Notes = Transac_Lines.Tables[3].Rows[i]["Notes"].ToString(),
                                NotesbyFeedChannelID = Transac_Lines.Tables[3].Rows[i]["NotesbyFeedChannelID"].ToString(),
                                NotesDateTime = Transac_Lines.Tables[3].Rows[i]["NotesDateTime"].ToString(),
                                FormatNotesDateTime = Transac_Lines.Tables[3].Rows[i]["FormatNotesDateTime"].ToString(),
                            });
                        }
                    }
                    if (Transac_Lines.Tables[4].Rows.Count > 0)
                    {
                        for (int i = 0; i < Transac_Lines.Tables[4].Rows.Count; i++)
                        {
                            _Transaction_Gst_Lines.Add(new GvTransaction()
                            {
                                TaxCode = Transac_Lines.Tables[4].Rows[i]["TaxCode"].ToString(),
                                TaxSectionCode = Transac_Lines.Tables[4].Rows[i]["TaxSectionCode"].ToString(),
                                GSTComponentType = Transac_Lines.Tables[4].Rows[i]["GSTComponentType"].ToString(),
                                TransactionValue = Transac_Lines.Tables[4].Rows[i]["TransactionValue"].ToString(),
                                TaxPercentage = Transac_Lines.Tables[4].Rows[i]["TaxPercentage"].ToString(),
                                TaxAmount = Transac_Lines.Tables[4].Rows[i]["TaxAmount"].ToString(),
                                AmountInWords = Transac_Lines.Tables[4].Rows[i]["AmountInWords"].ToString(),
                                FormatTaxAmount = Transac_Lines.Tables[4].Rows[i]["FormatTaxAmount"].ToString(),
                                FormatedTaxAmount = Transac_Lines.Tables[4].Rows[i]["FormatedTaxAmount"].ToString(),
                                AmountDirection = Transac_Lines.Tables[4].Rows[i]["AmountDirection"].ToString(),
                            });
                        }
                    }
                    if (Transac_Lines.Tables[9].Rows.Count > 0)
                    {
                        for (int i = 0; i < Transac_Lines.Tables[9].Rows.Count; i++)
                        {
                            _Transaction_Item_Lines.Add(new GvTransaction()
                            {
                                UniversalTransactionID = Transac_Lines.Tables[9].Rows[i]["UniversalTransactionID"].ToString(),
                                ItemLineID = Transac_Lines.Tables[9].Rows[i]["ItemLineID"].ToString(),
                                WarehouseAddressID = Transac_Lines.Tables[9].Rows[i]["WarehouseAddressID"].ToString(),
                                EntitySetID = Transac_Lines.Tables[9].Rows[i]["EntitySetID"].ToString(),
                                ItemNumber = Transac_Lines.Tables[9].Rows[i]["ItemNumber"].ToString(),
                                ItemDimensionPresetID = Transac_Lines.Tables[9].Rows[i]["ItemDimensionPresetID"].ToString(),
                                Currency = Transac_Lines.Tables[9].Rows[i]["Currency"].ToString(),
                                Q = Transac_Lines.Tables[9].Rows[i]["Q"].ToString(),
                                Rate = Transac_Lines.Tables[9].Rows[i]["Rate"].ToString(),
                                Amount = Transac_Lines.Tables[9].Rows[i]["Amount"].ToString(),
                                BatchID = Transac_Lines.Tables[9].Rows[i]["BatchID"].ToString(),
                                SerialID = Transac_Lines.Tables[9].Rows[i]["SerialID"].ToString(),
                                Cost = Transac_Lines.Tables[9].Rows[i]["Cost"].ToString(),
                                UnitID = Transac_Lines.Tables[9].Rows[i]["UnitID"].ToString(),
                                AlternateUnitID = Transac_Lines.Tables[9].Rows[i]["AlternateUnitID"].ToString(),
                                AlternateQ = Transac_Lines.Tables[9].Rows[i]["AlternateQ"].ToString(),
                                ProductionValueShare = Transac_Lines.Tables[9].Rows[i]["ProductionValueShare"].ToString(),
                                EntityFeedChannelID = Transac_Lines.Tables[9].Rows[i]["EntityFeedChannelID"].ToString(),
                                ItemShortName = Transac_Lines.Tables[9].Rows[i]["ItemShortName"].ToString(),
                                ItemDescription = Transac_Lines.Tables[9].Rows[i]["ItemDescription"].ToString(),
                                ItemDigits = Transac_Lines.Tables[9].Rows[i]["ItemDigits"].ToString(),
                                ItemGroupNumber = Transac_Lines.Tables[9].Rows[i]["ItemGroupNumber"].ToString(),
                                ItemGroupTypeNumber = Transac_Lines.Tables[9].Rows[i]["ItemGroupTypeNumber"].ToString(),
                                ItemWt = Transac_Lines.Tables[9].Rows[i]["ItemWt"].ToString(),
                                ItemWtUnit = Transac_Lines.Tables[9].Rows[i]["ItemWtUnit"].ToString(),
                                ItemLength = Transac_Lines.Tables[9].Rows[i]["ItemLength"].ToString(),
                                ItemBreadth = Transac_Lines.Tables[9].Rows[i]["ItemBreadth"].ToString(),
                                ItemHeight = Transac_Lines.Tables[9].Rows[i]["ItemHeight"].ToString(),
                                ItemLengthUnit = Transac_Lines.Tables[9].Rows[i]["ItemLengthUnit"].ToString(),
                                LinkedtoStockUnitID = Transac_Lines.Tables[9].Rows[i]["LinkedtoStockUnitID"].ToString(),
                                FeedID = Transac_Lines.Tables[9].Rows[i]["FeedID"].ToString(),
                                BatchNoSeriesResetsat = Transac_Lines.Tables[9].Rows[i]["BatchNoSeriesResetsat"].ToString(),
                                BatchNoSeries = Transac_Lines.Tables[9].Rows[i]["BatchNoSeries"].ToString(),
                                SerialNoSeriesResetsat = Transac_Lines.Tables[9].Rows[i]["SerialNoSeriesResetsat"].ToString(),
                                SerialNoSeries = Transac_Lines.Tables[9].Rows[i]["SerialNoSeries"].ToString(),
                                ItemGroupDescrption = Transac_Lines.Tables[9].Rows[i]["ItemGroupDescrption"].ToString(),
                                ItemGroupDigits = Transac_Lines.Tables[9].Rows[i]["ItemGroupDigits"].ToString(),
                                ItemGroupPic = Transac_Lines.Tables[9].Rows[i]["ItemGroupPic"].ToString(),
                                MesurementUnitID = Transac_Lines.Tables[9].Rows[i]["MesurementUnitID"].ToString(),
                                HarmonicCode = Transac_Lines.Tables[9].Rows[i]["HarmonicCode"].ToString(),
                                DimensionSetID = Transac_Lines.Tables[9].Rows[i]["DimensionSetID"].ToString(),
                                fq = Transac_Lines.Tables[9].Rows[i]["fq"].ToString(),
                                frate = Transac_Lines.Tables[9].Rows[i]["frate"].ToString(),
                                famount = Transac_Lines.Tables[9].Rows[i]["famount"].ToString(),
                                FBatchManufacturingDateTime = Transac_Lines.Tables[9].Rows[i]["FBatchManufacturingDateTime"].ToString(),
                                FBatchExpiryDateTime = Transac_Lines.Tables[9].Rows[i]["FBatchExpiryDateTime"].ToString(),
                                ItemUnit = Transac_Lines.Tables[9].Rows[i]["ItemUnit"].ToString(),
                            });
                        }
                    }
                }
                T_Lines._Transaction_Header_Lines = _Transaction_Header_Lines;
                T_Lines._Transaction_Details_Lines = _Transaction_Details_Lines;
                T_Lines._Transaction_Entity_Details = _Transaction_Entity_Details;
                T_Lines._Transaction_Notes = _Transaction_Notes;
                T_Lines._Transaction_Gst_Lines = _Transaction_Gst_Lines;
                T_Lines._Transaction_Item_Lines = _Transaction_Item_Lines;

                
            }
            return Json(T_Lines, JsonRequestBehavior.AllowGet);
        }
        public ActionResult gvTransaction_Inventory(string ActionType = "Create", string EntityFeedChannelID = "", string UniversalTransactionID = "", string TransactionTypeID = "", string TransactionDateTime = "", string EntitySetID = "", string ItemNumber = "", string WarehouseAddressID = "", string PresetID = "", string BatchNumber = "", string SerialNumber = "", string WareHouseBinID = "", string Q = "0", string Currency = "INR", string Amount = "0", string EntityCountryCode = "", string EntityStateCode = "", string FeedChannelStateCode = "", string Import = "", string DimensionSetID = "", string DimensionID = "", string DimensionValueID = "", string ItemNumberAmountString = "", string ItemNumberPresetIDWareHouseIDQuantityString = "", string UnitID = "", string DimensionIDs = "", string DimensionValueIDs = "", string ToWareHouseAddressID = "0", string ProductionValueShare = "")
        {
            DataSet dt;
            GvTransaction_Inventory Inventry= new GvTransaction_Inventory();
            List<GvTransaction_Inventory> _Inventory_Lines = new List<GvTransaction_Inventory>();
            List<GvTransaction_Inventory> _Inventory_Dimension_Lines = new List<GvTransaction_Inventory>();
            List<GvTransaction_Inventory> _Inventory_Gst_Header_Lines = new List<GvTransaction_Inventory>();
            List<GvTransaction_Inventory> _Inventory_Gst_Details_Lines = new List<GvTransaction_Inventory>();            
            if (TransactionDateTime == "" || TransactionDateTime == null)
            {
            }
            else
            {
                DateTime oDate = Convert.ToDateTime(TransactionDateTime);
                TransactionDateTime = oDate.ToString("MM/dd/yyyy hh:mm tt");
            }
            string LoginFeedChannelID = "";
            if (ActionType == "Create")
            {
                  ActionType = "Insert";

                dt = con.GetRecordWithDataset("declare @UniversalTransactionID int='" + UniversalTransactionID + "' , @ReturnValue int=0  exec glivebooks.[dbo].[crm_insert_feed_hk_inventorty_transactions] @Action='" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@TransactionTypeID='" + TransactionTypeID + "',@TransactionDateTime='" + TransactionDateTime + "',@EntitySetID='" + EntitySetID + "',@ItemNumber='" + ItemNumber + "',@WarehouseAddressID='" + WarehouseAddressID + "',@ToWareHouseAddressID='" + ToWareHouseAddressID + "',@PresetID='" + PresetID + "',@BatchID='" + BatchNumber + "',@SerialID='" + SerialNumber + "',@WareHouseBinID='" + WareHouseBinID + "',@Q='" + Q + "',@Currency='" + Currency + "',@Amount='" + Amount + "',@EntityCountryCode='" + EntityCountryCode + "',@EntityStateCode='" + EntityStateCode + "',@FeedChannelStateCode='" + FeedChannelStateCode + "',@Import='" + Import + "',@DimensionSetID='" + DimensionSetID + "',@DimensionID='" + DimensionID + "',@DimensionValueID='" + DimensionValueID + "',@DimensionIDs='" + DimensionIDs + "',@DimensionValueIDs='" + DimensionValueIDs + "',@ItemNumberAmountString='" + ItemNumberAmountString + "',@UnitID='" + UnitID + "',@ProductionValueShare='" + ProductionValueShare + "',@UniversalTransactionID= @UniversalTransactionID output,@ReturnValue= @ReturnValue output; select @UniversalTransactionID as UniversalTransactionID, @ReturnValue as ReturnValue");
                if (dt.Tables.Count > 0)
                {
                    if (dt.Tables[dt.Tables.Count - 1].Rows.Count > 0)
                    {
                        Inventry.UniversalTransactionID = dt.Tables[dt.Tables.Count - 1].Rows[0]["UniversalTransactionID"].ToString();
                        Inventry.ReturnValue = dt.Tables[dt.Tables.Count - 1].Rows[0]["ReturnValue"].ToString();
                    }
                }
                if (Inventry.ReturnValue == "-1")
                {
                    Inventry.ResponseStatus = "Stock Insufficient for Item-' " + ItemNumber + " '";
                }
                else if (Inventry.ReturnValue == "-2") 
                {
                    Inventry.ResponseStatus = "Warehouse Not Specified";
                  
                }
                else if (Inventry.ReturnValue == "-3")
                {
                    Inventry.ResponseStatus = "To Wareshouse Not Specified";

                }

            }
            if (ActionType == "Insert Dimension")
            {

                dt = con.GetRecordWithDataset("declare @UniversalTransactionID int='" + UniversalTransactionID + "' , @ReturnValue int=0  exec glivebooks.[dbo].[crm_insert_feed_hk_inventorty_transactions] @Action='" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@TransactionTypeID='" + TransactionTypeID + "',@TransactionDateTime='" + TransactionDateTime + "',@EntitySetID='" + EntitySetID + "',@ItemNumber='" + ItemNumber + "',@WarehouseAddressID='" + WarehouseAddressID + "',@ToWareHouseAddressID='" + ToWareHouseAddressID + "',@PresetID='" + PresetID + "',@BatchID='" + BatchNumber + "',@SerialID='" + SerialNumber + "',@WareHouseBinID='" + WareHouseBinID + "',@Q='" + Q + "',@Currency='" + Currency + "',@Amount='" + Amount + "',@EntityCountryCode='" + EntityCountryCode + "',@EntityStateCode='" + EntityStateCode + "',@FeedChannelStateCode='" + FeedChannelStateCode + "',@Import='" + Import + "',@DimensionSetID='" + DimensionSetID + "',@DimensionID='" + DimensionID + "',@DimensionValueID='" + DimensionValueID + "',@DimensionIDs='" + DimensionIDs + "',@DimensionValueIDs='" + DimensionValueIDs + "',@ItemNumberAmountString='" + ItemNumberAmountString + "',@UnitID='" + UnitID + "',@ProductionValueShare='" + ProductionValueShare + "',@UniversalTransactionID= @UniversalTransactionID output,@ReturnValue= @ReturnValue output; select @UniversalTransactionID as UniversalTransactionID, @ReturnValue as ReturnValue");
                if (dt.Tables.Count > 0)
                {
                    if (dt.Tables[dt.Tables.Count - 1].Rows.Count > 0)
                    {
                        Inventry.UniversalTransactionID = dt.Tables[dt.Tables.Count - 1].Rows[0]["UniversalTransactionID"].ToString();
                        Inventry.ReturnValue = dt.Tables[dt.Tables.Count - 1].Rows[0]["ReturnValue"].ToString();
                    }
                }
            }
            if (ActionType == "Update Item Costing")
            {
                dt = con.GetRecordWithDataset("declare @UniversalTransactionID int='" + UniversalTransactionID + "' , @ReturnValue int=0  exec glivebooks.[dbo].[crm_insert_feed_hk_inventorty_transactions] @Action='" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@TransactionTypeID='" + TransactionTypeID + "',@TransactionDateTime='" + TransactionDateTime + "',@EntitySetID='" + EntitySetID + "',@ItemNumber='" + ItemNumber + "',@WarehouseAddressID='" + WarehouseAddressID + "',@ToWareHouseAddressID='" + ToWareHouseAddressID + "',@PresetID='" + PresetID + "',@BatchID='" + BatchNumber + "',@SerialID='" + SerialNumber + "',@WareHouseBinID='" + WareHouseBinID + "',@Q='" + Q + "',@Currency='" + Currency + "',@Amount='" + Amount + "',@EntityCountryCode='" + EntityCountryCode + "',@EntityStateCode='" + EntityStateCode + "',@FeedChannelStateCode='" + FeedChannelStateCode + "',@Import='" + Import + "',@DimensionSetID='" + DimensionSetID + "',@DimensionID='" + DimensionID + "',@DimensionValueID='" + DimensionValueID + "',@DimensionIDs='" + DimensionIDs + "',@DimensionValueIDs='" + DimensionValueIDs + "',@ItemNumberAmountString='" + ItemNumberAmountString + "',@UnitID='" + UnitID + "',@ProductionValueShare='" + ProductionValueShare + "',@UniversalTransactionID= @UniversalTransactionID output,@ReturnValue= @ReturnValue output; select @UniversalTransactionID as UniversalTransactionID, @ReturnValue as ReturnValue");
                if (dt.Tables.Count > 0)
                {
                    if (dt.Tables[dt.Tables.Count - 1].Rows.Count > 0)
                    {
                        Inventry.UniversalTransactionID = dt.Tables[dt.Tables.Count - 1].Rows[0]["UniversalTransactionID"].ToString();
                        Inventry.ReturnValue = dt.Tables[dt.Tables.Count - 1].Rows[0]["ReturnValue"].ToString();
                    }
                }

            }
            else if (ActionType == "Delete")
            {
                dt = con.GetRecordWithDataset("declare @UniversalTransactionID int='" + UniversalTransactionID + "' , @ReturnValue int=0  exec glivebooks.[dbo].[crm_insert_feed_hk_inventorty_transactions] @Action='" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@TransactionTypeID='" + TransactionTypeID + "',@TransactionDateTime='" + TransactionDateTime + "',@EntitySetID='" + EntitySetID + "',@ItemNumber='" + ItemNumber + "',@WarehouseAddressID='" + WarehouseAddressID + "',@ToWareHouseAddressID='" + ToWareHouseAddressID + "',@PresetID='" + PresetID + "',@BatchID='" + BatchNumber + "',@SerialID='" + SerialNumber + "',@WareHouseBinID='" + WareHouseBinID + "',@Q='" + Q + "',@Currency='" + Currency + "',@Amount='" + Amount + "',@EntityCountryCode='" + EntityCountryCode + "',@EntityStateCode='" + EntityStateCode + "',@FeedChannelStateCode='" + FeedChannelStateCode + "',@Import='" + Import + "',@DimensionSetID='" + DimensionSetID + "',@DimensionID='" + DimensionID + "',@DimensionValueID='" + DimensionValueID + "',@DimensionIDs='" + DimensionIDs + "',@DimensionValueIDs='" + DimensionValueIDs + "',@ItemNumberAmountString='" + ItemNumberAmountString + "',@UnitID='" + UnitID + "',@ProductionValueShare='" + ProductionValueShare + "',@UniversalTransactionID= @UniversalTransactionID output,@ReturnValue= @ReturnValue output; select @UniversalTransactionID as UniversalTransactionID, @ReturnValue as ReturnValue");
                if (dt.Tables.Count > 0)
                {
                    if (dt.Tables[dt.Tables.Count - 1].Rows.Count > 0)
                    {
                        Inventry.UniversalTransactionID = dt.Tables[dt.Tables.Count - 1].Rows[0]["UniversalTransactionID"].ToString();
                        Inventry.ReturnValue = dt.Tables[dt.Tables.Count - 1].Rows[0]["ReturnValue"].ToString();
                    }
                }
            }
            else if (ActionType == "deleteall")
            {
                dt = con.GetRecordWithDataset("declare @UniversalTransactionID int='" + UniversalTransactionID + "' , @ReturnValue int=0  exec glivebooks.[dbo].[crm_insert_feed_hk_inventorty_transactions] @Action='" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@TransactionTypeID='" + TransactionTypeID + "',@TransactionDateTime='" + TransactionDateTime + "',@EntitySetID='" + EntitySetID + "',@ItemNumber='" + ItemNumber + "',@WarehouseAddressID='" + WarehouseAddressID + "',@ToWareHouseAddressID='" + ToWareHouseAddressID + "',@PresetID='" + PresetID + "',@BatchID='" + BatchNumber + "',@SerialID='" + SerialNumber + "',@WareHouseBinID='" + WareHouseBinID + "',@Q='" + Q + "',@Currency='" + Currency + "',@Amount='" + Amount + "',@EntityCountryCode='" + EntityCountryCode + "',@EntityStateCode='" + EntityStateCode + "',@FeedChannelStateCode='" + FeedChannelStateCode + "',@Import='" + Import + "',@DimensionSetID='" + DimensionSetID + "',@DimensionID='" + DimensionID + "',@DimensionValueID='" + DimensionValueID + "',@DimensionIDs='" + DimensionIDs + "',@DimensionValueIDs='" + DimensionValueIDs + "',@ItemNumberAmountString='" + ItemNumberAmountString + "',@UnitID='" + UnitID + "',@ProductionValueShare='" + ProductionValueShare + "',@UniversalTransactionID= @UniversalTransactionID output,@ReturnValue= @ReturnValue output; select @UniversalTransactionID as UniversalTransactionID, @ReturnValue as ReturnValue");
                if (dt.Tables.Count > 0)
                {
                    if (dt.Tables[dt.Tables.Count - 1].Rows.Count > 0)
                    {
                        Inventry.UniversalTransactionID = dt.Tables[dt.Tables.Count - 1].Rows[0]["UniversalTransactionID"].ToString();
                        Inventry.ReturnValue = dt.Tables[dt.Tables.Count - 1].Rows[0]["ReturnValue"].ToString();
                    }
                }
            }
            else if (ActionType == "Get")
            {
                DataSet Entri = con.GetRecordWithDataset("declare @UniversalTransactionID int='" + UniversalTransactionID + "' , @ReturnValue int=0  exec glivebooks.[dbo].[crm_insert_feed_hk_inventorty_transactions] @Action='" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@TransactionTypeID='" + TransactionTypeID + "',@TransactionDateTime='" + TransactionDateTime + "',@EntitySetID='" + EntitySetID + "',@ItemNumber='" + ItemNumber + "',@WarehouseAddressID='" + WarehouseAddressID + "',@ToWareHouseAddressID='" + ToWareHouseAddressID + "',@PresetID='" + PresetID + "',@BatchID='" + BatchNumber + "',@SerialID='" + SerialNumber + "',@WareHouseBinID='" + WareHouseBinID + "',@Q='" + Q + "',@Currency='" + Currency + "',@Amount='" + Amount + "',@EntityCountryCode='" + EntityCountryCode + "',@EntityStateCode='" + EntityStateCode + "',@FeedChannelStateCode='" + FeedChannelStateCode + "',@Import='" + Import + "',@DimensionSetID='" + DimensionSetID + "',@DimensionID='" + DimensionID + "',@DimensionValueID='" + DimensionValueID + "',@DimensionIDs='" + DimensionIDs + "',@DimensionValueIDs='" + DimensionValueIDs + "',@ItemNumberAmountString='" + ItemNumberAmountString + "',@UnitID='" + UnitID + "',@ProductionValueShare='" + ProductionValueShare + "',@UniversalTransactionID= @UniversalTransactionID output,@ReturnValue= @ReturnValue output; select @UniversalTransactionID as UniversalTransactionID, @ReturnValue as ReturnValue");
                if (Entri.Tables.Count > 0)
                {
                    if (Entri.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < Entri.Tables[0].Rows.Count; i++)
                        {
                            _Inventory_Lines.Add(new GvTransaction_Inventory()
                            {
                                EntityFeedChannelID = Entri.Tables[0].Rows[i]["EntityFeedChannelID"].ToString(),
                                UniversalTransactionID = Entri.Tables[0].Rows[i]["UniversalTransactionID"].ToString(),
                                ItemLineID = Entri.Tables[0].Rows[i]["ItemLineID"].ToString(),
                                WarehouseAddressID = Entri.Tables[0].Rows[i]["WarehouseAddressID"].ToString(),
                                EntitySetID = Entri.Tables[0].Rows[i]["EntitySetID"].ToString(),
                                ItemNumber = Entri.Tables[0].Rows[i]["ItemNumber"].ToString(),
                                ItemDimensionPresetID = Entri.Tables[0].Rows[i]["ItemDimensionPresetID"].ToString(),
                                Currency = Entri.Tables[0].Rows[i]["Currency"].ToString(),
                                Q = Entri.Tables[0].Rows[i]["Q"].ToString(),
                                Rate = Entri.Tables[0].Rows[i]["Rate"].ToString(),
                                Amount = Entri.Tables[0].Rows[i]["Amount"].ToString(),
                                BatchNumber = Entri.Tables[0].Rows[i]["BatchNumber"].ToString(),
                                SerialNumber = Entri.Tables[0].Rows[i]["SerialNumber"].ToString(),
                                Cost = Entri.Tables[0].Rows[i]["Cost"].ToString(),
                                WarehouseBinID = Entri.Tables[0].Rows[i]["WarehouseBinID"].ToString(),
                                ItemShortName = Entri.Tables[0].Rows[i]["ItemShortName"].ToString(),
                                ItemDescription = Entri.Tables[0].Rows[i]["ItemDescription"].ToString(),
                                ItemDigits = Entri.Tables[0].Rows[i]["ItemDigits"].ToString(),
                                ItemGroupNumber = Entri.Tables[0].Rows[i]["ItemGroupNumber"].ToString(),
                                ItemGroupTypeNumber = Entri.Tables[0].Rows[i]["ItemGroupTypeNumber"].ToString(),
                                ItemWt = Entri.Tables[0].Rows[i]["ItemWt"].ToString(),
                                ItemWtUnit = Entri.Tables[0].Rows[i]["ItemWtUnit"].ToString(),
                                ItemLength = Entri.Tables[0].Rows[i]["ItemLength"].ToString(),
                                ItemBreadth = Entri.Tables[0].Rows[i]["ItemBreadth"].ToString(),
                                ItemHeight = Entri.Tables[0].Rows[i]["ItemHeight"].ToString(),
                                ItemLengthUnit = Entri.Tables[0].Rows[i]["ItemLengthUnit"].ToString(),
                                LinkedtoStockUnitID = Entri.Tables[0].Rows[i]["LinkedtoStockUnitID"].ToString(),
                                FeedID = Entri.Tables[0].Rows[i]["FeedID"].ToString(),
                                DimensionSetID = Entri.Tables[0].Rows[i]["DimensionSetID"].ToString(),
                                PresetID = Entri.Tables[0].Rows[i]["PresetID"].ToString(),
                                DimensionID = Entri.Tables[0].Rows[i]["DimensionID"].ToString(),
                                DimensionValueID = Entri.Tables[0].Rows[i]["DimensionValueID"].ToString(),
                                TransactionTypeID = Entri.Tables[0].Rows[i]["TransactionTypeID"].ToString(),
                                SetDescription = Entri.Tables[0].Rows[i]["SetDescription"].ToString(),
                                ValueID = Entri.Tables[0].Rows[i]["ValueID"].ToString(),
                                Value = Entri.Tables[0].Rows[i]["Value"].ToString(),
                                ParentValueID = Entri.Tables[0].Rows[i]["ParentValueID"].ToString(),
                                FQ = Entri.Tables[0].Rows[i]["fq"].ToString(),
                                FRate = Entri.Tables[0].Rows[i]["frate"].ToString(),
                                FAmount = Entri.Tables[0].Rows[i]["famount"].ToString(),
                                fCurrency = Entri.Tables[0].Rows[i]["fCurrency"].ToString(),
                                LineID = i.ToString(),
                            });
                        }
                    }
                }
                Inventry._Inventory_Lines = _Inventory_Lines;
            }
            else if (ActionType == "get posting accounts")
            {
                DataSet Entri = con.GetRecordWithDataset("declare @UniversalTransactionID int='" + UniversalTransactionID + "' , @ReturnValue int=0  exec glivebooks.[dbo].[crm_insert_feed_hk_inventorty_transactions] @Action='" + ActionType + "',@LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@TransactionTypeID='" + TransactionTypeID + "',@TransactionDateTime='" + TransactionDateTime + "',@EntitySetID='" + EntitySetID + "',@ItemNumber='" + ItemNumber + "',@WarehouseAddressID='" + WarehouseAddressID + "',@ToWareHouseAddressID='" + ToWareHouseAddressID + "',@PresetID='" + PresetID + "',@BatchID='" + BatchNumber + "',@SerialID='" + SerialNumber + "',@WareHouseBinID='" + WareHouseBinID + "',@Q='" + Q + "',@Currency='" + Currency + "',@Amount='" + Amount + "',@EntityCountryCode='" + EntityCountryCode + "',@EntityStateCode='" + EntityStateCode + "',@FeedChannelStateCode='" + FeedChannelStateCode + "',@Import='" + Import + "',@DimensionSetID='" + DimensionSetID + "',@DimensionID='" + DimensionID + "',@DimensionValueID='" + DimensionValueID + "',@DimensionIDs='" + DimensionIDs + "',@DimensionValueIDs='" + DimensionValueIDs + "',@ItemNumberAmountString='" + ItemNumberAmountString + "',@UnitID='" + UnitID + "',@ProductionValueShare='" + ProductionValueShare + "',@UniversalTransactionID= @UniversalTransactionID output,@ReturnValue= @ReturnValue output; select @UniversalTransactionID as UniversalTransactionID, @ReturnValue as ReturnValue");
                if (Entri.Tables.Count > 0)
                {
                    if (Entri.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < Entri.Tables[0].Rows.Count; i++)
                        {
                            _Inventory_Gst_Header_Lines.Add(new GvTransaction_Inventory()
                            {
                                LineID = Entri.Tables[0].Rows[i]["LineID"].ToString(),
                                AccountHeadNumber = Entri.Tables[0].Rows[i]["AccountHeadNumber"].ToString(),
                                AccountHeadDescription = Entri.Tables[0].Rows[i]["AccountHeadDescription"].ToString(),
                                Amount = Entri.Tables[0].Rows[i]["Amount"].ToString(),
                                FormattedAmount = Entri.Tables[0].Rows[i]["FormattedAmount"].ToString(),
                                Direction = Entri.Tables[0].Rows[i]["Direction"].ToString(),
                                Directions = Entri.Tables[0].Rows[i]["Directions"].ToString(),
                                FormatAmount = Entri.Tables[0].Rows[i]["FormatAmount"].ToString(),
                            });
                        }
                    }
                    Inventry._Inventory_Gst_Header_Lines = _Inventory_Gst_Header_Lines;
                }
                if (Entri.Tables[1].Rows.Count > 0)
                {
                    for (int i = 0; i < Entri.Tables[1].Rows.Count; i++)
                    {
                        _Inventory_Gst_Details_Lines.Add(new GvTransaction_Inventory()
                        {
                            CountryID = Entri.Tables[1].Rows[i]["CountryID"].ToString(),
                            StateShortCode = Entri.Tables[1].Rows[i]["StateShortCode"].ToString(),
                            TaxCode = Entri.Tables[1].Rows[i]["TaxCode"].ToString(),
                            TaxSectionCode = Entri.Tables[1].Rows[i]["TaxSectionCode"].ToString(),
                            GSTComponentType = Entri.Tables[1].Rows[i]["GSTComponentType"].ToString(),
                            ShortName = Entri.Tables[1].Rows[i]["ShortName"].ToString(),
                            HarmonicID = Entri.Tables[1].Rows[i]["HarmonicID"].ToString(),
                            AccountHeadnumber = Entri.Tables[1].Rows[i]["AccountHeadnumber"].ToString(),
                            AccountHeadDescription = Entri.Tables[1].Rows[i]["AccountHeadDescription"].ToString(),
                            Amount = Entri.Tables[1].Rows[i]["Amount"].ToString(),
                            Percentage = Entri.Tables[1].Rows[i]["Percentage"].ToString(),
                            AccountGroupDescription = Entri.Tables[1].Rows[i]["AccountGroupDescription"].ToString(),
                            Culture = Entri.Tables[1].Rows[i]["Culture"].ToString(),
                            TaxAddToLineNo = Entri.Tables[1].Rows[i]["TaxAddToLineNo"].ToString(),
                            FormattedAmount = Entri.Tables[1].Rows[i]["FormattedAmount"].ToString(),
                            FormatAmount = Entri.Tables[1].Rows[i]["FormatAmount"].ToString(),
                            Direction = Entri.Tables[1].Rows[i]["Direction"].ToString(),
                            FormattedAmountDirection = Entri.Tables[1].Rows[i]["FormattedAmountDirection"].ToString(),
                            LineID = Entri.Tables[1].Rows[i]["LineID"].ToString(),
                        });
                    }
                    Inventry._Inventory_Gst_Details_Lines = _Inventory_Gst_Details_Lines;
                }
            }
            return Json(Inventry, JsonRequestBehavior.AllowGet);
        }


        public ActionResult gv_Hisab_Kitab_Request_OTP()
        {
            string email = "udai@oxyzenhomes.com";
            string gst_username = "oxyzen_gst";
            string state_cd = "27";
            string ip_address = "112.196.163.180";
            string client_id = "1325a058-ed2d-4e32-a635-5c5a6ea96681";
            string client_secret = "4e61643d-cda6-4b67-9d45-a367ea217238";
            string value = "https://api.mastergst.com/authentication/otprequest?email="+ email;
            // String Second_jason = "{\n  \"order_id\": \"" + ListingOrderVID + "\",\n  \"order_date\": \"" + oDate + "\",\n  \"pickup_location\": \"Primary\",\n  \"channel_id\": \"739175\",\n  \"comment\": \"Reseller:OXYZEN DIGITAL ESTATE\",\n  \"billing_customer_name\": \"" + Title + "\",\n  \"billing_last_name\": \"\",\n  \"billing_address\": \"" + DeliveryAddress + "\",\n  \"billing_address_2\": \"\",\n  \"billing_city\": \"" + city + "\",\n  \"billing_pincode\": \"" + pincode + "\",\n  \"billing_state\": \"" + State_Name + "\",\n  \"billing_country\": \"" + country + "\",\n  \"billing_email\":\"" + OrderByEmail + "\",\n  \"billing_phone\": \"" + OrderByMobile + "\",\n  \"shipping_is_billing\": true,\n  \"shipping_customer_name\": \"" + Title + "\",\n  \"shipping_last_name\": \"\",\n  \"shipping_address\": \"\",\n  \"shipping_address_2\": \"" + DeliveryAddress + "\",\n  \"shipping_city\": \"" + city + "\",\n  \"shipping_pincode\": \"" + pincode + "\",\n  \"shipping_country\": \"" + country + "\",\n  \"shipping_state\": \"" + State_Name + "\",\n  \"shipping_email\": \"" + OrderByEmail + "\",\n  \"shipping_phone\": \"" + OrderByMobile + "\",\n  \"order_items\":   [\n {\n\"name\": \"" + StockUnitName + "\",\n\"sku\":\"" + Stocksku + "\",\n\"units\":" + units + ",\n\"selling_price\": \"" + selling_price + "\",\n\"discount\": \"\",\n \"tax\": \"\",\n \"hsn\":441122\n}\n  ] ,\n  \"payment_method\": \"Prepaid\",\n  \"shipping_charges\": 0,\n  \"giftwrap_charges\": 0,\n  \"transaction_charges\": 0,\n  \"total_discount\": 0,\n  \"sub_total\": " + NetPayment + ",\n  \"length\":" + length + ",\n  \"breadth\":" + breadth + ",\n  \"height\":" + height + ",\n  \"weight\":" + weight + "\n}";
            String url = value;
            // System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
            String Second_jason = "";
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.ContentType = "application/json";
            // request.Headers.Add("Authorization", "Bearer" + ToKenNumber + "");
            request.Headers.Add("email", email);
            request.Headers.Add("gst_username", gst_username);
            request.Headers.Add("state_cd", state_cd);
            request.Headers.Add("ip_address", ip_address);
            request.Headers.Add("client_id", client_id);
            request.Headers.Add("client_secret", client_secret);
            request.Method = "POST";
            using (StreamWriter requestWriter2 = new StreamWriter(request.GetRequestStream()))
            {
                requestWriter2.Write(Second_jason);
            }
            string responseData = string.Empty;
            using (StreamReader responseReader = new StreamReader(request.GetResponse().GetResponseStream()))
            {
                responseData = responseReader.ReadToEnd();
                JObject abc = JObject.Parse(responseData);
                responseData = responseReader.ReadToEnd();
            }
            return Json(responseData, JsonRequestBehavior.AllowGet);
        }
        public ActionResult gv_Hisab_Kitab_Request_Txn(string otp = "575757")
        {
            string email = "udai@oxyzenhomes.com";
            string gst_username = "oxyzen_gst";
            string state_cd = "27";
            string ip_address = "112.196.163.180";
            string txn = "";
            string client_id = "1325a058-ed2d-4e32-a635-5c5a6ea96681";
            string client_secret = "4e61643d-cda6-4b67-9d45-a367ea217238";   
            string value = "https://api.mastergst.com/authentication/authtoken?email=udai%40oxyzenhomes.com&otp="+ otp;
           // String Second_jason = "{\n  \"order_id\": \"" + ListingOrderVID + "\",\n  \"order_date\": \"" + oDate + "\",\n  \"pickup_location\": \"Primary\",\n  \"channel_id\": \"739175\",\n  \"comment\": \"Reseller:OXYZEN DIGITAL ESTATE\",\n  \"billing_customer_name\": \"" + Title + "\",\n  \"billing_last_name\": \"\",\n  \"billing_address\": \"" + DeliveryAddress + "\",\n  \"billing_address_2\": \"\",\n  \"billing_city\": \"" + city + "\",\n  \"billing_pincode\": \"" + pincode + "\",\n  \"billing_state\": \"" + State_Name + "\",\n  \"billing_country\": \"" + country + "\",\n  \"billing_email\":\"" + OrderByEmail + "\",\n  \"billing_phone\": \"" + OrderByMobile + "\",\n  \"shipping_is_billing\": true,\n  \"shipping_customer_name\": \"" + Title + "\",\n  \"shipping_last_name\": \"\",\n  \"shipping_address\": \"\",\n  \"shipping_address_2\": \"" + DeliveryAddress + "\",\n  \"shipping_city\": \"" + city + "\",\n  \"shipping_pincode\": \"" + pincode + "\",\n  \"shipping_country\": \"" + country + "\",\n  \"shipping_state\": \"" + State_Name + "\",\n  \"shipping_email\": \"" + OrderByEmail + "\",\n  \"shipping_phone\": \"" + OrderByMobile + "\",\n  \"order_items\":   [\n {\n\"name\": \"" + StockUnitName + "\",\n\"sku\":\"" + Stocksku + "\",\n\"units\":" + units + ",\n\"selling_price\": \"" + selling_price + "\",\n\"discount\": \"\",\n \"tax\": \"\",\n \"hsn\":441122\n}\n  ] ,\n  \"payment_method\": \"Prepaid\",\n  \"shipping_charges\": 0,\n  \"giftwrap_charges\": 0,\n  \"transaction_charges\": 0,\n  \"total_discount\": 0,\n  \"sub_total\": " + NetPayment + ",\n  \"length\":" + length + ",\n  \"breadth\":" + breadth + ",\n  \"height\":" + height + ",\n  \"weight\":" + weight + "\n}";
            String url = value;
            // System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
            String Second_jason = "";
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.ContentType = "application/json";
           // request.Headers.Add("Authorization", "Bearer" + ToKenNumber + "");
            request.Headers.Add("email", email);
            request.Headers.Add("gst_username", gst_username);
            request.Headers.Add("state_cd", state_cd);
            request.Headers.Add("ip_address", ip_address);
            request.Headers.Add("txn", txn);
            request.Headers.Add("client_id", client_id);
            request.Headers.Add("client_secret", client_secret);
            request.Method = "POST";
            using (StreamWriter requestWriter2 = new StreamWriter(request.GetRequestStream()))
            {
                requestWriter2.Write(Second_jason);
            }
            string responseData = string.Empty;
            using (StreamReader responseReader = new StreamReader(request.GetResponse().GetResponseStream()))
            {
                responseData = responseReader.ReadToEnd();
                JObject abc = JObject.Parse(responseData);
                responseData = responseReader.ReadToEnd();
              
            }
            return Json(responseData, JsonRequestBehavior.AllowGet);
        }

        }
}
