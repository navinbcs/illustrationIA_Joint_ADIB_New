using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.OleDb;
using System.Data;
using WebIllustration;

namespace WebIllustration.App_Code
{
    public class Termcalc : DBaccess
    {
        public string Query_str = "";
        Double Woc_Rate, Woc_Rate2 = 0;
        public int calc(string plancode, int jointlife, int frequency, int growthrate, int age, int term, int gender, int smoker, Double sa, Double PercentageLoad, Double PermileLoad, string currency, int Nation_discount, int woc_e, int ci, int ptd, int adb, int atptd, int fib, Double fib_trm, Double ci_sa, Double ci_p_Load, Double ci_m_load, Double ptd_sa, Double ptd_p_load, Double ptd_m_load, Double adb_sa, Double adb_p_load, Double adb_m_load, Double atptd_sa, Double atptd_p_load, Double atptd_m_load, Double fib_sa, Double fib_p_load, Double fib_m_load, int age2, int gender2, int smoker2, int Nation_discount2, Double PercentageLoad2, Double PermileLoad2, Double ci_p_Load2, Double ci_m_load2, Double ptd_p_load2, Double ptd_m_load2, Double adb_p_load2, Double adb_m_load2, Double atptd_p_load2, Double atptd_m_load2, Double fib_p_load2, Double fib_m_load2, int cmbwoc,double woc_p_load,double woc_m_load,double woc_p1_load,double woc_m1_load,Boolean bln_Non_Resident_term)
        {


            try
            {

                Double contribution2 = 0;
                Double contribution1 = 0;
                int Totalcontribution = 0;


                if (jointlife == 1)
                {
                //    int testjoint = 0;

                    if (plancode == "DTS+")
                    {
                        if (frequency == 0)
                        {

                            // *Growth 9 - Single Term - Single Life*

                            if (growthrate == 9)
                            {

                                Query_str = "";
                                if ((gender == 0) && (smoker == 0))
                                {

                                    Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from BJOINTSINGLE where Age=" + age + " and Term=" + term + "  ";
                                }
                                else if ((gender == 1) && (smoker == 0))
                                {
                                    Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from BJOINTSINGLE where Age=" + age + " and Term=" + term + "  ";
                                }

                                else if ((gender == 0) && (smoker == 1))
                                {
                                    Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from BJOINTSINGLE where Age=" + age + " and Term=" + term + "  ";
                                }

                                else if ((gender == 1) && (smoker == 1))
                                {
                                    Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from BJOINTSINGLE where Age=" + age + " and Term=" + term + "  ";

                                }
                            }
                            // *Growth 9 - Single Term - Single Life* //
                            // *Growth 11 - Single Term - Single Life*
                            else if (growthrate == 11)
                            {


                                Query_str = "";
                                if ((gender == 0) && (smoker == 0))
                                {

                                    Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from BJOINTSINGLE11 where Age=" + age + " and Term=" + term + "  ";
                                }
                                else if ((gender == 1) && (smoker == 0))
                                {
                                    Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from BJOINTSINGLE11 where Age=" + age + " and Term=" + term + "  ";
                                }

                                else if ((gender == 0) && (smoker == 1))
                                {
                                    Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from BJOINTSINGLE11 where Age=" + age + " and Term=" + term + "  ";
                                }

                                else if ((gender == 1) && (smoker == 1))
                                {
                                    Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from BJOINTSINGLE11 where Age=" + age + " and Term=" + term + "  ";

                                }
                            }

                            // *Growth 11 - Single Term - Single Life*//

                        }
                        else

                        // Single Life - Multiple Terms - Baity
                        {
                            // *Growth 9 - Multiple Term - Single Life*

                            if (growthrate == 9)
                            {

                                Query_str = "";
                                if ((gender == 0) && (smoker == 0))
                                {

                                    Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from BJOINT where Age=" + age + " and Term=" + term + "  ";
                                }
                                else if ((gender == 1) && (smoker == 0))
                                {
                                    Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from BJOINT where Age=" + age + " and Term=" + term + "  ";
                                }

                                else if ((gender == 0) && (smoker == 1))
                                {
                                    Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from BJOINT where Age=" + age + " and Term=" + term + "  ";
                                }

                                else if ((gender == 1) && (smoker == 1))
                                {
                                    Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from BJOINT where Age=" + age + " and Term=" + term + "  ";

                                }
                            }
                            // *Growth 9 - Multiple Term - Single Life*//
                            if (growthrate == 11)
                            {
                                Query_str = "";
                                if ((gender == 0) && (smoker == 0))
                                {

                                    Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from BJOINT11 where Age=" + age + " and Term=" + term + "  ";
                                }
                                else if ((gender == 1) && (smoker == 0))
                                {
                                    Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from BJOINT11 where Age=" + age + " and Term=" + term + "  ";
                                }

                                else if ((gender == 0) && (smoker == 1))
                                {
                                    Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from BJOINT11 where Age=" + age + " and Term=" + term + "  ";
                                }

                                else if ((gender == 1) && (smoker == 1))
                                {
                                    Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from BJOINT11 where Age=" + age + " and Term=" + term + "  ";

                                }
                            }

                            // *Growth 11 - Multiple Term - Single Life*//

                        }


                    }

                        // *Hemaya* - Single Life
                    else if (plancode == "LTP+")
                    {
                        if (frequency == 0)
                        {
                            Query_str = "";
                            if ((gender == 0) && (smoker == 0))
                            {

                                Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from HJOINTSINGLE where Age=" + age + " and Term=" + term + "  ";
                            }
                            else if ((gender == 1) && (smoker == 0))
                            {
                                Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from HJOINTSINGLE where Age=" + age + " and Term=" + term + "  ";
                            }

                            else if ((gender == 0) && (smoker == 1))
                            {
                                Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from HJOINTSINGLE where Age=" + age + " and Term=" + term + "  ";
                            }

                            else if ((gender == 1) && (smoker == 1))
                            {
                                Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from HJOINTSINGLE where Age=" + age + " and Term=" + term + "  ";

                            }

                        }
                        else
                        {
                            Query_str = "";
                            if ((gender == 0) && (smoker == 0))
                            {

                                Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from HJOINT where Age=" + age + " and Term=" + term + "  ";
                            }
                            else if ((gender == 1) && (smoker == 0))
                            {
                                Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from HJOINT where Age=" + age + " and Term=" + term + "  ";
                            }

                            else if ((gender == 0) && (smoker == 1))
                            {
                                Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from HJOINT where Age=" + age + " and Term=" + term + "  ";
                            }

                            else if ((gender == 1) && (smoker == 1))
                            {
                                Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from HJOINT where Age=" + age + " and Term=" + term + "  ";

                            }

                        }


                    }

                    // *Hemaya* - Single Life


                }

                else
                {
                    int test = 0;

                    if (plancode == "DTS+")
                    {
                        if (frequency == 0)
                        {

                            // *Growth 9 - Single Term - Single Life*

                            if (growthrate == 9)
                            {

                                Query_str = "";
                                if ((gender == 0) && (smoker == 0))
                                {

                                    Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from BSINGLE where Age=" + age + " and Term=" + term + "  ";
                                }
                                else if ((gender == 1) && (smoker == 0))
                                {
                                    Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from BSINGLE where Age=" + age + " and Term=" + term + "  ";
                                }

                                else if ((gender == 0) && (smoker == 1))
                                {
                                    Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from BSINGLE where Age=" + age + " and Term=" + term + "  ";
                                }

                                else if ((gender == 1) && (smoker == 1))
                                {
                                    Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from BSINGLE where Age=" + age + " and Term=" + term + "  ";

                                }
                            }
                            // *Growth 9 - Single Term - Single Life* //
                            // *Growth 11 - Single Term - Single Life*
                            else if (growthrate == 11)
                            {


                                Query_str = "";
                                if ((gender == 0) && (smoker == 0))
                                {

                                    Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from BSINGLE11 where Age=" + age + " and Term=" + term + "  ";
                                }
                                else if ((gender == 1) && (smoker == 0))
                                {
                                    Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from BSINGLE11 where Age=" + age + " and Term=" + term + "  ";
                                }

                                else if ((gender == 0) && (smoker == 1))
                                {
                                    Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from BSINGLE11 where Age=" + age + " and Term=" + term + "  ";
                                }

                                else if ((gender == 1) && (smoker == 1))
                                {
                                    Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from BSINGLE11 where Age=" + age + " and Term=" + term + "  ";

                                }
                            }

                            // *Growth 11 - Single Term - Single Life*//

                        }
                        else

                        // Single Life - Multiple Terms - Baity
                        {
                            // *Growth 9 - Multiple Term - Single Life*

                            if (growthrate == 9)
                            {

                                Query_str = "";
                                if ((gender == 0) && (smoker == 0))
                                {

                                    Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from BFREQUENCY where Age=" + age + " and Term=" + term + "  ";
                                }
                                else if ((gender == 1) && (smoker == 0))
                                {
                                    Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from BFREQUENCY where Age=" + age + " and Term=" + term + "  ";
                                }

                                else if ((gender == 0) && (smoker == 1))
                                {
                                    Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from BFREQUENCY where Age=" + age + " and Term=" + term + "  ";
                                }

                                else if ((gender == 1) && (smoker == 1))
                                {
                                    Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from BFREQUENCY where Age=" + age + " and Term=" + term + "  ";

                                }
                            }
                            // *Growth 9 - Multiple Term - Single Life*//
                            if (growthrate == 11)
                            {
                                Query_str = "";
                                if ((gender == 0) && (smoker == 0))
                                {

                                    Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from BFREQUENCY11 where Age=" + age + " and Term=" + term + "  ";
                                }
                                else if ((gender == 1) && (smoker == 0))
                                {
                                    Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from BFREQUENCY11 where Age=" + age + " and Term=" + term + "  ";
                                }

                                else if ((gender == 0) && (smoker == 1))
                                {
                                    Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from BFREQUENCY11 where Age=" + age + " and Term=" + term + "  ";
                                }

                                else if ((gender == 1) && (smoker == 1))
                                {
                                    Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from BFREQUENCY11 where Age=" + age + " and Term=" + term + "  ";

                                }
                            }

                            // *Growth 11 - Multiple Term - Single Life*//

                        }


                    }

                        // *Hemaya* - Single Life
                    else if (plancode == "LTP+")
                    {
                        if (frequency == 0)
                        {
                            Query_str = "";
                            if ((gender == 0) && (smoker == 0))
                            {

                                Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from HSINGLE where Age=" + age + " and Term=" + term + "  ";
                            }
                            else if ((gender == 1) && (smoker == 0))
                            {
                                Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from HSINGLE where Age=" + age + " and Term=" + term + "  ";
                            }

                            else if ((gender == 0) && (smoker == 1))
                            {
                                Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from HSINGLE where Age=" + age + " and Term=" + term + "  ";
                            }

                            else if ((gender == 1) && (smoker == 1))
                            {
                                Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from HSINGLE where Age=" + age + " and Term=" + term + "  ";

                            }

                        }
                        else
                        {
                            Query_str = "";
                            if ((gender == 0) && (smoker == 0))
                            {

                                Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from HANUAL where Age=" + age + " and Term=" + term + "  ";
                            }
                            else if ((gender == 1) && (smoker == 0))
                            {
                                Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from HANUAL where Age=" + age + " and Term=" + term + "  ";
                            }

                            else if ((gender == 0) && (smoker == 1))
                            {
                                Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from HANUAL where Age=" + age + " and Term=" + term + "  ";
                            }

                            else if ((gender == 1) && (smoker == 1))
                            {
                                Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from HANUAL where Age=" + age + " and Term=" + term + "  ";

                            }

                        }


                    }

                    // *Hemaya* - Single Life


                }
                //Joint Life else Parts ends here
                //***********************************************************

                DataSet Dst = new DataSet();
                Dst = viewDataset4(Query_str);

                if (Dst.Tables[0].Rows.Count > 0)
                {

                    Woc_Rate = (Double)(Dst.Tables[0].Rows[0][3]);



                    if (plancode == "LTP+")
                    {
                        if (frequency == 0)
                        {
                            contribution1 = Convert.ToDouble(((Convert.ToDouble(Dst.Tables[0].Rows[0][0]) * sa * (1 + (PercentageLoad / 100)) / 1000)) + (Double)(PermileLoad * sa * term / 1000));


                            if (ci == 1)
                            {

                                contribution1 = contribution1 + Convert.ToDouble(((Convert.ToDouble(Dst.Tables[0].Rows[0][1]) * ci_sa * (1 + (ci_p_Load / 100)) / 1000) + (Double)((Double)ci_m_load * ci_sa * term / 1000)));
                            }
                        }

                        else
                        {

                            if (jointlife == 1)
                            {


                                if ((currency == "USD") && (sa >= 550000))
                                {

                                    contribution1 = Convert.ToDouble(((Convert.ToDouble(Dst.Tables[0].Rows[0][0]) * (1 - (0.1 + (-((Double)PercentageLoad / 100)) + (Nation_discount == 1 ? 0.15 : 0))) * sa)) / 1000) + Convert.ToDouble(((Double)PermileLoad * sa / 1000));

                                }
                                else if ((currency == "AED") && (sa >= 2000000))
                                {
                                    contribution1 = Convert.ToDouble(((Convert.ToDouble(Dst.Tables[0].Rows[0][0]) * (1 - (0.1 + (-((Double)PercentageLoad / 100)) + (Nation_discount == 1 ? 0.15 : 0))) * sa)) / 1000) + Convert.ToDouble(((Double)PermileLoad * sa / 1000));
                                }
                                else
                                {
                                    contribution1 = Convert.ToDouble(((Convert.ToDouble(Dst.Tables[0].Rows[0][0]) * (1 - (0 + (-((Double)PercentageLoad / 100)) + (Nation_discount == 1 ? 0.15 : 0))) * sa)) / 1000) + Convert.ToDouble(((Double)PermileLoad * sa / 1000));
                                }

                                if (ci == 1)
                                {
                                    contribution1 = contribution1 + Convert.ToDouble(((Convert.ToDouble(Dst.Tables[0].Rows[0][1]) * ci_sa * (1 + ((Double)ci_p_Load / 100)))) / 1000) + Convert.ToDouble(((Double)ci_m_load * ci_sa / 1000));
                                }



                            }


                            else
                            {

                                if (ci == 1)
                                {
                                    if (age > 40)
                                    {
                                        if ((currency == "USD") && (sa >= 550000) && (bln_Non_Resident_term == false))
                                        {

                                            contribution1 = Convert.ToDouble(((Convert.ToDouble(Dst.Tables[0].Rows[0][0]) * (1 - (0.15 + (-((Double)PercentageLoad / 100)) + (Nation_discount == 1 ? 0.15 : 0) + ((0.04) * ((Double)ci_sa / (Double)sa)))) * sa)) / 1000) + Convert.ToDouble(((Double)PermileLoad * sa / 1000));

                                        }
                                        else if ((currency == "AED") && (sa >= 2000000) && (bln_Non_Resident_term == false))
                                        {
                                            contribution1 = Convert.ToDouble(((Convert.ToDouble(Dst.Tables[0].Rows[0][0]) * (1 - (0.15 + (-((Double)PercentageLoad / 100)) + (Nation_discount == 1 ? 0.15 : 0) + ((0.04) * ((Double)ci_sa / (Double)sa)))) * sa)) / 1000) + Convert.ToDouble(((Double)PermileLoad * sa / 1000));
                                        }
                                        else
                                        {
                                            if (bln_Non_Resident_term == false)
                                            {
                                                contribution1 = Convert.ToDouble(((Convert.ToDouble(Dst.Tables[0].Rows[0][0]) * (1 - (0 + (-((Double)PercentageLoad / 100)) + (Nation_discount == 1 ? 0.15 : 0) + ((0.04) * ((Double)ci_sa / (Double)sa)))) * sa)) / 1000) + Convert.ToDouble(((Double)PermileLoad * sa / 1000));

                                            }
                                            else
                                            {
                                                contribution1 = Convert.ToDouble(((Convert.ToDouble(Dst.Tables[0].Rows[0][0]) * (1 - (0 + (-((Double)PercentageLoad / 100)) + (Nation_discount == 1 ? 0.15 : 0) + (0 * ((Double)ci_sa / (Double)sa)))) * sa)) / 1000) + Convert.ToDouble(((Double)PermileLoad * sa / 1000));
                                            }

                                           
                                        }

                                    }
                                    else
                                    {
                                        if ((currency == "USD") && (sa >= 550000) && (bln_Non_Resident_term == false))
                                        {

                                            contribution1 = Convert.ToDouble(((Convert.ToDouble(Dst.Tables[0].Rows[0][0]) * (1 - (0.15 + (-((Double)PercentageLoad / 100)) + (Nation_discount == 1 ? 0.15 : 0)))) * sa) / 1000) + (Double)((Double)PermileLoad * sa / 1000);

                                        }
                                        else if ((currency == "AED") && (sa >= 2000000) && (bln_Non_Resident_term == false))
                                        {
                                            contribution1 = Convert.ToDouble(((Convert.ToDouble(Dst.Tables[0].Rows[0][0]) * (1 - (0.15 + (-((Double)PercentageLoad / 100)) + (Nation_discount == 1 ? 0.15 : 0)))) * sa) / 1000) + (Double)((Double)PermileLoad * sa / 1000);
                                        }
                                        else
                                        {
                                            contribution1 = Convert.ToDouble(((Convert.ToDouble(Dst.Tables[0].Rows[0][0]) * (1 - (0 + (-((Double)PercentageLoad / 100)) + (Nation_discount == 1 ? 0.15 : 0)))) * sa) / 1000) + (Double)((Double)PermileLoad * sa / 1000);
                                        }


                                    }

                                    if (bln_Non_Resident_term==true)  // No Discount for Non Resident UAE
                                    {
                                        contribution1 = contribution1 + Convert.ToDouble(((Convert.ToDouble(Dst.Tables[0].Rows[0][1]) * (1 - (0 + (-((Double)ci_p_Load / 100))))) * ci_sa) / 1000) + (Double)((Double)ci_m_load * ci_sa / 1000);


                                    }
                                    else
                                    {
                                        contribution1 = contribution1 + Convert.ToDouble(((Convert.ToDouble(Dst.Tables[0].Rows[0][1]) * (1 - (0.04 + (-((Double)ci_p_Load / 100))))) * ci_sa) / 1000) + (Double)((Double)ci_m_load * ci_sa / 1000);


                                    }
                             

                                }

                                else
                                {

                                    if ((currency == "USD") && (sa >= 550000) && (bln_Non_Resident_term == false))
                                    {

                                        contribution1 = Convert.ToDouble(((Convert.ToDouble(Dst.Tables[0].Rows[0][0]) * (1 - (0.15 + (-((Double)PercentageLoad / 100)) + (Nation_discount == 1 ? 0.15 : 0)))) * sa) / 1000) + ((Double)PermileLoad * sa / 1000);

                                    }
                                    else if ((currency == "AED") && (sa >= 2000000) && (bln_Non_Resident_term == false))
                                    {
                                        contribution1 = Convert.ToDouble(((Convert.ToDouble(Dst.Tables[0].Rows[0][0]) * (1 - (0.15 + (-((Double)PercentageLoad / 100)) + (Nation_discount == 1 ? 0.15 : 0)))) * sa) / 1000) + ((Double)PermileLoad * sa / 1000);
                                    }
                                    else
                                    {
                                        contribution1 = Convert.ToDouble(((Convert.ToDouble(Dst.Tables[0].Rows[0][0]) * (1 - (0 + (-((Double)PercentageLoad / 100)) + (Nation_discount == 1 ? 0.15 : 0)))) * sa) / 1000) + ((Double)PermileLoad * sa / 1000);
                                    }
                                }

                            }
                        }
                        if (ptd == 1)
                        {
                            contribution1 = contribution1 + Convert.ToDouble((Convert.ToDouble(Dst.Tables[0].Rows[0][2]) * ptd_sa) * (1 + ((Double)ptd_p_load / 100)) / 1000) + (Double)((Double)ptd_m_load * ptd_sa * (frequency == 0 ? term : 1) / 1000);

                        }

                        if (adb == 1)
                        {
                            contribution1 = contribution1 + Convert.ToDouble(((Double)(Dst.Tables[0].Rows[0][6]) * (Double)adb_sa) * (1 + ((Double)adb_p_load / 100)) / 1000) + Convert.ToDouble((adb_m_load * adb_sa * (frequency == 0 ? term : 1) / 1000));
                        }
                        if (atptd == 1)
                        {
                            contribution1 = contribution1 + Convert.ToDouble(((Double)(Dst.Tables[0].Rows[0][5]) * (Double)atptd_sa) * (1 + ((Double)atptd_p_load / 100)) / 1000) + Convert.ToDouble((atptd_m_load * atptd_sa * (frequency == 0 ? term : 1) / 1000));
                        }

                        if (fib == 1)
                        {
                            contribution1 = contribution1 + Convert.ToDouble(((Double)((Double)Convert.ToDouble(Dst.Tables[0].Rows[0][4]) * fib_sa * 12 * term)) * (1 + ((Double)fib_p_load / 100)) / 1000) + (Double)((Double)fib_m_load * fib_sa * 12 * fib_trm / 1000);

                        }

                    }
                    else if (plancode == "DTS+")
                    {


                        if (jointlife == 1)
                        {


                            contribution1 = Convert.ToDouble((Convert.ToDouble(Dst.Tables[0].Rows[0][0]) * sa) * (1 + ((Double)PercentageLoad / 100)) / 1000) + (Double)((Double)PermileLoad * sa * (frequency == 0 ? term : 1) / 1000);


                            if (ci == 1)
                            {

                                contribution1 = contribution1 + Convert.ToDouble((Convert.ToDouble(Dst.Tables[0].Rows[0][1]) * ci_sa) * (1 + ((Double)ci_p_Load / 100)) / 1000) + (Double)((Double)ci_m_load * ci_sa * (frequency == 0 ? term : 1) / 1000);



                            }



                        }

                        else
                        {

                            contribution1 = Convert.ToDouble((Convert.ToDouble(Dst.Tables[0].Rows[0][0]) * sa) * (1 + ((Double)PercentageLoad / 100)) / 1000) + Convert.ToDouble(PermileLoad * sa * (frequency == 0 ? term : 1) / 1000);

                            if (ci == 1)
                            {


                                contribution1 = contribution1 + Convert.ToDouble((Convert.ToDouble(Dst.Tables[0].Rows[0][1]) * ci_sa) * (1 + ((Double)ci_p_Load / 100)) / 1000) + Convert.ToDouble(ci_m_load * ci_sa * (frequency == 0 ? term : 1) / 1000);
                            }
                        }




                        if (ptd == 1)
                        {
                            contribution1 = contribution1 + Convert.ToDouble((Convert.ToDouble(Dst.Tables[0].Rows[0][2]) * ptd_sa) * (1 + ((Double)ptd_p_load / 100)) / 1000) + Convert.ToDouble(ptd_m_load * ptd_sa * (frequency == 0 ? term : 1) / 1000);
                        }

                        if (adb == 1)
                        {
                            contribution1 = contribution1 + Convert.ToDouble((Convert.ToDouble(Dst.Tables[0].Rows[0][6]) * adb_sa) * (1 + (adb_p_load / 100)) / 1000) + Convert.ToDouble(adb_m_load * adb_sa * (frequency == 0 ? term : 1) / 1000);
                        }


                    }

                }



                // '****************************************************************************************************************************************
                // ' JOINT LIFE   for Hemaya Plus & Baity PLus
                // '****************************************************************************************************************************************
                Query_str = "";
                if (jointlife == 1)
                {



                    if (plancode == "DTS+")
                    {
                        if (frequency == 0)
                        {

                            // *Growth 9 - Single Term - Single Life*

                            if (growthrate == 9)
                            {

                                Query_str = "";
                                if ((gender2 == 0) && (smoker2 == 0))
                                {

                                    Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from BJOINTSINGLE where Age=" + age2 + " and Term=" + term + "  ";
                                }
                                else if ((gender2 == 1) && (smoker2 == 0))
                                {
                                    Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from BJOINTSINGLE where Age=" + age2 + " and Term=" + term + "  ";
                                }

                                else if ((gender2 == 0) && (smoker2 == 1))
                                {
                                    Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from BJOINTSINGLE where Age=" + age2 + " and Term=" + term + "  ";
                                }

                                else if ((gender2 == 1) && (smoker2 == 1))
                                {
                                    Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from BJOINTSINGLE where Age=" + age2 + " and Term=" + term + "  ";

                                }
                            }
                            // *Growth 9 - Single Term - Single Life* //
                            // *Growth 11 - Single Term - Single Life*
                            else if (growthrate == 11)
                            {


                                Query_str = "";
                                if ((gender2 == 0) && (smoker2 == 0))
                                {

                                    Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from BJOINTSINGLE11 where Age=" + age2 + " and Term=" + term + "  ";
                                }
                                else if ((gender2 == 1) && (smoker2 == 0))
                                {
                                    Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from BJOINTSINGLE11 where Age=" + age2 + " and Term=" + term + "  ";
                                }

                                else if ((gender2 == 0) && (smoker2 == 1))
                                {
                                    Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from BJOINTSINGLE11 where Age=" + age2 + " and Term=" + term + "  ";
                                }

                                else if ((gender2 == 1) && (smoker2 == 1))
                                {
                                    Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from BJOINTSINGLE11 where Age=" + age2 + " and Term=" + term + "  ";

                                }
                            }

                            // *Growth 11 - Single Term - Single Life*//

                        }
                        else

                        // Single Life - Multiple Terms - Baity
                        {
                            // *Growth 9 - Multiple Term - Single Life*

                            if (growthrate == 9)
                            {

                                Query_str = "";
                                if ((gender2 == 0) && (smoker2 == 0))
                                {

                                    Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from BJOINT where Age=" + age2 + " and Term=" + term + "  ";
                                }
                                else if ((gender2 == 1) && (smoker2 == 0))
                                {
                                    Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from BJOINT where Age=" + age2 + " and Term=" + term + "  ";
                                }

                                else if ((gender2 == 0) && (smoker2 == 1))
                                {
                                    Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from BJOINT where Age=" + age2 + " and Term=" + term + "  ";
                                }

                                else if ((gender2 == 1) && (smoker2 == 1))
                                {
                                    Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from BJOINT where Age=" + age2 + " and Term=" + term + "  ";

                                }
                            }
                            // *Growth 9 - Multiple Term - Single Life*//
                            if (growthrate == 11)
                            {
                                Query_str = "";
                                if ((gender2 == 0) && (smoker2 == 0))
                                {

                                    Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from BJOINT11 where Age=" + age2 + " and Term=" + term + "  ";
                                }
                                else if ((gender2 == 1) && (smoker2 == 0))
                                {
                                    Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from BJOINT11 where Age=" + age2 + " and Term=" + term + "  ";
                                }

                                else if ((gender2 == 0) && (smoker2 == 1))
                                {
                                    Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from BJOINT11 where Age=" + age2 + " and Term=" + term + "  ";
                                }

                                else if ((gender2 == 1) && (smoker2 == 1))
                                {
                                    Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from BJOINT11 where Age=" + age2 + " and Term=" + term + "  ";

                                }
                            }

                            // *Growth 11 - Multiple Term - Single Life*//

                        }


                    }

                        // *Hemaya* - Single Life
                    else if (plancode == "LTP+")
                    {
                        if (frequency == 0)
                        {
                            Query_str = "";
                            if ((gender2 == 0) && (smoker2 == 0))
                            {

                                Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from HJOINTSINGLE where Age=" + age2 + " and Term=" + term + "  ";
                            }
                            else if ((gender2 == 1) && (smoker2 == 0))
                            {
                                Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from HJOINTSINGLE where Age=" + age2 + " and Term=" + term + "  ";
                            }

                            else if ((gender2 == 0) && (smoker2 == 1))
                            {
                                Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from HJOINTSINGLE where Age=" + age2 + " and Term=" + term + "  ";
                            }

                            else if ((gender2 == 1) && (smoker2 == 1))
                            {
                                Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from HJOINTSINGLE where Age=" + age2 + " and Term=" + term + "  ";

                            }

                        }
                        else
                        {
                            Query_str = "";
                            if ((gender2 == 0) && (smoker2 == 0))
                            {

                                Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from HJOINT where Age=" + age2 + " and Term=" + term + "  ";
                            }
                            else if ((gender2 == 1) && (smoker2 == 0))
                            {
                                Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from HJOINT where Age=" + age2 + " and Term=" + term + "  ";
                            }

                            else if ((gender2 == 0) && (smoker2 == 1))
                            {
                                Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from HJOINT where Age=" + age2 + " and Term=" + term + "  ";
                            }

                            else if ((gender2 == 1) && (smoker2 == 1))
                            {
                                Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from HJOINT where Age=" + age2 + " and Term=" + term + "  ";

                            }

                        }
                    }

                    DataSet Dst2 = new DataSet();
                    Dst2 = viewDataset4(Query_str);


                    if (Dst2.Tables[0].Rows.Count > 0)
                    {

                        Woc_Rate2 = (Double)(Dst2.Tables[0].Rows[0][3]);
                        if (frequency == 0)
                        {
                            contribution2 = Convert.ToDouble(((Convert.ToDouble(Dst2.Tables[0].Rows[0][0]) * sa * (1 + ((Double)PercentageLoad2 / 100)) / 1000)) + Convert.ToDouble(PermileLoad2 * sa * term / 1000));

                        }

                        else
                        {

                            if (plancode == "LTP+")
                            {



                                if ((currency == "USD") && (sa >= 550000) && (bln_Non_Resident_term == false))
                                {

                                    contribution2 = Convert.ToDouble(((Convert.ToDouble(Dst2.Tables[0].Rows[0][0]) * (1 - (0.1 + (-((Double)PercentageLoad2 / 100)) + (Nation_discount2 == 1 ? 0.15 : 0))) * sa)) / 1000) + Convert.ToDouble(((Double)PermileLoad2 * sa / 1000));

                                }
                                else if ((currency == "AED") && (sa >= 2000000) && (bln_Non_Resident_term == false))
                                {
                                    contribution2 = Convert.ToDouble(((Convert.ToDouble(Dst2.Tables[0].Rows[0][0]) * (1 - (0.1 + (-((Double)PercentageLoad2 / 100)) + (Nation_discount2 == 1 ? 0.15 : 0))) * sa)) / 1000) + Convert.ToDouble(((Double)PermileLoad2 * sa / 1000));
                                }
                                else
                                {
                                    contribution2 = Convert.ToDouble(((Convert.ToDouble(Dst2.Tables[0].Rows[0][0]) * (1 - (0 + (-((Double)PercentageLoad2 / 100)) + (Nation_discount2 == 1 ? 0.15 : 0))) * sa)) / 1000) + Convert.ToDouble(((Double)PermileLoad2 * sa / 1000));
                                }
                            }

                            else if (plancode == "DTS+")
                            {

                                contribution2 = Convert.ToDouble((Convert.ToDouble(Dst2.Tables[0].Rows[0][0]) * sa) * (1 + ((Double)PercentageLoad2 / 100)) / 1000) + Convert.ToDouble(((PermileLoad2 * sa ) / 1000));

                            }

                        }
                    }
                    if (ci == 1)
                    {
                        contribution2 = contribution2 + Convert.ToDouble((Convert.ToDouble(Dst2.Tables[0].Rows[0][1]) * ci_sa) * (1 + ((Double)ci_p_Load2 / 100)) / 1000) + Convert.ToDouble(((Double)ci_m_load2 * ci_sa * (frequency == 0 ? term : 1) / 1000));


                    }
                    if (ptd == 1)
                    {
                        contribution2 = contribution2 + Convert.ToDouble((Convert.ToDouble(Dst2.Tables[0].Rows[0][2]) * ptd_sa) * (1 + ((Double)ptd_p_load2 / 100)) / 1000) + Convert.ToDouble(((Double)ptd_m_load2 * ptd_sa * (frequency == 0 ? term : 1) / 1000));
                    }

                    if (adb == 1)
                    {
                        contribution2 = contribution2 + Convert.ToDouble((Convert.ToDouble(Dst2.Tables[0].Rows[0][6]) * adb_sa) * (1 + ((Double)adb_p_load2 / 100)) / 1000) + Convert.ToDouble(((Double)adb_m_load2 * adb_sa * (frequency == 0 ? term : 1) / 1000));

                    }
                    if (atptd == 1)
                    {
                        contribution2 = contribution2 + Convert.ToDouble((Convert.ToDouble(Dst2.Tables[0].Rows[0][5]) * atptd_sa) * (1 + ((Double)atptd_p_load2 / 100)) / 1000) + Convert.ToDouble(((Double)atptd_m_load2 * atptd_sa * (frequency == 0 ? term : 1) / 1000));
                    }

                    if (fib == 1)
                    {
                        contribution2 = contribution2 + Convert.ToDouble(((Double)Convert.ToDouble(Dst2.Tables[0].Rows[0][4]) * fib_sa * 12 * term) * (1 + ((Double)fib_p_load2 / 100)) / 1000) + Convert.ToDouble(((Double)fib_m_load2 * fib_sa * 12 * fib_trm / 1000));
                    }







                    // *Hemaya* - Single Life

                }






                if (frequency == 12)
                {
                    contribution1 = Convert.ToDouble((contribution1 * 0.0867));
                }
                else if (frequency == 4)
                {
                    contribution1 = Convert.ToDouble((contribution1 * 0.26));
                }
                else if (frequency == 2)
                {
                    contribution1 = Convert.ToDouble((contribution1 * 0.52));
                }
                else if (frequency == 1)
                {
                    contribution1 = Convert.ToDouble(contribution1 * 1);
                }


                if (jointlife == 1)
                {

                    if (frequency == 12)
                    {
                        contribution2 = Convert.ToDouble((contribution2 * 0.0867));
                    }
                    else if (frequency == 4)
                    {
                        contribution2 = Convert.ToDouble((contribution2 * 0.26));
                    }
                    else if (frequency == 2)
                    {
                        contribution2 = Convert.ToDouble((contribution2 * 0.52));
                    }
                    else if (frequency == 1)
                    {
                        contribution2 = Convert.ToDouble(contribution2 * 1);
                    }


                }


                if (woc_e == 1)
                {
                    Double woc_amt = 0, woc_amt2 = 0;
                    Double p = 0, q = 0, p1 = 0, q1 = 0;


                           p =woc_p_load;
                q = woc_m_load;
                p1 = woc_p1_load;
                q1 = woc_m1_load;
           
                    Double Gp = 0, Gp2 = 0;
                    Gp = contribution1;
                    Gp2 = contribution2;

                    if (jointlife == 0)
                    {
                        if (frequency == 0)
                        {
                            woc_amt = Gp * frequency * ((Woc_Rate * (1 + (p / 100)) / 1000) + (q / 1000));
                        }
                        else
                        {

                            woc_amt = Gp * frequency * term * ((Woc_Rate * (1 + (p / 100)) / 1000) + (q / 1000));
                        }


                        if (frequency == 12)
                        {
                            woc_amt = Convert.ToDouble((woc_amt * 0.0867));
                        }
                        else if (frequency == 4)
                        {
                            woc_amt = Convert.ToDouble((woc_amt * 0.26));
                        }
                        else if (frequency == 2)
                        {
                            woc_amt = Convert.ToDouble((woc_amt * 0.52));
                        }
                        else if (frequency == 1)
                        {
                            woc_amt = Convert.ToDouble(woc_amt * 1);
                        }

                        contribution1 = contribution1 + woc_amt;
                    }


                    else
                    {


                        if (cmbwoc != 1)
                        {
                            if (frequency == 0)
                            {
                                woc_amt = Convert.ToDouble((Gp + Gp2) * frequency * (Woc_Rate / 1000));
                            }

                            else
                            {
                                woc_amt = Convert.ToDouble((Gp + Gp2) * frequency * term * ((Woc_Rate * (1 + (p / 100)) / 1000) + (q / 1000)));
                            }


                            if (frequency == 12)
                            {
                                woc_amt = Convert.ToDouble((woc_amt * 0.0867));
                            }
                            else if (frequency == 4)
                            {
                                woc_amt = Convert.ToDouble((woc_amt * 0.26));
                            }
                            else if (frequency == 2)
                            {
                                woc_amt = Convert.ToDouble((woc_amt * 0.52));
                            }
                            else if (frequency == 1)
                            {
                                woc_amt = Convert.ToDouble(woc_amt * 1);
                            }
                            contribution1 = contribution1 + woc_amt;
                        }



                        if (cmbwoc != 0)
                        {


                            if (frequency == 0)  // No waiver for single payment
                            {
                                woc_amt2 = Convert.ToDouble((Gp + Gp2) * frequency * (Woc_Rate2 / 1000));

                            }
                            else
                            {
                                woc_amt2 = Convert.ToDouble((Gp + Gp2) * frequency * term * ((Woc_Rate2 * (1 + (p1 / 100)) / 1000) + (q1 / 1000)));
                            }

                            if (frequency == 12)
                            {
                                woc_amt2 = Convert.ToDouble((woc_amt2 * 0.0867));
                            }
                            else if (frequency == 4)
                            {
                                woc_amt2 = Convert.ToDouble((woc_amt2 * 0.26));
                            }
                            else if (frequency == 2)
                            {
                                woc_amt2 = Convert.ToDouble((woc_amt2 * 0.52));
                            }
                            else if (frequency == 1)
                            {
                                woc_amt2 = Convert.ToDouble(woc_amt2 * 1);
                            }

                            contribution2 = contribution2 + woc_amt2;
                        }


                    }
                }
                contribution1 = contribution1 + contribution2;

                Totalcontribution = Convert.ToInt32(System.Math.Ceiling(contribution1));


                return Totalcontribution;
            }
            catch
            {

                return 0;
            }
           
        }

