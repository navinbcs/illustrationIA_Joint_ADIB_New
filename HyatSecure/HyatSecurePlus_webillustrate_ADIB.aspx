<%@ Page Title="" Language="C#" MasterPageFile="~/Hyat/Hyat.master"  AutoEventWireup="true" CodeFile="HyatSecurePlus_webillustrate_ADIB.aspx.cs" Inherits="HyatSecurePlus_webillustrate_ADIB" %>

<%@ Register assembly="Microsoft.ReportViewer.WebForms, Version=11.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
</asp:ScriptManager>
    <rsweb:ReportViewer ID="reportViewer1" runat="server">
</rsweb:ReportViewer>
</asp:Content>

