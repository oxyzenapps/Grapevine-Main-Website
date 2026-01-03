using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using oxyzenapp.Share.Services;
namespace oxyzenapp.Controllers.Attendance
{
    public class atdLeavesController : Controller
    {
        private CommonDataService dataService = new CommonDataService();


        public ActionResult getEveryOneOnADay(int CompanyFeedChannelID = 0, int ManagerFeedChannelID = 0, string PresenceDate ="", int PageID = 0, string SearchString= "", string PresenceStatusID = "")
        {
            String sqlQuery = "exec ode.dbo.ode_get_company_employee_attendance " +
                     "@Action='Get EveryOne On A Day'," +
                      "@CompanyFeedChannelID='" + CompanyFeedChannelID + "',@ManagerFeedChannelID='" + ManagerFeedChannelID + "',@PresenceDate='" + dataService.FormatDate(PresenceDate) + "',@PageID='" + PageID + "',@SearchString='" + SearchString + "',@PresenceStatusID='" + PresenceStatusID + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);
            
        }
        public ActionResult insertLeave(int CompanyFeedChannelID = 0, int ExecutiveFeedChannelID = 0, int LeaveTypeID = 0, string LeaveReason = "", string FromDate = "", string ToDate = "")
        {

            String sqlQuery = "Declare @ReturnValue  int= 0;exec ode.dbo.ode_insert_company_executive_attendance " +
                 "@Action='Apply Leave'," +
                 "@CompanyFeedChannelID='" + CompanyFeedChannelID + "'," +
                 "@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID + "'," +
                 "@LeaveTypeID='" + LeaveTypeID + "'," +
                 "@LeaveReason=N'" + LeaveReason.Replace("'", "''") + "'," +
                 "@ToDate='" + dataService.FormatDate(ToDate) + "'," +
                 "@FromDate='" + dataService.FormatDate(FromDate) + "',@ReturnValue=@ReturnValue output;select @ReturnValue as ReturnValue";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult updateLeave(int AdminFeedChannelID = 0, int CompanyFeedChannelID = 0, int ExecutiveFeedChannelID = 0, int LeaveTypeID = 0, int LeaveStatusID = 0, string LeaveReason = "", string ToDate = "", string FromDate = "")
        {

            String sqlQuery = "Declare @ReturnValue  int= 0;exec ode.dbo.ode_insert_company_executive_attendance " +
              "@Action='Update Leave'," +
              "@AdminFeedChannelID='" + AdminFeedChannelID + "'," +
              "@CompanyFeedChannelID='" + CompanyFeedChannelID + "'," +
              "@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID + "'," +
              "@LeaveStatusID='" + LeaveStatusID + "'," +
              "@LeaveTypeID='" + LeaveTypeID + "'," +
                 "@LeaveReason=N'" + LeaveReason.Replace("'", "''") + "'," +
                "@ToDate='" + dataService.FormatDate(ToDate) + "'," +
          "@FromDate='" + dataService.FormatDate(FromDate) + "',@ReturnValue=@ReturnValue output;select @ReturnValue as ReturnValue";
            var result = dataService.GetDataResult(sqlQuery);

            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult getLeave(int CompanyFeedChannelID = 0, int ExecutiveFeedChannelID = 0, int LeaveTypeID = 0, string FromDate = "")
        {

            String sqlQuery = "exec ode.dbo.ode_insert_company_executive_attendance " +
                 "@Action='Get Leave'," +
                 "@CompanyFeedChannelID='" + CompanyFeedChannelID + "'," +
                 "@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID + "'," +
                 "@LeaveTypeID='" + LeaveTypeID + "'," +
                  "@FromDate='" + dataService.FormatDate(FromDate) + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult getAllLeave(int CompanyFeedChannelID = 0, int ManagerFeedChannelID = 0, int LeaveStatus = -1, int PageID = 0, string PresenceDate = "")
        {

            String sqlQuery = "exec ode.dbo.ode_get_company_employee_attendance " +
                 "@Action='Get All Leaves'," +
                 "@CompanyFeedChannelID='" + CompanyFeedChannelID + "'," +
                 "@ManagerFeedChannelID='" + ManagerFeedChannelID + "'," +
                 "@PresenceDate='" + dataService.FormatDate(PresenceDate) + "'," +
                 "@PageID='" + PageID + "'," +
                  "@LeaveStatus='" + LeaveStatus + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult deleteLeave(int CompanyFeedChannelID = 0, int ExecutiveFeedChannelID = 0, int LeaveTypeID = 0, string FromDate = "")
        {

            String sqlQuery = "exec ode.dbo.ode_insert_company_executive_attendance " +
                 "@Action='Delete Leave'," +
                 "@CompanyFeedChannelID='" + CompanyFeedChannelID + "'," +
                 "@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID + "'," +
                 "@LeaveTypeID='" + LeaveTypeID + "'," +
                  "@FromDate='" + dataService.FormatDate(FromDate) + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult getLeaveType(int CompanyFeedChannelID = 0, int ExecutiveFeedChannelID = 0)
        {

            String sqlQuery = "exec ode.dbo.ode_insert_company_executive_attendance " +
                 "@Action='Get Leave Type'," +
                 "@CompanyFeedChannelID='" + CompanyFeedChannelID + "'," +
                 "@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult getExePendingLeave(int CompanyFeedChannelID = 0, int ExecutiveFeedChannelID = 0, int LeaveTypeID = 0, string YearMonth = "")
        {

            String sqlQuery = "exec ode.dbo.ode_insert_company_executive_leave_Balance " +
                 "@Action='Get company executive pending leaves'," +
                 "@CompanyFeedChannelID='" + CompanyFeedChannelID + "'," +
                 "@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID + "'," +
                 "@YearMonth='" + dataService.FormatDate(YearMonth, true, "MM-dd-yyyy hh:mm tt") + "'," +
                 "@LeaveTypeID='" + LeaveTypeID + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);
        }

        
    public ActionResult getCompanyExecutiveLeave(int CompanyFeedChannelID = 0, int ExecutiveFeedChannelID = 0, int LeaveTypeID = 0, string YearMonth = "", string Pagesize = "20", int PageID = 0,  string SearchString ="")
        {

            String sqlQuery = "exec ode.dbo.ode_insert_company_executive_leave_Balance " +
                 "@Action='Get company executive leave'," +
                 "@CompanyFeedChannelID='" + CompanyFeedChannelID + "'," +
                 "@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID + "'," +
                 "@YearMonth='" + dataService.FormatDate(YearMonth, true, "MM-dd-yyyy hh:mm tt") + "'," +
                 "@SearchString='" + SearchString + "'," +
                 "@Pagesize='" + Pagesize + "'," +
                 "@PageID='" + PageID + "'," +
                 "@LeaveTypeID='" + LeaveTypeID + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);
        }

         
    public ActionResult insertHoliday(int CompanyFeedChannelID = 0, int AddressID = 0,  string HolidayDescription= "",string HolidayDate = "", string UpdateHolidateDate = "", string GreetingImage= "", string GreetingHtml="")
        {
            GreetingHtml = dataService.stringToHtmlString(GreetingHtml);

        String sqlQuery = "exec ode.dbo.ode_insert_Company_holidays " +
                 "@Action='insert holiday'," +
                 "@CompanyFeedChannelID='" + CompanyFeedChannelID + "'," +
               
                 "@AddressID='" + AddressID + "'," +
                 "@HolidayDescription='" + HolidayDescription + "'," +
                 "@HolidayDate='" +  dataService.FormatDate(HolidayDate,false, "MM-dd-yyyy hh:mm tt") + "'," +
                 "@UpdateHolidateDate='" + dataService.FormatDate(UpdateHolidateDate,false, "MM-dd-yyyy hh:mm tt") + "'," +
                 "@GreetingImage='" + GreetingImage + "'," +
                // "@GreetingHtml='" + GreetingHtml + "'," +
                 "@GreetingHtml='" + GreetingHtml + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
          
    public ActionResult getHoliday(int CompanyFeedChannelID = 0,  int AddressID = 0,    string HolidayDate = "")
    {
       

        String sqlQuery = "exec ode.dbo.ode_insert_Company_holidays " +
                 "@Action='Get holiday'," +
                 "@CompanyFeedChannelID='" + CompanyFeedChannelID + "'," +
                  "@HolidayDate='" + dataService.FormatDate(HolidayDate,false, "MM-dd-yyyy hh:mm tt") + "'," +
                 "@AddressID='" + AddressID + "'";
        var result = dataService.GetDataResult(sqlQuery);
        if (result.errors.Any())
            return Json(result.errors, JsonRequestBehavior.AllowGet);

        return Json(result.result, JsonRequestBehavior.AllowGet);
    }

        public ActionResult deleteHoliday(int CompanyFeedChannelID = 0, int AddressID = 0, string HolidayDate = "")
        {


            String sqlQuery = "exec ode.dbo.ode_insert_Company_holidays " +
                     "@Action='Delete holiday'," +
                     "@CompanyFeedChannelID='" + CompanyFeedChannelID + "'," +
                      "@HolidayDate='" + dataService.FormatDate(HolidayDate,false, "MM-dd-yyyy hh:mm tt") + "'," +
                     "@AddressID='" + AddressID + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insertLeaveLimits(int CompanyFeedChannelID = 0, int AddressID = 0, int LeaveTypeID = 0, int MaxLimitDays = 0, int LimitMonths = 0, bool Calculated = false, bool CarryForward = false, int MaxCarryForwardLeaveDays = 0, int MaxCarryForwardMonhts = 0)
        {
            string sqlQuery = "exec ode.dbo.ode_insert_company_leave_limits " +
                              "@Action='Insert Leave Limits'," +
                              "@CompanyFeedChannelID='" + CompanyFeedChannelID + "'," +
                              "@AddressID='" + AddressID + "'," +
                              "@LeaveTypeID='" + LeaveTypeID + "'," +
                              "@MaxLimitDays='" + MaxLimitDays + "'," +
                              "@LimitMonths='" + LimitMonths + "'," +
                              "@Calculated='" + Calculated + "'," +
                              "@CarryForward='" + CarryForward + "'," +
                              "@MaxCarryForwardLeaveDays='" + MaxCarryForwardLeaveDays + "'," +
                              "@MaxCarryForwardMonhts='" + MaxCarryForwardMonhts + "'";

            var result = dataService.GetDataResult(sqlQuery);

            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult getLeaveLimits( int CompanyFeedChannelID = 0, int AddressID = 0,int LeaveTypeID = 0)
        {
            string sqlQuery = "exec ode.dbo.ode_insert_company_leave_limits " +
                              "@Action='get Leave Limits'," +
                              "@CompanyFeedChannelID='" + CompanyFeedChannelID + "'," +
                              "@AddressID='" + AddressID + "'," +
                              "@LeaveTypeID='" + LeaveTypeID + "'";

            var result = dataService.GetDataResult(sqlQuery);

            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult deleteLeaveLimits(int CompanyFeedChannelID = 0,int AddressID = 0,int LeaveTypeID = 0)
        {
            string sqlQuery = "exec ode.dbo.ode_insert_company_leave_limits " +
                              "@Action='Delete Leave Limits'," +
                              "@CompanyFeedChannelID='" + CompanyFeedChannelID + "'," +
                              "@AddressID='" + AddressID + "'," +
                              "@LeaveTypeID='" + LeaveTypeID + "'";

            var result = dataService.GetDataResult(sqlQuery);

            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);
        }


    }
}