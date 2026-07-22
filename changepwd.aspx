<%@ Page Title="" Language="C#" MasterPageFile="~/Master1.master" AutoEventWireup="true" CodeFile="changepwd.aspx.cs" Inherits="Default2" %>
<%@ Import Namespace="System.Web.Security" %>
<%@ Import Namespace="System.Net" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script runat="server">


</script>
    <div align="center">
<table style="font-family:Calibri">
<tr>
<td>

  <h3></h3>


  <table cellpadding="3" border="0">
  <tr>
  <td colspan="3" valign="top">
   <asp:Image ID="Image3" runat="server"
                                    ImageUrl="~/Images/top2.jpg"
                                    />
  
  </td>
  </tr>
  <tr>
  <td colspan="3" align="left"    style="font-weight: bold; color: white;
                                                                            background-color: #6b696b; font-size: 09pt; font-family: Calibri;">
                                                                           Change Password for <%=User.Identity.Name%></td>
  </tr>
    <tr>
    <td>
    <table> 
   <tr>
      <td style="text-align: left; font-weight: bold; font-size: 10pt; font-family: Calibri; width: 93px; height: 30px;">
          <asp:Label ID="Label9" runat="server" Font-Names="Calibri" Font-Size="12px" ForeColor="#1A686D"
              Text="Old Password:" Width="143px"></asp:Label></td>
      <td style="width: 250px; height: 30px"><asp:Textbox id="OldPasswordTextbox" runat="server" TextMode="Password" MaxLength="10" Width="250px" /></td>
      <td style="height: 30px; text-align: left;"><asp:RequiredFieldValidator id="OldPasswordRequiredValidator" runat="server"
                                      ControlToValidate="OldPasswordTextbox" ForeColor="red"
                                      Display="Static" ErrorMessage="Required" /></td>
       </tr>                               
         <tr>
      <td style="text-align: left; font-weight: bold; font-size: 10pt; font-family: Calibri; width: 93px;">
          <asp:Label ID="Label1" runat="server" Font-Names="Calibri" Font-Size="12px" ForeColor="#1A686D"
              Text="New Password:" Width="143px"></asp:Label></td>
      <td style="width: 250px"><asp:Textbox id="PasswordTextbox" runat="server" TextMode="Password" MaxLength="10" Width="250px" /></td>
      <td style="text-align: left"><asp:RequiredFieldValidator id="PasswordRequiredValidator" runat="server"
                                      ControlToValidate="PasswordTextbox" ForeColor="red"
                                      Display="Static" ErrorMessage="Required" /></td>
    </tr>
    <tr>
      <td style="text-align: left; font-weight: bold; font-size: 10pt; font-family: Calibri; width: 93px;">
          <asp:Label ID="Label2" runat="server" Font-Names="Calibri" Font-Size="12px" ForeColor="#1A686D"
              Text="Confirm Password:" Width="143px"></asp:Label></td>
      <td style="width: 250px"><asp:Textbox id="PasswordConfirmTextbox" runat="server" TextMode="Password" MaxLength="10" Width="250px" /></td>
      <td><asp:RequiredFieldValidator id="PasswordConfirmRequiredValidator" runat="server"
                                      ControlToValidate="PasswordConfirmTextbox" ForeColor="red"
                                      Display="Static" ErrorMessage="Required" />
          <asp:CompareValidator id="PasswordConfirmCompareValidator" runat="server"
                                      ControlToValidate="PasswordConfirmTextbox" ForeColor="red"
                                      Display="Static" ControlToCompare="PasswordTextBox"
                                      ErrorMessage="Confirm password must match password." />
      </td>
    </tr>
    <tr>
      <td style="width: 93px"></td>
      <td style="width: 250px"><asp:Button id="ChangePasswordButton" Text="Change Password" 
                       runat="server" OnClick="ChangePasswordButton_Click" /></td>
    </tr>
      <tr>
          <td style="width: 93px">
          </td>
          <td colspan="2" align="left">
          
  <asp:Label id="Msg" ForeColor="#1A686D" runat="server" Font-Names="Calibri" Font-Size="10pt" Height="48px" Width="100%" />
          </td>
      </tr>                                  
    </table>
    </td>
    </tr>

  </table>
  </td>
</tr>
  </table>
</div>

</asp:Content>

