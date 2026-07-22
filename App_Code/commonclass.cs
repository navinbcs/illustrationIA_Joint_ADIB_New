using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for commonclass
/// </summary>
public class commonclass
{
    public int PassLock ;
	public commonclass()
	{
		
       

	}

     public string ErrorMessage( int errorcode)
        {
            string Msg;
         if (errorcode ==1000)
         {
             Msg = "Please eneter a valid username/password";
             return Msg;

         }
         else if (errorcode == 1001)
         {
             Msg = "Please enter valid Email Address";
             return Msg;

         }
         else if (errorcode == 1002)
         {
             Msg = "Your Password has been reset, Please check your Email";
             return Msg;

         }

         else if (errorcode == 1004)
         {
             Msg = "Invalid Dates. Please check dates";
             return Msg;

         }

         else if (errorcode == 1005)
         {
             Msg = "No entries found";
             return Msg;

         }
         else if (errorcode == 1006)
         {
             Msg = "No Data to Export";
             return Msg;

         }
         else if (errorcode == 1007)
         {
             Msg = "Kindly enter the enquiry details*";
             return Msg;
         }

         else if (errorcode == 1008)
         {
             Msg = "Oops, Something Went Wrong While Displaying This Webpage. Kindly try after sometime.";
             return Msg;
         }
         else if (errorcode == 1010)
         {
             Msg = "Please enter correct Captcha text";
             return Msg;

         }
         else if (errorcode == 1011)
         {
             Msg = "The User is Locked . Please contact  selfesupport@salama.ae ";
             return Msg;

         }
         else if (errorcode == 1012)
         {
             Msg = "The User is Deactivated . Please contact selfesupport@salama.ae ";
             return Msg;

         }
         else
         {
             Msg = "";
             return Msg;
         }

           
        }

}