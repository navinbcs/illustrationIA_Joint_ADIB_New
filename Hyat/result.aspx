<%@ Page Title="" Language="C#" MasterPageFile="~/Hyat/Hyat2.master" AutoEventWireup="true" CodeFile="result.aspx.cs" Inherits="Hyat_result" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register assembly="Microsoft.ReportViewer.WebForms, Version=11.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>
<%@ Import Namespace="System.Threading" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
        .auto-style1 {
            height: 19px;
            width: 320px;
        }
        .auto-style2 {
            height: 15px;
            width: 320px;
        }
        .auto-style4 {
            height: 17px;
        }
        .auto-style5 {
            width: 28px;
        }
        .auto-style6 {
            height: 15px;
        }
        .auto-style8 {
            width: 28px;
            text-align: center;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    
<%-- <tr>
                    <td style="background-color: #6a6b1f; text-align: left;" class="auto-style4">&nbsp;<asp:Label id="Label42" runat="server" Font-Bold="True" Font-Size="12px" ForeColor="White" Text="Fund Value" Font-Names="Verdana"></asp:Label>
&nbsp;</td></tr>--%>


     <asp:UpdateProgress id="UpdateProgress1"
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
<TABLE style="VERTICAL-ALIGN: top; WIDTH: 100%; TEXT-ALIGN: left" cellSpacing=0 cellPadding=0 border=0><TBODY><TR><TD style="FONT-WEIGHT: bold; FONT-SIZE: 12px; FONT-FAMILY: Arial; TEXT-ALIGN: center"><asp:Label id="lblplan" runat="server">
 </asp:Label>
       </TD></TR>
    <tr>
        <td style="FONT-WEIGHT: bold; FONT-SIZE: 10px; FONT-FAMILY: Arial; TEXT-ALIGN: left"><asp:Label ID="lblerror" runat="server" Font-Bold="True" Font-Size="X-Small" ForeColor="#C00000" Visible="False" Width="500px"></asp:Label>
 </td>
    </tr>
    <TR><TD ><TABLE style="FONT-SIZE: 10px; FONT-FAMILY: Arial" width="100%"><TBODY><TR><TD style="BORDER-RIGHT: thin ridge; BORDER-TOP: thin ridge; VERTICAL-ALIGN: top; BORDER-LEFT: thin ridge; BORDER-BOTTOM: thin ridge; TEXT-ALIGN: left" width="50%">
     
     <asp:Menu ID="Menu1" Width="216px" runat="server" orientation="Horizontal" StaticEnableDefaultPopOutImage="False"
                OnMenuItemClick="Menu1_MenuItemClick" RenderingMode="Table">
                <Items>
                  
                    <asp:MenuItem ImageUrl="~/Images/Images/life1enabled.jpg" Value="0" Text=""></asp:MenuItem>
                    <asp:MenuItem ImageUrl="~/Images/Images/life2disabled.jpg" Text=" " Value="1"></asp:MenuItem>
                   
                </Items>
            </asp:Menu>
           
            <asp:MultiView ID="MultiView1" runat="server" ActiveViewIndex="0" OnActiveViewChanged="MultiView1_ActiveViewChanged">
              
                <asp:View ID="Tab1" runat="server" >
                <TABLE><TBODY><TR><TD style="TEXT-ALIGN: center" colSpan=6 class="auto-style6"><asp:Label style="FONT-WEIGHT: bold; FONT-SIZE: 9px; FONT-FAMILY: arial; TEXT-ALIGN: center" id="Label6" runat="server" Width="176px" Font-Underline="True">LIfe1 Information & Benefits</asp:Label> </TD></TR><TR><TD style="TEXT-ALIGN: left"><asp:Label id="Label1" runat="server" Font-Size="9px" Text="Name " Font-Names="Arial"></asp:Label> </TD><TD style="TEXT-ALIGN: left">:</TD><TD style="WIDTH: 126px; TEXT-ALIGN: left" colSpan=4><asp:Label id="lblname" runat="server" Font-Size="9px" Width="214px" Font-Names="Arial"></asp:Label> </TD></TR><TR><TD style="HEIGHT: 15px; TEXT-ALIGN: left">
                    <asp:Label id="Label3" runat="server" Font-Size="9px" Text="Gender " Font-Names="Arial"></asp:Label> </TD><TD style="HEIGHT: 15px; TEXT-ALIGN: left">:</TD><TD style="WIDTH: 126px; HEIGHT: 15px; TEXT-ALIGN: left"><asp:Label id="lblgender" runat="server" Font-Size="9px" Font-Names="Arial"></asp:Label> </TD><TD style="HEIGHT: 15px; TEXT-ALIGN: left"><asp:Label id="Label4" runat="server" Font-Size="9px" Text="Nationality" Font-Names="Arial"></asp:Label> </TD><TD style="HEIGHT: 15px; TEXT-ALIGN: left">:</TD><TD style="WIDTH: 126px; HEIGHT: 15px; TEXT-ALIGN: left"><asp:Label id="lblnationality" runat="server" Font-Size="9px" Font-Names="Arial"></asp:Label> </TD></TR><TR><TD style="TEXT-ALIGN: left">
                    <asp:Label id="Label2" runat="server" Font-Size="9px" Text="Age " Font-Names="Arial"></asp:Label> </TD><TD style="TEXT-ALIGN: left">:</TD><TD style="WIDTH: 126px; TEXT-ALIGN: left"><asp:Label id="lblage" runat="server" Font-Size="9px" Font-Names="Arial"></asp:Label> </TD><TD style="TEXT-ALIGN: left"><asp:Label id="lblgrowth11" runat="server" Font-Size="9px" Width="85px" Text="Growth Rate (%)" Font-Names="Arial"></asp:Label> </TD><TD style="TEXT-ALIGN: left">:</TD><TD style="WIDTH: 126px; TEXT-ALIGN: left"><asp:Label id="lblgrowth" runat="server" Font-Size="9px" Font-Names="Arial"></asp:Label> </TD></TR><TR><TD style="HEIGHT: 28px; TEXT-ALIGN: left">
                    <asp:Label id="Label11" runat="server" Font-Size="9px" Text="Smoker " Font-Names="Arial"></asp:Label> </TD><TD style="HEIGHT: 28px; TEXT-ALIGN: left">:</TD><TD style="WIDTH: 126px; HEIGHT: 28px; TEXT-ALIGN: left"><asp:Label id="lblsmoker" runat="server" Font-Size="9px" Font-Names="Arial"></asp:Label> </TD><TD style="HEIGHT: 28px; TEXT-ALIGN: left"><asp:Label id="Label5" runat="server" Font-Size="9px" Width="85px" Text="Contribution Term" Font-Names="Arial"></asp:Label> </TD><TD style="HEIGHT: 28px; TEXT-ALIGN: left">:</TD><TD style="WIDTH: 126px; HEIGHT: 28px"><asp:Label id="lblterm" runat="server" Font-Size="9px" Font-Names="Arial"></asp:Label> </TD></TR><TR><TD style="HEIGHT: 28px; TEXT-ALIGN: left">  
                    <asp:Label id="lblresid" runat="server" Font-Size="9px" Font-Names="Arial" Text="Resident"></asp:Label> </TD><TD style="HEIGHT: 28px; TEXT-ALIGN: left"> :</TD><TD style="WIDTH: 126px; HEIGHT: 28px; TEXT-ALIGN: left"><asp:Label id="lblresident" runat="server" Font-Size="9px" Font-Names="Arial" ></asp:Label></TD><TD style="HEIGHT: 28px; TEXT-ALIGN: left"><asp:Label id="Label22" runat="server" Font-Size="8px" Width="85px" Text="Birth Country" Font-Names="Arial"></asp:Label> </TD><TD style="HEIGHT: 28px; TEXT-ALIGN: left">:</TD><TD style="WIDTH: 126px; HEIGHT: 28px"><asp:Label id="lblBirthCountry" runat="server" Font-Size="8px" Font-Names="Arial"></asp:Label> </TD></TR><TR><TD style="HEIGHT: 28px; text-align: left;">
                    &nbsp;</TD>
                    <td style="HEIGHT: 28px; TEXT-ALIGN: left">&nbsp;</td>
                    <td style="WIDTH: 126px; HEIGHT: 28px; TEXT-ALIGN: left">
                        &nbsp;</td>
                    <td style="HEIGHT: 28px; TEXT-ALIGN: left">&nbsp;</td>
                    <td style="HEIGHT: 28px; TEXT-ALIGN: left">&nbsp;</td>
                    <td style="WIDTH: 126px; HEIGHT: 28px">&nbsp;</td>
                    </TR>
                    <tr>
                        <td colspan="6" style="HEIGHT: 39px">&nbsp;<asp:GridView ID="dg_fund" runat="server" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="4" ForeColor="Black" style="FONT-SIZE: 9px; FONT-FAMILY: arial" Width="248px">
                            <FooterStyle BackColor="#CCCC99" ForeColor="Black" />
                            <HeaderStyle BackColor="#333333" Font-Bold="True" ForeColor="White" />
                            <PagerStyle BackColor="White" ForeColor="Black" HorizontalAlign="Right" />
                            <RowStyle Font-Names="Arial" Font-Size="X-Small" HorizontalAlign="Left" VerticalAlign="Top" />
                            <SelectedRowStyle BackColor="#CC3333" Font-Bold="True" ForeColor="White" />
                            </asp:GridView>
                        </td>
                    </tr>
                    </TBODY></TABLE>
                  


                </asp:View>
                <asp:View ID="Tab2" runat="server">
                    <TABLE><TBODY><TR><TD style="TEXT-ALIGN: center" colSpan=6><asp:Label style="FONT-WEIGHT: bold;
    TEXT-ALIGN: center; font-size: 8px; font-family: Arial;" id="Label18" runat="server" Width="176px" Font-Underline="True">Life2 Information & Benefits</asp:Label>
    </TD></TR><TR><TD style="TEXT-ALIGN: left"><asp:Label id="Label19" runat="server" Text="Name " Font-Names="Arial" Font-Size="8px"></asp:Label></TD><TD style="TEXT-ALIGN: left">:</TD>
    <TD style="WIDTH: 126px; TEXT-ALIGN: left" colSpan=4><asp:Label id="lblname2" runat="server" style="font-weight: normal; font-size: 8px; font-family: Arial" Font-Names="Arial" Font-Size="8px" Width="224px"></asp:Label>
     </TD></TR><TR><TD style="HEIGHT: 15px; TEXT-ALIGN: left"><asp:Label id="Label21" runat="server"
      Text="Gender " Font-Names="Arial" Font-Size="8px"></asp:Label></TD><TD style="HEIGHT: 15px; TEXT-ALIGN: left">:</TD>
      <TD style="WIDTH: 126px; HEIGHT: 15px; TEXT-ALIGN: left"><asp:Label id="lblgender2" runat="server" style="font-size: 8px; font-family: arial" Font-Names="Arial" Font-Size="8px"></asp:Label></TD><TD style="HEIGHT: 15px; TEXT-ALIGN: left"><asp:Label id="Label23" runat="server" 
      Text="Nationality" Font-Names="Arial" Font-Size="8px"></asp:Label></TD><TD style="HEIGHT: 15px; TEXT-ALIGN: left">:</TD>
      <TD style="WIDTH: 126px; HEIGHT: 15px; TEXT-ALIGN: left"><asp:Label id="lblnationality2" runat="server" Font-Names="Arial" Font-Size="8px"></asp:Label></TD></TR><TR><TD style="TEXT-ALIGN: left"><asp:Label id="Label25" runat="server" Text="Age " Font-Names="Arial" Font-Size="8px" style="font-size: 9px; font-family: arial"></asp:Label></TD><TD style="TEXT-ALIGN: left">:</TD><TD style="WIDTH: 126px; TEXT-ALIGN: left">
      <asp:Label id="lblage2" runat="server" Font-Names="Arial" Font-Size="8px"></asp:Label></TD><TD style="TEXT-ALIGN: left">
      <asp:Label id="lblgrowth112" runat="server" Width="85px" Text="Growth Rate (%)" Font-Names="Arial" Font-Size="8px"></asp:Label></TD><TD style="TEXT-ALIGN: left">:</TD><TD style="WIDTH: 126px; TEXT-ALIGN: left">
      <asp:Label id="lblgrowth2" runat="server" Font-Names="Arial" Font-Size="8px"></asp:Label></TD></TR><TR><TD style="HEIGHT: 28px;
       TEXT-ALIGN: left"><asp:Label id="Label29" runat="server" Text="Smoker " Font-Names="Arial" Font-Size="8px"></asp:Label>
       </TD><TD style="HEIGHT: 28px; TEXT-ALIGN: left">:</TD>
       <TD style="WIDTH: 126px; HEIGHT: 28px; TEXT-ALIGN: left">
       <asp:Label id="lblsmoker2" runat="server" Font-Names="Arial" Font-Size="8px"></asp:Label></TD><TD style="HEIGHT: 28px; TEXT-ALIGN: left">
       <asp:Label id="Label31" runat="server" Width="85px" Text="Payment Term" Font-Names="Arial" Font-Size="8px"></asp:Label></TD><TD style="HEIGHT: 28px; TEXT-ALIGN: left">:</TD>
       <TD style="WIDTH: 126px; HEIGHT: 28px"><asp:Label id="lblterm2" runat="server" Font-Names="Arial" Font-Size="8px"></asp:Label></TD>
       </TR>
                    <tr>
                        <td style="height: 28px; text-align: left">
                        </td>
                        <td style="height: 28px; text-align: left">
                        </td>
                        <td style="width: 126px; height: 28px; text-align: left">
                        </td>
                        <td style="height: 28px; text-align: left">
                            <asp:Label ID="Label20" runat="server" Font-Names="Arial" Font-Size="8px" Text="Birth Country"
                                Width="85px"></asp:Label></td>
                        <td style="height: 28px; text-align: left">
                        </td>
                        <td style="width: 126px; height: 28px">
                            <asp:Label ID="lblBirthCountry2" runat="server" Font-Names="Arial" Font-Size="8px"></asp:Label></td>
                    </tr>
                    <TR><TD style="HEIGHT: 39px" colSpan=6>&nbsp;<asp:GridView id="dg_fund2" runat="server"
        ForeColor="Black" Width="248px" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None"
         BorderWidth="1px" CellPadding="4" style="font-size: 8px; font-family: arial" Font-Names="Arial" Font-Size="9px">
<RowStyle HorizontalAlign="Left" VerticalAlign="Top" Font-Names="Arial" Font-Size="X-Small"></RowStyle>

<FooterStyle BackColor="#CCCC99" ForeColor="Black"></FooterStyle>

<PagerStyle HorizontalAlign="Right" BackColor="White" ForeColor="Black"></PagerStyle>

<SelectedRowStyle BackColor="#CC3333" Font-Bold="True" ForeColor="White"></SelectedRowStyle>

<HeaderStyle BackColor="#333333" Font-Bold="True" ForeColor="White"></HeaderStyle>
</asp:GridView></TD></TR></TBODY></TABLE>
                  </asp:View>
           
            </asp:MultiView>  
     
 </TD><TD width="50%"><TABLE><TBODY><TR><TD style="BORDER-RIGHT: thin inset; BORDER-TOP: thin inset; VERTICAL-ALIGN: top; BORDER-LEFT: thin inset; WIDTH: 62px; BORDER-BOTTOM: thin inset; HEIGHT: 176px"><asp:Label style="FONT-WEIGHT: bold; TEXT-ALIGN: center" id="Label7" runat="server" Width="176px">Contribution Summary</asp:Label> <TABLE><TBODY><TR><TD style="TEXT-ALIGN: left">&nbsp;<asp:Label id="Label9" runat="server" Text="Minimum Contribution"></asp:Label></TD><TD style="TEXT-ALIGN: left" class="auto-style8"><asp:TextBox style="TEXT-ALIGN: center" id="tb_min" tabIndex=19 runat="server" Font-Bold="True" Font-Size="10px" ForeColor="Red" Width="80px" BackColor="LightGray" AutoPostBack="True" Font-Names="Verdana" ReadOnly="True"></asp:TextBox></TD></TR><TR><TD style="TEXT-ALIGN: left"><asp:Label id="Label10" runat="server" Text="Target Contribution"></asp:Label></TD><TD style="TEXT-ALIGN: left" align=left class="auto-style8">
            <asp:TextBox style="TEXT-ALIGN: center" id="tb_max" tabIndex=19 runat="server" Font-Bold="True" Font-Size="10px" ForeColor="Red" Width="80px" BackColor="LightGray" AutoPostBack="True" Font-Names="Verdana" ReadOnly="True" ></asp:TextBox></TD></TR><TR><TD style="TEXT-ALIGN: left"><asp:Label id="Label12" runat="server" Text="Frequency"></asp:Label></TD>
            <TD style="TEXT-ALIGN: left" class="auto-style8"><asp:TextBox style="TEXT-ALIGN: center" id="tb_freq" tabIndex=19 runat="server" Font-Bold="True" Font-Size="10px" ForeColor="Red" Width="80px" BackColor="LightGray" AutoPostBack="True" Font-Names="Verdana" ReadOnly="True" ></asp:TextBox></TD></TR><TR><TD style="TEXT-ALIGN: left"><asp:Label id="Label13" runat="server" Text="Currency"></asp:Label></TD><TD style="TEXT-ALIGN: left" class="auto-style8"><asp:TextBox style="TEXT-ALIGN: center" id="tb_curr" tabIndex=19 runat="server" Font-Bold="True" Font-Size="10px" ForeColor="Red" Width="80px" BackColor="LightGray" AutoPostBack="True" Font-Names="Verdana" ReadOnly="True" ></asp:TextBox></TD></TR><TR><TD style="TEXT-ALIGN: left"><asp:Label id="Label14" runat="server" Text="Planned Contribution"></asp:Label></TD><TD style="TEXT-ALIGN: left" class="auto-style8"><cc1:FilteredTextBoxExtender id="FilteredTextBoxExtender2" runat="Server" InvalidChars='ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz_-=+?/>.<|\":;~`!@#$%^&*()' FilterMode="InvalidChars" TargetControlID="my_contr"></cc1:FilteredTextBoxExtender>
            <asp:TextBox id="my_contr" tabIndex=19 runat="server" Font-Bold="True" Font-Size="10px" ForeColor="Red" Width="80px" BackColor="#FFFFC0" AutoPostBack="True" Font-Names="Verdana"  MaxLength="10" OnTextChanged="my_contr_TextChanged"></asp:TextBox></TD></TR><TR><TD style="TEXT-ALIGN: left"></TD><TD style="TEXT-ALIGN: left" class="auto-style5"><asp:Button id="btncalculate" onclick="btncalculate_Click" runat="server" Text="Calculate"></asp:Button></TD></TR></TBODY></TABLE></TD><%--<TD style="BORDER-RIGHT: thin inset; BORDER-TOP: thin inset; VERTICAL-ALIGN: top; BORDER-LEFT: thin inset; WIDTH: 62px; BORDER-BOTTOM: thin inset; HEIGHT: 176px"><asp:Label style="FONT-WEIGHT: bold; TEXT-ALIGN: center" id="Label8" runat="server" Width="208px">Cash Surrender Value</asp:Label> <TABLE style="WIDTH: 72px"><TBODY><TR><TD style="WIDTH: 3px; TEXT-ALIGN: left" align=left><asp:Label id="Label15" runat="server" Width="88px" Text="Cash Target @age"></asp:Label></TD><TD class="auto-style7">
            <asp:TextBox style="TEXT-ALIGN: center" id="csv_yr" tabIndex=19 runat="server" Font-Bold="True" Font-Size="10px" ForeColor="Red" Width="80px" BackColor="#FFFFC0" Font-Names="Verdana" MaxLength="3" OnTextChanged="csv_yr_TextChanged"></asp:TextBox><BR /><cc1:FilteredTextBoxExtender id="FilteredTextBoxExtender3" runat="server" InvalidChars='ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz_-=+?/>.<|\":;~`!@#$%^&*()' FilterMode="InvalidChars" TargetControlID="csv_yr"></cc1:FilteredTextBoxExtender></TD></TR><TR><TD style="WIDTH: 3px; TEXT-ALIGN: left" align=left><asp:Label id="Label16" runat="server" Width="80px" Text="Cash Value"></asp:Label></TD><TD class="auto-style7"><asp:TextBox id="csv_amt" tabIndex=19 runat="server" Font-Bold="True" Font-Size="10px" ForeColor="Red" Width="80px" BackColor="#FFFFC0" AutoPostBack="false" Font-Names="Verdana" MaxLength="10" OnTextChanged="csv_amt_TextChanged"></asp:TextBox><BR /><cc1:FilteredTextBoxExtender id="FilteredTextBoxExtender1" runat="server" InvalidChars='ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz_-=+?/>.<|\":;~`!@#$%^&*()' FilterMode="InvalidChars" TargetControlID="csv_amt"></cc1:FilteredTextBoxExtender></TD></TR><TR><TD style="WIDTH: 3px; HEIGHT: 42px; TEXT-ALIGN: left" align=left></TD><TD style="HEIGHT: 42px"><asp:Button id="btncal" onclick="btncal_Click" runat="server" Text="Process"></asp:Button>&nbsp;</TD></TR><TR><TD style="WIDTH: 3px; TEXT-ALIGN: left" align=left><asp:Label id="Label17" runat="server" Text="Contribution"></asp:Label></TD>
            <TD class="auto-style7"><asp:TextBox style="TEXT-ALIGN: center" id="csv_prem" tabIndex=19 runat="server" Font-Bold="True" Font-Size="10px" ForeColor="Red" Width="80px" BackColor="LightGray" AutoPostBack="True" Font-Names="Verdana" ReadOnly="True"></asp:TextBox></TD></TR><TR><TD style="WIDTH: 3px; TEXT-ALIGN: left" align=left></TD><TD></TD></TR></TBODY></TABLE>&nbsp;&nbsp; </TD>--%>

                                    </TR></TBODY></TABLE></TD></TR><TR><TD style="BORDER-RIGHT: thin outset; BORDER-TOP: thin outset; VERTICAL-ALIGN: top; BORDER-LEFT: thin outset; BORDER-BOTTOM: thin outset; TEXT-ALIGN: left" colSpan=2>&nbsp; &nbsp;<asp:Label id="lbl_err" runat="server" Visible="False" Font-Bold="True" Font-Size="10px" ForeColor="Red" Width="654px" Font-Names="Verdana"></asp:Label></TD></TR><TR><TD style="BORDER-RIGHT: thin outset; BORDER-TOP: thin outset; VERTICAL-ALIGN: top; BORDER-LEFT: thin outset; BORDER-BOTTOM: thin outset; TEXT-ALIGN: left" colSpan=2><%--   <asp:Panel ID="Panel8" runat="server">--%>
     

          <asp:Menu ID="Menu2" Width="216px" runat="server" orientation="Horizontal" StaticEnableDefaultPopOutImage="False"
                OnMenuItemClick="Menu2_MenuItemClick" RenderingMode="Table">
                <Items>                  
                    <asp:MenuItem ImageUrl="~/Images/Images/FundVenabled.jpg" Value="0" Text=""></asp:MenuItem>
                    <%--<asp:MenuItem ImageUrl="~/Images/images/ParWdisabled.jpg" Text=" " Value="1"></asp:MenuItem>
                  <asp:MenuItem ImageUrl="~/Images/images/RegWdisabled.jpg" Text=" " Value="2"></asp:MenuItem>--%>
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
</asp:GridView> </TD><TD style="VERTICAL-ALIGN: top"><asp:GridView id="dg_age" runat="server" Font-Size="X-Small" ForeColor="#333333" Font-Names="Verdana" CellPadding="4" GridLines="None" __designer:wfdid="w5">
<AlternatingRowStyle BackColor="White"></AlternatingRowStyle>

<EditRowStyle BackColor="#7C6F57"></EditRowStyle>

<FooterStyle BackColor="#1C5E55" Font-Bold="True" ForeColor="White"></FooterStyle>

<HeaderStyle BackColor="#1C5E55" Font-Bold="True" ForeColor="White"></HeaderStyle>

<PagerStyle HorizontalAlign="Center" BackColor="#666666" ForeColor="White"></PagerStyle>

<RowStyle BackColor="#E3EAEB"></RowStyle>

<SelectedRowStyle BackColor="#C5BBAF" Font-Bold="True" ForeColor="#333333"></SelectedRowStyle>
</asp:GridView> </TD></TR></TBODY></TABLE>
                    </asp:View>

  <asp:View ID="View2" runat="server">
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
          
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
          <tr>
              <td>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                  <asp:CheckBox id="chk_rw" runat="server" Font-Bold="False" Font-Size="12px" Width="271px" Text="What if i do regular withdrawls?" AutoPostBack="True" Font-Names="Verdana" OnCheckedChanged="chk_rw_CheckedChanged">
                  </asp:CheckBox>
                  
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; </td>
              

&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
          </tr>
          
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; 
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
          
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
</asp:MultiView>  

</TD></TR></TBODY></TABLE><asp:Label id="lblplanid" runat="server" ForeColor="White" Text="Label" Visible="False"></asp:Label></TD><TD style="HEIGHT: 453px" width="15%"><TABLE style="VERTICAL-ALIGN: middle; TEXT-ALIGN: center" width=50><TBODY><TR><TD style="WIDTH: 196px; HEIGHT: 42px"><asp:Button id="btn_sav" runat="server" Font-Size="12px" Width="110px" Text="Basic Information" OnClick="btn_sav_Click"></asp:Button> </TD></TR><TR><TD style="WIDTH: 196px; HEIGHT: 42px"><asp:Button id="btnIllustrate" runat="server" Font-Bold="False" Font-Size="12px" Text="Illustration" CausesValidation="False" EnableTheming="True" OnClick="btnIllustrate_Click" Height="25px" Width="85px"></asp:Button> </TD></TR>
            <tr>
                <td style="WIDTH: 196px; HEIGHT: 42px">
                    <asp:Button ID="btnSurrender" runat="server" CausesValidation="False" EnableTheming="True" Font-Bold="False" Font-Size="12px" OnClick="btn_recall_Click" Text="Surrender Details " Visible="False" />
                </td>
            </tr>
            </TBODY></TABLE></TD></TR></TBODY></TABLE>

   <rsweb:ReportViewer ID="ReportViewer2" runat="server" Visible="False" Height="16px">
            </rsweb:ReportViewer>
</contenttemplate>
    </asp:UpdatePanel>
  

</asp:Content>

