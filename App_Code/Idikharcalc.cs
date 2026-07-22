using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using WebIllustration;
using System.Data.OleDb;

namespace WebIllustration.App_Code
{
    public class Idikharcalc : DBaccess
    {
        DBaccess_Idikhar obj_DBaccess_Idikar = new DBaccess_Idikhar();
        
        public  double[] a = new double[50];
        public  Boolean PW_bool =false;
        public Boolean RW_bool = false;
        public Boolean Fund_bool = false;
        public DataTable dt_temp = new DataTable();
        public Boolean PW_bool_Decrease = false;
        public Boolean RW_bool_Decrease = false;
        public double Edu_total1 = 0;
        public double Edu_total2 = 0;
        public double Edu_total3 = 0;
        public double Edu_total4 = 0;
        public DataSet dst_edu;
        public int Syearchild1 = 0;
        public int Eyearchild1 = 0;

        public int Syearchild2 = 0;
        public int Eyearchild2 = 0;

        public int Syearchild3 = 0;
        public int Eyearchild3 = 0;

        public int Syearchild4 = 0;
        public int Eyearchild4 = 0;

        OleDbConnection mycon = new OleDbConnection();

        public DataSet cal_contribution(string Plan_code, int joint, double v_prem, string currency, int frequency, int v_trms, int v_age, int v_gndr, int v_smoker, double growth, double v_sa, int Nation_discount, int pw, int pw1, int pw2, int pw3, double withdrawal1, double withdrawal2, double withdrawal3, int rw, int regYear, int regwNo, double regwAmt, int freq, int woc, int ci, int ptd, int hcb, int adb, int atpd, int fib, int woc_type, double ci_sa, double ptd_sa, double hcb_sa, double adb_sa, double atpd_sa, double fib_sa, int fib_term, double Pload, double Qload, double pwocLoad, double qwocload, double Pciload, double Qciload, double Pptdload, double qptdload, double pHcbload, double qHcbload, double pAdbload, double qAdbload, double pAtpdload, double qAtpdload, double pfibload, double qfibload, int edu, int edu1, double amount1, int Syear1, int Eyear1, int StartYear1, int EndYear1, double index1, int edu2, double amount2, int Syear2, int Eyear2, int StartYear2, int EndYear2, double index2, int edu3, double amount3, int Syear3, int Eyear3, int StartYear3, int EndYear3, double index3, int edu4, double amount4, int Syear4, int Eyear4, int StartYear4, int EndYear4, double index4, Boolean bln_Non_Resident,int cterm)
                {
                    Nation_discount = 0;
                      DataSet dst_SurrenderCharge = new DataSet();

            
            PW_bool = false;
                    RW_bool = false;
                    Fund_bool = false;
                    PW_bool_Decrease = false;
                    RW_bool_Decrease = false;
                    double premium = 0;
                    double v_freq = frequency;
                    double v_csv = 0;
                    double my_fvtopup = 0;
                    int age5 = 0;
                    int test_age ;
                    DataSet  ds1 =new  DataSet();
                    DataSet  ds2 =new  DataSet();
                    DataSet dsFund = new DataSet();
                    int egw_cnt ;
                    int age_incr = 0;
                    int reg_Sar_cnt =0;
                    int regw_cnt = 0;
                    int age_flag = 0;
                    double Rwithdrwal ;
                    double Rwithdrwal_Sar  = 0;
                    Boolean bln_sust=false;
                    string Query_str="";
                    double v_grth = 0;
                    int p_mon=0;
                    int dst_count=0;
                    double my_fv0=0;
                    double v_fund19y;
                    double tot_prem=0;
                    double my_prem = 0;
                    double ci_c =0;      
                                double adb_c=0;        
                                double hcb_c=0;             
                    double ad_c=0;           
                                double fib_c=0;    

                    double ptd_c=0;
                                   int prem_incr = 0;
                    double woc_chr = 0;              
                                int p_age = 0;
                    double ec_chrg = 0;
                    double mort_c = 0;
                                  int i = 0;
                    int my_age = 0;           
                    double v_mort = 0;                  
                    double V_WAK=0;
            double V_RWAK = 0;                    
                    double invst_c = 0;
                    double my_fv = 0;
                    double my_fv2 = 0;
  Boolean bln_load = false;
                         double ann_prem=0;
                         double ann_prem1 = 0;
                         double donation = 0;
                         double donation_Mort = 0;
                         double donation_Ci = 0;
                         double donation_Ptd = 0;
                         double donation_Woc = 0;
                         double donation_Fib = 0;
                         double donation_adb = 0;
                         double donation_ad = 0;
                         double donation_hcb = 0;
                         double Total_Donation = 0;


                    double p = 0;
                    double q = 0;
                    double p2 = 0;
                    double q2 = 0;
                    double V_ND=0;
                    double V_SD = 0;
         double  v_ptd=0;        
                    double v_FIB=0;
          double v_adb=0;                        
                         double v_HCB = 0;
                                  double v_ad = 0;
                double v_ac=0 ;
                               double my_adc=0;
                    double my_sar = 0;
                    double min_prem = 0;
                    double v_woc=0;
                                   double pwoc = 0;
                    double p2woc = 0;
                    double qwoc = 0;
                    double q2woc = 0;
                    double pci = 0;
                    double qci = 0;                    
  double v_ci = 0;
                    double pHcb = 0;
                    double p2Hcb = 0;
                    double qHcb = 0;
       double pAdb = 0;
                    double qAdb = 0;                   
                    double pAD = 0;                   
                    double pfib = 0;
                    double qfib = 0;                   
                        double qAD=0;                      
           int H  = 1;
                            int H1 = 0;
                    double pptd=0;
                    double qptd = 0;                
             double v_fib_sa = 0;                  
                    double del_total = 0;
                    double bonus = 0;
                    double invst_topup1 = 0;
                    double invst_topup2 = 0;
                    double invst_topup3 = 0;
      
           double Edu1withdrwal_Sar  = 0;
        double Edu2withdrwal_Sar= 0;
        double Edu3withdrwal_Sar  = 0;
        double Edu4withdrwal_Sar = 0;
       Edu_total1 = 0;
       Edu_total2 = 0;
      Edu_total3 = 0;
        Edu_total4= 0;
        dst_edu = new DataSet();
        dst_edu.Clear();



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
        dt.Columns.Add(new DataColumn("NetCharge", typeof(double)));
        dt.Columns.Add(new DataColumn("PBR", typeof(double)));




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
        dt2.Columns.Add(new DataColumn("NetCharge", typeof(double)));
 




                    DataTable dtedu = new DataTable();
                    dtedu.Clear();
                    dtedu.Columns.Add("PlanYear");
                    dtedu.Columns.Add("ChildOne");
                    dtedu.Columns.Add("ChildTwo");
                    dtedu.Columns.Add("ChildThree");
                    dtedu.Columns.Add("ChildFour");
                    dtedu.Columns.Add("EncashValue");

              
                    double Amtchild1, Amtchild2, Amtchild3, Amtchild4;
               
               Amtchild1=0;
            Amtchild2=0;
             Amtchild3=0;
            Amtchild4=0;

                    if (edu == 1)
                    {





                    }
              
                    del_total = Convert.ToDouble(v_prem) * frequency * v_trms;
                    if (woc == 1)
                         {


                             if ((currency == "AED") && (del_total >= 3000001) && bln_Non_Resident == false)
                             {
                                 pwoc = (((Pptdload / 100) - (0.1 + (Nation_discount == 1 ? 0.25 : 0))));
                                 qwoc = qptdload / (1000 * 12);

                               
                             }
                             else if ((currency == "USD") && (del_total >= 816438) && bln_Non_Resident == false)
                             {
                                 pwoc = (((Pptdload / 100) - (0.1 + (Nation_discount == 1 ? 0.25 : 0))));
                                 qwoc = qptdload / (1000 * 12);

                               
                             }
                             else
                             {
                                 pwoc = (((Pptdload / 100) - (0 + (Nation_discount == 1 ? 0.25 : 0))));
                                 qwoc = qptdload / (1000 * 12);
                                
                             }
                          }

        
                    if (ptd == 1)
                    {


                        if (Pptdload > 0 || qptdload > 0)
                        {
                            bln_load = true;

                        }





                        if ((currency == "AED") && (ptd_sa >= 3000001) && bln_Non_Resident == false)
                           {
                               pptd = (((Pptdload / 100) - (0.1 + (Nation_discount == 1 ? 0.25 : 0))));
                               qptd = qptdload / (1000 * 12);
                           }
                        else if ((currency == "USD") && (ptd_sa >= 816438) && bln_Non_Resident == false)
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

     
                    if (fib == 1)
                    {

                        if ((currency == "AED") && ((fib_term * 12 * fib_sa) >= 3000001) && bln_Non_Resident == false)
                        {
                            pfib = (((pfibload / 100) - (0.1 + (Nation_discount == 1 ? 0.25 : 0))));
                            qfib = qfibload / (1000 * 12);
                        }
                        else if ((currency == "USD") && ((fib_term * 12 * fib_sa) >= 816438) && bln_Non_Resident == false)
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
                ds1 = obj_DBaccess_Idikar.viewDataset(Query_str); 
                       
                    dst_count = ds1.Tables[0].Rows.Count - 1;

                    double admin_charge5, admin_charge6, Est_Charge1, Est_Charge2, Est_Charge3, Est_Charge4 = 0;
                    double Est_Charge11, Est_Charge22, Est_Charge33 = 0;
                    double Est_Charge = 0;
                    DataSet ds_PBR = new DataSet();


                    try
                    {
                        Query_str = "";
                        Query_str = "select Ryear,Rmonth,Rate from PBR_Discount_Master   order by Ryear,Rmonth";
                        ds_PBR = new DataSet();
                        ds_PBR = obj_DBaccess_Idikar.viewDatasetSQL(Query_str);

                    }
                    catch
                    {

                    }






                if ((Plan_code == "SP+"))
                {
                                     if (currency == "USD")
                    {
                        my_adc = 5.5;
                        admin_charge5 = 5.5;
                        admin_charge6 = 8;
                    }
                    else
                    {
                        my_adc = 20;
                         admin_charge5 = 20;
                        admin_charge6 = 30;
                    }



                   
                    v_ac = 0.0;
                



                    ann_prem1 = v_prem * frequency;


                    //'*******************************************************************
                    //Upfront Bonus Allocation
                    //'*****************************************************************

                    if ((Convert.ToInt32(v_freq * v_prem) < 18000) && (currency == "AED"))
                    {
                        bonus = 0;
                    }
                    else if ((Convert.ToInt32(v_freq * v_prem) < 30000) && (Convert.ToInt32(v_freq * v_prem) >= 18000) && (currency == "AED"))
                    {
                        bonus = 0.0042;
                    }
                    else if ((Convert.ToInt32(v_freq * v_prem) < 36000) && (Convert.ToInt32(v_freq * v_prem) >= 30000) && (currency == "AED"))
                    {
                        bonus = 0.0063;
                    }

                    else if ((Convert.ToInt32(v_freq * v_prem) < 48000) && (Convert.ToInt32(v_freq * v_prem) >= 36000) && (currency == "AED"))
                    {
                        bonus = 0.0083;
                    }
                    else if ((Convert.ToInt32(v_freq * v_prem) < 60000) && (Convert.ToInt32(v_freq * v_prem) >= 48000) && (currency == "AED"))
                    {
                        bonus = .0104;
                    }
                    else if ((Convert.ToInt32(v_freq * v_prem) >= 60000) && (currency == "AED"))
                    {
                        bonus = .0125;
                    }


                    if ((Convert.ToInt32(v_freq * v_prem) < 4800) && (currency == "USD"))
                    {
                        bonus = 0;
                    }
                    else if ((Convert.ToInt32(v_freq * v_prem) < 7800) && (Convert.ToInt32(v_freq * v_prem) >= 4800) && (currency == "USD"))
                    {
                        bonus = 0.0042;
                    }
                    else if ((Convert.ToInt32(v_freq * v_prem) < 9600) && (Convert.ToInt32(v_freq * v_prem) >= 7800) && (currency == "USD"))
                    {
                        bonus = 0.0063;
                    }

                    else if ((Convert.ToInt32(v_freq * v_prem) < 13200) && (Convert.ToInt32(v_freq * v_prem) >= 9600) && (currency == "USD"))
                    {
                        bonus = 0.0083;
                    }
                    else if ((Convert.ToInt32(v_freq * v_prem) < 15600) && (Convert.ToInt32(v_freq * v_prem) >= 13200) && (currency == "USD"))
                    {
                        bonus = .0104;
                    }
                    else if ((Convert.ToInt32(v_freq * v_prem) >= 15600) && (currency == "USD"))
                    {
                        bonus = .0125;
                    }



                         for ( i = 0; i <= dst_count; i++)
                        {
                             try{
                            my_age = Convert.ToInt32( ds1.Tables[0].Rows[i][0]);
                            v_mort = Convert.ToDouble((double)ds1.Tables[0].Rows[i][1] / 12);                    
                            V_WAK = Convert.ToDouble(ds1.Tables[0].Rows[i][9]);
                          p_mon =Convert.ToInt32(ds1.Tables[0].Rows[i][10]);
                            V_RWAK = Convert.ToDouble(ds1.Tables[0].Rows[i][12]);
                            p_age = Convert.ToInt32(Math.Truncate((double)(i / 12)) + 1);
                         v_ci =  Convert.ToDouble((double)ds1.Tables[0].Rows[i][2] / 12);                                
                                                                   
                            v_ptd = Convert.ToDouble((double)ds1.Tables[0].Rows[i][3] / 12);
                            v_FIB = Convert.ToDouble((double)ds1.Tables[0].Rows[i][6] / 12);
                            v_woc = Convert.ToDouble((double)ds1.Tables[0].Rows[i][4] / 12);
                            v_adb = Convert.ToDouble((double)ds1.Tables[0].Rows[i][5] / 12);
                             v_ad =  Convert.ToDouble((double)ds1.Tables[0].Rows[i][11] / 12);             
                            try
                            {
                                v_HCB = Convert.ToDouble((double)ds1.Tables[0].Rows[i][7] / 12);
                            }
                            catch
                            {
                            }

                         


                 
                            if (p_age <= cterm)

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

                                if ((frequency==4 ) && (p_mon == 1 || p_mon == 4 || p_mon == 7 || p_mon == 10))
                                {
                                    my_prem = v_prem;
                                    tot_prem = tot_prem + v_prem;
                                }
                                else if (frequency == 4 && (p_mon != 1 || p_mon != 4 || p_mon  != 7 || p_mon != 10) )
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


                            if (p_age <= cterm)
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


                                if (p_age <= v_trms)
                                {

                                    //*******************************************
                                    // Establishment Charges

                                    //**********************************************

                                    if (v_trms==5)
                                    {
                                        if (p_age == 1)
                                        {
                                            Est_Charge = (ann_prem1 * 0.050 / 12);
                                        }
                                        else
                                        {
                                            Est_Charge = (ann_prem1 * 0.065 / 12);
                                        }

                                    }
                                    else  if ((v_trms >= 6) &&  (v_trms <= 9))
                                    {
                                        if (p_age == 1)
                                        {
                                            Est_Charge = (ann_prem1 * 0.055 / 12);
                                        }
                                        else
                                        {
                                            Est_Charge = (ann_prem1 * 0.065 / 12);
                                        }

                                    }
                                    else if ((v_trms >= 10) && (v_trms <= 20))
                                    {
                                        if (p_age == 1)
                                        {
                                            Est_Charge = (ann_prem1 * 0.070 / 12);
                                        }
                                        else
                                        {
                                            Est_Charge = (ann_prem1 * 0.080 / 12);
                                        }

                                    }






                               
                                }
                                else
                                {
                                    Est_Charge = 0;
                                }

                                if (p_age > 5)
                                {
                              
                                    NetCharge = NetCharge + admin_charge6 + Est_Charge;
                                }
                                else
                                {
                                

                                    NetCharge = NetCharge + admin_charge5 + Est_Charge;
                                }
                        



     

                        

                             double w_amt =0;

                            if (currency=="USD")
                            {
                                 w_amt = 136000000;
                            }

                            else
                            {
                                  w_amt = 600000000;
                            }

                            del_total = v_prem * frequency * cterm;



                            if (woc == 1)
                            {

                                if ((currency == "AED") && (del_total >= 3000001) && bln_Non_Resident == false)
                                {
                                    V_SD = -0.1;
                                }
                                else if ((currency == "USD") && (del_total >= 816438) && bln_Non_Resident == false)
                                {
                                    V_SD = -0.1;
                                }
                                else
                                {
                                    V_SD = 0;
                                }
                                if (Nation_discount == 1)
                                {
                                    V_ND = -0.25;
                                }

                                else
                                {
                                    V_ND = 0;
                                }





                                pwoc = V_ND + V_SD + (pwocLoad / 100);
                                qwoc = qwocload/12;


                                if ((cterm - p_age) >= 0)
                                {
                                    if (frequency == 12)
                                    {

                                        woc_chr = (((Math.Min((del_total - (v_prem * (i + 1))), w_amt) * v_woc) * (1 + pwoc) + ((Math.Min((del_total - (v_prem * (i + 1))), w_amt) / 1000) * qwoc))) * (1 + V_RWAK);
                                        donation_Woc = (((Math.Min((del_total - (v_prem * (i + 1))), w_amt) * v_woc) * (1 + pwoc) + ((Math.Min((del_total - (v_prem * (i + 1))), w_amt) / 1000) * qwoc)));
                             
                                    }
                                    else if (frequency == 1)
                                    {
                                        woc_chr = ((Math.Min((del_total - (v_prem * p_age)), w_amt) * v_woc) * (1 + pwoc) + ((Math.Min((del_total - (v_prem * p_age)), w_amt) / 1000) * qwoc)) * (1 + V_RWAK);
                                        donation_Woc = ((Math.Min((del_total - (v_prem * p_age)), w_amt) * v_woc) * (1 + pwoc) + ((Math.Min((del_total - (v_prem * p_age)), w_amt) / 1000) * qwoc));
                            
                                    }
                                    else if (frequency == 2)
                                    {

                                        woc_chr = ((Math.Min((del_total - (v_prem * H)), w_amt) * v_woc) * (1 + pwoc) + ((Math.Min((del_total - (v_prem * H)), w_amt) / 1000) * qwoc)) * (1 + V_RWAK);
                                        donation_Woc = ((Math.Min((del_total - (v_prem * H)), w_amt) * v_woc) * (1 + pwoc) + ((Math.Min((del_total - (v_prem * H)), w_amt) / 1000) * qwoc));
                                
                                        H1 = H1 + 1;

                                        if (H1 == 6)
                                        {
                                            H = H + 1;
                                            H1 = 0;
                                        }
                                    }
                                    else if (frequency == 4)
                                    {
                                        woc_chr = ((Math.Min((del_total - (v_prem * H)), w_amt) * v_woc) * (1 + pwoc) + ((Math.Min((del_total - (v_prem * H)), w_amt) / 1000) * qwoc)) * (1 + V_RWAK);
                                        donation_Woc = ((Math.Min((del_total - (v_prem * H)), w_amt) * v_woc) * (1 + pwoc) + ((Math.Min((del_total - (v_prem * H)), w_amt) / 1000) * qwoc));
                                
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
                                donation_Woc = 0;  
                                                        }
                            pci = 0;
                            pci = Pciload/100;
                            qci = Qciload;
                                
                            ci_c = (((ci_sa * v_ci) * (1 + pci)) + ((ci_sa / 1000) * (qci / 12))) * (1 + V_RWAK);

              

                            if (Nation_discount == 1)
                            {
                                V_ND = -0.25;
                            }

                            else
                            {
                                V_ND = 0;
                            }



                            if ((currency == "AED") && (ptd_sa >= 3000001) && bln_Non_Resident == false)
                            {
                                V_SD = -0.1;
                            }
                            else if ((currency == "USD") && (ptd_sa >= 816438) && bln_Non_Resident == false)
                            {
                                V_SD = -0.1;
                            }
                            else
                            {
                                V_SD = 0;
                            }    
                             
                             pptd = V_ND + V_SD + (Pptdload / 100);
                             qptd = qptdload;

                           if (ptd_sa == 0)
                           {
                               ptd_c = 0;
                           }
                           else
                           {
                               ptd_c = (((ptd_sa * v_ptd) * (1 + pptd)) + ((ptd_sa / 1000) * (qptd / 12))) * (1 + V_RWAK);
                           }


                           pHcb = pHcbload / 100;  
                             if (hcb_sa==0)
                           {
                               hcb_c = 0;
                           }
                           else
                           {
                               hcb_c = (((hcb_sa * v_HCB) * (1 + pHcb)) + ((hcb_sa / 1000) * (qHcbload / 12))) * (1 + V_RWAK);
                           }




                             pAdb = pAdbload / 100;
                             if (adb_sa == 0)
                             {
                                 adb_c = 0;
                             }
                             else
                             {
                                 adb_c = (((adb_sa * v_adb) * (1 + pAdb)) + ((adb_sa / 1000) * (qAdbload / 12))) * (1 + V_RWAK);
                             }
                  
                  

                             pAD = (pAtpdload / 100); 
                             if ( atpd_sa ==0)
{
    ad_c = 0;
}
else
{
    ad_c = (((atpd_sa * v_ad) * (1 + pAD)) + ((atpd_sa / 1000) * (qAtpdload / 12))) * (1 + V_RWAK);
}

                    


                           if (fib == 1)
                           {
                               v_fib_sa = Math.Max(((fib_term * 12) - i), 0) * fib_sa;
                            
                           }
                           else
                           {
                               v_fib_sa = 0;
                             


                           }

                           if ((currency == "AED") && (v_fib_sa >= 3000001) && bln_Non_Resident == false)
                           {
                               V_SD = -0.1;
                           }
                           else if ((currency == "USD") && (v_fib_sa >= 816438) && bln_Non_Resident == false)
                           {
                               V_SD = -0.1;
                           }
                           else
                           {
                               V_SD = 0;
                           }
                           if (Nation_discount == 1)
                           {
                               V_ND = -0.25;
                           }

                           else
                           {
                               V_ND = 0;
                           }



                           if (v_fib_sa == 0)
                           {
                               fib_c = 0;
                           }
                           else
                           {

                               pfib = V_ND + V_SD + (pfibload / 100);
                               fib_c = (((v_fib_sa * v_FIB) * (1 + pfib)) + ((v_fib_sa / 1000) * (qfibload / 12))) * (1 + V_RWAK);
                           }


                           donation_Ci = (((ci_sa * v_ci) * (1 + pci)) + ((ci_sa) * qci));                          
                           donation_Ptd = (((ptd_sa * v_ptd) * (1 + pptd)) + ((ptd_sa) * qptd));                          
                           donation_hcb = (((hcb_sa * v_HCB) * (1 + pHcb)) + ((hcb_sa) * qHcb));                           
                           donation_adb = (((adb_sa * v_adb) * (1 + pAdb)) + ((adb_sa) * qAdb));                          
                           donation_ad = (((atpd_sa * v_ad) * (1 + pAD)) + ((atpd_sa) * qAD));
                           donation_Fib = (((v_fib_sa * v_FIB) * (1 + pfib)) + ((v_fib_sa) * qfib));



                           if (my_age >= 75)
                           {
                               adb_c = 0;
                               donation_adb = 0;
                               ptd_c = 0;
                               donation_Ptd = 0;
                               woc_chr = 0;
                               donation_Woc = 0;
                           }
                           if (my_age >= 70)
                           {
                               hcb_c = 0;
                               donation_hcb = 0;
                               ad_c = 0;
                               donation_ad = 0;

                           }





            
                         if (pw==1)
                             {
                                 if ((p_mon == 1) && (p_age == 1))
                                 {
                                     my_sar = (Math.Max(v_sa - v_prem, 0));
                                 }
                                 else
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
                                 my_sar = (Math.Max(v_sa - my_fv0 - (withdrawal1 ), 0));
                             }

                             else
                             {
                                 my_sar = (Math.Max(v_sa - my_fv0, 0));
                             }
                                 }

                         }

                         else
                         {
                             if ((p_mon == 1) && (p_age == 1))
                             {
                                 // Minus bonus amount  Sum@ Risk

                                 my_sar = (Math.Max(v_sa -( v_prem +  (v_prem * bonus * v_freq * cterm)), 0));

                                 NetCharge=NetCharge - (v_prem * bonus * v_freq * cterm);
                              

                             }
                             else
                             {
                                 my_sar = (Math.Max(v_sa - my_fv0, 0));
                             }
                                    
                         }

                         

                                    if (rw==1)
                             {
                                   if ((p_age >= regYear) && (reg_Sar_cnt <= regwNo+ 1)) 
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
                                        else  if ((reg_Sar_cnt > 0) && (regwNo >= 1))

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

                                                        if (reg_Sar_cnt > regwNo )
                                                        {
    Rwithdrwal_Sar = regwNo * regwAmt;
                                                        }
                                                        else
                                                        {
                                                                 Rwithdrwal_Sar = Rwithdrwal_Sar + regwAmt;
                                                        }
                                                  }
    if (reg_Sar_cnt > regwNo )
                                                        {
    Rwithdrwal_Sar = regwNo * regwAmt;
                                                        }
                                           }



                        }


                                   }


                                 if( (reg_Sar_cnt == 1) && (p_mon== 1) && (p_age == regYear) )
                                 {
                                 }
                                 else
                                 {
                                     my_sar = (Math.Max(my_sar - Rwithdrwal_Sar, 0));
                                 }
                     

                             }




                    //             '......................Education Sum at Risk...................

                                    if (edu == 1)
                                    {
                                        if (edu1 == 1)
                                        {
                                            if (amount1 > 0)
                                            {
                                                if ((Syear1 <= p_age) && (Eyear1 >= p_age))
                                                {

                                                    if (p_mon == 2)
                                                    {
                                                        Edu1withdrwal_Sar = Edu1withdrwal_Sar + amount1;
                                                    }
                                                }
                                                if ((Syear1 == p_age) && (p_mon == 1))
                                                {


                                                }
                                                else
                                                {
                                                    my_sar = (Math.Max(my_sar - Edu1withdrwal_Sar, 0));
                                                }

                                            }


                                        }


                                        if (edu2 == 1)
                                        {
                                            if (amount2 > 0)
                                            {
                                                if ((Syear2 <= p_age) && (Eyear2 >= p_age))
                                                {

                                                    if (p_mon == 2)
                                                    {
                                                        Edu2withdrwal_Sar = Edu2withdrwal_Sar + amount2;
                                                    }
                                                }
                                                if ((Syear2 == p_age) && (p_mon == 1))
                                                {


                                                }
                                                else
                                                {
                                                    my_sar = (Math.Max(my_sar - Edu2withdrwal_Sar, 0));
                                                }

                                            }


                                        }


                                        if (edu3 == 1)
                                        {
                                            if (amount3 > 0)
                                            {
                                                if ((Syear3 <= p_age) && (Eyear3 >= p_age))
                                                {

                                                    if (p_mon == 2)
                                                    {
                                                        Edu3withdrwal_Sar = Edu3withdrwal_Sar + amount3;
                                                    }
                                                }
                                                if ((Syear3 == p_age) && (p_mon == 1))
                                                {


                                                }
                                                else
                                                {
                                                    my_sar = (Math.Max(my_sar - Edu3withdrwal_Sar, 0));
                                                }

                                            }


                                        }


                                        if (edu4 == 1)
                                        {
                                            if (amount4 > 0)
                                            {
                                                if ((Syear4 <= p_age) && (Eyear4 >= p_age))
                                                {

                                                    if (p_mon == 2)
                                                    {
                                                        Edu4withdrwal_Sar = Edu4withdrwal_Sar + amount4;
                                                    }
                                                }
                                                if ((Syear4 == p_age) && (p_mon == 1))
                                                {


                                                }
                                                else
                                                {
                                                    my_sar = (Math.Max(my_sar - Edu4withdrwal_Sar, 0));
                                                }

                                            }


                                        }

                                    }
               




                    //        '......................Education Sum at Risk...................

                    //'*******************************************************************
                    //'Admin Charge
                    //'*****************************************************************
                   if( p_age > 5 )
                   {
                       my_fv0 = (my_prem + my_fv0) - admin_charge6 - Est_Charge;
                   }
                   else
                   {
                             my_fv0 = (my_prem + my_fv0) - admin_charge5 - Est_Charge;
                   }
                        

                 

           



                   if ((p_age == 1) && (p_mon == 1))
                             {
                       // Bonus allocation based on contribution term

                                        my_fv0 = my_fv0 + ((v_prem * bonus * v_freq * cterm));
                             }
                 
       
                    //'*****************************************************************

  
              


                   if (Nation_discount == 1)
                   {
                       V_ND = -0.25;
                   }

                   else
                   {
                       V_ND = 0;
                   }



                   if ((currency == "AED") && (v_sa >= 3000001) && bln_Non_Resident == false)
                   {
                       V_SD = -0.1;
                   }
                   else if ((currency == "USD") && (v_sa >= 816438) && bln_Non_Resident == false)
                   {
                       V_SD = -0.1;
                   }
                   else
                   {
                       V_SD = 0;
                   }
                   p = V_ND + V_SD + (  Pload/ 100);
                   
                   mort_c = (((my_sar * v_mort) * (1 + p)) + ((my_sar / 1000) * (Qload / 12))) * (1 + V_WAK);
                   donation_Mort = (((my_sar * v_mort) * (1 + p)) + ((my_sar / 1000) * (Qload / 12)));
        //           NetCharge = NetCharge + (mort_c) + (woc_chr / 1.15) + (ci_c / 1.15) + (ptd_c / 1.15) + (adb_c / 1.15) + (hcb_c / 1.15) + (fib_c / 1.15) + (ad_c / 1.15);
                   NetCharge = NetCharge + (mort_c) + (woc_chr ) + (ci_c ) + (ptd_c ) + (adb_c ) + (hcb_c ) + (fib_c) + (ad_c );
     
                            p = 0;
                            q = 0;
                                if (my_age > 69)
                                {
                                    ad_c= 0;
                                } 

                                if (my_age > 74)
                                {
                                    adb_c = 0;
                                    ptd_c = 0;
                                       woc_chr = 0;

                                }


                             
                                my_fv0 = Math.Max(my_fv0 - (mort_c + woc_chr + ci_c + ptd_c + adb_c + hcb_c + fib_c + ad_c), 0);

                                if (p_mon == 1)
                                {
                                    donation = 0;
                                }

                                donation = donation + donation_Mort + donation_Woc + donation_ad + donation_adb + donation_Ci + donation_hcb + donation_Fib + donation_Ptd;

                                Total_Donation = Total_Donation + (mort_c + woc_chr + ci_c + ptd_c + adb_c + hcb_c + fib_c + ad_c);


                                if ((p_age <= cterm))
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



                                //            '************************************************      
                            // No bonus allocation 29-Sep-2020
                                //            '************************************************
                             //if ((p_age > 2 ) && (p_age <11))
                             //{
                             //    my_fv0 = my_fv0 + ((my_fv0 * 0.0025) / 12);
                             //    my_fvtopup = my_fvtopup + ((my_fvtopup * 0.0025) / 12);
                             //}
                             //else if ((p_age > 10) && (p_age < 16))
                             //{
                             //        my_fv0 = my_fv0 + ((my_fv0 * 0.005) / 12);
                             //        my_fvtopup = my_fvtopup + ((my_fvtopup * 0.005) / 12);
                             //}

                             //else if (p_age >= 16)
                             //{
                             //        my_fv0 = my_fv0 + ((my_fv0 * 0.006) / 12);
                             //        my_fvtopup = my_fvtopup + ((my_fvtopup * 0.006) / 12);
                             //}
                           
                    //            '*********************************************************************************
                                //' Investment Charge  and Growth Rate            - Updates on 26 Apr 2022   invst_c= my_fv0 * .(0175/12 + .01/12)= 0.00229166666666667
                    //'**********************************************************************************************
                 //   invst_c = my_fv0 *.0175/12;

                                invst_c = my_fv0 * .00229166666666667;

                    invst_topup1 = 0;
                    invst_topup2 = 0;
                    invst_topup3 = 0;

    try
                    {

                        if (my_fv0 > 0)
                        {



                            PV_Mortality = PV_Mortality + ((double)Math.Max((donation_Mort + donation_Woc + donation_ad + donation_adb + donation_Ci + donation_hcb + donation_Fib + donation_Ptd), 0) * Math.Max(Convert.ToDouble(ds_PBR.Tables[0].Rows[i][2]), 0));

                        }
                        else
                        {
                            PV_Mortality = PV_Mortality;
                        }

                    }
                    catch (Exception ex)
                    {

                    }
   
            

                             
                    my_fv0 = (Math.Max(my_fv0 - invst_c, 0)) * (1 + v_grth);
                    NetCharge = NetCharge + invst_c;


                    my_fvtopup = (Math.Max(my_fvtopup - invst_topup1, 0)) * (1 + v_grth);
                    if (rw == 1)
                    {

                        if ((p_age == regYear) && (p_mon == 1))
                        {

                            if (Math.Max(((5 * v_csv) / 100) / freq, Math.Round((double)3500 / freq)) > ((regwAmt * regwNo) / freq))
                            {
                                dsFund.Clear();
                                RW_bool = true;
                               break;
                                }  
                         
                               if (((double).5 * v_csv)  < regwAmt)
                            {
                                dsFund.Clear();
                                RW_bool_Decrease = true;
                                break;

                            }


                               if (my_fv < (regwAmt * regwNo))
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

                            if ((((double)5 * v_csv) / 100) > withdrawal1)
                            {
                                dsFund.Clear();
                                 PW_bool = true;
                                 break;
                             
                            }


                            if (((double).5 * v_csv)  < withdrawal1)
                            {
                                dsFund.Clear();
                                PW_bool_Decrease = true;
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

                            if ((((double)5 * v_csv) / 100) > withdrawal2)
                            {
                                dsFund.Clear();
                                PW_bool = true;
                                break;
                            }

                            if (((double).5 * v_csv) < withdrawal2)
                            {
                                dsFund.Clear();
                                PW_bool_Decrease = true;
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
                            if ((((double)5 * v_csv) / 100) > withdrawal3)
                            {
                                dsFund.Clear();
                                PW_bool = true;
                                break;
                            }
                            if (((double).5 * v_csv) < withdrawal3)
                            {
                                dsFund.Clear();
                                PW_bool_Decrease = true;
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

                    //         '......................Education Withdrawl...................


                             if (amount1 >0 )
                             {
                                 if (Syear1 <= p_age)
                                 {
                                     if (p_mon ==1)
                                     {

                                         if ( Eyear1 >= p_age)
                                         {
                                             if (Syear1 < p_age)
                                             {
                                                 amount1 = amount1 * index1;
                                             }

                                              my_fvtopup = my_fvtopup - amount1;
                              Edu_total1 = Edu_total1 + amount1;

                              
                             // Edu_total1 = Edu_total1;
                                Amtchild1 = amount1;
                                         }

                                     }


                                 }


                             }


                             if (amount2 > 0)
                             {
                                 if (Syear2 <= p_age)
                                 {
                                     if (p_mon == 1)
                                     {

                                         if (Eyear2 >= p_age)
                                         {
                                             if (Syear2 < p_age)
                                             {
                                                 amount2 = amount2 * index2;
                                             }

                                             my_fvtopup = my_fvtopup - amount2;
                                             Edu_total2 = Edu_total2 + amount2;
                                          // Edu_total2 = Edu_total2;
                                             Amtchild2 = amount2;
                                         }

                                     }


                                 }


                             }


                             if (amount3 > 0)
                             {
                                 if (Syear3 <= p_age)
                                 {
                                     if (p_mon == 1)
                                     {

                                         if (Eyear3 >= p_age)
                                         {
                                             if (Syear3 < p_age)
                                             {
                                                 amount3 = amount3 * index3;
                                             }

                                             my_fvtopup = my_fvtopup - amount3;
                                             Edu_total3 = Edu_total3 + amount3;
                                             //Edu_total3 = Edu_total3;
                                             Amtchild3 = amount3;
                                         }

                                     }


                                 }


                             }

                             if (amount4 > 0)
                             {
                                 if (Syear4 <= p_age)
                                 {
                                     if (p_mon == 1)
                                     {

                                         if (Eyear4 >= p_age)
                                         {
                                             if (Syear4 < p_age)
                                             {
                                                 amount4 = amount4 * index4;
                                             }

                                             my_fvtopup = my_fvtopup - amount4;
                                             Edu_total4 = Edu_total4 + amount4;
                                           //Edu_total4 = Edu_total4;
                                             Amtchild4 = amount4;
                                         }

                                     }


                                 }


                             } 


 if( my_fvtopup < 0 )
 {
 my_fv0 = my_fv0 + my_fvtopup;
      my_fvtopup = 0;
 }                      
          


                    my_fv = my_fv0 + my_fvtopup;

                    my_fv2 = my_fv0 + my_fvtopup;
               //bln_edu = false;
                    if ((my_fv <= 0) && p_age <= 20 && (p_mon == 12))
                    {
                        dsFund.Clear();
              //bln_edu = true;
                      break;
                    }
                             
                  
                    //'******************Tom and Rameez on 27-Jan-2015*************
                    //' Removed Processing fee for encashment
                    //' 27.5 USD & 100 AED
                    //'******************Tom***************************************



                    if ((my_fv <= 0) && (p_age <= 20))
                    {
                        dsFund.Clear();
                        Fund_bool = true;
                        break;
                    }

  double surr_rate = 0;

                        double surrenderCharge = 0;

                        if ((p_age > 0 && p_age <= 20))
                        {


                            if ((p_age==1 ) && (p_mon == 1))
                            {
                             
                                Query_str = "SELECT rate from SurrenderCharge where  Term =" + v_trms + "  order by PolicyYear asc ";
                                dst_SurrenderCharge = new DataSet();
                                dst_SurrenderCharge = obj_DBaccess_Idikar.viewDataset(Query_str);
                            }

                              if ((p_age <= v_trms) )
                              {


                            if (dst_SurrenderCharge.Tables[0].Rows.Count > 0)                 
                            {
                                v_csv = Math.Max(my_fv0 - (((double)dst_SurrenderCharge.Tables[0].Rows[p_age-1][0] * v_prem * v_freq)), 0) + my_fvtopup;

                                surrenderCharge = (double)dst_SurrenderCharge.Tables[0].Rows[p_age - 1][0] * v_prem * v_freq;
                                surr_rate= (double)dst_SurrenderCharge.Tables[0].Rows[p_age - 1][0] *100 ;
                      
                            }
                                  
                              }

                        }



                        double deathbenefit = 0;
                   


                        if ((p_age <= v_trms) && (p_mon == 12))
                        {
                            if ((currency == "USD"))
                            {
                                v_csv = v_csv - 30;
                                surrenderCharge = surrenderCharge + 30;

                            }
                            else{
                                v_csv = v_csv - 100;
                                surrenderCharge = surrenderCharge + 100;
                            }

                            if ((my_fv2)>0)
                            {

                                if (v_sa >= my_fv2)
                                {
                                    deathbenefit=v_sa;
                                }
                                else
                                {
                                    deathbenefit = my_fv2;
                                }
                            }
                            else{
                                deathbenefit = 0;
                                donation = 0;
                            }
                        }

                 
                    if ((p_age <= 20) && (p_mon == 12))
                    {


                        if (p_age == v_trms)
                        {

                            PBR_Month = (double)(PV_Mortality / PV_Contribution) * 100;

                        }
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
                        dr["PBR"] = PBR_Month;
                        dt.Rows.Add(dr);
                        NetCharge = 0;
                    }               

                         }
                    catch 
                    {}
                        }       
               
                }

                if ((Fund_bool == false) && (PW_bool == false) && (RW_bool == false) && (PW_bool_Decrease == false) && (RW_bool_Decrease == false))
                {

                    dsFund.Tables.Add(dt);
             
                }
                return dsFund;
        }


        public DataSet cal_contribution_IdikharSecure(string Plan_code, int joint, double v_prem, string currency, int frequency, int v_trms, int v_age, int v_gndr, int v_smoker, double growth, double v_sa, int Nation_discount, int pw, int pw1, int pw2, int pw3, double withdrawal1, double withdrawal2, double withdrawal3, int rw, int regYear, int regwNo, double regwAmt, int freq, int woc, int ci, int ptd, int hcb, int adb, int atpd, int fib, int woc_type, double ci_sa, double ptd_sa, double hcb_sa, double adb_sa, double atpd_sa, double fib_sa, int fib_term, double Pload, double Qload, double pwocLoad, double qwocload, double Pciload, double Qciload, double Pptdload, double qptdload, double pHcbload, double qHcbload, double pAdbload, double qAdbload, double pAtpdload, double qAtpdload, double pfibload, double qfibload, int edu, int edu1, double amount1, int Syear1, int Eyear1, int StartYear1, int EndYear1, double index1, int edu2, double amount2, int Syear2, int Eyear2, int StartYear2, int EndYear2, double index2, int edu3, double amount3, int Syear3, int Eyear3, int StartYear3, int EndYear3, double index3, int edu4, double amount4, int Syear4, int Eyear4, int StartYear4, int EndYear4, double index4, Boolean bln_Non_Resident,int cterm)
        {

            Nation_discount = 0;

            PW_bool = false;
            RW_bool = false;
            Fund_bool = false;
            PW_bool_Decrease = false;
            RW_bool_Decrease = false;
            double premium = 0;
            double v_freq = frequency;
            double v_csv = 0;
            double my_fvtopup = 0;
            int age5 = 0;
            int test_age;
            DataSet ds1 = new DataSet();
            DataSet ds2 = new DataSet();
            DataSet dsFund = new DataSet();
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
            int p_mon = 0;
            int dst_count = 0;
            double my_fv0 = 0;
            double v_fund19y;
            double tot_prem = 0;
            double my_prem = 0;
            double ci_c = 0;
            double adb_c = 0;
            double hcb_c = 0;
            double ad_c = 0;
            double fib_c = 0;

            double ptd_c = 0;
            int prem_incr = 0;
            double woc_chr = 0;
            int p_age = 0;
            double ec_chrg = 0;
            double mort_c = 0;
            double Total_mort_charge = 0;
            int i = 0;
            int my_age = 0;
            double v_mort = 0;
            double V_WAK = 0;
            double V_RWAK = 0;
            double invst_c = 0;
            double my_fv = 0;
            double my_fv2 = 0;
            Boolean bln_load = false;
            double ann_prem = 0;
            double ann_prem2 = 0;

            double p = 0;
            double q = 0;
            double p2 = 0;
            double q2 = 0;
            double V_ND = 0;
            double V_SD = 0;
            double v_ptd = 0;
            double v_FIB = 0;
            double v_adb = 0;
            double v_HCB = 0;
            double v_ad = 0;
            double v_ac = 0;
            double my_adc = 0;
            double my_sar = 0;
            double min_prem = 0;
            double v_woc = 0;
            double pwoc = 0;
            double p2woc = 0;
            double qwoc = 0;
            double q2woc = 0;
            double pci = 0;
            double qci = 0;
            double v_ci = 0;
            double pHcb = 0;
            double p2Hcb = 0;
            double qHcb = 0;
            double pAdb = 0;
            double qAdb = 0;
            double pAD = 0;
            double pfib = 0;
            double qfib = 0;
            double qAD = 0;
            double donation = 0;
            double donation_Mort = 0;
            double donation_Ci = 0;
            double donation_Ptd = 0;
            double donation_Woc = 0;
            double donation_Fib = 0;
            double donation_adb = 0;
            double donation_ad = 0;
              double donation_hcb = 0;
              double Total_Donation = 0;
       



            int H = 1;
            int H1 = 0;
            double pptd = 0;
            double qptd = 0;
            double v_fib_sa = 0;
            double del_total = 0;
            double bonus = 0;
            double invst_topup1 = 0;
            double invst_topup2 = 0;
            double invst_topup3 = 0;
            //        double Edu_total1=0;
            //double Edu_total2=0;
            //double Edu_total3 = 0; 
            //double Edu_total4 = 0;
            double Edu1withdrwal_Sar = 0;
            double Edu2withdrwal_Sar = 0;
            double Edu3withdrwal_Sar = 0;
            double Edu4withdrwal_Sar = 0;
            Edu_total1 = 0;
            Edu_total2 = 0;
            Edu_total3 = 0;
            Edu_total4 = 0;
            dst_edu = new DataSet();
            dst_edu.Clear();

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
            dt.Columns.Add(new DataColumn("NetCharge", typeof(double)));
            dt.Columns.Add(new DataColumn("PBR", typeof(double)));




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
            dt2.Columns.Add(new DataColumn("NetCharge", typeof(double)));



            DataTable dtedu = new DataTable();
            dtedu.Clear();
            dtedu.Columns.Add("PlanYear");
            dtedu.Columns.Add("ChildOne");
            dtedu.Columns.Add("ChildTwo");
            dtedu.Columns.Add("ChildThree");
            dtedu.Columns.Add("ChildFour");
            dtedu.Columns.Add("EncashValue");

            //'*************************Education Option*****************
            //double EduWAmt1, EduWAmt2, EduWAmt3, EduWAmt4;
            //int syear1, syear2, syear3, syear4;
            //int Eyear1, Eyear2, Eyear3, Eyear4;
            //double index1, index2, index3, index4;

            double Amtchild1, Amtchild2, Amtchild3, Amtchild4;
            //int Syearchild1, Syearchild2, Syearchild3, Syearchild4;
            //int Eyearchild1, Eyearchild2, Eyearchild3, Eyearchild4;
            Amtchild1 = 0;
            Amtchild2 = 0;
            Amtchild3 = 0;
            Amtchild4 = 0;

            DataSet dst_SurrenderCharge = new DataSet();

            
            del_total = Convert.ToDouble(v_prem) * frequency * v_trms;




            //'*****************************************************************************************
            if (ci == 1)
            {
                pci = (Pciload / 100);
                qci = Qciload / (1000 * 12);
             
            }
            if (adb == 1)
            {
                pAdb = (pAdbload / 100);
                qAdb = qAdbload / (1000 * 12);
             
            }
            if (atpd == 1)
            {
                pAD = (pAtpdload / 100);
                qAD = qAtpdload / (1000 * 12);
             
            }
            if (hcb == 1)
            {
                pHcb = (pHcbload / 100);
                qHcb = 0;
              
            }








            if (woc == 1)
            {


                if ((currency == "AED") && (del_total >= 3000001) && bln_Non_Resident == false)
                {
                    pwoc = (((pwocLoad / 100) - (0.1 + (Nation_discount == 1 ? 0.25 : 0))));
                    qwoc = qwocload / 12;

                
                }
                else if ((currency == "USD") && (del_total >= 816438) && bln_Non_Resident == false)
                {
                    pwoc = (((pwocLoad / 100) - (0.1 + (Nation_discount == 1 ? 0.25 : 0))));
                    qwoc = qwocload / 12;

            
                }
                else
                {
                    pwoc = (((pwocLoad / 100) - (0 + (Nation_discount == 1 ? 0.25 : 0))));
                    qwoc = qwocload / 12;
                  
                }
            }


            if (ptd == 1)
            {


                if (Pptdload > 0 || qptdload > 0)
                {
                    bln_load = true;

                }





                if ((currency == "AED") && (ptd_sa >= 3000001) && bln_Non_Resident == false)
                {
                    pptd = (((Pptdload / 100) - (0.1 + (Nation_discount == 1 ? 0.25 : 0))));
                    qptd = qptdload / (1000 * 12);
                }
                else if ((currency == "USD") && (ptd_sa >= 816438) && bln_Non_Resident == false)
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


            if (fib == 1)
            {

                if ((currency == "AED") && ((fib_term * 12 * fib_sa) >= 3000001) && bln_Non_Resident == false)
                {
                    pfib = (((pfibload / 100) - (0.1 + (Nation_discount == 1 ? 0.25 : 0))));
                    qfib = qfibload / (1000 * 12);
                }
                else if ((currency == "USD") && ((fib_term * 12 * fib_sa) >= 816438) && bln_Non_Resident == false)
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

            


            }



            bonus = 0;

            v_grth = Math.Pow((1 + (growth * .01)), 0.08333333333333) - 1;




            if ((v_gndr == 0) && (v_smoker == 0))
            {
                Query_str = "SELECT AGE,MORT ,CI,PTD,WOC,ADB,FIB,HCB,TI,WAK, MONS,atpd,RWAK,CIM_SUP FROM rates_Secure,MONS where AGE >=" + v_age + " order by AGE,MONS";
            }

            else if ((v_gndr == 1) && (v_smoker == 0))
            {
                Query_str = "SELECT AGE,MORTF ,CIF,PTDF,WOCF,ADBF,FIBF,HCBF,TIF,WAK, MONS,atpdf,RWAK,CIF_SUP FROM rates_Secure,MONS where AGE >=" + v_age + " order by AGE,MONS";
            }

            else if ((v_gndr == 1) && (v_smoker == 1))
            {
                Query_str = "SELECT AGE,MORTFS ,CIFS,PTDFS,WOCFS,ADBFS,FIBFS,HCBFS,TIFS,WAK, MONS,atpdfs,RWAK,CIFS_SUP FROM rates_Secure,MONS where AGE >=" + v_age + " order by AGE,MONS";
            }
            else if ((v_gndr == 0) && (v_smoker == 1))
            {
                Query_str = "SELECT AGE,MORTS ,CIS,PTDS,WOCS,ADBS,FIBS,HCBS,TIS ,WAK, MONS,atpds,RWAK,CIMS_SUP FROM rates_Secure,MONS where AGE >=" + v_age + " order by AGE,MONS";
            }

            ds1 = new DataSet();
            ds1 = obj_DBaccess_Idikar.viewDataset(Query_str);

            dst_count = ds1.Tables[0].Rows.Count - 1;

            double admin_charge5, admin_charge6, Est_Charge1, Est_Charge2, Est_Charge3, Est_Charge4 = 0;
            double Est_Charge11, Est_Charge22, Est_Charge33 = 0;
            double Est_Charge = 0;
;
            DataSet ds_PBR = new DataSet();

            try
            {
                Query_str = "";
                Query_str = "select Ryear,Rmonth,Rate from PBR_Discount_Master   order by Ryear,Rmonth";
                ds_PBR = new DataSet();
                ds_PBR = obj_DBaccess_Idikar.viewDatasetSQL(Query_str);

            }
            catch
            {

            }

            if ((Plan_code == "SP+"))
            {
                if (currency == "USD")
                {
                    my_adc = 5.5;
                    admin_charge5 = 5.5;
                    admin_charge6 = 8;
                }
                else
                {
                    my_adc = 20;
                    admin_charge5 = 20;
                    admin_charge6 = 30;
                }




                v_ac = 0.0;
                Est_Charge1 = 0.055 / 12;
                Est_Charge2 = 0.065 / 12;
                Est_Charge3 = 0.065 / 12;
                Est_Charge4 = 0.065 / 12;

                Est_Charge11 = 0.05 / 12;
                Est_Charge22 = 0.055 / 12;
                Est_Charge33 = 0.06 / 12;


                double w_amt = 0;

                if (currency == "USD")
                {
                    w_amt = 136000000;
                }

                else
                {
                    w_amt = 600000000;
                }



                for (i = 0; i <= dst_count; i++)
                {
                    try
                    {
                        my_age = Convert.ToInt32(ds1.Tables[0].Rows[i][0]);
                        v_mort = Convert.ToDouble((double)ds1.Tables[0].Rows[i][1] / 12);
                        V_WAK = Convert.ToDouble(ds1.Tables[0].Rows[i][9]);
                        p_mon = Convert.ToInt32(ds1.Tables[0].Rows[i][10]);
                        V_RWAK = Convert.ToDouble(ds1.Tables[0].Rows[i][12]);
                        p_age = Convert.ToInt32(Math.Truncate((double)(i / 12)) + 1);
                        v_ci = Convert.ToDouble((double)ds1.Tables[0].Rows[i][2] / 12);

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




             
                        ann_prem = v_prem * frequency;
                        ann_prem2 = v_prem * frequency;



                        del_total = v_prem * frequency * cterm;



                        if (woc == 1)
                        {

                            if ((cterm - p_age) >= 0)
                            {
                                if (frequency == 12)
                                {

                                    woc_chr = (((Math.Min((del_total - (v_prem * (i + 1))), w_amt) * v_woc) * (1 + pwoc) + ((Math.Min((del_total - (v_prem * (i + 1))), w_amt) / 1000) * qwoc))) * (1 + V_RWAK);
                                    donation_Woc = (((Math.Min((del_total - (v_prem * (i + 1))), w_amt) * v_woc) * (1 + pwoc) + ((Math.Min((del_total - (v_prem * (i + 1))), w_amt) / 1000) * qwoc)));
                                 
                                }
                                else if (frequency == 1)
                                {
                                    woc_chr = ((Math.Min((del_total - (v_prem * p_age)), w_amt) * v_woc) * (1 + pwoc) + ((Math.Min((del_total - (v_prem * p_age)), w_amt) / 1000) * qwoc)) * (1 + V_RWAK);
                                    donation_Woc = ((Math.Min((del_total - (v_prem * p_age)), w_amt) * v_woc) * (1 + pwoc) + ((Math.Min((del_total - (v_prem * p_age)), w_amt) / 1000) * qwoc));
                                }
                                else if (frequency == 2)
                                {

                                    woc_chr = ((Math.Min((del_total - (v_prem * H)), w_amt) * v_woc) * (1 + pwoc) + ((Math.Min((del_total - (v_prem * H)), w_amt) / 1000) * qwoc)) * (1 + V_RWAK);
                                    donation_Woc = ((Math.Min((del_total - (v_prem * H)), w_amt) * v_woc) * (1 + pwoc) + ((Math.Min((del_total - (v_prem * H)), w_amt) / 1000) * qwoc));
                                       H1 = H1 + 1;

                                    if (H1 == 6)
                                    {
                                        H = H + 1;
                                        H1 = 0;
                                    }
                                }
                                else if (frequency == 4)
                                {
                                    woc_chr = ((Math.Min((del_total - (v_prem * H)), w_amt) * v_woc) * (1 + pwoc) + ((Math.Min((del_total - (v_prem * H)), w_amt) / 1000) * qwoc)) * (1 + V_RWAK);
                                    donation_Woc = ((Math.Min((del_total - (v_prem * H)), w_amt) * v_woc) * (1 + pwoc) + ((Math.Min((del_total - (v_prem * H)), w_amt) / 1000) * qwoc));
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
                            donation_Woc = 0;   
                        }


                        if (p_age > cterm)
                        {
                            my_prem = 0;
                            ann_prem = 0;
                        }


       

                        if (p_age <= cterm)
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


                        if (p_age <= cterm)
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



                

                        if (p_age <= v_trms)
                        {

                            if (v_trms > 9)
                            {
                                if (p_age == 1)
                                {
                                    Est_Charge = (ann_prem2 * Est_Charge11);
                                }
                                else if (p_age == 2)
                                {
                                    Est_Charge = (ann_prem2 * Est_Charge22);
                                }
                                else if (p_age == 3)
                                {
                                    Est_Charge = (ann_prem2 * Est_Charge33);
                                }
                                else
                                {
                                    Est_Charge = (ann_prem2 * Est_Charge4);
                                }
                            }

                            else
                            {

                                if (p_age == 1)
                                {
                                    Est_Charge = (ann_prem2 * Est_Charge1);
                                }
                                else
                                {
                                    Est_Charge = (ann_prem2 * Est_Charge4);
                                }
                            }

                        }
                        else
                        {
                            Est_Charge = 0;
                        }




                        if (p_age > 5)
                        {

                            NetCharge = NetCharge + admin_charge6 + Est_Charge;
                        }
                        else
                        {


                            NetCharge = NetCharge + admin_charge5 + Est_Charge;
                        }
                        


                        





                        if ((p_mon == 1) && (p_age == 1))
                        {
                            my_sar = (Math.Max(v_sa - v_prem, 0));
                        }
                        else
                        {
                            my_sar = (Math.Max(v_sa - my_fv0, 0));
                        }




                        ci_c = (((ci_sa * v_ci) * (1 + pci)) + ((ci_sa) * qci)) * (1 + V_RWAK);
                        donation_Ci = (((ci_sa * v_ci) * (1 + pci)) + ((ci_sa) * qci));
                       ptd_c = (((ptd_sa * v_ptd) * (1 + pptd)) + ((ptd_sa) * qptd)) * (1 + V_RWAK);
                       donation_Ptd = (((ptd_sa * v_ptd) * (1 + pptd)) + ((ptd_sa) * qptd));
                        hcb_c = (((hcb_sa * v_HCB) * (1 + pHcb)) + ((hcb_sa) * qHcb)) * (1 + V_RWAK);
                        donation_hcb = (((hcb_sa * v_HCB) * (1 + pHcb)) + ((hcb_sa) * qHcb));
                        adb_c = (((adb_sa * v_adb) * (1 + pAdb)) + ((adb_sa) * qAdb)) * (1 + V_RWAK);
                        donation_adb = (((adb_sa * v_adb) * (1 + pAdb)) + ((adb_sa) * qAdb));
                        ad_c = (((atpd_sa * v_ad) * (1 + pAD)) + ((atpd_sa) * qAD)) * (1 + V_RWAK);
                        donation_ad = (((atpd_sa * v_ad) * (1 + pAD)) + ((atpd_sa) * qAD));


                        if (my_age >= 75)
                        {
                            adb_c = 0;
                            donation_adb = 0;
                            ptd_c = 0;
                            donation_Ptd = 0;
                            woc_chr = 0;
                            donation_Woc = 0;
                        }
                        if (my_age >= 70)
                        {
                            hcb_c = 0;
                            donation_hcb = 0;
                            ad_c = 0;
                             donation_ad = 0;
                           
                        }

                        if (fib == 1)
                        {
                            v_fib_sa = Math.Max(((fib_term * 12) - i), 0) * fib_sa;
                  
                        }
                        else
                        {
                            v_fib_sa = 0;
                           

                        }
                        fib_c = (((v_fib_sa * v_FIB) * (1 + pfib)) + ((v_fib_sa) * qfib)) * (1 + V_RWAK);
                        donation_Fib = (((v_fib_sa * v_FIB) * (1 + pfib)) + ((v_fib_sa) * qfib));


                        //        '......................Education Sum at Risk...................

                        //'*******************************************************************
                        //'Admin Charge
                        //'*****************************************************************
                        if (p_age > 5)
                        {
                            my_fv0 = (my_prem + my_fv0) - admin_charge6 - Est_Charge;
                        }
                        else
                        {
                            my_fv0 = (my_prem + my_fv0) - admin_charge5 - Est_Charge;
                        }




                        //'*******************************************************************
                        //'Bonus  Allocation
                        //'*****************************************************************


                        if ((p_age == 1) && (p_mon == 1))
                        {
                            bonus = 0;
                          //  my_fv0 = my_fv0 + ((v_prem * bonus * v_freq * v_trms));


                         //   NetCharge = NetCharge - (v_prem * bonus * v_freq * cterm);
                        }


                        //'*****************************************************************
                        V_ND = 0;
                        if ((currency == "AED") && (v_sa >= 3000001) && bln_Non_Resident == false)
                        {
                            V_SD = -0.1;
                        }
                        else if ((currency == "USD") && (v_sa >= 816438) && bln_Non_Resident == false)
                        {
                            V_SD = -0.1;
                        }
                        else
                        {
                            V_SD = 0;
                        }
                        p = V_ND + V_SD + (Pload / 100);


                        if (((my_sar * v_mort) * (1 + p)) > 0)
                        {
                            Total_mort_charge = Total_mort_charge + ((my_sar * v_mort) * (1 + p));

                       //     donation = ((my_sar * v_mort) * (1 + p));
                        }



                        mort_c = (((my_sar * v_mort) * (1 + p)) + ((my_sar / 1000) * (Qload / 12))) * (1 + V_WAK);

                        donation_Mort = (((my_sar * v_mort) * (1 + p)) + ((my_sar / 1000) * (Qload / 12))) ;
                    //    NetCharge = NetCharge + (mort_c) + (woc_chr / 1.15) + (ci_c / 1.15) + (ptd_c / 1.15) + (adb_c / 1.15) + (hcb_c / 1.15) + (fib_c / 1.15) + (ad_c / 1.15);
                        NetCharge = NetCharge + (mort_c) + (woc_chr ) + (ci_c ) + (ptd_c) + (adb_c ) + (hcb_c) + (fib_c ) + (ad_c );

                        my_fv0 = Math.Max(my_fv0 - (mort_c + woc_chr + ci_c + ptd_c + adb_c + hcb_c + fib_c + ad_c), 0);

                        if (p_mon == 1)
                         {
                             donation=0;
                         }

                        donation = donation + donation_Mort + donation_Woc + donation_ad + donation_adb + donation_Ci + donation_hcb + donation_Fib + donation_Ptd;

                        Total_Donation = Total_Donation + (mort_c + woc_chr + ci_c + ptd_c + adb_c + hcb_c + fib_c + ad_c);



                        if ((p_age <= cterm))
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



                                PV_Mortality = PV_Mortality + ((double)Math.Max((donation_Mort + donation_Woc + donation_ad + donation_adb + donation_Ci + donation_hcb + donation_Fib + donation_Ptd), 0) * Math.Max(Convert.ToDouble(ds_PBR.Tables[0].Rows[i][2]), 0));

                            }
                            else
                            {
                                PV_Mortality = PV_Mortality;
                            }

                        }
                        catch (Exception ex)
                        {

                        }
   




                        //            '************************************************
                        //' Investment Charge  and Growth Rate  --
                        //'************************************************
                        invst_c = 0;
                        invst_topup1 = 0;
                        invst_topup2 = 0;
                        invst_topup3 = 0;

                   
                        //{
                        // ***********************************************************
                        //      Updates -Monthly IFMC .05/12 % =  0.000417
                        // 0.0005 + 0.000417   =0.000917

                        //*************************************************************

                         //   invst_c = Math.Max((my_fv0 * 0.0005), 0);
                       //     invst_topup1 = Math.Max((my_fvtopup * 0.0005), 0);

                        invst_c = Math.Max((my_fv0 * 0.000916666666666667), 0);
                        invst_topup1 = Math.Max((my_fvtopup * 0.000916666666666667), 0);


                        my_fv0 = (Math.Max(my_fv0 - invst_c, 0)) * (1 + v_grth);
                        my_fvtopup = (Math.Max(my_fvtopup - invst_topup1, 0)) * (1 + v_grth);

                        NetCharge = NetCharge + invst_c;





                        if (my_fvtopup < 0)
                        {
                            my_fv0 = my_fv0 + my_fvtopup;
                            my_fvtopup = 0;
                        }



                        my_fv = my_fv0 + my_fvtopup;

                        my_fv2 = my_fv0 + my_fvtopup;

                        if ((my_fv <= 0) && p_age <= 20 && (p_mon == 12))
                        {
                            dsFund.Clear();

                            break;
                        }


                        //'******************Tom and Rameez on 27-Jan-2015*************
                        //' Removed Processing fee for encashment
                        //' 27.5 USD & 100 AED
                        //'******************Tom***************************************



                        if ((my_fv <= 0) && (p_age <= 20))
                        {
                            dsFund.Clear();
                            Fund_bool = true;
                            break;
                        }
                        double surr_rate = 0;

                        double surrenderCharge = 0;

                        if ((p_age > 0 && p_age <= 20))
                        {


                            if ((p_age==1 ) && (p_mon == 1))
                            {
                               // Query_str = "SELECT rate from SurrenderCharge where PolicyYear =" + p_age + " and Term =" + v_trms + "";
                                Query_str = "SELECT rate from SurrenderCharge where  Term =" + v_trms + "  order by PolicyYear asc ";
                                dst_SurrenderCharge = new DataSet();
                                dst_SurrenderCharge = obj_DBaccess_Idikar.viewDataset(Query_str);
                            }

                            if ((p_age <= v_trms))
                            {


                                if (dst_SurrenderCharge.Tables[0].Rows.Count > 0)
                                {
                                    v_csv = Math.Max(my_fv0 - (((double)dst_SurrenderCharge.Tables[0].Rows[p_age - 1][0] * v_prem * v_freq)), 0) + my_fvtopup;

                                    surrenderCharge = (double)dst_SurrenderCharge.Tables[0].Rows[p_age - 1][0] * v_prem * v_freq;
                                    surr_rate = (double)dst_SurrenderCharge.Tables[0].Rows[p_age - 1][0] * 100;

                                }
                            }

                        }



                        double deathbenefit = 0;
                   


                        if ((p_age <= v_trms) && (p_mon == 12))
                        {
                            if ((currency == "USD"))
                            {
                                v_csv = v_csv - 30;
                                surrenderCharge = surrenderCharge + 30;

                            }
                            else{
                                v_csv = v_csv - 100;
                                surrenderCharge = surrenderCharge + 100;
                            }

                            if ((my_fv2)>0)
                            {

                                if (v_sa >= my_fv2)
                                {
                                    deathbenefit=v_sa;
                                }
                                else
                                {
                                    deathbenefit = my_fv2;
                                }
                            }
                            else{
                                deathbenefit = 0;
                                donation = 0;
                            }
  
                    if (p_mon == 12)
                    {
                        if (p_age == v_trms)
                        {

                            PBR_Month = (double)(PV_Mortality / PV_Contribution) * 100;

                        }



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
                            dr["PBR"] = PBR_Month;
                            dt.Rows.Add(dr);
                            NetCharge = 0;


                        }
                        }



                    }
                    catch
                    { }
                }       //---   sp +

            }

            if ((Fund_bool == false) && (PW_bool == false) && (RW_bool == false) && (PW_bool_Decrease == false) && (RW_bool_Decrease == false))
            {

                dsFund.Tables.Add(dt);
                dsFund.Tables.Add(dt2);
            }
            return dsFund;
        }





        public DataSet cal_contribution_IdikharSecureSingle(string Plan_code, int joint, double v_prem, string currency, int frequency, int v_trms, int v_age, int v_gndr, int v_smoker, double growth, double v_sa, int Nation_discount, int pw, int pw1, int pw2, int pw3, double withdrawal1, double withdrawal2, double withdrawal3, int rw, int regYear, int regwNo, double regwAmt, int freq, int woc, int ci, int ptd, int hcb, int adb, int atpd, int fib, int woc_type, double ci_sa, double ptd_sa, double hcb_sa, double adb_sa, double atpd_sa, double fib_sa, int fib_term, double Pload, double Qload, double pwocLoad, double qwocload, double Pciload, double Qciload, double Pptdload, double qptdload, double pHcbload, double qHcbload, double pAdbload, double qAdbload, double pAtpdload, double qAtpdload, double pfibload, double qfibload, int edu, int edu1, double amount1, int Syear1, int Eyear1, int StartYear1, int EndYear1, double index1, int edu2, double amount2, int Syear2, int Eyear2, int StartYear2, int EndYear2, double index2, int edu3, double amount3, int Syear3, int Eyear3, int StartYear3, int EndYear3, double index3, int edu4, double amount4, int Syear4, int Eyear4, int StartYear4, int EndYear4, double index4, Boolean bln_Non_Resident, int cterm)
        {
            frequency = 1;
            Nation_discount = 0;

            PW_bool = false;
            RW_bool = false;
            Fund_bool = false;
            PW_bool_Decrease = false;
            RW_bool_Decrease = false;
            double premium = 0;
            double v_freq = frequency;
            double v_csv = 0;
            double my_fvtopup = 0;
            int age5 = 0;
            int test_age;
            DataSet ds1 = new DataSet();
            DataSet ds2 = new DataSet();
            DataSet dsFund = new DataSet();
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
            int p_mon = 0;
            int dst_count = 0;
            double my_fv0 = 0;
            double v_fund19y;
            double tot_prem = 0;
            double my_prem = 0;
            double ci_c = 0;
            double adb_c = 0;
            double hcb_c = 0;
            double ad_c = 0;
            double fib_c = 0;

            double ptd_c = 0;
            int prem_incr = 0;
            double woc_chr = 0;
            int p_age = 0;
            double ec_chrg = 0;
            double mort_c = 0;
            double Total_mort_charge = 0;
            int i = 0;
            int my_age = 0;
            double v_mort = 0;
            double V_WAK = 0;
            double V_RWAK = 0;
            double invst_c = 0;
            double my_fv = 0;
            double my_fv2 = 0;
            Boolean bln_load = false;
            double ann_prem = 0;
            double ann_prem2 = 0;

            double p = 0;
            double q = 0;
            double p2 = 0;
            double q2 = 0;
            double V_ND = 0;
            double V_SD = 0;
            double v_ptd = 0;
            double v_FIB = 0;
            double v_adb = 0;
            double v_HCB = 0;
            double v_ad = 0;
            double v_ac = 0;
            double my_adc = 0;
            double my_sar = 0;
            double min_prem = 0;
            double v_woc = 0;
            double pwoc = 0;
            double p2woc = 0;
            double qwoc = 0;
            double q2woc = 0;
            double pci = 0;
            double qci = 0;
            double v_ci = 0;
            double pHcb = 0;
            double p2Hcb = 0;
            double qHcb = 0;
            double pAdb = 0;
            double qAdb = 0;
            double pAD = 0;
            double pfib = 0;
            double qfib = 0;
            double qAD = 0;
            double donation = 0;
            double donation_Mort = 0;
            double donation_Ci = 0;
            double donation_Ptd = 0;
            double donation_Woc = 0;
            double donation_Fib = 0;
            double donation_adb = 0;
            double donation_ad = 0;
            double donation_hcb = 0;
            double Total_Donation = 0;




            int H = 1;
            int H1 = 0;
            double pptd = 0;
            double qptd = 0;
            double v_fib_sa = 0;
            double del_total = 0;
            double bonus = 0;
           
            Edu_total1 = 0;
            Edu_total2 = 0;
            Edu_total3 = 0;
            Edu_total4 = 0;
            dst_edu = new DataSet();
            dst_edu.Clear();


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
            dt.Columns.Add(new DataColumn("NetCharge", typeof(double)));
            dt.Columns.Add(new DataColumn("PBR", typeof(double)));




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
            dt2.Columns.Add(new DataColumn("NetCharge", typeof(double)));




            DataTable dtedu = new DataTable();
            dtedu.Clear();
            dtedu.Columns.Add("PlanYear");
            dtedu.Columns.Add("ChildOne");
            dtedu.Columns.Add("ChildTwo");
            dtedu.Columns.Add("ChildThree");
            dtedu.Columns.Add("ChildFour");
            dtedu.Columns.Add("EncashValue");

            //'*************************Education Option*****************
            //double EduWAmt1, EduWAmt2, EduWAmt3, EduWAmt4;
            //int syear1, syear2, syear3, syear4;
            //int Eyear1, Eyear2, Eyear3, Eyear4;
            //double index1, index2, index3, index4;

            double Amtchild1, Amtchild2, Amtchild3, Amtchild4;
            //int Syearchild1, Syearchild2, Syearchild3, Syearchild4;
            //int Eyearchild1, Eyearchild2, Eyearchild3, Eyearchild4;
            Amtchild1 = 0;
            Amtchild2 = 0;
            Amtchild3 = 0;
            Amtchild4 = 0;

            DataSet dst_SurrenderCharge = new DataSet();


            del_total = Convert.ToDouble(v_prem) * frequency * v_trms;

            PV_Contribution = v_prem;


            //'*****************************************************************************************
            if (ci == 1)
            {
                pci = (Pciload / 100);
                qci = Qciload / (1000 * 12);

            }
            if (adb == 1)
            {
                pAdb = (pAdbload / 100);
                qAdb = qAdbload / (1000 * 12);

            }
            if (atpd == 1)
            {
                pAD = (pAtpdload / 100);
                qAD = qAtpdload / (1000 * 12);

            }
            if (hcb == 1)
            {
                pHcb = (pHcbload / 100);
                qHcb = 0;

            }








            if (woc == 1)
            {


                if ((currency == "AED") && (del_total >= 3000001) && bln_Non_Resident == false)
                {
                    pwoc = (((pwocLoad / 100) - (0.1 + (Nation_discount == 1 ? 0.25 : 0))));
                    qwoc = qwocload / 12;


                }
                else if ((currency == "USD") && (del_total >= 816438) && bln_Non_Resident == false)
                {
                    pwoc = (((pwocLoad / 100) - (0.1 + (Nation_discount == 1 ? 0.25 : 0))));
                    qwoc = qwocload / 12;


                }
                else
                {
                    pwoc = (((pwocLoad / 100) - (0 + (Nation_discount == 1 ? 0.25 : 0))));
                    qwoc = qwocload / 12;

                }
            }


            if (ptd == 1)
            {


                if (Pptdload > 0 || qptdload > 0)
                {
                    bln_load = true;

                }





                if ((currency == "AED") && (ptd_sa >= 3000001) && bln_Non_Resident == false)
                {
                    pptd = (((Pptdload / 100) - (0.1 + (Nation_discount == 1 ? 0.25 : 0))));
                    qptd = qptdload / (1000 * 12);
                }
                else if ((currency == "USD") && (ptd_sa >= 816438) && bln_Non_Resident == false)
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


            if (fib == 1)
            {

                if ((currency == "AED") && ((fib_term * 12 * fib_sa) >= 3000001) && bln_Non_Resident == false)
                {
                    pfib = (((pfibload / 100) - (0.1 + (Nation_discount == 1 ? 0.25 : 0))));
                    qfib = qfibload / (1000 * 12);
                }
                else if ((currency == "USD") && ((fib_term * 12 * fib_sa) >= 816438) && bln_Non_Resident == false)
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




            }



            bonus = 0;

            v_grth = Math.Pow((1 + (growth * .01)), 0.08333333333333) - 1;




            if ((v_gndr == 0) && (v_smoker == 0))
            {
                Query_str = "SELECT AGE,MORT ,CI,PTD,WOC,ADB,FIB,HCB,TI,WAK, MONS,atpd,RWAK,CIM_SUP FROM rates_Secure,MONS where AGE >=" + v_age + " order by AGE,MONS";
            }

            else if ((v_gndr == 1) && (v_smoker == 0))
            {
                Query_str = "SELECT AGE,MORTF ,CIF,PTDF,WOCF,ADBF,FIBF,HCBF,TIF,WAK, MONS,atpdf,RWAK,CIF_SUP FROM rates_Secure,MONS where AGE >=" + v_age + " order by AGE,MONS";
            }

            else if ((v_gndr == 1) && (v_smoker == 1))
            {
                Query_str = "SELECT AGE,MORTFS ,CIFS,PTDFS,WOCFS,ADBFS,FIBFS,HCBFS,TIFS,WAK, MONS,atpdfs,RWAK,CIFS_SUP FROM rates_Secure,MONS where AGE >=" + v_age + " order by AGE,MONS";
            }
            else if ((v_gndr == 0) && (v_smoker == 1))
            {
                Query_str = "SELECT AGE,MORTS ,CIS,PTDS,WOCS,ADBS,FIBS,HCBS,TIS ,WAK, MONS,atpds,RWAK,CIMS_SUP FROM rates_Secure,MONS where AGE >=" + v_age + " order by AGE,MONS";
            }

            ds1 = new DataSet();
            ds1 = obj_DBaccess_Idikar.viewDataset(Query_str);

            dst_count = ds1.Tables[0].Rows.Count - 1;

            double admin_charge5, admin_charge6, Est_Charge1, Est_Charge2, Est_Charge3, Est_Charge4 = 0;

            double Est_Charge = 0;


            DataSet ds_PBR = new DataSet();

            try
            {
                Query_str = "";
                Query_str = "select Ryear,Rmonth,Rate from PBR_Discount_Master   order by Ryear,Rmonth";
                ds_PBR = new DataSet();
                ds_PBR = obj_DBaccess_Idikar.viewDatasetSQL(Query_str);

            }
            catch
            {

            }

            if ((Plan_code == "SP+"))
            {
                if (currency == "USD")
                {
                    my_adc = 5.5;
                    admin_charge5 = 5.5;
                    admin_charge6 = 8;
                }
                else
                {
                    my_adc = 20;
                    admin_charge5 = 20;
                    admin_charge6 = 30;
                }




                v_ac = 0.0;
                Est_Charge1 = 0.04/ 12;
                Est_Charge2 = 0.02 / 12;
                Est_Charge3 = 0.01 / 12;
                Est_Charge4 = 0;

           

                double w_amt = 0;

                if (currency == "USD")
                {
                    w_amt = 136000000;
                }

                else
                {
                    w_amt = 600000000;
                }



                for (i = 0; i <= dst_count; i++)
                {
                    try
                    {
                        my_age = Convert.ToInt32(ds1.Tables[0].Rows[i][0]);
                        v_mort = Convert.ToDouble((double)ds1.Tables[0].Rows[i][1] / 12);
                        V_WAK = Convert.ToDouble(ds1.Tables[0].Rows[i][9]);
                        p_mon = Convert.ToInt32(ds1.Tables[0].Rows[i][10]);
                        V_RWAK = Convert.ToDouble(ds1.Tables[0].Rows[i][12]);
                        p_age = Convert.ToInt32(Math.Truncate((double)(i / 12)) + 1);
                        v_ci = Convert.ToDouble((double)ds1.Tables[0].Rows[i][2] / 12);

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

                        ann_prem = v_prem;
                        ann_prem2 = v_prem ;



                        del_total = v_prem * frequency * cterm;



                        if (woc == 1)
                        {

                            if ((cterm - p_age) >= 0)
                            {
                                if (frequency == 12)
                                {

                                    woc_chr = (((Math.Min((del_total - (v_prem * (i + 1))), w_amt) * v_woc) * (1 + pwoc) + ((Math.Min((del_total - (v_prem * (i + 1))), w_amt) / 1000) * qwoc))) * (1 + V_RWAK);
                                    donation_Woc = (((Math.Min((del_total - (v_prem * (i + 1))), w_amt) * v_woc) * (1 + pwoc) + ((Math.Min((del_total - (v_prem * (i + 1))), w_amt) / 1000) * qwoc)));

                                }
                                else if (frequency == 1)
                                {
                                    woc_chr = ((Math.Min((del_total - (v_prem * p_age)), w_amt) * v_woc) * (1 + pwoc) + ((Math.Min((del_total - (v_prem * p_age)), w_amt) / 1000) * qwoc)) * (1 + V_RWAK);
                                    donation_Woc = ((Math.Min((del_total - (v_prem * p_age)), w_amt) * v_woc) * (1 + pwoc) + ((Math.Min((del_total - (v_prem * p_age)), w_amt) / 1000) * qwoc));
                                }
                                else if (frequency == 2)
                                {

                                    woc_chr = ((Math.Min((del_total - (v_prem * H)), w_amt) * v_woc) * (1 + pwoc) + ((Math.Min((del_total - (v_prem * H)), w_amt) / 1000) * qwoc)) * (1 + V_RWAK);
                                    donation_Woc = ((Math.Min((del_total - (v_prem * H)), w_amt) * v_woc) * (1 + pwoc) + ((Math.Min((del_total - (v_prem * H)), w_amt) / 1000) * qwoc));
                                    H1 = H1 + 1;

                                    if (H1 == 6)
                                    {
                                        H = H + 1;
                                        H1 = 0;
                                    }
                                }
                                else if (frequency == 4)
                                {
                                    woc_chr = ((Math.Min((del_total - (v_prem * H)), w_amt) * v_woc) * (1 + pwoc) + ((Math.Min((del_total - (v_prem * H)), w_amt) / 1000) * qwoc)) * (1 + V_RWAK);
                                    donation_Woc = ((Math.Min((del_total - (v_prem * H)), w_amt) * v_woc) * (1 + pwoc) + ((Math.Min((del_total - (v_prem * H)), w_amt) / 1000) * qwoc));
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
                            donation_Woc = 0;
                        }


                        if (p_age > cterm)
                        {
                            my_prem = 0;
                            ann_prem = 0;
                        }


                 
                        if (p_age <= cterm)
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

                  


                 
                                if (p_age == 1)
                                {
                                    Est_Charge = (ann_prem2 * Est_Charge1);
                                }
                                else if (p_age == 2)
                                {
                                    Est_Charge = (ann_prem2 * Est_Charge2);
                                }
                                else if (p_age == 3)
                                {
                                    Est_Charge = (ann_prem2 * Est_Charge3);
                                }
                                else
                                {
                                    Est_Charge = 0;
                                }



                                if (p_age > 5)
                                {

                                    NetCharge = NetCharge + admin_charge6 + Est_Charge;
                                }
                                else
                                {


                                    NetCharge = NetCharge + admin_charge5 + Est_Charge;
                                }
                        



                        if ((p_mon == 1) && (p_age == 1))
                        {
                            my_sar = (Math.Max(v_sa - v_prem, 0));
                        }
                        else
                        {
                            my_sar = (Math.Max(v_sa - my_fv0, 0));
                        }




                        ci_c = (((ci_sa * v_ci) * (1 + pci)) + ((ci_sa) * qci)) * (1 + V_RWAK);
                        donation_Ci = (((ci_sa * v_ci) * (1 + pci)) + ((ci_sa) * qci));
                        ptd_c = (((ptd_sa * v_ptd) * (1 + pptd)) + ((ptd_sa) * qptd)) * (1 + V_RWAK);
                        donation_Ptd = (((ptd_sa * v_ptd) * (1 + pptd)) + ((ptd_sa) * qptd));
                        hcb_c = (((hcb_sa * v_HCB) * (1 + pHcb)) + ((hcb_sa) * qHcb)) * (1 + V_RWAK);
                        donation_hcb = (((hcb_sa * v_HCB) * (1 + pHcb)) + ((hcb_sa) * qHcb));
                        adb_c = (((adb_sa * v_adb) * (1 + pAdb)) + ((adb_sa) * qAdb)) * (1 + V_RWAK);
                        donation_adb = (((adb_sa * v_adb) * (1 + pAdb)) + ((adb_sa) * qAdb));
                        ad_c = (((atpd_sa * v_ad) * (1 + pAD)) + ((atpd_sa) * qAD)) * (1 + V_RWAK);
                        donation_ad = (((atpd_sa * v_ad) * (1 + pAD)) + ((atpd_sa) * qAD));


                        if (my_age >= 75)
                        {
                            adb_c = 0;
                            donation_adb = 0;
                            ptd_c = 0;
                            donation_Ptd = 0;
                            woc_chr = 0;
                            donation_Woc = 0;
                        }
                        if (my_age >= 70)
                        {
                            hcb_c = 0;
                            donation_hcb = 0;
                            ad_c = 0;
                            donation_ad = 0;

                        }

                        if (fib == 1)
                        {
                            v_fib_sa = Math.Max(((fib_term * 12) - i), 0) * fib_sa;

                        }
                        else
                        {
                            v_fib_sa = 0;


                        }
                        fib_c = (((v_fib_sa * v_FIB) * (1 + pfib)) + ((v_fib_sa) * qfib)) * (1 + V_RWAK);
                        donation_Fib = (((v_fib_sa * v_FIB) * (1 + pfib)) + ((v_fib_sa) * qfib));


                        //        '......................Education Sum at Risk...................

                        //'*******************************************************************
                        //'Admin Charge
                        //'*****************************************************************
                        if (p_age > 5)
                        {
                            my_fv0 = (my_prem + my_fv0) - admin_charge6 - Est_Charge;
                        }
                        else
                        {
                            my_fv0 = (my_prem + my_fv0) - admin_charge5 - Est_Charge;
                        }




                        //'*******************************************************************
                        //'Bonus  Allocation
                        //'*****************************************************************


                        if ((p_age == 1) && (p_mon == 1))
                        {
                           // my_fv0 = my_fv0 + ((v_prem * bonus * v_freq * v_trms));
                            my_fv0 = my_fv0 + ((v_prem * bonus * 1 * v_trms));
                        }


                        //'*****************************************************************
                        V_ND = 0;
                        if ((currency == "AED") && (v_sa >= 3000001) && bln_Non_Resident == false)
                        {
                            V_SD = -0.1;
                        }
                        else if ((currency == "USD") && (v_sa >= 816438) && bln_Non_Resident == false)
                        {
                            V_SD = -0.1;
                        }
                        else
                        {
                            V_SD = 0;
                        }
                        p = V_ND + V_SD + (Pload / 100);


                        if (((my_sar * v_mort) * (1 + p)) > 0)
                        {
                            Total_mort_charge = Total_mort_charge + ((my_sar * v_mort) * (1 + p));

                            //     donation = ((my_sar * v_mort) * (1 + p));
                        }



                        mort_c = (((my_sar * v_mort) * (1 + p)) + ((my_sar / 1000) * (Qload / 12))) * (1 + V_WAK);

                        donation_Mort = (((my_sar * v_mort) * (1 + p)) + ((my_sar / 1000) * (Qload / 12)));

                        //NetCharge = NetCharge + (mort_c) + (woc_chr / 1.15) + (ci_c / 1.15) + (ptd_c / 1.15) + (adb_c / 1.15) + (hcb_c / 1.15) + (fib_c / 1.15) + (ad_c / 1.15);

                        NetCharge = NetCharge + (mort_c) + (woc_chr ) + (ci_c ) + (ptd_c ) + (adb_c ) + (hcb_c ) + (fib_c) + (ad_c );

                        my_fv0 = Math.Max(my_fv0 - (mort_c + woc_chr + ci_c + ptd_c + adb_c + hcb_c + fib_c + ad_c), 0);

                        if (p_mon == 1)
                        {
                            donation = 0;
                        }

                        donation = donation + donation_Mort + donation_Woc + donation_ad + donation_adb + donation_Ci + donation_hcb + donation_Fib + donation_Ptd;

                        Total_Donation = Total_Donation + (mort_c + woc_chr + ci_c + ptd_c + adb_c + hcb_c + fib_c + ad_c);


                        try
                        {

                            if (my_fv0 > 0)
                            {



                                PV_Mortality = PV_Mortality + ((double)Math.Max((donation_Mort + donation_Woc + donation_ad + donation_adb + donation_Ci + donation_hcb + donation_Fib + donation_Ptd), 0) * Math.Max(Convert.ToDouble(ds_PBR.Tables[0].Rows[i][2]), 0));

                            }
                            else
                            {
                                PV_Mortality = PV_Mortality;
                            }

                        }
                        catch (Exception ex)
                        {

                        }
   


                        //            '************************************************
                        //' Investment Charge  and Growth Rate
                        //'************************************************
                        invst_c = 0;


                        //{
                        // ***********************************************************
                        //      Updates -Monthly IFMC .05/12 % =  0.000417
                        // 0.0005 + 0.000417   =0.000917

                        //*************************************************************

                        //   invst_c = Math.Max((my_fv0 * 0.0005), 0);



                        invst_c = Math.Max((my_fv0 * 0.000916666666666667), 0);

                        NetCharge = NetCharge + invst_c;

                        my_fv0 = (Math.Max(my_fv0 - invst_c, 0)) * (1 + v_grth);
                        my_fvtopup = (Math.Max(my_fvtopup - 0, 0)) * (1 + v_grth);




                        if (my_fvtopup < 0)
                        {
                            my_fv0 = my_fv0 + my_fvtopup;
                            my_fvtopup = 0;
                        }



                        my_fv = my_fv0 + my_fvtopup;

                        my_fv2 = my_fv0 + my_fvtopup;

                        if ((my_fv <= 0) && p_age <= 20 && (p_mon == 12))
                        {
                            dsFund.Clear();

                            break;
                        }


                        //'******************Tom and Rameez on 27-Jan-2015*************
                        //' Removed Processing fee for encashment
                        //' 27.5 USD & 100 AED
                        //'******************Tom***************************************



                        if ((my_fv <= 0) && (p_age <= 20))
                        {
                            dsFund.Clear();
                            Fund_bool = true;
                            break;
                        }
                        double surr_rate = 0;

                        double surrenderCharge = 0;

                        if ((p_age > 0 && p_age <= 20))
                        {



                         if (p_age == 1)
                         {
                             v_csv = Math.Max(my_fv0 - (((double).07 * v_prem * 1)), 0) + my_fvtopup;
                             surrenderCharge = (double) .07 * v_prem * v_freq;
                             surr_rate =7;
                         }
                         else  if (p_age == 2)
                         {
                             v_csv = Math.Max(my_fv0 - (((double).03 * v_prem * 1)), 0) + my_fvtopup;
                             surrenderCharge = (double).03 * v_prem * v_freq;
                             surr_rate =3;
                         }
                         else if (p_age ==3)
                         {
                             v_csv = Math.Max(my_fv0 - (((double).01 * v_prem * 1)), 0) + my_fvtopup;
                             surrenderCharge = (double).01 * v_prem * v_freq;
                             surr_rate = 1;
                         }
                         else
                         {
                             v_csv = Math.Max((my_fv0 ), 0) + my_fvtopup;
                             surrenderCharge = 0;
                             surr_rate = 0;
                         }

                        }



                        double deathbenefit = 0;



                        if ((p_age <= v_trms) && (p_mon == 12))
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
                            }

                            PBR_Month = (double)(PV_Mortality / PV_Contribution) * 100;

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
                            dr["PBR"] = PBR_Month;

                            dt.Rows.Add(dr);

                            NetCharge = 0;
                        }



                    }
                    catch
                    { }
                }       //---   sp +

            }

            if ((Fund_bool == false) && (PW_bool == false) && (RW_bool == false) && (PW_bool_Decrease == false) && (RW_bool_Decrease == false))
            {

                dsFund.Tables.Add(dt);
                dsFund.Tables.Add(dt2);
            }
            return dsFund;
        }



    }
}