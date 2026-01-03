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

        public static string FormatDate(string date)
        {
            if (DateTime.TryParse(date, out DateTime d))
                return d.ToString("dd-MM-yyyy hh:mm tt");

            return ""; // return empty if date invalid
        }

        public ActionResult companyAttendenceAdmin(int CompanyFeedChannelID = 0, int ExecutiveFeedChannelID = 0)
        {
           
            String sqlQuery = "select ode.dbo.ode_is_company_attendance_admin(" +CompanyFeedChannelID + "," + ExecutiveFeedChannelID + ")";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult insertLog(string LogDateTime = "", int CompanyFeedChannelID = 0, int ExecutiveFeedChannelID = 0, int FeedID=0,int PlaceID =0 , string TimeLogTypeID="", string lat="", string lng="")
        {

            string LogText = " ";

            if (TimeLogTypeID == "1")
            {
                LogText = "Check-in";
            }
            else if (TimeLogTypeID == "-1")
            {
                LogText = "Check-out";
            }


            String sqlQuery = "exec ode.dbo.ode_insert_company_executive_attendance " +
                 "@Action='log'," +
                 "@CompanyFeedChannelID='" + CompanyFeedChannelID + "'," +
                 "@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID + "'," +
                 "@FeedID='" + FeedID + "'," +
                 "@PlaceID='" + PlaceID + "'," +
                 "@TimeLogTypeID='" + TimeLogTypeID + "'," +
                 "@LogText='" + LogText + "'," +
                 "@lat='" + lat + "'," +
                 "@lng='" + lng + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult getLog(string LogDateTime = "", int CompanyFeedChannelID = 0, int ExecutiveFeedChannelID = 0)
        {
             
            String sqlQuery = "exec ode.dbo.ode_insert_company_executive_attendance " +
                 "@Action='get log'," +
                 "@CompanyFeedChannelID='" + CompanyFeedChannelID + "'," +
                 "@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID + "'," +
                 "@LogDateTime='" + LogDateTime + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);
        }

        
    public ActionResult getMonthlyAttendance(string PresenceDate = "", int CompanyFeedChannelID = 0, int ManagerFeedChannelID = 0)
        {

            String sqlQuery = "exec ode.dbo.ode_get_company_employee_attendance " +
                 "@Action='Get Monthly Attendance'," +
                 "@CompanyFeedChannelID='" + CompanyFeedChannelID + "'," +
                 "@ManagerFeedChannelID='" + ManagerFeedChannelID + "'," +
                 "@PresenceDate='" + dataService.FormatDate(PresenceDate) + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);
        }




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
        public ActionResult getCompanyEmployees(int CompanyFeedChannelID = 0, int ManagerFeedChannelID = 0, string YearMonth = null)
        {
            YearMonth = !string.IsNullOrEmpty(YearMonth) ? dataService.FormatDate(YearMonth,true) : "";
            String sqlQuery = "select * from ode.dbo.ode_get_Company_employees(" + CompanyFeedChannelID + "," + ManagerFeedChannelID + ",'" + YearMonth + "')";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult getWorkteam(int EntityFeedChannelID = 0, int loginID = 0, int PageID = 0 , int PageSize=20,  string SearchString = "")
        {
          
            String sqlQuery = "exec dbo.[crm_insert_Feed_Workteam] @Action ='Get',@EntityFeedChannelID='" + EntityFeedChannelID + "',@WebsiteID='9',@loginID='" + loginID + "',@pageID='" + PageID + "',@Pagesize='" + PageSize + "',@SearchString='" + SearchString + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult getWorkteamSpaces(int WorkteamID = 0, int loginID = 0, string SearchString = "")
        {

            String sqlQuery = "exec[glivebooks].dbo.crm_insert_Feed_Workteam @Action = 'get spaces',@WebsiteID = 9,@loginID = '" + loginID + @"',@WorkteamID = '" + WorkteamID + "',@SearchString = '" + SearchString + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult getWorkteamMembers(int EntityFeedChannelID = 0, int CompanyPayrollTeamID = 0, string YearMonth = "")
        {

            YearMonth = !string.IsNullOrEmpty(YearMonth) ? dataService.FormatDate(YearMonth, true) : "";
            String sqlQuery = "select * from ode.dbo.ode_get_company_employee_payroll_team('" + EntityFeedChannelID + "','" + CompanyPayrollTeamID + "','" + YearMonth + "')";
             var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult getAccountHead(int EntityFeedChannelID = 0, string ParentAccountGroupNumber = "")
        {
            String sqlQuery = "exec dbo.[crm_insert_feed_hk_account_head] @Action='Get',@EntityFeedChannelID ='" + EntityFeedChannelID + "',@ParentAccountGroupNumber='" + ParentAccountGroupNumber + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult getMedia(int MediaID = 0)
        {
            
            String sqlQuery = "Exec [dbo].[crm_get_media] @MediaID ='" +MediaID + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult getCurrencyList()
        {
            
            String sqlQuery = "exec glivebooks.dbo.BindCurrency";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult getCompanyAttendanceStatus()
        {

            String sqlQuery = "exec ode.dbo.ode_get_CompanyAttendanceStatus";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
        }




    }
}