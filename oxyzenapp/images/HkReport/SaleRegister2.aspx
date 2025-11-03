<%@ register assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SaleRegister2.aspx.cs" Inherits="oxyzenapp.HkReport.SaleRegister2"%>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:ScriptManager runat="server"  ID="ScriptManager1"></asp:ScriptManager>
            <rsweb:reportviewer runat="server" ID="ReportViewer1" Height="582px" Width="1658px"></rsweb:reportviewer>
        </div>
    </form>
</body>
</html>
