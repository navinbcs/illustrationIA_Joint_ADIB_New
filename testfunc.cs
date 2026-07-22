using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for testfunc
/// </summary>
public class testfunc
{
    public testfunc()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public DataSet cal_contributionNew(string Plan_code, int joint, double v_prem, string currency, int frequency, int v_trms, int v_age, int v_age2, int v_gndr, int v_gndr2, int v_smoker, int v_smoker2, double growth, double v_sa, double v_sa2, int Nation_discount, int Nation_discount2, int pw, int pw1, int pw2, int pw3, double withdrawal1, double withdrawal2, double withdrawal3, int rw, int regYear, int regwNo, double regwAmt, int freq, int woc, int ci, int ptd, int hcb, int adb, int atpd, int fib, int woc_type, double ci_sa, double ptd_sa, double hcb_sa, double adb_sa, double atpd_sa, double fib_sa, int fib_term, double ci_sa2, double ptd_sa2, double hcb_sa2, double adb_sa2, double atpd_sa2, double fib_sa2, int fib_term2, double Pload, double Qload, double P2load, double Q2load, double pwocLoad, double qwocload, double p2wocLoad, double q2wocload, double Pciload, double Qciload, double P2ciload, double Q2ciload, double Pptdload, double qptdload, double P2ptdload, double q2ptdload, double pHcbload, double qHcbload, double p2Hcbload, double q2Hcbload, double pAdbload, double qAdbload, double p2Adbload, double q2Adbload, double pAtpdload, double qAtpdload, double p2Atpdload, double q2Atpdload, double pfibload, double qfibload, double p2fibload, double q2fibload, Boolean bln_Non_Resident, int Cterm)
    {


        Nation_discount = 0;
        Nation_discount2 = 0;
        PW_bool = false;
        RW_bool = false;
        Fund_bool = false;

        double premium = 0;
        double v_freq = frequency;
        double v_csv = 0;
        double my_fvtopup = 0;
        int age5 = 0;
        int test_age;
        DataSet ds1 = new DataSet();
        DataSet ds2 = new DataSet();
        DataSet dsFund = new DataSet();
        DataSet ds_PBR = new DataSet();
        // int P_MON=0 ;
        // int P_MON=0 ;
        int egw_cnt;
        int age_incr = 0;
        int reg_Sar_cnt = 0;
        int regw_cnt = 0;
        int age_flag = 0;
        double Rwithdrwal;
        double Rwithdrwal_Sar = 0;
        Boolean bln_sust = false;
        string Query_str = "";
        double v_grth = 0;


        int p_mon = 0, p_mon2 = 0;

        int dst_count = 0;
        double my_fv0 = 0;
        double v_fund19y;
        double tot_prem = 0;
        //  double v_prem = 0;
        double my_prem = 0;
        //double woc_c =0;
        double ci_c = 0;
        double ci_c2 = 0;

        double adb_c = 0;
        double adb_c2 = 0;

        double hcb_c = 0;
        double hcb_c2 = 0;
        double ad_c = 0;
        double ad_c2 = 0;

        double fib_c = 0;
        double fib_c2 = 0;

        double ptd_c = 0;
        double ptd_c2 = 0;

        int prem_incr = 0;
        double woc_chr = 0;
        double woc_chr2 = 0;

        int p_age = 0;
        double ec_chrg = 0;
        double mort_c = 0;
        double mort_c2 = 0;

        int i = 0;
        int my_age = 0;
        int my_age2 = 0;
        double v_mort = 0;
        double v_mort2 = 0;
        double V_WAK = 0;
        double V_WAK2 = 0;
        double V_RWAK = 0;
        double V_RWAK2 = 0;
        double invst_c = 0;
        double my_fv = 0;
        double my_fv2 = 0;
        Boolean bln_load = false;
        double ann_prem = 0;
        double ann_prem2 = 0;

        double donation = 0;
        double donation_Mort = 0;
        double donation_Ci = 0;
        double donation_Ptd = 0;
        double donation_Woc = 0;
        double donation_Woc2 = 0;
        double donation_Fib = 0;
        double donation_adb = 0;
        double donation_ad = 0;
        double donation_hcb = 0;
        double donation_Mort2 = 0;
        double donation_Ci2 = 0;
        double donation_Ptd2 = 0;
        double donation_Fib2 = 0;
        double donation_adb2 = 0;
        double donation_ad2 = 0;
        double donation_hcb2 = 0;
        double Total_Donation = 0;


        double p = 0;
        double q = 0;
        double p2 = 0;
        double q2 = 0;
        double v_ptd = 0;
        double v_ptd2 = 0;
        double v_FIB = 0;
        double v_FIB2 = 0;
        double v_adb = 0;
        double v_adb2 = 0;
        double v_HCB2 = 0;
        double v_HCB = 0;
        double v_ad2 = 0;
        double v_ad = 0;
        double v_ac = 0;
        double v_ac2 = 0;
        double v_ac310 = 0;
        double ac_years = 0;
        double ec_chrg12 = 0;
        double ec_chrg3 = 0;
        double ec_chrg45 = 0;
        double ec_chrg67 = 0;
        double ec_year = 0;
        double my_adc = 0;
        double my_sar = 0;
        double min_prem = 0;
        double v_woc = 0;
        double v_woc2 = 0;
        double pwoc = 0;
        double p2woc = 0;
        double qwoc = 0;
        double q2woc = 0;

        double pci = 0;
        double qci = 0;
        double pci2 = 0;
        double qci2 = 0;
        double v_ci2 = 0;
        double v_ci = 0;
        double pHcb = 0;
        double p2Hcb = 0;

        double qHcb = 0;
        double q2Hcb = 0;
        double pAdb = 0;
        double qAdb = 0;
        double p2Adb = 0;
        double q2Adb = 0;
        double pAD = 0;
        double p2AD = 0;
        double pfib = 0;
        double qfib = 0;
        double p2fib = 0;
        double q2fib = 0;
        double qAD = 0;
        double q2AD = 0;
        int H = 1;
        int H1 = 0;
        double pptd = 0;
        double qptd = 0;
        double p2ptd = 0;
        double q2ptd = 0;
        double v_fib_sa = 0;
        double v_fib_sa2 = 0;
        double del_total = 0;
        string v_curr;
        v_curr = currency;
        int V_Freq = frequency;


        double NetCharge = 0;

        double PBR_Month = 0;

        double PV_Contribution = 0;
        double PV_Mortality = 0;

        DataTable dt = new DataTable("Fund20");
        dt.Columns.Add(new DataColumn("p_age", typeof(int)));
        dt.Columns.Add(new DataColumn("tot_prem", typeof(double)));
        dt.Columns.Add(new DataColumn("Fundvalue", typeof(double)));
        dt.Columns.Add(new DataColumn("Encashment", typeof(double)));
        dt.Columns.Add(new DataColumn("Mortality", typeof(double)));
        dt.Columns.Add(new DataColumn("Donation", typeof(double)));
        dt.Columns.Add(new DataColumn("DeathBenefit", typeof(double)));
        dt.Columns.Add(new DataColumn("SurrenderRate", typeof(double)));
        dt.Columns.Add(new DataColumn("TotalDonation", typeof(double)));
        //dt.Columns.Add(new DataColumn("TotalMortality", typeof(double)));
        dt.Columns.Add(new DataColumn("NetCharge", typeof(double)));



        DataTable dt2 = new DataTable("Fund100");
        dt2.Columns.Add(new DataColumn("p_age", typeof(int)));
        dt2.Columns.Add(new DataColumn("tot_prem", typeof(double)));
        dt2.Columns.Add(new DataColumn("Fundvalue", typeof(double)));
        dt2.Columns.Add(new DataColumn("Encashment", typeof(double)));
        dt2.Columns.Add(new DataColumn("Mortality", typeof(double)));
        dt2.Columns.Add(new DataColumn("Donation", typeof(double)));
        dt2.Columns.Add(new DataColumn("DeathBenefit", typeof(double)));
        dt2.Columns.Add(new DataColumn("SurrenderRate", typeof(double)));
        dt2.Columns.Add(new DataColumn("TotalDonation", typeof(double)));
        //dt2.Columns.Add(new DataColumn("TotalMortality", typeof(double)));
        dt2.Columns.Add(new DataColumn("NetCharge", typeof(double)));
        dt2.Columns.Add(new DataColumn("PBR", typeof(double)));




        del_total = Convert.ToDouble(v_prem) * V_Freq * v_trms;

        if ((v_curr == "AED") && (v_sa >= 3000001) && bln_Non_Resident == false)
        {
            p = (((Pload / 100) - (0.1 + (Nation_discount == 1 ? 0.25 : 0))));
            q = Qload / (1000 * 12);
        }

        else if ((v_curr == "USD") && (v_sa >= 816438) && bln_Non_Resident == false)
        {
            p = (((Pload / 100) - (0.1 + (Nation_discount == 1 ? 0.25 : 0))));
            q = Qload / (1000 * 12);
        }
        else
        {
            p = (((Pload / 100) - (0 + (Nation_discount == 1 ? 0.25 : 0))));
            q = Qload / (1000 * 12);
        }

        //        '*****************************************************************************************
        //'  Joint Life
        //'*****************************************************************************************
        if (joint == 1)
        {

            if ((v_curr == "AED") && (v_sa2 >= 3000001))
            {
                p2 = (((P2load / 100) - (0.1 + (Nation_discount2 == 1 ? 0.25 : 0))));
                q2 = Q2load / (1000 * 12);
            }

            else if ((v_curr == "USD") && (v_sa2 >= 816438))
            {
                p2 = (((P2load / 100) - (0.1 + (Nation_discount2 == 1 ? 0.25 : 0))));
                q2 = Q2load / (1000 * 12);
            }
            else
            {
                p2 = (((P2load / 100) - (0 + (Nation_discount2 == 1 ? 0.25 : 0))));
                q2 = Q2load / (1000 * 12);
            }

        }

        //'*****************************************************************************************
        if (ci == 1)
        {
            pci = (Pciload / 100);
            qci = Qciload / (1000 * 12);
            pci2 = (P2ciload / 100);
            qci2 = Q2ciload / (1000 * 12);
        }
        if (adb == 1)
        {
            pAdb = (pAdbload / 100);
            qAdb = qAdbload / (1000 * 12);
            p2Adb = (p2Adbload / 100);
            q2Adb = q2Adbload / (1000 * 12);
        }
        if (atpd == 1)
        {
            pAD = (pAtpdload / 100);
            qAD = qAtpdload / (1000 * 12);
            p2AD = (p2Atpdload / 100);
            q2AD = q2Atpdload / (1000 * 12);
        }
        if (hcb == 1)
        {
            pHcb = (pHcbload / 100);
            qHcb = 0;
            p2Hcb = (p2Hcbload / 100);
            q2Hcb = 0;
        }








        if (woc == 1)
        {


            if ((v_curr == "AED") && (del_total >= 3000001) && bln_Non_Resident == false)
            {
                pwoc = (((pwocLoad / 100) - (0.1 + (Nation_discount == 1 ? 0.25 : 0))));
                qwoc = qwocload / 12;

                p2woc = (((p2wocLoad / 100) - (0.1 + (Nation_discount2 == 1 ? 0.25 : 0))));
                q2woc = q2wocload / 12;
            }
            else if ((v_curr == "USD") && (del_total >= 816438) && bln_Non_Resident == false)
            {
                pwoc = (((pwocLoad / 100) - (0.1 + (Nation_discount == 1 ? 0.25 : 0))));
                qwoc = qwocload / 12;

                p2woc = (((p2wocLoad / 100) - (0.1 + (Nation_discount2 == 1 ? 0.25 : 0))));
                q2woc = q2wocload / 12;
            }
            else
            {
                pwoc = (((pwocLoad / 100) - (0 + (Nation_discount == 1 ? 0.25 : 0))));
                qwoc = qwocload / 12;
                p2woc = (((p2wocLoad / 100) - (0 + (Nation_discount2 == 1 ? 0.25 : 0))));
                q2woc = q2wocload / 12;
            }
        }


        if (ptd == 1)
        {


            if (Pptdload > 0 || qptdload > 0)
            {
                bln_load = true;

            }

            if (P2ptdload > 0 || q2ptdload > 0)
            {
                bln_load = true;

            }



            if ((v_curr == "AED") && (ptd_sa >= 3000001) && bln_Non_Resident == false)
            {
                pptd = (((Pptdload / 100) - (0.1 + (Nation_discount == 1 ? 0.25 : 0))));
                qptd = qptdload / (1000 * 12);
            }
            else if ((v_curr == "USD") && (ptd_sa >= 816438) && bln_Non_Resident == false)
            {
                pptd = (((Pptdload / 100) - (0.1 + (Nation_discount == 1 ? 0.25 : 0))));
                qptd = qptdload / (1000 * 12);
            }
            else
            {
                pptd = (((Pptdload / 100) - (0 + (Nation_discount == 1 ? 0.25 : 0))));
                qptd = qptdload / (1000 * 12);
            }




        }


        if ((v_curr == "AED") && (ptd_sa2 >= 3000001))
        {
            p2ptd = (((P2ptdload / 100) - (0.1 + (Nation_discount2 == 1 ? 0.25 : 0))));
            q2ptd = q2ptdload / (1000 * 12);
        }
        else if ((v_curr == "USD") && (ptd_sa2 >= 816438))
        {
            p2ptd = (((P2ptdload / 100) - (0.1 + (Nation_discount2 == 1 ? 0.25 : 0))));
            q2ptd = q2ptdload / (1000 * 12);
        }
        else
        {
            p2ptd = (((P2ptdload / 100) - (0 + (Nation_discount2 == 1 ? 0.25 : 0))));
            q2ptd = q2ptdload / (1000 * 12);
        }


        if (fib == 1)
        {

            if ((v_curr == "AED") && ((fib_term * 12 * fib_sa) >= 3000001) && bln_Non_Resident == false)
            {
                pfib = (((pfibload / 100) - (0.1 + (Nation_discount == 1 ? 0.25 : 0))));
                qfib = qfibload / (1000 * 12);
            }
            else if ((v_curr == "USD") && ((fib_term * 12 * fib_sa) >= 816438) && bln_Non_Resident == false)
            {
                pfib = (((pfibload / 100) - (0.1 + (Nation_discount == 1 ? 0.25 : 0))));
                qfib = qfibload / (1000 * 12);
            }
            else
            {
                pfib = (((pfibload / 100) - (0 + (Nation_discount == 1 ? 0.25 : 0))));
                qfib = qfibload / (1000 * 12);
            }

            if (pfibload > 0 || qfibload > 0)
            {
                bln_load = true;

            }

            if (p2fibload > 0 || q2fibload > 0)
            {
                bln_load = true;

            }




        }


        if ((v_curr == "AED") && ((fib_term2 * 12 * fib_sa2) >= 3000001))
        {
            p2fib = (((p2fibload / 100) - (0.1 + (Nation_discount2 == 1 ? 0.25 : 0))));
            q2fib = q2fibload / (1000 * 12);
        }
        else if ((v_curr == "USD") && ((fib_term2 * 12 * fib_sa2) >= 816438))
        {
            p2fib = (((p2fibload / 100) - (0.1 + (Nation_discount2 == 1 ? 0.25 : 0))));
            q2fib = q2fibload / (1000 * 12);
        }
        else
        {
            p2fib = (((p2fibload / 100) - (0 + (Nation_discount2 == 1 ? 0.25 : 0))));
            q2fib = q2fibload / (1000 * 12);
        }

        v_grth = Math.Pow((1 + (growth * .01)), 0.08333333333333) - 1;
        if ((v_gndr == 0) && (v_smoker == 0))
        {
            Query_str = "SELECT AGE,MORT ,CI,PTD,WOC,ADB,FIB,HCB,TI,WAK, MONS,atpd,RWAK,CIM_SUP FROM rates,MONS where AGE >=" + v_age + " order by AGE,MONS";
        }

        else if ((v_gndr == 1) && (v_smoker == 0))
        {
            Query_str = "SELECT AGE,MORTF ,CIF,PTDF,WOCF,ADBF,FIBF,HCBF,TIF,WAK, MONS,atpdf,RWAK,CIF_SUP FROM rates,MONS where AGE >=" + v_age + " order by AGE,MONS";
        }

        else if ((v_gndr == 1) && (v_smoker == 1))
        {
            Query_str = "SELECT AGE,MORTFS ,CIFS,PTDFS,WOCFS,ADBFS,FIBFS,HCBFS,TIFS,WAK, MONS,atpdfs,RWAK,CIFS_SUP FROM rates,MONS where AGE >=" + v_age + " order by AGE,MONS";
        }
        else if ((v_gndr == 0) && (v_smoker == 1))
        {
            Query_str = "SELECT AGE,MORTS ,CIS,PTDS,WOCS,ADBS,FIBS,HCBS,TIS ,WAK, MONS,atpds,RWAK,CIMS_SUP FROM rates,MONS where AGE >=" + v_age + " order by AGE,MONS";
        }

        ds1 = new DataSet();
        ds1 = obj_DBaccess_Hyat.viewDataset(Query_str);

        // bln_fl = True


        if (joint == 1)
        {
            Query_str = "";


            if ((v_gndr2 == 0) && (v_smoker2 == 0))
            {
                Query_str = "SELECT AGE,MORT ,CI,PTD,WOC,ADB,FIB,HCB,TI,WAK, MONS,atpd,RWAK,CIM_SUP FROM rates,MONS where AGE >=" + v_age2 + " order by AGE,MONS";
            }

            else if ((v_gndr2 == 1) && (v_smoker2 == 0))
            {
                Query_str = "SELECT AGE,MORTF ,CIF,PTDF,WOCF,ADBF,FIBF,HCBF,TIF,WAK, MONS,atpdf,RWAK,CIF_SUP FROM rates,MONS where AGE >=" + v_age2 + " order by AGE,MONS";
            }

            else if ((v_gndr2 == 1) && (v_smoker2 == 1))
            {
                Query_str = "SELECT AGE,MORTFS ,CIFS,PTDFS,WOCFS,ADBFS,FIBFS,HCBFS,TIFS,WAK, MONS,atpdfs,RWAK,CIFS_SUP FROM rates,MONS where AGE >=" + v_age2 + " order by AGE,MONS";
            }
            else if ((v_gndr2 == 0) && (v_smoker2 == 1))
            {
                Query_str = "SELECT AGE,MORTS ,CIS,PTDS,WOCS,ADBS,FIBS,HCBS,TIS ,WAK, MONS,atpds,RWAK,CIMS_SUP FROM rates,MONS where AGE >=" + v_age2 + " order by AGE,MONS";
            }

            ds2 = new DataSet();
            ds2 = obj_DBaccess_Hyat.viewDataset(Query_str);
        }

        if (joint == 1)
        {
            if (v_age >= v_age2)
            {
                dst_count = ds1.Tables[0].Rows.Count - 1;
            }

            else
            {
                dst_count = ds2.Tables[0].Rows.Count - 1;
            }
        }
        else
        {
            dst_count = ds1.Tables[0].Rows.Count - 1;
        }


        try
        {
            Query_str = "";
            Query_str = "select Ryear,Rmonth,Rate from PBR_Discount_Master   order by Ryear,Rmonth";
            ds_PBR = new DataSet();
            ds_PBR = obj_DBaccess_Hyat.viewDatasetSQL(Query_str);

        }
        catch
        {

        }

        if ((Plan_code == "ULPS") || (Plan_code == "LULPS"))
        {
            //rashid changed on 16Mar26
            v_ac = 0.85;  //allocation multiplier
            v_ac2 = 1;
            ac_years = 5;    //guard for how many years
            ec_chrg12 = 0.11;   //est. charge rate yrs 1-5
            ec_chrg3 = 0.11;     //not in use
            ec_chrg45 = 0.11;     //not in use
            ec_chrg67 = 0;      //not in use
            ec_year = 6;      //not in use

            if (currency == "USD")
            {
                my_adc = 11;  //admin charge per month (AED 20)
            }
            else
            {
                my_adc = 20; //admin charge per month (AED 40)
            }

        }

        else if ((Plan_code == "ULP+") || (Plan_code == "LULP+"))
        {

            v_ac = 0.0;
            v_ac2 = 1;
            v_ac310 = 0.95;
            ac_years = 2;
            ec_chrg12 = 0;
            ec_chrg3 = 0;
            ec_chrg45 = 0;
            ec_chrg67 = 0;


            if (currency == "USD")
            {
                my_adc = 11;
            }
            else
            {
                my_adc = 40;
            }


        }


        ann_prem2 = v_prem * frequency;

        for (i = 0; i <= dst_count; i++)
        {

            my_age = Convert.ToInt32(ds1.Tables[0].Rows[i][0]);
            v_mort = Convert.ToDouble((double)ds1.Tables[0].Rows[i][1] / 12);
            V_WAK = Convert.ToDouble(ds1.Tables[0].Rows[i][9]);
            V_WAK2 = Convert.ToDouble(ds1.Tables[0].Rows[i][9]);
            p_mon = Convert.ToInt32(ds1.Tables[0].Rows[i][10]);
            V_RWAK = Convert.ToDouble(ds1.Tables[0].Rows[i][12]);
            p_age = Convert.ToInt32(Math.Truncate((double)(i / 12)) + 1);


            if ((Plan_code == "ULP+") || (Plan_code == "LULP+"))
            {
                v_ci = Convert.ToDouble((double)ds1.Tables[0].Rows[i][2] / 12);
            }
            else
            {
                v_ci = Convert.ToDouble((double)ds1.Tables[0].Rows[i][2] / 12);
            }


            v_ptd = Convert.ToDouble((double)ds1.Tables[0].Rows[i][3] / 12);
            v_FIB = Convert.ToDouble((double)ds1.Tables[0].Rows[i][6] / 12);
            v_woc = Convert.ToDouble((double)ds1.Tables[0].Rows[i][4] / 12);
            v_adb = Convert.ToDouble((double)ds1.Tables[0].Rows[i][5] / 12);
            v_ad = Convert.ToDouble((double)ds1.Tables[0].Rows[i][11] / 12);
            try
            {
                v_HCB = Convert.ToDouble((double)ds1.Tables[0].Rows[i][7] / 12);
            }
            catch
            {
            }


            if (joint == 1)
            {
                my_age2 = Convert.ToInt32(ds2.Tables[0].Rows[i][0]);
                v_mort2 = Convert.ToDouble((double)ds2.Tables[0].Rows[i][1] / 12);

                if ((Plan_code == "ULP+") || (Plan_code == "LULP+"))
                {
                    v_ci2 = Convert.ToDouble((double)ds2.Tables[0].Rows[i][2] / 12);
                }
                else
                {
                    v_ci2 = Convert.ToDouble((double)ds2.Tables[0].Rows[i][2] / 12);
                }

                v_ptd2 = Convert.ToDouble((double)ds2.Tables[0].Rows[i][3] / 12);
                v_FIB2 = Convert.ToDouble((double)ds2.Tables[0].Rows[i][6] / 12);
                v_woc2 = Convert.ToDouble((double)ds2.Tables[0].Rows[i][4] / 12);
                v_adb2 = Convert.ToDouble((double)ds2.Tables[0].Rows[i][5] / 12);
                v_HCB2 = Convert.ToDouble((double)ds2.Tables[0].Rows[i][7] / 12);
                p_mon2 = Convert.ToInt32((int)ds2.Tables[0].Rows[i][10] / 12);
                v_ad2 = Convert.ToDouble((double)ds2.Tables[0].Rows[i][11] / 12);
                V_RWAK2 = Convert.ToDouble((double)ds2.Tables[0].Rows[i][12]);

            }









            if (p_age <= Cterm)
            {
                if ((frequency == 2) && (p_mon == 1 || p_mon == 7))
                {
                    my_prem = v_prem;
                    tot_prem = tot_prem + v_prem;
                }
                else if ((frequency == 2) && (p_mon != 1 || p_mon != 7))
                {
                    my_prem = 0;
                }

                if (frequency == 1 && p_mon > 1)
                {
                    my_prem = 0;
                }

                else if (frequency == 1 && p_mon == 1)
                {
                    my_prem = v_prem;
                    tot_prem = tot_prem + v_prem;
                }

                if ((frequency == 4) && (p_mon == 1 || p_mon == 4 || p_mon == 7 || p_mon == 10))
                {
                    my_prem = v_prem;
                    tot_prem = tot_prem + v_prem;
                }
                else if (frequency == 4 && (p_mon != 1 || p_mon != 4 || p_mon != 7 || p_mon != 10))
                {
                    my_prem = 0;
                }
                if (frequency == 12)
                {
                    my_prem = v_prem;
                    tot_prem = tot_prem + v_prem;
                }
            }


            else
            {
                my_prem = 0;
            }

            // Allocation Charge

            if ((p_age <= ac_years) && (my_prem > 0) && (p_age > 1))
            {
                my_prem = v_prem * v_ac;
            }




            if ((Plan_code == "ULP+") || (Plan_code == "LULP+"))
            {

                if ((p_age >= 3) && (p_age <= 10) && (my_prem > 0))
                {
                    my_prem = v_prem * v_ac310;

                }
            }


            if (p_age <= v_trms)
            {
                if ((frequency == 2) && (p_mon == 1 || p_mon == 7))
                {
                    NetCharge = NetCharge + (v_prem - my_prem);
                }


                else if (frequency == 1 && p_mon == 1)
                {
                    NetCharge = NetCharge + (v_prem - my_prem);
                }

                if ((frequency == 4) && (p_mon == 1 || p_mon == 4 || p_mon == 7 || p_mon == 10))
                {
                    NetCharge = NetCharge + (v_prem - my_prem);
                }

                if (frequency == 12)
                {
                    NetCharge = NetCharge + (v_prem - my_prem);
                }
            }




            ann_prem = v_prem * frequency;


            if ((p_age <= 5))
            {


                ec_chrg = (ann_prem2 * ec_chrg12) / 12;

            }

            else
            {

                ec_chrg = 0;
            }






            double w_amt = 0;

            if (currency == "USD")
            {
                w_amt = 136000000;
            }

            else
            {
                w_amt = 600000000;
            }

            del_total = v_prem * frequency * v_trms;



            if (woc == 1)
            {

                if ((v_trms - p_age) >= 0)
                {
                    if (frequency == 12)
                    {

                        woc_chr = (((Math.Min((del_total - (v_prem * (i + 1))), w_amt) * v_woc) * (1 + pwoc) + ((Math.Min((del_total - (v_prem * (i + 1))), w_amt) / 1000) * qwoc))) * (1 + V_RWAK);
                        woc_chr2 = (((Math.Min((del_total - (v_prem * (i + 1))), w_amt) * v_woc2) * (1 + p2woc) + ((Math.Min((del_total - (v_prem * (i + 1))), w_amt) / 1000) * q2woc))) * (1 + V_RWAK2);
                        donation_Woc = (((Math.Min((del_total - (v_prem * (i + 1))), w_amt) * v_woc) * (1 + pwoc) + ((Math.Min((del_total - (v_prem * (i + 1))), w_amt) / 1000) * qwoc)));
                        donation_Woc2 = (((Math.Min((del_total - (v_prem * (i + 1))), w_amt) * v_woc2) * (1 + p2woc) + ((Math.Min((del_total - (v_prem * (i + 1))), w_amt) / 1000) * q2woc)));



                    }
                    else if (frequency == 1)
                    {
                        woc_chr = ((Math.Min((del_total - (v_prem * p_age)), w_amt) * v_woc) * (1 + pwoc) + ((Math.Min((del_total - (v_prem * p_age)), w_amt) / 1000) * qwoc)) * (1 + V_RWAK);
                        woc_chr2 = ((Math.Min((del_total - (v_prem * p_age)), w_amt) * v_woc2) * (1 + p2woc) + ((Math.Min((del_total - (v_prem * p_age)), w_amt) / 1000) * q2woc)) * (1 + V_RWAK2);
                        donation_Woc = ((Math.Min((del_total - (v_prem * p_age)), w_amt) * v_woc) * (1 + pwoc) + ((Math.Min((del_total - (v_prem * p_age)), w_amt) / 1000) * qwoc));
                        donation_Woc2 = ((Math.Min((del_total - (v_prem * p_age)), w_amt) * v_woc2) * (1 + p2woc) + ((Math.Min((del_total - (v_prem * p_age)), w_amt) / 1000) * q2woc));



                    }
                    else if (frequency == 2)
                    {

                        woc_chr = ((Math.Min((del_total - (v_prem * H)), w_amt) * v_woc) * (1 + pwoc) + ((Math.Min((del_total - (v_prem * H)), w_amt) / 1000) * qwoc)) * (1 + V_RWAK);
                        woc_chr2 = ((Math.Min((del_total - (v_prem * H)), w_amt) * v_woc2) * (1 + p2woc) + ((Math.Min((del_total - (v_prem * H)), w_amt) / 1000) * q2woc)) * (1 + V_RWAK2);
                        H1 = H1 + 1;
                        donation_Woc = ((Math.Min((del_total - (v_prem * H)), w_amt) * v_woc) * (1 + pwoc) + ((Math.Min((del_total - (v_prem * H)), w_amt) / 1000) * qwoc));
                        donation_Woc2 = ((Math.Min((del_total - (v_prem * H)), w_amt) * v_woc2) * (1 + p2woc) + ((Math.Min((del_total - (v_prem * H)), w_amt) / 1000) * q2woc));



                        if (H1 == 6)
                        {
                            H = H + 1;
                            H1 = 0;
                        }
                    }
                    else if (frequency == 4)
                    {
                        woc_chr = ((Math.Min((del_total - (v_prem * H)), w_amt) * v_woc) * (1 + pwoc) + ((Math.Min((del_total - (v_prem * H)), w_amt) / 1000) * qwoc)) * (1 + V_RWAK);
                        woc_chr2 = ((Math.Min((del_total - (v_prem * H)), w_amt) * v_woc2) * (1 + p2woc) + ((Math.Min((del_total - (v_prem * H)), w_amt) / 1000) * q2woc)) * (1 + V_RWAK2);
                        donation_Woc = ((Math.Min((del_total - (v_prem * H)), w_amt) * v_woc) * (1 + pwoc) + ((Math.Min((del_total - (v_prem * H)), w_amt) / 1000) * qwoc));
                        donation_Woc2 = ((Math.Min((del_total - (v_prem * H)), w_amt) * v_woc2) * (1 + p2woc) + ((Math.Min((del_total - (v_prem * H)), w_amt) / 1000) * q2woc));

                        H1 = H1 + 1;
                        if (H1 == 3)
                        {
                            H = H + 1;
                            H1 = 0;
                        }
                    }

                }
            }
            else
            {
                woc_chr = 0;
                woc_chr2 = 0;
            }


            if ((Plan_code == "ULP+") || (Plan_code == "LULP+"))
            {
                ci_c = (((ci_sa * v_ci) * (1 + pci)) + ((ci_sa) * qci)) * (1 + 0.05);
                ci_c2 = (((ci_sa2 * v_ci2) * (1 + pci2)) + ((ci_sa2) * qci2)) * (1 + 0.15);
            }
            else
            {
                ci_c = (((ci_sa * v_ci) * (1 + pci)) + ((ci_sa) * qci)) * (1 + V_RWAK);
                ci_c2 = (((ci_sa2 * v_ci2) * (1 + pci2)) + ((ci_sa2) * qci2)) * (1 + V_RWAK2);
            }

            ptd_c = (((ptd_sa * v_ptd) * (1 + pptd)) + ((ptd_sa) * qptd)) * (1 + V_RWAK);
            hcb_c = (((hcb_sa * v_HCB) * (1 + pHcb)) + ((hcb_sa) * qHcb)) * (1 + V_RWAK);
            adb_c = (((adb_sa * v_adb) * (1 + pAdb)) + ((adb_sa) * qAdb)) * (1 + V_RWAK);
            ad_c = (((atpd_sa * v_ad) * (1 + pAD)) + ((atpd_sa) * qAD)) * (1 + V_RWAK);




            v_fib_sa = Math.Max(((fib_term * 12) - i), 0) * fib_sa;
            v_fib_sa2 = Math.Max(((fib_term2 * 12) - i), 0) * fib_sa2;

            fib_c = (((v_fib_sa * v_FIB) * (1 + pfib)) + ((v_fib_sa) * qfib)) * (1 + V_RWAK);


            //-----------------------------------------------------------------




            if (pw == 1)
            {
                if ((p_age > pw3) && (pw3 > 0) && (p_mon >= 1))
                {
                    my_sar = (Math.Max(v_sa - my_fv0 - (withdrawal1 + withdrawal2 + withdrawal3), 0));
                }
                else if ((p_age == pw3) && (p_mon >= 2))
                {
                    my_sar = (Math.Max(v_sa - my_fv0 - (withdrawal1 + withdrawal2 + withdrawal3), 0));
                }
                else if ((p_age > pw2) && (pw2 > 0) && (p_mon >= 1))
                {
                    my_sar = (Math.Max(v_sa - my_fv0 - (withdrawal1 + withdrawal2), 0));
                }
                else if ((p_age == pw2) && (p_mon >= 2))
                {
                    my_sar = (Math.Max(v_sa - my_fv0 - (withdrawal1 + withdrawal2), 0));
                }
                else if (((p_age > pw1) && (pw1 > 0)) && (p_mon >= 1))
                {
                    my_sar = (Math.Max(v_sa - my_fv0 - withdrawal1, 0));
                }
                else if ((p_age == pw1) && (p_mon >= 2))
                {
                    my_sar = (Math.Max(v_sa - my_fv0 - (withdrawal1), 0));
                }

                else
                {
                    my_sar = (Math.Max(v_sa - my_fv0, 0));
                }
            }

            else
            {
                if ((p_age == 1) && (p_mon == 1))
                {
                    my_sar = (Math.Max(v_sa - v_prem, 0));
                }
                else
                {
                    my_sar = (Math.Max(v_sa - my_fv0, 0));
                }


            }


            if (rw == 1)
            {
                if ((p_age >= regYear) && (reg_Sar_cnt <= regwNo + 1))
                {
                    if ((reg_Sar_cnt == 0) && (regwNo >= 1))
                    {
                        reg_Sar_cnt = 1;
                        Rwithdrwal_Sar = Rwithdrwal_Sar + regwAmt;
                        if (freq == 12)
                        {
                            Rwithdrwal_Sar = 0;
                        }
                    }
                    else if ((reg_Sar_cnt > 0) && (regwNo >= 1))
                    {

                        if (freq == 12)
                        {
                            if ((p_mon == 1) && (p_age == regYear))
                            {
                                Rwithdrwal_Sar = 0;
                            }
                            else
                            {
                                reg_Sar_cnt = reg_Sar_cnt + 1;

                                if (reg_Sar_cnt > regwNo)
                                {
                                    Rwithdrwal_Sar = regwNo * regwAmt;
                                }
                                else
                                {
                                    Rwithdrwal_Sar = Rwithdrwal_Sar + regwAmt;
                                }
                            }

                            if (reg_Sar_cnt > regwNo)
                            {

                                Rwithdrwal_Sar = regwNo * regwAmt;
                            }

                        }
                        else if (freq == 4)
                        {
                            if (((p_mon == 2) || (p_mon == 5) || (p_mon == 8) || (p_mon == 11)) && (p_age != regYear))
                            {
                                reg_Sar_cnt = reg_Sar_cnt + 1;
                                if (reg_Sar_cnt > regwNo)
                                {
                                    Rwithdrwal_Sar = regwNo * regwAmt;
                                }
                                else
                                {
                                    Rwithdrwal_Sar = Rwithdrwal_Sar + regwAmt;
                                }

                            }
                            else if (((p_mon == 5) || (p_mon == 8) || (p_mon == 11)) && (p_age == regYear))
                            {
                                reg_Sar_cnt = reg_Sar_cnt + 1;
                                if (reg_Sar_cnt > regwNo)
                                {
                                    Rwithdrwal_Sar = regwNo * regwAmt;
                                }
                                else
                                {
                                    Rwithdrwal_Sar = Rwithdrwal_Sar + regwAmt;
                                }

                                if (reg_Sar_cnt > regwNo)
                                {
                                    Rwithdrwal_Sar = regwNo * regwAmt;
                                }

                            }


                        }
                        else if (freq == 2)
                        {




                            if (((p_mon == 2) || (p_mon == 8)) && (p_age != regYear))
                            {
                                reg_Sar_cnt = reg_Sar_cnt + 1;
                                if (reg_Sar_cnt > regwNo)
                                {
                                    Rwithdrwal_Sar = regwNo * regwAmt;
                                }
                                else
                                {
                                    Rwithdrwal_Sar = Rwithdrwal_Sar + regwAmt;
                                }
                            }


                            else if ((p_mon == 8) && (p_age == regYear))
                            {
                                reg_Sar_cnt = reg_Sar_cnt + 1;
                                if (reg_Sar_cnt > regwNo)
                                {
                                    Rwithdrwal_Sar = regwNo * regwAmt;
                                }
                                else
                                {
                                    Rwithdrwal_Sar = Rwithdrwal_Sar + regwAmt;
                                }
                                if (reg_Sar_cnt > regwNo)
                                {
                                    Rwithdrwal_Sar = regwNo * regwAmt;
                                }
                            }





                        }
                        else if (freq == 1)
                        {

                            if ((p_mon == 2) && (p_age != regYear))
                            {
                                reg_Sar_cnt = reg_Sar_cnt + 1;

                                if (reg_Sar_cnt > regwNo)
                                {
                                    Rwithdrwal_Sar = regwNo * regwAmt;
                                }
                                else
                                {
                                    Rwithdrwal_Sar = Rwithdrwal_Sar + regwAmt;
                                }
                            }
                            if (reg_Sar_cnt > regwNo)
                            {
                                Rwithdrwal_Sar = regwNo * regwAmt;
                            }
                        }



                    }


                }


                if ((reg_Sar_cnt == 1) && (p_mon == 1) && (p_age == regYear))
                {
                }
                else
                {
                    my_sar = (Math.Max(my_sar - Rwithdrwal_Sar, 0));
                }


            }


            my_fv0 = (my_prem + my_fv0) - my_adc - ec_chrg;
            mort_c = (((my_sar * v_mort) * (1 + p)) + ((my_sar) * q)) * (1 + V_WAK);

            NetCharge = NetCharge + my_adc + ec_chrg;

            if (p_mon == 1)
            {
                donation = 0;
            }


            donation_Ci = (((ci_sa * v_ci) * (1 + pci)) + ((ci_sa) * qci));
            donation_Ptd = (((ptd_sa * v_ptd) * (1 + pptd)) + ((ptd_sa) * qptd));
            donation_hcb = (((hcb_sa * v_HCB) * (1 + pHcb)) + ((hcb_sa) * qHcb));
            donation_adb = (((adb_sa * v_adb) * (1 + pAdb)) + ((adb_sa) * qAdb));
            donation_ad = (((atpd_sa * v_ad) * (1 + pAD)) + ((atpd_sa) * qAD));
            donation_Fib = (((v_fib_sa * v_FIB) * (1 + pfib)) + ((v_fib_sa) * qfib));
            donation_Mort = (((my_sar * v_mort) * (1 + p)) + ((my_sar / 1000) * (Qload / 12)));



            donation_Ci2 = (((ci_sa2 * v_ci2) * (1 + pci2)) + ((ci_sa2) * qci2));
            donation_Ptd2 = (((ptd_sa2 * v_ptd2) * (1 + p2ptd)) + ((ptd_sa2) * qptd));
            donation_hcb2 = (((hcb_sa2 * v_HCB2) * (1 + p2Hcb)) + ((hcb_sa2) * q2Hcb));
            donation_adb2 = (((adb_sa2 * v_adb2) * (1 + p2Adb)) + ((adb_sa2) * q2Adb));
            donation_ad2 = (((atpd_sa2 * v_ad2) * (1 + p2AD)) + ((atpd_sa2) * q2AD));
            donation_Fib2 = (((v_fib_sa2 * v_FIB2) * (1 + p2fib)) + ((v_fib_sa2) * q2fib));
            donation_Mort2 = (((v_sa2 * v_mort2) * (1 + p2)) + ((v_sa2 / 1000) * (q2 / 12)));


            if (my_age > 69)
            {
                donation_ad = 0;
                donation_hcb = 0;

            }

            if (my_age > 74)
            {
                donation_adb = 0;
                donation_Ptd = 0;
                donation_Woc = 0;


            }

            if (woc == 1)
            {

                if (woc_type == 0)
                {
                    woc_chr2 = 0;
                    donation_Woc2 = 0;
                }
                else if (woc_type == 1)
                {
                    donation_Woc = 0;
                    woc_chr = 0;
                }
            }
            else
            {

                woc_chr = 0;
                woc_chr2 = 0;
            }



            donation = donation + donation_Mort + donation_Woc + donation_ad + donation_adb + donation_Ci + donation_hcb + donation_Fib + donation_Ptd;




            Total_Donation = Total_Donation + (mort_c + woc_chr + ci_c + ptd_c + adb_c + hcb_c + fib_c + ad_c);


            if (joint == 1)
            {

                mort_c2 = (((v_sa2 * v_mort2) * (1 + p2)) + ((v_sa2) * q2)) * (1 + V_WAK2);
                ptd_c2 = (((ptd_sa2 * v_ptd2) * (1 + p2ptd)) + ((ptd_sa2) * q2ptd)) * (1 + V_RWAK2);
                ad_c2 = (((atpd_sa2 * v_ad2) * (1 + p2AD)) + ((atpd_sa2) * q2AD)) * (1 + V_RWAK2);
                hcb_c2 = (((hcb_sa2 * v_HCB2) * (1 + p2Hcb)) + ((hcb_sa2) * q2Hcb)) * (1 + V_RWAK2);
                adb_c2 = (((adb_sa2 * v_adb2) * (1 + p2Adb)) + ((adb_sa2) * q2Adb)) * (1 + V_RWAK2);
                fib_c2 = (((v_fib_sa2 * v_FIB2) * (1 + p2fib)) + ((v_fib_sa2) * q2fib)) * (1 + V_RWAK2);


                if (my_age2 > 74)
                {
                    adb_c2 = 0;
                    ptd_c2 = 0;
                    woc_chr2 = 0;
                }
                if (my_age > 69)
                {
                    ad_c = 0;
                }

                if (my_age2 > 69)
                {
                    ad_c2 = 0;
                }

                if (my_age > 74)
                {
                    adb_c = 0;
                    ptd_c = 0;
                    woc_chr = 0;

                }

                if (woc == 1)
                {

                    if (woc_type == 0)
                    {
                        woc_chr2 = 0;
                        donation_Woc2 = 0;
                    }
                    else if (woc_type == 1)
                    {
                        donation_Woc = 0;
                        woc_chr = 0;
                    }
                }
                else
                {

                    woc_chr = 0;
                    woc_chr2 = 0;
                }
                my_fv0 = Math.Max(my_fv0 - (mort_c + woc_chr + ci_c + ptd_c + adb_c + hcb_c + fib_c + ad_c + (mort_c2 + woc_chr2 + ci_c2 + ptd_c2 + adb_c2 + hcb_c2 + fib_c2 + ad_c2)), 0);

                if (p_age <= v_trms)
                {
                    //       NetCharge = NetCharge + ((my_sar * v_mort) * (1 + p) * +(my_sar * V_WAK) + (woc_chr / 1.15) + (ci_c / 1.15) + (ptd_c / 1.15) + (adb_c / 1.15) + (hcb_c / 1.15) + (fib_c / 1.15) + (ad_c / 1.15) + (woc_chr2 / 1.15) + (ci_c2 / 1.15) + (ptd_c2 / 1.15) + (adb_c2 / 1.15) + (hcb_c2 / 1.15) + (fib_c2 / 1.15) + (ad_c2 / 1.15) + ((v_sa2 * v_mort2) * (1 + p2)));

                    //       NetCharge = NetCharge + (mort_c) + mort_c2 + (woc_chr / 1.15) + (ci_c / 1.15) + (ptd_c / 1.15) + (adb_c / 1.15) + (hcb_c / 1.15) + (fib_c / 1.15) + (ad_c / 1.15) + (woc_chr2 / 1.15) + (ci_c2 / 1.15) + (ptd_c2 / 1.15) + (adb_c2 / 1.15) + (hcb_c2 / 1.15) + (fib_c2 / 1.15) + (ad_c2 / 1.15);
                    NetCharge = NetCharge + (mort_c) + mort_c2 + (woc_chr) + ci_c + (ptd_c) + (adb_c) + (hcb_c) + (fib_c) + (ad_c) + (woc_chr2) + (ci_c2) + (ptd_c2) + (adb_c2) + (hcb_c2) + (fib_c2) + (ad_c2);


                }




                if (my_age2 > 69)
                {

                    donation_ad2 = 0;
                    donation_hcb2 = 0;

                }

                if (my_age2 > 74)
                {

                    donation_adb2 = 0;
                    donation_Ptd2 = 0;
                    donation_Woc2 = 0;

                }



                donation = donation + donation_Mort2 + donation_Woc2 + donation_ad2 + donation_adb2 + donation_Ci2 + donation_hcb2 + donation_Fib2 + donation_Ptd2;
                Total_Donation = Total_Donation + (mort_c2 + woc_chr2 + ci_c2 + ptd_c2 + adb_c2 + hcb_c2 + fib_c2 + ad_c2);


            }

            else
            {
                if (my_age > 69)
                {
                    ad_c = 0;
                    ad_c2 = 0;
                }

                if (my_age > 74)
                {
                    adb_c = 0;
                    ptd_c = 0;
                    woc_chr = 0;

                    adb_c2 = 0;
                    ptd_c2 = 0;
                    woc_chr2 = 0;


                }


                if (woc == 1)
                {

                    if (woc_type == 0)
                    {
                        woc_chr2 = 0;
                    }
                    else if (woc_type == 1)
                    {
                        woc_chr = 0;
                    }
                }
                else
                {

                    woc_chr = 0;
                    woc_chr2 = 0;
                }
                my_fv0 = Math.Max(my_fv0 - (mort_c + woc_chr + ci_c + ptd_c + adb_c + hcb_c + fib_c + ad_c), 0);

                if (p_age <= v_trms)
                {

                    //       NetCharge = NetCharge + (mort_c) + (woc_chr / 1.15) + (ci_c / 1.15) + (ptd_c / 1.15) + (adb_c / 1.15) + (hcb_c / 1.15) + (fib_c / 1.15) + (ad_c / 1.15);

                    NetCharge = NetCharge + (mort_c) + (woc_chr) + (ci_c) + (ptd_c) + (adb_c) + (hcb_c) + (fib_c) + (ad_c);
                }



            }


            if ((p_age <= v_trms))
            {

                if ((frequency == 2) && (p_mon == 1 || p_mon == 7))
                {
                    PV_Contribution = PV_Contribution + (v_prem * Convert.ToDouble(ds_PBR.Tables[0].Rows[i][2]));
                }
                else if ((frequency == 1) && (p_mon == 1))
                {
                    PV_Contribution = PV_Contribution + (v_prem * Convert.ToDouble(ds_PBR.Tables[0].Rows[i][2]));
                }

                else if (frequency == 12)
                {
                    PV_Contribution = PV_Contribution + (v_prem * Convert.ToDouble(ds_PBR.Tables[0].Rows[i][2]));
                }

                if ((frequency == 4) && (p_mon == 1 || p_mon == 4 || p_mon == 7 || p_mon == 10))
                {

                    PV_Contribution = PV_Contribution + (v_prem * Convert.ToDouble(ds_PBR.Tables[0].Rows[i][2]));
                }


            }
            try
            {

                if (my_fv0 > 0)
                {



                    PV_Mortality = PV_Mortality + ((double)Math.Max((donation_Mort + donation_Woc + donation_ad + donation_adb + donation_Ci + donation_hcb + donation_Fib + donation_Ptd + donation_Mort2 + donation_Woc2 + donation_ad2 + donation_adb2 + donation_Ci2 + donation_hcb2 + donation_Fib2 + donation_Ptd2), 0) * Math.Max(Convert.ToDouble(ds_PBR.Tables[0].Rows[i][2]), 0));

                }
                else
                {
                    PV_Mortality = PV_Mortality;
                }

            }
            catch (Exception ex)
            {

            }


            //    invst_c = my_fv0 * (.01 / 12);

            //{
            // ***********************************************************
            //      Updates -Monthly IFMC  26/Apr/2022
            //.02/12   = 0.00166666666666667

            //*************************************************************
            //    invst_c = my_fv0 * (.01 / 12);

            invst_c = Math.Max((my_fv0 * 0.00166666666666667), 0);




            my_fv0 = (Math.Max(my_fv0 - invst_c, 0)) * (1 + v_grth);

            NetCharge = NetCharge + invst_c;


            if (rw == 1)
            {

                if ((p_age == regYear) && (p_mon == 1))
                {

                    if (Math.Max(((5 * my_fv) / 100), Math.Round((double)3500 / freq)) > (regwAmt * freq))
                    {
                        dsFund.Clear();
                        RW_bool = true;
                        break;
                    }
                    if (my_fv < (regwAmt * freq))
                    {
                        dsFund.Clear();
                        Fund_bool = true;
                        break;
                    }

                }

                if ((p_age >= regYear) && (regw_cnt < regwNo))
                {
                    if (freq == 12)
                    {
                        Rwithdrwal = regwAmt;
                        my_fvtopup = my_fvtopup - Rwithdrwal;
                        regw_cnt = regw_cnt + 1;
                    }
                    else if ((freq == 4) && ((p_mon == 1) || (p_mon == 4) || (p_mon == 7) || (p_mon == 10)))
                    {
                        Rwithdrwal = regwAmt;
                        my_fvtopup = my_fvtopup - Rwithdrwal;
                        regw_cnt = regw_cnt + 1;
                    }

                    else if ((freq == 2) && (p_mon == 1 || p_mon == 7))
                    {
                        Rwithdrwal = regwAmt;
                        my_fvtopup = my_fvtopup - Rwithdrwal;
                        regw_cnt = regw_cnt + 1;
                    }
                    else if ((freq == 1) && (p_mon == 1))
                    {
                        Rwithdrwal = regwAmt;
                        my_fvtopup = my_fvtopup - Rwithdrwal;
                        regw_cnt = regw_cnt + 1;
                    }
                }

            }
            if (pw == 1)
            {
                if ((p_age == pw1) && (p_mon == 1))
                {

                    if ((((double)5 * my_fv) / 100) > withdrawal1)
                    {
                        dsFund.Clear();
                        PW_bool = true;
                        break;

                    }

                    if (my_fv < withdrawal1)
                    {

                        dsFund.Clear();

                        Fund_bool = true;
                        break;
                    }

                    my_fvtopup = my_fvtopup - withdrawal1;
                }
                else if ((p_age == pw2) && (p_mon == 1))
                {

                    if ((((double)5 * my_fv) / 100) > withdrawal2)
                    {
                        dsFund.Clear();
                        PW_bool = true;
                        break;
                    }

                    if (my_fv < withdrawal2)
                    {
                        dsFund.Clear();
                        Fund_bool = true;
                        break;
                    }
                    my_fvtopup = my_fvtopup - withdrawal2;
                }
                else if ((p_age == pw3) && (p_mon == 1))
                {
                    if ((((double)5 * my_fv) / 100) > withdrawal3)
                    {
                        dsFund.Clear();
                        PW_bool = true;
                        break;
                    }

                    if (my_fv < withdrawal3)
                    {
                        dsFund.Clear();
                        Fund_bool = true;
                        break;
                    }
                    my_fvtopup = my_fvtopup - withdrawal3;
                }
            }
            if (my_fvtopup < 0)
            {
                my_fv0 = my_fv0 + my_fvtopup;
                my_fvtopup = 0;
            }



            my_fv = my_fv0 + my_fvtopup;

            my_fv2 = my_fv0 + my_fvtopup;

            if ((Plan_code == "ULP+") || (Plan_code == "LULP+"))
            {
                if ((my_fv <= 0) && (p_age <= 20) && (p_age > 2))
                {
                    dsFund.Clear();
                    Fund_bool = true;
                    break;
                }

            }
            else
            {
                if ((my_fv <= 0) && (p_age <= 20))
                {
                    //  dsFund.Clear();
                    // Fund_bool = true;
                    //break;
                }
            }

            double surr_rate = 0;

            double surrenderCharge = 0;
            double deathbenefit = 0;

            if ((p_age >= 1) && (p_mon == 12) && (p_age <= 5))
            {

                v_csv = Math.Max(my_fv0 - (((double)0.1 * v_prem * v_freq)), 0) + my_fvtopup;


                surrenderCharge = (double)0.1 * v_prem * v_freq;
                surr_rate = 10;

            }
            else
            {
                v_csv = Math.Max(my_fv2, 0);
                //         surrenderCharge = 0;
                surr_rate = 0;

            }



            if (p_mon == 12)
            {
                if ((currency == "USD"))
                {
                    v_csv = v_csv - 30;
                    surrenderCharge = surrenderCharge + 30;
                }
                else
                {
                    v_csv = v_csv - 100;
                    surrenderCharge = surrenderCharge + 100;
                }

                if (v_csv < 0)
                {
                    v_csv = 0;
                }

                if ((my_fv2) > 0)
                {

                    if (v_sa >= my_fv2)
                    {
                        deathbenefit = v_sa;
                    }
                    else
                    {
                        deathbenefit = my_fv2;
                    }
                }
                else
                {
                    deathbenefit = 0;
                    donation = 0;
                    surrenderCharge = 0;
                }

            }



            if ((p_age <= 20) && (p_mon == 12))
            {
                DataRow dr = dt.NewRow();
                dr["p_age"] = p_age;
                dr["tot_prem"] = tot_prem;
                dr["Fundvalue"] = Math.Max(my_fv2, 0);
                dr["Encashment"] = v_csv;
                dr["Mortality"] = surrenderCharge;
                dr["Donation"] = donation;
                dr["DeathBenefit"] = deathbenefit;
                dr["SurrenderRate"] = surr_rate;
                dr["TotalDonation"] = Total_Donation;
                dr["NetCharge"] = NetCharge;
                dt.Rows.Add(dr);

                NetCharge = 0;
            }

            if (p_age >= 20)
            {
                my_age = my_age + 1;

                Math.DivRem(my_age, 5, out age_incr);
                if ((age_incr == 0) && (age_flag == 0))
                {
                    if (p_mon == 12)
                    {

                        if (my_age == 100)
                        {

                            PBR_Month = (double)(PV_Mortality / PV_Contribution) * 100;

                        }
                        DataRow dr = dt2.NewRow();
                        dr["p_age"] = my_age;
                        dr["tot_prem"] = tot_prem;
                        dr["Fundvalue"] = Math.Max(my_fv2, 0);
                        dr["Encashment"] = v_csv;
                        dr["Mortality"] = surrenderCharge;
                        dr["Donation"] = donation;
                        dr["DeathBenefit"] = deathbenefit;
                        dr["SurrenderRate"] = surr_rate;
                        dr["TotalDonation"] = Total_Donation;
                        dr["NetCharge"] = NetCharge;
                        dr["PBR"] = PBR_Month;
                        dt2.Rows.Add(dr);
                        test_age = my_age;
                    }

                }


            }



        }

        if ((Fund_bool == false) && (PW_bool == false) && (RW_bool == false))
        {

            dsFund.Tables.Add(dt);
            dsFund.Tables.Add(dt2);
        }
        return dsFund;
    }
}