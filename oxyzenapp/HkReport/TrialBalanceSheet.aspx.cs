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
    public partial class TrialBalanceSheet : System.Web.UI.Page
    {
        private ConnnectionMaster con = new ConnnectionMaster();
        protected void Page_Load(object sender, EventArgs e)
        {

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
            string OnlyThisLevelNo = HttpContext.Current.Request.QueryString.Get("OnlyThisLevelNo");
            string GroupOrAccountTitle = "";
            if (!IsPostBack)
            {
                string LoginFeedChannelID = "0";
                string EntityFeedChannel = "";
                if (PeriodType == null || PeriodType == "")
                {
                    PeriodType = "";
                }
                if (FromDate == null || FromDate == "" || FromDate == " ")
                {
                }
                else
                {
                    DateTime oDate = Convert.ToDateTime(FromDate);
                    FromDate = oDate.ToString("MM/dd/yyyy hh:mm tt");
                }
                if (ToDate == null || ToDate == "" || ToDate == " ")
                {
                }
                else
                {
                    DateTime oDate = Convert.ToDateTime(ToDate);
                    ToDate = oDate.ToString("MM/dd/yyyy hh:mm tt");
                }
                double TotalCr = 0;
                double TotalDb = 0;
                HisabKitabTransactions model = new HisabKitabTransactions();
                List<HisabKitabTransactions> DatasTable1 = new List<HisabKitabTransactions>();
                List<HisabKitabTransactions> DatasTable2 = new List<HisabKitabTransactions>();
                List<HisabKitabTransactions> DatasTable3 = new List<HisabKitabTransactions>();
                DataSet Balance = con.GetRecordWithDataset("declare @Culture nvarchar(20) = 'en-IN',@FromDate datetime='" + FromDate + "',@ToDate datetime='" + ToDate + "',@OpeningBalance decimal(10,3)=0,@Balance decimal(18,3) = 0 ,@ClosingBalance decimal(18,3) = 0  exec glivebooks.[dbo].[crm_get_feed_hk_balances] @LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@IncludeGroupBalance='" + IncludeGroupBalance + "',@ExcludeZeroBalances='" + ExcludeZeroBalances + "',@AccountGroupTypeNumber='" + AccountGroupTypeNumber + "',@AccountGroupNumber='" + AccountGroupNumber + "',@AccountHeadNumber='" + AccountHeadNumber + "',@FeedChannelID='" + FeedChannelID + "',@ExactGroupMatch ='" + ExactGroupMatch + "',@PreviousPeriodFlag = '" + PreviousPeriodFlag + "',@PeriodType='" + PeriodType + "',@PostingTypeID='" + PostingTypeID + "',@AddressID='" + AddressID + "',@ExcludeZeroClosingBalances='" + ExcludeZeroClosingBalances + "',@OnlyThisLevelNo='" + OnlyThisLevelNo + "', @FromDate=@FromDate output,@ToDate=@ToDate output,@OpeningBalance=@OpeningBalance output,@Balance=@Balance output,@ClosingBalance=@ClosingBalance output; select format(@FromDate,'dd MMM, yyyy')  as  FromDate,format(@ToDate,'dd MMM, yyyy')  as ToDate,format(abs(@OpeningBalance),'C2',@Culture)+IIF(@OpeningBalance < 0,' Cr',' Db')  as OpeningBalance,format(abs(@Balance),'C2',@Culture)+IIF(@Balance < 0,' Cr',' Db')  as Balance,format(abs(@ClosingBalance),'C2',@Culture)+IIF(@ClosingBalance < 0,' Cr',' Db')  as ClosingBalance");
                if (Balance.Tables.Count > 0)
                {
                    if (Balance.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < Balance.Tables[0].Rows.Count; i++)
                        {
                            if(Balance.Tables[0].Rows[i]["GroupOrAccount"].ToString()=="Group")
                            {
                                GroupOrAccountTitle = Balance.Tables[0].Rows[i]["AccountGroupDescription"].ToString();
                            }
                            else 
                            {
                                if (Balance.Tables[0].Rows[i]["Title"].ToString() == "" || Balance.Tables[0].Rows[i]["Title"].ToString() == null)
                                {
                                    GroupOrAccountTitle = Balance.Tables[0].Rows[i]["AccountHeadDescription"].ToString();
                                }
                                else 
                                {
                                    GroupOrAccountTitle = Balance.Tables[0].Rows[i]["Title"].ToString();
                                }
                            
                            }
                            if (float.Parse(Balance.Tables[0].Rows[i]["Balance"].ToString()) > 0)
                            {
                                DatasTable1.Add(new HisabKitabTransactions()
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
                                    OpeningBalance = Balance.Tables[0].Rows[i]["OpeningBalance"].ToString(),
                                    Balance = Balance.Tables[0].Rows[i]["Balance"].ToString(),
                                    ClosingBalance = Balance.Tables[0].Rows[i]["ClosingBalance"].ToString(),
                                    FormattedOpeningBalance = Balance.Tables[0].Rows[i]["FormattedOpeningBalance"].ToString(),                             
                                    FormattedClosingBalance = Balance.Tables[0].Rows[i]["FormattedClosingBalance"].ToString(),
                                    pOpeningBalance = Balance.Tables[0].Rows[i]["pOpeningBalance"].ToString(),
                                    pBalance = Balance.Tables[0].Rows[i]["pBalance"].ToString(),
                                    pClosingBalance = Balance.Tables[0].Rows[i]["pClosingBalance"].ToString(),
                                    pFormattedOpeningBalance = Balance.Tables[0].Rows[i]["pFormattedOpeningBalance"].ToString(),
                                    pFormattedBalance = Balance.Tables[0].Rows[i]["pFormattedBalance"].ToString(),
                                    pFormattedClosingBalance = Balance.Tables[0].Rows[i]["pFormattedClosingBalance"].ToString(),
                                    TreeLevel = int.Parse(Balance.Tables[0].Rows[i]["Level"].ToString()) * 3,
                                    FormattedBalancePositive = Balance.Tables[0].Rows[i]["FormattedBalance"].ToString(),
                                    FormattedBalanceNegative ="",
                                    GroupOrAccountTitle= GroupOrAccountTitle,
                                });
                            }
                            else 
                            {
                                DatasTable1.Add(new HisabKitabTransactions()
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
                                    OpeningBalance = Balance.Tables[0].Rows[i]["OpeningBalance"].ToString(),
                                    Balance = Balance.Tables[0].Rows[i]["Balance"].ToString(),
                                    ClosingBalance = Balance.Tables[0].Rows[i]["ClosingBalance"].ToString(),
                                    FormattedOpeningBalance = Balance.Tables[0].Rows[i]["FormattedOpeningBalance"].ToString(),
                                    FormattedClosingBalance = Balance.Tables[0].Rows[i]["FormattedClosingBalance"].ToString(),
                                    pOpeningBalance = Balance.Tables[0].Rows[i]["pOpeningBalance"].ToString(),
                                    pBalance = Balance.Tables[0].Rows[i]["pBalance"].ToString(),
                                    pClosingBalance = Balance.Tables[0].Rows[i]["pClosingBalance"].ToString(),
                                    pFormattedOpeningBalance = Balance.Tables[0].Rows[i]["pFormattedOpeningBalance"].ToString(),
                                    pFormattedBalance = Balance.Tables[0].Rows[i]["pFormattedBalance"].ToString(),
                                    pFormattedClosingBalance = Balance.Tables[0].Rows[i]["pFormattedClosingBalance"].ToString(),
                                    TreeLevel = int.Parse(Balance.Tables[0].Rows[i]["Level"].ToString()) * 3,
                                    FormattedBalancePositive = "",
                                    FormattedBalanceNegative = Balance.Tables[0].Rows[i]["FormattedBalance"].ToString(),
                                    GroupOrAccountTitle = GroupOrAccountTitle,
                                });
                            }
                                                           
                                if (float.Parse(Balance.Tables[0].Rows[i]["Balance"].ToString()) > 0)
                                {

                                if (Balance.Tables[0].Rows[i]["Level"].ToString() == "1") 
                                {
                                    TotalDb = TotalDb + float.Parse(Balance.Tables[0].Rows[i]["Balance"].ToString());
                                }
                                    

                                }
                                else
                                {
                                if (Balance.Tables[0].Rows[i]["Level"].ToString() == "1")
                                {
                                    TotalCr = TotalCr + float.Parse(Balance.Tables[0].Rows[i]["Balance"].ToString());
                                }
                                }                                                      
                        }
                    }
                    if (Balance.Tables[1].Rows.Count > 0)
                    {
                        for (int i = 0; i < Balance.Tables[1].Rows.Count; i++)
                        {
                            DatasTable2.Add(new HisabKitabTransactions()
                            {
                                FromDate = Balance.Tables[1].Rows[i]["FromDate"].ToString(),
                                ToDate = Balance.Tables[1].Rows[i]["ToDate"].ToString(),
                                OpeningBalance = Balance.Tables[1].Rows[i]["OpeningBalance"].ToString(),
                                Balance = Balance.Tables[1].Rows[i]["Balance"].ToString(),
                                ClosingBalance = Balance.Tables[1].Rows[i]["ClosingBalance"].ToString(),
                            });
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
                string AddressString = "";
                if (AddressID == null || AddressID == "" || AddressID == "0")
                {
                }
                else
                {
                    AddressString = Get_String_Address_Print(EntityFeedChannelID, AddressID, "AddressString");
                }
                TotalCr = TotalCr * -1;
                DatasTable3.Add(new HisabKitabTransactions()
                {
                    EntityFeedChannel = EntityFeedChannel,
                    AddressString = "",
                    TotalCr = decimal.Parse(TotalCr.ToString()).ToString("0.00"),
                    TotalDb = decimal.Parse(TotalDb.ToString()).ToString("0.00"),
                    Addres= AddressString,
                });
                ReportViewer1.LocalReport.ReportPath = Server.MapPath("TrialBalanceSheet.rdlc");
                ReportDataSource datasource = new ReportDataSource("DataSet1", DatasTable1);
                ReportDataSource datasource1 = new ReportDataSource("DataSet2", DatasTable2);
                ReportDataSource datasource2 = new ReportDataSource("DataSet3", DatasTable3);
                ReportViewer1.LocalReport.DataSources.Clear();
                ReportViewer1.LocalReport.DataSources.Add(datasource);
                ReportViewer1.LocalReport.DataSources.Add(datasource1);
                ReportViewer1.LocalReport.DataSources.Add(datasource2);
            }

        }

        public string Get_String_Address_Print(string EntityFeedChannelID = "", string ContactAddressID = "", string Type = "FullAddress")
        {
            string AddressString = "";
            List<Address> AllAddress = new List<Address>();
            string AddressLine1 = "";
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