using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Data.OleDb;
using System.Web;
using System.Configuration;

namespace WebIllustration.App_Code
{
    public class DBaccess
    {
        OleDbConnection con = new OleDbConnection();
        OleDbConnection con2 = new OleDbConnection();
        OleDbConnection con3 = new OleDbConnection();
        OleDbConnection con4 = new OleDbConnection();
        OleDbConnection con_SQL = new OleDbConnection();
        OleDbConnection conSQL = new OleDbConnection();

        string appPath = HttpContext.Current.Server.MapPath("~/App_Data");
         OleDbCommand cmd;
         string ConString, ConString2, ConString3, ConString4;
 
        DataTable dt = new DataTable();
        OleDbDataAdapter oledbAdapter;
        DataSet ds ;
        public OleDbTransaction transaction;
        public DBaccess()
        {
            ConString = ConfigurationManager.ConnectionStrings["SqlDBCon"].ConnectionString;
            string DBAccess_JetOLEDB = ConfigurationManager.ConnectionStrings["Microsoft_Jet_OLEDB"].ConnectionString;


            // ConString4 = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + appPath + "\\DB\\dbhemaya.mdb;Jet OLEDB:Database Password=orcl";
            ConString4 = DBAccess_JetOLEDB + appPath + "\\DB\\dbhemaya.mdb;Jet OLEDB:Database Password=orcl";
            con4.ConnectionString = ConString4;


           con.ConnectionString = ConString;
           con_SQL.ConnectionString = ConString;
           conSQL.ConnectionString = ConString;



           //ConString2 = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + appPath + "\\DB\\hyat.mdb;Jet OLEDB:Database Password=orcl";
            ConString2 = DBAccess_JetOLEDB + appPath + "\\DB\\hyat.mdb;Jet OLEDB:Database Password=orcl";
           con2.ConnectionString = ConString2;
           
            //ConString3 = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + appPath + "\\DB\\newMedical.mdb;Jet OLEDB:Database Password=orcl";
            ConString3 = DBAccess_JetOLEDB + appPath + "\\DB\\newMedical.mdb;Jet OLEDB:Database Password=orcl";
           con3.ConnectionString = ConString3;




        }
        //*************************************************
        public void openConnection()
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }

            con.Open();
            transaction = con.BeginTransaction();
        }
        //*************************************************
        public void closeConnection()
        {
            transaction.Commit();
            con.Close();
        }
        //*************************************************
        public void errorTransaction()
        {
            transaction.Rollback();
            con.Close();
        }

//**************************************************
        public DataTable Readtable(string str)
        {
           
            if (ConnectionState.Closed == con.State)
                con.Open();
            OleDbCommand cmd = new OleDbCommand(str, con);
            try
            {
               OleDbDataReader rd = cmd.ExecuteReader();
                dt.Load(rd);
                cmd.Dispose();
                con.Close();
                return dt;
            }
            catch
            {
                cmd.Dispose();
                con.Close();
                throw;
            }
        }
        //**************************************************

        public DataTable ReadRow( string str ,  string condition)
        {
            con.ConnectionString = ConString;
            ConnectionState conState = con.State;
            if (ConnectionState.Closed == con.State)
                con.Open();
            OleDbCommand cmd = new OleDbCommand(str + " where " + condition , con);
            try
            {
                dt = new DataTable();
                OleDbDataReader rd = cmd.ExecuteReader();
                dt.Load(rd);
                cmd.Dispose();
                con.Close();
                return dt;
               
            }
            catch
            {
                cmd.Dispose();
                con.Close();
                throw;
            }
        }
        //**************************************************

        public Boolean InsertData(string str)
        {

            try
            {
            
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
       
                con.Open();

                cmd = new OleDbCommand(str, con);

                cmd.ExecuteNonQuery();

                cmd.Dispose();

                con.Close();

                return true;

            }

            catch
            {
                cmd.Dispose();
                con.Close();
                return false;

            }

        }
        //**************************************************************

        public DataSet viewData(string str , string condition)
        {
            try
            {
                   if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }

                con.Open();

                oledbAdapter = new OleDbDataAdapter(str, con);
                oledbAdapter.Fill(ds);
                oledbAdapter.Dispose();
                con.Close();
                return ds;
            }
            catch
            {
                oledbAdapter.Dispose();
                con.Close();
                throw;
            }

        
        }
