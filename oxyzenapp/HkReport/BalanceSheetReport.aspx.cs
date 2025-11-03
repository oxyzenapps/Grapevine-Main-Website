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
    public partial class BalanceSheetPage : System.Web.UI.Page
    {
        private ConnnectionMaster con = new ConnnectionMaster();
        protected void Page_Load(object sender, EventArgs e)
        {
            //string EntityFeedChannelID = "100316";
            //string IncludeGroupBalance = "1";
            //string ExcludeZeroBalances = "1";
            //string AccountGroupTypeNumber = "";
            //string AccountGroupNumber = "";
            //string AccountHeadNumber = "";
            //string FeedChannelID = "0";
            //string FromDate = "";
            //string ToDate = "";
            //string ExactGroupMatch = "0";
            //string PreviousPeriodFlag = "0";
            //string PeriodType = "Last_30_Days";
            //string PostingTypeID = "1";
            //string AddressID = "34";
            //string ExcludeZeroClosingBalances = "0";

            string EntityFeedChannelID = HttpContext.Current.Request.QueryString.Get("EntityFeedChannelID");
            string IncludeGroupBalance = HttpContext.Current.Request.QueryString.Get("IncludeGroupBalance");
            string ExcludeZeroBalances = HttpContext.Current.Request.QueryString.Get("ExcludeZeroBalances");
            string AccountGroupTypeNumber = HttpContext.Current.Request.QueryString.Get("AccountGroupTypeNumber");
            string AccountGroupNumber = HttpContext.Current.Request.QueryString.Get("AccountGroupNumber");
            string AccountHeadNumber = HttpContext.Current.Request.QueryString.Get("AccountHeadNumber");
            string FeedChannelID = HttpContext.Current.Request.QueryString.Get("FeedChannelID");
            string FromDate = HttpContext.Current.Request.QueryString.Get("FromDate");
            string ToDate = HttpContext.Current.Request.QueryString.Get("ToDate");
            string ExactGroupMatch = HttpContext.Current.Request.QueryString.Get("ExactGroupMatch");
            string PreviousPeriodFlag = HttpContext.Current.Request.QueryString.Get("PreviousPeriodFlag");
            string PeriodType = HttpContext.Current.Request.QueryString.Get("PeriodType");
            string PostingTypeID = HttpContext.Current.Request.QueryString.Get("PostingTypeID");
            string AddressID = HttpContext.Current.Request.QueryString.Get("AddressID");
            string ExcludeZeroClosingBalances = HttpContext.Current.Request.QueryString.Get("ExcludeZeroClosingBalances");
            if (!IsPostBack)
            {
                crm_get_feed_hk_balances(EntityFeedChannelID, IncludeGroupBalance, ExcludeZeroBalances, AccountGroupTypeNumber, AccountGroupNumber, AccountHeadNumber, FeedChannelID, FromDate, ToDate, ExactGroupMatch, PreviousPeriodFlag, PeriodType, PostingTypeID, AddressID, ExcludeZeroClosingBalances);
            }
            }
        protected void crm_get_feed_hk_balances(string EntityFeedChannelID = "0", string IncludeGroupBalance = "", string ExcludeZeroBalances = "", string AccountGroupTypeNumber = "0", string AccountGroupNumber = "", string AccountHeadNumber = "", string FeedChannelID = "", string FromDate = "", string ToDate = "", string ExactGroupMatch = "0", string PreviousPeriodFlag = "0", string PeriodType = "Today", string PostingTypeID = "0", string AddressID = "0", string ExcludeZeroClosingBalances = "")
        {
          
            string FormattedAmountDirection = "";
            string LoginFeedChannelID = "0";
            double LiabilitiesTotal = 0;
            double AssetsTotal = 0;
            string FormattedProfitLoss = "";
            string EntityFeedChannel = "";
            double ProfitLossPositiveAmount = 0;
            string OtherAccountsName = "";
            if (PeriodType == null || PeriodType == "")
            {
                PeriodType = "";
            }

            if (FromDate == null || FromDate == "" || FromDate == " ")
            {
                FromDate = "";
            }
            else
            {
                DateTime oDate = Convert.ToDateTime(FromDate);
                FromDate = oDate.ToString("MM/dd/yyyy hh:mm tt");
            }
            if (ToDate == null || ToDate == "" || ToDate == " ")
            {
                ToDate = "";
            }
            else
            {
                DateTime oDate = Convert.ToDateTime(ToDate);
                ToDate = oDate.ToString("MM/dd/yyyy hh:mm tt");
            }
            double ProfitLoss = 0;
            HisabKitabTransactions model = new HisabKitabTransactions();
            List<HisabKitabTransactions> Table1 = new List<HisabKitabTransactions>();
            List<HisabKitabTransactions> Table2 = new List<HisabKitabTransactions>();
            List<HisabKitabTransactions> Table3 = new List<HisabKitabTransactions>();
            DataSet Balance = con.GetRecordWithDataset("declare @Culture nvarchar(20) = 'en-IN',@FromDate datetime='"+ FromDate + "',@ToDate datetime='"+ ToDate + "',@OpeningBalance decimal(10,3)=0,@Balance decimal(18,3) = 0 ,@ClosingBalance decimal(18,3) = 0  exec glivebooks.[dbo].[crm_get_feed_hk_balances] @LoginFeedChannelID='"+ EntityFeedChannelID + "',@EntityFeedChannelID='"+ EntityFeedChannelID + "',@IncludeGroupBalance='"+ IncludeGroupBalance + "',@ExcludeZeroBalances='"+ ExcludeZeroBalances + "',@AccountGroupTypeNumber='"+ AccountGroupTypeNumber + "',@AccountGroupNumber='"+ AccountGroupNumber + "',@AccountHeadNumber='"+ AccountHeadNumber + "',@FeedChannelID='"+ FeedChannelID + "',@ExactGroupMatch ='"+ ExactGroupMatch + "',@PreviousPeriodFlag = '"+ PreviousPeriodFlag + "',@PeriodType='"+ PeriodType + "',@PostingTypeID='"+ PostingTypeID + "',@AddressID='"+ AddressID + "',@ExcludeZeroClosingBalances='"+ ExcludeZeroClosingBalances + "',@OnlyThisLevelNo='0', @FromDate=@FromDate output,@ToDate=@ToDate output,@OpeningBalance=@OpeningBalance out,@Balance=@Balance out,@ClosingBalance=@ClosingBalance output;select format(@FromDate,'dd MMM, yyyy')  as  FromDate,format(@ToDate,'dd MMM, yyyy')  as ToDate,format(abs(@OpeningBalance),'C2',@Culture)+IIF(@OpeningBalance < 0,' Cr',' Db')  as OpeningBalance,format(abs(@Balance),'C2',@Culture)+IIF(@Balance < 0,' Cr',' Db')  as Balance,format(abs(@ClosingBalance),'C2',@Culture)+IIF(@ClosingBalance < 0,' Cr',' Db')  as ClosingBalance");
            if (Balance.Tables.Count > 0)
            {
                if (Balance.Tables[1].Rows.Count > 0)
                {
                    for (int i = 0; i < Balance.Tables[1].Rows.Count; i++)
                    {
                        FromDate = Balance.Tables[1].Rows[i]["FromDate"].ToString();
                        ToDate = Balance.Tables[1].Rows[i]["ToDate"].ToString();
                    }
                }
                if (Balance.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < Balance.Tables[0].Rows.Count; i++)
                    {
                        if (Balance.Tables[0].Rows[i]["AccountGroupTypeNumber"].ToString() == "01")
                        {
                            if (Balance.Tables[0].Rows[i]["GroupOrAccount"].ToString() == "Group")
                            {
                                OtherAccountsName = Balance.Tables[0].Rows[i]["AccountGroupDescription"].ToString();
                            }
                            else 
                            {
                                if (Balance.Tables[0].Rows[i]["Title"].ToString() == "" || Balance.Tables[0].Rows[i]["Title"].ToString() == null)
                                {
                                    OtherAccountsName = Balance.Tables[0].Rows[i]["AccountHeadDescription"].ToString();
                                }
                                else 
                                {
                                    OtherAccountsName = Balance.Tables[0].Rows[i]["Title"].ToString();
                                }
                            
                            
                            }
                            Table1.Add(new HisabKitabTransactions()
                            {
                                AccountGroupTypeNumber = Balance.Tables[0].Rows[i]["AccountGroupTypeNumber"].ToString(),
                                AccountGroupType = Balance.Tables[0].Rows[i]["AccountGroupType"].ToString(),
                                AccountGroupDescription = Balance.Tables[0].Rows[i]["AccountGroupDescription"].ToString(),
                                AccountGroupNumber = Balance.Tables[0].Rows[i]["AccountGroupNumber"].ToString(),
                                Level = Balance.Tables[0].Rows[i]["Level"].ToString(),
                                GroupOrAccount = Balance.Tables[0].Rows[i]["GroupOrAccount"].ToString(),
                                AccountHeadDescription = Balance.Tables[0].Rows[i]["AccountHeadDescription"].ToString(),
                                AccountHeadNumber = Balance.Tables[0].Rows[i]["AccountHeadNumber"].ToString(),
                                FeedChannelID = Balance.Tables[0].Rows[i]["FeedChannelID"].ToString(),
                                Title = Balance.Tables[0].Rows[i]["Title"].ToString(),
                                Currency = "",
                                OpeningBalance = Balance.Tables[0].Rows[i]["OpeningBalance"].ToString(),
                                Balance = Balance.Tables[0].Rows[i]["Balance"].ToString(),
                                ClosingBalance = Balance.Tables[0].Rows[i]["ClosingBalance"].ToString(),
                                FormattedOpeningBalance = Balance.Tables[0].Rows[i]["FormattedOpeningBalance"].ToString(),
                                FormattedBalance = Balance.Tables[0].Rows[i]["FormattedBalance"].ToString(),
                                FormattedClosingBalance = Balance.Tables[0].Rows[i]["FormattedClosingBalance"].ToString(),
                                pOpeningBalance = Balance.Tables[0].Rows[i]["pOpeningBalance"].ToString(),
                                pBalance = Balance.Tables[0].Rows[i]["pBalance"].ToString(),
                                pClosingBalance = Balance.Tables[0].Rows[i]["pClosingBalance"].ToString(),
                                pFormattedOpeningBalance = Balance.Tables[0].Rows[i]["pFormattedOpeningBalance"].ToString(),
                                pFormattedBalance = Balance.Tables[0].Rows[i]["pFormattedBalance"].ToString(),
                                pFormattedClosingBalance = Balance.Tables[0].Rows[i]["pFormattedClosingBalance"].ToString(),
                                TreeLevel = int.Parse(Balance.Tables[0].Rows[i]["Level"].ToString()) * 3,
                                SerialNumber = i,
                                Type = "px",
                                OtherAccountsName= OtherAccountsName,
                                FromDate= FromDate,
                                ToDate = ToDate,
                            });
                            if (Balance.Tables[0].Rows[i]["AccountGroupNumber"].ToString() == "0101")
                            {
                                LiabilitiesTotal = float.Parse(Balance.Tables[0].Rows[i]["Balance"].ToString());

                            }
                        }
                        if (Balance.Tables[0].Rows[i]["AccountGroupTypeNumber"].ToString() == "02")
                        {
                            if (Balance.Tables[0].Rows[i]["GroupOrAccount"].ToString() == "Group")
                            {
                                OtherAccountsName = Balance.Tables[0].Rows[i]["AccountGroupDescription"].ToString();
                            }
                            else
                            {
                                if (Balance.Tables[0].Rows[i]["Title"].ToString() == "" || Balance.Tables[0].Rows[i]["Title"].ToString() == null)
                                {
                                    OtherAccountsName = Balance.Tables[0].Rows[i]["AccountHeadDescription"].ToString();
                                }
                                else
                                {
                                    OtherAccountsName = Balance.Tables[0].Rows[i]["Title"].ToString();
                                }


                            }
                            Table2.Add(new HisabKitabTransactions()
                            {
                                AccountGroupTypeNumber = Balance.Tables[0].Rows[i]["AccountGroupTypeNumber"].ToString(),
                                AccountGroupType = Balance.Tables[0].Rows[i]["AccountGroupType"].ToString(),
                                AccountGroupDescription = Balance.Tables[0].Rows[i]["AccountGroupDescription"].ToString(),
                                AccountGroupNumber = Balance.Tables[0].Rows[i]["AccountGroupNumber"].ToString(),
                                Level = Balance.Tables[0].Rows[i]["Level"].ToString(),
                                GroupOrAccount = Balance.Tables[0].Rows[i]["GroupOrAccount"].ToString(),
                                AccountHeadDescription = Balance.Tables[0].Rows[i]["AccountHeadDescription"].ToString(),
                                AccountHeadNumber = Balance.Tables[0].Rows[i]["AccountHeadNumber"].ToString(),
                                FeedChannelID = Balance.Tables[0].Rows[i]["FeedChannelID"].ToString(),
                                Title = Balance.Tables[0].Rows[i]["Title"].ToString(),
                                Currency = "",
                                OpeningBalance = Balance.Tables[0].Rows[i]["OpeningBalance"].ToString(),
                                Balance = Balance.Tables[0].Rows[i]["Balance"].ToString(),
                                ClosingBalance = Balance.Tables[0].Rows[i]["ClosingBalance"].ToString(),
                                FormattedOpeningBalance = Balance.Tables[0].Rows[i]["FormattedOpeningBalance"].ToString(),
                                FormattedBalance = Balance.Tables[0].Rows[i]["FormattedBalance"].ToString(),
                                FormattedClosingBalance = Balance.Tables[0].Rows[i]["FormattedClosingBalance"].ToString(),
                                pOpeningBalance = Balance.Tables[0].Rows[i]["pOpeningBalance"].ToString(),
                                pBalance = Balance.Tables[0].Rows[i]["pBalance"].ToString(),
                                pClosingBalance = Balance.Tables[0].Rows[i]["pClosingBalance"].ToString(),
                                pFormattedOpeningBalance = Balance.Tables[0].Rows[i]["pFormattedOpeningBalance"].ToString(),
                                pFormattedBalance = Balance.Tables[0].Rows[i]["pFormattedBalance"].ToString(),
                                pFormattedClosingBalance = Balance.Tables[0].Rows[i]["pFormattedClosingBalance"].ToString(),
                                TreeLevel = int.Parse(Balance.Tables[0].Rows[i]["Level"].ToString()) * 3,
                                SerialNumber = i,
                                Type = "px",
                                OtherAccountsName= OtherAccountsName,
                                FromDate = FromDate,
                                ToDate = ToDate,
                            });

                            if (Balance.Tables[0].Rows[i]["AccountGroupNumber"].ToString() == "0201")
                            {
                                AssetsTotal = float.Parse(Balance.Tables[0].Rows[i]["Balance"].ToString());
                            }
                        }
                      
                    }
                }

                
               
            }
      

            DataTable ds = con.GetRecordWithDataTable("select   glivebooks.dbo.[crm_feed_channelTitle]('" + EntityFeedChannelID + "')");
            if (ds.Rows.Count > 0)
            {
                for (int i = 0; i < ds.Rows.Count; i++)
                {
                    EntityFeedChannel = ds.Rows[0][0].ToString();
                }
            }
            ProfitLoss = LiabilitiesTotal + AssetsTotal;
            ProfitLoss = ProfitLoss * -1;
            if (ProfitLoss < 0)
            {
                LiabilitiesTotal = LiabilitiesTotal + ProfitLoss;
            }
            else
            {

                AssetsTotal = AssetsTotal + ProfitLoss;
            }
            if (ProfitLoss > 0)
            {
                FormattedAmountDirection = "Db";
                ProfitLossPositiveAmount = ProfitLoss;

                Table2.Add(new HisabKitabTransactions()
                {
                    AccountGroupTypeNumber = "",
                    AccountGroupType = "",
                    AccountGroupDescription = "",
                    AccountGroupNumber = "",
                    Level = "",
                    GroupOrAccount = "Account",
                    AccountHeadDescription = "",
                    AccountHeadNumber = "",
                    FeedChannelID = "",
                    Title = "",
                    Currency = "",
                    OpeningBalance = "",
                    Balance = "",
                    ClosingBalance = "",
                    FormattedOpeningBalance = "",
                    FormattedBalance = "",
                    FormattedClosingBalance = FormatAmount(ProfitLoss) ,
                    pOpeningBalance = "",
                    pBalance = "",
                    pClosingBalance = "",
                    pFormattedOpeningBalance = "",
                    pFormattedBalance = "",
                    pFormattedClosingBalance = "",
                    TreeLevel = 0,
                    SerialNumber = 0,
                    Type = "px",
                    OtherAccountsName = "Accumulated Profit & Loss",
                });
            }
            else
            {
                Table1.Add(new HisabKitabTransactions()
                {
                    AccountGroupTypeNumber = "",
                    AccountGroupType = "",
                    AccountGroupDescription = "",
                    AccountGroupNumber = "",
                    Level = "",
                    GroupOrAccount = "Account",
                    AccountHeadDescription = "",
                    AccountHeadNumber = "",
                    FeedChannelID = "",
                    Title = "",
                    Currency = "",
                    OpeningBalance = "",
                    Balance = "",
                    ClosingBalance = "",
                    FormattedOpeningBalance = "",
                    FormattedBalance = "",
                    FormattedClosingBalance = FormatAmount(ProfitLoss),
                    pOpeningBalance = "",
                    pBalance = "",
                    pClosingBalance = "",
                    pFormattedOpeningBalance = "",
                    pFormattedBalance = "",
                    pFormattedClosingBalance = "",
                    TreeLevel = 0,
                    SerialNumber = 0,
                    Type = "px",
                    OtherAccountsName = "Accumulated Profit & Loss",
                });
                FormattedAmountDirection = "Cr";
                ProfitLossPositiveAmount = ProfitLoss * -1;
            }
            FormattedProfitLoss = ProfitLossPositiveAmount.ToString();
            if (LiabilitiesTotal < 0)
            {
                LiabilitiesTotal = LiabilitiesTotal * -1;
            }
            if (AssetsTotal < 0)
            {
                AssetsTotal = AssetsTotal * -1;
            }
            string AdressString2 = Get_String_Address_Print(EntityFeedChannelID, AddressID, "AddressString");
            Table3.Add(new HisabKitabTransactions()
            {
                EntityFeedChannel = EntityFeedChannel,
                FromDate = FromDate,
                ToDate = ToDate,
                LiabilitiesTotal = FormatAmount(LiabilitiesTotal) ,
                AssetsTotal = FormatAmount(AssetsTotal) ,
                Addres = AdressString2,
            });


            ReportViewer1.LocalReport.ReportPath = Server.MapPath("BalanceSheetReport.rdlc");
            ReportDataSource datasource = new ReportDataSource("DataSet1", Table1);
            ReportDataSource datasource1 = new ReportDataSource("DataSet2", Table2);
            ReportDataSource datasource2 = new ReportDataSource("DataSet3", Table3);
            ReportViewer1.LocalReport.DataSources.Clear();
            ReportViewer1.LocalReport.DataSources.Add(datasource);
            ReportViewer1.LocalReport.DataSources.Add(datasource1);
            ReportViewer1.LocalReport.DataSources.Add(datasource2);

            //model.BalanceList = BalanceList;
            //model.EntityFeedChannel = EntityFeedChannel;
            //model.LiabilitiesTotal = String.Format("{0:n}", LiabilitiesTotal.ToString());
            //model.AssetsTotal = String.Format("{0:n}", AssetsTotal.ToString());
            //model.FormattedProfitLoss = decimal.Parse(FormattedProfitLoss.ToString()).ToString("0.00");
            //model.FormattedAmountDirection = FormattedAmountDirection.ToString();
            //model.ProfitLossAmount = ProfitLoss;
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