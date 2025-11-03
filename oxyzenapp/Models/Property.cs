using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace OxyzenHomes.Models
{
    public class Property
    {
        public Property()
        {
            _PropertyDetail1 = new List<Project>();
            filtermodel = new FilterModel();
           // Footer_model = new FooterModel();
            PropertyDetail = new PropertyDetail();
           // siteoffer = new Siteoffer();
            wishlists = new List<wishlist>();
            wishlistlists = new List<wishlistlist>();
            wishlistlistsimages = new List<wishlistlistimages>();
        }
        public List<Project> _PropertyDetail1 { get; set; }
        public List<ProjectDoc> _ProjectDoc { get; set; }
        public List<ProjectDoc> _ProjectImg { get; set; }
        public string CustomeriD { get; set; }
        public int CityID { get; set; }
        public int RegionID { get; set; }
        public int LocalityID { get; set; }

      
        public string URL { get; set; }

        //----27 jan---
        public string Locality_name { get; set; }
        public string LocalityName { get; set; }
        public string LocationMode { get; set; }
        public string Address { get; set; }

        public string City_name { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public int Distance { get; set; }

        

        //--------
        public FilterModel filtermodel { get; set; }       
      // public FooterModel  { get;  set; }
        public PropertyDetail PropertyDetail { get;  set; }
        public bool isgoogle { get; set; }
        public string Username { get; set; }
        public List<wishlist> wishlists { get; set; }
        public List<RERA_Detail> _RERA_Detail { get; set; }
        public List<wishlistlist> wishlistlists { get; set; }
        public List<wishlistlistimages> wishlistlistsimages { get; set; }

    }
    public class RERA_Detail
    {
        public int ReraID { get; set; }
        public int Project_id { get; set; }
        public int ReraState_Id { get; set; }
        public string BuildingID { get; set; }
        public string ReraState { get; set; }
        public string Rera_Registration_Number { get; set; }
        public string Rera_URL { get; set; }
        public string ReraFile { get; set; }
        public string Possession_Date { get; set; }
        public string ProjectPhaseDescription { get; set; }
    }

    public class wishlist
    {
        public int wishlistid { get; set; }
        public int wishlistcount { get; set; }
        public string wishlistname { get; set; }
        public int PrivacySetting { get; set; }
    }

    public class wishlistlist
    {
        public int Project_id { get; set; }
        public string Name { get; set; }
        public string Site_Address { get; set; }
        public string Longitude { get; set; }
        public string Lattitude { get; set; }
        public string Bhk_Caption { get; set; }
        public string Area_Caption { get; set; }
        public string Price_Caption { get; set; }
        public string Possession_Date { get; set; }
        public string City_Name { get; set; }
        public string wishlistid { get; set; }

    }

    public class wishlistlistimages
    {
        public string imagepath { get; set; }
        public int plusvote { get; set; }
        public int minusvote { get; set; }
        public string uservote { get; set; }
        public string WishlistName { get; set; }
        public int Project_id { get; set; }
        public int notecount { get; set; }
        public string allaveragerating { get; set; }
        public string GuestNote { get; set; }
        public int reviewcount { get; set; }
    }





    public class ProjectType
    {
        public ProjectType()
        {
            Myprojectsubtype = new List<Projectsubtype>();
        }
        public int Project_Typeid { get; set; }
        public String Name { get; set; }
        public List<Projectsubtype> Myprojectsubtype { get; set; }
    }
    public class Login_UserData
    {
        public string AutoId { get; set; }
        public string WebsiteID { get; set; }
        public string ContactID { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        public string CityID { get; set; }
        public string LocalityID { get; set; }
        public string Address { get; set; }
        public string Pincode { get; set; }
        public string LocationMode { get; set; }
        public string ModeCityID { get; set; }
        public string ModeLocalityID { get; set; }
        public string DateTime { get; set; }
        public string distance { get; set; }
        public string IPAddress { get; set; }
        public string DeviceID { get; set; }
        public string PlaceID { get; set; }
        public string Locality { get; set; }
        public string RegionID { get; set; }
        public string Region { get; set; }
        public string City { get; set; }
        public string StateID { get; set; }
        public string State { get; set; }
        public string CountryID { get; set; }
        public string Country { get; set; }
    }
    public class Projectsubtype
    {
        public int Project_subtypeid { get; set; }
        public string Sub_Type_Name { get; set; }
        public bool ischecked { get; set; }
    }
    public class ProjectConfig
    {
        public string housingunit_configid { get; set; }
        public string Basic_Config_Name { get; set; }
    }
    public class FilterModel
    {


        public FilterModel()
        {
            ProjectType = new List<ProjectType>();
            Bhktype = new List<Bhktype>();
            MinPrice = new List<MinPrice>();
            MaxPrice = new List<MaxPriceminbasis>();
            Minarea = new List<Minarea>();
            maxarea = new List<MaxareaMinbase>();
            locality_list = new List<Localitylist>();
            Subscriptions = new List<Subscriptions>();
            ProjectStatus = new List<ProjectStatus>();
            MinPriceList = new List<SelectListItem>();
            MaxPriceList = new List<SelectListItem>();
            MinAreaList = new List<SelectListItem>();
            MaxAreaList = new List<SelectListItem>();
            Localityselect = new List<SelectListItem>();
            _bhknames = new List<bhknames>();
            _project_subtype = new List<project_subtype>();
        }
        public decimal? MinPriceitem { get; set; }
        public decimal? MaxPriceitem { get; set; }
        public decimal? MinAreaitem { get; set; }
        public decimal? MaxAreaitem { get; set; }
        public int? localityitem { get; set; }
        public List<Localitylist> locality_list { get; set; }
        public List<Bhktype> Bhktype { get; set; }
        public List<MaxPriceminbasis> MaxPrice { get; set; }
        public List<MinPrice> MinPrice { get; set; }
        public List<ProjectType> ProjectType { get; set; }
        public List<Minarea> Minarea { get; set; }
        public List<MaxareaMinbase> maxarea { get; set; }
        public List<Subscriptions> Subscriptions { get; set; }
        public List<ProjectStatus> ProjectStatus { get; set; }
        public List<SelectListItem> MinPriceList { get; private set; }
        public List<SelectListItem> MaxPriceList { get; private set; }
        public List<SelectListItem> MinAreaList { get; private set; }
        public List<SelectListItem> MaxAreaList { get; private set; }
        public List<SelectListItem> Localityselect { get; private set; }
        public int? bathroom { get; set; }
        public int? bedroom { get; set; }
        public string searchtype { get; set; }
        public int? search_id { get; set; }
        public string hot { get; set; }
        public string CountMinprice { get; set; }
        public string CountMaxprice { get; set; }

        public string newlist { get; set; }
        public string featured { get; set; }
        public string searchhome { get; set; }
        public string radius { get; set; }
        public string bhkhidden { get; set; }
        public string subtypehidden { get; set; }
        public List<bhknames> _bhknames { get; set; }
        public List<project_subtype> _project_subtype { get; set; }
    }
    public class Bhktype
    {
        public string HousingUnit_Config { get; set; }
        public string Basic_Config_Name { get; set; }
        public bool ischecked { get; set; }
    }
    public class MinPrice
    {
        public decimal value { get; set; }
        public string Name { get; set; }
    }
    public class MaxPriceminbasis
    {
        public decimal value { get; set; }
        public string Name { get; set; }
    }

    public class Minarea
    {
        public decimal area { get; set; }
        public string Name { get; set; }
    }
    public class MaxareaMinbase
    {
        public decimal area { get; set; }
        public string Name { get; set; }
    }
    public class Subscriptions
    {
        public int Lead_ThreadID { get; set; }
        public string subscription_type { get; set; }
    }
    public class ProjectStatus
    {
        public int Project_Statusid { get; set; }
        public string Status_Description { get; set; }
    }
    public class Localitylist
    {
        public int locality_id { get; set; }
        public string locality_name { get; set; }
        public string Search_ID { get; set; }
        public string Name { get; set; }
        public string typename { get; set; }

    }
    
    public class bhknames
    {
        public  string Basic_Config_Name { get; set; }
        public  string HousingUnit_ConfigID { get; set; }
    }

    public class project_subtype
    {
        public string Sub_Type_Name { get; set; }
        public string Project_subtypeid { get; set; }
    }

    //25jan---
    public class company
    {
        public int comapny_id { get; set; }
        public string name { get; set; }
    }
    public class Agencytype
    {
        public int Agency_TypeID { get; set; }
        public string Agency_Type_Description { get; set; }

    }
    public class AgencyDropdown
    {
        public string AgencyID { get; set; }
        public string Agency_Name { get; set; }
    }
    public class country
    {
        public int country_id { get; set; }
        public string name { get; set; }
    }
    public class District
    {
        public int district_id { get; set; }
        public string district_name { get; set; }
    }
    //public class Contact
    //{
    //    public string Applicant_id { get; set; }
    //    public string Contact_name { get; set; }

    //}
    public class Contacts_agency
    {
        public string Applicant_id { get; set; }
        public string Contact_name { get; set; }

    }
    //public class CompanyEntityType
    //{
    //    public int Company_typeid { get; set; }
    //    public string type_desc { get; set; }

    //}
    //public class TaxStatus
    //{
    //    public int TaxStatusID { get; set; }
    //    public string TaxStatusDescription { get; set; }

    //}
    public class Region
    {
        public int region_id { get; set; }
        public string region_name { get; set; }
    }
    public class Locality
    {
        public int Locality_id { get; set; }
        public string locality_name { get; set; }
    }
    public class Designation
    {
        public int CompanyDesignationID { get; set; }
        public string Designations { get; set; }
    }
    public class AgencyBusinessTypes
    {
        public int AgencyBusinessTypeID { get; set; }
        public string AgencyBusinessTypeDescription { get; set; }
    }
    public class CompanyAddressType
    {
        public int Company_Address_typeID { get; set; }
        public string Company_Address_Type { get; set; }
    }
    public class State
    {
        public int StateID { get; set; }
        public string Statename { get; set; }
        public int country_id { get; set; }
    }
    public class AgencyListingPage
    {
        public string Interactionfor { get; set; }
        public string Region_Name { get; set; }
        public string AgencyBusinessTypeDescription { get; set; }
        public string AgencyProjectSubTypeDescription { get; set; }
        public string Agency_ID { get; set; }
        public int Company_ID { get; set; }
        public string Contact_ID { get; set; }
        public int Agency_TypeID { get; set; }
        public string AgencyStructure { get; set; }
        public string Date_Of_Induction { get; set; }
        public int Active { get; set; }
        public int Approved { get; set; }
        public string Agency_Name { get; set; }
        public string Full_Name { get; set; }
        public string Agency_logo { get; set; }
        public string ReraRegistrationNumber { get; set; }
        public string RegistrationDate { get; set; }
        public string State_Name { get; set; }
        public string district { get; set; }
        public string region { get; set; }
        public string Locality { get; set; }
        public string Pincode { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string Locality_Name { get; set; }
        public string Profile_pic { get; set; }
        public string SalesFrom { get; set; }
        public string SalesTo { get; set; }
        public string PropertyForSale { get; set; }
        public string PropertyForRent { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public bool CertifiedAgency { get; set; }
        public bool TrustedByUser { get; set; }
        public bool GenuineListings { get; set; }
        public bool MarketExpert { get; set; }
        public bool SmartAgent { get; set; }
        public bool Networked { get; set; }
        public string Extension { get; set; }
        public string Agency_Projects { get; set; }
        public string Profile { get; set; }
        public string Website_Url { get; set; }
        public string AgecnyRating { get; set; }
    }

    public class AddEditAgency
    {
        public AddEditAgency()
        {
            Company = new List<company>();
            Agencytype = new List<Agencytype>();
            AgencyDropdown = new List<AgencyDropdown>();
            country = new List<country>();
            District = new List<District>();
            Refered_By_ContactId = new List<Contacts_agency>();
            Company_Name = new List<company>();
            //EntityType = new List<CompanyEntityType>();
            //TaxStatus = new List<TaxStatus>();
            Rera_State = new List<State>();
            Area_Region = new List<Region>();
            Area_Locality = new List<Locality>();
            AgencyBusinessTypes = new List<AgencyBusinessTypes>();
            Project_types = new List<ProjectType>();
            Address_type = new List<CompanyAddressType>();
            _AgencyListingPage = new List<AgencyListingPage>();
        }
        public List<AgencyListingPage> _AgencyListingPage { get; set; }
        public string Agency_Id { get; set; }
        public int Company_ID { get; set; }
        public List<company> Company_Name { get; set; }
        public string Applicant_id { get; set; }
        public string Contact_name { get; set; }
        public List<Contacts_agency> Refered_By_ContactId { get; set; }
        public string Refered_By_Contact { get; set; }
        public int Agency_TypeID { get; set; }
        public string Agency_Type_Description { get; set; }
        public string AgencyStructure { get; set; }
        public string Date_of_Induction { get; set; }
        public string Active { get; set; }
        public string Approved { get; set; }
        public string AgencyName { get; set; }
        public string Agency_logo { get; set; }
        public List<Agencytype> Agencytype { get; set; }
        public List<company> Company { get; set; }
        public string cookiesAgencyId { get; set; }
        public List<AgencyDropdown> AgencyDropdown { get; set; }
        public List<country> country { get; set; }
        public List<District> District { get; set; }
        //public List<CompanyEntityType> EntityType { get; set; }
        //public List<TaxStatus> TaxStatus { get; set; }
        public List<State> Rera_State { get; set; }
        public List<Region> Area_Region { get; set; }
        public List<Locality> Area_Locality { get; set; }
        public List<AgencyBusinessTypes> AgencyBusinessTypes { get; set; }
        public List<ProjectType> Project_types { get; set; }
        public List<CompanyAddressType> Address_type { get; set; }
        public string Agency_ID { get; set; }
        public string CityId { get; set; }
        public string Agency_Name { get; set; }
        public string Refered_By_ContactID { get; set; }
        public string Refered_By_Agency_ID { get; set; }
        public string SalesPriceRangeFrom { get; set; }
        public string SalesPriceRangeTo { get; set; }
        public string profile { get; set; }
        public string company_name { get; set; }
        public string Company_EntityType { get; set; }
        public string Established_Since { get; set; }
        public string Website_Url { get; set; }
        public string TaxStatusID { get; set; }

    }

}