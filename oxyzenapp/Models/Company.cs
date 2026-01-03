using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using OxyzenHomes.Models;
using oxyzenapp.Framework;

namespace oxyzenapp.Models
{
    public class Company
    {
        public Company()
        {
            CompanyProfile = new List<CompanyProfile>();
            CompanyAddressType = new List<BindCompanyAddressType>();
            Country = new List<Country>();
            BindCompanyDesignation = new List<BindCompanyDesignation>();
            Roles = new List<Roles>();
            BankAccountType = new List<BankAccountType>();
            CompanyID = new List<CompanyID>();
            CardCurrency = new List<CardCurrency>();
            CompanyEntityType = new List<CompanyEntityType>();
            TaxStatus = new List<TaxStatus>();
            _ContactHealthParametersList = new List<ContactHealthParametersList>();
        }
        public List<CompanyProfile> CompanyProfile { get; set; }
        public List<ContactHealthParametersList> _ContactHealthParametersList { get; set; }
        public List<BindCompanyAddressType> CompanyAddressType { get; set; }
        public List<Country> Country { get; set; }
        public List<loginInfo> loginInfo { get; set; }
        public List<BindCompanyDesignation> BindCompanyDesignation { get; set; }
        public List<Roles> Roles { get; set; }
        public List<BankAccountType> BankAccountType { get; set; }
        public List<CompanyID> CompanyID { get; set; }
        public List<CardCurrency> CardCurrency { get; set; }
        public List<CompanyProfile> _CompanyProfile { get; set; }
        //------
        //public string ContactCardsID { get; set; }
        public List<CompanyProfile> CardDefault { get; set; }
        public List<CompanyProfile> WalletDefault { get; set; }
        public List<CompanyProfile> UpiDefault { get; set; }
        public List<CompanyProfile> BanksDefault { get; set; }
        public List<CompanyProfile> _contactNonBanking { get; set; }

        public List<CompanyProfile> _contactBank { get; set; }
        public List<CompanyProfile> _ContactUpi { get; set; }
        public List<CompanyProfile> _ContactWallet { get; set; }
        public List<CompanyProfile> _ContactCard { get; set; }
        public List<CompanyEntityType> CompanyEntityType { get; set; }
        public List<TaxStatus> TaxStatus { get; set; }

        public string FromType { get; set; }
        public string Loginapplicant_id { get; set; }
        public string name { get; set; }
        public string Company_ID { get; set; }
        public string Company_Typeid { get; set; }
        public string TaxStatusID { get; set; }
        public string Established_Since { get; set; }
        public string Website_Url { get; set; }
        public string Active { get; set; }
        public string CompanyLogo { get; set; }
        public string CompanyBanner { get; set; }
        public string Profile { get; set; }
        public string created_date { get; set; }
        public string Applicant_ID { get; set; }
        public string BusinessCategoryID { get; set; }
        public string BusinessSubCategoryID { get; set; }
        public string districts { get; set; }
        public string Localitys { get; set; }
        public string PageLogo { get; set; }
        public string PageBanner { get; set; }
        public string PageFeedChannelID { get; set; }
        public string PageTitle { get; set; }
        public string Edit_Locked { get; set; }
        public string CanEdit { get; set; }
        public string FeedChannelPageType { get; set; }
        public string FeedChannelPageTypeID { get; set; }
        public string FeedChannelPageCategory { get; set; }
        public string FeedChannelPageCategoryID { get; set; }
        public string BrandName { get; set; }
        public string ProjectsFinished { get; set; }
        public string ProjectsOngoing { get; set; }
        public string locality_id { get; set; }
        public string CityID { get; set; }
        public string Locality { get; set; }
        public string City { get; set; }

    }
    public class CompanyOnFeedChannel
    {
        public List<CompanyOnFeedChannel> _CompanyOnFeedChannel { get; set; }
        public string Company_ID { get; set; }
        public string PageID { get; set; }

    }
    public class BindCompanyAddressType
    {
        public string Company_Address_TypeID { get; set; }
        public string Company_Address_Type { get; set; }

    }
    public class BindCompanyDesignation
    {
        public string CompanyDesignationid { get; set; }
        public string Designatios { get; set; }

    }
    public class Country
    {
        public string country_id { get; set; }
        public string name { get; set; }

    }
    public class State_Address
    {
        public string State_Id { get; set; }
        public string State_Name { get; set; }

    }
    public class District_Address
    {
        public string district_id { get; set; }
        public string district_name { get; set; }

    }
    public class Region_Address
    {
        public string region_id { get; set; }
        public string region_name { get; set; }

    }
    public class Locality_Address
    {
        public string locality_id { get; set; }
        public string locality_name { get; set; }

    }
    public class Landmark_Address
    {
        public string Id { get; set; }
        public string Landmark_Name { get; set; }

    }
    public class CompanyProfile
    {
        public CompanyProfile()
        {
            CompanyAddress = new List<CompanyAddress>();
            CompanyRegistration = new List<Companyregistration>();
            CompanyDesignations = new List<CompanyDesignations>();
            CompanyExecutives = new List<CompanyExecutives>();
            CompanyBankAccounts = new List<CompanyBankAccounts>();
            CompanyNonBankingAccounts = new List<CompanyNonBankingAccounts>();
            CompanyCreditCard = new List<CompanyCreditCard>();
            CompanyEntityType = new List<CompanyEntityType>();
            TaxStatus = new List<TaxStatus>();
            CardCurrency = new List<CardCurrency>();
            BankAccountType = new List<BankAccountType>();
            CompanyAddressType = new List<BindCompanyAddressType>();

        }
        public List<BindCompanyAddressType> CompanyAddressType { get; set; }
        public List<BankAccountType> BankAccountType { get; set; }
        public List<CardCurrency> CardCurrency { get; set; }
        public List<CompanyProfile> CardDefault { get; set; }

