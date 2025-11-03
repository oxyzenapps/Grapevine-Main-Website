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
    public partial class DayBooks : System.Web.UI.Page
    {
        private ConnnectionMaster con = new ConnnectionMaster();
        protected void Page_Load(object sender, EventArgs e)
        {
            var LoginFeedChannelID = HttpContext.Current.Request.QueryString.Get("EntityFeedChannelID");
            var EntityFeedChannelID = HttpContext.Current.Request.QueryString.Get("EntityFeedChannelID");
            var TransactionTypeID = "0";
            var AccountHeadNumber = "";
            var FeedChannelID = "0";
            var FromDate = "";
            var ToDate = "";
            var TransactionStatusID = "0";
            var TransactionLineStatusID = "0";
            var PeriodTypeID = "";
            var LineID = "0";
            var PostingTypeID = "1";
            var AddressID = HttpContext.Current.Request.QueryString.Get("AddressID");
            var Currency = "INR";



            if (!IsPostBack)
            {
                crm_get_feed_hk_entries_Dates(LoginFeedChannelID, EntityFeedChannelID, TransactionTypeID, AccountHeadNumber, FeedChannelID, FromDate, ToDate, TransactionStatusID, TransactionLineStatusID, PeriodTypeID, LineID, PostingTypeID, AddressID, Currency);
            }
         
        }
        protected void crm_get_feed_hk_entries_Dates(string LoginFeedChannelID = "", string EntityFeedChannelID = "", string TransactionTypeID = "", string AccountHeadNumber = "", string FeedChannelID = "", string FromDate = "", string ToDate = "", string TransactionStatusID = "", string TransactionLineStatusID = "", string PeriodTypeID = "", string LineID = "", string PostingTypeID = "", string AddressID = "", string Currency = "")
        {
            LoginFeedChannelID = "0";
            if (FromDate == null || FromDate == "")
            {
                FromDate = "";
            }
            else
            {
                DateTime oDate = Convert.ToDateTime(FromDate);
                FromDate = oDate.ToString("MM/dd/yyyy hh:mm tt");
            }
            if (ToDate == null || ToDate == "")
            {
                ToDate = "";
            }
            else
            {
                DateTime oDate = Convert.ToDateTime(ToDate);
                ToDate = oDate.ToString("MM/dd/yyyy hh:mm tt");
            }
            if (PeriodTypeID == null || PeriodTypeID == "" || PeriodTypeID == "0")
            {
                PeriodTypeID = "";
            }
            string TransactionPrintIDs = "NoMatch";
            string Notes = "";
            string AccountHeadDescription = "";
            var FormatTransactionDateTime = "";
            VaucherPrint daybooks = new VaucherPrint();
            List<VaucherPrint> AllEntries = new List<VaucherPrint>();
            List<VaucherPrint> HeaderLines = new List<VaucherPrint>();
            DataSet Entri = con.GetRecordWithDataset("exec glivebooks.[dbo].[crm_get_feed_hk_entries] @LoginFeedChannelID='" + LoginFeedChannelID + "',@EntityFeedChannelID='" + EntityFeedChannelID + "',@TransactionTypeID='" + TransactionTypeID + "',@AccountHeadNumber='" + AccountHeadNumber + "',@FeedChannelID='" + FeedChannelID + "',@FromDate='" + FromDate + "',@ToDate='" + ToDate + "',@TransactionStatusID='" + TransactionStatusID + "',@TransactionLineStatusID='" + TransactionLineStatusID + "',@PeriodType='" + PeriodTypeID + "',@LineID='" + LineID + "',@PostingTypeID='" + PostingTypeID + "',@AddressID='" + AddressID + "',@Currency='" + Currency + "'");
            if (Entri.Tables.Count > 0)
            {
                if (Entri.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < Entri.Tables[0].Rows.Count; i++)
                    {

                        if (Entri.Tables[0].Rows[i]["TransactionPrintID"].ToString() == TransactionPrintIDs)
                        {
                            TransactionPrintIDs = "";

                        }
                        else
                        {
                            TransactionPrintIDs = Entri.Tables[0].Rows[i]["TransactionPrintID"].ToString();

                        }

                        if (Entri.Tables[0].Rows[i]["FormatTransactionDateTime"].ToString() == FormatTransactionDateTime)
                        {

                            FormatTransactionDateTime = "";
                        }
                        else
                        {

                            FormatTransactionDateTime = Entri.Tables[0].Rows[i]["FormatTransactionDateTime"].ToString();
                        }

                        if (Entri.Tables[0].Rows[i]["Notes"].ToString() == Notes)
                        {
                            Notes = "";
                        }
                        else
                        {
                            Notes = Entri.Tables[0].Rows[i]["Notes"].ToString();
                        }
                        if (Entri.Tables[0].Rows[i]["Title"].ToString() == "" || Entri.Tables[0].Rows[i]["Title"].ToString()==null)
                        {
                            AccountHeadDescription = Entri.Tables[0].Rows[i]["AccountHeadDescription"].ToString();
                        }
                        else
                        {
                            AccountHeadDescription = Entri.Tables[0].Rows[i]["Title"].ToString();
                        }

                        
                        AllEntries.Add(new VaucherPrint()
                        {
                            EntityFeedChannelID = Entri.Tables[0].Rows[i]["EntityFeedChannelID"].ToString(),
                            UniversalTransactionID = Entri.Tables[0].Rows[i]["UniversalTransactionID"].ToString(),
                            TransactionDateTIme = Entri.Tables[0].Rows[i]["TransactionDateTIme"].ToString(),
                            TransactionTypeID = Entri.Tables[0].Rows[i]["TransactionTypeID"].ToString(),
                            TransacionSeriesVar = Entri.Tables[0].Rows[i]["TransacionSeriesVar"].ToString(),
                            TransactionID = Entri.Tables[0].Rows[i]["TransactionID"].ToString(),
                            TransactionPrintID = TransactionPrintIDs,
                            TransactionStatusID = Entri.Tables[0].Rows[i]["TransactionStatusID"].ToString(),
                            LineID = Entri.Tables[0].Rows[i]["LineID"].ToString(),
                            AccountHeadNumber = Entri.Tables[0].Rows[i]["AccountHeadNumber"].ToString(),
                            Currency = Entri.Tables[0].Rows[i]["Currency"].ToString(),
                            Amount = Entri.Tables[0].Rows[i]["Amounts"].ToString(),
                            TransactionLineStatusID = Entri.Tables[0].Rows[i]["TransactionLineStatusID"].ToString(),
                            FeedChannelID = Entri.Tables[0].Rows[i]["FeedChannelID"].ToString(),
                            AccountHeadDescription = AccountHeadDescription,
                            AccountGroupDescription = Entri.Tables[0].Rows[i]["AccountGroupDescription"].ToString(),
                            Title = Entri.Tables[0].Rows[i]["Title"].ToString(),
                            Logo = Entri.Tables[0].Rows[i]["Logo"].ToString(),
                            FormatTransactionDateTime = FormatTransactionDateTime,
                            FormattedAmount = Entri.Tables[0].Rows[i]["FormattedAmount"].ToString(),
                            TransactionType = Entri.Tables[0].Rows[i]["TransactionType"].ToString(),
                            CreatedFeedChannelID = Entri.Tables[0].Rows[i]["CreatedFeedChannelID"].ToString(),
                            Notes = Notes,
                        });
                        TransactionPrintIDs = Entri.Tables[0].Rows[i]["TransactionPrintID"].ToString();
                        Notes = Entri.Tables[0].Rows[i]["Notes"].ToString();
                        FormatTransactionDateTime = Entri.Tables[0].Rows[i]["FormatTransactionDateTime"].ToString();
                    }
                }
                if (Entri.Tables[1].Rows.Count > 0)
                {
                    for (int i = 0; i < Entri.Tables[1].Rows.Count; i++)
                    {
                        FromDate = Entri.Tables[1].Rows[i]["FromDate"].ToString();
                        ToDate = Entri.Tables[1].Rows[i]["ToDate"].ToString();
                    }
                }
            }
            string AddressString = "";
            string EntityFeedChannel = "";
            if (AddressID == null || AddressID == "" || AddressID == "0")
            {
            }
            else
            {
                AddressString = Get_String_Address_Print(EntityFeedChannelID, AddressID, "AddressString");
            }
            DataTable ds = con.GetRecordWithDataTable("select   glivebooks.dbo.[crm_feed_channelTitle]('" + EntityFeedChannelID + "')");
            if (ds.Rows.Count > 0)
            {
                for (int i = 0; i < ds.Rows.Count; i++)
                {
                    EntityFeedChannel = ds.Rows[0][0].ToString();
                }
            }
            HeaderLines.Add(new VaucherPrint()
            {
                FromDate= FromDate+ " to "+ ToDate,
                ToDate = ToDate,
                EntityFeedChannel = EntityFeedChannel,
                TransactionType = "",
                AdressString = AddressString,
            });
            ReportViewer1.LocalReport.ReportPath = Server.MapPath("DayBooks.rdlc");
            ReportDataSource datasource = new ReportDataSource("DataSet1", AllEntries);
            ReportDataSource datasource1 = new ReportDataSource("DataSet2", HeaderLines);
            ReportViewer1.LocalReport.DataSources.Clear();
            ReportViewer1.LocalReport.DataSources.Add(datasource);
            ReportViewer1.LocalReport.DataSources.Add(datasource1);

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


    }
}