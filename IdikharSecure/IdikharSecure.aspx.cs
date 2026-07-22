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
using System.Net;

public partial class IdikharSecure : System.Web.UI.Page
{
    DBfuction db_func = new DBfuction();
    public int age = 0;
    int curr_age;
    string gender = "";
    string smoker = "";
    string v_curr = "";
    public int Nationality_Discount, Nationality_Discount2 = 0;
    public DataSet dstMed = new DataSet();
    string sqlconn = ConfigurationManager.ConnectionStrings["SqlDBCon"].ConnectionString;
    OleDbConnection mycon = new OleDbConnection();
    string physicalPath3 = HttpContext.Current.Request.MapPath(@"~\App_Data\dbhyat2.mdb");
    double v_ptd_sa;
    double v_ci_sa;
    double v_adb_sa;
    double v_ad_sa;
    double v_hcb_sa;
    double v_fib_cont;
    double v_sa;
    int year, month, day;

    private bool IsFabBank()
    {
        return Session["disb_uid"] != null && Session["disb_uid"].ToString().ToUpper() == "FAB";
    }

    /// <summary>
    /// FAB IPS2: plan term = premium payment term.
    /// FAB IPS2-S (Single): contribution term = 1; SA still fixed separately.
    /// </summary>
    private void BindContributionTermOptions()
    {
        txtcontributionTerm.Items.Clear();
        if (string.IsNullOrEmpty(prem_no.Text))
        {
            return;
        }

        if (IsFabBank())
        {
            // Single premium (IPS2-S): contribution term is 1
            if (l_frequency.SelectedValue == "0")
            {
                txtcontributionTerm.Items.Add("1");
            }
            else
            {
                txtcontributionTerm.Items.Add(prem_no.Text);
            }
            txtcontributionTerm.Enabled = false;
            return;
        }

        txtcontributionTerm.Enabled = true;
        double q = Math.Ceiling(Convert.ToDouble(prem_no.Text) / 2);
        int p = (int)q;
        if (p < 5)
        {
            p = 5;
        }
        try
        {
            for (int t = p; t <= Convert.ToInt32(prem_no.Text); t++)
            {
                txtcontributionTerm.Items.Add(t.ToString());
            }
        }
        catch
        {
        }
    }

    private int GetFabContributionTermValue()
    {
        if (l_frequency.SelectedValue == "0")
        {
            return 1;
        }
        return Convert.ToInt32(prem_no.Text);
    }

    /// <summary>
    /// FAB rule: Idikhar Plus Secure sum cover fixed at 5,000 AED / 1,362 USD.
    /// </summary>
    private void ApplyFabFixedSumCover()
    {
        if (!IsFabBank())
        {
            return;
        }

        if (l_currency.Text == "USD")
        {
            sa.Text = "1,362";
        }
        else
        {
            sa.Text = "5,000";
        }
        sa.Enabled = false;
    }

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