  //***************************  

        //public int calcNew(string plancode, int jointlife, int frequency, int growthrate, int age, int term, int gender, int smoker, Double sa, Double PercentageLoad, Double PermileLoad, string currency, int Nation_discount, int woc_e, int ci, int ptd, int adb, int atptd, int fib, Double fib_trm, Double ci_sa, Double ci_p_Load, Double ci_m_load, Double ptd_sa, Double ptd_p_load, Double ptd_m_load, Double adb_sa, Double adb_p_load, Double adb_m_load, Double atptd_sa, Double atptd_p_load, Double atptd_m_load, Double fib_sa, Double fib_p_load, Double fib_m_load, int age2, int gender2, int smoker2, int Nation_discount2, Double PercentageLoad2, Double PermileLoad2, Double ci_p_Load2, Double ci_m_load2, Double ptd_p_load2, Double ptd_m_load2, Double adb_p_load2, Double adb_m_load2, Double atptd_p_load2, Double atptd_m_load2, Double fib_p_load2, Double fib_m_load2, int cmbwoc, double woc_p_load, double woc_m_load, double woc_p1_load, double woc_m1_load, Boolean bln_Non_Resident_term,int Cterm)
        //{


        //    try
        //    {

        //        Double contribution2 = 0;
        //        Double contribution1 = 0;
        //        Double CI_contribution1 = 0;
        //        Double FIB_contribution1 = 0;
        //        Double PTD_contribution1 = 0;
        //        Double AD_contribution1 = 0;
        //        Double ADB_contribution1 = 0;
        //        Double WOC_contribution1 = 0;



