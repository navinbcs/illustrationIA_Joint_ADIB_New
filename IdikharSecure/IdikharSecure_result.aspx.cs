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
//using System.Data.OleDb;
using System.Security.Cryptography;
using System.Configuration;

public partial class IdikharSecure_result : System.Web.UI.Page
{
    string physicalPath3 = HttpContext.Current.Request.MapPath(@"~\App_Data\dbhyat2.mdb");
    string sqlconn = ConfigurationManager.ConnectionStrings["SqlDBCon"].ConnectionString;

    int Nation_discount = 0, Nation_discount2 = 0;
    int joint_life = 0;
    string plan_code = "";
    double v_sa = 0;
    int v_age = 0;
    int v_gender = 0;
    int v_smoker = 0;
    int v_trms = 0;
    int C_trms = 0;
    string v_curr = "";
    int V_Freq = 0;
    double growthRate = 0;
    int Woc = 0;
    int ci = 0;
    int ptd = 0;
    int hcb = 0;
    int adb = 0;
    int atpd = 0;
    int fib = 0;
    int Woc2 = 0;
    int ci2 = 0;
    int ptd2 = 0;
    int hcb2 = 0;
    int adb2 = 0;
    int atpd2 = 0;
    int fib2 = 0;
    int Woc_type = 0;
    double ci_amt = 0;
    double ptd_amt = 0;
    double hcb_amt = 0;
    double adb_amt = 0;
    double atpd_amt = 0;
    double fib_amt = 0;
    int fib_term = 0;
    double v_sa2 = 0;
    int v_age2 = 0;
    int v_gender2 = 0;
    int v_smoker2 = 0;
    double ci_amt2 = 0;
    double ptd_amt2 = 0;
    double hcb_amt2 = 0;
    double adb_amt2 = 0;
    double atpd_amt2 = 0;
    double fib_amt2 = 0;
    int fib_term2 = 0;
    string resident_exclu = "";
    string travel_Res_path;
    int Resident_exclu;
    string resident_exclu_name = "";
    double withdrawal1 = 0;
    double withdrawal2 = 0;
    double withdrawal3 = 0;
    int regwNo = 0;
    int regwAmt0;
    int regw_cnt = 0;
    int reg_Sar_cnt = 0;
    double Rwithdrwal = 0;
    double Rwithdrwal_Sar = 0;
    double PercentageLoad = 0;
    double PermileLoad = 0;
    double woc_p_load = 0;
    double woc_m_load = 0;
    double ci_p_load = 0;
    double ci_m_load = 0;
    double ptd_p_load = 0;
    double ptd_m_load = 0;
    double hcb_p_load = 0;
    double adb_p_load = 0;
    double adb_m_load = 0;
    double ad_p_load = 0;
    double ad_m_load = 0;
    double fib_p_load = 0;
    double fib_m_load = 0;
    int rw = 0;
    int pw = 0;
    int pw1 = 0;
    int pw2 = 0;
    int pw3 = 0;
    int regYear = 0;
    double regwAmt = 0;
    int freq = 0;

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
    //Old method
    //Comment by salman 27 June 2024
    //private string Decrypt(string cipherText)
    //{
    //    try
    //    {
    //        string EncryptionKey = "MAKV2SPBNI99212";
    //        //if (String.IsNullOrEmpty(cipherText))
    //        //{
    //        //    return null;
    //        //}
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
   

    public void Page_Load(object sender, EventArgs e)
    {
        //salman 3 feb 2023
        // new 
        string cconn1 = ConfigurationManager.ConnectionStrings["Microsoft_Jet_OLEDB"].ConnectionString;
        string cconn = cconn1 + physicalPath3 + " ";
        // old
        //string cconn = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + physicalPath3 + " ";
        if (IsPostBack == false)
        {


            DataSet dst_fund20 = new DataSet();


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

            btn_sav.Attributes.Add("OnClick", "window.close();");
            int mid;
            //Old Method  
            //mid = Convert.ToInt32(Decrypt(Request.QueryString["Pid"]));
            // New 
            //mid = Convert.ToInt32(Decrypt(Request.QueryString["Pid"]));
            // 27 june 2024 salman 
            mid = Convert.ToInt32(AesCryptoService.DecryptStringFromBytes_Aes(Request.QueryString["Pid"]));
            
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
                // myconnection_4.Dispose();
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
            catch( Exception ex)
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

                }

            }
            catch
            {
                lblerror.Visible = true;
                lblerror.Text = "Error Occurred";
            }

            try
            {
                int mid_id = Convert.ToInt32(lblplanid.Text);
                string str_url;
                String redirstr = "";




                if (Session["disb_uid"].ToString().ToUpper() == "ADIB")
                {
                    // 27 june 2024 salman 
                    //str_url = "IdikharSecure_webillustrate_ADIB.aspx?Pid=" + Encrypt(mid_id.ToString());
                    str_url = "IdikharSecure_webillustrate_ADIB.aspx?Pid=" + AesCryptoService.EncryptStringToBytes_Aes(mid_id.ToString());
                }
                else
                {
                    // 27 june 2024 salman 
                    //str_url = "IdikharSecure_webillustrate.aspx?Pid=" + Encrypt(mid_id.ToString());
                    str_url = "IdikharSecure_webillustrate.aspx?Pid=" + AesCryptoService.EncryptStringToBytes_Aes(mid_id.ToString());
                }

                Opennewwindow(btnIllustrate, str_url);
                //str_url = "IdikharSecure_Surrender.aspx?Pid=" + Encrypt(mid_id.ToString());
                //Opennewwindow(btnSurrender, str_url);



            }
            catch
            {

            }


