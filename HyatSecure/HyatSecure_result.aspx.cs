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
using System.Data.OleDb;
using System.Security.Cryptography;
using System.Configuration;


public partial class HyatSecure_result : System.Web.UI.Page
{
    string physicalPath3 = HttpContext.Current.Request.MapPath(@"~\App_Data\dbhyat2.mdb");

     string sqlconn = ConfigurationManager.ConnectionStrings["SqlDBCon"].ConnectionString;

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
    //          //  encryptor.Padding = PaddingMode.Zeros;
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

    //Comment by salman 27 June 2024
    //private string Decrypt(string cipherText)
    //{
    //    try
    //    {
    //        string EncryptionKey = "MAKV2SPBNI99212";
    //        cipherText = cipherText.Replace(" ", "+");
    //        byte[] cipherBytes = Convert.FromBase64String(cipherText);
    //        using (Aes encryptor = Aes.Create())
    //        {
    //            Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
    //            encryptor.Key = pdb.GetBytes(32);
    //            encryptor.IV = pdb.GetBytes(16);
    //            using (MemoryStream ms = new MemoryStream())
    //            {
    //                using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
    //                {
    //                    cs.Write(cipherBytes, 0, cipherBytes.Length);
    //                    cs.Close();
    //                }
    //                cipherText = Encoding.Unicode.GetString(ms.ToArray());
    //            }
    //        }
    //        return cipherText;
    //    }
    //    catch
    //    {
    //        return null;
    //    }

    //}
    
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

        int Nation_discount=0, Nation_discount2=0;
        int joint_life=0;
        string plan_code="" ;
            double v_sa=0;
        int v_age=0;
            int v_gender=0;
                int v_smoker=0;
                    int v_trms=0;
                         string v_curr="";
                             int V_Freq=0;
                                 double  growthRate=0;
                                     int Woc=0;
                                     int Woc1 = 0;
                                         int ci=0;
                                             int ptd=0;
                                                 int hcb=0;
                                                     int adb=0;
        
        int atpd=0;
            int fib=0;
            int Woc2 = 0;
            int ci2 = 0;
            int ptd2 = 0;
            int hcb2 = 0;
            int adb2 = 0;

            int atpd2 = 0;
            int fib2 = 0;
                int Woc_type=0;
                    double ci_amt=0;
                        double ptd_amt=0;
                            double hcb_amt=0;
        double adb_amt=0;
            double atpd_amt=0;
                double fib_amt=0;
                    int fib_term=0;
                        double v_sa2=0;
                            int v_age2=0;
                                int v_gender2=0;
                                    int v_smoker2=0;
                                       double ci_amt2=0;
                                           double ptd_amt2=0;
                                               double hcb_amt2=0;
                                              double adb_amt2=0;
                                                  double atpd_amt2=0;
                                                      double fib_amt2=0;
                                                          int fib_term2=0;
        string resident_exclu = "";
    string resident_exclu2 = "";
    string travel_Res_path;
     int Resident_exclu;
  int Resident_exclu_life2 ;
  int Resident_exclu2_life2;
    string resident_exclu_name = "";
    string resident_exclu_name2 = "";
    int mid_id = 0;
        //salman 3 feb 2023
        //new 
        //string cconn1 = ConfigurationManager.ConnectionStrings["Microsoft_Jet_OLEDB"].ConnectionString;
        //string cconn = cconn1 + physicalPath3 + " ";
        //old
        string cconn = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + physicalPath3 + " ";
        if (IsPostBack == false)
            {
             if (Session["disb_uid"] == "")
            {
                Session.Abandon();
                Response.Redirect(@"..\login.aspx");
            }
            if (Session["disb_uid"] == "" || Session["UEmail"] == "")
            {
                Session.Abandon();
                Response.Redirect(@"..\login.aspx");
            }
            btn_sav.Attributes.Add("OnClick", "window.close();");

        int mid;
            // New 27 June 2024 salman 
            mid = Convert.ToInt32(AesCryptoService.DecryptStringFromBytes_Aes(Request.QueryString["Pid"]));
            //mid = Convert.ToInt32(Decrypt(Request.QueryString["Pid"]));

        lblplanid.Text = mid.ToString();

        DataSet dst_dt = new DataSet();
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
            prod_sqry_4 = "update hyat set  lockdata=0 where ill_id=" + Convert.ToDouble(lblplanid.Text) + "";
            prod_mCmmd_4 = new OleDbCommand(prod_sqry_4, myconnection_4);
            prod_mCmmd_4.ExecuteNonQuery();
            myconnection_4.Close();
            prod_mCmmd_4.Cancel();

       
            
            if (myconnection_4.State == ConnectionState.Open)
            {
                myconnection_4.Close();
            }

            myconnection_4.Open();
            prod_sqry_4 = "";
            prod_sqry_4 = "Select * from  hyat where ill_id=" + mid + " and lockdata=0 ";
            OleDbDataAdapter oledbAdapter = new OleDbDataAdapter(prod_sqry_4, myconnection_4);
                    oledbAdapter.Fill(dst_dt);
                    oledbAdapter.Dispose();
                    //myconnection_4.Dispose();
                    myconnection_4.Close();


                    if (myconnection_4.State == ConnectionState.Open)
                    {
                        myconnection_4.Close();
                    }

                    myconnection_4.Open();
                    prod_sqry_4 = "";
                    prod_sqry_4 = "delete tbl_withdrawal where plan_id=" + Convert.ToDouble(lblplanid.Text) + "";
                    prod_mCmmd_4 = new OleDbCommand(prod_sqry_4, myconnection_4);
                    prod_mCmmd_4.ExecuteNonQuery();
                    myconnection_4.Close();
                    prod_mCmmd_4.Cancel();


                    myconnection_4.Open();
                    prod_sqry_4 = "";
                    prod_sqry_4 = "delete tbl_regular where plan_id=" + Convert.ToDouble(lblplanid.Text) + "";
                    prod_mCmmd_4 = new OleDbCommand(prod_sqry_4, myconnection_4);
                    prod_mCmmd_4.ExecuteNonQuery();
                    myconnection_4.Close();
                    prod_mCmmd_4.Cancel();


        }
        catch
        {

        }



        try
        {

            if (dst_dt.Tables[0].Rows.Count >0 )
            {

            }
            else
            {
                ClientScript.RegisterStartupScript(Page.GetType(), "myalert", "alert('  Please Process the new values before generating the Illustration  ');", true);

            }

        }
        catch
        {
            lblerror.Visible = true;
            lblerror.Text = "Error Occurred";
        }

        //try
        //{
        //    string str_url;
        //    int mid_id = Convert.ToInt32(lblplanid.Text);
        //    str_url = "HyatSecure_illustrate.aspx?Pid=" + Encrypt(mid_id.ToString());
        //    Opennewwindow(btnIllustrate, str_url);
        //}
        //catch
        //{

        //}

        try
        {
         
             mid_id = Convert.ToInt32(lblplanid.Text);
        }
        catch
        {

        }



        try
        {
            if (dst_dt.Tables[0].Rows.Count > 0)
            {
                joint_life = Convert.ToInt32( dst_dt.Tables[0].Rows[0]["joint_life"]);


                if (joint_life ==1)
                {
                    lblname2.Text = Convert.ToString(dst_dt.Tables[0].Rows[0]["Holder_Name2"]);
                    lblage2.Text = Convert.ToString(dst_dt.Tables[0].Rows[0]["age2"]);
                    lblnationality2.Text = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality2"]);
                    lblBirthCountry2.Text = Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry2"]);
                    v_age2 = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["age2"]);
                    v_gender2=Convert.ToInt16(dst_dt.Tables[0].Rows[0]["gender2"]);
                    
                    
                if(Convert.ToInt16(dst_dt.Tables[0].Rows[0]["gender2"]) == 0)
                {
                       lblgender2.Text = "Male";
                }
                else
                {
                    lblgender2.Text = "Female";
                }
                    v_smoker2 = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["Smoker2"]);

                      v_sa2 = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["sa2"]);

