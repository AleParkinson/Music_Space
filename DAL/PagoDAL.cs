using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BE;

namespace DAL
{
    public class PagoDAL
    {
        #region BuscarPagos
        public static List<Pago> BuscarPagos(int id)
        {
            DAO d = new DAO();

            string con = "SELECT * FROM Pago Where idEstudiante = " + id;
            DAO D = new DAO();

            DataSet ds = D.ExecuteDataSet(con);

            List<Pago> list = new List<Pago>();
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {

                    Pago e = new Pago();
                    Valorizar(e, row);
                    if (e.idEstudiante == id)
                    {
                        list.Add(e);
                    }

                }
            }
            return list;
        }

        #endregion


        #region Declaraciones
        static int mcod;
        #endregion 
        #region Valorizar
        public static void Valorizar(Pago c, DataRow row)
        {
            c.id = int.Parse(row["idPago"].ToString()); // Agregar esta línea para asignar IdCurso
            c.metodo = row["MetododePago"].ToString();
            c.monto = float.Parse(row["monto"].ToString());
            c.idEstudiante = int.Parse(row["idEstudiante"].ToString());
            c.fecha = Convert.ToDateTime(row["fechaPago"]);
            c.idCurso = int.Parse(row["idCurso"].ToString());
        }
        #endregion

        #region VerificarPago

        public static int VerificarPago(int idCurso, int IdEstudiant)
        {
            string consulta = "SELECT COUNT(*) FROM Pago Where idEstudiante = " + IdEstudiant + " and idCurso = " + idCurso;

            DAO D = new DAO();  
            int e =D.ExecuteScalar (consulta);
            return e;

        }
        #endregion

        #region ProximoId
        public static int ProximoId()
        {
            DAO d = new DAO();
            if (mcod == 0)
                mcod = d.ObtenerUltimoID("Pago");
            mcod = mcod + 1;
            return mcod;
        }
        #endregion 

        #region AltaPago
        public static int AltaPago(Pago e)
        {

            DAO dAO = new DAO();
            e.id = ProximoId();
            
            string consulta = "INSERT INTO Pago (idPago, fechaPago, monto, idEstudiante, MetododePago, idCurso)VALUES(" + e.id + ",'" + e.fecha.ToString("yyyy-M-d") + "'," + e.monto + "," + e.idEstudiante + ",'" + e.metodo + "'," + e.idCurso +")";
            return dAO.ExecuteNonQuery(consulta);
        }
        #endregion 

    }
}
