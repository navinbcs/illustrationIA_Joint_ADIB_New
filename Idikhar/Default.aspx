<%@ Page Title="" Language="C#" MasterPageFile="~/hyat/hyat.master"  AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="Idikhar_Default" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
        .auto-style1 {
            height: 25px;
        }
        .auto-style2 {
            width: 41px;
            height: 25px;
        }
        .auto-style3 {
            width: 100px;
            height: 25px;
        }
        .auto-style4 {
            width: 52px;
            height: 25px;
        }
        .auto-style5 {
            width: 47px;
            height: 25px;
        }
        .auto-style6 {
            width: 57px;
            height: 25px;
        }
    </style>
</asp:Content>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register assembly="Microsoft.ReportViewer.WebForms, Version=11.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>
<%@ Import Namespace="System.Threading" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">






    <table border="0" cellpadding="0"
        cellspacing="0" style="width: 100%">
        <tr>
            <td style="width: 622px; vertical-align: top; text-align: left;">
                  </td>
            <td style="vertical-align: top;
                width: 333px;
                text-align: center;">
                
          

 
    </td>
        </tr>
    </table>
    <asp:UpdateProgress id="UpdateProgress1"
        runat="server" AssociatedUpdatePanelID="UpdatePanel1" DynamicLayout="False">
        <progresstemplate>
<IMG src="../images/ajax-loader3.gif" />&nbsp;<SPAN style="FONT-SIZE: 11pt"><SPAN style="FONT-FAMILY: Verdana">Loading, Please wait.....</SPAN>&nbsp;</SPAN> 
</progresstemplate>
    </asp:UpdateProgress>
    <asp:ScriptManager
                            ID="ScripManager1"
                            runat="server" />
    <asp:UpdatePanel id="UpdatePanel1"
        runat="server">
        <contenttemplate>
      
          
        
<TABLE style="WIDTH: 100%" cellSpacing=0 cellPadding=0><TBODY>
<TR><TD ><asp:Label id="lblerror" runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" ForeColor="Red" Visible="False" Height="16px" BorderStyle="Solid" BorderWidth="1px"></asp:Label> </TD><TD style="VERTICAL-ALIGN: middle; TEXT-ALIGN: center" rowSpan=2><TABLE width=50><TBODY><TR><TD style="HEIGHT: 42px">
    &nbsp;</TD></TR>
<TR><TD><asp:Button id="btn_generate" tabIndex=31 onclick="btn_generate_Click" runat="server" Text="Process" Font-Size="8.25pt" Font-Names="Microsoft Sans Serif" Font-Bold="True" Width="110px" Enabled="False"></asp:Button> </TD></TR><TR><TD style="HEIGHT: 42px"><asp:Button id="btn_recall" onclick="btn_recall_Click" runat="server" Text="Recall" Font-Size="8.25pt" Font-Names="Microsoft Sans Serif" Font-Bold="True" Width="110px" Enabled="False" EnableTheming="False" CausesValidation="False" UseSubmitBehavior="False" TabIndex="40"></asp:Button> </TD></TR></TBODY></TABLE></TD></TR>
<TR><TD style="vertical-align:top ;">
  <asp:Panel ID="Panel1" runat="server"  >
<TABLE style="WIDTH: 100%" cellSpacing=0 cellPadding=0><TBODY>
<TR><TD style="BACKGROUND-ATTACHMENT: fixed; BACKGROUND-IMAGE: url('http://localhost:60469/Idikhar/images/salama%20teal.JPG');  BACKGROUND-REPEAT: repeat-x; HEIGHT: 26px; BACKGROUND-COLOR: transparent; width: 791px;" background="../images/salama teal.JPG"><asp:Label id="Label1" runat="server" Text="&nbsp;&nbsp;PLAN" Font-Size="11px" Font-Names="Verdana" Font-Bold="True"  ForeColor="White" BackColor="#6A6B1F" Width="765px"></asp:Label></TD></TR>
<TR><TD style="width: 791px" ><TABLE style="BORDER-RIGHT: 1px solid; WIDTH: 100%" cellSpacing=0 cellPadding=0 border=0>
<TBODY>
<TR><TD style="WIDTH: 33px; height: 20px;"><asp:Label id="lblplantype" runat="server" Text="&nbsp;&nbsp;Plan Name: " Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="100px" ForeColor="Black" EnableTheming="True"></asp:Label></TD><TD colSpan=3 style="height: 20px"><asp:DropDownList id="ddl_plan_type" tabIndex=1 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True"  OnSelectedIndexChanged="ddl_plan_type_SelectedIndexChanged" AutoPostBack="True" Width="250px"><asp:ListItem Value="1">IDIKHAR PLUS</asp:ListItem>
</asp:DropDownList></TD><td style="height: 20px">
 
  </td></TR></TBODY></TABLE></TD></TR>
<TR><TD style=" HEIGHT: 16px; width: 791px;"><asp:Label id="Label3" tabIndex=150 runat="server" Text="&nbsp;&nbsp;APPLICATION DETAILS" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" ForeColor="White" BackColor="#6A6B1F" Width="765px"></asp:Label></TD></TR>
<TR>
<TD style="width: 791px"  >
<table>
<tr>
<td style="width:32%; vertical-align:top; text-align: left;" >
  <asp:Panel ID="Panel21" runat="server" BorderColor="Gray" BorderStyle="Solid" BorderWidth="1px"  >
  <TABLE style="vertical-align: top" >
      <tr>
          <td colspan="3" style="height: 15px">
              <asp:Label ID="Label19" runat="server" BackColor="#6A6B1F" Font-Bold="True" Font-Names="Verdana"
                  Font-Size="11px" ForeColor="White" TabIndex="150" Text="LIFE 1" Width="100%"></asp:Label></td>
      </tr>
