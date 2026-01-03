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
    public class payScaleController : Controller
    {
        private CommonDataService dataService = new CommonDataService();
      
    
    public ActionResult getExePayroll(int CompanyFeedChannelID = 0, int ExecutiveFeedChannelID = 0,   string YearMonth = "",string Approved = "", string NotApproved="", string Paid="", string NotPaid="",
        bool Print = false )
    {

        String sqlQuery = "exec ode.dbo.[ode_insert_company_Pay_Scales] " +
             "@Action='Get Executive Pay roll'," +
             "@CompanyFeedChannelID='" + CompanyFeedChannelID + "'," +
             "@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID + "'," +
             "@YearMonth='" + dataService.FormatDate(YearMonth, true, "MM-dd-yyyy hh:mm tt") + "'," +
             "@Approved='" + Approved + "'," +
             "@NotApproved='" + NotApproved + "'," +
             "@Paid='" + Paid + "'," +
             "@NotPaid='" + NotPaid + "'";
            if (Print == true)
            {
                TempData["RdlcDataTables"] = dataService.DataInDataSet(sqlQuery).Tables;
                TempData["Rdlcsource"] = "ExecPayRollData,AddDeductionTotalInPayroll,ExecPayScale,Companyds";
                TempData["Rdlcpath"] = "~/Reports/AttendenceReports/ExecPayRollReport.rdlc";

                var tables = TempData["RdlcDataTables"] as DataTableCollection;
                  DataTable thirdTable = tables[2];
                  string fName = thirdTable.Rows[0]["FName"].ToString();
                  var Filelink = DocFilePrintDownload("Payscale-"+ fName);
                   return Json(Filelink, JsonRequestBehavior.AllowGet);

            } else
            {
                var result = dataService.GetDataResult(sqlQuery);
                if (result.errors.Any())
                    return Json(result.errors, JsonRequestBehavior.AllowGet);
                    return Json(result.result, JsonRequestBehavior.AllowGet);
            }
        
           
                   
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