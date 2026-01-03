using oxyzenapp.Framework;
using oxyzenapp.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using OxyzenHomes;
using OxyzenHomes.Models;
using System.Web.Http.Cors;
using OxyzenHomes.Framework;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Net;
using oxyzenapp.Helpers;
using System.Net.Http.Headers;
using System.Net.Http;
using Microsoft.ReportingServices.Diagnostics.Utilities;
using PuppeteerSharp;
using iTextSharp.text.pdf.parser;
using static oxyzenapp.Framework.Leads;
using System.Text.Json;
using SendGrid;
using Tweetinvi.Parameters;
using Tweetinvi;
using static System.Net.WebRequestMethods;
using Newtonsoft.Json.Linq;
//using Microsoft.AspNetCore.Mvc;

namespace oxyzenapp.Controllers
{
    [EnableCors(origins: "http://13.126.193.5", headers: "*", methods: "*")]

    public class webController : Controller
    {
        AmazonUploader _AmazonUploader = new AmazonUploader();
        private ConnnectionMaster cons = new ConnnectionMaster();
        CustomerEntity _customer = new CustomerEntity();
        SqlConnection con = new SqlConnection("Data Source=36.255.3.214;Initial Catalog=oxyzen_homes;user id=com_ode; password=comYO#@R!zz1I#R");
        //private ConnnectionMaster con = new ConnnectionMaster();
        private SearchFilter _searchfilter = new SearchFilter();
        public const string Oxyzenapplicant_id = "Oxyzen.Applicant_id";
        private cookies _cookies = new cookies();
        //
        // GET: /web/
        private ConnnectionMaster conn = new ConnnectionMaster();
        public ActionResult indexhome()
        {
            var data = _customer.CurrentCustomer;
            if (data != null)
            {
                return RedirectToAction("leads", new { applicant_id = data.applicant_id });
            }
            return View();
        }
        [HttpPost]
        public ActionResult Signin(string applicant_id)
        {
            _customer.Sign_in(applicant_id);
            return Json("success", JsonRequestBehavior.AllowGet);
        }

        public ActionResult order()
        {
            return View();
        }

        [HttpGet]
        public async Task<ActionResult> GetAllleads(string applicant_id, string search, string leadtagvalue, string date, string date1, string associate_id, string project_typeid, string locality_id, string campaignId, string mediaid, string source, string agency, string developer, string city_id)
        {
            if (campaignId == null)
            {
                campaignId = "";
            }
            if (mediaid == null)
            {
                mediaid = "";
            }
            if (source == null)
            {
                source = "";
            }
            var Model = new LeadsRecord();
            List<LeadsModel> list = new List<LeadsModel>();
            List<Contact> list2 = new List<Contact>();
            //SqlConnection con = new SqlConnection("Data Source=43.242.212.17;Initial Catalog=oxyzen_homes;user id=oxyzen_homes; password=oxy1231!");
            //con.Open();
            string url = "";
            DataTable dt = new DataTable();
            //SqlDataAdapter da = new SqlDataAdapter(";with aa as ( Select distinct LeadTagValue,(select Name from [oxyzen_homes].dbo.Projects where Project_id=s.LeadTagValue) as Project,count(LeadTagValue) as total from  [glivebooks].dbo.crm_lead_tag s group by LeadTagValue) select aa.LeadTagValue,aa.Project,aa.total,(select count(*) from [glivebooks].dbo.crm_lead_thread where Threadstatusid='LTST1' and LeadThreadID in ( select p.LeadThreadID from [glivebooks].dbo.crm_lead_tag k join [glivebooks].dbo.crm_lead_thread_assignments p on  k.LeadThreadID=p.LeadThreadID  where LeadTagvalue=aa.LeadTagvalue and p.Associate_ID='" + Model.applicant_id + "')) as [Hot],(select count(*) from [glivebooks].dbo.crm_lead_thread where Threadstatusid='LTST2' and LeadThreadID in ( select p.LeadThreadID from [glivebooks].dbo.crm_lead_tag k join [glivebooks].dbo.crm_lead_thread_assignments p on  k.LeadThreadID=p.LeadThreadID  where LeadTagvalue=aa.LeadTagvalue and p.Associate_ID='" + Model.applicant_id + "')) as [ACTIVE],(select count(*) from [glivebooks].dbo.crm_lead_thread where Threadstatusid='LTST3' and LeadThreadID in ( select p.LeadThreadID from [glivebooks].dbo.crm_lead_tag k join [glivebooks].dbo.crm_lead_thread_assignments p on  k.LeadThreadID=p.LeadThreadID  where LeadTagvalue=aa.LeadTagvalue and p.Associate_ID='" + Model.applicant_id + "')) as [IN-ACTIVE],(select count(*) from [glivebooks].dbo.crm_lead_thread where Threadstatusid='LTST4' and LeadThreadID in ( select p.LeadThreadID from [glivebooks].dbo.crm_lead_tag k join [glivebooks].dbo.crm_lead_thread_assignments p on  k.LeadThreadID=p.LeadThreadID  where LeadTagvalue=aa.LeadTagvalue and p.Associate_ID='" + Model.applicant_id + "')) as [WON] from aa where aa.leadtagvalue in (select LeadTagvalue from  [glivebooks].dbo.crm_lead_tag where LeadthreadID in (select LeadThreadID from [glivebooks].dbo.crm_lead_thread_assignments where Associate_ID='" + Model.applicant_id + "'))", con);
            //SqlDataAdapter da = new SqlDataAdapter(, con);
            dt = await cons.GetRecord("exec [getLeads] '" + applicant_id + "','" + search + "','" + leadtagvalue + "','" + date + "','" + date1 + "','" + associate_id + "','" + project_typeid + "','" + locality_id + "','" + campaignId.Replace("Select Campaign", "") + "','" + mediaid.Replace("Select Media", "") + "','" + source.Replace("Enter Source", "") + "','" + agency + "','" + developer + "','" + city_id + "'");

            //da.Fill(dt);

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                var entity = new LeadsModel()
                {
                    projectid = int.Parse(dt.Rows[i]["LeadTagValue"].ToString()),
                    Name = dt.Rows[i]["Project"].ToString(),
                    total = int.Parse(dt.Rows[i]["total"].ToString()),
                    Hot = int.Parse(dt.Rows[i]["Hot"].ToString()),
                    ACTIVE = int.Parse(dt.Rows[i]["ACTIVE"].ToString()),
                    INACTIVE = int.Parse(dt.Rows[i]["IN-ACTIVE"].ToString()),
                    WON = int.Parse(dt.Rows[i]["WON"].ToString()),
                    Interested = int.Parse(dt.Rows[i]["Interested"].ToString()),
                    Hoticon = dt.Rows[i]["Hoticon"].ToString(),
                    ACTIVEicon = dt.Rows[i]["ACTIVEicon"].ToString(),
                    IN_ACTIVEicon = dt.Rows[i]["IN-ACTIVEicon"].ToString(),
                    WONicon = dt.Rows[i]["WONicon"].ToString(),
                    Interestedicon = dt.Rows[i]["Interestedicon"].ToString(),
                    Project_Logo = dt.Rows[i]["Project_Logo"].ToString(),
                };
                list.Add(entity);
            }
            Model.Lead = list;
            con.Close();
            return Json(Model, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public async Task<ActionResult> GetAllleadschild(string applicant_id, int parentid, string status, string Leadtagvalue, string searchtext, int index, string date, string associate_id, string Date1, string Stage, string campaignId, string mediaid, string source, string agency, string developer, string city_id)
        {
            if (campaignId == null)
            {
                campaignId = "";
            }
            if (mediaid == null)
            {
                mediaid = "";
            }
            if (source == null)
            {
                source = "";
            }

            var Model = new LeadsRecord();
            List<LeadsModel> list = new List<LeadsModel>();
            List<Contact> list2 = new List<Contact>();

            //con.Open();
            string url = "";


            //SqlDataAdapter da = new SqlDataAdapter("exec [getLeadschild] '" + applicant_id + "'," + parentid + ",'" + status + "','" + Leadtagvalue + "','" + searchtext + "','" + index + "', '" + date + "','" + associate_id + "','"+ Date1 + "','"+ Stage + "'", con);
            //da.SelectCommand.CommandTimeout = 0;
            DataTable dt = new DataTable();
            // da.Fill(dt);

            dt = await cons.GetRecord("exec [getLeadschild] '" + applicant_id + "'," + parentid + ",'" + status + "','" + Leadtagvalue + "','" + searchtext + "','" + index + "', '" + date + "','" + associate_id + "','" + Date1 + "','" + Stage + "','" + campaignId.Replace("Select Campaign", "") + "','" + mediaid.Replace("Select Media", "") + "','" + source.Replace("Enter Source", "") + "','" + agency + "','" + developer + "','" + city_id + "'");


            // await Task.Run(() => da.Fill(dt));

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                var entity = new Contact()
                {
                    LeadTagValue = int.Parse(dt.Rows[i]["LeadTagValue"].ToString()),
                    applicant_id = dt.Rows[i]["ContactID"].ToString(),
                    Associate_ID = dt.Rows[i]["Associate_ID"].ToString(),
                    LeadId = dt.Rows[i]["LeadThreadId"].ToString(),
                    name = dt.Rows[i]["Name"].ToString(),
                    mobile = dt.Rows[i]["contact"].ToString(),
                    image = dt.Rows[i]["image"].ToString(),
                    Associate_name = dt.Rows[i]["name1"].ToString(),
                    typeid = int.Parse(dt.Rows[i]["typeid"].ToString()),
                    websiteid = int.Parse(dt.Rows[i]["websiteid"].ToString()),
                    LeadTagTypeID = dt.Rows[i]["LeadTagTypeID"].ToString(),
                    Isshow = dt.Rows[i]["Isshow"].ToString(),
                    LeadCreationDate = dt.Rows[i]["LeadCreationDate"].ToString(),
                    stage = dt.Rows[i]["leadthreadper"].ToString(),
                    stagedesc = dt.Rows[i]["stagedesc"].ToString(),
                    email = dt.Rows[i]["email"].ToString(),
                    tagcount = int.Parse(dt.Rows[i]["tagcount"].ToString()),
                    LeadMessage = dt.Rows[i]["LeadMessage"].ToString(),
                    MediaTypeDescription = dt.Rows[i]["MediaTypeDescription"].ToString(),
                    tokenid = dt.Rows[i]["tokenid"].ToString(),
                    medialogo = dt.Rows[i]["medialogo"].ToString(),
                    upload = dt.Rows[i]["upload"].ToString(),
                    FacebookUserID = dt.Rows[i]["FacebookUserID"].ToString()

                };
                list2.Add(entity);
            }
            Model.ContactList = list2;
            con.Close();
            var jsonResult = Json(Model, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        [HttpGet]
        [OutputCache(Duration = 100)]
        public async Task<ActionResult> GetSingleLead(string applicant_id, string Leadthreadid)
        {
            var Model = new LeadsRecord();
            List<LeadsModel> list = new List<LeadsModel>();
            List<Contact> list2 = new List<Contact>();
            //SqlConnection con = new SqlConnection("Data Source=43.242.212.17;Initial Catalog=oxyzen_homes;user id=oxyzen_homes; password=oxy1231!");
            //con.Open();
            string url = "";

            //SqlDataAdapter da = new SqlDataAdapter(";with aa as ( Select distinct LeadTagValue,(select Name from [oxyzen_homes].dbo.Projects where Project_id=s.LeadTagValue) as Project,count(LeadTagValue) as total from  [glivebooks].dbo.crm_lead_tag s group by LeadTagValue) select aa.LeadTagValue,aa.Project,aa.total,(select count(*) from [glivebooks].dbo.crm_lead_thread where Threadstatusid='LTST1' and LeadThreadID in ( select p.LeadThreadID from [glivebooks].dbo.crm_lead_tag k join [glivebooks].dbo.crm_lead_thread_assignments p on  k.LeadThreadID=p.LeadThreadID  where LeadTagvalue=aa.LeadTagvalue and p.Associate_ID='" + Model.applicant_id + "')) as [Hot],(select count(*) from [glivebooks].dbo.crm_lead_thread where Threadstatusid='LTST2' and LeadThreadID in ( select p.LeadThreadID from [glivebooks].dbo.crm_lead_tag k join [glivebooks].dbo.crm_lead_thread_assignments p on  k.LeadThreadID=p.LeadThreadID  where LeadTagvalue=aa.LeadTagvalue and p.Associate_ID='" + Model.applicant_id + "')) as [ACTIVE],(select count(*) from [glivebooks].dbo.crm_lead_thread where Threadstatusid='LTST3' and LeadThreadID in ( select p.LeadThreadID from [glivebooks].dbo.crm_lead_tag k join [glivebooks].dbo.crm_lead_thread_assignments p on  k.LeadThreadID=p.LeadThreadID  where LeadTagvalue=aa.LeadTagvalue and p.Associate_ID='" + Model.applicant_id + "')) as [IN-ACTIVE],(select count(*) from [glivebooks].dbo.crm_lead_thread where Threadstatusid='LTST4' and LeadThreadID in ( select p.LeadThreadID from [glivebooks].dbo.crm_lead_tag k join [glivebooks].dbo.crm_lead_thread_assignments p on  k.LeadThreadID=p.LeadThreadID  where LeadTagvalue=aa.LeadTagvalue and p.Associate_ID='" + Model.applicant_id + "')) as [WON] from aa where aa.leadtagvalue in (select LeadTagvalue from  [glivebooks].dbo.crm_lead_tag where LeadthreadID in (select LeadThreadID from [glivebooks].dbo.crm_lead_thread_assignments where Associate_ID='" + Model.applicant_id + "'))", con);
            //SqlDataAdapter da = new SqlDataAdapter("exec [oxyzen_homes].dbo.[GetSingleLeadRecord] '" + applicant_id + "','" + Leadthreadid + "'", con);
            //DataSet dt = new DataSet();
            //da.Fill(dt);

            DataTable dt = new DataTable();
            // da.Fill(dt);

            dt = await cons.GetRecord("exec [oxyzen_homes].dbo.[GetSingleLeadRecord] '" + applicant_id + "','" + Leadthreadid + "'");



            int i = 0;
            var entity = new Contact()
            {
                LeadTagValue = int.Parse(dt.Rows[i]["LeadTagValue"].ToString()),
                applicant_id = dt.Rows[i]["ContactID"].ToString(),
                Associate_ID = dt.Rows[i]["Associate_ID"].ToString(),
                LeadId = dt.Rows[i]["LeadThreadId"].ToString(),
                name = dt.Rows[i]["Name"].ToString(),
                mobile = dt.Rows[i]["contact"].ToString(),
                image = dt.Rows[i]["image"].ToString(),
                Associate_name = dt.Rows[i]["name1"].ToString(),
                typeid = int.Parse(dt.Rows[i]["typeid"].ToString()),
                websiteid = int.Parse(dt.Rows[i]["websiteid"].ToString()),
                LeadTagTypeID = dt.Rows[i]["LeadTagTypeID"].ToString(),
                Isshow = dt.Rows[i]["Isshow"].ToString(),
                LeadCreationDate = dt.Rows[i]["LeadCreationDate"].ToString(),
                stage = dt.Rows[i]["leadthreadper"].ToString(),
                stagedesc = dt.Rows[i]["stagedesc"].ToString(),
                email = dt.Rows[i]["email"].ToString(),
                tagcount = int.Parse(dt.Rows[i]["tagcount"].ToString()),
                TargetConversionDate = dt.Rows[i]["TargetConversionDate"].ToString()
            };
            list2.Add(entity);

            Model.ContactList = list2;
            con.Close();
            var jsonResult = Json(Model, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }


        [HttpGet]
        public ActionResult leadsAPI(string applicant_id, string status, string Leadtagvalue, string searchtext)

        {
            var Model = new LeadsRecord();
            string[] record = applicant_id.Split('/');
            if (record.Count() > 2)
            {
                Model.applicant_id = record[0].ToString();
                status = record[1].ToString();
                Leadtagvalue = record[2].ToString();
            }
            else
            {
                Model.applicant_id = applicant_id;
            }

            List<LeadsModel> list = new List<LeadsModel>();
            List<Contact> list2 = new List<Contact>();
            //SqlConnection con = new SqlConnection("Data Source=43.242.212.17;Initial Catalog=oxyzen_homes;user id=oxyzen_homes; password=oxy1231!");
            //con.Open();
            string url = "";

            //SqlDataAdapter da = new SqlDataAdapter(";with aa as ( Select distinct LeadTagValue,(select Name from [oxyzen_homes].dbo.Projects where Project_id=s.LeadTagValue) as Project,count(LeadTagValue) as total from  [glivebooks].dbo.crm_lead_tag s group by LeadTagValue) select aa.LeadTagValue,aa.Project,aa.total,(select count(*) from [glivebooks].dbo.crm_lead_thread where Threadstatusid='LTST1' and LeadThreadID in ( select p.LeadThreadID from [glivebooks].dbo.crm_lead_tag k join [glivebooks].dbo.crm_lead_thread_assignments p on  k.LeadThreadID=p.LeadThreadID  where LeadTagvalue=aa.LeadTagvalue and p.Associate_ID='" + Model.applicant_id + "')) as [Hot],(select count(*) from [glivebooks].dbo.crm_lead_thread where Threadstatusid='LTST2' and LeadThreadID in ( select p.LeadThreadID from [glivebooks].dbo.crm_lead_tag k join [glivebooks].dbo.crm_lead_thread_assignments p on  k.LeadThreadID=p.LeadThreadID  where LeadTagvalue=aa.LeadTagvalue and p.Associate_ID='" + Model.applicant_id + "')) as [ACTIVE],(select count(*) from [glivebooks].dbo.crm_lead_thread where Threadstatusid='LTST3' and LeadThreadID in ( select p.LeadThreadID from [glivebooks].dbo.crm_lead_tag k join [glivebooks].dbo.crm_lead_thread_assignments p on  k.LeadThreadID=p.LeadThreadID  where LeadTagvalue=aa.LeadTagvalue and p.Associate_ID='" + Model.applicant_id + "')) as [IN-ACTIVE],(select count(*) from [glivebooks].dbo.crm_lead_thread where Threadstatusid='LTST4' and LeadThreadID in ( select p.LeadThreadID from [glivebooks].dbo.crm_lead_tag k join [glivebooks].dbo.crm_lead_thread_assignments p on  k.LeadThreadID=p.LeadThreadID  where LeadTagvalue=aa.LeadTagvalue and p.Associate_ID='" + Model.applicant_id + "')) as [WON] from aa where aa.leadtagvalue in (select LeadTagvalue from  [glivebooks].dbo.crm_lead_tag where LeadthreadID in (select LeadThreadID from [glivebooks].dbo.crm_lead_thread_assignments where Associate_ID='" + Model.applicant_id + "'))", con);
            //SqlDataAdapter da = new SqlDataAdapter("exec [getassociateid_new] '" + applicant_id + "','" + status + "','" + Leadtagvalue + "','" + searchtext + "'", con);
            //DataSet dt = new DataSet();
            //da.Fill(dt);


            DataSet dt = new DataSet();
            // da.Fill(dt);

            dt = cons.GetRecordWithDataset("exec [getassociateid_new] '" + applicant_id + "','" + status + "','" + Leadtagvalue + "','" + searchtext + "'");



            for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
            {
                var entity = new LeadsModel()
                {
                    projectid = int.Parse(dt.Tables[0].Rows[i][0].ToString()),
                    Name = dt.Tables[0].Rows[i][1].ToString(),
                    total = int.Parse(dt.Tables[0].Rows[i][2].ToString()),
                    Hot = int.Parse(dt.Tables[0].Rows[i][3].ToString()),
                    ACTIVE = int.Parse(dt.Tables[0].Rows[i][4].ToString()),
                    INACTIVE = int.Parse(dt.Tables[0].Rows[i][5].ToString()),
                    WON = int.Parse(dt.Tables[0].Rows[i][6].ToString()),

                };
                list.Add(entity);
            }
            Model.Lead = list;



            //if (status == null && Leadtagvalue == null)
            //{
            //    url = "Select LeadTagValue,ContactID,(select Associate_ID from  [glivebooks].dbo.crm_lead_thread_assignments where LeadThreadID=s.LeadThreadID) as Associate_ID,s.LeadThreadID,(select full_name from ODE.dbo.contact_information where applicant_id=l.ContactID) as Name,(select Mobile from ODE.dbo.contact_information where applicant_id=l.ContactID) as contact,(select (select (case when LeadThreadStatus='Hot' then '../images/redicon.png' when LeadThreadStatus='ACTIVE' then '../images/carroticon.png' when LeadThreadStatus='IN-ACTIVE' then '../images/lemonicon.png' else '../images/mangoicon.png' end)   from [glivebooks].dbo.crm_lead_thread_status where LeadThreadStatusID=ThreadStatusID) from [glivebooks].dbo.crm_lead_thread where LeadThreadID=m.LeadthreadID) as image,l.AutoID  from [glivebooks].dbo.crm_lead_thread s join [glivebooks].dbo.crm_leadid l on s.LeadId=l.LeadId join [glivebooks].dbo.crm_lead_tag m on s.LeadthreadID=m.LeadthreadID  where s.ThreadStatusID='LTST2' order by l.AutoID desc";
            //}
            //else
            //{
            //    url = "with aa as(Select LeadTagValue,ContactID,(select Associate_ID from  [glivebooks].dbo.crm_lead_thread_assignments where LeadThreadID=s.LeadThreadID) as Associate_ID,s.LeadThreadID,(select full_name from ODE.dbo.contact_information where applicant_id=l.ContactID) as Name,(select Mobile from ODE.dbo.contact_information where applicant_id=l.ContactID) as contact,(select (select (case when LeadThreadStatus='Hot' then '../images/redicon.png' when LeadThreadStatus='ACTIVE' then '../images/carroticon.png' when LeadThreadStatus='IN-ACTIVE' then '../images/lemonicon.png' else '../images/mangoicon.png' end)   from [glivebooks].dbo.crm_lead_thread_status where LeadThreadStatusID=ThreadStatusID) from [glivebooks].dbo.crm_lead_thread where LeadThreadID=m.LeadthreadID) as image,l.AutoID  from [glivebooks].dbo.crm_lead_thread s join [glivebooks].dbo.crm_leadid l on s.LeadId=l.LeadId join [glivebooks].dbo.crm_lead_tag m on s.LeadthreadID=m.LeadthreadID where s.ThreadStatusID='" + status + "' and m.LeadTagValue='" + Leadtagvalue + "' )select * from aa where aa.Associate_ID='" + Model.applicant_id + "'";
            //}

            //SqlDataAdapter das = new SqlDataAdapter(url, con);
            //DataTable dts = new DataTable();
            //das.Fill(dts);
            for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
            {
                var entity = new Contact()
                {
                    LeadTagValue = int.Parse(dt.Tables[1].Rows[i][0].ToString()),
                    applicant_id = dt.Tables[1].Rows[i][1].ToString(),
                    Associate_ID = dt.Tables[1].Rows[i][2].ToString(),
                    LeadId = dt.Tables[1].Rows[i][3].ToString(),
                    name = dt.Tables[1].Rows[i][4].ToString(),
                    mobile = dt.Tables[1].Rows[i][5].ToString(),
                    image = dt.Tables[1].Rows[i][6].ToString(),
                    Associate_name = dt.Tables[1].Rows[i][8].ToString(),
                    typeid = int.Parse(dt.Tables[1].Rows[i]["typeid"].ToString()),
                    websiteid = int.Parse(dt.Tables[1].Rows[i]["websiteid"].ToString()),
                    LeadTagTypeID = dt.Tables[1].Rows[i]["LeadTagTypeID"].ToString(),
                };
                list2.Add(entity);
            }
            Model.ContactList = list2;
            Model.totalleads = list2.Count();
            con.Close();
            var dataset = Json(Model, JsonRequestBehavior.AllowGet);
            dataset.MaxJsonLength = Int32.MaxValue;
            return dataset;
        }
        public ActionResult leads(string applicant_id, string status, string Leadtagvalue)
        {
            var Model = new LeadsRecord();
            string[] record = applicant_id.Split('/');
            if (record.Count() > 2)
            {
                Model.applicant_id = record[0].ToString();
                status = record[1].ToString();
                Leadtagvalue = record[2].ToString();
            }
            else
            {
                Model.applicant_id = applicant_id;
            }

            List<LeadsModel> list = new List<LeadsModel>();
            List<Contact> list2 = new List<Contact>();
            //SqlConnection con = new SqlConnection("data source=43.242.212.17;initial catalog=apnaweekend_com;user id=apnaweekend_com;password=apnaweekend@#1234;MultipleActiveResultSets=True;");
            //con.Open();
            string url = "";

            //SqlDataAdapter da = new SqlDataAdapter(";with aa as ( Select distinct LeadTagValue,(select Name from [oxyzen_homes].dbo.Projects where Project_id=s.LeadTagValue) as Project,count(LeadTagValue) as total from  [glivebooks].dbo.crm_lead_tag s group by LeadTagValue) select aa.LeadTagValue,aa.Project,aa.total,(select count(*) from [glivebooks].dbo.crm_lead_thread where Threadstatusid='LTST1' and LeadThreadID in ( select p.LeadThreadID from [glivebooks].dbo.crm_lead_tag k join [glivebooks].dbo.crm_lead_thread_assignments p on  k.LeadThreadID=p.LeadThreadID  where LeadTagvalue=aa.LeadTagvalue and p.Associate_ID='" + Model.applicant_id + "')) as [Hot],(select count(*) from [glivebooks].dbo.crm_lead_thread where Threadstatusid='LTST2' and LeadThreadID in ( select p.LeadThreadID from [glivebooks].dbo.crm_lead_tag k join [glivebooks].dbo.crm_lead_thread_assignments p on  k.LeadThreadID=p.LeadThreadID  where LeadTagvalue=aa.LeadTagvalue and p.Associate_ID='" + Model.applicant_id + "')) as [ACTIVE],(select count(*) from [glivebooks].dbo.crm_lead_thread where Threadstatusid='LTST3' and LeadThreadID in ( select p.LeadThreadID from [glivebooks].dbo.crm_lead_tag k join [glivebooks].dbo.crm_lead_thread_assignments p on  k.LeadThreadID=p.LeadThreadID  where LeadTagvalue=aa.LeadTagvalue and p.Associate_ID='" + Model.applicant_id + "')) as [IN-ACTIVE],(select count(*) from [glivebooks].dbo.crm_lead_thread where Threadstatusid='LTST4' and LeadThreadID in ( select p.LeadThreadID from [glivebooks].dbo.crm_lead_tag k join [glivebooks].dbo.crm_lead_thread_assignments p on  k.LeadThreadID=p.LeadThreadID  where LeadTagvalue=aa.LeadTagvalue and p.Associate_ID='" + Model.applicant_id + "')) as [WON] from aa where aa.leadtagvalue in (select LeadTagvalue from  [glivebooks].dbo.crm_lead_tag where LeadthreadID in (select LeadThreadID from [glivebooks].dbo.crm_lead_thread_assignments where Associate_ID='" + Model.applicant_id + "'))", con);
            //SqlDataAdapter da = new SqlDataAdapter("exec [oxyzen_homes].dbo.[getassociateid] '" + applicant_id + "','" + status + "','" + Leadtagvalue + "'", con);
            //DataSet dt = new DataSet();
            //da.Fill(dt);

            DataSet dt = new DataSet();
            // da.Fill(dt);

            dt = cons.GetRecordWithDataset("exec [oxyzen_homes].dbo.[getassociateid] '" + applicant_id + "','" + status + "','" + Leadtagvalue + "'");


            for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
            {
                var entity = new LeadsModel()
                {
                    projectid = int.Parse(dt.Tables[0].Rows[i][0].ToString()),
                    Name = dt.Tables[0].Rows[i][1].ToString(),
                    total = int.Parse(dt.Tables[0].Rows[i][2].ToString()),
                    Hot = int.Parse(dt.Tables[0].Rows[i][3].ToString()),
                    ACTIVE = int.Parse(dt.Tables[0].Rows[i][4].ToString()),
                    INACTIVE = int.Parse(dt.Tables[0].Rows[i][5].ToString()),
                    WON = int.Parse(dt.Tables[0].Rows[i][6].ToString()),
                };
                list.Add(entity);
            }
            Model.Lead = list;



            //if (status == null && Leadtagvalue == null)
            //{
            //    url = "Select LeadTagValue,ContactID,(select Associate_ID from  [glivebooks].dbo.crm_lead_thread_assignments where LeadThreadID=s.LeadThreadID) as Associate_ID,s.LeadThreadID,(select full_name from ODE.dbo.contact_information where applicant_id=l.ContactID) as Name,(select Mobile from ODE.dbo.contact_information where applicant_id=l.ContactID) as contact,(select (select (case when LeadThreadStatus='Hot' then '../images/redicon.png' when LeadThreadStatus='ACTIVE' then '../images/carroticon.png' when LeadThreadStatus='IN-ACTIVE' then '../images/lemonicon.png' else '../images/mangoicon.png' end)   from [glivebooks].dbo.crm_lead_thread_status where LeadThreadStatusID=ThreadStatusID) from [glivebooks].dbo.crm_lead_thread where LeadThreadID=m.LeadthreadID) as image,l.AutoID  from [glivebooks].dbo.crm_lead_thread s join [glivebooks].dbo.crm_leadid l on s.LeadId=l.LeadId join [glivebooks].dbo.crm_lead_tag m on s.LeadthreadID=m.LeadthreadID  where s.ThreadStatusID='LTST2' order by l.AutoID desc";
            //}
            //else
            //{
            //    url = "with aa as(Select LeadTagValue,ContactID,(select Associate_ID from  [glivebooks].dbo.crm_lead_thread_assignments where LeadThreadID=s.LeadThreadID) as Associate_ID,s.LeadThreadID,(select full_name from ODE.dbo.contact_information where applicant_id=l.ContactID) as Name,(select Mobile from ODE.dbo.contact_information where applicant_id=l.ContactID) as contact,(select (select (case when LeadThreadStatus='Hot' then '../images/redicon.png' when LeadThreadStatus='ACTIVE' then '../images/carroticon.png' when LeadThreadStatus='IN-ACTIVE' then '../images/lemonicon.png' else '../images/mangoicon.png' end)   from [glivebooks].dbo.crm_lead_thread_status where LeadThreadStatusID=ThreadStatusID) from [glivebooks].dbo.crm_lead_thread where LeadThreadID=m.LeadthreadID) as image,l.AutoID  from [glivebooks].dbo.crm_lead_thread s join [glivebooks].dbo.crm_leadid l on s.LeadId=l.LeadId join [glivebooks].dbo.crm_lead_tag m on s.LeadthreadID=m.LeadthreadID where s.ThreadStatusID='" + status + "' and m.LeadTagValue='" + Leadtagvalue + "' )select * from aa where aa.Associate_ID='" + Model.applicant_id + "'";
            //}

            //SqlDataAdapter das = new SqlDataAdapter(url, con);
            //DataTable dts = new DataTable();
            //das.Fill(dts);
            for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
            {
                var entity = new Contact()
                {
                    LeadTagValue = int.Parse(dt.Tables[1].Rows[i][0].ToString()),
                    applicant_id = dt.Tables[1].Rows[i][1].ToString(),
                    Associate_ID = dt.Tables[1].Rows[i][2].ToString(),
                    LeadId = dt.Tables[1].Rows[i][3].ToString(),
                    name = dt.Tables[1].Rows[i][4].ToString(),
                    mobile = dt.Tables[1].Rows[i][5].ToString(),
                    image = dt.Tables[1].Rows[i][6].ToString(),
                    Associate_name = dt.Tables[1].Rows[i][8].ToString(),
                    typeid = int.Parse(dt.Tables[1].Rows[i]["typeid"].ToString()),
                };
                list2.Add(entity);
            }
            Model.ContactList = list2;
            Model.totalleads = list2.Count();
            con.Close();
            return View(Model);
        }


        [HttpGet]
        public ActionResult Leadresult(string applicant_id)
        {
            string status = "", Leadtagvalue = "";

            var Model = new LeadsRecord();
            string[] record = applicant_id.Replace(@"\", "").Replace('"', ' ').Split('/');
            if (record.Count() > 2)
            {
                Model.applicant_id = record[0].ToString();
                status = record[1].ToString();
                Leadtagvalue = record[2].ToString();
            }
            else
            {
                Model.applicant_id = applicant_id;
            }


            List<Contact> list2 = new List<Contact>();
            //SqlConnection con = new SqlConnection("data source=43.242.212.17;initial catalog=apnaweekend_com;user id=apnaweekend_com;password=apnaweekend@#1234;MultipleActiveResultSets=True;");
            //con.Open();
            SqlDataAdapter das = new SqlDataAdapter("exec [oxyzen_homes].dbo.[getassociateid] '" + Model.applicant_id.Trim() + "','" + status.Trim() + "','" + Leadtagvalue.Trim() + "'", con);
            DataSet dts = new DataSet();
            das.Fill(dts);
            for (int i = 0; i < dts.Tables[1].Rows.Count; i++)
            {
                var entity = new Contact()
                {
                    LeadTagValue = int.Parse(dts.Tables[1].Rows[i][0].ToString()),
                    applicant_id = dts.Tables[1].Rows[i][1].ToString(),
                    Associate_ID = dts.Tables[1].Rows[i][2].ToString(),
                    LeadId = dts.Tables[1].Rows[i][3].ToString(),
                    name = dts.Tables[1].Rows[i][4].ToString(),
                    mobile = dts.Tables[1].Rows[i][5].ToString(),
                    image = dts.Tables[1].Rows[i][6].ToString(),
                    Associate_name = dts.Tables[1].Rows[i][8].ToString()
                };
                list2.Add(entity);
            }
            con.Close();

            return PartialView("_leadRecord", list2);
        }


        public ActionResult leadsexpansion(string LeadThreadID, string applicant_id)
        {
            var data = new LeadexpensionModel();

            //SqlConnection con = new SqlConnection("data source=43.242.212.17;initial catalog=apnaweekend_com;user id=apnaweekend_com;password=apnaweekend@#1234;MultipleActiveResultSets=True;");
            //con.Open();
            SqlDataAdapter da = new SqlDataAdapter("select * from [ode].dbo.contact_information where applicant_id='" + applicant_id + "'", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                var entity = new ContactModel()
                {
                    contact_id = int.Parse(dt.Rows[0][0].ToString()),
                    contact_typeid = dt.Rows[0][1].ToString(),
                    salutation = dt.Rows[0][2].ToString(),
                    fname = dt.Rows[0][3].ToString(),
                    mname = dt.Rows[0][4].ToString(),
                    lname = dt.Rows[0][5].ToString(),
                    full_name = dt.Rows[0][6].ToString(),
                    gender = dt.Rows[0][7].ToString(),
                    profile_pic = dt.Rows[0][8].ToString(),
                    address1 = dt.Rows[0][9].ToString(),
                    address2 = dt.Rows[0][10].ToString(),
                    country_id = dt.Rows[0][11].ToString(),
                    state_id = dt.Rows[0][12].ToString(),
                    district_id = dt.Rows[0][13].ToString(),
                    pincode = dt.Rows[0][14].ToString(),
                    email = dt.Rows[0][15].ToString(),
                    mobile_country_code = dt.Rows[0][16].ToString(),
                    mobile = dt.Rows[0][17].ToString(),
                    country_code = dt.Rows[0][18].ToString(),
                    city_code = dt.Rows[0][19].ToString(),
                    Alt_ph_no = dt.Rows[0][20].ToString(),
                    ph_no = dt.Rows[0][21].ToString(),
                    dob = dt.Rows[0][22].ToString(),
                    doa = dt.Rows[0][23].ToString(),


                };
                data.CustomerModel = entity;
            }
            SqlDataAdapter das = new SqlDataAdapter("select * from oxyzen_homes.dbo.projects where Project_id=(select Leadtagvalue from  [glivebooks].dbo.crm_lead_tag where LeadthreadID='" + LeadThreadID + "')", con);
            DataTable dts = new DataTable();
            das.Fill(dts);
            if (dts.Rows.Count > 0)
            {
                var project = new ProjectModel()
                {
                    Project_id = int.Parse(dts.Rows[0][0].ToString()),
                    Name = dts.Rows[0][1].ToString(),
                    description = dts.Rows[0][2].ToString(),
                    Short_Desc = dts.Rows[0][3].ToString(),
                    Developer_Id = int.Parse(dts.Rows[0][4].ToString()),
                    City = dts.Rows[0][5].ToString(),
                    Region = dts.Rows[0][6].ToString(),
                    Locality = dts.Rows[0][7].ToString(),
                    project_subtype = dts.Rows[0][8].ToString(),
                    Site_Address = dts.Rows[0][9].ToString(),
                    Longitude = dts.Rows[0][10].ToString(),
                    Lattitude = dts.Rows[0][11].ToString(),
                    Project_Status = dts.Rows[0][12].ToString(),
                    Bhk_Caption = dts.Rows[0][13].ToString(),
                    Area_Caption = dts.Rows[0][14].ToString(),
                    Price_Caption = dts.Rows[0][15].ToString(),
                    Value_Range = dts.Rows[0][16].ToString(),
                    Average_Price_Caption = dts.Rows[0][17].ToString(),
                    Buildings = dts.Rows[0][18].ToString(),
                    Units = dts.Rows[0][19].ToString(),
                    Possession_Date = dts.Rows[0][20].ToString(),
                    Launch_Date = dts.Rows[0][21].ToString(),
                    Website = dts.Rows[0][22].ToString(),
                    Project_Logo = dts.Rows[0][23].ToString(),
                    Display_Active = dts.Rows[0][24].ToString(),
                    Exclusive_Rights = dts.Rows[0][25].ToString(),
                    Title_Verification = dts.Rows[0][26].ToString(),
                    Title_PDF = dts.Rows[0][27].ToString(),
                    Approving_Authority = dts.Rows[0][28].ToString(),
                    Approval_Number = dts.Rows[0][29].ToString(),
                    Tax_GroupID = dts.Rows[0][30].ToString(),
                    Schedule_ID = dts.Rows[0][31].ToString(),
                    City_Idtest = dts.Rows[0][32].ToString(),
                    Locality_Idtest = dts.Rows[0][33].ToString(),
                    CRMSystem_ProjectID = dts.Rows[0][34].ToString(),
                    Area_unit = dts.Rows[0][35].ToString(),



                };
                data.PropertyModel = project;
            }


            return View(data);
        }
        public ActionResult payment()
        {
            return View();
        }
        [HttpGet]
        public ActionResult UpdateStatus(string threadID, string status, string Targetdate, string inactivestatus, string status_id)
        {
            try
            {

                // SqlConnection con = new SqlConnection("data source=43.242.212.17;initial catalog=apnaweekend_com;user id=apnaweekend_com;password=apnaweekend@#1234;MultipleActiveResultSets=True;");
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                string str = "";
                SqlCommand cmd;
                if (status == "LTST3")
                {
                    str += @" exec glivebooks.dbo.crm_update_leadthread_makeinactive '" + threadID + "'";
                }
                else
                {
                    if (status_id != "0" && status_id != null)
                    {
                        str += ("exec glivebooks.[dbo].[crm_updateleadStatus] @WebsiteID = 3,@Leadthreadid='" + threadID + "',@ThreadStatusID='" + status + "' ,@InactiveReasonID='" + status_id + "' ,@WhyInactive='" + inactivestatus + "' ,@Targetconversiondate='" + Targetdate + "'");
                        //str += ("update [glivebooks].dbo.crm_lead_thread set ThreadStatusID='" + status + "',WhyInactive='" + inactivestatus + "',TargetConversionDate='" + Targetdate + "',InactiveReasonID='" + status_id + "' where LeadThreadID='" + threadID + "'");
                    }
                    else
                    {
                        str += ("exec glivebooks.[dbo].[crm_updateleadStatus] @WebsiteID = 3,@Leadthreadid='" + threadID + "',@ThreadStatusID='" + status + "' ,@InactiveReasonID='" + status_id + "' ,@WhyInactive='" + inactivestatus + "' ,@Targetconversiondate='" + Targetdate + "'");
                        //str += ("update [glivebooks].dbo.crm_lead_thread set ThreadStatusID='" + status + "',WhyInactive='" + inactivestatus + "',InactiveReasonID='" + status_id + "' where LeadThreadID='" + threadID + "'");
                    }
                }


                cmd = new SqlCommand(str, con);
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch (Exception ex)
            {
                con.Close();
            }

            return Json("success", JsonRequestBehavior.AllowGet);
        }
        public ActionResult sale_old_gold()
        {
            return View();
        }
        public ActionResult sale()
        {
            return View();
        }
        public ActionResult sale_homepickup()
        {
            return View();
        }
        public ActionResult buy_order()
        {
            return View();
        }
        public ActionResult sale_deliverGPC1()
        {
            return View();
        }
        public ActionResult buy_homepickup()
        {
            return View();
        }
        public ActionResult buy_deliverGPC()
        {
            return View();
        }
        public ActionResult buy_deliverGPC1()
        {
            return View();
        }
        public ActionResult deliver()
        {
            return View();
        }
        public ActionResult deliver_homepickup()
        {
            return View();
        }
        public ActionResult deliver_deliverGPC()
        {
            return View();
        }
        public ActionResult receive()
        {
            return View();
        }
        public ActionResult receive_homepickup()
        {
            return View();
        }
        public ActionResult receive_deliverGPC()
        {
            return View();
        }
        public ActionResult avail_loan()
        {
            return View();
        }
        public ActionResult Add_money()
        {
            return View();
        }
        public ActionResult Add_money_confirm()
        {
            return View();
        }
        public ActionResult request_money()
        {
            return View();
        }
        public ActionResult request_money_confirm()
        {
            return View();
        }
        public ActionResult convert_to_emi()
        {
            return View();
        }
        public ActionResult pay_money()
        {
            return View();
        }
        public ActionResult pay_step1_confirm()
        {
            return View();
        }
        public ActionResult pay_money_step2()
        {
            return View();
        }
        public ActionResult pay_money_step2_nextpage()
        {
            return View();
        }
        public ActionResult pay_money_step3()
        {
            return View();
        }
        public ActionResult pay_money_step3_nextpage()
        {
            return View();
        }
        public ActionResult pay_money_step3_nextpage_continue()
        {
            return View();
        }
        public ActionResult pay_money_step3_nextpage_continue1()
        {
            return View();
        }
        public ActionResult pay_money_step4()
        {
            return View();
        }
        public ActionResult pay_money_step4_add_party()
        {
            return View();
        }
        public ActionResult pay_money_step4_add_party1()
        {
            return View();
        }
        public ActionResult pay_money_step4_add_party_pin()
        {
            return View();
        }
        public ActionResult pay_money_step4_nextpage()
        {
            return View();
        }
        public ActionResult pay_money_step4_nextpage_continue()
        {
            return View();
        }
        public ActionResult pay_money_step4_nextpage_continue1()
        {
            return View();
        }

        public ActionResult projects(string applicant_id)
        {
            if (applicant_id != null && applicant_id != "")
            {
                _cookies.SetCookies((applicant_id), Oxyzenapplicant_id);
            }
            return View();
        }
        [HttpGet]
        public ActionResult Sharebutton()
        {
            var applicant_id = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id.ToString()));
            return Json(applicant_id, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Newproject(string Type, int? CityID, int? RegionID, int? LocalityID)
        {
            DataTable dt;
            dt = await cons.GetRecord("exec [show_NewProjectListapp] @Type='" + Type + "',@city='" + CityID + "',@region='',@locality=''");
            List<Project> list = new List<Project>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new Project() { Project_id = int.Parse(dt.Rows[i]["Project_id"].ToString()), ID = int.Parse(dt.Rows[i]["ID"].ToString()), Name = dt.Rows[i]["Name"].ToString(), Possession_Date = dt.Rows[i]["Possession_Date"].ToString(), district_name = dt.Rows[i]["district_name"].ToString(), Price_Caption = dt.Rows[i]["Price_Caption"].ToString(), Project_Logo = dt.Rows[i]["Project_Logo"].ToString(), locality_name = dt.Rows[i]["locality_name"].ToString(), Exclusive_Rights = dt.Rows[i]["Exclusive_Rights"].ToString(), Currency = dt.Rows[i]["Currency"].ToString().Replace("`", "<i class='fa fa-inr' aria-hidden='true' style='font-size:12px;'></i>") });
            }
            return View(list);
        }
        public async Task<ActionResult> Projectsubtype()
        {
            DataTable dt;
            dt = await cons.GetRecord("exec show_projectsubtypesweb");
            List<ProjectSubtypes> list = new List<ProjectSubtypes>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new ProjectSubtypes() { Project_subtypeid = int.Parse(dt.Rows[i]["Project_subtypeid"].ToString()), Sub_Type_Name = dt.Rows[i]["Sub_Type_Name"].ToString(), Sub_Type_Image = dt.Rows[i]["Sub_Type_Image"].ToString(), Project_Typeid = int.Parse(dt.Rows[i]["Project_Typeid"].ToString()) });
            }
            return View(list);
        }
        public async Task<ActionResult> TrendingProjects(string Type, int? CityID, int? RegionID, int? LocalityID)
        {
            DataTable dt;
            dt = await cons.GetRecord("exec [show_NewProjectListapp] @Type='" + Type + "',@city='" + CityID + "',@region='',@locality=''");
            List<Project> list = new List<Project>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new Project() { Project_id = int.Parse(dt.Rows[i]["Project_id"].ToString()), ID = int.Parse(dt.Rows[i]["ID"].ToString()), Name = dt.Rows[i]["Name"].ToString(), Possession_Date = dt.Rows[i]["Possession_Date"].ToString(), district_name = dt.Rows[i]["district_name"].ToString(), Price_Caption = dt.Rows[i]["Price_Caption"].ToString(), Project_Logo = dt.Rows[i]["Project_Logo"].ToString(), locality_name = dt.Rows[i]["locality_name"].ToString(), Exclusive_Rights = dt.Rows[i]["Exclusive_Rights"].ToString(), devloper_name = dt.Rows[i]["devloper_name"].ToString(), Bhk_Caption = dt.Rows[i]["Bhk_Caption"].ToString(), Value_Range = dt.Rows[i]["Value_Range"].ToString(), Currency = dt.Rows[i]["Currency"].ToString().Replace("`", "<i class='fa fa-inr' aria-hidden='true' style='font-size:12px;'></i>") });
            }
            return View(list);
        }

