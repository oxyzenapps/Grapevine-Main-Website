using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Globalization;
using System.Web.Security;

namespace oxyzenapp.Models
{
    public class SingleProperty
    {       
        public int Project_id { get; set; }
        public string Name { get; set; }
        public string devloper_name { get; set; }
        public string Price_Caption { get; set; }
        public string basepriceper { get; set; }
        public string Possession_Date { get; set; }
        public string Launch_Date { get; set; }
        //public string currency { get; set; }
        public string currency { get; set; }
        public string Short_Desc { get; set; }
        public string description { get; set; }
        public string Bhk_Caption { get; set; }
        public string Exclusive_Rights { get; set; }
        public string Project_Image { get; set; }
        public string locality_name { get; set; }
        public string district_name { get; set; }
        public string price { get; set; }
        public string developer_logo { get; set; }
        public string developer_Establishment_year { get; set; }
        public int Total_projects { get; set; }
        public string developer_HTML_Description { get; set; }       
        public string Project_Logo { get; set; }
        public string Img_Path { get; set; }
        public displaybhkname _displaybhkname = new displaybhkname();
        public string full_name { get; set; }
        public string email { get; set; }
        public string mobile { get; set; }
        public string profile_pic { get; set; }
        public string Site_Address { get; set; }
        public string Rera_State_Name { get; set; }
        public string Rera_Registration_Number { get; set; }
        public string Rera_URL { get; set; }
        public int reracount { get; set; }
        public string ProjectPhaseDescription { get; set; }
        public string Website { get; set; }
    }

    public class Adddispalyimagebanner
    {
        public Adddispalyimagebanner()
        {
            _dispalyimagebanner = new List<dispalyimagebanner>();
            _Show_Wishlists = new List<Show_Wishlists>();
            _SingleProperty = new List<SingleProperty>();
            _profilepic = new List<SingleProperty>();
        }
        public List<dispalyimagebanner> _dispalyimagebanner { get; set; }
        public List<Show_Wishlists> _Show_Wishlists { get; set; }
        public List<SingleProperty> _SingleProperty { get; set; }
        public List<SingleProperty> _profilepic { get; set; }
    }
    public class dispalyimagebanner
    {
        public string Img_Path { get; set; }
    }
    public class Show_Wishlists
    {
        public string WishlistNameID { get; set; }
        public int WebsiteID { get; set; }
        public string WishlistName { get; set; }
        public string GuestID { get; set; }
        public int PrivacySetting { get; set; }
        public string WishlistID { get; set; }
    }

    public class Adddisplaybhkname
    {
        public Adddisplaybhkname()
        {
            _displaybhkname = new List<displaybhkname>();
        }
        public List<displaybhkname> _displaybhkname { get; set; }
    }

    public class displaybhkname
    {
        public string BhkNames { get; set; }        
    }       

        public class AddCategorytype
        {
            public AddCategorytype()
            {
            
            _Features_subtype = new List<Features_subtype>();
            _Features_type = new List<Features_type>();
            _Features_Category = new List<Features_Category>();
            }
           
            public List<Features_subtype> _Features_subtype { get; set; }
            public List<Features_type> _Features_type { get; set; }
            public List<Features_Category> _Features_Category { get; set; }
        }

    public class AddConfi
    {
        public AddConfi()
        {

            _configuration_bind1 = new List<configuration_bind1>();
            _configuration_bind2 = new List<configuration_bind2>();
            _Banks = new List<Banks>();
           
            //_SalableArea = new List<SalableArea>();          
           
        }
        public List<configuration_bind1> _configuration_bind1 { get; set; }
        public List<configuration_bind2> _configuration_bind2 { get; set; }
        public List<Banks> _Banks { get; set; }
        
        //public string Currency { get; set; }
        //public string Currencys { get; set; }
        //public List<SalableArea> _SalableArea { get; set; }
    }

    public class Addenquiry
    {
        public Addenquiry()
        {
            _enquiry = new List<enquiry>();
        }
        public List<enquiry> _enquiry { get; set; }
    }

