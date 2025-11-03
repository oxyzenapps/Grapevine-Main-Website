<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ProfitLossAccount.aspx.cs" Inherits="oxyzenapp.HkReport.Profit_Loss" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<!DOCTYPE html>
<html lang="en">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
       <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <meta name="mobile-web-app-capable" content="yes">
    <title></title>
    <style type="text/css">
        #form1 {
            width: 700px;
            height: 769px;
            margin-bottom: 190px;
        }
    </style>
    <link href="../workplace_resfile/css/workplace_css.css" rel="stylesheet" />

    <script src="../workplace_resfile/js/jquery.min.js"></script>
</head>
<body>
    <div class="w100 overflow_auto">
     <div class="d-flex alignv">
     <a class="ActiveLink" title="PDF" alt="PDF" onclick="$find('ReportViewer1').exportReport('PDF');" href="javascript:void(0)" style="padding:8px 8px 3px 8px;display:block;white-space:nowrap;text-decoration:none;">PDF</a>
	 <a class="ActiveLink" title="Excel" alt="Excel" onclick="$find('ReportViewer1').exportReport('EXCELOPENXML');" href="javascript:void(0)" style="padding:8px 8px 3px 8px;display:block;white-space:nowrap;text-decoration:none;">Excel</a>
     <a class="ActiveLink" title="Word" alt="Word" onclick="$find('ReportViewer1').exportReport('WORDOPENXML');" href="javascript:void(0)" style="padding:8px 8px 3px 8px;display:block;white-space:nowrap;text-decoration:none;">Word</a>
    </div>
    <form id="form1" runat="server">
        <div style="width: 702px; height: 764px;">
             <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
          <rsweb:ReportViewer ID="ReportViewer1" runat="server" Height="726px" Width="702px">               
            </rsweb:ReportViewer>   
        </div>
    </form>
        </div>
</body>
</html>
    <script>
        $(document).on('click', '.BackTomHome', function ()
        {
           
            window.location.href = "/Home/HisabKitab";

        });
    </script>
