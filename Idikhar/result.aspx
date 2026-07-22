<%@ Page Title="" Language="C#" MasterPageFile="~/hyat/hyat2.master" AutoEventWireup="true" CodeFile="result.aspx.cs" Inherits="Idikhar_result" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register assembly="Microsoft.ReportViewer.WebForms, Version=11.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>
<%@ Import Namespace="System.Threading" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
        .auto-style1 {
            height: 30px;
        }
        .auto-style2 {
            width: 28px;
            height: 30px;
        }
        .auto-style3 {
            height: 42px;
            width: 224px;
        }
    </style>
</asp:Content>
<%--<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
</asp:Content>--%>
<%--<%@ Page Language="VB" MasterPageFile="~/webuserspplus/MasterPage3.master" AutoEventWireup="false" CodeFile="result.aspx.vb" Inherits="result" title="Result :: Salama Illustration" %>--%>
<%@ Register Assembly="AjaxControlToolkit"  Namespace="AjaxControlToolkit"   TagPrefix="AjaxToolkit" %>
<%@ Import Namespace="System.Threading" %>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script language="javascript" type="text/javascript">
    // <!CDATA[

    function TABLE1_onclick() {

    }

    // ]]>
</script>

<script runat="server">
//Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
//        If IsPostBack = False Then
//            If Session("disb_uid") = Nothing Then
//                Response.Redirect("~\login.aspx")
//            End If
//            btn_sav.Attributes.Add("OnClick", "window.close();")
//        End If

//    End Sub

</script>

    <script type="text/javascript">
        //write JavaScript code here
        function isNumber(evt) {
            evt = (evt) ? evt : window.event;
            var charCode = (evt.which) ? evt.which : evt.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57)) {
                return false;
            }
            return true;
        }
        </script>

     <asp:UpdateProgress id="UpdateProgress1" AssociatedUpdatePanelID="UpdatePanel1" DynamicLayout="False"
        runat="server">
        <progresstemplate>
<IMG src="../images/ajax-loader3.gif" /> <SPAN style="FONT-FAMILY: Verdana">Loading... Please wait</SPAN> 
</progresstemplate>
    </asp:UpdateProgress>
    <asp:ScriptManager id="ScriptManager1"
        runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel id="UpdatePanel1"
        runat="server">
        <contenttemplate>
<TABLE style="VERTICAL-ALIGN: top; WIDTH: 100%; HEIGHT: 100%; TEXT-ALIGN: left" 
cellSpacing=0 cellPadding=0 border=0><TBODY><TR><TD style="FONT-WEIGHT: bold; FONT-SIZE: 12px;
 FONT-FAMILY: Arial; HEIGHT: 15px; TEXT-ALIGN: center"><asp:Label id="lblplan" runat="server">
 </asp:Label><BR /><asp:Label id="lblerror" runat="server" Visible="False" Font-Bold="True"
  Font-Size="Small" ForeColor="#C00000" Width="600px"></asp:Label></TD></TR><TR>
  <TD width="85%" style="height: 453px"><asp:Panel ID="Panel3" runat="server"><TABLE style="FONT-SIZE: 10px; FONT-FAMILY: Arial" width="100%">
  <TBODY><TR>   <TD style="BORDER-RIGHT: thin ridge; BORDER-TOP: thin ridge;
   VERTICAL-ALIGN: top; BORDER-LEFT: thin ridge; BORDER-BOTTOM: thin ridge; TEXT-ALIGN: left" width="50%">
      <asp:Menu ID="Menu1" Width="216px" runat="server" orientation="Horizontal" StaticEnableDefaultPopOutImage="False"
                OnMenuItemClick="Menu1_MenuItemClick" RenderingMode="Table">
                <Items>
                  
                    <asp:MenuItem ImageUrl="~/Images/Images/life1enabled.jpg" Value="0" Text=""></asp:MenuItem>
       
                   
                </Items>
            </asp:Menu>
           
            <asp:MultiView ID="MultiView1" runat="server" ActiveViewIndex="0" OnActiveViewChanged="MultiView1_ActiveViewChanged">
              
                <asp:View ID="Tab1" runat="server" >
                <TABLE><TBODY><TR><TD style="TEXT-ALIGN: center" colSpan=6><asp:Label style="FONT-WEIGHT: bold; FONT-SIZE: 9px; FONT-FAMILY: arial; TEXT-ALIGN: center" id="Label6" runat="server" Width="176px" Font-Underline="True">LIfe1 Information & Benefits</asp:Label> </TD></TR><TR><TD style="TEXT-ALIGN: left"><asp:Label id="Label1" runat="server" Font-Size="9px" Text="Name " Font-Names="Arial"></asp:Label> </TD><TD style="TEXT-ALIGN: left">:</TD><TD style="WIDTH: 126px; TEXT-ALIGN: left" colSpan=4><asp:Label id="lblname" runat="server" Font-Size="9px" Width="214px" Font-Names="Arial"></asp:Label> </TD></TR><TR><TD style="HEIGHT: 15px; TEXT-ALIGN: left">
                    <asp:Label id="Label3" runat="server" Font-Size="9px" Text="Gender " Font-Names="Arial"></asp:Label> </TD><TD style="HEIGHT: 15px; TEXT-ALIGN: left">:</TD><TD style="WIDTH: 126px; HEIGHT: 15px; TEXT-ALIGN: left"><asp:Label id="lblgender" runat="server" Font-Size="9px" Font-Names="Arial"></asp:Label> </TD><TD style="HEIGHT: 15px; TEXT-ALIGN: left"><asp:Label id="Label4" runat="server" Font-Size="9px" Text="Nationality" Font-Names="Arial"></asp:Label> </TD><TD style="HEIGHT: 15px; TEXT-ALIGN: left">:</TD><TD style="WIDTH: 126px; HEIGHT: 15px; TEXT-ALIGN: left"><asp:Label id="lblnationality" runat="server" Font-Size="9px" Font-Names="Arial"></asp:Label> </TD></TR><TR><TD style="TEXT-ALIGN: left">
                    <asp:Label id="Label2" runat="server" Font-Size="9px" Text="Age " Font-Names="Arial"></asp:Label> </TD><TD style="TEXT-ALIGN: left">:</TD><TD style="WIDTH: 126px; TEXT-ALIGN: left"><asp:Label id="lblage" runat="server" Font-Size="9px" Font-Names="Arial"></asp:Label> </TD><TD style="TEXT-ALIGN: left"><asp:Label id="lblgrowth11" runat="server" Font-Size="9px" Width="85px" Text="Growth Rate (%)" Font-Names="Arial"></asp:Label> </TD><TD style="TEXT-ALIGN: left">:</TD><TD style="WIDTH: 126px; TEXT-ALIGN: left"><asp:Label id="lblgrowth" runat="server" Font-Size="9px" Font-Names="Arial"></asp:Label> </TD></TR><TR><TD style="HEIGHT: 28px; TEXT-ALIGN: left">
                    <asp:Label id="Label11" runat="server" Font-Size="9px" Text="Smoker " Font-Names="Arial"></asp:Label> </TD><TD style="HEIGHT: 28px; TEXT-ALIGN: left">:</TD><TD style="WIDTH: 126px; HEIGHT: 28px; TEXT-ALIGN: left"><asp:Label id="lblsmoker" runat="server" Font-Size="9px" Font-Names="Arial"></asp:Label> </TD><TD style="HEIGHT: 28px; TEXT-ALIGN: left"><asp:Label id="Label5" runat="server" Font-Size="9px" Width="85px" Text="Plan Term" Font-Names="Arial"></asp:Label> </TD><TD style="HEIGHT: 28px; TEXT-ALIGN: left">:</TD><TD style="WIDTH: 126px; HEIGHT: 28px"><asp:Label id="lblterm" runat="server" Font-Size="9px" Font-Names="Arial"></asp:Label> </TD></TR><TR><TD style="HEIGHT: 28px; TEXT-ALIGN: left">
                    <asp:Label ID="Label12113" runat="server" Font-Names="Arial" Font-Size="9px" Text="Contribution Term" Width="85px"></asp:Label>
                    </TD>
                    <TD style="HEIGHT: 28px; TEXT-ALIGN: left"></TD><TD style="WIDTH: 126px; HEIGHT: 28px; TEXT-ALIGN: left">
                    <asp:Label ID="lblCterm" runat="server" Font-Names="Arial" Font-Size="9px"></asp:Label>
                    </TD><TD style="HEIGHT: 28px; TEXT-ALIGN: left"><asp:Label id="Label22" runat="server" Font-Size="8px" Width="85px" Text="Birth Country" Font-Names="Arial"></asp:Label> </TD><TD style="HEIGHT: 28px; TEXT-ALIGN: left"></TD><TD style="WIDTH: 126px; HEIGHT: 28px"><asp:Label id="lblBirthCountry" runat="server" Font-Size="8px" Font-Names="Arial"></asp:Label> </TD></TR><TR><TD style="HEIGHT: 39px" colSpan=6>&nbsp;<asp:GridView style="FONT-SIZE: 9px; FONT-FAMILY: arial" id="dg_fund" runat="server" ForeColor="Black" Width="294px" BackColor="White" BorderStyle="None" BorderWidth="1px" BorderColor="#CCCCCC" CellPadding="4">
