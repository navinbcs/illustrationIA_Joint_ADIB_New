using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.OleDb;
using System.Data;

namespace WebIllustration.App_Code
{
    public class Savingscalc : DBaccess
    {
        public string Query_str = "";
        public DataSet dst;
        public double Est_charge1, Est_charge2, Est_charge3, Est_charge4, Est_charge5, Est_charge6, Est_charge;
        public double my_fv0, my_fv2, mortality;
        public double Sur_charge1, Sur_charge2, Sur_charge3, Sur_charge4, Sur_charge5, Sur_charge6;
        public double Invest_charge15, Invest_charge610, Invest_charge1199;
        public double my_sar, total_charge, Annual_charge, fund_value, Enchash_value;
        public decimal sum_risk;
        public double invest_charge, v_grth;

        DBaccess obj_DBaccess = new DBaccess();

        public DataSet Calc(string Plan_code,int age, double contribution,string currency,int growth,int gender)
        {
            dst=new DataSet();
            int i = 0;
            int j = 0;
            DataTable dt = new DataTable();
            dt.Clear();
            dt.Columns.Add("Year");
            dt.Columns.Add("Contruibution");
            dt.Columns.Add("Fund_Value");
            dt.Columns.Add("Encashment_Value");
            dt.Columns.Add("Base_Death");
           
         v_grth =Math.Pow((1 + (growth * .01)), 0.08333333333333) - 1;
          
            my_fv2 = 0;
            if (currency == "AED")
            {
                Annual_charge = 375;
            }
            else
            {
                Annual_charge = 100;
            }

            Query_str = "";

            if (gender==0)
            {
                Query_str = "select rate from mortality where AGE >='" + age + "' order by age asc";
            }
            else
            {
                Query_str = "select rateF from mortality where age >='" + age + "' order by age asc";
            }

            DataSet Dst2 = new DataSet();
            Dst2 = viewDataset2(Query_str);


            if (Plan_code == "MUT")
            {
                Est_charge1 = 0.03;
                Est_charge2 = 0.02;
                Est_charge3 = 0;
                Est_charge4 = 0;
                Sur_charge1 = 0.03;
                Sur_charge2 = 0.01;
                Sur_charge3 = 0;
                Sur_charge4 = 0;
                Invest_charge15 = 0.005 / 12;
                Invest_charge610 = 0.002 / 12;
                Invest_charge1199 = 0;
                my_fv0 = contribution;
            }

            else if (Plan_code == "WP")

            {

                Est_charge1 = 0.03;
                Est_charge2 = 0.02;
                Est_charge3 = 0.02;
                Est_charge4 = 0.02;
                Sur_charge1 = 0.075;
                Sur_charge2 = 0.05;
                Sur_charge3 = 0.03;
                Sur_charge4 = 0.01;
                Invest_charge15 = 0.01 / 12;
                Invest_charge610 = 0.007 / 12;
                Invest_charge1199 = 0.005 / 12;
                my_fv0 = contribution;

            }
            else if (Plan_code == "UP")
            {

                Est_charge1 = 0.02;
                Est_charge2 = 0.02;
                Est_charge3 = 0.02;
                Est_charge4 = 0.01;
                Sur_charge1 = 0.075;
                Sur_charge2 = 0.05;
                Sur_charge3 = 0.03;
                Sur_charge4 = 0.01;
                Invest_charge15 = 0.005 / 12;
                Invest_charge610 = 0.002 / 12;
                Invest_charge1199 = 0;
                my_fv0 = contribution;

            }

            else if (Plan_code == "UPHS")
            {

                Est_charge1 = 0.02;
                Est_charge2 = 0.02;
                Est_charge3 = 0;
                Est_charge4 = 0;
                Sur_charge1 = 0.03;
                Sur_charge2 = 0.01;
                Sur_charge3 = 0;
                Sur_charge4 = 0;
                Invest_charge15 = 0.005 / 12;
                Invest_charge610 = 0.002 / 12;
                Invest_charge1199 = 0;
                my_fv0 = contribution;

            }

                for (i = 0; i < (85 - age); i++)
                {
                    Est_charge = 0;
                    mortality = Convert.ToDouble((Dst2.Tables[0].Rows[i][0]));
                    if (i == 1)
                    {
                        Est_charge1 = Est_charge2;
                        Sur_charge1 = Sur_charge2;
                    }
                    else if (i == 2)
                    {
                        Est_charge1 = Est_charge3;
                        Sur_charge1 = Sur_charge3;
                    }
                    else if (i ==3)
                    {
                        Est_charge1 = Est_charge4;
                        Sur_charge1 = Sur_charge4;
                    }
                    else if (i > 3)
                    {
                        Est_charge1 = 0;
                        Sur_charge1 = 0;
                    }


                    if (i > 4)
                    {
                        Invest_charge15 = Invest_charge610;
                    }
                    if (i > 9)
                    {
                        Invest_charge15 = Invest_charge1199;
                    }









                    for (j = 1; j <= 12; j++)
                    {


                        if ((i == 0) && (j == 1))
                        {
                            my_sar = (contribution / 100);

                            if ((age < 60) && (my_sar > 500000) && (currency == "AED"))
                            {
                                my_sar = 500000;
                            }
                            if ((age >= 60) && (my_sar > 150000) && (currency == "AED"))
                            {
                                my_sar = 150000;
                            }
                            if ((age < 60) && (my_sar > (500000 / 3.671)) && (currency == "USD"))
                            {
                                my_sar = (500000 / 3.671);
                            }
                            if ((age >= 60) && (my_sar > (150000 / 3.671)) && (currency == "USD"))
                            {
                                my_sar =(150000 / 3.671);
                            } 


                            sum_risk = Convert.ToDecimal( my_sar * (mortality / 12) * 1.15);

                           

                            total_charge = (contribution * Est_charge1) + Annual_charge;
                            my_fv0 = Math.Max(my_fv0 - (total_charge), 0);
                            my_fv0 = (my_fv0 - (double)sum_risk);                                
                           invest_charge= my_fv0  * Invest_charge15;
                           my_fv0 = my_fv0 - invest_charge;
                           my_fv0 = my_fv0 * (double)(1 + v_grth);
                                         
                        }
                        else
                        {

                            if (j == 1)
                            {
                                my_sar = (Math.Max((contribution + (contribution / 100)) - my_fv0, 0));


                                if ((age < 60) && (my_sar > 500000) && (currency == "AED"))
                                {
                                    my_sar = 500000;
                                }
                                if ((age >= 60) && (my_sar > 150000) && (currency == "AED"))
                                {
                                    my_sar = 150000;
                                }
                                if ((age < 60) && (my_sar > (500000 / 3.671)) && (currency == "USD"))
                                {
                                    my_sar = (500000 / 3.671);
                                }
                                if ((age >= 60) && (my_sar > (150000 / 3.671)) && (currency == "USD"))
                                {
                                    my_sar = (150000 / 3.671);
                                } 

                                sum_risk = Convert.ToDecimal(my_sar * (mortality / 12) * 1.15);

                              
                                my_fv0 = (my_fv0 - (double)sum_risk);
                                total_charge = (contribution * Est_charge1) + Annual_charge;
                                my_fv0 = Math.Max(my_fv0 - (total_charge), 0);
                         
                       invest_charge = my_fv0 * Invest_charge15;
                       my_fv0 = my_fv0 - invest_charge;
                       my_fv0 = my_fv0 * (double)(1 + v_grth);
                                                  }
                            else
                            {
                                my_sar = (Math.Max((contribution + (contribution / 100)) - my_fv0, 0));


                                if ((age < 60) && (my_sar > 500000) && (currency == "AED"))
                                {
                                    my_sar = 500000;
                                }
                                if ((age >= 60) && (my_sar > 150000) && (currency == "AED"))
                                {
                                    my_sar = 150000;
                                }
                                if ((age < 60) && (my_sar > (500000 / 3.671)) && (currency == "USD"))
                                {
                                    my_sar = (500000 / 3.671);
                                }
                                if ((age >= 60) && (my_sar > (150000 / 3.671)) && (currency == "USD"))
                                {
                                    my_sar = (150000 / 3.671);
                                } 

                       sum_risk = Convert.ToDecimal(my_sar * (mortality / 12) * 1.15);
                      
                       my_fv0 = (my_fv0 - (double)sum_risk);
                       invest_charge = my_fv0 * Invest_charge15;
                       my_fv0 = my_fv0 - invest_charge;
                       my_fv0 = my_fv0 * (double)(1 + v_grth);
                                                  }

                            if (j == 12)
                            {
                                my_fv2 = my_fv0 - (contribution * Sur_charge1);
                            }
                        }






                    }
                    fund_value = System.Math.Round(my_fv0);
                    Enchash_value = System.Math.Round(my_fv2);
                   

                    DataRow dr = dt.NewRow();
                    dr["Year"] = i+1;
                    dr["Contruibution"] = contribution.ToString("#,##0");
                    dr["Fund_Value"] = fund_value.ToString("#,##0");
                    dr["Encashment_Value"] = Enchash_value.ToString("#,##0");

                    if (fund_value > (contribution + contribution / 100))
                    {
                        dr["Base_Death"] = fund_value.ToString("#,##0");
                    }
                    else
                    {
                        dr["Base_Death"] = (contribution + contribution / 100).ToString("#,##0");
                    }
                   
                    dt.Rows.Add(dr);

            
                }

                dst.Tables.Add(dt);
               
     




            return dst;
        
    }




