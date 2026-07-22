<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="TermPlans_Default" MasterPageFile="~/TermPlans/TermMaster.master" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>


<%@ Register assembly="Microsoft.ReportViewer.WebForms, Version=11.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>


<%@ Import Namespace="System.Threading" %>




<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <table border="0" cellpadding="0"
        cellspacing="0" style="width: 100%">
        <tr>
            <td style="width: 622px; vertical-align: top; text-align: left;">
                  <asp:LoginStatus ID="LoginStatus1"
                    runat="server" Font-Bold="True"
                    Font-Names="Verdana" Font-Size="12px"
                    ForeColor="#FF00CC" Width="68px" LogoutAction="Redirect" LogoutPageUrl="../login.aspx" OnLoggingOut="LoginStatus1_LoggingOut"/>
            </td>
            <td style="vertical-align: top;
                width: 333px;
                text-align: right;">
<a href="../main.aspx" style="font-size: 12px; color: #ff00cc; font-family: Verdana">
    <strong>Home</strong> </a>
    <asp:UpdateProgress id="UpdateProgress1"
        runat="server" AssociatedUpdatePanelID="UpdatePanel1" DynamicLayout="False">
        <progresstemplate>
<IMG src="../images/ajax-loader3.gif" />&nbsp;<SPAN style="FONT-SIZE: 11pt"><SPAN style="FONT-FAMILY: Verdana">Loading, Please wait.....</SPAN>&nbsp;</SPAN> 
</progresstemplate>
    </asp:UpdateProgress></td>
        </tr>
    </table>
    <asp:ScriptManager id="ScriptManager1"
        runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel id="UpdatePanel1"
        runat="server">
        <contenttemplate>
      
          
        
<TABLE style="WIDTH: 100%" cellSpacing=0 cellPadding=0>
<TR><TD style="WIDTH: 771px; height: 20px;"><asp:Label id="Label2" runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="727px" Visible="False" Height="16px" BorderStyle="None"></asp:Label> </TD><TD style="VERTICAL-ALIGN: middle; TEXT-ALIGN: center" rowSpan=2></TD></TR>
<TR><TD style="vertical-align:top ">
  <asp:Panel ID="Panel1" runat="server"  >
  
<TABLE style="WIDTH: 100%" cellSpacing=0 cellPadding=0>
<TR><TD style="BACKGROUND-ATTACHMENT: fixed; BACKGROUND-IMAGE: url('http://localhost:61080/TermPlans/images/salama%20teal.JPG'); WIDTH: 883px; BACKGROUND-REPEAT: repeat-x; HEIGHT: 27px; BACKGROUND-COLOR: transparent" background="../images/salama teal.JPG"><asp:Label id="Label1" runat="server" Text="&nbsp;&nbsp;PLAN" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="765px" ForeColor="White" BackColor="#6A6B1F"></asp:Label></TD></TR>
<TR><TD style="HEIGHT: 39px"><TABLE style="BORDER-RIGHT: 1px solid; WIDTH: 100%" cellSpacing=0 cellPadding=0 border=0>

<TR><TD style="WIDTH: 33px; height: 20px;">
<asp:Label id="lblplantype" runat="server" Text="&nbsp;&nbsp;Plan Name: " Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="100px" ForeColor="Black" EnableTheming="True"></asp:Label></TD><TD colSpan=3 style="height: 20px"><asp:DropDownList id="ddl_plan_type" tabIndex=1 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="300px" OnSelectedIndexChanged="ddl_plan_type_SelectedIndexChanged" AutoPostBack="True">

</asp:DropDownList></TD><td style="height: 20px"> <asp:CheckBox id="CheckBox1" tabIndex=2 runat="server" Text="JOINT LIFE" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="300px" AutoPostBack="True" OnCheckedChanged="CheckBox1_CheckedChanged" /> </td></TR></TABLE>
</TD></TR>
<TR><TD style="">
<asp:Label id="Label3" tabIndex=150 runat="server" Text="&nbsp;&nbsp;APPLICATION DETAILS" Font-Size="11px" Font-Names="Verdana" Font-Bold="True"
 Width="765px" ForeColor="White" BackColor="#6A6B1F"></asp:Label></TD></TR>
<TR>
<TD style="width: 883px">


<table>
<tr>
<td style="width:50%; vertical-align:top;" >
  <asp:Panel ID="Panel21" runat="server" BorderColor="Gray" BorderStyle="Solid" BorderWidth="1px"  >
  <TABLE style="vertical-align: top" >
      <tr>
          <td colspan="3">
              <asp:Label ID="Label19" runat="server" BackColor="#6A6B1F" Font-Bold="True" Font-Names="Verdana"
                  Font-Size="11px" ForeColor="White" TabIndex="150" Text="LIFE 1" Width="100px"></asp:Label></td>
      </tr>
