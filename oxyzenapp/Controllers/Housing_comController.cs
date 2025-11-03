using grapevine.io.Models;
using Newtonsoft.Json;
using OxyzenHomes;
using OxyzenHomes.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;


namespace oxyzenapp.Controllers
{
    public class Housing_comController : ApiController
    {
        private ConnnectionMaster con = new ConnnectionMaster();
        private static string App_ID = "8";
        // GET api/<controller>
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<controller>/5
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<controller>
        public async Task<HttpResponseMessage> Post([FromBody] object data)
        {
            con.InsertUpdateCommand("insert into glivebooks.dbo.Housing_com_Webhook values('" + data + "',getdate())");
            
            string json = JsonConvert.SerializeObject(data);
            Housing_json Result = JsonConvert.DeserializeObject<Housing_json>(json);

            if (Result.ListingId != null)
            {
                string AppListingID = Result.ListingId.ToString();
                if (AppListingID == null)
                {
                    AppListingID = "";
                }
                string AssociatePhoneNo = string.Empty;
                string AssociateName = string.Empty;
                string AssociateFeedchannel = string.Empty;
                if (!string.IsNullOrEmpty(Result.Profile) && Result.Profile.Contains(","))
                {
                    var parts = Result.Profile.Split(',');
                    AssociateName = parts[0].Trim();
                    AssociatePhoneNo = parts[1].Trim();
                    AssociateFeedchannel = Get_feedchannel_phone(AssociatePhoneNo);
                }
                
                DataTable dtH = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.[OH_Get_Lead_App_Project] @Action='GetProject',@AppID='"+ App_ID + "',@AppAccountID='0',@AppListingID ='" + AppListingID + @"',
                                    @AppProjectID='',@AppProjectName='"+ Result.ProjectName + "',@AppProjectCity='',@AppProjectLocality='',@AssociateEmailID='',@AssociateFeedchannelID='"+ AssociateFeedchannel + @"',
                                    @AssociatePhoneNo='" + AssociatePhoneNo + "',@AssociateName='" + AssociateName + "'");
                for (int p = 0; p < dtH.Rows.Count; p++)
                {
                    string AppAccountID = dtH.Rows[0]["AppAccountID"].ToString();
                    string ProjectID = dtH.Rows[0]["Project_ID"].ToString();
                    string AppProjectID = dtH.Rows[0]["App_ProjectID"].ToString();
                    string AssociateFeedChannelID = dtH.Rows[0]["AssociateFeedChannelID"].ToString();
                    string EntityFeedChannelID = dtH.Rows[0]["EntityFeedChannelID"].ToString();
                    if (ProjectID != "0" && ProjectID != "")
                    {
                        DataTable dataTable = new DataTable("LeadsData");
                        dataTable.Columns.Add("ProjectID", typeof(string));
                        dataTable.Columns.Add("Leadformno", typeof(string));
                        dataTable.Columns.Add("LeadId", typeof(string));
                        dataTable.Columns.Add("fullname", typeof(string));
                        dataTable.Columns.Add("MobileCountryCode", typeof(string));
                        dataTable.Columns.Add("phoneno", typeof(string));
                        dataTable.Columns.Add("email", typeof(string));
                        dataTable.Columns.Add("City", typeof(string));
                        dataTable.Columns.Add("finalizetime", typeof(string));
                        dataTable.Columns.Add("createddate", typeof(string));
                        dataTable.Columns.Add("Message", typeof(string));
                        dataTable.Columns.Add("SourceType", typeof(string));
                        dataTable.Columns.Add("ThirdPartyAppID", typeof(string));
                        dataTable.Columns.Add("ThirdPartyProjectid", typeof(string));
                        dataTable.Columns.Add("Customeraddress", typeof(string));
                        dataTable.Columns.Add("Customerlocality", typeof(string));
                        dataTable.Columns.Add("ThirdPartyLeadAppID", typeof(string));
                        dataTable.Columns.Add("EntityFeedChannelID", typeof(string));
                        dataTable.Columns.Add("FacebookUserID", typeof(string));
                        dataTable.Columns.Add("AssociateFeedChannelID", typeof(string));
                        dataTable.Columns.Add("ADID", typeof(string));
                        dataTable.Columns.Add("MediaURL", typeof(string));

                        var ob = Result;
                        string Leads_FormNo = ob.ListingId;
                        string mobile = Result.Mobile;  // assuming Result.Mobile has the mobile number
                        string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                        string LeadID = mobile + "_" + timestamp;
                        string FirstName= ob.FirstName; 
                        string LastName= ob.LastName;
                        if (LastName == "NA") { LastName = ""; }
                        string full_name = FirstName + LastName;
                        string country_code = "";
                        string lead_phone = ob.Mobile;
                        string email = ob.Email;
                        string message = ob.Remark;
                        var MediaURL = "";
                        string Created_Date = Convert.ToDateTime(ob.CreatedDate).ToString("yyyy-MM-dd HH:mm:ss");

                        dataTable.Rows.Add(ProjectID, Leads_FormNo, LeadID, full_name, country_code, lead_phone, email, "", Created_Date, Created_Date, message, dtH.Rows[0]["SourceType"].ToString(), App_ID, AppProjectID, "", "", "", EntityFeedChannelID, "", AssociateFeedChannelID, "", MediaURL);
                        try
                        {
                            int ds = con.ExecuteLeads(dataTable);
                            con.InsertUpdateCommand("insert into glivebooks.dbo.Housing_com_Webhook values('Success" + LeadID + "',getdate())");

                            con.InsertUpdateCommand("exec oxyzen_homes.dbo.[crm_syncleads] @EntityFeedChannelID='" + EntityFeedChannelID + "',@ProjectID='" + ProjectID + @"',
                                    @MobileCountryCode='" + country_code + "',@Phone_Number='" + lead_phone + "',@AssociateFeedChannelID='" + AssociateFeedChannelID + "'");
                        }
                        catch (Exception ex)
                        {

                            con.InsertUpdateCommand("insert into glivebooks.dbo.Housing_com_Webhook values('Error: " + LeadID + "',getdate())");
                            con.InsertUpdateCommand("insert into glivebooks.dbo.Housing_com_Webhook values('Error: " + ex.Message + "',getdate())");
                        }
                    }
                    else
                    {
                        string x = "";
                    }

                }
                return new HttpResponseMessage(HttpStatusCode.OK);
            }
            else
            {
                con.InsertUpdateCommand("insert into glivebooks.dbo.MyOperatorWebhook values('Error',getdate())");
                return new HttpResponseMessage(HttpStatusCode.OK);
            }
        }

        public string Get_feedchannel_phone(string MobileNo)
        {
            string FeedChannelID = "";
            DataTable dt = con.GetRecordWithDataTable("select glivebooks.dbo.crm_feed_get_feedchannel_from_phone('" + MobileNo + "')");
            if (dt.Rows.Count > 0)
            {
                FeedChannelID = dt.Rows[0][0].ToString();
            }
            return FeedChannelID;
        }
        // PUT api/<controller>/5
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<controller>/5
        public void Delete(int id)
        {
        }

        public class Housing_json
        {
            public string Email { get; set; }
            public string Mobile { get; set; }
            public string Remark { get; set; }
            public string Source { get; set; }
            public string Profile { get; set; }
            public string LastName { get; set; }
            public string FirstName { get; set; }
            public string ListingId { get; set; }
            public string VisitDate { get; set; }
            public string CreatedDate { get; set; }
            public string ProjectName { get; set; }
        }
    }
}