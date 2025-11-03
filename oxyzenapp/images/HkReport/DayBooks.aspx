<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DayBooks.aspx.cs" Inherits="oxyzenapp.HkReport.DayBooks" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
     <form id="form1" runat="server">
        <div>        
            <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>  
            <rsweb:ReportViewer ID="ReportViewer1" runat="server" Height="725px" Width="1185px">               
            </rsweb:ReportViewer>                 
        </div>
    </form>
</body>
</html>