        public List<Edit_UserProfile> _ContactCard { get; set; }
        public List<Edit_UserProfile> _ContactWallet { get; set; }
        public List<Edit_UserProfile> _ContactUpi { get; set; }
        public List<Edit_UserProfile> _contactBank { get; set; }
        public string FromType { get; set; }
        public string Loginapplicant_id { get; set; }
        public string FeedChannelPageType { get; set; }
        public string FeedChannelPageTypeID { get; set; }
        public string FeedChannelPageCategory { get; set; }
        public string FeedChannelPageCategoryID { get; set; }
        public string BrandName { get; set; }
        public string ProjectsFinished { get; set; }
        public string ProjectsOngoing { get; set; }
        public string CityID { get; set; }
        public string City { get; set; }
        public string locality_id { get; set; }
        public string Locality { get; set; }
        public string PageLogo { get; set; }
        public string PageID { get; set; }
        public string PageBanner { get; set; }
        public string PageFeedChannelID { get; set; }
        public string PageTitle { get; set; }
        public string Extra { get; set; }
        public string Company_ID { get; set; }
        public string name { get; set; }
        public string Edit_Locked { get; set; }
        public string CanEdit { get; set; }
        public string created_date { get; set; }
        public string Company_Typeid { get; set; }
        public string TaxStatusID { get; set; }
        public string website_Id { get; set; }
        public string Established_Since { get; set; }
        public string Website_Url { get; set; }
        public string Profile { get; set; }
        public string Active { get; set; }
        public string Subscription_Number { get; set; }
        public string Applicant_ID { get; set; }
        public string CompanyLogo { get; set; }
        //------------------------17 jan 2020----------------
        public string CompanyBanner { get; set; }
        public string CardNetworkLogo { get; set; }
        public string ContactID { get; set; }

        
        public string CompanyID { get; set; }
        
        public string ContactCardsID { get; set; }
        public string CardNumber { get; set; }
        public string NameonCard { get; set; }
        public string CardNetworkcardTypeID { get; set; }
        public string ExpireMonth { get; set; }
        public string ExpireYear { get; set; }
        public string WalletID { get; set; }
        public string WalletNetworkID { get; set; }
        public string WalletAccountNumer { get; set; }
        public string LinkedMobileNo { get; set; }
        public string OpenedSince { get; set; }
        public string Status { get; set; }
        public string Primary { get; set; }
        public string Wallet_Network_Description { get; set; }
        public string ImagePath { get; set; }
        public string UPIID { get; set; }
        public string UPIVirtualAddress { get; set; }
        public string UPIRefNo { get; set; }
        public string ContactBankID { get; set; }
        public string Ifsc_code { get; set; }
        public string Bank_id { get; set; }
        public string Branch { get; set; }
        public string account_type { get; set; }
        public string Account_No { get; set; }
        public string PrimaryAccount { get; set; }
        public string BankAccountTypeDescription { get; set; }
        public string BankSmallDisplayLogo { get; set; }
        public string BrnachADDRESS { get; set; }
        public string BrnachCITY { get; set; }
        public string BrnachDISTRICT { get; set; }
        public string AccountNumber { get; set; }
        public string BankAccountTypeId { get; set; }
        public string AccountDescription { get; set; }
        public string AddressID { get; set; }
        public string NonBankCompanyID { get; set; }
        public string districts { get; set; }
        public string Localitys { get; set; }
        //----------------------------------------
        public string BusinessCategoryID { get; set; }
        public string BusinessSubCategoryID { get; set; }
        public List<CompanyAddress> CompanyAddress { get; set; }
        public List<Companyregistration> CompanyRegistration { get; set; }
        public List<CompanyDesignations> CompanyDesignations { get; set; }
        public List<CompanyExecutives> CompanyExecutives { get; set; }
        public List<CompanyBankAccounts> CompanyBankAccounts { get; set; }
        public List<CompanyNonBankingAccounts> CompanyNonBankingAccounts { get; set; }
        public List<CompanyCreditCard> CompanyCreditCard { get; set; }
        public List<CompanyEntityType> CompanyEntityType { get; set; }
        public List<TaxStatus> TaxStatus { get; set; }
    
        
    }
    public class CompanyEntityType
    {
        public int Company_typeid { get; set; }
        public string type_desc { get; set; }

    }
    public class TaxStatus
    {
        public int TaxStatusID { get; set; }
        public string TaxStatusDescription { get; set; }

    }
    public class CompanyAddress
    {
        public string Company_ID { get; set; }
        public string Company { get; set; }
        public string CompanyAddressID { get; set; }
        public string Company_Address_typeID { get; set; }
        public string Company_Address_TYpe { get; set; }
        public string address1 { get; set; }
        public string address2 { get; set; }
        public string address { get; set; }
        public string CountryID { get; set; }
        public string Country { get; set; }
        public string StateID { get; set; }
        public string State { get; set; }
        public string district { get; set; }
        public string CityID { get; set; }
        public string City { get; set; }
        public string RegionID { get; set; }
        public string Region { get; set; }
        public string LocalityID { get; set; }
        public string Locality { get; set; }
        //public string Landmark_Name { get; set; }
        public string Landmark { get; set; }
        public string PinCode { get; set; }
        public string Longitude { get; set; }
        public string Lattitude { get; set; }
        public string country_id { get; set; }
        public string state_id { get; set; }
        public string district_id { get; set; }
        public string region_id { get; set; }
        public string locality_id { get; set; }

    }
    public class Companyregistration
    {
        public string AutoId { get; set; }
        public string RECID { get; set; }
        public string Company_ID { get; set; }
        public string RegistrationType { get; set; }
        public string RegistrationNumber { get; set; }
        public string RegistrationSince { get; set; }
        public string Validupto { get; set; }
        public string RegistrationTypeID { get; set; }
        public string Company_Address_typeID { get; set; }
        public string CompanyAddressID { get; set; }
        public string Area { get; set; }
        public string country_id { get; set; }
        public string state_id { get; set; }
        public string city_id { get; set; }
        public string region_id { get; set; }
        public string locality_id { get; set; }
        public string RegistrationCopy { get; set; }
        public string country { get; set; }
        public string State { get; set; }
        public string district { get; set; }
        public string region { get; set; }
        public string Locality { get; set; }
        //public string Landmark_Name { get; set; }
        public string Landmark { get; set; }
        public string address { get; set; }
        public string longitude { get; set; }
        public string lattitude { get; set; }

        public string CompanyFeedChannelID { get; set; }
        

    }
    public class CompanyRoles
    {

        public string RoleID { get; set; }
        public string WebsiteID { get; set; }
        public string CompanyID { get; set; }
        public string RoleDescription { get; set; }
        public string CompanyFeedChannelID { get; set; }

    }
    public class CompanyDesignations
    {

