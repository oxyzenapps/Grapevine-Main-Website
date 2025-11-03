using System;
using System.Collections.Generic;

using L4sms;
using System.Net;
using System.Web.Mvc;
using System.Data;
using OxyzenHomes;
using OxyzenHomes.Models;
using OxyzenHomes.Framework;
using System.Web.Script.Serialization;
using Newtonsoft.Json.Linq;
using System.IO;
using System.Text;
using System.Web;
using oxyzenapp.Models;
using oxyzenapp.Framework;
using iTextSharp.text;
using iTextSharp.text.pdf;
using oxyzenapp.Helpers;
using iTextSharp.tool.xml;
namespace oxyzenapp.HkReport
{
    public partial class SaleRegister2 : System.Web.UI.Page
    {

        private ConnnectionMaster con = new ConnnectionMaster();
        public void Page_Load(object sender, EventArgs e)
        {



            if (!IsPostBack) 
            {
                float TotalInQ = 0;
                float TotalInA = 0;
                float TotalInRate = 0;
                float TotalOutWQ = 0;
                float TotalOutWA = 0;
                float TotalRateOut = 0;
                string TotalQQ = "";
                string TotalQA = "";
                string TotalQRate = "";
                string EntityFeedChannelTitle = "";
                string units = "";
                StockRegister stocks = new StockRegister();
                List<StockRegister> StockList = new List<StockRegister>();
                DataSet Entri = con.GetRecordWithDataset("exec [dbo].[crm_get_feed_hk_StockRegister] @LoginFeedChannelID='100316',@EntityFeedChannelID='100316',@ItemNumber='5101001',@PeriodType='',@Fromdate='',@Todate='',@PostingTypeID='1',@AddressID='34',@WarehouseAddressID=34");
                if (Entri.Tables.Count > 0)
                {
                    if (Entri.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < Entri.Tables[0].Rows.Count; i++)
                        {
                            if (int.Parse(Entri.Tables[0].Rows[i]["Q"].ToString()) > 0)
                            {

                                StockList.Add(new StockRegister()
                                {
                                    UniversalTransactionID = Entri.Tables[0].Rows[i]["UniversalTransactionID"].ToString(),
                                    TransactionDateTIme = Entri.Tables[0].Rows[i]["TransactionDateTIme"].ToString(),
                                    FormatTransactionDate = Entri.Tables[0].Rows[i]["FormatTransactionDate"].ToString(),
                                    FormatTransactionTime = Entri.Tables[0].Rows[i]["FormatTransactionTime"].ToString(),
                                    TransactionTypeID = Entri.Tables[0].Rows[i]["TransactionTypeID"].ToString(),
                                    TransactionType = Entri.Tables[0].Rows[i]["TransactionType"].ToString(),
                                    TransactionTypeLogo = Entri.Tables[0].Rows[i]["TransactionTypeLogo"].ToString(),
                                    TransacionSeriesVar = Entri.Tables[0].Rows[i]["TransacionSeriesVar"].ToString(),
                                    TransactionID = Entri.Tables[0].Rows[i]["TransactionID"].ToString(),
                                    TransactionPrintID = Entri.Tables[0].Rows[i]["TransactionPrintID"].ToString(),
                                    EntityFeedChannelTitle = Entri.Tables[0].Rows[i]["EntityFeedChannelTitle"].ToString(),
                                    WarehouseAddressID = Entri.Tables[0].Rows[i]["WarehouseAddressID"].ToString(),
                                    ItemDimensionPresetID = Entri.Tables[0].Rows[i]["ItemDimensionPresetID"].ToString(),
                                    PositivefQ = Entri.Tables[0].Rows[i]["fQ"].ToString()+"  / " + Entri.Tables[0].Rows[i]["ItemUnit"].ToString(),
                                    PositivefRate = Entri.Tables[0].Rows[i]["fRate"].ToString() + " /  " + Entri.Tables[0].Rows[i]["ItemUnit"].ToString(),
                                    PositivefAmount = Entri.Tables[0].Rows[i]["fAmount"].ToString()+"INR",
                                    NegativefQ = "",
                                    NegativefRate ="",
                                    NegativePositivefAmount = "",
                                    fQBalance = Entri.Tables[0].Rows[i]["fQBalance"].ToString() +" / "+ Entri.Tables[0].Rows[i]["ItemUnit"].ToString(),
                                    fRBalance = Entri.Tables[0].Rows[i]["fRBalance"].ToString() +" / "+Entri.Tables[0].Rows[i]["ItemUnit"].ToString(),
                                    fABalance = Entri.Tables[0].Rows[i]["fABalance"].ToString() + "INR",
                                });
                            }
                            else 
                            {
                                StockList.Add(new StockRegister()
                                {
                                    UniversalTransactionID = Entri.Tables[0].Rows[i]["UniversalTransactionID"].ToString(),
                                    TransactionDateTIme = Entri.Tables[0].Rows[i]["TransactionDateTIme"].ToString(),
                                    FormatTransactionDate = Entri.Tables[0].Rows[i]["FormatTransactionDate"].ToString(),
                                    FormatTransactionTime = Entri.Tables[0].Rows[i]["FormatTransactionTime"].ToString(),
                                    TransactionTypeID = Entri.Tables[0].Rows[i]["TransactionTypeID"].ToString(),
                                    TransactionType = Entri.Tables[0].Rows[i]["TransactionType"].ToString(),
                                    TransactionTypeLogo = Entri.Tables[0].Rows[i]["TransactionTypeLogo"].ToString(),
                                    TransacionSeriesVar = Entri.Tables[0].Rows[i]["TransacionSeriesVar"].ToString(),
                                    TransactionID = Entri.Tables[0].Rows[i]["TransactionID"].ToString(),
                                    TransactionPrintID = Entri.Tables[0].Rows[i]["TransactionPrintID"].ToString(),
                                    EntityFeedChannelTitle = Entri.Tables[0].Rows[i]["EntityFeedChannelTitle"].ToString(),
                                    WarehouseAddressID = Entri.Tables[0].Rows[i]["WarehouseAddressID"].ToString(),
                                    ItemDimensionPresetID = Entri.Tables[0].Rows[i]["ItemDimensionPresetID"].ToString(),
                                    ItemUnit = Entri.Tables[0].Rows[i]["ItemUnit"].ToString(),
                                    PositivefQ = "",
                                    PositivefRate = "",
                                    PositivefAmount = "",
                                    NegativefQ = Entri.Tables[0].Rows[i]["fQ"].ToString() + " /  " + Entri.Tables[0].Rows[i]["ItemUnit"].ToString(),
                                    NegativefRate = Entri.Tables[0].Rows[i]["fRate"].ToString() + "  / " + Entri.Tables[0].Rows[i]["ItemUnit"].ToString(),
                                    NegativePositivefAmount = Entri.Tables[0].Rows[i]["fAmount"].ToString() + "INR",
                                    fQBalance = Entri.Tables[0].Rows[i]["fQBalance"].ToString() +" / "+Entri.Tables[0].Rows[i]["ItemUnit"].ToString(),
                                    fRBalance = Entri.Tables[0].Rows[i]["fRBalance"].ToString() +" / "+Entri.Tables[0].Rows[i]["ItemUnit"].ToString(),
                                    fABalance = Entri.Tables[0].Rows[i]["fABalance"].ToString() + "INR",
                                });
                            }                          
                            EntityFeedChannelTitle = Entri.Tables[0].Rows[i]["EntityFeedChannelTitle"].ToString();
                            if (int.Parse(Entri.Tables[0].Rows[i]["Q"].ToString()) > 0)
                            {
                                TotalInQ = TotalInQ + int.Parse(Entri.Tables[0].Rows[i]["Q"].ToString());
                                TotalInA = TotalInA + float.Parse(Entri.Tables[0].Rows[i]["Amount"].ToString());
                                TotalInRate =float.Parse(Entri.Tables[0].Rows[i]["Rate"].ToString());
                            
                            }
                            else
                            {
                                TotalOutWQ = TotalOutWQ + int.Parse(Entri.Tables[0].Rows[i]["Q"].ToString());
                                TotalOutWA = TotalOutWA + float.Parse(Entri.Tables[0].Rows[i]["Amount"].ToString());
                                TotalRateOut =float.Parse(Entri.Tables[0].Rows[i]["Rate"].ToString());
                            }
                            TotalQQ = Entri.Tables[0].Rows[i]["fQBalance"].ToString();
                            TotalQA = Entri.Tables[0].Rows[i]["fABalance"].ToString();
                            TotalQRate = Entri.Tables[0].Rows[i]["fRBalance"].ToString();
                            units = Entri.Tables[0].Rows[i]["ItemUnit"].ToString();
                        }
                    }
                    if (Entri.Tables[1].Rows.Count > 0)
                    {
                        for (int i = 0; i < Entri.Tables[1].Rows.Count; i++)
                        {
                            stocks.ItemNumber = Entri.Tables[1].Rows[i]["ItemNumber"].ToString();
                            stocks.ItemDescription = Entri.Tables[1].Rows[i]["ItemDescription"].ToString();
                            stocks.ItemInventoryCostingMethodID = Entri.Tables[1].Rows[i]["ItemInventoryCostingMethodID"].ToString();
                            stocks.ItemInventoryCostingMethod = Entri.Tables[1].Rows[i]["ItemInventoryCostingMethod"].ToString();
                            stocks.ShortDescription = Entri.Tables[1].Rows[i]["ShortDescription"].ToString();
                            stocks.ItemGroupDescrption = Entri.Tables[1].Rows[i]["ItemGroupDescrption"].ToString();
                            stocks.ItemUnit = Entri.Tables[1].Rows[i]["ItemUnit"].ToString();
                        }
                    }
                    if (Entri.Tables[2].Rows.Count > 0)
                    {
                        for (int i = 0; i < Entri.Tables[2].Rows.Count; i++)
                        {
                            stocks.FromDate = Entri.Tables[2].Rows[i]["FromDate"].ToString();
                            stocks.ToDate = Entri.Tables[2].Rows[i]["ToDate"].ToString();
                        }
                    }
                }
                string EntityFeedChannelID = "100316";
                string AddressID = "34";
                string AdressString2 = Get_String_Address_Print(EntityFeedChannelID, AddressID, "FullAddress");
                stocks.StockList = StockList;
                stocks.EntityFeedChannelTitle = EntityFeedChannelTitle;
                stocks.AdressString2 = AdressString2;
                stocks.TotalInQ = decimal.Parse(TotalInQ.ToString()).ToString("0.00");
                stocks.TotalInA = decimal.Parse(TotalInA.ToString()).ToString("0.00");
                stocks.TotalOutWQ = decimal.Parse(TotalOutWQ.ToString()).ToString("0.00");
                stocks.TotalOutWA = decimal.Parse(TotalOutWA.ToString()).ToString("0.00");
                stocks.TotalInRate = decimal.Parse(TotalInRate.ToString()).ToString("0.00");
                stocks.TotalRateOut = decimal.Parse(TotalRateOut.ToString()).ToString("0.00");
                stocks.TotalQRate = decimal.Parse(TotalQRate.ToString()).ToString("0.00");
                stocks.TotalQQ = TotalQQ;
                stocks.TotalQA = TotalQA;
                StockList.Add(new StockRegister()
                {
                    UniversalTransactionID = "",
                    TransactionDateTIme = "",
                    FormatTransactionDate = "",
                    FormatTransactionTime = "",
                    TransactionTypeID = "",
                    TransactionType = "",
                    TransactionTypeLogo = "",
                    TransacionSeriesVar ="",
                    TransactionID = "",
                    TransactionPrintID = "",
                    EntityFeedChannelTitle ="",
                    WarehouseAddressID = "",
                    ItemDimensionPresetID = "",
                    ItemUnit = "",
                    PositivefQ = TotalInQ.ToString() +" / " + units,
                    PositivefRate = TotalInRate.ToString()+ " / "+ units,
                    PositivefAmount = TotalInA.ToString() +" INR ",
                    NegativefQ = TotalOutWQ.ToString() +" / "+ units,
                    NegativefRate = TotalRateOut.ToString() + " /"+ units,
                    NegativePositivefAmount = TotalOutWA.ToString() + " INR ",
                    fQBalance = TotalQQ.ToString() + " / " + units,
                    fRBalance = TotalQRate.ToString() + " / " + units,
                    fABalance = TotalQA.ToString() + " INR ",
                }); ;

                ReportViewer1.LocalReport.ReportPath = Server.MapPath("Report1.rdlc");
                ReportViewer1.LocalReport.DataSources.Clear();
                ReportViewer1.LocalReport.DataSources.Add
                    (new Microsoft.Reporting.WebForms.ReportDataSource("DataSet2", StockList));
            }
        }

