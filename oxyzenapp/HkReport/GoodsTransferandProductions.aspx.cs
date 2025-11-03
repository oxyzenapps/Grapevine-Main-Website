using Microsoft.Reporting.WebForms;
using OxyzenHomes;
using OxyzenHomes.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace oxyzenapp.HkReport
{
    public partial class GoodsTransferandProductions : System.Web.UI.Page
    {
        private ConnnectionMaster con = new ConnnectionMaster();
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                string EntityFeedChannelID = HttpContext.Current.Request.QueryString.Get("EntityFeedChannelID");
                string TransactionTypeID = HttpContext.Current.Request.QueryString.Get("TransactionTypeID");
                string InterCompanyUniversalTransactionID = HttpContext.Current.Request.QueryString.Get("InterCompanyUniversalTransactionID");
                string TransactionDateTime = HttpContext.Current.Request.QueryString.Get("TransactionDateTime");
                string AccountHeadNumber = HttpContext.Current.Request.QueryString.Get("AccountHeadNumber");
                string FeedChannelID = HttpContext.Current.Request.QueryString.Get("FeedChannelID");
                string LineID = HttpContext.Current.Request.QueryString.Get("LineID");
                string Currency = HttpContext.Current.Request.QueryString.Get("Currency");
                string UniversalTransactionID = HttpContext.Current.Request.QueryString.Get("UniversalTransactionID");
                string PostingTypeID = HttpContext.Current.Request.QueryString.Get("PostingTypeID");
                string AddressID = HttpContext.Current.Request.QueryString.Get("AddressID");
                string Showstatus = "1";
                get_crm_insert_feed_hk_transaction(EntityFeedChannelID, TransactionTypeID, InterCompanyUniversalTransactionID, TransactionDateTime, LineID, AccountHeadNumber, FeedChannelID, Currency, UniversalTransactionID, PostingTypeID, AddressID, Showstatus);
            }
        }
        protected void get_crm_insert_feed_hk_transaction(string EntityFeedChannelID = "0", string TransactionTypeID = "", string InterCompanyUniversalTransactionID = "", string TransactionDateTime = "0", string LineID = "", string AccountHeadNumber = "", string FeedChannelID = "", string Currency = "", string UniversalTransactionID = "", string PostingTypeID = "", string AddressID = "", string Showstatus = "1")
        {
            string TotalAmount = "";
            string LoginFeedChannelID = "0";
            int LineNo = 0;
            List<VaucherPrint> hk_transaction_ledger = new List<VaucherPrint>();
            string TransactionPrintID = "";
            string TransactionType = "";
            string FormattedTtransactionDate = "";
            string FormatTime = "";
            string Mobile = "";
            string Email = "";
            string FromAdressString = "";
            string EntityFeedChannel = "";
            DataSet transac = con.GetRecordWithDataset("exec glivebooks.[dbo].[crm_insert_feed_hk_transaction] @Action='Get',@LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@TransactionTypeID='" + TransactionTypeID + "',@InterCompanyUniversalTransactionID='" + InterCompanyUniversalTransactionID + "',@TransactionDateTime='" + TransactionDateTime + "',@LineID='" + LineID + "',@AccountHeadNumber='" + AccountHeadNumber + "',@FeedChannelID='" + FeedChannelID + "',@Currency='" + Currency + "',@Amount='0',@UniversalTransactionID='" + UniversalTransactionID + "',@NotesID='0',@Notes='',@DueDate='',@PostingTypeID='" + PostingTypeID + "',@AddressID='" + AddressID + "'");
            if (transac.Tables.Count > 0)
            {
                if (transac.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < transac.Tables[0].Rows.Count; i++)
                    {
                        TransactionPrintID = transac.Tables[0].Rows[i]["TransactionPrintID"].ToString();
                        TransactionType = transac.Tables[0].Rows[i]["TransactionType"].ToString();
                        FormattedTtransactionDate = transac.Tables[0].Rows[i]["FormattedTtransactionDate"].ToString();
                        FormatTime = transac.Tables[0].Rows[i]["FormatTime"].ToString();
                        Mobile = transac.Tables[0].Rows[i]["Mobile"].ToString();
                        Email = transac.Tables[0].Rows[i]["Email"].ToString();
                        EntityFeedChannel = transac.Tables[0].Rows[i]["Title"].ToString();
                        FromAdressString = Get_String_Address(EntityFeedChannelID, AddressID, "AddressString");
                        TransactionTypeID = transac.Tables[0].Rows[i]["TransactionTypeID"].ToString();
                        TotalAmount = transac.Tables[0].Rows[i]["Amount"].ToString();
                    }
                }
            }

            DataSet itemlines = con.GetRecordWithDataset("declare @ReturnValue int =0 exec glivebooks.[dbo].[crm_insert_feed_hk_inventorty_transactions] @Action='Get',@EntityFeedChannelID='" + EntityFeedChannelID + "',@UniversalTransactionID='" + UniversalTransactionID + "',@TransactionTypeID='" + TransactionTypeID + "',@TransactionDateTime='',@EntitySetID='0',@ItemNumber='',@WarehouseAddressID='" + AddressID + "',@PresetID='0',@BatchID='',@SerialID='',@WareHouseBinID='0',@Q='0',@Currency='INR',@Amount='0',@EntityCountryCode='0',@EntityStateCode='0',@FeedChannelStateCode='0',@Import='',@DimensionSetID='0',@DimensionID='0',@DimensionValueID='0',@ItemNumberAmountString='',@ItemNumberPresetIDWareHouseIDQuantityString='',@UnitID='',@ReturnValue= @ReturnValue select @ReturnValue as ReturnValue");
            if (itemlines.Tables[0].Rows.Count > 0)
            {
                hk_transaction_ledger.Add(new VaucherPrint()
                {
                    TransactionPrintID = TransactionPrintID,
                    TransactionType = TransactionType,
                    FormattedTtransactionDate = FormattedTtransactionDate,
                    FormatTime = FormatTime,
                    Mobile = Mobile,
                    Email = Email,
                    EntityFeedChannel = EntityFeedChannel,
                    TotalAmount = TotalAmount,
                    EntityFeedChannelID = "",
                    UniversalTransactionID ="",
                    WarehouseAddressID = "",
                    ItemNumber = "",
                    Q = 0,
                    Rate = "",
                    Amount = "",
                    BatchNumber = "",
                    SerialNumber = "",
                    FBatchManufacturingDateTime = "",
                    FBatchExpiryDateTime = "",
                    Cost = "",
                    WarehouseBinID = "",
                    ItemShortName = "Source",
                    ItemDescription = "header",
                    ItemDigits = "",
                    ItemGroupNumber = "",
                    ItemGroupTypeNumber = "",
                    ItemWt = "",
                    ItemWtUnit = "",
                    ItemLength = "",
                    ItemBreadth = "",
                    ItemHeight ="",
                    ItemLengthUnit = "",
                    LineNo = 0,
                    fq = "",
                    frate = "",
                    famount = "",
                    HarmonicCode = "",
                    ItemUnit = "",
                    AlternateUnitID = "",
                    AdressString2 = "",
                    AdressString = FromAdressString
                });
                for (int i = 0; i < itemlines.Tables[0].Rows.Count; i++)
                {

                    if (int.Parse(itemlines.Tables[0].Rows[i]["Q"].ToString()) < 0) 
                    {
                        hk_transaction_ledger.Add(new VaucherPrint()
                        {
                            TransactionPrintID = TransactionPrintID,
                            TransactionType = TransactionType,
                            FormattedTtransactionDate = FormattedTtransactionDate,
                            FormatTime = FormatTime,
                            Mobile = Mobile,
                            Email = Email,
                            EntityFeedChannel = EntityFeedChannel,
                            TotalAmount = TotalAmount,
                            EntityFeedChannelID = itemlines.Tables[0].Rows[i]["EntityFeedChannelID"].ToString(),
                            UniversalTransactionID = itemlines.Tables[0].Rows[i]["UniversalTransactionID"].ToString(),
                            WarehouseAddressID = itemlines.Tables[0].Rows[i]["WarehouseAddressID"].ToString(),
                            ItemNumber = itemlines.Tables[0].Rows[i]["ItemNumber"].ToString(),
                            Q = int.Parse(itemlines.Tables[0].Rows[i]["Q"].ToString()) * int.Parse(itemlines.Tables[0].Rows[i]["FMultiplier"].ToString()),
                            Rate = itemlines.Tables[0].Rows[i]["Rate"].ToString(),
                            Amount = itemlines.Tables[0].Rows[i]["Amount"].ToString(),
                            BatchNumber = itemlines.Tables[0].Rows[i]["BatchID"].ToString(),
                            SerialNumber = itemlines.Tables[0].Rows[i]["SerialID"].ToString(),
                            FBatchManufacturingDateTime = "",
                            FBatchExpiryDateTime = "",
                            Cost = itemlines.Tables[0].Rows[i]["Cost"].ToString(),
                            WarehouseBinID = itemlines.Tables[0].Rows[i]["WarehouseBinID"].ToString(),
                            ItemShortName = itemlines.Tables[0].Rows[i]["ItemShortName"].ToString(),
                            ItemDescription = itemlines.Tables[0].Rows[i]["ItemDescription"].ToString(),
                            ItemDigits = itemlines.Tables[0].Rows[i]["ItemDigits"].ToString(),
                            ItemGroupNumber = itemlines.Tables[0].Rows[i]["ItemGroupNumber"].ToString(),
                            ItemGroupTypeNumber = itemlines.Tables[0].Rows[i]["ItemGroupTypeNumber"].ToString(),
                            ItemWt = itemlines.Tables[0].Rows[i]["ItemWt"].ToString(),
                            ItemWtUnit = itemlines.Tables[0].Rows[i]["ItemWtUnit"].ToString(),
                            ItemLength = itemlines.Tables[0].Rows[i]["ItemLength"].ToString(),
                            ItemBreadth = itemlines.Tables[0].Rows[i]["ItemBreadth"].ToString(),
                            ItemHeight = itemlines.Tables[0].Rows[i]["ItemHeight"].ToString(),
                            ItemLengthUnit = itemlines.Tables[0].Rows[i]["AlternateUnitName"].ToString(),
                            LineNo = LineNo,
                            fq = itemlines.Tables[0].Rows[i]["fq"].ToString()+" " + itemlines.Tables[0].Rows[i]["ItemUnit"].ToString(),
                            frate = itemlines.Tables[0].Rows[i]["frate"].ToString()+" / "+ itemlines.Tables[0].Rows[i]["ItemUnit"].ToString(),
                            famount = itemlines.Tables[0].Rows[i]["famount"].ToString(),
                            HarmonicCode = itemlines.Tables[0].Rows[i]["HarmonicCode"].ToString(),
                            ItemUnit = itemlines.Tables[0].Rows[i]["ItemUnit"].ToString(),
                            AlternateUnitID = itemlines.Tables[0].Rows[i]["AlternateUnitID"].ToString(),
                            AdressString2 = Get_String_Address(itemlines.Tables[0].Rows[i]["EntityFeedChannelID"].ToString(), itemlines.Tables[0].Rows[i]["WarehouseAddressID"].ToString(), "CityAddress"),
                            AdressString = FromAdressString
                        });
                    }

                    
                }
                hk_transaction_ledger.Add(new VaucherPrint()
                {
                    TransactionPrintID = TransactionPrintID,
                    TransactionType = TransactionType,
                    FormattedTtransactionDate = FormattedTtransactionDate,
                    FormatTime = FormatTime,
                    Mobile = Mobile,
                    Email = Email,
                    EntityFeedChannel = EntityFeedChannel,
                    TotalAmount = TotalAmount,
                    EntityFeedChannelID = "",
                    UniversalTransactionID = "",
                    WarehouseAddressID = "",
                    ItemNumber = "",
                    Q = 0,
                    Rate = "",
                    Amount = "",
                    BatchNumber = "",
                    SerialNumber = "",
                    FBatchManufacturingDateTime = "",
                    FBatchExpiryDateTime = "",
                    Cost = "",
                    WarehouseBinID = "",
                    ItemShortName = "Destination",
                    ItemDescription = "header",
                    ItemDigits = "",
                    ItemGroupNumber = "",
                    ItemGroupTypeNumber = "",
                    ItemWt = "",
                    ItemWtUnit = "",
                    ItemLength = "",
                    ItemBreadth = "",
                    ItemHeight = "",
                    ItemLengthUnit = "",
                    LineNo = 0,
                    fq = "",
                    frate = "",
                    famount = "",
                    HarmonicCode = "",
                    ItemUnit = "",
                    AlternateUnitID = "",
                    AdressString2 = "",
                    AdressString = FromAdressString
                });
                for (int i = 0; i < itemlines.Tables[0].Rows.Count; i++)
                {

                    if (int.Parse(itemlines.Tables[0].Rows[i]["Q"].ToString()) > 0)
                    {
                        hk_transaction_ledger.Add(new VaucherPrint()
                        {
                            TransactionPrintID = TransactionPrintID,
                            TransactionType = TransactionType,
                            FormattedTtransactionDate = FormattedTtransactionDate,
                            FormatTime = FormatTime,
                            Mobile = Mobile,
                            Email = Email,
                            EntityFeedChannel = EntityFeedChannel,
                            TotalAmount = TotalAmount,
                            EntityFeedChannelID = itemlines.Tables[0].Rows[i]["EntityFeedChannelID"].ToString(),
                            UniversalTransactionID = itemlines.Tables[0].Rows[i]["UniversalTransactionID"].ToString(),
                            WarehouseAddressID = itemlines.Tables[0].Rows[i]["WarehouseAddressID"].ToString(),
                            ItemNumber = itemlines.Tables[0].Rows[i]["ItemNumber"].ToString(),
                            Q = int.Parse(itemlines.Tables[0].Rows[i]["Q"].ToString()) * int.Parse(itemlines.Tables[0].Rows[i]["FMultiplier"].ToString()),
                            Rate = itemlines.Tables[0].Rows[i]["Rate"].ToString(),
                            Amount = itemlines.Tables[0].Rows[i]["Amount"].ToString(),
                            BatchNumber = itemlines.Tables[0].Rows[i]["BatchID"].ToString(),
                            SerialNumber = itemlines.Tables[0].Rows[i]["SerialID"].ToString(),
                            FBatchManufacturingDateTime = "",
                            FBatchExpiryDateTime = "",
                            Cost = itemlines.Tables[0].Rows[i]["Cost"].ToString(),
                            WarehouseBinID = itemlines.Tables[0].Rows[i]["WarehouseBinID"].ToString(),
                            ItemShortName = itemlines.Tables[0].Rows[i]["ItemShortName"].ToString(),
                            ItemDescription = itemlines.Tables[0].Rows[i]["ItemDescription"].ToString(),
                            ItemDigits = itemlines.Tables[0].Rows[i]["ItemDigits"].ToString(),
                            ItemGroupNumber = itemlines.Tables[0].Rows[i]["ItemGroupNumber"].ToString(),
                            ItemGroupTypeNumber = itemlines.Tables[0].Rows[i]["ItemGroupTypeNumber"].ToString(),
                            ItemWt = itemlines.Tables[0].Rows[i]["ItemWt"].ToString(),
                            ItemWtUnit = itemlines.Tables[0].Rows[i]["ItemWtUnit"].ToString(),
                            ItemLength = itemlines.Tables[0].Rows[i]["ItemLength"].ToString(),
                            ItemBreadth = itemlines.Tables[0].Rows[i]["ItemBreadth"].ToString(),
                            ItemHeight = itemlines.Tables[0].Rows[i]["ItemHeight"].ToString(),
                            ItemLengthUnit = itemlines.Tables[0].Rows[i]["AlternateUnitName"].ToString(),
                            LineNo = LineNo,
                            fq = itemlines.Tables[0].Rows[i]["fq"].ToString() + " " + itemlines.Tables[0].Rows[i]["ItemUnit"].ToString(),
                            frate = itemlines.Tables[0].Rows[i]["frate"].ToString() + " / " + itemlines.Tables[0].Rows[i]["ItemUnit"].ToString(),
                            famount = itemlines.Tables[0].Rows[i]["famount"].ToString(),
                            HarmonicCode = itemlines.Tables[0].Rows[i]["HarmonicCode"].ToString(),
                            ItemUnit = itemlines.Tables[0].Rows[i]["ItemUnit"].ToString(),
                            AlternateUnitID = itemlines.Tables[0].Rows[i]["AlternateUnitID"].ToString(),
                            AdressString2 = Get_String_Address(itemlines.Tables[0].Rows[i]["EntityFeedChannelID"].ToString(), itemlines.Tables[0].Rows[i]["WarehouseAddressID"].ToString(), "CityAddress"),
                            AdressString = FromAdressString
                        });
                    }


                }
            }        
            ReportViewer1.LocalReport.ReportPath = Server.MapPath("GoodtransferandProductions.rdlc");
            ReportDataSource datasource = new ReportDataSource("DataSet1", hk_transaction_ledger);
            ReportViewer1.LocalReport.DataSources.Clear();
            ReportViewer1.LocalReport.DataSources.Add(datasource);
        }
       
        public string FormatAmount(double Amount)
        {
            string FormatedAmount = "";
            DataTable ds = con.GetRecordWithDataTable(" select dbo.FormatAmount('" + Amount + "','en-IN')");
            if (ds.Rows.Count > 0)
            {
                for (int i = 0; i < ds.Rows.Count; i++)
                {
                    FormatedAmount = ds.Rows[0][0].ToString();
                }
            }
            return FormatedAmount;
        }




        public string Get_String_Address(string EntityFeedChannelID = "", string ContactAddressID = "", string Type = "FullAddress")
        {
            string AddressString = "";
            List<Address> AllAddress = new List<Address>();
            DataSet Entri = con.GetRecordWithDataset("select * from [dbo].[crm_feed_Get_FeedChannel_Addresses] ('" + EntityFeedChannelID + "','" + ContactAddressID + "',0)");
            if (Entri.Tables.Count > 0)
            {
                if (Entri.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < Entri.Tables[0].Rows.Count; i++)
                    {
                        if (Type == "AddressString")
                        {
                            if (ContactAddressID == "" || ContactAddressID == null || ContactAddressID == "0")
                            {
                                AddressString = "";
                            }
                            else
                            {


                                if (Entri.Tables[0].Rows[i]["FlatUnitNo"].ToString() == null || Entri.Tables[0].Rows[i]["FlatUnitNo"].ToString() == "" || Entri.Tables[0].Rows[i]["FlatUnitNo"].ToString() == " ")
                                {

                                }
                                else
                                {
                                    AddressString = AddressString + Entri.Tables[0].Rows[i]["FlatUnitNo"].ToString() + " , ";
                                }

                                if (Entri.Tables[0].Rows[i]["BuildingName"].ToString() == null || Entri.Tables[0].Rows[i]["BuildingName"].ToString() == "" || Entri.Tables[0].Rows[i]["BuildingName"].ToString() == " ")
                                {

                                }
                                else
                                {
                                    AddressString = AddressString + Entri.Tables[0].Rows[i]["BuildingName"].ToString() + " , ";
                                }
                                if (Entri.Tables[0].Rows[i]["AddressLine1"].ToString() == null || Entri.Tables[0].Rows[i]["AddressLine1"].ToString() == "" || Entri.Tables[0].Rows[i]["AddressLine1"].ToString() == " ")
                                {

                                }
                                else
                                {
                                    AddressString = AddressString + Entri.Tables[0].Rows[i]["AddressLine1"].ToString() + " , ";
                                }
                                if (Entri.Tables[0].Rows[i]["AddressLine2"].ToString() == null || Entri.Tables[0].Rows[i]["AddressLine2"].ToString() == "" || Entri.Tables[0].Rows[i]["AddressLine2"].ToString() == " ")
                                {

                                }
                                else
                                {
                                    AddressString = AddressString + Entri.Tables[0].Rows[i]["AddressLine2"].ToString() + " , ";
                                }

                                if (Entri.Tables[0].Rows[i]["Locality"].ToString() == null || Entri.Tables[0].Rows[i]["Locality"].ToString() == "" || Entri.Tables[0].Rows[i]["Locality"].ToString() == " ")
                                {

                                }
                                else
                                {
                                    AddressString = AddressString + Entri.Tables[0].Rows[i]["Locality"].ToString() + " , ";
                                }
                                if (Entri.Tables[0].Rows[i]["Landmark1"].ToString() == null || Entri.Tables[0].Rows[i]["Landmark1"].ToString() == "" || Entri.Tables[0].Rows[i]["Landmark1"].ToString() == " ")
                                {

                                }
                                else
                                {
                                    AddressString = AddressString + Entri.Tables[0].Rows[i]["Landmark1"].ToString() + " , ";
                                }
                                if (Entri.Tables[0].Rows[i]["Landmark2"].ToString() == null || Entri.Tables[0].Rows[i]["Landmark2"].ToString() == "" || Entri.Tables[0].Rows[i]["Landmark2"].ToString() == " ")
                                {

                                }
                                else
                                {
                                    AddressString = AddressString + Entri.Tables[0].Rows[i]["Landmark2"].ToString() + " , ";
                                }

                                if (Entri.Tables[0].Rows[i]["PinCode"].ToString() == null || Entri.Tables[0].Rows[i]["PinCode"].ToString() == "" || Entri.Tables[0].Rows[i]["PinCode"].ToString() == " ")
                                {

                                }
                                else
                                {
                                    AddressString = AddressString + Entri.Tables[0].Rows[i]["PinCode"].ToString() + " , ";
                                }
                                if (Entri.Tables[0].Rows[i]["City"].ToString() == null || Entri.Tables[0].Rows[i]["City"].ToString() == "" || Entri.Tables[0].Rows[i]["City"].ToString() == " ")
                                {

                                }
                                else
                                {
                                    AddressString = AddressString + Entri.Tables[0].Rows[i]["City"].ToString() + " , ";
                                }
                                if (Entri.Tables[0].Rows[i]["State_Name"].ToString() == null || Entri.Tables[0].Rows[i]["State_Name"].ToString() == "" || Entri.Tables[0].Rows[i]["State_Name"].ToString() == " ")
                                {

                                }
                                else
                                {
                                    AddressString = AddressString + Entri.Tables[0].Rows[i]["State_Name"].ToString();
                                }

                            }
                        }
                        else if (Type == "CityAddress")
                        {
                            AddressString = Entri.Tables[0].Rows[i]["City"].ToString();
                        }
                    }
                }
            }
            if (Type == "AddressString")
            {
                return AddressString;
            }
            else
            {
                return AddressString;
            }
        }


    }
}