<FooterStyle BackColor="#CCCC99" ForeColor="Black"></FooterStyle>

<HeaderStyle BackColor="#333333" Font-Bold="True" ForeColor="White"></HeaderStyle>

<PagerStyle HorizontalAlign="Right" BackColor="White" ForeColor="Black"></PagerStyle>

<RowStyle HorizontalAlign="Left" VerticalAlign="Top" Font-Names="Arial" Font-Size="X-Small"></RowStyle>

<SelectedRowStyle BackColor="#CC3333" Font-Bold="True" ForeColor="White"></SelectedRowStyle>
</asp:GridView> </TD></TR></TBODY></TABLE>
                  


                </asp:View>
       
           
            </asp:MultiView>  

</TD><TD width="50%"><asp:Panel ID="Panel2" runat="server">
<TABLE><TBODY> <TR>
<TD style="BORDER-RIGHT: thin inset; 
BORDER-TOP: thin inset; VERTICAL-ALIGN: top;
 BORDER-LEFT: thin inset; WIDTH: 62px; BORDER-BOTTOM: thin inset; HEIGHT: 176px">
 

 <asp:Label style="FONT-WEIGHT: bold; TEXT-ALIGN: center" id="Label7" runat="server"
  Width="176px">Contribution Summary</asp:Label> <TABLE><TBODY><TR><TD style="TEXT-ALIGN: left">
  &nbsp;<asp:Label id="Label9" runat="server" Text="Minimum Contribution"></asp:Label>
                                                                   </TD><TD style="WIDTH: 28px; TEXT-ALIGN: left"><asp:TextBox style="TEXT-ALIGN: center" id="tb_min" tabIndex=19 runat="server" Font-Bold="True" Font-Size="10px" ForeColor="Red" Width="80px" BackColor="LightGray" AutoPostBack="True" Font-Names="Verdana"  ReadOnly="True" OnTextChanged="tb_min_TextChanged"></asp:TextBox></TD></TR><TR><TD style="TEXT-ALIGN: left" class="auto-style1"><asp:Label id="Label10" runat="server" Text="Target Contribution"></asp:Label></TD><TD style="TEXT-ALIGN: left" align=left class="auto-style2"><asp:TextBox style="TEXT-ALIGN: center" id="tb_max" tabIndex=19 runat="server" Font-Bold="True" Font-Size="10px" ForeColor="Red" Width="80px" BackColor="LightGray" AutoPostBack="True" Font-Names="Verdana" ReadOnly="True"></asp:TextBox></TD></TR><TR><TD style="TEXT-ALIGN: left"><asp:Label id="Label12" runat="server" Text="Frequency"></asp:Label></TD><TD style="WIDTH: 28px; TEXT-ALIGN: left">
        <asp:TextBox style="TEXT-ALIGN: center" id="tb_freq" tabIndex=19 runat="server" Font-Bold="True" Font-Size="10px" ForeColor="Red" Width="80px" BackColor="LightGray" AutoPostBack="True" Font-Names="Verdana" OnTextChanged="txt_sum_covered_TextChanged" ReadOnly="True"></asp:TextBox></TD></TR><TR><TD style="TEXT-ALIGN: left"><asp:Label id="Label13" runat="server" Text="Currency"></asp:Label></TD><TD style="WIDTH: 28px; TEXT-ALIGN: left"><asp:TextBox style="TEXT-ALIGN: center" id="tb_curr" tabIndex=19 runat="server" Font-Bold="True" Font-Size="10px" ForeColor="Red" Width="80px" BackColor="LightGray" AutoPostBack="True" Font-Names="Verdana" OnTextChanged="txt_sum_covered_TextChanged" ReadOnly="True"></asp:TextBox></TD></TR><TR><TD style="TEXT-ALIGN: left; height: 45px;"><asp:Label id="Label14" runat="server" Text="Planned Contribution"></asp:Label></TD><TD style="WIDTH: 28px; TEXT-ALIGN: left; height: 45px;"><AjaxToolkit:FilteredTextBoxExtender id="FilteredTextBoxExtender2" runat="Server" InvalidChars='ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz_-=+?/>.<|\":;~`!@#$%^&*()' FilterMode="InvalidChars" TargetControlID="my_contr"></AjaxToolkit:FilteredTextBoxExtender>
        <asp:TextBox style="TEXT-ALIGN: center" id="my_contr" tabIndex=19 runat="server" Font-Bold="True" Font-Size="10px" ForeColor="Red" Width="80px" BackColor="#FFFFC0" AutoPostBack="True" Font-Names="Verdana" OnTextChanged="txt_sum_covered_TextChanged" MaxLength="12"></asp:TextBox></TD></TR><TR><TD style="TEXT-ALIGN: left"></TD><TD style="WIDTH: 28px; TEXT-ALIGN: left"><asp:Button id="btncalculate" onclick="btncalculate_Click" runat="server" Text="Calculate"></asp:Button></TD></TR></TBODY></TABLE>  </TD>
  <TD style="BORDER-RIGHT: thin inset; BORDER-TOP: thin inset; VERTICAL-ALIGN: top; BORDER-LEFT: thin inset; WIDTH: 62px; BORDER-BOTTOM: thin inset; HEIGHT: 176px">

  <asp:Label style="FONT-WEIGHT: bold; TEXT-ALIGN: center" id="Label8" runat="server" Width="208px"></asp:Label> <%--<TABLE style="WIDTH: 184px; height: 65px;"><TBODY><TR><TD style="WIDTH: 3px; TEXT-ALIGN: left" align=left><asp:Label id="Label15" runat="server" Width="88px" Text="Cash Target @age"></asp:Label></TD><TD><asp:TextBox style="TEXT-ALIGN: right" id="csv_yr" tabIndex=19 runat="server" Font-Bold="True" Font-Size="10px" ForeColor="Red" Width="80px" BackColor="#FFFFC0" Font-Names="Verdana"  MaxLength="3" OnTextChanged="csv_yr_TextChanged"></asp:TextBox><BR /><AjaxToolkit:FilteredTextBoxExtender id="FilteredTextBoxExtender3" runat="server" InvalidChars='ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz_-=+?/>.<|\":;~`!@#$%^&*()' FilterMode="InvalidChars" TargetControlID="csv_yr"></AjaxToolkit:FilteredTextBoxExtender></TD></TR><TR><TD style="WIDTH: 3px; TEXT-ALIGN: left" align=left><asp:Label id="Label16" runat="server" Width="80px" Text="Cash Value"></asp:Label></TD><TD><asp:TextBox style="TEXT-ALIGN: right" id="csv_amt" tabIndex=19 runat="server" Font-Bold="True" Font-Size="10px" ForeColor="Red" Width="80px" BackColor="#FFFFC0" AutoPostBack="false" Font-Names="Verdana" MaxLength="10" OnTextChanged="csv_amt_TextChanged"></asp:TextBox><BR /><AjaxToolkit:FilteredTextBoxExtender id="FilteredTextBoxExtender1" runat="server" InvalidChars='ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz_-=+?/>.<|\":;~`!@#$%^&*()' FilterMode="InvalidChars" TargetControlID="csv_amt"></AjaxToolkit:FilteredTextBoxExtender></TD></TR><TR><TD style="WIDTH: 3px; HEIGHT: 42px; TEXT-ALIGN: left" align=left></TD><TD style="HEIGHT: 42px"><asp:Button id="btncal" onclick="btncal_Click" runat="server" Text="Process"></asp:Button>&nbsp;</TD></TR><TR><TD style="WIDTH: 3px; TEXT-ALIGN: left" align=left><asp:Label id="Label17" runat="server" Text="Contribution"></asp:Label></TD><TD><asp:TextBox style="TEXT-ALIGN: right" id="csv_prem" tabIndex=19 runat="server" Font-Bold="True" Font-Size="10px" ForeColor="Red" Width="80px" BackColor="LightGray" AutoPostBack="True" Font-Names="Verdana"  ReadOnly="True"></asp:TextBox></TD></TR><TR><TD style="WIDTH: 3px; TEXT-ALIGN: left" align=left></TD><TD></TD></TR></TBODY></TABLE>--%>&nbsp;&nbsp; <%--</asp:panel>--%></TD></TR></TBODY></TABLE></asp:Panel></TD></TR><TR><TD style="BORDER-RIGHT: thin outset; BORDER-TOP: thin outset; VERTICAL-ALIGN: top; BORDER-LEFT: thin outset; BORDER-BOTTOM: thin outset; TEXT-ALIGN: left" colspan="2">&nbsp;&nbsp;&nbsp;<asp:Label id="lbl_err" runat="server" Visible="False" Width="654px" ForeColor="Red" Font-Size="10px" Font-Names="Verdana" Font-Bold="True"></asp:Label></TD></TR>
      <tr>
          <td colspan="2" style="border-right: thin outset; border-top: thin outset; vertical-align: top;
              border-left: thin outset; border-bottom: thin outset; height: 19px; text-align: left">
           

           
            <asp:Menu ID="Menu2" Width="216px" runat="server" orientation="Horizontal" StaticEnableDefaultPopOutImage="False"
                OnMenuItemClick="Menu2_MenuItemClick" RenderingMode="Table">
                <Items>                  
                    <asp:MenuItem ImageUrl="~/Images/Images/FundVenabled.jpg" Value="0" Text=""></asp:MenuItem>
               <%--     <asp:MenuItem ImageUrl="~/Images/images/ParWdisabled.jpg" Text=" " Value="1"></asp:MenuItem>
                  <asp:MenuItem ImageUrl="~/Images/images/RegWdisabled.jpg" Text=" " Value="2"></asp:MenuItem>
                      <asp:MenuItem ImageUrl="~/Images/images/EDUdisabled.jpg" Text=" " Value="3"></asp:MenuItem>--%>
                </Items>
            </asp:Menu>
                  <asp:MultiView ID="MultiView2" runat="server" ActiveViewIndex="0" OnActiveViewChanged="MultiView1_ActiveViewChanged">
              
                <asp:View ID="View1" runat="server" >
                    <TABLE><TBODY>
                                           <%-- <tr>
                    <td style="background-color: #6a6b1f; text-align: left;" class="auto-style4">&nbsp;<asp:Label id="Label42" runat="server" Font-Bold="True" Font-Size="12px" ForeColor="White" Text="Fund Value" Font-Names="Verdana"></asp:Label>