        public string Get_String_Address_Print(string EntityFeedChannelID = "", string ContactAddressID = "", string Type = "FullAddress")
        {
            string AddressString = "";
            StringBuilder sb = new StringBuilder();
            List<Address> AllAddress = new List<Address>();
            string AddressLine1 = "";
            string AddressLine2 = "";
            string AddressLine3 = "";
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
                                    AddressLine1 = AddressLine1 + Entri.Tables[0].Rows[i]["FlatUnitNo"].ToString() + " , ";
                                }

                                if (Entri.Tables[0].Rows[i]["BuildingName"].ToString() == null || Entri.Tables[0].Rows[i]["BuildingName"].ToString() == "" || Entri.Tables[0].Rows[i]["BuildingName"].ToString() == " ")
                                {

                                }
                                else
                                {
                                    AddressLine1 = AddressLine1 + Entri.Tables[0].Rows[i]["BuildingName"].ToString() + " , ";
                                }
                                if (Entri.Tables[0].Rows[i]["AddressLine1"].ToString() == null || Entri.Tables[0].Rows[i]["AddressLine1"].ToString() == "" || Entri.Tables[0].Rows[i]["AddressLine1"].ToString() == " ")
                                {

                                }
                                else
                                {
                                    AddressLine1 = AddressLine1 + Entri.Tables[0].Rows[i]["AddressLine1"].ToString() + " , ";
                                }
                                if (Entri.Tables[0].Rows[i]["AddressLine2"].ToString() == null || Entri.Tables[0].Rows[i]["AddressLine2"].ToString() == "" || Entri.Tables[0].Rows[i]["AddressLine2"].ToString() == " ")
                                {

                                }
                                else
                                {
                                    AddressLine2 = AddressLine2 + Entri.Tables[0].Rows[i]["AddressLine2"].ToString() + " , ";
                                }