                if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["Smoker2"]) == 0)
                {
                    lblsmoker2.Text = "Non-Smoker";
                }
                else
                {
                    lblsmoker2.Text = "Smoker";
                }



                if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["ptd2"]) == 1)
                {
                    ptd2 = 1;
                    ptd_amt2 = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["v_ptd_sa2"]);
                }
                else
                {
                    ptd2 = 0;
                    ptd_amt = 0;
                }

                if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["ci2"]) == 1)
                {
                    ci2 = 1;
                    ci_amt2 = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["v_ci_sa2"]);
                }
                else
                {
                    ci2 = 0;
                    ci_amt2 = 0;
                }

                if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["hcb2"]) == 1)
                {
                    hcb2 = 1;
                    hcb_amt2 = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["v_hcb_sa2"]);
                }
                else
                {
                    hcb2 = 0;
                    hcb_amt2 = 0;
                }

                if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["fib2"]) == 1)
                {
                    fib2 = 1;
                    fib_amt2 = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["v_fib_cont2"]);
                    fib_term2 = Convert.ToInt32(dst_dt.Tables[0].Rows[0]["v_fib_trm2"]);
                }
                else
                {
                    fib2 = 0;
                    fib_amt2 = 0;
                    fib_term2 = 0;
                }
                if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["adb2"]) == 1)
                {
                    adb2 = 1;
                    adb_amt2 = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["v_adb_sa2"]);

                }
                else
                {
                    adb2 = 0;
                    adb_amt2 = 0;
                }

                if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["ad2"]) == 1)
                {
                    atpd2 = 1;
                    atpd_amt2 = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["v_ad_sa2"]);

                }
                else
                {
                    atpd2 = 0;
                    atpd_amt2 = 0;
                }


                if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["woc_e2"]) == 1)
                {
                    Woc2 = 1;


                }
                else
                {
                    Woc2 = 0;

                }

             
                    try
                    {


                        OleDbConnection myconnection = new OleDbConnection(cconn);
                        string prod_query = "";

                        OleDbCommand prod_mCmmd;
                        OleDbDataReader prod_dr;
                        myconnection.Open();
                        prod_query = "select rate_disc from Nationality where nationality_nm ='" + Convert.ToString(lblnationality2.Text) + "' ";
                        prod_mCmmd = new System.Data.OleDb.OleDbCommand(prod_query, myconnection);

                        prod_dr = prod_mCmmd.ExecuteReader();
                        prod_dr.Read();
                        Nation_discount2 = 0;
                        Nation_discount2 = Convert.ToInt16(prod_dr[0]);
                        myconnection.Close();
                        prod_mCmmd.Cancel();
                    }
                    catch
                    {

                    }


                }

                

                else
                {
                    Menu1.Items.RemoveAt(1);
                }
                lblname.Text = Convert.ToString(dst_dt.Tables[0].Rows[0]["Holder_Name"]);
                lblage.Text = Convert.ToString(dst_dt.Tables[0].Rows[0]["age"]);
                v_age = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["age"]);
                lblnationality.Text = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality"]);
                 lblgrowth2.Text =  Convert.ToString(dst_dt.Tables[0].Rows[0]["Growth"]);
                 growthRate = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["Growth"]);
                 lblterm2.Text = Convert.ToString(dst_dt.Tables[0].Rows[0]["term"]);
                 lblterm.Text = Convert.ToString(dst_dt.Tables[0].Rows[0]["term"]);
                 lblgrowth.Text = Convert.ToString(dst_dt.Tables[0].Rows[0]["Growth"]);
                 v_trms = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["term"]);
                 lblBirthCountry.Text = Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry"]);
                        v_sa = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["sa"]);
                 v_gender = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["gender"]);
                
                if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["gender"]) == 0)
                {
                       lblgender.Text = "Male";
                }
                else
                {
                    lblgender.Text = "Female";
                }

                try
                {
                    lblresident.Text = Convert.ToString( Session["Resident"]);
                }
                catch
                {

                }
                 tb_curr.Text = Convert.ToString(dst_dt.Tables[0].Rows[0]["V_Currency"]);
                 v_curr = Convert.ToString(dst_dt.Tables[0].Rows[0]["V_Currency"]);
                 v_smoker = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["Smoker"]);
                 V_Freq =Convert.ToInt16(dst_dt.Tables[0].Rows[0]["frequency"]);

                 if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["Smoker"]) == 0)
                 {
                     lblsmoker.Text = "Non-Smoker";
                 }
                 else
                 {
                     lblsmoker.Text = "Smoker";
                 }

                 if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["ptd"]) == 1)
                 {
                     ptd = 1;
                     ptd_amt = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["v_ptd_sa"]);
                 }
                 else
                 {
                     ptd =0;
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
                     Woc1 = 1;
                
                 }
                 else
                 {
                     Woc = 0;
                     Woc1 = 0;
                    
                                   }
                 if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["frequency"]) == 12)
                 {
                     tb_freq.Text = "Monthly";
                 }
                 else if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["frequency"]) == 2)
                 {
                     tb_freq.Text = "Half Yearly";
                 }
                 else if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["frequency"]) == 4)
                 {
                     tb_freq.Text = "Quarterly";
                 }
                 else if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["frequency"]) == 1)
                 {
                     tb_freq.Text = "Yearly";
                 }
                     plan_code=Convert.ToString(dst_dt.Tables[0].Rows[0]["plan_code"]);

            

                if (Convert.ToString(dst_dt.Tables[0].Rows[0]["plan_code"]) == "HS")
                {
                    lblplan.Text = "PLAN NAME : " + "HYAT SECURE";
                }
                else if (Convert.ToString(dst_dt.Tables[0].Rows[0]["plan_code"]) == "LLS")
                {
                    lblplan.Text = "PLAN NAME : " + "LIFELONG  SECURE";
                }

                else if (Convert.ToString(dst_dt.Tables[0].Rows[0]["plan_code"]) == "HSP")
                {
                    lblplan.Text = "PLAN NAME : " + "HYAT SECURE PLUS";
                }
                else if (Convert.ToString(dst_dt.Tables[0].Rows[0]["plan_code"]) == "LLSP")
                {
                    lblplan.Text = "PLAN NAME : " + "LIFELONG  SECURE PLUS";
                }


                try
                {
                    string str_url;
          

                    if (Session["disb_uid"].ToString().ToUpper() == "ADIB")
                    {
                           if (Convert.ToString(dst_dt.Tables[0].Rows[0]["plan_code"]) == "HSP")
                         {
                                //New 27 june 2024 
                             //str_url = "HyatSecurePlus_webillustrate_ADIB.aspx?Pid=" + Encrypt(mid_id.ToString());
                             str_url = "HyatSecurePlus_webillustrate_ADIB.aspx?Pid=" + AesCryptoService.EncryptStringToBytes_Aes(mid_id.ToString());
                                
                         }
                         else if (Convert.ToString(dst_dt.Tables[0].Rows[0]["plan_code"]) == "LLSP")
                         {
                                //New 27 june 2024 
                                str_url = "HyatSecurePlus_webillustrate_ADIB.aspx?Pid=" + AesCryptoService.EncryptStringToBytes_Aes(mid_id.ToString());
                                //str_url = "HyatSecurePlus_webillustrate_ADIB.aspx?Pid=" + Encrypt(mid_id.ToString());
                            }
                         else
                         {
                                //New 27 june 2024 
                                str_url = "HyatSecure_webillustrate_ADIB.aspx?Pid=" + AesCryptoService.EncryptStringToBytes_Aes(mid_id.ToString());
                                //str_url = "HyatSecure_webillustrate_ADIB.aspx?Pid=" + Encrypt(mid_id.ToString());
                            }
                    }
                    else
                    {
                            //New 27 june 2024 
                            str_url = "HyatSecure_webillustrate.aspx?Pid=" + AesCryptoService.EncryptStringToBytes_Aes(mid_id.ToString());
                            //str_url = "HyatSecure_webillustrate.aspx?Pid=" + Encrypt(mid_id.ToString());
                        }




                    Opennewwindow(btnIllustrate, str_url);


                }
                catch
                {

                }


                    DBfuction db_func = new DBfuction();

                //    string str;
                //    string Condition ;
                //    resident_exclu_name2 = "";
                //    resident_exclu_name = "";
                //    Resident_exclu = 0;
                //    Resident_exclu_life2 = 0;
                //    Resident_exclu2_life2 = 0;



                //str = "select Resident_Exclu from Nationality ";
                //Condition = "nationality_nm ='" + Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality"]) + "'";
                //Resident_exclu = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);

                //if (Resident_exclu == 1)
                //{
                //    resident_exclu_name = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality"]);
                //}

                //if (Resident_exclu == 0)
                //{
                //    str = "select Resident_Exclu from Nationality ";
                //    Condition = "nationality_nm ='" +  Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry"])+ "'";
                //    Resident_exclu = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);

                //    if (Resident_exclu == 1)
                //    {
                //        resident_exclu_name =  Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry"]);
                //    }

                //}
                //else
                //{
                //    int Resident_exclu2 = 0;
                //    str = "select Resident_Exclu from Nationality ";
                //    Condition = "nationality_nm ='" + Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry"]) + "'";
                //    Resident_exclu2 = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);

                //    if (Resident_exclu2 == 1)
                //    {
                       
                //        if (Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality"]) == Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry"]))
                //        {
                //            resident_exclu_name = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality"]);
                //        }
                //        else
                //        {
                //            resident_exclu_name = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality"]) + " / " + Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry"]);
                //        }

                //    }

                //}


                //if (joint_life == 1)
                //{
                //    str = "select Resident_Exclu from Nationality ";
                //    Condition = "nationality_nm ='" + Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality2"])  + "'";
                //    Resident_exclu_life2 = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);
                //    if (Resident_exclu_life2 == 1)
                //    {
                //        resident_exclu_name2 = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality2"]) ;
                //    }

                   

                //    if (Resident_exclu_life2 == 0)
                //    {
                //        str = "select Resident_Exclu from Nationality ";
                //        Condition = "nationality_nm ='" + Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry2"])  + "'";
                //        Resident_exclu_life2 = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);
                //        if (Resident_exclu_life2 == 1)
                //        {
                //            resident_exclu_name2 =  Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry2"]) ;
                //        }

                //    }

                //    else
                //    {
                //        int Resident_exclu2 = 0;
                //        str = "select Resident_Exclu from Nationality ";
                //        Condition = "nationality_nm ='" + Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry2"]) + "'";
                //        Resident_exclu2 = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);

                //        if (Resident_exclu2 == 1)
                //        {
                            

                //            if (Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality2"]) == Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry2"]) )
                //            {
                //                resident_exclu_name2 = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality2"]);
                //            }
                //            else
                //            {
                //                resident_exclu_name2 = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality2"]) + " / " + Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry2"]) ;
                //            }
                                                                

                //        }


                //    }

                //}

                //if (Resident_exclu == 1 || Resident_exclu_life2 == 1)
                //{

                //    try
                //    {
                //        TravelExc(Resident_exclu, Resident_exclu_life2,resident_exclu_name, resident_exclu_name2, joint_life);

                //    }
                //    catch
                //    {

                //    }
                   

                //    string strPathTravel = Server.MapPath("~/TermPlans/Reports/");


                //    if  (joint_life==1)
                //    {

                //        strPathTravel += @"SubRptHemayaPlusTravAndResJOINT.rdlc";
                       

                //    }
                //    else
                //    {

                //        strPathTravel += @"SubRptHemayaPlusTravAndRes.rdlc";
                       

                //    }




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



                    string str;
                    string Condition;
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
                    Condition = "nationality_nm ='" + Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality"]) + "'";
                    Resident_exclu = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);

                    Resident_Life1_NA = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);

                    if (Resident_exclu == 1)
                    {

                        resident_Life1 = 1;
                        resident_exclu_name = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality"]);


                        str = "select Resident_Exclu2 from Nationality ";
                        Condition = "nationality_nm ='" + Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality"]) + "'";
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
                        Condition = "nationality_nm ='" + Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry"]) + "'";
                        Resident_exclu = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);
                        Resident_Life1_BR = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);


                        if (Resident_exclu == 1)
                        {
                            resident_Life1 = 1;
                            resident_exclu_name = Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry"]);

                            str = "select Resident_Exclu2 from Nationality ";
                            Condition = "nationality_nm ='" + Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry"]) + "'";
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
                        Condition = "nationality_nm ='" + Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry"]) + "'";
                        Resident_exclu2 = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);
                        Resident_Life1_BR = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);
                        if (Resident_exclu2 == 1)
                        {
                            resident_Life1 = 1;
                            str = "select Resident_Exclu2 from Nationality ";
                            Condition = "nationality_nm ='" + Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry"]) + "'";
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


                            if (Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality"]) == Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry"]))
                            {
                                resident_exclu_name = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality"]);
                            }
                            else
                            {
                                resident_exclu_name = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality"]) + " / " + Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry"]);
                            }

                        }

                    }


                    if (joint_life == 1)
                    {
                        str = "select Resident_Exclu from Nationality ";
                        Condition = "nationality_nm ='" + Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality2"]) + "'";
                        Resident_exclu_life2 = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);
                        Resident_Life2_NA = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);
                        if (Resident_exclu_life2 == 1)
                        {
                            resident_Life2 = 1;
                            Resident_Life2_N = 1;
                            resident_exclu_name2 = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality2"]);


                            str = "select Resident_Exclu2 from Nationality ";
                            Condition = "nationality_nm ='" + Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality2"]) + "'";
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
                            Condition = "nationality_nm ='" + Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry2"]) + "'";
                            Resident_exclu_life2 = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);
                            Resident_Life2_BR = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);

                            if (Resident_exclu_life2 == 1)
                            {
                                resident_Life2 = 1;
                                Resident_Life2_N = 0;
                                Resident_Life2_Br = 1;
                                resident_exclu_name2 = Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry2"]);


                                str = "select Resident_Exclu2 from Nationality ";
                                Condition = "nationality_nm ='" + Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry2"]) + "'";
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
                            Condition = "nationality_nm ='" + Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry2"]) + "'";
                            Resident_exclu2 = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);

                            Resident_Life2_BR = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);


                            if (Resident_exclu2 == 1)
                            {
                                resident_Life2 = 1;
                                str = "select Resident_Exclu2 from Nationality ";
                                Condition = "nationality_nm ='" + Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry2"]) + "'";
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


                                if (Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality2"]) == Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry2"]))
                                {
                                    resident_exclu_name2 = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality2"]);
                                }
                                else
                                {
                                    resident_exclu_name2 = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality2"]) + " / " + Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry2"]);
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

                        if (joint_life == 0)
                        {




                            if ((Resident_exclu_new == 0) && (Resident_exclu2_new == 0))
                            {
                                try
                                {
                                    TravelExc(Resident_exclu, Resident_exclu_life2, resident_exclu_name, resident_exclu_name2, joint_life);

                                }
                                catch
                                {

                                }
                            }

                            else if ((Resident_exclu_new == 1) && (Resident_exclu2_new == 1))
                            {
                                try
                                {
                                    TravelExc(Resident_exclu, Resident_exclu_life2, resident_exclu_name, resident_exclu_name2, joint_life);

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
                                            TravelExc(Resident_exclu, Resident_exclu_life2, resident_exclu_name, resident_exclu_name2, joint_life);

                                        }
                                        catch
                                        {

                                        }
                                    }

                                    else if (Resident_exclu2 == 0)
                                    {
                                        try
                                        {
                                            TravelExc(Resident_exclu, Resident_exclu_life2, resident_exclu_name, resident_exclu_name2, joint_life);

                                        }
                                        catch
                                        {

                                        }
                                    }

                                    else
                                    {
                                        resident_exclu_name = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality"]);
                                        resident_exclu_name2 = Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry"]);
                                        TravelExcNew(Resident_exclu, Resident_exclu_life2, resident_exclu_name, resident_exclu_name2, joint_life, Resident_exclu_new, Resident_exclu2_new);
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
                                        TravelExc(Resident_exclu, Resident_exclu_life2, resident_exclu_name, resident_exclu_name2, joint_life);

                                    }
                                    catch
                                    {

                                    }
                                }

                                else if ((Resident_exclu_new == 1) && (Resident_exclu2_new == 1))
                                {
                                    try
                                    {
                                        TravelExc(Resident_exclu, Resident_exclu_life2, resident_exclu_name, resident_exclu_name2, joint_life);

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
                                                TravelExc(Resident_exclu, Resident_exclu_life2, resident_exclu_name, resident_exclu_name2, joint_life);

                                            }
                                            catch
                                            {

                                            }
                                        }

                                        else if (Resident_exclu2 == 0)
                                        {
                                            try
                                            {
                                                TravelExc(Resident_exclu, Resident_exclu_life2, resident_exclu_name, resident_exclu_name2, joint_life);

                                            }
                                            catch
                                            {

                                            }
                                        }

                                        else
                                        {
                                            resident_exclu_name = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality"]);
                                            resident_exclu_name2 = Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry"]);





                                            TravelExcNew(Resident_exclu, Resident_exclu_life2, resident_exclu_name, resident_exclu_name2, joint_life, Resident_exclu_new, Resident_exclu2_new);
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
                                        TravelExc(Resident_exclu, Resident_exclu_life2, resident_exclu_name, resident_exclu_name2, joint_life);

                                    }
                                    catch
                                    {

                                    }
                                }

                                else if ((Resident_exclu_new2 == 1) && (Resident_exclu2_new2 == 1))
                                {
                                    try
                                    {
                                        TravelExc(Resident_exclu, Resident_exclu_life2, resident_exclu_name, resident_exclu_name2, joint_life);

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
                                                TravelExc(Resident_exclu, Resident_exclu_life2, resident_exclu_name, resident_exclu_name2, joint_life);

                                            }
                                            catch
                                            {

                                            }
                                        }

                                        else if (Resident_Life2_Br == 0)
                                        {
                                            try
                                            {
                                                TravelExc(Resident_exclu, Resident_exclu_life2, resident_exclu_name, resident_exclu_name2, joint_life);

                                            }
                                            catch
                                            {

                                            }
                                        }

                                        else
                                        {

                                            if (Resident_Life2_NA == 1)
                                            {
                                                resident_exclu_name2 = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality2"]);
                                            }
                                            if (Resident_Life2_BR == 1)
                                            {
                                                if (Resident_Life2_NA == 1)
                                                {


                                                    if (Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality2"]) == Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry2"]))
                                                    {
                                                        resident_exclu_name2 = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality2"]);
                                                    }
                                                    else
                                                    {
                                                        resident_exclu_name2 = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality2"]) + " / " + Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry2"]);
                                                    }

                                                }

                                                else
                                                {
                                                    resident_exclu_name2 = Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry2"]);
                                                }

                                            }


                                            if (Travel_Life2_NA == 1)
                                            {
                                                Resident_exclu2_new2 = 1;
                                                travel41_Life2_Country = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality2"]);
                                            }
                                            if (Travel_Life2_BR == 1)
                                            {

                                                Resident_exclu2_new2 = 1;
                                                if (Travel_Life2_NA == 1)
                                                {


                                                    if (Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality2"]) == Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry2"]))
                                                    {
                                                        travel41_Life2_Country = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality2"]);
                                                    }
                                                    else
                                                    {
                                                        travel41_Life2_Country = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality2"]) + " / " + Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry2"]);
                                                    }

                                                }

                                                else
                                                {
                                                    travel41_Life2_Country = Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry2"]);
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
                                        resident_exclu_name = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality"]);
                                    }
                                    if (Resident_Life1_BR == 1)
                                    {
                                        if (Resident_Life1_NA == 1)
                                        {


                                            if (Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality"]) == Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry"]))
                                            {
                                                resident_exclu_name = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality"]);
                                            }
                                            else
                                            {
                                                resident_exclu_name = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality"]) + " / " + Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry"]);
                                            }

                                        }

                                        else
                                        {
                                            resident_exclu_name = Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry"]);
                                        }

                                    }

                                    else
                                    {
                                        if (Resident_Life1_NA == 1)
                                        {
                                            resident_exclu_name = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality"]);


                                        }

                                    }





                                    if (Travel_Life1_NA == 1)
                                    {
                                        Resident_exclu_new2 = 1;
                                        travel41_Life1_Country = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality"]);
                                    }
                                    if (Travel_Life1_BR == 1)
                                    {

                                        Resident_exclu_new2 = 1;
                                        if (Travel_Life1_NA == 1)
                                        {
                                            Resident_exclu = 0;

                                            if (Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality"]) == Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry"]))
                                            {
                                                travel41_Life1_Country = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality"]);
                                            }
                                            else
                                            {
                                                travel41_Life1_Country = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality"]) + " / " + Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry"]);
                                            }

                                        }

                                        else
                                        {
                                            travel41_Life1_Country = Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry"]);
                                        }

                                    }





                                    if (Resident_Life2_NA == 1)
                                    {
                                        resident_exclu_name2 = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality2"]);
                                    }
                                    if (Resident_Life2_BR == 1)
                                    {
                                        if (Resident_Life2_NA == 1)
                                        {


                                            if (Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality2"]) == Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry2"]))
                                            {
                                                resident_exclu_name2 = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality2"]);
                                            }
                                            else
                                            {
                                                resident_exclu_name2 = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality2"]) + " / " + Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry2"]);
                                            }

                                        }

                                        else
                                        {
                                            resident_exclu_name2 = Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry2"]);
                                        }

                                    }


                                    if (Travel_Life2_NA == 1)
                                    {
                                        Resident_exclu2_new2 = 1;
                                        travel41_Life2_Country = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality2"]);
                                    }
                                    if (Travel_Life2_BR == 1)
                                    {

                                        Resident_exclu2_new2 = 1;
                                        if (Travel_Life2_NA == 1)
                                        {
                                            Resident_exclu_life2 = 0;

                                            if (Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality2"]) == Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry2"]))
                                            {
                                                travel41_Life2_Country = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality2"]);
                                            }
                                            else
                                            {
                                                travel41_Life2_Country = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality2"]) + " / " + Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry2"]);
                                            }

                                        }

                                        else
                                        {
                                            travel41_Life2_Country = Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry2"]);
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
                        string sDirectory = Server.MapPath("~/hyatSecure/doc/");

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

                    rpt_path = Server.MapPath("~/hyatSecure/doc/" + "RESExclusion" + Exc_id.ToString() + ".pdf"); //@"C:\Salama\Temp2\" + "Exclusion" + Exc_id.ToString() + ".pdf";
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
                
            txtRegWYear.SelectedIndex = -1;

            try
            {
                txtRegwStartdate.Text = DateTime.Today.AddYears(Convert.ToInt16(txtRegWYear.Text) - 1).ToString();
            
            }
            catch
            {

            }


            try
            {


                OleDbConnection myconnection = new OleDbConnection(cconn);
                string prod_query = "";

                OleDbCommand prod_mCmmd;
                OleDbDataReader prod_dr;
                myconnection.Open();
                prod_query = "select rate_disc from Nationality where nationality_nm ='" + Convert.ToString(lblnationality.Text) + "' ";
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
            try
            {
                txtRegWYear.Items.Clear();

                for (int i = 4; i <= (99 - (Convert.ToInt16(lblage.Text))); i++)
                {
                    txtRegWYear.Items.Add(new ListItem(i.ToString(), i.ToString(), true));
                }
            }

            catch
            {

            }

            try
            {
                txtregWNo.Items.Clear();

                for (int i = 1; i <= (99 - (Convert.ToInt16(lblage.Text) + Convert.ToInt16(txtRegWYear.Text))) * Convert.ToInt16(l_frequency2.SelectedValue); i++)
                {
                    txtregWNo.Items.Add(new ListItem(i.ToString(), i.ToString(), true));
                }
            }

            catch
            {

            }

            if  (( Woc2 == 1) && ( Woc ==1))
            {
                Woc_type = 2;
            }
            else if ((Woc2 == 1) )
            {
                Woc = 1;
                Woc_type = 1;
            }
            else if ((Woc == 1))
            {
                Woc_type = 0;
            }
            else
            {
                Woc = 0;
            }

         
            DBfuction db_function = new DBfuction();
            Hyatcalc Hyat_cal = new Hyatcalc();
            double prem = 0;
            double prem2 = 0;
            double prem3 = 0;
            Boolean non_resident = false;
            double p_load=0;
            double pptd_load=0;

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
              


            if (Session["bln_Non_Resident"] == "1")
            {
                non_resident = true;
                Nation_discount = 0;
            }
            else
            {
                non_resident = false;
            }

       try
       {
           if (plan_code == "HS" || plan_code == "LLS")
           {

               prem = Math.Round(Hyat_cal.get_Min_PremiumSecure(plan_code, v_sa, joint_life, v_age, v_gender, v_smoker, v_trms, v_curr, V_Freq, Nation_discount, growthRate, Woc, ci, ptd, hcb, adb, atpd, fib, Woc_type, ci_amt, ptd_amt, hcb_amt, adb_amt, atpd_amt, fib_amt, fib_term, v_sa2, v_age2, v_gender2, v_smoker2, Nation_discount2, ci_amt2, ptd_amt2, hcb_amt2, adb_amt2, atpd_amt2, fib_amt2, fib_term2, p_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, pptd_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, non_resident));
               prem2 = Math.Round(Hyat_cal.get_Min_PremiumSecure(plan_code, v_sa, joint_life, v_age, v_gender, v_smoker, v_trms, v_curr, V_Freq, Nation_discount, growthRate, Woc, ci, ptd, hcb, adb, atpd, fib, Woc_type, ci_amt, ptd_amt, hcb_amt, adb_amt, atpd_amt, fib_amt, fib_term, v_sa2, v_age2, v_gender2, v_smoker2, Nation_discount2, ci_amt2, ptd_amt2, hcb_amt2, adb_amt2, atpd_amt2, fib_amt2, fib_term2, p_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, pptd_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, prem, non_resident));
               tb_min.Text = prem2.ToString();
               prem3 = Math.Round(Hyat_cal.get_Max_PremiumSecure(plan_code, v_sa, joint_life, v_age, v_gender, v_smoker, v_trms, v_curr, V_Freq, Nation_discount, growthRate, Woc, ci, ptd, hcb, adb, atpd, fib, Woc_type, ci_amt, ptd_amt, hcb_amt, adb_amt, atpd_amt, fib_amt, fib_term, v_sa2, v_age2, v_gender2, v_smoker2, Nation_discount2, ci_amt2, ptd_amt2, hcb_amt2, adb_amt2, atpd_amt2, fib_amt2, fib_term2, p_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, pptd_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, prem2, 0, prem2, non_resident));
               prem = Math.Round(Hyat_cal.get_Max_PremiumSecure(plan_code, v_sa, joint_life, v_age, v_gender, v_smoker, v_trms, v_curr, V_Freq, Nation_discount, growthRate, Woc, ci, ptd, hcb, adb, atpd, fib, Woc_type, ci_amt, ptd_amt, hcb_amt, adb_amt, atpd_amt, fib_amt, fib_term, v_sa2, v_age2, v_gender2, v_smoker2, Nation_discount2, ci_amt2, ptd_amt2, hcb_amt2, adb_amt2, atpd_amt2, fib_amt2, fib_term2, p_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, pptd_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, prem3, 1, prem2, non_resident));
        
           

           }

           else if (plan_code == "HSP" || plan_code == "LLSP")
           {

               prem = Math.Round(Hyat_cal.get_Min_PremiumSecurePlus(plan_code, v_sa, joint_life, v_age, v_gender, v_smoker, v_trms, v_curr, V_Freq, Nation_discount, growthRate, Woc, ci, ptd, hcb, adb, atpd, fib, Woc_type, ci_amt, ptd_amt, hcb_amt, adb_amt, atpd_amt, fib_amt, fib_term, v_sa2, v_age2, v_gender2, v_smoker2, Nation_discount2, ci_amt2, ptd_amt2, hcb_amt2, adb_amt2, atpd_amt2, fib_amt2, fib_term2, p_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, pptd_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, non_resident));
               prem2 = Math.Round(Hyat_cal.get_Min_PremiumSecurePlus(plan_code, v_sa, joint_life, v_age, v_gender, v_smoker, v_trms, v_curr, V_Freq, Nation_discount, growthRate, Woc, ci, ptd, hcb, adb, atpd, fib, Woc_type, ci_amt, ptd_amt, hcb_amt, adb_amt, atpd_amt, fib_amt, fib_term, v_sa2, v_age2, v_gender2, v_smoker2, Nation_discount2, ci_amt2, ptd_amt2, hcb_amt2, adb_amt2, atpd_amt2, fib_amt2, fib_term2, p_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, pptd_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, prem, non_resident));
               tb_min.Text = prem2.ToString();
               prem3 = Math.Round(Hyat_cal.get_Max_PremiumSecurePlus(plan_code, v_sa, joint_life, v_age, v_gender, v_smoker, v_trms, v_curr, V_Freq, Nation_discount, growthRate, Woc, ci, ptd, hcb, adb, atpd, fib, Woc_type, ci_amt, ptd_amt, hcb_amt, adb_amt, atpd_amt, fib_amt, fib_term, v_sa2, v_age2, v_gender2, v_smoker2, Nation_discount2, ci_amt2, ptd_amt2, hcb_amt2, adb_amt2, atpd_amt2, fib_amt2, fib_term2, p_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, pptd_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, prem2, 0, prem2, non_resident));
               prem = Math.Round(Hyat_cal.get_Max_PremiumSecurePlus(plan_code, v_sa, joint_life, v_age, v_gender, v_smoker, v_trms, v_curr, V_Freq, Nation_discount, growthRate, Woc, ci, ptd, hcb, adb, atpd, fib, Woc_type, ci_amt, ptd_amt, hcb_amt, adb_amt, atpd_amt, fib_amt, fib_term, v_sa2, v_age2, v_gender2, v_smoker2, Nation_discount2, ci_amt2, ptd_amt2, hcb_amt2, adb_amt2, atpd_amt2, fib_amt2, fib_term2, p_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, pptd_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, prem3, 1, prem2, non_resident));
        
           

           }

       


           
           tb_max.Text = prem.ToString();
           my_contr.Text = prem.ToString();
           tb_min.Text = Convert.ToDouble(Convert.ToDouble(tb_min.Text.Replace(",", string.Empty))).ToString("#,##0");
           tb_max.Text = Convert.ToDouble(Convert.ToDouble(tb_max.Text.Replace(",", string.Empty))).ToString("#,##0");
           my_contr.Text = Convert.ToDouble(Convert.ToDouble(my_contr.Text.Replace(",", string.Empty))).ToString("#,##0");
          

       }

       catch
       {

       }


       string Illust_Id = "";
       try
       {



           string ID = Convert.ToString(DateTime.Now.Year + "" + DateTime.Now.Month + DateTime.Now.Day + "" + DateTime.Now.Hour + "" + DateTime.Now.Minute + "" + DateTime.Now.Second);

           Illust_Id = Session["disb_uid"].ToString().ToLower() + "- " + "Web " + "- " + db_func.Illust_Version + "." + ID.ToString();

           OleDbConnection myconnection_4 = new OleDbConnection(sqlconn);
           OleDbCommand prod_mCmmd_4;
           string prod_sqry_4;
           if (myconnection_4.State == ConnectionState.Open)
           {
               myconnection_4.Close();
           }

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
           OleDbConnection myconnection_4 = new OleDbConnection(sqlconn);
           OleDbCommand prod_mCmmd_4;
           string prod_sqry_4;
           if (myconnection_4.State == ConnectionState.Open)
           {
               myconnection_4.Close();
           }

           myconnection_4.Open();
           prod_sqry_4 = "";
           prod_sqry_4 = "update hyat set myMinPrem=" + Convert.ToDouble(tb_min.Text.Replace(",", string.Empty)) + " ,myMaxPrem=" + Convert.ToDouble(tb_max.Text.Replace(",", string.Empty)) + ",    contri=" + Convert.ToDouble(my_contr.Text.Replace(",", string.Empty)) + ", IdNo='" + Illust_Id + "',  lockdata=0 where ill_id=" + Convert.ToDouble(lblplanid.Text) + "";
           prod_mCmmd_4 = new OleDbCommand(prod_sqry_4, myconnection_4);
           prod_mCmmd_4.ExecuteNonQuery();
           myconnection_4.Close();
           prod_mCmmd_4.Cancel();
        
       }
       catch
       {

       }

       try
       {


            DataTable DtBenLife1 =new DataTable ();
            DataRow DrBenLife1;
            DtBenLife1.Columns.Add(new DataColumn("Benefits", Type.GetType("System.String")));
            DtBenLife1.Columns.Add(new DataColumn("Sum Cover", Type.GetType("System.String")));
            DataTable DtBenLife2 = new DataTable();
            DataRow DrBenLife2;
            DtBenLife2.Columns.Add(new DataColumn("Benefits", Type.GetType("System.String")));
            DtBenLife2.Columns.Add(new DataColumn("Sum Cover", Type.GetType("System.String")));
   
           
           
              DrBenLife1 = DtBenLife1.NewRow();
              DrBenLife1[0] = "Family Takaful Benefit incl. Terminal Illness";
              DrBenLife1[1] = Convert.ToDouble(Convert.ToDouble(v_sa)).ToString("#,##0");
              DtBenLife1.Rows.Add(DrBenLife1);

           if (joint_life==1)
           {
               DrBenLife2 = DtBenLife2.NewRow();
               DrBenLife2[0] = "Family Takaful Benefit incl. Terminal Illness";
               DrBenLife2[1] = Convert.ToDouble(Convert.ToDouble(v_sa2)).ToString("#,##0");
               DtBenLife2.Rows.Add(DrBenLife2);

           

           if (Woc2 ==1)
           {
               
                DrBenLife2 = DtBenLife2.NewRow();
              DrBenLife2[0] = "Waiver Of Contribution";
              DrBenLife2[1] = "Applicable";
              DtBenLife2.Rows.Add(DrBenLife2);
           }
            if (ci2 ==1)
           {
               
                DrBenLife2= DtBenLife2.NewRow();
              DrBenLife2[0] = "Critical Illness";
              DrBenLife2[1] = Convert.ToDouble(Convert.ToDouble(ci_amt2)).ToString("#,##0");
              DtBenLife2.Rows.Add(DrBenLife2);
            }

              if (ptd2 == 1)
              {

                  DrBenLife2 = DtBenLife2.NewRow();
                  DrBenLife2[0] = "Permanent Total Disability";
                  DrBenLife2[1] = Convert.ToDouble(Convert.ToDouble(ptd_amt2)).ToString("#,##0");
                  DtBenLife2.Rows.Add(DrBenLife2);
              }


              if (fib2 == 1)
              {

                  DrBenLife2 = DtBenLife2.NewRow();
                  DrBenLife2[0] = "Family Income Benefit(Monthly)";
                  DrBenLife2[1] = Convert.ToDouble(Convert.ToDouble(fib_amt2)).ToString("#,##0");
                  DtBenLife2.Rows.Add(DrBenLife2);
              }


              if (hcb2 == 1)
              {

                  DrBenLife2 = DtBenLife2.NewRow();
                  DrBenLife2[0] = "Hospital Cash Benefit(Daily)";
                  DrBenLife2[1] = Convert.ToDouble(Convert.ToDouble(hcb_amt2)).ToString("#,##0");
                  DtBenLife2.Rows.Add(DrBenLife2);
              }


              if (adb2 == 1)
              {

                  DrBenLife2 = DtBenLife2.NewRow();
                  DrBenLife2[0] = "Accidental Death Benefit";
                  DrBenLife2[1] = Convert.ToDouble(Convert.ToDouble(adb_amt2)).ToString("#,##0");
                  DtBenLife2.Rows.Add(DrBenLife2);
              }


              if (atpd2 == 1)
              {

                  DrBenLife2 = DtBenLife2.NewRow();
                  DrBenLife2[0] = "Accidental Total or Partial Permanent Disability";
                  DrBenLife2[1] = Convert.ToDouble(Convert.ToDouble(atpd_amt2)).ToString("#,##0");
                  DtBenLife2.Rows.Add(DrBenLife2);
              }

              dg_fund2.DataSource = DtBenLife2;
              dg_fund2.DataBind();

           }

           if (Woc1 == 1)
           {

               DrBenLife1 = DtBenLife1.NewRow();
               DrBenLife1[0] = "Waiver Of Contribution";
               DrBenLife1[1] = "Applicable";
               DtBenLife1.Rows.Add(DrBenLife1);
           }
           if (ci == 1)
           {

               DrBenLife1 = DtBenLife1.NewRow();
               DrBenLife1[0] = "Critical Illness";
               DrBenLife1[1] = Convert.ToDouble(Convert.ToDouble(ci_amt)).ToString("#,##0");
               DtBenLife1.Rows.Add(DrBenLife1);
           }

       if (ptd ==1)
           {
               
                DrBenLife1 = DtBenLife1.NewRow();
              DrBenLife1[0] = "Permanent Total Disability";
              DrBenLife1[1] = Convert.ToDouble(Convert.ToDouble(ptd_amt)).ToString("#,##0");
              DtBenLife1.Rows.Add(DrBenLife1);
           }


                  if (fib==1)
           {
               
                DrBenLife1 = DtBenLife1.NewRow();
              DrBenLife1[0] = "Family Income Benefit(Monthly)";
              DrBenLife1[1] = Convert.ToDouble(Convert.ToDouble(fib_amt)).ToString("#,##0");
              DtBenLife1.Rows.Add(DrBenLife1);
           }


                  if (hcb==1)
           {
               
                DrBenLife1 = DtBenLife1.NewRow();
              DrBenLife1[0] = "Hospital Cash Benefit(Daily)";
              DrBenLife1[1] = Convert.ToDouble(Convert.ToDouble(hcb_amt)).ToString("#,##0");
              DtBenLife1.Rows.Add(DrBenLife1);
           }

                
                  if (adb==1)
           {
               
                DrBenLife1 = DtBenLife1.NewRow();
              DrBenLife1[0] = "Accidental Death Benefit";
              DrBenLife1[1] = Convert.ToDouble(Convert.ToDouble(adb_amt)).ToString("#,##0");
              DtBenLife1.Rows.Add(DrBenLife1);
           }

                    
                  if (atpd==1)
           {
               
                DrBenLife1 = DtBenLife1.NewRow();
              DrBenLife1[0] = "Accidental Total or Partial Permanent Disability";
              DrBenLife1[1] = Convert.ToDouble(Convert.ToDouble(atpd_amt)).ToString("#,##0");
              DtBenLife1.Rows.Add(DrBenLife1);
           }

             
            dg_fund.DataSource = DtBenLife1;
            dg_fund.DataBind();


            DataSet dst_fund20 = new DataSet();
            dg_fund20.DataSource = null;
            dg_fund20.DataBind();
           dg_age.DataSource = null;
          dg_age.DataBind();

           double withdrawal1=0;
        double withdrawal2=0;
                double withdrawal3=0;
          int regwNo=0;
           int regwAmt0;
           int regw_cnt=0;
        int reg_Sar_cnt=0;
        double Rwithdrwal=0;
        double Rwithdrwal_Sar=0;
        int rw = 0;
        int pw = 0;
        int pw1 = 0;
        int pw2 = 0;
        int pw3 = 0;
        int regYear = 0;
        int regwAmt = 0;
        int freq = 0;


    
        if (Session["bln_Non_Resident"] == "1")
        {
            non_resident = true;
            Nation_discount = 0;
        }
        else
        {
            non_resident = false;
        }

       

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
              if (plan_code == "HS" || plan_code == "LLS")
              {

                  dst_fund20 = Hyat_cal.cal_contributionSecure(plan_code, joint_life, Convert.ToDouble(my_contr.Text.Replace(",", string.Empty)), v_curr, V_Freq, v_trms, v_age, v_age2, v_gender, v_gender2, v_smoker, v_smoker2, growthRate, v_sa, v_sa2, Nation_discount, Nation_discount2, pw, pw1, pw2, pw3, withdrawal1, withdrawal2, withdrawal3, rw, regYear, regwNo, regwAmt, freq, Woc, ci, ptd, hcb, adb, atpd, fib, Woc_type, ci_amt, ptd_amt, hcb_amt, adb_amt, atpd_amt, fib_amt, fib_term, ci_amt2, ptd_amt2, hcb_amt2, adb_amt2, atpd_amt2, fib_amt2, fib_term2, p_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, pptd_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, non_resident);
   
              }
              else if (plan_code == "HSP" || plan_code == "LLSP")
              {


                  dst_fund20 = Hyat_cal.cal_contributionSecurePlus(plan_code, joint_life, Convert.ToDouble(my_contr.Text.Replace(",", string.Empty)), v_curr, V_Freq, v_trms, v_age, v_age2, v_gender, v_gender2, v_smoker, v_smoker2, growthRate, v_sa, v_sa2, Nation_discount, Nation_discount2, pw, pw1, pw2, pw3, withdrawal1, withdrawal2, withdrawal3, rw, regYear, regwNo, regwAmt, freq, Woc, ci, ptd, hcb, adb, atpd, fib, Woc_type, ci_amt, ptd_amt, hcb_amt, adb_amt, atpd_amt, fib_amt, fib_term, ci_amt2, ptd_amt2, hcb_amt2, adb_amt2, atpd_amt2, fib_amt2, fib_term2, p_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, pptd_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, non_resident);
   
              }

       }
          catch
          {
          }
                int i = 0;

            DataTable dtFund20 =new DataTable();
            DataRow drFund20;
            DataTable dtFund100 = new DataTable();
            DataRow drFund100;
     
            dtFund20.Columns.Add(new DataColumn("PolicyYear", Type.GetType("System.String")));
            dtFund20.Columns.Add(new DataColumn("ContributionPaid", Type.GetType("System.String")));
            dtFund20.Columns.Add(new DataColumn("FundValue", Type.GetType("System.String")));
            dtFund20.Columns.Add(new DataColumn("CashValue", Type.GetType("System.String")));


            dtFund100.Columns.Add(new DataColumn("PolicyYear", Type.GetType("System.String")));
            dtFund100.Columns.Add(new DataColumn("ContributionPaid", Type.GetType("System.String")));
            dtFund100.Columns.Add(new DataColumn("FundValue", Type.GetType("System.String")));
            dtFund100.Columns.Add(new DataColumn("CashValue", Type.GetType("System.String")));
        try
        {

            if (dst_fund20.Tables[0].Rows.Count > 0)
            {
                for (i = 0; i <= dst_fund20.Tables[0].Rows.Count - 1; i++)
                {
                    drFund20 = dtFund20.NewRow();

                       drFund20["PolicyYear"]= Convert.ToInt32(dst_fund20.Tables[0].Rows[i][0]);
                       drFund20["ContributionPaid"] = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][1]).ToString("#,##0");
                       drFund20["FundValue"] = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][2]).ToString("#,##0");
                       drFund20["CashValue"] = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][3]).ToString("#,##0");

                       dtFund20.Rows.Add(drFund20);


                }
                dg_fund20.DataSource = dtFund20;
                dg_fund20.DataBind();     
            }


        }

        catch
        {
        }



        try
        {

            if (dst_fund20.Tables[1].Rows.Count > 0)
            {
                for (i = 0; i <= dst_fund20.Tables[1].Rows.Count - 1; i++)
                {
                    drFund100 = dtFund100.NewRow();

                    drFund100["PolicyYear"] = Convert.ToInt32(dst_fund20.Tables[1].Rows[i][0]);
                    drFund100["ContributionPaid"] = Convert.ToDouble((double)dst_fund20.Tables[1].Rows[i][1]).ToString("#,##0");
                    drFund100["FundValue"] = Convert.ToDouble((double)dst_fund20.Tables[1].Rows[i][2]).ToString("#,##0");
                    drFund100["CashValue"] = Convert.ToDouble((double)dst_fund20.Tables[1].Rows[i][3]).ToString("#,##0");

                    dtFund100.Rows.Add(drFund100);


                }
                dg_age.DataSource = dtFund100;
                dg_age.DataBind();
            }


        }

        catch
        {
        }



       }
            catch
            {

            }


     }

      
            }
        catch
        {

        }
  


            }



    }




    private void TravelExc(int Resident_exclu, int Resident_exclu_life2, string resident_exclu_name, string resident_exclu_name2, int joint_life)
    {

        try
        {
            DataTable dt6 = new DataTable();
            dt6.Clear();
            dt6.Columns.Add("Name");
            dt6.Columns.Add("Nationality");


            DataRow dr6 = dt6.NewRow();
            dr6["Name"] = lblname.Text;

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

                if (!string.IsNullOrWhiteSpace(lblname2.Text))
                {
                    DataRow dr8 = dt7.NewRow();
                    dr8["Name"] = lblname2.Text;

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
                dr6["Name"] = lblname.Text;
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
                dr18["Name"] = lblname.Text;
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
                dr6["Name"] = lblname.Text;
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
                dr18["Name"] = lblname.Text;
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

                if (!string.IsNullOrWhiteSpace(lblname2.Text))
                {
                    DataRow dr8 = dt7.NewRow();
                    dr8["Name"] = lblname2.Text;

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
                dr6["Name"] = lblname.Text;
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
                dr7["Name"] = lblname2.Text;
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
                dr8["Name"] = lblname.Text;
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
                dr9["Name"] = lblname2.Text;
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


    public void calc()

    {
        
        int Nation_discount=0, Nation_discount2=0;
        int joint_life=0;
        string plan_code="" ;
            double v_sa=0;
        int v_age=0;
            int v_gender=0;
                int v_smoker=0;
                    int v_trms=0;
                         string v_curr="";
                             int V_Freq=0;
                                 double   growthRate=0;
                                     int Woc=0;
                                         int ci=0;
                                             int ptd=0;
                                                 int hcb=0;
                                                     int adb=0;
        
        int atpd=0;
            int fib=0;
            int Woc2 = 0;
            int ci2 = 0;
            int ptd2 = 0;
            int hcb2 = 0;
            int adb2 = 0;

            int atpd2 = 0;
            int fib2 = 0;
                int Woc_type=0;
                    double ci_amt=0;
                        double ptd_amt=0;
                            double hcb_amt=0;
        double adb_amt=0;
            double atpd_amt=0;
                double fib_amt=0;
                    int fib_term=0;
                        double v_sa2=0;
                            int v_age2=0;
                                int v_gender2=0;
                                    int v_smoker2=0;
                                       double ci_amt2=0;
                                           double ptd_amt2=0;
                                               double hcb_amt2=0;
                                              double adb_amt2=0;
                                                  double atpd_amt2=0;
                                                      double fib_amt2=0;
                                                          int fib_term2=0;


        //salman 3 feb 2023
        //new 
        //string cconn1 = ConfigurationManager.ConnectionStrings["Microsoft_Jet_OLEDB"].ConnectionString;
        //string cconn = cconn1 + physicalPath3 + " ";
        // old
        string cconn = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + physicalPath3 + " ";



        DataSet dst_dt = new DataSet();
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
            prod_sqry_4 = "update hyat set  lockdata=0 where ill_id=" + Convert.ToDouble(lblplanid.Text) + "";
            prod_mCmmd_4 = new OleDbCommand(prod_sqry_4, myconnection_4);
            prod_mCmmd_4.ExecuteNonQuery();
            myconnection_4.Close();
            prod_mCmmd_4.Cancel();

       
            
            if (myconnection_4.State == ConnectionState.Open)
            {
                myconnection_4.Close();
            }

            myconnection_4.Open();
            prod_sqry_4 = "";
            prod_sqry_4 = "Select * from  hyat where ill_id=" +Convert.ToDouble(lblplanid.Text) + " and lockdata=0 ";
            OleDbDataAdapter oledbAdapter = new OleDbDataAdapter(prod_sqry_4, myconnection_4);
                    oledbAdapter.Fill(dst_dt);
                    oledbAdapter.Dispose();
                    //myconnection_4.Dispose();
                    myconnection_4.Close();

        }
        catch
        {

        }


     

        try
        {
            if (dst_dt.Tables[0].Rows.Count > 0)
            {
                joint_life = Convert.ToInt32( dst_dt.Tables[0].Rows[0]["joint_life"]);


                if (joint_life ==1)
                {

                    v_age2 = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["age2"]);
           v_gender2=Convert.ToInt16(dst_dt.Tables[0].Rows[0]["gender2"]);
                    
                    
                
                    v_smoker2 = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["Smoker2"]);

                      v_sa2 = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["sa2"]);

               


                if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["ptd2"]) == 1)
                {
                    ptd2 = 1;
                    ptd_amt2 = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["v_ptd_sa2"]);
                }
                else
                {
                    ptd2 = 0;
                    ptd_amt = 0;
                }

                if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["ci2"]) == 1)
                {
                    ci2 = 1;
                    ci_amt2 = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["v_ci_sa2"]);
                }
                else
                {
                    ci2 = 0;
                    ci_amt2 = 0;
                }

                if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["hcb2"]) == 1)
                {
                    hcb2 = 1;
                    hcb_amt2 = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["v_hcb_sa2"]);
                }
                else
                {
                    hcb2 = 0;
                    hcb_amt2 = 0;
                }

                if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["fib2"]) == 1)
                {
                    fib2 = 1;
                    fib_amt2 = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["v_fib_cont2"]);
                    fib_term2 = Convert.ToInt32(dst_dt.Tables[0].Rows[0]["v_fib_trm2"]);
                }
                else
                {
                    fib2 = 0;
                    fib_amt2 = 0;
                    fib_term2 = 0;
                }
                if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["adb2"]) == 1)
                {
                    adb2 = 1;
                    adb_amt2 = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["v_adb_sa2"]);

                }
                else
                {
                    adb2 = 0;
                    adb_amt2 = 0;
                }

                if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["ad2"]) == 1)
                {
                    atpd2 = 1;
                    atpd_amt2 = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["v_ad_sa2"]);

                }
                else
                {
                    atpd2 = 0;
                    atpd_amt2 = 0;
                }


                if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["woc_e2"]) == 1)
                {
                    Woc2 = 1;


                }
                else
                {
                    Woc2 = 0;

                }

             
                    try
                    {


                        OleDbConnection myconnection = new OleDbConnection(cconn);
                        string prod_query = "";

                        OleDbCommand prod_mCmmd;
                        OleDbDataReader prod_dr;
                        myconnection.Open();
                        prod_query = "select rate_disc from Nationality where nationality_nm ='" + Convert.ToString(lblnationality2.Text) + "' ";
                        prod_mCmmd = new System.Data.OleDb.OleDbCommand(prod_query, myconnection);

                        prod_dr = prod_mCmmd.ExecuteReader();
                        prod_dr.Read();
                        Nation_discount2 = 0;
                        Nation_discount2 = Convert.ToInt16(prod_dr[0]);
                        myconnection.Close();
                        prod_mCmmd.Cancel();
                    }
                    catch
                    {

                    }


                }

                

     
              
                v_age = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["age"]);
         
                 growthRate = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["Growth"]);
               
                 v_trms = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["term"]);
               
                        v_sa = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["sa"]);
                 v_gender = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["gender"]);
                
              
            
                 v_curr = Convert.ToString(dst_dt.Tables[0].Rows[0]["V_Currency"]);
                 v_smoker = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["Smoker"]);
                V_Freq =Convert.ToInt16(dst_dt.Tables[0].Rows[0]["frequency"]);

                 if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["ptd"]) == 1)
                 {
                     ptd = 1;
                     ptd_amt = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["v_ptd_sa"]);
                 }
                 else
                 {
                     ptd =0;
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
       
                plan_code=Convert.ToString(dst_dt.Tables[0].Rows[0]["plan_code"]);

          


            try
            {


                OleDbConnection myconnection = new OleDbConnection(cconn);
                string prod_query = "";

                OleDbCommand prod_mCmmd;
                OleDbDataReader prod_dr;
                myconnection.Open();
                prod_query = "select rate_disc from Nationality where nationality_nm ='" + Convert.ToString(lblnationality.Text) + "' ";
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
           
         
         
            DBfuction db_function = new DBfuction();
            Hyatcalc Hyat_cal = new Hyatcalc();
           
       try
       {


            DataSet dst_fund20 = new DataSet();
            dg_fund20.DataSource = null;
            dg_fund20.DataBind();
           dg_age.DataSource = null;
          dg_age.DataBind();

           double withdrawal1=0;
     double withdrawal2=0;
                double withdrawal3=0;
          int regwNo=0;
           int regwAmt0;
           int regw_cnt=0;
        int reg_Sar_cnt=0;
        double Rwithdrwal=0;
        double Rwithdrwal_Sar=0;
        int rw = 0;
        int pw = 0;
        int pw1 = 0;
        int pw2 = 0;
        int pw3 = 0;
        int regYear = 0;
        double regwAmt = 0;
        int freq = 0;

        if (chk_pw.Checked == true)
        {
            pw = 1;

            if (txtwPlanyear1.Text.Trim() == "")
            {
                lbl_err.Text = "Partial withdrawal Year cannot be Blank!";
                lbl_err.Visible = true;
                txtwPlanyear1.Focus();
                return;
            }
            if (txtwAmount1.Text.Trim() == "")
            {
                lbl_err.Text = "Partial withdrawal Amount cannot be Blank!";
                lbl_err.Visible = true;
                txtwAmount1.Focus();
                return;
            }

            if (txtwPlanyear1.Text.Trim() != "")
            {
                pw1 = Convert.ToInt32(txtwPlanyear1.Text);
                withdrawal1 = Convert.ToDouble(Convert.ToDouble(txtwAmount1.Text.Replace(",", string.Empty)));
            }

            if (txtwPlanyear2.Text.Trim() != "")
            {
                if (txtwAmount2.Text.Trim() == "")
                {
                    lbl_err.Text = "Partial withdrawal Amount cannot be Blank!";
                    lbl_err.Visible = true;
                    txtwAmount2.Focus();
                    return;
                }
                pw2 = Convert.ToInt32(txtwPlanyear2.Text);
                withdrawal2 = Convert.ToDouble(Convert.ToDouble(txtwAmount2.Text.Replace(",", string.Empty)));
            }

            if (txtwPlanyear3.Text.Trim() != "")
            {
                if (txtwAmount3.Text.Trim() == "")
                {
                    lbl_err.Text = "Partial withdrawal Amount cannot be Blank!";
                    lbl_err.Visible = true;
                    txtwAmount3.Focus();
                    return;
                }
                pw3 = Convert.ToInt32(txtwPlanyear3.Text);
                withdrawal3 = Convert.ToDouble(Convert.ToDouble(txtwAmount3.Text.Replace(",", string.Empty))); 
            }

        }
        else
        {
            pw = 0;
            pw1 = 0;
            pw2 = 0;
            pw3 = 0;
            withdrawal1 = 0;
            withdrawal2 = 0;
            withdrawal3 = 0;
        }

        //Variables.Reg_Frequency = 0;
        //Variables.Reg_withdrawal = 0;
        rw = 0;
        freq = 0;
        regwAmt = 0;
        regwNo = 0;
        regYear = 0;

        if (chk_rw.Checked == true)
        {

            if (txtRegWYear.Text.Trim() == "")
            {
                lbl_err.Text = "Starting Year of Regular withdrawal cannot be Blank!";
                lbl_err.Visible = true;
                txtRegWYear.SelectedIndex = 0;
                txtRegWYear.Focus();
                return;
            }

            if (Convert.ToInt32(l_frequency2.SelectedValue) == 0)
            {
                lbl_err.Text = "Frequency of Regular withdrawal cannot be Blank!";
                lbl_err.Visible = true;
                l_frequency2.SelectedIndex = 0;
                return;
            }

            if (txtRegwAmount.Text.Trim() == "")
            {
                lbl_err.Text = "Regular withdrawal amount cannot be Blank!";
                lbl_err.Visible = true;
                 txtRegwAmount.Focus();
                 return;
            }
            if (txtregWNo.Text.Trim() == "")
            {
                lbl_err.Text = "Total Number of Regular withdrawal cannot be Blank!";
                lbl_err.Visible = true;
                try
                {


                    if (Convert.ToInt32(l_frequency2.SelectedValue) > 0)
                    {
                        txtregWNo.Items.Clear();
                        int s = 0;
                        for (s = 1; s <= (99 - (Convert.ToInt32(lblage.Text) + Convert.ToInt32(txtRegWYear.Text))) * Convert.ToInt32((l_frequency2.SelectedValue)); s++)
                        {
                            txtregWNo.Items.Add(s.ToString());

                        }
                    }
                }
                catch
                { }
                txtregWNo.SelectedIndex = 0;
                txtregWNo.Focus();
                return;
            }

            rw = 1;
            regwAmt = Convert.ToDouble(Convert.ToDouble(txtRegwAmount.Text.Replace(",", string.Empty)));
            regwNo = Convert.ToInt32(txtregWNo.Text);
            regYear = Convert.ToInt32(txtRegWYear.Text);
            freq = Convert.ToInt32(l_frequency2.SelectedValue);
            //Variables.Reg_Frequency = Convert.ToInt32(l_frequency2.SelectedValue);
            //Variables.Reg_withdrawal = Convert.ToInt32(txtregWNo.Text);
        }
        else
        {
            rw = 0;
            freq = 0;
            regwAmt = 0;
            regwNo = 0;
            regYear = 0;
        }
        if ((Woc2 == 1) && (Woc == 1))
        {
            Woc_type = 2;
        }
        else if ((Woc2 == 1))
        {
            Woc = 1;
            Woc_type = 1;
        }
        else if ((Woc == 1))
        {
            Woc_type = 0;
        }
        else
        {
            Woc = 0;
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



        if (plan_code == "HS" || plan_code == "LLS")
        {
            try
            {
                dst_fund20 = Hyat_cal.cal_contributionSecure(plan_code, joint_life, Convert.ToDouble(my_contr.Text.Replace(",", string.Empty)), v_curr, V_Freq, v_trms, v_age, v_age2, v_gender, v_gender2, v_smoker, v_smoker2, growthRate, v_sa, v_sa2, Nation_discount, Nation_discount2, pw, pw1, pw2, pw3, withdrawal1, withdrawal2, withdrawal3, rw, regYear, regwNo, regwAmt, freq, Woc, ci, ptd, hcb, adb, atpd, fib, Woc_type, ci_amt, ptd_amt, hcb_amt, adb_amt, atpd_amt, fib_amt, fib_term, ci_amt2, ptd_amt2, hcb_amt2, adb_amt2, atpd_amt2, fib_amt2, fib_term2, p_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, pptd_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, non_resident);
            }
            catch
            {
            }
        }
        else if (plan_code == "HSP" || plan_code == "LLSP")
        {

            try
            {
                dst_fund20 = Hyat_cal.cal_contributionSecurePlus(plan_code, joint_life, Convert.ToDouble(my_contr.Text.Replace(",", string.Empty)), v_curr, V_Freq, v_trms, v_age, v_age2, v_gender, v_gender2, v_smoker, v_smoker2, growthRate, v_sa, v_sa2, Nation_discount, Nation_discount2, pw, pw1, pw2, pw3, withdrawal1, withdrawal2, withdrawal3, rw, regYear, regwNo, regwAmt, freq, Woc, ci, ptd, hcb, adb, atpd, fib, Woc_type, ci_amt, ptd_amt, hcb_amt, adb_amt, atpd_amt, fib_amt, fib_term, ci_amt2, ptd_amt2, hcb_amt2, adb_amt2, atpd_amt2, fib_amt2, fib_term2, p_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, pptd_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, non_resident);
            }
            catch
            {
            }
        }



     
 int i = 0;

     
         DataTable dtFund20 =new DataTable();
DataRow drFund20;
DataTable dtFund100 = new DataTable();
DataRow drFund100;
     
            dtFund20.Columns.Add(new DataColumn("PolicyYear", Type.GetType("System.String")));
            dtFund20.Columns.Add(new DataColumn("ContributionPaid", Type.GetType("System.String")));
            dtFund20.Columns.Add(new DataColumn("FundValue", Type.GetType("System.String")));
            dtFund20.Columns.Add(new DataColumn("CashValue", Type.GetType("System.String")));


            dtFund100.Columns.Add(new DataColumn("PolicyYear", Type.GetType("System.String")));
            dtFund100.Columns.Add(new DataColumn("ContributionPaid", Type.GetType("System.String")));
            dtFund100.Columns.Add(new DataColumn("FundValue", Type.GetType("System.String")));
            dtFund100.Columns.Add(new DataColumn("CashValue", Type.GetType("System.String")));

            btnIllustrate.Enabled = true;
        try
        {

            if (dst_fund20.Tables[0].Rows.Count > 0)
            {
                for (i = 0; i <= dst_fund20.Tables[0].Rows.Count - 1; i++)
                {
                    drFund20 = dtFund20.NewRow();

                       drFund20["PolicyYear"]= Convert.ToInt32(dst_fund20.Tables[0].Rows[i][0]);
                       drFund20["ContributionPaid"] = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][1]).ToString("#,##0");
                       drFund20["FundValue"] = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][2]).ToString("#,##0");
                       drFund20["CashValue"] = Convert.ToDouble((double)dst_fund20.Tables[0].Rows[i][3]).ToString("#,##0");

                       dtFund20.Rows.Add(drFund20);


                }
                dg_fund20.DataSource = dtFund20;
                dg_fund20.DataBind();     
            }
            else
            {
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

                    btnIllustrate.Enabled = false;
                }
                catch
                {

                }
            }


        }

        catch
        {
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

                btnIllustrate.Enabled = false;
            }
            catch
            {

            }
        }



        try
        {

            if (dst_fund20.Tables[1].Rows.Count > 0)
            {
                for (i = 0; i <= dst_fund20.Tables[1].Rows.Count - 1; i++)
                {
                    drFund100 = dtFund100.NewRow();

                    drFund100["PolicyYear"] = Convert.ToInt32(dst_fund20.Tables[1].Rows[i][0]);
                    drFund100["ContributionPaid"] = Convert.ToDouble((double)dst_fund20.Tables[1].Rows[i][1]).ToString("#,##0");
                    drFund100["FundValue"] = Convert.ToDouble((double)dst_fund20.Tables[1].Rows[i][2]).ToString("#,##0");
                    drFund100["CashValue"] = Convert.ToDouble((double)dst_fund20.Tables[1].Rows[i][3]).ToString("#,##0");

                    dtFund100.Rows.Add(drFund100);


                }
                dg_age.DataSource = dtFund100;
                dg_age.DataBind();
            }
            else
            {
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

                    btnIllustrate.Enabled = false;
                }
                catch
                {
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

                        btnIllustrate.Enabled = false;
                    }
                    catch
                    {

                    }

                }
            }


        }

        catch
        {
        }

        try
        {
            if (Hyat_cal.Fund_bool == true)

            {

               

                lbl_err.Text = "Funds are not able to sustain. Please increase Contribution ";
                btnIllustrate.Enabled = false;
                lbl_err.Visible = true;
                dg_fund20.DataSource = null;
                dg_fund20.DataBind();
                dg_age.DataSource = null;
                dg_age.DataBind();


            }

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
            prod_sqry_4 = "delete tbl_withdrawal where plan_id=" + Convert.ToDouble(lblplanid.Text) + "";
            prod_mCmmd_4 = new OleDbCommand(prod_sqry_4, myconnection_4);
            prod_mCmmd_4.ExecuteNonQuery();
            myconnection_4.Close();
            prod_mCmmd_4.Cancel();


            myconnection_4.Open();
            prod_sqry_4 = "";
            prod_sqry_4 = "delete tbl_regular where plan_id=" + Convert.ToDouble(lblplanid.Text) + "";
            prod_mCmmd_4 = new OleDbCommand(prod_sqry_4, myconnection_4);
            prod_mCmmd_4.ExecuteNonQuery();
            myconnection_4.Close();
            prod_mCmmd_4.Cancel();
         
            try
            {



                if (Hyat_cal.Fund_bool == true)
                {
                    try
                    {
                      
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

                    btnIllustrate.Enabled = false;
                }
                else if (Hyat_cal.PW_bool == true)
                {

                    try
                    {
                     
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
                   btnIllustrate.Enabled = false;
                    
                   lbl_err.Text = "Please increase  partial withdrawal amount";
                   lbl_err.Visible = true;
                return;
                }
                else if (Hyat_cal.RW_bool == true)
                {
                    try
                    {
                        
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



                 btnIllustrate.Enabled = false;
              
                 lbl_err.Text = "Please increase  Regular withdrawal amount";
                 lbl_err.Visible = true;
                    return;
                }

            }
            catch
            {
            }


            if (chk_pw.Checked==true)
            {

                try
                {

             
              
                    pw1 = 0;
withdrawal1=0;
pw2 = 0;
withdrawal2 = 0;
pw3 = 0;
withdrawal3 = 0;



                    if (txtwPlanyear1.Text.Trim() != "")
                    {
                        pw1 = Convert.ToInt32(txtwPlanyear1.Text);
                        withdrawal1 = Convert.ToDouble(txtwAmount1.Text.Replace(",", string.Empty));
                    }

                    if (txtwPlanyear2.Text.Trim() != "")                    {
                       
                        pw2 = Convert.ToInt32(txtwPlanyear2.Text);
                        withdrawal2 = Convert.ToDouble(txtwAmount2.Text.Replace(",", string.Empty));
                    }

                    if (txtwPlanyear3.Text.Trim() != "")                    {
                       
                        pw3 = Convert.ToInt32(txtwPlanyear3.Text);
                        withdrawal3 = Convert.ToDouble(txtwAmount3.Text.Replace(",", string.Empty));
                    }


                    string Pwdate1 = "";
                    string Pwdate2 = "";
                    string Pwdate3 = "";
                  try
                {
                    if (!string.IsNullOrEmpty(txtwDate1.Text))
                    {
                        Pwdate1 = txtwDate1.Text;
                    }
                }
                catch
                {
                   
                }

                  try
                  {
                      if (!string.IsNullOrEmpty(txtwDate2.Text))
                      {
                          Pwdate2 = txtwDate2.Text;
                      }
                  }
                  catch
                  {
                   
                  }

                  try
                  {
                      if (!string.IsNullOrEmpty(txtwDate3.Text))
                      {
                          Pwdate3 = txtwDate3.Text;
                      }
                  }
                  catch
                  {     }


                myconnection_4.Open();
                prod_sqry_4 = "";
                prod_sqry_4 = "insert into tbl_withdrawal(pw,year1,year2,year3,amount1,amount2,amount3,date1,date2,date3,plan_id) values(1," + pw1 + " ," + pw2 + "," + pw3 + "," + withdrawal1 + "," + withdrawal2 + "," + withdrawal3 + ",'" + Pwdate1 + "','" + Pwdate2 + "','" + Pwdate3 + "' ," + Convert.ToDouble(lblplanid.Text) + ")";
            
                    prod_mCmmd_4 = new OleDbCommand(prod_sqry_4, myconnection_4);
                prod_mCmmd_4.ExecuteNonQuery();
                myconnection_4.Close();
                prod_mCmmd_4.Cancel();
   }
                catch( Exception ex)
                {

                }
            }


            if (chk_rw.Checked==true)
            {
         string Rwdate = "";

                try
                {
                    if (!string.IsNullOrEmpty(txtRegwStartdate.Text))
                    {
                        Rwdate = txtRegwStartdate.Text;
                    }
                }
                catch
                {
                   
                }
                myconnection_4.Open();
                prod_sqry_4 = "";
                prod_sqry_4 = "insert into tbl_regular(rw,amount,frequency,startdate,startyear,no_withdraw,plan_id) values(1," + Convert.ToDouble(txtRegwAmount.Text.Replace(",", string.Empty)) + " ,'" + Convert.ToString( l_frequency2.Text) + "','" + Rwdate+ "'," + Convert.ToInt32(txtRegWYear.Text) + "," + Convert.ToInt32(txtregWNo.Text) + "," + Convert.ToInt32(lblplanid.Text) + ")";
                prod_mCmmd_4 = new OleDbCommand(prod_sqry_4, myconnection_4);
                prod_mCmmd_4.ExecuteNonQuery();
                myconnection_4.Close();
                prod_mCmmd_4.Cancel();
            }

        }
        catch
        {

        }






       }
            catch
            {

            }


        }
        }
        catch
        {

        }


   

    
    }




    //protected void csv_amt_TextChanged(object sender, EventArgs e)
    //{

    //}
    //protected void csv_yr_TextChanged(object sender, EventArgs e)
    //{
    //    if (csv_yr.Text != "")
    //    {


    //        DataSet dst_dt = new DataSet();
    //        int joint_life = 0;
    //        int v_age =0;
    //        int  v_age2 =0;
    //        OleDbConnection myconnection_4 = new OleDbConnection(sqlconn);
    //        OleDbCommand prod_mCmmd_4;
    //        string prod_sqry_4;
    //        if (myconnection_4.State == ConnectionState.Open)
    //        {
    //            myconnection_4.Close();
    //        }

    //        myconnection_4.Open();
    //        prod_sqry_4 = "";
    //        prod_sqry_4 = "Select * from  hyat where ill_id=" + Convert.ToDouble(lblplanid.Text) + " and lockdata=0 ";
    //        OleDbDataAdapter oledbAdapter = new OleDbDataAdapter(prod_sqry_4, myconnection_4);
    //        oledbAdapter.Fill(dst_dt);
    //        oledbAdapter.Dispose();
    //        //myconnection_4.Dispose();
    //        myconnection_4.Close();

    //        try
    //        {
    //            if (dst_dt.Tables[0].Rows.Count > 0)
    //            {
    //                joint_life = Convert.ToInt32(dst_dt.Tables[0].Rows[0]["joint_life"]);


    //                if (joint_life == 1)
    //                {
    //                    v_age2 = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["age2"]);
    //                }
    //                else
    //                {
    //                    joint_life = 0;
    //                }
    //                v_age = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["age"]);

    //            }

    //            if ((csv_amt.Text != "") && (csv_yr.Text != ""))
    //            {

    //                if (joint_life == 1)
    //                {
    //                    if (v_age2 > v_age)
    //                    {
    //                        if (Convert.ToInt32(csv_yr.Text) > (v_age + (100 - v_age2)))
    //                            lblerror.Text = "Input the age between " + Convert.ToString(20 + v_age) + "  and " + (v_age + (100 - v_age2)) + " ";
    //                        lblerror.Visible = true;
    //                        csv_yr.Text = Convert.ToString(v_age + (100 - v_age2));
    //                        csv_yr.Focus();
    //                        return;

    //                    }
    //                    else if (Convert.ToInt32(csv_yr.Text) < (v_age + 20))
    //                    {
    //                        lblerror.Text = "Input the age between " + Convert.ToString(20 + v_age) + "  and " + (v_age + (100 - v_age2)) + " ";
    //                        lblerror.Visible = true;
    //                        csv_yr.Text = Convert.ToString(v_age + 20);
    //                        csv_yr.Focus();
    //                    }

    //                }

    //                else
    //                {

    //                    if (Convert.ToInt32(csv_yr.Text) < (v_age + 20))
    //                    {
    //                        lblerror.Text = "Input the age between " + (20 + v_age) + " and 100";
    //                        lblerror.Visible = true;
    //                        csv_yr.Text = Convert.ToString(v_age + 20);
    //                        csv_yr.Focus();
    //                    }
    //                    else if (Convert.ToInt32(csv_yr.Text) > 100)
    //                    {
    //                        lblerror.Text = "Input the age between " + (20 + v_age) + " and 100";
    //                        lblerror.Visible = true;
    //                        csv_yr.Text = Convert.ToString(v_age + 20);
    //                        csv_yr.Focus();
    //                    }


    //                }
    //            }


             
    //        }

    //        catch
    //        {

    //        }

    //    }
    //}
  
    protected void txtwPlanyear1_TextChanged(object sender, EventArgs e)
    {
        try
        {


            if (txtwPlanyear1.Text != "")
            {

                if (Convert.ToInt32(txtwPlanyear1.Text) < 4)
                {
                    txtwPlanyear1.Text = "";
                    txtwDate1.Text = "";
                    txtwAmount1.Text = "";
                    txtwPlanyear2.Text = "";
                    txtwAmount2.Text = "";
                    txtwDate2.Text = "";
                    txtwPlanyear3.Text = "";
                    txtwAmount3.Text = "";
                    txtwDate3.Text = "";
                    return;
                }

                if (string.IsNullOrEmpty(txtwPlanyear2.Text))
                {
                    txtwPlanyear2.Text = "0";
                }
                if (string.IsNullOrEmpty(txtwPlanyear3.Text))
                {
                    txtwPlanyear3.Text = "0";
                }
                if (((Convert.ToInt32(txtwPlanyear1.Text) >= Convert.ToInt32(txtwPlanyear2.Text)) && (Convert.ToInt32(txtwPlanyear2.Text) > 0)) || ((Convert.ToInt32(txtwPlanyear1.Text) >= Convert.ToInt32(txtwPlanyear3.Text)) && (Convert.ToInt32(txtwPlanyear3.Text) > 0)))
                {
                    txtwPlanyear1.Text = "";
                    txtwDate1.Text = "";
                    txtwAmount1.Text = "";
                    txtwPlanyear2.Text = "";
                    txtwAmount2.Text = "";
                    txtwDate2.Text = "";
                    txtwPlanyear3.Text = "";
                    txtwAmount3.Text = "";
                    txtwDate3.Text = "";
                    lbl_err.Text = "Please enter Plan Years in ascending order";
                    return;
                }
                if ((chk_rw.Checked == true) && (Convert.ToInt32(txtwPlanyear1.Text) > 0) && (Convert.ToInt32(txtregWNo.Text) > 0) && (Convert.ToInt32(txtRegWYear.Text) > 0))
                {

                    if (Convert.ToInt32(txtwPlanyear1.Text) == Convert.ToInt32(txtRegWYear.Text))
                    {
                        txtwPlanyear1.Text = "";
                        txtwAmount1.Text = "";
                        txtwPlanyear1.Focus();
                        if (txtwPlanyear2.Text == "0")
                        {
                            txtwPlanyear2.Text = "";
                        }
                        if (txtwPlanyear3.Text == "0")
                        {
                            txtwPlanyear3.Text = "";
                        }
                        lbl_err.Text = "Regular withdrawal and Partial withdrawal can not overlap";
                        txtwDate1.Text = "";
                        return;
                    }
                    if (Convert.ToInt32(l_frequency2.SelectedValue) == 1)
                    {
                        int j = 0;
                        for (int q = 1; q <= Convert.ToInt32(txtregWNo.Text); q++)
                        {
                            j = q - 1;
                            if (Convert.ToInt32(txtRegWYear.Text) + j == Convert.ToInt32(txtwPlanyear1.Text))
                            {
                                txtwPlanyear1.Text = "";
                                txtwAmount1.Text = "";
                                txtwPlanyear1.Focus();
                                if (txtwPlanyear2.Text == "0")
                                {
                                    txtwPlanyear2.Text = "";
                                }
                                if (txtwPlanyear3.Text == "0")
                                {
                                    txtwPlanyear3.Text = "";
                                }
                                lbl_err.Text = "Regular withdrawal and Partial withdrawal can not overlap";
                                txtwDate1.Text = "";
                                return;

                            }
                        }
                    }
                    else if (Convert.ToInt32(l_frequency2.SelectedValue) == 12)
                    {

                        for (int i = 1; i <= Convert.ToInt32(txtregWNo.Text); i++)
                        {
                            double m = (double)Math.Truncate((double)i / 12);
                            if ((double.Parse(txtregWNo.Text) % 12) == 0)
                            {
                                m = m - 1;
                            }
                            if (m >= 1)
                            {
                                if (Convert.ToInt32(txtRegWYear.Text) + m == Convert.ToInt32(txtwPlanyear1.Text))
                                {
                                    txtwPlanyear1.Text = "";
                                    txtwAmount1.Text = "";
                                    txtwPlanyear1.Focus();
                                }

                            }

                        }

                    }

                    else if (Convert.ToInt32(l_frequency2.SelectedValue) == 2)
                    {
                        for (int i = 1; i <= Convert.ToInt32(txtregWNo.Text); i++)
                        {
                            double m = (double)Math.Truncate((double)i / 2);
                            if ((double.Parse(txtregWNo.Text) % 2) == 0)
                            {
                                m = m - 1;
                            }
                            if (m >= 1)
                            {
                                if (Convert.ToInt32(txtRegWYear.Text) + m == Convert.ToInt32(txtwPlanyear1.Text))
                                {
                                    txtwPlanyear1.Text = "";
                                    txtwPlanyear1.Focus();
                                }

                            }

                        }

                    }
                    else if (Convert.ToInt32(l_frequency2.SelectedValue) == 4)
                    {
                        for (int i = 1; i <= Convert.ToInt32(txtregWNo.Text); i++)
                        {
                            double m = (double)Math.Truncate((double)i / 4);
                            if ((double.Parse(txtregWNo.Text) % 4) == 0)
                            {
                                m = m - 1;
                            }
                            if (m >= 1)
                            {
                                if (Convert.ToInt32(txtRegWYear.Text) + m == Convert.ToInt32(txtwPlanyear1.Text))
                                {
                                    txtwPlanyear1.Text = "";
                                    txtwAmount1.Text = "";
                                    txtwPlanyear1.Focus();
                                }

                            }

                        }

                    }


                }
                if (txtwPlanyear2.Text == "0")
                {
                    txtwPlanyear2.Text = "";
                }
                if (txtwPlanyear3.Text == "0")
                {
                    txtwPlanyear3.Text = "";
                }

            }

            if (txtwPlanyear1.Text != "")
            {
                if (Convert.ToInt32(txtwPlanyear1.Text) > 0)
                {
                    txtwDate1.Text = DateTime.Today.AddYears(Convert.ToInt32(txtwPlanyear1.Text) - 1).ToString("dd/MMM/yyyy");
                }
                else
                {
                    txtwDate1.Text = "";
                }
            }

            txtwAmount1.Focus();
        }

        catch
        {

        }


        try
        {


            if (txtwPlanyear1.Text != "")
            {

                if (Convert.ToInt32(txtwPlanyear1.Text) < 4)
                {
                    txtwPlanyear1.Text = "";
                    txtwDate1.Text = "";
                    txtwAmount1.Text = "";
                    txtwPlanyear2.Text = "";
                    txtwAmount2.Text = "";
                    txtwDate2.Text = "";
                    txtwPlanyear3.Text = "";
                    txtwAmount3.Text = "";
                    txtwDate3.Text = "";
                    return;
                }

                if (string.IsNullOrEmpty(txtwPlanyear2.Text))
                {
                    txtwPlanyear2.Text = "0";
                }
                if (string.IsNullOrEmpty(txtwPlanyear3.Text))
                {
                    txtwPlanyear3.Text = "0";
                }
                if (((Convert.ToInt32(txtwPlanyear1.Text) >= Convert.ToInt32(txtwPlanyear2.Text)) && (Convert.ToInt32(txtwPlanyear2.Text) > 0)) || ((Convert.ToInt32(txtwPlanyear1.Text) >= Convert.ToInt32(txtwPlanyear3.Text)) && (Convert.ToInt32(txtwPlanyear3.Text) > 0)))
                {
                    txtwPlanyear1.Text = "";
                    txtwDate1.Text = "";
                    txtwAmount1.Text = "";
                    txtwPlanyear2.Text = "";
                    txtwAmount2.Text = "";
                    txtwDate2.Text = "";
                    txtwPlanyear3.Text = "";
                    txtwAmount3.Text = "";
                    txtwDate3.Text = "";
                    lbl_err.Text = "Please enter Plan Years in ascending order";
                    return;
                }
                if ((chk_rw.Checked == true) && (Convert.ToInt32(txtwPlanyear1.Text) > 0) && (Convert.ToInt32(txtregWNo.Text) > 0) && (Convert.ToInt32(txtRegWYear.Text) > 0))
                {

                    if (Convert.ToInt32(txtwPlanyear1.Text) == Convert.ToInt32(txtRegWYear.Text))
                    {
                        txtwPlanyear1.Text = "";
                        txtwPlanyear1.Focus();
                        if (txtwPlanyear2.Text == "0")
                        {
                            txtwPlanyear2.Text = "";
                        }
                        if (txtwPlanyear3.Text == "0")
                        {
                            txtwPlanyear3.Text = "";
                        }
                        lbl_err.Text = "Regular withdrawal and Partial withdrawal can not overlap";
                        txtwDate1.Text = "";
                        return;
                    }
                    if (Convert.ToInt32(l_frequency2.SelectedValue) == 1)
                    {
                        int j = 0;
                        for (int q = 1; q <= Convert.ToInt32(txtregWNo.Text); q++)
                        {
                            j = q - 1;
                            if (Convert.ToInt32(txtRegWYear.Text) + j == Convert.ToInt32(txtwPlanyear1.Text))
                            {
                                txtwPlanyear1.Text = "";
                                txtwPlanyear1.Focus();
                                if (txtwPlanyear2.Text == "0")
                                {
                                    txtwPlanyear2.Text = "";
                                }
                                if (txtwPlanyear3.Text == "0")
                                {
                                    txtwPlanyear3.Text = "";
                                }
                                lbl_err.Text = "Regular withdrawal and Partial withdrawal can not overlap";
                                txtwDate1.Text = "";
                                return;

                            }
                        }
                    }
                    else if (Convert.ToInt32(l_frequency2.SelectedValue) == 12)
                    {

                        for (int i = 1; i <= Convert.ToInt32(txtregWNo.Text); i++)
                        {
                            double m = (double)Math.Truncate((double)i / 12);
                            if ((double.Parse(txtregWNo.Text) % 12) == 0)
                            {
                                m = m - 1;
                            }
                            if (m >= 1)
                            {
                                if (Convert.ToInt32(txtRegWYear.Text) + m == Convert.ToInt32(txtwPlanyear1.Text))
                                {
                                    txtwPlanyear1.Text = "";
                                    txtwPlanyear1.Focus();
                                }

                            }

                        }

                    }

                    else if (Convert.ToInt32(l_frequency2.SelectedValue) == 2)
                    {
                        for (int i = 1; i <= Convert.ToInt32(txtregWNo.Text); i++)
                        {
                            double m = (double)Math.Truncate((double)i / 2);
                            if ((double.Parse(txtregWNo.Text) % 2) == 0)
                            {
                                m = m - 1;
                            }
                            if (m >= 1)
                            {
                                if (Convert.ToInt32(txtRegWYear.Text) + m == Convert.ToInt32(txtwPlanyear1.Text))
                                {
                                    txtwPlanyear1.Text = "";
                                    txtwPlanyear1.Focus();
                                }

                            }

                        }

                    }
                    else if (Convert.ToInt32(l_frequency2.SelectedValue) == 4)
                    {
                        for (int i = 1; i <= Convert.ToInt32(txtregWNo.Text); i++)
                        {
                            double m = (double)Math.Truncate((double)i / 4);
                            if ((double.Parse(txtregWNo.Text) % 4) == 0)
                            {
                                m = m - 1;
                            }
                            if (m >= 1)
                            {
                                if (Convert.ToInt32(txtRegWYear.Text) + m == Convert.ToInt32(txtwPlanyear1.Text))
                                {
                                    txtwPlanyear1.Text = "";
                                    txtwPlanyear1.Focus();
                                }

                            }

                        }

                    }


                }
                if (txtwPlanyear2.Text == "0")
                {
                    txtwPlanyear2.Text = "";
                }
                if (txtwPlanyear3.Text == "0")
                {
                    txtwPlanyear3.Text = "";
                }

            }

            if (txtwPlanyear1.Text != "")
            {
                if (Convert.ToInt32(txtwPlanyear1.Text) > 0)
                {
                    txtwDate1.Text = DateTime.Today.AddYears(Convert.ToInt32(txtwPlanyear1.Text) - 1).ToString("dd/MMM/yyyy");
                }
                else
                {
                    txtwDate1.Text = "";
                }
            }

            if (txtwPlanyear1.Text == "")
            {
                txtwAmount1.Text = "";
            }
            txtwAmount1.Focus();
        }

        catch
        {

        }
    //    if (txtwPlanyear1.Text != "")
    //    {
            
    //            if (Convert.ToInt32(txtwPlanyear1.Text) > 0)
    //            {
    //                txtwDate1.Text = DateTime.Today.AddYears(Convert.ToInt32(txtwPlanyear1.Text) - 1).ToString("dd/MMM/yyyy");
    //            }
               

           

    //        if (txtwAmount1.Text == "")
    //        { 
    //        if (tb_curr.Text == "AED")
    //        {
                               
    //                txtwAmount1.Text = "3500";
                  
               
               

    //        }

    //        else if (tb_curr.Text == "USD")
    //        {
               
    //              txtwAmount1.Text = "1000";
                 
              
    //        }
    //        }

    //    }
    //    else
    //    {
    //        txtwAmount1.Text = "";
    //        txtwDate1.Text = "";
    //        txtwAmount2.Text = "";
    //        txtwDate2.Text = "";
    //        txtwAmount3.Text = "";
    //        txtwDate3.Text = "";
    //        txtwPlanyear3.Text = "";
    //        txtwPlanyear2.Text = "";
    //    }


    //    try
    //    {


    //        if (txtwPlanyear1.Text != "")
    //        {

    //            if (Convert.ToInt32(txtwPlanyear1.Text) < 4)
    //            {
    //                txtwPlanyear1.Text = "";
    //                txtwDate1.Text = "";
    //                txtwAmount1.Text = "";
    //                txtwPlanyear2.Text = "";
    //                txtwAmount2.Text = "";
    //                txtwDate2.Text = "";
    //                txtwPlanyear3.Text = "";
    //                txtwAmount3.Text = "";
    //                txtwDate3.Text = "";
    //                return;
    //            }

    //            //if (string.IsNullOrEmpty(txtwPlanyear2.Text))
    //            //{
    //            //    txtwPlanyear2.Text = "0";
    //            //}
    //            //if (string.IsNullOrEmpty(txtwPlanyear3.Text))
    //            //{
    //            //    txtwPlanyear3.Text = "0";
    //            //}
    //            if (((Convert.ToInt32(txtwPlanyear1.Text) >= Convert.ToInt32(txtwPlanyear2.Text)) && (Convert.ToInt32(txtwPlanyear2.Text) > 0)) || ((Convert.ToInt32(txtwPlanyear1.Text) >= Convert.ToInt32(txtwPlanyear3.Text)) && (Convert.ToInt32(txtwPlanyear3.Text) > 0)))
    //            {
    //                txtwPlanyear1.Text = "";
    //                txtwDate1.Text = "";
    //                txtwAmount1.Text = "";
    //                txtwPlanyear2.Text = "";
    //                txtwAmount2.Text = "";
    //                txtwDate2.Text = "";
    //                txtwPlanyear3.Text = "";
    //                txtwAmount3.Text = "";
    //                txtwDate3.Text = "";
    //                lblerror.Text = "Please enter Plan Years in ascending order";
    //                lblerror.Visible = true;
    //                return;
    //            }
    //            if ((chk_rw.Checked == true) && (Convert.ToInt32(txtwPlanyear1.Text) > 0) && (Convert.ToInt32(txtregWNo.Text) > 0) && (Convert.ToInt32(txtRegWYear.Text) > 0))
    //            {

    //                if (Convert.ToInt32(txtwPlanyear1.Text) == Convert.ToInt32(txtRegWYear.Text))
    //                {
    //                    txtwPlanyear1.Text = "";
    //                    txtwPlanyear1.Focus();                       
    //                        txtwPlanyear2.Text = "";                      
    //                        txtwPlanyear3.Text = "";
                       
    //                    lblerror.Text = "Regular withdrawal and Partial withdrawal can not overlap";
    //                    lblerror.Visible = true;
    //                    txtwDate1.Text = "";
    //                    return;
    //                }
    //                if (Convert.ToInt32(l_frequency2.SelectedValue) == 1)
    //                {
    //                    int j = 0;
    //                    for (int q = 1; q <= Convert.ToInt32(txtregWNo.Text); q++)
    //                    {
    //                        j = q - 1;
    //                        if (Convert.ToInt32(txtRegWYear.Text) + j == Convert.ToInt32(txtwPlanyear1.Text))
    //                        {
    //                            txtwPlanyear1.Text = "";
    //                            txtwPlanyear1.Focus();
    //                            if (txtwPlanyear2.Text == "0")
    //                            {
    //                                txtwPlanyear2.Text = "";
    //                            }
    //                            if (txtwPlanyear3.Text == "0")
    //                            {
    //                                txtwPlanyear3.Text = "";
    //                            }
    //                            lblerror.Text = "Regular withdrawal and Partial withdrawal can not overlap";
    //                            txtwDate1.Text = "";
    //                            lblerror.Visible = true;
    //                            return;

    //                        }
    //                    }
    //                }
    //                else if (Convert.ToInt32(l_frequency2.SelectedValue) == 12)
    //                {

    //                    for (int i = 1; i <= Convert.ToInt32(txtregWNo.Text); i++)
    //                    {
    //                        double m = (double)Math.Truncate((double)i / 12);
    //                        if ((double.Parse(txtregWNo.Text) % 12) == 0)
    //                        {
    //                            m = m - 1;
    //                        }
    //                        if (m >= 1)
    //                        {
    //                            if (Convert.ToInt32(txtRegWYear.Text) + m == Convert.ToInt32(txtwPlanyear1.Text))
    //                            {
    //                                txtwPlanyear1.Text = "";
    //                                txtwPlanyear1.Focus();
    //                            }

    //                        }

    //                    }

    //                }

    //                else if (Convert.ToInt32(l_frequency2.SelectedValue) == 2)
    //                {
    //                    for (int i = 1; i <= Convert.ToInt32(txtregWNo.Text); i++)
    //                    {
    //                        double m = (double)Math.Truncate((double)i / 2);
    //                        if ((double.Parse(txtregWNo.Text) % 2) == 0)
    //                        {
    //                            m = m - 1;
    //                        }
    //                        if (m >= 1)
    //                        {
    //                            if (Convert.ToInt32(txtRegWYear.Text) + m == Convert.ToInt32(txtwPlanyear1.Text))
    //                            {
    //                                txtwPlanyear1.Text = "";
    //                                txtwPlanyear1.Focus();
    //                            }

    //                        }

    //                    }

    //                }
    //                else if (Convert.ToInt32(l_frequency2.SelectedValue) == 4)
    //                {
    //                    for (int i = 1; i <= Convert.ToInt32(txtregWNo.Text); i++)
    //                    {
    //                        double m = (double)Math.Truncate((double)i / 4);
    //                        if ((double.Parse(txtregWNo.Text) % 4) == 0)
    //                        {
    //                            m = m - 1;
    //                        }
    //                        if (m >= 1)
    //                        {
    //                            if (Convert.ToInt32(txtRegWYear.Text) + m == Convert.ToInt32(txtwPlanyear1.Text))
    //                            {
    //                                txtwPlanyear1.Text = "";
    //                                txtwPlanyear1.Focus();
    //                            }

    //                        }

    //                    }

    //                }


    //            }



    //            if ((Convert.ToInt32(txtwPlanyear1.Text)) > (95 - Convert.ToInt32(lblage.Text)))
    //            {
    //                txtwPlanyear1.Text = "";
    //                txtwPlanyear1.Focus();
    //                txtwDate1.Text = "";
    //                                 lblerror.Text = "You are not allowed to withdraw in this plan year. Please enter lower number ";
    //                lblerror.Visible = true;
    //                return;
    //            }


    //            if ((txtwPlanyear1.Text == "0") || (txtwPlanyear1.Text == "") )
    //            {
    //                txtwPlanyear1.Text = "";
    //                txtwPlanyear2.Text = "";
    //                txtwPlanyear3.Text = "";
    //                txtwDate1.Text = "";
    //                txtwDate2.Text = "";
    //                txtwDate3.Text = "";
    //                txtwAmount1.Text = "";
    //                txtwAmount2.Text = "";
    //                txtwAmount3.Text = "";
    //            }
               




    //        }

           
    //    }

    //    catch
    //    {
    //    }
     //   txtwAmount1.Focus();
                  
    }
    protected void txtwAmount1_TextChanged(object sender, EventArgs e)
    {
        //if (txtwAmount1.Text != "")
        //{
        //    try
        //    {
        //        if (Convert.ToInt32(txtwAmount1.Text) <= 0)
        //        {
        //            txtwPlanyear1.Text = "";
        //            txtwDate1.Text = "";
        //            txtwAmount1.Text = "";
        //            txtwPlanyear2.Text = "";
        //            txtwAmount2.Text = "";
        //            txtwDate2.Text = "";
        //            txtwPlanyear3.Text = "";
        //            txtwAmount3.Text = "";
        //            txtwDate3.Text = "";
        //            return;
        //        }

        //        if (Convert.ToInt32(txtwAmount1.Text) > 0)
        //        {
        //            if (tb_curr.Text == "AED")
        //            {
        //                if (Convert.ToInt32(txtwAmount1.Text) < 3500)
        //                {
                        
        //                    lblerror.Text = "Please increase partial withdrawal amount";
        //                    lblerror.Visible = true;
        //                    txtwAmount1.Text = "3500";
        //                    txtwAmount1.Focus();
        //                    return;
        //                }

        //            }

        //            else if (tb_curr.Text == "USD")
        //            {
        //                if (Convert.ToInt32(txtwAmount1.Text) < 1000)
        //                {
        //                    lblerror.Text = "Please increase partial withdrawal amount";
        //                    lblerror.Visible = true;
        //                    txtwAmount1.Text = "1000";
        //                    txtwAmount1.Focus();
        //                    return;
        //                }
        //            }
        //        }

        //    }
        //    catch
        //    {
        //    }



        //}
        try
        {

            if (txtwAmount1.Text != "")
            {

                if (txtwPlanyear1.Text != "")
                {
                }
                else
                {
                    lbl_err.Text = "Partial withdrawal Year cannot be Blank!";
                    txtwAmount1.Text = "";
                    txtwPlanyear1.Focus();
                }

                try
                {

                    if (Convert.ToInt32(txtwAmount1.Text) > 0)
                    {
                        if (tb_curr.Text == "AED")
                        {
                            if (Convert.ToInt32(txtwAmount1.Text) < 3500)
                            {
                                lbl_err.Text = "Minimum partial withdrawal amount is 3500 AED or 5 % of fund value";
                                txtwAmount1.Text = "3500";
                                txtwAmount1.Focus();
                                return;
                            }

                        }

                        else if (tb_curr.Text == "USD")
                        {
                            if (Convert.ToInt32(txtwAmount1.Text) < 1000)
                            {
                                lbl_err.Text = "Minimum partial withdrawal amount is 1000 USD or 5 % of fund value";
                                txtwAmount1.Text = "1000";
                                txtwAmount1.Focus();
                                return;
                            }
                        }
                    }

                }
                catch
                {
                }



            }

            else
            {

                txtwPlanyear1.Text = "";
                txtwDate1.Text = "";
                txtwAmount1.Text = "";
                txtwPlanyear2.Text = "";
                txtwAmount2.Text = "";
                txtwDate2.Text = "";
                txtwPlanyear3.Text = "";
                txtwAmount3.Text = "";
                txtwDate3.Text = "";
                return;


            }
        }

        catch
        {
        }
        txtwAmount1.Text = Convert.ToDouble(Convert.ToDouble(txtwAmount1.Text.Replace(",", string.Empty))).ToString("#,##0");
    }
    protected void txtwPlanyear2_TextChanged(object sender, EventArgs e)
    {
        try
        {
            try
            {
                if (txtwPlanyear2.Text != "")
                {

                    txtwAmount2.Focus();
                }
                else
                {
                    txtwAmount2.Text = "";
                    txtwPlanyear3.Text = "";
                    txtwDate2.Text = "";
                    txtwAmount3.Text = "";
                    txtwDate3.Text = "";
                }
            }
            catch
            {

            }
        }
        catch
        {

        }

        if (txtwPlanyear2.Text != "")
        {

            try
            {
                if (Convert.ToInt32(txtwPlanyear2.Text) <= Convert.ToInt32(txtwPlanyear1.Text))
                {
                    txtwPlanyear2.Text = "";
                    txtwDate2.Text = "";
                    txtwAmount2.Text = "";
                    return;
                }

            }
            catch
            {
                txtwPlanyear2.Text = "";
                txtwDate2.Text = "";
                txtwAmount2.Text = "";
                return;
            }

            if (Convert.ToInt32(txtwPlanyear2.Text) <= 4)
            {

                txtwPlanyear2.Text = "";
                txtwAmount2.Text = "";
                txtwDate2.Text = "";
                txtwPlanyear3.Text = "";
                txtwAmount3.Text = "";
                txtwDate3.Text = "";
                return;
            }


            if (string.IsNullOrEmpty(txtwPlanyear3.Text))
            {
                txtwPlanyear3.Text = "0";
            }
            if (((Convert.ToInt32(txtwPlanyear2.Text) >= Convert.ToInt32(txtwPlanyear3.Text)) && (Convert.ToInt32(txtwPlanyear3.Text) > 0)))
            {

                txtwPlanyear2.Text = "";
                txtwAmount2.Text = "";
                txtwDate2.Text = "";
                txtwPlanyear3.Text = "";
                txtwAmount3.Text = "";
                txtwDate3.Text = "";
                lbl_err.Text = "Please enter Plan Years in ascending order";
                return;
            }


            if ((chk_rw.Checked == true) && (Convert.ToInt32(txtwPlanyear2.Text) > 0) && (Convert.ToInt32(txtregWNo.Text) > 0) && (Convert.ToInt32(txtRegWYear.Text) > 0))
            {

                if (Convert.ToInt32(txtwPlanyear2.Text) == Convert.ToInt32(txtRegWYear.Text))
                {
                    txtwPlanyear2.Text = "";
                    txtwPlanyear2.Focus();

                    if (txtwPlanyear3.Text == "0")
                    {
                        txtwPlanyear3.Text = "";
                    }
                    lbl_err.Text = "Regular withdrawal and Partial withdrawal can not overlap";
                    txtwDate2.Text = "";
                    return;
                }
                if (Convert.ToInt32(l_frequency2.SelectedValue) == 1)
                {
                    int j = 0;
                    for (int q = 1; q <= Convert.ToInt32(txtregWNo.Text); q++)
                    {
                        j = q - 1;
                        if (Convert.ToInt32(txtRegWYear.Text) + j == Convert.ToInt32(txtwPlanyear2.Text))
                        {
                            txtwPlanyear2.Text = "";
                            txtwPlanyear2.Focus();

                            if (txtwPlanyear3.Text == "0")
                            {
                                txtwPlanyear3.Text = "";
                            }
                            lbl_err.Text = "Regular withdrawal and Partial withdrawal can not overlap";
                            txtwDate2.Text = "";
                            return;

                        }
                    }
                }
                else if (Convert.ToInt32(l_frequency2.SelectedValue) == 12)
                {

                    for (int i = 1; i <= Convert.ToInt32(txtregWNo.Text); i++)
                    {
                        double m = (double)Math.Truncate((double)i / 12);
                        if ((double.Parse(txtregWNo.Text) % 12) == 0)
                        {
                            m = m - 1;
                        }
                        if (m >= 1)
                        {
                            if (Convert.ToInt32(txtRegWYear.Text) + m == Convert.ToInt32(txtwPlanyear2.Text))
                            {
                                txtwPlanyear2.Text = "";
                                txtwPlanyear2.Focus();
                            }

                        }

                    }

                }

                else if (Convert.ToInt32(l_frequency2.SelectedValue) == 2)
                {
                    for (int i = 1; i <= Convert.ToInt32(txtregWNo.Text); i++)
                    {
                        double m = (double)Math.Truncate((double)i / 2);
                        if ((double.Parse(txtregWNo.Text) % 2) == 0)
                        {
                            m = m - 1;
                        }
                        if (m >= 1)
                        {
                            if (Convert.ToInt32(txtRegWYear.Text) + m == Convert.ToInt32(txtwPlanyear2.Text))
                            {
                                txtwPlanyear2.Text = "";
                                txtwPlanyear2.Focus();
                            }

                        }

                    }

                }
                else if (Convert.ToInt32(l_frequency2.SelectedValue) == 4)
                {
                    for (int i = 1; i <= Convert.ToInt32(txtregWNo.Text); i++)
                    {
                        double m = (double)Math.Truncate((double)i / 4);
                        if ((double.Parse(txtregWNo.Text) % 4) == 0)
                        {
                            m = m - 1;
                        }
                        if (m >= 1)
                        {
                            if (Convert.ToInt32(txtRegWYear.Text) + m == Convert.ToInt32(txtwPlanyear2.Text))
                            {
                                txtwPlanyear2.Text = "";
                                txtwPlanyear2.Focus();
                            }

                        }

                    }

                }

            }

            if ((Convert.ToInt32(txtwPlanyear2.Text)) > (95 - Convert.ToInt32(lblage.Text)))
            {
                txtwPlanyear2.Text = "";
                txtwPlanyear2.Focus();
                txtwDate2.Text = "";
                lbl_err.Text = " You are not allowed to withdraw in this plan year. Please enter lower number ";
                return;
            }

            if (txtwPlanyear3.Text == "0")
            {
                txtwPlanyear3.Text = "";
            }
            if (txtwPlanyear2.Text != "")
            {
                if (Convert.ToInt32(txtwPlanyear2.Text) > 0)
                {
                    txtwDate2.Text = DateTime.Today.AddYears(Convert.ToInt32(txtwPlanyear2.Text) - 1).ToString("dd/MMM/yyyy");
                }
                else
                {
                    txtwDate2.Text = "";
                }

            }
            if (txtwPlanyear2.Text == "")
            {
                txtwAmount2.Text = "";
            }

        }

        txtwAmount2.Focus();
        //if (txtwPlanyear2.Text != "")
        //{
            
        //        if (Convert.ToInt32(txtwPlanyear2.Text) > 0)
        //        {
        //            txtwDate2.Text = DateTime.Today.AddYears(Convert.ToInt32(txtwPlanyear2.Text) - 1).ToString("dd/MMM/yyyy");
        //        }


          

        //    if (txtwAmount2.Text == "")
        //    {
        //        if (tb_curr.Text == "AED")
        //        {

        //            txtwAmount2.Text = "3500";
                   

        //        }

        //        else if (tb_curr.Text == "USD")
        //        {

        //            txtwAmount2.Text = "1000";
                  

        //        }
        //    }

        //}
        //else
        //{
        //    txtwAmount2.Text = "";
        //    txtwPlanyear3.Text = "";
        //    txtwDate2.Text = "";
        //    txtwAmount3.Text = "";
        //    txtwDate3.Text = "";

        //    if ((txtwPlanyear2.Text == "0") || (txtwPlanyear2.Text == ""))
        //    {
               
        //        txtwPlanyear2.Text = "";
        //        txtwPlanyear3.Text = "";               
        //        txtwDate2.Text = "";
        //        txtwDate3.Text = "";             
        //        txtwAmount2.Text = "";
        //        txtwAmount3.Text = "";
        //    }
               
        //}



        //if (txtwPlanyear2.Text != "")
        //{

        //    try
        //    {
        //        if (Convert.ToInt32(txtwPlanyear2.Text) <= Convert.ToInt32(txtwPlanyear1.Text))
        //        {
        //            txtwPlanyear2.Text = "";
        //            txtwDate2.Text = "";
        //            txtwAmount2.Text = "";
        //            return;
        //        }

        //    }
        //    catch
        //    {
        //        txtwPlanyear2.Text = "";
        //        txtwDate2.Text = "";
        //        txtwAmount2.Text = "";
        //        return;
        //    }

        //    if (Convert.ToInt32(txtwPlanyear2.Text) <= 4)
        //    {

        //        txtwPlanyear2.Text = "";
        //        txtwAmount2.Text = "";
        //        txtwDate2.Text = "";
        //        txtwPlanyear3.Text = "";
        //        txtwAmount3.Text = "";
        //        txtwDate3.Text = "";
        //        return;
        //    }


        //    if (string.IsNullOrEmpty(txtwPlanyear3.Text))
        //    {
        //        txtwPlanyear3.Text = "0";
        //    }
        //    if (((Convert.ToInt32(txtwPlanyear2.Text) >= Convert.ToInt32(txtwPlanyear3.Text)) && (Convert.ToInt32(txtwPlanyear3.Text) > 0)))
        //    {

        //        txtwPlanyear2.Text = "";
        //        txtwAmount2.Text = "";
        //        txtwDate2.Text = "";
        //        txtwPlanyear3.Text = "";
        //        txtwAmount3.Text = "";
        //        txtwDate3.Text = "";
        //                      lblerror.Text = "Please enter Plan Years in ascending order";
        //        lblerror.Visible = true;
        //        return;
        //    }


        //    if ((chk_rw.Checked == true) && (Convert.ToInt32(txtwPlanyear2.Text) > 0) && (Convert.ToInt32(txtregWNo.Text) > 0) && (Convert.ToInt32(txtRegWYear.Text) > 0))
        //    {

        //        if (Convert.ToInt32(txtwPlanyear2.Text) == Convert.ToInt32(txtRegWYear.Text))
        //        {
        //            txtwPlanyear2.Text = "";
        //            txtwPlanyear2.Focus();

        //            if (txtwPlanyear3.Text == "0")
        //            {
        //                txtwPlanyear3.Text = "";
        //            }
                   
        //            lblerror.Text = "Regular withdrawal and Partial withdrawal can not overlap";
        //            lblerror.Visible = true;
        //            txtwDate2.Text = "";
        //            return;
        //        }
        //        if (Convert.ToInt32(l_frequency2.SelectedValue) == 1)
        //        {
        //            int j = 0;
        //            for (int q = 1; q <= Convert.ToInt32(txtregWNo.Text); q++)
        //            {
        //                j = q - 1;
        //                if (Convert.ToInt32(txtRegWYear.Text) + j == Convert.ToInt32(txtwPlanyear2.Text))
        //                {
        //                    txtwPlanyear2.Text = "";
        //                    txtwPlanyear2.Focus();

        //                    if (txtwPlanyear3.Text == "0")
        //                    {
        //                        txtwPlanyear3.Text = "";
        //                    }
                           
        //                    lblerror.Text = "Regular withdrawal and Partial withdrawal can not overlap";
        //                    lblerror.Visible = true;
                            
        //                    txtwDate2.Text = "";
        //                    return;

        //                }
        //            }
        //        }
        //        else if (Convert.ToInt32(l_frequency2.SelectedValue) == 12)
        //        {

        //            for (int i = 1; i <= Convert.ToInt32(txtregWNo.Text); i++)
        //            {
        //                double m = (double)Math.Truncate((double)i / 12);
        //                if ((double.Parse(txtregWNo.Text) % 12) == 0)
        //                {
        //                    m = m - 1;
        //                }
        //                if (m >= 1)
        //                {
        //                    if (Convert.ToInt32(txtRegWYear.Text) + m == Convert.ToInt32(txtwPlanyear2.Text))
        //                    {
        //                        txtwPlanyear2.Text = "";
        //                        txtwPlanyear2.Focus();
        //                    }

        //                }

        //            }

        //        }

        //        else if (Convert.ToInt32(l_frequency2.SelectedValue) == 2)
        //        {
        //            for (int i = 1; i <= Convert.ToInt32(txtregWNo.Text); i++)
        //            {
        //                double m = (double)Math.Truncate((double)i / 2);
        //                if ((double.Parse(txtregWNo.Text) % 2) == 0)
        //                {
        //                    m = m - 1;
        //                }
        //                if (m >= 1)
        //                {
        //                    if (Convert.ToInt32(txtRegWYear.Text) + m == Convert.ToInt32(txtwPlanyear2.Text))
        //                    {
        //                        txtwPlanyear2.Text = "";
        //                        txtwPlanyear2.Focus();
        //                    }

        //                }

        //            }

        //        }
        //        else if (Convert.ToInt32(l_frequency2.SelectedValue) == 4)
        //        {
        //            for (int i = 1; i <= Convert.ToInt32(txtregWNo.Text); i++)
        //            {
        //                double m = (double)Math.Truncate((double)i / 4);
        //                if ((double.Parse(txtregWNo.Text) % 4) == 0)
        //                {
        //                    m = m - 1;
        //                }
        //                if (m >= 1)
        //                {
        //                    if (Convert.ToInt32(txtRegWYear.Text) + m == Convert.ToInt32(txtwPlanyear2.Text))
        //                    {
        //                        txtwPlanyear2.Text = "";
        //                        txtwPlanyear2.Focus();
        //                    }

        //                }

        //            }

        //        }


        //    }

        //    if ((Convert.ToInt32(txtwPlanyear2.Text)) > (95 - Convert.ToInt32(lblage.Text)))
        //    {
        //        txtwPlanyear2.Text = "";
        //        txtwPlanyear2.Focus();
        //        txtwDate2.Text = "";
        //                    lblerror.Text = " You are not allowed to withdraw in this plan year. Please enter lower number ";
        //        lblerror.Visible = true; 
        //        return;
        //    }




        //    if (txtwPlanyear3.Text == "0")
        //    {
        //        txtwPlanyear3.Text = "";
        //    }
            
        //}

        //txtwAmount2.Focus();


    }
    protected void txtwPlanyear3_TextChanged(object sender, EventArgs e)
    {
        //if (txtwPlanyear3.Text != "")
        //{
        //     if (Convert.ToInt32(txtwPlanyear3.Text) > 0)
        //        {
        //            txtwDate3.Text = DateTime.Today.AddYears(Convert.ToInt32(txtwPlanyear3.Text) - 1).ToString("dd/MMM/yyyy");
        //        }



        //    if (txtwAmount3.Text == "")
        //    {
        //        if (tb_curr.Text == "AED")
        //        {

        //            txtwAmount3.Text = "3500";
                   

        //        }

        //        else if (tb_curr.Text == "USD")
        //        {

        //            txtwAmount3.Text = "1000";
                  

        //        }
        //    }

        //}
        //else
        //{
        //    txtwAmount3.Text = "";
        //    txtwDate3.Text = "";
        //    txtwPlanyear3.Text = "";

            

        //}


        //if (txtwPlanyear3.Text != "")
        //{
        //    try
        //    {
        //        if (Convert.ToInt32(txtwPlanyear3.Text) <= Convert.ToInt32(txtwPlanyear2.Text))
        //        {
        //            txtwPlanyear3.Text = "";
        //            txtwDate3.Text = "";
        //            txtwAmount3.Text = "";
        //            return;
        //        }
        //    }
        //    catch
        //    {
        //        txtwPlanyear3.Text = "";
        //        txtwDate3.Text = "";
        //        txtwAmount3.Text = "";
        //        return;
        //    }

        //    if (Convert.ToInt32(txtwPlanyear3.Text) <= 5)
        //    {


        //        txtwPlanyear3.Text = "";
        //        txtwAmount3.Text = "";
        //        txtwDate3.Text = "";
        //        return;
        //    }


        //    if (string.IsNullOrEmpty(txtwPlanyear3.Text))
        //    {
        //        txtwPlanyear3.Text = "0";
        //    }
        //    if ((Convert.ToInt32(txtwPlanyear3.Text) <= Convert.ToInt32(txtwPlanyear2.Text)) || (Convert.ToInt32(txtwPlanyear3.Text) <= Convert.ToInt32(txtwPlanyear1.Text)))
        //    {
        //        txtwPlanyear3.Text = "";
        //        txtwAmount3.Text = "";
        //        txtwDate3.Text = "";
        //             lblerror.Text = "Please enter Plan Years in ascending order";
        //        lblerror.Visible = true;
        //        return;
        //    }


        //    if ((chk_rw.Checked == true) && (Convert.ToInt32(txtwPlanyear3.Text) > 0) && (Convert.ToInt32(txtregWNo.Text) > 0) && (Convert.ToInt32(txtRegWYear.Text) > 0))
        //    {

        //        if (Convert.ToInt32(txtwPlanyear3.Text) == Convert.ToInt32(txtRegWYear.Text))
        //        {
        //            txtwPlanyear3.Text = "";
        //            txtwPlanyear3.Focus();
        //                               lblerror.Text = "Regular withdrawal and Partial withdrawal can not overlap";
        //            lblerror.Visible = true;
        //            txtwDate3.Text = "";
        //            return;
        //        }
        //        if (Convert.ToInt32(l_frequency2.SelectedValue) == 1)
        //        {
        //            int j = 0;
        //            for (int q = 1; q <= Convert.ToInt32(txtregWNo.Text); q++)
        //            {
        //                j = q - 1;
        //                if (Convert.ToInt32(txtRegWYear.Text) + j == Convert.ToInt32(txtwPlanyear3.Text))
        //                {
        //                    txtwPlanyear3.Text = "";
        //                    txtwPlanyear3.Focus();
        //                    lblerror.Text = "Regular withdrawal and Partial withdrawal can not overlap";
        //                    lblerror.Visible = true;                          
                            
        //                    txtwDate3.Text = "";
        //                    return;

        //                }
        //            }
        //        }
        //        else if (Convert.ToInt32(l_frequency2.SelectedValue) == 12)
        //        {

        //            for (int i = 1; i <= Convert.ToInt32(txtregWNo.Text); i++)
        //            {
        //                double m = (double)Math.Truncate((double)i / 12);
        //                if ((double.Parse(txtregWNo.Text) % 12) == 0)
        //                {
        //                    m = m - 1;
        //                }
        //                if (m >= 1)
        //                {
        //                    if (Convert.ToInt32(txtRegWYear.Text) + m == Convert.ToInt32(txtwPlanyear3.Text))
        //                    {
        //                        txtwPlanyear3.Text = "";
        //                        txtwPlanyear3.Focus();
        //                    }

        //                }

        //            }

        //        }

        //        else if (Convert.ToInt32(l_frequency2.SelectedValue) == 2)
        //        {
        //            for (int i = 1; i <= Convert.ToInt32(txtregWNo.Text); i++)
        //            {
        //                double m = (double)Math.Truncate((double)i / 2);
        //                if ((double.Parse(txtregWNo.Text) % 2) == 0)
        //                {
        //                    m = m - 1;
        //                }
        //                if (m >= 1)
        //                {
        //                    if (Convert.ToInt32(txtRegWYear.Text) + m == Convert.ToInt32(txtwPlanyear3.Text))
        //                    {
        //                        txtwPlanyear3.Text = "";
        //                        txtwPlanyear3.Focus();
        //                    }

        //                }

        //            }

        //        }
        //        else if (Convert.ToInt32(l_frequency2.SelectedValue) == 4)
        //        {
        //            for (int i = 1; i <= Convert.ToInt32(txtregWNo.Text); i++)
        //            {
        //                double m = (double)Math.Truncate((double)i / 4);
        //                if ((double.Parse(txtregWNo.Text) % 4) == 0)
        //                {
        //                    m = m - 1;
        //                }
        //                if (m >= 1)
        //                {
        //                    if (Convert.ToInt32(txtRegWYear.Text) + m == Convert.ToInt32(txtwPlanyear3.Text))
        //                    {
        //                        txtwPlanyear3.Text = "";
        //                        txtwPlanyear3.Focus();
        //                    }

        //                }

        //            }

        //        }


        //    }

        //    if ((Convert.ToInt32(txtwPlanyear3.Text)) > (95 - Convert.ToInt32(lblage.Text)))
        //    {
        //        txtwPlanyear3.Text = "";
        //        txtwPlanyear3.Focus();
        //        txtwDate3.Text = "";
        //                      lblerror.Text = "You are not allowed to withdraw in this plan year. Please enter lower number ";
        //        lblerror.Visible = true;
        //        return;
        //    }





        //    if (txtwPlanyear3.Text != "")
        //    {
        //        if (Convert.ToInt32(txtwPlanyear3.Text) > 0)
        //        {
        //            txtwDate3.Text = DateTime.Today.AddYears(Convert.ToInt32(txtwPlanyear3.Text) - 1).ToString("dd/MMM/yyyy");
        //        }
        //        else
        //        {
        //            txtwDate3.Text = "";
        //        }

        //    }
        //}
        try
        {

            if (txtwPlanyear3.Text != "")
            {
                try
                {
                    if (Convert.ToInt32(txtwPlanyear3.Text) <= Convert.ToInt32(txtwPlanyear2.Text))
                    {
                        txtwPlanyear3.Text = "";
                        txtwDate3.Text = "";
                        txtwAmount3.Text = "";
                        return;
                    }
                }
                catch
                {
                    txtwPlanyear3.Text = "";
                    txtwDate3.Text = "";
                    txtwAmount3.Text = "";
                    return;
                }

                if (Convert.ToInt32(txtwPlanyear3.Text) <= 5)
                {
                    txtwPlanyear3.Text = "";
                    txtwAmount3.Text = "";
                    txtwDate3.Text = "";
                    return;
                }


                if (string.IsNullOrEmpty(txtwPlanyear3.Text))
                {
                    txtwPlanyear3.Text = "0";
                }
                if ((Convert.ToInt32(txtwPlanyear3.Text) <= Convert.ToInt32(txtwPlanyear2.Text)) || (Convert.ToInt32(txtwPlanyear3.Text) <= Convert.ToInt32(txtwPlanyear1.Text)))
                {
                    txtwPlanyear3.Text = "";
                    txtwAmount3.Text = "";
                    txtwDate3.Text = "";
                    lbl_err.Text = "Please enter Plan Years in ascending order";
                    return;
                }


                if ((chk_rw.Checked == true) && (Convert.ToInt32(txtwPlanyear3.Text) > 0) && (Convert.ToInt32(txtregWNo.Text) > 0) && (Convert.ToInt32(txtRegWYear.Text) > 0))
                {

                    if (Convert.ToInt32(txtwPlanyear3.Text) == Convert.ToInt32(txtRegWYear.Text))
                    {
                        txtwPlanyear3.Text = "";
                        txtwPlanyear3.Focus();
                        lbl_err.Text = "Regular withdrawal and Partial withdrawal can not overlap";
                        txtwDate3.Text = "";
                        return;
                    }
                    if (Convert.ToInt32(l_frequency2.SelectedValue) == 1)
                    {
                        int j = 0;
                        for (int q = 1; q <= Convert.ToInt32(txtregWNo.Text); q++)
                        {
                            j = q - 1;
                            if (Convert.ToInt32(txtRegWYear.Text) + j == Convert.ToInt32(txtwPlanyear3.Text))
                            {
                                txtwPlanyear3.Text = "";
                                txtwPlanyear3.Focus();

                                lbl_err.Text = "Regular withdrawal and Partial withdrawal can not overlap";
                                txtwDate3.Text = "";
                                return;

                            }
                        }
                    }
                    else if (Convert.ToInt32(l_frequency2.SelectedValue) == 12)
                    {

                        for (int i = 1; i <= Convert.ToInt32(txtregWNo.Text); i++)
                        {
                            double m = (double)Math.Truncate((double)i / 12);
                            if ((double.Parse(txtregWNo.Text) % 12) == 0)
                            {
                                m = m - 1;
                            }
                            if (m >= 1)
                            {
                                if (Convert.ToInt32(txtRegWYear.Text) + m == Convert.ToInt32(txtwPlanyear3.Text))
                                {
                                    txtwPlanyear3.Text = "";
                                    txtwPlanyear3.Focus();
                                }

                            }

                        }

                    }

                    else if (Convert.ToInt32(l_frequency2.SelectedValue) == 2)
                    {
                        for (int i = 1; i <= Convert.ToInt32(txtregWNo.Text); i++)
                        {
                            double m = (double)Math.Truncate((double)i / 2);
                            if ((double.Parse(txtregWNo.Text) % 2) == 0)
                            {
                                m = m - 1;
                            }
                            if (m >= 1)
                            {
                                if (Convert.ToInt32(txtRegWYear.Text) + m == Convert.ToInt32(txtwPlanyear3.Text))
                                {
                                    txtwPlanyear3.Text = "";
                                    txtwPlanyear3.Focus();
                                }

                            }

                        }

                    }
                    else if (Convert.ToInt32(l_frequency2.SelectedValue) == 4)
                    {
                        for (int i = 1; i <= Convert.ToInt32(txtregWNo.Text); i++)
                        {
                            double m = (double)Math.Truncate((double)i / 4);
                            if ((double.Parse(txtregWNo.Text) % 4) == 0)
                            {
                                m = m - 1;
                            }
                            if (m >= 1)
                            {
                                if (Convert.ToInt32(txtRegWYear.Text) + m == Convert.ToInt32(txtwPlanyear3.Text))
                                {
                                    txtwPlanyear3.Text = "";
                                    txtwPlanyear3.Focus();
                                }

                            }

                        }

                    }
                }

                if ((Convert.ToInt32(txtwPlanyear3.Text)) > (95 - Convert.ToInt32(lblage.Text)))
                {
                    txtwPlanyear3.Text = "";
                    txtwPlanyear3.Focus();
                    txtwDate3.Text = "";
                    lbl_err.Text = " You are not allowed to withdraw in this plan year. Please enter lower number ";
                    return;
                }

                if (txtwPlanyear3.Text != "")
                {
                    if (Convert.ToInt32(txtwPlanyear3.Text) > 0)
                    {
                        txtwDate3.Text = DateTime.Today.AddYears(Convert.ToInt32(txtwPlanyear3.Text) - 1).ToString("dd/MMM/yyyy");
                    }
                    else
                    {
                        txtwDate3.Text = "";
                    }

                }
            }
            txtwAmount3.Focus();
        }
        catch
        {

        }

        try
        {
            if (txtwPlanyear3.Text != "")
            {
                txtwAmount3.Focus();

            }
            else
            {
                txtwAmount3.Text = "";
                txtwDate3.Text = "";

            }
        }
        catch
        {

        }
        txtwAmount3.Focus();




    }
    protected void txtwAmount3_TextChanged(object sender, EventArgs e)
    {
        //if (txtwAmount3.Text != "")
        //{
        //    try
        //    {
        //        if (Convert.ToInt32(txtwAmount3.Text) <= 0)
        //        {


        //            txtwPlanyear3.Text = "";
        //            txtwAmount3.Text = "";
        //            txtwDate3.Text = "";
        //            return;
        //        }

        //        if (Convert.ToInt32(txtwAmount3.Text) > 0)
        //        {
        //            if (tb_curr.Text == "AED")
        //            {
        //                if (Convert.ToInt32(txtwAmount3.Text) < 3500)
        //                {
        //                    lblerror.Text = "Please increase partial withdrawal amount";
        //                    lblerror.Visible = true;
        //                    txtwAmount3.Focus();
        //                    txtwAmount3.Text = "3500";
        //                    return;
        //                }

        //            }

        //            else if (tb_curr.Text == "USD")
        //            {
        //                if (Convert.ToInt32(txtwAmount3.Text) < 1000)
        //                {
        //                    lblerror.Text = "Please increase partial withdrawal amount";
        //                    lblerror.Visible = true;
        //                    txtwAmount3.Focus();
        //                    txtwAmount3.Text = "1000";
        //                    return;
        //                }
        //            }
        //        }

        //    }
        //    catch
        //    {
        //    }



        //}

        try
        {

            if (txtwAmount3.Text != "")
            {


                if (txtwPlanyear3.Text != "")
                {
                }
                else
                {
                    lbl_err.Text = "Partial withdrawal Year cannot be Blank!";
                    txtwAmount3.Text = "";
                    txtwPlanyear3.Focus();
                }

                try
                {


                    if (Convert.ToInt32(txtwAmount3.Text) > 0)
                    {
                        if (tb_curr.Text == "AED")
                        {
                            if (Convert.ToInt32(txtwAmount3.Text) < 3500)
                            {
                                lbl_err.Text = "Minimum partial withdrawal amount is 3500 AED or 5 % of fund value";
                                txtwAmount3.Text = "3500";
                                txtwAmount3.Focus();
                                return;
                            }

                        }

                        else if (tb_curr.Text == "USD")
                        {
                            if (Convert.ToInt32(txtwAmount3.Text) < 1000)
                            {
                                lbl_err.Text = "Minimum partial withdrawal amount is 1000 USD or 5 % of fund value";
                                txtwAmount3.Text = "1000";
                                txtwAmount3.Focus();
                                return;
                            }
                        }
                    }

                }
                catch
                {
                }



            }

            else
            {


                txtwPlanyear3.Text = "";
                txtwAmount3.Text = "";
                txtwDate3.Text = "";
                return;

            }
        }
        catch
        {

        }
        txtwAmount3.Text = Convert.ToDouble(Convert.ToDouble(txtwAmount3.Text.Replace(",", string.Empty))).ToString("#,##0");
    }
    protected void btn_recall_Click(object sender, EventArgs e)
    {

    }
    protected void btn_sav_Click(object sender, EventArgs e)
    {

    }
   // protected void btncal_Click(object sender, EventArgs e)
   // {
   //       lblerror.Visible = false;
   //         lblerror.Text = "";
   //           int Nation_discount=0, Nation_discount2=0;
   //     int joint_life=0;
   //     string plan_code="" ;
   //         double v_sa=0;
   //     int v_age=0;
   //         int v_gender=0;
   //             int v_smoker=0;
   //                 int v_trms=0;
   //                      string v_curr="";
   //                          int V_Freq=0;
   //                              int  growthRate=0;
   //                                  int Woc=0;
   //                                      int ci=0;
   //                                          int ptd=0;
   //                                              int hcb=0;
   //                                                  int adb=0;
        
   //     int atpd=0;
   //         int fib=0;
   //         int Woc2 = 0;
   //         int ci2 = 0;
   //         int ptd2 = 0;
   //         int hcb2 = 0;
   //         int adb2 = 0;

   //         int atpd2 = 0;
   //         int fib2 = 0;
   //             int Woc_type=0;
   //                 double ci_amt=0;
   //                     double ptd_amt=0;
   //                         double hcb_amt=0;
   //     double adb_amt=0;
   //         double atpd_amt=0;
   //             double fib_amt=0;
   //                 int fib_term=0;
   //                     double v_sa2=0;
   //                         int v_age2=0;
   //                             int v_gender2=0;
   //                                 int v_smoker2=0;
   //                                    double ci_amt2=0;
   //                                        double ptd_amt2=0;
   //                                            double hcb_amt2=0;
   //                                           double adb_amt2=0;
   //                                               double atpd_amt2=0;
   //                                                   double fib_amt2=0;
   //                                                       int fib_term2=0;

      

   //     string cconn = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + physicalPath3 + " ";
          
     

   //     DataSet dst_dt = new DataSet();
   //     try
   //     {
   //         OleDbConnection myconnection_4 = new OleDbConnection(sqlconn);
   //         OleDbCommand prod_mCmmd_4;
   //         string prod_sqry_4;
   //         if (myconnection_4.State == ConnectionState.Open)
   //         {
   //             myconnection_4.Close();
   //         }

   //         myconnection_4.Open();
   //         prod_sqry_4 = "";
   //         prod_sqry_4 = "update hyat set  lockdata=0 where ill_id=" + Convert.ToDouble(lblplanid.Text) + "";
   //         prod_mCmmd_4 = new OleDbCommand(prod_sqry_4, myconnection_4);
   //         prod_mCmmd_4.ExecuteNonQuery();
   //         myconnection_4.Close();
   //         prod_mCmmd_4.Cancel();

       
            
   //         if (myconnection_4.State == ConnectionState.Open)
   //         {
   //             myconnection_4.Close();
   //         }

   //         myconnection_4.Open();
   //         prod_sqry_4 = "";
   //         prod_sqry_4 = "Select * from  hyat where ill_id=" + Convert.ToDouble(lblplanid.Text) + " and lockdata=0 ";
   //         OleDbDataAdapter oledbAdapter = new OleDbDataAdapter(prod_sqry_4, myconnection_4);
   //                 oledbAdapter.Fill(dst_dt);
   //                 oledbAdapter.Dispose();
   //                // myconnection_4.Dispose();
   //                 myconnection_4.Close();

   //     }
   //     catch
   //     {

   //     }



   //     try
   //     {

   //         if (dst_dt.Tables[0].Rows.Count >0 )
   //         {

   //         }
   //         else
   //         {
   //             ClientScript.RegisterStartupScript(Page.GetType(), "myalert", "alert('  Please Process the new values before generating the Illustration  ');", true);

   //         }

   //     }
   //     catch
   //     {
   //         lblerror.Visible = true;
   //         lblerror.Text = "Error Occurred";
   //     }

      


   //     try
   //     {
   //         if (dst_dt.Tables[0].Rows.Count > 0)
   //         {
   //             joint_life = Convert.ToInt32(dst_dt.Tables[0].Rows[0]["joint_life"]);


   //             if (joint_life == 1)
   //             {
   //                 v_gender2 = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["gender2"]);
   //                 v_age2 = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["age2"]);

   //                 v_smoker2 = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["Smoker2"]);

   //                 v_sa2 = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["sa2"]);





   //                 if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["ptd2"]) == 1)
   //                 {
   //                     ptd2 = 1;
   //                     ptd_amt2 = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["v_ptd_sa2"]);
   //                 }
   //                 else
   //                 {
   //                     ptd2 = 0;
   //                     ptd_amt = 0;
   //                 }

   //                 if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["ci2"]) == 1)
   //                 {
   //                     ci2 = 1;
   //                     ci_amt2 = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["v_ci_sa2"]);
   //                 }
   //                 else
   //                 {
   //                     ci2 = 0;
   //                     ci_amt2 = 0;
   //                 }

   //                 if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["hcb2"]) == 1)
   //                 {
   //                     hcb2 = 1;
   //                     hcb_amt2 = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["v_hcb_sa2"]);
   //                 }
   //                 else
   //                 {
   //                     hcb2 = 0;
   //                     hcb_amt2 = 0;
   //                 }

   //                 if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["fib2"]) == 1)
   //                 {
   //                     fib2 = 1;
   //                     fib_amt2 = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["v_fib_cont2"]);
   //                     fib_term2 = Convert.ToInt32(dst_dt.Tables[0].Rows[0]["v_fib_trm2"]);
   //                 }
   //                 else
   //                 {
   //                     fib2 = 0;
   //                     fib_amt2 = 0;
   //                     fib_term2 = 0;
   //                 }
   //                 if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["adb2"]) == 1)
   //                 {
   //                     adb2 = 1;
   //                     adb_amt2 = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["v_adb_sa2"]);

   //                 }
   //                 else
   //                 {
   //                     adb2 = 0;
   //                     adb_amt2 = 0;
   //                 }

   //                 if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["ad2"]) == 1)
   //                 {
   //                     atpd2 = 1;
   //                     atpd_amt2 = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["v_ad_sa2"]);

   //                 }
   //                 else
   //                 {
   //                     atpd2 = 0;
   //                     atpd_amt2 = 0;
   //                 }


   //                 if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["woc_e2"]) == 1)
   //                 {
   //                     Woc2 = 1;


   //                 }
   //                 else
   //                 {
   //                     Woc2 = 0;

   //                 }


   //                 try
   //                 {


   //                     OleDbConnection myconnection = new OleDbConnection(cconn);
   //                     string prod_query = "";

   //                     OleDbCommand prod_mCmmd;
   //                     OleDbDataReader prod_dr;
   //                     myconnection.Open();
   //                     prod_query = "select rate_disc from Nationality where nationality_nm ='" + Convert.ToString(lblnationality2.Text) + "' ";
   //                     prod_mCmmd = new System.Data.OleDb.OleDbCommand(prod_query, myconnection);

   //                     prod_dr = prod_mCmmd.ExecuteReader();
   //                     prod_dr.Read();
   //                     Nation_discount2 = 0;
   //                     Nation_discount2 = Convert.ToInt16(prod_dr[0]);
   //                     myconnection.Close();
   //                     prod_mCmmd.Cancel();
   //                 }
   //                 catch
   //                 {

   //                 }


   //             }





   //             v_age = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["age"]);

   //             growthRate = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["Grw"]);

   //             v_trms = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["term"]);

   //             v_sa = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["sa"]);
   //             v_gender = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["gender"]);



   //             v_curr = Convert.ToString(dst_dt.Tables[0].Rows[0]["V_Currency"]);
   //             v_smoker = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["Smoker"]);
   //             V_Freq = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["frequency"]);


   //             if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["ptd"]) == 1)
   //             {
   //                 ptd = 1;
   //                 ptd_amt = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["v_ptd_sa"]);
   //             }
   //             else
   //             {
   //                 ptd = 0;
   //                 ptd_amt = 0;
   //             }

   //             if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["ci"]) == 1)
   //             {
   //                 ci = 1;
   //                 ci_amt = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["v_ci_sa"]);
   //             }
   //             else
   //             {
   //                 ci = 0;
   //                 ci_amt = 0;
   //             }

   //             if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["hcb"]) == 1)
   //             {
   //                 hcb = 1;
   //                 hcb_amt = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["v_hcb_sa"]);
   //             }
   //             else
   //             {
   //                 hcb = 0;
   //                 hcb_amt = 0;
   //             }

   //             if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["fib"]) == 1)
   //             {
   //                 fib = 1;
   //                 fib_amt = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["v_fib_cont"]);
   //                 fib_term = Convert.ToInt32(dst_dt.Tables[0].Rows[0]["v_fib_trm"]);
   //             }
   //             else
   //             {
   //                 fib = 0;
   //                 fib_amt = 0;
   //                 fib_term = 0;
   //             }
   //             if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["adb"]) == 1)
   //             {
   //                 adb = 1;
   //                 adb_amt = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["v_adb_sa"]);

   //             }
   //             else
   //             {
   //                 adb = 0;
   //                 adb_amt = 0;
   //             }

   //             if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["ad"]) == 1)
   //             {
   //                 atpd = 1;
   //                 atpd_amt = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["v_ad_sa"]);

   //             }
   //             else
   //             {
   //                 atpd = 0;
   //                 atpd_amt = 0;
   //             }


   //             if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["woc_e"]) == 1)
   //             {
   //                 Woc = 1;


   //             }
   //             else
   //             {
   //                 Woc = 0;

   //             }



   //             plan_code = Convert.ToString(dst_dt.Tables[0].Rows[0]["plan_code"]);

   //         }
   //         }
   //      catch
   //         {
   //         }
        
   //if ((csv_amt.Text != "") && (csv_yr.Text != ""))
   //     {

   //         if (joint_life == 1)
   //         {
   //             if (v_age2 > v_age)
   //             {
   //                 if (Convert.ToInt32(csv_yr.Text) > (v_age + (100 - v_age2)))
   //                     lblerror.Text = "Input the age between " + Convert.ToString(20 + v_age) + "  and " + (v_age + (100 - v_age2)) + " ";
   //                 csv_yr.Text = Convert.ToString(v_age + (100 - v_age2));
   //                 csv_yr.Focus();
   //                 return;

   //             }
   //             else if (Convert.ToInt32(csv_yr.Text) < (v_age + 20))
   //             {
   //                  lblerror.Text = "Input the age between " + Convert.ToString(20 + v_age) + "  and " + (v_age + (100 - v_age2)) + " ";
   //                 csv_yr.Text = Convert.ToString(v_age + 20);
   //                 csv_yr.Focus();
   //             }

   //         }

   //         else
   //         {

   //             if (Convert.ToInt32(csv_yr.Text) < (v_age + 20))
   //             {
   //                 lblerror.Text = "Input the age between " + (20 + v_age) + " and 100";
   //                 csv_yr.Text = Convert.ToString(v_age + 20);
   //                 csv_yr.Focus();
   //             }
   //             else if (Convert.ToInt32(csv_yr.Text) > 100)
   //             {
   //             lblerror.Text = "Input the age between " + (20 + v_age) + " and 100";
   //                 lblerror.Visible = true;
   //                 csv_yr.Text = Convert.ToString(v_age + 20);
   //                 csv_yr.Focus();
   //             }


   //         }
   //     }





   //     //Hyatcalc Hyat_cal = new Hyatcalc();
   //Hyatcalc Hyat_cal = new Hyatcalc();
   //     dg_fund20.DataSource = null;
   //     dg_fund20.DataBind();
   //     dg_age.DataSource = null;
   //     dg_age.DataBind();
   //     int pw;
   //     int pw1, pw2, pw3;
   //     double withdrawal1, withdrawal2, withdrawal3;
   //     int rw;
   //     int regYear;
   //     int regwNo;
   //     double regwAmt;
   //     int freq;
   //     pw = 0;
   //     pw1 = 0;
   //     pw2 = 0;
   //     pw3 = 0;
   //     withdrawal1 = 0;
   //     withdrawal2 = 0;
   //     withdrawal3 = 0;

   //     if (chk_pw.Checked == true)
   //     {
   //         pw = 1;

   //         if (txtwPlanyear1.Text.Trim() == "")
   //         {
    
   //             lbl_err.Text = "Partial withdrawal Year cannot be Blank!";
   //             lbl_err.Visible = true;
   //               txtwPlanyear1.Focus();
   //             return;
   //         }
   //         if (txtwAmount1.Text.Trim() == "")
   //         {
   //             lbl_err.Text = "Partial withdrawal Amount cannot be Blank!";
   //             lbl_err.Visible = true;
   //             txtwAmount1.Focus();
   //             return;
   //         }

   //         if (txtwPlanyear1.Text.Trim() != "")
   //         {
                
   //             pw1 = Convert.ToInt32(txtwPlanyear1.Text);
                
   //             withdrawal1 = Convert.ToDouble(txtwAmount1.Text);
   //         }

   //         if (txtwPlanyear2.Text.Trim() != "")
   //         {
   //             if (txtwAmount2.Text.Trim() == "")
   //             {
   //                 lbl_err.Text = "Partial withdrawal Amount cannot be Blank!";
   //                 lbl_err.Visible = true;
   //                 txtwAmount2.Focus();
   //                 return;
   //             }
   //             pw2 = Convert.ToInt32(txtwPlanyear2.Text);
   //             withdrawal2 = Convert.ToDouble(txtwAmount2.Text);
   //         }

   //         if (txtwPlanyear3.Text.Trim() != "")
   //         {
   //             if (txtwAmount3.Text.Trim() == "")
   //             {
   //                 lbl_err.Text = "Partial withdrawal Amount cannot be Blank!";
   //                 lbl_err.Visible = true;
   //                 txtwAmount3.Focus();
   //                 return;
   //             }
   //             pw3 = Convert.ToInt32(txtwPlanyear3.Text);
   //             withdrawal3 = Convert.ToDouble(txtwAmount3.Text);
   //         }

   //     }
   //     else
   //     {
   //         pw = 0;
   //         pw1 = 0;
   //         pw2 = 0;
   //         pw3 = 0;
   //         withdrawal1 = 0;
   //         withdrawal2 = 0;
   //         withdrawal3 = 0;
   //     }


   //     rw = 0;
   //     freq = 0;
   //     regwAmt = 0;
   //     regwNo = 0;
   //     regYear = 0;

   //     if (chk_rw.Checked == true)
   //     {

   //         if (txtRegWYear.Text.Trim() == "")
   //         {
   //             lbl_err.Text = "Starting Year of Regular withdrawal cannot be Blank!";
   //             lbl_err.Visible = true;
   //             txtRegWYear.SelectedIndex = 0;
   //             txtRegWYear.Focus();
   //             return;
   //         }

   //         if (Convert.ToInt32(l_frequency2.SelectedValue) == 0)
   //         {
   //             lbl_err.Text = "Frequency of Regular withdrawal cannot be Blank!";
   //          lbl_err.Visible = true;
   //             l_frequency2.SelectedIndex = 0;
   //             return;
   //         }

   //         if (txtRegwAmount.Text.Trim() == "")
   //         {
   //             lbl_err.Text = "Regular withdrawal amount cannot be Blank!";
   //             lbl_err.Visible = true;
   //             txtRegwAmount.Focus();
   //             return;
   //         }


   //         rw = 1;
   //         regwAmt = Convert.ToDouble(txtRegwAmount.Text);
   //         regwNo = Convert.ToInt32(txtregWNo.Text);
   //         regYear = Convert.ToInt32(txtRegWYear.Text);
   //         freq = Convert.ToInt32(l_frequency2.SelectedValue);
   //     }
   //     else
   //     {
   //         rw = 0;
   //         freq = 0;
   //         regwAmt = 0;
   //         regwNo = 0;
   //         regYear = 0;
   //     }
   //     if ((Woc2 == 1) && (Woc == 1))
   //     {
   //         Woc_type = 2;
   //     }
   //     else if ((Woc2 == 1))
   //     {
   //         Woc = 1;
   //         Woc_type = 1;
   //     }
   //     else if ((Woc == 1))
   //     {
   //         Woc_type = 0;
   //     }
   //     else
   //     {
   //         Woc = 0;
   //     }
   //     Boolean non_resident = false;

   //     if (Session["bln_Non_Resident"] == "1")
   //     {
   //         non_resident = true;
   //         Nation_discount = 0;
   //     }
   //     else
   //     {
   //         non_resident = false;
   //     }

   //     double p_load = 0;
   //     double pptd_load = 0;

   //     if ((Convert.ToString(Session["Resident"]).ToUpper() == "INDIA") || (Convert.ToString(Session["Resident"]).ToUpper() == "PAKISTAN"))
   //     {
   //         p_load = 55;

   //         if (ptd_amt > 0)
   //         {
   //             pptd_load = 55;
   //         }

   //     }
   //     else
   //     {
   //         p_load = 0;
   //     }

   //     try
   //     {
   //         csv_prem.Text = Convert.ToString(Hyat_cal.cal_EncashmentSecure(plan_code, joint_life, Convert.ToDouble(tb_min.Text), v_curr, V_Freq, v_trms, v_age, v_age2, v_gender, v_gender2, v_smoker, v_smoker2, growthRate, v_sa, v_sa2, Nation_discount, Nation_discount2, pw, pw1, pw2, pw3, withdrawal1, withdrawal2, withdrawal3, rw, regYear, regwNo, regwAmt, freq, Woc, ci, ptd, hcb, adb, atpd, fib, Woc_type, ci_amt, ptd_amt, hcb_amt, adb_amt, atpd_amt, fib_amt, fib_term, ci_amt2, ptd_amt2, hcb_amt2, adb_amt2, atpd_amt2, fib_amt2, fib_term2, p_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, pptd_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, Convert.ToInt32(csv_yr.Text), Convert.ToDouble(csv_amt.Text), 1000, non_resident));
   //         csv_prem.Text = Convert.ToString(Hyat_cal.cal_EncashmentSecure(plan_code, joint_life, Convert.ToDouble(csv_prem.Text) - 1000, v_curr, V_Freq, v_trms, v_age, v_age2, v_gender, v_gender2, v_smoker, v_smoker2, growthRate, v_sa, v_sa2, Nation_discount, Nation_discount2, pw, pw1, pw2, pw3, withdrawal1, withdrawal2, withdrawal3, rw, regYear, regwNo, regwAmt, freq, Woc, ci, ptd, hcb, adb, atpd, fib, Woc_type, ci_amt, ptd_amt, hcb_amt, adb_amt, atpd_amt, fib_amt, fib_term, ci_amt2, ptd_amt2, hcb_amt2, adb_amt2, atpd_amt2, fib_amt2, fib_term2, p_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, pptd_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, Convert.ToInt32(csv_yr.Text), Convert.ToDouble(csv_amt.Text), 100, non_resident));
   //         csv_prem.Text = Convert.ToString(Hyat_cal.cal_EncashmentSecure(plan_code, joint_life, Convert.ToDouble(csv_prem.Text) - 100, v_curr, V_Freq, v_trms, v_age, v_age2, v_gender, v_gender2, v_smoker, v_smoker2, growthRate, v_sa, v_sa2, Nation_discount, Nation_discount2, pw, pw1, pw2, pw3, withdrawal1, withdrawal2, withdrawal3, rw, regYear, regwNo, regwAmt, freq, Woc, ci, ptd, hcb, adb, atpd, fib, Woc_type, ci_amt, ptd_amt, hcb_amt, adb_amt, atpd_amt, fib_amt, fib_term, ci_amt2, ptd_amt2, hcb_amt2, adb_amt2, atpd_amt2, fib_amt2, fib_term2, p_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, pptd_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, Convert.ToInt32(csv_yr.Text), Convert.ToDouble(csv_amt.Text), 3, non_resident));
   //         my_contr.Text = csv_prem.Text;
   //   calc();
   //     }
   //     catch
   //     {

   //     }
   // }
    protected void btncalculate_Click(object sender, EventArgs e)
    {
          Label12.Text = "";
          Label12.Visible = false;
          lbl_err.Text = "";
          lbl_err.Visible = false;
          lblerror.Text = "";
          lblerror.Visible = false;
          OleDbConnection myconnection_4 = new OleDbConnection(sqlconn);
          OleDbCommand prod_mCmmd_4;
          string prod_sqry_4;
          if (myconnection_4.State == ConnectionState.Open)
          {
              myconnection_4.Close();
          }

          myconnection_4.Open();
          prod_sqry_4 = "";
          prod_sqry_4 = "update hyat set  contri=" + Convert.ToDouble(my_contr.Text.Replace(",", string.Empty)) + ",  lockdata=0 where ill_id=" + Convert.ToDouble(lblplanid.Text) + "";
          prod_mCmmd_4 = new OleDbCommand(prod_sqry_4, myconnection_4);
          prod_mCmmd_4.ExecuteNonQuery();
          myconnection_4.Close();
          prod_mCmmd_4.Cancel();
        
        calc();
        MultiView2.SetActiveView(View1);
        

       

     
        if (myconnection_4.State == ConnectionState.Open)
        {
            myconnection_4.Close();
        }


      if(Session["rw"] == "1" )
       
      {
            MultiView2.SetActiveView(View3);
     

            //myconnection_4.Open();
            //prod_sqry_4 = "";
            //prod_sqry_4 = "update hyat set  lockdata=0 where ill_id=" + Convert.ToDouble(lblplanid.Text) + "";
            //prod_mCmmd_4 = new OleDbCommand(prod_sqry_4, myconnection_4);
            //prod_mCmmd_4.ExecuteNonQuery();
            //myconnection_4.Close();
            //prod_mCmmd_4.Cancel();
            Session["rw"]=null ;

           }

      else if(Session["Pw"] == "1" ) 
      {
            MultiView2.SetActiveView(View2);
            //myconnection_4.Open();
            //prod_sqry_4 = "";
            //prod_sqry_4 = "update hyat set  lockdata=0 where ill_id=" + Convert.ToDouble(lblplanid.Text) + "";
            //prod_mCmmd_4 = new OleDbCommand(prod_sqry_4, myconnection_4);
            //prod_mCmmd_4.ExecuteNonQuery();
            //myconnection_4.Close();
            //prod_mCmmd_4.Cancel();
            Session["Pw"]=null ;

      }
       

       

   
    }
    protected void txtregWNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            int i = 0;
            double planyear1 = 0;
            double planyear2 = 0;
            double planyear3 = 0;
            if (String.IsNullOrEmpty(txtwPlanyear1.Text))
            {
                planyear1 = 0;
            }
            else
            {
                planyear1 = Convert.ToDouble(txtwPlanyear1.Text);
            }

            if (String.IsNullOrEmpty(txtwPlanyear2.Text))
            {
                planyear2 = 0;
            }
            else
            {
                planyear2 = Convert.ToDouble(txtwPlanyear2.Text);
            }

            if (String.IsNullOrEmpty(txtwPlanyear3.Text))
            {
                planyear3 = 0;
            }
            else
            {
                planyear3 = Convert.ToDouble(txtwPlanyear3.Text);
            }
            if (chk_pw.Checked == true)
            {

                if (Convert.ToInt32(l_frequency2.SelectedValue) == 1)
                {

               




                    for (i = 1; i < Convert.ToDouble(txtregWNo.Text); i++)
                    {
                        int j = 0;
                        j = i - 1;

                        if (Convert.ToDouble(txtRegWYear.Text) + j == planyear1)
                        {
                            txtregWNo.Text = "0";
                            Label12.Visible = true;
                         Label12.Text="Regular withdrawal and Partial withdrawal can not overlap";
                            return;
                        }
                        if (Convert.ToDouble(txtRegWYear.Text) + j == planyear2)
                        {
                            txtregWNo.Text = "0";
                            Label12.Visible = true;
                        Label12.Text="Regular withdrawal and Partial withdrawal can not overlap";
                            return;
                        }
                        if (Convert.ToDouble(txtRegWYear.Text) + j == planyear3)
                        {
                            txtregWNo.Text = "0";
                            Label12.Visible = true;
                           Label12.Text="Regular withdrawal and Partial withdrawal can not overlap";
                            return;
                        }

                    }
                    //}
                }
                else if (Convert.ToInt32(l_frequency2.SelectedValue) == 12)
                {
                    
                    for (i = 1; i < Convert.ToDouble(txtregWNo.Text); i++)
                    {
                        double m = Convert.ToDouble(Math.Floor((double)i / 12));

                        if (Convert.ToDouble(txtregWNo.Text) / 12 == 0)
                        {
                            m = m - 1;
                        }

                        if (m >= 1)
                        {
                            if (Convert.ToDouble(txtRegWYear.Text) + m == planyear1)
                            {
                                    Label12.Visible = true;
                                 Label12.Text="Regular withdrawal and Partial withdrawal can not overlap";
                                txtregWNo.Text = "0";
                                return;
                            }
                            if (Convert.ToDouble(txtRegWYear.Text) + m == planyear2)
                            {
                                    Label12.Visible = true;
                                 Label12.Text="Regular withdrawal and Partial withdrawal can not overlap";
                                txtregWNo.Text = "0";
                                return;
                            }
                            if (Convert.ToDouble(txtRegWYear.Text) + m == planyear3)
                            {
                                    Label12.Visible = true;
                                Label12.Text="Regular withdrawal and Partial withdrawal can not overlap";
                                txtregWNo.Text = (Convert.ToDouble(txtregWNo.Text) - 1).ToString();
                                txtregWNo.Text = "0";
                                return;
                            }
                        }

                    }

                    //}
                }
                else if (Convert.ToInt32(l_frequency2.SelectedValue) == 2)
                {
                    //if( Convert.ToInt32(txtregWNo.Text) != null )
                    //{
                    for (i = 1; i < Convert.ToDouble(txtregWNo.Text); i++)
                    {


                        double m = Convert.ToDouble(Math.Floor((double)i / 2));

                        if (Convert.ToDouble(txtregWNo.Text) / 2 == 0)
                        {
                            m = m - 1;
                        }

                        if (m >= 1)
                        {

                            if (Convert.ToDouble(txtRegWYear.Text) + m == planyear1)
                            {
                                    Label12.Visible = true;
                               Label12.Text="Regular withdrawal and Partial withdrawal can not overlap";
                                txtregWNo.Text = "0";
                                return;
                            }
                            if (Convert.ToDouble(txtRegWYear.Text) + m == planyear2)
                            {
                                    Label12.Visible = true;
                                Label12.Text="Regular withdrawal and Partial withdrawal can not overlap";
                                txtregWNo.Text = "0";
                                return;
                            }

                            if (Convert.ToDouble(txtRegWYear.Text) + m == planyear3)
                            {
                                  Label12.Text="Regular withdrawal and Partial withdrawal can not overlap";
                                txtregWNo.Text = (Convert.ToDouble(txtregWNo.Text) - 1).ToString();
                                txtregWNo.Text = "0";
                                    Label12.Visible = true;
                                return;
                            }

                        }
                    }

                    //}   
                }
                else if (Convert.ToInt32(l_frequency2.SelectedValue) == 4)
                {
                 

                    for (i = 1; i < Convert.ToDouble(txtregWNo.Text); i++)
                    {
                        double m = Convert.ToDouble(Math.Floor((double)i / 4));

                        if (Convert.ToDouble(txtregWNo.Text) / 4 == 0)
                        {
                            m = m - 1;
                        }
                        if (m >= 1)
                        {
                            if (Convert.ToDouble(txtRegWYear.Text) + m == planyear1)
                            {
                                 Label12.Text="Regular withdrawal and Partial withdrawal can not overlap";
                                  Label12.Visible = true;
                                txtregWNo.Text = "0";
                                return;
                            }
                            if (Convert.ToDouble(txtRegWYear.Text) + m == planyear2)
                            {
                                 Label12.Text="Regular withdrawal and Partial withdrawal can not overlap";
                              
                                  Label12.Visible = true;
                                txtregWNo.Text = "0";
                                return;
                            }
                            if (Convert.ToDouble(txtRegWYear.Text) + m == planyear3)
                            {
                                 Label12.Text="Regular withdrawal and Partial withdrawal can not overlap";
                           Label12.Visible = true;
                                
                                txtregWNo.Text = (Convert.ToDouble(txtregWNo.Text) - 1).ToString();
                                txtregWNo.Text = "0";
                                return;
                            }

                        }

                    }

                  
                }

            }

        }
        catch 
        {
          
        }
    }
    protected void ddl_freq_SelectedIndexChanged(object sender, EventArgs e)
    {
        int i = 0;

        try
        {

            txtregWNo.Items.Clear();
            if (!String.IsNullOrEmpty(txtRegWYear.Text))
            {
                if (!String.IsNullOrEmpty(l_frequency2.Text))
                {
                    for (i = 1; i <= (99 - (Convert.ToInt32(lblage.Text) + Convert.ToInt32(txtRegWYear.Text))) * Convert.ToInt32(l_frequency2.SelectedValue); i++)
                    {
                        txtregWNo.Items.Add(i.ToString());

                    }
                    txtregWNo.SelectedIndex = 0;
                }

            }
        }
        catch
        {

        }

        try
        {
            txtRegwAmount.Text = "";
       
            
        }
        catch
        {

        }
    }
    protected void txtRegwAmount_TextChanged(object sender, EventArgs e)
    {
        if(txtRegwAmount.Text != "")
        {
            txtRegwAmount.Text = Convert.ToDouble(Convert.ToDouble(txtRegwAmount.Text.Replace(",", string.Empty))).ToString("#,##0");
        }
        
    }
    protected void txtRegwStartdate_TextChanged(object sender, EventArgs e)
    {

    }
    protected void txtRegWYear_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            bool bln = false;
            double planYear1 = 0;
            double planYear2 = 0;
            double planYear3 = 0;

            if (Convert.ToDouble(txtRegWYear.Text) != 0)
            {
                if (string.IsNullOrEmpty(txtwPlanyear1.Text))
                {
                    planYear1 = 0;
                }
                else
                {
                    planYear1 = Convert.ToDouble(txtwPlanyear1.Text);
                }
                if (string.IsNullOrEmpty(txtwPlanyear2.Text))
                {
                    planYear2 = 0;
                }
                else
                {
                    planYear2 = Convert.ToDouble(txtwPlanyear2.Text);
                }
                if (string.IsNullOrEmpty(txtwPlanyear3.Text))
                {
                    planYear3 = 0;
                }
                else
                {
                    planYear3 = Convert.ToDouble(txtwPlanyear3.Text);
                }
            }


            if (chk_pw.Checked == true)
            {
                if (planYear1 == Convert.ToDouble(txtRegWYear.Text))
                {
                    txtRegWYear.Text = (Convert.ToDouble(txtRegWYear.Text) + 1).ToString();
                    bln = true;
                }

                if (planYear2 == Convert.ToDouble(txtRegWYear.Text))
                {
                    txtRegWYear.Text = (Convert.ToDouble(txtRegWYear.Text) + 1).ToString();
                    bln = true;
                }

                if (planYear3 == Convert.ToDouble(txtRegWYear.Text))
                {
                    txtRegWYear.Text = (Convert.ToDouble(txtRegWYear.Text) + 1).ToString();
                    bln = true;
                }
                //if ((planYear1 == Convert.ToDouble(txtRegWYear.Text)) || planYear2 == Convert.ToDouble(txtRegWYear.Text) || planYear3 == Convert.ToDouble(txtRegWYear.Text))
                //{
                //    txtRegWYear.Text = (Convert.ToDouble(txtRegWYear.Text) + 1).ToString();
                //    bln = true;
                //}

            }
            try
            {
                if (Convert.ToDouble(txtRegWYear.Text) != 0)
                {
                    // txtRegwStartdate.Text = DateAdd(DateInterval.Year, (Val(txtRegWYear.Text) - 1), Date.Today).ToString("dd/MMM/yyyy")
                    txtRegwStartdate.Text = DateTime.Today.AddYears(Convert.ToInt32(txtRegWYear.Text) - 1).ToString("dd/MMM/yyyy");
                }
                else
                {
                    txtRegwStartdate.Text = "";
                }
            }
            catch
            {

            }

            try
            {
                if (Convert.ToDouble(txtRegWYear.Text) != 0)
                {
                    txtregWNo.Items.Clear();
                    try
                    {
                        for (int i = 1; i <= (99 - (Convert.ToDouble(lblage.Text) + Convert.ToDouble(txtRegWYear.Text))) * Convert.ToDouble(l_frequency2.SelectedValue); i++) //IdikharVariables.Reg_Frequency
                        {
                            txtregWNo.Items.Add(new ListItem(Convert.ToString(i))); //txtregWNo.Items.Add(i);
                        }
                        txtregWNo.SelectedIndex = 0;
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            try
            {
                txtregWNo.SelectedValue = "0";
            }
            catch (Exception ex)
            {
                throw ex;
            }


        }
        catch
        {

        }


        ScriptManager1.SetFocus(l_frequency2);
    }
    protected void chk_rw_CheckedChanged(object sender, EventArgs e)
    {
        btnIllustrate.Enabled = false;
if (chk_rw.Checked == true)
{
   Panel6.Enabled = true;

   if (txtRegWYear.Text != "")
   {

       if (txtwPlanyear1.Text != "")
       {
           if (Convert.ToInt16((txtwPlanyear1.Text)) == Convert.ToInt16(txtRegWYear.Text))
           {
               txtRegWYear.Text = (Convert.ToInt16(txtRegWYear.Text) + 1).ToString();
           }
       }
       if (txtwPlanyear2.Text != "")
       {
           if (Convert.ToInt16((txtwPlanyear2.Text)) == Convert.ToInt16(txtRegWYear.Text))
           {
               txtRegWYear.Text = (Convert.ToInt16(txtRegWYear.Text) + 1).ToString();
           }
       }

       if (txtwPlanyear3.Text != "")
       {
           if (Convert.ToInt16((txtwPlanyear3.Text)) == Convert.ToInt16(txtRegWYear.Text))
           {
               txtRegWYear.Text = (Convert.ToInt16(txtRegWYear.Text) + 1).ToString();
           }
       }
      
   }



}
else
{
    try
    {
        Panel6.Enabled = false;
        txtRegwAmount.Text = "";
        txtregWNo.Text = "0";

    }
     catch
    {

    }
}
             

               try
        {
            if( Convert.ToDouble(txtRegWYear.Text) != 0 )
            {
              
                txtRegwStartdate.Text = DateTime.Today.AddYears(Convert.ToInt32(txtRegWYear.Text) - 1).ToString("dd/MMM/yyyy");
            }
            else
            {
                txtRegwStartdate.Text = "";
            }
        }
        catch(Exception ex)
        {
            throw ex;
        }
      //  ScriptManager1.SetFocus(DirectCast(sender, Control))
        ScriptManager1.SetFocus(txtRegWYear);
    }
    protected void txtwAmount2_TextChanged(object sender, EventArgs e)
    {
        //if (txtwAmount2.Text != "")
        //{
        //    try
        //    {
        //        if (Convert.ToInt32(txtwAmount2.Text) <= 0)
        //        {

        //            txtwPlanyear2.Text = "";
        //            txtwAmount2.Text = "";
        //            txtwDate2.Text = "";
        //            txtwPlanyear3.Text = "";
        //            txtwAmount3.Text = "";
        //            txtwDate3.Text = "";
        //            return;
        //        }

        //        if (Convert.ToInt32(txtwAmount2.Text) > 0)
        //        {
        //            if (tb_curr.Text == "AED")
        //            {
        //                if (Convert.ToInt32(txtwAmount2.Text) < 3500)
        //                {
        //                  lblerror
        //                    .Text = "Please increase partial withdrawal amount";
        //                    lblerror.Visible = true;
        //                    txtwAmount2.Focus();
        //                    txtwAmount2.Text = "3500";

        //                    return;
        //                }

        //            }

        //            else if (tb_curr.Text == "USD")
        //            {
        //                if (Convert.ToInt32(txtwAmount2.Text) < 1000)
        //                {
        //                    lblerror.Text = "Please increase partial withdrawal amount";
        //                    lblerror.Visible = true;
        //                    txtwAmount2.Focus();
        //                    txtwAmount2.Text = "1000";
        //                    return;
        //                }
        //            }
        //        }

        //    }
        //    catch
        //    {
        //    }



        //}
        try
        {


            if (txtwAmount2.Text != "")
            {


                if (txtwPlanyear2.Text != "")
                {
                }
                else
                {
                    lbl_err.Text = "Partial withdrawal Year cannot be Blank!";
                    txtwAmount2.Text = "";
                    txtwPlanyear2.Focus();
                }


                try
                {

                    if (Convert.ToInt32(txtwAmount2.Text) > 0)
                    {
                        if (tb_curr.Text == "AED")
                        {
                            if (Convert.ToInt32(txtwAmount2.Text) < 3500)
                            {
                                lbl_err.Text = "Minimum partial withdrawal amount is 3500 AED or 5 % of fund value";
                                txtwAmount2.Text = "3500";
                                txtwAmount2.Focus();
                                return;
                            }

                        }

                        else if (tb_curr.Text == "USD")
                        {
                            if (Convert.ToInt32(txtwAmount2.Text) < 1000)
                            {
                                lbl_err.Text = "Minimum partial withdrawal amount is 1000 USD or 5 % of fund value";
                                txtwAmount2.Text = "1000";
                                txtwAmount2.Focus();
                                return;
                            }
                        }
                    }

                }
                catch
                {
                }



            }

            else
            {


                txtwPlanyear2.Text = "";
                txtwAmount2.Text = "";
                txtwDate2.Text = "";
                txtwPlanyear3.Text = "";
                txtwAmount3.Text = "";
                txtwDate3.Text = "";
                return;

            }
        }
        catch
        {

        }
        txtwAmount2.Text = Convert.ToDouble(Convert.ToDouble(txtwAmount2.Text.Replace(",", string.Empty))).ToString("#,##0");
    }
    protected void chk_pw_CheckedChanged(object sender, EventArgs e)
    {
        btnIllustrate.Enabled = false;

       if( chk_pw.Checked == true)
       {
           Panel5.Enabled =true;
       }
       else
       {
 Panel5.Enabled =false;
              txtwAmount1.Text = "";
                txtwAmount2.Text = "";
                txtwAmount3.Text = "";
                txtwPlanyear1.Text = "";
                txtwPlanyear2.Text = "";
                txtwPlanyear3.Text = "";
                txtwDate1.Text = "";
                txtwDate2.Text = "";
                txtwDate3.Text = "";
       }


       //ScriptManager1.SetFocus(DirectCast(sender, Control));
        ScriptManager1.SetFocus(txtwPlanyear1);
    }
    protected void MultiView1_ActiveViewChanged(object sender, EventArgs e)
    {

    }
    protected void Menu1_MenuItemClick(object sender, MenuEventArgs e)
    {
        MultiView1.ActiveViewIndex = Int32.Parse(e.Item.Value);

        if (Int32.Parse(e.Item.Value)==1)
        {
            Menu1.Items[0].ImageUrl = "~/Images/Images/life1disabled.jpg";
            Menu1.Items[1].ImageUrl = "~/Images/Images/life2enabled.jpg";
        }
        else
        {
            Menu1.Items[0].ImageUrl = "~/Images/Images/life1enabled.jpg";
            try
            {
                Menu1.Items[1].ImageUrl = "~/Images/Images/life2disabled.jpg";
            }
            catch
            {

            }
         
        }
        
       
    }
    protected void Menu2_MenuItemClick(object sender, MenuEventArgs e)
    {
        MultiView2.ActiveViewIndex = Int32.Parse(e.Item.Value);

        if (Int32.Parse(e.Item.Value) == 1)
        {
            Menu2.Items[0].ImageUrl = "~/Images/Images/FundVdisabled.jpg";
            Menu2.Items[1].ImageUrl = "~/Images/Images/ParWenabled.jpg";
            Menu2.Items[2].ImageUrl = "~/Images/Images/RegWdisabled.jpg";
            btnIllustrate.Enabled = false;
        }
        else if (Int32.Parse(e.Item.Value) == 2)
        {
           Menu2.Items[0].ImageUrl = "~/Images/Images/FundVdisabled.jpg";
           Menu2.Items[1].ImageUrl = "~/Images/Images/ParWdisabled.jpg";
            Menu2.Items[2].ImageUrl = "~/Images/Images/RegWenabled.jpg";
            btnIllustrate.Enabled = false;
        }
      
        else
        {
            Menu2.Items[0].ImageUrl = "~/Images/Images/FundVenabled.jpg";
            Menu2.Items[1].ImageUrl = "~/Images/Images/ParWdisabled.jpg";
            Menu2.Items[2].ImageUrl = "~/Images/Images/RegWdisabled.jpg";
            btnIllustrate.Enabled = false;
        }

    }



    public void Opennewwindow(System.Web.UI.WebControls.WebControl Opener, String PagePath)
    {
        string Clientscript;
        Clientscript = "window.open('" + PagePath + "')";
        Opener.Attributes.Add("Onclick", Clientscript);
    }


    protected void my_contr_TextChanged(object sender, EventArgs e)
    {
        btnIllustrate.Enabled = false;
   
            if (my_contr.Text != "")
            {

                if ((Convert.ToDouble(my_contr.Text.Replace(",", string.Empty))) <  Convert.ToDouble(tb_min.Text.Replace(",", string.Empty)))
            {
                my_contr.Text = tb_min.Text;
            }


        }

        else
        {
          
                my_contr.Text = tb_min.Text;
       
       
        }


        OleDbConnection myconnection_4 = new OleDbConnection(sqlconn);
        OleDbCommand prod_mCmmd_4;
        string prod_sqry_4;
        if (myconnection_4.State == ConnectionState.Open)
        {
            myconnection_4.Close();
        }
        myconnection_4.Open();
        prod_sqry_4 = "";
        prod_sqry_4 = "update hyat set  contri=" + (Convert.ToDouble(my_contr.Text.Replace(",", string.Empty))) + ",  lockdata=0 where ill_id=" + Convert.ToDouble(lblplanid.Text) + "";
        prod_mCmmd_4 = new OleDbCommand(prod_sqry_4, myconnection_4);
        prod_mCmmd_4.ExecuteNonQuery();
        myconnection_4.Close();
        prod_mCmmd_4.Cancel();
        calc();
        my_contr.Text = Convert.ToDouble(Convert.ToDouble(my_contr.Text.Replace(",", string.Empty))).ToString("#,##0");
    }
    protected void btnIllustrate_Click(object sender, EventArgs e)
    {

    }
}