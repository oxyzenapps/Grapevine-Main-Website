
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.EnterpriseServices.Internal;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Text;

using System.Web.Mvc;
using iTextSharp.text;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using oxyzenapp.Models;
using OxyzenHomes;
using OxyzenHomes.Framework;
using OxyzenHomes.Models;
using PRO_APPS.Helpers;

namespace oxyzenapp.Controllers
{
    public class GrapevineAPIController : Controller
    {
        private ConnnectionMaster con = new ConnnectionMaster();
        private workplaceController wp = new workplaceController();
        private OxyzenCRMController crm = new OxyzenCRMController();

        [HttpPost]
        public JsonResult GetUserDetails(string FeedChannelID)
        {
            var authHeader = Request.Headers["Authorization"];
            var token = ExtractBearerToken(authHeader);

            if (string.IsNullOrEmpty(token) || !ValidateJwt(token))
            {
                Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                return Json(new { success = false, message = "Invalid or missing token." }, JsonRequestBehavior.AllowGet);
            }

            var data = wp.get_LoginUser_detail(FeedChannelID);

            Response.StatusCode = (int)HttpStatusCode.OK;
            return Json(new { success = true, data }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult GetCompanyDetails(string CompanyFeedChannelID,string FeedChannelID,string EmployeeOnly,string Filtername)
        {
            var authHeader = Request.Headers["Authorization"];
            var token = ExtractBearerToken(authHeader);

            if (string.IsNullOrEmpty(token) || !ValidateJwt(token))
            {
                Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                return Json(new { success = false, message = "Invalid or missing token." }, JsonRequestBehavior.AllowGet);
            }

            DataTable dt = con.GetRecordWithDataTable("exec ode.dbo.ode_get_company_details @LoginFeedChannelID='" + FeedChannelID + @"',
                                        @FeedChannelID='" + CompanyFeedChannelID + "',@OnlyOneAddress=1,@EmployeeOnly='" + EmployeeOnly + @"',
                                        @Filtername ='" + Filtername + "'");
            var data = JsonHelper.ConvertDataTableToJsonString(dt);

            Response.StatusCode = (int)HttpStatusCode.OK;
            return Json(new { success = true, data }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult GetProjectDetails(string ProjectName,string DeveloperFeedChannelID,string ProjectID)
        {
            var authHeader = Request.Headers["Authorization"];
            var token = ExtractBearerToken(authHeader);

            if (string.IsNullOrEmpty(token) || !ValidateJwt(token))
            {
                Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                return Json(new { success = false, message = "Invalid or missing token." }, JsonRequestBehavior.AllowGet);
            }

            DataTable dt = con.GetRecordWithDataTable("exec oxyzen_homes.dbo.OH_get_projects @ProjectName='" + ProjectName + @"',
                                        @DeveloperFeedChannelID ='" + DeveloperFeedChannelID + "',@ProjectID='" + ProjectID + "'");
            var data = JsonHelper.ConvertDataTableToJsonString(dt);

            Response.StatusCode = (int)HttpStatusCode.OK;
            return Json(new { success = true, data }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult GetCompanyExecutive(string CompanyFeedChannelID,string FeedChannelID)
        {
            var authHeader = Request.Headers["Authorization"];
            var token = ExtractBearerToken(authHeader);

            if (string.IsNullOrEmpty(token) || !ValidateJwt(token))
            {
                Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                return Json(new { success = false, message = "Invalid or missing token." }, JsonRequestBehavior.AllowGet);
            }

            DataTable dt = con.GetRecordWithDataTable("exec ode.dbo.ode_Get_CompanyExecutives @EntityFeedChannelID='"+ CompanyFeedChannelID + "',@FeedChannelID='" + FeedChannelID + "'");
            var data = JsonHelper.ConvertDataTableToJsonString(dt);

            Response.StatusCode = (int)HttpStatusCode.OK;
            return Json(new { success = true, data }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult get_LoginUser_detail(string FeedChannelID)
        {
            var authHeader = Request.Headers["Authorization"];
            var token = ExtractBearerToken(authHeader);

            if (string.IsNullOrEmpty(token) || !ValidateJwt(token))
            {
                Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                return Json(new { success = false, message = "Invalid or missing token." }, JsonRequestBehavior.AllowGet);
            }

            DataTable dt = con.GetRecordWithDataTable("select * from  glivebooks.dbo.[crm_feed_Get_FeedChannel_Details] (" + FeedChannelID + ")");
            var data = JsonHelper.ConvertDataTableToJsonString(dt);

            Response.StatusCode = (int)HttpStatusCode.OK;
            return Json(new { success = true, data }, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult crm_feed_get_feedchannel_from_phone(string MobileNo)
        {
            var authHeader = Request.Headers["Authorization"];
            var token = ExtractBearerToken(authHeader);

            if (string.IsNullOrEmpty(token) || !ValidateJwt(token))
            {
                Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                return Json(new { success = false, message = "Invalid or missing token." }, JsonRequestBehavior.AllowGet);
            }

            DataTable dt = con.GetRecordWithDataTable("select glivebooks.dbo.crm_feed_get_feedchannel_from_phone('" + MobileNo + "') as FeedChannelID");
            var data = JsonHelper.ConvertDataTableToJsonString(dt);

            Response.StatusCode = (int)HttpStatusCode.OK;
            return Json(new { success = true, data }, JsonRequestBehavior.AllowGet);
            
        }

        [HttpPost]
        public JsonResult ode_insert_get_application_user_keys(string ApplicationID, string FeedChannelID, string AuthKey, string Token, string Status, string IsValid)
        {
            var authHeader = Request.Headers["Authorization"];
            var token = ExtractBearerToken(authHeader);

            if (string.IsNullOrEmpty(token) || !ValidateJwt(token))
            {
                Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                return Json(new { success = false, message = "Invalid or missing token." }, JsonRequestBehavior.AllowGet);
            }

            DataTable dt = con.GetRecordWithDataTable("exec ode.dbo.ode_insert_get_application_user_keys @applicationID ='" + ApplicationID + @"',
                                @FeedchannelID ='" + FeedChannelID + @"',@authkey ='" + AuthKey + "',@Token='" + Token + "',@Status='" + Status + @"',
                                @IsValid='" + IsValid + "'");
            var data = JsonHelper.ConvertDataTableToJsonString(dt);

            Response.StatusCode = (int)HttpStatusCode.OK;
            return Json(new { success = true, data }, JsonRequestBehavior.AllowGet);

        }


        [HttpGet]
        public JsonResult GetWorkteamMembers(string WorkteamID,string CompanyFeedChannelID)
        {
            var authHeader = Request.Headers["Authorization"];
            var token = ExtractBearerToken(authHeader);

            if (string.IsNullOrEmpty(token) || !ValidateJwt(token))
            {
                Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                return Json(new { success = false, message = "Invalid or missing token." }, JsonRequestBehavior.AllowGet);
            }

            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.[crm_get_feed_workteam_members] @EntityFeedChannelID='"+ CompanyFeedChannelID + @"',
                                                @Workteamid = '"+ WorkteamID + "',@RoleLevel = 0,@Onroll = 1");
            var data = JsonHelper.ConvertDataTableToJsonString(dt);

            Response.StatusCode = (int)HttpStatusCode.OK;
            return Json(new { success = true, data }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult GetWorkteamDetails(string CompanyFeedChannelID, string SearchString)
        {
            var authHeader = Request.Headers["Authorization"];

            var token = ExtractBearerToken(authHeader);

            if (string.IsNullOrEmpty(token) || !ValidateJwt(token))
            {
                Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                return Json(new { success = false, message = "Invalid or missing token." }, JsonRequestBehavior.AllowGet);
            }

            DataTable dt = con.GetRecordWithDataTable("exec glivebooks.dbo.crm_insert_Feed_Workteam @Action='Get',@EntityFeedChannelID='" + CompanyFeedChannelID + "',@SearchString='" + SearchString + "'");
            var data = JsonHelper.ConvertDataTableToJsonString(dt);

            Response.StatusCode = (int)HttpStatusCode.OK;
            return Json(new { success = true, data }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult CreateLead(string project_id,string Salutation,string FirstName,string LastName,
                                    string Email,string country_code,string Mobile,string Tagtypedata, string SalesChannelID,
                                    string AssociateFeedChannelID,string Source, string MediaID, string EntityFeedChannelID,
                                    string AgencyFeedChannelID,string AgencyContactFeedChanelID,string LeadFeedChannelID,
                                    string Language,string MessageText)
        {
            var authHeader = Request.Headers["Authorization"];

            var token = ExtractBearerToken(authHeader);

            if (string.IsNullOrEmpty(token) || !ValidateJwt(token))
            {
                Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                return Json(new { success = false, message = "Invalid or missing token." }, JsonRequestBehavior.AllowGet);
            }
            var data = crm.senddata("9", "", "10", "", "CRM", "12", "Center", MessageText, Tagtypedata, Mobile, "", "", "", FirstName+" "+LastName, Email, 
                "", "", "", "", "", "", project_id
               , country_code, "", "", "", "", AssociateFeedChannelID, SalesChannelID, "", Source, MediaID, EntityFeedChannelID
               , "", "", "", "", "", "", "", "", "", "", AgencyFeedChannelID, AgencyContactFeedChanelID, Salutation, LeadFeedChannelID, Language);

            Response.StatusCode = (int)HttpStatusCode.OK;
            return Json(new { success = true, data }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult GetToken(string username, string password,string clientName)
        {
            if (username != "grapevine" || password != "grapevine123")
            {
                Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                return Json(new { success = false, message = "Invalid credentials." }, JsonRequestBehavior.AllowGet);
            }

            var key = ConfigurationManager.AppSettings["JwtKey"];
            var issuer = ConfigurationManager.AppSettings["JwtIssuer"];
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
            new Claim(ClaimTypes.Name, username),
            new Claim(ClaimTypes.Email, clientName)
        };

            var token = new JwtSecurityToken(
                issuer,
                issuer,
                claims,
                expires: DateTime.Now.AddYears(1),
                signingCredentials: credentials);

            var jwtToken = new JwtSecurityTokenHandler().WriteToken(token);

            Response.StatusCode = (int)HttpStatusCode.OK;
            return Json(new { success = true, token = jwtToken }, JsonRequestBehavior.AllowGet);
        }

        private bool ValidateJwt(string token)
        {
            try
            {
                var key = ConfigurationManager.AppSettings["JwtKey"];
                var issuer = ConfigurationManager.AppSettings["JwtIssuer"];

                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = issuer,
                    ValidateAudience = false,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                    ValidateLifetime = true
                };

                var tokenHandler = new JwtSecurityTokenHandler();
                SecurityToken validatedToken;
                tokenHandler.ValidateToken(token, validationParameters, out validatedToken);

                return true;
            }
            catch
            {
                return false;
            }
        }

        private string ExtractBearerToken(string authHeader)
        {
            if (string.IsNullOrEmpty(authHeader)) return null;
            var parts = authHeader.Split(' ');
            if (parts.Length == 2 && parts[0].Equals("Bearer", StringComparison.OrdinalIgnoreCase))
                return parts[1];
            return null;
        }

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
        public string Post([Microsoft.AspNetCore.Mvc.FromBody]string value)
        {
            string abc = JsonConvert.SerializeObject(value);
            //JsonSerializerSettings _settings = new JsonSerializerSettings();
            //JsonSerializer ser = JsonSerializer.Create(_settings);
            //JObject j = JObject.FromObject(value, ser);
            //HttpContent content = new StringContent(j.ToString());
            //content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
            
            return abc;
        }

        // PUT api/<controller>/5
        public void Put(int id, [Microsoft.AspNetCore.Mvc.FromBody]string value)
        {
        }

        // DELETE api/<controller>/5
        public void Delete(int id)
        {
        }
        [System.Web.Http.HttpPost]
        public string TruecallerCallback([Microsoft.AspNetCore.Mvc.FromBody] object content)
        {
           
            string Content = "";
            string userinfo = "";
            try
            {
                insert_message(content.ToString());
                try
                {
                    AuthorizationContext context = new AuthorizationContext();
                    dynamic taskfolderobj = JsonConvert.DeserializeObject(content.ToString());

                    string accessToken = taskfolderobj.accessToken;
                    string endPoint = taskfolderobj.endpoint;
                    string requestId = taskfolderobj.requestId;

                    wp.InsertToken(requestId, accessToken, endPoint, "Insert");

                    //using (WebClient client = new WebClient())
                    //{
                       
                    //    insert_message("accessToken:" + accessToken + "_endpoint:" + endPoint);
                    //    client.Headers.Add("Authorization", "Bearer " + accessToken);
                    //    userinfo = client.DownloadString(endPoint);
                    //    insert_message(userinfo);
                        
                    //    dynamic taskfolderobj1 = JsonConvert.DeserializeObject(userinfo.ToString());
                        
                    //    //insert_message(aplid);

                    //}
                    
                }
                catch(Exception ex)
                {
                    insert_message(ex.Message);
                }
            }
            catch (Exception ex)
            {
                insert_message(ex.Message);
            }
            return Content;
        }
        public void insert_message(string val)
        {
            con.InsertUpdateCommand("insert into glivebooks.dbo.testing values('" + val + "',getdate())");
        }

        public JsonResult execproc(string ProcName, string ParametersList)
        {

            DataTable dt = con.GetRecordWithDataTable("exec " + ProcName + " " + ParametersList);
            var data = JsonHelper.ConvertDataTableToJsonString(dt);

            Response.StatusCode = (int)HttpStatusCode.OK;
            return Json(new { success = true, data }, JsonRequestBehavior.AllowGet);
        }

    }
}

public class LoginModel
{
    public string Username { get; set; }
    public string Password { get; set; }
}