<TR><TD style="WIDTH: 100px; "><asp:Label id="lbl_name" tabIndex=174 runat="server" Text="Name: " Font-Size="11px"
 Font-Names="Verdana" Width="90px" ForeColor="Black"></asp:Label></TD><TD colSpan="2"  ><asp:TextBox id="txt_name" tabIndex=2 runat="server" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" Width="180px" AutoPostBack="True" OnTextChanged="txt_name_TextChanged" MaxLength="60"></asp:TextBox> 
     <AjaxToolkit:TextBoxWatermarkExtender id="TextBoxWaterMark" watermarkText="Type your Full Name" runat="server" 
     TargetControlID="txt_name" WatermarkCssClass="watermarked">
  </AjaxToolkit:TextBoxWatermarkExtender> <asp:RequiredFieldValidator id="RFVtxtfname" runat="server" 
  ErrorMessage='Missing Field!<br/>"<B>Name</B>" is required.' Display="None" ControlToValidate="txt_name"
   SetFocusOnError="True"></asp:RequiredFieldValidator> <ajaxToolkit:ValidatorCalloutExtender id="NReqE" runat="Server"
    TargetControlID="RFVtxtfname" width="200px" HighlightCssClass="validatorCalloutHighlight">
    </ajaxToolkit:ValidatorCalloutExtender> <AjaxToolkit:FilteredTextBoxExtender id="FTBfname"
     runat="Server" TargetControlID="txt_name" FilterMode="InvalidChars" InvalidChars='1234567890_-=+?/>.<,|\":;~`!@#$%^&*()'>
     </AjaxToolkit:FilteredTextBoxExtender> </TD></TR><TR><TD style="WIDTH: 100px;" align=left>
     <asp:Label id="lbl_dob" tabIndex=176 runat="server" Text="Date of Birth: " Font-Size="11px" Font-Names="Verdana" Width="90px" ForeColor="Black"></asp:Label></TD>
     
     <TD align=left colSpan=2 style="vertical-align: middle">

         
       <table align="center" border="0" cellpadding="0" cellspacing="0" style="position: static; "
            width="400">
            <tr>
           
 <td >
      
      <asp:DropDownList ID="DropDay" runat="server" AutoPostBack="True" OnSelectedIndexChanged="DropDownList3_SelectedIndexChanged" Width="45px" TabIndex="3" >
        </asp:DropDownList>      
        <asp:DropDownList ID="DropMonth" runat="server" OnSelectedIndexChanged="DropDownList2_SelectedIndexChanged" AutoPostBack="True" TabIndex="4" Width="50px">
        </asp:DropDownList>
          <asp:DropDownList ID="DropYear" runat="server" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged" AutoPostBack="True" TabIndex="5" Width="55px">
        </asp:DropDownList>
       
                </td>
                        <td>  <asp:Label style="TEXT-ALIGN: left" id="lbl_age" tabIndex="177" runat="server" Text=" Age &nbsp;" Font-Size="9px" Font-Names="Verdana" Width="23px"></asp:Label>   </td>
                 <td >
     
                     <asp:TextBox style="TEXT-ALIGN: center" id="ag_cust" runat="server" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" Width="20px" Enabled="False" ></asp:TextBox><asp:Label style="TEXT-ALIGN: left" id="Label8" runat="server" Text="(Last Birthday) " Font-Size="6pt" Font-Names="Verdana" Width="94px" Enabled="False"></asp:Label>   
                </td>
            </tr>
         
       
        </table>
        </TD>
         
         
         </TR>     
     
         <TR><TD style="WIDTH: 100px; vertical-align: super;" align=left><asp:Label id="lbl_gender" tabIndex=179 runat="server" Text="Gender: " Font-Size="11px" Font-Names="Verdana" Width="70px" ForeColor="Black"></asp:Label> </TD><TD style="WIDTH: 125px;" align=left><asp:RadioButtonList id="rbl_gender" tabIndex=6 runat="server" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" Width="80px"  AutoPostBack="True" OnSelectedIndexChanged="rbl_gender_SelectedIndexChanged"><asp:ListItem Selected="True" Value="0">Male</asp:ListItem>
<asp:ListItem Value="1">Female</asp:ListItem>
</asp:RadioButtonList>



</TD>
<TD style="TEXT-ALIGN: left; vertical-align: top;" align="left">
<table width="100%">
<tr>
<td>
<asp:Label id="Label5" tabIndex=179 runat="server" Text="&nbsp;&nbsp;Habits:" 
Font-Size="11px" Font-Names="Verdana"  ForeColor="Black"></asp:Label>
</td>

<td align="right" style="text-align: left">
<asp:RadioButtonList id="rbl_Smoker" tabIndex=7 runat="server" Font-Size="10px" 
Font-Names="Verdana" Font-Bold="True" Width="100px" 
 AutoPostBack="True" style="text-align: left" OnSelectedIndexChanged="rbl_Smoker_SelectedIndexChanged" ><asp:ListItem Selected="True" Value="0">Non-Smoker</asp:ListItem>
<asp:ListItem Value="1">Smoker</asp:ListItem>
</asp:RadioButtonList>
</td>
</tr>
</table>

</TD></TR><TR><TD style="WIDTH: 100px;" align=left>

<asp:Label id="Label6" tabIndex=179 runat="server" Text="Resident :" Font-Size="11px" Font-Names="Verdana" Width="80px" ForeColor="Black"></asp:Label></TD>
<TD style="" align=left colSpan=2>
<table>
<tr>
<td style="width: 123px; text-align: left">
<asp:DropDownList id="DropCountry" tabIndex=8 runat="server" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" Width="120px"  AutoPostBack="True" OnSelectedIndexChanged="DropCountry_SelectedIndexChanged"></asp:DropDownList>
</td>
<td style="width: 123px; text-align: left">
<asp:Label id="Label7" tabIndex=179 runat="server" Text="&nbsp;&nbsp;Nationality:" Font-Size="11px" Font-Names="Verdana" Width="80px" ForeColor="Black">
</asp:Label>
</td>
<td style="width: 123px; text-align: left">
<asp:DropDownList id="DropNationality" tabIndex=9 runat="server" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" Width="120px"  AutoPostBack="True" OnSelectedIndexChanged="DropNationality_SelectedIndexChanged" >
</asp:DropDownList>
</td>
</tr>
</table>




</TD>


