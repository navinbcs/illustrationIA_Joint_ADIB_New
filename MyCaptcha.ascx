<%@ Control Language="C#" AutoEventWireup="true" CodeFile="MyCaptcha.ascx.cs" Inherits="MyCaptcha"  EnableViewState="true"%>
<style type="text/css">

    .auto-style1 {
        width: 9px;
    }

</style>
<table >
    <tr>
        <td style="text-align: center" >
            <asp:Image ID="ImgCaptcha" runat="server" />
        </td>
        <td class="auto-style1"></td>
    </tr>
    <tr>
        <td valign="middle">
            <asp:Label ID="LblMsg" runat="server" Font-Names="Verdana" Font-Size="9pt"  Text="Enter the above code"></asp:Label>
            
        </td>
         <td class="auto-style1"></td>
    </tr>
    <tr>
        <td>
<asp:TextBox ID="TxtCpatcha" runat="server" Text="" ></asp:TextBox>
        </td>
         <td class="auto-style1"></td>
    </tr>
    <tr>
        <td valign="middle">
            <asp:LinkButton ID="btnTryNewWords" runat="server" Font-Names="Verdana" 
               Font-Size="9pt"  onclick="btnTryNewWords_Click"> New captcha
            </asp:LinkButton>
        </td>
         <td class="auto-style1"></td>
    </tr>
</table>
