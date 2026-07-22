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
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Xml;
using Microsoft.Office.Core;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Threading;
using System.Collections;
using System.Configuration;

public partial class TermPlans_Default : System.Web.UI.Page
{
    public int Nationality_Discount, Nationality_Discount2 = 0;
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
    string resident_exclu = "";
    string resident_exclu2 = "";
    public string travel_Res_path;
    public int Resident_exclu;
    public int Resident_exclu_life2;
    public int Resident_exclu2_life2;
    string resident_exclu_name = "";
    string resident_exclu_name2 = "";
    string Exc_id = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();
    int year, month, day;
    int year2, month2, day2;
    DBfuction db_func = new DBfuction();

    string sqlconn = ConfigurationManager.ConnectionStrings["SqlDBCon"].ConnectionString;

    string bconn = ConfigurationManager.ConnectionStrings["SqlDBCon"].ConnectionString;



    OleDbConnection mycon = new OleDbConnection();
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

        Label2.Visible = false;

        DateTime tnow = DateTime.Now;
        ArrayList AlYear = new ArrayList();
        Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
        int i;

        DBfuction db_func = new DBfuction();
        OleDbDataReader prod_dr;
        String SqlQuery = "";
        mycon = new OleDbConnection(sqlconn);
        OleDbCommand cmd = new OleDbCommand();