<TR><TD style="WIDTH: 100px; "><asp:Label id="lbl_name" tabIndex=174 runat="server" Text="Name: " Font-Size="11px"
 Font-Names="Verdana" Width="90px" ForeColor="Black"></asp:Label></TD><TD colSpan="2"  ></asp:DropDownList><asp:TextBox id="txt_name" tabIndex=4 runat="server" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" Width="180px" AutoPostBack="True" OnTextChanged="txt_name_TextChanged" MaxLength="60"></asp:TextBox> 
    <AjaxToolkit:TextBoxWatermarkExtender watermarkText="Type your Full Name" runat="server" 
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
            width="270">
            <tr>
           
 <td >
      
      <asp:DropDownList ID="DropDay" runat="server" AutoPostBack="True"  Width="45px" TabIndex="3" OnSelectedIndexChanged="DropDay_SelectedIndexChanged" Height="19px">
        </asp:DropDownList>      
        <asp:DropDownList ID="DropMonth" runat="server"  AutoPostBack="True" TabIndex="4" Width="50px" OnSelectedIndexChanged="DropMonth_SelectedIndexChanged">
        </asp:DropDownList>
          <asp:DropDownList ID="DropYear" runat="server"  AutoPostBack="True" TabIndex="5" Width="55px" OnSelectedIndexChanged="DropYear_SelectedIndexChanged">
        </asp:DropDownList>
       
                </td>
                        <td>  <asp:Label style="TEXT-ALIGN: left" id="lbl_age" tabIndex="177" runat="server" Text=" Age &nbsp;" Font-Size="9px" Font-Names="Verdana" Width="23px"></asp:Label>   </td>
                 <td >
     
                     <asp:TextBox style="TEXT-ALIGN: center" id="ag_cust" runat="server" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" Width="20px" Enabled="False" ></asp:TextBox>
                     <br />
                     <asp:Label style="TEXT-ALIGN: left" id="Label8" runat="server" Text="(Last Birthday)" Font-Size="6pt" Font-Names="Verdana"  Enabled="False"></asp:Label>   
                </td>
            </tr>
         
       
        </table>
         
    
        </TD>
         
         
         </TR>     
     
         <TR><TD style="WIDTH: 100px; vertical-align: super;" align=left><asp:Label id="lbl_gender" tabIndex=179 runat="server" Text="Gender: " Font-Size="11px" Font-Names="Verdana" Width="70px" ForeColor="Black"></asp:Label> </TD><TD style="WIDTH: 125px;" align=left><asp:RadioButtonList id="rbl_gender" tabIndex=5 runat="server" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" Width="80px"  AutoPostBack="True" OnSelectedIndexChanged="rbl_gender_SelectedIndexChanged"><asp:ListItem Selected="True" Value="0">Male</asp:ListItem>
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
<asp:RadioButtonList id="rbl_Smoker" tabIndex=6 runat="server" Font-Size="10px" 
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
<asp:DropDownList id="DropCountry" tabIndex=7 runat="server" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" Width="103px"  AutoPostBack="True" Height="16px" OnSelectedIndexChanged="DropCountry_SelectedIndexChanged"></asp:DropDownList>
</td>
<td style="width: 123px; text-align: left">
<asp:Label id="Label7" tabIndex=179 runat="server" Text="&nbsp;&nbsp;Nationality:" Font-Size="11px" Font-Names="Verdana" Width="66px" ForeColor="Black" Height="16px"></asp:Label>
</td>
<td style="width: 123px; text-align: left">
<asp:DropDownList id="DropNationality" tabIndex=8 runat="server" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" Width="120px"  AutoPostBack="True" OnSelectedIndexChanged="DropNationality_SelectedIndexChanged">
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
              <asp:DropDownList ID="DropBirth" runat="server" AutoPostBack="True" Font-Bold="True"
                  Font-Names="Verdana" Font-Size="10px" OnSelectedIndexChanged="DropBirth_SelectedIndexChanged"
                  TabIndex="8" Width="120px">
              </asp:DropDownList></td>
      </tr>
      <tr>
          <td align="left" style="width: 100px"><asp:Label ID="lblPhone" runat="server" Font-Names="Verdana" Font-Size="11px" ForeColor="Black"
                  TabIndex="179" Text="Mobile No:" Width="89px"></asp:Label></td>
          <td align="left" colspan="2">
              <asp:TextBox ID="txtmobile" runat="server" MaxLength="12" AutoPostBack="True" OnTextChanged="txtmobile_TextChanged"></asp:TextBox>
           
              <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="Server" FilterMode="InvalidChars" InvalidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz_-=+?/&gt;.&lt;|\&quot;:;~`!@#$%^&amp;*()" TargetControlID="txtmobile">
              </ajaxToolkit:FilteredTextBoxExtender>
          </td>
      </tr>
</TABLE>

  </asp:Panel>
   </td>
<td  style="width:50%;vertical-align:top;" >
  <asp:Panel ID="Panel22" runat="server" BorderColor="Gray" BorderStyle="Double" BorderWidth="1px" Visible="False"  >
<TABLE >
    <tr>
        <td colspan="4">
            <asp:Label ID="Label20" runat="server" BackColor="#6A6B1F" Font-Bold="True" Font-Names="Verdana"
                Font-Size="11px" ForeColor="White" TabIndex="150" Text="LIFE 2" Width="100px"></asp:Label></td>
    </tr>
<TR><TD style="WIDTH: 100px">
<asp:Label id="Label9" tabIndex=174 runat="server" Text="Name: " Font-Size="11px" Font-Names="Verdana" Width="90px" ForeColor="Black"></asp:Label>
</TD><TD colSpan=3><asp:TextBox id="txt_name2" tabIndex=10
    runat="server" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" Width="180px" AutoPostBack="True" 
    OnTextChanged="txt_name2_TextChanged" MaxLength="60"></asp:TextBox> <AjaxToolkit:TextBoxWatermarkExtender id="Wander1" 
    watermarkText="Type your Full Name" runat="server" TargetControlID="txt_name2" WatermarkCssClass="watermarked">
  </AjaxToolkit:TextBoxWatermarkExtender> <asp:RequiredFieldValidator id="RequiredFieldValidator1" runat="server"
   ErrorMessage='Missing Field!<br/>"<B>Name</B>" is required.' Display="None" ControlToValidate="txt_name2" SetFocusOnError="True"></asp:RequiredFieldValidator> <ajaxToolkit:ValidatorCalloutExtender id="ValidatorCalloutExtender2"
    runat="Server" TargetControlID="RFVtxtfname"  HighlightCssClass="validatorCalloutHighlight">
    </ajaxToolkit:ValidatorCalloutExtender> <AjaxToolkit:FilteredTextBoxExtender id="FilteredTextBoxExtender4"
     runat="Server" TargetControlID="txt_name2" FilterMode="InvalidChars" InvalidChars='1234567890_-=+?/>.<,|\":;~`!@#$%^&*()'>
     </AjaxToolkit:FilteredTextBoxExtender> </TD></TR>
     <TR><TD style=" vertical-align: middle;" align="left"><asp:Label id="Label10" tabIndex="176" runat="server" Text="Date of Birth: " Font-Size="11px" Font-Names="Verdana" Width="84px" ForeColor="Black"></asp:Label></TD>
     <TD align=left colSpan=3 style="vertical-align: middle">

           <table align="center" border="0" cellpadding="0" cellspacing="0" style="position: static; "
            width="270">
            <tr>
           
 <td >
      
      <asp:DropDownList ID="DropDay2" runat="server" AutoPostBack="True" OnSelectedIndexChanged="DropDay2_SelectedIndexChanged" Width="45px" TabIndex="3">
        </asp:DropDownList>      
        <asp:DropDownList ID="DropMonth2" runat="server" OnSelectedIndexChanged="DropMonth2_SelectedIndexChanged" AutoPostBack="True" TabIndex="4" Width="50px">
        </asp:DropDownList>
          <asp:DropDownList ID="DropYear2" runat="server" OnSelectedIndexChanged="DropYear2_SelectedIndexChanged" AutoPostBack="True" TabIndex="5" Width="55px">
        </asp:DropDownList>
       
                </td>
                        <td>  <asp:Label style="TEXT-ALIGN: left" id="Label12" tabIndex="177" runat="server" Text=" Age &nbsp;" Font-Size="9px" Font-Names="Verdana" Width="23px"></asp:Label>   </td>
                 <td >
     
                     <asp:TextBox style="TEXT-ALIGN: center" id="ag_cust2" runat="server" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" Width="20px" Enabled="False" ></asp:TextBox>
                     <br />
                     <asp:Label style="TEXT-ALIGN: left" id="Label13" runat="server" Text="(Nearest Birthday)" Font-Size="6pt" Font-Names="Verdana"  Enabled="False"></asp:Label>   
                </td>
            </tr>
         
       
        </table>
  
          </TD>
          
          
          
          </TR><TR><TD style="WIDTH: 100px;" align=left><asp:Label id="Label15" tabIndex=179 runat="server" Text="Gender: " Font-Size="11px" Font-Names="Verdana" Width="90px" ForeColor="Black"></asp:Label> </TD><TD  align=left><asp:RadioButtonList id="rbl_gender2" tabIndex=5 runat="server" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" Width="80px"  AutoPostBack="True" RepeatDirection="Vertical" OnSelectedIndexChanged="rbl_gender2_SelectedIndexChanged" ><asp:ListItem Selected="True" Value="0">Male</asp:ListItem>
