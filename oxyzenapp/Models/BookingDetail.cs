using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OxyzenHomes.Models
{
    public class BookingDetail
    {
        public string Agency { get; set; }
        public string Project { get; set; }
        public string ProjectId { get; set; }
        public string BookingID { get; set; }
        public string create_date { get; set; }
        public string Name { get; set; }
        public string status { get; set; }
        public string Building { get; set; }
        public string wing { get; set; }
        public string floorno { get; set; }
        public string basicvalue { get; set; }
        public string TotalValue { get; set; }
        public string associate { get; set; }
        public string Unit_no { get; set; }
        public string entry_direction { get; set; }
        public string View_Text { get; set; }
        public string Generate_flat_no { get; set; }
        public string Config_description { get; set; }
        public string RERA_Carpet { get; set; }
        public string ExtenSION_Area_RERA { get; set; }
        public string Total_AREA_RERA { get; set; }
        public string Area_unit { get; set; }
        public string Housing_Description { get; set; }
        public string Extension_Detail { get; set; }
        public string balcony { get; set; }
        public string Roomsize { get; set; }
        public string bank { get; set; }
        public string banktype { get; set; }
        public string accountnumber { get; set; }
        public string SourceText { get; set; }
        public string Mediaid { get; set; }
        public string  associateid { get; set; }
        public string loanstatus { get; set; }
        public string flatnumber { get; set; }
        public string received { get; set; }
        public string Balance { get; set; }

    }


    public class extentionview
    {
        public string Project_Config_Id { get; set; }
        public string AreaTypeIcon { get; set; }
        public string Component_Name { get; set; }
        public string Actual_Area { get; set; }

        public string Area_Unit { get; set; }
    }

    public class ShowBooking_detail
    {
        public ShowBooking_detail()
        {
            _Show_Booking_detail = new List<BookingDetail>();
        }
        public List<BookingDetail> _Show_Booking_detail { get; set; }
    }
    public class Booking_detailDescription
    {
        public Booking_detailDescription()
        {
            ExtensionviewList = new List<extentionview>();
            Bookingdetails = new BookingDetail();
        }

        public BookingDetail Bookingdetails { get; set; }

        public List<extentionview> ExtensionviewList { get; set; }
    }
    public class Relationshipdetail
    {
        public Relationshipdetail()
        {
            RelationshipsList = new List<Relationships>();
          
        }

        public List<Relationships> RelationshipsList { get; set; }
    }
    public class Relationships
    {
        public int id { get; set; }
        public string RelationshipID { get; set; }
        public string RelationshipDescription { get; set; }
    }
    public  class Buyers
    {
        public int Id { get; set; }
        public string BuyersetId { get; set; }
        public string name { get; set; }
        public string Buyertype { get; set; }
        public string ContactId { get; set; }
        public string CompanyID { get; set; }
        public string AuthorizedSignatureid { get; set; }
        public string Authorizeletter { get; set; }
        public string Boardresolution { get; set; }
        public string Operatethroughpoa { get; set; }
        public string Poaholderid { get; set; }
        public string Poatype { get; set; }
        public string SigningOrder { get; set; }
        public string Relationshipid { get; set; }
    }
    public class PrimayRecord
    {
        public string project { get; set; }
        public string buyer{ get; set; }
        public string Bookingid{ get; set; }
    }


    public class ScheduledetailList
    {
        public ScheduledetailList()
        {
            Scheduledetail = new List<Scheduledetail>();

        }

        public List<Scheduledetail> Scheduledetail { get; set; }
    }
    public class Scheduledetail
    {
        public string stageid { get; set; }
        public string stagename { get; set; }
        public string Total { get; set; }
        public string dueamount { get; set; }
        public string recived { get; set; }
        public string Balance { get; set; }
        public string Sort_order { get; set; }
        public string Paymentstage { get; set; }
        public string Stageamountdue { get; set; }
        public string BasicPersentage { get; set; }
        public string Chargesname { get; set; }

    }


    public class AddGetBookingprice
    {
        public AddGetBookingprice()
        {
            _GetBookingprice = new List<GetBookingprice>();

        }

        public List<GetBookingprice> _GetBookingprice { get; set; }
    }
    public class GetBookingprice
    {
        public int rowid { get; set; }
        public int ID { get; set; }
        public string chargename { get; set; }
        public string value { get; set; }
        public string rate { get; set; }
        public string type { get; set; }
        public string area { get; set; }
       

    }

    public class AddFinancedetail
    {
        public AddFinancedetail()
        {
            _Financedetail = new List<Financedetail>();

        }
                public List<Financedetail> _Financedetail { get; set; }
    }
    public class GetBankdetail
    {
        public GetBankdetail()
        {
            _Financedetail = new List<Bankdetail>();

        }
        public List<Bankdetail> _Financedetail { get; set; }
    }
    public class Financedetail
    {    
        public string fi_id { get; set; }
        public int id { get; set; }
        public string name { get; set; }
        public int PaymentInstrument_TypeID { get; set; }
        public string PaymentInstrument_Description { get; set; }


    }
    public class Bankdetail
    {
        public int ID { get; set; }
        public string Bankname { get; set; }
        public int Bank_id { get; set; }
        public string Bankbranchcode { get; set; }
        public string BankAccounttype { get; set; }
        public string BankAccountnumber { get; set; }

    }

    public class AddFinancial_Institution
    {
       

        public AddFinancial_Institution()
        {
            _Financial_Institution = new List<Financial_Institution>();
            _GetbookingLoanDetail = new List<GetbookingLoanDetail>();
            _paymentDetail = new List<PaymentDetail>();
        }
        public List<Source> _Source { get; set; }
        public List<Financial_Institution> _Financial_Institution { get; set; }
        public List<GetbookingLoanDetail> _GetbookingLoanDetail { get; set; }
        public List<PaymentDetail> _paymentDetail { get; set; }
    }

    public class Source
    {
        public string text { get; set; }
    }

    public class PaymentDetail
    {
        public int PaymentID { get; set; }
        public string BookingId { get; set; }
        public string Type { get; set; }
        public string Printid { get; set; }
        public string Createdate { get; set; }
        public int Istrumentissueby { get; set; }
        public int Fiid { get; set; }
        public int Instrumenttypeid { get; set; }
        public string InstrumentNumber { get; set; }
        public int InstrumentFiid { get; set; }
        public int InstrumentIfsccode { get; set; }
        public int Companyid { get; set; }
        public int Bankid { get; set; }
        public string Currency { get; set; }
        public decimal Amount { get; set; }
        public int Paymentstatusid { get; set; }
        public int Buyerwallettransid { get; set; }
        public int Developerwallettransid { get; set; }
        public int GlbPostingtransid { get; set; }
        public string Date { get; set; }
        public string documenturl { get; set; }
    }

    public class Financial_Institution
    {
        public int Fi_id { get; set; }
        public string logo { get; set; }
        public string name { get; set; }
        public int FI_Loan_Scheme_ID { get; set; }
        public string FI_Scheme_Name { get; set; }
        public string DownPayment { get; set; }
        public string LoanAmount { get; set; }
        public string Interest_Rate_General { get; set; }
        public string interest_type { get; set; }
        public string Scheme_Name { get; set; }
        public string PaymentID { get; set; }
        public string Date { get; set; }
        public string PrintID { get; set; }
        public string Paymentid { get; set; }
        public string Amount { get; set; }
        public string Totalcost { get; set; }
        public string settleamount { get; set; }
        public string Loanagreementsigndate { get; set; }
        public string Loanagreementno { get; set; }
        public string Loanprocessing { get; set; }
        public string Project { get; set; }
        public string associate { get; set; }
        public string Total { get; set; }
        public string ID { get; set; }
    }

    public class GetbookingLoanDetail
    {
        public int ID { get; set; }
        public string Bookingid { get; set; }
        public int Fiid { get; set; }
        public string Fischemeid { get; set; }
        public string schemeid { get; set; }
        public string Interestrate { get; set; }
        public string Interesttype { get; set; }
        public string ApplicationId { get; set; }
        public string Downpayment { get; set; }
        public string AppliedLoanAmount { get; set; }
        public string ApprovedLoanAmount { get; set; }
        public string BuyerAccepted { get; set; }
        public string Fi_name { get; set; }
        public int PaymentStatusID { get; set; }
        public string PaymentStatus { get; set; }
        public string Status { get; set; }
        public string logo { get; set; }
        public string Loanprocessing { get; set; }
        public string Loanagreementno { get; set; }
        public string Loanagreementsigndate { get;set;}
    }

    public class Addre_GetInterstRate
    {
        public Addre_GetInterstRate()
        {
            _re_GetInterstRate = new List<re_GetInterstRate>();
        }
        public List<re_GetInterstRate> _re_GetInterstRate { get; set; }
    }

    public class re_GetInterstRate
    {
        public int interest_typeid { get; set; }
        public string rate_type { get; set; }
        public string  created_date { get; set; }
        public string is_active { get; set; }
        public string TotalValue { get; set; }
    }

    public class Addre_getregionname
    {
        public Addre_getregionname()
        {
            _re_getregionname = new List<re_getregionname>();
        }
        public List<re_getregionname> _re_getregionname { get; set; }
    }

    public class re_getregionname
    {
        public int id { get; set; }
        public string name { get; set; }
        public string type { get; set; }
    }
    public class AddRe_getRate_Period
    {
        public AddRe_getRate_Period()
        {
            _Re_getRate_Period = new List<Re_getRate_Period>();
        }
        public List<Re_getRate_Period> _Re_getRate_Period { get; set; }
    }

    public class Re_getRate_Period
    {     
        public int id { get; set; }
        public string name { get; set; }
        public string RatePeriod { get; set; }
        public string Rate { get; set; }
        public string Bookingid { get; set; }
        public int Interestid { get; set; }
        public string Interestperiod { get; set; }
        public string Interestnoteid { get; set; }
        public string Posted { get; set; }
        public string postingdate { get; set; }
        public string Calculateinterestamount { get; set; }
        public string waivedamount { get; set; }
        public string Finalamount { get; set; }
        public string Buyerwallettranid { get; set; }
        public string Developerwallettranid { get; set; }
        public string Glbpostingtransid { get; set; }
        public string Createdate { get; set; }
        public string Total { get; set; }
        public string CalculateTotal { get; set; }
        public string waivedTotal { get; set; }
        public string interestmonth { get; set; }
        public string interestYear { get; set; }

        public string monthtype { get; set; }
    }

    public class AddRe_GetCommissionDetail
    {
        public AddRe_GetCommissionDetail()
        {
            _Re_GetCommissionDetail = new List<Re_GetCommissionDetail>();
            _Re_GetCommissionDetailvalue = new List<Re_GetCommissionDetailvalue>();
            _Re_GetDistributableAmount = new List<Re_GetDistributableAmount>();
            _Re_getCommissionlist = new List<Re_getCommissionlist>();
        }
        public List<Re_GetCommissionDetail> _Re_GetCommissionDetail { get; set; }
        public List<Re_GetCommissionDetailvalue> _Re_GetCommissionDetailvalue { get; set; }
        public List<Re_GetDistributableAmount> _Re_GetDistributableAmount { get; set; }
        public List<Re_getCommissionlist> _Re_getCommissionlist { get; set; }
    }
    public class Re_GetCommissionDetail
    {
        public int Basiccomponentid { get; set; }
        public string BasicValue_Component { get; set; }
        public string Value { get; set; }        
    }
    public class Re_GetCommissionDetailvalue
    {       
        public string DeveloperBillvalue { get; set; }
        public string duedate { get; set; }
        public int status { get; set; }
    }

    public class Re_GetDistributableAmount
    {
        public string DistributablecommsionPercent { get; set; }
        public string Name { get; set; }
        public string Distributablecommsionvalue { get; set; }
    }
    public class Re_getCommissionlist
    {
        public string Bookingid { get; set; }
        public string Agency_name { get; set; }
        public string Slab_Percent { get; set; }
        public string Calculated { get; set; }
        public string Booked { get; set; }
    }

    public class AddRe_searchtags_record
    {
        public AddRe_searchtags_record()
        {
            _Re_searchtags_record = new List<Re_searchtags_record>();
        }
        public List<Re_searchtags_record> _Re_searchtags_record { get; set; }
    }

    public class Re_searchtags_record
    {
        public string locality { get; set;}
        public string region { get; set; }
        public string district { get; set; }
    }

    public class AddRe_getbuildings
    {
        public AddRe_getbuildings()
        {
            _Re_getbuildings = new List<Re_getbuildings>();
        }
        public List<Re_getbuildings> _Re_getbuildings { get; set; }
    }

    public class Totalcommission
    {
        public string Directsalesvalue { get; set; }

        public string Directsalesvaluedue { get; set; }

        public string Directcommission { get; set; }
        public string Directcommissiondue { get; set; }
        public string Directunitcount { get; set; }
        public string Directunitcountdue { get; set; }
        public string Networksalesvalue { get; set; }
        public string Networksalesvaluedue { get; set; }
        public string Networkcommission { get; set; }
        public string Networkcommissiondue { get; set; }
        public string Netwrokunitcount { get; set; }
        public string Netwrokunitcountdue { get; set; }
        public string Directfee { get; set; }
        public string Netwrokfee { get; set; }
        public string finalcommmission { get; set; }
        public string frommonth { get; set; }
        public string tomonth { get; set; }
        public string fromyear { get; set; }
        public string toyear { get; set; }
    }

    public class Re_getbuildings
    {
        public string Building_Id { get; set; }
        public string Building_Name { get; set; }
       
    }

    public class AddRe_getregions
    {
        public AddRe_getregions()
        {
            _Re_getregions = new List<Re_getregions>();
        }
        public List<Re_getregions> _Re_getregions { get; set; }
    }
    public class Re_getregions
    {
        public int region_id { get; set; }
        public string region_name { get; set; }      
    }

    public class AddRe_getAgency_Developerlist
    {
        public AddRe_getAgency_Developerlist()
        {
            _Re_getDeveloperlist = new List<Re_getDeveloperlist>();
            _Re_getAgencylist = new List<Re_getAgencylist>();
            _Re_getAgencytypelist = new List<Re_getAgencytypelist>();
            _Re_Check_mobile = new List<Re_Check_mobile>();
        }
        public List<Re_getDeveloperlist> _Re_getDeveloperlist { get; set; }
        public List<Re_getAgencylist> _Re_getAgencylist { get; set; }
        public List<Re_getAgencytypelist> _Re_getAgencytypelist { get; set; }
        public List<Re_Check_mobile> _Re_Check_mobile { get; set; }
    }
    public class Re_getDeveloperlist
    {
        public int Developer_Id { get; set; }
        public string Company_Name { get; set; }
    }
    public class Re_getAgencylist
    {
        public string Agency_id { get; set; }
        public string Agencyname { get; set; }
        public string Company_ID { get; set; }
        public string Contact_ID { get; set; }
        public string name { get; set; }
        public string contactno { get; set; }
    }
    public class Re_getAgencytypelist
    {
        public int Agency_TypeID { get; set; }
        public string Sort_Code { get; set; }
        public string Agency_Type_Description { get; set; }
    }

    public class Re_Check_mobile
    {
        public string applicant_id { get; set; }
        public string mobile_no { get; set; }
        public string AssociateFor { get; set; }
        public string Agency_ID { get; set; }
        public string Company_ID { get; set; }
        public string name { get; set; }
        public string isverified { get; set;}
        public string associatename { get; set; }
    }
    public class AddGet_AgencyRegionList
    {
        public AddGet_AgencyRegionList()
        {
            _Get_AgencyRegionList = new List<Get_AgencyRegionList>();
            _Get_Agency_invites = new List<Get_Agency_invites>();
        }
        public List<Get_AgencyRegionList> _Get_AgencyRegionList { get; set; }
        public List<Get_Agency_invites> _Get_Agency_invites { get; set; }
    }
    
    public class Get_AgencyRegionList
    {
        public int Operational_Region_Id { get; set; }
        public string Agency_ID { get; set; }
        public int Region_Id { get; set; }
        public int Locality_id { get; set; }
        public string region_name { get; set; }
        public string AgencyRegion_ApplicantID { get; set; }
    }

    public class Get_demandletterList
    {
        public Get_demandletterList()
        {
            _Get_demandletterList = new List<Get_demandletter>();
           
        }
        public List<Get_demandletter> _Get_demandletterList { get; set; }
       
    }


    public class Get_demandletter
    {
        public string BookingId { get; set; }
        public string Demandletterid { get; set; }
        public string Demandletterdate { get; set; }
        public string Paymentstagename { get; set; }
        public string Frompaymentschedule { get; set; }
        public string Topaymentschedule { get; set; }
        public int ID { get; set; }
        public string Paymentstageid { get; set; }
        public string FrompaymentscheduleId { get; set; }
        public string TopaymentscheduleId { get; set; }
        public string Currency { get; set; }
        public string Amount { get; set; }
        public string prebalance { get; set; }
        public string Interest { get; set; }
        public string Total { get; set; }
        public string Generatedpdf { get; set; }
        public string Demandto { get; set; }
        public string Demandslab { get; set; }

    }

    public class Get_Agency_invites
    {
        public string Agency_ID { get;set; }
        public string email { get; set; }
        public string mobile { get; set; }
        public string full_name { get; set; }
        public string Agency_Name { get; set; }
        public string InviteStatus { get; set; }
        public string Invite_Date { get; set; }
        public string JoiningDate { get; set; }
        public string Contact_ID { get; set; }      
        public string Company_ID { get; set; }
        public string join_Agency { get; set; }
        public string AutoID { get; set; }
        public string image { get; set; }
        public string TargetConversiondate { get; set; }
        public string Associate_ID { get; set; }

    }

    public class AddRegistration_Detail
    {
        public AddRegistration_Detail()
        {
            _Registration_Detail = new List<Registration_Detail>();

        }
        public List<Registration_Detail> _Registration_Detail { get; set; }

    }
    public class Registration_Detail
    {
        public string ID { get;set;}
        public string Bookingid { get;set;}
        public string Registrationdate { get;set;}
        public string Registerationauthority { get;set;}
        public string Description { get;set;}
        public string Registrationnumber { get;set;}
        public string Registrationoffice { get;set;}      

    }

    public class AddShowAgencyDownline
    {
        public AddShowAgencyDownline()
        {
            _ShowAgencyDownline = new List<ShowAgencyDownline>();
        }
        public List<ShowAgencyDownline> _ShowAgencyDownline { get; set; }
    }

    public class ShowAgencyDownline
    {
        public string MenuNumber { get; set; }
        public string ParentNumber { get; set; }
        public string MenuName { get; set; }
        public string Uri { get; set; }
        public string Icon { get; set; }
        public string Agency_ID { get; set; }
    }

    public class AddBuildingcount
    {
        public AddBuildingcount()
        {
            _Buildingcount = new List<Buildingcount>();
        }
        public List<Buildingcount> _Buildingcount { get; set; }
    }
    public class Buildingcount
    {
        public string Building_Id { get; set; }
        public string Building_Name { get; set; }
        public string Total { get; set; }
        public string Booked { get; set; }
        public string Available { get; set; }  
        public string Inventory_ID { get; set; }
        public string Project_ID { get; set; }
        public string Floor_LayoutID { get; set; }
        public string Wing_ID { get; set; }
        public string FloorNumber { get; set; }
        public string Unit_Code { get; set; }
        public string Generate_Unit_Name { get; set; }
        public string Project_Config_Id { get; set; }
        public string Entry_Direction { get; set; }
        public string EntryDirectionText { get; set; }
        public string ViewText { get; set; }
        public string OverallPlCValue { get; set; }
        public string Currency { get; set; }
        public string AreaUnit { get; set; }
        public string wing_name { get; set; }
        public string floor_layout_name { get; set; }
        public string HousingUnit_ConfigID { get; set; }
        public string carpet_area { get; set; }
        public string salable_area { get; set; }
        public string CARPET_AREA_RERA { get; set; }
        public string Basic_Config_Name { get; set; }
        public string area { get; set; }
        public string Unit_id1_area { get; set; }
        public string plc_areaunit { get; set; }
        public string UnitStatus_ColorCode { get; set; }  
        public string ExtensionArea { get; set; }
        public string Usablearea { get; set; }
        public string basicamount { get; set; }
        public string Total_Value { get; set; }       
    }

    public class Get_networkagencycommission
    {
        public Get_networkagencycommission()
        {
            _networkagencycommission = new List<networkagencycommission>();
        }
        public List<networkagencycommission> _networkagencycommission { get; set; }
    }

    public class networkagencycommission
    {
        public string Agencyid { get; set; }
        public int agencycount { get; set; }
        public string Payblecommission { get; set; }
        public string Agency_name { get; set; }
        public string frommonth { get; set; }
        public string tomonth { get; set; }
        public string fromyear { get; set; }
        public string toyear { get; set; }
    }

    public class Get_AgencyRERA_Detail
    {
        public Get_AgencyRERA_Detail()
        {
            _AgencyRERA_Detail = new List<AgencyRERA_Detail>();
        }
        public List<AgencyRERA_Detail> _AgencyRERA_Detail { get; set; }
    }

    public class AgencyRERA_Detail
    {       
        public string RERAState_Name { get; set; }
        public string ReraRegistrationNumber { get; set; }
        public string RegistrationDate { get; set; }
        public string Validupto { get; set; }
        public string AssociationShortName { get; set; }
        public string Since { get; set; }
        public string MemberTypeDescription { get; set; }
        public string MemberDesignationDescription { get; set; }
        public string BillNumber { get; set; }
        public string Company_Name { get; set; }
        public string Billamount { get; set; }
        public string gst { get; set; }
        public string Totalamount { get; set; }
        public string BillDateTime { get; set; }
        public string floorno { get; set; }
    }
    public class Get_showAppAccounts_AgencyID
    {
        public Get_showAppAccounts_AgencyID()
        {
            _AppAccounts_AgencyID = new List<AppAccounts_AgencyID>();
        }
        public List<AppAccounts_AgencyID> _AppAccounts_AgencyID { get; set; }
    }

    public class AppAccounts_AgencyID
    {
        public string AppAccountID { get; set; }
        public string App_ID { get; set; }
        public string App_Name { get; set; }
        public string Description { get; set; }
        public string AccountOf { get; set; }
        public string Developer_Id { get; set; }
        public string Agency_ID { get; set; }
        public string AccountNumber { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string Active { get; set; }
        public string Sts { get; set; }
    }

    public class Get_crm_show_VendorAccountAgencyID
    {
        public Get_crm_show_VendorAccountAgencyID()
        {
            _crm_show_VendorAccountAgencyID = new List<crm_show_VendorAccountAgencyID>();
        }
        public List<crm_show_VendorAccountAgencyID> _crm_show_VendorAccountAgencyID { get; set; }
    }

    public class crm_show_VendorAccountAgencyID
    {
        public string VendorTitle { get; set; }
        public string VendorAccountLogin { get; set; }
        public string VendorAccountPassword { get; set; }
        public string VendorCurrency { get; set; }
        public string VendorWalletBalance { get; set; }
        public string Description { get; set; }      
    }

    public class BusinessFirms
    {
        public BusinessFirms()
        {
            _AgencyCompany_Detail = new List<AgencyCompany_Detail>();
            _Agency_Company_Address = new List<Agency_Company_Address>();
            _Agency_Company_Bank = new List<Agency_Company_Bank>();
            _Agency_Company_Designation = new List<Agency_Company_Designation>();
        }
        public List<AgencyCompany_Detail> _AgencyCompany_Detail { get; set; }
        public List<Agency_Company_Address> _Agency_Company_Address { get; set; }
        public List<Agency_Company_Bank> _Agency_Company_Bank { get; set; }
        public List<Agency_Company_Designation> _Agency_Company_Designation { get; set; }
    }
        public class AgencyCompany_Detail
        { 
        public List<AgencyCompany_Detail> _List_AgencyCompany_Detail { get; set; }
        public string AgencyID { get; set; }
        public int Company_ID { get; set; }
        public string name { get; set; }
        public int website_Id { get; set; }
        public string Established_Since { get; set; }
        public string Website_Url { get; set; }
        public string type_desc { get; set; }
        public string Subscription_Number { get; set; }
        public string TaxStatusDescription { get; set; } 

        }
    public class Agency_Company_Address
    {     
        public string Company_Address_Type { get; set; }
        public string address1 { get; set; }
        public string address2 { get; set; }
        public string Pincode { get; set; }    
        public string locality_name { get; set; }
        public string district_name { get; set; }
        public string Company_PhoneNumber { get; set; }
    }

    public class Agency_Company_Bank
    {
        public string BANK { get; set; }
        public string Bankroutecode { get; set; }
        public string Bankswiftcode { get; set; }
        public string Bankbranchcode { get; set; }
        public string BankAccountnumber { get; set; }
        public string status { get; set; }
        public string BankAccountTypeDescription { get; set; }
        public string Branch_address { get; set; }
        public string Branch_Contact_no { get; set; }
    }

    public class Agency_Company_Designation
    {
        public string Designations { get; set; }
        public string ReportingDesignations { get; set; }
        public string Detailed_Profile { get; set; }      
    }

    public class AddshowCompany_Address_Type
    {
        public AddshowCompany_Address_Type()
        {
            _getCompany_Address_Type = new List<getCompany_Address_Type>();          
        }
        public List<getCompany_Address_Type> _getCompany_Address_Type { get; set; }        
    }
    public class getCompany_Address_Type
    {
        public int Company_Address_typeID { get; set; }
        public string Company_Address_Type { get; set; }
    }

    public class AddshowCompany_BankAccount_Type
    {
        public AddshowCompany_BankAccount_Type()
        {
            _getCompany_BankAccount_Type = new List<getCompany_BankAccount_Type>();
        }
        public List<getCompany_BankAccount_Type> _getCompany_BankAccount_Type { get; set; }
    }
    public class getCompany_BankAccount_Type
    {
        public int BankAccountTypeID { get; set; }
        public string BankAccountTypeDescription { get; set; }
    }

    public class AddGetContact_Detail
    {
        public AddGetContact_Detail()
        {
            _GetContact_Detail = new List<GetContact_Detail>();
        }
        public List<GetContact_Detail> _GetContact_Detail { get; set; }
    }
    public class GetContact_Detail
    {
        public string LeadthreadID { get; set; }
        public string Name { get; set; }
        public string email { get; set; }
        public string mobile { get; set; }

    }

    public class AddGetCompany_RegistrationTypes
    {
        public AddGetCompany_RegistrationTypes()
        {
            _Company_RegistrationTypes = new List<Company_RegistrationTypes>();
            _Company_RegistrationTypesDetail = new List<Company_RegistrationTypesDetail>();
        }
        public List<Company_RegistrationTypes> _Company_RegistrationTypes { get; set; }
        public List<Company_RegistrationTypesDetail> _Company_RegistrationTypesDetail { get; set; }
    }
    public class Company_RegistrationTypes
    {
        public string RegistrationTypeID { get; set; }
        public string RegistrationTypes { get; set; }   

    }
    public class Company_RegistrationTypesDetail
    {
        public string RegistrationNumber { get; set; }
        public string RegistrationSince { get; set; }
        public string Validupto { get; set; }

    }

    public class AddCompanyExecutive_Contact
    {
        public AddCompanyExecutive_Contact()
        {
            _CompanyExecutive_Contact = new List<CompanyExecutive_Contact>();
            _CompanyExecutive_detail = new List<CompanyExecutive_detail>();
        }
        public List<CompanyExecutive_detail> _CompanyExecutive_detail { get; set; }
        public List<CompanyExecutive_Contact> _CompanyExecutive_Contact { get; set; }
    }
    public class CompanyExecutive_Contact
    {
        public string Contact_Id { get; set; }
        public string Company_ID { get; set; }
        public string contact_name { get; set; }    

    }
    public class CompanyExecutive_detail
    {
        public string Designations { get; set; }
        public string Status { get; set; }
        public string From_Date { get; set; }
        public string To_Date { get; set; }
    }
    public class Getcrm_lead_thread_stage
    {
        public Getcrm_lead_thread_stage()
        {
            _Recrm_lead_thread_stage = new List<Recrm_lead_thread_stage>();
        }
        public List<Recrm_lead_thread_stage> _Recrm_lead_thread_stage { get; set; }
    }

    public class Recrm_lead_thread_stage
    {
        public string Description { get; set; }
        public string LeadStageProgressPercentage { get; set; }
        public string ThreadstageId { get; set; }
        public string TargetConversionDate { get; set; }
        public string LeadThreadStageID { get; set; }
        public string icon { get; set; }
    }

    public class Add_ShowProductsubscriptionsApplicantID
    {
        public Add_ShowProductsubscriptionsApplicantID()
        {
            _Productsubscriptions = new List<Productsubscriptions>();
            _Productsubscriptionsdetail = new List<Productsubscriptions>();
        }
        public List<Productsubscriptions> _Productsubscriptions { get; set; }
        public List<Productsubscriptions> _Productsubscriptionsdetail { get; set; }
    }

    public class Productsubscriptions
    {
        public string Billdate { get; set; }
        public string BillAmount { get; set; }
        public string TotalAmount { get; set; }
        public string SettledAmount { get; set; }
        public string BillNumber { get; set; }
        public string currency { get; set; }
        public string ProductDescription { get; set; }
        public string QuantityPeriods { get; set; }
        public string LineAmount { get; set; }
        public string Periods { get; set; }
        public string Quantity { get; set; }
        public string NetAmount { get; set; }
        public string Discount { get; set; }
        public string SubscriptionId { get; set; }
        public string GSTComponentType { get; set; }
        public string TaxAmount { get; set; }
        public string Final_Amount { get; set; }
        public string ProductAmount { get; set; }
        public string InstrumentDrawnon { get; set; }
        public string InstrumentNumber { get; set; }
        public string PaymentInstrument_Type { get; set; }
        public string Instrumentdate { get; set; }
        public string Amount { get; set; }

    }
    public class ShowDateformat
    {
        public string fromdate { get; set; }
        public string todate { get; set; }
        public string formatfromdate { get; set; }
        public string formatenddate { get; set; }
    }

    public class Add_City_name
    {
        public Add_City_name()
        {

            _City_name = new List<City_name>();
            _Campaign_name = new List<Campaign_type>();
        }
        public List<City_name> _City_name { get; set; }
        public List<Campaign_type> _Campaign_name { get; set; }
    }

    public class City_name
    {
        public string district_id { get; set; }
        public string district_name { get; set; }
  
    }
    public class Campaign_type
    {
        public string Campaign_id { get; set; }
        public string Campaign_name { get; set; }

    }

    public class Add_Re_CommissionBilling
    {
        public Add_Re_CommissionBilling()
        {
            _Re_CommissionBilling = new List<Re_CommissionBilling>();
            _Re_CommissionBillingRangedate = new List<Re_CommissionBilling>();
        }
        public List<Re_CommissionBilling> _Re_CommissionBilling { get; set; }
        public List<Re_CommissionBilling> _Re_CommissionBillingRangedate { get; set; }
    }

    public class Re_CommissionBilling
    {
        public string Agency_ID { get; set; }
        public string BookingID { get; set; }
        public string BillDateTime { get; set; }
        public string BillNumber { get; set; }
        public string Currency { get; set; }
        public string BillAmount { get; set; }
        public string TotalAmount { get; set; }
        public string Project_name { get; set; }
        public string flatnumber { get; set; }
        public string AssessableValue { get; set; }
        public string Paymentamount { get; set; }
        public string Commissiontype { get; set; }
        public string Rangedate { get; set; }
    }
    public class Add_Show_crm_projectFeed
    {
        public Add_Show_crm_projectFeed()
        {
            _Class_Show_crm_projectFeed = new List<Class_Show_crm_projectFeed>();
            _Class_Show_agencypayments = new List<Class_Show_agencypayments>();
        }
        public List<Class_Show_crm_projectFeed> _Class_Show_crm_projectFeed { get; set; }
        public List<Class_Show_agencypayments> _Class_Show_agencypayments { get; set; }
    }

    public class Class_Show_crm_projectFeed
    {
        public string Logo { get; set; }
        public string name { get; set; }
        public string LeadTagValue { get; set; }
        public string total { get; set; }
        public string message { get; set; }
        public string SentDateTime { get; set; }
        public string Time { get; set; }
        public string associate { get; set; }
        public string Feedtype { get; set; }
        public string SystemFeedEventType_ID { get; set; }
        public string ContactID { get; set; }
        public string LeadThreadID { get; set; }
        public string mobile { get; set; }
        public string AssociateID { get; set; }
        public int SystemFeed_ID { get; set; }
        public int countdata { get; set; }
    }

    public class Class_Show_crm_Campaign
    {
        public string LIstName { get; set; }
        public string Campaign { get; set; }
        public string Purpose { get; set; }
        public string Status { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }
        public string total { get; set; }
        public string sourcetext { get; set; }
        public string tagtype { get; set; }
        public string TagValue { get; set; }
        public string ListCampaignID { get; set; }
        public string ActivitySubType { get; set; }
        public string ConnectedCalls { get; set; }
    }
    public class Class_Show_crm_CampaignList
    {
        public Class_Show_crm_CampaignList()
        {
            List = new List<Class_Show_crm_Campaign>(); 
        }

        public List<Class_Show_crm_Campaign> List { get; set; }
    }

    public class Class_Show_agencypayments
    {
        public string PaymentId { get; set; }
        public string Developerid { get; set; }
        public string Agencyid { get; set; }
        public string Billid { get; set; }
        public string Currency { get; set; }
        public string Paymentamount { get; set; }
        public string Tds { get; set; }
        public string netamount { get; set; }
        public string Paymentdate { get; set; }
        public string Paymentinstrumentid { get; set; }
        public string Paymentinstrumentnumber { get; set; }
        public string PaymentinstrumentBank { get; set; }       
    }

    public class Add_Showcrm_ActivitySubTypeReminders
    {
        public Add_Showcrm_ActivitySubTypeReminders()
        {
            _Class_Showcrm_ActivitySubTypeReminders = new List<Class_Showcrm_ActivitySubTypeReminders>();          
        }
        public List<Class_Showcrm_ActivitySubTypeReminders> _Class_Showcrm_ActivitySubTypeReminders { get; set; }  
    }
    public class Class_Showcrm_ActivitySubTypeReminders
    {
        public string AutoID { get; set; }
        public string ActivityTypeID { get; set; }
        public string ActivitySubTypeID { get; set; }
        public string MinutesBefore { get; set; }
        public string ReminderType { get; set; }
    }
    public class Show_associatePage
    {
        public Show_associatePage()
        {
            _show_associatePage_details = new List<show_associatePage_details>();
        }

        public List<show_associatePage_details> _show_associatePage_details { get; set; }

    }
    public class show_associatePage_details
    {
        public string ID { get; set; }
        public string Associate_feedcount { get; set; }
        public string Associate_name { get; set; }
        public string Applicant_name { get; set; }
        public string AssociateID { get; set; }
        public string ApplicantID { get; set; }
        public string date { get; set; }
        public string time { get; set; }
        public string ActivitythreadID { get; set; }
        public string unreadcount { get; set; }

    }
    public class Calllog_count
    {
        public Calllog_count()
        {
            _get_Calllog_count = new List<Calllog_count>();
        }
        public List<Calllog_count> _get_Calllog_count { get; set; }
        public string Caller_Name { get; set; }
        public string Total_Call { get; set; }
        public string Pending_Call { get; set; }
        public string Completed_Call { get; set; }
        public string Telecallerid { get; set; }
    }
    public class CampainExcelData
    {
        public CampainExcelData()
        {
            List = new List<CampainExcelData>();
            _CampaignComments = new List<CampaignComments>();
            _CampaignActions = new List<CampaignActions>();
        }
        public List<CampaignActions> _CampaignActions { get; set; }
        public List<CampaignComments> _CampaignComments { get; set; }
        public List<CampainExcelData> List { get; set; }
        public string LIstName { get; set; }
        public string Campaign { get; set; }
        public string Caller_Name { get; set; }
        public string Purpose { get; set; }
        public string Status { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }
        public string total { get; set; }
        public string Name { get; set; }
        public string emailid { get; set; }
        public string Information { get; set; }
        public string telephone { get; set; }
        public string title { get; set; }
        public string RecNo { get; set; }
        public string CallLogID { get; set; }
        public string Projectid { get; set; }
        public string Projectname { get; set; }
        public string ContactID { get; set; }
        public string nextdatetime { get; set; }
        public string Lastdatetime { get; set; }
        public string Lastaction { get; set; }
        public string ActionID { get; set; }
        public string Outcome { get; set; }
        public string ActionOn { get; set; }
        public string Action { get; set; }

    }
    public class CampaignComments
    {
        public string Comments { get; set; }
    }

    public class CampaignActions
    {
        public string WebsiteID { get; set; }
        public string CallLogID { get; set; }
        public string CallDateTime { get; set; }
        public string ActionID { get; set; }
    }

    public class ListAction
    {
        public ListAction()
        {
            _Class_Spinner_Crm_Action = new List<ListAction>();
        }
        public List<ListAction> _Class_Spinner_Crm_Action { get; set; }
        public string ListAction_ID { get; set; }
        public string Action { get; set; }
        public string DefaultNextSchedule { get; set; }
        public string NextCall { get; set; }

    }
}