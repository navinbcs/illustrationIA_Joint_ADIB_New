<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RequestApplication.aspx.cs" Inherits="RequestApplication" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<!DOCTYPE html>




<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <style>
        .required:before {
            content: "* ";
            color: red;
            letter-spacing: 0.1em;
        }


        .content {
            background-color: #e7e7e7;
            max-width: 500px;
            margin: auto;
            padding: 20px 20px 20px 20px;
            border-radius: 5px;
            border: 1px solid #808080;
        }

        .contenttb {
            background-color: #e7e7e7;
            width: 100%;
            margin: auto;
        }

        .space {
            font-family: 'Open Sans', Calibri, Geneva, Calibri, sans-serif;
            margin-top: 10px;
            margin-bottom: 10px;
        }

        .message-blue {
            font-family: 'Open Sans', Calibri, Geneva, Calibri, sans-serif;
            color:darkcyan;
            position: relative;
            /*margin-left: 20px;*/
            margin-bottom: 10px;
            /*padding: 10px;*/
            /*background-color: #A8DDFD;*/
            width: 100%;
            height: 100%;
            text-align: left;
            word-wrap: break-word;
            font: 400 .9em 'Open Sans', sans-serif;
            /*border: 1px solid #97C6E3;*/
            border-radius: 10px;
        }

        .btn {
            font: 500 15px Segoe UI,Calibri;
            color: #fff !important;
            text-transform: uppercase;
            text-decoration: none;
            background: #4e9ca1;
            padding: 13px;
            border-radius: 5px;
            display: inline-block;
            border: none;
            transition: all 0.4s ease 0s;
            letter-spacing: 0.2em;
        }

            .btn:hover {
                background: #434343;
                letter-spacing: 1px;
                -webkit-box-shadow: 0px 5px 40px -10px rgba(0,0,0,0.57);
                -moz-box-shadow: 0px 5px 40px -10px rgba(0,0,0,0.57);
                box-shadow: 5px 40px -10px rgba(0,0,0,0.57);
                transition: all 0.4s ease 0s;
            }

        .textbox {
            font-family: 'Open Sans', Calibri, Geneva, Calibri, sans-serif;
            font-size: 18px;
            width: 100%;
            padding: 12px 20px;
            margin: 8px 0;
            display: inline-block;
            border: 1px solid #ccc;
            border-radius: 4px;
            box-sizing: border-box;
            letter-spacing: 0.1em;
        }
    </style>
    <title>Request Application Form</title>
