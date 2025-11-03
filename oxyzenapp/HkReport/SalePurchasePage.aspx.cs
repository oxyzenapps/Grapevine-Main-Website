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
    public partial class SalePurchasePage : System.Web.UI.Page
    {
        private ConnnectionMaster con = new ConnnectionMaster();
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                //string query = string.Empty;
                //string date = string.Empty;
                //// ReportViewer1.ProcessingMode = ProcessingMode.Local;
                //DataSet transac = con.GetRecordWithDataset("Exec [dbo].[crm_get_feed_hk_registers] @LoginFeedChannelID='2812', @EntityFeedChannelID='100316',@TransactionTypeIDs='2,9',@Currency='INR',@PostingTypeID='1',@AddressID='34',@UniversalTransactionID='0',@AccountHeadNumber='',@FeedChannelID='0',@PeriodType='',@FromDate='',@ToDate='',@TransactionStatusID='0',@TransactionLineStatusID='0'");
                //ReportViewer1.LocalReport.ReportPath = Server.MapPath("SalePurchaseRldc.rdlc");
                //ReportDataSource datasource = new ReportDataSource("DataSet1", transac.Tables[0]);
                //ReportDataSource datasource1 = new ReportDataSource("DataSet2", transac.Tables[2]);
                //ReportDataSource datasource2 = new ReportDataSource("DataSet3", transac.Tables[1]);                
                //ReportViewer1.LocalReport.DataSources.Clear();
                //ReportViewer1.LocalReport.DataSources.Add(datasource);
                //ReportViewer1.LocalReport.DataSources.Add(datasource1);
                //ReportViewer1.LocalReport.DataSources.Add(datasource2);
                string LoginFeedChannelID = "2812";
                string EntityFeedChannelID = "100316";
                string TransactionTypeID = "2,9";
                string Currency = "INR";
                string PostingTypeID = "1";
                string AddressID = "34";
                string UniversalTransactionID = "0";
                string AccountHeadNumber = "";
                string FeedChannelID = "0";
                string PeriodType = "";
                string FromDate = "";
                string ToDate = "";
                string TransactionStatusID = "0";
                string TransactionLineStatusID = "0";
                Register(LoginFeedChannelID, EntityFeedChannelID, TransactionTypeID, Currency, PostingTypeID, AddressID, UniversalTransactionID, AccountHeadNumber, FeedChannelID, PeriodType, FromDate, ToDate, TransactionStatusID, TransactionLineStatusID);
            }
        }


        protected void Register(string LoginFeedChannelID="0", string EntityFeedChannelID = "0", string TransactionTypeID = "", string Currency = "", string PostingTypeID = "", string AddressID = "", string UniversalTransactionID = "0", string AccountHeadNumber = "", string FeedChannelID = "", string PeriodType = "", string FromDate = "", string ToDate = "", string TransactionStatusID = "", string TransactionLineStatusID = "")
        {
                     
            string EntityFeedChannel = "";
            string AdressString = "";          
            if (FromDate == null || FromDate == "" || FromDate == " ")
            {
            }
            else
            {
                DateTime oDate = Convert.ToDateTime(FromDate);
                FromDate = oDate.ToString("MM/dd/yyyy");
            }
            if (ToDate == null || ToDate == "" || ToDate == " ")
            {
            }
            else
            {
                DateTime oDate = Convert.ToDateTime(ToDate);
                ToDate = oDate.ToString("MM/dd/yyyy");
            }
            string Columns = "";
            string TransactionType = "";
            DataTable table1 = new DataTable("Tablix2");
            List<SalePurchaseRegister> HeaderLines = new List<SalePurchaseRegister>();
            List<SalePurchaseRegister> DataLines = new List<SalePurchaseRegister>();
            string Addres = Get_String_Address_Print(EntityFeedChannelID, AddressID, "AddressString");

            DataTable dt2 = new DataTable();
            DataTable dt3 = new DataTable();
            dt3.Columns.Add("FormatTransactionDateTime");
            dt3.Columns.Add("TransactionPrintID");
            dt3.Columns.Add("TransactionType");
            dt3.Columns.Add("Title");
            dt3.Columns.Add("OtherAccountsAmount0");
            dt3.Columns.Add("OtherAccountsAmount1");
            dt3.Columns.Add("OtherAccountsAmount2");
            dt3.Columns.Add("OtherAccountsAmount3");
            dt3.Columns.Add("OtherAccountsAmount4");
            dt3.Columns.Add("OtherAccountsAmount5");
            dt3.Columns.Add("OtherAccountsAmount6");
            dt3.Columns.Add("OtherAccountsAmount7");
            dt3.Columns.Add("OtherAccountsAmount8");
            dt3.Columns.Add("Amount");
            DataRow _dt3_Sub = dt3.NewRow();
            _dt3_Sub["OtherAccountsAmount0"] = "";
            _dt3_Sub["OtherAccountsAmount1"] = "";
            _dt3_Sub["OtherAccountsAmount2"] = "";
            _dt3_Sub["OtherAccountsAmount3"] = "";
            _dt3_Sub["OtherAccountsAmount4"] = "";
            _dt3_Sub["OtherAccountsAmount5"] = "";
            _dt3_Sub["OtherAccountsAmount6"] = "";
            _dt3_Sub["OtherAccountsAmount7"] = "";
            _dt3_Sub["OtherAccountsAmount8"] = "";
            DataSet transac = con.GetRecordWithDataset("declare @FromDate as datetime='" + FromDate + "',@ToDate as datetime='" + ToDate + "' Exec [dbo].[crm_get_feed_hk_registers] @LoginFeedChannelID='" + LoginFeedChannelID + "', @EntityFeedChannelID='" + EntityFeedChannelID + "',@TransactionTypeIDs='" + TransactionTypeID + "',@Currency='" + Currency + "',@PostingTypeID='" + PostingTypeID + "',@AddressID='" + AddressID + "',@UniversalTransactionID='" + UniversalTransactionID + "',@AccountHeadNumber='" + AccountHeadNumber + "',@FeedChannelID='" + FeedChannelID + "',@PeriodType='" + PeriodType + "',@TransactionStatusID='" + TransactionStatusID + "',@TransactionLineStatusID='" + TransactionLineStatusID + "',@FromDate=@FromDate output,@ToDate=@ToDate output select format(@FromDate,'dd MMM, yyyy')  as FromDate, format(@ToDate,'dd MMM, yyyy')  as ToDate");
            if (transac.Tables.Count > 0)
            {
                if (transac.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < transac.Tables[0].Rows.Count; i++)
                    {                      
                       
                        _dt3_Sub["FormatTransactionDateTime"] = transac.Tables[0].Rows[i]["FormatTransactionDateTime"].ToString();
                        _dt3_Sub["TransactionPrintID"] = transac.Tables[0].Rows[i]["TransactionPrintID"].ToString();
                        _dt3_Sub["TransactionType"] = transac.Tables[0].Rows[i]["TransactionType"].ToString();
                        _dt3_Sub["Title"] = transac.Tables[0].Rows[i]["Title"].ToString();
                        string[] OtherAccountsAmountValues = transac.Tables[0].Rows[i]["OtherAccountsAmount"].ToString().Split('~');
                        for (int j = 0; j < OtherAccountsAmountValues.Length; j++)
                        {

                            _dt3_Sub["OtherAccountsAmount" + j] = OtherAccountsAmountValues[j];
                        }
                       _dt3_Sub["Amount"] = transac.Tables[0].Rows[i]["Amount"].ToString();
                                      
                    }
                    dt3.Rows.Add(_dt3_Sub);
                    TransactionType = transac.Tables[0].Rows[0]["TransactionType"].ToString();
                    EntityFeedChannel = transac.Tables[0].Rows[0]["EntityFeedChannel"].ToString();
                }
                if (transac.Tables[2].Rows.Count > 0)
                {
                    for (int i = 0; i < transac.Tables[2].Rows.Count; i++)
                    {
                        dt2.Columns.Add("Date");
                        dt2.Columns.Add("TaxNo");
                        dt2.Columns.Add("TxnType");
                        dt2.Columns.Add("Entity");
                        dt2.Columns.Add("OtherAccountsName0");
                        dt2.Columns.Add("OtherAccountsName1");
                        dt2.Columns.Add("OtherAccountsName2");
                        dt2.Columns.Add("OtherAccountsName3");
                        dt2.Columns.Add("OtherAccountsName4");
                        dt2.Columns.Add("OtherAccountsName5");
                        dt2.Columns.Add("OtherAccountsName6");
                        dt2.Columns.Add("OtherAccountsName7");
                        dt2.Columns.Add("OtherAccountsName8");                   
                        string[] values = transac.Tables[2].Rows[i]["OtherAccountsName"].ToString().Split('~');
                        DataRow _dt2_Sub = dt2.NewRow();
                        _dt2_Sub["OtherAccountsName0"] = "";
                        _dt2_Sub["OtherAccountsName1"] = "";
                        _dt2_Sub["OtherAccountsName2"] = "";
                        _dt2_Sub["OtherAccountsName3"] = "";
                        _dt2_Sub["OtherAccountsName4"] = "";
                        _dt2_Sub["OtherAccountsName5"] = "";
                        _dt2_Sub["OtherAccountsName6"] = "";
                        _dt2_Sub["OtherAccountsName7"] = "";
                        _dt2_Sub["OtherAccountsName8"] = "";
                        _dt2_Sub["Date"] = "Date";
                        _dt2_Sub["TaxNo"] = "TaxNo";
                        _dt2_Sub["TxnType"] = "TxnType";
                        _dt2_Sub["Entity"] = "Entity";
                        for (int j = 0; j < values.Length; j++)
                        {
                             
                            _dt2_Sub["OtherAccountsName" + j]= values[j];                                                    
                        }
                        dt2.Columns.Add("FromDate");
                        dt2.Columns.Add("ToDate");
                        dt2.Columns.Add("Total");

                        dt2.Columns.Add("TransactionType");
                        dt2.Columns.Add("EntityFeedChannel");
                        dt2.Columns.Add("Addres");
                        _dt2_Sub["FromDate"] = transac.Tables[1].Rows[0]["FromDate"].ToString() + " to " + transac.Tables[1].Rows[0]["ToDate"].ToString();
                        _dt2_Sub["ToDate"] = transac.Tables[1].Rows[0]["ToDate"].ToString();
                        _dt2_Sub["Total"] = transac.Tables[2].Rows[i]["Total"].ToString();
                        _dt2_Sub["TransactionType"] = TransactionType;
                        _dt2_Sub["EntityFeedChannel"] = EntityFeedChannel;
                        _dt2_Sub["Addres"] = Addres;

                        dt2.Rows.Add(_dt2_Sub);
                    }                 
                }
            }
            ReportViewer1.LocalReport.ReportPath = Server.MapPath("SalePurchaseRldc.rdlc");
            ReportDataSource datasource = new ReportDataSource("DataSet1", dt3);
            ReportDataSource datasource1 = new ReportDataSource("DataSet2", dt2);        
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