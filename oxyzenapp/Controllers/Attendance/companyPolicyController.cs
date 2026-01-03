using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using oxyzenapp.Share.Services;
namespace oxyzenapp.Controllers.Attendance
{
    public class companyPolicyController : Controller
    {
        private CommonDataService dataService = new CommonDataService();
        [ValidateInput(false)]
        public ActionResult insertCompanyPolicy(int CompanyFeedChannelID, string DocumentFileName, string EffectivDate, int AddressID, string PolicyTitle, string Expired)
        {

            String sqlQuery = "exec ode.dbo.[ode_insert_Company_Policy_documents] " +
                 "@Action='insert'," +
               "@CompanyFeedChannelID='" + CompanyFeedChannelID + "'," +
                "@DocumentFileName='" + DocumentFileName + "'," +
                "@EffectivDate='" + dataService.FormatDate(EffectivDate, false, "MM/dd/yyyy hh:mm tt") + "'," +
                "@AddressID='" + AddressID + "'," +
                "@PolicyTitle='" + PolicyTitle + "'," +
                "@Expired='" + Expired + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult getCompanyPolicy(int CompanyFeedChannelID, int AddressID, string EffectivDate)
        {

            String sqlQuery = "exec ode.dbo.[ode_insert_Company_Policy_documents] " +
                 "@Action='get'," +
                "@CompanyFeedChannelID='" + CompanyFeedChannelID + "'," +
                "@AddressID='" + AddressID + "'," +
                "@EffectivDate='" + dataService.FormatDate(EffectivDate) + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult deleteCompanyPolicy(int CompanyFeedChannelID, int AddressID, string EffectivDate="", string PolicyTitle="")
        {

            String sqlQuery = "exec ode.dbo.[ode_insert_Company_Policy_documents] " +
                 "@Action='Delete'," +
                "@CompanyFeedChannelID='" + CompanyFeedChannelID + "'," +
                "@AddressID='" + AddressID + "'," +
               "@PolicyTitle='" + PolicyTitle + "'," +
                "@EffectivDate='" + dataService.FormatDate(EffectivDate) + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);
        }

    }
}