<asp:ListItem Value="1">Female</asp:ListItem>
</asp:RadioButtonList></TD>
<TD style="TEXT-ALIGN: left; width: 191px;" align="left" colspan="2">
<table>
<tr>
<td>
<asp:Label id="Label16" tabIndex="179" runat="server" Text="&nbsp;&nbsp;Habits:" Font-Size="11px" Font-Names="Verdana" Width="46px" ForeColor="Black"></asp:Label>
</td>
<td>
<asp:RadioButtonList id="rbl_Smoker2" tabIndex=12 runat="server" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" 
Width="100px"  AutoPostBack="True" RepeatDirection="Vertical" OnSelectedIndexChanged="rbl_Smoker2_SelectedIndexChanged">
<asp:ListItem Selected="True" Value="0">Non-Smoker</asp:ListItem>
<asp:ListItem Value="1">Smoker</asp:ListItem>
</asp:RadioButtonList>
</td>
</tr>
</table>
</TD></TR>

<TR><TD style="W" align="left">
<asp:Label id="Label17" tabIndex=179 runat="server" Text="Resident :" Font-Size="11px" Font-Names="Verdana" Width="90px" ForeColor="Black"></asp:Label></TD><TD style="HEIGHT: 23px" align="left" colSpan="3">
<table style="text-align: left">
<tr>
<td style="height: 21px">
<asp:DropDownList id="dropcountry2" tabIndex=13 runat="server" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" Width="94px"  AutoPostBack="True" Height="20px"></asp:DropDownList>
</td>
<td style="height: 21px">
<asp:Label id="Label18" tabIndex=179 runat="server" Text="Nationality:" Font-Size="11px" Font-Names="Verdana" Width="55px" ForeColor="Black" Height="16px"></asp:Label>
</td>
<td style="height: 21px; text-align: left"><asp:DropDownList id="dropNationality2" tabIndex=14 runat="server" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" Width="120px"  AutoPostBack="True" OnSelectedIndexChanged="dropNationality2_SelectedIndexChanged">
</asp:DropDownList></td>
</tr>
</table>

