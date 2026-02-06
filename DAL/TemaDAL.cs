using BE;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class TemaDAL
    {
        #region Alta Tema
        public static int AltaTema(Tema t)
        {
            DAO D = new DAO();
            string consulta = "INSERT INTO Tema (idTema, descripcion, nombre, idCurso, idCoordinador) " +
                              "VALUES (" + t.IdTema + ", '" + t.Descripcion + "', '" + t.Nombre + "', " + t.idcurso + ", " + t.idcoordinador + ")";

            return D.ExecuteNonQuery(consulta);

        }
        #endregion
        #region Listar
        public static List<Tema> ListarTemasCursos(int id)
        {
            string consulta = "SELECT idTema, nombre, descripcion from Tema WHERE idCurso =" + id;

            DAO D = new DAO();

            DataSet ds = D.ExecuteDataSet(consulta);

            List<Tema> list = new List<Tema>();
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    Tema e = new Tema();
                    Valorizar(e, row);
                    list.Add(e);
                }
            }
            return list;
        }

        public static int ProximoId()
        {
            throw new NotImplementedException();
        }

        #endregion
        #region Valorizar
        public static void Valorizar( Tema c, DataRow row)
        {
            c.IdTema = int.Parse(row["idTema"].ToString());
            c.Nombre = row["nombre"].ToString();
            c.Descripcion = row["descripcion"].ToString();
        }
        #endregion



        #region ProximoId
        static int mcod = 0;
        public static int ProximoId1()
        {
            DAO d = new DAO();
            if (mcod == 0)
                mcod = d.ObtenerUltimoID("Tema");
            mcod = mcod + 1;
            return mcod;
        }
        #endregion


        #region ActualizarTema
        public static int ActualizarTema(Tema t)
        {
            DAO D = new DAO();
            string consulta = "UPDATE Tema SET " +
                              "descripcion = '" + t.Descripcion + "', " +
                              "nombre = '" + t.Nombre + "', " +
                              "idCurso = " + t.idcurso + ", " +
                              "idCoordinador = " + t.idcoordinador + " " +
                              "WHERE idTema = " + t.IdTema;

            return D.ExecuteNonQuery(consulta);

        }

        #endregion

        #region Eliminar

        public static int BajaTema(int id)
        {
            string consulta = "Delete Tema where IdTema = " + id;
            DAO D = new DAO();
            return D.ExecuteNonQuery(consulta);
        }
        #endregion
    }
}