&nbsp;</td></tr>--%>
                        <TR><TD style="VERTICAL-ALIGN: top"><asp:GridView id="dg_fund20" runat="server" Font-Size="X-Small" ForeColor="#333333" Font-Names="Verdana" CellPadding="4" GridLines="None" __designer:wfdid="w4">
<AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>

<EditRowStyle BackColor="#999999"></EditRowStyle>

<FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White"></FooterStyle>

<HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White"></HeaderStyle>

<PagerStyle HorizontalAlign="Center" BackColor="#284775" ForeColor="White"></PagerStyle>

<RowStyle BackColor="#F7F6F3" ForeColor="#333333"></RowStyle>

<SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333"></SelectedRowStyle>
</asp:GridView> </TD><TD style="VERTICAL-ALIGN: top"><asp:GridView id="dg_age" runat="server" Font-Size="X-Small" ForeColor="#333333" Font-Names="Verdana" CellPadding="4" GridLines="None" __designer:wfdid="w5" Visible="False">
<AlternatingRowStyle BackColor="White"></AlternatingRowStyle>

<EditRowStyle BackColor="#7C6F57"></EditRowStyle>

<FooterStyle BackColor="#1C5E55" Font-Bold="True" ForeColor="White"></FooterStyle>

<HeaderStyle BackColor="#1C5E55" Font-Bold="True" ForeColor="White"></HeaderStyle>

