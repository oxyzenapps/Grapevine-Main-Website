using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using oxyzenapp.Share.Services;
namespace oxyzenapp.Controllers.Attendance
{
    public class empDocController : Controller
    {
        private CommonDataService dataService = new CommonDataService();
      
       
    public ActionResult getEmpDoc(int CompanyFeedChannelID = 0, int ExecutiveFeedChannelID = 0, int DocumentID = 0, string DocumentDate = "")
    {

        String sqlQuery = "exec ode.dbo.[ode_insert_Company_executive_document_template] " +
             "@Action='Get Employee Document'," +
             "@CompanyFeedChannelID='" + CompanyFeedChannelID + "'," +
             "@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID + "'," +
             "@DocumentID='" + DocumentID + "'," +
             "@DocumentDate='" + dataService.FormatDate(DocumentDate) + "'";
        var result = dataService.GetDataResult(sqlQuery);
        if (result.errors.Any())
            return Json(result.errors, JsonRequestBehavior.AllowGet);

        return Json(result.result, JsonRequestBehavior.AllowGet);
        }
         
    public ActionResult releaseEmpDoc(int CompanyFeedChannelID = 0, int ExecutiveFeedChannelID = 0, int DocumentID = 0, string DocumentDate = "")
        {

            String sqlQuery = "exec ode.dbo.[ode_insert_Company_executive_document_template] " +
                 "@Action='Release Employee Document'," +
                 "@CompanyFeedChannelID='" + CompanyFeedChannelID + "'," +
                 "@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID + "'," +
                  "@DocumentID='" + DocumentID + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);

            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
    public ActionResult deleteEmpDoc(int CompanyFeedChannelID = 0, int ExecutiveFeedChannelID = 0, int DocumentID = 0, string DocumentDate = "")
    {

        String sqlQuery = "exec ode.dbo.[ode_insert_Company_executive_document_template] " +
             "@Action='Delete Employee Document'," +
             "@CompanyFeedChannelID='" + CompanyFeedChannelID + "'," +
             "@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID + "'," +
              "@DocumentID='" + DocumentID + "'";
        var result = dataService.GetDataResult(sqlQuery);
        if (result.errors.Any())
            return Json(result.errors, JsonRequestBehavior.AllowGet);

        return Json(result.result, JsonRequestBehavior.AllowGet);
    }



}
}