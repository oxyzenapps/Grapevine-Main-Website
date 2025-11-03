using grapevine.io.Models;
using Newtonsoft.Json;
using OxyzenHomes;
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
    public class MyOperatorController : ApiController
    {
        private ConnnectionMaster con = new ConnnectionMaster();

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
        [HttpPost]
        // POST api/<controller>
        public async Task<HttpResponseMessage> Post([FromBody] object data)
        {
            //string json = null;
            //json = HttpContext.Request.Form["json"];
            //con.InsertUpdateCommand("insert into glivebooks.dbo.MyOperatorWebhook values('Insert',getdate())");

            //string json = JsonConvert.SerializeObject(data);
            con.InsertUpdateCommand("insert into glivebooks.dbo.MyOperatorWebhook values('" + data + "',getdate())");

            string json = JsonConvert.SerializeObject(data);
            JsonObj Result = JsonConvert.DeserializeObject<JsonObj>(json);

            //con.InsertUpdateCommand("insert into glivebooks.dbo.MyOperatorWebhook values('Insert2',getdate())");
            //con.InsertUpdateCommand("insert into glivebooks.dbo.MyOperatorWebhook values('" + Result._di + "',getdate())");

            if (Result._di != null)
            {
                string AppListingID = Result._di.ToString();
                if (AppListingID == null)
                {
                    AppListingID = "";
                }
                DataTable dtH = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.[OH_Get_Lead_App_Project] @Action='GetProject',@AppID='9',@AppAccountID='0',@AppListingID ='" + AppListingID + @"',
                                    @AppProjectID='',@AppProjectName='',@AppProjectCity='',@AppProjectLocality='',@AssociateEmailID=''");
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
                        string Leads_FormNo = ob._di;
                        string LeadID = ob._ai + ":" + ob._st;
                        string full_name = "Change Name";
                        string country_code = ob._cy;
                        string lead_phone = ob._cl;
                        string email = ob._cr + "@grapevine.work";
                        //string message = "department_id:" + ob.department_id + ",department_name:" + ob.department_name + ",state:" + ob.state;
                        string message = "";
                        var MediaURL = ob._fu;
                        var Created_Date2 = Epoch2UTCNow(ob._st);
                        //var Created_Date = "2022-10-28 00:38:48.877";
                        string Created_Date = Created_Date2.ToString("yyyy-MM-dd HH:mm:ss");
                        var st = Leads_FormNo + "," + LeadID + "," + full_name + "," + country_code + "," + lead_phone + "," + email + "," + MediaURL + "," + Created_Date;
                        var App_ID = "9";
                        //con.InsertUpdateCommand("insert into glivebooks.dbo.MyOperatorWebhook values('" + MediaURL + "',getdate())");

                        dataTable.Rows.Add(ProjectID, Leads_FormNo, LeadID, full_name, country_code, lead_phone, email, "", Created_Date, Created_Date, message, dtH.Rows[0]["SourceType"].ToString(), App_ID, AppProjectID, "", "", "", EntityFeedChannelID, "", AssociateFeedChannelID, "", MediaURL);
                        try
                        {
                            int ds = con.ExecuteLeads(dataTable);

                            con.InsertUpdateCommand("exec oxyzen_homes.dbo.[crm_syncleads] @EntityFeedChannelID='"+ EntityFeedChannelID + "',@ProjectID='"+ ProjectID + @"',
                                    @MobileCountryCode='"+ country_code + "',@Phone_Number='"+ lead_phone + "',@AssociateFeedChannelID='" + AssociateFeedChannelID + "' ");
                            //con.InsertUpdateCommand("insert into glivebooks.dbo.MyOperatorWebhook values('" + st + "',getdate())");
                        }
                        catch (Exception ex)
                        {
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


        private static DateTime Epoch2UTCNow(int epoch)
        {
            return new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds(epoch);
        }
        // PUT api/<controller>/5
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<controller>/5
        public void Delete(int id)
        {

        }
        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
        public class Ld
        {
            public bool _an { get; set; }
            public string _rst { get; set; }
            public string _ds { get; set; }
            public string _did { get; set; }
            public List<Rr> _rr { get; set; }
            public List<object> _tt { get; set; }
            public string _su { get; set; }
            public int _st { get; set; }
            public int _et { get; set; }
            public string _dr { get; set; }
            public string _ac { get; set; }
        }

        public class Pm
        {
            public string ky { get; set; }
            public string vl { get; set; }
        }

        public class JsonObj
        {
            public string _ai { get; set; }
            public string _so { get; set; }
            public string _ci { get; set; }
            public string _cr { get; set; }
            public string _cm { get; set; }
            public string _cl { get; set; }
            public string _cy { get; set; }
            public string _se { get; set; }
            public int _ts { get; set; }
            public int _st { get; set; }
            public long _ms { get; set; }
            public int _ss { get; set; }
            public int _et { get; set; }
            public string _dr { get; set; }
            public double _drm { get; set; }
            public int _ty { get; set; }
            public int _ev { get; set; }
            public string _fn { get; set; }
            public string _fu { get; set; }
            public string _ns { get; set; }
            public int _su { get; set; }
            public string _dn { get; set; }
            public string _di { get; set; }
            public List<Pm> _pm { get; set; }
            public List<object> _cn { get; set; }
            public List<Ld> _ld { get; set; }
            public int _an { get; set; }
            public List<U> _us { get; set; }
            public List<object> _tc { get; set; }
            public string _ri { get; set; }
            public string _ji { get; set; }
            public string _ivid { get; set; }
            public string _cri { get; set; }
        }

        public class Rr
        {
            public string _id { get; set; }
            public string _na { get; set; }
            public object _em { get; set; }
            public string _ex { get; set; }
            public string _ct { get; set; }
            public string _nr { get; set; }
        }

        public class U
        {
            public string ky { get; set; }
            public string vl { get; set; }
        }


    }
}