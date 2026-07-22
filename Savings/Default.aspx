<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="Savings_Default" MasterPageFile="~/TermPlans/TermMaster.master" %>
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
                    ForeColor="#FF00CC" Width="68px" LogoutAction="Redirect" LogoutPageUrl="../login.aspx"/>
            </td>
            <td style="vertical-align: top;
                width: 333px;
                text-align: right;">
<a href="../Main.aspx" style="font-size: 12px; color: #ff00cc; font-family: Verdana">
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
<TR><TD style="WIDTH: 771px; height: 20px;"><asp:Label id="lblerror" runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="727px" Height="16px" BorderStyle="None"></asp:Label> </TD><TD style="VERTICAL-ALIGN: middle; TEXT-ALIGN: center" rowSpan=2></TD></TR>
<TR><TD style="vertical-align:top ">
  <asp:Panel ID="Panel1" runat="server"  >
  
<TABLE style="WIDTH: 100%" cellSpacing=0 cellPadding=0>
<TR><TD style="BACKGROUND-ATTACHMENT: fixed; BACKGROUND-IMAGE: url('http://localhost:63433/Savings/images/salama%20teal.JPG'); BACKGROUND-REPEAT: repeat-x; BACKGROUND-COLOR: transparent" background="../images/salama teal.JPG" class="auto-style1"><asp:Label id="Label1" runat="server" Text="&nbsp;&nbsp;PLAN" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="765px" ForeColor="White" BackColor="#6A6B1F"></asp:Label></TD></TR>
<TR><TD style="HEIGHT: 39px"><TABLE style="BORDER-RIGHT: 1px solid; WIDTH: 100%" cellSpacing=0 cellPadding=0 border=0>

<TR><TD style="WIDTH: 33px; height: 20px;">
<asp:Label id="lblplantype" runat="server" Text="&nbsp;&nbsp;Plan Name: " Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="100px" ForeColor="Black" EnableTheming="True"></asp:Label></TD><TD colSpan=3 style="height: 20px"><asp:DropDownList id="ddl_plan_type" tabIndex=1 runat="server" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="520px" OnSelectedIndexChanged="ddl_plan_type_SelectedIndexChanged" AutoPostBack="True" Height="20px">
</asp:DropDownList></TD><td style="height: 20px"> &nbsp;</td></TR></TABLE>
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
     
<TR><TD style="WIDTH: 100px; "><asp:Label id="lbl_name" tabIndex=174 runat="server" Text="Name: " Font-Size="11px"
 Font-Names="Verdana" Width="90px" ForeColor="Black"></asp:Label></TD><TD colSpan="2"  ><asp:TextBox id="txt_name" tabIndex=2 runat="server" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" Width="180px" AutoPostBack="True" OnTextChanged="txt_name_TextChanged" MaxLength="60"></asp:TextBox> 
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
     <%--<table>
     <tr>
     <td> <asp:TextBox id="txt_dob" tabIndex=3 runat="server" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" Width="90px" 
     AutoPostBack="True"  MaxLength="10" OnTextChanged="txt_dob_TextChanged" style="height: 18px"></asp:TextBox>  
    
         
     </td>
      <td>  <asp:ImageButton id="Image1" tabIndex=55  runat="Server" ImageUrl="~/images/Calendar_scheduleHS.png" AlternateText="Click to show calendar"></asp:ImageButton>   </td>
       <td>  <asp:Label style="TEXT-ALIGN: left" id="lbl_age" tabIndex="177" runat="server" Text=" Age &nbsp;" Font-Size="9px" Font-Names="Verdana" Width="23px"></asp:Label>   </td>
        <td><asp:TextBox style="TEXT-ALIGN: center" id="ag_cust" runat="server" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" Width="30px" Enabled="False" ></asp:TextBox> <asp:Label style="TEXT-ALIGN: left" id="Label8" tabIndex=177 runat="server" Text="(Nearest Birthday) " Font-Size="7pt" Font-Names="Verdana" Width="94px" Enabled="False"></asp:Label>    </td>
     </tr>
     
     </table>--%>
            <table align="center" border="0" cellpadding="0" cellspacing="0" style="position: static; "
            width="400">
            <tr>
    
 <td >
      
      <asp:DropDownList ID="DropDay" runat="server" AutoPostBack="True" OnSelectedIndexChanged="DropDownList3_SelectedIndexChanged" Width="45px" TabIndex="3">
        </asp:DropDownList>      
        <asp:DropDownList ID="DropMonth" runat="server" OnSelectedIndexChanged="DropDownList2_SelectedIndexChanged" AutoPostBack="True" TabIndex="4" Width="50px">
        </asp:DropDownList>
          <asp:DropDownList ID="DropYear" runat="server" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged" AutoPostBack="True" TabIndex="5" Width="55px">
        </asp:DropDownList>
       
                </td>
                        <td>  <asp:Label style="TEXT-ALIGN: left" id="lbl_age" tabIndex="177" runat="server" Text=" Age &nbsp;" Font-Size="9px" Font-Names="Verdana" Width="23px"></asp:Label>   </td>
                 <td >
     
                     <asp:TextBox style="TEXT-ALIGN: center" id="ag_cust" runat="server" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" Width="20px" Enabled="False" ></asp:TextBox><asp:Label style="TEXT-ALIGN: left" id="Label8" runat="server" Text="(Last  Birthday) " Font-Size="6pt" Font-Names="Verdana" Width="94px" Enabled="False"></asp:Label>   
                </td>
            </tr>
         
       
        </table>
     
     
   <%--  <ajaxToolkit:CalendarExtender id="calendarButtonExtender" runat="server" TargetControlID="txt_dob" PopupButtonID="Image1"></ajaxToolkit:CalendarExtender>
      <ajaxToolkit:TextBoxWatermarkExtender id="TBWExtender2" watermarkText="MM/DD/YYYY" runat="server" TargetControlID="txt_dob" WatermarkCssClass="watermarked">
      </ajaxToolkit:TextBoxWatermarkExtender> --%>
         
    
        </TD>
         
         
         </TR>     
     
         <TR><TD style="WIDTH: 100px; vertical-align: super;" align=left><asp:Label id="lbl_gender"  runat="server" Text="Gender: " Font-Size="11px" Font-Names="Verdana" Width="70px" ForeColor="Black"></asp:Label> </TD><TD style="WIDTH: 125px;" align=left><asp:RadioButtonList id="rbl_gender" tabIndex=6 runat="server" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" Width="80px"  AutoPostBack="True" OnSelectedIndexChanged="rbl_gender_SelectedIndexChanged"><asp:ListItem Selected="True" Value="0">Male</asp:ListItem>
