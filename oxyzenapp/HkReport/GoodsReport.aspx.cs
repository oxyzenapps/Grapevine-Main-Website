using Microsoft.Reporting.WebForms;
using OxyzenHomes;
using OxyzenHomes.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace oxyzenapp.HkReport
{
    public partial class GoodsReport : System.Web.UI.Page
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
            double TotalTaxAmount = 0;
            string  TotalAmount = "";
            double AmountDirections = 0;
            double TotalTaxPercentage = 0;
            string LoginFeedChannelID = "0";
            string EntityFromFeedChannelID = "";
            string ToFeedChannelID = "";
            int LineNo = 0;
            int TotalInQty = 0;
            int TotalOutQty = 0;
            double TotalInAmount = 0;
            double TotalOutAMount = 0;
            List<VaucherPrint> hk_transactions = new List<VaucherPrint>();
            List<VaucherPrint> hk_transaction_ledger = new List<VaucherPrint>();
            List<VaucherPrint> PaymentTermsDetailsLines = new List<VaucherPrint>();
            List<VaucherPrint> DimensionValues = new List<VaucherPrint>();
            List<VaucherPrint> PaymentDetails = new List<VaucherPrint>();
            List<VaucherPrint> DimensionLines = new List<VaucherPrint>();
            string TransactionPrintID = "";
            string TransactionType = "";
            string FormattedTtransactionDate = "";
            string FormatTime = "";
            string Mobile = "";
            string Email = "";
            string FromAdressString = "";
            string FeedChannelTitle = "";
            string ToAddress = "";
            string FromAddarCard = "";
            string ToAdharCard = "";
            string FromPancard = "";
            string ToPancard = "";
            string EntityFeedChannel = "";
            string TAmountInWords = "";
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
                        TAmountInWords = transac.Tables[0].Rows[i]["AmountInWords"].ToString();
                        FromAdressString = Get_String_Address_Print(EntityFeedChannelID, AddressID, "AddressString");
                        TransactionTypeID = transac.Tables[0].Rows[i]["TransactionTypeID"].ToString();
                        TotalAmount = transac.Tables[0].Rows[i]["Amount"].ToString();                        
                    }
                }
                if (transac.Tables[2].Rows.Count > 0)
                {
                    for (int i = 0; i < transac.Tables[2].Rows.Count; i++)
                    {

                        FeedChannelTitle = transac.Tables[2].Rows[i]["Title"].ToString();
                        ToAddress = Get_String_Address_Print(transac.Tables[2].Rows[i]["FeedChannelID"].ToString(), transac.Tables[1].Rows[0]["TaxAddressID"].ToString(), "AddressString");
                        EntityFromFeedChannelID = transac.Tables[2].Rows[i]["EntityFeedChannelID"].ToString();
                        ToFeedChannelID = transac.Tables[2].Rows[i]["FeedChannelID"].ToString();
                    }
                }
            }
            DataSet tax1 = con.GetRecordWithDataset("select * from glivebooks.dbo.crm_feed_Get_FeedChannel_registrations ('" + EntityFromFeedChannelID + "','0')");
            if (tax1.Tables.Count > 0)
            {
                if (tax1.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < tax1.Tables[0].Rows.Count; i++)
                    {
                        if (tax1.Tables[0].Rows[i]["ShortName"].ToString() == "AADHAR")
                        {
                            FromAddarCard = tax1.Tables[0].Rows[i]["ID_number"].ToString();
                        }
                        else if (tax1.Tables[0].Rows[i]["ShortName"].ToString() == "PAN")
                        {
                            FromPancard = tax1.Tables[0].Rows[i]["ID_number"].ToString();
                        }
                    }
                }
            }
            DataSet tax2 = con.GetRecordWithDataset("select * from glivebooks.dbo.crm_feed_Get_FeedChannel_registrations ('" + ToFeedChannelID + "','0')");
            if (tax2.Tables.Count > 0)
            {
                if (tax2.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < tax2.Tables[0].Rows.Count; i++)
                    {

                        if (tax2.Tables[0].Rows[i]["ShortName"].ToString() == "AADHAR")
                        {
                            ToAdharCard = tax2.Tables[0].Rows[i]["ID_number"].ToString();
                        }
                        else if (tax2.Tables[0].Rows[i]["ShortName"].ToString() == "PAN")
                        {
                            ToPancard = tax2.Tables[0].Rows[i]["ID_number"].ToString();
                        }
                    }
                }
            }
            DataSet Balance = con.GetRecordWithDataset("SELECT  ode.dbo.n_Convert_NumToWords('" + TotalTaxAmount + "', 'Y')");
            DataSet itemlines = con.GetRecordWithDataset("declare @ReturnValue int =0 exec glivebooks.[dbo].[crm_insert_feed_hk_inventorty_transactions] @Action='Get',@EntityFeedChannelID='" + EntityFeedChannelID + "',@UniversalTransactionID='" + UniversalTransactionID + "',@TransactionTypeID='" + TransactionTypeID + "',@TransactionDateTime='',@EntitySetID='0',@ItemNumber='',@WarehouseAddressID='" + AddressID + "',@PresetID='0',@BatchID='',@SerialID='',@WareHouseBinID='0',@Q='0',@Currency='INR',@Amount='0',@EntityCountryCode='0',@EntityStateCode='0',@FeedChannelStateCode='0',@Import='',@DimensionSetID='0',@DimensionID='0',@DimensionValueID='0',@ItemNumberAmountString='',@ItemNumberPresetIDWareHouseIDQuantityString='',@UnitID='',@ReturnValue= @ReturnValue select @ReturnValue as ReturnValue");
            if (itemlines.Tables.Count > 0)
            {
                if (itemlines.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < itemlines.Tables[0].Rows.Count; i++)
                    {
                        LineNo = LineNo + 1;
                        hk_transaction_ledger.Add(new VaucherPrint()
                        {
                            LineID = "",
                            Currency = "",
                            Amount = "",
                            TaxCode = itemlines.Tables[0].Rows[i]["ItemShortName"].ToString(),
                            TaxSectionCode = itemlines.Tables[0].Rows[i]["HarmonicCode"].ToString(),
                            TaxPercentage ="",
                            AccountHeadDescription = "",
                            AccountGroupDescription = "",
                            FormattedAmount = "",
                            FormatAmount = itemlines.Tables[0].Rows[i]["famount"].ToString(),
                            FAmount = 0,
                            Direction = "",
                            Directions ="",
                            LineNo = LineNo,
                            fq = itemlines.Tables[0].Rows[i]["fq"].ToString(),
                            frate = itemlines.Tables[0].Rows[i]["frate"].ToString(),
                            TransactionPrintID = TransactionPrintID,
                            TransactionType = TransactionType,
                            FormattedTtransactionDate = FormattedTtransactionDate,
                            FormatTime = FormatTime,
                            Mobile = Mobile,
                            Email = Email,
                            AmountInWords = TAmountInWords,
                            FromAdressString = FromAdressString,
                            FeedChannelTitle = EntityFeedChannel,
                            ToAddress = ToAddress,
                            FromAddarCard = FromAddarCard,
                            ToAdharCard = ToAdharCard,
                            FromPancard = FromPancard,
                            ToPancard = ToPancard,
                            Title = FeedChannelTitle,
                            TAmountInWords = "",
                            TotalAmount = TotalAmount,
                            TransactionTypeID=TransactionTypeID
                        });
                        if (int.Parse(itemlines.Tables[0].Rows[i]["Q"].ToString()) > 0)
                        {
                            TotalInQty = TotalInQty + int.Parse(itemlines.Tables[0].Rows[i]["AlternateQ"].ToString()) * int.Parse(itemlines.Tables[0].Rows[i]["FMultiplier"].ToString());
                            TotalInAmount = TotalInAmount + double.Parse(itemlines.Tables[0].Rows[i]["Amount"].ToString());
                        }
                        else
                        {
                            TotalOutQty = TotalOutQty + int.Parse(itemlines.Tables[0].Rows[i]["AlternateQ"].ToString()) * int.Parse(itemlines.Tables[0].Rows[i]["FMultiplier"].ToString());
                            TotalOutAMount = TotalOutAMount + double.Parse(itemlines.Tables[0].Rows[i]["Amount"].ToString());
                        }
                    }
                }
                if (itemlines.Tables[1].Rows.Count > 0)
                {
                    for (int i = 0; i < itemlines.Tables[1].Rows.Count; i++)
                    {
                        DimensionLines.Add(new VaucherPrint()
                        {
                            EntityFeedChannelID = itemlines.Tables[1].Rows[i]["EntityFeedChannelID"].ToString(),
                            DimensionSetID = itemlines.Tables[1].Rows[i]["DimensionSetID"].ToString(),
                            PresetID = itemlines.Tables[1].Rows[i]["PresetID"].ToString(),
                            DimensionID = itemlines.Tables[1].Rows[i]["DimensionID"].ToString(),
                            DimensionValueID = itemlines.Tables[1].Rows[i]["DimensionValueID"].ToString(),
                            UniversalTransactionID = itemlines.Tables[1].Rows[i]["UniversalTransactionID"].ToString(),
                            WarehouseAddressID = itemlines.Tables[1].Rows[i]["WarehouseAddressID"].ToString(),
                            ItemNumber = itemlines.Tables[1].Rows[i]["ItemNumber"].ToString(),
                            ItemDimensionPresetID = itemlines.Tables[1].Rows[i]["ItemDimensionPresetID"].ToString(),
                            Q = int.Parse(itemlines.Tables[1].Rows[i]["Q"].ToString()),
                            Rate = double.Parse(itemlines.Tables[1].Rows[i]["Rate"].ToString()).ToString("0.00"),
                            Amount = double.Parse(itemlines.Tables[1].Rows[i]["Amount"].ToString()).ToString("0.00"),
                            BatchNumber = itemlines.Tables[1].Rows[i]["BatchNumber"].ToString(),
                            SerialNumber = itemlines.Tables[1].Rows[i]["SerialNumber"].ToString(),
                            Cost = itemlines.Tables[1].Rows[i]["Cost"].ToString(),
                            WarehouseBinID = itemlines.Tables[1].Rows[i]["WarehouseBinID"].ToString(),
                            TransactionTypeID = itemlines.Tables[1].Rows[i]["TransactionTypeID"].ToString(),
                            SetDescription = itemlines.Tables[1].Rows[i]["SetDescription"].ToString(),
                            DimensionDescription = itemlines.Tables[1].Rows[i]["DimensionDescription"].ToString(),
                            DimensionValue = itemlines.Tables[1].Rows[i]["DimensionValue"].ToString(),
                        });
                    }
                }
                TotalTaxAmount = TotalTaxAmount * AmountDirections;
                TotalTaxPercentage = TotalTaxPercentage * AmountDirections;
            }

            if (transac.Tables.Count > 0)
            {

                if (transac.Tables[1].Rows.Count > 0)
                {
                        LineNo = 0;
                    for (int i = 0; i < transac.Tables[1].Rows.Count; i++)
                    {
                                             
                             LineNo = LineNo + 1;
                       
                                if (transac.Tables[1].Rows[i]["TaxSectionCode"].ToString() == "" || transac.Tables[1].Rows[i]["TaxSectionCode"].ToString() == null)
                                {

                                }
                                else
                                {

                                    hk_transaction_ledger.Add(new VaucherPrint()
                                    {
                                        LineID = transac.Tables[1].Rows[i]["LineID"].ToString(),
                                        Currency = transac.Tables[1].Rows[i]["Currency"].ToString(),
                                        Amount = transac.Tables[1].Rows[i]["Amount"].ToString(),
                                        TaxCode = transac.Tables[1].Rows[i]["TaxCode"].ToString(),
                                        TaxSectionCode = transac.Tables[1].Rows[i]["TaxSectionCode"].ToString(),
                                        TaxPercentage = transac.Tables[1].Rows[i]["TaxPercentage"].ToString() + " " + "%",
                                        AccountHeadDescription = transac.Tables[1].Rows[i]["AccountHeadDescription"].ToString(),
                                        AccountGroupDescription = transac.Tables[1].Rows[i]["AccountGroupDescription"].ToString(),
                                        FormattedAmount = transac.Tables[1].Rows[i]["FormattedAmount"].ToString(),
                                        FormatAmount = transac.Tables[1].Rows[i]["FormatAmount"].ToString(),
                                        FAmount = double.Parse(transac.Tables[1].Rows[i]["Amount"].ToString()) * -1,
                                        Direction = transac.Tables[1].Rows[i]["Direction"].ToString(),
                                        Directions = transac.Tables[1].Rows[i]["Directions"].ToString(),
                                        LineNo = 0,
                                        fq = "",
                                        frate = "",
                                        TransactionPrintID = TransactionPrintID,
                                        TransactionType = TransactionType,
                                        FormattedTtransactionDate = FormattedTtransactionDate,
                                        FormatTime = FormatTime,
                                        Mobile = Mobile,
                                        Email = Email,
                                        AmountInWords = TAmountInWords,
                                        FromAdressString = FromAdressString,
                                        FeedChannelTitle = EntityFeedChannel,
                                        ToAddress = ToAddress,
                                        FromAddarCard = FromAddarCard,
                                        ToAdharCard = ToAdharCard,
                                        FromPancard = FromPancard,
                                        ToPancard = ToPancard,
                                        Title = FeedChannelTitle,
                                        TAmountInWords = "",
                                        TotalAmount = TotalAmount,
                                        TransactionTypeID = TransactionTypeID
                                    });
                                }
                     
                        
                    }
                }            
                if (transac.Tables[7].Rows.Count > 0)
                {
                    for (int i = 0; i < transac.Tables[7].Rows.Count; i++)
                    {
                        DimensionValues.Add(new VaucherPrint()
                        {
                            EntityFeedChannelID = transac.Tables[7].Rows[i]["EntityFeedChannelID"].ToString(),
                            DimensionSetID = transac.Tables[7].Rows[i]["DimensionSetID"].ToString(),
                            PresetID = transac.Tables[7].Rows[i]["PresetID"].ToString(),
                            DimensionID = transac.Tables[7].Rows[i]["DimensionID"].ToString(),
                            DimensionValueID = transac.Tables[7].Rows[i]["DimensionValueID"].ToString(),
                            UniversalTransactionID = transac.Tables[7].Rows[i]["UniversalTransactionID"].ToString(),
                            SetDescription = transac.Tables[7].Rows[i]["SetDescription"].ToString(),
                            DimensionDescription = transac.Tables[7].Rows[i]["DimensionDescription"].ToString(),
                            DimensionValue = transac.Tables[7].Rows[i]["DimensionValue"].ToString(),
                            TransactionTypeID = transac.Tables[7].Rows[i]["TransactionTypeID"].ToString(),

                        });
                    }
                }
                if (transac.Tables[8].Rows.Count > 0)
                {
                    for (int i = 0; i < transac.Tables[8].Rows.Count; i++)
                    {
                        PaymentDetails.Add(new VaucherPrint()
                        {
                            EntityFeedChannelID = transac.Tables[8].Rows[i]["EntityFeedChannelID"].ToString(),
                            UniversalTransactionID = transac.Tables[8].Rows[i]["UniversalTransactionID"].ToString(),
                            LineID = transac.Tables[8].Rows[i]["LineID"].ToString(),
                            PaymentInstrumentChannelID = transac.Tables[8].Rows[i]["PaymentInstrumentChannelID"].ToString(),
                            InstrumentAcquirerID = transac.Tables[8].Rows[i]["InstrumentAcquirerID"].ToString(),
                            InstrumentID = transac.Tables[8].Rows[i]["InstrumentID"].ToString(),
                            InstrumentDate = transac.Tables[8].Rows[i]["InstrumentDate"].ToString(),
                            PaymentStatusID = transac.Tables[8].Rows[i]["PaymentStatusID"].ToString(),
                            Notes = transac.Tables[8].Rows[i]["Notes"].ToString(),
                            BANK = transac.Tables[8].Rows[i]["BANK"].ToString(),
                            IFSC = transac.Tables[8].Rows[i]["IFSC"].ToString(),
                            PaymentStatus = transac.Tables[8].Rows[i]["PaymentStatus"].ToString(),
                            BRANCH = transac.Tables[8].Rows[i]["BRANCH"].ToString(),
                            FormattedTtransactionDate = transac.Tables[8].Rows[i]["FormattedTtransactionDate"].ToString(),
                            PaymentChannel = transac.Tables[8].Rows[i]["PaymentChannel"].ToString(),
                        });
                    }
                }              
                if (transac.Tables[12].Rows.Count > 0)
                {
                    for (int i = 0; i < transac.Tables[12].Rows.Count; i++)
                    {
                        hk_transactions.Add(new VaucherPrint()
                        {
                            UniversalTransactionID = transac.Tables[12].Rows[i]["UniversalTransactionID"].ToString(),
                            OrderNo = transac.Tables[12].Rows[i]["OrderNo"].ToString(),
                            OrderDateTime = transac.Tables[12].Rows[i]["OrderDateTime"].ToString(),
                            PaymentBankAccountNumber = transac.Tables[12].Rows[i]["PaymentBankAccountNumber"].ToString(),
                            DeliveryNoteNo = transac.Tables[12].Rows[i]["DeliveryNoteNo"].ToString(),
                            DeliveryDateTime = transac.Tables[12].Rows[i]["DeliveryDateTime"].ToString(),
                            PartyReferences = transac.Tables[12].Rows[i]["PartyReferences"].ToString(),
                            OtherReferences = transac.Tables[12].Rows[i]["OtherReferences"].ToString(),
                            DispatchDocumentNo = transac.Tables[12].Rows[i]["DispatchDocumentNo"].ToString(),
                            DispatchThrough = transac.Tables[12].Rows[i]["DispatchThrough"].ToString(),
                            PaymentTermName = transac.Tables[12].Rows[i]["PaymentTerms"].ToString(),
                            PaymentChannel = transac.Tables[12].Rows[i]["PaymentChannel"].ToString(),
                            FormatOrderDateTime = transac.Tables[12].Rows[i]["FormatOrderDateTime"].ToString(),
                            FormatDeliveryDateTime = transac.Tables[12].Rows[i]["FormatDeliveryDateTime"].ToString(),
                            locality_name = transac.Tables[12].Rows[i]["locality_name"].ToString(),
                            TermsofDelivery = transac.Tables[12].Rows[i]["TermsofDelivery"].ToString(),
                            AccountHeadDescription = transac.Tables[12].Rows[i]["AccountHeadDescription"].ToString(),
                            BankCode = transac.Tables[12].Rows[i]["BankCode"].ToString(),
                            BankAccountNumber = transac.Tables[12].Rows[i]["BankAccountNumber"].ToString(),
                        });
                    }

                }
            }
            DataSet p_d_lines = con.GetRecordWithDataset("exec glivebooks.[dbo].[crm_insert_feed_hk_transaction] @Action='Get Due Date',@LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@TransactionTypeID='" + TransactionTypeID + "',@InterCompanyUniversalTransactionID='" + InterCompanyUniversalTransactionID + "',@TransactionDateTime='" + TransactionDateTime + "',@LineID='" + LineID + "',@AccountHeadNumber='" + AccountHeadNumber + "',@FeedChannelID='" + FeedChannelID + "',@Currency='" + Currency + "',@Amount='0',@UniversalTransactionID='" + UniversalTransactionID + "',@NotesID='0',@Notes='',@DueDate=''");
            if (p_d_lines.Tables.Count > 0)
            {
                if (p_d_lines.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < p_d_lines.Tables[0].Rows.Count; i++)
                    {
                        PaymentTermsDetailsLines.Add(new VaucherPrint()
                        {
                            FormattedDueDate = p_d_lines.Tables[0].Rows[i]["FormattedDueDate"].ToString(),
                            FormattedAmount = p_d_lines.Tables[0].Rows[i]["FormattedAmount"].ToString(),
                            FormattedSettledAmount = p_d_lines.Tables[0].Rows[i]["FormattedSettledAmount"].ToString(),
                            FormattedBalanceAmount = p_d_lines.Tables[0].Rows[i]["FormattedBalanceAmount"].ToString(),
                            FormatAmount = p_d_lines.Tables[0].Rows[i]["FormatAmount"].ToString(),
                            overdue = p_d_lines.Tables[0].Rows[i]["overdue"].ToString(),
                        });
                    }
                }
            }
            ReportViewer1.LocalReport.ReportPath = Server.MapPath("GoodsReceiptandDelivery.rdlc");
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
        protected string Get_String_Address_Print(string EntityFeedChannelID = "", string ContactAddressID = "", string Type = "FullAddress")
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

                                    AddressString = AddressString + Entri.Tables[0].Rows[i]["FlatUnitNo"].ToString() + ",";

                                }
                                if (Entri.Tables[0].Rows[i]["BuildingName"].ToString() == null || Entri.Tables[0].Rows[i]["BuildingName"].ToString() == "" || Entri.Tables[0].Rows[i]["BuildingName"].ToString() == " ")
                                {

                                }
                                else
                                {
                                    AddressString = AddressString + Entri.Tables[0].Rows[i]["BuildingName"].ToString() + ",";
                                }
                                if (Entri.Tables[0].Rows[i]["AddressLine1"].ToString() == null || Entri.Tables[0].Rows[i]["AddressLine1"].ToString() == "" || Entri.Tables[0].Rows[i]["AddressLine1"].ToString() == " ")
                                {

                                }
                                else
                                {
                                    AddressString = AddressString + Entri.Tables[0].Rows[i]["AddressLine1"].ToString() + ",";
                                }
                                if (Entri.Tables[0].Rows[i]["AddressLine2"].ToString() == null || Entri.Tables[0].Rows[i]["AddressLine2"].ToString() == "" || Entri.Tables[0].Rows[i]["AddressLine2"].ToString() == " ")
                                {
                                }
                                else
                                {
                                    AddressString = AddressString + Entri.Tables[0].Rows[i]["AddressLine2"].ToString() + ",";
                                }

                                if (Entri.Tables[0].Rows[i]["Locality"].ToString() == null || Entri.Tables[0].Rows[i]["Locality"].ToString() == "" || Entri.Tables[0].Rows[i]["Locality"].ToString() == " ")
                                {
                                }
                                else
                                {
                                    AddressString = AddressString + Entri.Tables[0].Rows[i]["Locality"].ToString() + ",";
                                }
                                if (Entri.Tables[0].Rows[i]["Landmark1"].ToString() == null || Entri.Tables[0].Rows[i]["Landmark1"].ToString() == "" || Entri.Tables[0].Rows[i]["Landmark1"].ToString() == " ")
                                {
                                }
                                else
                                {
                                    AddressString = AddressString + Entri.Tables[0].Rows[i]["Landmark1"].ToString() + ",";
                                }
                                if (Entri.Tables[0].Rows[i]["Landmark2"].ToString() == null || Entri.Tables[0].Rows[i]["Landmark2"].ToString() == "" || Entri.Tables[0].Rows[i]["Landmark2"].ToString() == " ")
                                {
                                }
                                else
                                {
                                    AddressString = AddressString + Entri.Tables[0].Rows[i]["Landmark2"].ToString() + ",";
                                }

                                if (Entri.Tables[0].Rows[i]["PinCode"].ToString() == null || Entri.Tables[0].Rows[i]["PinCode"].ToString() == "" || Entri.Tables[0].Rows[i]["PinCode"].ToString() == " ")
                                {
                                }
                                else
                                {
                                    AddressString = AddressString + Entri.Tables[0].Rows[i]["PinCode"].ToString() + ",";
                                }
                                if (Entri.Tables[0].Rows[i]["City"].ToString() == null || Entri.Tables[0].Rows[i]["City"].ToString() == "" || Entri.Tables[0].Rows[i]["City"].ToString() == " ")
                                {

                                }
                                else
                                {
                                    AddressString = AddressString + Entri.Tables[0].Rows[i]["City"].ToString() + ",";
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

                    }
                }
            }
            return AddressString;
        }
        public string Get_crm_get_feed_hk_account_head_balance(string EntityFeedChannelID = "0", string AccountHeadNumber = "", string FeedChannelID = "", string PostingTypeID = "0", string AddressID = "0")
        {
            string LoginFeedChannelID = EntityFeedChannelID;
            string FormattedClosingBalance = "0.00";
            List<HisabKitabTransactions> BalanceList = new List<HisabKitabTransactions>();

            DataSet Balance = con.GetRecordWithDataset("exec glivebooks.[dbo].[crm_get_feed_hk_balances] @LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@IncludeGroupBalance='1',@ExcludeZeroBalances='0',@AccountGroupTypeNumber='',@AccountGroupNumber='',@AccountHeadNumber='" + AccountHeadNumber + "',@FeedChannelID='" + FeedChannelID + "',@FromDate='',@ToDate='',@PostingTypeID='" + PostingTypeID + "',@AddressID='" + AddressID + "'");
            if (Balance.Tables.Count > 0)
            {
                if (Balance.Tables[0].Rows.Count == 1)
                {
                    for (int i = 0; i < Balance.Tables[0].Rows.Count; i++)
                    {
                        FormattedClosingBalance = Balance.Tables[0].Rows[i]["FormattedClosingBalance"].ToString();
                    }
                }
            }
            return FormattedClosingBalance;
        }

    }
}