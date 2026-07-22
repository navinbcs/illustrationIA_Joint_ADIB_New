<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Main.aspx.cs" Inherits="Main" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server" >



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
            color: darkcyan;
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
<%--      <div style="vertical-align: top; text-align: left" >--%>
          <div style="align-content:center"  >
       <table  style="font-family:Calibri"  >
       <tr style="align-content:center">
       <td  style="align-content:center">
       <table width="70%">

       <tr>
       <td style=" align-content:center">
       
        
       
        <table border="0" cellpadding="0"
            cellspacing="0" style="vertical-align: top;
            width: 50%; height: 50%; text-align: center; border-top-style: none; border-right-style: none; border-left-style: none; border-bottom-style: none;">
            <tr>
                <td style="width: 50%; height: 45%; text-align: center; background-color: aliceblue;">
                    <table border="0" cellpadding="2" cellspacing="0">
                        <tr>
                            <td colspan="2" style="vertical-align: top;
                                text-align: center; border-bottom-width: thin; border-bottom-color: slategray; width: 717px; border-top-style: none; border-right-style: none; border-left-style: none;">
                            
                        
                                    </td>
                        </tr>
                        <tr>
                            <td colspan="2" style=" width: 100%;
                                                        height: 21px; text-align: center">
                                <table height="100%" width="100%">
                                    <tr>
                                        <td colspan="2" style="vertical-align: top">
                                            <table  border="0" cellpadding="3"
                                                cellspacing="0" style="width: 100%;
                                                height: 100%">
                                                <tr>
                                                    <td style="height: 24px" >
                                                        <strong><span  style=" font-family: Calibri;font-size:medium; font-weight: normal; color: #1a686d;">
                                     WELCOME TO SALAMA Web Illustration Application                                                           
                                                            
                                                                </span></strong>
                                                                
                                                                </td>
                                                </tr>
                                                <tr>
                                                    <td style="
                                                        height: 21px; text-align: center">
                                                        <table style="width: 100%">
                                                            <tr>
                                                                <td width="50%" style="font-family: Calibri;font-size:x-small; text-align: left; height: 222px; vertical-align: top; color: #1a686d;">
                                                                    SALAMA is a leading provider of Shari'ah compliant insurance solutions (Takaful)
                                                                    around the world. Right from our incorporation in 1979 in Dubai , UAE as pioneers
                                                                    in the Takaful industry to our present day distinction as the world's largest Takaful
                                                                    and Re-Takaful Company, we have always stayed true to our values and principles.<br />
                                                                    <br />
                                                                    Our vision is to provide Shari'ah compliant Takaful solutions of the highest standard
                                                                    to customers around the world. Therefore our every endeavour over the last 30 years
                                                                    has given us the solid reputation of providing the most competitive and diverse
                                                                    portfolio of Takaful solutions  <br />
                                                                      <br                                                                       <br />

                                                                                                                                          <br />
                                                                      <br />

                                                                   <span style="color:#1a686d; align-content:center"> 
                                                                          <%--<strong> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <asp:LinkButton ID="linkApplication" runat="server"  Visible="False" OnClick="linkApplication_Click">APPLICATION FORM </asp:LinkButton></strong>--%></span>
                                                                    
                            <asp:Button ID="btn_Application" runat="server" CssClass="btn" Text="APPLICATION FORM" OnClick="btn_Application_Click" Font-Names="Calibri"  />
                                                                    
                                                                      <br />
                                                                </td>
                                                                    
                                                                    <td style="font-size: x-small; vertical-align: top; color: #1a686d; font-family: Calibri; height: 222px; text-align: left;">
                                                                   <table style="width: 100%; font-size: x-small;font-family: Verdana">
                                                                        <tr>
                                                                            <td colspan="2" style="height: 34px"><span style="color:#1a686d;"> 
                                                                          <strong> <asp:LinkButton ID="link1" runat="server" OnClick="link1_Click" Visible="False">SINGLE CONTRIBUTION PLANS</asp:LinkButton></strong></span>
                                                                            </td>
                                                                            <td style="height: 34px">
                                                                                <asp:ImageButton ID="Image1"  runat="server" ImageUrl="~/images/login1.jpg"   height="30" width="30" OnClick="Image1_Click" Visible="False"   />
                                                                            </td>
                                                                        </tr>
                                          
                                                                       <tr>
                                                                           <td colspan="2" style="height: 15px">
                                                                               </td>
                                                                           <td style="height: 15px">
                                                                           </td>
                                                                       </tr>
                                                                          <tr>
                                                                              <td colspan="2" style="height: 34px;color:#1a686d;" >
                                                                                  <strong><span style="color:#1a686d;">   <asp:LinkButton ID="Link2" runat="server" OnClick="Link2_Click" Visible="False">WHOLE OF LIFE PLANS </asp:LinkButton>
                                                                              
                                                                                    
                                                                                  </span></strong>
                                                                              </td>
                                                                            <td style="height: 34px"><asp:ImageButton ID="Image2"  runat="server" ImageUrl="~/images/login1.jpg"   height="30" width="30" OnClick="Image2_Click" Visible="False"   />
                                                                            </td>
                                                                        </tr>      
                                                                       <tr>
                                                                           <td colspan="2" style="color: #1a686d; height: 15px">
                                                                           </td>
                                                                           <td style="height: 15px">
                                                                           </td>
                                                                       </tr>
                                                                       <tr>
                                                                           <td colspan="2" style="color: #1a686d; height: 34px"><strong><span style="color:#1a686d;">  <asp:LinkButton ID="Link3" runat="server" OnClick="Link3_Click" Visible="False">TERM PLANS </asp:LinkButton></span></strong>
                                                                           </td>
                                                                           <td style="height: 34px"><asp:ImageButton ID="Image3"  runat="server" ImageUrl="~/images/login1.jpg"   height="30" width="30" OnClick="Image3_Click" Visible="False"   />
                                                                           </td>
                                                                       </tr>
                                                                       <tr>
                                                                           <td colspan="2" style="color: #1a686d; height: 15px">
                                                                           </td>
                                                                           <td style="height: 15px">
                                                                           </td>
                                                                       </tr>
                                                                       <tr>
                                                                           <td colspan="2" style="color: #1a686d; height: 15px">
                                                                           <strong><span style="color:#1a686d;">    
                                                                             <asp:LinkButton ID="Link4" runat="server" OnClick="Link4_Click" Visible="False">SAVINGS PLANS </asp:LinkButton>
                                                                             </span></strong>
                                                                             
                                                                             </td>
                                                                           <td style="height: 34px">
                                                                               <asp:ImageButton ID="Image4"  runat="server" ImageUrl="~/images/login1.jpg"   height="30" width="30" Visible="False" OnClick="Image4_Click"   /></td>
                                                                       </tr>
                                                                          <tr>
                                                                           <td colspan="2" style="color: #1a686d; height: 15px">
                                                                           </td>
                                                                           <td style="height: 15px">
                                                                           </td>
                                                                       </tr>

                                                                               <tr>
                                                                           <td colspan="2" style="color: #1a686d; height: 15px">
                                                                           <strong><span style="color:#1a686d;">    
                                                                             <asp:LinkButton ID="Link5" runat="server" OnClick="Link5_Click" Visible="False">IDIKHAR PLUS-SECURE PLAN </asp:LinkButton>
                                                                             </span></strong>
                                                                             
                                                                             </td>
                                                                           <td style="height: 34px">
                                                                               <asp:ImageButton ID="Image5"  runat="server" ImageUrl="~/images/login1.jpg"   height="30" width="30" Visible="False" OnClick="Imag5_Click"   /></td>
                                                                       </tr>
 <tr>
                                                                           <td colspan="2" style="color: #1a686d; height: 15px">
                                                                           </td>
                                                                           <td style="height: 15px">
                                                                           </td>
                                                                       </tr>



    <tr>
                                                                           <td colspan="2" style="color: #1a686d; height: 15px">
                                                                           <strong><span style="color:#1a686d;">    
                                                                             <asp:LinkButton ID="Link6" runat="server" OnClick="Link6_Click" Visible="False">HYAT & LIFELONG SECURE PLUS PLAN</asp:LinkButton>
                                                                             <asp:LinkButton ID="Link7" runat="server" OnClick="Link6_Click" Visible="False">HYAT & LIFELONG -SECURE PLAN </asp:LinkButton>
                                                                             </span>
                                                                           </strong>
                                                                             
                                                                             </td>
                                                                           <td style="height: 34px">
                                                                               <asp:ImageButton ID="Image6"  runat="server" ImageUrl="~/images/login1.jpg"   height="30" width="30" Visible="False" OnClick="Image6_Click"   /></td>
                                                                       </tr>
                                                                                                                         </table>
                                                                    
                                                                    
                                                                       
                                                                    </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                            </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" style="
                                width: 717px; height: 21px">
                                <img src="images/Footer1.gif"
                                    Width="710" /></td>
                        </tr>
                    </table>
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

