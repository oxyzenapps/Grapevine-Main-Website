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
using oxyzenapp.Share.Services;

namespace oxyzenapp.Controllers.Attendance
{
    public class channelController : Controller
    {
        private CommonDataService dataService = new CommonDataService();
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
        private Dictionary<string, object> ConvertDataSetToDictionary(DataSet dataSet)
        {
            var result = new Dictionary<string, object>();

            int tableIndex = 1;
            foreach (DataTable table in dataSet.Tables)
            {
                var tableList = new List<Dictionary<string, object>>();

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
                    tableList.Add(dict);
                }

                // Add table data with a named key (e.g., "dataset1", "dataset2", ...)
                result[$"dataset{tableIndex}"] = tableList;
                tableIndex++;
            }

            return result;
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


        public ActionResult addUpdateChannel(int SCMSChannelID =0, string SCMSChannelName = "", string TargetStakeHolderTypeID = "", string ApplicationID="",string ApplicationSalesChannelID="0", string EntityFeedChannelID = "", string WorkSpaceID="",string SpaceID="")
        {

            String actionType = "Insert Channel";
            if (SCMSChannelID > 0) {
                actionType = "Update Channel";
            }
            String Sqlquery = "Declare @ReturnValue  int= 0;exec dbo.[crm_insert_SCMS_Channels]" +
                "@Action='"+ actionType+"'," +
                "@SCMSChannelID='" + SCMSChannelID + "'," +
                "@SCMSChannelName='" + SCMSChannelName + "'," +
                "@TargetStakeHolderTypeID='" + TargetStakeHolderTypeID + "'," +
                "@ApplicationID='" + ApplicationID + "'," +
                "@ApplicationSalesChannelID='" + ApplicationSalesChannelID + "'," +
                   "@WorkSpaceID='" + WorkSpaceID + "'," +
                  "@SpaceID='" + SpaceID + "'," +
                "@EntityFeedChannelID='" + EntityFeedChannelID + "',@ReturnValue=@ReturnValue output;select @ReturnValue as ReturnValue";
               return GetJsonData(Sqlquery);
        }
        public ActionResult getChannel( string SCMSChannelID = "0", string EntityFeedChannelID = "")
        {
            String sqlQuery = "exec dbo.[crm_insert_SCMS_Channels]" +
                  "@Action='Get Channel'," +
                   "@SCMSChannelID='" + SCMSChannelID + "'," +
                   "@EntityFeedChannelID='" + EntityFeedChannelID + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult delChannel(string SCMSChannelID = "0", string EntityFeedChannelID = "")
        {
            String Sqlquery = "exec dbo.[crm_insert_SCMS_Channels]" +
                  "@Action='Delete Channel'," +
                   "@SCMSChannelID='" + SCMSChannelID + "'," +
                   "@EntityFeedChannelID='" + EntityFeedChannelID + "'";
            return GetJsonData(Sqlquery);
        }
       

        public ActionResult getStakeHolderType(string StakeHolderTypeID = "0")
        {
            String Sqlquery = "exec dbo.[crm_insert_lead_StakeHolder_Type]" +
                  "@Action='get'," +
                
                  "@StakeHolderTypeID='" + StakeHolderTypeID + "'";
            return GetJsonData(Sqlquery);
        }


        public ActionResult addGeoLevel(string GeoLevelID = "0", string SCMSChannelID = "0", string GeoLevelName = "", string EntityFeedChannelID = "", string ReportingToGeoLevelID = "0")
        {


            String Sqlquery = "exec dbo.[crm_insert_SCMS_Channels]" +
                "@Action='Insert Geo Levels'," +
                "@GeoLevelID='" + GeoLevelID + "'," +
                "@SCMSChannelID='" + SCMSChannelID + "'," +
                "@GeoLevelName='" + GeoLevelName + "'," +
                "@ReportingToGeoLevelID='" + ReportingToGeoLevelID + "'," +

                "@EntityFeedChannelID='" + EntityFeedChannelID + "'";
            return GetJsonData(Sqlquery);
        }
        public ActionResult updateGeoLevel(string GeoLevelID = "0", string SCMSChannelID = "0", string GeoLevelName = "", string EntityFeedChannelID = "", string ReportingToGeoLevelID = "0")
        {


            String Sqlquery = "exec dbo.[crm_insert_SCMS_Channels]" +
                "@Action='Update Geo Level'," +
                "@GeoLevelID='" + GeoLevelID + "'," +
                "@SCMSChannelID='" + SCMSChannelID + "'," +
                "@GeoLevelName='" + GeoLevelName + "'," +
                "@ReportingToGeoLevelID='" + ReportingToGeoLevelID + "'," +

                "@EntityFeedChannelID='" + EntityFeedChannelID + "'";
            return GetJsonData(Sqlquery);
        }
        public ActionResult deleteGeoLevel(string GeoLevelID = "0", string SCMSChannelID = "0",  string EntityFeedChannelID = "")
        {


            String sqlQuery = "exec dbo.[crm_insert_SCMS_Channels]" +
                "@Action='Delete Geo Level'," +
                "@GeoLevelID='" + GeoLevelID + "'," +
                "@SCMSChannelID='" + SCMSChannelID + "'," +
                "@EntityFeedChannelID='" + EntityFeedChannelID + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
            
        }
        public ActionResult getGeoLevelBelow(string GeoLevelID = "0", string SCMSChannelID = "0", string EntityFeedChannelID = "")
        {
            string sqlQuery = "exec dbo.[crm_insert_SCMS_Channels]" +
                  "@Action='Get Geo Level below'," +
                  "@GeoLevelID='" + GeoLevelID + "'," +
                  "@SCMSChannelID='" + SCMSChannelID + "'," +
                  "@EntityFeedChannelID='" + EntityFeedChannelID + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
        }


        //Channel Path

     
        public ActionResult addChannelPath(int SCMSChannelID = 0, int ChannelPathID = 0, int ReportingToChannelPathID = 0, string ChannelPathName = "", string EntityFeedChannelID = "",int IsLastLevel = 0 )
        {

            String actionType = "Insert Channel Path";
            if (ChannelPathID > 0)
            {
                actionType = "Update Channel Path";
            }
            String Sqlquery = "Declare @ReturnValue  int= 0;exec dbo.[crm_insert_SCMS_Channels]" +
                "@Action='" + actionType + "'," +
                "@SCMSChannelID='" + SCMSChannelID + "'," +
                "@ChannelPathID='" + ChannelPathID + "'," +
                "@ChannelPathName='" + ChannelPathName + "'," +
                "@ReportingToChannelPathID='" + ReportingToChannelPathID + "'," +
                "@IsLastLevel='" + IsLastLevel + "'," +
                 "@EntityFeedChannelID='" + EntityFeedChannelID + "',@ReturnValue=@ReturnValue output;select @ReturnValue as ReturnValue";
            return GetJsonData(Sqlquery);
        }
        public ActionResult deleteChannelPath(int SCMSChannelID = 0, int ChannelPathID = 0,string EntityFeedChannelID = "")
        {

            String actionType = "Delete Channel Path";
            String Sqlquery = "exec dbo.[crm_insert_SCMS_Channels]" +
                "@Action='" + actionType + "'," +
                "@SCMSChannelID='" + SCMSChannelID + "'," +
                "@ChannelPathID='" + ChannelPathID + "'," +
                "@EntityFeedChannelID='" + EntityFeedChannelID + "'";
            return GetJsonData(Sqlquery);
        }
        public ActionResult getChannelPathBelow(int SCMSChannelID = 0, int ChannelPathID = 0,string EntityFeedChannelID = "")
        { 
            String Sqlquery = "exec dbo.[crm_insert_SCMS_Channels]" +
                "@Action='Get Channel Path below'," +
                "@SCMSChannelID='" + SCMSChannelID + "'," +
                "@ChannelPathID='" + ChannelPathID + "'," +
                "@EntityFeedChannelID='" + EntityFeedChannelID + "'";
            return GetJsonData(Sqlquery);
            
        }

        public ActionResult insertChannelPartner(int SCMSChannelID = 0, int ChannelPathID = 0, string EntityFeedChannelID = "", int CPEntityFeedChannelID=0,int CPEntityAddressID=0)
        {
            String Sqlquery = "exec dbo.[crm_insert_SCMS_Channels]" +
                "@Action='Insert Channel Partners'," +
                "@SCMSChannelID='" + SCMSChannelID + "'," +
                "@ChannelPathID='" + ChannelPathID + "'," +
                "@CPEntityFeedChannelID='" + CPEntityFeedChannelID + "'," +
                "@CPEntityAddressID='" + CPEntityAddressID + "'," +
                "@EntityFeedChannelID='" + EntityFeedChannelID + "'";
            return GetJsonData(Sqlquery);

        }
        public ActionResult getChannelPartner(int SCMSChannelID = 0, int ChannelPathID = 0, string EntityFeedChannelID = "", int CPEntityFeedChannelID = 0, int CPEntityAddressID = 0)
        {
            String Sqlquery = "exec dbo.[crm_insert_SCMS_Channels]" +
                "@Action='Get Channel Partners'," +
                "@SCMSChannelID='" + SCMSChannelID + "'," +
                "@ChannelPathID='" + ChannelPathID + "'," +
                "@CPEntityFeedChannelID='" + CPEntityFeedChannelID + "'," +
                "@CPEntityAddressID='" + CPEntityAddressID + "'," +
                "@EntityFeedChannelID='" + EntityFeedChannelID + "'";
            return GetJsonData(Sqlquery);
         }
        public ActionResult delChannelPartner(int SCMSChannelID = 0, int ChannelPathID = 0, string EntityFeedChannelID = "", int CPEntityFeedChannelID = 0, int CPEntityAddressID = 0)
        {
            String Sqlquery = "exec dbo.[crm_insert_SCMS_Channels]" +
                "@Action='Delete Channel Partners'," +
                "@SCMSChannelID='" + SCMSChannelID + "'," +
                "@ChannelPathID='" + ChannelPathID + "'," +
                "@CPEntityFeedChannelID='" + CPEntityFeedChannelID + "'," +
                "@CPEntityAddressID='" + CPEntityAddressID + "'," +
                "@EntityFeedChannelID='" + EntityFeedChannelID + "'";
            return GetJsonData(Sqlquery);
        }
        public ActionResult insertChannelRole(int SCMSChannelID = 0, int GeoLevelID = 0, string EntityFeedChannelID = "", int DesignationID = 0, int RoleID = 0,string MultipleResources="0")
        {
            String Sqlquery = "exec dbo.[crm_insert_SCMS_Channels]" +
                "@Action='Insert Channel Role'," +
                "@SCMSChannelID='" + SCMSChannelID + "'," +
                "@GeoLevelID='" + GeoLevelID + "'," +
                "@DesignationID='" + DesignationID + "'," +
                "@RoleID='" + RoleID + "'," +
                "@MultipleResources='" + MultipleResources + "'," +
                "@EntityFeedChannelID='" + EntityFeedChannelID + "'";
            return GetJsonData(Sqlquery);
        }

        public ActionResult getChannelRole(int SCMSChannelID = 0, int GeoLevelID = 0, string EntityFeedChannelID = "", int DesignationID = 0, int RoleID = 0)
        {
            String Sqlquery = "exec dbo.[crm_insert_SCMS_Channels]" +
                "@Action='Get Channel Role'," +
                "@SCMSChannelID='" + SCMSChannelID + "'," +
                "@GeoLevelID='" + GeoLevelID + "'," +
                "@DesignationID='" + DesignationID + "'," +
                "@RoleID='" + RoleID + "'," +
             
                "@EntityFeedChannelID='" + EntityFeedChannelID + "'";
            return GetJsonData(Sqlquery);
        }
        public ActionResult delChannelRole(int SCMSChannelID = 0, int GeoLevelID = 0, string EntityFeedChannelID = "", int DesignationID = 0, int RoleID = 0)
        {
            String Sqlquery = "exec dbo.[crm_insert_SCMS_Channels]" +
                "@Action='Delete Channel Role'," +
                "@SCMSChannelID='" + SCMSChannelID + "'," +
                "@GeoLevelID='" + GeoLevelID + "'," +
                "@DesignationID='" + DesignationID + "'," +
                "@RoleID='" + RoleID + "'," +

                "@EntityFeedChannelID='" + EntityFeedChannelID + "'";
            return GetJsonData(Sqlquery);
        }
        public ActionResult insertReimbursement(int SCMSChannelID = 0, int GeoLevelID = 0, string EntityFeedChannelID = "", int DesignationID = 0, int RoleID = 0,string ApplicableFrom="", string Currency="",string EligibleAmount="")
        {
            String Sqlquery = "exec dbo.[crm_insert_SCMS_Channels]" +
                "@Action='Insert Visit Reimbursement'," +
                "@SCMSChannelID='" + SCMSChannelID + "'," +
                "@GeoLevelID='" + GeoLevelID + "'," +
                "@DesignationID='" + DesignationID + "'," +
                "@RoleID='" + RoleID + "'," +
                "@ApplicableFrom='" + ApplicableFrom + "'," +
                "@Currency='" + Currency + "'," +
                "@EligibleAmount='" + EligibleAmount + "'," +
                "@EntityFeedChannelID='" + EntityFeedChannelID + "'";
            return GetJsonData(Sqlquery);
        }
        public ActionResult getReimbursement(int SCMSChannelID = 0, int GeoLevelID = 0, string EntityFeedChannelID = "", int DesignationID = 0, int RoleID = 0)
        {
            String Sqlquery = "exec dbo.[crm_insert_SCMS_Channels]" +
                "@Action='Get Visit Reimbursement'," +
                "@SCMSChannelID='" + SCMSChannelID + "'," +
                "@GeoLevelID='" + GeoLevelID + "'," +
                "@DesignationID='" + DesignationID + "'," +
                "@RoleID='" + RoleID + "'," +
               
                "@EntityFeedChannelID='" + EntityFeedChannelID + "'";
            return GetJsonData(Sqlquery);
        }
        public ActionResult delReimbursement(int SCMSChannelID = 0, int GeoLevelID = 0, string EntityFeedChannelID = "", int DesignationID = 0, int RoleID = 0,string ApplicableFrom="")
        {
            String Sqlquery = "exec dbo.[crm_insert_SCMS_Channels]" +
                "@Action='Delete Visit Reimbursement'," +
                "@SCMSChannelID='" + SCMSChannelID + "'," +
                "@GeoLevelID='" + GeoLevelID + "'," +
                "@DesignationID='" + DesignationID + "'," +
                "@RoleID='" + RoleID + "'," +
                "@ApplicableFrom='" + ApplicableFrom + "'," +

                "@EntityFeedChannelID='" + EntityFeedChannelID + "'";
            return GetJsonData(Sqlquery);
        }
        public ActionResult insertSaleCredit(int SCMSChannelID = 0, int GeoLevelID = 0, string EntityFeedChannelID = "",string SalesCredits = "", int DesignationID = 0, int RoleID = 0, string ApplicableFrom = "")
        {
            String Sqlquery = "exec dbo.[crm_insert_SCMS_Channels]" +
                "@Action='Insert Sales Credits'," +
                "@SCMSChannelID='" + SCMSChannelID + "'," +
                "@GeoLevelID='" + GeoLevelID + "'," +
                "@DesignationID='" + DesignationID + "'," +
                "@RoleID='" + RoleID + "'," +
                "@SalesCredits='" + SalesCredits + "'," +
                "@ApplicableFrom='" + ApplicableFrom + "'," +

                "@EntityFeedChannelID='" + EntityFeedChannelID + "'";
            return GetJsonData(Sqlquery);
        }
        public ActionResult DeleteSaleCredit(int SCMSChannelID = 0, int GeoLevelID = 0, string EntityFeedChannelID = "", string SalesCredits = "", int DesignationID = 0, int RoleID = 0, string ApplicableFrom = "")
        {
            String Sqlquery = "exec dbo.[crm_insert_SCMS_Channels]" +
                "@Action='Delete Sales Credits'," +
                "@SCMSChannelID='" + SCMSChannelID + "'," +
                "@GeoLevelID='" + GeoLevelID + "'," +
                "@DesignationID='" + DesignationID + "'," +
                "@RoleID='" + RoleID + "'," +
               // "@SalesCredits='" + SalesCredits + "'," +
                "@ApplicableFrom='" + ApplicableFrom + "'," +

                "@EntityFeedChannelID='" + EntityFeedChannelID + "'";
            return GetJsonData(Sqlquery);
        }
        public ActionResult GetSaleCredit(int SCMSChannelID = 0, int GeoLevelID = 0, string EntityFeedChannelID = "", string SalesCredits = "", int DesignationID = 0, int RoleID = 0, string ApplicableFrom = "")
        {
            String Sqlquery = "exec dbo.[crm_insert_SCMS_Channels]" +
                "@Action='Get Sales Credits'," +
                "@SCMSChannelID='" + SCMSChannelID + "'," +
                "@GeoLevelID='" + GeoLevelID + "'," +
                "@DesignationID='" + DesignationID + "'," +
                "@RoleID='" + RoleID + "'," +
                // "@SalesCredits='" + SalesCredits + "'," +
                "@ApplicableFrom='" + ApplicableFrom + "'," +

                "@EntityFeedChannelID='" + EntityFeedChannelID + "'";
            return GetJsonData(Sqlquery);
        }

        public ActionResult insertChannelExecutive(int SCMSChannelID = 0, int ChannelPathID = 0, string EntityFeedChannelID = "", string ExecutiveFeedChannelID = "", int DesignationID = 0,int SalesTeamID=0, int RoleID = 0, string ReportingToExecutiveFeedChannelID = "0", string AssignmentDate="")
        {
            String Sqlquery = "exec dbo.[crm_insert_SCMS_Channels]" +
                "@Action='Insert Channel Executives'," +
                "@SCMSChannelID='" + SCMSChannelID + "'," +
                "@ChannelPathID='" + ChannelPathID + "'," +
                "@DesignationID='" + DesignationID + "'," +
                "@SalesTeamID='" + SalesTeamID + "'," +
                "@RoleID='" + RoleID + "'," +
                "@ReportingToExecutiveFeedChannelID='" + ReportingToExecutiveFeedChannelID + "'," +
                "@EntityFeedChannelID='" + EntityFeedChannelID + "',"+
                "@AssignmentDate='" + AssignmentDate + "',"+
                "@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID + "'";
            return GetJsonData(Sqlquery);
        }
        public ActionResult deleteChannelExecutive(int SCMSChannelID = 0, int ChannelPathID = 0, string EntityFeedChannelID = "", string ExecutiveFeedChannelID = "", int DesignationID = 0, int SalesTeamID = 0, int RoleID = 0, string ReportingToExecutiveFeedChannelID = "0")
        {
            String Sqlquery = "exec dbo.[crm_insert_SCMS_Channels]" +
                "@Action='Delete Channel Executives'," +
                "@SCMSChannelID='" + SCMSChannelID + "'," +
                "@ChannelPathID='" + ChannelPathID + "'," +
                "@DesignationID='" + DesignationID + "'," +
                "@SalesTeamID='" + SalesTeamID + "'," +
                "@RoleID='" + RoleID + "'," +
                "@EntityFeedChannelID='" + EntityFeedChannelID + "'," +
                "@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID + "'";
            return GetJsonData(Sqlquery);
        }
        public ActionResult getChannelExecutive(int SCMSChannelID = 0, int ChannelPathID = 0, string EntityFeedChannelID = "", string ExecutiveFeedChannelID = "")
        {

            String sqlQuery = "exec dbo.[crm_insert_SCMS_Channels]" +
                "@Action='Get Channel Executives'," +
                "@SCMSChannelID='" + SCMSChannelID + "'," +
                "@ChannelPathID='" + ChannelPathID + "'," +
                
                "@EntityFeedChannelID='" + EntityFeedChannelID + "'," +
                "@ExecutiveFeedChannelID='" + ExecutiveFeedChannelID + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
          return Json(result.result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insertChannelSetting(int SCMSChannelID = 0, string SalesCreditStructureName = "", string ApplicableFrom = "", string EntityFeedChannelID = "")
        { 
            String Sqlquery = "Declare @ReturnValue  int= 0;exec dbo.[crm_insert_SCMS_Channels]" +
                "@Action='Insert Channel Settings'," +
                "@SCMSChannelID='" + SCMSChannelID + "'," +
                "@SalesCreditStructureName='" + SalesCreditStructureName + "'," +
                "@ApplicableFrom='" + ApplicableFrom + "'," +
                "@EntityFeedChannelID='" + EntityFeedChannelID + "',@ReturnValue=@ReturnValue output;select @ReturnValue as ReturnValue";
            return GetJsonData(Sqlquery);
        }
        public ActionResult deleteChannelSetting(int SCMSChannelID = 0, string SalesCreditStructureName = "", string EntityFeedChannelID = "", string ExecutiveFeedChannelID = "")
        {

            String sqlQuery = "exec dbo.[crm_insert_SCMS_Channels]" +
                "@Action='Delete Channel Settings'," +
                "@SCMSChannelID='" + SCMSChannelID + "'," +
                "@SalesCreditStructureName='" + SalesCreditStructureName + "'," +
                
                "@EntityFeedChannelID='" + EntityFeedChannelID + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult getChannelSetting(int SCMSChannelID = 0, string SalesCreditStructureName = "", string EntityFeedChannelID = "", string ExecutiveFeedChannelID = "")
        {

            String sqlQuery = "exec dbo.[crm_insert_SCMS_Channels]" +
                "@Action='Get Channel Settings'," +
                "@SCMSChannelID='" + SCMSChannelID + "'," +
                "@EntityFeedChannelID='" + EntityFeedChannelID + "'";
            var result = dataService.GetDataResult(sqlQuery);
            if (result.errors.Any())
                return Json(result.errors, JsonRequestBehavior.AllowGet);
            return Json(result.result, JsonRequestBehavior.AllowGet);
        }
    }
   
}
