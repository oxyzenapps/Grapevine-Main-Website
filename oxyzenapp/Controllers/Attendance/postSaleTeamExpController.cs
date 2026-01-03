using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Microsoft.Reporting.WinForms;
using oxyzenapp.Share.Services;
namespace oxyzenapp.Controllers.Attendance
{
    public class postSaleTeamExpController : Controller
    {
        private CommonDataService dataService = new CommonDataService();
      
    public ActionResult insertTeamExp(int ExecutiveFeedChannelID = 0, int EntityFeedChannelID = 0 , int WorkteamID = 0, string ExpenseDateTime = "", string ExpenseAccountHead= "", string Currency = "",string Expenses="", int WorkTeamConfigID = 0,int CompanyPayrollTeamID = 0, int MediaID= 0,  string Description="", string Claims="", int ClaimedByFeedChannelID=0, int ExpenseDistributionMethodID=0, string TeamExpenses = "")
        {
      String sqlQuery = "declare @DistributionRecID int= 0; exec dbo.[crm_insert_sales_team_expenses] " +
                 "@Action='insert'," +
                 "@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID +  "',@EntityFeedChannelID = '" + EntityFeedChannelID + "',@WorkteamID = '" + WorkteamID + "',@ExpenseDateTime = '" + dataService.FormatDate(ExpenseDateTime) + "',@ExpenseAccountHead = '" + ExpenseAccountHead + "',@Currency = '" + Currency + "',@Expenses = '" + Expenses + "',@WorkTeamConfigID = '" + WorkTeamConfigID + "',@CompanyPayrollTeamID = '" + CompanyPayrollTeamID + "',@MediaID = '" + MediaID + "',@Description = '" + Description + "',@Claims = '" + Claims + "',@ClaimedByFeedChannelID = '" + ClaimedByFeedChannelID + "',@ExpenseDistributionMethodID = '" + ExpenseDistributionMethodID + "',@TeamExpenses = '" + TeamExpenses + "',@DistributionRecID = @DistributionRecID output; select @DistributionRecID as DistributionRecID";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);

        }
        public ActionResult updateTeamExp(int ExecutiveFeedChannelID = 0, int EntityFeedChannelID = 0, int WorkteamID = 0, string ExpenseDateTime = "", string ExpenseAccountHead = "", string Currency = "", string Expenses = "", int WorkTeamConfigID = 0, int CompanyPayrollTeamID = 0, int MediaID = 0, string Description = "", string Claims = "", int ClaimedByFeedChannelID = 0, int ExpenseDistributionMethodID = 0, string TeamExpenses = "", int DistributionRecID = 0,int SalesTeamExpenseTransactionID = 0 )
        {
            String sqlQuery = "exec dbo.[crm_insert_sales_team_expenses] " +
                       "@Action='Update Team Expenses'," +
                       "@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@WorkteamID='" + WorkteamID + "',@ExpenseDateTime='" + dataService.FormatDate(ExpenseDateTime) + "',@ExpenseAccountHead='" +ExpenseAccountHead + "',@Currency='" + Currency + "',@Expenses='" + Expenses + "',@WorkTeamConfigID='" + WorkTeamConfigID + "',@CompanyPayrollTeamID='" + CompanyPayrollTeamID + "',@MediaID='" + MediaID + "',@Description='" + Description + "',@Claims='" + Claims + "',@ClaimedByFeedChannelID='" +ClaimedByFeedChannelID + "',@ExpenseDistributionMethodID ='" + ExpenseDistributionMethodID + "',@TeamExpenses  ='" + TeamExpenses + "',@DistributionRecID  ='" + DistributionRecID + "',@SalesTeamExpenseTransactionID='" + SalesTeamExpenseTransactionID + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);

        }
        public ActionResult updateExeExp(int ExecutiveFeedChannelID = 0, int EntityFeedChannelID = 0, int WorkteamID = 0, string ExpenseDateTime = "", string ExpenseAccountHead = "", string Currency = "", string Expenses = "", int WorkTeamConfigID = 0, int CompanyPayrollTeamID = 0, int MediaID = 0, string Description = "", string Claims = "", int ClaimedByFeedChannelID = 0, int ExpenseDistributionMethodID = 0, string TeamExpenses = "", int DistributionRecID = 0, int SalesTeamExpenseTransactionID = 0)
        {
            String sqlQuery = "exec dbo.[crm_insert_sales_team_expenses] " +
                       "@Action='Update Executive Expenses'," +
                        "@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@WorkteamID='" + WorkteamID + "',@ExpenseDateTime='" + dataService.FormatDate(ExpenseDateTime) + "',@ExpenseAccountHead='" + ExpenseAccountHead + "',@Currency='" + Currency + "',@Expenses='" + Expenses + "',@WorkTeamConfigID='" + WorkTeamConfigID + "',@CompanyPayrollTeamID='" + CompanyPayrollTeamID + "',@MediaID='" + MediaID + "',@Description='" + Description + "',@Claims='" + Claims + "',@ClaimedByFeedChannelID='" + ClaimedByFeedChannelID + "',@ExpenseDistributionMethodID ='" + ExpenseDistributionMethodID + "',@TeamExpenses  ='" + TeamExpenses + "',@DistributionRecID  ='" + DistributionRecID + "',@SalesTeamExpenseTransactionID='" + SalesTeamExpenseTransactionID + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);

        }


        public ActionResult getTeamExp(
      
        int ExecutiveFeedChannelID = 0,
        int LoginFeedChannelID = 0,
        int EntityFeedChannelID =0,
        int WorkteamID = 0,
        string CompanyPayrollTeamID ="",
        string DistributionRecID="",
        int PageID=1, 
        int PageSize = 50,
        string FromDate = "",
        string Todate = "",
        string ExpenseAccountHead = "",
        string Approved = "",
        string NotApproved = "",
        string Paid = "",
        string NotPaid = "",
      
        bool Print = false )
    {

           
            String sqlQuery = "exec dbo.[crm_insert_sales_team_expenses] " +
             "@Action='get Team expenses'," +
             
             "@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID + "'," +
             "@LoginFeedChannelID='" + LoginFeedChannelID + "'," +
             "@EntityFeedChannelID='" + EntityFeedChannelID + "'," +
             "@WorkteamID='" + WorkteamID + "'," +
             "@CompanyPayrollTeamID='" + CompanyPayrollTeamID + "'," +
             "@DistributionRecID='" + DistributionRecID + "'," +
             "@PageID='" + PageID + "'," +
             "@PageSize='" + PageSize + "'," +
           "@FromDate='" + (!string.IsNullOrEmpty(FromDate)
    ? dataService.FormatDate(FromDate)
    : "") + "',"+
            "@Todate='" + (!string.IsNullOrEmpty(Todate)
    ? dataService.FormatDate(Todate)
    : "") + "',"+
             "@ExpenseAccountHead='" + ExpenseAccountHead + "'," +
             "@Approved='" + Approved + "'," +
             "@NotApproved='" + NotApproved + "'," +
             "@Paid='" + Paid + "'," +
             "@NotPaid='" + NotPaid + "'";
            if (Print == true)
            {
                TempData["RdlcDataTables"] = dataService.DataInDataSet(sqlQuery).Tables;
                TempData["Rdlcsource"] = "TeamExpInfoDataSet,Companyds,Companyds";
                TempData["Rdlcpath"] = "~/Reports/AttendenceReports/SaleTeamExpReport.rdlc";
                  string fName = "Team Expenses Report.pdf";
                  var Filelink = DocFilePrintDownload(fName);
                   return Json(Filelink, JsonRequestBehavior.AllowGet);

            } else
            {
                var result = dataService.GetDataResult(sqlQuery);
                if (result.errors.Any())
                    return Json(result.errors, JsonRequestBehavior.AllowGet);
                    return Json(result.result, JsonRequestBehavior.AllowGet);
            }
        
           
                   
        }
      
             public ActionResult getGroupings(int EntityFeedChannelID = 0, 
                 int ExecutiveFeedChannelID = 0,
                 int WorkteamID = 0,
                 int CompanyPayrollTeamID = 0,
                 string FromDate = "",
                 string ExpenseDateTime = "",
                 string Todate = "",
                 string ExpenseAccountHead = ""
                 
                 )
        {

            String sqlQuery = "exec dbo.[crm_insert_sales_team_expenses] " +
                 "@Action='get groupings'," +
                 "@EntityFeedChannelID='" + EntityFeedChannelID + "'," +
                 "@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID + "'," +
                 "@CompanyPayrollTeamID='" + CompanyPayrollTeamID + "'," +
                 "@WorkteamID='" + WorkteamID + "'," +
                  "@FromDate='" + (!string.IsNullOrEmpty(FromDate)
    ? dataService.FormatDate(FromDate)
    : "") + "'," +
            "@Todate='" + (!string.IsNullOrEmpty(Todate)
    ? dataService.FormatDate(Todate)
    : "") + "'," +
     "@ExpenseDateTime='" + (!string.IsNullOrEmpty(ExpenseDateTime)
    ? dataService.FormatDate(ExpenseDateTime)
    : "") + "'," +


                 "@ExpenseAccountHead='" + ExpenseAccountHead + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);
        }


     public ActionResult getExeExp(int EntityFeedChannelID = 0,
                 int ExecutiveFeedChannelID = 0,
                 int WorkteamID = 0,
                 int CompanyPayrollTeamID = 0,
                 int SalesTeamExpenseTransactionID = 0,
                 int PageID = 0,
                 int PageSize = 50,
                 string GetOnlyExecutiveExpenses = "",
                 string Approved = "",
                 string NotApproved = "",
                 string Paid = "",
                 string NotPaid = "",
                 string FromDate = "",
                 string ExpenseDateTime = "",
                 string Todate = "",
                 string ExpenseAccountHead = ""

                 )
        {

            String sqlQuery = "exec dbo.[crm_insert_sales_team_expenses] " +
                 "@Action='get'," +
                 "@EntityFeedChannelID='" + EntityFeedChannelID + "'," +
                 "@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID + "'," +
                 "@CompanyPayrollTeamID='" + CompanyPayrollTeamID + "'," +
                 "@WorkteamID='" + WorkteamID + "'," +
                  "@SalesTeamExpenseTransactionID='" + SalesTeamExpenseTransactionID + "'," +
                 "@PageID='" + PageID + "'," +
                  "@PageSize='" + PageSize + "'," +
                 "@GetOnlyExecutiveExpenses='" + GetOnlyExecutiveExpenses + "'," +
                 "@Approved='" + Approved + "'," +
                 "@NotApproved='" + NotApproved + "'," +
                 "@NotPaid='" + NotPaid + "'," +
                 "@Paid='" + Paid + "'," +
                  "@FromDate='" + (!string.IsNullOrEmpty(FromDate)
    ? dataService.FormatDate(FromDate)
    : "") + "'," +
            "@Todate='" + (!string.IsNullOrEmpty(Todate)
    ? dataService.FormatDate(Todate)
    : "") + "'," +
     "@ExpenseDateTime='" + (!string.IsNullOrEmpty(ExpenseDateTime)
    ? dataService.FormatDate(ExpenseDateTime)
    : "") + "'," +


                 "@ExpenseAccountHead='" + ExpenseAccountHead + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult deleteExeExp(int ExecutiveFeedChannelID = 0, int LoginFeedChannelID = 0, int EntityFeedChannelID = 0, int vSalesTeamExpenseTransactionID = 0)
        {
            
                    String sqlQuery = "exec dbo.[crm_insert_sales_team_expenses] " +
                       "@Action='Approve Team Expenses'," +
                        "@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID + "',@LoginFeedChannelID = '" + LoginFeedChannelID + "',@EntityFeedChannelID = '" + EntityFeedChannelID + "',@vSalesTeamExpenseTransactionID = '" + vSalesTeamExpenseTransactionID + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);

        }
        public ActionResult deleteTeamExp(int ExecutiveFeedChannelID = 0, int LoginFeedChannelID = 0, int EntityFeedChannelID = 0, int vDistributionRecID = 0)
        {

            String sqlQuery = "exec dbo.[crm_insert_sales_team_expenses] " +
               "@Action='Approve Team Expenses'," +
                "@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID + "',@LoginFeedChannelID = '" + LoginFeedChannelID + "',@EntityFeedChannelID = '" + EntityFeedChannelID + "',@vDistributionRecID='" + vDistributionRecID + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);

        }
        public ActionResult approveTeamExp(int ExecutiveFeedChannelID = 0, int LoginFeedChannelID = 0, int EntityFeedChannelID = 0, int vDistributionRecID = 0)
        {
            String sqlQuery = "exec dbo.[crm_insert_sales_team_expenses] " +
                       "@Action='Approve Team Expenses'," +
                        "@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID + "',@LoginFeedChannelID = '" + LoginFeedChannelID + "',@EntityFeedChannelID = '" + EntityFeedChannelID + "',@vDistributionRecID='" + vDistributionRecID + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);

        }
        public ActionResult approveExeExp(int ExecutiveFeedChannelID = 0, int LoginFeedChannelID = 0, int EntityFeedChannelID = 0, int vSalesTeamExpenseTransactionID = 0, int vDistributionRecID = 0, int PostedInFeedChannelID= 0,int PaymentThroughFeedChannelID=0)
        {

            String sqlQuery = "exec dbo.[crm_insert_sales_team_expenses] " +
                       "@Action='Approve Team Expenses'," +
                        "@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID + "',@LoginFeedChannelID = '" + LoginFeedChannelID + "',@EntityFeedChannelID = '" + EntityFeedChannelID + "',@vSalesTeamExpenseTransactionID='" + vSalesTeamExpenseTransactionID + "',@vDistributionRecID='" + vDistributionRecID + "',@PostedInFeedChannelID='" + PostedInFeedChannelID + "',@PaymentThroughFeedChannelID='" +PaymentThroughFeedChannelID + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);

        }
        public ActionResult payExp(int ExecutiveFeedChannelID = 0, int EntityFeedChannelID = 0, int vSalesTeamExpenseTransactionID = 0, int vDistributionRecID = 0, int PostedInFeedChannelID = 0, int PaymentThroughFeedChannelID = 0, int PaymentLedgerID = 0)
        {

           String sqlQuery = "exec dbo.[crm_insert_sales_team_expenses] " +
                       "@Action='Pay'," +
                        "@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID + "',@EntityFeedChannelID = '" +EntityFeedChannelID + "',@vSalesTeamExpenseTransactionID = '" + vSalesTeamExpenseTransactionID + "',@vDistributionRecID = '" + vDistributionRecID + "',@PostedInFeedChannelID = '" + PostedInFeedChannelID + "',@PaymentThroughFeedChannelID = '" + PaymentThroughFeedChannelID + "',@PaymentLedgerID = '" +PaymentLedgerID + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);

        }
        public ActionResult salesTeamApportionedExpenses(int CompanyPayrollTeamID = 0, int EntityFeedChannelID = 0, string StartofMonth = "", string EndOfMonth = "")
        {
            

            String sqlQuery = "exec dbo.[crm_insert_sales_team_apportioned_expenses] " +
                        // "@Action='Pay'," +
                        "@CompanyPayrollTeamID='" + CompanyPayrollTeamID + "',@EntityFeedChannelID = '" + EntityFeedChannelID + "',@StartofMonth = '" + dataService.FormatDate(StartofMonth) + "',@EndOfMonth = '" + dataService.FormatDate(EndOfMonth) + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);

        }
        public ActionResult crmExpensesAgainstCommissions(int CompanyPayrollTeamID = 0, int EntityFeedChannelID = 0, string FromYearMonth = "", string ToYearMonth = "")
        {
            

            String sqlQuery = "exec dbo.[crm_insert_sales_team_expenses_against_commissions] " +
                        // "@Action='Pay'," +
                        "@CompanyPayrollTeamID='" + CompanyPayrollTeamID + "',@EntityFeedChannelID = '" + EntityFeedChannelID + "',@FromYearMonth = '" + dataService.FormatDate(FromYearMonth) + "',@ToYearMonth = '" + dataService.FormatDate(ToYearMonth) + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);

        }

        public ActionResult getPayrollTeam(int CompanyFeedChannelID = 0, int ExecutiveFeedChannelID = 0,int CompanyPayrollTeamID = 0)
    {

        String sqlQuery = "exec ode.dbo.[ode_insert_company_Executive_workteam] " +
             "@Action='Get Payroll Team'," +
             "@CompanyFeedChannelID='" + CompanyFeedChannelID + "'," +
             "@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID + "'," +
             "@CompanyPayrollTeamID='" + CompanyPayrollTeamID + "'";
        var result = dataService.GetDataResult(sqlQuery);
        if (result.errors.Any())
            return Json(result.errors, JsonRequestBehavior.AllowGet);

        return Json(result.result, JsonRequestBehavior.AllowGet);
    }
        public ActionResult deletePayrollTeam(int CompanyFeedChannelID = 0, int ExecutiveFeedChannelID = 0, int CompanyPayrollTeamID = 0)
        {

            String sqlQuery = "exec ode.dbo.[ode_insert_company_Executive_workteam] " +
                 "@Action='Delete Payroll Team'," +
                 "@CompanyFeedChannelID='" + CompanyFeedChannelID + "'," +
                 "@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID + "'," +
                 "@CompanyPayrollTeamID='" + CompanyPayrollTeamID + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult DocFilePrintDownload(string filename)
        {
            dynamic RdlcReportdata = TempData["RdlcDataTables"];
            string renderformat = "PDF";
            string mimeType;
           
            if (string.IsNullOrEmpty(filename) == false)
            {
                /* ex  abs.pdf , abc.xls*/
                if (filename.Contains(".") == true)
                {
                    string[] fileExtension = filename.Split('.');
                    filename = fileExtension[0] + DateTime.Now.ToString("ddMMyyyyhhmmss") + "." + fileExtension[1];
                    if (fileExtension[1] == "xls") { renderformat = "Excel"; }
                    if (fileExtension[1] == "jpg") { mimeType = "Image/jpeg"; }
                    if (fileExtension[1] == "jpg" || fileExtension[1] == "png" || fileExtension[1] == "gif") { renderformat = "Image"; }

                }
                else
                {
                    filename = filename + DateTime.Now.ToString("ddMMyyyyhhmmss") + ".pdf";
                }
            }
            else
            {

                filename = "GrapevineDocument_" + DateTime.Now.ToString("ddMMyyyyhhmmss") + ".pdf";
            }
            //  filename =  filename.ToLower();


            LocalReport localReport = new LocalReport();
            localReport.DataSources.Clear();
            string dbstr = TempData["Rdlcsource"].ToString();
            string[] dbname;
            if (dbstr.Contains(",") == true)
            {
                string[] x1 = dbstr.Split(',');
                dbname = x1;
            }
            else
            {
                string[] x2 = { dbstr };
                dbname = x2;
            }
            if (RdlcReportdata.Count > 0)
            {
                for (int i = 0; i < RdlcReportdata.Count; i++)
                {
                    ReportDataSource reportdata = new ReportDataSource(dbname[i], RdlcReportdata[i]);
                    localReport.DataSources.Add(reportdata);
                }
            }
            string rdlcmappath = TempData["Rdlcpath"].ToString();
            localReport.ReportPath = Server.MapPath(rdlcmappath);
            localReport.EnableExternalImages = true;
            Warning[] warnings;
            string[] streamids;
            string encoding;
            string extension;
            string deviceInfo = "<DeviceInfo><ColorDepth>32</ColorDepth><DpiX>350</DpiX><DpiY>350</DpiY><OutputFormat>png</OutputFormat></DeviceInfo>";
            byte[] bytes = localReport.Render(renderformat, deviceInfo, out mimeType, out encoding, out extension, out streamids, out warnings);
            Response.ClearHeaders();
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment;filename=" + filename);

            Response.ContentType = mimeType;
            string RDLCFilesLink = ConfigurationManager.AppSettings["RDLCFilesLink"].ToString();
            string Path1 = System.Web.HttpContext.Current.Server.MapPath("~/RDLCFiles/");
            Path1 = Path1 + filename;
            RDLCFilesLink = RDLCFilesLink + filename;
            System.IO.File.WriteAllBytes(Path1, bytes);
            //Response.Flush();
            //Response.End();

            //Response.BinaryWrite(bytes);

            //System.Web.UI.ScriptManager.RegisterStartupScript(page, page.GetType(), "alert", "alert('msg');", true);

            return Json(RDLCFilesLink, JsonRequestBehavior.AllowGet);
        }



    }
}