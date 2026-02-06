using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;


namespace DAL
{
    public class DAO
    {

        #region CONEXION BD

        public static string Conexion = "\r\nSfE99rKkfexbkfpXMwlmR8T2ky7R8WF8nbWtnGMc4Gk0DMjZSBylFK7uug4sckKcFwTG+JCvGTBOHBSvN7IP0NeHKlFi8ZOuQ8ik32snr6ZmILlvO3V5CZI70+BjNJqX";

  
            public static string conexiondesencriptada {  get; set; }
        
        public static void Inicializar()
        {
             conexiondesencriptada = SeguridadSistemaDAL.con;
    }



    



        SqlConnection con = new SqlConnection(conexiondesencriptada);



        #endregion
        #region METODO ExecuteNonQuery
        public int ExecuteNonQuery(string sql)
        {
            try
            {
                SqlCommand pCommand = new SqlCommand(sql, con);
                con.Open();
                return pCommand.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State != ConnectionState.Closed)
                    con.Close();
            }
        }
        #endregion
        public string ExecuteScalar1(string sql)
        {
            try
            {
                SqlCommand pCommand = new SqlCommand(sql, con);
                con.Open();
                return pCommand.ExecuteScalar().ToString();

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State != ConnectionState.Closed)
                    con.Close();
            }
        }
        public int ExecuteScalar(string sql)
        {
            try
            {
                SqlCommand pCommand = new SqlCommand(sql, con);
                con.Open();
                return Convert.ToInt32(pCommand.ExecuteScalar());

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State != ConnectionState.Closed)
                    con.Close();
            }
        }

        #region METODO DataSet
        public DataSet ExecuteDataSet(string sql)
        {
            try
            {
                SqlDataAdapter mDa = new SqlDataAdapter(sql, con);
                DataSet mDs = new DataSet();
                mDa.Fill(mDs);
                return mDs;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State != ConnectionState.Closed)
                    con.Close();
            }

        }
        #endregion

        #region METODO ObtenerId
        public int ObtenerUltimoID(string pTabla)
        {
            try
            {
                SqlCommand pCommand = new SqlCommand("SELECT ISNULL(MAX(id" + pTabla + "),0) FROM " + pTabla, con);
                con.Open();
                return int.Parse(pCommand.ExecuteScalar().ToString());


            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (con.State != ConnectionState.Closed)
                    con.Close();
            }
        }
        #endregion
        #region METODO ExecuteDataTable
        public DataTable ExecuteDataTable(string sql)
        {
            try
            {
                using (SqlDataAdapter mDa = new SqlDataAdapter(sql, con))
                {
                    DataTable mDt = new DataTable();
                    mDa.Fill(mDt);
                    return mDt;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error en ExecuteDataTable: {ex.Message}", ex);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }
        #endregion

    } 
}
