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
    public partial class LedgerSheet : System.Web.UI.Page
    {
        private ConnnectionMaster con = new ConnnectionMaster();
        protected void Page_Load(object sender, EventArgs e)
        {
            string LoginFeedChannelID = HttpContext.Current.Request.QueryString.Get("LoginFeedChannelID");
            string EntityFeedChannelID = HttpContext.Current.Request.QueryString.Get("EntityFeedChannelID");
            string TransactionTypeID = HttpContext.Current.Request.QueryString.Get("TransactionTypeID");
            string AccountHeadNumber = HttpContext.Current.Request.QueryString.Get("AccountHeadNumber");
            string FeedChannelID = HttpContext.Current.Request.QueryString.Get("FeedChannelID");
            string Fromdate = HttpContext.Current.Request.QueryString.Get("Fromdate");
            string Todate = HttpContext.Current.Request.QueryString.Get("Todate");
            string Currency = HttpContext.Current.Request.QueryString.Get("Currency");
            string PostingTypeID = HttpContext.Current.Request.QueryString.Get("PostingTypeID");
            string AddressID = HttpContext.Current.Request.QueryString.Get("AddressID");
            if (!IsPostBack)
            {
                crm_get_feed_hk_ledger_StateMent(LoginFeedChannelID, EntityFeedChannelID, TransactionTypeID, AccountHeadNumber, FeedChannelID, Fromdate, Todate, Currency, PostingTypeID, AddressID);
            }
          }



        protected void crm_get_feed_hk_ledger_StateMent(string LoginFeedChannelID = "", string EntityFeedChannelID = "", string TransactionTypeID = "", string AccountHeadNumber = "", string FeedChannelID = "", string Fromdate = "", string Todate = "", string Currency = "", string PostingTypeID = "", string AddressID = "")
        {         
            double TotalCr = 0;
            double TotalDb = 0;
            double TotalCrafterclosing = 0;
            double TotalDbafterclosing = 0;
            double ClosingBalance = 0;
            double TotalBalance = 0;
            string FromDates = "0";
            string Todates = "0";
            double Balance = 0;
            string EntityFeedChannel = "";
            string FormattedBalance = "";
            string AccountHeadDescription = "Ledger Account";
            string PFormattedBalance = "";
            string NFormattedBalance = "";
            HisabKitabTransactions statement = new HisabKitabTransactions();
            List<HisabKitabTransactions> AllEntries = new List<HisabKitabTransactions>();
            List<HisabKitabTransactions> DatasTable3 = new List<HisabKitabTransactions>();
            string FormattedAmount = "";
            string AmountDirection = "";
            string OpeningBalancePositive = "";
            string OpeningBalanceNegative = "";
            DataSet Entri = con.GetRecordWithDataset("exec [dbo].[crm_get_feed_hk_ledger] @LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@AccountHeadNumber='" + AccountHeadNumber + "',@FeedChannelID='" + FeedChannelID + "',@Fromdate='" + Fromdate + "',@Todate='" + Todate + "',@Currency='" + Currency + "',@PostingTypeID='" + PostingTypeID + "',@AddressID='" + AddressID + "'");
            if (Entri.Tables.Count > 0)
            {
                if (Entri.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < Entri.Tables[0].Rows.Count; i++)
                    {
                        if (float.Parse(Entri.Tables[0].Rows[i]["amount"].ToString()) > 0)
                        {
                            AllEntries.Add(new HisabKitabTransactions()
                            {
                                FormatTransactionDateTime = Entri.Tables[0].Rows[i]["FormatTransactionDate"].ToString()+ " " + Entri.Tables[0].Rows[i]["FormatTransactionTime"].ToString(),
                                TransactionTypeAction = "",
                                UniversalTransactionID = Entri.Tables[0].Rows[i]["UniversalTransactionID"].ToString(),
                                TransactionTypeID = Entri.Tables[0].Rows[i]["TransactionTypeID"].ToString(),
                                TransactionType = Entri.Tables[0].Rows[i]["TransactionType"].ToString(),
                                TransactionTypeLogo = Entri.Tables[0].Rows[i]["TransactionTypeLogo"].ToString(),
                                TransacionSeriesVar = Entri.Tables[0].Rows[i]["TransacionSeriesVar"].ToString(),
                                TransactionID = Entri.Tables[0].Rows[i]["TransactionID"].ToString(),
                                LineID = Entri.Tables[0].Rows[i]["LineID"].ToString(),
                                AccountHeadNumber = Entri.Tables[0].Rows[i]["AccountHeadNumber"].ToString(),
                                AccountHeadDescription = Entri.Tables[0].Rows[i]["AccountHeadDescription"].ToString(),
                                AccountHeadPic = Entri.Tables[0].Rows[i]["AccountHeadPic"].ToString(),
                                Currency = "",
                                amount = Entri.Tables[0].Rows[i]["FormattedAmount"].ToString(),
                                Balance = Entri.Tables[0].Rows[i]["FormattedBalance"].ToString(),
                                TransactionPrintID = Entri.Tables[0].Rows[i]["TransactionPrintID"].ToString(),
                                FormattedAmount = Entri.Tables[0].Rows[i]["FormattedAmount"].ToString(),
                                FormattedBalance = Entri.Tables[0].Rows[i]["FormattedBalance"].ToString(),
                                OtherAccountsName = Entri.Tables[0].Rows[i]["OtherAccountsName"].ToString().Split(',')[0].ToString(),
                                OtherAccountsAmount = Entri.Tables[0].Rows[i]["OtherAccountsAmount"].ToString(),
                                amount1 = Entri.Tables[0].Rows[i]["amount"].ToString(),
                                Balance1 = Entri.Tables[0].Rows[i]["Balance"].ToString(),
                                FormatTime = Entri.Tables[0].Rows[i]["FormatTransactionTime"].ToString(),
                                EntityFeedChannelTitle = Entri.Tables[0].Rows[i]["EntityFeedChannelTitle"].ToString(),
                                Settlements = Entri.Tables[0].Rows[i]["Settlements"].ToString(),
                                FormattedBalancePositive = Entri.Tables[0].Rows[i]["FormattedAmount"].ToString(),
                                FormattedBalanceNegative = "",
                                GroupOrAccountTitle = "By",
                            });;
                        }
                        else 
                        {
                            AllEntries.Add(new HisabKitabTransactions()
                            {
                                FormatTransactionDateTime = Entri.Tables[0].Rows[i]["FormatTransactionDate"].ToString() + " " + Entri.Tables[0].Rows[i]["FormatTransactionTime"].ToString(),
                                TransactionTypeAction = "",
                                UniversalTransactionID = Entri.Tables[0].Rows[i]["UniversalTransactionID"].ToString(),
                                TransactionTypeID = Entri.Tables[0].Rows[i]["TransactionTypeID"].ToString(),
                                TransactionType = Entri.Tables[0].Rows[i]["TransactionType"].ToString(),
                                TransactionTypeLogo = Entri.Tables[0].Rows[i]["TransactionTypeLogo"].ToString(),
                                TransacionSeriesVar = Entri.Tables[0].Rows[i]["TransacionSeriesVar"].ToString(),
                                TransactionID = Entri.Tables[0].Rows[i]["TransactionID"].ToString(),
                                LineID = Entri.Tables[0].Rows[i]["LineID"].ToString(),
                                AccountHeadNumber = Entri.Tables[0].Rows[i]["AccountHeadNumber"].ToString(),
                                AccountHeadDescription = Entri.Tables[0].Rows[i]["AccountHeadDescription"].ToString(),
                                AccountHeadPic = Entri.Tables[0].Rows[i]["AccountHeadPic"].ToString(),
                                Currency = "",
                                amount = Entri.Tables[0].Rows[i]["FormattedAmount"].ToString(),
                                Balance = Entri.Tables[0].Rows[i]["FormattedBalance"].ToString(),
                                TransactionPrintID = Entri.Tables[0].Rows[i]["TransactionPrintID"].ToString(),
                                FormattedAmount = Entri.Tables[0].Rows[i]["FormattedAmount"].ToString(),
                                FormattedBalance = Entri.Tables[0].Rows[i]["FormattedBalance"].ToString(),
                                OtherAccountsName = Entri.Tables[0].Rows[i]["OtherAccountsName"].ToString().Split(',')[0].ToString(),
                                amount1 = Entri.Tables[0].Rows[i]["amount"].ToString(),
                                Balance1 = Entri.Tables[0].Rows[i]["Balance"].ToString(),
                                FormatTime = Entri.Tables[0].Rows[i]["FormatTransactionTime"].ToString(),
                                EntityFeedChannelTitle = Entri.Tables[0].Rows[i]["EntityFeedChannelTitle"].ToString(),
                                Settlements = Entri.Tables[0].Rows[i]["Settlements"].ToString(),
                                FormattedBalancePositive = "",
                                FormattedBalanceNegative = Entri.Tables[0].Rows[i]["FormattedAmount"].ToString(),
                                GroupOrAccountTitle = "To",
                                
                            });
                        }
                        EntityFeedChannel = Entri.Tables[0].Rows[i]["EntityFeedChannelTitle"].ToString();
                        if (float.Parse(Entri.Tables[0].Rows[i]["amount"].ToString()) < 0)
                        {
                            TotalCr = TotalCr + float.Parse(Entri.Tables[0].Rows[i]["amount"].ToString());
                        }
                        else
                        {
                            TotalDb = TotalDb + float.Parse(Entri.Tables[0].Rows[i]["amount"].ToString());
                        }
                        if (i == 0)
                        {
                            FromDates = Entri.Tables[0].Rows[i]["FormatTransactionDate"].ToString();
                        }
                        Todates = Entri.Tables[0].Rows[i]["FormatTransactionDate"].ToString();
                        TotalBalance = float.Parse(Entri.Tables[0].Rows[i]["Balance"].ToString()); 
                        Balance = float.Parse(Entri.Tables[0].Rows[i]["Balance"].ToString());
                        ClosingBalance = float.Parse(Entri.Tables[0].Rows[i]["Balance"].ToString());
                        AccountHeadDescription = Entri.Tables[0].Rows[i]["AccountHeadDescription"].ToString();
                        FormattedBalance = Entri.Tables[0].Rows[i]["FormattedBalance"].ToString();
                    }
                }
                if (Entri.Tables[2].Rows.Count > 0)
                {
                    FormattedAmount = Entri.Tables[0].Rows[0]["FormattedAmount"].ToString();
                    AmountDirection = Entri.Tables[0].Rows[0]["AmountDirection"].ToString();
                }
                }
            if (ClosingBalance > 0)
            {
                TotalCrafterclosing = TotalCr + ClosingBalance * -1;
                TotalCrafterclosing = TotalCrafterclosing * -1;
            }
            else
            {
                TotalCrafterclosing = TotalCr ;
            }
            if (ClosingBalance < 0)
            {
                TotalDbafterclosing = -1 * TotalDb + ClosingBalance;
                TotalDbafterclosing = TotalDbafterclosing  *  -1;
            }
            else
            {
                TotalDbafterclosing = TotalDb;
            }
            if (Balance < 0)
            {
                Balance = Balance * -1;
            }
            if (AccountHeadNumber == "" || AccountHeadNumber == "0" || AccountHeadNumber == null) 
            {
                AccountHeadDescription="Ledger Account";
            }
            string AdressString2 = Get_String_Address_Print(EntityFeedChannelID, AddressID, "AddressString");       
            if (FeedChannelID == "" || FeedChannelID == "0" || FeedChannelID == null)
            {
            }
            else 
            {
                DataTable ds = con.GetRecordWithDataTable("select   glivebooks.dbo.[crm_feed_channelTitle]('" + FeedChannelID + "')");
                if (ds.Rows.Count > 0)
                {
                    for (int i = 0; i < ds.Rows.Count; i++)
                    {
                        AccountHeadDescription = ds.Rows[0][0].ToString();
                    }
                }
            }
        
            if (TotalBalance > 0)
            {
                TotalBalance = TotalBalance * -1;
                NFormattedBalance = FormatAmount(TotalBalance);
                PFormattedBalance = "";
            }
            else 
            {
                TotalBalance = TotalBalance * -1;
                PFormattedBalance = FormatAmount(TotalBalance);
                NFormattedBalance = "";            
            }

            if (AmountDirection == "Db")
            {
                OpeningBalancePositive = FormattedAmount;
                 OpeningBalanceNegative = "";

            }
            else 
            {
                OpeningBalancePositive = "";
                OpeningBalanceNegative = FormattedAmount;

            }
            DatasTable3.Add(new HisabKitabTransactions()
            {
                EntityFeedChannel = EntityFeedChannel,
                Title = AccountHeadDescription,
                FromDate = FromDates.ToString(),
                ToDate = Todates.ToString(),
                TotalCr = FormatAmount(TotalCr), 
                TotalDb = FormatAmount(TotalDb),
                TotalCrafterclosing = FormatAmount(TotalCrafterclosing),
                TotalDbafterclosing = FormatAmount(TotalDbafterclosing),
                TotalBalance = TotalBalance.ToString(),
                FormattedBalance = FormattedBalance.ToString(),                
                Balance = decimal.Parse(Balance.ToString()).ToString("0.00"),
                Addres = AdressString2,
                PFormattedBalance = PFormattedBalance,
                NFormattedBalance = NFormattedBalance,
                OpeningBalanceNegative = OpeningBalanceNegative,
                OpeningBalancePositive = OpeningBalancePositive,
            });
            ReportViewer1.LocalReport.ReportPath = Server.MapPath("LedgerSheetRLDC.rdlc");
            ReportDataSource datasource = new ReportDataSource("DataSet1", AllEntries);
            ReportDataSource datasource1 = new ReportDataSource("DataSet2", DatasTable3);
            ReportViewer1.LocalReport.DataSources.Clear();
            ReportViewer1.LocalReport.DataSources.Add(datasource);
            ReportViewer1.LocalReport.DataSources.Add(datasource1);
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