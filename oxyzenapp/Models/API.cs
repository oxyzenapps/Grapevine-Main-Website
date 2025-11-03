using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OxyzenHomes.Models
{
    public class ReassignModel
    {
        public ReassignModel()
        {
            _ReassignAssociates = new List<ReassignAssociates>();
            _ReassignProjects = new List<ReassignProjects>();
        }

        public List<ReassignAssociates> _ReassignAssociates { get; set; }
        public List<ReassignProjects> _ReassignProjects { get; set; }
    }
    public class ReassignAssociates
    {
        public string AssociateId { get; set; }
        public string name { get; set; }
        public string ProjectLogo { get; set; }
        public string FeedCount { get; set; }

    }
 
    public class ApiKeys
    {
        public string CheckStatus { get; set; }
        public string FeedChannelID { get; set; }
        public string APIKey { get; set; }
        public string APIKeyGenerationDateTime { get; set; }
        public string ApplicantId { get; set; }
       
    }
    public class gvPages
    {
        public string PageID { get; set; }
        public string FeedChannelID { get; set; }
        public string PageFeedID { get; set; }
    }
    public class gvGroups
    {
        public string CommunityGroupID { get; set; }
        public string FeedChannelID { get; set; }
        public string LocationFeedID { get; set; }
    }
    public class gvWorkTeams
    {
        public string WorkteamID { get; set; }
        public string FeedChannelID { get; set; }

    }
    public class gvActivity
    {
        public string FeedID { get; set; }
        public string ActivityID { get; set; }

    }
 public class ACHeads
{
public string AccountHeadNumber        { get; set; }
public string ReturnCode               { get; set; }
public string EntityFeedChannelID      { get; set; }
public string AccountHeadDescription   { get; set; }
public string AccountHeadDigits        { get; set; }
public string ControlAccount           { get; set; }
public string AccountGroupNumber       { get; set; }
public string AccountHeadPic           { get; set; }
public string AccountGroupTypeNumber   { get; set; }
public string ReconcileTransactions    { get; set; }
public string BankCode                 { get; set; }
public string BankAccountNumber        { get; set; }
public string EntityFeedchannelID      { get; set; }
public string AccountGroupDescription  { get; set; }
public string AccountGroupDigits       { get; set; }
public string AccountGroupPic          { get; set; }
public string AccountHeadPicImage      { get; set; }
public List<ACHeads> AC_Head_Lsit { get; set; }
    }

    public class IGroups
    {
         
        public string    EntityFeedChannelID        { get; set; }
        public string    ItemGroupTypeID            { get; set; }
        public string   ItemGroupDescrption         { get; set; }
        public string   ItemGroupDigits             { get; set; }
        public string   ItemGroupNumber             { get; set; }
        public string   ItemGroupPic                { get; set; }
        public string   MesurementUnitID            { get; set; }
        public string   AlternativeUnitID           { get; set; }
        public string   HarmonicCode                { get; set; }
        public string   MesurementUnit              { get; set; }
        public string   AlternativeUnit             { get; set; }
        public string   ItemGroupType               { get; set; }
        public string   Setdescription              { get; set; }
        public string   DimensionSetID              { get; set; }
        public string   ItemInventoryCostingMethod  { get; set; }
        public string   ItemInventoryCostingMethodID{ get; set; }
        public string   DimensionPresetWiseCosting  { get; set; }
        public string   WarehouseWiseCosting        { get; set; }
        public List<IGroups> _item_groups { get; set; }               
}


    public class GvTransaction
    {

        public string EntityFeedChannelID { get; set; }
        public string UniversalTransactionID { get; set; }
        public string TransactionDateTIme { get; set; }
        public string TransactionTypeID { get; set; }
        public string TransacionSeriesVar { get; set; }
        public string TransactionID { get; set; }
        public string TransactionPrintID { get; set; }
        public string OriginatingUTID { get; set; }
        public string TransactionStatusID { get; set; }
        public string PresetID { get; set; }
        public string Confirmed { get; set; }
        public string PostingTypeID { get; set; }
        public string AddressID { get; set; }
        public string TransactionType { get; set; }
        public string TransactionTypeLogo { get; set; }
        public string TransactionTypeAction { get; set; }
        public string FormattedTtransactionDate { get; set; }
        public string FormatTime { get; set; }
        public string Title { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string Amount { get; set; }
        public string AmountInWords { get; set; }
        public string ReturnValue { get; set; }
        public string FeedChannelID { get; set; }
        public string LineID { get; set; }
        public string AccountHeadNumber { get; set; }
        public string Currency { get; set; }
        public string TransactionLineStatusID { get; set; }
        public string Reconciled { get; set; }
        public string RecoNote { get; set; }
        public string TaxCode { get; set; }
        public string TaxPercentage { get; set; }
        public string TaxAddressID { get; set; }
        public string TaxSectionCode { get; set; }
        public string RecoDateTime { get; set; }
        public string ItemLineID { get; set; }
        public string TaxForLineID { get; set; }
        public string AccountHeadDescription { get; set; }
        public string AccountHeadDigits { get; set; }
        public string ControlAccount { get; set; }
        public string AccountGroupNumber { get; set; }
        public string AccountHeadPic { get; set; }
        public string AccountGroupTypeNumber { get; set; }
        public string ReconcileTransactions { get; set; }
        public string BankCode { get; set; }
        public string BankAccountNumber { get; set; }
        public string AccoountOrEntity { get; set; }
        public string AccountGroupDescription { get; set; }
        public string FormattedAmount { get; set; }
        public string FormatAmount { get; set; }
        public string FAmount { get; set; }
        public string Direction { get; set; }
        public string Directions { get; set; }
        public string FeedChannel_ID { get; set; }
        public string ProfilePic { get; set; }
        public string NotesID { get; set; }
        public string Notes { get; set; }
        public string NotesbyFeedChannelID { get; set; }
        public string NotesDateTime { get; set; }
        public string FormatNotesDateTime { get; set; }
        public string GSTComponentType { get; set; }
        public string TransactionValue { get; set; }
        public string TaxAmount { get; set; }
        public string FormatTaxAmount { get; set; }
        public string FormatedTaxAmount { get; set; }
        public string AmountDirection { get; set; }
        public string ResponseStatus { get; set; }
        public string WarehouseAddressID { get; set; }
        public string EntitySetID { get; set; }
        public string ItemNumber { get; set; }
        public string ItemDimensionPresetID { get; set; }
        public string Q { get; set; }
        public string Rate { get; set; }
        public string BatchID { get; set; }
        public string SerialID { get; set; }
        public string Cost { get; set; }
        public string UnitID { get; set; }
        public string AlternateUnitID { get; set; }
        public string AlternateQ { get; set; }
        public string ProductionValueShare { get; set; }
        public string ItemShortName { get; set; }
        public string ItemDescription { get; set; }
        public string ItemDigits { get; set; }
         public string ItemGroupNumber { get; set; }
        public string ItemGroupTypeNumber { get; set; }
        public string ItemWt { get; set; }
        public string ItemWtUnit { get; set; }
        public string ItemLength { get; set; }
        public string ItemBreadth { get; set; }
        public string ItemHeight { get; set; }
        public string ItemLengthUnit { get; set; }
        public string LinkedtoStockUnitID { get; set; }
        public string FeedID { get; set; }
        public string BatchNoSeriesResetsat { get; set; }
        public string BatchNoSeries { get; set; }
        public string SerialNoSeriesResetsat { get; set; }
        public string SerialNoSeries { get; set; }
        public string ItemGroupDescrption { get; set; }
        public string ItemGroupDigits { get; set; }
        public string ItemGroupPic { get; set; }
        public string MesurementUnitID { get; set; }
        public string HarmonicCode { get; set; }
        public string DimensionSetID { get; set; }
        public string fq { get; set; }
        public string frate { get; set; }
        public string famount { get; set; }
        public string FBatchManufacturingDateTime { get; set; }
        public string FBatchExpiryDateTime { get; set; }
        public string ItemUnit { get; set; }
        public List<GvTransaction> _Transaction_Header_Lines { get; set; }
        public List<GvTransaction> _Transaction_Details_Lines { get; set; }
        public List<GvTransaction> _Transaction_Entity_Details { get; set; }
        public List<GvTransaction> _Transaction_Gst_Lines { get; set; }
        public List<GvTransaction> _Transaction_Notes { get; set; }
        public List<GvTransaction> _Transaction_Item_Lines { get; set; }
    }


    public class GvTransaction_Inventory
    {
        public string ResponseStatus { get; set; }

        public string ReturnValue { get; set; }
        public string EntityFeedChannelID { get; set; }
        public string UniversalTransactionID { get; set; }
        public string WarehouseAddressID { get; set; }
        public string EntitySetID { get; set; }
        public string ItemLineID { get; set; }
        public string ItemNumber { get; set; }
        public string ItemDimensionPresetID { get; set; }
         public string Currency { get; set; }
        public string Q { get; set; }
        public string Rate { get; set; }
        public string Amount { get; set; }
        public string BatchNumber { get; set; }
        public string SerialNumber { get; set; }
        public string Cost { get; set; }
        public string WarehouseBinID { get; set; }
        public string ItemShortName { get; set; }
        public string ItemDescription { get; set; }
        public string ItemDigits { get; set; }
        public string ItemGroupNumber { get; set; }
        public string ItemGroupTypeNumber { get; set; }
        public string ItemWt { get; set; }
        public string ItemWtUnit { get; set; }
        public string ItemLength { get; set; }
        public string ItemBreadth { get; set; }
        public string ItemHeight { get; set; }
        public string ItemLengthUnit { get; set; }
        public string LinkedtoStockUnitID { get; set; }
        public string FeedID { get; set; }
        public string DimensionSetID { get; set; }
        public string PresetID { get; set; }
        public string DimensionID { get; set; }
        public string DimensionValueID { get; set; }
        public string TransactionTypeID { get; set; }
        public string SetDescription { get; set; }
        public string ValueID { get; set; }
        public string Value { get; set; }
        public string ParentValueID { get; set; }
        public string FQ { get; set; }
        public string FRate { get; set; }
        public string FAmount { get; set; }
        public string fCurrency { get; set; }
        public string LineID { get; set; }
        public string AccountHeadNumber { get; set; }
        public string AccountHeadDescription { get; set; }
        public string FormattedAmount { get; set; }
        public string Direction { get; set; }
        public string Directions { get; set; }
        public string FormatAmount { get; set; }
        public string CountryID { get; set; }
        public string StateShortCode { get; set; }
        public string TaxCode { get; set; }
        public string TaxSectionCode { get; set; }
        public string GSTComponentType { get; set; }
        public string ShortName { get; set; }
        public string HarmonicID { get; set; }
        public string AccountHeadnumber { get; set; }
        public string Percentage { get; set; }
        public string AccountGroupDescription { get; set; }
        public string Culture { get; set; }
        public string TaxAddToLineNo { get; set; }
        public string FormattedAmountDirection { get; set; }

        public List<GvTransaction_Inventory> _Inventory_Lines { get; set; }
        public List<GvTransaction_Inventory> _Inventory_Dimension_Lines { get; set; }

        public List<GvTransaction_Inventory> _Inventory_Gst_Header_Lines { get; set; }

        public List<GvTransaction_Inventory> _Inventory_Gst_Details_Lines { get; set; }
    }


        public class IGroupsType
    {
     public string EntityFeedChannelID { get; set; }
        public string ItemGroupType { get; set; }
        public string ItemGroupTypeNumber { get; set; }
        public string ItemGroupTypeDigits { get; set; }
        public string RequireWarehouse { get; set; }
        public string ConsumptionPosting { get; set; }
        public string EntitySetID { get; set; }
        public string EntitySetName { get; set; }       
        public List<IGroupsType> _ItemGroupTypes { get; set; }
    }
    public class gvItems
    {
                         public string    EntityFeedChannelID      { get; set; }  
                         public string    ItemShortName            { get; set; }  
                         public string    ItemDescription          { get; set; }  
                         public string    ItemDigits               { get; set; }  
                         public string    ItemNumber               { get; set; }  
                         public string    ItemGroupNumber          { get; set; }  
                         public string    ItemGroupTypeNumber      { get; set; }  
                         public string    ItemWt                   { get; set; }  
                         public string    ItemWtUnit               { get; set; }  
                         public string    ItemLength               { get; set; }  
                         public string    ItemBreadth              { get; set; }  
                         public string    ItemHeight               { get; set; }  
                         public string    ItemLengthUnit           { get; set; }  
                         public string    LinkedtoStockUnitID      { get; set; }  
                         public string    FeedID                   { get; set; }  
                         public string    ItemGroupDescrption      { get; set; }  
                         public string    ItemGroupType            { get; set; }  
                         public string    EntitySetID              { get; set; }  
                         public string    ItemQUnitName            { get; set; }  
                         public string    ItemWtUnitName           { get; set; }  
                         public string    ItemLengthUnitName       { get; set; }  
                         public string    SetDescription           { get; set; }  
                         public string    StockUnitName            { get; set; }  
                         public string    TotalPrice               { get; set; }  
                         public string    Currency                 { get; set; }  
                         public string    ItemQuantityUnitName     { get; set; }  
                         public string    QuantityUnitID           { get; set; }  
                         public string DimensionSetID              { get; set; }
        public List<gvItems> _item_groups { get; set; }
    }
    public class ReassignProjects
    {
        public int Project_id { get; set; }
        public string Project_name { get; set; }
    }

}