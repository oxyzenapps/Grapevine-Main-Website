//using iTextSharp.tool.xml.html;
using Newtonsoft.Json;
using oxyzenapp.Helpers;
using oxyzenapp.Models;
using OxyzenHomes;
using OxyzenHomes.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Web.Http;
using System.Web.Mvc;

namespace oxyzenapp.Controllers
{
    public class DashboardsController : Controller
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

        public ActionResult insert_update_Dashboard(string ActionType, string Dashboard_ID, string Dashboard_Name,
                    string User_FeedChannel_ID, string Entity_FeedChannel_ID, string Is_Active, string Layout_ID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();

            DataTable dt = con.GetRecordWithDataTable(@"Exec Dashboards.dbo.insert_update_Dashboard @Action='" + ActionType + "',@Layout_ID ='" + Layout_ID + @"',
                                                        @Dashboard_ID='" + Dashboard_ID + "',@Dashboard_Name=N'" + Dashboard_Name + @"',
                                                        @User_FeedChannel_ID=N'" + User_FeedChannel_ID + "',@Entity_FeedChannel_ID='" + Entity_FeedChannel_ID + @"',
                                                        @Is_Active='" + Is_Active + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insert_update_Dashboard_Layout(string ActionType, string Layout_ID, string Layout_Name,
            string DesktopHTML, string MobileHTML, string LoginFeedChannelID, string EntityFeedChannelID, string Dashboard_ID, string InputPlacement)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();

            DataTable dt = con.GetRecordWithDataTable(@"Exec Dashboards.dbo.insert_update_Dashboard_Layout @ActionType='" + ActionType + "',@Layout_ID ='" + Layout_ID + @"',
                                                        @Layout_Name='" + Layout_Name + "',@DesktopHTML=N'" + DesktopHTML + @"',
                                                        @MobileHTML=N'" + MobileHTML + "',@FeedChannelID='" + LoginFeedChannelID + @"',
                                                        @EntityFeedChannelID='" + EntityFeedChannelID + "',@Dashboard_ID='" + Dashboard_ID + @"',
                                                        @Input_Placement='"+ InputPlacement +"' ");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insert_update_Parameter_Types(string ActionType, string Parameter_Type_ID, string Parameter_Type)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();

            DataTable dt = con.GetRecordWithDataTable(@"Exec Dashboards.dbo.insert_update_Parameter_Types @Action='" + ActionType + @"',
                                                        @Parameter_Type_ID='" + Parameter_Type_ID + "',@Parameter_Type='" + Parameter_Type + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        [System.Web.Http.HttpPost]
        [ValidateInput(false)]
        public ActionResult insert_update_Layout_Parameters(string ActionType, string Layout_ID, string DivID, string Parameter_Name, string Parameter_ID, string Parameter_Type_ID, string Option_String, string Procedure_Name_For_Dynamic_Options, string Parameter_String, string Default_Value, string Dashboard_ID, string Generated_HTML)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();

            // Decode the Base64 HTML string before using it in the query
            if (!string.IsNullOrEmpty(Generated_HTML))
            {
                try
                {
                    byte[] data = System.Convert.FromBase64String(Generated_HTML);
                    Generated_HTML = System.Text.Encoding.UTF8.GetString(data);
                }
                catch (System.FormatException)
                {
                    // This will handle cases where the string might not be Base64 encoded.
                    // It will just proceed with the original string.
                }
            }

            DataTable dt = con.GetRecordWithDataTable(@"Exec Dashboards.dbo.insert_update_Layout_Parameters @ActionType='" + ActionType + "',@Layout_ID ='" + Layout_ID + @"',
                      @DivID='" + DivID + "',@ParameterID='" + Parameter_ID + "',@ParameterName=N'" + Parameter_Name + @"',
                      @Parameter_Type_ID='" + Parameter_Type_ID + "',@Option_String='" + Option_String + @"',
                      @Procedure_Name_For_Dynamic_Options='" + Procedure_Name_For_Dynamic_Options + @"',
                      @Parameter_String='" + Parameter_String + "',@Default_Value='" + Default_Value + "',@Dashboard_ID='" + Dashboard_ID + @"',
                      @Generated_HTML='" + Generated_HTML + "' "); // Using the now-decoded HTML
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insert_update_Layout_Elements(string ActionType, string Layout_ID, string DivID, string Graph_Type_ID, string Graph_Properties_Json,
                                                        string ProcedureName, string Parameter_String, string Category_Field_Name, string Calling_Type, string Dashboard_ID, string GraphTitle, string DisplayGraphName,string axis_name, string download_button_enable, string kpi_graph_icon_image, string kpi_display_font_size, string kpi_graph_style_type, string kpi_graph_titles, string input_parameters_collected_at)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();

            DataTable dt = con.GetRecordWithDataTable(@"
            Exec Dashboards.dbo.insert_update_Layout_Elements
                @ActionType = '" + ActionType + @"',
                @Layout_ID = '" + Layout_ID + @"',
                @DivID = '" + DivID + @"',
                @Graph_Type_ID = '" + Graph_Type_ID + @"',
                @Graph_Properties_Json = '" + Graph_Properties_Json + @"',
                @ProcedureName = '" + ProcedureName + @"',
                @Parameter_String = '" + Parameter_String + @"',
                @Category_Field_Name = '" + Category_Field_Name + @"',
                @Calling_Type = '" + Calling_Type + @"',
                @Dashboard_ID = '" + Dashboard_ID + @"',
                @Graph_Title = '" + GraphTitle + @"',
                @Display_Graph_Name = '" + DisplayGraphName + @"',
                @Axis_Name = '" + axis_name + @"',
                @Download_Button_Enable = '" + download_button_enable + @"',
                @kpi_graph_icon_image = '" + kpi_graph_icon_image + @"',
                @kpi_display_font_size = '" + kpi_display_font_size + @"',
                @kpi_graph_style_type = '" + kpi_graph_style_type + @"',
                @kpi_graph_titles = '" + kpi_graph_titles + @"',
                @input_parameters_collected_at = '" + input_parameters_collected_at + @"'
            ");


            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insert_update_Layout_Element_Columns(string ActionType, string Layout_ID, string DivID, string Column_Name, string Bar_Color,
                                                       string Bar_Title, string Text_Field, string Dashboard_ID, string Column_Style)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();

            DataTable dt = con.GetRecordWithDataTable(@"Exec Dashboards.dbo.insert_update_Layout_Element_Columns @ActionType='" + ActionType + "',@Layout_ID ='" + Layout_ID + @"',
                                                        @DivID='" + DivID + "',@Column_Name='" + Column_Name + "',@Bar_Color='" + Bar_Color + @"',
                                                        @Bar_Title='" + Bar_Title + "',@Text_Field='" + Text_Field + @"',@Dashboard_ID='" + Dashboard_ID + "',@Column_Style=N'" + Column_Style + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult exec_Dynamic_Proc(string Procedure_Name)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();

            DataTable dt = con.GetRecordWithDataTable(@"" + Procedure_Name + "");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ConvertJsonString(string jsonString)
        {
            dynamic obj = JsonConvert.DeserializeObject<dynamic>(jsonString);
            var jsondata = JsonConvert.SerializeObject(obj);
            return Json(jsondata, JsonRequestBehavior.AllowGet);

        }
        public ActionResult insert_update_Graph_Type(string ActionType, string Graph_Type_ID, string Graph_Type)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();

            DataTable dt = con.GetRecordWithDataTable(@"Exec Dashboards.dbo.insert_update_Graph_Type @Action='" + ActionType + "',@Graph_Type_ID ='" + Graph_Type_ID + @"',
                                                        @Graph_Type='" + Graph_Type + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insert_update_Layout_Events(string ActionType, string Calling_Layout_ID, string DivID, string Called_Layout_ID, string Column_Name, string Dashboard_ID)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();

            DataTable dt = con.GetRecordWithDataTable(@"Exec Dashboards.dbo.insert_update_Layout_Events @Action ='" + ActionType + @"',
                                                        @Calling_Layout_ID ='" + Calling_Layout_ID + "',@DivID ='" + DivID + @"',
                                                        @Called_Layout_ID ='" + Called_Layout_ID + "',@Column_Name='" + Column_Name + "',@Dashboard_ID='" + Dashboard_ID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insert_update_Dashboard_Dynamic_Table_Style(string ActionType, string Layout_ID, string DivID,
                                                    string Header_Row, string Header_Row_Color, string Header_Font_Color, string Header_Font_Weight,
                                                    string Footer_Row, string Footer_Row_Color, string Footer_Font_Color, string Footer_Font_Weight,
                                                    string Banded_Row, string Banded_Odd_Row_Color, string Banded_Even_Row_Color,
                                                    string Row_Color, string Font_Color, string Font_Weight)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();

            DataTable dt = con.GetRecordWithDataTable(@"Exec Dashboards.dbo.insert_update_Dashboard_Dynamic_Table_Style @ActionType ='" + ActionType + @"',
                                                        @Layout_ID='" + Layout_ID + "',@DivID='" + DivID + "' ,@Header_Row='" + Header_Row + "' ,@Header_Row_Color='" + Header_Row_Color + @"' ,
                                                        @Header_Font_Color='" + Header_Font_Color + "' ,@Header_Font_Weight='" + Header_Font_Weight + @"',
                                                        @Footer_Row='" + Footer_Row + "' ,@Footer_Row_Color='" + Footer_Row_Color + @"',
                                                        @Footer_Font_Color='" + Footer_Font_Color + "' ,@Footer_Font_Weight ='" + Footer_Font_Weight + @"',
                                                        @Banded_Row='" + Banded_Row + "' ,@Banded_Odd_Row_Color='" + Banded_Odd_Row_Color + @"' ,
                                                        @Banded_Even_Row_Color='" + Banded_Even_Row_Color + "' ,@Row_Color='" + Row_Color + @"',
                                                        @Font_Color='" + Font_Color + "' ,@Font_Weight='" + Font_Weight + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insert_update_Layout_Parameters_Filter_Data(string EntityFeedChannelID, string LoginFeedChannelID, string Layout_ID, string Dashboard_ID, string DivID, string Parameter_ID, string value, string ActionType)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();

            DataTable dt = con.GetRecordWithDataTable(@"Exec Dashboards.dbo.insert_update_Layout_Parameters_Filter_Data @Action='" + ActionType + "',@Layout_ID ='" + Layout_ID + @"',
                                        @Dashboard_ID='" + Dashboard_ID + "' ,@value='" + value + "',@Parameter_ID='" + Parameter_ID + "',@DivID ='" + DivID + @"',
                                        @Login_FeedChannel_ID=N'" + LoginFeedChannelID + "',@Entity_FeedChannel_ID='" + EntityFeedChannelID + "'");
            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult insert_update_Dashboard_Dynamic_Graph_Style(string ActionType, string Layout_ID, string DivID, string Background_Color, string Font_Color,
            string Font_Family, string Title_Font_Size, string Axis_Label_Color, string Axis_Label_Font_Size,
            string Legend_Position, string Border_Color, string Border_Width)
        {
            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();

            DataTable dt = con.GetRecordWithDataTable(@"
            Exec Dashboards.dbo.insert_update_Dashboard_Dynamic_Graph_Style
                @ActionType = '" + ActionType + @"',
                @Layout_ID = '" + Layout_ID + @"',
                @DivID = '" + DivID + @"',
                @Background_Color = '" + Background_Color + @"',
                @Font_Color = '" + Font_Color + @"',
                @Font_Family = '" + Font_Family + @"',
                @Title_Font_Size = '" + Title_Font_Size + @"',
                @Axis_Label_Color = '" + Axis_Label_Color + @"',
                @Axis_Label_Font_Size = '" + Axis_Label_Font_Size + @"',
                @Legend_Position = '" + Legend_Position + @"',
                @Border_Color = '" + Border_Color + @"',
                @Border_Width = '" + Border_Width + @"'
            ");

            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        public ActionResult insert_update_Layout_Buttons(string ActionType,string Layout_ID,string DivID,string ButtonType,string ButtonNameList,string ButtonDisplayColor,string ButtonLocation)
        {
            // normalize & basic escaping (same style as the rest of controller)
            ActionType = ActionType ?? "";
            Layout_ID = Layout_ID ?? "0";
            DivID = DivID ?? "";
            ButtonType = (ButtonType ?? "").Replace("'", "''");
            ButtonNameList = (ButtonNameList ?? "").Replace("'", "''");         // may contain labels like "For Rent|rent"
            ButtonDisplayColor = (ButtonDisplayColor ?? "").Replace("'", "''");  // "#1976d2" or "blue"
            ButtonLocation = (ButtonLocation ?? "top").Replace("'", "''");

            UI_ACTION_RESULT actionResult = new UI_ACTION_RESULT();
            DataTable dt = con.GetRecordWithDataTable(@"
            Exec Dashboards.dbo.insert_update_Layout_Buttons
            @ActionType         = '" + ActionType + @"',
            @Layout_ID          = '" + Layout_ID + @"',
            @DivID              = '" + DivID + @"',
            @ButtonType         = '" + ButtonType + @"',
            @ButtonNameList     = N'" + ButtonNameList + @"',
            @ButtonDisplayColor = '" + ButtonDisplayColor + @"',
            @ButtonLocation     = '" + ButtonLocation + @"'
            ");

            var jsondata = JsonHelper.ConvertDataTableToJsonString(dt);
            actionResult.result.Add(jsondata);

            var result = new { ActionResult = actionResult };
            return Json(result, JsonRequestBehavior.AllowGet);
        }


    }
}