<PagerStyle HorizontalAlign="Center" BackColor="#666666" ForeColor="White"></PagerStyle>

<RowStyle BackColor="#E3EAEB"></RowStyle>

<SelectedRowStyle BackColor="#C5BBAF" Font-Bold="True" ForeColor="#333333"></SelectedRowStyle>
</asp:GridView> </TD></TR></TBODY></TABLE>
                    </asp:View>

<%--  <asp:View ID="View2" runat="server">
            <table>

                

                    <tr>
                    <td style="background-color: #6a6b1f; text-align: left;" class="auto-style4">
                        <asp:Label id="Label41" runat="server" Font-Bold="True" Font-Size="12px" ForeColor="White" Text="Partial Withdrawls" Font-Names="Verdana"></asp:Label>
</td></tr>
    
           
                  
                     <tr>
                                <td style="TEXT-ALIGN: left; height: 21px;">
                                    <asp:CheckBox ID="chk_pw" runat="server" AutoPostBack="True" Font-Bold="False" Font-Names="Verdana" Font-Size="12px" OnCheckedChanged="chk_pw_CheckedChanged" Text="What if i do partial  withdrawls?" />
                              
                            
                                        
                                        <tr>
                                            <td>
                                                <table>
                                                  
                                                           
                                                            <tr>
                                                                <td>
                                                                    <asp:Panel ID="Panel5" runat="server" Enabled="False">
                                                                        <table>
                                                                            <tr>
                                                                                <td >
                                                                                    <asp:Label ID="Label24" runat="server" Text="1. Plan Year" Font-Names="Verdana" Font-Size="10px"></asp:Label>
                                                                                </td>
                                                                                <td >
                                                                                    <asp:TextBox ID="txtwPlanyear1" runat="server" AutoPostBack="True" MaxLength="2" OnTextChanged="txtwPlanyear1_TextChanged" style="text-align: center" Width="30px"></asp:TextBox>
                                                                                    <cc1:FilteredTextBoxExtender ID="Filtered45" runat="server" Enabled="True" FilterMode="InvalidChars" InvalidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz_-=+?/&gt;.&lt;|\&quot;:;~`!@#$%^&amp;*()" TargetControlID="txtwPlanyear1"></cc1:FilteredTextBoxExtender>
                                                                                </td>
                                                                                <td ></td>
                                                                                <td >
                                                                                    <asp:Label ID="Label26" runat="server" Text="Amount" Font-Names="Verdana" Font-Size="10px"></asp:Label>
                                                                                </td>
                                                                                <td ></td>
                                                                                <td >
                                                                                    <asp:TextBox ID="txtwAmount1" runat="server" AutoPostBack="True" MaxLength="8" OnTextChanged="txtwAmount1_TextChanged" style="text-align: center" Width="80px"></asp:TextBox>
                                                                                    <cc1:FilteredTextBoxExtender ID="Filtered53" runat="server" Enabled="True" FilterMode="InvalidChars" InvalidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz_-=+?/&gt;.&lt;|\&quot;:;~`!@#$%^&amp;*()" TargetControlID="txtwAmount1"></cc1:FilteredTextBoxExtender>
                                                                                </td>
                                                                                <td ></td>
                                                                                <td >
                                                                                    <asp:Label ID="Label27" runat="server" Text="Date" Font-Names="Verdana" Font-Size="10px"></asp:Label>
                                                                                </td>
                                                                                <td >
                                                                                    <asp:TextBox ID="txtwDate1" runat="server" BackColor="LightGray" ForeColor="Black" ReadOnly="True" style="text-align: center" Width="100px"></asp:TextBox>
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td >
                                                                                    <asp:Label ID="Label28" runat="server" Text="2. Plan Year" Font-Names="Verdana" Font-Size="10px"></asp:Label>
                                                                                </td>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtwPlanyear2" runat="server" AutoPostBack="True" MaxLength="2" OnTextChanged="txtwPlanyear2_TextChanged" style="text-align: center" Width="30px"></asp:TextBox>
                                                                                    <cc1:FilteredTextBoxExtender ID="Filtered44" runat="server" Enabled="True" FilterMode="InvalidChars" InvalidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz_-=+?/&gt;.&lt;|\&quot;:;~`!@#$%^&amp;*()" TargetControlID="txtwPlanyear2"></cc1:FilteredTextBoxExtender>
                                                                                </td>
                                                                                <td ></td>
                                                                                <td >
                                                                                    <asp:Label ID="Label30" runat="server" Text="Amount" Font-Names="Verdana" Font-Size="10px"></asp:Label>
                                                                                </td>
                                                                                <td ></td>
                                                                                <td >
                                                                                    <asp:TextBox ID="txtwAmount2" runat="server" AutoPostBack="True" MaxLength="8" OnTextChanged="txtwAmount2_TextChanged" style="text-align: center" Width="80px"></asp:TextBox>
                                                                                    <cc1:FilteredTextBoxExtender ID="Filtered54" runat="server" Enabled="True" FilterMode="InvalidChars" InvalidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz_-=+?/&gt;.&lt;|\&quot;:;~`!@#$%^&amp;*()" TargetControlID="txtwAmount2"></cc1:FilteredTextBoxExtender>
                                                                                </td>
                                                                                <td ></td>
                                                                                <td >
                                                                                    <asp:Label ID="Label32" runat="server" Text="Date" Font-Names="Verdana" Font-Size="10px"></asp:Label>
                                                                                </td>
                                                                                <td >
                                                                                    <asp:TextBox ID="txtwDate2" runat="server" BackColor="LightGray" ForeColor="Black" ReadOnly="True" style="text-align: center" Width="100px"></asp:TextBox>
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td>
                                                                                    <asp:Label ID="Label33" runat="server" Text="3. Plan Year" Font-Names="Verdana" Font-Size="10px"></asp:Label>
                                                                                </td>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtwPlanyear3" runat="server" AutoPostBack="True" MaxLength="2" OnTextChanged="txtwPlanyear3_TextChanged" style="text-align: center" Width="30px"></asp:TextBox>
                                                                                    <cc1:FilteredTextBoxExtender ID="Filtered41" runat="server" Enabled="True" FilterMode="InvalidChars" InvalidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz_-=+?/&gt;.&lt;|\&quot;:;~`!@#$%^&amp;*()" TargetControlID="txtwPlanyear3"></cc1:FilteredTextBoxExtender>
                                                                                </td>
                                                                                <td></td>
                                                                                <td >
                                                                                    <asp:Label ID="Label34" runat="server" Text="Amount" Font-Names="Verdana" Font-Size="10px"></asp:Label>
                                                                                </td>
                                                                                <td></td>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtwAmount3" runat="server" AutoPostBack="True" MaxLength="8" OnTextChanged="txtwAmount3_TextChanged" style="text-align: center; " Width="80px" Height="20px" ></asp:TextBox>
                                                                                    <cc1:FilteredTextBoxExtender ID="Filtered55" runat="server" Enabled="True" FilterMode="InvalidChars" InvalidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz_-=+?/&gt;.&lt;|\&quot;:;~`!@#$%^&amp;*()" TargetControlID="txtwAmount3"></cc1:FilteredTextBoxExtender>
                                                                                </td>
                                                                                <td></td>
                                                                                <td>
                                                                                    <asp:Label ID="Label35" runat="server" Text="Date" Font-Names="Verdana" Font-Size="10px"></asp:Label>
                                                                                </td>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtwDate3" runat="server" BackColor="LightGray" ForeColor="Black" ReadOnly="True" style="text-align: center" Width="100px"></asp:TextBox>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </asp:Panel>
                                                                   </td>
                                                               
                                                            </tr>
                                                      
                                                </table>
                                            </td>
                                        </tr>
                                      
                                   
                                </td>
                            </tr>
                    
                 
                </table>

      </asp:View>
  <asp:View ID="View3" runat="server">
      <TABLE><TR><TD style="BACKGROUND-COLOR: #6a6b1f; TEXT-ALIGN: left" class="auto-style1"><asp:Label id="Label12112" runat="server" Font-Bold="True" Font-Size="12px" ForeColor="White" Text="Regular Withdrawls" Font-Names="Verdana"></asp:Label>