    public class enquiry
    {
        public string Basic_Config_Name { get; set; }
    }

    public class Features_subtype
        {
            public int feature_subtypeid { get; set; }
            public int Feature_typeid { get; set; }
            public string name { get; set; }
            public string icon_path { get; set; }
        }

        public class Features_type
        {
            public int Feature_typeid { get; set; }
            public int Features_catid { get; set; }
            public string Name { get; set; }
            public int Featurescount { get; set; }
            public string feature_icon_path { get; set; }

        }
        public class Features_Category
        {
            public int Features_catid { get; set; }
            public string Category_Name { get; set; }
        }


    public class configuration_bind1
    {
        public int bankcount { get; set; }
        public string Basic_Config_Name { get; set; }
        public int project_id { get; set; }
    }

    public class configuration_bind2
    {
        public string carpet_area { get; set; }
        public string salable_area { get; set; }
        public string basic_value { get; set; }
        public string Basic_Config_Name { get; set; }
        public string Unit_id1 { get; set; }
        public string Image_2d { get; set; }
        public string Image_3d { get; set; }
        public string AllInclusivePrice { get; set; }
        public string Currency { get; set; }
        public int bankcount { get; set; }
        public string total { get; set; }
    }
    public class SalableArea
    {
        public List<SalableArea> _SalableArea { get; set; }
        public List<Banks> _banks { get; set; }
        public string Salable_Area { get; set; }
        public string Basic_Config_Name { get; set; }
        public string Image_2d { get; set; }
        public string Image_3d { get; set; }
        public string Carpet_Area { get; set; }
        public string Agreement_Value { get; set; }
        public string Total_Value { get; set; }
        public string Description { get; set; }
        public string Virtual_Reality { get; set; }
        public string Motion { get; set; }
        public string Image_360 { get; set; }
        public string Loading { get; set; }
        public string Unit_id { get; set; }
        public int project_config_id { get; set; }
        public int project_id { get; set; }
        public string CARPET_AREA_RERA { get; set; }
        public string Extension_Area { get; set; }
        public string Usable_Area { get; set; }
        public string Currency { get; set; }
        public string Land_Area { get; set; }
    }

    public class Banks
    {
        public string logo { get; set; }
        public string DownPayment { get; set; }
        public string EMI { get; set; }
        public string EMI_ID { get; set; }
        public string Project_Config_Id { get; set; }
        public string Salable_Area { get; set; }
        public string bankcount { get; set; }
        public string Noofyears { get; set; }
        public string Scheme_Name { get; set; }
        public string Interest_Rate_General { get; set; }
        public string interest_type { get; set; }
        public string LoanAmount { get; set; }
        public string FI_ID { get; set; }
        public string Basic_Config_Name { get; set; }
        public string Currency { get; set; }

    }
    public class configurationAvailability
    {
        public List<configurationAvailability> list { get; set; }
        public List<configurationAvailability> list2 { get; set; }
        public string Generate_Unit_Name { get; set; }
        public string Salable_Area { get; set; }
        public string Inventory_StatusId { get; set; }
        public string UnitStatus_Description { get; set; }
        public string Unit_StatusID { get; set; }
        public string Project_Id { get; set; }
        public string Unit_id1 { get; set; }
        public string Building_Id { get; set; }
        public string Wing_ID { get; set; }
        public string project_id { get; set; }
        public string Total { get; set; }
        public string Booked { get; set; }
        public string Config { get; set; }
        public string Unit_Number { get; set; }
        public string building_name { get; set; }
        public string Wing_Name { get; set; }
        public string FloorNumber { get; set; }
        public string Floor_Layout { get; set; }
        public int Project_Config_Id { get; set; }
        public int Floor_LayoutID { get; set; }
    }
    public class ProjRoom
    {
        public string Length_Unit { get; set; }
        public string Area_Unit { get; set; }
        public string actualsumarea { get; set; }
        public string areaTypeIcon { get; set; }
        public string Component_Name { get; set; }
        public string Actual_Area { get; set; }
        public string Length { get; set; }
        public string Width { get; set; }
    }
    public class FloorLayoutImage
    {
        public string FloorLayout_Image2D { get; set; }
        public string FloorLayout_Image3D { get; set; }
    }
    public class Addviewlayout
    {
        public Addviewlayout()
        {
            _viewlayout_configuration = new List<viewlayout_configuration>();
            _Viewlayout_SalableArea = new List<Viewlayout_SalableArea>();
            _Viewlayout_Banks = new List<Viewlayout_Banks>();
            
        }
        public List<viewlayout_configuration> _viewlayout_configuration { get; set; }
        public List<Viewlayout_SalableArea> _Viewlayout_SalableArea { get; set; }
        public List<Viewlayout_Banks> _Viewlayout_Banks { get; set; }
       


    }