        public async Task<ActionResult> TopLocalities(string CityID, string RegionID)
        {

            DataTable dt;
            dt = await cons.GetRecord("exec showlocalityapp @city_id='" + CityID + "',@region_id='" + RegionID + "'");
            List<TrendingLocalities> list = new List<TrendingLocalities>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                list.Add(new TrendingLocalities() { Locality_id = int.Parse(dt.Rows[i]["Locality_id"].ToString()), total_projects = int.Parse(dt.Rows[i]["total_projects"].ToString()), locality_name = dt.Rows[i]["locality_name"].ToString() });
            }
            return View(list);

        }
        public ActionResult listingpage(string Project_Type, string Project_Subtype, string Search_ID, string Search_Type, string searchhome, string Locality_id, string City_id, string Min_Area, string Max_Area, string Basic_Config_Name, string Min_Value, string Max_Value, string No_of_Bedrooms, string No_of_Toilets)
        {

            DataSet dt = cons.GetRecordWithDataset("exec bindlistingprojectapp @Project_Typeid='" + Project_Type + "',@Project_subtypeid='" + Project_Subtype + "',@search_id='" + Search_ID + "',@search_type='" + Search_Type + "',@searchhome='" + searchhome + "',@Locality_id='" + Locality_id + "',@City_id='" + City_id + "',@Min_Area='" + Min_Area + "',@Max_Area='" + Max_Area + "',@Basic_Config_Name='" + Basic_Config_Name + "',@Min_Value='" + Min_Value + "',@Max_Value='" + Max_Value + "',@No_of_Bedrooms='" + No_of_Bedrooms + "',@No_of_Toilets='" + No_of_Toilets + "'");
            PropertyDetail list = new PropertyDetail();
            List<Projectimages> _images = new List<Projectimages>();
            List<Project> _Project = new List<Project>();
            List<ConfigurationDetail> list2 = new List<ConfigurationDetail>();
            List<projectCount> list3 = new List<projectCount>();
            if (dt.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
                {
                    _Project.Add(new Project() { Exclusive_Rights = dt.Tables[0].Rows[i]["Exclusive_Rights"].ToString(), Project_id = int.Parse(dt.Tables[0].Rows[i]["Project_id"].ToString()), Name = dt.Tables[0].Rows[i]["Name"].ToString(), locality_name = dt.Tables[0].Rows[i]["locality_name"].ToString(), region_name = dt.Tables[0].Rows[i]["region_name"].ToString(), Minprice = dt.Tables[0].Rows[i]["Minprice"].ToString(), Maxprice = dt.Tables[0].Rows[i]["Maxprice"].ToString() });

                }
                list._PropertyDetail = _Project;
                for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
                {
                    _images.Add(new Projectimages() { Project_id = int.Parse(dt.Tables[1].Rows[i]["Project_id"].ToString()), Img_Path = dt.Tables[1].Rows[i]["Img_Path"].ToString() });
                }
                for (int i = 0; i < dt.Tables[2].Rows.Count; i++)
                {
                    list2.Add(new ConfigurationDetail() { Project_Id = int.Parse(dt.Tables[2].Rows[i]["Project_Id"].ToString()), BHK = dt.Tables[2].Rows[i]["BHK"].ToString(), Area = dt.Tables[2].Rows[i]["Area"].ToString(), Price = dt.Tables[2].Rows[i]["Price"].ToString(), MinpriceIcon = dt.Tables[2].Rows[i]["MinpriceIcon"].ToString(), MaxpriceIcon = dt.Tables[2].Rows[i]["MaxpriceIcon"].ToString(), Minprice = dt.Tables[2].Rows[i]["Minprice"].ToString(), Maxprice = dt.Tables[2].Rows[i]["Maxprice"].ToString() });
                }

                for (int i = 0; i < dt.Tables[3].Rows.Count; i++)
                {
                    list3.Add(new projectCount() { project_count = int.Parse(dt.Tables[3].Rows[i]["project_count"].ToString()) });
                }

            }
            list._Projectimages = _images;
            list._ConfigurationDetail = list2;
            list._projectCount = list3;
            return View(list);
        }

        public ActionResult _Search(string Project_Type, string Project_Subtype, string Search_ID, string Search_Type, string searchhome, string Locality_id, string City_id, string Min_Area, string Max_Area, string HousingUnit_ConfigID, string Min_Value, string Max_Value, string No_of_Bedrooms, string No_of_Toilets)
        {
            DataSet dt = cons.GetRecordWithDataset("exec bindlistingprojectapp @Project_Typeid='" + Project_Type + "',@Project_subtypeid='" + Project_Subtype + "',@search_id='" + Search_ID + "',@search_type='" + Search_Type + "',@searchhome='" + searchhome + "',@Locality_id='" + Locality_id + "',@City_id='" + City_id + "',@Min_Area='" + Min_Area + "',@Max_Area='" + Max_Area + "',@HousingUnit_ConfigID='" + HousingUnit_ConfigID + "',@Min_Value='" + Min_Value + "',@Max_Value='" + Max_Value + "',@No_of_Bedrooms='" + No_of_Bedrooms + "',@No_of_Toilets='" + No_of_Toilets + "'");
            PropertyDetail list = new PropertyDetail();
            List<Projectimages> _images = new List<Projectimages>();
            List<Project> _Project = new List<Project>();
            List<ConfigurationDetail> list2 = new List<ConfigurationDetail>();
            if (dt.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
                {
                    _Project.Add(new Project() { Exclusive_Rights = dt.Tables[0].Rows[i]["Exclusive_Rights"].ToString(), Project_id = int.Parse(dt.Tables[0].Rows[i]["Project_id"].ToString()), Name = dt.Tables[0].Rows[i]["Name"].ToString(), locality_name = dt.Tables[0].Rows[i]["locality_name"].ToString(), region_name = dt.Tables[0].Rows[i]["region_name"].ToString(), Minprice = dt.Tables[0].Rows[i]["Minprice"].ToString(), Maxprice = dt.Tables[0].Rows[i]["Maxprice"].ToString() });

                }
                list._PropertyDetail = _Project;
                for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
                {
                    _images.Add(new Projectimages() { Project_id = int.Parse(dt.Tables[1].Rows[i]["Project_id"].ToString()), Img_Path = dt.Tables[1].Rows[i]["Img_Path"].ToString() });
                }
                for (int i = 0; i < dt.Tables[2].Rows.Count; i++)
                {
                    list2.Add(new ConfigurationDetail() { Project_Id = int.Parse(dt.Tables[2].Rows[i]["Project_Id"].ToString()), BHK = dt.Tables[2].Rows[i]["BHK"].ToString(), Area = dt.Tables[2].Rows[i]["Area"].ToString(), Price = dt.Tables[2].Rows[i]["Price"].ToString(), MinpriceIcon = dt.Tables[2].Rows[i]["MinpriceIcon"].ToString(), MaxpriceIcon = dt.Tables[2].Rows[i]["MaxpriceIcon"].ToString(), Minprice = dt.Tables[2].Rows[i]["Minprice"].ToString(), Maxprice = dt.Tables[2].Rows[i]["Maxprice"].ToString() });
                }

            }
            list._Projectimages = _images;
            list._ConfigurationDetail = list2;
            return PartialView("_Search", list);
        }


        public ActionResult filter()
        {
            FilterModel _FilterModel = new FilterModel();
            DataSet dt;
            dt = cons.GetRecordWithDataset(" exec filter_bind");
            List<bhknames> list = new List<bhknames>();
            for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
            {
                list.Add(new bhknames { Basic_Config_Name = dt.Tables[0].Rows[i]["Basic_Config_Name"].ToString(), HousingUnit_ConfigID = dt.Tables[0].Rows[i]["HousingUnit_ConfigID"].ToString() });
            }
            _FilterModel._bhknames = list;

            List<project_subtype> list1 = new List<project_subtype>();
            for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
            {
                list1.Add(new project_subtype { Sub_Type_Name = dt.Tables[1].Rows[i]["Sub_Type_Name"].ToString(), Project_subtypeid = dt.Tables[1].Rows[i]["Project_subtypeid"].ToString() });
            }
            _FilterModel._project_subtype = list1;

            dt = cons.GetRecordWithDataset("exec minpricerange_filter");
            for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
            {
                _FilterModel.MinPriceList.Add(new SelectListItem() { Text = dt.Tables[0].Rows[i]["Name"].ToString(), Value = dt.Tables[0].Rows[i]["value"].ToString() });


                var min_price_vertical = new MinPrice()
                {
                    value = decimal.Parse(dt.Tables[0].Rows[i]["value"].ToString()),
                    Name = dt.Tables[0].Rows[i]["Name"].ToString()
                };

                _FilterModel.MinPrice.Add(min_price_vertical);
            };

            dt = cons.GetRecordWithDataset("exec maxpricerange_filter @value='0'");
            for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
            {
                _FilterModel.MaxPriceList.Add(new SelectListItem() { Text = dt.Tables[0].Rows[i]["Name"].ToString(), Value = dt.Tables[0].Rows[i]["value"].ToString() });

                var max_price_vertical = new MaxPriceminbasis()
                {
                    value = decimal.Parse(dt.Tables[0].Rows[i]["value"].ToString()),
                    Name = dt.Tables[0].Rows[i]["Name"].ToString()
                };

                _FilterModel.MaxPrice.Add(max_price_vertical);
            };

            dt = cons.GetRecordWithDataset("exec minarearange_filter");
            for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
            {
                _FilterModel.MinAreaList.Add(new SelectListItem() { Text = dt.Tables[0].Rows[i]["Name"].ToString(), Value = dt.Tables[0].Rows[i]["area"].ToString() });

                var Min_area = new Minarea()
                {
                    area = decimal.Parse(dt.Tables[0].Rows[i]["area"].ToString()),
                    Name = dt.Tables[0].Rows[i]["Name"].ToString()
                };

                _FilterModel.Minarea.Add(Min_area);
            };

            dt = cons.GetRecordWithDataset("exec maxarearange_filter @value='0'");
            for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
            {
                _FilterModel.MaxAreaList.Add(new SelectListItem() { Text = dt.Tables[0].Rows[i]["Name"].ToString(), Value = dt.Tables[0].Rows[i]["area"].ToString() });

                var max_area = new MaxareaMinbase()
                {
                    area = decimal.Parse(dt.Tables[0].Rows[i]["area"].ToString()),
                    Name = dt.Tables[0].Rows[i]["Name"].ToString()
                };

                _FilterModel.maxarea.Add(max_area);
            };

            dt = cons.GetRecordWithDataset("exec locality_filter");
            for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
            {
                _FilterModel.Localityselect.Add(new SelectListItem() { Text = dt.Tables[0].Rows[i]["locality_name"].ToString(), Value = dt.Tables[0].Rows[i]["locality_id"].ToString() });

                var Localitylist = new Localitylist()
                {
                    locality_id = int.Parse(dt.Tables[0].Rows[i]["locality_id"].ToString()),
                    locality_name = dt.Tables[0].Rows[i]["locality_name"].ToString()
                };

                _FilterModel.locality_list.Add(Localitylist);
            };


            return View(_FilterModel);
        }

        public async Task<ActionResult> maxpricerange(string minval)
        {
            DataTable dtmaxprice = await cons.GetRecord(" exec show_maxpricerange_website @value='" + minval + "'");
            List<MaxPriceminbasis> list = new List<MaxPriceminbasis>();
            for (int m = 0; m < dtmaxprice.Rows.Count; m++)
            {
                list.Add(new MaxPriceminbasis() { value = decimal.Parse(dtmaxprice.Rows[m]["value"].ToString()), Name = dtmaxprice.Rows[m]["Name"].ToString() });
            };
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> maxarearange(string minvalarea)
        {
            DataTable dtmaxarea = await cons.GetRecord(" exec show_maxarearange_website @value='" + minvalarea + "'");
            List<MaxareaMinbase> list = new List<MaxareaMinbase>();
            for (int m = 0; m < dtmaxarea.Rows.Count; m++)
            {
                list.Add(new MaxareaMinbase() { area = decimal.Parse(dtmaxarea.Rows[m]["area"].ToString()), Name = dtmaxarea.Rows[m]["Name"].ToString() });
            };
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public ActionResult RetrivesearchList(string Keyword, string CityID, string RegionID, string LocalityId)
        {
            var entity = _searchfilter.RetrivesearchList(Keyword, CityID, RegionID, LocalityId);
            return Json(entity, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> SingleProperty(int? Project_id, string SimilarProperty)
        {
            var applicant_id = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id.ToString()));

            SingleProperty singlepropertydetail = new SingleProperty();
            DataTable dtpropertydetail = await cons.GetRecord("exec show_project_singlepage  @project_id='" + Project_id + "'");

            if (dtpropertydetail.Rows.Count > 0)
            {
                singlepropertydetail.Project_id = int.Parse(dtpropertydetail.Rows[0]["Project_id"].ToString());
                singlepropertydetail.Name = dtpropertydetail.Rows[0]["Name"].ToString();
                singlepropertydetail.devloper_name = dtpropertydetail.Rows[0]["devloper_name"].ToString();
                singlepropertydetail.currency = dtpropertydetail.Rows[0]["currency"].ToString().Replace("`", "<i class='fa fa-inr' aria-hidden='true' style='font-size:16px;'></i>");
                singlepropertydetail.Price_Caption = dtpropertydetail.Rows[0]["Price_Caption"].ToString();
                singlepropertydetail.basepriceper = dtpropertydetail.Rows[0]["basepriceper"].ToString();
                singlepropertydetail.Possession_Date = dtpropertydetail.Rows[0]["Possession_Date"].ToString();
                singlepropertydetail.Launch_Date = dtpropertydetail.Rows[0]["Launch_Date"].ToString();
                singlepropertydetail.Short_Desc = dtpropertydetail.Rows[0]["Short_Desc"].ToString();
                singlepropertydetail.description = dtpropertydetail.Rows[0]["description"].ToString();
                singlepropertydetail.developer_logo = dtpropertydetail.Rows[0]["developer_logo"].ToString();
                singlepropertydetail.developer_Establishment_year = dtpropertydetail.Rows[0]["developer_Establishment_year"].ToString();
                singlepropertydetail.developer_HTML_Description = dtpropertydetail.Rows[0]["developer_HTML_Description"].ToString();
                singlepropertydetail.Total_projects = int.Parse(dtpropertydetail.Rows[0]["Total_projects"].ToString());
                singlepropertydetail.Project_Logo = dtpropertydetail.Rows[0]["Project_Logo"].ToString();
                singlepropertydetail.Site_Address = dtpropertydetail.Rows[0]["Site_Address"].ToString();
                singlepropertydetail.Rera_URL = dtpropertydetail.Rows[0]["Rera_URL"].ToString();
                singlepropertydetail.Rera_State_Name = dtpropertydetail.Rows[0]["Rera_State_Name"].ToString();
                singlepropertydetail.Rera_Registration_Number = dtpropertydetail.Rows[0]["Rera_Registration_Number"].ToString();
                singlepropertydetail.ProjectPhaseDescription = dtpropertydetail.Rows[0]["ProjectPhaseDescription"].ToString();
                singlepropertydetail.Website = dtpropertydetail.Rows[0]["Website"].ToString();
                singlepropertydetail.reracount = int.Parse(dtpropertydetail.Rows[0]["reracount"].ToString());

            }
            DataTable dt_applicant_details = await cons.GetRecord("exec ode.dbo.show_applicant_formdetails  @applicant_id='" + applicant_id + "'");
            if (dt_applicant_details.Rows.Count > 0)
            {
                singlepropertydetail.mobile = dt_applicant_details.Rows[0]["mobile"].ToString();
                singlepropertydetail.full_name = dt_applicant_details.Rows[0]["full_name"].ToString();
                singlepropertydetail.email = dt_applicant_details.Rows[0]["email"].ToString();
            }

            return View(singlepropertydetail);
        }

        public ActionResult SimilarProperties(int project_id, string SimilarProperties)
        {
            DataSet dt;
            dt = cons.GetRecordWithDataset("exec bindsimilarprojectssinglepage '" + project_id + "'");
            List<SingleProperty> list3 = new List<SingleProperty>();
            if (dt.Tables[0].Rows.Count > 0)
            {
                for (int j = 0; j < dt.Tables[0].Rows.Count; j++)
                {
                    list3.Add(new SingleProperty { Exclusive_Rights = dt.Tables[0].Rows[j]["Exclusive_Rights"].ToString(), devloper_name = dt.Tables[0].Rows[j]["devloper_name"].ToString(), locality_name = dt.Tables[0].Rows[j]["locality_name"].ToString(), district_name = dt.Tables[0].Rows[j]["district_name"].ToString(), Bhk_Caption = dt.Tables[0].Rows[j]["Bhk_Caption"].ToString(), Price_Caption = dt.Tables[0].Rows[j]["Price_Caption"].ToString(), Name = dt.Tables[0].Rows[j]["Name"].ToString(), price = dt.Tables[0].Rows[j]["price"].ToString(), Project_Logo = dt.Tables[0].Rows[j]["Project_Logo"].ToString(), Project_id = int.Parse(dt.Tables[0].Rows[j]["Project_id"].ToString()), currency = dt.Tables[0].Rows[j]["currency"].ToString().Replace("`", "<i class='fa fa-inr' aria-hidden='true' style='font-size:16px;'></i>") });
                }
            }
            return View(list3);
        }

        public ActionResult ProjectCategory(int project_id)
        {
            AddCategorytype _AddCategorytype = new AddCategorytype();
            DataSet dt1 = cons.GetRecordWithDataset("exec show_category @Project_id='" + project_id + "',@Features_catid=1");
            List<Features_subtype> list3 = new List<Features_subtype>();
            for (int i = 0; i < dt1.Tables[0].Rows.Count; i++)
            {
                list3.Add(new Features_subtype { feature_subtypeid = int.Parse(dt1.Tables[0].Rows[i]["feature_subtypeid"].ToString()), Feature_typeid = int.Parse(dt1.Tables[0].Rows[i]["Feature_typeid"].ToString()), name = dt1.Tables[0].Rows[i]["name"].ToString(), icon_path = dt1.Tables[0].Rows[i]["icon_path"].ToString() });
            }
            _AddCategorytype._Features_subtype = list3;

            List<Features_type> list4 = new List<Features_type>();
            for (int i = 0; i < dt1.Tables[1].Rows.Count; i++)
            {
                list4.Add(new Features_type { feature_icon_path = dt1.Tables[1].Rows[i]["feature_icon_path"].ToString(), Feature_typeid = int.Parse(dt1.Tables[1].Rows[i]["Feature_typeid"].ToString()), Name = dt1.Tables[1].Rows[i]["Name"].ToString(), Features_catid = int.Parse(dt1.Tables[1].Rows[i]["Features_catid"].ToString()), Featurescount = int.Parse(dt1.Tables[1].Rows[i]["Featurescount"].ToString()) });
            }
            _AddCategorytype._Features_type = list4;

            List<Features_Category> list5 = new List<Features_Category>();
            for (int i = 0; i < dt1.Tables[2].Rows.Count; i++)
            {
                list5.Add(new Features_Category { Features_catid = int.Parse(dt1.Tables[2].Rows[i]["Features_catid"].ToString()), Category_Name = dt1.Tables[2].Rows[i]["Category_Name"].ToString() });
            }
            _AddCategorytype._Features_Category = list5;

            return View(_AddCategorytype);
        }

        public ActionResult Configuration(int project_id)
        {

            AddConfi _AddConfig = new AddConfi();

            DataSet da = new DataSet();
            da = cons.GetRecordWithDataset("exec configuration_bind @project_id='" + project_id + "'; exec config_bankoffer_bind @project_id='" + project_id + "'");
            List<configuration_bind1> list = new List<configuration_bind1>();
            if (da.Tables[0].Rows.Count > 0)
            {
                for (int j = 0; j < da.Tables[0].Rows.Count; j++)
                {

                    list.Add(new configuration_bind1() { project_id = int.Parse(da.Tables[0].Rows[j]["project_id"].ToString()), bankcount = int.Parse(da.Tables[0].Rows[j]["bankcount"].ToString()), Basic_Config_Name = da.Tables[0].Rows[j]["Basic_Config_Name"].ToString() });
                }
            }
            _AddConfig._configuration_bind1 = list;

            List<configuration_bind2> list1 = new List<configuration_bind2>();
            if (da.Tables[1].Rows.Count > 0)
            {
                for (int j = 0; j < da.Tables[1].Rows.Count; j++)
                {

                    list1.Add(new configuration_bind2() {
                        AllInclusivePrice = da.Tables[1].Rows[j]["AllInclusivePrice"].ToString(),
                        Image_2d = da.Tables[1].Rows[j]["Image_2d"].ToString(),
                        Image_3d = da.Tables[1].Rows[j]["Image_3d"].ToString(),
                        Unit_id1 = da.Tables[1].Rows[j]["Unit_id1"].ToString(),
                        Basic_Config_Name = da.Tables[1].Rows[j]["Basic_Config_Name"].ToString(),
                        salable_area = da.Tables[1].Rows[j]["salable_area"].ToString(),
                        carpet_area = da.Tables[1].Rows[j]["carpet_area"].ToString(),
                        basic_value = da.Tables[1].Rows[j]["basic_value"].ToString(),
                        bankcount = int.Parse(da.Tables[1].Rows[j]["bankcount"].ToString()),
                        Currency = da.Tables[1].Rows[j]["Currency"].ToString().Replace("`", "<i class='fa fa-inr' aria-hidden='true' style='font-size:16px;'></i>") });
                }

            }
            _AddConfig._configuration_bind2 = list1;

            List<Banks> list2 = new List<Banks>();
            if (da.Tables[2].Rows.Count > 0)
            {
                for (int j = 0; j < da.Tables[2].Rows.Count; j++)
                {
                    list2.Add(new Banks() { Basic_Config_Name = da.Tables[2].Rows[j]["Basic_Config_Name"].ToString(), logo = da.Tables[2].Rows[j]["logo"].ToString(), EMI = da.Tables[2].Rows[j]["EMI"].ToString(), DownPayment = da.Tables[2].Rows[j]["DownPayment"].ToString(), Noofyears = da.Tables[2].Rows[j]["Noofyears"].ToString(), Scheme_Name = da.Tables[2].Rows[j]["Scheme_Name"].ToString(), Interest_Rate_General = da.Tables[2].Rows[j]["Interest_Rate_General"].ToString(), interest_type = da.Tables[2].Rows[j]["interest_type"].ToString(), LoanAmount = da.Tables[2].Rows[j]["LoanAmount"].ToString(), FI_ID = da.Tables[2].Rows[j]["FI_ID"].ToString(), Currency = da.Tables[2].Rows[j]["Currency"].ToString().Replace("`", "<i class='fa fa-inr' aria-hidden='true' style='font-size:12px;'></i>") });
                }
            }
            _AddConfig._Banks = list2;

            return View(_AddConfig);
        }

        public ActionResult enquiry(int project_id)
        {

            Addenquiry _Addenquiry = new Addenquiry();

            DataSet da = new DataSet();
            da = cons.GetRecordWithDataset("exec enquiry_namebind @project_id='" + project_id + "'");
            List<enquiry> list = new List<enquiry>();
            if (da.Tables[0].Rows.Count > 0)
            {
                for (int j = 0; j < da.Tables[0].Rows.Count; j++)
                {

                    list.Add(new enquiry() { Basic_Config_Name = da.Tables[0].Rows[j]["Basic_Config_Name"].ToString() });
                }
            }
            _Addenquiry._enquiry = list;
            return View(_Addenquiry);
        }

        public ActionResult view_layout(int project_id, string Basic_Config_Name)
        {
            Addviewlayout _Addviewlayout = new Addviewlayout();

            DataSet da = new DataSet();
            da = cons.GetRecordWithDataset("exec viewlayout_bind1 @project_id='" + project_id + "',@Basic_Config_Name='All'; exec bankoffer_bind @project_id='" + project_id + "'");
            List<viewlayout_configuration> list = new List<viewlayout_configuration>();
            if (da.Tables[0].Rows.Count > 0)
            {
                for (int j = 0; j < da.Tables[0].Rows.Count; j++)
                {

                    list.Add(new viewlayout_configuration() { project_id = int.Parse(da.Tables[0].Rows[j]["project_id"].ToString()), bankcount = int.Parse(da.Tables[0].Rows[j]["bankcount"].ToString()), Basic_Config_Name = da.Tables[0].Rows[j]["Basic_Config_Name"].ToString() });
                }
            }
            _Addviewlayout._viewlayout_configuration = list;

            List<Viewlayout_SalableArea> list1 = new List<Viewlayout_SalableArea>();
            if (da.Tables[1].Rows.Count > 0)
            {
                for (int j = 0; j < da.Tables[1].Rows.Count; j++)
                {

                    list1.Add(new Viewlayout_SalableArea() { Loading = da.Tables[1].Rows[j]["Loading"].ToString(), Description = da.Tables[1].Rows[j]["Description"].ToString(), CARPET_AREA_RERA = da.Tables[1].Rows[j]["CARPET_AREA_RERA"].ToString(), AllInclusivePrice = da.Tables[1].Rows[j]["AllInclusivePrice"].ToString(), Image_2d = da.Tables[1].Rows[j]["Image_2d"].ToString(), Image_3d = da.Tables[1].Rows[j]["Image_3d"].ToString(), Unit_id1 = da.Tables[1].Rows[j]["Unit_id1"].ToString(), Basic_Config_Name = da.Tables[1].Rows[j]["Basic_Config_Name"].ToString(), Salable_Area = da.Tables[1].Rows[j]["Salable_Area"].ToString(), Carpet_Area = da.Tables[1].Rows[j]["Carpet_Area"].ToString(), basic_value = da.Tables[1].Rows[j]["basic_value"].ToString(), Currency = da.Tables[1].Rows[j]["Currency"].ToString().Replace("`", "<i class='fa fa-inr' aria-hidden='true' style='font-size:16px;'></i>") });
                }

            }
            _Addviewlayout._Viewlayout_SalableArea = list1;

            List<Viewlayout_Banks> list2 = new List<Viewlayout_Banks>();
            if (da.Tables[2].Rows.Count > 0)
            {
                for (int j = 0; j < da.Tables[2].Rows.Count; j++)
                {
                    list2.Add(new Viewlayout_Banks() { logo = da.Tables[2].Rows[j]["logo"].ToString(), EMI = da.Tables[2].Rows[j]["EMI"].ToString(), DownPayment = da.Tables[2].Rows[j]["DownPayment"].ToString(), Noofyears = da.Tables[2].Rows[j]["Noofyears"].ToString(), Scheme_Name = da.Tables[2].Rows[j]["Scheme_Name"].ToString(), Interest_Rate_General = da.Tables[2].Rows[j]["Interest_Rate_General"].ToString(), interest_type = da.Tables[2].Rows[j]["interest_type"].ToString(), LoanAmount = da.Tables[2].Rows[j]["LoanAmount"].ToString(), FI_ID = da.Tables[2].Rows[j]["FI_ID"].ToString(), Currency = da.Tables[2].Rows[j]["Currency"].ToString().Replace("`", "<i class='fa fa-inr' aria-hidden='true' style='font-size:12px;'></i>") });
                }
            }
            _Addviewlayout._Viewlayout_Banks = list2;

            return View(_Addviewlayout);

        }

        public ActionResult _Partialview_layout(int project_id, string Basic_Config_Name)
        {
            Addviewlayout _Addviewlayout = new Addviewlayout();

            DataSet da = new DataSet();
            da = cons.GetRecordWithDataset("exec viewlayout_bind1 @project_id='" + project_id + "',@Basic_Config_Name='" + Basic_Config_Name + "'; exec bankoffer_bind @project_id='" + project_id + "'");
            List<viewlayout_configuration> list = new List<viewlayout_configuration>();
            if (da.Tables[0].Rows.Count > 0)
            {
                for (int j = 0; j < da.Tables[0].Rows.Count; j++)
                {

                    list.Add(new viewlayout_configuration() { project_id = int.Parse(da.Tables[0].Rows[j]["project_id"].ToString()), bankcount = int.Parse(da.Tables[0].Rows[j]["bankcount"].ToString()), Basic_Config_Name = da.Tables[0].Rows[j]["Basic_Config_Name"].ToString() });
                }
            }
            _Addviewlayout._viewlayout_configuration = list;

            List<Viewlayout_SalableArea> list1 = new List<Viewlayout_SalableArea>();
            if (da.Tables[1].Rows.Count > 0)
            {
                for (int j = 0; j < da.Tables[1].Rows.Count; j++)
                {

                    list1.Add(new Viewlayout_SalableArea() { Loading = da.Tables[1].Rows[j]["Loading"].ToString(), Description = da.Tables[1].Rows[j]["Description"].ToString(), CARPET_AREA_RERA = da.Tables[1].Rows[j]["CARPET_AREA_RERA"].ToString(), AllInclusivePrice = da.Tables[1].Rows[j]["AllInclusivePrice"].ToString(), Image_2d = da.Tables[1].Rows[j]["Image_2d"].ToString(), Image_3d = da.Tables[1].Rows[j]["Image_3d"].ToString(), Unit_id1 = da.Tables[1].Rows[j]["Unit_id1"].ToString(), Basic_Config_Name = da.Tables[1].Rows[j]["Basic_Config_Name"].ToString(), Salable_Area = da.Tables[1].Rows[j]["Salable_Area"].ToString(), Carpet_Area = da.Tables[1].Rows[j]["Carpet_Area"].ToString(), basic_value = da.Tables[1].Rows[j]["basic_value"].ToString(), Currency = da.Tables[1].Rows[j]["Currency"].ToString().Replace("`", "<i class='fa fa-inr' aria-hidden='true' style='font-size:16px;'></i>") });
                }

            }
            _Addviewlayout._Viewlayout_SalableArea = list1;

            List<Viewlayout_Banks> list2 = new List<Viewlayout_Banks>();
            if (da.Tables[2].Rows.Count > 0)
            {
                for (int j = 0; j < da.Tables[2].Rows.Count; j++)
                {
                    list2.Add(new Viewlayout_Banks() { logo = da.Tables[2].Rows[j]["logo"].ToString(), EMI = da.Tables[2].Rows[j]["EMI"].ToString(), DownPayment = da.Tables[2].Rows[j]["DownPayment"].ToString(), Noofyears = da.Tables[2].Rows[j]["Noofyears"].ToString(), Scheme_Name = da.Tables[2].Rows[j]["Scheme_Name"].ToString(), Interest_Rate_General = da.Tables[2].Rows[j]["Interest_Rate_General"].ToString(), interest_type = da.Tables[2].Rows[j]["interest_type"].ToString(), LoanAmount = da.Tables[2].Rows[j]["LoanAmount"].ToString(), FI_ID = da.Tables[2].Rows[j]["FI_ID"].ToString(), Currency = da.Tables[2].Rows[j]["Currency"].ToString().Replace("`", "<i class='fa fa-inr' aria-hidden='true' style='font-size:12px;'></i>") });
                }
            }
            _Addviewlayout._Viewlayout_Banks = list2;

            return PartialView("_Partialview_layout", _Addviewlayout);

        }
        /// <summary>
        /// /////////////////////////////////////*******************************************////////////////////////////
        /// </summary>
        /// <returns></returns>
        public ActionResult test()
        {
            testdropdown _testdropdown = new testdropdown();
            DataSet ds = new DataSet();
            ds = cons.GetRecordWithDataset("select * from projects");
            List<testdropdown> test = new List<testdropdown>();
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                testdropdown testobject = new testdropdown();
                testobject.project_id = int.Parse(ds.Tables[0].Rows[i]["project_id"].ToString());
                testobject.region_id = ds.Tables[0].Rows[i]["region_id"].ToString();
                testobject.Name = ds.Tables[0].Rows[i]["Name"].ToString();
                test.Add(testobject);
            }
            _testdropdown.testdrop = test;

            ds = cons.GetRecordWithDataset("select * from projects");
            List<testdropdown> test1 = new List<testdropdown>();
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                testdropdown testobject1 = new testdropdown();
                testobject1.project_id = int.Parse(ds.Tables[0].Rows[i]["project_id"].ToString());
                testobject1.region_id = ds.Tables[0].Rows[i]["region_id"].ToString();
                testobject1.Name = ds.Tables[0].Rows[i]["Name"].ToString();
                test1.Add(testobject1);
            }
            _testdropdown.testdrop = test1;

            return View(_testdropdown);
        }
        //////////////////************************************/////////////////////////////////////////////


        public ActionResult DisplayImageBanner(int? Project_id, string SimilarProperty)
        {
            var applicant_id = "";
            try
            {
                applicant_id = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id.ToString()));
            } catch
            {
                applicant_id = null;
            }
            Adddispalyimagebanner _Adddispalyimagebanner = new Adddispalyimagebanner();
            DataSet dt;
            dt = cons.GetRecordWithDataset("exec show_projectBanner '" + Project_id + "'");
            List<dispalyimagebanner> list = new List<dispalyimagebanner>();
            if (dt.Tables[0].Rows.Count > 0)
            {
                for (int j = 0; j < dt.Tables[0].Rows.Count; j++)
                {
                    list.Add(new dispalyimagebanner { Img_Path = dt.Tables[0].Rows[j]["img_path"].ToString() });
                }
            }

            DataSet dt1;
            if (applicant_id != null)
            {


                dt1 = cons.GetRecordWithDataset("exec ode.dbo.GetAllWishList '" + applicant_id + "', '" + Project_id + "', '3'");
                List<Show_Wishlists> list1 = new List<Show_Wishlists>();
                if (dt1.Tables[0].Rows.Count > 0)
                {
                    for (int j = 0; j < dt1.Tables[0].Rows.Count; j++)
                    {
                        list1.Add(new Show_Wishlists
                        {
                            WishlistName = dt1.Tables[0].Rows[j]["WishlistName"].ToString(),
                            WishlistNameID = dt1.Tables[0].Rows[j]["WishlistNameID"].ToString(),
                            WishlistID = dt1.Tables[0].Rows[j]["WishlistID"].ToString()
                        });
                    }
                }
                _Adddispalyimagebanner._Show_Wishlists = list1;
                DataSet dt3;
                dt3 = cons.GetRecordWithDataset("exec ode.dbo.show_applicant_formdetails  @applicant_id='" + applicant_id + "'");
                List<SingleProperty> list3 = new List<SingleProperty>();
                if (dt3.Tables[0].Rows.Count > 0)
                {
                    for (int j = 0; j < dt3.Tables[0].Rows.Count; j++)
                    {
                        list3.Add(new SingleProperty
                        {
                            profile_pic = dt3.Tables[0].Rows[j]["profile_pic"].ToString()
                        });
                    }
                }
                _Adddispalyimagebanner._profilepic = list3;
            }

            DataSet dt2;
            dt2 = cons.GetRecordWithDataset("exec show_project_singlepage @project_id='" + Project_id + "'");
            List<SingleProperty> list2 = new List<SingleProperty>();
            if (dt2.Tables[0].Rows.Count > 0)
            {
                for (int j = 0; j < dt2.Tables[0].Rows.Count; j++)
                {
                    list2.Add(new SingleProperty
                    {
                        Name = dt2.Tables[0].Rows[j]["Name"].ToString(),
                        devloper_name = dt2.Tables[0].Rows[j]["devloper_name"].ToString(),
                        locality_name = dt2.Tables[0].Rows[j]["locality_name"].ToString(),
                        Project_Logo = dt2.Tables[0].Rows[j]["Project_Logo"].ToString()
                    });
                }
            }


            _Adddispalyimagebanner._dispalyimagebanner = list;

            _Adddispalyimagebanner._SingleProperty = list2;

            return View(_Adddispalyimagebanner);
        }

        public ActionResult _PartialDisplayImageBanner(int? Project_id, string SimilarProperty)
        {
            var applicant_id = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id.ToString()));

            Adddispalyimagebanner _Adddispalyimagebanner = new Adddispalyimagebanner();


            DataSet dt1;
            dt1 = cons.GetRecordWithDataset("exec ode.dbo.GetAllWishList '" + applicant_id + "', '" + Project_id + "', '3'");
            List<Show_Wishlists> list1 = new List<Show_Wishlists>();
            if (dt1.Tables[0].Rows.Count > 0)
            {
                for (int j = 0; j < dt1.Tables[0].Rows.Count; j++)
                {
                    list1.Add(new Show_Wishlists
                    {
                        WishlistName = dt1.Tables[0].Rows[j]["WishlistName"].ToString(),
                        WishlistNameID = dt1.Tables[0].Rows[j]["WishlistNameID"].ToString(),
                        WishlistID = dt1.Tables[0].Rows[j]["WishlistID"].ToString()
                    });
                }
            }

            _Adddispalyimagebanner._Show_Wishlists = list1;

            return PartialView("_PartialDisplayImageBanner", _Adddispalyimagebanner);
        }

        public ActionResult Displaybhkname(int? Project_id)
        {
            Adddisplaybhkname _Adddisplaybhkname = new Adddisplaybhkname();
            DataSet dt;
            dt = cons.GetRecordWithDataset("exec displaybhkname '" + Project_id + "'");
            List<displaybhkname> list3 = new List<displaybhkname>();
            if (dt.Tables[0].Rows.Count > 0)
            {
                for (int j = 0; j < dt.Tables[0].Rows.Count; j++)
                {
                    list3.Add(new displaybhkname {
                        BhkNames = dt.Tables[0].Rows[j]["Basic_Config_Name"].ToString() });
                }
            }

            _Adddisplaybhkname._displaybhkname = list3;
            return View(_Adddisplaybhkname);
        }


        public async Task<ActionResult> Profilephotoupload(string ContactID)
        {
            //var var newapplicantid = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id.ToString()));
            var newapplicantid = ContactID;
            var record = new NewProfileModel();
            DataTable dt = await cons.GetRecord("exec GetProfilePic '" + newapplicantid + "'");
            List<Applicant_Document_List> list = new List<Applicant_Document_List>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Applicant_Document_List()
                    {
                        Profile_image = dt.Rows[i]["Profile_Pic"].ToString(),
                    });
                }
            }
            record._Applicant_Document_List = list;
            return View(record);
        }

        [HttpPost]
        public async Task<ActionResult> InsertProfileRecordWebview(string contactid)
        {
            //var newapplicantid = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id.ToString()));
            var newapplicantid = contactid;
            var data = new NewProfileModel();
            string path = "";
            string msg = "";
            HttpPostedFileBase fileProfile;
            fileProfile = Request.Files["fileProfile"];

            if (fileProfile != null)
            {
                string dtaa = Guid.NewGuid() + System.IO.Path.GetExtension(fileProfile.FileName);
                string name = "~Profile/ProfilePics/" + dtaa;
                path = System.IO.Path.Combine(Server.MapPath("../Profile/ProfilePics/"), dtaa);
                string pathdatabase = "http://13.126.193.5:50101" + "/Profile/ProfilePics/" + dtaa;


                int i = cons.InsertUpdateCommand("exec app_InsertUpdateProfilepic '" + newapplicantid + "','" + pathdatabase + "'");
                if (i > 0)
                {
                    fileProfile.SaveAs(path);
                    msg = "Success";
                }
            }
            else
            {
                msg = "Error";
            }

            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> PaymentUpload(string PaymentID)
        {
            //var var newapplicantid = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id.ToString()));

            var record = new NewPaymentModel();
            DataTable dt = await cons.GetRecord("exec GetProfilePic '" + PaymentID + "'");
            List<PaymentUpload> list = new List<PaymentUpload>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new PaymentUpload()
                    {
                        PaymentURL = dt.Rows[i]["PaymentURL"].ToString(),
                    });
                }
            }
            record._PaymentUpload = list;
            return View(record);
        }


        public async Task<ActionResult> InsertPaymentRecord(string PaymentID)
        {

            var data = new NewPaymentModel();
            string path = "";
            string msg = "";
            HttpPostedFileBase filePayment;
            filePayment = Request.Files["filePayment"];

            if (filePayment != null)
            {
                string dtaa = Guid.NewGuid() + System.IO.Path.GetExtension(filePayment.FileName);
                string name = "~/PaymentUpload/" + dtaa;
                path = System.IO.Path.Combine(Server.MapPath("../PaymentUpload/"), dtaa);
                string pathdatabase = "http://13.126.193.5:50101" + "/PaymentUpload/" + dtaa;

                int i = cons.InsertUpdateCommand("exec glivebooks.dbo.Insertpaymenturl '" + PaymentID + "','" + pathdatabase + "'");

                filePayment.SaveAs(path);
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }

            return Json(msg, JsonRequestBehavior.AllowGet);
        }


        public ActionResult testing()
        {
            return View();
        }


        public ActionResult Receive1()
        {
            Task.Factory.StartNew(() =>
            {
                var msg = "You said: hello";
                var json = $@" {{recipient: {{  id: 140103076506931}},message: {{text: ""Hello"" }}}}";
                PostRaw("https://graph.facebook.com/v2.6/me/messages?access_token=EAAXsxWkjVWkBAPkt51BunqZB161ZBoBE9k0iUchUMzGN7CwDTcESxIPr8VbqIYuhLmsEXurL10LG0ZA7fRShsNEth3vENAqNZBUb6mZA1KuydQgibqpGTGzTe9mS4otnLHLDPjViDGKtCdM6ejy9EEnDg8RE3bzZAtr4xWYwBDn3VbZBhN69KNX", json);
            });
            return Json("", JsonRequestBehavior.AllowGet);
        }


        //[ActionName("Receive")]
        //[AcceptVerbs(HttpVerbs.Post)]
        //public ActionResult ReceivePost(BotRequest data)
        //{
        //    Task.Factory.StartNew(() =>
        //    {
        //        foreach (var entry in data.entry)
        //        {
        //            foreach (var message in entry.messaging)
        //            {
        //                if (string.IsNullOrWhiteSpace(message?.message?.text))
        //                    continue;

        //                var msg = "You said: " + message.message.text;
        //                var json = $@" {{recipient: {{  id: {message.sender.id}}},message: {{text: ""{msg}"" }}}}";
        //                PostRaw("https://graph.facebook.com/v2.6/me/messages?access_token=YOUR_TOKEN", json);
        //            }
        //        }
        //    });

        //    return new HttpStatusCodeResult(HttpStatusCode.OK);
        //}

        private string PostRaw(string url, string data)
        {
            var request = (HttpWebRequest)WebRequest.Create(url);
            request.ContentType = "application/json";
            request.Method = "POST";
            using (var requestWriter = new StreamWriter(request.GetRequestStream()))
            {
                requestWriter.Write(data);
            }

            var response = (HttpWebResponse)request.GetResponse();
            if (response == null)
                throw new InvalidOperationException("GetResponse returns null");

            using (var sr = new StreamReader(response.GetResponseStream()))
            {
                return sr.ReadToEnd();
            }
        }

        //---sonu20jan2020-------

        public ActionResult ProfileCompany(string ContactID, string CompanyFilterName = "", string Partial = null, string FeedChannelID = "0", string PageID = "1", string PageSize = "10")
        {
            if (ContactID != null && ContactID != "" && ContactID != "null")
            {
                _cookies.SetCookies(ContactID, Oxyzenapplicant_id);
            }
            if (ContactID == null || ContactID == "null")
            {
                ContactID = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id));
                //ContactID = cookies.StringEncryptor.Decrypt(_cookies.GetCookies("Oxyzen.Oxyzenapplicant_id"));
            }
            string applicant_id = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id.ToString()));
            Company _Company = new Company();
            List<CompanyProfile> _CompanyProfile = new List<CompanyProfile>();
            List<CompanyProfile> _ContactCard = new List<CompanyProfile>();
            List<CompanyProfile> _ContactWallet = new List<CompanyProfile>();
            List<CompanyProfile> _ContactUpi = new List<CompanyProfile>();
            List<CompanyProfile> _contactBank = new List<CompanyProfile>();
            List<CompanyProfile> _contactNonBanking = new List<CompanyProfile>();
            List<CompanyProfile> _CardDefault = new List<CompanyProfile>();
            List<CompanyProfile> _WalletDefault = new List<CompanyProfile>();
            List<CompanyProfile> _UpiDefault = new List<CompanyProfile>();
            List<CompanyProfile> _BanksDefault = new List<CompanyProfile>();
            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.ode_get_company_details @LoginID='" + applicant_id + "', @Applicant_id='" + ContactID + "',@FilterName='" + CompanyFilterName + "',@CompanyID='',@FeedChannelID='" + FeedChannelID + "',@PageID='" + PageID + "',@PageSize='" + PageSize + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _CompanyProfile.Add(new CompanyProfile()
                    {
                        Extra = "RegisterCompany",
                        Company_ID = dt.Rows[i]["Company_ID"].ToString(),
                        name = dt.Rows[i]["name"].ToString(),
                        created_date = dt.Rows[i]["created_date"].ToString(),
                        Company_Typeid = dt.Rows[i]["Company_Typeid"].ToString(),
                        TaxStatusID = dt.Rows[i]["TaxStatusID"].ToString(),
                        //website_Id = dt.Rows[i]["website_Id"].ToString(),
                        Established_Since = dt.Rows[i]["Established_Since"].ToString(),
                        Website_Url = dt.Rows[i]["Website_Url"].ToString(),
                        Profile = dt.Rows[i]["Profile"].ToString(),
                        Active = dt.Rows[i]["Active"].ToString(),
                        //Subscription_Number = dt.Rows[i]["Subscription_Number"].ToString(),
                        Applicant_ID = dt.Rows[i]["Applicant_ID"].ToString(),
                        CompanyLogo = dt.Rows[i]["CompanyLogo"].ToString(),
                        BusinessCategoryID = dt.Rows[i]["BusinessCategoryID"].ToString(),
                        BusinessSubCategoryID = dt.Rows[i]["BusinessSubCategoryID"].ToString(),
                        districts = dt.Rows[i]["City"].ToString(),
                        Localitys = dt.Rows[i]["Locality"].ToString(),
                        PageLogo = dt.Rows[i]["PageLogo"].ToString(),
                        PageBanner = dt.Rows[i]["PageBanner"].ToString(),
                        PageFeedChannelID = dt.Rows[i]["PageFeedChannelID"].ToString(),
                        PageTitle = dt.Rows[i]["PageTitle"].ToString(),
                        //CompanyAddress = ProfileCompanyAddress(dt.Rows[i]["Company_ID"].ToString()),
                        CompanyRegistration = ProfileCompanyRegistration(dt.Rows[i]["Company_ID"].ToString()),
                        CompanyDesignations = ProfileCompanyDesignations(dt.Rows[i]["Company_ID"].ToString()),
                        CompanyExecutives = ProfileCompanyExecutives(dt.Rows[i]["Company_ID"].ToString()),
                        CompanyBankAccounts = ProfileCompanyBankAccounts(dt.Rows[i]["Company_ID"].ToString()),
                        CompanyNonBankingAccounts = ProfileCompanyNonBankingAccounts(dt.Rows[i]["Company_ID"].ToString()),
                        CompanyCreditCard = ProfileCompanyCreditCard(dt.Rows[i]["Company_ID"].ToString()),
                        PageID = PageID
                    });
                }
            }



            _Company.CompanyProfile = _CompanyProfile;
            _Company.CompanyAddressType = BindCompanyAddressType();
            _Company.Country = BindCountry();
            //_Company.BindCompanyDesignation = BindCompanyDesignation();
            //_Company.Roles = BindRoles("0");
            _Company.BankAccountType = BindBankAccountType();
            //_Company.CompanyID = BindCompanyID();
            _Company.CardCurrency = BindCurrency();
            _Company.CardDefault = _CardDefault;
            _Company.WalletDefault = _WalletDefault;
            _Company.UpiDefault = _UpiDefault;
            _Company.BanksDefault = _BanksDefault;
            _Company._contactNonBanking = _contactNonBanking;
            _Company._contactBank = _contactBank;
            _Company._ContactUpi = _ContactUpi;
            _Company._ContactWallet = _ContactWallet;
            _Company._ContactCard = _ContactCard;
            CustomerEntity _customer = new CustomerEntity();
            List<Framework.loginInfo> loginInfo = new List<Framework.loginInfo>();
            loginInfo = _customer.retrivelogininfo();
            _Company.loginInfo = loginInfo;
            if (Partial == null)
            {
                return View(_Company);
            }
            else
            {
                //return Json(_Company,JsonRequestBehavior.AllowGet);
                return PartialView("_PartialRegisterCompanyListing", _Company);
                //return PartialView("_PartialCompanyProfile_PaymentSection", _Company);
            }

        }
        public ActionResult PartialProfileCompany()
        {
            string applicant_id = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id.ToString()));

            Company _Company = new Company();
            List<CompanyProfile> _CompanyProfile = new List<CompanyProfile>();
            List<CompanyProfile> _ContactCard = new List<CompanyProfile>();
            List<CompanyProfile> _ContactWallet = new List<CompanyProfile>();
            List<CompanyProfile> _ContactUpi = new List<CompanyProfile>();
            List<CompanyProfile> _contactBank = new List<CompanyProfile>();
            List<CompanyProfile> _contactNonBanking = new List<CompanyProfile>();
            List<CompanyProfile> _CardDefault = new List<CompanyProfile>();
            List<CompanyProfile> _WalletDefault = new List<CompanyProfile>();
            List<CompanyProfile> _UpiDefault = new List<CompanyProfile>();
            List<CompanyProfile> _BanksDefault = new List<CompanyProfile>();
            _Company.CompanyProfile = _CompanyProfile;
            _Company.CompanyAddressType = BindCompanyAddressType();
            //_Company.Country = BindCountry();
            //_Company.BindCompanyDesignation = BindCompanyDesignation();
            //_Company.Roles = BindRoles("0");
            _Company.BankAccountType = BindBankAccountType();
            //_Company.CompanyID = BindCompanyID();
            _Company.CardCurrency = BindCurrency();
            _Company.CardDefault = _CardDefault;
            _Company.WalletDefault = _WalletDefault;
            _Company.UpiDefault = _UpiDefault;
            _Company.BanksDefault = _BanksDefault;
            _Company._contactNonBanking = _contactNonBanking;
            _Company._contactBank = _contactBank;
            _Company._ContactUpi = _ContactUpi;
            _Company._ContactWallet = _ContactWallet;
            _Company._ContactCard = _ContactCard;
            _Company.Loginapplicant_id = applicant_id;
            return PartialView("_PartialRegisterCompanyListing", _Company);
        }
        //public ActionResult CompanyProfileCompany(string Company_ID, string ContactID = "", string Partial = null, string CompanyFilterName = "", string FeedChannelID = "0", string PageID = "1", string PageSize = "10", string ModeEdit = "")
        //{
        //    //if (ContactID != null && ContactID != "" && ContactID != "null")
        //    //{
        //    //    //_cookies.SetCookies(ContactID, Oxyzenapplicant_id);
        //    //}
        //    if (ContactID == null || ContactID == "null" || ContactID == "undefined")
        //    {
        //        ContactID = "";
        //        //ContactID = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id));
        //        //ContactID = cookies.StringEncryptor.Decrypt(_cookies.GetCookies("Oxyzen.Oxyzenapplicant_id"));
        //    }
        //    string applicant_id = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id.ToString()));
        //    Company _Company = new Company();
        //    List<CompanyProfile> _CompanyProfile = new List<CompanyProfile>();
        //    //List<CompanyProfile> _ContactCard = new List<CompanyProfile>();
        //    //List<CompanyProfile> _ContactWallet = new List<CompanyProfile>();
        //    //List<CompanyProfile> _ContactUpi = new List<CompanyProfile>();
        //    //List<CompanyProfile> _contactBank = new List<CompanyProfile>();
        //    //List<CompanyProfile> _contactNonBanking = new List<CompanyProfile>();
        //    //List<CompanyProfile> _CardDefault = new List<CompanyProfile>();
        //    //List<CompanyProfile> _WalletDefault = new List<CompanyProfile>();
        //    //List<CompanyProfile> _UpiDefault = new List<CompanyProfile>();
        //    //List<CompanyProfile> _BanksDefault = new List<CompanyProfile>();

        //    DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.ode_get_company_details @LoginID='" + applicant_id + "',@Applicant_id='" + ContactID + "',@FilterName='',@CompanyID='" + Company_ID + "',@FeedChannelID='" + FeedChannelID + "',@PageID='" + PageID + "',@PageSize='" + PageSize + "'");
        //    if (dt.Rows.Count > 0)
        //    {
        //        for (int i = 0; i < dt.Rows.Count; i++)
        //        {
        //            _CompanyProfile.Add(new CompanyProfile()
        //            {
        //                Extra = "RegisterCompany",
        //                Company_ID = dt.Rows[i]["Company_ID"].ToString(),
        //                name = dt.Rows[i]["name"].ToString(),
        //                created_date = dt.Rows[i]["created_date"].ToString(),
        //                Company_Typeid = dt.Rows[i]["Company_Typeid"].ToString(),
        //                TaxStatusID = dt.Rows[i]["TaxStatusID"].ToString(),
        //                //website_Id = dt.Rows[i]["website_Id"].ToString(),
        //                Established_Since = dt.Rows[i]["Established_Since"].ToString(),
        //                Website_Url = dt.Rows[i]["Website_Url"].ToString(),
        //                Profile = dt.Rows[i]["Profile"].ToString(),
        //                Active = dt.Rows[i]["Active"].ToString(),
        //                //Subscription_Number = dt.Rows[i]["Subscription_Number"].ToString(),
        //                Applicant_ID = dt.Rows[i]["Applicant_ID"].ToString(),
        //                CompanyLogo = dt.Rows[i]["CompanyLogo"].ToString(),
        //                CompanyBanner = dt.Rows[i]["CompanyBanner"].ToString(),
        //                BusinessCategoryID = dt.Rows[i]["BusinessCategoryID"].ToString(),
        //                BusinessSubCategoryID = dt.Rows[i]["BusinessSubCategoryID"].ToString(),
        //                districts = dt.Rows[i]["City"].ToString(),
        //                Localitys = dt.Rows[i]["Locality"].ToString(),
        //                PageLogo = dt.Rows[i]["PageLogo"].ToString(),
        //                PageBanner = dt.Rows[i]["PageBanner"].ToString(),
        //                PageFeedChannelID = dt.Rows[i]["PageFeedChannelID"].ToString(),
        //                PageTitle = dt.Rows[i]["PageTitle"].ToString(),
        //                Edit_Locked = dt.Rows[i]["Edit_Locked"].ToString(),
        //                CanEdit = dt.Rows[i]["CanEdit"].ToString(),
        //                FeedChannelPageType = dt.Rows[i]["FeedChannelPageType"].ToString(),
        //                FeedChannelPageTypeID = dt.Rows[i]["FeedChannelPageTypeID"].ToString(),
        //                FeedChannelPageCategory = dt.Rows[i]["FeedChannelPageCategory"].ToString(),
        //                FeedChannelPageCategoryID = dt.Rows[i]["FeedChannelPageCategoryID"].ToString(),
        //                BrandName = dt.Rows[i]["BrandName"].ToString(),
        //                ProjectsFinished = dt.Rows[i]["ProjectsFinished"].ToString(),
        //                ProjectsOngoing = dt.Rows[i]["ProjectsOngoing"].ToString(),
        //                locality_id = dt.Rows[i]["locality_id"].ToString(),
        //                CityID = dt.Rows[i]["district_id"].ToString(),
        //                Locality = dt.Rows[i]["Locality"].ToString(),
        //                City = dt.Rows[i]["City"].ToString(),
        //                //CompanyAddress = ProfileCompanyAddress(dt.Rows[i]["Company_ID"].ToString()),
        //                //CompanyRegistration = ProfileCompanyRegistration(dt.Rows[i]["Company_ID"].ToString()),
        //                //CompanyDesignations = ProfileCompanyDesignations(dt.Rows[i]["Company_ID"].ToString()),
        //                //CompanyExecutives = ProfileCompanyExecutives(dt.Rows[i]["Company_ID"].ToString()),
        //                //CompanyBankAccounts = ProfileCompanyBankAccounts(dt.Rows[i]["Company_ID"].ToString()),
        //                //CompanyNonBankingAccounts = ProfileCompanyNonBankingAccounts(dt.Rows[i]["Company_ID"].ToString()),
        //                //CompanyCreditCard = ProfileCompanyCreditCard(dt.Rows[i]["Company_ID"].ToString()),

        //            });
        //        }
        //    }


        //    _Company.CompanyProfile = _CompanyProfile;
        //    //_Company.CompanyAddressType = BindCompanyAddressType();
        //    //_Company.Country = BindCountry();
        //    //_Company.BindCompanyDesignation = BindCompanyDesignation();
        //    //_Company.Roles = BindRoles("0");
        //    //_Company.BankAccountType = BindBankAccountType();
        //    //_Company.CompanyID = BindCompanyID();
        //    //_Company.CardCurrency = BindCurrency();
        //    //_Company.CardDefault = _CardDefault;
        //    //_Company.WalletDefault = _WalletDefault;
        //    //_Company.UpiDefault = _UpiDefault;
        //    //_Company.BanksDefault = _BanksDefault;
        //    //_Company._contactNonBanking = _contactNonBanking;
        //    //_Company._contactBank = _contactBank;
        //    //_Company._ContactUpi = _ContactUpi;
        //    //_Company._ContactWallet = _ContactWallet;
        //    //_Company._ContactCard = _ContactCard;
        //    _Company.Loginapplicant_id = ContactID;

        //    return PartialView("_PartialCompanyProfileDetails", _Company);
        //    //return Json(_Company,JsonRequestBehavior.AllowGet);

        //}
        //public ActionResult CompanyListPartial(string ContactID, string CompanyFilterName = "", string Partial = null, string FeedChannelID = "0", string PageID = "1", string PageSize = "10")
        //{
        //    if (ContactID != null && ContactID != "" && ContactID != "null")
        //    {
        //        _cookies.SetCookies(ContactID, Oxyzenapplicant_id);
        //    }
        //    if (ContactID == null || ContactID == "null")
        //    {
        //        ContactID = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id));
        //        //ContactID = cookies.StringEncryptor.Decrypt(_cookies.GetCookies("Oxyzen.Oxyzenapplicant_id"));
        //    }
        //    string applicant_id = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id.ToString()));
        //    Company _Company = new Company();
        //    List<CompanyProfile> _CompanyProfile = new List<CompanyProfile>();
        //    List<CompanyProfile> _ContactCard = new List<CompanyProfile>();
        //    List<CompanyProfile> _ContactWallet = new List<CompanyProfile>();
        //    List<CompanyProfile> _ContactUpi = new List<CompanyProfile>();
        //    List<CompanyProfile> _contactBank = new List<CompanyProfile>();
        //    List<CompanyProfile> _contactNonBanking = new List<CompanyProfile>();
        //    List<CompanyProfile> _CardDefault = new List<CompanyProfile>();
        //    List<CompanyProfile> _WalletDefault = new List<CompanyProfile>();
        //    List<CompanyProfile> _UpiDefault = new List<CompanyProfile>();
        //    List<CompanyProfile> _BanksDefault = new List<CompanyProfile>();
        //    DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.ode_get_company_details @LoginID='" + applicant_id + "',@Applicant_id='" + ContactID + "',@FilterName='" + CompanyFilterName + "',@CompanyID='',@FeedChannelID='" + FeedChannelID + "',@PageID='" + PageID + "',@PageSize='" + PageSize + "'");
        //    if (dt.Rows.Count > 0)
        //    {
        //        for (int i = 0; i < dt.Rows.Count; i++)
        //        {
        //            _CompanyProfile.Add(new CompanyProfile()
        //            {
        //                Extra = "RegisterCompany",
        //                Company_ID = dt.Rows[i]["Company_ID"].ToString(),
        //                name = dt.Rows[i]["name"].ToString(),
        //                created_date = dt.Rows[i]["created_date"].ToString(),
        //                Company_Typeid = dt.Rows[i]["Company_Typeid"].ToString(),
        //                TaxStatusID = dt.Rows[i]["TaxStatusID"].ToString(),
        //                //website_Id = dt.Rows[i]["website_Id"].ToString(),
        //                Established_Since = dt.Rows[i]["Established_Since"].ToString(),
        //                Website_Url = dt.Rows[i]["Website_Url"].ToString(),
        //                Profile = dt.Rows[i]["Profile"].ToString(),
        //                Active = dt.Rows[i]["Active"].ToString(),
        //                //Subscription_Number = dt.Rows[i]["Subscription_Number"].ToString(),
        //                Applicant_ID = dt.Rows[i]["Applicant_ID"].ToString(),
        //                CompanyLogo = dt.Rows[i]["CompanyLogo"].ToString(),
        //                BusinessCategoryID = dt.Rows[i]["BusinessCategoryID"].ToString(),
        //                BusinessSubCategoryID = dt.Rows[i]["BusinessSubCategoryID"].ToString(),
        //                districts = dt.Rows[i]["City"].ToString(),
        //                Localitys = dt.Rows[i]["Locality"].ToString(),
        //                PageLogo = dt.Rows[i]["PageLogo"].ToString(),
        //                PageBanner = dt.Rows[i]["PageBanner"].ToString(),
        //                PageFeedChannelID = dt.Rows[i]["PageFeedChannelID"].ToString(),
        //                PageTitle = dt.Rows[i]["PageTitle"].ToString(),
        //                //CompanyAddress = ProfileCompanyAddress(dt.Rows[i]["Company_ID"].ToString()),
        //                //CompanyRegistration = ProfileCompanyRegistration(dt.Rows[i]["Company_ID"].ToString()),
        //                //CompanyDesignations = ProfileCompanyDesignations(dt.Rows[i]["Company_ID"].ToString()),
        //                //CompanyExecutives = ProfileCompanyExecutives(dt.Rows[i]["Company_ID"].ToString()),
        //                //CompanyBankAccounts = ProfileCompanyBankAccounts(dt.Rows[i]["Company_ID"].ToString()),
        //                //CompanyNonBankingAccounts = ProfileCompanyNonBankingAccounts(dt.Rows[i]["Company_ID"].ToString()),
        //                //CompanyCreditCard = ProfileCompanyCreditCard(dt.Rows[i]["Company_ID"].ToString()),
        //                PageID = PageID
        //            });
        //        }
        //    }



        //    _Company.CompanyProfile = _CompanyProfile;
        //    //_Company.CompanyAddressType = BindCompanyAddressType();
        //    //_Company.Country = BindCountry();
        //    //_Company.BindCompanyDesignation = BindCompanyDesignation();
        //    //_Company.Roles = BindRoles();
        //    //_Company.BankAccountType = BindBankAccountType();
        //    //_Company.CompanyID = BindCompanyID();
        //    //_Company.CardCurrency = BindCurrency();
        //    //_Company.CardDefault = _CardDefault;
        //    //_Company.WalletDefault = _WalletDefault;
        //    //_Company.UpiDefault = _UpiDefault;
        //    //_Company.BanksDefault = _BanksDefault;
        //    //_Company._contactNonBanking = _contactNonBanking;
        //    //_Company._contactBank = _contactBank;
        //    //_Company._ContactUpi = _ContactUpi;
        //    //_Company._ContactWallet = _ContactWallet;
        //    //_Company._ContactCard = _ContactCard;


        //    return PartialView("_CompanyPartial", _Company);


        //}

        //public ActionResult CompanyDetail(string Company_ID = "", string FeedChannelID = "",string FilterName="")
        //{
        //    string applicant_id = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id.ToString()));
        //    Company _Company = new Company();
        //    List<CompanyProfile> _CompanyProfile = new List<CompanyProfile>();

        //    DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.ode_get_company_details @LoginID='" + applicant_id + "',@Applicant_id='',@FilterName='',@CompanyID='" + Company_ID + "',@FeedChannelID='" + FeedChannelID + "',@PageID='1',@PageSize='10'");
        //    if (dt.Rows.Count > 0)
        //    {
        //        for (int i = 0; i < dt.Rows.Count; i++)
        //        {
        //            _CompanyProfile.Add(new CompanyProfile()
        //            {
        //                Company_ID = dt.Rows[i]["Company_ID"].ToString(),
        //                name = dt.Rows[i]["name"].ToString(),
        //                created_date = dt.Rows[i]["created_date"].ToString(),
        //                Company_Typeid = dt.Rows[i]["Company_Typeid"].ToString(),
        //                TaxStatusID = dt.Rows[i]["TaxStatusID"].ToString(),
        //                //website_Id = dt.Rows[i]["website_Id"].ToString(),
        //                Established_Since = dt.Rows[i]["Established_Since"].ToString(),
        //                Website_Url = dt.Rows[i]["Website_Url"].ToString(),
        //                Profile = dt.Rows[i]["Profile"].ToString(),
        //                Active = dt.Rows[i]["Active"].ToString(),
        //                //Subscription_Number = dt.Rows[i]["Subscription_Number"].ToString(),
        //                Applicant_ID = dt.Rows[i]["Applicant_ID"].ToString(),
        //                CompanyLogo = dt.Rows[i]["CompanyLogo"].ToString(),
        //                CompanyBanner = dt.Rows[i]["CompanyBanner"].ToString(),
        //                BusinessCategoryID = dt.Rows[i]["BusinessCategoryID"].ToString(),
        //                BusinessSubCategoryID = dt.Rows[i]["BusinessSubCategoryID"].ToString(),
        //                districts = dt.Rows[i]["City"].ToString(),
        //                Localitys = dt.Rows[i]["Locality"].ToString(),
        //                PageLogo = dt.Rows[i]["PageLogo"].ToString(),
        //                PageBanner = dt.Rows[i]["PageBanner"].ToString(),
        //                PageFeedChannelID = dt.Rows[i]["PageFeedChannelID"].ToString(),
        //                PageTitle = dt.Rows[i]["PageTitle"].ToString(),
        //                Edit_Locked = dt.Rows[i]["Edit_Locked"].ToString(),
        //                CanEdit = dt.Rows[i]["CanEdit"].ToString(),
        //            });
        //        }
        //    }


        //    //_Company.CompanyProfile = _CompanyProfile;

        //    return Json(_CompanyProfile, JsonRequestBehavior.AllowGet);

        //}


        //-----22jan------




        //22janEnd-----





        //-----end20jan------

        public ActionResult ProfileCompanyPaymentsection(string ContactID, string CompanyID)
        {
            if (ContactID != null && ContactID != "" && ContactID != "null")
            {
                _cookies.SetCookies(ContactID, Oxyzenapplicant_id);
            }
            if (ContactID == null || ContactID == "" || ContactID == "null")
            {
                ContactID = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id.ToString()));
            }
            string applicant_id = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id.ToString()));
            Company _Company = new Company();
            List<CompanyProfile> _CompanyProfile = new List<CompanyProfile>();
            List<CompanyProfile> _ContactCard = new List<CompanyProfile>();
            List<CompanyProfile> _ContactWallet = new List<CompanyProfile>();
            List<CompanyProfile> _ContactUpi = new List<CompanyProfile>();
            List<CompanyProfile> _contactBank = new List<CompanyProfile>();
            List<CompanyProfile> _contactNonBanking = new List<CompanyProfile>();
            List<CompanyProfile> _CardDefault = new List<CompanyProfile>();
            List<CompanyProfile> _WalletDefault = new List<CompanyProfile>();
            List<CompanyProfile> _UpiDefault = new List<CompanyProfile>();
            List<CompanyProfile> _BanksDefault = new List<CompanyProfile>();


            DataTable Card = cons.GetRecordWithDataTable("exec ode.dbo.GetCompanyCard '" + CompanyID + "'");
            if (Card.Rows.Count > 0)
            {
                for (int i = 0; i < Card.Rows.Count; i++)
                {
                    _ContactCard.Add(new CompanyProfile()
                    {

                        ContactCardsID = Card.Rows[i]["ContactCardsID"].ToString(),
                        CardNumber = Card.Rows[i]["CardNumber"].ToString(),
                        NameonCard = Card.Rows[i]["NameonCard"].ToString(),
                        ExpireMonth = Card.Rows[i]["ExpireMonth"].ToString(),
                        ExpireYear = Card.Rows[i]["ExpireYear"].ToString(),
                        CardNetworkLogo = Card.Rows[i]["CardNetworkLogo"].ToString(),


                    });
                }
            }
            DataTable Wallet = cons.GetRecordWithDataTable("exec ode.dbo.GetContactWalletAC '" + ContactID + "','0'");
            if (Wallet.Rows.Count > 0)
            {
                for (int i = 0; i < Wallet.Rows.Count; i++)
                {
                    _ContactWallet.Add(new CompanyProfile()
                    {
                        ContactID = Wallet.Rows[i]["ContactID"].ToString(),
                        WalletID = Wallet.Rows[i]["WalletID"].ToString(),
                        WalletNetworkID = Wallet.Rows[i]["WalletNetworkID"].ToString(),
                        WalletAccountNumer = Wallet.Rows[i]["WalletAccountNumer"].ToString(),
                        LinkedMobileNo = Wallet.Rows[i]["LinkedMobileNo"].ToString(),
                        OpenedSince = Wallet.Rows[i]["OpenedSince"].ToString(),
                        Status = Wallet.Rows[i]["Status"].ToString(),
                        Primary = Wallet.Rows[i]["Primary"].ToString(),
                        Wallet_Network_Description = Wallet.Rows[i]["Wallet_Network_Description"].ToString(),
                        ImagePath = Wallet.Rows[i]["ImagePath"].ToString(),

                    });
                }
            }
            DataTable Upi = cons.GetRecordWithDataTable("exec ode.dbo.GETContactUPIaddresses '" + ContactID + "','0'");
            if (Upi.Rows.Count > 0)
            {
                for (int i = 0; i < Upi.Rows.Count; i++)
                {
                    _ContactUpi.Add(new CompanyProfile()
                    {
                        ContactID = Upi.Rows[i]["ContactID"].ToString(),
                        UPIID = Upi.Rows[i]["UPIID"].ToString(),
                        UPIVirtualAddress = Upi.Rows[i]["UPIVirtualAddress"].ToString(),
                        Status = Upi.Rows[i]["Status"].ToString(),
                        Primary = Upi.Rows[i]["Primary"].ToString(),
                        UPIRefNo = Upi.Rows[i]["UPIRefNo"].ToString(),
                    });
                }
            }

            DataTable Banks = cons.GetRecordWithDataTable("exec ode.dbo.Get_Applicant_Banks '" + ContactID + "','0'");
            if (Banks.Rows.Count > 0)
            {
                for (int i = 0; i < Banks.Rows.Count; i++)
                {
                    _contactBank.Add(new CompanyProfile()
                    {
                        ContactBankID = Banks.Rows[i]["ContactBankID"].ToString(),
                        Applicant_ID = Banks.Rows[i]["Applicant_ID"].ToString(),
                        Ifsc_code = Banks.Rows[i]["Ifsc_code"].ToString(),
                        Bank_id = Banks.Rows[i]["Bank_id"].ToString(),
                        Branch = Banks.Rows[i]["Branch"].ToString(),
                        account_type = Banks.Rows[i]["account_type"].ToString(),
                        Account_No = Banks.Rows[i]["Account_No"].ToString(),
                        PrimaryAccount = Banks.Rows[i]["PrimaryAccount"].ToString(),
                        Status = Banks.Rows[i]["Status"].ToString(),
                        BankAccountTypeDescription = Banks.Rows[i]["BankAccountTypeDescription"].ToString(),
                        BankSmallDisplayLogo = Banks.Rows[i]["BankSmallDisplayLogo"].ToString(),
                        BrnachADDRESS = Banks.Rows[i]["BrnachADDRESS"].ToString(),
                        BrnachCITY = Banks.Rows[i]["BrnachCITY"].ToString(),
                        BrnachDISTRICT = Banks.Rows[i]["BrnachDISTRICT"].ToString(),
                    });
                }
            }
            DataTable NonBanks = cons.GetRecordWithDataTable("SELECT * FROM ODE.DBO.ContactNonBankingAccounts WHERE ContactID='" + ContactID + "'");
            if (NonBanks.Rows.Count > 0)
            {
                for (int i = 0; i < Upi.Rows.Count; i++)
                {
                    _contactNonBanking.Add(new CompanyProfile()
                    {
                        AccountNumber = NonBanks.Rows[i]["AccountNumber"].ToString(),
                        BankAccountTypeId = NonBanks.Rows[i]["BankAccountTypeId"].ToString(),
                        AccountDescription = NonBanks.Rows[i]["AccountDescription"].ToString(),
                        AddressID = NonBanks.Rows[i]["AddressID"].ToString(),
                        NonBankCompanyID = NonBanks.Rows[i]["NonBankCompanyID"].ToString(),

                    });
                }
            }
            string DefaultCardID = "0";
            string DefaultBankID = "0";
            string DefaultWalletID = "0";
            string DefaultUPIID = "0";
            string DefaultAddressID = "0";
            string UPIID = "0";
            //List<Edit_UserProfile> _CardDefault = new List<Edit_UserProfile>();
            //List<Edit_UserProfile> _WalletDefault = new List<Edit_UserProfile>();
            //List<Edit_UserProfile> _UpiDefault = new List<Edit_UserProfile>();
            //List<Edit_UserProfile> _BanksDefault = new List<Edit_UserProfile>();
            DataTable GetDefaultValues = cons.GetRecordWithDataTable("exec glivebooks.dbo.GetCustomerPre @CustomerID='" + ContactID + "'");
            if (GetDefaultValues.Rows.Count > 0)
            {
                DefaultCardID = GetDefaultValues.Rows[0]["DefaultCardID"].ToString();
                DefaultBankID = GetDefaultValues.Rows[0]["DefaultBankID"].ToString();
                DefaultWalletID = GetDefaultValues.Rows[0]["DefaultWalletID"].ToString();
                DefaultAddressID = GetDefaultValues.Rows[0]["DefaultBillingAddressID"].ToString();
                DefaultUPIID = GetDefaultValues.Rows[0]["UPIID"].ToString();

            }
            if (DefaultCardID == null || DefaultCardID == "" || DefaultCardID == "0")
            {
                DefaultCardID = "1";
            }
            if (DefaultBankID == null || DefaultBankID == "" || DefaultBankID == "0")
            {
                DefaultBankID = "1";
            }
            if (DefaultWalletID == null || DefaultWalletID == "" || DefaultWalletID == "0")
            {
                DefaultWalletID = "1";
            }

            if (DefaultUPIID == null || DefaultUPIID == "" || DefaultUPIID == "0")
            {
                DefaultUPIID = "1";
            }

            DataTable CardDefault = cons.GetRecordWithDataTable("exec ode.dbo.GetCompanyCard '" + CompanyID + "','" + DefaultCardID + "'");
            if (CardDefault.Rows.Count > 0)
            {
                for (int i = 0; i < CardDefault.Rows.Count; i++)
                {
                    _CardDefault.Add(new CompanyProfile()
                    {

                        ContactCardsID = CardDefault.Rows[i]["ContactCardsID"].ToString(),
                        CardNumber = CardDefault.Rows[i]["CardNumber"].ToString(),
                        NameonCard = CardDefault.Rows[i]["NameonCard"].ToString(),
                        ExpireMonth = CardDefault.Rows[i]["ExpireMonth"].ToString(),
                        ExpireYear = CardDefault.Rows[i]["ExpireYear"].ToString(),
                        CardNetworkLogo = CardDefault.Rows[i]["CardNetworkLogo"].ToString(),


                    });
                }
            }
            DataTable WalletDefault = cons.GetRecordWithDataTable("exec ode.dbo.GetContactWalletAC '" + ContactID + "','" + DefaultWalletID + "'");
            if (WalletDefault.Rows.Count > 0)
            {
                for (int i = 0; i < WalletDefault.Rows.Count; i++)
                {
                    _WalletDefault.Add(new CompanyProfile()
                    {
                        ContactID = WalletDefault.Rows[i]["ContactID"].ToString(),
                        WalletID = WalletDefault.Rows[i]["WalletID"].ToString(),
                        WalletNetworkID = WalletDefault.Rows[i]["WalletNetworkID"].ToString(),
                        WalletAccountNumer = WalletDefault.Rows[i]["WalletAccountNumer"].ToString(),
                        LinkedMobileNo = WalletDefault.Rows[i]["LinkedMobileNo"].ToString(),
                        OpenedSince = WalletDefault.Rows[i]["OpenedSince"].ToString(),
                        Status = WalletDefault.Rows[i]["Status"].ToString(),
                        Primary = WalletDefault.Rows[i]["Primary"].ToString(),
                        Wallet_Network_Description = WalletDefault.Rows[i]["Wallet_Network_Description"].ToString(),
                        ImagePath = WalletDefault.Rows[i]["ImagePath"].ToString(),

                    });
                }
            }
            DataTable UpiDefault = cons.GetRecordWithDataTable("exec ode.dbo.GETContactUPIaddresses '" + ContactID + "','" + DefaultUPIID + "'");
            if (UpiDefault.Rows.Count > 0)
            {
                for (int i = 0; i < UpiDefault.Rows.Count; i++)
                {
                    _UpiDefault.Add(new CompanyProfile()
                    {
                        ContactID = UpiDefault.Rows[i]["ContactID"].ToString(),
                        UPIID = UpiDefault.Rows[i]["UPIID"].ToString(),
                        UPIVirtualAddress = UpiDefault.Rows[i]["UPIVirtualAddress"].ToString(),
                        Status = UpiDefault.Rows[i]["Status"].ToString(),
                        Primary = UpiDefault.Rows[i]["Primary"].ToString(),
                        UPIRefNo = UpiDefault.Rows[i]["UPIRefNo"].ToString(),
                    });
                }
            }

            DataTable BanksDefault = cons.GetRecordWithDataTable("exec ode.dbo.Get_Applicant_Banks '" + ContactID + "','" + DefaultBankID + "'");
            if (BanksDefault.Rows.Count > 0)
            {
                for (int i = 0; i < BanksDefault.Rows.Count; i++)
                {
                    _BanksDefault.Add(new CompanyProfile()
                    {
                        ContactBankID = BanksDefault.Rows[i]["ContactBankID"].ToString(),
                        Applicant_ID = BanksDefault.Rows[i]["Applicant_ID"].ToString(),
                        Ifsc_code = BanksDefault.Rows[i]["Ifsc_code"].ToString(),
                        Bank_id = BanksDefault.Rows[i]["Bank_id"].ToString(),
                        Branch = BanksDefault.Rows[i]["Branch"].ToString(),
                        account_type = BanksDefault.Rows[i]["account_type"].ToString(),
                        Account_No = BanksDefault.Rows[i]["Account_No"].ToString(),
                        PrimaryAccount = BanksDefault.Rows[i]["PrimaryAccount"].ToString(),
                        Status = BanksDefault.Rows[i]["Status"].ToString(),
                        BankAccountTypeDescription = BanksDefault.Rows[i]["BankAccountTypeDescription"].ToString(),
                        BankSmallDisplayLogo = BanksDefault.Rows[i]["BankSmallDisplayLogo"].ToString(),
                        BrnachADDRESS = BanksDefault.Rows[i]["BrnachADDRESS"].ToString(),
                        BrnachCITY = BanksDefault.Rows[i]["BrnachCITY"].ToString(),
                        BrnachDISTRICT = BanksDefault.Rows[i]["BrnachDISTRICT"].ToString(),
                    });
                }
            }
            _Company.CompanyProfile = _CompanyProfile;
            //_Company.CompanyID = BindCompanyID();
            _Company.CardCurrency = BindCurrency();
            _Company.CardDefault = _CardDefault;
            _Company.WalletDefault = _WalletDefault;
            _Company.UpiDefault = _UpiDefault;
            _Company.BanksDefault = _BanksDefault;
            _Company._contactNonBanking = _contactNonBanking;
            _Company._contactBank = _contactBank;
            _Company._ContactUpi = _ContactUpi;
            _Company._ContactWallet = _ContactWallet;
            _Company._ContactCard = _ContactCard;

            return Json(_Company, JsonRequestBehavior.AllowGet);
            //  return View();

        }

        //30jan
        public ActionResult GetProfileCompanyAddress(string companyId)
        {
            List<CompanyAddress> _CompanyAddress = new List<CompanyAddress>();
            //DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.ShowCompanyAddressesProfile '" + int.Parse(companyId) + "'");
            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.[ode_Insert_Company_Addresses] @Action='Get',@CompanyID='"+ companyId + @"',
                        @CompanyAddressID=0,@Company_Address_TypeID=0,@address1='',@address2='',@country_ID=0,@State_ID=0,@District_ID=0,@region_ID=0,@Locality_ID=0,@Pincode='',@longitude='',@lattitude='',@Landmark=''");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _CompanyAddress.Add(new CompanyAddress()
                    {
                        CompanyAddressID = dt.Rows[i]["CompanyAddressID"].ToString(),
                        Company_ID = dt.Rows[i]["Company_ID"].ToString(),
                        Company_Address_typeID = dt.Rows[i]["Company_Address_typeID"].ToString(),
                        address1 = dt.Rows[i]["address1"].ToString(),
                        address2 = dt.Rows[i]["address2"].ToString(),
                        country_id = dt.Rows[i]["country_id"].ToString(),
                        state_id = dt.Rows[i]["state_id"].ToString(),
                        district_id = dt.Rows[i]["district_id"].ToString(),
                        region_id = dt.Rows[i]["region_id"].ToString(),
                        locality_id = dt.Rows[i]["locality_id"].ToString(),
                        Landmark = dt.Rows[i]["Landmark"].ToString(),
                        PinCode = dt.Rows[i]["PinCode"].ToString(),
                        Longitude = dt.Rows[i]["Longitude"].ToString(),
                        Lattitude = dt.Rows[i]["Lattitude"].ToString(),
                        LocalityID = dt.Rows[i]["LocalityID"].ToString(),
                        Locality = dt.Rows[i]["Locality"].ToString(),
                        RegionID = dt.Rows[i]["RegionID"].ToString(),
                        Region = dt.Rows[i]["Region"].ToString(),
                        CityID = dt.Rows[i]["CityID"].ToString(),
                        City = dt.Rows[i]["City"].ToString(),
                        StateID = dt.Rows[i]["StateID"].ToString(),
                        State = dt.Rows[i]["State"].ToString(),
                        CountryID = dt.Rows[i]["CountryID"].ToString(),
                        Country = dt.Rows[i]["Country"].ToString(),
                        Company_Address_TYpe = dt.Rows[i]["Company_Address_TYpe"].ToString(),
                        Company = dt.Rows[i]["Company"].ToString(),
                    });
                }
            }
            return Json(_CompanyAddress, JsonRequestBehavior.AllowGet);

        }
        public ActionResult GetProfileCompanyRegistration(string CompanyFeedChannelID)
        {
            List<Companyregistration> _Companyregistration = new List<Companyregistration>();
            //DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.ShowCompanyRegistrations " + int.Parse(companyId));

            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.ode_Insert_CompanyRegistrations @Action = 'get',@CompanyFeedChannelID = '" + CompanyFeedChannelID + "',@FeedChannelAddressID = '0'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _Companyregistration.Add(new Companyregistration()
                    {
                        //AutoId = dt.Rows[i]["AutoId"].ToString(),
                        //RECID = dt.Rows[i]["RECID"].ToString(),
                        AutoId = "",
                        RECID = "",
                        Area = dt.Rows[i]["Area"].ToString(),
                        Company_ID = dt.Rows[i]["Company_ID"].ToString(),
                        RegistrationType = dt.Rows[i]["RegistrationTypes"].ToString(),
                        RegistrationNumber = dt.Rows[i]["RegistrationNumber"].ToString(),
                        RegistrationSince = (Convert.ToDateTime(dt.Rows[i]["RegistrationSince"]).ToString("MMM dd, yyy")).ToString(),
                        Validupto = (Convert.ToDateTime(dt.Rows[i]["Validupto"]).ToString("MMM dd, yyy")).ToString(),
                        country = dt.Rows[i]["CountryName"].ToString(),
                        State = dt.Rows[i]["StateName"].ToString(),
                        district = dt.Rows[i]["CityName"].ToString(),
                        //region = dt.Rows[i]["region"].ToString(),
                        //Locality = dt.Rows[i]["locality"].ToString(),
                        //address = dt.Rows[i]["Company_Address_Type"].ToString(),
                        address = dt.Rows[i]["AddressName"].ToString(),
                        country_id = dt.Rows[i]["country_id"].ToString(),
                        state_id = dt.Rows[i]["state_id"].ToString(),
                        city_id = dt.Rows[i]["city_id"].ToString(),
                        region_id = dt.Rows[i]["region_id"].ToString(),
                        locality_id = dt.Rows[i]["locality_id"].ToString(),
                        RegistrationTypeID = dt.Rows[i]["RegistrationTypeID"].ToString(),
                        CompanyAddressID = dt.Rows[i]["CompanyAddressID"].ToString(),
                        RegistrationCopy = dt.Rows[i]["RegistrationDocument"].ToString(),

                        CompanyFeedChannelID = dt.Rows[i]["CompanyFeedChannelID"].ToString(),
                        

                    });
                }
            }
            return Json(_Companyregistration, JsonRequestBehavior.AllowGet);

        }

        [HttpPost]
        public ActionResult Delete_comp_Registration(string Company_Address_typeID, string RegistrationTypeID, string area, string country_id, string state_id, string city_id, string region_id, string locality_id, string CompanyFeedChannelID)
        {
            bool msg = false;
            
            int j = cons.InsertUpdateCommand(@"exec ode.dbo.[ode_Insert_CompanyRegistrations] @Action  = 'Delete', @CompanyID  ='',@CompanyFeedChannelID  ='" + CompanyFeedChannelID + "',@FeedChannelAddressID ='" + Company_Address_typeID + "',@RegistrationTypeID ='" + RegistrationTypeID + "', @Area ='" + area + "', @Country_ID ='" + country_id + "',@State_ID='" + state_id + "',@City_ID='" + city_id + "',@Region_ID='" + region_id + "',@Locality_ID='" + locality_id + "'");
            if (j > 0)
            { msg = true; }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }


        public ActionResult GetProfileCompanyDesignations(string companyId)
        {
            List<CompanyDesignations> _Companyregistration = new List<CompanyDesignations>();
            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.GetCompanyDesignation'" + int.Parse(companyId) + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _Companyregistration.Add(new CompanyDesignations()
                    {
                        Company_ID = dt.Rows[i]["Company_ID"].ToString(),
                        CompanyDesignation = dt.Rows[i]["CompanyDesignation"].ToString(),
                        ReportingTo_DesignationID = dt.Rows[i]["ReportingTo_DesignationID"].ToString(),
                        CompanyDesignationID = dt.Rows[i]["CompanyDesignationID"].ToString(),
                        Job_Description = dt.Rows[i]["Job_Description"].ToString(),
                        Detailed_Profile = dt.Rows[i]["Detailed_Profile"].ToString(),
                        AutoId = dt.Rows[i]["AutoId"].ToString(),

                    });
                }
            }
            return Json(_Companyregistration, JsonRequestBehavior.AllowGet);

        }


        public Boolean Save_Company_Cards(string CompanyID, string CustomerID, string customerissuingBank, string customerissuingBankCode, string customerpaymentMode, string customerchannelName, string customerchannelCode, string customercnMin, string customercnMax, string customercvvR, string customercvvL, string customerexpR, string customerisActive, string customerisIndian, string customerauthModes, string cardnumber, string nickname, string select_year, string card_month, string card_type)
        {
            if (customercvvR == "true")
            {
                customercvvR = "1";
            }
            else
            {
                customercvvR = "0";
            }
            if (customerexpR == "true")
            {
                customerexpR = "1";
            }
            else
            {
                customerexpR = "0";
            }
            if (customerisActive == "true")
            {
                customerisActive = "1";
            }
            else
            {
                customerisActive = "0";
            }
            if (customerisIndian == "true")
            {
                customerisIndian = "1";
            }
            else
            {
                customerisIndian = "0";
            }
            // string CustomerID = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id.ToString())).ToString();
            DataTable dt1 = cons.GetRecordWithDataTable("exec ode.dbo.[GetCardNetworkcardTypeID] @Card_Type='" + customerpaymentMode + "',@CardIssuerDescription='" + customerchannelCode + "'");

            dt1.Rows[0]["CardNetworkcardTypeID"].ToString();

            int oj = cons.InsertUpdateCommand("exec ode.dbo.[InsertCompanycards] @CompanyID='" + CompanyID + "', @ContactID='" + CustomerID + "',@CardNumber='" + cardnumber + "',@NameonCard='" + nickname + "',@CardNetworkcardTypeID='" + dt1.Rows[0]["CardNetworkcardTypeID"].ToString() + "',@ExpireMonth='" + card_month + "', @ExpireYear='" + select_year + "',@cvv='',@LinkedBankAccount='',@Currency='`',@AutoLimitAmount=0.0,@DayLimit=0.0,@MonthLimit=0.0,@added_On='',@Last_Drawn_On='',@Status='Active',@Primary='',@issuingBank='" + customerissuingBank + "',@cnMin='" + customercnMin + "',@cnMax='" + customercnMax + "',@cvvR='" + customercvvR + "',@cvvL='" + customercvvL + "',@expR='" + customerexpR + "',@isActive='" + customerisActive + "',@isIndian='" + customerisIndian + "',@authModes='" + customerauthModes + "',@issuingBankCode='" + customerissuingBankCode + "',@paymentMode='" + customerpaymentMode + "',@channelName='" + customerchannelName + "',@channelCode='" + customerchannelCode + "' ");
            return true;
        }

        public Boolean Update_Company_Card(int ContactCardsID, string cardnumber, string nickname, string select_year, string card_month, string card_type, string Status = "")
        {
            //   string CustomerID = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id.ToString())).ToString();
            int oj = cons.InsertUpdateCommand("exec ode.dbo.[UpdateCompanycard] @ContactCardsID='" + ContactCardsID + "',@CardNumber='" + cardnumber + "',@NameonCard='" + nickname + "',@CardNetworkcardTypeID='" + card_type + "',@ExpireMonth='" + card_month + "', @ExpireYear='" + select_year + "',@cvv='',@LinkedBankAccount='',@Currency='`',@Status='" + Status + "'");
            return true;
        }

        public ActionResult Get_Company_Card_Details_By_Card_ID(int ContactCardsID)
        {
            string ContactID = _cookies.GetCookies(Oxyzenapplicant_id.ToString());
            Edit_UserProfile _login = new Edit_UserProfile();
            List<Edit_UserProfile> _Applicant_Cards = new List<Edit_UserProfile>();

            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.Get_Company_Card_Details_By_Card_ID '" + ContactCardsID + "' ");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _Applicant_Cards.Add(new Edit_UserProfile()
                    {
                        ContactCardsID = dt.Rows[i]["ContactCardsID"].ToString(),
                        ContactID = dt.Rows[i]["ContactID"].ToString(),
                        CardNumber = dt.Rows[i]["CardNumber"].ToString(),
                        NameonCard = dt.Rows[i]["NameonCard"].ToString(),
                        CardNetworkcardTypeID = dt.Rows[i]["CardNetworkcardTypeID"].ToString(),
                        ExpireMonth = dt.Rows[i]["ExpireMonth"].ToString(),
                        ExpireYear = dt.Rows[i]["ExpireYear"].ToString(),
                    });
                }
            }
            return Json(_Applicant_Cards, JsonRequestBehavior.AllowGet);

        }
        //-----22jan------
        public ActionResult Get_Company_Card_Details(string CompanyID, string ContactCardsID)
        {

            // string ContactID = _cookies.GetCookies(Oxyzenapplicant_id.ToString());
            List<CompanyProfile> _ContactCard = new List<CompanyProfile>();

            DataTable Defaultcard = cons.GetRecordWithDataTable("exec ode.dbo.GetCompanyCard '" + CompanyID + "','" + ContactCardsID + "'");
            if (Defaultcard.Rows.Count > 0)
            {
                for (int i = 0; i < Defaultcard.Rows.Count; i++)
                {
                    _ContactCard.Add(new CompanyProfile()
                    {

                        ContactCardsID = Defaultcard.Rows[i]["ContactCardsID"].ToString(),
                        CardNumber = Defaultcard.Rows[i]["CardNumber"].ToString(),
                        NameonCard = Defaultcard.Rows[i]["NameonCard"].ToString(),
                        ExpireMonth = Defaultcard.Rows[i]["ExpireMonth"].ToString(),
                        ExpireYear = Defaultcard.Rows[i]["ExpireYear"].ToString(),
                        CardNetworkLogo = Defaultcard.Rows[i]["CardNetworkLogo"].ToString(),
                    });
                }
            }
            return PartialView("_PartialCompanyProfile_PaymentSection", _ContactCard);
        }
        public ActionResult Get_Company_Bank(string CompanyID, string ContactBankID)
        {
            List<CompanyProfile> _contactBank = new List<CompanyProfile>();
            DataTable Banks = cons.GetRecordWithDataTable("exec ode.dbo.Get_Company_Banks '" + CompanyID + "','" + ContactBankID + "'");
            if (Banks.Rows.Count > 0)
            {
                for (int i = 0; i < Banks.Rows.Count; i++)
                {
                    _contactBank.Add(new CompanyProfile()
                    {
                        ContactBankID = Banks.Rows[i]["ContactBankID"].ToString(),
                        Applicant_ID = Banks.Rows[i]["Applicant_ID"].ToString(),
                        Ifsc_code = Banks.Rows[i]["Ifsc_code"].ToString(),
                        Bank_id = Banks.Rows[i]["Bank_id"].ToString(),
                        Branch = Banks.Rows[i]["Branch"].ToString(),
                        account_type = Banks.Rows[i]["account_type"].ToString(),
                        Account_No = Banks.Rows[i]["Account_No"].ToString(),
                        PrimaryAccount = Banks.Rows[i]["PrimaryAccount"].ToString(),
                        Status = Banks.Rows[i]["Status"].ToString(),
                        BankAccountTypeDescription = Banks.Rows[i]["BankAccountTypeDescription"].ToString(),
                        BankSmallDisplayLogo = Banks.Rows[i]["BankSmallDisplayLogo"].ToString(),
                        BrnachADDRESS = Banks.Rows[i]["BrnachADDRESS"].ToString(),
                        BrnachCITY = Banks.Rows[i]["BrnachCITY"].ToString(),
                        BrnachDISTRICT = Banks.Rows[i]["BrnachDISTRICT"].ToString(),
                    });
                }
            }
            return PartialView("_PartialCompanyProfile_PaymentBank", _contactBank);
        }

        public ActionResult GetCompanyWalletAC(string CompanyID, string WalletID)
        {

            // string ContactID = _cookies.GetCookies(Oxyzenapplicant_id.ToString());
            List<CompanyProfile> _ContactWallet = new List<CompanyProfile>();

            DataTable Wallet = cons.GetRecordWithDataTable("exec ode.dbo.GetCompanyWalletAC '" + CompanyID + "','0'");
            if (Wallet.Rows.Count > 0)
            {
                for (int i = 0; i < Wallet.Rows.Count; i++)
                {
                    _ContactWallet.Add(new CompanyProfile()
                    {
                        ContactID = Wallet.Rows[i]["ContactID"].ToString(),
                        WalletID = Wallet.Rows[i]["WalletID"].ToString(),
                        WalletNetworkID = Wallet.Rows[i]["WalletNetworkID"].ToString(),
                        WalletAccountNumer = Wallet.Rows[i]["WalletAccountNumer"].ToString(),
                        LinkedMobileNo = Wallet.Rows[i]["LinkedMobileNo"].ToString(),
                        OpenedSince = Wallet.Rows[i]["OpenedSince"].ToString(),
                        Status = Wallet.Rows[i]["Status"].ToString(),
                        Primary = Wallet.Rows[i]["Primary"].ToString(),
                        Wallet_Network_Description = Wallet.Rows[i]["Wallet_Network_Description"].ToString(),
                        ImagePath = Wallet.Rows[i]["ImagePath"].ToString(),
                    });
                }
            }
            return PartialView("_PartialCompanyProfile_PaymentWallet", _ContactWallet);
        }

        public ActionResult GETCompanyUPIaddresses(string CompanyID)
        {

            // string ContactID = _cookies.GetCookies(Oxyzenapplicant_id.ToString());
            List<CompanyProfile> _ContactUpi = new List<CompanyProfile>();
            DataTable Upi = cons.GetRecordWithDataTable("exec ode.dbo.GETCompanyUPI @CompanyID='" + CompanyID + "'");
            if (Upi.Rows.Count > 0)
            {
                for (int i = 0; i < Upi.Rows.Count; i++)
                {
                    _ContactUpi.Add(new CompanyProfile()
                    {
                        ContactID = Upi.Rows[i]["ContactID"].ToString(),
                        UPIID = Upi.Rows[i]["UPIID"].ToString(),
                        UPIVirtualAddress = Upi.Rows[i]["UPIVirtualAddress"].ToString(),
                        Status = Upi.Rows[i]["Status"].ToString(),
                        Primary = Upi.Rows[i]["Primary"].ToString(),
                        UPIRefNo = Upi.Rows[i]["UPIRefNo"].ToString(),
                    });
                }
            }
            return PartialView("_PartialCompanyProfile_PaymentUPI", _ContactUpi);
        }

        public ActionResult GETCompanyNonBankingAccounts(string CompanyID, string UPIID)
        {

            // string ContactID = _cookies.GetCookies(Oxyzenapplicant_id.ToString());
            List<CompanyProfile> _contactNonBanking = new List<CompanyProfile>();
            DataTable NonBanks = cons.GetRecordWithDataTable("SELECT * FROM ODE.DBO.CompanyNonBankingAccounts WHERE CompanyID='" + CompanyID + "'");
            if (NonBanks.Rows.Count > 0)
            {
                for (int i = 0; i < NonBanks.Rows.Count; i++)
                {
                    _contactNonBanking.Add(new CompanyProfile()
                    {
                        AccountNumber = NonBanks.Rows[i]["AccountNumber"].ToString(),
                        BankAccountTypeId = NonBanks.Rows[i]["BankAccountTypeId"].ToString(),
                        AccountDescription = NonBanks.Rows[i]["AccountDescription"].ToString(),
                        AddressID = NonBanks.Rows[i]["AddressID"].ToString(),
                        NonBankCompanyID = NonBanks.Rows[i]["NonBankCompanyID"].ToString(),

                    });
                }
            }
            return PartialView("_PartialCompanyProfile_PaymentNonBanking", _contactNonBanking);
        }

        //22janEnd-----

        //04Fab
        public ActionResult EditBasicDetails(string Established_Since, int Company_ID, string Website_Url, string Subscription_Number)
        {

            //if (password.Trim() != "")
            //{
            //    password = _cookies.Encrypt(password.Trim());
            //}
            string applicant_id = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id.ToString()));
            //string applicant_id = _cookies.GetCookies(Oxyzenapplicant_id);
            string msg = "";
            //if (Company_ID > 0)
            //{
            //    DataTable dt = cons.GetRecordWithDataTable("update ode.dbo.Business_Firms set Established_Since='" + Established_Since + "',Website_Url='" + Website_Url + "',Subscription_Number='" + Subscription_Number + "' where Company_ID='" + Company_ID + "'");
            //    if (dt.Rows.Count > 0)
            //    {
            //        msg = dt.Rows[0][0].ToString();
            //    }
            //}
            string str = "";
            DateTime oDate = Convert.ToDateTime(Established_Since);
            Established_Since = oDate.ToString("MM/dd/yyyy hh:mm tt");
            str = "exec ode.dbo.[ode_insert_business_firms] @Action='Update',@name='',@Company_Typeid='0',@TaxStatusID='0',@Established_Since='" + Established_Since + @"',
                    @Website_Url='" + Website_Url + @"',@Profile='',@Active='',@Subscription_Number='',@Applicant_ID='',
                    @CompanyLogo='',@CompanyBanner='',@PageTypeID='',@PageCategoryID='',@EditLocked='',@CompanyID= '" + Company_ID + "'";


            DataTable dt = cons.GetRecordWithDataTable(str);
            return Json(new { msg = msg, islogin = true }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetcompanyProfileBasicdetails(string Company_ID)
        {
            List<CompanyProfile> _CompanyProfile = new List<CompanyProfile>();
            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.GetcompanyProfileBasicdetails @Company_ID='" + Company_ID + "'");

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _CompanyProfile.Add(new CompanyProfile()
                    {
                        Established_Since = dt.Rows[i]["Established_Since"].ToString(),
                        Website_Url = dt.Rows[i]["Website_Url"].ToString(),
                        //Subscription_Number = dt.Rows[i]["Subscription_Number"].ToString(),


                    });
                }
            }


            return Json(_CompanyProfile, JsonRequestBehavior.AllowGet);
            //return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public ActionResult UpdateCompanyLogo(int Company_ID)
        {
            int i = 0;
            //var newapplicantid = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id.ToString()));
            //var newapplicantid = ContactID;
            var data = new NewProfileModel();
            string path = "";
            string msg = "";
            //path = Server.MapPath(file.FileName);
            HttpPostedFileBase fileProfile;
            fileProfile = Request.Files[0];
            DataTable dt;
            if (fileProfile != null)
            {
                string dtaa = Guid.NewGuid() + System.IO.Path.GetExtension(fileProfile.FileName);
                string pathdatabase = "IMG_CompanyLogo";
                if (Company_ID > 0)
                {
                    dt = cons.GetRecordWithDataTable("update ode.dbo.Business_Firms set CompanyLogo='" + "/" + pathdatabase + "/" + dtaa + "' where Company_ID='" + Company_ID + "'");
                    _AmazonUploader.sendMyFileToS3(fileProfile.InputStream, "ode.oxyzen", pathdatabase, dtaa);
                }
                else
                {
                    msg = "Error";
                }
            }

            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public ActionResult UpdateCompanyBanner(int Company_ID)
        {
            int i = 0;
            //var newapplicantid = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id.ToString()));
            //var newapplicantid = ContactID;
            var data = new NewProfileModel();
            string path = "";
            string msg = "";
            //path = Server.MapPath(file.FileName);
            HttpPostedFileBase fileProfile;
            fileProfile = Request.Files[0];
            DataTable dt;
            if (fileProfile != null)
            {
                string dtaa = Guid.NewGuid() + System.IO.Path.GetExtension(fileProfile.FileName);
                string pathdatabase = "IMG_CompanyLogo";
                if (Company_ID > 0)
                {
                    dt = cons.GetRecordWithDataTable("update ode.dbo.Business_Firms set CompanyBanner='" + "/" + pathdatabase + "/" + dtaa + "' where Company_ID='" + Company_ID + "'");
                    _AmazonUploader.sendMyFileToS3(fileProfile.InputStream, "ode.oxyzen", pathdatabase, dtaa);
                }
                else
                {
                    msg = "Error";
                }
            }

            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public Boolean Delete_Company(int Company_ID)
        {
            int i = 0;
            i = cons.InsertUpdateCommand("exec ODE.dbo.ode_delete_company  '" + Company_ID + "'");
            return true;
        }
        public Boolean Delete_Company_Address(string CompanyAddressID, string Company_Address_TypeID)
        {
            int i = 0;
            //i = cons.InsertUpdateCommand("exec ODE.dbo.DeleteCompanyAddresses  @CompanyIDAddress='" + CompanyIDAddress + "',@IDValueAddress='" + IDValueAddress + "'");
            i = cons.InsertUpdateCommand("exec ode.dbo.[ode_Insert_Company_Addresses] @Action='Delete',@CompanyID='0',@CompanyAddressID='"+ CompanyAddressID + @"',
                    @Company_Address_TypeID='"+ Company_Address_TypeID + "',@address1='',@address2='',@country_ID=0,@State_ID=0,@District_ID=0,@region_ID=0,@Locality_ID=0,@Pincode='',@longitude='',@lattitude='',@Landmark=''");

            return true;
        }
        public Boolean Delete_CompanyBanks(int rowid)
        {
            int i = 0;
            string CustomerID = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id.ToString())).ToString();
            i = cons.InsertUpdateCommand("exec ODE.dbo.Delelte_CompanyBank  '" + rowid + "'");
            return true;
        }
        public Boolean Save_Company_Bank(string CompanyID, string bank_name, string bank_Ifsc_code, string Account_Type, string Account_Number, string BankID, string rowid, string type)
        {
            string ContactID = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id.ToString())).ToString();
            int oj = cons.InsertUpdateCommand("exec ode.dbo.[Add_Company_Bank] '" + ContactID + "','" + CompanyID + "','" + bank_name + "','" + bank_Ifsc_code + "','" + Account_Type + "','" + Account_Number + "','" + BankID + "','" + rowid + "','" + type + "' ");
            return true;
        }
        public Boolean Update_Company_Bank(string bank_name, string bank_Ifsc_code, string Account_Type, string Account_Number, int BankID, int rowid)
        {
            string CustomerID = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id.ToString())).ToString();
            int oj = cons.InsertUpdateCommand("exec ode.dbo.[Add_Company_Bank] '" + CustomerID + "','" + bank_name + "','" + bank_Ifsc_code + "','" + Account_Type + "','" + Account_Number + "','" + BankID + "' ,'" + rowid + "','update'");
            return true;
        }

        public ActionResult Get_Company_Banks_Details(string CompanyID, string ContactBankID = "0")
        {
            //string CustomerID = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id.ToString())).ToString();
            List<Edit_UserProfile> _Applicant_Banks_Details = new List<Edit_UserProfile>();
            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.Get_Company_Banks '" + CompanyID + "','" + ContactBankID + "' ");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _Applicant_Banks_Details.Add(new Edit_UserProfile()
                    {
                        rowid = dt.Rows[i]["ContactBankID"].ToString(),
                        Applicant_ID = dt.Rows[i]["Applicant_ID"].ToString(),
                        Ifsc_code = dt.Rows[i]["Ifsc_code"].ToString(),
                        Branch = dt.Rows[i]["Branch"].ToString(),
                        account_type = dt.Rows[i]["account_type"].ToString(),
                        Account_No = dt.Rows[i]["Account_No"].ToString(),
                        BankAccountTypeDescription = dt.Rows[i]["BankAccountTypeDescription"].ToString(),
                        BankSmallDisplayLogo = dt.Rows[i]["BankSmallDisplayLogo"].ToString(),
                        BrnachADDRESS = dt.Rows[i]["BrnachADDRESS"].ToString(),
                        BrnachCITY = dt.Rows[i]["BrnachCITY"].ToString(),
                        BrnachDISTRICT = dt.Rows[i]["BrnachDISTRICT"].ToString(),
                        BrnachSTATE = dt.Rows[i]["BrnachSTATE"].ToString(),
                        Bank_id = dt.Rows[i]["Bank_id"].ToString(),
                        BankLongName = dt.Rows[i]["BankLongName"].ToString(),
                        Customername = dt.Rows[i]["Customername"].ToString(),


                    });
                }
            }
            return Json(_Applicant_Banks_Details, JsonRequestBehavior.AllowGet);
        }

        public Boolean InsertCompanyWalletAC(string CompanyID, string @WalletID, string @WalletNetworkID, string @WalletAccountNo, string @LinkedMobileNo, string @Status, string @Primary, string @type)
        {
            string CustomerID = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id.ToString())).ToString();
            int oj = cons.InsertUpdateCommand("exec ode.dbo.[InsertCompanyWallet] @CompanyID='" + CompanyID + "', @WalletID='" + @WalletID + "',@ContactID = '" + CustomerID + "',@WalletNetworkID = '" + @WalletNetworkID + "',@WalletAccountNo = '" + @LinkedMobileNo + "',@LinkedMobileNo='" + @LinkedMobileNo + "',@Status='Active',@Primary='',@type='" + @type + "'");
            return true;
        }
        public Boolean DeleteCompanyWalletAccount(int WalletID)
        {
            int i = 0;
            string CustomerID = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id.ToString())).ToString();
            i = cons.InsertUpdateCommand("exec ODE.dbo.Delelte_CompanyWallet  '" + WalletID + "'");
            return true;
        }
        public ActionResult GetCompanyWallitACcount(string WalletID = "0", string CompanyID = "")
        {
            //string CustomerID = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id.ToString())).ToString();
            List<Edit_UserProfile> _GetApplicantWallitAccounts = new List<Edit_UserProfile>();
            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.GetCompanyWalletAC '" + CompanyID + "',@WalletID='" + WalletID + "' ");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _GetApplicantWallitAccounts.Add(new Edit_UserProfile()
                    {
                        Wallet_Network_Description = dt.Rows[i]["Wallet_Network_Description"].ToString(),
                        Primary = dt.Rows[i]["Primary"].ToString(),
                        Status = dt.Rows[i]["Status"].ToString(),
                        WalletAccountNo = dt.Rows[i]["WalletAccountNumer"].ToString(),
                        WalletID = dt.Rows[i]["WalletID"].ToString(),
                        LinkedMobileNo = dt.Rows[i]["LinkedMobileNo"].ToString(),
                        WalletNetworkID = dt.Rows[i]["WalletNetworkID"].ToString(),
                        ImagePath = dt.Rows[i]["ImagePath"].ToString(),

                    });
                }
            }
            return Json(_GetApplicantWallitAccounts, JsonRequestBehavior.AllowGet);
        }

        public Boolean CompanyUPIaddresses(string UPIID, string CompanyID, string AutoID = "", string UPIVirtualAddress = "", string Status = "", string Primary = "1", string flag = "")
        {
            string CustomerID = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id.ToString())).ToString();
            int oj = cons.InsertUpdateCommand("exec ode.dbo.[InsertUpdateCompanyUPI] @CompanyID='" + CompanyID + "', @ContactID='" + CustomerID + "',@UPIID='" + UPIID + "',@UPIVirtualAddress='" + UPIVirtualAddress + "',@Primary='" + Primary + "'");
            return true;
        }
        public Boolean DeleteCompanyUPIAccount(string upiid)
        {
            //string CustomerID = _cookies.GetCookies(Oxyzenapplicant_id.ToString());
            int oj = cons.InsertUpdateCommand("delete from ode.dbo.CompanyUPIaddresses where UPIID='" + upiid + "'");
            return true;
        }
        public ActionResult GETBHIMUPICompanyAccounts(int CompanyID, string upiid)
        {
            //  string CustomerID = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id.ToString())).ToString();
            Edit_UserProfile _login = new Edit_UserProfile();
            List<Edit_UserProfile> _GetApplicantWallitAccounts = new List<Edit_UserProfile>();
            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.GETCompanyUPIaddresses @CompanyID='" + CompanyID + "', @UPIID='" + upiid + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _GetApplicantWallitAccounts.Add(new Edit_UserProfile()
                    {
                        ContactID = dt.Rows[i]["ContactID"].ToString(),
                        UPIID = dt.Rows[i]["UPIID"].ToString(),
                        UPIVirtualAddress = dt.Rows[i]["UPIVirtualAddress"].ToString(),
                        Status = dt.Rows[i]["Status"].ToString(),
                        Primary = dt.Rows[i]["Primary"].ToString(),
                        UPIRefNo = dt.Rows[i]["UPIRefNo"].ToString(),
                    });
                }
            }
            return Json(_GetApplicantWallitAccounts, JsonRequestBehavior.AllowGet);
        }


        public ActionResult BindStateAPI(string CountryId)
        {
            return Json(BindState(CountryId), JsonRequestBehavior.AllowGet);
        }
        public ActionResult BindDistrictAPI(string StateID)
        {
            return Json(BindDistrict(StateID), JsonRequestBehavior.AllowGet);
        }
        public ActionResult BindRegionAPI(string DistrictID)
        {
            return Json(BindRegion(DistrictID), JsonRequestBehavior.AllowGet);
        }
        public ActionResult BindLocalityAPI(string RegionID)
        {
            return Json(BindLocality(RegionID), JsonRequestBehavior.AllowGet);
        }
        public ActionResult BindLandmarkAPI(string LocalityID)
        {
            return Json(BindLandmark(LocalityID), JsonRequestBehavior.AllowGet);
        }

        public List<Roles> BindRoles(string CompanyID)
        {
            List<Roles> _Roles = new List<Roles>();
            //DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.[bindcompanyDesignation]");
            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.ode_insert_roles @RoleID='0',@WebsiteID='9',@CompanyID='" + CompanyID + "',@RoleDescription ='',@flag='SHOW'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _Roles.Add(new Roles()
                    {
                        RoleID = dt.Rows[i]["RoleID"].ToString(),
                        RoleName = dt.Rows[i]["RoleDescription"].ToString(),
                    });
                }
            }
            return _Roles;
        }
        public ActionResult CompanyRoles(string CompanyID,string CompanyFeedChannelID="0")
        {// also used in sales.net
            List<Roles> _Roles = new List<Roles>();
            //DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.[bindcompanyDesignation]");
            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.ode_insert_roles @RoleID='0',@CompanyID='" + CompanyID + "',@CompanyFeedChannelID='" + CompanyFeedChannelID + "',@RoleDescription ='',@flag='SHOW'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _Roles.Add(new Roles()
                    {
                        RoleID = dt.Rows[i]["RoleID"].ToString(),
                        RoleName = dt.Rows[i]["RoleDescription"].ToString(),
                    });
                }
            }
            return Json(_Roles, JsonRequestBehavior.AllowGet);
        }
        public ActionResult CompanyDesignation(string CompanyID, string CompanyFeedChannelID = "0")
        { // also used in sales.net
            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.ode_Insert_CompanyDesignation @Action='Get',@CompanyDesignatonID='0',@CompanyID='" + CompanyID + @"',
                        @CompanyFeedChannelID='" + CompanyFeedChannelID + "',@Designation='',@JobDescription='',@DetailedProfile=''");
            List<CompanyDesignations> _CompanyDesignations = new List<CompanyDesignations>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _CompanyDesignations.Add(new CompanyDesignations()
                    {
                        CompanyDesignationID = dt.Rows[i]["CompanyDesignationID"].ToString(),
                        Designations = dt.Rows[i]["Designations"].ToString(),                        
                    });
                }
            }
            return Json(_CompanyDesignations, JsonRequestBehavior.AllowGet);
        }
        public List<BindCompanyAddressType> BindCompanyAddressType()
        {
            List<BindCompanyAddressType> _BindCompanyAddressType = new List<BindCompanyAddressType>();
            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.bindCompanyAddressType");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _BindCompanyAddressType.Add(new BindCompanyAddressType()
                    {
                        Company_Address_Type = dt.Rows[i]["Company_Address_Type"].ToString(),
                        Company_Address_TypeID = dt.Rows[i]["Company_Address_TypeID"].ToString(),
                    });
                }
            }
            return _BindCompanyAddressType;
        }
        public List<Country> BindCountry()
        {
            List<Country> _Country = new List<Country>();
            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.show_country_name");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _Country.Add(new Country()
                    {
                        country_id = dt.Rows[i]["country_id"].ToString(),
                        name = dt.Rows[i]["name"].ToString(),
                    });
                }
            }
            return _Country;
        }
        public List<State_Address> BindState(string CountryId)
        {
            List<State_Address> _State_Address = new List<State_Address>();
            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.show_state_name @country_id='" + int.Parse(CountryId) + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _State_Address.Add(new State_Address()
                    {
                        State_Id = dt.Rows[i]["State_Id"].ToString(),
                        State_Name = dt.Rows[i]["State_Name"].ToString(),
                    });
                }
            }
            return _State_Address;
        }
        public List<District_Address> BindDistrict(string StateID)
        {
            List<District_Address> _District_Address = new List<District_Address>();
            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.show_district2 @state_id='" + int.Parse(StateID) + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _District_Address.Add(new District_Address()
                    {
                        district_id = dt.Rows[i]["district_id"].ToString(),
                        district_name = dt.Rows[i]["district_name"].ToString(),
                    });
                }
            }
            return _District_Address;
        }
        public List<Region_Address> BindRegion(string DistrictID)
        {
            List<Region_Address> _Region_Address = new List<Region_Address>();
            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.show_region @district_id='" + int.Parse(DistrictID) + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _Region_Address.Add(new Region_Address()
                    {
                        region_id = dt.Rows[i]["region_id"].ToString(),
                        region_name = dt.Rows[i]["region_name"].ToString(),
                    });
                }
            }
            return _Region_Address;
        }
        public List<Locality_Address> BindLocality(string regionID)
        {
            List<Locality_Address> _Locality_Address = new List<Locality_Address>();
            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.showlocality @region_id='" + int.Parse(regionID) + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _Locality_Address.Add(new Locality_Address()
                    {
                        locality_id = dt.Rows[i]["locality_id"].ToString(),
                        locality_name = dt.Rows[i]["locality_name"].ToString(),
                    });
                }
            }
            return _Locality_Address;
        }
        public List<Landmark_Address> BindLandmark(string localityID)
        {
            List<Landmark_Address> _Landmark_Address = new List<Landmark_Address>();
            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.bindLandmarkName @locality_id='" + int.Parse(localityID) + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _Landmark_Address.Add(new Landmark_Address()
                    {
                        Id = dt.Rows[i]["Id"].ToString(),
                        Landmark_Name = dt.Rows[i]["Landmark_Name"].ToString(),
                    });
                }
            }
            return _Landmark_Address;
        }






        //-----------------------------

        public List<BankAccountType> BindBankAccountType()
        {
            DataTable dt = cons.GetRecordWithDataTable(" exec ode.dbo.show_BankAccountType ");
            List<BankAccountType> _BankAccountType = new List<BankAccountType>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _BankAccountType.Add(new BankAccountType()
                    {
                        BankAccountTypeID = dt.Rows[i]["BankAccountTypeID"].ToString(),
                        BankAccountTypeDescription = dt.Rows[i]["BankAccountTypeDescription"].ToString(),

                    });
                }
            }
            return _BankAccountType;
        }
        public List<CompanyID> BindCompanyID()
        {
            DataTable dt = cons.GetRecordWithDataTable(" exec ode.dbo.bindCompany ");
            List<CompanyID> _CompanyID = new List<CompanyID>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _CompanyID.Add(new CompanyID()
                    {
                        Company_ID = dt.Rows[i]["firm_id"].ToString(),
                        Company_Name = dt.Rows[i]["name"].ToString(),

                    });
                }
            }
            return _CompanyID;
        }
        public List<CardCurrency> BindCurrency()
        {
            DataTable dt = cons.GetRecordWithDataTable(" exec ode.dbo.BindCurrencywithoutcountry ");
            List<CardCurrency> _CardCurrency = new List<CardCurrency>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _CardCurrency.Add(new CardCurrency()
                    {
                        CurrencyID = dt.Rows[i]["currencyid"].ToString(),
                        CurrencyName = dt.Rows[i]["currency"].ToString(),

                    });
                }
            }
            return _CardCurrency;
        }
        public List<BindCompanyDesignation> BindCompanyDesignation()
        {
            List<BindCompanyDesignation> _BindCompanyDesignation = new List<BindCompanyDesignation>();
            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.bindcompanyDesignation");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _BindCompanyDesignation.Add(new BindCompanyDesignation()
                    {
                        CompanyDesignationid = dt.Rows[i]["CompanyDesignationid"].ToString(),
                        Designatios = dt.Rows[i]["Designatios"].ToString(),
                    });
                }
            }
            return _BindCompanyDesignation;
        }
        public List<CompanyAddress> ProfileCompanyAddress(string companyId)
        {
            List<CompanyAddress> _CompanyAddress = new List<CompanyAddress>();
            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.ShowCompanyAddressesProfile '" + int.Parse(companyId) + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _CompanyAddress.Add(new CompanyAddress()
                    {
                        //Company_ID = dt.Rows[i]["Company_ID"].ToString(),
                        //CompanyAddressID = dt.Rows[i]["CompanyAddressID"].ToString(),
                        //Company_Address_TYpe = dt.Rows[i]["Company_Address_TYpe"].ToString(),
                        //address = dt.Rows[i]["address"].ToString(),
                        //country = dt.Rows[i]["country"].ToString(),
                        //State = dt.Rows[i]["State"].ToString(),
                        //district = dt.Rows[i]["district"].ToString(),
                        //region = dt.Rows[i]["region"].ToString(),
                        //Locality = dt.Rows[i]["Locality"].ToString(),
                        //Pincode = dt.Rows[i]["Pincode"].ToString(),
                        //longitude = dt.Rows[i]["longitude"].ToString(),
                        //lattitude = dt.Rows[i]["lattitude"].ToString(),
                        //Landmark = dt.Rows[i]["Landmark"].ToString(),
                    });
                }
            }
            return _CompanyAddress;
        }
        public List<Companyregistration> ProfileCompanyRegistration(string companyId)
        {
            List<Companyregistration> _Companyregistration = new List<Companyregistration>();
            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.ShowCompanyRegistrations " + int.Parse(companyId));
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _Companyregistration.Add(new Companyregistration()
                    {
                        AutoId = dt.Rows[i]["AutoId"].ToString(),
                        RECID = dt.Rows[i]["RECID"].ToString(),
                        Company_ID = dt.Rows[i]["Company_ID"].ToString(),
                        RegistrationType = dt.Rows[i]["RegistrationType"].ToString(),
                        RegistrationNumber = dt.Rows[i]["RegistrationNumber"].ToString(),
                        RegistrationSince = dt.Rows[i]["RegistrationSince"].ToString(),
                        Validupto = dt.Rows[i]["Validupto"].ToString(),
                    });
                }
            }
            return _Companyregistration;
        }
        public List<CompanyDesignations> ProfileCompanyDesignations(string companyId)
        {
            List<CompanyDesignations> _Companyregistration = new List<CompanyDesignations>();
            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.GetCompanyDesignation'" + int.Parse(companyId) + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _Companyregistration.Add(new CompanyDesignations()
                    {
                        Company_ID = dt.Rows[i]["Company_ID"].ToString(),
                        CompanyDesignation = dt.Rows[i]["CompanyDesignation"].ToString(),
                        ReportingTo_DesignationID = dt.Rows[i]["ReportingTo_DesignationID"].ToString(),
                        CompanyDesignationID = dt.Rows[i]["CompanyDesignationID"].ToString(),
                        Job_Description = dt.Rows[i]["Job_Description"].ToString(),
                        Detailed_Profile = dt.Rows[i]["Detailed_Profile"].ToString(),
                        AutoId = dt.Rows[i]["AutoId"].ToString(),

                    });
                }
            }
            return _Companyregistration;
        }
        public List<CompanyExecutives> ProfileCompanyExecutives(string companyId)
        {
            List<CompanyExecutives> _CompanyExecutives = new List<CompanyExecutives>();
            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.ShowCompanyExecutives_Profile'" + int.Parse(companyId) + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _CompanyExecutives.Add(new CompanyExecutives()
                    {
                        AutoId = dt.Rows[i]["AutoId"].ToString(),
                        Company = dt.Rows[i]["Company"].ToString(),
                        Company_ID = dt.Rows[i]["Company_ID"].ToString(),
                        CompanyDesignation = dt.Rows[i]["CompanyDesignation"].ToString(),
                        Role = dt.Rows[i]["Role"].ToString(),
                        COmpanyAddress = dt.Rows[i]["COmpanyAddress"].ToString(),
                        //Contact = dt.Rows[i]["Contact"].ToString(),
                        From_Date = dt.Rows[i]["From_Date"].ToString(),
                        To_Date = dt.Rows[i]["To_Date"].ToString(),
                        Status = dt.Rows[i]["Status"].ToString(),
                        WeeklyoffDay = dt.Rows[i]["WeeklyoffDay"].ToString(),
                        FromHours = dt.Rows[i]["FromHours"].ToString(),
                        ToHours = dt.Rows[i]["ToHours"].ToString(),
                        //CountryID = dt.Rows[i]["CountryID"].ToString(),
                        //StateID = dt.Rows[i]["StateID"].ToString(),
                        CityID = dt.Rows[i]["CityID"].ToString(),
                        LocalityID = dt.Rows[i]["LocalityID"].ToString(),
                    });
                }
            }
            return _CompanyExecutives;
        }
        public List<CompanyBankAccounts> ProfileCompanyBankAccounts(string companyId)
        {
            List<CompanyBankAccounts> _CompanyBankAccounts = new List<CompanyBankAccounts>();
            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.showcompanybankaccounts'" + int.Parse(companyId) + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _CompanyBankAccounts.Add(new CompanyBankAccounts()
                    {
                        ID = dt.Rows[i]["ID"].ToString(),
                        Company_id = dt.Rows[i]["Company_id"].ToString(),
                        Bank_id = dt.Rows[i]["Bank_id"].ToString(),
                        BANK = dt.Rows[i]["BANK"].ToString(),
                        BRANCH = dt.Rows[i]["BRANCH"].ToString(),
                        Bankroutecode = dt.Rows[i]["Bankroutecode"].ToString(),
                        Bankswiftcode = dt.Rows[i]["Bankswiftcode"].ToString(),
                        Bankbranchcode = dt.Rows[i]["Bankbranchcode"].ToString(),
                        BankAccounttypeID = dt.Rows[i]["BankAccounttypeID"].ToString(),
                        BankAccountTypeDescription = dt.Rows[i]["BankAccountTypeDescription"].ToString(),
                        BankAccountnumber = dt.Rows[i]["BankAccountnumber"].ToString(),
                        status = dt.Rows[i]["status"].ToString(),
                        AccountName = dt.Rows[i]["AccountName"].ToString(),
                        OpenedSince = dt.Rows[i]["OpenedSince"].ToString(),
                        Operation = dt.Rows[i]["Operation"].ToString(),
                        MinCount = dt.Rows[i]["MinCount"].ToString(),
                        PrimaryAccount = dt.Rows[i]["PrimaryAccount"].ToString(),

                    });
                }
            }
            return _CompanyBankAccounts;
        }
        public List<CompanyNonBankingAccounts> ProfileCompanyNonBankingAccounts(string companyId)
        {
            List<CompanyNonBankingAccounts> _CompanyNonBankingAccounts = new List<CompanyNonBankingAccounts>();
            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.getCompanyNonBankingAccount'" + int.Parse(companyId) + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _CompanyNonBankingAccounts.Add(new CompanyNonBankingAccounts()
                    {
                        NonBankAccountID = dt.Rows[i]["NonBankAccountID"].ToString(),
                        CompanyID = dt.Rows[i]["CompanyID"].ToString(),
                        NonBankCompanyID = dt.Rows[i]["NonBankCompanyID"].ToString(),
                        AddressID = dt.Rows[i]["AddressID"].ToString(),
                        AccountNumber = dt.Rows[i]["AccountNumber"].ToString(),
                        BankAccountTypeId = dt.Rows[i]["BankAccountType"].ToString(),
                        BankAccountType = dt.Rows[i]["BankAccountTypeId"].ToString(),
                        AccountDescription = dt.Rows[i]["AccountDescription"].ToString(),
                        OpenedSince = dt.Rows[i]["OpenedSince"].ToString(),
                        Operation = dt.Rows[i]["Operation"].ToString(),
                        MinCount = dt.Rows[i]["MinCount"].ToString(),
                        Status = dt.Rows[i]["Status"].ToString(),
                    });
                }
            }
            return _CompanyNonBankingAccounts;
        }
        public List<CompanyCreditCard> ProfileCompanyCreditCard(string companyId)
        {
            List<CompanyCreditCard> _CompanyCreditCard = new List<CompanyCreditCard>();
            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.getCompanyCards'" + int.Parse(companyId) + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _CompanyCreditCard.Add(new CompanyCreditCard()
                    {
                        CompanyCardsID = dt.Rows[i]["CompanyCardsID"].ToString(),
                        CompanyID = dt.Rows[i]["CompanyID"].ToString(),
                        ContactID = dt.Rows[i]["ContactID"].ToString(),
                        CardNumber = dt.Rows[i]["CardNumber"].ToString(),
                        NameOnCard = dt.Rows[i]["NameOnCard"].ToString(),
                        ExpireMonth = dt.Rows[i]["ExpireMonth"].ToString(),
                        ExpireYear = dt.Rows[i]["ExpireYear"].ToString(),
                        CVV = dt.Rows[i]["CVV"].ToString(),
                        CardType = dt.Rows[i]["CardType"].ToString(),
                        CardIssuer = dt.Rows[i]["CardIssuer"].ToString(),
                        LinkedBankAccount = dt.Rows[i]["LinkedBankAccount"].ToString(),
                        Currency = dt.Rows[i]["Currency"].ToString(),
                        AutoLimitAmount = dt.Rows[i]["AutoLimitAmount"].ToString(),
                        Daylimit = dt.Rows[i]["Daylimit"].ToString(),
                        Monthlimit = dt.Rows[i]["Monthlimit"].ToString(),
                        OpenedSince = dt.Rows[i]["OpenedSince"].ToString(),
                        CardPurpose = dt.Rows[i]["CardPurpose"].ToString(),
                        Addedon = dt.Rows[i]["Addedon"].ToString(),
                        LastDrawnon = dt.Rows[i]["LastDrawnon"].ToString(),
                        Status = dt.Rows[i]["Status"].ToString(),
                        Primary = dt.Rows[i]["Primary"].ToString(),
                    });
                }
            }
            return _CompanyCreditCard;
        }


        [HttpPost]
        public ActionResult Insert_CompanyCards(string CompanyID, string CardNumber, string NameOnCard, string ExpireMonth, string ExpireYear, string CVV, string CardType, string CardIssuer, string LinkedBankAccount, string Currency, string AutoLimitAmount, string Daylimit, string Monthlimit, string OpenedSince, string CardPurpose, string Addedon, string LastDrawnon, string Status, string Primary)
        {
            var ContactID = cookies.StringEncryptor.Decrypt(_cookies.GetCookies((Oxyzenapplicant_id.ToString())));
            bool msg = false;
            int r = cons.InsertUpdateCommand("exec ode.dbo.InsertCompanycards @CompanyID='" + CompanyID + "',@ContactID='" + ContactID + "',@CardNumber= '" + CardNumber + "', @NameOnCard = '" + NameOnCard + "', @ExpireMonth = '" + ExpireMonth + "',@ExpireYear = '" + ExpireYear + "', @CVV = '" + CVV + "', @CardType = '" + CardType + "',@CardIssuer = '" + CardIssuer + "', @LinkedBankAccount = '" + LinkedBankAccount + "', @Currency = '" + Currency + "',@AutoLimitAmount = '" + AutoLimitAmount + "', @Daylimit = '" + Daylimit + "', @Monthlimit = '" + Monthlimit + "',@OpenedSince = '" + OpenedSince + "', @CardPurpose = '" + CardPurpose + "', @Addedon = '" + Addedon + "',@LastDrawnon = '" + LastDrawnon + "', @Status = '" + Status + "', @Primary = '" + Primary + "'");
            if (r == 1)
            {
                msg = true;
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        //public ActionResult Update_CompanyCards(string CompanyCardsID, string CompanyID, string CardNumber, string NameOnCard, string ExpireMonth, string ExpireYear, string CVV, string CardType, string CardIssuer, string LinkedBankAccount, string Currency, string AutoLimitAmount, string Daylimit, string Monthlimit, string OpenedSince, string CardPurpose, string Addedon, string LastDrawnon, string Status, string Primary)
        //{
        //    var ContactID = cookies.StringEncryptor.Decrypt(_cookies.GetCookies((Oxyzenapplicant_id.ToString())));
        //    bool msg = false;
        //    int r = cons.InsertUpdateCommand("exec ode.dbo.UpdateCompanycard @CompanyCardsID='" + CompanyCardsID + "',@CompanyID='" + CompanyID + "',@ContactID='" + ContactID + "',@CardNumber= '" + CardNumber + "', @NameOnCard = '" + NameOnCard + "', @ExpireMonth = '" + ExpireMonth + "',@ExpireYear = '" + ExpireYear + "', @CVV = '" + CVV + "', @CardType = '" + CardType + "',@CardIssuer = '" + CardIssuer + "', @LinkedBankAccount = '" + LinkedBankAccount + "', @Currency = '" + Currency + "',@AutoLimitAmount = '" + AutoLimitAmount + "', @Daylimit = '" + Daylimit + "', @Monthlimit = '" + Monthlimit + "',@OpenedSince = '" + OpenedSince + "', @CardPurpose = '" + CardPurpose + "', @Addedon = '" + Addedon + "',@LastDrawnon = '" + LastDrawnon + "', @Status = '" + Status + "', @Primary = '" + Primary + "'");
        //    if (r == 1)
        //    {
        //        msg = true;
        //    }
        //    return Json(msg, JsonRequestBehavior.AllowGet);
        //}
        public ActionResult Update_CompanyCards(string CompanyCardsID, string CompanyID, string CardNumber, string NameOnCard, string ExpireMonth, string ExpireYear, string CVV, string CardType, string CardIssuer, string LinkedBankAccount, string Currency, string AutoLimitAmount, string Daylimit, string Monthlimit, string OpenedSince, string CardPurpose, string Addedon, string LastDrawnon, string Status, string Primary)
        {
            var ContactID = cookies.StringEncryptor.Decrypt(_cookies.GetCookies((Oxyzenapplicant_id.ToString())));
            bool msg = false;
            int r = cons.InsertUpdateCommand("exec ode.dbo.UpdateCompanycard @CompanyCardsID='" + CompanyCardsID + "',@CompanyID='" + CompanyID + "',@ContactID='" + ContactID + "',@CardNumber= '" + CardNumber + "', @NameOnCard = '" + NameOnCard + "', @ExpireMonth = '" + ExpireMonth + "',@ExpireYear = '" + ExpireYear + "', @CVV = '" + CVV + "', @CardType = '" + CardType + "',@CardIssuer = '" + CardIssuer + "', @LinkedBankAccount = '" + LinkedBankAccount + "', @Currency = '" + Currency + "',@AutoLimitAmount = '" + AutoLimitAmount + "', @Daylimit = '" + Daylimit + "', @Monthlimit = '" + Monthlimit + "',@OpenedSince = '" + OpenedSince + "', @CardPurpose = '" + CardPurpose + "', @Addedon = '" + Addedon + "',@LastDrawnon = '" + LastDrawnon + "', @Status = '" + Status + "', @Primary = '" + Primary + "'");
            if (r == 1)
            {
                msg = true;
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }


        //-----------Sonu---------------

        //End--Companyprofilepage--------
        //06Fab2020

        public ActionResult ProfileCompanyAdd(string CompanyID = "",string FromType="")
        {
            string applicant_id = cookies.StringEncryptor.Decrypt(_cookies.GetCookies(Oxyzenapplicant_id.ToString()));

            Company _Company = new Company();
            List<CompanyProfile> _ContactCard = new List<CompanyProfile>();
            List<CompanyProfile> _ContactWallet = new List<CompanyProfile>();
            List<CompanyProfile> _ContactUpi = new List<CompanyProfile>();
            List<CompanyProfile> _contactBank = new List<CompanyProfile>();
            List<CompanyProfile> _contactNonBanking = new List<CompanyProfile>();
            List<CompanyProfile> _CardDefault = new List<CompanyProfile>();
            List<CompanyProfile> _WalletDefault = new List<CompanyProfile>();
            List<CompanyProfile> _UpiDefault = new List<CompanyProfile>();
            List<CompanyProfile> _BanksDefault = new List<CompanyProfile>();
            _Company.CardDefault = _CardDefault;
            _Company.WalletDefault = _WalletDefault;
            _Company.UpiDefault = _UpiDefault;
            _Company.BanksDefault = _BanksDefault;
            _Company._contactNonBanking = _contactNonBanking;
            _Company._contactBank = _contactBank;
            _Company._ContactUpi = _ContactUpi;
            _Company._ContactWallet = _ContactWallet;
            _Company._ContactCard = _ContactCard;
            _Company.Loginapplicant_id = applicant_id;
            _Company.FromType = FromType;

            //return PartialView("_PartialRegisterCompanyListing", _Company);
            return PartialView("ProfileCompanyAdd", _Company);
        }
        public List<CompanyEntityType> BindCompanyEntityType()
        {
            List<CompanyEntityType> _CompanyEntityType = new List<CompanyEntityType>();
            DataTable dt = cons.GetRecordWithDataTable("exec easyloandeal_com.dbo.bind_company_type");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _CompanyEntityType.Add(new CompanyEntityType()
                    {
                        Company_typeid = int.Parse(dt.Rows[i]["Company_typeid"].ToString()),
                        type_desc = dt.Rows[i]["type_desc"].ToString(),
                    });
                }

            }
            return _CompanyEntityType;
        }
        public List<TaxStatus> BindTaxStatus()
        {
            List<TaxStatus> _TaxStatus = new List<TaxStatus>();
            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.[bind_CompanyTaxStatusID]");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _TaxStatus.Add(new TaxStatus()
                    {
                        TaxStatusID = int.Parse(dt.Rows[i]["TaxStatusID"].ToString()),
                        TaxStatusDescription = dt.Rows[i]["TaxStatusDescription"].ToString()
                    });
                }
            }
            return _TaxStatus;
        }
        [ValidateInput(false)]
        public ActionResult InsertUpdateCompany(string ActionType, string name, string Company_Typeid, string TaxStatusID, string Established_Since, string Website_Url, string Profile,
            string Active, string CompanyLogo, string CompanyID, string CompanyBanner, string PageTypeID = "0", string PageCategoryID = "0",
            string EditLocked = "0",string BrandName="",string LogoBannerWebsiteID="7",string CityID="0",string LocalityID="0",string ProjectsFinished="0",
            string ProjectsOngoing="0",string ReferbyEntityFeedChannelID = "0",string ReferByContactFeedChannelID = "0")
        {
            string result = "";
            var Applicant_ID = cookies.StringEncryptor.Decrypt(_cookies.GetCookies((Oxyzenapplicant_id.ToString())));
            string NewCompanyID = "";
            string FeedChannelID = "";
            string Established_Date = "";
            if (Established_Since != "")
            {
                DateTime oDate = Convert.ToDateTime(Established_Since);
                Established_Date = oDate.ToString("yyyy-MM-dd");

            }
            DataSet dt = cons.GetRecordWithDataset("declare @CompanyID int = " + CompanyID + ",@FeedChannelID int=0;exec ode.dbo.[ode_insert_business_firms] @Action='" + ActionType + "',@Name='" + name + "',@BrandName='" + BrandName + "',@Company_TypeID='" + Company_Typeid + @"',
                    @TaxStatusID='" + TaxStatusID + "',@Established_Since='" + Established_Date + "',@Website_Url='" + Website_Url + @"',@Profile=N'" + Profile.Replace("'", "''") + @"',
                    @Active='" + Active + "',@Applicant_ID='" + Applicant_ID + @"',@CompanyLogo='" + CompanyLogo + "',@CompanyBanner='" + CompanyBanner + @"',
                    @LogoBannerWebsiteID='" + LogoBannerWebsiteID + "',@DeveloperID='0',@PageTypeID='" + PageTypeID + "',@PageCategoryID='" + PageCategoryID + @"',
                    @EditLocked='" + EditLocked + "',@CityID='" + CityID + "',@LocalityID='" + LocalityID + "',@ProjectsFinished='" + ProjectsFinished + @"',
                    @ProjectsOngoing='" + ProjectsOngoing + "',@ReferbyEntityFeedChannelID='" + ReferbyEntityFeedChannelID + "',@ReferByContactFeedChannelID='" + ReferByContactFeedChannelID + @"',
                    @CompanyID=@CompanyID output,@FeedChannelID=@FeedChannelID output;select @CompanyID as CompanyID, @FeedChannelID as FeedChannelID");

            if (dt.Tables.Count > 0)
            {
                if (dt.Tables[dt.Tables.Count - 1].Rows.Count > 0)
                {
                    NewCompanyID = dt.Tables[dt.Tables.Count - 1].Rows[0]["CompanyID"].ToString();
                    FeedChannelID = dt.Tables[dt.Tables.Count - 1].Rows[0]["FeedChannelID"].ToString();
                }
            }
            return Json(FeedChannelID, JsonRequestBehavior.AllowGet);
        }
        public ActionResult CompanyLogoUpload(string PathPrefix)
        {
            //PathPrefix = "/my-account/uploads/Profile/";---------------like this with / in first and last index
            string pathdatabase = "";
            HttpPostedFileBase fileProfile;
            fileProfile = Request.Files[0];
            if (fileProfile != null)
            {
                _AmazonUploader.sendMyFileToS3(fileProfile.InputStream, "ode.oxyzen", PathPrefix.Substring(1, PathPrefix.Length - 2), fileProfile.FileName);
                pathdatabase = PathPrefix + fileProfile.FileName;
            }
            return Json(pathdatabase, JsonRequestBehavior.AllowGet);
        }


        //public ActionResult show_AddressRegistration(int company_id)
        //{
        //    DataTable dt = cons.GetRecordWithDataTable(" exec ode.dbo.bindcompanyAddresses_companyID @CompanyID='" + company_id + "'");
        //    List<CompanyAddressBInd> _CompanyAddressBInd = new List<CompanyAddressBInd>();
        //    if (dt.Rows.Count > 0)
        //    {
        //        for (int i = 0; i < dt.Rows.Count; i++)
        //        {
        //            _CompanyAddressBInd.Add(new CompanyAddressBInd()
        //            {
        //                CompanyAddressId = dt.Rows[i]["CompanyAddressId"].ToString(),
        //                Address = dt.Rows[i]["Address"].ToString(),

        //            });
        //        }
        //    }
        //    return Json(_CompanyAddressBInd, JsonRequestBehavior.AllowGet);
        //}

        public ActionResult show_AddressRegistration(string LoginFeedChannelID, string PageFeedChannelID)
        {
            //DataTable dt = cons.GetRecordWithDataTable(" exec ode.dbo.bindcompanyAddresses_companyID @CompanyID='" + company_id + "'");
            DataTable dt = cons.GetRecordWithDataTable("   exec glivebooks.dbo.[crm_get_feed_Page_Addresses] @LoginFeedChannelID='" + LoginFeedChannelID + "', @PageFeedChannelID='" + PageFeedChannelID + "'");
            List<CompanyAddressBInd> _CompanyAddressBInd = new List<CompanyAddressBInd>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _CompanyAddressBInd.Add(new CompanyAddressBInd()
                    {
                        CompanyAddressId = dt.Rows[i]["AddressId"].ToString(),
                        Address = dt.Rows[i]["AddressName"].ToString(),

                    });
                }
            }
            return Json(_CompanyAddressBInd, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult show_RegistrationTypes()
        {
            DataTable dt = cons.GetRecordWithDataTable(" exec ode.dbo.bindRegistrationTypes ");
            List<CompanyAddressBInd> _CompanyAddressBInd = new List<CompanyAddressBInd>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _CompanyAddressBInd.Add(new CompanyAddressBInd()
                    {
                        CompanyAddressId = dt.Rows[i]["RegistrationTypeId"].ToString(),
                        Address = dt.Rows[i]["RegistrationTypes"].ToString(),

                    });
                }
            }
            return Json(_CompanyAddressBInd, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult show_AreaTypes()
        {
            DataTable dt = cons.GetRecordWithDataTable(" exec ode.dbo.bindRegistrationTypes ");
            List<CompanyAddressBInd> _CompanyAddressBInd = new List<CompanyAddressBInd>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _CompanyAddressBInd.Add(new CompanyAddressBInd()
                    {
                        CompanyAddressId = dt.Rows[i]["RegistrationTypeId"].ToString(),
                        Address = dt.Rows[i]["RegistrationTypes"].ToString(),

                    });
                }
            }
            return Json(_CompanyAddressBInd, JsonRequestBehavior.AllowGet);
        }


        public ActionResult Insert_Address(string ActionType,string CompanyID,string CompanyAddressID, string Company_Address_TypeID, string address1, string address2, string country_ID, string State_ID,
            string District_ID, string region_ID, string Locality_ID, string Pincode, string longitude, string lattitude, string Landmark = "")
        {
            string s = "Success";
            //if (type == "Insert")
            //{
                //int i = cons.InsertUpdateCommand("exec ode.dbo.InsertCompanyAddresses @CompanyId='" + company_id + "', @Company_Address_TYpeId = '" + txtaddress_type + "',@address1='" + txtaddress + "', @address2 = '" + address2 + "',@country_Id = '" + country + "',@State_Id= '" + state + "',@district_Id='" + city + "',@region_Id='" + region + "',@Locality_Id='" + locality + "',@Pincode='" + txt_pincode + "',@longitude='" + longitude + "',@lattitude='" + lattitude + "',@Landmark='" + LandmarkID + "'");
                //int i = cons.InsertUpdateCommand("exec ode.dbo.InsertCompanyAddresses @CompanyId='" + company_id + "', @Company_Address_TYpeId = '" + txtaddress_type + "'," +
                //    "@address1='" + txtaddress + "', @address2 = '" + address2 + "',@country_Id = '" + country + "',@State_Id= '" + state + "',@district_Id='" + city + "'," +
                //    "@region_Id='" + region + "',@Locality_Id='" + locality + "',@Pincode='" + txt_pincode + "',@longitude='" + longitude + "',@lattitude='" + lattitude + "',@Landmark='" + LandmarkID + "'");
                int i = cons.InsertUpdateCommand("exec ode.dbo.[ode_Insert_Company_Addresses] @Action='"+ ActionType + "',@CompanyID='" + CompanyID + @"',
                        @CompanyAddressID='"+ CompanyAddressID + "',@Company_Address_TypeID='"+ Company_Address_TypeID + "',@address1='"+ address1 + "',@address2='"+ address2 + @"',
                        @country_ID='"+ country_ID + "',@State_ID='"+ State_ID + "',@District_ID='"+ District_ID + "',@region_ID='"+ region_ID + "',@Locality_ID='"+ Locality_ID + @"',
                        @Pincode='"+ Pincode + "',@longitude='"+ longitude + "',@lattitude='"+ lattitude + "',@Landmark='"+ Landmark + "'");

                if (i > 0)
                {
                    s = "Success";
                }
                else
                {
                    s = "Error";
                }
            //}
            //else
            //{
            //    int i = cons.InsertUpdateCommand("exec ode.dbo.UpdateCompanyAddresses @CompanyAddressId='" + Address_ID + "' ,@CompanyId='" + company_id + "', @Company_Address_TYpeId = '" + txtaddress_type + "',@address1='" + txtaddress + "', @address2 = '" + address2 + "',@country_Id = '" + country + "',@State_Id= '" + state + "',@district_Id='" + city + "',@region_Id='" + region + "',@Locality_Id='" + locality + "',@Pincode='" + txt_pincode + "',@longitude='" + longitude + "',@lattitude='" + lattitude + "',@Landmark='" + LandmarkID + "'");
            //    if (i > 0)
            //    {
            //        s = "Success";
            //    }
            //    else
            //    {
            //        s = "Error";
            //    }
            //}


            return Json(s, JsonRequestBehavior.AllowGet);
        }
        public class comp_addres
        {
            public string addressid;
            public string addres;
            public string Company_Address_typeID;
            public string address2;
            public string locality_id;
            public string PinCode;
            public string Longitude;
            public string Lattitude;
            public string Company_Address_Type;
            public string Company_Address_Type_main;

            public string Company_ID;
            public string country_id;
            public string state_id;
            public string district_id;
            public string region_id;
            public string Landmark;

            public string Locality { get; set; }
            public string City { get; set; }
            public string Region { get; set; }
            public string State { get; set; }
            public string Country { get; set; }
        }
        [HttpPost]
        public ActionResult show_Address(int company_id)
        {
            DataTable dt = cons.GetRecordWithDataTable("select  CompanyAddressID as Company_Address_typeID, address1+''+address2 as Company_Address_Type,(select Company_Address_Type from ode.dbo.Company_Address_Type where Company_Address_TypeId=a.Company_Address_typeID)as addresstype from ode.dbo.CompanyAddresses a where Company_ID='" + company_id + "'");
            List<comp_addres> _CompanyAddressType = new List<comp_addres>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _CompanyAddressType.Add(new comp_addres()
                    {
                        Company_Address_typeID = dt.Rows[i]["Company_Address_typeID"].ToString(),
                        Company_Address_Type = dt.Rows[i]["Company_Address_Type"].ToString(),
                        Company_Address_Type_main = dt.Rows[i]["addresstype"].ToString(),
                    });
                }
            }
            return Json(_CompanyAddressType, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult Insert_Company_execut(string Agency_id, string comp_address, string designation, string con_name, string fromdate, string todate, string contact_status, string contact_qry_type, string comp_executive_id)
        {
            string s = "Success";
            int company_id = 0;
            DataTable dt2 = cons.GetRecordWithDataTable("select Company_ID from agencies where Agency_ID='" + Agency_id + "'");
            if (dt2.Rows.Count > 0)
            {
                company_id = int.Parse(dt2.Rows[0]["Company_ID"].ToString());
            }
            if (contact_qry_type == "Insert")
            {
                int i = cons.InsertUpdateCommand("exec ode.dbo.ode_Insert_Company_Executives @Company_ID='" + company_id + "', @CompanyDesignationid='" + designation + "',@COmpanyAddressId='" + comp_address + "',@Contact_Id='" + con_name + "',@From_Date='" + fromdate + "',@To_Date='" + todate + "',@Status='" + contact_status + "'");
                if (i > 0)
                {
                    s = "Success";
                }
                else
                {
                    s = "Error";
                }
            }
            else if (contact_qry_type == "Update")
            {
                int i = cons.InsertUpdateCommand("exec ode.dbo.UpdateCompanyExecutives @Autoid='" + comp_executive_id + "',@Company_ID='" + company_id + "', @CompanyDesignationid='" + designation + "',@COmpanyAddressId='" + comp_address + "',@Contact_Id='" + con_name + "',@From_Date='" + fromdate + "',@To_Date='" + todate + "',@Status='" + contact_status + "'");
                if (i > 0)
                {
                    s = "Success";
                }
                else
                {
                    s = "Error";
                }
            }
            else
            {

            }


            return Json(Agency_id, JsonRequestBehavior.AllowGet);
        }









        [HttpPost]
        public ActionResult Delete_comp_address(int id)
        {
            string company_id = "";
            List<comp_addres> comp_addres_ = new List<comp_addres>();
            DataTable dt2 = cons.GetRecordWithDataTable("select company_id from ode.dbo.CompanyAddresses ca where ca.companyaddressid='" + id + "'");
            company_id = dt2.Rows[0]["company_id"].ToString();

            int j = cons.InsertUpdateCommand("delete from ode.dbo.CompanyAddresses where CompanyAddressID='" + id + "'");

            DataTable dt = cons.GetRecordWithDataTable("select CompanyAddressID, (address1+address2)as address_text,(select Company_Address_Type from ode.dbo.Company_Address_Type where Company_Address_TypeId=ca.Company_Address_typeID)as addresstype from ode.dbo.CompanyAddresses ca where ca.Company_ID='" + company_id + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    comp_addres_.Add(new comp_addres()
                    {
                        addres = dt.Rows[i]["address_text"].ToString(),
                        addressid = dt.Rows[i]["CompanyAddressID"].ToString(),
                        Company_Address_Type_main = dt.Rows[i]["addresstype"].ToString()
                    });
                }
            }
            return Json(comp_addres_);
        }

        [HttpPost]
        public ActionResult edit_address(string id)
        {
            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.GetCompanyAddresses @Companyaddressid='" + id + "'");
            List<comp_addres> _comp_addres = new List<comp_addres>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _comp_addres.Add(new comp_addres()
                    {
                        addressid = dt.Rows[i]["CompanyAddressID"].ToString(),
                        addres = dt.Rows[i]["address1"].ToString(),
                        Company_Address_typeID = dt.Rows[i]["Company_Address_TYpeId"].ToString(),
                        address2 = dt.Rows[i]["address2"].ToString(),
                        locality_id = dt.Rows[i]["Locality_Id"].ToString(),
                        PinCode = dt.Rows[i]["Pincode"].ToString(),
                        Longitude = dt.Rows[i]["longitude"].ToString(),
                        Lattitude = dt.Rows[i]["lattitude"].ToString(),

                        Company_ID = dt.Rows[i]["Company_Id"].ToString(),
                        country_id = dt.Rows[i]["country_Id"].ToString(),
                        state_id = dt.Rows[i]["State_Id"].ToString(),
                        district_id = dt.Rows[i]["district_Id"].ToString(),
                        region_id = dt.Rows[i]["region_Id"].ToString(),
                        Landmark = dt.Rows[i]["Landmark"].ToString(),
                        Locality = dt.Rows[i]["Locality"].ToString(),
                        City = dt.Rows[i]["City"].ToString(),
                        Region = dt.Rows[i]["Region"].ToString(),
                        State = dt.Rows[i]["State"].ToString(),
                        Country = dt.Rows[i]["Country"].ToString(),
                    });
                }
            }
            return Json(_comp_addres, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult edit_Regstration(string Registrationid)
        {
            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.GetCompanyRegistrations '" + Registrationid + "'");
            List<Companyregistration> _Companyregistration = new List<Companyregistration>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _Companyregistration.Add(new Companyregistration()
                    {
                        AutoId = dt.Rows[i]["AutoId"].ToString(),
                        RECID = dt.Rows[i]["RECID"].ToString(),
                        Company_ID = dt.Rows[i]["Company_ID"].ToString(),
                        RegistrationNumber = dt.Rows[i]["RegistrationNumber"].ToString(),
                        RegistrationSince = dt.Rows[i]["RegistrationSinceRAW"].ToString(),
                        Validupto = dt.Rows[i]["ValiduptoRAW"].ToString(),
                        RegistrationTypeID = dt.Rows[i]["RegistrationTypeID"].ToString(),
                        Company_Address_typeID = dt.Rows[i]["Company_Address_typeID"].ToString(),
                        Area = dt.Rows[i]["Area"].ToString(),
                        country_id = dt.Rows[i]["country_id"].ToString(),
                        state_id = dt.Rows[i]["state_id"].ToString(),
                        city_id = dt.Rows[i]["city_id"].ToString(),
                        region_id = dt.Rows[i]["region_id"].ToString(),
                        locality_id = dt.Rows[i]["locality_id"].ToString(),
                        RegistrationCopy = dt.Rows[i]["RegistrationCopy"].ToString(),
                    });
                }
            }
            return Json(_Companyregistration, JsonRequestBehavior.AllowGet);
        }
        public ActionResult UpdateRegistrationCopyImage(string AutoID, string RegistrationCopy)
        {
            string msg = "";
            HttpPostedFileBase fileProfile = Request.Files["fileProfile"];
            if (fileProfile != null)
            {
                string dtaa = Guid.NewGuid() + System.IO.Path.GetExtension(fileProfile.FileName);
                string pathdatabase = "/CompanyDocumnets/" + dtaa;

                int i = cons.InsertUpdateCommand("exec ode.dbo.UpdateRegistrationCopy @AutoID='" + AutoID + "',@RegistrationCopy='" + RegistrationCopy + "'");
                if (i > 0)
                {
                    _AmazonUploader.sendMyFileToS3(fileProfile.InputStream, "ode.oxyzen", "/CompanyDocumnets/", dtaa);
                    msg = "Success";
                }
            }
            else
            {
                msg = "Error";
            }

            return Json(msg, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult Insert_CompanyRegistration(string ActionType, string CompanyID, string Company_Address_typeID, string RegistrationTypeID, string area, string country_id, string state_id, string city_id, string region_id, string locality_id, string RegistrationNumber, string RegistrationSince, string Validupto, string RegistrationCopy,string CompanyFeedChannelID)
        {
            bool msg = false;
            //int r = cons.InsertUpdateCommand(@"exec ode.dbo.InsertCompanyRegistrations @CompanyID='" + CompanyID + "',@Company_Address_typeID='" + Company_Address_typeID + "', @RegistrationTypeID = '" + RegistrationTypeID + "', @area = '" + area + "', @country_id ='" + country_id + "', @state_id = '" + state_id + "', @city_id = '" + city_id + "', @region_id = '" + region_id + "', @locality_id = '" + locality_id + "',@RegistrationNumber='" + RegistrationNumber + "',@RegistrationSince='" + RegistrationSince + "',@Validupto='" + Validupto + "',@RegistrationCopy = '" + RegistrationCopy + "'");
            int r = cons.InsertUpdateCommand(@"exec ode.dbo.[ode_Insert_CompanyRegistrations] @Action  = '" + ActionType + "', @CompanyID  ='"+ CompanyID + "',@CompanyFeedChannelID  ='"+ CompanyFeedChannelID + "',@FeedChannelAddressID ='"+ Company_Address_typeID + "',@RegistrationTypeID ='"+ RegistrationTypeID + "', @Area ='"+ area + "', @Country_ID ='"+ country_id + "',@State_ID='"+ state_id + "',@City_ID='"+ city_id + "',@Region_ID='"+ region_id + "',@Locality_ID='"+ locality_id + "', @RegistrationNumber='"+ RegistrationNumber + "',@RegistrationSince='"+ RegistrationSince + "' , @Validupto='"+ Validupto + "',@RegistrationDocumentImage='"+ RegistrationCopy + "'");
            if (r == 1)
            {
                msg = true;
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult Update_CompanyRegistration(string ActionType, string Autoid, string CompanyID, string Company_Address_typeID, string RegistrationTypeID, string area, string country_id, string state_id, string city_id, string region_id, string locality_id, string RegistrationNumber, string RegistrationSince, string Validupto, string RegistrationCopy, string count,string CompanyFeedChannelID)
        {
            bool msg = false;
            
            int r = cons.InsertUpdateCommand(@"exec ode.dbo.[ode_Insert_CompanyRegistrations] @Action  = '" + ActionType + "', @CompanyID  ='" + CompanyID + "',@CompanyFeedChannelID  ='" + CompanyFeedChannelID + "',@FeedChannelAddressID ='" + Company_Address_typeID + "',@RegistrationTypeID ='" + RegistrationTypeID + "', @Area ='" + area + "', @Country_ID ='" + country_id + "',@State_ID='" + state_id + "',@City_ID='" + city_id + "',@Region_ID='" + region_id + "',@Locality_ID='" + locality_id + "', @RegistrationNumber='" + RegistrationNumber + "',@RegistrationSince='" + RegistrationSince + "' , @Validupto='" + Validupto + "',@RegistrationDocumentImage='" + RegistrationCopy + "'");

            if (r == 1)
            {
                msg = true;
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult edit_Designation(string DesignationID)
        {
            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.GetCOmpanyDesignations '" + DesignationID + "'");
            List<CompanyDesignations> _CompanyDesignations = new List<CompanyDesignations>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _CompanyDesignations.Add(new CompanyDesignations()
                    {
                        AutoId = DesignationID,
                        Company_ID = dt.Rows[i]["Company_Id"].ToString(),
                        CompanyDesignationID = dt.Rows[i]["CompanyDesignationId"].ToString(),
                        ReportingTo_DesignationID = dt.Rows[i]["ReportingTo_DesignationID"].ToString(),
                        Job_Description = dt.Rows[i]["Job_Description"].ToString(),
                        Detailed_Profile = dt.Rows[i]["Detailed_Profile"].ToString(),
                    });
                }
            }
            return Json(_CompanyDesignations, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult Delete_comp_Designation(int id)
        {
            bool msg = false;
            int j = cons.InsertUpdateCommand("delete from ode.dbo.Company_Designations where AutoID= '" + id + "';select 1");
            if (j > 0)
            { msg = true; }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }
        
        
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Insert_Designation(string Company_Id, string CompanyDesignationId, string ReoptingToDesignationId, string Job_Description, string Detailed_Profile)
        {
            bool msg = false;
            if (Company_Id != "0")
            {
                int r = cons.InsertUpdateCommand(@"exec ode.dbo.insertCOmpanyDesignations @Company_Id='" + Company_Id + "',@CompanyDesignationId='" + CompanyDesignationId + "',@ReoptingToDesignationId='" + ReoptingToDesignationId + "',@Job_Description='" + Job_Description.Replace("'", "''") + "',@Detailed_Profile='" + Detailed_Profile.Replace("'", "''") + "'");
                if (r == 1)
                {
                    msg = true;
                }
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Update_Designation(string autoid, string Company_Id, string CompanyDesignationId, string ReoptingToDesignationId, string Job_Description, string Detailed_Profile)
        {
            bool msg = false;
            int r = cons.InsertUpdateCommand(@"exec ode.dbo.UpdateCOmpanyDesignations @autoid='" + autoid + "',@Company_Id='" + Company_Id + "',@CompanyDesignationId='" + CompanyDesignationId + "',@ReoptingToDesignationId='" + ReoptingToDesignationId + "',@Job_Description='" + Job_Description.Replace("'", "''") + "',@Detailed_Profile='" + Detailed_Profile.Replace("'", "''") + "'");
            if (r == 1)
            {
                msg = true;
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }
        public ActionResult ode_Insert_CompanyDesignation(string ActionType,string CompanyDesignatonID, string CompanyID, string Designation, string JobDescription, string DetailedProfile)
        {
            int r = cons.InsertUpdateCommand(@"exec ode.dbo.ode_Insert_CompanyDesignation @Action='" + ActionType + "',@CompanyDesignatonID='"+ CompanyDesignatonID + @"',
                    @CompanyID='" + CompanyID + "',@Designation='" + Designation + "',@JobDescription='" + JobDescription.Replace("'", "''") + "',@DetailedProfile='" + DetailedProfile.Replace("'", "''") + "'");
            return Json("", JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetCompanyDesignation(string CompanyDesignatonID,string CompanyID,string Designation)
        {
            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.ode_Insert_CompanyDesignation @Action='Get',@CompanyDesignatonID='" + CompanyDesignatonID + @"',
                    @CompanyID='" + CompanyID + "',@Designation='" + Designation + "',@JobDescription='',@DetailedProfile=''");
            List<CompanyDesignations> _CompanyDesignations = new List<CompanyDesignations>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _CompanyDesignations.Add(new CompanyDesignations()
                    {
                        CompanyDesignationID = dt.Rows[i]["CompanyDesignationID"].ToString(),
                        Designations = dt.Rows[i]["Designations"].ToString(),
                        CompanyID = dt.Rows[i]["CompanyID"].ToString(),
                        JobDescription = dt.Rows[i]["JobDescription"].ToString(),
                        DetailedProfile = dt.Rows[i]["DetailedProfile"].ToString(),
                    });
                }
            }
            return Json(_CompanyDesignations, JsonRequestBehavior.AllowGet);
        }
        public ActionResult ode_insert_roles(string ActionType, string RoleID, string CompanyID, string CompanyFeedChannelID, string RoleDescription)
        {
            int r = cons.InsertUpdateCommand(@"exec ode.dbo.ode_insert_roles @RoleID='" + RoleID + "',@WebsiteID='9',@CompanyID='"+ CompanyID + @"',
                    @CompanyFeedChannelID='" + CompanyFeedChannelID + "',@RoleDescription ='" + RoleDescription + "',@flag='" + ActionType + "'");
            return Json("", JsonRequestBehavior.AllowGet);
        }
        public ActionResult getCompanyRoles(string CompanyID)
        {

            var Qry = "exec ode.dbo.[ode_insert_roles] @flag='GET',@CompanyID='"+ CompanyID + "'";
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataSet ds = cons.GetRecordWithDataset(Qry);
            var jsondata = JsonHelper.ConvertDataSetToJsonString(ds);
            actionResult.result.Add(jsondata);
            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult ode_Get_roles(string RoleID, string CompanyID, string CompanyFeedChannelID, string RoleDescription)
        {
            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.ode_insert_roles @RoleID='" + RoleID + "',@WebsiteID='9',@CompanyID='" + CompanyID + @"',
                    @CompanyFeedChannelID='" + CompanyFeedChannelID + "',@RoleDescription ='" + RoleDescription + "',@flag='SHOW'");
            List<CompanyRoles> _CompanyRoles = new List<CompanyRoles>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _CompanyRoles.Add(new CompanyRoles()
                    {
                        RoleID = dt.Rows[i]["RoleID"].ToString(),
                        WebsiteID = dt.Rows[i]["WebsiteID"].ToString(),
                        CompanyID = dt.Rows[i]["CompanyID"].ToString(),
                        RoleDescription = dt.Rows[i]["RoleDescription"].ToString(),
                        CompanyFeedChannelID = dt.Rows[i]["CompanyFeedChannelID"].ToString(),
                    });
                }
            }
            return Json(_CompanyRoles, JsonRequestBehavior.AllowGet);
        }
        public ActionResult edit_Executive(string autoid)
        {
            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.GetCompanyExecutives '" + autoid + "'");
            List<CompanyExecutives> _CompanyExecutives = new List<CompanyExecutives>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _CompanyExecutives.Add(new CompanyExecutives()
                    {
                        AutoId = dt.Rows[i]["AutoId"].ToString(),
                        Company_ID = dt.Rows[i]["Company_Id"].ToString(),
                        CompanyDesignation = dt.Rows[i]["CompanyDesignationid"].ToString(),
                        Role = dt.Rows[i]["RoleID"].ToString(),
                        COmpanyAddress = dt.Rows[i]["COmpanyAddressId"].ToString(),
                        //Contact = dt.Rows[i]["Contact_Id"].ToString(),
                        From_Date = dt.Rows[i]["From_Date"].ToString(),
                        To_Date = dt.Rows[i]["To_Date"].ToString(),
                        Status = dt.Rows[i]["Status"].ToString(),
                        WeeklyoffDay = dt.Rows[i]["WeeklyoffDay"].ToString(),
                        FromHours = dt.Rows[i]["FromHours"].ToString(),
                        ToHours = dt.Rows[i]["ToHours"].ToString(),
                        //CountryID = dt.Rows[i]["CountryID"].ToString(),
                        //StateID = dt.Rows[i]["StateID"].ToString(),
                        CityID = dt.Rows[i]["CityID"].ToString(),
                        RegionID = dt.Rows[i]["RegionID"].ToString(),
                        LocalityID = dt.Rows[i]["LocalityID"].ToString(),
                    });
                }
            }
            return Json(_CompanyExecutives, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult Delete_comp_Executive(string Company_ID,string AutoID,string EmployeeID="")
        {
            bool msg = false;
            //int j = cons.InsertUpdateCommand("delete from ode.dbo.CompanyExecutives where AutoId= '" + id + "';select 1");
            //int j = cons.InsertUpdateCommand("delete from ode.dbo.CompanyExecutives where Company_ID= '" + Company_ID + "' and FeedChannelID='"+ FeedChannelID +"';select 1");
            int j = cons.InsertUpdateCommand("exec ode.dbo.ode_Insert_Company_Executives @Action='Delete',@Company_ID='" + Company_ID + @"',@CompanyDesignationid='0',
                @RoleID='0',@CompanyAddressId='0',@From_Date='',@To_Date='',@Status='',@CityID='0',@LocalityID='0',@WeeklyoffDay='',@FromHours='',
                @ToHours='',@ApplicantID='',@FeedChannelID='',@ReportingToEmployeeID='',@AutoID='0',@EmployeeID='"+ EmployeeID + "'");
            if (j > 0)
            { msg = true; }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }
        public string GetApplicantID(int ToFeedChannelID)
        {
            var ssn = "";
            DataTable GetContact = cons.GetRecordWithDataTable("select * from  glivebooks.dbo.[crm_feed_Get_FeedChannel_Details] ('" + ToFeedChannelID + "')");
            if (GetContact.Rows.Count > 0)
            {
                ssn = GetContact.Rows[0]["Applicant_ID"].ToString();
            }
            return ssn;
        }
        public ActionResult ode_Insert_Company_Executives(string ActionType, string CompanyFeedChannelID, string FeedChannelID, string CompanyDesignationid, string RoleID, string ReportingToEmployeeID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataSet dt = cons.GetRecordWithDataset(@"declare @EmployeeID varchar(10)='',@ReturnValue int=0;exec ode.dbo.ode_Insert_Company_Executives @Action='" + ActionType + @"',
                @CompanyFeedChannelID='" + CompanyFeedChannelID + "',@FeedChannelID='" + FeedChannelID + "', @CompanyDesignationid='" + CompanyDesignationid + "', @RoleID='" + RoleID + @"',
                @ReportingToEmployeeID='" + ReportingToEmployeeID + "',@EmployeeID=@EmployeeID output,@ReturnValue=@ReturnValue output;select @EmployeeID as EmployeeID,@ReturnValue as ReturnValue");
            DataTable ds = new DataTable();
            if (dt.Tables.Count > 0)
            {
                ds = dt.Tables[dt.Tables.Count - 1];
            }

            var jsondata = JsonHelper.ConvertDataTableToJsonString(ds);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult Insert_Executive(string ActionType,string Company_ID, string CompanyDesignationid, string RoleID, string CompanyAddressId, string From_Date,
        string To_Date, string Status, string ApplicantID, string FeedChannelID, string CityID, string LocalityID, string WeeklyoffDay,string WeeklyoffDay2, string FromHours, string ToHours,
        string ReportingToEmployeeID="",string Active="0",string AutoID="0",string HrLevelID = "0",string NonPayroll = "0")
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();

            if (From_Date != "" && From_Date != "undefined" && From_Date != null)
            {
                var fd = DateTime.Parse(From_Date);
                From_Date = fd.ToString("yyyy-MM-dd HH:mm:ss");
            }
            if (To_Date != "" && To_Date != "undefined" && To_Date != null)
            {
                var td = DateTime.Parse(To_Date);
                To_Date = td.ToString("yyyy-MM-dd HH:mm:ss");
            }
            //var result = "";
            bool msg = false;
            DataSet dt = cons.GetRecordWithDataset(@"declare @EmployeeID varchar(10)='',@ReturnValue int=0;exec ode.dbo.ode_Insert_Company_Executives @Action='" + ActionType + "',@Company_ID='" + Company_ID + "',@CompanyDesignationid='" + CompanyDesignationid + @"',
                @RoleID='" + RoleID + "',@CompanyAddressId='" + CompanyAddressId + "',@From_Date='" + From_Date + "',@To_Date='" + To_Date + @"',
                @Status='" + Status + "',@CityID='" + CityID + "',@LocalityID='" + LocalityID + "',@WeeklyoffDay='" + WeeklyoffDay + "',@WeeklyoffDay2='" + WeeklyoffDay2 + "',@FromHours='" + FromHours + @"',
                @ToHours='" + ToHours + "',@ApplicantID='"+ ApplicantID + "',@FeedChannelID='"+ FeedChannelID + "',@ReportingToEmployeeID='"+ ReportingToEmployeeID + @"',
                @Active='"+ Active + "',@AutoID='" + AutoID + "',@HrLevelID='"+ HrLevelID + "',@NonPayroll='" + NonPayroll + @"',
                @EmployeeID=@EmployeeID output,@ReturnValue=@ReturnValue output;select @EmployeeID as EmployeeID,@ReturnValue as ReturnValue");
            DataTable ds = new DataTable();
            if (dt.Tables.Count > 0)
            {
                ds = dt.Tables[dt.Tables.Count - 1];
            }

            var jsondata = JsonHelper.ConvertDataTableToJsonString(ds);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);

            //if (dt.Tables.Count > 0)
            //{
            //    result = dt.Tables[dt.Tables.Count - 1].Rows[0][0].ToString();
            //}
            //return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetProfileCompanyExecutives(string companyId,string EmployeeID = "",string AutoID = "0",string SearchString="",string Active="1",string Sortby="Name",
            string ReportingToEmployeeID="",string CompanyFeedChannelID="0",string LoginFeedChannelID="0")
        {
            List<CompanyExecutives> _CompanyExecutives = new List<CompanyExecutives>();
            //DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.ShowCompanyExecutives_Profile '" + int.Parse(companyId) + "'");
            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.ode_Insert_Company_Executives @Action='Get',@Company_ID='" + companyId + @"',@CompanyDesignationid='0',
                @RoleID='0',@CompanyAddressId='0',@From_Date='',@To_Date='',@Status='',@CityID='0',@LocalityID='0',@WeeklyoffDay='',@FromHours='',@LoginFeedChannelID='" + LoginFeedChannelID + @"',
                @ToHours ='',@ApplicantID='',@FeedChannelID='',@ReportingToEmployeeID='"+ ReportingToEmployeeID + "',@AutoID='"+ AutoID + "',@EmployeeID='"+ EmployeeID + @"',
                @SearchString='"+ SearchString + "', @Active='" + Active + "',@Sortby='" + Sortby + "',@CompanyFeedChannelID='" + CompanyFeedChannelID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _CompanyExecutives.Add(new CompanyExecutives()
                    {
                        AutoId = dt.Rows[i]["AutoID"].ToString(),
                        //Company = dt.Rows[i]["Company"].ToString(),
                        Company_ID = dt.Rows[i]["Company_ID"].ToString(),
                        CompanyDesignation = dt.Rows[i]["Designation"].ToString(),
                        Role = dt.Rows[i]["Role"].ToString(),
                        //COmpanyAddress = dt.Rows[i]["COmpanyAddress"].ToString(),
                        CompanyAddressID = dt.Rows[i]["CompanyAddressID"].ToString(),
                        //Contact = dt.Rows[i]["Contact"].ToString(),
                        From_Date = dt.Rows[i]["From_Date"].ToString(),
                        To_Date = dt.Rows[i]["To_Date"].ToString(),
                        Status = dt.Rows[i]["Status"].ToString(),
                        //WeeklyoffDay = dt.Rows[i]["WeeklyoffDay"].ToString(),
                        FromHours = dt.Rows[i]["FromHours"].ToString(),
                        ToHours = dt.Rows[i]["ToHours"].ToString(),
                        CountryID = dt.Rows[i]["CountryID"].ToString(),
                        StateID = dt.Rows[i]["StateID"].ToString(),
                        State = dt.Rows[i]["State"].ToString(),
                        Country = dt.Rows[i]["Country"].ToString(),
                        CityID = dt.Rows[i]["CityID"].ToString(),
                        LocalityID = dt.Rows[i]["LocalityID"].ToString(),
                        FeedChannelLogo = dt.Rows[i]["emppic"].ToString(),
                        FeedChannelTitle = dt.Rows[i]["empname"].ToString(),
                        FeedChannelID = dt.Rows[i]["FeedChannelID"].ToString(),
                        FeedChannelParticipantGroupID = dt.Rows[i]["applicant_id"].ToString(),
                        CompanyDesignationid = dt.Rows[i]["CompanyDesignationID"].ToString(),
                        RoleID = dt.Rows[i]["RoleID"].ToString(),
                        City = dt.Rows[i]["City"].ToString(),
                        Locality = dt.Rows[i]["Locality"].ToString(),
                        fFrom_Date = dt.Rows[i]["fFrom_Date"].ToString(),
                        fTo_Date = dt.Rows[i]["fTo_Date"].ToString(),
                        EmployeeID = dt.Rows[i]["EmployeeID"].ToString(),
                        ReportingToEmployeeID = dt.Rows[i]["ReportingToEmployeeID"].ToString(),
                        RptoFeedChannelID = dt.Rows[i]["RptoFeedChannelID"].ToString(),
                        rptoempname = dt.Rows[i]["rptoempname"].ToString(),
                        rptoemppic = dt.Rows[i]["rptoemppic"].ToString(),
                        HRLevelID = dt.Rows[i]["HRLevelID"].ToString(),
                        NonPayroll = dt.Rows[i]["NonPayroll"].ToString(),
                        fWeeklyOffDay1 = dt.Rows[i]["fWeeklyOffDay1"].ToString(),
                        fWeeklyOffDay2 = dt.Rows[i]["fWeeklyOffDay2"].ToString(),
                        Active = dt.Rows[i]["Active"].ToString(),
                        Email = dt.Rows[i]["Email"].ToString(),
                        Mobile = dt.Rows[i]["Mobile"].ToString(),
                        canedit = dt.Rows[i]["canedit"].ToString(),
                    });
                }
            }
            return Json(_CompanyExecutives, JsonRequestBehavior.AllowGet);

        }

        [HttpPost]
        public ActionResult Update_Executive(string Autoid, string Company_ID, string CompanyDesignationid, string RoleID, string COmpanyAddressId, string Contact_Id, string From_Date, string To_Date, string Status, string CountryID, string StateID, string CityID, string LocalityID, string WeeklyoffDay, string FromHours, string ToHours)
        {
            bool msg = false;
            int r = cons.InsertUpdateCommand(@"exec ode.dbo.UpdateCompanyExecutives @Autoid='" + Autoid + "',@Company_ID='" + Company_ID + "',@CompanyDesignationid='" + CompanyDesignationid + "',@RoleID='" + RoleID + "',@COmpanyAddressId='" + COmpanyAddressId + "',@Contact_Id='" + Contact_Id + "',@From_Date='" + From_Date + "',@To_Date='" + To_Date + "',@Status='" + Status + "',@CountryID='" + CountryID + "',@StateID='" + StateID + "',@CityID='" + CityID + "',@LocalityID='" + LocalityID + "',@WeeklyoffDay='" + WeeklyoffDay + "',@FromHours='" + FromHours + "',@ToHours='" + ToHours + "'");
            if (r == 1)
            {
                msg = true;
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult bindBankAutoComplete(string prefixText)
        {
            AddEditAgency _AddEditAgency = new AddEditAgency();
            List<Contacts_agency> _Contact = new List<Contacts_agency>();
            DataTable dt = cons.GetRecordWithDataTable("Select distinct BankLongName as bank from ODE.dbo.banks d where BankLongName like '%" + prefixText + "%'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _Contact.Add(new Contacts_agency()
                    {
                        Applicant_id = dt.Rows[i]["bank"].ToString(),
                        Contact_name = dt.Rows[i]["bank"].ToString()
                    });
                }

            }
            _AddEditAgency.Refered_By_ContactId = _Contact;
            return Json(_Contact, JsonRequestBehavior.AllowGet);

        }
        [HttpPost]
        public ActionResult BindIFSC(string BankName)
        {
            DataTable dt = cons.GetRecordWithDataTable("exec ODE.dbo.[bind_Bank_IFSC_Autocomplete]'" + BankName + "'");
            List<IFSCCode> _IFSCCode = new List<IFSCCode>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _IFSCCode.Add(new IFSCCode()
                    {
                        IFSC = dt.Rows[i]["IFSC"].ToString(),

                    });
                }
            }
            return Json(_IFSCCode, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult edit_BankAccount(string autoid)
        {
            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.crm_get_CompanyBankAccounts '" + autoid + "'");
            List<CompanyBankAccounts> _CompanyBankAccounts = new List<CompanyBankAccounts>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _CompanyBankAccounts.Add(new CompanyBankAccounts()
                    {
                        ID = dt.Rows[i]["ID"].ToString(),
                        Company_id = dt.Rows[i]["Company_id"].ToString(),
                        BANK = dt.Rows[i]["Bank_id"].ToString(),
                        Bankroutecode = dt.Rows[i]["Bankroutecode"].ToString(),
                        Bankswiftcode = dt.Rows[i]["Bankswiftcode"].ToString(),
                        Bankbranchcode = dt.Rows[i]["Bankbranchcode"].ToString(),
                        BankAccounttypeID = dt.Rows[i]["BankAccounttypeID"].ToString(),
                        BankAccountnumber = dt.Rows[i]["BankAccountnumber"].ToString(),
                        AccountName = dt.Rows[i]["AccountName"].ToString(),
                        OpenedSince = dt.Rows[i]["OpenedSince"].ToString(),
                        Operation = dt.Rows[i]["Operation"].ToString(),
                        MinCount = dt.Rows[i]["MinCount"].ToString(),
                        status = dt.Rows[i]["status"].ToString(),
                        PrimaryAccount = dt.Rows[i]["PrimaryAccount"].ToString(),

                    });
                }
            }
            return Json(_CompanyBankAccounts, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult Delete_BankAccount(int id)
        {
            bool msg = false;
            int j = cons.InsertUpdateCommand("delete from ode.dbo.CompanyBankAccounts where ID= '" + id + "';select 1");
            if (j > 0)
            { msg = true; }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult Insert_BankAccount(string Company_id, string Bank_id, string Bankroutecode, string Bankswiftcode, string Bankbranchcode, string BankAccounttypeID, string BankAccountnumber, string status, string AccountName, string OpenedSince, string Operation, string MinCount, string PrimaryAccount)
        {
            bool msg = false;
            int r = cons.InsertUpdateCommand(@"exec ode.dbo.crm_insert_CompanyBankAccounts @Company_id='" + Company_id + "', @Bank_id='" + Bank_id + "', @Bankroutecode='" + Bankroutecode + "', @Bankswiftcode='" + Bankswiftcode + "', @Bankbranchcode='" + Bankbranchcode + "', @BankAccounttypeID='" + BankAccounttypeID + "', @BankAccountnumber='" + BankAccountnumber + "', @status='" + status + "', @AccountName='" + AccountName + "', @OpenedSince='" + OpenedSince + "', @Operation='" + Operation + "', @MinCount='" + MinCount + "', @PrimaryAccount='" + PrimaryAccount + "'");
            if (r == 1)
            {
                msg = true;
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult Update_BankAccount(string ID, string Company_id, string Bank_id, string Bankroutecode, string Bankswiftcode, string Bankbranchcode, string BankAccounttypeID, string BankAccountnumber, string status, string AccountName, string OpenedSince, string Operation, string MinCount, string PrimaryAccount)
        {
            bool msg = false;
            int r = cons.InsertUpdateCommand(@"exec ode.dbo.[crm_update_CompanyBankAccounts] @ID='" + ID + "',@Company_id='" + Company_id + "',@Bank_id='" + Bank_id + "',@Bankroutecode='" + Bankroutecode + "',@Bankswiftcode='" + Bankswiftcode + "',@Bankbranchcode='" + Bankbranchcode + "',@BankAccounttypeID='" + BankAccounttypeID + "',@BankAccountnumber='" + BankAccountnumber + "',@status='" + status + "',@AccountName='" + AccountName + "',@OpenedSince='" + OpenedSince + "',@Operation='" + Operation + "',@MinCount='" + MinCount + "',@PrimaryAccount='" + PrimaryAccount + "'");
            if (r == 1)
            {
                msg = true;
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult edit_NonBankAccount(string autoid)
        {
            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.GetCompanynonBankingAccounts '" + autoid + "'");
            List<CompanyNonBankingAccounts> _CompanyNonBankingAccounts = new List<CompanyNonBankingAccounts>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _CompanyNonBankingAccounts.Add(new CompanyNonBankingAccounts()
                    {
                        NonBankAccountID = dt.Rows[i]["NonBankAccountID"].ToString(),
                        CompanyID = dt.Rows[i]["CompanyID"].ToString(),
                        NonBankCompanyID = dt.Rows[i]["NonBankCompanyID"].ToString(),
                        AddressID = dt.Rows[i]["AddressID"].ToString(),
                        AccountNumber = dt.Rows[i]["AccountNumber"].ToString(),
                        BankAccountTypeId = dt.Rows[i]["BankAccountTypeId"].ToString(),
                        AccountDescription = dt.Rows[i]["AccountDescription"].ToString(),
                        OpenedSince = dt.Rows[i]["OpenedSince"].ToString(),
                        Operation = dt.Rows[i]["Operation"].ToString(),
                        MinCount = dt.Rows[i]["MinCount"].ToString(),
                        Status = dt.Rows[i]["Status"].ToString(),
                        primary = dt.Rows[i]["primary"].ToString(),

                    });
                }
            }
            return Json(_CompanyNonBankingAccounts, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult Delete_NonBankAccount(int id)
        {
            bool msg = false;
            int j = cons.InsertUpdateCommand("delete from ode.dbo.CompanyNonBankingAccounts where NonBankAccountID= '" + id + "';select 1");
            if (j > 0)
            { msg = true; }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult Insert_NonBankAccount(string CompanyID, string NonBankCompanyID, string AddressID, string AccountNumber, string BankAccountTypeId, string AccountDescription, string OpenedSince, string Operation, string MinCount, string Status, string primary)
        {
            bool msg = false;
            int r = cons.InsertUpdateCommand("exec ode.dbo.InsertCompanyNonBankingAccounts @CompanyID='" + CompanyID + "',@NonBankCompanyID='" + NonBankCompanyID + "', @AddressID='" + AddressID + "', @AccountNumber='" + AccountNumber + "', @BankAccountTypeId='" + BankAccountTypeId + "', @AccountDescription='" + AccountDescription + "', @OpenedSince='" + OpenedSince + "', @Operation='" + Operation + "', @MinCount='" + MinCount + "', @Status='" + Status + "', @primary='" + primary + "'");
            if (r == 1)
            {
                msg = true;
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult Update_NonBankAccount(string NonBankAccountID, string CompanyID, string NonBankCompanyID, string AddressID, string AccountNumber, string BankAccountTypeId, string AccountDescription, string OpenedSince, string Operation, string MinCount, string Status, string primary)
        {
            bool msg = false;
            int r = cons.InsertUpdateCommand("exec ode.dbo.UpdateCompanyNonBankingAccounts @NonBankAccountID='" + NonBankAccountID + "',@CompanyID='" + CompanyID + "',@NonBankCompanyID='" + NonBankCompanyID + "', @AddressID='" + AddressID + "', @AccountNumber='" + AccountNumber + "', @BankAccountTypeId='" + BankAccountTypeId + "', @AccountDescription='" + AccountDescription + "', @OpenedSince='" + OpenedSince + "', @Operation='" + Operation + "', @MinCount='" + MinCount + "', @Status='" + Status + "', @primary='" + primary + "'");
            if (r == 1)
            {
                msg = true;
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public ActionResult BindLinkedBankAccountID(int company_id)
        {
            DataTable dt = cons.GetRecordWithDataTable(" exec ode.dbo.LinkedBankAccount @CompanyID='" + company_id + "'");
            List<LinkedBankAccount> _LinkedBankAccount = new List<LinkedBankAccount>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _LinkedBankAccount.Add(new LinkedBankAccount()
                    {
                        Bank = dt.Rows[i]["Bank"].ToString(),
                        id = dt.Rows[i]["id"].ToString(),

                    });
                }
            }
            return Json(_LinkedBankAccount, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult edit_CompanyCard(string autoid)
        {
            DataTable dt = cons.GetRecordWithDataTable("exec ode.dbo.GetCompanyCard '" + autoid + "'");
            List<CompanyCreditCard> _CompanyCreditCard = new List<CompanyCreditCard>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _CompanyCreditCard.Add(new CompanyCreditCard()
                    {
                        CompanyCardsID = dt.Rows[i]["CompanyCardsID"].ToString(),
                        CompanyID = dt.Rows[i]["CompanyID"].ToString(),
                        ContactID = dt.Rows[i]["ContactID"].ToString(),
                        CardNumber = dt.Rows[i]["CardNumber"].ToString(),
                        NameOnCard = dt.Rows[i]["NameOnCard"].ToString(),
                        ExpireMonth = dt.Rows[i]["ExpireMonth"].ToString(),
                        ExpireYear = dt.Rows[i]["ExpireYear"].ToString(),
                        CVV = dt.Rows[i]["CVV"].ToString(),
                        CardType = dt.Rows[i]["CardType"].ToString(),
                        CardIssuer = dt.Rows[i]["CardIssuer"].ToString(),

                        LinkedBankAccount = dt.Rows[i]["LinkedBankAccount"].ToString(),
                        Currency = dt.Rows[i]["Currency"].ToString(),
                        AutoLimitAmount = dt.Rows[i]["AutoLimitAmount"].ToString(),
                        Daylimit = dt.Rows[i]["Daylimit"].ToString(),
                        Monthlimit = dt.Rows[i]["Monthlimit"].ToString(),
                        OpenedSince = dt.Rows[i]["OpenedSince"].ToString(),
                        CardPurpose = dt.Rows[i]["CardPurpose"].ToString(),
                        Addedon = dt.Rows[i]["Addedon"].ToString(),
                        LastDrawnon = dt.Rows[i]["LastDrawnon"].ToString(),
                        Status = dt.Rows[i]["Status"].ToString(),

                        Primary = dt.Rows[i]["Primary"].ToString(),

                    });
                }
            }
            return Json(_CompanyCreditCard, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult Delete_CompanyCard(int ContactCardsID)
        {
            bool msg = false;
            int j = cons.InsertUpdateCommand("delete from ode.dbo.CompanyCards where ContactCardsID= '" + ContactCardsID + "';select 1");
            if (j > 0)
            { msg = true; }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_insert_feed_workspace(string ActionType="Insert",string FeedChannelID="",string ApplicationID="",string WorkSpaceID="",string workSpace="",string SpaceID="",string Space="")
        {
            CompanyWorkSpace Company=new CompanyWorkSpace();
            List<CompanyWorkSpace> workspace = new List<CompanyWorkSpace>();
            List<CompanyWorkSpace> space = new List<CompanyWorkSpace>();
            int Response = 0;
           
            DataSet dt;
            if (ActionType == "Insert")
            {
                //ApplicationID = "0";
                dt = cons.GetRecordWithDataset("exec glivebooks.dbo.crm_insert_feed_workspace @Action='" + ActionType + "',@FeedChannelID='" + FeedChannelID + "',@ApplicationID='" + ApplicationID + "',@WorkSpaceID='" + WorkSpaceID + "',@workSpace='" + workSpace + "',@SpaceID='" + SpaceID + "',@Space='" + Space + "'");
                if (dt.Tables.Count > 0)
                {
                    if (dt.Tables[dt.Tables.Count - 1].Rows.Count > 0)
                    {
                        Company.FeedChannelID = dt.Tables[dt.Tables.Count - 1].Rows[0]["FeedChannelID"].ToString();
                        Company.WorkSpaceID = dt.Tables[dt.Tables.Count - 1].Rows[0]["WorkSpaceID"].ToString();
                        Company.WorkSpace = dt.Tables[dt.Tables.Count - 1].Rows[0]["WorkSpace"].ToString();
                    }

                }
            }
            else if (ActionType == "InsertSpace")
            {
                dt = cons.GetRecordWithDataset("exec glivebooks.dbo.crm_insert_feed_workspace @Action='" + ActionType + "',@FeedChannelID='" + FeedChannelID + "',@ApplicationID='" + ApplicationID + "',@WorkSpaceID='" + WorkSpaceID + "',@workSpace='" + workSpace + "',@SpaceID='" + SpaceID + "',@Space='" + Space + "'");
                if (dt.Tables.Count > 0)
                {
                    if (dt.Tables[dt.Tables.Count - 1].Rows.Count > 0)
                    {
                        Company.FeedChannelID = dt.Tables[dt.Tables.Count - 1].Rows[0]["FeedChannelID"].ToString();
                        Company.WorkSpaceID = dt.Tables[dt.Tables.Count - 1].Rows[0]["WorkSpaceID"].ToString();
                        Company.WorkSpace = dt.Tables[dt.Tables.Count - 1].Rows[0]["WorkSpace"].ToString();
                        Company.SpaceID = dt.Tables[dt.Tables.Count - 1].Rows[0]["SpaceID"].ToString();
                        Company.Spaces = dt.Tables[dt.Tables.Count - 1].Rows[0]["Spaces"].ToString();
                    }

                }
            }
            else if (ActionType == "Delete Workspace")
            {
                Response = cons.InsertUpdateCommand("exec glivebooks.dbo.crm_insert_feed_workspace @Action='" + ActionType + "',@FeedChannelID='" + FeedChannelID + "',@ApplicationID='" + ApplicationID + "',@WorkSpaceID='" + WorkSpaceID + "',@workSpace='" + workSpace + "',@SpaceID='" + SpaceID + "',@Space='" + Space + "'");

            }
            else if (ActionType == "Delete Space")
            {
                Response = cons.InsertUpdateCommand("exec glivebooks.dbo.crm_insert_feed_workspace @Action='" + ActionType + "',@FeedChannelID='" + FeedChannelID + "',@ApplicationID='" + ApplicationID + "',@WorkSpaceID='" + WorkSpaceID + "',@workSpace='" + workSpace + "',@SpaceID='" + SpaceID + "',@Space='" + Space + "'");

            }
            else if (ActionType == "get workspace") 
            { // this action also used in sales.dot when adding channel
                 dt = cons.GetRecordWithDataset("exec glivebooks.dbo.crm_insert_feed_workspace @Action='" + ActionType + "',@FeedChannelID='" + FeedChannelID + "',@ApplicationID='" + ApplicationID + "',@WorkSpaceID='" + WorkSpaceID + "',@workSpace='" + workSpace + "',@SpaceID='" + SpaceID + "',@Space='" + Space + "'");
                if (dt.Tables.Count > 0)
                {
                    if (dt.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
                        {
                            workspace.Add(new CompanyWorkSpace()
                            {
                                FeedChannelID = dt.Tables[0].Rows[i]["FeedChannelID"].ToString(),
                                WorkSpaceID = dt.Tables[0].Rows[i]["WorkSpaceID"].ToString(),
                                WorkSpace = dt.Tables[0].Rows[i]["WorkSpace"].ToString(),
                                ApplicationID = dt.Tables[0].Rows[i]["ApplicationID"].ToString(), 
                            });

                        }
                    }
                }
                //dt = cons.GetRecordWithDataset("exec glivebooks.dbo.crm_insert_feed_workspace @Action='" + ActionType + "',@FeedChannelID='" + FeedChannelID + "',@ApplicationID='" + ApplicationID + "',@WorkSpaceID='" + WorkSpaceID + "',@workSpace='" + workSpace + "',@SpaceID='" + SpaceID + "',@Space='" + Space + "'");
                //if (dt.Tables.Count > 0)
                //{
                //    if (dt.Tables[0].Rows.Count > 0)
                //    {
                //        for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
                //        {
                //            space.Add(new CompanyWorkSpace()
                //            {
                //                FeedChannelID = dt.Tables[0].Rows[i]["FeedChannelID"].ToString(),
                //                WorkSpaceID = dt.Tables[0].Rows[i]["WorkSpaceID"].ToString(),
                //                SpaceID = dt.Tables[0].Rows[i]["SpaceID"].ToString(),
                //                Space = dt.Tables[0].Rows[i]["Space"].ToString(),
                //                ApplicationID = dt.Tables[0].Rows[i]["ApplicationID"].ToString(),
                //            });

                //        }
                //    }
                //}
                Company.workspace = workspace;
                //Company.space = space;
               
            }
            else if (ActionType == "get space")
            {
                dt = cons.GetRecordWithDataset("exec glivebooks.dbo.crm_insert_feed_workspace @Action='" + ActionType + "',@FeedChannelID='" + FeedChannelID + "',@ApplicationID='" + ApplicationID + "',@WorkSpaceID='" + WorkSpaceID + "',@workSpace='" + workSpace + "',@SpaceID='" + SpaceID + "',@Space='" + Space + "'");
                if (dt.Tables.Count > 0)
                {
                    if (dt.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
                        {
                            space.Add(new CompanyWorkSpace()
                            {
                                FeedChannelID = dt.Tables[0].Rows[i]["FeedChannelID"].ToString(),
                                WorkSpaceID = dt.Tables[0].Rows[i]["WorkSpaceID"].ToString(),
                                SpaceID = dt.Tables[0].Rows[i]["SpaceID"].ToString(),
                                Space = dt.Tables[0].Rows[i]["Space"].ToString(),
                                ApplicationID = dt.Tables[0].Rows[i]["ApplicationID"].ToString(),
                                WorkSpace = dt.Tables[0].Rows[i]["WorkSpace"].ToString(),
                             
                            });

                        }
                    }
                }
                Company.space = space;
            }
            return Json(Company, JsonRequestBehavior.AllowGet);
        }

        public ActionResult crm_FeedApplicationsProcedure(string ApplicationID = "0", string ApplicationTypeID = "0", string ApplicationDescription = "", string ApplicationFeedChannelID = "0", string flag = "SHOW",string EntityFeedChannelID="")
        {
            ProjectApplications Company = new ProjectApplications();
            List<ProjectApplications> ApplicationList = new List<ProjectApplications>();         
            int Response = 0;
            DataSet dt;            
             if(flag == "INSERT" || flag == "UPDATE" || flag == "DELETE")
            {
                Response = cons.InsertUpdateCommand("exec glivebooks.dbo.crm_FeedApplicationsProcedure @ApplicationID='" + ApplicationID + "',@ApplicationTypeID='" + ApplicationTypeID + "',@ApplicationDescription='" + ApplicationDescription + "',@ApplicationFeedChannelID='" + ApplicationFeedChannelID + "',@EntityFeedChannelID='"+ EntityFeedChannelID + "',@flag='" + flag + "'");

            }
            else if (flag == "SHOW")
            {
                dt = cons.GetRecordWithDataset("exec glivebooks.dbo.crm_FeedApplicationsProcedure @ApplicationID='" + ApplicationID + "',@ApplicationTypeID='" + ApplicationTypeID + "',@ApplicationDescription='" + ApplicationDescription + "',@ApplicationFeedChannelID='" + ApplicationFeedChannelID + "',@flag='" + flag + "'");
                if (dt.Tables.Count > 0)
                {
                    if (dt.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
                        {
                            ApplicationList.Add(new ProjectApplications()
                            {
                                ApplicationID = dt.Tables[0].Rows[i]["ApplicationID"].ToString(),
                                ApplicationFeedChannelID = dt.Tables[0].Rows[i]["ApplicationFeedChannelID"].ToString(),
                                ApplicationTypeID = dt.Tables[0].Rows[i]["ApplicationTypeID"].ToString(),
                                ApplicationLogo = dt.Tables[0].Rows[i]["ApplicationLogo"].ToString(),
                                ApplicationDescription = dt.Tables[0].Rows[i]["ApplicationDescription"].ToString(),
                            });

                        }
                    }
                }

                Company.ApplicationList = ApplicationList;
            }
            
            return Json(Company, JsonRequestBehavior.AllowGet);
        }
        public string GetClientSecrets(string Social_Media_Id)
        {
            string result = "";
            DataTable dt = conn.GetRecordWithDataTable("select AppSecret,APPID from Websites_SocialMedia_ID where website_id=9 and Social_Media_Id='" + Social_Media_Id + "' ");
            if (dt.Rows.Count > 0)
            {
                result = dt.Rows[0]["APPID"].ToString() + "|" + dt.Rows[0]["AppSecret"].ToString();
            }
            return result;
        }

        public ActionResult TwitterLogin()
        {
            string codeVerifier = PkceHelper.GenerateCodeVerifier();
            string codeChallenge = PkceHelper.GenerateCodeChallenge(codeVerifier);

            // Store the code verifier in Session
            Session["code_verifier"] = codeVerifier;
            string result = GetClientSecrets("3");
            string[] obj = result.Split('|');
            var ClientId = obj[0];
            

            string authUrl = $"{XAuthConfig.AuthUrl}?" +
                             $"response_type=code&" +
                             $"client_id={ClientId}&" +
                             $"redirect_uri={HttpUtility.UrlEncode(XAuthConfig.RedirectUri)}&" +
                             $"scope={HttpUtility.UrlEncode(XAuthConfig.Scopes)}&" +
                             $"code_challenge={codeChallenge}&" +
                             $"code_challenge_method=plain";

            return Json(authUrl,JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Callback(string code,string codeVerifier)
        {
            //string codeVerifier = Session["code_verifier"] as string;
            try
            {
                string result = GetClientSecrets("3");
                string[] obj = result.Split('|');
                var ClientId = obj[0];
                var ClientSecret = obj[1];
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                using (var http = new HttpClient())
                {
                    string credentials = $"{ClientId}:{ClientSecret}";
                    string encodedCredentials = Convert.ToBase64String(Encoding.UTF8.GetBytes(credentials));
                    http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", encodedCredentials);

                    var body = new Dictionary<string, string>
                {
                    { "grant_type", "authorization_code" },
                    { "code", code },
                    { "redirect_uri", XAuthConfig.RedirectUri },
                    { "code_verifier", codeVerifier }
                };

                    var response = await http.PostAsync(XAuthConfig.TokenUrl, new FormUrlEncodedContent(body));
                    var content = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        //var tokenData = System.Text.Json.JsonSerializer.Deserialize<JsonElement>(content);
                        //var accessToken = tokenData.GetProperty("access_token").GetString();
                        return Json("Success:- " + content, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        //return Content("Error: " + content);
                        return Json("Error:- " + content, JsonRequestBehavior.AllowGet);
                    }
                }
            }
            catch(Exception ex)
            {
                return Json("Error:- " + ex.Message, JsonRequestBehavior.AllowGet);
            }
            
        }

        public async Task<ActionResult>RefreshAccessToken(string refreshToken)
        {

            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            string access_token = await RefreshAccessTokenAsync(refreshToken);
            return Json(access_token, JsonRequestBehavior.AllowGet);
        }

        public async Task<string> RefreshAccessTokenAsync(string refreshToken)
        {
            string result = GetClientSecrets("3");
            string[] obj = result.Split('|');
            var ClientId = obj[0];
            var ClientSecret = obj[1];

            string credentials = $"{ClientId}:{ClientSecret}";
            string encodedCredentials = Convert.ToBase64String(Encoding.UTF8.GetBytes(credentials));

            var client = new HttpClient();
            var request = new HttpRequestMessage(HttpMethod.Post, "https://api.twitter.com/2/oauth2/token");

            request.Headers.Add("Authorization", "Basic "+ encodedCredentials);
            

            var content = new FormUrlEncodedContent(new[]
            {
            new KeyValuePair<string, string>("grant_type", "refresh_token"),
            new KeyValuePair<string, string>("refresh_token", refreshToken)
        });

            request.Content = content;

            var response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();

            string responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Error status: {response.StatusCode}");
                Console.WriteLine($"Content: {responseBody}");
                throw new Exception("Failed to refresh X access token.");
            }

            var json = JObject.Parse(responseBody);
            string newAccessToken = json["access_token"]?.ToString();

            if (string.IsNullOrEmpty(newAccessToken))
                throw new Exception("No access_token found in X response.");

            return newAccessToken;

            //using (var client = new HttpClient())
            //{
            //    // Prepare Basic Auth header (if required by X)


            //    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", encodedCredentials);                

            //    // Build POST request body
            //    var content = new StringContent(
            //        $"grant_type=refresh_token&refresh_token={Uri.EscapeDataString(refreshToken)}",
            //        Encoding.UTF8,
            //        "application/x-www-form-urlencoded"
            //    );

            //    // Send request to the token endpoint
            //    HttpResponseMessage response = await client.PostAsync(
            //        "https://api.x.com/oauth2/token",  // Use correct endpoint from X docs
            //        content
            //    );

            //    string responseBody = await response.Content.ReadAsStringAsync();

            //    if (!response.IsSuccessStatusCode)
            //    {
            //        Console.WriteLine($"Error status: {response.StatusCode}");
            //        Console.WriteLine($"Content: {responseBody}");
            //        throw new Exception("Failed to refresh X access token.");
            //    }

            //    var json = JObject.Parse(responseBody);
            //    string newAccessToken = json["access_token"]?.ToString();

            //    if (string.IsNullOrEmpty(newAccessToken))
            //        throw new Exception("No access_token found in X response.");

            //    return newAccessToken;
            //}
        }

        [HttpPost]
        public async Task<ActionResult> PostTextTweetWithOAuth2(string tweetText, string accessToken)
        {
            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            accessToken = await RefreshAccessTokenAsync(accessToken);
            var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

            var content = new StringContent("{\"text\":\"" + tweetText + "\"}", Encoding.UTF8, "application/json");

            var response = await client.PostAsync("https://api.twitter.com/2/tweets", content);
            var responseText = await response.Content.ReadAsStringAsync();

            return Json(new { success = response.IsSuccessStatusCode, response = responseText });
        }

        //public async Task<string> UploadMedia(string filePath, string accessToken)
        //{
        //    System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;


        //    var client = new HttpClient();

        //    // OAuth 1.0a required here – use Tweetinvi or build OAuth signature manually

        //    var content = new MultipartFormDataContent();
        //    //var byteArrayContent = new ByteArrayContent(fileBytes);
        //    //byteArrayContent.Headers.ContentType = MediaTypeHeaderValue.Parse("application/octet-stream");


        //    // Build a proper OAuth 1.0a signed request here
        //    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        //    using (var webClient = new WebClient())
        //    {
        //        byte[] videoBytes = webClient.DownloadData(filePath);

        //        client.DefaultRequestHeaders.Authorization =
        //            new AuthenticationHeaderValue("Bearer", accessToken);


        //        var fileContent = new ByteArrayContent(videoBytes);
        //        fileContent.Headers.ContentType = new MediaTypeHeaderValue("video/mp4");
        //        content.Add(fileContent, "media");

        //        var resp = await client.PostAsync("https://api.x.com/2/media/upload", content);
        //        var json = JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
        //        if (!resp.IsSuccessStatusCode)
        //            throw new Exception($"Upload failed: {resp.StatusCode} {json.RootElement}");

        //        return json.RootElement.GetProperty("media_id_string").GetString();
        //        //var byteArrayContent = new ByteArrayContent(videoBytes);
        //        //byteArrayContent.Headers.ContentType = MediaTypeHeaderValue.Parse("application/octet-stream");
        //        //content.Add(byteArrayContent, "media", System.IO.Path.GetFileName(filePath));

        //        //var response = await client.PostAsync("https://upload.twitter.com/1.1/media/upload.json", content);
        //        //var responseText = await response.Content.ReadAsStringAsync();

        //        //var json = JsonConvert.DeserializeObject<dynamic>(responseText);

        //        //if (!response.IsSuccessStatusCode)
        //        //{
        //        //    throw new Exception($"Failed to upload video: {response.Content.ReadAsStringAsync().Result}");
        //        //}
        //        //return json.media_id_string;


        //    }


        //    return "";
        //}

        public async Task<string> UploadMediaOAuth2(string accessToken, byte[] fileBytes, string mimeType)
        {
            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            accessToken = await RefreshAccessTokenAsync(accessToken);
            var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var content = new MultipartFormDataContent();
            var fileContent = new ByteArrayContent(fileBytes);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue(mimeType);
            content.Add(fileContent, "media");

            var resp = await client.PostAsync("https://api.twitter.com/2/media/upload", content);
            var json = JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
            if (!resp.IsSuccessStatusCode)
                throw new Exception($"Upload failed: {resp.StatusCode} {json.RootElement}");

            return json.RootElement.GetProperty("media_id_string").GetString();
        }


        public async Task<ActionResult> PostTweetWithMedia(string tweetText,string filePath, string accessToken)
        {
            string Message = "";
            string mediaId = "";
            accessToken = await RefreshAccessTokenAsync(accessToken);
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
            try
            {
                var userClient = new TwitterClient("JjSEo8QgIhxAkRV5hTJogL9PX", "1871388375296643072-dUynuckeWfVx6d8xlFkfIPjoNVBA1n", accessToken, "ZmwfQTo-59hJUTQ1PNEutRtS96QvtcBQ8d3igy6R3g7YLbt2Rk");
            using (var webClient = new WebClient())
            {
               
                    byte[] videoBytes = webClient.DownloadData(filePath);
                    mediaId = await UploadMediaOAuth2(accessToken, videoBytes, "video/mp4");
                    //var media = await userClient.Upload.UploadTweetImageAsync(videoBytes);
                    //var tweet = await userClient.Tweets.PublishTweetAsync(new PublishTweetParameters(tweetText) { Medias = { media } });

                }
            var client = new System.Net.Http.HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken); // Only works if token has user context
            //string mediaId = await UploadMediaOAuth2(filePath, accessToken);
            var payload = new
            {
                text = tweetText,
                media = new
                {
                    media_ids = new[] { mediaId }
                }
            };

            var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");

            var response = await client.PostAsync("https://api.twitter.com/2/tweets", content);
            var responseText = await response.Content.ReadAsStringAsync();
                return Json(new { success = response.IsSuccessStatusCode, response = responseText });
            }
            catch (Exception ex)
            {
                Message = ex.Message;
            }
            return Json(new { success = 400, response = Message });
        }

        public async Task<ActionResult> GetUserDetails(string accessToken)
        {
            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            accessToken = await RefreshAccessTokenAsync(accessToken);
            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", accessToken);

                var response = await httpClient.GetAsync("https://api.twitter.com/2/users/me");
                var content = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    return Json("Success:- " + content, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json("Error:- " + content, JsonRequestBehavior.AllowGet);
                }
            }
        }


        // Helper to generate a random nonce
        private static string GenerateNonce()
        {
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(Guid.NewGuid().ToString())).Trim('=');
        }

        // Helper to create the signature base string
        private static string CreateSignatureBaseString(string url, string consumerKey, string callbackUrl, string nonce, string timestamp)
        {
            string parameterString = $"oauth_callback={UrlEncode(callbackUrl)}" +
                                     $"&oauth_consumer_key={UrlEncode(consumerKey)}" +
                                     $"&oauth_nonce={UrlEncode(nonce)}" +
                                     $"&oauth_signature_method=HMAC-SHA1" +
                                     $"&oauth_timestamp={UrlEncode(timestamp)}" +
                                     $"&oauth_version=1.0";

            string baseString = $"POST&{UrlEncode(url)}&{UrlEncode(parameterString)}";
            return baseString;
        }

        // Helper to create the HMAC-SHA1 signature
        private static string CreateSignature(string baseString, string consumerSecret)
        {
            string key = $"{UrlEncode(consumerSecret)}&";
            using (HMACSHA1 hmac = new HMACSHA1(Encoding.UTF8.GetBytes(key)))
            {
                byte[] hashBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(baseString));
                return Convert.ToBase64String(hashBytes);
            }
        }

        // Helper to URL-encode a string
        private static string UrlEncode(string value)
        {
            return HttpUtility.UrlEncode(value)
                              .Replace("+", "%20")
                              .Replace("*", "%2A")
                              .Replace("%7E", "~");
        }

        public static async Task<byte[]> GetWhatsAppQrCodeAsync()
        {
            // Download the Chromium browser if not already downloaded
            var browserFetcher = new BrowserFetcher();
            await browserFetcher.DownloadAsync();
            var browser = await Puppeteer.LaunchAsync(new LaunchOptions
            {
                Headless = false,
                ExecutablePath = @"C:\Program Files\Google\Chrome\Application\chrome.exe",
                Args = new[] {
                            "--no-sandbox",
                            "--disable-setuid-sandbox",
                            "--disable-dev-shm-usage",
                        }
                    });

            var page = await browser.NewPageAsync();

            // Navigate to WhatsApp Web
            await page.GoToAsync("https://web.whatsapp.com");

            Console.WriteLine("Waiting for QR code to load...");

            // Wait for the QR code to appear
            await page.WaitForSelectorAsync("canvas");

            // Get the QR code element (canvas) and take a screenshot
            var qrCodeElement = await page.QuerySelectorAsync("canvas");
            var qrCodeStream = await qrCodeElement.ScreenshotStreamAsync();

            // Convert the stream to a byte array
            using (var memoryStream = new MemoryStream())
            {
                await qrCodeStream.CopyToAsync(memoryStream);
                //await browser.CloseAsync();
                return memoryStream.ToArray();
            }
        }
        //public async Task<ActionResult> LaunchWithInstanceId(string instanceId)
        //{
        //    UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
        //    var qrCodeBytes = await GetWhatsAppQrCodeAsync();
        //    string path = System.IO.Path.Combine(Server.MapPath("../"), "WhatsAppQRCode.png");
        //    System.IO.File.WriteAllBytes(path, qrCodeBytes); // Save the QR code to a file (optional
        //    byte[] fileBytes = System.IO.File.ReadAllBytes(path);
        //    // Save the QR code to a file (optional)
        //    //var stream = File(fileBytes, path, "image/png");
        //    //actionResult.data = qrCodeBytes;


        //    return File(fileBytes, path, "image/png"); // Return the QR code as a byte array

        //}

        public async Task<ActionResult> LaunchWithInstanceId()
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            try
            {                
                var qrCodeBytes = await GetWhatsAppQrCodeAsync();
                string path = System.IO.Path.Combine(Server.MapPath("../"), "WhatsAppQRCode.png");
                System.IO.File.WriteAllBytes(path, qrCodeBytes); // Save the QR code to a file (optional
                byte[] fileBytes = System.IO.File.ReadAllBytes(path);

                var data = File(fileBytes, "image/png", path);
                bool status = true;
                actionResult.success = status;
                actionResult.result.Add(data);
                var result = new { ActionResult = actionResult };
                var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                
                actionResult.ErrMsg = ex.Message;
                actionResult.ErrMsgType = ErrMsgType.danger;
                actionResult.success = false;
                var result = new { ActionResult = actionResult };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

    }
}
