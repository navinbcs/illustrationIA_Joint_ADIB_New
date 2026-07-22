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
using System.Security.Cryptography;
using System.Configuration;
using System.Data.SqlClient;

public partial class IdikharSecure_webillustrate : System.Web.UI.Page
{
    int mid;

   string sqlconn = ConfigurationManager.ConnectionStrings["SqlDBCon"].ConnectionString;
    
  

    string physicalPath3 = HttpContext.Current.Request.MapPath(@"~\App_Data\dbhyat2.mdb");
    //string cconn = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + physicalPath3 + " ";
    int Nation_discount = 0, Nation_discount2 = 0;
    int joint_life = 0;
    string plan_code = "";
    double v_sa = 0;
    int v_age = 0;
    int v_gender = 0;
    int v_smoker = 0;
    int v_trms = 0;
    int Cterm = 0;
    string v_curr = "";
    string smoker1 = "";
    int V_Freq = 0;
    double growthRate = 0;
    int Woc = 0;
    int ci = 0;
    int ptd = 0;
    int hcb = 0;
    int adb = 0;
    double contri = 0;
    int atpd = 0;
    int fib = 0;
    int pw = 0;
    int pw1 = 0;
    int pw2 = 0;
    int pw3 = 0;
    int Woc_type = 0;
    double ci_amt = 0;
    double ptd_amt = 0;
    double hcb_amt = 0;
    double adb_amt = 0;
    double atpd_amt = 0;
    double fib_amt = 0;
    int fib_term = 0;
    DataSet dstMed = new DataSet();
    
    Hyatcalc Hyat_cal = new Hyatcalc();
    int Resident_exclu = 0;
    string resident_exclu = "";
    DataSet dst_dt = new DataSet();
    DataSet dst_withdraw = new DataSet();
    DataSet dst_regular = new DataSet();
    DataSet dst_education = new DataSet();
    int regular_withdrwal_no = 0;
    string regular_frequency = "";
    int regular_startyear = 0;
    double withdrawal1 = 0;
    double withdrawal2 = 0;
    double withdrawal3 = 0;
    int pyear1 = 0;
    int pyear2 = 0;
    int pyear3 = 0;
    double Rwithdrwal = 0;
    double Rwithdrwal_Sar = 0;
    int regwNo = 0;
    int regwAmt = 0;
    int regular_bln = 0;
    int rw = 0;
    int freq = 0;
    int regYear = 0;
    string nationality = "";
    string country = "";