        //        int Totalcontribution = 0;


        //        if (jointlife == 1)
        //        {
        //            //    int testjoint = 0;

        //            if (plancode == "DTS+")
        //            {
        //                //if (frequency == 0)
        //                //{

        //                //    // *Growth 9 - Single Term - Single Life*

        //                //    if (growthrate == 9)
        //                //    {

        //                //        Query_str = "";
        //                //        if ((gender == 0) && (smoker == 0))
        //                //        {

        //                //            Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from BJOINTSINGLE where Age=" + age + " and Term=" + term + "  ";
        //                //        }
        //                //        else if ((gender == 1) && (smoker == 0))
        //                //        {
        //                //            Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from BJOINTSINGLE where Age=" + age + " and Term=" + term + "  ";
        //                //        }

        //                //        else if ((gender == 0) && (smoker == 1))
        //                //        {
        //                //            Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from BJOINTSINGLE where Age=" + age + " and Term=" + term + "  ";
        //                //        }

        //                //        else if ((gender == 1) && (smoker == 1))
        //                //        {
        //                //            Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from BJOINTSINGLE where Age=" + age + " and Term=" + term + "  ";

        //                //        }
        //                //    }
        //                //    // *Growth 9 - Single Term - Single Life* //
        //                //    // *Growth 11 - Single Term - Single Life*
        //                //    else if (growthrate == 11)
        //                //    {


        //                //        Query_str = "";
        //                //        if ((gender == 0) && (smoker == 0))
        //                //        {

        //                //            Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from BJOINTSINGLE11 where Age=" + age + " and Term=" + term + "  ";
        //                //        }
        //                //        else if ((gender == 1) && (smoker == 0))
        //                //        {
        //                //            Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from BJOINTSINGLE11 where Age=" + age + " and Term=" + term + "  ";
        //                //        }

        //                //        else if ((gender == 0) && (smoker == 1))
        //                //        {
        //                //            Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from BJOINTSINGLE11 where Age=" + age + " and Term=" + term + "  ";
        //                //        }

        //                //        else if ((gender == 1) && (smoker == 1))
        //                //        {
        //                //            Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from BJOINTSINGLE11 where Age=" + age + " and Term=" + term + "  ";

