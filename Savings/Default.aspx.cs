using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using WebIllustration.App_Code;
using System.Data.OleDb;
using System.IO;
using Microsoft.Reporting.WebForms;
using System.Diagnostics;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using iTextSharp;
using iTextSharp.text.pdf;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Threading;
using System.Collections;
using System.Configuration;
using System.Security.Cryptography;


public partial class Savings_Default : System.Web.UI.Page
{
    public int Nationality_Discount;
    public int age = 0, age2 = 0;
    public DataSet dstMed = new DataSet();
    int v_smoker, v_smoker1;
    int v_gender, v_gender1;
    string v_curr;
    int OB = 0;
    int v_freq;
    int woc_e = 0;
    int ci = 0;
    int ptd = 0;
    int fib = 0;
    int adb = 0;
    int atptd = 0;
    int fib_term = 0;
    double v_sa;
    string plan_code;
    int v_age;
    int curr_age;
    Double v_ptd_sa;
    Double v_ci_sa;
    Double v_adb_sa;
    Double v_ad_sa;
    Double v_fib_cont;
    double v_fib_sa;
    DataSet dst = new DataSet();
    DataSet dst2 = new DataSet();
  
    string bconn = ConfigurationManager.ConnectionStrings["SqlDBCon"].ConnectionString;
    string sqlconn = ConfigurationManager.ConnectionStrings["SqlDBCon"].ConnectionString;

    OleDbConnection mycon = new OleDbConnection();

    int year, month, day;

    //Comment by salman 27 June 2024
    //private string Encrypt(string clearText)
    //{
    //    try
    //    {
    //        string EncryptionKey = "MAKV2SPBNI99212";
    //        byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
    //        using (Aes encryptor = Aes.Create())
    //        {
    //            Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
    //            encryptor.Key = pdb.GetBytes(32);
    //            encryptor.IV = pdb.GetBytes(16);
    //            using (MemoryStream ms = new MemoryStream())
    //            {
    //                using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
    //                {
    //                    cs.Write(clearBytes, 0, clearBytes.Length);
    //                    cs.Close();
    //                }
    //                clearText = Convert.ToBase64String(ms.ToArray());
    //            }
    //        }
    //        return clearText;
    //    }
    //    catch
    //    {
    //        return null;
    //    }

    //}

    public void Opennewwindow(System.Web.UI.WebControls.WebControl Opener, String PagePath)
    {
        string Clientscript;
        Clientscript = "window.open('" + PagePath + "')";
        Opener.Attributes.Add("Onclick", Clientscript);
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["disb_uid"] != null)
        {

        }
        else
        {
            Session.Abandon();
            Response.Redirect(@"..\login.aspx");
        }
        if (Session["UEmail"] != null)
        {

        }
        else
        {
            Session.Abandon();
            Response.Redirect(@"..\login.aspx");
        }



        mycon = new OleDbConnection(sqlconn);
        OleDbCommand cmd = new OleDbCommand();
        string SqlQuery = "";
        OleDbDataReader prod_dr;
   


