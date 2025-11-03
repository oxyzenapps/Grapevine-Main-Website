using Microsoft.Reporting.WebForms;
using OxyzenHomes.Models;
using System;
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
                List<HisabKitabTransactions> list1 = new List<HisabKitabTransactions>();

                list1.Add(new HisabKitabTransactions()
                {
                    test3 ="mukesh",
                    test2 = "mohan",
         

                });
                //var reportStream = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream("TaskReport.rdlc");
                //localReport.LoadReportDefinition(reportStream);
                var report = new LocalReport();
                report.SetBasePermissionsForSandboxAppDomain(new PermissionSet(PermissionState.Unrestricted));
                ReportViewer1.LocalReport.ReportPath = Server.MapPath("TaskReport.rdlc");
                ReportDataSource datasource = new ReportDataSource("DataSet1", list1);
                ReportViewer1.LocalReport.DataSources.Clear();
                ReportViewer1.LocalReport.DataSources.Add(datasource);

            }
        }
    }
}