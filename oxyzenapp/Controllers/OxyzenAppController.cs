using OxyzenHomes;
using OxyzenHomes.App_Start;
using OxyzenHomes.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Net.Mail;
using System.Web.Http.Cors;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using System.Text;
using System.IO;
using System.Net;
using System.Web.Helpers;
using Microsoft.Reporting.WebForms;
using System.Globalization;
//using FacebookMessengerLib.API.Types;
////using FacebookMessengerLib.API.Types.Attachments;

//using FacebookMessengerLib.GeneralUtils;
//using FacebookMessengerLib.Properties;
//using FacebookMessengerLib;

namespace oxyzenapp.Controllers
{
    //http://13.126.193.5:50101/workplace/Index?ContactID=APL-82901&AgencyID=IND-MUM-00002&DeveloperID=#!
    //[EnableCors(origins: "http://13.126.193.5", headers: "*", methods: "*")]
    public class OxyzenAppController : Controller
    {
        //MessengerAPI _MessengerAPI = new MessengerAPI("EAAXsxWkjVWkBAHdPZCzGHfsUj1tVKc7rhk9pCBjl4xkoFbWZCSzc5pcM9TFHLn8eFgRZCVwmX5cPDorhlFflFInk0mKc7yzvf53WofZAb9v9P1aZCaGAPJZBNEoQQ2to8j0a4zCqWVFo8oicNt5SUKKiraRGhMNDEmLJo1CChlZBMNCxvZBYAHvA");
        CultureInfo CInfo = new CultureInfo("hi-IN");

        private ConnnectionMaster con = new ConnnectionMaster();

       

        [HttpGet]
        public async Task<ActionResult> Associates(string Associate_id)
        {
            var Model = new ReassignModel();
            DataTable dt = await con.GetRecord("exec getallassociate @applicant_id='" + Associate_id + "'");
            List<ReassignAssociates> list = new List<ReassignAssociates>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new ReassignAssociates()
                    {
                        AssociateId = dt.Rows[i]["applicant_id"].ToString(),
                        name = dt.Rows[i]["Name"].ToString(),
                    });
                }
            }
            Model._ReassignAssociates = list;
            return Json(Model, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> Projects(string AssociateId)
        {
            var Model = new ReassignModel();
            DataTable dt = await con.GetRecord("exec showprojectsapp @AssociateId='" + AssociateId + "'");
            List<ReassignProjects> list = new List<ReassignProjects>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new ReassignProjects()
                    {
                        Project_id = int.Parse(dt.Rows[i]["Project_id"].ToString()),
                        Project_name = dt.Rows[i]["Project_name"].ToString()
                    });
                }
            }
            Model._ReassignProjects = list;
            return Json(Model, JsonRequestBehavior.AllowGet);
        }


        public async Task<ActionResult> getMailID(string applicant_id)
        {
            string emailid = "";
            Crm_Add_Activity _Crm_Add_Activity = new Crm_Add_Activity();
            List<Crm_Activity_Type> at = new List<Crm_Activity_Type>();
            DataTable dt = await con.GetRecord("select top 1 email from [ode].dbo.user_email where applicant_id='" + applicant_id + "'");
            if (dt.Rows.Count > 0)
            {
                emailid = dt.Rows[0][0].ToString();


            }

            return Json(emailid, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Crm_Activity_Type()
        {
            Crm_Add_Activity _Crm_Add_Activity = new Crm_Add_Activity();
            List<Crm_Activity_Type> at = new List<Crm_Activity_Type>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.show_crm_activity_type");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    at.Add(new Crm_Activity_Type()
                    {
                        TypeImage = dt.Rows[i]["TypeImage"].ToString(),
                        CRMActivityTypeID = dt.Rows[i]["CRMActivityTypeID"].ToString(),
                        Description = dt.Rows[i]["Description"].ToString()
                    });
                }
            }
            _Crm_Add_Activity._Crm_Activity_Type = at;
            return Json(_Crm_Add_Activity, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> show_Activity_Type()
        {
            Crm_Add_Activity _Crm_Add_Activity = new Crm_Add_Activity();
            List<Crm_Activity_Type> at = new List<Crm_Activity_Type>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.show_crmactivitytype_withall");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    at.Add(new Crm_Activity_Type()
                    {
                        CRMActivityTypeID = dt.Rows[i]["CRMActivityTypeID"].ToString(),
                        Description = dt.Rows[i]["Description"].ToString()
                    });
                }
            }
            _Crm_Add_Activity._Crm_Activity_Type = at;
            return Json(_Crm_Add_Activity, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> Crm_Activity_Sub_Type(string CRMActivityTypeID)
        {
            Crm_Add_Activity _Crm_Add_Activity = new Crm_Add_Activity();
            List<Crm_Activity_Sub_Type> ast = new List<Crm_Activity_Sub_Type>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.show_crm_activity_Sub_Type @CRMActivityTypeID='" + CRMActivityTypeID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ast.Add(new Crm_Activity_Sub_Type()
                    {
                        SubTypeImage = dt.Rows[i]["SubTypeImage"].ToString(),
                        ActivitySubTypeID = dt.Rows[i]["ActivitySubTypeID"].ToString(),
                        Description = dt.Rows[i]["Description"].ToString(),
                        Defaultduration = int.Parse(dt.Rows[i]["DefaultDuration"].ToString())
                    });
                }
            }
            _Crm_Add_Activity._Crm_Activity_Sub_Type = ast;

            return Json(_Crm_Add_Activity, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> Crm_Activity_Channel(string CRMActivityTypeID)
        {
            Crm_Add_Activity _Crm_Add_Activity = new Crm_Add_Activity();
            List<Crm_Activity_Channel> ac = new List<Crm_Activity_Channel>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.show_crm_Activity_Channel @CRMActivityTypeID='" + CRMActivityTypeID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ac.Add(new Crm_Activity_Channel()
                    {
                        ActivityChannelID = dt.Rows[i]["ActivityChannelID"].ToString(),
                        Channel_Description = dt.Rows[i]["Channel_Description"].ToString()
                    });
                }
            }
            _Crm_Add_Activity._Crm_Activity_Channel = ac;
            return Json(_Crm_Add_Activity, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> ShowProjects()
        {
            AddLeadManual _AddLeadManual = new AddLeadManual();
            List<ProjectsList> ac = new List<ProjectsList>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.crm_get_project_list ");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ac.Add(new ProjectsList()
                    {
                        project_id = int.Parse(dt.Rows[i]["project_id"].ToString()),
                        name = dt.Rows[i]["name"].ToString()
                    });
                }
            }
            _AddLeadManual._ProjectsList = ac;
            return Json(_AddLeadManual, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> AdvertisingMedia(int MediaCategoryID)
        {
            AddLeadManual _AddLeadManual = new AddLeadManual();
            List<crm_Advertising_Media> ac = new List<crm_Advertising_Media>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.show_crm_advertising_media @MediaCategoryID='" + MediaCategoryID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ac.Add(new crm_Advertising_Media()
                    {
                        MediaTypeID = int.Parse(dt.Rows[i]["MediaTypeID"].ToString()),
                        MediaTypeDescription = dt.Rows[i]["MediaTypeDescription"].ToString()
                    });
                }
            }
            _AddLeadManual._crm_Advertising_Media = ac;
            return Json(_AddLeadManual, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> ShowChannels()
        {
            AddLeadManual _AddLeadManual = new AddLeadManual();
            List<Channels> ac = new List<Channels>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.show_Channels ");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ac.Add(new Channels()
                    {
                        SalesChannelID = int.Parse(dt.Rows[i]["SalesChannelID"].ToString()),
                        SalesChannelDescription = dt.Rows[i]["SalesChannelDescription"].ToString()
                    });
                }
            }
            _AddLeadManual._channels = ac;
            return Json(_AddLeadManual, JsonRequestBehavior.AllowGet);
        }

        public async Task<JsonResult> ShowLeadActivity(string WebsiteID, string AssociateID, string LeadThreadID, string CRMActivityTypeID, string CRMActivitystatus)
        {
            Crm_Add_Activity _Crm_Add_Activity = new Crm_Add_Activity();
            List<crm_lead_activity> ac = new List<crm_lead_activity>(); 
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.show_lead_activity @WebsiteID='" + WebsiteID + "',@AssociateID='" + AssociateID + "', @LeadThreadID='" + LeadThreadID + "',@CRMActivityTypeID='" + CRMActivityTypeID + "',@CRMActivitystatus='" + CRMActivitystatus + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ac.Add(new crm_lead_activity()
                    {
                        Autoid = int.Parse(dt.Rows[i]["Autoid"].ToString()),
                        LeadThreadID = dt.Rows[i]["LeadThreadID"].ToString(),
                        websiteid = int.Parse(dt.Rows[i]["websiteid"].ToString()),
                        ActivityThreadID = dt.Rows[i]["ActivityThreadID"].ToString(),
                        ActivitySubTypeID = dt.Rows[i]["ActivitySubTypeID"].ToString(),
                        ActivityChannelID = dt.Rows[i]["ActivityChannelID"].ToString(),
                        ActivityDescription = dt.Rows[i]["ActivityDescription"].ToString(),
                        ActivityDate = dt.Rows[i]["ActivityDate"].ToString(),
                        sub_Description = dt.Rows[i]["sub_Description"].ToString(),
                        SubTypeImage = dt.Rows[i]["SubTypeImage"].ToString(),
                        ActivityStatus_Image = dt.Rows[i]["ActivityStatus_Image"].ToString(),
                        TypeImage = dt.Rows[i]["TypeImage"].ToString(),
                        thread_data_count = int.Parse(dt.Rows[i]["thread_data_count"].ToString()),
                        thread_review_count = int.Parse(dt.Rows[i]["thread_review_count"].ToString()),
                        Channel_Description = dt.Rows[i]["Channel_Description"].ToString(),
                        ColorCode = dt.Rows[i]["ColorCode"].ToString(),
                        Status_Description = dt.Rows[i]["Status_Description"].ToString(),
                        ActivityReport = dt.Rows[i]["Status_Report"].ToString(),
                        Activity_Status = dt.Rows[i]["Activity_Status"].ToString(),
                        Confirm_sts = dt.Rows[i]["Confirm_sts"].ToString(),
                        c_count = int.Parse(dt.Rows[i]["c_count"].ToString()),
                        mobile = dt.Rows[i]["mobile"].ToString(),
                        File_type = dt.Rows[i]["File_type"].ToString(),
                        File_text = dt.Rows[i]["File_text"].ToString(),
                        StartDateTime = dt.Rows[i]["StartDateTime"].ToString(),
                        EndDateTime = dt.Rows[i]["EndDateTime"].ToString(),
                    });
                }
            }
            _Crm_Add_Activity._crm_lead_activity = ac;
            var jsonresult = Json(_Crm_Add_Activity, JsonRequestBehavior.AllowGet);
            jsonresult.MaxJsonLength = int.MaxValue;
            return jsonresult;
        }

        public async Task<ActionResult> showInteraction(string GuestId)
        {
            AddInteraction _AddInteraction = new AddInteraction();
            List<show_interaction> ac = new List<show_interaction>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.show_interaction @Guestid='" + GuestId + "' ");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ac.Add(new show_interaction()
                    {
                        full_name = dt.Rows[i]["full_name"].ToString(),
                        mobile = dt.Rows[i]["mobile"].ToString(),
                        Placement = dt.Rows[i]["Placement"].ToString(),
                        tag_label = dt.Rows[i]["tag_label"].ToString(),
                        ID = int.Parse(dt.Rows[i]["ID"].ToString()),
                        Interaction_TypeID = int.Parse(dt.Rows[i]["Interaction_TypeID"].ToString()),
                        Interaction_ID = dt.Rows[i]["Interaction_ID"].ToString(),
                        GuestID = dt.Rows[i]["GuestID"].ToString(),
                        CreateDate = dt.Rows[i]["CreateDate"].ToString(),
                        Interaction_Message = dt.Rows[i]["Interaction_Message"].ToString(),
                        leadstatusicon = dt.Rows[i]["leadstatusicon"].ToString(),
                        Interaction_TypeDescription = dt.Rows[i]["Interaction_TypeDescription"].ToString()
                    });
                }
            }
            _AddInteraction._show_interaction = ac;
            return Json(_AddInteraction, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> showRescheduleReason()
        {
            AddReScheduleReason _AddReScheduleReason = new AddReScheduleReason();
            List<show_crmRescheduleReason> ac = new List<show_crmRescheduleReason>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.show_rescheduleReason");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ac.Add(new show_crmRescheduleReason()
                    {
                        ReSchedule_ReasonID = dt.Rows[i]["ReSchedule_ReasonID"].ToString(),
                        Reason_Description = dt.Rows[i]["Reason_Description"].ToString()
                    });
                }
            }
            _AddReScheduleReason._show_RescheduleReason = ac;
            return Json(_AddReScheduleReason, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> ShowOverview(string LeadThreadID, string AssociateID, string WebsiteID, string CRMActivityTypeID, string applicant_id, string agencyid, string developerid)
        {
            AddOverview _AddOverview = new AddOverview();
            List<overview_bind> ac = new List<overview_bind>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.overview_bind @LeadThreadID='" + LeadThreadID + "',@Associate_ID='" + AssociateID + "', @WebsiteID='" + WebsiteID + "',@applicant_id='" + applicant_id + "',@agencyid='" + agencyid + "',@developerid='" + developerid + "'");
            if (dt.Rows.Count > 0)
            {
                ac.Add(new overview_bind()
                {
                    AIV = dt.Rows[0]["AIV"].ToString(),
                    area_unit_name = dt.Rows[0]["area_unit_name"].ToString(),
                    address1 = dt.Rows[0]["address1"].ToString(),
                    address2 = dt.Rows[0]["address2"].ToString(),
                    district_name = dt.Rows[0]["district_name"].ToString(),
                    state_name = dt.Rows[0]["state_name"].ToString(),
                    country_name = dt.Rows[0]["country_name"].ToString(),
                    pincode = dt.Rows[0]["pincode"].ToString(),
                    Staying_since = dt.Rows[0]["Staying_since"].ToString(),
                    doa = dt.Rows[0]["doa"].ToString(),
                    created_date = dt.Rows[0]["created_date"].ToString(),
                    Self_Employed_Non_Professional = dt.Rows[0]["Self_Employed_Non_Professional"].ToString(),
                    Self_Employed_Professional = dt.Rows[0]["Self_Employed_Professional"].ToString(),
                    Describeyourself = dt.Rows[0]["Describeyourself"].ToString(),
                    Outlook = dt.Rows[0]["Outlook"].ToString(),
                    Pinterest = dt.Rows[0]["Pinterest"].ToString(),
                    Google_plus = dt.Rows[0]["Google_plus"].ToString(),
                    Yahoo = dt.Rows[0]["Yahoo"].ToString(),
                    Instagram = dt.Rows[0]["Instagram"].ToString(),
                    linkedin_id = dt.Rows[0]["linkedin_id"].ToString(),
                    twitter_id = dt.Rows[0]["twitter_id"].ToString(),
                    facebook_id = dt.Rows[0]["facebook_id"].ToString(),
                    passport_no = dt.Rows[0]["passport_no"].ToString(),
                    mobile_country_code = dt.Rows[0]["mobile_country_code"].ToString(),
                    driving_licence_no = dt.Rows[0]["driving_licence_no"].ToString(),
                    locality_name = dt.Rows[0]["locality_name"].ToString(),
                    Status_Description = dt.Rows[0]["Status_Description"].ToString(),
                    maritial_status = dt.Rows[0]["maritial_status"].ToString(),
                    Aadhar_card_no = dt.Rows[0]["Aadhar_card_no"].ToString(),
                    Pan_card_no = dt.Rows[0]["Pan_card_no"].ToString(),
                    Voters_ID = dt.Rows[0]["Voters_ID"].ToString(),
                    dob = dt.Rows[0]["dob"].ToString(),
                    mobile = dt.Rows[0]["mobile"].ToString(),
                    passport_Status = dt.Rows[0]["passport_Status"].ToString(),
                    Pan_card_Status = dt.Rows[0]["Pan_card_Status"].ToString(),
                    Voters_Status = dt.Rows[0]["Voters_Status"].ToString(),
                    Aadhar_card_Status = dt.Rows[0]["Aadhar_card_Status"].ToString(),
                    driving_licence_Status = dt.Rows[0]["driving_licence_Status"].ToString(),
                    email = dt.Rows[0]["email"].ToString(),
                    profile_pic = dt.Rows[0]["profile_pic"].ToString(),
                    gender = dt.Rows[0]["gender"].ToString(),
                    WebsiteID = int.Parse(dt.Rows[0]["WebsiteID"].ToString()),
                    contact_id = dt.Rows[0]["contactid"].ToString(),
                    LeadThreadID = dt.Rows[0]["LeadThreadID"].ToString(),
                    LeadTagValue = int.Parse(dt.Rows[0]["LeadTagValue"].ToString()),
                    Associate_ID = dt.Rows[0]["Associate_ID"].ToString(),
                    name = dt.Rows[0]["name"].ToString(),
                    site_address = dt.Rows[0]["site_address"].ToString().Trim(),
                    complete_address = dt.Rows[0]["Complete_address"].ToString(),
                    Bhk_Caption = dt.Rows[0]["Bhk_Caption"].ToString(),
                    Area_Caption = dt.Rows[0]["Area_Caption"].ToString(),
                    Price_Caption = dt.Rows[0]["Price_Caption"].ToString(),
                    Value_Range = dt.Rows[0]["Value_Range"].ToString(),
                    Average_Price_Caption = dt.Rows[0]["Average_Price_Caption"].ToString(),
                    Possession_Date = dt.Rows[0]["Possession_Date"].ToString(),
                    salutation = dt.Rows[0]["salutation"].ToString(),
                    full_name = dt.Rows[0]["full_name"].ToString(),
                    Lattitude = dt.Rows[0]["Lattitude"].ToString(),
                    Longitude = dt.Rows[0]["Longitude"].ToString(),
                    TargetConversionDate = dt.Rows[0]["TargetConversionDate"].ToString(),
                    _ShowLoginPic = new ShowLoginPic()
                    {
                        applicant_id = dt.Rows[0]["applicant_id"].ToString(),
                        profile_pic = dt.Rows[0]["profile_pic"].ToString(),
                        CalendarID = dt.Rows[0]["calenderid"].ToString(),
                        Phonebookid = dt.Rows[0]["Phonebookid"].ToString(),
                        Agency_ID = dt.Rows[0]["Agency_ID"].ToString(),
                        Developer_Id = dt.Rows[0]["DeveloperId"].ToString(),
                        Agencyname = dt.Rows[0]["agencyname"].ToString(),
                        type = dt.Rows[0]["type"].ToString(),
                        roletype = dt.Rows[0]["roletype"].ToString(),
                        full_name = dt.Rows[0]["full_name"].ToString(),
                        email = dt.Rows[0]["full_name"].ToString(),
                    },
                    //_Lead_Status = new Lead_Status()
                    //{
                    //    grand_total = int.Parse(dt.Rows[0]["grand_total"].ToString()),
                    //    Total = int.Parse(dt.Rows[0]["Total"].ToString()),
                    //    LeadTagValue = int.Parse(dt.Rows[0]["LeadTagValue"].ToString()),
                    //    Project = dt.Rows[0]["Project"].ToString(),
                    //    Hot = int.Parse(dt.Rows[0]["Hot"].ToString()),
                    //    ACTIVE = int.Parse(dt.Rows[0]["ACTIVE"].ToString()),
                    //    IN_ACTIVE = int.Parse(dt.Rows[0]["IN-ACTIVE"].ToString()),
                    //    WON = int.Parse(dt.Rows[0]["WON"].ToString()),
                    //    INTERESTED = int.Parse(dt.Rows[0]["INTERESTED"].ToString()),
                    //    locality_name = dt.Rows[0]["locality_name"].ToString()
                    //},
                    _Crm_showMedia_Sales = new Crm_showMedia_Sales()
                    {
                        MediaCategoryDescription = dt.Rows[0]["MediaCategoryDescription"].ToString(),
                        MediaTypeDescription = dt.Rows[0]["MediaTypeDescription"].ToString(),
                        SalesChannelDescription = dt.Rows[0]["SalesChannelDescription"].ToString(),
                        ContactID = dt.Rows[0]["ContactID"].ToString()
                    },
                    ContactList = new oxyzenapp.Models.Contact()
                    {
                        LeadTagValue = int.Parse(dt.Rows[0]["LeadTagValue"].ToString()),
                        applicant_id = dt.Rows[0]["ContactID"].ToString(),
                        Associate_ID = dt.Rows[0]["Associate_ID"].ToString(),
                        LeadId = dt.Rows[0]["LeadThreadId"].ToString(),
                        name = dt.Rows[0]["Name"].ToString(),
                        mobile = dt.Rows[0]["contact"].ToString(),
                        image = dt.Rows[0]["image"].ToString(),
                        Associate_name = dt.Rows[0]["name1"].ToString(),
                        typeid = int.Parse(dt.Rows[0]["typeid"].ToString()),
                        websiteid = int.Parse(dt.Rows[0]["websiteid"].ToString()),
                        LeadTagTypeID = dt.Rows[0]["LeadTagTypeID"].ToString(),
                        Isshow = dt.Rows[0]["Isshow"].ToString(),
                        LeadCreationDate = dt.Rows[0]["LeadCreationDate"].ToString(),
                        stage = dt.Rows[0]["leadthreadper"].ToString(),
                        stagedesc = dt.Rows[0]["stagedesc"].ToString(),
                        email = dt.Rows[0]["email"].ToString(),
                        tagcount = int.Parse(dt.Rows[0]["tagcount"].ToString()),
                        TargetConversionDate = dt.Rows[0]["TargetConversionDate"].ToString()
                    },

                });

            }


            List<quotations> _quote = new List<quotations>();
            DataTable dt1 = await con.GetRecord("exec glivebooks.dbo.crm_show_quotes @LeadThreadID='" + LeadThreadID + "', @WebsiteID='" + WebsiteID + "',");
            //DataTable dt1 = await con.GetRecord("exec glivebooks.dbo.crm_show_overview_quotes @LeadThreadID='" + LeadThreadID + "', @WebsiteID='" + WebsiteID + "',@AssociateID='" + AssociateID + "'");
            if (dt1.Rows.Count > 0)
            {
                _quote.Add(new quotations()
                {
                    AIV = dt1.Rows[0]["AIV"].ToString(),
                    QuotationDate = dt1.Rows[0]["QuotationDate"].ToString(),
                    Area_unit = dt1.Rows[0]["Area_unit"].ToString(),
                    Value_Range = dt1.Rows[0]["Value_Range"].ToString(),
                    Price_Caption = dt1.Rows[0]["Price_Caption"].ToString(),
                    area_unitname = dt1.Rows[0]["area_unitname"].ToString(),
                    BaseRate = dt1.Rows[0]["BaseRate"].ToString(),
                    Bhk_Caption = dt1.Rows[0]["Bhk_Caption"].ToString(),
                    AV = dt1.Rows[0]["AV"].ToString(),
                    BV = dt1.Rows[0]["BV"].ToString(),
                    Generate_Unit_Name = dt1.Rows[0]["Generate_Unit_Name"].ToString(),
                    Area_Caption = dt1.Rows[0]["Area_Caption"].ToString(),
                    Average_Price_Caption = dt1.Rows[0]["Average_Price_Caption"].ToString(),
                    StatusIcon = dt1.Rows[0]["StatusIcon"].ToString(),
                    QuotationRevisionNumber = dt1.Rows[0]["QuotationRevisionNumber"].ToString(),
                    Currency = dt1.Rows[0]["Currency"].ToString().Replace("`", "<i class='fa fa-inr' aria-hidden='true' style='font-size:15px;'></i>")
                });

            }

            List<crm_showoverview_lead_activity> showoverview_lead_activity = new List<crm_showoverview_lead_activity>();
            DataTable dt2 = await con.GetRecord("exec glivebooks.dbo.crm_showoverview_lead_activity @LeadThreadID='" + LeadThreadID + "',@WebsiteID ='" + WebsiteID + "',@AssociateID='" + AssociateID + "',@CRMActivityTypeID='" + CRMActivityTypeID + "'");
            if (dt2.Rows.Count > 0)
            {
                showoverview_lead_activity.Add(new crm_showoverview_lead_activity
                {
                    Autoid = int.Parse(dt2.Rows[0]["Autoid"].ToString()),
                    LeadThreadID = dt2.Rows[0]["LeadThreadID"].ToString(),
                    websiteid = int.Parse(dt2.Rows[0]["websiteid"].ToString()),
                    ActivityThreadID = dt2.Rows[0]["ActivityThreadID"].ToString(),
                    ActivitySubTypeID = dt2.Rows[0]["ActivitySubTypeID"].ToString(),
                    ActivityChannelID = dt2.Rows[0]["ActivityChannelID"].ToString(),
                    ActivityDescription = dt2.Rows[0]["ActivityDescription"].ToString(),
                    ActivityDate = dt2.Rows[0]["ActivityDate"].ToString(),
                    sub_Description = dt2.Rows[0]["sub_Description"].ToString(),
                    SubTypeImage = dt2.Rows[0]["SubTypeImage"].ToString(),
                    ActivityStatus_Image = dt2.Rows[0]["ActivityStatus_Image"].ToString(),
                    TypeImage = dt2.Rows[0]["TypeImage"].ToString(),
                    thread_data_count = int.Parse(dt2.Rows[0]["thread_data_count"].ToString()),
                    thread_review_count = int.Parse(dt2.Rows[0]["thread_review_count"].ToString()),
                    Channel_Description = dt2.Rows[0]["Channel_Description"].ToString(),
                    ColorCode = dt2.Rows[0]["ColorCode"].ToString(),
                    Status_Description = dt2.Rows[0]["Status_Description"].ToString(),
                    ActivityReport = dt2.Rows[0]["Status_Report"].ToString(),
                    Activity_Status = dt2.Rows[0]["Activity_Status"].ToString(),
                    Confirm_sts = dt2.Rows[0]["Confirm_sts"].ToString(),
                    mobile = dt2.Rows[0]["mobile"].ToString(),
                    c_count = int.Parse(dt2.Rows[0]["c_count"].ToString()),
                    CallOutActivityDate = dt2.Rows[0]["CallOutActivityDate"].ToString(),
                    LastUpdatedActivityDate = dt2.Rows[0]["LastUpdatedActivityDate"].ToString(),
                    SiteVisitActivityDate = dt2.Rows[0]["SiteVisitActivityDate"].ToString(),
                    WhenCreatedActivityDate = dt2.Rows[0]["WhenCreatedActivityDate"].ToString(),
                    StartDateTime = dt2.Rows[0]["StartDateTime"].ToString(),
                    EndDateTime = dt2.Rows[0]["EndDateTime"].ToString(),
                });
            }

            _AddOverview._overview_bind = ac;
            _AddOverview._quotations = _quote;
            _AddOverview._crm_showoverview_lead_activity = showoverview_lead_activity;

            return Json(_AddOverview, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> TargetConversionDate(string LeadThreadID)
        {
            string date = "";
            AddOverview _AddOverview = new AddOverview();
            List<overview_bind> ac = new List<overview_bind>();
            DataTable dt = await con.GetRecord("select format(TargetConversionDate,'dd-MMM-yyyy') from glivebooks.dbo.crm_lead_thread where LeadthreadID='" + LeadThreadID + "'");
            if (dt.Rows.Count > 0)
            {
                date = dt.Rows[0][0].ToString();
            }

            return Json(date, JsonRequestBehavior.AllowGet);
        }



        public async Task<ActionResult> Interaction_Record(string Interaction_ID)
        {
            AddInteraction _AddInteraction = new AddInteraction();
            List<interactionrecord> ac = new List<interactionrecord>();
            DataTable dt = await con.GetRecord("exec ode.dbo.get_interactionrecord @Interaction_ID='" + Interaction_ID + "' ");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ac.Add(new interactionrecord()
                    {
                        Interaction_ID = dt.Rows[i]["Interaction_ID"].ToString(),
                        GuestID = dt.Rows[i]["GuestID"].ToString(),
                        CreateDate = dt.Rows[i]["CreateDate"].ToString(),
                        Interaction_Message = dt.Rows[i]["Interaction_Message"].ToString(),
                        Interaction_TypeDescription = dt.Rows[i]["Interaction_TypeDescription"].ToString(),
                        full_name = dt.Rows[i]["full_name"].ToString(),
                        mobile = dt.Rows[i]["mobile"].ToString(),
                        email = dt.Rows[i]["email"].ToString(),
                        URL = dt.Rows[i]["URL"].ToString(),
                        PageName = dt.Rows[i]["PageName"].ToString(),
                        Placement = dt.Rows[i]["Placement"].ToString(),
                        Interaction_TypeID = dt.Rows[i]["Interaction_TypeID"].ToString(),
                        tagtype = dt.Rows[i]["tagtype"].ToString(),
                        tagvalue = dt.Rows[i]["tagvalue"].ToString(),
                        ReviewThreadID = dt.Rows[i]["ReviewThreadID"].ToString(),
                        ratingID = dt.Rows[i]["ratingID"].ToString(),
                        Phone_callid = dt.Rows[i]["Phone_callid"].ToString(),
                        Form_buttonid = dt.Rows[i]["Form_buttonid"].ToString(),
                        Form_ButtonName = dt.Rows[i]["Form_ButtonName"].ToString(),
                        WebsiteID = dt.Rows[i]["WebsiteID"].ToString(),
                        ThreadTitle = dt.Rows[i]["ThreadTitle"].ToString(),
                        GuestText = dt.Rows[i]["GuestText"].ToString(),
                        rating = dt.Rows[i]["rating"].ToString(),
                        name = dt.Rows[i]["name"].ToString()
                    });
                }
            }
            _AddInteraction._interactionrecord = ac;
            return Json(_AddInteraction, JsonRequestBehavior.AllowGet);
        }


        public async Task<ActionResult> quotationRecord(string LeadThreadID, int WebsiteID)
        {
            AddQuotation _AddQuotation = new AddQuotation();
            List<quotation> ac = new List<quotation>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.showquote_bind @LeadThreadID='" + LeadThreadID + "', @WebsiteID='" + WebsiteID + "' ");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ac.Add(new quotation()
                    {
                        AutoID = dt.Rows[i]["AutoID"].ToString(),
                        LeadThreadID = dt.Rows[i]["LeadThreadID"].ToString(),
                        WebsiteID = int.Parse(dt.Rows[i]["WebsiteID"].ToString()),
                        InventoryID = dt.Rows[i]["InventoryID"].ToString(),
                        CRM_InventoryID = dt.Rows[i]["CRM_InventoryID"].ToString(),
                        QuotationRevisionNumber = dt.Rows[i]["QuotationRevisionNumber"].ToString(),
                        BaseRate = dt.Rows[i]["BaseRate"].ToString(),
                        BV = dt.Rows[i]["BV"].ToString(),
                        AV = dt.Rows[i]["AV"].ToString(),
                        MC = dt.Rows[i]["MC"].ToString(),
                        GT = dt.Rows[i]["GT"].ToString(),
                        AIV = dt.Rows[i]["AIV"].ToString(),
                        Currency = dt.Rows[i]["Currency"].ToString(),
                        Area_unit = dt.Rows[i]["Area_unit"].ToString(),
                        QuotationDate = dt.Rows[i]["QuotationDate"].ToString(),
                        Deal_StatusID = dt.Rows[i]["Deal_StatusID"].ToString(),
                        Deal_Status = dt.Rows[i]["Deal_Status"].ToString(),
                        Unit_name = dt.Rows[i]["Unit_name"].ToString()
                    });
                }
            }
            _AddQuotation._quotation = ac;
            return Json(_AddQuotation, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> buildingname(int project_id)
        {
            Addbuild_name _Addbuild_name = new Addbuild_name();
            List<build_name> ac = new List<build_name>();
            DataTable dt = await con.GetRecord("exec buil_name_bind @project_id='" + project_id + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ac.Add(new build_name()
                    {
                        building_id = int.Parse(dt.Rows[i]["building_id"].ToString()),
                        Building_Name = dt.Rows[i]["Building_Name"].ToString()
                    });
                }
            }
            _Addbuild_name._build_name = ac;

            return Json(_Addbuild_name, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> buildingFiltername(string projectid)
        {
            Addbuild_name _Addbuild_name = new Addbuild_name();
            List<build_name> ac = new List<build_name>();
            DataTable dt = await con.GetRecord("exec BuildingName @projectid='" + projectid + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ac.Add(new build_name()
                    {
                        building_id = int.Parse(dt.Rows[i]["building_id"].ToString()),
                        Building_Name = dt.Rows[i]["Building_Name"].ToString()
                    });
                }
            }
            _Addbuild_name._build_name = ac;

            return Json(_Addbuild_name, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> UnitFiltername(string projectid)
        {
            Addbuild_name _Addbuild_name = new Addbuild_name();
            List<build_name> ac = new List<build_name>();
            DataTable dt = await con.GetRecord("exec UnitFilter @projectid='" + projectid + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ac.Add(new build_name()
                    {
                        building_id = int.Parse(dt.Rows[i]["Inventory_ID"].ToString()),
                        Building_Name = dt.Rows[i]["Generate_Unit_Name"].ToString()
                    });
                }
            }
            _Addbuild_name._build_name = ac;

            return Json(_Addbuild_name, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> ConfigurationFiltername(string projectid)
        {
            Addbuild_name _Addbuild_name = new Addbuild_name();
            List<build_name> ac = new List<build_name>();
            DataTable dt = await con.GetRecord("exec ConfigureFilter @project_id='" + projectid + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ac.Add(new build_name()
                    {
                        building_id = int.Parse(dt.Rows[i]["Project_Config_Id"].ToString()),
                        Building_Name = dt.Rows[i]["Salable_Area"].ToString()
                    });
                }
            }
            _Addbuild_name._build_name = ac;

            return Json(_Addbuild_name, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> inventorywithgenerate_bind(string project_id, string Building_Id)
        {
            Addinventorywithgenerate _Addinventorywithgenerate = new Addinventorywithgenerate();
            List<inventorywithgenerate> ac = new List<inventorywithgenerate>();
            DataTable dt = await con.GetRecord("exec oxyzen_homes.dbo.inventory_genearte @project_id='" + project_id + "',@Building_Id='" + Building_Id + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ac.Add(new inventorywithgenerate()
                    {
                        Inventory_ID = dt.Rows[i]["Inventory_ID"].ToString(),
                        Generate_Unit_Name = dt.Rows[i]["Generate_Unit_Name"].ToString()
                    });
                }
            }
            _Addinventorywithgenerate._inventorywithgenerate = ac;
            return Json(_Addinventorywithgenerate, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Projectconfiguration(int project_id)
        {
            Addsalablewithprojectconfigid _Addsalablewithprojectconfigid = new Addsalablewithprojectconfigid();
            List<salablewithprojectconfigid> ac = new List<salablewithprojectconfigid>();
            DataTable dt = await con.GetRecord("exec salablewithproject_configid @project_id='" + project_id + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ac.Add(new salablewithprojectconfigid()
                    {
                        Project_Config_Id = int.Parse(dt.Rows[i]["Project_Config_Id"].ToString()),
                        Salable_Area = dt.Rows[i]["Salable_Area"].ToString()
                    });
                }
            }
            _Addsalablewithprojectconfigid._salablewithprojectconfigid = ac;
            return Json(_Addsalablewithprojectconfigid, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> project_name(string LeadThreadID)
        {
            List<project_name> ac = new List<project_name>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.project_name @LeadThreadID='" + LeadThreadID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ac.Add(new project_name() { Name = dt.Rows[i]["Name"].ToString() });
                }
            }
            return Json(ac, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> InsertQuotes(string LeadThreadID, string Project_ID, string Building_ID, string Wing_ID, string UnitNumber, string WebsiteID, string Inventory_ID, string Project_Config_ID, string CRM_InventoryID, string QuotationRevisionNumber, string BaseRate, string SalesPrice, string type, string AssociateID, string AreatypeId,string LandPrice)
        {
            Getquote _Getquote = new Getquote();
            DataTable dt = new DataTable();
            string baserate = "";
            if (type == "Sales")
            {
                DataTable dtprice = await con.GetRecord(" exec FindTotalValue @ProjectID='" + Project_ID + "',@Building_Id='" + Building_ID + "',@Wing_ID='" + Wing_ID + "',@Floor_LayoutID='',@UnitID='',@FloorID='',@InventoryID='" + Inventory_ID + "',@Project_Config_Id='" + Project_Config_ID + "',@Totalvalue='" + SalesPrice + "',@BasicAreaTypeID='" + AreatypeId + "',@Tax_GroupID=0,@landrate=" + LandPrice + "  ");
                if (dtprice.Rows.Count > 0)
                {
                    baserate = dtprice.Rows[0]["salesprice"].ToString();
                }
            }
            if (LandPrice == "")
            {
                LandPrice = "0.00";
            }
            if (type == "Sales")
            {
                BaseRate = "0";
            }
            else
            {
                SalesPrice = "0";
            }
            dt = await con.GetRecord("exec glivebooks.dbo.crm_insert_quotes @LeadThreadID='" + LeadThreadID + "',@Project_ID='" + Project_ID + "',@Building_ID='" + Building_ID + "',@Wing_ID='" + Wing_ID + "',@UnitNumber='" + UnitNumber + "',@WebsiteID ='" + WebsiteID + "',@Inventory_ID='" + Inventory_ID + "',@Project_Config_ID='" + Project_Config_ID + "',@CRM_InventoryID='" + CRM_InventoryID + "',@QuotationRevisionNumber='" + QuotationRevisionNumber + "',@BaseRate=" + BaseRate + ",@AreatypeId='" + AreatypeId + "',@landrate=" + LandPrice + ",@TotalAmount='" + SalesPrice + "'");




            if (dt.Rows.Count > 0)
            {
                _Getquote.CRM_InventoryID = dt.Rows[0]["CRM_InventoryID"].ToString();
                _Getquote.QuotationRevisionNumber = dt.Rows[0]["QuotationRevisionNumber"].ToString();
                DataTable dtpush = await con.GetRecord(" exec glivebooks.dbo.sendFeednotification @LeadThreadID='" + LeadThreadID + "',@Target_ID='" + dt.Rows[0]["CRM_InventoryID"].ToString() + "',@SystemFeedEventType_ID=3");
                if (dtpush.Rows.Count > 0)
                {
                    for (int i = 0; i < dtpush.Rows.Count; i++)
                    {
                        DataTable dt1 = await con.GetRecord("select DeviceID from ode.dbo.contactalertkey where websiteid='3' and ContactID='" + dtpush.Rows[i]["Associate_ID"].ToString() + "'");
                        if (dt1.Rows.Count > 0)
                        {
                            for (int k = 0; k < dt1.Rows.Count; k++)
                            {
                                sendnotification(dt1.Rows[k]["DeviceID"].ToString(), dtpush.Rows[i]["FeedFormattedText"].ToString());
                            }
                        }
                        //sendnotification(dtpush.Rows[i]["AppTokenkey"].ToString(), dtpush.Rows[i]["FeedFormattedText"].ToString());
                    }
                }
            }

            return Json(_Getquote, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> ShowAssociateQuotes(string WebsiteID, string AssociateID, string project_id, string activitystatusid, string fromdate, string todate, string ApplicantID, string leadstatusid, string buildingid, string unitid, string configurationid,string agencyid,string developerid,string city_id )
        {
            Showquote _Showquote = new Showquote();
            List<bindquote> _quote = new List<bindquote>();
            DataSet dt = con.GetRecordWithDataset("exec glivebooks.dbo.crm_associate_quotes @WebsiteID='" + WebsiteID + "',@AssociateID='" + AssociateID + "',@project_id ='" + project_id + "',@activitystatusid='" + activitystatusid + "',@fromdate='" + fromdate + "',@todate='" + todate + "',@ApplicantID='" + ApplicantID + "',@leadstatusid='" + leadstatusid + "',@buildingid='" + buildingid + "',@unitid='" + unitid + "',@configurationid='" + configurationid + "',@agencyid='"+ agencyid + "',@developerid='"+ developerid + "',@city_id='"+ city_id + "'");
            if (dt.Tables.Count > 0)
            {
                if (dt.Tables[1].Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
                    {
                        _quote.Add(new bindquote
                        {
                            Inventory_ID = dt.Tables[1].Rows[i]["Inventory_ID"].ToString(),
                            Project_Config_Id = dt.Tables[1].Rows[i]["Project_Config_Id"].ToString(),                            
                            project_id = dt.Tables[1].Rows[i]["project_id"].ToString(),
                            AIV = dt.Tables[1].Rows[i]["AIV"].ToString(),
                            QuotationDate = dt.Tables[1].Rows[i]["QuotationDate"].ToString(),
                            Currency = dt.Tables[1].Rows[i]["Currency"].ToString(),
                            Value_Range = dt.Tables[1].Rows[i]["Value_Range"].ToString(),
                            Price_Caption = dt.Tables[1].Rows[i]["Price_Caption"].ToString(),
                            QuotationRevisionNumber = dt.Tables[1].Rows[i]["QuotationRevisionNumber"].ToString(),
                            CRM_InventoryID = dt.Tables[1].Rows[i]["CRM_InventoryID"].ToString(),
                            Generate_Unit_Name = dt.Tables[1].Rows[i]["Generate_Unit_Name"].ToString(),
                            Area_Caption = dt.Tables[1].Rows[i]["Area_Caption"].ToString(),
                            Average_Price_Caption = dt.Tables[1].Rows[i]["Average_Price_Caption"].ToString(),
                            StatusIcon = dt.Tables[1].Rows[i]["StatusIcon"].ToString(),
                            leadstatusicon = dt.Tables[1].Rows[i]["leadstatusicon"].ToString(),
                            Leadname = dt.Tables[1].Rows[i]["Leadname"].ToString(),
                            Project_id = dt.Tables[1].Rows[i]["Project_id"].ToString(),
                            Project = dt.Tables[1].Rows[i]["Project"].ToString(),
                            workprogress = dt.Tables[1].Rows[i]["workprogress"].ToString(),
                            Phonenumber = dt.Tables[1].Rows[i]["Phonenumber"].ToString(),
                            contactID = dt.Tables[1].Rows[i]["contactID"].ToString(),
                            LeadThreadID = dt.Tables[1].Rows[i]["LeadThreadID"].ToString(),
                            leadthreadper = dt.Tables[1].Rows[i]["leadthreadper"].ToString(),
                            stagedesc = dt.Tables[1].Rows[i]["stagedesc"].ToString(),
                            tagcount = dt.Tables[1].Rows[i]["tagcount"].ToString(),
                            EmailID = dt.Tables[1].Rows[i]["EmailID"].ToString(),
                            LeadCreationDate = dt.Tables[1].Rows[i]["LeadCreationDate"].ToString(),
                        });
                    }

                }

            }

            _Showquote._bindquote = _quote;
            return Json(_Showquote, JsonRequestBehavior.AllowGet);
        }



        public async Task<ActionResult> ShowAssociateQuotesproject(string WebsiteID, string AssociateID, string project_id, string activitystatusid, string fromdate, string todate, string ApplicantID, string leadstatusid, string buildingid, string unitid, string configurationid, string agencyid, string developerid, string city_id)
        {
            var model = new Add_Show_crm_projectFeed();
            List<Class_Show_crm_projectFeed> list = new List<Class_Show_crm_projectFeed>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.crm_associate_quotes @WebsiteID='" + WebsiteID + "',@AssociateID='" + AssociateID + "',@project_id ='" + project_id + "',@activitystatusid='" + activitystatusid + "',@fromdate='" + fromdate + "',@todate='" + todate + "',@ApplicantID='" + ApplicantID + "',@leadstatusid='" + leadstatusid + "',@buildingid='" + buildingid + "',@unitid='" + unitid + "',@configurationid='" + configurationid + "',@agencyid='" + agencyid + "',@developerid='" + developerid + "',@city_id='" + city_id + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Class_Show_crm_projectFeed()
                    {
                        LeadTagValue = dt.Rows[i]["Project_id"].ToString(),
                        Logo = dt.Rows[i]["Logo"].ToString(),
                        name = dt.Rows[i]["Project"].ToString(),
                        total = dt.Rows[i]["total"].ToString()
                    });
                }
            }
            model._Class_Show_crm_projectFeed = list;
            var jsonresult = Json(model, JsonRequestBehavior.AllowGet);
            jsonresult.MaxJsonLength = int.MaxValue;
            return jsonresult;
        }



        public async Task<ActionResult> ShowAssociateQuotesCount(string WebsiteID, string AssociateID, string project_id, string activitystatusid, string fromdate, string todate, string ApplicantID, string leadstatusid, string buildingid, string unitid, string configurationid)
        {
            Showquote _Showquote = new Showquote();
            List<bindquote> _quote = new List<bindquote>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.crm_associate_quotes_count @WebsiteID='" + WebsiteID + "',@AssociateID='" + AssociateID + "',@project_id ='" + project_id + "',@activitystatusid='" + activitystatusid + "',@fromdate='" + fromdate + "',@todate='" + todate + "',@ApplicantID='" + ApplicantID + "',@leadstatusid='" + leadstatusid + "',@buildingid='" + buildingid + "',@unitid='" + unitid + "',@configurationid='" + configurationid + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _quote.Add(new bindquote
                    {
                        Inventory_ID = dt.Rows[i]["Quoted"].ToString(),
                        Project_Config_Id = dt.Rows[i]["Accepted"].ToString(),
                        project_id = dt.Rows[i]["Rejected"].ToString(),
                        AIV = dt.Rows[i]["Revised"].ToString(),
                        QuotationDate = dt.Rows[i]["De-Activated"].ToString(),


                    });
                }

            }

            _Showquote._bindquote = _quote;
            return Json(_Showquote, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> ShowQuotes(string LeadThreadID, string WebsiteID, string AssociateID)
        {
            Showquote _Showquote = new Showquote();
            List<bindquote> _quote = new List<bindquote>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.crm_show_quotes @LeadThreadID='" + LeadThreadID + "',@WebsiteID ='" + WebsiteID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _quote.Add(new bindquote
                    {
                        Inventory_ID = dt.Rows[i]["CRM_InventoryID"].ToString(),
                        Project_Config_Id = dt.Rows[i]["Project_Config_Id"].ToString(),
                        project_id = dt.Rows[i]["project_id"].ToString(),
                        AIV = dt.Rows[i]["AIV"].ToString(),
                        Autoid = int.Parse(dt.Rows[i]["QuoteID"].ToString()),
                        QuotationDate = dt.Rows[i]["QuotationDate"].ToString(),
                        Currency = dt.Rows[i]["Currency"].ToString(),
                        Value_Range = dt.Rows[i]["Value_Range"].ToString(),
                        Price_Caption = dt.Rows[i]["Price_Caption"].ToString(),
                        QuotationRevisionNumber = dt.Rows[i]["QuotationRevisionNumber"].ToString(),
                        CRM_InventoryID = dt.Rows[i]["CRM_InventoryID"].ToString(),
                        Generate_Unit_Name = dt.Rows[i]["Generate_Unit_Name"].ToString(),
                        Area_Caption = dt.Rows[i]["Area_Caption"].ToString(),
                        Average_Price_Caption = dt.Rows[i]["Average_Price_Caption"].ToString(),
                        StatusIcon = dt.Rows[i]["StatusIcon"].ToString(),
                        totalbal = dt.Rows[i]["totalbal"].ToString()
                    });
                }

            }

            _Showquote._bindquote = _quote;
            return Json(_Showquote, JsonRequestBehavior.AllowGet);
        }


        public async Task<ActionResult> QuotesDetail(string LeadThreadID, string AutoID)
        {
            Showquote _Showquote = new Showquote();
            List<bindquote> _quote = new List<bindquote>();
            //DataTable dt = await con.GetRecord("exec glivebooks.dbo.crm_quotes_Details @LeadThreadID='" + LeadThreadID + "',@AutoID ='" + AutoID + "'");
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.crm_show_quotes @LeadThreadID='" + LeadThreadID + "',@WebsiteID ='3',@QuoteID='"+ AutoID + "'");
            if (dt.Rows.Count > 0)
            {

                _Showquote._quotesDetail = new bindquote
                {
                    Inventory_ID = dt.Rows[0]["Inventory_ID"].ToString(),
                    Project_Config_Id = dt.Rows[0]["Project_Config_Id"].ToString(),
                    project_id = dt.Rows[0]["project_id"].ToString(),
                    AIV = dt.Rows[0]["AIV"].ToString(),
                    QuotationDate = dt.Rows[0]["QuotationDate"].ToString(),
                    Currency = dt.Rows[0]["Currency"].ToString(),
                    Value_Range = dt.Rows[0]["Value_Range"].ToString(),
                    Price_Caption = dt.Rows[0]["Price_Caption"].ToString(),
                    QuotationRevisionNumber = dt.Rows[0]["QuotationRevisionNumber"].ToString(),
                    CRM_InventoryID = dt.Rows[0]["CRM_InventoryID"].ToString(),
                    Generate_Unit_Name = dt.Rows[0]["Generate_Unit_Name"].ToString(),
                    Area_Caption = dt.Rows[0]["Area_Caption"].ToString(),
                    Average_Price_Caption = dt.Rows[0]["Average_Price_Caption"].ToString(),
                    StatusIcon = dt.Rows[0]["StatusIcon"].ToString(),
                    //BuildingName = dt.Rows[0]["BuildingName"].ToString(),
                    //Unit_Code = dt.Rows[0]["Unitno"].ToString(),
                    //Wing_Name = dt.Rows[0]["Wing_Name"].ToString(),
                    //Unit_Name = dt.Rows[0]["Unit_Name"].ToString(),
                    //FloorNumber = dt.Rows[0]["FloorNumber"].ToString(),
                    //Configname = dt.Rows[0]["Configname"].ToString(),
                    //direction = dt.Rows[0]["direction"].ToString(),
                    //directiontext = dt.Rows[0]["directiontext"].ToString(),
                    //viewtext = dt.Rows[0]["viewtext"].ToString(),
                };


            }


            return Json(_Showquote, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> ShowReschedule(int WebsiteID, string LeadThreadID, string ActivityThreadID)
        {
            AddShowReschedule _AddShowReschedule = new AddShowReschedule();
            List<Show_reschedule> list = new List<Show_reschedule>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.crm_showReschedule @WebsiteID ='" + WebsiteID + "',@LeadThreadID='" + LeadThreadID + "',@ActivityThreadID='" + ActivityThreadID + "' ");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Show_reschedule
                    {
                        SerialNumber = dt.Rows[i]["SerialNumber"].ToString(),
                        ActivityThreadScheduling_StatusID = dt.Rows[i]["ActivityThreadScheduling_StatusID"].ToString(),
                        ActivityThreadID = dt.Rows[i]["ActivityThreadID"].ToString(),
                        LeadThreadID = dt.Rows[i]["LeadThreadID"].ToString(),
                        Reason_Description = dt.Rows[i]["Reason_Description"].ToString(),
                        WebsiteID = int.Parse(dt.Rows[i]["WebsiteID"].ToString()),
                        ReSchedule_ReasonID = dt.Rows[i]["ReSchedule_ReasonID"].ToString(),
                        schedule_date = dt.Rows[i]["schedule_date"].ToString(),
                        EndTime = dt.Rows[i]["EndTime"].ToString(),
                        Enddate = dt.Rows[i]["Enddate"].ToString(),
                        Date = dt.Rows[i]["Date"].ToString(),
                        StartTime = dt.Rows[i]["StartTime"].ToString(),
                        ActivitySubTypeID = dt.Rows[i]["ActivitySubTypeID"].ToString(),
                        eventid = dt.Rows[i]["CalenderEventid"].ToString(),
                    });
                }
            }
            _AddShowReschedule._Show_reschedule = list;
            return Json(_AddShowReschedule, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> ShowLoginProfilePic(string applicant_id, string developerid, string agencyid)
        {
            AddShowLoginPic _AddShowLoginPic = new AddShowLoginPic();
            List<ShowLoginPic> list = new List<ShowLoginPic>();
            DataTable dt = await con.GetRecord("exec ode.dbo.login_profile_pic '" + applicant_id + "','" + agencyid + "','" + developerid + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new ShowLoginPic
                    {
                        applicant_id = dt.Rows[i]["applicant_id"].ToString(),
                        profile_pic = dt.Rows[i]["profile_pic"].ToString(),
                        CalendarID = dt.Rows[i]["calenderid"].ToString(),
                        Phonebookid = dt.Rows[i]["Phonebookid"].ToString(),
                        Agency_ID = dt.Rows[i]["Agency_ID"].ToString(),
                        Developer_Id = dt.Rows[i]["DeveloperId"].ToString(),
                        Agencyname = dt.Rows[i]["agencyname"].ToString(),
                        type = dt.Rows[i]["type"].ToString(),
                        roletype = dt.Rows[i]["roletype"].ToString(),
                        full_name = dt.Rows[i]["full_name"].ToString(),
                        email = dt.Rows[i]["email"].ToString(),
                    });
                }
            }
            _AddShowLoginPic._ShowLoginPic = list;
            return Json(_AddShowLoginPic, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> ShowCrm_Adv_MediaCategory()
        {
            AddShowCrm_Adv_MediaCategory _AddShowCrm_Adv_MediaCategory = new AddShowCrm_Adv_MediaCategory();
            List<ShowCrm_Adv_MediaCategory> list = new List<OxyzenHomes.Models.ShowCrm_Adv_MediaCategory>();
            DataTable dt = await con.GetRecord("select * from glivebooks.dbo.crm_Advertising_Media_Category");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new ShowCrm_Adv_MediaCategory
                    {
                        MediaCategoryDescription = dt.Rows[i]["MediaCategoryDescription"].ToString(),
                        MediaCategoryID = int.Parse(dt.Rows[i]["MediaCategoryID"].ToString())
                    });

                }
            }
            _AddShowCrm_Adv_MediaCategory._ShowCrm_Adv_MediaCategory = list;
            return Json(_AddShowCrm_Adv_MediaCategory, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> ShowActivity_Status()
        {
            AddActivity_Status _AddActivity_Status = new AddActivity_Status();
            List<Activity_Status> list = new List<Activity_Status>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.activity_status");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Activity_Status
                    {
                        Scheduled_count = int.Parse(dt.Rows[i]["Scheduled_count"].ToString()),
                        In_Progress_count = int.Parse(dt.Rows[i]["In_Progress_count"].ToString()),
                        Overdue_count = int.Parse(dt.Rows[i]["Overdue_count"].ToString()),
                        Pending_count = int.Parse(dt.Rows[i]["Pending_count"].ToString()),
                        Scheduled_Image = dt.Rows[i]["Scheduled_Image"].ToString(),
                        In_Progress_Image = dt.Rows[i]["In_Progress_Image"].ToString(),
                        Overdue_Image = dt.Rows[i]["Overdue_Image"].ToString(),
                        Pending_Image = dt.Rows[i]["Pending_Image"].ToString()
                    });
                }
            }
            _AddActivity_Status._Activity_Status = list;
            return Json(_AddActivity_Status, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> ShowLeadStatus(string projectID, string applicant_id, string agencyId, string developerId)
        {
            AddLead_Status _AddLead_Status = new AddLead_Status();
            List<Lead_Status> list = new List<Lead_Status>();
            DataTable dt = await con.GetRecord("exec [oxyzen_homes].dbo.[getLeadsofproject] @applicant_id='" + applicant_id + "',@projectID='" + projectID + "',@agencyId='" + agencyId + "',@developerId='" + developerId + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Lead_Status
                    {
                        grand_total = int.Parse(dt.Rows[i]["grand_total"].ToString()),
                        Total = int.Parse(dt.Rows[i]["Total"].ToString()),
                        LeadTagValue = int.Parse(dt.Rows[i]["LeadTagValue"].ToString()),
                        Project = dt.Rows[i]["Project"].ToString(),
                        Hot = int.Parse(dt.Rows[i]["Hot"].ToString()),
                        ACTIVE = int.Parse(dt.Rows[i]["ACTIVE"].ToString()),
                        IN_ACTIVE = int.Parse(dt.Rows[i]["IN-ACTIVE"].ToString()),
                        WON = int.Parse(dt.Rows[i]["WON"].ToString()),
                        INTERESTED = int.Parse(dt.Rows[i]["INTERESTED"].ToString()),
                        locality_name = dt.Rows[i]["locality_name"].ToString()
                    });
                }

            }
            _AddLead_Status._Lead_Status = list;
            return Json(_AddLead_Status, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> UpdateLeadActivityStatus()
        {
            AddUpdateStatusofLeadActivity _AddUpdateStatusofLeadActivity = new AddUpdateStatusofLeadActivity();
            List<UpdateLeadActivityStatus> list = new List<UpdateLeadActivityStatus>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.updatestatus");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new UpdateLeadActivityStatus
                    {
                        ActivityStatusID = dt.Rows[i]["ActivityStatusID"].ToString()
                    });

                }
            }
            _AddUpdateStatusofLeadActivity._UpdateLeadActivityStatus = list;
            return Json(_AddUpdateStatusofLeadActivity, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult Pricesheet(int ProjectID, int? Building_Id, int? Wing_ID, int? FloorID, string UnitID, int? InventoryID, int? Project_Config_Id, decimal? SalesPrice)
        // public async Task<ActionResult> Pricesheet(int ProjectID, string Building_Id, string Wing_ID, int? FloorID, int? UnitID, int? UnitNumber, int? Project_Config_Id, decimal? SalesPrice)
        {
            if (SalesPrice == null)
            {
                SalesPrice = 0;
            }
            var _pricesheetdata = new pricesheetdata();

            DataSet dt = con.GetRecordWithDataset(" exec bindpricesheet @ProjectID=" + ProjectID + ",@Building_Id='" + Building_Id + "',@Wing_ID='" + Wing_ID + "',@Floor_LayoutID='',@FloorID='" + FloorID + "', @UnitID='" + UnitID + "' ,@InventoryID='" + InventoryID + "', @Project_Config_Id='" + Project_Config_Id + "', @SalesPrice=" + SalesPrice + "");
            if (dt.Tables[0].Rows.Count > 0)
            {
                _pricesheetdata.Project_id = int.Parse(dt.Tables[0].Rows[0]["Project_id"].ToString());
                _pricesheetdata.name = dt.Tables[0].Rows[0]["name"].ToString();
                _pricesheetdata.Project_Config_Id = int.Parse(dt.Tables[0].Rows[0]["Project_Config_Id"].ToString());
                _pricesheetdata.Carpet_Area = dt.Tables[0].Rows[0]["Carpet_Area"].ToString();
                _pricesheetdata.CARPET_AREA_RERA = dt.Tables[0].Rows[0]["CARPET_AREA_RERA"].ToString();
                _pricesheetdata.Salable_Area = dt.Tables[0].Rows[0]["Salable_Area"].ToString();
                _pricesheetdata.bhk_details = dt.Tables[0].Rows[0]["bhk_details"].ToString();
                _pricesheetdata.Generate_Unit_Name = dt.Tables[0].Rows[0]["Generate_Unit_Name"].ToString();
                _pricesheetdata.Unit_Code = dt.Tables[0].Rows[0]["Unit_Code"].ToString();
                _pricesheetdata.FloorNumber = dt.Tables[0].Rows[0]["FloorNumber"].ToString();
                _pricesheetdata.Building_Name = dt.Tables[0].Rows[0]["Building_Name"].ToString();
                _pricesheetdata.Wing_Name = dt.Tables[0].Rows[0]["Wing_Name"].ToString();
                _pricesheetdata.booking_amount = dt.Tables[0].Rows[0]["booking_amount"].ToString();
                _pricesheetdata.city_name = dt.Tables[0].Rows[0]["city_name"].ToString();
                _pricesheetdata.region_name = dt.Tables[0].Rows[0]["region_name"].ToString();
                _pricesheetdata.locality_name = dt.Tables[0].Rows[0]["locality_name"].ToString();
                _pricesheetdata.unit_name = dt.Tables[0].Rows[0]["unit_name"].ToString();
                _pricesheetdata.Project_Terms_And_Condition = dt.Tables[0].Rows[0]["Project_Terms_And_Condition"].ToString();
                _pricesheetdata.currentdate = dt.Tables[0].Rows[0]["currentdate"].ToString();
                _pricesheetdata.booking_currency = dt.Tables[0].Rows[0]["booking_currency"].ToString().Replace("`", "<i class='fa fa-inr' aria-hidden='true' style='font-size:15px;'></i>");
                _pricesheetdata.project_logo = dt.Tables[0].Rows[0]["project_logo"].ToString().Replace(@"\", @"/");
                _pricesheetdata.developer_logo = dt.Tables[0].Rows[0]["developer_logo"].ToString().Replace(@"\", @"/");
                _pricesheetdata.PLCvalue = dt.Tables[0].Rows[0]["PLCvalue"].ToString();
                _pricesheetdata.plc_currency = dt.Tables[0].Rows[0]["plc_currency"].ToString().Replace("`", "<i class='fa fa-inr' aria-hidden='true' style='font-size:14px;'></i>");
                _pricesheetdata.plc_areaunit = dt.Tables[0].Rows[0]["plc_areaunit"].ToString();
                _pricesheetdata.building_id = int.Parse(dt.Tables[0].Rows[0]["Building_Id"].ToString());
                _pricesheetdata.Inventory_ID = int.Parse(dt.Tables[0].Rows[0]["Inventory_ID"].ToString());
                _pricesheetdata.rera_carpet_rate = dt.Tables[0].Rows[0]["rera_carpet_rate"].ToString();
            }
            if (dt.Tables[1].Rows.Count > 0)
            {
                List<pricesheet> list = new List<pricesheet>();

                for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
                {
                    list.Add(new pricesheet()
                    {
                        ProjectPrice_SheetDetailsid = int.Parse(dt.Tables[1].Rows[i]["ProjectPrice_SheetDetailsid"].ToString()),

                        VersionNo = dt.Tables[1].Rows[i]["VersionNo"].ToString(),
                        Charge_type = dt.Tables[1].Rows[i]["Charge_type"].ToString(),
                        Charges_ID = int.Parse(dt.Tables[1].Rows[i]["Charges_ID"].ToString()),
                        chargename = dt.Tables[1].Rows[i]["chargename"].ToString(),
                        Tax_TypeID = int.Parse(dt.Tables[1].Rows[i]["Tax_TypeID"].ToString()),
                        Tax_Name = dt.Tables[1].Rows[i]["Tax_Name"].ToString(),
                        PLCType_ID = int.Parse(dt.Tables[1].Rows[i]["PLCType_ID"].ToString()),
                        CalculationType_ID = int.Parse(dt.Tables[1].Rows[i]["CalculationType_ID"].ToString()),
                        Calculation = dt.Tables[1].Rows[i]["Calculation"].ToString(),
                        AreaType_ID = int.Parse(dt.Tables[1].Rows[i]["AreaType_ID"].ToString()),
                        Area_Description = dt.Tables[1].Rows[i]["Area_Description"].ToString(),
                        Value = decimal.Parse(dt.Tables[1].Rows[i]["Value"].ToString()),
                        Includein_AgreementValue = bool.Parse(dt.Tables[1].Rows[i]["Includein_AgreementValue"].ToString()),
                        GST = dt.Tables[1].Rows[i]["GST"].ToString(),
                        Surcharge1 = decimal.Parse(dt.Tables[1].Rows[i]["Surcharge1"].ToString()),
                        Surcharge2 = decimal.Parse(dt.Tables[1].Rows[i]["Surcharge2"].ToString()),
                        Total_GST = decimal.Parse(dt.Tables[1].Rows[i]["Total_GST"].ToString()),
                        Total_Value = dt.Tables[1].Rows[i]["Total_Value"].ToString(),
                        Includein_CommissionPayment = bool.Parse(dt.Tables[1].Rows[i]["Includein_CommissionPayment"].ToString()),
                        Rate = dt.Tables[1].Rows[i]["Rate"].ToString(),
                        paymentStage_Description = dt.Tables[1].Rows[i]["paymentStage_Description"].ToString(),
                        SalesPrice = decimal.Parse(dt.Tables[1].Rows[i]["SalesPrice"].ToString()),
                        SalesPrice_areaunit = dt.Tables[1].Rows[i]["SalesPrice_areaunit"].ToString(),
                        SalesPrice_currency = dt.Tables[1].Rows[i]["SalesPrice_currency"].ToString(),
                        priceCurrency = dt.Tables[1].Rows[i]["priceCurrency"].ToString(),
                        Area_Unit_name = dt.Tables[1].Rows[i]["Area_Unit_name"].ToString(),
                        area = dt.Tables[1].Rows[i]["area"].ToString(),
                        final_value = dt.Tables[1].Rows[i]["final_value"].ToString()
                    });
                }
                _pricesheetdata._pricesheet = list;
            }

            if (dt.Tables[2].Rows.Count > 0)
            {
                List<pricepaymentschedule> listpaymentschedule = new List<pricepaymentschedule>();

                for (int i = 0; i < dt.Tables[2].Rows.Count; i++)
                {
                    listpaymentschedule.Add(new pricepaymentschedule()
                    {
                        stageno = int.Parse(dt.Tables[2].Rows[i]["stageno"].ToString()),
                        Stage_Description = dt.Tables[2].Rows[i]["Stage_Description"].ToString(),
                        Payment_Stage = dt.Tables[2].Rows[i]["Payment_Stage"].ToString(),
                        Percentage = decimal.Parse(dt.Tables[2].Rows[i]["Percentage"].ToString()),
                        Cumulative_Percentage = decimal.Parse(dt.Tables[2].Rows[i]["Cumulative_Percentage"].ToString()),
                        Amount = decimal.Parse(dt.Tables[2].Rows[i]["Amount"].ToString()),
                        per_amount = dt.Tables[2].Rows[i]["per_amount"].ToString(),
                        cumu_peramt = dt.Tables[2].Rows[i]["cumu_peramt"].ToString(),
                        Currency = dt.Tables[2].Rows[i]["Currency"].ToString()
                    });
                }
                _pricesheetdata._pricepaymentschedule = listpaymentschedule;
            }

            return Json(_pricesheetdata, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> CreateActivityThreadReviews(string LeadThreadID, string WebsiteID, string ActivityThreadID, string Reviewby, string ReviewText)
        {
            string msg = "";
            int i = con.InsertUpdateCommand(" exec glivebooks.dbo.insert_activity_thread_reviews @LeadThreadID='" + LeadThreadID + "',@WebsiteID='" + WebsiteID + "',@ActivityThreadID='" + ActivityThreadID + "',@ActivityReviewedBy='" + Reviewby + "',@ReviewRecommendations='" + ReviewText + "' ");
            if (i > 0)
            {
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> CreateActivityThreadData(string LeadThreadID, string WebsiteID, string ActivityThreadID, string ActivityThreadTagTypeID, string ActivityThreadTagValue)
        {
            string msg = "";
            int i = con.InsertUpdateCommand(" exec glivebooks.dbo.insert_ActivityThreadData @LeadThreadID='" + LeadThreadID + "',@WebsiteID='" + WebsiteID + "',@ActivityThreadID='" + ActivityThreadID + "',@ActivityThreadTagTypeID='" + ActivityThreadTagTypeID + "',@ActivityThreadTagValue='" + ActivityThreadTagValue + "' ");
            if (i > 0)
            {
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> show_activityTabdetails(string LeadThreadID, string WebsiteID, string ActivityThreadID)
        {
            AddActivityTabDetils _AddActivityTabDetils = new AddActivityTabDetils();
            List<ShowReview> list = new List<ShowReview>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.show_activity_reviewed @LeadThreadID='" + LeadThreadID + "',@WebsiteID='" + WebsiteID + "',@ActivityThreadID='" + ActivityThreadID + "' ");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new ShowReview
                    {
                        ActivityReviewedBy = dt.Rows[i]["ActivityReviewedBy"].ToString(),
                        ReviewRecommendations = dt.Rows[i]["ReviewRecommendations"].ToString(),
                        Date = dt.Rows[i]["Date"].ToString(),
                        Name = dt.Rows[i]["Name"].ToString()

                    });

                }
            }
            _AddActivityTabDetils._ShowReview = list;

            List<ShowData> list1 = new List<ShowData>();
            DataTable dt1 = await con.GetRecord("exec glivebooks.dbo.show_activity_data @LeadThreadID='" + LeadThreadID + "',@WebsiteID='" + WebsiteID + "',@ActivityThreadID='" + ActivityThreadID + "'");
            if (dt1.Rows.Count > 0)
            {
                for (int i = 0; i < dt1.Rows.Count; i++)
                {
                    list1.Add(new ShowData
                    {
                        ActivityTagTypeID = dt1.Rows[i]["ActivityTagTypeID"].ToString(),
                        ActivityTagValue = dt1.Rows[i]["ActivityTagValue"].ToString(),
                        DateNow = dt1.Rows[i]["DateNow"].ToString(),
                    });

                }
            }
            _AddActivityTabDetils._ShowData = list1;

            List<ShowActivityDescription> list2 = new List<ShowActivityDescription>();
            DataTable dt2 = await con.GetRecord("exec glivebooks.dbo.show_activity_desciption @LeadThreadID='" + LeadThreadID + "',@WebsiteID='" + WebsiteID + "',@ActivityThreadID='" + ActivityThreadID + "'");
            if (dt2.Rows.Count > 0)
            {
                for (int i = 0; i < dt2.Rows.Count; i++)
                {
                    list2.Add(new ShowActivityDescription
                    {
                        ActivityDescription = dt2.Rows[i]["ActivityDescription"].ToString(),
                        ActivityReport = dt2.Rows[i]["ActivityReport"].ToString()

                    });

                }
            }
            _AddActivityTabDetils._ShowActivityDescription = list2;

            return Json(_AddActivityTabDetils, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> ShowAssociateDetails(int project_id)
        {
            AddshowAssociateDetails _AddshowAssociateDetails = new AddshowAssociateDetails();
            List<ShowAssociateDetails> list = new List<ShowAssociateDetails>();
            DataTable dt = await con.GetRecord("exec showAssociate_details @project_id='" + project_id + "' ");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new ShowAssociateDetails
                    {
                        Associate_ID = dt.Rows[i]["Associate_ID"].ToString(),
                        full_name = dt.Rows[i]["full_name"].ToString(),
                        Developer_id = dt.Rows[i]["Developer_id"].ToString(),
                        AssociateFor = dt.Rows[i]["AssociateFor"].ToString(),
                        Agency_Id = dt.Rows[i]["Agency_Id"].ToString(),

                    });

                }
            }
            _AddshowAssociateDetails._ShowAssociateDetails = list;
            return Json(_AddshowAssociateDetails, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> CreateActivityThreadscheduling_confirmation(string LeadThreadID, string WebsiteID, string ActivityThreadID, string SerialNumber, string ConfirmCallDateTime, string AssociateID, string Confirmation_Report)
        {
            string msg = "";
            int i = con.InsertUpdateCommand(" exec glivebooks.dbo.insert_activity_thread_scheduling_confirmation @LeadThreadID='" + LeadThreadID + "',@WebsiteID='" + WebsiteID + "',@ActivityThreadID='" + ActivityThreadID + "',@SerialNumber='" + SerialNumber + "',@ConfirmCallDateTime='" + ConfirmCallDateTime + "',@AssociateID='" + AssociateID + "',@Confirmation_Report='" + Confirmation_Report + "' ");
            if (i > 0)
            {
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> crm_showLeadThreadTagType(string Leadthreadid)
        {
            CRMLeadThreadTagType _CRMLeadThreadTagType = new CRMLeadThreadTagType();
            List<CRMLeadThreadTagTypelist> _CRMLeadThreadTagTypelist = new List<CRMLeadThreadTagTypelist>();
            DataTable dt = await con.GetRecord(" exec glivebooks.dbo.crm_showLeadThreadTagType @Leadthreadid='" + Leadthreadid + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _CRMLeadThreadTagTypelist.Add(new CRMLeadThreadTagTypelist
                    {
                        AutoID = int.Parse(dt.Rows[i]["AutoID"].ToString()),
                        DataType = dt.Rows[i]["DataType"].ToString(),
                        LeadThreadTagDescription = dt.Rows[i]["LeadThreadTagDescription"].ToString(),
                        LeadThreadTagTypeID = dt.Rows[i]["LeadThreadTagTypeID"].ToString(),
                        LeadThreadTagValueby = dt.Rows[i]["LeadThreadTagValueby"].ToString(),
                        LeadThreadTagvalue = dt.Rows[i]["value"].ToString(),
                        WebsiteID = int.Parse(dt.Rows[i]["WebsiteID"].ToString())
                    });
                }
            }

            crm_LeadThreadTag_optionList _crm_LeadThreadTag_optionList = new crm_LeadThreadTag_optionList();
            List<crm_LeadThreadTag_optionList> lst = new List<crm_LeadThreadTag_optionList>();
            DataTable dt1 = await con.GetRecord(" exec glivebooks.dbo.crm_LeadThreadTag_optionList_show");
            if (dt1.Rows.Count > 0)
            {
                for (int i = 0; i < dt1.Rows.Count; i++)
                {
                    lst.Add(new crm_LeadThreadTag_optionList
                    {
                        AutoID = int.Parse(dt1.Rows[i]["AutoID"].ToString()),
                        LeadThreadTagTypeID = dt1.Rows[i]["LeadThreadTagTypeID"].ToString(),
                        LeadThreadTagValue = dt1.Rows[i]["LeadThreadTagValue"].ToString(),
                        WebsiteID = int.Parse(dt1.Rows[i]["WebsiteID"].ToString()),
                        Sort_order = int.Parse(dt1.Rows[i]["Sortorder"].ToString()),
                    });
                }
            }
            _CRMLeadThreadTagType._crm_LeadThreadTag_optionList = lst;
            _CRMLeadThreadTagType._CRMLeadThreadTagTypelist = _CRMLeadThreadTagTypelist;
            return Json(_CRMLeadThreadTagType, JsonRequestBehavior.AllowGet);

        }

        public async Task<ActionResult> crm_insertLeadThreadTagdata(string LeadThreadID, string WebsiteID, string LeadThreadTagTypeID, string LeadThreadTagValue)
        {
            string msg = "";
            int i = con.InsertUpdateCommand(" exec glivebooks.dbo.crm_insertLeadThreadTagdata @LeadThreadID='" + LeadThreadID + "' ,@WebsiteID='" + WebsiteID + "' ,@LeadThreadTagTypeID ='" + LeadThreadTagTypeID + "' ,@LeadThreadTagValue='" + LeadThreadTagValue + "' ");
            if (i > 0)
            {
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);

        }


        public async Task<ActionResult> crm_showActivityThreadTags(string activitythreadid)
        {
            CRMActivityThreadTagType _CRMActivityThreadTagType = new CRMActivityThreadTagType();
            List<CRMActivityThreadTagTypelist> _CRMActivityThreadTagTypelist = new List<CRMActivityThreadTagTypelist>();
            DataTable dt = await con.GetRecord(" exec glivebooks.dbo.crm_showActivityThreadTags  '" + activitythreadid + "' ");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _CRMActivityThreadTagTypelist.Add(new CRMActivityThreadTagTypelist
                    {
                        AutoID = int.Parse(dt.Rows[i]["AutoID"].ToString()),
                        DataType = dt.Rows[i]["DataType"].ToString(),
                        ActivityThreadDescription = dt.Rows[i]["ActivityThreadDescription"].ToString(),
                        ActivityThreadTagTypeID = dt.Rows[i]["ActivityThreadTagTypeID"].ToString(),
                        ActivityTagValueby = dt.Rows[i]["ActivityTagValueby"].ToString(),
                        WebsiteID = int.Parse(dt.Rows[i]["WebsiteID"].ToString()),
                        ActivityThreadTagValue = dt.Rows[i]["value"].ToString(),
                        Sort_order = int.Parse(dt.Rows[i]["Sortorder"].ToString())
                    });
                }
            }

            List<crm_ActivityThreadTag_optionList> _crm_ActivityThreadTag_optionList = new List<crm_ActivityThreadTag_optionList>();
            DataTable dt1 = await con.GetRecord(" exec glivebooks.dbo.show_crm_ActivityThreadTag_optionList");
            if (dt1.Rows.Count > 0)
            {
                for (int i = 0; i < dt1.Rows.Count; i++)
                {
                    _crm_ActivityThreadTag_optionList.Add(new crm_ActivityThreadTag_optionList
                    {
                        AutoID = int.Parse(dt1.Rows[i]["AutoID"].ToString()),
                        WebsiteID = int.Parse(dt1.Rows[i]["WebsiteID"].ToString()),
                        ActivityThreadTagTypeID = dt1.Rows[i]["ActivityThreadTagTypeID"].ToString(),
                        ActivityThreadTagValue = dt1.Rows[i]["ActivityThreadTagValue"].ToString(),
                        Sort_order = int.Parse(dt1.Rows[i]["Sortorder"].ToString())
                    });
                }
            }

            _CRMActivityThreadTagType._CRMActivityThreadTagTypelist = _CRMActivityThreadTagTypelist;
            _CRMActivityThreadTagType._crm_ActivityThreadTag_optionList1 = _crm_ActivityThreadTag_optionList;
            return Json(_CRMActivityThreadTagType, JsonRequestBehavior.AllowGet);

        }

        public async Task<ActionResult> crm_ActivityThreadTag_OptionList_SiteVisit()
        {
            CRMActivityThreadTagType _CRMActivityThreadTagType = new CRMActivityThreadTagType();
            List<crm_ActivityThreadTag_optionList> _crm_ActivityThreadTag_optionList = new List<crm_ActivityThreadTag_optionList>();
            DataTable dt = await con.GetRecord("select * from glivebooks.dbo.crm_ActivityThreadTag_optionList where  ActivityThreadTagTypeID=(select ActivityThreadTagTypeID from glivebooks.dbo.CRM_ActivityThreadTags where DataType='Option List' and ActivityThreadDescription='Bill Payment By')");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _crm_ActivityThreadTag_optionList.Add(new crm_ActivityThreadTag_optionList
                    {
                        AutoID = int.Parse(dt.Rows[i]["AutoID"].ToString()),
                        WebsiteID = int.Parse(dt.Rows[i]["WebsiteID"].ToString()),
                        ActivityThreadTagTypeID = dt.Rows[i]["ActivityThreadTagTypeID"].ToString(),
                        ActivityThreadTagValue = dt.Rows[i]["ActivityThreadTagValue"].ToString(),
                        Sort_order = int.Parse(dt.Rows[i]["Sortorder"].ToString())
                    });
                }
            }
            _CRMActivityThreadTagType._crm_ActivityThreadTag_optionList1 = _crm_ActivityThreadTag_optionList;
            return Json(_CRMActivityThreadTagType, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> crm_ActivityThreadTag_optionList_Progress()
        {
            Addcrm_ActivityThreadTag_optionList_Progress _Addcrm_ActivityThreadTag_optionList_Progress = new Addcrm_ActivityThreadTag_optionList_Progress();
            List<crm_ActivityThreadTag_optionList_Progress> list = new List<crm_ActivityThreadTag_optionList_Progress>();
            DataTable dt = await con.GetRecord(" exec glivebooks.dbo.crm_ActivityThreadTag_optionList_Progress ");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new crm_ActivityThreadTag_optionList_Progress
                    {
                        AutoID = int.Parse(dt.Rows[i]["AutoID"].ToString()),
                        WebsiteID = int.Parse(dt.Rows[i]["WebsiteID"].ToString()),
                        ActivityThreadTagTypeID = dt.Rows[i]["ActivityThreadTagTypeID"].ToString(),
                        ActivityThreadTagValue = dt.Rows[i]["ActivityThreadTagValue"].ToString(),
                        Sort_order = int.Parse(dt.Rows[i]["Sortorder"].ToString())
                    });
                }
            }
            _Addcrm_ActivityThreadTag_optionList_Progress._crm_ActivityThreadTag_optionList_Progress = list;
            return Json(_Addcrm_ActivityThreadTag_optionList_Progress, JsonRequestBehavior.AllowGet);

        }

        public async Task<ActionResult> crm_insertActivityThreadData(string LeadThreadID, string WebsiteID, string ActivityThreadID, string ActivityThreadTagTypeID, string ActivityThreadTagValue)
        {
            string msg = "";
            int i = con.InsertUpdateCommand(" exec glivebooks.dbo.crm_insertActivityThreadData @LeadThreadID='" + LeadThreadID + "' ,@WebsiteID='" + WebsiteID + "',@ActivityThreadID='" + ActivityThreadID + "' ,@ActivityThreadTagTypeID ='" + ActivityThreadTagTypeID + "' ,@ActivityThreadTagValue='" + ActivityThreadTagValue + "' ");
            if (i > 0)
            {
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);

        }

        public async Task<ActionResult> crm_updateAppTokenkey(string Applicantid, string AppTokenkey)
        {
            string msg = "";
            int i = con.InsertUpdateCommand(" exec ode.dbo.InsertUpdateContactAlertKey @ContactID='" + Applicantid + "' ,@DeviceID='" + AppTokenkey + "',@WebsiteID='3'");
            if (i > 0)
            {
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);

        }
        public async Task<ActionResult> crm_updatechatTokenkey(string Applicantid, string AppTokenkey)
        {
            string msg = "";
            int i = con.InsertUpdateCommand(" exec glivebooks.dbo.crm_updatechatTokenkey @applicant_id='" + Applicantid + "' ,@AppTokenkey='" + AppTokenkey + "'");
            if (i > 0)
            {
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);

        }

        ///////*********check version for android apps******************************************************************////////

        public async Task<ActionResult> ShowVersion_Detail(int version_id, string project_name)
        {
            ShowVersionCheck _ShowVersionCheck = new ShowVersionCheck();
            List<Version_Check> versionlist = new List<Version_Check>();
            DataTable dt = await con.GetRecord(" exec show_Versions @version_id='" + version_id + "',@project_name='" + project_name + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    versionlist.Add(new Version_Check
                    {
                        version_id = int.Parse(dt.Rows[i]["version_id"].ToString()),
                        version_name = dt.Rows[i]["version_name"].ToString(),
                        project_name = dt.Rows[i]["project_name"].ToString(),
                        Creation_Date = dt.Rows[i]["Date_of_Creation"].ToString()
                    });
                }
            }
            _ShowVersionCheck._Version_Check = versionlist;
            return Json(_ShowVersionCheck, JsonRequestBehavior.AllowGet);
        }


        public async Task<ActionResult> Inser_UserDetails(string user_name, string user_mob, string user_email, string user_gender, string type)
        {
            string msg = "";
            int i = con.InsertUpdateCommand(" exec oxyzen_homes.dbo.insertuserdetails @user_name='" + user_name + "' ,@user_mob='" + user_mob + "',@user_email='" + user_email + "' ,@user_gender='" + user_gender + "',@type='" + type + "'");
            if (i > 0)
            {
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);

        }


        //////////////////////////**************************************///////////////////////////////////////////////////////////


        public async Task<ActionResult> Crm_CloseLeadActivity(string LeadThreadID, string ActivityThreadID, string outcome)
        {
            AddCloseLeadActivity _AddCloseLeadActivity = new AddCloseLeadActivity();
            List<CloseLeadActivity> list = new List<CloseLeadActivity>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.crm_closeleadActivity @LeadThreadID='" + LeadThreadID + "',@ActivityThreadID='" + ActivityThreadID + "',@outcome='" + outcome + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new CloseLeadActivity
                    {
                        ActivityStatusID = dt.Rows[i]["ActivityStatusID"].ToString()
                    });

                }
            }
            _AddCloseLeadActivity._CloseLeadActivity = list;
            return Json(_AddCloseLeadActivity, JsonRequestBehavior.AllowGet);
        }


        public async Task<ActionResult> Crm_ShowWorkFlowSetUp()
        {
            AddShowWorkflowSetup _AddShowWorkflowSetup = new AddShowWorkflowSetup();
            List<ShowWorkflowSetup> list = new List<ShowWorkflowSetup>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.show_crm_WorkflowSet_up");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new ShowWorkflowSetup
                    {
                        WebsiteID = int.Parse(dt.Rows[i]["WebsiteID"].ToString()),
                        WorkflowID = int.Parse(dt.Rows[i]["WorkflowID"].ToString()),
                        Workflow_Description = dt.Rows[i]["Workflow_Description"].ToString()
                    });

                }
            }
            _AddShowWorkflowSetup._ShowWorkflowSetup = list;
            return Json(_AddShowWorkflowSetup, JsonRequestBehavior.AllowGet);
        }


        public async Task<ActionResult> Crm_updateSheduleStatus(string LeadThreadID, string WebsiteID, string ActivityThreadID, string ActivityThreadScheduling_StatusID, string Confirmation_Report, string AssociateID)
        {

            string msg = "";

            int i = con.InsertUpdateCommand(" exec glivebooks.dbo.update_C_status @LeadThreadID='" + LeadThreadID + "',@WebsiteID='" + WebsiteID + "',@ActivityThreadID='" + ActivityThreadID + "',@ActivityThreadScheduling_StatusID='" + ActivityThreadScheduling_StatusID + "',@Confirmation_Report='" + Confirmation_Report + "',@AssociateID='" + AssociateID + "'");
            if (i > 0)
            {
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> crm_lead_thread_quotation_update(string LeadThreadID, string WebsiteID, string CRM_InventoryID, string QuotationRevisionNumber, string BaseRate, int UpdateStatus, string type, string LandPrice)
        {
            string msg = "";
            if(LandPrice=="")
            {
                LandPrice = "0.00";
            }
            string salesprice = "";
            if (type == "Sales")
            {
                DataTable dtprice = await con.GetRecord(@" declare @projectid int,@Inventory_ID int,@Project_Config_ID int,@AssociateID varchar(50),@areatypeid varchar(100);  
select top 1 @Inventory_ID=isnull(Inventory_ID,0),@Project_Config_ID=isnull(Project_Config_ID,0),@AssociateID=isnull(AssociateID,0),@projectid=isnull(( select LeadTagValue from glivebooks.dbo.crm_lead_tag lt where lt.LeadThreadID='" + LeadThreadID + @"'),'')  
 from glivebooks.dbo.crm_lead_thread_quotation q where q.LeadThreadID='" + LeadThreadID + @"' and q.WebsiteID='" + WebsiteID + @"' and q.CRM_InventoryID='" + CRM_InventoryID + @"'    
 set @areatypeid=(select Distinct AreaType_ID from glivebooks.dbo.crm_lead_thread_quotation_component q where q.LeadThreadID='" + LeadThreadID + @"' and q.WebsiteID='" + WebsiteID + @"'  and q.CRM_InventoryID='" + CRM_InventoryID + @"' and AreaType_ID!=0)   
   exec FindTotalValue @projectid,'','','','','',@Inventory_ID,@Project_Config_ID,'" + BaseRate + "',@areatypeid,@Tax_GroupID=0,@landrate=" + LandPrice + "  ");
                if (dtprice.Rows.Count > 0)
                {
                    salesprice = dtprice.Rows[0]["salesprice"].ToString();
                }
            }

            DataTable dtq = await con.GetRecord(" exec glivebooks.dbo.crm_lead_thread_quotation_update @LeadThreadID='" + LeadThreadID + "',@WebsiteID='" + WebsiteID + "',@CRM_InventoryID='" + CRM_InventoryID + "',@QuotationRevisionNumber='" + QuotationRevisionNumber + "',@BaseRate='" + salesprice + "',@UpdateStatus='" + UpdateStatus + "',@type='" + type + "',@landrate=" + LandPrice + ",@TotalAmount='"+ BaseRate + "'");
            DataTable dtpush = await con.GetRecord(" exec glivebooks.dbo.sendFeednotification @LeadThreadID='" + LeadThreadID + "',@Target_ID='" + CRM_InventoryID + "',@SystemFeedEventType_ID=4");
            if (dtpush.Rows.Count > 0)
            {
                for (int j = 0; j < dtpush.Rows.Count; j++)
                {
                    DataTable dt1 = await con.GetRecord("select DeviceID from ode.dbo.contactalertkey where websiteid='3' and ContactID='" + dtpush.Rows[j]["Associate_ID"].ToString() + "'");
                    if (dt1.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt1.Rows.Count; i++)
                        {
                            sendnotification(dt1.Rows[i]["DeviceID"].ToString(), dtpush.Rows[j]["FeedFormattedText"].ToString());
                        }
                    }
                    //sendnotification(dtpush.Rows[j]["AppTokenkey"].ToString(), dtpush.Rows[j]["FeedFormattedText"].ToString());
                }
            }
            if (dtq.Rows.Count > 0)
            {
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Crm_ActivityTypeidwithDescrip()
        {
            AddCrmType_idwithDescr _AddCrmType_idwithDescr = new AddCrmType_idwithDescr();
            List<CrmType_idwithDescr> list = new List<CrmType_idwithDescr>();
            DataTable dt = await con.GetRecord("select CRMActivityTypeID,Description from [glivebooks].dbo.crm_activity_type");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new CrmType_idwithDescr
                    {
                        CRMActivityTypeID = dt.Rows[i]["CRMActivityTypeID"].ToString(),
                        Description = dt.Rows[i]["Description"].ToString()
                    });

                }
            }
            _AddCrmType_idwithDescr._CrmType_idwithDescr = list;
            return Json(_AddCrmType_idwithDescr, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> crm_displayformDetails(string LeadThreadID, string WebsiteID)
        {
            Addcrm_displayformDetails _Addcrm_displayformDetails = new Addcrm_displayformDetails();
            List<crm_displayformDetails> list = new List<crm_displayformDetails>();
            DataTable dt = await con.GetRecord("exec [glivebooks].dbo.crm_displayformDetails @LeadThreadID='" + LeadThreadID + "',@WebsiteID='" + WebsiteID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new crm_displayformDetails
                    {
                        Associate_ID = dt.Rows[i]["Associate_ID"].ToString(),
                        CampaignID = dt.Rows[i]["CampaignID"].ToString(),
                        email = dt.Rows[i]["email"].ToString(),
                        mobile = dt.Rows[i]["mobile"].ToString(),
                        fname = dt.Rows[i]["fname"].ToString(),
                        LeadThreadID = dt.Rows[i]["LeadThreadID"].ToString(),
                        SalesChannelID = dt.Rows[i]["SalesChannelID"].ToString(),
                        MediaTypeID = dt.Rows[i]["MediaTypeID"].ToString(),
                        lname = dt.Rows[i]["lname"].ToString(),
                        MediaCategoryID = dt.Rows[i]["MediaCategoryID"].ToString(),
                        mobile_country_code = dt.Rows[i]["mobile_country_code"].ToString(),
                        project_id = dt.Rows[i]["project_id"].ToString(),
                        salutation = dt.Rows[i]["salutation"].ToString()
                    });

                }
            }
            _Addcrm_displayformDetails._crm_displayformDetails = list;
            return Json(_Addcrm_displayformDetails, JsonRequestBehavior.AllowGet);
        }
        
        public async Task<ActionResult> Crm_ShowStge_Loc_Ptype(string applicant_id)
        {
            AddShowStage_Loc_Ptype _AddShowStage_Loc_Ptype = new AddShowStage_Loc_Ptype();
            List<lead_thread_stage> list = new List<lead_thread_stage>();
            List<project_type> list1 = new List<project_type>();
            List<locality_Name> list11 = new List<locality_Name>();
            DataSet ds = con.GetRecordWithDataset("exec glivebooks.dbo.[crm_Get_FilterValueGlive] 3,'"+ applicant_id + "'");
            if (ds.Tables.Count > 0)
            {
                if (ds.Tables[1].Rows.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                    {
                        list.Add(new lead_thread_stage
                        {
                            LeadThreadStageID = ds.Tables[1].Rows[i]["ThreadStageID"].ToString(),
                            Description = ds.Tables[1].Rows[i]["Description"].ToString()
                        });

                    }
                }
                //DataTable dt11 = await con.GetRecord("select * from ode.dbo.config_locality");
                if (ds.Tables[7].Rows.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[7].Rows.Count; i++)
                    {
                        list11.Add(new locality_Name
                        {
                            locality_id = ds.Tables[7].Rows[i]["locality_id"].ToString(),
                            locality_name = ds.Tables[7].Rows[i]["locality_name"].ToString()
                        });

                    }
                }
            }
            //DataTable dt = await con.GetRecord("select * from glivebooks.dbo.crm_lead_thread_stage");
            

            
            DataTable dt1 = await con.GetRecord("select * from oxyzen_homes.dbo.Project_Types");
            if (dt1.Rows.Count > 0)
            {
                for (int i = 0; i < dt1.Rows.Count; i++)
                {
                    list1.Add(new project_type
                    {
                        Project_Typeid = dt1.Rows[i]["Project_Typeid"].ToString(),
                        Active = dt1.Rows[i]["Active"].ToString(),
                        Name = dt1.Rows[i]["Name"].ToString()
                    });

                }
            }

       
            

            _AddShowStage_Loc_Ptype._lead_thread_stage = list;
            _AddShowStage_Loc_Ptype._locality_Name = list11;
            _AddShowStage_Loc_Ptype._project_type = list1;
            return Json(_AddShowStage_Loc_Ptype, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Crm_InactiveReason()
        {
            Addcrm_inactiveReason _Addcrm_inactiveReason = new Addcrm_inactiveReason();
            List<crm_inactiveReason> list = new List<crm_inactiveReason>();
            DataTable dt = await con.GetRecord("select * from [glivebooks].dbo.crm_InactiveReason");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new crm_inactiveReason
                    {
                        InactiveReasonDescription = dt.Rows[i]["InactiveReasonDescription"].ToString(),
                        InactiveReasonID = dt.Rows[i]["InactiveReasonID"].ToString()
                    });
                }
            }
            _Addcrm_inactiveReason._crm_inactiveReason = list;
            return Json(_Addcrm_inactiveReason, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> Crm_Leadthread()
        {
            Addcrm_inactiveReason _Addcrm_inactiveReason = new Addcrm_inactiveReason();
            List<crm_inactiveReason> list = new List<crm_inactiveReason>();
            DataTable dt = await con.GetRecord("select LeadThreadStatusID,LeadThreadStatus from [glivebooks].dbo.crm_lead_thread_status");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new crm_inactiveReason
                    {
                        InactiveReasonDescription = dt.Rows[i]["LeadThreadStatus"].ToString(),
                        InactiveReasonID = dt.Rows[i]["LeadThreadStatusID"].ToString()
                    });
                }
            }
            _Addcrm_inactiveReason._crm_inactiveReason = list;
            return Json(_Addcrm_inactiveReason, JsonRequestBehavior.AllowGet);
        }


        public async Task<ActionResult> CRM_ActivityThreadTags()
        {
            Addcrm_inactiveReason _Addcrm_inactiveReason = new Addcrm_inactiveReason();
            List<crm_inactiveReason> list = new List<crm_inactiveReason>();
            DataTable dt = await con.GetRecord("select ActivityThreadTagTypeID,ActivityThreadDescription from [glivebooks].dbo.CRM_ActivityThreadTags");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new crm_inactiveReason
                    {
                        InactiveReasonDescription = dt.Rows[i]["ActivityThreadDescription"].ToString(),
                        InactiveReasonID = dt.Rows[i]["ActivityThreadTagTypeID"].ToString()
                    });
                }
            }
            _Addcrm_inactiveReason._crm_inactiveReason = list;
            return Json(_Addcrm_inactiveReason, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> crm_ActivityThreadSchedulingStatus()
        {
            Addcrm_inactiveReason _Addcrm_inactiveReason = new Addcrm_inactiveReason();
            List<crm_inactiveReason> list = new List<crm_inactiveReason>();
            DataTable dt = await con.GetRecord("select ActivityThreadScheduling_StatusID,Status_Description from [glivebooks].dbo.crm_ActivityThreadSchedulingStatus");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new crm_inactiveReason
                    {
                        InactiveReasonDescription = dt.Rows[i]["Status_Description"].ToString(),
                        InactiveReasonID = dt.Rows[i]["ActivityThreadScheduling_StatusID"].ToString()
                    });
                }
            }
            _Addcrm_inactiveReason._crm_inactiveReason = list;
            return Json(_Addcrm_inactiveReason, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> UpdateContactID(string LeadthreadId, string SyncID)
        {
            string msg = "";
            int i = con.InsertUpdateCommand(" exec glivebooks.dbo.updateLeadcontactSyncID @LeadthreadId='" + LeadthreadId + "', @SyncID='" + SyncID + "'");
            if (i > 0)
            {
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);

        }
        public async Task<ActionResult> UpdateCalenderID(string AutoId, string SyncID)
        {
            string msg = "";
            int i = con.InsertUpdateCommand(" exec glivebooks.dbo.updateActivityCalendarSyncID @AutoId='" + AutoId + "', @SyncID='" + SyncID + "'");
            if (i > 0)
            {
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);

        }
        public async Task<ActionResult> UpdategoogleCalenderID(string applicantID, string calederID)
        {
            string msg = "";
            int i = con.InsertUpdateCommand(" exec glivebooks.dbo.InsertGoogleCalenderID @applicantID='" + applicantID + "', @calederID='" + calederID + "'");
            if (i > 0)
            {
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);

        }



        public async Task<ActionResult> UpdategooglephoneBookID(string applicantID, string calederID,string ContactID, string TokenID)
        {
            string msg = "";
            int i = con.InsertUpdateCommand(" exec glivebooks.dbo.InsertGooglePhoneBookID @applicantID='" + applicantID + "', @bookID='" + calederID + "'");

            con.InsertUpdateCommand(" exec glivebooks.dbo.InsertGoogleContactBookID @applicantID='" + applicantID + "', @ContactID='" + ContactID + "',@TokenID='" + @TokenID + "'");
           


            if (i > 0)
            {
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }


            return Json(msg, JsonRequestBehavior.AllowGet);

        }
        public async Task<ActionResult> UpdategoogleContactID(string applicantID, string ContactID, string TokenID)
        {
            string msg = "";
            int i = con.InsertUpdateCommand(" exec glivebooks.dbo.InsertGoogleContactBookID @applicantID='" + applicantID + "', @ContactID='" + ContactID + "',@TokenID='" + @TokenID + "'");
            if (i > 0)
            {
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);

        }

        public async Task<ActionResult> GetgoogleContactID(string applicantID, string ContactID)
        {
            Add_crm_Show_Apptokendetails _Add_crm_Show_Apptokendetails = new Add_crm_Show_Apptokendetails();
            DataTable dt = await con.GetRecord("exec crm_show_apptokendetails @applicantid='" + applicantID + "',@contactID='" + ContactID + "'");
            List<crm_Show_Apptokendetails> list = new List<crm_Show_Apptokendetails>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new crm_Show_Apptokendetails
                    {

                        address1 = dt.Rows[i]["address1"].ToString(),
                        address2 = dt.Rows[i]["address2"].ToString(),
                        ApptokenID = dt.Rows[i]["ApptokenID"].ToString(),
                        district_name = dt.Rows[i]["district_name"].ToString(),
                        Educational_qualification = dt.Rows[i]["Educational_qualification"].ToString(),
                        dob = dt.Rows[i]["dob"].ToString(),
                        doa = dt.Rows[i]["doa"].ToString(),
                        locality_name = dt.Rows[i]["locality_name"].ToString(),
                        Self_Employed_Professional = dt.Rows[i]["Self_Employed_Professional"].ToString(),
                        work_company = dt.Rows[i]["work_company"].ToString(),
                        Work_Location = dt.Rows[i]["Work_Location"].ToString(),
                        email = dt.Rows[i]["email"].ToString(),

                    });
                }

                _Add_crm_Show_Apptokendetails._crm_Show_Apptokendetails = list;
            }
            return Json(_Add_crm_Show_Apptokendetails, JsonRequestBehavior.AllowGet);

        }




        public async Task<ActionResult> crm_update_DisplayFormDetail(string LeadThreadID, string WebsiteID, string CampaignID, string SalesChannelID, string MediaTypeID, string project_id, string Associate_ID, string salutation, string fname, string mname, string lname, string email, string mobile, string country_code, int MediaID, string Source)
        {
            string msg = "";
            int i = con.InsertUpdateCommand(" exec glivebooks.dbo.crm_update_displayformDetails @LeadThreadID='" + LeadThreadID + "', @WebsiteID='" + WebsiteID + "', @CampaignID='" + CampaignID + "', @SalesChannelID='" + SalesChannelID + "', @MediaTypeID='" + MediaTypeID + "', @project_id='" + project_id + "', @Associate_ID='" + Associate_ID + "', @salutation='" + salutation + "', @fname='" + fname + "', @mname='" + mname + "', @lname='" + lname + "', @email='" + email + "', @mobile='" + mobile + "',@country_code='" + country_code + "',@source='" + Source + "',@MediaID='" + MediaID + "'");
            if (i > 0)
            {
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Crm_ShowInactiveReason(string LeadThreadID, string WebsiteID)
        {
            Addcrm_showInactiveReason _Addcrm_showInactiveReason = new Addcrm_showInactiveReason();
            List<crm_showInactiveReason> list = new List<crm_showInactiveReason>();
            DataTable dt = await con.GetRecord(" exec glivebooks.dbo.crm_showlead_desciption @LeadThreadID='" + LeadThreadID + "',@WebsiteID='" + WebsiteID + "' ");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new crm_showInactiveReason
                    {
                        ThreadStatusID = dt.Rows[i]["ThreadStatusID"].ToString(),
                        InactiveReasonDescription = dt.Rows[i]["InactiveReasonDescription"].ToString(),
                        LeadThreadStatus = dt.Rows[i]["LeadThreadStatus"].ToString(),
                        Date = dt.Rows[i]["Date"].ToString(),
                        WhyInactive = dt.Rows[i]["WhyInactive"].ToString(),
                        InactiveReasonID = dt.Rows[i]["InactiveReasonID"].ToString()
                    });
                }
            }
            _Addcrm_showInactiveReason._crm_showInactiveReason = list;
            return Json(_Addcrm_showInactiveReason, JsonRequestBehavior.AllowGet);

        }

        [OutputCache(Duration = 100)]
        public async Task<JsonResult> Crm_ShowAssociateActivity(string AssociateID, string WebsiteID)
        {
            Crm_Add_Activity _Crm_Add_Activity = new Crm_Add_Activity();
            List<crm_lead_activity> ac = new List<crm_lead_activity>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.crm_showAssociateActivity @AssociateID='" + AssociateID + "', @WebsiteID='" + WebsiteID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ac.Add(new crm_lead_activity()
                    {
                        Autoid = int.Parse(dt.Rows[i]["Autoid"].ToString()),
                        LeadThreadID = dt.Rows[i]["LeadThreadID"].ToString(),
                        websiteid = int.Parse(dt.Rows[i]["websiteid"].ToString()),
                        ActivityThreadID = dt.Rows[i]["ActivityThreadID"].ToString(),
                        ActivitySubTypeID = dt.Rows[i]["ActivitySubTypeID"].ToString(),
                        ActivityChannelID = dt.Rows[i]["ActivityChannelID"].ToString(),
                        ActivityDescription = dt.Rows[i]["ActivityDescription"].ToString(),
                        ActivityDate = dt.Rows[i]["ActivityDate"].ToString(),
                        sub_Description = dt.Rows[i]["sub_Description"].ToString(),
                        SubTypeImage = dt.Rows[i]["SubTypeImage"].ToString(),
                        ActivityStatus_Image = dt.Rows[i]["ActivityStatus_Image"].ToString(),
                        TypeImage = dt.Rows[i]["TypeImage"].ToString(),
                        thread_data_count = int.Parse(dt.Rows[i]["thread_data_count"].ToString()),
                        thread_review_count = int.Parse(dt.Rows[i]["thread_review_count"].ToString()),
                        Channel_Description = dt.Rows[i]["Channel_Description"].ToString(),
                        ColorCode = dt.Rows[i]["ColorCode"].ToString(),
                        Status_Description = dt.Rows[i]["Status_Description"].ToString(),
                        ActivityReport = dt.Rows[i]["Status_Report"].ToString(),
                        Activity_Status = dt.Rows[i]["Activity_Status"].ToString(),
                        Confirm_sts = dt.Rows[i]["Confirm_sts"].ToString(),
                        mobile = dt.Rows[i]["mobile"].ToString()
                    });
                }
            }
            _Crm_Add_Activity._crm_lead_activity = ac;
            var jsonresult = Json(_Crm_Add_Activity, JsonRequestBehavior.AllowGet);
            jsonresult.MaxJsonLength = int.MaxValue;
            return jsonresult;
        }

        public async Task<ActionResult> Crm_ShowAssociateQuotes(string WebsiteID, string AssociateID)
        {
            Showquote _Showquote = new Showquote();
            List<bindquote> _quote = new List<bindquote>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.crm_ShowAssociates_quotes @WebsiteID ='" + WebsiteID + "',@AssociateID='" + AssociateID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _quote.Add(new bindquote
                    {
                        Inventory_ID = dt.Rows[i]["Inventory_ID"].ToString(),
                        Project_Config_Id = dt.Rows[i]["Project_Config_Id"].ToString(),
                        project_id = dt.Rows[i]["project_id"].ToString(),
                        AIV = dt.Rows[i]["AIV"].ToString(),
                        QuotationDate = dt.Rows[i]["QuotationDate"].ToString(),
                        Currency = dt.Rows[i]["Currency"].ToString(),
                        Value_Range = dt.Rows[i]["Value_Range"].ToString(),
                        Price_Caption = dt.Rows[i]["Price_Caption"].ToString(),
                        QuotationRevisionNumber = dt.Rows[i]["QuotationRevisionNumber"].ToString(),
                        CRM_InventoryID = dt.Rows[i]["CRM_InventoryID"].ToString(),
                        Generate_Unit_Name = dt.Rows[i]["Generate_Unit_Name"].ToString(),
                        Area_Caption = dt.Rows[i]["Area_Caption"].ToString(),
                        Average_Price_Caption = dt.Rows[i]["Average_Price_Caption"].ToString(),
                        StatusIcon = dt.Rows[i]["StatusIcon"].ToString()
                    });
                }
            }

            _Showquote._bindquote = _quote;
            return Json(_Showquote, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> crm_showDetailsodStatus()
        {
            AddshowDetailStus _AddshowDetailStus = new AddshowDetailStus();
            List<show_crm_activity_status> lst1 = new List<show_crm_activity_status>();
            DataTable dt = await con.GetRecord(" select ActivityStatusID,status from glivebooks.dbo.crm_activity_status ");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    lst1.Add(new show_crm_activity_status
                    {
                        ActivityStatusID = dt.Rows[i]["ActivityStatusID"].ToString(),
                        status = dt.Rows[i]["status"].ToString()
                    });
                }
            }

            List<show_crm_ActivityThreadSchedulingStatus> lst2 = new List<show_crm_ActivityThreadSchedulingStatus>();
            DataTable dt1 = await con.GetRecord(" select ActivityThreadScheduling_StatusID,Status_Description from glivebooks.dbo.crm_ActivityThreadSchedulingStatus ");
            if (dt1.Rows.Count > 0)
            {
                for (int i = 0; i < dt1.Rows.Count; i++)
                {
                    lst2.Add(new show_crm_ActivityThreadSchedulingStatus
                    {
                        ActivityThreadScheduling_StatusID = dt1.Rows[i]["ActivityThreadScheduling_StatusID"].ToString(),
                        Status_Description = dt1.Rows[i]["Status_Description"].ToString()
                    });
                }
            }

            List<show_crm_WorkflowStages> lst3 = new List<show_crm_WorkflowStages>();
            DataTable dt2 = await con.GetRecord(" select Workflow_StageID,Workflow_StageDescription from glivebooks.dbo.crm_WorkflowStages");
            if (dt2.Rows.Count > 0)
            {
                for (int i = 0; i < dt2.Rows.Count; i++)
                {
                    lst3.Add(new show_crm_WorkflowStages
                    {
                        Workflow_StageDescription = dt2.Rows[i]["Workflow_StageDescription"].ToString(),
                        Workflow_StageID = dt2.Rows[i]["Workflow_StageID"].ToString()
                    });
                }
            }

            _AddshowDetailStus._show_crm_ActivityThreadSchedulingStatus = lst2;
            _AddshowDetailStus._show_crm_activity_status = lst1;
            _AddshowDetailStus._show_crm_WorkflowStages = lst3;
            return Json(_AddshowDetailStus, JsonRequestBehavior.AllowGet);
        }

        

        [OutputCache(Duration = 100)]
        public async Task<JsonResult> crm_CountActivity(string WebsiteID, string AssociateID, string ProjectId, string activitytypeid, string activitystatusid, string activityconfirmationID, string workflowstage, string leadstatus, string fromdate, string todate, string ApplicantID, int index, string agencyid, string developerid, string reveiws, string tags, string visit)
        {
            Crm_Add_Activity _Crm_Add_Activity = new Crm_Add_Activity();
            List<crm_lead_activity> ac = new List<crm_lead_activity>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.totalactivitycount @WebsiteID='" + WebsiteID + "',@AssociateID='" + AssociateID + "',@ProjectId='" + ProjectId + "', @activitytypeid='" + activitytypeid + "',@activitystatusid='" + activitystatusid + "',@activityconfirmationID='" + activityconfirmationID + "', @workflowstage='" + workflowstage + "', @leadstatus='" + leadstatus + "',@fromdate='" + fromdate + "',@todate='" + todate + "',@ApplicantID='" + ApplicantID + "',@index='" + index + "',@agencyID='" + agencyid + "',@developerID='" + developerid + "',@reviews='" + reveiws + "',@tags='" + tags + "',@visit='" + visit + "' ");
            if (dt.Rows.Count > 0)
            {

                ac.Add(new crm_lead_activity()
                {
                    Autoid = int.Parse(dt.Rows[0]["Scheduled"].ToString()),
                    LeadThreadID = dt.Rows[0]["InProgress"].ToString(),
                    websiteid = int.Parse(dt.Rows[0]["Closed"].ToString()),
                    ActivityThreadID = dt.Rows[0]["Completed"].ToString(),
                    ActivitySubTypeID = dt.Rows[0]["Overdue"].ToString()


                });

            }
            _Crm_Add_Activity._crm_lead_activity = ac;
            var jsonresult = Json(_Crm_Add_Activity, JsonRequestBehavior.AllowGet);
            jsonresult.MaxJsonLength = int.MaxValue;
            return jsonresult;
        }



        [OutputCache(Duration = 100)]
        public async Task<JsonResult> crm_Activitycount(string WebsiteID, string AssociateID, string ProjectId, string activitytypeid, string activitystatusid, string activityconfirmationID, string workflowstage, string fromdate, string todate)
        {

            List<Activitystatus> ac = new List<Activitystatus>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.totalactivitycount @WebsiteID='" + WebsiteID + "',@AssociateID='" + AssociateID + "',@ProjectId='" + ProjectId + "', @activitytypeid='" + activitytypeid + "',@activitystatusid='" + activitystatusid + "',@activityconfirmationID='" + activityconfirmationID + "', @workflowstage='" + workflowstage + "',@fromdate='" + fromdate + "',@todate='" + todate + "' ");
            if (dt.Rows.Count > 0)
            {

                ac.Add(new Activitystatus()
                {
                    Scheduled = dt.Rows[0]["Scheduled"].ToString(),
                    InProgress = dt.Rows[0]["InProgress"].ToString(),
                    Closed = dt.Rows[0]["Closed"].ToString(),
                    Completed = dt.Rows[0]["Completed"].ToString(),
                    Overdue = dt.Rows[0]["Overdue"].ToString(),

                });

            }

            var jsonresult = Json(ac, JsonRequestBehavior.AllowGet);
            jsonresult.MaxJsonLength = int.MaxValue;
            return jsonresult;
        }


        public async Task<ActionResult> Crm_ShowActivityThreadConfirmation(string LeadThreadID, string WebsiteID, string ActivityThreadID)
        {
            AddCrm_ActivityThreadConfirmation _AddCrm_ActivityThreadConfirmation = new AddCrm_ActivityThreadConfirmation();
            List<Crm_ActivityThreadConfirmation> list = new List<Crm_ActivityThreadConfirmation>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.showcrm_ActivityThreadSchedulingConfirmation @LeadThreadID='" + LeadThreadID + "',@WebsiteID='" + WebsiteID + "',@ActivityThreadID='" + ActivityThreadID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Crm_ActivityThreadConfirmation
                    {
                        ActivityThreadID = dt.Rows[i]["ActivityThreadID"].ToString(),
                        ActivityThreadScheduling_StatusID = dt.Rows[i]["ActivityThreadScheduling_StatusID"].ToString(),
                        AssociateID = dt.Rows[i]["AssociateID"].ToString(),
                        AutoID = int.Parse(dt.Rows[i]["AutoID"].ToString()),
                        LeadThreadID = dt.Rows[i]["LeadThreadID"].ToString(),
                        Confirmation_Report = dt.Rows[i]["Confirmation_Report"].ToString(),
                        ConfirmCallDateTime = dt.Rows[i]["ConfirmCallDateTime"].ToString(),
                        SerialNumber = dt.Rows[i]["SerialNumber"].ToString(),
                        Name = dt.Rows[i]["Name"].ToString(),
                        WebsiteID = int.Parse(dt.Rows[i]["WebsiteID"].ToString())
                    });
                }
            }

            _AddCrm_ActivityThreadConfirmation._Crm_ActivityThreadConfirmation = list;
            return Json(_AddCrm_ActivityThreadConfirmation, JsonRequestBehavior.AllowGet);
        }


        public async Task<ActionResult> crm_showlatestInteraction(string GuestId)
        {
            AddInteraction _AddInteraction = new AddInteraction();
            List<show_interaction> ac = new List<show_interaction>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.[crm_show_Latestinteraction] @Guestid='" + GuestId + "' ");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ac.Add(new show_interaction()
                    {
                        full_name = dt.Rows[i]["full_name"].ToString(),
                        mobile = dt.Rows[i]["mobile"].ToString(),
                        Placement = dt.Rows[i]["Placement"].ToString(),
                        tag_label = dt.Rows[i]["tag_label"].ToString(),
                        ID = int.Parse(dt.Rows[i]["ID"].ToString()),
                        Interaction_TypeID = int.Parse(dt.Rows[i]["Interaction_TypeID"].ToString()),
                        Interaction_ID = dt.Rows[i]["Interaction_ID"].ToString(),
                        GuestID = dt.Rows[i]["GuestID"].ToString(),
                        CreateDate = dt.Rows[i]["CreateDate"].ToString(),
                        Interaction_Message = dt.Rows[i]["Interaction_Message"].ToString(),
                        Interaction_TypeDescription = dt.Rows[i]["Interaction_TypeDescription"].ToString()
                    });
                }
            }
            _AddInteraction._show_interaction = ac;
            return Json(_AddInteraction, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> crm_update_showoverviewFormDetail(string LeadThreadID, int WebsiteID, string email, string dob, string gender, string doa)
        {
            string msg = "";
            int i = con.InsertUpdateCommand(" exec glivebooks.dbo.crm_updateOverviewformDetails @LeadThreadID='" + LeadThreadID + "', @WebsiteID='" + WebsiteID + "', @email='" + email + "', @dob='" + dob + "', @gender='" + gender + "', @doa='" + doa + "'");
            if (i > 0)
            {
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> crm_update_showoverviewaddress(string LeadThreadID, int WebsiteID, string address1, string address2, int district_id, string pincode, string Longitude, string Lattitude, int? locality_id)
        {
            string msg = "";
            int i = con.InsertUpdateCommand(" exec glivebooks.dbo.[crm_updateOverviewAddress] @LeadThreadID='" + LeadThreadID + "', @WebsiteID='" + WebsiteID + "',@address1='" + address1 + "',@address2='" + address2 + "',@district_id='" + district_id + "',@pincode='" + pincode + "',@Longitude='" + Longitude + "',@Lattitude='" + Lattitude + "',@locality_id='" + locality_id + "'");
            if (i > 0)
            {
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }


        public async Task<ActionResult> Crm_ShowSales_Media(string LeadThreadID, int WebsiteID)
        {
            AddCrm_showMedia_Sales _AddCrm_showMedia_Sales = new AddCrm_showMedia_Sales();
            List<Crm_showMedia_Sales> list = new List<Crm_showMedia_Sales>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.[crm_showSales_Media] @LeadThreadID='" + LeadThreadID + "',@WebsiteID='" + WebsiteID + "' ");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Crm_showMedia_Sales()
                    {
                        MediaCategoryDescription = dt.Rows[i]["MediaCategoryDescription"].ToString(),
                        MediaTypeDescription = dt.Rows[i]["MediaTypeDescription"].ToString(),
                        SalesChannelDescription = dt.Rows[i]["SalesChannelDescription"].ToString(),
                        ContactID = dt.Rows[i]["ContactID"].ToString()
                    });
                }
            }
            _AddCrm_showMedia_Sales._Crm_showMedia_Sales = list;
            return Json(_AddCrm_showMedia_Sales, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Crm_ShowAssociates(string ActivityThreadID)
        {
            AddShow_Associates _AddShow_Associates = new AddShow_Associates();
            List<Show_Associates> list = new List<Show_Associates>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.[crm_showAssociates] @ActivityThreadID='" + ActivityThreadID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Show_Associates()
                    {
                        AssociateID = dt.Rows[i]["AssociateID"].ToString(),
                    });
                }
            }
            _AddShow_Associates._Show_Associates = list;
            return Json(_AddShow_Associates, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Crm_ShowPrice_Details(string LeadThreadID, int WebsiteID, string CRM_InventoryID, string QuotationRevisionNumber)
        {
            AddShow_PricesheetDetails _AddShow_PricesheetDetails = new AddShow_PricesheetDetails();
            List<Show_PricesheetDetails> list = new List<Show_PricesheetDetails>();
            DataSet dt = con.GetRecordWithDataset("exec glivebooks.dbo.[crm_QuotePricesheetdetails] @LeadThreadID='" + LeadThreadID + "',@WebsiteID='" + WebsiteID + "',@CRM_InventoryID='" + CRM_InventoryID + "',@QuotationRevisionNumber='" + QuotationRevisionNumber + "'");

            if (dt.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
                {
                    list.Add(new Show_PricesheetDetails()
                    {
                        rowid = int.Parse(dt.Tables[0].Rows[i]["rowid"].ToString()),
                        sortorder = int.Parse(dt.Tables[0].Rows[i]["sortorder"].ToString()),
                        chargename = dt.Tables[0].Rows[i]["chargename"].ToString(),
                        value = dt.Tables[0].Rows[i]["value"].ToString()
                    });

                }
            }
            List<Show_PricesheetDetails1> list1 = new List<Show_PricesheetDetails1>();

            if (dt.Tables[1].Rows.Count > 0)
            {
                for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
                {
                    list1.Add(new Show_PricesheetDetails1()
                    {
                        Stage_Description = dt.Tables[1].Rows[i]["Stage_Description"].ToString(),
                        cumu_peramt = dt.Tables[1].Rows[i]["cumu_peramt"].ToString()
                    });
                }
            }

            List<Show_PricesheetDetails2> list2 = new List<Show_PricesheetDetails2>();

            if (dt.Tables[2].Rows.Count > 0)
            {
                for (int i = 0; i < dt.Tables[2].Rows.Count; i++)
                {
                    list2.Add(new Show_PricesheetDetails2()
                    {
                        Terms_Condition = dt.Tables[2].Rows[i]["Terms_Condition"].ToString()
                    });
                }
            }

            _AddShow_PricesheetDetails._Show_PricesheetDetails = list;
            _AddShow_PricesheetDetails._Show_PricesheetDetails1 = list1;
            _AddShow_PricesheetDetails._Show_PricesheetDetails2 = list2;
            DataTable dt5 = await con.GetRecord("exec glivebooks.dbo.crm_showmailheaderquote @LeadThreadID='" + LeadThreadID + "',@WebsiteID='" + WebsiteID + "',@CRM_InventoryID='" + CRM_InventoryID + "'");
            if (dt5.Rows.Count > 0)
            {
                _AddShow_PricesheetDetails.Header = dt5.Rows[0][0].ToString();

            }
            DataTable dt6 = await con.GetRecord("exec glivebooks.dbo.crm_showassociate_name @LeadThreadID='" + LeadThreadID + "'");
            if (dt6.Rows.Count > 0)
            {
                _AddShow_PricesheetDetails.AssociateName = "" + dt6.Rows[0]["full_name"].ToString() + "";
            }
            DataTable dt7 = await con.GetRecord("exec glivebooks.dbo.crm_showassociate_name @LeadThreadID='" + LeadThreadID + "'");
            if (dt7.Rows.Count > 0)
            {
                _AddShow_PricesheetDetails.AssociateNumber = "" + dt7.Rows[0]["mobile"].ToString() + "";
            }
            return Json(_AddShow_PricesheetDetails, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Crm_ShowArea_Rate(int project_id, int Inventory_ID, int Project_config_ID, int areatypeid)
        {
            AddCrm_SowAreaRate _AddCrm_SowAreaRate = new AddCrm_SowAreaRate();
            List<Crm_SowAreaRate> list = new List<Crm_SowAreaRate>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.[crm_showarearate] @project_id='" + project_id + "',@Inventory_ID='" + Inventory_ID + "',@Project_config_ID='" + Project_config_ID + "',@InputAreaTypeID='" + areatypeid + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Crm_SowAreaRate()
                    {
                        price = dt.Rows[i]["price"].ToString(),
                        rate = dt.Rows[i]["rate"].ToString(),
                        areaypeid = int.Parse(dt.Rows[i]["areaypeid"].ToString()),
                        Unit = dt.Rows[i]["Unit"].ToString(),
                        Currency = dt.Rows[i]["Currency"].ToString(),
                    });
                }
            }
            _AddCrm_SowAreaRate._Crm_SowAreaRate = list;
            return Json(_AddCrm_SowAreaRate, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Crm_showtotalrate(int Inventory_ID, int Project_config_ID)
        {
            AddCrm_SowAreaRate _AddCrm_SowAreaRate = new AddCrm_SowAreaRate();
            List<Crm_SowAreaRate> list = new List<Crm_SowAreaRate>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.crm_showtotalrate @Inventory_ID='" + Inventory_ID + "',@Project_config_ID='" + Project_config_ID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Crm_SowAreaRate()
                    {
                        price = dt.Rows[i]["price"].ToString(),
                        rate = dt.Rows[i]["rate"].ToString(),
                        areaypeid = int.Parse(dt.Rows[i]["areaypeid"].ToString()),
                        Unit = dt.Rows[i]["Unit"].ToString(),
                    });
                }
            }
            _AddCrm_SowAreaRate._Crm_SowAreaRate = list;
            return Json(_AddCrm_SowAreaRate, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Show_CountryName()
        {
            AddShow_CountryNames _AddShow_CountryNames = new AddShow_CountryNames();
            List<Show_CountryNames> list = new List<Show_CountryNames>();
            DataTable dt = await con.GetRecord("select name,country_id from ode.dbo.config_country");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Show_CountryNames()
                    {
                        names = dt.Rows[i]["name"].ToString(),
                        country_id = int.Parse(dt.Rows[i]["country_id"].ToString())
                    });
                }
            }
            _AddShow_CountryNames._Show_CountryNames = list;

            return Json(_AddShow_CountryNames, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Show_StateName(string country_id)
        {
            AddShow_StateNames _AddShow_StateNames = new AddShow_StateNames();
            List<Show_StateNames> list = new List<Show_StateNames>();
            DataTable dt = await con.GetRecord("select country_id,state_name,state_id from ode.dbo.config_state where country_id='" + country_id + "' ");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Show_StateNames()
                    {
                        State_Name = dt.Rows[i]["State_Name"].ToString(),
                        country_id = int.Parse(dt.Rows[i]["country_id"].ToString()),
                        State_id = int.Parse(dt.Rows[i]["State_id"].ToString())
                    });
                }
            }
            _AddShow_StateNames._Show_StateNames = list;

            return Json(_AddShow_StateNames, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Show_DistrictName()
        {
            AddShow_DistrictNames _AddShow_DistrictNames = new AddShow_DistrictNames();
            List<Show_DistrictNames> list = new List<Show_DistrictNames>();
            DataTable dt = await con.GetRecord("select country_id,district_name,district_id,state_id from ode.dbo.district order by district_name");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Show_DistrictNames()
                    {
                        district_Name = dt.Rows[i]["district_Name"].ToString(),
                        district_id = int.Parse(dt.Rows[i]["district_id"].ToString()),
                        country_id = int.Parse(dt.Rows[i]["country_id"].ToString()),
                        State_id = int.Parse(dt.Rows[i]["State_id"].ToString())
                    });
                }
            }
            _AddShow_DistrictNames._Show_DistrictNames = list;

            return Json(_AddShow_DistrictNames, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> crm_insert_Delete_listshare(int WebsiteID , int ListNameID,string ShareToID ,string	ShareToEntityTypeID,string ShareToEntityID,string ActionName)
        {
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.crm_insert_Delete_listshare '" + WebsiteID + "','"+ListNameID+"','"+ShareToID+"','"+ShareToEntityTypeID+"','"+ShareToEntityID+"','"+ ActionName + "'");
            return Json("", JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> getAssociateAgency(string applicant_id)
        {
            AgencyCompany_Detail _AgencyDetail = new AgencyCompany_Detail();
            List<AgencyCompany_Detail> _List_AgencyDetail = new List<AgencyCompany_Detail>();
            DataTable dt =await con.GetRecord("select distinct a.AssociateFor,a.Agency_ID,cast(a.Developer_ID as varchar),(select name from ode.dbo.Business_Firms where Company_ID=(select Company_ID from Agencies where Agency_ID=a.Agency_ID)) as AgencyName from oxyzen_homes.dbo.Associates a    join oxyzen_homes.dbo.DeveloperContact_ProjectAssignment dcpa on dcpa.Reportingto_AssociateRECID = a.AssociateRECID    where a.Associate_ID = '"+applicant_id+"' ");
            if (dt.Rows.Count > 0)
            {
                for(int i = 0; i < dt.Rows.Count; i++)
                {
                    _List_AgencyDetail.Add(new AgencyCompany_Detail()
                    {
                        AgencyID=dt.Rows[i]["Agency_ID"].ToString(),
                        type_desc=dt.Rows[i]["AssociateFor"].ToString(),
                        name=dt.Rows[i]["AgencyName"].ToString(),
                    });
                }
                
            }
            _AgencyDetail._List_AgencyCompany_Detail = _List_AgencyDetail;
            return Json(_AgencyDetail, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Crm_ShowAssociateProjects(string applicant_id)
        {
            AddLeadManual _AddLeadManual = new AddLeadManual();
            List<ProjectsList> ac = new List<ProjectsList>();
            //DataTable dt = await con.GetRecord("exec GetAsscoaiteProject  @applicant_id='" + applicant_id + "'");
            // DataTable dt = await con.GetRecord("exec getchatProjectRecord  @AssociateId='" + applicant_id + "'");
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.[crm_Get_FilterValuesOxyzen] 3 ,'"+ applicant_id + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ac.Add(new ProjectsList()
                    {
                        project_id = int.Parse(dt.Rows[i]["ID"].ToString()),
                        name = dt.Rows[i]["name"].ToString(),
                        //ProjectLogo = dt.Rows[i]["ProjectLogo"].ToString(),
                        FeedCount = dt.Rows[i][0].ToString()
                    });
                }
            }
            _AddLeadManual._ProjectsList = ac;
            return Json(_AddLeadManual, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Crm_ShowAssociateProjectsTargets(string applicant_id)
        {
            AddLeadManual _AddLeadManual = new AddLeadManual();
            List<ProjectsList> ac = new List<ProjectsList>();
            //DataTable dt = await con.GetRecord("exec GetAsscoaiteProject  @applicant_id='" + applicant_id + "'");
            // DataTable dt = await con.GetRecord("exec getchatProjectRecord  @AssociateId='" + applicant_id + "'");
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.[Crm_GetListCampignTargetTags] 3 ,'" + applicant_id + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ac.Add(new ProjectsList()
                    {
                        project_id = int.Parse(dt.Rows[i]["ID"].ToString()),
                        name = dt.Rows[i]["name"].ToString(),
                        //ProjectLogo = dt.Rows[i]["ProjectLogo"].ToString(),
                        FeedCount = dt.Rows[i][0].ToString()
                    });
                }
            }
            _AddLeadManual._ProjectsList = ac;
            return Json(_AddLeadManual, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Crm_ShowAssociateProjectsfilter(string applicant_id,string agency_id,string usertype)
        {
            AddLeadManual _AddLeadManual = new AddLeadManual();
            List<ProjectsList> ac = new List<ProjectsList>();
            //DataTable dt = await con.GetRecord("exec GetAsscoaiteProject  @applicant_id='" + applicant_id + "'");
            // DataTable dt = await con.GetRecord("exec getchatProjectRecord  @AssociateId='" + applicant_id + "'");
            DataTable dt = await con.GetRecord("Exec glivebooks.[dbo].[crm_get_Associates] 3,'"+ applicant_id + "','"+ usertype + "', '','"+ agency_id+"'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ac.Add(new ProjectsList()
                    {
                        project_id = int.Parse(dt.Rows[i]["Project_id"].ToString()),
                        name = dt.Rows[i]["Name"].ToString(),
                        //ProjectLogo = dt.Rows[i]["ProjectLogo"].ToString(),
                        //FeedCount = dt.Rows[i][0].ToString()
                    });
                }
            }
            _AddLeadManual._ProjectsList = ac;
            return Json(_AddLeadManual, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Crm_SchedulePriceHtml(string LeadThreadID, int WebsiteID, string CRM_InventoryID, string QuotationRevisionNumber)
        {
            AddShow_PricesheetDetails _AddShow_PricesheetDetails = new AddShow_PricesheetDetails();
            List<Show_PricesheetDetails> list = new List<Show_PricesheetDetails>();
            DataSet dt = con.GetRecordWithDataset("exec glivebooks.dbo.[crm_QuotePricesheetdetails] @LeadThreadID='" + LeadThreadID + "',@WebsiteID='" + WebsiteID + "',@CRM_InventoryID='" + CRM_InventoryID + "',@QuotationRevisionNumber='" + QuotationRevisionNumber + "'");

            if (dt.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
                {
                    list.Add(new Show_PricesheetDetails()
                    {
                        rowid = int.Parse(dt.Tables[0].Rows[i]["rowid"].ToString()),
                        sortorder = int.Parse(dt.Tables[0].Rows[i]["sortorder"].ToString()),
                        chargename = dt.Tables[0].Rows[i]["chargename"].ToString(),
                        value = dt.Tables[0].Rows[i]["value"].ToString()
                    });
                }
            }

            _AddShow_PricesheetDetails._Show_PricesheetDetails = list;

            var type = new JavaScriptSerializer().Serialize(_AddShow_PricesheetDetails);

            return Json(new { Result = Formatter.RenderRazorViewToString(this, "_jsonpricesheet", _AddShow_PricesheetDetails), MapRecord = type }, JsonRequestBehavior.AllowGet);
        }

        public async Task<JsonResult> Crm_ShowSingleActivity(string ActivityThreadID)
        {
            Crm_Add_Activity _Crm_Add_Activity = new Crm_Add_Activity();
            List<crm_lead_activity> ac = new List<crm_lead_activity>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.[show_lead_activitybythreadID] @ActivityThreadID='" + ActivityThreadID + "' ");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ac.Add(new crm_lead_activity()
                    {
                        Autoid = int.Parse(dt.Rows[i]["Autoid"].ToString()),
                        LeadThreadID = dt.Rows[i]["LeadThreadID"].ToString(),
                        websiteid = int.Parse(dt.Rows[i]["websiteid"].ToString()),
                        ActivityThreadID = dt.Rows[i]["ActivityThreadID"].ToString(),
                        ActivitySubTypeID = dt.Rows[i]["ActivitySubTypeID"].ToString(),
                        ActivityChannelID = dt.Rows[i]["ActivityChannelID"].ToString(),
                        ActivityDescription = dt.Rows[i]["ActivityDescription"].ToString(),
                        ActivityDate = dt.Rows[i]["ActivityDate"].ToString(),
                        sub_Description = dt.Rows[i]["sub_Description"].ToString(),
                        SubTypeImage = dt.Rows[i]["SubTypeImage"].ToString(),
                        ActivityStatus_Image = dt.Rows[i]["ActivityStatus_Image"].ToString(),
                        TypeImage = dt.Rows[i]["TypeImage"].ToString(),
                        thread_data_count = int.Parse(dt.Rows[i]["thread_data_count"].ToString()),
                        thread_review_count = int.Parse(dt.Rows[i]["thread_review_count"].ToString()),
                        Channel_Description = dt.Rows[i]["Channel_Description"].ToString(),
                        ColorCode = dt.Rows[i]["ColorCode"].ToString(),
                        Status_Description = dt.Rows[i]["Status_Description"].ToString(),
                        ActivityReport = dt.Rows[i]["Status_Report"].ToString(),
                        Activity_Status = dt.Rows[i]["Activity_Status"].ToString(),
                        Confirm_sts = dt.Rows[i]["Confirm_sts"].ToString(),
                        mobile = dt.Rows[i]["mobile"].ToString()

                    });
                }
            }
            _Crm_Add_Activity._crm_lead_activity = ac;
            var jsonresult = Json(_Crm_Add_Activity, JsonRequestBehavior.AllowGet);
            jsonresult.MaxJsonLength = int.MaxValue;
            return jsonresult;
        }

        public async Task<ActionResult> crm_deleteActiviytag(string activitythreadid)
        {

            string msg = "";

            int i = con.InsertUpdateCommand(" exec glivebooks.dbo.crm_deleteActiviytag @activitythreadid='" + activitythreadid + "'");
            if (i > 0)
            {
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }


        public async Task<ActionResult> Show_AdressRegion(string district_id, string region_id)
        {
            Addshow_RegionAddress _Addshow_RegionAddress = new Addshow_RegionAddress();
            List<show_RegionAddress> list = new List<show_RegionAddress>();
            DataTable dt = await con.GetRecord("exec ode.dbo.[show_fulladdress] @district_id='" + district_id + "' ");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new show_RegionAddress()
                    {
                        full_address = dt.Rows[i]["fulladdress"].ToString()
                    });
                }
            }

            List<show_Regionname> list1 = new List<show_Regionname>();
            DataTable dt1 = await con.GetRecord("exec ode.dbo.[show_region] @district_id='" + district_id + "' ");
            if (dt1.Rows.Count > 0)
            {
                for (int i = 0; i < dt1.Rows.Count; i++)
                {
                    list1.Add(new show_Regionname()
                    {
                        region_name = dt1.Rows[i]["region_name"].ToString(),
                        region_id = dt1.Rows[i]["region_id"].ToString()
                    });
                }
            }

            List<show_localityname> list2 = new List<show_localityname>();
            DataTable dt2 = await con.GetRecord("exec ode.dbo.[showregionlocality] @district_id='" + district_id + "',@region_id='" + region_id + "' ");
            if (dt2.Rows.Count > 0)
            {
                for (int i = 0; i < dt2.Rows.Count; i++)
                {
                    list2.Add(new show_localityname()
                    {
                        locality_name = dt2.Rows[i]["locality_name"].ToString(),
                        locality_id = dt2.Rows[i]["locality_id"].ToString()
                    });
                }
            }

            _Addshow_RegionAddress._show_RegionAddress = list;
            _Addshow_RegionAddress._show_Regionname = list1;
            _Addshow_RegionAddress._show_localityname = list2;

            return Json(_Addshow_RegionAddress, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Show_SocialMedia_id(string contact_id)
        {
            AddShow_social_MediaId _AddShow_social_MediaId = new AddShow_social_MediaId();
            List<Show_social_MediaId> ac = new List<Show_social_MediaId>();
            DataTable dt = await con.GetRecord("exec ode.dbo.show_socialmedia_id  @contact_id='" + contact_id + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ac.Add(new Show_social_MediaId()
                    {
                        Contact_Social_Media_ID = dt.Rows[i]["Contact_Social_Media_ID"].ToString(),
                        Social_Media_Name = dt.Rows[i]["Social_Media_Name"].ToString()
                    });
                }
            }
            _AddShow_social_MediaId._Show_social_MediaId = ac;
            return Json(_AddShow_social_MediaId, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Insert_UpdateSocialMedia_id(string Contact_ID, int Website_ID, string Contact_Social_Media_ID, int Social_Media_Id, string Social_Media_Token)
        {
            string msg = "";
            int i = con.InsertUpdateCommand(" exec ode.dbo.update_socialmedia_id @Contact_ID='" + Contact_ID + "',@Website_ID='" + Website_ID + "',@Contact_Social_Media_ID='" + Contact_Social_Media_ID + "',@Social_Media_Id='" + Social_Media_Id + "',@Social_Media_Token='" + Social_Media_Token + "' ");
            if (i > 0)
            {
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> crm_UpdateQuote_Response(string LeadThreadID, string WebsiteID, string CRM_InventoryID, string QuotationRevisionNumber, string type1)
        {
            //Add_crm_updatequotesResponse quotesResponse = new Add_crm_updatequotesResponse();

            //exec glivebooks.dbo.crm_UpdateQuote_Response @LeadThreadID = 'LTH3008438', @WebsiteID = '3', @CRM_InventoryID = 'QCI30012', @QuotationRevisionNumber = '0', @Action = 'accept'
            MailMessage mail = new MailMessage();
            string msg = "";
            string bodymsg = "";

            var _pricesheetdata = new pricesheetdata();

            int k = con.InsertUpdateCommand(" exec glivebooks.dbo.crm_UpdateQuote_Response @LeadThreadID='" + LeadThreadID + "',@WebsiteID='" + WebsiteID + "',@CRM_InventoryID='" + CRM_InventoryID + "',@QuotationRevisionNumber='" + QuotationRevisionNumber + "',@Action='" + type1 + "' ");
            if (k > 0)
            {
                string Inventory_ID = "";
                string BaseRate = "";
                int Project_Config_Id;
                int ProjectID;
                DataTable dt6;
                dt6 = await con.GetRecord("exec glivebooks.dbo.crm_getdetails_attachment @LeadThreadID = '" + LeadThreadID + "', @WebsiteID = '" + WebsiteID + "', @CRM_InventoryID = '" + CRM_InventoryID + "', @QuotationRevisionNumber = '" + QuotationRevisionNumber + "'");
                if (dt6.Rows.Count > 0)
                {
                    Inventory_ID = dt6.Rows[0]["Inventory_ID"].ToString();
                    BaseRate = dt6.Rows[0]["BaseRate"].ToString();
                    Project_Config_Id = int.Parse(dt6.Rows[0]["Project_Config_Id"].ToString());
                    ProjectID = int.Parse(dt6.Rows[0]["ProjectID"].ToString());


                    string BasicAreaTypeID = "3";
                    DataTable dtareatype = await con.GetRecord(" select AreaType_ID from  glivebooks.dbo.crm_lead_thread_quotation_component where CRM_InventoryID ='" + CRM_InventoryID + "' and QuotationRevisionNumber ='" + QuotationRevisionNumber + "' and  BasicValue_ComponentID = 2");
                    if (dtareatype.Rows.Count > 0)
                    {
                        BasicAreaTypeID = dtareatype.Rows[0]["AreaType_ID"].ToString();
                    }


                    //  DataSet dt = con.GetRecordWithDataset(" exec bindpricesheetConfiguration @ProjectID=" + ProjectID + ",@Building_Id='" + Building_Id + "',@Wing_ID='" + Wing_ID + "',@Floor_LayoutID='" + Floor_LayoutID + "', @UnitID='" + UnitID + "',@FloorID='" + FloorID + "' ,@InventoryID='" + InventoryID + "', @Project_Config_Id='" + Project_Config_Id + "', @SalesPrice=" + SalesPrice + ",@BasicAreaTypeID='" + BasicAreaTypeID + "'");


                    DataSet dt = con.GetRecordWithDataset(" exec bindpricesheetConfiguration @ProjectID=" + ProjectID + ",@Building_Id='',@Wing_ID='',@Floor_LayoutID='', @UnitID='',@FloorID='' ,@InventoryID='" + Inventory_ID + "', @Project_Config_Id='" + Project_Config_Id + "', @SalesPrice=" + BaseRate + ",@BasicAreaTypeID='" + BasicAreaTypeID + "'");
                    if (dt.Tables[2].Rows.Count > 0)
                    {
                        _pricesheetdata.Project_id = int.Parse(dt.Tables[2].Rows[0]["Project_id"].ToString());
                        _pricesheetdata.name = dt.Tables[2].Rows[0]["name"].ToString();
                        _pricesheetdata.Project_Config_Id = int.Parse(dt.Tables[2].Rows[0]["Project_Config_Id"].ToString());
                        _pricesheetdata.Carpet_Area = dt.Tables[2].Rows[0]["Carpet_Area"].ToString();
                        _pricesheetdata.CARPET_AREA_RERA = dt.Tables[2].Rows[0]["CARPET_AREA_RERA"].ToString();
                        _pricesheetdata.Salable_Area = dt.Tables[2].Rows[0]["Salable_Area"].ToString();
                        _pricesheetdata.bhk_details = dt.Tables[2].Rows[0]["bhk_details"].ToString();
                        _pricesheetdata.Generate_Unit_Name = dt.Tables[2].Rows[0]["Generate_Unit_Name"].ToString();
                        _pricesheetdata.Unit_Code = dt.Tables[2].Rows[0]["Unit_Code"].ToString();
                        _pricesheetdata.FloorNumber = dt.Tables[2].Rows[0]["FloorNumber"].ToString();
                        _pricesheetdata.Building_Name = dt.Tables[2].Rows[0]["Building_Name"].ToString();
                        _pricesheetdata.Wing_Name = dt.Tables[2].Rows[0]["Wing_Name"].ToString();
                        _pricesheetdata.booking_amount = dt.Tables[2].Rows[0]["booking_amount"].ToString();
                        _pricesheetdata.city_name = dt.Tables[2].Rows[0]["city_name"].ToString();
                        _pricesheetdata.region_name = dt.Tables[2].Rows[0]["region_name"].ToString();
                        _pricesheetdata.locality_name = dt.Tables[2].Rows[0]["locality_name"].ToString();
                        _pricesheetdata.unit_name = dt.Tables[2].Rows[0]["unit_name"].ToString();
                        _pricesheetdata.Project_Terms_And_Condition = dt.Tables[2].Rows[0]["Project_Terms_And_Condition"].ToString();
                        _pricesheetdata.currentdate = dt.Tables[2].Rows[0]["currentdate"].ToString();
                        _pricesheetdata.booking_currency = dt.Tables[2].Rows[0]["booking_currency"].ToString().Replace("`", "<i class='fa fa-inr' aria-hidden='true' style='font-size:15px;'></i>");
                        _pricesheetdata.project_logo = dt.Tables[2].Rows[0]["project_logo"].ToString().Replace(@"\", @"/");
                        _pricesheetdata.developer_logo = dt.Tables[2].Rows[0]["developer_logo"].ToString().Replace(@"\", @"/");
                        _pricesheetdata.PLCvalue = dt.Tables[2].Rows[0]["PLCvalue"].ToString();
                        if (string.IsNullOrEmpty(dt.Tables[2].Rows[0]["plc_currency"].ToString()))
                        {
                            _pricesheetdata.plc_currency = "<i class='fa fa-inr' aria-hidden='true' style='font-size:14px;'></i>";
                        }
                        else
                        {
                            _pricesheetdata.plc_currency = dt.Tables[2].Rows[0]["plc_currency"].ToString().Replace("`", "<i class='fa fa-inr' aria-hidden='true' style='font-size:14px;'></i>");
                        }
                        if (string.IsNullOrEmpty(dt.Tables[2].Rows[0]["plc_areaunit"].ToString()))
                        {
                            _pricesheetdata.plc_currency = "";
                        }
                        else
                        {
                            _pricesheetdata.plc_areaunit = dt.Tables[2].Rows[0]["plc_areaunit"].ToString();
                        }
                        _pricesheetdata.plc_areaunit = dt.Tables[2].Rows[0]["plc_areaunit"].ToString();
                        _pricesheetdata.building_id = int.Parse(dt.Tables[2].Rows[0]["Building_Id"].ToString());
                        _pricesheetdata.Inventory_ID = int.Parse(dt.Tables[2].Rows[0]["Inventory_ID"].ToString());
                        //_pricesheetdata.rera_carpet_rate = dt.Tables[2].Rows[0]["rera_carpet_rate"].ToString();
                        _pricesheetdata.ExtenSION_Area_RERA = dt.Tables[2].Rows[0]["ExtenSION_Area_RERA"].ToString();
                        _pricesheetdata.UsableArea = dt.Tables[2].Rows[0]["UsableArea"].ToString();

                    }
                    if (dt.Tables[0].Rows.Count > 0)
                    {
                        List<pricesheet> list = new List<pricesheet>();

                        //list.Add(new pricesheet()
                        //{
                        //    SalesPrice = decimal.Parse(dt.Tables[2].Rows[0]["SalePrice"].ToString()),
                        //    landrate = dt.Tables[2].Rows[0]["landrate"].ToString(),
                        //    final_value = dt.Tables[4].Rows[0]["FinalTotal"].ToString(),
                        //});

                        for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
                        {
                            list.Add(new pricesheet()
                            {
                                //ProjectPrice_SheetDetailsid = int.Parse(dt.Tables[0].Rows[i]["ProjectPrice_SheetDetailsid"].ToString()),
                                VersionNo = dt.Tables[0].Rows[i]["VersionNo"].ToString(),
                                Charge_type = dt.Tables[0].Rows[i]["BasicValueComponent"].ToString(),
                                Charges_ID = int.Parse(dt.Tables[0].Rows[i]["ChargeType_ID"].ToString()),
                                chargename = dt.Tables[0].Rows[i]["ChargeDescription"].ToString(),
                                //Tax_TypeID = int.Parse(dt.Tables[0].Rows[i]["Tax_TypeID"].ToString()),
                                //Tax_Name = dt.Tables[0].Rows[i]["Tax_Name"].ToString(),
                                //PLCType_ID = int.Parse(dt.Tables[0].Rows[i]["PLCType_ID"].ToString()),
                                CalculationType_ID = int.Parse(dt.Tables[0].Rows[i]["CalculationType_ID"].ToString()),
                                Calculation = dt.Tables[0].Rows[i]["CalculationTypeDescription"].ToString(),
                                AreaType_ID = int.Parse(dt.Tables[0].Rows[i]["CalculationAreaType_ID"].ToString()),
                                Area_Description = dt.Tables[0].Rows[i]["CalculationAreaTypeDescription"].ToString(),
                                //Value = decimal.Parse(dt.Tables[0].Rows[i]["Value"].ToString()),
                                //IncludeinAgreementValue = dt.Tables[0].Rows[i]["IncludeInAgreement"].ToString(),
                                //GST = dt.Tables[0].Rows[i]["GST"].ToString(),
                                //Surcharge1 = decimal.Parse(dt.Tables[0].Rows[i]["Surcharge1"].ToString()),
                                //Surcharge2 = decimal.Parse(dt.Tables[0].Rows[i]["Surcharge2"].ToString()),
                                //Total_GST = decimal.Parse(dt.Tables[0].Rows[i]["Total_GST"].ToString()),
                                Total_Value = String.Format(CInfo, "{0:C}", decimal.Parse(dt.Tables[0].Rows[i]["Amount"].ToString(), CultureInfo.InvariantCulture)),
                                //IncludeinCommissionPayment = dt.Tables[0].Rows[i]["IncludeInCommission"].ToString(),
                                Rate = String.Format(CInfo, "{0:C}", decimal.Parse(dt.Tables[0].Rows[i]["Rate"].ToString(), CultureInfo.InvariantCulture)),
                                paymentStage_Description = dt.Tables[0].Rows[i]["PaymentStageDescription"].ToString(),
                                SalesPrice = decimal.Parse(dt.Tables[2].Rows[0]["SalePrice"].ToString()),
                                SalesPrice_areaunit = dt.Tables[0].Rows[i]["Area_Unit_Description"].ToString(),
                                SalesPrice_currency = dt.Tables[0].Rows[i]["Currency"].ToString(),
                                priceCurrency = dt.Tables[0].Rows[i]["Currency"].ToString(),
                                Area_Unit_name = dt.Tables[0].Rows[i]["Area_Unit_Description"].ToString(),
                                area = dt.Tables[0].Rows[i]["Area"].ToString(),
                                final_value = dt.Tables[4].Rows[0]["FinalTotal"].ToString(),
                                final_valueformated = dt.Tables[4].Rows[0]["FinalTotalFormated"].ToString(),
                                salespriceareatypeid = int.Parse(dt.Tables[2].Rows[0]["BasicAreaTypeID"].ToString()),
                                Tax_GroupID = int.Parse(dt.Tables[0].Rows[i]["BasicValueComponentID"].ToString()),
                                landrate = dt.Tables[2].Rows[0]["landrate"].ToString(),
                                PriceComponent = dt.Tables[0].Rows[i]["PriceComponent"].ToString(),
                                PriceComponentID = int.Parse(dt.Tables[0].Rows[i]["PriceComponentID"].ToString()),
                                PCShortCode = dt.Tables[0].Rows[i]["PCShortCode"].ToString(),
                                FormatedAmount = dt.Tables[0].Rows[i]["Formatted_Amount"].ToString(),
                            });
                        }
                        _pricesheetdata._pricesheet = list;
                    }
                    List<PriceComponentList> pclist = new List<PriceComponentList>();
                    if (dt.Tables[3].Rows.Count > 0)
                    {
                        for (int i = 0; i < dt.Tables[3].Rows.Count; i++)
                        {
                            pclist.Add(new PriceComponentList()
                            {
                                PriceComponentID = int.Parse(dt.Tables[3].Rows[i]["PriceComponentID"].ToString()),
                                PriceComponent = dt.Tables[3].Rows[i]["PriceComponent"].ToString(),
                                PCShortCode = dt.Tables[3].Rows[i]["PCShortCode"].ToString(),
                                SubTotal = dt.Tables[3].Rows[i]["SubTotal"].ToString(),
                            });
                        }

                    }
                    _pricesheetdata._PriceComponentList = pclist;

                    if (dt.Tables[1].Rows.Count > 0)
                    {
                        List<pricepaymentschedule> listpaymentschedule = new List<pricepaymentschedule>();

                        for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
                        {
                            listpaymentschedule.Add(new pricepaymentschedule()
                            {
                                stageno = int.Parse(dt.Tables[1].Rows[i]["stageno"].ToString()),
                                Stage_Description = dt.Tables[1].Rows[i]["Stage_Description"].ToString(),
                                Payment_Stage = dt.Tables[1].Rows[i]["Payment_Stage"].ToString(),
                                Percentage = decimal.Parse(dt.Tables[1].Rows[i]["Percentage"].ToString()),
                                Cumulative_Percentage = decimal.Parse(dt.Tables[1].Rows[i]["Cumulative_Percentage"].ToString()),
                                Amount = decimal.Parse(dt.Tables[1].Rows[i]["Amount"].ToString()),
                                per_amount = dt.Tables[1].Rows[i]["per_amount"].ToString(),
                                cumu_peramt = dt.Tables[1].Rows[i]["cumu_peramt"].ToString(),
                                Currency = dt.Tables[1].Rows[i]["Currency"].ToString()
                            });
                        }
                        _pricesheetdata._pricepaymentschedule = listpaymentschedule;
                    }

                    var type = new JavaScriptSerializer().Serialize(_pricesheetdata);

                    // return Json(new { Result = Formatter.RenderRazorViewToString(this, "_jsonpricesheet", _pricesheetdata), MapRecord = type },JsonRequestBehavior.AllowGet);

                    var Result = Formatter.RenderRazorViewToString(this, "_pricesheetapp", _pricesheetdata);
                    StringBuilder sb = new StringBuilder();
                    sb.Append(@"<html><head><title></title><meta charset='utf-8' /></head><body>");
                    sb.Append(Result);
                    sb.Append(@"</body></html>");
                    //SelectPdf.HtmlToPdf converter = new SelectPdf.HtmlToPdf();
                    // SelectPdf.PdfDocument doc = converter.ConvertHtmlString(sb.ToString());

                    // create memory stream to save PDF
                    MemoryStream pdfStream = new MemoryStream();
                    string s = "~/PriceSheet/" + "Q." + CRM_InventoryID + "." + QuotationRevisionNumber + ".pdf";
                    string attchsubject = "Q." + CRM_InventoryID + "." + QuotationRevisionNumber + ".pdf";
                    // save pdf document into a MemoryStream
                    //doc.Save(pdfStream);
                    System.IO.File.WriteAllBytes(Server.MapPath(s), pdfStream.ToArray());


                    string subject = "";
                    DataTable dt2;
                    dt2 = await con.GetRecord("exec glivebooks.dbo.[crm_app_fetchquote_details] @LeadThreadID='" + LeadThreadID + "',@WebsiteID='" + WebsiteID + "'");
                    DataTable dt1;

                    pdfStream.Position = 0;

                    DataTable dt5 = await con.GetRecord(" exec glivebooks.dbo.Crm_showMailHeaderquote @LeadThreadID='" + LeadThreadID + "',@WebsiteID='" + WebsiteID + "',@CRM_InventoryID='" + CRM_InventoryID + "'");
                    if (dt5.Rows.Count > 0)
                    {
                        subject = dt5.Rows[0]["Name"].ToString();
                    }

                    if (dt2.Rows.Count > 0)
                    {
                        var mailto = dt2.Rows[0]["Leademail"].ToString();
                        var ccasso = dt2.Rows[0]["Associateemail"].ToString();
                        if (type1 == "accept" || type1 == "Accept")
                        {
                            DataTable dtbookqut = await con.GetRecord("exec glivebooks.dbo.Re_CreateBookingAcceptQuote='" + LeadThreadID + "','" + WebsiteID + "','" + CRM_InventoryID + "','" + QuotationRevisionNumber + "'");

                            bodymsg = @"<body>
                          <table width = '600px' border = '0' cellspacing = '0' cellpadding = '0'><tr><td>
                          <h5 style = 'margin: 5px 10px 0px 10px;font-size: 14px;color: #000;line-height: 18px;font-family: Helvetica, Arial, sans-serif; font-weight: normal;'> Dear " + dt2.Rows[0]["Leadname"].ToString() + @",</h5>
                          <h5 style = 'margin: 2px 10px 10px 10px; font-size: 14px;color: #000;line-height: 18px;font-family: Helvetica, Arial, sans-serif; font-weight: normal;'> Thanks for your response.</h5>
                          </td>
                          </tr>
                          <tr>
                          <td>
                          <p style = 'margin:10px; line-height:20px; font-family:Helvetica, Arial, sans-serif; font-size:14px; color:#333'> We appreciate your accepting the quotation we had send earlier.Once again attached for confirmation here.</p>
                          <p style = 'margin:10px; line-height:20px; font-family:Helvetica, Arial, sans-serif; font-size:14px; color:#333'> We will contact you soon for further formalities.</p>
                          </td>
                          </tr>
                          <tr>
                          <td>
                          <p style = 'margin:28px 10px 10px 10px; line-height:20px; font-family:Helvetica, Arial, sans-serif; font-size:14px; color:#333'> Regards,<br/> " + dt2.Rows[0]["Associatename"].ToString() + @" <br/> " + dt2.Rows[0]["AssociateNumber"].ToString() + @" </p>
                          </td>
                          </tr>
                          </table>
                          <br/><br/></body>";

                            dt1 = await con.GetRecord("exec oxyzen_homes.dbo.[Crm_GetManager] @LeadThreadID='" + LeadThreadID + "',@WebsiteID='" + WebsiteID + "'");
                            if (dt1.Rows.Count > 0)
                            {
                                for (int j = 0; j < dt1.Rows.Count; j++)
                                {
                                    mail.CC.Add(dt1.Rows[j]["email"].ToString());
                                }
                            }

                        }
                        else if (type1 == "Reject" || type1 == "reject")
                        {
                            bodymsg = @"<body>
                        <table width = '600px' border = '0' cellspacing = '0' cellpadding = '0'><t><td><h5 style = 'margin: 5px 10px 0px 10px;font-size: 14px;color: #000;line-height: 18px;font-family: Helvetica, Arial, sans-serif; font-weight: normal;'> Dear " + dt2.Rows[0]["Leadname"].ToString() + @",</h5>
                        <h5 style = 'margin: 2px 10px 10px 10px; font-size: 14px;color: #000;line-height: 18px;font-family: Helvetica, Arial, sans-serif; font-weight: normal;'> Thanks for your response.</h5>
                        </td></tr><tr><td>
                        <p style = 'margin:10px; line-height:20px; font-family:Helvetica, Arial, sans-serif; font-size:14px; color:#333'> As you have not accepted the quotation sent by us and attached here once again, we will see what better can be done.We will get back to you shortly.</p></td></tr><tr><td>
                        <p style = 'margin:28px 10px 10px 10px; line-height:20px; font-family:Helvetica, Arial, sans-serif; font-size:14px; color:#333'> Regards,<br/> " + dt2.Rows[0]["Associatename"].ToString() + @" <br/> " + dt2.Rows[0]["AssociateNumber"].ToString() + @" </p></td></tr>
                        </table></body> ";
                        }

                        try
                        {
                            mail.From = new MailAddress("support@oxyzen.net");
                            mail.To.Add("easyloandeals@gmail.com");
                            mail.To.Add(mailto);
                            mail.CC.Add(ccasso);
                            mail.Subject = subject;
                            mail.Body = bodymsg;
                            mail.Attachments.Add(new Attachment(pdfStream, attchsubject));
                            mail.IsBodyHtml = true;
                            mail.Priority = MailPriority.High;
                            SmtpClient smtp = new SmtpClient();
                            smtp.Host = "172.31.7.167"; //Host name
                            smtp.Port = 2525;
                            smtp.Credentials = new System.Net.NetworkCredential
                             ("contact@easyloandeals.com", "server123!@#");
                            smtp.Send(mail);
                        }
                        catch (Exception)
                        {
                            throw;
                        }

                    }
                    msg = "Success";
                }
                else
                {
                    msg = "Error";
                }
            }

            //  return Json(msg, JsonRequestBehavior.AllowGet);
            return View("crm_UpdateQuote_Response");
        }



        public async Task<ActionResult> showAllInteraction(string guestid, string WebsiteID, string from_date, string to_date, string project_name, string placement, string interaction, string city_id)
        {
            AddInteraction _AddInteraction = new AddInteraction();
            List<show_interaction> ac = new List<show_interaction>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.[show_allinteraction] @guestid='" + guestid + "',@WebsiteID='" + WebsiteID + "',@from_date='" + from_date + "',@to_date='" + to_date + "',@project_name='" + project_name + "',@placement='" + placement + "',@interaction='" + interaction + "',@city_id='" + city_id + "' ");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ac.Add(new show_interaction()
                    {
                        full_name = dt.Rows[i]["full_name"].ToString(),
                        mobile = dt.Rows[i]["mobile"].ToString(),
                        Placement = dt.Rows[i]["Placement"].ToString(),
                        tag_label = dt.Rows[i]["tag_label"].ToString(),
                        ID = int.Parse(dt.Rows[i]["ID"].ToString()),
                        Interaction_TypeID = int.Parse(dt.Rows[i]["Interaction_TypeID"].ToString()),
                        Interaction_ID = dt.Rows[i]["Interaction_ID"].ToString(),
                        GuestID = dt.Rows[i]["GuestID"].ToString(),
                        CreateDate = dt.Rows[i]["CreateDate"].ToString(),
                        Interaction_Message = dt.Rows[i]["Interaction_Message"].ToString(),
                        leadstatusicon = dt.Rows[i]["leadstatusicon"].ToString(),
                        Interaction_TypeDescription = dt.Rows[i]["Interaction_TypeDescription"].ToString()
                    });
                }
            }
            _AddInteraction._show_interaction = ac;
            return Json(_AddInteraction, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> crm_Dealstatus()
        {
            Adddeal_status _Adddeal_status = new Adddeal_status();
            List<crm_dealstatus> list = new List<crm_dealstatus>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.crm_showdealstatus");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new crm_dealstatus()
                    {
                        Deal_Status = dt.Rows[i]["Deal_Status"].ToString(),
                        StatusIcon = dt.Rows[i]["StatusIcon"].ToString(),
                        Deal_StatusID = int.Parse(dt.Rows[i]["Deal_StatusID"].ToString())
                    });
                }
            }
            _Adddeal_status._crm_dealstatus = list;
            return Json(_Adddeal_status, JsonRequestBehavior.AllowGet);
        }


        public async Task<ActionResult> crm_UpdateLeadProfile(string applicantid, string firstname, string mname, string lastname, string gender, string dob, string email, string mobile, string preferredlanguage, string preferredcurrency, string address1, string address2, string timezone, string country_name, string state_name, string pincode, string DiscribeYourself, string country_code, string locality_id, string district_id)
        {

            string msg = "";

            int i = con.InsertUpdateCommand(" exec appUpdate_leadProfileContactInformation @applicantid='" + applicantid + "',@firstname='" + firstname + "',@mname='" + mname + "',@lastname='" + lastname + "',@gender='" + gender + "',@dob='" + dob + "',@email='" + email + "',@mobile='" + mobile + "',@preferredlanguage='" + preferredlanguage + "',@preferredcurrency='" + preferredcurrency + "',@address1='" + address1 + "',@address2='" + address2 + "',@timezone='" + timezone + "',@country_name='" + country_name + "',@state_name='" + state_name + "',@pincode='" + pincode + "',@DiscribeYourself='" + DiscribeYourself + "',@country_code='" + country_code + "',@locality_id='" + locality_id + "',@district_id='" + district_id + "'");
            if (i > 0)
            {
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Crm_showcalenderevent(string AssociateID)
        {
            Addshowcalenderevent _Addshowcalenderevent = new Addshowcalenderevent();
            List<showcalenderevent> list = new List<showcalenderevent>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.crm_showcalenderevent @AssociateID='" + AssociateID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new showcalenderevent()
                    {
                        ActivityThreadID = dt.Rows[i]["ActivityThreadID"].ToString(),
                        CalenderEventid = dt.Rows[i]["CalenderEventid"].ToString(),
                        CalenderSyncID = dt.Rows[i]["CalenderSyncID"].ToString()
                    });
                }
            }
            _Addshowcalenderevent._showcalenderevent = list;
            return Json(_Addshowcalenderevent, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> crm_updateactivity_status(string EventID, string Type)
        {
            string msg = "";
            int i = con.InsertUpdateCommand(" exec glivebooks.dbo.crm_update_activitystatus @EventID='" + EventID + "',@Type='" + Type + "'");
            if (i > 0)
            {
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Crm_Showinteraction_types()
        {
            Addshowinteractiontype _Addshowinteractiontype = new Addshowinteractiontype();
            List<showinteractiontype> list = new List<showinteractiontype>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.crm_showinteraction_type");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new showinteractiontype()
                    {
                        Interaction_TypeDescription = dt.Rows[i]["Interaction_TypeDescription"].ToString(),
                        Interaction_TypeID = int.Parse(dt.Rows[i]["Interaction_TypeID"].ToString())
                    });
                }
            }
            _Addshowinteractiontype._showinteractiontype = list;
            return Json(_Addshowinteractiontype, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> Crm_Showplacement_types()
        {
            Addshowplacementtype _Addshowplacementtype = new Addshowplacementtype();
            List<showplacementtype> list = new List<showplacementtype>();
            DataTable dt = await con.GetRecord("exec ode.dbo.crm_show_placementtype");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new showplacementtype()
                    {
                        placement = dt.Rows[i]["placement"].ToString()
                    });
                }
            }
            _Addshowplacementtype._showplacementtype = list;
            return Json(_Addshowplacementtype, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> Leadstagetype()
        {
            AddShowStage_Loc_Ptype _AddShowStage_Loc_Ptype = new AddShowStage_Loc_Ptype();


            List<project_type> list1 = new List<project_type>();
            DataTable dt1 = await con.GetRecord("select * from oxyzen_homes.dbo.Project_Types");
            if (dt1.Rows.Count > 0)
            {
                for (int i = 0; i < dt1.Rows.Count; i++)
                {
                    list1.Add(new project_type
                    {
                        Project_Typeid = dt1.Rows[i]["Project_Typeid"].ToString(),
                        Active = dt1.Rows[i]["Active"].ToString(),
                        Name = dt1.Rows[i]["Name"].ToString()
                    });

                }
            }


            _AddShowStage_Loc_Ptype._project_type = list1;
            return Json(_AddShowStage_Loc_Ptype, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Crm_ShowAll_Language()
        {
            AddShow_All_Language _AddShow_All_Language = new AddShow_All_Language();
            List<Show_All_Language> list = new List<Show_All_Language>();
            DataTable dt = await con.GetRecord("exec ode.dbo.Show_allLanguages");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Show_All_Language()
                    {
                        Languageid = int.Parse(dt.Rows[i]["Languageid"].ToString()),
                        Description = dt.Rows[i]["Description"].ToString()
                    });
                }
            }
            _AddShow_All_Language._Show_All_Language = list;
            return Json(_AddShow_All_Language, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Crm_ShowAll_Currency()
        {
            AddShow_All_Language _AddShow_All_Language = new AddShow_All_Language();
            List<Show_All_Currency> list = new List<Show_All_Currency>();
            DataTable dt = await con.GetRecord("exec ode.dbo.Show_allCurrency");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Show_All_Currency()
                    {
                        Id = int.Parse(dt.Rows[i]["Id"].ToString()),
                        Currency = dt.Rows[i]["Currency"].ToString()
                    });
                }
            }
            _AddShow_All_Language._Show_All_Currency = list;
            return Json(_AddShow_All_Language, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Crm_ShowAllProfiledetails(string applicant_id, string agency_id, string developer_id)
        {
            Addshow_profiledetails _Addshow_profiledetails = new Addshow_profiledetails();
            List<Show_profiledetails> list = new List<Show_profiledetails>();
            DataTable dt = await con.GetRecord("exec ode.dbo.appShow_profiledata '" + applicant_id + "','" + agency_id + "','" + developer_id + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Show_profiledetails()
                    {
                        time_zone = dt.Rows[i]["time_zone"].ToString(),
                        country_id = dt.Rows[i]["country_id"].ToString(),
                        Country_name = dt.Rows[i]["Country_name"].ToString(),
                        state_id = dt.Rows[i]["state_id"].ToString(),
                        State_Name = dt.Rows[i]["State_Name"].ToString(),
                        DescribeYourself = dt.Rows[i]["DescribeYourself"].ToString(),
                        email = dt.Rows[i]["email"].ToString(),
                        dob = dt.Rows[i]["dob"].ToString(),
                        dob2 = dt.Rows[i]["dob2"].ToString(),
                        fname = dt.Rows[i]["fname"].ToString(),
                        mname = dt.Rows[i]["mname"].ToString(),
                        lname = dt.Rows[i]["lname"].ToString(),
                        gender = dt.Rows[i]["gender"].ToString(),
                        mobile = dt.Rows[i]["mobile"].ToString(),
                        pincode = dt.Rows[i]["pincode"].ToString(),
                        preferCurrency = dt.Rows[i]["preferCurrency"].ToString(),
                        PreferLanguage = dt.Rows[i]["PreferLanguage"].ToString(),
                        address1 = dt.Rows[i]["address1"].ToString(),
                        address2 = dt.Rows[i]["address2"].ToString(),
                        locality_name = dt.Rows[i]["locality_name"].ToString(),
                        district_name = dt.Rows[i]["district_name"].ToString(),
                        profile_pic = dt.Rows[i]["profile_pic"].ToString(),
                        Aadhar_card_Status = dt.Rows[i]["Aadhar_card_Status"].ToString(),
                        driving_licence_Status = dt.Rows[i]["driving_licence_Status"].ToString(),
                        Pan_card_Status = dt.Rows[i]["Pan_card_Status"].ToString(),
                        passport_Status = dt.Rows[i]["passport_Status"].ToString(),
                        Voters_Status = dt.Rows[i]["Voters_Status"].ToString(),
                        Aadhar_card_no = dt.Rows[i]["Aadhar_card_no"].ToString(),
                        driving_licence_no = dt.Rows[i]["driving_licence_no"].ToString(),
                        Pan_card_no = dt.Rows[i]["Pan_card_no"].ToString(),
                        passport_no = dt.Rows[i]["passport_no"].ToString(),
                        Voters_ID = dt.Rows[i]["Voters_ID"].ToString(),
                        company = dt.Rows[i]["Company"].ToString(),
                    });
                }
            }
            _Addshow_profiledetails._Show_profiledetails = list;
            return Json(_Addshow_profiledetails, JsonRequestBehavior.AllowGet);
        }


        [ValidateInput(false)]
        public async Task<ActionResult> crm_updateactivity_over_emailandSMS(string Associate_ID, string sender_email, string sender_email_uniqueid, string sender_datetime, string Type, string text, string content_type)
        {
            try
            {
                string msg = "";
                int i = 0;
                string syncdate = "";
                string[] date = sender_datetime.Split(',');
                if (date.Length > 1)
                {

                    string entity = date[1].ToString();
                    string[] s = entity.Split('+');
                    if (s.Length > 1)
                    {
                        syncdate = s[0];
                    }

                }



                if (Type == "Email")
                {
                    string finalmailid = "";
                    if (sender_email.Contains("<"))
                    {

                        sender_email.Replace(">", "");
                        int s = sender_email.IndexOf('<');
                        string mailid = sender_email.Substring(s);
                        finalmailid = mailid.Replace("<", "").Replace(">", "");

                    }
                    else
                    {
                        finalmailid = sender_email;
                    }


                    i = con.InsertUpdateCommand(" exec glivebooks.dbo.crm_create_activity_over_email @Associate_ID='" + Associate_ID + "',@sender_email='" + finalmailid + "',@sender_email_uniqueid='" + sender_email_uniqueid + "',@sender_datetime='" + syncdate + "',@Type='" + Type + "',@text='" + text + "',@content_type='" + @content_type + "'");
                }
                if (Type == "SMS")
                {
                    i = con.InsertUpdateCommand(" exec glivebooks.dbo.crm_create_activity_over_SMS @Associate_ID='" + Associate_ID + "',@sender_mobile='" + sender_email + "',@sender_text_id='" + sender_email_uniqueid + "',@send_datetime='" + syncdate + "',@Type='" + Type + "',@text='" + text + "',@content_type='" + @content_type + "'");
                }
                if (i > 0)
                {
                    msg = "Success";
                }
                else
                {
                    msg = "Error";
                }
                return Json(msg, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("error", JsonRequestBehavior.AllowGet);
            }
        }

        public async Task<ActionResult> Crm_ShowquotesRERA(string CRM_InventoryID, int QuotationRevisionNumber)
        {
            Add_crm_showquotesrera _Add_crm_showquotesrera = new Add_crm_showquotesrera();
            List<crm_showquotesrera> list = new List<crm_showquotesrera>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.crm_show_reradetails @CRM_InventoryID='" + CRM_InventoryID + "',@QuotationRevisionNumber='" + QuotationRevisionNumber + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new crm_showquotesrera()
                    {
                        CARPET_AREA_RERA = dt.Rows[i]["CARPET_AREA_RERA"].ToString(),
                        Area_unit = dt.Rows[i]["Area_unit"].ToString(),
                        Project_Config_Id = dt.Rows[i]["Project_Config_Id"].ToString(),
                        Usable_Area = dt.Rows[i]["Usable_Area"].ToString()

                    });
                }
            }
            _Add_crm_showquotesrera._crm_showquotesrera = list;
            return Json(_Add_crm_showquotesrera, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> show_crm_Duration(string CRMActivityTypeID)
        {
            Crm_Add_Activity _Crm_Add_Activity = new Crm_Add_Activity();
            List<Crm_Activity_Sub_Type> ast = new List<Crm_Activity_Sub_Type>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.show_crm_Duration @CRMActivityTypeID='" + CRMActivityTypeID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ast.Add(new Crm_Activity_Sub_Type()
                    {
                        SubTypeImage = dt.Rows[i]["SubTypeImage"].ToString(),
                        ActivitySubTypeID = dt.Rows[i]["ActivitySubTypeID"].ToString(),
                        Description = dt.Rows[i]["Description"].ToString(),
                        Defaultduration = int.Parse(dt.Rows[i]["DefaultDuration"].ToString())
                    });
                }
            }
            _Crm_Add_Activity._Crm_Activity_Sub_Type = ast;

            return Json(_Crm_Add_Activity, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> crmshow_crm_ActivityDetails(string ActivityThreadID)
        {
            Add_crm_Show_ActivityDetails _Add_crm_Show_ActivityDetails = new Add_crm_Show_ActivityDetails();
            List<crm_Show_ActivityDetails> ast = new List<crm_Show_ActivityDetails>();
            DataTable dt = await con.GetRecord("exec oxyzen_homes.dbo.crm_getdetails_over_activitythreadid @ActivityThreadID='" + ActivityThreadID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ast.Add(new crm_Show_ActivityDetails()
                    {
                        Activitysubtype = dt.Rows[i]["Activitysubtype"].ToString(),
                        Channel_Description = dt.Rows[i]["Channel_Description"].ToString(),
                        Project_Name = dt.Rows[i]["Project_Name"].ToString(),
                        Location = dt.Rows[i]["Location"].ToString(),
                        Lattitude = dt.Rows[i]["Lattitude"].ToString(),
                        Longitude = dt.Rows[i]["Longitude"].ToString()
                    });
                }
            }
            _Add_crm_Show_ActivityDetails._crm_Show_ActivityDetails = ast;

            return Json(_Add_crm_Show_ActivityDetails, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> crm_show_knowledgebase(string Leadthreadid)
        {
            Add_crm_show_knowledgebase _Add_crm_show_knowledgebase = new Add_crm_show_knowledgebase();
            List<crm_show_knowledgebase> ast = new List<crm_show_knowledgebase>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.crm_show_knowledgebase '" + Leadthreadid + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ast.Add(new crm_show_knowledgebase()
                    {
                        KnowledgeBaseContentDescription = dt.Rows[i]["KnowledgeBaseContentDescription"].ToString(),
                        KnowledgeBaseDescription = dt.Rows[i]["KnowledgeBaseDescription"].ToString(),
                        BannerImage = dt.Rows[i]["BannerImage"].ToString(),
                        KnowledgeBaseContentID = int.Parse(dt.Rows[i]["KnowledgeBaseContentID"].ToString()),
                        KnowledgeBaseID = int.Parse(dt.Rows[i]["KnowledgeBaseID"].ToString()),
                        ParentKnowledgeBaseContentID = int.Parse(dt.Rows[i]["ParentKnowledgeBaseContentID"].ToString()),
                        WebsiteID = int.Parse(dt.Rows[i]["WebsiteID"].ToString()),
                        Posturl = dt.Rows[i]["Posturl"].ToString(),
                    });
                }
            }
            _Add_crm_show_knowledgebase._crm_show_knowledgebase = ast;

            return Json(_Add_crm_show_knowledgebase, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> crm_show_knowledgebaseoverall(string KnowledgeBaseContentID, string ID)
        {
            Add_crm_show_knowledgebase _Add_crm_show_knowledgebase = new Add_crm_show_knowledgebase();
            List<crm_show_knowledgebase> ast = new List<crm_show_knowledgebase>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.crm_knowledgebase_record @projectID='" + KnowledgeBaseContentID + "',@parent='" + ID + "' ");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ast.Add(new crm_show_knowledgebase()
                    {
                        KnowledgeBaseContentDescription = dt.Rows[i]["KnowledgeBaseContentDescription"].ToString(),
                        KnowledgeBaseDescription = dt.Rows[i]["KnowledgeBaseDescription"].ToString(),
                        BannerImage = dt.Rows[i]["BannerImage"].ToString(),
                        KnowledgeBaseContentID = int.Parse(dt.Rows[i]["KnowledgeBaseContentID"].ToString()),
                        KnowledgeBaseID = int.Parse(dt.Rows[i]["KnowledgeBaseID"].ToString()),
                        ParentKnowledgeBaseContentID = int.Parse(dt.Rows[i]["ParentKnowledgeBaseContentID"].ToString()),
                        WebsiteID = int.Parse(dt.Rows[i]["WebsiteID"].ToString()),
                        Countrecord = int.Parse(dt.Rows[i]["countrecord"].ToString()),
                        Pos = int.Parse(dt.Rows[i]["Pos"].ToString()),
                        Filetype = dt.Rows[i]["Filetype"].ToString(),
                        DocumentDate = dt.Rows[i]["DocumentDate"].ToString(),
                    });
                }
            }
            _Add_crm_show_knowledgebase._crm_show_knowledgebase = ast;

            return Json(_Add_crm_show_knowledgebase, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> crm_show_knowledgebasedetails(int KnowledgeBaseContentID)
        {
            Add_crm_show_knowledgebase _Add_crm_show_knowledgebase = new Add_crm_show_knowledgebase();
            List<crm_show_knowledgebase> ast = new List<crm_show_knowledgebase>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.crm_show_knowledgebasedetails @KnowledgeBaseContentID='" + KnowledgeBaseContentID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ast.Add(new crm_show_knowledgebase()
                    {
                        KnowledgeBaseContentDescription = dt.Rows[i]["KnowledgeBaseContentDescription"].ToString(),
                        KnowledgeBaseDescription = dt.Rows[i]["KnowledgeBaseDescription"].ToString(),
                        BannerImage = dt.Rows[i]["BannerImage"].ToString(),
                        KnowledgeBaseContentID = int.Parse(dt.Rows[i]["KnowledgeBaseContentID"].ToString()),
                        KnowledgeBaseID = int.Parse(dt.Rows[i]["KnowledgeBaseID"].ToString()),
                        ParentKnowledgeBaseContentID = int.Parse(dt.Rows[i]["ParentKnowledgeBaseContentID"].ToString()),
                        WebsiteID = int.Parse(dt.Rows[i]["WebsiteID"].ToString())
                    });
                }
            }
            _Add_crm_show_knowledgebase._crm_show_knowledgebase = ast;

            return Json(_Add_crm_show_knowledgebase, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> crm_savecallrecord_URL(string ActivityThreadID, string url)
        {
            string msg = "";
            int i = con.InsertUpdateCommand(" exec glivebooks.dbo.crm_savecallrecord_URL @ActivityThreadID='" + ActivityThreadID + "',@url='" + url + "'");
            if (i > 0)
            {
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> crm_extractcall_URL(string url, string associateID)
        {

            try
            {
                StringBuilder sb = new StringBuilder(url);

                string Date = url.Substring(0, 22);
                string s = url.Substring(22);
                string[] data = s.Split('-');
                string type = data[0];
                string mobileno = data[1].Replace("+", "").Trim().TrimStart().TrimEnd();


                string[] syncdate = Date.Split('_');
                string datenew = syncdate[0] + " " + syncdate[1].Replace("-", ":");


                string msg = "";
                int i = con.InsertUpdateCommand(" exec glivebooks.dbo.crm_extractcall_url @url='" + url + "',@date='" + datenew + "',@type='" + type + "',@mobile='" + mobileno.Replace("+91", "") + "',@associateID='" + associateID + "'");
                if (i > 0)
                {
                    msg = "Success";
                }
                else
                {
                    msg = "Error";
                }
                return Json(msg, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("error", JsonRequestBehavior.AllowGet);
            }
        }
        public async Task<ActionResult> PLCRate_ApplicableArea()
        {
            var Model = new pricesheetdata();
            List<PLCRate_ApplicableArea> _area = new List<PLCRate_ApplicableArea>();
            DataTable dtarea = await con.GetRecord("exec bindPLCApplicableArea");
            if (dtarea.Rows.Count > 0)
            {
                for (int k = 0; k < dtarea.Rows.Count; k++)
                {
                    _area.Add(new PLCRate_ApplicableArea() { AreaType_ID = int.Parse(dtarea.Rows[k]["AreaType_ID"].ToString()), Area_Description = dtarea.Rows[k]["Area_Description"].ToString() });

                }
            }
            Model._PLCRate_ApplicableArea = _area;
            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> crm_showlead_activitydetails(string LeadThreadID, int WebsiteID, string ActivityThreadID)
        {
            var Model = new Add_crm_showlead_activitydetails();
            List<crm_showlead_activitydetails> list = new List<crm_showlead_activitydetails>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.crm_showlead_activitydetails @LeadThreadID='" + LeadThreadID + "',@WebsiteID='" + WebsiteID + "',@ActivityThreadID='" + ActivityThreadID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int k = 0; k < dt.Rows.Count; k++)
                {
                    list.Add(new crm_showlead_activitydetails()
                    {
                        Start_Date = dt.Rows[k]["Start_Date"].ToString(),
                        End_Date = dt.Rows[k]["End_Date"].ToString(),
                        Start_Time = dt.Rows[k]["Start_Time"].ToString(),
                        End_Time = dt.Rows[k]["End_Time"].ToString(),
                        Lead_address = dt.Rows[k]["Lead_address"].ToString(),
                        pincode = dt.Rows[k]["Lead_Pincode"].ToString(),
                        Project_Locality = dt.Rows[k]["project_locality"].ToString(),
                        full_name = dt.Rows[k]["full_name"].ToString(),
                        Lead_Lattitude = dt.Rows[k]["Lead_Lattitude"].ToString(),
                        lead_locality = dt.Rows[k]["lead_locality"].ToString(),
                        Lead_Longitude = dt.Rows[k]["Lead_Longitude"].ToString(),
                        Project_Lattitude = dt.Rows[k]["Project_Lattitude"].ToString(),
                        Project_Longitude = dt.Rows[k]["Project_Longitude"].ToString(),
                        Project_Name = dt.Rows[k]["Project_Name"].ToString(),
                        Site_Address = dt.Rows[k]["Site_Address"].ToString(),
                        Lead_Address1 = dt.Rows[k]["Lead_Address1"].ToString(),
                        Lead_Address2 = dt.Rows[k]["Lead_Address2"].ToString(),
                        Lead_City_name = dt.Rows[k]["Lead_City_name"].ToString(),
                        Lead_State_name = dt.Rows[k]["Lead_State_name"].ToString(),
                        Lead_Country_name = dt.Rows[k]["Lead_Country_name"].ToString()
                    });
                }
            }
            Model._crm_showlead_activitydetails = list;

            List<crm_show_Activitychannel> list1 = new List<crm_show_Activitychannel>();
            DataTable dt1 = await con.GetRecord("exec glivebooks.dbo.crm_show_channeldetails @LeadThreadID='" + LeadThreadID + "',@WebsiteID='" + WebsiteID + "',@ActivityThreadID='" + ActivityThreadID + "'");
            if (dt1.Rows.Count > 0)
            {
                for (int k = 0; k < dt1.Rows.Count; k++)
                {
                    list1.Add(new crm_show_Activitychannel()
                    {
                        ActivityChannelID = dt1.Rows[k]["ActivityChannelID"].ToString(),
                        CRMActivityTypeID = dt1.Rows[k]["CRMActivityTypeID"].ToString(),
                        Channel_Description = dt1.Rows[k]["Channel_Description"].ToString()

                    });
                }
            }
            Model._crm_showlead_activitydetails = list;
            Model._crm_show_Activitychannel = list1;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> crm_sendmailto_Leadthread(string LeadThreadID, string KnowledgeBaseContentDescription)
        {
            MailMessage mail = new MailMessage();

            string email = "";
            string name = "";
            string Associate_name = "";
            string Associate_email = "";
            string Associate_mobile = "";
            string Project_name = "";
            int ProjectID = 0;
            var bodymsg = "";
            var bodymsg1 = "";
            DataSet dt;
            dt = con.GetRecordWithDataset("exec glivebooks.dbo.crm_leadthreademailid @LeadThreadID = '" + LeadThreadID + "'");
            if (dt.Tables[0].Rows.Count > 0)
            {
                email = dt.Tables[0].Rows[0]["email"].ToString();
                name = dt.Tables[0].Rows[0]["name"].ToString();
            }
            if (dt.Tables[1].Rows.Count > 0)
            {
                Project_name = dt.Tables[1].Rows[0]["name"].ToString();
                ProjectID = int.Parse(dt.Tables[1].Rows[0]["projectID"].ToString());
            }

            DataTable dt2;
            dt2 = await con.GetRecord("exec glivebooks.dbo.crm_getassociatedetails @LeadThreadID = '" + LeadThreadID + "'");
            if (dt2.Rows.Count > 0)
            {
                Associate_name = dt2.Rows[0]["full_name"].ToString();
                Associate_mobile = dt2.Rows[0]["mobile"].ToString();
                Associate_email = dt2.Rows[0]["email"].ToString();
            }
            string msg = "";
            int l = con.InsertUpdateCommand(" exec glivebooks.dbo.saveLeadthreadposturl  @LeadThreadID = '" + LeadThreadID + "',@KnowledgeBaseContentDescription='" + KnowledgeBaseContentDescription + "'");
            if (l > 0)
            {
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }

            DataTable dt1;
            dt1 = await con.GetRecord("exec glivebooks.dbo.crm_sendmail_knowledgebase '" + KnowledgeBaseContentDescription + "'," + ProjectID + "");

            for (int i = 0; i < dt1.Rows.Count; i++)
            {
                mail.Attachments.Add(new Attachment(dt1.Rows[i][0].ToString().Replace("http://admin.oxyzen-homes.com/", "C:\\inetpub\\wwwroot\\admin.oxyzen-homes.com\\www\\")));
            }
            DataTable dt11;
            dt11 = await con.GetRecord("exec glivebooks.dbo.crm_sendmail_knowledgebasename @KnowledgeBaseContentDescription = '" + KnowledgeBaseContentDescription + "'");

            if (dt11.Rows.Count > 0)
            {
                for (int j = 0; j < dt11.Rows.Count; j++)
                {
                    bodymsg1 += @"                    
                          <ul style='margin:10px;line-height:20px;font-family:Helvetica,Arial,sans-serif;font-size:14px;color:#333'>" + dt11.Rows[j]["KnowledgeBaseContentDescription"].ToString() + @"</ul>";

                }
            }

            bodymsg = @"<body>
                          <table width = '600px' border = '0' cellspacing = '0' cellpadding = '0'><tr><td>
                          <h5 style = 'margin: 5px 10px 0px 10px;font-size: 14px;color: #000;line-height: 18px;font-family: Helvetica, Arial, sans-serif; font-weight: normal;'> Dear " + name + @",</h5>
                          <h5 style = 'margin: 2px 10px 10px 10px; font-size: 14px;color: #000;line-height: 18px;font-family: Helvetica, Arial, sans-serif; font-weight: normal;'> Please find the shared documents about the project above </h5>
                          </td>
                          </tr>
                          <tr>
                          <td>
                          " + bodymsg1 + @"
                          </td>
                          </tr>
                          <tr>
                          <td>
                          <p style = 'margin:10px; line-height:20px; font-family:Helvetica, Arial, sans-serif; font-size:14px; color:#333'> Awaiting your feedback.</p>
                          </td>
                          </tr>
                          <tr>
                          <td>
                          <p style = 'margin:28px 10px 10px 10px; line-height:20px; font-family:Helvetica, Arial, sans-serif; font-size:14px; color:#333'> Thanks and Warm Regards,<br/> " + Associate_name + @" <br/> " + Associate_mobile + @" </p>
                          </td>
                          </tr>
                          </table>
                          <br/><br/></body>";

            try
            {

                mail.From = new MailAddress("support@oxyzen.net");
                mail.To.Add(email);
                mail.CC.Add(Associate_email);
                mail.Subject = "Information on Project " + Project_name;
                mail.Body = bodymsg;
                mail.IsBodyHtml = true;
                var smtpClient = new SmtpClient();
                smtpClient.Host = "172.31.7.167"; //Host name
                smtpClient.Port = 2525;
                smtpClient.Credentials = new System.Net.NetworkCredential
                 ("contact@easyloandeals.com", "server123!@#");
                smtpClient.Send(mail);

            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }


            return Json("success", JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> crm_sendWhatsappto_Leadthread(string LeadThreadID, string KnowledgeBaseContentDescription,string Project_ID)
        {
            Add_crm_send_documentonwhatsapp Model = new Add_crm_send_documentonwhatsapp();
            List<crm_showmobile> list = new List<crm_showmobile>();
            DataSet dt;
            int ProjectID = 0;
            string mobile_no = "";

            dt = con.GetRecordWithDataset("exec glivebooks.dbo.crm_leadthreademailid @LeadThreadID = '" + LeadThreadID + "'");
            if (dt.Tables[0].Rows.Count > 0)
            {
                mobile_no = dt.Tables[0].Rows[0]["mobile_no"].ToString();
            }
            if(Project_ID==null || Project_ID=="")
            {
                if (dt.Tables[1].Rows.Count > 0)
                {
                    ProjectID = int.Parse(dt.Tables[1].Rows[0]["projectID"].ToString());
                }
            }
            else
            {
                ProjectID = int.Parse(Project_ID);
            }
            
            List<crm_show_docpath> list1 = new List<crm_show_docpath>();
            DataTable dt1;
            dt1 = await con.GetRecord("exec glivebooks.dbo.crm_sendmail_knowledgebase '" + KnowledgeBaseContentDescription + "','" + ProjectID + "'");
            if (dt1.Rows.Count > 0)
            {
                for (int i = 0; i < dt1.Rows.Count; i++)
                {
                    list1.Add(new crm_show_docpath()
                    {

                        ArticleFilePath = dt1.Rows[i][0].ToString().Replace("C://inetpub/wwwroot/admin.oxyzen-homes.com/", "")
                    });
                }
            }

            string msg = "";
            int l = con.InsertUpdateCommand(" exec glivebooks.dbo.saveLeadthreadposturl  @LeadThreadID = '" + LeadThreadID + "',@KnowledgeBaseContentDescription='" + KnowledgeBaseContentDescription + "'");
            if (l > 0)
            {
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }

            Model._crm_showmobile = list;
            Model._crm_show_docpath = list1;
            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> crm_showcompany_detail(string Associate_Id, string subtypeid, string channelid)
        {
            var Model = new AddShowCompany_detail();

            List<Show_company_detail> _area = new List<Show_company_detail>();
            DataTable dtarea = await con.GetRecord("exec glivebooks.dbo.crm_showcompany_name @Associate_Id='" + Associate_Id + "','" + subtypeid + "','" + channelid + "'");
            if (dtarea.Rows.Count > 0)
            {
                for (int k = 0; k < dtarea.Rows.Count; k++)
                {
                    _area.Add(new Show_company_detail()
                    {
                        Company_ID = int.Parse(dtarea.Rows[k]["Company_ID"].ToString()),
                        Company_Name = dtarea.Rows[k]["Company_Name"].ToString()
                    });

                }
            }
            Model._Show_company_detail = _area;
            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> InsertsalesBooking(int ProjectId,
            string BuyerId, int inventoryid, string generateunitno, string configid, string flatnumber,
            string Building, string wing, string floorno, string unitno, string entrydirection, string directiontext,
            string viewtext, string leadthreadid, string associateid, string quotationnumber, string SourceText, int Mediaid)
        {
            string msg = "Success";

            DataTable dtarea = await con.GetRecord("exec glivebooks.dbo.Re_insertsalesbooking '" + ProjectId + "','" + BuyerId + "'," +
            "'" + inventoryid + "','" + generateunitno + "','" + configid + "','" + flatnumber + "','" + Building + "','" + wing + "','" + floorno + "','" + unitno + "','" + entrydirection + "','" + directiontext + "'," +
            "'" + viewtext + "',null,'Booked',null,null,null,null,null,null,'" + associateid + "','" + quotationnumber + "','" + SourceText + "','" + Mediaid + "'");

            if (dtarea.Rows.Count > 0)
            {
                for (int i = 0; i < dtarea.Rows.Count; i++)
                {
                    string message = "Booking Created vide Booking No " + dtarea.Rows[i]["Bookingid"].ToString() + " , Project " + dtarea.Rows[i]["project"].ToString() + ", Building " + dtarea.Rows[i]["Building"].ToString() + ", Flat No " + dtarea.Rows[i]["flatnumber"].ToString() + ", Agreement Value " + dtarea.Rows[i]["Basic"].ToString() + ", Total Value " + dtarea.Rows[i]["Basic"].ToString() + ".";
                    con.send_sms(message, dtarea.Rows[i]["mobile_no"].ToString(), "36901");
                }
            }

            DataTable dtpush = await con.GetRecord(" exec glivebooks.dbo.sendFeednotification @LeadThreadID='" + leadthreadid + "',@Target_ID='" + dtarea.Rows[0]["Bookingid"].ToString() + "',@SystemFeedEventType_ID=8");
            if (dtpush.Rows.Count > 0)
            {
                for (int i = 0; i < dtpush.Rows.Count; i++)
                {
                    DataTable dt1 = await con.GetRecord("select DeviceID from ode.dbo.contactalertkey where websiteid='3' and ContactID='" + dtpush.Rows[i]["Associate_ID"].ToString() + "'");
                    if (dt1.Rows.Count > 0)
                    {
                        for (int j = 0; j < dt1.Rows.Count; j++)
                        {
                            sendnotification(dt1.Rows[j]["DeviceID"].ToString(), dtpush.Rows[i]["FeedFormattedText"].ToString());
                        }
                    }
                    //sendnotification(dtpush.Rows[i]["AppTokenkey"].ToString(), dtpush.Rows[i]["FeedFormattedText"].ToString());
                }
            }

            //if (i > 0)
            //{
            //    msg = "Success";
            //}
            //else
            //{
            //    msg = "Error";
            //}
            return Json(msg, JsonRequestBehavior.AllowGet);
        }


        public async Task<ActionResult> RE_ShowBookingDetail(string ContactID,string AgencyID,string DeveloperID,string Associate_Id, string project, string building, string associate, string flat, string agency, string isnetwork, string city_id)
        {
            var Model = new ShowBooking_detail();

            List<BookingDetail> _area = new List<BookingDetail>();
            string InteractionFor = "";
            if(AgencyID!="" && DeveloperID == "")
            {
                InteractionFor = "Agency";
            }
            else if(AgencyID=="" && DeveloperID=="")
            {
                InteractionFor = "Developer";
            }
DataTable dtarea = await con.GetRecord("exec glivebooks.dbo.crm_getbookingDetails @applicant_id = '"+ ContactID + "', @Interaction_for = '"+ InteractionFor + @"',
@AgencyID = '"+ AgencyID + "', @DeveloperID = '"+ DeveloperID + "', @associateID = '"+ Associate_Id + @"',
@projectid = '"+ project + "', @Building = '"+ building + "', @flatno = '"+ flat + "', @isnetwrok = '"+ isnetwork + "', @city_id = '"+ city_id + "'");
            //DataTable dtarea = await con.GetRecord("exec glivebooks.dbo.crm_getbookingDetails '" + Associate_Id + "','" + building + "','" + associate + "','" + flat + "','" + project + "','" + agency + "','" + isnetwork + "','" + city_id + "'");
            if (dtarea.Rows.Count > 0)
            {
                for (int k = 0; k < dtarea.Rows.Count; k++)
                {
                    _area.Add(new BookingDetail()
                    {
                        BookingID = dtarea.Rows[k]["BookingID"].ToString(),
                        ProjectId = dtarea.Rows[k]["ProjectId"].ToString(),
                        Building = dtarea.Rows[k]["Building"].ToString(),
                        create_date = dtarea.Rows[k]["create_date"].ToString(),
                        floorno = dtarea.Rows[k]["floorno"].ToString(),
                        Name = dtarea.Rows[k]["Name"].ToString(),
                        Project = dtarea.Rows[k]["Project"].ToString(),
                        status = dtarea.Rows[k]["status"].ToString(),
                        TotalValue = dtarea.Rows[k]["TotalValue"].ToString(),
                        wing = dtarea.Rows[k]["wing"].ToString(),
                        basicvalue = dtarea.Rows[k]["basicvalue"].ToString(),
                        loanstatus = dtarea.Rows[k]["loanstatus"].ToString(),
                        flatnumber = dtarea.Rows[k]["flatnumber"].ToString(),
                        received = dtarea.Rows[k]["received"].ToString(),
                        Balance = dtarea.Rows[k]["Balance"].ToString(),
                        associate = dtarea.Rows[k]["associate"].ToString(),
                        associateid = dtarea.Rows[k]["associateid"].ToString(),
                        Agency = dtarea.Rows[k]["Agency"].ToString()
                    });

                }
            }
            Model._Show_Booking_detail = _area;
            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> RE_ShowBookingDetailoverBookid(string BookingID)
        {
            var Model = new Booking_detailDescription();

            BookingDetail _area = new BookingDetail();
            DataTable dtarea = await con.GetRecord("exec glivebooks.dbo.getbookingoverbookid @BookingID='" + BookingID + "'");
            if (dtarea.Rows.Count > 0)
            {

                _area = new BookingDetail()
                {

                    BookingID = dtarea.Rows[0]["BookingID"].ToString(),
                    Building = dtarea.Rows[0]["Building"].ToString(),
                    create_date = dtarea.Rows[0]["create_date"].ToString(),
                    floorno = dtarea.Rows[0]["floorno"].ToString(),
                    Name = dtarea.Rows[0]["Name"].ToString(),
                    Project = dtarea.Rows[0]["Project"].ToString(),
                    status = dtarea.Rows[0]["status"].ToString(),
                    TotalValue = dtarea.Rows[0]["TotalValue"].ToString(),
                    wing = dtarea.Rows[0]["wing"].ToString(),
                    basicvalue = dtarea.Rows[0]["basicvalue"].ToString(),
                    Total_AREA_RERA = dtarea.Rows[0]["Total_AREA_RERA"].ToString(),
                    View_Text = dtarea.Rows[0]["View_Text"].ToString(),
                    Area_unit = dtarea.Rows[0]["Area_unit"].ToString(),
                    RERA_Carpet = dtarea.Rows[0]["RERA_Carpet"].ToString(),
                    Config_description = dtarea.Rows[0]["Config_description"].ToString(),
                    entry_direction = dtarea.Rows[0]["entry_direction"].ToString(),
                    ExtenSION_Area_RERA = dtarea.Rows[0]["ExtenSION_Area_RERA"].ToString(),
                    Extension_Detail = dtarea.Rows[0]["Extension_Detail"].ToString(),
                    Generate_flat_no = dtarea.Rows[0]["Generate_flat_no"].ToString(),
                    Housing_Description = dtarea.Rows[0]["Housing_Description"].ToString(),
                    Unit_no = dtarea.Rows[0]["Unit_no"].ToString(),
                    balcony = dtarea.Rows[0]["balcony"].ToString(),
                    Roomsize = dtarea.Rows[0]["Roomsize"].ToString(),
                    bank = dtarea.Rows[0]["bank"].ToString(),
                    banktype = dtarea.Rows[0]["banktype"].ToString(),
                    accountnumber = dtarea.Rows[0]["accountnumber"].ToString(),
                    SourceText = dtarea.Rows[0]["SourceText"].ToString(),
                    Mediaid = dtarea.Rows[0]["Mediaid"].ToString(),
                };

            }
            DataTable dtareas = await con.GetRecord("exec glivebooks.dbo.showapp_extensionview @BookingID='" + BookingID + "'");
            List<extentionview> list = new List<extentionview>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new extentionview()
                    {
                        Actual_Area = dtareas.Rows[i]["Actual_Area"].ToString(),
                        AreaTypeIcon = dtareas.Rows[i]["AreaTypeIcon"].ToString(),
                        Area_Unit = dtareas.Rows[i]["Area_Unit"].ToString(),
                        Component_Name = dtareas.Rows[i]["Component_Name"].ToString(),
                        Project_Config_Id = dtareas.Rows[i]["Project_Config_Id"].ToString()

                    });
                }
            }

            Model.Bookingdetails = _area;
            Model.ExtensionviewList = list;
            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> RE_relationship(string BookingID)
        {
            var Model = new Relationshipdetail();


            DataTable dtareas = await con.GetRecord("select RelationshipID,RelationshipDescription from ode.dbo.Relationships");
            List<Relationships> list = new List<Relationships>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new Relationships()
                    {
                        RelationshipDescription = dtareas.Rows[i]["RelationshipDescription"].ToString(),
                        RelationshipID = dtareas.Rows[i]["RelationshipID"].ToString(),


                    });
                }
            }
            Model.RelationshipsList = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> RE_Contactinformation(string Bookingid, string name)
        {
            var Model = new Relationshipdetail();

            DataTable dtareas = await con.GetRecord("exec ode.dbo.getleadcompany @Bookingid='" + Bookingid + "',@name='" + name + "' ");
            List<Relationships> list = new List<Relationships>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new Relationships()
                    {
                        RelationshipDescription = dtareas.Rows[i]["full_name"].ToString(),
                        RelationshipID = dtareas.Rows[i]["applicant_id"].ToString(),
                    });
                }
            }
            Model.RelationshipsList = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> RE_SScheduleformation(string Bookingid)
        {
            var Model = new ScheduledetailList();

            DataTable dtareas = await con.GetRecord("exec glivebooks.dbo.re_getscheduledetail '" + Bookingid + "'");
            List<Scheduledetail> list = new List<Scheduledetail>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new Scheduledetail()
                    {
                        stageid = dtareas.Rows[i]["PaymentstageID"].ToString(),
                        Balance = dtareas.Rows[i]["Balance"].ToString(),
                        dueamount = dtareas.Rows[i]["dueamount"].ToString(),
                        recived = dtareas.Rows[i]["recived"].ToString(),
                        Sort_order = dtareas.Rows[i]["Sort_order"].ToString(),
                        stagename = dtareas.Rows[i]["stagename"].ToString(),
                        Total = dtareas.Rows[i]["Total"].ToString(),

                    });
                }
            }
            Model.Scheduledetail = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> RE_Scheduleinformationchild(string Bookingid, string name)
        {
            var Model = new ScheduledetailList();

            DataTable dtareas = await con.GetRecord("exec glivebooks.dbo.re_schedulestagechild '" + Bookingid + "','" + name + "'");
            List<Scheduledetail> list = new List<Scheduledetail>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new Scheduledetail()
                    {
                        dueamount = dtareas.Rows[i]["Persentagedue"].ToString(),
                        stagename = dtareas.Rows[i]["stage"].ToString(),
                        Total = dtareas.Rows[i]["Total"].ToString(),
                        Paymentstage = dtareas.Rows[i]["Paymentstage"].ToString(),
                        recived = dtareas.Rows[i]["recived"].ToString(),
                        Balance = dtareas.Rows[i]["Balance"].ToString(),
                        BasicPersentage = dtareas.Rows[i]["BasicPersentage"].ToString(),
                        Stageamountdue = dtareas.Rows[i]["Stageamountdue"].ToString(),
                        stageid = dtareas.Rows[i]["schdulestageid"].ToString(),

                    });
                }
            }
            Model.Scheduledetail = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> RE_GetChargesDetail(string Bookingid, int Paymentstageid)
        {
            var Model = new ScheduledetailList();

            DataTable dtareas = await con.GetRecord("exec glivebooks.dbo.re_schedulecomponentchild '" + Bookingid + "','" + Paymentstageid + "'");
            List<Scheduledetail> list = new List<Scheduledetail>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new Scheduledetail()
                    {
                        dueamount = dtareas.Rows[i]["Due"].ToString(),
                        Total = dtareas.Rows[i]["Total"].ToString(),
                        Chargesname = dtareas.Rows[i]["Chargesname"].ToString(),
                        recived = dtareas.Rows[i]["receive"].ToString(),
                        Balance = dtareas.Rows[i]["Balance"].ToString(),
                    });
                }
            }
            Model.Scheduledetail = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> RE_Relationshipdetail(string Bookingid)
        {
            var Model = new Relationshipdetail();


            DataTable dtareas = await con.GetRecord("exec glivebooks.dbo.re_Getrelationdetail '" + Bookingid + "'");
            List<Relationships> list = new List<Relationships>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new Relationships()
                    {
                        RelationshipDescription = dtareas.Rows[i]["name"].ToString(),
                        RelationshipID = dtareas.Rows[i]["relation"].ToString(),
                        id = int.Parse(dtareas.Rows[i]["id"].ToString())

                    });
                }
            }
            Model.RelationshipsList = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> RE_Deleterelation(int Id)
        {
            var Model = new Relationshipdetail();


            int i = con.InsertUpdateCommand("delete from glivebooks.dbo.Re_Buyers where Id= " + Id + "");


            return Json(i.ToString(), JsonRequestBehavior.AllowGet);
        }


        public async Task<ActionResult> RE_insertrelation(string applicant_id, string relationid, string buyersetid)
        {
            var Model = new Relationshipdetail();

            string msg = "";
            int i = con.InsertUpdateCommand("exec glivebooks.dbo.re_insertrelation '" + buyersetid + "','" + applicant_id + "','" + relationid + "'");
            if (i > 0)
            {
                msg = "success";
            }
            else
            {
                msg = "Error";

            }

            return Json(msg, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> RE_getprimaryrecord(string bookingid)
        {
            var Model = new PrimayRecord();

            string msg = "";
            DataTable dt = await con.GetRecord("select Bookingid,(select Name from oxyzen_homes.dbo.projects where Project_id=Projectid) as project,(select Description from glivebooks.dbo.Re_Buyerset where buyersetid=buyerid) as buyer from glivebooks.dbo.re_salesbooking  where bookingid='" + bookingid + "'");
            if (dt.Rows.Count > 0)
            {
                Model.project = dt.Rows[0]["project"].ToString();
                Model.buyer = dt.Rows[0]["buyer"].ToString();
                Model.Bookingid = dt.Rows[0]["Bookingid"].ToString();
            }

            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> crm_getbookingpricedetail(string BookingID)
        {
            var AddGetBookingprice = new AddGetBookingprice();

            DataTable dt = await con.GetRecord("exec glivebooks.dbo.crm_BookingPricesheetdetails @BookingID='" + BookingID + "'");
            List<GetBookingprice> list = new List<GetBookingprice>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new GetBookingprice()
                    {
                        chargename = dt.Rows[i]["chargename"].ToString(),
                        value = dt.Rows[i]["value"].ToString(),
                        ID = int.Parse(dt.Rows[i]["ID"].ToString()),
                        rowid = int.Parse(dt.Rows[i]["rowid"].ToString()),
                        type = dt.Rows[i]["currency"].ToString(),
                        area = dt.Rows[i]["areatype"].ToString(),

                    });
                }
            }
            AddGetBookingprice._GetBookingprice = list;

            return Json(AddGetBookingprice, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> crm_RE_getpricedetail(string BookingID, int ID)
        {
            var AddGetBookingprice = new AddGetBookingprice();

            DataTable dt = await con.GetRecord("exec glivebooks.dbo.re_Pricesheetdetails @BookingID='" + BookingID + "',@ID='" + ID + "'");
            List<GetBookingprice> list = new List<GetBookingprice>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new GetBookingprice()
                    {
                        chargename = dt.Rows[i]["chargename"].ToString(),
                        value = dt.Rows[i]["value"].ToString().Replace("`", "<i class='fa fa-inr' aria-hidden='true' style='font-size:16px;'></i>"),
                        rate = dt.Rows[i]["rate"].ToString().Replace("`", "<i class='fa fa-inr' aria-hidden='true' style='font-size:16px;'></i>"),
                        type = dt.Rows[i]["type"].ToString(),
                        area = dt.Rows[i]["area"].ToString()
                    });
                }
            }
            AddGetBookingprice._GetBookingprice = list;

            return Json(AddGetBookingprice, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Financial_Institution_Master(int inst_type_id)
        {
            var AddFinancedetail = new AddFinancedetail();

            DataTable dt = await con.GetRecord("select Id,BankName from easyloandeal_com.dbo.Bankmaster order by BankName ");
            List<Financedetail> list = new List<Financedetail>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Financedetail()
                    {
                        id = int.Parse(dt.Rows[i]["id"].ToString()),
                        name = dt.Rows[i]["BankName"].ToString()
                    });
                }
            }
            AddFinancedetail._Financedetail = list;

            return Json(AddFinancedetail, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> PaymentInstrument_Description()
        {
            var AddFinancedetail = new AddFinancedetail();

            DataTable dt = await con.GetRecord("select PaymentInstrument_TypeID,PaymentInstrument_Description from [ode].dbo.Payment_instrumentType");
            List<Financedetail> list = new List<Financedetail>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Financedetail()
                    {

                        PaymentInstrument_TypeID = int.Parse(dt.Rows[i]["PaymentInstrument_TypeID"].ToString()),
                        PaymentInstrument_Description = dt.Rows[i]["PaymentInstrument_Description"].ToString()
                    });
                }
            }
            AddFinancedetail._Financedetail = list;

            return Json(AddFinancedetail, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> re_ProjectBankDetail(string BookingId)
        {
            var AddFinancedetail = new GetBankdetail();

            DataTable dt = await con.GetRecord("select ID,(select Bank from  [ODE].dbo.Bankdetail where ID=Bank_id) as Bankname,Bank_id,Bankbranchcode,BankAccounttype,BankAccountnumber from [ODE].dbo.CompanyBankAccounts where Company_id in (select Company_ID from [oxyzen_homes].dbo.developers where Developer_Id in (select Developer_id from [oxyzen_homes].dbo.projects where project_id in (select ProjectId from Re_Salesbooking where Bookingid='" + BookingId + "'))) ");
            List<Bankdetail> list = new List<Bankdetail>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Bankdetail()
                    {

                        ID = int.Parse(dt.Rows[i]["ID"].ToString()),
                        BankAccountnumber = dt.Rows[i]["BankAccountnumber"].ToString(),
                        BankAccounttype = dt.Rows[i]["BankAccounttype"].ToString(),
                        Bankbranchcode = dt.Rows[i]["Bankbranchcode"].ToString(),
                        Bankname = dt.Rows[i]["Bankname"].ToString(),
                        Bank_id = int.Parse(dt.Rows[i]["Bank_id"].ToString()),

                    });
                }
            }
            AddFinancedetail._Financedetail = list;

            return Json(AddFinancedetail, JsonRequestBehavior.AllowGet);
        }


        public async Task<ActionResult> RE_PaymentReceipt(string BookingId, string Type, string Createdate, int Istrumentissueby, int Fiid, int Instrumenttypeid, string InstrumentNumber, int InstrumentFiid, int InstrumentIfsccode, int Companyid, int Bankid, decimal Amount, int Paymentstatusid, int Buyerwallettransid, int Developerwallettransid, int GlbPostingtransid, int isautosettle, string documenturl)
        {
            var Model = new Relationshipdetail();

            string msg = "";
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.re_insertBookingPaymentrecipt '" + BookingId + "','" + Type + "','" + Createdate + "','" + Istrumentissueby + "','" + Fiid + "','" + Instrumenttypeid + "','" + InstrumentNumber + "','" + InstrumentFiid + "','" + InstrumentIfsccode + "','" + Companyid + "','" + Bankid + "','" + Amount + "','" + Paymentstatusid + "','" + Buyerwallettransid + "','" + Developerwallettransid + "','" + GlbPostingtransid + "'," + isautosettle + ",'" + documenturl + "'");
            if (dt.Rows.Count > 0)
            {
                string message = "Payment Received/Declined for Booking No " + dt.Rows[0]["BookingId"].ToString() + " , Project " + dt.Rows[0]["project"].ToString() + " , Building " + dt.Rows[0]["Building"].ToString() + " , Flat No " + dt.Rows[0]["flatnumber"].ToString() + " , Rs " + dt.Rows[0]["Amount"].ToString() + " vide Instrument Type " + dt.Rows[0]["Instrumenttypeid"].ToString() + " , Instrument Number " + dt.Rows[0]["InstrumentNumber"].ToString() + " , Instrument Date " + dt.Rows[0]["Createdate"].ToString() + " .";
                con.send_sms(message, dt.Rows[0]["user"].ToString(), "36901");

                con.send_sms(message, dt.Rows[0]["associate"].ToString(), "36901");

                con.send_sms(message, dt.Rows[0]["Developer"].ToString(), "36901");

            }

            return Json("1", JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> RE_Financial_Institution()
        {
            AddFinancial_Institution _AddFinancial_Institution = new AddFinancial_Institution();

            DataTable dt = await con.GetRecord("select Fi_id,name,logo from easyloandeal_com.dbo.Financial_Institution_Master");
            List<Financial_Institution> list = new List<Financial_Institution>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Financial_Institution()
                    {
                        Fi_id = int.Parse(dt.Rows[i]["Fi_id"].ToString()),
                        name = dt.Rows[i]["name"].ToString(),
                        logo = dt.Rows[i]["logo"].ToString()
                    });
                }
            }
            _AddFinancial_Institution._Financial_Institution = list;

            return Json(_AddFinancial_Institution, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> RE_Financial_Institutionoverid(string Bookingid, int FI_id, string Scheme_Name)
        {
            AddFinancial_Institution _AddFinancial_Institution = new AddFinancial_Institution();

            DataTable dt = await con.GetRecord("exec easyloandeal_com.dbo.[getbanksbookings] '" + FI_id + "','" + Scheme_Name + "','" + Bookingid + "'");
            List<Financial_Institution> list = new List<Financial_Institution>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Financial_Institution()
                    {

                        // Scheme_Name = dt.Rows[i]["Scheme_Name"].ToString(),
                        Interest_Rate_General = dt.Rows[i]["base_interest_rate"].ToString(),
                        DownPayment = dt.Rows[i]["DownPayment"].ToString(),
                        interest_type = dt.Rows[i]["rate_type"].ToString(),
                        Totalcost = dt.Rows[i]["TotalAmount"].ToString(),
                        LoanAmount = (decimal.Parse(dt.Rows[i]["TotalAmount"].ToString()) - decimal.Parse(dt.Rows[i]["DownPayment"].ToString())).ToString(),
                        Loanagreementsigndate = dt.Rows[i]["Loanagreementsigndate"].ToString(),
                        Loanagreementno = dt.Rows[i]["Loanagreementno"].ToString(),
                        Loanprocessing = dt.Rows[i]["Loanprocessing"].ToString(),
                    });
                }
            }
            _AddFinancial_Institution._Financial_Institution = list;

            return Json(_AddFinancial_Institution, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> RE_Paymentdetailoverid(string Bookingid)
        {
            AddFinancial_Institution _AddFinancial_Institution = new AddFinancial_Institution();

            DataTable dt = await con.GetRecord("exec glivebooks.dbo.re_PaymentDetail @Bookingid='" + Bookingid + "'");
            List<Financial_Institution> list = new List<Financial_Institution>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Financial_Institution()
                    {
                        PaymentID = dt.Rows[i]["PaymentID"].ToString(),
                        Date = dt.Rows[i]["Date"].ToString(),
                        PrintID = dt.Rows[i]["PrintID"].ToString(),
                        Amount = dt.Rows[i]["Amount"].ToString(),
                        Fi_id = int.Parse(dt.Rows[i]["ID"].ToString()),
                        name = dt.Rows[i]["Total"].ToString(),
                        settleamount = dt.Rows[i]["settleamount"].ToString()
                    });
                }
            }
            _AddFinancial_Institution._Financial_Institution = list;

            return Json(_AddFinancial_Institution, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> re_PaymentDetailagency(string applicant_id, string agencyId, string developerId, string projectid, string fromdate, string todate)
        {
            AddFinancial_Institution _AddFinancial_Institution = new AddFinancial_Institution();

            DataTable dt = await con.GetRecord("exec glivebooks.dbo.re_PaymentDetailagency '" + applicant_id + "','" + agencyId + "','" + developerId + "','" + projectid + "','" + fromdate + "','" + todate + "'");
            List<Financial_Institution> list = new List<Financial_Institution>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Financial_Institution()
                    {
                        PaymentID = dt.Rows[i]["PaymentID"].ToString(),
                        Date = dt.Rows[i]["Date"].ToString(),
                        PrintID = dt.Rows[i]["PrintID"].ToString(),
                        Amount = dt.Rows[i]["Amount"].ToString(),
                        Fi_id = int.Parse(dt.Rows[i]["ID"].ToString()),
                        name = dt.Rows[i]["name"].ToString(),
                        settleamount = dt.Rows[i]["settleamount"].ToString(),
                        associate = dt.Rows[i]["associate"].ToString(),
                        Project = dt.Rows[i]["Project"].ToString(),
                        ID = dt.Rows[i]["ID"].ToString(),
                        Total = dt.Rows[i]["Total"].ToString(),
                    });
                }
            }
            _AddFinancial_Institution._Financial_Institution = list;

            return Json(_AddFinancial_Institution, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> RE_GetChargesDetailoveramount(string Bookingid, int Paymentstageid, string amount)
        {
            var Model = new ScheduledetailList();

            DataTable dtareas = await con.GetRecord("exec glivebooks.dbo.re_schedulecomponentchildover_amount '" + Bookingid + "','" + Paymentstageid + "','" + amount + "'");
            List<Scheduledetail> list = new List<Scheduledetail>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new Scheduledetail()
                    {

                        dueamount = dtareas.Rows[i]["Due"].ToString(),
                        Total = dtareas.Rows[i]["Total"].ToString(),
                        Chargesname = dtareas.Rows[i]["Chargesname"].ToString(),
                        recived = dtareas.Rows[i]["receive"].ToString(),
                        Balance = dtareas.Rows[i]["Balance"].ToString(),
                    });
                }
            }
            Model.Scheduledetail = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> RE_InsertLoanDetail(string Bookingid, int Fiid, int Fischemeid, decimal Interestrate, int ApplicationId, decimal Downpayment, decimal AppliedLoanAmount, decimal ApprovedLoanAmount, int BuyerAccepted, string Interesttype, string Loanagreementsigndate, string Loanagreementno, string Loanprocessing)
        {
            var Model = new Relationshipdetail();

            string msg = "";
            int i = con.InsertUpdateCommand("exec glivebooks.dbo.re_insertBookingLoanProessing '" + Bookingid + "','" + Fiid + "','" + Fischemeid + "','" + Interestrate + "','" + ApplicationId + "','" + Interesttype + "','" + Downpayment + "','" + AppliedLoanAmount + "','" + ApprovedLoanAmount + "','" + BuyerAccepted + "','" + Loanagreementsigndate + "','" + Loanagreementno + "','" + Loanprocessing + "'");
            if (i > 0)
            {
                msg = "success";
            }
            else
            {
                msg = "Error";

            }

            return Json(msg, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> RE_updateLoanDetail(int Loanid, string Bookingid, int Fiid, int Fischemeid, decimal Interestrate, int ApplicationId, decimal Downpayment, decimal AppliedLoanAmount, decimal ApprovedLoanAmount, int BuyerAccepted, string Interesttype, string Loanagreementsigndate, string Loanagreementno, string Loanprocessing)
        {
            var Model = new Relationshipdetail();

            string msg = "";
            int i = con.InsertUpdateCommand("exec glivebooks.dbo.re_updateBookingLoanProessing '" + Loanid + "','" + Bookingid + "','" + Fiid + "','" + Fischemeid + "','" + Interestrate + "','" + ApplicationId + "','" + Interesttype + "','" + Downpayment + "','" + AppliedLoanAmount + "','" + ApprovedLoanAmount + "','" + BuyerAccepted + "','" + Loanagreementsigndate + "','" + Loanagreementno + "','" + Loanprocessing + "'");
            if (i > 0)
            {
                msg = "success";
            }
            else
            {
                msg = "Error";

            }

            return Json(msg, JsonRequestBehavior.AllowGet);
        }


        public async Task<ActionResult> crm_updateleadstage(string threadstageid, string Targetconversiondate, string Leadthreadid)
        {
            var Model = new Relationshipdetail();

            string msg = "";
            int i = con.InsertUpdateCommand("exec glivebooks.dbo.crm_updateleadstage '" + threadstageid + "','" + Targetconversiondate + "','" + Leadthreadid + "',3");
            DataTable dtpush = await con.GetRecord(" exec glivebooks.dbo.sendFeednotification @LeadThreadID='" + Leadthreadid + "',@Target_ID='" + Leadthreadid + "',@SystemFeedEventType_ID='7'");
            if (dtpush.Rows.Count > 0)
            {
                for (int j = 0; j < dtpush.Rows.Count; j++)
                {
                    DataTable dt1 = await con.GetRecord("select DeviceID from ode.dbo.contactalertkey where websiteid='3' and ContactID='" + dtpush.Rows[j]["Associate_ID"].ToString() + "'");
                    if (dt1.Rows.Count > 0)
                    {
                        for (int k = 0; k < dt1.Rows.Count; k++)
                        {
                            sendnotification(dt1.Rows[k]["DeviceID"].ToString(), dtpush.Rows[j]["FeedFormattedText"].ToString());
                        }
                    }
                    //sendnotification(dtpush.Rows[j]["AppTokenkey"].ToString(), dtpush.Rows[j]["FeedFormattedText"].ToString());
                }
            }
            DataTable dtpush1 = await con.GetRecord(" exec glivebooks.dbo.sendFeednotification @LeadThreadID='" + Leadthreadid + "',@Target_ID='" + Leadthreadid + "',@SystemFeedEventType_ID='13'");
            if (dtpush1.Rows.Count > 0)
            {
                for (int j = 0; j < dtpush1.Rows.Count; j++)
                {
                    DataTable dt1 = await con.GetRecord("select DeviceID from ode.dbo.contactalertkey where websiteid='3' and ContactID='" + dtpush.Rows[j]["Associate_ID"].ToString() + "'");
                    if (dt1.Rows.Count > 0)
                    {
                        for (int k = 0; k < dt1.Rows.Count; k++)
                        {
                            sendnotification(dt1.Rows[k]["DeviceID"].ToString(), dtpush.Rows[j]["FeedFormattedText"].ToString());
                        }
                    }
                    //sendnotification(dtpush1.Rows[j]["AppTokenkey"].ToString(), dtpush1.Rows[j]["FeedFormattedText"].ToString());
                }
            }

            if (i > 0)
            {
                msg = "success";
            }
            else
            {
                msg = "Error";

            }

            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> RE_insertpayment_settlement(int PaymentID, int Settlewith, string BookingID, int ComponentNumber, int InterestNoteid, int PenaltyNoteID, string Currency, string Amount)
        {
            var Model = new Relationshipdetail();

            string msg = "";
            int i = con.InsertUpdateCommand("exec glivebooks.dbo.re_insertpaymentsettlement '" + PaymentID + "','" + Settlewith + "','" + BookingID + "','" + ComponentNumber + "','" + InterestNoteid + "','" + PenaltyNoteID + "','" + Currency + "','" + Amount + "'");
            if (i > 0)
            {
                msg = "success";
            }
            else
            {
                msg = "Error";

            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> RE_GetLoanBookingDetail(string Bookingid)
        {
            var Model = new AddFinancial_Institution();

            DataTable dtareas = await con.GetRecord("exec glivebooks.dbo.Re_getfiname_loanDetails'" + Bookingid + "' ");
            List<GetbookingLoanDetail> list = new List<GetbookingLoanDetail>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new GetbookingLoanDetail()
                    {
                        Fiid = int.Parse(dtareas.Rows[i]["Fiid"].ToString()),
                        ApplicationId = dtareas.Rows[i]["ApplicationId"].ToString(),
                        AppliedLoanAmount = dtareas.Rows[i]["AppliedLoanAmount"].ToString(),
                        ApprovedLoanAmount = dtareas.Rows[i]["ApprovedLoanAmount"].ToString(),
                        Bookingid = dtareas.Rows[i]["Bookingid"].ToString(),
                        BuyerAccepted = dtareas.Rows[i]["BuyerAccepted"].ToString(),
                        Fischemeid = dtareas.Rows[i]["Fischemeid"].ToString(),
                        schemeid = dtareas.Rows[i]["schemeid"].ToString(),
                        Interesttype = dtareas.Rows[i]["Insterettype"].ToString(),
                        Downpayment = dtareas.Rows[i]["Downpayment"].ToString(),
                        ID = int.Parse(dtareas.Rows[i]["ID"].ToString()),
                        Interestrate = dtareas.Rows[i]["Interestrate"].ToString(),
                        Fi_name = dtareas.Rows[i]["Fi_name"].ToString(),
                        Status = dtareas.Rows[i]["Application_status"].ToString(),
                        logo = dtareas.Rows[i]["logo"].ToString(),
                        Loanagreementno = dtareas.Rows[i]["Loanagreementno"].ToString(),
                        Loanagreementsigndate = dtareas.Rows[i]["Loanagreementsigndate"].ToString(),
                        Loanprocessing = dtareas.Rows[i]["Loanprocessing"].ToString()
                    });
                }
            }
            Model._GetbookingLoanDetail = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> RE_UpdateBookingStatus(string BookingID, int ID, int Status)
        {
            var Model = new Relationshipdetail();

            string msg = "";
            int i = con.InsertUpdateCommand("exec glivebooks.dbo.RE_UpdateBookingStatus '" + BookingID + "','" + ID + "','" + Status + "'");
            if (i > 0)
            {
                msg = "success";
            }
            else
            {
                msg = "Error";

            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> RE_GetPaymentStatus()
        {
            var Model = new AddFinancial_Institution();

            DataTable dtareas = await con.GetRecord("select * from ode.dbo.paymentstatus");
            List<GetbookingLoanDetail> list = new List<GetbookingLoanDetail>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new GetbookingLoanDetail()
                    {
                        PaymentStatusID = int.Parse(dtareas.Rows[i]["PaymentStatusID"].ToString()),
                        PaymentStatus = dtareas.Rows[i]["PaymentStatus"].ToString()
                    });
                }
            }
            Model._GetbookingLoanDetail = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> RE_UpdatePaymentReceipt(string BookingId, int Paymentstatusid)
        {
            var Model = new Relationshipdetail();

            string msg = "";
            int i = con.InsertUpdateCommand("update glivebooks.dbo.re_bookingpaymentrecipt set Paymentstatusid= '" + Paymentstatusid + "' where BookingId='" + BookingId + "'");
            if (i > 0)
            {
                msg = "success";
            }
            else
            {
                msg = "Error";

            }

            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> RE_Getscheme_Nameoverfiid(string Fi_id)
        {
            AddFinancial_Institution _AddFinancial_Institution = new AddFinancial_Institution();

            DataTable dt = await con.GetRecord("select FI_Loan_Scheme_ID,Fi_scheme_Name from easyloandeal_com.dbo.FI_Loan_Schemes where Fi_id='" + Fi_id + "'");
            List<Financial_Institution> list = new List<Financial_Institution>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Financial_Institution()
                    {

                        FI_Loan_Scheme_ID = int.Parse(dt.Rows[i]["FI_Loan_Scheme_ID"].ToString()),
                        FI_Scheme_Name = dt.Rows[i]["FI_Scheme_Name"].ToString()

                    });
                }
            }
            _AddFinancial_Institution._Financial_Institution = list;

            return Json(_AddFinancial_Institution, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> RE_UpdatePaymentStatus(int Paymentid, int statusid, string Reason)
        {
            DataTable dt =await con.GetRecord("exec glivebooks.dbo.update_BookingPaymentRecipt_status @statusid=" + statusid + ",@Reason='" + Reason + "',@Paymentid=" + Paymentid + "");

            DataTable dtpush = await con.GetRecord(" exec glivebooks.dbo.sendFeednotification @LeadThreadID='" + dt.Rows[0]["LeadThreadID"].ToString() + "',@Target_ID='" + Paymentid + "',@SystemFeedEventType_ID='"+ dt.Rows[0]["SystemFeedEventType_ID"].ToString() + "'");
            if (dtpush.Rows.Count > 0)
            {
                for (int i = 0; i < dtpush.Rows.Count; i++)
                {
                    DataTable dt1 = await con.GetRecord("select DeviceID from ode.dbo.contactalertkey where websiteid='3' and ContactID='" + dtpush.Rows[i]["Associate_ID"].ToString() + "'");
                    if (dt1.Rows.Count > 0)
                    {
                        for (int k = 0; k < dt1.Rows.Count; k++)
                        {
                            sendnotification(dt1.Rows[k]["DeviceID"].ToString(), dtpush.Rows[i]["FeedFormattedText"].ToString());
                        }
                    }
                    //sendnotification(dtpush.Rows[i]["AppTokenkey"].ToString(), dtpush.Rows[i]["FeedFormattedText"].ToString());
                }
            }

            return Json("success", JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> re_getpaymentstatusDetail(int Paymentid)
        {
            AddFinancial_Institution _AddFinancial_Institution = new AddFinancial_Institution();

            DataTable dt = await con.GetRecord("exec glivebooks.dbo.re_getpaymentstatusDetail '" + Paymentid + "'");
            List<PaymentDetail> list = new List<PaymentDetail>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new PaymentDetail()
                    {
                        Amount = decimal.Parse(dt.Rows[i]["Amount"].ToString()),
                        BookingId = dt.Rows[i]["BookingId"].ToString(),
                        Bankid = int.Parse(dt.Rows[i]["Bankid"].ToString()),
                        Buyerwallettransid = int.Parse(dt.Rows[i]["Buyerwallettransid"].ToString()),
                        Createdate = dt.Rows[i]["Createdate"].ToString(),
                        Currency = dt.Rows[i]["Currency"].ToString(),
                        Developerwallettransid = int.Parse(dt.Rows[i]["Developerwallettransid"].ToString()),
                        Fiid = int.Parse(dt.Rows[i]["Fiid"].ToString()),
                        GlbPostingtransid = int.Parse(dt.Rows[i]["GlbPostingtransid"].ToString()),
                        InstrumentFiid = int.Parse(dt.Rows[i]["InstrumentFiid"].ToString()),
                        InstrumentIfsccode = int.Parse(dt.Rows[i]["InstrumentIfsccode"].ToString()),
                        InstrumentNumber = dt.Rows[i]["InstrumentNumber"].ToString(),
                        Instrumenttypeid = int.Parse(dt.Rows[i]["Instrumenttypeid"].ToString()),
                        Istrumentissueby = int.Parse(dt.Rows[i]["Istrumentissueby"].ToString()),
                        PaymentID = int.Parse(dt.Rows[i]["PaymentID"].ToString()),
                        Paymentstatusid = int.Parse(dt.Rows[i]["Paymentstatusid"].ToString()),
                        Printid = dt.Rows[i]["Printid"].ToString(),
                        Type = dt.Rows[i]["Type"].ToString(),
                        Date = dt.Rows[i]["Date"].ToString(),
                        documenturl = dt.Rows[i]["documenturl"].ToString()
                    });
                }
            }
            _AddFinancial_Institution._paymentDetail = list;

            return Json(_AddFinancial_Institution, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> RE_UpdatePaymentReceiptdetail(int PaymentId, string Type, int Istrumentissueby, int Fiid, int Instrumenttypeid, string InstrumentNumber, int InstrumentFiid, int InstrumentIfsccode, int Bankid, decimal Amount, int Paymentstatusid, string paymentdate, int autosettle, string documenturl)
        {
            var Model = new Relationshipdetail();

            string msg = "";
            int i = con.InsertUpdateCommand("exec glivebooks.dbo.re_updateBookingPaymentrecipt '" + PaymentId + "','" + Type + "','" + Istrumentissueby + "','" + Fiid + "','" + Instrumenttypeid + "','" + InstrumentNumber + "','" + InstrumentFiid + "','" + InstrumentIfsccode + "','" + Bankid + "','" + Amount + "','" + Paymentstatusid + "','" + paymentdate + "','" + autosettle + "','" + documenturl + "'");
            if (i > 0)
            {
                msg = "success";
            }
            else
            {
                msg = "Error";

            }

            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> RE_getfinancialid(string Bookingid)
        {
            AddFinancial_Institution _AddFinancial_Institution = new AddFinancial_Institution();

            DataTable dt = await con.GetRecord("select ID,(select name from easyloandeal_com.dbo.Financial_Institution_Master where Fi_id=Fiid) as name,Fiid from glivebooks.dbo.re_bookingloanprocessing where Bookingid='" + Bookingid + "' and BuyerAccepted=1");
            List<PaymentDetail> list = new List<PaymentDetail>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new PaymentDetail()
                    {
                        BookingId = dt.Rows[i]["Fiid"].ToString(),
                        Printid = dt.Rows[i]["ID"].ToString(),
                        Type = dt.Rows[i]["name"].ToString()
                    });
                }
            }
            _AddFinancial_Institution._paymentDetail = list;

            return Json(_AddFinancial_Institution, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> RE_getMediaType(string applicant_id)
        {
            AddFinancial_Institution _AddFinancial_Institution = new AddFinancial_Institution();
            List<Source> _Source = new List<Source>();
            DataSet dt = con.GetRecordWithDataset("exec glivebooks.dbo.[crm_Get_FilterValueGlive] 3,'" + applicant_id + "'");
            //DataTable dt = await con.GetRecord("select MediaId,Media_Description from glivebooks.dbo.crm_Media");
            List<PaymentDetail> list = new List<PaymentDetail>();
            if (dt.Tables.Count > 0)
            {
                if (dt.Tables[4].Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Tables[4].Rows.Count; i++)
                    {
                        list.Add(new PaymentDetail()
                        {
                            BookingId = dt.Tables[4].Rows[i]["MediaId"].ToString(),
                            Type = dt.Tables[4].Rows[i]["Media_Description"].ToString()
                        });
                    }
                }
                if (dt.Tables[0].Rows.Count > 0)
                {
                    for(int i = 0; i < dt.Tables[0].Rows.Count; i++)
                    {
                        _Source.Add(new Source()
                        {
                            text=dt.Tables[0].Rows[i]["Source"].ToString(),
                        });
                    }
                }

            }
           
            _AddFinancial_Institution._paymentDetail = list;
            _AddFinancial_Institution._Source = _Source;
            return Json(_AddFinancial_Institution, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> re_insertpaymentsettlement(string Bookingid, int Paymentstageid, decimal amount, int paymentid)
        {
            var Model = new Relationshipdetail();

            string msg = "";
            int i = con.InsertUpdateCommand("exec glivebooks.dbo.re_insertpaymentsettlement '" + Bookingid + "','" + Paymentstageid + "','" + amount + "','" + paymentid + "'");
            if (i > 0)
            {
                msg = "success";
            }
            else
            {
                msg = "Error";

            }

            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> re_insertbanksDetail(string Bookingid, string fiid, int scheme_id)
        {
            var Model = new Relationshipdetail();

            string msg = "";
            int i = con.InsertUpdateCommand("exec easyloandeal_com.dbo.[getbanksapi] '" + Bookingid + "','" + fiid + "','" + scheme_id + "'");
            if (i > 0)
            {
                msg = "success";
            }
            else
            {
                msg = "Error";

            }

            return Json(msg, JsonRequestBehavior.AllowGet);
        }


        public async Task<ActionResult> re_getPaymentscheduledetail(string Bookingid, string Paymentid)
        {
            var Model = new ScheduledetailList();


            DataTable dtareas = await con.GetRecord("exec glivebooks.dbo.re_getPaymentscheduledetail '" + Bookingid + "','" + Paymentid + "'");
            List<Scheduledetail> list = new List<Scheduledetail>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new Scheduledetail()
                    {
                        stageid = dtareas.Rows[i]["PaymentstageID"].ToString(),
                        Balance = dtareas.Rows[i]["Balance"].ToString(),
                        dueamount = dtareas.Rows[i]["dueamount"].ToString(),
                        recived = dtareas.Rows[i]["recived"].ToString(),
                        Sort_order = dtareas.Rows[i]["Sort_order"].ToString(),
                        stagename = dtareas.Rows[i]["stagename"].ToString(),
                        Total = dtareas.Rows[i]["Total"].ToString(),

                    });
                }
            }
            Model.Scheduledetail = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> re_Paymentschedulestagechild(string Bookingid, string name, string paymentid)
        {
            var Model = new ScheduledetailList();


            DataTable dtareas = await con.GetRecord("exec glivebooks.dbo.re_Paymentschedulestagechild '" + Bookingid + "','" + name + "','" + paymentid + "'");
            List<Scheduledetail> list = new List<Scheduledetail>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new Scheduledetail()
                    {
                        dueamount = dtareas.Rows[i]["Persentagedue"].ToString(),
                        stagename = dtareas.Rows[i]["stage"].ToString(),
                        Total = dtareas.Rows[i]["Total"].ToString(),
                        Paymentstage = dtareas.Rows[i]["Paymentstage"].ToString(),
                        recived = dtareas.Rows[i]["recived"].ToString(),
                        Balance = dtareas.Rows[i]["Balance"].ToString(),
                        BasicPersentage = dtareas.Rows[i]["BasicPersentage"].ToString(),
                        Stageamountdue = dtareas.Rows[i]["Stageamountdue"].ToString(),
                        stageid = dtareas.Rows[i]["schdulestageid"].ToString(),

                    });
                }
            }
            Model.Scheduledetail = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> re_Paymentschedulecomponentchild(string Bookingid, int Paymentstageid, string paymentid)
        {
            var Model = new ScheduledetailList();

            DataTable dtareas = await con.GetRecord("exec glivebooks.dbo.re_Paymentschedulecomponentchild '" + Bookingid + "','" + Paymentstageid + "','" + paymentid + "'");
            List<Scheduledetail> list = new List<Scheduledetail>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new Scheduledetail()
                    {

                        dueamount = dtareas.Rows[i]["Due"].ToString(),
                        Total = dtareas.Rows[i]["Total"].ToString(),
                        Chargesname = dtareas.Rows[i]["Chargesname"].ToString(),
                        recived = dtareas.Rows[i]["receive"].ToString(),
                        Balance = dtareas.Rows[i]["Balance"].ToString(),
                    });
                }
            }
            Model.Scheduledetail = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> re_GetInterstRatetypes()
        {
            var Model = new Addre_GetInterstRate();

            DataTable dtareas = await con.GetRecord("select InterestRateStructureID as interest_typeid,InterestRateStructureName as rate_type, RateType as is_active from  glivebooks.dbo.Re_InterestRateStructure ");
            List<re_GetInterstRate> list = new List<re_GetInterstRate>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new re_GetInterstRate()
                    {
                        interest_typeid = int.Parse(dtareas.Rows[i]["interest_typeid"].ToString()),
                        rate_type = dtareas.Rows[i]["rate_type"].ToString(),
                        is_active = dtareas.Rows[i]["is_active"].ToString()
                    });
                }
            }
            Model._re_GetInterstRate = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> re_UpdateSalesBooking(string Bookingid, int status)
        {
            string msg = "";
            DataTable dt= await con.GetRecord("exec glivebooks.dbo.re_updatesalesbooking @Bookingid='" + Bookingid + "',@status='"+ status + "'");
            if (dt.Rows.Count > 0)
            {
                msg = "success";
                DataTable dtpush = await con.GetRecord(" exec glivebooks.dbo.sendFeednotification @LeadThreadID='" + dt.Rows[0][0].ToString()+ "',@Target_ID='" + Bookingid + "',@SystemFeedEventType_ID=9");
                if (dtpush.Rows.Count > 0)
                {
                    for (int i = 0; i < dtpush.Rows.Count; i++)
                    {
                        DataTable dt1 = await con.GetRecord("select DeviceID from ode.dbo.contactalertkey where websiteid='3' and ContactID='" + dtpush.Rows[i]["Associate_ID"].ToString() + "'");
                        if (dt1.Rows.Count > 0)
                        {
                            for (int k = 0; k < dt1.Rows.Count; k++)
                            {
                                sendnotification(dt1.Rows[k]["DeviceID"].ToString(), dtpush.Rows[i]["FeedFormattedText"].ToString());
                            }
                        }
                        //sendnotification(dtpush.Rows[i]["AppTokenkey"].ToString(), dtpush.Rows[i]["FeedFormattedText"].ToString());
                    }
                }
            }
            else
            {
                msg = "Error";
            }

            return Json(msg, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> re_Deletebookingpayment(int Paymentid)
        {
            string msg = "";
            int i = con.InsertUpdateCommand("exec glivebooks.dbo.re_Deletebookingpayment '" + Paymentid + "'");
            if (i > 0)
            {
                msg = "success";
            }
            else
            {
                msg = "Error";

            }

            return Json(msg, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> re_Deletebookingpaymentsattelment(int Paymentid)
        {
            string msg = "";
            int i = con.InsertUpdateCommand("exec glivebooks.dbo.re_Deletebookingpaymentsattelment '" + Paymentid + "'");
            if (i > 0)
            {
                msg = "success";
            }
            else
            {
                msg = "Error";

            }

            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> re_GetTotalValuefromsales(string Bookingid)
        {
            var Model = new Addre_GetInterstRate();

            DataTable dtareas = await con.GetRecord("exec glivebooks.dbo.re_GetTotalValuefromsales @Bookingid='" + Bookingid + "'");
            List<re_GetInterstRate> list = new List<re_GetInterstRate>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new re_GetInterstRate()
                    {
                        TotalValue = dtareas.Rows[i]["TotalValue"].ToString()
                    });
                }
            }
            Model._re_GetInterstRate = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> re_updateleadthread(string Leadthreadid)
        {
            var Model = new Relationshipdetail();

            string msg = "";
            int i = con.InsertUpdateCommand("exec glivebooks.dbo.re_updateleadthread '" + Leadthreadid + "'");

            return Json(i.ToString(), JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> re_show_application_name(string search)
        {
            var Model = new Addre_getregionname();

            DataTable dtareas = await con.GetRecord("exec ode.dbo.show_application_name @search='" + search + "'");
            List<re_getregionname> list = new List<re_getregionname>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new re_getregionname()
                    {
                        id = int.Parse(dtareas.Rows[i]["country_id"].ToString()),
                        name = dtareas.Rows[i]["name"].ToString(),
                        type = dtareas.Rows[i]["type"].ToString()
                    });
                }
            }
            Model._re_getregionname = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Re_getRate_Period(string BookingID)
        {
            var Model = new AddRe_getRate_Period();

            DataTable dtareas = await con.GetRecord("exec glivebooks.dbo.Re_getRate_Period '" + BookingID + "'");
            List<Re_getRate_Period> list = new List<Re_getRate_Period>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new Re_getRate_Period()
                    {
                        Rate = dtareas.Rows[i]["Rate"].ToString(),
                        RatePeriod = dtareas.Rows[i]["RatePeriod"].ToString(),
                        name = dtareas.Rows[i]["InterestRateStructureName"].ToString(),
                        id = int.Parse(dtareas.Rows[i]["InterestRateStructureID"].ToString()),
                    });
                }
            }
            Model._Re_getRate_Period = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }


        public async Task<ActionResult> Re_getRate_PeriodTotal(string BookingID)
        {
            var Model = new AddRe_getRate_Period();
            int i = 0;
            DataTable dtareas = await con.GetRecord("exec glivebooks.dbo.Re_getRate_Period '" + BookingID + "'");
            List<Re_getRate_Period> list = new List<Re_getRate_Period>();
            if (dtareas != null)
            {
                i = dtareas.Rows.Count;
            }

            return Json(i.ToString(), JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Re_insert_InterestDetails(string Bookingid, int Interestid, string Interestperiod, string Interestnoteid, int Posted, string postingdate, decimal Calculateinterestamount, decimal waivedamount, decimal Finalamount, int Buyerwallettranid, int Developerwallettranid, int Glbpostingtransid, int interestmonth, int interestyear)
        {
            string msg = "";
            int i = con.InsertUpdateCommand("exec glivebooks.dbo.Re_insert_InterestDetails @Bookingid='" + Bookingid + "',@Interestid='" + Interestid + "',@Interestperiod='" + Interestperiod + "',@Interestnoteid='" + Interestnoteid + "',@Posted='" + Posted + "',@postingdate='" + postingdate + "',@Calculateinterestamount='" + Calculateinterestamount + "',@waivedamount='" + waivedamount + "',@Finalamount='" + Finalamount + "',@Buyerwallettranid='" + Buyerwallettranid + "',@Developerwallettranid='" + Developerwallettranid + "',@Glbpostingtransid='" + Glbpostingtransid + "',@interestmonth='" + interestmonth + "',@interestyear='" + interestyear + "'");
            if (i > 0)
            {
                msg = "success";
            }
            else
            {
                msg = "Error";

            }

            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> re_updateposteddateinterest(string ID)
        {
            string msg = "";
            int i = con.InsertUpdateCommand("exec glivebooks.dbo.re_updateposteddateinterest '" + ID + "'");
            if (i > 0)
            {
                msg = "success";
            }
            else
            {
                msg = "Error";

            }

            return Json(msg, JsonRequestBehavior.AllowGet);
        }


        public async Task<ActionResult> Re_GetinterestnoteDetails(string Bookingid)
        {
            var Model = new AddRe_getRate_Period();

            DataTable dtareas = await con.GetRecord("exec glivebooks.dbo.Re_GetinterestnoteDetails @Bookingid='" + Bookingid + "'");
            List<Re_getRate_Period> list = new List<Re_getRate_Period>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new Re_getRate_Period()
                    {
                        id = int.Parse(dtareas.Rows[i]["id"].ToString()),
                        Interestid = int.Parse(dtareas.Rows[i]["Interestid"].ToString()),
                        Bookingid = dtareas.Rows[i]["Bookingid"].ToString(),
                        Buyerwallettranid = dtareas.Rows[i]["Buyerwallettranid"].ToString(),
                        Calculateinterestamount = dtareas.Rows[i]["Calculateinterestamount"].ToString(),
                        Developerwallettranid = dtareas.Rows[i]["Developerwallettranid"].ToString(),
                        Finalamount = dtareas.Rows[i]["Finalamount"].ToString(),
                        Glbpostingtransid = dtareas.Rows[i]["Glbpostingtransid"].ToString(),
                        Interestnoteid = dtareas.Rows[i]["Interestnoteid"].ToString(),
                        Interestperiod = dtareas.Rows[i]["Interestperiod"].ToString(),
                        Posted = dtareas.Rows[i]["Posted"].ToString(),
                        postingdate = dtareas.Rows[i]["postingdate"].ToString(),
                        waivedamount = dtareas.Rows[i]["waivedamount"].ToString(),
                        Total = dtareas.Rows[i]["Total"].ToString(),
                        waivedTotal = dtareas.Rows[i]["waivedTotal"].ToString(),
                        CalculateTotal = dtareas.Rows[i]["CalculateTotal"].ToString(),
                        interestmonth = dtareas.Rows[i]["interestmonth"].ToString(),
                        interestYear = dtareas.Rows[i]["interestYear"].ToString(),
                    });
                }
            }
            Model._Re_getRate_Period = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Re_GetinterestnoteDetailsoverid(int id)
        {
            var Model = new AddRe_getRate_Period();

            DataTable dtareas = await con.GetRecord("exec glivebooks.dbo.Re_GetinterestnoteDetailsoverid @id='" + id + "'");
            List<Re_getRate_Period> list = new List<Re_getRate_Period>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new Re_getRate_Period()
                    {
                        id = int.Parse(dtareas.Rows[i]["id"].ToString()),
                        Interestid = int.Parse(dtareas.Rows[i]["Interestid"].ToString()),
                        Bookingid = dtareas.Rows[i]["Bookingid"].ToString(),
                        Buyerwallettranid = dtareas.Rows[i]["Buyerwallettranid"].ToString(),
                        Calculateinterestamount = dtareas.Rows[i]["Calculateinterestamount"].ToString(),
                        Developerwallettranid = dtareas.Rows[i]["Developerwallettranid"].ToString(),
                        Finalamount = dtareas.Rows[i]["Finalamount"].ToString(),
                        Glbpostingtransid = dtareas.Rows[i]["Glbpostingtransid"].ToString(),
                        Interestnoteid = dtareas.Rows[i]["Interestnoteid"].ToString(),
                        Interestperiod = dtareas.Rows[i]["Interestperiod"].ToString(),
                        Posted = dtareas.Rows[i]["Posted"].ToString(),
                        postingdate = dtareas.Rows[i]["postingdate"].ToString(),
                        waivedamount = dtareas.Rows[i]["waivedamount"].ToString(),
                        Createdate = dtareas.Rows[i]["Createdate"].ToString(),
                        interestmonth = dtareas.Rows[i]["interestmonth"].ToString(),
                        interestYear = dtareas.Rows[i]["interestYear"].ToString(),
                        monthtype = dtareas.Rows[i]["monthtype"].ToString()
                    });
                }
            }
            Model._Re_getRate_Period = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> Re_update_InterestDetails(int id, string Bookingid, int Interestid, string Interestperiod, string Interestnoteid, int Posted, decimal Calculateinterestamount, decimal waivedamount, decimal Finalamount, int Buyerwallettranid, int Developerwallettranid, int Glbpostingtransid, int interestmonth, int interestyear)
        {
            string msg = "";
            int i = con.InsertUpdateCommand("exec glivebooks.dbo.Re_update_InterestDetails @id='" + id + "',@Bookingid='" + Bookingid + "',@Interestid='" + Interestid + "',@Interestperiod='" + Interestperiod + "',@Interestnoteid='" + Interestnoteid + "',@Posted='" + Posted + "',@Calculateinterestamount='" + Calculateinterestamount + "',@waivedamount='" + waivedamount + "',@Finalamount='" + Finalamount + "',@Buyerwallettranid='" + Buyerwallettranid + "',@Developerwallettranid='" + Developerwallettranid + "',@Glbpostingtransid='" + Glbpostingtransid + "',@interestmonth='" + interestmonth + "',@interestyear='" + interestyear + "'");
            if (i > 0)
            {
                msg = "success";
            }
            else
            {
                msg = "Error";

            }

            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Re_Getbookingcommissiondetail(string BookingID, string Agency_id)
        {
            var Model = new AddRe_GetCommissionDetail();

            DataTable dtareas = await con.GetRecord("exec glivebooks.dbo.Re_Getbookingcommissiondetail @BookingID='" + BookingID + "'");
            List<Re_GetCommissionDetail> list = new List<Re_GetCommissionDetail>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new Re_GetCommissionDetail()
                    {
                        Basiccomponentid = int.Parse(dtareas.Rows[i]["Basiccomponentid"].ToString()),
                        BasicValue_Component = dtareas.Rows[i]["BasicValue_Component"].ToString(),
                        Value = dtareas.Rows[i]["Value"].ToString()
                    });
                }
            }
            Model._Re_GetCommissionDetail = list;

            DataTable dt = await con.GetRecord("select NCHAR(8377)+' '+easyloandeal_com.dbo.show_amountdiffre(cast(DeveloperBillvalue as numeric(18,0))) as DeveloperBillvalue,format(Bacamedueon,'dd-MMM-yyyy')Bacamedueon,Due from glivebooks.dbo.re_Basicbookingcommissiondetail where BookingID='" + BookingID + "'");
            List<Re_GetCommissionDetailvalue> list1 = new List<Re_GetCommissionDetailvalue>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list1.Add(new Re_GetCommissionDetailvalue()
                    {
                        DeveloperBillvalue = dt.Rows[i]["DeveloperBillvalue"].ToString(),
                        duedate = dt.Rows[i]["Bacamedueon"].ToString(),
                        status = bool.Parse(dt.Rows[i]["Due"].ToString()) == true ? 1 : 0,
                    });
                }
            }
            Model._Re_GetCommissionDetailvalue = list1;

            DataTable dt1 = await con.GetRecord("exec glivebooks.dbo.Re_GetDistributableAmount @BookingID='" + BookingID + "'");
            List<Re_GetDistributableAmount> list2 = new List<Re_GetDistributableAmount>();
            if (dt1.Rows.Count > 0)
            {
                for (int i = 0; i < dt1.Rows.Count; i++)
                {
                    list2.Add(new Re_GetDistributableAmount()
                    {
                        DistributablecommsionPercent = dt1.Rows[i]["DistributablecommsionPercent"].ToString(),
                        Name = dt1.Rows[i]["Name"].ToString(),
                        Distributablecommsionvalue = dt1.Rows[i]["Distributablecommsionvalue"].ToString()
                    });
                }
            }
            Model._Re_GetDistributableAmount = list2;

            DataTable dt2 = await con.GetRecord("exec glivebooks.dbo.showcomm @BookingID='" + BookingID + "',@agency='" + Agency_id + "'");
            List<Re_getCommissionlist> list3 = new List<Re_getCommissionlist>();
            if (dt2.Rows.Count > 0)
            {
                for (int i = 0; i < dt2.Rows.Count; i++)
                {
                    list3.Add(new Re_getCommissionlist()
                    {
                        Slab_Percent = dt2.Rows[i]["Slab_Percent"].ToString(),
                        Agency_name = dt2.Rows[i]["Agency_name"].ToString(),
                        Booked = dt2.Rows[i]["Booked"].ToString(),
                        Bookingid = dt2.Rows[i]["Bookingid"].ToString(),
                        Calculated = dt2.Rows[i]["Calculated"].ToString()
                    });
                }
            }
            Model._Re_getCommissionlist = list3;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> re_caluculatedcommision(string Bookingid)
        {

            string msg = "";
            int i = con.InsertUpdateCommand("exec glivebooks.dbo.re_caluculatedcommision @Bookingid='" + Bookingid + "'");
            if (i > 0)
            {
                msg = "success";
            }
            else
            {
                msg = "Error";

            }

            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> re_updatebuyergroup(string Bookingid, string name)
        {

            string msg = "";
            int i = con.InsertUpdateCommand("exec glivebooks.dbo.re_updatebuyergroup @bookingid='" + Bookingid + "',@name='" + name + "'");
            if (i > 0)
            {
                msg = "success";
            }
            else
            {
                msg = "Error";

            }

            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> re_checkemail(string email)
        {
            int Message = 0;

            DataTable dt = await con.GetRecord("select count(*) from ODE.dbo.user_email where email='" + email + "'");
            if (dt.Rows.Count > 0)
            {
                Message = int.Parse(dt.Rows[0][0].ToString());
            }

            return Json(Message, JsonRequestBehavior.AllowGet);
        }


        public async Task<ActionResult> re_DeleteBooking(string BookingId)
        {
            var Message = "";

            DataTable dt = await con.GetRecord("exec glivebooks.dbo.re_DeleteBooking @BookingId='" + BookingId + "'");
            if (dt.Rows.Count > 0)
            {
                Message = dt.Rows[0]["Message"].ToString();
            }

            return Json(Message, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> Re_Delete_InterestDetails(int id)
        {
            string msg = "";
            int i = con.InsertUpdateCommand("delete FROM glivebooks.[dbo].[re_InterestNote] where Id='" + id + "'");
            if (i > 0)
            {
                msg = "success";
            }
            else
            {
                msg = "Error";

            }

            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Re_Getbookingcount(int Fiid, string BookingID, int schemeid)
        {
            var count = "";

            DataTable dt2 = await con.GetRecord("select count(*) as count from glivebooks.dbo.re_bookingpaymentrecipt where Fiid='" + Fiid + "' and fi_schemeid='" + schemeid + "'  and BookingID='" + BookingID + "'");

            if (dt2.Rows.Count > 0)
            {
                for (int i = 0; i < dt2.Rows.Count; i++)
                {
                    count = dt2.Rows[i]["count"].ToString();

                }
            }

            return Json(count, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Re_Deletebookingloan(int id)
        {
            string msg = "";

            int i = con.InsertUpdateCommand("delete from glivebooks.dbo.re_bookingloanprocessing where id='" + id + "'");
            if (i > 0)
            {
                msg = "success";
            }
            else
            {
                msg = "Error";

            }

            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> re_searchtags_record(int locality_id, string type)
        {
            var Model = new AddRe_searchtags_record();

            DataTable dtareas = await con.GetRecord("exec glivebooks.dbo.re_searchtags_record @locality_id='" + locality_id + "',@type='" + type + "'");
            List<Re_searchtags_record> list = new List<Re_searchtags_record>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new Re_searchtags_record()
                    {
                        district = dtareas.Rows[i]["district"].ToString(),
                        region = dtareas.Rows[i]["region"].ToString(),
                        locality = dtareas.Rows[i]["locality"].ToString()
                    });
                }
            }
            Model._Re_searchtags_record = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public async Task<ActionResult> re_checkrole(string applicantid)
        {
            var Message = "";

            DataTable dt = await con.GetRecord("exec re_checkrole @applicantid='" + applicantid + "'");
            if (dt.Rows.Count > 0)
            {
                Message = dt.Rows[0]["Count"].ToString();
            }

            return Json(Message, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Re_getbuildings(string serach)
        {
            var Model = new AddRe_getbuildings();

            DataTable dtareas = await con.GetRecord("exec re_serachbuilding @serach='" + serach + "'");
            List<Re_getbuildings> list = new List<Re_getbuildings>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new Re_getbuildings()
                    {
                        Building_Id = dtareas.Rows[i]["Building_Id"].ToString(),
                        Building_Name = dtareas.Rows[i]["Building_Name"].ToString(),

                    });
                }
            }
            Model._Re_getbuildings = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> re_Getcompletecommission(string applicantid, string id, string fromdate, string todate, string agency)
        {
            var Model = new Totalcommission();

            DataTable dtareas = await con.GetRecord("exec glivebooks.dbo.re_Getcompletecommission '" + applicantid + "','" + id + "','" + fromdate + "','" + todate + "','" + agency + "'");

            if (dtareas.Rows.Count > 0)
            {

                Model.Directsalesvalue = dtareas.Rows[0]["Directsalesvalue"].ToString();
                Model.Directsalesvaluedue = dtareas.Rows[0]["Directsalesvaluedue"].ToString();
                Model.Directcommission = dtareas.Rows[0]["Directcommission"].ToString();
                Model.Directcommissiondue = dtareas.Rows[0]["Directcommissiondue"].ToString();
                Model.Directunitcount = dtareas.Rows[0]["Directunitcount"].ToString();
                Model.Directunitcountdue = dtareas.Rows[0]["Directunitcountdue"].ToString();
                Model.Networksalesvalue = dtareas.Rows[0]["Networksalesvalue"].ToString();
                Model.Networksalesvaluedue = dtareas.Rows[0]["Networksalesvaluedue"].ToString();
                Model.Networkcommission = dtareas.Rows[0]["Networkcommission"].ToString();
                Model.Networkcommissiondue = dtareas.Rows[0]["Networkcommissiondue"].ToString();
                Model.Netwrokunitcount = dtareas.Rows[0]["Netwrokunitcount"].ToString();
                Model.Netwrokunitcountdue = dtareas.Rows[0]["Netwrokunitcountdue"].ToString();
                Model.Directfee = dtareas.Rows[0]["Directfee"].ToString();
                Model.Netwrokfee = dtareas.Rows[0]["Netwrokfee"].ToString();
                Model.finalcommmission = dtareas.Rows[0]["finalcommmission"].ToString();
                Model.frommonth = dtareas.Rows[0]["frommonth"].ToString();
                Model.tomonth = dtareas.Rows[0]["tomonth"].ToString();
                Model.fromyear = dtareas.Rows[0]["fromyear"].ToString();
                Model.toyear = dtareas.Rows[0]["toyear"].ToString();
            }

            return Json(Model, JsonRequestBehavior.AllowGet);
        }


        public async Task<ActionResult> Re_insertbuyers(string BuyersetId, string Buyertype, string ContactId, string CompanyID, string AuthorizedSignatureid, string Authorizeletter, string Boardresolution, string Operatethroughpoa, string Poaholderid, string Poatype, string SigningOrder, string Relationshipid)
        {
            string msg = "";
            int i = con.InsertUpdateCommand("exec glivebooks.dbo.Re_insertbuyers '" + BuyersetId + "','" + Buyertype + "','" + ContactId + "','" + CompanyID + "','" + AuthorizedSignatureid + "','" + Authorizeletter + "','" + Boardresolution + "','" + Operatethroughpoa + "','" + Poaholderid + "','" + Poatype + "','" + SigningOrder + "','" + Relationshipid + "'");
            if (i > 0)
            {
                msg = "success";
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Re_updatebuyers(string bid, string BuyersetId, string Buyertype, string ContactId, string CompanyID, string AuthorizedSignatureid, string Authorizeletter, string Boardresolution, string Operatethroughpoa, string Poaholderid, string Poatype, string SigningOrder, string Relationshipid)
        {
            string msg = "";
            int i = con.InsertUpdateCommand("exec glivebooks.dbo.Re_updatebuyers '" + bid + "','" + BuyersetId + "','" + Buyertype + "','" + ContactId + "','" + CompanyID + "','" + AuthorizedSignatureid + "','" + Authorizeletter + "','" + Boardresolution + "','" + Operatethroughpoa + "','" + Poaholderid + "','" + Poatype + "','" + SigningOrder + "','" + Relationshipid + "'");
            if (i > 0)
            {
                msg = "success";
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Re_getbuyers(string ID)
        {
            string msg = "";
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.re_buyerinfo '" + ID + "'");
            var obj = new Buyers();
            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    obj = new Buyers()
                    {
                        AuthorizedSignatureid = dt.Rows[0]["AuthorizedSignatureid"].ToString(),
                        Authorizeletter = dt.Rows[0]["Authorizeletter"].ToString(),
                        name = dt.Rows[0]["Name"].ToString(),
                        Boardresolution = dt.Rows[0]["Boardresolution"].ToString(),
                        BuyersetId = dt.Rows[0]["BuyersetId"].ToString(),
                        Buyertype = dt.Rows[0]["Buyertype"].ToString(),
                        CompanyID = dt.Rows[0]["CompanyID"].ToString(),
                        ContactId = dt.Rows[0]["ContactId"].ToString(),
                        Id = int.Parse(dt.Rows[0]["Id"].ToString()),
                        Operatethroughpoa = dt.Rows[0]["Operatethroughpoa"].ToString(),
                        Poaholderid = dt.Rows[0]["Poaholderid"].ToString(),
                        Poatype = dt.Rows[0]["Poatype"].ToString(),
                        Relationshipid = dt.Rows[0]["Relationshipid"].ToString(),
                        SigningOrder = dt.Rows[0]["SigningOrder"].ToString(),
                    };
                }
            }


            return Json(obj, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> re_get_contactinformationoverid(int project_id, string text)
        {
            var Model = new Relationshipdetail();

            DataTable dtareas = await con.GetRecord("exec glivebooks.dbo.re_get_contactinformation @project_id='" + project_id + "',@text='" + text + "'");
            List<Relationships> list = new List<Relationships>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new Relationships()
                    {
                        RelationshipDescription = dtareas.Rows[i]["full_name"].ToString(),
                        RelationshipID = dtareas.Rows[i]["ContactID"].ToString(),
                    });
                }
            }
            Model.RelationshipsList = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> re_get_Regions(string cityid)
        {
            var Model = new AddRe_getregions();

            DataTable dtareas = await con.GetRecord("select region_id,region_name from ode.dbo.config_region  where City_id=" + cityid + " order by region_id");
            List<Re_getregions> list = new List<Re_getregions>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new Re_getregions()
                    {
                        region_id = int.Parse(dtareas.Rows[i]["region_id"].ToString()),
                        region_name = dtareas.Rows[i]["region_name"].ToString(),
                    });
                }
            }
            Model._Re_getregions = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Re_updateCommission(string bookingid, int Due, string Duedate)
        {
            string msg = "";
            int i = con.InsertUpdateCommand("exec glivebooks.dbo.re_updatecommissiondetail '" + bookingid + "','" + Due + "','" + Duedate + "'");
            if (i > 0)
            {
                msg = "success";
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> re_updateoperational_region(string Agency_ID, string Region_Id, string AgencyRegion_ApplicantID)
        {

            string msg = "";

            int i = con.InsertUpdateCommand("exec re_updateoperational_region @Agency_ID='" + Agency_ID + "',@Region_Id='" + Region_Id + "',@AgencyRegion_ApplicantID='" + AgencyRegion_ApplicantID + "' ");
            if (i > 0)
            {
                msg = "success";
            }
            else
            {
                msg = "Error";
            }

            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> re_DeveloperList(string applicant_id)
        {
            var Model = new AddRe_getAgency_Developerlist();

            DataTable dtareas = await con.GetRecord("select Developer_Id,Company_Name from developers where Developer_Id in (select Developer_Id from associates where Associate_id='" + applicant_id + "'  and AssociateFor='Developer')");
            List<Re_getDeveloperlist> list = new List<Re_getDeveloperlist>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new Re_getDeveloperlist()
                    {
                        Developer_Id = int.Parse(dtareas.Rows[i]["Developer_Id"].ToString()),
                        Company_Name = dtareas.Rows[i]["Company_Name"].ToString(),
                    });
                }
            }
            Model._Re_getDeveloperlist = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> re_AgencyList(string applicant_id)
        {
            var Model = new AddRe_getAgency_Developerlist();

            DataTable dtareas = await con.GetRecord("select Agency_id,Agency_Name as Agencyname,Company_ID from agencies t where t.Agency_id in (select Agency_id from associates where Associate_id='" + applicant_id + "')");
            List<Re_getAgencylist> list = new List<Re_getAgencylist>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new Re_getAgencylist()
                    {
                        Agency_id = dtareas.Rows[i]["Agency_id"].ToString(),
                        Agencyname = dtareas.Rows[i]["Agencyname"].ToString(),
                        Company_ID = dtareas.Rows[i]["Company_ID"].ToString(),

                    });
                }
            }
            Model._Re_getAgencylist = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> re_Agencylistbyinvite(string applicant_id)
        {
            var Model = new AddRe_getAgency_Developerlist();

            DataTable dtareas = await con.GetRecord("exec oxyzen_homes.dbo.re_Agencylistbyinvite '" + applicant_id + "'");
            List<Re_getAgencylist> list = new List<Re_getAgencylist>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new Re_getAgencylist()
                    {
                        Agency_id = dtareas.Rows[i]["Agency_id"].ToString(),
                        Agencyname = dtareas.Rows[i]["Agencyname"].ToString(),
                        Company_ID = dtareas.Rows[i]["Company_ID"].ToString(),
                        Contact_ID = dtareas.Rows[i]["Contact_ID"].ToString(),
                        name = dtareas.Rows[i]["name"].ToString(),
                        contactno = dtareas.Rows[i]["contactno"].ToString(),
                    });
                }
            }
            Model._Re_getAgencylist = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> InsertAgencies(int Company_ID, string Contact_Id, string Refered_By_ContactId, int Agency_TypeID, string AgencyStructure, string Date_of_Induction, int Active, int Approved, string Agencyname, string ReferbyAgencyID, string AgencyLogo, int CityId)
        {
            string msg = "";
            DataTable dtareas = await con.GetRecord("exec InsertAgencies @Company_ID='" + Company_ID + "',@Contact_Id='" + Contact_Id + "',@Refered_By_ContactId='" + Refered_By_ContactId + "',@Agency_TypeID='" + Agency_TypeID + "',@AgencyStructure='" + AgencyStructure + "',@Date_of_Induction='" + Date_of_Induction + "',@Active='" + Active + "',@Approved='" + Approved + "',@Agencyname='" + Agencyname + "',@ReferbyAgencyID='" + ReferbyAgencyID + "',@AgencyLogo='" + AgencyLogo + "',@CityId='" + CityId + "'");
            if (dtareas != null)
            {
                if (dtareas.Rows.Count > 0)
                {
                    msg = dtareas.Rows[0][0].ToString();
                }
            }
            else
            {
                msg = "Error";
            }

            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> InsertAssociates(string AssociateFor, int Developer_Id, string Agency_ID, string Associate_ID, int Active, int Week_Off, string Timing_From, string Timing_To, int RoleID)
        {
            string msg = "";
            int i = con.InsertUpdateCommand("exec [InsertAssociates] @AssociateFor='" + AssociateFor + "',@Developer_Id='" + Developer_Id + "',@Agency_ID='" + Agency_ID + "',@Associate_ID='" + Associate_ID + "',@Active='" + Active + "',@Week_Off='" + Week_Off + "',@Timing_From='" + Timing_From + "',@Timing_To='" + Timing_To + "',@RoleID='" + RoleID + "' ");
            if (i > 0)
            {
                msg = "success";
            }
            else
            {
                msg = "Error";
            }

            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> re_AgencyTypeList()
        {
            var Model = new AddRe_getAgency_Developerlist();

            DataTable dtareas = await con.GetRecord("select Agency_TypeID,Sort_Code,Agency_Type_Description from Agency_Type");
            List<Re_getAgencytypelist> list = new List<Re_getAgencytypelist>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new Re_getAgencytypelist()
                    {
                        Agency_TypeID = int.Parse(dtareas.Rows[i]["Agency_TypeID"].ToString()),
                        Sort_Code = dtareas.Rows[i]["Sort_Code"].ToString(),
                        Agency_Type_Description = dtareas.Rows[i]["Agency_Type_Description"].ToString(),
                    });
                }
            }
            Model._Re_getAgencytypelist = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> re_checkmobile(string Mobile)
        {
            var Model = new AddRe_getAgency_Developerlist();

            DataTable dtareas = await con.GetRecord("exec ode.dbo.re_checkmobile @Mobile='" + Mobile + "'");
            List<Re_Check_mobile> list = new List<Re_Check_mobile>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new Re_Check_mobile()
                    {
                        applicant_id = dtareas.Rows[i]["applicant_id"].ToString(),
                        mobile_no = dtareas.Rows[i]["mobile_no"].ToString(),
                        Agency_ID = dtareas.Rows[i]["Agency_ID"].ToString(),
                        AssociateFor = dtareas.Rows[i]["AssociateFor"].ToString(),
                        Company_ID = dtareas.Rows[i]["Company_ID"].ToString(),
                        name = dtareas.Rows[i]["name"].ToString(),
                        associatename = dtareas.Rows[i]["associatename"].ToString()
                    });
                }
            }
            Model._Re_Check_mobile = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> check_mobileverified(string applicant_id)
        {
            var Model = new AddRe_getAgency_Developerlist();

            DataTable dtareas = await con.GetRecord("exec ode.dbo.check_mobileverified @applicant_id='" + applicant_id + "'");
            List<Re_Check_mobile> list = new List<Re_Check_mobile>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new Re_Check_mobile()
                    {
                        isverified = dtareas.Rows[i]["isverified"].ToString(),
                    });
                }
            }
            Model._Re_Check_mobile = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> re_GetAgency_RegionList(string applicant_id)
        {
            var Model = new AddGet_AgencyRegionList();

            DataTable dt = await con.GetRecord("select Operational_Region_Id,Agency_ID,isnull((select region_name from ode.dbo.config_region  rr where rr.Region_Id=org.Region_Id),'')as region_name,Region_Id, isnull(Locality_id, '') as Locality_id, AgencyRegion_ApplicantID from Operational_Region org where AgencyRegion_ApplicantID ='" + applicant_id + "'");
            List<Get_AgencyRegionList> list = new List<Get_AgencyRegionList>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Get_AgencyRegionList()
                    {
                        AgencyRegion_ApplicantID = dt.Rows[i]["AgencyRegion_ApplicantID"].ToString(),
                        Agency_ID = dt.Rows[i]["Agency_ID"].ToString(),
                        region_name = dt.Rows[i]["region_name"].ToString(),
                        Locality_id = int.Parse(dt.Rows[i]["Locality_id"].ToString()),
                        Operational_Region_Id = int.Parse(dt.Rows[i]["Operational_Region_Id"].ToString()),
                        Region_Id = int.Parse(dt.Rows[i]["Region_Id"].ToString()),
                    });
                }
            }
            Model._Get_AgencyRegionList = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> invert_Agency_invites(string Agency_ID, string fname, string full_name, string email, string mobile_country_code, string mobile, string mail)
        {
            MailMessage mailmsg = new MailMessage();

            string applicant_id = "";
            string bodymsg = "";
            string msg = "";
            DataTable dt = await con.GetRecord("exec ode.dbo.[insertinvite] @fname='" + fname + "',@full_name='" + full_name + "',@email='" + email + "',@mobile_country_code='" + mobile_country_code + "',@mobile='" + mobile + "',@mail='" + mail + "'");
            if (dt.Rows.Count > 0)
            {
                applicant_id = dt.Rows[0]["myname"].ToString();

                //DataTable dts = await con.GetRecord("select * from agency_invites where invitedcontactId='" + applicant_id + "'");
                //if (dts.Rows.Count == 0)
                //{
                int i = con.InsertUpdateCommand("exec [invert_Agency_invites] @Agency_ID='" + Agency_ID + "',@InvitedContactID='" + applicant_id + "'");
                if (i > 0)
                {
                    msg = "1";
                }
                else
                {
                    msg = "0";
                }
                if (email != null && email != "" && full_name != null && full_name != "" && msg == "1")
                {
                    bodymsg = @"<body>
                          <table width = '600px' border = '0' cellspacing = '0' cellpadding = '0'><tr><td>
                          <h5 style = 'margin: 5px 10px 0px 10px;font-size: 14px;color: #000;line-height: 18px;font-family: Helvetica, Arial, sans-serif; font-weight: normal;'> Dear,</h5>
                          <h5 style = 'margin: 2px 10px 10px 10px; font-size: 14px;color: #000;line-height: 18px;font-family: Helvetica, Arial, sans-serif; font-weight: normal;'> Your Friend <b>" + full_name + @"</b> has invited you to join the OXYZEN.NET, a real estate network for sales and marketing of all types of real estate projects, properties, rentals.</h5>
                          </td>
                          </tr>
                          <tr>
                          <td>
                          <p style = 'margin:10px; line-height:20px; font-family:Helvetica, Arial, sans-serif; font-size:14px; color:#333'>You may please click here to download the app and join OXYZEN.NET.</p>
                          <p style = 'margin:10px; line-height:20px; font-family:Helvetica, Arial, sans-serif; font-size:14px; color:#333'>You may please download terms and condition and learn more about OXYZEN.NET by visiting this page :</p>
                          </td>
                          </tr>
                          <tr>
                          <td>
                          <p style = 'margin:10px; line-height:20px; font-family:Helvetica, Arial, sans-serif; font-size:14px; color:#333'>www.oxyzenhomes.com/OXYZEN.NET</p>                          
                          </td>
                          </tr>
                          <tr>
                          <td>
                          <p style = 'margin:10px; line-height:20px; font-family:Helvetica, Arial, sans-serif; font-size:14px; color:#333'>Wishing you all the best in your endeavour and we will provide full support.</p>                          
                          </td>
                          </tr>
                          <tr>
                          <td>
                          <p style = 'margin:28px 10px 10px 10px; line-height:20px; font-family:Helvetica, Arial, sans-serif; font-size:14px; color:#333'> Regards<br/>OXYZEN.NET</p>
                          </td>
                          </tr>
                          </table>
                          <br/><br/></body>";

                    try
                    {
                        mailmsg.From = new MailAddress("support@oxyzen.net");
                        mailmsg.To.Add(email);
                        mailmsg.CC.Add("nirdosh@inventive.in");
                        mailmsg.Subject = "Invitation Letter";
                        mailmsg.Body = bodymsg;
                        //mailmsg.Attachments.Add(new Attachment(pdfStream, attchsubject));
                        mailmsg.IsBodyHtml = true;
                        mailmsg.Priority = MailPriority.High;
                        SmtpClient smtp = new SmtpClient();
                        smtp.Host = "172.31.7.167"; //Host name
                        smtp.Port = 2525;
                        smtp.Credentials = new System.Net.NetworkCredential
                         ("contact@easyloandeals.com", "server123!@#");
                        smtp.Send(mailmsg);
                    }
                    catch (Exception)
                    {
                        throw;
                    }

                }
            }

            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Get_Agency_invites(string Agency_ID)
        {
            var Model = new AddGet_AgencyRegionList();

            DataTable dt = await con.GetRecord("exec Get_Agency_invites @Agency_ID='" + Agency_ID + "'");
            List<Get_Agency_invites> list = new List<Get_Agency_invites>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Get_Agency_invites()
                    {
                        Agency_Name = dt.Rows[i]["Agency_Name"].ToString(),
                        InviteStatus = dt.Rows[i]["InviteStatus"].ToString(),
                        JoiningDate = dt.Rows[i]["JoiningDate"].ToString(),
                        mobile = dt.Rows[i]["mobile"].ToString(),
                        email = dt.Rows[i]["email"].ToString(),
                        full_name = dt.Rows[i]["full_name"].ToString(),
                        Invite_Date = dt.Rows[i]["Invite_Date"].ToString(),
                        join_Agency = dt.Rows[i]["join_Agency"].ToString(),
                        AutoID = dt.Rows[i]["AutoID"].ToString(),
                    });
                }
            }
            Model._Get_Agency_invites = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Delete_Agency_invites(string AutoID)
        {
            string msg = "";

            int i = con.InsertUpdateCommand("delete from [dbo].[Agency_Invites] where AutoID='" + AutoID + "'");
            if (i > 0)
            {
                msg = "success";
            }
            else
            {
                msg = "Error";
            }

            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> invert_Agency_Region(string Agency_ID, int Region_Id)
        {
            string msg = "";

            int i = con.InsertUpdateCommand("delete from operational_region where Agency_ID='" + Agency_ID + "' and Region_Id='" + Region_Id + "'");
            if (i > 0)
            {
                msg = "success";
            }
            else
            {
                msg = "Error";
            }


            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> insert_re_DemandLetterDetails(string BookingId, string Demandletterdate, int Paymentstageid, int Frompaymentschedule, int Topaymentschedule, string Amount, string prebalance, string Interest, string Total, int Generatedpdf, string Demandto)
        {
            string msg = "";

            int i = con.InsertUpdateCommand("exec glivebooks.dbo.insert_re_DemandLetterDetails '" + BookingId + "','" + Demandletterdate + "','" + Paymentstageid + "','" + Frompaymentschedule + "','" + Topaymentschedule + "','" + Amount.Replace(",", "").Replace(" ", "") + "','" + prebalance + "','" + Interest + "','" + Total.Replace(",", "").Replace(" ", "") + "','" + Generatedpdf + "','" + Demandto + "'");
            if (i > 0)
            {
                msg = "success";
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> re_getdemandletter(string BookingId)
        {
            var Model = new Get_demandletterList();

            DataTable dt = await con.GetRecord("exec glivebooks.dbo.re_getdemandletter '" + BookingId + "'");
            List<Get_demandletter> list = new List<Get_demandletter>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Get_demandletter()
                    {
                        Amount = dt.Rows[i]["Amount"].ToString(),
                        BookingId = dt.Rows[i]["BookingId"].ToString(),
                        Currency = dt.Rows[i]["Currency"].ToString(),
                        Demandletterdate = dt.Rows[i]["Demandletterdate"].ToString(),
                        Demandletterid = dt.Rows[i]["Demandletterid"].ToString(),
                        Demandto = dt.Rows[i]["Demandto"].ToString(),
                        Frompaymentschedule = dt.Rows[i]["Frompaymentschedule"].ToString(),
                        FrompaymentscheduleId = dt.Rows[i]["FrompaymentscheduleId"].ToString(),
                        Interest = dt.Rows[i]["Interest"].ToString(),
                        Paymentstageid = dt.Rows[i]["Paymentstageid"].ToString(),
                        Paymentstagename = dt.Rows[i]["Paymentstagename"].ToString(),
                        prebalance = dt.Rows[i]["prebalance"].ToString(),
                        Topaymentschedule = dt.Rows[i]["Topaymentschedule"].ToString(),
                        TopaymentscheduleId = dt.Rows[i]["TopaymentscheduleId"].ToString(),
                        Total = dt.Rows[i]["Total"].ToString(),
                        ID = int.Parse(dt.Rows[i]["ID"].ToString()),
                        Demandslab = dt.Rows[i]["Demandslab"].ToString(),

                    });
                }
            }
            Model._Get_demandletterList = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> get_invite_id_mobile(string InvitedContactID)
        {
            var Model = new AddGet_AgencyRegionList();

            DataTable dt = await con.GetRecord("exec get_invite_id_mobile @InvitedContactID='" + InvitedContactID + "'");
            List<Get_Agency_invites> list = new List<Get_Agency_invites>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Get_Agency_invites()
                    {
                        mobile = dt.Rows[i]["mobile"].ToString(),
                        Agency_ID = dt.Rows[i]["Agency_ID"].ToString(),
                        Contact_ID = dt.Rows[i]["Contact_ID"].ToString(),
                        full_name = dt.Rows[i]["full_name"].ToString(),
                        Company_ID = dt.Rows[i]["Company_ID"].ToString(),
                    });
                }
            }
            Model._Get_Agency_invites = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> get_TopPaymentSchedule(string BookingId, int Paymentstageid)
        {
            var Topaymentschedule = "0";
            DataTable dt = await con.GetRecord("select max(Topaymentschedule) as Topaymentschedule from glivebooks.dbo.re_DemandLetterDetails where BookingId='" + BookingId + "' and Paymentstageid='" + Paymentstageid + "'");

            if (dt.Rows.Count > 0)
            {
                Topaymentschedule = dt.Rows[0]["Topaymentschedule"].ToString();
            }


            return Json(Topaymentschedule, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Delete_re_DemandLetterDetails(int ID)
        {
            string msg = "";

            int i = con.InsertUpdateCommand("delete from glivebooks.dbo.[re_DemandLetterDetails] where ID='" + ID + "'");
            if (i > 0)
            {
                msg = "success";
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> re_Get_DemandLetterDetails(int ID)
        {
            var Model = new Get_demandletterList();

            DataTable dt = await con.GetRecord("select * from glivebooks.dbo.[re_DemandLetterDetails] where ID='" + ID + "'");
            List<Get_demandletter> list = new List<Get_demandletter>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Get_demandletter()
                    {
                        Amount = dt.Rows[i]["Amount"].ToString(),
                        BookingId = dt.Rows[i]["BookingId"].ToString(),
                        Currency = dt.Rows[i]["Currency"].ToString(),
                        Demandletterdate = dt.Rows[i]["Demandletterdate"].ToString(),
                        Demandletterid = dt.Rows[i]["Demandletterid"].ToString(),
                        Demandto = dt.Rows[i]["Demandto"].ToString(),
                        Frompaymentschedule = dt.Rows[i]["Frompaymentschedule"].ToString(),
                        Interest = dt.Rows[i]["Interest"].ToString(),
                        Paymentstageid = dt.Rows[i]["Paymentstageid"].ToString(),
                        prebalance = dt.Rows[i]["prebalance"].ToString(),
                        Topaymentschedule = dt.Rows[i]["Topaymentschedule"].ToString(),
                        Total = dt.Rows[i]["Total"].ToString(),
                        Generatedpdf = dt.Rows[i]["Generatedpdf"].ToString(),
                        ID = int.Parse(dt.Rows[i]["ID"].ToString()),
                    });
                }
            }
            Model._Get_demandletterList = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Update_re_DemandLetterDetails(int ID, string BookingId, string Demandletterid, string Demandletterdate, int Paymentstageid, int Frompaymentschedule, int Topaymentschedule, string Currency, decimal Amount, decimal prebalance, decimal Interest, decimal Total, int Generatedpdf, string Demandto)
        {
            string msg = "";

            int i = con.InsertUpdateCommand("exec glivebooks.dbo.Update_re_DemandLetterDetails @ID='" + ID + "',@BookingId='" + BookingId + "',@Demandletterid='" + Demandletterid + "',@Demandletterdate='" + Demandletterdate + "',@Paymentstageid='" + Paymentstageid + "',@Frompaymentschedule='" + Frompaymentschedule + "',@Topaymentschedule='" + Topaymentschedule + "',@Currency='" + Currency + "',@Amount='" + Amount + "',@prebalance='" + prebalance + "',@Interest='" + Interest + "',@Total='" + Total + "',@Generatedpdf='" + Generatedpdf + "',@Demandto='" + Demandto + "'");
            if (i > 0)
            {
                msg = "success";
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> re_Get_Registration_Detail(string Bookingid)
        {
            var Model = new AddRegistration_Detail();

            DataTable dt = await con.GetRecord("select * from glivebooks.dbo.re_Registrationdetail where Bookingid='" + Bookingid + "'");
            List<Registration_Detail> list = new List<Registration_Detail>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Registration_Detail()
                    {
                        Bookingid = dt.Rows[i]["Bookingid"].ToString(),
                        Description = dt.Rows[i]["Description"].ToString(),
                        Registerationauthority = dt.Rows[i]["Registerationauthority"].ToString(),
                        Registrationdate = dt.Rows[i]["Registrationdate"].ToString(),
                        Registrationnumber = dt.Rows[i]["Registrationnumber"].ToString(),
                        Registrationoffice = dt.Rows[i]["Registrationoffice"].ToString(),
                        ID = dt.Rows[i]["ID"].ToString(),
                    });
                }
            }
            Model._Registration_Detail = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Insert_Registration_Detail(string Bookingid, string Registrationdate, string Registrationnumber, string Registerationauthority, string Registrationoffice, string Description)
        {
            string msg = "";

            int i = con.InsertUpdateCommand("exec glivebooks.dbo.Insert_re_Registrationdetail @BookingId='" + Bookingid + "',@Registrationdate='" + Registrationdate + "',@Registrationnumber='" + Registrationnumber + "',@Registerationauthority='" + Registerationauthority + "',@Registrationoffice='" + Registrationoffice + "',@Description='" + Description + "'");
            if (i > 0)
            {
                msg = "success";
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Update_re_Registrationdetail(string Bookingid, string Registrationdate, string Registrationnumber, string Registerationauthority, string Registrationoffice, string Description)
        {
            string msg = "";

            int i = con.InsertUpdateCommand("exec glivebooks.dbo.Update_re_Registrationdetail @BookingId='" + Bookingid + "',@Registrationdate='" + Registrationdate + "',@Registrationnumber='" + Registrationnumber + "',@Registerationauthority='" + Registerationauthority + "',@Registrationoffice='" + Registrationoffice + "',@Description='" + Description + "'");
            if (i > 0)
            {
                msg = "success";
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> ShowAgencyDownline(string Agency_id)
        {
            var Model = new AddShowAgencyDownline();

            DataTable dt = await con.GetRecord("exec ShowAgencyDownline @agencyid='" + Agency_id + "'");
            List<ShowAgencyDownline> list = new List<ShowAgencyDownline>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new ShowAgencyDownline()
                    {
                        Agency_ID = dt.Rows[i]["Agency_ID"].ToString(),
                        Icon = dt.Rows[i]["Icon"].ToString(),
                        MenuName = dt.Rows[i]["MenuName"].ToString(),
                        MenuNumber = dt.Rows[i]["MenuNumber"].ToString(),
                        ParentNumber = dt.Rows[i]["ParentNumber"].ToString(),
                        Uri = dt.Rows[i]["Uri"].ToString(),
                    });
                }
            }
            Model._ShowAgencyDownline = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> get_BuildingUnitcount(int project_id, string Building_id, string wingid, string floorid, string config, string view, string direction, string type)
        {
            var Model = new AddBuildingcount();

            DataTable dtareas = await con.GetRecord("exec Building_Master '" + project_id + "','" + Building_id + "','" + wingid + "','" + floorid + "','" + config + "','" + view + "','" + direction + "','" + type + "'");
            List<Buildingcount> list = new List<Buildingcount>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new Buildingcount()
                    {
                        Building_Id = dtareas.Rows[i]["Building_Id"].ToString(),
                        Available = dtareas.Rows[i]["Available"].ToString(),
                        Booked = dtareas.Rows[i]["Booked"].ToString(),
                        Building_Name = dtareas.Rows[i]["Building_Name"].ToString(),
                        Total = dtareas.Rows[i]["Total"].ToString(),
                    });
                }
            }
            Model._Buildingcount = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }


        public async Task<ActionResult> getunitcount(int project_id, string Building_id, string wingid, string floorid, string config, string view, string direction, string type)
        {
            var Model = new AddBuildingcount();

            DataTable dtareas = await con.GetRecord("exec wing_Master '" + project_id + "','" + Building_id + "','" + wingid + "','" + floorid + "','" + config + "','" + view + "','" + direction + "','" + type + "'");
            List<Buildingcount> list = new List<Buildingcount>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new Buildingcount()
                    {
                        Building_Id = dtareas.Rows[i]["Building_Id"].ToString(),
                        Available = dtareas.Rows[i]["Available"].ToString(),
                        Booked = dtareas.Rows[i]["Booked"].ToString(),
                        Building_Name = dtareas.Rows[i]["Building_Name"].ToString(),
                        Total = dtareas.Rows[i]["Total"].ToString(),
                    });
                }
            }
            Model._Buildingcount = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }


        public async Task<ActionResult> get_floorunit(int project_id, string Building_id, string wingid, string floorid, string config, string view, string direction, string type)
        {
            var Model = new AddBuildingcount();

            DataTable dtareas = await con.GetRecord("exec floor_Master '" + project_id + "','" + Building_id + "','" + wingid + "','" + floorid + "','" + config + "','" + view + "','" + direction + "','" + type + "'");
            List<Buildingcount> list = new List<Buildingcount>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new Buildingcount()
                    {
                        Floor_LayoutID = dtareas.Rows[i]["Building_Id"].ToString(),
                        Available = dtareas.Rows[i]["Available"].ToString(),
                        Booked = dtareas.Rows[i]["Booked"].ToString(),
                        Building_Name = dtareas.Rows[i]["Building_Name"].ToString(),
                        Total = dtareas.Rows[i]["Total"].ToString(),
                        Building_Id = Building_id.ToString(),
                        Wing_ID = wingid.ToString(),

                    });
                }
            }
            Model._Buildingcount = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> get_building_Detail(int project_id, string building_id, string wingid, string floorid, string config, string view, string direction, string type)
        {
            var Model = new AddBuildingcount();

            DataTable dtareas = await con.GetRecord("exec building_Detail '" + project_id + "','" + building_id + "','" + wingid + "','" + floorid + "','" + config + "','" + view + "','" + direction + "','" + type + "'");
            List<Buildingcount> list = new List<Buildingcount>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new Buildingcount()
                    {
                        Building_Id = dtareas.Rows[i]["Building_Id"].ToString(),
                        area = dtareas.Rows[i]["area"].ToString(),
                        AreaUnit = dtareas.Rows[i]["AreaUnit"].ToString(),
                        carpet_area = dtareas.Rows[i]["carpet_area"].ToString(),
                        plc_areaunit = dtareas.Rows[i]["plc_areaunit"].ToString(),
                        salable_area = dtareas.Rows[i]["salable_area"].ToString(),
                        EntryDirectionText = dtareas.Rows[i]["EntryDirectionText"].ToString(),
                        CARPET_AREA_RERA = dtareas.Rows[i]["CARPET_AREA_RERA"].ToString(),
                        Entry_Direction = dtareas.Rows[i]["Entry_Direction"].ToString(),
                        floor_layout_name = dtareas.Rows[i]["floor_layout_name"].ToString(),
                        Unit_id1_area = dtareas.Rows[i]["Unit_id1_area"].ToString(),
                        FloorNumber = dtareas.Rows[i]["FloorNumber"].ToString(),
                        Floor_LayoutID = dtareas.Rows[i]["Floor_LayoutID"].ToString(),
                        Basic_Config_Name = dtareas.Rows[i]["Basic_Config_Name"].ToString(),
                        HousingUnit_ConfigID = dtareas.Rows[i]["HousingUnit_ConfigID"].ToString(),
                        Currency = dtareas.Rows[i]["Currency"].ToString(),
                        Inventory_ID = dtareas.Rows[i]["Inventory_ID"].ToString(),
                        Generate_Unit_Name = dtareas.Rows[i]["Generate_Unit_Name"].ToString(),
                        Project_ID = dtareas.Rows[i]["Project_ID"].ToString(),
                        OverallPlCValue = dtareas.Rows[i]["OverallPlCValue"].ToString(),
                        Unit_Code = dtareas.Rows[i]["Unit_Code"].ToString(),
                        Project_Config_Id = dtareas.Rows[i]["Project_Config_Id"].ToString(),
                        UnitStatus_ColorCode = dtareas.Rows[i]["UnitStatus_ColorCode"].ToString(),
                        ViewText = dtareas.Rows[i]["ViewText"].ToString(),
                        wing_name = dtareas.Rows[i]["wing_name"].ToString(),
                        Wing_ID = dtareas.Rows[i]["Wing_ID"].ToString(),
                        ExtensionArea = dtareas.Rows[i]["ExtensionArea"].ToString(),
                        basicamount = dtareas.Rows[i]["basicamount"].ToString(),
                        Usablearea = dtareas.Rows[i]["Usablearea"].ToString(),
                        Total_Value = dtareas.Rows[i]["Total_Value"].ToString(),

                    });
                }
            }
            Model._Buildingcount = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Getwing_name(string Project_id)
        {
            var Model = new AddRe_getAgency_Developerlist();

            DataTable dtareas = await con.GetRecord("select distinct Wing_Name from oxyzen_homes.dbo.Wings where project_id='" + Project_id + "'");
            List<Re_Check_mobile> list = new List<Re_Check_mobile>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new Re_Check_mobile()
                    {
                        isverified = dtareas.Rows[i]["Wing_Name"].ToString(),
                    });
                }
            }
            Model._Re_Check_mobile = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> Getentrydirection(string Project_id)
        {
            var Model = new AddRe_getAgency_Developerlist();

            DataTable dtareas = await con.GetRecord("select distinct EntryDirectionText from oxyzen_homes.dbo.inventory where Project_id='" + Project_id + "'");
            List<Re_Check_mobile> list = new List<Re_Check_mobile>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new Re_Check_mobile()
                    {
                        isverified = dtareas.Rows[i]["EntryDirectionText"].ToString(),
                    });
                }
            }
            Model._Re_Check_mobile = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> GetViewtext(string Project_id)
        {
            var Model = new AddRe_getAgency_Developerlist();

            DataTable dtareas = await con.GetRecord("select distinct ViewText from oxyzen_homes.dbo.inventory where Project_id='" + Project_id + "'");
            List<Re_Check_mobile> list = new List<Re_Check_mobile>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new Re_Check_mobile()
                    {
                        isverified = dtareas.Rows[i]["ViewText"].ToString(),
                    });
                }
            }
            Model._Re_Check_mobile = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> GetFloornumber(string Project_id)
        {
            var Model = new AddRe_getAgency_Developerlist();

            DataTable dtareas = await con.GetRecord("select distinct FloorNumber from oxyzen_homes.dbo.inventory where Project_id='" + Project_id + "'");
            List<Re_Check_mobile> list = new List<Re_Check_mobile>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new Re_Check_mobile()
                    {
                        isverified = dtareas.Rows[i]["FloorNumber"].ToString(),
                    });
                }
            }
            Model._Re_Check_mobile = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> Getconfiguration_name(string Project_id)
        {
            var Model = new AddRe_getAgency_Developerlist();

            DataTable dtareas = await con.GetRecord("select distinct Basic_Config_Name from ode.dbo.Housing_Unit_Configurations");
            List<Re_Check_mobile> list = new List<Re_Check_mobile>();
            if (dtareas.Rows.Count > 0)
            {
                for (int i = 0; i < dtareas.Rows.Count; i++)
                {
                    list.Add(new Re_Check_mobile()
                    {
                        isverified = dtareas.Rows[i]["Basic_Config_Name"].ToString(),
                    });
                }
            }
            Model._Re_Check_mobile = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Crm_AvailabilityProjects(string applicant_id, string Developer_id, string Agency_id)
        {
            AddLeadManual _AddLeadManual = new AddLeadManual();
            List<ProjectsList> ac = new List<ProjectsList>();
            DataTable dt = await con.GetRecord("exec GetassociateProject '" + applicant_id + "','" + Developer_id + "','" + Agency_id + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ac.Add(new ProjectsList()
                    {
                        project_id = int.Parse(dt.Rows[i]["project_id"].ToString()),
                        name = dt.Rows[i]["name"].ToString()
                    });
                }
            }
            _AddLeadManual._ProjectsList = ac;
            return Json(_AddLeadManual, JsonRequestBehavior.AllowGet);
        }


        public async Task<ActionResult> crm_loandetail(string Loanid)
        {
            LoanDetail _AddLoanDetail = new LoanDetail();

            DataTable dt = await con.GetRecord("select * from glivebooks.dbo.re_bookingloanprocessing where ID='" + Loanid + "'");
            if (dt.Rows.Count > 0)
            {

                _AddLoanDetail = new LoanDetail()
                {
                    ID = int.Parse(dt.Rows[0]["ID"].ToString()),
                    Bookingid = dt.Rows[0]["Bookingid"].ToString(),
                    Fiid = int.Parse(dt.Rows[0]["Fiid"].ToString()),
                    Interesttype = int.Parse(dt.Rows[0]["Interesttype"].ToString()),
                    Fischemeid = int.Parse(dt.Rows[0]["Fischemeid"].ToString()),
                    Interestrate = dt.Rows[0]["Interestrate"].ToString() != null ? decimal.Parse(dt.Rows[0]["Interestrate"].ToString()) : 0,
                    ApplicationId = dt.Rows[0]["ApplicationId"].ToString(),
                    Application_Detail_Id = dt.Rows[0]["Application_Detail_Id"].ToString(),
                    Downpayment = dt.Rows[0]["Downpayment"].ToString() != null ? decimal.Parse(dt.Rows[0]["Downpayment"].ToString()) : 0,
                    AppliedLoanAmount = dt.Rows[0]["AppliedLoanAmount"].ToString() != null ? decimal.Parse(dt.Rows[0]["AppliedLoanAmount"].ToString()) : 0,
                    ApprovedLoanAmount = dt.Rows[0]["ApprovedLoanAmount"].ToString() != null ? decimal.Parse(dt.Rows[0]["ApprovedLoanAmount"].ToString()) : 0,
                    BuyerAccepted = dt.Rows[0]["BuyerAccepted"].ToString() != null ? dt.Rows[0]["BuyerAccepted"].ToString().Equals("True") ? 1 : 0 : 0,
                    Loanprocessing = dt.Rows[0]["Loanprocessing"].ToString() != null ? dt.Rows[0]["Loanprocessing"].ToString().Equals("True") ? 1 : 0 : 0,
                    Loanagreementsigndate = dt.Rows[0]["Loanagreementsigndate"].ToString() != null ? dt.Rows[0]["Loanagreementsigndate"].ToString() : "",
                    Loanagreementno = dt.Rows[0]["Loanagreementno"].ToString() != null ? int.Parse(dt.Rows[0]["Loanagreementno"].ToString()) : 0,
                };

            }

            return Json(_AddLoanDetail, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Re_CreateBookingAcceptQuote(string LeadThreadID, string WebsiteID, string CRM_InventoryID, string QuotationRevisionNumber)
        {
            var Model = new Relationshipdetail();

            string msg = "";
            int i = con.InsertUpdateCommand("exec glivebooks.dbo.[Re_CreateBookingAcceptQuote] '" + LeadThreadID + "','" + WebsiteID + "','" + CRM_InventoryID + "','" + QuotationRevisionNumber + "'");
            if (i > 0)
            {
                msg = "success";
            }
            else
            {
                msg = "Error";

            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Crm_getPaymentUrl(string PaymentID)
        {
            string paymenturl = "";
            DataTable dt = await con.GetRecord("select PaymentID, PaymentURL from glivebooks.dbo.payment_url where PaymentID='" + PaymentID + "'");
            if (dt.Rows.Count > 0)
            {
                paymenturl = dt.Rows[0]["PaymentURL"].ToString();

            }

            return Json(paymenturl, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Show_DistrictNameoverCountry(string country_id)
        {
            AddShow_DistrictNames _AddShow_DistrictNames = new AddShow_DistrictNames();
            List<Show_DistrictNames> list = new List<Show_DistrictNames>();
            DataTable dt = await con.GetRecord("select country_id,district_name,district_id,state_id from ode.dbo.district where country_id='" + country_id + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Show_DistrictNames()
                    {
                        district_Name = dt.Rows[i]["district_Name"].ToString(),
                        district_id = int.Parse(dt.Rows[i]["district_id"].ToString()),
                        country_id = int.Parse(dt.Rows[i]["country_id"].ToString()),
                        State_id = int.Parse(dt.Rows[i]["State_id"].ToString())
                    });
                }
            }
            _AddShow_DistrictNames._Show_DistrictNames = list;

            return Json(_AddShow_DistrictNames, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Get_networkagencycommission(string agencyid, string id, string fromdate, string todate)
        {
            Get_networkagencycommission model = new Get_networkagencycommission();
            List<networkagencycommission> list = new List<networkagencycommission>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.Get_networkagencycommission @agencyid='" + agencyid + "',@id='" + id + "',@fromdata='" + fromdate + "',@todata='" + todate + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new networkagencycommission()
                    {
                        Agencyid = dt.Rows[i]["Agencyid"].ToString(),
                        agencycount = int.Parse(dt.Rows[i]["agencycount"].ToString()),
                        Agency_name = dt.Rows[i]["Agency_name"].ToString(),
                        Payblecommission = dt.Rows[i]["Payblecommission"].ToString(),
                        frommonth = dt.Rows[i]["frommonth"].ToString(),
                        tomonth = dt.Rows[i]["tomonth"].ToString(),
                        fromyear = dt.Rows[i]["fromyear"].ToString(),
                        toyear = dt.Rows[i]["toyear"].ToString(),
                    });
                }
            }
            model._networkagencycommission = list;

            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Get_Agency_RERADetail(string Agency_ID)
        {
            var model = new Get_AgencyRERA_Detail();
            List<AgencyRERA_Detail> list = new List<AgencyRERA_Detail>();
            DataTable dt = await con.GetRecord("exec Get_Agency_RERADetail '" + Agency_ID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new AgencyRERA_Detail()
                    {
                        RERAState_Name = dt.Rows[i]["RERAState_Name"].ToString(),
                        RegistrationDate = dt.Rows[i]["RegistrationDate"].ToString(),
                        ReraRegistrationNumber = dt.Rows[i]["ReraRegistrationNumber"].ToString(),
                        Validupto = dt.Rows[i]["Validupto"].ToString()
                    });
                }
            }

            model._AgencyRERA_Detail = list;

            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Get_AgencyMemebershipDetail(string Agency_ID)
        {
            var model = new Get_AgencyRERA_Detail();
            List<AgencyRERA_Detail> list = new List<AgencyRERA_Detail>();
            DataTable dt = await con.GetRecord("exec showAgencyAssociationdetails_Agency '" + Agency_ID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new AgencyRERA_Detail()
                    {
                        AssociationShortName = dt.Rows[i]["AssociationShortName"].ToString(),
                        MemberDesignationDescription = dt.Rows[i]["MemberDesignationDescription"].ToString(),
                        MemberTypeDescription = dt.Rows[i]["MemberTypeDescription"].ToString(),
                        Since = dt.Rows[i]["Since"].ToString()
                    });
                }
            }

            model._AgencyRERA_Detail = list;

            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> RE_ShowBillAgencyID(string Agency_ID)
        {
            var model = new Get_AgencyRERA_Detail();
            List<AgencyRERA_Detail> list = new List<AgencyRERA_Detail>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.RE_ShowBillAgencyID '" + Agency_ID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new AgencyRERA_Detail()
                    {
                        BillNumber = dt.Rows[i]["BillNumber"].ToString(),
                        Billamount = dt.Rows[i]["Billamount"].ToString(),
                        BillDateTime = dt.Rows[i]["BillDateTime"].ToString(),
                        gst = dt.Rows[i]["gst"].ToString(),
                        Company_Name = dt.Rows[i]["Company_Name"].ToString(),
                        Totalamount = dt.Rows[i]["Totalamount"].ToString()
                    });
                }
            }

            model._AgencyRERA_Detail = list;

            return Json(model, JsonRequestBehavior.AllowGet);
        }
        private DataSet GetDataSet(string project, string building, string booking, string Name)
        {
            DataSet ds = con.GetRecordWithDataset("exec glivebooks.dbo.filtergetPaymentReports @project='" + project + "',@building='" + building + "',@booking='" + booking + "',@Name='" + Name + "'");

            return ds;
        }
        public FileResult ViewReport1(string project, string building, string booking, string Name)
        {
            LocalReport lr = new LocalReport();
            ReportViewer rv = new ReportViewer();
            ReportDataSource rds = new ReportDataSource();
            string RptPath = Server.MapPath("~/Reports/Report1.rdlc");
            rds.Name = "DataSet1";
            rds.Value = GetDataSet(project, building, booking, Name).Tables[0];
            rv.LocalReport.DataSources.Clear();
            rv.ProcessingMode = ProcessingMode.Local;
            using (StreamReader rdlcSR = new StreamReader(RptPath))
            {
                rv.LocalReport.LoadReportDefinition(rdlcSR);
                rv.LocalReport.Refresh();
            }
            rv.LocalReport.DataSources.Add(rds);

            string deviceInfo =
          "<DeviceInfo>" +
          "  <Orientation>Landscape</Orientation>" +
          "  <PageWidth>10.5in</PageWidth>" +
          "  <PageHeight>8.5in</PageHeight>" +
          "  <MarginTop>0.25in</MarginTop>" +
          "  <MarginLeft>0.25in</MarginLeft>" +
          "  <MarginRight>0.25in</MarginRight>" +
          "  <MarginBottom>0.25in</MarginBottom>" +
          "</DeviceInfo>";

            Warning[] warnings;
            string[] streamids;
            string mimeType = string.Empty;
            string encoding = string.Empty;
            string extension = string.Empty;
            string filePath = Server.MapPath("~/Reports/printreceipt.pdf");
            byte[] bytes = rv.LocalReport.Render("PDF", deviceInfo, out mimeType, out encoding, out extension, out streamids, out warnings);
            FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            fs.Write(bytes, 0, bytes.Length);
            fs.Close();
            return File(filePath, "application/pdf");
        }

        private DataSet GetDataSet1()
        {

            DataSet ds = con.GetRecordWithDataset("select * from glivebooks.dbo.InterestNote");

            return ds;
        }

        public FileResult ViewReport2()
        {

            LocalReport lr = new LocalReport();
            ReportViewer rv = new ReportViewer();

            ReportDataSource rds = new ReportDataSource();
            string RptPath = Server.MapPath("~/Reports/Report2.rdlc");
            rds.Name = "DataSet1";
            rds.Value = GetDataSet1().Tables[0];
            rv.LocalReport.DataSources.Clear();
            rv.ProcessingMode = ProcessingMode.Local;
            using (StreamReader rdlcSR = new StreamReader(RptPath))
            {
                rv.LocalReport.LoadReportDefinition(rdlcSR);
                rv.LocalReport.Refresh();
            }
            rv.LocalReport.DataSources.Add(rds);

            string deviceInfo =
          "<DeviceInfo>" +
          "  <Orientation>Landscape</Orientation>" +
          "  <PageWidth>10.5in</PageWidth>" +
          "  <PageHeight>8.5in</PageHeight>" +
          "  <MarginTop>0.25in</MarginTop>" +
          "  <MarginLeft>0.25in</MarginLeft>" +
          "  <MarginRight>0.25in</MarginRight>" +
          "  <MarginBottom>0.25in</MarginBottom>" +
          "</DeviceInfo>";

            Warning[] warnings;
            string[] streamids;
            string mimeType = string.Empty;
            string encoding = string.Empty;
            string extension = string.Empty;
            string filePath = Server.MapPath("~/Reportsinterstreceipt.pdf"); ;
            byte[] bytes = rv.LocalReport.Render("PDF", deviceInfo, out mimeType, out encoding, out extension, out streamids, out warnings);
            FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            fs.Write(bytes, 0, bytes.Length);
            fs.Close();
            return File(filePath, "application/pdf");
        }

        private DataSet GetDataSet3(string project, string building, string booking, string Name)
        {

            DataSet ds = con.GetRecordWithDataset("exec glivebooks.dbo.filtergetBookingReports @project='" + project + "',@building='" + building + "',@booking='" + booking + "',@Name='" + Name + "'");

            return ds;
        }

        public FileResult ViewReport3(string project, string building, string booking, string Name)
        {

            LocalReport lr = new LocalReport();
            ReportViewer rv = new ReportViewer();

            ReportDataSource rds = new ReportDataSource();
            string RptPath = Server.MapPath("~/Reports/Report3.rdlc");
            rds.Name = "DataSet1";
            rds.Value = GetDataSet3(project, building, booking, Name).Tables[0];
            rv.LocalReport.DataSources.Clear();
            rv.ProcessingMode = ProcessingMode.Local;
            using (StreamReader rdlcSR = new StreamReader(RptPath))
            {
                rv.LocalReport.LoadReportDefinition(rdlcSR);
                rv.LocalReport.Refresh();
            }
            rv.LocalReport.DataSources.Add(rds);

            string deviceInfo =
          "<DeviceInfo>" +
          "  <Orientation>Landscape</Orientation>" +
          "  <PageWidth>10.5in</PageWidth>" +
          "  <PageHeight>8.5in</PageHeight>" +
          "  <MarginTop>0.25in</MarginTop>" +
          "  <MarginLeft>0.35in</MarginLeft>" +
          "  <MarginRight>0.35in</MarginRight>" +
          "  <MarginBottom>0.25in</MarginBottom>" +
          "</DeviceInfo>";

            Warning[] warnings;
            string[] streamids;
            string mimeType = string.Empty;
            string encoding = string.Empty;
            string extension = string.Empty;
            string filePath = Server.MapPath("~/ReportsBookingreceipt.pdf"); ;
            byte[] bytes = rv.LocalReport.Render("PDF", deviceInfo, out mimeType, out encoding, out extension, out streamids, out warnings);
            FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            fs.Write(bytes, 0, bytes.Length);
            fs.Close();
            return File(filePath, "application/pdf");
        }

        private DataSet GetDataSet4(string project, string building, string booking, string Name)
        {
            DataSet ds = con.GetRecordWithDataset("exec glivebooks.dbo.filtergetDemandletterReports @project='" + project + "',@building='" + building + "',@booking='" + booking + "',@Name='" + Name + "'");

            return ds;
        }

        public FileResult ViewReport4(string project, string building, string booking, string Name)
        {
            LocalReport lr = new LocalReport();
            ReportViewer rv = new ReportViewer();

            ReportDataSource rds = new ReportDataSource();
            string RptPath = Server.MapPath("~/Reports/Report4.rdlc");
            rds.Name = "DataSet1";
            rds.Value = GetDataSet4(project, building, booking, Name).Tables[0];
            rv.LocalReport.DataSources.Clear();
            rv.ProcessingMode = ProcessingMode.Local;
            using (StreamReader rdlcSR = new StreamReader(RptPath))
            {
                rv.LocalReport.LoadReportDefinition(rdlcSR);
                rv.LocalReport.Refresh();
            }
            rv.LocalReport.DataSources.Add(rds);

            string deviceInfo =
          "<DeviceInfo>" +
          "  <Orientation>Landscape</Orientation>" +
          "  <PageWidth>10.5in</PageWidth>" +
          "  <PageHeight>8.5in</PageHeight>" +
          "  <MarginTop>0.25in</MarginTop>" +
          "  <MarginLeft>0.35in</MarginLeft>" +
          "  <MarginRight>0.35in</MarginRight>" +
          "  <MarginBottom>0.25in</MarginBottom>" +
          "</DeviceInfo>";

            Warning[] warnings;
            string[] streamids;
            string mimeType = string.Empty;
            string encoding = string.Empty;
            string extension = string.Empty;
            string filePath = Server.MapPath("~/ReportsDemandletterreceipt.pdf"); ;
            byte[] bytes = rv.LocalReport.Render("PDF", deviceInfo, out mimeType, out encoding, out extension, out streamids, out warnings);
            FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            fs.Write(bytes, 0, bytes.Length);
            fs.Close();
            return File(filePath, "application/pdf");
        }

        private DataSet GetDataSetLoanBooking(string project,string building,string booking,string Name,string status)
        {
              DataSet ds = con.GetRecordWithDataset("exec glivebooks.dbo.filtergetloanbookingReports @project='" + project + "',@building='" + building + "',@booking='" + booking + "',@Name='" + Name + "',@status='"+ status + "'");
          
            return ds;
        }
        public FileResult ViewReportLoanBooking(string project, string building, string booking, string Name, string status)
        {
            LocalReport lr = new LocalReport();
            ReportViewer rv = new ReportViewer();
            ReportDataSource rds = new ReportDataSource();
            string RptPath = Server.MapPath("~/Reports/ReportLoanBooking.rdlc");
            rds.Name = "DataSet2";
            rds.Value = GetDataSetLoanBooking(project, building, booking, Name, status).Tables[0];
            rv.LocalReport.DataSources.Clear();
            rv.ProcessingMode = ProcessingMode.Local;
            using (StreamReader rdlcSR = new StreamReader(RptPath))
            {
                rv.LocalReport.LoadReportDefinition(rdlcSR);
                rv.LocalReport.Refresh();
            }
            rv.LocalReport.DataSources.Add(rds);

            string deviceInfo =
          "<DeviceInfo>" +
          "  <Orientation>Landscape</Orientation>" +
          "  <PageWidth>10.5in</PageWidth>" +
          "  <PageHeight>8.5in</PageHeight>" +
          "  <MarginTop>0.25in</MarginTop>" +
          "  <MarginLeft>0.25in</MarginLeft>" +
          "  <MarginRight>0.25in</MarginRight>" +
          "  <MarginBottom>0.25in</MarginBottom>" +
          "</DeviceInfo>";

            Warning[] warnings;
            string[] streamids;
            string mimeType = string.Empty;
            string encoding = string.Empty;
            string extension = string.Empty;
            string filePath = Server.MapPath("~/Reportsloanbooking.pdf");
            byte[] bytes = rv.LocalReport.Render("PDF", deviceInfo, out mimeType, out encoding, out extension, out streamids, out warnings);
            FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            fs.Write(bytes, 0, bytes.Length);
            fs.Close();
            return File(filePath, "application/pdf");
        }

        public async Task<ActionResult> showAppAccounts_AgencyID(string Agency_ID)
        {
            var model = new Get_showAppAccounts_AgencyID();
            List<AppAccounts_AgencyID> list = new List<AppAccounts_AgencyID>();
            DataTable dt = await con.GetRecord("exec showAppAccounts_AgencyID '" + Agency_ID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new AppAccounts_AgencyID()
                    {
                        AccountNumber = dt.Rows[i]["AccountNumber"].ToString(),
                        AccountOf = dt.Rows[i]["AccountOf"].ToString(),
                        Active = dt.Rows[i]["Active"].ToString(),
                        Sts = dt.Rows[i]["Sts"].ToString(),
                        Agency_ID = dt.Rows[i]["Agency_ID"].ToString(),
                        AppAccountID = dt.Rows[i]["AppAccountID"].ToString(),
                        App_ID = dt.Rows[i]["App_ID"].ToString(),
                        App_Name = dt.Rows[i]["App_Name"].ToString(),
                        Description = dt.Rows[i]["Description"].ToString(),
                        Developer_Id = dt.Rows[i]["Developer_Id"].ToString(),
                        Login = dt.Rows[i]["Login"].ToString(),
                        Password = dt.Rows[i]["Password"].ToString()
                    });
                }
            }

            model._AppAccounts_AgencyID = list;

            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> crm_show_VendorAccountAgencyID(string Agency_ID)
        {
            var model = new Get_crm_show_VendorAccountAgencyID();
            List<crm_show_VendorAccountAgencyID> list = new List<crm_show_VendorAccountAgencyID>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.crm_show_VendorAccountAgencyID '" + Agency_ID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new crm_show_VendorAccountAgencyID()
                    {
                        VendorAccountLogin = dt.Rows[i]["VendorAccountLogin"].ToString(),
                        VendorAccountPassword = dt.Rows[i]["VendorAccountPassword"].ToString(),
                        VendorCurrency = dt.Rows[i]["VendorCurrency"].ToString(),
                        VendorTitle = dt.Rows[i]["VendorTitle"].ToString(),
                        VendorWalletBalance = dt.Rows[i]["VendorWalletBalance"].ToString(),
                        Description = dt.Rows[i]["Description"].ToString()
                    });
                }
            }

            model._crm_show_VendorAccountAgencyID = list;

            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> Show_ApplicantCompany(string Agency_ID)
        {
            var model = new BusinessFirms();
            List<AgencyCompany_Detail> list = new List<AgencyCompany_Detail>();
            DataTable dt = await con.GetRecord("exec Show_ApplicantCompany '" + Agency_ID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new AgencyCompany_Detail()
                    {
                        Established_Since = dt.Rows[i]["Established_Since"].ToString(),
                        Company_ID = int.Parse(dt.Rows[i]["Company_ID"].ToString()),
                        name = dt.Rows[i]["name"].ToString(),
                        TaxStatusDescription = dt.Rows[i]["TaxStatusDescription"].ToString(),
                        type_desc = dt.Rows[i]["type_desc"].ToString(),
                        Website_Url = dt.Rows[i]["Website_Url"].ToString(),
                        Subscription_Number = dt.Rows[i]["Subscription_Number"].ToString()
                    });
                }
            }

            model._AgencyCompany_Detail = list;

            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> ShowCompanyAddressesCompany(string Company_Id, string Company_Address_typeID)
        {
            var model = new BusinessFirms();
            List<Agency_Company_Address> list = new List<Agency_Company_Address>();
            DataTable dt = await con.GetRecord("exec ode.dbo.ShowCompanyAddressesCompanyoverid '" + Company_Id + "','" + Company_Address_typeID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Agency_Company_Address()
                    {
                        address1 = dt.Rows[i]["address1"].ToString(),
                        address2 = dt.Rows[i]["address2"].ToString(),
                        Company_Address_Type = dt.Rows[i]["Company_Address_Type"].ToString(),
                        Pincode = dt.Rows[i]["Pincode"].ToString(),
                        Company_PhoneNumber = dt.Rows[i]["Company_PhoneNumber"].ToString(),
                        district_name = dt.Rows[i]["district_name"].ToString(),
                        locality_name = dt.Rows[i]["locality_name"].ToString(),
                    });
                }
            }

            model._Agency_Company_Address = list;

            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> showCompany_BankAccount_Type()
        {
            var model = new AddshowCompany_BankAccount_Type();
            List<getCompany_BankAccount_Type> list = new List<getCompany_BankAccount_Type>();
            DataTable dt = await con.GetRecord("select BankAccountTypeID,BankAccountTypeDescription from ode.dbo.BankAccountType");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new getCompany_BankAccount_Type()
                    {
                        BankAccountTypeDescription = dt.Rows[i]["BankAccountTypeDescription"].ToString(),
                        BankAccountTypeID = int.Parse(dt.Rows[i]["BankAccountTypeID"].ToString()),
                    });
                }
            }

            model._getCompany_BankAccount_Type = list;

            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> showcompanybankaccounts(int Company_Id, int BankAccounttypeID)
        {
            var model = new BusinessFirms();
            List<Agency_Company_Bank> list = new List<Agency_Company_Bank>();
            DataTable dt = await con.GetRecord("exec ode.dbo.showcompanybankaccountsoverid '" + Company_Id + "','" + BankAccounttypeID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Agency_Company_Bank()
                    {
                        BANK = dt.Rows[i]["BANK"].ToString(),
                        BankAccountnumber = dt.Rows[i]["BankAccountnumber"].ToString(),
                        BankAccountTypeDescription = dt.Rows[i]["BankAccountTypeDescription"].ToString(),
                        Bankbranchcode = dt.Rows[i]["Bankbranchcode"].ToString(),
                        Bankroutecode = dt.Rows[i]["Bankroutecode"].ToString(),
                        Bankswiftcode = dt.Rows[i]["Bankswiftcode"].ToString(),
                        status = dt.Rows[i]["status"].ToString(),
                        Branch_address = dt.Rows[i]["Branch_address"].ToString(),
                        Branch_Contact_no = dt.Rows[i]["Branch_Contact_no"].ToString(),
                    });
                }
            }

            model._Agency_Company_Bank = list;

            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> showCompanyDesignationsCompanyID(string Company_Id)
        {
            var model = new BusinessFirms();
            List<Agency_Company_Designation> list = new List<Agency_Company_Designation>();
            DataTable dt = await con.GetRecord("exec ode.dbo.showCompanyDesignationsCompanyID '" + Company_Id + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Agency_Company_Designation()
                    {
                        Designations = dt.Rows[i]["Designations"].ToString(),
                        Detailed_Profile = dt.Rows[i]["Detailed_Profile"].ToString(),
                        ReportingDesignations = dt.Rows[i]["ReportingDesignations"].ToString(),
                    });
                }
            }

            model._Agency_Company_Designation = list;

            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> showCompany_Address_Type()
        {
            var model = new AddshowCompany_Address_Type();
            List<getCompany_Address_Type> list = new List<getCompany_Address_Type>();
            DataTable dt = await con.GetRecord("select Company_Address_typeID,Company_Address_Type from ode.dbo.Company_Address_Type ");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new getCompany_Address_Type()
                    {
                        Company_Address_Type = dt.Rows[i]["Company_Address_Type"].ToString(),
                        Company_Address_typeID = int.Parse(dt.Rows[i]["Company_Address_typeID"].ToString()),
                    });
                }
            }

            model._getCompany_Address_Type = list;

            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> getContact(string applicant_id, string parentid, string agencyId, string developerId)
        {
            var model = new AddGetContact_Detail();
            List<GetContact_Detail> list = new List<GetContact_Detail>();
            DataTable dt = await con.GetRecord("exec [getContact] @applicant_id='" + applicant_id + "',@parentid='" + parentid + "',@agencyId='" + agencyId + "',@developerId='" + developerId + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new GetContact_Detail()
                    {
                        email = dt.Rows[i]["email"].ToString(),
                        mobile = dt.Rows[i]["mobile"].ToString(),
                        LeadthreadID = dt.Rows[i]["LeadthreadID"].ToString(),
                        Name = dt.Rows[i]["Name"].ToString(),
                    });
                }
            }

            model._GetContact_Detail = list;

            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> showCompany_RegistrationTypes()
        {
            var model = new AddGetCompany_RegistrationTypes();
            List<Company_RegistrationTypes> list = new List<Company_RegistrationTypes>();
            DataTable dt = await con.GetRecord("select RegistrationTypeID,RegistrationTypes from ode.dbo.CompanyRegistrationTypes");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Company_RegistrationTypes()
                    {
                        RegistrationTypeID = dt.Rows[i]["RegistrationTypeID"].ToString(),
                        RegistrationTypes = dt.Rows[i]["RegistrationTypes"].ToString(),
                    });
                }
            }

            model._Company_RegistrationTypes = list;

            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> Show_CompanyRegistration_Detail(int company_id, int RegistrationTypeID)
        {
            var model = new AddGetCompany_RegistrationTypes();
            List<Company_RegistrationTypesDetail> list = new List<Company_RegistrationTypesDetail>();
            DataTable dt = await con.GetRecord("exec ode.dbo.Show_CompanyRegistration_Detail '" + company_id + "','" + RegistrationTypeID + "' ");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Company_RegistrationTypesDetail()
                    {
                        RegistrationNumber = dt.Rows[i]["RegistrationNumber"].ToString(),
                        RegistrationSince = dt.Rows[i]["RegistrationSince"].ToString(),
                        Validupto = dt.Rows[i]["Validupto"].ToString(),
                    });
                }
            }

            model._Company_RegistrationTypesDetail = list;

            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Show_CompanyExecutive_Contact()
        {
            var model = new AddCompanyExecutive_Contact();
            List<CompanyExecutive_Contact> list = new List<CompanyExecutive_Contact>();
            DataTable dt = await con.GetRecord("select Contact_Id,ce.Company_ID, isnull((select full_name from ode.dbo.Contact_Information where applicant_id=ce.Contact_Id),'')as contact_name from ode.dbo.CompanyExecutives ce");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new CompanyExecutive_Contact()
                    {
                        Company_ID = dt.Rows[i]["Company_ID"].ToString(),
                        Contact_Id = dt.Rows[i]["Contact_Id"].ToString(),
                        contact_name = dt.Rows[i]["contact_name"].ToString(),
                    });
                }
            }

            model._CompanyExecutive_Contact = list;

            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> CompanyExecutive_detailoverid(int Company_ID, string Contact_Id)
        {
            var model = new AddCompanyExecutive_Contact();
            List<CompanyExecutive_detail> list = new List<CompanyExecutive_detail>();
            DataTable dt = await con.GetRecord("exec ode.dbo.CompanyExecutive_detailoverid '" + Company_ID + "','" + Contact_Id + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new CompanyExecutive_detail()
                    {
                        To_Date = dt.Rows[i]["To_Date"].ToString(),
                        From_Date = dt.Rows[i]["From_Date"].ToString(),
                        Designations = dt.Rows[i]["Designations"].ToString(),
                        Status = dt.Rows[i]["Status"].ToString(),
                    });
                }
            }

            model._CompanyExecutive_detail = list;

            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Re_crm_lead_thread_stage(string leadthreadid)
        {
            var model = new Getcrm_lead_thread_stage();
            List<Recrm_lead_thread_stage> list = new List<Recrm_lead_thread_stage>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.getstagepersentage '" + leadthreadid + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Recrm_lead_thread_stage()
                    {
                        Description = dt.Rows[i]["Description"].ToString(),
                        LeadStageProgressPercentage = dt.Rows[i]["LeadStageProgressPercentage"].ToString(),
                        ThreadstageId = dt.Rows[i]["ThreadstageId"].ToString(),
                        TargetConversionDate = dt.Rows[i]["TargetConversionDate"].ToString(),
                        LeadThreadStageID = dt.Rows[i]["LeadThreadStageID"].ToString(),
                        icon = dt.Rows[i]["icon"].ToString(),
                    });
                }
            }

            model._Recrm_lead_thread_stage = list;

            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Get_ShowProductsubscriptionsApplicantID(string AdvertiserID)
        {
            var model = new Add_ShowProductsubscriptionsApplicantID();
            List<Productsubscriptions> list = new List<Productsubscriptions>();
            DataTable dt = await con.GetRecord("exec ode.dbo.ShowProductsubscriptionsApplicantID '" + AdvertiserID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Productsubscriptions()
                    {
                        BillAmount = dt.Rows[i]["BillAmount"].ToString(),
                        BillNumber = dt.Rows[i]["BillNumber"].ToString(),
                        TotalAmount = dt.Rows[i]["TotalAmount"].ToString(),
                        Billdate = dt.Rows[i]["Billdate"].ToString(),
                        SettledAmount = dt.Rows[i]["SettledAmount"].ToString(),
                        currency = dt.Rows[i]["currency"].ToString(),
                        SubscriptionId = dt.Rows[i]["SubscriptionId"].ToString(),
                    });
                }
            }

            model._Productsubscriptions = list;

            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Get_ShowProductsubscriptionsApplicantID_Detail(string SubscriptionID)
        {
            var model = new Add_ShowProductsubscriptionsApplicantID();
            List<Productsubscriptions> list = new List<Productsubscriptions>();
            DataTable dt = await con.GetRecord("exec ode.dbo.ShowSubscriptionLineDetails_SubscriptionID '" + SubscriptionID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Productsubscriptions()
                    {
                        QuantityPeriods = dt.Rows[i]["QuantityPeriods"].ToString(),
                        LineAmount = dt.Rows[i]["LineAmount"].ToString(),
                        Periods = dt.Rows[i]["Periods"].ToString(),
                        ProductDescription = dt.Rows[i]["ProductDescription"].ToString(),
                        Quantity = dt.Rows[i]["Quantity"].ToString(),
                        currency = dt.Rows[i]["currency"].ToString(),
                    });
                }
            }
            List<Productsubscriptions> list2 = new List<Productsubscriptions>();
            DataTable dt1 = await con.GetRecord("exec ode.dbo.showAmountsofSubscrip @SubscriptionID=" + SubscriptionID + "");
            if (dt1.Rows.Count > 0)
            {
                list2.Add(new Productsubscriptions()
                {
                    TotalAmount = dt1.Rows[0]["TotalAmount"].ToString(),
                    NetAmount = dt1.Rows[0]["NetAmount"].ToString(),
                    Discount = dt1.Rows[0]["Discount"].ToString(),
                    ProductAmount = dt1.Rows[0]["ProductAmount"].ToString(),
                    BillAmount = dt1.Rows[0]["BillAmount"].ToString(),
                    TaxAmount = dt1.Rows[0]["TaxAmount"].ToString(),
                    BillNumber = dt1.Rows[0]["BillNumber"].ToString(),
                });
            }

            model._Productsubscriptions = list;
            model._Productsubscriptionsdetail = list2;

            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Get_Pipeline(string applicantid, string agencyid, string developerid, int parentid, string status, string Leadtagvalue, string projecttypeid, string locality, int index, string date, string date1, string associate_id, string Stage, string campaignId, string mediaid, string source, string city_id,string PipelineThreshold1,string PipelineThreshold2)
        {
            var Model = new AddGet_AgencyRegionList();
            if (Stage == "0")
            {
                Stage = "";
            }
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.[crm_getpipeline] '" + applicantid + "','" + agencyid + "','" + developerid + "','" + status + "','" + Leadtagvalue + "','" + date + "','" + date1 + "','" + associate_id + "','" + locality + "','" + projecttypeid + "','" + Stage + "','" + campaignId + "','" + mediaid + "','" + source + "','" + city_id + "','"+ PipelineThreshold1 + "','"+ PipelineThreshold2 + "'");
            List<Get_Agency_invites> list = new List<Get_Agency_invites>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Get_Agency_invites()
                    {
                        Agency_Name = dt.Rows[i]["project"].ToString(),
                        InviteStatus = dt.Rows[i]["Name"].ToString(),
                        JoiningDate = dt.Rows[i]["Mobile"].ToString(),
                        mobile = dt.Rows[i]["stage"].ToString(),
                        email = dt.Rows[i]["Per"].ToString(),
                        Agency_ID = dt.Rows[i]["LeadThreadid"].ToString(),
                        TargetConversiondate = dt.Rows[i]["TargetConversiondate"].ToString(),
                        Associate_ID = dt.Rows[i]["Associate_ID"].ToString(),
                        image = dt.Rows[i]["image"].ToString(),
                    });
                }
            }
            Model._Get_Agency_invites = list;

            return Json(Model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> ShowAgencyTaxes(string SubscriptionId)
        {
            var model = new Add_ShowProductsubscriptionsApplicantID();
            List<Productsubscriptions> list = new List<Productsubscriptions>();
            DataTable dt = await con.GetRecord("exec ode.dbo.ShowsubscriptiontaxesSubscriptionID '" + SubscriptionId + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Productsubscriptions()
                    {
                        GSTComponentType = dt.Rows[i]["GSTComponentType"].ToString(),
                        TaxAmount = dt.Rows[i]["TaxAmount"].ToString(),
                        currency = dt.Rows[i]["currency"].ToString(),
                    });
                }
            }

            model._Productsubscriptions = list;

            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> ShowAgencyPayment(string SubscriptionId)
        {
            var model = new Add_ShowProductsubscriptionsApplicantID();
            List<Productsubscriptions> list = new List<Productsubscriptions>();
            DataTable dt = await con.GetRecord("select Amount,'0' as Final_Amount from ode.dbo.payments where SubscriptionID=" + SubscriptionId + "");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Productsubscriptions()
                    {
                        TotalAmount = dt.Rows[i]["Amount"].ToString(),
                        Final_Amount = dt.Rows[i]["Final_Amount"].ToString(),
                    });
                }
            }

            model._Productsubscriptions = list;

            return Json(model, JsonRequestBehavior.AllowGet);
        }


        public async Task<ActionResult> crm_quicklinks()
        {
            Addcrm_inactiveReason _Addcrm_inactiveReason = new Addcrm_inactiveReason();
            List<crm_inactiveReason> list = new List<crm_inactiveReason>();
            DataTable dt = await con.GetRecord("select QuicklinkID,QuicklinkDescription from [glivebooks].dbo.crm_quicklink");

            //list.Add(new crm_inactiveReason
            //{
            //    InactiveReasonDescription = "Select Option",
            //    InactiveReasonID = "0"
            //});

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new crm_inactiveReason
                    {
                        InactiveReasonDescription = dt.Rows[i]["QuicklinkDescription"].ToString(),
                        InactiveReasonID = dt.Rows[i]["QuicklinkID"].ToString()
                    });
                }
            }
            _Addcrm_inactiveReason._crm_inactiveReason = list;
            return Json(_Addcrm_inactiveReason, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> crm_quicklinkoption(int QuicklinkID)
        {
            Addcrm_inactiveReason _Addcrm_inactiveReason = new Addcrm_inactiveReason();
            List<crm_inactiveReason> list = new List<crm_inactiveReason>();
            //list.Add(new crm_inactiveReason
            //{
            //    InactiveReasonDescription = "Select Option",
            //    InactiveReasonID = "0"
            //});


            DataTable dt = await con.GetRecord("select QuicklinkdaterangeID,QuicklinkOption,QuicklinkoptionID from [glivebooks].dbo.crm_quicklinkoption where QuicklinkID='" + QuicklinkID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new crm_inactiveReason
                    {
                        InactiveReasonDescription = dt.Rows[i]["QuicklinkOption"].ToString(),
                        InactiveReasonID = dt.Rows[i]["QuicklinkdaterangeID"].ToString(),
                        QuicklinkoptionID = int.Parse(dt.Rows[i]["QuicklinkoptionID"].ToString())
                    });
                }
            }
            _Addcrm_inactiveReason._crm_inactiveReason = list;
            return Json(_Addcrm_inactiveReason, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> crm_quicklinkdaterangeoption(int QuicklinkdaterangeID, int QuicklinkoptionID)
        {
            Addcrm_inactiveReason _Addcrm_inactiveReason = new Addcrm_inactiveReason();
            List<crm_inactiveReason> list = new List<crm_inactiveReason>();
            //list.Add(new crm_inactiveReason
            //{
            //    InactiveReasonDescription = "Select Option",
            //    InactiveReasonID = "0"
            //});

            DataTable dt = await con.GetRecord("select QuicklinkoptionrangeID,Rangeoption from [glivebooks].dbo.crm_quicklinkdaterangeoption where QuicklinkdaterangeID='" + QuicklinkdaterangeID + "' order by Sort_Order");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new crm_inactiveReason
                    {
                        InactiveReasonDescription = dt.Rows[i]["Rangeoption"].ToString(),
                        InactiveReasonID = dt.Rows[i]["QuicklinkoptionrangeID"].ToString()
                    });
                }
            }
            _Addcrm_inactiveReason._crm_inactiveReason = list;
            DataTable dts = await con.GetRecord("select isnull((select ActivitySubTypeID from [glivebooks].dbo.crm_activity_sub_type s where s.ActivitySubTypeID collate Latin1_General_CI_AS=d.ActivitySubTypeID),'') as subactivitytype from [glivebooks].dbo.crm_QuickLinkActivities d where QuicklinkoptionID='" + QuicklinkoptionID + "'");
            if (dts.Rows.Count > 0)
            {
                for (int i = 0; i < dts.Rows.Count; i++)
                {
                    _Addcrm_inactiveReason._crm_subactivity.Add(dts.Rows[i]["subactivitytype"].ToString());
                }
            }
            DataTable dtss = await con.GetRecord("select isnull((select ActivityStatusID from [glivebooks].dbo.crm_activity_status where ActivityStatusID collate Latin1_General_CI_AS=s.ActivityStatusID),'') as activitystatus from [glivebooks].dbo.crm_QuickLinkStatus s where QuicklinkoptionID='" + QuicklinkoptionID + "'");
            if (dtss.Rows.Count > 0)
            {
                for (int i = 0; i < dtss.Rows.Count; i++)
                {
                    _Addcrm_inactiveReason._crm_activitystatus.Add(dtss.Rows[i]["activitystatus"].ToString());
                }
            }
            return Json(_Addcrm_inactiveReason, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> showgetformateddate(int QuicklinkdaterangeID, int QuicklinkoptionrangeID)
        {
            ShowDateformat _ShowDateformat = new ShowDateformat();
            DataTable dt = await con.GetRecord("exec [glivebooks].dbo.getformateddate @QuicklinkdaterangeID=" + QuicklinkdaterangeID + ",@QuicklinkoptionrangeID=" + QuicklinkoptionrangeID + "");
            if (dt.Rows.Count > 0)
            {
                _ShowDateformat.formatenddate = dt.Rows[0]["formatenddate"].ToString();
                _ShowDateformat.formatfromdate = dt.Rows[0]["formatfromdate"].ToString();
                _ShowDateformat.fromdate = dt.Rows[0]["fromdate"].ToString();
                _ShowDateformat.todate = dt.Rows[0]["todate"].ToString();
            }

            return Json(_ShowDateformat, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> ShowSubscriptionTaxesGSTRate(string SubscriptionId)
        {
            string Amount = "";
            DataTable dt = await con.GetRecord("select NCHAR(8377)+' '+easyloandeal_com.dbo.show_amountdiffre(cast(sum(TaxAmount)as numeric (18,0))) as Amount from ode.dbo.Subscriptiontaxes where SubscriptionID= '" + SubscriptionId + "'");
            if (dt.Rows.Count > 0)
            {
                Amount = dt.Rows[0]["Amount"].ToString();
            }

            return Json(Amount, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> ShowAgencyPaymentDetail(string SubscriptionId)
        {
            var model = new Add_ShowProductsubscriptionsApplicantID();
            List<Productsubscriptions> list = new List<Productsubscriptions>();
            DataTable dt = await con.GetRecord("exec ode.dbo.ShowPaymentsSubscriptionId @SubscriptionID=" + SubscriptionId + "");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Productsubscriptions()
                    {
                        Amount = dt.Rows[i]["PayAmount"].ToString(),
                        PaymentInstrument_Type = dt.Rows[i]["PaymentInstrument_Type"].ToString(),
                        Instrumentdate = dt.Rows[i]["Instrumentdate"].ToString(),
                        InstrumentDrawnon = dt.Rows[i]["BANK"].ToString(),
                        InstrumentNumber = dt.Rows[i]["InstrumentNumber"].ToString(),
                    });
                }
            }

            model._Productsubscriptions = list;

            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> GetCity_name()
        {
            var model = new Add_City_name();

            List<City_name> list = new List<City_name>();
            DataTable dt = await con.GetRecord("select district_id, district_name from ode.dbo.district");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new City_name()
                    {

                        district_id = dt.Rows[i]["district_id"].ToString(),
                        district_name = dt.Rows[i]["district_name"].ToString(),
                    });
                }
            }

            model._City_name = list;

            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Show_Re_CommissionBilling(string Agency_ID, int dateid)
        {
            var model = new Add_Re_CommissionBilling();

            List<Re_CommissionBilling> list = new List<Re_CommissionBilling>();
            List<Re_CommissionBilling> list1 = new List<Re_CommissionBilling>();
            DataSet dt = con.GetRecordWithDataset("exec oxyzen_homes.dbo.ShowNetworkAgencyCommissionBilling @agencyid='" + Agency_ID + "',@dateid='" + dateid + "'");
            if (dt.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
                {
                    list.Add(new Re_CommissionBilling()
                    {
                        AssessableValue = dt.Tables[0].Rows[i]["AssessableValue"].ToString(),
                        Agency_ID = dt.Tables[0].Rows[i]["Agency_ID"].ToString(),
                        BillAmount = dt.Tables[0].Rows[i]["BillAmount"].ToString(),
                        TotalAmount = dt.Tables[0].Rows[i]["TotalAmount"].ToString(),
                        BillDateTime = dt.Tables[0].Rows[i]["BillDateTime"].ToString(),
                        Currency = dt.Tables[0].Rows[i]["Currency"].ToString(),
                        BillNumber = dt.Tables[0].Rows[i]["BillNumber"].ToString(),
                        flatnumber = dt.Tables[0].Rows[i]["flatnumber"].ToString(),
                        Paymentamount = dt.Tables[0].Rows[i]["Paymentamount"].ToString(),
                        Project_name = dt.Tables[0].Rows[i]["Project_name"].ToString(),
                        Commissiontype = dt.Tables[0].Rows[i]["Commissiontype"].ToString(),
                        BookingID = dt.Tables[0].Rows[i]["BookingID"].ToString(),
                    });
                }
            }
            if (dt.Tables[1].Rows.Count > 0)
            {
                for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
                {
                    list1.Add(new Re_CommissionBilling()
                    {
                        Rangedate = dt.Tables[1].Rows[0]["Rangedate"].ToString(),
                    });
                }
            }

            model._Re_CommissionBillingRangedate = list1;

            model._Re_CommissionBilling = list;

            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> Show_crm_projectFeed(string applicant_id, string agency_id, string developer_id, string status, string Leadtagvalue, string projecttypeid, string locality, int index, string date, string date1, string associate_id, string Stage, string campaignId, string mediaid, string source, string city_id, string search)
        {
            var model = new Add_Show_crm_projectFeed();

            List<Class_Show_crm_projectFeed> list = new List<Class_Show_crm_projectFeed>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.crm_projectFeed '" + applicant_id + "','" + agency_id + "','" + developer_id + "','" + status + "','" + Leadtagvalue + "','" + date + "','" + date1 + "','" + associate_id + "','" + locality + "','" + projecttypeid + "','" + Stage + "','" + campaignId + "','" + mediaid + "','" + source + "','" + index + "','" + city_id + "','" + search + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Class_Show_crm_projectFeed()
                    {
                        LeadTagValue = dt.Rows[i]["LeadTagValue"].ToString(),
                        Logo = dt.Rows[i]["Logo"].ToString(),
                        name = dt.Rows[i]["name"].ToString(),
                        total = dt.Rows[i]["total"].ToString()
                    });
                }
            }

            model._Class_Show_crm_projectFeed = list;

            return Json(model, JsonRequestBehavior.AllowGet);
        }

        [OutputCache(Duration = 100)]
        public async Task<JsonResult> crm_ShowActivity(string WebsiteID,string LoginID, string AssociateID, string ProjectId, string activitytypeid, string activitystatusid, string activityconfirmationID, string workflowstage, string leadstatus, string fromdate, string todate, string ApplicantID, int index, string agencyid, string developerid, string reveiws, string tags, string visit, string city_id, string type, string ActivitySubTypeID, string LeadThreadID, string Level)
        {
            var model = new Add_Show_crm_projectFeed();
           
            List<Class_Show_crm_projectFeed> list = new List<Class_Show_crm_projectFeed>();
            Crm_Add_Activity _Crm_Add_Activity = new Crm_Add_Activity();
            List<crm_lead_activity> ac = new List<crm_lead_activity>();
            string[] FromDate = null;
            string[] ToDate = null;
            
            if (fromdate != "" && fromdate!=null)
            {
                if (!fromdate.Contains("-"))
                {
                    FromDate = fromdate.Split(' ')[0].Split('/');
                    fromdate = FromDate[2];
                    if (int.Parse(FromDate[0]) < 10)
                    {
                        fromdate = fromdate + "-0" + FromDate[0];
                    }
                    else
                    {
                        fromdate = fromdate + "-" + FromDate[0];
                    }
                    fromdate = fromdate + "-" + FromDate[1];
                }
               
            }
            if (todate != "" && todate != null)
            {
                if (!todate.Contains("-"))
                {
                    ToDate = todate.Split(' ')[0].Split('/');
                    todate = ToDate[2];
                    if (int.Parse(ToDate[0]) < 10)
                    {
                        todate = todate + "-0" + ToDate[0];
                    }

                    else
                    {
                        todate = todate + "-" + ToDate[0];
                    }
                    todate = todate + "-" + ToDate[1];
                }
               
            }
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.show_associate_activity @WebsiteID='" + WebsiteID + "',@loginID='"+ LoginID + "',@AssociateID='" + AssociateID + "',@ProjectId='" + ProjectId + @"'
                                                ,@activitytypeid='" + activitytypeid + "',@activitystatusid='" + activitystatusid + "',@ActivityThreadSchedulingStatusID='" + activityconfirmationID + "', @Leadstage='" + workflowstage + @"'
                                                ,@leadstatus='" + leadstatus + "',@fromdate='" + fromdate + "',@todate='" + todate + @"'
                                                ,@ApplicantID='" + ApplicantID + "',@agencyID='" + agencyid + "',@developerID='" + developerid + @"'
                                                ,@reviews='" + reveiws + "',@tags='" + tags + "',@ActivitySubTypeID='" + ActivitySubTypeID + @"'
                                                ,@city_id='" + city_id + "',@type='" + type + "',@LeadThreadID='',@Level='" + Level + "' ");


            if (Level == "1")
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        ac.Add(new crm_lead_activity()
                        {
                            ActivitySubTypeID= dt.Rows[i]["ActivitySubTypeID1"].ToString(),
                            ActivityTypeID= dt.Rows[i]["ActivityTypeID"].ToString(),
                            ActivitySubType= dt.Rows[i]["ActivitySubType"].ToString(),
                            //StartDateTime = dt.Rows[i]["StartDateTime"].ToString(),
                            //FormattedDate = dt.Rows[i]["Date"].ToString(),
                            Scheduled = dt.Rows[i]["Scheduled"].ToString(),
                            InProgress = dt.Rows[i]["InProcess"].ToString(),
                            Closed = dt.Rows[i]["Closed"].ToString(),
                            Completed = dt.Rows[i]["Completed"].ToString(),
                            Overdue = dt.Rows[i]["Overdue"].ToString(),
                        });
                    }
                }
                _Crm_Add_Activity._crm_lead_activity = ac;
                var jsonresult = Json(_Crm_Add_Activity, JsonRequestBehavior.AllowGet);
                jsonresult.MaxJsonLength = int.MaxValue;
                return jsonresult;
            }
            else if (Level == "2")
            {
                //if (dt.Rows.Count > 0)
                //{
                //    for (int i = 0; i < dt.Rows.Count; i++)
                //    {
                //        list.Add(new Class_Show_crm_projectFeed()
                //        {
                //            LeadTagValue = dt.Rows[i]["Project_id"].ToString(),
                //            Logo = dt.Rows[i]["Logo"].ToString(),
                //            name = dt.Rows[i]["Name"].ToString(),
                //            total = dt.Rows[i]["total"].ToString(),
                //            // LeadThreadID= dt.Rows[i]["LeadthreadID"].ToString(),
                //        });
                //    }
                //}

                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        ac.Add(new crm_lead_activity()
                        {
                           Project=dt.Rows[i]["PName"].ToString(),
                            Logo = dt.Rows[i]["PLogo"].ToString(),
                            
                            //Logo = "",
                            ProjectId =dt.Rows[i]["ProjectID"].ToString(),
                           ActivitySubTypeID = dt.Rows[i]["ActivitySubTypeID1"].ToString(),                            
                           ActivitySubType = dt.Rows[i]["ActivitySubType"].ToString(),
                           Scheduled = dt.Rows[i]["Scheduled"].ToString(),
                           InProgress = dt.Rows[i]["InProcess"].ToString(),
                           Closed = dt.Rows[i]["Closed"].ToString(),
                           Completed = dt.Rows[i]["Completed"].ToString(),
                           Overdue = dt.Rows[i]["Overdue"].ToString(),
                        });
                    }
                }
                _Crm_Add_Activity._crm_lead_activity = ac;
                var jsonresult = Json(_Crm_Add_Activity, JsonRequestBehavior.AllowGet);
                jsonresult.MaxJsonLength = int.MaxValue;
                return jsonresult;
            }
            else if (Level == "3")
            {
               

                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        ac.Add(new crm_lead_activity()
                        {
                            //Logo = dt.Rows[i]["PLogo"].ToString(),
                            StartDateTime = dt.Rows[i]["StartDateTime"].ToString(),
                            FormattedDate = dt.Rows[i]["StartDate"].ToString(),
                            Project = dt.Rows[i]["PName"].ToString(),
                            ProjectId = dt.Rows[i]["ProjectID"].ToString(),
                            ActivitySubTypeID = dt.Rows[i]["ActivitySubTypeID1"].ToString(),
                            ActivitySubType = dt.Rows[i]["ActivitySubType"].ToString(),
                            Scheduled = dt.Rows[i]["Scheduled"].ToString(),
                            InProgress = dt.Rows[i]["InProcess"].ToString(),
                            Closed = dt.Rows[i]["Closed"].ToString(),
                            Completed = dt.Rows[i]["Completed"].ToString(),
                            Overdue = dt.Rows[i]["Overdue"].ToString(),
                        });
                    }
                }
                _Crm_Add_Activity._crm_lead_activity = ac;
                var jsonresult = Json(_Crm_Add_Activity, JsonRequestBehavior.AllowGet);
                jsonresult.MaxJsonLength = int.MaxValue;
                return jsonresult;
            }
            else if (Level == "4")
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        ac.Add(new crm_lead_activity()
                        {
                            ProjectId = dt.Rows[i]["Project_id"].ToString(),
                            Autoid = int.Parse(dt.Rows[i]["Autoid"].ToString()),
                            LeadThreadID = dt.Rows[i]["LeadThreadID"].ToString(),
                            websiteid = int.Parse(dt.Rows[i]["websiteid"].ToString()),
                            ActivityThreadID = dt.Rows[i]["ActivityThreadID"].ToString(),
                            ActivitySubTypeID = dt.Rows[i]["ActivitySubTypeID"].ToString(),
                            ActivityChannelID = dt.Rows[i]["ActivityChannelID"].ToString(),
                            ActivityDescription = dt.Rows[i]["ActivityDescription"].ToString(),
                            ActivityDate = dt.Rows[i]["ActivityDate"].ToString(),
                            sub_Description = dt.Rows[i]["sub_Description"].ToString(),
                            SubTypeImage = dt.Rows[i]["SubTypeImage"].ToString(),
                            ActivityStatus_Image = dt.Rows[i]["ActivityStatus_Image"].ToString(),
                            TypeImage = dt.Rows[i]["TypeImage"].ToString(),
                            thread_data_count = int.Parse(dt.Rows[i]["thread_data_count"].ToString()),
                            thread_review_count = int.Parse(dt.Rows[i]["thread_review_count"].ToString()),
                            Channel_Description = dt.Rows[i]["Channel_Description"].ToString(),
                            ColorCode = dt.Rows[i]["ColorCode"].ToString(),
                            Status_Description = dt.Rows[i]["Status_Description"].ToString(),
                            ActivityReport = dt.Rows[i]["Status_Report"].ToString(),
                            Activity_Status = dt.Rows[i]["Activity_Status"].ToString(),
                            Confirm_sts = dt.Rows[i]["Confirm_sts"].ToString(),
                            mobile = dt.Rows[i]["mobile"].ToString(),
                            leadstatusicon = dt.Rows[i]["leadstatusicon"].ToString(),
                            Leadname = dt.Rows[i]["Leadname"].ToString(),
                            Project = dt.Rows[i]["Project"].ToString(),
                            workprogress = dt.Rows[i]["workprogress"].ToString(),
                            Phonenumber = dt.Rows[i]["Phonenumber"].ToString(),
                            c_count = int.Parse(dt.Rows[i]["c_count"].ToString()),
                            stagedesc = dt.Rows[i]["stagedesc"].ToString(),
                            leadthreadper = dt.Rows[i]["leadthreadper"].ToString(),
                            tagcount = dt.Rows[i]["tagcount"].ToString(),
                            LeadCreateDate = dt.Rows[i]["LeadCreationDate"].ToString(),
                            StartDateTime = dt.Rows[i]["StartDateTime"].ToString(),
                            EndDateTime = dt.Rows[i]["EndDateTime"].ToString(),
                            Scheduled = dt.Rows[i]["Scheduled"].ToString(),
                            InProgress = dt.Rows[i]["InProgress"].ToString(),
                            Closed = dt.Rows[i]["Closed"].ToString(),
                            Completed = dt.Rows[i]["Completed"].ToString(),
                            Overdue = dt.Rows[i]["Overdue"].ToString(),
                            File_text = dt.Rows[i]["File_text"].ToString(),
                            File_type = dt.Rows[i]["File_type"].ToString(),
                            associate = dt.Rows[i]["associate"].ToString(),
                        });
                    }
                }
                _Crm_Add_Activity._crm_lead_activity = ac;
                var jsonresult = Json(_Crm_Add_Activity, JsonRequestBehavior.AllowGet);
                jsonresult.MaxJsonLength = int.MaxValue;
                return jsonresult;
            }

            return null;



        }



        public async Task<JsonResult> crm_ShowActivityProject(string WebsiteID, string AssociateID, string ProjectId, string activitytypeid, string activitystatusid, string activityconfirmationID, string workflowstage, string leadstatus, string fromdate, string todate, string ApplicantID, int index, string agencyid, string developerid, string reveiws, string tags, string visit, string city_id)
        {
            var model = new Add_Show_crm_projectFeed();
            List<Class_Show_crm_projectFeed> list = new List<Class_Show_crm_projectFeed>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.show_associate_activityproject @WebsiteID='" + WebsiteID + "',@AssociateID='" + AssociateID + "',@ProjectId='" + ProjectId + "', @activitytypeid='" + activitytypeid + "',@activitystatusid='" + activitystatusid + "',@activityconfirmationID='" + activityconfirmationID + "', @workflowstage='" + workflowstage + "', @leadstatus='" + leadstatus + "',@fromdate='" + fromdate + "',@todate='" + todate + "',@ApplicantID='" + ApplicantID + "',@index='" + index + "',@agencyID='" + agencyid + "',@developerID='" + developerid + "',@reviews='" + reveiws + "',@tags='" + tags + "',@visit='" + visit + "',@city_id='" + city_id + "' ");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Class_Show_crm_projectFeed()
                    {
                        LeadTagValue = dt.Rows[i]["Project_id"].ToString(),
                        Logo = dt.Rows[i]["Logo"].ToString(),
                        name = dt.Rows[i]["Project"].ToString(),
                        total = dt.Rows[i]["total"].ToString(),
                       // LeadThreadID= dt.Rows[i]["LeadthreadID"].ToString(),
                    });
                }
            }
            model._Class_Show_crm_projectFeed = list;
            var jsonresult = Json(model, JsonRequestBehavior.AllowGet);
            jsonresult.MaxJsonLength = int.MaxValue;
            return jsonresult;
        }


        public async Task<ActionResult> Show_crm_projectFeedMessage(string applicant_id, string agency_id, string developer_id, string project_id, string status, string Leadtagvalue, string projecttypeid, string locality, int index, string date, string date1, string associate_id, string Stage, string campaignId, string mediaid, string source, string city_id, string search)
        {
            var model = new Add_Show_crm_projectFeed();

            List<Class_Show_crm_projectFeed> list = new List<Class_Show_crm_projectFeed>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.crm_projectFeedmessage '" + applicant_id + "','" + agency_id + "','" + developer_id + "','" + project_id + "','" + status + "','" + Leadtagvalue + "','" + date + "','" + date1 + "','" + associate_id + "','" + locality + "','" + projecttypeid + "','" + Stage + "','" + campaignId + "','" + mediaid + "','" + source + "','" + index + "','" + city_id + "','" + search + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Class_Show_crm_projectFeed()
                    {

                        name = dt.Rows[i]["name"].ToString(),
                        message = dt.Rows[i]["FeedFormattedText"].ToString(),
                        SentDateTime = dt.Rows[i]["SentDateTime"].ToString(),
                        Time = dt.Rows[i]["Time"].ToString(),
                        SystemFeedEventType_ID = dt.Rows[i]["SystemFeedEventType_ID"].ToString(),
                        Feedtype = dt.Rows[i]["Feedtype"].ToString(),
                        associate = dt.Rows[i]["associate"].ToString(),
                        ContactID = dt.Rows[i]["ContactID"].ToString(),
                        LeadThreadID = dt.Rows[i]["LeadThreadID"].ToString(),
                        mobile = dt.Rows[i]["mobile"].ToString(),
                        AssociateID = dt.Rows[i]["AssociateID"].ToString(),
                        countdata = int.Parse(dt.Rows[i]["countdata"].ToString()),
                        SystemFeed_ID = int.Parse(dt.Rows[i]["SystemFeed_ID"].ToString()),
                    });
                }
            }
            model._Class_Show_crm_projectFeed = list;

            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Deletecrm_SystemFeedStatus(int SystemFeed_ID, string Associate_ID)
        {

            string msg = "";
            int i = con.InsertUpdateCommand(" delete from glivebooks.dbo.crm_SystemFeedStatus where SystemFeed_ID='" + SystemFeed_ID + "' and Associate_ID='" + Associate_ID + "'");
            if (i > 0)
            {
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }

            return Json(msg, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> Re_Show_agencypayments(string agency_id)
        {
            var model = new Add_Show_crm_projectFeed();

            List<Class_Show_agencypayments> list = new List<Class_Show_agencypayments>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.Show_agencypayments @Agencyid='" + agency_id + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Class_Show_agencypayments()
                    {

                        Agencyid = dt.Rows[i]["Agencyid"].ToString(),
                        Billid = dt.Rows[i]["Billid"].ToString(),
                        Developerid = dt.Rows[i]["Developerid"].ToString(),
                        Currency = dt.Rows[i]["Currency"].ToString(),
                        netamount = dt.Rows[i]["netamount"].ToString(),
                        Paymentamount = dt.Rows[i]["Paymentamount"].ToString(),
                        Paymentdate = dt.Rows[i]["Paymentdate"].ToString(),
                        PaymentId = dt.Rows[i]["PaymentId"].ToString(),
                        PaymentinstrumentBank = dt.Rows[i]["PaymentinstrumentBank"].ToString(),
                        Paymentinstrumentid = dt.Rows[i]["Paymentinstrumentid"].ToString(),
                        Paymentinstrumentnumber = dt.Rows[i]["Paymentinstrumentnumber"].ToString(),
                        Tds = dt.Rows[i]["Tds"].ToString(),
                    });
                }
            }
            model._Class_Show_agencypayments = list;

            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> Insertcrm_SystemFeed(string LeadThreadID, string FeedFormattedText)
        {

            string msg = "";
            int i = con.InsertUpdateCommand(" exec glivebooks.dbo.crm_InsertSystemFeed @Website_ID=3,@SystemFeedEventType_ID=14,@LeadThreadID='" + LeadThreadID + "',@FeedFormattedText='" + FeedFormattedText + "',@Target_ID='" + LeadThreadID + "',@FeedObjectType_ID=1,@FeedObject='Text'");
            if (i > 0)
            {
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }

            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Re_crm_ActivitySubTypeReminders(string ActivitytypeID, string ActivitysubtypeID)
        {
            var model = new Add_Showcrm_ActivitySubTypeReminders();

            List<Class_Showcrm_ActivitySubTypeReminders> list = new List<Class_Showcrm_ActivitySubTypeReminders>();
            DataTable dt = await con.GetRecord("select * from glivebooks.dbo.crm_ActivitySubTypeReminders where  ActivitysubtypeID='" + ActivitysubtypeID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Class_Showcrm_ActivitySubTypeReminders()
                    {
                        ActivitySubTypeID = dt.Rows[i]["ActivitySubTypeID"].ToString(),
                        ActivityTypeID = dt.Rows[i]["ActivityTypeID"].ToString(),
                        AutoID = dt.Rows[i]["AutoID"].ToString(),
                        ReminderType = dt.Rows[i]["ReminderType"].ToString(),
                        MinutesBefore = dt.Rows[i]["MinutesBefore"].ToString(),
                    });
                }
            }
            model._Class_Showcrm_ActivitySubTypeReminders = list;

            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public async Task<JsonResult> crm_ShowAssociateActivityDate(string WebsiteID, string AssociateID, string ProjectId, string activitytypeid, string activitystatusid, string activityconfirmationID, string workflowstage, string leadstatus, string fromdate, string todate, string ApplicantID, int index, string agencyid, string developerid, string reveiws, string tags, string visit, string city_id)
        {
            Crm_Add_Activity _Crm_Add_Activity = new Crm_Add_Activity();
            List<crm_lead_activity> ac = new List<crm_lead_activity>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.show_associate_activityDate @WebsiteID='" + WebsiteID + "',@AssociateID='" + AssociateID + "',@ProjectId='" + ProjectId + "', @activitytypeid='" + activitytypeid + "',@activitystatusid='" + activitystatusid + "',@activityconfirmationID='" + activityconfirmationID + "', @workflowstage='" + workflowstage + "', @leadstatus='" + leadstatus + "',@fromdate='" + fromdate + "',@todate='" + todate + "',@ApplicantID='" + ApplicantID + "',@index='" + index + "',@agencyID='" + agencyid + "',@developerID='" + developerid + "',@reviews='" + reveiws + "',@tags='" + tags + "',@visit='" + visit + "',@city_id='" + city_id + "' ");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ac.Add(new crm_lead_activity()
                    {
                        StartDateTime = dt.Rows[i]["StartDateTime"].ToString(),
                        Scheduled = dt.Rows[i]["Scheduled"].ToString(),
                        InProgress = dt.Rows[i]["InProgress"].ToString(),
                        Closed = dt.Rows[i]["Closed"].ToString(),
                        Completed = dt.Rows[i]["Completed"].ToString(),
                        Overdue = dt.Rows[i]["Overdue"].ToString(),
                    });
                }
            }
            _Crm_Add_Activity._crm_lead_activity = ac;
            return Json(_Crm_Add_Activity, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> Show_crm_projectPipeline(string applicant_id, string agency_id, string developer_id, string status, string Leadtagvalue, string projecttypeid, string locality, int index, string date, string date1, string associate_id, string Stage, string campaignId, string mediaid, string source, string city_id, string search,string PipelineThreshold1,string PipelineThreshold2)
        {
            var model = new Add_Show_crm_projectFeed();
            if (Stage == "0")
            {
                Stage = "";
            }
            List<Class_Show_crm_projectFeed> list = new List<Class_Show_crm_projectFeed>();
            //DataTable dt = await con.GetRecord("exec glivebooks.dbo.crm_projectPipeline '" + applicant_id + "','" + agency_id + "','" + developer_id + "','" + status + "','" + Leadtagvalue + "','" + date + "','" + date1 + "','" + associate_id + "','" + locality + "','" + projecttypeid + "','" + Stage + "','" + campaignId + "','" + mediaid + "','" + source + "','" + index + "','" + city_id + "','" + search + "'");
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.crm_projectPipeline '" + applicant_id + "','" + agency_id + "','" + developer_id + "','" + date + "','" + date1 + "','" + Leadtagvalue + "','" + associate_id + "','" + projecttypeid + "','" + Stage + "','" + status + "','" + locality + "','" + campaignId + "','" + mediaid + "','" + source + "','" + search + "','"+ PipelineThreshold1 + "','"+ PipelineThreshold2 + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Class_Show_crm_projectFeed()
                    {
                        LeadTagValue = dt.Rows[i]["LeadTagValue"].ToString(),
                        Logo = dt.Rows[i]["Logo"].ToString(),
                        name = dt.Rows[i]["name"].ToString(),
                        total = dt.Rows[i]["total"].ToString()
                    });
                }
            }

            model._Class_Show_crm_projectFeed = list;

            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> crm_DeleteFeedAll(string applicantId, string projectID)
        {
            string msg = "";
            int i = con.InsertUpdateCommand(" exec glivebooks.dbo.crm_DeleteFeedAll @applicantId='" + applicantId + "',@projectID='" + projectID + "'");
            if (i > 0)
            {
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }

            return Json(msg, JsonRequestBehavior.AllowGet);
        }


        public void sendnotification(string deviceid, string message)
        {
            try
            {
                string applicationID = "AAAA4KjfvU0:APA91bHoVzwGla6d4_vswR7Y2TdGErC8c35JTCPTUPOH8lngf-IsXeENPeZmvqkMOQA84rPsMvWXRVNvXdJGyKAv0o58a3bnYDLMCDz6ecdxqmmz719l57ndzijvkQ1AzEUfwiqSo83c";

                string senderId = "964905909581";

                string deviceId = deviceid;

                WebRequest tRequest = WebRequest.Create("https://fcm.googleapis.com/fcm/send");
                tRequest.Method = "post";
                tRequest.ContentType = "application/json";
                var data = new
                {
                    to = deviceId,
                    notification = new
                    {
                        body = message,
                        title = "Oxyzen Homes",
                        sound = "Enabled"

                    }
                };
                var serializer = new JavaScriptSerializer();
                var json = serializer.Serialize(data);
                Byte[] byteArray = Encoding.UTF8.GetBytes(json);
                tRequest.Headers.Add(string.Format("Authorization: key={0}", applicationID));
                tRequest.Headers.Add(string.Format("Sender: id={0}", senderId));
                tRequest.ContentLength = byteArray.Length;
                using (Stream dataStream = tRequest.GetRequestStream())
                {
                    dataStream.Write(byteArray, 0, byteArray.Length);
                    using (WebResponse tResponse = tRequest.GetResponse())
                    {
                        using (Stream dataStreamResponse = tResponse.GetResponseStream())
                        {
                            using (StreamReader tReader = new StreamReader(dataStreamResponse))
                            {
                                String sResponseFromServer = tReader.ReadToEnd();
                                string str = sResponseFromServer;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                string str = ex.Message;
            }
        }

        public async Task<ActionResult> getSalesPrice(string ProjectID, string InventoryID, string Project_Config_Id, string Totalvalue, string BasicAreaTypeID)
        {
            var SalesPrice = "";

            DataTable dtprice = await con.GetRecord(" exec FindTotalValue @ProjectID='" + ProjectID + "',@Building_Id='',@Wing_ID='',@Floor_LayoutID='',@UnitID='',@FloorID='',@InventoryID='" + InventoryID + "',@Project_Config_Id='" + Project_Config_Id + "',@Totalvalue='" + Totalvalue + "',@BasicAreaTypeID='" + BasicAreaTypeID + "' ");
            if (dtprice.Rows.Count > 0)
            {
                SalesPrice = dtprice.Rows[0]["salesprice"].ToString();
            }

            return Json(SalesPrice, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> get_salablewithproject(string Inventory_ID)
        {
            Addsalablewithprojectconfigid _Addsalablewithprojectconfigid = new Addsalablewithprojectconfigid();
            List<salablewithprojectconfigid> ac = new List<salablewithprojectconfigid>();
            DataTable dt = await con.GetRecord("exec get_salablewithproject @Inventory_ID='" + Inventory_ID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ac.Add(new salablewithprojectconfigid()
                    {
                        Project_Config_Id = int.Parse(dt.Rows[i]["Project_Config_Id"].ToString()),
                        Salable_Area = dt.Rows[i]["Salable_Area"].ToString()
                    });
                }
            }
            _Addsalablewithprojectconfigid._salablewithprojectconfigid = ac;
            return Json(_Addsalablewithprojectconfigid, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> get_ApplicantwithProject(string Applicant_id,string Project_id)
        {
            get_ApplicantwithProject _model = new get_ApplicantwithProject();
            //DataSet dt = con.GetRecordWithDataset("exec get_ApplicantwithProject @Applicant_id='" + Applicant_id + "',@Project_id='"+ Project_id + "'");
            //if (dt.Tables[0].Rows.Count>0)
            //{
            //    _model.Name = dt.Tables[0].Rows[0]["Name"].ToString();
            //    _model.Project_Logo = dt.Tables[0].Rows[0]["Project_Logo"].ToString();           
            //}
            //if (dt.Tables[1].Rows.Count > 0)
            //{
            //    _model.email = dt.Tables[1].Rows[0]["email"].ToString();
            //    _model.full_name = dt.Tables[1].Rows[0]["full_name"].ToString();
            //    _model.mobile = dt.Tables[1].Rows[0]["mobile"].ToString();
            //    _model.activitythreadID = dt.Tables[1].Rows[0]["activitythreadID"].ToString();
            //}       
            DataSet dt = con.GetRecordWithDataset("exec oxyzen_homes.dbo.getlistingassociatedetail '" + Project_id + "','','','','','','','" + Applicant_id + "'");
            if (dt.Tables[0].Rows.Count > 0)
            {
                _model.Name = dt.Tables[0].Rows[0]["project"].ToString();
                _model.Project_Logo = dt.Tables[0].Rows[0]["Logo"].ToString();
                _model.email = dt.Tables[0].Rows[0]["Associate_email"].ToString();
                _model.full_name = dt.Tables[0].Rows[0]["Associatename"].ToString();
                _model.mobile = dt.Tables[0].Rows[0]["Associatmobile"].ToString();
                //_model.activitythreadID = dt.Tables[1].Rows[0]["activitythreadID"].ToString();
            }
            return Json(_model, JsonRequestBehavior.AllowGet);
        }
        

        public async Task<ActionResult> GetCampaign_name(string websiteID)
        {
            var model = new Add_City_name();

            List<Campaign_type> list = new List<Campaign_type>();
            DataTable dt = await con.GetRecord("select campaignID,CampaignDescription from glivebooks.dbo.crm_Campaign where websiteID='" + websiteID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Campaign_type()
                    {

                        Campaign_id = dt.Rows[i]["campaignID"].ToString(),
                        Campaign_name = dt.Rows[i]["CampaignDescription"].ToString(),
                    });
                }
            }

            model._Campaign_name = list;

            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> GetCampaign_purpose()
        {
            var model = new Add_City_name();

            List<Campaign_type> list = new List<Campaign_type>();
            DataTable dt = await con.GetRecord("select ListCampaignPurpose_ID,ListCampaignPurpose from glivebooks.dbo.crm_ListCampaignPurpose");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Campaign_type()
                    {

                        Campaign_id = dt.Rows[i]["ListCampaignPurpose_ID"].ToString(),
                        Campaign_name = dt.Rows[i]["ListCampaignPurpose"].ToString(),
                    });
                }
            }

            model._Campaign_name = list;

            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> GetCampaign_Status()
        {
            var model = new Add_City_name();

            List<Campaign_type> list = new List<Campaign_type>();
            DataTable dt = await con.GetRecord("select CampaignStatus_ID,CampaignStatus from glivebooks.dbo.crm_ListCampaignStatus");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Campaign_type()
                    {

                        Campaign_id = dt.Rows[i]["CampaignStatus_ID"].ToString(),
                        Campaign_name = dt.Rows[i]["CampaignStatus"].ToString(),
                    });
                }
            }

            model._Campaign_name = list;

            return Json(model, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> CreateListname(string NameDescription, string ListCreatorID, string ListSourceID, string SourceText, string ListMediaId, string FileName,string AgencyID,string DeveloperID)
        {
            string EntityTypeID = "";
            string EntityID = "";
            if (AgencyID == "" && DeveloperID !="")
            {
                EntityTypeID = "Deevloper";
                EntityID = DeveloperID;
            }
            else if(AgencyID !="" && DeveloperID == "")
            {
                EntityTypeID = "Agency";
                EntityID = AgencyID;
            }
            string msg = "";
            
            DataTable dt =await con.GetRecord("declare @ReturnMessage varchar(100) ;exec glivebooks.dbo.crm_createListname 3,'" + NameDescription + "','" + ListCreatorID + "','" + ListSourceID + "','" + SourceText + "','" + ListMediaId + "','" + FileName + "','" + EntityTypeID + "','" + EntityID + "',@ReturnMessage=@ReturnMessage output;select isnull(@ReturnMessage,'')as ReturnMessage");
            if (dt.Rows.Count > 0)
            {
                msg = dt.Rows[0][0].ToString();
            }
           
              //= con.InsertUpdateCommand();


            return Json(msg, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> CreateListQuery(string ListNameID, string FilterName, string Filtervalue1, string Filtervalue2)
        {
            string msg = "";
            int i = 0;
            string[] ProjectID;
            string[] AssociateID;
            string[] Projecttype;
            string[] LeadThreadStageID;
            string[] LocalityID;
            string[] MediaTypeID;
            if (FilterName == "ProjectID")
            {
                ProjectID = Filtervalue1.Split(',');
                if (ProjectID.Length > 0)
                {
                    foreach(var item in ProjectID)
                    {                        
                        i = con.InsertUpdateCommand("exec glivebooks.dbo.crm_InsertListQueryLines @ListNameID='" + ListNameID + "',@ListParameterName='" + FilterName + "',@ListFilterParameterValue1='" + item + "',@ListFilterParameterValue2='" + Filtervalue2 + "'");
                    }
                }
            }
            else if(FilterName== "AssociateID")
            {
                AssociateID = Filtervalue1.Split(',');
                if (AssociateID.Length > 0)
                {
                    foreach (var item in AssociateID)
                    {
                        i = con.InsertUpdateCommand("exec glivebooks.dbo.crm_InsertListQueryLines @ListNameID='" + ListNameID + "',@ListParameterName='" + FilterName + "',@ListFilterParameterValue1='" + item + "',@ListFilterParameterValue2='" + Filtervalue2 + "'");
                    }
                }
            }
            else if (FilterName == "Projecttype")
            {
                Projecttype = Filtervalue1.Split(',');
                if (Projecttype.Length > 0)
                {
                    foreach (var item in Projecttype)
                    {
                        i = con.InsertUpdateCommand("exec glivebooks.dbo.crm_InsertListQueryLines @ListNameID='" + ListNameID + "',@ListParameterName='" + FilterName + "',@ListFilterParameterValue1='" + item + "',@ListFilterParameterValue2='" + Filtervalue2 + "'");
                    }
                }
            }
            else if (FilterName == "LeadThreadStageID")
            {
                LeadThreadStageID = Filtervalue1.Split(',');
                if (LeadThreadStageID.Length > 0)
                {
                    foreach (var item in LeadThreadStageID)
                    {
                        i = con.InsertUpdateCommand("exec glivebooks.dbo.crm_InsertListQueryLines @ListNameID='" + ListNameID + "',@ListParameterName='" + FilterName + "',@ListFilterParameterValue1='" + item + "',@ListFilterParameterValue2='" + Filtervalue2 + "'");
                    }
                }
            }
            else if (FilterName == "LocalityID")
            {
                LocalityID = Filtervalue1.Split(',');
                if (LocalityID.Length > 0)
                {
                    foreach (var item in LocalityID)
                    {
                        i = con.InsertUpdateCommand("exec glivebooks.dbo.crm_InsertListQueryLines @ListNameID='" + ListNameID + "',@ListParameterName='" + FilterName + "',@ListFilterParameterValue1='" + item + "',@ListFilterParameterValue2='" + Filtervalue2 + "'");
                    }
                }
            }
            else if (FilterName == "MediaTypeID")
            {
                MediaTypeID = Filtervalue1.Split(',');
                if (MediaTypeID.Length > 0)
                {
                    foreach (var item in MediaTypeID)
                    {
                        i = con.InsertUpdateCommand("exec glivebooks.dbo.crm_InsertListQueryLines @ListNameID='" + ListNameID + "',@ListParameterName='" + FilterName + "',@ListFilterParameterValue1='" + item + "',@ListFilterParameterValue2='" + Filtervalue2 + "'");
                    }
                }
            }
            else if(FilterName=="Date")
            {
                string[] date = Filtervalue1.Split('-');
                string finaldate ="";
                string[] date1 = Filtervalue2.Split('-');
                string finaldate1 = "";
                if (int.Parse(date[0]) < 10)
                {
                    date[0] = "0" + date[0];
                    finaldate = date[2] +"-"+ date[1] + "-" + date[0];
                }
                else
                {
                    finaldate = date[2] + "-" + date[1] + "-" + date[0];
                }
                if (int.Parse(date1[0]) < 10)
                {
                    date1[0] = "0" + date1[0];
                    finaldate1 = date1[2] + "-" + date1[1] + "-" + date1[0];
                }
                else
                {
                    finaldate1 = date1[2] + "-" + date1[1] + "-" + date1[0];
                }
                i = con.InsertUpdateCommand("exec glivebooks.dbo.crm_InsertListQueryLines @ListNameID='" + ListNameID + "',@ListParameterName='" + FilterName + "',@ListFilterParameterValue1='" + finaldate + "',@ListFilterParameterValue2='" + finaldate1 + "'");
            }
            else
            {
                i = con.InsertUpdateCommand("exec glivebooks.dbo.crm_InsertListQueryLines @ListNameID='" + ListNameID + "',@ListParameterName='" + FilterName + "',@ListFilterParameterValue1='" + Filtervalue1 + "',@ListFilterParameterValue2='" + Filtervalue2 + "'");
            }


            //int i = con.InsertUpdateCommand("insert into glivebooks.dbo.crm_listquery(ListNameID,ListFilterParameter,ListFilterParametervalue,ListFilterParametervalue1)values('" + ListNameID + "','" + FilterName + "','" + Filtervalue1 + "','" + Filtervalue2 + "')");
            if (i > 0)
            {
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }
      
        public async Task<ActionResult> CreateActivityrefrence(string LeadThreadID, string WebsiteID, string ActivityThreadID, string Text, string URL, string ActivityfileType, string ActivityContent, string MailID, string Associate_ID, string File_type)
        {
            string msg = "";
            int i = con.InsertUpdateCommand("insert into glivebooks.dbo.Crm_ActivityReferences(LeadThreadID,WebsiteID,ActivityThreadID,Text,URL,ActivityfileType,ActivityContent,MailID,Associate_ID,File_type)values('" + LeadThreadID + "','" + WebsiteID + "','" + ActivityThreadID + "','" + Text + "','" + URL + "','" + ActivityfileType + "','" + ActivityContent + "','" + MailID + "','" + Associate_ID + "','" + File_type + "')");
            if (i > 0)
            {
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }
       

        public void GetCheckElement(string TargetTagValues)
        {
            string[] values = TargetTagValues.Split(',');
        }

        public async Task<ActionResult> CreateActivityCampaign(string ListNameID, string CampaignDescription, string ListCampaignPurpose_id, string CampaignStatus_ID, string Fromdate, string todate, string TargetTagValues, string ActivitySubType,string CampaignCreatorID,string AgencyID, string DeveloperID, string ListCampaignID)
        {
            string msg = "";
            string CampaignByEntityTypeID = "";
            string CampaignByEntityID = "";
            string[] values = TargetTagValues.Split(',');
            if (AgencyID!=""&& DeveloperID == "")
            {
                CampaignByEntityTypeID = "Agency";
                CampaignByEntityID = AgencyID;
            }
            else if(AgencyID==""&& DeveloperID != "")
            {
                CampaignByEntityTypeID = "Developer";
                CampaignByEntityID = DeveloperID;
            } 

            DataTable dt =await con.GetRecord("declare @ReturnMessage varchar(100);exec glivebooks.dbo.[Crm_Insert_Update_ListCampaigns] @WebsiteID=3,@CampaignCreatorID='" + CampaignCreatorID + "', @CampaignByEntityTypeID='"+ CampaignByEntityTypeID + "', @CampaignByEntityID='"+ CampaignByEntityID + "',@ListNameID ='" + ListNameID + "',@CampaignDescription='" + CampaignDescription + "',@ListCampaignPurpose_Id='" + ListCampaignPurpose_id + "',@CampaignStatus_ID='" + CampaignStatus_ID + "',@ListCampaignID='"+ ListCampaignID + "', @Fromdate='" + Fromdate + "',@todate='" + todate + "', @TargetActivitySubtype ='" + ActivitySubType + "',@ReturnMessage=@ReturnMessage output;select isnull(@ReturnMessage,'')as ReturnMessage");
            
            
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0][0].ToString() != "Campaign Already Exists")
                {
                    con.InsertUpdateCommand("insert into glivebooks.dbo.crm_ListTargettags(ListNameID,ListCampaignID,ListTargerTagTypeID,Tagvalue)values('" + ListNameID + "','" + dt.Rows[0][0].ToString() + "','ProjectID','" + values[0] + "')");
                }
                else
                {
                    msg = "Campaign Already Exists";
                }
                
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> ShowChatproject(string WebsiteID, string AssociateID, string project_id, string activitystatusid, string fromdate, string todate, string ApplicantID, string leadstatusid, string buildingid, string unitid, string configurationid, string agencyid, string developerid, string city_id)
        {
            var model = new Add_Show_crm_projectFeed();
            List<Class_Show_crm_projectFeed> list = new List<Class_Show_crm_projectFeed>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.[crm_Chatproject] @WebsiteID='" + WebsiteID + "',@AssociateID='" + AssociateID + "',@project_id ='" + project_id + "',@activitystatusid='" + activitystatusid + "',@fromdate='" + fromdate + "',@todate='" + todate + "',@ApplicantID='" + ApplicantID + "',@leadstatusid='" + leadstatusid + "',@buildingid='" + buildingid + "',@unitid='" + unitid + "',@configurationid='" + configurationid + "',@agencyid='" + agencyid + "',@developerid='" + developerid + "',@city_id='" + city_id + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Class_Show_crm_projectFeed()
                    {
                        LeadTagValue = dt.Rows[i]["Project_id"].ToString(),
                        Logo = dt.Rows[i]["Logo"].ToString(),
                        name = dt.Rows[i]["Project"].ToString(),
                        total = dt.Rows[i]["total"].ToString()
                    });
                }
            }
            model._Class_Show_crm_projectFeed = list;
            var jsonresult = Json(model, JsonRequestBehavior.AllowGet);
            jsonresult.MaxJsonLength = int.MaxValue;
            return jsonresult;
        }


        public async Task<ActionResult> ShowChatprojectID(string WebsiteID, string AssociateID, string project_id, string activitystatusid, string fromdate, string todate, string ApplicantID, string leadstatusid, string buildingid, string unitid, string configurationid, string agencyid, string developerid, string city_id)
        {
            var model = new Add_Show_crm_projectFeed();
            List<Class_Show_crm_projectFeed> list = new List<Class_Show_crm_projectFeed>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.[crm_ChatprojectID] @WebsiteID='" + WebsiteID + "',@AssociateID='" + AssociateID + "',@project_id ='" + project_id + "',@activitystatusid='" + activitystatusid + "',@fromdate='" + fromdate + "',@todate='" + todate + "',@ApplicantID='" + ApplicantID + "',@leadstatusid='" + leadstatusid + "',@buildingid='" + buildingid + "',@unitid='" + unitid + "',@configurationid='" + configurationid + "',@agencyid='" + agencyid + "',@developerid='" + developerid + "',@city_id='" + city_id + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Class_Show_crm_projectFeed()
                    {
                        LeadTagValue = dt.Rows[i]["Project_id"].ToString(),
                        Logo = dt.Rows[i]["Logo"].ToString(),
                        name = dt.Rows[i]["Project"].ToString(),
                        total = dt.Rows[i]["total"].ToString()
                    });
                }
            }
            model._Class_Show_crm_projectFeed = list;
            var jsonresult = Json(model, JsonRequestBehavior.AllowGet);
            jsonresult.MaxJsonLength = int.MaxValue;
            return jsonresult;
        }


        public async Task<ActionResult> ShowCampaignprojectByID(string Listid, string ApplicantID, string AgencyID, string DeveloperID,string ListCampaignID)
        {
            var model = new Class_Show_crm_CampaignList();
            List<Class_Show_crm_Campaign> list = new List<Class_Show_crm_Campaign>();
            string EntityTypeID = "";
            string EntityID = "";
            if (AgencyID == "" && DeveloperID != "")
            {
                EntityTypeID = "Developer";
                EntityID = DeveloperID;
            }
            else if (AgencyID != "" && DeveloperID == "")
            {
                EntityTypeID = "Agency";
                EntityID = AgencyID;
            }
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.[Crm_GetCampaingListByID] @ListCampaignID='" + ListCampaignID + "',@WebsiteID=3,@ListID='" + Listid + "',@LoginID='" + ApplicantID + "',@EntityTypeID='" + EntityTypeID + "',@EntityID='" + EntityID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Class_Show_crm_Campaign()
                    {
                        LIstName = dt.Rows[i]["LIstName"].ToString(),
                        Campaign = dt.Rows[i]["Campaign"].ToString(),
                        Purpose = dt.Rows[i]["Purpose"].ToString(),
                        Status = dt.Rows[i]["Status"].ToString(),
                        fromdate = dt.Rows[i]["fromdate"].ToString(),
                        todate = dt.Rows[i]["todate"].ToString(),
                        total = dt.Rows[i]["CurrentRecordTotTotal"].ToString(),
                        tagtype = dt.Rows[i]["TargetTagValue"].ToString(),
                        ListCampaignID = dt.Rows[i]["ListCampaignID"].ToString(),
                        ActivitySubType = dt.Rows[i]["ActivitySubType"].ToString(),
                        ConnectedCalls = dt.Rows[i]["ConnectedCalls"].ToString(),
                    });
                }
            }
            model.List = list;
            var jsonresult = Json(model, JsonRequestBehavior.AllowGet);
            jsonresult.MaxJsonLength = int.MaxValue;
            return jsonresult;
        }


        public async Task<ActionResult> ShowCampaignproject(string Listid, string ApplicantID, string AgencyID, string DeveloperID)
        {
            var model = new Class_Show_crm_CampaignList();
            List<Class_Show_crm_Campaign> list = new List<Class_Show_crm_Campaign>();
            string EntityTypeID = "";
            string EntityID = "";
            if(AgencyID=="" && DeveloperID != "")
            {
                EntityTypeID = "Developer";
                EntityID = DeveloperID;
            }
            else if(AgencyID!="" && DeveloperID == "")
            {
                EntityTypeID = "Agency";
                EntityID = AgencyID;
            }
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.[Crm_Get_List_Campaigns] @WebsiteID=3,@ListID='"+ Listid + "',@LoginID='"+ ApplicantID + "',@EntityTypeID='"+ EntityTypeID + "',@EntityID='"+ EntityID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Class_Show_crm_Campaign()
                    {
                        LIstName = dt.Rows[i]["LIstName"].ToString(),
                        Campaign = dt.Rows[i]["Campaign"].ToString(),
                        Purpose = dt.Rows[i]["Purpose"].ToString(),
                        Status = dt.Rows[i]["Status"].ToString(),
                        fromdate = dt.Rows[i]["fromdate"].ToString(),
                        todate = dt.Rows[i]["todate"].ToString(),
                        total = dt.Rows[i]["CurrentRecordTotTotal"].ToString(),
                        tagtype = dt.Rows[i]["TargetTagValue"].ToString(),
                        ListCampaignID = dt.Rows[i]["ListCampaignID"].ToString(),
                        ActivitySubType = dt.Rows[i]["ActivitySubType"].ToString(),
                        ConnectedCalls = dt.Rows[i]["ConnectedCalls"].ToString(),
                        TagValue = dt.Rows[i]["TagValue"].ToString(),
                    });
                }
            }
            model.List = list;
            var jsonresult = Json(model, JsonRequestBehavior.AllowGet);
            jsonresult.MaxJsonLength = int.MaxValue;
            return jsonresult;
        }
        public async Task<ActionResult> ShowLists(string Applicant_ID,string AgencyID,string DeveloperID)
        {
            var model = new Class_Show_crm_CampaignList();
            List<Class_Show_crm_Campaign> list = new List<Class_Show_crm_Campaign>();
            string EntityTypeID = "";
            string EntityType = "";
            if(AgencyID!="" && DeveloperID == "")
            {
                EntityTypeID = "Agency";
                EntityType = AgencyID;
            }
            else if(AgencyID == "" && DeveloperID != "")
            {
                EntityTypeID = "Developer";
                EntityType = DeveloperID;
            }

            DataTable dt = await con.GetRecord("exec glivebooks.dbo.[Crm_GetLists] 3,'"+ Applicant_ID + "','"+EntityTypeID+"','"+EntityType+"'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Class_Show_crm_Campaign()
                    {
                        LIstName = dt.Rows[i]["NameDescription"].ToString(),
                        Campaign = dt.Rows[i]["ListID"].ToString(),
                        Purpose = dt.Rows[i]["SourceIDw"].ToString(),
                        Status = dt.Rows[i]["filename"].ToString(),
                        fromdate = dt.Rows[i]["CreateDate"].ToString(),
                        total = dt.Rows[i]["MembersCount"].ToString(),
                        sourcetext = dt.Rows[i]["sourcetext"].ToString(),
                    });
                }
            }
            model.List = list;
            var jsonresult = Json(model, JsonRequestBehavior.AllowGet);
            jsonresult.MaxJsonLength = int.MaxValue;
            return jsonresult;
        }

        public async Task<ActionResult> ShowChat(string ContactID,int projectID)
        {
            var model = new Class_Show_crm_CampaignList();
            List<Class_Show_crm_Campaign> list = new List<Class_Show_crm_Campaign>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.[getChatDescription] '" + ContactID + "','" + projectID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new Class_Show_crm_Campaign()
                    {
                        LIstName = dt.Rows[i]["ActivityContent"].ToString(),
                        
                    });
                }
            }
            model.List = list;
            var jsonresult = Json(model, JsonRequestBehavior.AllowGet);
            jsonresult.MaxJsonLength = int.MaxValue;
            return jsonresult;
        }

        public async Task<ActionResult> Associate_detailpage(string ContactID, int projectID,string AssociateID)
        {
            Show_associatePage _Show_associatePage = new Show_associatePage();
            List<show_associatePage_details> ac = new List<show_associatePage_details>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.[Associate_detailpage] " + projectID + ",'" + ContactID + "','" + AssociateID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ac.Add(new show_associatePage_details()
                    {
                        ID = dt.Rows[i]["ID"].ToString(),
                        Associate_feedcount = dt.Rows[i]["Associate_feedcount"].ToString(),
                        Associate_name = dt.Rows[i]["Associate_name"].ToString(),
                        Applicant_name = dt.Rows[i]["Applicant_name"].ToString(),
                        AssociateID = dt.Rows[i]["AssociateID"].ToString(),
                        ApplicantID = dt.Rows[i]["ApplicantID"].ToString(),
                        date = dt.Rows[i]["date"].ToString(),
                        time = dt.Rows[i]["time"].ToString(),
                        ActivitythreadID = dt.Rows[i]["ActivitythreadID"].ToString(),
                        unreadcount = dt.Rows[i]["unreadcount"].ToString()
                    });
                }
            }
            _Show_associatePage._show_associatePage_details = ac;
            return Json(_Show_associatePage, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> Associate_detailpage_short(string ContactID, int projectID)
        {
            Show_associatePage _Show_associatePage = new Show_associatePage();
            List<show_associatePage_details> ac = new List<show_associatePage_details>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.[Associate_detailpage_short] " + projectID + ",'" + ContactID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ac.Add(new show_associatePage_details()
                    {
                        Associate_feedcount = dt.Rows[i]["Associate_feedcount"].ToString(),
                        Associate_name = dt.Rows[i]["Associate_name"].ToString(),
                        Applicant_name = dt.Rows[i]["Applicant_name"].ToString(),
                        AssociateID = dt.Rows[i]["AssociateID"].ToString(),
                        ApplicantID = dt.Rows[i]["ApplicantID"].ToString()
                    });
                }
            }
            _Show_associatePage._show_associatePage_details = ac;
            return Json(_Show_associatePage, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> get_AssociateToken(string Associate_id)
        {
            get_ApplicantwithProject _model = new get_ApplicantwithProject();      
            DataSet dt = con.GetRecordWithDataset("select isnull(chattokenkey,0)as Token from ode.dbo.contact_information where applicant_id='" + Associate_id + "'");
            if (dt.Tables[0].Rows.Count > 0)
            {
                _model.Name = dt.Tables[0].Rows[0]["Token"].ToString();
            }
            return Json(_model, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> InsertUpdateContactAlertKey(string ContactID, string WebsiteID, string DeviceID)
        {
            string msg = "";
            int i = con.InsertUpdateCommand(" exec ode.dbo.InsertUpdateContactAlertKey @ContactID='" + ContactID + "',@WebsiteID='" + WebsiteID + "' ,@DeviceID='" + DeviceID + "'");
            if (i > 0)
            {
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);

        }
        public async Task<ActionResult> get_NotificationChatData(string ActivitythreadID)
        {
            NotificationChatData _model = new NotificationChatData();
            DataSet dt = con.GetRecordWithDataset("exec glivebooks.dbo.GetnotificationData @ActivitythreadID='" + ActivitythreadID + "'");
            if (dt.Tables[0].Rows.Count > 0)
            {
                _model.applicantID = dt.Tables[0].Rows[0]["applicantID"].ToString();
                _model.AssociateID = dt.Tables[0].Rows[0]["AssociateID"].ToString();
                _model.feedcount = dt.Tables[0].Rows[0]["feedcount"].ToString();
                _model.applicant_name = dt.Tables[0].Rows[0]["applicant_name"].ToString();
                _model.Associate_name = dt.Tables[0].Rows[0]["Associate_name"].ToString();
                _model.ProjectID = dt.Tables[0].Rows[0]["ProjectID"].ToString();
                _model.ThreadID = dt.Tables[0].Rows[0]["ThreadID"].ToString();
    }
            return Json(_model, JsonRequestBehavior.AllowGet);

        }
        public async Task<ActionResult> insert_crm_ListMembersusing_Proc(string ListNameID, string agency_id, string developer_id, string city_id)
        {
            string msg = "";
            //int i = con.InsertUpdateCommand(" exec glivebooks.dbo.[insert_crm_ListMembers] @ListNameID='" + ListNameID + "',@agency_id='" + agency_id + "' ,@developer_id='" + developer_id + "',@city_id='" + city_id + "'");
            int i = con.InsertUpdateCommand(" exec glivebooks.dbo.[crm_insert_ListMembers] @WebsiteID=3,@ListNameID='" + ListNameID + "'");
            if (i > 0)
            {
                msg = "Success";
            }
            else
            {
                msg = "Error";
            }
            return Json("Inserted", JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> Get_crm_calllogcount(string Listcampaignid, string Listnameid)
        {
            Calllog_count _Calllog_count = new Calllog_count();
            List<Calllog_count> _get_Calllog_count = new List<Calllog_count>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.[Crm_Get_calllogs] @Listcampaignid='" + Listcampaignid + "',@Listnameid='" + Listnameid + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _get_Calllog_count.Add(new Calllog_count()
                    {
                        Caller_Name = dt.Rows[i]["Name"].ToString(),
                        Completed_Call = dt.Rows[i]["Completed_Call"].ToString(),
                        Pending_Call = dt.Rows[i]["Pending_Call"].ToString(),
                        Telecallerid = dt.Rows[i]["Telecallerid"].ToString(),
                        Total_Call = dt.Rows[i]["Total_Call"].ToString(),
                    });
                }
            }
            _Calllog_count._get_Calllog_count = _get_Calllog_count;
            return Json(_Calllog_count, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> Crm_GetCampainExcelData(string Listid, string ListCampaignID, string applicant)
        {
            CampainExcelData _CampainExcelData = new CampainExcelData();
            List<CampainExcelData> _List = new List<CampainExcelData>();
            
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.Crm_GetCampainExcelData @ListID='" + Listid + "',@ListCampaignID='" + ListCampaignID + "',@applicant='" + applicant + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    
                    _List.Add(new CampainExcelData()
                    {
                        LIstName = dt.Rows[i]["LIstName"].ToString(),
                        Campaign = dt.Rows[i]["Campaign"].ToString(),
                        Caller_Name = dt.Rows[i]["Name"].ToString(),
                        Purpose = dt.Rows[i]["Purpose"].ToString(),
                        Status = dt.Rows[i]["Status"].ToString(),
                        fromdate = dt.Rows[i]["fromdate"].ToString(),
                        todate = dt.Rows[i]["todate"].ToString(),
                        total = dt.Rows[i]["total"].ToString(),
                        Name = dt.Rows[i]["Name"].ToString(),
                        emailid = dt.Rows[i]["emailid"].ToString(),
                        Information = dt.Rows[i]["Information"].ToString(),
                        telephone = dt.Rows[i]["telephone"].ToString(),
                        title = dt.Rows[i]["title"].ToString(),
                        RecNo = dt.Rows[i]["RecNo"].ToString(),
                        Projectid = dt.Rows[i]["Projectid"].ToString(),
                        Projectname = dt.Rows[i]["Projectname"].ToString(),
                        ContactID = dt.Rows[i]["ContactID"].ToString(),
                        nextdatetime = dt.Rows[i]["nextdatetime"].ToString(),
                        Lastdatetime = dt.Rows[i]["Lastdatetime"].ToString(),
                        Lastaction = dt.Rows[i]["Lastaction"].ToString(),
                    });
                }
            }
            _CampainExcelData.List = _List;
            return Json(_CampainExcelData, JsonRequestBehavior.AllowGet);

        }



        public async Task<ActionResult> Crm_find_list_campaign(string ListCampaignID, string searchtext)
        {
            CampainExcelData _CampainExcelData = new CampainExcelData();
            List<CampaignComments> _List_CampaignComments = new List<CampaignComments>();
            List<CampaignActions> _List_CampaignActions = new List<CampaignActions>();
            List<CampainExcelData> _List = new List<CampainExcelData>();
            DataSet dt = con.GetRecordWithDataset("exec glivebooks.dbo.Crm_find_list_campaign @WebsiteID=3,@listCampaignID='" + ListCampaignID + "',@SearchText='" + searchtext + "'");
            if (dt.Tables.Count > 0)
            {
                for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
                {
                    _List.Add(new CampainExcelData()
                    {
                        //LIstName = dt.Tables[0].Rows[i]["LIstName"].ToString(),
                        //Campaign = dt.Tables[0].Rows[i]["Campaign"].ToString(),
                        //Caller_Name = dt.Tables[0].Rows[i]["Name"].ToString(),
                        //Purpose = dt.Tables[0].Rows[i]["Purpose"].ToString(),
                        //Status = dt.Tables[0].Rows[i]["Status"].ToString(),
                        // fromdate = dt.Tables[0].Rows[i]["fromdate"].ToString(),
                        //todate = dt.Tables[0].Rows[i]["todate"].ToString(),
                        //total = dt.Tables[0].Rows[i]["total"].ToString(),
                        Name = dt.Tables[0].Rows[i]["Name"].ToString(),
                        emailid = dt.Tables[0].Rows[i]["emailid"].ToString(),
                        Information = dt.Tables[0].Rows[i]["Information"].ToString(),
                        telephone = dt.Tables[0].Rows[i]["telephone"].ToString(),
                        title = dt.Tables[0].Rows[i]["title"].ToString(),
                        RecNo = dt.Tables[0].Rows[i]["RecNo"].ToString(),
                        CallLogID = dt.Tables[0].Rows[i]["CallLogID"].ToString(),
                        //Projectid = dt.Tables[0].Rows[i]["Projectid"].ToString(),
                        //Projectname = dt.Tables[0].Rows[i]["Projectname"].ToString(),
                        ContactID = dt.Tables[0].Rows[i]["ContactID"].ToString(),
                        ActionID = dt.Tables[0].Rows[i]["ActionID"].ToString(),
                        Outcome = dt.Tables[0].Rows[i]["Outcome"].ToString(),
                        ActionOn = dt.Tables[0].Rows[i]["ActionOn1"].ToString(),
                        Action = dt.Tables[0].Rows[i]["Action1"].ToString(),
                        //nextdatetime = dt.Tables[0].Rows[i]["nextdatetime"].ToString(),
                        //Lastdatetime = dt.Tables[0].Rows[i]["Lastdatetime"].ToString(),
                        //Lastaction = dt.Tables[0].Rows[i]["Lastaction"].ToString(),
                    });
                }
                for (int j = 0; j < dt.Tables[1].Rows.Count; j++)
                {
                    _List_CampaignComments.Add(new CampaignComments()
                    {
                        Comments = dt.Tables[1].Rows[j]["comments"].ToString(),
                    });
                }
                for (int i = 0; i < dt.Tables[2].Rows.Count; i++)
                {
                    _List_CampaignActions.Add(new CampaignActions()
                    {
                        WebsiteID = dt.Tables[2].Rows[i]["WebsiteID"].ToString(),
                        CallLogID = dt.Tables[2].Rows[i]["CallLogID"].ToString(),
                        CallDateTime = dt.Tables[2].Rows[i]["CallDateTime"].ToString(),
                        ActionID = dt.Tables[2].Rows[i]["ActionID"].ToString(),
                    });
                }
            }
            //DataTable dt = await con.GetRecord("exec glivebooks.dbo.Crm_GetCampainExcelData @ListID='" + Listid + "',@ListCampaignID='" + ListCampaignID + "',@applicant='" + applicant + "'");

            _CampainExcelData.List = _List;
            _CampainExcelData._CampaignComments = _List_CampaignComments;
            _CampainExcelData._CampaignActions = _List_CampaignActions;
            return Json(_CampainExcelData, JsonRequestBehavior.AllowGet);

        }


        public async Task<ActionResult> crm_getListNextCallRecord(string ListCampaignID, string applicant)
        {
            CampainExcelData _CampainExcelData = new CampainExcelData(); 
            List<CampaignComments> _List_CampaignComments = new List<CampaignComments>();
            List<CampaignActions> _List_CampaignActions = new List<CampaignActions>();
            List<CampainExcelData> _List = new List<CampainExcelData>();
            DataSet dt = con.GetRecordWithDataset("exec glivebooks.dbo.crm_getListNextCallRecord @WebsiteID=3,@Listcampaignid='" + ListCampaignID + "',@TeleCallerID='"+ applicant + "'");
            if (dt.Tables.Count > 0)
            {
                for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
                {
                    _List.Add(new CampainExcelData()
                    {
                        //LIstName = dt.Tables[0].Rows[i]["LIstName"].ToString(),
                        //Campaign = dt.Tables[0].Rows[i]["Campaign"].ToString(),
                        //Caller_Name = dt.Tables[0].Rows[i]["Name"].ToString(),
                        //Purpose = dt.Tables[0].Rows[i]["Purpose"].ToString(),
                        //Status = dt.Tables[0].Rows[i]["Status"].ToString(),
                       // fromdate = dt.Tables[0].Rows[i]["fromdate"].ToString(),
                        //todate = dt.Tables[0].Rows[i]["todate"].ToString(),
                        //total = dt.Tables[0].Rows[i]["total"].ToString(),
                        Name = dt.Tables[0].Rows[i]["Name"].ToString(),
                        emailid = dt.Tables[0].Rows[i]["emailid"].ToString(),
                        Information = dt.Tables[0].Rows[i]["Information"].ToString(),
                        telephone = dt.Tables[0].Rows[i]["telephone"].ToString(),
                        title = dt.Tables[0].Rows[i]["title"].ToString(),
                        RecNo = dt.Tables[0].Rows[i]["RecNo"].ToString(),
                        CallLogID=dt.Tables[0].Rows[i]["CallLogID"].ToString(),
                        //Projectid = dt.Tables[0].Rows[i]["Projectid"].ToString(),
                        //Projectname = dt.Tables[0].Rows[i]["Projectname"].ToString(),
                        ContactID = dt.Tables[0].Rows[i]["ContactID"].ToString(),
                        ActionID = dt.Tables[0].Rows[i]["ActionID"].ToString(),
                        Outcome = dt.Tables[0].Rows[i]["Outcome"].ToString(),
                        ActionOn = dt.Tables[0].Rows[i]["ActionOn1"].ToString(),
                        Action = dt.Tables[0].Rows[i]["Action1"].ToString(),
                        //nextdatetime = dt.Tables[0].Rows[i]["nextdatetime"].ToString(),
                        //Lastdatetime = dt.Tables[0].Rows[i]["Lastdatetime"].ToString(),
                        //Lastaction = dt.Tables[0].Rows[i]["Lastaction"].ToString(),
                    });
                }
                for(int j=0; j < dt.Tables[1].Rows.Count; j++)
                {
                    _List_CampaignComments.Add(new CampaignComments()
                    {
                        Comments = dt.Tables[1].Rows[j]["comments"].ToString(),
                    });
                }
                for(int i = 0; i < dt.Tables[2].Rows.Count; i++)
                {
                    _List_CampaignActions.Add(new CampaignActions()
                    {
                        WebsiteID = dt.Tables[2].Rows[i]["WebsiteID"].ToString(),
                        CallLogID = dt.Tables[2].Rows[i]["CallLogID"].ToString(),
                        CallDateTime = dt.Tables[2].Rows[i]["CallDateTime"].ToString(),
                        ActionID = dt.Tables[2].Rows[i]["ActionID"].ToString(),
                    });
                }
            }
            //DataTable dt = await con.GetRecord("exec glivebooks.dbo.Crm_GetCampainExcelData @ListID='" + Listid + "',@ListCampaignID='" + ListCampaignID + "',@applicant='" + applicant + "'");

            _CampainExcelData.List = _List; 
            _CampainExcelData._CampaignComments = _List_CampaignComments;
            _CampainExcelData._CampaignActions = _List_CampaignActions;
            return Json(_CampainExcelData, JsonRequestBehavior.AllowGet);

        }


        public async Task<ActionResult> Spinnercrm_ListAction(string ActionOn)
        {
            ListAction _ListAction = new ListAction();
            List<ListAction> _List_ListAction = new List<ListAction>();
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.crm_SpinnerListAction @ActionOn='" + ActionOn + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    _List_ListAction.Add(new ListAction()
                    {
                        ListAction_ID = dt.Rows[i]["ListAction_ID"].ToString(),
                        Action = dt.Rows[i]["Action"].ToString(),
                        DefaultNextSchedule=dt.Rows[i]["DefaultNextSchedule"].ToString(),
                        NextCall=dt.Rows[i]["NextCall"].ToString()
                    });
                }
            }
            _ListAction._Class_Spinner_Crm_Action = _List_ListAction;
            return Json(_ListAction, JsonRequestBehavior.AllowGet);

        }
        public async Task<ActionResult> Update_crm_calllog(string recno, string ActionID, string Comments, string ListCampaignID,string VoiceFile,string CallDate)
        {
            string msg = "";
            int i = con.InsertUpdateCommand("exec glivebooks.dbo.[crm_Update_Calllog] @NextDateTime='" + CallDate + "',@WebsiteID='3',@CallLogID='" + recno + "',@ActionID='" + ActionID + "',@VoiceFile='" + VoiceFile + "',@Comments='" + Comments + "'");
            //int i = con.InsertUpdateCommand("exec glivebooks.dbo.Update_crm_calllog @recno='" + recno + "',@ActionID='" + ActionID + "',@LeadthreadID='" + LeadthreadID + "',@callstatus='" + callstatus + "'");
            if (i < 0)
            {
                msg = "success";
            }
            else
            {
                msg = "error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> insert_crm_calllog(string Listnameid, string Listcampaignid, string recno, string Telecallerid, string Calldatetime, string Trialcount, string NextcallDatetime, string ActionID, string LeadthreadID, string ListActivitysubtype_id, string callstatus)
        {
            string msg = "";
            int i = con.InsertUpdateCommand("exec glivebooks.dbo.insert_crm_calllog @Listnameid='" + Listnameid + "', @Listcampaignid='" + Listcampaignid + "' , @recno='" + recno + "' , @Telecallerid='" + Telecallerid + "' , @Calldatetime='" + Calldatetime + "' , @Trialcount='" + Trialcount + "' , @NextcallDatetime='" + NextcallDatetime + "', @ActionID='" + ActionID + "' , @LeadthreadID='" + LeadthreadID + "' , @ListActivitysubtype_id='" + ListActivitysubtype_id + "' , @callstatus='" + callstatus + "' ");
            if (i < 0)
            {
                msg = "success";
            }
            else
            {
                msg = "error";
            }
            return Json(msg, JsonRequestBehavior.AllowGet);

        }

        public async Task<ActionResult> Crm_ShowAssociateTelecallers(string applicant_id,string Agency_ID,string Developer_ID)
        {
            TeleCaller _TeleCaller = new TeleCaller();
            List<TeleCaller> ac = new List<TeleCaller>();
            string AssociateFor = "";
            if(Agency_ID=="" && Developer_ID != "")
            {
                AssociateFor = "Developer";
            }
            else if(Agency_ID!="" && Developer_ID == "")
            {
                AssociateFor = "Agency";
            }
            //DataTable dt = await con.GetRecord("exec GetAsscoaiteProject  @applicant_id='" + applicant_id + "'");
            // DataTable dt = await con.GetRecord("exec getchatProjectRecord  @AssociateId='" + applicant_id + "'");
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.[Crm_GetListTelecallers] 3 ,'" + applicant_id + "','"+ AssociateFor + "','"+ Developer_ID + "','"+ Agency_ID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ac.Add(new TeleCaller()
                    {
                        roleid = dt.Rows[i]["roleid"].ToString(),
                        Associate_ID = dt.Rows[i]["Associate_ID"].ToString(),
                        full_name = dt.Rows[i]["full_name"].ToString(),
                        AssociateFor = dt.Rows[i]["AssociateFor"].ToString(),
                        Agency_ID = dt.Rows[i]["Agency_ID"].ToString(),
                        Developer_ID = dt.Rows[i]["Developer_ID"].ToString(),
                    });
                }
            }
            _TeleCaller._TeleCallerList = ac;
            return Json(_TeleCaller, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Insert_Update_Crm_ListCampaignAssignment(string InsertDeleteFlag,string loggedInUserID,string CampaignID, string TeleCallerID, string TeleCallerEntityType, string TeleCallerEntityTypeID, string isActive)
        {
            int i = 0;
            string[] telecallerid;
            string[] telecallerentitytype;
            string[] telecallerentitytypeID;
            telecallerid = TeleCallerID.Split(',');
            telecallerentitytype = TeleCallerEntityType.Split(',');
            telecallerentitytypeID = TeleCallerEntityTypeID.Split(',');
            if (telecallerid.Length > 0)
            {
                for(int j = 0; j < telecallerid.Length; j++)
                {
                    
                    i = con.InsertUpdateCommand("exec glivebooks.dbo.[crm_Insert_Update_ListCampaignAssignment] @InsertDeleteFlag='"+ InsertDeleteFlag + "',@WebsiteID=3,@ListCampaignID ='" + CampaignID + "',@loggedInUserID='"+ loggedInUserID + "', @TelecallerID ='" + telecallerid[j] + "', @EntityTypeID ='" + telecallerentitytype[j] + "', @EntityID ='" + telecallerentitytypeID[j] + "', @Active='" + isActive + "' ");
                }
            }

            return Json(i, JsonRequestBehavior.AllowGet);

        }

        public async Task<ActionResult> Get_Crm_ListCampaignAssignment(string CampaignID)
        {
            TeleCaller _TeleCaller = new TeleCaller();
            List<TeleCaller> ac = new List<TeleCaller>();
            DataTable dt =await con.GetRecord("select CampaignAssignmentID,ListCampaignID,TelecallerID,(select full_name from ode.dbo.Contact_Information where applicant_id=cp.TelecallerID)as FullName,EntityTypeID,EntityID,Active,format(LastCallDateTime,'dd-MMM-yyyy')as LastCallDateTime from glivebooks.dbo.Crm_ListCampaignAssignment cp where ListCampaignID='" + CampaignID + "'");
            if (dt.Rows.Count > 0)
            {
                for(int i = 0; i < dt.Rows.Count; i++)
                {
                    ac.Add(new TeleCaller()
                    {
                        CampaignAssignmentID = dt.Rows[i]["CampaignAssignmentID"].ToString(),
                        roleid = dt.Rows[i]["ListCampaignID"].ToString(),
                        Associate_ID = dt.Rows[i]["TelecallerID"].ToString(),
                        full_name = dt.Rows[i]["FullName"].ToString(),
                        AssociateFor = dt.Rows[i]["EntityTypeID"].ToString(),
                        Agency_ID = dt.Rows[i]["EntityID"].ToString(),
                        Developer_ID = dt.Rows[i]["EntityID"].ToString(),
                        LastCallDateTime=dt.Rows[i]["LastCallDateTime"].ToString(),
                    });
                }
            }
            _TeleCaller._TeleCallerList = ac;
            return Json(_TeleCaller, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> Crm_GetActivitySubtype()
        {
            ActivitySubtype _ActivitySubtype = new ActivitySubtype();
            List<ActivitySubtype> _List_ActivitySubtype = new List<ActivitySubtype>();
            DataTable dt =await con.GetRecord("select * from glivebooks.dbo.crm_activity_Sub_Type");
            if (dt.Rows.Count > 0)
            {
                for(int i = 0; i < dt.Rows.Count; i++)
                {
                    _List_ActivitySubtype.Add(new ActivitySubtype()
                    {
                        ActivitySubTypeID = dt.Rows[i]["ActivitySubTypeID"].ToString(),
                        Description = dt.Rows[i]["Description"].ToString(),
                    }); 
                }
            }
            _ActivitySubtype._ActivitySubtype = _List_ActivitySubtype;
            return Json(_ActivitySubtype, JsonRequestBehavior.AllowGet);
        }


        public async Task<ActionResult> RemoveCampaignAssignment(string CampaignAssignmentID)
        {
            int i = 0;
            i = con.InsertUpdateCommand("delete from glivebooks.dbo.Crm_ListCampaignAssignment where CampaignAssignmentID='" + CampaignAssignmentID + "'");
            return Json(i, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> crm_show_ListCampaign_Analysis(string ListCampaignID,string LevelNo,string TeleCallerID,string ActionID,string CallLogiD)
        {
            CampaignAnalysis _CampaignAnalysis = new CampaignAnalysis();

            CampaignCount _CampaignCount = new CampaignCount();
            List<CampaignCallerDate> _CampaignCallerDate = new List<CampaignCallerDate>();
            List<CampaignAction> _CampaignAction = new List<CampaignAction>();
            List<CampaignLead> _CampaignLead = new List<CampaignLead>();
            List<CampaignCallerData> _CampaignCallerData = new List<CampaignCallerData>();
           
            DataTable ds =await con.GetRecord("exec glivebooks.dbo.crm_show_ListCampaign_Analysis 3,'"+ ListCampaignID + "',@LevelNo='"+ LevelNo + "',@TeleCallerID='"+ TeleCallerID + "',@ActionID='"+ ActionID + "',@CallLogiD='"+ CallLogiD + "'");

            if (LevelNo == "1")
            {
                if (ds.Rows.Count > 0)
                {
                    _CampaignCount.CallerCount = ds.Rows[0][0].ToString();
                }
            }
            else if (LevelNo == "2")
            {
                for (int i = 0; i < ds.Rows.Count; i++)
                {
                    _CampaignCallerDate.Add(new CampaignCallerDate()
                    {
                        CallDateTime = ds.Rows[i]["LastCallDateTime"].ToString(),
                        Callerfull_name = ds.Rows[i]["Full_Name"].ToString(),
                        TelecallerID = ds.Rows[i]["TelecallerID"].ToString(),
                        unknown = ds.Rows[i][3].ToString(),
                    });
                }
            }
            else if (LevelNo == "3")
            {
                for (int i = 0; i < ds.Rows.Count; i++)
                {
                    _CampaignAction.Add(new CampaignAction()
                    {
                        TelecallerID = ds.Rows[i]["TelecallerID"].ToString(),
                        Callerfull_name = ds.Rows[i]["full_name"].ToString(),
                        CAction = ds.Rows[i]["Action"].ToString(),
                        ActionOn = ds.Rows[i]["ActionOn"].ToString(),
                        ActionID = ds.Rows[i]["ActionID"].ToString(),
                        Count = ds.Rows[i]["ActionCount"].ToString(),
                    });
                }
            }
            else if (LevelNo == "4")
            {
                for (int i = 0; i < ds.Rows.Count; i++)
                {
                    _CampaignLead.Add(new CampaignLead()
                    {
                        Calllogid = ds.Rows[i]["Calllogid"].ToString(),
                        //LeadName = ds.Rows[i]["LeadName"].ToString(),
                        Telphone = ds.Rows[i]["Telephone"].ToString(),
                        Emailid = ds.Rows[i]["Emailid"].ToString(),
                        Callerfull_name = ds.Rows[i]["Name"].ToString(),
                        //CAction = ds.Rows[i]["CAction"].ToString(),
                        //ActionOn = ds.Rows[i]["ActionOn"].ToString(),
                        CallDateTime = ds.Rows[i]["CallDateTime"].ToString(),
                        Comments = ds.Rows[i]["Comments"].ToString(),
                        //VoiceFile = ds.Rows[i]["VoiceFile"].ToString(),
                        //ActionID = ds.Rows[i]["ActionID"].ToString(),
                        //TelecallerID = ds.Rows[i]["TelecallerID"].ToString(),
                        //ListCampaignID = ds.Rows[i]["ListCampaignID"].ToString(),
                    });
                }
            }
            else if (LevelNo == "5")
            {
                if (ds.Rows.Count > 0)
                {
                    for (int i = 0; i < ds.Rows.Count; i++)
                    {
                        _CampaignCallerData.Add(new CampaignCallerData()
                        {
                            Comments = ds.Rows[i]["Comments"].ToString(),

                        });
                    }
                }
               
            }
            //if (ds.Tables.Count > 0)
            //{
            //    if (ds.Tables[0].Rows.Count > 0)
            //    {

            //    }
            //    if (ds.Tables[1].Rows.Count > 0)
            //    {

            //    }
            //    if (ds.Tables[2].Rows.Count > 0)
            //    {

            //    }
            //    if (ds.Tables[3].Rows.Count > 0)
            //    {

            //    }
            //    if (ds.Tables[4].Rows.Count > 0)
            //    {
            //        for(int i = 0; i<ds.Tables[4].Rows.Count; i++)
            //        {
            //            _CampaignCallerData.Add(new CampaignCallerData()
            //            {
            //                WebsiteID=ds.Tables[4].Rows[i]["WebsiteID"].ToString(),
            //                CallLOgID = ds.Tables[4].Rows[i]["CallLOgID"].ToString(),
            //                CallDateTime = ds.Tables[4].Rows[i]["CallDateTime"].ToString(),
            //                ActionID = ds.Tables[4].Rows[i]["ActionID"].ToString(),
            //                Calllogid = ds.Tables[4].Rows[i]["Calllogid"].ToString(),
            //                LeadName = ds.Tables[4].Rows[i]["LeadName"].ToString(),
            //                Telphone = ds.Tables[4].Rows[i]["Telphone"].ToString(),
            //                Emailid = ds.Tables[4].Rows[i]["Emailid"].ToString(),
            //                Callerfull_name = ds.Tables[4].Rows[i]["Callerfull_name"].ToString(),
            //                CAction = ds.Tables[4].Rows[i]["CAction"].ToString(),
            //                ActionOn = ds.Tables[4].Rows[i]["ActionOn"].ToString(),
            //                Comments = ds.Tables[4].Rows[i]["Comments"].ToString(),
            //                VoiceFile = ds.Tables[4].Rows[i]["VoiceFile"].ToString(),
            //                ActionCount = ds.Tables[4].Rows[i]["ActionCount"].ToString(),

            //            });
            //        }
            //    }


            //}
            _CampaignAnalysis._CampaignCount = _CampaignCount;
            _CampaignAnalysis._CampaignAction = _CampaignAction;
            _CampaignAnalysis._CampaignCallerData = _CampaignCallerData;
            _CampaignAnalysis._CampaignCallerDate = _CampaignCallerDate;
            _CampaignAnalysis._CampaignLead = _CampaignLead;
            return Json(_CampaignAnalysis, JsonRequestBehavior.AllowGet);

        }
        public void SendMessage()
        {

            long id = 140103076506931;
            //_MessengerAPI.SendTextMessageAsync(id, "Hello");
        }

        public async Task<ActionResult> Insert_Update_AssociateAttendance(string Applicant_ID,string AgencyID,string DeveloperID,string DateTime,string Status,string Longitude,string Latitude,string Remark)
        {
            string EntityTypeID = "";
            string EntityType = "";
            if((AgencyID==""|| AgencyID==null) && (DeveloperID!="" && DeveloperID !=null))
            {
                EntityTypeID = DeveloperID;
                EntityType = "Developer";
            }
            else if((AgencyID != "" && AgencyID != null) && (DeveloperID == "" || DeveloperID == null))
            {
                EntityTypeID = AgencyID;
                EntityType = "Agency";
            }
            DataTable dt = await con.GetRecord("exec glivebooks.dbo.Insert_Update_AssociateAttendance @Applicant_ID='"+ Applicant_ID + "',@EntityTypeID='"+ EntityTypeID + "',@EntityType='"+ EntityType + "',@DateTime='"+ DateTime + "',@Status='"+ Status + "',@Longitude='"+ Longitude + "',@Latitude='"+ Latitude + "',@Remark='"+ Remark + "'");
            return Json(dt.Rows[0][0].ToString(), JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> ActivityLocationType()
        {
            List<ActivityLocationType> _ActivityLocationType = new List<ActivityLocationType>();
            DataTable dt = await con.GetRecord("select * from glivebooks.dbo.ActivityLocationType");
            if (dt.Rows.Count > 0)
            {
                for(int i = 0; i < dt.Rows.Count; i++)
                {
                    _ActivityLocationType.Add(new ActivityLocationType()
                    {
                        ActivityLocationTypeID = dt.Rows[i]["ActivityLocationTypeID"].ToString(),
                        Activitylocationtype = dt.Rows[i]["Activitylocationtype"].ToString(),
                    });
                }
            }
            return Json(_ActivityLocationType, JsonRequestBehavior.AllowGet);

        }

        public class DateRange
        {
            public string FromDate { get; set; }
            public string ToDate { get; set; }
        }

        public async Task<ActionResult> GetDateRange(string SearchType)
        {
            DateRange _DateRange = new DateRange();
            DataTable dt = await con.GetRecord("select * from glivebooks.[dbo].[UDF_DateRange] ('" + SearchType + "','','')");
            if (dt.Rows.Count > 0)
            {
                _DateRange.FromDate = dt.Rows[0]["FromDate"].ToString();
                _DateRange.ToDate = dt.Rows[0]["ToDate"].ToString();
            }
            return Json(_DateRange, JsonRequestBehavior.AllowGet);
        }

    }
}
