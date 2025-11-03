using Microsoft.Reporting.WebForms;
using Newtonsoft.Json;
using OxyzenHomes.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace oxyzenapp.HkReport
{
    public partial class Task_Report : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //List<HisabKitabTransactions> list1 = new List<HisabKitabTransactions>();

                //list1.Add(new HisabKitabTransactions()
                //{
                //    test3 ="mukesh",
                //    test2 = "mohan",


                //});
                string json = "[{\"test3\":\"dfg\",\"test2\":\"Jorge\"}]";
                var data = (DataTable)JsonConvert.DeserializeObject(json, (typeof(DataTable)));
                var report = new LocalReport();
                report.SetBasePermissionsForSandboxAppDomain(new PermissionSet(PermissionState.Unrestricted));
                ReportViewer1.LocalReport.ReportPath = Server.MapPath("TaskReport.rdlc");
                ReportDataSource datasource = new ReportDataSource("DataSet1", data);
                ReportViewer1.LocalReport.DataSources.Clear();
                ReportViewer1.LocalReport.DataSources.Add(datasource);


            }

            

        }
    public static string TaskDataPrint(string data)
        {

            string x = data;

            return "d";

        }
    }
}