        public DataSet CalcNewProduct(string Plan_code, int age, double contribution, string currency, double growth, int gender, int paymentTerm, int v_smoker, double v_sa)
        {
            dst = new DataSet();
            int i = 0;
            int j = 0;
            double p = 0;
            double mort_c = 0;
            int my_age = 0;
            int age_incr = 0;
         

            double donation = 0;
            double donation_Mort = 0;
            double Total_Donation = 0;

            double NetCharge = 0;

            double PBR_Month = 0;

            double PV_Contribution = 0;
            double PV_Mortality = 0;
            DataSet ds_PBR = new DataSet();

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
            dt2.Columns.Add(new DataColumn("PBR", typeof(double)));


            double Total_Contribution = contribution;
            double basic_contri = contribution;

            v_grth = Math.Pow((1 + (growth * .01)), 0.08333333333333) - 1;

            my_fv2 = 0;
            if (currency == "AED")
            {
                Annual_charge = 375;
            }
            else
            {
                Annual_charge = 100;
            }

            Query_str = "";




            if ((currency == "AED") && (v_sa >= 3000001))
            {
                p = - 0.1 ;
                
            }

            else if ((currency == "USD") && (v_sa >= 816438))
            {
                p = -0.1;
            }
            else
            {
                p = 0;
            }

  
            if ((gender == 0) && (v_smoker == 0))
            {
                Query_str = "SELECT MORT FROM rates where AGE >=" + age + "   order by age asc";


            }
            

            else if ((gender == 1) && (v_smoker == 0))
            {
                Query_str = "SELECT MORTF FROM rates where AGE >=" + age + "  order by age asc";
            
            }

            else if ((gender == 1) && (v_smoker == 1))
            {
                Query_str = "SELECT MORTFS FROM rates where AGE >=" + age + " order by age asc";
            }
            else if ((gender == 0) && (v_smoker == 1))
            {
                Query_str = "SELECT MORTS FROM rates where AGE >=" + age + " order by age asc";
            }







            DataSet Dst2 = new DataSet();
            Dst2 = viewDataset2(Query_str);
            try
            {
                Query_str = "";
                Query_str = "select Ryear,Rmonth,Rate from PBR_Discount_Master   order by Ryear,Rmonth";
                ds_PBR = new DataSet();
                ds_PBR = obj_DBaccess.viewDatasetSQL2(Query_str);

            }
            catch
            {

            }

            if (paymentTerm == 1)
            {
                Est_charge1 = 0.03;
                Est_charge2 = 0.03;
                Est_charge3 = 0;
                Est_charge4 = 0;
                Est_charge5 = 0;
                Est_charge6 = 0;

                Sur_charge1 = 0.06;
                Sur_charge2 = 0.03;
                Sur_charge3 = 0;
                Sur_charge4 = 0;
                Sur_charge5 = 0;
                Sur_charge6 = 0;

          //      Invest_charge15 = 0.01 / 12;

                // ***********************************************************
                //      Updates -Monthly IFMC  26/Apr/2022
                //.02/12   = 0.00166666666666667

                //*************************************************************

                Invest_charge15 = .00166666666666667;

     
                my_fv0 = contribution;
            }

             PV_Contribution = contribution;

            for (i = 0; i < (85 - age); i++)
            {
                donation = 0;

    
                mortality = Convert.ToDouble((double)Dst2.Tables[0].Rows[i][0] / 12);
                my_age = age + i;

        

     








                for (j = 1; j <= 12; j++)
                {



                    if (i ==0)
                    {


                        Est_charge = Est_charge1/12;
                      
                    }
                    else if (i == 1)
                    {

                        Est_charge = Est_charge2/12;
                       
                    }
                    else if (i == 2)
                    {
                        Est_charge = Est_charge4/12;
                       
                    }

                    else if (i == 3)
                    {
                        Est_charge = Est_charge5/12;
                    
                    }
                    else if (i >= 4)
                    {
                        Est_charge = Est_charge6/12;
                      
                    }


             

                    if ((i == 0) && (j == 1))
                    {
                        my_sar = (contribution / 100);

                        if ((age < 60) && (my_sar > 500000) && (currency == "AED"))
                        {
                            my_sar = 500000;
                        }
                        if ((age >= 60) && (my_sar > 150000) && (currency == "AED"))
                        {
                            my_sar = 150000;
                        }
                        if ((age < 60) && (my_sar > (500000 / 3.671)) && (currency == "USD"))
                        {
                            my_sar = (500000 / 3.671);
                        }
                        if ((age >= 60) && (my_sar > (150000 / 3.671)) && (currency == "USD"))
                        {
                            my_sar = (150000 / 3.671);
                        }
                             mort_c = (((my_sar * (mortality ) ) * (1 + p)) ) ;

                             donation_Mort = mort_c;



                  
                             sum_risk = Convert.ToDecimal(my_sar * (mortality) * (1 + p) * 1.15);


                             donation = donation + donation_Mort;
                             Total_Donation = Total_Donation + (mort_c * 1.15);

                        total_charge = (contribution * Est_charge) + Annual_charge;
                        my_fv0 = Math.Max(my_fv0 - (total_charge), 0);
                        my_fv0 = (my_fv0 - (double)sum_risk);
                        invest_charge = my_fv0 * Invest_charge15;
                        my_fv0 = my_fv0 - invest_charge;
                        my_fv0 = my_fv0 * (double)(1 + v_grth);

                        NetCharge = NetCharge + total_charge;
                        NetCharge = NetCharge + mort_c;
                        NetCharge = NetCharge + invest_charge;
                        try
                        {

                            if (my_fv0 > 0)
                            {



                                PV_Mortality = PV_Mortality + ((double)Math.Max((donation_Mort), 0) * Math.Max(Convert.ToDouble(ds_PBR.Tables[0].Rows[i][2]), 0));

                            }
                            else
                            {
                                PV_Mortality = PV_Mortality;
                            }

                        }
                        catch (Exception ex)
                        {

                        }

                    }
                    else
                    {

                        if (j == 1)
                        {
                       

                            my_sar = (Math.Max((contribution + (contribution / 100)) - my_fv0, 0));


                            if ((age < 60) && (my_sar > 500000) && (currency == "AED"))
                            {
                                my_sar = 500000;
                            }
                            if ((age >= 60) && (my_sar > 150000) && (currency == "AED"))
                            {
                                my_sar = 150000;
                            }
                            if ((age < 60) && (my_sar > (500000 / 3.671)) && (currency == "USD"))
                            {
                                my_sar = (500000 / 3.671);
                            }
                            if ((age >= 60) && (my_sar > (150000 / 3.671)) && (currency == "USD"))
                            {
                                my_sar = (150000 / 3.671);
                            }

                  
                            sum_risk = Convert.ToDecimal(my_sar * (mortality) * (1 + p) * 1.15);

                            mort_c = (((my_sar * (mortality )) * (1 + p)));

                            donation_Mort = mort_c;


                            donation = donation + donation_Mort;
                            Total_Donation = Total_Donation + (mort_c * 1.15);


                   

                            my_fv0 = (my_fv0 - (double)sum_risk);
                            total_charge = (basic_contri * Est_charge) + Annual_charge;
                            my_fv0 = Math.Max(my_fv0 - (total_charge), 0);

                            invest_charge = my_fv0 * Invest_charge15;
                            my_fv0 = my_fv0 - invest_charge;
                            my_fv0 = my_fv0 * (double)(1 + v_grth);

                            NetCharge = NetCharge + total_charge;
                            NetCharge = NetCharge + mort_c;
                            NetCharge = NetCharge + invest_charge;
                            try
                            {

                                if (my_fv0 > 0)
                                {



                                    PV_Mortality = PV_Mortality + ((double)Math.Max((donation_Mort), 0) * Math.Max(Convert.ToDouble(ds_PBR.Tables[0].Rows[i][2]), 0));

                                }
                                else
                                {
                                    PV_Mortality = PV_Mortality;
                                }

                            }
                            catch (Exception ex)
                            {

                            }
                        }
                        else
                        {


                            my_sar = (Math.Max((contribution + (contribution / 100)) - my_fv0, 0));


                            if ((age < 60) && (my_sar > 500000) && (currency == "AED"))
                            {
                                my_sar = 500000;
                            }
                            if ((age >= 60) && (my_sar > 150000) && (currency == "AED"))
                            {
                                my_sar = 150000;
                            }
                            if ((age < 60) && (my_sar > (500000 / 3.671)) && (currency == "USD"))
                            {
                                my_sar = (500000 / 3.671);
                            }
                            if ((age >= 60) && (my_sar > (150000 / 3.671)) && (currency == "USD"))
                            {
                                my_sar = (150000 / 3.671);
                            }

                            sum_risk = Convert.ToDecimal(my_sar * (mortality) * (1 + p) * 1.15);
                      

                           mort_c = (((my_sar * (mortality )) * (1 + p)));
                         
                           donation_Mort = mort_c;
                           donation = donation + donation_Mort;
                           Total_Donation = Total_Donation + (mort_c * 1.15);

                            my_fv0 = (my_fv0 - (double)sum_risk);
                            total_charge = (basic_contri * Est_charge) ;
                           
                            my_fv0 = Math.Max(my_fv0 - (total_charge), 0);
                            invest_charge = my_fv0 * Invest_charge15;
                            my_fv0 = my_fv0 - invest_charge;
                            my_fv0 = my_fv0 * (double)(1 + v_grth);
                            NetCharge = NetCharge + total_charge;
                            NetCharge = NetCharge + mort_c;
                            NetCharge = NetCharge + invest_charge;

                            try
                            {

                                if (my_fv0 > 0)
                                {



                                    PV_Mortality = PV_Mortality + ((double)Math.Max((donation_Mort), 0) * Math.Max(Convert.ToDouble(ds_PBR.Tables[0].Rows[i][2]), 0));

                                }
                                else
                                {
                                    PV_Mortality = PV_Mortality;
                                }

                            }
                            catch (Exception ex)
                            {

                            }
                        }

                 
                    }






                }
                double surr_rate = 0;

                double surrenderCharge = 0;
                double deathbenefit = 0;

                if (i == 0)
                {
                    my_fv2 = my_fv0 - (contribution * .06);
                    surr_rate = 6;
                    surrenderCharge = (double)0.06 * contribution;
                }
                else if (i == 1)
                {
                    my_fv2 = my_fv0 - (contribution * .03);
                    surr_rate = 3;


                    surrenderCharge = (double)0.03 * contribution ;
       
                }
                else
                {
                    my_fv2 = my_fv0 ;
                    surr_rate = 0;
                    surrenderCharge = 0;

                }


                fund_value = System.Math.Round(my_fv0);
                Enchash_value = System.Math.Round(my_fv2);


                if ((currency == "USD"))
                {
                    Enchash_value = Enchash_value - 30;
                    surrenderCharge = surrenderCharge + 30;
                }
                else
                {
                    Enchash_value = Enchash_value - 100;
                    surrenderCharge = surrenderCharge + 100;
                }


             

                if (Enchash_value < 0)
                {
                    Enchash_value = 0;
                }

                if ((my_fv2) > 0)
                {

                    if (v_sa >= fund_value)
                    {
                        deathbenefit = v_sa;
                    }
                    else
                    {
                        deathbenefit = fund_value;
                    }
                }
                else
                {
                    deathbenefit = 0;
                    donation = 0;
                    surrenderCharge = 0;
                }


                if ((i < 20) )
                {
                    DataRow dr = dt.NewRow();
                    dr["p_age"] = i+1;
                    dr["tot_prem"] = contribution;
                    dr["Fundvalue"] = Math.Max(fund_value, 0);
                    dr["Encashment"] = Enchash_value;
                    dr["Mortality"] = surrenderCharge;
                    dr["Donation"] = donation;
                    dr["DeathBenefit"] = deathbenefit;
                    dr["SurrenderRate"] = surr_rate;
                    dr["TotalDonation"] = Total_Donation;
                    dr["NetCharge"] = NetCharge;
                    dt.Rows.Add(dr);

                    NetCharge = 0;


                }

          

                if (  my_age>=59)
                {


                    if(my_age==59)
                    {
                        PBR_Month = (double)(PV_Mortality / PV_Contribution) * 100;
                        DataRow dr = dt2.NewRow();
                        dr["p_age"] = my_age+1;
                        dr["tot_prem"] = contribution;
                        dr["Fundvalue"] = Math.Max(fund_value, 0);
                        dr["Encashment"] = Enchash_value;
                        dr["Mortality"] = surrenderCharge;
                        dr["Donation"] = donation;
                        dr["DeathBenefit"] = deathbenefit;
                        dr["SurrenderRate"] = surr_rate;
                        dr["TotalDonation"] = Total_Donation;

                        dr["NetCharge"] = NetCharge;
                        dr["PBR"] = PBR_Month;
                        dt2.Rows.Add(dr);
               
                         


                    }

                
                    else   if(my_age==64)
                    {
                        PBR_Month = (double)(PV_Mortality / PV_Contribution) * 100;
                        DataRow dr = dt2.NewRow();
                        dr["p_age"] = my_age+1;
                        dr["tot_prem"] = contribution;
                        dr["Fundvalue"] = Math.Max(fund_value, 0);
                        dr["Encashment"] = Enchash_value;
                        dr["Mortality"] = surrenderCharge;
                        dr["Donation"] = donation;
                        dr["DeathBenefit"] = deathbenefit;
                        dr["SurrenderRate"] = surr_rate;
                        dr["TotalDonation"] = Total_Donation;
                        dr["NetCharge"] = NetCharge;
                        dr["PBR"] = PBR_Month;
                        dt2.Rows.Add(dr);
               

                         


                    }
                    else if (my_age == 69)
                    {
                        PBR_Month = (double)(PV_Mortality / PV_Contribution) * 100;
                        DataRow dr = dt2.NewRow();
                        dr["p_age"] = my_age+1;
                        dr["tot_prem"] = contribution;
                        dr["Fundvalue"] = Math.Max(fund_value, 0);
                        dr["Encashment"] = Enchash_value;
                        dr["Mortality"] = surrenderCharge;
                        dr["Donation"] = donation;
                        dr["DeathBenefit"] = deathbenefit;
                        dr["SurrenderRate"] = surr_rate;
                        dr["TotalDonation"] = Total_Donation;
                        dr["NetCharge"] = NetCharge;
                        dr["PBR"] = PBR_Month;
                        dt2.Rows.Add(dr);
               



                    }
                    else if (my_age == 74)
                    {
                        PBR_Month = (double)(PV_Mortality / PV_Contribution) * 100;
                        DataRow dr = dt2.NewRow();
                        dr["p_age"] = my_age+1;
                        dr["tot_prem"] = contribution;
                        dr["Fundvalue"] = Math.Max(fund_value, 0);
                        dr["Encashment"] = Enchash_value;
                        dr["Mortality"] = surrenderCharge;
                        dr["Donation"] = donation;
                        dr["DeathBenefit"] = deathbenefit;
                        dr["SurrenderRate"] = surr_rate;
                        dr["TotalDonation"] = Total_Donation;
                        dr["NetCharge"] = NetCharge;
                        dr["PBR"] = PBR_Month;
                        dt2.Rows.Add(dr);
               


                    }
                    else if (my_age == 79)

                    {

                        PBR_Month = (double)(PV_Mortality / PV_Contribution) * 100;
                        DataRow dr = dt2.NewRow();
                        dr["p_age"] = my_age+1;
                        dr["tot_prem"] = contribution;
                        dr["Fundvalue"] = Math.Max(fund_value, 0);
                        dr["Encashment"] = Enchash_value;
                        dr["Mortality"] = surrenderCharge;
                        dr["Donation"] = donation;
                        dr["DeathBenefit"] = deathbenefit;
                        dr["SurrenderRate"] = surr_rate;
                        dr["TotalDonation"] = Total_Donation;
                        dr["NetCharge"] = NetCharge;
                        dr["PBR"] = PBR_Month;
                        dt2.Rows.Add(dr);
               


                    }

                    else if (my_age == 84)
                    {

                        PBR_Month = (double)(PV_Mortality / PV_Contribution) * 100;

                        DataRow dr = dt2.NewRow();
                        dr["p_age"] = my_age+1;
                        dr["tot_prem"] = contribution;
                        dr["Fundvalue"] = Math.Max(fund_value, 0);
                        dr["Encashment"] = Enchash_value;
                        dr["Mortality"] = surrenderCharge;
                        dr["Donation"] = donation;
                        dr["DeathBenefit"] = deathbenefit;
                        dr["SurrenderRate"] = surr_rate;
                        dr["TotalDonation"] = Total_Donation;
                        dr["NetCharge"] = NetCharge;
                        dr["PBR"] = PBR_Month;
                        dt2.Rows.Add(dr);
               



                    }

               
                    else
                    {
                     
                    }

             
                 
                }

            }

            dst.Tables.Add(dt);
            dst.Tables.Add(dt2);




            return dst;

        }
   
    }
}