    private string Decrypt(string cipherText)
    {
        try
        {
            string EncryptionKey = "MAKV2SPBNI99212";
            cipherText = cipherText.Replace(" ", "+");
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(cipherBytes, 0, cipherBytes.Length);
                        cs.Close();
                    }
                    cipherText = Encoding.Unicode.GetString(ms.ToArray());
                }
            }
            return cipherText;
        }
        catch
        {
            return null;
        }

    }
    protected void Page_Load(object sender, EventArgs e)


    {

        if (Session["disb_uid"] != null)
        {
            if (Session["disb_uid"].ToString().ToUpper() == "ADIB")
            {
                Session.Abandon();
                Response.Redirect(@"..\login.aspx");
            }
         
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
     
        if (IsPostBack == false)
        {
            if (Session["disb_uid"] == "")
            {
                Session.Abandon();
                Response.Redirect(@"..\login.aspx");
            }
            if (Session["disb_uid"] == "" || Session["UEmail"] == "" || Session["Distributor"]=="")
            {
                Session.Abandon();
                Response.Redirect(@"..\login.aspx");
            }
        }
        string MobileNo = "";
        string illustID = "";
        // New 27 June 2024 salman 
        mid = Convert.ToInt32(AesCryptoService.DecryptStringFromBytes_Aes(Request.QueryString["Pid"]));
        //mid = Convert.ToInt32(Decrypt(Request.QueryString["Pid"]));
        OleDbConnection myconnection_4 = new OleDbConnection(sqlconn);
        OleDbCommand prod_mCmmd_4;
        string prod_sqry_4;
        DataSet dst_valid = new DataSet();
        if (myconnection_4.State == ConnectionState.Open)
        {
            myconnection_4.Close();
        }

        try
        {


            myconnection_4.Open();
            prod_sqry_4 = "";
            prod_sqry_4 = "Select disb_uid,username from  hyat where lockdata=1 and ill_id=" + mid + "";
            OleDbDataAdapter oledbAdapter = new OleDbDataAdapter(prod_sqry_4, myconnection_4);
            oledbAdapter.Fill(dst_valid);
            oledbAdapter.Dispose();
            myconnection_4.Close();

            if ((dst_valid.Tables[0].Rows.Count) > 0)
            {

     
             ClientScript.RegisterStartupScript(Page.GetType(), "myalert", "alert('  Please Process the new values before generating the Illustration  ');", true);
return;

            }
        }

        catch
        {

        }


        string TotalFund = "";

        try
        {

      
        myconnection_4.Open();
        prod_sqry_4 = "";
        prod_sqry_4 = "Select disb_uid,username from  hyat where ill_id=" + mid + "  ";
        OleDbDataAdapter oledbAdapter = new OleDbDataAdapter(prod_sqry_4, myconnection_4);
        oledbAdapter.Fill(dst_valid);
        oledbAdapter.Dispose();
             myconnection_4.Close();

        if ((dst_valid.Tables[0].Rows.Count)>0)
        {
            if (Session["disb_uid"].ToString().ToUpper() != (dst_valid.Tables[0].Rows[0]["disb_uid"]).ToString().ToUpper())
            {
                Session.Abandon();
                Response.Redirect(@"..\login.aspx");
            }

            if (Session["UEmail"].ToString().ToUpper() != (dst_valid.Tables[0].Rows[0]["username"]).ToString().ToUpper())
            {
                Session.Abandon();
               Response.Redirect(@"..\login.aspx");
            }
        }
        }

        catch
        {

        }

        DataSet dst_dt = new DataSet();
        DBfuction db_func = new DBfuction();
        try
        {
          

          
         
            myconnection_4.Open();
            prod_sqry_4 = "";
            prod_sqry_4 = "Select * from  hyat where ill_id=" + mid + " and lockdata=0 ";
            OleDbDataAdapter oledbAdapter = new OleDbDataAdapter(prod_sqry_4, myconnection_4);
            oledbAdapter.Fill(dst_dt);
            oledbAdapter.Dispose();
           
            myconnection_4.Close();

            
            if (myconnection_4.State == ConnectionState.Open)
            {
                myconnection_4.Close();
            }
            myconnection_4.Open();
            prod_sqry_4 = "";
            prod_sqry_4 = "select * from  tbl_withdrawal where plan_id=" + mid + "";
            oledbAdapter = new OleDbDataAdapter(prod_sqry_4, myconnection_4);
            oledbAdapter.Fill(dst_withdraw);
            oledbAdapter.Dispose();
            //myconnection_4.Dispose();
            myconnection_4.Close();

            if (myconnection_4.State == ConnectionState.Open)
            {
                myconnection_4.Close();
            }
            myconnection_4.Open();
            prod_sqry_4 = "";
            prod_sqry_4 = "select * from  tbl_regular where plan_id=" + mid + "";
            oledbAdapter = new OleDbDataAdapter(prod_sqry_4, myconnection_4);
            oledbAdapter.Fill(dst_regular);
            oledbAdapter.Dispose();
          //  myconnection_4.Dispose();
            myconnection_4.Close();


            if (myconnection_4.State == ConnectionState.Open)
            {
                myconnection_4.Close();
            }
            myconnection_4.Open();
            prod_sqry_4 = "";
            prod_sqry_4 = "select * from  tbl_education where plan_id=" + mid + "";
            oledbAdapter = new OleDbDataAdapter(prod_sqry_4, myconnection_4);
            oledbAdapter.Fill(dst_education);
            oledbAdapter.Dispose();
           // myconnection_4.Dispose();
            myconnection_4.Close();
        }
        catch (Exception ex)
        {

        }


        try
        {
            if (dst_dt.Tables[0].Rows.Count > 0)
            {
            }
            else
            {
                ClientScript.RegisterStartupScript(Page.GetType(), "myalert", "alert('  Please Process the new values before generating the Illustration  ');", true);
                return;
            }
        }
        catch
        {

        }



      

        int withdraw_bln = 0;
  
        try
        {
            if (dst_withdraw.Tables[0].Rows.Count > 0)
            {
                try
                {
                    withdraw_bln = Convert.ToInt32(dst_withdraw.Tables[0].Rows[0]["pw"]);
                    pw= Convert.ToInt32(dst_withdraw.Tables[0].Rows[0]["pw"]);
                }
                catch { }
                try
                {
                    withdrawal1 = Convert.ToInt32(dst_withdraw.Tables[0].Rows[0]["amount1"]);
                    
                }
                catch { }
                try
                {
                    withdrawal2 = Convert.ToInt32(dst_withdraw.Tables[0].Rows[0]["amount2"]);
                            
                }
                catch { }
                try
                {
                    withdrawal3 = Convert.ToInt32(dst_withdraw.Tables[0].Rows[0]["amount3"]);
 pw3 = Convert.ToInt32(dst_withdraw.Tables[0].Rows[0]["amount3"]);
                }
                catch { }

                try
                {
                    pyear1 = Convert.ToInt32(dst_withdraw.Tables[0].Rows[0]["year1"]);
                    pw1 = Convert.ToInt32(dst_withdraw.Tables[0].Rows[0]["year1"]);
                }
                catch { }
                try
                {
                    pyear2 = Convert.ToInt32(dst_withdraw.Tables[0].Rows[0]["year2"]);
                    pw2 = Convert.ToInt32(dst_withdraw.Tables[0].Rows[0]["year2"]);
                }
                catch { }
                try
                {
                    pyear3 = Convert.ToInt32(dst_withdraw.Tables[0].Rows[0]["year3"]);
                    pw3 = Convert.ToInt32(dst_withdraw.Tables[0].Rows[0]["year3"]);
                }
                catch { }

            }

        }
        catch { }

        try
        {
            if (dst_regular.Tables[0].Rows.Count > 0)
            {
                try
                {
                    regular_bln = Convert.ToInt32(dst_regular.Tables[0].Rows[0]["rw"]);
                    rw = Convert.ToInt32(dst_regular.Tables[0].Rows[0]["rw"]);
                }
                catch { }

                try
                {
                    regwNo = Convert.ToInt32(dst_regular.Tables[0].Rows[0]["no_withdraw"]);
                }
                catch { }
                try
                {
                    regwAmt = Convert.ToInt32(dst_regular.Tables[0].Rows[0]["amount"]);
                }
                catch { }
                try
                {
                    regular_frequency = Convert.ToString(dst_regular.Tables[0].Rows[0]["frequency"]);
                }
                catch { }

                try
                {
                    freq = Convert.ToInt32(dst_regular.Tables[0].Rows[0]["frequency"]);
                }
                catch { }
                try
                {
                    regular_startyear = Convert.ToInt32(dst_regular.Tables[0].Rows[0]["startyear"]);
                }
                catch { }
                try
                {
                    regYear = Convert.ToInt32(dst_regular.Tables[0].Rows[0]["startyear"]);
                }
                catch { }
            }
        }
        catch { }

        
            
            
            v_age = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["age"]);
            growthRate = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["Growth"]);
            v_trms = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["term"]);
            Cterm = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["Cterm"]);
            v_sa = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["sa"]);
            contri = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["contri"]);
            v_gender = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["gender"]);
            plan_code = Convert.ToString(dst_dt.Tables[0].Rows[0]["plan_code"]);
            v_curr = Convert.ToString(dst_dt.Tables[0].Rows[0]["V_Currency"]);
            v_smoker = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["Smoker"]);
            V_Freq = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["frequency"]);

            illustID = Convert.ToString(dst_dt.Tables[0].Rows[0]["IdNo"]);

            if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["ptd"]) == 1)
            {
                ptd = 1;
                ptd_amt = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["v_ptd_sa"]);
            }
            else
            {
                ptd = 0;
                ptd_amt = 0;
            }
            if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["ci"]) == 1)
            {
                ci = 1;
                ci_amt = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["v_ci_sa"]);
            }
            else
            {
                ci = 0;
                ci_amt = 0;
            }
            if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["hcb"]) == 1)
            {
                hcb = 1;
                hcb_amt = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["v_hcb_sa"]);
            }
            else
            {
                hcb = 0;
                hcb_amt = 0;
            }
            if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["fib"]) == 1)
            {
                fib = 1;
                fib_amt = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["v_fib_cont"]);
                fib_term = Convert.ToInt32(dst_dt.Tables[0].Rows[0]["v_fib_trm"]);
            }
            else
            {
                fib = 0;
                fib_amt = 0;
                fib_term = 0;
            }
            if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["adb"]) == 1)
            {
                adb = 1;
                adb_amt = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["v_adb_sa"]);
            }
            else
            {
                adb = 0;
                adb_amt = 0;
            }
            if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["ad"]) == 1)
            {
                atpd = 1;
                atpd_amt = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["v_ad_sa"]);
            }
            else
            {
                atpd = 0;
                atpd_amt = 0;
            }
            if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["woc_e"]) == 1)
            {
                Woc = 1;
            }
            else
            {
                Woc = 0;
            }

            try
            {

                MobileNo = Convert.ToString(dst_dt.Tables[0].Rows[0]["MobileNo"]);
            }
            catch
            {
            }


            try
            {
                string strClientIP = "";
                string sp_sqry = "";
                strClientIP = Request.UserHostName;
                OleDbConnection sp_conn = new OleDbConnection(sqlconn);
                sp_conn.Open();
                OleDbCommand cmd = new OleDbCommand();

                if (V_Freq==0)
                {
                    sp_sqry = "";
                    sp_sqry = "insert into tbl_usr_log(User_Id,Distributor,Plan_Type,Plan_Name,Sub_dt,Ipadd,MobileNo) values('" + Session["UEmail"] + "','" + Session["disb_uid"] + "','Idikhar Plus SecureS','Idikhar Plus SecureS','" + DateTime.Today.ToString("MM/dd/yyyy") + "','" + strClientIP + "','" + MobileNo + "')";
              
                    }
                    else
                {
                    sp_sqry = "";
                    sp_sqry = "insert into tbl_usr_log(User_Id,Distributor,Plan_Type,Plan_Name,Sub_dt,Ipadd,MobileNo) values('" + Session["UEmail"] + "','" + Session["disb_uid"] + "','Idikhar Plus SecureR','Idikhar Plus SecureR','" + DateTime.Today.ToString("MM/dd/yyyy") + "','" + strClientIP + "','" + MobileNo + "')";
              
                }
                cmd = new OleDbCommand(sp_sqry, sp_conn);
                cmd.ExecuteNonQuery();
                cmd.Cancel();
                sp_conn.Close();

            }
            catch
            {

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

            DataTable dt_Chart = new DataTable();
            dt_Chart.Clear();
            dt_Chart.Columns.Add("Year");
            dt_Chart.Columns.Add("ContributionPaid");
            dt_Chart.Columns.Add("FundValue");
            dt_Chart.Columns.Add("Invest");
            dt_Chart.Columns.Add("NetCharge");
            dt_Chart.Columns.Add("NetCharges");
            dt_Chart.Columns.Add("Contribution");
            dt_Chart.Columns.Add("TotalCharges");

            string dob = Convert.ToString(dst_dt.Tables[0].Rows[0]["bdate"]);
            string name = Convert.ToString(dst_dt.Tables[0].Rows[0]["Holder_Name"]); 
            DataRow dr = dt.NewRow();
            dr["Name"] = name;
            if (v_gender == 0)
            {
                dr["Gender"] = "Male";
            }
            else
            {
                dr["Gender"] = "Female";
            }
            dr["DateofBirth"] = DateTime.Parse(dob).ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture); 
            dr["Age"] = v_age;
            if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["Smoker"]) == 0)
            {
                dr["Smoker"] = "Non-Smoker";
            }
            else
            {
                dr["Smoker"] = "Smoker";
            }
            dr["CountryofResidence"] = Session["Resident"];

            nationality = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality"]);

            country = Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry"]);
            if (Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry"]) == Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality"]))
            {
                dr["Nationality"] = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality"]);
            }
            else
            {
                dr["Nationality"] = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality"]) + " / " + Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry"]);
            }
            dt.Rows.Add(dr);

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
            dr2["Currency"] = v_curr;
            dr2["ModalContribution"] = Convert.ToDouble(contri).ToString("#,##0");

            if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["frequency"]) == 0)
            {
                dr2["AnnualContribution"] = Convert.ToDouble(contri).ToString("#,##0");
                dr2["TotalContribution"] = Convert.ToDouble(contri).ToString("#,##0");   
 

            }
            else
            {
                dr2["AnnualContribution"] = Convert.ToDouble(contri * Convert.ToInt16(dst_dt.Tables[0].Rows[0]["frequency"])).ToString("#,##0");
                dr2["TotalContribution"] = Convert.ToDouble(contri * Convert.ToInt16(dst_dt.Tables[0].Rows[0]["frequency"]) * Cterm).ToString("#,##0");           
 

            }

        


            if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["frequency"]) == 12)
            {
                dr2["Frequency"] = "Monthly";
            }
            else if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["frequency"]) == 2)
            {
                dr2["Frequency"] = "Half Yearly";
            }
            else if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["frequency"]) == 4)
            {
                dr2["Frequency"] = "Quarterly";
            }
            else if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["frequency"]) == 1)
            {
                dr2["Frequency"] = "Yearly";
            }
            else if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["frequency"]) == 0)
            {
                dr2["Frequency"] = "Single";
            }


            dr2["PlanTerm"] = v_trms;
            dr2["ContributionTerm"] = Cterm;
            dt2.Rows.Add(dr2);

            DataTable dt3 = new DataTable();
            dt3.Clear();
            dt3.Columns.Add("BenefitsRiders");
            dt3.Columns.Add("BenefitsRidersAR");
            dt3.Columns.Add("BasisofPayment");                      // Benefit Rider details contribution
            dt3.Columns.Add("BasisofPaymentAR");
            dt3.Columns.Add("CoveredAmount");
            dt3.Columns.Add("Term");

            DataRow dr3 = dt3.NewRow();
            dr3["BenefitsRiders"] = "Family Takaful Benefit including Terminal Illness Benefit";
            dr3["BenefitsRidersAR"] = "منفعة تكافل العائلة متضمنة المرض المميت";
            dr3["BasisofPayment"] = "Inclusive";
            dr3["BasisofPaymentAR"] = "ضمنى";
            dr3["CoveredAmount"] = Convert.ToDouble(Convert.ToDouble(Convert.ToString(v_sa).Replace(",", string.Empty))).ToString("#,##0");
            dr3["Term"] = Convert.ToString(v_trms);
            dt3.Rows.Add(dr3);

            if(ci == 1)
            {
                dr3 = dt3.NewRow();
                dr3["BenefitsRiders"] = "Critical Illness Benefit";
                dr3["BenefitsRidersAR"] = "منفعة المرض العضال";
                dr3["BasisofPayment"] = "Prepayment";
                dr3["BasisofPaymentAR"] = "دفع مسبق";
                dr3["CoveredAmount"] = Convert.ToDouble(Convert.ToDouble(Convert.ToString(ci_amt).Replace(",", string.Empty))).ToString("#,##0");
                dr3["Term"] = Convert.ToString(v_trms);
                dt3.Rows.Add(dr3);
            }
            if(Woc == 1)
            {
                if (Convert.ToInt32(75 - Convert.ToInt32(v_age)) < Convert.ToInt32(Cterm))
                {

                    dr3 = dt3.NewRow();
                    dr3["BenefitsRiders"] = "Waiver Of Contribution";
                    dr3["BenefitsRidersAR"] = " الإعفاء من المساهمة";
                    dr3["BasisofPayment"] = "Additional";
                    dr3["BasisofPaymentAR"] = "إضافية";
                    dr3["CoveredAmount"] = "Applicable";
                  dr3["Term"] = Convert.ToString(75 - Convert.ToInt32(v_age));                   
                    dt3.Rows.Add(dr3);

                }
                else
                {

                    dr3 = dt3.NewRow();
                    dr3["BenefitsRiders"] = "Waiver Of Contribution";
                    dr3["BenefitsRidersAR"] = " الإعفاء من المساهمة";
                    dr3["BasisofPayment"] = "Additional";
                    dr3["BasisofPaymentAR"] = "إضافية";
                    dr3["CoveredAmount"] = "Applicable";
                    dr3["Term"] = Convert.ToInt32(Cterm);
                    dt3.Rows.Add(dr3);
                }
            }

            if (ptd == 1)
            {                
                if (Convert.ToInt32(ptd_amt) > 0)
                {
                    dr3 = dt3.NewRow();
                    dr3["BenefitsRiders"] = "Permanent Total Disability Benefit";
                    dr3["BenefitsRidersAR"] = "منفعة العجز الكلي الدائم";
                    dr3["BasisofPayment"] = "Prepayment";
                    dr3["BasisofPaymentAR"] = "دفع مسبق";
                    dr3["CoveredAmount"] = Convert.ToDouble(Convert.ToDouble(Convert.ToString(ptd_amt).Replace(",", string.Empty))).ToString("#,##0");
                    if (Convert.ToInt32(75 - Convert.ToInt32(v_age)) < Convert.ToInt32(v_trms))
                    {
                        dr3["Term"] = Convert.ToString(75 - Convert.ToInt32(v_age));
                    }
                    else
                    {
                        dr3["Term"] = Convert.ToString(Convert.ToInt32(v_trms));

                    }
                    dt3.Rows.Add(dr3);
                }
            }
            if (adb == 1)
            {                
                if (Convert.ToInt32(adb_amt) > 0)
                {
                    dr3 = dt3.NewRow();
                    dr3["BenefitsRiders"] = "Accidental Death Benefit";
                    dr3["BenefitsRidersAR"] = "منفعة الوفاة العرضية";
                    dr3["BasisofPayment"] = "Additional";
                    dr3["BasisofPaymentAR"] = "إضافية";
                    dr3["CoveredAmount"] = Convert.ToDouble(Convert.ToDouble(Convert.ToString(adb_amt).Replace(",", string.Empty))).ToString("#,##0");
                    if (Convert.ToInt32(75 - Convert.ToInt32(v_age)) < Convert.ToInt32(v_trms))
                    {
                        dr3["Term"] = Convert.ToString(75 - Convert.ToInt32(v_age));
                    }
                    else
                    {
                        dr3["Term"] = Convert.ToString(Convert.ToInt32(v_trms));

                    }
                    dt3.Rows.Add(dr3);
                }

            }
            if (fib == 1)
            {                
                if (Convert.ToInt32(fib_amt) > 0)
                {
                    dr3 = dt3.NewRow();
                    dr3["BenefitsRiders"] = "Family Income Benefit(Monthly)";
                    dr3["BenefitsRidersAR"] = "منفعة دخل العاائلة (شهرى)";
                    dr3["BasisofPayment"] = "Additional";
                    dr3["BasisofPaymentAR"] = "إضافية";
                    dr3["CoveredAmount"] = Convert.ToDouble(Convert.ToDouble(Convert.ToString(fib_amt).Replace(",", string.Empty))).ToString("#,##0");
                  dr3["Term"] = Convert.ToString(Convert.ToInt32(fib_term));
                
                    dt3.Rows.Add(dr3);
                }
            }
            if (hcb == 1)
            {
                if (Convert.ToInt32(hcb_amt) > 0)
                {
                    dr3 = dt3.NewRow();
                    dr3["BenefitsRiders"] = "Hospital Cash Benefit(Daily)";
                    dr3["BenefitsRidersAR"] = "منفعة الإستشفاء النقدى (يومى)";
                    dr3["BasisofPayment"] = "Additional";
                    dr3["BasisofPaymentAR"] = "إضافية";
                    dr3["CoveredAmount"] = Convert.ToDouble(Convert.ToDouble(Convert.ToString(hcb_amt).Replace(",", string.Empty))).ToString("#,##0");
                    if (Convert.ToInt32(70 - Convert.ToInt32(v_age)) < Convert.ToInt32(v_trms))
                    {
                        dr3["Term"] = Convert.ToString(70 - Convert.ToInt32(v_age));
                    }
                    else
                    {
                        dr3["Term"] = Convert.ToString(Convert.ToInt32(v_trms));

                    }
                    dt3.Rows.Add(dr3);
                }

            }
            if (atpd == 1)
            {
                if (Convert.ToInt32(atpd_amt) > 0)
                {
                    dr3 = dt3.NewRow();
                    dr3["BenefitsRiders"] = "Accidental Total or Partial Permanent Disability(Accidental Dismemberment Benefit)";
                    dr3["BenefitsRidersAR"] = "منفعة العجز الدائم الكلي أو الجزئي العرضي (منفعة فقدان الأعضاء العرضي)";
                    dr3["BasisofPayment"] = "Additional";
                    dr3["BasisofPaymentAR"] = "إضافية";
                    dr3["CoveredAmount"] = Convert.ToDouble(Convert.ToDouble(Convert.ToString(atpd_amt).Replace(",", string.Empty))).ToString("#,##0");
                    if (Convert.ToInt32(70 - Convert.ToInt32(v_age)) < Convert.ToInt32(v_trms))
                    {
                        dr3["Term"] = Convert.ToString(70 - Convert.ToInt32(v_age));
                    }
                    else
                    {
                        dr3["Term"] = Convert.ToString(Convert.ToInt32(v_trms));

                    }
                    dt3.Rows.Add(dr3);
                }
            }

            DataTable dt4 = new DataTable();
            dt4.Clear();
            dt4.Columns.Add("p_year");
            dt4.Columns.Add("prem_paid");
            dt4.Columns.Add("fund");
            dt4.Columns.Add("csv");
               dt4.Columns.Add("Donation");
            dt4.Columns.Add("DeathBenefit");
    

            DataTable dt44 = new DataTable();
            dt44.Clear();
            dt44.Columns.Add("p_year");
            dt44.Columns.Add("prem_paid");
            dt44.Columns.Add("fund");
            dt44.Columns.Add("csv");    
            dt44.Columns.Add("Donation");
            dt44.Columns.Add("DeathBenefit");
       
            DataTable dt55 = new DataTable();
            dt55.Clear();
            dt55.Columns.Add("p_year");
            dt55.Columns.Add("prem_paid");
            dt55.Columns.Add("fund");
            dt55.Columns.Add("csv");   
            dt55.Columns.Add("Donation");
            dt55.Columns.Add("DeathBenefit");
     


            DataTable dt3Per = new DataTable();
            dt3Per.Clear();
            dt3Per.Columns.Add("p_year");
            dt3Per.Columns.Add("prem_paid");
            dt3Per.Columns.Add("fund");
            dt3Per.Columns.Add("csv");
            dt3Per.Columns.Add("Donation");
            dt3Per.Columns.Add("DeathBenefit");
            


            double total_amt = 0;
            double fund_end = 0;
            double fund_end5 = 0;
        double TheOption = 0;


        int i = 0;
            DataSet dst_fund20_5Percentage = new DataSet();
            DataSet dst_fund20 = new DataSet();
            DataSet dst_fund20_3Percentage = new DataSet();
            DataSet dst_fund20_0 = new DataSet();
            DataSet dst_fund201 = new DataSet();

            Idikharcalc Idikhar_calc = new Idikharcalc();

            double EduWAmt1 = 0, EduWAmt2 = 0, EduWAmt3 = 0, EduWAmt4 = 0;
            int syear1 = 0, syear2 = 0, syear3 = 0, syear4 = 0;
            int Eyear1 = 0, Eyear2 = 0, Eyear3 = 0, Eyear4 = 0;
            double index1 = 0, index2 = 0, index3 = 0, index4 = 0;

            //my_contr.Text = my_contr.Text.Replace(",", string.Empty);

            int Syearchild1 = 0, Syearchild2 = 0, Syearchild3 = 0, Syearchild4 = 0;
            int Eyearchild1 = 0, Eyearchild2 = 0, Eyearchild3 = 0, Eyearchild4 = 0;
            int edu = 0;
            int edu1 = 0;
            int edu2 = 0;
            int edu3 = 0;
            int edu4 = 0;
            string Edu_Name1 = "";
            string Edu_Name2 = "";
            string Edu_Name3 = "";
            string Edu_Name4 = "";
            int cyear = System.DateTime.Now.Year;
            string physicalPath3 = HttpContext.Current.Request.MapPath(@"~\App_Data\dbhyat2.mdb");

        //salman 3 feb 2023
        //new
        //string cconn1 = ConfigurationManager.ConnectionStrings["Microsoft_Jet_OLEDB"].ConnectionString;

        //string cconn = cconn1 + physicalPath3 + " ";

        //old
        string cconn = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + physicalPath3 + " ";
        try
        {
                OleDbConnection myconnection = new OleDbConnection(cconn);
                string prod_query = "";

                OleDbCommand prod_mCmmd;
                OleDbDataReader prod_dr;
                myconnection.Open();
                prod_query = "select rate_disc from Nationality where nationality_nm ='" + Convert.ToString(nationality) + "' ";
                prod_mCmmd = new System.Data.OleDb.OleDbCommand(prod_query, myconnection);

                prod_dr = prod_mCmmd.ExecuteReader();
                prod_dr.Read();
                Nation_discount = 0;
                Nation_discount = Convert.ToInt16(prod_dr[0]);
                myconnection.Close();
                prod_mCmmd.Cancel();
            }
            catch
            {

            }
             

            OleDbConnection myconnection_5 = new OleDbConnection(sqlconn);
            OleDbCommand prod_mCmmd_5;
            string prod_sqry_5;
            if (myconnection_5.State == ConnectionState.Open)
            {
                myconnection_5.Close();
            }
            myconnection_5.Open();
            dst_education = new DataSet();
            prod_sqry_5 = "";
            prod_sqry_5 = "select * from  tbl_education where plan_id=" + mid + "";
            OleDbDataAdapter oledbAdapter1 = new OleDbDataAdapter(prod_sqry_5, myconnection_5);
            oledbAdapter1.Fill(dst_education);
            oledbAdapter1.Dispose();
                      myconnection_5.Close();
             
         
            Boolean non_resident = false;

            if (Session["bln_Non_Resident"] == "1")
            {
                non_resident = true;
                Nation_discount = 0;
            }
            else
            {
                non_resident = false;
            }
            double PBR = 0;
            double p_load = 0;
            double pptd_load = 0;
        double TotalMortality = 0;
        double TotalDonation = 0;

            if ((Convert.ToString(Session["Resident"]).ToUpper() == "INDIA") || (Convert.ToString(Session["Resident"]).ToUpper() == "PAKISTAN"))
            {
                p_load = 55;

                if (ptd_amt > 0)
                {
                    pptd_load = 55;
                }

            }
            else
            {
                p_load = 0;
            }








            try
            {
                try
                {
                    if (V_Freq == 0)
                    {
                        dst_fund20 = Idikhar_calc.cal_contribution_IdikharSecureSingle("SP+", 0, contri, v_curr, V_Freq, v_trms, v_age, v_gender, v_smoker, growthRate, v_sa, Nation_discount, pw, pw1, pw2, pw3, withdrawal1, withdrawal2, withdrawal3, rw, regYear, regwNo, regwAmt, freq, Woc, ci, ptd, hcb, adb, atpd, fib, 0, ci_amt, ptd_amt, hcb_amt, adb_amt, atpd_amt, fib_amt, fib_term, p_load, 0, 0, 0, 0, 0, pptd_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, edu, edu1, EduWAmt1, syear1, Eyear1, Syearchild1, Eyearchild1, index1, edu2, EduWAmt2, syear2, Eyear2, Syearchild2, Eyearchild2, index2, edu3, EduWAmt3, syear3, Eyear3, Syearchild3, Eyearchild3, index3, edu4, EduWAmt4, syear4, Eyear4, Syearchild4, Eyearchild4, index4, non_resident, Cterm);
                    }

                    else
                    {

                        dst_fund20 = Idikhar_calc.cal_contribution_IdikharSecure("SP+", 0, contri, v_curr, V_Freq, v_trms, v_age, v_gender, v_smoker, growthRate, v_sa, Nation_discount, pw, pw1, pw2, pw3, withdrawal1, withdrawal2, withdrawal3, rw, regYear, regwNo, regwAmt, freq, Woc, ci, ptd, hcb, adb, atpd, fib, 0, ci_amt, ptd_amt, hcb_amt, adb_amt, atpd_amt, fib_amt, fib_term, p_load, 0, 0, 0, 0, 0, pptd_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, edu, edu1, EduWAmt1, syear1, Eyear1, Syearchild1, Eyearchild1, index1, edu2, EduWAmt2, syear2, Eyear2, Syearchild2, Eyearchild2, index2, edu3, EduWAmt3, syear3, Eyear3, Syearchild3, Eyearchild3, index3, edu4, EduWAmt4, syear4, Eyear4, Syearchild4, Eyearchild4, index4, non_resident,Cterm);

                    }
                }
                catch
                {
                }
       


                if (V_Freq == 0)
                {
                    dst_fund20_5Percentage = Idikhar_calc.cal_contribution_IdikharSecureSingle("SP+", 0, contri, v_curr, V_Freq, v_trms, v_age, v_gender, v_smoker, 4, v_sa, Nation_discount, pw, pw1, pw2, pw3, withdrawal1, withdrawal2, withdrawal3, rw, regYear, regwNo, regwAmt, freq, Woc, ci, ptd, hcb, adb, atpd, fib, 0, ci_amt, ptd_amt, hcb_amt, adb_amt, atpd_amt, fib_amt, fib_term, p_load, 0, 0, 0, 0, 0, pptd_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, edu, edu1, EduWAmt1, syear1, Eyear1, Syearchild1, Eyearchild1, index1, edu2, EduWAmt2, syear2, Eyear2, Syearchild2, Eyearchild2, index2, edu3, EduWAmt3, syear3, Eyear3, Syearchild3, Eyearchild3, index3, edu4, EduWAmt4, syear4, Eyear4, Syearchild4, Eyearchild4, index4, non_resident, Cterm);

                }
                else
                {
                    dst_fund20_5Percentage = Idikhar_calc.cal_contribution_IdikharSecure("SP+", 0, contri, v_curr, V_Freq, v_trms, v_age, v_gender, v_smoker, 4, v_sa, Nation_discount, pw, pw1, pw2, pw3, withdrawal1, withdrawal2, withdrawal3, rw, regYear, regwNo, regwAmt, freq, Woc, ci, ptd, hcb, adb, atpd, fib, 0, ci_amt, ptd_amt, hcb_amt, adb_amt, atpd_amt, fib_amt, fib_term, p_load, 0, 0, 0, 0, 0, pptd_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, edu, edu1, EduWAmt1, syear1, Eyear1, Syearchild1, Eyearchild1, index1, edu2, EduWAmt2, syear2, Eyear2, Syearchild2, Eyearchild2, index2, edu3, EduWAmt3, syear3, Eyear3, Syearchild3, Eyearchild3, index3, edu4, EduWAmt4, syear4, Eyear4, Syearchild4, Eyearchild4, index4, non_resident, Cterm);

                }






                double total_NetCharge = 0;
                
                
                for (i =  0; i <= Convert.ToInt32(dst_fund20.Tables[0].Rows.Count);i++ )
                    {



                        if (V_Freq == 0)
                        {


                            DataRow dr4 = dt4.NewRow();
                            dr4["p_year"] = Convert.ToInt32(dst_fund20.Tables[0].Rows[i][0]);
                            dr4["prem_paid"] = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][1]).ToString("#,##0");
                            dr4["fund"] = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][2]).ToString("#,##0");
                            fund_end = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][2]);
                            dr4["csv"] = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][3]).ToString("#,##0");
                            dr4["Donation"] = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][5]).ToString("#,##0");
                            dr4["DeathBenefit"] = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][6]).ToString("#,##0");

                            fund_end5 = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][2]);

                            dt4.Rows.Add(dr4);






                            DataRow dr_Chart = dt_Chart.NewRow();
                            dr_Chart["Year"] = Convert.ToInt16(dst_fund20.Tables[0].Rows[i][0]);
                            dr_Chart["Contribution"] = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[0][1]);

                            if (i == 0)
                            {
                                dr_Chart["Invest"] = 100 - ((Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i]["NetCharge"]) / Convert.ToDouble((double)dst_fund20.Tables[0].Rows[0][1])) * 100);
                            }
                            else
                            {
                                dr_Chart["Contribution"] = 0;
                                dr_Chart["Invest"] = 0;
                            }
                            dr_Chart["ContributionPaid"] = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][1]);
                            dr_Chart["FundValue"] = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][2]);

                            dr_Chart["NetCharge"] = (Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i]["NetCharge"]) / Convert.ToDouble((double)dst_fund20.Tables[0].Rows[0][1])) * 100;
                            dr_Chart["NetCharges"] = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i]["NetCharge"]);
                            try
                            {
                                total_NetCharge = total_NetCharge + Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i]["NetCharge"]);
                                dr_Chart["TotalCharges"] = Convert.ToDouble((double)total_NetCharge);
                            }
                            catch
                            {

                            }



                            dt_Chart.Rows.Add(dr_Chart);



                            try
                            {
                                PBR = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i]["PBR"]);


                            }
                            catch
                            {

                            }

                            TotalFund = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][2]).ToString("#,##0");
                  
                      

                        }

                        else
                        {





                            if (i < v_trms)
                            {
                                DataRow dr4 = dt4.NewRow();
                                dr4["p_year"] = Convert.ToInt32(dst_fund20.Tables[0].Rows[i][0]);
                                dr4["prem_paid"] = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][1]).ToString("#,##0");
                                dr4["fund"] = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][2]).ToString("#,##0");
                                fund_end = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][2]);
                                dr4["csv"] = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][3]).ToString("#,##0");
                                dr4["Donation"] = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][5]).ToString("#,##0");
                                dr4["DeathBenefit"] = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][6]).ToString("#,##0");

                                fund_end5 = Convert.ToDouble((double)dst_fund20_5Percentage.Tables[0].Rows[i][2]);

                                dt4.Rows.Add(dr4);


                                if (i < Cterm)
                                {

                                    DataRow dr_Chart = dt_Chart.NewRow();
                                    dr_Chart["Year"] = Convert.ToInt16(dst_fund20.Tables[0].Rows[i][0]);
                                    dr_Chart["Contribution"] = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[0][1]);
                                    dr_Chart["ContributionPaid"] = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][1]);
                                    dr_Chart["FundValue"] = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][2]);
                                    dr_Chart["Invest"] = 100 - ((Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i]["NetCharge"]) / Convert.ToDouble((double)dst_fund20.Tables[0].Rows[0][1])) * 100);
                                    dr_Chart["NetCharge"] = (Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i]["NetCharge"]) / Convert.ToDouble((double)dst_fund20.Tables[0].Rows[0][1])) * 100;
                                    dr_Chart["NetCharges"] = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i]["NetCharge"]);

                                    try
                                    {
                                        total_NetCharge = total_NetCharge + Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i]["NetCharge"]);
                                        dr_Chart["TotalCharges"] = Convert.ToDouble((double)total_NetCharge);
                                    }
                                    catch
                                    {

                                    }


                                    dt_Chart.Rows.Add(dr_Chart);

                                }

                                else if (i < v_trms)
                                {

                                    DataRow dr_Chart = dt_Chart.NewRow();
                                    dr_Chart["Year"] = Convert.ToInt16(dst_fund20.Tables[0].Rows[i][0]);
                                    dr_Chart["Contribution"] = 0;
                                    dr_Chart["ContributionPaid"] = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][1]);
                                    dr_Chart["FundValue"] = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][2]);
                                    dr_Chart["Invest"] = 0;
                                    dr_Chart["NetCharge"] = (Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i]["NetCharge"]) / Convert.ToDouble((double)dst_fund20.Tables[0].Rows[0][1])) * 100;
                                    dr_Chart["NetCharges"] = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i]["NetCharge"]);

                                    try
                                    {
                                        total_NetCharge = total_NetCharge + Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i]["NetCharge"]);
                                        dr_Chart["TotalCharges"] = Convert.ToDouble((double)total_NetCharge);
                                    }
                                    catch
                                    {

                                    }


                                    dt_Chart.Rows.Add(dr_Chart);

                                }
                            }



                            try
                            {
                                PBR = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i]["PBR"]);


                            }
                            catch
                            {

                            }

                            TotalFund = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][2]).ToString("#,##0");
                        }

                        if (i == (v_trms-1))
                            {
                                TotalMortality = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][4]);
                                TotalDonation = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][8]);
                }
      


                    }
            }
            catch
            {
                
            }

            DataTable dt21 = new DataTable();
            dt21.Clear();
            DataRow dr21 = dt21.NewRow();

            DataTable dt22 = new DataTable();
            dt22.Clear();
            DataRow dr22 = dt22.NewRow();



            for (i = 1; i <= v_trms; i++)
            {

                dt21.Columns.Add("Year" + i);
                dr21["Year" + i] = i;



                dt22.Columns.Add("PlanPer" + i);
                dr22["PlanPer" + i] = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i-1][7]).ToString("#,##0") + "%"; 

            }



            dt21.Rows.Add(dr21);
            dt22.Rows.Add(dr22);




            try
            {
                try
                {
                    if (V_Freq == 0)
                    {
                        dst_fund20_0 = Idikhar_calc.cal_contribution_IdikharSecureSingle("SP+", 0, contri, v_curr, V_Freq, v_trms, v_age, v_gender, v_smoker, 0, v_sa, Nation_discount, pw, pw1, pw2, pw3, withdrawal1, withdrawal2, withdrawal3, rw, regYear, regwNo, regwAmt, freq, Woc, ci, ptd, hcb, adb, atpd, fib, 0, ci_amt, ptd_amt, hcb_amt, adb_amt, atpd_amt, fib_amt, fib_term, p_load, 0, 0, 0, 0, 0, pptd_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, edu, edu1, EduWAmt1, syear1, Eyear1, Syearchild1, Eyearchild1, index1, edu2, EduWAmt2, syear2, Eyear2, Syearchild2, Eyearchild2, index2, edu3, EduWAmt3, syear3, Eyear3, Syearchild3, Eyearchild3, index3, edu4, EduWAmt4, syear4, Eyear4, Syearchild4, Eyearchild4, index4, non_resident, Cterm);

                    }

                    else
                    {

                        dst_fund20_0 = Idikhar_calc.cal_contribution_IdikharSecure("SP+", 0, contri, v_curr, V_Freq, v_trms, v_age, v_gender, v_smoker, 0, v_sa, Nation_discount, pw, pw1, pw2, pw3, withdrawal1, withdrawal2, withdrawal3, rw, regYear, regwNo, regwAmt, freq, Woc, ci, ptd, hcb, adb, atpd, fib, 0, ci_amt, ptd_amt, hcb_amt, adb_amt, atpd_amt, fib_amt, fib_term, p_load, 0, 0, 0, 0, 0, pptd_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, edu, edu1, EduWAmt1, syear1, Eyear1, Syearchild1, Eyearchild1, index1, edu2, EduWAmt2, syear2, Eyear2, Syearchild2, Eyearchild2, index2, edu3, EduWAmt3, syear3, Eyear3, Syearchild3, Eyearchild3, index3, edu4, EduWAmt4, syear4, Eyear4, Syearchild4, Eyearchild4, index4, non_resident, Cterm);

                    }
                }
                catch
                {
                }
       
                if (V_Freq == 0)
                {
                   dst_fund20_3Percentage = Idikhar_calc.cal_contribution_IdikharSecureSingle("SP+", 0, contri, v_curr, V_Freq, v_trms, v_age, v_gender, v_smoker, 3, v_sa, Nation_discount, pw, pw1, pw2, pw3, withdrawal1, withdrawal2, withdrawal3, rw, regYear, regwNo, regwAmt, freq, Woc, ci, ptd, hcb, adb, atpd, fib, 0, ci_amt, ptd_amt, hcb_amt, adb_amt, atpd_amt, fib_amt, fib_term, p_load, 0, 0, 0, 0, 0, pptd_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, edu, edu1, EduWAmt1, syear1, Eyear1, Syearchild1, Eyearchild1, index1, edu2, EduWAmt2, syear2, Eyear2, Syearchild2, Eyearchild2, index2, edu3, EduWAmt3, syear3, Eyear3, Syearchild3, Eyearchild3, index3, edu4, EduWAmt4, syear4, Eyear4, Syearchild4, Eyearchild4, index4, non_resident, Cterm);

                }
                else
                {
                    dst_fund20_3Percentage = Idikhar_calc.cal_contribution_IdikharSecure("SP+", 0, contri, v_curr, V_Freq, v_trms, v_age, v_gender, v_smoker, 3, v_sa, Nation_discount, pw, pw1, pw2, pw3, withdrawal1, withdrawal2, withdrawal3, rw, regYear, regwNo, regwAmt, freq, Woc, ci, ptd, hcb, adb, atpd, fib, 0, ci_amt, ptd_amt, hcb_amt, adb_amt, atpd_amt, fib_amt, fib_term, p_load, 0, 0, 0, 0, 0, pptd_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, edu, edu1, EduWAmt1, syear1, Eyear1, Syearchild1, Eyearchild1, index1, edu2, EduWAmt2, syear2, Eyear2, Syearchild2, Eyearchild2, index2, edu3, EduWAmt3, syear3, Eyear3, Syearchild3, Eyearchild3, index3, edu4, EduWAmt4, syear4, Eyear4, Syearchild4, Eyearchild4, index4, non_resident, Cterm);

                }



                for (i = 0; i <= Convert.ToInt32(dst_fund20_0.Tables[0].Rows.Count); i++)
                {
                    if (i < v_trms)
                    {
                        DataRow dr44 = dt44.NewRow();
                        dr44["p_year"] = Convert.ToInt32(dst_fund20_0.Tables[0].Rows[i][0]);
                        dr44["prem_paid"] = Convert.ToDouble((double)dst_fund20_0.Tables[0].Rows[i][1]).ToString("#,##0");
                        dr44["fund"] = Convert.ToDouble((double)dst_fund20_0.Tables[0].Rows[i][2]).ToString("#,##0");
                         dr44["csv"] = Convert.ToDouble((double)dst_fund20_0.Tables[0].Rows[i][3]).ToString("#,##0");
                        dr44["Donation"] = Convert.ToDouble((double)dst_fund20_0.Tables[0].Rows[i][5]).ToString("#,##0");
                       dr44["DeathBenefit"] = Convert.ToDouble((double)dst_fund20_0.Tables[0].Rows[i][6]).ToString("#,##0");          
                        dt44.Rows.Add(dr44);

                              }

             


                }
            }
            catch
            {

            }


            try
            {

                // 3 Percentage

                for (i = 0; i <= Convert.ToInt32(dst_fund20_3Percentage.Tables[0].Rows.Count); i++)
                {
                    if (i < v_trms)
                    {
                        DataRow dr44 = dt3Per.NewRow();
                        dr44["p_year"] = Convert.ToInt32(dst_fund20_3Percentage.Tables[0].Rows[i][0]);
                        dr44["prem_paid"] = Convert.ToDouble((double)dst_fund20_3Percentage.Tables[0].Rows[i][1]).ToString("#,##0");
                        dr44["fund"] = Convert.ToDouble((double)dst_fund20_3Percentage.Tables[0].Rows[i][2]).ToString("#,##0");
                        dr44["csv"] = Convert.ToDouble((double)dst_fund20_3Percentage.Tables[0].Rows[i][3]).ToString("#,##0");
                        dr44["Donation"] = Convert.ToDouble((double)dst_fund20_3Percentage.Tables[0].Rows[i][5]).ToString("#,##0");
                        dr44["DeathBenefit"] = Convert.ToDouble((double)dst_fund20_3Percentage.Tables[0].Rows[i][6]).ToString("#,##0");
                        dt3Per.Rows.Add(dr44);

                    }




                }

            }
            catch
            {

            }






            try
            {

                if (V_Freq == 0)
                {
                    dst_fund201 = Idikhar_calc.cal_contribution_IdikharSecureSingle("SP+", 0, contri, v_curr, V_Freq, v_trms, v_age, v_gender, v_smoker, growthRate, v_sa, Nation_discount, pw, pw1, pw2, pw3, withdrawal1, withdrawal2, withdrawal3, rw, regYear, regwNo, regwAmt, freq, Woc, ci, ptd, hcb, adb, atpd, fib, 0, ci_amt, ptd_amt, hcb_amt, adb_amt, atpd_amt, fib_amt, fib_term, p_load, 0, 0, 0, 0, 0, pptd_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, edu, edu1, EduWAmt1, syear1, Eyear1, Syearchild1, Eyearchild1, index1, edu2, EduWAmt2, syear2, Eyear2, Syearchild2, Eyearchild2, index2, edu3, EduWAmt3, syear3, Eyear3, Syearchild3, Eyearchild3, index3, edu4, EduWAmt4, syear4, Eyear4, Syearchild4, Eyearchild4, index4, non_resident, Cterm);

                }
                else
                {
                    dst_fund201 = Idikhar_calc.cal_contribution_IdikharSecure("SP+", 0, contri, v_curr, V_Freq, v_trms, v_age, v_gender, v_smoker, growthRate, v_sa, Nation_discount, pw, pw1, pw2, pw3, withdrawal1, withdrawal2, withdrawal3, rw, regYear, regwNo, regwAmt, freq, Woc, ci, ptd, hcb, adb, atpd, fib, 0, ci_amt, ptd_amt, hcb_amt, adb_amt, atpd_amt, fib_amt, fib_term, p_load, 0, 0, 0, 0, 0, pptd_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, edu, edu1, EduWAmt1, syear1, Eyear1, Syearchild1, Eyearchild1, index1, edu2, EduWAmt2, syear2, Eyear2, Syearchild2, Eyearchild2, index2, edu3, EduWAmt3, syear3, Eyear3, Syearchild3, Eyearchild3, index3, edu4, EduWAmt4, syear4, Eyear4, Syearchild4, Eyearchild4, index4, non_resident, Cterm);

                }

         
             
            }
            catch
            {

            }


            try
            {

                for (i = 0; i <= Convert.ToInt32(dst_fund201.Tables[0].Rows.Count); i++)
                {
                    if (i < v_trms)
                    {
                        DataRow dr4 = dt55.NewRow();
                        dr4["p_year"] = Convert.ToInt32(dst_fund201.Tables[0].Rows[i][0]);
                        dr4["prem_paid"] = Convert.ToDouble((double)dst_fund201.Tables[0].Rows[i][7]).ToString("#,##0") + "%";
                        dr4["fund"] = Convert.ToDouble((double)dst_fund201.Tables[0].Rows[i][4]).ToString("#,##0");
                        dr4["csv"] = Convert.ToDouble((double)dst_fund201.Tables[0].Rows[i][3]).ToString("#,##0");
                        dr4["Donation"] = 0;
                        dr4["DeathBenefit"] = 0;          
                        dt55.Rows.Add(dr4);


                    }


                }
            }
            catch
            {

            }







            DataTable dt5 = new DataTable();
            dt5.Clear();
            dt5.Columns.Add("MedicalReqs");

            if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["Smoker"]) == 1)
            {
                smoker1 = "Y";
            }
            else
            {
                smoker1 = "N";
            }













           
            DataSet dst_grw = new DataSet();
            dst_grw.Clear();
          

            DataTable dt200 = new DataTable();
      DataSet dst_FundGrw = new DataSet();
      DataSet dst_FundGrw100 = new DataSet();
            dt200.Clear();
            dt200.Columns.Add("Age");
            dt200.Columns.Add("Total");
            dt200.Columns.Add("G3");
            dt200.Columns.Add("G5");
            dt200.Columns.Add("G7");

            DataTable dt210 = new DataTable();
            dt210.Clear();
            dt210.Columns.Add("Age");
            dt210.Columns.Add("Total");
            dt210.Columns.Add("G3");
            dt210.Columns.Add("G5");
            dt210.Columns.Add("G7");
            DataTable dt23 = new DataTable();
            dt23.Clear();
            dt23.Columns.Add("Age");
            dt23.Columns.Add("Total");
            dt23.Columns.Add("Fund");

            DataTable dt25 = new DataTable();
            dt25.Clear();
            dt25.Columns.Add("Age");
            dt25.Columns.Add("Total");
            dt25.Columns.Add("Fund");

            DataTable dt27 = new DataTable();
            dt27.Clear();
            dt27.Columns.Add("Age");
            dt27.Columns.Add("Total");
            dt27.Columns.Add("Fund");




        

           




            double msum_value = 0;
         

            if (v_curr == "USD")
            {
                msum_value = (v_sa + (fib_amt * 12 * fib_term * 0.5)) * 3.671;

            }
            else
            {
                msum_value = (v_sa + (fib_amt * 12 * fib_term * 0.5));
            }

            Termcalc med = new Termcalc();

            if ((Session["Resident"].ToString().ToUpper()) == "INDIA" || (Session["Resident"].ToString().ToUpper()) == "PAKISTAN")
            {
                DataRow dr5 = dt5.NewRow();
                dr5["MedicalReqs"] = "* Medical underwriting requirements would be provided by SALAMA";
                dt5.Rows.Add(dr5);
            }
            else
            {

                dstMed = med.Medical(v_age, msum_value, "IPR", smoker1);

                if (dstMed.Tables[0].Rows.Count > 0)
                {
                    for (int j = 0; j <= dstMed.Tables[0].Rows.Count - 1; j++)
                    {
                        DataRow dr5 = dt5.NewRow();
                        dr5["MedicalReqs"] = j + 1 + ")  " + dstMed.Tables[0].Rows[j][0];
                        dt5.Rows.Add(dr5);
                    }
                    DataRow dr6 = dt5.NewRow();
                    dr6["MedicalReqs"] = "* SALAMA reserves the right to call for any additional medical if deemed necessary";
                    dt5.Rows.Add(dr6);
                }
                else
                {
                    DataRow dr5 = dt5.NewRow();
                    dr5["MedicalReqs"] = "1) No Medical Examination Required";
                    dt5.Rows.Add(dr5);

                    DataRow dr6 = dt5.NewRow();
                    dr6["MedicalReqs"] = "* SALAMA reserves the right to call for any additional medical if deemed necessary";
                    dt5.Rows.Add(dr6);
                }
            }
            DateTime valid_date, curr_date, curr_date1;
            DateTime str_validdate = DateTime.Today;
            try
            {                
                valid_date = DateTime.Now.AddMonths(1);

            curr_date = (Convert.ToDateTime(dst_dt.Tables[0].Rows[0]["bdate"]).AddYears(v_age));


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

            else if  ((curr_date <= DateTime.Today) && (curr_date.Year==DateTime.Today.Year))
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

            reportViewer1.Reset();
        string strPath;

        if (V_Freq == 0)
        {
          strPath = Server.MapPath("~/IdikharSecure/IdikharReport/IdikharPlusSecureSingleIA.rdlc");
   
        }
        else
        {
            strPath = Server.MapPath("~/IdikharSecure/IdikharReport/IdikharPlusSecureIA.rdlc");
        }

    

        
     
            reportViewer1.LocalReport.ReportPath = strPath;
            reportViewer1.ProcessingMode = ProcessingMode.Local;

            ReportDataSource datasource = new ReportDataSource("CoveredMemberDetails", dt);
            ReportDataSource datasource1 = new ReportDataSource("IdSecureContribution", dt2);
            ReportDataSource datasource2 = new ReportDataSource("Benefits", dt3);
            ReportDataSource datasource3 = new ReportDataSource("IdikharFundGrowth", dt4);
            ReportDataSource datasource4 = new ReportDataSource("MedicalRequirements", dt5);
            ReportDataSource datasource5 = new ReportDataSource("IdikharFundGrowth2", dt44);
            ReportDataSource datasource6 = new ReportDataSource("dstIdikharSCBPlanYr", dt21);
            ReportDataSource datasource7 = new ReportDataSource("dstIdikharSCBPlanPer", dt22);
            ReportDataSource datasource8 = new ReportDataSource("IdikharFundGrowth5", dt55);
            ReportDataSource datasource15 = new ReportDataSource("PlanCharges", dt_Chart);
            ReportDataSource datasource9 = new ReportDataSource("IdikharFundGrowth3", dt3Per);


            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(datasource);
            reportViewer1.LocalReport.DataSources.Add(datasource1);
            reportViewer1.LocalReport.DataSources.Add(datasource2);
            reportViewer1.LocalReport.DataSources.Add(datasource3);
            reportViewer1.LocalReport.DataSources.Add(datasource4);
            reportViewer1.LocalReport.DataSources.Add(datasource5);
            reportViewer1.LocalReport.DataSources.Add(datasource6);
            reportViewer1.LocalReport.DataSources.Add(datasource7);
            reportViewer1.LocalReport.DataSources.Add(datasource8);
            reportViewer1.LocalReport.DataSources.Add(datasource15);
            reportViewer1.LocalReport.DataSources.Add(datasource9);



            string strLoad = "";

            if (Convert.ToInt16(Session["Resident_Id"]) != 0)
            {
                strLoad = " NR Illustration.";

            }

                ReportParameter[] parameters = new ReportParameter[21];

                if (PBR > 10)
                {

                    parameters[0] = new ReportParameter("hidden", "true");
                    //       reportViewer1.LocalReport.SubreportProcessing += new SubreportProcessingEventHandler(Subreport);
                }
                else
                {
                    parameters[0] = new ReportParameter("hidden", "false");
                }

             //   if (withdraw_bln == 1)
             //   {
             //       parameters[0] = new ReportParameter("hidden", "false");
             ////       reportViewer1.LocalReport.SubreportProcessing += new SubreportProcessingEventHandler(Subreport);
             //   }
             //   else
             //   {
             //       parameters[0] = new ReportParameter("hidden", "true");
             //   }

                parameters[1] = new ReportParameter("growthValue", growthRate + "%");

                if (regular_bln == 1)
                {
                    parameters[2] = new ReportParameter("Reghidden", "false");
               //     reportViewer1.LocalReport.SubreportProcessing += new SubreportProcessingEventHandler(SubReg);
                }
                else
                {
                    parameters[2] = new ReportParameter("Reghidden", "true");
                }
                StringBuilder sb = new StringBuilder();
                sb.Append(db_func.GetRandomNumber(30, 90));
                sb.Append(db_func.GetRandomNumber(12, 56));
                sb.Append(db_func.GetRandomNumber(9, 19));
                sb.Append(db_func.GetRandomNumber(7, 45));
         
        //try
        //{
        //    illustID = Session["disb_uid"].ToString().ToLower() + "- " + "Web " + "- " + db_func.Illust_Version + "." + sb.ToString();
        //}
        //catch
        //{
        //    illustID = "Web " + "- " + db_func.Illust_Version + "." + sb.ToString();  
        //}
                

                string Query_str;
                double bonus = 0;
                double bonus_amt = 0;
        double Total_contribution_amt = 0;

                DBaccess_Idikhar obj_DBaccess_Idikar = new DBaccess_Idikhar();
                try
                {
                    Query_str = "";
                    Query_str = "select bonus from Bonus where  Currency='" + v_curr + "' and From_Amt <= " + contri + " and To_Amt >=" + contri + " and Frequency='" + V_Freq + "' ";
                    bonus = (double)obj_DBaccess_Idikar.getValuedouble(Query_str) / 100;
                }
                catch
                {
                }
        //****************************************************************************************************************************
        //  bonus_amt = contri * bonus * V_Freq * v_trms;


                if (V_Freq >0)
                {
                    Total_contribution_amt = (contri * V_Freq * Cterm) - TotalDonation;
                }
                else
                {
                    Total_contribution_amt = contri - TotalDonation;
                }
      



        parameters[3] = new ReportParameter("fundend", Convert.ToString(fund_end.ToString("#,##0")));

        //****************************************************************************************************************************
        parameters[4] = new ReportParameter("fundend5", Convert.ToString(TotalDonation.ToString("#,##0")));
                parameters[5] = new ReportParameter("bonus_val", Convert.ToString(Total_contribution_amt.ToString("#,##0")));

        //*****************************************************************************************************************************

    
                parameters[6] = new ReportParameter("Fundgrw", "true");
                parameters[7] = new ReportParameter("Fundgrw100", "true");

                string option =Convert.ToString(Total_contribution_amt.ToString("#,##0"));
                string totalD = Convert.ToString(TotalDonation.ToString("#,##0"));

                string planCode = "";
            if (V_Freq==0)
            {
                planCode="IPS2-S";
            }
            else
            {
                planCode = "IPS2";
            }

           
                double GrandTotalEdu = 0;

                parameters[8] = new ReportParameter("GrdTotal", TotalFund.ToString());//Session["GrandTotalEdu"].ToString());
                parameters[9] = new ReportParameter("illustID", illustID);
                parameters[10] = new ReportParameter("Validity", str_validdate.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture));
                parameters[11] = new ReportParameter("Load", strLoad);
                parameters[12] = new ReportParameter("PlanYear20", "x");
                parameters[13] = new ReportParameter("Percent", planCode);
                parameters[14] = new ReportParameter("PlanYear20AR", "x");
                parameters[15] = new ReportParameter("option", option);
                parameters[16] = new ReportParameter("totalDonation", totalD);

                if (Session["Distributor"].ToString()=="1")
                {
                    //by salman 7 sep 2023 for Banque MISR
                    string Bankname = Session["disb_uid"].ToString().ToUpper();
                    string Sql_conn = ConfigurationManager.ConnectionStrings["web_illustrateConnectionString"].ConnectionString;

                    SqlConnection myConnection = new SqlConnection();
                    SqlCommand myCommand;
                    SqlDataReader dr12;
                    String sqlquery;

                    myConnection = new SqlConnection(Sql_conn);
                    if (myConnection.State == ConnectionState.Open)
                    {
                        myConnection.Close();
                    }

                    myConnection.Open();

                    if (V_Freq == 0)
                    {
                        sqlquery = "select BRS_NARRATION from BUSINESS_RULE_SETUP where BRS_DESC = 'IdikharPlus Secure referral fee payable single' And AccountCode ='" + Session["disb_uid"].ToString().ToLower() + "'";
                    }
                    else
                    {
                        sqlquery = "select BRS_NARRATION from BUSINESS_RULE_SETUP where BRS_DESC = 'IdikharPlus Secure referral fee payable regular' And AccountCode ='" + Session["disb_uid"].ToString().ToLower() + "'";
                    }

                    myCommand = new SqlCommand(sqlquery, myConnection);
                    dr12 = myCommand.ExecuteReader();
                    dr12.Read();

                    if (dr12.HasRows == true)
                    {

                        if (V_Freq == 0)
                        {
                            parameters[17] = new ReportParameter("CommissionsEng", " - The referral fee payable to the Bank is  " + dr12[0] + "  of the Single Contribution which is payable in year one.");
                            parameters[18] = new ReportParameter("CommissionsAr", "رسوم الإحالة المستحقة للمصرف هي 4 " + dr12[0] + "  من المساهمة الوحيدة و تدفع في السنة الأولى");
                        }
                        else
                        {
                            Double persentage = Convert.ToDouble(dr12[0]);
                            //v_trms = persentage * v_trms;
                            parameters[17] = new ReportParameter("CommissionsEng", " - The referral fee payable to the Bank is " + persentage *  v_trms + " % of First Year Annual Contribution which is payable in year one.");
                            parameters[18] = new ReportParameter("CommissionsAr", "رسوم الإحالة المستحقة للمصرف هي  " + persentage * v_trms + "٪ من مساهمة السنة الأولى السنوية و تدفع في السنة الأولى");
                        }
                    }
                    else
                    {
                        if ((Session["disb_uid"].ToString().ToUpper() == "EIB") || (Session["disb_uid"].ToString().ToUpper() == "EIBREF"))
                        {
                            if (V_Freq == 0)
                            {
                                parameters[17] = new ReportParameter("CommissionsEng", " -The referral fee payable to the Bank is 1.8% of the Single Contribution which is payable in year one.");
                                parameters[18] = new ReportParameter("CommissionsAr", "رسوم الإحالة المستحقة للمصرف هي 1.8٪ من المساهمة الوحيدة و تدفع في السنة الأولى");

                            }
                            else
                            {
                                parameters[17] = new ReportParameter("CommissionsEng", " - The referral fee payable to the Bank is " + 2.7 * v_trms + " % of First Year Annual Contribution which is payable in year one.");
                                parameters[18] = new ReportParameter("CommissionsAr", "رسوم الإحالة المستحقة للمصرف هي  " + 2.7 * v_trms + "٪ من مساهمة السنة الأولى السنوية و تدفع في السنة الأولى");

                            }
                        }
                        else if ((Session["disb_uid"].ToString().ToUpper() == "ENBD") || (Session["disb_uid"].ToString().ToUpper() == "ENBDREF"))
                        {
                            if (V_Freq == 0)
                            {
                                parameters[17] = new ReportParameter("CommissionsEng", " - The referral fee payable to the Bank is 4% of the Single Contribution which is payable in year one.");
                                parameters[18] = new ReportParameter("CommissionsAr", "رسوم الإحالة المستحقة للمصرف هي 4٪ من المساهمة الوحيدة و تدفع في السنة الأولى");
                            }
                            else
                            {
                                // old 22 august 2023
                                //parameters[17] = new ReportParameter("CommissionsEng", " - The referral fee payable to the Bank is " + 2 * v_trms + " % of First Year Annual Contribution which is payable in year one.");
                                //parameters[18] = new ReportParameter("CommissionsAr", "رسوم الإحالة المستحقة للمصرف هي  " + 2 * v_trms + "٪ من مساهمة السنة الأولى السنوية و تدفع في السنة الأولى");
                                // 22 august 2023 by salman 
                                parameters[17] = new ReportParameter("CommissionsEng", " - The referral fee payable to the Bank is " + 1.8 * v_trms + " % of First Year Annual Contribution which is payable in year one.");
                                parameters[18] = new ReportParameter("CommissionsAr", "رسوم الإحالة المستحقة للمصرف هي  " + 1.8 * v_trms + "٪ من مساهمة السنة الأولى السنوية و تدفع في السنة الأولى");
                            }
                        }
                        else
                        {
                            if (V_Freq == 0)
                            {
                                parameters[17] = new ReportParameter("CommissionsEng", " - The total maximum Commission payable to the distributor is 4.5% of the Single Contribution which is payable in year one.");
                                parameters[18] = new ReportParameter("CommissionsAr", "الحد الأقصى للعمولة المستحقة للموزع هو 4.5٪ من المساهمة الوحيدة و تدفع في السنة الأولى");
                            }
                            else
                            {
                                parameters[17] = new ReportParameter("CommissionsEng", " - The total maximum Commission payable to the distributor is " + v_trms * 4.5 + " % of First Year Annual Contribution out of which " + v_trms * 4.5 * 0.5 + " % is payable in year one and the remaining " + v_trms * 4.5 * 0.5 + " % is paid over the Contribution Payment Term.");
                                parameters[18] = new ReportParameter("CommissionsAr", "الحد الأقصى للعمولة المستحقة للموزع هو " + v_trms * 4.5 + "٪ من مساهمة السنة الأولى السنوية منها " + v_trms * 4.5 * 0.5 + "٪  تدفع في السنة الأولى وباقي" + v_trms * 4.5 * 0.5 + "٪  تدفع على مدى فترة سداد الاشتراكات.");
                            }
                        }
                    }
                }
                else
                {
                    if (V_Freq == 0)
                    {
                        parameters[17] = new ReportParameter("CommissionsEng", "");
                        parameters[18] = new ReportParameter("CommissionsAr","");

                    }
                    else
                    {
                        parameters[17] = new ReportParameter("CommissionsEng","");
                        parameters[18] = new ReportParameter("CommissionsAr", "");

                    }

                }
                if ((Session["disb_uid"].ToString().ToUpper() == "EIB") || (Session["disb_uid"].ToString().ToUpper() == "EIBREF") || (Session["disb_uid"].ToString().ToUpper() == "ENBD") || (Session["disb_uid"].ToString().ToUpper() == "ENBDREF"))
                {
                    parameters[19] = new ReportParameter("BankResp", "<b>Bank Responsibility: </b> The Bank refers its Eligible Customers who want to apply for a Takaful Product to Salama to offer and sell its Takaful Products and Takaful related services to such customers.");
                    parameters[20] = new ReportParameter("BankRespAr", "<b>مسؤولية البنك:</b> يحيل البنك عملائه المؤهلين الذين يرغبون في التقدم بطلب للحصول على منتج تكافل إلى شركة سلامة لعرض وبيع منتجات التكافل والخدمات المتعلقة بالتكافل لهؤلاء العملاء.");
                }

                else
                {
                    parameters[19] = new ReportParameter("BankResp", "<b>Distributor Responsibility: </b> The Distributor shall act as marketing channel for SALAMA and refer its Customers who want to apply for the Takaful Product and submit all such reports, statements, information or documents of its Customer as may reasonably be required by the provisions to SALAMA.");
                    parameters[20] = new ReportParameter("BankRespAr", "<b>مسؤولية الموزع:</b> يجب أن يعمل الموزع كقناة تسويقية لشركة سلامة ويحيل عملائه الذين يرغبون في التقدم بطلب للحصول على منتج التكافل وتقديم جميع التقارير أو البيانات أو المعلومات أو المستندات لزبائنهم التي قد تكون مطلوبة بشكل معقول بموجب الأحكام إلى شركة سلامة.");

                }
          
                reportViewer1.LocalReport.SetParameters(parameters);


           
            string rpt_path = "";
            string rpt_FileName = "";
            try
            {
                System.IO.DirectoryInfo dir = new DirectoryInfo(Server.MapPath("~/IdikharSecure/Output"));

                if (dir.Exists)
                {

                    rpt_path = Server.MapPath("~/IdikharSecure/Output");
                }

                else
                {
                    rpt_path = Server.MapPath("~/IdikharSecure/Output");
                    Directory.CreateDirectory(rpt_path);
                }
            }
            catch
            {
            }

           

           
            string rpt_path2 = Server.MapPath("~/IdikharSecure/doc/");
            rpt_path += @"\" + sb.ToString() + ".pdf";
            rpt_path2 += @"\" + sb.ToString() + ".pdf";
            try
            {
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
            }
            catch(Exception ex)
            {

            }
            double sum_value = 0;
            double sum_value2 = 0;
            double Finacial_sum = 0;

            if (fib == 1)
            {
                sum_value = (v_sa + ((double)fib_amt * 12 * fib_term * 0.5));
            }
            else
            {
                sum_value = v_sa;
            }

            if (sum_value >= sum_value2)
            {
                Finacial_sum = sum_value;
            }
            else
            {
                Finacial_sum = sum_value2;
            }

         
        try
        {
            string str = "select Resident_Exclu from Nationality ";
            string Condition = "nationality_nm ='" + nationality + "'";
            Resident_exclu = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);



            if (Resident_exclu == 0)
            {
                str = "select Resident_Exclu from Nationality ";
                Condition = "nationality_nm ='" + country + "'";
                Resident_exclu = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);

            }
           
        }
        catch
        {

        }


        try
        {
            FileInfo fileinformation;
            string sDirectory = Server.MapPath("~/IdikharSecure/Merge");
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
            string sDirectory = Server.MapPath("~/IdikharSecure/Output");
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
            string sDirectory = Server.MapPath("~/IdikharSecure/doc");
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

            string random = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();
            string path3 = Server.MapPath("~/IdikharSecure/Merge/" + @"\" + random + ".pdf");
            string country_Res = Session["Resident"].ToString().ToUpper();


        //***********************************************************************
       // ADIB

        //***********************************************************************

            if (Session["disb_uid"].ToString().ToUpper() == "ADIB")
            {

                if ((v_age) < 21)
                {
                    if (country_Res != "UAE")
                    {

                        if ((country_Res == "INDIA") || (country_Res == "PAKISTAN"))
                        {

                            if (Resident_exclu == 1)
                            {

                                string[] inputFiles = new String[9];

                                inputFiles[0] = rpt_path2;
                                inputFiles[1] = Convert.ToString(Session["travel_Res_path"]);
                                inputFiles[2] = Server.MapPath("~/IdikharSecure/Reports/FINANCE.pdf");
                                inputFiles[3] = Server.MapPath("~/IdikharSecure/Reports/TRAVEL.pdf");
                                inputFiles[4] = Server.MapPath("~/IdikharSecure/Reports/KYC.pdf");
                                inputFiles[5] = Server.MapPath("~/IdikharSecure/Reports/Amendment.pdf");
                                inputFiles[6] = Server.MapPath("~/IdikharSecure/Reports/General.pdf");
                                inputFiles[7] = Server.MapPath("~/IdikharSecure/Reports/Legal.pdf");
                                inputFiles[8] = Server.MapPath("~/IdikharSecure/Reports/Terms_Secure.pdf");
                                PdfMerge.MergeFiles(path3, inputFiles);
                            }
                            else
                            {
                                string[] inputFiles = new String[8];

                                inputFiles[0] = rpt_path2;
                                inputFiles[1] = Server.MapPath("~/IdikharSecure/Reports/FINANCE.pdf");
                                inputFiles[2] = Server.MapPath("~/IdikharSecure/Reports/TRAVEL.pdf");
                                inputFiles[3] = Server.MapPath("~/IdikharSecure/Reports/KYC.pdf");
                                inputFiles[4] = Server.MapPath("~/IdikharSecure/Reports/Amendment.pdf");
                                inputFiles[5] = Server.MapPath("~/IdikharSecure/Reports/General.pdf");
                                inputFiles[6] = Server.MapPath("~/IdikharSecure/Reports/Legal.pdf");
                                inputFiles[7] = Server.MapPath("~/IdikharSecure/Reports/Terms_Secure.pdf");
                                PdfMerge.MergeFiles(path3, inputFiles);
                            }



                        }

                        else
                        {


                            if (Resident_exclu == 1)
                            {
                                string[] inputFiles = new String[8];



                                inputFiles[0] = rpt_path2;
                                inputFiles[1] = Convert.ToString(Session["travel_Res_path"]);
                                inputFiles[2] = Server.MapPath("~/IdikharSecure/Reports/FINANCE.pdf");
                                inputFiles[3] = Server.MapPath("~/IdikharSecure/Reports/TRAVEL.pdf");
                                inputFiles[4] = Server.MapPath("~/IdikharSecure/Reports/KYC.pdf");
                                inputFiles[5] = Server.MapPath("~/IdikharSecure/Reports/General.pdf");
                                inputFiles[6] = Server.MapPath("~/IdikharSecure/Reports/Legal.pdf");
                                inputFiles[7] = Server.MapPath("~/IdikharSecure/Reports/Terms_Secure.pdf");
                                PdfMerge.MergeFiles(path3, inputFiles);

                            }
                            else
                            {
                                string[] inputFiles = new String[7];

                                inputFiles[0] = rpt_path2;
                                inputFiles[1] = Server.MapPath("~/IdikharSecure/Reports/FINANCE.pdf");
                                inputFiles[2] = Server.MapPath("~/IdikharSecure/Reports/TRAVEL.pdf");
                                inputFiles[3] = Server.MapPath("~/IdikharSecure/Reports/KYC.pdf");
                                inputFiles[4] = Server.MapPath("~/IdikharSecure/Reports/General.pdf");
                                inputFiles[5] = Server.MapPath("~/IdikharSecure/Reports/Legal.pdf");
                                inputFiles[6] = Server.MapPath("~/IdikharSecure/Reports/Terms_Secure.pdf");
                                PdfMerge.MergeFiles(path3, inputFiles);
                            }
                        }

                        string randomFname = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();

                        string filePath = Server.MapPath("~/IdikharSecure/Output/" + @"\" + randomFname + ".pdf");

                        System.IO.File.Copy(path3, filePath);


                        rpt_path = filePath;
                    }


                    else if (((v_curr == "USD") && (sum_value > 2000000)) || ((v_curr == "AED") && (Finacial_sum > 7342000)))
                    {


                        if (Resident_exclu == 1)
                        {
                            string[] inputFiles = new String[6];



                            inputFiles[0] = rpt_path2;
                            inputFiles[1] = Server.MapPath("~/IdikharSecure/Reports/FINANCE.pdf");
                            inputFiles[2] = Server.MapPath("~/IdikharSecure/Reports/TRAVEL.pdf");
                            inputFiles[3] = Convert.ToString(Session["travel_Res_path"]);
                            inputFiles[4] = Server.MapPath("~/IdikharSecure/Reports/Legal.pdf");
                            inputFiles[5] = Server.MapPath("~/IdikharSecure/Reports/Terms_Secure.pdf");
                            PdfMerge.MergeFiles(path3, inputFiles);

                        }
                        else
                        {
                            string[] inputFiles = new String[5];



                            inputFiles[0] = rpt_path2;
                            inputFiles[1] = Server.MapPath("~/IdikharSecure/Reports/FINANCE.pdf");
                            inputFiles[2] = Server.MapPath("~/IdikharSecure/Reports/TRAVEL.pdf");
                            inputFiles[3] = Server.MapPath("~/IdikharSecure/Reports/Legal.pdf");
                            inputFiles[4] = Server.MapPath("~/IdikharSecure/Reports/Terms_Secure.pdf");
                            PdfMerge.MergeFiles(path3, inputFiles);
                        }


                        string randomFname = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();

                        string filePath = Server.MapPath("~/IdikharSecure/Output/" + @"\" + randomFname + ".pdf");

                        System.IO.File.Copy(path3, filePath);


                        rpt_path = filePath;
                    }

                    else
                    {

                        if (Resident_exclu == 1)
                        {
                            string[] inputFiles = new String[5];

                            inputFiles[0] = rpt_path2;
                            inputFiles[1] = Convert.ToString(Session["travel_Res_path"]);
                            inputFiles[2] = Server.MapPath("~/IdikharSecure/Reports/Legal.pdf");
                            inputFiles[3] = Server.MapPath("~/IdikharSecure/Reports/TRAVEL.pdf");
                            inputFiles[4] = Server.MapPath("~/IdikharSecure/Reports/Terms_Secure.pdf");

                            PdfMerge.MergeFiles(path3, inputFiles);
                            string randomName = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();
                            string filePath = Server.MapPath("~/IdikharSecure/Output/" + @"\" + randomName + ".pdf");       // path3 + @"\" + randomName + ".pdf";

                            System.IO.File.Copy(path3, filePath);


                            rpt_path = filePath;
                        }
                        else
                        {
                            string[] inputFiles = new String[4];

                            inputFiles[0] = rpt_path2;
                            inputFiles[1] = Server.MapPath("~/IdikharSecure/Reports/Legal.pdf");
                            inputFiles[2] = Server.MapPath("~/IdikharSecure/Reports/TRAVEL.pdf");
                            inputFiles[3] = Server.MapPath("~/IdikharSecure/Reports/Terms_Secure.pdf");

                            PdfMerge.MergeFiles(path3, inputFiles);
                            string randomName = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();
                            string filePath = Server.MapPath("~/IdikharSecure/Output/" + @"\" + randomName + ".pdf");       // path3 + @"\" + randomName + ".pdf";

                            System.IO.File.Copy(path3, filePath);


                            rpt_path = filePath;
                        }

                    }
                }
                else
                {
                    if (country_Res != "UAE")
                    {

                        if ((country_Res == "INDIA") || (country_Res == "PAKISTAN"))
                        {

                            if (Resident_exclu == 1)
                            {

                                string[] inputFiles = new String[8];

                                inputFiles[0] = rpt_path2;
                                inputFiles[1] = Convert.ToString(Session["travel_Res_path"]);
                                inputFiles[2] = Server.MapPath("~/IdikharSecure/Reports/FINANCE.pdf");
                                inputFiles[3] = Server.MapPath("~/IdikharSecure/Reports/TRAVEL.pdf");
                                inputFiles[4] = Server.MapPath("~/IdikharSecure/Reports/KYC.pdf");
                                inputFiles[5] = Server.MapPath("~/IdikharSecure/Reports/Amendment.pdf");
                                inputFiles[6] = Server.MapPath("~/IdikharSecure/Reports/General.pdf");
                                inputFiles[7] = Server.MapPath("~/IdikharSecure/Reports/Terms_Secure.pdf");
                                PdfMerge.MergeFiles(path3, inputFiles);
                            }
                            else
                            {
                                string[] inputFiles = new String[7];

                                inputFiles[0] = rpt_path2;
                                inputFiles[1] = Server.MapPath("~/IdikharSecure/Reports/FINANCE.pdf");
                                inputFiles[2] = Server.MapPath("~/IdikharSecure/Reports/TRAVEL.pdf");
                                inputFiles[3] = Server.MapPath("~/IdikharSecure/Reports/KYC.pdf");
                                inputFiles[4] = Server.MapPath("~/IdikharSecure/Reports/Amendment.pdf");
                                inputFiles[5] = Server.MapPath("~/IdikharSecure/Reports/General.pdf");
                                inputFiles[6] = Server.MapPath("~/IdikharSecure/Reports/Terms_Secure.pdf");
                                PdfMerge.MergeFiles(path3, inputFiles);
                            }



                        }

                        else
                        {


                            if (Resident_exclu == 1)
                            {
                                string[] inputFiles = new String[7];



                                inputFiles[0] = rpt_path2;
                                inputFiles[1] = Convert.ToString(Session["travel_Res_path"]);
                                inputFiles[2] = Server.MapPath("~/IdikharSecure/Reports/FINANCE.pdf");
                                inputFiles[3] = Server.MapPath("~/IdikharSecure/Reports/TRAVEL.pdf");
                                inputFiles[4] = Server.MapPath("~/IdikharSecure/Reports/KYC.pdf");
                                inputFiles[5] = Server.MapPath("~/IdikharSecure/Reports/General.pdf");
                                inputFiles[6] = Server.MapPath("~/IdikharSecure/Reports/Terms_Secure.pdf");

                                PdfMerge.MergeFiles(path3, inputFiles);

                            }
                            else
                            {
                                string[] inputFiles = new String[6];

                                inputFiles[0] = rpt_path2;
                                inputFiles[1] = Server.MapPath("~/IdikharSecure/Reports/FINANCE.pdf");
                                inputFiles[2] = Server.MapPath("~/IdikharSecure/Reports/TRAVEL.pdf");
                                inputFiles[3] = Server.MapPath("~/IdikharSecure/Reports/KYC.pdf");
                                inputFiles[4] = Server.MapPath("~/IdikharSecure/Reports/General.pdf");
                                inputFiles[5] = Server.MapPath("~/IdikharSecure/Reports/Terms_Secure.pdf");

                                PdfMerge.MergeFiles(path3, inputFiles);
                            }
                        }

                        string randomFname = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();

                        string filePath = Server.MapPath("~/IdikharSecure/Output/" + @"\" + randomFname + ".pdf");

                        System.IO.File.Copy(path3, filePath);


                        rpt_path = filePath;
                    }


                    else if (((v_curr == "USD") && (sum_value > 2000000)) || ((v_curr == "AED") && (Finacial_sum > 7342000)))
                    {


                        if (Resident_exclu == 1)
                        {
                            string[] inputFiles = new String[5];



                            inputFiles[0] = rpt_path2;
                            inputFiles[1] = Server.MapPath("~/IdikharSecure/Reports/FINANCE.pdf");
                            inputFiles[2] = Server.MapPath("~/IdikharSecure/Reports/TRAVEL.pdf");
                            inputFiles[3] = Convert.ToString(Session["travel_Res_path"]);
                            inputFiles[4] = Server.MapPath("~/IdikharSecure/Reports/Terms_Secure.pdf");
                            PdfMerge.MergeFiles(path3, inputFiles);

                        }
                        else
                        {
                            string[] inputFiles = new String[4];



                            inputFiles[0] = rpt_path2;
                            inputFiles[1] = Server.MapPath("~/IdikharSecure/Reports/FINANCE.pdf");
                            inputFiles[2] = Server.MapPath("~/IdikharSecure/Reports/TRAVEL.pdf");
                            inputFiles[3] = Server.MapPath("~/IdikharSecure/Reports/Terms_Secure.pdf");

                            PdfMerge.MergeFiles(path3, inputFiles);
                        }


                        string randomFname = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();

                        string filePath = Server.MapPath("~/IdikharSecure/Output/" + @"\" + randomFname + ".pdf");

                        System.IO.File.Copy(path3, filePath);


                        rpt_path = filePath;
                    }

                    else
                    {

                        if (Resident_exclu == 1)
                        {
                            string[] inputFiles = new String[4];

                            inputFiles[0] = rpt_path2;
                            inputFiles[1] = Convert.ToString(Session["travel_Res_path"]);
                            inputFiles[2] = Server.MapPath("~/IdikharSecure/Reports/TRAVEL.pdf");
                            inputFiles[3] = Server.MapPath("~/IdikharSecure/Reports/Terms_Secure.pdf");

                            PdfMerge.MergeFiles(path3, inputFiles);
                            string randomName = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();
                            string filePath = Server.MapPath("~/IdikharSecure/Output/" + @"\" + randomName + ".pdf");       // path3 + @"\" + randomName + ".pdf";

                            System.IO.File.Copy(path3, filePath);


                            rpt_path = filePath;
                        }
                        else
                        {
                            if (((v_curr == "USD") && (v_sa > 1362)) || ((v_curr == "AED") && (v_sa > 5000)))
                            {

                                string[] inputFiles = new String[3];

                                inputFiles[0] = rpt_path2;
                                inputFiles[1] = Server.MapPath("~/IdikharSecure/Reports/TRAVEL.pdf");
                                inputFiles[2] = Server.MapPath("~/IdikharSecure/Reports/Terms_Secure.pdf");
                                PdfMerge.MergeFiles(path3, inputFiles);
                                string randomName = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();
                                string filePath = Server.MapPath("~/IdikharSecure/Output/" + @"\" + randomName + ".pdf");       // path3 + @"\" + randomName + ".pdf";

                                System.IO.File.Copy(path3, filePath);


                                rpt_path = filePath;

                            }

                            else
                            {
                                string[] inputFiles = new String[2];
                                inputFiles[0] = rpt_path2;
                                inputFiles[1] = Server.MapPath("~/IdikharSecure/Reports/Terms_Secure.pdf");
                                PdfMerge.MergeFiles(path3, inputFiles);
                                string randomName = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();
                                string filePath = Server.MapPath("~/IdikharSecure/Output/" + @"\" + randomName + ".pdf");       // path3 + @"\" + randomName + ".pdf";

                                System.IO.File.Copy(path3, filePath);


                                rpt_path = filePath;

                            }


                        }

                    }
                }

            }
            ////******************ADIB*****************************
            else
            {
            //    //***********************************************
       

        if ((v_age) < 21)
        {
            if (country_Res != "UAE")
            {

                if ((country_Res == "INDIA") || (country_Res == "PAKISTAN"))
                {

                    if (Resident_exclu == 1)
                    {

                        string[] inputFiles = new String[10];

                        inputFiles[0] = rpt_path2;
                        inputFiles[1] = Server.MapPath(@"~\App_Data\Fund\SecureFacts202106.pdf");
                     
                        if ((Session["disb_uid"].ToString().ToUpper() == "MASHREQ") || (Session["disb_uid"].ToString().ToUpper() == "MASHREQREF") || (Session["disb_uid"].ToString().ToUpper() == "FAB"))
                        {
                            inputFiles[2] = Server.MapPath(@"~\App_Data\KFD\KFD_IDIKHARPLUSSECURE_MASHREQ.pdf");
                        }
                        else
                        {
                            inputFiles[2] = Server.MapPath(@"~\App_Data\KFD\KFD_IDIKHARPLUSSECURE_BASIC.pdf");
                        }
                        inputFiles[3] = Convert.ToString(Session["travel_Res_path"]);
                        inputFiles[4] = Server.MapPath("~/IdikharSecure/Reports/FINANCE.pdf");
                        inputFiles[5] = Server.MapPath("~/IdikharSecure/Reports/TRAVEL.pdf");
                        inputFiles[6] = Server.MapPath("~/IdikharSecure/Reports/KYC.pdf");
                        inputFiles[7] = Server.MapPath("~/IdikharSecure/Reports/Amendment.pdf");
                        inputFiles[8] = Server.MapPath("~/IdikharSecure/Reports/General.pdf");
                        inputFiles[9] = Server.MapPath("~/IdikharSecure/Reports/Legal.pdf");
                        PdfMerge.MergeFiles(path3, inputFiles);
                    }
                    else
                    {
                        string[] inputFiles = new String[9];

                        inputFiles[0] = rpt_path2;
                        inputFiles[1] = Server.MapPath(@"~\App_Data\Fund\SecureFacts202106.pdf");
                        if ((Session["disb_uid"].ToString().ToUpper() == "MASHREQ") || (Session["disb_uid"].ToString().ToUpper() == "MASHREQREF") || (Session["disb_uid"].ToString().ToUpper() == "FAB"))
                        {
                            inputFiles[2] = Server.MapPath(@"~\App_Data\KFD\KFD_IDIKHARPLUSSECURE_MASHREQ.pdf");
                        }
                        else
                        {
                            inputFiles[2] = Server.MapPath(@"~\App_Data\KFD\KFD_IDIKHARPLUSSECURE_BASIC.pdf");
                        }
                        inputFiles[3] = Server.MapPath("~/IdikharSecure/Reports/FINANCE.pdf");
                        inputFiles[4] = Server.MapPath("~/IdikharSecure/Reports/TRAVEL.pdf");
                        inputFiles[5] = Server.MapPath("~/IdikharSecure/Reports/KYC.pdf");
                        inputFiles[6] = Server.MapPath("~/IdikharSecure/Reports/Amendment.pdf");
                        inputFiles[7] = Server.MapPath("~/IdikharSecure/Reports/General.pdf");
                        inputFiles[8] = Server.MapPath("~/IdikharSecure/Reports/Legal.pdf");
                        PdfMerge.MergeFiles(path3, inputFiles);
                    }



                }

                else
                {


                    if (Resident_exclu == 1)
                    {
                        string[] inputFiles = new String[9];



                        inputFiles[0] = rpt_path2;
                        inputFiles[1] = Server.MapPath(@"~\App_Data\Fund\SecureFacts202106.pdf");
                        if ((Session["disb_uid"].ToString().ToUpper() == "MASHREQ") || (Session["disb_uid"].ToString().ToUpper() == "MASHREQREF") || (Session["disb_uid"].ToString().ToUpper() == "FAB"))
                        {
                            inputFiles[2] = Server.MapPath(@"~\App_Data\KFD\KFD_IDIKHARPLUSSECURE_MASHREQ.pdf");
                        }
                        else
                        {
                            inputFiles[2] = Server.MapPath(@"~\App_Data\KFD\KFD_IDIKHARPLUSSECURE_BASIC.pdf");
                        }
                        inputFiles[3] = Convert.ToString(Session["travel_Res_path"]);
                        inputFiles[4] = Server.MapPath("~/IdikharSecure/Reports/FINANCE.pdf");
                        inputFiles[5] = Server.MapPath("~/IdikharSecure/Reports/TRAVEL.pdf");
                        inputFiles[6] = Server.MapPath("~/IdikharSecure/Reports/KYC.pdf");
                        inputFiles[7] = Server.MapPath("~/IdikharSecure/Reports/General.pdf");
                        inputFiles[8] = Server.MapPath("~/IdikharSecure/Reports/Legal.pdf");
                        PdfMerge.MergeFiles(path3, inputFiles);

                    }
                    else
                    {
                        string[] inputFiles = new String[8];

                        inputFiles[0] = rpt_path2;
                        inputFiles[1] = Server.MapPath(@"~\App_Data\Fund\SecureFacts202106.pdf");
                        if ((Session["disb_uid"].ToString().ToUpper() == "MASHREQ") || (Session["disb_uid"].ToString().ToUpper() == "MASHREQREF") || (Session["disb_uid"].ToString().ToUpper() == "FAB"))
                        {
                            inputFiles[2] = Server.MapPath(@"~\App_Data\KFD\KFD_IDIKHARPLUSSECURE_MASHREQ.pdf");
                        }
                        else
                        {
                            inputFiles[2] = Server.MapPath(@"~\App_Data\KFD\KFD_IDIKHARPLUSSECURE_BASIC.pdf");
                        }
                        inputFiles[3] = Server.MapPath("~/IdikharSecure/Reports/FINANCE.pdf");
                        inputFiles[4] = Server.MapPath("~/IdikharSecure/Reports/TRAVEL.pdf");
                        inputFiles[5] = Server.MapPath("~/IdikharSecure/Reports/KYC.pdf");
                        inputFiles[6] = Server.MapPath("~/IdikharSecure/Reports/General.pdf");
                        inputFiles[7] = Server.MapPath("~/IdikharSecure/Reports/Legal.pdf");
                        PdfMerge.MergeFiles(path3, inputFiles);
                    }
                }

                string randomFname = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();

                string filePath = Server.MapPath("~/IdikharSecure/Output/" + @"\" + randomFname + ".pdf");

                System.IO.File.Copy(path3, filePath);


                rpt_path = filePath;
            }


            else if (((v_curr == "USD") && (sum_value > 2000000)) || ((v_curr == "AED") && (Finacial_sum > 7342000)))
            {


                if (Resident_exclu == 1)
                {
                    string[] inputFiles = new String[7];



                    inputFiles[0] = rpt_path2;
                    inputFiles[1] = Server.MapPath(@"~\App_Data\Fund\SecureFacts202106.pdf");
                    if ((Session["disb_uid"].ToString().ToUpper() == "MASHREQ") || (Session["disb_uid"].ToString().ToUpper() == "MASHREQREF") || (Session["disb_uid"].ToString().ToUpper() == "FAB"))
                    {
                        inputFiles[2] = Server.MapPath(@"~\App_Data\KFD\KFD_IDIKHARPLUSSECURE_MASHREQ.pdf");
                    }
                    else
                    {
                        inputFiles[2] = Server.MapPath(@"~\App_Data\KFD\KFD_IDIKHARPLUSSECURE_BASIC.pdf");
                    }
                    inputFiles[3] = Server.MapPath("~/IdikharSecure/Reports/FINANCE.pdf");
                    inputFiles[4] = Server.MapPath("~/IdikharSecure/Reports/TRAVEL.pdf");
                    inputFiles[5] = Convert.ToString(Session["travel_Res_path"]);
                    inputFiles[6] = Server.MapPath("~/IdikharSecure/Reports/Legal.pdf");
                    PdfMerge.MergeFiles(path3, inputFiles);

                }
                else
                {
                    string[] inputFiles = new String[6];



                    inputFiles[0] = rpt_path2;
                    inputFiles[1] = Server.MapPath(@"~\App_Data\Fund\SecureFacts202106.pdf");
                    if ((Session["disb_uid"].ToString().ToUpper() == "MASHREQ") || (Session["disb_uid"].ToString().ToUpper() == "MASHREQREF") || (Session["disb_uid"].ToString().ToUpper() == "FAB"))
                    {
                        inputFiles[2] = Server.MapPath(@"~\App_Data\KFD\KFD_IDIKHARPLUSSECURE_MASHREQ.pdf");
                    }
                    else
                    {
                        inputFiles[2] = Server.MapPath(@"~\App_Data\KFD\KFD_IDIKHARPLUSSECURE_BASIC.pdf");
                    }
                    inputFiles[3] = Server.MapPath("~/IdikharSecure/Reports/FINANCE.pdf");
                    inputFiles[4] = Server.MapPath("~/IdikharSecure/Reports/TRAVEL.pdf");
                    inputFiles[5] = Server.MapPath("~/IdikharSecure/Reports/Legal.pdf");
                    PdfMerge.MergeFiles(path3, inputFiles);
                }


                string randomFname = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();

                string filePath = Server.MapPath("~/IdikharSecure/Output/" + @"\" + randomFname + ".pdf");

                System.IO.File.Copy(path3, filePath);


                rpt_path = filePath;
            }

            else
            {

                if (Resident_exclu == 1)
                {
                    string[] inputFiles = new String[6];

                    inputFiles[0] = rpt_path2;
                    inputFiles[1] = Server.MapPath(@"~\App_Data\Fund\SecureFacts202106.pdf");
                    if ((Session["disb_uid"].ToString().ToUpper() == "MASHREQ") || (Session["disb_uid"].ToString().ToUpper() == "MASHREQREF") || (Session["disb_uid"].ToString().ToUpper() == "FAB"))
                    {
                        inputFiles[2] = Server.MapPath(@"~\App_Data\KFD\KFD_IDIKHARPLUSSECURE_MASHREQ.pdf");
                    }
                    else
                    {
                        inputFiles[2] = Server.MapPath(@"~\App_Data\KFD\KFD_IDIKHARPLUSSECURE_BASIC.pdf");
                    }
                    inputFiles[3] = Convert.ToString(Session["travel_Res_path"]); 
                    inputFiles[4] = Server.MapPath("~/IdikharSecure/Reports/Legal.pdf");
                    inputFiles[5] = Server.MapPath("~/IdikharSecure/Reports/TRAVEL.pdf");

                    PdfMerge.MergeFiles(path3, inputFiles);
                    string randomName = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();
                    string filePath = Server.MapPath("~/IdikharSecure/Output/" + @"\" + randomName + ".pdf");       // path3 + @"\" + randomName + ".pdf";

                    System.IO.File.Copy(path3, filePath);


                    rpt_path = filePath;
                }
                else
                {
                    string[] inputFiles = new String[5];

                    inputFiles[0] = rpt_path2;
                    inputFiles[1] = Server.MapPath(@"~\App_Data\Fund\SecureFacts202106.pdf");
                    if ((Session["disb_uid"].ToString().ToUpper() == "MASHREQ") || (Session["disb_uid"].ToString().ToUpper() == "MASHREQREF") || (Session["disb_uid"].ToString().ToUpper() == "FAB"))
                    {
                        inputFiles[2] = Server.MapPath(@"~\App_Data\KFD\KFD_IDIKHARPLUSSECURE_MASHREQ.pdf");
                    }
                    else
                    {
                        inputFiles[2] = Server.MapPath(@"~\App_Data\KFD\KFD_IDIKHARPLUSSECURE_BASIC.pdf");
                    }
                    inputFiles[3] = Server.MapPath("~/IdikharSecure/Reports/Legal.pdf");
                    inputFiles[4] = Server.MapPath("~/IdikharSecure/Reports/TRAVEL.pdf");

                    PdfMerge.MergeFiles(path3, inputFiles);
                    string randomName = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();
                    string filePath = Server.MapPath("~/IdikharSecure/Output/" + @"\" + randomName + ".pdf");       // path3 + @"\" + randomName + ".pdf";

                    System.IO.File.Copy(path3, filePath);


                    rpt_path = filePath;
                }

            }
        }
        else
        {
            if (country_Res != "UAE")
            {

                if ((country_Res == "INDIA") || (country_Res == "PAKISTAN"))
                {

                    if (Resident_exclu == 1)
                    {

                        string[] inputFiles = new String[9];

                        inputFiles[0] = rpt_path2;
                        inputFiles[1] = Server.MapPath(@"~\App_Data\Fund\SecureFacts202106.pdf");
                        if ((Session["disb_uid"].ToString().ToUpper() == "MASHREQ") || (Session["disb_uid"].ToString().ToUpper() == "MASHREQREF") || (Session["disb_uid"].ToString().ToUpper() == "FAB"))
                        {
                            inputFiles[2] = Server.MapPath(@"~\App_Data\KFD\KFD_IDIKHARPLUSSECURE_MASHREQ.pdf");
                        }
                        else
                        {
                            inputFiles[2] = Server.MapPath(@"~\App_Data\KFD\KFD_IDIKHARPLUSSECURE_BASIC.pdf");
                        }
                        inputFiles[3] = Convert.ToString(Session["travel_Res_path"]);
                        inputFiles[4] = Server.MapPath("~/IdikharSecure/Reports/FINANCE.pdf");
                        inputFiles[5] = Server.MapPath("~/IdikharSecure/Reports/TRAVEL.pdf");
                        inputFiles[6] = Server.MapPath("~/IdikharSecure/Reports/KYC.pdf");
                        inputFiles[7] = Server.MapPath("~/IdikharSecure/Reports/Amendment.pdf");
                        inputFiles[8] = Server.MapPath("~/IdikharSecure/Reports/General.pdf");
                        PdfMerge.MergeFiles(path3, inputFiles);
                    }
                    else
                    {
                        string[] inputFiles = new String[8];

                        inputFiles[0] = rpt_path2;
                        inputFiles[1] = Server.MapPath(@"~\App_Data\Fund\SecureFacts202106.pdf");
                        if ((Session["disb_uid"].ToString().ToUpper() == "MASHREQ") || (Session["disb_uid"].ToString().ToUpper() == "MASHREQREF") || (Session["disb_uid"].ToString().ToUpper() == "FAB"))
                        {
                            inputFiles[2] = Server.MapPath(@"~\App_Data\KFD\KFD_IDIKHARPLUSSECURE_MASHREQ.pdf");
                        }
                        else
                        {
                            inputFiles[2] = Server.MapPath(@"~\App_Data\KFD\KFD_IDIKHARPLUSSECURE_BASIC.pdf");
                        } 
                        inputFiles[3] = Server.MapPath("~/IdikharSecure/Reports/FINANCE.pdf");
                        inputFiles[4] = Server.MapPath("~/IdikharSecure/Reports/TRAVEL.pdf");
                        inputFiles[5] = Server.MapPath("~/IdikharSecure/Reports/KYC.pdf");
                        inputFiles[6] = Server.MapPath("~/IdikharSecure/Reports/Amendment.pdf");
                        inputFiles[7] = Server.MapPath("~/IdikharSecure/Reports/General.pdf");
                        PdfMerge.MergeFiles(path3, inputFiles);
                    }



                }

                else
                {


                    if (Resident_exclu == 1)
                    {
                        string[] inputFiles = new String[8];



                        inputFiles[0] = rpt_path2;
                        inputFiles[1] = Server.MapPath(@"~\App_Data\Fund\SecureFacts202106.pdf");
                        if ((Session["disb_uid"].ToString().ToUpper() == "MASHREQ") || (Session["disb_uid"].ToString().ToUpper() == "MASHREQREF") || (Session["disb_uid"].ToString().ToUpper() == "FAB"))
                        {
                            inputFiles[2] = Server.MapPath(@"~\App_Data\KFD\KFD_IDIKHARPLUSSECURE_MASHREQ.pdf");
                        }
                        else
                        {
                            inputFiles[2] = Server.MapPath(@"~\App_Data\KFD\KFD_IDIKHARPLUSSECURE_BASIC.pdf");
                        }
                        inputFiles[3] = Convert.ToString(Session["travel_Res_path"]);
                        inputFiles[4] = Server.MapPath("~/IdikharSecure/Reports/FINANCE.pdf");
                        inputFiles[5] = Server.MapPath("~/IdikharSecure/Reports/TRAVEL.pdf");
                        inputFiles[6] = Server.MapPath("~/IdikharSecure/Reports/KYC.pdf");
                        inputFiles[7] = Server.MapPath("~/IdikharSecure/Reports/General.pdf");

                        PdfMerge.MergeFiles(path3, inputFiles);

                    }
                    else
                    {
                        string[] inputFiles = new String[7];

                        inputFiles[0] = rpt_path2;

                        inputFiles[1] = Server.MapPath(@"~\App_Data\Fund\SecureFacts202106.pdf");
                        if ((Session["disb_uid"].ToString().ToUpper() == "MASHREQ") || (Session["disb_uid"].ToString().ToUpper() == "MASHREQREF") || (Session["disb_uid"].ToString().ToUpper() == "FAB"))
                        {
                            inputFiles[2] = Server.MapPath(@"~\App_Data\KFD\KFD_IDIKHARPLUSSECURE_MASHREQ.pdf");
                        }
                        else
                        {
                            inputFiles[2] = Server.MapPath(@"~\App_Data\KFD\KFD_IDIKHARPLUSSECURE_BASIC.pdf");
                        } 
                        inputFiles[3] = Server.MapPath("~/IdikharSecure/Reports/FINANCE.pdf");
                        inputFiles[4] = Server.MapPath("~/IdikharSecure/Reports/TRAVEL.pdf");
                        inputFiles[5] = Server.MapPath("~/IdikharSecure/Reports/KYC.pdf");
                        inputFiles[6] = Server.MapPath("~/IdikharSecure/Reports/General.pdf");

                        PdfMerge.MergeFiles(path3, inputFiles);
                    }
                }

                string randomFname = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();

                string filePath = Server.MapPath("~/IdikharSecure/Output/" + @"\" + randomFname + ".pdf");

                System.IO.File.Copy(path3, filePath);


                rpt_path = filePath;
            }


            else if (((v_curr == "USD") && (sum_value > 2000000)) || ((v_curr == "AED") && (Finacial_sum > 7342000)))
            {


                if (Resident_exclu == 1)
                {
                    string[] inputFiles = new String[6];



                    inputFiles[0] = rpt_path2;
                    inputFiles[1] = Server.MapPath(@"~\App_Data\Fund\SecureFacts202106.pdf");
                    if ((Session["disb_uid"].ToString().ToUpper() == "MASHREQ") || (Session["disb_uid"].ToString().ToUpper() == "MASHREQREF") || (Session["disb_uid"].ToString().ToUpper() == "FAB"))
                    {
                        inputFiles[2] = Server.MapPath(@"~\App_Data\KFD\KFD_IDIKHARPLUSSECURE_MASHREQ.pdf");
                    }
                    else
                    {
                        inputFiles[2] = Server.MapPath(@"~\App_Data\KFD\KFD_IDIKHARPLUSSECURE_BASIC.pdf");
                    }
                    inputFiles[3] = Server.MapPath("~/IdikharSecure/Reports/FINANCE.pdf");
                    inputFiles[4] = Server.MapPath("~/IdikharSecure/Reports/TRAVEL.pdf");
                    inputFiles[5] = Convert.ToString(Session["travel_Res_path"]);
                    PdfMerge.MergeFiles(path3, inputFiles);

                }
                else
                {
                    string[] inputFiles = new String[5];



                    inputFiles[0] = rpt_path2;
                    inputFiles[1] = Server.MapPath(@"~\App_Data\Fund\SecureFacts202106.pdf");
                    inputFiles[2] = Server.MapPath(@"~\App_Data\KFD\KFD_IDIKHARPLUSSECURE_MASHREQ.pdf");   
                    inputFiles[3] = Server.MapPath("~/IdikharSecure/Reports/FINANCE.pdf");
                    inputFiles[4] = Server.MapPath("~/IdikharSecure/Reports/TRAVEL.pdf");

                    PdfMerge.MergeFiles(path3, inputFiles);
                }


                string randomFname = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();

                string filePath = Server.MapPath("~/IdikharSecure/Output/" + @"\" + randomFname + ".pdf");

                System.IO.File.Copy(path3, filePath);


                rpt_path = filePath;
            }

            else
            {

                if (Resident_exclu == 1)
                {
                    string[] inputFiles = new String[5];

                    inputFiles[0] = rpt_path2;
                    inputFiles[1] = Server.MapPath(@"~\App_Data\Fund\SecureFacts202106.pdf");
                    if ((Session["disb_uid"].ToString().ToUpper() == "MASHREQ") || (Session["disb_uid"].ToString().ToUpper() == "MASHREQREF") || (Session["disb_uid"].ToString().ToUpper() == "FAB"))
                    {
                        inputFiles[2] = Server.MapPath(@"~\App_Data\KFD\KFD_IDIKHARPLUSSECURE_MASHREQ.pdf");
                    }
                    else
                    {
                        inputFiles[2] = Server.MapPath(@"~\App_Data\KFD\KFD_IDIKHARPLUSSECURE_BASIC.pdf");
                    }
                    inputFiles[3] = Convert.ToString(Session["travel_Res_path"]);
                    inputFiles[4] = Server.MapPath("~/IdikharSecure/Reports/TRAVEL.pdf");

                    PdfMerge.MergeFiles(path3, inputFiles);
                    string randomName = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();
                    string filePath = Server.MapPath("~/IdikharSecure/Output/" + @"\" + randomName + ".pdf");       // path3 + @"\" + randomName + ".pdf";

                    System.IO.File.Copy(path3, filePath);


                    rpt_path = filePath;
                }
                else
                {
                    if (((v_curr == "USD") && (v_sa > 1362)) || ((v_curr == "AED") && (v_sa > 5000)))
                    {

                        string[] inputFiles = new String[4];

                        inputFiles[0] = rpt_path2;
                        inputFiles[1] = Server.MapPath(@"~\App_Data\Fund\SecureFacts202106.pdf");
                        if ((Session["disb_uid"].ToString().ToUpper() == "MASHREQ") || (Session["disb_uid"].ToString().ToUpper() == "MASHREQREF") || (Session["disb_uid"].ToString().ToUpper() == "FAB"))
                        {
                            inputFiles[2] = Server.MapPath(@"~\App_Data\KFD\KFD_IDIKHARPLUSSECURE_MASHREQ.pdf");
                        }
                        else
                        {
                            inputFiles[2] = Server.MapPath(@"~\App_Data\KFD\KFD_IDIKHARPLUSSECURE_BASIC.pdf");
                        }
                        inputFiles[3] = Server.MapPath("~/IdikharSecure/Reports/TRAVEL.pdf");
                        PdfMerge.MergeFiles(path3, inputFiles);
                        string randomName = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();
                        string filePath = Server.MapPath("~/IdikharSecure/Output/" + @"\" + randomName + ".pdf");       // path3 + @"\" + randomName + ".pdf";

                        System.IO.File.Copy(path3, filePath);


                        rpt_path = filePath;

                    }

                    else
                    {

                        string[] inputFiles = new String[3];
                        inputFiles[0] = rpt_path2;
                        inputFiles[1] = Server.MapPath(@"~\App_Data\Fund\SecureFacts202106.pdf");
                        if ((Session["disb_uid"].ToString().ToUpper() == "MASHREQ") || (Session["disb_uid"].ToString().ToUpper() == "MASHREQREF") || (Session["disb_uid"].ToString().ToUpper() == "FAB"))
                        {
                            inputFiles[2] = Server.MapPath(@"~\App_Data\KFD\KFD_IDIKHARPLUSSECURE_MASHREQ.pdf");
                        }
                        else
                        {
                            inputFiles[2] = Server.MapPath(@"~\App_Data\KFD\KFD_IDIKHARPLUSSECURE_BASIC.pdf");
                        }          
                        PdfMerge.MergeFiles(path3, inputFiles);
                        string randomName = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();
                        string filePath = Server.MapPath("~/IdikharSecure/Output/" + @"\" + randomName + ".pdf");       // path3 + @"\" + randomName + ".pdf";

                        System.IO.File.Copy(path3, filePath);


                        rpt_path = filePath;

              
                    }

               
                }

            }
        }
          }          //***************ADIB********************************

            try
            {
                Response.ClearContent();
                Response.ContentType = "application/pdf";
                Response.AppendHeader("Content-Disposition", "attachment;Filename=" + name + "_" + DateTime.Now.Year + DateTime.Now.Month + DateTime.Now.Day + DateTime.Now.Hour + DateTime.Now.Minute + DateTime.Now.Second + ".pdf");
                Response.Clear();
                Response.TransmitFile(rpt_path);
                Response.End();
            }
            catch
            {

            }

        }


    private void SubFundGrw(object sender, SubreportProcessingEventArgs e)
    {
        try
        {

            DataSet dst_FundGrw = new DataSet();
            dst_FundGrw = (System.Data.DataSet)Session["dst_FundGrw"];

            e.DataSources.Add(new ReportDataSource("FundGrw20", dst_FundGrw.Tables[0]));
        }
        catch
        {

        }
    }

    private void SubFundGrw100(object sender, SubreportProcessingEventArgs e)
    {
        try
        {

            DataSet dst_FundGrw100 = new DataSet();
            dst_FundGrw100 = (System.Data.DataSet)Session["dst_FundGrw100"];

            e.DataSources.Add(new ReportDataSource("FundGrw100", dst_FundGrw100.Tables[0]));
        }
        catch
        {

        }
    }
       
    private void SubReg(object sender, SubreportProcessingEventArgs e)
    {
        int regular_withdrwal_no = 0;
        string regular_frequency = "";
        DateTime regular_startyear = DateTime.Today;
        double Rwithdrwal = 0;
        double Rwithdrwal_Sar = 0;

        int regwNo = 0;
        int regwAmt = 0;
        int regular_bln = 0;
        int rw = 0;
        int freq = 0;
        int regYear = 0;

        DataTable dt20 = new DataTable();
        dt20.Clear();
        dt20.Columns.Add("To");
        dt20.Columns.Add("Amount");
        dt20.Columns.Add("From");
        dt20.Columns.Add("Freq");
        dt20.Columns.Add("NoWid");

        OleDbConnection myconnection_4 = new OleDbConnection(sqlconn);
        OleDbCommand prod_mCmmd_4;
        OleDbDataAdapter oledbAdapter;
        string prod_sqry_4;
        if (myconnection_4.State == ConnectionState.Open)
        {
            myconnection_4.Close();
        }

        myconnection_4.Open();
        prod_sqry_4 = "";
        prod_sqry_4 = "select * from tbl_regular  where plan_id=" + mid + "";
        oledbAdapter = new OleDbDataAdapter(prod_sqry_4, myconnection_4);
        DataSet dst_regular = new DataSet();
        oledbAdapter.Fill(dst_regular);
        oledbAdapter.Dispose();
        //myconnection_4.Dispose();
        myconnection_4.Close();


        try
        {
            if (dst_regular.Tables[0].Rows.Count > 0)
            {
                try
                {
                    regular_bln = Convert.ToInt32(dst_regular.Tables[0].Rows[0]["rw"]);
                }
                catch { }

                try
                {
                    regwNo = Convert.ToInt32(dst_regular.Tables[0].Rows[0]["no_withdraw"]);
                }
                catch { }
                try
                {
                    regwAmt = Convert.ToInt32(dst_regular.Tables[0].Rows[0]["amount"]);
                }
                catch { }
                try
                {
                    regular_frequency = Convert.ToString(dst_regular.Tables[0].Rows[0]["frequency"]);
                }
                catch { }
                try
                {
                    regular_startyear = Convert.ToDateTime(dst_regular.Tables[0].Rows[0]["startdate"]);
                }
                catch { }
            }
        }
        catch { }
        if (!string.IsNullOrWhiteSpace(regwAmt.ToString()))
        {
            DataRow dr20 = dt20.NewRow();
            dr20["Amount"] = Convert.ToDouble(Convert.ToDouble(regwAmt.ToString().Replace(",", string.Empty))).ToString("#,##0");
            dr20["From"] = regular_startyear.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture); 
            dr20["NoWid"] = regwNo;

            if (regular_frequency == "1")
            {
                dr20["Freq"] = "Yearly";

                dr20["To"] = (Convert.ToDateTime(regular_startyear).AddYears(Convert.ToInt32(regwNo))).ToString("dd/MMM/yyyy");
            }
            else if (regular_frequency == "12")
            {
                dr20["Freq"] = "Monthly";
                dr20["To"] = (Convert.ToDateTime(regular_startyear).AddMonths(Convert.ToInt32(regwNo))).ToString("dd/MMM/yyyy");
            }
            else if (regular_frequency == "4")
            {
                dr20["Freq"] = "Quarterly";
                dr20["To"] = (Convert.ToDateTime(regular_startyear).AddMonths(Convert.ToInt32(regwNo) * 3)).ToString("dd/MMM/yyyy");
            }
            else if (regular_frequency == "2")
            {
                dr20["Freq"] = "Half Yearly";
                dr20["To"] = (Convert.ToDateTime(regular_startyear).AddMonths(Convert.ToInt32(regwNo) * 6)).ToString("dd/MMM/yyyy");
            }
            dt20.Rows.Add(dr20);

        }
        e.DataSources.Add(new ReportDataSource("IdikharRegular", dt20));
    }

    void Subreport(object sender, SubreportProcessingEventArgs e)
    {

        double withdrawal1 = 0;
        double withdrawal2 = 0;
        double withdrawal3 = 0;
        int pyear1 = 0;
        int pyear2 = 0;
        int pyear3 = 0;

        string date1 = "";
        string date2 = "";
        string date3 = "";

        DataTable dt6 = new DataTable();
        dt6.Clear();
        dt6.Columns.Add("PlanYear");
        dt6.Columns.Add("Amount");
        dt6.Columns.Add("Date");

        OleDbConnection myconnection_4 = new OleDbConnection(sqlconn);
        OleDbCommand prod_mCmmd_4;
        OleDbDataAdapter oledbAdapter;
        string prod_sqry_4;
        if (myconnection_4.State == ConnectionState.Open)
        {
            myconnection_4.Close();
        }

        myconnection_4.Open();
        prod_sqry_4 = "";
        prod_sqry_4 = "select * from  tbl_withdrawal where plan_id=" + mid + "";
        oledbAdapter = new OleDbDataAdapter(prod_sqry_4, myconnection_4);
        DataSet dst_withdraw = new DataSet();
        oledbAdapter.Fill(dst_withdraw);
        oledbAdapter.Dispose();
        myconnection_4.Close();

        try
        {
            if (dst_withdraw.Tables[0].Rows.Count > 0)
            {

                try
                {
                    withdrawal1 = Convert.ToInt32(dst_withdraw.Tables[0].Rows[0]["amount1"]);
                }
                catch { }
                try
                {
                    withdrawal2 = Convert.ToInt32(dst_withdraw.Tables[0].Rows[0]["amount2"]);
                }
                catch { }
                try
                {
                    withdrawal3 = Convert.ToInt32(dst_withdraw.Tables[0].Rows[0]["amount3"]);
                }
                catch { }

                try
                {
                    pyear1 = Convert.ToInt32(dst_withdraw.Tables[0].Rows[0]["year1"]);
                }
                catch { }
                try
                {
                    pyear2 = Convert.ToInt32(dst_withdraw.Tables[0].Rows[0]["year2"]);
                }
                catch { }
                try
                {
                    pyear3 = Convert.ToInt32(dst_withdraw.Tables[0].Rows[0]["year3"]);
                }
                catch { }
                try
                {
                    date1 = Convert.ToString(dst_withdraw.Tables[0].Rows[0]["date1"]);
                }
                catch { }
                try
                {
                    date2 = Convert.ToString(dst_withdraw.Tables[0].Rows[0]["date2"]);
                }
                catch { }
                try
                {
                    date3 = Convert.ToString(dst_withdraw.Tables[0].Rows[0]["date3"]);
                }
                catch { }
            }
        }
        catch { }



        if (!string.IsNullOrWhiteSpace(pyear1.ToString()))
        {
            DataRow dr6 = dt6.NewRow();
            dr6["PlanYear"] = pyear1;
            dr6["Amount"] = Convert.ToDouble(Convert.ToDouble(withdrawal1.ToString().Replace(",", string.Empty))).ToString("#,##0");
            dr6["Date"] = date1;
            dt6.Rows.Add(dr6);
        }

        if (!string.IsNullOrWhiteSpace(pyear2.ToString()))
        {
            if(pyear2 != 0)
            {
                DataRow dr6 = dt6.NewRow();
                dr6["PlanYear"] = pyear2;
                dr6["Amount"] = Convert.ToDouble(Convert.ToDouble(withdrawal2.ToString().Replace(",", string.Empty))).ToString("#,##0");
                dr6["Date"] = date2;
                dt6.Rows.Add(dr6);
            }
            
        }

        if (!string.IsNullOrWhiteSpace(pyear3.ToString()))
        {
            if(pyear3 != 0)
            {
                DataRow dr6 = dt6.NewRow();
                dr6["PlanYear"] = pyear3;
                dr6["Amount"] = Convert.ToDouble(Convert.ToDouble(withdrawal3.ToString().Replace(",", string.Empty))).ToString("#,##0");
                dr6["Date"] = date3;
                dt6.Rows.Add(dr6);
            }
            
        }
        e.DataSources.Add(new ReportDataSource("IdikharPartial", dt6));
    }

    public void SubIdikharPlanCharges(object sender, SubreportProcessingEventArgs e)
    {
        try
        {

            double[] a = new double[50];
            a = (double[])Session["surr"];
            DataTable dt20 = new DataTable();
            dt20.Clear();
            dt20.Columns.Add("trmOne");
            dt20.Columns.Add("trmTwo");
            dt20.Columns.Add("trmThree");
            dt20.Columns.Add("trmFour");

            DataTable dt21 = new DataTable();
            dt21.Clear();
            DataRow dr21 = dt21.NewRow();

            DataTable dt22 = new DataTable();
            dt22.Clear();
            DataRow dr22 = dt22.NewRow();

            DataTable dt23 = new DataTable();
            dt23.Clear();
            DataRow dr23 = dt23.NewRow();

            DataTable dt24 = new DataTable();
            dt24.Clear();
            DataRow dr24 = dt24.NewRow();

            if (v_trms > 20)
            {
                for (int i = 0; i <= 20; i++)
                {

                    dt21.Columns.Add("Year" + i);
                    dr21["Year" + i] = i;

                    dt22.Columns.Add("PlanPer" + i);
                    dr22["PlanPer" + i] = Math.Round(a[i], 3) * 100;

                }


                for (int j = 21; j <= v_trms; j++)
                {

                    dt23.Columns.Add("Year" + j);
                    dr23["Year" + j] = j;

                    dt24.Columns.Add("PlanPer" + j);
                    dr24["PlanPer" + j] = Math.Round(a[j], 3) * 100;

                }

                dt21.Rows.Add(dr21);
                dt22.Rows.Add(dr22);

                dt23.Rows.Add(dr23);
                dt24.Rows.Add(dr24);


            }
            else
            {
                for (int i = 0; i <= v_trms; i++)
                {

                    dt21.Columns.Add("Year" + i);
                    dr21["Year" + i] = i;

                    dt22.Columns.Add("PlanPer" + i);
                    dr22["PlanPer" + i] = Math.Round(a[i], 3) * 100;

                }
                dt21.Rows.Add(dr21);
                dt22.Rows.Add(dr22);
            }


            DataRow dr20 = dt20.NewRow();
            if (v_trms > 9)
            {
                dr20["trmOne"] = "5.0%";
                dr20["trmTwo"] = "5.5%";
                dr20["trmThree"] = "6.0%";
                dr20["trmFour"] = "6.5%";
                dt20.Rows.Add(dr20);
                e.DataSources.Add(new ReportDataSource("IdikharPlanCharges", dt20));
            }
            else
            {
                dr20["trmOne"] = "5.5%";
                dr20["trmTwo"] = "6.5%";
                dr20["trmThree"] = "6.5%";
                dr20["trmFour"] = "6.5%";
                dt20.Rows.Add(dr20);
                e.DataSources.Add(new ReportDataSource("IdikharPlanCharges", dt20));
            }

            e.DataSources.Add(new ReportDataSource("dstIdikharSCBPlanYr", dt21));
            e.DataSources.Add(new ReportDataSource("dstIdikharSCBPlanPer", dt22));
            //if (IdikharVariables.v_trms > 20)
            //{
            e.DataSources.Add(new ReportDataSource("dstIdikharSCBPlanYr2", dt23));
            e.DataSources.Add(new ReportDataSource("dstIdikharSCBPlanPer2", dt24));
            //}

        }
        catch
        {

        }
    }

    private void SubEdu(object sender, SubreportProcessingEventArgs e)
    {
        try
        {


            DataTable dt20 = new DataTable();
            dt20.Clear();
            dt20.Columns.Add("Name");
            dt20.Columns.Add("EducationYear");
            dt20.Columns.Add("EAmount");
            dt20.Columns.Add("Index");
            dt20.Columns.Add("TotalAmount");

            OleDbConnection myconnection_4 = new OleDbConnection(sqlconn);
            OleDbCommand prod_mCmmd_4;
            OleDbDataAdapter oledbAdapter;
            string prod_sqry_4;
            if (myconnection_4.State == ConnectionState.Open)
            {
                myconnection_4.Close();
            }

            myconnection_4.Open();
            prod_sqry_4 = "";
            prod_sqry_4 = "select * from tbl_education  where plan_id=" + mid + "";
            oledbAdapter = new OleDbDataAdapter(prod_sqry_4, myconnection_4);
            DataSet dst_education = new DataSet();
            oledbAdapter.Fill(dst_education);
            oledbAdapter.Dispose();
            //myconnection_4.Dispose();
            myconnection_4.Close();

            int i = 0;
            int rcount = dst_education.Tables[0].Rows.Count;
            int cyear = System.DateTime.Now.Year;

            double EduWAmt1, EduWAmt2, EduWAmt3, EduWAmt4;
            int syear1, syear2, syear3, syear4;
            int Eyear1, Eyear2, Eyear3, Eyear4;
            double index1, index2, index3, index4;
            int Syearchild1, Syearchild2, Syearchild3, Syearchild4;
            int Eyearchild1, Eyearchild2, Eyearchild3, Eyearchild4;

            double GTotal = 0;
            EduWAmt1 = 0;
            EduWAmt2 = 0;
            EduWAmt3 = 0;
            EduWAmt4 = 0;
            syear1 = 0;
            syear2 = 0;
            syear3 = 0;
            syear4 = 0;
            Eyear1 = 0;
            Eyear2 = 0;
            Eyear3 = 0;
            Eyear4 = 0;
            Syearchild1 = 0;
            Syearchild2 = 0;
            Syearchild3 = 0;
            Syearchild4 = 0;
            index1 = 0;
            index2 = 0;
            index3 = 0;
            index4 = 0;
            Eyearchild1 = 0;
            Eyearchild2 = 0;
            Eyearchild3 = 0;
            Eyearchild4 = 0;
            Syearchild1 = 0;
            Syearchild2 = 0;
            Syearchild3 = 0;
            Syearchild4 = 0;
            double EduTlt1 = (double)Session["eduTotal1"];
            double EduTlt2 = (double)Session["eduTotal2"];
            double EduTlt3 = (double)Session["eduTotal3"];
            double EduTlt4 = (double)Session["eduTotal4"];
            DataSet dstedu = new DataSet();
            dstedu = (System.Data.DataSet)Session["edudst"];


            if (rcount >= 1)
            {

                for (i = 0; i < rcount; i++)
                {
                    if (i == 0)
                    {
                        //DataRow dr21 = dt21.NewRow();

                        EduWAmt1 = Convert.ToDouble(dst_education.Tables[0].Rows[0]["amount"]) * (Math.Pow((1 + Convert.ToDouble(dst_education.Tables[0].Rows[0]["indexation"]) / 100), (Convert.ToDouble(dst_education.Tables[0].Rows[0]["sdate"]) - cyear)));
                        syear1 = Convert.ToInt32(dst_education.Tables[0].Rows[0]["sdate"]) - cyear + 1;
                        Eyear1 = Convert.ToInt32(dst_education.Tables[0].Rows[0]["edate"]) - cyear + 1;
                        index1 = (1 + Convert.ToDouble(dst_education.Tables[0].Rows[0]["indexation"]) / 100);
                        Syearchild1 = Convert.ToInt32(dst_education.Tables[0].Rows[0]["sdate"]);
                        Eyearchild1 = Convert.ToInt32(dst_education.Tables[0].Rows[0]["edate"]);

                        DataRow dr20 = dt20.NewRow();
                        dr20["Name"] = dst_education.Tables[0].Rows[0]["name"];
                        dr20["EducationYear"] = Syearchild1 + " - " + Eyearchild1;
                        dr20["EAmount"] = Math.Max((Eyearchild1 - Syearchild1 + 1) * Convert.ToDouble(dst_education.Tables[0].Rows[0]["amount"]), 0).ToString("#,##0");
                        dr20["Index"] = Convert.ToDouble(dst_education.Tables[0].Rows[0]["indexation"]) + " %";
                        dr20["TotalAmount"] = Convert.ToDouble(Convert.ToDouble(Convert.ToString(EduTlt1).Replace(",", string.Empty))).ToString("#,##0");
                        dt20.Rows.Add(dr20);
                        try
                        {

                            GTotal = Convert.ToDouble(Convert.ToString(EduTlt1).Replace(",", string.Empty));
                            
                        }
                        catch
                        {

                        }
                    }
                    else if (i == 1)
                    {

                        EduWAmt2 = Convert.ToDouble(dst_education.Tables[0].Rows[1]["amount"]) * (Math.Pow((1 + Convert.ToDouble(dst_education.Tables[0].Rows[1]["indexation"]) / 100), (Convert.ToDouble(dst_education.Tables[0].Rows[1]["sdate"]) - cyear)));
                        syear2 = Convert.ToInt32(dst_education.Tables[0].Rows[1]["sdate"]) - cyear + 1;
                        Eyear2 = Convert.ToInt32(dst_education.Tables[0].Rows[1]["edate"]) - cyear + 1;
                        index2 = (1 + Convert.ToDouble(dst_education.Tables[0].Rows[1]["indexation"]) / 100);
                        Syearchild2 = Convert.ToInt32(dst_education.Tables[0].Rows[1]["sdate"]);
                        Eyearchild2 = Convert.ToInt32(dst_education.Tables[0].Rows[1]["edate"]);
                        DataRow dr20 = dt20.NewRow();
                        dr20["Name"] = dst_education.Tables[0].Rows[1]["name"];
                        dr20["EducationYear"] = Syearchild2 + " - " + Eyearchild2;
                        dr20["EAmount"] = Math.Max((Eyearchild2 - Syearchild2 + 1) * Convert.ToDouble(dst_education.Tables[0].Rows[1]["amount"]), 0).ToString("#,##0");
                        dr20["Index"] = Convert.ToDouble(dst_education.Tables[0].Rows[1]["indexation"]) + " %";
                        dr20["TotalAmount"] = Convert.ToDouble(Convert.ToDouble(Convert.ToString(EduTlt2).Replace(",", string.Empty))).ToString("#,##0");
                        dt20.Rows.Add(dr20);
                        try
                        {
                            GTotal = GTotal + Convert.ToDouble(Convert.ToString(EduTlt2).Replace(",", string.Empty));
                            //ReportParameter child2 = new ReportParameter("child2", Convert.ToString(Grid[0, 1].Value), true);
                            //rep.reportViewer1.LocalReport.SetParameters(new ReportParameter[] { child2 });
                        }
                        catch
                        {

                        }
                    }

                    else if (i == 2)
                    {

                        EduWAmt3 = Convert.ToDouble(dst_education.Tables[0].Rows[2]["amount"]) * (Math.Pow((1 + Convert.ToDouble(dst_education.Tables[0].Rows[2]["indexation"]) / 100), (Convert.ToDouble(dst_education.Tables[0].Rows[2]["sdate"]) - cyear)));
                        syear3 = Convert.ToInt32(dst_education.Tables[0].Rows[2]["sdate"]) - cyear + 1;
                        Eyear3 = Convert.ToInt32(dst_education.Tables[0].Rows[2]["edate"]) - cyear + 1;
                        index3 = (1 + Convert.ToDouble(dst_education.Tables[0].Rows[2]["indexation"]) / 100);
                        Syearchild3 = Convert.ToInt32(dst_education.Tables[0].Rows[2]["sdate"]);
                        Eyearchild3 = Convert.ToInt32(dst_education.Tables[0].Rows[2]["edate"]);

                        DataRow dr20 = dt20.NewRow();
                        dr20["Name"] = dst_education.Tables[0].Rows[2]["name"];
                        dr20["EducationYear"] = Syearchild3 + " - " + Eyearchild3;
                        dr20["EAmount"] = Math.Max((Eyearchild3 - Syearchild3 + 1) * Convert.ToDouble(dst_education.Tables[0].Rows[2]["amount"]), 0).ToString("#,##0");
                        dr20["Index"] = Convert.ToDouble(dst_education.Tables[0].Rows[2]["indexation"]) + " %";
                        dr20["TotalAmount"] = Convert.ToDouble(Convert.ToDouble(Convert.ToString(EduTlt3).Replace(",", string.Empty))).ToString("#,##0");
                        dt20.Rows.Add(dr20);
                        try
                        {
                            GTotal = GTotal + Convert.ToDouble(Convert.ToString(EduTlt3).Replace(",", string.Empty));

                          
                        }
                        catch
                        {

                        }
                    }

                    else if (i == 3)
                    {

                        EduWAmt4 = Convert.ToDouble(dst_education.Tables[0].Rows[3]["amount"]) * (Math.Pow((1 + Convert.ToDouble(dst_education.Tables[0].Rows[3]["indexation"]) / 100), (Convert.ToDouble(dst_education.Tables[0].Rows[3]["sdate"]) - cyear)));
                        syear4 = Convert.ToInt32(dst_education.Tables[0].Rows[3]["sdate"]) - cyear + 1;
                        Eyear4 = Convert.ToInt32(dst_education.Tables[0].Rows[3]["edate"]) - cyear + 1;
                        index4 = (1 + Convert.ToDouble(dst_education.Tables[0].Rows[3]["indexation"]) / 100);
                        Syearchild4 = Convert.ToInt32(dst_education.Tables[0].Rows[3]["sdate"]);
                        Eyearchild4 = Convert.ToInt32(dst_education.Tables[0].Rows[3]["edate"]);

                        DataRow dr20 = dt20.NewRow();
                        dr20["Name"] = dst_education.Tables[0].Rows[3]["name"];
                        dr20["EducationYear"] = Syearchild4 + " - " + Eyearchild4;
                        dr20["EAmount"] = Math.Max((Eyearchild4 - Syearchild4 + 1) * Convert.ToDouble(dst_education.Tables[0].Rows[3]["amount"]), 0).ToString("#,##0");
                        dr20["Index"] = Convert.ToDouble(dst_education.Tables[0].Rows[3]["indexation"]) + " %";
                        dr20["TotalAmount"] = Convert.ToDouble(Convert.ToDouble(Convert.ToString(EduTlt4).Replace(",", string.Empty))).ToString("#,##0");
                        dt20.Rows.Add(dr20);
                        try
                        {
                            GTotal = GTotal + Convert.ToDouble(Convert.ToString(EduTlt4).Replace(",", string.Empty));

                           
                        }
                        catch
                        {

                        }
                    }
                    Session["GrandTotalEdu"] = "";
                    Session["GrandTotalEdu"] = GTotal;

                  

                }

            }

            e.DataSources.Add(new ReportDataSource("IdikharEdu1", dt20));
            e.DataSources.Add(new ReportDataSource("IdikharEduDetails", dstedu.Tables[0]));

        }
        catch
        {

        }

    }
    
}