        //                //        }
        //                //    }

        //                //    // *Growth 11 - Single Term - Single Life*//

        //                //}
        //                //else

        //                //// Single Life - Multiple Terms - Baity
        //                //{
        //                //    // *Growth 9 - Multiple Term - Single Life*

        //                //    if (growthrate == 9)
        //                //    {

        //                //        Query_str = "";
        //                //        if ((gender == 0) && (smoker == 0))
        //                //        {

        //                //            Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from BJOINT where Age=" + age + " and Term=" + term + "  ";
        //                //        }
        //                //        else if ((gender == 1) && (smoker == 0))
        //                //        {
        //                //            Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from BJOINT where Age=" + age + " and Term=" + term + "  ";
        //                //        }

        //                //        else if ((gender == 0) && (smoker == 1))
        //                //        {
        //                //            Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from BJOINT where Age=" + age + " and Term=" + term + "  ";
        //                //        }

        //                //        else if ((gender == 1) && (smoker == 1))
        //                //        {
        //                //            Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from BJOINT where Age=" + age + " and Term=" + term + "  ";

        //                //        }
        //                //    }
        //                //    // *Growth 9 - Multiple Term - Single Life*//
        //                //    if (growthrate == 11)
        //                //    {
        //                //        Query_str = "";
        //                //        if ((gender == 0) && (smoker == 0))
        //                //        {

        //                //            Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from BJOINT11 where Age=" + age + " and Term=" + term + "  ";
        //                //        }
        //                //        else if ((gender == 1) && (smoker == 0))
        //                //        {
        //                //            Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from BJOINT11 where Age=" + age + " and Term=" + term + "  ";
        //                //        }

        //                //        else if ((gender == 0) && (smoker == 1))
        //                //        {
        //                //            Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from BJOINT11 where Age=" + age + " and Term=" + term + "  ";
        //                //        }

        //                //        else if ((gender == 1) && (smoker == 1))
        //                //        {
        //                //            Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from BJOINT11 where Age=" + age + " and Term=" + term + "  ";

        //                //        }
        //                //    }

        //                //    // *Growth 11 - Multiple Term - Single Life*//

        //                //}


        //            }

        //                // *Hemaya* - Single Life
        //            else if (plancode == "LTP+")
        //            {
        //                //if (frequency == 0)
        //                //{
        //                //    Query_str = "";
        //                //    if ((gender == 0) && (smoker == 0))
        //                //    {

        //                //        Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from HJOINTSINGLE where Age=" + age + " and Term=" + term + "  ";
        //                //    }
        //                //    else if ((gender == 1) && (smoker == 0))
        //                //    {
        //                //        Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from HJOINTSINGLE where Age=" + age + " and Term=" + term + "  ";
        //                //    }

        //                //    else if ((gender == 0) && (smoker == 1))
        //                //    {
        //                //        Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from HJOINTSINGLE where Age=" + age + " and Term=" + term + "  ";
        //                //    }

        //                //    else if ((gender == 1) && (smoker == 1))
        //                //    {
        //                //        Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from HJOINTSINGLE where Age=" + age + " and Term=" + term + "  ";

        //                //    }

        //                //}
        //                //else
        //                //{
        //                //    Query_str = "";
        //                //    if ((gender == 0) && (smoker == 0))
        //                //    {

        //                //        Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from HJOINT where Age=" + age + " and Term=" + term + "  ";
        //                //    }
        //                //    else if ((gender == 1) && (smoker == 0))
        //                //    {
        //                //        Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from HJOINT where Age=" + age + " and Term=" + term + "  ";
        //                //    }

        //                //    else if ((gender == 0) && (smoker == 1))
        //                //    {
        //                //        Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from HJOINT where Age=" + age + " and Term=" + term + "  ";
        //                //    }

        //                //    else if ((gender == 1) && (smoker == 1))
        //                //    {
        //                //        Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from HJOINT where Age=" + age + " and Term=" + term + "  ";

        //                //    }

        //                //}


        //            }

        //            // *Hemaya* - Single Life


        //        }

        //        else
        //        {
        //            int test = 0;

        //            if (plancode == "DTS+")
        //            {
        //                //if (frequency == 0)
        //                //{

        //                //    // *Growth 9 - Single Term - Single Life*

        //                //    if (growthrate == 9)
        //                //    {

        //                //        Query_str = "";
        //                //        if ((gender == 0) && (smoker == 0))
        //                //        {

        //                //            Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from BSINGLE where Age=" + age + " and Term=" + term + "  ";
        //                //        }
        //                //        else if ((gender == 1) && (smoker == 0))
        //                //        {
        //                //            Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from BSINGLE where Age=" + age + " and Term=" + term + "  ";
        //                //        }

        //                //        else if ((gender == 0) && (smoker == 1))
        //                //        {
        //                //            Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from BSINGLE where Age=" + age + " and Term=" + term + "  ";
        //                //        }

        //                //        else if ((gender == 1) && (smoker == 1))
        //                //        {
        //                //            Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from BSINGLE where Age=" + age + " and Term=" + term + "  ";

        //                //        }
        //                //    }
        //                //    // *Growth 9 - Single Term - Single Life* //
        //                //    // *Growth 11 - Single Term - Single Life*
        //                //    else if (growthrate == 11)
        //                //    {


        //                //        Query_str = "";
        //                //        if ((gender == 0) && (smoker == 0))
        //                //        {

        //                //            Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from BSINGLE11 where Age=" + age + " and Term=" + term + "  ";
        //                //        }
        //                //        else if ((gender == 1) && (smoker == 0))
        //                //        {
        //                //            Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from BSINGLE11 where Age=" + age + " and Term=" + term + "  ";
        //                //        }

        //                //        else if ((gender == 0) && (smoker == 1))
        //                //        {
        //                //            Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from BSINGLE11 where Age=" + age + " and Term=" + term + "  ";
        //                //        }

        //                //        else if ((gender == 1) && (smoker == 1))
        //                //        {
        //                //            Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from BSINGLE11 where Age=" + age + " and Term=" + term + "  ";

        //                //        }
        //                //    }

        //                //    // *Growth 11 - Single Term - Single Life*//

        //                //}
        //                //else

        //                //// Single Life - Multiple Terms - Baity
        //                //{
        //                //    // *Growth 9 - Multiple Term - Single Life*

        //                //    if (growthrate == 9)
        //                //    {

        //                //        Query_str = "";
        //                //        if ((gender == 0) && (smoker == 0))
        //                //        {

        //                //            Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from BFREQUENCY where Age=" + age + " and Term=" + term + "  ";
        //                //        }
        //                //        else if ((gender == 1) && (smoker == 0))
        //                //        {
        //                //            Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from BFREQUENCY where Age=" + age + " and Term=" + term + "  ";
        //                //        }

        //                //        else if ((gender == 0) && (smoker == 1))
        //                //        {
        //                //            Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from BFREQUENCY where Age=" + age + " and Term=" + term + "  ";
        //                //        }

        //                //        else if ((gender == 1) && (smoker == 1))
        //                //        {
        //                //            Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from BFREQUENCY where Age=" + age + " and Term=" + term + "  ";

        //                //        }
        //                //    }
        //                //    // *Growth 9 - Multiple Term - Single Life*//
        //                //    if (growthrate == 11)
        //                //    {
        //                //        Query_str = "";
        //                //        if ((gender == 0) && (smoker == 0))
        //                //        {

        //                //            Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from BFREQUENCY11 where Age=" + age + " and Term=" + term + "  ";
        //                //        }
        //                //        else if ((gender == 1) && (smoker == 0))
        //                //        {
        //                //            Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from BFREQUENCY11 where Age=" + age + " and Term=" + term + "  ";
        //                //        }

        //                //        else if ((gender == 0) && (smoker == 1))
        //                //        {
        //                //            Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from BFREQUENCY11 where Age=" + age + " and Term=" + term + "  ";
        //                //        }

        //                //        else if ((gender == 1) && (smoker == 1))
        //                //        {
        //                //            Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from BFREQUENCY11 where Age=" + age + " and Term=" + term + "  ";

        //                //        }
        //                //    }

        //                //    // *Growth 11 - Multiple Term - Single Life*//

        //                //}


        //            }

        //                // *Hemaya* - Single Life
        //            else if (plancode == "LTP+")
        //            {
        //                if (frequency == 0)
        //                {
        //                    //Query_str = "";
        //                    //if ((gender == 0) && (smoker == 0))
        //                    //{

        //                    //    Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from HSINGLE where Age=" + age + " and Term=" + term + "  ";
        //                    //}
        //                    //else if ((gender == 1) && (smoker == 0))
        //                    //{
        //                    //    Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from HSINGLE where Age=" + age + " and Term=" + term + "  ";
        //                    //}

        //                    //else if ((gender == 0) && (smoker == 1))
        //                    //{
        //                    //    Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from HSINGLE where Age=" + age + " and Term=" + term + "  ";
        //                    //}

        //                    //else if ((gender == 1) && (smoker == 1))
        //                    //{
        //                    //    Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from HSINGLE where Age=" + age + " and Term=" + term + "  ";

        //                    //}

        //                }
        //                else
        //                {
        //                    Query_str = "";
        //                    if ((gender == 0) && (smoker == 0))
        //                    {

        //                        Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from HANUAL where Age=" + age + " and Term=" + term + "   and  ContributionTerm="+Cterm+" ";
        //                    }
        //                    else if ((gender == 1) && (smoker == 0))
        //                    {
        //                        Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from HANUAL where Age=" + age + " and Term=" + term + "  and  ContributionTerm=" + Cterm + " ";
        //                    }

        //                    else if ((gender == 0) && (smoker == 1))
        //                    {
        //                        Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from HANUAL where Age=" + age + " and Term=" + term + "  and  ContributionTerm=" + Cterm + " ";
        //                    }

        //                    else if ((gender == 1) && (smoker == 1))
        //                    {
        //                        Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from HANUAL where Age=" + age + " and Term=" + term + " and  ContributionTerm=" + Cterm + "  ";

        //                    }

        //                }


        //            }

        //            // *Hemaya* - Single Life


        //        }
        //        //Joint Life else Parts ends here
        //        //***********************************************************

        //        DataSet Dst = new DataSet();
        //        Dst = viewDataset4(Query_str);

        //        if (Dst.Tables[0].Rows.Count > 0)
        //        {

        //            try
        //            {
        //                Woc_Rate =Convert.ToDouble((Dst.Tables[0].Rows[0][3]));
        //            }
        //            catch
        //            {

        //            }
             



        //            if (plancode == "LTP+")
        //            {
        //                if (frequency == 0)
        //                {
        //                    //contribution1 = Convert.ToDouble(((Convert.ToDouble(Dst.Tables[0].Rows[0][0]) * sa * (1 + (PercentageLoad / 100)) / 1000)) + (Double)(PermileLoad * sa * term / 1000));


        //                    //if (ci == 1)
        //                    //{

        //                    //    contribution1 = contribution1 +Math.Ceiling( Convert.ToDouble(((Convert.ToDouble(Dst.Tables[0].Rows[0][1]) * ci_sa * (1 + (ci_p_Load / 100)) / 1000) + (Double)((Double)ci_m_load * ci_sa * term / 1000))));
        //                    //}
        //                }

        //                else
        //                {

        //                    if (jointlife == 1)
        //                    {


        //                            contribution1 = Convert.ToDouble(((Convert.ToDouble(Dst.Tables[0].Rows[0][0]) * (1 - (0 + (-((Double)PercentageLoad / 100)) + (Nation_discount == 1 ? 0.15 : 0))) * sa)) / 1000) + Convert.ToDouble(((Double)PermileLoad * sa / 1000));
                          
        //                        if (ci == 1)
        //                        {
        //                            contribution1 = contribution1 + Convert.ToDouble(((Convert.ToDouble(Dst.Tables[0].Rows[0][1]) * ci_sa * (1 + ((Double)ci_p_Load / 100)))) / 1000) + Convert.ToDouble(((Double)ci_m_load * ci_sa / 1000));
        //                        }



        //                    }


        //                    else
        //                    {

        //                        if (ci == 1)
        //                        {
                               




        //                                contribution1 = Convert.ToDouble(((Convert.ToDouble(Dst.Tables[0].Rows[0][0]) * (1 - (0 + (-((Double)PercentageLoad / 100)) + (Nation_discount == 1 ? 0.15 : 0)))) * sa) / 1000) + (Double)((Double)PermileLoad * sa / 1000);

        //                                if (frequency == 12)
        //                                {
        //                                    contribution1 = Convert.ToDouble((contribution1 * 0.0867));
        //                                }
        //                                else if (frequency == 4)
        //                                {
        //                                    contribution1 = Convert.ToDouble((contribution1 * 0.26));
        //                                }
        //                                else if (frequency == 2)
        //                                {
        //                                    contribution1 = Convert.ToDouble((contribution1 * 0.52));
        //                                }
        //                                else if (frequency == 1)
        //                                {
        //                                    contribution1 = Convert.ToDouble(contribution1 * 1);
        //                                }

                          
        //                            CI_contribution1= Convert.ToDouble(((Convert.ToDouble(Dst.Tables[0].Rows[0][1]) * (1 - (0 + (-((Double)ci_p_Load / 100))))) * ci_sa) / 1000) + (Double)((Double)ci_m_load * ci_sa / 1000);


        //                            if (frequency == 12)
        //                            {
        //                                CI_contribution1 = Convert.ToDouble((CI_contribution1 * 0.0867));
        //                            }
        //                            else if (frequency == 4)
        //                            {
        //                                CI_contribution1 = Convert.ToDouble((CI_contribution1 * 0.26));
        //                            }
        //                            else if (frequency == 2)
        //                            {
        //                                CI_contribution1 = Convert.ToDouble((CI_contribution1 * 0.52));
        //                            }
        //                            else if (frequency == 1)
        //                            {
        //                                CI_contribution1 = Convert.ToDouble(CI_contribution1 * 1);
        //                            }






