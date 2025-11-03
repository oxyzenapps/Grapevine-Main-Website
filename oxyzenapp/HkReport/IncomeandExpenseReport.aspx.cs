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
    public partial class IncomeandExpenseReport : System.Web.UI.Page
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
            double TotalAmount = 0;
            string LoginFeedChannelID = "";
            string TransactionPrintID = "";
            string TransactionType = "";
            string FormattedTtransactionDate = "";
            string FormatTime = "";
            string Notes = "";
            string Mobile = "";
            string Email = "";
            string AmountInWords = "";
            string AdressString = "";
            string AdressString2 = "";
            int TotalRowCount = 0;
            int LineNo = 0;
            int RowNumber1 = 0;
            string AccountHeadDescription = "";
            List<VaucherPrint> hk_transaction_ledger = new List<VaucherPrint>();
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
                        Title = transac.Tables[0].Rows[i]["Title"].ToString();
                        AmountInWords = transac.Tables[0].Rows[i]["AmountInWords"].ToString();
                        AddressID = transac.Tables[0].Rows[i]["AddressID"].ToString();
                        AdressString = Get_String_Address_Print(transac.Tables[0].Rows[i]["EntityFeedChannelID"].ToString(), transac.Tables[0].Rows[i]["AddressID"].ToString(), "AddressString");
                      
                    }
                    TransactionTypeID= transac.Tables[0].Rows[0]["TransactionTypeID"].ToString();
                }
                if (transac.Tables[3].Rows.Count > 0)
                {
                    for (int i = 0; i < transac.Tables[3].Rows.Count; i++)
                    {

                        Notes = transac.Tables[3].Rows[i]["Notes"].ToString();
                    }
                }
                if (transac.Tables[1].Rows.Count > 0)
                {
                    LineNo = 0;
                   
                    for (int i = 0; i < transac.Tables[1].Rows.Count; i++)
                    {
                        RowNumber1 = i + 1;
                        if (transac.Tables[1].Rows[i]["LineID"].ToString() == "1")
                        {
                            TotalAmount = double.Parse(transac.Tables[1].Rows[i]["FormatAmount"].ToString());
                        }
                        if (TransactionTypeID == "7" || TransactionTypeID == "10" || TransactionTypeID == "5" || TransactionTypeID == "6")
                        {
                            LineNo = LineNo + 1;
                            TotalRowCount = transac.Tables[1].Rows.Count;
                            if (TotalRowCount != RowNumber1)
                            {
                                AccountHeadDescription = transac.Tables[1].Rows[i]["AccountHeadDescription"].ToString() + "  " + transac.Tables[1].Rows[i]["Directions"].ToString();
                            }
                            else if (TotalRowCount == RowNumber1) 
                            {
                                AccountHeadDescription = transac.Tables[1].Rows[i]["Directions"].ToString() + "  " + transac.Tables[1].Rows[i]["AccountHeadDescription"].ToString();

                            }
                            if (int.Parse(transac.Tables[1].Rows[i]["Direction"].ToString()) < 0)
                            {
                                hk_transaction_ledger.Add(new VaucherPrint()
                                {
                                    LineID = transac.Tables[1].Rows[i]["LineID"].ToString(),
                                    Currency = transac.Tables[1].Rows[i]["Currency"].ToString(),
                                    Amount = transac.Tables[1].Rows[i]["Amount"].ToString(),
                                    FAAmount = float.Parse(transac.Tables[1].Rows[i]["Amount"].ToString()) * -1,                                     
                                    AccountHeadDescription = AccountHeadDescription,                                                                                  
                                    AccountGroupDescription = transac.Tables[1].Rows[i]["AccountGroupDescription"].ToString(),
                                    FormattedAmount = transac.Tables[1].Rows[i]["FormattedAmount"].ToString(),
                                    FormatAmount = transac.Tables[1].Rows[i]["FormatAmount"].ToString(),
                                    AmountInWords = transac.Tables[1].Rows[i]["AmountInWords"].ToString(),
                                    FAmount = float.Parse(transac.Tables[1].Rows[i]["FAmount"].ToString()),
                                    Direction = transac.Tables[1].Rows[i]["Direction"].ToString(),
                                    Directions = transac.Tables[1].Rows[i]["Directions"].ToString(),
                                    TaxForLineID = transac.Tables[1].Rows[i]["TaxForLineID"].ToString(),
                                    LineNo = i,
                                    TotalRowCount = TotalRowCount,
                                    RowNumber = i + 1,
                                    TransactionPrintID = TransactionPrintID,
                                    TransactionType = TransactionType,
                                    FormattedTtransactionDate = FormattedTtransactionDate,
                                    Mobile = Mobile,
                                    Email = Email,
                                    Title = Title,
                                    TAmountInWords = AmountInWords,
                                    AdressString = AdressString,
                                    Notes = Notes,

                                    

                                });
                            }
                            else
                            {
                                LineNo = LineNo + 1;
                                hk_transaction_ledger.Add(new VaucherPrint()
                                {
                                    LineID = transac.Tables[1].Rows[i]["LineID"].ToString(),
                                    Currency = transac.Tables[1].Rows[i]["Currency"].ToString(),
                                    Amount = transac.Tables[1].Rows[i]["Amount"].ToString(),
                                    FAAmount = float.Parse(transac.Tables[1].Rows[i]["Amount"].ToString()) * -1,
                                    AccountHeadDescription = AccountHeadDescription,
                                    AccountGroupDescription = transac.Tables[1].Rows[i]["AccountGroupDescription"].ToString(),
                                    FormattedAmount = transac.Tables[1].Rows[i]["FormattedAmount"].ToString(),
                                    FormatAmount = transac.Tables[1].Rows[i]["FormatAmount"].ToString(),
                                    AmountInWords = transac.Tables[1].Rows[i]["AmountInWords"].ToString(),
                                    FAmount = float.Parse(transac.Tables[1].Rows[i]["Amount"].ToString()),
                                    Direction = transac.Tables[1].Rows[i]["Direction"].ToString(),
                                    Directions = transac.Tables[1].Rows[i]["Directions"].ToString(),
                                    TaxForLineID = transac.Tables[1].Rows[i]["TaxForLineID"].ToString(),
                                    LineNo = i,
                                    TotalRowCount = TotalRowCount,
                                    RowNumber = i + 1,
                                    TransactionPrintID = TransactionPrintID,
                                    TransactionType = TransactionType,
                                    FormattedTtransactionDate = FormattedTtransactionDate,
                                    Mobile = Mobile,
                                    Email = Email,
                                    Title = Title,
                                    TAmountInWords = AmountInWords,
                                    AdressString = AdressString,
                                    Notes = Notes,

                                });
                            }
                        }
                    }
                }                
            }
            ReportViewer1.LocalReport.ReportPath = Server.MapPath("ExpenseandIncomeREport.rdlc");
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
        public string Get_String_Address_Print(string EntityFeedChannelID = "", string ContactAddressID = "", string Type = "FullAddress")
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

    }
}