<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="GoodsTransferandProductions.aspx.cs" Inherits="oxyzenapp.HkReport.GoodsTransferandProductions" %>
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
            width: 1133px;
            height: 1032px;
            margin-bottom: 190px;
        }
    </style>
</head>
<body style="height: 767px; width: 944px">
     <div>
    <button style="padding: 10px;margin-bottom: 10px;background-color: lightskyblue;color: black;font-size: 21px;" class="w3-round w3-blue BackTomHome">Back</button>
    </div>
    <form id="form1" runat="server">
        <div style="width: 921px; height: 1138px;">
             <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
          <rsweb:ReportViewer ID="ReportViewer1" runat="server" Height="1078px" Width="1007px">               
            </rsweb:ReportViewer>   
        </div>
    </form>
</body>
</html>