using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using oxyzenapp.Share.Services;
namespace oxyzenapp.Controllers.Attendance
{
    public class attendanceController : Controller
    {
        private CommonDataService dataService = new CommonDataService();
        public ActionResult getExecutiveWorkteam(int WorkteamID = 0, int WorkteamConfigID = 0, string YearMonth = "", string CompanyPayrollTeamID = "", int CompanyFeedChannelID = 0, int ExecutiveFeedChannelID = 0)
        {
            //using in Sales.Net
           String sqlQuery = "exec ode.dbo.[ode_insert_company_Executive_workteam]" +
                "@Action='get Executive Workteam'," +
                "@WorkteamID='" + WorkteamID + "'," +
                "@CompanyFeedChannelID='" + CompanyFeedChannelID + "'," +
                "@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID + "'," +
                "@WorkteamConfigID='" + WorkteamConfigID + "'," +
                "@YearMonth='" + YearMonth + "'," +
                "@CompanyPayrollTeamID='" + CompanyPayrollTeamID + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if(result.errors.Any())
             return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult checkQrScanAttendance(int EntityFeedChannelID = 0, int ExecutiveFeedChannelID = 0)
        {
            //using in Sales.Net
            String sqlQuery = "select  ode.dbo.ode_check_qrscan_attendance(" + EntityFeedChannelID + "," + ExecutiveFeedChannelID + ")";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
           return Json(result.result, JsonRequestBehavior.AllowGet);
        }

    }
}