</TR>
      <tr>
          <td align="left" style="width: 100px">
              <asp:Label ID="Label4" runat="server" Font-Names="Verdana" Font-Size="11px" ForeColor="Black"
                  TabIndex="179" Text="Birth Country:" Width="89px"></asp:Label></td>
          <td align="left" colspan="2">
              <asp:DropDownList id="DropBirth" tabIndex=10 runat="server" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" Width="120px"  AutoPostBack="True" OnSelectedIndexChanged="DropBirth_SelectedIndexChanged" >
              </asp:DropDownList></td>
      </tr>
      <tr>
          <td align="left" style="width: 100px"> <asp:Label ID="lblPhone" runat="server" Font-Names="Verdana" Font-Size="11px" ForeColor="Black" TabIndex="179" Text="Mobile No:" Width="89px"></asp:Label></td>
          <td align="left" colspan="2"><asp:TextBox ID="txtmobile" runat="server" MaxLength="12" AutoPostBack="True" OnTextChanged="txtmobile_TextChanged"></asp:TextBox>
              <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="Server" FilterMode="InvalidChars" InvalidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz_-=+?/&gt;.&lt;|\&quot;:;~`!@#$%^&amp;*()" TargetControlID="txtmobile">
              </ajaxToolkit:FilteredTextBoxExtender></td>
      </tr>
</TABLE>

  </asp:Panel>
   </td>
<td  style="width:32%;vertical-align:top; text-align: left;" >
  <asp:Panel ID="Panel22" runat="server" BorderColor="Gray" BorderStyle="Double" BorderWidth="1px" Visible="False"  >


  </asp:Panel>


    
</td>
</tr>
</table>

</TD>

</TR>

<TR><TD style=" HEIGHT: 26px; width: 791px;"><asp:Label id="Label11" tabIndex=151 runat="server" Text="PLAN INFORMATION" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="765px" ForeColor="White" Height="18px" BackColor="#6A6B1F"></asp:Label></TD></TR>
<TR><TD style=" HEIGHT: 26px; width: 791px;">
<TABLE style="WIDTH: 100%; HEIGHT: 100%">
<TR>
<TD style="HEIGHT: 40px;width:15%">
<asp:Label style="TEXT-ALIGN: left" id="lbl_currency" tabIndex=184 runat="server" Text="&nbsp;&nbsp;Currency: " 
Font-Size="11px" Font-Names="Verdana"  ForeColor="Black"></asp:Label>
</TD>
<TD style=" HEIGHT: 40px;;width:15%"><asp:DropDownList id="l_currency" tabIndex=11 runat="server" Font-Size="10px" Font-Names="Verdana" Font-Bold="True"  OnSelectedIndexChanged="ddl_currency_SelectedIndexChanged" AutoPostBack="True"><asp:ListItem Selected="True">USD</asp:ListItem>
<asp:ListItem>AED</asp:ListItem>
</asp:DropDownList></TD><TD style="">
        <asp:Label ID="lbl_term" runat="server" Font-Names="Verdana" Font-Size="11px" ForeColor="Black" style="TEXT-ALIGN: left" tabIndex="186" Text="&nbsp;&nbsp;Plan Term: " Width="100px"></asp:Label>
    </TD>
 
 <TD style="">
        <asp:DropDownList ID="prem_no" runat="server" AutoPostBack="True" Font-Bold="True" Font-Names="Verdana" Font-Size="10px" OnSelectedIndexChanged="ddl_prem_SelectedIndexChanged" style="text-align: right" tabIndex="13" Width="90px">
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
         <asp:ListItem>16</asp:ListItem>
         <asp:ListItem>17</asp:ListItem>
         <asp:ListItem>18</asp:ListItem>
         <asp:ListItem>19</asp:ListItem>
         <asp:ListItem>20</asp:ListItem>
     
     </asp:DropDownList>
    </TD>


<TD style="WIDTH: 102px; TEXT-ALIGN: left">
    <asp:Label ID="lbl_term0" runat="server" Font-Names="Verdana" Font-Size="11px" ForeColor="Black" style="TEXT-ALIGN: left" tabIndex="186" Text="Contribution Term: " Width="100px"></asp:Label>
    </TD>
<TD style="">
    <asp:DropDownList ID="txtcontributionTerm" runat="server" AutoPostBack="True" Font-Bold="True" Font-Names="Verdana" Font-Size="10px" OnSelectedIndexChanged="txtcontributionTerm_SelectedIndexChanged" style="text-align: right" tabIndex="13" Width="90px">
        <asp:ListItem>5</asp:ListItem>
    </asp:DropDownList>
</TD>

        </TR>
<TR><TD style=""><asp:Label style="TEXT-ALIGN: left" id="lbl_freq" tabIndex=185 runat="server" 
Text="&nbsp;&nbsp;Frequency: " Font-Size="11px" Font-Names="Verdana" ForeColor="Black">
</asp:Label></TD><TD style="" ><asp:DropDownList id="l_frequency" tabIndex=14 runat="server" Font-Size="10px" Font-Names="Verdana" Font-Bold="True"  OnSelectedIndexChanged="ddl_freq_SelectedIndexChanged" AutoPostBack="True"><asp:ListItem Value="1">Yearly</asp:ListItem>
<asp:ListItem Value="2">Half Yearly</asp:ListItem>
<asp:ListItem Value="4">Quarterly</asp:ListItem>
<asp:ListItem Selected="True" Value="12">Monthly</asp:ListItem>
</asp:DropDownList> </TD>

<TD style="width:20%;HEIGHT: 40px; TEXT-ALIGN: left"><asp:Label ID="lblcontri" runat="server" Font-Names="Verdana" Font-Size="11px"
            ForeColor="Black" Height="26px" Style="text-align: left" TabIndex="190" Text="Contribution" Width="100%"></asp:Label></TD>
 <TD style=" width:15%;HEIGHT: 40px; TEXT-ALIGN: left" colSpan=1>
    <asp:TextBox ID="txtcontribution" runat="server" AutoPostBack="True" Font-Bold="True" Font-Names="Verdana"
        Font-Size="10px" MaxLength="10"  Style="text-align: right; height: 18px;"
        TabIndex="15" Width="90px" OnTextChanged="txtcontribution_TextChanged">5,000</asp:TextBox></TD>


<TD style="width:20%; HEIGHT: 40px">
<asp:Label style="TEXT-ALIGN: left" id="lbl_sum_covered" tabIndex=190 runat="server"
 Text=" Sum Covered: " Font-Size="11px" Font-Names="Verdana" Width="100%" 
 ForeColor="Black" Height="25px"></asp:Label></TD>
 <TD style="width:15%; HEIGHT: 40px">
 <AjaxToolkit:FilteredTextBoxExtender id="FBoxr2" runat="Server" TargetControlID="sa" 
 FilterMode="InvalidChars" InvalidChars='ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz_-=+?/>.<|\":;~`!@#$%^&*()'>
 </AjaxToolkit:FilteredTextBoxExtender><asp:TextBox style="TEXT-ALIGN: right" id="sa" tabIndex=16 runat="server"
  Font-Size="10px" Font-Names="Verdana" Font-Bold="True" Width="90px" AutoPostBack="True"
   OnTextChanged="txt_sum_covered_TextChanged" MaxLength="10">5,000</asp:TextBox>

</TD>

</TR>
    <tr>
        <td style="">
            <asp:Label ID="lbl_growth_rate" runat="server" Font-Names="Verdana" Font-Size="11px" ForeColor="Black" style="TEXT-ALIGN: left" tabIndex="188" Text="&nbsp;&nbsp;Growth Rate %: "></asp:Label>
        </td>
        <td style="">
            <asp:DropDownList ID="grth" runat="server" AutoPostBack="True" Font-Bold="True" Font-Names="Verdana" Font-Size="10px" OnSelectedIndexChanged="ddl_growth_rate_SelectedIndexChanged" tabIndex="12">
                <asp:ListItem>1</asp:ListItem>
                <asp:ListItem>1.5</asp:ListItem>
                <asp:ListItem>2</asp:ListItem>
                <asp:ListItem>2.5</asp:ListItem>
                <asp:ListItem>3</asp:ListItem>
                <asp:ListItem>3.5</asp:ListItem>
                <asp:ListItem>4</asp:ListItem>
                <asp:ListItem>4.5</asp:ListItem>
                <asp:ListItem>5</asp:ListItem>
                <asp:ListItem>5.5</asp:ListItem>
                <asp:ListItem>6</asp:ListItem>
                <asp:ListItem>6.5</asp:ListItem>
                <asp:ListItem>7</asp:ListItem>
                <asp:ListItem>7.5</asp:ListItem>
                <asp:ListItem>8</asp:ListItem>
                <asp:ListItem>8.5</asp:ListItem>
            </asp:DropDownList>
            <asp:RequiredFieldValidator ID="ReqredFldValid" runat="server" ControlToValidate="sa" Display="None" ErrorMessage="Missing Field!&lt;br/&gt;&quot;&lt;B&gt;Sum Cover&lt;/B&gt;&quot; is required." SetFocusOnError="True">
            </asp:RequiredFieldValidator>
        </td>
        <td style="width:20%;HEIGHT: 40px; TEXT-ALIGN: left">&nbsp;</td>
        <td colspan="1" style=" width:15%;HEIGHT: 40px; TEXT-ALIGN: left">&nbsp;</td>
        <td style="width:20%; HEIGHT: 40px">&nbsp;</td>
        <td style="width:15%; HEIGHT: 40px">&nbsp;</td>
    </tr>
