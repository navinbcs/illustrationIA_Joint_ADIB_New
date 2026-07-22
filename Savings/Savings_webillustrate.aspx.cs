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
using System.Data.Common;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;

public partial class Savings_webillustrate : System.Web.UI.Page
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

    int v_age2 = 0;
    int v_gender2 = 0;
    int v_smoker2 = 0;
    int v_sa2 = 0;
    int ci_amt2 = 0;
    int ptd_amt2 = 0;
    int hcb_amt2 = 0;
    int adb_amt2 = 0;
    int atpd_amt2 = 0;
    int fib_amt2 = 0;
    int fib_term2 = 0;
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
            if (Session["disb_uid"] == "" || Session["UEmail"] == "" || Session["Distributor"] == "")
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
        string strPath = "";

        StringBuilder sb = new StringBuilder();
        sb.Append(db_func.GetRandomNumber(30, 90));
        sb.Append(db_func.GetRandomNumber(12, 56));
        sb.Append(db_func.GetRandomNumber(9, 19));
        sb.Append(db_func.GetRandomNumber(7, 45));

      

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


                sp_sqry = "";
                sp_sqry = "insert into tbl_usr_log(User_Id,Distributor,Plan_Type,Plan_Name,Sub_dt,Ipadd,MobileNo) values('" + Session["UEmail"] + "','" + Session["disb_uid"] + "','Savings-Single Term','" + plan_code + "','" + DateTime.Today.ToString("MM/dd/yyyy") + "','" + strClientIP + "','" + MobileNo + "')";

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
            dr["CountryofResidence"] = "UAE";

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
            dr2["AnnualContribution"] = Convert.ToDouble(contri * Convert.ToInt16(dst_dt.Tables[0].Rows[0]["frequency"])).ToString("#,##0");
            dr2["TotalContribution"] = Convert.ToDouble(contri * Convert.ToInt16(dst_dt.Tables[0].Rows[0]["frequency"])*Cterm).ToString("#,##0");            
          
                dr2["Frequency"] = "Single";
      
            dr2["PlanTerm"] = 85-v_age;
            dr2["ContributionTerm"] = 85 - v_age;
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
            dr3["Term"] = Convert.ToString(85-v_age);
            dt3.Rows.Add(dr3);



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
     




            DataTable dt41 = new DataTable();
            dt41.Clear();
            dt41.Columns.Add("p_year");
            dt41.Columns.Add("prem_paid");
            dt41.Columns.Add("fund");
            dt41.Columns.Add("csv");
            dt41.Columns.Add("Donation");
            dt41.Columns.Add("DeathBenefit");
   

            DataTable dt441 = new DataTable();
            dt441.Clear();
            dt441.Columns.Add("p_year");
            dt441.Columns.Add("prem_paid");
            dt441.Columns.Add("fund");
            dt441.Columns.Add("csv");
             dt441.Columns.Add("Donation");
            dt441.Columns.Add("DeathBenefit");
  

            DataTable dt55 = new DataTable();
            dt55.Clear();
            dt55.Columns.Add("p_year");
            dt55.Columns.Add("prem_paid");
            dt55.Columns.Add("fund");
            dt55.Columns.Add("csv");
              dt55.Columns.Add("Donation");
            dt55.Columns.Add("DeathBenefit");
    

            DataTable dt555 = new DataTable();
            dt555.Clear();
            dt555.Columns.Add("p_year");
            dt555.Columns.Add("prem_paid");
            dt555.Columns.Add("fund");
            dt555.Columns.Add("csv");
            dt555.Columns.Add("Donation");
            dt555.Columns.Add("DeathBenefit");
        
            //  Fund value - 20Years - 0 Percntage

            DataTable dt0 = new DataTable();
            dt0.Clear();
            dt0.Columns.Add("p_year");
            dt0.Columns.Add("prem_paid");
            dt0.Columns.Add("fund");
            dt0.Columns.Add("csv");
            dt0.Columns.Add("Donation");
            dt0.Columns.Add("DeathBenefit");


            //  Fund value - 100Years - 0 Percntage



            DataTable dt01 = new DataTable();
            dt01.Clear();
            dt01.Columns.Add("p_year");
            dt01.Columns.Add("prem_paid");
            dt01.Columns.Add("fund");
            dt01.Columns.Add("csv");
            dt01.Columns.Add("Donation");
            dt01.Columns.Add("DeathBenefit");

            double total_amt = 0;
            double fund_end = 0;
            double fund_end5 = 0;
        double TheOption = 0;
        double total_NetCharge = 0;
                

        int i = 0;
            DataSet dst_fund20_5Percentage = new DataSet();
            DataSet dst_fund20 = new DataSet();
            DataSet dst_fund20_3Percentage = new DataSet();
            DataSet dst_fund20_0 = new DataSet();
            DataSet dst_fund201 = new DataSet();


            Idikharcalc Idikhar_calc = new Idikharcalc();

            

            //my_contr.Text = my_contr.Text.Replace(",", string.Empty);

           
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

            double p_load = 0;
            double pptd_load = 0;
        double TotalMortality = 0;
        double TotalDonation = 0;
        double PBR = 0;
 





            Savingscalc Sav_cal = new Savingscalc();



                try
                {
                    dst_fund20 = Sav_cal.CalcNewProduct(plan_code, v_age, contri, v_curr, growthRate, v_gender, 1, v_smoker, v_sa);

         
                }
                catch
                {

                }

                //try
                //{
                //    dst_fund20_5Percentage = Sav_cal.CalcNewProduct(plan_code, v_age, contri, v_curr, 4, v_gender, 1, v_smoker, v_sa);
                //}

                //catch
                //{

                //}











                try
                {

           


                for (i = 0; i <= Convert.ToInt32(dst_fund20.Tables[0].Rows.Count); i++)
                {
                    if (i < 20)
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



                        if (i < 10)
                        {

                            DataRow dr_Chart = dt_Chart.NewRow();
                            dr_Chart["Year"] = Convert.ToInt16(dst_fund20.Tables[0].Rows[i][0]);
                            dr_Chart["Contribution"] = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[0][1]);

                            if ( i==0)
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

                        }

                        TotalFund = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][2]).ToString("#,##0");
                    }

                    if (i == (v_trms - 1))
                    {
                        TotalMortality = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][4]);
                        TotalDonation = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][8]);
                    }



                }
                }
                catch
                {

                }


                try
                {

             

                for (i = 0; i <= Convert.ToInt32(dst_fund20.Tables[1].Rows.Count); i++)
                {

                    DataRow dr41 = dt41.NewRow();
                    dr41["p_year"] = Convert.ToInt32(dst_fund20.Tables[1].Rows[i][0]);
                    dr41["prem_paid"] = Convert.ToDouble((double)dst_fund20.Tables[1].Rows[i][1]).ToString("#,##0");
                    dr41["fund"] = Convert.ToDouble((double)dst_fund20.Tables[1].Rows[i][2]).ToString("#,##0");
                    fund_end = Convert.ToDouble((double)dst_fund20.Tables[1].Rows[i][2]);
                    dr41["csv"] = Convert.ToDouble((double)dst_fund20.Tables[1].Rows[i][3]).ToString("#,##0");
                    dr41["Donation"] = Convert.ToDouble((double)dst_fund20.Tables[1].Rows[i][5]).ToString("#,##0");
                    dr41["DeathBenefit"] = Convert.ToDouble((double)dst_fund20.Tables[1].Rows[i][6]).ToString("#,##0");
            
                    fund_end5 = Convert.ToDouble((double)dst_fund20.Tables[1].Rows[i][2]);
            
                    dt41.Rows.Add(dr41);

                    TotalFund = Convert.ToDouble((double)dst_fund20.Tables[1].Rows[i][2]).ToString("#,##0");
                    try
                    {
                        PBR = Convert.ToDouble((double)dst_fund20.Tables[1].Rows[i]["PBR"]);
                    }
                    catch
                    {

                    }
                  



                    if (i == (v_trms - 1))
                    {
                        TotalMortality = Convert.ToDouble((double)dst_fund20.Tables[1].Rows[i][4]);
                        TotalDonation = Convert.ToDouble((double)dst_fund20.Tables[1].Rows[i][8]);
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

                try
                {



                    for (i = 1; i <= v_trms; i++)
                    {

                        dt21.Columns.Add("Year" + i);
                        dr21["Year" + i] = i;



                        dt22.Columns.Add("PlanPer" + i);
                        dr22["PlanPer" + i] = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i - 1][7]).ToString("#,##0") + "%";

                    }



                    dt21.Rows.Add(dr21);
                    dt22.Rows.Add(dr22);

                }
                catch
                {

                }


                try
                {

                    dst_fund20_0 = Sav_cal.CalcNewProduct(plan_code, v_age, contri, v_curr, 0, v_gender, 1, v_smoker, v_sa);



                }
                catch
                {
                }


                try
                {
                    dst_fund20_3Percentage = Sav_cal.CalcNewProduct(plan_code, v_age, contri, v_curr, 3, v_gender, 1, v_smoker, v_sa);


                }
                catch
                {
                }



                // Zero Percentage


                try
                {
                    for (i = 0; i <= Convert.ToInt32(dst_fund20_0.Tables[0].Rows.Count); i++)
                    {
                        if (i < 20)
                        {
                            DataRow dr0 = dt0.NewRow();
                            dr0["p_year"] = Convert.ToInt32(dst_fund20_0.Tables[0].Rows[i][0]);
                            dr0["prem_paid"] = Convert.ToDouble((double)dst_fund20_0.Tables[0].Rows[i][1]).ToString("#,##0");
                            dr0["fund"] = Convert.ToDouble((double)dst_fund20_0.Tables[0].Rows[i][2]).ToString("#,##0");
                            dr0["csv"] = Convert.ToDouble((double)dst_fund20_0.Tables[0].Rows[i][3]).ToString("#,##0");
                            dr0["Donation"] = Convert.ToDouble((double)dst_fund20_0.Tables[0].Rows[i][5]).ToString("#,##0");
                            dr0["DeathBenefit"] = Convert.ToDouble((double)dst_fund20_0.Tables[0].Rows[i][6]).ToString("#,##0");

                            dt0.Rows.Add(dr0);

                        }




                    }

                }
                catch
                {

                }


                try
                {
                    for (i = 0; i <= Convert.ToInt32(dst_fund20_0.Tables[1].Rows.Count); i++)
                    {

                        DataRow dr01 = dt01.NewRow();
                        dr01["p_year"] = Convert.ToInt32(dst_fund20_0.Tables[1].Rows[i][0]);
                        dr01["prem_paid"] = Convert.ToDouble((double)dst_fund20_0.Tables[1].Rows[i][1]).ToString("#,##0");
                        dr01["fund"] = Convert.ToDouble((double)dst_fund20_0.Tables[1].Rows[i][2]).ToString("#,##0");
                        dr01["csv"] = Convert.ToDouble((double)dst_fund20_0.Tables[1].Rows[i][3]).ToString("#,##0");
                        dr01["Donation"] = Convert.ToDouble((double)dst_fund20_0.Tables[1].Rows[i][5]).ToString("#,##0");
                        dr01["DeathBenefit"] = Convert.ToDouble((double)dst_fund20_0.Tables[1].Rows[i][6]).ToString("#,##0");
                        dt01.Rows.Add(dr01);






                    }

                }
                catch
                {

                }


                         try
                {

                for (i = 0; i <= Convert.ToInt32(dst_fund20_3Percentage.Tables[0].Rows.Count); i++)
                {
                    if (i < 20)
                    {
                        DataRow dr44 = dt44.NewRow();
                        dr44["p_year"] = Convert.ToInt32(dst_fund20_3Percentage.Tables[0].Rows[i][0]);
                        dr44["prem_paid"] = Convert.ToDouble((double)dst_fund20_3Percentage.Tables[0].Rows[i][1]).ToString("#,##0");
                        dr44["fund"] = Convert.ToDouble((double)dst_fund20_3Percentage.Tables[0].Rows[i][2]).ToString("#,##0");
                        dr44["csv"] = Convert.ToDouble((double)dst_fund20_3Percentage.Tables[0].Rows[i][3]).ToString("#,##0");
                        dr44["Donation"] = Convert.ToDouble((double)dst_fund20_3Percentage.Tables[0].Rows[i][5]).ToString("#,##0");
                        dr44["DeathBenefit"] = Convert.ToDouble((double)dst_fund20_3Percentage.Tables[0].Rows[i][6]).ToString("#,##0");
                  
                        dt44.Rows.Add(dr44);

                    }




                }
                }
                         catch
                         {
                         }

  try
                {

                for (i = 0; i <= Convert.ToInt32(dst_fund20_3Percentage.Tables[1].Rows.Count); i++)
                {

                    DataRow dr441 = dt441.NewRow();
                    dr441["p_year"] = Convert.ToInt32(dst_fund20_3Percentage.Tables[1].Rows[i][0]);
                    dr441["prem_paid"] = Convert.ToDouble((double)dst_fund20_3Percentage.Tables[1].Rows[i][1]).ToString("#,##0");
                    dr441["fund"] = Convert.ToDouble((double)dst_fund20_3Percentage.Tables[1].Rows[i][2]).ToString("#,##0");
                    dr441["csv"] = Convert.ToDouble((double)dst_fund20_3Percentage.Tables[1].Rows[i][3]).ToString("#,##0");
                    dr441["Donation"] = Convert.ToDouble((double)dst_fund20_3Percentage.Tables[1].Rows[i][5]).ToString("#,##0");
                    dr441["DeathBenefit"] = Convert.ToDouble((double)dst_fund20_3Percentage.Tables[1].Rows[i][6]).ToString("#,##0");
                
                    dt441.Rows.Add(dr441);






                }
                }
  catch
  {
  }








  try
  {

      dst_fund201 = Sav_cal.CalcNewProduct(plan_code, v_age, contri, v_curr, growthRate, v_gender, 1, v_smoker, v_sa);





      try
      {

    

      for (i = 0; i <= Convert.ToInt32(dst_fund201.Tables[0].Rows.Count); i++)
      {
          if (i <= 19)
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







      for (i = 0; i <= Convert.ToInt32(dst_fund201.Tables[1].Rows.Count); i++)
      {

          DataRow dr44 = dt555.NewRow();
          dr44["p_year"] = Convert.ToInt32(dst_fund201.Tables[1].Rows[i][0]);
          dr44["prem_paid"] = Convert.ToDouble((double)dst_fund201.Tables[1].Rows[i][7]).ToString("#,##0") + "%";
          dr44["fund"] = Convert.ToDouble((double)dst_fund201.Tables[1].Rows[i][4]).ToString("#,##0");
          dr44["csv"] = Convert.ToDouble((double)dst_fund201.Tables[1].Rows[i][3]).ToString("#,##0");
          dr44["Donation"] = 0;
          dr44["DeathBenefit"] = 0;
                  dt555.Rows.Add(dr44);


      }

  }
  catch
  {
  }


















                DataTable dt5 = new DataTable();
                dt5.Clear();
                dt5.Columns.Add("MedicalReqs");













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

                reportViewer1.Reset();




                strPath = Server.MapPath("~/Savings/Savingreport/SavingsIA.rdlc");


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
                ReportDataSource datasource8 = new ReportDataSource("IdikharFundGrowth3", dt41);
                ReportDataSource datasource9 = new ReportDataSource("IdikharFundGrowth4", dt441);
                ReportDataSource datasource10 = new ReportDataSource("IdikharFundGrowth5", dt55);
                ReportDataSource datasource11 = new ReportDataSource("IdikharFundGrowth6", dt555);
                ReportDataSource datasource16 = new ReportDataSource("IdikharFundGrowth0", dt0);
                ReportDataSource datasource17 = new ReportDataSource("IdikharFundGrowth01", dt01);

                ReportDataSource datasource15 = new ReportDataSource("PlanCharges", dt_Chart);
        
        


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
                reportViewer1.LocalReport.DataSources.Add(datasource9);
                reportViewer1.LocalReport.DataSources.Add(datasource10);
                reportViewer1.LocalReport.DataSources.Add(datasource11);
                reportViewer1.LocalReport.DataSources.Add(datasource16);
                reportViewer1.LocalReport.DataSources.Add(datasource17);


                reportViewer1.LocalReport.DataSources.Add(datasource15);



                string strLoad = "";

                if (Convert.ToInt16(Session["Resident_Id"]) != 0)
                {
                    strLoad = " NR Illustration.";

                }

                ReportParameter[] parameters = new ReportParameter[25];


          
                if (PBR > 10)
                {

                    parameters[0] = new ReportParameter("hidden", "true");
                }
                else
                {
                    parameters[0] = new ReportParameter("hidden", "false");
                }
              


                parameters[1] = new ReportParameter("growthValue", growthRate + "%");


                parameters[2] = new ReportParameter("Reghidden", "true");


                string Query_str;
                double bonus = 0;
                double bonus_amt = 0;
                double Total_contribution_amt = 0;




                parameters[3] = new ReportParameter("fundend", Convert.ToString(fund_end.ToString("#,##0")));

                //****************************************************************************************************************************
                parameters[4] = new ReportParameter("fundend5", Convert.ToString(TotalDonation.ToString("#,##0")));
                parameters[5] = new ReportParameter("bonus_val", Convert.ToString(Total_contribution_amt.ToString("#,##0")));

                //*****************************************************************************************************************************


                parameters[6] = new ReportParameter("Fundgrw", "true");
                parameters[7] = new ReportParameter("Fundgrw100", "true");

                string option = Convert.ToString(Total_contribution_amt.ToString("#,##0"));
                string totalD = Convert.ToString(TotalDonation.ToString("#,##0"));


                double GrandTotalEdu = 0;

                parameters[8] = new ReportParameter("GrdTotal", TotalFund.ToString());//Session["GrandTotalEdu"].ToString());
                parameters[9] = new ReportParameter("illustID", illustID);
                parameters[10] = new ReportParameter("Validity", str_validdate.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture));
                parameters[11] = new ReportParameter("Load", strLoad);
                parameters[12] = new ReportParameter("PlanYear20", "x");
                parameters[13] = new ReportParameter("Percent", "x");
                parameters[14] = new ReportParameter("PlanYear20AR", "x");
                parameters[15] = new ReportParameter("option", option);
                parameters[16] = new ReportParameter("totalDonation", totalD);

                if (plan_code == "WPT")
                {

                   if ((Convert.ToInt32(v_age)) > 59)
                   {
        		      parameters[17] = new ReportParameter("PlanCode", "WP2+");
                      parameters[18] = new ReportParameter("RptName", "Wealth Plus (WP2+)");
                   }
		           else
			       {
                      parameters[17] = new ReportParameter("PlanCode", "WP2");
                      parameters[18] = new ReportParameter("RptName", "Wealth Plus (WP2)");
			       }
                 //   parameters[17] = new ReportParameter("PlanCode", "WP2");
                  //  parameters[18] = new ReportParameter("RptName", "Wealth Plus (WP2)");
                    parameters[19] = new ReportParameter("RptNameAR", "توضيح منفع التكافل لخطة الثروة الاضافية");
                    parameters[20] = new ReportParameter("RptNameAR2", "تفاصيل الصرف لخطة الثروة الاضافية");
        
                }
                else if (plan_code == "UP")
                {

 		            if ((Convert.ToInt32(v_age)) > 59)
                    {

        	            parameters[17] = new ReportParameter("PlanCode", "UP2+");
                        parameters[18] = new ReportParameter("RptName", "Momayaz (UP2+)");
                    }
		            else
			        {
                        parameters[17] = new ReportParameter("PlanCode", "UP2");
                        parameters[18] = new ReportParameter("RptName", "Momayaz (UP2)");
			        }
                    parameters[19] = new ReportParameter("RptNameAR", "توضيح منفع التكافل لخطة المميز ");
                    parameters[20] = new ReportParameter("RptNameAR2", "تفاصيل الصرف لخطة المميز");
        

                }
                if (Session["Distributor"].ToString() == "1")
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
                    sqlquery = "select BRS_NARRATION from BUSINESS_RULE_SETUP where BRS_DESC = 'Momayaz/Wealth Single Contribution' And AccountCode ='" + Session["disb_uid"].ToString().ToLower() + "'";
                    myCommand = new SqlCommand(sqlquery, myConnection);
                    dr12 = myCommand.ExecuteReader();
                    dr12.Read();
       
                    if (dr12.HasRows == true)
                    {
                        parameters[21] = new ReportParameter("CommissionsEng", " - The referral fee payable to the Bank is " + dr12[0] + " of the Single Contribution which is payable in year one.");
                        parameters[22] = new ReportParameter("CommissionsAr", "رسوم الإحالة المستحقة للمصرف هي " + dr12[0] + " من المساهمة الوحيدة و تدفع في السنة الأولى");
            }
                    else
                    {
                        if ((Session["disb_uid"].ToString().ToUpper() == "EIB") || (Session["disb_uid"].ToString().ToUpper() == "EIBREF"))
                        {
                            //salman 1 june 2023
                            parameters[21] = new ReportParameter("CommissionsEng", " - The referral fee payable to the Bank is 3.8% of the Single Contribution which is payable in year one.");
                            parameters[22] = new ReportParameter("CommissionsAr", "رسوم الإحالة المستحقة للمصرف هي 3.8٪ من المساهمة الوحيدة و تدفع في السنة الأولى");
                            //parameters[21] = new ReportParameter("CommissionsEng", " - The referral fee payable to the Bank is 3.6% of the Single Contribution which is payable in year one.");
                            //parameters[22] = new ReportParameter("CommissionsAr", "رسوم الإحالة المستحقة للمصرف هي 3.6٪ من المساهمة الوحيدة و تدفع في السنة الأولى");

                        }
                        else if ((Session["disb_uid"].ToString().ToUpper() == "ENBD") || (Session["disb_uid"].ToString().ToUpper() == "ENBDREF"))
                        {
                            parameters[21] = new ReportParameter("CommissionsEng", " - The referral fee payable to the Bank is 4% of the Single Contribution which is payable in year one.");
                            parameters[22] = new ReportParameter("CommissionsAr", "رسوم الإحالة المستحقة للمصرف هي 4٪ من المساهمة الوحيدة و تدفع في السنة الأولى");

                        }
                        else
                        {
                            parameters[21] = new ReportParameter("CommissionsEng", " - The total maximum Commission payable to the distributor is 4.5% of the Single Contribution which is payable in year one.");
                            parameters[22] = new ReportParameter("CommissionsAr", "الحد الأقصى للعمولة المستحقة للموزع هو 4.5٪ من المساهمة الوحيدة و تدفع في السنة الأولى");
                        }
                     }
                }
                else
                {
                    parameters[21] = new ReportParameter("CommissionsEng", "");
                    parameters[22] = new ReportParameter("CommissionsAr", "");
                }

                if ((Session["disb_uid"].ToString().ToUpper() == "EIB") || (Session["disb_uid"].ToString().ToUpper() == "EIBREF")|| (Session["disb_uid"].ToString().ToUpper() == "ENBD") || (Session["disb_uid"].ToString().ToUpper() == "ENBDREF"))
                {
                    parameters[23] = new ReportParameter("BankResp", "<b>Bank Responsibility: </b> The Bank refers its Eligible Customers who want to apply for a Takaful Product to Salama to offer and sell its Takaful Products and Takaful related services to such customers.");
                    parameters[24] = new ReportParameter("BankRespAr", "<b>مسؤولية البنك:</b> يحيل البنك عملائه المؤهلين الذين يرغبون في التقدم بطلب للحصول على منتج تكافل إلى شركة سلامة لعرض وبيع منتجات التكافل والخدمات المتعلقة بالتكافل لهؤلاء العملاء.");
                }

                else
                {
                    parameters[23] = new ReportParameter("BankResp", "<b>Distributor Responsibility: </b> The Distributor shall act as marketing channel for SALAMA and refer its Customers who want to apply for the Takaful Product and submit all such reports, statements, information or documents of its Customer as may reasonably be required by the provisions to SALAMA.");
                    parameters[24] = new ReportParameter("BankRespAr", "<b>مسؤولية الموزع:</b> يجب أن يعمل الموزع كقناة تسويقية لشركة سلامة ويحيل عملائه الذين يرغبون في التقدم بطلب للحصول على منتج التكافل وتقديم جميع التقارير أو البيانات أو المعلومات أو المستندات لزبائنهم التي قد تكون مطلوبة بشكل معقول بموجب الأحكام إلى شركة سلامة.");
    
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
                catch (Exception ex)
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
                try
                {

                    string[] inputFiles = new String[3];
                    inputFiles[0] = rpt_path2;
                    inputFiles[1] = Server.MapPath(@"~\App_Data\Fund\FundFacts202106.pdf");

                    if ((Session["disb_uid"].ToString().ToUpper() == "MASHREQ") || (Session["disb_uid"].ToString().ToUpper() == "MASHREQREF") || (Session["disb_uid"].ToString().ToUpper() == "FAB"))
                    {
                        if (plan_code == "WPT")
                        {
                            inputFiles[2] = Server.MapPath(@"~\App_Data\KFD\KFD_WEALTHPLUS_MASHREQ.pdf");
                        }
                        else
                        {
                            inputFiles[2] = Server.MapPath(@"~\App_Data\KFD\KFD_MOMAYAZ_MASHREQ.pdf");
                        }
                    }

                    else
                    {
                        if (plan_code == "WPT")
                        {
                            inputFiles[2] = Server.MapPath(@"~\App_Data\KFD\KFD_WEALTHPLUS_BASIC.pdf");
                        }
                        else
                        {
                            inputFiles[2] = Server.MapPath(@"~\App_Data\KFD\KFD_MOMAYAZ_BASIC.pdf");
                        }
                    }
              
                    PdfMerge.MergeFiles(path3, inputFiles);
                    string randomName = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();
                    string filePath = Server.MapPath("~/IdikharSecure/Output/" + @"\" + randomName + ".pdf");       // path3 + @"\" + randomName + ".pdf";

                    System.IO.File.Copy(path3, filePath);


                    rpt_path = filePath;

                }
                catch
                {

                }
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