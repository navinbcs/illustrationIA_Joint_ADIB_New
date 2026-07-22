<%@ Page Language="VB" MasterPageFile="masteruser.master"  AutoEventWireup="false" ValidateRequest="false" CodeFile="Default.aspx.vb" Inherits="_Default" title=" SALAMA Illustration Registration" %>
<%@ Register Assembly="AjaxControlToolkit"  Namespace="AjaxControlToolkit"   TagPrefix="AjaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     <asp:ScriptManager id="ScriptManager1"
        runat="server" >
    </asp:ScriptManager>
    
      <asp:UpdatePanel id="UpdatePanel1"
        runat="server">
        <contenttemplate>
    <div style="vertical-align: top; text-align: center">

<table border="0" cellpadding="4" cellspacing="2" style="width: 98%; height: 100%;" >
<tr>
<td style="text-align: left"> 
<a href="login.aspx" style="font-size: 12px"><strong style="font-family: Calibri; color: #ff00cc; font-size: 12px;">Home </strong></a>
</td>
</tr>
        <tr>
      
            <td align="center" style="width: 97%; text-align: left;" valign="top" class="mybody">
                <asp:Image ID="Image3" runat="server"
                                    ImageUrl="~/Images/top2.jpg"
                                    />
                           <asp:Label ID="Label2" runat="server" Font-Bold="True" Font-Italic="False" Font-Names="Calibri"
                    Font-Size="18px" ForeColor="#1A686D" Text="Illustration Registration" Width="432px"></asp:Label>
                <br />
         
                <asp:Image ID="Image1" runat="server" Height="1px" ImageUrl="~/images/vertical.gif"
                    Width="490px" /><br />
                <br /><asp:Label ID="lblactivate" runat="server" Font-Names="Calibri" Font-Size="12px"
                                ForeColor="#1A686D" Text="Thank you for your registration. You will receive  an email with your  Login Details, which you can use to access Salama Illustration.<a href='login.aspx'>https://salamalife.ae/Illustrationlink</a>"
                                Visible="False" Width="640px"></asp:Label><br />
                <asp:Label ID="Label3" runat="server" Font-Names="Calibri" Font-Size="12px" ForeColor="#1A686D"
                    Text="Please enter the following below details for the registration" Width="489px"></asp:Label><br />
                <asp:Label ID="lblrak" runat="server" Font-Names="Calibri" Font-Size="12px" ForeColor="#1A686D"
                    Text="Thank you for your registration.You will receive an SMS to your registered Mobile Number containing a One Time Password, which you can use activate SALAMA Illustration.<a href='login.aspx'>https://salamalife.ae/Illustrationlink</a>. Your Username is"
                    Visible="False" Width="720px"></asp:Label><br />
                <asp:Label ID="lblusername" runat="server" Font-Bold="True" Font-Names="Calibri"
                    Font-Size="12px" ForeColor="Maroon" Width="489px"></asp:Label><br />
                <br />
           
                <table border="0" cellpadding="0" cellspacing="0" style="width: 100%;">
                    <tr>
                        <td colspan="4" style="font-weight: bold; color: white; background-color: #6b696b">
                            <asp:Label ID="Label4" runat="server" Font-Bold="True" Font-Names="Calibri" Font-Size="13px"
                                ForeColor="" Text="General Information"></asp:Label></td>
                    </tr>
                    <tr>
                        <td colspan="4" style="height:3px">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="3" style="background-color: #ffffff; height: 12px;">
                            <asp:Label ID="Label6" runat="server" Font-Names="Calibri" Font-Size="11px" ForeColor="Red"
                                Text="Error Reorted! Kindly contact Famly Takaful IT Department." Visible="False"
                                Width="457px"></asp:Label></td>
                        <td style="width: 72px; height: 12px;">
                        </td>
                    </tr>
    
                    <tr>
                        <td style="width: 2px; height: 18px; background-color: #ffffff">
                            <asp:Label ID="Label9" runat="server" Font-Names="Calibri" Font-Size="12px" Text="Your Full Name:"
                                Width="143px" ForeColor="#1A686D"></asp:Label></td>
                        <td style="width: 1px; height: 18px">
                            <asp:Image ID="Image5" runat="server" ImageUrl="~/images/key.jpg" /></td>
                        <td style="width: 84px; height: 18px">
                            <asp:TextBox ID="txtname" runat="server" Width="250px" MaxLength="50"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtname"
                                ErrorMessage="Required" Font-Names="Calibri" Font-Size="10px"
                                Width="300px"></asp:RequiredFieldValidator><AjaxToolkit:FilteredTextBoxExtender id="FTBfname" runat="server" Enabled="True" TargetControlID="txtname" InvalidChars='1234567890_-=+?/>.<,|\":;~`!@#$%^&*()' FilterMode="InvalidChars"></AjaxToolkit:FilteredTextBoxExtender></td>
                        <td style="width: 72px; height: 18px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 2px; height: 18px; background-color: #ffffff">
                            <asp:Label ID="Label10" runat="server" Font-Names="Calibri" Font-Size="12px" Text="Email:"
                                Width="143px" ForeColor="#1A686D"></asp:Label>
                            <asp:Label ID="Label5" runat="server" Font-Names="Calibri" Font-Size="12px" ForeColor="#1A686D"
                                Style="font-size: xx-small" Text="Enter Your Official Email" Width="143px"></asp:Label></td>
                        <td style="width: 1px; height: 18px">
                            <asp:Image ID="Image6" runat="server" ImageUrl="~/images/key.jpg" /></td>
                        <td style="width: 84px; ">
                            <asp:TextBox ID="txtemail" runat="server" Width="250px" MaxLength="60"></asp:TextBox><br />
                           <table>
                           <tr>
                           <td><asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtemail"
                                ErrorMessage="Required" Font-Names="Calibri" Font-Size="10px" Width="11%"
                      ></asp:RequiredFieldValidator>
                           </td>
                           <td><asp:RegularExpressionValidator ID="regexEmailValid" runat="server" ValidationExpression="\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ControlToValidate="txtemail" ErrorMessage="Invalid Email Format" Width="130px" style="font-size:10pxl" Font-Names="Calibri" Font-Size="10px"></asp:RegularExpressionValidator></td>
                           </tr>
                           </table> 
                            
                                
                                </td>
                        <td style="width: 72px; height: 18px">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 2px; height: 22px; background-color: #ffffff">
                            <asp:Label ID="Label11" runat="server" Font-Names="Calibri" Font-Size="12px" Text="Mobile No:"
                                Width="143px" ForeColor="#1A686D"></asp:Label></td>
                        <td style="width: 1px; height: 22px">
                         </td>
                        <td style="width: 84px; height: 22px">
                            <table style="width: 278px">
                            <tr>
                                <td style="width:8%; height: 21px;">
                                                   <asp:TextBox ID="DropMob" runat="server" AutoPostBack="True"
                                Font-Names="none" ForeColor="Black" MaxLength="3" OnTextChanged="DropMob_TextChanged"
                                Style="text-align: center" ValidationGroup="1" Width="41px"></asp:TextBox></td><td><asp:TextBox
                                    ID="txtMobile" runat="server" ForeColor="Black" MaxLength="7" ValidationGroup="2" Width="115px"></asp:TextBox>  
                                     </td>
                                </tr>
                                </table>
                                    
                                         <AjaxToolkit:FilteredTextBoxExtender ID="Filter2" runat="server" FilterMode="InvalidChars"
                                InvalidChars='abcdefghijklmnopqrstuvwxyz ABCDEFGHIJKLMNOPQRSTUVWXYZ_-=+?/>.<,|\":;~`!@#$%^&*()'
                                TargetControlID="txtmobile">
                            </AjaxToolkit:FilteredTextBoxExtender>
                            <AjaxToolkit:MaskedEditExtender ID="Mask3" runat="server" Mask="999" MaskType="Number"
                                MessageValidatorTip="true" OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError"
                                TargetControlID="DropMob">
                            </AjaxToolkit:MaskedEditExtender>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtbankcode"
                                ErrorMessage="Please Enter Phone No " Font-Names="Calibri" Font-Size="10px"
                                Width="300px"></asp:RequiredFieldValidator>
                               
                    
                                </td>
                        <td style="width: 72px; height: 22px">
                            </td>
                    </tr>
                    <tr>
                        <td style="width: 2px; height: 22px; background-color: #ffffff">
                            <asp:Label ID="Label8" runat="server" Font-Names="Calibri" Font-Size="12px" Text="Distributor / Bank  Code :"
                                Width="176px" ForeColor="#1A686D"></asp:Label></td>
                        <td style="width: 1px; height: 22px;">   <asp:Image ID="Image4" runat="server" ImageUrl="~/images/key.jpg" />
                        </td>
                        <td style="width: 84px; height: 22px;">
                            <asp:TextBox ID="txtbankcode" runat="server" Width="250px" MaxLength="20" AutoCompleteType="Disabled"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtbankcode"
                                ErrorMessage="Required" Font-Names="Calibri"
                                Font-Size="10px" Width="300px"></asp:RequiredFieldValidator></td>
                        <td style="width: 72px; height: 22px;">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 2px; height: 22px; background-color: #ffffff">
                            <asp:Label ID="Label1" runat="server" Font-Names="Calibri" Font-Size="12px" ForeColor="#1A686D"
                                Text="Type the text / Number as like in the screen(captcha)" Width="176px"></asp:Label></td>
                        <td style="width: 1px; height: 22px"><asp:Image ID="Image2" runat="server" ImageUrl="~/images/key.jpg" />
                        </td>
                        <td style="width: 84px; height: 22px">
                        <table>
                        <tr>
                        <td><asp:TextBox ID="txtcode" runat="server" MaxLength="6" Width="108px"></asp:TextBox></td>
                        <td>
                              <asp:image ID="Image7" runat=server ImageUrl="~/test.aspx"  />
                        
                        </td>
                        </tr>
                        </table>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtcode"
                                ErrorMessage="Required" Font-Names="Calibri" Font-Size="10px" Width="300px"></asp:RequiredFieldValidator></td>
                        <td style="width: 72px; height: 22px">
                        </td>
                    </tr>
                    
                 
                    <tr>
                        <td style="width: 2px; height: 22px; background-color: #ffffff">
                        </td>
                        <td style="width: 1px; height: 22px">
                        </td>
                        <td style="width: 84px; height: 22px">
                            <asp:Button ID="Button1" runat="server" BackColor="#FFFBFF" BorderColor="#CCCCCC"
                                BorderStyle="Solid" BorderWidth="1px" Font-Bold="True" Font-Names="Calibri" Font-Size="11px"
                                ForeColor="#284775" Height="22px" Text="Register" /></td>
                        <td style="width: 72px; height: 22px">
                        </td>
                    </tr>
                 
               
                
      
                    
                    <tr>
                        <td colspan="4" style="height: 48px; background-color: #ffffff">
                        </td>
                    </tr>
                </table>
          
            </td>
        </tr>
    </table>
    </div>
     </contenttemplate>
        </asp:UpdatePanel>
</asp:Content>