</TABLE>
<ajaxToolkit:ValidatorCalloutExtender id="ValidatorCalloutExtender1" runat="server" TargetControlID="ReqredFldValid" width="200px" HighlightCssClass="validatorCalloutHighlight"></ajaxToolkit:ValidatorCalloutExtender><AjaxToolkit:FilteredTextBoxExtender id="FilteredTextBoxExtender1" runat="server" TargetControlID="txtcontribution" 
 FilterMode="InvalidChars" InvalidChars='ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz_-=+?/>.<|\":;~`!@#$%^&*()' Enabled="True">
</AjaxToolkit:FilteredTextBoxExtender>
</TD></TR><TR><TD style="WIDTH: 791px">
<asp:Label id="Label14" tabIndex=152 runat="server" Text="&nbsp;&nbsp;OPTIONAL BENEFIT DETAILS"
 Font-Size="11px" Font-Names="Verdana" Font-Bold="True" ForeColor="White" Height="18px" 
 BackColor="#6A6B1F" Width="765px"></asp:Label></TD></TR>
<tr>
    <td style="WIDTH: 791px">
        <AjaxToolkit:TabContainer ID="Benefits" runat="server" ActiveTabIndex="0" ScrollBars="None" 
            >
            <AjaxToolkit:TabPanel ID="TabLife1" runat="server" HeaderText="Life1" ScrollBars="Auto" Width="100%">
                <ContentTemplate>
            <table style="WIDTH: 100%; TEXT-ALIGN: center">
 <TR><TD style="WIDTH: 117px; HEIGHT: 26px; TEXT-ALIGN: center"><TABLE style="WIDTH: 100%; TEXT-ALIGN: center" id="TABLE1" language="javascript"  cellSpacing=1 cellPadding=1 border=1><TBODY><TR><TD style="HEIGHT: 14px; TEXT-ALIGN: left" colSpan=2><asp:Label style="TEXT-ALIGN: center" id="lbl_ben" tabIndex=194 runat="server" Text="Life 1 Benefits" Font-Size="11px" Font-Names="Verdana" Font-Bold="True"  ForeColor="Black"></asp:Label>





</TD><TD style="WIDTH: 41px; HEIGHT: 14px"><asp:Label style="TEXT-ALIGN: center" id="lbl_ben_term" tabIndex=195 runat="server" Text="Term" Font-Size="11px" Font-Names="Verdana" Font-Bold="False" Width="40px" ForeColor="Black"></asp:Label>





</TD><TD style="WIDTH: 100px; HEIGHT: 14px; TEXT-ALIGN: center"><asp:Label style="TEXT-ALIGN: center" id="lbl_ben_amt" tabIndex=196 runat="server" Text="Ben Amount " Font-Size="11px" Font-Names="Verdana" Width="70px" ForeColor="Black"></asp:Label>





</TD><TD style="WIDTH: 52px; HEIGHT: 14px; TEXT-ALIGN: center"><asp:Label style="TEXT-ALIGN: center" id="lbl_ben_min_amt" tabIndex=198 runat="server" Text="MIN Amt." Font-Size="11px" Font-Names="Verdana" Width="70px" ForeColor="Black"></asp:Label>





</TD><TD style="WIDTH: 47px; HEIGHT: 14px"><asp:Label style="TEXT-ALIGN: center" id="lbl_ben_max_amt" tabIndex=199 runat="server" Text="MAX Amt " Font-Size="11px" Font-Names="Verdana" Width="70px" ForeColor="Black"></asp:Label>





</TD><TD style="WIDTH: 57px; HEIGHT: 14px; TEXT-ALIGN: center"><asp:Label style="TEXT-ALIGN: center" id="lbl_ben_risk_pattern" tabIndex=200 runat="server" Text="Risk Pattern" Font-Size="11px" Font-Names="Verdana" Width="75px" ForeColor="Black" Visible="False"></asp:Label>





</TD></TR><TR><TD style="TEXT-ALIGN: left" colSpan=2><asp:CheckBox id="cb_ptd" tabIndex=17 runat="server" Text="Permanent Total Disability" Font-Size="10px" Font-Names="Verdana" Font-Bold="False" Width="300px" AutoPostBack="True" OnCheckedChanged="chk_tpd_CheckedChanged"></asp:CheckBox>





</TD><TD style="WIDTH: 41px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_tpd_term" tabIndex=28 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="30px" Height="15px" Enabled="False" ></asp:TextBox>





</TD><TD style="WIDTH: 100px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: right" id="ptd_sa" tabIndex=18 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Height="15px" AutoPostBack="True" OnTextChanged="txt_tpd_ben_amt_TextChanged" MaxLength="8"></asp:TextBox>





</TD><TD style="WIDTH: 52px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_tpd_min_amt" tabIndex=31 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Height="15px" Enabled="False"></asp:TextBox>





</TD><TD style="WIDTH: 47px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: right" id="txt_tpd_max_amt" tabIndex=32 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="65px" Height="15px" Enabled="False"></asp:TextBox>





</TD><TD style="WIDTH: 57px; TEXT-ALIGN: center"><asp:DropDownList id="ddl_tpd_risk_patern" tabIndex=33 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="82px" Visible="False" Enabled="False"><asp:ListItem Selected="True">Prepayment</asp:ListItem>
</asp:DropDownList>





</TD></TR><TR><TD style="HEIGHT: 27px; TEXT-ALIGN: left" colSpan=2><asp:CheckBox style="TEXT-ALIGN: left" id="cb_hdb" tabIndex=19 runat="server" Text="Hospital Cash Benefit" Font-Size="10px" Font-Names="Verdana" Font-Bold="False" Width="300px" AutoPostBack="True" OnCheckedChanged="chk_hcb_CheckedChanged"></asp:CheckBox>





