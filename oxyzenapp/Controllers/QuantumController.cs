using oxyzenapp.Helpers;
using OxyzenHomes;
using OxyzenHomes.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Mvc;

namespace oxyzenapp.Controllers
{
    public class QuantumController : Controller
    {

        public const string Oxyzenapplicant_id = "Oxyzen.Applicant_id";
        public const string OxyzenUserType = "Oxyzen.UserType";
        public const string OxyzenUserTypeID = "Oxyzen.UserTypeID";
        public const string OxyzenUserEntityFeedChannelID = "Oxyzen.UserEntityFeedChannelID";
        public const string OxyzenUserSearchId = "Oxyzen.OxyzenUserSearchId";
        public const string OxyzenCDN_PATH = "Oxyzen.OxyzenCDN_PATH";
        public const string Oxyzenff_mpeg_PATH = "Oxyzen.Oxyzenff_mpeg_PATH";

        private ConnnectionMaster con = new ConnnectionMaster();
        // GET api/<controller>
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        public ActionResult ReturnPartial(string PageName)
        {
            if (PageName != "" && PageName != null)
            {
                return PartialView(PageName);
            }
            else
            {
                return Json("", JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult insert_qtm_project(int LoginFeedChannelID, int Project_ID, string Project_Name, string Project_Description, int Client_Feed_Channel_ID,
                                                int Client_Contact_Person_Feed_Channel_ID, int Developer_Feed_Channel_ID, int Developer_Contact_Person_Feed_Channel_ID,
                                                int Project_Type_ID, int Latitude, int Longitude, int Road_Width_adjacent_to_Project, int Total_Plot_Area,
                                                int PermissibleBUA, string ActionType, string CompanyFeedChannelID, int City_ID, int Region_ID, string Album_ID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"exec quantum.dbo.insert_qtm_project @LoginFeedChannelID='" + LoginFeedChannelID + "',@Project_ID='" + Project_ID + @"',
                                                        @Project_Name='" + Project_Name + "', @Project_Description='" + Project_Description + "',@Client_Feed_Channel_ID='" + Client_Feed_Channel_ID + @"',
                                                        @Client_Contact_Person_Feed_Channel_ID='" + Client_Contact_Person_Feed_Channel_ID + "',@Developer_Feed_Channel_ID='" + Developer_Feed_Channel_ID + @"',
                                                        @Developer_Contact_Person_Feed_Channel_ID='" + Developer_Contact_Person_Feed_Channel_ID + @"',
                                                        @Project_Type_ID='" + Project_Type_ID + "',@Latitude='" + Latitude + "',@Longitude='" + Longitude + @"',
                                                        @Road_Width_adjacent_to_Project='" + Road_Width_adjacent_to_Project + "',@Total_Plot_Area='" + Total_Plot_Area + @"',
                                                        @PermissibleBUA='" + PermissibleBUA + "',@ActionType='" + ActionType + "',@CompanyFeedChannelID='" + CompanyFeedChannelID + @"',
                                                        @City_ID='" + City_ID + "',@Region_ID='" + Region_ID + "',@Album_ID='" + Album_ID + "'");

            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);

        }

        public ActionResult insert_update_project_land_details(int Project_ID, int Land_ID, string Land_Description, string Land_Area, string Latitude,
            string Longitude, int CompanyFeedChannelID, string ActionType, string Tenement_Density_PHA, string Existing_Tenements,
            string Incentive_Area_Per_Tenement, string Album_ID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"exec quantum.dbo.insert_update_project_land_details @Project_ID='" + Project_ID + @"',
                                                        @Land_ID='" + Land_ID + "',@Land_Description='" + Land_Description + "',@Land_Area='" + Land_Area + @"',
                                                        @Latitude='" + Latitude + "',@Longitude='" + Longitude + "',@CompanyFeedChannelID='" + CompanyFeedChannelID + @"',
                                                        @ActionType='" + ActionType + "',@Tenement_Density_PHA='" + Tenement_Density_PHA + @"',
                                                        @Existing_Tenements='" + Existing_Tenements + "',@Incentive_Area_Per_Tenement='" + Incentive_Area_Per_Tenement + @"',
                                                        @Album_ID='" + Album_ID + "'");

            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insert_update_Project_Chronology(string Project_Chronology_ID, string Project_ID, string Land_ID, string Approval_ID, string Approval_Date,
                                                            string Value_Type_ID, string Development_Authority_ID, string Zone_ID, string DCR_ID, string DCR_Rule_ID,
                                                            string Cost_of_Land, string Cost_of_Construction, string Permissible_FSI, string ActionType,
                                                            string CompanyFeedChannelID, string Album_ID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"exec quantum.dbo.[insert_update_Project_Chronology] @Project_Chronology_ID ='" + Project_Chronology_ID + @"',
                                                         @Project_ID ='" + Project_ID + "',@Land_ID ='" + Land_ID + "',@Approval_ID ='" + Approval_ID + @"',
                                                         @Approval_Date ='" + Approval_Date + "',@Value_Type_ID ='" + Value_Type_ID + @"',
                                                         @Development_Authority_ID ='" + Development_Authority_ID + "',@Zone_ID ='" + Zone_ID + @"',
                                                         @DCR_ID ='" + DCR_ID + "',@DCR_Rule_ID ='" + DCR_Rule_ID + "',@Cost_of_Land ='" + Cost_of_Land + @"',
                                                         @Cost_of_Construction ='" + Cost_of_Construction + "',@ActionType='" + ActionType + @"',
                                                         @Permissible_FSI='" + Permissible_FSI + "',@CompanyFeedChannelID='" + CompanyFeedChannelID + "',@Album_ID='" + Album_ID + "'");

            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insert_update_Project_Land_Deductions_Additions(string CompanyFeedChannelID, string Project_ID, string Land_ID, string Project_Chronology_ID,
            string Component_Type_ID, string Area, string Remarks, string Project_Land_Deduct_Add_ID, string ActionType, string Entry_Type_ID, string Project_Type_ID,
            string Sort_Order, string To_Project_Chronology_ID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataSet dt = con.GetRecordWithDataset(@"exec quantum.dbo.[insert_update_Project_Land_Deductions_Additions] @CompanyFeedChannelID ='" + CompanyFeedChannelID + @"',
                                                         @Project_ID ='" + Project_ID + "',@Land_ID ='" + Land_ID + "',@Project_Chronology_ID ='" + Project_Chronology_ID + @"',
                                                         @Component_Type_ID ='" + Component_Type_ID + "',@Area ='" + Area + @"',
                                                         @Remarks ='" + Remarks + "',@Project_Land_Deduct_Add_ID ='" + Project_Land_Deduct_Add_ID + @"',
                                                         @ActionType='" + ActionType + @"',@Entry_Type_ID='" + Entry_Type_ID + "',@Project_Type_ID='" + Project_Type_ID + @"',
                                                         @Sort_Order='" + Sort_Order + "',@To_Project_Chronology_ID='" + To_Project_Chronology_ID + "'");

            var jsondata = JsonHelper.ConvertDataSetToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insert_update_Project_Type(string Project_Type, string ActionType, string Project_Type_ID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();

            DataTable dt = con.GetRecordWithDataTable(@"Exec quantum.dbo.insert_update_Project_Type @Project_Type='" + Project_Type + "',@ActionType ='" + ActionType + "',@Project_Type_ID='" + Project_Type_ID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insert_update_Validity_Period(string Validity_Period_ID, string Validity_Period, string ActionType)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();

            DataTable dt = con.GetRecordWithDataTable(@"Exec quantum.dbo.insert_update_Validity_Period @Validity_Period_ID='" + Validity_Period_ID + "',@Validity_Period='" + Validity_Period + @"',
                                                        @ActionType ='" + ActionType + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insert_update_Component_Type(string Component_Type_ID, string Component_abbreviation, string Component_Description,
                                                        string Component_Direction, string ActionType, string Component_Area_Description, string Sort_Order)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"Exec quantum.dbo.insert_update_Component_Type @Component_Type_ID='" + Component_Type_ID + @"',
                                                        @Component_abbreviation='" + Component_abbreviation + "',@Component_Description ='" + Component_Description + @"',
                                                        @Component_Direction ='" + Component_Direction + "',@ActionType='" + ActionType + @"',
                                                        @Component_Area_Description='" + Component_Area_Description + "',@Sort_Order='" + Sort_Order + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insert_update_Development_Authority(string Development_Authority_ID, string Development_Authority_Abbvt, string Development_Authority_Description,
            string Country_ID, string State_ID, string ActionType, string DA_FeedChannel_ID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"Exec quantum.dbo.insert_update_Development_Authority @Development_Authority_ID='" + Development_Authority_ID + @"',
                                                        @Development_Authority_Abbvt='" + Development_Authority_Abbvt + "',@Development_Authority_Description='" + Development_Authority_Description + @"',
                                                        @Country_ID='" + Country_ID + "' ,@State_ID='" + State_ID + "' ,@ActionType='" + ActionType + "',@DA_FeedChannel_ID='" + DA_FeedChannel_ID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insert_update_DCR_Zones(string DCR_ID, string DCR_Zone_ID, string Zone_Abbreviation, string Zone_Description, string ActionType)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();

            DataTable dt = con.GetRecordWithDataTable(@"Exec quantum.dbo.[insert_update_DCR_Zones] @DCR_ID='" + DCR_ID + "',@DCR_Zone_ID='" + DCR_Zone_ID + @"',
                                                        @Zone_Abbreviation='" + Zone_Abbreviation + "',@Zone_Description='" + Zone_Description + "',@ActionType='" + ActionType + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult show_country_name()
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"Exec ode.dbo.[show_country_name]");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult show_state_name(string country_id)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"Exec ode.dbo.[show_state_name] @country_id='" + country_id + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insert_update_Development_Control_Rules(string DCR_ID, string DCR_Abbreviation, string DCR_Description, string Country_ID,
                                                                string State_ID, string ApplicableFrom, string ActionType, string DCR_FeedChannel_ID, string Album_ID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"Exec quantum.dbo.insert_update_Development_Control_Rules @DCR_ID='" + DCR_ID + "',@DCR_Abbreviation='" + DCR_Abbreviation + @"',
                                                        @DCR_Description='" + DCR_Description + "',@Country_ID ='" + Country_ID + "',@State_ID ='" + State_ID + @"',
                                                        @ApplicableFrom ='" + ApplicableFrom + "',@ActionType='" + ActionType + "',@DCR_FeedChannel_ID='" + DCR_FeedChannel_ID + @"',
                                                        @Album_ID='" + Album_ID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insert_update_DCR_Rule_Component_Multiplier_Basis(string DCR_Rule_Component_Multiplier_Basis_ID, string DCR_Rule_Component_Multiplier_Basis, string ActionType)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"Exec quantum.dbo.insert_update_DCR_Rule_Component_Multiplier_Basis @DCR_Rule_Component_Multiplier_Basis_ID='" + DCR_Rule_Component_Multiplier_Basis_ID + @"',
                                                        @DCR_Rule_Component_Multiplier_Basis='" + DCR_Rule_Component_Multiplier_Basis + @"',@ActionType='" + ActionType + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insert_update_DCR_Rule_Matrix_Lookup_Parameters(string Matrix_Lookup_Parameter_ID, string Matrix_Lookup_Parameter, string Sort_Order, string ActionType)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"Exec quantum.dbo.insert_update_DCR_Rule_Matrix_Lookup_Parameters @Matrix_Lookup_Parameter_ID='" + Matrix_Lookup_Parameter_ID + @"',
                                                        @Matrix_Lookup_Parameter='" + Matrix_Lookup_Parameter + "',@Sort_Order='" + Sort_Order + "',@ActionType='" + ActionType + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insert_update_DCR_Rule_Matrix_Lookup_Parameters_Value(string DCR_ID, string DCR_RULE_ID,
                                                              string DCR_Rule_Matrix_ID, string Matrix_Lookup_ParameterID1, string Matrix_Lookup_ParameterID2, string ActionType)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"Exec quantum.dbo.insert_update_DCR_Rule_Matrix_Lookup_Parameters_Value 
                                                        @DCR_ID='" + DCR_ID + "',@DCR_RULE_ID='" + DCR_RULE_ID + "',@DCR_Rule_Matrix_ID='" + DCR_Rule_Matrix_ID + @"',
                                                        @Matrix_Lookup_ParameterID1='" + Matrix_Lookup_ParameterID1 + @"',@Matrix_Lookup_ParameterID2='" + Matrix_Lookup_ParameterID2 + @"',
                                                        @ActionType='" + ActionType + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insert_update_DCR_Rule_Matrix_Values(string DCR_ID, string DCR_RULE_ID, string DCR_Rule_Matrix_ID, string LookupParameter1,
            string LookupParameter2, string MatrixValue, string ActionType)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataSet dt = con.GetRecordWithDataset(@"Exec quantum.dbo.insert_update_DCR_Rule_Matrix_Values @DCR_ID='" + DCR_ID + "',@DCR_Rule_ID ='" + DCR_RULE_ID + @"',
                                                        @DCR_Rule_Matrix_ID ='" + DCR_Rule_Matrix_ID + "',@LookupParameter1 ='" + LookupParameter1 + "',@LookupParameter2 ='" + LookupParameter2 + @"',
                                                        @MatrixValue='" + MatrixValue + "',@ActionType='" + ActionType + "'");
            var jsondata = JsonHelper.ConvertDataSetToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insert_update_DCR_Rule_Matrix(string DCR_Rule_Matrix_ID, string DCR_ID, string DCR_Rule_ID, string DCR_Rule_Matrix_Description, string ActionType)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"Exec quantum.dbo.insert_update_DCR_Rule_Matrix @DCR_Rule_Matrix_ID='" + DCR_Rule_Matrix_ID + @"',
                                                        @DCR_ID='" + DCR_ID + "',@DCR_Rule_ID='" + DCR_Rule_ID + "',@DCR_Rule_Matrix_Description='" + DCR_Rule_Matrix_Description + "',@ActionType='" + ActionType + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insert_update_DCR_Applicability(string DCR_ID, string State_ID, string City_ID, string Region_ID,
                                                                string Area, string DCR_Applicability_ID, string ActionType, string Development_Authority_ID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"Exec quantum.dbo.[insert_update_DCR_Applicability] @DCR_ID='" + DCR_ID + "',@State_ID='" + State_ID + @"',
                                                        @City_ID='" + City_ID + "',@Region_ID ='" + Region_ID + "',@Area ='" + Area + @"',
                                                        @DCR_Applicability_ID ='" + DCR_Applicability_ID + "',@ActionType='" + ActionType + "',@Development_Authority_ID='" + Development_Authority_ID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insert_update_DCR_Rules_Details(string DCR_ID, string DCR_Rule_ID, string DCR_Rule_Abbreviation, string DCR_Rule_Description,
            string ActionType, string Album_ID, string To_DCR_Rule_ID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"Exec quantum.dbo.insert_update_DCR_Rules_Details @DCR_ID ='" + DCR_ID + "',@DCR_Rule_ID ='" + DCR_Rule_ID + @"',
                                                        @DCR_Rule_Abbreviation='" + DCR_Rule_Abbreviation + "',@DCR_Rule_Description='" + DCR_Rule_Description + @"',
                                                        @ActionType='" + ActionType + "',@Album_ID='" + Album_ID + "',@To_DCR_Rule_ID='" + To_DCR_Rule_ID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insert_update_DCR_Rules_Components(string DCR_ID, string DCR_Rule_ID, string Component_Type_ID, string Component_Formula, string Sort_Order,
                                                                string ActionType, string Effective_Date)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"Exec quantum.dbo.insert_update_DCR_Rules_Components @DCR_ID='" + DCR_ID + "',@DCR_Rule_ID='" + DCR_Rule_ID + @"',
                                                        @Component_Type_ID='" + Component_Type_ID + "',@Component_Formula='" + Component_Formula + "',@Sort_Order='" + Sort_Order + @"',
                                                        @ActionType='" + ActionType + "',@Effective_Date='" + Effective_Date + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insert_update_Value_types(string Value_Type_ID, string Value_Type, string Sort_Order, string ActionType)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"Exec quantum.dbo.insert_update_Value_types @Value_Type_ID='" + Value_Type_ID + "',@Value_Type='" + Value_Type + @"',
                                                        @Sort_Order='" + Sort_Order + "',@ActionType='" + ActionType + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insert_update_DCR_Rule_Component_Multiplier(string DCR_ID, string DCR_Rule_ID, string Component_Type_ID, string City_ID, string Region_ID, string DCR_Zone_ID,
            string Project_Type_ID, string Multiplier_Basis_ID, string Value_from, string Value_to, string Rule_Component_Multiplier,
            string DCR_Rule_Matrix_ID, string ActionType, string From_City_ID, string To_City_ID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"Exec quantum.dbo.insert_update_DCR_Rule_Component_Multiplier @DCR_ID ='" + DCR_ID + "',@DCR_Rule_ID ='" + DCR_Rule_ID + @"',
                                                        @Component_Type_ID ='" + Component_Type_ID + "',@City_ID ='" + City_ID + "',@Region_ID ='" + Region_ID + "',@DCR_Zone_ID ='" + DCR_Zone_ID + @"',
                                                        @Project_Type_ID ='" + Project_Type_ID + "',@Multiplier_Basis_ID ='" + Multiplier_Basis_ID + "',@Value_from ='" + Value_from + @"',
                                                        @Value_to ='" + Value_to + "',@Rule_Component_Multiplier ='" + Rule_Component_Multiplier + @"',
                                                        @DCR_Rule_Matrix_ID='" + DCR_Rule_Matrix_ID + "',@ActionType='" + ActionType + @"',
                                                        @From_City_ID='" + From_City_ID + "',@To_City_ID='" + To_City_ID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Calculate_buildability(string ProjectID, string Project_Chronology_ID, string Land_ID, string CompanyFeedChannelID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("Exec quantum.dbo.Calculate_buildability @Land_ID='" + Land_ID + "',@ProjectID='" + ProjectID + @"',
                                                        @Project_Chronology_ID='" + Project_Chronology_ID + "',@CompanyFeedChannelID ='" + CompanyFeedChannelID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Show_Buildability(string ProjectID, string Project_Chronology_ID, string Land_ID, string CompanyFeedChannelID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable("Exec quantum.dbo.Show_Buildability @Land_ID='" + Land_ID + "',@Project_ID='" + ProjectID + @"',
                                                        @Project_Chronology_ID='" + Project_Chronology_ID + "',@CompanyFeedChannelID ='" + CompanyFeedChannelID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insert_update_Approval_Category(string Approval_Category_ID, string Approval_Category, string ActionType)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"Exec quantum.dbo.insert_update_Approval_Category @Approval_Category_ID='" + Approval_Category_ID + @"',
                                                        @Approval_Category='" + Approval_Category + "',@ActionType='" + ActionType + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insert_update_Approval_Status(string Approval_Status_ID, string Approval_Status, string ActionType)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"Exec quantum.dbo.insert_update_Approval_Status @Approval_Status_ID='" + Approval_Status_ID + @"',
                                                        @Approval_Status='" + Approval_Status + "',@ActionType='" + ActionType + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insert_update_Approval_Cost_Basis(string Approval_Cost_Basis_ID, string Approval_Cost_Basis, string ActionType)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"Exec quantum.dbo.insert_update_Approval_Cost_Basis @Approval_Cost_Basis_ID='" + Approval_Cost_Basis_ID + @"',
                                                        @Approval_Cost_Basis='" + Approval_Cost_Basis + "',@ActionType='" + ActionType + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult insert_update_Approval_Risk(string Approval_Risk_ID, string Approval_Risk, string ActionType)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"Exec quantum.dbo.insert_update_Approval_Risk @Approval_Risk_ID='" + Approval_Risk_ID + @"',
                                                        @Approval_Risk='" + Approval_Risk + "',@ActionType='" + ActionType + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insert_update_Approval_Types(string Approval_Category_ID, string Approval_Type_ID, string DCR_ID, string DCR_Rule_ID,
                                                                    string Approval_Type_Abbre, string Approval_Type_Desc, string Sort_Order,
                                                                    string ActionType, string DCR_Zone_ID, string Project_Type_ID,
                                                                    string Country_ID, string State_ID, string City_ID, string Working_Days_Required,
                                                                    string Validity_Period_Years, string Validity_Period_Months, string Validity_Period_Days,
                                                                    string After_Approval_Category_ID, string After_Approval_Type_ID, string Authority_FeedChannel_ID, string Album_ID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"Exec quantum.dbo.insert_update_Approval_Types @Approval_Category_ID ='" + Approval_Category_ID + @"',
                                                  @Approval_Type_ID ='" + Approval_Type_ID + "',@DCR_ID ='" + DCR_ID + "',@DCR_Rule_ID ='" + DCR_Rule_ID + @"',
                                                  @Approval_Type_Abbre ='" + Approval_Type_Abbre + "',@Approval_Type_Desc ='" + Approval_Type_Desc + @"',
                                                  @Sort_Order ='" + Sort_Order + "',@ActionType='" + ActionType + "',@DCR_Zone_ID='" + DCR_Zone_ID + "',@Project_Type_ID='" + Project_Type_ID + @"',
                                                  @Country_ID='" + Country_ID + "', @State_ID='" + State_ID + "', @City_ID='" + City_ID + @"',
                                                  @Working_Days_Required='" + Working_Days_Required + "', @Validity_Period_Years='" + Validity_Period_Years + @"',
                                                  @Validity_Period_Months='" + Validity_Period_Months + "',@Validity_Period_Days='" + Validity_Period_Days + @"',
                                                  @After_Approval_Category_ID ='" + After_Approval_Category_ID + "',@After_Approval_Type_ID='" + After_Approval_Type_ID + @"',
                                                  @Authority_FeedChannel_ID= '" + Authority_FeedChannel_ID + "',@Album_ID='" + Album_ID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insert_update_Approval_Cost(string Approval_Category_ID, string Approval_Type_ID,
                                                                    string Approval_Cost_Basis_ID, string Approval_Rate_Currency_ID, string Approval_Rate, string Effective_Date, string ActionType)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"Exec quantum.dbo.insert_update_Approval_Cost @Approval_Category_ID ='" + Approval_Category_ID + "',@Approval_Type_ID ='" + Approval_Type_ID + @"',
                                                        @Approval_Rate_Currency_ID='" + Approval_Rate_Currency_ID + "',@Approval_Cost_Basis_ID ='" + Approval_Cost_Basis_ID + @"',
                                                        @Approval_Rate ='" + Approval_Rate + "',@Effective_Date='" + Effective_Date + "',@ActionType='" + ActionType + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insert_update_Project_Approvals(string CompanyFeedChannelID, string Project_ID, string Land_ID, string Project_Chronology_ID,
                                                            string Approval_Category_ID, string Approval_Type_ID, string Applied_On, string Status_Date,
                                                            string Expiry_Date, string Expected_Date, string Approval_Status_ID, string Approval_Cost,
                                                            string Approval_Cost_Paid, string Approval_Risk_ID, string Remarks, string Sort_Order,
                                                            string ActionType, string Album_ID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"Exec quantum.dbo.insert_update_Project_Approvals @CompanyFeedChannelID ='" + CompanyFeedChannelID + "',@Project_ID ='" + Project_ID + @"',
                                                        @Land_ID ='" + Land_ID + "',@Project_Chronology_ID ='" + Project_Chronology_ID + "',@Approval_Category_ID ='" + Approval_Category_ID + @"',
                                                        @Approval_Type_ID ='" + Approval_Type_ID + "',@Applied_On ='" + Applied_On + "',@Status_Date ='" + Status_Date + @"',
								                        @Expected_Date ='" + Expected_Date + "',@Expiry_Date ='" + Expiry_Date + "',@Approval_Status_ID ='" + Approval_Status_ID + @"',
                                                        @Approval_Cost ='" + Approval_Cost + "',@Approval_Cost_Paid ='" + Approval_Cost_Paid + "',@Approval_Risk_ID ='" + Approval_Risk_ID + @"',
								                        @Remarks ='" + Remarks + "',@Sort_Order ='" + Sort_Order + "',@ActionType ='" + ActionType + "',@Album_ID='" + Album_ID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insert_update_Project_Approvals_Validity(string CompanyFeedChannelID, string Project_ID, string Land_ID, string Project_Chronology_ID,
            string Approval_Category_ID, string Approval_Type_ID, string Approval_Condition, string Approval_Condition_Remarks, string ActionType)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"Exec quantum.dbo.insert_update_Project_Approvals_Validity @CompanyFeedChannelID ='" + CompanyFeedChannelID + @"',
                                                        @Project_ID ='" + Project_ID + "',@Land_ID ='" + Land_ID + "',@Project_Chronology_ID ='" + Project_Chronology_ID + @"',
                                                        @Approval_Category_ID ='" + Approval_Category_ID + "',@Approval_Type_ID ='" + Approval_Type_ID + @"',
                                                        @Approval_Condition ='" + Approval_Condition + "',@Approval_Condition_Remarks ='" + Approval_Condition_Remarks + "',@ActionType='" + ActionType + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insert_update_Document_Category(string Document_Category_ID, string Document_Category_Desc, string ActionType)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"Exec quantum.dbo.insert_update_Document_Category @Document_Category_ID='" + Document_Category_ID + "',@Document_Category_Desc='" + Document_Category_Desc + @"',
                                                        @ActionType='" + ActionType + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insert_update_Document_Type(string Document_Category_ID, string Document_Type_ID, string Document_Type_Desc, string ActionType)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"Exec quantum.dbo.insert_update_Document_Type @Document_Category_ID='" + Document_Category_ID + "',@Document_Type_Desc='" + Document_Type_Desc + @"',
                                                        @Document_Type_ID='" + Document_Type_ID + "',@ActionType='" + ActionType + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insert_update_DCR_Documents(string DCR_ID, string DCR_Rule_ID, string Document_Category_ID, string Document_Type_ID, string Document_Feed_ID,
                                                              string Document_Date, string Document_Description, string ActionType)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"Exec quantum.dbo.insert_update_DCR_Documents @DCR_ID='" + DCR_ID + "',@DCR_Rule_ID ='" + DCR_Rule_ID + @"',
                                                        @Document_Category_ID ='" + Document_Category_ID + "',@Document_Type_ID ='" + Document_Type_ID + "',@Document_Feed_ID ='" + Document_Feed_ID + @"',
                                                        @Document_Date ='" + Document_Date + "',@Document_Description ='" + Document_Description + "',@ActionType='" + ActionType + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult insert_update_Project_Land_Chronology_Documents(string Company_FeedChannel_ID, string Project_ID, string Land_ID, string Project_Chronology_ID, string Document_Category_ID,
            string Document_Type_ID, string Document_Feed_ID, string Document_Date, string Document_Description, string ActionType)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"Exec quantum.dbo.insert_update_Project_Land_Chronology_Documents @Company_FeedChannel_ID ='" + Company_FeedChannel_ID + @"',
                                                        @Project_ID ='" + Project_ID + "',@Land_ID ='" + Land_ID + "',@Project_Chronology_ID ='" + Project_Chronology_ID + @"',
                                                        @Document_Category_ID ='" + Document_Category_ID + "',@Document_Type_ID ='" + Document_Type_ID + "',@Document_Feed_ID ='" + Document_Feed_ID + @"',
                                                        @Document_Date ='" + Document_Date + "',@Document_Description='" + Document_Description + "',@ActionType='" + ActionType + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult insert_update_Project_Approvals_Documents(string Company_FeedChannel_ID, string Project_ID, string Land_ID, string Project_Chronology_ID,
            string Document_Category_ID,
           string Approval_Category_ID, string Approval_Type_ID, string Document_Type_ID, string Document_Date, string Document_Description,
           string Approval_Document_Feed_ID, string ActionType)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"Exec quantum.dbo.insert_update_Project_Approvals_Documents @Company_FeedChannel_ID ='" + Company_FeedChannel_ID + @"',
                                                        @Project_ID ='" + Project_ID + "',@Land_ID ='" + Land_ID + "',@Project_Chronology_ID ='" + Project_Chronology_ID + @"',
                                                        @Approval_Category_ID ='" + Approval_Category_ID + "',@Approval_Type_ID ='" + Approval_Type_ID + @"',
                                                        @Document_Category_ID ='" + Document_Category_ID + "',@Document_Type_ID ='" + Document_Type_ID + @"',
                                                        @Document_Date ='" + Document_Date + "',@Document_Description ='" + Document_Description + @"',
                                                        @Approval_Document_Feed_ID ='" + Approval_Document_Feed_ID + "',@ActionType='" + ActionType + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insert_update_Approval_Documents(string Approval_Category_ID, string Approval_Type_ID, string Document_Category_ID, string Document_Type_ID,
                                                            string Approval_Type_Circular_Date, string Approval_Type_Circular_Desc, string Document_Feed_ID, string ActionType)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"Exec quantum.dbo.insert_update_Approval_Documents @Approval_Category_ID ='" + Approval_Category_ID + @"',
                                                        @Approval_Type_ID ='" + Approval_Type_ID + "',@Document_Category_ID ='" + Document_Category_ID + @"',
                                                        @Document_Type_ID ='" + Document_Type_ID + "',@Approval_Type_Circular_Date ='" + Approval_Type_Circular_Date + @"',
                                                        @Approval_Type_Circular_Desc ='" + Approval_Type_Circular_Desc + "',@Document_Feed_ID ='" + Document_Feed_ID + @"',
                                                        @ActionType='" + ActionType + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [System.Web.Mvc.HttpPost]
        public async Task<ActionResult> PostToPage(string PageID, string AccessToken, string FeedText)
        {
            string pageId = PageID;
            string pageAccessToken = AccessToken;
            string message = FeedText;

            using (var client = new HttpClient())
            {
                var postUrl = $"https://graph.facebook.com/{pageId}/feed";

                var parameters = new FormUrlEncodedContent(new[]
                {
                new KeyValuePair<string, string>("message", message),
                new KeyValuePair<string, string>("access_token", pageAccessToken)
            });

                var response = await client.PostAsync(postUrl, parameters);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    return Content("Post successful: " + responseContent);
                }
                else
                {
                    return Content("Failed to post: " + responseContent);
                }
            }
        }

