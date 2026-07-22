using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Reporting.WebForms;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using WebIllustration.App_Code;
using System.Data.SqlClient;

public partial class HyatSecure : System.Web.UI.Page
{
    public int Nationality_Discount, Nationality_Discount2 = 0;
    public int age = 0, age2 = 0;
    public DataSet dstMed = new DataSet();
    string sqlconn = ConfigurationManager.ConnectionStrings["SqlDBCon"].ConnectionString;
    OleDbConnection mycon = new OleDbConnection();
    string physicalPath = HttpContext.Current.Request.MapPath(@"~\App_Data\illusthyat.mdb");
    //string physicalPath2 = HttpContext.Current.Request.MapPath(@"~\App_Data\Penta Illustration MDB.mdb");
    string physicalPath3 = HttpContext.Current.Request.MapPath(@"~\App_Data\dbhyat2.mdb");
    int curr_age;
    int year, month, day;
    int year2, month2, day2;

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
    protected void ddl_plan_type_SelectedIndexChanged(object sender, EventArgs e)
    {
        if ((Convert.ToString(DropCountry.SelectedItem).ToUpper()) != "UAE")
        {

            CheckBox1.Checked = false;
            CheckBox1.Enabled = false;
            Benefits.ActiveTabIndex = 0;
            Panel22.Visible = false;
            TabLife2.Visible = false;
            TabLife2.Enabled = false;

            ag_cust2.Text = "";
            lblsa2.Visible = false;
            sa2.Visible = false;
            chk_ptd2.Checked = false;
            chk_ptd2.Enabled = false;
            ptd_sa2.Text = "";
            txt_ptd_term2.Text = "";
            txt_tpd_min_amt2.Text = "";
            txt_tpd_max_amt2.Text = "";
            Hcb_sa2.Enabled = false;
            Hcb_sa2.Items.Clear();


            txt_hcb_term2.Text = "";
            txt_hcb_max_amt2.Text = "";
            txt_hcb_min_amt2.Text = "";

            ci_sa2.Text = "";

            txt_cic_term2.Text = "";
            txt_cic_max_amt2.Text = "";
            txt_cic_min_amt2.Text = "";
            txt_woc_term2.Text = "";
            chk_hcb2.Checked = false;
            chk_hcb2.Enabled = false;
            chk_ci2.Checked = false;
            chk_ci2.Enabled = false;
            chk_woc2.Checked = false;
            chk_woc2.Enabled = false;
            chk_adb2.Checked = false;
            chk_adb2.Enabled = false;
            chk_ad2.Checked = false;
            chk_ad2.Enabled = false;

            chk_fib2.Checked = false;

            chk_fib2.Enabled = false;


            adp_sa2.Text = "";
            txt_adb_term2.Text = "";
            txt_adb_min_amt2.Text = "";
            txt_adb_max_amt2.Text = "";


            ad_sa2.Text = "";
            txt_ad_max_amt2.Text = "";
            txt_ad_min_amt2.Text = "";
            txt_ad_term2.Text = "";
        }
        else
        {

            CheckBox1.Enabled = true;
        }
        common();
        calculate_term();
        if (Session["disb_uid"].ToString().ToUpper() == "ADIB")
        {

            CheckBox1.Visible = false;
            CheckBox1.Checked = false;

        }


    }
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["disb_uid"] != null)
        {

        }
        else
        {
            Session.Abandon();
            Response.Redirect(@"..\login.aspx", false);
        }
        if (Session["UEmail"] != null)
        {

        }
        else
        {
            Session.Abandon();
            Response.Redirect(@"..\login.aspx", false);
        }


        DateTime tnow = DateTime.Now;
        ArrayList AlYear = new ArrayList();
        Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
        int i;
        ArrayList AlMonth = new ArrayList();
        DBfuction db_func = new DBfuction();

        if (Session["disb_uid"].ToString().ToUpper() == "ADIB")
        {
            CheckBox1.Visible = false;
            CheckBox1.Checked = false;
        }


        if (!this.IsPostBack)
        {
            try
            {
                // New Code for age 1 May 2024
                int cyear = Convert.ToInt16(DateTime.Now.Year - 82);
                int Eyear = Convert.ToInt16(DateTime.Now.Year - 17);

                for (i = cyear; i <= Eyear; i++)
                    AlYear.Add(i);
                //*for (i = 1942; i <= 2006; i++)
                //	AlYear.Add(i); 
                // 1 May 2024 Salman 
                // for (i = 1942; i <= 2004; i++)
                // AlYear.Add(i);

                string monthName = "";
                for (i = 1; i <= 12; i++)
                {
                    monthName = new DateTime(2010, i, 1).ToString("MMM", CultureInfo.InvariantCulture);
                    AlMonth.Add(monthName);
                }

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

            calculate_term();
        }

        try
        {
            FileInfo fileinformation;
            string sDirectory = Server.MapPath("~/HyatSecure/doc/");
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
            string sDirectory = Server.MapPath("~/HyatSecure/merge/");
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
            string sDirectory = Server.MapPath("~/HyatSecure/Output/");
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


            if (Session["disb_uid"] == "" || Session["UEmail"] == "")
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

                    Benefits.ActiveTabIndex = 0;
                    TabLife2.Visible = false;

                    string prod_sqry = "";
                    if (mycon.State == ConnectionState.Open)
                    {
                        mycon.Close();
                    }
                }
                catch { }

                OleDbDataReader prod_dr;
                String SqlQuery = "";
                //string aconn = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + physicalPath2 + " ";
                //salman
                string cconn1 = ConfigurationManager.ConnectionStrings["Microsoft_Jet_OLEDB"].ConnectionString;

                string bconn = cconn1 + physicalPath + " ";
                string cconn = cconn1 + physicalPath3 + " ";
                //string bconn = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + physicalPath + " ";
                //string cconn = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + physicalPath3 + " ";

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


                if (IsPostBack == false)
                {

                    String str = "";
                    String redirstr = "";
                    // New 27 june 2024 salman 
                    str = "HyatSecure_result.aspx?Pid=" + AesCryptoService.EncryptStringToBytes_Aes(lblplanid.Text);
                    //str = "HyatSecure_result.aspx?Pid=" + Encrypt(lblplanid.Text);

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
                    Label1.Text = ex.ToString();

                }


                OleDbConnection myconnection = new OleDbConnection();
                myconnection = new OleDbConnection(bconn);
                OleDbCommand prod_mCmmd = new OleDbCommand();

                ListItem item = new ListItem();
                int a = 0;

                try
                {
                    mycon.Open();
                    SqlQuery = "";
                    SqlQuery = "Select Hyat_product_master.id,Hyat_product_master.name from Hyat_product_master inner join Hyat_Product_user_master on  Hyat_product_master.id=Hyat_Product_user_master.Product_Id where Hyat_product_master.Status=2 and  Username='" + Session["disb_uid"].ToString().ToLower() + "' order by Hyat_product_master.id asc ";
                    prod_mCmmd = new OleDbCommand(SqlQuery, mycon);
                    prod_dr = prod_mCmmd.ExecuteReader();

                    while (prod_dr.Read())
                    {
                        ddl_plan_type.Items.Add(new ListItem(prod_dr[1].ToString(), prod_dr[0].ToString(), true));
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

                try
                {
                    ddl_plan_type.SelectedIndex = 0;
                }
                catch (Exception ex)
                {

                }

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
                        prod_sqry = "Select reg_nm,reg_nm from regional   ";
                        prod_mCmmd = new OleDbCommand(prod_sqry, myconnection1);
                        prod_dr = prod_mCmmd.ExecuteReader();

                        while (prod_dr.Read())
                        {
                            DropCountry.Items.Add(new System.Web.UI.WebControls.ListItem(prod_dr[1].ToString(), prod_dr[0].ToString(), true));

                        }
                        prod_dr.Close();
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
                        prod_dr.Close();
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
                        DropNationality.Items.Add(new ListItem(prod_dr[1].ToString(), prod_dr[0].ToString(), true));

                        dropNationality2.Items.Add(new ListItem(prod_dr[1].ToString(), prod_dr[0].ToString(), true));
                        DropBirth.Items.Add(new ListItem(prod_dr[1].ToString(), prod_dr[0].ToString(), true));
                        DropBirth2.Items.Add(new ListItem(prod_dr[1].ToString(), prod_dr[0].ToString(), true));
                    }
                    prod_mCmmd.Cancel();
                    myconnection1.Close();
                    Label2.Visible = false;
                }
                catch
                {
                    Label2.Text = "Error Reported! ";
                    Label2.Visible = true;
                }




            }
        }

        catch { }
        if (IsPostBack == false)
        {
            common();
        }

    }
    protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
    {
        Label2.Visible = false;
        Label2.Text = "";
        try
        {
            if (CheckBox1.Checked == true)

            {
                Panel22.Visible = true;
                TabLife2.Enabled = true;
                btn_generate.Enabled = false;
                TabLife2.Visible = true;

                ag_cust2.Text = "";
                chk_ci2.Enabled = true;
                chk_fib2.Enabled = true;
                chk_woc2.Enabled = true;
                chk_hcb2.Enabled = true;
                chk_adb2.Enabled = true;
                chk_ad2.Enabled = true;
                chk_ptd2.Enabled = true;
                lblsa2.Visible = true;
                sa2.Visible = true;

                try
                {
                    //DropDay2.SelectedValue = DropDay.SelectedValue;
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
                }
                catch
                {

                }
                if (l_currency.Text == "USD")
                {
                    sa2.Text = "100,000";
                }
                else
                {
                    sa2.Text = "350,000";
                }
                DBfuction db_func = new DBfuction();
                year = Int32.Parse(DropYear2.SelectedValue);
                day = Int32.Parse(DropDay2.SelectedValue);
                month = DateTime.ParseExact(DropMonth2.SelectedValue, "MMM", CultureInfo.InvariantCulture).Month;
                string Bdate2 = month + "/" + day + "/" + year;
                Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
                ag_cust2.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate2, CultureInfo.InvariantCulture)));
                //  calculate_term();
                Benefits.ActiveTabIndex = 0;
            }

            else
            {

                Benefits.ActiveTabIndex = 0;
                Panel22.Visible = false;
                TabLife2.Visible = false;
                TabLife2.Enabled = false;

                ag_cust2.Text = "";
                lblsa2.Visible = false;
                sa2.Visible = false;
                chk_ptd2.Checked = false;
                chk_ptd2.Enabled = false;
                ptd_sa2.Text = "";
                txt_ptd_term2.Text = "";
                txt_tpd_min_amt2.Text = "";
                txt_tpd_max_amt2.Text = "";
                Hcb_sa2.Enabled = false;
                Hcb_sa2.Items.Clear();
                txt_hcb_term2.Text = "";
                txt_hcb_max_amt2.Text = "";
                txt_hcb_min_amt2.Text = "";

                ci_sa2.Text = "";

                txt_cic_term2.Text = "";
                txt_cic_max_amt2.Text = "";
                txt_cic_min_amt2.Text = "";
                txt_woc_term2.Text = "";
                chk_hcb2.Checked = false;
                chk_hcb2.Enabled = false;
                chk_ci2.Checked = false;
                chk_ci2.Enabled = false;
                chk_woc2.Checked = false;
                chk_woc2.Enabled = false;
                chk_adb2.Checked = false;
                chk_adb2.Enabled = false;
                chk_ad2.Checked = false;
                chk_ad2.Enabled = false;

                chk_fib2.Checked = false;

                chk_fib2.Enabled = false;


                adp_sa2.Text = "";
                txt_adb_term2.Text = "";
                txt_adb_min_amt2.Text = "";
                txt_adb_max_amt2.Text = "";


                ad_sa2.Text = "";
                txt_ad_max_amt2.Text = "";
                txt_ad_min_amt2.Text = "";
                txt_ad_term2.Text = "";

            }

        }
        catch
        {

        }
        common();




    }
    protected void btn_generate_Click(object sender, EventArgs e)
    {
        Label2.Visible = false;
        Panel1.Enabled = false;
        btn_generate.Enabled = false;
        btn_recall.Enabled = true;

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


    }
    protected void ddl_prem_SelectedIndexChanged(object sender, EventArgs e)
    {

        try
        {
            chk_ad.Checked = false;
            chk_adb.Checked = false;
            chk_fib.Checked = false;
            chk_ci.Checked = false;
            chk_hcb.Checked = false;
            chk_woc.Checked = false;
            chk_ptd.Checked = false;
            Hcb_sa.Items.Clear();

            ptd_sa.Text = "";
            ptd_sa.Visible = false;

            txt_tpd_min_amt.Text = "";
            txt_tpd_max_amt.Text = "";
            Hcb_sa.Enabled = false;
            txt_ptd_term.Text = "";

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

            adp_sa.Text = "";
            txt_adb_min_amt.Text = "";
            txt_adb_max_amt.Text = "";
            adp_sa.Visible = false;

            ad_sa.Text = "";
            txt_ad_max_amt.Text = "";
            txt_ad_min_amt.Text = "";
            ad_sa.Visible = false;
            fib_trm.Enabled = false;
            fib_sa.Text = "";
            txt_fib_min_amt.Text = "";
            txt_fib_max_amt.Text = "";
            fib_sa.Visible = false;
            txt_ad_term.Text = "";
            txt_adb_term.Text = "";
            fib_trm.Visible = false;
        }
        catch
        {

        }

        try
        {
            chk_ad2.Checked = false;
            chk_adb2.Checked = false;
            chk_fib2.Checked = false;
            chk_ci2.Checked = false;
            chk_hcb2.Checked = false;
            chk_woc2.Checked = false;
            chk_ptd2.Checked = false;
            Hcb_sa2.Items.Clear();

            ptd_sa2.Text = "";
            ptd_sa2.Visible = false;

            txt_tpd_min_amt2.Text = "";
            txt_tpd_max_amt2.Text = "";
            Hcb_sa2.Enabled = false;
            txt_ptd_term2.Text = "";

            txt_hcb_term2.Text = "";
            txt_hcb_max_amt2.Text = "";
            txt_hcb_min_amt2.Text = "";
            Hcb_sa2.Visible = false;
            ci_sa2.Text = "";
            ci_sa2.Visible = false;
            txt_cic_term2.Text = "";
            txt_cic_max_amt2.Text = "";
            txt_cic_min_amt2.Text = "";
            txt_woc_term2.Text = "";

            adp_sa2.Text = "";
            txt_adb_min_amt2.Text = "";
            txt_adb_max_amt2.Text = "";
            adp_sa2.Visible = false;

            ad_sa2.Text = "";
            txt_ad_max_amt2.Text = "";
            txt_ad_min_amt2.Text = "";
            ad_sa2.Visible = false;
            fib_trm2.Enabled = false;
            fib_sa2.Text = "";
            txt_fib_min_amt2.Text = "";
            txt_fib_max_amt2.Text = "";
            fib_sa2.Visible = false;
            txt_ad_term2.Text = "";
            txt_adb_term2.Text = "";
            fib_trm2.Visible = false;
        }
        catch
        {

        }


        try
        {

            common();
        }
        catch
        {

        }
    }
    protected void txt_sum_covered2_TextChanged(object sender, EventArgs e)
    {
        try
        {


            try
            {
                chk_ad2.Checked = false;
                chk_adb2.Checked = false;
                chk_fib2.Checked = false;
                chk_ci2.Checked = false;
                chk_hcb2.Checked = false;
                chk_woc2.Checked = false;
                chk_ptd2.Checked = false;
                Hcb_sa2.Items.Clear();

                ptd_sa2.Text = "";
                ptd_sa2.Visible = false;

                txt_tpd_min_amt2.Text = "";
                txt_tpd_max_amt2.Text = "";
                Hcb_sa2.Enabled = false;
                txt_ptd_term2.Text = "";

                txt_hcb_term2.Text = "";
                txt_hcb_max_amt2.Text = "";
                txt_hcb_min_amt2.Text = "";
                Hcb_sa2.Visible = false;
                ci_sa2.Text = "";
                ci_sa2.Visible = false;
                txt_cic_term2.Text = "";
                txt_cic_max_amt2.Text = "";
                txt_cic_min_amt2.Text = "";
                txt_woc_term2.Text = "";

                adp_sa2.Text = "";
                txt_adb_min_amt2.Text = "";
                txt_adb_max_amt2.Text = "";
                adp_sa2.Visible = false;

                ad_sa2.Text = "";
                txt_ad_max_amt2.Text = "";
                txt_ad_min_amt2.Text = "";
                ad_sa2.Visible = false;
                fib_trm2.Enabled = false;
                fib_sa2.Text = "";
                txt_fib_min_amt2.Text = "";
                txt_fib_max_amt2.Text = "";
                fib_sa2.Visible = false;
                txt_ad_term2.Text = "";
                txt_adb_term2.Text = "";
                fib_trm2.Visible = false;
            }
            catch
            {

            }






            if ((!string.IsNullOrEmpty(sa2.Text)))
            {
                if (((Convert.ToDouble(sa2.Text)) < 100000) && (l_currency.Text == "USD"))
                {
                    sa2.Text = "100,000";
                    sa2.Focus();
                }
                else if (((Convert.ToDouble(sa2.Text)) < 350000) && (l_currency.Text == "AED"))
                {
                    sa2.Text = "350,000";
                    sa2.Focus();
                }

                else
                {
                    sa2.Text = Convert.ToDouble(Convert.ToDouble(sa2.Text.Replace(",", string.Empty))).ToString("#,##0");

                }

                fib_sa2.Text = "";
                txt_fib_min_amt2.Text = "";
                txt_fib_max_amt2.Text = "";
            }

            else
            {


                if (l_currency.Text == "USD")
                {
                    sa2.Text = "100,000";
                    sa2.Focus();
                }
                else
                {
                    sa2.Text = "350,000";
                    sa2.Focus();
                }




            }
        }
        catch
        { }

        common();
    }
    protected void ddl_freq_SelectedIndexChanged(object sender, EventArgs e)
    {
        common();
    }
    protected void ddl_currency_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            Hcb_sa.Items.Clear();
            Hcb_sa2.Items.Clear();

            if (l_currency.Text == "USD")
            {
                sa.Text = "100,000";
                Hcb_sa.Items.Add("150");
                Hcb_sa.Items.Add("300");

                if (chk_ci.Checked == true)
                {
                    ci_sa.Text = "15,000";
                    txt_cic_min_amt.Text = "15,000";
                    txt_cic_max_amt.Text = Convert.ToString(Convert.ToDouble(sa.Text) / 2);
                }
                if (chk_ptd.Checked == true)
                {
                    ptd_sa.Text = "15,000";
                    txt_tpd_min_amt.Text = "15,000";
                    txt_tpd_max_amt.Text = sa.Text;
                }
                if (chk_ad.Checked == true)
                {
                    ad_sa.Text = "15,000";
                    txt_ad_min_amt.Text = "15,000";
                    txt_ad_max_amt.Text = sa.Text;
                }
                if (chk_adb.Checked == true)
                {
                    adp_sa.Text = "15,000";
                    txt_adb_min_amt.Text = "15,000";
                    txt_adb_max_amt.Text = sa.Text;
                }
                if (chk_fib.Checked == true)
                {
                    fib_sa.Text = "300";
                    txt_fib_min_amt.Text = "300";
                    txt_fib_max_amt.Text = sa.Text;
                }

                if (chk_hcb.Checked == true)
                {
                    txt_hcb_min_amt.Text = "150";
                    txt_hcb_max_amt.Text = "300";
                }

                if (CheckBox1.Checked)
                {
                    sa2.Text = "100,000";
                    Hcb_sa2.Items.Add("150");
                    Hcb_sa2.Items.Add("300");
                    if (chk_ci2.Checked == true)
                    {
                        ci_sa2.Text = "15,000";
                        txt_cic_min_amt2.Text = "15,000";
                        txt_cic_max_amt2.Text = Convert.ToString(Convert.ToDouble(sa2.Text) / 2);
                        txt_cic_max_amt2.Text = Convert.ToDouble(Convert.ToDouble(txt_cic_max_amt2.Text.Replace(",", string.Empty))).ToString("#,##0");
                    }

                    if (chk_ptd2.Checked == true)
                    {
                        ptd_sa2.Text = "15,000";
                        txt_tpd_min_amt2.Text = "15,000";
                        txt_tpd_max_amt2.Text = sa2.Text;
                    }

                    if (chk_ad2.Checked == true)
                    {
                        ad_sa2.Text = "15,000";
                        txt_ad_min_amt2.Text = "15,000";
                        txt_ad_max_amt2.Text = sa2.Text;
                    }
                    if (chk_adb2.Checked == true)
                    {
                        adp_sa2.Text = "15,000";
                        txt_adb_min_amt2.Text = "15,000";
                        txt_adb_max_amt2.Text = sa2.Text;
                    }

                    if (chk_fib2.Checked == true)
                    {
                        fib_sa2.Text = "300";
                        txt_fib_min_amt2.Text = "300";
                        txt_fib_max_amt2.Text = sa2.Text;
                    }

                    if (chk_hcb2.Checked == true)
                    {
                        txt_hcb_min_amt2.Text = "150";
                        txt_hcb_max_amt2.Text = "300";
                    }
                }






            }
            else
            {
                sa.Text = "350,000";
                Hcb_sa.Items.Add("500");
                Hcb_sa.Items.Add("1000");



                if (chk_ci.Checked == true)
                {
                    ci_sa.Text = "50,000";
                    txt_cic_min_amt.Text = "50,000";
                    txt_cic_max_amt.Text = Convert.ToString(Convert.ToDouble(sa.Text) / 2);
                    txt_cic_max_amt.Text = Convert.ToDouble(Convert.ToDouble(txt_cic_max_amt.Text.Replace(",", string.Empty))).ToString("#,##0");
                }
                if (chk_ptd.Checked == true)
                {
                    ptd_sa.Text = "50,000";
                    txt_tpd_min_amt.Text = "50,000";
                    txt_tpd_max_amt.Text = sa.Text;
                }


                if (chk_ad.Checked == true)
                {
                    ad_sa.Text = "50000";
                    txt_ad_min_amt.Text = "50000";
                    txt_ad_max_amt.Text = sa.Text;

                }

                if (chk_adb.Checked == true)
                {
                    adp_sa.Text = "50000";
                    txt_adb_min_amt.Text = "50000";
                    txt_adb_max_amt.Text = sa.Text;

                }


                if (chk_fib.Checked == true)
                {
                    fib_sa.Text = "1,000";
                    txt_fib_min_amt.Text = "1,000";
                    txt_fib_max_amt.Text = sa.Text;

                }
                if (chk_hcb.Checked == true)
                {
                    Hcb_sa.Text = "500";
                    txt_hcb_min_amt.Text = "500";
                    txt_hcb_max_amt.Text = "1,000";
                }
                if (CheckBox1.Checked)
                {
                    sa2.Text = "350,000";
                    Hcb_sa2.Items.Add("500");
                    Hcb_sa2.Items.Add("1000");

                    if (chk_ci2.Checked == true)
                    {
                        ci_sa2.Text = "50,000";
                        txt_cic_min_amt2.Text = "50,000";
                        txt_cic_max_amt2.Text = Convert.ToString(Convert.ToDouble(sa2.Text) / 2);
                        txt_cic_max_amt2.Text = Convert.ToDouble(Convert.ToDouble(txt_cic_max_amt2.Text.Replace(",", string.Empty))).ToString("#,##0");
                    }

                    if (chk_ptd2.Checked == true)
                    {
                        ptd_sa2.Text = "50,000";
                        txt_tpd_min_amt2.Text = "50,000";
                        txt_tpd_max_amt2.Text = sa.Text;
                    }
                    if (chk_ad2.Checked == true)
                    {
                        ad_sa2.Text = "50000";
                        txt_ad_min_amt2.Text = "50000";
                        txt_ad_max_amt2.Text = sa.Text;

                    }

                    if (chk_adb2.Checked == true)
                    {
                        adp_sa2.Text = "50000";
                        txt_adb_min_amt2.Text = "50000";
                        txt_adb_max_amt2.Text = sa.Text;

                    }

                    if (chk_fib2.Checked == true)
                    {
                        fib_sa2.Text = "1,000";
                        txt_fib_min_amt2.Text = "1,000";
                        txt_fib_max_amt2.Text = sa2.Text;
                    }


                    if (chk_hcb2.Checked == true)
                    {
                        Hcb_sa2.Text = "500";
                        txt_hcb_min_amt2.Text = "500";
                        txt_hcb_max_amt2.Text = "1,000";
                    }
                }

            }
        }
        catch
        {

        }

        common();


        ScriptManager.GetCurrent(this.Page).SetFocus(this.l_currency);




    }
    protected void rbl_gender_SelectedIndexChanged(object sender, EventArgs e)
    {
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.rbl_gender);
    }
    protected void rbl_Smoker_SelectedIndexChanged(object sender, EventArgs e)
    {
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.rbl_Smoker);
    }
    protected void rbl_gender2_SelectedIndexChanged(object sender, EventArgs e)
    {
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.rbl_gender2);
    }
    protected void rbl_Smoker2_SelectedIndexChanged(object sender, EventArgs e)
    {
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.rbl_Smoker2);
    }
    protected void txt_name_TextChanged(object sender, EventArgs e)
    {
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.txt_name);
    }
    protected void txt_name2_TextChanged(object sender, EventArgs e)
    {
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.txt_name2);
    }


    protected void ag_cust_TextChanged(object sender, EventArgs e)
    {
        common();
    }
    protected void ag_cust2_TextChanged(object sender, EventArgs e)
    {
        common();
    }
    protected void dropNationality2_SelectedIndexChanged(object sender, EventArgs e)
    {
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.dropNationality2);
    }
    protected void DropNationality_SelectedIndexChanged(object sender, EventArgs e)
    {
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.DropNationality);
    }
    protected void DropBirth_SelectedIndexChanged(object sender, EventArgs e)
    {
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.DropBirth);
    }
    protected void DropBirth2_SelectedIndexChanged(object sender, EventArgs e)
    {
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.DropBirth2);
    }
    protected void Image1_Click(object sender, ImageClickEventArgs e)
    {

    }
    protected void Image2_Click(object sender, ImageClickEventArgs e)
    {

    }
    protected void ddl_growth_rate_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (Session["disb_uid"].ToString().ToUpper() == "EIB")
            {
                if (Convert.ToInt32(grth.Text) > 5)
                {
                    grth.Text = "5";
                }
            }


            if (Session["disb_uid"].ToString().ToUpper() == "NIB")
            {
                if (Convert.ToInt32(grth.Text) > 6)
                {
                    grth.Text = "6";
                }
            }
        }
        catch
        {

        }

        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.grth);
    }


    protected void chk_woc2_CheckedChanged(object sender, EventArgs e)
    {
        Label2.Visible = false;
        Label2.Text = "";
        try
        {
            if (ag_cust2.Text != "")
            {

            }
            else
            {
                Label2.Text = "Sorry, your age is not valid";
                Label2.Visible = true;
                chk_woc2.Checked = false;
                return;
            }
        }
        catch
        {
            Label2.Text = "Sorry, your age is not valid";
            Label2.Visible = true;
            chk_woc2.Checked = false;
            return;
        }
        try
        {
            if (chk_woc2.Checked == true)
            {


                if ((Convert.ToInt32(ag_cust2.Text) < 18) || (Convert.ToInt32(ag_cust2.Text) > 64))
                {
                    Label2.Text = "Sorry, your age is not applicable for this benefit.";
                    Label2.Visible = true;
                    chk_woc2.Checked = false;
                    txt_woc_term.Text = "";
                    chk_woc2.Checked = false;
                    txt_woc_term2.Text = "";
                    return;
                }
                else
                {
                    Label2.Visible = false;
                    Label2.Text = "";
                }


                if ((!string.IsNullOrEmpty(ag_cust.Text)) && (!string.IsNullOrEmpty(ag_cust2.Text)))
                {


                    if ((75 - Convert.ToInt32(ag_cust2.Text)) < Convert.ToInt32(prem_no.Text))
                    {
                        txt_woc_term2.Text = (75 - Convert.ToInt32(ag_cust2.Text)).ToString();
                    }
                    else
                    {
                        txt_woc_term2.Text = prem_no.Text;
                    }

                }
                else
                {
                    Label2.Text = "Sorry, your age is not applicable for this benefit.";
                    Label2.Visible = true;
                    chk_woc2.Checked = false;
                    txt_woc_term2.Text = "";
                }
            }

            else
            {
                txt_woc_term2.Text = "";
            }
        }
        catch
        {

        }
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.chk_woc2);
    }

    protected void chk_cic2_CheckedChanged(object sender, EventArgs e)
    {

        Label2.Visible = false;
        Label2.Text = "";


        try
        {
            if (ag_cust2.Text != "")
            {

            }
            else
            {
                Label2.Text = "Sorry, your age is not valid";
                Label2.Visible = true;
                chk_ci2.Checked = false;
                return;
            }
        }
        catch
        {
            Label2.Text = "Sorry, your age is not valid";
            Label2.Visible = true;
            chk_ci2.Checked = false;
            return;
        }


        try
        {
            if (chk_ci2.Checked == true)
            {

                if ((Convert.ToInt32(ag_cust2.Text) < 18) || (Convert.ToInt32(ag_cust2.Text) > 64))
                {
                    Label2.Text = "Sorry, your age is not applicable for this benefit.";
                    Label2.Visible = true;
                    chk_ci2.Checked = false;
                    ci_sa2.Text = "";
                    ci_sa2.Text = "";
                    ci_sa2.Visible = false;
                    txt_cic_term2.Text = "";
                    txt_cic_max_amt2.Text = "";
                    txt_cic_min_amt2.Text = "";
                    return;
                }
                else
                {

                    if ((!string.IsNullOrEmpty(ag_cust.Text)) && (!string.IsNullOrEmpty(ag_cust2.Text)))
                    {
                        ci_sa2.Visible = true;

                        if ((l_currency.Text) == "USD")
                        {
                            ci_sa2.Text = "15,000";
                            txt_cic_min_amt2.Text = "15,000";


                            if (Convert.ToDouble(sa2.Text) > 2500000)
                            {
                                txt_cic_max_amt2.Text = "1,250,000";
                            }
                            else
                            {
                                txt_cic_max_amt2.Text = Convert.ToString(Convert.ToDouble(sa2.Text) / 2);
                                txt_cic_max_amt2.Text = Convert.ToDouble(Convert.ToDouble(txt_cic_max_amt2.Text.Replace(",", string.Empty))).ToString("#,##0");
                            }
                        }
                        else
                        {
                            ci_sa2.Text = "50,000";
                            txt_cic_min_amt2.Text = "50,000";
                            if (Convert.ToDouble(sa2.Text) > 9160000)
                            {
                                txt_cic_max_amt2.Text = "4,580,000";
                            }
                            else
                            {
                                txt_cic_max_amt2.Text = Convert.ToString(Convert.ToDouble(sa2.Text) / 2);
                                txt_cic_max_amt2.Text = Convert.ToDouble(Convert.ToDouble(txt_cic_max_amt2.Text.Replace(",", string.Empty))).ToString("#,##0");
                            }
                        }

                        ci_sa2.Focus();
                        txt_cic_term2.Text = (100 - Convert.ToInt32(ag_cust.Text)).ToString();


                    }
                    else
                    {
                        Label2.Text = "Sorry, your age is not applicable for this benefit.";
                        Label2.Visible = true;
                        chk_ci2.Checked = false;
                        ci_sa2.Text = "";
                        ci_sa2.Visible = false;
                        txt_cic_term2.Text = "";
                        txt_cic_max_amt2.Text = "";
                        txt_cic_min_amt2.Text = "";
                    }
                }



            }

            else
            {
                ci_sa2.Text = "";
                ci_sa2.Visible = false;
                txt_cic_term2.Text = "";
                txt_cic_max_amt2.Text = "";
                txt_cic_min_amt2.Text = "";
            }
        }
        catch
        {

        }
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.ci_sa2);
    }
    protected void chk_hcb2_CheckedChanged(object sender, EventArgs e)
    {
        Label2.Visible = false;
        Label2.Text = "";
        try
        {
            if (ag_cust2.Text != "")
            {

            }
            else
            {
                Label2.Text = "Sorry, your age is not valid";
                Label2.Visible = true;
                chk_hcb2.Checked = false;
                return;
            }
        }
        catch
        {
            Label2.Text = "Sorry, your age is not valid";
            Label2.Visible = true;
            chk_hcb2.Checked = false;
            return;
        }



        try
        {

            if (chk_hcb2.Checked == true)
            {

                if ((chk_hcb2.Checked == true) && ((Convert.ToInt32(ag_cust2.Text) < 18) || (Convert.ToInt32(ag_cust2.Text) > 64)))
                {
                    Label2.Text = "Sorry, your age is not applicable for this benefit.";
                    Label2.Visible = true;
                    chk_hcb2.Checked = false;
                    txt_hcb_term2.Text = "";
                    return;
                }



                if ((!string.IsNullOrEmpty(ag_cust.Text)) && (!string.IsNullOrEmpty(ag_cust2.Text)))
                {

                    if ((70 - Convert.ToDouble(ag_cust2.Text)) < (100 - Convert.ToDouble(ag_cust.Text)))
                    {
                        txt_hcb_term2.Text = (70 - Convert.ToDouble(ag_cust2.Text)).ToString();

                    }
                    else
                    {
                        txt_hcb_term2.Text = (100 - Convert.ToDouble(ag_cust.Text)).ToString();

                    }

                    Hcb_sa2.Enabled = true;
                    Hcb_sa2.Visible = true;
                    if (l_currency.Text == "USD")
                    {
                        Hcb_sa2.Items.Add("150");
                        Hcb_sa2.Items.Add("300");
                        txt_hcb_max_amt2.Text = "300";
                        txt_hcb_min_amt2.Text = "150";
                    }

                    else
                    {
                        Hcb_sa2.Items.Add("500");
                        Hcb_sa2.Items.Add("1000");
                        txt_hcb_max_amt2.Text = "1,000";
                        txt_hcb_min_amt2.Text = "500";
                    }

                    Hcb_sa2.SelectedIndex = 0;
                }
                else
                {
                    Label2.Text = "Sorry, your age is not applicable for this benefit.";
                    Label2.Visible = true;
                    chk_hcb2.Checked = false;
                    Hcb_sa2.Enabled = false;
                    Hcb_sa2.Visible = false;
                    txt_hcb_max_amt2.Text = "";
                    txt_hcb_min_amt2.Text = "";
                    txt_hcb_term2.Text = "";
                }
            }

            else
            {
                chk_hcb2.Checked = false;
                Hcb_sa2.Enabled = false;
                Hcb_sa2.Visible = false;
                txt_hcb_max_amt2.Text = "";
                txt_hcb_min_amt2.Text = "";
                txt_hcb_term2.Text = "";
            }
        }
        catch
        {

        }
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.Hcb_sa2);
    }


    protected void chk_hcb_CheckedChanged(object sender, EventArgs e)
    {
        Label2.Visible = false;
        Label2.Text = "";
        try
        {
            if (ag_cust.Text != "")
            {

            }
            else
            {
                Label2.Text = "Sorry, your age is not valid";
                Label2.Visible = true;
                chk_hcb.Checked = false;
                return;
            }
        }
        catch
        {
            Label2.Text = "Sorry, your age is not valid";
            Label2.Visible = true;
            chk_hcb.Checked = false;
            return;
        }

        try
        {

            if (chk_hcb.Checked == true)
            {
                if (!string.IsNullOrEmpty(ag_cust.Text))
                {

                    try
                    {
                        if ((chk_hcb.Checked == true) && ((Convert.ToInt32(ag_cust.Text) < 18) || (Convert.ToInt32(ag_cust.Text) > 64)))
                        {
                            Label2.Text = "Sorry, your age is not applicable for this benefit.";
                            Label2.Visible = true;
                            chk_hcb.Checked = false;
                            txt_hcb_term.Text = "";
                            return;
                        }
                        else
                        {

                            if (chk_hcb.Checked == true)
                            {
                                Hcb_sa.Visible = true;
                                Hcb_sa.Items.Clear();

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

                                try
                                {
                                    txt_hcb_term.Text = (70 - Convert.ToInt32(ag_cust.Text)).ToString();
                                }
                                catch
                                {

                                }

                                if (Convert.ToDouble(Hcb_sa.Text) > 0)
                                {
                                    Hcb_sa.Text = Convert.ToDouble(Convert.ToDouble(Hcb_sa.Text.Replace(",", string.Empty))).ToString("#,##0");

                                }
                                Hcb_sa.Enabled = true;

                            }

                            else
                            {
                                Hcb_sa.Enabled = false;
                                Hcb_sa.Items.Clear();
                                txt_hcb_term.Text = "";
                                txt_hcb_max_amt.Text = "";
                                txt_hcb_min_amt.Text = "";
                                Hcb_sa.Visible = false;
                            }
                        }
                    }
                    catch
                    {

                    }

                }
                else
                {
                    Label2.Text = "Sorry, your age is not applicable for this benefit.";
                    Label2.Visible = true;
                    chk_hcb.Checked = false;
                    Hcb_sa.Visible = false;
                    txt_hcb_term.Text = "";
                    return;
                }
            }

            else
            {
                Hcb_sa.Enabled = false;
                Hcb_sa.Items.Clear();
                txt_hcb_term.Text = "";
                txt_hcb_max_amt.Text = "";
                txt_hcb_min_amt.Text = "";
                Hcb_sa.Visible = false;
            }
        }
        catch
        {

        }



        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.chk_hcb);

    }
    protected void chk_cic_CheckedChanged(object sender, EventArgs e)
    {
        Label2.Visible = false;
        Label2.Text = "";
        try
        {
            if (ag_cust.Text != "")
            {

            }
            else
            {
                Label2.Text = "Sorry, your age is not valid";
                Label2.Visible = true;
                chk_ci.Checked = false;
                return;
            }
        }
        catch
        {
            Label2.Text = "Sorry, your age is not valid";
            Label2.Visible = true;
            chk_ci.Checked = false;
            return;
        }

        try
        {
            if (chk_ci.Checked == true)
            {


                if (!string.IsNullOrEmpty(ag_cust.Text))
                {

                    if ((Convert.ToInt32(ag_cust.Text) < 18) || (Convert.ToInt32(ag_cust.Text) > 64))
                    {
                        Label2.Text = "Sorry, your age is not applicable for this benefit.";
                        Label2.Visible = true;
                        chk_ci.Checked = false;
                        ci_sa.Text = "";
                        ci_sa.Visible = false;
                        txt_cic_term.Text = "";
                        txt_cic_max_amt.Text = "";
                        txt_cic_min_amt.Text = "";
                        return;
                    }

                    else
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
                                    txt_cic_max_amt.Text = Convert.ToString(Convert.ToDouble(sa.Text) / 2);
                                    txt_cic_max_amt.Text = Convert.ToDouble(Convert.ToDouble(txt_cic_max_amt.Text.Replace(",", string.Empty))).ToString("#,##0");
                                }
                            }
                            catch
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
                                    txt_cic_max_amt.Text = Convert.ToString(Convert.ToDouble(sa.Text) / 2);
                                    txt_cic_max_amt.Text = Convert.ToDouble(Convert.ToDouble(txt_cic_max_amt.Text.Replace(",", string.Empty))).ToString("#,##0");
                                }
                            }
                            catch
                            {

                            }

                        }


                        txt_cic_term.Text = (100 - Convert.ToInt32(ag_cust.Text)).ToString();
                        ci_sa.Focus();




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
                else
                {
                    Label2.Text = "Sorry, your age is not applicable for this benefit.";
                    Label2.Visible = true;
                    chk_ci.Checked = false;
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
        catch
        {

        }
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.ci_sa);
    }

    protected void chk_woc_CheckedChanged(object sender, EventArgs e)
    {
        Label2.Visible = false;
        Label2.Text = "";
        try
        {
            if (ag_cust.Text != "")
            {

            }
            else
            {
                Label2.Text = "Sorry, your age is not valid";
                Label2.Visible = true;
                chk_woc.Checked = false;
                return;
            }
        }
        catch
        {
            Label2.Text = "Sorry, your age is not valid";
            Label2.Visible = true;
            chk_woc.Checked = false;
            return;
        }

        try
        {

            if (chk_woc.Checked == true)
            {


                if (!string.IsNullOrEmpty(ag_cust.Text))
                {

                    if ((Convert.ToInt32(ag_cust.Text) < 18) || (Convert.ToInt32(ag_cust.Text) > 64))
                    {
                        Label2.Text = "Sorry, your age is not applicable for this benefit.";
                        Label2.Visible = true;
                        chk_woc.Checked = false;
                        txt_woc_term.Text = "";
                        return;
                    }

                    else
                    {

                        if ((75 - Convert.ToInt32(ag_cust.Text)) < Convert.ToInt32(prem_no.Text))
                        {
                            txt_woc_term.Text = (75 - Convert.ToInt32(ag_cust.Text)).ToString();
                        }
                        else
                        {
                            txt_woc_term.Text = prem_no.Text;
                        }


                    }

                }
                else
                {
                    Label2.Text = "Sorry, your age is not applicable for this benefit.";
                    Label2.Visible = true;
                    chk_woc.Checked = false;
                    txt_woc_term.Text = "";
                }


            }
            else
            {
                txt_woc_term.Text = "";
            }



        }
        catch
        {

        }
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.chk_woc);
    }



    protected void chk_Fib_CheckedChanged(object sender, EventArgs e)
    {
        Label2.Visible = false;
        Label2.Text = "";

        try
        {
            if (ag_cust.Text != "")
            {

            }
            else
            {
                Label2.Text = "Sorry, your age is not valid";
                Label2.Visible = true;
                chk_fib.Checked = false;
                return;
            }
        }
        catch
        {
            Label2.Text = "Sorry, your age is not valid";
            Label2.Visible = true;
            chk_fib.Checked = false;
            return;
        }


        try
        {

            if (chk_fib.Checked == true)
            {

                if (!string.IsNullOrEmpty(ag_cust.Text))
                {

                    if (!string.IsNullOrEmpty(ag_cust.Text))
                    {

                        if ((chk_fib.Checked == true) && ((Convert.ToInt32(ag_cust.Text) < 18) || (Convert.ToInt32(ag_cust.Text) > 64)))
                        {
                            Label2.Text = "Sorry, your age is not applicable for this benefit.";
                            Label2.Visible = true;
                            chk_fib.Checked = false;
                            return;
                        }
                        else
                        {
                            fib_trm.Items.Clear();

                            if (chk_fib.Checked == true)
                            {

                                if (Convert.ToInt32(ag_cust.Text) > 60)
                                {
                                    for (int i = 1; i < (100 - Convert.ToInt32(ag_cust.Text)); i++)
                                    {
                                        fib_trm.Items.Add(i.ToString());
                                    }
                                }
                                else
                                {
                                    for (int i = 1; i <= 40; i++)
                                    {
                                        fib_trm.Items.Add(i.ToString());
                                    }

                                }

                                fib_sa.Visible = true;
                                fib_trm.Visible = true;
                                fib_trm.SelectedValue = "1";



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

                                txt_fib_max_amt.Text = sa.Text;
                                fib_sa.Focus();

                                fib_trm.Enabled = true;


                            }
                            else
                            {
                                fib_sa.Text = "";
                                fib_sa.Visible = false;
                                fib_trm.Visible = false;
                                fib_trm.Items.Clear();
                                fib_trm.Enabled = false;
                                fib_sa.Text = "";
                                txt_fib_min_amt.Text = "";
                                txt_fib_max_amt.Text = "";
                                fib_sa.Visible = false;

                            }


                        }
                    }
                    else
                    {
                        Label2.Text = "Sorry, your age is not applicable for this benefit.";
                        Label2.Visible = true;
                    }
                }
                else
                {
                    Label2.Text = "Sorry, your age is not applicable for this benefit.";
                    Label2.Visible = true;
                    chk_fib.Checked = false;
                }

            }

            else
            {
                fib_sa.Text = "";
                fib_sa.Visible = false;
                fib_trm.Visible = false;
                fib_trm.Enabled = false;
                fib_sa.Text = "";
                txt_fib_min_amt.Text = "";
                txt_fib_max_amt.Text = "";
                fib_sa.Visible = false;
            }


        }
        catch
        {

        }


        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.chk_fib);

    }
    protected void chk_ad_CheckedChanged(object sender, EventArgs e)
    {
        Label2.Visible = false;
        Label2.Text = "";
        try
        {
            if (ag_cust.Text != "")
            {

            }
            else
            {
                Label2.Text = "Sorry, your age is not valid";
                Label2.Visible = true;
                chk_ad.Checked = false;
                return;
            }
        }
        catch
        {
            Label2.Text = "Sorry, your age is not valid";
            Label2.Visible = true;
            chk_ad.Checked = false;
            return;
        }
        try
        {

            if (chk_ad.Checked == true)
            {
                if (!string.IsNullOrEmpty(ag_cust.Text))
                {

                    if ((Convert.ToInt32(ag_cust.Text) < 18) || (Convert.ToInt32(ag_cust.Text) > 64))
                    {
                        Label2.Text = "Sorry, your age is not applicable for this benefit.";
                        Label2.Visible = true;
                        chk_ad.Checked = false;
                        ad_sa.Text = "";
                        txt_ad_max_amt.Text = "";
                        txt_ad_min_amt.Text = "";
                        txt_ad_term.Text = "";
                        ad_sa.Visible = false;
                        return;
                    }

                    else
                    {

                        ad_sa.Visible = true;
                        if (l_currency.Text == "USD")
                        {
                            ad_sa.Text = "15,000";
                            txt_ad_min_amt.Text = "15,000";


                            if (Convert.ToDouble(sa.Text) > 1634432)
                            {
                                txt_ad_max_amt.Text = "1,634,432";
                            }
                            else
                            {
                                txt_ad_max_amt.Text = sa.Text;
                            }
                        }

                        else
                        {
                            ad_sa.Text = "50,000";
                            txt_ad_min_amt.Text = "50,000";



                            if (Convert.ToDouble(sa.Text) > 6000000)
                            {
                                txt_ad_max_amt.Text = "6,000,000";
                            }
                            else
                            {
                                txt_ad_max_amt.Text = sa.Text;
                            }
                        }


                        ad_sa.Focus();
                        txt_ad_term.Text = (70 - Convert.ToInt32(ag_cust.Text)).ToString();



                        if (Convert.ToDouble(ad_sa.Text) > 0)
                        {
                            ad_sa.Text = Convert.ToDouble(Convert.ToDouble(ad_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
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





                }
                else
                {
                    Label2.Text = "Sorry, your age is not applicable for this benefit.";
                    Label2.Visible = true;
                    chk_ad.Checked = false;
                }
            }

            else
            {
                //v_ad_sa = 0;
                ad_sa.Text = "";
                txt_ad_max_amt.Text = "";
                txt_ad_min_amt.Text = "";
                txt_ad_term.Text = "";
                ad_sa.Visible = false;
            }
        }
        catch
        {

        }

        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.chk_ad);
    }
    protected void Hcb_sa_SelectedIndexChanged(object sender, EventArgs e)
    {
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.Hcb_sa);
    }

    protected void chk_adb_CheckedChanged(object sender, EventArgs e)
    {
        Label2.Visible = false;
        Label2.Text = "";

        try
        {
            if (ag_cust.Text != "")
            {

            }
            else
            {
                Label2.Text = "Sorry, your age is not valid";
                Label2.Visible = true;
                chk_adb.Checked = false;
                return;
            }
        }
        catch
        {
            Label2.Text = "Sorry, your age is not valid";
            Label2.Visible = true;
            chk_adb.Checked = false;
            return;
        }


        try
        {

            if (chk_adb.Checked == true)
            {
                if (!string.IsNullOrEmpty(ag_cust.Text))
                {

                    if ((Convert.ToInt32(ag_cust.Text) < 18) || (Convert.ToInt32(ag_cust.Text) > 64))
                    {
                        Label2.Text = "Sorry, your age is not applicable for this benefit.";
                        Label2.Visible = true;
                        adp_sa.Text = "";
                        txt_adb_max_amt.Text = "";
                        txt_adb_min_amt.Text = "";
                        txt_adb_term.Text = "";
                        adp_sa.Visible = false;
                        chk_adb.Checked = false;
                        return;
                    }

                    else
                    {

                        adp_sa.Visible = true;
                        if (l_currency.Text == "USD")
                        {
                            adp_sa.Text = "15,000";
                            txt_adb_min_amt.Text = "15,000";


                            if (Convert.ToDouble(sa.Text) > 1634432)
                            {
                                txt_adb_max_amt.Text = "1,634,432";
                            }
                            else
                            {
                                txt_adb_max_amt.Text = sa.Text;
                            }
                        }

                        else
                        {
                            adp_sa.Text = "50,000";
                            txt_adb_min_amt.Text = "50,000";



                            if (Convert.ToDouble(sa.Text) > 6000000)
                            {
                                txt_adb_max_amt.Text = "6,000,000";
                            }
                            else
                            {
                                txt_adb_max_amt.Text = sa.Text;
                            }
                        }


                        adp_sa.Focus();


                        txt_adb_term.Text = (75 - Convert.ToInt32(ag_cust.Text)).ToString();



                        if (Convert.ToDouble(adp_sa.Text) > 0)
                        {
                            adp_sa.Text = Convert.ToDouble(Convert.ToDouble(adp_sa.Text.Replace(",", string.Empty))).ToString("#,##0");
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
                else
                {
                    Label2.Text = "Sorry, your age is not applicable for this benefit.";
                    Label2.Visible = true;
                    chk_adb.Checked = false;
                }
            }

            else
            {

                adp_sa.Text = "";
                txt_adb_max_amt.Text = "";
                txt_adb_min_amt.Text = "";
                txt_adb_term.Text = "";
                adp_sa.Visible = false;
            }
        }
        catch
        {

        }

        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.chk_adb);
    }
    protected void fib_trm_SelectedIndexChanged(object sender, EventArgs e)
    {
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.fib_sa);
    }

    public void clearRider(Boolean b1, Boolean b2)
    {


        if (b1 == true)
        {
            try
            {
                chk_ad.Checked = false;
                chk_adb.Checked = false;
                chk_fib.Checked = false;
                chk_ci.Checked = false;
                chk_hcb.Checked = false;
                chk_woc.Checked = false;
                chk_ptd.Checked = false;
                Hcb_sa.Items.Clear();

                ptd_sa.Text = "";
                ptd_sa.Visible = false;

                txt_tpd_min_amt.Text = "";
                txt_tpd_max_amt.Text = "";
                Hcb_sa.Enabled = false;
                txt_ptd_term.Text = "";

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

                adp_sa.Text = "";
                txt_adb_min_amt.Text = "";
                txt_adb_max_amt.Text = "";
                adp_sa.Visible = false;

                ad_sa.Text = "";
                txt_ad_max_amt.Text = "";
                txt_ad_min_amt.Text = "";
                ad_sa.Visible = false;
                fib_trm.Enabled = false;
                fib_sa.Text = "";
                txt_fib_min_amt.Text = "";
                txt_fib_max_amt.Text = "";
                fib_sa.Visible = false;
                txt_ad_term.Text = "";
                txt_adb_term.Text = "";
                fib_trm.Visible = false;
            }
            catch
            {

            }
        }


        if (b2 == true)
        {
            try
            {
                chk_ad2.Checked = false;
                chk_adb2.Checked = false;
                chk_fib2.Checked = false;
                chk_ci2.Checked = false;
                chk_hcb2.Checked = false;
                chk_woc2.Checked = false;
                chk_ptd2.Checked = false;
                Hcb_sa2.Items.Clear();

                ptd_sa2.Text = "";
                ptd_sa2.Visible = false;

                txt_tpd_min_amt2.Text = "";
                txt_tpd_max_amt2.Text = "";
                Hcb_sa2.Enabled = false;
                txt_ptd_term2.Text = "";

                txt_hcb_term2.Text = "";
                txt_hcb_max_amt2.Text = "";
                txt_hcb_min_amt2.Text = "";
                Hcb_sa2.Visible = false;
                ci_sa2.Text = "";
                ci_sa2.Visible = false;
                txt_cic_term2.Text = "";
                txt_cic_max_amt2.Text = "";
                txt_cic_min_amt2.Text = "";
                txt_woc_term2.Text = "";

                adp_sa2.Text = "";
                txt_adb_min_amt2.Text = "";
                txt_adb_max_amt2.Text = "";
                adp_sa2.Visible = false;

                ad_sa2.Text = "";
                txt_ad_max_amt2.Text = "";
                txt_ad_min_amt2.Text = "";
                ad_sa2.Visible = false;
                fib_trm2.Enabled = false;
                fib_sa2.Text = "";
                txt_fib_min_amt2.Text = "";
                txt_fib_max_amt2.Text = "";
                fib_sa2.Visible = false;
                txt_ad_term2.Text = "";
                txt_adb_term2.Text = "";
                fib_trm2.Visible = false;
            }
            catch
            {

            }
        }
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
                sa_val2 = Convert.ToDouble(sa2.Text);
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

            Session["Sal"] = "0";

            if ((Convert.ToInt16(ddl_plan_type.SelectedValue) == 1))
            {
                Session["plan_code"] = "ULPS";
                plancode = "ULPS";
            }
            else if (Convert.ToInt16(ddl_plan_type.SelectedValue) == 2)
            {
                Session["plan_code"] = "ULP+";
                plancode = "ULP+";
            }
            else if (Convert.ToInt16(ddl_plan_type.SelectedValue) == 3)
            {
                Session["plan_code"] = "LULPS";
                plancode = "LULPS";
            }
            else if (Convert.ToInt16(ddl_plan_type.SelectedValue) == 4)
            {
                Session["plan_code"] = "LULP+";
                plancode = "LULP+";
            }

            else if (Convert.ToInt16(ddl_plan_type.SelectedValue) == 5)
            {
                Session["plan_code"] = "ULPS";
                plancode = "ULPS";
                if (Session["disb_uid"].ToString().ToLower() == "salamaftp")
                {
                    Session["Sal"] = "1";
                }
                else
                {
                    Session["Sal"] = "0";
                }
            }
            else if (Convert.ToInt16(ddl_plan_type.SelectedValue) == 6)
            {
                Session["plan_code"] = "HS";
                plancode = "HS";
            }
            else if (Convert.ToInt16(ddl_plan_type.SelectedValue) == 7)
            {
                Session["plan_code"] = "LLS";
                plancode = "LLS";
            }
            else if (Convert.ToInt16(ddl_plan_type.SelectedValue) == 8)
            {
                Session["plan_code"] = "HSP";
                plancode = "HSP";
            }
            else if (Convert.ToInt16(ddl_plan_type.SelectedValue) == 9)
            {
                Session["plan_code"] = "LLSP";
                plancode = "LLSP";
            }

            try
            {
                // Session["Growth"] = Math.Pow((1 + (Convert.ToDouble(grth.Text) / 100)), (1 / 12)) - 1;
                //Growth = Math.Pow((1 + (Convert.ToDouble(grth.Text.ToString().Trim()) / 100)), (1 / 12)) - 1;
                // Session["term"] = Convert.ToInt16(prem_no.Text);
                // Session["Grw"] = grth.Text;
                Growth = Convert.ToDouble(grth.Text);

                grw = Convert.ToInt16(grth.Text);

            }
            catch
            {

            }






            if (chk_ptd.Checked == true)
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

            if (chk_ci.Checked == true)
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

            if (chk_fib.Checked == true)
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



            if (chk_ad.Checked == true)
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

            if (chk_adb.Checked == true)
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

            if (chk_hcb.Checked == true)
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

            if (chk_woc.Checked == true)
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







                try
                {


                    if (chk_woc2.Checked == true)
                    {
                        //if ((75 - Convert.ToInt32(ag_cust.Text)) < Convert.ToInt32(prem_no.SelectedValue))
                        //{
                        //    txt_woc_term2.Text = (75 - Convert.ToInt32(ag_cust.Text)).ToString();
                        //}
                        //else
                        //{
                        //    txt_woc_term2.Text = Convert.ToInt32(prem_no.SelectedValue).ToString();

                        //}
                        woc_e2 = 1;
                    }

                    else
                    {
                        woc_e2 = 0;
                    }
                    if (chk_ptd2.Checked == true)
                    {
                        //if ((75 - Convert.ToInt32(ag_cust2.Text)) < (100 - Convert.ToInt32(ag_cust.Text)))
                        //{
                        //    txt_ptd_term2.Text = (75 - Convert.ToInt32(ag_cust2.Text)).ToString();
                        //}
                        //else
                        //{
                        //    txt_ptd_term2.Text = (100 - Convert.ToInt32(ag_cust.Text)).ToString(); ;

                        //}

                        ptd2 = 1;
                        v_ptd_sa2 = Convert.ToDouble(ptd_sa2.Text);
                    }

                    else
                    {
                        ptd2 = 0;
                        v_ptd_sa2 = 0;
                    }

                    if (chk_hcb2.Checked == true)
                    {

                        hcb2 = 1;
                        v_hcb_sa2 = Convert.ToDouble(Hcb_sa2.Text);

                        //if ((70 - Convert.ToInt32(ag_cust2.Text)) < (100 - Convert.ToInt32(ag_cust.Text)))
                        //{
                        //    txt_hcb_term2.Text = (70 - Convert.ToInt32(ag_cust2.Text)).ToString();
                        //}
                        //else
                        //{
                        //    txt_hcb_term2.Text = (100 - Convert.ToInt32(ag_cust.Text)).ToString(); ;

                        //}
                    }

                    else
                    {
                        hcb2 = 0;
                        v_hcb_sa2 = 0;
                    }

                    if (chk_ci2.Checked == true)
                    {
                        //  txt_cic_term2.Text = (100 - Convert.ToInt32(ag_cust.Text)).ToString();
                        ci2 = 1;
                        v_ci_sa2 = Convert.ToDouble(ci_sa2.Text); ;
                    }

                    else
                    {
                        ci2 = 0;
                        v_ci_sa2 = 0;

                    }




                    if (chk_adb2.Checked == true)
                    {

                        adb2 = 1;
                        v_adb_sa2 = Convert.ToDouble(adp_sa2.Text);
                        //if ((75 - Convert.ToInt32(ag_cust2.Text)) < (100 - Convert.ToInt32(ag_cust.Text)))
                        //{
                        //    txt_adb_term2.Text = (75 - Convert.ToInt32(ag_cust2.Text)).ToString();
                        //}
                        //else
                        //{
                        //    txt_adb_term2.Text = (100 - Convert.ToInt32(ag_cust.Text)).ToString(); ;

                        //}
                    }

                    else
                    {
                        adb2 = 0;
                        v_adb_sa2 = 0;
                    }

                    if (chk_ad2.Checked == true)
                    {
                        ad2 = 1;
                        v_ad_sa2 = Convert.ToDouble(ad_sa2.Text);
                        //if ((70 - Convert.ToInt32(ag_cust2.Text)) < (100 - Convert.ToInt32(ag_cust.Text)))
                        //{
                        //    txt_ad_term2.Text = (70 - Convert.ToInt32(ag_cust2.Text)).ToString();
                        //}
                        //else
                        //{
                        //    txt_ad_term2.Text = (100 - Convert.ToInt32(ag_cust.Text)).ToString(); ;

                        //}
                    }

                    else
                    {
                        ad2 = 0;
                        v_ad_sa2 = 0;

                    }



                    if (chk_fib2.Checked == true)
                    {
                        fib2 = 1;
                        v_fib_sa2 = Convert.ToDouble(fib_sa2.Text);
                        v_fib_trm2 = Convert.ToInt16(fib_trm2.Text);
                    }
                    else
                    {
                        fib2 = 0;
                        v_fib_sa2 = 0;
                    }

                }
                catch
                {

                }

            }


            if (Session["disb_uid"] == null)
            {
                Response.Redirect("~\\login.aspx");
            }

            try
            {


                //salman
                string cconn1 = ConfigurationManager.ConnectionStrings["Microsoft_Jet_OLEDB"].ConnectionString;
                string cconn = cconn1 + physicalPath3 + " ";

                //string cconn = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + physicalPath3 + " ";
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
                    mycon.Close();
                    prod_mCmmd.Cancel();
                }
                catch
                {

                }

                Session["Resident"] = DropCountry.Text;
            }

            catch
            {

            }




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
                    prod_sqry_4 = "update hyat set disb_uid='" + Session["disb_uid"] + "', lockdata= 1,BirthCountry='" + DropBirth.Text + "',BirthCountry2='" + DropBirth2.Text + "', Nationality='" + DropNationality.Text + "',Holder_Name='" + name + "',bdate='" + sdate.ToString("MM/dd/yyyy") + "'," +
                                     " age=" + age + ",Gender=" + gender + ",plan_code='" + plancode + "',Frequency=" + frequency + ",Grw=" + grw + ",term=" + term + ", plan_id=" + ddl_plan_type.SelectedValue + "," +
                                     " smoker=" + smoker + ",sa=" + sa_val + ",Growth=" + Growth + ",v_ad_sa=" + v_ad_sa + ",v_fib_cont=" + v_fib_cont + ",v_adb_sa=" + v_adb_sa + ",v_ptd_sa=" + v_ptd_sa + ",v_hcb_sa=" + v_hcb_sa + "," +
                                     " v_ci_sa=" + v_ci_sa + ",V_Currency='" + currency + "',v_fib_trm=" + v_fib_trm + ",woc_e=" + woc_e + ",fib=" + fib + ",ci=" + ci + ",ptd=" + ptd + ",hcb=" + Hcb + ",adb=" + adb + ",ad=" + ad + "," +
                                     " smoker2=" + smoker2 + ",sa2=" + sa_val2 + ",v_ad_sa2=" + v_ad_sa2 + ",v_fib_cont2=" + v_fib_sa2 + ",v_adb_sa2=" + v_adb_sa2 + ",v_ptd_sa2=" + v_ptd_sa2 + ",v_hcb_sa2=" + v_hcb_sa2 + "," +
                                     " v_ci_sa2=" + v_ci_sa2 + ",v_fib_trm2=" + v_fib_trm2 + ",woc_e2=" + woc_e2 + ",fib2=" + fib2 + ",ci2=" + ci2 + ",ptd2=" + ptd2 + ",hcb2=" + hcb2 + ",adb2=" + adb2 + ",ad2=" + ad2 + "," +
                                     "  Nationality2='" + dropNationality2.Text + "',age2=" + age2 + ",Gender2=" + gender2 + ",Holder_Name2='" + name2 + "',bdate2='" + sdate2.ToString("MM/dd/yyyy") + "'," +
                                     " myMaxPrem=0,myMinPrem=0,joint_life=" + joint_life + ",username='" + Session["UEmail"] + "',MobileNo='" + txtmobile.Text.ToString().Replace("'", "") + "' ,cterm='" + term + "'   where ill_id=" + Convert.ToInt32(lblplanid.Text) + "";

                }
                else
                {
                    prod_sqry_4 = "update hyat set disb_uid='" + Session["disb_uid"] + "', lockdata= 1,BirthCountry='" + DropBirth.Text + "',BirthCountry2='" + DropBirth2.Text + "', Nationality='" + DropNationality.Text + "',Holder_Name='" + name + "',bdate='" + sdate.ToString("MM/dd/yyyy") + "'," +
                                     " age=" + age + ",Gender=" + gender + ",plan_code='" + plancode + "',Frequency=" + frequency + ",Grw=" + grw + ",term=" + term + ", plan_id=" + ddl_plan_type.SelectedValue + "," +
                                     " smoker=" + smoker + ",sa=" + sa_val + ",Growth=" + Growth + ",v_ad_sa=" + v_ad_sa + ",v_fib_cont=" + v_fib_cont + ",v_adb_sa=" + v_adb_sa + ",v_ptd_sa=" + v_ptd_sa + ",v_hcb_sa=" + v_hcb_sa + "," +
                                     " v_ci_sa=" + v_ci_sa + ",V_Currency='" + currency + "',v_fib_trm=" + v_fib_trm + ",woc_e=" + woc_e + ",fib=" + fib + ",ci=" + ci + ",ptd=" + ptd + ",hcb=" + Hcb + ",adb=" + adb + ",ad=" + ad + "," +
                                     " smoker2=" + smoker2 + ",sa2=" + sa_val2 + ",v_ad_sa2=" + v_ad_sa2 + ",v_fib_cont2=" + v_fib_sa2 + ",v_adb_sa2=" + v_adb_sa2 + ",v_ptd_sa2=" + v_ptd_sa2 + ",v_hcb_sa2=" + v_hcb_sa2 + "," +
                                     " v_ci_sa2=" + v_ci_sa2 + ",v_fib_trm2=" + v_fib_trm2 + ",woc_e2=" + woc_e2 + ",fib2=" + fib2 + ",ci2=" + ci2 + ",ptd2=" + ptd2 + ",hcb2=" + hcb2 + ",adb2=" + adb2 + ",ad2=" + ad2 + "," +
                                     "  Nationality2='" + dropNationality2.Text + "',age2=" + age2 + ",Gender2=" + gender2 + ",Holder_Name2='" + name2 + "'," +
                                     " myMaxPrem=0,myMinPrem=0,joint_life=" + joint_life + ",username='" + Session["UEmail"] + "',MobileNo='" + txtmobile.Text.ToString().Replace("'", "") + "' ,cterm='" + term + "'  where ill_id=" + Convert.ToInt32(lblplanid.Text) + "";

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
                if ((Convert.ToInt32(ag_cust2.Text) < 18) || (Convert.ToInt32(ag_cust2.Text) > 64))
                {
                    btn_generate.Enabled = false;
                }

                else if ((Convert.ToInt32(ag_cust.Text) < 18) || (Convert.ToInt32(ag_cust.Text) > 64))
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

                if ((Convert.ToInt32(ag_cust.Text) < 18) || (Convert.ToInt32(ag_cust.Text) > 64))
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

    protected void chk_ptd_CheckedChanged(object sender, EventArgs e)
    {
        Label2.Visible = false;
        Label2.Text = "";
        try
        {
            if (ag_cust.Text != "")
            {

            }
            else
            {
                Label2.Text = "Sorry, your age is not valid";
                Label2.Visible = true;
                chk_ptd.Checked = false;
                return;
            }
        }
        catch
        {
            Label2.Text = "Sorry, your age is not valid";
            Label2.Visible = true;
            chk_ptd.Checked = false;
            return;
        }


        try
        {

            if (!string.IsNullOrEmpty(ag_cust.Text))
            {

                if ((chk_ptd.Checked == true) && ((Convert.ToInt32(ag_cust.Text) < 18) || (Convert.ToInt32(ag_cust.Text)) > 64))
                {
                    Label2.Text = "Sorry, your age is not applicable for this benefit.";
                    Label2.Visible = true;
                    chk_ptd.Checked = false;
                    ptd_sa.Text = "";
                    ptd_sa.Visible = false;
                    txt_ptd_term.Text = "";
                    txt_tpd_min_amt.Text = "";
                    txt_tpd_max_amt.Text = "";
                    return;
                }
                else
                {
                    if (chk_ptd.Checked == true)
                    {
                        ptd_sa.Visible = true;

                        if (l_currency.Text == "USD")
                        {
                            ptd_sa.Text = "15000";
                            txt_tpd_min_amt.Text = "15000";

                            if (Convert.ToDouble(sa.Text) > 2043040)
                            {
                                txt_tpd_max_amt.Text = "2043040";
                            }
                            else
                            {
                                txt_tpd_max_amt.Text = sa.Text;
                            }


                        }

                        else
                        {
                            ptd_sa.Text = "50000";
                            txt_tpd_min_amt.Text = "50000";

                            if (Convert.ToDouble(sa.Text) > 7500000)
                            {
                                txt_tpd_max_amt.Text = "7500000";
                            }
                            else
                            {
                                txt_tpd_max_amt.Text = sa.Text;
                            }

                        }


                        txt_ptd_term.Text = (75 - Convert.ToInt32(ag_cust.Text)).ToString();
                        ptd_sa.Focus();
                    }

                    else
                    {

                        //   v_ptd_sa = 0;

                        ptd_sa.Text = "";
                        ptd_sa.Visible = false;
                        txt_ptd_term.Text = "";
                        txt_tpd_min_amt.Text = "";
                        txt_tpd_max_amt.Text = "";

                    }


                }

                try
                {

                    if (chk_ptd.Checked == true)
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
                catch
                {

                }



            }

            else
            {
                Label2.Text = "Sorry, your age is not applicable for this benefit.";
                Label2.Visible = true;
                chk_ptd.Checked = false;
            }
        }
        catch
        {

        }



        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.ptd_sa);

    }
    protected void chk_ptd2_CheckedChanged(object sender, EventArgs e)
    {
        Label2.Visible = false;
        Label2.Text = "";
        try
        {
            if (ag_cust2.Text != "")
            {

            }
            else
            {
                Label2.Text = "Sorry, your age is not valid";
                Label2.Visible = true;
                chk_ptd2.Checked = false;
                return;
            }
        }
        catch
        {
            Label2.Text = "Sorry, your age is not valid";
            Label2.Visible = true;
            chk_ptd2.Checked = false;
            return;
        }
        try
        {

            if (chk_ptd2.Checked == true)
            {
                if (!string.IsNullOrEmpty(ag_cust.Text))
                {
                }
                else
                {
                    Label2.Text = "Sorry, your age is not applicable for this benefit.";
                    Label2.Visible = true;
                    chk_ptd2.Checked = false;
                    ptd_sa2.Text = "";
                    ptd_sa2.Visible = false;
                    txt_ptd_term2.Text = "";
                    txt_tpd_min_amt2.Text = "";
                    txt_tpd_max_amt2.Text = "";
                    return;
                }

                if (!string.IsNullOrEmpty(ag_cust2.Text))
                {
                }
                else
                {
                    Label2.Text = "Sorry, your age is not applicable for this benefit.";
                    Label2.Visible = true;
                    chk_ptd2.Checked = false;
                }

            }

            else
            {
                //  v_ptd_sa2 = 0;

                ptd_sa2.Text = "";
                ptd_sa2.Visible = false;
                txt_ptd_term2.Text = "";
                txt_tpd_min_amt2.Text = "";
                txt_tpd_max_amt2.Text = "";

            }


        }
        catch
        {

        }
        try
        {
            if (!string.IsNullOrEmpty(ag_cust2.Text))
            {

                if ((chk_ptd2.Checked == true) && (Convert.ToInt32(ag_cust2.Text) < 18) || (Convert.ToInt32(ag_cust2.Text) > 64))
                {
                    Label2.Text = "Sorry, your age is not applicable for this benefit.";
                    Label2.Visible = true;
                    chk_ptd2.Checked = false;
                    ptd_sa2.Text = "";
                    ptd_sa2.Visible = false;
                    txt_ptd_term2.Text = "";
                    txt_tpd_min_amt2.Text = "";
                    txt_tpd_max_amt2.Text = "";
                    return;
                }
                else
                {
                    if (chk_ptd2.Checked == true)
                    {
                        ptd_sa2.Visible = true;

                        if (l_currency.Text == "USD")
                        {
                            ptd_sa2.Text = "15,000";
                            txt_tpd_min_amt2.Text = "15,000";

                            if (Convert.ToDouble(sa2.Text) > 2043040)
                            {
                                txt_tpd_max_amt2.Text = "2043040";
                            }
                            else
                            {
                                txt_tpd_max_amt2.Text = sa2.Text;
                            }


                        }

                        else
                        {
                            ptd_sa2.Text = "50000";
                            txt_tpd_min_amt2.Text = "50,000";

                            if (Convert.ToDouble(sa2.Text) > 7500000)
                            {
                                txt_tpd_max_amt2.Text = "750,0000";
                            }
                            else
                            {
                                txt_tpd_max_amt2.Text = sa2.Text;
                            }

                        }






                        if ((!string.IsNullOrEmpty(ag_cust.Text)) && (!string.IsNullOrEmpty(ag_cust2.Text)))
                        {

                            if ((75 - Convert.ToDouble(ag_cust2.Text)) < (100 - Convert.ToDouble(ag_cust.Text)))
                            {
                                txt_ptd_term2.Text = (75 - Convert.ToDouble(ag_cust2.Text)).ToString();

                            }
                            else
                            {
                                txt_ptd_term2.Text = (100 - Convert.ToDouble(ag_cust.Text)).ToString();

                            }

                        }


                        ptd_sa2.Focus();
                    }

                    else
                    {

                        //  v_ptd_sa2 = 0;

                        ptd_sa2.Text = "";
                        ptd_sa2.Visible = false;
                        txt_ptd_term2.Text = "";
                        txt_tpd_min_amt2.Text = "";
                        txt_tpd_max_amt2.Text = "";

                    }


                }

                try
                {

                    if (chk_ptd2.Checked == true)
                    {
                        if (Convert.ToDouble(ptd_sa2.Text) > 0)
                        {
                            ptd_sa2.Text = Convert.ToDouble(Convert.ToDouble(ptd_sa2.Text.Replace(",", string.Empty))).ToString("#,##0");
                        }

                        if (Convert.ToDouble(txt_tpd_min_amt2.Text) > 0)
                        {
                            txt_tpd_min_amt2.Text = Convert.ToDouble(Convert.ToDouble(txt_tpd_min_amt2.Text.Replace(",", string.Empty))).ToString("#,##0");
                        }
                        if (Convert.ToDouble(txt_tpd_max_amt2.Text) > 0)
                        {
                            txt_tpd_max_amt2.Text = Convert.ToDouble(Convert.ToDouble(txt_tpd_max_amt2.Text.Replace(",", string.Empty))).ToString("#,##0");
                        }

                    }

                }
                catch (Exception ex)
                {
                    throw ex;
                }


            }
            else
            {
                Label2.Text = "Sorry, your age is not applicable for this benefit.";
                Label2.Visible = true;
                chk_ptd2.Checked = false;
            }
        }
        catch
        {

        }



        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.ptd_sa2);

    }



    public void calculate_term()
    {
        try
        {
            if ((Convert.ToInt16(ddl_plan_type.SelectedValue) == 8) || (Convert.ToInt16(ddl_plan_type.SelectedValue) == 9))
            {
                try
                {
                    prem_no.Items.Clear();
                    int sterm, eterm;

                    eterm = 20;
                    //Payment Term or Plan term value set to 12 on 20 Jan 2025 by Salman
                    sterm = 12; //10
                    int i = 0;
                    if ((Convert.ToInt32(ag_cust.Text) >= 18) && (Convert.ToInt32(ag_cust.Text) <= 64))
                    {
                        //for (i = 10; i <= eterm; i++)
                        for (i = 12; i <= eterm; i++)
                        {
                            prem_no.Items.Add(i.ToString());
                        }
                    }
                    else
                    {
                        prem_no.Items.Add(sterm.ToString());
                    }

                }


                catch (Exception ex)
                {

                }
            }

            else
            {
                try
                {
                    prem_no.Items.Clear();
                    int sterm, eterm;

                    eterm = 20;

                    sterm = 7;
                    int i = 0;
                    if ((Convert.ToInt32(ag_cust.Text) >= 18) && (Convert.ToInt32(ag_cust.Text) <= 64))
                    {
                        for (i = 7; i <= eterm; i++)
                        {
                            prem_no.Items.Add(i.ToString());
                        }
                    }
                    else
                    {
                        prem_no.Items.Add(sterm.ToString());
                    }

                }


                catch (Exception ex)
                {

                }
            }
        }
        catch
        {
            // salman 26 jan 2023
            string Bankname = Session["disb_uid"].ToString().ToUpper();
            string Sql_conn = ConfigurationManager.ConnectionStrings["web_illustrateConnectionString"].ConnectionString;

            SqlConnection myConnection = new SqlConnection();
            SqlCommand myCommand;
            SqlDataReader dr12;
            String sqlquery;

            //salman 24 Jan 2023
            try
            {

                myConnection = new SqlConnection(Sql_conn);
                if (myConnection.State == ConnectionState.Open)
                {
                    myConnection.Close();
                }
                myConnection.Open();
                sqlquery = "select BRS_NARRATION from BUSINESS_RULE_SETUP where BRS_DESC = 'Hyat Secure Plus Minimum Contribution Term' And AccountCode ='" + Session["disb_uid"].ToString().ToLower() + "'";
                myCommand = new SqlCommand(sqlquery, myConnection);
                dr12 = myCommand.ExecuteReader();
                dr12.Read();
                //string Contribution_term = dr12[0].ToString();

                prem_no.Items.Clear();
                int sterm, eterm;

                eterm = 20;

                if (dr12.HasRows == true)
                {
                    int i = 0;
                    if ((Convert.ToInt32(ag_cust.Text) >= 18) && (Convert.ToInt32(ag_cust.Text) <= 64))
                    {
                        sterm = Convert.ToInt32(dr12[0]);
                        for (i = sterm; i <= eterm; i++)
                        {
                            prem_no.Items.Add(i.ToString());
                        }
                    }
                    else
                    {
                        sterm = Convert.ToInt32(dr12[0]);
                        prem_no.Items.Add(sterm.ToString());
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            if (dr12.HasRows == false)
            {
                dr12.Close();
                myCommand.Cancel();
                myConnection.Close();
                try
                {

                    myConnection = new SqlConnection(Sql_conn);
                    if (myConnection.State == ConnectionState.Open)
                    {
                        myConnection.Close();
                    }
                    myConnection.Open();
                    sqlquery = "select BRS_NARRATION from BUSINESS_RULE_SETUP where BRS_DESC = 'Hyat Secure Plus Minimum Contribution Term' And AccountCode = 'ALL'";
                    myCommand = new SqlCommand(sqlquery, myConnection);
                    dr12 = myCommand.ExecuteReader();
                    dr12.Read();

                    prem_no.Items.Clear();
                    int sterm, eterm;

                    eterm = 20;
                    sterm = Convert.ToInt32(dr12[0]);

                    int i = 0;
                    if ((Convert.ToInt32(ag_cust.Text) >= 18) && (Convert.ToInt32(ag_cust.Text) <= 64))
                    {
                        for (i = sterm; i <= eterm; i++)
                        {
                            prem_no.Items.Add(i.ToString());
                        }
                    }
                    else
                    {
                        prem_no.Items.Add(sterm.ToString());
                    }

                    dr12.Close();
                    myCommand.Cancel();
                    myConnection.Close();
                }
                catch (Exception)
                {
                    throw;
                }

            }
            dr12.Close();
            myCommand.Cancel();
            myConnection.Close();

            //try
            //{
            //    prem_no.Items.Clear();
            //    int sterm, eterm;

            //    eterm = 20;

            //    sterm = 7;
            //    int i = 0;
            //    if ((Convert.ToInt32(ag_cust.Text) >= 18) && (Convert.ToInt32(ag_cust.Text) <= 74))
            //    {
            //        for (i = 7; i <= eterm; i++)
            //        {
            //            prem_no.Items.Add(i.ToString());
            //        }
            //    }
            //    else
            //    {
            //        prem_no.Items.Add(sterm.ToString());
            //    }

            //}


            //catch (Exception ex)
            //{

            //}
        }







    }


    //public void calculate_term()
    //{

    //    try
    //    {
    //        prem_no.Items.Clear();
    //        int sterm, eterm;
    //        //eterm = 99 - Convert.ToInt32(ag_cust.Text);
    //        eterm = 20;

    //        sterm = 7;
    //        int i = 0;
    //        if ((Convert.ToInt32(ag_cust.Text) >= 18) && (Convert.ToInt32(ag_cust.Text) <= 74))
    //        {
    //            for (i = 7; i <= eterm; i++)
    //            {
    //                prem_no.Items.Add(i.ToString());
    //            }
    //        }
    //        else
    //        {
    //            prem_no.Items.Add(sterm.ToString());
    //        }

    //    }


    //    catch (Exception ex)
    //    {

    //    }


    //}


    protected void chk_adb2_CheckedChanged(object sender, EventArgs e)
    {
        Label2.Visible = false;
        Label2.Text = "";
        try
        {
            if (ag_cust2.Text != "")
            {

            }
            else
            {
                Label2.Text = "Sorry, your age is not valid";
                Label2.Visible = true;
                chk_adb2.Checked = false;
                return;
            }
        }
        catch
        {
            Label2.Text = "Sorry, your age is not valid";
            Label2.Visible = true;
            chk_ad2.Checked = false;
            return;
        }


        try
        {
            if (chk_adb2.Checked == true)
            {



                if ((!string.IsNullOrEmpty(ag_cust.Text)) && (!string.IsNullOrEmpty(ag_cust2.Text)))
                {
                    if ((Convert.ToInt32(ag_cust2.Text) < 18) || (Convert.ToInt32(ag_cust2.Text) > 64))
                    {
                        Label2.Text = "Sorry, your age is not applicable for this benefit.";
                        Label2.Visible = true;
                        chk_adb2.Checked = false;
                        adp_sa2.Text = "";
                        txt_adb_max_amt2.Text = "";
                        txt_adb_min_amt2.Text = "";
                        txt_adb_term2.Text = "";
                        return;
                    }

                    else
                    {

                        adp_sa2.Visible = true;
                        if (l_currency.Text == "USD")
                        {
                            adp_sa2.Text = "15,000";
                            txt_adb_min_amt2.Text = "15,000";


                            if (Convert.ToDouble(sa2.Text) > 1634432)
                            {
                                txt_adb_max_amt2.Text = "1,634,432";
                            }
                            else
                            {
                                txt_adb_max_amt2.Text = sa2.Text;
                            }
                        }

                        else
                        {
                            adp_sa2.Text = "50,000";
                            txt_adb_min_amt2.Text = "50,000";



                            if (Convert.ToDouble(sa2.Text) > 6000000)
                            {
                                txt_adb_max_amt2.Text = "6,000,000";
                            }
                            else
                            {
                                txt_adb_max_amt2.Text = sa2.Text;
                            }
                        }


                        adp_sa2.Focus();

                        if ((75 - Convert.ToInt32(ag_cust2.Text)) < (100 - Convert.ToInt32(ag_cust.Text)))
                        {
                            txt_adb_term2.Text = (75 - Convert.ToInt32(ag_cust2.Text)).ToString();
                        }

                        else
                        {
                            txt_adb_term2.Text = (100 - Convert.ToInt32(ag_cust.Text)).ToString();
                        }


                        if (Convert.ToDouble(adp_sa2.Text) > 0)
                        {
                            adp_sa2.Text = Convert.ToDouble(Convert.ToDouble(adp_sa2.Text.Replace(",", string.Empty))).ToString("#,##0");
                        }

                        if (Convert.ToDouble(txt_adb_min_amt2.Text) > 0)
                        {
                            txt_adb_min_amt2.Text = Convert.ToDouble(Convert.ToDouble(txt_adb_min_amt2.Text.Replace(",", string.Empty))).ToString("#,##0");
                        }
                        if (Convert.ToDouble(txt_adb_max_amt2.Text) > 0)
                        {
                            txt_adb_max_amt2.Text = Convert.ToDouble(Convert.ToDouble(txt_adb_max_amt2.Text.Replace(",", string.Empty))).ToString("#,##0");
                        }

                    }


                }
                else
                {
                    Label2.Text = "Sorry, your age is not applicable for this benefit.";
                    Label2.Visible = true;
                    chk_adb2.Checked = false;
                }
            }

            else
            {

                //v_ad_sa2 = 0;
                adp_sa2.Text = "";
                txt_adb_max_amt2.Text = "";
                txt_adb_min_amt2.Text = "";
                txt_adb_term2.Text = "";
                adp_sa2.Visible = false;
                chk_adb2.Checked = false;

            }

        }
        catch
        {

        }
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.adp_sa2);
    }
    protected void chk_ad2_CheckedChanged(object sender, EventArgs e)
    {
        Label2.Visible = false;
        Label2.Text = "";
        try
        {
            if (ag_cust2.Text != "")
            {

            }
            else
            {
                Label2.Text = "Sorry, your age is not valid";
                Label2.Visible = true;
                chk_ad2.Checked = false;
                return;
            }
        }
        catch
        {
            Label2.Text = "Sorry, your age is not valid";
            Label2.Visible = true;
            chk_ad2.Checked = false;
            return;
        }


        try
        {
            if (chk_ad2.Checked == true)
            {
                if ((!string.IsNullOrEmpty(ag_cust.Text)) && (!string.IsNullOrEmpty(ag_cust2.Text)))
                {
                    if ((Convert.ToInt32(ag_cust2.Text) < 18) || (Convert.ToInt32(ag_cust2.Text) > 64))
                    {
                        Label2.Text = "Sorry, your age is not applicable for this benefit.";
                        Label2.Visible = true;
                        chk_ad2.Checked = false;
                        ad_sa2.Text = "";
                        txt_ad_max_amt2.Text = "";
                        txt_ad_min_amt2.Text = "";
                        txt_ad_term2.Text = "";
                        ad_sa2.Visible = false;
                        chk_ad2.Checked = false;
                        return;
                    }

                    else
                    {

                        ad_sa2.Visible = true;
                        if (l_currency.Text == "USD")
                        {
                            ad_sa2.Text = "15,000";
                            txt_ad_min_amt2.Text = "15,000";


                            if (Convert.ToDouble(sa2.Text) > 1634432)
                            {
                                txt_ad_max_amt2.Text = "1,634,432";
                            }
                            else
                            {
                                txt_ad_max_amt2.Text = sa2.Text;
                            }
                        }

                        else
                        {
                            ad_sa2.Text = "50,000";
                            txt_ad_min_amt2.Text = "50,000";



                            if (Convert.ToDouble(sa2.Text) > 6000000)
                            {
                                txt_ad_max_amt2.Text = "6,000,000";
                            }
                            else
                            {
                                txt_ad_max_amt2.Text = sa2.Text;
                            }
                        }


                        ad_sa2.Focus();

                        if ((70 - Convert.ToInt32(ag_cust2.Text)) < (100 - Convert.ToInt32(ag_cust.Text)))
                        {
                            txt_ad_term2.Text = (70 - Convert.ToInt32(ag_cust2.Text)).ToString();
                        }

                        else
                        {
                            txt_ad_term2.Text = (100 - Convert.ToInt32(ag_cust.Text)).ToString();
                        }


                        if (Convert.ToDouble(ad_sa2.Text) > 0)
                        {
                            ad_sa2.Text = Convert.ToDouble(Convert.ToDouble(ad_sa2.Text.Replace(",", string.Empty))).ToString("#,##0");
                        }

                        if (Convert.ToDouble(txt_ad_min_amt2.Text) > 0)
                        {
                            txt_ad_min_amt2.Text = Convert.ToDouble(Convert.ToDouble(txt_ad_min_amt2.Text.Replace(",", string.Empty))).ToString("#,##0");
                        }
                        if (Convert.ToDouble(txt_ad_max_amt2.Text) > 0)
                        {
                            txt_ad_max_amt2.Text = Convert.ToDouble(Convert.ToDouble(txt_ad_max_amt2.Text.Replace(",", string.Empty))).ToString("#,##0");
                        }

                    }


                }
                else
                {
                    Label2.Text = "Sorry, your age is not applicable for this benefit.";
                    Label2.Visible = true;
                    chk_ad2.Checked = false;
                }
            }

            else
            {

                //v_ad_sa2 = 0;
                ad_sa2.Text = "";
                txt_ad_max_amt2.Text = "";
                txt_ad_min_amt2.Text = "";
                txt_ad_term2.Text = "";
                ad_sa2.Visible = false;
                chk_ad2.Checked = false;

            }

        }
        catch
        {

        }
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.ad_sa2);
    }
    protected void chk_fib2_CheckedChanged(object sender, EventArgs e)
    {
        Label2.Visible = false;
        Label2.Text = "";
        try
        {
            if (ag_cust2.Text != "")
            {

            }
            else
            {
                Label2.Text = "Sorry, your age is not valid";
                Label2.Visible = true;
                chk_fib2.Checked = false;
                return;
            }
        }
        catch
        {
            Label2.Text = "Sorry, your age is not valid";
            Label2.Visible = true;
            chk_fib2.Checked = false;
            return;
        }


        try
        {
            if (chk_fib2.Checked == true)
            {
                if ((!string.IsNullOrEmpty(ag_cust.Text)) && (!string.IsNullOrEmpty(ag_cust2.Text)))
                {
                    fib_sa2.Visible = true;
                    fib_trm2.Visible = true;
                    fib_trm2.Items.Clear();
                    txt_fib_max_amt2.Text = sa2.Text;
                    if (l_currency.Text == "USD")
                    {
                        txt_fib_min_amt2.Text = "300";
                        fib_sa2.Text = "300";
                    }
                    else
                    {
                        txt_fib_min_amt2.Text = "1000";
                        fib_sa2.Text = "1000";
                    }

                    fib_sa2.Focus();
                    fib_trm2.Enabled = true;
                    fib_trm2.Items.Clear();

                    if (Convert.ToInt32(ag_cust.Text) > 60)
                    {
                        for (int i = 1; i < (100 - Convert.ToInt32(ag_cust.Text)); i++)
                        {
                            fib_trm2.Items.Add(i.ToString());
                        }
                    }
                    else
                    {
                        for (int i = 1; i <= 40; i++)
                        {
                            fib_trm2.Items.Add(i.ToString());
                        }

                    }
                    fib_trm2.SelectedValue = "1";

                }
                else
                {
                    Label2.Text = "Sorry, your age is not applicable for this benefit.";
                    Label2.Visible = true;
                    chk_fib2.Checked = false;
                }
            }
            else
            {

                fib_sa2.Text = "";
                fib_sa2.Visible = false;
                fib_trm2.Visible = false;
                fib_trm2.Enabled = false;
                txt_fib_min_amt2.Text = "";
                txt_fib_max_amt2.Text = "";


            }



        }
        catch
        {

        }
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.fib_sa2);
    }


    protected void txt_sum_covered_TextChanged(object sender, EventArgs e)
    {



        try
        {
            chk_ad.Checked = false;
            chk_adb.Checked = false;
            chk_fib.Checked = false;
            chk_ci.Checked = false;
            chk_hcb.Checked = false;
            chk_woc.Checked = false;
            chk_ptd.Checked = false;
            Hcb_sa.Items.Clear();

            ptd_sa.Text = "";
            ptd_sa.Visible = false;

            txt_tpd_min_amt.Text = "";
            txt_tpd_max_amt.Text = "";
            Hcb_sa.Enabled = false;
            txt_ptd_term.Text = "";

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

            adp_sa.Text = "";
            txt_adb_min_amt.Text = "";
            txt_adb_max_amt.Text = "";
            adp_sa.Visible = false;

            ad_sa.Text = "";
            txt_ad_max_amt.Text = "";
            txt_ad_min_amt.Text = "";
            ad_sa.Visible = false;
            fib_trm.Enabled = false;
            fib_sa.Text = "";
            txt_fib_min_amt.Text = "";
            txt_fib_max_amt.Text = "";
            fib_sa.Visible = false;
            txt_ad_term.Text = "";
            txt_adb_term.Text = "";
            fib_trm.Visible = false;
        }
        catch
        {

        }

        try
        {
            if ((!string.IsNullOrEmpty(sa.Text)))
            {
                if (((Convert.ToDouble(sa.Text)) < 100000) && (l_currency.Text == "USD"))
                {
                    sa.Text = "100,000";
                    sa.Focus();
                }
                else if (((Convert.ToDouble(sa.Text)) < 350000) && (l_currency.Text == "AED"))
                {
                    sa.Text = "350,000";
                    sa.Focus();
                }

                else
                {
                    sa.Text = Convert.ToDouble(Convert.ToDouble(sa.Text.Replace(",", string.Empty))).ToString("#,##0");

                }
            }

            else

            {


                if (l_currency.Text == "USD")
                {
                    sa.Text = "100,000";
                    sa.Focus();
                }
                else
                {
                    sa.Text = "350,000";
                    sa.Focus();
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





        }
        catch
        {

        }

        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.sa);

    }
    protected void ptd_sa2_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if ((!string.IsNullOrEmpty(ptd_sa2.Text)))
            {

                if (Convert.ToDouble(ptd_sa2.Text) < Convert.ToDouble(txt_tpd_min_amt2.Text))
                {
                    ptd_sa2.Text = txt_tpd_min_amt2.Text;
                }
                else if (Convert.ToDouble(ptd_sa2.Text) > Convert.ToDouble(txt_tpd_max_amt2.Text))
                {
                    ptd_sa2.Text = txt_tpd_max_amt2.Text;
                }

            }

            else
            {
                ptd_sa2.Text = txt_tpd_min_amt2.Text;
            }

            ptd_sa2.Text = Convert.ToDouble(Convert.ToDouble(ptd_sa2.Text.Replace(",", string.Empty))).ToString("#,##0");

        }
        catch
        {
            ptd_sa2.Text = txt_tpd_min_amt2.Text;
        }
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.ptd_sa2);

    }
    protected void ptd_sa_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if ((!string.IsNullOrEmpty(ptd_sa.Text)))
            {

                if (Convert.ToDouble(ptd_sa.Text) < Convert.ToDouble(txt_tpd_min_amt.Text))
                {
                    ptd_sa.Text = txt_tpd_min_amt.Text;
                }
                else if (Convert.ToDouble(ptd_sa.Text) > Convert.ToDouble(txt_tpd_max_amt.Text))
                {
                    ptd_sa.Text = txt_tpd_max_amt.Text;
                }

            }

            else
            {
                ptd_sa.Text = txt_tpd_min_amt.Text;
            }

            ptd_sa.Text = Convert.ToDouble(Convert.ToDouble(ptd_sa.Text.Replace(",", string.Empty))).ToString("#,##0");

        }
        catch
        {
            ptd_sa.Text = txt_tpd_min_amt.Text;
        }
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.ptd_sa);
    }
    protected void Hcb_sa2_SelectedIndexChanged(object sender, EventArgs e)
    {
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.Hcb_sa2);
    }

    protected void ci_sa_TextChanged(object sender, EventArgs e)
    {
        Label2.Visible = false;
        Label2.Text = "";




        try
        {
            if ((!string.IsNullOrEmpty(ci_sa.Text)))
            {

                if (Convert.ToDouble(ci_sa.Text) < Convert.ToDouble(txt_cic_min_amt.Text))
                {
                    ci_sa.Text = txt_cic_min_amt.Text;
                }
                else if (Convert.ToDouble(ci_sa.Text) > Convert.ToDouble(txt_cic_max_amt.Text))
                {
                    ci_sa.Text = txt_cic_max_amt.Text;
                }

            }

            else
            {
                ci_sa.Text = txt_cic_min_amt.Text;
            }

            ci_sa.Text = Convert.ToDouble(Convert.ToDouble(ci_sa.Text.Replace(",", string.Empty))).ToString("#,##0");

        }
        catch
        {
            ci_sa.Text = txt_cic_min_amt.Text;
        }
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.ci_sa);
    }

    protected void ci_sa2_TextChanged(object sender, EventArgs e)
    {
        Label2.Visible = false;
        Label2.Text = "";
        try
        {
            if ((!string.IsNullOrEmpty(ci_sa2.Text)))
            {

                if (Convert.ToDouble(ci_sa2.Text) < Convert.ToDouble(txt_cic_min_amt2.Text))
                {
                    ci_sa2.Text = txt_cic_min_amt2.Text;
                }
                else if (Convert.ToDouble(ci_sa2.Text) > Convert.ToDouble(txt_cic_max_amt2.Text))
                {
                    ci_sa2.Text = txt_cic_max_amt2.Text;
                }

            }

            else
            {
                ci_sa2.Text = txt_cic_min_amt2.Text;
            }

            ci_sa2.Text = Convert.ToDouble(Convert.ToDouble(ci_sa2.Text.Replace(",", string.Empty))).ToString("#,##0");

        }
        catch
        {
            ci_sa2.Text = txt_cic_min_amt2.Text;
        }
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.ci_sa2);
    }
    protected void txt_woc_ben_amt_TextChanged(object sender, EventArgs e)
    {

    }
    protected void adp_sa_TextChanged(object sender, EventArgs e)
    {

        try
        {
            if ((!string.IsNullOrEmpty(adp_sa.Text)))
            {

                if (Convert.ToDouble(adp_sa.Text) < Convert.ToDouble(txt_adb_min_amt.Text))
                {
                    adp_sa.Text = txt_adb_min_amt.Text;
                }
                else if (Convert.ToDouble(adp_sa.Text) > Convert.ToDouble(txt_adb_max_amt.Text))
                {
                    adp_sa.Text = txt_adb_max_amt.Text;
                }

            }

            else
            {
                adp_sa.Text = txt_adb_min_amt.Text;
            }

            adp_sa.Text = Convert.ToDouble(Convert.ToDouble(adp_sa.Text.Replace(",", string.Empty))).ToString("#,##0");

        }
        catch
        {
            adp_sa.Text = txt_adb_min_amt.Text;
        }
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.adp_sa);

    }


    protected void adp_sa2_TextChanged(object sender, EventArgs e)
    {

        try
        {
            if ((!string.IsNullOrEmpty(adp_sa2.Text)))
            {

                if (Convert.ToDouble(adp_sa2.Text) < Convert.ToDouble(txt_adb_min_amt2.Text))
                {
                    adp_sa2.Text = txt_adb_min_amt2.Text;
                }
                else if (Convert.ToDouble(adp_sa2.Text) > Convert.ToDouble(txt_adb_max_amt2.Text))
                {
                    adp_sa2.Text = txt_adb_max_amt2.Text;
                }

            }

            else
            {
                adp_sa2.Text = txt_adb_min_amt2.Text;
            }

            adp_sa2.Text = Convert.ToDouble(Convert.ToDouble(adp_sa2.Text.Replace(",", string.Empty))).ToString("#,##0");

        }
        catch
        {
            adp_sa2.Text = txt_adb_min_amt2.Text;
        }
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.adp_sa2);

    }
    protected void ad_sa_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if ((!string.IsNullOrEmpty(ad_sa.Text)))
            {

                if (Convert.ToDouble(ad_sa.Text) < Convert.ToDouble(txt_ad_min_amt.Text))
                {
                    ad_sa.Text = txt_ad_min_amt.Text;
                }
                else if (Convert.ToDouble(ad_sa.Text) > Convert.ToDouble(txt_ad_max_amt.Text))
                {
                    ad_sa.Text = txt_ad_max_amt.Text;
                }

            }

            else
            {
                ad_sa.Text = txt_ad_min_amt.Text;
            }

            ad_sa.Text = Convert.ToDouble(Convert.ToDouble(ad_sa.Text.Replace(",", string.Empty))).ToString("#,##0");

        }
        catch
        {
            ad_sa.Text = txt_ad_min_amt.Text;
        }
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.ad_sa);

    }

    protected void ad_sa2_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if ((!string.IsNullOrEmpty(ad_sa2.Text)))
            {

                if (Convert.ToDouble(ad_sa2.Text) < Convert.ToDouble(txt_ad_min_amt2.Text))
                {
                    ad_sa2.Text = txt_ad_min_amt2.Text;
                }
                else if (Convert.ToDouble(ad_sa2.Text) > Convert.ToDouble(txt_ad_max_amt2.Text))
                {
                    ad_sa2.Text = txt_ad_max_amt2.Text;
                }

            }

            else
            {
                ad_sa2.Text = txt_ad_min_amt2.Text;
            }

            ad_sa2.Text = Convert.ToDouble(Convert.ToDouble(ad_sa2.Text.Replace(",", string.Empty))).ToString("#,##0");

        }
        catch
        {
            ad_sa2.Text = txt_ad_min_amt2.Text;
        }
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.ad_sa2);
    }
    protected void fib_sa_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if ((!string.IsNullOrEmpty(fib_sa.Text)))
            {

                if (Convert.ToDouble(fib_sa.Text) < Convert.ToDouble(txt_fib_min_amt.Text))
                {
                    fib_sa.Text = txt_fib_min_amt.Text;
                }
                else if (Convert.ToDouble(fib_sa.Text) > Convert.ToDouble(sa.Text))
                {
                    fib_sa.Text = sa.Text;
                }

            }

            else
            {
                fib_sa.Text = txt_fib_min_amt.Text;
            }

            fib_sa.Text = Convert.ToDouble(Convert.ToDouble(fib_sa.Text.Replace(",", string.Empty))).ToString("#,##0");

        }
        catch
        {
            fib_sa.Text = txt_fib_min_amt.Text;
        }
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.fib_sa);
    }


    protected void fib_sa2_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if (chk_fib2.Checked == true)
            {



                if ((!string.IsNullOrEmpty(fib_sa2.Text)))
                {

                    if (Convert.ToDouble(fib_sa2.Text) < Convert.ToDouble(txt_fib_min_amt2.Text))
                    {
                        fib_sa2.Text = txt_fib_min_amt2.Text;
                    }
                    else if (Convert.ToDouble(fib_sa2.Text) > Convert.ToDouble(sa2.Text))
                    {
                        fib_sa2.Text = sa2.Text;
                    }

                }

                else
                {
                    fib_sa2.Text = txt_fib_min_amt2.Text;
                }

                fib_sa2.Text = Convert.ToDouble(Convert.ToDouble(fib_sa2.Text.Replace(",", string.Empty))).ToString("#,##0");
            }

            else
            {
                fib_sa2.Text = "";
                txt_fib_min_amt2.Text = "";
            }
        }
        catch
        {

        }

        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.fib_sa2);
    }
    protected void DropCountry_SelectedIndexChanged(object sender, EventArgs e)
    {
        clearRider(true, true);
        try
        {


            //salman
            string cconn1 = ConfigurationManager.ConnectionStrings["Microsoft_Jet_OLEDB"].ConnectionString;
            string cconn = cconn1 + physicalPath3 + " ";

            //string cconn = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + physicalPath3 + " ";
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
                mycon.Close();
                prod_mCmmd.Cancel();
            }
            catch
            {

            }

            Session["Resident"] = DropCountry.Text;

            if ((Convert.ToInt16(Session["Resident_Id"]) == 0) || (Convert.ToInt16(Session["Resident_Id"]) == 4))
            {
                chk_ci.Enabled = true;
                chk_fib.Enabled = true;
                chk_woc.Enabled = true;
                chk_hcb.Enabled = true;
                chk_adb.Enabled = true;
                chk_ad.Enabled = true;
                CheckBox1.Enabled = true;
                CheckBox1.Checked = false;
            }
            else
            {

                CheckBox1.Checked = false;
                CheckBox1.Enabled = false;
                chk_ci.Checked = false;
                ci_sa.Text = "";
                ci_sa2.Text = "";
                chk_ci.Enabled = false;
                chk_adb.Checked = false;
                adp_sa.Text = "";
                adp_sa2.Text = "";
                chk_adb.Enabled = false;
                chk_ad.Checked = false;
                ad_sa.Text = "";
                ad_sa2.Text = "";
                chk_ad.Enabled = false;
                chk_fib.Checked = false;
                fib_sa.Text = "";
                fib_sa2.Text = "";
                chk_fib.Enabled = false;
                chk_woc.Enabled = false;
                chk_hcb.Enabled = false;
                chk_woc.Checked = false;
                chk_hcb.Checked = false;
                CheckBox1.Checked = false;
                CheckBox1.Enabled = false;
                Benefits.ActiveTabIndex = 0;
                Panel22.Visible = false;
                TabLife2.Visible = false;
                TabLife2.Enabled = false;

                ag_cust2.Text = "";
                lblsa2.Visible = false;
                sa2.Visible = false;
                chk_ptd2.Checked = false;
                chk_ptd2.Enabled = false;
                ptd_sa2.Text = "";
                txt_ptd_term2.Text = "";
                txt_tpd_min_amt2.Text = "";
                txt_tpd_max_amt2.Text = "";
                Hcb_sa2.Enabled = false;
                Hcb_sa2.Items.Clear();
                txt_cic_term.Text = "";
                txt_ad_term.Text = "";
                txt_hcb_term2.Text = "";
                txt_hcb_max_amt2.Text = "";
                txt_hcb_min_amt2.Text = "";
                txt_cic_max_amt.Text = "";
                txt_cic_min_amt.Text = "";
                Hcb_sa.Items.Clear();
                txt_hcb_max_amt.Text = "";
                txt_fib_min_amt.Text = "";
                txt_fib_min_amt.Text = "";
                ci_sa2.Text = "";

                txt_cic_term2.Text = "";
                txt_cic_max_amt2.Text = "";
                txt_cic_min_amt2.Text = "";
                txt_woc_term2.Text = "";
                chk_hcb2.Checked = false;
                chk_hcb2.Enabled = false;
                chk_ci2.Checked = false;
                chk_ci2.Enabled = false;
                chk_woc2.Checked = false;
                chk_woc2.Enabled = false;
                chk_adb2.Checked = false;
                chk_adb2.Enabled = false;
                chk_ad2.Checked = false;
                chk_ad2.Enabled = false;

                chk_fib2.Checked = false;

                chk_fib2.Enabled = false;


                adp_sa2.Text = "";
                txt_adb_term2.Text = "";
                txt_adb_min_amt2.Text = "";
                txt_adb_max_amt2.Text = "";


                ad_sa2.Text = "";
                txt_ad_max_amt2.Text = "";
                txt_ad_min_amt2.Text = "";
                txt_ad_term2.Text = "";
            }


            if (Convert.ToInt16(Session["Resident_Id"]) == 4)
            {
                CheckBox1.Enabled = false;
                CheckBox1.Checked = false;

            }

            if (Session["disb_uid"].ToString().ToUpper() == "ADIB")
            {

                CheckBox1.Visible = false;
                CheckBox1.Checked = false;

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
        }
        catch
        {

        }


        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.DropCountry);

    }
    protected void txt_tpd_min_amt2_TextChanged(object sender, EventArgs e)
    {

    }
    protected void txt_hcb_term_TextChanged(object sender, EventArgs e)
    {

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

    public void DropDownList1_SelectedIndexChanged(object sender, System.EventArgs e)
    {

        //Label2.Visible = false;
        //Label2.Text = "";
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

        if (Convert.ToInt32(ag_cust.Text) < 18 || Convert.ToInt32(ag_cust.Text) > 64)
        {
            Label2.Visible = true;
            Label2.Text = "Age cannot be more than 64 or less than 18";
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
        else
        {
            Label2.Visible = false;
            Label2.Text = "";
        }

        if (CheckBox1.Checked == true)
        {
            if ((Convert.ToInt32(ag_cust.Text)) < (Convert.ToInt32(ag_cust2.Text)))
            {
                Label2.Text = "Life 2 cannot be older than Life 1";
                Label2.Visible = true;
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

            else
            {
                Label2.Visible = false;
                Label2.Text = "";
            }
        }


        //******************************

        clearRider(true, true);




        if (CheckBox1.Checked == true)
        {
            btn_generate.Enabled = false;
        }

        try
        {



            if (!string.IsNullOrEmpty(ag_cust.Text))
            {




                if ((Convert.ToInt32(ag_cust.Text) < 18) || (Convert.ToInt32(ag_cust.Text) > 64))
                {

                }

                else
                {
                    if (CheckBox1.Checked == true)
                    {
                        if ((Convert.ToInt32(ag_cust2.Text) < 18) || (Convert.ToInt32(ag_cust2.Text) > 64))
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





            calculate_term();



            try
            {
                chk_ad.Checked = false;
                chk_adb.Checked = false;
                chk_fib.Checked = false;
                chk_ci.Checked = false;
                chk_hcb.Checked = false;
                chk_woc.Checked = false;
                chk_ptd.Checked = false;




                ptd_sa.Text = "";
                ptd_sa.Visible = false;
                txt_ptd_term.Text = "";
                txt_tpd_min_amt.Text = "";
                txt_tpd_max_amt.Text = "";
                Hcb_sa.Enabled = false;

                try
                {
                    Hcb_sa.Items.Clear();
                }
                catch
                {

                }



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

                adp_sa.Text = "";
                txt_adb_min_amt.Text = "";
                txt_adb_max_amt.Text = "";
                adp_sa.Visible = false;

                ad_sa.Text = "";
                txt_ad_max_amt.Text = "";
                txt_ad_min_amt.Text = "";
                ad_sa.Visible = false;
                fib_trm.Enabled = false;
                fib_sa.Text = "";
                txt_fib_min_amt.Text = "";
                fib_sa.Visible = false;
                txt_ad_term.Text = "";
                txt_adb_term.Text = "";
                fib_trm.Visible = false;

            }

            catch
            {

            }

            try
            {
                chk_ad2.Checked = false;
                chk_adb2.Checked = false;
                chk_fib2.Checked = false;
                chk_ci2.Checked = false;
                chk_hcb2.Checked = false;
                chk_woc2.Checked = false;
                chk_ptd2.Checked = false;




                ptd_sa2.Text = "";
                ptd_sa2.Visible = false;
                txt_ptd_term2.Text = "";
                txt_tpd_min_amt2.Text = "";
                txt_tpd_max_amt2.Text = "";
                Hcb_sa2.Enabled = false;

                try
                {
                    Hcb_sa2.Items.Clear();
                }
                catch
                {

                }



                txt_hcb_term2.Text = "";
                txt_hcb_max_amt2.Text = "";
                txt_hcb_min_amt2.Text = "";
                Hcb_sa2.Visible = false;
                ci_sa2.Text = "";
                ci_sa2.Visible = false;
                txt_cic_term2.Text = "";
                txt_cic_max_amt2.Text = "";
                txt_cic_min_amt2.Text = "";
                txt_woc_term2.Text = "";

                adp_sa2.Text = "";
                txt_adb_min_amt2.Text = "";
                txt_adb_max_amt2.Text = "";
                adp_sa2.Visible = false;

                ad_sa2.Text = "";
                txt_ad_max_amt2.Text = "";
                txt_ad_min_amt2.Text = "";
                ad_sa2.Visible = false;
                fib_trm2.Enabled = false;
                fib_sa2.Text = "";
                txt_fib_min_amt2.Text = "";
                fib_sa2.Visible = false;
                txt_ad_term2.Text = "";
                txt_adb_term2.Text = "";
                fib_trm2.Visible = false;

            }

            catch
            {

            }




        }
        catch (Exception ex)
        {


        }


        //***************
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.DropYear);
    }

    public void DropDownList2_SelectedIndexChanged(object sender, System.EventArgs e)
    {

        //Label2.Visible = false;
        //Label2.Text = "";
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

        if (Convert.ToInt32(ag_cust.Text) < 18 || Convert.ToInt32(ag_cust.Text) > 64)
        {
            Label2.Visible = true;
            Label2.Text = "Age cannot be more than 64 or less than 18";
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
        else
        {
            Label2.Visible = false;
            Label2.Text = "";
        }
        if (CheckBox1.Checked == true)
        {
            if ((Convert.ToInt32(ag_cust.Text)) < (Convert.ToInt32(ag_cust2.Text)))
            {
                Label2.Text = "Life 2 cannot be older than Life 1";
                Label2.Visible = true;
                //   DropDay2.SelectedValue = DropDay.SelectedValue;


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
            else
            {
                Label2.Visible = false;
                Label2.Text = "";
            }
        }

        //******************************

        clearRider(true, true);




        if (CheckBox1.Checked == true)
        {
            btn_generate.Enabled = false;
        }

        try
        {



            if (!string.IsNullOrEmpty(ag_cust.Text))
            {




                if ((Convert.ToInt32(ag_cust.Text) < 18) || (Convert.ToInt32(ag_cust.Text) > 64))
                {

                }

                else
                {
                    if (CheckBox1.Checked == true)
                    {
                        if ((Convert.ToInt32(ag_cust2.Text) < 18) || (Convert.ToInt32(ag_cust2.Text) > 64))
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





            calculate_term();



            try
            {
                chk_ad.Checked = false;
                chk_adb.Checked = false;
                chk_fib.Checked = false;
                chk_ci.Checked = false;
                chk_hcb.Checked = false;
                chk_woc.Checked = false;
                chk_ptd.Checked = false;


                //  v_ptd_sa = 0;

                ptd_sa.Text = "";
                ptd_sa.Visible = false;
                txt_ptd_term.Text = "";
                txt_tpd_min_amt.Text = "";
                txt_tpd_max_amt.Text = "";
                Hcb_sa.Enabled = false;

                try
                {
                    Hcb_sa.Items.Clear();
                }
                catch
                {

                }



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

                adp_sa.Text = "";
                txt_adb_min_amt.Text = "";
                txt_adb_max_amt.Text = "";
                adp_sa.Visible = false;

                ad_sa.Text = "";
                txt_ad_max_amt.Text = "";
                txt_ad_min_amt.Text = "";
                ad_sa.Visible = false;
                fib_trm.Enabled = false;
                fib_sa.Text = "";
                txt_fib_min_amt.Text = "";
                fib_sa.Visible = false;
                txt_ad_term.Text = "";
                txt_adb_term.Text = "";
                fib_trm.Visible = false;

            }

            catch
            {

            }

            try
            {
                chk_ad2.Checked = false;
                chk_adb2.Checked = false;
                chk_fib2.Checked = false;
                chk_ci2.Checked = false;
                chk_hcb2.Checked = false;
                chk_woc2.Checked = false;
                chk_ptd2.Checked = false;




                ptd_sa2.Text = "";
                ptd_sa2.Visible = false;
                txt_ptd_term2.Text = "";
                txt_tpd_min_amt2.Text = "";
                txt_tpd_max_amt2.Text = "";
                Hcb_sa2.Enabled = false;

                try
                {
                    Hcb_sa2.Items.Clear();
                }
                catch
                {

                }



                txt_hcb_term2.Text = "";
                txt_hcb_max_amt2.Text = "";
                txt_hcb_min_amt2.Text = "";
                Hcb_sa2.Visible = false;
                ci_sa2.Text = "";
                ci_sa2.Visible = false;
                txt_cic_term2.Text = "";
                txt_cic_max_amt2.Text = "";
                txt_cic_min_amt2.Text = "";
                txt_woc_term2.Text = "";

                adp_sa2.Text = "";
                txt_adb_min_amt2.Text = "";
                txt_adb_max_amt2.Text = "";
                adp_sa2.Visible = false;

                ad_sa2.Text = "";
                txt_ad_max_amt2.Text = "";
                txt_ad_min_amt2.Text = "";
                ad_sa2.Visible = false;
                fib_trm2.Enabled = false;
                fib_sa2.Text = "";
                txt_fib_min_amt2.Text = "";
                fib_sa2.Visible = false;
                txt_ad_term2.Text = "";
                txt_adb_term2.Text = "";
                fib_trm2.Visible = false;

            }

            catch
            {

            }




        }
        catch (Exception ex)
        {


        }


        //***************

        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.DropDay);

    }

    protected void DropDownList3_SelectedIndexChanged(object sender, EventArgs e)
    {

        //Label2.Visible = false;
        //Label2.Text = "";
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


        if (Convert.ToInt32(ag_cust.Text) < 18 || Convert.ToInt32(ag_cust.Text) > 64)
        {
            Label2.Visible = true;
            Label2.Text = "Age cannot be more than 64 or less than 18";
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
        else
        {
            Label2.Visible = false;
            Label2.Text = "";
        }
        if (CheckBox1.Checked == true)
        {
            if ((Convert.ToInt32(ag_cust.Text)) < (Convert.ToInt32(ag_cust2.Text)))
            {
                Label2.Text = "Life 2 cannot be older than Life 1";
                Label2.Visible = true;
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
            else
            {
                Label2.Visible = false;
                Label2.Text = "";
            }
        }

        //******************************

        clearRider(true, true);




        if (CheckBox1.Checked == true)
        {
            btn_generate.Enabled = false;
        }

        try
        {



            if (!string.IsNullOrEmpty(ag_cust.Text))
            {




                if ((Convert.ToInt32(ag_cust.Text) < 18) || (Convert.ToInt32(ag_cust.Text) > 64))
                {

                }

                else
                {
                    if (CheckBox1.Checked == true)
                    {
                        if ((Convert.ToInt32(ag_cust2.Text) < 18) || (Convert.ToInt32(ag_cust2.Text) > 64))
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





            calculate_term();



            try
            {
                chk_ad.Checked = false;
                chk_adb.Checked = false;
                chk_fib.Checked = false;
                chk_ci.Checked = false;
                chk_hcb.Checked = false;
                chk_woc.Checked = false;
                chk_ptd.Checked = false;


                //  v_ptd_sa = 0;

                ptd_sa.Text = "";
                ptd_sa.Visible = false;
                txt_ptd_term.Text = "";
                txt_tpd_min_amt.Text = "";
                txt_tpd_max_amt.Text = "";
                Hcb_sa.Enabled = false;

                try
                {
                    Hcb_sa.Items.Clear();
                }
                catch
                {

                }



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

                adp_sa.Text = "";
                txt_adb_min_amt.Text = "";
                txt_adb_max_amt.Text = "";
                adp_sa.Visible = false;

                ad_sa.Text = "";
                txt_ad_max_amt.Text = "";
                txt_ad_min_amt.Text = "";
                ad_sa.Visible = false;
                fib_trm.Enabled = false;
                fib_sa.Text = "";
                txt_fib_min_amt.Text = "";
                fib_sa.Visible = false;
                txt_ad_term.Text = "";
                txt_adb_term.Text = "";
                fib_trm.Visible = false;

            }

            catch
            {

            }

            try
            {
                chk_ad2.Checked = false;
                chk_adb2.Checked = false;
                chk_fib2.Checked = false;
                chk_ci2.Checked = false;
                chk_hcb2.Checked = false;
                chk_woc2.Checked = false;
                chk_ptd2.Checked = false;




                ptd_sa2.Text = "";
                ptd_sa2.Visible = false;
                txt_ptd_term2.Text = "";
                txt_tpd_min_amt2.Text = "";
                txt_tpd_max_amt2.Text = "";
                Hcb_sa2.Enabled = false;

                try
                {
                    Hcb_sa2.Items.Clear();
                }
                catch
                {

                }



                txt_hcb_term2.Text = "";
                txt_hcb_max_amt2.Text = "";
                txt_hcb_min_amt2.Text = "";
                Hcb_sa2.Visible = false;
                ci_sa2.Text = "";
                ci_sa2.Visible = false;
                txt_cic_term2.Text = "";
                txt_cic_max_amt2.Text = "";
                txt_cic_min_amt2.Text = "";
                txt_woc_term2.Text = "";

                adp_sa2.Text = "";
                txt_adb_min_amt2.Text = "";
                txt_adb_max_amt2.Text = "";
                adp_sa2.Visible = false;

                ad_sa2.Text = "";
                txt_ad_max_amt2.Text = "";
                txt_ad_min_amt2.Text = "";
                ad_sa2.Visible = false;
                fib_trm2.Enabled = false;
                fib_sa2.Text = "";
                txt_fib_min_amt2.Text = "";
                fib_sa2.Visible = false;
                txt_ad_term2.Text = "";
                txt_adb_term2.Text = "";
                fib_trm2.Visible = false;

            }

            catch
            {

            }




        }
        catch (Exception ex)
        {


        }


        //***************












        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.DropDay);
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

        //try
        //{
        //    cb_ad.Checked = false;
        //    cb_adb.Checked = false;
        //    cb_fib.Checked = false;
        //    cb_ci.Checked = false;
        //    cb_hdb.Checked = false;
        //    cb_wp.Checked = false;
        //    cb_ptd.Checked = false;
        //    ptd_sa.Text = "";
        //    ptd_sa.Visible = false;
        //    txt_tpd_term.Text = "";
        //    txt_tpd_min_amt.Text = "";
        //    txt_tpd_max_amt.Text = "";
        //    Hcb_sa.Enabled = false;
        //    txt_hcb_term.Text = "";
        //    txt_hcb_max_amt.Text = "";
        //    txt_hcb_min_amt.Text = "";
        //    Hcb_sa.Visible = false;
        //    ci_sa.Text = "";
        //    ci_sa.Visible = false;
        //    txt_cic_term.Text = "";
        //    txt_cic_max_amt.Text = "";
        //    txt_cic_min_amt.Text = "";
        //    txt_woc_term.Text = "";
        //    adp_sa.Text = "0";

        //    txt_adb_min_amt.Text = "";
        //    txt_adb_max_amt.Text = "";
        //    adp_sa.Visible = false;
        //    ad_sa.Text = "0";
        //    txt_ad_max_amt.Text = "";
        //    txt_ad_min_amt.Text = "";
        //    ad_sa.Visible = false;
        //    fib_trm.Enabled = false;
        //    fib_sa.Text = "0";
        //    txt_fib_min_amt.Text = "";
        //    fib_sa.Visible = false;
        //    txt_ad_term.Text = "";
        //    txt_adb_term.Text = "";
        //    fib_trm.Visible = false;

        //}
        //catch
        //{

        //}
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

        //try
        //{
        //    cb_ad2.Checked = false;
        //    cb_adb2.Checked = false;
        //    cb_fib2.Checked = false;
        //    cb_ci2.Checked = false;
        //    cb_hdb2.Checked = false;
        //    cb_wp2.Checked = false;
        //    cb_ptd2.Checked = false;
        //    ptd_sa2.Text = "";
        //    ptd_sa2.Visible = false;
        //    txt_tpd_term2.Text = "";
        //    txt_tpd_min_amt2.Text = "";
        //    txt_tpd_max_amt2.Text = "";
        //    Hcb_sa2.Enabled = false;
        //    txt_hcb_term2.Text = "";
        //    txt_hcb_max_amt2.Text = "";
        //    txt_hcb_min_amt2.Text = "";
        //    Hcb_sa2.Visible = false;
        //    ci_sa2.Text = "";
        //    ci_sa2.Visible = false;
        //    txt_cic_term2.Text = "";
        //    txt_cic_max_amt2.Text = "";
        //    txt_cic_min_amt2.Text = "";
        //    txt_woc_term2.Text = "";
        //    adp_sa2.Text = "0";

        //    txt_adb_min_amt2.Text = "";
        //    txt_adb_max_amt2.Text = "";
        //    adp_sa2.Visible = false;
        //    ad_sa2.Text = "0";
        //    txt_ad_max_amt2.Text = "";
        //    txt_ad_min_amt2.Text = "";
        //    ad_sa2.Visible = false;
        //    fib_trm2.Enabled = false;
        //    fib_sa2.Text = "0";
        //    txt_fib_min_amt2.Text = "";
        //    fib_sa2.Visible = false;
        //    txt_ad_term2.Text = "";
        //    txt_adb_term2.Text = "";
        //    fib_trm2.Visible = false;

        //}
        //catch
        //{

        //}
    }
    protected void DropDay2_SelectedIndexChanged(object sender, EventArgs e)
    {
        //Label2.Visible = false;
        //Label2.Text = "";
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


        if (Convert.ToInt32(ag_cust2.Text) < 18 || Convert.ToInt32(ag_cust2.Text) > 64)
        {
            Label2.Visible = true;
            Label2.Text = "Life 2  cannot be more than 64 or less than 18";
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
        else
        {
            Label2.Visible = false;
            Label2.Text = "";
        }

        if (CheckBox1.Checked == true)
        {
            if ((Convert.ToInt32(ag_cust.Text)) < (Convert.ToInt32(ag_cust2.Text)))
            {
                Label2.Text = "Life 2 cannot be older than Life 1";
                Label2.Visible = true;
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
            else
            {
                Label2.Visible = false;
                Label2.Text = "";
            }
        }


        try
        {
            chk_ad2.Checked = false;
            chk_adb2.Checked = false;
            chk_fib2.Checked = false;
            chk_ci2.Checked = false;
            chk_hcb2.Checked = false;
            chk_woc2.Checked = false;
            chk_ptd2.Checked = false;




            ptd_sa2.Text = "";
            ptd_sa2.Visible = false;
            txt_ptd_term2.Text = "";
            txt_tpd_min_amt2.Text = "";
            txt_tpd_max_amt2.Text = "";
            Hcb_sa2.Enabled = false;

            try
            {
                Hcb_sa2.Items.Clear();
            }
            catch
            {

            }



            txt_hcb_term2.Text = "";
            txt_hcb_max_amt2.Text = "";
            txt_hcb_min_amt2.Text = "";
            Hcb_sa2.Visible = false;
            ci_sa2.Text = "";
            ci_sa2.Visible = false;
            txt_cic_term2.Text = "";
            txt_cic_max_amt2.Text = "";
            txt_cic_min_amt2.Text = "";
            txt_woc_term2.Text = "";
            adp_sa2.Text = "";
            txt_adb_min_amt2.Text = "";
            txt_adb_max_amt2.Text = "";
            adp_sa2.Visible = false;
            ad_sa2.Text = "";
            txt_ad_max_amt2.Text = "";
            txt_ad_min_amt2.Text = "";
            ad_sa2.Visible = false;
            fib_trm2.Enabled = false;
            fib_sa2.Text = "";
            txt_fib_min_amt2.Text = "";
            fib_sa2.Visible = false;
            txt_ad_term2.Text = "";
            txt_adb_term2.Text = "";
            fib_trm2.Visible = false;

        }

        catch
        {

        }

        common();


    }
    protected void DropMonth2_SelectedIndexChanged(object sender, EventArgs e)
    {

        //Label2.Visible = false;
        //Label2.Text = "";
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

        if (Convert.ToInt32(ag_cust2.Text) < 18 || Convert.ToInt32(ag_cust2.Text) > 64)
        {
            Label2.Visible = true;
            Label2.Text = " Life 2 Age  cannot be more than 64 or less than 18";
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
        else
        {
            Label2.Visible = false;
            Label2.Text = "";
        }
        if (CheckBox1.Checked == true)
        {
            if ((Convert.ToInt32(ag_cust.Text)) < (Convert.ToInt32(ag_cust2.Text)))
            {
                Label2.Text = "Life 2 cannot be older than Life 1";
                Label2.Visible = true;
                //  DropDay2.SelectedValue = DropDay.SelectedValue;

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
            else
            {
                Label2.Visible = false;
                Label2.Text = "";
            }
        }

        try
        {
            chk_ad2.Checked = false;
            chk_adb2.Checked = false;
            chk_fib2.Checked = false;
            chk_ci2.Checked = false;
            chk_hcb2.Checked = false;
            chk_woc2.Checked = false;
            chk_ptd2.Checked = false;



            ptd_sa2.Text = "";
            ptd_sa2.Visible = false;
            txt_ptd_term2.Text = "";
            txt_tpd_min_amt2.Text = "";
            txt_tpd_max_amt2.Text = "";
            Hcb_sa2.Enabled = false;

            try
            {
                Hcb_sa2.Items.Clear();
            }
            catch
            {

            }



            txt_hcb_term2.Text = "";
            txt_hcb_max_amt2.Text = "";
            txt_hcb_min_amt2.Text = "";
            Hcb_sa2.Visible = false;
            ci_sa2.Text = "";
            ci_sa2.Visible = false;
            txt_cic_term2.Text = "";
            txt_cic_max_amt2.Text = "";
            txt_cic_min_amt2.Text = "";
            txt_woc_term2.Text = "";

            adp_sa2.Text = "";
            txt_adb_min_amt2.Text = "";
            txt_adb_max_amt2.Text = "";
            adp_sa2.Visible = false;

            ad_sa2.Text = "";
            txt_ad_max_amt2.Text = "";
            txt_ad_min_amt2.Text = "";
            ad_sa2.Visible = false;
            fib_trm2.Enabled = false;
            fib_sa2.Text = "";
            txt_fib_min_amt2.Text = "";
            fib_sa2.Visible = false;
            txt_ad_term2.Text = "";
            txt_adb_term2.Text = "";
            fib_trm2.Visible = false;

        }

        catch
        {

        }

        common();

    }
    protected void DropYear2_SelectedIndexChanged(object sender, EventArgs e)
    {
        //Label2.Visible = false;
        //Label2.Text = "";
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

        if (Convert.ToInt32(ag_cust2.Text) < 18 || Convert.ToInt32(ag_cust2.Text) > 64)
        {
            Label2.Visible = true;
            Label2.Text = "Life 2  cannot be more than 64 or less than 18";
            //  DropDay2.SelectedValue = DropDay.SelectedValue;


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
        else
        {
            Label2.Visible = false;
            Label2.Text = "";
        }

        if (CheckBox1.Checked == true)
        {
            if ((Convert.ToInt32(ag_cust.Text)) < (Convert.ToInt32(ag_cust2.Text)))
            {
                Label2.Text = "Life 2 cannot be older than Life 1";
                Label2.Visible = true;
                //DropDay2.SelectedValue = DropDay.SelectedValue;

                try
                {
                    DropDay2.SelectedValue = DropDay.SelectedValue;
                }
                catch
                {
                    DropDay2.SelectedValue = "1";
                }


                DropYear2.SelectedValue = DropYear.SelectedValue;
                day = Int32.Parse(DropDay2.SelectedValue);
                year = Int32.Parse(DropYear2.SelectedValue);
                month = DateTime.ParseExact(DropMonth2.SelectedValue, "MMM", CultureInfo.InvariantCulture).Month;
                string Bdate2 = month + "/" + day + "/" + year;
                ag_cust2.Text = Convert.ToString(Agecalcu(Convert.ToDateTime(Bdate2, CultureInfo.InvariantCulture)));
            }
            else
            {
                Label2.Visible = false;
                Label2.Text = "";
            }
        }


        try
        {
            chk_ad2.Checked = false;
            chk_adb2.Checked = false;
            chk_fib2.Checked = false;
            chk_ci2.Checked = false;
            chk_hcb2.Checked = false;
            chk_woc2.Checked = false;
            chk_ptd2.Checked = false;




            ptd_sa2.Text = "";
            ptd_sa2.Visible = false;
            txt_ptd_term2.Text = "";
            txt_tpd_min_amt2.Text = "";
            txt_tpd_max_amt2.Text = "";
            Hcb_sa2.Enabled = false;

            try
            {
                Hcb_sa2.Items.Clear();
            }
            catch
            {

            }



            txt_hcb_term2.Text = "";
            txt_hcb_max_amt2.Text = "";
            txt_hcb_min_amt2.Text = "";
            Hcb_sa2.Visible = false;
            ci_sa2.Text = "";
            ci_sa2.Visible = false;
            txt_cic_term2.Text = "";
            txt_cic_max_amt2.Text = "";
            txt_cic_min_amt2.Text = "";
            txt_woc_term2.Text = "";
            adp_sa2.Text = "";
            txt_adb_min_amt2.Text = "";
            txt_adb_max_amt2.Text = "";
            adp_sa2.Visible = false;
            ad_sa2.Text = "";
            txt_ad_max_amt2.Text = "";
            txt_ad_min_amt2.Text = "";
            ad_sa2.Visible = false;
            fib_trm2.Enabled = false;
            fib_sa2.Text = "";
            txt_fib_min_amt2.Text = "";
            fib_sa2.Visible = false;
            txt_ad_term2.Text = "";
            txt_adb_term2.Text = "";
            fib_trm2.Visible = false;

        }

        catch
        {

        }

        common();


    }
    protected void fib_trm2_SelectedIndexChanged(object sender, EventArgs e)
    {
        common();
        ScriptManager.GetCurrent(this.Page).SetFocus(this.fib_sa2);
    }
    protected void txtmobile_TextChanged(object sender, EventArgs e)
    {
        common();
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

        if ((age > 18) || (age < 64))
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
}