</TD></TR>
    <tr>
        <td align="left">
            <asp:Label ID="Label23" runat="server" Font-Names="Verdana" Font-Size="11px" ForeColor="Black"
                TabIndex="179" Text="Birth Country:" Width="89px"></asp:Label></td>
        <td align="left" colspan="3" style="height: 23px">
            <asp:DropDownList ID="DropBirth2" runat="server" AutoPostBack="True" Font-Bold="True"
                Font-Names="Verdana" Font-Size="10px" 
                TabIndex="14" Width="120px" OnSelectedIndexChanged="DropBirth2_SelectedIndexChanged">
            </asp:DropDownList></td>
    </tr>
</TABLE>

  </asp:Panel>


    
</td>
</tr>
 
</table>

</TD>

</TR>
<TR><TD style="">&nbsp;<asp:Label id="Label11" tabIndex=151 runat="server" Text="PLAN INFORMATION" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="765px" ForeColor="White" BackColor="#6A6B1F"></asp:Label></TD></TR>
<TR><TD style=""><TABLE>
<TR><TD style="">
<asp:Label style="TEXT-ALIGN: left" id="lbl_currency" tabIndex=184 runat="server" Text="&nbsp;&nbsp;Currency: " Font-Size="11px" Font-Names="Verdana" Width="105px" ForeColor="Black"></asp:Label></TD><TD style=""><asp:DropDownList id="l_currency" tabIndex=15 runat="server" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" Width="115px"  AutoPostBack="True" OnSelectedIndexChanged="l_currency_SelectedIndexChanged"><asp:ListItem Selected="True">USD</asp:ListItem>
<asp:ListItem>AED</asp:ListItem>
</asp:DropDownList></TD><TD style="">
        <asp:Label ID="lbl_term" runat="server" Font-Names="Verdana" Font-Size="11px" ForeColor="Black" style="TEXT-ALIGN: left" tabIndex="186" Text="Plan Term: " Width="114px">

        </asp:Label>
                </TD><TD style=""><AjaxToolkit:FilteredTextBoxExtender id="FilteredTextBoxExtender2" runat="Server" TargetControlID="sa" FilterMode="InvalidChars" InvalidChars='ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz_-=+?/>.<|\":;~`!@#$%^&*()'></AjaxToolkit:FilteredTextBoxExtender>
        <asp:DropDownList ID="prem_no" runat="server" AutoPostBack="True" Font-Bold="True" Font-Names="Verdana" Font-Size="10px" OnSelectedIndexChanged="prem_no_SelectedIndexChanged" tabIndex="17" Width="115px">
            <asp:ListItem>2</asp:ListItem>
        </asp:DropDownList>
    </TD><TD style=" TEXT-ALIGN: left">
        <asp:Label ID="lbl_term0" runat="server" Font-Names="Verdana" Font-Size="11px" ForeColor="Black" style="TEXT-ALIGN: left" tabIndex="186" Text="Contribution Term: " Width="114px"></asp:Label>
    </TD><TD style="TEXT-ALIGN: left" colSpan=1>
        <asp:DropDownList ID="txtContrbutionTerm" runat="server" AutoPostBack="True" Font-Bold="True" Font-Names="Verdana" Font-Size="10px" tabIndex="17" Width="115px" OnSelectedIndexChanged="txtContrbutionTerm_SelectedIndexChanged">
            <asp:ListItem>2</asp:ListItem>
        </asp:DropDownList>
    </TD></TR>