    public int Agecalcu( DateTime dob)
    {
        var today = DateTime.Today;
        var ageyear = today.Year - dob.Year;
        int age = 0;

        try
        {
          
            // Go back to the year the person was born in case of a leap year
            if (dob.Date > today.AddYears(-ageyear))
            {
                age =  Convert.ToInt16( ageyear - 1);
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

        if ( (age >18) ||( age <74))
        {

            if (dob.Month ==today.Month)
            {
                if( dob.Day > today.Day)
                {
                    if((Convert.ToInt32(dob.Day) - Convert.ToInt32(today.Day)) < 5)

                    {
                        dob= dob.AddDays(-4);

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

                    if (dob.Month==12)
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


    protected void Page_Load(object sender, EventArgs e)
    {

        try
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

            lbl_uid.Text = Session["disb_uid"].ToString();





            if (IsPostBack == false)
            {
                mycon = new OleDbConnection(sqlconn);
                OleDbCommand cmd = new OleDbCommand();
                try
                {

                  
                   

                    string prod_sqry = "";
                    if (mycon.State == ConnectionState.Open)
                    {
                        mycon.Close();
                    }
                }
                catch { }

                OleDbDataReader prod_dr;
                String SqlQuery = "";
                //salman 3 feb 2023

                //new
                string cconn1 = ConfigurationManager.ConnectionStrings["Microsoft_Jet_OLEDB"].ConnectionString;
                string cconn = cconn1 + physicalPath3 + " ";
                //old
                //string cconn = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + physicalPath3 + " ";

                try
                {
                    // Ensure TLS 1.2 is enabled
                    //System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
                    //ServicePointManager.Expect100Continue = true;
                    //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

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
                catch( Exception ex)
                {

                }


                try
                {
                    if (Session["disb_uid"].ToString().ToUpper() == "ADIB")
                    {
                        l_frequency.Items.Clear();
                        l_frequency.Items.Add(new ListItem("Yearly", "1"));
                        l_frequency.Items.Add(new ListItem("Half Yearly", "2"));
                        l_frequency.Items.Add(new ListItem("Quarterly", "4"));
                        l_frequency.Items.Add(new ListItem("Monthly", "12"));
                    }
                    if (Session["disb_uid"].ToString().ToUpper() == "FAB")
                    {
                        // Include Single for IPS2-S (fixed SA still enforced)
                        l_frequency.Items.Clear();
                        l_frequency.Items.Add(new ListItem("Yearly", "1"));
                        l_frequency.Items.Add(new ListItem("Half Yearly", "2"));
                        l_frequency.Items.Add(new ListItem("Quarterly", "4"));
                        l_frequency.Items.Add(new ListItem("Monthly", "12"));
                        l_frequency.Items.Add(new ListItem("Single", "0"));
                    }


                }
                catch
                {

                }


                if (IsPostBack == false)
                {

                    String str = "";
                    String redirstr = "";
                    //27 june 2024 salman 
                    str = "IdikharSecure_result.aspx?Pid=" + AesCryptoService.EncryptStringToBytes_Aes(lblplanid.Text);
                    redirstr = "javascript:void(window.open('" + str + "',null,'scrollbars=1,width=900,HEIGHT=650,left=300,top=50'));";
                    btn_generate.Attributes.Add("onclick", redirstr);
                }
                SqlQuery = "";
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
                   // Label1.Text = ex.ToString();

                }


               
                OleDbCommand prod_mCmmd = new OleDbCommand();

                ListItem item = new ListItem();
                int a = 0;

              
                ddl_plan_type.Focus();
                try
                {

                    OleDbConnection myconnection1 = new OleDbConnection();
                    myconnection1 = new OleDbConnection(cconn);
                    string prod_sqry;
                    prod_mCmmd = new OleDbCommand();


                    a = 0;

          





                    if (Session["Distributor"].ToString() == "1")
                    {
                        myconnection1.Open();
                        prod_sqry = "";
                        prod_sqry = "Select reg_nm,reg_nm from regional1  ";
                        prod_mCmmd = new OleDbCommand(prod_sqry, myconnection1);
                        prod_dr = prod_mCmmd.ExecuteReader();

                        while (prod_dr.Read())
                        {
                     DropCountry.Items.Add(new System.Web.UI.WebControls.ListItem(prod_dr[1].ToString(), prod_dr[0].ToString(), true));

                        }
                        prod_dr.Close();
                        prod_mCmmd.Cancel();
                        myconnection1.Close();
                       
                    }

                    else
                    {


                        myconnection1.Open();
                        prod_sqry = "";
                        prod_sqry = "Select reg_nm,reg_nm from regional where reg_id=0 ";
                        prod_mCmmd = new OleDbCommand(prod_sqry, myconnection1);
                        prod_dr = prod_mCmmd.ExecuteReader();


                        while (prod_dr.Read())
                        {
                      DropCountry.Items.Add(new System.Web.UI.WebControls.ListItem(prod_dr[1].ToString(), prod_dr[0].ToString(), true));
                     
                        }

                        prod_mCmmd.Cancel();
                        myconnection1.Close();
                       
                    }

                
                    lblerror.Visible = false;





                 
                    try
                    {


                        Session["Resident_Id"] = 0;                      
                        Session["Resident"] ="UAE";
                        Session["bln_Non_Resident"] = "0";

                    }
                    catch
                    {

                    }

                  
             

                    myconnection1.Open();
                    prod_sqry = "";
                    prod_sqry = "Select nationality_nm,nationality_nm from Nationality order by Nat_id ";
                    prod_mCmmd = new OleDbCommand(prod_sqry, myconnection1);
                    prod_dr = prod_mCmmd.ExecuteReader();
                    while (prod_dr.Read())
                    {
                        DropNationality.Items.Add(new ListItem(prod_dr[1].ToString(), prod_dr[0].ToString(), true));

                       
                        DropBirth.Items.Add(new ListItem(prod_dr[1].ToString(), prod_dr[0].ToString(), true));
                   
                    }
                    prod_mCmmd.Cancel();
                    myconnection1.Close();
                    lblerror.Visible = false;
                }
                catch
                {
                    lblerror.Text = "Error Reported! ";
                    lblerror.Visible = true;
                }

                if (l_currency.Text == "USD")
                {

                    sa.Text = "1,362";

                    if (Convert.ToInt32(l_frequency.SelectedValue) == 1)
                    {
                        txtcontribution.Text = "3,300";
                    }
                    else if (Convert.ToInt32(l_frequency.SelectedValue) == 2)
                    {
                        txtcontribution.Text = "1,650";
                    }
                    else if (Convert.ToInt32(l_frequency.SelectedValue) == 4)
                    {
                        txtcontribution.Text = "825";
                    }
                    else if (Convert.ToInt32(l_frequency.SelectedValue) == 12)
                    {
                        txtcontribution.Text = "275";
                    }
                }

                else if (l_currency.Text == "AED")
                {

                    sa.Text = "5,000";
                    if (Convert.ToInt32(l_frequency.SelectedValue) == 1)
                    {
                        txtcontribution.Text = "12,000";
                    }
                    else if (Convert.ToInt32(l_frequency.SelectedValue) == 2)
                    {
                        txtcontribution.Text = "6,000";
                    }
                    else if (Convert.ToInt32(l_frequency.SelectedValue) == 4)
                    {
                         txtcontribution.Text = "3,000";
                    }
                    else if (Convert.ToInt32(l_frequency.SelectedValue) == 12)
                    {
                         txtcontribution.Text = "1,000";
                    }
                }

                // FAB: fixed SA + contribution term = plan term
                ApplyFabFixedSumCover();
                BindContributionTermOptions();
               


            }




        }

        catch(Exception ex) { }


        try
        {
            if (((Convert.ToDouble(sa.Text)) == 5000 && (l_currency.Text == "AED")) || ((Convert.ToDouble(sa.Text) == 1362) && (l_currency.Text == "USD")))
            {
                cb_ad.Enabled = false;
                cb_ci.Enabled = false;
                cb_fib.Enabled = false;
                cb_adb.Enabled = false;
                cb_wp.Enabled = false;
                cb_hdb.Enabled = false;
                cb_ptd.Enabled = false;

                cb_ad.Checked = false;
                cb_ci.Checked = false;
                cb_fib.Checked = false;
                cb_adb.Checked = false;
                cb_wp.Checked = false;
                cb_hdb.Checked = false;
                cb_ptd.Checked = false;
            }
            else
            {
                cb_ad.Enabled = true;
                cb_ci.Enabled = true;
                cb_fib.Enabled = true;
                cb_adb.Enabled = true;
                cb_wp.Enabled = true;
                cb_hdb.Enabled = true;
                cb_ptd.Enabled = true;

            }
        }
        catch (Exception ex)
        { }

      

        DateTime tnow = DateTime.Now;
        ArrayList AlYear = new ArrayList();
        Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
        int i;
        ArrayList AlMonth = new ArrayList();
        if (!this.IsPostBack)
        {
			int cyear = Convert.ToInt16(DateTime.Now.Year - 82);
            int Eyear = Convert.ToInt16(DateTime.Now.Year - 17);
			//new code 1 May 2024
            for (i = cyear; i <= Eyear; i++)
                 AlYear.Add(i);
			
			
            /*for (i = 1942; i <= 2006; i++)
                AlYear.Add(i); */
          //1 May 2024 Salman
            // for (i = 1942; i <= 2004; i++)
                // AlYear.Add(i);
          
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
                DropMonth.SelectedValue = "1";
                year = Int32.Parse(DropYear.SelectedValue);
                month = DateTime.ParseExact(DropMonth.SelectedValue, "MMM", CultureInfo.InvariantCulture).Month;
                BindDays(year, month);
                DropDay.SelectedValue = "1";
                day = Int32.Parse(DropDay.SelectedValue);
                Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
                string Bdate = month + "/" + day + "/" + year;
               // ag_cust.Text = Convert.ToString(db_func.Cal_age(Convert.ToDateTime(Bdate, CultureInfo.InvariantCulture))-1);

                ag_cust.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate, CultureInfo.InvariantCulture)) );

                
            }
            catch
            {
                BindDays(year, month);
                DropDay.SelectedValue = "1";
                day = Int32.Parse(DropDay.SelectedValue);
                string Bdate = month + "/" + day + "/" + year;
                // ag_cust.Text = Convert.ToString(db_func.Cal_age(Convert.ToDateTime(Bdate, CultureInfo.InvariantCulture))-1);

                ag_cust.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate, CultureInfo.InvariantCulture)));
            }



        }

     
    }
    protected void txt_name_TextChanged(object sender, EventArgs e)
    {

        if( txt_name.Text == "" )
        {
            btn_generate.Enabled = false;
        }            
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

            if (txt_name.Text == "")
            {
                btn_generate.Enabled = false;
                lblerror.Text = "Name cannot be blank";
            }
            else
            {
                btn_generate.Enabled = true;
            }
        }
        catch (Exception ex)
        {

        }
        common();
    }
    protected void txt_dob_TextChanged(object sender, EventArgs e)
    {
       
    }
    protected void btn_generate_Click(object sender, EventArgs e)
    {
        try
        {

       
        if (rbl_gender.Items[0].Selected == true)
        {
            gender = "Male";
        }
        else if (rbl_gender.Items[1].Selected == true)
        {
            gender = "Female";
        }

        if (rbl_Smoker.Items[0].Selected == true)
        {
            smoker = "Yes";
        }
        else if (rbl_Smoker.Items[1].Selected == true)
        {
            smoker = "No";
        }
        lblerror.Visible = false;
        Panel1.Enabled = false;
        btn_generate.Enabled = false;
        btn_recall.Enabled = true;
        }
        catch
        {

        }

    }
    protected void ddl_currency_SelectedIndexChanged(object sender, EventArgs e)
    {
        clear();

      
     
            if (l_currency.Text == "USD")
            {
                sa.Text = "100,000";
            }
            else
            {
                sa.Text = "350,000";
            }

       
        

        try
        {
            v_curr = l_currency.SelectedValue;
            if( l_currency.Text == "USD" )
            {
                sa.Text = "1,362";
                if( l_frequency.SelectedValue == "1" )
                {
                    txtcontribution.Text = "3,300";
                }
                else if( l_frequency.SelectedValue == "2" )
                {
                    txtcontribution.Text = "1,650";
                }
                else if( l_frequency.SelectedValue == "4" )
                {
                    txtcontribution.Text = "825";
                }
                else if( l_frequency.SelectedValue == "12" )
                {
                    txtcontribution.Text = "275";
                }

                else if (l_frequency.SelectedValue == "0")
                {
                    txtcontribution.Text = "2,7500";
                }

            }
            else if( l_currency.Text == "AED" )
            {
                sa.Text = "5,000";

                if( l_frequency.SelectedValue == "1" )
                {
                    txtcontribution.Text = "12,000";
                }
                else if( l_frequency.SelectedValue == "2" )
                {
                    txtcontribution.Text = "6,000";
                }
                else if( l_frequency.SelectedValue == "4" )
                {
                     txtcontribution.Text = "3,000";
                }
                else if( l_frequency.SelectedValue == "12" )
                {
                     txtcontribution.Text = "1,000";
                }
                else if (l_frequency.SelectedValue == "0")
                {
                    txtcontribution.Text = "100,000";
                }

            }

            ApplyFabFixedSumCover();


            sa.Focus();
        }
        catch(Exception ex)
        {

        }

        try
        {
            v_curr = l_currency.SelectedValue;
            cb_wp.Focus();
            Hcb_sa.Items.Clear();

            if (l_currency.Text == "USD")
            {
                Hcb_sa.Items.Add("150");
                Hcb_sa.Items.Add("300");
            }
            else
            {
                Hcb_sa.Items.Add("500");
                Hcb_sa.Items.Add("1000");
            }

            if (l_currency.Text == "USD")
            {
                if (cb_ci.Checked == true)
                {
                    ci_sa.Text = "6810";
                }

                if (cb_ptd.Checked == true)
                {
                    ptd_sa.Text = "15000";
                }

                if (cb_ad.Checked == true)
                {
                    ad_sa.Text = "15000";
                }

                if (cb_adb.Checked == true)
                {
                    adp_sa.Text = "15000";
                }

                if (cb_fib.Checked == true)
                {
                    fib_sa.Text = "300";
                }
            }
            else
            {
                if (cb_ci.Checked == true)
                {
                    ci_sa.Text = "25000";
                }

                if (cb_ptd.Checked == true)
                {
                    ptd_sa.Text = "50000";
                }

                if (cb_ad.Checked == true)
                {
                    ad_sa.Text = "50000";
                }

                if (cb_adb.Checked == true)
                {
                    adp_sa.Text = "50000";
                }


                if (cb_fib.Checked == true)
                {
                    fib_sa.Text = "1000";
                }

            }


             if (l_currency.Text == "USD")
                {

                    sa.Text = "1,362";

                    if (Convert.ToInt32(l_frequency.SelectedValue) == 1)
                    {
                        txtcontribution.Text = "3,300";
                    }
                    else if (Convert.ToInt32(l_frequency.SelectedValue) == 2)
                    {
                        txtcontribution.Text = "1,650";
                    }
                    else if (Convert.ToInt32(l_frequency.SelectedValue) == 4)
                    {
                        txtcontribution.Text = "825";
                    }
                    else if (Convert.ToInt32(l_frequency.SelectedValue) == 12)
                    {
                        txtcontribution.Text = "275";
                    }
                    else if (Convert.ToInt32(l_frequency.SelectedValue) == 0)
                    {
                        txtcontribution.Text = "27,500";
                        
                    }
                }

                else if (l_currency.Text == "AED")
                {

                    sa.Text = "5,000";
                    if (Convert.ToInt32(l_frequency.SelectedValue) == 1)
                    {
                        txtcontribution.Text = "12,000";
                    }
                    else if (Convert.ToInt32(l_frequency.SelectedValue) == 2)
                    {
                        txtcontribution.Text = "6,000";
                    }
                    else if (Convert.ToInt32(l_frequency.SelectedValue) == 4)
                    {
                         txtcontribution.Text = "3,000";
                    }
                    else if (Convert.ToInt32(l_frequency.SelectedValue) == 12)
                    {
                         txtcontribution.Text = "1,000";
                    }

                    else if (Convert.ToInt32(l_frequency.SelectedValue) == 0)
                    {
                        txtcontribution.Text = "100,000";
                      
                    }
                }
            Hcb_sa.SelectedIndex = 0;
            sa.Focus();
        }
        catch (Exception ex)
        {

        }

        try
        {
            if ((Convert.ToDouble(sa.Text) == 5000 && l_currency.Text == "AED") || (Convert.ToDouble(sa.Text) == 1362 && l_currency.Text == "USD"))
            {
                cb_ad.Enabled = false;
                cb_ci.Enabled = false;
                cb_fib.Enabled = false;
                cb_adb.Enabled = false;
                cb_wp.Enabled = false;
                cb_hdb.Enabled = false;
                cb_ptd.Enabled = false;

                cb_ad.Checked = false;
                cb_ci.Checked = false;
                cb_fib.Checked = false;
                cb_adb.Checked = false;
                cb_wp.Checked = false;
                cb_hdb.Checked = false;
                cb_ptd.Checked = false;
            }
            else
            {
                cb_ad.Enabled = true;
                cb_ci.Enabled = true;
                cb_fib.Enabled = true;
                cb_adb.Enabled = true;
                cb_wp.Enabled = true;
                cb_hdb.Enabled = true;
                cb_ptd.Enabled = true;
            }
        }
        catch (Exception ex)
        {

        }


        try
        {
            if (l_currency.Text == "USD")
            {
                if (cb_ci.Checked == true)
                {
                    ci_sa.Text = "6810";
                    txt_cic_min_amt.Text = "6810";
                    txt_cic_max_amt.Text = sa.Text;

                    if (Convert.ToDouble(ci_sa.Text) > 0)
                    {
                        ci_sa.Text = Convert.ToDouble(Convert.ToDouble(ci_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
                    }

                }

                if (cb_ptd.Checked == true)
                {
                    ptd_sa.Text = "15000";
                    txt_tpd_min_amt.Text = "15000";
                    txt_tpd_max_amt.Text = sa.Text;

                    if (Convert.ToDouble(ptd_sa.Text) > 0)
                    {
                        ptd_sa.Text = Convert.ToDouble(Convert.ToDouble(ptd_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
                    }

                }
                if (cb_ad.Checked == true)
                {
                    ad_sa.Text = "15000";
                    txt_ad_min_amt.Text = "15000";
                    txt_ad_max_amt.Text = sa.Text;

                    if (Convert.ToDouble(ad_sa.Text) > 0)
                    {
                        ad_sa.Text = Convert.ToDouble(Convert.ToDouble(ad_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
                    }

                }

                if (cb_adb.Checked == true)
                {
                    adp_sa.Text = "15000";
                    txt_adb_max_amt.Text = sa.Text;
                    txt_adb_min_amt.Text = "15000";

                    if (Convert.ToDouble(adp_sa.Text) > 0)
                    {
                        adp_sa.Text = Convert.ToDouble(Convert.ToDouble(adp_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
                    }

                }
                if (cb_fib.Checked == true)
                {
                    fib_sa.Text = "300";
                    txt_fib_min_amt.Text = "300";

                    if (Convert.ToDouble(fib_sa.Text) > 0)
                    {
                        fib_sa.Text = Convert.ToDouble(Convert.ToDouble(fib_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
                    }

                }

                if (cb_hdb.Checked == true)
                {
                    txt_hcb_min_amt.Text = "150";
                    txt_hcb_max_amt.Text = "300";

                    if (Convert.ToDouble(Hcb_sa.Text) > 0)
                    {
                        Hcb_sa.Text = Convert.ToDouble(Convert.ToDouble(Hcb_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
                    }

                }
            }
            else
            {
                if (cb_ci.Checked == true)
                {
                    ci_sa.Text = "25000";
                    txt_cic_min_amt.Text = "25000";

                    txt_cic_max_amt.Text = sa.Text;

                    if (Convert.ToDouble(ci_sa.Text) > 0)
                    {
                        ci_sa.Text = Convert.ToDouble(Convert.ToDouble(ci_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
                    }
                }

                if (cb_ptd.Checked == true)
                {
                    ptd_sa.Text = "50000";
                    txt_tpd_min_amt.Text = "50000";
                    txt_tpd_max_amt.Text = sa.Text;

                    if (Convert.ToDouble(ptd_sa.Text) > 0)
                    {
                        ptd_sa.Text = Convert.ToDouble(Convert.ToDouble(ptd_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
                    }

                }

                if (cb_ad.Checked == true)
                {
                    ad_sa.Text = "50000";
                    txt_ad_min_amt.Text = "50000";
                    txt_ad_max_amt.Text = sa.Text;


                    if (Convert.ToDouble(ad_sa.Text) > 0)
                    {
                        ad_sa.Text = Convert.ToDouble(Convert.ToDouble(ad_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
                    }

                }

                if (cb_adb.Checked == true)
                {
                    adp_sa.Text = "50000";
                    txt_adb_min_amt.Text = "50000";
                    txt_adb_max_amt.Text = sa.Text;

                    if (Convert.ToDouble(adp_sa.Text) > 0)
                    {
                        adp_sa.Text = Convert.ToDouble(Convert.ToDouble(adp_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
                    }

                }

                if (cb_fib.Checked == true)
                {
                    fib_sa.Text = "1000";
                    txt_fib_min_amt.Text = "1000";

                    if (Convert.ToDouble(fib_sa.Text) > 0)
                    {
                        fib_sa.Text = Convert.ToDouble(Convert.ToDouble(fib_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
                    }

                }


                if (cb_hdb.Checked == true)
                {
                    if (Convert.ToDouble(Hcb_sa.Text) > 0)
                    {
                        Hcb_sa.Text = Convert.ToDouble(Convert.ToDouble(Hcb_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
                    }

                }


            }

        }
        catch (Exception ex)
        {

        }




        try
        {
            if (Convert.ToDouble(txt_tpd_min_amt.Text) > 0)
            {
                txt_tpd_min_amt.Text = Convert.ToDouble(Convert.ToDouble(txt_tpd_min_amt.Text.Replace(",", string.Empty))).ToString("#,##0");
            }

            if (Convert.ToDouble(txt_tpd_max_amt.Text) > 0)
            {
                txt_tpd_max_amt.Text = Convert.ToDouble(Convert.ToDouble(txt_tpd_min_amt.Text.Replace(",", string.Empty))).ToString("#,##0");
            }

            if (Convert.ToDouble(txt_cic_min_amt.Text) > 0)
            {
                txt_cic_min_amt.Text = Convert.ToDouble(Convert.ToDouble(txt_cic_min_amt.Text.Replace(",", string.Empty))).ToString("#,##0");
            }

            try
            {
                if (Convert.ToDouble(txt_cic_max_amt.Text) > 0)
                {
                    txt_cic_max_amt.Text = Convert.ToDouble(Convert.ToDouble(txt_cic_max_amt.Text.Replace(",", string.Empty))).ToString("#,##0");
                }

            }
            catch (Exception ex)
            {

            }

            if (Convert.ToDouble(txt_adb_min_amt.Text) > 0)
            {
                txt_adb_min_amt.Text = Convert.ToDouble(Convert.ToDouble(txt_adb_min_amt.Text.Replace(",", string.Empty))).ToString("#,##0");
            }

            if (Convert.ToDouble(txt_adb_max_amt.Text) > 0)
            {
                txt_adb_max_amt.Text = Convert.ToDouble(Convert.ToDouble(txt_adb_max_amt.Text.Replace(",", string.Empty))).ToString("#,##0");
            }

            if (Convert.ToDouble(txt_ad_min_amt.Text) > 0)
            {
                txt_ad_min_amt.Text = Convert.ToDouble(Convert.ToDouble(txt_ad_min_amt.Text.Replace(",", string.Empty))).ToString("#,##0");
            }

            if (Convert.ToDouble(txt_ad_max_amt.Text) > 0)
            {
                txt_ad_max_amt.Text = Convert.ToDouble(Convert.ToDouble(txt_ad_max_amt.Text.Replace(",", string.Empty))).ToString("#,##0");
            }

        }
        catch (Exception ex)
        {

        }


       



        
        common();
    }
    protected void ddl_freq_SelectedIndexChanged(object sender, EventArgs e)
    {


        int i = 0;
        ArrayList term = new ArrayList();
        if (l_frequency.SelectedValue == "0")
        {
      
            term.Add(5);
    
        }

        else
        {
            for (i = 5; i <= 20; i++)
            {
                term.Add(i);
            }
        }
        prem_no.Items.Clear();
        prem_no.DataSource = term;
        prem_no.DataBind();


        BindContributionTermOptions();

        try
        {
            clear();
            if (l_currency.Text == "USD")
            {

                sa.Text = "1,362";

                if (Convert.ToInt32(l_frequency.SelectedValue) == 1)
                {
                    txtcontribution.Text = "3,300";
                }
                else if (Convert.ToInt32(l_frequency.SelectedValue) == 2)
                {
                    txtcontribution.Text = "1,650";
                }
                else if (Convert.ToInt32(l_frequency.SelectedValue) == 4)
                {
                    txtcontribution.Text = "825";
                }
                else if (Convert.ToInt32(l_frequency.SelectedValue) == 12)
                {
                    txtcontribution.Text = "275";
                }
                else if (Convert.ToInt32(l_frequency.SelectedValue) == 0)
                {
                    txtcontribution.Text = "27,500";
                
                }
            }

            else if (l_currency.Text == "AED")
            {

                sa.Text = "5,000";
                if (Convert.ToInt32(l_frequency.SelectedValue) == 1)
                {
                    txtcontribution.Text = "12,000";
                }
                else if (Convert.ToInt32(l_frequency.SelectedValue) == 2)
                {
                    txtcontribution.Text = "6,000";
                }
                else if (Convert.ToInt32(l_frequency.SelectedValue) == 4)
                {
                     txtcontribution.Text = "3,000";
                }
                else if (Convert.ToInt32(l_frequency.SelectedValue) == 12)
                {
                     txtcontribution.Text = "1,000";
                }
                else if (Convert.ToInt32(l_frequency.SelectedValue) == 0)
                {
                    txtcontribution.Text = "100,000";
              
                }
            }

            ApplyFabFixedSumCover();

            txtcontribution.Text = Convert.ToDouble(Convert.ToDouble(txtcontribution.Text.Replace(",", string.Empty))).ToString("#,##0");



            sa.Focus();
        }
        catch (Exception ex)
        {

        }


        if (!string.IsNullOrEmpty(sa.Text))
        {


            if ((Convert.ToInt32(sa.Text.Replace(",", string.Empty)) == 5000 && l_currency.Text == "AED") || (Convert.ToInt64(sa.Text.Replace(",", string.Empty)) == 1362 && l_currency.Text == "USD"))
            {
                cb_ad.Enabled = false;
                cb_ci.Enabled = false;
                cb_fib.Enabled = false;
                cb_adb.Enabled = false;
                cb_wp.Enabled = false;
                cb_hdb.Enabled = false;
                cb_ptd.Enabled = false;

                cb_ad.Checked = false;
                cb_ci.Checked = false;
                cb_fib.Checked = false;
                cb_adb.Checked = false;
                cb_wp.Checked = false;
                cb_hdb.Checked = false;
                cb_ptd.Checked = false;
            }
            else
            {
                cb_ad.Enabled = true;
                cb_ci.Enabled = true;
                cb_fib.Enabled = true;
                cb_adb.Enabled = true;
                cb_wp.Enabled = true;
                cb_hdb.Enabled = true;
                cb_ptd.Enabled = true;

            }
        }

        if (Convert.ToInt32(l_frequency.SelectedValue) == 0)
        {
            cb_ad.Enabled = false;
            cb_ci.Enabled = false;
            cb_fib.Enabled = false;
            cb_adb.Enabled = false;
            cb_wp.Enabled = false;
            cb_hdb.Enabled = false;
            cb_ptd.Enabled = false;

            cb_ad.Checked = false;
            cb_ci.Checked = false;
            cb_fib.Checked = false;
            cb_adb.Checked = false;
            cb_wp.Checked = false;
            cb_hdb.Checked = false;
            cb_ptd.Checked = false;

            // Single premium: contribution term = 1 (IPS2-S); FAB also uses helper
            BindContributionTermOptions();
            if (!IsFabBank())
            {
                txtcontributionTerm.Items.Clear();
                txtcontributionTerm.Items.Add("1");
            }



        }
        
        common();
    }
    protected void txtcontribution_TextChanged(object sender, EventArgs e)
    {
        clear();

        try
        {
            if (l_currency.Text == "USD")
            {

                sa.Text = "1,362";
            }

            else
            {
                sa.Text = "5,000";
            }

        }
        catch
        {

        }
        try
        {
            if (txtcontribution.Text != "")
            {


                sa.Text = sa.Text.Replace(",", string.Empty);

                txtcontribution.Text = txtcontribution.Text.Replace(",", string.Empty);
                if (l_currency.Text == "USD")
                {

                    if (Convert.ToInt32(l_frequency.SelectedValue) == 1)
                    {
                        if (Convert.ToInt64(txtcontribution.Text) < 3300)
                        {
                            lblerror.Text = "Minimum Contribution is 3,300 USD - Idikhar Plus - Secure  Information";
                            txtcontribution.Text = "3,300";
                            return;
                        }

                    }
                    else if (Convert.ToInt32(l_frequency.SelectedValue) == 2)
                    {
                        if (Convert.ToInt64(txtcontribution.Text) < 1650)
                        {
                            lblerror.Text = "Minimum Contribution is 1,650 USD -  Idikhar Plus - Secure  Information";
                            txtcontribution.Text = "1,650";
                            return;
                        }
                    }

                    else if (Convert.ToInt32(l_frequency.SelectedValue) == 4)
                    {
                        if (Convert.ToInt64(txtcontribution.Text) < 825)
                        {
                            lblerror.Text = "Minimum Contribution is 825 USD -  Idikhar Plus - Secure Information";
                            txtcontribution.Text = "825";
                            return;
                        }
                    }
                    else if (Convert.ToInt32(l_frequency.SelectedValue) == 12)
                    {
                        if (Convert.ToInt64(txtcontribution.Text) < 275)
                        {
                            lblerror.Text = "Minimum Contribution is 275 USD  - Idikhar Plus - Secure Information";
                            txtcontribution.Text = "275";
                            return;
                        }
                    }

                    else if (Convert.ToInt32(l_frequency.SelectedValue) == 0)
                    {
                        if (Convert.ToInt64(txtcontribution.Text) < 27500)
                        {
                            lblerror.Text = "Minimum Contribution is 27,500 USD  - Idikhar Plus - Secure Information";
                            txtcontribution.Text = "27,500";
                            return;
                        }
                    }

                }

                else if (l_currency.Text == "AED")
                {



                    if (Convert.ToInt32(l_frequency.SelectedValue) == 1)
                    {
                        if (Convert.ToInt64(txtcontribution.Text) < 12000)
                        {
                            lblerror.Text = "Minimum Contribution is 12,000 AED  -  Idikhar Plus - Secure Information";
                            txtcontribution.Text = "12,000";
                            return;
                        }
                    }
                    else if (Convert.ToInt32(l_frequency.SelectedValue) == 2)
                    {
                        if (Convert.ToInt64(txtcontribution.Text) < 6000)
                        {
                            lblerror.Text = "Minimum Contribution is 6,000 AED  -  Idikhar Plus - Secure Information";
                            txtcontribution.Text = "6,000";
                            return;
                        }
                    }

                    else if (Convert.ToInt32(l_frequency.SelectedValue) == 4)
                    {
                        if (Convert.ToInt64(txtcontribution.Text) < 3000)
                        {
                            lblerror.Text = "Minimum Contribution is 3,000 AED - Idikhar Plus - Secure Information";
                            txtcontribution.Text = "3,000";
                            return;
                        }
                    }
                    else if (Convert.ToInt32(l_frequency.SelectedValue) == 12)
                    {
                        if (Convert.ToInt64(txtcontribution.Text) < 1000)
                        {
                            lblerror.Text = "Minimum Contribution is 1,000 AED  - Idikhar Plus - Secure Information";
                            txtcontribution.Text = "1,000";
                            return;
                        }
                    }
                    else if (Convert.ToInt32(l_frequency.SelectedValue) == 0)
                    {
                        if (Convert.ToInt64(txtcontribution.Text) < 100000)
                        {
                            lblerror.Text = "Minimum Contribution is 100,000 AED  - Idikhar Plus - Secure Information";
                            txtcontribution.Text = "100,000";
                            return;
                        }
                    }

                }





                if (sa.Text != "")
                {

                    if (Convert.ToInt64(txtcontribution.Text) > 0 && Convert.ToInt64(sa.Text) > 0 && Convert.ToInt32(prem_no.Text) > 0 && Convert.ToInt32(l_frequency.SelectedValue) > 0)
                    {

                        if ((l_currency.Text == "AED") && Convert.ToInt64(sa.Text) != 5000 && Convert.ToInt64(sa.Text) < 50000)
                        {
                            lblerror.Text = "Sum Covered Amount should be AED 5000  or More than  AED 50,000 - Idikhar Plus - Secure Information";
                            sa.Text = "5,000";
                            return;
                        }
                        else if ((l_currency.Text == "USD") && Convert.ToInt64(sa.Text) != 1362 && Convert.ToInt64(sa.Text) < 13620)
                        {
                            lblerror.Text = "Sum Covered Amount should be USD 1,362  or More than  AED 13,620 - Idikhar Plus - Secure Information";
                            sa.Text = "1,362";
                            return;
                        }

                        if (Convert.ToInt32(ag_cust.Text) >= 60)
                        {

                            if (Convert.ToInt64(txtcontribution.Text) * 5 * 1 * Convert.ToInt32(l_frequency.SelectedValue) < Convert.ToInt64(sa.Text))
                            {
                                if (l_currency.Text == "USD")
                                {
                                    sa.Text = Math.Max(Convert.ToInt64(txtcontribution.Text) * 5 * 1 * Convert.ToInt32(l_frequency.SelectedValue), 13620).ToString();

                                }

                                else if (l_currency.Text == "AED")
                                {
                                    sa.Text = Math.Max(Convert.ToInt64(txtcontribution.Text) *5 * 1 * Convert.ToInt32(l_frequency.SelectedValue), 50000).ToString();
                                }
                                lblerror.Text = "Maximum Sum Covered is " + sa.Text + "" + l_currency.Text + "Idikhar Plus - Secure Information";

                            }

                            if ((Convert.ToDouble(sa.Text) > 500000) && (Convert.ToString(l_currency.Text) == "USD") && ((Convert.ToInt16(Session["Resident_Id"]) == 1) || (Convert.ToInt16(Session["Resident_Id"]) == 2)))
                            {

                                sa.Text = "500,000";
                                lblerror.Text = "Maximum Sum Covered is " + sa.Text + "" + l_currency.Text + "Idikhar Plus - Secure Information";
                            }
                            else if ((Convert.ToDouble(sa.Text) > 1362) && (Convert.ToString(l_currency.Text) == "USD") && ((Convert.ToInt16(Session["Resident_Id"]) ==5) ))
                            {

                                sa.Text = "1362";
                                lblerror.Text = "Maximum Sum Covered is " + sa.Text + "" + l_currency.Text + "Idikhar Plus - Secure Information";
                            }


                            else if ((Convert.ToDouble(sa.Text) > 5000) && (Convert.ToString(l_currency.Text) == "AED") && ((Convert.ToInt16(Session["Resident_Id"]) == 5)))
                            {

                                sa.Text = "5000";
                                lblerror.Text = "Maximum Sum Covered is " + sa.Text + "" + l_currency.Text + "Idikhar Plus - Secure Information";
                            }
                            else if ((Convert.ToDouble(sa.Text) > 1835500) && (Convert.ToString(l_currency.Text) == "AED") && ((Convert.ToInt16(Session["Resident_Id"]) == 1) || (Convert.ToInt16(Session["Resident_Id"]) == 2)))
                            {

                                sa.Text = "1,835,500";
                                lblerror.Text = "Maximum Sum Covered is " + sa.Text + "" + l_currency.Text + "Idikhar Plus - Secure Information";
                            }

                            else if ((Convert.ToDouble(sa.Text) > 1000000) && (Convert.ToString(l_currency.Text) == "USD") && (Convert.ToInt16(Session["Resident_Id"]) == 3))
                            {

                                sa.Text = "1,000,000";
                                lblerror.Text = "Maximum Sum Covered is " + sa.Text + "" + l_currency.Text + "Idikhar Plus - Secure Information";
                            }

                            else if ((Convert.ToDouble(sa.Text) > 3671000) && (Convert.ToString(l_currency.Text) == "AED") && (Convert.ToInt16(Session["Resident_Id"]) == 3))
                            {

                                sa.Text = "3,671,000";
                                lblerror.Text = "Maximum Sum Covered is " + sa.Text + "" + l_currency.Text + "Idikhar Plus - Secure Information";
                            }

                        }
                        else
                        {
                            if ((Convert.ToDouble(sa.Text) > 500000) && (Convert.ToString(l_currency.Text) == "USD") && ((Convert.ToInt16(Session["Resident_Id"]) == 1) || (Convert.ToInt16(Session["Resident_Id"]) == 2)))
                            {

                                sa.Text = "500,000";
                                lblerror.Text = "Maximum Sum Covered is " + sa.Text + "" + l_currency.Text + "Idikhar Plus - Secure Information";
                            }
                            else if ((Convert.ToDouble(sa.Text) > 1835500) && (Convert.ToString(l_currency.Text) == "AED") && ((Convert.ToInt16(Session["Resident_Id"]) == 1) || (Convert.ToInt16(Session["Resident_Id"]) == 2)))
                            {

                                sa.Text = "1,835,500";
                                lblerror.Text = "Maximum Sum Covered is " + sa.Text + "" + l_currency.Text + "Idikhar Plus - Secure Information";
                            }


                            else if ((Convert.ToDouble(sa.Text) > 1362) && (Convert.ToString(l_currency.Text) == "USD") && ((Convert.ToInt16(Session["Resident_Id"]) == 5)))
                            {

                                sa.Text = "1362";
                                lblerror.Text = "Maximum Sum Covered is " + sa.Text + "" + l_currency.Text + "Idikhar Plus - Secure Information";
                            }


                            else if ((Convert.ToDouble(sa.Text) > 5000) && (Convert.ToString(l_currency.Text) == "AED") && ((Convert.ToInt16(Session["Resident_Id"]) == 5)))
                            {

                                sa.Text = "5000";
                                lblerror.Text = "Maximum Sum Covered is " + sa.Text + "" + l_currency.Text + "Idikhar Plus - Secure Information";
                            }


                            else if ((Convert.ToDouble(sa.Text) > 1000000) && (Convert.ToString(l_currency.Text) == "USD") && (Convert.ToInt16(Session["Resident_Id"]) == 3))
                            {

                                sa.Text = "1,000,000";
                                lblerror.Text = "Maximum Sum Covered is " + sa.Text + "" + l_currency.Text + "Idikhar Plus - Secure  Information";
                            }

                            else if ((Convert.ToDouble(sa.Text) > 3671000) && (Convert.ToString(l_currency.Text) == "AED") && (Convert.ToInt16(Session["Resident_Id"]) == 3))
                            {

                                sa.Text = "3,671,000";
                                lblerror.Text = "Maximum Sum Covered is " + sa.Text + "" + l_currency.Text + "Idikhar Plus - Secure  Information";
                            }


                            else if ((Convert.ToInt32(l_frequency.SelectedValue) * 1 * 5 * Convert.ToInt64(txtcontribution.Text)) < Convert.ToInt64(sa.Text))
                            {
                                sa.Text = Convert.ToString(Convert.ToInt64(txtcontribution.Text) * 5 * 1 * Convert.ToInt32(l_frequency.SelectedValue));
                                lblerror.Text = "Maximum Sum Covered is " + sa.Text + "" + l_currency.Text + "Idikhar Plus - Secure  Information";

                            }

                        }



                    }

                    else
                    {
                        if ((Convert.ToDouble(sa.Text) > 0) && (Convert.ToDouble(txtcontribution.Text) > 0) && (Convert.ToInt32(prem_no.Text) > 0) && (Convert.ToInt32(l_frequency.SelectedValue)) == 0)
                        {

                          

                                if (((Convert.ToDouble(txtcontribution.Text)) * 1 * 1 * 1) < Convert.ToDouble(sa.Text))
                                {
                                    sa.Text = Convert.ToString((Convert.ToDouble(txtcontribution.Text)) *1 * 1 * 1);
                                }
                          

                        }
                    }
                }


                txtcontribution.Text = Convert.ToDouble(Convert.ToDouble(txtcontribution.Text.Replace(",", string.Empty))).ToString("#,##0");






            }

            else
            {


                if (l_currency.Text == "USD")
                {

                    sa.Text = "1,362";

                    if (Convert.ToInt32(l_frequency.SelectedValue) == 1)
                    {
                        txtcontribution.Text = "3,300";
                    }
                    else if (Convert.ToInt32(l_frequency.SelectedValue) == 2)
                    {
                        txtcontribution.Text = "1,650";
                    }
                    else if (Convert.ToInt32(l_frequency.SelectedValue) == 4)
                    {
                        txtcontribution.Text = "825";
                    }
                    else if (Convert.ToInt32(l_frequency.SelectedValue) == 12)
                    {
                        txtcontribution.Text = "275";
                    }
                    else if (Convert.ToInt32(l_frequency.SelectedValue) == 0)
                    {
                        txtcontribution.Text = "27,500";
                        
                    }
                }

                else if (l_currency.Text == "AED")
                {

                    sa.Text = "5,000";
                    if (Convert.ToInt32(l_frequency.SelectedValue) == 1)
                    {
                        txtcontribution.Text = "12,000";
                    }
                    else if (Convert.ToInt32(l_frequency.SelectedValue) == 2)
                    {
                        txtcontribution.Text = "6,000";
                    }
                    else if (Convert.ToInt32(l_frequency.SelectedValue) == 4)
                    {
                         txtcontribution.Text = "3,000";
                    }
                    else if (Convert.ToInt32(l_frequency.SelectedValue) == 12)
                    {
                         txtcontribution.Text = "1,000";
                    }

                    else if (Convert.ToInt32(l_frequency.SelectedValue) == 0)
                    {
                        txtcontribution.Text = "100,000";
                      
                    }
                }


            }





            try
            {
                if (((Convert.ToDouble(sa.Text)) == 5000 && (l_currency.Text == "AED")) || ((Convert.ToDouble(sa.Text) == 1362) && (l_currency.Text == "USD")))
                {
                    cb_ad.Enabled = false;
                    cb_ci.Enabled = false;
                    cb_fib.Enabled = false;
                    cb_adb.Enabled = false;
                    cb_wp.Enabled = false;
                    cb_hdb.Enabled = false;
                    cb_ptd.Enabled = false;

                    cb_ad.Checked = false;
                    cb_ci.Checked = false;
                    cb_fib.Checked = false;
                    cb_adb.Checked = false;
                    cb_wp.Checked = false;
                    cb_hdb.Checked = false;
                    cb_ptd.Checked = false;
                }
                else
                {



                    if ((Convert.ToInt16(Session["Resident_Id"]) == 0) || (Convert.ToInt16(Session["Resident_Id"]) == 4))
                    {
                        cb_ci.Enabled = true;
                        cb_fib.Enabled = true;
                        cb_wp.Enabled = true;
                        cb_hdb.Enabled = true;
                        cb_adb.Enabled = true;
                        cb_ad.Enabled = true;
                        cb_ptd.Enabled = true;

                    }
                    else
                    {


                        cb_ci.Checked = false;
                        ci_sa.Text = "";
                        cb_ci.Enabled = false;
                        cb_adb.Checked = false;
                        adp_sa.Text = "";
                        cb_adb.Enabled = false;
                        cb_ad.Checked = false;
                        ad_sa.Text = "";
                        cb_ad.Enabled = false;
                        cb_fib.Checked = false;
                        fib_sa.Text = "";
                        cb_fib.Enabled = false;
                        cb_wp.Enabled = false;
                        cb_hdb.Enabled = false;
                        cb_wp.Checked = false;
                        cb_hdb.Checked = false;
                        Benefits.ActiveTabIndex = 0;
                        Panel22.Visible = false;
                        txt_cic_term.Text = "";
                        txt_ad_term.Text = "";
                        txt_cic_max_amt.Text = "";
                        txt_cic_min_amt.Text = "";
                        Hcb_sa.Items.Clear();
                        txt_hcb_max_amt.Text = "";
                        txt_fib_min_amt.Text = "";
                        txt_fib_min_amt.Text = "";
                        cb_ptd.Enabled = true;
                    }





                }
            }
            catch (Exception ex)
            { }

        }

        catch
        {
        }

        try
     {
     
        }
        catch (Exception ex)
        { }

        sa.Text = Convert.ToDouble(Convert.ToDouble(sa.Text.Replace(",", string.Empty))).ToString("#,##0");
        txtcontribution.Text = Convert.ToDouble(Convert.ToDouble(txtcontribution.Text.Replace(",", string.Empty))).ToString("#,##0");
        common();
    }

    protected void txt_sum_covered_TextChanged(object sender, EventArgs e)
    {
        clear();

        if (IsFabBank())
        {
            ApplyFabFixedSumCover();
            lblerror.Text = "Sum Covered is fixed at AED 5,000 / USD 1,362 for Idikhar Plus Secure (FAB).";
            lblerror.Visible = true;
            // keep riders disabled at fixed SA
            cb_ad.Enabled = false;
            cb_ci.Enabled = false;
            cb_fib.Enabled = false;
            cb_adb.Enabled = false;
            cb_wp.Enabled = false;
            cb_hdb.Enabled = false;
            cb_ptd.Enabled = false;
            cb_ad.Checked = false;
            cb_ci.Checked = false;
            cb_fib.Checked = false;
            cb_adb.Checked = false;
            cb_wp.Checked = false;
            cb_hdb.Checked = false;
            cb_ptd.Checked = false;
            common();
            return;
        }

        //if (Convert.ToInt32(l_frequency.SelectedValue) > 0)
        //{

            if ((string.IsNullOrEmpty(sa.Text)))
            {
                if (l_currency.Text == "AED")
                {
                    sa.Text = "5,000";
                }
                else
                {
                    sa.Text = "1,362";
                }
            }

            try
            {
                if (l_currency.Text == "AED")
                {

                    if (Convert.ToDouble(sa.Text.Replace(",", string.Empty)) < 5000)
                    {
                        sa.Text = "5,000";
                    }

                }
                else if (l_currency.Text == "USD")
                {

                    if (Convert.ToDouble(sa.Text.Replace(",", string.Empty)) < 1362)
                    {
                        sa.Text = "1,362";
                    }

                }

            }
            catch
            {

            }




            try
            {

            }
            catch (Exception ex)
            { }


            try
            {
                if ((!string.IsNullOrEmpty(sa.Text)))
                {


                    if (Convert.ToDouble(sa.Text) > 0)
                    {

                        if ((Convert.ToDouble(sa.Text)) != 5000 && (l_currency.Text == "AED") && Convert.ToDouble(sa.Text) < 50000)
                        {
                            sa.Text = "5,000";

                            lblerror.Text = "Sum Covered Amount should be AED 5000 or More than  AED 50,000.";
                            lblerror.Visible = true;
                        }
                        else if ((Convert.ToDouble(sa.Text)) != 1362 && (l_currency.Text == "USD") && Convert.ToDouble(sa.Text) < 13620)
                        {
                            sa.Text = "1,362";
                            lblerror.Text = "Sum Covered Amount should be USD 1362 or More than  USD 13,620.";
                            lblerror.Visible = true;
                        }

                    }

                }

                else
                {
                    if (l_currency.Text == "AED")
                    {
                        sa.Text = "5,000";
                    }
                    else
                    {
                        sa.Text = "1,362";
                    }

                }

            }
            catch
            {

            }

            try
            {
                if ((!string.IsNullOrEmpty(sa.Text)))
                {

                    if ((Convert.ToDouble(sa.Text) > 0) && (Convert.ToDouble(txtcontribution.Text) > 0) && (Convert.ToInt32(prem_no.Text) > 0) && (Convert.ToInt32(l_frequency.SelectedValue)) > 0)
                    {

                        if (Convert.ToInt32(ag_cust.Text) >= 60)
                        {
                            if (((Convert.ToDouble(txtcontribution.Text)) *5 * 1 * Convert.ToInt32(l_frequency.SelectedValue)) < Convert.ToDouble(sa.Text))
                            {
                                if (l_currency.Text == "AED")
                                {
                                    sa.Text = Convert.ToString(Math.Max(((Convert.ToDouble(txtcontribution.Text)) *5 * 1 * Convert.ToInt32(l_frequency.SelectedValue)), 50000));
                                }
                                else
                                {
                                    sa.Text = Convert.ToString(Math.Max(((Convert.ToDouble(txtcontribution.Text)) *5 * 1 * Convert.ToInt32(l_frequency.SelectedValue)), 13620));

                                }

                            }

                        }

                        else
                        {

                            if (((Convert.ToDouble(txtcontribution.Text)) *5 * 1 * Convert.ToInt32(l_frequency.SelectedValue)) < Convert.ToDouble(sa.Text))
                            {
                                sa.Text = Convert.ToString((Convert.ToDouble(txtcontribution.Text)) * 5 * 1 * Convert.ToInt32(l_frequency.SelectedValue));
                            }
                        }

                    }

                    if ((Convert.ToDouble(sa.Text) > 0) && (Convert.ToDouble(txtcontribution.Text) > 0) && (Convert.ToInt32(prem_no.Text) > 0) && (Convert.ToInt32(l_frequency.SelectedValue)) ==0)
                    {

                      

                            if (((Convert.ToDouble(txtcontribution.Text)) * 1 * 1 * 1) < Convert.ToDouble(sa.Text))
                            {
                                sa.Text = Convert.ToString((Convert.ToDouble(txtcontribution.Text)) * 1 * 1 * 1);
                            }
                     

                    }

                    if ((Convert.ToDouble(sa.Text) > 500000) && (Convert.ToString(l_currency.Text) == "USD") && ((Convert.ToInt16(Session["Resident_Id"]) == 1) || (Convert.ToInt16(Session["Resident_Id"]) == 2)))
                    {

                        sa.Text = "500,000";
                    }
                    if ((Convert.ToDouble(sa.Text) > 1835500) && (Convert.ToString(l_currency.Text) == "AED") && ((Convert.ToInt16(Session["Resident_Id"]) == 1) || (Convert.ToInt16(Session["Resident_Id"]) == 2)))
                    {

                        sa.Text = "1,835,500";
                    }

                    if ((Convert.ToDouble(sa.Text) > 1000000) && (Convert.ToString(l_currency.Text) == "USD") && (Convert.ToInt16(Session["Resident_Id"]) == 3))
                    {

                        sa.Text = "1,000,000";
                    }

                    if ((Convert.ToDouble(sa.Text) > 3671000) && (Convert.ToString(l_currency.Text) == "AED") && (Convert.ToInt16(Session["Resident_Id"]) == 3))
                    {

                        sa.Text = "3,671,000";
                    }

                    if ((Convert.ToDouble(sa.Text) > 1362) && (Convert.ToString(l_currency.Text) == "USD") && (Convert.ToInt16(Session["Resident_Id"]) == 5))
                    {

                        sa.Text = "1362";
                    }

                    if ((Convert.ToDouble(sa.Text) > 5000) && (Convert.ToString(l_currency.Text) == "AED") && (Convert.ToInt16(Session["Resident_Id"]) == 5))
                    {

                        sa.Text = "5000";
                    }



                }

            }
            catch
            {

            }

            try
            {
                if (((Convert.ToDouble(sa.Text)) == 5000 && (l_currency.Text == "AED")) || ((Convert.ToDouble(sa.Text) == 1362) && (l_currency.Text == "USD")))
                {
                    cb_ad.Enabled = false;
                    cb_ci.Enabled = false;
                    cb_fib.Enabled = false;
                    cb_adb.Enabled = false;
                    cb_wp.Enabled = false;
                    cb_hdb.Enabled = false;
                    cb_ptd.Enabled = false;

                    cb_ad.Checked = false;
                    cb_ci.Checked = false;
                    cb_fib.Checked = false;
                    cb_adb.Checked = false;
                    cb_wp.Checked = false;
                    cb_hdb.Checked = false;
                    cb_ptd.Checked = false;
                }
                else
                {



                    if ((Convert.ToInt16(Session["Resident_Id"]) == 0) || (Convert.ToInt16(Session["Resident_Id"]) == 4))
                    {
                        cb_ci.Enabled = true;
                        cb_fib.Enabled = true;
                        cb_wp.Enabled = true;
                        cb_hdb.Enabled = true;
                        cb_adb.Enabled = true;
                        cb_ad.Enabled = true;
                        cb_ptd.Enabled = true;

                    }
                    else
                    {


                        cb_ci.Checked = false;
                        ci_sa.Text = "";
                        cb_ci.Enabled = false;
                        cb_adb.Checked = false;
                        adp_sa.Text = "";
                        cb_adb.Enabled = false;
                        cb_ad.Checked = false;
                        ad_sa.Text = "";
                        cb_ad.Enabled = false;
                        cb_fib.Checked = false;
                        fib_sa.Text = "";
                        cb_fib.Enabled = false;
                        cb_wp.Enabled = false;
                        cb_hdb.Enabled = false;
                        cb_wp.Checked = false;
                        cb_hdb.Checked = false;
                        Benefits.ActiveTabIndex = 0;
                        Panel22.Visible = false;
                        txt_cic_term.Text = "";
                        txt_ad_term.Text = "";
                        txt_cic_max_amt.Text = "";
                        txt_cic_min_amt.Text = "";
                        Hcb_sa.Items.Clear();
                        txt_hcb_max_amt.Text = "";
                        txt_fib_min_amt.Text = "";
                        txt_fib_min_amt.Text = "";
                        cb_ptd.Enabled = true;
                    }





                }
            }
            catch (Exception ex)
            { }


   sa.Text = Convert.ToDouble(Convert.ToDouble(sa.Text.Replace(",", string.Empty))).ToString("#,##0");
   txtcontribution.Text = Convert.ToDouble(Convert.ToDouble(txtcontribution.Text.Replace(",", string.Empty))).ToString("#,##0");



   if (Convert.ToInt32(l_frequency.SelectedValue) == 0)
   {
       cb_ad.Enabled = false;
       cb_ci.Enabled = false;
       cb_fib.Enabled = false;
       cb_adb.Enabled = false;
       cb_wp.Enabled = false;
       cb_hdb.Enabled = false;
       cb_ptd.Enabled = false;

       cb_ad.Checked = false;
       cb_ci.Checked = false;
       cb_fib.Checked = false;
       cb_adb.Checked = false;
       cb_wp.Checked = false;
       cb_hdb.Checked = false;
       cb_ptd.Checked = false;

 

   }

  
        common();

    }
    protected void rbl_gender_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rbl_gender.Items[0].Selected == true)
        {
            gender = "Male";
        }
        else if (rbl_gender.Items[1].Selected == true)
        {
            gender = "Female";
        }
        common();

    }
    protected void rbl_Smoker_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rbl_Smoker.Items[0].Selected == true)
        {
            smoker = "Yes";
        }
        else if (rbl_Smoker.Items[1].Selected == true)
        {
            smoker = "No";
        }
        common();
    }
    protected void Hcb_sa_SelectedIndexChanged(object sender, EventArgs e)
    {
        common();
    }


    public void age60()
    {
        clear();

          if ((string.IsNullOrEmpty(sa.Text)))
                {
                if (l_currency.Text == "AED")
                    {
                        sa.Text = "5,000";
                    }
                    else{
sa.Text = "1,362";
                    }
          }






    }


    public void common()
    {
        try
        {
            // FAB relaunch rules: lock SA; IPS2 PPT=term / IPS2-S cterm=1
            ApplyFabFixedSumCover();
            try
            {
                if (IsFabBank())
                {
                    BindContributionTermOptions();
                }
            }
            catch
            {
            }

            int gender=0;
            int term=0;
            int grw=0;
            int age=0;
            int sa_val=0;
            int frequency=0;
            int smoker=0;
            int ptd=0;
            double v_ptd_sa=0;
            int Hcb=0;
            double v_hcb_sa = 0;
            double v_fib_cont = 0; 
            string name="";
            string plancode="";
            string currency = "";
            string nationality="";
            int v_fib_trm=0;
            int fib=0;
            int ad=0;
            double  v_ad_sa=0; int adb=0;
            double v_adb_sa=0;
            int ci=0;
            double v_ci_sa=0;
            double v_fib_sa = 0;
            int woc_e=0;
            double Growth=0;
            DateTime sdate=DateTime.Today;


        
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




                Session["term"] = Convert.ToInt16(prem_no.Text);
         

                try
                {
                    Growth = Convert.ToDouble(grth.Text);
                    Session["Grw"] = grth.Text;
                                  grw = Convert.ToInt16(grth.Text);
                }
                catch
                {

                }
      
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
                sa_val = Convert.ToInt32(sa.Text.Replace(",",string.Empty));
            }

            catch (Exception ex)
            {

            }

            try
            {
             frequency = Convert.ToInt32(l_frequency.SelectedValue);
            }
            catch(Exception ex)
            {

            }

            try
            {
                currency = l_currency.SelectedValue;
            }
            catch(Exception ex)
            {

            }

            try
            {
                nationality = DropNationality.Text;
            }
            catch(Exception ex)
            {

            }

            try
            {
                if( Convert.ToInt16(rbl_Smoker.SelectedValue) == 0 )
                {
                    smoker = 0;
                }                    
                else if( Convert.ToInt16(rbl_Smoker.SelectedValue) == 1 )
                {
                    smoker = 1;
                }
                
                if( Convert.ToInt16(ddl_plan_type.SelectedValue) == 1 )
                {
                    Session["plan_code"] = "IPS";
                    plancode = "IPS";
                }                    
            }
            catch(Exception ex)
            {

            }



            if (cb_wp.Checked == true)
            {
         
                woc_e = 1;
            }

            else
            {
                woc_e = 0;
            }





            if (cb_ptd.Checked == true)
            {
                ptd = 1;
                v_ptd_sa = Convert.ToDouble(ptd_sa.Text);
                //  txt_ptd_term.Text = (75 - Convert.ToInt32(ag_cust.Text)).ToString();
            }
            else
            {
                ptd = 0;
                v_ptd_sa = 0;
            }

            if (cb_ci.Checked == true)
            {
                ci = 1;
                v_ci_sa = Convert.ToDouble(ci_sa.Text);
                //  txt_cic_term.Text = (100 - Convert.ToInt32(ag_cust.Text)).ToString();
            }
            else
            {
                ci = 0;
                v_ci_sa = 0;
            }

            if (cb_fib.Checked == true)
            {
                fib = 1;
                v_fib_sa = Convert.ToDouble(fib_sa.Text);
                v_fib_cont = Convert.ToDouble(fib_sa.Text);
                v_fib_trm = Convert.ToInt16(fib_trm.Text);
            }
            else
            {
                fib = 0;
                v_fib_sa = 0;
                v_fib_cont = 0;
            }



            if (cb_ad.Checked == true)
            {
                ad = 1;
                v_ad_sa = Convert.ToDouble(ad_sa.Text);
                //   txt_ad_term.Text = (70 - Convert.ToInt32(ag_cust.Text)).ToString();
            }
            else
            {
                ad = 0;
                v_ad_sa = 0;

            }

            if (cb_adb.Checked == true)
            {
                adb = 1;
                v_adb_sa = Convert.ToDouble(adp_sa.Text);
                // txt_adb_term.Text = (75 - Convert.ToInt32(ag_cust.Text)).ToString();
            }
            else
            {
                adb = 0;
                v_adb_sa = 0;
            }

            if (cb_hdb.Checked == true)
            {
                // txt_hcb_term.Text = (70 - Convert.ToInt32(ag_cust.Text)).ToString();
                v_hcb_sa = Convert.ToDouble(Hcb_sa.Text);
                Hcb = 1;
            }

            else
            {
                v_hcb_sa = 0;
                Hcb = 0;
            }
















            if (Session["disb_uid"] == "")
            {
                Response.Redirect(@"~\login.aspx");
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
                catch(Exception ex)
                {

                }

                try
                {
                    myconnection_4.Open();
                    prod_sqry_4 = "";

                    // FAB: fixed SA; IPS2 cterm=plan term; IPS2-S cterm=1
                    if (IsFabBank())
                    {
                        ApplyFabFixedSumCover();
                        BindContributionTermOptions();
                        sa_val = Convert.ToInt32(sa.Text.Replace(",", string.Empty));
                    }
                    int ctermValue = IsFabBank() ? GetFabContributionTermValue() : Convert.ToInt32(txtcontributionTerm.Text);

                    prod_sqry_4 = "update hyat set disb_uid='" + Session["disb_uid"] + "',BirthCountry='" + DropBirth.Text + "', lockdata= 1 , Nationality='" + DropNationality.Text + "',Holder_Name='" + txt_name.Text.Trim().Replace("'", "") + "',bdate='" + sdate.ToString("MM/dd/yyyy") + "'," + " age=" + age + ",Gender=" + gender + ",plan_code='" + plancode + "',Frequency=" + frequency + ",Grw=" + grw + ",term=" + Session["term"] + ", plan_id=" + ddl_plan_type.SelectedValue + "," + " smoker=" + smoker + ",sa=" + sa_val + ",Growth=" + Growth + ",v_ad_sa=" + v_ad_sa + ",v_fib_cont=" + v_fib_cont + ",v_adb_sa=" + v_adb_sa + ",v_ptd_sa=" + v_ptd_sa + ",v_hcb_sa=" + v_hcb_sa + "," + " v_ci_sa=" + v_ci_sa + ",V_Currency='" + currency + "',v_fib_trm=" + v_fib_trm + ",woc_e=" + woc_e + ",fib=" + fib + ",ci=" + ci + ",ptd=" + ptd + ",hcb=" + Hcb + ",adb=" + adb + ",ad=" + ad + "," + " contri=" + Convert.ToDouble(txtcontribution.Text) + ",myMaxPrem=0,myMinPrem=0,username='" + Session["UEmail"].ToString() + "',MobileNo='" + txtmobile.Text.ToString().Replace("'", "") + "',Cterm="+ ctermValue +"  where ill_id=" + Convert.ToInt32(lblplanid.Text) + "";

                    prod_mCmmd_4 = new OleDbCommand(prod_sqry_4, myconnection_4);
                    prod_mCmmd_4.ExecuteNonQuery();
                    myconnection_4.Close();
                    prod_mCmmd_4.Cancel();
                }
                catch(Exception ex)
                {

                }

               btn_generate.Enabled = true;


             
                if( Convert.ToInt16(ag_cust.Text) < 18 || Convert.ToInt16(ag_cust.Text) > 74 )
                {
                    btn_generate.Enabled = false;
                }
                if (txt_name.Text == "" )
                {
                    btn_generate.Enabled = false;
                }
                if (string.IsNullOrEmpty(ag_cust.Text) && txt_name.Text != "")
                {
                    btn_generate.Enabled = false;
                }
                if (age <= 0)
                {
                    btn_recall.Enabled = false;
                    btn_generate.Enabled = false;
                }
                else
                {
                    btn_recall.Enabled = false;
                  
                }
                                    
            }
            catch(Exception ex)
            {
                btn_generate.Enabled = false;
            }

        }
        catch(Exception ex)
        {
            btn_generate.Enabled = false;
        }

        if (Convert.ToInt32(l_frequency.SelectedValue) == 0)
        {
            cb_ad.Enabled = false;
            cb_ci.Enabled = false;
            cb_fib.Enabled = false;
            cb_adb.Enabled = false;
            cb_wp.Enabled = false;
            cb_hdb.Enabled = false;
            cb_ptd.Enabled = false;

            cb_ad.Checked = false;
            cb_ci.Checked = false;
            cb_fib.Checked = false;
            cb_adb.Checked = false;
            cb_wp.Checked = false;
            cb_hdb.Checked = false;
            cb_ptd.Checked = false;



        }

        else
        {
            if ((Convert.ToInt16(Session["Resident_Id"]) == 0) || (Convert.ToInt16(Session["Resident_Id"]) == 4))
            {
                cb_ci.Enabled = true;
                cb_fib.Enabled = true;
                cb_wp.Enabled = true;
                cb_hdb.Enabled = true;
                cb_adb.Enabled = true;
                cb_ad.Enabled = true;
                cb_ptd.Enabled = true;

            }
            else
            {


                cb_ci.Checked = false;
                ci_sa.Text = "";
                cb_ci.Enabled = false;
                cb_adb.Checked = false;
                adp_sa.Text = "";
                cb_adb.Enabled = false;
                cb_ad.Checked = false;
                ad_sa.Text = "";
                cb_ad.Enabled = false;
                cb_fib.Checked = false;
                fib_sa.Text = "";
                cb_fib.Enabled = false;
                cb_wp.Enabled = false;
                cb_hdb.Enabled = false;
                cb_wp.Checked = false;
                cb_hdb.Checked = false;
                Benefits.ActiveTabIndex = 0;
                Panel22.Visible = false;
                txt_cic_term.Text = "";
                txt_ad_term.Text = "";
                txt_cic_max_amt.Text = "";
                txt_cic_min_amt.Text = "";
                Hcb_sa.Items.Clear();
                txt_hcb_max_amt.Text = "";
                txt_fib_min_amt.Text = "";
                txt_fib_min_amt.Text = "";
              //  cb_ptd.Enabled = true;
            }



        }
    }

protected void ddl_plan_type_SelectedIndexChanged(object sender, EventArgs e)
{
    try
        {
            if( Convert.ToInt32(ddl_plan_type.SelectedValue) == 1 )
            {
              
                Session["plan_code"] = "SP+";
             
            
            }
            
        }
        catch(Exception ex)
        {

        }
}
protected void ddl_growth_rate_SelectedIndexChanged(object sender, EventArgs e)
{
   
    //try
    //{
    //    if (Session["disb_uid"].ToString().ToUpper() == "EIB")
    //    {
    //        if (Convert.ToInt32(grth.Text) > 5)
    //        {
    //            grth.Text = "5";
    //        }
    //    }


    //    if (Session["disb_uid"].ToString().ToUpper() == "NIB")
    //    {
    //        if (Convert.ToInt32(grth.Text) > 7)
    //        {
    //            grth.Text = "7";
    //        }
    //    }
    //}
    //catch
    //{

    //}
  


    common();

    if (Convert.ToInt32(l_frequency.SelectedValue) == 0)
    {
        cb_ad.Enabled = false;
        cb_ci.Enabled = false;
        cb_fib.Enabled = false;
        cb_adb.Enabled = false;
        cb_wp.Enabled = false;
        cb_hdb.Enabled = false;
        cb_ptd.Enabled = false;

        cb_ad.Checked = false;
        cb_ci.Checked = false;
        cb_fib.Checked = false;
        cb_adb.Checked = false;
        cb_wp.Checked = false;
        cb_hdb.Checked = false;
        cb_ptd.Checked = false;



    }
}




protected void ddl_prem_SelectedIndexChanged(object sender, EventArgs e)
{
    clear();

 try
        {
            if (l_currency.Text == "USD")
            {

                sa.Text = "1,362";
            }

            else
            {
                sa.Text = "5,000";
            }

        }
        catch
        {

        }


 if (cb_wp.Checked == true)
 {
     if (Convert.ToDouble(75 - Convert.ToDouble(ag_cust.Text)) < Convert.ToDouble(prem_no.SelectedValue))
     {
         txt_woc_term.Text = Convert.ToString(75 - Convert.ToDouble(ag_cust.Text));
     }
     else
     {
         txt_woc_term.Text = Convert.ToString(prem_no.SelectedValue);
     }

 }
 
      
        if ((sa.Text) != "")
        {

          if  (Convert.ToDouble(l_frequency.SelectedValue) > 0)
                {


            if (Convert.ToDouble(sa.Text) > 0 && Convert.ToDouble(txtcontribution.Text) > 0 && Convert.ToDouble(prem_no.Text) > 0 && Convert.ToDouble(l_frequency.SelectedValue) > 0)
                if (l_currency.Text == "AED" && Convert.ToDouble(sa.Text) != 5000 && Convert.ToDouble(sa.Text) < 50000)
                {
                    sa.Text = "5,000";
                }

                else if (l_currency.Text == "USD" && Convert.ToDouble(sa.Text) != 1362 && Convert.ToDouble(sa.Text) < 13620)
                {
                    sa.Text = "1,362";
                }

            if (!string.IsNullOrEmpty(ag_cust.Text))
            {
                if (Convert.ToDouble(ag_cust.Text) >= 60)
                {
                    if (Convert.ToDouble(Convert.ToDouble(txtcontribution.Text) * 5 * 1 * Convert.ToDouble(l_frequency.SelectedValue)) < Convert.ToDouble(sa.Text))
                    {
                        if (l_currency.Text == "USD")
                        {
                            sa.Text = Convert.ToString(Math.Max(Convert.ToDouble(txtcontribution.Text) * 5 *1 * Convert.ToDouble(l_frequency.SelectedValue), 13620));
                        }
                        else if (l_currency.Text == "AED")
                        {
                            sa.Text = Convert.ToString(Math.Max(Convert.ToDouble(txtcontribution.Text) * 5 * 1 * Convert.ToDouble(l_frequency.SelectedValue), 50000));
                        }
                        sa.Text = Convert.ToDouble(Convert.ToDouble(sa.Text.Replace(",", string.Empty))).ToString("#,##0");
                    }
                }
                else
                {
                    if (Convert.ToDouble(Convert.ToDouble(txtcontribution.Text) * 5 * Convert.ToDouble(l_frequency.SelectedValue)) < Convert.ToDouble(sa.Text))
                    {
                        sa.Text = (Convert.ToDouble(txtcontribution.Text) * 5 * Convert.ToDouble(l_frequency.SelectedValue)).ToString();
                        sa.Text = Convert.ToDouble(Convert.ToDouble(sa.Text.Replace(",", string.Empty))).ToString("#,##0");
                    }

                }

                fib_trm.Items.Clear();

                if (Convert.ToInt32(ag_cust.Text) > 60)
                {
                    for (int i = 1; i <= Convert.ToDouble(prem_no.Text); i++)
                    {
                        fib_trm.Items.Add(Convert.ToString(i));
                    }
                }
                else
                {
                    for (int i = 1; i <= Convert.ToDouble(prem_no.Text); i++)
                    {
                        fib_trm.Items.Add(Convert.ToString(i));
                    }

                }


               
            }
            else
            {
                lblerror.Text = "Please enter name and age";
                
            }


            }

            else
            {

                if ((Convert.ToDouble(sa.Text) > 0) && (Convert.ToDouble(txtcontribution.Text) > 0) && (Convert.ToInt32(prem_no.Text) > 0) && (Convert.ToInt32(l_frequency.SelectedValue)) == 0)
                {

                   

                        if (((Convert.ToDouble(txtcontribution.Text)) * 1 * 1 * 1) < Convert.ToDouble(sa.Text))
                        {
                            sa.Text = Convert.ToString((Convert.ToDouble(txtcontribution.Text)) * 1 * 1 * 1);
                        }
                  

                    sa.Text = Convert.ToDouble(Convert.ToDouble(sa.Text.Replace(",", string.Empty))).ToString("#,##0");

                }
               

            }
            clear();

            ApplyFabFixedSumCover();
            BindContributionTermOptions();

        }

        common();
}



public void clear()
{
    try
    {
        lblerror.Text = "";
        lblerror.Visible = true;
        cb_ad.Checked = false;
        cb_adb.Checked = false;
        cb_fib.Checked = false;
        cb_ci.Checked = false;
        cb_hdb.Checked = false;
        cb_wp.Checked = false;
        cb_ptd.Checked = false;


        // v_ptd_sa = 0;

        ptd_sa.Text = "";
        ptd_sa.Visible = false;
        txt_tpd_term.Text = "";
        txt_tpd_min_amt.Text = "";
        txt_tpd_max_amt.Text = "";
        Hcb_sa.Enabled = false;

        try
        {
            Hcb_sa.Items.Clear();
        }
        catch (Exception ex)
        {

        }

        // v_hcb_sa = 0;

        txt_hcb_term.Text = "";
        txt_hcb_max_amt.Text = "";
        txt_hcb_min_amt.Text = "";
        Hcb_sa.Visible = false;
        ci_sa.Text = "";
        ci_sa.Visible = false;
        txt_cic_term.Text = "";
        txt_cic_max_amt.Text = "";
        txt_cic_min_amt.Text = "";
        txt_woc_term.Text = "";
        // v_adb_sa = 0;
        adp_sa.Text = "0";
        txt_adb_min_amt.Text = "";
        txt_adb_max_amt.Text = "";
        adp_sa.Visible = false;
        // v_ad_sa = 0;
        ad_sa.Text = "0";
        txt_ad_max_amt.Text = "";
        txt_ad_min_amt.Text = "";
        ad_sa.Visible = false;
        fib_trm.Enabled = false;
        fib_sa.Text = "0";
        txt_fib_min_amt.Text = "";
        fib_sa.Visible = false;
        txt_ad_term.Text = "";
        txt_adb_term.Text = "";
        fib_trm.Visible = false;
    }
    catch (Exception ex)
    {

    }

}
   
    protected void DropNationality_SelectedIndexChanged(object sender, EventArgs e)
    {
        common();
    }
    protected void DropBirth_SelectedIndexChanged(object sender, EventArgs e)
    {
        common();
    }

    protected void btn_recall_Click(object sender, EventArgs e)
    {
        Panel1.Enabled = true;
        btn_recall.Enabled = false;
        common();
        btn_generate.Enabled = true;

        try
        {
            OleDbConnection myconnection_4 = new OleDbConnection(sqlconn);
            OleDbCommand prod_mCmmd_4;
            string prod_sqry_4;
            if (myconnection_4.State == ConnectionState.Open)
            {
                myconnection_4.Close();
            }

            myconnection_4.Open();
            prod_sqry_4 = "";
            prod_sqry_4 = "update hyat set  lockdata=1 where ill_id=" + Convert.ToDouble(lblplanid.Text) + "";
            prod_mCmmd_4 = new OleDbCommand(prod_sqry_4, myconnection_4);
            prod_mCmmd_4.ExecuteNonQuery();
            myconnection_4.Close();
            prod_mCmmd_4.Cancel();
        }
        catch
        {

        }
        if (Convert.ToInt32(l_frequency.SelectedValue) == 0)
        {
            cb_ad.Enabled = false;
            cb_ci.Enabled = false;
            cb_fib.Enabled = false;
            cb_adb.Enabled = false;
            cb_wp.Enabled = false;
            cb_hdb.Enabled = false;
            cb_ptd.Enabled = false;

            cb_ad.Checked = false;
            cb_ci.Checked = false;
            cb_fib.Checked = false;
            cb_adb.Checked = false;
            cb_wp.Checked = false;
            cb_hdb.Checked = false;
            cb_ptd.Checked = false;



        }

    }


    private bool CheckLeap(int year)
    {
        if ((year % 4 == 0) && (year % 100 != 0) || (year % 400 == 0))
            return true;
        else return false;
    }

    private void BindDays(int year, int month)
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

    public void DropDownList1_SelectedIndexChanged(object sender, System.EventArgs e)
    {

         lblerror.Visible = false;
         lblerror.Text = "";

try
        {
            if (l_currency.Text == "USD")
            {

                sa.Text = "1,362";
            }

            else
            {
                sa.Text = "5,000";
            }

        }
        catch
        {

        }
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
       //     ag_cust.Text = Convert.ToString(db_func.Cal_age(Convert.ToDateTime(Bdate, CultureInfo.InvariantCulture))-1);
            ag_cust.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate, CultureInfo.InvariantCulture)) );
        }

        catch
        {
            BindDays(year, month);
            DropDay.SelectedValue = "1";
            day = Int32.Parse(DropDay.SelectedValue);
            string Bdate = month + "/" + day + "/" + year;
          //  ag_cust.Text = Convert.ToString(db_func.Cal_age(Convert.ToDateTime(Bdate, CultureInfo.InvariantCulture))-1);
            ag_cust.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate, CultureInfo.InvariantCulture)) );
        }

        if (Convert.ToInt32(ag_cust.Text) < 18 || Convert.ToInt32(ag_cust.Text) > 74)
        {
            lblerror.Visible = true;
            lblerror.Text = "Age cannot be more than 74 or less than 18";
            DropDay.SelectedValue = "1";
            DropYear.SelectedValue = "1980";
            day = Int32.Parse(DropDay.SelectedValue);
            year = Int32.Parse(DropYear.SelectedValue);
            month = DateTime.ParseExact(DropMonth.SelectedValue, "MMM", CultureInfo.InvariantCulture).Month;
            string Bdate = month + "/" + day + "/" + year;
            //ag_cust.Text = Convert.ToString(db_func.Cal_age(Convert.ToDateTime(Bdate, CultureInfo.InvariantCulture))-1);
            ag_cust.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate, CultureInfo.InvariantCulture)));

        }


        try
        {


            curr_age = Convert.ToInt32(ag_cust.Text);

            if (curr_age >= 18 && curr_age <= 74)
            {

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
        age60();
        common();
    }

    public void DropDownList2_SelectedIndexChanged(object sender, System.EventArgs e)
    {

        lblerror.Visible = false;
        lblerror.Text = "";

try
        {
            if (l_currency.Text == "USD")
            {

                sa.Text = "1,362";
            }

            else
            {
                sa.Text = "5,000";
            }

        }
        catch
        {

        }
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

            ag_cust.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate, CultureInfo.InvariantCulture)) );
        }

        if (Convert.ToInt32(ag_cust.Text) < 18 || Convert.ToInt32(ag_cust.Text) > 74)
        {
            lblerror.Visible = true;
            lblerror.Text = "Age cannot be more than 74 or less than 18";
            DropDay.SelectedValue = "1";
            DropYear.SelectedValue = "1980";
            day = Int32.Parse(DropDay.SelectedValue);
            year = Int32.Parse(DropYear.SelectedValue);
            month = DateTime.ParseExact(DropMonth.SelectedValue, "MMM", CultureInfo.InvariantCulture).Month;
            string Bdate = month + "/" + day + "/" + year;
   
            ag_cust.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate, CultureInfo.InvariantCulture)) );

        }


        try
        {


            curr_age = Convert.ToInt32(ag_cust.Text);

            if (curr_age >= 18 && curr_age <= 74)
            {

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
        age60();
        common();

    }

    protected void DropDownList3_SelectedIndexChanged(object sender, EventArgs e)
    {
try
        {
            if (l_currency.Text == "USD")
            {

                sa.Text = "1,362";
            }

            else
            {
                sa.Text = "5,000";
            }

        }
        catch
        {

        }


        lblerror.Visible = false;
        lblerror.Text = "";
        try
        {
            year = Int32.Parse(DropYear.SelectedValue);
            day = Int32.Parse(DropDay.SelectedValue);
            month = DateTime.ParseExact(DropMonth.SelectedValue, "MMM", CultureInfo.InvariantCulture).Month;
            checkday(month, day, year);
            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
            string Bdate = month + "/" + day + "/" + year;
     
            ag_cust.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate, CultureInfo.InvariantCulture)) );
        }
        catch
        {
            BindDays(year, month);
            DropDay.SelectedValue = "1";
            day = Int32.Parse(DropDay.SelectedValue);
            string Bdate = month + "/" + day + "/" + year;
     
            ag_cust.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate, CultureInfo.InvariantCulture)) );
        }


        if (Convert.ToInt32(ag_cust.Text) < 18 || Convert.ToInt32(ag_cust.Text) > 74)
        {
            lblerror.Visible = true;
            lblerror.Text = "Age cannot be more than 74 or less than 18";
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

            if (curr_age >= 18 && curr_age <= 74)
            {
             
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
        age60();
        common();

    }


    private void checkday(int month, int day, int year)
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
    protected void DropCountry_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            clear();
            //salman 3 feb 2023
            // new 
            //string cconn1 = ConfigurationManager.ConnectionStrings["Microsoft_Jet_OLEDB"].ConnectionString;

            //string cconn = cconn1 + physicalPath3 + " ";
            // old
            string cconn = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + physicalPath3 + " ";
            try
            {
                OleDbConnection myconnection1 = new OleDbConnection();
                myconnection1 = new OleDbConnection(cconn);
                string prod_sqry;
                OleDbCommand prod_mCmmd = new OleDbCommand();
                OleDbDataReader prod_dr;
                myconnection1.Open();
                prod_sqry = "";
                prod_sqry = "Select reg_ID from regional1 where  reg_nm ='" + DropCountry.Text + "' ";
                prod_mCmmd = new OleDbCommand(prod_sqry, myconnection1);
                prod_dr = prod_mCmmd.ExecuteReader();

          
                Session["Resident"] = Convert.ToString(DropCountry.Text);
                while (prod_dr.Read())
                {
                    Session["Resident_Id"] = Convert.ToInt16(prod_dr[0]);
                }
                myconnection1.Close();
                mycon.Close();
                prod_mCmmd.Cancel();

             
                  
                    if (l_currency.Text == "USD")
                    {

                        sa.Text = "1,362";

                        if (Convert.ToInt32(l_frequency.SelectedValue) == 1)
                        {
                            txtcontribution.Text = "3,300";
                        }
                        else if (Convert.ToInt32(l_frequency.SelectedValue) == 2)
                        {
                            txtcontribution.Text = "1650";
                        }
                        else if (Convert.ToInt32(l_frequency.SelectedValue) == 4)
                        {
                            txtcontribution.Text = "825";
                        }
                        else if (Convert.ToInt32(l_frequency.SelectedValue) == 12)
                        {
                            txtcontribution.Text = "275";
                        }
                       else if (Convert.ToInt32(l_frequency.SelectedValue) == 0)
                       {
                        txtcontribution.Text = "27,500";
                       }
                }

                    else if (l_currency.Text == "AED")
                    {

                        sa.Text = "5,000";
                        if (Convert.ToInt32(l_frequency.SelectedValue) == 1)
                        {
                            txtcontribution.Text = "12,000";
                        }
                        else if (Convert.ToInt32(l_frequency.SelectedValue) == 2)
                        {
                            txtcontribution.Text = "6,000";
                        }
                        else if (Convert.ToInt32(l_frequency.SelectedValue) == 4)
                        {
                             txtcontribution.Text = "3,000";
                        }
                        else if (Convert.ToInt32(l_frequency.SelectedValue) == 12)
                        {
                             txtcontribution.Text = "1,000";
                        }
                         else if (Convert.ToInt32(l_frequency.SelectedValue) == 0)
                         {
                        txtcontribution.Text = "100,000";
                         }

                }




                  





            }
            catch
            {

            }

            Session["Resident"] = DropCountry.Text;
            common();
            ScriptManager.GetCurrent(this.Page).SetFocus(this.DropCountry);
        }
        catch
        {

        }
    }
    protected void txtmobile_TextChanged(object sender, EventArgs e)
    {
        common();
    }
    protected void txtcontributionTerm_SelectedIndexChanged(object sender, EventArgs e)
    {
        common();
    }


    protected void chk_tpd_CheckedChanged(object sender, EventArgs e)
    {

        v_sa = Convert.ToDouble(Convert.ToDouble(sa.Text.Replace(",", string.Empty))); ;
        lblerror.Text = "";
        lblerror.Visible = false;
        try
        {
            if (cb_ptd.Checked == true && Convert.ToDouble(ag_cust.Text) < 18 || Convert.ToDouble(ag_cust.Text) > 64)
            {
                lblerror.Text = "Sorry, your age is not applicable for this benefit.";
                cb_ptd.Checked = false;
                lblerror.Visible = true;
            }
            else
            {
                if (cb_ptd.Checked == true)
                {
                    if (v_sa < 15000 && l_currency.Text == "USD")
                    {
                        lblerror.Visible = true;
                        lblerror.Text = "Permanent Total Disability is not applicable if Sum Cover is Less than 15000  USD ";
                        cb_ptd.Checked = false;
                        return;
                    }
                    else if (v_sa < 50000 && l_currency.Text == "AED")
                    {
                        lblerror.Visible = true;
                        lblerror.Text = "Permanent Total Disability is not applicable if Sum Cover is Less than 50000  AED ";
                        cb_ptd.Checked = false;
                        return;
                    }

                    ptd_sa.Visible = true;

                    if (l_currency.Text == "USD")
                    {

                        ptd_sa.Text = "15000";
                        txt_tpd_min_amt.Text = "15000";

                        try
                        {
                            if (v_sa > 2043040)
                            {
                                txt_tpd_max_amt.Text = "2043040";
                            }
                            else
                            {
                                txt_tpd_max_amt.Text = sa.Text;
                            }
                        }
                        catch (Exception ex)
                        {

                        }

                    }
                    else
                    {
                        ptd_sa.Text = "50000";
                        txt_tpd_min_amt.Text = "50000";
                        try
                        {
                            if (v_sa > 7500000)
                            {
                                txt_tpd_max_amt.Text = "7500000";
                            }
                            else
                            {
                                txt_tpd_max_amt.Text = sa.Text;
                            }
                        }
                        catch (Exception ex)
                        {
                        }
                    }

                    try
                    {
                        if ( (Convert.ToInt16(prem_no.Text) + Convert.ToInt16(ag_cust.Text)) > 75)
                        {
                            txt_tpd_term.Text = Convert.ToString(75 - Convert.ToDouble(ag_cust.Text));
                        }
                        else
                        {
                            txt_tpd_term.Text = Convert.ToString(Convert.ToDouble(prem_no.Text));
                        }

                 

                    }
                    catch (Exception ex)
                    {
                    }

                    ptd_sa.Focus();
                }
                else
                {

                    //v_ptd_sa = 0;
                    ptd_sa.Text = "";
                    ptd_sa.Visible = false;
                    txt_tpd_term.Text = "";
                    txt_tpd_min_amt.Text = "";
                    txt_tpd_max_amt.Text = "";
                }
            }
        }
        catch (Exception ex)
        {

        }

        try
        {

            if (cb_ptd.Checked == true)
            {
                if (Convert.ToDouble(ptd_sa.Text) > 0)
                {
                    ptd_sa.Text = Convert.ToDouble(Convert.ToDouble(ptd_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
                }

                if (Convert.ToDouble(txt_tpd_min_amt.Text) > 0)
                {
                    txt_tpd_min_amt.Text = Convert.ToDouble(Convert.ToDouble(txt_tpd_min_amt.Text.Replace(",", string.Empty))).ToString("#,##0");
                }
                if (Convert.ToDouble(txt_tpd_max_amt.Text) > 0)
                {
                    txt_tpd_max_amt.Text = Convert.ToDouble(Convert.ToDouble(txt_tpd_max_amt.Text.Replace(",", string.Empty))).ToString("#,##0");
                }

            }

        }
        catch (Exception ex)
        {

        }
       common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.ptd_sa);
    }
    protected void chk_hcb_CheckedChanged(object sender, EventArgs e)
    {
        lblerror.Text = "";
        lblerror.Visible = false;
        v_sa = Convert.ToDouble(Convert.ToDouble(sa.Text.Replace(",", string.Empty)));
        try
        {
            if (cb_hdb.Checked == true && Convert.ToDouble(ag_cust.Text) < 18 || Convert.ToDouble(ag_cust.Text) > 64)
            {
                lblerror.Text = "Sorry, your age is not applicable for this benefit.";
                lblerror.Visible = true;
                cb_hdb.Checked = false;
            }
            else
            {
                if (cb_hdb.Checked == true)
                {

                    if (v_sa < 15000 && l_currency.Text == "USD")
                    {
                        lblerror.Visible = true;
                        lblerror.Text = "Hospital Cash Benefit is not applicable if Sum Cover is Less than 15000  USD ";
                        cb_hdb.Checked = false;
                        return;
                    }
                    else if (v_sa < 50000 && l_currency.Text == "AED")
                    {
                        lblerror.Visible = true;
                        lblerror.Text = "Hospital Cash Benefit is not applicable if Sum Cover is Less than 50000  AED ";
                        cb_hdb.Checked = false;
                        return;
                    }



                    Hcb_sa.Visible = true;
                    try
                    {
                        Hcb_sa.Items.Clear();
                    }
                    catch (Exception ex)
                    {

                    }

                    try
                    {
                        if (l_currency.Text == "USD")
                        {
                            Hcb_sa.Items.Add("150");
                            Hcb_sa.Items.Add("300");
                            txt_hcb_max_amt.Text = "300";
                            txt_hcb_min_amt.Text = "150";
                        }
                        else
                        {
                            Hcb_sa.Items.Add("500");
                            Hcb_sa.Items.Add("1000");
                            txt_hcb_max_amt.Text = "1000";
                            txt_hcb_min_amt.Text = "500";
                        }

                        Hcb_sa.SelectedIndex = 0;
                    }
                    catch (Exception ex)
                    {

                    }

                 
                     
                        try
                        {
                            if ((Convert.ToInt16(prem_no.Text) + Convert.ToInt16(ag_cust.Text)) > 70)
                            {
                                txt_hcb_term.Text = Convert.ToString(70 - Convert.ToDouble(ag_cust.Text));
                            }
                            else
                            {
                                txt_hcb_term.Text = Convert.ToString(Convert.ToDouble(prem_no.Text));
                            }



                        }
                        catch (Exception ex)
                        {
                        }


               
                    Hcb_sa.Enabled = true;
                }
                else
                {
                    Hcb_sa.Enabled = false;

                    Hcb_sa.Items.Clear();
                    //v_hcb_sa = 0;

                    txt_hcb_term.Text = "";
                    txt_hcb_max_amt.Text = "";
                    txt_hcb_min_amt.Text = "";
                    Hcb_sa.Visible = false;
                }
            }
        }
        catch (Exception ex)
        {

        }

        try
        {
            if (cb_hdb.Checked == true)
            {
                if (Convert.ToDouble(Hcb_sa.Text) > 0)
                {
                    Hcb_sa.Text = Convert.ToDouble(Convert.ToDouble(Hcb_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
                }
            }
        }
        catch (Exception ex)
        {

        }
        common();

    }
    protected void chk_cic_CheckedChanged(object sender, EventArgs e)
    {
        lblerror.Text = "";
        lblerror.Visible = false;
        v_sa = Convert.ToDouble(Convert.ToDouble(sa.Text.Replace(",", string.Empty)));

        try
        {
            if (cb_ci.Checked == true && Convert.ToDouble(ag_cust.Text) < 18 || Convert.ToDouble(ag_cust.Text) > 64)
            {
                lblerror.Text = "Sorry, your age is not applicable for this benefit.";
                lblerror.Visible = true;
                cb_ci.Checked = false;
            }
            else
            {
                if (cb_ci.Checked == true)
                {

                    if (v_sa < 13620 && l_currency.Text == "USD")
                    {
                        lblerror.Text = "Critical Illness is not applicable if Sum Cover is Less than  13,620  USD";
                        lblerror.Visible = true;
                        cb_ci.Checked = false;
                        return;
                    }
                    else if (v_sa < 50000 && l_currency.Text == "AED")
                    {
                        lblerror.Text = "Critical Illness is not applicable if Sum Cover is Less than  50000  AED";
                        lblerror.Visible = true;
                        cb_ci.Checked = false;
                        return;
                    }
                    ci_sa.Visible = true;

                    if (l_currency.Text == "USD")
                    {
                        ci_sa.Text = "6810";
                        txt_cic_min_amt.Text = "6810";

                        try
                        {
                            if (v_sa > 2500000)
                            {
                                txt_cic_max_amt.Text = "1250000";
                            }
                            else
                            {
                                txt_cic_max_amt.Text = Convert.ToString(Convert.ToDouble(sa.Text) / 2);
                                txt_cic_max_amt.Text = Convert.ToDouble(Convert.ToDouble(txt_cic_max_amt.Text.Replace(",", string.Empty))).ToString("#,##0");
                            }

                        }
                        catch (Exception ex)
                        {

                        }
                    }
                    else
                    {
                        ci_sa.Text = "25000";
                        txt_cic_min_amt.Text = "25000";
                        try
                        {
                            if (v_sa > 9160000)
                            {
                                txt_cic_max_amt.Text = "4580000";
                            }
                            else
                            {
                                txt_cic_max_amt.Text = Convert.ToString(Convert.ToDouble(sa.Text) / 2);
                                txt_cic_max_amt.Text = Convert.ToDouble(Convert.ToDouble(txt_cic_max_amt.Text.Replace(",", string.Empty))).ToString("#,##0");
                            }

                        }
                        catch (Exception ex)
                        { }
                    }
                    ci_sa.Focus();

                    try
                    {
                        txt_cic_term.Text = Convert.ToString(Convert.ToDouble(prem_no.Text));

                    }
                    catch (Exception ex)
                    {

                    }
                }
                else
                {

                    ci_sa.Text = "";
                    ci_sa.Visible = false;
                    txt_cic_term.Text = "";
                    txt_cic_max_amt.Text = "";
                    txt_cic_min_amt.Text = "";
                }
            }
        }
        catch (Exception ex)
        { }

        try
        {
            if (cb_ci.Checked == true)
            {
                if (Convert.ToDouble(ci_sa.Text) > 0)
                {
                    ci_sa.Text = Convert.ToDouble(Convert.ToDouble(ci_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
                }

                if (Convert.ToDouble(txt_cic_min_amt.Text) > 0)
                {
                    txt_cic_min_amt.Text = Convert.ToDouble(Convert.ToDouble(txt_cic_min_amt.Text.Replace(",", string.Empty))).ToString("#,##0");
                }
                if (Convert.ToDouble(txt_cic_max_amt.Text) > 0)
                {
                    txt_cic_max_amt.Text = Convert.ToDouble(Convert.ToDouble(txt_cic_max_amt.Text.Replace(",", string.Empty))).ToString("#,##0");
                }
            }

        }
        catch (Exception ex)
        {

        }
        common();
    }
    protected void chk_woc_CheckedChanged(object sender, EventArgs e)
    {
        lblerror.Text = "";
        lblerror.Visible = false;
        try
        {
            if (cb_wp.Checked == true && Convert.ToDouble(ag_cust.Text) < 18 || Convert.ToDouble(ag_cust.Text) > 64)
            {
                lblerror.Text = "Sorry, your age is not applicable for this benefit.";
                lblerror.Visible = true;

                cb_wp.Checked = false;
            }
            else
            {

                if (cb_wp.Checked == true)
                {
                    if (Convert.ToDouble(75 - Convert.ToDouble(ag_cust.Text)) < Convert.ToDouble(txtcontributionTerm.SelectedValue))
                    {
                        txt_woc_term.Text = Convert.ToString(75 - Convert.ToDouble(ag_cust.Text));
                    }
                    else
                    {
                        txt_woc_term.Text = Convert.ToString(txtcontributionTerm.SelectedValue);
                    }

                    if (Convert.ToDouble(sa.Text) < 15000 && l_currency.Text == "USD")
                    {
                        lblerror.Text = "Waiver Of Contribution is not applicable if Sum Cover is Less than 15000  USD ";
                        lblerror.Visible = true;
                        cb_wp.Checked = false;
                        return;
                    }
                    else if (Convert.ToDouble(sa.Text) < 50000 && l_currency.Text == "AED")
                    {
                        lblerror.Text = "Waiver Of Contribution  is not applicable if Sum Cover is Less than   50000  AED ";
                        lblerror.Visible = true;
                        cb_wp.Checked = false;
                        return;
                    }


                }
                else
                {
                    txt_woc_term.Text = "";
                }
            }
        }
        catch (Exception ex)
        { }
        common();

        ScriptManager.GetCurrent(this.Page).SetFocus(this.cb_wp);
    }

    protected void chk_ad_CheckedChanged(object sender, EventArgs e)
    {
        lblerror.Text = "";
        lblerror.Visible = false;
        try
        {
            if (cb_ad.Checked == true && Convert.ToDouble(ag_cust.Text) < 18 || Convert.ToDouble(ag_cust.Text) > 64)
            {
                lblerror.Text = "Sorry, your age is not applicable for this benefit.";
                lblerror.Visible = true;
                cb_ad.Checked = false;
            }
            else
            {
                if (cb_ad.Checked == true)
                {

                    if (Convert.ToDouble(sa.Text) < 15000 && l_currency.Text == "USD")
                    {
                        lblerror.Text = "Accidental Total or Partial Permanent Disability  not applicable if Sum Cover is Less than 15000  USD ";
                        lblerror.Visible = true;
                        cb_ad.Checked = false;
                        return;
                    }
                    else if (Convert.ToDouble(sa.Text) < 50000 && l_currency.Text == "AED")
                    {
                        lblerror.Text = "Accidental Total or Partial Permanent Disability  not applicable if Sum Cover is Less than   50000  AED ";
                        lblerror.Visible = true;
                        cb_ad.Checked = false;
                        return;
                    }
                    ad_sa.Visible = true;

                    if (l_currency.Text == "USD")
                    {
                        ad_sa.Text = "15000";
                        txt_ad_min_amt.Text = "15000";

                        try
                        {
                            if (Convert.ToDouble(sa.Text) > 1634432)
                            {
                                txt_ad_max_amt.Text = "1634432";
                            }
                            else
                            {
                                txt_ad_max_amt.Text = sa.Text;
                            }

                        }
                        catch (Exception ex)
                        {

                        }

                    }
                    else
                    {
                        ad_sa.Text = "50000";
                        txt_ad_min_amt.Text = "50000";
                        try
                        {


                            if (Convert.ToDouble(sa.Text) > 6000000)
                            {
                                txt_ad_max_amt.Text = "6000000";
                            }
                            else
                            {
                                txt_ad_max_amt.Text = sa.Text;
                            }
                        }
                        catch (Exception ex)
                        {

                        }

                    }

                    ad_sa.Focus();


                    try
                    {
                        if ((Convert.ToInt16(prem_no.Text) + Convert.ToInt16(ag_cust.Text)) > 70)
                        {
                            txt_ad_term.Text = Convert.ToString(75 - Convert.ToDouble(ag_cust.Text));
                        }
                        else
                        {
                            txt_ad_term.Text = Convert.ToString(Convert.ToDouble(prem_no.Text));
                        }



                    }
                    catch (Exception ex)
                    {
                    }

                 
                }
                else
                {

                    //v_ad_sa = 0;
                    ad_sa.Text = "0";
                    txt_ad_max_amt.Text = "";
                    txt_ad_min_amt.Text = "";
                    txt_ad_term.Text = "";
                    ad_sa.Visible = false;
                }
            }
        }
        catch (Exception ex)
        {

        }

        try
        {
            if (cb_ad.Checked == true)
            {
                if (Convert.ToDouble(txt_ad_min_amt.Text) > 0)
                {
                    txt_ad_min_amt.Text = Convert.ToDouble(Convert.ToDouble(txt_ad_min_amt.Text.Replace(",", string.Empty))).ToString("#,##0");
                }

                if (Convert.ToDouble(txt_ad_max_amt.Text) > 0)
                {
                    txt_ad_max_amt.Text = Convert.ToDouble(Convert.ToDouble(txt_ad_max_amt.Text.Replace(",", string.Empty))).ToString("#,##0");
                }
                if (Convert.ToDouble(ad_sa.Text) > 0)
                {
                    ad_sa.Text = Convert.ToDouble(Convert.ToDouble(ad_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
                }
            }
        }
        catch (Exception ex)
        {

        }
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.ad_sa);
    }
    protected void chk_Fib_CheckedChanged(object sender, EventArgs e)
    {
        lblerror.Text = "";
        lblerror.Visible = false;

        try
        {
            if (cb_fib.Checked == true && Convert.ToDouble(ag_cust.Text) < 18 || Convert.ToDouble(ag_cust.Text) > 74)
            {
                lblerror.Text = "Sorry, your age is not applicable for this benefit.";
                lblerror.Visible = true;
                cb_fib.Checked = false;
            }
            else
            {
                if (cb_fib.Checked == true)
                {
                    fib_sa.Visible = true;
                    fib_trm.Visible = true;

                    //fib = 1;

                    fib_trm.Items.Clear();

                    if ((Convert.ToDouble(sa.Text)  < 15000) && l_currency.Text == "USD")
                    {
                        lblerror.Visible = true;
                        lblerror.Text = "Family Income Benefit is not applicable if Sum Cover is Less than 15000  USD ";
                        cb_fib.Checked = false;
                        return;
                    }
                    else if ((Convert.ToDouble(sa.Text)  < 50000) && l_currency.Text == "AED")
                    {
                        lblerror.Visible = true;
                        lblerror.Text = "Family Income Benefit is not applicable if Sum Cover is Less than 50000  AED ";
                        cb_fib.Checked = false;
                        return;
                    }


                    if (Convert.ToDouble(ag_cust.Text) > 60)
                    {
                        for (int i = 1; i <= Convert.ToDouble(prem_no.Text); i++)
                        {
                            fib_trm.Items.Add(i.ToString());

                        }
                    }
                    else
                    {
                        for (int i = 1; i <= Convert.ToDouble(prem_no.Text); i++)
                        {
                            fib_trm.Items.Add(i.ToString());
                        }

                    }

                    try
                    {
                        fib_trm.Text = prem_no.Text;
                    }
                    catch (Exception ex)
                    {

                    }
                }
                else
                {
                    fib_sa.Text = "0";

                    fib_sa.Visible = false;
                    fib_trm.Visible = false;

                }


                if (cb_fib.Checked == true)
                {
                    fib_sa.Visible = true;

                    if (l_currency.Text == "USD")
                    {
                        txt_fib_min_amt.Text = "300";
                        fib_sa.Text = "300";
                    }
                    else
                    {
                        txt_fib_min_amt.Text = "1000";
                        fib_sa.Text = "1000";
                    }

                    fib_sa.Focus();

                    fib_trm.Enabled = true;
                }
                else
                {
                    fib_trm.Enabled = false;
                    fib_sa.Text = "0";
                    txt_fib_min_amt.Text = "";
                    fib_sa.Visible = false;
                }

            }
        }
        catch (Exception ex)
        { }

        try
        {
            if (cb_fib.Checked == true)
            {
                if (Convert.ToDouble(fib_sa.Text) > 0)
                {
                    fib_sa.Text = Convert.ToDouble(Convert.ToDouble(fib_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
                }
            }
        }
        catch (Exception ex)
        {

        }
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.fib_sa);
    }
    protected void txt_tpd_ben_amt_TextChanged(object sender, EventArgs e)
    {

        if (cb_ptd.Checked == true)
        {
            if ((string.IsNullOrEmpty(ptd_sa.Text)))
            {
                if (l_currency.Text == "AED")
                {
                    ptd_sa.Text = "50,000";
                }
                else
                {
                    ptd_sa.Text = "15,000";
                }
            }
        }

        try
        {
            if (cb_ptd.Checked == false)
            {
                ptd_sa.Text = "";
            }

        }
        catch (Exception ex)
        {

        }

        try
        {
            if (Convert.ToDouble(ptd_sa.Text) > 0)
            {
                ptd_sa.Text = Convert.ToDouble(Convert.ToDouble(ptd_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
            }
            else
            {
                ptd_sa.Text = txt_tpd_min_amt.Text;
            }

            if (Convert.ToDouble(ptd_sa.Text) < Convert.ToDouble(txt_tpd_min_amt.Text))
            {
                ptd_sa.Text = txt_tpd_min_amt.Text;

                if (l_currency.Text == "AED")
                {
                    lblerror.Text = "Permanent Total Disability Cover can not be Less than 50000  AED ";
                }
                else
                {
                    lblerror.Text = "Permanent Total Disability Cover can not be Less than 15000  USD ";
                }
            }
            else if (Convert.ToDouble(txt_tpd_max_amt.Text) < Convert.ToDouble(ptd_sa.Text))
            {
                ptd_sa.Text = txt_tpd_max_amt.Text;
                lblerror.Text = "Permanent Total Disability Cover  can not be Greater than Maximum Cover";
            }


            try
            {

                if (Convert.ToDouble(ptd_sa.Text) > 0)
                {
                    ptd_sa.Text = Convert.ToDouble(Convert.ToDouble(ptd_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
                }
                else
                {
                    ptd_sa.Text = txt_tpd_min_amt.Text;
                }

                if (Convert.ToDouble(ptd_sa.Text) < Convert.ToDouble(txt_tpd_min_amt.Text))
                {
                    ptd_sa.Text = txt_tpd_min_amt.Text;
                }
                else if (Convert.ToDouble(txt_tpd_max_amt.Text) < Convert.ToDouble(ptd_sa.Text))
                {
                    ptd_sa.Text = txt_tpd_max_amt.Text;
                }

                if (Convert.ToDouble(ptd_sa.Text) > 0)
                {
                    ptd_sa.Text = Convert.ToDouble(Convert.ToDouble(ptd_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
                }
                ptd_sa.Text = Convert.ToDouble(Convert.ToDouble(ptd_sa.Text.Replace(",", string.Empty))).ToString("#,##0");

                if (Convert.ToDouble(ptd_sa.Text) == 0)
                {
                    ptd_sa.Text = ptd_sa.Text = txt_tpd_min_amt.Text;
                }

            }
            catch (Exception ex)
            {

            }


        }
        catch (Exception ex)
        { }
        ptd_sa.Text = Convert.ToDouble(Convert.ToDouble(ptd_sa.Text.Replace(",", string.Empty))).ToString("#,##0");

        if (Convert.ToDouble(ptd_sa.Text) == 0)
        {
            ptd_sa.Text = ptd_sa.Text = txt_tpd_min_amt.Text;
        }

        common();
    }
    protected void txt_cic_ben_amt_TextChanged(object sender, EventArgs e)
    {
        if (cb_ci.Checked == true)
        {
            if ((string.IsNullOrEmpty(ci_sa.Text)))
            {
                if (l_currency.Text == "AED")
                {
                    ci_sa.Text = "25,000";
                }
                else
                {
                    ci_sa.Text = "6,810";
                }
            }
        }

        try
        {
            if (cb_ci.Checked == false)
            {
                ci_sa.Text = "";
            }
        }
        catch (Exception ex)
        {

        }

        try
        {
            if (Convert.ToDouble(ci_sa.Text) > 0)
            {
                ci_sa.Text = Convert.ToDouble(Convert.ToDouble(ci_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
            }
            else
            {
                ci_sa.Text = txt_cic_min_amt.Text;
            }


            if (Convert.ToDouble(ci_sa.Text) < Convert.ToDouble(txt_cic_min_amt.Text))
            {
                ci_sa.Text = txt_cic_min_amt.Text;

                if (l_currency.Text == "AED")
                {
                    lblerror.Text = "Critical Illness Cover can not be Less than 25,000  AED ";
                }
                else
                {
                    lblerror.Text = "Critical Illness Cover can not be Less than 6,810  USD ";
                }

            }
            else if (Convert.ToDouble(txt_cic_max_amt.Text) < Convert.ToDouble(ci_sa.Text))
            {
                ci_sa.Text = txt_cic_max_amt.Text;
                lblerror.Text = "Critical Illness Cover can not be Greater than SumCover";
            }


            if (Convert.ToDouble(ci_sa.Text) > 0)
            {
                ci_sa.Text = Convert.ToDouble(Convert.ToDouble(ci_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
            }
        }
        catch (Exception ex)
        {

        }
        try
        {
            if (Convert.ToDouble(ci_sa.Text) > 0)
            {
                ci_sa.Text = Convert.ToDouble(Convert.ToDouble(ci_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
            }
            else
            {
                ci_sa.Text = txt_cic_min_amt.Text;
            }
            if (Convert.ToDouble(ci_sa.Text) < Convert.ToDouble(txt_cic_min_amt.Text))
            {
                ci_sa.Text = txt_cic_min_amt.Text;
            }
            else if (Convert.ToDouble(txt_cic_max_amt.Text) < Convert.ToDouble(ci_sa.Text))
            {
                ci_sa.Text = txt_cic_max_amt.Text;
            }
            if (Convert.ToDouble(ci_sa.Text) > 0)
            {
                ci_sa.Text = Convert.ToDouble(Convert.ToDouble(ci_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
            }
            if (Convert.ToDouble(ci_sa.Text) == 0)
            {
                ci_sa.Text = txt_cic_min_amt.Text;
            }
        }

        catch (Exception ex)
        {

        }
        common();
        ci_sa.Text = Convert.ToDouble(Convert.ToDouble(ci_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
        if (Convert.ToDouble(ci_sa.Text) == 0)
        {
            ci_sa.Text = txt_cic_min_amt.Text;
        }
    }
    protected void txt_adb_ben_amt_TextChanged(object sender, EventArgs e)
    {
        if (cb_adb.Checked == true)
        {
            if ((string.IsNullOrEmpty(adp_sa.Text)))
            {
                if (l_currency.Text == "AED")
                {
                    adp_sa.Text = "50,000";
                }
                else
                {
                    adp_sa.Text = "15,000";
                }
            }
        }


        try
        {
            if (cb_adb.Checked == false)
            {
                adp_sa.Text = "";
            }
        }
        catch (Exception ex)
        {

        }

        try
        {
            if (Convert.ToDouble(adp_sa.Text) > 0)
            {
                adp_sa.Text = Convert.ToDouble(Convert.ToDouble(adp_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
            }
            else
            {
                adp_sa.Text = txt_adb_min_amt.Text;
            }

            if (Convert.ToDouble(adp_sa.Text) < Convert.ToDouble(txt_adb_min_amt.Text))
            {
                adp_sa.Text = txt_adb_min_amt.Text;
                if (l_currency.Text == "AED")
                {
                    lblerror.Text = "Accidental Death Benefit Cover can not be Less than 50000  AED ";
                }

                else
                {
                    lblerror.Text = "Accidental Death Benefit Cover can not be Less than 15000  USD ";
                }
            }
            else if (Convert.ToDouble(txt_adb_max_amt.Text) < Convert.ToDouble(adp_sa.Text))
            {
                adp_sa.Text = txt_adb_max_amt.Text;
                lblerror.Text = "Accidental Death Benefit Cover can not be Greater than Maximum Cover";

            }


            if (Convert.ToDouble(adp_sa.Text) > 0)
            {
                adp_sa.Text = Convert.ToDouble(Convert.ToDouble(adp_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
            }

        }
        catch (Exception ex)
        {

        }
        try
        {
            if (Convert.ToDouble(adp_sa.Text) > 0)
            {
                adp_sa.Text = Convert.ToDouble(Convert.ToDouble(adp_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
            }
            else
            {
                adp_sa.Text = txt_adb_min_amt.Text;
            }
            if (Convert.ToDouble(adp_sa.Text) < Convert.ToDouble(txt_adb_min_amt.Text))
            {
                adp_sa.Text = txt_adb_min_amt.Text;
            }
            else if (Convert.ToDouble(txt_adb_max_amt.Text) < Convert.ToDouble(adp_sa.Text))
            {
                adp_sa.Text = txt_adb_max_amt.Text;
            }
            if (Convert.ToDouble(adp_sa.Text) > 0)
            {
                adp_sa.Text = Convert.ToDouble(Convert.ToDouble(adp_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
            }
            if (Convert.ToDouble(adp_sa.Text) == 0)
            {
                adp_sa.Text = txt_adb_min_amt.Text;
            }

        }
        catch (Exception ex)
        {

        }
        common();
        adp_sa.Text = Convert.ToDouble(Convert.ToDouble(adp_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
        if (Convert.ToDouble(adp_sa.Text) == 0)
        {
            adp_sa.Text = txt_adb_min_amt.Text;
        }

    }
    protected void txt_ad_ben_amt_TextChanged(object sender, EventArgs e)
    {


        if (cb_ad.Checked == true)
        {
            if ((string.IsNullOrEmpty(ad_sa.Text)))
            {
                if (l_currency.Text == "AED")
                {
                    ad_sa.Text = "50,000";
                }
                else
                {
                    ad_sa.Text = "15,000";
                }
            }
        }





        try
        {
            if (cb_ad.Checked == false)
            {
                ad_sa.Text = "";
            }
        }
        catch (Exception ex)
        {

        }

        try
        {
            if (Convert.ToDouble(ad_sa.Text) > 0)
            {
                ad_sa.Text = Convert.ToDouble(Convert.ToDouble(ad_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
            }
            else
            {
                ad_sa.Text = txt_ad_min_amt.Text;
            }

            if (Convert.ToDouble(ad_sa.Text) < Convert.ToDouble(txt_ad_min_amt.Text))
            {
                ad_sa.Text = txt_ad_min_amt.Text;

                if (l_currency.Text == "AED")
                {
                    lblerror.Text = "Accidental Total or Partial Permanent Disability can not be Less than 50000  AED ";
                }
                else
                {
                    lblerror.Text = "Accidental Total or Partial Permanent Disability can not be Less than 15000  USD ";
                }
            }
            else if (Convert.ToDouble(txt_ad_max_amt.Text) < Convert.ToDouble(ad_sa.Text))
            {
                ad_sa.Text = txt_ad_max_amt.Text;
                lblerror.Text = "Accidental Total or Partial Permanent Disability Cover can not be Greater than Maximum Cover";
            }

            if (Convert.ToDouble(ad_sa.Text) > 0)
            {
                ad_sa.Text = Convert.ToDouble(Convert.ToDouble(ad_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
            }

        }
        catch (Exception ex)
        {

        }
        try
        {
            if (Convert.ToDouble(ad_sa.Text) > 0)
            {
                ad_sa.Text = Convert.ToDouble(Convert.ToDouble(ad_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
            }
            else
            {
                ad_sa.Text = txt_ad_min_amt.Text;
            }
            if (Convert.ToDouble(ad_sa.Text) < Convert.ToDouble(txt_ad_min_amt.Text))
            {
                ad_sa.Text = txt_ad_min_amt.Text;
            }
            else if (Convert.ToDouble(txt_ad_max_amt.Text) < Convert.ToDouble(ad_sa.Text))
            {
                ad_sa.Text = txt_ad_max_amt.Text;
            }
            if (Convert.ToDouble(ad_sa.Text) > 0)
            {
                ad_sa.Text = Convert.ToDouble(Convert.ToDouble(ad_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
            }
            if (Convert.ToDouble(ad_sa.Text) == 0)
            {
                ad_sa.Text = txt_ad_min_amt.Text;
            }
        }
        catch (Exception ex)
        {

        }
        common();
        ad_sa.Text = Convert.ToDouble(Convert.ToDouble(ad_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
        if (Convert.ToDouble(ad_sa.Text) == 0)
        {
            ad_sa.Text = txt_ad_min_amt.Text;
        }
    }
    protected void txt_fib_ben_amt_TextChanged(object sender, EventArgs e)
    {

        if (cb_fib.Checked == true)
        {
            if ((string.IsNullOrEmpty(adp_sa.Text)))
            {
                if (l_currency.Text == "AED")
                {
                    fib_sa.Text = "1,000";
                }
                else
                {
                    fib_sa.Text = "300";
                }
            }
        }


        try
        {
            if (cb_fib.Checked == false)
            {
                fib_sa.Text = "";
            }
        }
        catch (Exception ex)
        {

        }

        try
        {
            if (Convert.ToDouble(fib_sa.Text) > 0)
            {
                fib_sa.Text = Convert.ToDouble(Convert.ToDouble(fib_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
            }
            else
            {
                fib_sa.Text = txt_fib_min_amt.Text;
                fib_sa.Text = Convert.ToDouble(Convert.ToDouble(fib_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
            }

            if (Convert.ToDouble(fib_sa.Text) < Convert.ToDouble(txt_fib_min_amt.Text))
            {
                fib_sa.Text = txt_fib_min_amt.Text;
                if (l_currency.Text == "AED")
                {
                    lblerror.Text = "Family Income Benefit Cover  can not be Less than 1000 AED ";
                }
                else
                {
                    lblerror.Text = "Family Income Benefit Cover can not be Less than 300 USD ";
                }
            }
            else if (Convert.ToDouble(fib_sa.Text) > Convert.ToDouble(sa.Text))
            {
                fib_sa.Text = sa.Text;
                lblerror.Text = "Family Income Benefit Cover can not be Greater than SumCover";
            }

            if (Convert.ToDouble(fib_sa.Text) > 0)
            {
                fib_sa.Text = Convert.ToDouble(Convert.ToDouble(fib_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
            }
        }
        catch (Exception ex)
        {

        }


        try
        {
            fib_sa.Text = Convert.ToDouble(fib_sa.Text.Replace(",", string.Empty)).ToString();

            if (Convert.ToInt32(fib_sa.Text) > 0)
            {
                fib_sa.Text = Convert.ToDouble(Convert.ToDouble(fib_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
            }
            else
            {
                fib_sa.Text = txt_fib_min_amt.Text;
                fib_sa.Text = Convert.ToDouble(Convert.ToDouble(fib_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
            }
            if (Convert.ToDouble(fib_sa.Text) < Convert.ToDouble(txt_fib_min_amt.Text))
            {
                fib_sa.Text = txt_fib_min_amt.Text;
                fib_sa.Text = Convert.ToDouble(Convert.ToDouble(fib_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
            }
            else if (Convert.ToDouble(fib_sa.Text) > Convert.ToDouble(sa.Text))
            {
                fib_sa.Text = sa.Text;
                fib_sa.Text = Convert.ToDouble(Convert.ToDouble(fib_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
            }
            if (Convert.ToInt32(fib_sa.Text.Replace(",", string.Empty)) > 0)
            {
                fib_sa.Text = Convert.ToDouble(Convert.ToDouble(fib_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
            }
        }
        catch (Exception ex)
        {

        }
        common();
    }

    protected void fib_trm_SelectedIndexChanged(object sender, EventArgs e)
    {
        common();
    }




   
    protected void txt_adb_term_TextChanged(object sender, EventArgs e)
    {

    }
    protected void txt_adb_min_amt_TextChanged(object sender, EventArgs e)
    {

    }
    protected void txt_adb_max_amt_TextChanged(object sender, EventArgs e)
    {

    }

    protected void chk_adb_CheckedChanged(object sender, EventArgs e)
    {


        lblerror.Text = "";
        lblerror.Visible = false;
        try
        {
            if (cb_adb.Checked == true && Convert.ToDouble(ag_cust.Text) < 18 || Convert.ToDouble(ag_cust.Text) > 64)
            {
                lblerror.Text = "Sorry, your age is not applicable for this benefit.";
                lblerror.Visible = true;
                cb_adb.Checked = false;
            }
            else
            {
                if (cb_adb.Checked == true)
                {

                    if (Convert.ToDouble(sa.Text) < 15000 && l_currency.Text == "USD")
                    {
                        lblerror.Text = "Accidental Death Benefit not applicable if Sum Cover is Less than 15000  USD ";
                        lblerror.Visible = true;
                        cb_adb.Checked = false;
                        return;
                    }
                    else if (Convert.ToDouble(sa.Text) < 50000 && l_currency.Text == "AED")
                    {
                        lblerror.Text = "Accidental Death Benefit  not applicable if Sum Cover is Less than   50000  AED ";
                        lblerror.Visible = true;
                        cb_adb.Checked = false;
                        return;
                    }
                    adp_sa.Visible = true;

                    if (l_currency.Text == "USD")
                    {
                        adp_sa.Text = "15000";
                        txt_adb_min_amt.Text = "15000";

                        try
                        {
                            if (Convert.ToDouble(sa.Text) > 1634432)
                            {
                                txt_adb_max_amt.Text = "1634432";
                            }
                            else
                            {
                                txt_adb_max_amt.Text = sa.Text;
                            }

                        }
                        catch (Exception ex)
                        {

                        }

                    }
                    else
                    {
                        adp_sa.Text = "50000";
                        txt_adb_min_amt.Text = "50000";
                        try
                        {


                            if (Convert.ToDouble(sa.Text) > 6000000)
                            {
                                txt_adb_max_amt.Text = "6000000";
                            }
                            else
                            {
                                txt_adb_max_amt.Text = sa.Text;
                            }
                        }
                        catch (Exception ex)
                        {

                        }

                    }

                    adp_sa.Focus();


                    try
                    {
                        if ((Convert.ToInt16(prem_no.Text) + Convert.ToInt16(ag_cust.Text)) > 75)
                        {
                            txt_adb_term.Text = Convert.ToString(75 - Convert.ToDouble(ag_cust.Text));
                        }
                        else
                        {
                            txt_adb_term.Text = Convert.ToString(Convert.ToDouble(prem_no.Text));
                        }



                    }
                    catch (Exception ex)
                    {
                    }
                }
                else
                {

                    //v_ad_sa = 0;
                    adp_sa.Text = "0";
                    txt_adb_max_amt.Text = "";
                    txt_adb_min_amt.Text = "";
                    txt_adb_term.Text = "";
                    adp_sa.Visible = false;
                }
            }
        }
        catch (Exception ex)
        {

        }

        try
        {
            if (cb_adb.Checked == true)
            {
                if (Convert.ToDouble(txt_adb_min_amt.Text) > 0)
                {
                    txt_adb_min_amt.Text = Convert.ToDouble(Convert.ToDouble(txt_adb_min_amt.Text.Replace(",", string.Empty))).ToString("#,##0");
                }

                if (Convert.ToDouble(txt_adb_max_amt.Text) > 0)
                {
                    txt_adb_max_amt.Text = Convert.ToDouble(Convert.ToDouble(txt_adb_max_amt.Text.Replace(",", string.Empty))).ToString("#,##0");
                }
                if (Convert.ToDouble(adp_sa.Text) > 0)
                {
                    adp_sa.Text = Convert.ToDouble(Convert.ToDouble(adp_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
                }
            }
        }
        catch (Exception ex)
        {

        }
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.adp_sa);
    }
}