            try
            {
                if (dst_dt.Tables[0].Rows.Count > 0)
                {


                }
                else
                {
                    Menu1.Items.RemoveAt(1);
                }
                lblname.Text = Convert.ToString(dst_dt.Tables[0].Rows[0]["Holder_Name"]);
                lblage.Text = Convert.ToString(dst_dt.Tables[0].Rows[0]["age"]);
                v_age = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["age"]);
                lblnationality.Text = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality"]);
                growthRate = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["Growth"]);
                lblterm.Text = Convert.ToString(dst_dt.Tables[0].Rows[0]["term"]);
                lblCterm.Text = Convert.ToString(dst_dt.Tables[0].Rows[0]["Cterm"]);
                lblgrowth.Text = Convert.ToString(dst_dt.Tables[0].Rows[0]["Growth"]);
                v_trms = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["term"]);
                C_trms = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["Cterm"]);
                lblBirthCountry.Text = Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry"]);
                v_sa = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["sa"]);
                v_gender = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["gender"]);

                if (v_gender == 0)
                {
                    lblgender.Text = "Male";
                }
                else
                {
                    lblgender.Text = "Female";
                }

                tb_curr.Text = Convert.ToString(dst_dt.Tables[0].Rows[0]["V_Currency"]);
                v_curr = Convert.ToString(dst_dt.Tables[0].Rows[0]["V_Currency"]);
                v_smoker = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["Smoker"]);
                V_Freq = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["frequency"]);
                tb_freq.Text = Convert.ToString(dst_dt.Tables[0].Rows[0]["Frequency"]);
                tb_min.Text = Convert.ToString(dst_dt.Tables[0].Rows[0]["contri"]);
                tb_max.Text = Convert.ToString(dst_dt.Tables[0].Rows[0]["contri"]);
                my_contr.Text = Convert.ToString(dst_dt.Tables[0].Rows[0]["contri"]);
                my_contr.Text = Convert.ToDouble(Convert.ToDouble(Convert.ToString(my_contr.Text).Replace(",", string.Empty))).ToString("#,##0");
                tb_min.Text = Convert.ToDouble(Convert.ToDouble(Convert.ToString(tb_min.Text).Replace(",", string.Empty))).ToString("#,##0");
                tb_max.Text = Convert.ToDouble(Convert.ToDouble(Convert.ToString(tb_max.Text).Replace(",", string.Empty))).ToString("#,##0");

                if (Convert.ToInt16(dst_dt.Tables[0].Rows[0]["Smoker"]) == 0)
                {
                    lblsmoker.Text = "Non-Smoker";
                }
                else
                {
                    lblsmoker.Text = "Smoker";
                }

                for (int i = 3; i <= v_trms - 1; i++)
                {
                    cmb_fsyr.Items.Add(Convert.ToString(i));
                }
                cmb_fsyr.SelectedIndex = 0;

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
                plan_code = Convert.ToString(dst_dt.Tables[0].Rows[0]["plan_code"]);





                DBfuction db_func = new DBfuction();

                //string str;
                //string Condition;
                //          resident_exclu_name = "";
                //Resident_exclu = 0;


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
                //    Condition = "nationality_nm ='" + Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry"]) + "'";
                //    Resident_exclu = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);

                //    if (Resident_exclu == 1)
                //    {
                //        resident_exclu_name = Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry"]);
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


                //if (Resident_exclu == 1)    
                //{

                //    try
                //    {
                //        TravelExc(Resident_exclu, resident_exclu_name);

                //    }
                //    catch
                //    {

                //    }


                //    string strPathTravel = Server.MapPath("~/TermPlans/Reports/");
                //    strPathTravel += @"SubRptHemayaPlusTravAndRes.rdlc";






                string resident_exclu = "";
                string resident_exclu2 = "";
                string travel_Res_path;
                int Resident_exclu;
                int Resident_exclu_life2;
                int Resident_exclu2_life2;
                string resident_exclu_name = "";
                string resident_exclu_name2 = "";
                int Resident_exclu_new = 0;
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





                str = "select Resident_Exclu from Nationality ";
                Condition = "nationality_nm ='" + Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality"]) + "'";
                Resident_exclu = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);

                if (Resident_exclu == 1)
                {
                    resident_exclu_name = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality"]);


                    str = "select Resident_Exclu2 from Nationality ";
                    Condition = "nationality_nm ='" + Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality"]) + "'";
                    Resident_exclu_new = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);


                }

                if (Resident_exclu == 0)
                {
                    str = "select Resident_Exclu from Nationality ";
                    Condition = "nationality_nm ='" + Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry"]) + "'";
                    Resident_exclu = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);

                    if (Resident_exclu == 1)
                    {
                        resident_exclu_name = Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry"]);

                        str = "select Resident_Exclu2 from Nationality ";
                        Condition = "nationality_nm ='" + Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry"]) + "'";
                        Resident_exclu2_new = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);
                    }

                }
                else
                {

                    str = "select Resident_Exclu2 from Nationality ";
                    Condition = "nationality_nm ='" + Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry"]) + "'";
                    Resident_exclu2_new = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);




                    str = "select Resident_Exclu from Nationality ";
                    Condition = "nationality_nm ='" + Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry"]) + "'";
                    Resident_exclu2 = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);

                    if (Resident_exclu2 == 1)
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

                }


                if (joint_life == 1)
                {
                    str = "select Resident_Exclu from Nationality ";
                    Condition = "nationality_nm ='" + Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality2"]) + "'";
                    Resident_exclu_life2 = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);
                    if (Resident_exclu_life2 == 1)
                    {
                        resident_exclu_name2 = Convert.ToString(dst_dt.Tables[0].Rows[0]["Nationality2"]);
                    }



                    if (Resident_exclu_life2 == 0)
                    {
                        str = "select Resident_Exclu from Nationality ";
                        Condition = "nationality_nm ='" + Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry2"]) + "'";
                        Resident_exclu_life2 = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);
                        if (Resident_exclu_life2 == 1)
                        {
                            resident_exclu_name2 = Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry2"]);
                        }

                    }

                    else
                    {
                        Resident_exclu2 = 0;
                        str = "select Resident_Exclu from Nationality ";
                        Condition = "nationality_nm ='" + Convert.ToString(dst_dt.Tables[0].Rows[0]["BirthCountry2"]) + "'";
                        Resident_exclu2 = Convert.ToInt32(db_func.ReadRow(str, Condition).Rows[0][0]);

                        if (Resident_exclu2 == 1)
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


                    }

                }

                if (Resident_exclu == 1 || Resident_exclu_life2 == 1)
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







                    string strPathTravel = Server.MapPath("~/TermPlans/Reports/");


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





                    ReportViewer2.LocalReport.ReportPath = strPathTravel;
                    ReportViewer2.ProcessingMode = ProcessingMode.Local;

                    string rpt_path = "";
                    try
                    {

                        string[] sFilenames;
                        string sDirectory = Server.MapPath("~/IdikharSecure/doc/");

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

                    rpt_path = Server.MapPath("~/IdikharSecure/doc/" + "RESExclusion" + Exc_id.ToString() + ".pdf");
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



                DBfuction db_function = new DBfuction();
                Hyatcalc Hyat_cal = new Hyatcalc();

                try
                {


                    string Illust_Id = "";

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

                    myconnection_4.Open();
                    prod_sqry_4 = "";
                    prod_sqry_4 = "update hyat set  contri=" + (Convert.ToDouble(my_contr.Text.Replace(",", string.Empty))) + ", IdNo='" + Illust_Id + "',  lockdata=0 where ill_id=" + Convert.ToDouble(lblplanid.Text) + "";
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


                    DataTable DtBenLife1 = new DataTable();
                    DataRow DrBenLife1;
                    DtBenLife1.Columns.Add(new DataColumn("Benefits", Type.GetType("System.String")));
                    DtBenLife1.Columns.Add(new DataColumn("Sum Cover", Type.GetType("System.String")));



                    DrBenLife1 = DtBenLife1.NewRow();
                    DrBenLife1[0] = "Family Takaful Benefit incl. Terminal Illness";
                    DrBenLife1[1] = Convert.ToDouble(Convert.ToDouble(v_sa)).ToString("#,##0");
                    DtBenLife1.Rows.Add(DrBenLife1);


                    if (Woc == 1)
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

                    if (ptd == 1)
                    {

                        DrBenLife1 = DtBenLife1.NewRow();
                        DrBenLife1[0] = "Permanent Total Disability";
                        DrBenLife1[1] = Convert.ToDouble(Convert.ToDouble(ptd_amt)).ToString("#,##0");
                        DtBenLife1.Rows.Add(DrBenLife1);
                    }


                    if (fib == 1)
                    {

                        DrBenLife1 = DtBenLife1.NewRow();
                        DrBenLife1[0] = "Family Income Benefit(Monthly)";
                        DrBenLife1[1] = Convert.ToDouble(Convert.ToDouble(fib_amt)).ToString("#,##0");
                        DtBenLife1.Rows.Add(DrBenLife1);
                    }


                    if (hcb == 1)
                    {

                        DrBenLife1 = DtBenLife1.NewRow();
                        DrBenLife1[0] = "Hospital Cash Benefit(Daily)";
                        DrBenLife1[1] = Convert.ToDouble(Convert.ToDouble(hcb_amt)).ToString("#,##0");
                        DtBenLife1.Rows.Add(DrBenLife1);
                    }


                    if (adb == 1)
                    {

                        DrBenLife1 = DtBenLife1.NewRow();
                        DrBenLife1[0] = "Accidental Death Benefit";
                        DrBenLife1[1] = Convert.ToDouble(Convert.ToDouble(adb_amt)).ToString("#,##0");
                        DtBenLife1.Rows.Add(DrBenLife1);
                    }


                    if (atpd == 1)
                    {

                        DrBenLife1 = DtBenLife1.NewRow();
                        DrBenLife1[0] = "Accidental Total or Partial Permanent Disability";
                        DrBenLife1[1] = Convert.ToDouble(Convert.ToDouble(atpd_amt)).ToString("#,##0");
                        DtBenLife1.Rows.Add(DrBenLife1);
                    }


                    dg_fund.DataSource = DtBenLife1;
                    dg_fund.DataBind();


                    //dst_fund20.Tables.Add("table1");
                    dg_fund20.DataSource = null;
                    dg_fund20.DataBind();
                    //dg_age.DataSource = null;
                    //dg_age.DataBind();


                    Boolean non_resident = false;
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



                    //if (Session["bln_Non_Resident"] == "1")
                    //{
                    //    non_resident = true;
                    //    Nation_discount = 0;
                    //}
                    //else
                    //{
                    //    non_resident = false;
                    //}


                    Idikharcalc hello = new Idikharcalc();
                    try
                    {
                        if (V_Freq == 0)
                        {
                            dst_fund20 = hello.cal_contribution_IdikharSecureSingle("SP+", 0, Convert.ToDouble(my_contr.Text.Replace(",", string.Empty)), v_curr, V_Freq, v_trms, v_age, v_gender, v_smoker, growthRate, v_sa, Nation_discount, pw, pw1, pw2, pw3, withdrawal1, withdrawal2, withdrawal3, rw, regYear, regwNo, regwAmt, freq, Woc, ci, ptd, hcb, adb, atpd, fib, 0, ci_amt, ptd_amt, hcb_amt, adb_amt, atpd_amt, fib_amt, fib_term, p_load, 0, 0, 0, 0, 0, pptd_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, non_resident, C_trms);

                        }
                        else
                        {
                            dst_fund20 = hello.cal_contribution_IdikharSecure("SP+", 0, Convert.ToDouble(my_contr.Text.Replace(",", string.Empty)), v_curr, V_Freq, v_trms, v_age, v_gender, v_smoker, growthRate, v_sa, Nation_discount, pw, pw1, pw2, pw3, withdrawal1, withdrawal2, withdrawal3, rw, regYear, regwNo, regwAmt, freq, Woc, ci, ptd, hcb, adb, atpd, fib, 0, ci_amt, ptd_amt, hcb_amt, adb_amt, atpd_amt, fib_amt, fib_term, p_load, 0, 0, 0, 0, 0, pptd_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, non_resident, C_trms);

                        }

                    }
                    catch
                    {
                    }
                    int i = 0;

                    DataTable dtFund20 = new DataTable();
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

                                drFund20["PolicyYear"] = Convert.ToInt32(dst_fund20.Tables[0].Rows[i][0]);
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
                            //dg_age.DataSource = dtFund100;
                            //dg_age.DataBind();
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
                //dt7.Clear();
                //dt7.Columns.Add("Name");
                //dt7.Columns.Add("Nationality");

                //if (!string.IsNullOrWhiteSpace(lblname2.Text))
                //{
                //    DataRow dr8 = dt7.NewRow();
                //    dr8["Name"] = lblname2.Text;

                //    if (Resident_exclu_life2 == 1)
                //    {

                //        if (resident_exclu_name2 == "")
                //        {
                //            dr8["Nationality"] = "";
                //        }
                //        else
                //        {
                //            dr8["Nationality"] = resident_exclu_name2;
                //        }
                //    }

                //    else
                //    {
                //        dr8["Nationality"] = "";
                //        dr8["Name"] = "";
                //    }
                //    dt7.Rows.Add(dr8);
                //}



                //ReportDataSource datasource20 = new ReportDataSource("dstHemPJnFirstMemDetails", dt6);
                //ReportDataSource datasource21 = new ReportDataSource("dstHemPlJnSecondMemDetails", dt7);
                //ReportViewer2.LocalReport.DataSources.Clear();
                //ReportViewer2.LocalReport.DataSources.Add(datasource20);
                //ReportViewer2.LocalReport.DataSources.Add(datasource21);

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
                //dt7.Clear();
                //dt7.Columns.Add("Name");
                //dt7.Columns.Add("Nationality");

                //if (!string.IsNullOrWhiteSpace(lblname2.Text))
                //{
                //    DataRow dr8 = dt7.NewRow();
                //    dr8["Name"] = lblname2.Text;

                //    if (Resident_exclu_life2 == 1)
                //    {

                //        if (resident_exclu_name2 == "")
                //        {
                //            dr8["Nationality"] = "";
                //        }
                //        else
                //        {
                //            dr8["Nationality"] = resident_exclu_name2;
                //        }
                //    }

                //    else
                //    {
                //        dr8["Nationality"] = "";
                //        dr8["Name"] = "";
                //    }
                //    dt7.Rows.Add(dr8);
                //}



                //ReportDataSource datasource20 = new ReportDataSource("dstHemPJnFirstMemDetails", dt6);
                //ReportDataSource datasource21 = new ReportDataSource("dstHemPlJnSecondMemDetails", dt7);
                //ReportDataSource datasource22 = new ReportDataSource("Travel41First", dt8);
                //ReportDataSource datasource23 = new ReportDataSource("Travel41Second", dt9);


                //ReportViewer2.LocalReport.DataSources.Clear();
                //ReportViewer2.LocalReport.DataSources.Add(datasource20);
                //ReportViewer2.LocalReport.DataSources.Add(datasource21);
                //ReportViewer2.LocalReport.DataSources.Add(datasource22);
                //ReportViewer2.LocalReport.DataSources.Add(datasource23);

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







    protected void Menu2_MenuItemClick(object sender, MenuEventArgs e)
    {
        MultiView2.ActiveViewIndex = Int32.Parse(e.Item.Value);

        if (Int32.Parse(e.Item.Value) == 1)
        {
            Menu2.Items[0].ImageUrl = "~/Images/Images/FundVdisabled.jpg";
            Menu2.Items[1].ImageUrl = "~/Images/Images/ParWenabled.jpg";
            Menu2.Items[2].ImageUrl = "~/Images/Images/RegWdisabled.jpg";
            Menu2.Items[3].ImageUrl = "~/Images/Images/EDUdisabled.jpg";
            btnIllustrate.Enabled = false;
        }
        else if (Int32.Parse(e.Item.Value) == 2)
        {
            Menu2.Items[0].ImageUrl = "~/Images/Images/FundVdisabled.jpg";
            Menu2.Items[1].ImageUrl = "~/Images/Images/ParWdisabled.jpg";
            Menu2.Items[2].ImageUrl = "~/Images/Images/RegWenabled.jpg";
            Menu2.Items[3].ImageUrl = "~/Images/Images/EDUdisabled.jpg";
            btnIllustrate.Enabled = false;
        }

        else
        {
            Menu2.Items[0].ImageUrl = "~/Images/Images/FundVdisabled.jpg";
            Menu2.Items[1].ImageUrl = "~/Images/Images/ParWdisabled.jpg";
            Menu2.Items[2].ImageUrl = "~/Images/Images/RegWdisabled.jpg";
            Menu2.Items[3].ImageUrl = "~/Images/Images/EDUenabled.jpg";
            btnIllustrate.Enabled = false;
        }
    }




    protected void txt_sum_covered_TextChanged(object sender, EventArgs e)
    {
        try
        {

            try
            {
                if (my_contr.Text != "")
                {

                }
                else
                {
                    my_contr.Text = tb_min.Text;
                }

            }
            catch
            {

            }


            if ((Convert.ToDouble(my_contr.Text.Replace(",", string.Empty))) < Convert.ToDouble(tb_min.Text.Replace(",", string.Empty)))
            {
                my_contr.Text = tb_min.Text;
            }




        }
        catch
        {

        }



        try
        {


            my_contr.Text = Convert.ToDouble(Convert.ToDouble(Convert.ToString(my_contr.Text).Replace(",", string.Empty))).ToString("#,##0");
            tb_max.Text = Convert.ToDouble(Convert.ToDouble(tb_max.Text.Replace(",", string.Empty))).ToString("#,##0");
            btnIllustrate.Enabled = false;
            calc();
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
            prod_sqry_4 = "update hyat set  contri=" + (Convert.ToDouble(my_contr.Text.Replace(",", string.Empty))) + ",  lockdata=0 where ill_id=" + Convert.ToDouble(lblplanid.Text) + "";
            prod_mCmmd_4 = new OleDbCommand(prod_sqry_4, myconnection_4);
            prod_mCmmd_4.ExecuteNonQuery();
            myconnection_4.Close();
            prod_mCmmd_4.Cancel();
        }
        catch
        {

        }
    }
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

            txtwAmount1.Focus();
        }

        catch
        {

        }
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
        }

        txtwAmount2.Focus();
    }


    protected void txtwPlanyear3_TextChanged(object sender, EventArgs e)
    {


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
    }
    protected void txtwAmount1_TextChanged(object sender, EventArgs e)
    {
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


    }
    protected void txtwAmount2_TextChanged(object sender, EventArgs e)
    {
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
    }
    protected void txtwAmount3_TextChanged(object sender, EventArgs e)
    {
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
    }
    protected void chk_pw_CheckedChanged(object sender, EventArgs e)
    {
        //IdikharVariables.bln_illu = true;
        if (chk_pw.Checked == true)
        {
            Panel5.Enabled = true;

            txtwPlanyear1.Focus();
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

            Panel5.Enabled = false;
        }
    }
    public void chk_edu_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            if (chk_edu.Checked == true)
            {
                Panel7.Enabled = true;
                Panel7.Visible = true;
            }
            else
            {
                Panel7.Enabled = false;
                Panel7.Visible = false;
                Clear_All_Field();


                int rcount, a, i;
                rcount = GridConfrence.Rows.Count;//
                {
                    for (i = 0; i <= rcount - 1; i++)
                    {
                        //   Grid.Rows.Remove(i);
                        // Grid.Rows.RemoveAt(i);
                    }
                    a = GridConfrence.SelectedIndex;
                    GridViewRow row = GridConfrence.SelectedRow; //GridConfrence.SelectedRow = true;
                }
            }
            try
            {
                txt_eprd.Items.Clear();

                for (int i = 1; i <= (99 - (Convert.ToDouble(lblage.Text) + Convert.ToDouble(cmb_fsyr.Text))); i++)
                {
                    txt_eprd.Items.Add(new ListItem(Convert.ToString(i)));//txt_eprd.Items.Add(i);
                }

            }

            catch
            {
            }

            try
            {
                txtbox_yr1.Text = Convert.ToString(Convert.ToDouble(System.DateTime.Now.Year) + Convert.ToDouble(cmb_fsyr.Text) - 1);

                if (txt_eprd.Text == "")
                {
                    txt_eprd.Text = "";
                    txtbox_yr2.Text = "";
                }
                else
                {
                    txtbox_yr2.Text = Convert.ToString(Convert.ToDouble(txtbox_yr1.Text) + (Convert.ToDouble(txt_eprd.Text) - 1));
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


    void Clear_All_Field()
    {
        try
        {
            txt_eprd.SelectedIndex = 0;
            cmb_fsyr.SelectedIndex = 0;
            txt_cnme.Text = "";
            txt_indx.SelectedIndex = 0;
            txt_famt.Text = "";

            try
            {
                txt_eprd.Items.Clear();

                for (int i = 1; i <= (99 - (Convert.ToDouble(lblage.Text) + Convert.ToDouble(cmb_fsyr.Text))); i++)
                {
                    txt_eprd.Items.Add(new ListItem(Convert.ToString(i)));//txt_eprd.Items.Add(i);
                }

            }

            catch
            {
            }

            try
            {
                txtbox_yr1.Text = Convert.ToString(Convert.ToDouble(System.DateTime.Now.Year) + Convert.ToDouble(cmb_fsyr.Text) - 1);

                if (txt_eprd.Text == "")
                {
                    txt_eprd.Text = "";
                    txtbox_yr2.Text = "";
                }
                else
                {
                    txtbox_yr2.Text = Convert.ToString(Convert.ToDouble(txtbox_yr1.Text) + (Convert.ToDouble(txt_eprd.Text) - 1));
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
    protected void chk_rw_CheckedChanged(object sender, EventArgs e)
    {
        //IdikharVariables.bln_illu = true;
        if (chk_rw.Checked == true)
        {
            Panel6.Enabled = true;
            txtRegWYear.SelectedIndex = 0;
            l_frequency2.SelectedIndex = 0;
            int i;

            if (txtRegWYear.Text != "")
            {

                if (chk_pw.Checked == true)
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
                }
            }
            else
            {
                txtRegWYear.Text = "0";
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

            if (Convert.ToInt32(l_frequency2.SelectedIndex) >= 0)
            {
                txtregWNo.Items.Clear();

                for (i = 1; i <= (99 - (Convert.ToInt32(lblage.Text)) + Convert.ToInt32(txtRegWYear.Text)) * Convert.ToInt32((l_frequency2.SelectedValue)); i++)
                {

                    txtregWNo.Items.Add(new ListItem(Convert.ToString(i)));

                }

                txtregWNo.SelectedIndex = 0;
            }


        }

        else
        {

            Panel6.Enabled = false;
        }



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

                    //if (Convert.ToInt32(txtregWNo.Text) != null)
                    //{




                    for (i = 1; i < Convert.ToDouble(txtregWNo.Text); i++)
                    {
                        int j = 0;
                        j = i - 1;

                        if (Convert.ToDouble(txtRegWYear.Text) + j == planyear1)
                        {
                            txtregWNo.Text = "0";
                            lbl_err.Text = "Regular withdrawal and Partial withdrawal can not overlap";
                            return;
                        }
                        if (Convert.ToDouble(txtRegWYear.Text) + j == planyear2)
                        {
                            txtregWNo.Text = "0";
                            lbl_err.Text = "Regular withdrawal and Partial withdrawal can not overlap";
                            return;
                        }
                        if (Convert.ToDouble(txtRegWYear.Text) + j == planyear3)
                        {
                            txtregWNo.Text = "0";
                            lbl_err.Text = "Regular withdrawal and Partial withdrawal can not overlap";
                            return;
                        }

                    }
                    //}
                }
                else if (Convert.ToInt32(l_frequency2.SelectedValue) == 12)
                {
                    //if( Convert.ToInt32(txtregWNo.Text) != null )
                    //{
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
                                lbl_err.Text = "Regular withdrawal and Partial withdrawal can not overlap";
                                txtregWNo.Text = "0";
                                return;
                            }
                            if (Convert.ToDouble(txtRegWYear.Text) + m == planyear2)
                            {
                                lbl_err.Text = "Regular withdrawal and Partial withdrawal can not overlap";
                                txtregWNo.Text = "0";
                                return;
                            }
                            if (Convert.ToDouble(txtRegWYear.Text) + m == planyear3)
                            {
                                lbl_err.Text = "Regular withdrawal and Partial withdrawal can not overlap";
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
                                lbl_err.Text = "Regular withdrawal and Partial withdrawal can not overlap";
                                txtregWNo.Text = "0";
                                return;
                            }
                            if (Convert.ToDouble(txtRegWYear.Text) + m == planyear2)
                            {
                                lbl_err.Text = "Regular withdrawal and Partial withdrawal can not overlap";
                                txtregWNo.Text = "0";
                                return;
                            }

                            if (Convert.ToDouble(txtRegWYear.Text) + m == planyear3)
                            {
                                lbl_err.Text = "Regular withdrawal and Partial withdrawal can not overlap";
                                txtregWNo.Text = (Convert.ToDouble(txtregWNo.Text) - 1).ToString();
                                txtregWNo.Text = "0";
                                return;
                            }

                        }
                    }

                    //}   
                }
                else if (Convert.ToInt32(l_frequency2.SelectedValue) == 4)
                {
                    //if( Convert.ToDouble(txtregWNo.Text) != null )
                    //{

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
                                lbl_err.Text = "Regular withdrawal and Partial withdrawal can not overlap";
                                txtregWNo.Text = "0";
                                return;
                            }
                            if (Convert.ToDouble(txtRegWYear.Text) + m == planyear2)
                            {
                                lbl_err.Text = "Regular withdrawal and Partial withdrawal can not overlap";
                                txtregWNo.Text = "0";
                                return;
                            }
                            if (Convert.ToDouble(txtRegWYear.Text) + m == planyear3)
                            {
                                lbl_err.Text = "Regular withdrawal and Partial withdrawal can not overlap";
                                txtregWNo.Text = (Convert.ToDouble(txtregWNo.Text) - 1).ToString();
                                txtregWNo.Text = "0";
                                return;
                            }

                        }

                    }

                    //}
                }

            }

        }
        catch (Exception ex)
        {
            //   throw ex;
        }
    }
    protected void txtRegwAmount_TextChanged(object sender, EventArgs e)
    {

    }
    protected void txt_famt_TextChanged(object sender, EventArgs e)
    {

    }
    protected void txt_eprd_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            txtbox_yr2.Text = Convert.ToString(Convert.ToDouble(txtbox_yr1.Text) + (Convert.ToDouble(txt_eprd.Text) - 1));
        }
        catch
        {

        }
    }
    protected void txt_cnme_TextChanged(object sender, EventArgs e)
    {

    }
    protected void GridConfrence_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void ddl_freq_SelectedIndexChanged(object sender, EventArgs e)
    {
        int i = 0;

        if (Convert.ToInt32(l_frequency2.SelectedIndex) > 0)
        {
            txtregWNo.Items.Clear();

            for (i = 1; i <= (99 - (Convert.ToInt32(lblage.Text)) + Convert.ToInt32(txtRegWYear.Text)) * Convert.ToInt32((l_frequency2.SelectedValue)); i++)
            {
                txtregWNo.Items.Add(new ListItem(Convert.ToString(i)));   //txtregWNo.Items.Add(i);

            }
            txtregWNo.SelectedIndex = 0;
        }
    }
    protected void csv_yr_TextChanged(object sender, EventArgs e)
    {
        try
        {

            if (csv_yr.Text != "")
            {

                if (Convert.ToInt32(csv_yr.Text) < (Convert.ToInt32(lblage)) + 20)
                {
                    lbl_err.Text = "Input the age between " + (20 + Convert.ToInt32(lblage)) + " and 100";
                    csv_yr.Text = Convert.ToString(Convert.ToInt32(lblage) + 20);
                    csv_yr.Focus();
                }
                else if (Convert.ToInt32(csv_yr.Text) > 100)
                {
                    lbl_err.Text = "Input the age between " + (20 + Convert.ToInt32(lblage)) + " and 100";
                    csv_yr.Text = Convert.ToString(Convert.ToInt32(lblage) + 20);
                    csv_yr.Focus();
                }



            }

        }
        catch
        {

        }
    }
    protected void csv_amt_TextChanged(object sender, EventArgs e)
    {
        try
        {


            if (csv_amt.Text != "")
            {



                if (Convert.ToInt32(csv_yr.Text) < (Convert.ToInt32(lblage) + 20))
                {
                    lbl_err.Text = "Input the age between " + (20 + Convert.ToInt32(lblage)) + " and 100";
                    csv_yr.Text = Convert.ToString(Convert.ToInt32(lblage) + 20);
                    csv_yr.Focus();
                }
                else if (Convert.ToInt32(csv_yr.Text) > 100)
                {
                    lbl_err.Text = "Input the age between " + (20 + Convert.ToInt32(lblage)) + " and 100";
                    csv_yr.Text = Convert.ToString(Convert.ToInt32(lblage) + 20);
                    csv_yr.Focus();
                }



            }
        }
        catch
        {

        }

        try
        {


            if ((csv_amt.Text != ""))
            {
                csv_amt.Text = Convert.ToDouble(Convert.ToDouble(Convert.ToString(csv_amt.Text).Replace(",", string.Empty))).ToString("#,##0");

            }
        }
        catch
        {

        }

    }
    protected void cmb_fsyr_SelectedIndexChanged(object sender, EventArgs e)
    {

        try
        {
            txt_eprd.Items.Clear();

            for (int i = 1; i <= (99 - (Convert.ToDouble(lblage.Text) + Convert.ToDouble(cmb_fsyr.Text))); i++)
            {
                txt_eprd.Items.Add(new ListItem(Convert.ToString(i)));//txt_eprd.Items.Add(i);
            }

        }

        catch
        {
        }

        try
        {
            txtbox_yr1.Text = Convert.ToString(Convert.ToDouble(System.DateTime.Now.Year) + Convert.ToDouble(cmb_fsyr.Text) - 1);

            if (txt_eprd.Text == "")
            {
                txt_eprd.Text = "";
                txtbox_yr2.Text = "";
            }
            else
            {
                txtbox_yr2.Text = Convert.ToString(Convert.ToDouble(txtbox_yr1.Text) + (Convert.ToDouble(txt_eprd.Text) - 1));
            }


        }
        catch
        {

        }
    }
    protected void cmb_freq_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void btn_sav_Click(object sender, EventArgs e)
    {

    }
    protected void btn_recall_Click(object sender, EventArgs e)
    {

    }






    public void calc()
    {

        double EduWAmt1, EduWAmt2, EduWAmt3, EduWAmt4;
        int syear1, syear2, syear3, syear4;
        int Eyear1, Eyear2, Eyear3, Eyear4;
        int Cterm = 0;
        double index1, index2, index3, index4;

        my_contr.Text = my_contr.Text.Replace(",", string.Empty);

        int Syearchild1, Syearchild2, Syearchild3, Syearchild4;
        int Eyearchild1, Eyearchild2, Eyearchild3, Eyearchild4;
        int edu = 0;
        int edu1 = 0;
        int edu2 = 0;
        int edu3 = 0;
        int edu4 = 0;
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
        int mid;

        // mid = Convert.ToInt32(Request.QueryString["Pid"]);
        // lblplanid.Text = mid.ToString();
        DataSet dst_dt = new DataSet();
        OleDbConnection myconnection_4 = new OleDbConnection(sqlconn);
        OleDbCommand prod_mCmmd_4;
        String prod_sqry_4;
        lbl_err.Text = "";
        lbl_err.Visible = false;

        if (myconnection_4.State == ConnectionState.Open)
        {
            myconnection_4.Close();
        }
        myconnection_4.Open();
        prod_sqry_4 = "";
        prod_sqry_4 = "update hyat set  lockdata=0  where ill_id=" + Convert.ToDouble(lblplanid.Text) + "";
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
        prod_sqry_4 = "Select * from  hyat where ill_id=" + Convert.ToDouble(lblplanid.Text) + " and lockdata=0 ";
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

        myconnection_4.Open();
        prod_sqry_4 = "";
        prod_sqry_4 = "delete tbl_education where plan_id=" + Convert.ToDouble(lblplanid.Text) + "";
        prod_mCmmd_4 = new OleDbCommand(prod_sqry_4, myconnection_4);
        prod_mCmmd_4.ExecuteNonQuery();
        myconnection_4.Close();
        prod_mCmmd_4.Cancel();

        Idikharcalc hello = new Idikharcalc();
        DataSet dst_fund20 = new DataSet();
        dg_fund20.DataSource = null;
        dg_fund20.DataBind();
        //dg_age.DataSource = null;
        //dg_age.DataBind();

        try
        {
            if (dst_dt.Tables[0].Rows.Count > 0)
            {

            }
            else
            {
                Menu1.Items.RemoveAt(1);
            }

            v_age = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["age"]);
            growthRate = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["Grw"]);
            v_trms = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["term"]);
            Cterm = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["Cterm"]);
            v_sa = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["sa"]);
            v_gender = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["gender"]);
            v_curr = Convert.ToString(dst_dt.Tables[0].Rows[0]["V_Currency"]);
            v_smoker = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["Smoker"]);
            V_Freq = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["frequency"]);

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


            if (chk_pw.Checked == true)
            {
                pw = 1;

                if (txtwPlanyear1.Text.Trim() == "")
                {
                    lblerror.Text = "Partial withdrawal Year cannot be Blank!";
                    lblerror.Visible = true;
                    txtwPlanyear1.Focus();
                    return;
                }
                if (txtwAmount1.Text.Trim() == "")
                {
                    lblerror.Text = "Partial withdrawal Amount cannot be Blank!";
                    lblerror.Visible = true;
                    txtwAmount1.Focus();
                    return;
                }

                if (txtwPlanyear1.Text.Trim() != "")
                {
                    pw1 = Convert.ToInt32(txtwPlanyear1.Text);
                    withdrawal1 = Convert.ToDouble(txtwAmount1.Text.Replace(",", string.Empty));
                }

                if (txtwPlanyear2.Text.Trim() != "")
                {
                    if (txtwAmount2.Text.Trim() == "")
                    {
                        lblerror.Text = "Partial withdrawal Amount cannot be Blank!";
                        lblerror.Visible = true;
                        txtwAmount2.Focus();
                        return;
                    }
                    pw2 = Convert.ToInt32(txtwPlanyear2.Text);
                    withdrawal2 = Convert.ToDouble(txtwAmount2.Text.Replace(",", string.Empty));
                }

                if (txtwPlanyear3.Text.Trim() != "")
                {
                    if (txtwAmount3.Text.Trim() == "")
                    {
                        lblerror.Text = "Partial withdrawal Amount cannot be Blank!";
                        lblerror.Visible = true;
                        txtwAmount3.Focus();
                        return;
                    }
                    pw3 = Convert.ToInt32(txtwPlanyear3.Text);
                    withdrawal3 = Convert.ToDouble(txtwAmount3.Text.Replace(",", string.Empty));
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

            rw = 0;
            freq = 0;
            regwAmt = 0;
            regwNo = 0;
            regYear = 0;

            if (chk_rw.Checked == true)
            {

                if (txtRegWYear.Text.Trim() == "")
                {
                    lblerror.Text = "Starting Year of Regular withdrawal cannot be Blank!";
                    lblerror.Visible = true;
                    txtRegWYear.SelectedIndex = 0;
                    txtRegWYear.Focus();
                    return;
                }

                if (Convert.ToInt32(l_frequency2.SelectedValue) == 0)
                {
                    lblerror.Text = "Frequency of Regular withdrawal cannot be Blank!";
                    lblerror.Visible = true;
                    l_frequency2.SelectedIndex = 0;
                    return;
                }

                if (txtRegwAmount.Text.Trim() == "")
                {
                    lblerror.Text = "Regular withdrawal amount cannot be Blank!";
                    lblerror.Visible = true;
                    txtRegwAmount.Focus();
                    return;
                }
                if (txtregWNo.Text.Trim() == "")
                {
                    lblerror.Text = "Total Number of Regular withdrawal cannot be Blank!";
                    lblerror.Visible = true;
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
                regwAmt = Convert.ToDouble(txtRegwAmount.Text.Replace(",", string.Empty));
                regwNo = Convert.ToInt32(txtregWNo.Text);
                regYear = Convert.ToInt32(txtRegWYear.Text);
                freq = Convert.ToInt32(l_frequency2.SelectedValue);
            }
            else
            {
                rw = 0;
                freq = 0;
                regwAmt = 0;
                regwNo = 0;
                regYear = 0;
            }

            if (chk_pw.Checked == true)
            {

                try
                {



                    pw1 = 0;
                    withdrawal1 = 0;
                    pw2 = 0;
                    withdrawal2 = 0;
                    pw3 = 0;
                    withdrawal3 = 0;



                    if (txtwPlanyear1.Text.Trim() != "")
                    {
                        pw1 = Convert.ToInt32(txtwPlanyear1.Text);
                        withdrawal1 = Convert.ToDouble(txtwAmount1.Text);
                    }

                    if (txtwPlanyear2.Text.Trim() != "")
                    {

                        pw2 = Convert.ToInt32(txtwPlanyear2.Text);
                        withdrawal2 = Convert.ToDouble(txtwAmount2.Text);
                    }

                    if (txtwPlanyear3.Text.Trim() != "")
                    {

                        pw3 = Convert.ToInt32(txtwPlanyear3.Text);
                        withdrawal3 = Convert.ToDouble(txtwAmount3.Text);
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
                    { }


                    myconnection_4.Open();
                    prod_sqry_4 = "";
                    prod_sqry_4 = "insert into tbl_withdrawal(pw,year1,year2,year3,amount1,amount2,amount3,date1,date2,date3,plan_id) values(1," + pw1 + " ," + pw2 + "," + pw3 + "," + withdrawal1 + "," + withdrawal2 + "," + withdrawal3 + ",'" + Pwdate1 + "','" + Pwdate2 + "','" + Pwdate3 + "' ," + Convert.ToDouble(lblplanid.Text) + ")";

                    prod_mCmmd_4 = new OleDbCommand(prod_sqry_4, myconnection_4);
                    prod_mCmmd_4.ExecuteNonQuery();
                    myconnection_4.Close();
                    prod_mCmmd_4.Cancel();
                }
                catch (Exception ex)
                {

                }
            }


            if (chk_rw.Checked == true)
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
                prod_sqry_4 = "insert into tbl_regular(rw,amount,frequency,startdate,startyear,no_withdraw,plan_id) values(1," + Convert.ToInt32(txtRegwAmount.Text) + " ,'" + Convert.ToString(l_frequency2.Text) + "','" + Rwdate + "'," + Convert.ToInt32(txtRegWYear.Text) + "," + Convert.ToInt32(txtregWNo.Text) + "," + Convert.ToInt32(lblplanid.Text) + ")";
                prod_mCmmd_4 = new OleDbCommand(prod_sqry_4, myconnection_4);
                prod_mCmmd_4.ExecuteNonQuery();
                myconnection_4.Close();
                prod_mCmmd_4.Cancel();
            }

        }
        catch
        {

        }
        //salman 3 feb 2023
        //new
        //string cconn1 = ConfigurationManager.ConnectionStrings["Microsoft_Jet_OLEDB"].ConnectionString;
        //string cconn = cconn1 + physicalPath3 + " ";
        // old
        string cconn = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + physicalPath3 + " ";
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
        if (chk_edu.Checked == true)
        {


            prod_sqry_4 = "";


            edu = 1;
            int rcount = GridConfrence.Rows.Count;
            int cyear = System.DateTime.Now.Year;

            if (rcount < 1)
            {
                chk_edu.Checked = false;
                btnIllustrate.Enabled = false;
                lbl_err.Text = "Please check education option ";
                lbl_err.Visible = true;
                Session["edu"] = "1";
                dg_fund20.DataSource = null;
                dg_fund20.DataBind();
                //dg_age.DataSource = null;
                //dg_age.DataBind();
            }


            cyear = System.DateTime.Now.Year;




            if (rcount >= 1)
            {

                for (int i = 0; i <= rcount - 1; i++)
                {
                    if (i == 0)
                    {
                        edu1 = 1;
                        try
                        {

                            EduWAmt1 = Convert.ToDouble(GridConfrence.Rows[0].Cells[5].Text) * (Math.Pow((1 + Convert.ToDouble(GridConfrence.Rows[0].Cells[6].Text) / 100), (Convert.ToDouble(GridConfrence.Rows[0].Cells[2].Text) - cyear)));
                            syear1 = Convert.ToInt32(GridConfrence.Rows[0].Cells[2].Text) - cyear + 1;
                            Eyear1 = Convert.ToInt32(GridConfrence.Rows[0].Cells[3].Text) - cyear + 1;
                            index1 = (1 + Convert.ToDouble(Convert.ToDouble(GridConfrence.Rows[0].Cells[6].Text) / 100));
                            Syearchild1 = Convert.ToInt32(GridConfrence.Rows[0].Cells[2].Text);
                            Eyearchild1 = Convert.ToInt32(GridConfrence.Rows[0].Cells[3].Text);
                            prod_sqry_4 = "insert into tbl_education(plan_id,name,sdate,edate,frequency,indexation,amount) values(" + Convert.ToInt32(lblplanid.Text) + ",'" + (GridConfrence.Rows[0].Cells[1].Text) + "','" + GridConfrence.Rows[0].Cells[2].Text + "','" + GridConfrence.Rows[0].Cells[3].Text + "','Yearly'," + GridConfrence.Rows[0].Cells[6].Text + "," + GridConfrence.Rows[0].Cells[5].Text + ")";
                        }
                        catch
                        {

                        }

                    }


                    if (i == 1)
                    {
                        edu2 = 1;
                        try
                        {

                            EduWAmt2 = Convert.ToDouble(GridConfrence.Rows[1].Cells[5].Text) * (Math.Pow((1 + Convert.ToDouble(GridConfrence.Rows[1].Cells[6].Text) / 100), (Convert.ToDouble(GridConfrence.Rows[1].Cells[2].Text) - cyear)));
                            syear2 = Convert.ToInt32(GridConfrence.Rows[1].Cells[2].Text) - cyear + 1;
                            Eyear2 = Convert.ToInt32(GridConfrence.Rows[1].Cells[3].Text) - cyear + 1;
                            index2 = (1 + Convert.ToDouble(Convert.ToDouble(GridConfrence.Rows[1].Cells[6].Text) / 100));
                            Syearchild2 = Convert.ToInt32(GridConfrence.Rows[1].Cells[2].Text);
                            Eyearchild2 = Convert.ToInt32(GridConfrence.Rows[1].Cells[3].Text);
                            prod_sqry_4 = "insert into tbl_education(plan_id,name,sdate,edate,frequency,indexation,amount) values(" + Convert.ToInt32(lblplanid.Text) + ",'" + (GridConfrence.Rows[1].Cells[1].Text) + "','" + GridConfrence.Rows[1].Cells[2].Text + "','" + GridConfrence.Rows[1].Cells[3].Text + "','Yearly'," + GridConfrence.Rows[1].Cells[6].Text + "," + GridConfrence.Rows[1].Cells[5].Text + ")";
                        }
                        catch
                        {

                        }

                    }


                    if (i == 2)
                    {
                        edu3 = 1;
                        try
                        {

                            EduWAmt3 = Convert.ToDouble(GridConfrence.Rows[2].Cells[5].Text) * (Math.Pow((1 + Convert.ToDouble(GridConfrence.Rows[2].Cells[6].Text) / 100), (Convert.ToDouble(GridConfrence.Rows[2].Cells[2].Text) - cyear)));
                            syear3 = Convert.ToInt32(GridConfrence.Rows[2].Cells[2].Text) - cyear + 1;
                            Eyear3 = Convert.ToInt32(GridConfrence.Rows[2].Cells[3].Text) - cyear + 1;
                            index3 = (1 + Convert.ToDouble(Convert.ToDouble(GridConfrence.Rows[2].Cells[6].Text) / 100));
                            Syearchild3 = Convert.ToInt32(GridConfrence.Rows[2].Cells[2].Text);
                            Eyearchild3 = Convert.ToInt32(GridConfrence.Rows[2].Cells[3].Text);
                            prod_sqry_4 = "insert into tbl_education(plan_id,name,sdate,edate,frequency,indexation,amount) values(" + Convert.ToInt32(lblplanid.Text) + ",'" + (GridConfrence.Rows[2].Cells[1].Text) + "','" + GridConfrence.Rows[2].Cells[2].Text + "','" + GridConfrence.Rows[2].Cells[3].Text + "','Yearly'," + GridConfrence.Rows[2].Cells[6].Text + "," + GridConfrence.Rows[2].Cells[5].Text + ")";
                        }
                        catch
                        {

                        }
                    }

                    if (i == 3)
                    {
                        edu4 = 1;
                        try
                        {

                            EduWAmt4 = Convert.ToDouble(GridConfrence.Rows[3].Cells[5].Text) * (Math.Pow((1 + Convert.ToDouble(GridConfrence.Rows[3].Cells[6].Text) / 100), (Convert.ToDouble(GridConfrence.Rows[3].Cells[2].Text) - cyear)));
                            syear4 = Convert.ToInt32(GridConfrence.Rows[3].Cells[2].Text) - cyear + 1;
                            Eyear4 = Convert.ToInt32(GridConfrence.Rows[3].Cells[3].Text) - cyear + 1;
                            index4 = (1 + Convert.ToDouble(Convert.ToDouble(GridConfrence.Rows[3].Cells[6].Text) / 100));
                            Syearchild4 = Convert.ToInt32(GridConfrence.Rows[3].Cells[2].Text);
                            Eyearchild4 = Convert.ToInt32(GridConfrence.Rows[3].Cells[3].Text);
                            prod_sqry_4 = "insert into tbl_education(plan_id,name,sdate,edate,frequency,indexation,amount) values(" + Convert.ToInt32(lblplanid.Text) + ",'" + (GridConfrence.Rows[3].Cells[1].Text) + "','" + GridConfrence.Rows[3].Cells[2].Text + "','" + GridConfrence.Rows[3].Cells[3].Text + "','Yearly'," + GridConfrence.Rows[3].Cells[6].Text + "," + GridConfrence.Rows[3].Cells[5].Text + ")";
                        }
                        catch
                        {

                        }

                    }
                    myconnection_4.Open();
                    prod_mCmmd_4 = new OleDbCommand(prod_sqry_4, myconnection_4);
                    prod_mCmmd_4.ExecuteNonQuery();
                    myconnection_4.Close();
                    prod_mCmmd_4.Cancel();



                }



            }
        }



        btnIllustrate.Enabled = true;

        dg_fund20.DataSource = null;
        dg_fund20.DataBind();
        //dg_age.DataSource = null;
        //dg_age.DataBind();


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



        try
        {
            if (V_Freq == 0)
            {
                dst_fund20 = hello.cal_contribution_IdikharSecureSingle("SP+", 0, Convert.ToDouble(my_contr.Text), v_curr, V_Freq, v_trms, v_age, v_gender, v_smoker, growthRate, v_sa, Nation_discount, pw, pw1, pw2, pw3, withdrawal1, withdrawal2, withdrawal3, rw, regYear, regwNo, regwAmt, freq, Woc, ci, ptd, hcb, adb, atpd, fib, 0, ci_amt, ptd_amt, hcb_amt, adb_amt, atpd_amt, fib_amt, fib_term, p_load, 0, 0, 0, 0, 0, pptd_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, edu, edu1, EduWAmt1, syear1, Eyear1, Syearchild1, Eyearchild1, index1, edu2, EduWAmt2, syear2, Eyear2, Syearchild2, Eyearchild2, index2, edu3, EduWAmt3, syear3, Eyear3, Syearchild3, Eyearchild3, index3, edu4, EduWAmt4, syear4, Eyear4, Syearchild4, Eyearchild4, index4, non_resident, Cterm);

            }
            else
            {
                dst_fund20 = hello.cal_contribution_IdikharSecure("SP+", 0, Convert.ToDouble(my_contr.Text), v_curr, V_Freq, v_trms, v_age, v_gender, v_smoker, growthRate, v_sa, Nation_discount, pw, pw1, pw2, pw3, withdrawal1, withdrawal2, withdrawal3, rw, regYear, regwNo, regwAmt, freq, Woc, ci, ptd, hcb, adb, atpd, fib, 0, ci_amt, ptd_amt, hcb_amt, adb_amt, atpd_amt, fib_amt, fib_term, p_load, 0, 0, 0, 0, 0, pptd_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, edu, edu1, EduWAmt1, syear1, Eyear1, Syearchild1, Eyearchild1, index1, edu2, EduWAmt2, syear2, Eyear2, Syearchild2, Eyearchild2, index2, edu3, EduWAmt3, syear3, Eyear3, Syearchild3, Eyearchild3, index3, edu4, EduWAmt4, syear4, Eyear4, Syearchild4, Eyearchild4, index4, non_resident, Cterm);

            }

        }
        catch
        {
        }

        lblerror.Text = "";

        try
        {



            if (hello.Fund_bool == true)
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
                lblerror.Text = "Funds are not able to sustain. Please increase Contribution amount.";
                lblerror.Visible = true;



                btnIllustrate.Enabled = false;
                //dg_age.DataSource = null;
                //dg_age.DataBind();
                dg_fund20.DataSource = null;
                dg_fund20.DataBind();
                return;
            }
            else if (hello.PW_bool == true)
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

                lblerror.Text = "Please increase  partial withdrawal amount";
                lblerror.Visible = true;

                btnIllustrate.Enabled = false;
                //dg_age.DataSource = null;
                //dg_age.DataBind();
                dg_fund20.DataSource = null;
                dg_fund20.DataBind();
                return;
            }
            else if (hello.RW_bool == true)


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

                lblerror.Text = "Please increase  Regular withdrawal amount";
                lblerror.Visible = true;
                //dg_age.DataSource = null;
                //dg_age.DataBind();
                dg_fund20.DataSource = null;
                dg_fund20.DataBind();
                return;
            }
            else if (hello.RW_bool_Decrease == true)
            {
                btnIllustrate.Enabled = false;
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

                lblerror.Text = "Please decrease  Regular withdrawal amount";
                lblerror.Visible = true;
                //dg_age.DataSource = null;
                //dg_age.DataBind();
                dg_fund20.DataSource = null;
                dg_fund20.DataBind();
                return;
            }
            else if (hello.PW_bool_Decrease == true)
            {
                btnIllustrate.Enabled = false;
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

                lblerror.Text = "Please decrease  Partial withdrawal amount";
                lblerror.Visible = true;
                //dg_age.DataSource = null;
                //dg_age.DataBind();
                dg_fund20.DataSource = null;
                dg_fund20.DataBind();
                return;
            }

        }
        catch
        {
        }
        MultiView2.SetActiveView(View1);
        DataTable dtFund20 = new DataTable();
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
                for (int i = 0; i <= dst_fund20.Tables[0].Rows.Count - 1; i++)
                {
                    drFund20 = dtFund20.NewRow();

                    drFund20["PolicyYear"] = Convert.ToInt32(dst_fund20.Tables[0].Rows[i][0]);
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


        }

        catch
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
        }



        try
        {

            if (dst_fund20.Tables[1].Rows.Count > 0)
            {
                for (int i = 0; i <= dst_fund20.Tables[1].Rows.Count - 1; i++)
                {
                    drFund100 = dtFund100.NewRow();

                    drFund100["PolicyYear"] = Convert.ToInt32(dst_fund20.Tables[1].Rows[i][0]);
                    drFund100["ContributionPaid"] = Convert.ToDouble((double)dst_fund20.Tables[1].Rows[i][1]).ToString("#,##0");
                    drFund100["FundValue"] = Convert.ToDouble((double)dst_fund20.Tables[1].Rows[i][2]).ToString("#,##0");
                    drFund100["CashValue"] = Convert.ToDouble((double)dst_fund20.Tables[1].Rows[i][3]).ToString("#,##0");

                    dtFund100.Rows.Add(drFund100);


                }
                //dg_age.DataSource = dtFund100;
                //dg_age.DataBind();
            }
            else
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
            }


        }
        catch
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
        }

        //if (Session["rw"] == "1")
        //{

        //    try
        //    {
        //        //myconnection_4.Open();
        //        //prod_sqry_4 = "";
        //        //prod_sqry_4 = "update hyat set  lockdata=1 where ill_id=" + Convert.ToDouble(lblplanid.Text) + "";
        //        //prod_mCmmd_4 = new OleDbCommand(prod_sqry_4, myconnection_4);
        //        //prod_mCmmd_4.ExecuteNonQuery();
        //        //myconnection_4.Close();
        //        //prod_mCmmd_4.Cancel();
        //    }
        //    catch (Exception ex)
        //    {
        //        lblerror.Visible = true;
        //        lblerror.Text = ex.ToString();
        //    }

        //    Session["rw"] = null;
        //}
        //else if (Session["pw"] == "1")
        //{

        //    try
        //    {
        //        //myconnection_4.Open();
        //        //prod_sqry_4 = "";
        //        //prod_sqry_4 = "update hyat set  lockdata=1 where ill_id=" + Convert.ToDouble(lblplanid.Text) + "";
        //        //prod_mCmmd_4 = new OleDbCommand(prod_sqry_4, myconnection_4);
        //        //prod_mCmmd_4.ExecuteNonQuery();
        //        //myconnection_4.Close();
        //        //prod_mCmmd_4.Cancel();
        //    }
        //    catch (Exception ex)
        //    {
        //        lblerror.Visible = true;
        //        lblerror.Text = ex.ToString();
        //    }
        //    Session["pw"] = null;
        //}
        //else if (Session["edu"] == "1")
        //{
        //    try
        //    {
        //        //myconnection_4.Open();
        //        //prod_sqry_4 = "";
        //        //prod_sqry_4 = "update hyat set  lockdata=1 where ill_id=" + Convert.ToDouble(lblplanid.Text) + "";
        //        //prod_mCmmd_4 = new OleDbCommand(prod_sqry_4, myconnection_4);
        //        //prod_mCmmd_4.ExecuteNonQuery();
        //        //myconnection_4.Close();
        //        //prod_mCmmd_4.Cancel();
        //    }
        //    catch (Exception ex)
        //    {
        //        lblerror.Visible = true;
        //        lblerror.Text = ex.ToString();
        //    }

        //    Session["edu"] = null;
        //}

    }






    protected void btncal_Click(object sender, EventArgs e)
    {
        lblerror.Visible = false;
        lblerror.Text = "";
        int Nation_discount = 0, Nation_discount2 = 0;
        int joint_life = 0;
        string plan_code = "";
        double v_sa = 0;
        int v_age = 0;
        int v_gender = 0;
        int v_smoker = 0;
        int v_trms = 0;
        string v_curr = "";
        int V_Freq = 0;
        int growthRate = 0;
        int Woc = 0;
        int ci = 0;
        int ptd = 0;
        int hcb = 0;
        int adb = 0;

        int atpd = 0;
        int fib = 0;
        int Woc2 = 0;
        int ci2 = 0;
        int ptd2 = 0;
        int hcb2 = 0;
        int adb2 = 0;

        int atpd2 = 0;
        int fib2 = 0;
        int Woc_type = 0;
        double ci_amt = 0;
        double ptd_amt = 0;
        double hcb_amt = 0;
        double adb_amt = 0;
        double atpd_amt = 0;
        double fib_amt = 0;
        int fib_term = 0;
        double v_sa2 = 0;
        int v_age2 = 0;
        int v_gender2 = 0;
        int v_smoker2 = 0;
        double ci_amt2 = 0;
        double ptd_amt2 = 0;
        double hcb_amt2 = 0;
        double adb_amt2 = 0;
        double atpd_amt2 = 0;
        double fib_amt2 = 0;
        int fib_term2 = 0;
        int Syearchild1, Syearchild2, Syearchild3, Syearchild4;
        int Eyearchild1, Eyearchild2, Eyearchild3, Eyearchild4;
        double EduWAmt1, EduWAmt2, EduWAmt3, EduWAmt4;
        int syear1, syear2, syear3, syear4;
        int Eyear1, Eyear2, Eyear3, Eyear4;
        double index1, index2, index3, index4;
        int edu = 0;
        int edu1 = 0;
        int edu2 = 0;
        int edu3 = 0;
        int edu4 = 0;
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

        //salman 3 feb 2023
        //new
        //string cconn1 = ConfigurationManager.ConnectionStrings["Microsoft_Jet_OLEDB"].ConnectionString;
        //string cconn = cconn1 + physicalPath3 + " ";
        //old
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
            prod_sqry_4 = "Select * from  hyat where ill_id=" + Convert.ToDouble(lblplanid.Text) + " and lockdata=0 ";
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




        try
        {
            if (dst_dt.Tables[0].Rows.Count > 0)
            {







                v_age = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["age"]);

                growthRate = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["Grw"]);

                v_trms = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["term"]);

                v_sa = Convert.ToDouble(dst_dt.Tables[0].Rows[0]["sa"]);
                v_gender = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["gender"]);



                v_curr = Convert.ToString(dst_dt.Tables[0].Rows[0]["V_Currency"]);
                v_smoker = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["Smoker"]);
                V_Freq = Convert.ToInt16(dst_dt.Tables[0].Rows[0]["frequency"]);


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



                plan_code = Convert.ToString(dst_dt.Tables[0].Rows[0]["plan_code"]);

            }
        }
        catch
        {
        }

        if ((csv_amt.Text != "") && (csv_yr.Text != ""))
        {

            if (joint_life == 1)
            {
                if (v_age2 > v_age)
                {
                    if (Convert.ToInt32(csv_yr.Text) > (v_age + (100 - v_age2)))
                        lblerror.Text = "Input the age between " + Convert.ToString(20 + v_age) + "  and " + (v_age + (100 - v_age2)) + " ";
                    csv_yr.Text = Convert.ToString(v_age + (100 - v_age2));
                    csv_yr.Focus();
                    return;

                }
                else if (Convert.ToInt32(csv_yr.Text) < (v_age + 20))
                {
                    lblerror.Text = "Input the age between " + Convert.ToString(20 + v_age) + "  and " + (v_age + (100 - v_age2)) + " ";
                    csv_yr.Text = Convert.ToString(v_age + 20);
                    csv_yr.Focus();
                }

            }

            else
            {

                if (Convert.ToInt32(csv_yr.Text) < (v_age + 20))
                {
                    lblerror.Text = "Input the age between " + (20 + v_age) + " and 100";
                    csv_yr.Text = Convert.ToString(v_age + 20);
                    csv_yr.Focus();
                }
                else if (Convert.ToInt32(csv_yr.Text) > 100)
                {
                    lblerror.Text = "Input the age between " + (20 + v_age) + " and 100";
                    lblerror.Visible = true;
                    csv_yr.Text = Convert.ToString(v_age + 20);
                    csv_yr.Focus();
                }


            }
        }





        Idikharcalc hello = new Idikharcalc();

        dg_fund20.DataSource = null;
        dg_fund20.DataBind();
        //dg_age.DataSource = null;
        //dg_age.DataBind();
        int pw;
        int pw1, pw2, pw3;
        double withdrawal1, withdrawal2, withdrawal3;
        int rw;
        int regYear;
        int regwNo;
        double regwAmt;
        int freq;
        pw = 0;
        pw1 = 0;
        pw2 = 0;
        pw3 = 0;
        withdrawal1 = 0;
        withdrawal2 = 0;
        withdrawal3 = 0;

        if (chk_pw.Checked == true)
        {
            pw = 1;

            if (txtwPlanyear1.Text.Trim() == "")
            {

                lblerror.Text = "Partial withdrawal Year cannot be Blank!";
                lblerror.Visible = true;
                txtwPlanyear1.Focus();
                return;
            }
            if (txtwAmount1.Text.Trim() == "")
            {
                lblerror.Text = "Partial withdrawal Amount cannot be Blank!";
                lblerror.Visible = true;
                txtwAmount1.Focus();
                return;
            }

            if (txtwPlanyear1.Text.Trim() != "")
            {

                pw1 = Convert.ToInt32(txtwPlanyear1.Text);

                withdrawal1 = Convert.ToDouble(txtwAmount1.Text);
            }

            if (txtwPlanyear2.Text.Trim() != "")
            {
                if (txtwAmount2.Text.Trim() == "")
                {
                    lblerror.Text = "Partial withdrawal Amount cannot be Blank!";
                    lblerror.Visible = true;
                    txtwAmount2.Focus();
                    return;
                }
                pw2 = Convert.ToInt32(txtwPlanyear2.Text);
                withdrawal2 = Convert.ToDouble(txtwAmount2.Text);
            }

            if (txtwPlanyear3.Text.Trim() != "")
            {
                if (txtwAmount3.Text.Trim() == "")
                {
                    lblerror.Text = "Partial withdrawal Amount cannot be Blank!";
                    lblerror.Visible = true;
                    txtwAmount3.Focus();
                    return;
                }
                pw3 = Convert.ToInt32(txtwPlanyear3.Text);
                withdrawal3 = Convert.ToDouble(txtwAmount3.Text);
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


        rw = 0;
        freq = 0;
        regwAmt = 0;
        regwNo = 0;
        regYear = 0;

        if (chk_rw.Checked == true)
        {

            if (txtRegWYear.Text.Trim() == "")
            {
                lblerror.Text = "Starting Year of Regular withdrawal cannot be Blank!";
                lblerror.Visible = true;
                txtRegWYear.SelectedIndex = 0;
                txtRegWYear.Focus();
                return;
            }

            if (Convert.ToInt32(l_frequency2.SelectedValue) == 0)
            {
                lblerror.Text = "Frequency of Regular withdrawal cannot be Blank!";
                lblerror.Visible = true;
                l_frequency2.SelectedIndex = 0;
                return;
            }

            if (txtRegwAmount.Text.Trim() == "")
            {
                lblerror.Text = "Regular withdrawal amount cannot be Blank!";
                lblerror.Visible = true;
                txtRegwAmount.Focus();
                return;
            }


            rw = 1;
            regwAmt = Convert.ToDouble(txtRegwAmount.Text);
            regwNo = Convert.ToInt32(txtregWNo.Text);
            regYear = Convert.ToInt32(txtRegWYear.Text);
            freq = Convert.ToInt32(l_frequency2.SelectedValue);
        }
        else
        {
            rw = 0;
            freq = 0;
            regwAmt = 0;
            regwNo = 0;
            regYear = 0;
        }

        if (chk_edu.Checked == true)
        {


            edu = 1;
            int rcount = GridConfrence.Rows.Count;
            int cyear = System.DateTime.Now.Year;

            if (rcount < 1)
            {
                chk_edu.Checked = false;
                btnIllustrate.Enabled = false;
                lbl_err.Text = "Please check education option ";
                lbl_err.Visible = true;
                Session["edu"] = "1";
                dg_fund20.DataSource = null;
                dg_fund20.DataBind();
                //dg_age.DataSource = null;
                //dg_age.DataBind();
            }


            cyear = System.DateTime.Now.Year;




            if (rcount >= 1)
            {

                for (int i = 0; i <= rcount - 1; i++)
                {
                    if (i == 0)
                    {
                        edu1 = 1;
                        try
                        {

                            EduWAmt1 = Convert.ToDouble(GridConfrence.Rows[0].Cells[5].Text) * (Math.Pow((1 + Convert.ToDouble(GridConfrence.Rows[0].Cells[6].Text) / 100), (Convert.ToDouble(GridConfrence.Rows[0].Cells[2].Text) - cyear)));
                            syear1 = Convert.ToInt32(GridConfrence.Rows[0].Cells[2].Text) - cyear + 1;
                            Eyear1 = Convert.ToInt32(GridConfrence.Rows[0].Cells[3].Text) - cyear + 1;
                            index1 = (1 + Convert.ToDouble(Convert.ToDouble(GridConfrence.Rows[0].Cells[6].Text) / 100));
                            Syearchild1 = Convert.ToInt32(GridConfrence.Rows[0].Cells[2].Text);
                            Eyearchild1 = Convert.ToInt32(GridConfrence.Rows[0].Cells[3].Text);
                        }
                        catch
                        {

                        }

                    }


                    if (i == 1)
                    {
                        edu2 = 1;
                        try
                        {

                            EduWAmt2 = Convert.ToDouble(GridConfrence.Rows[1].Cells[5].Text) * (Math.Pow((1 + Convert.ToDouble(GridConfrence.Rows[1].Cells[6].Text) / 100), (Convert.ToDouble(GridConfrence.Rows[1].Cells[2].Text) - cyear)));
                            syear2 = Convert.ToInt32(GridConfrence.Rows[1].Cells[2].Text) - cyear + 1;
                            Eyear2 = Convert.ToInt32(GridConfrence.Rows[1].Cells[3].Text) - cyear + 1;
                            index2 = (1 + Convert.ToDouble(Convert.ToDouble(GridConfrence.Rows[1].Cells[6].Text) / 100));
                            Syearchild2 = Convert.ToInt32(GridConfrence.Rows[1].Cells[2].Text);
                            Eyearchild2 = Convert.ToInt32(GridConfrence.Rows[1].Cells[3].Text);
                        }
                        catch
                        {

                        }

                    }


                    if (i == 2)
                    {
                        edu3 = 1;
                        try
                        {

                            EduWAmt3 = Convert.ToDouble(GridConfrence.Rows[2].Cells[5].Text) * (Math.Pow((1 + Convert.ToDouble(GridConfrence.Rows[2].Cells[6].Text) / 100), (Convert.ToDouble(GridConfrence.Rows[2].Cells[2].Text) - cyear)));
                            syear3 = Convert.ToInt32(GridConfrence.Rows[2].Cells[2].Text) - cyear + 1;
                            Eyear3 = Convert.ToInt32(GridConfrence.Rows[2].Cells[3].Text) - cyear + 1;
                            index3 = (1 + Convert.ToDouble(Convert.ToDouble(GridConfrence.Rows[2].Cells[6].Text) / 100));
                            Syearchild3 = Convert.ToInt32(GridConfrence.Rows[2].Cells[2].Text);
                            Eyearchild3 = Convert.ToInt32(GridConfrence.Rows[2].Cells[3].Text);
                        }
                        catch
                        {

                        }
                    }
                    if (i == 3)
                    {
                        edu4 = 1;
                        try
                        {

                            EduWAmt4 = Convert.ToDouble(GridConfrence.Rows[3].Cells[5].Text) * (Math.Pow((1 + Convert.ToDouble(GridConfrence.Rows[3].Cells[6].Text) / 100), (Convert.ToDouble(GridConfrence.Rows[3].Cells[2].Text) - cyear)));
                            syear4 = Convert.ToInt32(GridConfrence.Rows[3].Cells[2].Text) - cyear + 1;
                            Eyear4 = Convert.ToInt32(GridConfrence.Rows[3].Cells[3].Text) - cyear + 1;
                            index4 = (1 + Convert.ToDouble(Convert.ToDouble(GridConfrence.Rows[3].Cells[6].Text) / 100));
                            Syearchild4 = Convert.ToInt32(GridConfrence.Rows[3].Cells[2].Text);
                            Eyearchild4 = Convert.ToInt32(GridConfrence.Rows[3].Cells[3].Text);
                        }
                        catch
                        {

                        }

                    }





                }



            }
        }


        // string cconn = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + physicalPath3 + " ";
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


        try
        {

            //csv_prem.Text = Convert.ToString(hello.cal_Encashment_IdikharSecure("SP+", 0, Convert.ToDouble(tb_min.Text), v_curr, V_Freq, v_trms, v_age, v_gender, v_smoker, growthRate, v_sa, Nation_discount, pw, pw1, pw2, pw3, withdrawal1, withdrawal2, withdrawal3, rw, regYear, regwNo, regwAmt, freq, Woc, ci, ptd, hcb, adb, atpd, fib, 0, ci_amt, ptd_amt, hcb_amt, adb_amt, atpd_amt, fib_amt, fib_term, p_load, 0, 0, 0, 0, 0, 0, 0, pptd_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, edu, edu1, EduWAmt1, syear1, Eyear1, Syearchild1, Eyearchild1, index1, edu2, EduWAmt2, syear2, Eyear2, Syearchild2, Eyearchild2, index2, edu3, EduWAmt3, syear3, Eyear3, Syearchild3, Eyearchild3, index3, edu4, EduWAmt4, syear4, Eyear4, Syearchild4, Eyearchild4, index4, Convert.ToInt32(csv_yr.Text), Convert.ToDouble(csv_amt.Text), 1000, non_resident));
            //csv_prem.Text = Convert.ToString(hello.cal_Encashment_IdikharSecure("SP+", 0, Convert.ToDouble(csv_prem.Text) - 1000, v_curr, V_Freq, v_trms, v_age, v_gender, v_smoker, growthRate, v_sa, Nation_discount, pw, pw1, pw2, pw3, withdrawal1, withdrawal2, withdrawal3, rw, regYear, regwNo, regwAmt, freq, Woc, ci, ptd, hcb, adb, atpd, fib, 0, ci_amt, ptd_amt, hcb_amt, adb_amt, atpd_amt, fib_amt, fib_term, p_load, 0, 0, 0, 0, 0, 0, 0, pptd_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, edu, edu1, EduWAmt1, syear1, Eyear1, Syearchild1, Eyearchild1, index1, edu2, EduWAmt2, syear2, Eyear2, Syearchild2, Eyearchild2, index2, edu3, EduWAmt3, syear3, Eyear3, Syearchild3, Eyearchild3, index3, edu4, EduWAmt4, syear4, Eyear4, Syearchild4, Eyearchild4, index4, Convert.ToInt32(csv_yr.Text), Convert.ToDouble(csv_amt.Text), 100, non_resident));
            //csv_prem.Text = Convert.ToString(hello.cal_Encashment_IdikharSecure("SP+", 0, Convert.ToDouble(csv_prem.Text) - 100, v_curr, V_Freq, v_trms, v_age, v_gender, v_smoker, growthRate, v_sa, Nation_discount, pw, pw1, pw2, pw3, withdrawal1, withdrawal2, withdrawal3, rw, regYear, regwNo, regwAmt, freq, Woc, ci, ptd, hcb, adb, atpd, fib, 0, ci_amt, ptd_amt, hcb_amt, adb_amt, atpd_amt, fib_amt, fib_term, p_load, 0, 0, 0, 0, 0, 0, 0, pptd_load, 0, 0, 0, 0, 0, 0, 0, 0, 0, edu, edu1, EduWAmt1, syear1, Eyear1, Syearchild1, Eyearchild1, index1, edu2, EduWAmt2, syear2, Eyear2, Syearchild2, Eyearchild2, index2, edu3, EduWAmt3, syear3, Eyear3, Syearchild3, Eyearchild3, index3, edu4, EduWAmt4, syear4, Eyear4, Syearchild4, Eyearchild4, index4, Convert.ToInt32(csv_yr.Text), Convert.ToDouble(csv_amt.Text), 3, non_resident));
            //my_contr.Text = csv_prem.Text;
            //calc();

        }
        catch
        {

        }
    }


    protected void Menu1_MenuItemClick(object sender, MenuEventArgs e)
    {

    }
    protected void MultiView1_ActiveViewChanged(object sender, EventArgs e)
    {

    }
    protected void txtRegwStartdate_TextChanged(object sender, EventArgs e)
    {

    }

    protected void btnadd_Click(object sender, EventArgs e)
    {
        try
        {
            int chk_int, cur_int, rcount = 0;
            cur_int = 51 - Convert.ToInt32(cmb_fsyr.Text);
            if (string.IsNullOrEmpty(txt_cnme.Text))
            {
                lbl_err.Text = "Child's Name cannot leave blank";
                txt_cnme.Focus();
                return;
            }
            if (string.IsNullOrEmpty(cmb_freq.Text))
            {
                lbl_err.Text = "Frequency cannot leave blank";
                cmb_freq.Focus();
                return;
            }

            if (string.IsNullOrEmpty(txt_famt.Text))
            {
                lbl_err.Text = "Amount cannot leave blank";
                txt_famt.Focus();
                return;

            }

            if (string.IsNullOrEmpty(txt_eprd.Text))
            {
                lbl_err.Text = "Duration of education cannot leave blank";
                txt_eprd.Focus();
                return;

            }

            if (Convert.ToInt32(txt_eprd.Text) == 0)
            {
                lbl_err.Text = "Duration of education value cannot be 0";
                txt_eprd.Focus();
                return;

            }

            if (Convert.ToInt32(txt_eprd.Text) > Convert.ToInt32(cur_int))
            {
                lbl_err.Text = "Duration of education should be equal or less then " + cur_int;
                txt_eprd.Text = " 0";
                txt_eprd.Focus();
                return;

            }

            chk_int = 51;
            cur_int = chk_int - Convert.ToInt32(cmb_fsyr.Text);
            int mterm, cyear, maxyr = 0;
            mterm = Convert.ToInt16(lblterm.Text);
            cyear = System.DateTime.Now.Year;
            maxyr = cyear + mterm;
            rcount = 0;

            try
            {
                DataTable dt = new DataTable();
                dt.Columns.Add(new DataColumn("RowNumber", System.Type.GetType("System.String")));
                dt.Columns.Add(new DataColumn("Name", System.Type.GetType("System.String")));
                dt.Columns.Add(new DataColumn("Sdate", System.Type.GetType("System.String")));
                dt.Columns.Add(new DataColumn("Edate", System.Type.GetType("System.String")));
                dt.Columns.Add(new DataColumn("Frequency", System.Type.GetType("System.String")));
                dt.Columns.Add(new DataColumn("Amt", System.Type.GetType("System.String")));
                dt.Columns.Add(new DataColumn("Index", System.Type.GetType("System.String")));
                dt.Columns.Add(new DataColumn("delete", System.Type.GetType("System.String")));

                if (GridConfrence.Rows.Count >= 4)
                {
                    btnadd.Enabled = false;
                    return;
                }

                if (GridConfrence.Rows.Count == 0)
                {
                    DataRow dr;
                    dr = dt.NewRow();
                    dr["RowNumber"] = GridConfrence.Rows.Count + 1;
                    dr["Name"] = (txt_cnme.Text.Trim());
                    dr["Sdate"] = txtbox_yr1.Text;
                    dr["Edate"] = txtbox_yr2.Text;
                    dr["Frequency"] = "Yearly";
                    dr["Amt"] = txt_famt.Text;
                    dr["Index"] = Convert.ToDouble(txt_indx.Text);
                    dr["delete"] = GridConfrence.Rows.Count + 1;
                    dt.Rows.Add(dr);
                    GridConfrence.DataSource = dt;
                    GridConfrence.DataBind();
                    Session["Education"] = dt;
                }
                else
                {

                    dt = (DataTable)Session["Education"];
                    DataRow dr;
                    dr = dt.NewRow();
                    dr["RowNumber"] = GridConfrence.Rows.Count + 1;
                    dr["Name"] = (txt_cnme.Text.Trim());
                    dr["Sdate"] = txtbox_yr1.Text;
                    dr["Edate"] = txtbox_yr2.Text;
                    dr["Frequency"] = "Yearly";
                    dr["Amt"] = txt_famt.Text;
                    dr["Index"] = Convert.ToDouble(txt_indx.Text);
                    dr["delete"] = GridConfrence.Rows.Count + 1;
                    dt.Rows.Add(dr);
                    Session["Education"] = dt;
                    GridConfrence.DataSource = dt;
                    GridConfrence.DataBind();

                }

                txt_cnme.Text = "";
                txt_famt.Text = "";
                //txt_eprd.Text = "";
                txtbox_yr1.Text = "";
                cmb_fsyr.SelectedIndex = -1;
                txtbox_yr1.Text = Convert.ToString(Convert.ToInt32(DateTime.Now.Year.ToString()) + Convert.ToInt32((cmb_fsyr.SelectedItem.Value.ToString())) - 1);


            }
            catch (Exception ex)
            {

            }


            Clear_All_Field();
            cmb_fsyr.SelectedIndex = -1;
            txt_eprd.SelectedIndex = -1;
            txt_cnme.Focus();




        }

        catch
        {

        }


    }

    protected void txtbox_yr2_TextChanged(object sender, EventArgs e)
    {

    }

    public void Opennewwindow(System.Web.UI.WebControls.WebControl Opener, String PagePath)
    {
        string Clientscript;
        Clientscript = "window.open('" + PagePath + "')";
        Opener.Attributes.Add("Onclick", Clientscript);
    }

    protected void GridConfrence_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        btnIllustrate.Enabled = false;
        try
        {


            int intEditId;
            intEditId = Convert.ToInt32(e.CommandArgument.ToString().Trim());
            DataTable dt = new DataTable();
            dt = (DataTable)Session["Education"];
            dt.Rows.RemoveAt(intEditId - 1);

            int i;

            for (i = 0; i < dt.Rows.Count - 1; i++)
            {
                dt.Rows[i][0] = i + 1;
            }


            GridConfrence.DataSource = dt;
            GridConfrence.DataBind();
            Session["Education"] = dt;
            GridConfrence.Visible = true;

        }
        catch (Exception ex)
        {

        }
    }
    protected void tb_min_TextChanged(object sender, EventArgs e)
    {
        tb_min.Text = Convert.ToDouble(Convert.ToDouble(tb_min.Text.Replace(",", string.Empty))).ToString("#,##0");
    }

    protected void btncalculate_Click(object sender, EventArgs e)
    {
        calc();
    }
}