<TR><TD style="HEIGHT: 21px"><asp:Label style="TEXT-ALIGN: left" id="lbl_freq" tabIndex=185 runat="server" Text="&nbsp;&nbsp;Frequency: " Font-Size="11px" Font-Names="Verdana" Width="100px" ForeColor="Black"></asp:Label></TD><TD style="WIDTH: 157px; height: 21px;"><asp:DropDownList id="l_frequency" tabIndex=18 runat="server" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" Width="115px"  AutoPostBack="True" OnSelectedIndexChanged="l_frequency_SelectedIndexChanged">
    <asp:ListItem Value="1">Yearly</asp:ListItem>
<asp:ListItem Value="2">Half Yearly</asp:ListItem>
<asp:ListItem Value="4">Quarterly</asp:ListItem>
<asp:ListItem Selected="True" Value="12">Monthly</asp:ListItem>
    <asp:ListItem Value="0">Single</asp:ListItem>
</asp:DropDownList> </TD><TD style="WIDTH: 74px; height: 21px;">
        <asp:Label ID="lbl_sum_covered" runat="server" Font-Names="Verdana" Font-Size="11px" ForeColor="Black" style="TEXT-ALIGN: left" tabIndex="190" Text="&nbsp;&nbsp;Sum Covered: " Width="100px"></asp:Label>
    </TD><TD style="WIDTH: 52px; height: 21px;">
        <asp:TextBox ID="sa" runat="server" AutoPostBack="True" Font-Bold="True" Font-Names="Verdana" Font-Size="10px" MaxLength="12" OnTextChanged="txt_sum_covered_TextChanged" style="TEXT-ALIGN: right" tabIndex="16" Width="107px">100,000</asp:TextBox>
    </TD><TD style="WIDTH: 100px; TEXT-ALIGN: left; ">
        <asp:Label ID="lbl_growth_rate" runat="server" Font-Names="Verdana" Font-Size="11px" ForeColor="Black" style="TEXT-ALIGN: left" tabIndex="188" Text="Amortization  %: " Visible="False" Width="120px"></asp:Label>
    </TD><TD style="WIDTH: 461067px; height: 21px;"><asp:RequiredFieldValidator id="ReqredFldValid" runat="server" ErrorMessage='Missing Field!<br/>"<B>Sum Cover</B>" is required.' Display="None" ControlToValidate="sa" SetFocusOnError="True"></asp:RequiredFieldValidator>
        <asp:DropDownList ID="grth" runat="server" AutoPostBack="True" Font-Bold="True" Font-Names="Verdana" Font-Size="10px" OnSelectedIndexChanged="l_frequency_SelectedIndexChanged" tabIndex="19" Visible="False" Width="115px">
            <asp:ListItem Value="9">9</asp:ListItem>
            <asp:ListItem Value="11">11</asp:ListItem>
        </asp:DropDownList>
    </TD></TR>