        DBfuction db_func = new DBfuction();
                if(ddl_plan_type.SelectedIndex ==0)
                {
                    btn_generate.Enabled = false;
                    btnSurrender.Enabled = false;
                }


           
                if (!this.IsPostBack)
                {


                    try
                    {
                        mycon.Open();
                        SqlQuery = "Select max(ill_id) from  hyat ";
                        cmd = new OleDbCommand(SqlQuery, mycon);
                        prod_dr = cmd.ExecuteReader();
                        while (prod_dr.Read())
                        {
                            lblplanid.Text = (Convert.ToInt64(prod_dr[0]) + 1).ToString();
                        }
                        prod_dr.Close();
                        mycon.Close();
                        cmd.Cancel();
                    }
                    catch
                    {

                    }

                    try
                    {
                        mycon.Open();
                        SqlQuery = "";
                        SqlQuery = "insert into hyat(ill_id,Ins_Date) values(" + (lblplanid.Text) + ",'" + DateTime.Today.ToString("MM/dd/yyyy") + "')";
                        cmd = new OleDbCommand(SqlQuery, mycon);
                        cmd.ExecuteNonQuery();
                        mycon.Close();
                        cmd.Cancel();
                    }
                    catch (Exception ex)
                    {
                        Label1.Text = ex.ToString();

                    }

                    DateTime tnow = DateTime.Now;
                    ArrayList AlYear = new ArrayList();
                    Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
                    int i;
                    // Dynamic year list for allowed age band 18–70 (covers birthday edge years)
                    int cyear = Convert.ToInt16(DateTime.Now.Year - 71);
                    int Eyear = Convert.ToInt16(DateTime.Now.Year - 18);
                    for (i = cyear; i <= Eyear; i++)
                        AlYear.Add(i);
                    ArrayList AlMonth = new ArrayList();
                    string monthName = "";
                    for (i = 1; i <= 12; i++)
                    {
                        monthName = new DateTime(2010, i, 1).ToString("MMM", CultureInfo.InvariantCulture);
                        AlMonth.Add(monthName);
                    }
                    try
                    {


                        DropYear.DataSource = AlYear;
                        DropYear.DataBind();
                        DropYear.SelectedValue = "1980";
                        DropMonth.DataSource = AlMonth;
                        DropMonth.DataBind();
                        DropMonth.SelectedValue = "Jan";
                        year = Int32.Parse(DropYear.SelectedValue);
                        month = DateTime.ParseExact(DropMonth.SelectedValue, "MMM", CultureInfo.InvariantCulture).Month;
                        BindDays(year, month);
                        DropDay.SelectedValue = "1";
                        day = Int32.Parse(DropDay.SelectedValue);
                        Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
                        string Bdate = month + "/" + day + "/" + year;
                        ag_cust.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate, CultureInfo.InvariantCulture)));
                    }
                    catch
                    {
                        BindDays(year, month);
                        DropDay.SelectedValue = "1";
                        day = Int32.Parse(DropDay.SelectedValue);
                        string Bdate = month + "/" + day + "/" + year;
                        ag_cust.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate, CultureInfo.InvariantCulture)));
                    }

                }


       


         if(IsPostBack == false)
         {



            
            try
            {


                if (Session["disb_uid"] == "" || Session["UEmail"] == "")
                {
                    Session.Abandon();
                    Response.Redirect(@"..\login.aspx");
                }

                lblerror.Text = "";

                try
                {
                    string str_url;
                    int mid_id = Convert.ToInt32(lblplanid.Text);

                    // New 27 june 2024 Salman
                    str_url = "Savings_Surrender.aspx?Pid=" + AesCryptoService.EncryptStringToBytes_Aes(mid_id.ToString());
                    //str_url = "Savings_Surrender.aspx?Pid=" + Encrypt(mid_id.ToString());
                    Opennewwindow(btnSurrender, str_url);
                    // New 27 june 2024 Salman
                    str_url = "Savings_webillustrate.aspx?Pid=" + AesCryptoService.EncryptStringToBytes_Aes(mid_id.ToString());
                    //str_url = "Savings_webillustrate.aspx?Pid=" + Encrypt(mid_id.ToString());

                    Opennewwindow(btn_generate, str_url);


                }
                catch
                {

                }



                if (ag_cust.Text != "")
                {         
                
                    age = Convert.ToInt32(ag_cust.Text);
                    prem_no.Text = Convert.ToString(85 - age);
                }
                
                string uname;
                uname = Convert.ToString(Session["disb_uid"]);
             
              

                string physicalPath = HttpContext.Current.Request.MapPath(@"~\App_Data\illustTerm1.mdb");


                string bconn = ConfigurationManager.ConnectionStrings["SqlDBCon"].ConnectionString;

                OleDbConnection myconnection = new OleDbConnection();
                myconnection = new OleDbConnection(bconn);
                string prod_sqry; 
                OleDbCommand prod_mCmmd = new OleDbCommand();
         
                ListItem item = new ListItem();
                int a = 0;

                try
                {
                    myconnection.Open();
                    prod_sqry = "";
                    prod_sqry = " Select b.tblproduct_code,tblproduct_desc from tbl_usr_prod a, tbl_product b where b.tblproduct_id = a.tblprod_id and a.tblusr_usrid='" + Session["disb_uid"].ToString() + "' order by a.tblprod_id";
                    prod_mCmmd = new OleDbCommand(prod_sqry, myconnection);
                    prod_dr = prod_mCmmd.ExecuteReader();

                    while (prod_dr.Read())
                    {
                        ddl_plan_type.Items.Add(new ListItem(prod_dr[1].ToString(), prod_dr[0].ToString(), true));
                    }

                    prod_mCmmd.Cancel();
                    myconnection.Close();
                  
                }
                catch(Exception ex)
                {
                    lblerror.Text = "Error Reported! ";
                  
                }







            }
            catch(Exception ex)
            {
                lblerror.Text = "Error Reported! ";
            }

            try
            {
                ddl_plan_type.SelectedIndex = 0;
            }
            catch
            {
                lblerror.Text = "Error Reported! ";
            }

            ddl_plan_type.Focus();
         
            OB = 0;

                try
                {
                    string physicalPath3 = HttpContext.Current.Request.MapPath(@"~\App_Data\dbterm.mdb");
                    string cconn = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + physicalPath3 + " ";
                    OleDbConnection myconnection1 = new OleDbConnection();
                    myconnection1 = new OleDbConnection(cconn);
                    string prod_sqry;
                    OleDbCommand prod_mCmmd = new OleDbCommand();
                   // OleDbDataReader prod_dr;
                    ListItem item;
                    int a = 0;

                    myconnection1.Open();
                    prod_sqry = "";
                    prod_sqry = "Select reg_code,reg_nm from regional  where reg_id=0 ";
                    prod_mCmmd = new OleDbCommand(prod_sqry, myconnection1);
                    prod_dr = prod_mCmmd.ExecuteReader();
                
                   
                    while( prod_dr.Read())
                    {
                        DropCountry.Items.Add(new ListItem(prod_dr[1].ToString(), prod_dr[0].ToString(), true));
                    
                    }
                       
                    prod_mCmmd.Cancel();
                    myconnection1.Close();
                   
                
                   
                   

                    myconnection1.Open();
                    prod_sqry = "";
                    prod_sqry = "Select nationality_nm,nationality_nm from Nationality order by Nat_id ";
                    prod_mCmmd = new OleDbCommand(prod_sqry, myconnection1);
                    prod_dr = prod_mCmmd.ExecuteReader();
                    while(prod_dr.Read())
                    {
                        DropNationality.Items.Add(new ListItem(prod_dr[1].ToString(),prod_dr[0].ToString(), true));                        
                        DropBirth.Items.Add(new ListItem(prod_dr[1].ToString(), prod_dr[0].ToString(), true));
                      
                    }                      
                    prod_mCmmd.Cancel();
                    myconnection1.Close();
                    
                }
                catch(Exception ex)
                {
                    lblerror.Text = "Error Reported! ";
                       
                }
             if ( IsPostBack == false)
             {
                 if (ddl_plan_type.Items.Count == 0 || ddl_plan_type.SelectedItem == null)
                 {
                     lblerror.Text = "No savings plans available for this user. Please contact illustration@salamalife.ae";
                     return;
                 }

                 if (ddl_plan_type.SelectedItem.Text.Trim() == "MUT - Al Islami Muthmir The Unique Investment Plan")
                 {
                     plan_code = "MUT";

                     if (l_currency.Text == "AED")
                     {

                         txtcontribution.Text = "100000";

                     }
                     else
                     {
                         txtcontribution.Text = "30000";
                     }

                 }
                 else if (ddl_plan_type.SelectedItem.Text.Trim() == "UP - Momayaz The Unique Investment Plan")
                 {
                     plan_code = "UP";

                     if (l_currency.Text == "AED")
                     {


                         txtcontribution.Text = "100000";
                     }
                     else
                     {

                         txtcontribution.Text = "27242";

                     }

                 }
                 else if (ddl_plan_type.SelectedItem.Text.Trim() == "UPH - Momayaz The Unique Investment Plan")
                 {
                     plan_code = "UPHS";
                     if (l_currency.Text == "AED")
                     {

                         txtcontribution.Text = "100000";
                     }
                     else
                     {

                         txtcontribution.Text = "27242";

                     }
                 }
                 else if (ddl_plan_type.SelectedItem.Text.Trim() == "Wealth Plus - The Unique Investment Plan")
                 {
                     plan_code = "WPT";
                 
                     if (l_currency.Text == "AED")
                     {
                         if (Convert.ToDouble(txtcontribution.Text) < 100000)
                         {
                             txtcontribution.Text = "100000";
                         }
                         if (Convert.ToDouble(txtcontribution.Text) > 15000000)
                         {
                             txtcontribution.Text = "15000000";
                         }
                     }
                     else
                     {
                         if (Convert.ToDouble(txtcontribution.Text) < 30000)
                         {
                             txtcontribution.Text = "30000";
                         }

                         if (Convert.ToDouble(txtcontribution.Text) > 4082000)
                         {
                             txtcontribution.Text = "4082000";
                         }
                     }
                 }


            
             }
                
     
       
        }   
    }



    public void common()
    {
        try
        {
            int gender = 0;
            int term = 0;
            double grw = 0;
            int age = 0;
            int sa_val = 0;
            int frequency = 0;
            int smoker = 0;
            int ptd = 0; int v_ptd_sa = 0;
            int Hcb = 0;
            int v_hcb_sa = 0; int v_fib_cont = 0;
            string name = "";
            string plancode = "";
            string currency = "";
            string nationality = "";
            int v_fib_trm = 0;
            int fib = 0;
            int ad = 0;
            int v_ad_sa = 0; int adb = 0;
            int v_adb_sa = 0;
            int ci = 0;
            int v_ci_sa = 0;
            int woc_e = 0;
            double Growth = 0;
            DateTime sdate = DateTime.Today;

            try
            {
                if (Convert.ToInt16(rbl_gender.SelectedValue) == 0)
                {
                    gender = 0;
                }
                else if (Convert.ToInt16(rbl_gender.SelectedValue) == 1)
                {
                    gender = 1;
                }

                smoker = Convert.ToInt16(rbl_Smoker.SelectedValue);


                Session["term"] = Convert.ToInt16(prem_no.Text);
                Session["Grw"] = grth.Text;
                grw = Convert.ToDouble(grth.Text);
                name = txt_name.Text.Trim();

                try
                {
                    day = Int32.Parse(DropDay.SelectedValue);
                    year = Int32.Parse(DropYear.SelectedValue);
                    month = DateTime.ParseExact(DropMonth.SelectedValue, "MMM", CultureInfo.InvariantCulture).Month;
                    string Bdate = month + "/" + day + "/" + year;
                    sdate = Convert.ToDateTime(Bdate, CultureInfo.InvariantCulture);
                }
                catch
                {

                }



                age = Convert.ToInt32(ag_cust.Text);
                sa_val = Convert.ToInt32(sa.Text.Replace(",", string.Empty));
            }

            catch (Exception ex)
            {

            }

            try
            {
                frequency = Convert.ToInt32(l_frequency.SelectedValue);
            }
            catch (Exception ex)
            {

            }

            try
            {
                currency = l_currency.SelectedValue;
            }
            catch (Exception ex)
            {

            }

            try
            {
                nationality = DropNationality.Text;
            }
            catch (Exception ex)
            {

            }

            DBfuction db_func = new DBfuction();

            try
            {

                if (ddl_plan_type.SelectedItem.Text.Trim() == "UP - Momayaz The Unique Investment Plan")
                {
                    plan_code = "UP";
                    plancode = "UP";
                    Session["plan_code"] = "UP";
                    //if ((Convert.ToInt32(ag_cust.Text)) > 59)
                    //{

                    //    pcode = "UP+";
                    //}
                  //  Plan_name = "Momayaz The Unique Investment Plan";

                }

                else if (ddl_plan_type.SelectedItem.Text.Trim() == "Wealth Plus - The Unique Investment Plan")
                {
                    plan_code = "WPT";
                    plancode = "WPT";
                    Session["plan_code"] = "WPT";
                 //   Plan_name = "Wealth Plus - The Unique Investment Plan";
                    //if ((Convert.ToInt32(ag_cust.Text)) > 59)
                    //{
                    //    pcode = "WPT+";
                    //}
                }
            }
            catch (Exception ex)
            {
                lblerror.Text = "Error Reported! ";
                //lblerror.Text = ex.ToString();
            }
         

       

         

       

          

           

         

         



            try
            {
                if (Convert.ToString(DropCountry.SelectedItem).ToUpper() == "UAE")
                {
                    Session["bln_Non_Resident"] = "0";
                }
                else
                {

                    Session["bln_Non_Resident"] = "1";
                }
            }
            catch
            {

            }

            try
            {

                OleDbConnection myconnection_4;
                myconnection_4 = new OleDbConnection(sqlconn);
                OleDbCommand prod_mCmmd_4;
                String prod_sqry_4;

                try
                {
                    if (myconnection_4.State == ConnectionState.Open)
                    {
                        myconnection_4.Close();
                    }
                }
                catch (Exception ex)
                {

                }



                string SqlQuery = "";

                string Illust_Id = "";
                try
                {



                    string ID = Convert.ToString(DateTime.Now.Year + "" + DateTime.Now.Month + DateTime.Now.Day + "" + DateTime.Now.Hour + "" + DateTime.Now.Minute + "" + DateTime.Now.Second);

                    Illust_Id = Session["disb_uid"].ToString().ToLower() + "- " + "Web " + "- " + db_func.Illust_Version + "." + ID.ToString();

                
                    if (Illust_Id == "")
                    {
                        Illust_Id = "Web " + "- " + db_func.Illust_Version + "." + ID.ToString();

                    }


                }
                catch
                {

                }

               

          

                try
                {

                    mycon = new OleDbConnection(sqlconn);

                    mycon.Open();
                    SqlQuery = "update hyat set disb_uid='" + Session["disb_uid"] + "',BirthCountry='" + DropBirth.Text + "',Nationality='" + DropNationality.Text + "',Holder_Name='" + name + "',bdate='" + sdate.ToString("MM/dd/yyyy") + "'," +
                                    " age=" + age + ",Gender=" + gender + ",plan_code='" + plan_code + "',Frequency=0,Grw=" + Convert.ToDouble( grth.Text) + ",term=" + prem_no.Text + "," +
                                    " smoker=" + smoker + ",sa=" + Convert.ToDouble(sa.Text.Replace(",", string.Empty)) + ",Growth=" + Convert.ToDouble(grth.Text) + ",V_Currency='" + l_currency.Text + "'  ,username='" + Session["UEmail"] + "',MobileNo='" + txtmobile.Text.ToString().Replace("'", "") + "' ,Cterm=" + prem_no.Text + " , contri=" + Convert.ToDouble(txtcontribution.Text.Replace(",", string.Empty)) + " , IdNo='" + Illust_Id + "'  where ill_id=" + Convert.ToInt32(lblplanid.Text) + "";


                    prod_mCmmd_4 = new OleDbCommand(SqlQuery, mycon);
                    prod_mCmmd_4.ExecuteNonQuery();
                    mycon.Close();
                    prod_mCmmd_4.Cancel();
                }
                catch
                {

                }

                //try
                //{
                //    myconnection_4.Open();
                //    prod_sqry_4 = "";

                //    prod_sqry_4 = "update hyat set disb_uid='" + Session["disb_uid"] + "',BirthCountry='" + DropBirth.Text + "', lockdata= 1 , Nationality='" + DropNationality.Text + "',Holder_Name='" + txt_name.Text.Trim().Replace("'", "") + "',bdate='" + sdate.ToString("MM/dd/yyyy") + "'," + " age=" + age + ",Gender=" + gender + ",plan_code='" + plancode + "',Frequency=" + frequency + ",Grw=" + grw + ",term=" + Session["term"] + ", plan_id=" + ddl_plan_type.SelectedValue + "," + " smoker=" + smoker + ",sa=" + sa_val + ",Growth=" + Growth + ",V_Currency='" + currency + "',  contri=" + Convert.ToDouble(txtcontribution.Text) + ",myMaxPrem=0,myMinPrem=0,username='" + Session["UEmail"].ToString() + "',MobileNo='" + txtmobile.Text.ToString().Replace("'", "") + "',Cterm=" + Convert.ToInt16(prem_no.Text) + "  where ill_id=" + Convert.ToInt32(lblplanid.Text) + "";

                //    prod_mCmmd_4 = new OleDbCommand(prod_sqry_4, myconnection_4);
                //    prod_mCmmd_4.ExecuteNonQuery();
                //    myconnection_4.Close();
                //    prod_mCmmd_4.Cancel();
                //}
                //catch (Exception ex)
                //{

                //}

                btn_generate.Enabled = true;
                btnSurrender.Enabled = true;



                if (Convert.ToInt16(ag_cust.Text) < 18 || Convert.ToInt16(ag_cust.Text) > 74)
                {
                    btn_generate.Enabled = false;
                    btnSurrender.Enabled = false;
                }
                if (txt_name.Text == "")
                {
                    btn_generate.Enabled = false;
                    btnSurrender.Enabled = false;
                }
                if (string.IsNullOrEmpty(ag_cust.Text) && txt_name.Text != "")
                {
                    btn_generate.Enabled = false;
                    btnSurrender.Enabled = false;
                }
                if (age <= 0)
                {
                    btnrecall.Enabled = false;
                    btn_generate.Enabled = false;
                    btnSurrender.Enabled = false;
                }
                else
                {
                    btnrecall.Enabled = false;

                }

            }
            catch (Exception ex)
            {
                btn_generate.Enabled = false;
                btnSurrender.Enabled = false;
            }

        }
        catch (Exception ex)
        {
            btn_generate.Enabled = false;
            btnSurrender.Enabled = false;
        }
    }




    public void btn_generate_Click(object sender, EventArgs e)
    {
    }


  //  public void btn_generate_Click(object sender, EventArgs e)
  //  {
  //      lblerror.Text = "" ;
  //      btnSurrender.Visible = true;

  //      if ((txt_name.Text).Trim() == "")
  //      {
       
  //          lblerror.Text = "Please enter your name";
  //          txt_name.Focus();
  //                     return;
  //      }
  //      if (ddl_plan_type.SelectedIndex == -1)
  //      {
  //          lblerror.Text = "Please select a Plan";
  //               ddl_plan_type.Focus();
  //          return;
  //      }
  //      if (Convert.ToInt16(ag_cust.Text) < 18)
  //      {
  //          lblerror.Text = "Please select valid age";
  //                      DropDay.Focus();
  //          return;
  //      }


  //      if (!string.IsNullOrEmpty(txtcontribution.Text))
  //      {
  //          if (ddl_plan_type.SelectedItem.Text.Trim() == "MUT - Al Islami Muthmir The Unique Investment Plan")
  //          {
  //              plan_code = "MUT";

  //              if (l_currency.Text == "AED")
  //              {
  //                  if (Convert.ToDouble(txtcontribution.Text) < 50000)
  //                  {
  //                      txtcontribution.Text = "100000";
  //                  }

  //              }
  //              else
  //              {
  //                  if (Convert.ToDouble(txtcontribution.Text) < 13621)
  //                  {
  //                      txtcontribution.Text = "30000";
  //                  }
  //              }

  //          }
  //          else if (ddl_plan_type.SelectedItem.Text.Trim() == "UP - Momayaz The Unique Investment Plan")
  //          {
  //              plan_code = "UP";

  //              if (l_currency.Text == "AED")
  //              {

  //                  if (Convert.ToDouble(txtcontribution.Text) < 100000)
  //                  {
  //                      txtcontribution.Text = "100000";
  //                  }
  //                  if (Convert.ToDouble(txtcontribution.Text) > 15000000)
  //                  {
  //                      txtcontribution.Text = "15000000";
  //                  }
  //              }
  //              else
  //              {
  //                  if (Convert.ToDouble(txtcontribution.Text) < 27242)
  //                  {
  //                      txtcontribution.Text = "27242";
  //                  }
  //                  if (Convert.ToDouble(txtcontribution.Text) > 4082000)
  //                  {
  //                      txtcontribution.Text = "4082000";
  //                  }

  //              }

  //          }
  //          else if (ddl_plan_type.SelectedItem.Text.Trim() == "UPH - Momayaz The Unique Investment Plan")
  //          {
  //              plan_code = "UPHS";
  //              if (l_currency.Text == "AED")
  //              {

  //                  if (Convert.ToDouble(txtcontribution.Text) < 100000)
  //                  {
  //                      txtcontribution.Text = "100000";
  //                  }
  //                  if (Convert.ToDouble(txtcontribution.Text) > 15000000)
  //                  {
  //                      txtcontribution.Text = "15000000";
  //                  }
  //              }
  //              else
  //              {
  //                  if (Convert.ToDouble(txtcontribution.Text) < 27242)
  //                  {
  //                      txtcontribution.Text = "27242";
  //                  }
  //                  if (Convert.ToDouble(txtcontribution.Text) > 4082000)
  //                  {
  //                      txtcontribution.Text = "4082000";
  //                  }

  //              }
  //          }
  //          //else if (ddl_plan_type.SelectedItem.Text.Trim() == "Wealth Plus - The Unique Investment Plan")
  //          //{
  //          //    plan_code = "WP";
  //          //    if (l_currency.Text == "AED")
  //          //    {

  //          //        if (Convert.ToDouble(txtcontribution.Text) < 100000)
  //          //        {
  //          //            txtcontribution.Text = "100000";
  //          //        }
  //          //    }
  //          //    else
  //          //    {
  //          //        if (Convert.ToDouble(txtcontribution.Text) < 27242)
  //          //        {
  //          //            txtcontribution.Text = "30000";
  //          //        }

  //          //    }
  //          //}

  //          else if (ddl_plan_type.SelectedItem.Text.Trim() == "Wealth Plus - The Unique Investment Plan")
  //          {
  //              plan_code = "WPT";
                

  //              if (l_currency.Text == "AED")
  //              {
  //                  if (Convert.ToDouble(txtcontribution.Text) < 100000)
  //                  {
  //                      txtcontribution.Text = "100000";
  //                  }
  //                  if (Convert.ToDouble(txtcontribution.Text) > 15000000)
  //                  {
  //                      txtcontribution.Text = "15000000";
  //                  }
  //              }
  //              else
  //              {
  //                  if (Convert.ToDouble(txtcontribution.Text) < 30000)
  //                  {
  //                      txtcontribution.Text = "30000";
  //                  }

  //                  if (Convert.ToDouble(txtcontribution.Text) > 4082000)
  //                  {
  //                      txtcontribution.Text = "4082000";
  //                  }
  //              }

  //          }
  //          if (!string.IsNullOrEmpty(txtcontribution.Text))
  //          {
  //              double vsa = 0;
  //              vsa = Convert.ToDouble(txtcontribution.Text.Replace(",", string.Empty));
  //              vsa = vsa + (double)((1 * Convert.ToDouble(txtcontribution.Text.Replace(",", string.Empty))) / 100);
  //              sa.Text = vsa.ToString("#,##0");
  //              txtcontribution.Text = Convert.ToDouble(Convert.ToDouble(txtcontribution.Text.Replace(",", string.Empty))).ToString("#,##0");
  //          }
  //      }

  //      ddl_plan_type.Enabled  = false;      
  //      Panel21.Enabled = false;
  //      Panel1.Enabled = false;       
  //      btnrecall.Visible = true;
  //      btn_generate.Visible = false;

  //      lblerror.Text = "";


  //      string pcode = "";
  //      string Plan_name = "";


  //      try
  //      {

  //   if (ddl_plan_type.SelectedItem.Text.Trim() == "UP - Momayaz The Unique Investment Plan")
  //      {
  //          plan_code = "UP";
  //          pcode = "UP";
  //          //if ((Convert.ToInt32(ag_cust.Text)) > 59)
  //          //{
              
  //          //    pcode = "UP+";
  //          //}
  //          Plan_name = "Momayaz The Unique Investment Plan";

  //      }

  //      else if (ddl_plan_type.SelectedItem.Text.Trim() == "Wealth Plus - The Unique Investment Plan")
  //      {
  //          plan_code = "WPT";
  //          pcode = "WPT";
  //          Plan_name = "Wealth Plus - The Unique Investment Plan";
  //          //if ((Convert.ToInt32(ag_cust.Text)) > 59)
  //          //{
  //          //    pcode = "WPT+";
  //          //}
  //      }
  //      }
  //      catch( Exception ex)
  //      {
  //          lblerror.Text = "Error Reported! ";
  //          //lblerror.Text = ex.ToString();
  //      }
  //      OleDbCommand cmd = new OleDbCommand();
  //      try
  //      {
  //          string strClientIP ="";
  //          string sp_sqry="";
  //          strClientIP = Request.UserHostName;
  //                   OleDbConnection sp_conn = new OleDbConnection(bconn);
  //           sp_conn.Open();
        
  //          sp_sqry="";
  //          sp_sqry = "insert into tbl_usr_log(User_Id,Distributor,Plan_Type,Plan_Name,Sub_dt,Ipadd,MobileNo) values('" + Session["UEmail"] + "','" + Session["disb_uid"] + "','Single Term','" + Plan_name + "','" + DateTime.Today.ToString("MM/dd/yyyy") + "','" + strClientIP + "','" + txtmobile.Text.ToString().Replace("'", "") + "')";
  //          cmd = new OleDbCommand(sp_sqry, sp_conn);
  //          cmd.ExecuteNonQuery();
  //          cmd.Cancel();
  //          sp_conn.Close();

  //      }
  //      catch
  //      {

  //      }

      
  //          int v_trms = 0;


  //          try
  //          {


  //              double v_sa;
  //              string intDiceRoll = "";
  //              DBfuction db_func = new DBfuction();
  //              DBaccess db_access = new DBaccess();
  //              DataSet ds_Baity = new DataSet();
  //              age = Convert.ToInt32(ag_cust.Text);
  //              v_sa = Convert.ToDouble(sa.Text.Replace(",", string.Empty));

  //              int Resident_exclu = 0;

  //              string strPath = "";
  //              string strPath2 = "";
  //              StringBuilder sb = new StringBuilder();
  //              sb.Append(db_func.GetRandomNumber(30, 90));
  //              sb.Append(db_func.GetRandomNumber(12, 56));
  //              sb.Append(db_func.GetRandomNumber(9, 19));
  //              sb.Append(db_func.GetRandomNumber(7, 45));

  //              string gender = "";
  //              int smoker = 0;

  //              string illustID;
  //              illustID = Session["disb_uid"].ToString().ToLower() + "- " + "Web " + "- " + db_func.Illust_Version + "." + sb.ToString();

  //              if (rbl_gender.Items[0].Selected == true)
  //              {
  //                  gender = "Male";
  //                  v_gender = 0;
  //              }
  //              else if (rbl_gender.Items[1].Selected == true)
  //              {
  //                  gender = "Female";
  //                  v_gender = 1;
  //              }

  //              smoker = Convert.ToInt16(rbl_Smoker.SelectedValue);

  //              string str = "select Resident_Exclu from Nationality ";
  //              string Condition = "nationality_nm ='" + DropNationality.Text + "'";
  //              Resident_exclu = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);

  //              if (Resident_exclu == 0)
  //              {
  //                  str = "select Resident_Exclu from Nationality ";
  //                  Condition = "nationality_nm ='" + DropBirth.Text + "'";
  //                  Resident_exclu = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);

  //              }
  //              DateTime sdate = new DateTime();


  //              try
  //              {
  //                  day = Int32.Parse(DropDay.SelectedValue);
  //                  year = Int32.Parse(DropYear.SelectedValue);
  //                  month = DateTime.ParseExact(DropMonth.SelectedValue, "MMM", CultureInfo.InvariantCulture).Month;
  //                  string Bdate = month + "/" + day + "/" + year;
  //                  sdate = Convert.ToDateTime(Bdate, CultureInfo.InvariantCulture);
  //              }
  //              catch
  //              {

  //              }


  //              string Illust_Id = "";
  //              try
  //              {



  //                  string ID = Convert.ToString(DateTime.Now.Year + "" + DateTime.Now.Month + DateTime.Now.Day + "" + DateTime.Now.Hour + "" + DateTime.Now.Minute + "" + DateTime.Now.Second);

  //                  Illust_Id = Session["disb_uid"].ToString().ToLower() + "- " + "Web " + "- " + db_func.Illust_Version + "." + ID.ToString();

  //                  OleDbConnection myconnection_4 = new OleDbConnection(sqlconn);
  //                  OleDbCommand prod_mCmmd_4;
  //                  string prod_sqry_4;
  //                  if (myconnection_4.State == ConnectionState.Open)
  //                  {
  //                      myconnection_4.Close();
  //                  }

  //                  if (Illust_Id == "")
  //                  {
  //                      Illust_Id = "Web " + "- " + db_func.Illust_Version + "." + ID.ToString();

  //                  }


  //              }
  //              catch
  //              {

  //              }

  //              string SqlQuery = "";

  //              string name = txt_name.Text.Replace("'", "");

  //              try
  //              {

  //                  mycon = new OleDbConnection(sqlconn);

  //                  mycon.Open();
  //                  SqlQuery = "update hyat set disb_uid='" + Session["disb_uid"] + "',BirthCountry='" + DropBirth.Text + "',Nationality='" + DropNationality.Text + "',Holder_Name='" + name + "',bdate='" + sdate.ToString("MM/dd/yyyy") + "'," +
  //                                  " age=" + age + ",Gender=" + v_gender + ",plan_code='" + plan_code + "',Frequency=0,Grw=" + grth.Text + ",term=" + prem_no.Text + "," +
  //                                  " smoker=" + smoker + ",sa=" + Convert.ToDouble(sa.Text.Replace(",", string.Empty)) + ",Growth=" + grth.Text + ",V_Currency='" + l_currency.Text + "'  ,username='" + Session["UEmail"] + "',MobileNo='" + txtmobile.Text.ToString().Replace("'", "") + "' ,Cterm=" + prem_no.Text + " , contri=" + Convert.ToDouble(txtcontribution.Text.Replace(",", string.Empty)) + " , IdNo='" + Illust_Id + "'  where ill_id=" + Convert.ToInt32(lblplanid.Text) + "";


  //                  cmd = new OleDbCommand(SqlQuery, mycon);
  //                  cmd.ExecuteNonQuery();
  //                  mycon.Close();
  //                  cmd.Cancel();
  //              }
  //              catch
  //              {

  //              }


  //              string TotalFund = "";

  //              int growth = Convert.ToInt16(grth.Text);
  //              double contri = Convert.ToDouble(txtcontribution.Text.Replace(",", string.Empty));

  //              v_curr = Convert.ToString(l_currency.Text);

  //              v_age = age;
  //              DataTable dt = new DataTable();
  //              dt.Clear();
  //              dt.Columns.Add("Name");
  //              dt.Columns.Add("Gender");
  //              dt.Columns.Add("DateofBirth");
  //              dt.Columns.Add("Age");
  //              dt.Columns.Add("Smoker");
  //              dt.Columns.Add("CountryofResidence");
  //              dt.Columns.Add("Nationality");

  //              //  string dob = Convert.ToString(dst_dt.Tables[0].Rows[0]["bdate"]);

  //              DataRow dr = dt.NewRow();
  //              dr["Name"] = name;
  //              if (v_gender == 0)
  //              {
  //                  dr["Gender"] = "Male";
  //              }
  //              else
  //              {
  //                  dr["Gender"] = "Female";
  //              }
  //              dr["DateofBirth"] = sdate.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture);
  //              dr["Age"] = age;
  //              if (Convert.ToInt16(v_smoker) == 0)
  //              {
  //                  dr["Smoker"] = "Non-Smoker";
  //              }
  //              else
  //              {
  //                  dr["Smoker"] = "Smoker";
  //              }
  //              dr["CountryofResidence"] = "UAE";


  //              if (Convert.ToString(DropBirth.Text) == Convert.ToString(DropNationality.Text))
  //              {
  //                  dr["Nationality"] = Convert.ToString(DropNationality.Text);
  //              }
  //              else
  //              {
  //                  dr["Nationality"] = Convert.ToString(DropNationality.Text) + " / " + Convert.ToString(DropBirth.Text);
  //              }
  //              dt.Rows.Add(dr);

  //              DataTable dt2 = new DataTable();
  //              dt2.Clear();
  //              dt2.Columns.Add("Currency");
  //              dt2.Columns.Add("Frequency");
  //              dt2.Columns.Add("ModalContribution");
  //              dt2.Columns.Add("AnnualContribution");
  //              dt2.Columns.Add("TotalContribution");
  //              dt2.Columns.Add("ContributionTerm");
  //              dt2.Columns.Add("PlanTerm");


  //              DataRow dr2 = dt2.NewRow();
  //              dr2["Currency"] = v_curr;
  //              dr2["ModalContribution"] = contri.ToString("#,##0");
  //              dr2["AnnualContribution"] = contri.ToString("#,##0");
  //              dr2["TotalContribution"] = contri.ToString("#,##0");

  //              dr2["Frequency"] = "Single";

  //              dr2["PlanTerm"] = 85 - v_age;
  //              dr2["ContributionTerm"] = 85 - v_age;
  //              dt2.Rows.Add(dr2);

  //              DataTable dt3 = new DataTable();
  //              dt3.Clear();
  //              dt3.Columns.Add("BenefitsRiders");
  //              dt3.Columns.Add("BenefitsRidersAR");
  //              dt3.Columns.Add("BasisofPayment");                      // Benefit Rider details contribution
  //              dt3.Columns.Add("BasisofPaymentAR");
  //              dt3.Columns.Add("CoveredAmount");
  //              dt3.Columns.Add("Term");

  //              DataRow dr3 = dt3.NewRow();
  //              dr3["BenefitsRiders"] = "Family Takaful Benefit including Terminal Illness";
  //              dr3["BenefitsRidersAR"] = "منفعة التكافل العائلي متضمنة المرض المميت";
  //              dr3["BasisofPayment"] = "Inclusive";
  //              dr3["BasisofPaymentAR"] = "ضمنى";
  //              dr3["CoveredAmount"] = Convert.ToDouble(Convert.ToDouble(Convert.ToString(v_sa).Replace(",", string.Empty))).ToString("#,##0");
  //              dr3["Term"] = Convert.ToString(85 - v_age);
  //              dt3.Rows.Add(dr3);




  //              DataTable dt4 = new DataTable();
  //              dt4.Clear();
  //              dt4.Columns.Add("p_year");
  //              dt4.Columns.Add("prem_paid");
  //              dt4.Columns.Add("fund");
  //              dt4.Columns.Add("csv");
  //              dt4.Columns.Add("fundOne");
  //              dt4.Columns.Add("csvOne");
  //              dt4.Columns.Add("Donation");
  //              dt4.Columns.Add("DeathBenefit");
  //              dt4.Columns.Add("DonationOne");
  //              dt4.Columns.Add("DeathBenefitOne");


  //              DataTable dt44 = new DataTable();
  //              dt44.Clear();
  //              dt44.Columns.Add("p_year");
  //              dt44.Columns.Add("prem_paid");
  //              dt44.Columns.Add("fund");
  //              dt44.Columns.Add("csv");
  //              dt44.Columns.Add("fundOne");
  //              dt44.Columns.Add("csvOne");
  //              dt44.Columns.Add("Donation");
  //              dt44.Columns.Add("DeathBenefit");
  //              dt44.Columns.Add("DonationOne");
  //              dt44.Columns.Add("DeathBenefitOne");




  //              DataTable dt41 = new DataTable();
  //              dt41.Clear();
  //              dt41.Columns.Add("p_year");
  //              dt41.Columns.Add("prem_paid");
  //              dt41.Columns.Add("fund");
  //              dt41.Columns.Add("csv");
  //              dt41.Columns.Add("fundOne");
  //              dt41.Columns.Add("csvOne");
  //              dt41.Columns.Add("Donation");
  //              dt41.Columns.Add("DeathBenefit");
  //              dt41.Columns.Add("DonationOne");
  //              dt41.Columns.Add("DeathBenefitOne");


  //              DataTable dt441 = new DataTable();
  //              dt441.Clear();
  //              dt441.Columns.Add("p_year");
  //              dt441.Columns.Add("prem_paid");
  //              dt441.Columns.Add("fund");
  //              dt441.Columns.Add("csv");
  //              dt441.Columns.Add("fundOne");
  //              dt441.Columns.Add("csvOne");
  //              dt441.Columns.Add("Donation");
  //              dt441.Columns.Add("DeathBenefit");
  //              dt441.Columns.Add("DonationOne");
  //              dt441.Columns.Add("DeathBenefitOne");



  //              double total_amt = 0;
  //              double fund_end = 0;
  //              double fund_end5 = 0;
  //              double TheOption = 0;


  //              int i = 0;
  //              DataSet dst_fund20_5Percentage = new DataSet();
  //              DataSet dst_fund20 = new DataSet();
  //              DataSet dst_fund20_3Percentage = new DataSet();
  //              DataSet dst_fund20_0 = new DataSet();


  //        //      Idikharcalc Idikhar_calc = new Idikharcalc();

  //              double EduWAmt1 = 0, EduWAmt2 = 0, EduWAmt3 = 0, EduWAmt4 = 0;
  //              int syear1 = 0, syear2 = 0, syear3 = 0, syear4 = 0;
  //              int Eyear1 = 0, Eyear2 = 0, Eyear3 = 0, Eyear4 = 0;
  //              double index1 = 0, index2 = 0, index3 = 0, index4 = 0;
  //              int Nation_discount = 0, Nation_discount2 = 0;

  //              //my_contr.Text = my_contr.Text.Replace(",", string.Empty);

  //              int Syearchild1 = 0, Syearchild2 = 0, Syearchild3 = 0, Syearchild4 = 0;
  //              int Eyearchild1 = 0, Eyearchild2 = 0, Eyearchild3 = 0, Eyearchild4 = 0;
  //              int edu = 0;
  //              int edu1 = 0;
  //              int edu2 = 0;
  //              int edu3 = 0;
  //              int edu4 = 0;
  //              string Edu_Name1 = "";
  //              string Edu_Name2 = "";
  //              string Edu_Name3 = "";
  //              string Edu_Name4 = "";
  //              int cyear = System.DateTime.Now.Year;
  //              string physicalPath3 = HttpContext.Current.Request.MapPath(@"~\App_Data\dbhyat2.mdb");
  //              string cconn = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + physicalPath3 + " ";
  //              try
  //              {
  //                  OleDbConnection myconnection = new OleDbConnection(cconn);
  //                  string prod_query = "";

  //                  OleDbCommand prod_mCmmd;
  //                  OleDbDataReader prod_dr;
  //                  myconnection.Open();
  //                  prod_query = "select rate_disc from Nationality where nationality_nm ='" + Convert.ToString(DropNationality.Text) + "' ";
  //                  prod_mCmmd = new System.Data.OleDb.OleDbCommand(prod_query, myconnection);

  //                  prod_dr = prod_mCmmd.ExecuteReader();
  //                  prod_dr.Read();
  //                  Nation_discount = 0;
  //                  Nation_discount = Convert.ToInt16(prod_dr[0]);
  //                  myconnection.Close();
  //                  prod_mCmmd.Cancel();
  //              }
  //              catch
  //              {

  //              }


  //              OleDbConnection myconnection_5 = new OleDbConnection(sqlconn);
  //              OleDbCommand prod_mCmmd_5;
  //              string prod_sqry_5;
  //              if (myconnection_5.State == ConnectionState.Open)
  //              {
  //                  myconnection_5.Close();
  //              }
  //              myconnection_5.Open();


  //              Boolean non_resident = false;


  //              double p_load = 0;
  //              double pptd_load = 0;
  //              double TotalMortality = 0;
  //              double TotalDonation = 0;
  //              v_trms = 85 - v_age;



  //              Savingscalc Sav_cal = new Savingscalc();



  //              try
  //              {
  //                  dst_fund20 = Sav_cal.CalcNewProduct(plan_code, v_age, contri, v_curr, growth, v_gender, 1, v_smoker, v_sa);

         
  //              }
  //              catch
  //              {

  //              }

  //              try
  //              {
  //                  dst_fund20_5Percentage = Sav_cal.CalcNewProduct(plan_code, v_age, contri, v_curr, 5, v_gender, 1, v_smoker, v_sa);
  //              }

  //              catch
  //              {

  //              }











  //              try
  //              {

           


  //              for (i = 0; i <= Convert.ToInt32(dst_fund20_5Percentage.Tables[0].Rows.Count); i++)
  //              {
  //                  if (i < 20)
  //                  {
  //                      DataRow dr4 = dt4.NewRow();
  //                      dr4["p_year"] = Convert.ToInt32(dst_fund20.Tables[0].Rows[i][0]);
  //                      dr4["prem_paid"] = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][1]).ToString("#,##0");
  //                      dr4["fund"] = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][2]).ToString("#,##0");
  //                      fund_end = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][2]);
  //                      dr4["csv"] = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][3]).ToString("#,##0");
  //                      dr4["Donation"] = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][5]).ToString("#,##0");
  //                      dr4["DeathBenefit"] = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][6]).ToString("#,##0");
  //                      dr4["fundOne"] = Convert.ToDouble((double)dst_fund20_5Percentage.Tables[0].Rows[i][2]).ToString("#,##0");
  //                      fund_end5 = Convert.ToDouble((double)dst_fund20_5Percentage.Tables[0].Rows[i][2]);
  //                      dr4["csvOne"] = Convert.ToDouble((double)dst_fund20_5Percentage.Tables[0].Rows[i][3]).ToString("#,##0");
  //                      dr4["DonationOne"] = Convert.ToDouble((double)dst_fund20_5Percentage.Tables[0].Rows[i][5]).ToString("#,##0");
  //                      dr4["DeathBenefitOne"] = Convert.ToDouble((double)dst_fund20_5Percentage.Tables[0].Rows[i][6]).ToString("#,##0");
  //                      dt4.Rows.Add(dr4);

  //                      TotalFund = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][2]).ToString("#,##0");
  //                  }

  //                  if (i == (v_trms - 1))
  //                  {
  //                      TotalMortality = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][4]);
  //                      TotalDonation = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][8]);
  //                  }



  //              }
  //              }
  //              catch
  //              {

  //              }


  //              try
  //              {

             

  //              for (i = 0; i <= Convert.ToInt32(dst_fund20_5Percentage.Tables[1].Rows.Count); i++)
  //              {

  //                  DataRow dr41 = dt41.NewRow();
  //                  dr41["p_year"] = Convert.ToInt32(dst_fund20.Tables[1].Rows[i][0]);
  //                  dr41["prem_paid"] = Convert.ToDouble((double)dst_fund20.Tables[1].Rows[i][1]).ToString("#,##0");
  //                  dr41["fund"] = Convert.ToDouble((double)dst_fund20.Tables[1].Rows[i][2]).ToString("#,##0");
  //                  fund_end = Convert.ToDouble((double)dst_fund20.Tables[1].Rows[i][2]);
  //                  dr41["csv"] = Convert.ToDouble((double)dst_fund20.Tables[1].Rows[i][3]).ToString("#,##0");
  //                  dr41["Donation"] = Convert.ToDouble((double)dst_fund20.Tables[1].Rows[i][5]).ToString("#,##0");
  //                  dr41["DeathBenefit"] = Convert.ToDouble((double)dst_fund20.Tables[1].Rows[i][6]).ToString("#,##0");
  //                  dr41["fundOne"] = Convert.ToDouble((double)dst_fund20_5Percentage.Tables[1].Rows[i][2]).ToString("#,##0");
  //                  fund_end5 = Convert.ToDouble((double)dst_fund20_5Percentage.Tables[1].Rows[i][2]);
  //                  dr41["csvOne"] = Convert.ToDouble((double)dst_fund20_5Percentage.Tables[1].Rows[i][3]).ToString("#,##0");
  //                  dr41["DonationOne"] = Convert.ToDouble((double)dst_fund20_5Percentage.Tables[1].Rows[i][5]).ToString("#,##0");
  //                  dr41["DeathBenefitOne"] = Convert.ToDouble((double)dst_fund20_5Percentage.Tables[1].Rows[i][6]).ToString("#,##0");
  //                  dt41.Rows.Add(dr41);

  //                  TotalFund = Convert.ToDouble((double)dst_fund20.Tables[1].Rows[i][2]).ToString("#,##0");

  //                  if (i == (v_trms - 1))
  //                  {
  //                      TotalMortality = Convert.ToDouble((double)dst_fund20.Tables[1].Rows[i][4]);
  //                      TotalDonation = Convert.ToDouble((double)dst_fund20.Tables[1].Rows[i][8]);
  //                  }



  //              }

  //              }
  //              catch
  //              {

  //              }




  //              DataTable dt21 = new DataTable();
  //              dt21.Clear();
  //              DataRow dr21 = dt21.NewRow();

  //              DataTable dt22 = new DataTable();
  //              dt22.Clear();
  //              DataRow dr22 = dt22.NewRow();

  //              try
  //              {



  //                  for (i = 1; i <= v_trms; i++)
  //                  {

  //                      dt21.Columns.Add("Year" + i);
  //                      dr21["Year" + i] = i;



  //                      dt22.Columns.Add("PlanPer" + i);
  //                      dr22["PlanPer" + i] = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i - 1][7]).ToString("#,##0") + "%";

  //                  }



  //                  dt21.Rows.Add(dr21);
  //                  dt22.Rows.Add(dr22);

  //              }
  //              catch
  //              {

  //              }


  //              try
  //              {

  //                  dst_fund20_0 = Sav_cal.CalcNewProduct(plan_code, v_age, contri, v_curr, 0, v_gender, 1, v_smoker, v_sa);



  //              }
  //              catch
  //              {
  //              }


  //              try
  //              {
  //                  dst_fund20_3Percentage = Sav_cal.CalcNewProduct(plan_code, v_age, contri, v_curr, 3, v_gender, 1, v_smoker, v_sa);


  //              }
  //              catch
  //              {
  //              }

  //                       try
  //              {

  //              for (i = 0; i <= Convert.ToInt32(dst_fund20_3Percentage.Tables[0].Rows.Count); i++)
  //              {
  //                  if (i < 20)
  //                  {
  //                      DataRow dr44 = dt44.NewRow();
  //                      dr44["p_year"] = Convert.ToInt32(dst_fund20_0.Tables[0].Rows[i][0]);
  //                      dr44["prem_paid"] = Convert.ToDouble((double)dst_fund20_0.Tables[0].Rows[i][1]).ToString("#,##0");
  //                      dr44["fund"] = Convert.ToDouble((double)dst_fund20_0.Tables[0].Rows[i][2]).ToString("#,##0");
  //                      dr44["csv"] = Convert.ToDouble((double)dst_fund20_0.Tables[0].Rows[i][3]).ToString("#,##0");
  //                      dr44["Donation"] = Convert.ToDouble((double)dst_fund20_0.Tables[0].Rows[i][5]).ToString("#,##0");
  //                      dr44["DeathBenefit"] = Convert.ToDouble((double)dst_fund20_0.Tables[0].Rows[i][6]).ToString("#,##0");
  //                      dr44["fundOne"] = Convert.ToDouble((double)dst_fund20_3Percentage.Tables[0].Rows[i][2]).ToString("#,##0");
  //                      dr44["csvOne"] = Convert.ToDouble((double)dst_fund20_3Percentage.Tables[0].Rows[i][3]).ToString("#,##0");
  //                      dr44["DonationOne"] = Convert.ToDouble((double)dst_fund20_3Percentage.Tables[0].Rows[i][5]).ToString("#,##0");
  //                      dr44["DeathBenefitOne"] = Convert.ToDouble((double)dst_fund20_3Percentage.Tables[0].Rows[i][6]).ToString("#,##0");
  //                      dt44.Rows.Add(dr44);

  //                  }




  //              }
  //              }
  //                       catch
  //                       {
  //                       }

  //try
  //              {

  //              for (i = 0; i <= Convert.ToInt32(dst_fund20_3Percentage.Tables[1].Rows.Count); i++)
  //              {

  //                  DataRow dr441 = dt441.NewRow();
  //                  dr441["p_year"] = Convert.ToInt32(dst_fund20_0.Tables[1].Rows[i][0]);
  //                  dr441["prem_paid"] = Convert.ToDouble((double)dst_fund20_0.Tables[1].Rows[i][1]).ToString("#,##0");
  //                  dr441["fund"] = Convert.ToDouble((double)dst_fund20_0.Tables[1].Rows[i][2]).ToString("#,##0");
  //                  dr441["csv"] = Convert.ToDouble((double)dst_fund20_0.Tables[1].Rows[i][3]).ToString("#,##0");
  //                  dr441["Donation"] = Convert.ToDouble((double)dst_fund20_0.Tables[1].Rows[i][5]).ToString("#,##0");
  //                  dr441["DeathBenefit"] = Convert.ToDouble((double)dst_fund20_0.Tables[1].Rows[i][6]).ToString("#,##0");
  //                  dr441["fundOne"] = Convert.ToDouble((double)dst_fund20_3Percentage.Tables[1].Rows[i][2]).ToString("#,##0");
  //                  dr441["csvOne"] = Convert.ToDouble((double)dst_fund20_3Percentage.Tables[1].Rows[i][3]).ToString("#,##0");
  //                  dr441["DonationOne"] = Convert.ToDouble((double)dst_fund20_3Percentage.Tables[1].Rows[i][5]).ToString("#,##0");
  //                  dr441["DeathBenefitOne"] = Convert.ToDouble((double)dst_fund20_3Percentage.Tables[1].Rows[i][6]).ToString("#,##0");
  //                  dt441.Rows.Add(dr441);






  //              }
  //              }
  //catch
  //{
  //}

  //              DataTable dt5 = new DataTable();
  //              dt5.Clear();
  //              dt5.Columns.Add("MedicalReqs");













  //              DateTime valid_date, curr_date, curr_date1;
  //              DateTime str_validdate = DateTime.Today;
  //              try
  //              {
  //                  valid_date = DateTime.Now.AddMonths(1);

  //                  curr_date = (Convert.ToDateTime(sdate).AddYears(v_age));


  //                  if (curr_date > valid_date)
  //                  {
  //                      str_validdate = valid_date;
  //                  }
  //                  else if (curr_date.AddDays(-4) >= DateTime.Today)
  //                  {
  //                      str_validdate = valid_date;
  //                  }
  //                  else if (curr_date.AddDays(-3) >= DateTime.Today)
  //                  {
  //                      str_validdate = valid_date;
  //                  }
  //                  else if (curr_date.AddDays(-2) >= DateTime.Today)
  //                  {
  //                      str_validdate = valid_date;
  //                  }
  //                  else if (curr_date.AddDays(-1) >= DateTime.Today)
  //                  {
  //                      str_validdate = valid_date;
  //                  }
  //                  else if (curr_date.AddDays(0) >= DateTime.Today)
  //                  {
  //                      str_validdate = valid_date;
  //                  }

  //                  else if ((curr_date <= DateTime.Today) && (curr_date.Year == DateTime.Today.Year))
  //                  {
  //                      str_validdate = valid_date;
  //                  }


  //                  else if (curr_date.AddYears(1) > DateTime.Today)
  //                  {
  //                      str_validdate = curr_date.AddYears(1).AddDays(-1);
  //                  }




  //              }
  //              catch
  //              { }

  //              reportViewer1.Reset();




  //              strPath = Server.MapPath("~/Savings/Savingreport/Savings.rdlc");


  //              reportViewer1.LocalReport.ReportPath = strPath;
  //              reportViewer1.ProcessingMode = ProcessingMode.Local;

  //              ReportDataSource datasource = new ReportDataSource("CoveredMemberDetails", dt);
  //              ReportDataSource datasource1 = new ReportDataSource("IdSecureContribution", dt2);
  //              ReportDataSource datasource2 = new ReportDataSource("Benefits", dt3);
  //              ReportDataSource datasource3 = new ReportDataSource("IdikharFundGrowth", dt4);
  //              ReportDataSource datasource4 = new ReportDataSource("MedicalRequirements", dt5);
  //              ReportDataSource datasource5 = new ReportDataSource("IdikharFundGrowth2", dt44);
  //              ReportDataSource datasource6 = new ReportDataSource("dstIdikharSCBPlanYr", dt21);
  //              ReportDataSource datasource7 = new ReportDataSource("dstIdikharSCBPlanPer", dt22);
  //              ReportDataSource datasource8 = new ReportDataSource("IdikharFundGrowth3", dt41);
  //              ReportDataSource datasource9 = new ReportDataSource("IdikharFundGrowth4", dt441);


  //              reportViewer1.LocalReport.DataSources.Clear();
  //              reportViewer1.LocalReport.DataSources.Add(datasource);
  //              reportViewer1.LocalReport.DataSources.Add(datasource1);
  //              reportViewer1.LocalReport.DataSources.Add(datasource2);
  //              reportViewer1.LocalReport.DataSources.Add(datasource3);
  //              reportViewer1.LocalReport.DataSources.Add(datasource4);
  //              reportViewer1.LocalReport.DataSources.Add(datasource5);
  //              reportViewer1.LocalReport.DataSources.Add(datasource6);
  //              reportViewer1.LocalReport.DataSources.Add(datasource7);
  //              reportViewer1.LocalReport.DataSources.Add(datasource8);
  //              reportViewer1.LocalReport.DataSources.Add(datasource9);



  //              string strLoad = "";

  //              if (Convert.ToInt16(Session["Resident_Id"]) != 0)
  //              {
  //                  strLoad = " NR Illustration.";

  //              }

  //              ReportParameter[] parameters = new ReportParameter[20];


  //              parameters[0] = new ReportParameter("hidden", "true");

  //              parameters[1] = new ReportParameter("growthValue", growth + "%");


  //              parameters[2] = new ReportParameter("Reghidden", "true");


  //              string Query_str;
  //              double bonus = 0;
  //              double bonus_amt = 0;
  //              double Total_contribution_amt = 0;




  //              parameters[3] = new ReportParameter("fundend", Convert.ToString(fund_end.ToString("#,##0")));

  //              //****************************************************************************************************************************
  //              parameters[4] = new ReportParameter("fundend5", Convert.ToString(TotalDonation.ToString("#,##0")));
  //              parameters[5] = new ReportParameter("bonus_val", Convert.ToString(Total_contribution_amt.ToString("#,##0")));

  //              //*****************************************************************************************************************************


  //              parameters[6] = new ReportParameter("Fundgrw", "true");
  //              parameters[7] = new ReportParameter("Fundgrw100", "true");

  //              string option = Convert.ToString(Total_contribution_amt.ToString("#,##0"));
  //              string totalD = Convert.ToString(TotalDonation.ToString("#,##0"));


  //              double GrandTotalEdu = 0;

  //              parameters[8] = new ReportParameter("GrdTotal", TotalFund.ToString());//Session["GrandTotalEdu"].ToString());
  //              parameters[9] = new ReportParameter("illustID", illustID);
  //              parameters[10] = new ReportParameter("Validity", str_validdate.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture));
  //              parameters[11] = new ReportParameter("Load", strLoad);
  //              parameters[12] = new ReportParameter("PlanYear20", "x");
  //              parameters[13] = new ReportParameter("Percent", "x");
  //              parameters[14] = new ReportParameter("PlanYear20AR", "x");
  //              parameters[15] = new ReportParameter("option", option);
  //              parameters[16] = new ReportParameter("totalDonation", totalD);

  //              if (plan_code == "WPT")
  //              {

  //                  parameters[17] = new ReportParameter("PlanCode", "WP2");
  //                  parameters[18] = new ReportParameter("RptName", "Wealth Plus - The Unique Investment Plan (WP2)");
  //                  parameters[19] = new ReportParameter("RptNameAR", "توضيح منافع التكافل حياة الأشمل ");
  //              }
  //              else if (plan_code == "UP")
  //              {
  //                  parameters[17] = new ReportParameter("PlanCode", "UP2");
  //                  parameters[18] = new ReportParameter("RptName", "Momayaz The Unique Investment Plan (UP2)");
  //                  parameters[19] = new ReportParameter("RptNameAR", "''توضيح منافع التكافل   '‘مدى الحياة الأشمل");

  //              }
  //              reportViewer1.LocalReport.SetParameters(parameters);



  //              string rpt_path = "";
  //              string rpt_FileName = "";
  //              try
  //              {
  //                  System.IO.DirectoryInfo dir = new DirectoryInfo(Server.MapPath("~/IdikharSecure/Output"));

  //                  if (dir.Exists)
  //                  {

  //                      rpt_path = Server.MapPath("~/IdikharSecure/Output");
  //                  }

  //                  else
  //                  {
  //                      rpt_path = Server.MapPath("~/IdikharSecure/Output");
  //                      Directory.CreateDirectory(rpt_path);
  //                  }
  //              }
  //              catch
  //              {
  //              }




  //              string rpt_path2 = Server.MapPath("~/IdikharSecure/doc/");
  //              rpt_path += @"\" + sb.ToString() + ".pdf";
  //              rpt_path2 += @"\" + sb.ToString() + ".pdf";
  //              try
  //              {
  //                  Warning[] warnings;
  //                  string[] streamids;
  //                  string mimeType;
  //                  string encoding;
  //                  string filenameExtension;

  //                  byte[] bytes = reportViewer1.LocalReport.Render(
  //                      "PDF", null, out mimeType, out encoding, out filenameExtension,
  //                      out streamids, out warnings);

  //                  using (FileStream fs = new FileStream(rpt_path2, FileMode.Create))
  //                  {
  //                      fs.Write(bytes, 0, bytes.Length);
  //                  }
  //              }
  //              catch (Exception ex)
  //              {

  //              }




  //              try
  //              {
  //                  FileInfo fileinformation;
  //                  string sDirectory = Server.MapPath("~/IdikharSecure/Merge");
  //                  string[] sFilenames = Directory.GetFiles(sDirectory);


  //                  foreach (string File1 in sFilenames)
  //                  {

  //                      fileinformation = new FileInfo(File1);

  //                      if (fileinformation.CreationTime <= DateTime.Now.AddDays(-1))
  //                      {
  //                          fileinformation.Delete();
  //                      }

  //                  }

  //              }

  //              catch
  //              {

  //              }

  //              try
  //              {
  //                  FileInfo fileinformation;
  //                  string sDirectory = Server.MapPath("~/IdikharSecure/Output");
  //                  string[] sFilenames = Directory.GetFiles(sDirectory);


  //                  foreach (string File1 in sFilenames)
  //                  {

  //                      fileinformation = new FileInfo(File1);

  //                      if (fileinformation.CreationTime <= DateTime.Now.AddDays(-1))
  //                      {
  //                          fileinformation.Delete();
  //                      }

  //                  }

  //              }

  //              catch
  //              {

  //              }

  //              try
  //              {
  //                  FileInfo fileinformation;
  //                  string sDirectory = Server.MapPath("~/IdikharSecure/doc");
  //                  string[] sFilenames = Directory.GetFiles(sDirectory);


  //                  foreach (string File1 in sFilenames)
  //                  {

  //                      fileinformation = new FileInfo(File1);

  //                      if (fileinformation.CreationTime <= DateTime.Now.AddDays(-1))
  //                      {
  //                          fileinformation.Delete();
  //                      }

  //                  }

  //              }

  //              catch
  //              {

  //              }



  //              try
  //              {
  //                  Response.ClearContent();
  //                  Response.ContentType = "application/pdf";
  //                  Response.AppendHeader("Content-Disposition", "attachment;Filename=" + name + "_" + DateTime.Now.Year + DateTime.Now.Month + DateTime.Now.Day + DateTime.Now.Hour + DateTime.Now.Minute + DateTime.Now.Second + ".pdf");
  //                  Response.Clear();
  //                  Response.TransmitFile(rpt_path2);
  //                  Response.End();
  //              }
  //              catch
  //              {

  //              }

         
  //          }
  //      catch
  //          {

  //          }
                  
  //  }

    protected void txt_name_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string context = this.txt_name.Text;
            bool isnum = false;
            for (int i = 0; i < context.Length; i++)
            {
                if (char.IsNumber(context[i]))
                {
                    isnum = true;
                    break;
                }
            }
            if (isnum)
            {
                this.txt_name.Text = "";
            }

            if(txt_name.Text== "")
            {
                btn_generate.Enabled = false;
                btnSurrender.Enabled = false;
            }
        }
        catch (Exception ex)
        {

        }
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.txt_name);
    }

    protected void ddl_plan_type_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblPayTerm.Visible = false;
        DropTerm.Visible = false;

        txtcontribution.Text = "";
        sa.Text = "";
      

        if(ddl_plan_type.SelectedIndex == 0)
        {
            btn_generate.Enabled = false;
            btnSurrender.Enabled = false;
        }
        else
        {

            try
            {
                curr_age = Convert.ToInt32(ag_cust.Text);


                if (curr_age >= 18 && curr_age <= 70)
                {
                    prem_no.Text = Convert.ToString(85 - curr_age);
                    if (ddl_plan_type.SelectedIndex == 0)
                    {
                        btn_generate.Enabled = false;
                        btnSurrender.Enabled = false;
                    }
                    else
                    {

                        btn_generate.Enabled = true;
                        btnSurrender.Enabled = true;
                    }

                }

            }
            catch
            { }
          
        }


        if (ddl_plan_type.SelectedItem.Text.Trim() == "MUT - Al Islami Muthmir The Unique Investment Plan")
            {
                plan_code = "MUT";

                if (l_currency.Text == "AED")
                {
                    
                        txtcontribution.Text = "100000";
                   
                }
                else
                {                   
                        txtcontribution.Text = "30000";                    
                }

            }
            else if (ddl_plan_type.SelectedItem.Text.Trim() == "UP - Momayaz The Unique Investment Plan")
            {
                plan_code = "UP";

                if (l_currency.Text == "AED")
                {

                    
                        txtcontribution.Text = "100000";
                }
                else
                {

                        txtcontribution.Text = "27242";

                }

            }
            else if (ddl_plan_type.SelectedItem.Text.Trim() == "UPH - Momayaz The Unique Investment Plan")
            {
                plan_code = "UPHS";
                if (l_currency.Text == "AED")
                {

                        txtcontribution.Text = "100000";                   
                }
                else
                {

                        txtcontribution.Text = "27242";

                }
            }
     
        else if (ddl_plan_type.SelectedItem.Text.Trim() == "Wealth Plus - The Unique Investment Plan")
        {
            plan_code = "WPT";
            lblPayTerm.Visible = true;
            DropTerm.Visible = true;
            if (l_currency.Text == "AED")
            {

                txtcontribution.Text = "100000";

            }
            else
            {

                txtcontribution.Text = "30000";

            }
        }
            if (!string.IsNullOrEmpty(txtcontribution.Text))
            {
                double vsa = 0;
                vsa = Convert.ToDouble(txtcontribution.Text.Replace(",", string.Empty));
                vsa = vsa + (double)((1 * Convert.ToDouble(txtcontribution.Text.Replace(",", string.Empty))) / 100);
                sa.Text = vsa.ToString("#,##0");
                txtcontribution.Text = Convert.ToDouble(Convert.ToDouble(txtcontribution.Text.Replace(",", string.Empty))).ToString("#,##0");
            }
        //}

       
            if (!string.IsNullOrEmpty(txtcontribution.Text))
            {
                double vsa = 0;
                vsa = Convert.ToDouble(txtcontribution.Text.Replace(",", string.Empty));
                vsa = vsa + (double)((1 * Convert.ToDouble(txtcontribution.Text.Replace(",", string.Empty))) / 100);
                sa.Text = vsa.ToString("#,##0");
                txtcontribution.Text = Convert.ToDouble(Convert.ToDouble(txtcontribution.Text.Replace(",", string.Empty))).ToString("#,##0");

            }
            common();

    }



  





    protected void rbl_gender_SelectedIndexChanged(object sender, EventArgs e)
    {
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.rbl_gender);
    }



    protected void DropNationality_SelectedIndexChanged(object sender, EventArgs e)
    {
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.DropNationality);
    }

  

    protected void l_currency_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {

      
        if(l_currency.Text == "USD")
        {
            sa.Text = "100,000";
        }
        else
        {
            sa.Text = "350,000";
        }

      if (ddl_plan_type.SelectedItem.Text.Trim() == "MUT - Al Islami Muthmir The Unique Investment Plan")
    
        {
            plan_code = "MUT";

            if (l_currency.Text == "AED")
            {
                txtcontribution.Text = "100000";
            }
            else
            {
                txtcontribution.Text = "30000";
            }

        }
        else if (ddl_plan_type.SelectedItem.Text == "UP - Momayaz The Unique Investment Plan")
        {
            plan_code = "UP";

            if (l_currency.Text == "AED")
            {
                
                    txtcontribution.Text = "100000";
                             
            }
            else
            {
                txtcontribution.Text = "27242";
            }

        }
        else if (ddl_plan_type.SelectedItem.Text == "UPH - Momayaz The Unique Investment Plan")
        {
            plan_code = "UPHS";
            if (l_currency.Text == "AED")
            {
                txtcontribution.Text = "100000";
            }
            else
            {
                txtcontribution.Text = "27242";
            }
        }
    
      else if (ddl_plan_type.SelectedItem.Text.Trim() == "Wealth Plus - The Unique Investment Plan")
      {
          plan_code = "WPT";
         
          if (l_currency.Text == "AED")
          {

              txtcontribution.Text = "100000";

          }
          else
          {

              txtcontribution.Text = "30000";

          }
      }
    

        if (!string.IsNullOrEmpty(txtcontribution.Text))
        {
            double vsa = 0;
            vsa = Convert.ToDouble(txtcontribution.Text.Replace(",", string.Empty));
            vsa = vsa + (double)((1 * Convert.ToDouble(txtcontribution.Text.Replace(",", string.Empty))) / 100);
            sa.Text = vsa.ToString("#,##0");
            txtcontribution.Text = Convert.ToDouble(Convert.ToDouble(txtcontribution.Text.Replace(",", string.Empty))).ToString("#,##0");

        }
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.l_currency);
        }
        catch
        {

        }
        common();
 }
                 
    protected void txt_sum_covered_TextChanged(object sender, EventArgs e)
{
    try
    {
        if (sa.Text == "")
        {
            if (l_currency.Text == "USD")
            {
                sa.Text = "100,000";
            }
            else
            {
                sa.Text = "350,000";
            }
        }
        if(Convert.ToDouble(sa.Text) > 0)
        {
            sa.Text = Convert.ToDouble(Convert.ToDouble(sa.Text.Replace(",", string.Empty))).ToString("#,##0");
        }
        else
        if(l_currency.Text == "USD")
        {
            sa.Text = "100,000";
        }
        else
        {
            sa.Text = "350,000";
        }

    }
    catch
    {
        if (l_currency.Text == "USD")
        {
            sa.Text = "100,000";
        }
        else
        {
            sa.Text = "350,000";
        }

    }

    try
    {
        if(Convert.ToDouble(sa.Text) > 0)
        {
            if(Convert.ToDouble(sa.Text) < 100000 && l_currency.SelectedValue == "USD")
            {
                       sa.Text = "100,000";
                sa.Focus();
            }
            else if(Convert.ToDouble(sa.Text) < 350000 && l_currency.SelectedValue == "AED")
            {
                   sa.Text = "350,000";
                sa.Focus();
            }
        }
        else
        {
            try
            {
                if(Convert.ToDouble(sa.Text) > 0)
                {
                    v_sa = Convert.ToDouble(sa.Text);

                    if(Convert.ToDouble(sa.Text) > 0)
                    {
                         sa.Text = Convert.ToDouble(Convert.ToDouble(sa.Text.Replace(",", string.Empty))).ToString();
                    }

                }
                           
            }
            catch( Exception ex)
            {

            }
                        
        }

    }
    catch(Exception ex)
    {
   
    }
    common();
    ScriptManager.GetCurrent(this.Page).SetFocus(this.sa);
}



    protected void l_frequency_SelectedIndexChanged(object sender, EventArgs e)
    {
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.l_frequency);
    }

    protected void grth_SelectedIndexChanged(object sender, EventArgs e)
    {

        common();
  


        ScriptManager.GetCurrent(this.Page).SetFocus(this.grth);
    }



    protected void btn_recall_Click(object sender, EventArgs e)
    {
        try
        {
            btn_generate.Visible = true;
            btnSurrender.Visible = true;
                       btnrecall.Visible = false;
            Panel1.Enabled = true;          
            Panel21.Enabled = true;
            ddl_plan_type.Enabled = true;      
            txtcontribution.Text = "";

        }

        catch(Exception ex)
        {
          
        }
    }





    protected void tedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void txtcontribution_TextChanged(object sender, EventArgs e)
    {

        try
        {

      
        if (!string.IsNullOrEmpty(txtcontribution.Text))
            {
                if (ddl_plan_type.SelectedItem.Text.Trim() == "MUT - Al Islami Muthmir The Unique Investment Plan")

            {
                plan_code = "MUT";

                if (l_currency.Text == "AED")
                {
                    if (Convert.ToDouble(txtcontribution.Text) < 50000)
                    {
                        txtcontribution.Text = "100000";
                    }

                }
                else
                {
                    if (Convert.ToDouble(txtcontribution.Text) < 13621)
                    {
                        txtcontribution.Text = "30000";
                    }
                }

            }
                else if (ddl_plan_type.SelectedItem.Text.Trim() == "UP - Momayaz The Unique Investment Plan")
            {
                plan_code = "UP";

                if (l_currency.Text == "AED")
                {

                    if (Convert.ToDouble(txtcontribution.Text) < 100000)
                    {
                        txtcontribution.Text = "100000";
                    }
                    if (Convert.ToDouble(txtcontribution.Text) > 15000000)
                    {
                        txtcontribution.Text = "15000000";
                    }
                }
                else
                {
                    if (Convert.ToDouble(txtcontribution.Text) < 27242)
                    {
                        txtcontribution.Text = "27242";
                    }

                    if (Convert.ToDouble(txtcontribution.Text) > 4082000)
                    {
                        txtcontribution.Text = "4082000";
                    }

                }

            }
                else if (ddl_plan_type.SelectedItem.Text.Trim() == "UPH - Momayaz The Unique Investment Plan")
            {
                plan_code = "UPHS";
                if (l_currency.Text == "AED")
                {

                    if (Convert.ToDouble(txtcontribution.Text) < 100000)
                    {
                        txtcontribution.Text = "100000";
                    }

                    if (Convert.ToDouble(txtcontribution.Text) > 15000000)
                    {
                        txtcontribution.Text = "15000000";
                    }
                }
                else
                {
                    if (Convert.ToDouble(txtcontribution.Text) < 27242)
                    {
                        txtcontribution.Text = "27242";
                    }

                    if (Convert.ToDouble(txtcontribution.Text) > 4082000)
                    {
                        txtcontribution.Text = "4082000";
                    }

                }
            }
            //    else if (ddl_plan_type.SelectedItem.Text.Trim() == "Wealth Plus - The Unique Investment Plan")
            //{
            //    plan_code = "WP";
            //    if (l_currency.Text == "AED")
            //    {

            //        if (Convert.ToDouble(txtcontribution.Text) < 100000)
            //        {
            //            txtcontribution.Text = "100000";
            //        }
            //    }
            //    else
            //    {
            //        if (Convert.ToDouble(txtcontribution.Text) < 27242)
            //        {
            //            txtcontribution.Text = "30000";
            //        }

            //    }
            //  }

                else if (ddl_plan_type.SelectedItem.Text.Trim() == "Wealth Plus - The Unique Investment Plan")
                 {
            

                if (l_currency.Text == "AED")
                {
                    if (Convert.ToDouble(txtcontribution.Text) < 100000)
                    {
                        txtcontribution.Text = "100000";
                    }
                    if (Convert.ToDouble(txtcontribution.Text) > 15000000)
                    {
                        txtcontribution.Text = "15000000";
                    }
                }
                else
                {
                    if (Convert.ToDouble(txtcontribution.Text) < 30000)
                    {
                        txtcontribution.Text = "30000";
                    }

                    if (Convert.ToDouble(txtcontribution.Text) > 4082000)
                    {
                        txtcontribution.Text = "4082000";
                    }
                }

            }
                    if (!string.IsNullOrEmpty(txtcontribution.Text))
                    {
                        double vsa = 0;
                        vsa = Convert.ToDouble(txtcontribution.Text.Replace(",", string.Empty));
                        vsa = vsa + (double)((1 * Convert.ToDouble(txtcontribution.Text.Replace(",", string.Empty))) / 100);
                        sa.Text = vsa.ToString("#,##0");
                        txtcontribution.Text = Convert.ToDouble(Convert.ToDouble(txtcontribution.Text.Replace(",", string.Empty))).ToString("#,##0");
                    }
            }

            else
            {



                if (ddl_plan_type.SelectedItem.Text.Trim() == "MUT - Al Islami Muthmir The Unique Investment Plan")
                {
                    plan_code = "MUT";

                    if (l_currency.Text == "AED")
                    {
                        txtcontribution.Text = "100000";
                    }
                    else
                    {
                        txtcontribution.Text = "30000";
                    }

                }
                else if (ddl_plan_type.SelectedItem.Text.Trim() == "UP - Momayaz The Unique Investment Plan")
                {
                    plan_code = "UP";

                    if (l_currency.Text == "AED")
                    {
                        txtcontribution.Text = "100000";
                    }
                    else
                    {
                        txtcontribution.Text = "27242";
                    }

                }
                else if (ddl_plan_type.SelectedItem.Text.Trim() == "UPH - Momayaz The Unique Investment Plan")
                {
                    plan_code = "UPHS";
                    if (l_currency.Text == "AED")
                    {
                        txtcontribution.Text = "100000";
                    }
                    else
                    {
                        txtcontribution.Text = "27242";
                    }
                }
                else if (ddl_plan_type.SelectedItem.Text.Trim() == "Wealth Plus - The Unique Investment Plan")
                {
                    plan_code = "WPT";
                    if (l_currency.Text == "AED")
                    {
                        if (Convert.ToDouble(txtcontribution.Text) < 100000)
                        {
                            txtcontribution.Text = "100000";
                        }
                        if (Convert.ToDouble(txtcontribution.Text) > 15000000)
                        {
                            txtcontribution.Text = "15000000";
                        }
                    }
                    else
                    {
                        if (Convert.ToDouble(txtcontribution.Text) < 30000)
                        {
                            txtcontribution.Text = "30000";
                        }

                        if (Convert.ToDouble(txtcontribution.Text) > 4082000)
                        {
                            txtcontribution.Text = "4082000";
                        }
                    }
                }

                else if (ddl_plan_type.SelectedIndex == 0)
                {
                    

                    if (l_currency.Text == "AED")
                    {
                        txtcontribution.Text = "100000";
                    }
                    else
                    {
                        txtcontribution.Text = "30000";
                    }

                }

                if (!string.IsNullOrEmpty(txtcontribution.Text))
                {
                    double vsa = 0;
                    vsa = Convert.ToDouble(txtcontribution.Text.Replace(",", string.Empty));
                    vsa = vsa + (double)((1 * Convert.ToDouble(txtcontribution.Text.Replace(",", string.Empty))) / 100);
                    sa.Text = vsa.ToString("#,##0");
                    txtcontribution.Text = Convert.ToDouble(Convert.ToDouble(txtcontribution.Text.Replace(",", string.Empty))).ToString("#,##0");

                }

            }
        }
        catch
        {

        }
        common();
        }
    private bool CheckLeap(int year)
    {
        if ((year % 4 == 0) && (year % 100 != 0) || (year % 400 == 0))
            return true;
        else return false;
    }

    private void BindDays(int year, int month)
    {
        try
        {

        int i;
        ArrayList AlDay = new ArrayList();

        switch (month)
        {
            case 1:
            case 3:
            case 5:
            case 7:
            case 8:
            case 10:
            case 12:
                for (i = 1; i <= 31; i++)
                    AlDay.Add(i);
                break;
            case 2:
                if (CheckLeap(year))
                {
                    for (i = 1; i <= 29; i++)
                        AlDay.Add(i);
                }
                else
                {
                    for (i = 1; i <= 28; i++)
                        AlDay.Add(i);
                }
                break;
            case 4:
            case 6:
            case 9:
            case 11:
                for (i = 1; i <= 30; i++)
                    AlDay.Add(i);
                break;
        }
        DropDay.DataSource = AlDay;
        DropDay.DataBind();

        }
        catch
        {

        }
    }



    public int Agecalcu(DateTime dob)
    {
        var today = DateTime.Today;
        var ageyear = today.Year - dob.Year;
        int age = 0;

        try
        {

            // Go back to the year the person was born in case of a leap year
            if (dob.Date > today.AddYears(-ageyear))
            {
                age = Convert.ToInt16(ageyear - 1);
            }
            else
            {
                age = Convert.ToInt16(ageyear);
            }

        }
        catch (Exception ex)
        {
            age = 0;
        }

        if ((age > 18) || (age < 74))
        {

            if (dob.Month == today.Month)
            {
                if (dob.Day > today.Day)
                {
                    if ((Convert.ToInt32(dob.Day) - Convert.ToInt32(today.Day)) < 5)
                    {
                        dob = dob.AddDays(-4);

                        if (dob.Date > today.AddYears(-ageyear))
                        {
                            age = Convert.ToInt16(ageyear - 1);
                        }
                        else
                        {
                            age = Convert.ToInt16(ageyear);
                        }
                    }


                }

            }
            else if (dob.Month == today.AddMonths(1).Month)
            {
                if (dob.Day < 5)
                {
                    dob = dob.AddDays(-4);

                    if (dob.Month == 12)
                    {
                      //  age = Convert.ToInt16(ageyear + 1);
                    }

                    else
                    {
                        if (dob.Date > today.AddYears(-ageyear))
                        {
                            age = Convert.ToInt16(ageyear - 1);
                        }
                        else
                        {
                            age = Convert.ToInt16(ageyear);
                        }
                    }




                }


            }



        }
        else
        {

        }


        return age;

    }

    public void DropDownList1_SelectedIndexChanged(object sender, System.EventArgs e)
    {

       
        lblerror.Text = "";
        DBfuction db_func = new DBfuction();
        try
        {
            year = Int32.Parse(DropYear.SelectedValue);
            day = Int32.Parse(DropDay.SelectedValue);
            month = DateTime.ParseExact(DropMonth.SelectedValue, "MMM", CultureInfo.InvariantCulture).Month;
            BindDays(year, month);
            try
            {
                DropDay.SelectedValue = day.ToString();
            }
            catch
            {
                DropDay.SelectedValue = "1";
                day = Int32.Parse(DropDay.SelectedValue);
            }
            checkday(month, day, year);
            string Bdate = month + "/" + day + "/" + year;
            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
            ag_cust.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate, CultureInfo.InvariantCulture)));
        }

        catch
        {
            BindDays(year, month);
            DropDay.SelectedValue = "1";
            day = Int32.Parse(DropDay.SelectedValue);
            string Bdate = month + "/" + day + "/" + year;
            ag_cust.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate, CultureInfo.InvariantCulture)));
            
        }

        if (Convert.ToInt32(ag_cust.Text) < 18 || Convert.ToInt32(ag_cust.Text) > 70)
        {
          
            lblerror.Text = "Age cannot be more than 70 or less than 18";
            DropDay.SelectedValue = "1";
            DropYear.SelectedValue = "1980";
            day = Int32.Parse(DropDay.SelectedValue);
            year = Int32.Parse(DropYear.SelectedValue);
            month = DateTime.ParseExact(DropMonth.SelectedValue, "MMM", CultureInfo.InvariantCulture).Month;
            string Bdate = month + "/" + day + "/" + year;
            ag_cust.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate, CultureInfo.InvariantCulture)));
           
        }


        try
        {


            curr_age = Convert.ToInt32(ag_cust.Text);
            common();

            if (curr_age >= 18 && curr_age <= 70)
            {
                prem_no.Text = Convert.ToString(85 - curr_age);

                if (ddl_plan_type.SelectedIndex == 0)
                {
                    btn_generate.Enabled = false;
                    
                }
                else
                {

                    btn_generate.Enabled = true;
                }

            }
            else
            {
                btn_generate.Enabled = false;
            }
            ScriptManager.GetCurrent(this.Page).SetFocus(this.DropYear);

        }
        catch (Exception ex)
        {


        }
  
    }

    public void DropDownList2_SelectedIndexChanged(object sender, System.EventArgs e)
    {

       
        lblerror.Text = "";
        DBfuction db_func = new DBfuction();
        try
        {
            year = Int32.Parse(DropYear.SelectedValue);
            day = Int32.Parse(DropDay.SelectedValue);
            month = DateTime.ParseExact(DropMonth.SelectedValue, "MMM", CultureInfo.InvariantCulture).Month;
            BindDays(year, month);
            try
            {
                DropDay.SelectedValue = day.ToString();
            }
            catch
            {
                DropDay.SelectedValue = "1";
                day = Int32.Parse(DropDay.SelectedValue);
            }

            checkday(month, day, year);
            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
            string Bdate = month + "/" + day + "/" + year;
            ag_cust.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate, CultureInfo.InvariantCulture)));
        }
        catch
        {
            BindDays(year, month);
            DropDay.SelectedValue = "1";
            day = Int32.Parse(DropDay.SelectedValue);
            string Bdate = month + "/" + day + "/" + year;
            ag_cust.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate, CultureInfo.InvariantCulture)));
          
        }

        if (Convert.ToInt32(ag_cust.Text) < 18 || Convert.ToInt32(ag_cust.Text) > 70)
        {
            
            lblerror.Text = "Age cannot be more than 70 or less than 18";
            DropDay.SelectedValue = "1";
            DropYear.SelectedValue = "1980";
            day = Int32.Parse(DropDay.SelectedValue);
            year = Int32.Parse(DropYear.SelectedValue);
            month = DateTime.ParseExact(DropMonth.SelectedValue, "MMM", CultureInfo.InvariantCulture).Month;
            string Bdate = month + "/" + day + "/" + year;
            ag_cust.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate, CultureInfo.InvariantCulture)));

        }


        try
        {


            curr_age = Convert.ToInt32(ag_cust.Text);
            common();

            if (curr_age >= 18 && curr_age <= 70)
            {
                prem_no.Text = Convert.ToString(85 - curr_age);
                if (ddl_plan_type.SelectedIndex == 0)
                {
                    btn_generate.Enabled = false;
                }
                else
                {

                    btn_generate.Enabled = true;
                }

            }
            else
            {
                btn_generate.Enabled = false;
            }
            ScriptManager.GetCurrent(this.Page).SetFocus(this.DropMonth);

        }
        catch (Exception ex)
        {


        }
       

    }

    protected void DropDownList3_SelectedIndexChanged(object sender, EventArgs e)
    {

    
        lblerror.Text = "";
        DBfuction db_func = new DBfuction();
        try
        {
            year = Int32.Parse(DropYear.SelectedValue);
            day = Int32.Parse(DropDay.SelectedValue);
            month = DateTime.ParseExact(DropMonth.SelectedValue, "MMM", CultureInfo.InvariantCulture).Month;
            checkday(month, day, year);
            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
            string Bdate = month + "/" + day + "/" + year;
            ag_cust.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate, CultureInfo.InvariantCulture)));
        }
        catch
        {
            BindDays(year, month);
            DropDay.SelectedValue = "1";
            day = Int32.Parse(DropDay.SelectedValue);
            string Bdate = month + "/" + day + "/" + year;
            ag_cust.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate, CultureInfo.InvariantCulture)));
     
        }


        if (Convert.ToInt32(ag_cust.Text) < 18 || Convert.ToInt32(ag_cust.Text) > 70)
        {
         
            lblerror.Text = "Age cannot be more than 70 or less than 18";
            DropDay.SelectedValue = "1";
            DropYear.SelectedValue = "1980";
            day = Int32.Parse(DropDay.SelectedValue);
            year = Int32.Parse(DropYear.SelectedValue);
            month = DateTime.ParseExact(DropMonth.SelectedValue, "MMM", CultureInfo.InvariantCulture).Month;
            string Bdate = month + "/" + day + "/" + year;
            ag_cust.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate, CultureInfo.InvariantCulture)));
       
        }


        try
        {


            curr_age = Convert.ToInt32(ag_cust.Text);
            common();

            if (curr_age >= 18 && curr_age <= 70)
            {
                prem_no.Text = Convert.ToString(85 - curr_age);

                if (ddl_plan_type.SelectedIndex == 0)
                {
                    btn_generate.Enabled = false;
                }
                else
                {

                    btn_generate.Enabled = true;
                }

            }
            else
            {
                btn_generate.Enabled = false;
            }
            ScriptManager.GetCurrent(this.Page).SetFocus(this.DropDay);

        }
        catch (Exception ex)
        {


        }
        ScriptManager.GetCurrent(this.Page).SetFocus(this.DropDay);

    }


    private void checkday(int month, int day, int year)
    {
        try
        {

       
        int i;
        ArrayList AlDay = new ArrayList();

        switch (month)
        {
            case 1:
            case 3:
            case 5:
            case 7:
            case 8:
            case 10:
            case 12:
                //for (i = 1; i <= 31; i++)
                //    AlDay.Add(i);
                break;
            case 2:
                if (CheckLeap(year))
                {
                    //for (i = 1; i <= 29; i++)
                    //    AlDay.Add(i);
                    if (day > 29)
                    {
                        BindDays(year, month);
                    }
                }
                else
                {
                    //for (i = 1; i <= 28; i++)
                    //    AlDay.Add(i);

                    if (day > 28)
                    {
                        BindDays(year, month);
                    }
                }
                break;
            case 4:
            case 6:
            case 9:
            case 11:
                if (day > 30)
                {
                    BindDays(year, month);
                }
                break;

        }

        }
        catch
        {

        }
    }
    protected void DropCountry_SelectedIndexChanged(object sender, EventArgs e)
    {
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.DropCountry);
    }
    protected void DropBirth_SelectedIndexChanged(object sender, EventArgs e)
    {
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.DropBirth);
    }
    protected void prem_no_TextChanged(object sender, EventArgs e)
    {
        common();
    }
    protected void rbl_Smoker_SelectedIndexChanged(object sender, EventArgs e)
    {
        common();
    }
    protected void btnSurrender_Click(object sender, EventArgs e)
    {
        btnSurrender.Visible = false;
    }
    protected void btn_generate_Click1(object sender, EventArgs e)
    {

    }
    protected void DropTerm_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}
