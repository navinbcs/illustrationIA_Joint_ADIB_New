using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OleDb;
using System.Data;
using System.Configuration;

public partial class RequestApplication : System.Web.UI.Page
{
  
  
    string sqlconn = ConfigurationManager.ConnectionStrings["SqlDBCon"].ConnectionString;
    string sqlconn2 = ConfigurationManager.ConnectionStrings["SqlDBCon"].ConnectionString;

    OleDbConnection myconnection2 = new OleDbConnection();

    protected void Page_Load(object sender, EventArgs e)

    {

         //try
         //   {


        //if ((Session["disb_uid"] == "") || (Session["UEmail"] == ""))
        //{

        //    Session.Abandon();
        //    Response.Redirect("./login.aspx");
        //}
        //    }
        // catch
        // {
        //     Session.Abandon();
        //     Response.Redirect("./login.aspx");
        // }

        try
        {


            if ((Session["disb_uid"].ToString() == "") || (Session["UEmail"].ToString() == ""))
            {

                Session.Abandon();
                Response.Redirect("./login.aspx");
            }
        }
        catch
        {
            Session.Abandon();
            Response.Redirect("./login.aspx");
        }


        if (Session["disb_uid"].ToString().ToUpper()=="ADIB")
        {
            CheckBox1.Checked = false;
            //CheckBox2.Checked = false;
           CheckBox1.Enabled = false;
            //CheckBox2.Enabled = false;
            Panel3.Visible = false;
            txt_TeamLeadEmail.Enabled = false;
            txt_TeamLead.Enabled = false;
        }


        if (Session["disb_uid"].ToString().ToUpper() == "SALAMA")
        {
            CheckBox1.Checked = false;
            //CheckBox2.Checked = false;
            CheckBox1.Enabled = false;
        //   CheckBox2.Enabled = false;
            Panel3.Visible = false;
            txt_TeamLeadEmail.Enabled = false;
            txt_TeamLead.Enabled = false;
        }

        if (Session["disb_uid"].ToString().ToUpper() == "SALAMAFTP")
        {
            CheckBox1.Checked = false;
            //CheckBox2.Checked = false;
            CheckBox1.Enabled = false;
            //   CheckBox2.Enabled = false;
            Panel3.Visible = false;
            txt_TeamLeadEmail.Enabled = false;
            txt_TeamLead.Enabled = false;
        }

        if (IsPostBack == false)
        {
            lbl_msg.Visible = false;
            try
            {

                OleDbConnection myconnection1 = new OleDbConnection();
                myconnection1 = new OleDbConnection(sqlconn);
                myconnection1.Open();
                string prod_sqry;
                OleDbCommand prod_mCmmd = new OleDbCommand();
                OleDbDataReader prod_dr;
                prod_sqry = "";
                prod_sqry = "Select V_PLAN_NAME,N_Bank_PlanId from DocuSign_Bank_Master where Status=1 and V_BANK_CODE = '" + Session["disb_uid"] .ToString()+ "' order by N_Bank_PlanId ";
                prod_mCmmd = new OleDbCommand(prod_sqry, myconnection1);
                prod_dr = prod_mCmmd.ExecuteReader();
                while (prod_dr.Read())
                {
                    DDL_PlanSelect.Items.Add(new ListItem(prod_dr[0].ToString(), prod_dr[1].ToString(), true));
                }
                prod_mCmmd.Cancel();
                myconnection1.Close();
            }
            catch
            {

            }
        }
    }

    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        int joint = 0;
        int planholder = 0;

        

        string Org_bankDmain = "";
        lbl_msg.Text = "";
       
        try
        {
            if( txt_TeamLeadEmail.Text !="")
            {

                 int cnt=0;

               try{

        
                string str = txt_TeamLeadEmail.Text;
                string[] A1 = str.Split('@');
                Org_bankDmain = A1[1];


                OleDbConnection myconnection1 = new OleDbConnection();
                myconnection1 = new OleDbConnection(sqlconn);
                myconnection1.Open();
                string prod_sqry;
                OleDbCommand prod_mCmmd = new OleDbCommand();
                OleDbDataReader prod_dr;
                prod_sqry = "";
                prod_sqry = " Select count(*) from Bank_Master where status=1 and bank_Domain='" + Org_bankDmain + "' and UserName='"+ Session["disb_uid"].ToString().ToLower() +"' ";
                prod_mCmmd = new OleDbCommand(prod_sqry, myconnection1);
                prod_dr = prod_mCmmd.ExecuteReader();
                while (prod_dr.Read())
                {
                    cnt = Convert.ToInt32( prod_dr[0]);
                }
                prod_mCmmd.Cancel();
                myconnection1.Close();

                          }

   catch{

   }

if ( cnt < 1)
{
    txt_TeamLeadEmail.Focus();
    lbl_msg.Text="Please enter valid Team lead email address";
    lbl_msg.Visible = true;
    return;
}



            }

            
           
        }
        catch
        {

        }

       


        


        if (CheckBox1.Checked==true)
        {
            joint = 1;
        }


        if (CheckBox2.Checked == true)
        {
            planholder = 1;
        }