//****************************************************

        public DataSet viewDataset4(string str)
        {
            try
            {
                if (con4.State == ConnectionState.Open)
                {
                    con4.Close();
                }

                con4.Open();

                oledbAdapter = new OleDbDataAdapter(str, con4);
                ds = new DataSet();
                oledbAdapter.Fill(ds);
                oledbAdapter.Dispose();
                con4.Close();
                return ds;
            }
            catch
            {
                oledbAdapter.Dispose();
                con4.Close();
                throw;
            }


        }


        public DataSet viewDataset(string str)
        {
            try
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }

                con.Open();

                oledbAdapter = new OleDbDataAdapter(str, con);
                ds= new DataSet();
                oledbAdapter.Fill(ds);
                oledbAdapter.Dispose();
                con.Close();
                return ds;
            }
            catch
            {
                oledbAdapter.Dispose();
                con.Close();
                throw;
            }


        }



        public DataSet viewDatasetSQL2(string str)
        {
            try
            {
                if (con_SQL.State == ConnectionState.Open)
                {
                    con_SQL.Close();
                }

                con_SQL.Open();

                oledbAdapter = new OleDbDataAdapter(str, con_SQL);
                ds = new DataSet();
                oledbAdapter.Fill(ds);
                oledbAdapter.Dispose();
                con_SQL.Close();
                return ds;
            }
            catch
            {
                oledbAdapter.Dispose();
                con_SQL.Close();
                throw;
            }


        }
      
        //****************************************************
        public DataSet viewDataset2(string str)
        {
            try
            {
                if (con2.State == ConnectionState.Open)
                {
                    con2.Close();
                }

                con2.Open();

                oledbAdapter = new OleDbDataAdapter(str, con2);
                ds = new DataSet();
                oledbAdapter.Fill(ds);
                oledbAdapter.Dispose();
                con.Close();
                return ds;
            }
            catch
            {
                oledbAdapter.Dispose();
                con2.Close();
                throw;
            }


        }
        //**

        public DataSet viewDatasetSQL(string str)
        {
            try
            {
                if (conSQL.State == ConnectionState.Open)
                {
                    conSQL.Close();
                }

                conSQL.Open();

                oledbAdapter = new OleDbDataAdapter(str, conSQL);
                ds = new DataSet();
                oledbAdapter.Fill(ds);
                oledbAdapter.Dispose();
                conSQL.Close();
                return ds;
            }
            catch
            {
                oledbAdapter.Dispose();
                conSQL.Close();
                throw;
            }


        }


        protected DataSet FillData(string str, string sTable)
        {
           cmd = new OleDbCommand(str, con, transaction);
            oledbAdapter = new OleDbDataAdapter(cmd);
            ds = new DataSet();
            oledbAdapter.Fill(ds, sTable);
            return ds;
        }
        //****************************************************



        //****************************************************

        public DataSet FillDataSet(string str)
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }

            con.Open();
            cmd = new OleDbCommand(str, con);
            oledbAdapter = new OleDbDataAdapter(cmd);
            ds = new DataSet();
            oledbAdapter.Fill(ds);
            con.Close();
            cmd.Cancel();
            return ds;
        }
        //****************************************************

        public DataSet FillDataSet4(string str)
        {
            if (con4.State == ConnectionState.Open)
            {
                con4.Close();
            }

            con4.Open();
            cmd = new OleDbCommand(str, con4);
            oledbAdapter = new OleDbDataAdapter(cmd);
            ds = new DataSet();
            oledbAdapter.Fill(ds);
            con4.Close();
            cmd.Cancel();
            return ds;
        }


        public DataSet FillDataSetMedical(string str)
        {
            if (con3.State == ConnectionState.Open)
            {
                con3.Close();
            }

            con3.Open();
            cmd = new OleDbCommand(str, con3);
            oledbAdapter = new OleDbDataAdapter(cmd);
            ds = new DataSet();
            oledbAdapter.Fill(ds);
            con3.Close();
            cmd.Cancel();
            return ds;
        }
        //****************************************************

        public DataSet FillDataSet2(string str)
        {
            if (con2.State == ConnectionState.Open)
            {
                con2.Close();
            }

            con2.Open();
            cmd = new OleDbCommand(str, con2);
            oledbAdapter = new OleDbDataAdapter(cmd);
            ds = new DataSet();
            oledbAdapter.Fill(ds);
            con2.Close();
            cmd.Cancel();
            return ds;
        }
        //****************************************************
        protected OleDbDataReader setDataReader(string str)
        {

            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }

            con.Open();
            cmd = new OleDbCommand(str, con);
      //  cmd.CommandTimeout = 300;
            OleDbDataReader rtnReader;
            rtnReader = cmd.ExecuteReader();
            con.Close();
            rtnReader.Close();
            rtnReader.Dispose();
            return rtnReader;
           
        } 

        //***********************************


        public string getValuestr(string str)
        {
//string str = "SELECT " + val + " FROM " + tbl + " WHERE " + condition;
            OleDbDataReader dr = setDataReader(str);
            string sValue = "";
            dr.Read();
            if (dr.HasRows == true)
            {
                sValue = ((dr[0].ToString().Trim() == "Null" || dr[0].ToString().Trim() == "") ? "" : dr[0].ToString().Trim());
            }
            else sValue = "";
            dr.Close();
            dr.Dispose();
            return sValue;
        }


        public int getValueint(string str)
        {
            //string str = "SELECT " + val + " FROM " + tbl + " WHERE " + condition;

            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }

            con.Open();
            cmd = new OleDbCommand(str, con);
            OleDbDataReader dr1 = setDataReader(str);
            int sValue = 0;
                     dr1.Read();
            if (dr1.HasRows == true)
            {
                sValue = Convert.ToInt32(dr1[0]);
            }
            else sValue = 0;
            dr1.Close();
            dr1.Dispose();
            return sValue;
        }



        public double getValuedouble(string str)
        {
            //string str = "SELECT " + val + " FROM " + tbl + " WHERE " + condition;

            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }

            con.Open();
            cmd = new OleDbCommand(str, con);
            //OleDbDataReader dr1 = setDataReader(str);

            OleDbDataReader dr1 = cmd.ExecuteReader();
            double sValue = 0;
            try
            { dr1.Read(); }
            catch
            { }
            if (dr1.HasRows == true)
            {
                sValue = Convert.ToDouble(dr1[0]);
            }
            else sValue = 0;
            dr1.Close();
            con.Close();
            dr1.Dispose();
            return sValue;
        }


    }

    class DBaccess_Hyat
    {
            OleDbConnection con = new OleDbConnection();


            OleDbConnection conSQL = new OleDbConnection();

     

            string appPath = HttpContext.Current.Server.MapPath("~/App_Data");
         OleDbCommand cmd;
       string ConString;
       string ConStringSQL;
 
        DataTable dt = new DataTable();
        OleDbDataAdapter oledbAdapter;
        DataSet ds ;
        public OleDbTransaction transaction;
        public DBaccess_Hyat()
        {
            //  ConString = ConfigurationManager.ConnectionStrings["SqlDBCon"].ConnectionString;
            //con.ConnectionString = ConString;
            string DBAccess_JetOLEDB = ConfigurationManager.ConnectionStrings["Microsoft_Jet_OLEDB"].ConnectionString;
            ConString = DBAccess_JetOLEDB + appPath + "\\DB\\hyat.mdb;Jet OLEDB:Database Password=orcl";
            con.ConnectionString = ConString;


           ConStringSQL = ConfigurationManager.ConnectionStrings["SqlDBCon"].ConnectionString;
           conSQL.ConnectionString = ConStringSQL;
  
        }
        public DataSet viewData(string str, string condition)
        {
            try
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }

                con.Open();

                oledbAdapter = new OleDbDataAdapter(str, con);
                oledbAdapter.Fill(ds);
                oledbAdapter.Dispose();
                con.Close();
                return ds;
            }
            catch
            {
                oledbAdapter.Dispose();
                con.Close();
                throw;
            }


        }


        public DataSet viewDataset(string str)
        {
            try
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }

                con.Open();

                oledbAdapter = new OleDbDataAdapter(str, con);
                ds = new DataSet();
                oledbAdapter.Fill(ds);
                oledbAdapter.Dispose();
                con.Close();
                return ds;
            }
            catch
            {
                oledbAdapter.Dispose();
                con.Close();
                throw;
            }


        }



        public DataSet viewDatasetSQL(string str)
        {
            try
            {
                if (conSQL.State == ConnectionState.Open)
                {
                    conSQL.Close();
                }

                conSQL.Open();

                oledbAdapter = new OleDbDataAdapter(str, conSQL);
                ds = new DataSet();
                oledbAdapter.Fill(ds);
                oledbAdapter.Dispose();
                conSQL.Close();
                return ds;
            }
            catch
            {
                oledbAdapter.Dispose();
                conSQL.Close();
                throw;
            }


        }


        //****************************************************
        protected OleDbDataReader setDataReader(string str)
        {

            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }

            con.Open();
            cmd = new OleDbCommand(str, con);
            //  cmd.CommandTimeout = 300;
            OleDbDataReader rtnReader;
            rtnReader = cmd.ExecuteReader();
            con.Close();
            rtnReader.Close();
            rtnReader.Dispose();
            return rtnReader;

        }

        //***********************************


        public string getValuestr(string str)
        {
            //string str = "SELECT " + val + " FROM " + tbl + " WHERE " + condition;
            OleDbDataReader dr = setDataReader(str);
            string sValue = "";
            dr.Read();
            if (dr.HasRows == true)
            {
                sValue = ((dr[0].ToString().Trim() == "Null" || dr[0].ToString().Trim() == "") ? "" : dr[0].ToString().Trim());
            }
            else sValue = "";
            dr.Close();
            dr.Dispose();
            return sValue;
        }


        public int getValueint(string str)
        {
            //string str = "SELECT " + val + " FROM " + tbl + " WHERE " + condition;

            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }

            con.Open();
            cmd = new OleDbCommand(str, con);
            OleDbDataReader dr1 = setDataReader(str);
            int sValue = 0;
            dr1.Read();
            if (dr1.HasRows == true)
            {
                sValue = Convert.ToInt32(dr1[0]);
            }
            else sValue = 0;
            dr1.Close();
            dr1.Dispose();
            return sValue;
        }

   
    }



  public  class DBaccess_Idikhar
    {
        OleDbConnection con = new OleDbConnection();
        OleDbConnection conSQL = new OleDbConnection();

        string appPath = HttpContext.Current.Server.MapPath("~/App_Data");
        OleDbCommand cmd;
        string ConString;
        string ConStringSQL;

        DataTable dt = new DataTable();
        OleDbDataAdapter oledbAdapter;
        DataSet ds;
        public OleDbTransaction transaction;
        public DBaccess_Idikhar()
        {
            //ConString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + appPath + "\\DB\\spdb.mdb;Jet OLEDB:Database Password=orcl";
            string DBAccess_JetOLEDB = ConfigurationManager.ConnectionStrings["Microsoft_Jet_OLEDB"].ConnectionString;

            ConString = DBAccess_JetOLEDB + appPath + "\\DB\\spdb.mdb;Jet OLEDB:Database Password=orcl";
            con.ConnectionString = ConString;
            ConStringSQL = ConfigurationManager.ConnectionStrings["SqlDBCon"].ConnectionString;

            conSQL.ConnectionString = ConStringSQL;
  

        }
        public DataSet viewData(string str, string condition)
        {
            try
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }

                con.Open();

                oledbAdapter = new OleDbDataAdapter(str, con);
                oledbAdapter.Fill(ds);
                oledbAdapter.Dispose();
                con.Close();
                return ds;
            }
            catch
            {
                oledbAdapter.Dispose();
                con.Close();
                throw;
            }


        }


        public DataSet viewDataset(string str)
        {
            try
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }

                con.Open();

                oledbAdapter = new OleDbDataAdapter(str, con);
                ds = new DataSet();
                oledbAdapter.Fill(ds);
                oledbAdapter.Dispose();
                con.Close();
                return ds;
            }
            catch
            {
                oledbAdapter.Dispose();
                con.Close();
                throw;
            }


        }



        public DataSet viewDatasetSQL(string str)
        {
            try
            {
                if (conSQL.State == ConnectionState.Open)
                {
                    conSQL.Close();
                }

                conSQL.Open();

                oledbAdapter = new OleDbDataAdapter(str, conSQL);
                ds = new DataSet();
                oledbAdapter.Fill(ds);
                oledbAdapter.Dispose();
                conSQL.Close();
                return ds;
            }
            catch
            {
                oledbAdapter.Dispose();
                conSQL.Close();
                throw;
            }


        }

        //****************************************************
        protected OleDbDataReader setDataReader(string str)
        {

            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }

            con.Open();
            cmd = new OleDbCommand(str, con);
            //  cmd.CommandTimeout = 300;
            OleDbDataReader rtnReader;
            rtnReader = cmd.ExecuteReader();
            con.Close();
            rtnReader.Close();
            rtnReader.Dispose();
            return rtnReader;

        }

        //***********************************


        public string getValuestr(string str)
        {
            //string str = "SELECT " + val + " FROM " + tbl + " WHERE " + condition;
            OleDbDataReader dr = setDataReader(str);
            string sValue = "";
            dr.Read();
            if (dr.HasRows == true)
            {
                sValue = ((dr[0].ToString().Trim() == "Null" || dr[0].ToString().Trim() == "") ? "" : dr[0].ToString().Trim());
            }
            else sValue = "";
            dr.Close();
            dr.Dispose();
            return sValue;
        }


        public int getValueint(string str)
        {
            //string str = "SELECT " + val + " FROM " + tbl + " WHERE " + condition;

            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }

            con.Open();
            cmd = new OleDbCommand(str, con);
            //OleDbDataReader dr1 = setDataReader(str);
            
            OleDbDataReader dr1 = cmd.ExecuteReader();
            int sValue = 0;
            try
            { dr1.Read(); }
            catch
            { }
            if (dr1.HasRows == true)
            {
                sValue = Convert.ToInt32(dr1[0]);
            }
            else sValue = 0;
            dr1.Close();
            con.Close();
            dr1.Dispose();
            return sValue;
        }


        public double getValuedouble(string str)
        {
            //string str = "SELECT " + val + " FROM " + tbl + " WHERE " + condition;

            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }

            con.Open();
            cmd = new OleDbCommand(str, con);
            //OleDbDataReader dr1 = setDataReader(str);

            OleDbDataReader dr1 = cmd.ExecuteReader();
            double sValue = 0;
            try
            { dr1.Read(); }
            catch
            { }
            if (dr1.HasRows == true)
            {
                sValue = Convert.ToDouble(dr1[0]);
            }
            else sValue = 0;
            dr1.Close();
            con.Close();
            dr1.Dispose();
            return sValue;
        }

    }
}