</head>
<body>
    <form id="form1" runat="server">
        <div class="content" style="font-family:Calibri">
            <div style="text-align: center; font: 500 24px Open Sans, Calibri; letter-spacing: 0.03em;">
                <p style="font-family: Calibri">Please  fill  the  below  details  to  request  for  an  Application  Form</p>
            </div>
            <table class="contenttb">
               
                <tr>
                    <td class="space" style="font-family: Calibri">
                        <asp:Label ID="Label2" runat="server" CssClass="required" Text="Customer Name :"></asp:Label></td>
                    <td class="space">
                        <asp:TextBox ID="txt_CustName" CssClass="textbox" runat="server" MaxLength="95" Width="300px" Font-Names="Calibri"></asp:TextBox>
                        <br />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server"
                            ControlToValidate="txt_CustName" ErrorMessage="Please enter Customer Name" ForeColor="Red" Font-Names="Calibri"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td class="space">
                        <asp:Label ID="Label3" runat="server" CssClass="required" Text="Customer Email :"></asp:Label></td>
                    <td class="space">
                        <asp:TextBox ID="txt_CustEmail" CssClass="textbox" runat="server" MaxLength="95" Width="300px" Font-Names="Calibri"></asp:TextBox>
                        <br />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server"
                            ControlToValidate="txt_CustEmail" ErrorMessage="Please enter Email" ForeColor="Red" Font-Names="Calibri"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ValidationExpression="\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ControlToValidate="txt_CustEmail" ErrorMessage="Invalid Email Format" ForeColor="Red" Font-Names="Calibri" ></asp:RegularExpressionValidator>
                     
                    </td>
                </tr>
                <tr>
                    <td class="space" colspan="2">
                             <asp:Panel ID="Panel3" runat="server"  >
                                 <table>
                                     
                 <tr>
                    <td class="space">
                        <asp:Label ID="Label9" runat="server" CssClass="required" Text="Team Lead Name :"></asp:Label></td>
                    <td class="space">
                        <asp:TextBox ID="txt_TeamLead" CssClass="textbox" runat="server" MaxLength="95" Width="300px" Font-Names="Calibri"></asp:TextBox>
                        <br />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server"
                            ControlToValidate="txt_TeamLead" ErrorMessage="Please enter Team Lead Name" ForeColor="Red" Font-Names="Calibri"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                       <tr>
                    <td class="space">
                        <asp:Label ID="Label8" runat="server" CssClass="required" Text="Team Lead Email :"></asp:Label></td>
                    <td class="space">
                        <asp:TextBox ID="txt_TeamLeadEmail" CssClass="textbox" runat="server" MaxLength="95" Width="300px" Font-Names="Calibri"></asp:TextBox>
                        <br />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server"
                            ControlToValidate="txt_TeamLeadEmail" ErrorMessage="Please enter Email" ForeColor="Red" Font-Names="Calibri"></asp:RequiredFieldValidator>
                        

                        <asp:RegularExpressionValidator ID="regexEmailValid" runat="server" ValidationExpression="\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ControlToValidate="txt_TeamLeadEmail" ErrorMessage="Invalid Email Format" ForeColor="Red" Font-Names="Calibri" ></asp:RegularExpressionValidator>
                    </td>
                </tr>

                                 </table>

                                 </asp:Panel>

                    </td>
                </tr>


                <tr>
                    <td class="space">
                        &nbsp;</td>
                    <td class="space">
                        <asp:CheckBox id="CheckBox1" tabIndex=2 runat="server" Text="JOINT LIFE" Font-Size="11px" Font-Names="Calibri" Font-Bold="True"  AutoPostBack="True" OnCheckedChanged="CheckBox1_CheckedChanged" /> </td>
                </tr>
                <tr>
                    <td class="space" colspan="2">
                       <asp:Panel ID="Panel1" runat="server" BorderColor="Gray" BorderStyle="Double" BorderWidth="1px" Visible="False"  >
<TABLE >
      <tr>
                    <td class="space">
                        <asp:Label ID="Label1" CssClass="required"  runat="server"  Text="Customer Name : "></asp:Label>
                        <asp:Label ID="Label10"  runat="server"  Text="  (Joint Life) "></asp:Label>
                    </td>
                    <td class="space" style="align-items:flex-start">
                        <asp:TextBox ID="txt_CustName2" CssClass="textbox" Width="300px"  runat="server" MaxLength="95" Font-Names="Calibri"></asp:TextBox>
                        
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator44" runat="server"
                            ControlToValidate="txt_CustName2" ErrorMessage="Please enter Customer Name" ForeColor="Red" Font-Names="Calibri"></asp:RequiredFieldValidator>
                    </td>
                </tr>


          <tr>
                    <td class="space">
                        <asp:Label ID="Label5" runat="server" CssClass="required" Text="Customer Email :"></asp:Label>
                        <asp:Label ID="Label11"  runat="server"  Text="  (Joint Life) "></asp:Label>
                    </td>
                    <td class="space">
                        <asp:TextBox ID="txt_CustEmail2" CssClass="textbox" Width="300px" runat="server" MaxLength="95" Font-Names="Calibri"></asp:TextBox>
                        <br />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server"
                            ControlToValidate="txt_CustEmail2" ErrorMessage="Please enter Email" ForeColor="Red" Font-Names="Calibri"></asp:RequiredFieldValidator>
                        <%-- <asp:RegularExpressionValidator ID="regexEmailValid" runat="server" ValidationExpression="\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ControlToValidate="txt_CustEmail" ErrorMessage="Invalid Email Format" ForeColor="Red">
