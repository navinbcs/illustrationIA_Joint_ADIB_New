using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;
using System.Data;
using System.Configuration;
using System.IO;
using System.Security.Cryptography;
using System.Configuration;

using System.Web.Security;
using System.Text;

public partial class Default2 : System.Web.UI.Page
{
    //Inherits System.Web.UI.Page
    //Dim proxy As com.vectramind.synapse.SynapseWs
    string str_msg="";
    string AutoId;
    string mobNo;
    com.vectramind.synapse.SynapseWs proxy;

    string fromEmail = ConfigurationManager.AppSettings["FROM_EMAIL"];
    private string connectionString = ConfigurationManager.ConnectionStrings["web_illustrateConnectionString"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {      
         if( Session["disb_uid"] == "" || Session["UEmail"] == "" )
         {
            Session.Abandon();
            Response.Redirect("./login.aspx");
         }           
    }
public void SendEmails(string email,string password)
{
    string Email_Subject;
    string Email_Body;
    string[] a = new string[10];
    string[] b = new string[10];
    string sqlconn;    
    SqlConnection web_conn = new SqlConnection();        
    SqlCommand web_cmd;
    string sqry;
    SqlDataReader dr;
    int domain_status;
    string sec_code;


    //sqlconn = ConfigurationManager.ConnectionStrings["web_illustrateConnectionString"].ConnectionString;
    web_conn = new SqlConnection(connectionString);
    int J;
    char[] splitchar = { '@' };
    string[] c = email.Split(splitchar);
        
    for(int i = 0; i <= 1 ; i++)  //a.GetUpperBound(0)
    {
            if( c[1].ToString().ToLower() == "rakbank.ae" )
            {
                break;
            }
        i++;
    }
                        
        if( c[1] == "rakbank.ae" )
        {
            password = "************";
        }
            
        try
        {
            byte[] decodePWDbase64 = Convert.FromBase64String(ConfigurationManager.AppSettings["SMTP_PASS"]);

            string fromEmail = ConfigurationManager.AppSettings["FROM_EMAIL"];
            string bccEmail = ConfigurationManager.AppSettings["EMAIL_BCC"];
            string smtpHost = ConfigurationManager.AppSettings["SMTP_HOST"];
            string smtpUser = ConfigurationManager.AppSettings["SMTP_USER"];
            string smtpPass = Encoding.UTF8.GetString(decodePWDbase64); // ConfigurationManager.AppSettings["SMTP_PASS"]
            int smtpPort = int.Parse(ConfigurationManager.AppSettings["SMTP_PORT"]);
            bool smtpCredentials = bool.Parse(ConfigurationManager.AppSettings["SMTP_Credentials"]);
            bool smtpSSL = bool.Parse(ConfigurationManager.AppSettings["SMTP_SSL"]);
            string mailSendFlag = ConfigurationManager.AppSettings["MAIL_SEND_FLAG"];

            MailMessage EmailMessage = new MailMessage(fromEmail, email);

           // EmailMessage.Bcc.Add("tom.jose@salamalife.ae");
           // EmailMessage.Headers.Add("Disposition-Notification-To", "tom.jose@salamalife.ae");
            EmailMessage.Subject = "SALAMA Illustration - Change Password ";
            EmailMessage.Body = "<span style='font-size: 11pt; color: #1f497d; font-family: 'Calibri','sans-serif';'>Dear User,<br/><br/><br/>" +
            " Your password for the SALAMA Illustration is changed .  <br/> " +
            "  <br/>" +
                        " Please Note,your username is   <b> " + email + " </b><br/><br/>" +
            " Your new password is   <b> " + password + " </b><br/><br/>" +
               "<br />  For any queries, please email " + fromEmail + 
            " <br /><br /><br />" +
            " Regards <br />" +
            "SALAMA</span>";
            
            EmailMessage.IsBodyHtml=true;

            if( a[1] == "rakbank.ae" )
            {
                try
                {
                    web_conn.Open();
                    sqry = "";
                    sqry = "select tblauth_auto_gen_code from tbl_illust_auth where Email='" + email.Trim() + "'";
                    web_cmd = new SqlCommand(sqry, web_conn);
                    dr = web_cmd.ExecuteReader();
                    dr.Read();
                    sec_code = dr[0].ToString();
                    dr.Close();
                    web_cmd.Cancel();
                }
                catch
                { }
            }

            // SMTP client configuration
            SmtpClient smtp = new SmtpClient
            {
                Host = smtpHost,
                EnableSsl = smtpSSL,
                Port = smtpPort,
                UseDefaultCredentials = smtpCredentials, // False
                Credentials = new NetworkCredential(smtpUser, smtpPass)
            };

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            // Send email if the flag is set to "Y"
            if (mailSendFlag.ToUpper() == "Y")
            {
                smtp.Send(EmailMessage);
            }

        }
        catch
        {}

}


    public void sendSMS(string email)
    {
        //Dim a(10), b(10)
        int j;
        char[] splitchar = { '@' };
        string[] c = email.Split(splitchar);

        for (int i = 0; i <= 1; i++)  //a.GetUpperBound(0)
        {
            if ((c[1].ToString().ToLower() == "rakbank.ae") || (c[1].ToString().ToLower() == "mashreq.com"))
            {
                break;
            }
            i++;
        }

        if ((c[1].ToString().ToLower() == "rakbank.ae") || (c[1].ToString().ToLower() == "mashreq.com"))
        {

        }
        else
        {
            return;
        }

        string sqlconn;
        SqlConnection web_conn = new SqlConnection();
        SqlCommand web_cmd;
        string sqry;
        SqlDataReader dr;
        int domain_status;
        string Phone = ""; ;

        //sqlconn = ConfigurationManager.ConnectionStrings["web_illustrateConnectionString"].ConnectionString;
        web_conn = new SqlConnection(connectionString);

        try
        {

            web_conn.Open();
            sqry = "";
            sqry = "select phone from tbl_illust_auth where Email='" + email.Trim() + "'";
            web_cmd = new SqlCommand(sqry, web_conn);
            dr = web_cmd.ExecuteReader();
            dr.Read();
            Phone = dr[0].ToString();
            dr.Close();
            web_cmd.Cancel();
        }
        catch
        { }
        try
        {
            proxy = new com.vectramind.synapse.SynapseWs();

            str_msg = "Your SALAMA Illustration Password is changed.";
            if (Phone.ToString().Length == 10)
            {
                mobNo = "";
                mobNo = "971" + Phone;
            }
            else if (Phone.ToString().Length == 9)
            {
                mobNo = "";
                mobNo = "971" + Phone;
            }
            AutoId = proxy.SubmitMessage("salama1", "1salama3816", str_msg, "0", "SALAMA", mobNo, "1");
        }
        catch
        { }
    }

    protected void ChangePasswordButton_Click(object sender, EventArgs e)
    {
        if (Session["disb_uid"] == "" || Session["UEmail"] == "")
        {
            Session.Abandon();
            Response.Redirect("./login.aspx");
        }
        MembershipUser u = Membership.GetUser(User.Identity.Name);
        try
        {
            if (u.ChangePassword(HttpUtility.HtmlEncode(OldPasswordTextbox.Text), HttpUtility.HtmlEncode(PasswordTextbox.Text)))
            {
                string sqlconn;
                SqlConnection web_conn;
                SqlCommand web_cmd;
                String sqry;
                SqlDataReader dr;

                if ((Session["disb_uid"].ToString().ToUpper() == "RAK"))
                {
                    if (Session["acti"] == "1")
                    {

                        //sqlconn = ConfigurationManager.ConnectionStrings["web_illustrateConnectionString"].ConnectionString;
                        web_conn = new SqlConnection(connectionString);
                        web_conn.Open();
                        web_cmd = new SqlCommand("update tbl_Illust_auth set tblauth_auto_gen_code='0' where Email='" + Session["UEmail"] + "'", web_conn);
                        web_cmd.ExecuteNonQuery();
                        web_cmd.Cancel();
                        web_conn.Close();
                    }
                    else
                    {
                        sendSMS(Session["UEmail"].ToString());
                    }

                    Response.Redirect("./Main.aspx");

                }

                else
                {
                    Msg.Text = "Password changed.Please check your Email.Password is sent to " + User.Identity.Name;
                    SendEmails(User.Identity.Name, HttpUtility.HtmlEncode(PasswordTextbox.Text));
                    ChangePasswordButton.Visible = false;
                }
            }
            else
            {
                Msg.Text = "Password change failed. Please re-enter your values and try again.";
            }
        }
        catch (Exception ex)

        {
            Msg.Text = Server.HtmlEncode(ex.ToString()) + ". Please re-enter your values and try again.";
        }

    } 
}