<asp:ListItem Value="1">Female</asp:ListItem>
</asp:RadioButtonList>



</TD>
<TD style="TEXT-ALIGN: left; vertical-align: top;" align="left">
<table style="height: 55px; width: 100%">
<tr>
<td>
<%--<asp:Label id="Label5"  runat="server" Text="Habits:" 
Font-Size="11px" Font-Names="Verdana"  ForeColor="Black"></asp:Label>--%>
    <asp:Label ID="Label5" runat="server" Font-Names="Verdana" Font-Size="11px" ForeColor="Black" tabIndex="179" Text="&nbsp;&nbsp;Habits:"></asp:Label>
</td>

<td align="right" style="text-align: left">
<%--<asp:RadioButtonList id="rbl_Smoker" tabIndex=5 runat="server" Font-Size="10px" 
Font-Names="Verdana" Font-Bold="True" Width="100px" 
 AutoPostBack="True" style="text-align: left" ><asp:ListItem Selected="True" Value="0">Non-Smoker</asp:ListItem>
<asp:ListItem Value="1">Smoker</asp:ListItem>
</asp:RadioButtonList>--%>
    <asp:RadioButtonList ID="rbl_Smoker" runat="server" AutoPostBack="True" Font-Bold="True" Font-Names="Verdana" Font-Size="10px" OnSelectedIndexChanged="rbl_Smoker_SelectedIndexChanged" style="text-align: left" tabIndex="6" Width="100px">
        <asp:ListItem Selected="True" Value="0">Non-Smoker</asp:ListItem>
        <asp:ListItem Value="1">Smoker</asp:ListItem>
    </asp:RadioButtonList>
</td>
</tr>
</table>

</TD></TR><TR><TD style="WIDTH: 100px;" align=left>

