
using System.Web.Mvc;
using System.Data;
using OxyzenHomes;
using OxyzenHomes.Models;
using OxyzenHomes.Framework;

using oxyzenapp.Framework;
using L4sms;
using System.Collections.Generic;

namespace oxyzenapp.Controllers
{
    public class PartialPageController : Controller
    {
        // GET api/<controller>
        workplaceController _workplace = new workplaceController();
        CustomerEntity obj = new CustomerEntity();

        public ActionResult CreateGrapevinePage()
        {
            return PartialView("~/Views/workplace/_CreateGrapevinePage.cshtml");
        }
        
        public ActionResult ActivityPagePopUps()
        {
            return PartialView("~/Views/workplace/_ActivityPagePopUps.cshtml");
        }
        public ActionResult FeedPopUps()
        {
            Feed_Channel_List Feed_Channel_List = new Feed_Channel_List();
            Feed_Channel_List._List_Crm_FeedVisiblity = _workplace.Get_Crm_FeedVisiblity();
            Feed_Channel_List._Currency = _workplace.bind_Currency_Country();
            List<Framework.loginInfo> loginInfo = new List<Framework.loginInfo>();
            loginInfo = obj.retrivelogininfo();
            Feed_Channel_List.loginInfo = loginInfo;
            return PartialView("~/Views/workplace/_FeedPopUps.cshtml", Feed_Channel_List);
        }
        public ActionResult PagetabAllPopUps()
        {
            return PartialView("~/Views/workplace/_PagetabAllPopUps.cshtml");
        }
        public ActionResult VendorSettingPops()
        {
            return PartialView("~/Views/workplace/_VendorSettingPops.cshtml");
        }
        public ActionResult StockItemVarriantPops()
        {
            return PartialView("~/Views/workplace/__StockItemVarriantPops.cshtml");
        }
        public ActionResult NearByPlacePopup()
        {
            Feed_Channel_List Feed_Channel_List = new Feed_Channel_List();
            List<Framework.loginInfo> loginInfo = new List<Framework.loginInfo>();
            loginInfo = obj.retrivelogininfo();
            Feed_Channel_List.loginInfo = loginInfo;
            return PartialView("~/Views/workplace/_NearByPlacePopup.cshtml", Feed_Channel_List);
        }
        public ActionResult GroupTabPopUps()
        {
            return PartialView("~/Views/workplace/_GroupTabPopUps.cshtml");
        }
        public ActionResult FileProgressBar()
        {
            return PartialView("~/Views/workplace/_FileProgressBar.cshtml");
        }
        public ActionResult SinglePagePopUp()
        {
            return PartialView("~/Views/workplace/_SinglePagePopUp.cshtml");
        }
        public ActionResult SavedItems()
        {
            return PartialView("~/Views/workplace/_SavedItems.cshtml");
        }
        public ActionResult LifeEvents()
        {
            return PartialView("~/Views/workplace/_LifeEvents.cshtml");
        }
        public ActionResult IndexPrefrences()
        {
            Feed_Channel_List Feed_Channel_List = new Feed_Channel_List();
            List<Framework.loginInfo> loginInfo = new List<Framework.loginInfo>();
            loginInfo = obj.retrivelogininfo();
            Feed_Channel_List.loginInfo = loginInfo;
            return PartialView("~/Views/workplace/_IndexPrefrences.cshtml", Feed_Channel_List);
        }
    }
}