</TD></TR>
          <tr><td>
              <asp:CheckBox id="chk_rw" runat="server" Font-Bold="False" Font-Size="12px" Width="271px" Text="What if i do regular withdrawls?" AutoPostBack="True" Font-Names="Verdana" OnCheckedChanged="chk_rw_CheckedChanged"></asp:CheckBox>
              </td>

          </tr>
          
          <TR><TD style="TEXT-ALIGN: left" class="auto-style2" >
              <asp:Panel ID="Panel6" runat="server" Enabled="False">
                  <table>
                      <tr>
                          <td>
                              <asp:Label ID="Label36" runat="server" Text="Start from Plan Year" Font-Names="Verdana" Font-Size="10px"></asp:Label>
                          </td>
                          <td>
                              <asp:DropDownList ID="txtRegWYear" runat="server" AutoPostBack="True" OnSelectedIndexChanged="txtRegWYear_SelectedIndexChanged" Font-Names="Verdana" Font-Size="X-Small">
                              </asp:DropDownList>
                          </td>
                      </tr>
                      <tr>
                          <td>
                              <asp:Label ID="Label37" runat="server" Text="Start Date" Font-Names="Verdana" Font-Size="10px"></asp:Label>
                          </td>
                          <td>
                              <asp:TextBox ID="txtRegwStartdate" runat="server" OnTextChanged="txtRegwStartdate_TextChanged" ReadOnly="True" style="background-color: lightgrey; text-align: center;" Width="120px"></asp:TextBox>
                          </td>
                      </tr>
                      <tr>
                          <td>
                              <asp:Label ID="Label38" runat="server" Text="Frequency" Font-Names="Verdana" Font-Size="10px"></asp:Label>
                          </td>
                          <td>
                              <asp:DropDownList ID="l_frequency2" runat="server" AutoPostBack="True" Font-Bold="True" Font-Names="Verdana" Font-Size="10px" OnSelectedIndexChanged="ddl_freq_SelectedIndexChanged" TabIndex="18">
                                  <asp:ListItem Value="1">Yearly</asp:ListItem>
                                  <asp:ListItem Value="2">Half Yearly</asp:ListItem>
                                  <asp:ListItem Value="4">Quarterly</asp:ListItem>
                                  <asp:ListItem Selected="True" Value="12">Monthly</asp:ListItem>
                              </asp:DropDownList>
                          </td>
                      </tr>
                      <tr>
                          <td>
                              <asp:Label ID="Label39" runat="server" Text="Amount" Font-Names="Verdana" Font-Size="10px"></asp:Label>
                          </td>
                          <td>
                              <asp:TextBox ID="txtRegwAmount" runat="server" MaxLength="8" OnTextChanged="txtRegwAmount_TextChanged" style="text-align: center" Width="120px"></asp:TextBox>
                              <cc1:FilteredTextBoxExtender ID="Filtered30" runat="server" Enabled="True" FilterMode="InvalidChars" InvalidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz_-=+?/&gt;.&lt;|\&quot;:;~`!@#$%^&amp;*()" TargetControlID="txtRegwAmount">
                              </cc1:FilteredTextBoxExtender>
                          </td>
                      </tr>
                      <tr>
                          <td>
                              <asp:Label ID="Label40" runat="server" Text="Number of Withdrawals" Font-Names="Verdana" Font-Size="10px"></asp:Label>
                          </td>
                          <td>
                              <asp:DropDownList ID="txtregWNo" runat="server" AutoPostBack="True" OnSelectedIndexChanged="txtregWNo_SelectedIndexChanged" Font-Names="Verdana" Font-Size="X-Small">
                              </asp:DropDownList>
                          </td>
                      </tr>
                  </table>
              </asp:Panel>
        
              </TD></TR></TABLE>
      </asp:View>

  <asp:View ID="View4" runat="server">
      <TABLE><TBODY  onload="enableBlink();"><TR><TD style="HEIGHT: 260px"><TABLE style="WIDTH: 100%; HEIGHT: 80%; TEXT-ALIGN: center" cellSpacing=2 cellPadding=0 border=0>
                                    <TBODY>
                                        <TR>
                                            <TD style="WIDTH: 288px; HEIGHT: 19px; BACKGROUND-COLOR: #6a6b1f; TEXT-ALIGN: left">&nbsp;<asp:Label id="Label2311" runat="server" Width="588px" Text="Education Fee Details" ForeColor="White" Font-Size="12px" Font-Names="Verdana" Font-Bold="True"></asp:Label>
                                            </TD>
                                        </TR>
                                        <TR style="FONT-SIZE: 12pt; COLOR: #000000; FONT-FAMILY: Times New Roman">
                                            <TD style="WIDTH: 288px; TEXT-ALIGN: left; height: 44px;">
                                                <div id="blink" style="color:Red;font-weight:bold; font-size: x-small; font-family: Verdana;">
                                                    <asp:Label ID="Label3331" runat="server" Width="655px" ></asp:Label>
                                                    <br />
                                                    <asp:CheckBox ID="chk_edu" runat="server" AutoPostBack="True" Font-Bold="False" Font-Names="Verdana"
            Font-Size="12px" OnCheckedChanged="chk_edu_CheckedChanged" Text="What if i take education option?"
            Width="271px" style="color: black" />
                                                </div>
                                            </TD>
                                        </TR>
                                        <TR style="FONT-SIZE: 12pt; COLOR: #000000; FONT-FAMILY: Times New Roman">
                                            <TD style="WIDTH: 288px; TEXT-ALIGN: left">
                                                <asp:Panel ID="Panel7" runat="server" Enabled="False" Visible="False">
                                                    <TABLE style="BORDER-RIGHT: gray thin solid; BORDER-TOP: gray thin solid; BORDER-LEFT: gray thin solid; WIDTH: 655px; BORDER-BOTTOM: gray thin solid" id="TABLE1" onclick="return TABLE1_onclick()">
                                                        <TBODY>
                                                            <tr>
                                                                <td style="width: 199px">
                                                                    <asp:Label id="Label19" runat="server" Width="187px" Text="Escalation / Indexation (%)" Font-Size="10px" Font-Names="Verdana"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:DropDownList style="TEXT-ALIGN: left" id="txt_indx" runat="server" Width="74px" ForeColor="Black" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" OnSelectedIndexChanged="cmb_fsyr_SelectedIndexChanged" AutoPostBack="True" DataTextField="0">
                                                                        <asp:ListItem>0</asp:ListItem>
                                                                        <asp:ListItem>1</asp:ListItem>
                                                                        <asp:ListItem>2</asp:ListItem>
                                                                        <asp:ListItem>3</asp:ListItem>
                                                                        <asp:ListItem>4</asp:ListItem>
                                                                        <asp:ListItem>5</asp:ListItem>
                                                                        <asp:ListItem>6</asp:ListItem>
                                                                        <asp:ListItem>7</asp:ListItem>
                                                                        <asp:ListItem>8</asp:ListItem>
                                                                        <asp:ListItem>9</asp:ListItem>
                                                                        <asp:ListItem>10</asp:ListItem>
                                                                        <asp:ListItem>11</asp:ListItem>
                                                                        <asp:ListItem>12</asp:ListItem>
                                                                        <asp:ListItem>13</asp:ListItem>
                                                                        <asp:ListItem>14</asp:ListItem>
                                                                        <asp:ListItem>15</asp:ListItem>
                                                                    </asp:DropDownList>
                                                                </td>
                                                                <td style="width: 97px"></td>
                                                            </tr>
                                                            <TR>
                                                                <TD style="width: 199px">
                                                                    <asp:Label id="Label818" runat="server" Width="187px" Text="Child's Name" Font-Size="10px" Font-Names="Verdana"></asp:Label>
                                                                    <strong><span style="color: #990000; font-size: 7pt; font-family: Verdana; text-align: right;">*</span></strong></TD>
                                                                <TD>
                                                                    <asp:TextBox style="TEXT-ALIGN: left" id="txt_cnme" runat="server" Width="291px" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" MaxLength="30" OnTextChanged="txt_cnme_TextChanged"></asp:TextBox>
                                                                </TD>
                                                                <TD style="width: 97px"></TD>
                                                            </TR>
                                                            <TR>
                                                                <TD style="width: 199px">
                                                                    <asp:Label id="Label411" runat="server" Width="188px" Text="Fee Start Year" Font-Size="10px" Font-Names="Verdana"></asp:Label>
                                                                    <span
            style="font-family: Verdana"><span style="font-size: 7pt"><strong><span style="color: #990000">*</span></strong></span></span></TD>
                                                                <TD>
                                                                    <asp:DropDownList style="TEXT-ALIGN: left" id="cmb_fsyr" runat="server" Width="74px" ForeColor="Black" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" OnSelectedIndexChanged="cmb_fsyr_SelectedIndexChanged" AutoPostBack="True" DataTextField="0">
                                                                    </asp:DropDownList>
                                                                    <asp:TextBox style="TEXT-ALIGN: center" id="txtbox_yr1" runat="server" Width="51px" ForeColor="Gray" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" BackColor="White" Enabled="False" AutoPostBack="True" ReadOnly="True" BorderColor="White">0</asp:TextBox>
                                                                </TD>
                                                                <TD style="width: 97px"></TD>
                                                            </TR>
                                                            <TR>
                                                                <TD style="width: 199px">
                                                                    <asp:Label id="Label5123" runat="server" Width="187px" Text="Duration of Education (Year)" Font-Size="10px" Font-Names="Verdana"></asp:Label>
                                                                    <strong><span style="color: #990000; font-size: 7pt; font-family: Verdana;">*</span></strong></TD>
                                                                <TD>
                                                                    <asp:DropDownList style="TEXT-ALIGN: left" id="txt_eprd" runat="server" Width="74px" ForeColor="Black" Font-Size="10px" Font-Names="Verdana" Font-Bold="True"  AutoPostBack="True" DataTextField="0" OnSelectedIndexChanged="txt_eprd_SelectedIndexChanged">
                                                                    </asp:DropDownList>
                                                                    <asp:TextBox style="TEXT-ALIGN: center" id="txtbox_yr2" runat="server" Width="51px" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" Enabled="False" AutoPostBack="True" ReadOnly="True" OnTextChanged="txtbox_yr2_TextChanged">0</asp:TextBox>
                                                                </TD>
                                                                <TD style="width: 97px">&nbsp;<asp:TextBox style="TEXT-ALIGN: center" id="lbl_count" runat="server" Visible="False" Width="17px" ForeColor="Gray" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" BackColor="White" Enabled="False" AutoPostBack="True" ReadOnly="True" BorderColor="White">1</asp:TextBox>
                                                                    <asp:TextBox style="TEXT-ALIGN: center" id="txt_scount" runat="server" Visible="False" Width="17px" ForeColor="Gray" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" BackColor="White" Enabled="False" AutoPostBack="True" ReadOnly="True" BorderColor="White">1</asp:TextBox>
                                                                    <asp:TextBox style="TEXT-ALIGN: center" id="txt_curr_row" runat="server" Visible="False" Width="17px" ForeColor="Gray" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" BackColor="White" Enabled="False" AutoPostBack="True" ReadOnly="True" BorderColor="White">0</asp:TextBox>
                                                                </TD>
                                                            </TR>
                                                            <TR>
                                                                <TD style="width: 199px">
                                                                    <asp:Label id="Label20" runat="server" Width="187px" Text="Frequency" Font-Size="10px" Font-Names="Verdana"></asp:Label>
                                                                    <strong><span style="color: #990000; font-size: 7pt; font-family: Verdana;">*</span></strong></TD>
                                                                <TD>
                                                                    <asp:DropDownList id="cmb_freq" tabIndex=8 runat="server" Width="75px" ForeColor="Black" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" Enabled="False" OnSelectedIndexChanged="cmb_freq_SelectedIndexChanged" AutoPostBack="True">
                                                                        <asp:ListItem>Yearly</asp:ListItem>
                                                                    </asp:DropDownList>
                                                                    &nbsp; </TD>
                                                                <TD style="width: 97px">&nbsp;</TD>
                                                            </TR>
                                                            <TR>
                                                                <TD style="width: 199px">
                                                                    <asp:Label id="Label117" runat="server" Width="187px" Text="Annual Education Expense" Font-Size="10px" Font-Names="Verdana"></asp:Label>
                                                                    <strong><span style="color: #990000; font-size: 7pt; font-family: Verdana;">*</span></strong></TD>
                                                                <TD>
                                                                    <asp:TextBox style="TEXT-ALIGN: left" id="txt_famt" runat="server" Width="121px" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" MaxLength="7" OnTextChanged="txt_famt_TextChanged"></asp:TextBox>
                                                                    <AjaxToolkit:FilteredTextBoxExtender id="FilteredTextBoxExtender4" runat="server" InvalidChars='ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz_-=+?/>.<|\":;~`!@#$%^&*()' FilterMode="InvalidChars" TargetControlID="txt_famt" Enabled="True">
                                                                    </AjaxToolkit:FilteredTextBoxExtender>
                                                                </TD>
                                                                <TD style="width: 97px"></TD>
                                                            </TR>
                                                            <TR>
                                                                <TD style="width: 199px"><strong><span style="font-size: 7pt; color: #990000; font-family: Verdana;">* Required Fields</span></strong></TD>
                                                                <TD>
                                                                    <asp:Button id="btnadd"  runat="server" Text="Add" OnClick="btnadd_Click"></asp:Button>
                                                                    <asp:Label ID="Label21" runat="server" BorderStyle="Solid" BorderWidth="1px" Font-Bold="True"
        Font-Names="Verdana" Font-Size="11px" ForeColor="Red" Height="16px" Visible="False"
        Width="150px"></asp:Label>
                                                                </TD>
                                                                <TD style="width: 97px"></TD>
                                                            </TR>
                                                            <TR>
                                                                <TD style="HEIGHT: 21px" colSpan=3>
                                                                    <asp:GridView id="GridConfrence" runat="server" Width="100%" ForeColor="#333333" Font-Size="XX-Small" Font-Names="Verdana" Font-Bold="False" SkinID="gridSkin" PageSize="4" GridLines="Horizontal" CellPadding="4" AutoGenerateColumns="False" AllowSorting="True" AllowPaging="True" OnSelectedIndexChanged="GridConfrence_SelectedIndexChanged" OnRowCommand="GridConfrence_RowCommand">
                                                                        <AlternatingRowStyle BackColor="White"></AlternatingRowStyle>
                                                                        <Columns>
                                                                            <asp:BoundField DataField="RowNumber">
                                                                                <HeaderStyle ForeColor="DimGray"></HeaderStyle>
                                                                                <ItemStyle ForeColor="DimGray"></ItemStyle>
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="Name" HeaderText="Name">
                                                                                <HeaderStyle HorizontalAlign="Left"></HeaderStyle>
                                                                                <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="Sdate" HeaderText="Start Date">
                                                                                <HeaderStyle HorizontalAlign="Left" />
                                                                                <ItemStyle HorizontalAlign="Left" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="Edate" HeaderText="End Date">
                                                                                <HeaderStyle HorizontalAlign="Left" />
                                                                                <ItemStyle HorizontalAlign="Left" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="Frequency" HeaderText="Frequency">
                                                                                <HeaderStyle HorizontalAlign="Left" />
                                                                                <ItemStyle HorizontalAlign="Left" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="Amt" HeaderText="Amount">
                                                                                <HeaderStyle HorizontalAlign="Left" />
                                                                                <ItemStyle HorizontalAlign="Left" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="Index" HeaderText="Indexation(%)" >
                                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                                <ItemStyle HorizontalAlign="Center" />
                                                                            </asp:BoundField>
                                                                            <asp:TemplateField HeaderText="Delete">
                                                                                <ItemTemplate>
                                                                                    <asp:LinkButton ID="btnDelete" runat="server" CommandName="deleterow" CommandArgument='<%#  Eval("RowNumber") %>' style="text-decoration:underline;" OnClientClick='return confirm("Are you sure  want to delete this RSS feed?");' Text="Delete"/>
                                                                                </ItemTemplate>
                                                                                <HeaderStyle CssClass="gridheading" ForeColor="Black" HorizontalAlign="Center"></HeaderStyle>
                                                                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                                            </asp:TemplateField>
                                                                        </Columns>
                                                                        <EditRowStyle BackColor="#7C6F57"></EditRowStyle>
                                                                        <FooterStyle BackColor="#D2D2D2" Font-Bold="True" ForeColor="White"></FooterStyle>
                                                                        <HeaderStyle BackColor="#DAE1B4" Font-Bold="True" ForeColor="Black"></HeaderStyle>
                                                                        <PagerStyle HorizontalAlign="Center" BackColor="#666666" ForeColor="White"></PagerStyle>
                                                                        <RowStyle BackColor="#EAEAEA"></RowStyle>
                                                                        <SelectedRowStyle BackColor="#C5BBAF" Font-Bold="True" ForeColor="#333333"></SelectedRowStyle>
                                                                    </asp:GridView>
                                                                </TD>
                                                            </TR>
                                                        </TBODY>
                                                    </TABLE>
                                                </asp:Panel>
                                            </TD>
                                        </TR>
                                    </TBODY>
                                </TABLE></TD></TR></TBODY></TABLE>
      </asp:View>--%>


