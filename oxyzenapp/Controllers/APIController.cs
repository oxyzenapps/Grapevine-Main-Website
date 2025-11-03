using OxyzenHomes;
using OxyzenHomes.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http.Cors;
using System.Web.Mvc;

namespace oxyzenapp.Controllers
{
    //[EnableCors(origins: "http://43.242.212.17", headers: "*", methods: "*")]
    public class APIController : Controller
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
        [HttpGet]
        public async Task<ActionResult> crm_Insert_feed_api_key(string ActionType = "Insert", string FeedChannelID = "", string APIKey = "", string APIKeyGenerationDateTime = "")
        {           
            int Response = 0;
            ApiKeyses Api = new ApiKeyses();
            if (ActionType == "Insert")
            {
                Response = con.InsertUpdateCommand("exec glivebooks.dbo.crm_Insert_feed_api_key @Action='" + ActionType + "',@FeedChannelID='" + FeedChannelID + "',@APIKey='" + APIKey + "',@APIKeyGenerationDateTime='" + APIKeyGenerationDateTime + "'");
            }
            else if (ActionType == "Get")
            {
                DataTable items = await con.GetRecord("exec glivebooks.dbo.crm_Insert_feed_api_key @Action='" + ActionType + "',@FeedChannelID='" + FeedChannelID + "',@APIKey='" + APIKey + "',@APIKeyGenerationDateTime='" + APIKeyGenerationDateTime + "'");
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
            return Json(Api, JsonRequestBehavior.AllowGet);       
        }

        [HttpGet]
        public async Task<ActionResult> gvOpenConnection(string ActionType = "Insert", string FeedChannelID = "",string APIKey="", string ConnectionID = "", string ConnectionOpenDateTime = "", string ConnectionLastCallDateTime = "")
        {
            int Response = 0;
            string CheckStatus = "";
            ApiKeyses Api = new ApiKeyses();
            if (ActionType == "Insert")
            {
                Response = con.InsertUpdateCommand("exec glivebooks.dbo.crm_insert_feed_api_connection @Action='" + ActionType + "',@APIKey='"+ APIKey + "',@FeedChannelID='" + FeedChannelID + "',@ConnectionID='" + ConnectionID + "',@ConnectionOpenDateTime='" + ConnectionOpenDateTime + "',@ConnectionLastCallDateTime='" + ConnectionLastCallDateTime + "'");
                CheckStatus = Response.ToString();
            }
            else if(ActionType =="verify") 
            {
                DataTable items = await con.GetRecord("exec glivebooks.dbo.crm_insert_feed_api_connection @Action='" + ActionType + "',@FeedChannelID='" + FeedChannelID + "',@APIKey='" + APIKey + "',@ConnectionID='" + ConnectionID + "',@ConnectionOpenDateTime='" + ConnectionOpenDateTime + "',@ConnectionLastCallDateTime='" + ConnectionLastCallDateTime + "'");
                if (items.Rows.Count > 0)
                {
                    if (items.Rows.Count > 0)
                    {
                        for (int i = 0; i < items.Rows.Count; i++)
                        {
                            CheckStatus = items.Rows[i]["CheckStatus"].ToString();
                        }
                    }

                }
            }
            return Json(CheckStatus, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> gvPages(string ActionType = "Create", string PageFeedID = "", string PageID = "", string FeedChannelID = "",string WebsiteID="9",string loginID="",string PageName="",string PageDescription="",string PageFolder="",string WebsiteAddress="",string PageWebsite="",string PageTypeID="",string PageCategoryID="",string PhysicalAddress="",string FeedChanelLegalEntityTypeID="", string FeedChanelLegalEntityID="",string Pagelogo="",string PageBanner="",string ParentPageID="",string LogoWebsiteID="",string BannerWebsiteID="")
        {
            int Response = 0;
            ApiKeyses Api = new ApiKeyses();
            if (ActionType == "Create")
            {
                Response = con.InsertUpdateCommand("declare @PageFeedID int= 0, @PageID int='" + PageFeedID + "', @FeedChannelID int= '" + FeedChannelID + "';exec glivebooks.[dbo].[crm_insert_Feed_page] @WebsiteID='" + WebsiteID + "',@loginID='" + loginID + "',@PageName='" + PageName + "',@PageDescription='" + PageDescription + "', @PageFolder='" + PageFolder + "',@WebsiteAddress='" + WebsiteAddress + "', @PageWebsite='" + PageWebsite + "', @PageTypeID='"+ PageTypeID + "',@PageCategoryID='" + PageCategoryID + "',@PhysicalAddress='" + PhysicalAddress + "',@FeedChanelLegalEntityTypeID='" + FeedChanelLegalEntityTypeID + "', @FeedChanelLegalEntityID='" + FeedChanelLegalEntityID + "', @Pagelogo='" + Pagelogo + "',@PageBanner='" + PageBanner + "', @ParentPageID='" + ParentPageID + "', @LogoWebsiteID='" + LogoWebsiteID + "', @BannerWebsiteID='" + BannerWebsiteID + "',@PageID=@PageID output, @FeedChannelID = @FeedChannelID output,@PageFeedID=@PageFeedID output; select @PageID, @FeedChannelID, @PageFeedID");
            }
            else if (ActionType == "Get")
            {

            }
            else if (ActionType == "Update") 
            {
                Response = con.InsertUpdateCommand("declare @PageFeedID int= 0, @PageID int='" + PageFeedID + "', @FeedChannelID int= '" + FeedChannelID + "';exec glivebooks.[dbo].[crm_insert_Feed_page] @WebsiteID='" + WebsiteID + "',@loginID='" + loginID + "',@PageName='" + PageName + "',@PageDescription='" + PageDescription + "', @PageFolder='" + PageFolder + "',@WebsiteAddress='" + WebsiteAddress + "', @PageWebsite='" + PageWebsite + "', @PageTypeID='15',@PageCategoryID='" + PageCategoryID + "',@PhysicalAddress='" + PhysicalAddress + "',@FeedChanelLegalEntityTypeID='" + FeedChanelLegalEntityTypeID + "', @FeedChanelLegalEntityID='" + FeedChanelLegalEntityID + "', @Pagelogo='" + Pagelogo + "',@PageBanner='" + PageBanner + "', @ParentPageID='" + ParentPageID + "', @LogoWebsiteID='" + LogoWebsiteID + "', @BannerWebsiteID='" + BannerWebsiteID + "',@PageID=@PageID output, @FeedChannelID = @FeedChannelID output,@PageFeedID=@PageFeedID output; select @PageID, @FeedChannelID, @PageFeedID");
            }
            return Json(Response, JsonRequestBehavior.AllowGet);
        }



    }
}