</TABLE>
<ajaxToolkit:ValidatorCalloutExtender id="ValidatorCalloutExtender1" runat="server" TargetControlID="ReqredFldValid" width="200px" HighlightCssClass="validatorCalloutHighlight"></ajaxToolkit:ValidatorCalloutExtender></TD></TR><TR><TD style="WIDTH: 883px"><asp:Label id="Label14" tabIndex=152 runat="server" Text="&nbsp;&nbsp;OPTIONAL BENEFIT DETAILS" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="765px" ForeColor="White" Height="18px" BackColor="#6A6B1F"></asp:Label></TD></TR><TR><TD style="WIDTH: 883px; HEIGHT: 26px; TEXT-ALIGN: center"><TABLE style="WIDTH: 100%; TEXT-ALIGN: center" id="TABLE1" language="javascript"  cellSpacing=1 cellPadding=1 border=1><TR><TD style="HEIGHT: 14px; TEXT-ALIGN: left" colSpan=2><asp:Label style="TEXT-ALIGN: center" id="lbl_ben" tabIndex=194 runat="server" Text="Benefits" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="300px" ForeColor="Black"></asp:Label></TD><TD style="WIDTH: 41px; HEIGHT: 14px"><asp:Label style="TEXT-ALIGN: center" id="lbl_ben_term" tabIndex=195 runat="server" Text="Term" Font-Size="11px" Font-Names="Verdana" Font-Bold="False" Width="40px" ForeColor="Black"></asp:Label></TD><TD style="WIDTH: 100px; HEIGHT: 14px; TEXT-ALIGN: center"><asp:Label style="TEXT-ALIGN: center" id="lbl_ben_amt" tabIndex=196 runat="server" Text="Ben Amount " Font-Size="11px" Font-Names="Verdana" Width="70px" ForeColor="Black"></asp:Label></TD><TD style="WIDTH: 86px; HEIGHT: 14px; TEXT-ALIGN: center"><asp:Label style="TEXT-ALIGN: center" id="lbl_ben_woc_amt" tabIndex=197 runat="server" Text="WOC Amt. " Font-Size="11px" Font-Names="Verdana" Width="70px" ForeColor="Black" Visible="False" Enabled="False"></asp:Label></TD><TD style="WIDTH: 52px; HEIGHT: 14px; TEXT-ALIGN: center"><asp:Label style="TEXT-ALIGN: center" id="lbl_ben_min_amt" tabIndex=198 runat="server" Text="MIN Amt." Font-Size="11px" Font-Names="Verdana" Width="70px" ForeColor="Black"></asp:Label></TD><TD style="WIDTH: 47px; HEIGHT: 14px"><asp:Label style="TEXT-ALIGN: center" id="lbl_ben_max_amt" tabIndex=199 runat="server" Text="MAX Amt " Font-Size="11px" Font-Names="Verdana" Width="70px" ForeColor="Black"></asp:Label></TD><TD style="WIDTH: 57px; HEIGHT: 14px; TEXT-ALIGN: center"><asp:Label style="TEXT-ALIGN: center" id="lbl_ben_risk_pattern" tabIndex=200 runat="server" Text="Risk Pattern" Font-Size="11px" Font-Names="Verdana" Width="75px" ForeColor="Black"></asp:Label></TD></TR><TR><TD style="TEXT-ALIGN: left" colSpan=2><asp:CheckBox id="cb_ptd" tabIndex=20 runat="server" Text="Permanent Total Disability" Font-Size="10px" Font-Names="Verdana" Font-Bold="False" Width="300px" AutoPostBack="True" OnCheckedChanged="chk_tpd_CheckedChanged"></asp:CheckBox></TD><TD style="WIDTH: 41px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_tpd_term" tabIndex=28 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="30px" Height="15px" Enabled="False" ></asp:TextBox></TD><TD style="WIDTH: 100px; TEXT-ALIGN: center">
    <asp:TextBox style="TEXT-ALIGN: right" id="ptd_sa" tabIndex=21 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Height="15px" AutoPostBack="True" OnTextChanged="ptd_sa_TextChanged" MaxLength="8" Enabled="False" ></asp:TextBox></TD><TD style="WIDTH: 86px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_tpd_woc_amt" tabIndex=30 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Visible="False" Height="15px" Enabled="False" ></asp:TextBox></TD><TD style="WIDTH: 52px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_tpd_min_amt" tabIndex=31 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Height="15px" Enabled="False"></asp:TextBox></TD><TD style="WIDTH: 47px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: right" id="txt_tpd_max_amt" tabIndex=32 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="65px" Height="15px" Enabled="False"></asp:TextBox></TD><TD style="WIDTH: 57px; TEXT-ALIGN: center"><asp:DropDownList id="ddl_tpd_risk_patern" tabIndex=33 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="82px" Enabled="False"><asp:ListItem Selected="True">Prepayment</asp:ListItem>
</asp:DropDownList></TD></TR><TR><TD style="TEXT-ALIGN: left" colSpan=2><asp:CheckBox id="cb_ci" tabIndex=22 runat="server" Text="Critical Illness" Font-Size="10px" Font-Names="Verdana" Font-Bold="False" Width="300px" AutoPostBack="True" OnCheckedChanged="chk_cic_CheckedChanged" Height="20px"></asp:CheckBox></TD><TD style="WIDTH: 41px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_cic_term" tabIndex=40 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="30px" Height="15px" Enabled="False"></asp:TextBox></TD><TD style="WIDTH: 100px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: right" id="ci_sa" tabIndex=23 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" AutoPostBack="True" OnTextChanged="ci_sa_TextChanged" MaxLength="8" Enabled="False" ></asp:TextBox></TD><TD style="WIDTH: 86px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_cic_woc_amt" tabIndex=42 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Visible="False" Height="15px" Enabled="False" ></asp:TextBox></TD><TD style="WIDTH: 52px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_cic_min_amt" tabIndex=43 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Height="15px" Enabled="False" ></asp:TextBox></TD><TD style="WIDTH: 47px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: right" id="txt_cic_max_amt" tabIndex=44 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="65px" Height="15px" Enabled="False"></asp:TextBox></TD><TD style="WIDTH: 57px; TEXT-ALIGN: center"><asp:DropDownList id="ddl_cic_risk_patern" tabIndex=45 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="82px" Enabled="False"><asp:ListItem>Prepayment</asp:ListItem>
</asp:DropDownList></TD></TR><TR><TD style="TEXT-ALIGN: left" colSpan=2><asp:CheckBox id="cb_wp" tabIndex=24 runat="server" Text="Waiver of Contribution" Font-Size="10px" Font-Names="Verdana" Font-Bold="False" Width="300px" AutoPostBack="True" OnCheckedChanged="chk_woc_CheckedChanged"></asp:CheckBox></TD><TD style="WIDTH: 41px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_woc_term" tabIndex=46 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="30px" Height="15px" Enabled="False"></asp:TextBox></TD><TD style="WIDTH: 100px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: right" id="txt_woc_ben_amt" tabIndex=25 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Visible="False" Height="15px" MaxLength="8" OnTextChanged="txt_woc_ben_amt_TextChanged" ></asp:TextBox></TD><TD style="WIDTH: 86px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_woc_woc_amt" tabIndex=48 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Visible="False" Height="15px" Enabled="False" ></asp:TextBox></TD><TD style="TEXT-ALIGN: center" colspan="3"><asp:DropDownList id="cmbwoc" tabIndex=51 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="153px" Visible="False">
    <asp:ListItem Value="1">Applicable to F.C.M.</asp:ListItem>
    <asp:ListItem Value="2">Applicable to S.C.M.</asp:ListItem>
    <asp:ListItem Value="3">Applicable to Both</asp:ListItem>
