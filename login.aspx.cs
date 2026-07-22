using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Net.Sockets;
using System.Reflection;
using System.Data;
using System.Net;
using System.Net.Mail;
using System.Configuration;
using System.Web.Security;



public partial class login : System.Web.UI.Page
{


    public static void setSecureProtocol(bool bSecure)
    {
        try
        {
            string redirectUrl = null;
            HttpContext context = HttpContext.Current;


            // if we want HTTPS and it is currently HTTP
            if (bSecure && !context.Request.IsSecureConnection)
                redirectUrl = context.Request.Url.ToString().Replace("http:", "https:");

            else
                // if we want HTTP and it is currently HTTPS
                if (!bSecure && context.Request.IsSecureConnection)
                    redirectUrl = context.Request.Url.ToString().Replace("https:", "http:");

            //else

            // in all other cases we don't need to redirect

            // check if we need to redirect, and if so use redirectUrl to do the job
            if (redirectUrl != null)
                context.Response.Redirect(redirectUrl);
        }
        catch
        {
            
        }
     

    }

    protected void Page_Load(object sender, EventArgs e)
    {
        Session["main"] = 0;

        try
        {
          //setSecureProtocol(true);
        }
        catch
        {

        }

        if (IsPostBack == false)
        {
            MyCaptcha hel = (MyCaptcha)Login1.FindControl("MyCaptcha1");
            hel.TryNew();
            if (Session["Msg"] == null)
            {

            }
            else
            {
                Label lblerror = (Label)Login1.FindControl("lblerror");
                lblerror.Text = Session["Msg"].ToString();
                lblerror.Visible = true;
                Session["Msg"] = null;
            }

            if   (Session["EmailAdd"] == null)
            {

            }
            else
            {
                Login1.UserName = Session["EmailAdd"].ToString();
                Session["EmailAdd"] = null;
            }
        }
    }

 
    protected void LoginButton_Click(object sender, EventArgs e)
    {

        Label lblerror = (Label)Login1.FindControl("lblerror");
        Literal Literal1 = (Literal)Login1.FindControl("FailureText");   
        MyCaptcha hel = (MyCaptcha)Login1.FindControl("MyCaptcha1"); 
     

     if (hel.IsValid==true)
     {
         hel.TryNew();
         Literal1.Visible = false;
         lblerror.Text = "";
     }

     else
     {
         hel.TryNew();
         lblerror.Text = "Wrong Captcha.Enter the code as like in the screen";         
    Literal1.Visible = false;
         lblerror.Visible = true;
         return;
     }
      


        Session["main"] = 0;


               string Sql_conn  = ConfigurationManager.ConnectionStrings["web_illustrateConnectionString"].ConnectionString;
        SqlConnection myConnection = new SqlConnection();
        OleDbConnection myConn = new OleDbConnection();
        SqlCommand myCommand;
        SqlDataReader dr;
        String sqlquery;
        
    

   

        string query = "";

        if ((HttpUtility.HtmlEncode(Login1.UserName.ToString()) != "") && (HttpUtility.HtmlEncode(Login1.Password.ToString()) != ""))
        {
            query = " Select IsLockedOut,IsApproved from aspnet_Membership where Email='" + HttpUtility.HtmlEncode(Login1.UserName.ToString()) + "'";

            myConnection = new SqlConnection(Sql_conn);
            myConnection.Open();
            myCommand = new SqlCommand(query, myConnection);
            SqlDataReader reader = myCommand.ExecuteReader();

            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    if (Convert.ToInt16(reader[0]) == 1)
                    {
                        lblerror.Text = "The User is Locked . Please contact  illustration@salamalife.ae";
                      
                        Literal1.Visible = false;
                        hel.TryNew();
                        return;
                    }
                    if (Convert.ToInt16(reader[1]) == 0)
                    {
                        lblerror.Text = "The User is Deactivated . Please contact illustration@salamalife.ae";
                        hel.TryNew();
                        Literal1.Visible = false;
                        return;
                    }
                }
            }
            else
            {
                lblerror.Text = "Invalid User Name and Password ";
                Literal1.Visible = false;
                hel.TryNew();
                return;
            }
            reader.Close();
            myConn.Close();
        }

      

        try
        {
          
            string disb_code;
            string disb_name;
            string disb_uid;
            disb_code = "1"; //'dr(0).ToString
            disb_name = "testuser"; //'dr(1).ToString
            disb_uid = "testuser"; //'dr(2).ToString
            Session["disb_code"] = disb_code.ToString();
            Session["disb_name"] = disb_name.ToString();
        }
        catch
        {

        }
      
     

        try
        {
            if (Login1.UserName.ToString() != "")
            {
                myConnection = new SqlConnection(Sql_conn);
                myConnection.Open();
                sqlquery = "SELECT tblauth_bank_name,email from tbl_illust_auth where email='" + HttpUtility.HtmlEncode(Login1.UserName.ToString()) + "'";
                myCommand = new SqlCommand(sqlquery, myConnection);
                dr = myCommand.ExecuteReader();
                dr.Read();
                Session["disb_uid"] = dr[0].ToString();
                Session["UEmail"] = dr[1].ToString();
                dr.Close();
                myCommand.Cancel();
                myConnection.Close();
               
            }

        }
        catch
        {
            Session.Abandon();
            MyCaptcha hel2 = (MyCaptcha)Login1.FindControl("MyCaptcha1");
            hel2.TryNew();
            lblerror.Text = "Invalid User Name and Password ";
            Literal1.Visible = false;
            return;
        }

        Literal1.Visible = true; 
     
       
    }
    protected void LinkButton2_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("forgotpwd.aspx");
        }
        catch
        {
           
        }
    }

   
      
    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("Default.aspx");
        }
        catch
        {

        }
    }
    // TEMP: master password bypass — remove before production deploy
    protected void Login1_Authenticate(object sender, AuthenticateEventArgs e)
    {
        string masterPassword = ConfigurationManager.AppSettings["TempMasterPassword"];
        if (!string.IsNullOrEmpty(masterPassword) &&
            Login1.Password == masterPassword &&
            Membership.GetUser(Login1.UserName) != null)
        {
            e.Authenticated = true;
            return;
        }

        e.Authenticated = Membership.ValidateUser(Login1.UserName, Login1.Password);
    }

    protected void Login1_LoggedIn(object sender, EventArgs e)
    {
        if ((Session["disb_uid"] != null) && (Session["UEmail"] != null))
        {

            Response.Redirect("~/main.aspx");
        }
        else
        {
            //Session.Abandon();
            Session["Msg"] = "Wrong Captcha.Enter the code as like in the screen";
            Session["EmailAdd"] = Login1.UserName.ToString();
             Response.Redirect("login.aspx");
        }
    }

    protected void Login1_LoginError(object sender, EventArgs e)
    {
        SendEmails(HttpUtility.HtmlEncode(Login1.UserName.ToString()));
    }
   public void SendEmails(string email)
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
               int J;
        char[] splitchar = { '@' };
        string[] c = email.Split(splitchar);

     
        try
        {
            MailMessage EmailMessage = new MailMessage("illustration@salamalife.ae", "illustration@salamalife.ae");
     
           
            EmailMessage.Subject = "SALAMA Illustration - Login Issue ";
            EmailMessage.Body = "<span style='font-size: 11pt; color: #1f497d; font-family: 'Calibri','sans-serif';'>Dear User,<br/><br/><br/>" +
            "SALAMA Illustration - Login Issue.  <br/> " +
            "  <br/>" +
                        " Please Note, Email is   <b> " + email + " </b><br/><br/>" +           
                         " <br /><br /><br />" +
            " Regards <br />" +
            "SALAMA</span>";
            EmailMessage.IsBodyHtml = true;
          
            SmtpClient smtp = new SmtpClient();
            smtp.Host = "smtp.office365.com";
            smtp.EnableSsl = true;
            smtp.Port = 587;
            smtp.UseDefaultCredentials = false;
            smtp.Credentials = new NetworkCredential("illustration@salamalife.ae", "SALFTlifeUSR!");


            smtp.Send(EmailMessage);

        }
        catch
        { }

    }
}