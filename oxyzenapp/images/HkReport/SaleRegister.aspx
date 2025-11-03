<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SaleRegister.aspx.cs" Inherits="oxyzenapp.HkReport.SaleRegister" %>

<%@ register assembly="Microsoft.ReportViewer.WebForms, Version=11.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:ScriptManager runat="server"></asp:ScriptManager>
            <rsweb:reportviewer runat="server"></rsweb:reportviewer>
        </div>
    </form>
</body>
</html>
