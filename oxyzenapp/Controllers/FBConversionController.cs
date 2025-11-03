using System;
using System.Net.Http;
using System.Web.Mvc;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Text;
using System.Security.Cryptography;
using Facebook;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using OxyzenHomes;
using System.Data;
using System.Data.SqlClient;

namespace oxyzenapp.Controllers
{
  public class FBConversionController : Controller
     {
        private ConnnectionMaster con = new ConnnectionMaster();
        //        string abc = new
        //        {
        //            "event_name": "my lead stage",
        //"event_time": 1617693833,
        //"user_data": {
        //            "lead_id": 1234567890123456
        //},
        //"action_source": "system_generated",
        //"custom_data": {
        //            "lead_event_source": "Salesforce",
        //    "event_source": "crm"
        //}
        //    };
        public static String GetTimestamp(DateTime value)
        {
            return value.ToString("yyyyMMddHHmmss");
        }
        public class FBData
        {
            public string event_id { get; set; }
            public string event_name { get; set; }
            public long event_time { get; set; }
            public FBUserData user_data { get; set; }
            public string action_source { get; set; }
            public FBCustomData custom_data { get; set; }
        }
        public class FBUserData
        {
            public string lead_id { get; set; }
            public string fn { get; set; }
            public string ph { get; set; }
            public string em { get; set; }

        }
        public class FBCustomData
        {
            public string lead_event_source { get; set; }
            public string event_source { get; set; }
        }
        public ActionResult UpdateStage(string event_name, string event_source, string lead_id,string name,string mobile,string email,string event_id,string ConversionAPIAccessToken,string PixelID)
        {
            var facebookpost = "";
            string data = "";
            try
            {
                string access_token = "";
                string pixel_id = "";
                DataTable dt = con.GetRecordWithDataTable("exec ode.dbo.[ode_get_websites]  @website_id =9");
                if (!String.IsNullOrEmpty(ConversionAPIAccessToken))
                {
                    access_token= ConversionAPIAccessToken;
                }
                if (!String.IsNullOrEmpty(PixelID))
                {
                    pixel_id = PixelID;
                }
                if (dt.Rows.Count > 0)
                {
                    if (String.IsNullOrEmpty(pixel_id))
                    {
                        pixel_id = dt.Rows[0]["FBPixelID"].ToString();
                    }
                    if (String.IsNullOrEmpty(access_token))
                    {
                        access_token = dt.Rows[0]["FBConversionAPIToken"].ToString();
                    }
                    
                    
                }
                String timeStamp = GetTimestamp(new DateTime());
                long timestamp = new DateTimeOffset(DateTime.UtcNow).ToUnixTimeSeconds();
                FBData fbData = new FBData();
               
                fbData.event_name = event_name;
                fbData.event_time = timestamp;
                fbData.event_id = event_id;

                var fn = GenerateSHA256(name);
                var em = GenerateSHA256(email);
                var ph = GenerateSHA256(mobile);

                FBUserData fbUserData = new FBUserData();
                if(lead_id != "")
                {
                    fbData.action_source = "system_generated";
                    fbUserData.lead_id = lead_id;
                    fbUserData.fn = "";
                    fbUserData.em = "";
                    fbUserData.ph = "";
                }
                else
                {
                    fbData.action_source = "external";
                    fbUserData.fn = fn;
                    fbUserData.em = em;
                    fbUserData.ph = ph;
                    fbUserData.lead_id = "";
                }
                
               

                FBCustomData fbCustomData = new FBCustomData();
                fbCustomData.lead_event_source = "Grapevine-CRM";
                fbCustomData.event_source = event_source;

                fbData.user_data = fbUserData;
                fbData.custom_data = fbCustomData;

                List<FBData> _ListData = new List<FBData>();
                _ListData.Add(fbData);

                JavaScriptSerializer jss = new JavaScriptSerializer();

                data = jss.Serialize(_ListData);

                FacebookClient fbclient = new FacebookClient();
                //fbclient.AccessToken = "EAAJJVJdCJa8BAMrgFc522sKKZAZAuNeoqqCQaAj2V1LYdyISSOrqRIEGZCEIirfBZASwRJ1yE3rXfoTlDq94DZAAmECmevDyduTeByKv1tgnF6lHKlfoklwxTofwnVTVbCWVvMkZA83EZBWbRZCnEn6rHZCJPww1R19UiacZCAFwZAaAudF9sXVsDd8";
                fbclient.AccessToken = access_token;
                var args = new Dictionary<string, object>();
                //args["data"] = "[\n  {\n    \"event_name\": \"" + event_name + "\",\n    \"event_time\": " + timeStamp + ",\n    \"user_data\": {\n      \"lead_id\": \"" + lead_id + "\"\n    },\n    \"action_source\": \"system_generated\",\n    \"custom_data\": {\n      \"lead_event_source\": \"Grapevine-CRM\",\n      \"event_source\": \"" + event_source + "\"\n    }\n  }\n]";
                args["data"] = data;
                //var facebookpost = fbclient.Post("/me/feed", args);

                //fbclient.Version = "v14.0";
                fbclient.Version = "v23.0";
                facebookpost = fbclient.Post("/"+pixel_id+"/events", args).ToString();
                //facebookpost = fbclient.Post("/744678690234813/events", args).ToString();

            }
            catch (Exception ex)
            {
                facebookpost = ex.Message +":"+ data;
                Console.WriteLine(ex.StackTrace);
            }
            return Json(facebookpost, JsonRequestBehavior.AllowGet);
        }
        public static string GenerateSHA256(string input)
        {
            var bytes = Encoding.Unicode.GetBytes(input);
            using (var hashEngine = SHA256.Create())
            {
                var hashedBytes = hashEngine.ComputeHash(bytes, 0, bytes.Length);
                var sb = new StringBuilder();
                foreach (var b in hashedBytes)
                {
                    var hex = b.ToString("x2");
                    sb.Append(hex);
                }
                return sb.ToString();
            }
        }
        //public async Task<ActionResult> UpdateStage(string event_name, string event_source, string lead_id)
        //{