                                if (Entri.Tables[0].Rows[i]["Locality"].ToString() == null || Entri.Tables[0].Rows[i]["Locality"].ToString() == "" || Entri.Tables[0].Rows[i]["Locality"].ToString() == " ")
                                {

                                }
                                else
                                {
                                    AddressLine2 = AddressLine2 + Entri.Tables[0].Rows[i]["Locality"].ToString() + " , ";
                                }
                                if (Entri.Tables[0].Rows[i]["Landmark1"].ToString() == null || Entri.Tables[0].Rows[i]["Landmark1"].ToString() == "" || Entri.Tables[0].Rows[i]["Landmark1"].ToString() == " ")
                                {

                                }
                                else
                                {
                                    AddressLine2 = AddressLine2 + Entri.Tables[0].Rows[i]["Landmark1"].ToString() + " , ";
                                }
                                if (Entri.Tables[0].Rows[i]["Landmark2"].ToString() == null || Entri.Tables[0].Rows[i]["Landmark2"].ToString() == "" || Entri.Tables[0].Rows[i]["Landmark2"].ToString() == " ")
                                {

                                }
                                else
                                {
                                    AddressLine3 = AddressLine3 + Entri.Tables[0].Rows[i]["Landmark2"].ToString() + " , ";
                                }

                                if (Entri.Tables[0].Rows[i]["PinCode"].ToString() == null || Entri.Tables[0].Rows[i]["PinCode"].ToString() == "" || Entri.Tables[0].Rows[i]["PinCode"].ToString() == " ")
                                {

                                }
                                else
                                {
                                    AddressLine3 = AddressLine3 + Entri.Tables[0].Rows[i]["PinCode"].ToString() + " , ";
                                }
                                if (Entri.Tables[0].Rows[i]["City"].ToString() == null || Entri.Tables[0].Rows[i]["City"].ToString() == "" || Entri.Tables[0].Rows[i]["City"].ToString() == " ")
                                {

                                }
                                else
                                {
                                    AddressLine3 = AddressLine3 + Entri.Tables[0].Rows[i]["City"].ToString() + " , ";
                                }
                                if (Entri.Tables[0].Rows[i]["State_Name"].ToString() == null || Entri.Tables[0].Rows[i]["State_Name"].ToString() == "" || Entri.Tables[0].Rows[i]["State_Name"].ToString() == " ")
                                {

                                }
                                else
                                {
                                    AddressLine3 = AddressLine3 + Entri.Tables[0].Rows[i]["State_Name"].ToString();
                                }

                            }
                        }

                    }
                }
            }
            sb.Append("<div>" + AddressLine1 + "</div>");
            sb.Append("<div>" + AddressLine2 + "</div>");
            sb.Append("<div>" + AddressLine3 + "</div>");
            if (Type == "AddressString")
            {
                AddressString = sb.ToString();
                return AddressString;
            }
            else
            {
                return AddressString;
            }
        }

    }
}