</asp:DropDownList></TD></TR><TR><TD style="TEXT-ALIGN: left" colSpan=2><asp:CheckBox id="cb_adb" tabIndex=26 runat="server" Text="Accidental Death Benefit" Font-Size="10px" Font-Names="Verdana" Font-Bold="False" Width="300px" AutoPostBack="True" OnCheckedChanged="chk_adb_CheckedChanged1"></asp:CheckBox></TD><TD style="WIDTH: 41px; HEIGHT: 27px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_adb_term" tabIndex=52 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="30px" Enabled="False"></asp:TextBox></TD><TD style="WIDTH: 100px; HEIGHT: 27px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: right" id="adp_sa" tabIndex=27 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Height="15px" AutoPostBack="True" OnTextChanged="adp_sa_TextChanged" MaxLength="8" Enabled="False" ></asp:TextBox></TD><TD style="WIDTH: 86px; HEIGHT: 27px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_adb_woc_amt" tabIndex=54 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Visible="False" Height="15px" Enabled="False" OnTextChanged="txt_adb_woc_amt_TextChanged" ></asp:TextBox></TD><TD style="WIDTH: 52px; HEIGHT: 27px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_adb_min_amt" tabIndex=55 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Height="15px" Enabled="False" ></asp:TextBox></TD><TD style="WIDTH: 47px; HEIGHT: 27px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: right" id="txt_adb_max_amt" tabIndex=56 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="65px" Height="15px" Enabled="False"></asp:TextBox></TD><TD style="WIDTH: 57px; HEIGHT: 27px; TEXT-ALIGN: center"><asp:DropDownList id="ddl_adb_risk_patern" tabIndex=57 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="82px" Enabled="False"><asp:ListItem>Additional</asp:ListItem>
</asp:DropDownList></TD></TR><TR><TD style="HEIGHT: 16px; TEXT-ALIGN: left" colSpan=2><asp:CheckBox id="cb_ad" tabIndex=28 runat="server" Text="Accidental Total or Partial Permanent Disability " Font-Size="10px" Font-Names="Verdana" Font-Bold="False" Width="300px" AutoPostBack="True" OnCheckedChanged="chk_ad_CheckedChanged1"></asp:CheckBox></TD><TD style="WIDTH: 41px; HEIGHT: 16px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_ad_term" tabIndex=52 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="30px" Enabled="False" ></asp:TextBox></TD><TD style="WIDTH: 100px; HEIGHT: 16px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: right" id="ad_sa" tabIndex=29 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Height="15px" AutoPostBack="True" OnTextChanged="ad_sa_TextChanged" MaxLength="8" Enabled="False" ></asp:TextBox></TD><TD style="WIDTH: 86px; HEIGHT: 16px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="TextBox3" tabIndex=54 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Visible="False" Height="15px" Enabled="False" ></asp:TextBox></TD><TD style="WIDTH: 52px; HEIGHT: 16px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_ad_min_amt" tabIndex=55 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Height="15px" Enabled="False"></asp:TextBox></TD><TD style="WIDTH: 47px; HEIGHT: 16px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: right" id="txt_ad_max_amt" tabIndex=56 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="65px" Height="15px" Enabled="False"></asp:TextBox></TD><TD style="WIDTH: 57px; HEIGHT: 16px; TEXT-ALIGN: center"><asp:DropDownList id="DropDownList1" tabIndex=57 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="82px" Enabled="False"><asp:ListItem>Additional</asp:ListItem>
</asp:DropDownList></TD></TR><TR><TD style="TEXT-ALIGN: left" colSpan=2><asp:CheckBox id="cb_fib" tabIndex=30 runat="server" Text="Family Income Benefit" Font-Size="10px" Font-Names="Verdana" Font-Bold="False" Width="300px" AutoPostBack="True" OnCheckedChanged="chk_Fib_CheckedChanged1"></asp:CheckBox></TD><TD style="WIDTH: 41px; HEIGHT: 27px; TEXT-ALIGN: center">
        <asp:TextBox ID="fib_trm" runat="server" Enabled="False" Font-Bold="True" Font-Names="Verdana" Font-Size="11px" style="TEXT-ALIGN: center" tabIndex="52" Width="30px"></asp:TextBox>
        </TD><TD style="WIDTH: 100px; HEIGHT: 27px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: right" id="fib_sa" tabIndex=31 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Height="15px" AutoPostBack="True" OnTextChanged="fib_sa_TextChanged" Enabled="False" MaxLength="8"></asp:TextBox></TD><TD style="WIDTH: 86px; HEIGHT: 27px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="TextBox12" tabIndex=54 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Visible="False" Height="15px" Enabled="False" ></asp:TextBox></TD><TD style="WIDTH: 52px; HEIGHT: 27px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: center" id="txt_fib_min_amt" tabIndex=55 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="70px" Height="15px" Enabled="False"></asp:TextBox></TD><TD style="WIDTH: 47px; HEIGHT: 27px; TEXT-ALIGN: center"><asp:TextBox style="TEXT-ALIGN: right" id="txt_fib_max_amt" tabIndex=56 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="65px" Height="15px" Enabled="False"></asp:TextBox></TD><TD style="WIDTH: 57px; HEIGHT: 27px; TEXT-ALIGN: center"><asp:DropDownList id="DropDownList2" tabIndex=57 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="82px" Enabled="False"><asp:ListItem>Additional</asp:ListItem>
