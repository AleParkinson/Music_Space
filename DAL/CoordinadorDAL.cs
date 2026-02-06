using BE;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class CoordinadorDAL
    {
        #region ProximoId
        static int mcod = 0;
        public static int ProximoId()
        {
            DAO d = new DAO();
            if (mcod == 0)
                mcod = d.ObtenerUltimoID("Coordinador");
            mcod = mcod + 1;
            return mcod;
        }
        #endregion

        #region ObtenerIdCoordinador

        public static int ObtenerIdCoordinador(string correo)
        {
            DAO D = new DAO();
            string consulta = " Select idCoordinador from Coordinador where correo ='" + correo + "'";
            return D.ExecuteScalar(consulta);
        }
        #endregion
        #region ObtenerCoordinador
        public static DataSet Obtener(int idCoordinador)
        {
            string consulta = "select nombre, apellido, direccion, FechaNac, correo, dni from Coordinador where idCoordinador =" + idCoordinador;

            DAO D = new DAO();

            DataSet ds = D.ExecuteDataSet(consulta);

            return ds;
        }
        #endregion

        #region Actualizar Coordinador

        public static int ActualizarUsuario(Coordinador coordi)
        {
            string consulta = " UPDATE Coordinador SET nombre = '" + coordi.Nombre +"',  apellido = '" + coordi.apellido + "', correo = '" + coordi.correo + "',   direccion = '" + coordi.Direccion + "', dni = '" + coordi.Dni + "', FechaNac = '" + coordi.FechaNac.ToString("yyyy-M-d") + "' WHERE idCoordinador = " + coordi.Id;

            DAO d = new DAO();
            d.ExecuteNonQuery(consulta);
            SeguridadSistemaDAL.CalcularDigitVerif("Coordinador", "idCoordinador");

            return d.ExecuteNonQuery(consulta);
        }
        #endregion
    }
}