        //                            contribution1 =  Math.Ceiling(contribution1) +  Math.Ceiling(CI_contribution1);




        //                        }

        //                        else
        //                        {

        //                                contribution1 = Convert.ToDouble(((Convert.ToDouble(Dst.Tables[0].Rows[0][0]) * (1 - (0 + (-((Double)PercentageLoad / 100)) + (Nation_discount == 1 ? 0.15 : 0)))) * sa) / 1000) + ((Double)PermileLoad * sa / 1000);


        //                                if (frequency == 12)
        //                                {
        //                                    contribution1 = Convert.ToDouble((contribution1 * 0.0867));
        //                                }
        //                                else if (frequency == 4)
        //                                {
        //                                    contribution1 = Convert.ToDouble((contribution1 * 0.26));
        //                                }
        //                                else if (frequency == 2)
        //                                {
        //                                    contribution1 = Convert.ToDouble((contribution1 * 0.52));
        //                                }
        //                                else if (frequency == 1)
        //                                {
        //                                    contribution1 = Convert.ToDouble(contribution1 * 1);
        //                                }

        //                                contribution1 = Math.Ceiling(contribution1);
                                
        //                        }

        //                    }
        //                }
        //                if (ptd == 1)
        //                {
        //                    PTD_contribution1 = Convert.ToDouble((Convert.ToDouble(Dst.Tables[0].Rows[0][2]) * ptd_sa) * (1 + ((Double)ptd_p_load / 100)) / 1000) + (Double)((Double)ptd_m_load * ptd_sa * (frequency == 0 ? term : 1) / 1000);

        //                    if (frequency == 12)
        //                    {
        //                        PTD_contribution1 = Convert.ToDouble((PTD_contribution1 * 0.0867));
        //                    }
        //                    else if (frequency == 4)
        //                    {
        //                        PTD_contribution1 = Convert.ToDouble((PTD_contribution1 * 0.26));
        //                    }
        //                    else if (frequency == 2)
        //                    {
        //                        PTD_contribution1 = Convert.ToDouble((PTD_contribution1 * 0.52));
        //                    }
        //                    else if (frequency == 1)
        //                    {
        //                        PTD_contribution1 = Convert.ToDouble(PTD_contribution1 * 1);
        //                    }



        //                    contribution1 = contribution1 + Math.Ceiling(PTD_contribution1);

        //                }

        //                if (adb == 1)
        //                {
        //                    ADB_contribution1 = Convert.ToDouble((Convert.ToDouble(Dst.Tables[0].Rows[0][6]) * (Double)adb_sa) * (1 + ((Double)adb_p_load / 100)) / 1000) + Convert.ToDouble((adb_m_load * adb_sa * (frequency == 0 ? term : 1) / 1000));


        //                    if (frequency == 12)
        //                    {
        //                        ADB_contribution1 = Convert.ToDouble((ADB_contribution1 * 0.0867));
        //                    }
        //                    else if (frequency == 4)
        //                    {
        //                        ADB_contribution1 = Convert.ToDouble((ADB_contribution1 * 0.26));
        //                    }
        //                    else if (frequency == 2)
        //                    {
        //                        ADB_contribution1 = Convert.ToDouble((ADB_contribution1 * 0.52));
        //                    }
        //                    else if (frequency == 1)
        //                    {
        //                        ADB_contribution1 = Convert.ToDouble(ADB_contribution1 * 1);
        //                    }
                            

        //                    contribution1 = contribution1 + Math.Ceiling(ADB_contribution1);




        //                }
        //                if (atptd == 1)
        //                {

        //                    AD_contribution1 = Convert.ToDouble((Convert.ToDouble(Dst.Tables[0].Rows[0][5]) * (Double)atptd_sa) * (1 + ((Double)atptd_p_load / 100)) / 1000) + Convert.ToDouble((atptd_m_load * atptd_sa * (frequency == 0 ? term : 1) / 1000));

        //                    if (frequency == 12)
        //                    {
        //                        AD_contribution1 = Convert.ToDouble((AD_contribution1 * 0.0867));
        //                    }
        //                    else if (frequency == 4)
        //                    {
        //                        AD_contribution1 = Convert.ToDouble((AD_contribution1 * 0.26));
        //                    }
        //                    else if (frequency == 2)
        //                    {
        //                        AD_contribution1 = Convert.ToDouble((AD_contribution1 * 0.52));
        //                    }
        //                    else if (frequency == 1)
        //                    {
        //                        AD_contribution1 = Convert.ToDouble(AD_contribution1 * 1);
        //                    }

        //                    contribution1 = contribution1 + Math.Ceiling(AD_contribution1);
        //                }

        //                if (fib == 1)
        //                {
        //                    FIB_contribution1 = Convert.ToDouble(((Double)((Double)Convert.ToDouble(Dst.Tables[0].Rows[0][4]) * fib_sa * 12 * term)) * (1 + ((Double)fib_p_load / 100)) / 1000) + (Double)((Double)fib_m_load * fib_sa * 12 * fib_trm / 1000);

        //                    if (frequency == 12)
        //                    {
        //                        FIB_contribution1 = Convert.ToDouble((FIB_contribution1 * 0.0867));
        //                    }
        //                    else if (frequency == 4)
        //                    {
        //                        FIB_contribution1 = Convert.ToDouble((FIB_contribution1 * 0.26));
        //                    }
        //                    else if (frequency == 2)
        //                    {
        //                        FIB_contribution1 = Convert.ToDouble((FIB_contribution1 * 0.52));
        //                    }
        //                    else if (frequency == 1)
        //                    {
        //                        FIB_contribution1 = Convert.ToDouble(FIB_contribution1 * 1);
        //                    }


        //                    contribution1 = contribution1 + Math.Ceiling(FIB_contribution1);

        //                }

        //            }
        //            else if (plancode == "DTS+")
        //            {


                 

        //            }

        //        }



        //        //// '****************************************************************************************************************************************
        //        //// ' JOINT LIFE   for Hemaya Plus & Baity PLus
        //        //// '****************************************************************************************************************************************
        //        //Query_str = "";
        //        //if (jointlife == 1)
        //        //{



        //        //    if (plancode == "DTS+")
        //        //    {
        //        //        if (frequency == 0)
        //        //        {

        //        //            // *Growth 9 - Single Term - Single Life*

        //        //            if (growthrate == 9)
        //        //            {

        //        //                Query_str = "";
        //        //                if ((gender2 == 0) && (smoker2 == 0))
        //        //                {

        //        //                    Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from BJOINTSINGLE where Age=" + age2 + " and Term=" + term + "  ";
        //        //                }
        //        //                else if ((gender2 == 1) && (smoker2 == 0))
        //        //                {
        //        //                    Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from BJOINTSINGLE where Age=" + age2 + " and Term=" + term + "  ";
        //        //                }

        //        //                else if ((gender2 == 0) && (smoker2 == 1))
        //        //                {
        //        //                    Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from BJOINTSINGLE where Age=" + age2 + " and Term=" + term + "  ";
        //        //                }

        //        //                else if ((gender2 == 1) && (smoker2 == 1))
        //        //                {
        //        //                    Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from BJOINTSINGLE where Age=" + age2 + " and Term=" + term + "  ";

        //        //                }
        //        //            }
        //        //            // *Growth 9 - Single Term - Single Life* //
        //        //            // *Growth 11 - Single Term - Single Life*
        //        //            else if (growthrate == 11)
        //        //            {


        //        //                Query_str = "";
        //        //                if ((gender2 == 0) && (smoker2 == 0))
        //        //                {

        //        //                    Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from BJOINTSINGLE11 where Age=" + age2 + " and Term=" + term + "  ";
        //        //                }
        //        //                else if ((gender2 == 1) && (smoker2 == 0))
        //        //                {
        //        //                    Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from BJOINTSINGLE11 where Age=" + age2 + " and Term=" + term + "  ";
        //        //                }

        //        //                else if ((gender2 == 0) && (smoker2 == 1))
        //        //                {
        //        //                    Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from BJOINTSINGLE11 where Age=" + age2 + " and Term=" + term + "  ";
        //        //                }

        //        //                else if ((gender2 == 1) && (smoker2 == 1))
        //        //                {
        //        //                    Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from BJOINTSINGLE11 where Age=" + age2 + " and Term=" + term + "  ";

        //        //                }
        //        //            }

        //        //            // *Growth 11 - Single Term - Single Life*//

        //        //        }
        //        //        else

        //        //        // Single Life - Multiple Terms - Baity
        //        //        {
        //        //            // *Growth 9 - Multiple Term - Single Life*

        //        //            if (growthrate == 9)
        //        //            {

        //        //                Query_str = "";
        //        //                if ((gender2 == 0) && (smoker2 == 0))
        //        //                {

        //        //                    Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from BJOINT where Age=" + age2 + " and Term=" + term + "  ";
        //        //                }
        //        //                else if ((gender2 == 1) && (smoker2 == 0))
        //        //                {
        //        //                    Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from BJOINT where Age=" + age2 + " and Term=" + term + "  ";
        //        //                }

        //        //                else if ((gender2 == 0) && (smoker2 == 1))
        //        //                {
        //        //                    Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from BJOINT where Age=" + age2 + " and Term=" + term + "  ";
        //        //                }

        //        //                else if ((gender2 == 1) && (smoker2 == 1))
        //        //                {
        //        //                    Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from BJOINT where Age=" + age2 + " and Term=" + term + "  ";

        //        //                }
        //        //            }
        //        //            // *Growth 9 - Multiple Term - Single Life*//
        //        //            if (growthrate == 11)
        //        //            {
        //        //                Query_str = "";
        //        //                if ((gender2 == 0) && (smoker2 == 0))
        //        //                {

        //        //                    Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from BJOINT11 where Age=" + age2 + " and Term=" + term + "  ";
        //        //                }
        //        //                else if ((gender2 == 1) && (smoker2 == 0))
        //        //                {
        //        //                    Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from BJOINT11 where Age=" + age2 + " and Term=" + term + "  ";
        //        //                }

        //        //                else if ((gender2 == 0) && (smoker2 == 1))
        //        //                {
        //        //                    Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from BJOINT11 where Age=" + age2 + " and Term=" + term + "  ";
        //        //                }

        //        //                else if ((gender2 == 1) && (smoker2 == 1))
        //        //                {
        //        //                    Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from BJOINT11 where Age=" + age2 + " and Term=" + term + "  ";

        //        //                }
        //        //            }

        //        //            // *Growth 11 - Multiple Term - Single Life*//

        //        //        }


        //        //    }

        //        //        // *Hemaya* - Single Life
        //        //    else if (plancode == "LTP+")
        //        //    {
        //        //        if (frequency == 0)
        //        //        {
        //        //            Query_str = "";
        //        //            if ((gender2 == 0) && (smoker2 == 0))
        //        //            {

        //        //                Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from HJOINTSINGLE where Age=" + age2 + " and Term=" + term + "  ";
        //        //            }
        //        //            else if ((gender2 == 1) && (smoker2 == 0))
        //        //            {
        //        //                Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from HJOINTSINGLE where Age=" + age2 + " and Term=" + term + "  ";
        //        //            }

        //        //            else if ((gender2 == 0) && (smoker2 == 1))
        //        //            {
        //        //                Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from HJOINTSINGLE where Age=" + age2 + " and Term=" + term + "  ";
        //        //            }

        //        //            else if ((gender2 == 1) && (smoker2 == 1))
        //        //            {
        //        //                Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from HJOINTSINGLE where Age=" + age2 + " and Term=" + term + "  ";

        //        //            }

        //        //        }
        //        //        else
        //        //        {
        //        //            Query_str = "";
        //        //            if ((gender2 == 0) && (smoker2 == 0))
        //        //            {

        //        //                Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from HJOINT where Age=" + age2 + " and Term=" + term + "  ";
        //        //            }
        //        //            else if ((gender2 == 1) && (smoker2 == 0))
        //        //            {
        //        //                Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from HJOINT where Age=" + age2 + " and Term=" + term + "  ";
        //        //            }

        //        //            else if ((gender2 == 0) && (smoker2 == 1))
        //        //            {
        //        //                Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from HJOINT where Age=" + age2 + " and Term=" + term + "  ";
        //        //            }

        //        //            else if ((gender2 == 1) && (smoker2 == 1))
        //        //            {
        //        //                Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from HJOINT where Age=" + age2 + " and Term=" + term + "  ";

        //        //            }

        //        //        }
        //        //    }

        //        //    DataSet Dst2 = new DataSet();
        //        //    Dst2 = viewDataset(Query_str);


        //        //    if (Dst2.Tables[0].Rows.Count > 0)
        //        //    {

        //        //        Woc_Rate2 = (Double)(Dst2.Tables[0].Rows[0][3]);
        //        //        if (frequency == 0)
        //        //        {
        //        //            contribution2 = Convert.ToDouble(((Convert.ToDouble(Dst2.Tables[0].Rows[0][0]) * sa * (1 + ((Double)PercentageLoad2 / 100)) / 1000)) + Convert.ToDouble(PermileLoad2 * sa * term / 1000));

        //        //        }

        //        //        else
        //        //        {

        //        //            if (plancode == "LTP+")
        //        //            {



        //        //                if ((currency == "USD") && (sa >= 816438) && (bln_Non_Resident_term == false))
        //        //                {

        //        //                    contribution2 = Convert.ToDouble(((Convert.ToDouble(Dst2.Tables[0].Rows[0][0]) * (1 - (0.1 + (-((Double)PercentageLoad2 / 100)) + (Nation_discount2 == 1 ? 0.15 : 0))) * sa)) / 1000) + Convert.ToDouble(((Double)PermileLoad2 * sa / 1000));

