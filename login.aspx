<%@ Page Language="C#" AutoEventWireup="true" CodeFile="login.aspx.cs" Inherits="login" %>
<%@ Register src="MyCaptcha.ascx" tagname="MyCaptcha" tagprefix="uc1" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title  style="font-family: Calibri">SALAMA Web Illustration | Login Page</title>

     <meta http-equiv="X-UA-Compatible" content="IE=7"/>  
     <meta http-equiv="Cache-Control" content="no-cache, no-store, must-revalidate" />
    <meta http-equiv="Pragma" content="no-cache" />
    <meta http-equiv="Expires" content="0" />
	
        <script type="text/javascript">
            function GetSelectedRow(lnk) {
                var row = lnk.parentNode.parentNode;
                var rowIndex = row.rowIndex - 1;
                var customerId = row.cells[0].innerHTML;
                var city = row.cells[1].getElementsByTagName("input")[0].value;
                //Pass this values to new page
                var url = "http:\\www.salama.ae";
                window.open(url, '_blank', 'height=500,width=800,status=yes,toolbar=no,menubar=no,location=no,scrollbars=yes,resizable=no,titlebar=no');
                return false;
            }
    </script>
    <style type="text/css">
        .auto-style2 {
            height: 18px;
        }
    </style>
</head>&nbsp;<body><form id="form1" runat="server" autocomplete="off">
    <div style="vertical-align: top; text-align: center">
   <table style="font-family:Calibri">
  <tr>
  <td  style="width:15%">
  </td>
  <td  style="width:70%">
     
        <table border="0" cellpadding="0"
            cellspacing="0" style="vertical-align: top; 
           text-align: center; border-top-style: none; border-right-style: none; border-left-style: none; border-bottom-style: none;">
            <tr>
  <tr>
                <td colspan="2" text-align: center;">
                    <asp:Image ID="Image2" runat="server"
                        ImageUrl="~/images/top_bar_44.jpg" /></td>
            </tr>
                <td style=" text-align: center; background-color: aliceblue">
                    <table border="0" cellpadding="2" cellspacing="0">
                        <tr>
                            <td colspan="2" style="vertical-align: top;
                                text-align: center; border-bottom-width: thin; border-bottom-color: slategray; border-top-style: none; border-right-style: none; border-left-style: none;">
                                <asp:Image ID="Image3" runat="server"
                                    ImageUrl="~/Images/top.jpg"
                                    /></td>
                        </tr>
                        <tr>
                            <td colspan="2" style="height: 18px; ">
                                <table height="100%" width="100%">
                                    <tr>
                                        <td style="vertical-align: top"
                                          >
                                            <table border="0" cellpadding="3"
                                                cellspacing="0" style="width: 87%;
                                                height: 112px">
                                                <tr>
                                                    <td >
                                                        <strong><span style="font-size: 15px;
                                                            color: #1a686d; font-family: Calibri; text-align: left;">
                                                            <asp:Label ID="Label4" runat="server"
                                                                Font-Bold="True"  Font-Names="Calibri"
                                                                Font-Size="13px" Text="WELCOME TO SALAMA Web Illustration Application"
                                                                ForeColor="Black"></asp:Label> </span></strong></td>
                                                </tr>
                                                <tr>
                                                    <td style="border-color: slategray; border-width: thin; font-size: 12px; vertical-align: top;
                                                         color: #1a686d;
                                                        font-family: Calibri; text-align: justify; height: 140px; ">
                                                        <%--<asp:Label ID="Label3" runat="server"
                                                             Font-Names="Calibri" Font-Size="11px"  
                                                            Text="<br/><b><u>Latest Updates</u></b> <br/><br/>&#13;&#10;&#13;&#10;•&#9;Joint Life options now available on all Whole Life Plans&#13;&#10;<br/><br/>•&#9;Introducing Partial/Regular withdrawal feature <br/><br/>&#13;&#10;•&#9;Child Education option now available in  Savings Plan &#13;&#10;<br/><br/>• Country of Birth is now a mandatory requirement for entering Plan<br/>&nbsp; &nbsp;Holder’s details.&#13;&#10;&#13;&#10;"
                                                            Width="432px"></asp:Label>--%>
                                                          
                                                            </td>
                                                </tr>
                                           
                                            </table>
                                            <br />
                                            <asp:Label ID="Label1" runat="server" Font-Bold="True" Font-Italic="False"
                                                Font-Names="Calibri" Font-Size="13px" ForeColor="Black" Text='New Users: Please use the "New User" link to register.'
                                               Height="16px"></asp:Label></td>                                        <td style="vertical-align: top;">
                                            <asp:Login ID="Login1" runat="server"
                                                BackColor="#FFFBD6" BorderColor="#FFDFAD"
                                                BorderStyle="Solid" BorderWidth="1px"                                             
                                                 Font-Names="Calibri" Font-Size="0.8em"
                                                Height="175px" Width="250" BorderPadding="4" ForeColor="#333333" TextLayout="TextOnTop" OnAuthenticate="Login1_Authenticate" OnLoggedIn="Login1_LoggedIn"  OnLoginError="Login1_LoginError">
                                                <TitleTextStyle BackColor="#990000"
                                                    Font-Bold="True" ForeColor="White" Font-Size="0.9em" />
                                                <LayoutTemplate>
                                                    <table border="0" cellpadding="1"
                                                        cellspacing="0" style="border-collapse: collapse">
                                                        <tr>
                                                            <td style="height: 152px; width: 287px;">
                                                                <table border="0" cellpadding="0"
                                                                    style="width: 246px; height: 161px">
                                                                    <tr>
                                                                    <td align="center" colspan="2"
                                                                            style="font-weight: bold; color: white;
                                                                            background-color: #6b696b">
                                                                            Log In.</td>
                                                                    </tr>
                                                                        </caption>
                                                                    </caption>
                                                                    <caption>
                                                                        <br />
                                                                        <tr>
                                                                            <td align="right" style="width: 74px; text-align: left;">
                                                                                <asp:Label ID="UserNameLabel" runat="server" AssociatedControlID="UserName"  Font-Names="Calibri" Font-Size="9pt">User ID:</asp:Label>
                                                                            </td>
                                                                            <td style="text-align: left">
                                                                                <asp:TextBox ID="UserName" runat="server" Width="170px"></asp:TextBox>
                                                                            </td>
                                                                            <td>
                                                                                <asp:RequiredFieldValidator ID="UserNameRequired" runat="server"  Font-Names="Calibri" ControlToValidate="UserName" ErrorMessage="User Name is required." ToolTip="User Name is required." ValidationGroup="Login1">*</asp:RequiredFieldValidator>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 74px; text-align: left;">
                                                                                <asp:Label ID="PasswordLabel" runat="server" AssociatedControlID="Password"  Font-Names="Calibri" Font-Size="9pt" style="text-align: left">Password:</asp:Label>
                                                                            </td>
                                                                            <td style="text-align: left">
                                                                                <asp:TextBox ID="Password" runat="server" TextMode="Password" Width="170px"></asp:TextBox>
                                                                            </td>
                                                                            <td>
                                                                                <asp:RequiredFieldValidator ID="PasswordRequired" runat="server"  Font-Names="Calibri" ControlToValidate="Password" ErrorMessage="Password is required." ToolTip="Password is required." ValidationGroup="Login1">*</asp:RequiredFieldValidator>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td></td>
                                                                            <td colspan="2">
                                                                                <uc1:MyCaptcha ID="MyCaptcha1" runat="server" />
                                                                            </td>
                                                                        </tr>
                                                                       
                                                                        <tr>
                                                                            <td align="center" colspan="2" style="color: red; height: 16px;  Font-Names:Calibri">
                                                                                <asp:Literal ID="FailureText"  runat="server"  EnableViewState="True"></asp:Literal>
                                                                            </td>
                                                                            <td style="height: 16px"></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="center" colspan="2" style="color: red; font-size: xx-small; font-family: Calibri, Helvetica, sans-serif;" class="auto-style2">
                                                                                <asp:Label ID="lblerror" runat="server" Font-Names="Calibri" Font-Size="X-Small"></asp:Label>
                                                                            </td>
                                                                            <td class="auto-style2"></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" colspan="2" style="height: 66px">
                                                                                <table border="0" width="100%">
                                                                                    <tr>
                                                                                        <td style="width: 136px"><%--<script type="text/javascript" src="https://seal.verisign.com/getseal?host_name=SALAMA.AE&amp;size=S&amp;use_flash=YES&amp;use_transparent=YES&amp;lang=en"></script>

                                                                                        
