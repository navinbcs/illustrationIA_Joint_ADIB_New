using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.OleDb;
using System.Data;
using WebIllustration;
/// <summary>
/// Summary description for Capital
/// </summary>
/// 
namespace WebIllustration.App_Code
{
    public class Capital : DBaccess
    {
        public Capital()
        {
            //
            // TODO: Add constructor logic here
            //
        }

        public DataSet dst;
        public double pmv_day1, pmv_Year1, pmv_Year2, pmv_Year3, pmv_Year4, pmv_Year5;
        public double accidental_benefit, accidental_benefit1, accidental_benefit2, accidental_benefit3, accidental_benefit4, accidental_benefit5;
        public double redemption, redemption1, redemption2, redemption3, redemption4, redemption5;
        public double aquisition_charge = 7.6/100;
        public double family_benefit;

        public DataSet Calculate(double contribution, int growth)
        {
            dst = new DataSet();
            if (contribution > 3600000)
            {
                contribution = 3600000;
            }
            else
            {
                family_benefit = contribution;
            }


            DataTable dt = new DataTable();
            dt.Clear();
            dt.Columns.Add("PMV");
            dt.Columns.Add("Accidental");
            dt.Columns.Add("Redemption");

            //Day 1
                pmv_day1 = contribution * (1 - aquisition_charge);
                accidental_benefit = pmv_day1 + family_benefit;
                redemption = (82.5 / 100) * contribution;

                DataRow dr = dt.NewRow();
                dr["PMV"] = pmv_day1.ToString("#,##0");
                dr["Accidental"] = accidental_benefit.ToString("#,##0");
                dr["Redemption"] = redemption.ToString("#,##0");
                dt.Rows.Add(dr);


            //Year 1
                pmv_Year1 = pmv_day1 + (pmv_day1 * growth/100);
                accidental_benefit1 = pmv_Year1 + family_benefit;
                redemption1 =.85 * contribution;

                dr = dt.NewRow();
                dr["PMV"] = pmv_Year1.ToString("#,##0");
                dr["Accidental"] = accidental_benefit1.ToString("#,##0");
                dr["Redemption"] = redemption1.ToString("#,##0");
                dt.Rows.Add(dr);

            //Year 2
                pmv_Year2 = Math.Round(pmv_Year1 + (pmv_Year1 * growth/100));
                accidental_benefit2 = pmv_Year2 + family_benefit;
                redemption2 = .875 * contribution;

                dr = dt.NewRow();
                dr["PMV"] = pmv_Year2.ToString("#,##0");
                dr["Accidental"] = accidental_benefit2.ToString("#,##0");
                dr["Redemption"] = redemption2.ToString("#,##0");
                dt.Rows.Add(dr);

            //Year 3
                pmv_Year3 = pmv_Year2 + (pmv_Year2 * growth/100);
                accidental_benefit3 = pmv_Year3 + family_benefit;
                redemption3 = .9 * contribution;

                dr = dt.NewRow();
                dr["PMV"] = pmv_Year3.ToString("#,##0");
                dr["Accidental"] = accidental_benefit3.ToString("#,##0");
                dr["Redemption"] = redemption3.ToString("#,##0");
                dt.Rows.Add(dr);

            //Year 4
                pmv_Year4 = pmv_Year3 + (pmv_Year3 * growth/100);
                accidental_benefit4 = pmv_Year4 + family_benefit;
                redemption4 = .925  * contribution;

                dr = dt.NewRow();
                dr["PMV"] = pmv_Year4.ToString("#,##0");
                dr["Accidental"] = accidental_benefit4.ToString("#,##0");
                dr["Redemption"] = redemption4.ToString("#,##0");
                dt.Rows.Add(dr);

            //Year 5
                pmv_Year5 = pmv_Year4 + (pmv_Year4 * growth/100);
                accidental_benefit5 = pmv_Year5 + family_benefit;
                redemption5 = .95 * contribution;

                dr = dt.NewRow();
                dr["PMV"] = pmv_Year5.ToString("#,##0");
                dr["Accidental"] = accidental_benefit5.ToString("#,##0");
                dr["Redemption"] = redemption5.ToString("#,##0");
                dt.Rows.Add(dr);


                dst.Tables.Add(dt);
                return dst;
        }
        
    }
}