</TD><TD style="WIDTH: 41px; HEIGHT: 27px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_hcb_term" tabIndex=34 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="30px" Height="15px" Enabled="False" ></asp:TextBox>





</TD><TD style="WIDTH: 100px; HEIGHT: 27px; TEXT-ALIGN: center"><asp:DropDownList id="Hcb_sa" tabIndex=20 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="64px" Enabled="False" OnSelectedIndexChanged="Hcb_sa_SelectedIndexChanged" AutoPostBack="True"></asp:DropDownList>





</TD><TD style="WIDTH: 52px; HEIGHT: 27px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_hcb_min_amt" tabIndex=37 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Height="15px" Enabled="False" ></asp:TextBox>





</TD><TD style="WIDTH: 47px; HEIGHT: 27px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: right" id="txt_hcb_max_amt" tabIndex=38 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="65px" Height="15px" Enabled="False"></asp:TextBox>





</TD><TD style="WIDTH: 57px; HEIGHT: 27px; TEXT-ALIGN: center"><asp:DropDownList id="ddl_tic_risk_patern" tabIndex=39 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="82px" Visible="False" Enabled="False"><asp:ListItem>Additional</asp:ListItem>
</asp:DropDownList>





</TD></TR><TR><TD style="TEXT-ALIGN: left" colSpan=2><asp:CheckBox id="cb_ci" tabIndex=21 runat="server" Text="Critical Illness" Font-Size="10px" Font-Names="Verdana" Font-Bold="False" Width="300px" AutoPostBack="True" OnCheckedChanged="chk_cic_CheckedChanged"></asp:CheckBox>





</TD><TD style="WIDTH: 41px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_cic_term" tabIndex=40 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="30px" Height="15px" Enabled="False"></asp:TextBox>





</TD><TD style="WIDTH: 100px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: right" id="ci_sa" tabIndex=22 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" AutoPostBack="True" OnTextChanged="txt_cic_ben_amt_TextChanged" MaxLength="8"></asp:TextBox>





</TD><TD style="WIDTH: 52px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_cic_min_amt" tabIndex=43 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Height="15px" Enabled="False" ></asp:TextBox>





</TD><TD style="WIDTH: 47px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: right" id="txt_cic_max_amt" tabIndex=44 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="65px" Height="15px" Enabled="False"></asp:TextBox>





</TD><TD style="WIDTH: 57px; TEXT-ALIGN: center"><asp:DropDownList id="ddl_cic_risk_patern" tabIndex=45 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="82px" Visible="False" Enabled="False"><asp:ListItem>Prepayment</asp:ListItem>
</asp:DropDownList>





</TD></TR><TR><TD style="TEXT-ALIGN: left" colSpan=2><asp:CheckBox id="cb_wp" tabIndex=23 runat="server" Text="Waiver of Contribution" Font-Size="10px" Font-Names="Verdana" Font-Bold="False" Width="300px" AutoPostBack="True" OnCheckedChanged="chk_woc_CheckedChanged"></asp:CheckBox>





</TD><TD style="WIDTH: 41px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_woc_term" tabIndex=46 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="30px" Height="15px" Enabled="False"></asp:TextBox>





</TD><TD style="WIDTH: 100px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: right" id="txt_woc_ben_amt" tabIndex=22 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Visible="False" Height="15px" OnTextChanged="txt_woc_ben_amt_TextChanged" ></asp:TextBox>





</TD><TD style="WIDTH: 52px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_woc_min_amt" tabIndex=49 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Visible="False" Height="15px" Enabled="False"></asp:TextBox>





</TD><TD style="WIDTH: 47px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: right" id="txt_woc_max_amt" tabIndex=50 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="65px" Visible="False" Height="15px" Enabled="False"></asp:TextBox>





</TD><TD style="WIDTH: 57px; TEXT-ALIGN: center"><asp:DropDownList id="ddl_woc_risk_patern" tabIndex=51 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="82px" Visible="False" Enabled="False"><asp:ListItem>Applicable</asp:ListItem>
</asp:DropDownList>





</TD></TR><TR><TD style="TEXT-ALIGN: left" colSpan=2><asp:CheckBox id="cb_adb" tabIndex=24 runat="server" Text="Accidental Death Benefit" Font-Size="10px" Font-Names="Verdana" Font-Bold="False" Width="300px" AutoPostBack="True" OnCheckedChanged="chk_adb_CheckedChanged"></asp:CheckBox>





</TD><TD style="WIDTH: 41px; HEIGHT: 27px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_adb_term" tabIndex=52 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="30px" Enabled="False" OnTextChanged="txt_adb_term_TextChanged" ></asp:TextBox>





</TD><TD style="WIDTH: 100px; HEIGHT: 27px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: right" id="adp_sa" tabIndex=25 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Height="15px" AutoPostBack="True" OnTextChanged="txt_adb_ben_amt_TextChanged" MaxLength="8"></asp:TextBox>





</TD><TD style="WIDTH: 52px; HEIGHT: 27px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_adb_min_amt" tabIndex=55 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Height="15px" Enabled="False" OnTextChanged="txt_adb_min_amt_TextChanged" ></asp:TextBox>





</TD><TD style="WIDTH: 47px; HEIGHT: 27px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: right" id="txt_adb_max_amt" tabIndex=56 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="65px" Height="15px" Enabled="False" OnTextChanged="txt_adb_max_amt_TextChanged"></asp:TextBox>





</TD><TD style="WIDTH: 57px; HEIGHT: 27px; TEXT-ALIGN: center"><asp:DropDownList id="ddl_adb_risk_patern" tabIndex=57 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="82px" Visible="False" Enabled="False"><asp:ListItem>Additional</asp:ListItem>
</asp:DropDownList>





</TD></TR><TR><TD style="HEIGHT: 16px; TEXT-ALIGN: left" colSpan=2><asp:CheckBox id="cb_ad" tabIndex=26 runat="server" Text="Accidental Total or Partial Permanent Disability " Font-Size="10px" Font-Names="Verdana" Font-Bold="False" Width="300px" AutoPostBack="True" OnCheckedChanged="chk_ad_CheckedChanged"></asp:CheckBox>





</TD><TD style="WIDTH: 41px; HEIGHT: 16px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_ad_term" tabIndex=52 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="30px" Enabled="False" ></asp:TextBox>





</TD><TD style="WIDTH: 100px; HEIGHT: 16px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: right" id="ad_sa" tabIndex=27 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Height="15px" AutoPostBack="True" OnTextChanged="txt_ad_ben_amt_TextChanged" MaxLength="8"></asp:TextBox>





</TD><TD style="WIDTH: 52px; HEIGHT: 16px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_ad_min_amt" tabIndex=55 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Height="15px" Enabled="False" OnTextChanged="txt_ad_min_amt_TextChanged"></asp:TextBox>





</TD><TD style="WIDTH: 47px; HEIGHT: 16px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: right" id="txt_ad_max_amt" tabIndex=56 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="65px" Height="15px" Enabled="False"></asp:TextBox>





