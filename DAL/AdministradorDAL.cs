using BE;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class AdministradorDAL
    {
        public static int ObtenerIdAdministrador(string correo)
        {
            DAO D = new DAO();
            string consulta = " Select idAdministrador from Administrador where correo ='" + correo + "'";
            return D.ExecuteScalar(consulta);
        }

        #region ObtenerAdministrador
        public static DataSet Obtener(int idadm)
        {
            string consulta = "select nombre, apellido, direccion, FechaNac, correo, dni,fechaContratacion from Administrador where idAdministrador =" + idadm;

            DAO D = new DAO();

            DataSet ds = D.ExecuteDataSet(consulta);

            return ds;
        }
        #endregion

        public static int ActualizarUsuario(Administrador profesor)
        {
            string consulta = " UPDATE Administrador SET nombre = '" + profesor.Nombre + "', fechaContratacion = '" + profesor.FechaContratacion.ToString("yyyy-M-d") + "',  apellido = '" + profesor.apellido + "', correo = '" + profesor.correo + "',   direccion = '" + profesor.Direccion + "', dni = '" + profesor.Dni + "', FechaNac = '" + profesor.FechaNac.ToString("yyyy-M-d") + "' WHERE idAdministrador =" + profesor.IdAdministrador + ";";

            DAO d = new DAO();
            d.ExecuteNonQuery(consulta);
            SeguridadSistemaDAL.CalcularDigitVerif("Administrador", "idAdministrador");

            return d.ExecuteNonQuery(consulta);
        }

    }
}
