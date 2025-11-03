using grapevine.io;
using Newtonsoft.Json;
using oxyzenapp.Helpers;
using OxyzenHomes.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using oxyzenapp.Share.Services;

namespace oxyzenapp.Controllers.Attendance
{
    public class botController : Controller
    {
        private CommonDataService dataService = new CommonDataService();
        private ConnnectionMaster con = new ConnnectionMaster();

        public ActionResult AddBot(int BOTID = 0,int BOTbyFeedChannelID=0,int BOTTypeID = 0,int SystemBOT =0, int BOTbyEntityFeedChannelID = 0, string BOTDescription = "")
        {

            string sqlQuery = "exec dbo.[crm_insert_feed_BOT]" +
                  "@Action='Insert'," +
                   "@BOTID='" + BOTID +  
                   "',@BOTbyFeedChannelID='" + BOTbyFeedChannelID +
                   "',@BOTTypeID ='" + BOTTypeID +
                    "',@SystemBOT='" + SystemBOT +
                   "',@BOTbyEntityFeedChannelID='" + BOTbyEntityFeedChannelID +
                    "',@BOTDescription='" + BOTDescription + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult getBot(int BOTID = 0)
        {
            string sqlQuery = "exec dbo.[crm_insert_feed_BOT]" +
                  "@Action='Get'," +
                   "@BOTID='" + BOTID + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult deleteBot(int BOTID = 0)
        {
            string sqlQuery = "exec dbo.[crm_insert_feed_BOT]" +
                  "@Action='Delete'," +
                   "@BOTID='" + BOTID + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult getBotType()
        {
            string sqlQuery = "exec dbo.[crm_insert_feed_BOT] @Action='Get BOT Types'";
            // "@BOTID='" + BOTID + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        //
        public ActionResult insertSubscribedBOT(int BOTID = 0, int SubscribedByFeedChannelID = 0, int BOTTemplateID = 0, int PageFeedChannelID = 0, int BOTAvatarID = 0)
        {
            string sqlQuery = "exec glivebooks.dbo.[crm_insert_feed_BOT] @Action = 'Subscribe BOT',@BOTID='" + BOTID +
                      "',@BOTAvatarID='" + BOTAvatarID +
                      "',@SubscribedByFeedChannelID='" + SubscribedByFeedChannelID +
                      "',@BOTTemplateID='" + BOTTemplateID +
                      "',@PageFeedChannelID='" + PageFeedChannelID +
                      "',@MessageTemplateID='" + BOTAvatarID + "'";

            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult getSubscribedBOT(int BOTID = 0, int SubscribedByFeedChannelID = 0)
        {
            string sqlQuery = "exec glivebooks.dbo.[crm_insert_feed_BOT] @Action = 'get Subscribed BOTs',@BOTID='" + BOTID +
                    
                      "',@SubscribedByFeedChannelID='" + SubscribedByFeedChannelID +  "'";

            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult deleteSubscribedBOT(int BOTID = 0, int SubscribedByFeedChannelID = 0, int BOTTemplateID=0 , int PageFeedChannelID = 0)
        {
            string sqlQuery = "exec glivebooks.dbo.[crm_insert_feed_BOT] @Action = 'Delete Subscribe BOT',@BOTID='" + BOTID +
                      "',@BOTTemplateID='" + BOTTemplateID +
                      "',@PageFeedChannelID='" + BOTTemplateID +
                      "',@SubscribedByFeedChannelID='" + SubscribedByFeedChannelID + "'";
  

            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
        }


        // Avatar Start
        public ActionResult addAvatar(int BOTID = 0, int BOTAvatarID = 0 ,string BOTAvatarName = "", string BOTAvatarIcon= "")
        {
            String sqlQuery = "exec dbo.[crm_insert_feed_BOT]" +
                "@Action='Insert Bot Avatar'," +
                "@BOTID='" + BOTID + "'," +
                "@BOTAvatarID='" + BOTAvatarID + "'," +
                "@BOTAvatarIcon='" + BOTAvatarIcon + "'," +
                "@BOTAvatarName='" + BOTAvatarName + "'"; 
             var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult deleteAvatar(int BOTID = 0, int BOTAvatarID = 0)
        {


            String sqlQuery = "exec dbo.[crm_insert_feed_BOT]" +
                "@Action='Delete Bot Avatar'," +
                "@BOTID='" + BOTID + "'," +
                "@BOTAvatarID='" + BOTAvatarID + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
            
        }
        public ActionResult getAvatar(int BOTID = 0)
        {
            string sqlQuery = "exec dbo.[crm_insert_feed_BOT]" +
                  "@Action='Get Bot Avatar'," +
                   "@BOTID='" + BOTID + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult getAvatarIcon(int BOTID = 0)
        {
            string sqlQuery = "exec dbo.[crm_insert_feed_BOT]" +
                  "@Action='Get Bot Avatar Icon'," +
                   "@BOTID='" + BOTID + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
        }


        // Avatar end


        //Bot  dailog flow
        public ActionResult insertBotDailogFlow(int BOTID = 0, int DialogID = 0, int BOTTemplateID = 0, int ApplyCondition = 0, int Condition = 0,  string ConditionValue = "", int NextBOTID= 0, int NextBOTTemplateID = 0)
        {
            string sqlQuery = "exec glivebooks.dbo.[crm_insert_feed_BOT] @Action = 'Insert BOT Dialog flow',@DialogID='" + DialogID + "',@BOTID='" + BOTID+
                      "',@BOTTemplateID='" + BOTTemplateID +
                      "',@ApplyCondition='" + ApplyCondition +
                      "',@Condition='" + Condition +
                      "',@ConditionValue='" + ConditionValue +
                      "',@NextBOTID='" + NextBOTID +
                      "',@NextBOTTemplateID='" + NextBOTTemplateID + "'";
         
   var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult deleteBotDailogFlow(int BOTID = 0, int DialogID = 0)
        {
            string sqlQuery = "exec glivebooks.dbo.[crm_insert_feed_BOT] @Action = 'Delete BOT Dialog flow',@DialogID='" + DialogID + "',@BOTID='" + BOTID + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult getBotDailogFlow(int BOTID = 0,int DialogID = 0)
        {
            string sqlQuery = "exec glivebooks.dbo.[crm_insert_feed_BOT] @Action = 'Get BOT Dialog flow',@DialogID='" + DialogID + "',@BOTID='" + BOTID + "'";
              var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        //Bot  Template
        public ActionResult getBotTemplate(int BOTID = 0, int BOTTemplateID = 0)
        {
            string sqlQuery = "exec glivebooks.dbo.[crm_insert_feed_BOT] @Action = 'Get Bot Template',@BOTTemplateID='" + BOTTemplateID + "',@BOTID='" + BOTID + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult getBotCondition(int BOTID = 0)
        {
            string sqlQuery = "exec glivebooks.dbo.[crm_insert_feed_BOT] @Action = 'Get BOT Conditions',@BOTID='" + BOTID + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
        }

        //AAB
        public ActionResult insertAAB(int BOTID = 0, int ApplicationEventTypeID = 0, int ApplicationID = 0)
        {
            string sqlQuery = "exec glivebooks.dbo.[crm_insert_feed_BOT] @Action = 'Add AAB',@BOTID='" + BOTID +
                      "',@ApplicationEventTypeID='" + ApplicationEventTypeID +
                      "',@ApplicationID='" + ApplicationID + "'";

            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult getAAB(int BOTID = 0, int ApplicationID = 0)
        {
            string sqlQuery = "exec glivebooks.dbo.[crm_insert_feed_BOT] @Action = 'Get AAB',@BOTID='" + BOTID +
                       "',@ApplicationID='" + ApplicationID + "'";

            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult deleteAAB(int BOTID = 0, int ApplicationID = 0, int ApplicationEventTypeID= 0)
        {
            string sqlQuery = "exec glivebooks.dbo.[crm_insert_feed_BOT] @Action = 'Delete AAB',@BOTID='" + BOTID +
                   "',@ApplicationEventTypeID='" + ApplicationEventTypeID +
                       "',@ApplicationID='" + ApplicationID + "'";

            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
        }

        //UAB
        public ActionResult insertUAB(int BOTID = 0, int UABEntityFeedChannelID = 0, int UABPageFeedChannelID = 0,int UABPageTypeID=0,int UABPageFeedChannelCategoryID = 0 ,int ApplicationID = 0)
        {
            string sqlQuery = "exec glivebooks.dbo.[crm_insert_feed_BOT] @Action = 'Add UAB',@BOTID='" + BOTID +
                      "',@UABEntityFeedChannelID='" + UABEntityFeedChannelID +
                      "',@UABPageFeedChannelID='" + UABPageFeedChannelID +
                      "',@UABPageTypeID='" + UABPageTypeID +
                      "',@UABPageFeedChannelCategoryID='" + UABPageFeedChannelCategoryID +
                      "',@ApplicationID='" + ApplicationID + "'";

            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult getUAB(int BOTID = 0, int UABEntityFeedChannelID = 0)
        {
            string sqlQuery = "exec glivebooks.dbo.[crm_insert_feed_BOT] @Action = 'Get UAB',@BOTID='" + BOTID +
                       "',@UABEntityFeedChannelID='" + UABEntityFeedChannelID + "'";

            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult deleteUAB(int BOTID = 0,int UABPageTypeID = 0, int UABEntityFeedChannelID = 0, int UABPageFeedChannelCategoryID = 0, int UABPageFeedChannelID = 0)
        {
            string sqlQuery = "exec glivebooks.dbo.[crm_insert_feed_BOT] @Action = 'Delete UAB',@BOTID='" + BOTID +
                   "',@UABPageTypeID='" + UABPageTypeID +
                   "',@UABEntityFeedChannelID='" + UABEntityFeedChannelID +
                   "',@UABPageFeedChannelCategoryID='" + UABPageFeedChannelCategoryID +
                       "',@UABPageFeedChannelID='" + UABPageFeedChannelID + "'";

            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
        }

     
        public ActionResult insertTemplateSubscription(int BOTID = 0, int SubscribedByFeedChannelID = 0, int BOTTemplateID = 0, int PageFeedChannelID = 0, int MessageTemplateID = 0)
        {
            string sqlQuery = "exec glivebooks.dbo.[crm_insert_feed_BOT] @Action = 'Insert BOT Template Subscription',@BOTID='" + BOTID +
                      "',@SubscribedByFeedChannelID='" + SubscribedByFeedChannelID +
                      "',@BOTTemplateID='" + BOTTemplateID +
                      "',@PageFeedChannelID='" + PageFeedChannelID +
                      "',@MessageTemplateID='" + MessageTemplateID + "'";

            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult getTemplateSubscription(int BOTID = 0, int SubscribedByFeedChannelID = 0)
        {
            string sqlQuery = "exec glivebooks.dbo.[crm_insert_feed_BOT] @Action = 'Get BOT Template Subscription',@BOTID='" + BOTID +
                      "',@SubscribedByFeedChannelID='" + SubscribedByFeedChannelID +"'";

            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult deleteTemplateSubscription(int BOTID = 0, int SubscribedByFeedChannelID = 0, int BOTTemplateID = 0, int PageFeedChannelID = 0)
        {
            string sqlQuery = "exec glivebooks.dbo.[crm_insert_feed_BOT] @Action = 'Delete BOT Template Subscription',@BOTID='" + BOTID +
                      "',@SubscribedByFeedChannelID='" + SubscribedByFeedChannelID +
                        "',@BOTTemplateID='" + BOTTemplateID +
                      "',@PageFeedChannelID='" + PageFeedChannelID + "'";

            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
        }


        //--
      



    }



}
