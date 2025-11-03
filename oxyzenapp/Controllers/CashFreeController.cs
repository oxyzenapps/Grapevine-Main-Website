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
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace oxyzenapp.Controllers
{
    public class CashFreeController : ApiController
    {
        private ConnnectionMaster con = new ConnnectionMaster();
        // GET api/<controller>
        [HttpGet]
        public HttpResponseMessage Get()
        {
            
            //con.InsertUpdateCommand("insert into glivebooks.dbo.ExotelWebhookTestData values('InsertExotelGet',getdate())");
            Dictionary<string, string> parameters = new Dictionary<string, string>();

            parameters = HttpContext.Current.Request.QueryString.Keys.Cast<string>().ToDictionary(k => k, v => HttpContext.Current.Request.QueryString[v]);
            string json = JsonConvert.SerializeObject(parameters);
            JsonObj Result = JsonConvert.DeserializeObject<JsonObj>(json);

            con.InsertUpdateCommand("insert into glivebooks.dbo.ExotelWebhookTestData values('" + json + "',getdate())");
            return null;
           
        }
        private static DateTime Epoch2UTCNow(int epoch)
        {
            return new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds(epoch);
        }
        public class JsonObj
        {
            public string CallSid { get; set; }
            public string CallFrom { get; set; }
            public string CallTo { get; set; }
            public string Direction { get; set; }
            public string ForwardedFrom { get; set; }
            public string Created { get; set; }
            public string DialCallDuration { get; set; }
            public string StartTime { get; set; }
            public string EndTime { get; set; }
            public string DialCallStatus { get; set; }
            public string CallType { get; set; }
            public string DialWhomNumber { get; set; }
            public string ProcessStatus { get; set; }
            public string flow_id { get; set; }
            public string tenant_id { get; set; }
            public string From { get; set; }
            public string To { get; set; }
            public string CurrentTime { get; set; }
            public string OutgoingPhoneNumber { get; set; }

            [JsonProperty("Legs[0][Number]")]
            public string Legs0Number { get; set; }

            [JsonProperty("Legs[0][Type]")]
            public string Legs0Type { get; set; }

            [JsonProperty("Legs[0][OnCallDuration]")]
            public string Legs0OnCallDuration { get; set; }

            [JsonProperty("Legs[0][CallerId]")]
            public string Legs0CallerId { get; set; }

            [JsonProperty("Legs[0][CauseCode]")]
            public string Legs0CauseCode { get; set; }

            [JsonProperty("Legs[0][Cause]")]
            public string Legs0Cause { get; set; }
        }


        [HttpPost]
        // POST api/<controller>
        public async Task<HttpResponseMessage> Post([FromBody] object data)
        {
            //string json = null;
            //json = HttpContext.Request.Form["json"];
            con.InsertUpdateCommand("insert into glivebooks.dbo.ExotelWebhookTestData values('InsertExotel',getdate())");

            //string json = JsonConvert.SerializeObject(data);
            con.InsertUpdateCommand("insert into glivebooks.dbo.ExotelWebhookTestData values('" + data + "',getdate())");

            string json = JsonConvert.SerializeObject(data);
            
            return new HttpResponseMessage(HttpStatusCode.OK);

        }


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