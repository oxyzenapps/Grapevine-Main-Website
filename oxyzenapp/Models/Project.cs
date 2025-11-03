using oxyzenapp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace OxyzenHomes.Models
{

    public class PropertyDetail
    {
        public PropertyDetail()
        {
            _PropertyDetail = new List<Project>();
            _ConfigurationDetail = new List<ConfigurationDetail>();
            _Projectimages = new List<Projectimages>();
            _projectCount = new List<projectCount>();
            
        }
        public List<ReraDetails> _ReraDetails { get; set; }
        public List<showprojectlistserachdetails> _showprojectlistserachdetails { get; set; }
        public List<InteractionDetails> _InteractionDetails { get; set; }
        public List<Project> _PropertyDetail { get; set; }
        public List<ConfigurationDetail> _ConfigurationDetail { get; set; }
        public List<Projectimages> _Projectimages { get; set; }
        public List<projectCount> _projectCount { get; set; }

        public string RecCount { get; set; }
        public string Search_ID { get; set; }
        public string pageno { get; set; }
        public string projecttotalcount { get; set; }

    }
    public class projectCount
    {
        public int project_count { get; set; }
    }

    public class Projectimages
    {
        public int Project_id { get; set; }
        public string Img_Path { get; set; }
    }
    public class DeveloperDetail
    {
        public string developer_HTML_Description { get; set; }
        public string devloper_logo { get; set; }
        public string Company_Name { get; set; }
        public string Project_id { get; set; }
        public List<Company_Office_type> _Company_Office_type { get; set; }
        public List<AwardMilestone> _AwardMilestone { get; set; }
        public List<Company_detailaddress> _Company_detailaddress { get; set; }
        public List<Company_detailRegis> _Company_detailRegis { get; set; }
        public List<Company_detailExecu> _Company_detailExecu { get; set; }
    }
    public class Company_detailRegis
    {
        public string RegistrationNumber { get; set; }
        public string RegistrationType { get; set; }
        public string RegistrationSince { get; set; }
        public string Validupto { get; set; }
    }
    public class Company_Office_type
    {
        public string Company_Address_typeID { get; set; }
        public string Company_Address_Type { get; set; }
        public string Company_City_Name { get; set; }
        public string Company_ID { get; set; }
    }
    public class AwardMilestone
    {
        public string AwardMilestoneDateTime { get; set; }
        public string AwardEventMilestoneTitle { get; set; }
        public string AwardBy { get; set; }
        public string AwardFor { get; set; }
        public string AwardMilestoneHTML { get; set; }
    }

    public class Company_detailExecu
    {
        public string Company_Executives { get; set; }
        public string Company_Designation { get; set; }

    }
    public class Company_Officetype
    {
        public string Company_Address_typeID { get; set; }
        public string Company_Address_Type { get; set; }
        public string Company_City_Name { get; set; }
        public string Company_ID { get; set; }
    }
    public class Company_detailaddress
    {
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string company_address { get; set; }
        public string Company_State_Name { get; set; }
        public string Company_Country_Name { get; set; }
        public string Company_Address_Type { get; set; }
        public string PinCode { get; set; }
        public string Company_Phoneno { get; set; }
        public string Company_emailid { get; set; }
        public string Credit_Type { get; set; }
        public string Company_name { get; set; }
        public string ContactAddressType { get; set; }
        public string AddressName { get; set; }
    }
    public class List_RWA
    {
        public string CHSRWAID { get; set; }
        public string City { get; set; }
        public string Locality { get; set; }
        public string SocietyRWADescription { get; set; }
        public string ProjectName { get; set; }
        public int Project_ID { get; set; }
        public int ProjectID { get; set; }
        public string Pincode { get; set; }
        public string LocalityID { get; set; }
        public string RegionID { get; set; }
        public string CityID { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
    }
    public class Project
    {
        public Project()
        {
           // SerachPage = new search_page();
            Prodetail1 = new ProjectDetails();
            Amenities1 = new Amenities();
           // Footer_model = new FooterModel();
           // siteoffer = new Siteoffer();
        }
        public List<InteractionDetails> _InteractionDetails { get; set; }
        public List<ConfigurationDetail> _ConfigurationDetail { get; set; }
        public List<Features_Type> _Features_Type { get; set; }
        public List<Features_Subtype> _Features_Subtype { get; set; }
        public Feed_Like_Reactions _Feed_Like_Reactions { get; set; }

        public bool isgoogle { get; set; }
        public string ProjectTypeID { get; set; }
        public string highlights { get; set; }
        public string ProjectLogo { get; set; }
        public string ProjectArea { get; set; }
        public string NoOfPhotos { get; set; }
        public string Pincode { get; set; }
        public string Locality { get; set; }
        public string City { get; set; }
        public string Project_SubType { get; set; }
        public string ProjectSubTypeID { get; set; }
        public string isFollow { get; set; }
        public string DeveloperFeedChannelID { get; set; }
        public string RecCount { get; set; }
        public string BannerImage { get; set; }
        public string FeedID { get; set; }
        public string DiscussionGroupFeedChannelID { get; set; }
        public string FeedChannelPageID { get; set; }
        public string CustomeriD { get; set; }
        public string UserStatus { get; set; }
        public string Rera_State_Name { get; set; }
        public string Rera_Registration_Number { get; set; }
        public int Agency_count { get; set; }
        public int Developer_count { get; set; }
        public string currency { get; set; }
        public string basepriceper { get; set; }
        public ProjectDetails Prodetail1 { get; set; }
        public string developer_logo { get; set; }
        public string developer_Establishment_year { get; set; }
        public string developer_HTML_Description { get; set; }
        public string Rera_URL { get; set; }
        public string ProjectPhaseDescription { get; set; }
        public string site_layout_img1 { get; set; }
        public string site_layout_img2 { get; set; }
        public string dealscount { get; set; }
        public string offercount { get; set; }
        public string fbShort_Desc { get; set; }
        public string unit_name { get; set; }
        public string CompanyAddress { get; set; }
        public string Company_Registration { get; set; }
        public string Company_Executives { get; set; }
        public string ListingUserStatusDescription { get; set; }
        public int ReraID { get; set; }
        public int Total_projects { get; set; }
        public int reracount { get; set; }
        public string FeedChannelID { get; set; }

        //public search_page SerachPage { get; set; }
        //public ProjectDetails Prodetail1 { get; set; }
        public Amenities Amenities1 { get; set; }
        //public FooterModel Footer_model { get; set; }
        //public Siteoffer siteoffer { get; set; }
        public int ID { get; set; }
        public int projecttotalcount { get; set; }
        public int Project_id { get; set; }
        public int Imagecount { get; set; }
        public string Name { get; set; }
        public string description { get; set; }
        public string Short_Desc { get; set; }
        public int Developer_Id { get; set; }
        public int City_Id { get; set; }
        public int Region_ID { get; set; }
        public int Locality_Id { get; set; }
        public int project_subtypeid { get; set; }
        public string Site_Address { get; set; }
        public string Longitude { get; set; }
        public string Lattitude { get; set; }
        public int Project_Statusid { get; set; }
        public string Bhk_Caption { get; set; }
        public string Area_Caption { get; set; }
        public string Price_Caption { get; set; }
        public int Buildings { get; set; }
        public int Units { get; set; }
        public string Possession_Date { get; set; }
        public string Launch_Date { get; set; }
        public string Website { get; set; }
        public string Project_Logo { get; set; }
        public string Display_Active { get; set; }
        public string Exclusive_Rights { get; set; }
        public string Title_Verification { get; set; }
        public string Title_PDF { get; set; }
        public string Approving_Authority { get; set; }
        public string Approval_Number { get; set; }
        public int Tax_GroupID { get; set; }
        public int Schedule_ID { get; set; }
        public string district_name { get; set; }
        public string devloper_name { get; set; }
        public string Status_Description { get; set; }
        public string region_name { get; set; }
        public string locality_name { get; set; }
        public string Sub_Type_Name { get; set; }
        public string Value_Range { get; set; }
        public string Project_Logo_logo { get; set; }
        public string price { get; set; }
        public string Projects_Finished_no { get; set; }
        public string Projects_Ongoing_no { get; set; }
        public string Current_projects { get; set; }
        public string City_Name { get; set; }
        public string MinpriceIcon { get; set; }
        public string MaxpriceIcon { get; set; }
        public string Minprice { get; set; }
        public string Maxprice { get; set; }
        public string devloper_logo { get; set; }
        public string Currency { get; set; }
        public string Average_Price_Caption { get; set; }
        public string Offer_Text { get; set; }
        public string OfferImage { get; set; }
        public string poss_shortdate { get; set; }
        public string viewcount { get; set; }
        public string overflow { get; set; }

    }

    public class ProjectDetails
    {
        public string description { get; set; }
        public string Short_Desc { get; set; }
        public string site_layout_img1 { get; set; }
        public string site_layout_img2 { get; set; }
        public string banner_images { get; set; }
        public string developer_HTML_Description { get; set; }
        public string developer_logo { get; set; }
        public string developer_Company_Name { get; set; }
        public string developer_Establishment_year { get; set; }

    }
    public class ProjectSubtypes
    {
        public int Project_subtypeid { get; set; }
        public string Sub_Type_Name { get; set; }
        public string Sub_Type_Image { get; set; }
        public int Project_Typeid { get; set; }
    }

    public class reviewshow
    {
        public string ParameterDescription { get; set; }
        public int averagerating { get; set; }
        public int allaveragerating { get; set; }
    }

    public class ratingshowdeveloper
    {
        public string ParameterDescription { get; set; }
        public int averagerating { get; set; }
        public int allaveragerating { get; set; }
    }

    public class reviewshownew
    {
        public string username { get; set; }
        public string ThreadTitle { get; set; }
        public string GuestText { get; set; }
        public string profile_pic { get; set; }
        public string reviewdate { get; set; }
        public string Review_ThreadId { get; set; }
        public int Upvotecount { get; set; }
        public int Downvotecount { get; set; }

    }

    public class Amenities
    {
        public Amenities()
        {
            Amenitiescat = new List<Amenitiecat>();
            Features_Type = new List<Features_Type>();
            Features_Subtype = new List<Features_Subtype>();
            Project_Photos = new List<Project_Photos>();
            Project_Video = new List<Project_Video>();
            Project_Downloads = new List<Project_Downloads>();
            ProjectDetails_Single = new List<ProjectDetails_Single>();
            Buildings = new List<Buildings>();
            reviewShow = new List<reviewshow>();
            reviewShownew = new List<reviewshownew>();
            SinglePage_Sliders = new List<SinglePage_Slider>();
            ratingshowdevelopers = new List<ratingshowdeveloper>();
            reviewshownewdevelopers = new List<reviewshownewdeveloper>();
        }
        public List<Amenitiecat> Amenitiescat { get; set; }
        public List<Features_Type> Features_Type { get; set; }
        public List<Features_Subtype> Features_Subtype { get; set; }
        public List<Project_Photos> Project_Photos { get; set; }
        public List<Project_Video> Project_Video { get; set; }
        public List<Project_Downloads> Project_Downloads { get; set; }
        public List<ProjectDetails_Single> ProjectDetails_Single { get; set; }
        public List<Buildings> Buildings { get; set; }
        public List<reviewshow> reviewShow { get; set; }
        public List<reviewshownew> reviewShownew { get; set; }
        public List<SinglePage_Slider> SinglePage_Sliders { get; set; }
        public List<ratingshowdeveloper> ratingshowdevelopers { get; set; }
        public List<reviewshownewdeveloper> reviewshownewdevelopers { get; set; }
        public string wishlistprojectcount { get; set; }
    }
    public class reviewshownewdeveloper
    {
        public string username { get; set; }
        public string ThreadTitle { get; set; }
        public string GuestText { get; set; }
        public string profile_pic { get; set; }
        public string reviewdate { get; set; }
        public string Review_ThreadId { get; set; }
        public int Upvotecount { get; set; }
        public int Downvotecount { get; set; }
    }
    public class SinglePage_Slider
    {
        public string path { get; set; }
        public string typeis { get; set; }
        public string Img_Caption { get; set; }
    }
    public class ProjectDetails_Single
    {
        public int ID { get; set; }
        public int Project_id { get; set; }
        public string Name { get; set; }
        public string description { get; set; }
        public string Short_Desc { get; set; }
        public int Developer_Id { get; set; }
        public string Site_Address { get; set; }
        public int Project_Statusid { get; set; }
        public string Bhk_Caption { get; set; }
        public string Area_Caption { get; set; }
        public string Price_Caption { get; set; }
        public string Possession_Date { get; set; }
        public string Launch_Date { get; set; }
        public string Website { get; set; }
        public string Project_Logo { get; set; }
        public string devloper_name { get; set; }
        public string Project_Logo_logo { get; set; }
        public string price { get; set; }
        public string devloper_logo { get; set; }
        public string currency { get; set; }
        public string status { get; set; }
        public string Value_Range { get; set; }
        public string Exclusive_Rights { get; set; }
    }

    public class Amenitiecat
    {
        public int Features_catid { get; set; }
        public string Category_Name { get; set; }
    }

    public class Features_Type
    {
        public int Feature_typeid { get; set; }
        public string Name { get; set; }
        public int Features_catid { get; set; }

    }
    public class Features_Subtype
    {
        public int Feature_subtypeid { get; set; }
        public int Feature_typeid { get; set; }
        public string name { get; set; }
        public string Description { get; set; }
        public string Image_Path { get; set; }
        public string icon_path { get; set; }
    }

    public class Project_Photos
    {
        public string Img_Path { get; set; }
    }
    public class Project_Video
    {
        public string Video_Link { get; set; }
    }
    public class Project_Downloads
    {
        public string Caption { get; set; }
        public string Download_Type { get; set; }
        public string FileName { get; set; }
    }
    public class showprojectlistserachdetails
    {
        public string salable_area { get; set; }
        public string Total_Value { get; set; }
        public string Area_UNIT { get; set; }
        public string AreaType { get; set; }
        public string Basic_Config_Name { get; set; }
        public string Bathconfig { get; set; }
        public int Project_Id { get; set; }
        public int project_config_id { get; set; }
        public string Name { get; set; }
    }
    public class ReraDetails
    {
        public string ReraState { get; set; }
        public string Rera_Registration_Number { get; set; }
        public string Rera_URL { get; set; }
        public string ProjectPhaseDescription { get; set; }
        public string Possession_Date { get; set; }
        public int Project_ID { get; set; }
        public int ReraID { get; set; }

    }
    public class ConfigurationDetail
    {
        public int Project_Id { get; set; }
        public int HousingUnit_ConfigID { get; set; }
        public string HousingUnitConfigID { get; set; }
        public string BHK { get; set; }
        public string Area { get; set; }
        public string Price { get; set; }
        public string MinpriceIcon { get; set; }
        public string MaxpriceIcon { get; set; }
        public string Minprice { get; set; }
        public string Maxprice { get; set; }
        public string Config_Name_Extension { get; set; }
        public string Currency { get; set; }
    }
    //public class searchfilter
    //{
    //    public string Salable_Area { get; set; }
    //    public string Carpet_Area { get; set; }
    //    public string Basic_Config_Name { get; set; }
    //    public string Salable_Area { get; set; }
    //    public string Salable_Area { get; set; }
    //    public string Salable_Area { get; set; }
    //    public string Salable_Area { get; set; }
    //    public string Salable_Area { get; set; }
    //    public string Salable_Area { get; set; }
    //    public string Salable_Area { get; set; }
    //    public string Salable_Area { get; set; }
    //    public string Salable_Area { get; set; }

    //}



    public class Buildings
    {
        public int Project_Id { get; set; }
        public int Building_Id { get; set; }
        public string Building_Name { get; set; }
        public int No_of_Wings { get; set; }
        public int No_of_Floors { get; set; }
        public int Total_Units { get; set; }
        public int Total_Parking { get; set; }
        public int Pending_Sales_Units { get; set; }
        public string Commencement_Date { get; set; }
        public string Proposed_Possession_Date { get; set; }
        public string Building_Status { get; set; }
        public string bookedunit { get; set; }
        public string paymentdue { get; set; }
        public string Building_front_direction { get; set; }
        public int Booked_CloseParking { get; set; }
        public int Booked_OpenParking { get; set; }
        public int TotalOpenParking { get; set; }
        public int BookedUnits { get; set; }
        public int TotalFloors { get; set; }
        public int TotalClosedParking { get; set; }
        public string bookedunitper { get; set; }
        public int inventory_count { get; set; }
        public string direction_name { get; set; }
        public List<Buildings> _Buildings { get; set; }
        public List<BulidingImage> _BulidingImage { get; set; }

    }
    public class BulidingImage
    {
        public string ArticleFileFullPath { get; set; }
    }

}