        [System.Web.Mvc.HttpPost]
        public async Task<ActionResult> PostPhotoToPage(string PageID, string AccessToken, string FeedText,string FileUrl)
        {
            string pageId = PageID;
            string pageAccessToken = AccessToken;
            string imageUrl = FileUrl;
            string caption = FeedText;

            using (var client = new HttpClient())
            {
                var url = $"https://graph.facebook.com/{pageId}/photos";

                var parameters = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("url", imageUrl), // Or use "source" for binary upload
                    new KeyValuePair<string, string>("caption", caption),
                    new KeyValuePair<string, string>("access_token", pageAccessToken)
                });

                var response = await client.PostAsync(url, parameters);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                    return Content("Photo posted: " + responseContent);
                else
                    return Content("Photo post failed: " + responseContent);
            }
        }

        public async Task<ActionResult> PostVideoOnFacebook(string PageID,string AccessToken,string FileUrl,string FeedText)
        {
            string pageId = PageID;
            string pageAccessToken = AccessToken;
            string videoUrl = FileUrl; // Replace with actual video URL
            string title = FeedText;
            string description = "Video uploaded via binary stream from URL";

            // Step 1: Download the video from the URL
            byte[] videoBytes;
            using (var httpClient = new HttpClient())
            {
                try
                {
                    videoBytes = await httpClient.GetByteArrayAsync(videoUrl);
                }
                catch (Exception ex)
                {
                    return Content("Failed to download video: " + ex.Message);
                }
            }

            // Step 2: Upload to Facebook as binary
            using (var fbClient = new HttpClient())
            using (var content = new MultipartFormDataContent())
            {
                var byteArrayContent = new ByteArrayContent(videoBytes);
                content.Add(byteArrayContent, "source", "video.mp4"); // Give the file a name
                content.Add(new StringContent(title), "title");
                content.Add(new StringContent(description), "description");
                content.Add(new StringContent(pageAccessToken), "access_token");

                string uploadUrl = $"https://graph.facebook.com/{pageId}/videos";

                var response = await fbClient.PostAsync(uploadUrl, content);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                    return Content("Video posted: " + responseBody);
                else
                    return Content("Upload failed: " + responseBody);
            }
        }

        
        //public DataTable insert_update_crm_social_media_group_connections(string ConnectionID)
        //{
        //    DataTable dt = con.GetRecordWithDataTable(@"declare @GroupID int='"+ GroupID + @"';exec glivebooks.dbo.crm_insert_update_crm_social_media_social_groups 
        //                                @ActionType='" + ActionType + @"',
        //                                @GroupID =@GroupID output,@GroupName ='" + GroupName + "',@Group_Description ='" + GroupDesc + @"',
        //                                @FeedChannelID ='" + FeedChannelID + "',@LinkedFeedChannelID='"+ LinkedFeedChannelID + @"',
        //                                @SocialMediaSystemID='"+ SocialMediaSystemID + "';select @GroupID as GroupID");
        //}
        //public async Task<ActionResult> ShareSocialGroup(string ConnectionID,string FeedID)
        //{

        //}
        //public void ShareToSocialMedia(List<SocialApp> socialApps)
        //{
        //    string feedId = HttpContext.Current.Request["post-dot-option"]?["FeedID"];
        //    string userFeedChannelId = HttpContext.Current.Request["user_FeedChannelID"];
        //    string contactId = HttpContext.Current.Request["customer_applicant"];

        //    var feedObj = GetAllFeedsDetailsForJsonFeeds(contactId, "", "", feedId);
        //    string feedObjectType = string.Empty;
        //    string mediaLink = string.Empty;
        //    string feedText = string.Empty;
        //    string fbApi = "/me/feed";

        //    if (feedObj._AllFeeds.Any())
        //    {
        //        var obj = feedObj._AllFeeds.First();
        //        feedText = obj.FeedText;
        //        feedObjectType = obj.FeedObjectType;

        //        if (obj.MediaShow)
        //        {
        //            if (feedObjectType == "Photo" || feedObjectType == "Media")
        //            {
        //                if (obj._FeedObjectFilePath[0].FeedObjectType == "Photo" ||
        //                    feedObjectType == "Photo" ||
        //                    obj._FeedObjectFilePath[0].FeedObjectType == "Video Clip" ||
        //                    obj._FeedObjectFilePath[0].FeedObjectType == "Short Videos")
        //                {
        //                    mediaLink = obj._FeedObjectFilePath[0].FeedObjectFilePath;
        //                    feedObjectType = obj._FeedObjectFilePath[0].FeedObjectType;

        //                    if (feedObjectType == "Video Clip" || feedObjectType == "Short Videos")
        //                    {
        //                        mediaLink = obj._FeedObjectFilePath[0].OriginalFeedObjectFilePath;
        //                    }
        //                }
        //                fbApi = "/me/photos";
        //            }
        //            else if (feedObjectType == "Doc")
        //            {
        //                fbApi = "/me/photos";
        //                mediaLink = obj._FeedObjectFilePath[0].FeedObjectFilePath;
        //            }
        //            else if (feedObjectType == "Video Clip" || feedObjectType == "Short Videos")
        //            {
        //                fbApi = "/me/photos";
        //                mediaLink = obj._FeedObjectFilePath[0].FeedObjectFilePath;
        //            }
        //        }
        //    }

        //    foreach (var app in socialApps)
        //    {
        //        var accessToken = app.AccessToken;
        //        var socialMediaName = app.SocialMediaName;
        //        var pageId = app.PageId;

        //        if (socialMediaName == "Facebook")
        //        {
        //            if (feedObjectType == "Video Clip" || feedObjectType == "Short Videos")
        //            {
        //                PublishVideo(mediaLink, accessToken, pageId, feedText);
        //            }
        //            else if (feedObjectType == "Doc" || feedObjectType == "Photo")
        //            {
        //                PostImageOnFacebook(pageId, accessToken, feedText, mediaLink);
        //            }
        //            else
        //            {
        //                PostTextOnFacebook(pageId, accessToken, feedText);
        //            }
        //        }
        //        else if (socialMediaName == "Linkedin")
        //        {
        //            var accessTokenLinkedIn = app.ContactSocialAccessToken;
        //            var socialMediaId = app.SocialMediaSystemId;
        //            var author = $"urn:li:person:{socialMediaId}";
        //            string postId = string.Empty;

        //            if (feedObjectType == "Text")
        //            {
        //                postId = PostToLinkedIn(accessTokenLinkedIn, feedText, author);
        //            }
        //            else if (feedObjectType == "Photo")
        //            {
        //                postId = PostImageToLinkedIn(accessTokenLinkedIn, mediaLink, author, feedText);
        //            }
        //            else if (feedObjectType == "Video Clip" || feedObjectType == "Short Videos")
        //            {
        //                postId = PostVideoToLinkedIn(accessTokenLinkedIn, mediaLink, author, feedText);
        //            }

        //            InsertUpdateCrmSocialMediaPosts("Insert", "0", userFeedChannelId, feedId, socialMediaId, postId);
        //        }
        //        else if (socialMediaName == "YouTube")
        //        {
        //            var accessTokenYT = app.ContactSocialAccessToken;
        //            var socialMediaId = app.SocialMediaSystemId;
        //            string postId = string.Empty;

        //            if (feedObjectType == "Video Clip" || feedObjectType == "Short Videos")
        //            {
        //                postId = PostVideoToYouTube(accessTokenYT, mediaLink, feedText, feedText);
        //            }

        //            InsertUpdateCrmSocialMediaPosts("Insert", "0", userFeedChannelId, feedId, socialMediaId, postId);
        //        }
        //        else if (socialMediaName == "X (Twitter)")
        //        {
        //            var accessTokenX = app.ContactSocialAccessToken;
        //            var socialMediaId = app.SocialMediaSystemId;
        //            string postId = string.Empty;

        //            if (feedObjectType == "Text")
        //            {
        //                postId = PostTextTweetWithOAuth2(feedText, accessTokenX);
        //            }
        //            else if (feedObjectType == "Photo")
        //            {
        //                // Replace with PostImageToTwitter if you implement
        //                postId = PostImageToLinkedIn(accessTokenX, mediaLink, $"urn:li:person:{socialMediaId}", feedText);
        //            }
        //            else if (feedObjectType == "Video Clip" || feedObjectType == "Short Videos")
        //            {
        //                // Replace with PostVideoToTwitter if you implement
        //                postId = PostVideoToLinkedIn(accessTokenX, mediaLink, $"urn:li:person:{socialMediaId}", feedText);
        //            }

        //            InsertUpdateCrmSocialMediaPosts("Insert", "0", userFeedChannelId, feedId, socialMediaId, postId);
        //        }
        //    }
        //}

    }
}