<a href="http://www.verisign.com/ssl-certificate/" target="_blank"  style="color:#000000; text-decoration:none; font:bold 7px verdana,sans-serif; letter-spacing:.5px; text-align:center; margin:0px; padding:0px;">ABOUT SSL CERTIFICATES</a>--%>
                                                                                            <table border="0" cellpadding="2" cellspacing="0" title="Click to Verify - This site chose Symantec SSL for secure e-commerce and confidential communications." width="135">
                                                                                                <tr>
                                                                                                    <td align="center" valign="top" width="135">
                                                                                                        <script src="https://seal.verisign.com/getseal?host_name=salamalife.ae&amp;size=M&amp;use_flash=YES&amp;use_transparent=YES&amp;lang=en" type="text/javascript">



</script>
                                                                                                        <br />
                                                                                                        <a href="http://www.symantec.com/verisign/ssl-certificates" style="color:#000000; text-decoration:none; font:bold 7px Calibri,sans-serif; letter-spacing:.5px; text-align:center; margin:0px; padding:0px;" target="_blank">ABOUT SSL CERTIFICATES</a></td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </td>
                                                                                        <td style="vertical-align: top; text-align: center">
                                                                                            <asp:Button ID="LoginButton" runat="server" CommandName="Login" OnClick="LoginButton_Click" Text="Log In.." ValidationGroup="Login1"  />
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td style="width: 136px">
                                                                                            <asp:LinkButton ID="LinkButton1" runat="server" Font-Names="Calibri" Font-Size="X-Small" OnClick="LinkButton1_Click">New User</asp:LinkButton>
                                                                                        </td>
                                                                                        <td style="vertical-align: top; text-align: center">
                                                                                            <asp:LinkButton ID="LinkButton2" runat="server" Font-Names="Calibri" Font-Size="X-Small" OnClick="LinkButton2_Click" Width="120px">Forgot Password</asp:LinkButton>
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </td>
                                                                            <td></td>
                                                                        </tr>
                                                                    </caption>
                                                                </table>
                 
                                                
                                                                    </td>
                                                                   

 
                                                        </tr>
                                                    </table>
                                                </LayoutTemplate>
                                                <InstructionTextStyle Font-Italic="True"
                                                    ForeColor="Black" />
                                                <TextBoxStyle Font-Size="0.8em" />
                                                <LoginButtonStyle BackColor="White"
                                                    BorderColor="#CC9966" BorderStyle="Solid"
                                                    BorderWidth="1px"  Font-Names="Calibri"
                                                    Font-Size="0.8em" ForeColor="#990000" />
                                            </asp:Login>
                                                                            &nbsp; &nbsp;&nbsp;</td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2"
                                >
                                <asp:Image ID="Image1" runat="server"
                                    ImageUrl="~/Images/Footer1.gif"
                                   /></td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <span style="font-size: 7pt; color: #1f4b47;
                                    font-family: Calibri">© SALAMA
                                    - Islamic Arab Insurance Company.
                                    Copyright 2021. All Rights Reserved.</span></td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
  </td>
  <td  style="width:15%">
  </td>
  </tr> 
   </table>
 
        
    
    </div>
    </form>
</body>
</html>