        var timeZone = TimeZoneInfo.FindSystemTimeZoneById("Arabian Standard Time");
        string TimeNow = TimeZoneInfo.ConvertTime(DateTime.Now, timeZone).ToString("HH:mm:ss");
        string Agentname = "";
        try
        {
            string oldTime = "";
            OleDbConnection myconnection1 = new OleDbConnection();
            myconnection1 = new OleDbConnection(sqlconn);
            myconnection1.Open();
            string prod_sqry;
            OleDbCommand prod_mCmmd = new OleDbCommand();
            OleDbDataReader prod_dr;
            prod_sqry = "";
            prod_sqry = "Select T_RequestTime from Docusign_Bank_Request where V_Customer_Email = '" + txt_CustEmail.Text.Trim() + "' and N_Bank_PlanId = '" + DDL_PlanSelect.SelectedValue + "' ";
            prod_mCmmd = new OleDbCommand(prod_sqry, myconnection1);
            prod_dr = prod_mCmmd.ExecuteReader();
            while (prod_dr.Read())
            {
                oldTime = prod_dr[0].ToString();
            }
            prod_mCmmd.Cancel();
            myconnection1.Close();

            if (oldTime != "")
            {
                DateTime t1 = Convert.ToDateTime(TimeNow);
                DateTime t2 = Convert.ToDateTime(oldTime);

              //  if (t1.AddMinutes(5) > t2)
               // {
               //     lbl_msg.Visible = true;
                //    lbl_msg.Text = "Please try after sometime...";
                    //txt_AgentName.Text = " ";
                 //   txt_CustEmail.Text = " ";
                 //   txt_CustName.Text = "";
                 //   return;
              //  }
            }

        }
        catch
        {

        }

        try
        {
            myconnection2 = new OleDbConnection(sqlconn2);
            myconnection2.Open();
            string prod_sqry;
            OleDbCommand prod_mCmmd = new OleDbCommand();
            OleDbDataReader prod_dr;
            prod_sqry = "";
            prod_sqry = "Select uname from tbl_illust_auth where Email = '" + Session["UEmail"].ToString().Trim() + "' ";
            prod_mCmmd = new OleDbCommand(prod_sqry, myconnection2);
            prod_dr = prod_mCmmd.ExecuteReader();
            while (prod_dr.Read())
            {
                Agentname = prod_dr[0].ToString();
            }
            prod_mCmmd.Cancel();
            myconnection2.Close();
        }
        catch
        {

        }

        try
        {
            OleDbConnection myconnection1 = new OleDbConnection();
            myconnection1 = new OleDbConnection(sqlconn);
            myconnection1.Open();
            OleDbCommand cmd = new OleDbCommand();
            string SqlQuery = "";
            SqlQuery = "";
            SqlQuery = "INSERT INTO Docusign_Bank_Request (V_Customer_Name,V_Customer_Email, V_Plan_Name,N_Bank_PlanId,D_RequestDate,N_Email_Sent_Status,T_RequestTime,V_Bank_ID,V_Agent_Email,V_Agent_Name,JointLife,PlanHolder,V_Customer2_Name,V_Customer2_Email,V_PlanHolder_Name,V_PlanHolder_Email,V_TeamLead_Name,V_TeamLead_Email ) VALUES ('" + txt_CustName.Text.Trim().Replace("'", "") + "','" + txt_CustEmail.Text.Trim().Replace("'", "") + "','" + DDL_PlanSelect.SelectedItem.Text + "','" + DDL_PlanSelect.SelectedValue + "','" + DateTime.Now.ToString("dd/MMM/yyyy") + "','0','" + TimeNow + "','" + Session["disb_uid"].ToString() + "','" + Session["UEmail"].ToString().Trim() + "','" + Agentname + "'," + joint + "," + planholder + ",'" + txt_CustName2.Text.Trim().Replace("'", "") + "','" + txt_CustEmail2.Text.Trim().Replace("'", "") + "','" + txtPlanHolder.Text.Trim().Replace("'", "") + "','" + txtPlanHolderEmail.Text.Trim().Replace("'", "") + "','" + txt_TeamLead.Text.Trim().Replace("'", "") + "','" + txt_TeamLeadEmail.Text.Trim().Replace("'", "") + "')";
            cmd = new OleDbCommand(SqlQuery, myconnection1);
            cmd.ExecuteNonQuery();
            myconnection1.Close();
            cmd.Cancel();

        }
        catch
        {

        }

        lbl_msg.Visible = true;
        lbl_msg.Text = "Your Request has been submitted, you will receive the application form in your inbox in the next 5 minutes.";

        //txt_AgentName.Text = " ";
        txt_CustEmail.Text = " ";
        txt_CustName.Text = "";
        txt_CustEmail2.Text = " ";
        txt_CustName2.Text = "";
        txtPlanHolder.Text = " ";
        txt_TeamLead.Text = "";
        txt_TeamLeadEmail.Text = "";
        txtPlanHolderEmail.Text = "";
        CheckBox1.Checked = false;
        CheckBox2.Checked = false;
        Panel1.Visible = false;
        Panel2.Visible = false;

    }

    protected void btn_Cancel_Click(object sender, EventArgs e)
    {
        try
        {
            if ((Session["disb_uid"] != "") && (Session["UEmail"] != ""))
            {
                Response.Redirect("main.aspx");
            }

        }
        catch
        {
        }
    }

    protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
    {
        if (CheckBox1.Checked == true)

        {
            Panel1.Visible = true;
        }
        else
        {
            Panel1.Visible = false;
        }
    }

    protected void CheckBox2_CheckedChanged(object sender, EventArgs e)
    {
        if (CheckBox2.Checked == true)

        {
            Panel2.Visible = true;
        }
        else
        {
            Panel2.Visible = false;
        }
    }
}