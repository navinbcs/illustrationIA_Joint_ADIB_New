using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.OleDb;
//using Illustration_New.App_Code;

namespace WebIllustration.App_Code
{
    public class DBfuction : DBaccess
    {
        string str;
        string condition;
        int age;
        public string Illust_Version="1.2109.1";
        DBaccess ObjDBaccess;

     System.Random  objRandom = new System.Random((System.Int32)(System.DateTime.Now.Ticks % System.Int32.MaxValue));
 

        public DataTable GetDeatils()
        {
            try
            {
                DBaccess objReaddt = new DBaccess();
      
                 return objReaddt.Readtable(str);
            }
            catch
            {
                throw;
            }
        }

        public DataTable GetDeatil()
        {
            try
            {
                DBaccess objReaddt = new DBaccess();
      return objReaddt.ReadRow(str,condition);
            }
            catch
            {
                throw;
            }
        }

        public int GetRandomNumber(int Low = 1, int High=100)
        {
            return objRandom.Next(Low,High+1);
           
        }

        public int Cal_age(DateTime bday)
        {

            DateTime date_today = DateTime.Now.AddDays(3);

            int Tyear = date_today.Year;
            int TMon = date_today.Month;
            int TDay = date_today.Day;

            DateTime LDate = DateTime.Now;
            DateTime DDate;
            int Ddiff, Ldiff;
            int curr_age = 0;



            if (TMon > bday.Month)
            {
                Tyear = Tyear - 0;
            }
            else
            {
                if (TMon == bday.Month)
                {
                    if (TDay < bday.Day)
                    {
                        Tyear = Tyear - 1;
                    }

                    else
                    {
                        //    Tyear = Tyear ;
                    }

                }
                else
                {
                    Tyear = Tyear - 1;
                }

            }

            try
            {
               // LDate = DateTime.Parse(bday.Month + "/" + bday.Day + "/" + Tyear, System.Globalization.CultureInfo.InvariantCulture);


   if ((bday.Month.ToString()=="2") && (bday.Day.ToString()=="29"))
                {
                    LDate = DateTime.Parse("2" + "/" + "28" + "/" + Tyear, System.Globalization.CultureInfo.InvariantCulture);
       
                }
                else {

                LDate = DateTime.Parse(bday.Month + "/" + bday.Day + "/" + Tyear, System.Globalization.CultureInfo.InvariantCulture);
                }


            }
            catch
            {
                try
                {
                    LDate = DateTime.Parse(bday.Day + "/" + bday.Month + "/" + Tyear);
                }
                catch
                {
                 //   throw;
                }

            }



            DateTime newQE_Date;
            newQE_Date = DateTime.Parse(date_today.Month + "/" + date_today.Day + "/" + date_today.Year, System.Globalization.CultureInfo.InvariantCulture);
            Ldiff = ((TimeSpan)(newQE_Date - LDate)).Days;
            DDate = LDate.AddMonths(12);
            Ddiff = ((TimeSpan)(DDate- newQE_Date  )).Days;
            curr_age = (LDate.Year - bday.Year);

            if (Ldiff < Ddiff)
            {
               // curr_age = curr_age;
            }
            else
            {
                curr_age = curr_age + 1;
            }

            return curr_age;
        }

        public double growth_rate( int grw)
        {
            double v_grth = 0;
              v_grth  = (1 + ((grw/ 100))) ^ (1 / 12) - 1 ;
            return v_grth;
        }

public int getmin( string plancode, string currency, string  frequency)
{
    int minPrem=0;
    string str = "SELECT minPrem FROM Plan_min where plan_code='"+ plancode +"' AND curr='" + currency + "' and freq=" +frequency+"";
  minPrem= ObjDBaccess.getValueint(str);
        return minPrem ;

}

       
     
    }
}