</asp:MultiView> 
           
           </td>
      </tr>
  </TBODY></TABLE></asp:Panel>
    <asp:Label ID="lblplanid" runat="server" Text="Label" ForeColor="White" Visible="False"></asp:Label></TD><TD width="15%" style="height: 453px"><TABLE style="VERTICAL-ALIGN: middle; TEXT-ALIGN: center" width=50><TBODY><TR><TD class="auto-style3"><asp:Button id="btn_sav" runat="server" Font-Size="12px" Width="110px" Text="Basic Information" OnClick="btn_sav_Click"></asp:Button> </TD></TR><TR><TD class="auto-style3"><asp:Button id="btnIllustrate" runat="server" Font-Bold="False" Font-Size="12px" Text="Illustration" CausesValidation="False" EnableTheming="True" OnClick="btn_recall_Click"></asp:Button> </TD></TR>
                <tr>
                    <td class="auto-style3">
                        <asp:Button ID="btnSurrender" runat="server" CausesValidation="False" EnableTheming="True" Font-Bold="False" Font-Size="12px" OnClick="btn_recall_Click" Text="Surrender Details " Visible="False" />
                    </td>
                </tr>
                </TBODY></TABLE></TD></TR></TBODY></TABLE>

   <rsweb:ReportViewer ID="ReportViewer2" runat="server" Visible="False" Height="16px">
            </rsweb:ReportViewer>
</contenttemplate>
    </asp:UpdatePanel>
  
</asp:Content>


