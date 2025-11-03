using oxyzenapp.Framework;
using oxyzenapp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OxyzenHomes.Models
{

    public class LoginUser
    {
        public string ContactID { get; set; }
        public string EntityTypeID { get; set; }
        public string EntityID { get; set; }
        public string EntityFeedChannelID { get; set; }
        public string LoginFeedChannelID { get; set; }
        public List<loginInfo> _ListLoginInfo { get; set; }
    }
    public class token
    {
        public string tokendata { get; set; }
    }
    public class CRM
    {
        public CRM()
        {
            _token = new List<token>();
        }
        public string InteractionID { get; set; }
        public string LeadThreadID { get; set; }
        public string LeadThreadMsg { get; set; }
        public string ApplicantId { get; set; }
        public string ActivityThreadID { get; set; }
        public string ChannelID { get; set; }

        public List<token> _token { get; set; }
    }

    public class Crm_Activity
    {
        public string ActivityThreadID { get; set; }
    }

    public class Crm_Add_Activity
    {
        public Crm_Add_Activity()
        {
            _Crm_Activity_Type = new List<Crm_Activity_Type>();
            _Crm_Activity_Sub_Type = new List<Crm_Activity_Sub_Type>();
            _Crm_Activity_Channel = new List<Crm_Activity_Channel>();
            _crm_lead_activity = new List<crm_lead_activity>();
        }

        public List<Crm_Activity_Channel> _Crm_Activity_Channel { get; set; }
        public List<Crm_Activity_Sub_Type> _Crm_Activity_Sub_Type { get; set; }
        public List<Crm_Activity_Type> _Crm_Activity_Type { get; set; }
        public List<crm_lead_activity> _crm_lead_activity { get; set; }
    }
    public class Crm_Activity_Type
    {
        public string CRMActivityTypeID { get; set; }
        public string Description { get; set; }
        public string TypeImage { get; set; }
    }
    public class Crm_Activity_Sub_Type
    {
        public string ActivitySubTypeID { get; set; }
        public string Description { get; set; }
        public string SubTypeImage { get; set; }
        public int Defaultduration { get; set; }
    }
    public class Crm_Activity_Channel
    {
        public string ActivityChannelID { get; set; }
        public string Channel_Description { get; set; }
    }

    public class AddLeadManual
    {
        public AddLeadManual()
        {
            _ProjectsList = new List<ProjectsList>();
            _crm_Advertising_Media = new List<crm_Advertising_Media>();
            _channels = new List<Channels>();
        }

        public List<ProjectsList> _ProjectsList { get; set; }
        public List<crm_Advertising_Media> _crm_Advertising_Media { get; set; }
        public List<Channels> _channels { get; set; }
    }

    public class ProjectsList
    {
        public int project_id { get; set; }
        public string name { get; set; }
        public string ProjectLogo { get; set; }
        public string FeedCount { get; set; }
    }

    public class TeleCaller
    {
        public TeleCaller()
        {
            _TeleCallerList = new List<TeleCaller>();
        }
        public List<TeleCaller> _TeleCallerList { get; set; }
        public string roleid { get; set; }
        public string CampaignAssignmentID { get; set; }
        public string Associate_ID { get; set; }
        public string full_name { get; set; }
        public string AssociateFor { get; set; }
        public string Agency_ID { get; set; }
        public string Developer_ID { get; set; }
        public string LastCallDateTime { get; set; }
    }
    public class LoanDetail
    {
        public int ID { get; set; }
        public string Bookingid { get; set; }
        public int Fiid { get; set; }
        public int Interesttype { get; set; }
        public int Fischemeid { get; set; }
        public decimal Interestrate { get; set; }
        public string ApplicationId { get; set; }
        public string Application_Detail_Id { get; set; }
        public decimal Downpayment { get; set; }
        public decimal AppliedLoanAmount { get; set; }
        public decimal ApprovedLoanAmount { get; set; }
        public int BuyerAccepted { get; set; }
        public int Loanprocessing { get; set; }
        public string Loanagreementsigndate { get; set; }
        public int Loanagreementno { get; set; }
    }


    public class crm_Advertising_Media
    {
        public int MediaTypeID { get; set; }
        public string MediaTypeDescription { get; set; }
        public int MediaCategoryID { get; set; }
    }

    public class Channels
    {
        public int SalesChannelID { get; set; }
        public string SalesChannelDescription { get; set; }
    }
    public class Activitystatus
    {
        public string Scheduled { get; set; }
        public string InProgress { get; set; }
        public string Closed { get; set; }
        public string Completed { get; set; }
        public string Overdue { get; set; }
        
    }

    public class crm_lead_activity
    {
        public int Autoid { get; set; }
        public string LeadThreadID { get; set; }
        public int websiteid { get; set; }
        public string ActivityThreadID { get; set; }
        public string ActivitySubTypeID { get; set; }
        public string ActivityTypeID { get; set; }
        public string ActivitySubType { get; set; }
        public string ActivityChannelID { get; set; }
        public string AssociateID { get; set; }
        public string ActivityDescription { get; set; }
        public string ActivityReport { get; set; }
        public string ActivityDate { get; set; }
        public string sub_Description { get; set; }
        public string SubTypeImage { get; set; }
        public string ActivityStatus_Image { get; set; }
        public string TypeImage { get; set; }
        public int thread_data_count { get; set; }
        public int thread_review_count { get; set; }
        public string Channel_Description { get; set; }
        public string ColorCode { get; set; }
        public string Status_Description { get; set; }
        public string Activity_Status { get; set; }
        public string Confirm_sts { get; set; }
        public string mobile { get; set; }
        public string leadstatusicon { get; set; }
        public string Leadname { get; set; }
        public string Project { get; set; }
        public string Logo { get; set; }
        public string ProjectId { get; set; }
        public string workprogress { get; set; }
        public string Phonenumber { get; set; }
        public int c_count { get; set; }
        public string stagedesc { get; set; }
        public string leadthreadper { get; set; }
        public string tagcount { get; set; }
        public string LeadCreateDate { get; set; }
        public string File_type { get; set; }
        public string File_text { get; set; }
        public string StartDateTime { get; set; }
        public string EndDateTime { get; set; }
        public string associate { get; set;}
        public string Scheduled { get; set; }
        public string InProgress { get; set; }
        public string Closed { get; set; }
        public string Completed { get; set; }
        public string Overdue { get; set; }
        public string FormattedDate { get; set; }
    }

    public class AddInteraction
    {
        public AddInteraction()
        {
            _show_interaction = new List<show_interaction>();
            _interactionrecord = new List<interactionrecord>();
        }
        public List<show_interaction> _show_interaction { get; set; }
        public List<interactionrecord> _interactionrecord { get; set; }
    }

    public class AddQuotation
    {
        public AddQuotation()
        {
            _quotation = new List<quotation>();
        }
        public List<quotation> _quotation { get; set; }
    }

    public class quotation
    {
        public string AutoID { get; set; }
        public string LeadThreadID { get; set; }
        public int WebsiteID { get; set; }
        public string InventoryID { get; set; }
        public string CRM_InventoryID { get; set; }
        public string QuotationRevisionNumber { get; set; }
        public string BaseRate { get; set; }
        public string BV { get; set; }
        public string AV { get; set; }
        public string MC { get; set; }
        public string GT { get; set; }
        public string AIV { get; set; }
        public string Currency { get; set; }
        public string Area_unit { get; set; }
        public string QuotationDate { get; set; }
        public string Deal_StatusID { get; set; }
        public string Deal_Status { get; set; }
        public string Unit_name { get; set; }


    }

    public class interactionrecord
    {
        public string Interaction_ID { get; set; }
        public string GuestID { get; set; }
        public string full_name { get; set; }
        public string mobile { get; set; }
        public string email { get; set; }
        public string URL { get; set; }
        public string PageName { get; set; }
        public string Placement { get; set; }
        public string Interaction_TypeID { get; set; }
        public string Interaction_TypeDescription { get; set; }
        public string tagtype { get; set; }
        public string tagvalue { get; set; }
        public string ReviewThreadID { get; set; }
        public string ratingID { get; set; }
        public string Phone_callid { get; set; }
        public string Form_buttonid { get; set; }
        public string Form_ButtonName { get; set; }
        public string Interaction_Message { get; set; }
        public string CreateDate { get; set; }
        public string WebsiteID { get; set; }
        public string ThreadTitle { get; set; }
        public string GuestText { get; set; }
        public string rating { get; set; }
        public string name { get; set; }
    }

    public class show_interaction
    {
        public int ID { get; set; }
        public int Interaction_TypeID { get; set; }
        public string Interaction_ID { get; set; }
        public string GuestID { get; set; }
        public string CreateDate { get; set; }
        public string Interaction_Message { get; set; }
        public string Interaction_TypeDescription { get; set; }
        public string Placement { get; set; }
        public string tag_label { get; set; }
        public string full_name { get; set; }
        public string mobile { get; set; }
        public string leadstatusicon { get; set; }
    }

    public class AddReScheduleReason
    {
        public AddReScheduleReason()
        {
            _show_RescheduleReason = new List<show_crmRescheduleReason>();
        }
        public List<show_crmRescheduleReason> _show_RescheduleReason { get; set; }
    }

    public class show_crmRescheduleReason
    {
        public int AutoID { get; set; }
        public string ReSchedule_ReasonID { get; set; }
        public string Reason_Description { get; set; }
    }

    public class AddOverview
    {
        public AddOverview()
        {
            _overview_bind = new List<overview_bind>();
            _quotations = new List<quotations>();
            _crm_showoverview_lead_activity = new List<crm_showoverview_lead_activity>();
        }
        public List<quotations> _quotations { get; set; }    
        public List<overview_bind> _overview_bind { get; set; }
        public List<crm_showoverview_lead_activity> _crm_showoverview_lead_activity { get; set; }
    }

    public class overview_bind
    {
        public overview_bind()
        {
            _ShowLoginPic = new ShowLoginPic();
            ContactList = new Contact();
            _Crm_showMedia_Sales = new Crm_showMedia_Sales();
        }
        public string LeadThreadID { get; set; }
        public string locality_name { get; set; }
        public string Status_Description { get; set; }
        public string Associate_ID { get; set; }
        public int WebsiteID { get; set; }
        public int LeadTagValue { get; set; }
        public string name { get; set; }
        public string site_address { get; set; }
        public string Bhk_Caption { get; set; }
        public string Area_Caption { get; set; }
        public string Price_Caption { get; set; }
        public string Value_Range { get; set; }
        public string Average_Price_Caption { get; set; }
        public string Possession_Date { get; set; }
        public string contact_id { get; set; }
        public string salutation { get; set; }
        public string full_name { get; set; }
        public string gender { get; set; }
        public string profile_pic { get; set; }
        public string email { get; set; }
        public string mobile_country_code { get; set; }
        public string mobile { get; set; }
        public string dob { get; set; }
        public string Pan_card_no { get; set; }
        public string Aadhar_card_no { get; set; }
        public string passport_no { get; set; }
        public string maritial_status { get; set; }
        public string driving_licence_no { get; set; }
        public string Voters_ID { get; set; }
        public string complete_address { get; set; }
        public string facebook_id { get; set; }
        public string twitter_id { get; set; }
        public string linkedin_id { get; set; }
        public string Instagram { get; set; }
        public string Yahoo { get; set; }
        public string Google_plus { get; set; }
        public string Pinterest { get; set; }
        public string Outlook { get; set; }
        public string Describeyourself { get; set; }
        public string Self_Employed_Professional { get; set; }
        public string Self_Employed_Non_Professional { get; set; }
        public string created_date { get; set; }
        public string doa { get; set; }
        public string Staying_since { get; set; }
        public string address1 { get; set; }
        public string address2 { get; set; }
        public string country_name { get; set; }
        public string state_name { get; set; }
        public string district_name { get; set; }
        public string pincode { get; set; }
        public string AIV { get; set; }
        public string area_unit_name { get; set; }
        public string Longitude { get; set; }
        public string Lattitude { get; set; }
        public string driving_licence_Status { get; set; }
        public string Voters_Status { get; set; }
        public string Pan_card_Status { get; set; }
        public string Aadhar_card_Status { get; set; }
        public string passport_Status { get; set; }
        public string TargetConversionDate { get; set; }
        public ShowLoginPic _ShowLoginPic { get;  set; }
        public Contact ContactList { get;  set; }
        public Crm_showMedia_Sales _Crm_showMedia_Sales { get;  set; }
    }

    public class quotations
    {
        public string Value_Range { get; set; }
        public string Price_Caption { get; set; }
        public string Average_Price_Caption { get; set; }
        public string Generate_Unit_Name { get; set; }
        public string Bhk_Caption { get; set; }
        public string area_unitname { get; set; }
        public string Area_Caption { get; set; }
        public string BaseRate { get; set; }
        public string BV { get; set; }
        public string AV { get; set; }
        public string MC { get; set; }
        public string GT { get; set; }
        public string AIV { get; set; }       
        public string Area_unit { get; set; }
        public string QuotationDate { get; set; }
        public string StatusIcon { get; set; }
        public string Currency { get; set; }
        public string QuotationRevisionNumber { get; set; }

    }

    public class crm_showoverview_lead_activity
    {
        public int Autoid { get; set; }
        public string LeadThreadID { get; set; }
        public int websiteid { get; set; }
        public string ActivityThreadID { get; set; }
        public string ActivitySubTypeID { get; set; }
        public string ActivityChannelID { get; set; }
        public string AssociateID { get; set; }
        public string ActivityDescription { get; set; }
        public string ActivityReport { get; set; }
        public string ActivityDate { get; set; }
        public string sub_Description { get; set; }
        public string SubTypeImage { get; set; }
        public string ActivityStatus_Image { get; set; }
        public string TypeImage { get; set; }
        public int thread_data_count { get; set; }
        public int thread_review_count { get; set; }
        public string Channel_Description { get; set; }
        public string ColorCode { get; set; }
        public string Status_Description { get; set; }
        public string Activity_Status { get; set; }
        public string Confirm_sts { get; set; }
        public string mobile { get; set; }
        public int c_count { get; set; }
        public string CallOutActivityDate { get; set; }
        public string SiteVisitActivityDate { get; set; }
        public string WhenCreatedActivityDate { get; set; }
        public string LastUpdatedActivityDate { get; set; }
        public string StartDateTime { get; set; }
        public string EndDateTime { get; set; }
    }

    public class Addbuild_name
    {
        public Addbuild_name()
        {
            _build_name = new List<build_name>();
        }
        public List<build_name> _build_name { get; set; }
    }

    public class build_name
    {
        public int building_id { get; set; }
        public string Building_Name { get; set; }
    }

    public class Addinventorywithgenerate
    {
        public Addinventorywithgenerate()
        {
            _inventorywithgenerate = new List<inventorywithgenerate>();
        }
        public List<inventorywithgenerate> _inventorywithgenerate { get; set; }
    }

    public class inventorywithgenerate
    {
        public string Inventory_ID { get; set; }
        public string Generate_Unit_Name { get; set; }
    }

    public class Addsalablewithprojectconfigid
    {
        public Addsalablewithprojectconfigid()
        {
            _salablewithprojectconfigid = new List<salablewithprojectconfigid>();
        }
        public List<salablewithprojectconfigid> _salablewithprojectconfigid { get; set; }
    }

    public class salablewithprojectconfigid
    {
        public int Project_Config_Id { get; set; }
        public string Salable_Area { get; set; }
    }

    public class project_name
    {
        public string Name { get; set; }
    }

    public class Getquote
    {
        public string CRM_InventoryID { get; set; }
        public string QuotationRevisionNumber { get; set; }
        public string QuoteID { get; set; }
        public int ReturnValue { get; set; }
    }


    public class Showquote
    {
      

        public Showquote()
        {
            _bindquote = new List<bindquote>();
            _quotesDetail = new bindquote();
        }
        public bindquote _quotesDetail { get; set; }
        public List<bindquote> _bindquote { get; set; }
    }
    public class bindquote
    {
        public string CRM_InventoryID { get; set; }
        public string QuotationRevisionNumber { get; set; }
        public string Generate_Unit_Name { get; set; }
        public string Price_Caption { get; set; }
        public string Average_Price_Caption { get; set; }
        public string Value_Range { get; set; }
        public string Area_Caption { get; set; }
        public string Currency { get; set; }
        public string QuotationDate { get; set; }
        public string AIV { get; set; }
        public string Inventory_ID { get; set; }
        public string project_id { get; set; }
        public string Project_Config_Id { get; set; }
        public string StatusIcon { get; set; }
        public string EmailID { get; set; }
        public string leadstatusicon { get; set; }
        public string Unit_Code { get; set; }
        public string Leadname { get; set; }
        public string Project_id { get; set; }
        public string Project { get; set; }
        public string workprogress { get; set; }
        public string Phonenumber { get; set; }
        public string contactID { get; set; }
        public string LeadThreadID { get; set; }
        public string leadthreadper { get; set; }
        public string stagedesc { get; set; }
        public string tagcount { get; set; }
        public string LeadCreationDate { get; set; }
        public int Autoid { get; set; }
        public string BuildingName { get; set; }
        public string Wing_Name { get; set; }
        public string Unit_Name { get; set; }
        public string FloorNumber { get; set; }
        public string Configname { get; set; }

        public string direction { get; set; }
        public string directiontext { get; set; }
        public string viewtext { get; set; }

        public string totalbal { get; set; }
    }

    public class AddShowReschedule
    {
        public AddShowReschedule()
        {
            _Show_reschedule = new List<Show_reschedule>();
        }
        public List<Show_reschedule> _Show_reschedule { get; set; }
    }
    public class Show_reschedule
    {
        public string ActivityThreadScheduling_StatusID { get; set; }
        public int WebsiteID { get; set; }
        public string LeadThreadID { get; set; }
        public string ActivityThreadID { get; set; }
        public string schedule_date { get; set; }
        public string ReSchedule_ReasonID { get; set; }
        public string Reason_Description { get; set; }
        public string SerialNumber { get; set; }
        public string Date { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string Enddate { get; set; }
        public string ActivitySubTypeID { get; set; }
        public string eventid { get; set; }

    }

    public class AddShowLoginPic
    {
        public AddShowLoginPic()
        {
            _ShowLoginPic = new List<ShowLoginPic>();
        }
        public List<ShowLoginPic> _ShowLoginPic { get; set; }
    }

    public class ShowLoginPic
    {
        public string ID { get; set; }
        public string applicant_id { get; set; }
        public string profile_pic { get; set; }
        public string CalendarID { get; set; }
        public string Phonebookid { get; set; }
        public string Developer_Id { get; set; }
        public string Agency_ID { get; set; }
        public string email { get; set; }
        public string Agencyname { get; set; }
        public string type { get; set; }
        public string roletype { get; set; }
        public string full_name { get; set; }
    }

    public class AddShowCrm_Adv_MediaCategory
    {
        public AddShowCrm_Adv_MediaCategory()
        {
            _ShowCrm_Adv_MediaCategory = new List<ShowCrm_Adv_MediaCategory>();
        }
        public List<ShowCrm_Adv_MediaCategory> _ShowCrm_Adv_MediaCategory { get; set; }
    }

    public class ShowCrm_Adv_MediaCategory
    {
        public int MediaCategoryID { get; set; }
        public string MediaCategoryDescription { get; set; }
    }

    public class AddActivity_Status
    {
        public AddActivity_Status()
        {
            _Activity_Status = new List<Activity_Status>();
        }
        public List<Activity_Status> _Activity_Status { get; set; }
    }
    public class Activity_Status
    {
        public int Scheduled_count { get; set; }
        public int Pending_count { get; set; }
        public int Overdue_count { get; set; }
        public int In_Progress_count { get; set; }
        public string Scheduled_Image { get; set; }
        public string In_Progress_Image { get; set; }
        public string Overdue_Image { get; set; }
        public string Pending_Image { get; set; }
    }

    public class AddLead_Status
    {
        public AddLead_Status()
        {
            _Lead_Status = new List<Lead_Status>();
        }
        public List<Lead_Status> _Lead_Status { get; set; }
    }

    public class Lead_Status
    {
        public int LeadTagValue { get; set; }
        public string Project { get; set; }
        public int Total { get; set; }
        public int grand_total { get; set; }
        public int Hot { get; set; }
        public int ACTIVE { get; set; }
        public int IN_ACTIVE { get; set; }
        public int WON { get; set; }
        public int INTERESTED { get; set; }
        public string locality_name { get; set; }
    }

    public class AddUpdateStatusofLeadActivity
    {
        public AddUpdateStatusofLeadActivity()
        {
            _UpdateLeadActivityStatus = new List<UpdateLeadActivityStatus>();
        }
        public List<UpdateLeadActivityStatus> _UpdateLeadActivityStatus { get; set; }
    }

    public class UpdateLeadActivityStatus
    {
        public string ActivityStatusID { get; set; }
    }
    public class ViewTextDrop
    {
        public string ViewText { get; set; }
        public int Building_ID { get; set; }
        public int PremiumLocation_ChargesId { get; set; }
        public int Floor_LayoutId { get; set; }
        public int Wing_Id { get; set; }
        public string Unit_Code { get; set; }
    }
    public class PLCRate_ApplicableAreaOxy
    {
        public int AreaType_ID { get; set; }
        public string Area_Description { get; set; }
    }
    public class Tax_group
    {
        public int Tax_GroupID { get; set; }
        public string Tax_GroupDesc { get; set; }
    }
    public class CollecPricesheet
    {
        public List<pricesheetdata> _pricesheetdata { get; set; }
        public List<pricepaymentschedule> _pricepaymentschedule { get; set; }
        public List<pricesheet> _pricesheet { get; set; }
        public List<FinalTotal> _FinalTotal { get; set; }

    }
    public class SetObject
    {
        public string filename { get; set; }
        public string rdlcsource { get; set; }
        public string rdlcpath { get; set; }

    }
    public class pricesheetdata
    {
        public pricesheetdata()
        {
            _pricesheet = new List<pricesheet>();
            _pricepaymentschedule = new List<pricepaymentschedule>();
            _PLCRate_ApplicableArea = new List<PLCRate_ApplicableArea>();
            _PriceComponentList = new List<PriceComponentList>();
        }
        public List<PriceComponentList> _PriceComponentList { get; set; }
        public List<pricesheet> _pricesheet { get; set; }
        public List<Tax_group> _Tax_group { get; set; }
        public List<ViewTextDrop> _ViewTextDrop { get; set; }
        public List<pricepaymentschedule> _pricepaymentschedule { get; set; }
        public List<PLCRate_ApplicableArea> _PLCRate_ApplicableArea { get; set; }
        public int Project_id { get; set; }
        public string developer_name { get; set; }
        public string name { get; set; }
        public decimal SalesPrice { get; set; }
        public string landrate { get; set; }
        public int Project_Config_Id { get; set; }
        public string Carpet_Area { get; set; }
        public string CARPET_AREA_RERA { get; set; }
        public string Salable_Area { get; set; }
        public string bhk_details { get; set; }
        public string Generate_Unit_Name { get; set; }
        public string Unit_Code { get; set; }
        public string FloorNumber { get; set; }
        public string Building_Name { get; set; }
        public string Wing_Name { get; set; }
        public string booking_amount { get; set; }
        public string city_name { get; set; }
        public string region_name { get; set; }
        public string locality_name { get; set; }
        public string unit_name { get; set; }
        public string currentdate { get; set; }
        public string Project_Terms_And_Condition { get; set; }
        public string booking_currency { get; set; }
        public string project_logo { get; set; }
        public string developer_logo { get; set; }
        public string PLCvalue { get; set; }
        public string plc_currency { get; set; }
        public string plc_areaunit { get; set; }
        public int building_id { get; set; }
        public int Inventory_ID { get; set; }
        public string rera_carpet_rate { get; set; }
        public string ExtenSION_Area_RERA { get; set; }
        public string UsableArea { get; set; }
        public string detailedlocality { get; set; }
        public string Image_2d { get; set; }
        public string Image_3d { get; set; }

    }

    public class pricesheet
    {
        public int ProjectPrice_SheetDetailsid { get; set; }
        public string NewConstructionPrice { get; set; }
        public string NewLandPrice { get; set; }
        public string VersionNo { get; set; }
        public string Charge_type { get; set; }
        public int Charges_ID { get; set; }
        public string chargename { get; set; }
        public int Tax_TypeID { get; set; }
        public string Tax_Name { get; set; }
        public int PLCType_ID { get; set; }
        public int CalculationType_ID { get; set; }
        public string Calculation { get; set; }
        public int AreaType_ID { get; set; }
        public string Area_Description { get; set; }
        public decimal Value { get; set; }
        public bool Includein_AgreementValue { get; set; }
        public string GST { get; set; }
        public decimal Surcharge1 { get; set; }
        public decimal Surcharge2 { get; set; }
        public decimal Total_GST { get; set; }
        public string Total_Value { get; set; }
        public bool Includein_CommissionPayment { get; set; }
        public decimal calculated_value { get; set; }
        public string Rate { get; set; }
        public string paymentStage_Description { get; set; }
        public decimal SalesPrice { get; set; }
        public string SalesPrice_areaunit { get; set; }
        public string SalesPrice_currency { get; set; }
        public string priceCurrency { get; set; }
        public string Area_Unit_name { get; set; }
        public string area { get; set; }
        public string final_value { get; set; }
        public string final_valueformated { get; set; }
        public string salespriceareatype { get; set; }
        public int salespriceareatypeid { get; set; }
        public int Tax_GroupID { get; set; }
        public string landrate { get; set; }
        public string PriceComponent { get; set; }
        public int PriceComponentID { get; set; }
        public string PCShortCode { get; set; }
        public string FormatedAmount { get; set; }
    }
    public class PriceComponentList
    {
        public int PriceComponentID { get; set; }
        public string PCShortCode { get; set; }
        public string PriceComponent { get; set; }
        public string SubTotal { get; set; }
    }
    public class FinalTotal
    {
        public string FinalTotalFormated { get; set; }
    }
    public class pricepaymentschedule
    {
        public int stageno { get; set; }
        public string Stage_Description { get; set; }
        public string Payment_Stage { get; set; }
        public decimal Percentage { get; set; }
        public decimal Cumulative_Percentage { get; set; }
        public decimal Amount { get; set; }
        public string per_amount { get; set; }
        public string cumu_peramt { get; set; }
        public string Currency { get; set; }

    }
    public class PLCRate_ApplicableArea
    {
        public int AreaType_ID { get; set; }
        public string Area_Description { get; set; }
    }


    public class AddActivityTabDetils
    {
        public AddActivityTabDetils()
        {
            _ShowReview = new List<ShowReview>();
            _ShowData = new List<ShowData>();
            _ShowActivityDescription = new List<ShowActivityDescription>();
        }
        public List<ShowReview> _ShowReview { get; set; }
        public List<ShowData> _ShowData { get; set; }
        public List<ShowActivityDescription> _ShowActivityDescription { get; set; }
    }

    public class ShowReview
    {
        public string ActivityReviewedBy { get; set; }
        public string ReviewRecommendations { get; set; }
        public string Date { get; set; }
        public string Name { get; set; }
    }

    public class ShowData
    {
        public string ActivityTagTypeID { get; set; }
        public string ActivityTagValue { get; set; }
        public string DateNow { get; set; }
    }

    public class ShowActivityDescription
    {
        public string ActivityDescription { get; set; }
        public string ActivityReport { get; set; }
    }

    public class AddshowAssociateDetails
    {
        public AddshowAssociateDetails()
        {
            _ShowAssociateDetails = new List<ShowAssociateDetails>();
        }
        public List<ShowAssociateDetails> _ShowAssociateDetails { get; set; }
    }

    public class ShowAssociateDetails
    {
        public string Associate_ID { get; set; }
        public string full_name { get; set; }
        public string Developer_id { get; set; }
        public string AssociateFor { get; set; }
        public string Agency_Id { get; set; }
    }

    public class CRMLeadThreadTagType
    {
        public CRMLeadThreadTagType()
        {
            _CRMLeadThreadTagTypelist = new List<CRMLeadThreadTagTypelist>();
            _crm_LeadThreadTag_optionList = new List<crm_LeadThreadTag_optionList>();
        }

        public List<CRMLeadThreadTagTypelist> _CRMLeadThreadTagTypelist { get; set; }
        public List<crm_LeadThreadTag_optionList> _crm_LeadThreadTag_optionList { get; set; }
    }

    public class CRMLeadThreadTagTypelist
    {
        public int AutoID { get; set; }
        public int WebsiteID { get; set; }
        public string LeadThreadTagTypeID { get; set; }
        public string LeadThreadTagValueby { get; set; }
        public string DataType { get; set; }
        public string LeadThreadTagDescription { get; set; }
        public string LeadThreadTagvalue { get; set; }
    }

    public class crm_LeadThreadTag_optionList
    {
        public int AutoID { get; set; }
        public int WebsiteID { get; set; }
        public string LeadThreadTagTypeID { get; set; }
        public string LeadThreadTagValue { get; set; }
        public int Sort_order { get; set; }
    }


    public class CRMActivityThreadTagType
    {
        public CRMActivityThreadTagType()
        {
            _CRMActivityThreadTagTypelist = new List<CRMActivityThreadTagTypelist>();
            _crm_ActivityThreadTag_optionList1 = new List<crm_ActivityThreadTag_optionList>();
        }

        public List<CRMActivityThreadTagTypelist> _CRMActivityThreadTagTypelist { get; set; }
        public List<crm_ActivityThreadTag_optionList> _crm_ActivityThreadTag_optionList1 { get; set; }

    }
    public class CRMActivityThreadTagTypelist
    {
        public int AutoID { get; set; }
        public int WebsiteID { get; set; }
        public string ActivityThreadTagTypeID { get; set; }
        public string ActivityTagValueby { get; set; }
        public string DataType { get; set; }
        public string ActivityThreadDescription { get; set; }
        public string ActivityThreadTagValue { get; set; }
        public int Sort_order { get; set; }
    }

    public class crm_ActivityThreadTag_optionList
    {
        public int AutoID { get; set; }
        public int WebsiteID { get; set; }
        public string ActivityThreadTagTypeID { get; set; }
        public string ActivityThreadTagValue { get; set; }        
        public int Sort_order { get; set; }
    }
    public class Addcrm_ActivityThreadTag_optionList_Progress
    {
        public Addcrm_ActivityThreadTag_optionList_Progress()
        {
            _crm_ActivityThreadTag_optionList_Progress = new List<crm_ActivityThreadTag_optionList_Progress>();
        }
        public List<crm_ActivityThreadTag_optionList_Progress> _crm_ActivityThreadTag_optionList_Progress { get; set; }
    }
    public class crm_ActivityThreadTag_optionList_Progress
    {
        public int AutoID { get; set; }
        public int WebsiteID { get; set; }
        public string ActivityThreadTagTypeID { get; set; }
        public string ActivityThreadTagValue { get; set; }
        public int Sort_order { get; set; }
    }


    /// <summary>
    /// /////******version check details ***////
    /// </summary>

    public class ShowVersionCheck
    {
        public ShowVersionCheck()
        {
            _Version_Check = new List<Version_Check>();
        }
        public List<Version_Check> _Version_Check { get; set; }
    }
    public class Version_Check
    {
        public int version_id { get; set; }
        public string project_name { get; set; }
        public string version_name { get; set; }
        public string Creation_Date { get; set; }
    }

    /////*************************************////////////////


    public class AddCloseLeadActivity
    {
        public AddCloseLeadActivity()
        {
            _CloseLeadActivity = new List<CloseLeadActivity>();
        }
        public List<CloseLeadActivity> _CloseLeadActivity { get; set; }
    }

    public class CloseLeadActivity
    {
        public string ActivityStatusID { get; set; }
    }

    public class AddShowWorkflowSetup
    {
        public AddShowWorkflowSetup()
        {
            _ShowWorkflowSetup = new List<ShowWorkflowSetup>();
        }
        public List<ShowWorkflowSetup> _ShowWorkflowSetup { get; set; }
    }
    public class ShowWorkflowSetup
    {
        public int WorkflowID { get; set; }
        public int WebsiteID { get; set; }
        public string Workflow_Description { get; set; }
    }

    public class AddCrmType_idwithDescr
    {
        public AddCrmType_idwithDescr()
        {
            _CrmType_idwithDescr = new List<CrmType_idwithDescr>();
        }
        public List<CrmType_idwithDescr> _CrmType_idwithDescr { get; set; }
    }

    public class CrmType_idwithDescr
    {
        public string CRMActivityTypeID { get; set; }
        public string Description { get; set; }
    }

    public class Addcrm_displayformDetails
    {
        public Addcrm_displayformDetails()
        {
            _crm_displayformDetails = new List<crm_displayformDetails>();
        }
        public List<crm_displayformDetails> _crm_displayformDetails { get; set; }
    }

    public class crm_displayformDetails
    {
        public string LeadThreadID { get; set; }
        public string CampaignID { get; set; }
        public string SalesChannelID { get; set; }
        public string MediaTypeID { get; set; }
        public string salutation { get; set; }
        public string fname { get; set; }
        public string lname { get; set; }
        public string email { get; set; }
        public string mobile_country_code { get; set; }
        public string mobile { get; set; }
        public string project_id { get; set; }
        public string MediaCategoryID { get; set; }
        public string Associate_ID { get; set; }
       
    }

    public class AddShowStage_Loc_Ptype
    {
        public AddShowStage_Loc_Ptype()
        {
            _lead_thread_stage = new List<lead_thread_stage>();
            _locality_Name = new List<locality_Name>();
            _project_type = new List<project_type>();
        }
        public List<lead_thread_stage> _lead_thread_stage { get; set; }
        public List<project_type> _project_type { get; set; }
        public List<locality_Name> _locality_Name { get; set; }
    }
    
    public class lead_thread_stage
    {
        public string LeadThreadStageID { get; set; }
        public string Description { get; set; }
    }
    public class  project_type
    {
        public string Project_Typeid { get; set; }
        public string Name { get; set; }
        public string  Active { get; set; }
    }
    public class locality_Name
    {
        public string locality_name { get; set; }
        public string locality_id { get; set; }
    }

    public class Addcrm_inactiveReason
    {
        

        public Addcrm_inactiveReason()
        {
            _crm_inactiveReason = new List<crm_inactiveReason>();
            _crm_subactivity = new List<string>();
            _crm_activitystatus = new List<string>();
        }
        public List<crm_inactiveReason> _crm_inactiveReason { get; set; }
        public List<string> _crm_subactivity { get; set; }
        public List<string> _crm_activitystatus { get; set; }
    }
    

    public class crm_inactiveReason
    {
        public string InactiveReasonDescription { get; set; }
        public string InactiveReasonID { get; set; }
        public int QuicklinkoptionID { get; set; }
    }

    public class Addcrm_showInactiveReason
    {
        public Addcrm_showInactiveReason()
        {
            _crm_showInactiveReason = new List<crm_showInactiveReason>();
        }
        public List<crm_showInactiveReason> _crm_showInactiveReason { get; set; }
    }

    public class crm_showInactiveReason
    {
        public string ThreadStatusID { get; set; }
        public string LeadThreadStatus { get; set; }
        public string InactiveReasonDescription { get; set; }
        public string Date { get; set; }
        public string WhyInactive { get; set; }
        public string InactiveReasonID { get; set; }
    }

    public class AddshowDetailStus
    {
        public AddshowDetailStus()
        {
            _show_crm_activity_status = new List<show_crm_activity_status>();
            _show_crm_ActivityThreadSchedulingStatus = new List<show_crm_ActivityThreadSchedulingStatus>();
            _show_crm_WorkflowStages = new List<show_crm_WorkflowStages>();
        }

        public List<show_crm_activity_status> _show_crm_activity_status { get; set; }
        public List<show_crm_ActivityThreadSchedulingStatus> _show_crm_ActivityThreadSchedulingStatus { get; set; }
        public List<show_crm_WorkflowStages> _show_crm_WorkflowStages { get; set; }

    }

    public class show_crm_activity_status
    {
        public string ActivityStatusID { get; set; }
        public string status { get; set; }
    }

    public class show_crm_ActivityThreadSchedulingStatus
    {
        public string ActivityThreadScheduling_StatusID { get; set; }
        public string Status_Description { get; set; }
    }

    public class show_crm_WorkflowStages
    {
        public string Workflow_StageID { get; set; }
        public string Workflow_StageDescription { get; set; }
    }

    public class AddCrm_ActivityThreadConfirmation
    {
        public AddCrm_ActivityThreadConfirmation()
        {
            _Crm_ActivityThreadConfirmation = new List<Crm_ActivityThreadConfirmation>();
        }
        public List<Crm_ActivityThreadConfirmation> _Crm_ActivityThreadConfirmation { get; set; }
    }

    public class Crm_ActivityThreadConfirmation
    {
        public int AutoID { get; set; }
        public string LeadThreadID { get; set; }
        public int WebsiteID { get; set; }
        public string ActivityThreadID { get; set; }
        public string SerialNumber { get; set; }
        public string ConfirmCallDateTime { get; set; }
        public string AssociateID { get; set; }
        public string ActivityThreadScheduling_StatusID { get; set; }
        public string Confirmation_Report { get; set; }
        public string Name { get; set; }
    }

    public class AddCrm_showMedia_Sales
    {
        public AddCrm_showMedia_Sales()
        {
            _Crm_showMedia_Sales = new List<Crm_showMedia_Sales>();
        }
        public List<Crm_showMedia_Sales> _Crm_showMedia_Sales { get; set; }
    }

    public class Crm_showMedia_Sales
    {
        public string SalesChannelDescription { get; set; }
        public string MediaTypeDescription { get; set; }
        public string MediaCategoryDescription { get; set; }
        public string ContactID { get; set; }
    }
    
    public class AddShow_Associates
    {
        public AddShow_Associates()
        {
            _Show_Associates = new List<Show_Associates>();
        }
        public List<Show_Associates> _Show_Associates { get; set; }
    }

    public class Show_Associates
    {
        public string AssociateID { get; set; }
    }

    public class AddShow_PricesheetDetails
    {
        public AddShow_PricesheetDetails()
        {
            _Show_PricesheetDetails = new List<Show_PricesheetDetails>();
            _Show_PricesheetDetails1 = new List<Show_PricesheetDetails1>();
            _Show_PricesheetDetails2 = new List<Show_PricesheetDetails2>();            
        }
        public List<Show_PricesheetDetails> _Show_PricesheetDetails { get; set; }
        public List<Show_PricesheetDetails1> _Show_PricesheetDetails1 { get; set; }
        public List<Show_PricesheetDetails2> _Show_PricesheetDetails2 { get; set; }
        public string Header { get; set; }
        public string AssociateName { get; set; }
        public string AssociateNumber { get; set; }
    }

    public class Show_PricesheetDetails
    {
        public int rowid { get; set; }
        public string chargename { get; set; }
        public string value { get; set; }
        public int sortorder { get; set; }      
        
    }

    public class Show_PricesheetDetails1
    {
        public string Stage_Description { get; set; }
        public string cumu_peramt { get; set; }
    }

    public class Show_PricesheetDetails2
    {
        public string Terms_Condition { get; set; }
    }

    public class AddCrm_SowAreaRate
    {
        public AddCrm_SowAreaRate()
        {
            _Crm_SowAreaRate = new List<Crm_SowAreaRate>();
        }
        public List<Crm_SowAreaRate> _Crm_SowAreaRate { get; set; }
    }
    public class Crm_SowAreaRate
    {
        public string price { get; set; }
        public string rate { get; set; }
        public int areaypeid { get; set; }
        public string Unit { get; set; }
        public string Currency { get; set; }
    }  

    public class AddShow_CountryNames
    {
        public AddShow_CountryNames()
        {
            _Show_CountryNames = new List<Show_CountryNames>();
        }
        public List<Show_CountryNames> _Show_CountryNames { get; set; }
    }

    public class Show_CountryNames
    {
        public string names { get; set; }
        public int country_id { get; set; }
    }

    public class AddShow_StateNames
    {
        public AddShow_StateNames()
        {
            _Show_StateNames = new List<Show_StateNames>();
        }
        public List<Show_StateNames> _Show_StateNames { get; set; }
    }

    public class Show_StateNames
    {
        public string State_Name { get; set; }
        public int country_id { get; set; }
        public int State_id { get; set; }
    }

    public class AddShow_DistrictNames
    {
        public AddShow_DistrictNames()
        {
            _Show_DistrictNames = new List<Show_DistrictNames>();
        }
        public List<Show_DistrictNames> _Show_DistrictNames { get; set; }
    }

    public class Show_DistrictNames
    {
        public string district_Name { get; set; }
        public int country_id { get; set; }
        public int district_id { get; set; }
        public int State_id { get; set; }
    }

    public class Addshow_RegionAddress
    {
        public Addshow_RegionAddress()
        {
            _show_RegionAddress = new List<show_RegionAddress>();
            _show_Regionname = new List<show_Regionname>();
            _show_localityname = new List<show_localityname>();
        }
        public List<show_RegionAddress> _show_RegionAddress { get; set; }
        public List<show_Regionname> _show_Regionname { get; set; }
        public List<show_localityname> _show_localityname { get; set; }
    }
   
    public class show_RegionAddress
    {
        public string full_address { get; set; }        
    }

    public class show_Regionname
    {
        public string region_name { get; set; }
        public string region_id { get; set; }
    }

    public class show_localityname
    {
        public string locality_name { get; set; }
        public string locality_id { get; set; }
    }

    public class AddShow_social_MediaId
    {
        public AddShow_social_MediaId()
        {
            _Show_social_MediaId = new List<Show_social_MediaId>();
        }
        public List<Show_social_MediaId> _Show_social_MediaId { get; set; }
    }
       public class Show_social_MediaId
    {
        public string Contact_Social_Media_ID { get; set; }
        public string Social_Media_Name { get; set; }
    }

    public class Adddeal_status
    {
        public Adddeal_status()
        {
            _crm_dealstatus = new List<crm_dealstatus>();
                
        }
        public List<crm_dealstatus> _crm_dealstatus { get; set; }
    }
    public class crm_dealstatus
    {
        public int Deal_StatusID { get; set; }
        public string Deal_Status { get; set; }
        public string StatusIcon { get; set; }
    }
    public class Addshowcalenderevent
    {
        public Addshowcalenderevent()
        {
            _showcalenderevent = new List<showcalenderevent>();
        }
        public List<showcalenderevent> _showcalenderevent { get; set; }
    }

    public  class showcalenderevent
    {
        public string CalenderSyncID { get; set; }
        public string ActivityThreadID { get; set; }
        public string CalenderEventid { get; set; }
    }

    public class Addshowinteractiontype
    {
        public Addshowinteractiontype()
        {
            _showinteractiontype = new List<showinteractiontype>();
        }
        public List<showinteractiontype> _showinteractiontype { get; set; }
    }

    public class showinteractiontype
    {
        public int Interaction_TypeID { get; set; }
        public string Interaction_TypeDescription { get; set; }
   
    }

    public class Addshowplacementtype
    {
        public Addshowplacementtype()
        {
            _showplacementtype = new List<showplacementtype>();
        }
        public List<showplacementtype> _showplacementtype { get; set; }
    }

    public class showplacementtype
    {    
        public string placement { get; set; }

    }

    public class AddShow_All_Language
    {
        public AddShow_All_Language()
        {
            _Show_All_Language = new List<Show_All_Language>();
            _Show_All_Currency = new List<Show_All_Currency>();
        }
        public List<Show_All_Language> _Show_All_Language { get; set; }
        public List<Show_All_Currency> _Show_All_Currency { get; set; }
    }

    public class Show_All_Language
    {
        public int Languageid { get; set; }
        public string Description { get; set; }
    }
    public class Show_All_Currency
    {
        public int Id { get; set; }
        public string Currency { get; set; }
    }

    public class Addshow_profiledetails
    {
        public Addshow_profiledetails()
        {
            _Show_profiledetails = new List<Show_profiledetails>();
        }
        public List<Show_profiledetails> _Show_profiledetails { get; set; }
    }

    public class Show_profiledetails
    {
        public string fname { get; set; }
        public string mname { get; set; }
        public string lname { get; set; }
        public string gender { get; set; }
        public string address1 { get; set; }
        public string address2 { get; set; }
        public string dob { get; set; }
        public string dob2 { get; set; }
        public string country_id { get; set; }
        public string state_id { get; set; }
        public string pincode { get; set; }
        public string preferCurrency { get;set; }
        public string PreferLanguage { get; set; }
        public string DescribeYourself { get; set; }
        public string time_zone { get; set; }
        public string email { get; set; }
        public string mobile { get; set; }
        public string Country_name { get; set; }
        public string State_Name { get; set; }
        public string locality_name { get; set; }
        public string district_name { get; set; }
        public string profile_pic { get; set; }
        public string driving_licence_Status { get; set; }
        public string Voters_Status { get; set; }
        public string Pan_card_Status { get; set; }
        public string Aadhar_card_Status { get; set; }
        public string passport_Status { get; set; }
        public string driving_licence_no { get; set; }
        public string Voters_ID { get; set; }
        public string Pan_card_no { get; set; }
        public string Aadhar_card_no { get; set; }
        public string passport_no { get; set; }
        public string company { get; set; }
    }

    public class Add_crm_showquotesrera
    {
        public Add_crm_showquotesrera()
        {
            _crm_showquotesrera = new List<crm_showquotesrera>();
        }
        public List<crm_showquotesrera> _crm_showquotesrera { get; set; }
    }

    public class crm_showquotesrera
    {
        public string Project_Config_Id { get; set; }
        public string CARPET_AREA_RERA { get; set; }
        public string Usable_Area { get; set; }
        public string Area_unit { get; set; }
    }

    public class Add_crm_updatequotesResponse
    {
        public Add_crm_updatequotesResponse()
        {
            _crm_updatequotesResponse = new List<crm_updatequotesResponse>();
        }
        public List<crm_updatequotesResponse> _crm_updatequotesResponse { get; set; }
    }

    public class crm_updatequotesResponse
    {
        public string Leademail { get; set; }
        public string Leadname { get; set; }
        public string Associatename { get; set; }
        public string Associatenumber { get; set; }
        public string Associateemail { get; set; }     
    }


    public class Add_crm_Show_ActivityDetails
    {
        public Add_crm_Show_ActivityDetails()
        {
            _crm_Show_ActivityDetails = new List<crm_Show_ActivityDetails>();
        }
        public List<crm_Show_ActivityDetails> _crm_Show_ActivityDetails { get; set; }
    }

    public class crm_Show_ActivityDetails
    {
        public string Activitysubtype { get; set; }
        public string Channel_Description { get; set; }
        public string Project_Name { get; set; }
        public string Location { get; set; }
        public string Lattitude { get; set; }
        public string Longitude { get; set; }
    }

    public class Add_crm_Show_Apptokendetails
    {
        public Add_crm_Show_Apptokendetails()
        {
            _crm_Show_Apptokendetails = new List<crm_Show_Apptokendetails>();
        }
        public List<crm_Show_Apptokendetails> _crm_Show_Apptokendetails { get; set; }
    }

    public class crm_Show_Apptokendetails
    {
        public string ApptokenID { get; set; }
        public string dob { get; set; }
        public string doa { get; set; }
        public string address1 { get; set; }
        public string address2 { get; set; }
        public string Work_Location { get; set; }
        public string work_company { get; set; }
        public string Self_Employed_Professional { get; set; }
        public string locality_name { get; set; }
        public string Educational_qualification { get; set; }
        public string district_name { get; set; }
        public string email { get; set; }
    }

    public class Add_crm_show_knowledgebase
    {
        public Add_crm_show_knowledgebase()
        {
            _crm_show_knowledgebase = new List<crm_show_knowledgebase>();
        }
        public List<crm_show_knowledgebase> _crm_show_knowledgebase { get; set; }
    }

    public class crm_show_knowledgebase
    {
        public int KnowledgeBaseContentID { get; set; }
        public int WebsiteID { get; set; }
        public int KnowledgeBaseID { get; set; }
        public int ParentKnowledgeBaseContentID { get; set; }
        public string KnowledgeBaseContentDescription { get; set; }      
        public string BannerImage { get; set; }
        public string KnowledgeBaseDescription { get; set; }
        public int Countrecord { get; set; }
        public int Pos { get; set; }
        public string Filetype { get; set; }
        public string DocumentDate { get; set; }
        public string Posturl { get; set; }
    }

    public class Add_crm_showlead_activitydetails
    {
        public Add_crm_showlead_activitydetails()
        {
            _crm_showlead_activitydetails = new List<crm_showlead_activitydetails>();
            _crm_show_Activitychannel = new List<crm_show_Activitychannel>();
        }
        public List<crm_showlead_activitydetails> _crm_showlead_activitydetails { get; set; }
        public List<crm_show_Activitychannel> _crm_show_Activitychannel { get; set; }
    }
    public class crm_showlead_activitydetails
    {
        public string Start_Date { get; set; }
        public string End_Date { get; set; }
        public string Start_Time { get; set; }
        public string End_Time { get; set; }
        public string Project_Name { get; set; }
        public string Site_Address { get; set; }
        public string Project_Longitude { get; set; }
        public string Project_Lattitude { get; set; }
        public string Project_Locality { get; set; }
        public string full_name { get; set; }
        public string Lead_address { get; set; }
        public string pincode { get; set; }
        public string Lead_Address1 { get; set; }
        public string Lead_Address2 { get; set; }
        public string Lead_City_name { get; set; }
        public string Lead_State_name { get; set; }
        public string Lead_Country_name { get; set; }
        public string Lead_Longitude { get; set; }
        public string Lead_Lattitude { get; set; }
        public string lead_locality { get; set; }
    }

    public class crm_show_Activitychannel
    {
        public string ActivityChannelID { get; set; }
        public string CRMActivityTypeID { get; set; }
        public string Channel_Description { get; set; } 
    }

    public class Add_crm_send_documentonwhatsapp
    {
        public Add_crm_send_documentonwhatsapp()
        {
            _crm_show_docpath = new List<crm_show_docpath>();
            _crm_showmobile = new List<crm_showmobile>();
        }
        public List<crm_show_docpath> _crm_show_docpath { get; set; }
        public List<crm_showmobile> _crm_showmobile { get; set; }
    }
    public class crm_show_docpath
    {        
        public string ArticleFilePath { get; set; }
    }

    public class crm_showmobile
    {
        public string mobile_no { get; set; }      
    }

    public class AddShowCompany_detail
    {
        public AddShowCompany_detail()
        {
            _Show_company_detail = new List<Show_company_detail>();          
        }
        public List<Show_company_detail> _Show_company_detail { get; set; }      
    }

    public class Show_company_detail
    {
        public string Company_Name { get; set; }
        public int Company_ID { get; set; }
    }

    public class get_ApplicantwithProject 
    {
        public  string Name { get; set; }
        public string Project_Logo { get; set; }
        public string full_name { get; set; }
        public string email { get; set; }
        public string mobile { get; set; }

        public string activitythreadID { get; set; }
    }

    public class ActivitySubtype
    {
        public ActivitySubtype()
        {
            _ActivitySubtype = new List<ActivitySubtype>();
        }
        public List<ActivitySubtype> _ActivitySubtype { get; set; }
        public string ActivitySubTypeID { get; set; }
        public string Description { get; set; }

    }

    public class NotificationChatData
    {
        public string applicantID { get; set; }
        public string AssociateID { get; set; }
        public string feedcount { get; set; }
        public string applicant_name { get; set; }
        public string Associate_name { get; set; }
        public string ProjectID { get; set; }

        public string ThreadID { get; set; }
    }


    public class CampaignAnalysis
    {
        public CampaignAnalysis()
        {
          
            _CampaignCount = new CampaignCount();
            _CampaignCallerDate = new List<CampaignCallerDate>();
            _CampaignAction = new List<CampaignAction>();
            _CampaignLead = new List<CampaignLead>();
            _CampaignCallerData = new List<CampaignCallerData>();
        }
        public CampaignCount _CampaignCount { get; set; }
        public List<CampaignCallerDate> _CampaignCallerDate { get; set; }
        public List<CampaignAction> _CampaignAction { get; set; }
        public List<CampaignLead> _CampaignLead { get; set; }
        public List<CampaignCallerData> _CampaignCallerData { get; set; }




    }

    public class CampaignCount
    {
        public string CallerCount { get; set; }
    }
    public class CampaignCallerDate
    {
        public string CallDateTime { get; set; }
        public string Callerfull_name { get; set; }
        public string TelecallerID { get; set; }
        public string unknown { get; set; }
    }
    public class CampaignAction
    {
        public string TelecallerID { get; set; }
        public string Callerfull_name { get; set; }
        public string CAction { get; set; }
        public string ActionOn { get; set; }
        public string ActionID { get; set; }
        public string Count { get; set; }
    }
    public class CampaignCallerData
    {
        public string WebsiteID { get; set; }
        public string CallLOgID { get; set; }
        public string CallDateTime { get; set; }
        public string ActionID { get; set; }
        public string Calllogid { get; set; }
        public string LeadName { get; set; }
        public string Telphone { get; set; }
        public string Emailid { get; set; }
        public string Callerfull_name { get; set; }
        public string CAction { get; set; }
        public string ActionOn { get; set; }       
        public string Comments { get; set; }
        public string VoiceFile { get; set; }        
        public string ActionCount { get; set; }
    }
    public class CampaignLead
    {
        public string Calllogid { get; set; }
        public string LeadName { get; set; }
        public string Telphone { get; set; }
        public string Emailid { get; set; }
        public string Callerfull_name { get; set; }
        public string CAction { get; set; }
        public string ActionOn { get; set; }
        public string CallDateTime { get; set; }
        public string Comments { get; set; }
        public string VoiceFile { get; set; }
        public string ActionID { get; set; }
        public string TelecallerID { get; set; }
        public string ActionCount { get; set; }
        public string ListCampaignID { get; set; }
    }

    public class ActivityLocationType
    {
        public string ActivityLocationTypeID { get; set; }
        public string Activitylocationtype { get; set; }
    }
    public class LoginModelWorkplace
    {
        public string result { get; set; }
        public string applicant_id { get; set; }
        public MobileModel _Re_Check_mobile { get; set; }
    }
    public class MobileModel
    {
        public string isverified { get; set; }
        public string applicant_id { get; set; }
    }

}