</TD><TD style="WIDTH: 57px; HEIGHT: 16px; TEXT-ALIGN: center"><asp:DropDownList id="Dropad" tabIndex=57 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="82px" Visible="False" Enabled="False"><asp:ListItem>Additional</asp:ListItem>
</asp:DropDownList>





</TD></TR><TR><TD style="TEXT-ALIGN: left; " colSpan=2 class="auto-style1"><asp:CheckBox id="cb_fib" tabIndex=28 runat="server" Text="Family Income Benefit" Font-Size="10px" Font-Names="Verdana" Font-Bold="False" Width="300px" AutoPostBack="True" OnCheckedChanged="chk_Fib_CheckedChanged"></asp:CheckBox>





</TD><TD style="TEXT-ALIGN: center" class="auto-style2"><asp:DropDownList id="fib_trm" tabIndex=29 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="40px" Enabled="False" OnSelectedIndexChanged="fib_trm_SelectedIndexChanged" AutoPostBack="True"></asp:DropDownList>





</TD><TD style="TEXT-ALIGN: center" class="auto-style3"><asp:TextBox style="TEXT-ALIGN: right" id="fib_sa" tabIndex=30 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Height="15px" AutoPostBack="True" OnTextChanged="txt_fib_ben_amt_TextChanged" MaxLength="8"></asp:TextBox>





</TD><TD style="TEXT-ALIGN: center" class="auto-style4"><asp:TextBox style="TEXT-ALIGN: center" id="txt_fib_min_amt" tabIndex=55 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Height="15px" Enabled="False"></asp:TextBox>





</TD><TD style="TEXT-ALIGN: center" class="auto-style5"><asp:TextBox style="TEXT-ALIGN: right" id="txt_fib_max_amt" tabIndex=56 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="65px" Height="15px" Enabled="False"></asp:TextBox>





</TD><TD style="TEXT-ALIGN: center" class="auto-style6"><asp:DropDownList id="Dropfib" tabIndex=57 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="82px" Visible="False" Enabled="False"><asp:ListItem>Additional</asp:ListItem>
</asp:DropDownList>





</TD></TR></TBODY></TABLE></TD></TR>
 </table>
 
 <AjaxToolkit:FilteredTextBoxExtender id="Fex1" runat="server" TargetControlID="ptd_sa" 
 FilterMode="InvalidChars" InvalidChars='ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz_-=+?/>.<|\":;~`!@#$%^&*()' Enabled="True">
 </AjaxToolkit:FilteredTextBoxExtender>
 <AjaxToolkit:FilteredTextBoxExtender id="Fex2" runat="server" TargetControlID="ci_sa" 
 FilterMode="InvalidChars" InvalidChars='ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz_-=+?/>.<|\":;~`!@#$%^&*()' Enabled="True">
 </AjaxToolkit:FilteredTextBoxExtender>
 <AjaxToolkit:FilteredTextBoxExtender id="Fex3" runat="server" TargetControlID="adp_sa" 
 FilterMode="InvalidChars" InvalidChars='ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz_-=+?/>.<|\":;~`!@#$%^&*()' Enabled="True">
 </AjaxToolkit:FilteredTextBoxExtender>
                    <AjaxToolkit:FilteredTextBoxExtender id="Fex4" runat="server" TargetControlID="ad_sa" 
 FilterMode="InvalidChars" InvalidChars='ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz_-=+?/>.<|\":;~`!@#$%^&*()' Enabled="True">
                    </AjaxToolkit:FilteredTextBoxExtender>
                    <AjaxToolkit:FilteredTextBoxExtender id="Fex5" runat="server" TargetControlID="fib_sa" 
 FilterMode="InvalidChars" InvalidChars='ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz_-=+?/>.<|\":;~`!@#$%^&*()' Enabled="True">
                    </AjaxToolkit:FilteredTextBoxExtender>
                </ContentTemplate>
            </AjaxToolkit:TabPanel>
    <%--         <AjaxToolkit:TabPanel ID="TabLife2" runat="server" Enabled="False" HeaderText="Life2" Width="100%" >
                <ContentTemplate>
                
<%--                           <table  style="WIDTH: 100%; TEXT-ALIGN: center">
 <TR><TD style="WIDTH: 100px; HEIGHT: 26px; TEXT-ALIGN: center"><TABLE style="WIDTH: 100%; TEXT-ALIGN: center" id="TABLE2" language="javascript" onclick="return TABLE1_onclick()" cellSpacing=1 cellPadding=1 border=1><TBODY><TR><TD style="HEIGHT: 14px; TEXT-ALIGN: left" colSpan=2><asp:Label style="TEXT-ALIGN: left" id="Label4" tabIndex=194 runat="server" Text=" Life 2 Benefits" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="300px" ForeColor="Black"></asp:Label></TD><TD style="WIDTH: 41px; HEIGHT: 14px"><asp:Label style="TEXT-ALIGN: center" id="Label21" tabIndex=195 runat="server" Text="Term" Font-Size="11px" Font-Names="Verdana" Font-Bold="False" Width="40px" ForeColor="Black"></asp:Label></TD><TD style="WIDTH: 100px; HEIGHT: 14px; TEXT-ALIGN: center"><asp:Label style="TEXT-ALIGN: center" id="Label22" tabIndex=196 runat="server" Text="Ben Amount " Font-Size="11px" Font-Names="Verdana" Width="70px" ForeColor="Black"></asp:Label></TD><TD style="WIDTH: 52px; HEIGHT: 14px; TEXT-ALIGN: center"><asp:Label style="TEXT-ALIGN: center" id="Label23" tabIndex=198 runat="server" Text="MIN Amt." Font-Size="11px" Font-Names="Verdana" Width="70px" ForeColor="Black"></asp:Label></TD><TD style="WIDTH: 47px; HEIGHT: 14px"><asp:Label style="TEXT-ALIGN: center" id="Label24" tabIndex=199 runat="server" Text="MAX Amt " Font-Size="11px" Font-Names="Verdana" Width="70px" ForeColor="Black"></asp:Label></TD><TD style="WIDTH: 57px; HEIGHT: 14px; TEXT-ALIGN: center"><asp:Label style="TEXT-ALIGN: center" id="Label25" tabIndex=200 runat="server" Text="Risk Pattern" Font-Size="11px" Font-Names="Verdana" Width="75px" ForeColor="Black" Visible="False"></asp:Label></TD></TR><TR><TD style="TEXT-ALIGN: left" colSpan=2><asp:CheckBox id="cb_ptd2" tabIndex=30 runat="server" Text="Permanent Total Disability" Font-Size="10px" Font-Names="Verdana" Font-Bold="False" Width="300px" AutoPostBack="True" OnCheckedChanged="chk_tpd2_CheckedChanged"></asp:CheckBox></TD><TD style="WIDTH: 41px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_tpd_term2" tabIndex=28 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="30px" Height="15px" Enabled="False" ></asp:TextBox></TD><TD style="WIDTH: 100px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: right" id="ptd_sa2" tabIndex=30 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Height="15px" AutoPostBack="True" OnTextChanged="txt_tpd_ben_amt2_TextChanged"></asp:TextBox></TD><TD style="WIDTH: 52px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_tpd_min_amt2" tabIndex=31 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Height="15px" Enabled="False" ></asp:TextBox></TD><TD style="WIDTH: 47px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: right" id="txt_tpd_max_amt2" tabIndex=32 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="65px" Height="15px" Enabled="False" ></asp:TextBox></TD><TD style="WIDTH: 57px; TEXT-ALIGN: center"><asp:DropDownList id="Dropptd2" tabIndex=33 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="82px" Visible="False" Enabled="False"><asp:ListItem Selected="True">Prepayment</asp:ListItem>
