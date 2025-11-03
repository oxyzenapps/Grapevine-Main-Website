using grapevine.io;
using Newtonsoft.Json;
using oxyzenapp.Helpers;
using OxyzenHomes.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace oxyzenapp.Controllers.Attendance
{
    public class payrollEnteredValuesController : Controller
    {

        private ConnnectionMaster con = new ConnnectionMaster();

        public class UI_ACTION_RESULT
        {
            // A list to hold any structured data (not just strings)
            public List<object> result { get; set; }

            // A list to hold error messages
            public List<string> errors { get; set; }

            public UI_ACTION_RESULT()
            {
                result = new List<object>();
              //  errors = new List<string>();
            }
        }
        private List<Dictionary<string, object>> ConvertDataSetToDictionary(DataSet dataSet)
        {
            var list = new List<Dictionary<string, object>>();

            foreach (DataTable table in dataSet.Tables)
            {
                foreach (DataRow row in table.Rows)
                {
                    var dict = new Dictionary<string, object>();
                    foreach (DataColumn column in table.Columns)
                    {
                        var value = row[column];
                       
                        if (value is DateTime dateTimeValue)
                        {
                            dict[column.ColumnName.ToLower()] = dateTimeValue.ToString("o"); // ISO 8601 format
                        }
                        else
                        {
                            dict[column.ColumnName.ToLower()] = value;
                        }
                    }
                    list.Add(dict);
                }
            }

            return list;
        }


        public JsonResult GetJsonData(string sqlQuery)
        {
            var data = new UI_ACTION_RESULT();
            if (!string.IsNullOrWhiteSpace(sqlQuery))
            {
                try
                {  
                    DataSet dataSet = con.GetRecordWithDataset(sqlQuery);
                    var tableData = ConvertDataSetToDictionary(dataSet);
                    data.result.Add(tableData);
                    return Json(data.result, JsonRequestBehavior.AllowGet);
                }
                catch (Exception ex)
                {   
                    data.result.Add($"An error occurred: {ex.Message}");
                    return Json(data.result, JsonRequestBehavior.AllowGet);
                }
            }
   
            data.result.Add("Invalid SQL query provided.");
            return Json(data.result, JsonRequestBehavior.AllowGet);
        }


        public ActionResult savePayrollEnteredValue(string data)
        {
            dynamic dataObj = JsonConvert.DeserializeObject(data);

            String Sqlquery = "exec ode.dbo.[ode_insert_Company_executive_Payroll_Entered_values]" +
                "@Action='Insert'," +
                "@CompanyFeedChannelID='" + dataObj.CompanyFeedChannelID + "'," +
                "@ExecutiveFeedChannelID='" + dataObj.ExecutiveFeedChannelID + "'," +
                "@LoginFeedChannelID='" + dataObj.LoginFeedChannelID + "'," +
                "@PayComponentID='" + dataObj.PayComponentID + "'," +
                "@GroupID='" + dataObj.GroupID + "'," +
                "@YearMonth='" + dataObj.YearMonth + "'," +
                "@Currency='" + dataObj.Currency + "'," +
                "@GroupValue='" + dataObj.GroupValue + "'," +
                "@Value='" + dataObj.Value + "'";

            return GetJsonData(Sqlquery);
        }

        public ActionResult getPayrollEnteredValue(string CompanyFeedChannelID = "0", string ExecutiveFeedChannelID = "", string LoginFeedChannelID = "", string PayComponentID = "", string GroupID = "", string YearMonth = "")
        {
            

            String Sqlquery = "exec ode.dbo.[ode_insert_Company_executive_Payroll_Entered_values]" +
                "@Action='Get'," +
                "@CompanyFeedChannelID='" + CompanyFeedChannelID + "'," +
                "@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID + "'," +
                "@LoginFeedChannelID='" + LoginFeedChannelID + "'," +
                "@PayComponentID='" + PayComponentID + "'," +
                "@GroupID='" + GroupID + "'," +
                "@YearMonth='" + YearMonth + "'";
            return GetJsonData(Sqlquery);
        }
        public ActionResult deletePayrollEnteredValue(string CompanyFeedChannelID = "0", string ExecutiveFeedChannelID = "", string LoginFeedChannelID = "", string PayComponentID = "", string GroupID = "", string YearMonth = "")
        {


            String Sqlquery = "exec ode.dbo.[ode_insert_Company_executive_Payroll_Entered_values]" +
                "@Action='Delete'," +
                "@CompanyFeedChannelID='" + CompanyFeedChannelID + "'," +
                "@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID + "'," +
                "@LoginFeedChannelID='" + LoginFeedChannelID + "'," +
                "@PayComponentID='" + PayComponentID + "'," +
                "@GroupID='" + GroupID + "'," +
                "@YearMonth='" + YearMonth + "'";
            return GetJsonData(Sqlquery);
        }

        // Dropdowns

        public ActionResult getPayrollGroupList(string CompanyFeedChannelID = "0", int GroupID = 0)
        {

            String Sqlquery = "exec ode.dbo.[ode_insert_Company_paycomponent_group]" +
                "@Action='Get'," +
                "@CompanyFeedChannelID='" + CompanyFeedChannelID + "'," +
                 "@GroupID='" + GroupID + "'";

            return GetJsonData(Sqlquery);
        }
        public ActionResult getPayrollComponentList(string CompanyFeedChannelID = "0", int GroupID = 0, int PayComponentID = 0)
        {

            String Sqlquery = "exec ode.dbo.[ode_insert_Company_paycomponent_group_details]" +
                "@Action='Get'," +
                "@CompanyFeedChannelID='" + CompanyFeedChannelID + "'," +
                "@PayComponentID='" + PayComponentID + "'," +
                "@GroupID='" + GroupID + "'";

            return GetJsonData(Sqlquery);
        }


    }
}