        public string Company_ID { get; set; }
        public string CompanyDesignation { get; set; }
        public string ReportingTo_DesignationID { get; set; }
        public string CompanyDesignationID { get; set; }
        public string Job_Description { get; set; }
        public string Detailed_Profile { get; set; }
        public string AutoId { get; set; }
        public string Designations { get; set; }
        public string CompanyID { get; set; }
        public string JobDescription { get; set; }
        public string DetailedProfile { get; set; }
    }
    public class CompanyExecutives
    {
        public string Active { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string fWeeklyOffDay1 { get; set; }
        public string fWeeklyOffDay2 { get; set; }
        public string HRLevelID { get; set; }
        public string NonPayroll { get; set; }
        public string AutoId { get; set; }
        public string Company { get; set; }
        public string Company_ID { get; set; }
        public string CompanyDesignation { get; set; }
        public string Role { get; set; }
        public string COmpanyAddress { get; set; }
        public string Contact { get; set; }
        public string From_Date { get; set; }
        public string To_Date { get; set; }
        public string Status { get; set; }
        public string WeeklyoffDay { get; set; }
        public string FromHours { get; set; }
        public string ToHours { get; set; }
        public string CountryID { get; set; }
        public string StateID { get; set; }
        public string CityID { get; set; }
        public string RegionID { get; set; }
        public string LocalityID { get; set; }
        public string FeedChannelLogo { get; set; }
        public string FeedChannelTitle { get; set; }
        public string FeedChannelID { get; set; }
        public string CompanyAddressID { get; set; }
        public string CompanyDesignationid { get; set; }
        public string RoleID { get; set; }
        public string City { get; set; }
        public string Locality { get; set; }
        public string FeedChannelParticipantGroupID { get; set; }
        public string fFrom_Date { get; set; }
        public string fTo_Date { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string EmployeeID { get; set; }
        public string ReportingToEmployeeID { get; set; }
        public string RptoFeedChannelID { get; set; }
        public string rptoempname { get; set; }
        public string rptoemppic { get; set; }
        public string canedit { get; set; }
    }
    public class CompanyBankAccounts
    {
        public string ID { get; set; }
        public string Company_id { get; set; }
        public string Bank_id { get; set; }
        public string BANK { get; set; }
        public string BRANCH { get; set; }
        public string Bankroutecode { get; set; }
        public string Bankswiftcode { get; set; }
        public string Bankbranchcode { get; set; }
        public string BankAccounttypeID { get; set; }
        public string BankAccountTypeDescription { get; set; }
        public string BankAccountnumber { get; set; }
        public string status { get; set; }
        public string AccountName { get; set; }
        public string OpenedSince { get; set; }
        public string Operation { get; set; }
        public string MinCount { get; set; }
        public string PrimaryAccount { get; set; }
    }
    public class CompanyNonBankingAccounts
    {
        public string NonBankAccountID { get; set; }
        public string CompanyID { get; set; }
        public string NonBankCompanyID { get; set; }
        public string AddressID { get; set; }
        public string AccountNumber { get; set; }
        public string BankAccountType { get; set; }
        public string BankAccountTypeId { get; set; }
        public string AccountDescription { get; set; }
        public string OpenedSince { get; set; }
        public string Operation { get; set; }
        public string MinCount { get; set; }
        public string Status { get; set; }
        public string primary { get; set; }

    }
    public class CompanyCreditCard
    {
        public string CompanyCardsID { get; set; }
        public string CompanyID { get; set; }
        public string ContactID { get; set; }
        public string CardNumber { get; set; }
        public string NameOnCard { get; set; }
        public string ExpireMonth { get; set; }
        public string ExpireYear { get; set; }
        public string CVV { get; set; }
        public string CardType { get; set; }
        public string CardIssuer { get; set; }
        public string LinkedBankAccount { get; set; }
        public string Currency { get; set; }
        public string AutoLimitAmount { get; set; }
        public string Daylimit { get; set; }
        public string Monthlimit { get; set; }
        public string OpenedSince { get; set; }
        public string CardPurpose { get; set; }
        public string Addedon { get; set; }
        public string LastDrawnon { get; set; }
        public string Status { get; set; }
        public string Primary { get; set; }
    }

    public class CompanyAddressBInd
    {
        public string CompanyAddressId { get; set; }
        public string Address { get; set; }
    }
    public class Roles
    {
        public string RoleID { get; set; }
        public string RoleName { get; set; }
    }
    public class BankAccountType
    {
        public string BankAccountTypeID { get; set; }
        public string BankAccountTypeDescription { get; set; }
    }
    public class IFSCCode
    {
        public string IFSC { get; set; }
    }
    public class CompanyID
    {
        public string Company_ID { get; set; }
        public string Company_Name { get; set; }

    }
    public class CardCurrency
    {
        public string CurrencyID { get; set; }
        public string CurrencyName { get; set; }

    }
    public class LinkedBankAccount
    {
        public string Bank { get; set; }
        public string id { get; set; }

    }
    public class BankAccountOperations
    {
        public string CompanyBankAccountOperations { get; set; }
        public string CompanyID { get; set; }
        public string BankID { get; set; }
        public string ContactID { get; set; }
        public string CompanyRoleID { get; set; }
        public string Compulsory { get; set; }
    }
    public class ContactRoleName
    {
        public string RoleName { get; set; }
        public string RoleID { get; set; }

    }

    //public class Edit_UserProfile
    //{


    //    public List<Edit_UserProfile> Refered_By_ContactId { get; set; }
    //    public List<Edit_UserProfile> _EditUserProfile { get; set; }
    //    public List<Edit_UserProfile> _EducationalDetails { get; set; }
    //    public List<Edit_UserProfile> _Applicant_Cards { get; set; }
    //    public List<Edit_UserProfile> _City_List { get; set; }
    //    public List<Edit_UserProfile> _ContactCard { get; set; }
    //    public List<Edit_UserProfile> _ContactWallet { get; set; }
    //    public List<Edit_UserProfile> _ContactUpi { get; set; }
    //    public List<Edit_UserProfile> _contactBank { get; set; }
    //    public List<Edit_UserProfile> _contactNonBanking { get; set; }
    //    public List<Edit_UserProfile> _GetApplicantWallitAccounts { get; set; }
    //    public List<Edit_UserProfile> _Applicant_Banks { get; set; }
    //    public List<Edit_UserProfile> _Applicant_Banks_Details { get; set; }
    //    public List<Edit_UserProfile> _CustomerWorkDetails { get; set; }
    //    public List<Edit_UserProfile> _SocialMedialLinks { get; set; }


    //    public List<Edit_UserProfile> CardDefault { get; set; }
    //    public List<Edit_UserProfile> WalletDefault { get; set; }
    //    public List<Edit_UserProfile> UpiDefault { get; set; }
    //    public List<Edit_UserProfile> BanksDefault { get; set; }
    //    public List<Edit_UserProfile> _GovermentDocument { get; set; }


    //    public List<Edit_UserProfile> _ConatactAdress { get; set; }
    //    public List<Edit_UserProfile> _GetFamilyMember { get; set; }

    //    public List<Edit_UserProfile> _GetCustomlist { get; set; }
    //    public List<Edit_UserProfile> _GetAllLangues { get; set; }

    //    public List<Edit_UserProfile> GetContactLangues { get; set; }
    //    public List<Edit_UserProfile> _GetFetureImages { get; set; }

    //    //--------------------------------------------


    //    public string WebsiteID { get; set; }
    //    public string latitude { get; set; }
    //    public string LocalityID { get; set; }
    //    public string Address { get; set; }
    //    public string Pincode { get; set; }

    //    //--------------------
    //    public string ImageID { get; set; }
    //    public string Languageid { get; set; }
    //    public string Description { get; set; }
    //    public string ID { get; set; }
    //    public string Contactid { get; set; }

    //    public string Speak { get; set; }
    //    public string Read { get; set; }

    //    public string write { get; set; }
    //    //-------------------------------------

    //    public string FeedContactID { get; set; }
    //    public string CustomListID { get; set; }
    //    public string FriendID { get; set; }

    //    public string CustomListName { get; set; }
    //    public string name { get; set; }
    //    //------------------------------------
    //    public string FamilyMemberName { get; set; }
    //    public string AutoID { get; set; }
    //    public string CardNetworkLogo { get; set; }

    //    public string Related_Applicant_ID { get; set; }
    //    public string Relationship { get; set; }
    //    public string UpdateUserProfile { get; set; }
    //    public string UpdateCoverImage { get; set; }
    //    public string AddBiodata { get; set; }
    //    public string full_name { get; set; }
    //    public string ContactID { get; set; }
    //    public string HeighSchoolName { get; set; }
    //    public string HeighSchoolPassYear { get; set; }
    //    public string Inter { get; set; }
    //    public string primarySchoolName { get; set; }
    //    public string primarySchoolPassYear { get; set; }
    //    public string Other { get; set; }
    //    public string InterPassOutyear { get; set; }
    //    public string district_id { get; set; }
    //    public string maritial_status { get; set; }
    //    public string NameofPerson { get; set; }
    //    public string Graduate { get; set; }
    //    public string GraduatedPassOutYear { get; set; }
    //    public string district_name { get; set; }
    //    //-----------------------

    //    public string PageID { get; set; }
    //    //  public string CityID { get; set; }
    //    public string Type { get; set; }
    //    //-----------------
    //    public string RelationshipID { get; set; }
    //    //  public string CityID { get; set; }
    //    public string RelationshipDescription { get; set; }
    //    //public string EducationInstituteID { get; set; }

    //    public string CityId { get; set; }
    //    public string College { get; set; }
    //    public string Work { get; set; }
    //    public string CurrentCity { get; set; }
    //    public string HometownCity { get; set; }
    //    public string RelationshipstatusID { get; set; }
    //    public string RelationshipStatus { get; set; }
    //    public string ContactAddressTypeID { get; set; }
    //    public string ContactAddressType { get; set; }
    //    public string CityID { get; set; }
    //    public string StreetName { get; set; }
    //    public string addresstype { get; set; }
    //    public string Country { get; set; }
    //    public string AddressNickName { get; set; }
    //    public string RWA_CHS_ID { get; set; }
    //    public string AddressLine1 { get; set; }
    //    public string AddressLine2 { get; set; }
    //    public string PinCode { get; set; }
    //    public string Locality { get; set; }
    //    public string City { get; set; }
    //    public string Landmark1 { get; set; }
    //    public string Landmark2 { get; set; }
    //    public string country_id { get; set; }
    //    public string state_id { get; set; }
    //    public string Government_ID_Description { get; set; }
    //    public string Government_ID { get; set; }
    //    public string CustomerCardNumber { get; set; }
    //    public string locality_id { get; set; }
    //    public string locality_name { get; set; }
    //    public string city_id { get; set; }
    //    public string region_id { get; set; }
    //    public string ContactCardsID { get; set; }
    //    public string CardNumber { get; set; }
    //    public string NameonCard { get; set; }
    //    public string CardNetworkcardTypeID { get; set; }
    //    public string ExpireMonth { get; set; }
    //    public string ExpireYear { get; set; }
    //    public string WalletID { get; set; }
    //    public string WalletNetworkID { get; set; }
    //    public string WalletAccountNumer { get; set; }
    //    public string LinkedMobileNo { get; set; }
    //    public string OpenedSince { get; set; }
    //    public string Status { get; set; }
    //    public string Primary { get; set; }
    //    public string Wallet_Network_Description { get; set; }
    //    public string ImagePath { get; set; }
    //    public string UPIID { get; set; }
    //    public string UPIVirtualAddress { get; set; }
    //    public string UPIRefNo { get; set; }
    //    public string ContactBankID { get; set; }
    //    public string Applicant_ID { get; set; }
    //    public string Ifsc_code { get; set; }
    //    public string Bank_id { get; set; }
    //    public string Branch { get; set; }
    //    public string account_type { get; set; }
    //    public string Account_No { get; set; }
    //    public string PrimaryAccount { get; set; }
    //    public string BankAccountTypeDescription { get; set; }
    //    public string BankSmallDisplayLogo { get; set; }
    //    public string BrnachADDRESS { get; set; }
    //    public string BrnachCITY { get; set; }
    //    public string BrnachDISTRICT { get; set; }
    //    public string AccountNumber { get; set; }
    //    public string BankAccountTypeId { get; set; }
    //    public string AccountDescription { get; set; }
    //    public string AddressID { get; set; }
    //    public string NonBankCompanyID { get; set; }
    //    public int EducationID { get; set; }
    //    public string Customername { get; set; }
    //    public string ContactAddressId { get; set; }
    //    public string ContactaddressRecordID { get; set; }
    //    public string ContactId { get; set; }
    //    public string WalletAccountNo { get; set; }
    //    //-------------------------------------
    //    // public string EducationQualificationID { get; set; }

    //    public string rowid { get; set; }
    //    public string BrnachSTATE { get; set; }
    //    public string id { get; set; }
    //    public string BankID { get; set; }
    //    public string IFSC { get; set; }
    //    public string BANK { get; set; }
    //    public string BRANCH { get; set; }
    //    public string BankLogo { get; set; }
    //    public string BankLongName { get; set; }
    //    public string BankShortName { get; set; }
    //    //--------------------------------------

    //    public string Contact_ID { get; set; }
    //    public string ID_Issue_Date { get; set; }
    //    public string ID_Validity_Date { get; set; }
    //    public string ID_Number { get; set; }
    //    public string Record_ID { get; set; }
    //    public string created_date { get; set; }
    //    public string DcoumentImageID { get; set; }
    //    public string DcoumentRecord_ID { get; set; }
    //    public string doc_image { get; set; }
    //    public string description { get; set; }
    //    //-------------6 jan 2020-----------------------
    //    public string ParticipantsContactID { get; set; }

    //    public string FeedVisibilityID { get; set; }
    //    public string FeedVisibility { get; set; }
    //    public string FeedVisibilityIcon { get; set; }
    //    public string Email { get; set; }
    //    public string Name { get; set; }

    //    public string Names { get; set; }

    //    public string Gender { get; set; }
    //    public string salutation { get; set; }
    //    public string mobile_no { get; set; }
    //    public string Company_ID { get; set; }
    //    public string CompanyName { get; set; }
    //    public string CurrentDesignation { get; set; }
    //    public string EducationQualificationID { get; set; }
    //    public string EducationQualification { get; set; }
    //    public string EducationDisciplineID { get; set; }
    //    public string EducationDiscipline { get; set; }
    //    public string EducationInstituteID { get; set; }
    //    public string EducationInstitute { get; set; }

    //    public string OtherDiscipline_describe { get; set; }
    //    public string CompletionYearMonth { get; set; }
    //    public string VisibilityID { get; set; }
    //    //---------------------------------

    //    public string JoiningDateTime { get; set; }
    //    public string Followers { get; set; }

    //    public string AutoId { get; set; }
    //    public string RecordID { get; set; }
    //    public string CompanyID { get; set; }
    //    public string DateofJoining { get; set; }
    //    public string DateofLastIncrement { get; set; }
    //    public string WorkEmailID { get; set; }

    //    public string WorkMobilenumber { get; set; }
    //    public string DescribeWork { get; set; }
    //    public string city { get; set; }
    //    //--11 jan 2020---------
    //    public string RelationshipwithContactID { get; set; }
    //    public string AnniversaryDate { get; set; }
    //    public string ContactRelationshipStatusID { get; set; }
    //    //-------13 jan 2020---------------------
    //    public string SocialMediaId { get; set; }
    //    public string SocialMediaName { get; set; }
    //    public string Social_Media_Id { get; set; }
    //    //  public string CityID { get; set; }
    //    public string Contact_Social_Media_ID { get; set; }

    //    public string Contact_Social_Media_Name { get; set; }
    //    public string SocialMediaSystemID { get; set; }
    //    public string ContactName { get; set; }


    //}
    public class FamilyMemberShow
    {
        public string Relationship { get; set; }
        public string Related_Applicant_Name { get; set; }
        public string ContactID { get; set; }


    }
    public class Language
    {
        public string Languageid { get; set; }
        public string Languages { get; set; }
        public string ContactID { get; set; }


    }
    public class GetAllSociety
    {
        public string CHSRWAID { get; set; }
        public string SocietyRWADescription { get; set; }
        public string AddressLine2 { get; set; }
        public string AddressLine1 { get; set; }
        public string LandmarkID1 { get; set; }
        public string LandmarkID2 { get; set; }
        public string Pincode { get; set; }
        public string Locality { get; set; }
        public string City { get; set; }
        public string LocalityIDs { get; set; }
        public string CityIDs { get; set; }
    }
    public class States
    {
        public string Country_Id { get; set; }
        public string State_Name { get; set; }
        public string State_Id { get; set; }
    }

    public class GovnIDImage
    {
        public string Document { get; set; }
        public string doc_description { get; set; }
        public string FeedID { get; set; }
        public string ObjectID { get; set; }
        public string ImagePaths { get; set; }
    }

    public class GovnID
    {
        public GovnIDImage _GovnIDImage { get; set; }
        public string FeedChannelID { get; set; }
        public string DocumentTypeID { get; set; }
        public string Government_ID { get; set; }
        public string ID_Issue_Date { get; set; }
        public string ID_Validity_Date { get; set; }
        public string ID_Number { get; set; }
        public string Status { get; set; }
        public string created_date { get; set; }
        public string DocumentType_Name { get; set; }
        public string fIssue_Date { get; set; }
        public string fValidity_Date { get; set; }
        public string FeedID { get; set; }
        public List<GovnIDImageList> _GovnIDImageList { get; set; }

    }

    public class GovnIDImageList
    {

        public string FeedID { get; set; }
        public string ObjectID { get; set; }
        public string ImagePaths { get; set; }
    }

        public class ContactHealthParametersList
    {
        
        public string ContactFeedChannelID { get; set; }
        public string HealthParameterID { get; set; }
        public string HealthParameterValue { get; set; }
        public string UpdatedOn { get; set; }
        public string UpdatedOnDate { get; set; }
        public string UpdatedOnTime { get; set; }
        public string HealthParameterName { get; set; }
        public string HealthParameterDescription { get; set; }
        public string UnitDescription { get; set; }

        public string HealthParameterCategoryID { get; set; }
        public string NormalRange { get; set; }
        public string HealthParameterCategory { get; set; }
        public string FeedVisibilityID { get; set; }
        public string FeedVisibility { get; set; }
    }
    public class Edit_UserProfile
    {
        public List<Edit_UserProfile> Refered_By_ContactId { get; set; }
        public List<Edit_UserProfile> _EditUserProfile { get; set; }
        public List<Edit_UserProfile> _EducationalDetails { get; set; }
        public List<Edit_UserProfile> _Applicant_Cards { get; set; }
        public List<Edit_UserProfile> _City_List { get; set; }
        public List<Edit_UserProfile> _ContactCard { get; set; }
        public List<Edit_UserProfile> _ContactWallet { get; set; }
        public List<Edit_UserProfile> _ContactUpi { get; set; }
        public List<Edit_UserProfile> _contactBank { get; set; }
        public List<Edit_UserProfile> _contactNonBanking { get; set; }
        public List<Edit_UserProfile> _GetApplicantWallitAccounts { get; set; }
        public List<Edit_UserProfile> _Applicant_Banks { get; set; }
        public List<Edit_UserProfile> _Applicant_Banks_Details { get; set; }
        public List<Edit_UserProfile> _CustomerWorkDetails { get; set; }
        public List<Edit_UserProfile> _SocialMedialLinks { get; set; }
        public List<Edit_UserProfile> CustomerLanguagelist { get; set; }
        public List<Edit_UserProfile> CardDefault { get; set; }
        public List<Edit_UserProfile> WalletDefault { get; set; }
        public List<Edit_UserProfile> UpiDefault { get; set; }
        public List<Edit_UserProfile> BanksDefault { get; set; }
        public List<Edit_UserProfile> _GovermentDocument { get; set; }
        public List<Edit_UserProfile> _ConatactAdress { get; set; }
        public List<Edit_UserProfile> _GetFamilyMember { get; set; }
        public List<Edit_UserProfile> _GetCustomlist { get; set; }
        public List<Edit_UserProfile> _GetAllLangues { get; set; }
        public List<Edit_UserProfile> GetContactLangues { get; set; }
        public List<Edit_UserProfile> _GetFetureImages { get; set; }
        public List<Edit_UserProfile> _Groups { get; set; }
        public List<Edit_UserProfile> _Followers { get; set; }
        public List<Edit_UserProfile> CustomerFamilyMember { get; set; }
        public List<Edit_UserProfile> _UserPages { get; set; }
        public List<Edit_UserProfile> Social_Media_Name { get; set; }
        public List<Edit_UserProfile> Hobbies { get; set; }
        public List<Hobbies> _Hobbies { get; set; }
        public List<Edit_UserProfile> _GetCustomlists { get; set; }
        public List<Hobbies> Customerhobbieslist { get; set; }
        public List<Language> _Language { get; set; }
        public List<Edit_UserProfile> _State { get; set; }
        
        public List<FamilyMemberShow> CustomerFamilyMemberShow { get; set; }

        public List<Feed_ObjectFilePath> _FeedObjectFilePath { get; set; }

        //--------------------------------------------
        public string RelationshipWithFeedChannelID { get; set; }
            public string FriendFeedChannelID { get; set; }

        public string LinkedMobileCountryCode { get; set; }
        public string LinkedMobileNumber { get; set; }
        public string TransactionLimit { get; set; }
        public string DayLimit { get; set; }
        public string OperatingInstructions { get; set; }
        public string AccountStatusID { get; set; }
        public string IssuingBankTitle { get; set; }
        public string UPIVABankFeedChannelID { get; set; }
        
        public int count { get; set; }
        public string FeedObjectTypeID { get; set; }
        public string FeedObjectFilePathFull { get; set; }
        public string ApplicantID { get; set; }
        public string DoBTime { get; set; }
        public string PlaceOfBirthLocalityID { get; set; }
        public string PlaceofBirthCityID { get; set; }
        public string googlePlaceID { get; set; }
        public string Longitude { get; set; }
        public string Latitude { get; set; }
        public string TimeZone { get; set; }
        public string CurrentlyWorkhere { get; set; }
        public string LeavingYearandMonth { get; set; }
        public string CompanyFeedChannelID { get; set; }
        public string CompanyFeedChannelTitle { get; set; }
        public string SalaryCurrency { get; set; }
        public string Salary { get; set; }
        public string SalaryPeriodTypeID { get; set; }
        public string AppointmentLetter { get; set; }
        public string ExperienceLetter { get; set; }
        public string RelievingLetter { get; set; }
        public string IncrementLetters { get; set; }
        public string SalarySlips { get; set; }
        public string FlatUnitNoBuildingName { get; set; }
        public string MarkSheet_Transcript { get; set; }
        public string Certificate { get; set; }
        public string Graduated { get; set; }
        public string EducationInstituteFeedChannelID { get; set; }
        public string profile_pic { get; set; }
        public string FeedID { get; set; }
        public string ObjectID { get; set; }
        public string firstlattername { get; set; }
        public string Country_Id { get; set; }
        public string State_Name { get; set; }
        public string State_Id { get; set; }
        public string Languages { get; set; }
        public string Language { get; set; }
        public string longitude { get; set; }
        public string AnthemTrackFeedID { get; set; }
        public string StatusText { get; set; }
        public string PinAnthemToProfile { get; set; }
        //--------------------
        public string StartYearMonth { get; set; }
        public string Contact_Social_Media_ID { get; set; }
        public string Social_Media_Id { get; set; }
        public string created_date { get; set; }
        public string Contact_Social_Media_Name { get; set; }
        //---------------
        public string FeedChannelID { get; set; }
        public string WebsiteID { get; set; }
        public string latitude { get; set; }
        public string LocalityID { get; set; }
        public string Address { get; set; }
        public string Pincode { get; set; }
        //--------------------
        public string ImageID { get; set; }
        public string Languageid { get; set; }
        public string Description { get; set; }
        public string ID { get; set; }
        public string Contactid { get; set; }
        public string Speak { get; set; }
        public string Read { get; set; }
        public string write { get; set; }
        //-------------------------------------

        public string FeedContactID { get; set; }
        public string CustomListID { get; set; }
        public string FriendID { get; set; }
        public string CustomListName { get; set; }
        public string name { get; set; }
        public string title { get; set; }
        
        //------------------------------------
        public string FamilyMemberName { get; set; }
        public string AutoID { get; set; }
        public string CardNetworkLogo { get; set; }
        public string Related_Applicant_ID { get; set; }
        public string Relationship { get; set; }
        public string UpdateUserProfile { get; set; }
        public string UpdateCoverImage { get; set; }
        public string AddBiodata { get; set; }
        public string full_name { get; set; }
        public string ContactID { get; set; }
        public string HeighSchoolName { get; set; }
        public string HeighSchoolPassYear { get; set; }
        public string Inter { get; set; }
        public string primarySchoolName { get; set; }
        public string primarySchoolPassYear { get; set; }
        public string Other { get; set; }
        public string InterPassOutyear { get; set; }
        public string district_id { get; set; }
        public string maritial_status { get; set; }
        public string NameofPerson { get; set; }
        public string Graduate { get; set; }
        public string GraduatedPassOutYear { get; set; }
        public string district_name { get; set; }
        //-----------------------
        public string PageID { get; set; }
        //  public string CityID { get; set; }
        public string Type { get; set; }
        //-----------------
        public string RelationshipID { get; set; }
        //  public string CityID { get; set; }
        public string RelationshipDescription { get; set; }
        //public string EducationInstituteID { get; set; }
        public string CityId { get; set; }
        public string College { get; set; }
        public string Work { get; set; }
        public string CurrentCity { get; set; }
        public string HometownCity { get; set; }
        public string RelationshipstatusID { get; set; }
        public string RelationshipStatus { get; set; }
        public string ContactAddressTypeID { get; set; }
        public string ContactAddressType { get; set; }
        public string CityID { get; set; }
        public string StreetName { get; set; }
        public string addresstype { get; set; }
        public string Country { get; set; }
        public string AddressNickName { get; set; }
        public string RWA_CHS_ID { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string PinCode { get; set; }
        public string Locality { get; set; }
        public string City { get; set; }
        public string Landmark1 { get; set; }
        public string Landmark2 { get; set; }
        public string country_id { get; set; }
        public string state_id { get; set; }
        public string Government_ID_Description { get; set; }
        public string Government_ID { get; set; }
        public string CustomerCardNumber { get; set; }
        public string locality_id { get; set; }
        public string locality_name { get; set; }
        public string city_id { get; set; }
        public string region_id { get; set; }
        public string ContactCardsID { get; set; }
        public string CardNumber { get; set; }
        public string NameonCard { get; set; }
        public string CardNetworkcardTypeID { get; set; }
        public string ExpireMonth { get; set; }
        public string ExpireYear { get; set; }
        public string WalletID { get; set; }
        public string WalletNetworkID { get; set; }
        public string WalletAccountNumer { get; set; }
        public string LinkedMobileNo { get; set; }
        public string OpenedSince { get; set; }
        public string Status { get; set; }
        public string Primary { get; set; }
        public string Wallet_Network_Description { get; set; }
        public string ImagePath { get; set; }
        public string UPIID { get; set; }
        public string UPIVirtualAddress { get; set; }
        public string UPIRefNo { get; set; }
        public string ContactBankID { get; set; }
        public string Applicant_ID { get; set; }
        public string Ifsc_code { get; set; }
        public string Bank_id { get; set; }
        public string BankFeedChannelID { get; set; }

        
        public string Branch { get; set; }
        public string account_type { get; set; }
        public string Account_No { get; set; }
        public string PrimaryAccount { get; set; }
        public string BankAccountTypeDescription { get; set; }
        public string BankSmallDisplayLogo { get; set; }
        public string BrnachADDRESS { get; set; }
        public string BrnachCITY { get; set; }
        public string BrnachDISTRICT { get; set; }
        public string AccountNumber { get; set; }
        public string BankAccountTypeId { get; set; }
        public string AccountDescription { get; set; }
        public string AddressID { get; set; }
        public string NonBankCompanyID { get; set; }
        public int EducationID { get; set; }
        public string Customername { get; set; }
        public string ContactAddressId { get; set; }
        public string ContactaddressRecordID { get; set; }
        public string ContactId { get; set; }
        public string WalletAccountNo { get; set; }
        //-------------------------------------
        // public string EducationQualificationID { get; set; }

        public string rowid { get; set; }
        public string BrnachSTATE { get; set; }
        public string id { get; set; }
        public string BankID { get; set; }
        public string IFSC { get; set; }
        public string BANK { get; set; }
        public string BRANCH { get; set; }
        public string BankLogo { get; set; }
        public string BankLongName { get; set; }
        public string BankShortName { get; set; }
        //--------------------------------------
        public string Contact_ID { get; set; }
        public string ID_Issue_Date { get; set; }
        public string ID_Validity_Date { get; set; }
        public string ID_Number { get; set; }
        public string Record_ID { get; set; }
        public string DcoumentImageID { get; set; }
        public string DcoumentRecord_ID { get; set; }
        public string doc_image { get; set; }
        public string description { get; set; }
        //-------------6 jan 2020-----------------------
        public string ParticipantsContactID { get; set; }
        public string FeedVisibilityID { get; set; }
        public string FeedVisibility { get; set; }
        public string FeedVisibilityIcon { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public string Names { get; set; }
        public string Gender { get; set; }

        public string GenderID { get; set; }

        public string salutation { get; set; }
        public string mobile_no { get; set; }
        public string Company_ID { get; set; }
        public string CompanyName { get; set; }
        public string CurrentDesignation { get; set; }
        public string EducationQualificationID { get; set; }
        public string EducationQualification { get; set; }
        public string EducationDisciplineID { get; set; }
        public string EducationDiscipline { get; set; }
        public string EducationInstituteID { get; set; }
        public string EducationInstitute { get; set; }
        public string OtherDiscipline_describe { get; set; }
        public string CompletionYearMonth { get; set; }
        public string VisibilityID { get; set; }
        //---------------------------------

        public string JoiningDateTime { get; set; }
        public string Followers { get; set; }
        public string AutoId { get; set; }
        public string RecordID { get; set; }
        public string CompanyID { get; set; }
        public string DateofJoining { get; set; }
        public string DateofLastIncrement { get; set; }
        public string WorkEmailID { get; set; }
        public string WorkMobilenumber { get; set; }
        public string DescribeWork { get; set; }
        public string JoinedVisibilityID { get; set; }
        public string FollowersVisibilityID { get; set; }

        public string city { get; set; }
        //--11 jan 2020---------
        public string RelationshipwithContactID { get; set; }
        public string AnniversaryDate { get; set; }
        public string ContactRelationshipStatusID { get; set; }
        //-------13 jan 2020---------------------
        public string SocialMediaId { get; set; }
        public string SocialMediaName { get; set; }
        //  public string CityID { get; set; }
        public string SocialMediaSystemID { get; set; }
        public string ContactName { get; set; }


        //-------------about info data ------------
        public string RelationshipVisibilityID { get; set; }
        public string mobile { get; set; }
        public string country_Name { get; set; }
        public string gender { get; set; }
        public string dob { get; set; }
        public string Religion { get; set; }
        public string CurrentCityImage { get; set; }
        public string HomeTownCityImage { get; set; }
        public string Related_Applicant_Name { get; set; }
        public string Group_FeedChannelTitle { get; set; }
        public string Group_Logo { get; set; }
        public string FeedChannelPageTypeID { get; set; }
        public string FeedChannelPageType { get; set; }
        public string Title { get; set; }
        public string Pic { get; set; }
        public string FeedChannel_ID { get; set; }
        public string FeedChannelTypeID { get; set; }
        public string FeedChannelParticiapntTypeID { get; set; }
        public string FeedChannelParticipantGroupID { get; set; }
        public string FeedChannelLogo { get; set; }
        public string FeedChannelBanner { get; set; }
        public string FeedChannelTitle { get; set; }
        public string FeedChannelStatusID { get; set; }
        public string CreationDate_Time { get; set; }
        public string FeedChannelPrivacyTypeID { get; set; }
        public string FeedChannelJoiningTypeID { get; set; }
        public string FeedChannelContactID { get; set; }
        public string FeedChannelLogoWebsiteID { get; set; }
        public string FeedChannelBannerWebsiteID { get; set; }
        public string FeedChannelRenderingMethodID { get; set; }
        public string ParentFeedChannelID { get; set; }
        public string LastInsertDateTIme { get; set; }
        public string FeedChannelWebsite { get; set; }
        public string FeedChannelStatusText { get; set; }
        public string FeedChannelStatusUpdatedOn { get; set; }
        public string FeedChannelStatusMedia { get; set; }
        public string Visible { get; set; }
        public string Followersname { get; set; }
        public string Followers_profile_pic { get; set; }
        public string email { get; set; }
        public string User_Language { get; set; }
        public string Profile_Pic { get; set; }
        public string Cover_Photo { get; set; }
        public string IsFriend { get; set; }
        public string FriendShipStatus { get; set; }
        public string HomeTown { get; set; }
        public string Full_name { get; set; }
        public string mobile_country_code { get; set; }
        public string CityName { get; set; }
        public string ModeCityName { get; set; }
        public string LocalityName { get; set; }
        public string ModeLocalityName { get; set; }
        public string WorkDetails { get; set; }
        public string Joining { get; set; }
        public string WorkMobileNumber { get; set; }
        public string HobbyIcon { get; set; }
        public string hobby { get; set; }
        
        //-----------------------------------


    }
  
        public class Musiclibrary
    {
        public string PlayListOpenListUrl { get; set; }
        public string PlayListApiUrl { get; set; }
        public string PlayListImage { get; set; }
        public string PlayListName { get; set; }


        public string PlayListID { get; set; }


        public string PlayOwnerName { get; set; }
        public string PlayListTrackUrl { get; set; }
        public string name { get; set; }

        public string TrackName { get; set; }
        public string TrackImage { get; set; }
        public string TrackUrl { get; set; }


        public List<Musiclibrary> _UserPlayList { get; set; }
        public List<CustomerTrackList> _UserTrackList { get; set; }
        public List<Musiclibrary> _PlayTrack { get; set; }

    }
    public class CustomerTrackList
    {

        public string TrackName { get; set; }
        public string TrackImage { get; set; }
        public string TrackUrl { get; set; }
        public string OpenUrl { get; set; }
        public string ArtistName { get; set; }
        public string ArtistId { get; set; }
        public string ArtistImage { get; set; }
        public string FullPageUrl { get; set; }

    }
    public class JobsForMe
    {
        public string ListingID { get; set; }
        public string ListingByFeedChannelID { get; set; }
        public string FeedID { get; set; }
        public string ListingCategoryID { get; set; }
        public string CreationUpdationDate { get; set; }
        public string ScheduleDate { get; set; }
        public string Expires { get; set; }
        public string ExpiryDate { get; set; }
        public string Active { get; set; }
        public string AllowResponseDocument { get; set; }
        public string ListingTitle { get; set; }
        public string ListingHeadLine { get; set; }
        public string ListingDescription { get; set; }
        public string ListingContractType { get; set; }
        public string ListingCommercial { get; set; }
        public string SallaryType { get; set; }
        public string ListingValueTo { get; set; }
        public string ListingValueFrom { get; set; }
        public string FeedChannelParticiapntTypeID { get; set; }
        public string Members { get; set; }
        public string ChannelCreationDateTime { get; set; }
        public string ButtonName { get; set; }
        public string ButtonIcon { get; set; }
        public string PageCategory { get; set; }
        public string FullWide { get; set; }
        public string ButtonColor { get; set; }
        public string DurationforSinglePage { get; set; }
        public string Duration { get; set; }
        public string FeedChannellogo { get; set; }
        public string FeedChannelTitle { get; set; }
        public string Place { get; set; }
    }

    public class CompanyWorkSpace
    {
        public string FeedChannelID { get; set; }
        public string WorkSpaceID { get; set; }
        public string WorkSpace { get; set; }
        public string SpaceID { get; set; }
        public string Spaces { get; set; }

      
        public string ApplicationID { get; set; }
        public string Space { get; set; }

      

        public List<CompanyWorkSpace> workspace { get; set; }
        public List<CompanyWorkSpace> space { get; set; }
    }
    public class ProjectApplications
    {    
 public string ApplicationID             { get; set; }
 public string ApplicationFeedChannelID  { get; set; }
 public string ApplicationTypeID         { get; set; }
 public string ApplicationLogo           { get; set; }
 public string ApplicationDescription   { get; set; }
public List<ProjectApplications> ApplicationList { get; set; }
    }
 public class LeadAssign
 {
public string FeedChannelID { get; set; }
public int counts { get; set; }
public string ApplicationDescription { get; set; }
public string RECID                  { get; set; }
public string CompanyFeedChannelID   { get; set; }
public string ApplicationID          { get; set; }
public string WorkSpaceID            { get; set; }
public string SpaceID                { get; set; }
public string ProjectID              { get; set; }
public string CityID                 { get; set; }
public string RegionID               { get; set; }
public string LocalityID             { get; set; }
public string Active                 { get; set; }
public string Locality               { get; set; }
public string Region                 { get; set; }
public string City                   { get; set; }
public string StateID                { get; set; }
public string State                  { get; set; }
public string CountryID              { get; set; }
public string Country                { get; set; }
public string CompanyName            { get; set; }
public string WorkSpace              { get; set; }
public string Space                  { get; set; }
public string Pic                    { get; set; }
public string Name                   { get; set; }
public string ReportingToPic         { get; set; }
public string ReportingToName        { get; set; }
public string Project_Name          { get; set; }
public string RoleName { get; set; }
public string ReportingToRoleName { get; set; }
public string ApplicationLogo { get; set; }
public string ProjectLogo { get; set; }
public List<LeadAssign> _MemberList { get; set; }
public List<LeadAssign> _Lead_List { get; set; }
}
}