<asp:Label id="Label6"  runat="server" Text="Resident :" Font-Size="11px" Font-Names="Verdana" Width="80px" ForeColor="Black"></asp:Label></TD>
<TD style="" align=left colSpan=2>
<table>
<tr>
<td style="text-align: left" class="auto-style2">
<asp:DropDownList id="DropCountry"  runat="server" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" Width="119px"  AutoPostBack="True" Height="20px" TabIndex="7" OnSelectedIndexChanged="DropCountry_SelectedIndexChanged"></asp:DropDownList>
</td>
<td style="text-align: left" class="auto-style2">
<asp:Label id="Label7"  runat="server" Text="Nationality:" Font-Size="11px" Font-Names="Verdana" Width="80px" ForeColor="Black">
</asp:Label>
</td>
<td style="text-align: left" class="auto-style2">
<asp:DropDownList id="DropNationality"  runat="server" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" Width="150px"  AutoPostBack="True" OnSelectedIndexChanged="DropNationality_SelectedIndexChanged" Height="20px" TabIndex="8">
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
                  Font-Names="Verdana" Font-Size="10px"
                  TabIndex="9" Width="150px" Height="20px" OnSelectedIndexChanged="DropBirth_SelectedIndexChanged">
              </asp:DropDownList></td>
      </tr>
      <tr>
          <td align="left" style="width: 100px"><asp:Label ID="lblPhone" runat="server" Font-Names="Verdana" Font-Size="11px" ForeColor="Black"
                  TabIndex="179" Text="Mobile No:" Width="89px"></asp:Label></td>
          <td align="left" colspan="2"> <asp:TextBox ID="txtmobile" runat="server" MaxLength="12"></asp:TextBox>
           
              <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="Server" FilterMode="InvalidChars" InvalidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz_-=+?/&gt;.&lt;|\&quot;:;~`!@#$%^&amp;*()" TargetControlID="txtmobile">
              </ajaxToolkit:FilteredTextBoxExtender></td>
      </tr>
</TABLE>

  </asp:Panel>
   </td>

</tr>

</table>

</TD>

</TR>
<TR><TD style=""><asp:Label id="Label11" tabIndex=151 runat="server" Text="PLAN INFORMATION" Font-Size="11px" Font-Names="Verdana" Font-Bold="True" Width="765px" ForeColor="White" BackColor="#6A6B1F"></asp:Label></TD></TR>
<TR><TD style=""><TABLE>
<TR><TD>
<asp:Label style="TEXT-ALIGN: left" id="lbl_currency" tabIndex=184 runat="server" Text="&nbsp;&nbsp;Currency: " Font-Size="11px" Font-Names="Verdana" Width="105px" ForeColor="Black"></asp:Label></TD><TD style=""><asp:DropDownList id="l_currency" tabIndex=10 runat="server" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" Width="115px"  AutoPostBack="True" OnSelectedIndexChanged="l_currency_SelectedIndexChanged"><asp:ListItem Selected="True">USD</asp:ListItem>
<asp:ListItem>AED</asp:ListItem>
</asp:DropDownList></TD><TD style="">
        <asp:Label ID="lbl_term" runat="server" Font-Names="Verdana" Font-Size="11px" ForeColor="Black" style="TEXT-ALIGN: left" tabIndex="186" Text="Term: " Width="60px"></asp:Label>
    </TD><TD style="">
      
        <asp:TextBox ID="prem_no" runat="server" AutoPostBack="True" Enabled="False" Font-Bold="True" Font-Names="Verdana" Font-Size="11px" ForeColor="#400000" Height="15px" ReadOnly="True" Style="text-align: right" TabIndex="1100" Width="98px" OnTextChanged="prem_no_TextChanged"></asp:TextBox>
        <AjaxToolkit:FilteredTextBoxExtender id="FilteredTextBoxExtender2" runat="Server" TargetControlID="sa" FilterMode="InvalidChars" InvalidChars='ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz_-=+?/>.<|\":;~`!@#$%^&*()'></AjaxToolkit:FilteredTextBoxExtender> </TD><TD style=" TEXT-ALIGN: left">
    <asp:Label ID="lbl_sum_covered" runat="server" Font-Names="Verdana" Font-Size="11px" ForeColor="Black" style="TEXT-ALIGN: left" tabIndex="190" Text="&nbsp;&nbsp;Sum Covered: " Width="100px"></asp:Label>
    </TD><TD style="TEXT-ALIGN: left" colSpan=1>&nbsp;<AjaxToolkit:FilteredTextBoxExtender id="FilteredTextBoxExtender3" runat="Server" TargetControlID="sa" FilterMode="InvalidChars" InvalidChars='ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz_-=+?/>.<|\":;~`!@#$%^&*()'></AjaxToolkit:FilteredTextBoxExtender>&nbsp;<asp:TextBox ID="sa" runat="server" AutoPostBack="True" Font-Bold="True" Font-Names="Verdana" Font-Size="10px" Height="16px" MaxLength="12" OnTextChanged="txt_sum_covered_TextChanged" style="TEXT-ALIGN: right" tabIndex="1600" Width="95px" ReadOnly="True" Enabled="False" ForeColor="#400000"></asp:TextBox>
    </TD></TR>
<TR><TD style="HEIGHT: 21px"><asp:Label style="TEXT-ALIGN: left" id="lbl_freq" runat="server" Text="&nbsp;&nbsp;Frequency: " Font-Size="11px" Font-Names="Verdana" Width="100px" ForeColor="Black"></asp:Label></TD><TD style="WIDTH: 157px; height: 21px;"><asp:DropDownList id="l_frequency" tabIndex=11 runat="server" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" Width="115px"  AutoPostBack="True" OnSelectedIndexChanged="l_frequency_SelectedIndexChanged">
    <asp:ListItem Value="0">Single</asp:ListItem>
