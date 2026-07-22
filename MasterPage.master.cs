using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MasterPage : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["disb_uid"] == "" || Session["UEmail"] == "")
        {
            Session.Abandon();
            Response.Redirect("./login.aspx");
        }  
    }
    protected void LoginStatus1_LoggingOut(object sender, LoginCancelEventArgs e)
    {
        Session.Abandon();
        Response.Redirect("./login.aspx");
    }
}