        //        //                }
        //        //                else if ((currency == "AED") && (sa > 3000000) && (bln_Non_Resident_term == false))
        //        //                {
        //        //                    contribution2 = Convert.ToDouble(((Convert.ToDouble(Dst2.Tables[0].Rows[0][0]) * (1 - (0.1 + (-((Double)PercentageLoad2 / 100)) + (Nation_discount2 == 1 ? 0.15 : 0))) * sa)) / 1000) + Convert.ToDouble(((Double)PermileLoad2 * sa / 1000));
        //        //                }
        //        //                else
        //        //                {
        //        //                    contribution2 = Convert.ToDouble(((Convert.ToDouble(Dst2.Tables[0].Rows[0][0]) * (1 - (0 + (-((Double)PercentageLoad2 / 100)) + (Nation_discount2 == 1 ? 0.15 : 0))) * sa)) / 1000) + Convert.ToDouble(((Double)PermileLoad2 * sa / 1000));
        //        //                }
        //        //            }

        //        //            else if (plancode == "DTS+")
        //        //            {

        //        //                contribution2 = Convert.ToDouble((Convert.ToDouble(Dst2.Tables[0].Rows[0][0]) * sa) * (1 + ((Double)PercentageLoad2 / 100)) / 1000) + Convert.ToDouble(((PermileLoad2 * sa) / 1000));

        //        //            }

        //        //        }
        //        //    }
        //        //    if (ci == 1)
        //        //    {
        //        //        contribution2 = contribution2 + Convert.ToDouble((Convert.ToDouble(Dst2.Tables[0].Rows[0][1]) * ci_sa) * (1 + ((Double)ci_p_Load2 / 100)) / 1000) + Convert.ToDouble(((Double)ci_m_load2 * ci_sa * (frequency == 0 ? term : 1) / 1000));


        //        //    }
        //        //    if (ptd == 1)
        //        //    {
        //        //        contribution2 = contribution2 + Convert.ToDouble((Convert.ToDouble(Dst2.Tables[0].Rows[0][2]) * ptd_sa) * (1 + ((Double)ptd_p_load2 / 100)) / 1000) + Convert.ToDouble(((Double)ptd_m_load2 * ptd_sa * (frequency == 0 ? term : 1) / 1000));
        //        //    }

        //        //    if (adb == 1)
        //        //    {
        //        //        contribution2 = contribution2 + Convert.ToDouble((Convert.ToDouble(Dst2.Tables[0].Rows[0][6]) * adb_sa) * (1 + ((Double)adb_p_load2 / 100)) / 1000) + Convert.ToDouble(((Double)adb_m_load2 * adb_sa * (frequency == 0 ? term : 1) / 1000));

        //        //    }
        //        //    if (atptd == 1)
        //        //    {
        //        //        contribution2 = contribution2 + Convert.ToDouble((Convert.ToDouble(Dst2.Tables[0].Rows[0][5]) * atptd_sa) * (1 + ((Double)atptd_p_load2 / 100)) / 1000) + Convert.ToDouble(((Double)atptd_m_load2 * atptd_sa * (frequency == 0 ? term : 1) / 1000));
        //        //    }

        //        //    if (fib == 1)
        //        //    {
        //        //        contribution2 = contribution2 + Convert.ToDouble(((Double)Convert.ToDouble(Dst2.Tables[0].Rows[0][4]) * fib_sa * 12 * term) * (1 + ((Double)fib_p_load2 / 100)) / 1000) + Convert.ToDouble(((Double)fib_m_load2 * fib_sa * 12 * fib_trm / 1000));
        //        //    }







        //        //    // *Hemaya* - Single Life

        //        //}






        //        //if (frequency == 12)
        //        //{
        //        //    contribution1 = Convert.ToDouble((contribution1 * 0.0867));
        //        //}
        //        //else if (frequency == 4)
        //        //{
        //        //    contribution1 = Convert.ToDouble((contribution1 * 0.26));
        //        //}
        //        //else if (frequency == 2)
        //        //{
        //        //    contribution1 = Convert.ToDouble((contribution1 * 0.52));
        //        //}
        //        //else if (frequency == 1)
        //        //{
        //        //    contribution1 = Convert.ToDouble(contribution1 * 1);
        //        //}


        //        //if (jointlife == 1)
        //        //{

        //        //    if (frequency == 12)
        //        //    {
        //        //        contribution2 = Convert.ToDouble((contribution2 * 0.0867));
        //        //    }
        //        //    else if (frequency == 4)
        //        //    {
        //        //        contribution2 = Convert.ToDouble((contribution2 * 0.26));
        //        //    }
        //        //    else if (frequency == 2)
        //        //    {
        //        //        contribution2 = Convert.ToDouble((contribution2 * 0.52));
        //        //    }
        //        //    else if (frequency == 1)
        //        //    {
        //        //        contribution2 = Convert.ToDouble(contribution2 * 1);
        //        //    }


        //        //}


        //        if (woc_e == 1)
        //        {
        //            Double woc_amt = 0, woc_amt2 = 0;
        //            Double p = 0, q = 0, p1 = 0, q1 = 0;


        //            p = woc_p_load;
        //            q = woc_m_load;
        //            p1 = woc_p1_load;
        //            q1 = woc_m1_load;

        //            Double Gp = 0, Gp2 = 0;
        //            Gp = contribution1;
        //            Gp2 = contribution2;

        //            if (jointlife == 0)
        //            {
        //                if (frequency == 0)
        //                {
        //                    woc_amt = Gp * frequency * ((Woc_Rate * (1 + (p / 100)) / 1000) + (q / 1000));
        //                }
        //                else
        //                {

        //                    woc_amt = Gp * frequency * Cterm * ((Woc_Rate * (1 + (p / 100)) / 1000) + (q / 1000));
        //                }


        //                if (frequency == 12)
        //                {
        //                    woc_amt = Convert.ToDouble((woc_amt * 0.0867));
        //                }
        //                else if (frequency == 4)
        //                {
        //                    woc_amt = Convert.ToDouble((woc_amt * 0.26));
        //                }
        //                else if (frequency == 2)
        //                {
        //                    woc_amt = Convert.ToDouble((woc_amt * 0.52));
        //                }
        //                else if (frequency == 1)
        //                {
        //                    woc_amt = Convert.ToDouble(woc_amt * 1);
        //                }

        //                contribution1 = contribution1 + Math.Ceiling( woc_amt);
        //            }


        //            else
        //            {


        //                if (cmbwoc != 1)
        //                {
        //                    if (frequency == 0)
        //                    {
        //                        woc_amt = Convert.ToDouble((Gp + Gp2) * frequency * (Woc_Rate / 1000));
        //                    }

        //                    else
        //                    {
        //                        woc_amt = Convert.ToDouble((Gp + Gp2) * frequency * Cterm * ((Woc_Rate * (1 + (p / 100)) / 1000) + (q / 1000)));
        //                    }


        //                    if (frequency == 12)
        //                    {
        //                        woc_amt = Convert.ToDouble((woc_amt * 0.0867));
        //                    }
        //                    else if (frequency == 4)
        //                    {
        //                        woc_amt = Convert.ToDouble((woc_amt * 0.26));
        //                    }
        //                    else if (frequency == 2)
        //                    {
        //                        woc_amt = Convert.ToDouble((woc_amt * 0.52));
        //                    }
        //                    else if (frequency == 1)
        //                    {
        //                        woc_amt = Convert.ToDouble(woc_amt * 1);
        //                    }
        //                    contribution1 = contribution1 + Math.Ceiling( woc_amt);
        //                }



        //                if (cmbwoc != 0)
        //                {


        //                    if (frequency == 0)  // No waiver for single payment
        //                    {
        //                        woc_amt2 = Convert.ToDouble((Gp + Gp2) * frequency * (Woc_Rate2 / 1000));

        //                    }
        //                    else
        //                    {
        //                        woc_amt2 = Convert.ToDouble((Gp + Gp2) * frequency * Cterm * ((Woc_Rate2 * (1 + (p1 / 100)) / 1000) + (q1 / 1000)));
        //                    }

        //                    if (frequency == 12)
        //                    {
        //                        woc_amt2 = Convert.ToDouble((woc_amt2 * 0.0867));
        //                    }
        //                    else if (frequency == 4)
        //                    {
        //                        woc_amt2 = Convert.ToDouble((woc_amt2 * 0.26));
        //                    }
        //                    else if (frequency == 2)
        //                    {
        //                        woc_amt2 = Convert.ToDouble((woc_amt2 * 0.52));
        //                    }
        //                    else if (frequency == 1)
        //                    {
        //                        woc_amt2 = Convert.ToDouble(woc_amt2 * 1);
        //                    }

        //                    contribution2 = contribution2 + woc_amt2;
        //                }


        //            }
        //        }
        //        contribution1 = contribution1 + contribution2;

        //        Totalcontribution = Convert.ToInt32(System.Math.Ceiling(contribution1));


        //        return Totalcontribution;
        //    }
        //    catch
        //    {

        //        return 0;
        //    }

        //}