</asp:DropDownList> </TD><TD style="WIDTH: 74px; height: 21px;"><asp:Label style="TEXT-ALIGN: left" id="lbl_growth_rate"  runat="server" Text="Growth %: " Font-Size="11px" Font-Names="Verdana" Width="120px" ForeColor="Black"></asp:Label></TD><TD style="WIDTH: 52px; height: 21px;"><asp:DropDownList id="grth" tabIndex=12 runat="server" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" Width="98px"  AutoPostBack="True" OnSelectedIndexChanged="grth_SelectedIndexChanged"><asp:ListItem>1</asp:ListItem>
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
</asp:DropDownList> </TD><TD style="WIDTH: 100px; TEXT-ALIGN: left; ">
        <asp:Label ID="lbl_sum_covered0" runat="server" Font-Names="Verdana" Font-Size="11px" ForeColor="Black" style="TEXT-ALIGN: center; height: 13px;" tabIndex="190" Text="Contribution: " Width="100px"></asp:Label>
    </TD><TD style="WIDTH: 461067px; height: 21px;">
        &nbsp;
        <asp:TextBox ID="txtcontribution" runat="server" AutoPostBack="True" Font-Bold="True" Font-Names="Verdana" Font-Size="10px" ForeColor="#400000" Height="15px" Style="text-align: right" TabIndex="13" Width="95px" OnTextChanged="txtcontribution_TextChanged" onkeypress="return isNumber(event)" MaxLength="12"></asp:TextBox>
    
    </TD></TR>
    <tr>
        <td style="HEIGHT: 21px"><asp:Label ID="lblPayTerm" runat="server" Font-Names="Verdana" Font-Size="11px" ForeColor="Black"
                  TabIndex="179" Text="&nbsp;&nbsp;Payment Term:" Width="122px" Visible="False"></asp:Label></td>
        <td style="WIDTH: 157px; height: 21px;"><asp:DropDownList id="DropTerm" tabIndex=11 runat="server" Font-Size="10px" Font-Names="Verdana" Font-Bold="True" Width="115px"  AutoPostBack="True" Visible="False" OnSelectedIndexChanged="DropTerm_SelectedIndexChanged" >
    <asp:ListItem Value="1">1</asp:ListItem>
</asp:DropDownList></td>
        <td style="WIDTH: 74px; height: 21px;"></td>
        <td style="WIDTH: 52px; height: 21px;">&nbsp;</td>
        <td style="WIDTH: 100px; TEXT-ALIGN: left; ">&nbsp;</td>
        <td style="WIDTH: 461067px; height: 21px;">&nbsp;</td>
    </tr>
</TABLE>
    </TD></TR></TABLE>
</asp:Panel>


</TD></TR>
<tr>
<td style="text-align: right;" align="right"  valign="top">


      <table >
          <tr>
             
              <td valign="top" class="auto-style3">
                  <asp:Button ID="btn_generate" runat="server" CausesValidation="False" EnableTheming="True" Font-Bold="False" Font-Size="12px" Height="25px"  Text="Illustration" Width="85px" OnClick="btn_generate_Click1" Enabled="False" />
              </td>
              <td class="auto-style3" valign="top">
                  <asp:Button ID="btnSurrender" runat="server" CausesValidation="False" EnableTheming="True" Font-Bold="False" Font-Size="12px"  Text="Surrender Details " Visible="False" />
              </td>
              <td class="auto-style3">
                  <asp:Button ID="btnrecall" runat="server" CausesValidation="False" EnableTheming="False" Font-Bold="True" Font-Names="Microsoft Sans Serif" Font-Size="8.25pt" onclick="btn_recall_Click" TabIndex="33" Text="Recall" UseSubmitBehavior="False" Visible="False" Width="110px" />
              </td>
              <td class="auto-style3">
                 </td>
          </tr>
          
</TABLE>



</td>
</tr>
<tr>
<td>
 </td>
</tr>



</TABLE><%--<asp:AccessDataSource id="AccessDataSource1" runat="server" SelectCommand="select V_TITLE_CODE from gnlu_title_master" DataFile="~/App_Data/Penta Illustration MDB.mdb"></asp:AccessDataSource>--%>
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; 
            <asp:Label ID="lblplanid" runat="server" Text="Label" ForeColor="White"></asp:Label>
    
            <rsweb:ReportViewer ID="reportViewer1" runat="server" Height="124px" Visible="False">
            </rsweb:ReportViewer>
    
</contenttemplate>

<Triggers>
    <asp:PostBackTrigger ControlID="btn_generate" />
  </Triggers>


    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content2" runat="server" contentplaceholderid="head">
    <style type="text/css">
        .auto-style1 {
            width: 883px;
            height: 27px;
        }


        .auto-style2 {
            width: 123px;
            height: 22px;
        }


        .auto-style3 {
            width: 10%;
            height: 25px;
        }


    </style>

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
</asp:Content>