        //    FacebookClient fb = new FacebookClient();
        //    fb.AccessToken = "EAAJJVJdCJa8BAMrgFc522sKKZAZAuNeoqqCQaAj2V1LYdyISSOrqRIEGZCEIirfBZASwRJ1yE3rXfoTlDq94DZAAmECmevDyduTeByKv1tgnF6lHKlfoklwxTofwnVTVbCWVvMkZA83EZBWbRZCnEn6rHZCJPww1R19UiacZCAFwZAaAudF9sXVsDd8";
        //    fb.AppId = "643577617196463";
        //    var data = "[\n  {\n    \"event_name\": \"contacted\",\n    \"event_time\": 1659552352,\n    \"user_data\": {\n      \"lead_id\": 1972090813178736\n    },\n    \"action_source\": \"system_generated\",\n    \"custom_data\": {\n      \"lead_event_source\": \"Grapevine-CRM\",\n      \"event_source\": \"crm\"\n    }\n  }\n]";
        //    fb.Post("/744678690234813/events",  data );
        //    HttpClient httpClient = new HttpClient();
        //    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "EAAJJVJdCJa8BAGFGPjtJXI4e2eOlySvK8UTvdhIrFTodKu1eUw5XOt7VsduV5HmBwDZAyzt346Ow7BVzk5QOBQAjncPCmkTdFX2oSY7H98OEnZC5w2xUYYtZCwLjQgcw8ncFcAsWdxHmSWEuMZAZBiHuuj0We0Hj44lrdVGPjuh5TnxDwnZChC");

        //    Int64 unitTimeStamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        //    var fbData = new
        //    {
        //                    event_name = event_name,
        //                    event_time = unitTimeStamp,
        //                    action_source = "System Generated",
        //                    user_data = new
        //                        {
        //                            lead_id = lead_id,
        //                        },
        //                    custom_data = new
        //                        {
        //                            lead_event_source = "Grapevine-CRM",
        //                            event_source = event_source,
        //                        }

        //    };

        //    //string GenerateSHA256 = GenerateSHA256(fbData);

        //    var postResponse = await httpClient.PostAsJsonAsync("https://graph.facebook.com/v14.0/744678690234813/events", fbData);

        //    postResponse.EnsureSuccessStatusCode();
        //    return Json("", JsonRequestBehavior.AllowGet);
        //}
       
        public async Task<ActionResult> GetmyOperator()
        {
            HttpClient client = new HttpClient();
            string token = "e0992e05718ff15b5cec085bc874e5a9";
            Int32 from = (int)DateTime.UtcNow.Subtract(new DateTime(2021, 01, 01)).TotalSeconds;
            Int32 to = (int)DateTime.UtcNow.Subtract(new DateTime(2022, 08, 29)).TotalSeconds;
            
            string log_from = "1";
            string page_size = "10000";
            var fbData = new
            {
                token = token,
                from = from,
                to = to,
                log_from = log_from,
                page_size = page_size

            };

            //string GenerateSHA256 = GenerateSHA256(fbData);

            var postResponse = await client.PostAsJsonAsync("https://developers.myoperator.co/search", fbData);

            postResponse.EnsureSuccessStatusCode();
            
            return Json(postResponse.Content, JsonRequestBehavior.AllowGet);
        }
    }
}