    public class viewlayout_configuration
    {
        public string Basic_Config_Name { get; set; }              
        public int bankcount { get; set; }
        public int project_id { get; set; }

    }

    public class Viewlayout_SalableArea
    {
        public string Salable_Area { get; set; }
        public string Basic_Config_Name { get; set; }
        public string Image_2d { get; set; }
        public string Image_3d { get; set; }
        public string Carpet_Area { get; set; }
        public string basic_value { get; set; }
        public string AllInclusivePrice { get; set; }
        public string Description { get; set; }
        public string Loading { get; set; }
        public string Unit_id1 { get; set; }
        //public int project_config_id { get; set; }
        //public int project_id { get; set; }
        public string CARPET_AREA_RERA { get; set; }
        public string Currency { get; set; }
    }

    public class Viewlayout_Banks
    {
        
        public string logo { get; set; }
        public string DownPayment { get; set; }
        public string EMI { get; set; }
        public string Noofyears { get; set; }
        public string Salable_Area { get; set; }
        public string bankcount { get; set; }
        public string Scheme_Name { get; set; }
        public string Interest_Rate_General { get; set; }
        public string interest_type { get; set; }
        public string LoanAmount { get; set; }
        public string FI_ID { get; set; }
        public string Currency { get; set; }
    }
   

    public class testdropdown
    {
        public int project_id { get; set; }
        public string region_id { get; set; }
        public string Name { get; set; }
        public List<testdropdown> testdrop { get; set; }
    }
    public class ComponentBuilding
    {
        public List<BuildingComp> _BuildingComp { get; set; }
        public List<FloorComp> _FloorComp { get; set; }
        public List<WingComp> _WingComp { get; set; }
        public List<UnitComp> _UnitComp { get; set; }
        public List<AreaComp> _AreaComp { get; set; }
        public List<StatusComp> _StatusComp { get; set; }
        public List<ViewTextList> _ViewTextList { get; set; }

    }
    public class BuildingComp
    {
        public string Building_Name { get; set; }

        public string Building_Id { get; set; }
    }
    public class FloorComp
    {
        public string FloorNumber { get; set; }

        public string Floor_LayoutID { get; set; }
        public string Project_ID { get; set; }
        public string Floor_Layout_TypeId { get; set; }
        public string FloorLayout_Image2D { get; set; }
        public string FloorLayout_Image3D { get; set; }
        public string Floor_Layout_ShortName { get; set; }
        public string Floors { get; set; }
        public string FloorLayout_Image2DFullpath { get; set; }
        public string FloorLayout_Image3DFullPath { get; set; }
    }
    public class WingComp
    {
        public string Wing_ID { get; set; }
        public string Wing_Name { get; set; }
        public string Project_Id { get; set; }
        public string Floor_LayoutId { get; set; }

    }
    public class UnitComp
    {
        public string Unit_Code { get; set; }
    }
    public class AreaComp
    {
        public string Project_Config_ID { get; set; }
        public string Salable_Area { get; set; }
        public string Land_area { get; set; }
        public string Area_UNIT { get; set; }
        public string Unit_id1 { get; set; }
    }
    public class StatusComp
    {
        public string Unit_StatusId { get; set; }
        public string UnitStatus_Description { get; set; }
        public string UnitStatus_ColorCode { get; set; }
    }
    public class ViewTextList
    {
        public string ViewText { get; set; }
        
    }

}
