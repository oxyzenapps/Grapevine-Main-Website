using OxyzenHomes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace oxyzenapp.Controllers
{
   
    public class CRMActivityController : Controller
    {
        private ConnnectionMaster con = new ConnnectionMaster();
        public ActionResult AddLeadManual(int WebsiteID, int Project_ID, string Salutation, string FirstName, string LastName, string Email, string Mobile, string tagtypedata, int SalesChannelID, int MediaTypeID)
        {

            return View();
        }
        [HttpGet]
        public async Task<ActionResult> re_checkrole(string applicantid)
        {
            var Message = "";

            DataTable dt = await con.GetRecord("exec re_checkrole @applicantid='" + applicantid + "'");
            if (dt.Rows.Count > 0)
            {
                Message = dt.Rows[0]["Count"].ToString();
            }

            return Json(Message, JsonRequestBehavior.AllowGet);
        }
    }
}
