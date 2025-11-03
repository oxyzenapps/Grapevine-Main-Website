//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Web;

//namespace oxyzenapp.Models
//{
//    public class pricesheetdataData
//    {
//        public pricesheetdataData()
//        {
//            //_pricesheet = new List<pricesheet>();
//            //_pricepaymentschedule = new List<pricepaymentschedule>();
//            //_ViewTextDrop = new List<ViewTextDrop>();
//            _PLCRate_ApplicableArea = new List<PLCRate_ApplicableAreaOxy>();
//        }
//        //public List<pricesheet> _pricesheet { get; set; }
//        //public List<pricepaymentschedule> _pricepaymentschedule { get; set; }
//        //public List<ViewTextDrop> _ViewTextDrop { get; set; }
//        public List<PLCRate_ApplicableAreaOxy> _PLCRate_ApplicableArea { get; set;}
//        public int Project_id { get; set; }
//        public string name { get; set; }
//        public int Project_Config_Id { get; set; }
//        public string Carpet_Area { get; set; }
//        public string CARPET_AREA_RERA { get; set; }
//        public string Salable_Area { get; set; }
//        public string bhk_details { get; set; }
//        public string Generate_Unit_Name { get; set; }
//        public string Unit_Code { get; set; }
//        public string FloorNumber { get; set; }
//        public string Building_Name { get; set; }
//        public string Wing_Name { get; set; }
//        public string booking_amount { get; set; }
//        public string city_name { get; set; }
//        public string region_name { get; set; }
//        public string locality_name { get; set; }
//        public string unit_name { get; set; }
//        public string currentdate { get; set; }
//        public string Project_Terms_And_Condition { get; set; }
//        public string booking_currency { get; set; }
//        public string project_logo { get; set; }
//        public string developer_logo { get; set; }
//        public string PLCvalue { get; set; }
//        public string plc_currency { get; set; }
//        public string plc_areaunit { get; set; }
//        public int building_id { get; set; }
//        public int Inventory_ID { get; set; }
//        public string rera_carpet_rate { get; set; }
//        public string ExtenSION_Area_RERA { get; set; }
//        public string UsableArea { get; set; }

//    }



//    //public class pricesheet
//    //{
//    //    public int ProjectPrice_SheetDetailsid { get; set; }
//    //    public string VersionNo { get; set; }
//    //    public string Charge_type { get; set; }
//    //    public int Charges_ID { get; set; }
//    //    public string chargename { get; set; }
//    //    public int Tax_TypeID { get; set; }
//    //    public string Tax_Name { get; set; }
//    //    public int PLCType_ID { get; set; }
//    //    public int CalculationType_ID { get; set; }
//    //    public string Calculation { get; set; }
//    //    public int AreaType_ID { get; set; }
//    //    public string Area_Description { get; set; }
//    //    public decimal Value { get; set; }
//    //    public bool Includein_AgreementValue { get; set; }
//    //    public string GST { get; set; }
//    //    public decimal Surcharge1 { get; set; }
//    //    public decimal Surcharge2 { get; set; }
//    //    public decimal Total_GST { get; set; }
//    //    public string Total_Value { get; set; }
//    //    public bool Includein_CommissionPayment { get; set; }
//    //    public decimal calculated_value { get; set; }
//    //    public string Rate { get; set; }
//    //    public string paymentStage_Description { get; set; }
//    //    public decimal SalesPrice { get; set; }
//    //    public string SalesPrice_areaunit { get; set; }
//    //    public string SalesPrice_currency { get; set; }
//    //    public string priceCurrency { get; set; }
//    //    public string Area_Unit_name { get; set; }
//    //    public string area { get; set; }
//    //    public string final_value { get; set; }
//    //    public int salespriceareatypeid { get; set;}
//    //}

//    //public class pricepaymentschedule
//    //{
//    //    public int stageno { get; set; }
//    //    public string Stage_Description { get; set; }
//    //    public string Payment_Stage { get; set; }
//    //    public decimal Percentage { get; set; }
//    //    public decimal Cumulative_Percentage { get; set; }
//    //    public decimal Amount { get; set; }
//    //    public string per_amount { get; set; }
//    //    public string cumu_peramt { get; set; }
//    //    public string Currency { get; set; }

//    //}
//    //public class ViewTextDrop
//    //{
//    //    public string ViewText { get; set; }
//    //    public int Building_ID { get; set; }
//    //    public int PremiumLocation_ChargesId { get; set; }
//    //    public int Floor_LayoutId { get; set; }
//    //    public int Wing_Id { get; set; }
//    //    public string Unit_Code { get; set; }
//    //}
////    public class PLCRate_ApplicableAreaOxy
////    {
////        public int AreaType_ID { get; set; }
////        public string  Area_Description  { get; set; }
////}
////    public class Tax_group
////    {
////        public int Tax_GroupID { get; set; }
////        public string Tax_GroupDesc { get; set; }
////    }
//}