using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using oxyzenapp.Share.Services;
namespace oxyzenapp.Controllers.Attendance
{
    public class empAdvanceController : Controller
    {
        private CommonDataService dataService = new CommonDataService();
      

    public ActionResult getExeSummary(int CompanyFeedChannelID = 0, int ExecutiveFeedChannelID = 0, int AdvancebyCompanyFeedChannelID = 0, int AdvanceID = 0)
    {

        String sqlQuery = "exec ode.dbo.[ode_insert_Company_executive_advances] " +
             "@Action='Get Executive Summary'," +
             "@CompanyFeedChannelID='" + CompanyFeedChannelID + "'," +
             "@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID + "'," +
             "@AdvancebyCompanyFeedChannelID='" + AdvancebyCompanyFeedChannelID + "'," +
             "@AdvanceID='" + AdvanceID + "'";
        var result = dataService.GetDataResult(sqlQuery);
        if (result.errors.Any())
            return Json(result.errors, JsonRequestBehavior.AllowGet);

        return Json(result.result, JsonRequestBehavior.AllowGet);
        }
      
    public ActionResult insertEmpAdvance(int CompanyFeedChannelID = 0, int ExecutiveFeedChannelID = 0, int AdvancebyCompanyFeedChannelID = 0, int AdvanceID = 0, string Amount = "", string AdvanceDate="",string EMIs="",string EMI="")
        {

            String sqlQuery = "exec ode.dbo.[ode_insert_Company_executive_advances] " +
                 "@Action='Insert Emp Advance'," +
                 "@CompanyFeedChannelID='" + CompanyFeedChannelID + "'," +
                 "@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID + "'," +
                 "@AdvancebyCompanyFeedChannelID='" + AdvancebyCompanyFeedChannelID + "'," +
                 "@AdvanceID='" + AdvanceID + "'," +
                 "@Amount='" + Amount + "'," +
                 "@AdvanceDate='" + dataService.FormatDate(AdvanceDate) + "'," +
                 "@EMIs='" + @EMIs + "'," +
                 "@EMI='" + EMI + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult getExeAdvanceDetails(int CompanyFeedChannelID=0, int ExecutiveFeedChannelID=0, int AdvancebyCompanyFeedChannelID=0, int AdvanceID = 0)
        {

            String sqlQuery = "exec ode.dbo.[ode_insert_Company_executive_advances] " +
                 "@Action='Get Executive Advance Details'," +
                 "@CompanyFeedChannelID='" + CompanyFeedChannelID + "'," +
                 "@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID + "'," +
                 "@AdvancebyCompanyFeedChannelID='" + AdvancebyCompanyFeedChannelID + "'," +
                 "@AdvanceID='" + AdvanceID + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
    public ActionResult deleteExeAdvance(int CompanyFeedChannelID = 0, int ExecutiveFeedChannelID = 0, int AdvancebyCompanyFeedChannelID = 0, int AdvanceID = 0)
    {

        String sqlQuery = "exec ode.dbo.[ode_insert_Company_executive_advances] " +
             "@Action='Delete Emp Advance'," +
             "@CompanyFeedChannelID='" + CompanyFeedChannelID + "'," +
             "@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID + "'," +
             "@AdvancebyCompanyFeedChannelID='" + AdvancebyCompanyFeedChannelID + "'," +
             "@AdvanceID='" + AdvanceID + "'";
        var result = dataService.GetDataResult(sqlQuery);
        if (result.errors.Any())
            return Json(result.errors, JsonRequestBehavior.AllowGet);

        return Json(result.result, JsonRequestBehavior.AllowGet);
        }
      
    public ActionResult getAdvanceProvidingCompany(int CompanyFeedChannelID = 0,  int AdvancebyCompanyFeedChannelID = 0)
        {

            String sqlQuery = "exec ode.dbo.[ode_insert_Company_advance_providing_company] " +
                 "@Action='Get Advance Providing Company'," +
                 "@CompanyFeedChannelID='" + CompanyFeedChannelID + "'," +
                  "@AdvancebyCompanyFeedChannelID='" + AdvancebyCompanyFeedChannelID + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
    public ActionResult deleteAdvanceProvidingCompany(int CompanyFeedChannelID = 0,   int AdvancebyCompanyFeedChannelID = 0 )
    {

        String sqlQuery = "exec ode.dbo.[ode_insert_Company_advance_providing_company] " +
             "@Action='Delete Advance Providing Company'," +
             "@CompanyFeedChannelID='" + CompanyFeedChannelID + "'," +
              "@AdvancebyCompanyFeedChannelID='" + AdvancebyCompanyFeedChannelID + "'";
        var result = dataService.GetDataResult(sqlQuery);
        if (result.errors.Any())
            return Json(result.errors, JsonRequestBehavior.AllowGet);

        return Json(result.result, JsonRequestBehavior.AllowGet);
    }


}
}