</asp:DropDownList></TD></TR><TR><TD style="HEIGHT: 27px; TEXT-ALIGN: left" colSpan=2><asp:CheckBox style="TEXT-ALIGN: left" id="cb_hdb2" tabIndex=31 runat="server" Text="Hospital Cash Benefit" Font-Size="10px" Font-Names="Verdana" Font-Bold="False" Width="300px" AutoPostBack="True" OnCheckedChanged="chk_hcb2_CheckedChanged"></asp:CheckBox></TD><TD style="WIDTH: 41px; HEIGHT: 27px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_hcb_term2" tabIndex=34 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="30px" Height="15px" Enabled="False" ></asp:TextBox></TD><TD style="WIDTH: 100px; HEIGHT: 27px; TEXT-ALIGN: center"><asp:DropDownList id="Hcb_sa2" tabIndex=31 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="64px" Enabled="False" OnSelectedIndexChanged="Hcb_sa2_SelectedIndexChanged" AutoPostBack="True"></asp:DropDownList></TD><TD style="WIDTH: 52px; HEIGHT: 27px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_hcb_min_amt2" tabIndex=37 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Height="15px" Enabled="False"  ></asp:TextBox></TD><TD style="WIDTH: 47px; HEIGHT: 27px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: right" id="txt_hcb_max_amt2" tabIndex=38 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="65px" Height="15px" Enabled="False" ></asp:TextBox></TD><TD style="WIDTH: 57px; HEIGHT: 27px; TEXT-ALIGN: center"><asp:DropDownList id="Drophcb2" tabIndex=39 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="82px" Visible="False" Enabled="False"><asp:ListItem>Additional</asp:ListItem>
</asp:DropDownList></TD></TR><TR><TD style="TEXT-ALIGN: left" colSpan=2><asp:CheckBox id="cb_ci2" tabIndex=32 runat="server" Text="Critical Illness" Font-Size="10px" Font-Names="Verdana" Font-Bold="False" Width="300px" AutoPostBack="True" OnCheckedChanged="chk_cic2_CheckedChanged"></asp:CheckBox></TD><TD style="WIDTH: 41px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_cic_term2" tabIndex=40 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="30px" Height="15px" Enabled="False" ></asp:TextBox></TD><TD style="WIDTH: 100px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: right" id="ci_sa2" tabIndex=32 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" AutoPostBack="True" OnTextChanged="txt_cic_ben_amt2_TextChanged"></asp:TextBox></TD><TD style="WIDTH: 52px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_cic_min_amt2" tabIndex=43 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Height="15px" Enabled="False" ></asp:TextBox></TD><TD style="WIDTH: 47px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: right" id="txt_cic_max_amt2" tabIndex=44 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="65px" Height="15px" Enabled="False" ></asp:TextBox></TD><TD style="WIDTH: 57px; TEXT-ALIGN: center"><asp:DropDownList id="Dropci2" tabIndex=45 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="82px" Visible="False" Enabled="False"><asp:ListItem>Prepayment</asp:ListItem>
</asp:DropDownList></TD></TR><TR><TD style="TEXT-ALIGN: left" colSpan=2><asp:CheckBox id="cb_wp2" tabIndex=33 runat="server" Text="Waiver of Contribution" Font-Size="10px" Font-Names="Verdana" Font-Bold="False" Width="300px" AutoPostBack="True" OnCheckedChanged="chk_woc2_CheckedChanged"></asp:CheckBox></TD><TD style="WIDTH: 41px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_woc_term2" tabIndex=46 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="30px" Height="15px" Enabled="False" ></asp:TextBox></TD><TD style="WIDTH: 100px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: right" id="txt_woc_ben_amt2" tabIndex=33 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Visible="False" Height="15px" OnTextChanged="txt_woc_ben_amt2_TextChanged" ></asp:TextBox></TD><TD style="WIDTH: 52px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_woc_min_amt2" tabIndex=49 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Visible="False" Height="15px" Enabled="False" ></asp:TextBox></TD><TD style="WIDTH: 47px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: right" id="txt_woc_max_amt2" tabIndex=50 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="65px" Visible="False" Height="15px" Enabled="False" ></asp:TextBox></TD><TD style="WIDTH: 57px; TEXT-ALIGN: center"><asp:DropDownList id="Dropwoc2" tabIndex=51 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="82px" Visible="False" Enabled="False"><asp:ListItem>Applicable</asp:ListItem>
</asp:DropDownList></TD></TR><TR><TD style="TEXT-ALIGN: left" colSpan=2><asp:CheckBox id="cb_adb2" tabIndex=34 runat="server" Text="Accidental Death Benefit" Font-Size="10px" Font-Names="Verdana" Font-Bold="False" Width="300px" AutoPostBack="True" OnCheckedChanged="chk_adb2_CheckedChanged1"></asp:CheckBox></TD><TD style="WIDTH: 41px; HEIGHT: 27px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_adb_term2" tabIndex=52 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="30px" Enabled="False" ></asp:TextBox></TD><TD style="WIDTH: 100px; HEIGHT: 27px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: right" id="adp_sa2" tabIndex=34 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Height="15px" AutoPostBack="True" OnTextChanged="txt_adb_ben_amt2_TextChanged"></asp:TextBox></TD><TD style="WIDTH: 52px; HEIGHT: 27px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_adb_min_amt2" tabIndex=55 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Height="15px" Enabled="False" ></asp:TextBox></TD><TD style="WIDTH: 47px; HEIGHT: 27px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: right" id="txt_adb_max_amt2" tabIndex=56 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="65px" Height="15px" Enabled="False" ></asp:TextBox></TD><TD style="WIDTH: 57px; HEIGHT: 27px; TEXT-ALIGN: center"><asp:DropDownList id="Dropadb2" tabIndex=57 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="82px" Visible="False" Enabled="False"><asp:ListItem>Additional</asp:ListItem>
</asp:DropDownList></TD></TR><TR><TD style="HEIGHT: 16px; TEXT-ALIGN: left" colSpan=2><asp:CheckBox id="cb_ad2" tabIndex=35 runat="server" Text="Accidental Total or Partial Permanent Disability " Font-Size="10px" Font-Names="Verdana" Font-Bold="False" Width="300px" AutoPostBack="True" OnCheckedChanged="chk_ad2_CheckedChanged1"></asp:CheckBox></TD><TD style="WIDTH: 41px; HEIGHT: 16px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_ad_term2" tabIndex=52 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="30px" Enabled="False" ></asp:TextBox></TD><TD style="WIDTH: 100px; HEIGHT: 16px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: right" id="ad_sa2" tabIndex=35 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Height="15px" AutoPostBack="True" OnTextChanged="txt_ad_ben_amt2_TextChanged"></asp:TextBox></TD><TD style="WIDTH: 52px; HEIGHT: 16px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_ad_min_amt2" tabIndex=55 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Height="15px" Enabled="False" ></asp:TextBox></TD><TD style="WIDTH: 47px; HEIGHT: 16px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: right" id="txt_ad_max_amt2" tabIndex=56 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="65px" Height="15px" Enabled="False" ></asp:TextBox></TD><TD style="WIDTH: 57px; HEIGHT: 16px; TEXT-ALIGN: center"><asp:DropDownList id="Dropatpd2" tabIndex=57 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="82px" Visible="False" Enabled="False"><asp:ListItem>Additional</asp:ListItem>
</asp:DropDownList></TD></TR><TR><TD style="TEXT-ALIGN: left; height: 31px;" colSpan=2><asp:CheckBox id="cb_fib2" tabIndex=36 runat="server" Text="Family Income Benefit" Font-Size="10px" Font-Names="Verdana" Font-Bold="False" Width="300px" AutoPostBack="True" OnCheckedChanged="cb_fib2_CheckedChanged"></asp:CheckBox></TD><TD style="WIDTH: 41px; HEIGHT: 31px; TEXT-ALIGN: center"><asp:DropDownList id="fib_trm2" tabIndex=36 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="40px" Enabled="False" OnSelectedIndexChanged="fib_trm2_SelectedIndexChanged" AutoPostBack="True"></asp:DropDownList></TD><TD style="WIDTH: 100px; HEIGHT: 31px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: right" id="fib_sa2" tabIndex=36 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Height="15px" AutoPostBack="True" OnTextChanged="txt_fib_ben_amt2_TextChanged"></asp:TextBox></TD><TD style="WIDTH: 52px; HEIGHT: 31px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_fib_min_amt2" tabIndex=55 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Height="15px" Enabled="False" ></asp:TextBox></TD><TD style="WIDTH: 47px; HEIGHT: 31px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: right" id="txt_fib_max_amt2" tabIndex=56 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="65px" Height="15px" Enabled="False" ></asp:TextBox></TD><TD style="WIDTH: 57px; HEIGHT: 31px; TEXT-ALIGN: center"><asp:DropDownList id="Dropfib2" tabIndex=57 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="82px" Visible="False" Enabled="False"><asp:ListItem>Additional</asp:ListItem>
</asp:DropDownList></TD></TR></TBODY></TABLE></TD></TR>
 </table>--%>
   