        public int calcNew(string plancode, int jointlife, int frequency, int growthrate, int age, int term, int gender, int smoker, Double sa, Double PercentageLoad, Double PermileLoad, string currency, int Nation_discount, int woc_e, int ci, int ptd, int adb, int atptd, int fib, Double fib_trm, Double ci_sa, Double ci_p_Load, Double ci_m_load, Double ptd_sa, Double ptd_p_load, Double ptd_m_load, Double adb_sa, Double adb_p_load, Double adb_m_load, Double atptd_sa, Double atptd_p_load, Double atptd_m_load, Double fib_sa, Double fib_p_load, Double fib_m_load, int age2, int gender2, int smoker2, int Nation_discount2, Double PercentageLoad2, Double PermileLoad2, Double ci_p_Load2, Double ci_m_load2, Double ptd_p_load2, Double ptd_m_load2, Double adb_p_load2, Double adb_m_load2, Double atptd_p_load2, Double atptd_m_load2, Double fib_p_load2, Double fib_m_load2, int cmbwoc, double woc_p_load, double woc_m_load, double woc_p1_load, double woc_m1_load, Boolean bln_Non_Resident_term, int Cterm)
        {

            //       PercentageLoad = 50;
            //    ci_p_Load = 75;
            try
            {

                Double contribution2 = 0;
                Double contribution1 = 0;
                Double CI_contribution1 = 0;
                Double FIB_contribution1 = 0;
                Double PTD_contribution1 = 0;
                Double AD_contribution1 = 0;
                Double ADB_contribution1 = 0;
                Double WOC_contribution1 = 0;

                Double CI_contribution2 = 0;
                Double FIB_contribution2 = 0;
                Double PTD_contribution2 = 0;
                Double AD_contribution2 = 0;
                Double ADB_contribution2 = 0;
                Double WOC_contribution2 = 0;



                int Totalcontribution = 0;


                if (jointlife == 1)
                {

                    // *Hemaya* - Single Life
                    if (plancode == "LTP+")
                    {
                        if (frequency == 0)
                        {
                            //Query_str = "";
                            //if ((gender == 0) && (smoker == 0))
                            //{

                            //    Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from HJOINTSINGLE where Age=" + age + " and Term=" + term + "  ";
                            //}
                            //else if ((gender == 1) && (smoker == 0))
                            //{
                            //    Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from HJOINTSINGLE where Age=" + age + " and Term=" + term + "  ";
                            //}

                            //else if ((gender == 0) && (smoker == 1))
                            //{
                            //    Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from HJOINTSINGLE where Age=" + age + " and Term=" + term + "  ";
                            //}

                            //else if ((gender == 1) && (smoker == 1))
                            //{
                            //    Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from HJOINTSINGLE where Age=" + age + " and Term=" + term + "  ";

                            //}

                        }
                        else
                        {
                            Query_str = "";
                            if ((gender == 0) && (smoker == 0))
                            {

                                Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from Illustration_Term_Joint_Rate where Age=" + age + " and Term=" + term + " and  ContributionTerm=" + Cterm + " ";
                            }
                            else if ((gender == 1) && (smoker == 0))
                            {
                                Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from Illustration_Term_Joint_Rate where Age=" + age + " and Term=" + term + "  and  ContributionTerm=" + Cterm + " ";
                            }

                            else if ((gender == 0) && (smoker == 1))
                            {
                                Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from Illustration_Term_Joint_Rate where Age=" + age + " and Term=" + term + " and  ContributionTerm=" + Cterm + " ";
                            }

                            else if ((gender == 1) && (smoker == 1))
                            {
                                Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from Illustration_Term_Joint_Rate where Age=" + age + " and Term=" + term + " and  ContributionTerm=" + Cterm + " ";

                            }

                        }


                    }

                    // *Hemaya* - Single Life


                }

                else
                {
                    int test = 0;

                    if (plancode == "LTP+")
                    {
                        if (frequency == 0)
                        {
                            Query_str = "";
                            if ((gender == 0) && (smoker == 0))
                            {

                                Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from Illustration_Term_Single_Rate where Age=" + age + " and Term=" + term + "  ";
                            }
                            else if ((gender == 1) && (smoker == 0))
                            {
                                Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from Illustration_Term_Single_Rate where Age=" + age + " and Term=" + term + "  ";
                            }

                            else if ((gender == 0) && (smoker == 1))
                            {
                                Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from Illustration_Term_Single_Rate where Age=" + age + " and Term=" + term + "  ";
                            }

                            else if ((gender == 1) && (smoker == 1))
                            {
                                Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from Illustration_Term_Single_Rate where Age=" + age + " and Term=" + term + "  ";

                            }

                        }
                        else
                        {
                            Query_str = "";
                            if ((gender == 0) && (smoker == 0))
                            {

                                Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from Illustration_Term_Regular_Rate where Age=" + age + " and Term=" + term + "   and  ContributionTerm=" + Cterm + " ";
                            }
                            else if ((gender == 1) && (smoker == 0))
                            {
                                Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from Illustration_Term_Regular_Rate where Age=" + age + " and Term=" + term + "  and  ContributionTerm=" + Cterm + " ";
                            }

                            else if ((gender == 0) && (smoker == 1))
                            {
                                Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from Illustration_Term_Regular_Rate where Age=" + age + " and Term=" + term + "  and  ContributionTerm=" + Cterm + " ";
                            }

                            else if ((gender == 1) && (smoker == 1))
                            {
                                Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from Illustration_Term_Regular_Rate where Age=" + age + " and Term=" + term + " and  ContributionTerm=" + Cterm + "  ";

                            }

                        }


                    }

                    // *Hemaya* - Single Life


                }
                //Joint Life else Parts ends here
                //***********************************************************

                DataSet Dst = new DataSet();
                Dst = viewDatasetSQL(Query_str);

                if (Dst.Tables[0].Rows.Count > 0)
                {

                    try
                    {
                        Woc_Rate = Convert.ToDouble((Dst.Tables[0].Rows[0][3]));
                    }
                    catch
                    {

                    }




                    if (plancode == "LTP+")
                    {
                        if (frequency == 0)
                        {
                            contribution1 = Convert.ToDouble(Math.Ceiling(((Convert.ToDouble(Dst.Tables[0].Rows[0][0]) * sa * (1 + (PercentageLoad / 100)) / 1000)) + (Double)(PermileLoad * sa * term / 1000)));


                            if (ci == 1)
                            {

                                contribution1 = contribution1 + Math.Ceiling(Convert.ToDouble(((Convert.ToDouble(Dst.Tables[0].Rows[0][1]) * ci_sa * (1 + (ci_p_Load / 100)) / 1000) + (Double)((Double)ci_m_load * ci_sa * term / 1000))));
                            }
                        }

                        else
                        {



                            if (ci == 1)
                            {

                                double LoadDeath = 0;



                                //    contribution1 =  Math.Ceiling(Convert.ToDouble(((Convert.ToDouble(Dst.Tables[0].Rows[0][0]) * (1 - (0 + (-((Double)PercentageLoad / 100)) + (Nation_discount == 1 ? 0.15 : 0)))) * sa) / 1000) + (Double)((Double)PermileLoad * sa / 1000));

                                contribution1 = Math.Ceiling(Convert.ToDouble((Convert.ToDouble(Dst.Tables[0].Rows[0][0]) * sa) / 1000));


                                if (frequency == 12)
                                {
                                    contribution1 = Convert.ToDouble((contribution1 * 0.0867));
                                }
                                else if (frequency == 4)
                                {
                                    contribution1 = Convert.ToDouble((contribution1 * 0.26));
                                }
                                else if (frequency == 2)
                                {
                                    contribution1 = Convert.ToDouble((contribution1 * 0.52));
                                }
                                else if (frequency == 1)
                                {
                                    contribution1 = Convert.ToDouble(contribution1 * 1);
                                }

                                contribution1 = Math.Ceiling(contribution1);

                                LoadDeath = Math.Ceiling((Double)(contribution1 * PercentageLoad / 100) + ((Double)PermileLoad * contribution1 / 1000));

                                contribution1 = contribution1 + LoadDeath;


                                CI_contribution1 = Convert.ToDouble(((Convert.ToDouble(Dst.Tables[0].Rows[0][1]) * (1 - (0 + (-((Double)ci_p_Load / 100))))) * ci_sa) / 1000) + (Double)((Double)ci_m_load * ci_sa / 1000);


                                if (frequency == 12)
                                {
                                    CI_contribution1 = Convert.ToDouble((CI_contribution1 * 0.0867));
                                }
                                else if (frequency == 4)
                                {
                                    CI_contribution1 = Convert.ToDouble((CI_contribution1 * 0.26));
                                }
                                else if (frequency == 2)
                                {
                                    CI_contribution1 = Convert.ToDouble((CI_contribution1 * 0.52));
                                }
                                else if (frequency == 1)
                                {
                                    CI_contribution1 = Convert.ToDouble(CI_contribution1 * 1);
                                }






                                contribution1 = Math.Ceiling(contribution1) + Math.Ceiling(CI_contribution1);




                            }

                            else
                            {
                                double LoadDeath = 0;

                                //   contribution1 = Math.Ceiling(Convert.ToDouble(((Convert.ToDouble(Dst.Tables[0].Rows[0][0]) * (1 - (0 + (-((Double)PercentageLoad / 100)) + (Nation_discount == 1 ? 0.15 : 0)))) * sa) / 1000) + ((Double)PermileLoad * sa / 1000));


                                contribution1 = Math.Ceiling(Convert.ToDouble((Convert.ToDouble(Dst.Tables[0].Rows[0][0]) * sa) / 1000));

                                if (frequency == 12)
                                {
                                    contribution1 = Convert.ToDouble((contribution1 * 0.0867));

                                }
                                else if (frequency == 4)
                                {
                                    contribution1 = Convert.ToDouble((contribution1 * 0.26));

                                }
                                else if (frequency == 2)
                                {
                                    contribution1 = Convert.ToDouble((contribution1 * 0.52));

                                }
                                else if (frequency == 1)
                                {
                                    contribution1 = Convert.ToDouble(contribution1 * 1);


                                }

                                contribution1 = Math.Ceiling(contribution1);

                                LoadDeath = Math.Ceiling((Double)(contribution1 * PercentageLoad / 100) + ((Double)PermileLoad * contribution1 / 1000));

                                contribution1 = contribution1 + LoadDeath;
                                contribution1 = Math.Ceiling(contribution1);

                            }

                        }
                    }
                    if (ptd == 1)
                    {
                        PTD_contribution1 = Convert.ToDouble((Convert.ToDouble(Dst.Tables[0].Rows[0][2]) * ptd_sa) * (1 + ((Double)ptd_p_load / 100)) / 1000) + (Double)((Double)ptd_m_load * ptd_sa * (frequency == 0 ? term : 1) / 1000);

                        if (frequency == 12)
                        {
                            PTD_contribution1 = Convert.ToDouble((PTD_contribution1 * 0.0867));
                        }
                        else if (frequency == 4)
                        {
                            PTD_contribution1 = Convert.ToDouble((PTD_contribution1 * 0.26));
                        }
                        else if (frequency == 2)
                        {
                            PTD_contribution1 = Convert.ToDouble((PTD_contribution1 * 0.52));
                        }
                        else if (frequency == 1)
                        {
                            PTD_contribution1 = Convert.ToDouble(PTD_contribution1 * 1);
                        }



                        contribution1 = contribution1 + Math.Ceiling(PTD_contribution1);

                    }

                    if (adb == 1)
                    {
                        // Getting Rider Rates for (Accident death Benefit - Max Age Expiry Value is 75 )
                        string Riders_Accidental_Death_Benefit = "";
                        Riders_Accidental_Death_Benefit = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from Illustration_Term_Regular_Rate where Age=" + age + " and Term=" + (75 - age) + "   and  ContributionTerm=" + (75 - age) + " ";
                        DataSet nDst = new DataSet();
                        nDst = viewDatasetSQL(Riders_Accidental_Death_Benefit);

                        if (nDst.Tables[0].Rows.Count > 0)
                        {
                            ADB_contribution1 = Convert.ToDouble((Convert.ToDouble(nDst.Tables[0].Rows[0][6]) * (Double)adb_sa) * (1 + ((Double)adb_p_load / 100)) / 1000) + Convert.ToDouble((adb_m_load * adb_sa * (frequency == 0 ? term : 1) / 1000));
                        }
                        else
                        {
                            //old query copy inside my check by salman
                            ADB_contribution1 = Convert.ToDouble((Convert.ToDouble(Dst.Tables[0].Rows[0][6]) * (Double)adb_sa) * (1 + ((Double)adb_p_load / 100)) / 1000) + Convert.ToDouble((adb_m_load * adb_sa * (frequency == 0 ? term : 1) / 1000));

                        }

                        //old query
                        //ADB_contribution1 = Convert.ToDouble((Convert.ToDouble(Dst.Tables[0].Rows[0][6]) * (Double)adb_sa) * (1 + ((Double)adb_p_load / 100)) / 1000) + Convert.ToDouble((adb_m_load * adb_sa * (frequency == 0 ? term : 1) / 1000));

                        if (frequency == 12)
                        {
                            ADB_contribution1 = Convert.ToDouble((ADB_contribution1 * 0.0867));
                        }
                        else if (frequency == 4)
                        {
                            ADB_contribution1 = Convert.ToDouble((ADB_contribution1 * 0.26));
                        }
                        else if (frequency == 2)
                        {
                            ADB_contribution1 = Convert.ToDouble((ADB_contribution1 * 0.52));
                        }
                        else if (frequency == 1)
                        {
                            ADB_contribution1 = Convert.ToDouble(ADB_contribution1 * 1);
                        }


                        contribution1 = contribution1 + Math.Ceiling(ADB_contribution1);




                    }
                    if (atptd == 1)
                    {
                        // this below update done by salman on 25 Mar 2025
                        // Getting Rider Rates for (Accident death Benefit - Max Age Expiry Value is 75 )
                        string Riders_Partial_permenant_Disability = "";
                        Riders_Partial_permenant_Disability = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from Illustration_Term_Regular_Rate where Age=" + age + " and Term=" + (75 - age) + "   and  ContributionTerm=" + (75 - age) + " ";
                        DataSet n2Dst = new DataSet();
                        n2Dst = viewDatasetSQL(Riders_Partial_permenant_Disability);

                        if (n2Dst.Tables[0].Rows.Count > 0)
                        {
                            AD_contribution1 = Convert.ToDouble((Convert.ToDouble(n2Dst.Tables[0].Rows[0][5]) * (Double)atptd_sa) * (1 + ((Double)atptd_p_load / 100)) / 1000) + Convert.ToDouble((atptd_m_load * atptd_sa * (frequency == 0 ? term : 1) / 1000));
                        }
                        else
                        {
                            //old query copy inside my check by salman
                            AD_contribution1 = Convert.ToDouble((Convert.ToDouble(Dst.Tables[0].Rows[0][5]) * (Double)atptd_sa) * (1 + ((Double)atptd_p_load / 100)) / 1000) + Convert.ToDouble((atptd_m_load * atptd_sa * (frequency == 0 ? term : 1) / 1000));

                        }
                        // old orignal Query
                        //AD_contribution1 = Convert.ToDouble((Convert.ToDouble(Dst.Tables[0].Rows[0][5]) * (Double)atptd_sa) * (1 + ((Double)atptd_p_load / 100)) / 1000) + Convert.ToDouble((atptd_m_load * atptd_sa * (frequency == 0 ? term : 1) / 1000));

                        if (frequency == 12)
                        {
                            AD_contribution1 = Convert.ToDouble((AD_contribution1 * 0.0867));
                        }
                        else if (frequency == 4)
                        {
                            AD_contribution1 = Convert.ToDouble((AD_contribution1 * 0.26));
                        }
                        else if (frequency == 2)
                        {
                            AD_contribution1 = Convert.ToDouble((AD_contribution1 * 0.52));
                        }
                        else if (frequency == 1)
                        {
                            AD_contribution1 = Convert.ToDouble(AD_contribution1 * 1);
                        }

                        contribution1 = contribution1 + Math.Ceiling(AD_contribution1);
                    }

                    if (fib == 1)
                    {
                        FIB_contribution1 = Convert.ToDouble(((Double)((Double)Convert.ToDouble(Dst.Tables[0].Rows[0][4]) * fib_sa * 12 * term)) * (1 + ((Double)fib_p_load / 100)) / 1000) + (Double)((Double)fib_m_load * fib_sa * 12 * fib_trm / 1000);

                        if (frequency == 12)
                        {
                            FIB_contribution1 = Convert.ToDouble((FIB_contribution1 * 0.0867));
                        }
                        else if (frequency == 4)
                        {
                            FIB_contribution1 = Convert.ToDouble((FIB_contribution1 * 0.26));
                        }
                        else if (frequency == 2)
                        {
                            FIB_contribution1 = Convert.ToDouble((FIB_contribution1 * 0.52));
                        }
                        else if (frequency == 1)
                        {
                            FIB_contribution1 = Convert.ToDouble(FIB_contribution1 * 1);
                        }


                        contribution1 = contribution1 + Math.Ceiling(FIB_contribution1);

                    }




                }


                if (jointlife == 1)
                {

                    Query_str = "";
                    if ((gender2 == 0) && (smoker2 == 0))
                    {

                        Query_str = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from Illustration_Term_Joint_Rate where Age=" + age2 + " and Term=" + term + "  and  ContributionTerm=" + Cterm + " ";
                    }
                    else if ((gender2 == 1) && (smoker2 == 0))
                    {
                        Query_str = "Select FTFemaleNS,CIFemaleNS,PTDFemaleNS,WOCFemaleNS,FIBFemaleNS,ATPDFemaleNS,ADBFemaleNS from Illustration_Term_Joint_Rate where Age=" + age2 + " and Term=" + term + " and  ContributionTerm=" + Cterm + " ";
                    }

                    else if ((gender2 == 0) && (smoker2 == 1))
                    {
                        Query_str = "Select FTMaleS,CIMaleS,PTDMaleS,WOCMaleS,FIBMaleS,ATPDMaleS,ADBMaleS from Illustration_Term_Joint_Rate where Age=" + age2 + " and Term=" + term + " and  ContributionTerm=" + Cterm + " ";
                    }

                    else if ((gender2 == 1) && (smoker2 == 1))
                    {
                        Query_str = "Select FTFemaleS,CIFemaleS,PTDFemaleS,WOCFemaleS,FIBFemaleS,ATPDFemaleS,ADBFemaleS  from Illustration_Term_Joint_Rate where Age=" + age2 + " and Term=" + term + " and  ContributionTerm=" + Cterm + " ";

                    }
                    DataSet Dst2 = new DataSet();
                    Dst2 = viewDatasetSQL(Query_str);


                    if (Dst2.Tables[0].Rows.Count > 0)
                    {
                        try
                        {
                            Woc_Rate2 = Convert.ToDouble(Dst2.Tables[0].Rows[0][3]);
                        }
                        catch
                        {

                        }
                        double LoadDeath = 0;



                        //      contribution2 = Convert.ToDouble(((Convert.ToDouble(Dst2.Tables[0].Rows[0][0]) * (1 - (0 + (-((Double)PercentageLoad / 100)) + (Nation_discount == 1 ? 0.15 : 0)))) * sa) / 1000) + ((Double)PermileLoad * sa / 1000);
                        contribution2 = Math.Ceiling(Convert.ToDouble((Convert.ToDouble(Dst2.Tables[0].Rows[0][0]) * sa) / 1000));


                        if (frequency == 12)
                        {
                            contribution2 = Convert.ToDouble((contribution2 * 0.0867));
                        }
                        else if (frequency == 4)
                        {
                            contribution2 = Convert.ToDouble((contribution2 * 0.26));
                        }
                        else if (frequency == 2)
                        {
                            contribution2 = Convert.ToDouble((contribution2 * 0.52));
                        }
                        else if (frequency == 1)
                        {
                            contribution2 = Convert.ToDouble(contribution2 * 1);
                        }

                        contribution2 = Math.Ceiling(contribution2);

                        LoadDeath = Math.Ceiling((Double)(contribution2 * PercentageLoad / 100) + ((Double)PermileLoad * contribution2 / 1000));

                        contribution2 = contribution2 + LoadDeath;

                        contribution2 = Math.Ceiling(contribution2);


                        if (ci == 1)
                        {






                            CI_contribution2 = Convert.ToDouble(((Convert.ToDouble(Dst2.Tables[0].Rows[0][1]) * (1 - (0 + (-((Double)ci_p_Load / 100))))) * ci_sa) / 1000) + (Double)((Double)ci_m_load * ci_sa / 1000);


                            if (frequency == 12)
                            {
                                CI_contribution2 = Convert.ToDouble((CI_contribution2 * 0.0867));
                            }
                            else if (frequency == 4)
                            {
                                CI_contribution2 = Convert.ToDouble((CI_contribution2 * 0.26));
                            }
                            else if (frequency == 2)
                            {
                                CI_contribution2 = Convert.ToDouble((CI_contribution2 * 0.52));
                            }
                            else if (frequency == 1)
                            {
                                CI_contribution2 = Convert.ToDouble(CI_contribution2 * 1);
                            }






                            contribution2 = Math.Ceiling(contribution2) + Math.Ceiling(CI_contribution2);




                        }


                        if (ptd == 1)
                        {
                            PTD_contribution2 = Convert.ToDouble((Convert.ToDouble(Dst2.Tables[0].Rows[0][2]) * ptd_sa) * (1 + ((Double)ptd_p_load / 100)) / 1000) + (Double)((Double)ptd_m_load * ptd_sa * (frequency == 0 ? term : 1) / 1000);

                            if (frequency == 12)
                            {
                                PTD_contribution2 = Convert.ToDouble((PTD_contribution2 * 0.0867));
                            }
                            else if (frequency == 4)
                            {
                                PTD_contribution2 = Convert.ToDouble((PTD_contribution2 * 0.26));
                            }
                            else if (frequency == 2)
                            {
                                PTD_contribution2 = Convert.ToDouble((PTD_contribution2 * 0.52));
                            }
                            else if (frequency == 1)
                            {
                                PTD_contribution2 = Convert.ToDouble(PTD_contribution2 * 1);
                            }



                            contribution2 = contribution2 + Math.Ceiling(PTD_contribution2);

                        }

                        if (adb == 1)
                        {
                            // this below update done by salman on 25 Mar 2025
                            // Getting Rider Rates for (Accident death Benefit - Max Age Expiry Value is 75 )
                            string Riders_Accidental_Death_Benefit1 = "";
                            Riders_Accidental_Death_Benefit1 = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from Illustration_Term_Joint_Rate where Age=" + age2 + " and Term=" + (75 - age) + "  and  ContributionTerm=" + ( 75 - age) + " ";
                            DataSet nDst2 = new DataSet();
                            nDst2 = viewDatasetSQL(Riders_Accidental_Death_Benefit1);

                            if (nDst2.Tables[0].Rows.Count > 0)
                            {
                                ADB_contribution2 = Convert.ToDouble((Convert.ToDouble(nDst2.Tables[0].Rows[0][6]) * (Double)adb_sa) * (1 + ((Double)adb_p_load / 100)) / 1000) + Convert.ToDouble((adb_m_load * adb_sa * (frequency == 0 ? term : 1) / 1000));
                            }
                            else
                            {
                                //old query copy inside my check by salman
                                ADB_contribution2 = Convert.ToDouble((Convert.ToDouble(Dst2.Tables[0].Rows[0][6]) * (Double)adb_sa) * (1 + ((Double)adb_p_load / 100)) / 1000) + Convert.ToDouble((adb_m_load * adb_sa * (frequency == 0 ? term : 1) / 1000));

                            }
                            // Old query 25 Mar 2025
                            //ADB_contribution2 = Convert.ToDouble((Convert.ToDouble(Dst2.Tables[0].Rows[0][6]) * (Double)adb_sa) * (1 + ((Double)adb_p_load / 100)) / 1000) + Convert.ToDouble((adb_m_load * adb_sa * (frequency == 0 ? term : 1) / 1000));


                            if (frequency == 12)
                            {
                                ADB_contribution2 = Convert.ToDouble((ADB_contribution2 * 0.0867));
                            }
                            else if (frequency == 4)
                            {
                                ADB_contribution2 = Convert.ToDouble((ADB_contribution2 * 0.26));
                            }
                            else if (frequency == 2)
                            {
                                ADB_contribution2 = Convert.ToDouble((ADB_contribution2 * 0.52));
                            }
                            else if (frequency == 1)
                            {
                                ADB_contribution2 = Convert.ToDouble(ADB_contribution2 * 1);
                            }


                            contribution2 = contribution2 + Math.Ceiling(ADB_contribution2);




                        }
                        if (atptd == 1)
                        {
                            // this below update done by salman on 25 Mar 2025
                            // Getting Rider Rates for (Accident death Benefit - Max Age Expiry Value is 75 )
                            string Riders_Partial_permenant_Disability1 = "";
                            Riders_Partial_permenant_Disability1 = "Select FTMaleNS,CIMaleNS,PTDMaleNS,WOCMaleNS,FIBMaleNS,ATPDMaleNS,ADBMaleNS from Illustration_Term_Joint_Rate where Age=" + age2 + " and Term=" + (75 - age) + "  and  ContributionTerm=" + (75 - age) + " ";
                            DataSet nDst3 = new DataSet();
                            nDst3 = viewDatasetSQL(Riders_Partial_permenant_Disability1);

                            if (nDst3.Tables[0].Rows.Count > 0)
                            {
                                AD_contribution2 = Convert.ToDouble((Convert.ToDouble(nDst3.Tables[0].Rows[0][5]) * (Double)atptd_sa) * (1 + ((Double)atptd_p_load / 100)) / 1000) + Convert.ToDouble((atptd_m_load * atptd_sa * (frequency == 0 ? term : 1) / 1000));
                            }
                            else
                            {
                                //old query copy inside my check by salman
                                AD_contribution2 = Convert.ToDouble((Convert.ToDouble(Dst2.Tables[0].Rows[0][5]) * (Double)atptd_sa) * (1 + ((Double)atptd_p_load / 100)) / 1000) + Convert.ToDouble((atptd_m_load * atptd_sa * (frequency == 0 ? term : 1) / 1000));

                            }
                            //old query by salman 25 Mar 2025
                            //AD_contribution2 = Convert.ToDouble((Convert.ToDouble(Dst2.Tables[0].Rows[0][5]) * (Double)atptd_sa) * (1 + ((Double)atptd_p_load / 100)) / 1000) + Convert.ToDouble((atptd_m_load * atptd_sa * (frequency == 0 ? term : 1) / 1000));

                            if (frequency == 12)
                            {
                                AD_contribution2 = Convert.ToDouble((AD_contribution2 * 0.0867));
                            }
                            else if (frequency == 4)
                            {
                                AD_contribution2 = Convert.ToDouble((AD_contribution2 * 0.26));
                            }
                            else if (frequency == 2)
                            {
                                AD_contribution2 = Convert.ToDouble((AD_contribution2 * 0.52));
                            }
                            else if (frequency == 1)
                            {
                                AD_contribution2 = Convert.ToDouble(AD_contribution2 * 1);
                            }

                            contribution2 = contribution2 + Math.Ceiling(AD_contribution2);
                        }

                        if (fib == 1)
                        {
                            FIB_contribution2 = Convert.ToDouble(((Double)((Double)Convert.ToDouble(Dst2.Tables[0].Rows[0][4]) * fib_sa * 12 * term)) * (1 + ((Double)fib_p_load / 100)) / 1000) + (Double)((Double)fib_m_load * fib_sa * 12 * fib_trm / 1000);

                            if (frequency == 12)
                            {
                                FIB_contribution2 = Convert.ToDouble((FIB_contribution2 * 0.0867));
                            }
                            else if (frequency == 4)
                            {
                                FIB_contribution2 = Convert.ToDouble((FIB_contribution2 * 0.26));
                            }
                            else if (frequency == 2)
                            {
                                FIB_contribution2 = Convert.ToDouble((FIB_contribution2 * 0.52));
                            }
                            else if (frequency == 1)
                            {
                                FIB_contribution2 = Convert.ToDouble(FIB_contribution2 * 1);
                            }


                            contribution2 = contribution2 + Math.Ceiling(FIB_contribution2);

                        }






                    }



                }



                if (woc_e == 1)
                {
                    Double woc_amt = 0, woc_amt2 = 0;
                    Double p = 0, q = 0, p1 = 0, q1 = 0;


                    p = woc_p_load;
                    q = woc_m_load;
                    p1 = woc_p1_load;
                    q1 = woc_m1_load;

                    Double Gp = 0, Gp2 = 0;
                    Gp = contribution1;
                    Gp2 = contribution2;

                    if (jointlife == 0)
                    {
                        if (frequency == 0)
                        {
                            woc_amt = Gp * frequency * ((Woc_Rate * (1 + (p / 100)) / 1000) + (q / 1000));
                        }
                        else
                        {

                            woc_amt = Gp * frequency * Cterm * ((Woc_Rate * (1 + (p / 100)) / 1000) + (q / 1000));
                        }


                        if (frequency == 12)
                        {
                            woc_amt = Convert.ToDouble((woc_amt * 0.0867));
                        }
                        else if (frequency == 4)
                        {
                            woc_amt = Convert.ToDouble((woc_amt * 0.26));
                        }
                        else if (frequency == 2)
                        {
                            woc_amt = Convert.ToDouble((woc_amt * 0.52));
                        }
                        else if (frequency == 1)
                        {
                            woc_amt = Convert.ToDouble(woc_amt * 1);
                        }

                        contribution1 = contribution1 + Math.Ceiling(woc_amt);
                    }


                    else
                    {


                        if (cmbwoc != 1)
                        {
                            if (frequency == 0)
                            {
                                woc_amt = Convert.ToDouble((Gp + Gp2) * frequency * (Woc_Rate / 1000));
                            }

                            else
                            {
                                woc_amt = Convert.ToDouble((Gp + Gp2) * frequency * Cterm * ((Woc_Rate * (1 + (p / 100)) / 1000) + (q / 1000)));
                            }


                            if (frequency == 12)
                            {
                                woc_amt = Convert.ToDouble((woc_amt * 0.0867));
                            }
                            else if (frequency == 4)
                            {
                                woc_amt = Convert.ToDouble((woc_amt * 0.26));
                            }
                            else if (frequency == 2)
                            {
                                woc_amt = Convert.ToDouble((woc_amt * 0.52));
                            }
                            else if (frequency == 1)
                            {
                                woc_amt = Convert.ToDouble(woc_amt * 1);
                            }
                            contribution1 = contribution1 + Math.Ceiling(woc_amt);
                        }



                        if (cmbwoc != 0)
                        {


                            if (frequency == 0)  // No waiver for single payment
                            {
                                woc_amt2 = Convert.ToDouble((Gp + Gp2) * frequency * (Woc_Rate2 / 1000));

                            }
                            else
                            {
                                woc_amt2 = Convert.ToDouble((Gp + Gp2) * frequency * Cterm * ((Woc_Rate2 * (1 + (p1 / 100)) / 1000) + (q1 / 1000)));
                            }

                            if (frequency == 12)
                            {
                                woc_amt2 = Convert.ToDouble((woc_amt2 * 0.0867));
                            }
                            else if (frequency == 4)
                            {
                                woc_amt2 = Convert.ToDouble((woc_amt2 * 0.26));
                            }
                            else if (frequency == 2)
                            {
                                woc_amt2 = Convert.ToDouble((woc_amt2 * 0.52));
                            }
                            else if (frequency == 1)
                            {
                                woc_amt2 = Convert.ToDouble(woc_amt2 * 1);
                            }

                            contribution2 = contribution2 + woc_amt2;
                        }


                    }
                }
                contribution1 = contribution1 + contribution2;

                Totalcontribution = Convert.ToInt32(System.Math.Ceiling(contribution1));


                return Totalcontribution;
            }
            catch(Exception ex)
            {

                return 0;
            }

        }


        public DataSet Medical(int age, double sum_value, string plan, string smoker)
        {
            try
            {
                DataSet dst = new DataSet();
                DBaccess obj_dbaccess = new DBaccess();
                string str = "";
                str = "select a.V_DOC_NAME from gnlu_documents_master a INNER JOIN gnlu_underwriting_rules b ON a.V_DOC_CODE = b.V_DOC_CODE where (" + sum_value + " between b.N_MIN_SA and b.N_MAX_SA) and (" + age + " between b.N_MIN_AGE and b.N_MAX_AGE)and b.v_status = 'A'and b.v_process = 'UW'and b.v_plri_code = '" + plan + "'and b.V_SMOKER = '" + smoker + "'order by N_MIN_FEE";
                dst = obj_dbaccess.FillDataSetMedical(str);
                return dst;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

     
    }
}
