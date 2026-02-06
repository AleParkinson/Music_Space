using BE;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class ProfesorDAL
    {
        #region ProximoId
        static int mcod = 0 ;
        public static int ProximoId()
        {
            DAO d = new DAO();
            if (mcod == 0)
                mcod = d.ObtenerUltimoID("Profesor");
            mcod = mcod + 1;
            return mcod;
        }
        #endregion

        #region ObtenerIdProfesor

        public static int ObtenerIdProfesor(string correo)
        {
            DAO D = new DAO();
            string consulta = " Select idProfesor from Profesor where correo ='" + correo + "'";
            return D.ExecuteScalar(consulta);
        }
        #endregion
        #region ObtenerProfesor
        public static DataSet Obtener(int idProfesor)
        {
            string consulta = "select nombre, apellido, direccion, FechaNac, correo, dni,fechaContratacion from Profesor where idProfesor =" +idProfesor;

            DAO D = new DAO();

            DataSet ds = D.ExecuteDataSet(consulta);

            return ds;
        }
        #endregion

        #region Actualizar Profesor

        public static int ActualizarUsuario(Profesor profesor)
        {
            string consulta = " UPDATE Profesor SET nombre = '" + profesor.Nombre + "', fechaContratacion = '" + profesor.FechadeContratacion.ToString("yyyy-M-d") + "',  apellido = '" + profesor.apellido + "', correo = '" + profesor.correo + "',   direccion = '" + profesor.Direccion + "', dni = '" + profesor.Dni + "', FechaNac = '" + profesor.FechaNac.ToString("yyyy-M-d") + "' WHERE idProfesor =" + profesor.Id + ";";

            DAO d = new DAO();
            d.ExecuteNonQuery(consulta);
            SeguridadSistemaDAL.CalcularDigitVerif("Profesor", "idProfesor");

            return d.ExecuteNonQuery(consulta);
        }
        #endregion

        #region ProxidProfecurso
        static int mcod1 = 0;
        public static int ProximoIdProfCurso()
        {
            DAO d = new DAO();
            if (mcod1 == 0)
                mcod1 = d.ObtenerUltimoID("ProfesorCurso");
            mcod1 = mcod1 + 1;
            return mcod1;
        }
        #endregion

        #region AsociarProfeCurso

        public static int AltaProfeCurso(int idProfesor, int idCurso)
        {
            string con = "Insert Into ProfesorCurso (idProfesorCurso,idProfesor,idCurso) VALUES ("+ProximoIdProfCurso()+","+idProfesor+","+idCurso+")";
            DAO DAO = new DAO();
            return DAO.ExecuteNonQuery(con);
        }


        #endregion
        #region BajaProfeCurso
        public static int BajaProfeCurso(int idProfesor, int idcurso)
        {
            string con = "DELETE FROM ProfesorCurso\r\nWHERE idCurso = " + idcurso + " AND idProfesor =" + idProfesor;
            DAO DAO = new DAO();
            return DAO.ExecuteNonQuery(con);
        }
        #endregion

        #region Listar
        public static DataSet ListarProfesores()
        {
            string con = "SELECT idProfesor, nombre, especialidad, fechaContratacion, correo, direccion, dni, edad, FechaNac, apellido\r\nFROM Profesor;\r\n ";
            DAO d = new DAO();
            return d.ExecuteDataSet(con);
        }

        #endregion

        public static void AltaProfe(Profesor p)
        {
            // Calcular el próximo ID utilizando el método ProximoId()
            int nuevoId = ProximoId();

            // Crear la consulta para insertar un nuevo profesor
            string con = $"INSERT INTO Profesor (idProfesor, nombre, especialidad, fechaContratacion, correo, direccion, dni, edad, contrasena, FechaNac, apellido) " +
                         $"VALUES ({nuevoId}, '{p.Nombre}', '{p.especialidad}', '{p.FechadeContratacion.ToString("yyyy-M-d")}', '{p.correo}', '{p.Direccion}', '{p.Dni}', '{p.edad}', " +
                         $"'{p.Contrasena}', '{p.FechaNac.ToString("yyyy-M-d")}', '{p.apellido}')";

            DAO da = new DAO();
            da.ExecuteNonQuery(con);

            // Calcular el Dígito Verificador después de la inserción
            SeguridadSistemaDAL.CalcularDigitVerif("Profesor", "idProfesor");
        }
        public static void ActualizarProfesor(Profesor p)
        {
            // Crear la consulta para actualizar un profesor existente
            string con = $"UPDATE Profesor SET " +
                         $"nombre = '{p.Nombre}', " +
                         $"especialidad = '{p.especialidad}', " +
                         $"correo = '{p.correo}', " +
                         $"direccion = '{p.Direccion}', " +
                         $"dni = '{p.Dni}', " +
                         $"edad = '{p.edad}', " +
                         $"FechaNac = '{p.FechaNac.ToString("yyyy-M-d")}', " +
                         $"apellido = '{p.apellido}' " +
                         $"WHERE idProfesor = {p.Id}";


            DAO da = new DAO();
            da.ExecuteNonQuery(con);

            // Calcular el Dígito Verificador después de la actualización
            SeguridadSistemaDAL.CalcularDigitVerif("Profesor", "idProfesor");
        }

        public static void EliminarProfe(int idProfesor)
        {
            // Crear la consulta para eliminar un profesor
            string con = $"DELETE FROM Profesor WHERE idProfesor = {idProfesor}";

            DAO da = new DAO();
            da.ExecuteNonQuery(con);

            // Calcular el Dígito Verificador después de la eliminación
            SeguridadSistemaDAL.CalcularDigitVerif("Profesor", "idProfesor");
        }


    }
}