</asp:DropDownList></TD></TR></TABLE></TD></TR></TABLE>
</asp:Panel>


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

</TD></TR>
<tr>
<td style="text-align: right;" align="right"  valign="top">
  <asp:Panel ID="Panel2" runat="server" BorderColor="Gray" BorderStyle="Solid" BorderWidth="1px" Width="100%" style="text-align: right"  >
  
  
  <TABLE width="100%">
      <tr>
          <td>
          </td>
          <td style="height: 22px">
    </td>
          <td style="height: 42px">
    <asp:Label ID="Label21" runat="server" Font-Names="Verdana" Font-Size="11px" ForeColor="Black"
        TabIndex="179" Text="Contribution :" Width="80px"></asp:Label>
    <asp:TextBox ID="txtcontribution" runat="server" AutoPostBack="True" Font-Bold="True"
        Font-Names="Verdana" Font-Size="11px" ForeColor="#400000" Height="15px" ReadOnly="True"
        Style="text-align: right" TabIndex="27" Width="80px" Enabled="False"></asp:TextBox></td>
          <td style="height: 42px">
          </td>
      </tr>
      </table>
      <table >
      <TR>
<TD style="width:10%; height: 22px;" valign="top" >
<asp:Button id="btn_generate" tabIndex=32 onclick="btn_generate_Click" runat="server" Text="Calculate"
 Font-Size="8.25pt" Font-Names="Microsoft Sans Serif" Font-Bold="True" Width="110px" Enabled="False" Height="22px"></asp:Button> </TD>
<TD  style="width:10%; height: 22px;" valign="top">
    &nbsp;</TD>   
        <td style="width:10%; height: 22px;">
            <asp:Button ID="btnrecall" runat="server" CausesValidation="False"
                EnableTheming="False" Font-Bold="True" Font-Names="Microsoft Sans Serif" Font-Size="8.25pt"
                Text="Recall" UseSubmitBehavior="False" Width="110px" Visible="False" OnClick="btn_recall_Click" TabIndex="33" /></td>
          <td style="width:10%; height: 22px;">
              <asp:Button ID="btnillust" runat="server" CausesValidation="False" EnableTheming="False" Font-Bold="True" Font-Names="Microsoft Sans Serif" Font-Size="8.25pt" OnClick="btnillust_Click" style="height: 21px" TabIndex="34" Text="Illustration" UseSubmitBehavior="False" Visible="False" Width="110px" />
          </td>
    </tr>
</TABLE>

</asp:Panel>

</td>
</tr>
<tr>
<td>
    &nbsp;</td>
</tr>



</TABLE>
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; 
            <asp:Label ID="lblplanid" runat="server" Text="Label" ForeColor="White"></asp:Label>
    
            <rsweb:ReportViewer ID="reportViewer1" runat="server" Height="23px" Visible="False" Font-Names="Verdana" Font-Size="8pt" WaitMessageFont-Names="Verdana" WaitMessageFont-Size="14pt">
                <LocalReport ReportPath="TermPlans\Reports\HemayaPlus.rdlc" enablehyperlinks="True">
                </LocalReport>
            </rsweb:ReportViewer>
    
            <rsweb:ReportViewer ID="ReportViewer2" runat="server" Visible="False" Height="16px">
            </rsweb:ReportViewer>
    
</contenttemplate>

<Triggers>
    <asp:PostBackTrigger ControlID="btnillust" />
  </Triggers>


    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content2" runat="server" contentplaceholderid="head">
    </asp:Content>
