<%@ Page Language="VB" MasterPageFile="~/masteruser.master" AutoEventWireup="false" CodeFile="forgotpwd.aspx.vb" Inherits="forgotpwd" title="SALAMA Web Illustration" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

                                           
                                           
                                           <div align="center">
<table style="font-family:Calibri">
    <tr>
<td style="text-align: left"> 
<a href="login.aspx"  style="font-size:14px; font-family: Calibri|; color: #ff00cc;">
    <strong>Home</strong> </a>
</td>
    </tr>
<tr>
<td>
   <asp:Image ID="Image3" runat="server"
                                    ImageUrl="~/Images/top2.jpg"
                                    />
</td>
</tr>
<tr>
<td >

  <h3></h3>


  <table cellpadding="3" border="0" width="100%" style="font-family: Calibri">
  <tr>
  <td colspan="3" align="left"    style="font-weight: bold; color: white;
                                                                            background-color: #6b696b; font-size: 12pt; font-family: Calibri;">
                                                                           Forgot Password</td>
  </tr>
      <tr>
          <td style="font-weight: bold; font-size: 10pt; font-family: Calibri; text-align: left; height: 66px;"><span style="font-size: 12pt; color: #1a686d; font-family: Calibri;
                  mso-fareast-font-family: Calibri; mso-fareast-theme-font: minor-latin; mso-bidi-font-family: 'Calibri';
                  mso-ansi-language: EN-US; mso-fareast-language: EN-US; mso-bidi-language: AR-SA">
              <asp:Label ID="Label3" runat="server" Font-Names="Calibri" Font-Size="11px" ForeColor="#1A686D"
                  Text="Please enter valid email address which you have registered with Salama for getting your password. Once you log in, you can change this password using the Change Password option. "
                  Width="100%"></asp:Label></span></td>
      </tr>
    <tr>
      <td style="text-align: left; font-weight: bold; font-size: 10pt; font-family: Calibri;"> 
          <br />
          <asp:Label ID="lblEmail" runat="server" Text="Email Address: " ForeColor="#1A686D" Font-Size="9pt"/>  
      <asp:TextBox ID="txtEmail" runat="server" MaxLength="60" Width="291px"/>  
   <%--    <asp:RequiredFieldValidator ID="RV1" runat="server"   
                             ControlToValidate="txtEmail" 
                                      ErrorMessage="Please Enter EmailID"  
                                        SetFocusOnError="True">*    </asp:RequiredFieldValidator> --%>
                                          <asp:Button ID="btnPass" runat="server" Text="Submit"        /> 
                                          
          <br />
          <br />
                                            <asp:Label ID="lblMessage" runat="server" ForeColor="Red" Width="482px" style="text-align: left; font-family: 'Calibri','sans-serif';" Font-Bold="True" Font-Size="9pt" Font-Names="Calibri"/></td>
    </tr>
   
  
  </table>
                                            </td>
</tr>
  </table>
</div>
    <br />
    <br />
    <br />
    <br />
    <br />
</asp:Content>

