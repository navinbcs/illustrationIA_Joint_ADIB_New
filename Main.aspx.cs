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
using System.Configuration;
using System.Net;

public partial class Main : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string Sql_conn = ConfigurationManager.ConnectionStrings["web_illustrateConnectionString"].ConnectionString;

        SqlConnection myConnection = new SqlConnection();
        SqlCommand myCommand;
        SqlDataReader dr;
        String sqlquery;



        try
        {
            //salman
            if ((Session["disb_uid"] == "") || (Session["UEmail"] == "") || (Session["disb_uid"] == null))
            {

                Session.Abandon();
                Response.Redirect("./login.aspx", false);
            }
            else
            {
                if (Session["disb_uid"].ToString().ToUpper() == "ADIB")
                {

                    btn_Application.Visible = true;
                }

                else if (Session["disb_uid"].ToString().ToLower() == "salamaftp")
                {
                    btn_Application.Visible = true;

                }
                else
                {

                    btn_Application.Visible = false;

                }
            }
            

        }

        catch
        {
            Session.Abandon();
            Response.Redirect("./login.aspx", false);
        }

        if ((Session["disb_uid"] == "") || (Session["UEmail"] == ""))
        {

            Session.Abandon();
            Response.Redirect("./login.aspx", false);
        }

        else
        {

         


            if (IsPostBack == false)
            {


                if (Session["disb_uid"] != "")
                {
                    try
                    {
                        myConnection = new SqlConnection(Sql_conn);
                        if (myConnection.State==ConnectionState.Open )
                        {
                            myConnection.Close();
                        }
                                               myConnection.Open();
                        sqlquery = "SELECT bank from Bank_Master where username='" + Session["disb_uid"].ToString().ToLower()+ "'";
                        myCommand = new SqlCommand(sqlquery, myConnection);
                        dr = myCommand.ExecuteReader();
                        dr.Read();                       
                            Session["Distributor"] = dr[0].ToString();
                       
                        dr.Close();
                        myCommand.Cancel();
                        myConnection.Close();
                        if (Session["Distributor"] == "")
                        {
                            Session.Abandon();
                            Response.Redirect("./login.aspx", false);
                        }



                   try
                   {
                         DataSet dst= new DataSet ();
                        sqlquery = "Select Project_Id from Bank_Project_Master where bank='" + Session["disb_uid"].ToString().ToLower() + "'  ";
                                      myCommand = new SqlCommand(sqlquery, myConnection);
                        SqlDataAdapter ad;
                                                ad = new SqlDataAdapter(myCommand);
                                                ad.Fill(dst);
                                              int i=0;

                        if (dst.Tables[0].Rows.Count>1)
                        {
                             for ( i = 0; i<= (dst.Tables[0].Rows.Count- 1);i++)
                             {
                                 if ( Convert.ToInt16((dst.Tables[0].Rows[i][0]))==1)
                                 {
                                                    link1.Visible = true;
                                                        Image1.Visible = true;
                                 }
                                 if (Convert.ToInt16((dst.Tables[0].Rows[i][0])) ==2)
                                 {

                                     Link2.Visible = true;
                                     Image2.Visible = true;
                                 }
                                 if (Convert.ToInt16((dst.Tables[0].Rows[i][0])) == 3)
                                 {
                                   Link3.Visible = true;
                                    Image3.Visible = true;
                                 }

                                 if (Convert.ToInt16((dst.Tables[0].Rows[i][0])) == 4)
                                 {
                                     Link4.Visible = true;
                                     Image4.Visible = true;
                                 }

                                 if (Convert.ToInt16((dst.Tables[0].Rows[i][0])) == 5)
                                 {
                                     Link5.Visible = true;
                                     Image5.Visible = true;
                                 }

                         if (Convert.ToInt16((dst.Tables[0].Rows[i][0])) == 6)
                                 {
                                        //salman 27 jan 2023 start here
                                        if(Session["disb_uid"].ToString().ToLower() == "adib")
                                        {
                                            Link6.Visible = true;
                                            Link7.Visible = false;
                                            Image6.Visible = true;
                                        }
                                        else
                                        {
                                            Link7.Visible = true;
                                            Link6.Visible = false;
                                            Image6.Visible = true;
                                        }
                                        //salman 27 jan 2023 Ends here
                                    }
                                }
                        }


                   }
                        catch{

                        }


                         

                      

                        
               

                    }
                    catch
                    {
                        Session.Abandon();
                        Response.Redirect("./login.aspx", false);

                    }

                    if (Session["Distributor"] == "")
                    {
                        Session.Abandon();
                        Response.Redirect("./login.aspx", false);
                    }

                }
            }

        }


    }
    protected void link1_Click(object sender, EventArgs e)
    {

        try
        {
            if ((Session["disb_uid"] != "") && (Session["UEmail"] != "" ))
            {
                Response.Redirect("~/Savings/default.aspx", false);
            }

        }
        catch
        {

        }
    }
    protected void Image1_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            if ((Session["disb_uid"] != "") && (Session["UEmail"] != ""))
            {
                Response.Redirect("~/Savings/default.aspx", false);
            }

        }
        catch
        {

        }
    }
    protected void Image3_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            if ((Session["disb_uid"] != "") && (Session["UEmail"] != ""))
            {
                Response.Redirect("~/TermPlans/default.aspx", false);
            }

        }
        catch
        {

        }
    }
    protected void Link3_Click(object sender, EventArgs e)
    {
        try
        {
            if ((Session["disb_uid"] != "") && (Session["UEmail"] != ""))
            {
                Response.Redirect("~/TermPlans/default.aspx", false);
            }

        }
        catch
        {

        }
    }
    protected void Link2_Click(object sender, EventArgs e)
    {
        try
        {
            if ((Session["disb_uid"] != "") && (Session["UEmail"] != ""))
            {
                Response.Redirect("~/Hyat/default.aspx", false);
            }

        }
        catch
        {

        }
    }
    protected void Image2_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            if ((Session["disb_uid"] != "") && (Session["UEmail"] != ""))
            {
                Response.Redirect("~/Hyat/default.aspx", false);
            }

        }
        catch
        {

        }
    }
    protected void Link4_Click(object sender, EventArgs e)
    {
        try
        {
            if ((Session["disb_uid"] != "") && (Session["UEmail"] != ""))
            {
                Response.Redirect("~/Idikhar/default.aspx", false);
            }

        }
        catch
        {

        }
    }
    protected void Image4_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            if ((Session["disb_uid"] != "") && (Session["UEmail"] != ""))
            {
                Response.Redirect("~/Idikhar/default.aspx", false);
            }

        }
        catch
        {

        }
    }
    protected void Imag5_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            if ((Session["disb_uid"] != "") && (Session["UEmail"] != ""))
            {
                Response.Redirect("~/IdikharSecure/IdikharSecure.aspx", false);
            }

        }
        catch
        {
        }

    }

  protected void Image6_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            if ((Session["disb_uid"] != "") && (Session["UEmail"] != ""))
            {
                Response.Redirect("~/HyatSecure/HyatSecure.aspx", false);
            }

        }
        catch
        {
        }

    }
    protected void Link5_Click(object sender, EventArgs e)
    {
        try
        {
            if ((Session["disb_uid"] != "") && (Session["UEmail"] != ""))
            {
                Response.Redirect("~/IdikharSecure/IdikharSecure.aspx", false);
            }

        }
        catch
        {
        }
    }

 protected void Link6_Click(object sender, EventArgs e)
    {
        try
        {
            if ((Session["disb_uid"] != "") && (Session["UEmail"] != ""))
            {
                //Response.Redirect("~/HyatSecure/HyatSecure.aspx");
                Response.Redirect("~/HyatSecure/HyatSecure.aspx", false);
                //Response.Redirect("~/HyatSecure/HyatSecurePlus_webillustrate_ADIB.aspx", false);

            }

        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }
    }
    protected void linkApplication_Click(object sender, EventArgs e)
    {
        try
        {
            if ((Session["disb_uid"] != "") && (Session["UEmail"] != ""))
            {
                  Response.Redirect("~/IdikharSecure/IdikharSecure.aspx", false);
            }

        }
        catch
        {
        }
    }
    protected void btn_Application_Click(object sender, EventArgs e)
    {
        try
        {
            if ((Session["disb_uid"] != "") && (Session["UEmail"] != ""))
            {
                Response.Redirect("RequestApplication.aspx", false);
            }

        }
        catch
        {
        }

    }
}