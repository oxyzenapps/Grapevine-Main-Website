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
    public class geoLevelsController : Controller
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


        public ActionResult addGeoLevel(string GeoLevelID = "0", string SCMSChannelID = "0", string GeoLevelName = "",string EntityFeedChannelID = "")
        {


            String Sqlquery = "exec dbo.[crm_insert_SCMS_Channels]" +
                "@Action='Insert Geo Levels'," +
                "@GeoLevelID='" + GeoLevelID + "'," +
                "@SCMSChannelID='" + SCMSChannelID + "'," +
                "@GeoLevelName='" + GeoLevelName + "'," +

                "@EntityFeedChannelID='" + EntityFeedChannelID + "'";
               return GetJsonData(Sqlquery);
        }
        public ActionResult getGeoLevelBelow(string GeoLevelID = "0", string SCMSChannelID = "0", string EntityFeedChannelID = "")
        {
            String Sqlquery = "exec dbo.[crm_insert_SCMS_Channels]" +
                  "@Action='Get Geo Level below'," +
                  "@GeoLevelID='" + GeoLevelID + "'," +
                  "@SCMSChannelID='" + SCMSChannelID + "'," +
                  "@EntityFeedChannelID='" + EntityFeedChannelID + "'";
            return GetJsonData(Sqlquery);
        }
        public ActionResult getGeoLevelTree(string GeoLevelID = "0", string SCMSChannelID = "0",  string EntityFeedChannelID = "")
        {
            String Sqlquery = "exec dbo.[crm_insert_SCMS_Channels]" +
                  "@Action='Get Geo Level tree'," +
                  "@GeoLevelID='" + GeoLevelID + "'," +
                  "@SCMSChannelID='" + SCMSChannelID + "'," +
                  "@EntityFeedChannelID='" + EntityFeedChannelID + "'";
            return GetJsonData(Sqlquery);
        }
       
       

         


    }
}