</asp:RegularExpressionValidator>--%>
                    </td>
                </tr>

</TABLE>

  </asp:Panel></td>
                </tr>
                <tr>
                    <td class="space">
                        </td>
                    <td class="space">
                        <asp:CheckBox id="CheckBox2" tabIndex=2 runat="server" Text="Is Plan Holder other than Covered  Member" Font-Size="11px" Font-Names="Calibri" Font-Bold="True"  AutoPostBack="True" OnCheckedChanged="CheckBox2_CheckedChanged" Font-Italic="True" /> </td>
                </tr>
                <tr>
                    <td class="space" colspan="2">
                        <asp:Panel ID="Panel2" runat="server" BorderColor="Gray" BorderStyle="Double" BorderWidth="1px" Visible="False"  >
<TABLE >
      <tr>
                    <td class="space">
                        <asp:Label ID="Label6" runat="server" CssClass="required" Text="Plan Holder Name :" Font-Names="Calibri"></asp:Label></td>
                    <td class="space">
                        <asp:TextBox ID="txtPlanHolder" CssClass="textbox" runat="server" Width="300px" MaxLength="95" Font-Names="Calibri"></asp:TextBox>
                        <br />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server"
                            ControlToValidate="txtPlanHolder" ErrorMessage="Please enter Plan Holder Name " ForeColor="Red"></asp:RequiredFieldValidator>
                    </td>
                </tr>


          <tr>
                    <td class="space">
                        <asp:Label ID="Label7" runat="server" CssClass="required" Text="Plan Holder Email:" Font-Names="Calibri"></asp:Label></td>
                    <td class="space">
                        <asp:TextBox ID="txtPlanHolderEmail" CssClass="textbox" Width="300px" runat="server" MaxLength="95" Font-Names="Calibri"></asp:TextBox>
                        <br />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server"
                            ControlToValidate="txtPlanHolderEmail" ErrorMessage="Please enter  Plan Holder Email" ForeColor="Red" Font-Names="Calibri"></asp:RequiredFieldValidator>
                        <%-- <asp:RegularExpressionValidator ID="regexEmailValid" runat="server" ValidationExpression="\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ControlToValidate="txt_CustEmail" ErrorMessage="Invalid Email Format" ForeColor="Red">
</asp:RegularExpressionValidator>--%>
                    </td>
                </tr>

</TABLE>

  </asp:Panel></td>
                </tr>
                <tr>
                    <td class="space">
                        <asp:Label ID="Label4" runat="server" CssClass="required" Text="Select Plan :"></asp:Label></td>
                    <td class="space">
                        <asp:DropDownList ID="DDL_PlanSelect" CssClass="textbox" runat="server" Font-Names="Calibri"></asp:DropDownList></td>
                </tr>
                <tr>
                    <td style="height: 20px;"></td>
                </tr>
            </table>
            <table class="contenttb">
                <tr>
                    <td style="width: 20%"></td>
                    <td>
                        <asp:Button ID="btn_Submit" runat="server" CssClass="btn" Text="Submit" OnClick="btn_Submit_Click" Font-Names="Calibri" />
                        </td>
                        <td style="width: 20%">
                            <asp:Button ID="btn_Cancel" runat="server" CssClass="btn" Text="Home" causesvalidation="false"  OnClick="btn_Cancel_Click" Font-Names="Calibri" />
                            </td>
                </tr>
            </table>
            <table class="contenttb">
                <tr>
                    <td style="height: 30px;"></td>
                </tr>
                <tr>
                    <td style="width: 20%;"></td>
                    <td class="space">
                        <asp:Label ID="lbl_msg" CssClass="message-blue" runat="server" Font-Names="Calibri"></asp:Label></td>
                </tr>
            </table>

        </div>

    </form>
</body>
</html>