        if (IsPostBack == false)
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
        }



        if (!this.IsPostBack)
        {
            int cyear = Convert.ToInt16(DateTime.Now.Year - 75);
            int Eyear = Convert.ToInt16(DateTime.Now.Year - 17);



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
                DropMonth.SelectedValue = "1";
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


            try
            {


                DropYear2.DataSource = AlYear;
                DropYear2.DataBind();
                DropYear2.SelectedValue = "1981";
                DropMonth2.DataSource = AlMonth;
                DropMonth2.DataBind();
                DropMonth2.SelectedValue = "1";
                year = Int32.Parse(DropYear2.SelectedValue);
                month = DateTime.ParseExact(DropMonth2.SelectedValue, "MMM", CultureInfo.InvariantCulture).Month;
                BindDays2(year, month);
                DropDay2.SelectedValue = "1";
                day = Int32.Parse(DropDay2.SelectedValue);
                Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
                string Bdate = month + "/" + day + "/" + year;
                ag_cust2.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate, CultureInfo.InvariantCulture)));
            }
            catch
            {
                BindDays2(year, month);
                DropDay2.SelectedValue = "1";
                day = Int32.Parse(DropDay2.SelectedValue);
                string Bdate = month + "/" + day + "/" + year;
                ag_cust2.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate, CultureInfo.InvariantCulture)));
            }


        }



        if (IsPostBack == false)
        {
            try
            {
                string uname;
                uname = Convert.ToString(Session["disb_uid"]);

                Label2.Visible = false;

                string physicalPath = HttpContext.Current.Request.MapPath(@"~\App_Data\illustTerm1.mdb");

                //salman
                string cconn1 = ConfigurationManager.ConnectionStrings["Microsoft_Jet_OLEDB"].ConnectionString;

                string bconn = cconn1 + physicalPath + "";
                //string bconn = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + physicalPath + "";


                OleDbConnection myconnection = new OleDbConnection();
                myconnection = new OleDbConnection(bconn);
                string prod_sqry;
                OleDbCommand prod_mCmmd = new OleDbCommand();
                //   OleDbDataReader prod_dr;
                System.Web.UI.WebControls.ListItem item = new System.Web.UI.WebControls.ListItem();
                int a = 0;

                try
                {
                    mycon.Open();
                    prod_sqry = "";
                    prod_sqry = "Select Term_product_master.id,Term_product_master.name from Term_product_master inner join Term_Product_user_master on  Term_product_master.id=Term_Product_user_master.Product_Id where Username='" + Session["disb_uid"] + "' order by Term_product_master.id asc ";
                    prod_mCmmd = new OleDbCommand(prod_sqry, mycon);
                    prod_dr = prod_mCmmd.ExecuteReader();

                    while (prod_dr.Read())
                    {
                        ddl_plan_type.Items.Add(new System.Web.UI.WebControls.ListItem(prod_dr[1].ToString(), prod_dr[0].ToString(), true));
                    }

                    prod_mCmmd.Cancel();
                    mycon.Close();
                    Label2.Visible = false;
                }
                catch (Exception ex)
                {
                    Label2.Text = "Error Reported! ";
                    Label2.Visible = true;

                }
            }
            catch (Exception ex)
            {

            }

            try
            {
                ddl_plan_type.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
            }

            ddl_plan_type.Focus();

            OB = 0;

            try
            {
                //salman
                string cconn1 = ConfigurationManager.ConnectionStrings["Microsoft_Jet_OLEDB"].ConnectionString;

                string physicalPath3 = HttpContext.Current.Request.MapPath(@"~\App_Data\dbterm.mdb");
                string cconn = cconn1 + physicalPath3 + " ";
                //string cconn = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + physicalPath3 + " ";

                OleDbConnection myconnection1 = new OleDbConnection();
                myconnection1 = new OleDbConnection(cconn);
                string prod_sqry;
                OleDbCommand prod_mCmmd = new OleDbCommand();
                //OleDbDataReader prod_dr;
                System.Web.UI.WebControls.ListItem item;
                int a = 0;

                if (Session["Distributor"].ToString() == "1")
                {
                    myconnection1.Open();
                    prod_sqry = "";
                    prod_sqry = "Select reg_nm,reg_nm from regional ";
                    prod_mCmmd = new OleDbCommand(prod_sqry, myconnection1);
                    prod_dr = prod_mCmmd.ExecuteReader();

                    while (prod_dr.Read())
                    {
                        DropCountry.Items.Add(new System.Web.UI.WebControls.ListItem(prod_dr[1].ToString(), prod_dr[0].ToString(), true));
                    }

                    prod_mCmmd.Cancel();
                    myconnection1.Close();
                    Label2.Visible = false;

                    myconnection1.Open();
                    prod_sqry = "";
                    prod_sqry = "Select reg_nm,reg_nm from regional  where reg_id=0 ";
                    prod_mCmmd = new OleDbCommand(prod_sqry, myconnection1);
                    prod_dr = prod_mCmmd.ExecuteReader();

                    while (prod_dr.Read())
                    {
                        dropcountry2.Items.Add(new System.Web.UI.WebControls.ListItem(prod_dr[1].ToString(), prod_dr[0].ToString(), true));
                    }

                    prod_mCmmd.Cancel();
                    myconnection1.Close();
                    Label2.Visible = false;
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
                        dropcountry2.Items.Add(new System.Web.UI.WebControls.ListItem(prod_dr[1].ToString(), prod_dr[0].ToString(), true));
                    }

                    prod_mCmmd.Cancel();
                    myconnection1.Close();
                    Label2.Visible = false;
                }

                dropNationality2.Items.Clear();

                myconnection1.Open();
                prod_sqry = "";
                prod_sqry = "Select nationality_nm,nationality_nm from Nationality order by Nat_id ";
                prod_mCmmd = new OleDbCommand(prod_sqry, myconnection1);
                prod_dr = prod_mCmmd.ExecuteReader();
                while (prod_dr.Read())
                {
                    DropNationality.Items.Add(new System.Web.UI.WebControls.ListItem(prod_dr[1].ToString(), prod_dr[0].ToString(), true));

                    dropNationality2.Items.Add(new System.Web.UI.WebControls.ListItem(prod_dr[1].ToString(), prod_dr[0].ToString(), true));
                    DropBirth.Items.Add(new System.Web.UI.WebControls.ListItem(prod_dr[1].ToString(), prod_dr[0].ToString(), true));
                    DropBirth2.Items.Add(new System.Web.UI.WebControls.ListItem(prod_dr[1].ToString(), prod_dr[0].ToString(), true));
                }
                prod_mCmmd.Cancel();
                myconnection1.Close();
                Label2.Visible = false;


                try
                {

                    myconnection1.Open();
                    prod_sqry = "";
                    prod_sqry = "Select reg_ID from regional where  reg_nm ='" + DropCountry.Text + "' ";
                    prod_mCmmd = new OleDbCommand(prod_sqry, myconnection1);
                    prod_dr = prod_mCmmd.ExecuteReader();
                    while (prod_dr.Read())
                    {
                        Session["Resident_Id"] = Convert.ToInt16(prod_dr[0]);
                    }
                    myconnection1.Close();

                    prod_mCmmd.Cancel();
                }
                catch
                {

                }

                Session["Resident"] = DropCountry.Text;



            }
            catch (Exception ex)
            {
                Label2.Text = "Error Reported! ";
                Label2.Visible = true;
            }










            try
            {
                try
                {
                    cb_ad.Checked = false;
                    cb_ci.Checked = false;
                    cb_ptd.Checked = false;
                    cb_wp.Checked = false;
                    cb_adb.Checked = false;
                    cb_fib.Checked = false;
                }
                catch (Exception ex)
                {

                }

                if (ddl_plan_type.SelectedValue == "2")
                {
                    grth.Visible = true;
                    lbl_growth_rate.Visible = true;

                    cb_ad.Checked = false;
                    cb_fib.Checked = false;
                    cb_ad.Visible = false;
                    txt_ad_term.Visible = false;
                    ad_sa.Visible = false;
                    TextBox3.Visible = false;
                    txt_ad_min_amt.Visible = false;
                    txt_ad_max_amt.Visible = false;
                    DropDownList1.Visible = false;
                    DropDownList2.Visible = false;
                    txt_fib_max_amt.Visible = false;
                    txt_fib_min_amt.Visible = false;
                    TextBox12.Visible = false;
                    fib_sa.Visible = false;
                    fib_trm.Visible = false;
                    cb_fib.Visible = false;
                }

                else
                {
                    grth.Visible = false;
                    lbl_growth_rate.Visible = false;
                    cb_ad.Checked = false;
                    cb_fib.Checked = false;
                    cb_ad.Visible = true;
                    txt_ad_term.Visible = true;
                    //ad_sa.Visible = true;
                    txt_ad_min_amt.Visible = true;
                    txt_ad_max_amt.Visible = true;
                    DropDownList1.Visible = true;
                    DropDownList2.Visible = true;
                    txt_fib_max_amt.Visible = true;
                    txt_fib_min_amt.Visible = true;
                    fib_sa.Visible = true;
                    cb_fib.Visible = true;
                    fib_trm.Visible = true;
                }
                term_calculate();
            }
            catch (Exception ex)
            {

            }

        }

        if ((Session["disb_uid"].ToString().ToUpper() == "ADIB"))
        {
            CheckBox1.Visible = false;
        }


    }

    protected void btn_generate_Click(object sender, EventArgs e)
    {
        Label2.Visible = false;

        try
        {
            FileInfo fileinformation;
            string sDirectory = Server.MapPath("~/TermPlans/doc/");
            string[] sFilenames = Directory.GetFiles(sDirectory);


            foreach (string File1 in sFilenames)
            {

                fileinformation = new FileInfo(File1);

                if (fileinformation.CreationTime <= DateTime.Now.AddDays(-1))
                {
                    fileinformation.Delete();
                }

            }

        }

        catch
        {

        }

        try
        {

            FileInfo fileinformation;
            string sDirectory = Server.MapPath("~/TermPlans/merge/");
            string[] sFilenames = Directory.GetFiles(sDirectory);

            foreach (string File1 in sFilenames)
            {

                fileinformation = new FileInfo(File1);

                if (fileinformation.CreationTime <= DateTime.Now.AddDays(-1))
                {
                    fileinformation.Delete();
                }

            }


        }
        catch
        {

        }

        try
        {
            FileInfo fileinformation;
            string sDirectory = Server.MapPath("~/TermPlans/Output/");
            string[] sFilenames = Directory.GetFiles(sDirectory);


            foreach (string File1 in sFilenames)
            {

                fileinformation = new FileInfo(File1);

                if (fileinformation.CreationTime <= DateTime.Now.AddDays(-1))
                {
                    fileinformation.Delete();
                }

            }

        }

        catch
        {

        }


        //if (ddl_plan_type.SelectedValue == "2")
        //{
        //    plan_code = "DTS+";
        //}
        //else
        //{
        plan_code = "LTP+";
        //}

        if ((txt_name.Text).Trim() == "")
        {
            Label2.Visible = true;
            Label2.Text = "Please enter your name";
            txt_name.Focus();
            return;
        }
        if (ddl_plan_type.Text == "")
        {
            Label2.Text = "Please select a Plan";
            ddl_plan_type.Focus();
            return;
        }

        if ((ag_cust.Text).Trim() == "")
        {
            Label2.Visible = true;
            Label2.Text = "Please enter valid age for Life 1";
            DropDay.Focus();
            return;
        }


        if (CheckBox1.Checked == true)
        {
            if (ag_cust2.Text == "")
            {
                Label2.Text = "Please enter valid age for Life 2";
                DropDay2.Focus();
                return;
            }


        }


        if (Convert.ToInt16(ag_cust.Text) < 18)
        {
            Label2.Text = "Please select valid age";
            Label2.Visible = true;
            DropDay2.Focus();
            return;
        }
        if (CheckBox1.Checked == true)
        {
            if ((txt_name2.Text).Trim() == "")
            {
                Label2.Visible = true;
                Label2.Text = "Please enter the name for Life 2";
                txt_name2.Focus();
                return;
            }
            if (Convert.ToInt16(ag_cust2.Text) < 18)
            {
                Label2.Visible = true;
                Label2.Text = "Please enter valid age for Life 2";
                DropDay2.Focus();
                return;
            }
        }
        if (cb_ci.Checked == true)
        {
            if (!string.IsNullOrEmpty(ci_sa.Text))
            {
                v_ci_sa = Convert.ToDouble(ci_sa.Text.Replace(",", string.Empty));
            }

            if (v_ci_sa < 15000 && l_currency.Text == "USD")
            {
                Label2.Text = "Critical Illness Cover can not be Less than 15,000  USD";
                ci_sa.Text = "15,000";
                return;
            }
            else if (v_ci_sa < 50000 && l_currency.Text == "AED")
            {
                Label2.Text = "Critical Illness Cover can not be Less than 50,000  AED";
                ci_sa.Text = "50,000";
                return;
            }
        }
        if (cb_ptd.Checked == true)
        {

            if (!string.IsNullOrEmpty(ptd_sa.Text))
            {
                v_ptd_sa = Convert.ToDouble(ptd_sa.Text.Replace(",", string.Empty));
            }

            if (v_ptd_sa < 15000 && l_currency.Text == "USD")
            {
                Label2.Text = "Permanent Total Disability Cover can not be Less than 15,000  USD";
                ptd_sa.Text = "15,000";
                ptd_sa.Focus();
                return;
            }
            else if (v_ptd_sa < 50000 && l_currency.Text == "AED")
            {
                Label2.Text = "Permanent Total Disability Cover can not be Less than 50,000  AED";
                ptd_sa.Text = "50,000";
                ptd_sa.Focus();
                return;
            }
        }
        if (cb_adb.Checked == true)
        {
            if (!string.IsNullOrEmpty(adp_sa.Text))
            {
                v_adb_sa = Convert.ToDouble(adp_sa.Text.Replace(",", string.Empty));
            }

            if (v_adb_sa < 15000 && l_currency.Text == "USD")
            {
                Label2.Text = "Accidental Death Benefit Cover  can not be Less than 15,000  USD";
                adp_sa.Text = "15,000";
                adp_sa.Focus();
                return;
            }
            else if (v_adb_sa < 50000 && l_currency.Text == "AED")
            {
                Label2.Text = "Accidental Death Benefit Cover  can not be Less than 50,000  AED";
                adp_sa.Text = "50,000";
                adp_sa.Focus();
                return;
            }

        }

        if (cb_ad.Checked == true)
        {

            if (!string.IsNullOrEmpty(ad_sa.Text))
            {
                v_ad_sa = Convert.ToDouble(ad_sa.Text.Replace(",", string.Empty));
            }

            if (v_ad_sa < 15000 && l_currency.Text == "USD")
            {
                Label2.Text = "Accidental Total or Partial Permanent Disability Cover can not be Less than 15,000  USD";
                ad_sa.Text = "15,000";
                ad_sa.Focus();
                return;
            }
            else if (v_ad_sa < 50000 && l_currency.Text == "AED")
            {
                Label2.Text = "Accidental Total or Partial Permanent Disability Cover can not be Less than 50,000  AED";
                ad_sa.Text = "50,000";
                ad_sa.Focus();
                return;
            }
        }

        if (cb_fib.Checked == true)
        {
            if (!string.IsNullOrEmpty(fib_sa.Text))
            {

                v_fib_cont = Convert.ToDouble(fib_sa.Text.Replace(",", string.Empty));
            }


            if (Convert.ToDouble(v_fib_cont) < 300 && l_currency.Text == "USD")
            {
                Label2.Text = "Family Income Benefit Cover can not be Less than 300 USD ";
                fib_sa.Text = "300";
                fib_sa.Focus();
                return;
            }
            if (Convert.ToDouble(v_fib_cont) < 1000 && l_currency.Text == "AED")
            {

                Label2.Text = "Family Income Benefit Cover can not be Less than 1000 AED ";
                fib_sa.Text = "1,000";
                fib_sa.Focus();
                return;
            }

        }


        Termcalc term_cal = new Termcalc();
        DBfuction db_function = new DBfuction();

        age2 = 0;
        Nationality_Discount2 = 0;
        int jointLife;
        if (CheckBox1.Checked == true)
        {
            jointLife = 1;
        }
        else
        {
            jointLife = 0;
        }

        if (rbl_Smoker.Items[1].Selected == true)
        {
            v_smoker = 1;
        }
        else if (rbl_Smoker.Items[0].Selected == true)
        {
            v_smoker = 0;
        }

        if (rbl_Smoker2.Items[1].Selected == true)
        {
            v_smoker1 = 1;
        }
        else if (rbl_Smoker.Items[0].Selected == true)
        {
            v_smoker1 = 0;
        }

        if (rbl_gender.Items[0].Selected == true)
        {
            v_gender = 0;
        }
        else
        {
            v_gender = 1;
        }

        if (rbl_gender2.Items[0].Selected == true)
        {
            v_gender1 = 0;
        }
        else
        {
            v_gender1 = 1;
        }

        Nationality_Discount = 0;
        Nationality_Discount2 = 0;
        string str = "";
        string Condition = "";



        //string str = "select rate_disc from Nationality ";
        //string Condition = "nationality_nm ='" + DropNationality.Text + "'";
        //Nationality_Discount = Convert.ToInt32(db_function.ReadRow(str, Condition).Rows[0][0]);

        if (jointLife == 1)
        {
            //str = "select rate_disc from Nationality ";
            //Condition = "nationality_nm ='" + dropNationality2.Text + "'";
            //Nationality_Discount2 = Convert.ToInt32(db_function.ReadRow(str, Condition).Rows[0][0]);

            age2 = Convert.ToInt16(ag_cust2.Text);
        }

        age = Convert.ToInt16(ag_cust.Text); ;

        v_sa = Convert.ToDouble(sa.Text.Replace(",", string.Empty));

        if (cb_wp.Checked == true)
        {
            woc_e = 1;
        }

        else
        {
            woc_e = 0;
        }

        if (cb_ci.Checked == true)
        {
            ci = 1;
            v_ci_sa = Convert.ToDouble(ci_sa.Text.Replace(",", string.Empty));
        }

        else
        {
            ci = 0;
            v_ci_sa = 0;
        }
        if (cb_ptd.Checked == true)
        {
            ptd = 1;
            v_ptd_sa = Convert.ToDouble(ptd_sa.Text.Replace(",", string.Empty));
        }
        else
        {
            ptd = 0;
            v_ptd_sa = 0;
        }

        if (cb_adb.Checked == true)
        {
            adb = 1;
            v_adb_sa = Convert.ToDouble(adp_sa.Text.Replace(",", string.Empty));
        }
        else
        {
            adb = 0;
            v_adb_sa = 0;

        }

        if (cb_ad.Checked == true)
        {
            atptd = 1;
            v_ad_sa = Convert.ToDouble(ad_sa.Text.Replace(",", string.Empty));
        }
        else
        {
            atptd = 0;
            v_ad_sa = 0;
        }

        if (cb_fib.Checked == true)
        {
            fib = 1;
            fib_term = Convert.ToInt32(fib_trm.Text);
            v_fib_cont = Convert.ToDouble(fib_sa.Text.Replace(",", string.Empty));
        }
        else
        {
            fib = 0;
            fib_term = 0;

        }
        int frequency = Convert.ToInt32(l_frequency.SelectedValue);
        int growthRate = 0;
        if (plan_code == "LTP+")
        {
            growthRate = 0;
        }
        else if (plan_code == "DTS+")
        {
            growthRate = Convert.ToInt32(grth.Text);
        }
        int term = Convert.ToInt16(prem_no.Text);
        string currency = l_currency.Text;
        Panel2.Enabled = true;
        int Cterm = Convert.ToInt16(txtContrbutionTerm.Text);

        Boolean bln_Non_Resident_term = false;
        if (Convert.ToString(DropCountry.Text.ToUpper()) != "UAE")
        {
            bln_Non_Resident_term = true;
            Nationality_Discount = 0;
            Nationality_Discount2 = 0;
        }



        Boolean non_resident = false;
        double p_load = 0;
        double pptd_load = 0;

        if ((Convert.ToString(DropCountry.Text.ToUpper()) == "INDIA") || (Convert.ToString(DropCountry.Text.ToUpper()) == "PAKISTAN"))
        {
            p_load = 55;

            if (v_ptd_sa > 0)
            {
                pptd_load = 55;
            }

        }
        else
        {
            p_load = 0;
        }

        if ((v_sa >= 350000) && (v_sa < 500000) && (currency == "AED"))
        {
            p_load = p_load + 30;
        }
        else if ((v_sa >= 1000000) && (currency == "AED"))
        {
            p_load = p_load - 15;
        }


        if ((v_sa >= 100000) && (v_sa < 136203) && (currency == "USD"))
        {
            p_load = p_load + 30;
        }
        else if ((v_sa >= 272406) && (currency == "USD"))
        {
            p_load = p_load - 15;
        }

        //p1.Value = 20;
        txtcontribution.Text = Convert.ToInt32(term_cal.calcNew(plan_code, jointLife, frequency, growthRate, age, term, v_gender, v_smoker, v_sa, p_load, 0, currency, Nationality_Discount, woc_e, ci, ptd, adb, atptd, fib, fib_term, v_ci_sa, 0, 0, Convert.ToInt32(v_ptd_sa), pptd_load, 0, Convert.ToInt32(v_adb_sa), 0, 0, Convert.ToInt32(v_ad_sa), 0, 0, Convert.ToInt32(v_fib_cont), 0, 0, age2, v_gender1, v_smoker1, Nationality_Discount2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, Convert.ToInt16(cmbwoc.SelectedIndex), 0, 0, 0, 0, bln_Non_Resident_term, Cterm)).ToString();
        txtcontribution.Enabled = false;
        txtcontribution.Text = Convert.ToDouble(Convert.ToDouble(txtcontribution.Text.Replace(",", string.Empty))).ToString("#,##0");

        ddl_plan_type.Enabled = false;
        Panel22.Enabled = false;
        Panel21.Enabled = false;
        Panel1.Enabled = false;
        CheckBox1.Enabled = false;
        btnrecall.Visible = true;
        btnillust.Visible = true;
        btn_generate.Visible = false;
        //p1.Value = 100;  



        //resident_exclu_name2 = "";
        //resident_exclu_name = "";
        //Resident_exclu = 0;
        //Resident_exclu_life2 = 0;
        //Resident_exclu2_life2 = 0;



        //    str = "select Resident_Exclu from Nationality ";
        //    Condition = "nationality_nm ='" + DropNationality.Text + "'";
        //    Resident_exclu = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);

        //    if (Resident_exclu == 1)
        //    {
        //        resident_exclu_name = DropNationality.Text;
        //    }

        //    if (Resident_exclu == 0)
        //    {
        //        str = "select Resident_Exclu from Nationality ";
        //        Condition = "nationality_nm ='" + DropBirth.Text + "'";
        //        Resident_exclu = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);

        //        if (Resident_exclu == 1)
        //        {
        //            resident_exclu_name = DropBirth.Text;
        //        }

        //    }
        //    else
        //    {
        //        int Resident_exclu2 = 0;
        //        str = "select Resident_Exclu from Nationality ";
        //        Condition = "nationality_nm ='" + DropBirth.Text + "'";
        //        Resident_exclu2 = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);

        //        if (Resident_exclu2 == 1)
        //        {

        //            if (DropNationality.Text == DropBirth.Text)
        //            {
        //                resident_exclu_name = DropNationality.Text;
        //            }
        //            else
        //            {
        //                resident_exclu_name = DropNationality.Text + " / " + DropBirth.Text;
        //            }

        //        }

        //    }


        //    if (CheckBox1.Checked == true)
        //    {
        //        str = "select Resident_Exclu from Nationality ";
        //        Condition = "nationality_nm ='" + dropNationality2.Text + "'";
        //        Resident_exclu_life2 = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);
        //        if (Resident_exclu_life2 == 1)
        //        {
        //            resident_exclu_name2 = dropNationality2.Text;
        //        }



        //        if (Resident_exclu_life2 == 0)
        //        {
        //            str = "select Resident_Exclu from Nationality ";
        //            Condition = "nationality_nm ='" + DropBirth2.Text + "'";
        //            Resident_exclu_life2 = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);
        //            if (Resident_exclu_life2 == 1)
        //            {
        //                resident_exclu_name2 =  DropBirth2.Text;
        //            }

        //        }

        //        else
        //        {
        //            int Resident_exclu2 = 0;
        //            str = "select Resident_Exclu from Nationality ";
        //            Condition = "nationality_nm ='" + DropBirth2.Text + "'";
        //            Resident_exclu2 = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);

        //            if (Resident_exclu2 == 1)
        //            {


        //                if (dropNationality2.Text == DropBirth2.Text)
        //                {
        //                    resident_exclu_name2 = dropNationality2.Text;
        //                }
        //                else
        //                {
        //                    resident_exclu_name2 = dropNationality2.Text + " / " + DropBirth2.Text;
        //                }


        //            }


        //        }

        //    }

        //    if (Resident_exclu == 1 || Resident_exclu_life2 == 1)
        //    {

        //        try
        //        {
        //            TravelExc();

        //        }
        //        catch
        //        {

        //        }


        //        string strPathTravel = Server.MapPath("~/TermPlans/Reports/");

        //        if (CheckBox1.Checked == true)
        //        {
        //            if (Convert.ToString(ddl_plan_type.SelectedItem) == "BAITY PLUS")
        //            {
        //                strPathTravel += @"SubRptBaityPlusTravAndResJOINT.rdlc";
        //            }
        //            else if (Convert.ToString(ddl_plan_type.SelectedItem) == "HEMAYA PLUS")
        //            {
        //                strPathTravel += @"SubRptHemayaPlusTravAndResJOINT.rdlc";
        //            }

        //        }
        //        else
        //        {
        //            if (Convert.ToString(ddl_plan_type.SelectedItem) == "BAITY PLUS")
        //            {
        //                strPathTravel += @"SubRptBaityPlusTravAndRes.rdlc";
        //            }
        //            else if (Convert.ToString(ddl_plan_type.SelectedItem) == "HEMAYA PLUS")
        //            {
        //                strPathTravel += @"SubRptHemayaPlusTravAndRes.rdlc";
        //            }

        //        }



        //        ReportViewer2.LocalReport.ReportPath = strPathTravel;
        //        ReportViewer2.ProcessingMode = ProcessingMode.Local;


        //        string rpt_path = "";


        //        try
        //        {

        //            string[] sFilenames;
        //            string sDirectory = Server.MapPath("~/TermPlans/doc/");

        //            string sSuperCoolExtension = ".pdf";
        //            sFilenames = Directory.GetFiles(sDirectory);

        //            foreach (string tempstring in sFilenames)
        //            {

        //                if (tempstring.Contains(sSuperCoolExtension))
        //                {
        //                    System.IO.File.Delete(tempstring);
        //                }
        //            }
        //        }
        //        catch (Exception ex)
        //        {

        //        }


        //        rpt_path = Server.MapPath("~/TermPlans/doc/"  + "Exclusion" + Exc_id.ToString() + ".pdf"); //@"C:\Salama\Temp2\" + "Exclusion" + Exc_id.ToString() + ".pdf";
        //        travel_Res_path = rpt_path;


        int Resident_exclu_new = 0;



        string resident_Life2_NA_BR = "";
        string Travel_Life2_NA_BR = "";
        int Resident_Life2_NA = 0;
        int Resident_Life2_BR = 0;
        int Travel_Life2_NA = 0;
        int Travel_Life2_BR = 0;

        int Resident_Life1_NA = 0;
        int Resident_Life1_BR = 0;
        int Travel_Life1_NA = 0;
        int Travel_Life1_BR = 0;

        string resident_Life1_NA_BR = "";
        string Travel_Life1_NA_BR = "";



        //string str;
        //string Condition;
        resident_exclu_name2 = "";
        resident_exclu_name = "";
        Resident_exclu = 0;
        Resident_exclu_life2 = 0;
        Resident_exclu2_life2 = 0;
        Resident_exclu_new = 0;
        int Resident_exclu2_new = 0;
        int Resident_exclu2 = 0;
        int Resident_exclu_new2 = 0;
        int Resident_exclu2_new2 = 0;

        int Resident_Life2_N = 0;
        int Resident_Life2_Br = 0;

        string travel41_Life1_Country = "";
        string travel41_Life2_Country = "";

        int resident_Life1 = 0;
        int travel41_Life1 = 0;
        int resident_Life2 = 0;
        int travel41_Life2 = 0;






        str = "select Resident_Exclu from Nationality ";
        Condition = "nationality_nm ='" + Convert.ToString(DropNationality.Text) + "'";
        Resident_exclu = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);

        Resident_Life1_NA = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);

        if (Resident_exclu == 1)
        {

            resident_Life1 = 1;
            resident_exclu_name = Convert.ToString(DropNationality.Text);


            str = "select Resident_Exclu2 from Nationality ";
            Condition = "nationality_nm ='" + Convert.ToString(DropNationality.Text) + "'";
            Resident_exclu_new = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);
            Travel_Life1_NA = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);

        }


        if (Travel_Life1_NA == 1)
        {

            resident_Life1 = 0;
            travel41_Life1 = 1;
            Resident_Life1_NA = 0;
        }

        if (Resident_exclu == 0)
        {
            str = "select Resident_Exclu from Nationality ";
            Condition = "nationality_nm ='" + Convert.ToString(DropBirth.Text) + "'";
            Resident_exclu = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);
            Resident_Life1_BR = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);


            if (Resident_exclu == 1)
            {
                resident_Life1 = 1;
                resident_exclu_name = Convert.ToString(DropBirth.Text);

                str = "select Resident_Exclu2 from Nationality ";
                Condition = "nationality_nm ='" + Convert.ToString(DropBirth.Text) + "'";
                Resident_exclu2_new = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);


                Travel_Life1_BR = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);

                if (Travel_Life1_BR == 1)
                {
                    if (Resident_Life1_NA == 1)
                    {

                    }
                    else
                    {
                        resident_Life1 = 0;
                    }

                    travel41_Life1 = 1;
                    Resident_Life1_BR = 0;
                }

            }

        }
        else
        {



            str = "select Resident_Exclu from Nationality ";
            Condition = "nationality_nm ='" + Convert.ToString(DropBirth.Text) + "'";
            Resident_exclu2 = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);
            Resident_Life1_BR = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);
            if (Resident_exclu2 == 1)
            {
                resident_Life1 = 1;
                str = "select Resident_Exclu2 from Nationality ";
                Condition = "nationality_nm ='" + Convert.ToString(DropBirth.Text) + "'";
                Resident_exclu2_new = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);

                Travel_Life1_BR = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);

                if (Travel_Life1_BR == 1)
                {
                    if (Resident_Life1_NA == 1)
                    {

                    }
                    else
                    {
                        resident_Life1 = 0;
                    }

                    travel41_Life1 = 1;
                    Resident_Life1_BR = 0;
                }


                if (Convert.ToString(DropNationality.Text) == Convert.ToString(DropBirth.Text))
                {
                    resident_exclu_name = Convert.ToString(DropNationality.Text);
                }
                else
                {
                    resident_exclu_name = Convert.ToString(DropNationality.Text) + " / " + Convert.ToString(DropBirth.Text);
                }

            }

        }


        if (CheckBox1.Checked == true)
        {
            str = "select Resident_Exclu from Nationality ";
            Condition = "nationality_nm ='" + Convert.ToString(dropNationality2.Text) + "'";
            Resident_exclu_life2 = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);
            Resident_Life2_NA = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);
            if (Resident_exclu_life2 == 1)
            {
                resident_Life2 = 1;
                Resident_Life2_N = 1;
                resident_exclu_name2 = Convert.ToString(dropNationality2.Text);


                str = "select Resident_Exclu2 from Nationality ";
                Condition = "nationality_nm ='" + Convert.ToString(dropNationality2.Text) + "'";
                Resident_exclu_new2 = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);
                Travel_Life2_NA = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);

            }

            if (Travel_Life2_NA == 1)
            {
                resident_Life2 = 0;
                travel41_Life2 = 1;
                Resident_Life2_NA = 0;
            }

            if (Resident_exclu_life2 == 0)
            {
                str = "select Resident_Exclu from Nationality ";
                Condition = "nationality_nm ='" + Convert.ToString(DropBirth2.Text) + "'";
                Resident_exclu_life2 = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);
                Resident_Life2_BR = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);

                if (Resident_exclu_life2 == 1)
                {
                    resident_Life2 = 1;
                    Resident_Life2_N = 0;
                    Resident_Life2_Br = 1;
                    resident_exclu_name2 = Convert.ToString(DropBirth2.Text);


                    str = "select Resident_Exclu2 from Nationality ";
                    Condition = "nationality_nm ='" + Convert.ToString(DropBirth2.Text) + "'";
                    Resident_exclu2_new2 = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);
                    Travel_Life2_BR = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);
                }
                if (Travel_Life2_BR == 1)
                {
                    if (Resident_Life2_NA == 1)
                    {

                    }
                    else
                    {
                        resident_Life2 = 0;
                    }



                    Resident_Life2_BR = 0;
                    travel41_Life2 = 1;
                }
            }

            else
            {
                Resident_exclu2 = 0;
                str = "select Resident_Exclu from Nationality ";
                Condition = "nationality_nm ='" + Convert.ToString(DropBirth2.Text) + "'";
                Resident_exclu2 = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);

                Resident_Life2_BR = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);


                if (Resident_exclu2 == 1)
                {
                    resident_Life2 = 1;
                    str = "select Resident_Exclu2 from Nationality ";
                    Condition = "nationality_nm ='" + Convert.ToString(DropBirth2.Text) + "'";
                    Resident_exclu2_new2 = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);

                    Travel_Life2_BR = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);

                    if (Travel_Life2_BR == 1)
                    {
                        resident_Life2 = 0;
                        Resident_Life2_BR = 0;
                        travel41_Life2 = 1;
                    }

                    Resident_Life2_N = 1;
                    Resident_Life2_Br = 1;


                    if (Convert.ToString(dropNationality2.Text) == Convert.ToString(DropBirth2.Text))
                    {
                        resident_exclu_name2 = Convert.ToString(dropNationality2.Text);
                    }
                    else
                    {
                        resident_exclu_name2 = Convert.ToString(dropNationality2.Text) + " / " + Convert.ToString(DropBirth2.Text);
                    }


                }


            }

        }

        if ((Travel_Life2_BR == 1) && (Travel_Life2_NA == 1))
        {
            resident_Life2 = 0;
        }
        if ((Travel_Life1_BR == 1) && (Travel_Life1_NA == 1))
        {
            resident_Life1 = 0;
        }

        if (Resident_exclu == 1 || Resident_exclu_life2 == 1)
        {
            string strPathTravel = Server.MapPath("~/TermPlans/Reports/");

            if (CheckBox1.Checked == false)
            {




                if ((Resident_exclu_new == 0) && (Resident_exclu2_new == 0))
                {
                    try
                    {
                        TravelExc(Resident_exclu, Resident_exclu_life2, resident_exclu_name, resident_exclu_name2, 0);

                    }
                    catch
                    {

                    }
                }

                else if ((Resident_exclu_new == 1) && (Resident_exclu2_new == 1))
                {
                    try
                    {
                        TravelExc(Resident_exclu, Resident_exclu_life2, resident_exclu_name, resident_exclu_name2, 0);

                    }
                    catch
                    {

                    }
                }

                else
                {
                    try
                    {


                        if (Resident_exclu == 0)
                        {
                            try
                            {
                                TravelExc(Resident_exclu, Resident_exclu_life2, resident_exclu_name, resident_exclu_name2, 0);

                            }
                            catch
                            {

                            }
                        }

                        else if (Resident_exclu2 == 0)
                        {
                            try
                            {
                                TravelExc(Resident_exclu, Resident_exclu_life2, resident_exclu_name, resident_exclu_name2, 0);

                            }
                            catch
                            {

                            }
                        }

                        else
                        {
                            resident_exclu_name = Convert.ToString(DropNationality.Text);
                            resident_exclu_name2 = Convert.ToString(DropBirth.Text);
                            TravelExcNew(Resident_exclu, Resident_exclu_life2, resident_exclu_name, resident_exclu_name2, 0, Resident_exclu_new, Resident_exclu2_new);
                        }





                    }
                    catch
                    {

                    }
                }










                if ((Resident_exclu_new == 0) && (Resident_exclu2_new == 0))
                {
                    strPathTravel += @"TravelResidentialExclusionClause.rdlc";
                }

                else if ((Resident_exclu_new == 1) && (Resident_exclu2_new == 1))
                {
                    strPathTravel += @"TravelResidentialExclusionClause41.rdlc";
                }

                else
                {
                    if ((Resident_exclu == 0) || (Resident_exclu2 == 0))
                    {


                        if ((Resident_exclu_new == 1) || (Resident_exclu2_new == 1))
                        {
                            strPathTravel += @"TravelResidentialExclusionClause41.rdlc";
                        }
                        else
                        {


                            strPathTravel += @"TravelResidentialExclusionClause.rdlc";

                        }
                    }

                    else
                    {
                        strPathTravel += @"TravelResidentialExclusionClause2.rdlc";
                    }





                }

            }
            else
            {

                //  JOINT LIFE



                if (Resident_exclu_life2 == 0)
                {
                    // |Residental Exclusion :  ONLY For First Life

                    if ((Resident_exclu_new == 0) && (Resident_exclu2_new == 0))
                    {
                        try
                        {
                            TravelExc(Resident_exclu, Resident_exclu_life2, resident_exclu_name, resident_exclu_name2, 1);

                        }
                        catch
                        {

                        }
                    }

                    else if ((Resident_exclu_new == 1) && (Resident_exclu2_new == 1))
                    {
                        try
                        {
                            TravelExc(Resident_exclu, Resident_exclu_life2, resident_exclu_name, resident_exclu_name2, 1);

                        }
                        catch
                        {

                        }
                    }

                    else
                    {
                        try
                        {


                            if (Resident_exclu == 0)
                            {
                                try
                                {
                                    TravelExc(Resident_exclu, Resident_exclu_life2, resident_exclu_name, resident_exclu_name2, 1);

                                }
                                catch
                                {

                                }
                            }

                            else if (Resident_exclu2 == 0)
                            {
                                try
                                {
                                    TravelExc(Resident_exclu, Resident_exclu_life2, resident_exclu_name, resident_exclu_name2, 1);

                                }
                                catch
                                {

                                }
                            }

                            else
                            {
                                resident_exclu_name = Convert.ToString(DropNationality.Text);
                                resident_exclu_name2 = Convert.ToString(DropBirth.Text);





                                TravelExcNew(Resident_exclu, Resident_exclu_life2, resident_exclu_name, resident_exclu_name2, 1, Resident_exclu_new, Resident_exclu2_new);
                            }





                        }
                        catch
                        {

                        }
                    }










                    if ((Resident_exclu_new == 0) && (Resident_exclu2_new == 0))
                    {
                        strPathTravel += @"TravelResidentialExclusionClause.rdlc";
                    }

                    else if ((Resident_exclu_new == 1) && (Resident_exclu2_new == 1))
                    {
                        strPathTravel += @"TravelResidentialExclusionClause41.rdlc";
                    }

                    else
                    {
                        if ((Resident_exclu == 0) || (Resident_exclu2 == 0))
                        {


                            if ((Resident_exclu_new == 1) || (Resident_exclu2_new == 1))
                            {
                                strPathTravel += @"TravelResidentialExclusionClause41.rdlc";
                            }
                            else
                            {


                                strPathTravel += @"TravelResidentialExclusionClause.rdlc";

                            }
                        }

                        else
                        {
                            strPathTravel += @"TravelResidentialExclusionClause2.rdlc";
                        }





                    }


                }
                else if ((Resident_exclu_life2 == 1) && (Resident_exclu == 0))
                {
                    // |Residental Exclusion :  ONLY For Second Life

                    if ((Resident_exclu_new2 == 0) && (Resident_exclu2_new2 == 0))
                    {
                        try
                        {
                            TravelExc(Resident_exclu, Resident_exclu_life2, resident_exclu_name, resident_exclu_name2, 1);

                        }
                        catch
                        {

                        }
                    }

                    else if ((Resident_exclu_new2 == 1) && (Resident_exclu2_new2 == 1))
                    {
                        try
                        {
                            TravelExc(Resident_exclu, Resident_exclu_life2, resident_exclu_name, resident_exclu_name2, 1);

                        }
                        catch
                        {

                        }
                    }

                    else
                    {
                        try
                        {


                            if (Resident_Life2_N == 0)
                            {
                                try
                                {
                                    TravelExc(Resident_exclu, Resident_exclu_life2, resident_exclu_name, resident_exclu_name2, 1);

                                }
                                catch
                                {

                                }
                            }

                            else if (Resident_Life2_Br == 0)
                            {
                                try
                                {
                                    TravelExc(Resident_exclu, Resident_exclu_life2, resident_exclu_name, resident_exclu_name2, 1);

                                }
                                catch
                                {

                                }
                            }

                            else
                            {

                                if (Resident_Life2_NA == 1)
                                {
                                    resident_exclu_name2 = Convert.ToString(dropNationality2.Text);
                                }
                                if (Resident_Life2_BR == 1)
                                {
                                    if (Resident_Life2_NA == 1)
                                    {


                                        if (Convert.ToString(dropNationality2.Text) == Convert.ToString(DropBirth2.Text))
                                        {
                                            resident_exclu_name2 = Convert.ToString(dropNationality2.Text);
                                        }
                                        else
                                        {
                                            resident_exclu_name2 = Convert.ToString(dropNationality2.Text) + " / " + Convert.ToString(DropBirth2.Text);
                                        }

                                    }

                                    else
                                    {
                                        resident_exclu_name2 = Convert.ToString(dropNationality2.Text);
                                    }

                                }


                                if (Travel_Life2_NA == 1)
                                {
                                    Resident_exclu2_new2 = 1;
                                    travel41_Life2_Country = Convert.ToString(dropNationality2.Text);
                                }
                                if (Travel_Life2_BR == 1)
                                {

                                    Resident_exclu2_new2 = 1;
                                    if (Travel_Life2_NA == 1)
                                    {


                                        if (Convert.ToString(dropNationality2.Text) == Convert.ToString(DropBirth2.Text))
                                        {
                                            travel41_Life2_Country = Convert.ToString(dropNationality2.Text);
                                        }
                                        else
                                        {
                                            travel41_Life2_Country = Convert.ToString(dropNationality2.Text) + " / " + Convert.ToString(DropBirth2.Text);
                                        }

                                    }

                                    else
                                    {
                                        travel41_Life2_Country = Convert.ToString(DropBirth2.Text);
                                    }

                                }

                                Resident_exclu_new2 = 0;



                                TravelExcNewJoint(Resident_exclu, Resident_exclu_life2, 0, Resident_exclu2_new2, resident_exclu_name, resident_exclu_name2, travel41_Life1_Country, travel41_Life2_Country);
                            }





                        }
                        catch
                        {

                        }
                    }










                    if ((Resident_exclu_new2 == 0) && (Resident_exclu2_new2 == 0))
                    {
                        strPathTravel += @"TravelResidentialExclusionClause.rdlc";
                    }

                    else if ((Resident_exclu_new2 == 1) && (Resident_exclu2_new2 == 1))
                    {
                        strPathTravel += @"TravelResidentialExclusionClause41.rdlc";
                    }

                    else
                    {
                        if ((Resident_Life2_N == 0) || (Resident_Life2_Br == 0))
                        {


                            if ((Resident_exclu_new2 == 1) || (Resident_exclu2_new2 == 1))
                            {
                                strPathTravel += @"TravelResidentialExclusionClause41.rdlc";
                            }
                            else
                            {


                                strPathTravel += @"TravelResidentialExclusionClause.rdlc";

                            }
                        }

                        else
                        {
                            strPathTravel += @"TravelResidentialExclusionClause2.rdlc";
                        }





                    }

                }
                else if ((Resident_exclu_life2 == 1) && (Resident_exclu == 1))
                {



                    if (((resident_Life1 == 1) || (resident_Life2 == 1)) && ((travel41_Life1 == 1) || (travel41_Life2 == 1)))
                    {



                        if (Resident_Life1_NA == 1)
                        {
                            resident_exclu_name = Convert.ToString(DropNationality.Text);
                        }
                        if (Resident_Life1_BR == 1)
                        {
                            if (Resident_Life1_NA == 1)
                            {


                                if (Convert.ToString(DropNationality.Text) == Convert.ToString(DropBirth.Text))
                                {
                                    resident_exclu_name = Convert.ToString(DropNationality.Text);
                                }
                                else
                                {
                                    resident_exclu_name = Convert.ToString(DropNationality.Text) + " / " + Convert.ToString(DropBirth.Text);
                                }

                            }

                            else
                            {
                                resident_exclu_name = Convert.ToString(DropBirth.Text);
                            }

                        }

                        else
                        {
                            if (Resident_Life1_NA == 1)
                            {
                                resident_exclu_name = Convert.ToString(DropNationality.Text);


                            }

                        }





                        if (Travel_Life1_NA == 1)
                        {
                            Resident_exclu_new2 = 1;
                            travel41_Life1_Country = Convert.ToString(DropNationality.Text);
                        }
                        if (Travel_Life1_BR == 1)
                        {

                            Resident_exclu_new2 = 1;
                            if (Travel_Life1_NA == 1)
                            {
                                Resident_exclu = 0;

                                if (Convert.ToString(DropNationality.Text) == Convert.ToString(DropBirth.Text))
                                {
                                    travel41_Life1_Country = Convert.ToString(DropNationality.Text);
                                }
                                else
                                {
                                    travel41_Life1_Country = Convert.ToString(DropNationality.Text) + " / " + Convert.ToString(DropBirth.Text);
                                }

                            }

                            else
                            {
                                travel41_Life1_Country = Convert.ToString(DropBirth.Text);
                            }

                        }





                        if (Resident_Life2_NA == 1)
                        {
                            resident_exclu_name2 = Convert.ToString(dropNationality2.Text);
                        }
                        if (Resident_Life2_BR == 1)
                        {
                            if (Resident_Life2_NA == 1)
                            {


                                if (Convert.ToString(dropNationality2.Text) == Convert.ToString(DropBirth2.Text))
                                {
                                    resident_exclu_name2 = Convert.ToString(dropNationality2.Text);
                                }
                                else
                                {
                                    resident_exclu_name2 = Convert.ToString(dropNationality2.Text) + " / " + Convert.ToString(DropBirth2.Text);
                                }

                            }

                            else
                            {
                                resident_exclu_name2 = Convert.ToString(DropBirth2.Text);
                            }

                        }


                        if (Travel_Life2_NA == 1)
                        {
                            Resident_exclu2_new2 = 1;
                            travel41_Life2_Country = Convert.ToString(dropNationality2.Text);
                        }
                        if (Travel_Life2_BR == 1)
                        {

                            Resident_exclu2_new2 = 1;
                            if (Travel_Life2_NA == 1)
                            {
                                Resident_exclu_life2 = 0;

                                if (Convert.ToString(dropNationality2.Text) == Convert.ToString(DropBirth2.Text))
                                {
                                    travel41_Life2_Country = Convert.ToString(dropNationality2.Text);
                                }
                                else
                                {
                                    travel41_Life2_Country = Convert.ToString(dropNationality2.Text) + " / " + Convert.ToString(DropBirth2.Text);
                                }

                            }

                            else
                            {
                                travel41_Life2_Country = Convert.ToString(DropBirth2.Text);
                            }

                        }

                        if ((Travel_Life1_NA == 1) && (Travel_Life1_BR == 1))
                        {
                            Resident_exclu = 0;
                        }
                        if ((Travel_Life2_NA == 1) && (Travel_Life2_BR == 1))
                        {
                            Resident_exclu_life2 = 0;
                        }

                        if ((Resident_Life1_BR == 0) && (Resident_Life1_NA == 0))
                        {
                            Resident_exclu = 0;
                        }

                        if ((Resident_Life2_BR == 0) && (Resident_Life2_NA == 0))
                        {
                            Resident_exclu_life2 = 0;
                        }


                        TravelExcNewJoint(Resident_exclu, Resident_exclu_life2, Resident_exclu_new2, Resident_exclu2_new2, resident_exclu_name, resident_exclu_name2, travel41_Life1_Country, travel41_Life2_Country);

                        strPathTravel += @"TravelResidentialExclusionClause2.rdlc";

                    }


                    else if ((travel41_Life1 == 0) && (travel41_Life2 == 0))
                    {

                        TravelExcNewJoint(Resident_exclu, Resident_exclu_life2, Resident_exclu_new2, Resident_exclu2_new2, resident_exclu_name, resident_exclu_name2, travel41_Life1_Country, travel41_Life2_Country);


                        strPathTravel += @"TravelResidentialExclusionClause.rdlc";
                    }

                    else if ((resident_Life1 == 0) && (resident_Life2 == 0))
                    {


                        TravelExcNewJoint(Resident_exclu, Resident_exclu_life2, Resident_exclu_new2, Resident_exclu2_new2, resident_exclu_name, resident_exclu_name2, travel41_Life1_Country, travel41_Life2_Country);

                        strPathTravel += @"TravelResidentialExclusionClause41.rdlc";
                    }





                }



            }

            ReportViewer2.LocalReport.ReportPath = strPathTravel;
            ReportViewer2.ProcessingMode = ProcessingMode.Local;

            string rpt_path = "";
            try
            {

                string[] sFilenames;
                string sDirectory = Server.MapPath("~/Hyat/doc/");

                string sSuperCoolExtension = ".pdf";
                sFilenames = Directory.GetFiles(sDirectory);

                foreach (string tempstring in sFilenames)
                {

                    if (tempstring.Contains(sSuperCoolExtension))
                    {
                        System.IO.File.Delete(tempstring);
                    }
                }
            }
            catch (Exception ex)
            {

            }
            string Exc_id = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();

            rpt_path = Server.MapPath("~/Hyat/doc/" + "RESExclusion" + Exc_id.ToString() + ".pdf"); //@"C:\Salama\Temp2\" + "Exclusion" + Exc_id.ToString() + ".pdf";
            travel_Res_path = rpt_path;




            Session["travel_Res_path"] = rpt_path;


            try
            {
                Warning[] warnings;
                string[] streamids;
                string mimeType;
                string encoding;
                string filenameExtension;

                byte[] bytes2 = ReportViewer2.LocalReport.Render(
                    "PDF", null, out mimeType, out encoding, out filenameExtension,
                    out streamids, out warnings);

                using (FileStream fs = new FileStream(rpt_path, FileMode.Create))
                {
                    fs.Write(bytes2, 0, bytes2.Length);
                }
            }
            catch (Exception ex)
            {

            }
        }




    }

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

            if (txt_name.Text == "")
            {
                btn_generate.Enabled = false;
                Label2.Text = "Name cannot be blank";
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

    protected void ddl_plan_type_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            cb_ad.Checked = false;
            cb_ci.Checked = false;
            cb_ptd.Checked = false;
            cb_wp.Checked = false;
            cb_adb.Checked = false;
            cb_fib.Checked = false;

            cb_ad.Enabled = true;
            cb_ci.Enabled = true;
            cb_ptd.Enabled = true;
            cb_fib.Enabled = true;
            cb_adb.Enabled = true;


            txt_tpd_term.Text = "";
            txt_tpd_min_amt.Text = "";
            txt_tpd_max_amt.Text = "";
            ptd_sa.Text = "";

            txt_cic_term.Text = "";
            txt_cic_max_amt.Text = "";
            txt_cic_min_amt.Text = "";
            ci_sa.Text = "";

            txt_adb_term.Text = "";
            txt_adb_min_amt.Text = "";
            txt_adb_max_amt.Text = "";
            adp_sa.Text = "";

            txt_ad_max_amt.Text = "";
            txt_ad_min_amt.Text = "";
            txt_ad_term.Text = "";
            ad_sa.Text = "";
            ad_sa.Visible = false;

            txt_fib_min_amt.Text = "";
            txt_fib_max_amt.Text = "";
            fib_trm.Text = "";
            fib_sa.Text = "";
            fib_trm.Visible = false;
            fib_sa.Visible = false;

            txt_woc_term.Text = "";
            DropCountry.SelectedValue = "UAE";
        }
        catch (Exception ex)
        {

        }
        //salman
        string cconn1 = ConfigurationManager.ConnectionStrings["Microsoft_Jet_OLEDB"].ConnectionString;

        string physicalPath3 = HttpContext.Current.Request.MapPath(@"~\App_Data\dbterm.mdb");
        //string cconn = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + physicalPath3 + " ";
        string cconn = cconn1 + physicalPath3 + " ";

        try
        {
            OleDbConnection myconnection1 = new OleDbConnection();
            myconnection1 = new OleDbConnection(cconn);
            string prod_sqry;
            OleDbCommand prod_mCmmd = new OleDbCommand();
            OleDbDataReader prod_dr;
            myconnection1.Open();
            prod_sqry = "";
            prod_sqry = "Select reg_ID from regional where  reg_nm ='" + DropCountry.Text + "' ";
            prod_mCmmd = new OleDbCommand(prod_sqry, myconnection1);
            prod_dr = prod_mCmmd.ExecuteReader();
            while (prod_dr.Read())
            {
                Session["Resident_Id"] = Convert.ToInt16(prod_dr[0]);
            }
            myconnection1.Close();

            prod_mCmmd.Cancel();
        }
        catch
        {

        }

        Session["Resident"] = DropCountry.Text;


        try
        {
            if (ag_cust.Text != "")
            {
                term_calculate();
            }
        }
        catch
        {

        }



        if (ddl_plan_type.SelectedValue == "2")
        {
            grth.Visible = true;
            lbl_growth_rate.Visible = true;
            cb_ad.Checked = false;
            cb_fib.Checked = false;
            cb_ad.Visible = false;
            txt_ad_term.Visible = false;
            ad_sa.Visible = false;
            TextBox3.Visible = false;
            txt_ad_min_amt.Visible = false;
            txt_ad_max_amt.Visible = false;
            DropDownList1.Visible = false;
            DropDownList2.Visible = false;
            txt_fib_max_amt.Visible = false;
            txt_fib_min_amt.Visible = false;
            TextBox12.Visible = false;
            fib_sa.Visible = false;
            fib_trm.Visible = false;
            cb_fib.Visible = false;

        }
        else
        {
            grth.Visible = false;
            lbl_growth_rate.Visible = false;
            cb_ad.Checked = false;
            cb_fib.Checked = false;
            cb_ad.Visible = true;
            txt_ad_term.Visible = true;
            txt_ad_min_amt.Visible = true;
            txt_ad_max_amt.Visible = true;
            DropDownList1.Visible = true;
            DropDownList2.Visible = true;
            txt_fib_max_amt.Visible = true;
            txt_fib_min_amt.Visible = true;
            cb_fib.Visible = true;
            fib_trm.Visible = true;
        }
        try
        {
            if (CheckBox1.Checked == true)
            {
                cmbwoc.Visible = false;
            }


            //     prem_no.SelectedIndex = -1;
            l_frequency.SelectedValue = "12";
        }
        catch (Exception ex)
        { }


        if (l_frequency.SelectedValue == "0")
        {
            cb_wp.Enabled = false;
            cb_wp.Checked = false;
        }
        else
        {
            cb_wp.Enabled = true;
        }

        if (DropCountry.Text == "UAE")
        {

            CheckBox1.Enabled = true;
        }
        else
        {

            CheckBox1.Checked = false;
            CheckBox1.Enabled = false;
        }

        if (l_frequency.SelectedValue == "0")
        {
            cb_wp.Enabled = false;
            cb_wp.Checked = false;
            cb_ptd.Enabled = true;
        }


    }

    protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            if (CheckBox1.Checked == true)
            {


                DropDay2.SelectedValue = "1";
                DropYear2.SelectedValue = "1981";
                day2 = Int32.Parse(DropDay2.SelectedValue);
                year2 = Int32.Parse(DropYear2.SelectedValue);
                month2 = DateTime.ParseExact(DropMonth2.SelectedValue, "MMM", CultureInfo.InvariantCulture).Month;
                string Bdate2 = month2 + "/" + day2 + "/" + year2;
                ag_cust2.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate2, CultureInfo.InvariantCulture)));

            }
        }
        catch
        {

        }


        try
        {
            cb_ad.Checked = false;
            cb_ci.Checked = false;
            cb_ptd.Checked = false;
            cb_wp.Checked = false;
            cb_adb.Checked = false;
            cb_fib.Checked = false;

            cb_ad.Enabled = true;
            cb_ci.Enabled = true;
            cb_ptd.Enabled = true;
            cb_wp.Enabled = true;
            cb_adb.Enabled = true;
            cb_fib.Enabled = true;

            txt_tpd_term.Text = "";
            txt_tpd_min_amt.Text = "";
            txt_tpd_max_amt.Text = "";
            ptd_sa.Text = "";

            txt_cic_term.Text = "";
            txt_cic_max_amt.Text = "";
            txt_cic_min_amt.Text = "";
            ci_sa.Text = "";

            txt_adb_term.Text = "";
            txt_adb_min_amt.Text = "";
            txt_adb_max_amt.Text = "";
            adp_sa.Text = "";

            txt_ad_max_amt.Text = "";
            txt_ad_min_amt.Text = "";
            txt_ad_term.Text = "";
            ad_sa.Text = "";

            txt_fib_min_amt.Text = "";
            txt_fib_max_amt.Text = "";

            fib_trm.Text = "";
            fib_sa.Text = "";

            txt_woc_term.Text = "";
            term_calculate();
        }
        catch (Exception ex)
        {

        }

        try
        {
            cb_fib.Enabled = true;
            //fib_trm.Text = prem_no.Text;
        }
        catch (Exception ex)
        {

        }
        if (CheckBox1.Checked == true)
        {
            Panel22.Visible = true;

        }
        else
        {
            Panel22.Visible = false;
        }


        if (CheckBox1.Checked == true && cb_wp.Checked == true)
        {
            cmbwoc.Visible = true;
        }
        else
        {
            cmbwoc.Visible = false;
        }

        if (l_frequency.SelectedValue == "0")
        {
            cb_wp.Enabled = false;

        }
        else
        {
            cb_wp.Enabled = true;
        }

    }



    protected void txt_name2_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string context = this.txt_name2.Text;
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
                this.txt_name2.Text = "";
            }
            if (txt_name2.Text == "")
            {
                btn_generate.Enabled = false;
                Label2.Text = "Name of 2nd life cannot be blank";
            }
            else
            {
                btn_generate.Enabled = true;

            }
        }
        catch (Exception ex)
        {

        }


        ScriptManager.GetCurrent(this.Page).SetFocus(this.DropDay2);
    }



    public void term_calculate()
    {
        if (ag_cust.Text != "")
        {

        }
        else
        {
            ag_cust.Text = "0";
        }


        try
        {
            //  l_frequency.SelectedValue = "12";
            prem_no.Items.Clear();
            //    txtContrbutionTerm.Items.Clear();

            if (ddl_plan_type.SelectedValue == "2")
            {
                if (Convert.ToInt16(ag_cust.Text) > 0)
                {
                    if (CheckBox1.Checked == true)
                    {
                        if (ag_cust2.Text != "")
                        {

                        }
                        else
                        {
                            ag_cust2.Text = "0";
                        }


                        if (Convert.ToInt16(ag_cust.Text) >= Convert.ToInt16(ag_cust2.Text))
                        {
                            if ((100 - Convert.ToInt16(ag_cust.Text)) < 35)
                            {
                                for (int i = 2; i <= 100 - Convert.ToInt16(ag_cust.Text); i++)
                                {
                                    prem_no.Items.Add(i.ToString());

                                }
                            }
                            else
                            {
                                for (int i = 2; i <= 35; i++)
                                {
                                    prem_no.Items.Add(i.ToString());
                                }
                            }
                        }
                        else
                        {
                            if ((100 - Convert.ToInt16(ag_cust2.Text)) < 35)
                            {
                                for (int i = 2; i <= Convert.ToInt16(ag_cust2.Text); i++)
                                {
                                    prem_no.Items.Add(i.ToString());
                                }
                            }
                            else
                            {
                                for (int i = 2; i <= 35; i++)
                                {
                                    prem_no.Items.Add(i.ToString());
                                }
                            }

                        }
                    }
                    else
                    {
                        if ((100 - Convert.ToInt16(ag_cust.Text)) < 35)
                        {
                            for (int i = 2; i <= 100 - Convert.ToInt16(ag_cust.Text); i++)
                            {
                                prem_no.Items.Add(i.ToString());
                            }
                        }
                        else
                        {
                            for (int i = 2; i <= 35; i++)
                            {
                                prem_no.Items.Add(i.ToString());
                            }
                        }
                    }
                }
            }
            else if (ddl_plan_type.SelectedValue == "1")
            {
                if (CheckBox1.Checked == true)
                {
                    if (Convert.ToInt16(ag_cust.Text) >= Convert.ToInt16(ag_cust2.Text))
                    {
                        if (Convert.ToInt16(ag_cust.Text) > 0)
                        {
                            for (int i = 2; i <= 100 - Convert.ToInt16(ag_cust.Text); i++)
                            {
                                prem_no.Items.Add(i.ToString());
                            }
                        }
                    }
                    else
                    {
                        if (Convert.ToInt16(ag_cust2.Text) > 0)
                        {
                            for (int i = 2; i <= 100 - Convert.ToInt16(ag_cust2.Text); i++)
                            {
                                prem_no.Items.Add(i.ToString());
                            }
                        }


                    }
                }
                else
                {
                    if (Convert.ToInt16(ag_cust.Text) > 0)
                    {
                        for (int i = 2; i <= 100 - Convert.ToInt16(ag_cust.Text); i++)
                        {
                            prem_no.Items.Add(i.ToString());
                        }
                    }
                }
            }
            //      prem_no.SelectedIndex = -1;
        }
        catch (Exception ex)
        {

        }
        try
        {

            cmbwoc.SelectedIndex = 0;
        }
        catch (Exception ex)
        {

        }

        if ((Convert.ToInt16(Session["Resident_Id"]) == 0) || (Convert.ToInt16(Session["Resident_Id"]) == 4))
        {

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

            cb_wp.Checked = false;

            txt_cic_term.Text = "";
            txt_ad_term.Text = "";

            txt_cic_max_amt.Text = "";
            txt_cic_min_amt.Text = "";

            txt_fib_min_amt.Text = "";
            txt_fib_min_amt.Text = "";

        }
        txtContrbutionTerm.Items.Clear();
        int p = Convert.ToInt16(prem_no.Text);
        txtContrbutionTerm.Items.Add(p.ToString());

    }



    protected void rbl_gender_SelectedIndexChanged(object sender, EventArgs e)
    {
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.DropBirth);
    }

    protected void rbl_gender2_SelectedIndexChanged(object sender, EventArgs e)
    {
        ScriptManager.GetCurrent(this.Page).SetFocus(this.DropBirth2);
    }

    protected void DropNationality_SelectedIndexChanged(object sender, EventArgs e)
    {
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.DropBirth);
    }

    protected void dropNationality2_SelectedIndexChanged(object sender, EventArgs e)
    {
        ScriptManager.GetCurrent(this.Page).SetFocus(this.DropBirth2);
    }

    protected void l_currency_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (l_currency.Text == "USD")
        {
            sa.Text = "100,000";
        }
        else
        {
            sa.Text = "350,000";
        }

        if (cb_ptd.Checked == true)
        {
            ptd_sa.Visible = true;
            if (l_currency.Text == "USD")
            {
                ptd_sa.Text = "15000";
                txt_tpd_min_amt.Text = "15000";

                try
                {
                    if (Convert.ToDouble(sa.Text) > 2043040)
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

            else if (l_currency.Text == "AED")
            {
                ptd_sa.Text = "50000";
                txt_tpd_min_amt.Text = "50000";

                try
                {
                    if (Convert.ToDouble(sa.Text) > 7500000)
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

        if (cb_adb.Checked == true)
        {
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

            else if (l_currency.Text == "AED")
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
            try
            {


                if (Convert.ToDouble(adp_sa.Text) > 0)
                {
                    adp_sa.Text = Convert.ToDouble(Convert.ToDouble(txt_adb_min_amt.Text.Replace(",", string.Empty))).ToString("#,##0");
                }
                if (Convert.ToInt32(txt_adb_min_amt.Text) > 0)
                {
                    txt_adb_min_amt.Text = Convert.ToDouble(Convert.ToDouble(txt_adb_min_amt.Text.Replace(",", string.Empty))).ToString("#,##0");
                }

                if (Convert.ToDouble(txt_adb_max_amt.Text) > 0)
                {
                    txt_adb_max_amt.Text = Convert.ToDouble(Convert.ToDouble(txt_adb_max_amt.Text.Replace(",", string.Empty))).ToString("#,##0");
                }
            }
            catch (Exception ex)
            {

            }
        }
        if (cb_fib.Checked == true)
        {
            fib_sa.Visible = true;

            if (l_currency.Text == "USD")
            {
                txt_fib_max_amt.Text = "300";
                fib_sa.Text = "300";
            }
            else
            {
                txt_fib_min_amt.Text = "1000";
                fib_sa.Text = "1000";
            }
            fib_sa.Focus();
        }
        else if (l_currency.Text == "AED")
        {
            fib_sa.Text = "0";
            txt_fib_min_amt.Text = "";
            fib_sa.Visible = false;

            if (Convert.ToDouble(fib_sa.Text) > 0)
            {
                fib_sa.Text = Convert.ToDouble(Convert.ToDouble(txt_fib_min_amt.Text.Replace(",", string.Empty))).ToString("#,##0");
            }

        }
        if (cb_ci.Checked == true)
        {
            ci_sa.Visible = true;

            if (l_currency.Text == "USD")
            {
                ci_sa.Text = "15000";
                txt_cic_min_amt.Text = "15000";

                try
                {
                    if (Convert.ToDouble(sa.Text) > 2500000)
                    {
                        txt_cic_max_amt.Text = "1250000";
                    }
                    else
                    {
                        if (ddl_plan_type.Text == "1")
                        {
                            txt_cic_max_amt.Text = Convert.ToString(Convert.ToDouble(sa.Text) / 2);
                        }
                        else
                        {
                            txt_cic_max_amt.Text = Convert.ToString(Convert.ToDouble(sa.Text));
                        }
                    }
                }
                catch (Exception ex)
                {

                }

            }
            else if (l_currency.Text == "AED")
            {
                ci_sa.Text = "50000";
                txt_cic_min_amt.Text = "50000";

                try
                {
                    if (Convert.ToDouble(sa.Text) > 9160000)
                    {
                        txt_cic_max_amt.Text = "4580000";
                    }
                    else
                    {
                        if (ddl_plan_type.Text == "1")
                        {
                            txt_cic_max_amt.Text = Convert.ToString(Convert.ToDouble(sa.Text) / 2);
                        }
                        else
                        {
                            txt_cic_max_amt.Text = Convert.ToString(Convert.ToDouble(sa.Text));
                        }
                    }
                }
                catch (Exception ex)
                {

                }
            }

            if (Convert.ToDouble(ci_sa.Text) > 0)
            {
                ci_sa.Text = Convert.ToDouble(Convert.ToDouble(txt_cic_min_amt.Text.Replace(",", string.Empty))).ToString("#,##0");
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

        if (cb_ad.Checked == true)
        {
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

            else if (l_currency.Text == "AED")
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

            if (Convert.ToDouble(txt_ad_min_amt.Text) > 0)
            {
                ad_sa.Text = Convert.ToDouble(Convert.ToDouble(txt_ad_min_amt.Text.Replace(",", string.Empty))).ToString("#,##0");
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
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.sa);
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

            sa.Text = Convert.ToDouble(Convert.ToDouble(sa.Text.Replace(",", string.Empty))).ToString("#,##0");
            if (l_currency.Text == "USD")
            {
                if (Convert.ToDouble(sa.Text) < 100000)
                {
                    sa.Text = "100,000";
                }

            }
            else if (l_currency.Text == "AED")
            {
                if (Convert.ToDouble(sa.Text) < 350000)
                {
                    sa.Text = "350,000";
                }
            }
            if (Convert.ToDouble(sa.Text) > 0)
            {
                sa.Text = Convert.ToDouble(Convert.ToDouble(sa.Text.Replace(",", string.Empty))).ToString("#,##0");
            }
            else
            if (l_currency.Text == "USD")
            {
                sa.Text = "100,000";
            }
            else
            {
                sa.Text = "350,000";
            }

            cb_ad.Checked = false;
            cb_adb.Checked = false;
            cb_fib.Checked = false;
            cb_ci.Checked = false;
            cb_wp.Checked = false;
            cb_ptd.Checked = false;

            cb_ptd.Enabled = true;
            cb_ci.Enabled = true;

            ptd_sa.Text = "";
            ptd_sa.Visible = false;
            txt_tpd_term.Text = "";
            txt_tpd_min_amt.Text = "";
            txt_tpd_max_amt.Text = "";
            ci_sa.Text = "";
            ci_sa.Visible = false;
            txt_cic_term.Text = "";
            txt_cic_max_amt.Text = "";
            txt_cic_min_amt.Text = "";
            txt_woc_term.Text = "";
            txt_adb_min_amt.Text = "";
            txt_adb_max_amt.Text = "";
            adp_sa.Visible = false;
            txt_ad_max_amt.Text = "";
            txt_ad_min_amt.Text = "";
            ad_sa.Visible = false;
            fib_trm.Enabled = false;
            txt_fib_min_amt.Text = "";
            fib_sa.Visible = false;
            txt_ad_term.Text = "";
            txt_adb_term.Text = "";
            fib_trm.Visible = false;


            //if ((Convert.ToInt16(Session["Resident_Id"]) == 0) || (Convert.ToInt16(Session["Resident_Id"]) == 4))
            //{
            //    cb_ci.Enabled = true;
            //    cb_fib.Enabled = true;
            //    cb_wp.Enabled = true;
            //    cb_adb.Enabled = true;
            //    cb_ad.Enabled = true;
            //    CheckBox1.Enabled = true;
            //    CheckBox1.Checked = false;
            //}
            //else
            //{

            //    //CheckBox1.Checked = false;
            //    //CheckBox1.Enabled = false;
            //    cb_ci.Checked = false;
            //    ci_sa.Text = "";

            //    cb_ci.Enabled = false;
            //    cb_adb.Checked = false;
            //    adp_sa.Text = "";

            //    cb_adb.Enabled = false;
            //    cb_ad.Checked = false;
            //    ad_sa.Text = "";

            //    cb_ad.Enabled = false;
            //    cb_fib.Checked = false;
            //    fib_sa.Text = "";

            //    cb_fib.Enabled = false;
            //    cb_wp.Enabled = false;

            //    cb_wp.Checked = false;

            //    //CheckBox1.Checked = false;
            //    //CheckBox1.Enabled = false;

            //    Panel22.Visible = false;


            //    ag_cust2.Text = "";

            //    txt_cic_term.Text = "";
            //    txt_ad_term.Text = "";

            //    txt_cic_max_amt.Text = "";
            //    txt_cic_min_amt.Text = "";

            //    txt_fib_min_amt.Text = "";
            //    txt_fib_min_amt.Text = "";

            //}
            //if (DropCountry.Text == "UAE")
            //{

            //    CheckBox1.Enabled = true;
            //}
            //else
            //{

            //    CheckBox1.Checked = false;
            //    CheckBox1.Enabled = false;
            //}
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



        }
        catch (Exception ex)
        {

        }

        try
        {
            if (Convert.ToDouble(sa.Text) > 0)
            {
                if (Convert.ToDouble(sa.Text) < 100000 && l_currency.SelectedValue == "USD")
                {

                    sa.Text = "100,000";
                    sa.Focus();
                }
                else if (Convert.ToDouble(sa.Text) < 350000 && l_currency.SelectedValue == "AED")
                {

                    sa.Text = "350,000";
                    sa.Focus();
                }
            }
            else
            {
                try
                {
                    if (Convert.ToDouble(sa.Text) > 0)
                    {
                        v_sa = Convert.ToDouble(sa.Text);

                        if (Convert.ToDouble(sa.Text) > 0)
                        {
                            sa.Text = Convert.ToDouble(Convert.ToDouble(sa.Text.Replace(",", string.Empty))).ToString();
                        }

                    }

                }
                catch (Exception ex)
                {

                }

            }

        }
        catch (Exception ex)
        {

        }
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.prem_no);
    }



    public void common()
    {
        try
        {


            //Label2.Visible = false;
            //Label2.Text = "";
            int gender, gender2, term, grw, age, age2, frequency, smoker, smoker2, ptd, Hcb;
            string name, name2, plancode, currency, nationality, nationality2;
            int v_fib_trm, fib, ad, adb, ci, woc_e;
            double Growth, v_fib_sa, sa_val, sa_val2, v_ad_sa, v_ptd_sa2, v_ci_sa, v_adb_sa, v_adb_sa2, v_ci_sa2, v_ad_sa2, v_hcb_sa, v_fib_cont, v_fib_cont2, v_ptd_sa, v_hcb_sa2, v_fib_sa2;
            //string sdate, sdate2 ;
            int joint_life;
            int v_fib_trm2, fib2, ad2, adb2, ci2, woc_e2, hcb2, ptd2;
            woc_e2 = 0;
            v_fib_trm2 = 0;
            v_fib_trm = 0;

            grw = 0;
            Growth = 0;

            v_fib_cont = 0;
            term = Convert.ToInt16(prem_no.Text);
            frequency = Convert.ToInt16(l_frequency.SelectedValue);
            currency = l_currency.SelectedValue;
            nationality = DropNationality.Text;

            name = txt_name.Text;
            if (!string.IsNullOrEmpty(ag_cust.Text))
            {
                age = Convert.ToInt16(ag_cust.Text);
            }
            else
            {
                age = 0;
            }


            if (Convert.ToInt16(rbl_gender.SelectedValue) == 0)
            {
                gender = 0;
            }
            else if (Convert.ToInt16(rbl_gender.SelectedValue) == 1)
            {
                gender = 1;
            }

            smoker = Convert.ToInt16(rbl_Smoker.SelectedValue);

            sa_val = Convert.ToDouble(sa.Text);
            smoker = Convert.ToInt16(rbl_Smoker.SelectedValue);
            gender = Convert.ToInt16(rbl_gender.SelectedValue);
            DateTime sdate = new DateTime();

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


            hcb2 = 0;
            v_fib_cont = 0;
            v_fib_cont2 = 0;
            sa_val2 = 0;
            ci2 = 0;
            ptd2 = 0;
            fib2 = 0;
            age2 = 0;
            nationality2 = "";
            smoker2 = 0;
            gender2 = 0;
            name2 = "";

            if (CheckBox1.Checked == true)
            {
                joint_life = 1;

                name2 = txt_name2.Text;
                if (!string.IsNullOrEmpty(ag_cust2.Text))
                {
                    age2 = Convert.ToInt16(ag_cust2.Text);
                }
                else
                {
                    age2 = 0;
                }
                nationality2 = dropNationality2.Text;
                smoker2 = Convert.ToInt16(rbl_Smoker2.SelectedValue);
                gender2 = Convert.ToInt16(rbl_gender2.SelectedValue);

            }
            else
            {
                joint_life = 0;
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

            plancode = "";

            if (Convert.ToString(ddl_plan_type.SelectedItem) == "HEMAYA PLUS")
            {
                plancode = "HEM";

            }
            else if (Convert.ToString(ddl_plan_type.SelectedItem) == "BAITY PLUS")
            {
                plancode = "BTY";

            }



            try
            {


                Growth = Convert.ToDouble(grth.Text);
                grw = Convert.ToInt16(grth.Text);
            }
            catch
            {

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



            v_ci_sa2 = 0;
            v_hcb_sa2 = 0;
            v_fib_sa2 = 0;
            ad2 = 0;
            fib2 = 0;
            woc_e2 = 0;
            v_adb_sa2 = 0;
            v_ad_sa2 = 0;
            v_ptd_sa2 = 0;
            adb2 = 0;

            v_fib_cont2 = 0;

            if (cb_wp.Checked == true)
            {
                //if ((75 - Convert.ToInt32(ag_cust.Text)) < Convert.ToInt32(prem_no.SelectedValue))
                //{
                //    txt_woc_term.Text = (75 - Convert.ToInt32(ag_cust.Text)).ToString();
                //}
                //else
                //{
                //    txt_woc_term.Text = Convert.ToInt32(prem_no.SelectedValue).ToString();

                //}
                woc_e = 1;
            }

            else
            {
                woc_e = 0;
            }

            DateTime sdate2 = new DateTime();

            if (CheckBox1.Checked == true)
            {

                try
                {
                    day = Int32.Parse(DropDay2.SelectedValue);
                    year = Int32.Parse(DropYear2.SelectedValue);
                    month = DateTime.ParseExact(DropMonth2.SelectedValue, "MMM", CultureInfo.InvariantCulture).Month;
                    string Bdate2 = month + "/" + day + "/" + year;
                    sdate2 = Convert.ToDateTime(Bdate2, CultureInfo.InvariantCulture);
                }
                catch
                {

                }









            }


            if (Session["disb_uid"] == null)
            {
                Response.Redirect("~\\login.aspx");
            }

            //try
            //{



            //    string cconn = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + physicalPath3 + " ";
            //    try
            //    {
            //        OleDbConnection myconnection1 = new OleDbConnection();
            //        myconnection1 = new OleDbConnection(cconn);
            //        string prod_sqry;
            //        OleDbCommand prod_mCmmd = new OleDbCommand();
            //        OleDbDataReader prod_dr;
            //        myconnection1.Open();
            //        prod_sqry = "";
            //        prod_sqry = "Select reg_ID from regional where  reg_nm ='" + DropCountry.Text + "' ";
            //        prod_mCmmd = new OleDbCommand(prod_sqry, myconnection1);
            //        prod_dr = prod_mCmmd.ExecuteReader();
            //        while (prod_dr.Read())
            //        {
            //            Session["Resident_Id"] = Convert.ToInt16(prod_dr[0]);
            //        }
            //        myconnection1.Close();
            //        mycon.Close();
            //        prod_mCmmd.Cancel();
            //    }
            //    catch
            //    {

            //    }

            //    Session["Resident"] = DropCountry.Text;
            //}

            //catch
            //{

            //}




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

                if (CheckBox1.Checked == true)
                {
                    //prod_sqry_4 = "update hyat set disb_uid='" + Session["disb_uid"] + "', lockdata= 1,BirthCountry='" + DropBirth.Text + "',BirthCountry2='" + DropBirth2.Text + "', Nationality='" + DropNationality.Text + "',Holder_Name='" + name + "',bdate='" + sdate.ToString("MM/dd/yyyy") + "'," +
                    //                 " age=" + age + ",Gender=" + gender + ",plan_code='" + plancode + "',Frequency=" + frequency + ",Grw=" + grw + ",term=" + term + ", plan_id=" + ddl_plan_type.SelectedValue + "," +
                    //                 " smoker=" + smoker + ",sa=" + sa_val + ",Growth=" + Growth + ",v_ad_sa=" + v_ad_sa + ",v_fib_cont=" + v_fib_cont + ",v_adb_sa=" + v_adb_sa + ",v_ptd_sa=" + v_ptd_sa + "," +
                    //                 " v_ci_sa=" + v_ci_sa + ",V_Currency='" + currency + "',v_fib_trm=" + v_fib_trm + ",woc_e=" + woc_e + ",fib=" + fib + ",ci=" + ci + ",ptd=" + ptd + ",adb=" + adb + ",ad=" + ad + "," +
                    //                 " smoker2=" + smoker2 + ",sa2=" + sa_val2 + ",v_ad_sa2=" + v_ad_sa2 + ",v_fib_cont2=" + v_fib_sa2 + ",v_adb_sa2=" + v_adb_sa2 + ",v_ptd_sa2=" + v_ptd_sa2 + ",v_hcb_sa2=" + v_hcb_sa2 + "," +
                    //                 " v_ci_sa2=" + v_ci_sa2 + ",v_fib_trm2=" + v_fib_trm2 + ",woc_e2=" + woc_e2 + ",fib2=" + fib2 + ",ci2=" + ci2 + ",ptd2=" + ptd2 + ",hcb2=" + hcb2 + ",adb2=" + adb2 + ",ad2=" + ad2 + "," +
                    //                 "  Nationality2='" + dropNationality2.Text + "',age2=" + age2 + ",Gender2=" + gender2 + ",Holder_Name2='" + name2 + "',bdate2='" + sdate2.ToString("MM/dd/yyyy") + "'," +
                    //                 " myMaxPrem=0,myMinPrem=0,joint_life=" + joint_life + ",username='" + Session["UEmail"] + "',MobileNo='" + txtmobile.Text.ToString().Replace("'", "") + "'  ,Cterm=" + prem_no.Text + "   where ill_id=" + Convert.ToInt32(lblplanid.Text) + "";

                }
                else
                {
                    prod_sqry_4 = "update hyat set disb_uid='" + Session["disb_uid"] + "', lockdata= 1,BirthCountry='" + DropBirth.Text + "',BirthCountry2='" + DropBirth2.Text + "', Nationality='" + DropNationality.Text + "',Holder_Name='" + name + "',bdate='" + sdate.ToString("MM/dd/yyyy") + "'," +
                                     " age=" + age + ",Gender=" + gender + ",plan_code='" + plancode + "',Frequency=" + frequency + ",Grw=" + grw + ",term=" + term + ", plan_id=" + ddl_plan_type.SelectedValue + ",Cterm=" + Convert.ToInt16(txtContrbutionTerm.Text) + "," +
                                     " smoker=" + smoker + ",sa=" + sa_val + ",Growth=" + Growth + ",v_ad_sa=" + v_ad_sa + ",v_fib_cont=" + v_fib_cont + ",v_adb_sa=" + v_adb_sa + ",v_ptd_sa=" + v_ptd_sa + "," +
                                     " v_ci_sa=" + v_ci_sa + ",V_Currency='" + currency + "',v_fib_trm=" + v_fib_trm + ",woc_e=" + woc_e + ",fib=" + fib + ",ci=" + ci + ",ptd=" + ptd + ",adb=" + adb + ",ad=" + ad + "," +
                                     " smoker2=" + smoker2 + ",sa2=" + sa_val2 + ",v_ad_sa2=" + v_ad_sa2 + ",v_fib_cont2=" + v_fib_sa2 + ",v_adb_sa2=" + v_adb_sa2 + ",v_ptd_sa2=" + v_ptd_sa2 + ",v_hcb_sa2=" + v_hcb_sa2 + "," +
                                     " v_ci_sa2=" + v_ci_sa2 + ",v_fib_trm2=" + v_fib_trm2 + ",woc_e2=" + woc_e2 + ",fib2=" + fib2 + ",ci2=" + ci2 + ",ptd2=" + ptd2 + ",hcb2=" + hcb2 + ",adb2=" + adb2 + ",ad2=" + ad2 + "," +
                                     "  Nationality2='" + dropNationality2.Text + "',age2=" + age2 + ",Gender2=" + gender2 + ",Holder_Name2='" + name2 + "'," +
                                     " myMaxPrem=0,myMinPrem=0,joint_life=" + joint_life + ",username='" + Session["UEmail"] + "',MobileNo='" + txtmobile.Text.ToString().Replace("'", "") + "'   where ill_id=" + Convert.ToInt32(lblplanid.Text) + "";

                }

                prod_mCmmd_4 = new OleDbCommand(prod_sqry_4, myconnection_4);
                prod_mCmmd_4.ExecuteNonQuery();
                myconnection_4.Close();
                prod_mCmmd_4.Cancel();
            }
            catch (Exception ex)
            {
                btn_generate.Enabled = false;
                //  ag_cust.Text = "";
                //Label1.Text = ex.ToString();
            }








        }
        catch (Exception ex)
        {
            btn_generate.Enabled = false;
            // ag_cust.Text = "";
        }

        try
        {
            if (CheckBox1.Checked == true)
            {
                if ((Convert.ToInt32(ag_cust2.Text) < 18) || (Convert.ToInt32(ag_cust2.Text) > 74))
                {
                    btn_generate.Enabled = false;
                }

                else if ((Convert.ToInt32(ag_cust.Text) < 18) || (Convert.ToInt32(ag_cust.Text) > 74))
                {
                    btn_generate.Enabled = false;
                }
                else if (Convert.ToInt32(ag_cust.Text) < Convert.ToInt32(ag_cust2.Text))
                {
                    btn_generate.Enabled = false;
                }


                else
                {
                    if ((txt_name.Text != "") && (txt_name2.Text != ""))
                    {
                        btn_generate.Enabled = true;
                    }
                    else
                    {
                        btn_generate.Enabled = false;
                    }


                }

            }
            else
            {

                if ((Convert.ToInt32(ag_cust.Text) < 18) || (Convert.ToInt32(ag_cust.Text) > 74))
                {
                    btn_generate.Enabled = false;
                }
                else
                {


                    if ((txt_name.Text != ""))
                    {
                        btn_generate.Enabled = true;
                    }
                    else
                    {
                        btn_generate.Enabled = false;
                    }
                }
            }
        }
        catch
        {
            btn_generate.Enabled = false;
        }

    }
    // ON Select Plan Term
    protected void prem_no_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            ////txt_tpd_term.Text = prem_no.Text;
            //txt_tpd_term.Text = (75 - Convert.ToInt32(ag_cust.Text)).ToString();

            //txt_cic_term.Text = prem_no.Text;

            ////txt_woc_term.Text = prem_no.Text;
            //txt_woc_term.Text = (75 - Convert.ToInt32(ag_cust.Text)).ToString();
            ////txt_adb_term.Text = prem_no.Text;
            //txt_adb_term.Text = (75 - Convert.ToInt32(ag_cust.Text)).ToString();

            ////txt_ad_term.Text = prem_no.Text;
            //txt_ad_term.Text = (75 - Convert.ToInt32(ag_cust.Text)).ToString();

            cb_ad.Enabled = true;
            cb_ci.Enabled = true;
            cb_ptd.Enabled = true;
            cb_adb.Enabled = true;

        }
        catch (Exception ex)
        {

        }
        try
        {
            cb_ptd.Checked = false;
            ptd_sa.Text = "";
            ptd_sa.Visible = false;


            txt_tpd_min_amt.Text = "";
            txt_tpd_max_amt.Text = "";

            ci_sa.Text = "";
            ci_sa.Visible = false;

            txt_cic_max_amt.Text = "";
            txt_cic_min_amt.Text = "";

            cmbwoc.Visible = false;

            cb_ci.Checked = false;
            cb_wp.Checked = false;
            cb_adb.Checked = false;
            cb_ad.Checked = false;


            txt_adb_min_amt.Text = "";
            txt_adb_max_amt.Text = "";
            adp_sa.Visible = false;

            txt_ad_max_amt.Text = "";
            txt_ad_min_amt.Text = "";

            ad_sa.Visible = false;

            cb_fib.Checked = false;
            fib_sa.Text = "";
            txt_fib_min_amt.Text = "";
            txt_fib_max_amt.Text = "";
            fib_sa.Visible = false;

        }
        catch (Exception ex)
        {
        }
        try
        {
            if (Convert.ToInt32(prem_no.Text) <= 40)
            {


                cb_fib.Enabled = true;
                fib_trm.Text = prem_no.Text;

                if (ddl_plan_type.Text == "HEMAYA PLUS")
                {
                    cb_fib.Enabled = true;
                }
            }
            else
            {
                fib_trm.Text = "40";
                cb_fib.Checked = false;
                fib_trm.Visible = false;
                fib_sa.Visible = false;
                cb_fib.Enabled = false;
            }
        }
        catch (Exception ex)
        {
        }

        try
        {
            txtContrbutionTerm.Items.Clear();
            int p = Convert.ToInt16(prem_no.Text);
            if (p <= 5)
            {
                txtContrbutionTerm.Items.Add(p.ToString());
            }
            else if ((p > 5) && (p <= 10))
            {
                txtContrbutionTerm.Items.Add("5");
                txtContrbutionTerm.Items.Add(p.ToString());
            }
            else if ((p >= 11) && (p <= 15))
            {
                txtContrbutionTerm.Items.Add("8");
                txtContrbutionTerm.Items.Add(p.ToString());
            }

            else if ((p >= 16) && (p <= 20))
            {
                txtContrbutionTerm.Items.Add("10");
                txtContrbutionTerm.Items.Add(p.ToString());
            }

            else if ((p >= 21) && (p <= 25))
            {
                txtContrbutionTerm.Items.Add("12");
                txtContrbutionTerm.Items.Add(p.ToString());
            }
            else if ((p >= 26) && (p <= 30))
            {
                txtContrbutionTerm.Items.Add("15");
                txtContrbutionTerm.Items.Add(p.ToString());
            }
            else if ((p >= 31) && (p <= 35))
            {
                txtContrbutionTerm.Items.Add("18");
                txtContrbutionTerm.Items.Add(p.ToString());
            }
            else if ((p >= 36))
            {
                txtContrbutionTerm.Items.Add("20");
                txtContrbutionTerm.Items.Add(p.ToString());
            }
        }
        catch
        {
        }
        if (l_frequency.SelectedValue == "0")
        {
            cb_wp.Enabled = false;
            cb_wp.Checked = false;
            cb_ptd.Enabled = true;
            CheckBox1.Checked = false;
            CheckBox1.Enabled = false;
            try
            {
                txtContrbutionTerm.Items.Clear();
                txtContrbutionTerm.Items.Add("1");
            }
            catch
            {
            }
        }
        if ((Convert.ToInt16(Session["Resident_Id"]) == 0) || (Convert.ToInt16(Session["Resident_Id"]) == 4))
        {

        }
        else
        {

            cb_ci.Checked = false;
            ci_sa.Text = "";
            cb_ci.Enabled = false;
            txt_cic_term.Text = "";
            txt_cic_max_amt.Text = "";
            txt_cic_min_amt.Text = "";

            cb_adb.Checked = false;
            adp_sa.Text = "";
            cb_adb.Enabled = false;
            txt_adb_term.Text = "";
            txt_adb_max_amt.Text = "";
            txt_adb_min_amt.Text = "";

            cb_ad.Checked = false;
            ad_sa.Text = "";
            cb_ad.Enabled = false;
            txt_ad_term.Text = "";
            txt_ad_max_amt.Text = "";
            txt_ad_min_amt.Text = "";

            cb_fib.Checked = false;
            fib_sa.Text = "";
            cb_fib.Enabled = false;
            txt_fib_min_amt.Text = "";
            txt_fib_min_amt.Text = "";


            cb_wp.Enabled = false;
            cb_wp.Checked = false;
            txt_woc_term.Text = "";




        }
        common();
        // Contribution term vs Plan term : updated by Salman 26 mar 2025
        SetHemayaRiderTerm();

        ScriptManager.GetCurrent(this.Page).SetFocus(this.prem_no);
    }

    protected void l_frequency_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (l_frequency.SelectedValue == "0")
        {
            cb_wp.Enabled = false;
            cb_wp.Checked = false;
            cb_ptd.Enabled = true;
            CheckBox1.Checked = false;
            CheckBox1.Enabled = false;
            try
            {

                txtContrbutionTerm.Items.Clear();


                txtContrbutionTerm.Items.Add("1");




            }
            catch
            {

            }


        }
        else
        {
            cb_wp.Enabled = true;
            CheckBox1.Enabled = true;



            try
            {

                txtContrbutionTerm.Items.Clear();

                int p = Convert.ToInt16(prem_no.Text);

                if (p <= 5)
                {
                    txtContrbutionTerm.Items.Add(p.ToString());
                }
                else if ((p > 5) && (p <= 10))
                {
                    txtContrbutionTerm.Items.Add("5");
                    txtContrbutionTerm.Items.Add(p.ToString());
                }
                else if ((p >= 11) && (p <= 15))
                {
                    txtContrbutionTerm.Items.Add("8");
                    txtContrbutionTerm.Items.Add(p.ToString());
                }

                else if ((p >= 16) && (p <= 20))
                {
                    txtContrbutionTerm.Items.Add("10");
                    txtContrbutionTerm.Items.Add(p.ToString());
                }

                else if ((p >= 21) && (p <= 25))
                {
                    txtContrbutionTerm.Items.Add("12");
                    txtContrbutionTerm.Items.Add(p.ToString());
                }

                else if ((p >= 26) && (p <= 30))
                {
                    txtContrbutionTerm.Items.Add("15");
                    txtContrbutionTerm.Items.Add(p.ToString());
                }
                else if ((p >= 31) && (p <= 35))
                {
                    txtContrbutionTerm.Items.Add("18");
                    txtContrbutionTerm.Items.Add(p.ToString());
                }
                else if ((p >= 36))
                {
                    txtContrbutionTerm.Items.Add("20");
                    txtContrbutionTerm.Items.Add(p.ToString());
                }


            }
            catch
            {

            }
        }
        if ((Convert.ToInt16(Session["Resident_Id"]) == 0) || (Convert.ToInt16(Session["Resident_Id"]) == 4))
        {

        }
        else
        {

            cb_ci.Checked = false;
            ci_sa.Text = "";
            cb_ci.Enabled = false;
            txt_cic_term.Text = "";
            txt_cic_max_amt.Text = "";
            txt_cic_min_amt.Text = "";

            cb_adb.Checked = false;
            adp_sa.Text = "";
            cb_adb.Enabled = false;
            txt_adb_term.Text = "";
            txt_adb_max_amt.Text = "";
            txt_adb_min_amt.Text = "";

            cb_ad.Checked = false;
            ad_sa.Text = "";
            cb_ad.Enabled = false;
            txt_ad_term.Text = "";
            txt_ad_max_amt.Text = "";
            txt_ad_min_amt.Text = "";

            cb_fib.Checked = false;
            fib_sa.Text = "";
            cb_fib.Enabled = false;
            txt_fib_min_amt.Text = "";
            txt_fib_min_amt.Text = "";


            cb_wp.Enabled = false;
            cb_wp.Checked = false;
            txt_woc_term.Text = "";




        }

        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.l_frequency);
    }

    protected void grth_SelectedIndexChanged(object sender, EventArgs e)
    {
        ScriptManager.GetCurrent(this.Page).SetFocus(this.grth);
    }
    //Permanent Total Disability
    protected void chk_tpd_CheckedChanged(object sender, EventArgs e)
    {
        string Rider_Permanent_Total_Disability = ConfigurationManager.AppSettings["Rider_Permanent_Total_Disability"];
        int Permanent_Total_Disability = Convert.ToInt32(Rider_Permanent_Total_Disability);

       
        try
        {
            if (ag_cust.Text != "")
            {

            }
            else
            {
                Label2.Text = "Sorry, your age is not valid";
                Label2.Visible = true;
                cb_ptd.Checked = false;
                return;
            }
        }
        catch
        {
            Label2.Text = "Sorry, your age is not valid";
            Label2.Visible = true;
            cb_ptd.Checked = false;
            return;
        }


        try
        {
            if (cb_ptd.Checked == true && Convert.ToInt32(ag_cust.Text) < 18 || Convert.ToInt32(ag_cust.Text) > 64)
            {
                Label2.Text = "Sorry, your age is not applicable for this benefit.";
                Label2.Visible = true;
                cb_ptd.Checked = false;
                return;
            }
            // Old Logic 9 May 2025 comment on
            //else if (cb_ptd.Checked == true && Convert.ToInt32(Convert.ToInt32(ag_cust.Text)) > 75)
            //else if (cb_ptd.Checked == true && Convert.ToInt32(Convert.ToInt32(ag_cust.Text) + Convert.ToInt32(prem_no.Text)) > 75)
            //        {
            //    Label2.Text = "Sorry, your age is not applicable for this benefit.";
            //    Label2.Visible = true;
            //    cb_ptd.Checked = false;
            //    return;
            //}

            if (CheckBox1.Checked == true)
            {
                if (cb_ptd.Checked == true && Convert.ToInt32(ag_cust2.Text) < 18 || Convert.ToInt32(ag_cust2.Text) > 64)
                {
                    Label2.Text = "Sorry, your age is not applicable for this benefit.";
                    Label2.Visible = true;
                    cb_ptd.Checked = false;
                    return;
                }
                // Old Logic 9 May 2025 comment on
                //else if (cb_ptd.Checked == true && Convert.ToInt32(Convert.ToInt32(ag_cust2.Text) + Convert.ToInt32(prem_no.Text)) > 75)
                //else if (cb_ptd.Checked == true && Convert.ToInt32(Convert.ToInt32(ag_cust2.Text) ) > 75)
                //        {
                //    Label2.Text = "Sorry, your age is not applicable for this benefit.";
                //    Label2.Visible = true;
                //    cb_ptd.Checked = false;
                //    return;
                //}

            }
            try
            {
                if (cb_ptd.Checked == true)
                {
                    ptd_sa.Visible = true;
                    ptd_sa.Enabled = true;
                    if (l_currency.Text == "USD")
                    {
                        ptd_sa.Text = "15000";
                        txt_tpd_min_amt.Text = "15000";

                        try
                        {
                            if (Convert.ToDouble(sa.Text) > 2043040)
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

                        try
                        {
                            // New Logic 9 May 2025 by Salman
                            if ( (Convert.ToInt32(ag_cust.Text) + Convert.ToInt32(prem_no.Text)) < Permanent_Total_Disability)
                            {
                                txt_tpd_term.Text = (Convert.ToInt32(prem_no.Text)).ToString();
                            }
                            else
                            {
                                txt_tpd_term.Text = (Permanent_Total_Disability - Convert.ToInt32(ag_cust.Text)).ToString();
                            }
                            // Old Logic 9 May 2025 comment on
                            ////txt_tpd_term.Text = prem_no.Text;
                            //txt_tpd_term.Text = (75 - Convert.ToInt32(ag_cust.Text)).ToString();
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
                            if (Convert.ToDouble(sa.Text) > 7500000)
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

                        try
                        {
                            // New Logic 9 May 2025 by Salman
                            if ((Convert.ToInt32(ag_cust.Text) + Convert.ToInt32(prem_no.Text)) < Permanent_Total_Disability)
                            {
                                txt_tpd_term.Text = (Convert.ToInt32(prem_no.Text)).ToString();
                            }
                            else
                            {
                                txt_tpd_term.Text = (Permanent_Total_Disability - Convert.ToInt32(ag_cust.Text)).ToString();
                            }
                            // Old Logic 9 May 2025 comment on
                            //txt_tpd_term.Text = prem_no.Text;
                            //txt_tpd_term.Text = (75 - Convert.ToInt32(ag_cust.Text)).ToString();
                        }
                        catch (Exception ex)
                        {

                        }

                        ptd_sa.Focus();
                    }
                }
                else
                {
                    ptd_sa.Text = "";
                    ptd_sa.Visible = false;
                    txt_tpd_term.Text = "";
                    txt_tpd_min_amt.Text = "";
                    txt_tpd_max_amt.Text = "";
                    ptd_sa.Enabled = false;
                }

            }
            catch (Exception ex)
            {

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
                    txt_tpd_min_amt.Text = Convert.ToDouble(Convert.ToDouble(ptd_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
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

        if (cb_ptd.Checked == false)
        {
            cb_ci.Enabled = true;
            if (l_frequency.SelectedValue != "0")
            {
                cb_wp.Enabled = true;
            }
        }
        else
        {
            cb_ci.Enabled = false;
            cb_ci.Checked = false;
            if (l_frequency.SelectedValue == "0")
            {
                cb_wp.Enabled = false;
                cb_wp.Checked = false;
            }
            if (ddl_plan_type.SelectedValue == "2")
            {
                cb_wp.Enabled = false;
                cb_wp.Checked = false;
            }
        }

        if (cb_ptd.Checked == false)
        {
            if ((Convert.ToInt16(Session["Resident_Id"]) == 0) || (Convert.ToInt16(Session["Resident_Id"]) == 4))
            {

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

                cb_wp.Checked = false;

                txt_cic_term.Text = "";
                txt_ad_term.Text = "";

                txt_cic_max_amt.Text = "";
                txt_cic_min_amt.Text = "";

                txt_fib_min_amt.Text = "";
                txt_fib_min_amt.Text = "";

            }
        }
        common();
    }
    // Critical Illness Rider Term
    protected void chk_cic_CheckedChanged(object sender, EventArgs e)
    {

        string Rider_Critical_Illness = ConfigurationManager.AppSettings["Rider_Critical_Illness"];
        int Critical_Illness = Convert.ToInt32(Rider_Critical_Illness);

       
        try
        {
            if (ag_cust.Text != "")
            {

            }
            else
            {
                Label2.Text = "Sorry, your age is not valid";
                Label2.Visible = true;
                cb_ci.Checked = false;
                return;
            }
        }
        catch
        {
            Label2.Text = "Sorry, your age is not valid";
            Label2.Visible = true;
            cb_ci.Checked = false;
            return;
        }


        try
        {
            if (cb_ci.Checked == true && (Convert.ToInt32(ag_cust.Text) < 18 || Convert.ToInt32(ag_cust.Text) > 64))
            {
                Label2.Text = "Sorry, your age is not applicable for this benefit.";
                Label2.Visible = true;
                cb_ci.Checked = false;
                return;
            }


            if (CheckBox1.Checked == true)
            {
                if (cb_ci.Checked == true && (Convert.ToInt32(ag_cust2.Text) < 18 || Convert.ToInt32(ag_cust2.Text) > 64))
                {
                    Label2.Text = "Sorry, your age is not applicable for this benefit.";
                    Label2.Visible = true;
                    cb_ci.Checked = false;
                    return;
                }

            }

            try
            {
                if (cb_ci.Checked == true)
                {
                    ci_sa.Visible = true;
                    ci_sa.Enabled = true;
                    if (l_currency.Text == "USD")
                    {
                        ci_sa.Text = "15000";
                        txt_cic_min_amt.Text = "15000";


                        try
                        {
                            if (Convert.ToDouble(sa.Text) > 2500000)
                            {
                                txt_cic_max_amt.Text = "1250000";
                            }
                            else
                            {

                                if (ddl_plan_type.Text == "1")
                                {
                                    txt_cic_max_amt.Text = Convert.ToString(Convert.ToDouble(sa.Text) / 2);
                                }
                                else
                                {
                                    txt_cic_max_amt.Text = Convert.ToString(Convert.ToDouble(sa.Text));
                                }
                            }
                        }
                        catch (Exception ex)
                        {

                        }
                    }
                    else
                    {
                        ci_sa.Text = "50000";
                        txt_cic_min_amt.Text = "50000";
                        try
                        {
                            if (Convert.ToDouble(sa.Text) > 9160000)
                            {
                                txt_cic_max_amt.Text = "4580000";
                            }
                            else
                            {
                                if (ddl_plan_type.Text == "1")
                                {
                                    txt_cic_max_amt.Text = Convert.ToString(Convert.ToDouble(sa.Text) / 2);
                                }
                                else
                                {
                                    txt_cic_max_amt.Text = Convert.ToString(Convert.ToDouble(sa.Text));
                                }
                            }
                        }
                        catch (Exception ex)
                        {

                        }

                        ci_sa.Focus();
                    }

                    try
                    {
                        //New logic 9 May 2025 by Salman
                        if ((Convert.ToInt32(ag_cust.Text) + Convert.ToInt32(prem_no.Text)) < Critical_Illness)
                        {
                            txt_cic_term.Text = (Convert.ToInt32(prem_no.Text)).ToString();
                        }
                        else
                        {
                            txt_cic_term.Text = (Critical_Illness - Convert.ToInt32(ag_cust.Text)).ToString();
                        }
                        //old logic 9 May 2025
                        //txt_cic_term.Text = prem_no.Text;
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
                    ci_sa.Enabled = false;
                }

            }

            catch (Exception ex)
            {

            }
        }
        catch (Exception ex)
        {

        }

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

        if (cb_ci.Checked == false)
        {
            cb_ptd.Enabled = true;
        }
        else
        {
            cb_ptd.Enabled = false;
            cb_ptd.Checked = false;
            ptd_sa.Text = "";
            txt_tpd_term.Text = "";
            txt_tpd_min_amt.Text = "";
            txt_tpd_max_amt.Text = "";
        }
        common();
    }
    //Waiver of Contribution
    protected void chk_woc_CheckedChanged(object sender, EventArgs e)
    {
        string Rider_Waiver_of_Contribution = ConfigurationManager.AppSettings["Rider_Waiver_of_Contribution"];
        int Waiver_of_Contribution = Convert.ToInt32(Rider_Waiver_of_Contribution);

        
        try
        {
            if (ag_cust.Text != "")
            {

            }
            else
            {
                Label2.Text = "Sorry, your age is not valid";
                Label2.Visible = true;
                cb_wp.Checked = false;
                return;
            }
        }
        catch
        {
            Label2.Text = "Sorry, your age is not valid";
            Label2.Visible = true;
            cb_wp.Checked = false;
            return;
        }
        try
        {

            if (cb_wp.Checked == true && (Convert.ToInt32(ag_cust.Text) < 18 || Convert.ToInt32(ag_cust.Text) > 64))
            {
                Label2.Text = "Sorry, your age is not applicable for this benefit.";
                Label2.Visible = true;
                cb_wp.Checked = false;
                return;
            }
            // // Old Logic 9 May 2025 by Salman comment on
            //else if (cb_wp.Checked == true && (Convert.ToInt32(ag_cust.Text) + Convert.ToInt32(prem_no.Text)) > 75)
            //else if (cb_wp.Checked == true && (Convert.ToInt32(ag_cust.Text) ) > 75)
            //        {
            //    Label2.Text = "Sorry, your age is not applicable for this benefit.";
            //    Label2.Visible = true;
            //    cb_wp.Checked = false;
            //    return;
            //}

            if (CheckBox1.Checked == true)
            {
                if (cb_wp.Checked == true && (Convert.ToInt32(ag_cust2.Text) < 18 || Convert.ToInt32(ag_cust2.Text) > 64))
                {
                    Label2.Text = "Sorry, your age is not applicable for this benefit.";
                    Label2.Visible = true;
                    cb_wp.Checked = false;
                    return;
                }
                // Old Logic 9 May 2025 by Salman comment on
                //else if (cb_wp.Checked == true && (Convert.ToInt32(ag_cust2.Text) + Convert.ToDouble(prem_no.Text)) > 75)
                //else if (cb_wp.Checked == true && (Convert.ToInt32(ag_cust2.Text)) > 75)
                //        {
                //    Label2.Text = "Sorry, your age is not applicable for this benefit.";
                //    Label2.Visible = true;
                //    cb_wp.Checked = false;
                //    return;

                //}

                if (cb_wp.Checked == true)
                {
                    // Old Logic 9 May 2025 by Salman
                    //txt_woc_term.Text = prem_no.Text;
                    //txt_woc_term.Text = (75 - Convert.ToInt32(ag_cust.Text)).ToString();

                    // New Logic 9 May 2025 by Salman
                    if ((Convert.ToInt32(ag_cust.Text) + Convert.ToInt32(prem_no.Text)) < Waiver_of_Contribution)
                    {
                        txt_woc_term.Text = (Convert.ToInt32(prem_no.Text)).ToString();
                    }
                    else
                    {
                        txt_woc_term.Text = (Waiver_of_Contribution - Convert.ToInt32(ag_cust.Text)).ToString();
                    }
                }
                else
                {
                    txt_woc_term.Text = "";
                }
            }

            else
            {
                if (cb_wp.Checked == true)
                {
                    // Old Logic 9 May 2025 by Salman
                    //txt_woc_term.Text = txtContrbutionTerm.Text;
                    //txt_woc_term.Text = (75 - Convert.ToInt32(ag_cust.Text)).ToString();
                    
                    // New Logic 9 May 2025 by Salman
                    if ((Convert.ToInt32(ag_cust.Text) + Convert.ToInt32(prem_no.Text)) < Waiver_of_Contribution)
                    {
                        txt_woc_term.Text = (Convert.ToInt32(prem_no.Text)).ToString();
                    }
                    else
                    {
                        txt_woc_term.Text = (Waiver_of_Contribution - Convert.ToInt32(ag_cust.Text)).ToString();
                    }
                }
                else
                {
                    txt_woc_term.Text = "";
                }

            }

        }
        catch (Exception ex)
        {

        }

        cmbwoc.Visible = false;

        if (cb_wp.Checked == true)
        {
            if (CheckBox1.Checked == true)
            {
                cmbwoc.Visible = true;
            }
            else
            {
                cmbwoc.Visible = false;
            }
        }

        if (ddl_plan_type.SelectedValue == "2")
        {

            if (cb_wp.Checked == true)
            {
                cb_ptd.Checked = false;
                cb_ptd.Enabled = false;
            }

            else
            {
                cb_ptd.Enabled = true;
            }
        }
        common();
    }
    //Accidental Death Benefit
    protected void chk_adb_CheckedChanged1(object sender, EventArgs e)
    {
        string Rider_Accidental_Death_Benefit = ConfigurationManager.AppSettings["Rider_Accidental_Death_Benefit"];
        int Accidental_Death_Benefit = Convert.ToInt32(Rider_Accidental_Death_Benefit);


        try
        {
            if (ag_cust.Text != "")
            {

            }
            else
            {
                Label2.Text = "Sorry, your age is not valid";
                Label2.Visible = true;
                cb_adb.Checked = false;
                return;
            }
        }
        catch
        {
            Label2.Text = "Sorry, your age is not valid";
            Label2.Visible = true;
            cb_adb.Checked = false;
            return;
        }

        try
        {
            if (cb_adb.Checked == true && (Convert.ToInt32(ag_cust.Text) < 18 || Convert.ToInt32(ag_cust.Text) > 64))
            {
                Label2.Text = "Sorry, your age is not applicable for this benefit.";
                Label2.Visible = true;
                cb_adb.Checked = false;
                return;

            }
            //else if (cb_adb.Checked == true && (Convert.ToInt32(ag_cust.Text) + Convert.ToInt32(prem_no.Text)) > 75)
            //else if (cb_adb.Checked == true && (Convert.ToInt32(ag_cust.Text)) > 75)
            //{
            //    Label2.Text = "Sorry, your age is not applicable for this benefit.";
            //    Label2.Visible = true;
            //    cb_adb.Checked = false;
            //    return;
            //}

            if (CheckBox1.Checked == true)
            {
                if (cb_adb.Checked == true && (Convert.ToInt32(ag_cust2.Text) < 18 || Convert.ToInt32(ag_cust2.Text) > 64))
                {
                    Label2.Text = "Sorry, your age is not applicable for this benefit.";
                    Label2.Visible = true;
                    cb_adb.Checked = false;
                    return;
                }
                //else if (cb_adb.Checked == true && (Convert.ToInt32(ag_cust2.Text) + Convert.ToInt32(prem_no.Text)) > 75)
                //else if (cb_adb.Checked == true && (Convert.ToInt32(ag_cust2.Text)) > 75)
                //{
                //    Label2.Text = "Sorry, your age is not applicable for this benefit.";
                //    Label2.Visible = true;
                //    cb_adb.Checked = false;
                //    return;
                //}
            }
            try
            {
                if (cb_adb.Checked == true)
                {
                    adp_sa.Visible = true;
                    adp_sa.Enabled = true;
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

                    try
                    {
                        // New Logic 9 May 2025 by Salman
                        if ((Convert.ToInt32(ag_cust.Text) + Convert.ToInt32(prem_no.Text)) < Accidental_Death_Benefit)
                        {
                            txt_adb_term.Text = (Convert.ToInt32(prem_no.Text)).ToString();
                        }
                        else
                        {
                            txt_adb_term.Text = (Accidental_Death_Benefit - Convert.ToInt32(ag_cust.Text)).ToString();
                        }
                        // Old Logic 9 May 2025 comment on
                        //txt_adb_term.Text = prem_no.Text;
                        //txt_adb_term.Text = (75 - Convert.ToInt32(ag_cust.Text)).ToString();

                    }
                    catch (Exception ex)
                    {

                    }
                }

                else
                {
                    v_adb_sa = 0;
                    adp_sa.Text = "0";
                    txt_adb_term.Text = "";
                    txt_adb_min_amt.Text = "";
                    txt_adb_max_amt.Text = "";
                    adp_sa.Visible = false;
                    adp_sa.Enabled = false;
                }

            }
            catch (Exception ex)
            {

            }
        }

        catch (Exception ex)
        {

        }

        try
        {
            if (cb_adb.Checked == true)
            {
                if (Convert.ToDouble(adp_sa.Text) > 0)
                {
                    adp_sa.Text = Convert.ToDouble(Convert.ToDouble(adp_sa.Text.Replace(",", string.Empty))).ToString("#,##0"); ;
                }

                if (Convert.ToDouble(txt_adb_min_amt.Text) > 0)
                {
                    txt_adb_min_amt.Text = Convert.ToDouble(Convert.ToDouble(txt_adb_min_amt.Text.Replace(",", string.Empty))).ToString("#,##0");
                }

                if (Convert.ToDouble(txt_adb_max_amt.Text) > 0)
                {
                    txt_adb_max_amt.Text = Convert.ToDouble(Convert.ToDouble(txt_adb_max_amt.Text.Replace(",", string.Empty))).ToString("#,##0");
                }
            }

        }
        catch (Exception ex)
        {

        }

        common();

    }
    //Accidental Total or Partial Permanent Disability
    protected void chk_ad_CheckedChanged1(object sender, EventArgs e)
    {
        string Rider_Accidental_Total_or_Partial_Permanent_Disability = ConfigurationManager.AppSettings["Rider_Accidental_Total_or_Partial_Permanent_Disability"];
        int Accidental_Total_or_Partial_Permanent_Disability = Convert.ToInt32(Rider_Accidental_Total_or_Partial_Permanent_Disability);

        try
        {
            if (ag_cust.Text != "")
            {

            }
            else
            {
                Label2.Text = "Sorry, your age is not valid";
                Label2.Visible = true;
                cb_ad.Checked = false;
                return;
            }
        }
        catch
        {
            Label2.Text = "Sorry, your age is not valid";
            Label2.Visible = true;
            cb_ad.Checked = false;
            return;
        }
        try
        {
            if (cb_ad.Checked == true && (Convert.ToInt32(ag_cust.Text) < 18 || Convert.ToInt32(ag_cust.Text) > 64))
            {
                Label2.Text = "Sorry, your age is not applicable for this benefit.";
                Label2.Visible = true;
                cb_ad.Checked = false;
                return;
            }

            //else if (cb_ad.Checked == true && (Convert.ToInt32(ag_cust.Text) + Convert.ToInt32(prem_no.Text)) > 70)
            //else if (cb_ad.Checked == true && (Convert.ToInt32(ag_cust.Text) ) > 70)
            //        {
            //    Label2.Text = "Sorry, your age is not applicable for this benefit.";
            //    Label2.Visible = true;
            //    cb_ad.Checked = false;
            //    return;
            //}

            if (CheckBox1.Checked == true)
            {
                if (cb_ad.Checked == true && (Convert.ToInt32(ag_cust2.Text) < 18 || Convert.ToInt32(ag_cust2.Text) > 64))
                {
                    Label2.Text = "Sorry, your age is not applicable for this benefit.";
                    Label2.Visible = true;
                    cb_ad.Checked = false;
                    return;
                }
                //else if (cb_ad.Checked == true && (Convert.ToInt32(ag_cust2.Text) + Convert.ToDouble(prem_no.Text)) > 70)
                //else if (cb_ad.Checked == true && (Convert.ToInt32(ag_cust2.Text)) > 70)
                //        {
                //    Label2.Text = "Sorry, your age is not applicable for this benefit.";
                //    Label2.Visible = true;
                //    cb_ad.Checked = false;
                //    return;
                //}
            }

            try
            {
                if (cb_ad.Checked == true)
                {
                    ad_sa.Visible = true;
                    ad_sa.Enabled = true;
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
                        // New Logic 9 May 2025 by Salman
                        if ((Convert.ToInt32(ag_cust.Text) + Convert.ToInt32(prem_no.Text)) < Accidental_Total_or_Partial_Permanent_Disability)
                        {
                            txt_ad_term.Text = (Convert.ToInt32(prem_no.Text)).ToString();
                        }
                        else
                        {
                            txt_ad_term.Text = (Accidental_Total_or_Partial_Permanent_Disability - Convert.ToInt32(ag_cust.Text)).ToString();
                        }
                        // Old Logic 9 May 2025 comment on
                        //txt_ad_term.Text = prem_no.Text;
                        //txt_ad_term.Text = (75 - Convert.ToInt32(ag_cust.Text)).ToString();
                    }
                    catch (Exception ex)
                    {

                    }
                    // Old Logic 9 May 2025 comment on
                    //txt_ad_term.Text = prem_no.Text;
                    //txt_ad_term.Text = (75 - Convert.ToInt32(ag_cust.Text)).ToString();
                }
                else
                {
                    v_ad_sa = 0;
                    ad_sa.Text = "0";
                    txt_ad_max_amt.Text = "";
                    txt_ad_min_amt.Text = "";
                    txt_ad_term.Text = "";
                    ad_sa.Visible = false;
                    ad_sa.Enabled = false;
                }
            }
            catch (Exception ex)
            {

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
    }
    //Family Income Benefit
    protected void chk_Fib_CheckedChanged1(object sender, EventArgs e)
    {
        string Rider_Family_Income_Benefit = ConfigurationManager.AppSettings["Rider_Family_Income_Benefit"];
        int Family_Income_Benefit = Convert.ToInt32(Rider_Family_Income_Benefit);
        try
        {
            if (ag_cust.Text != "")
            {

            }
            else
            {
                Label2.Text = "Sorry, your age is not valid";
                Label2.Visible = true;
                cb_fib.Checked = false;
                return;
            }
        }
        catch
        {
            Label2.Text = "Sorry, your age is not valid";
            Label2.Visible = true;
            cb_fib.Checked = false;
            return;
        }

        try
        {
            if (cb_fib.Checked == true && (Convert.ToInt32(ag_cust.Text) < 18 || Convert.ToInt32(ag_cust.Text) > 74))
            {
                Label2.Text = "Sorry, your age is not applicable for this benefit.";
                Label2.Visible = true;
                cb_fib.Checked = false;
                return;
            }

            if (CheckBox1.Checked == true)
            {
                if (cb_fib.Checked == true && (Convert.ToInt32(ag_cust2.Text) < 18 || Convert.ToInt32(ag_cust2.Text) > 74))
                {
                    Label2.Text = "Sorry, your age is not applicable for this benefit.";
                    Label2.Visible = true;
                    cb_fib.Checked = false;
                    return;
                }
            }

            try
            {
                if (cb_fib.Checked == true)
                {
                    fib_sa.Visible = true;
                    fib_trm.Visible = true;
                    fib_sa.Enabled = true;

                    fib = 1;
                }

                else
                {
                    fib_sa.Text = "0";
                    fib_sa.Enabled = false;
                    v_fib_sa = 0;
                    fib_sa.Visible = false;
                    fib_trm.Visible = false;

                    fib = 0;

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

                    try
                    {
                        // New Logic 9 May 2025 by Salman
                        if ((Convert.ToInt32(ag_cust.Text) + Convert.ToInt32(prem_no.Text)) < Family_Income_Benefit)
                        {
                            fib_trm.Text = (Convert.ToInt32(prem_no.Text)).ToString();
                        }
                        else
                        {
                            fib_trm.Text = (Family_Income_Benefit - Convert.ToInt32(ag_cust.Text)).ToString();
                        }
                        // Old Logic 9 May 2025 comment on
                        //if (Convert.ToDouble(prem_no.Text) <= 40)
                        //{
                        //    fib_trm.Text = prem_no.SelectedValue;
                        //}

                        //else
                        //{
                        //    fib_trm.Text = "40";
                        //}
                    }
                    catch (Exception ex)
                    {

                    }

                    fib_sa.Focus();
                }
                else
                {
                    fib_sa.Text = "0";
                    txt_fib_min_amt.Text = "";
                    fib_sa.Visible = false;
                }


            }
            catch (Exception ex)
            {

            }

        }
        catch (Exception ex)
        {

        }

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
    }
    public void clear()
    {
        try
        {
            cb_ad.Checked = false;
            cb_ci.Checked = false;
            cb_ptd.Checked = false;
            cb_wp.Checked = false;
            cb_adb.Checked = false;
            cb_fib.Checked = false;

            cb_ad.Enabled = true;
            cb_ci.Enabled = true;
            cb_ptd.Enabled = true;
            cb_fib.Enabled = true;
            cb_adb.Enabled = true;

            txt_woc_term.Text = "";
            txt_tpd_term.Text = "";
            txt_tpd_min_amt.Text = "";
            txt_tpd_max_amt.Text = "";
            ptd_sa.Text = "";

            txt_cic_term.Text = "";
            txt_cic_max_amt.Text = "";
            txt_cic_min_amt.Text = "";
            ci_sa.Text = "";

            txt_adb_term.Text = "";
            txt_adb_min_amt.Text = "";
            txt_adb_max_amt.Text = "";
            adp_sa.Text = "";

            txt_ad_max_amt.Text = "";
            txt_ad_min_amt.Text = "";
            txt_ad_term.Text = "";
            ad_sa.Text = "";
            ad_sa.Visible = false;

            txt_fib_min_amt.Text = "";
            txt_fib_max_amt.Text = "";
            fib_trm.Text = "";
            fib_sa.Text = "";
            fib_trm.Visible = false;
            fib_sa.Visible = false;

            txt_woc_term.Text = "";
            ptd_sa.Text = "";
            ptd_sa.Visible = false;
            txt_tpd_term.Text = "";
            txt_tpd_min_amt.Text = "";
            txt_tpd_max_amt.Text = "";
            ptd_sa.Enabled = false;
            ci_sa.Text = "";
            ci_sa.Visible = false;
            txt_cic_term.Text = "";
            txt_cic_max_amt.Text = "";
            txt_cic_min_amt.Text = "";
            ci_sa.Enabled = false;
            v_adb_sa = 0;
            adp_sa.Text = "0";
            txt_adb_term.Text = "";
            txt_adb_min_amt.Text = "";
            txt_adb_max_amt.Text = "";
            adp_sa.Visible = false;
            adp_sa.Enabled = false;
            v_ad_sa = 0;
            ad_sa.Text = "0";
            txt_ad_max_amt.Text = "";
            txt_ad_min_amt.Text = "";
            txt_ad_term.Text = "";
            ad_sa.Visible = false;
            ad_sa.Enabled = false;
            fib_sa.Text = "0";
            txt_fib_min_amt.Text = "";
            fib_sa.Visible = false;
        }
        catch
        {

        }

    }

    protected void ptd_sa_TextChanged(object sender, EventArgs e)
    {

        try
        {
            if (ptd_sa.Text == "")
            {
                ptd_sa.Text = txt_tpd_min_amt.Text;
            }

            ptd_sa.Text = Convert.ToDouble(Convert.ToDouble(ptd_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
            if (l_currency.Text == "USD")
            {
                if (Convert.ToDouble(ptd_sa.Text) < 15000)
                {
                    ptd_sa.Text = txt_tpd_min_amt.Text;
                }
            }
            else if (l_currency.Text == "AED")
            {
                if (Convert.ToDouble(ptd_sa.Text) < 50000)
                {
                    ptd_sa.Text = txt_tpd_min_amt.Text;
                }
            }


        }
        catch (Exception ex)
        {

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
            }
            else if (Convert.ToDouble(txt_tpd_max_amt.Text) < Convert.ToDouble(ptd_sa.Text))
            {
                ptd_sa.Text = txt_tpd_max_amt.Text;
            }

            if (Convert.ToDouble(ptd_sa.Text) > 0)
            {
                ptd_sa.Text = Convert.ToDouble(Convert.ToDouble(ptd_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
            }

        }
        catch (Exception ex)
        {

        }
        common();
    }

    protected void ci_sa_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if (ci_sa.Text == "")
            {
                ci_sa.Text = txt_cic_min_amt.Text;
            }

            ci_sa.Text = Convert.ToDouble(Convert.ToDouble(ci_sa.Text.Replace(",", string.Empty))).ToString("#,##0");

            if (l_currency.Text == "USD")
            {
                if (Convert.ToDouble(ci_sa.Text) < 15000)
                {
                    ci_sa.Text = txt_cic_min_amt.Text;
                }
            }
            else if (l_currency.Text == "AED")
            {
                if (Convert.ToDouble(ci_sa.Text) < 50000)
                {
                    ci_sa.Text = txt_cic_min_amt.Text;
                }

            }



        }
        catch (Exception ex)
        {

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
            }
            else if (Convert.ToDouble(txt_cic_max_amt.Text) < Convert.ToDouble(ci_sa.Text))
            {
                ci_sa.Text = txt_cic_max_amt.Text;
            }
            if (Convert.ToDouble(ci_sa.Text) > 0)
            {
                ci_sa.Text = Convert.ToDouble(Convert.ToDouble(ci_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
            }
        }

        catch (Exception ex)
        {

        }
        common();
    }

    protected void adp_sa_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if (adp_sa.Text == "")
            {
                adp_sa.Text = txt_adb_min_amt.Text;
            }

            adp_sa.Text = Convert.ToDouble(Convert.ToDouble(adp_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
            if (l_currency.Text == "USD")
            {
                if (Convert.ToDouble(adp_sa.Text) < 15000)
                {
                    adp_sa.Text = txt_adb_min_amt.Text;
                }
            }
            else if (l_currency.Text == "AED")
            {
                if (Convert.ToDouble(adp_sa.Text) < 50000)
                {
                    adp_sa.Text = txt_adb_min_amt.Text;
                }
            }

        }
        catch (Exception ex)
        {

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
            }
            else if (Convert.ToDouble(txt_adb_max_amt.Text) < Convert.ToDouble(adp_sa.Text))
            {
                adp_sa.Text = txt_adb_max_amt.Text;
            }
            if (Convert.ToDouble(adp_sa.Text) > 0)
            {
                adp_sa.Text = Convert.ToDouble(Convert.ToDouble(adp_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
            }

        }
        catch (Exception ex)
        {

        }
        common();
    }

    protected void ad_sa_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if (ad_sa.Text == "")
            {
                ad_sa.Text = txt_ad_min_amt.Text;
            }


            ad_sa.Text = Convert.ToDouble(Convert.ToDouble(ad_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
            if (l_currency.Text == "USD")
            {
                if (Convert.ToDouble(ad_sa.Text) < 15000)
                {
                    ad_sa.Text = txt_ad_min_amt.Text;
                }
            }
            else if (l_currency.Text == "AED")
            {
                if (Convert.ToDouble(ad_sa.Text) < 50000)
                {
                    ad_sa.Text = txt_ad_min_amt.Text;
                }
            }

        }
        catch (Exception ex)
        {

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
            }
            else if (Convert.ToDouble(txt_ad_max_amt.Text) < Convert.ToDouble(ad_sa.Text))
            {
                ad_sa.Text = txt_ad_max_amt.Text;
            }
            if (Convert.ToDouble(ad_sa.Text) > 0)
            {
                ad_sa.Text = Convert.ToDouble(Convert.ToDouble(ad_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
            }
        }
        catch (Exception ex)
        {

        }
        common();
    }

    protected void fib_sa_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if (fib_sa.Text == "")
            {
                fib_sa.Text = txt_fib_min_amt.Text;
            }


            fib_sa.Text = Convert.ToDouble(Convert.ToDouble(fib_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
            if (l_currency.Text == "USD")
            {
                if (Convert.ToDouble(fib_sa.Text) < 300)
                {
                    fib_sa.Text = txt_fib_min_amt.Text;
                }
            }
            else if (l_currency.Text == "AED")
            {
                if (Convert.ToDouble(fib_sa.Text) < 1000)
                {
                    fib_sa.Text = txt_fib_min_amt.Text;
                }
            }


        }
        catch (Exception ex)
        {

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

    protected void btn_recall_Click(object sender, EventArgs e)
    {
        try
        {
            btn_generate.Visible = true;
            btnillust.Visible = false;
            btnrecall.Visible = false;
            Panel1.Enabled = true;
            Panel22.Enabled = true;
            Panel21.Enabled = true;
            ddl_plan_type.Enabled = true;
            CheckBox1.Enabled = true;
            cb_wp.Enabled = true;
            cb_ci.Enabled = true;
            cb_ptd.Enabled = true;
            txtcontribution.Text = "";
            //  DropCountry.SelectedValue = "UAE";
        }

        catch (Exception ex)
        {

        }
        try
        {
            cb_ad.Checked = false;
            cb_ci.Checked = false;
            cb_ptd.Checked = false;
            cb_wp.Checked = false;
            cb_adb.Checked = false;
            cb_fib.Checked = false;
        }
        catch (Exception ex)
        {

        }


        l_frequency.SelectedValue = "12";
        try
        {
            txt_tpd_term.Text = prem_no.Text;
            txt_cic_term.Text = prem_no.Text;
            txt_woc_term.Text = prem_no.Text;
            txt_adb_term.Text = prem_no.Text;
            txt_ad_term.Text = prem_no.Text;



        }
        catch (Exception ex)
        {

        }
        //salman
        string cconn1 = ConfigurationManager.ConnectionStrings["Microsoft_Jet_OLEDB"].ConnectionString;

        string physicalPath3 = HttpContext.Current.Request.MapPath(@"~\App_Data\dbterm.mdb");
        //string cconn = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + physicalPath3 + " ";
        string cconn = cconn1 + physicalPath3 + " ";

        try
        {
            OleDbConnection myconnection1 = new OleDbConnection();
            myconnection1 = new OleDbConnection(cconn);
            string prod_sqry;
            OleDbCommand prod_mCmmd = new OleDbCommand();
            OleDbDataReader prod_dr;
            myconnection1.Open();
            prod_sqry = "";
            prod_sqry = "Select reg_ID from regional where  reg_nm ='" + DropCountry.Text + "' ";
            prod_mCmmd = new OleDbCommand(prod_sqry, myconnection1);
            prod_dr = prod_mCmmd.ExecuteReader();
            while (prod_dr.Read())
            {
                Session["Resident_Id"] = Convert.ToInt16(prod_dr[0]);
            }
            myconnection1.Close();

            prod_mCmmd.Cancel();
        }
        catch
        {

        }
        try
        {
            cb_fib.Enabled = true;

        }
        catch (Exception ex)
        {

        }
        Session["Resident"] = DropCountry.Text;




        try
        {

            txtContrbutionTerm.Items.Clear();

            int p = Convert.ToInt16(prem_no.Text);

            if (p <= 5)
            {
                txtContrbutionTerm.Items.Add(p.ToString());
            }
            else if ((p > 5) && (p <= 10))
            {
                txtContrbutionTerm.Items.Add("5");
                txtContrbutionTerm.Items.Add(p.ToString());
            }
            else if ((p >= 11) && (p <= 15))
            {
                txtContrbutionTerm.Items.Add("8");
                txtContrbutionTerm.Items.Add(p.ToString());
            }

            else if ((p >= 16) && (p <= 20))
            {
                txtContrbutionTerm.Items.Add("10");
                txtContrbutionTerm.Items.Add(p.ToString());
            }

            else if ((p >= 21) && (p <= 25))
            {
                txtContrbutionTerm.Items.Add("12");
                txtContrbutionTerm.Items.Add(p.ToString());
            }

            else if ((p >= 26) && (p <= 30))
            {
                txtContrbutionTerm.Items.Add("15");
                txtContrbutionTerm.Items.Add(p.ToString());
            }
            else if ((p >= 31) && (p <= 35))
            {
                txtContrbutionTerm.Items.Add("18");
                txtContrbutionTerm.Items.Add(p.ToString());
            }
            else if ((p >= 36))
            {
                txtContrbutionTerm.Items.Add("20");
                txtContrbutionTerm.Items.Add(p.ToString());
            }


        }
        catch
        {

        }

        if (l_frequency.SelectedValue == "0")
        {
            cb_wp.Enabled = false;
            cb_wp.Checked = false;
            cb_ptd.Enabled = true;
            CheckBox1.Checked = false;
            CheckBox1.Enabled = false;
            try
            {

                txtContrbutionTerm.Items.Clear();


                txtContrbutionTerm.Items.Add("1");




            }
            catch
            {

            }


        }




        //if ((Convert.ToInt16(Session["Resident_Id"]) == 0) || (Convert.ToInt16(Session["Resident_Id"]) == 4))
        //{
        //    cb_ci.Enabled = true;
        //    cb_fib.Enabled = true;
        //    cb_wp.Enabled = true;
        //    cb_adb.Enabled = true;
        //    cb_ad.Enabled = true;
        //    CheckBox1.Enabled = true;
        //    CheckBox1.Checked = false;
        //}
        //else
        //{

        //    CheckBox1.Checked = false;
        //    CheckBox1.Enabled = false;
        //    cb_ci.Checked = false;
        //    ci_sa.Text = "";

        //    cb_ci.Enabled = false;
        //    cb_adb.Checked = false;
        //    adp_sa.Text = "";

        //    cb_adb.Enabled = false;
        //    cb_ad.Checked = false;
        //    ad_sa.Text = "";

        //    cb_ad.Enabled = false;
        //    cb_fib.Checked = false;
        //    fib_sa.Text = "";

        //    cb_fib.Enabled = false;
        //    cb_wp.Enabled = false;

        //    cb_wp.Checked = false;

        //    CheckBox1.Checked = false;
        //    CheckBox1.Enabled = false;

        //    Panel22.Visible = false;



        //    txt_cic_term.Text = "";
        //    txt_ad_term.Text = "";

        //    txt_cic_max_amt.Text = "";
        //    txt_cic_min_amt.Text = "";

        //    txt_fib_min_amt.Text = "";
        //    txt_fib_min_amt.Text = "";

        //}

        //if (DropCountry.Text == "UAE")
        //{

        //    CheckBox1.Enabled = true;
        //}
        //else
        //{

        //    CheckBox1.Checked = false;
        //    CheckBox1.Enabled = false;
        //}



        if ((Session["disb_uid"].ToString().ToUpper() == "ADIB"))
        {
            CheckBox1.Visible = false;
        }

        if (CheckBox1.Checked == true)
        {
            Panel22.Visible = true;

        }
        else
        {
            Panel22.Visible = false;
        }


        if (CheckBox1.Checked == true && cb_wp.Checked == true)
        {
            cmbwoc.Visible = true;
        }
        else
        {
            cmbwoc.Visible = false;
        }


    }

    protected void btnillust_Click(object sender, EventArgs e)
    {
        string intDiceRoll;
        Report rep;
        DBfuction db_func = new DBfuction();
        DBaccess db_access = new DBaccess();
        DataSet ds_Baity = new DataSet();
        string strLoad = "";


        try
        {
            if (CheckBox1.Checked == false)
            {
                ag_cust2.Text = "0";
            }
        }
        catch
        {

        }

        v_sa = Convert.ToDouble(sa.Text.Replace(",", string.Empty));

        if (cb_wp.Checked == true)
        {
            woc_e = 1;
        }

        else
        {
            woc_e = 0;
        }

        if (cb_ci.Checked == true)
        {
            ci = 1;
            v_ci_sa = Convert.ToDouble(ci_sa.Text.Replace(",", string.Empty));

        }

        else
        {

            ci = 0;
            v_ci_sa = 0;
        }
        if (cb_ptd.Checked == true)
        {
            ptd = 1;
            v_ptd_sa = Convert.ToDouble(ptd_sa.Text.Replace(",", string.Empty));
        }
        else
        {
            ptd = 0;
            v_ptd_sa = 0;

        }


        if (cb_adb.Checked == true)
        {
            adb = 1;
            v_adb_sa = Convert.ToDouble(adp_sa.Text.Replace(",", string.Empty));
        }
        else
        {
            adb = 0;
            v_adb_sa = 0;

        }

        if (cb_ad.Checked == true)
        {
            atptd = 1;
            v_ad_sa = Convert.ToDouble(ad_sa.Text.Replace(",", string.Empty));
        }
        else
        {
            atptd = 0;
            v_ad_sa = 0;
        }


        if (cb_fib.Checked == true)
        {
            fib = 1;
            fib_term = Convert.ToInt32(fib_trm.Text);
            v_fib_cont = Convert.ToDouble(fib_sa.Text.Replace(",", string.Empty));
        }
        else
        {
            fib = 0;
            fib_term = 0;

        }
        int Resident_exclu = 0;
        int Resident_exclu_life2 = 0;
        string strPath = HttpContext.Current.Request.PhysicalApplicationPath;
        string strPath2 = HttpContext.Current.Request.PhysicalApplicationPath;

        StringBuilder sb = new StringBuilder();
        sb.Append(db_func.GetRandomNumber(30, 90));
        sb.Append(db_func.GetRandomNumber(12, 56));
        sb.Append(db_func.GetRandomNumber(9, 19));
        sb.Append(db_func.GetRandomNumber(7, 45));

        string gender = "";
        string smoker = "";
        string gender_2 = "";
        string smoker_2 = "";
        string illustID;


        illustID = Session["disb_uid"].ToString().ToLower() + "- " + "Web " + "- " + db_func.Illust_Version + "." + sb.ToString();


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
            smoker = "No";
        }
        else if (rbl_Smoker.Items[1].Selected == true)
        {
            smoker = "Yes";
        }

        if (rbl_gender2.Items[0].Selected == true)
        {
            gender_2 = "Male";
        }
        else if (rbl_gender2.Items[1].Selected == true)
        {
            gender_2 = "Female";
        }

        if (rbl_Smoker2.Items[0].Selected == true)
        {
            smoker_2 = "No";
        }
        else if (rbl_Smoker2.Items[1].Selected == true)
        {
            smoker_2 = "Yes";
        }

        string str = "select Resident_Exclu from Nationality ";
        string Condition = "nationality_nm ='" + DropNationality.Text + "'";
        Resident_exclu = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);



        if (Resident_exclu == 0)
        {
            str = "select Resident_Exclu from Nationality ";
            Condition = "nationality_nm ='" + DropBirth.Text + "'";
            Resident_exclu = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);



        }
        else
        {
            int Resident_exclu2 = 0;
            str = "select Resident_Exclu from Nationality ";
            Condition = "nationality_nm ='" + DropBirth.Text + "'";
            Resident_exclu2 = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);



        }



        if (CheckBox1.Checked == true)
        {
            str = "select Resident_Exclu from Nationality ";
            Condition = "nationality_nm ='" + dropNationality2.Text + "'";
            Resident_exclu_life2 = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);

            if (Resident_exclu_life2 == 0)
            {
                str = "select Resident_Exclu from Nationality ";
                Condition = "nationality_nm ='" + DropBirth2.Text + "'";
                Resident_exclu_life2 = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);

            }

        }

        DataTable dt = new DataTable();
        dt.Clear();
        dt.Columns.Add("Name");
        dt.Columns.Add("Gender");
        dt.Columns.Add("DateofBirth");
        dt.Columns.Add("Age");
        dt.Columns.Add("Smoker");
        dt.Columns.Add("CountryofResidence");
        dt.Columns.Add("Nationality");

        DataRow dr = dt.NewRow();
        dr["Name"] = txt_name.Text;
        dr["Gender"] = gender;

        DateTime sdate = new DateTime();
        DateTime sdate2 = new DateTime();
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

        try
        {
            day = Int32.Parse(DropDay2.SelectedValue);
            year = Int32.Parse(DropYear2.SelectedValue);
            month = DateTime.ParseExact(DropMonth2.SelectedValue, "MMM", CultureInfo.InvariantCulture).Month;
            string Bdate2 = month + "/" + day + "/" + year;
            sdate2 = Convert.ToDateTime(Bdate2, CultureInfo.InvariantCulture);
        }
        catch
        {

        }

        dr["DateofBirth"] = DropDay.SelectedValue + "-" + DropMonth.SelectedValue + "-" + DropYear.SelectedValue;
        dr["Age"] = ag_cust.Text;
        dr["Smoker"] = smoker;
        dr["CountryofResidence"] = DropCountry.Text;

        if (DropNationality.Text == DropBirth.Text)
        {
            dr["Nationality"] = DropNationality.Text;
        }
        else
        {
            dr["Nationality"] = DropNationality.Text + " / " + DropBirth.Text;
        }

        dt.Rows.Add(dr);


        DataTable dt1 = new DataTable();
        if (CheckBox1.Checked == true)
        {
            // DataTable dt1 = new DataTable();
            dt1.Clear();
            dt1.Columns.Add("Name");
            dt1.Columns.Add("Gender");
            dt1.Columns.Add("DateofBirth");
            dt1.Columns.Add("Age");
            dt1.Columns.Add("Smoker");
            dt1.Columns.Add("CountryofResidence");
            dt1.Columns.Add("Nationality");

            DataRow dr1 = dt1.NewRow();

            dr1["Name"] = txt_name2.Text;
            dr1["Gender"] = gender_2;
            dr1["DateofBirth"] = DropDay2.SelectedValue + "-" + DropMonth2.SelectedValue + "-" + DropYear2.SelectedValue;

            dr1["Age"] = ag_cust2.Text;
            dr1["Smoker"] = smoker_2;
            dr1["CountryofResidence"] = dropcountry2.Text;

            if (dropNationality2.Text == DropBirth2.Text)
            {
                dr1["Nationality"] = dropNationality2.Text;
            }
            else
            {
                dr1["Nationality"] = dropNationality2.Text + " / " + DropBirth2.Text;
            }
            dt1.Rows.Add(dr1);
        }


        DataTable dt2 = new DataTable();
        dt2.Clear();
        dt2.Columns.Add("Currency");
        dt2.Columns.Add("Frequency");
        dt2.Columns.Add("ModalContribution");
        dt2.Columns.Add("AnnualContribution");
        dt2.Columns.Add("TotalContribution");
        dt2.Columns.Add("ContributionTerm");
        dt2.Columns.Add("PlanTerm");




        DataRow dr2 = dt2.NewRow();
        dr2["Currency"] = l_currency.Text;
        dr2["ModalContribution"] = Convert.ToDouble(txtcontribution.Text).ToString("#,##0");

        if (Convert.ToInt32(l_frequency.SelectedValue) == 0)
        {
            dr2["AnnualContribution"] = Convert.ToDouble(txtcontribution.Text).ToString("#,##0");
            dr2["TotalContribution"] = Convert.ToDouble(txtcontribution.Text).ToString("#,##0");

        }
        else
        {
            dr2["AnnualContribution"] = Convert.ToDouble(Convert.ToInt32(txtcontribution.Text.Replace(",", string.Empty)) * Convert.ToInt16(l_frequency.SelectedValue)).ToString("#,##0");
            dr2["TotalContribution"] = Convert.ToDouble(Convert.ToInt32(txtcontribution.Text.Replace(",", string.Empty)) * Convert.ToInt16(l_frequency.SelectedValue) * Convert.ToInt16(txtContrbutionTerm.Text)).ToString("#,##0");

        }


        dr2["Frequency"] = l_frequency.SelectedItem;
        dr2["PlanTerm"] = prem_no.Text;
        dr2["ContributionTerm"] = txtContrbutionTerm.Text;
        dt2.Rows.Add(dr2);


        DataTable dt4 = new DataTable();
        dt4.Clear();
        dt4.Columns.Add("BenefitsRiders");
        dt4.Columns.Add("BenefitsRidersAR");
        dt4.Columns.Add("BasisofPayment");
        dt4.Columns.Add("BasisofPaymentAR");
        dt4.Columns.Add("CoveredAmount");
        dt4.Columns.Add("Term");

        DataRow dr4 = dt4.NewRow();

        dr4["BenefitsRiders"] = "Family Takaful Benefit including Terminal Illness Benefit";
        dr4["BenefitsRidersAR"] = "منفعة تكافل العائلة متضمنة المرض المميت";
        dr4["BasisofPayment"] = "Inclusive";
        dr4["BasisofPaymentAR"] = "ضمنى";
        dr4["CoveredAmount"] = Convert.ToDouble(Convert.ToDouble(sa.Text.Replace(",", string.Empty))).ToString("#,##0");
        dr4["Term"] = prem_no.Text;
        dt4.Rows.Add(dr4);
        //Critical Illness Benefit - Rider Term
        if (cb_ci.Checked == true)
        {
            string Rider_Critical_Illness = ConfigurationManager.AppSettings["Rider_Critical_Illness"];
            int Critical_Illness = Convert.ToInt32(Rider_Critical_Illness);

            DataRow dr5 = dt4.NewRow();
            dr5["BenefitsRiders"] = "Critical Illness Benefit";
            dr5["BenefitsRidersAR"] = "منفعة المرض العضال";


            dr5["BasisofPayment"] = "Prepayment";
            dr5["BasisofPaymentAR"] = "دفع مسبق";
            dr5["CoveredAmount"] = ci_sa.Text;

            //New logic 12 May 2025 by Salman
            if ((Convert.ToInt32(ag_cust.Text) + Convert.ToInt32(prem_no.Text)) < Critical_Illness)
            {
                dr5["Term"] = (Convert.ToInt32(prem_no.Text)).ToString();
            }
            else
            {
                dr5["Term"] = (Critical_Illness - Convert.ToInt32(ag_cust.Text)).ToString();
            }
            //Old 12 May 2025
            //dr5["Term"] = prem_no.Text;
            dt4.Rows.Add(dr5);

        }
        String app_status = "Applicable to F.C.M";

        //Waiver Of Contribution - Rider Term
        if (cb_wp.Checked == true)
        {
            //Waiver Of Contribution - Rider Term
            string Rider_Waiver_of_Contribution = ConfigurationManager.AppSettings["Rider_Waiver_of_Contribution"];
            int Waiver_of_Contribution = Convert.ToInt32(Rider_Waiver_of_Contribution);

            if (CheckBox1.Checked == true)
            {
                if (cmbwoc.SelectedIndex == 0)
                {
                    app_status = "Applicable to F.C.M";
                }
                else if (cmbwoc.SelectedIndex == 1)
                {
                    app_status = "Applicable to S.C.M";
                }
                else if (cmbwoc.SelectedIndex == 2)
                {
                    app_status = "Applicable to both";
                }
            }
            else
            {
                app_status = "Applicable";
            }

           
            // old 12 may 2025
            //if (75 - Convert.ToInt16(ag_cust.Text) < Convert.ToInt16(txtContrbutionTerm.Text))
            if ((Convert.ToInt32(ag_cust.Text) + Convert.ToInt32(prem_no.Text)) < Waiver_of_Contribution)
            {
                DataRow dr6 = dt4.NewRow();
                // New Logic 9 May 2025 by Salman
                dr6["BenefitsRiders"] = "Waiver Of Contribution";
                dr6["BenefitsRidersAR"] = "الإعفاء من المساهم";
                dr6["BasisofPayment"] = "Additional";
                dr6["BasisofPaymentAR"] = "إضافية";
                dr6["CoveredAmount"] = app_status;
                // change by salman on 25 mar 2025
                //dr6["Term"] = txtContrbutionTerm.Text;
                
                // old 12 may 2025
                //dr6["Term"] = (75 - Convert.ToInt16(ag_cust.Text)).ToString();
                dr6["Term"] = txt_woc_term.Text = (Convert.ToInt32(prem_no.Text)).ToString();
                dt4.Rows.Add(dr6);

            }
            else
            {
                DataRow dr6 = dt4.NewRow();

                dr6["BenefitsRiders"] = "Waiver Of Contribution";
                dr6["BenefitsRidersAR"] = "الإعفاء من المساهم";
                dr6["BasisofPayment"] = "Additional";
                dr6["BasisofPaymentAR"] = "إضافية";
                dr6["CoveredAmount"] = app_status;
                // change by salman on 25 mar 2025
                //dr6["Term"] = txtContrbutionTerm.Text;

                // old 12 may 2025
                //dr6["Term"] = (75 - Convert.ToInt16(ag_cust.Text)).ToString();
                dr6["Term"] = txt_woc_term.Text = (Waiver_of_Contribution - Convert.ToInt32(ag_cust.Text)).ToString();
                dt4.Rows.Add(dr6);
            }
        }

        //Permanent Total Disability Benefit - Rider Term
        if (cb_ptd.Checked == true)
        {
            string Rider_Permanent_Total_Disability = ConfigurationManager.AppSettings["Rider_Permanent_Total_Disability"];
            int Permanent_Total_Disability = Convert.ToInt32(Rider_Permanent_Total_Disability);

            DataRow dr7 = dt4.NewRow();

            dr7["BenefitsRiders"] = "Permanent Total Disability Benefit";
            dr7["BenefitsRidersAR"] = "منفعة العجز الكلي الدائم";
            dr7["BasisofPayment"] = "Prepayment";
            dr7["BasisofPaymentAR"] = "دفع مسبق";
            dr7["CoveredAmount"] = ptd_sa.Text;
            // change by salman on 25 mar 2025
            //dr7["Term"] = prem_no.Text;

            //old 12 May 2025
            dr7["Term"] = (75 - Convert.ToInt16(ag_cust.Text)).ToString();
            // New Logic 12 May 2025 by Salman
            if ((Convert.ToInt32(ag_cust.Text) + Convert.ToInt32(prem_no.Text)) < Permanent_Total_Disability)
            {
                dr7["Term"] = (Convert.ToInt32(prem_no.Text)).ToString();
            }
            else
            {
                dr7["Term"] = (Permanent_Total_Disability - Convert.ToInt32(ag_cust.Text)).ToString();
            }
            dt4.Rows.Add(dr7);

        }

        //Accidental Death Benefit - Rider Term
        if (cb_adb.Checked == true)
        {
            string Rider_Accidental_Death_Benefit = ConfigurationManager.AppSettings["Rider_Accidental_Death_Benefit"];
            int Accidental_Death_Benefit = Convert.ToInt32(Rider_Accidental_Death_Benefit);

            DataRow dr8 = dt4.NewRow();

            dr8["BenefitsRiders"] = "Accidental Death Benefit";
            dr8["BenefitsRidersAR"] = "منفعة الوفاة العرضي";
            dr8["BasisofPayment"] = "Additional";
            dr8["BasisofPaymentAR"] = "إضافية";
            dr8["CoveredAmount"] = adp_sa.Text;
            // change by salman on 25 mar 2025
            //dr8["Term"] = prem_no.Text;

            //Old 12 May 2025
            dr8["Term"] = (75 - Convert.ToInt16(ag_cust.Text)).ToString();
            // New Logic 12 May 2025 by Salman
            if ((Convert.ToInt32(ag_cust.Text) + Convert.ToInt32(prem_no.Text)) < Accidental_Death_Benefit)
            {
                dr8["Term"] = (Convert.ToInt32(prem_no.Text)).ToString();
            }
            else
            {
                dr8["Term"] = (Accidental_Death_Benefit - Convert.ToInt32(ag_cust.Text)).ToString();
            }
            dt4.Rows.Add(dr8);
        }

        //Family Income Benefit(Monthly)  - Rider Term
        if (cb_fib.Checked == true)
        {
            string Rider_Family_Income_Benefit = ConfigurationManager.AppSettings["Rider_Family_Income_Benefit"];
            int Family_Income_Benefit = Convert.ToInt32(Rider_Family_Income_Benefit);

            DataRow dr9 = dt4.NewRow();

            dr9["BenefitsRiders"] = "Family Income Benefit(Monthly)";
            dr9["BenefitsRidersAR"] = "منفعة دخل العاائلة (شهرى" + ")";
            dr9["BasisofPayment"] = "Additional";
            dr9["BasisofPaymentAR"] = "إضافية";
            dr9["CoveredAmount"] = fib_sa.Text;

            // New Logic 12 May 2025 by Salman
            if ((Convert.ToInt32(ag_cust.Text) + Convert.ToInt32(prem_no.Text)) < Family_Income_Benefit)
            {
                dr9["Term"] = (Convert.ToInt32(prem_no.Text)).ToString();
            }
            else
            {
                dr9["Term"] = (Family_Income_Benefit - Convert.ToInt32(ag_cust.Text)).ToString();
            }
            //Old 12 May 2025
            //dr9["Term"] = prem_no.Text;
            dt4.Rows.Add(dr9);
        }

        //Accidental Total or Partial Permanent Disability - Rider Term 
        if (cb_ad.Checked == true)
        {
            string Rider_Accidental_Total_or_Partial_Permanent_Disability = ConfigurationManager.AppSettings["Rider_Accidental_Total_or_Partial_Permanent_Disability"];
            int Accidental_Total_or_Partial_Permanent_Disability = Convert.ToInt32(Rider_Accidental_Total_or_Partial_Permanent_Disability);

            DataRow dr10 = dt4.NewRow();

            dr10["BenefitsRiders"] = "Accidental Total or Partial Permanent Disability";
            dr10["BenefitsRidersAR"] = "منفعة العجز الدائم الكلي أو الجزئي العرضي ";
            dr10["BasisofPayment"] = "Additional";
            dr10["BasisofPaymentAR"] = "إضافية";
            dr10["CoveredAmount"] = ad_sa.Text;
            // change by salman on 25 mar 2025
            //dr10["Term"] = prem_no.Text;

            //Old 12 May 2025
            //dr10["Term"] = (75 - Convert.ToInt16(ag_cust.Text)).ToString();
            // New Logic 12 May 2025 by Salman
            if ((Convert.ToInt32(ag_cust.Text) + Convert.ToInt32(prem_no.Text)) < Accidental_Total_or_Partial_Permanent_Disability)
            {
                dr10["Term"] = (Convert.ToInt32(prem_no.Text)).ToString();
            }
            else
            {
                dr10["Term"] = (Accidental_Total_or_Partial_Permanent_Disability - Convert.ToInt32(ag_cust.Text)).ToString();
            }
            dt4.Rows.Add(dr10);
        }

        DataTable dt6 = new DataTable();
        if (Convert.ToString(ddl_plan_type.SelectedItem) == "BAITY PLUS")
        {
            //dt6.Clear();
            //dt6.Columns.Add("Duration");
            //dt6.Columns.Add("SumAssured");
            //dt6.Columns.Add("CI");
            //dt6.Columns.Add("ptd");
            //dt6.Columns.Add("rate");


            //string str1 = "";
            //if (grth.Text == "9")
            //{
            //    str1 = "Select Duration,Sum_Risk_9 from Amortization_rate where  Term=" + Convert.ToInt16(prem_no.Text) + "  order by  Duration asc";
            //    ds_Baity = db_access.FillDataSet(str1);
            //}
            //else if (grth.Text == "11")
            //{
            //    str1 = "Select Duration,Sum_Risk_11 from Amortization_rate where  Term=" + Convert.ToInt16(prem_no.Text) + "  order by  Duration asc";
            //    ds_Baity = db_access.FillDataSet(str1);
            //}

            //if (ds_Baity.Tables[0].Rows.Count > 0)
            //{
            //    try
            //    {
            //        for (int i = 0; i < ds_Baity.Tables[0].Rows.Count; i++)
            //        {
            //            if (cb_ci.Checked == true)
            //            {
            //                DataRow dr1 = dt6.NewRow();
            //                dr1["Duration"] = ds_Baity.Tables[0].Rows[i][0];
            //                dr1["SumAssured"] = Convert.ToDouble((Convert.ToDouble(sa.Text) / 100000) * Convert.ToDouble(ds_Baity.Tables[0].Rows[i][1])).ToString("#,##0");
            //                dr1["CI"] = Convert.ToDouble((Convert.ToDouble(ci_sa.Text) / 100000) * Convert.ToDouble(ds_Baity.Tables[0].Rows[i][1])).ToString("#,##0");
            //                dr1["ptd"] = "Critical Illness";
            //                dr1["rate"] = Convert.ToInt16(grth.Text);
            //                dt6.Rows.Add(dr1);
            //            }
            //            else if (cb_ptd.Checked == true)
            //            {
            //                DataRow dr1 = dt6.NewRow();
            //                dr1["Duration"] = ds_Baity.Tables[0].Rows[i][0];
            //                dr1["SumAssured"] = Convert.ToDouble((Convert.ToDouble(sa.Text) / 100000) * Convert.ToDouble(ds_Baity.Tables[0].Rows[i][1])).ToString("#,##0");
            //                dr1["CI"] = Convert.ToDouble((Convert.ToDouble(ptd_sa.Text) / 100000) * Convert.ToDouble(ds_Baity.Tables[0].Rows[i][1])).ToString("#,##0");
            //                dr1["ptd"] = "Permanent Total Disability";
            //                dr1["rate"] = Convert.ToInt16(grth.Text);
            //                dt6.Rows.Add(dr1);
            //            }
            //            else
            //            {
            //                DataRow dr1 = dt6.NewRow();
            //                dr1["Duration"] = ds_Baity.Tables[0].Rows[i][0];
            //                dr1["SumAssured"] = Convert.ToDouble((Convert.ToDouble(sa.Text) / 100000) * Convert.ToDouble(ds_Baity.Tables[0].Rows[i][1])).ToString("#,##0");
            //                dr1["CI"] = "";
            //                dr1["ptd"] = "";
            //                dr1["rate"] = Convert.ToInt16(grth.Text);
            //                dt6.Rows.Add(dr1);
            //            }
            //        }
            //    }
            //    catch (Exception ex)
            //    {

            //    }
            //}
        }
        DataTable dt3 = new DataTable();
        dt3.Clear();
        dt3.Columns.Add("MedicalReqs");

        DataTable dt5 = new DataTable();
        dt5.Clear();
        dt5.Columns.Add("MedicalReqs");

        string plan_code1 = "";

        string plan_codeMed = "";

        if (Convert.ToString(ddl_plan_type.SelectedItem) == "HEMAYA PLUS")
        {

            if (CheckBox1.Checked == true)
            {
                if (Convert.ToInt32(txtContrbutionTerm.Text) == Convert.ToInt32(prem_no.Text))
                {
                    plan_code1 = "HEM3-JR";

                    plan_codeMed = "HEM3";

                }
                else
                {
                    plan_code1 = "HEM4-JR";
                    plan_codeMed = "HEM4";
                }
            }
            else
            {
                if (Convert.ToInt32(l_frequency.SelectedValue) == 0)
                {
                    plan_code1 = "HEM3-S";
                    plan_codeMed = "HEM3";
                }
                else
                {


                    if (Convert.ToInt32(txtContrbutionTerm.Text) == Convert.ToInt32(prem_no.Text))
                    {
                        plan_code1 = "HEM3";
                        plan_codeMed = "HEM3";

                    }
                    else
                    {
                        plan_code1 = "HEM4";
                        plan_codeMed = "HEM4";
                    }

                }
            }

        }


        try
        {
            string strClientIP = "";
            string sp_sqry = "";
            strClientIP = Request.UserHostName;
            OleDbConnection sp_conn = new OleDbConnection(bconn);
            sp_conn.Open();
            OleDbCommand cmd = new OleDbCommand();
            sp_sqry = "";
            sp_sqry = "insert into tbl_usr_log(User_Id,Distributor,Plan_Type,Plan_Name,Sub_dt,Ipadd,MobileNo) values('" + Session["UEmail"] + "','" + Session["disb_uid"] + "','Term Plan','" + ddl_plan_type.SelectedItem + "','" + DateTime.Today.ToString("MM/dd/yyyy") + "','" + strClientIP + "','" + txtmobile.Text.ToString().Replace("'", "") + "')";
            cmd = new OleDbCommand(sp_sqry, sp_conn);
            cmd.ExecuteNonQuery();
            cmd.Cancel();
            sp_conn.Close();

        }
        catch
        {

        }
        string smoker1 = "";
        string smoker2 = "";
        if (rbl_Smoker.Items[1].Selected == true)
        {
            smoker1 = "Y";
        }
        else if (rbl_Smoker.Items[0].Selected == true)
        {
            smoker1 = "N";
        }

        if (rbl_Smoker2.Items[1].Selected == true)
        {
            smoker2 = "Y";
        }
        else if (rbl_Smoker2.Items[0].Selected == true)
        {
            smoker2 = "N";
        }

        Termcalc med = new Termcalc();
        double msum_value = 0;


        v_sa = Convert.ToDouble(sa.Text.Replace(",", string.Empty));

        if (l_currency.Text == "USD")
        {
            msum_value = (v_sa + (v_fib_cont * 12 * fib_term * 0.5)) * 3.671;

        }
        else
        {
            msum_value = (v_sa + (v_fib_cont * 12 * fib_term * 0.5));
        }




        dstMed = med.Medical(Convert.ToInt16(ag_cust.Text), msum_value, plan_codeMed, smoker1);
        if (Convert.ToString(DropCountry.Text.ToUpper()) != "UAE")
        {

            strLoad = " NR Illustration.";
        }

        if (Convert.ToString(DropCountry.Text.ToUpper()) == "INDIA" || Convert.ToString(DropCountry.Text.ToUpper()) == "PAKISTAN")
        {
            DataRow dr3 = dt3.NewRow();
            dr3["MedicalReqs"] = "* Medical underwriting requirements would be provided by SALAMA";
            dt3.Rows.Add(dr3);
        }
        else
        {

            if (dstMed.Tables[0].Rows.Count > 0)
            {
                for (int j = 0; j <= dstMed.Tables[0].Rows.Count - 1; j++)
                {
                    DataRow dr3 = dt3.NewRow();
                    dr3["MedicalReqs"] = j + 1 + ")  " + dstMed.Tables[0].Rows[j][0];
                    dt3.Rows.Add(dr3);
                }
                DataRow dr5 = dt3.NewRow();
                dr5["MedicalReqs"] = "* SALAMA reserves the right to call for any additional medical if deemed necessary";
                dt3.Rows.Add(dr5);
            }
            else
            {
                DataRow dr3 = dt3.NewRow();
                dr3["MedicalReqs"] = "1) No Medical Examination Required";
                dt3.Rows.Add(dr3);

                DataRow dr5 = dt3.NewRow();
                dr5["MedicalReqs"] = "* SALAMA reserves the right to call for any additional medical if deemed necessary";
                dt3.Rows.Add(dr5);
            }
        }

        if (CheckBox1.Checked == true)
        {
            dstMed = med.Medical(Convert.ToInt16(ag_cust2.Text), msum_value, plan_codeMed, smoker2);



            if (dstMed.Tables[0].Rows.Count > 0)
            {
                for (int j = 0; j <= dstMed.Tables[0].Rows.Count - 1; j++)
                {
                    DataRow dr11 = dt5.NewRow();
                    dr11["MedicalReqs"] = j + 1 + ")  " + dstMed.Tables[0].Rows[j][0];
                    dt5.Rows.Add(dr11);
                }

                DataRow dr6 = dt5.NewRow();
                dr6["MedicalReqs"] = "* SALAMA reserves the right to call for any additional medical if deemed necessary";
                dt5.Rows.Add(dr6);
            }
            else
            {
                DataRow dr11 = dt5.NewRow();
                dr11["MedicalReqs"] = "1) No Medical Examination required";
                dt5.Rows.Add(dr11);

                DataRow dr6 = dt5.NewRow();
                dr6["MedicalReqs"] = "* SALAMA reserves the right to call for any additional medical if deemed necessary";
                dt5.Rows.Add(dr6);
            }
        }

        DateTime valid_date, curr_date, curr_date1;
        DateTime str_validdate = DateTime.Today;
        valid_date = DateTime.Now.AddMonths(1);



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

        try
        {
            day = Int32.Parse(DropDay2.SelectedValue);
            year = Int32.Parse(DropYear2.SelectedValue);
            month = DateTime.ParseExact(DropMonth2.SelectedValue, "MMM", CultureInfo.InvariantCulture).Month;
            string Bdate2 = month + "/" + day + "/" + year;
            sdate2 = Convert.ToDateTime(Bdate2, CultureInfo.InvariantCulture);
        }
        catch
        {

        }

        curr_date = (Convert.ToDateTime(sdate).AddYears(Convert.ToInt32(ag_cust.Text)));


        try
        {
            valid_date = DateTime.Now.AddMonths(1);

            //   curr_date = (Convert.ToDateTime(sdate).AddYears(v_age));
            //  curr_date = (Convert.ToDateTime(dst_dt.Tables[0].Rows[0]["bdate"]).AddYears(v_age));

            if (curr_date > valid_date)
            {
                str_validdate = valid_date;
            }
            else if (curr_date.AddDays(-4) >= DateTime.Today)
            {
                str_validdate = valid_date;
            }
            else if (curr_date.AddDays(-3) >= DateTime.Today)
            {
                str_validdate = valid_date;
            }
            else if (curr_date.AddDays(-2) >= DateTime.Today)
            {
                str_validdate = valid_date;
            }
            else if (curr_date.AddDays(-1) >= DateTime.Today)
            {
                str_validdate = valid_date;
            }
            else if (curr_date.AddDays(0) >= DateTime.Today)
            {
                str_validdate = valid_date;
            }

            else if ((curr_date <= DateTime.Today) && (curr_date.Year == DateTime.Today.Year))
            {
                str_validdate = valid_date;
            }


            else if (curr_date.AddYears(1) > DateTime.Today)
            {
                str_validdate = curr_date.AddYears(1).AddDays(-1);
            }




        }
        catch
        { }

        string plan_code2 = "";

        if (Convert.ToString(ddl_plan_type.SelectedItem) == "HEMAYA PLUS")
        {
            if (CheckBox1.Checked == true)
            {


                if (CheckBox1.Checked == true)
                {
                    if (Convert.ToInt32(txtContrbutionTerm.Text) == Convert.ToInt32(prem_no.Text))
                    {
                        plan_code2 = "HEM3-JR";

                    }
                    else
                    {
                        plan_code2 = "HEM4-JR";
                    }
                }
                else
                {
                    if (Convert.ToInt32(l_frequency.SelectedValue) == 0)
                    {
                        plan_code2 = "HEM3-S";
                    }
                    else
                    {


                        if (Convert.ToInt32(txtContrbutionTerm.Text) == Convert.ToInt32(prem_no.Text))
                        {
                            plan_code2 = "HEM3";

                        }
                        else
                        {
                            plan_code2 = "HEM4";
                        }

                    }
                }

                reportViewer1.Reset();

                strPath = Server.MapPath("~/TermPlans/Reports/HemayaPlusJointIA.rdlc");


                reportViewer1.LocalReport.ReportPath = strPath;
                reportViewer1.ProcessingMode = ProcessingMode.Local;
                reportViewer1.LocalReport.EnableHyperlinks = true;



                ReportDataSource datasource = new ReportDataSource("CoveredMemberDetails", dt);
                ReportDataSource datasource1 = new ReportDataSource("dstHemPlJnSecondMemDetails", dt1);
                ReportDataSource datasource2 = new ReportDataSource("IdSecureContribution", dt2);
                ReportDataSource datasource3 = new ReportDataSource("MedicalRequirements", dt3);
                ReportDataSource datasource4 = new ReportDataSource("Benefits", dt4);
                ReportDataSource datasource5 = new ReportDataSource("dstHemPlJnSecondMedical", dt5);

                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(datasource);
                reportViewer1.LocalReport.DataSources.Add(datasource1);
                reportViewer1.LocalReport.DataSources.Add(datasource2);
                reportViewer1.LocalReport.DataSources.Add(datasource3);
                reportViewer1.LocalReport.DataSources.Add(datasource4);
                reportViewer1.LocalReport.DataSources.Add(datasource5);




            }
            else
            {
                reportViewer1.Reset();

                if (CheckBox1.Checked == true)
                {
                    if (Convert.ToInt32(txtContrbutionTerm.Text) == Convert.ToInt32(prem_no.Text))
                    {
                        plan_code2 = "HEM3-JR";

                    }
                    else
                    {
                        plan_code2 = "HEM4-JR";
                    }
                }
                else
                {
                    if (Convert.ToInt32(l_frequency.SelectedValue) == 0)
                    {
                        plan_code2 = "HEM3-S";
                    }
                    else
                    {


                        if (Convert.ToInt32(txtContrbutionTerm.Text) == Convert.ToInt32(prem_no.Text))
                        {
                            plan_code2 = "HEM3";

                        }
                        else
                        {
                            plan_code2 = "HEM4";
                        }

                    }
                }


                strPath = Server.MapPath("~/TermPlans/Reports/HemayaPlusIA.rdlc");


                reportViewer1.LocalReport.ReportPath = strPath;
                reportViewer1.ProcessingMode = ProcessingMode.Local;
                reportViewer1.LocalReport.EnableHyperlinks = true;

                // Commission Add to Hemaya Plus // Salman 21 August 2024
                ReportParameter[] parameters = new ReportParameter[2];

                string Hemaya_Commission = ConfigurationManager.AppSettings["HemayaPlus_Commission_Persentage"];
                int CommissionRate = Convert.ToInt32(Hemaya_Commission);
                int PlanTermValue = Convert.ToInt32(prem_no.Text);
                int calculateCommission = PlanTermValue * CommissionRate;
                if (Session["disb_uid"].ToString().ToUpper() == "ADIB")
                {
                    parameters[0] = new ReportParameter("");
                    parameters[1] = new ReportParameter("");
                }
                else
                {
                    if (calculateCommission >= 160)
                    {
                        parameters[0] = new ReportParameter("ComissionEng", "- The total maximum Commission payable to the distributor is 160% of First Year Annual Contribution out of which 50% is payable in year one and the remaining 110% is paid over the Contribution Payment Term.");
                        parameters[1] = new ReportParameter("ComissionAr", "الحد الأقصى لإجمالي العمولة المستحقة للموزع هو 160٪ من مساهمة السنة الأولى السنوية، منها 50٪ تُدفع في السنة الأولى و110٪ المتبقية تُدفع على مدى فترة دفع المساهمة.");
                    }
                    else if (calculateCommission >= 100 && calculateCommission < 160)
                    {
                        parameters[0] = new ReportParameter("ComissionEng", "- The total maximum Commission payable to the distributor is " + calculateCommission + "٪ of First Year Annual Contribution out of which 50% is payable in year one and the remaining " + (calculateCommission - 50) + "% is paid over the Contribution Payment Term.");
                        parameters[1] = new ReportParameter("ComissionAr", "الحد الأقصى لإجمالي العمولة المستحقة للموزع هو " + calculateCommission + "٪ من مساهمة السنة الأولى السنوية، منها ٪50 تُدفع في السنة الأولى و" + (calculateCommission - 50) + "٪ المتبقية تُدفع على مدى فترة دفع المساهمة.");
                    }
                    else
                    {
                        parameters[0] = new ReportParameter("ComissionEng", "- The total maximum Commission payable to the distributor is " + calculateCommission + "% of First Year Annual Contribution out of which " + calculateCommission / 2 + "% is payable in year one and the remaining " + calculateCommission / 2 + "% is paid over the Contribution Payment Term.");
                        parameters[1] = new ReportParameter("ComissionAr", "الحد الأقصى لإجمالي العمولة المستحقة للموزع هو " + calculateCommission + "٪ من مساهمة السنة الأولى السنوية، منها " + (calculateCommission / 2) + "٪ تُدفع في السنة الأولى و" + (calculateCommission / 2) + "٪ المتبقية تُدفع على مدى فترة دفع المساهمة.");
                    }
                }


                // Set the parameters
                reportViewer1.LocalReport.SetParameters(parameters);

                ReportDataSource datasource = new ReportDataSource("CoveredMemberDetails", dt);
                ReportDataSource datasource2 = new ReportDataSource("IdSecureContribution", dt2);

                ReportDataSource datasource3 = new ReportDataSource("MedicalRequirements", dt3);
                ReportDataSource datasource4 = new ReportDataSource("Benefits", dt4);

                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(datasource);
                reportViewer1.LocalReport.DataSources.Add(datasource2);
                reportViewer1.LocalReport.DataSources.Add(datasource3);
                reportViewer1.LocalReport.DataSources.Add(datasource4);


            }
        }
        else if (Convert.ToString(ddl_plan_type.SelectedItem) == "BAITY PLUS")
        {
            //if (CheckBox1.Checked == true)
            //{
            //    reportViewer1.Reset();

            //    if (l_frequency.SelectedValue == "0")
            //    {
            //        //plan_code2 = "BTY-JS";
            //        plan_code2 = "BTYN-JS";
            //    }
            //    else
            //    {
            //      //  plan_code2 = "BTY-J";
            //        plan_code2 = "BTYN-J";

            //    }

            //        strPath = Server.MapPath("~/TermPlans/Reports/RptBaityPlusJointLife.rdlc");



            //    reportViewer1.LocalReport.ReportPath = strPath;
            //    reportViewer1.ProcessingMode = ProcessingMode.Local;
            //    reportViewer1.LocalReport.EnableHyperlinks = true;


            //    ReportDataSource datasource = new ReportDataSource("dstBaityPlJnFirstCovMemDetails", dt);
            //    ReportDataSource datasource1 = new ReportDataSource("dstBaitJnSecondMemDetails", dt1);
            //    ReportDataSource datasource2 = new ReportDataSource("dstBaityPlJnCovAndContrDetails", dt2);
            //    ReportDataSource datasource3 = new ReportDataSource("dstBaityPlJnFirstMedical", dt3);
            //    ReportDataSource datasource4 = new ReportDataSource("dstBaityPlJnSecondMedical", dt5);
            //    ReportDataSource datasource5 = new ReportDataSource("dstBaityPlJnLifeBenefits", dt4);
            //    ReportDataSource datasource6 = new ReportDataSource("dstBaityJnGrowthRate", dt6);

            //    reportViewer1.LocalReport.DataSources.Clear();
            //    reportViewer1.LocalReport.DataSources.Add(datasource);
            //    reportViewer1.LocalReport.DataSources.Add(datasource1);
            //    reportViewer1.LocalReport.DataSources.Add(datasource2);
            //    reportViewer1.LocalReport.DataSources.Add(datasource3);
            //    reportViewer1.LocalReport.DataSources.Add(datasource4);
            //    reportViewer1.LocalReport.DataSources.Add(datasource5);
            //    reportViewer1.LocalReport.DataSources.Add(datasource6);

            //}
            //else
            //{
            //    reportViewer1.Reset();

            //        strPath = Server.MapPath("~/TermPlans/Reports/RptBaityPlus.rdlc");


            //    reportViewer1.LocalReport.ReportPath = strPath;
            //    reportViewer1.ProcessingMode = ProcessingMode.Local;
            //    reportViewer1.LocalReport.EnableHyperlinks = true;

            //    if (l_frequency.SelectedValue == "0")
            //    {
            //        //plan_code2 = "BTY-S";
            //        plan_code2 = "BTYN-S";
            //    }
            //    else
            //    {
            //        //plan_code2 = "BTY";
            //        plan_code2 = "BTYN";
            //    }

            //    ReportDataSource datasource = new ReportDataSource("dstBaityPlusCovMemDetails", dt);
            //    ReportDataSource datasource2 = new ReportDataSource("dstBaityPlusCovAndContrDetails", dt2);
            //    ReportDataSource datasource3 = new ReportDataSource("MedicalRequirements", dt3);
            //    ReportDataSource datasource4 = new ReportDataSource("dstBaityPlusBenefits", dt4);
            //    ReportDataSource datasource5 = new ReportDataSource("dstBaityGrthRate", dt6);

            //    reportViewer1.LocalReport.DataSources.Clear();
            //    reportViewer1.LocalReport.DataSources.Add(datasource);
            //    reportViewer1.LocalReport.DataSources.Add(datasource2);
            //    reportViewer1.LocalReport.DataSources.Add(datasource3);
            //    reportViewer1.LocalReport.DataSources.Add(datasource4);
            //    reportViewer1.LocalReport.DataSources.Add(datasource5);

            //}
        }


        //   string strLoad = "";


        if (Convert.ToString(ddl_plan_type.SelectedItem) == "HEMAYA PLUS")
        {

            string strciDiscount = "";
            string plancode = "";
            plancode = "(" + plan_code2 + ")";


            ReportParameter[] parameters = new ReportParameter[7];
            parameters[0] = new ReportParameter("rptPar", plan_code2);
            parameters[1] = new ReportParameter("Validity", str_validdate.ToString("dd-MMM-yyyy"));
            parameters[2] = new ReportParameter("illustID", illustID);
            parameters[3] = new ReportParameter("CiDiscount", strciDiscount);
            parameters[4] = new ReportParameter("Load", strLoad);
            parameters[5] = new ReportParameter("PlanCode", plancode);
            parameters[6] = new ReportParameter("DistributorId", Session["disb_uid"].ToString());
            reportViewer1.LocalReport.SetParameters(parameters);




        }
        else
        {



            //ReportParameter[] parameters = new ReportParameter[4];
            //parameters[0] = new ReportParameter("rptPar", plan_code2);
            //parameters[1] = new ReportParameter("Validity", str_validdate.ToString("dd-MMM-yyyy"));
            //parameters[2] = new ReportParameter("illustID", illustID);
            //parameters[3] = new ReportParameter("Load", strLoad);
            //              reportViewer1.LocalReport.SetParameters(parameters);

        }

        try
        {

            intDiceRoll = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();
        }
        catch
        {
        }

        string rpt_path = "";
        string rpt_FileName = "";
        try
        {
            System.IO.DirectoryInfo dir = new DirectoryInfo(Server.MapPath("~/TermPlans/Output"));

            if (dir.Exists)
            {

                rpt_path = Server.MapPath("~/TermPlans/Output");
            }

            else
            {

                rpt_path = Server.MapPath("~/TermPlans/Output");
                Directory.CreateDirectory(rpt_path);
            }
        }
        catch
        {
        }




        string rpt_path2 = Server.MapPath("~/TermPlans/doc/");

        rpt_path += @"\" + sb.ToString() + ".pdf";

        rpt_path2 += @"\" + sb.ToString() + ".pdf";



        Warning[] warnings;
        string[] streamids;
        string mimeType;
        string encoding;
        string filenameExtension;

        byte[] bytes = reportViewer1.LocalReport.Render(
            "PDF", null, out mimeType, out encoding, out filenameExtension,
            out streamids, out warnings);

        using (FileStream fs = new FileStream(rpt_path2, FileMode.Create))
        {
            fs.Write(bytes, 0, bytes.Length);
        }

        double sum_value;
        v_sa = Convert.ToDouble(sa.Text.Replace(",", string.Empty));

        if (cb_fib.Checked == true)
        {

            fib_term = Convert.ToInt32(prem_no.Text);
            v_fib_cont = Convert.ToDouble(fib_sa.Text.Replace(",", string.Empty));
            sum_value = (v_sa + ((double)v_fib_cont * 12 * fib_term * 0.5));
        }
        else
        {
            sum_value = v_sa;
        }


        string random = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();

        string path3 = Server.MapPath("~/TermPlans/Merge/" + @"\" + random + ".pdf");


        try
        {
            if ((Convert.ToInt16(ag_cust.Text) < 21) || ((Convert.ToInt16(ag_cust2.Text) < 21) && (CheckBox1.Checked == true)))
            {

                if (DropCountry.Text.ToUpper() != "UAE")
                {
                    if ((Convert.ToString(DropCountry.Text.ToUpper()) == "INDIA") || (Convert.ToString(DropCountry.Text.ToUpper()) == "PAKISTAN"))
                    {

                        if (Resident_exclu == 1)
                        {

                            string[] inputFiles = new String[9];

                            inputFiles[0] = rpt_path2;
                            if ((Session["disb_uid"].ToString().ToUpper() == "ADIB"))
                            {
                                inputFiles[1] = Server.MapPath(@"~\App_Data\KFD\KFD_HEMAYAPLUS_ADIB.pdf");
                            }
                            else
                            {
                                inputFiles[1] = Server.MapPath(@"~\App_Data\KFD\KFD_HEMAYAPLUS_BASIC.pdf");
                            }
                            inputFiles[2] = Convert.ToString(Session["travel_Res_path"]);
                            inputFiles[3] = Server.MapPath("~/TermPlans/Reports/FINANCE.pdf");
                            inputFiles[4] = Server.MapPath("~/TermPlans/Reports/TRAVEL.pdf");
                            inputFiles[5] = Server.MapPath("~/TermPlans/Reports/KYC.pdf");
                            inputFiles[6] = Server.MapPath("~/TermPlans/Reports/Amendment.pdf");
                            inputFiles[7] = Server.MapPath("~/TermPlans/Reports/General.pdf");
                            inputFiles[8] = Server.MapPath("~/TermPlans/Reports/Legal.pdf");
                            PdfMerge.MergeFiles(path3, inputFiles);
                        }
                        else
                        {
                            string[] inputFiles = new String[8];

                            inputFiles[0] = rpt_path2;
                            if ((Session["disb_uid"].ToString().ToUpper() == "ADIB"))
                            {
                                inputFiles[1] = Server.MapPath(@"~\App_Data\KFD\KFD_HEMAYAPLUS_ADIB.pdf");
                            }
                            else
                            {
                                inputFiles[1] = Server.MapPath(@"~\App_Data\KFD\KFD_HEMAYAPLUS_BASIC.pdf");
                            }
                            inputFiles[2] = Server.MapPath("~/TermPlans/Reports/FINANCE.pdf");
                            inputFiles[3] = Server.MapPath("~/TermPlans/Reports/TRAVEL.pdf");
                            inputFiles[4] = Server.MapPath("~/TermPlans/Reports/KYC.pdf");
                            inputFiles[5] = Server.MapPath("~/TermPlans/Reports/Amendment.pdf");
                            inputFiles[6] = Server.MapPath("~/TermPlans/Reports/General.pdf");
                            inputFiles[7] = Server.MapPath("~/TermPlans/Reports/Legal.pdf");
                            PdfMerge.MergeFiles(path3, inputFiles);
                        }



                    }

                    else
                    {


                        if (Resident_exclu == 1 || Resident_exclu_life2 == 1)
                        {
                            string[] inputFiles = new String[8];



                            inputFiles[0] = rpt_path2;
                            if ((Session["disb_uid"].ToString().ToUpper() == "ADIB"))
                            {
                                inputFiles[1] = Server.MapPath(@"~\App_Data\KFD\KFD_HEMAYAPLUS_ADIB.pdf");
                            }
                            else
                            {
                                inputFiles[1] = Server.MapPath(@"~\App_Data\KFD\KFD_HEMAYAPLUS_BASIC.pdf");
                            }
                            inputFiles[2] = Convert.ToString(Session["travel_Res_path"]);
                            inputFiles[3] = Server.MapPath("~/TermPlans/Reports/FINANCE.pdf");
                            inputFiles[4] = Server.MapPath("~/TermPlans/Reports/TRAVEL.pdf");
                            inputFiles[5] = Server.MapPath("~/TermPlans/Reports/KYC.pdf");
                            inputFiles[6] = Server.MapPath("~/TermPlans/Reports/General.pdf");
                            inputFiles[7] = Server.MapPath("~/TermPlans/Reports/Legal.pdf");
                            PdfMerge.MergeFiles(path3, inputFiles);

                        }
                        else
                        {
                            string[] inputFiles = new String[7];

                            inputFiles[0] = rpt_path2;
                            if ((Session["disb_uid"].ToString().ToUpper() == "ADIB"))
                            {
                                inputFiles[1] = Server.MapPath(@"~\App_Data\KFD\KFD_HEMAYAPLUS_ADIB.pdf");
                            }
                            else
                            {
                                inputFiles[1] = Server.MapPath(@"~\App_Data\KFD\KFD_HEMAYAPLUS_BASIC.pdf");
                            }
                            inputFiles[2] = Server.MapPath("~/TermPlans/Reports/FINANCE.pdf");
                            inputFiles[3] = Server.MapPath("~/TermPlans/Reports/TRAVEL.pdf");
                            inputFiles[4] = Server.MapPath("~/TermPlans/Reports/KYC.pdf");
                            inputFiles[5] = Server.MapPath("~/TermPlans/Reports/General.pdf");
                            inputFiles[6] = Server.MapPath("~/TermPlans/Reports/Legal.pdf");

                            PdfMerge.MergeFiles(path3, inputFiles);
                        }
                    }

                    string randomFname = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();

                    string filePath = Server.MapPath("~/TermPlans/Output/" + @"\" + randomFname + ".pdf");

                    System.IO.File.Copy(path3, filePath);


                    rpt_path = filePath;
                }





                else if (((l_currency.Text == "USD") && (sum_value > 2000000)) || ((l_currency.Text == "AED") && (sum_value > 7342000)))
                {


                    if (Resident_exclu == 1 || Resident_exclu_life2 == 1)
                    {
                        string[] inputFiles = new String[6];



                        inputFiles[0] = rpt_path2;
                        if ((Session["disb_uid"].ToString().ToUpper() == "ADIB"))
                        {
                            inputFiles[1] = Server.MapPath(@"~\App_Data\KFD\KFD_HEMAYAPLUS_ADIB.pdf");
                        }
                        else
                        {
                            inputFiles[1] = Server.MapPath(@"~\App_Data\KFD\KFD_HEMAYAPLUS_BASIC.pdf");
                        }
                        inputFiles[2] = Server.MapPath("~/TermPlans/Reports/FINANCE.pdf");
                        inputFiles[3] = Server.MapPath("~/TermPlans/Reports/TRAVEL.pdf");
                        inputFiles[4] = Convert.ToString(Session["travel_Res_path"]);
                        inputFiles[5] = Server.MapPath("~/TermPlans/Reports/Legal.pdf");
                        PdfMerge.MergeFiles(path3, inputFiles);

                    }
                    else
                    {
                        string[] inputFiles = new String[5];



                        inputFiles[0] = rpt_path2;
                        if ((Session["disb_uid"].ToString().ToUpper() == "ADIB"))
                        {
                            inputFiles[1] = Server.MapPath(@"~\App_Data\KFD\KFD_HEMAYAPLUS_ADIB.pdf");
                        }
                        else
                        {
                            inputFiles[1] = Server.MapPath(@"~\App_Data\KFD\KFD_HEMAYAPLUS_BASIC.pdf");
                        }
                        inputFiles[2] = Server.MapPath("~/TermPlans/Reports/FINANCE.pdf");
                        inputFiles[3] = Server.MapPath("~/TermPlans/Reports/TRAVEL.pdf");
                        inputFiles[4] = Server.MapPath("~/TermPlans/Reports/Legal.pdf");

                        PdfMerge.MergeFiles(path3, inputFiles);
                    }


                    string randomFname = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();

                    string filePath = Server.MapPath("~/TermPlans/Output/" + @"\" + randomFname + ".pdf");

                    System.IO.File.Copy(path3, filePath);


                    rpt_path = filePath;
                }

                else
                {

                    if (Resident_exclu == 1 || Resident_exclu_life2 == 1)
                    {
                        string[] inputFiles = new String[5];

                        inputFiles[0] = rpt_path2;
                        if ((Session["disb_uid"].ToString().ToUpper() == "ADIB"))
                        {
                            inputFiles[1] = Server.MapPath(@"~\App_Data\KFD\KFD_HEMAYAPLUS_ADIB.pdf");
                        }
                        else
                        {
                            inputFiles[1] = Server.MapPath(@"~\App_Data\KFD\KFD_HEMAYAPLUS_BASIC.pdf");
                        }
                        inputFiles[2] = Convert.ToString(Session["travel_Res_path"]); ;
                        inputFiles[3] = Server.MapPath("~/TermPlans/Reports/Legal.pdf");
                        inputFiles[4] = Server.MapPath("~/TermPlans/Reports/TRAVEL.pdf");

                        PdfMerge.MergeFiles(path3, inputFiles);
                        string randomName = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();
                        string filePath = Server.MapPath("~/TermPlans/Output/" + @"\" + randomName + ".pdf");       // path3 + @"\" + randomName + ".pdf";

                        System.IO.File.Copy(path3, filePath);


                        rpt_path = filePath;
                    }
                    else
                    {


                        string[] inputFiles = new String[4];

                        inputFiles[0] = rpt_path2;
                        if ((Session["disb_uid"].ToString().ToUpper() == "ADIB"))
                        {
                            inputFiles[1] = Server.MapPath(@"~\App_Data\KFD\KFD_HEMAYAPLUS_ADIB.pdf");
                        }
                        else
                        {
                            inputFiles[1] = Server.MapPath(@"~\App_Data\KFD\KFD_HEMAYAPLUS_BASIC.pdf");
                        }
                        inputFiles[2] = Server.MapPath("~/TermPlans/Reports/Legal.pdf");
                        inputFiles[3] = Server.MapPath("~/TermPlans/Reports/TRAVEL.pdf");

                        PdfMerge.MergeFiles(path3, inputFiles);
                        string randomName = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();
                        string filePath = Server.MapPath("~/TermPlans/Output/" + @"\" + randomName + ".pdf");       // path3 + @"\" + randomName + ".pdf";

                        System.IO.File.Copy(path3, filePath);


                        rpt_path = filePath;
                    }

                }
            }
            else
            {
                if (DropCountry.Text.ToUpper() != "UAE")
                {
                    if ((Convert.ToString(DropCountry.Text.ToUpper()) == "INDIA") || (Convert.ToString(DropCountry.Text.ToUpper()) == "PAKISTAN"))
                    {

                        if (Resident_exclu == 1)
                        {

                            string[] inputFiles = new String[8];

                            inputFiles[0] = rpt_path2;
                            if ((Session["disb_uid"].ToString().ToUpper() == "ADIB"))
                            {
                                inputFiles[1] = Server.MapPath(@"~\App_Data\KFD\KFD_HEMAYAPLUS_ADIB.pdf");
                            }
                            else
                            {
                                inputFiles[1] = Server.MapPath(@"~\App_Data\KFD\KFD_HEMAYAPLUS_BASIC.pdf");
                            }
                            inputFiles[2] = Convert.ToString(Session["travel_Res_path"]);
                            inputFiles[3] = Server.MapPath("~/TermPlans/Reports/FINANCE.pdf");
                            inputFiles[4] = Server.MapPath("~/TermPlans/Reports/TRAVEL.pdf");
                            inputFiles[5] = Server.MapPath("~/TermPlans/Reports/KYC.pdf");
                            inputFiles[6] = Server.MapPath("~/TermPlans/Reports/Amendment.pdf");
                            inputFiles[7] = Server.MapPath("~/TermPlans/Reports/General.pdf");
                            PdfMerge.MergeFiles(path3, inputFiles);
                        }
                        else
                        {
                            string[] inputFiles = new String[7];

                            inputFiles[0] = rpt_path2;
                            if ((Session["disb_uid"].ToString().ToUpper() == "ADIB"))
                            {
                                inputFiles[1] = Server.MapPath(@"~\App_Data\KFD\KFD_HEMAYAPLUS_ADIB.pdf");
                            }
                            else
                            {
                                inputFiles[1] = Server.MapPath(@"~\App_Data\KFD\KFD_HEMAYAPLUS_BASIC.pdf");
                            }
                            inputFiles[2] = Server.MapPath("~/TermPlans/Reports/FINANCE.pdf");
                            inputFiles[3] = Server.MapPath("~/TermPlans/Reports/TRAVEL.pdf");
                            inputFiles[4] = Server.MapPath("~/TermPlans/Reports/KYC.pdf");
                            inputFiles[5] = Server.MapPath("~/TermPlans/Reports/Amendment.pdf");
                            inputFiles[6] = Server.MapPath("~/TermPlans/Reports/General.pdf");
                            PdfMerge.MergeFiles(path3, inputFiles);
                        }



                    }

                    else
                    {


                        if (Resident_exclu == 1 || Resident_exclu_life2 == 1)
                        {
                            string[] inputFiles = new String[7];



                            inputFiles[0] = rpt_path2;
                            if ((Session["disb_uid"].ToString().ToUpper() == "ADIB"))
                            {
                                inputFiles[1] = Server.MapPath(@"~\App_Data\KFD\KFD_HEMAYAPLUS_ADIB.pdf");
                            }
                            else
                            {
                                inputFiles[1] = Server.MapPath(@"~\App_Data\KFD\KFD_HEMAYAPLUS_BASIC.pdf");
                            }
                            inputFiles[2] = Convert.ToString(Session["travel_Res_path"]);
                            inputFiles[3] = Server.MapPath("~/TermPlans/Reports/FINANCE.pdf");
                            inputFiles[4] = Server.MapPath("~/TermPlans/Reports/TRAVEL.pdf");
                            inputFiles[5] = Server.MapPath("~/TermPlans/Reports/KYC.pdf");
                            inputFiles[6] = Server.MapPath("~/TermPlans/Reports/General.pdf");

                            PdfMerge.MergeFiles(path3, inputFiles);

                        }
                        else
                        {
                            string[] inputFiles = new String[6];

                            inputFiles[0] = rpt_path2;
                            if ((Session["disb_uid"].ToString().ToUpper() == "ADIB"))
                            {
                                inputFiles[1] = Server.MapPath(@"~\App_Data\KFD\KFD_HEMAYAPLUS_ADIB.pdf");
                            }
                            else
                            {
                                inputFiles[1] = Server.MapPath(@"~\App_Data\KFD\KFD_HEMAYAPLUS_BASIC.pdf");
                            }
                            inputFiles[2] = Server.MapPath("~/TermPlans/Reports/FINANCE.pdf");
                            inputFiles[3] = Server.MapPath("~/TermPlans/Reports/TRAVEL.pdf");
                            inputFiles[4] = Server.MapPath("~/TermPlans/Reports/KYC.pdf");
                            inputFiles[5] = Server.MapPath("~/TermPlans/Reports/General.pdf");

                            PdfMerge.MergeFiles(path3, inputFiles);
                        }
                    }

                    string randomFname = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();

                    string filePath = Server.MapPath("~/TermPlans/Output/" + @"\" + randomFname + ".pdf");

                    System.IO.File.Copy(path3, filePath);


                    rpt_path = filePath;
                }





                else if (((l_currency.Text == "USD") && (sum_value > 2000000)) || ((l_currency.Text == "AED") && (sum_value > 7342000)))
                {


                    if (Resident_exclu == 1 || Resident_exclu_life2 == 1)
                    {
                        string[] inputFiles = new String[5];



                        inputFiles[0] = rpt_path2;
                        if ((Session["disb_uid"].ToString().ToUpper() == "ADIB"))
                        {
                            inputFiles[1] = Server.MapPath(@"~\App_Data\KFD\KFD_HEMAYAPLUS_ADIB.pdf");
                        }
                        else
                        {
                            inputFiles[1] = Server.MapPath(@"~\App_Data\KFD\KFD_HEMAYAPLUS_BASIC.pdf");
                        }
                        inputFiles[2] = Server.MapPath("~/TermPlans/Reports/FINANCE.pdf");
                        inputFiles[3] = Server.MapPath("~/TermPlans/Reports/TRAVEL.pdf");
                        inputFiles[4] = Convert.ToString(Session["travel_Res_path"]);

                        PdfMerge.MergeFiles(path3, inputFiles);

                    }
                    else
                    {
                        string[] inputFiles = new String[4];



                        inputFiles[0] = rpt_path2;
                        if ((Session["disb_uid"].ToString().ToUpper() == "ADIB"))
                        {
                            inputFiles[1] = Server.MapPath(@"~\App_Data\KFD\KFD_HEMAYAPLUS_ADIB.pdf");
                        }
                        else
                        {
                            inputFiles[1] = Server.MapPath(@"~\App_Data\KFD\KFD_HEMAYAPLUS_BASIC.pdf");
                        }
                        inputFiles[2] = Server.MapPath("~/TermPlans/Reports/FINANCE.pdf");
                        inputFiles[3] = Server.MapPath("~/TermPlans/Reports/TRAVEL.pdf");

                        PdfMerge.MergeFiles(path3, inputFiles);
                    }


                    string randomFname = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();

                    string filePath = Server.MapPath("~/TermPlans/Output/" + @"\" + randomFname + ".pdf");

                    System.IO.File.Copy(path3, filePath);


                    rpt_path = filePath;
                }

                else
                {

                    if (Resident_exclu == 1 || Resident_exclu_life2 == 1)
                    {
                        string[] inputFiles = new String[4];

                        inputFiles[0] = rpt_path2;
                        if ((Session["disb_uid"].ToString().ToUpper() == "ADIB"))
                        {
                            inputFiles[1] = Server.MapPath(@"~\App_Data\KFD\KFD_HEMAYAPLUS_ADIB.pdf");
                        }
                        else
                        {
                            inputFiles[1] = Server.MapPath(@"~\App_Data\KFD\KFD_HEMAYAPLUS_BASIC.pdf");
                        }
                        inputFiles[2] = Convert.ToString(Session["travel_Res_path"]);

                        inputFiles[3] = Server.MapPath("~/TermPlans/Reports/TRAVEL.pdf");



                        PdfMerge.MergeFiles(path3, inputFiles);
                        string randomName = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();
                        string filePath = Server.MapPath("~/TermPlans/Output/" + @"\" + randomName + ".pdf");       // path3 + @"\" + randomName + ".pdf";

                        System.IO.File.Copy(path3, filePath);


                        rpt_path = filePath;
                    }
                    else
                    {
                        string[] inputFiles = new String[3];

                        inputFiles[0] = rpt_path2;


                        if ((Session["disb_uid"].ToString().ToUpper() == "ADIB"))
                        {
                            inputFiles[1] = Server.MapPath(@"~\App_Data\KFD\KFD_HEMAYAPLUS_ADIB.pdf");
                        }
                        else
                        {
                            inputFiles[1] = Server.MapPath(@"~\App_Data\KFD\KFD_HEMAYAPLUS_BASIC.pdf");
                        }
                        inputFiles[2] = Server.MapPath("~/TermPlans/Reports/TRAVEL.pdf");

                        PdfMerge.MergeFiles(path3, inputFiles);

                        string randomName = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();
                        string filePath = Server.MapPath("~/TermPlans/Output/" + @"\" + randomName + ".pdf");       // path3 + @"\" + randomName + ".pdf";

                        System.IO.File.Copy(path3, filePath);


                        rpt_path = filePath;

                    }

                }
            }







            try
            {

                Response.ClearContent();
                Response.ContentType = "application/pdf";
                Response.AppendHeader("Content-Disposition", "attachment;Filename=" + txt_name.Text + "_" + DateTime.Now.Year + DateTime.Now.Month + DateTime.Now.Day + DateTime.Now.Hour + DateTime.Now.Minute + DateTime.Now.Second + ".pdf");
                Response.Clear();
                Response.TransmitFile(rpt_path);
                Response.End();
            }
            catch (Exception ex)
            {
                Label2.Text = ex.ToString();
                Label2.Visible = true;
            }

        }
        catch (Exception ex)
        {
            Label2.Text = ex.ToString();
            Label2.Visible = true;
        }





    }





    public static void CombineMultiplePDFs(string[] fileNames, string outFile)
    {
        // step 1: creation of a document-object
        Document document = new Document();


        // step 2: we create a writer that listens to the document
        PdfCopy writer = new PdfCopy(document, new FileStream(outFile, FileMode.Create));
        if (writer == null)
        {
            return;
        }

        // step 3: we open the document
        document.Open();

        foreach (string fileName in fileNames)
        {
            // we create a reader for a certain document
            PdfReader reader = new PdfReader(fileName);
            reader.ConsolidateNamedDestinations();

            // step 4: we add content
            for (int i = 1; i <= reader.NumberOfPages; i++)
            {
                PdfImportedPage page = writer.GetImportedPage(reader, i);
                writer.AddPage(page);
            }

            PRAcroForm form = reader.AcroForm;
            if (form != null)
            {
                writer.CopyAcroForm(reader);
            }

            reader.Close();
        }

        // step 5: we close the document and writer
        writer.Close();
        document.Close();
    }
    protected void rbl_Smoker_SelectedIndexChanged(object sender, EventArgs e)
    {
        common();
    }

    protected void DropBirth_SelectedIndexChanged(object sender, EventArgs e)
    {
        common();
    }

    protected void rbl_Smoker2_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void DropBirth2_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void txt_adb_woc_amt_TextChanged(object sender, EventArgs e)
    {

    }

    protected void fib_trm_SelectedIndexChanged(object sender, EventArgs e)
    {

    }



    private void SubTravel(object sender, SubreportProcessingEventArgs e)
    {
        DataTable dt6 = new DataTable();
        dt6.Clear();
        dt6.Columns.Add("Name");
        dt6.Columns.Add("Nationality");

        if (!string.IsNullOrWhiteSpace(txt_name.Text))
        {
            DataRow dr6 = dt6.NewRow();
            dr6["Name"] = txt_name.Text;


            if (resident_exclu == "")
            {
                dr6["Nationality"] = DropNationality.Text;
            }
            else
            {
                dr6["Nationality"] = resident_exclu;
            }
            dt6.Rows.Add(dr6);
        }

        DataTable dt7 = new DataTable();
        DataRow dr7 = dt7.NewRow();

        if (CheckBox1.Checked == true)
        {
            dt7.Clear();
            dt7.Columns.Add("Name");
            dt7.Columns.Add("Nationality");

            if (!string.IsNullOrWhiteSpace(txt_name2.Text))
            {
                DataRow dr8 = dt7.NewRow();
                dr8["Name"] = txt_name2.Text;

                if (resident_exclu == "")
                {
                    dr8["Nationality"] = dropNationality2.Text;
                }
                else
                {
                    dr8["Nationality"] = resident_exclu;
                }
                dt7.Rows.Add(dr8);
            }


            if (Convert.ToString(ddl_plan_type.SelectedItem) == "HEMAYA PLUS")
            {
                e.DataSources.Add(new ReportDataSource("dstHemPJnFirstMemDetails", dt6));
                e.DataSources.Add(new ReportDataSource("dstHemPlJnSecondMemDetails", dt7));
            }
            else if (Convert.ToString(ddl_plan_type.SelectedItem) == "BAITY PLUS")
            {
                e.DataSources.Add(new ReportDataSource("dstBaityPlJnFirstCovMemDetails", dt6));
                e.DataSources.Add(new ReportDataSource("dstBaitJnSecondMemDetails", dt7));
            }
        }
        else
        {
            if (Convert.ToString(ddl_plan_type.SelectedItem) == "HEMAYA PLUS")
            {
                e.DataSources.Add(new ReportDataSource("CoveredMemberDetails", dt6));
            }

            else if (Convert.ToString(ddl_plan_type.SelectedItem) == "BAITY PLUS")
            {
                e.DataSources.Add(new ReportDataSource("dstBaityPlusCovMemDetails", dt6));
            }
        }
    }

    //private void TravelExc()
    //    {

    //        try
    //        {
    //        DataTable dt6 = new DataTable();
    //        dt6.Clear();
    //        dt6.Columns.Add("Name");
    //        dt6.Columns.Add("Nationality");

    //        if (!string.IsNullOrWhiteSpace(txt_name.Text))
    //        {
    //            DataRow dr6 = dt6.NewRow();
    //            dr6["Name"] = txt_name.Text;

    //            if (Resident_exclu == 1)
    //            {

    //                if (resident_exclu_name == "")
    //                {
    //                    dr6["Nationality"] = DropNationality.Text;
    //                }
    //                else
    //                {
    //                    dr6["Nationality"] = resident_exclu_name;
    //                }
    //            }

    //            else
    //            {
    //                dr6["Nationality"] = "";
    //                dr6["Name"] = "";
    //            }
    //            dt6.Rows.Add(dr6);
    //        }

    //        DataTable dt7 = new DataTable();
    //        DataRow dr7 = dt7.NewRow();

    //        if (CheckBox1.Checked == true)
    //        {
    //            dt7.Clear();
    //            dt7.Columns.Add("Name");
    //            dt7.Columns.Add("Nationality");

    //            if (!string.IsNullOrWhiteSpace(txt_name.Text))
    //            {
    //                DataRow dr8 = dt7.NewRow();
    //                dr8["Name"] = txt_name2.Text;

    //                if (Resident_exclu_life2 == 1)
    //                {

    //                    if (resident_exclu_name2 == "")
    //                    {
    //                        dr8["Nationality"] = dropNationality2.Text;
    //                    }
    //                    else
    //                    {
    //                        dr8["Nationality"] = resident_exclu_name2;
    //                    }
    //                }

    //                else
    //                {
    //                    dr8["Nationality"] = "";
    //                    dr8["Name"] = "";
    //                }
    //                dt7.Rows.Add(dr8);
    //            }


    //            if (Convert.ToString(ddl_plan_type.SelectedItem) == "HEMAYA PLUS")
    //            {
    //                ReportDataSource datasource20 = new ReportDataSource("dstHemPJnFirstMemDetails", dt6);
    //                ReportDataSource datasource21 = new ReportDataSource("dstHemPlJnSecondMemDetails", dt7);
    //                ReportViewer2.LocalReport.DataSources.Clear();
    //                ReportViewer2.LocalReport.DataSources.Add(datasource20);
    //                ReportViewer2.LocalReport.DataSources.Add(datasource21);
    //            }
    //            else if (Convert.ToString(ddl_plan_type.SelectedItem) == "BAITY PLUS")
    //            {
    //                ReportDataSource datasource25 = new ReportDataSource("dstBaityPlJnFirstCovMemDetails", dt6);
    //                ReportDataSource datasource26 = new ReportDataSource("dstBaitJnSecondMemDetails", dt7);
    //                ReportViewer2.LocalReport.DataSources.Clear();
    //                ReportViewer2.LocalReport.DataSources.Add(datasource25);
    //                ReportViewer2.LocalReport.DataSources.Add(datasource26);
    //            }
    //        }
    //        else
    //        {
    //            if (Convert.ToString(ddl_plan_type.SelectedItem) == "HEMAYA PLUS")
    //            {
    //                ReportDataSource datasource23 = new ReportDataSource("CoveredMemberDetails", dt6);
    //                ReportViewer2.LocalReport.DataSources.Clear();
    //                ReportViewer2.LocalReport.DataSources.Add(datasource23);
    //            }

    //            else if (Convert.ToString(ddl_plan_type.SelectedItem) == "BAITY PLUS")
    //            {
    //              ReportDataSource  datasource22 = new ReportDataSource("dstBaityPlusCovMemDetails", dt6);
    //              ReportViewer2.LocalReport.DataSources.Clear();
    //              ReportViewer2.LocalReport.DataSources.Add(datasource22);   
    //            }
    //        }
    //             }
    //        catch( Exception ex)
    //            {
    //                throw ex;
    //            }

    //    }

    private void TravelExc(int Resident_exclu, int Resident_exclu_life2, string resident_exclu_name, string resident_exclu_name2, int joint_life)
    {

        try
        {
            DataTable dt6 = new DataTable();
            dt6.Clear();
            dt6.Columns.Add("Name");
            dt6.Columns.Add("Nationality");


            DataRow dr6 = dt6.NewRow();
            dr6["Name"] = txt_name.Text;

            if (Resident_exclu == 1)
            {

                if (resident_exclu_name == "")
                {
                    dr6["Nationality"] = "";
                }
                else
                {
                    dr6["Nationality"] = resident_exclu_name;
                }
            }

            else
            {
                dr6["Nationality"] = "";
                dr6["Name"] = "";
            }
            dt6.Rows.Add(dr6);


            DataTable dt7 = new DataTable();
            DataRow dr7 = dt7.NewRow();

            if (joint_life == 1)
            {
                dt7.Clear();
                dt7.Columns.Add("Name");
                dt7.Columns.Add("Nationality");

                if (!string.IsNullOrWhiteSpace(txt_name2.Text))
                {
                    DataRow dr8 = dt7.NewRow();
                    dr8["Name"] = txt_name2.Text;

                    if (Resident_exclu_life2 == 1)
                    {

                        if (resident_exclu_name2 == "")
                        {
                            dr8["Nationality"] = "";
                        }
                        else
                        {
                            dr8["Nationality"] = resident_exclu_name2;
                        }
                    }

                    else
                    {
                        dr8["Nationality"] = "";
                        dr8["Name"] = "";
                    }
                    dt7.Rows.Add(dr8);
                }



                ReportDataSource datasource20 = new ReportDataSource("dstHemPJnFirstMemDetails", dt6);
                ReportDataSource datasource21 = new ReportDataSource("dstHemPlJnSecondMemDetails", dt7);
                ReportViewer2.LocalReport.DataSources.Clear();
                ReportViewer2.LocalReport.DataSources.Add(datasource20);
                ReportViewer2.LocalReport.DataSources.Add(datasource21);

            }
            else
            {
                dt7.Clear();
                dt7.Columns.Add("Name");
                dt7.Columns.Add("Nationality");
                DataRow dr8 = dt7.NewRow();
                dr8["Nationality"] = "";
                dr8["Name"] = "";
                dt7.Rows.Add(dr8);

                ReportDataSource datasource23 = new ReportDataSource("dstHemPJnFirstMemDetails", dt6);
                ReportDataSource datasource21 = new ReportDataSource("dstHemPlJnSecondMemDetails", dt7);
                ReportViewer2.LocalReport.DataSources.Clear();
                ReportViewer2.LocalReport.DataSources.Add(datasource23);
                ReportViewer2.LocalReport.DataSources.Add(datasource21);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

    }



    private void TravelExcNew(int Resident_exclu, int Resident_exclu_life2, string resident_exclu_name, string resident_exclu_name2, int joint_life, int Resident_exclu_new, int Resident_exclu2_new)
    {

        try
        {
            DataTable dt6 = new DataTable();
            dt6.Clear();
            dt6.Columns.Add("Name");
            dt6.Columns.Add("Nationality");


            DataTable dt8 = new DataTable();
            dt8.Clear();
            dt8.Columns.Add("Name");
            dt8.Columns.Add("Nationality");

            DataTable dt9 = new DataTable();
            dt9.Clear();
            dt9.Columns.Add("Name");
            dt9.Columns.Add("Nationality");


            DataRow dr6 = dt6.NewRow();
            DataRow dr18 = dt8.NewRow();
            DataRow dr19 = dt9.NewRow();


            if (Resident_exclu_new == 0)
            {
                dr6["Name"] = txt_name.Text;
                if (resident_exclu_name == "")
                {
                    dr6["Nationality"] = "";
                }
                else
                {
                    dr6["Nationality"] = resident_exclu_name;
                }
                dt6.Rows.Add(dr6);
            }

            else
            {
                dr18["Name"] = txt_name.Text;
                if (resident_exclu_name == "")
                {
                    dr18["Nationality"] = "";
                }
                else
                {
                    dr18["Nationality"] = resident_exclu_name;
                }
                dt8.Rows.Add(dr18);

            }


            if (Resident_exclu2_new == 0)
            {
                dr6["Name"] = txt_name.Text;
                if (resident_exclu_name2 == "")
                {
                    dr6["Nationality"] = "";
                }
                else
                {
                    dr6["Nationality"] = resident_exclu_name2;
                }
                dt6.Rows.Add(dr6);
            }

            else
            {
                dr18["Name"] = txt_name.Text;
                if (resident_exclu_name2 == "")
                {
                    dr18["Nationality"] = "";
                }
                else
                {
                    dr18["Nationality"] = resident_exclu_name2;
                }
                dt8.Rows.Add(dr18);

            }






            DataTable dt7 = new DataTable();
            DataRow dr7 = dt7.NewRow();

            if (joint_life == 1)
            {
                dt7.Clear();
                dt7.Columns.Add("Name");
                dt7.Columns.Add("Nationality");

                if (!string.IsNullOrWhiteSpace(txt_name2.Text))
                {
                    DataRow dr8 = dt7.NewRow();
                    dr8["Name"] = txt_name2.Text;

                    if (Resident_exclu_life2 == 1)
                    {

                        if (resident_exclu_name2 == "")
                        {
                            dr8["Nationality"] = "";
                        }
                        else
                        {
                            dr8["Nationality"] = resident_exclu_name2;
                        }
                    }

                    else
                    {
                        dr8["Nationality"] = "";
                        dr8["Name"] = "";
                    }
                    dt7.Rows.Add(dr8);
                }



                ReportDataSource datasource20 = new ReportDataSource("dstHemPJnFirstMemDetails", dt6);
                ReportDataSource datasource21 = new ReportDataSource("dstHemPlJnSecondMemDetails", dt7);
                ReportDataSource datasource22 = new ReportDataSource("Travel41First", dt8);
                ReportDataSource datasource23 = new ReportDataSource("Travel41Second", dt9);


                ReportViewer2.LocalReport.DataSources.Clear();
                ReportViewer2.LocalReport.DataSources.Add(datasource20);
                ReportViewer2.LocalReport.DataSources.Add(datasource21);
                ReportViewer2.LocalReport.DataSources.Add(datasource22);
                ReportViewer2.LocalReport.DataSources.Add(datasource23);

            }
            else
            {
                dt7.Clear();
                dt7.Columns.Add("Name");
                dt7.Columns.Add("Nationality");
                DataRow dr8 = dt7.NewRow();
                dr8["Nationality"] = "";
                dr8["Name"] = "";
                dt7.Rows.Add(dr8);

                ReportDataSource datasource23 = new ReportDataSource("dstHemPJnFirstMemDetails", dt6);
                ReportDataSource datasource21 = new ReportDataSource("dstHemPlJnSecondMemDetails", dt7);
                ReportDataSource datasource22 = new ReportDataSource("Travel41First", dt8);
                ReportDataSource datasource24 = new ReportDataSource("Travel41Second", dt9);


                ReportViewer2.LocalReport.DataSources.Clear();
                ReportViewer2.LocalReport.DataSources.Add(datasource23);
                ReportViewer2.LocalReport.DataSources.Add(datasource21);
                ReportViewer2.LocalReport.DataSources.Add(datasource22);
                ReportViewer2.LocalReport.DataSources.Add(datasource24);

            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

    }




    private void TravelExcNewJoint(int Resident_exclu, int Resident_exclu_life2, int travel_new_life1, int travel_new_life2, string resident_exclu_name_Life1, string resident_exclu_name2_Life1, string travel_exclu_name_Joint, string travel_exclu_name2_Joint)
    {

        try
        {
            DataTable dt6 = new DataTable();
            dt6.Clear();
            dt6.Columns.Add("Name");
            dt6.Columns.Add("Nationality");


            DataTable dt8 = new DataTable();
            dt8.Clear();
            dt8.Columns.Add("Name");
            dt8.Columns.Add("Nationality");

            DataTable dt9 = new DataTable();
            dt9.Clear();
            dt9.Columns.Add("Name");
            dt9.Columns.Add("Nationality");


            DataRow dr6 = dt6.NewRow();
            DataRow dr8 = dt8.NewRow();
            DataRow dr9 = dt9.NewRow();

            DataTable dt7 = new DataTable();
            DataRow dr7 = dt7.NewRow();
            dt7.Clear();
            dt7.Columns.Add("Name");
            dt7.Columns.Add("Nationality");

            if (Resident_exclu == 1)
            {
                dr6["Name"] = txt_name.Text;
                if (resident_exclu_name_Life1 == "")
                {
                    dr6["Nationality"] = "";
                }
                else
                {
                    dr6["Nationality"] = resident_exclu_name_Life1;
                }
                dt6.Rows.Add(dr6);
            }

            if (Resident_exclu_life2 == 1)
            {
                dr7["Name"] = txt_name2.Text;
                if (resident_exclu_name2_Life1 == "")
                {
                    dr7["Nationality"] = "";
                }
                else
                {
                    dr7["Nationality"] = resident_exclu_name2_Life1;
                }
                dt7.Rows.Add(dr7);
            }


            if (travel_new_life1 == 1)
            {
                dr8["Name"] = txt_name.Text;
                if (resident_exclu_name_Life1 == "")
                {
                    dr8["Nationality"] = "";
                }
                else
                {
                    dr8["Nationality"] = travel_exclu_name_Joint;
                }
                dt8.Rows.Add(dr8);
            }

            if (travel_new_life2 == 1)
            {
                dr9["Name"] = txt_name2.Text;
                if (travel_exclu_name2_Joint == "")
                {
                    dr9["Nationality"] = "";
                }
                else
                {
                    dr9["Nationality"] = travel_exclu_name2_Joint;
                }
                dt9.Rows.Add(dr9);
            }




            ReportDataSource datasource20 = new ReportDataSource("dstHemPJnFirstMemDetails", dt6);
            ReportDataSource datasource21 = new ReportDataSource("dstHemPlJnSecondMemDetails", dt7);
            ReportDataSource datasource22 = new ReportDataSource("Travel41First", dt8);
            ReportDataSource datasource23 = new ReportDataSource("Travel41Second", dt9);


            ReportViewer2.LocalReport.DataSources.Clear();
            ReportViewer2.LocalReport.DataSources.Add(datasource20);
            ReportViewer2.LocalReport.DataSources.Add(datasource21);
            ReportViewer2.LocalReport.DataSources.Add(datasource22);
            ReportViewer2.LocalReport.DataSources.Add(datasource23);



        }
        catch (Exception ex)
        {
            throw ex;
        }

    }



    protected void DropCountry_SelectedIndexChanged(object sender, EventArgs e)
    {
        clear();
        try
        {

            //salman
            string cconn1 = ConfigurationManager.ConnectionStrings["Microsoft_Jet_OLEDB"].ConnectionString;

            string physicalPath3 = HttpContext.Current.Request.MapPath(@"~\App_Data\dbterm.mdb");
            //string cconn = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + physicalPath3 + " ";
            string cconn = cconn1 + physicalPath3 + " ";
            try
            {
                OleDbConnection myconnection1 = new OleDbConnection();
                myconnection1 = new OleDbConnection(cconn);
                string prod_sqry;
                OleDbCommand prod_mCmmd = new OleDbCommand();
                OleDbDataReader prod_dr;
                myconnection1.Open();
                prod_sqry = "";
                prod_sqry = "Select reg_ID from regional where  reg_nm ='" + DropCountry.Text + "' ";
                prod_mCmmd = new OleDbCommand(prod_sqry, myconnection1);
                prod_dr = prod_mCmmd.ExecuteReader();
                while (prod_dr.Read())
                {
                    Session["Resident_Id"] = Convert.ToInt16(prod_dr[0]);
                }
                myconnection1.Close();

                prod_mCmmd.Cancel();
            }
            catch
            {

            }

            Session["Resident"] = DropCountry.Text;


            try
            {
                cb_fib.Enabled = true;

            }
            catch (Exception ex)
            {

            }



            if ((Convert.ToInt16(Session["Resident_Id"]) == 0) || (Convert.ToInt16(Session["Resident_Id"]) == 4))
            {
                cb_ci.Enabled = true;
                cb_fib.Enabled = true;
                cb_wp.Enabled = true;
                cb_adb.Enabled = true;
                cb_ad.Enabled = true;
                CheckBox1.Enabled = true;
                CheckBox1.Checked = false;
            }
            else
            {

                CheckBox1.Checked = false;
                CheckBox1.Enabled = false;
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

                cb_wp.Checked = false;

                CheckBox1.Checked = false;
                CheckBox1.Enabled = false;

                Panel22.Visible = false;



                txt_cic_term.Text = "";
                txt_ad_term.Text = "";

                txt_cic_max_amt.Text = "";
                txt_cic_min_amt.Text = "";

                txt_fib_min_amt.Text = "";
                txt_fib_min_amt.Text = "";

            }









            try
            {
                if (ag_cust.Text != "")
                {
                    term_calculate();
                }
            }
            catch
            {

            }

            if (DropCountry.Text == "UAE")
            {

                CheckBox1.Enabled = true;
            }
            else
            {

                CheckBox1.Checked = false;
                CheckBox1.Enabled = false;
            }


            //try
            //{
            //    cb_ad.Checked = false;
            //    cb_ci.Checked = false;
            //    cb_ptd.Checked = false;
            //    cb_wp.Checked = false;
            //    cb_adb.Checked = false;
            //    cb_fib.Checked = false;

            //    cb_ad.Enabled = true;
            //    cb_ci.Enabled = true;
            //    cb_ptd.Enabled = true;
            //    cb_wp.Enabled = true;
            //    cb_adb.Enabled = true;
            //    cb_fib.Enabled = true;

            //    txt_tpd_term.Text = "";
            //    txt_tpd_min_amt.Text = "";
            //    txt_tpd_max_amt.Text = "";
            //    ptd_sa.Text = "";

            //    txt_cic_term.Text = "";
            //    txt_cic_max_amt.Text = "";
            //    txt_cic_min_amt.Text = "";
            //    ci_sa.Text = "";

            //    txt_adb_term.Text = "";
            //    txt_adb_min_amt.Text = "";
            //    txt_adb_max_amt.Text = "";
            //    adp_sa.Text = "";

            //    txt_ad_max_amt.Text = "";
            //    txt_ad_min_amt.Text = "";
            //    txt_ad_term.Text = "";
            //    ad_sa.Text = "";

            //    txt_fib_min_amt.Text = "";
            //    txt_fib_max_amt.Text = "";

            //    fib_trm.Text = "";
            //    fib_sa.Text = "";

            //    txt_woc_term.Text = "";
            //}
            //catch (Exception ex)
            //{

            //}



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
            if (CheckBox1.Checked == true)
            {
                Panel22.Visible = true;

            }
            else
            {
                Panel22.Visible = false;
            }


            if (CheckBox1.Checked == true && cb_wp.Checked == true)
            {
                cmbwoc.Visible = true;
            }
            else
            {
                cmbwoc.Visible = false;
            }
        }
        catch
        {

        }

        if (l_frequency.SelectedValue == "0")
        {
            cb_wp.Enabled = false;
            cb_wp.Checked = false;
            cb_ptd.Enabled = true;
        }

    }
    protected void LoginStatus1_LoggingOut(object sender, LoginCancelEventArgs e)
    {
        Session.Abandon();
        Response.Redirect(@"..\login.aspx");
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


    private void checkday2(int month, int day, int year)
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

                break;
            case 2:
                if (CheckLeap(year))
                {

                    if (day > 29)
                    {
                        BindDays2(year, month);
                    }
                }
                else
                {


                    if (day > 28)
                    {
                        BindDays2(year, month);
                    }
                }
                break;
            case 4:
            case 6:
            case 9:
            case 11:
                if (day > 30)
                {
                    BindDays2(year, month);
                }
                break;
        }


    }
    protected void DropDay_SelectedIndexChanged(object sender, EventArgs e)
    {

        Label2.Visible = false;
        Label2.Text = "";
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


        if (Convert.ToInt32(ag_cust.Text) < 18 || Convert.ToInt32(ag_cust.Text) > 74)
        {
            Label2.Visible = true;
            Label2.Text = "Age cannot be more than 74 or less than 18";
            DropDay.SelectedValue = "1";
            DropYear.SelectedValue = "1980";
            day = Int32.Parse(DropDay.SelectedValue);
            year = Int32.Parse(DropYear.SelectedValue);
            month = DateTime.ParseExact(DropMonth.SelectedValue, "MMM", CultureInfo.InvariantCulture).Month;
            string Bdate = month + "/" + day + "/" + year;
            ag_cust.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate, CultureInfo.InvariantCulture)));

            if (CheckBox1.Checked == true)
            {


                DropDay2.SelectedValue = "1";
                DropYear2.SelectedValue = "1981";
                day2 = Int32.Parse(DropDay2.SelectedValue);
                year2 = Int32.Parse(DropYear2.SelectedValue);
                month2 = DateTime.ParseExact(DropMonth2.SelectedValue, "MMM", CultureInfo.InvariantCulture).Month;
                string Bdate2 = month2 + "/" + day2 + "/" + year2;
                ag_cust2.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate2, CultureInfo.InvariantCulture)));

            }
        }
        if (CheckBox1.Checked == true)
        {
            if ((Convert.ToInt32(ag_cust.Text)) < (Convert.ToInt32(ag_cust2.Text)))
            {
                //Label2.Text = "Life 2 cannot be older than Life 1";
                //Label2.Visible = true;
                //DropDay2.SelectedValue = DropDay.SelectedValue;
                //DropYear2.SelectedValue = DropYear.SelectedValue;
                //DropMonth2.SelectedValue = DropMonth.SelectedValue;
                //day = Int32.Parse(DropDay2.SelectedValue);
                //year = Int32.Parse(DropYear2.SelectedValue);
                //month = DateTime.ParseExact(DropMonth2.SelectedValue, "MMM", CultureInfo.InvariantCulture).Month;
                //string Bdate2 = month + "/" + day + "/" + year;
                //ag_cust2.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate2, CultureInfo.InvariantCulture)));
            }
        }

        //******************************





        if (CheckBox1.Checked == true)
        {
            btn_generate.Enabled = false;
        }

        try
        {



            if (!string.IsNullOrEmpty(ag_cust.Text))
            {




                if ((Convert.ToInt32(ag_cust.Text) < 18) || (Convert.ToInt32(ag_cust.Text) > 74))
                {

                }

                else
                {
                    if (CheckBox1.Checked == true)
                    {
                        if ((Convert.ToInt32(ag_cust2.Text) < 18) || (Convert.ToInt32(ag_cust2.Text) > 74))
                        {
                            btn_generate.Enabled = false;
                        }
                        else
                        {
                            if ((txt_name.Text != "") || (txt_name2.Text != ""))
                            {

                            }
                            else
                            {
                                btn_generate.Enabled = false;
                            }


                        }

                    }
                    else
                    {
                        if ((txt_name.Text != ""))
                        {

                        }
                        else
                        {
                            btn_generate.Enabled = false;
                        }
                    }



                }
            }





            term_calculate();



            try
            {
                cb_ptd.Checked = false;
                ptd_sa.Text = "";
                ptd_sa.Visible = false;

                txt_tpd_term.Text = "";
                txt_tpd_min_amt.Text = "";
                txt_tpd_max_amt.Text = "";

                ci_sa.Text = "";
                ci_sa.Visible = false;
                txt_cic_term.Text = "";
                txt_cic_max_amt.Text = "";
                txt_cic_min_amt.Text = "";
                txt_woc_term.Text = "";
                cb_wp.Enabled = true;
                cb_ci.Checked = false;
                cb_wp.Checked = false;
                cb_adb.Checked = false;
                cb_ad.Checked = false;
                cb_ptd.Enabled = true;
                txt_adb_term.Text = "";
                txt_adb_min_amt.Text = "";
                txt_adb_max_amt.Text = "";
                adp_sa.Visible = false;
                cb_ci.Enabled = true;
                txt_ad_max_amt.Text = "";
                txt_ad_min_amt.Text = "";
                txt_ad_term.Text = "";
                ad_sa.Visible = false;

                cb_fib.Checked = false;
                fib_sa.Text = "";
            }
            catch (Exception ex)
            {

            }
            curr_age = Convert.ToInt32(ag_cust.Text);

            if (curr_age >= 18 && curr_age <= 74)
            {
                btn_generate.Enabled = true;
            }
            else
            {
                btn_generate.Enabled = false;
            }






        }
        catch (Exception ex)
        {


        }


        if ((Convert.ToInt16(Session["Resident_Id"]) == 0) || (Convert.ToInt16(Session["Resident_Id"]) == 4))
        {

        }
        else
        {

            cb_ci.Checked = false;
            ci_sa.Text = "";
            cb_ci.Enabled = false;
            txt_cic_term.Text = "";
            txt_cic_max_amt.Text = "";
            txt_cic_min_amt.Text = "";

            cb_adb.Checked = false;
            adp_sa.Text = "";
            cb_adb.Enabled = false;
            txt_adb_term.Text = "";
            txt_adb_max_amt.Text = "";
            txt_adb_min_amt.Text = "";

            cb_ad.Checked = false;
            ad_sa.Text = "";
            cb_ad.Enabled = false;
            txt_ad_term.Text = "";
            txt_ad_max_amt.Text = "";
            txt_ad_min_amt.Text = "";

            cb_fib.Checked = false;
            fib_sa.Text = "";
            cb_fib.Enabled = false;
            txt_fib_min_amt.Text = "";
            txt_fib_min_amt.Text = "";


            cb_wp.Enabled = false;
            cb_wp.Checked = false;
            txt_woc_term.Text = "";




        }





        common();


        ScriptManager.GetCurrent(this.Page).SetFocus(this.DropDay);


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

    private void BindDays2(int year, int month)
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
        DropDay2.DataSource = AlDay;
        DropDay2.DataBind();
    }
    protected void DropMonth_SelectedIndexChanged(object sender, EventArgs e)
    {
        Label2.Visible = false;
        Label2.Text = "";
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

        if (Convert.ToInt32(ag_cust.Text) < 18 || Convert.ToInt32(ag_cust.Text) > 74)
        {
            Label2.Visible = true;
            Label2.Text = "Age cannot be more than 74 or less than 18";
            DropDay.SelectedValue = "1";
            DropYear.SelectedValue = "1980";
            day = Int32.Parse(DropDay.SelectedValue);
            year = Int32.Parse(DropYear.SelectedValue);
            month = DateTime.ParseExact(DropMonth.SelectedValue, "MMM", CultureInfo.InvariantCulture).Month;
            string Bdate = month + "/" + day + "/" + year;
            ag_cust.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate, CultureInfo.InvariantCulture)));
            if (CheckBox1.Checked == true)
            {


                DropDay2.SelectedValue = "1";
                DropYear2.SelectedValue = "1981";
                day2 = Int32.Parse(DropDay2.SelectedValue);
                year2 = Int32.Parse(DropYear2.SelectedValue);
                month2 = DateTime.ParseExact(DropMonth2.SelectedValue, "MMM", CultureInfo.InvariantCulture).Month;
                string Bdate2 = month2 + "/" + day2 + "/" + year2;
                ag_cust2.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate2, CultureInfo.InvariantCulture)));

            }
        }
        if (CheckBox1.Checked == true)
        {
            //if ((Convert.ToInt32(ag_cust.Text)) < (Convert.ToInt32(ag_cust2.Text)))
            //{
            //    Label2.Text = "Life 2 cannot be older than Life 1";
            //    Label2.Visible = true;
            //    DropDay2.SelectedValue = DropDay.SelectedValue;
            //    DropYear2.SelectedValue = DropYear.SelectedValue;
            //    DropMonth2.SelectedValue = DropMonth.SelectedValue;
            //    day = Int32.Parse(DropDay2.SelectedValue);
            //    year = Int32.Parse(DropYear2.SelectedValue);
            //    month = DateTime.ParseExact(DropMonth2.SelectedValue, "MMM", CultureInfo.InvariantCulture).Month;
            //    string Bdate2 = month + "/" + day + "/" + year;
            //    ag_cust2.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate2, CultureInfo.InvariantCulture)));
            //}
        }






        if (CheckBox1.Checked == true)
        {
            btn_generate.Enabled = false;
        }

        try
        {



            if (!string.IsNullOrEmpty(ag_cust.Text))
            {




                if ((Convert.ToInt32(ag_cust.Text) < 18) || (Convert.ToInt32(ag_cust.Text) > 74))
                {

                }

                else
                {
                    if (CheckBox1.Checked == true)
                    {
                        if ((Convert.ToInt32(ag_cust2.Text) < 18) || (Convert.ToInt32(ag_cust2.Text) > 74))
                        {
                            btn_generate.Enabled = false;
                        }
                        else
                        {
                            if ((txt_name.Text != "") || (txt_name2.Text != ""))
                            {

                            }
                            else
                            {
                                btn_generate.Enabled = false;
                            }


                        }

                    }
                    else
                    {
                        if ((txt_name.Text != ""))
                        {

                        }
                        else
                        {
                            btn_generate.Enabled = false;
                        }
                    }



                }
            }



            term_calculate();



            try
            {
                cb_ptd.Checked = false;
                ptd_sa.Text = "";
                ptd_sa.Visible = false;
                cb_ci.Enabled = true;
                txt_tpd_term.Text = "";
                txt_tpd_min_amt.Text = "";
                txt_tpd_max_amt.Text = "";
                cb_ci.Enabled = true;
                ci_sa.Text = "";
                ci_sa.Visible = false;
                txt_cic_term.Text = "";
                txt_cic_max_amt.Text = "";
                txt_cic_min_amt.Text = "";
                txt_woc_term.Text = "";
                cb_wp.Enabled = true;
                cb_ci.Checked = false;
                cb_wp.Checked = false;
                cb_adb.Checked = false;
                cb_ad.Checked = false;
                cb_ptd.Enabled = true;
                txt_adb_term.Text = "";
                txt_adb_min_amt.Text = "";
                txt_adb_max_amt.Text = "";
                adp_sa.Visible = false;

                txt_ad_max_amt.Text = "";
                txt_ad_min_amt.Text = "";
                txt_ad_term.Text = "";
                ad_sa.Visible = false;
                cb_wp.Enabled = true;
                cb_fib.Checked = false;
                fib_sa.Text = "";
            }
            catch (Exception ex)
            {

            }
            curr_age = Convert.ToInt32(ag_cust.Text);


            if (l_frequency.SelectedValue == "0")
            {
                cb_wp.Enabled = false;

            }
            else
            {
                cb_wp.Enabled = true;
            }

            if (curr_age >= 18 && curr_age <= 74)
            {
                btn_generate.Enabled = true;
            }
            else
            {
                btn_generate.Enabled = false;
            }






        }
        catch (Exception ex)
        {


        }

        if ((Convert.ToInt16(Session["Resident_Id"]) == 0) || (Convert.ToInt16(Session["Resident_Id"]) == 4))
        {

        }
        else
        {

            cb_ci.Checked = false;
            ci_sa.Text = "";
            cb_ci.Enabled = false;
            txt_cic_term.Text = "";
            txt_cic_max_amt.Text = "";
            txt_cic_min_amt.Text = "";

            cb_adb.Checked = false;
            adp_sa.Text = "";
            cb_adb.Enabled = false;
            txt_adb_term.Text = "";
            txt_adb_max_amt.Text = "";
            txt_adb_min_amt.Text = "";

            cb_ad.Checked = false;
            ad_sa.Text = "";
            cb_ad.Enabled = false;
            txt_ad_term.Text = "";
            txt_ad_max_amt.Text = "";
            txt_ad_min_amt.Text = "";

            cb_fib.Checked = false;
            fib_sa.Text = "";
            cb_fib.Enabled = false;
            txt_fib_min_amt.Text = "";
            txt_fib_min_amt.Text = "";


            cb_wp.Enabled = false;
            cb_wp.Checked = false;
            txt_woc_term.Text = "";




        }
        common();

        ScriptManager.GetCurrent(this.Page).SetFocus(this.DropDay);
    }
    protected void DropYear_SelectedIndexChanged(object sender, EventArgs e)
    {
        Label2.Visible = false;
        Label2.Text = "";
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

        if (Convert.ToInt32(ag_cust.Text) < 18 || Convert.ToInt32(ag_cust.Text) > 74)
        {
            Label2.Visible = true;
            Label2.Text = "Age cannot be more than 74 or less than 18";
            DropDay.SelectedValue = "1";
            DropYear.SelectedValue = "1980";
            day = Int32.Parse(DropDay.SelectedValue);
            year = Int32.Parse(DropYear.SelectedValue);
            month = DateTime.ParseExact(DropMonth.SelectedValue, "MMM", CultureInfo.InvariantCulture).Month;
            string Bdate = month + "/" + day + "/" + year;
            ag_cust.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate, CultureInfo.InvariantCulture)));
            if (CheckBox1.Checked == true)
            {


                DropDay2.SelectedValue = "1";
                DropYear2.SelectedValue = "1981";
                day2 = Int32.Parse(DropDay2.SelectedValue);
                year2 = Int32.Parse(DropYear2.SelectedValue);
                month2 = DateTime.ParseExact(DropMonth2.SelectedValue, "MMM", CultureInfo.InvariantCulture).Month;
                string Bdate2 = month2 + "/" + day2 + "/" + year2;
                ag_cust2.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate2, CultureInfo.InvariantCulture)));

            }
        }

        if (CheckBox1.Checked == true)
        {
            if ((Convert.ToInt32(ag_cust.Text)) < (Convert.ToInt32(ag_cust2.Text)))
            {
                //Label2.Text = "Life 2 cannot be older than Life 1";
                //Label2.Visible = true;
                //DropDay2.SelectedValue = DropDay.SelectedValue;
                //DropYear2.SelectedValue = DropYear.SelectedValue;
                //DropMonth2.SelectedValue = DropMonth.SelectedValue;
                //day = Int32.Parse(DropDay2.SelectedValue);
                //year = Int32.Parse(DropYear2.SelectedValue);
                //month = DateTime.ParseExact(DropMonth2.SelectedValue, "MMM", CultureInfo.InvariantCulture).Month;
                //string Bdate2 = month + "/" + day + "/" + year;
                //ag_cust2.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate2, CultureInfo.InvariantCulture)));
            }
        }







        if (CheckBox1.Checked == true)
        {
            btn_generate.Enabled = false;
        }

        try
        {



            if (!string.IsNullOrEmpty(ag_cust.Text))
            {




                if ((Convert.ToInt32(ag_cust.Text) < 18) || (Convert.ToInt32(ag_cust.Text) > 74))
                {

                }

                else
                {
                    if (CheckBox1.Checked == true)
                    {
                        if ((Convert.ToInt32(ag_cust2.Text) < 18) || (Convert.ToInt32(ag_cust2.Text) > 74))
                        {
                            btn_generate.Enabled = false;
                        }
                        else
                        {
                            if ((txt_name.Text != "") || (txt_name2.Text != ""))
                            {

                            }
                            else
                            {
                                btn_generate.Enabled = false;
                            }


                        }

                    }
                    else
                    {
                        if ((txt_name.Text != ""))
                        {

                        }
                        else
                        {
                            btn_generate.Enabled = false;
                        }
                    }



                }
            }




            term_calculate();



            try
            {
                cb_ptd.Checked = false;
                ptd_sa.Text = "";
                ptd_sa.Visible = false;

                txt_tpd_term.Text = "";
                txt_tpd_min_amt.Text = "";
                txt_tpd_max_amt.Text = "";

                ci_sa.Text = "";
                ci_sa.Visible = false;
                txt_cic_term.Text = "";
                txt_cic_max_amt.Text = "";
                txt_cic_min_amt.Text = "";
                txt_woc_term.Text = "";
                cb_ci.Enabled = true;
                cb_ci.Checked = false;
                cb_wp.Checked = false;
                cb_adb.Checked = false;
                cb_ad.Checked = false;
                cb_ptd.Enabled = true;
                txt_adb_term.Text = "";
                txt_adb_min_amt.Text = "";
                txt_adb_max_amt.Text = "";
                adp_sa.Visible = false;

                txt_ad_max_amt.Text = "";
                txt_ad_min_amt.Text = "";
                txt_ad_term.Text = "";
                ad_sa.Visible = false;

                cb_fib.Checked = false;
                fib_sa.Text = "";
            }
            catch (Exception ex)
            {

            }
            curr_age = Convert.ToInt32(ag_cust.Text);

            if (curr_age >= 18 && curr_age <= 74)
            {
                btn_generate.Enabled = true;
            }
            else
            {
                btn_generate.Enabled = false;
            }






        }
        catch (Exception ex)
        {


        }

        if ((Convert.ToInt16(Session["Resident_Id"]) == 0) || (Convert.ToInt16(Session["Resident_Id"]) == 4))
        {

        }
        else
        {

            cb_ci.Checked = false;
            ci_sa.Text = "";
            cb_ci.Enabled = false;
            txt_cic_term.Text = "";
            txt_cic_max_amt.Text = "";
            txt_cic_min_amt.Text = "";

            cb_adb.Checked = false;
            adp_sa.Text = "";
            cb_adb.Enabled = false;
            txt_adb_term.Text = "";
            txt_adb_max_amt.Text = "";
            txt_adb_min_amt.Text = "";

            cb_ad.Checked = false;
            ad_sa.Text = "";
            cb_ad.Enabled = false;
            txt_ad_term.Text = "";
            txt_ad_max_amt.Text = "";
            txt_ad_min_amt.Text = "";

            cb_fib.Checked = false;
            fib_sa.Text = "";
            cb_fib.Enabled = false;
            txt_fib_min_amt.Text = "";
            txt_fib_min_amt.Text = "";


            cb_wp.Enabled = false;
            cb_wp.Checked = false;
            txt_woc_term.Text = "";




        }
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.DropYear);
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
                        //   age = Convert.ToInt16(ageyear + 1);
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
    protected void DropDay2_SelectedIndexChanged(object sender, EventArgs e)
    {
        Label2.Visible = false;
        Label2.Text = "";
        DBfuction db_func = new DBfuction();
        try
        {
            year = Int32.Parse(DropYear2.SelectedValue);
            day = Int32.Parse(DropDay2.SelectedValue);
            month = DateTime.ParseExact(DropMonth2.SelectedValue, "MMM", CultureInfo.InvariantCulture).Month;
            checkday2(month, day, year);
            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
            string Bdate2 = month + "/" + day + "/" + year;
            ag_cust2.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate2, CultureInfo.InvariantCulture)));
        }
        catch
        {
            BindDays2(year, month);
            DropDay2.SelectedValue = "1";
            day = Int32.Parse(DropDay2.SelectedValue);
            string Bdate2 = month + "/" + day + "/" + year;
            ag_cust2.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate2, CultureInfo.InvariantCulture)));
        }


        if (Convert.ToInt32(ag_cust2.Text) < 18 || Convert.ToInt32(ag_cust2.Text) > 74)
        {
            Label2.Visible = true;
            Label2.Text = "Life 2  cannot be more than 74 or less than 18";
            // DropDay2.SelectedValue = DropDay.SelectedValue;
            try
            {
                DropDay2.SelectedValue = DropDay.SelectedValue;
            }
            catch
            {
                DropDay2.SelectedValue = "1";
            }

            DropYear2.SelectedValue = DropYear.SelectedValue;
            DropMonth2.SelectedValue = DropMonth.SelectedValue;

            day = Int32.Parse(DropDay2.SelectedValue);
            year = Int32.Parse(DropYear2.SelectedValue);
            month = DateTime.ParseExact(DropMonth2.SelectedValue, "MMM", CultureInfo.InvariantCulture).Month;
            string Bdate2 = month + "/" + day + "/" + year;
            ag_cust2.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate2, CultureInfo.InvariantCulture)));

        }


        term_calculate();



        try
        {
            cb_ptd.Checked = false;
            ptd_sa.Text = "";
            ptd_sa.Visible = false;

            txt_tpd_term.Text = "";
            txt_tpd_min_amt.Text = "";
            txt_tpd_max_amt.Text = "";
            cb_ci.Enabled = true;
            ci_sa.Text = "";
            ci_sa.Visible = false;
            txt_cic_term.Text = "";
            txt_cic_max_amt.Text = "";
            txt_cic_min_amt.Text = "";
            txt_woc_term.Text = "";
            cb_wp.Enabled = true;
            cb_ci.Checked = false;
            cb_wp.Checked = false;
            cb_adb.Checked = false;
            cb_ad.Checked = false;
            cb_ptd.Enabled = true;
            txt_adb_term.Text = "";
            txt_adb_min_amt.Text = "";
            txt_adb_max_amt.Text = "";
            adp_sa.Visible = false;

            txt_ad_max_amt.Text = "";
            txt_ad_min_amt.Text = "";
            txt_ad_term.Text = "";
            ad_sa.Visible = false;

            cb_fib.Checked = false;
            fib_sa.Text = "";
        }
        catch (Exception ex)
        {

        }
        curr_age = Convert.ToInt32(ag_cust.Text);

        if (curr_age >= 18 && curr_age <= 74)
        {
            btn_generate.Enabled = true;
        }
        else
        {
            btn_generate.Enabled = false;
        }




        ScriptManager.GetCurrent(this.Page).SetFocus(this.DropYear2);



    }
    protected void DropMonth2_SelectedIndexChanged(object sender, EventArgs e)
    {

        Label2.Visible = false;
        Label2.Text = "";
        DBfuction db_func = new DBfuction();
        try
        {
            year = Int32.Parse(DropYear2.SelectedValue);
            day = Int32.Parse(DropDay2.SelectedValue);
            month = DateTime.ParseExact(DropMonth2.SelectedValue, "MMM", CultureInfo.InvariantCulture).Month;
            checkday2(month, day, year);
            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
            string Bdate2 = month + "/" + day + "/" + year;
            ag_cust2.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate2, CultureInfo.InvariantCulture)));
        }
        catch
        {
            BindDays2(year, month);
            DropDay2.SelectedValue = "1";
            day = Int32.Parse(DropDay2.SelectedValue);
            string Bdate2 = month + "/" + day + "/" + year;
            ag_cust2.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate2, CultureInfo.InvariantCulture)));
        }


        if (Convert.ToInt32(ag_cust2.Text) < 18 || Convert.ToInt32(ag_cust2.Text) > 74)
        {
            Label2.Visible = true;
            Label2.Text = "Life 2  cannot be more than 74 or less than 18";
            // DropDay2.SelectedValue = DropDay.SelectedValue;

            try
            {
                DropDay2.SelectedValue = DropDay.SelectedValue;
            }
            catch
            {
                DropDay2.SelectedValue = "1";
            }

            DropYear2.SelectedValue = DropYear.SelectedValue;
            DropMonth2.SelectedValue = DropMonth.SelectedValue;

            day = Int32.Parse(DropDay2.SelectedValue);
            year = Int32.Parse(DropYear2.SelectedValue);
            month = DateTime.ParseExact(DropMonth2.SelectedValue, "MMM", CultureInfo.InvariantCulture).Month;
            string Bdate2 = month + "/" + day + "/" + year;
            ag_cust2.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate2, CultureInfo.InvariantCulture)));

        }



        term_calculate();



        try
        {
            cb_ptd.Checked = false;
            ptd_sa.Text = "";
            ptd_sa.Visible = false;
            cb_ci.Enabled = true;
            cb_ptd.Enabled = true;
            cb_wp.Enabled = true;
            txt_tpd_term.Text = "";
            txt_tpd_min_amt.Text = "";
            txt_tpd_max_amt.Text = "";

            ci_sa.Text = "";
            ci_sa.Visible = false;
            txt_cic_term.Text = "";
            txt_cic_max_amt.Text = "";
            txt_cic_min_amt.Text = "";
            txt_woc_term.Text = "";

            cb_ci.Checked = false;
            cb_wp.Checked = false;
            cb_adb.Checked = false;
            cb_ad.Checked = false;

            txt_adb_term.Text = "";
            txt_adb_min_amt.Text = "";
            txt_adb_max_amt.Text = "";
            adp_sa.Visible = false;

            txt_ad_max_amt.Text = "";
            txt_ad_min_amt.Text = "";
            txt_ad_term.Text = "";
            ad_sa.Visible = false;

            cb_fib.Checked = false;
            fib_sa.Text = "";
        }
        catch (Exception ex)
        {

        }

        if (l_frequency.SelectedValue == "0")
        {
            cb_wp.Enabled = false;

        }
        else
        {
            cb_wp.Enabled = true;
        }
        curr_age = Convert.ToInt32(ag_cust.Text);

        if (curr_age >= 18 && curr_age <= 74)
        {
            btn_generate.Enabled = true;
        }
        else
        {
            btn_generate.Enabled = false;
        }




        ScriptManager.GetCurrent(this.Page).SetFocus(this.DropYear2);





    }
    protected void DropYear2_SelectedIndexChanged(object sender, EventArgs e)
    {

        Label2.Visible = false;
        Label2.Text = "";
        DBfuction db_func = new DBfuction();
        try
        {
            year = Int32.Parse(DropYear2.SelectedValue);
            day = Int32.Parse(DropDay2.SelectedValue);
            month = DateTime.ParseExact(DropMonth2.SelectedValue, "MMM", CultureInfo.InvariantCulture).Month;
            BindDays2(year, month);
            try
            {
                DropDay2.SelectedValue = day.ToString();
            }
            catch
            {
                DropDay2.SelectedValue = "1";
                day = Int32.Parse(DropDay2.SelectedValue);
            }
            checkday2(month, day, year);
            string Bdate2 = month + "/" + day + "/" + year;
            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
            ag_cust2.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate2, CultureInfo.InvariantCulture)));
        }

        catch
        {
            BindDays2(year, month);
            DropDay2.SelectedValue = "1";
            day = Int32.Parse(DropDay2.SelectedValue);
            string Bdate2 = month + "/" + day + "/" + year;
            ag_cust2.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate2, CultureInfo.InvariantCulture)));
        }

        if (Convert.ToInt32(ag_cust2.Text) < 18 || Convert.ToInt32(ag_cust2.Text) > 74)
        {
            Label2.Visible = true;
            Label2.Text = "Life 2  cannot be more than 74 or less than 18";
            // DropDay2.SelectedValue = DropDay.SelectedValue;

            try
            {
                DropDay2.SelectedValue = DropDay.SelectedValue;
            }
            catch
            {
                DropDay2.SelectedValue = "1";
            }

            DropYear2.SelectedValue = DropYear.SelectedValue;
            DropMonth2.SelectedValue = DropMonth.SelectedValue;

            day = Int32.Parse(DropDay2.SelectedValue);
            year = Int32.Parse(DropYear2.SelectedValue);
            month = DateTime.ParseExact(DropMonth2.SelectedValue, "MMM", CultureInfo.InvariantCulture).Month;
            string Bdate2 = month + "/" + day + "/" + year;
            ag_cust2.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate2, CultureInfo.InvariantCulture)));

        }
        term_calculate();



        try
        {
            cb_ptd.Checked = false;
            ptd_sa.Text = "";
            ptd_sa.Visible = false;

            txt_tpd_term.Text = "";
            txt_tpd_min_amt.Text = "";
            txt_tpd_max_amt.Text = "";
            cb_ci.Enabled = true;
            ci_sa.Text = "";
            ci_sa.Visible = false;
            txt_cic_term.Text = "";
            txt_cic_max_amt.Text = "";
            txt_cic_min_amt.Text = "";
            txt_woc_term.Text = "";
            cb_wp.Enabled = true;
            cb_ci.Checked = false;
            cb_wp.Checked = false;
            cb_adb.Checked = false;
            cb_ad.Checked = false;
            cb_ptd.Enabled = true;
            txt_adb_term.Text = "";
            txt_adb_min_amt.Text = "";
            txt_adb_max_amt.Text = "";
            adp_sa.Visible = false;

            txt_ad_max_amt.Text = "";
            txt_ad_min_amt.Text = "";
            txt_ad_term.Text = "";
            ad_sa.Visible = false;

            cb_fib.Checked = false;
            fib_sa.Text = "";
        }
        catch (Exception ex)
        {

        }
        curr_age = Convert.ToInt32(ag_cust.Text);

        if (curr_age >= 18 && curr_age <= 74)
        {
            btn_generate.Enabled = true;
        }
        else
        {
            btn_generate.Enabled = false;
        }




        ScriptManager.GetCurrent(this.Page).SetFocus(this.DropYear2);


    }
    protected void txt_woc_ben_amt_TextChanged(object sender, EventArgs e)
    {

    }
    protected void txtContrbutionTerm_SelectedIndexChanged(object sender, EventArgs e)
    {
        common();

        SetHemayaRiderTerm();
    }
    protected void txtmobile_TextChanged(object sender, EventArgs e)
    {
        common();
    }

    protected void SetHemayaRiderTerm()
    {
        string Rider_Permanent_Total_Disability = ConfigurationManager.AppSettings["Rider_Permanent_Total_Disability"];
        string Rider_Waiver_of_Contribution = ConfigurationManager.AppSettings["Rider_Waiver_of_Contribution"];
        string Rider_Accidental_Death_Benefit = ConfigurationManager.AppSettings["Rider_Accidental_Death_Benefit"];
        string Rider_Accidental_Total_or_Partial_Permanent_Disability = ConfigurationManager.AppSettings["Rider_Accidental_Total_or_Partial_Permanent_Disability"];
        string Rider_Critical_Illness = ConfigurationManager.AppSettings["Rider_Critical_Illness"];
        string Rider_Family_Income_Benefit = ConfigurationManager.AppSettings["Rider_Family_Income_Benefit"];

        int Permanent_Total_Disability = Convert.ToInt32(Rider_Permanent_Total_Disability);
        int Waiver_of_Contribution = Convert.ToInt32(Rider_Waiver_of_Contribution);
        int Accidental_Death_Benefit = Convert.ToInt32(Rider_Accidental_Death_Benefit);
        int Accidental_Total_or_Partial_Permanent_Disability = Convert.ToInt32(Rider_Accidental_Total_or_Partial_Permanent_Disability);
        int Critical_Illness = Convert.ToInt32(Rider_Critical_Illness);
        int Family_Income_Benefit = Convert.ToInt32(Rider_Family_Income_Benefit);

        // Contribution term vs Plan term : updated by Salman 26 mar 2025
        int contributionTerm = Convert.ToInt32(txtContrbutionTerm.Text);
        int planTerm = 75 - Convert.ToInt32(ag_cust.Text);
        //if (contributionTerm < planTerm)
        //{
        //    //txt_tpd_term.Text = prem_no.Text;
        //    txt_tpd_term.Text = (contributionTerm).ToString();

        //    txt_cic_term.Text = (contributionTerm).ToString();

        //    //txt_woc_term.Text = prem_no.Text;
        //    txt_woc_term.Text = (contributionTerm).ToString();
        //    //txt_adb_term.Text = prem_no.Text;
        //    txt_adb_term.Text = (contributionTerm).ToString();

        //    //txt_ad_term.Text = prem_no.Text;
        //    txt_ad_term.Text = (contributionTerm).ToString();
        //}
        // New Logic 9 May 2025 by Salman

        //Permanent Total Disability - 75
        //Waiver of Contribution - 75	
        //Accidental Death Benefit	- 75
        if ((Convert.ToInt32(ag_cust.Text) + Convert.ToInt32(prem_no.Text)) < Permanent_Total_Disability)
        {
            txt_tpd_term.Text = (Convert.ToInt32(prem_no.Text)).ToString();
        }
        else
        {
            txt_tpd_term.Text = (Permanent_Total_Disability - Convert.ToInt32(ag_cust.Text)).ToString();
        }
        //Waiver of Contribution - 75	
        if ((Convert.ToInt32(ag_cust.Text) + Convert.ToInt32(prem_no.Text)) < Waiver_of_Contribution)
        {
            txt_woc_term.Text = (Convert.ToInt32(prem_no.Text)).ToString();
        }
        else
        {
            txt_woc_term.Text = (Waiver_of_Contribution - Convert.ToInt32(ag_cust.Text)).ToString();
        }
        //Accidental Death Benefit	- 75
        if ((Convert.ToInt32(ag_cust.Text) + Convert.ToInt32(prem_no.Text)) < Accidental_Death_Benefit)
        {
            txt_adb_term.Text = (Convert.ToInt32(prem_no.Text)).ToString();
        }
        else
        {
            txt_adb_term.Text = (Accidental_Death_Benefit - Convert.ToInt32(ag_cust.Text)).ToString();
        }
        //Critical Illness	- 100
        if ((Convert.ToInt32(ag_cust.Text) + Convert.ToInt32(prem_no.Text)) < Critical_Illness)
        {
            txt_cic_term.Text = (Convert.ToInt32(prem_no.Text)).ToString();
        }
        else
        {
            txt_cic_term.Text = (Critical_Illness - Convert.ToInt32(ag_cust.Text)).ToString();
        }
        //Family Income Benefit - 100
        if ((Convert.ToInt32(ag_cust.Text) + Convert.ToInt32(prem_no.Text)) < Family_Income_Benefit)
        {
            fib_trm.Text = (Convert.ToInt32(prem_no.Text)).ToString();
        }
        else
        {
            fib_trm.Text = (Family_Income_Benefit - Convert.ToInt32(ag_cust.Text)).ToString();
        }
        //Accidental Total or Partial Permanent Disability	- 70
        if ((Convert.ToInt32(ag_cust.Text) + Convert.ToInt32(prem_no.Text)) < Accidental_Total_or_Partial_Permanent_Disability)
        {
            txt_ad_term.Text = (Convert.ToInt32(prem_no.Text)).ToString();
        }
        else
        {
            txt_ad_term.Text = (Accidental_Total_or_Partial_Permanent_Disability - Convert.ToInt32(ag_cust.Text)).ToString();
        }
    }
}