<%-- <AjaxToolkit:FilteredTextBoxExtender id="Fex11" runat="server" TargetControlID="ptd_sa2" 
 FilterMode="InvalidChars" InvalidChars='ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz_-=+?/>.<|\":;~`!@#$%^&*()' Enabled="True">
 </AjaxToolkit:FilteredTextBoxExtender>
 <AjaxToolkit:FilteredTextBoxExtender id="Fex22" runat="server" TargetControlID="ci_sa2" 
 FilterMode="InvalidChars" InvalidChars='ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz_-=+?/>.<|\":;~`!@#$%^&*()' Enabled="True">
 </AjaxToolkit:FilteredTextBoxExtender>
 <AjaxToolkit:FilteredTextBoxExtender id="Fex33" runat="server" TargetControlID="adp_sa2" 
 FilterMode="InvalidChars" InvalidChars='ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz_-=+?/>.<|\":;~`!@#$%^&*()' Enabled="True">
 </AjaxToolkit:FilteredTextBoxExtender>
                    <AjaxToolkit:FilteredTextBoxExtender id="Fex44" runat="server" TargetControlID="ad_sa2" 
 FilterMode="InvalidChars" InvalidChars='ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz_-=+?/>.<|\":;~`!@#$%^&*()' Enabled="True">
                    </AjaxToolkit:FilteredTextBoxExtender>
                    <AjaxToolkit:FilteredTextBoxExtender id="Fex55" runat="server" TargetControlID="fib_sa2" 
 FilterMode="InvalidChars" InvalidChars='ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz_-=+?/>.<|\":;~`!@#$%^&*()' Enabled="True">
                    </AjaxToolkit:FilteredTextBoxExtender>--%>
              <%--  </ContentTemplate>
            </AjaxToolkit:TabPanel>--%>
        </AjaxToolkit:TabContainer></td>
</tr>
    <TR><TD style=" TEXT-ALIGN: center; width: 791px;"><asp:ListBox id="ListBox1" runat="server"  Visible="False" Height="30px" ></asp:ListBox></TD></TR></TBODY></TABLE>
     
</asp:Panel>


</TD></TR></TBODY></TABLE> <asp:TextBox id="TextBox6" runat="server" Width="12px" Visible="False"></asp:TextBox> <asp:TextBox id="TextBox9" runat="server" Width="12px" Visible="False"></asp:TextBox>&nbsp;<asp:TextBox id="TextBox7" runat="server" Width="12px" Visible="False"></asp:TextBox> <asp:TextBox id="TextBox10" runat="server" Width="12px" Visible="False"></asp:TextBox> <asp:TextBox id="txt_rel_code" runat="server" Width="100px" Visible="False"></asp:TextBox> <asp:TextBox id="txt_box_count" runat="server" Width="12px" Visible="False"></asp:TextBox>&nbsp;<asp:TextBox id="txtminprem" runat="server" Width="100px" Visible="False" ReadOnly="True"></asp:TextBox>&nbsp;<asp:TextBox id="txtmaxprem" runat="server" Width="100px" Visible="False" ReadOnly="True"></asp:TextBox> <asp:TextBox id="txt_miv_min_prem" runat="server" Width="100px" Visible="False"></asp:TextBox>&nbsp;<asp:TextBox id="txt_miv_max_prem" runat="server" Width="100px" Visible="False"></asp:TextBox>&nbsp;&nbsp; 
            <asp:Label id="lbl_uid" runat="server" Text="Label" Visible="False"></asp:Label> 
            <asp:Label ID="lblplanid" runat="server" Visible="False" Text="Label" ForeColor="White"></asp:Label>
    
</contenttemplate>




    </asp:UpdatePanel>
</asp:Content>

