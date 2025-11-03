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
using System.Net.Http.Headers;
using System.Text.RegularExpressions;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace oxyzenapp.Controllers
{
    public class ExotelCallTransferController : ApiController
    {
        private ConnnectionMaster con = new ConnnectionMaster();


        [HttpGet]
        public async Task<HttpResponseMessage> Get()
        {
            try
            {
                Dictionary<string, string> parameters = new Dictionary<string, string>();

                parameters = HttpContext.Current.Request.QueryString.Keys.Cast<string>().ToDictionary(k => k, v => HttpContext.Current.Request.QueryString[v]);
                string json = JsonConvert.SerializeObject(parameters);
                JsonObj result = JsonConvert.DeserializeObject<JsonObj>(json);
                //var rawBody = await Request.Content.ReadAsStringAsync();

                //// 2. If no body, fallback to query string
                //if (string.IsNullOrWhiteSpace(rawBody))
                //{
                //    rawBody = Request.RequestUri.Query.TrimStart('?'); // full query string without '?'
                //}
                //// 3. If still empty, store as empty string
                //if (string.IsNullOrEmpty(rawBody))
                //{
                //    rawBody = "Empty";
                //}

                //// 4. Escape single quotes for SQL safety
                //string safeRawBody = rawBody.Replace("'", "''");
                // 5. Build SQL query (single parameter)
                var type = "ExotelCallTransfer";
                string sql = $"INSERT INTO glivebooks.dbo.ExotelWebhookTestData VALUES('" + json + "', GETDATE(), 'ExotelCallTransfer')";
                // 6. Execute SQL
                con.InsertUpdateCommand(sql);
                //JsonObj result = JsonConvert.DeserializeObject<JsonObj>(safeRawBody);
                string phoneNumber = "";
                if (result != null)
                {
                    string AppListingID = result.CallTo ?? "";
                    string leadPhoneNo = result.From ?? "";
                    con.InsertUpdateCommand("insert into glivebooks.dbo.ExotelWebhookTestData values('" + AppListingID + "',getdate(),'" + type + "')");
                    con.InsertUpdateCommand("insert into glivebooks.dbo.ExotelWebhookTestData values('" + leadPhoneNo + "',getdate(),'" + type + "')");
                    DataTable dtH = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.[OH_Get_Lead_App_Project] @Action='Get Call Transfer Number',@AppID='10',@AppListingID ='" + AppListingID + "', @leadphoneNo ='" + leadPhoneNo + "'");
                    if (dtH.Rows.Count > 0)
                    {
                        phoneNumber = dtH.Rows[0][0].ToString();
                    }
                    con.InsertUpdateCommand("insert into glivebooks.dbo.ExotelWebhookTestData values('" + phoneNumber + "',getdate(),'" + type + "')");

                }
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(phoneNumber, Encoding.UTF8, "text/plain")
                };
            }
            catch (Exception ex)
            {
                // Optional: log exception
                return new HttpResponseMessage(HttpStatusCode.InternalServerError)
                { Content = new StringContent($"Error: {ex.Message}", Encoding.UTF8, "text/plain") };
            } 
        }
        public class JsonObj
        {
            public string CallTo { get; set; }
            public string From { get; set; }

            // Optional: add other fields if you want to deserialize more
            public string CallSid { get; set; }
            public string CallFrom { get; set; }
            public string CallStatus { get; set; }
            public string Direction { get; set; }
            public string Created { get; set; }
            public string DialCallDuration { get; set; }
            public string StartTime { get; set; }
            public string EndTime { get; set; }
            public string CallType { get; set; }
            public string DialWhomNumber { get; set; }
            public string flow_id { get; set; }
            public string tenant_id { get; set; }
            public string To { get; set; }
            public string CurrentTime { get; set; }
        }

        //public async Task<HttpResponseMessage> Get()
        //{
        //    // 1. Read raw body if present
        //    var rawBody = await Request.Content.ReadAsStringAsync();

        //    // 2. If no body, fallback to query string
        //    if (string.IsNullOrWhiteSpace(rawBody))
        //    {
        //        rawBody = Request.RequestUri.Query.TrimStart('?'); // full query string without '?'
        //    }

        //    // 3. If still empty, store as empty string
        //    if (string.IsNullOrEmpty(rawBody))
        //    {
        //        rawBody = "Empty";
        //    }

        //    // 4. Escape single quotes for SQL safety
        //    string safeRawBody = rawBody.Replace("'", "''");

        //    // 5. Build SQL query (single parameter)
        //    string sql = $"INSERT INTO glivebooks.dbo.ExotelWebhookTestData VALUES('{safeRawBody}', GETDATE(), 'ExotelCallTransfer')";

        //    // 6. Execute SQL
        //    con.InsertUpdateCommand(sql);

        //    // 7. Extract phone numbers (E.164 format: + followed by 6-15 digits)
        //    var matches = Regex.Matches(rawBody, @"\+[0-9]{6,15}");
        //    var phoneNumbers = matches.Cast<Match>().Select(m => m.Value).Distinct().ToList();

        //    // 8. Prepare response as comma-separated numbers
        //    var responseText = string.Join(",", phoneNumbers);

        //    // 9. Return plain text response
        //    return new HttpResponseMessage(HttpStatusCode.OK)
        //    {
        //        Content = new StringContent(responseText, Encoding.UTF8, "text/plain")
        //    };
        //}


        // PUT api/<controller>/5
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<controller>/5
        public void Delete(int id)
        {
        }
    }
}
public class PhoneRequest
{
    public List<string> PhoneNumbers { get; set; }
}