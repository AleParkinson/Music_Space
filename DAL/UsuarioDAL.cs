using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BE;


namespace DAL
{
    public class UsuarioDAL
    {
        static int mcod;
        #region ProximoId
        public static int ProximoId()
        {
            DAO d = new DAO();
            if (mcod == 0)
                mcod = d.ObtenerUltimoID("Usuario");
            mcod = mcod + 1;
            return mcod;
        }
        #endregion



        #region Modificar
        public static void Modificar(int idespacio, int idvehiculo, int horaingreso)
        {
            DAO d = new DAO();
            string consulta = "UPDATE Espacio SET Espacio_Vehiculo = " + idvehiculo + " WHERE Espacio_Codigo = " + idespacio;
            d.ExecuteNonQuery(consulta);
            string consulta2 = "UPDATE  CocheraMovil SET CocheraMovil_HoraEntrada = " + horaingreso + " WHERE CocheraMovil_EspacioCodigo = " + idespacio;
            d.ExecuteNonQuery(consulta2);
        }
        #endregion

        #region Listar
        public static DataSet ListarUsuario(string rol, int idflia)
        {
            string tablaFamiliaRol = "Familia" + rol;
            string consulta = $@" 
        SELECT * FROM {rol}
        WHERE id" + rol + " NOT IN ( SELECT id" + rol + " FROM Familia" + rol + " WHERE idFamilia = " + idflia + ")";

            DAO D = new DAO();

            return D.ExecuteDataSet(consulta);
        }
        #endregion
        #region Listar
        public static DataSet Listar(string rol, int idflia)
        {
            string tablaFamiliaRol = "Familia" + rol;
            string consulta = $@"
        SELECT * FROM {rol}
        WHERE id{rol} IN (
            SELECT id{rol} FROM Familia" + rol + " WHERE idFamilia = " + idflia + ")";

            DAO D = new DAO();

            return D.ExecuteDataSet(consulta);
        }

        #endregion
        #region Alta
        public static int AltaUsuario(Usuario e)
        {

            DAO dAO = new DAO();
            e.idUsuario = ProximoId();
            string consulta = "INSERT INTO Usuario (idUsuario, nombre, apellido, direccion, fechaNac, correo, dni, contrasena)VALUES(" + e.idUsuario + ",'" + e.Nombre + "','" + e.apellido + "','" + e.Direccion + "','" + e.FechaNac.ToString("yyyy-M-d") + "','" + e.correo + "','" + e.Dni + "','" + e.Contrasena + "')";
            return dAO.ExecuteNonQuery(consulta);
        }
        #endregion
        public static void AltaUsuario(Profesor e)
        {
            ProfesorDAL.AltaProfe(e);
        }

        #region Identificar Usuario
        public static int IdentificarUsuario(string correologin)
        {
            DAO d = new DAO();

            // Consultas para identificar el tipo de usuario
            string consultaEstudiante = "SELECT COUNT(*) FROM Estudiante WHERE correo = '" + correologin + "'";
            string consultaProfesor = "SELECT COUNT(*) FROM Profesor WHERE correo = '" + correologin + "'";
            string consultaCoordinador = "SELECT COUNT(*) FROM Coordinador WHERE correo = '" + correologin + "'";
            string consultaAdministrador = "SELECT COUNT(*) FROM Administrador WHERE correo = '" + correologin + "'";

            // Ejecutar consultas
            int esEstudiante = d.ExecuteScalar(consultaEstudiante);
            int esProfesor = d.ExecuteScalar(consultaProfesor);
            int esCoordinador = d.ExecuteScalar(consultaCoordinador);
            int esAdministrador = d.ExecuteScalar(consultaAdministrador);

            // Identificar el rol del usuario
            if (esEstudiante == 1)
            {
                return -1; // Es un Estudiante
            }
            else if (esProfesor == 1)
            {
                return 0; // Es un Profesor
            }
            else if (esCoordinador == 1)
            {
                return 1; // Es un Coordinador
            }
            else if (esAdministrador == 1)
            {
                return 3; // Es un Administrador
            }
            else
            {
                return -2; // Usuario no encontrado
            }
        }
        #endregion

        #region Actualizar Contrasena
        public static int ActualizarContrasena(string correologin, int i, string contra)
        {
            DAO d = new DAO();


            if (i == 1) //coordinador
            {
                string consulta = " UPDATE Coordinador SET contrasena= '" + contra + "' WHERE correo='" + correologin + "'";
                return d.ExecuteNonQuery(consulta);

            }
            if (i == -1) //estudiante
            {
                string consulta = " UPDATE Estudiante SET contrasena= '" + contra + "' WHERE correo='" + correologin + "'";
                return d.ExecuteNonQuery(consulta);
            }
            if (i == 0) //profesor
            {
                string consulta = " UPDATE Profesor SET contrasena= '" + contra + "' WHERE correo='" + correologin + "'";
                return d.ExecuteNonQuery(consulta);
            }
            if (i == 3) //profesor
            {
                string consulta = " UPDATE Administrador SET contrasena= '" + contra + "' WHERE correo='" + correologin + "'";
                return d.ExecuteNonQuery(consulta);
            }
            else
            {
                return 2; //no tenemos nada

            }
        }
        #endregion

        #region LogIn
        public static DataSet IniciarSesion(string contra, string correo)
        {
            DAO dAO = new DAO();
            string query = "SELECT 'Estudiante' AS Tipo, correo, contrasena FROM Estudiante WHERE correo = '" + correo + "' " +
                 "UNION ALL " +
                 "SELECT 'Coordinador' AS Tipo, correo, contrasena FROM Coordinador WHERE correo = '" + correo + "' " +
                 "UNION ALL " +
                 "SELECT 'Profesor' AS Tipo, correo, contrasena FROM Profesor WHERE correo = '" + correo + "' " +
                 "UNION ALL " +
                 "SELECT 'Administrador' AS Tipo, correo, contrasena FROM Administrador WHERE correo = '" + correo + "'";
            return dAO.ExecuteDataSet(query);
        }
        #endregion



        public static void ActualizarUsuario(Profesor p)
        {
            ProfesorDAL.ActualizarProfesor(p);
        }

        public static void BajaUsuario(int mId)
        {
            ProfesorDAL.EliminarProfe(mId);
        }

        public static DataSet ListarUsuariosBloqueados()
        {
            string query = @"
        SELECT u.nombre, u.apellido, u.correo, u.dni, u.fechaNac, u.direccion
        FROM BloqueoUsuario b
        INNER JOIN (
            SELECT 'Estudiante' AS rol, nombre, apellido, correo, direccion, dni, fechaNac FROM Estudiante
            UNION
            SELECT 'Profesor' AS rol, nombre, apellido, correo, direccion, dni, fechaNac FROM Profesor
            UNION
            SELECT 'Coordinador' AS rol, nombre, apellido, correo, direccion, dni, fechaNac FROM Coordinador
            UNION
            SELECT 'Administrador' AS rol, nombre, apellido, correo, direccion, dni, fechaNac FROM Administrador
        ) u ON b.mail = u.correo
        WHERE b.bloqueado = 1";
            DAO d = new DAO();

            return d.ExecuteDataSet(query);

        }

        public static DataSet ListarUsuarios(string rol)
        {
            throw new NotImplementedException();
        }

        public static DataSet ListarUsuarios()
        {
            string query = @"
        SELECT idAdministrador AS IdUsuario, nombre, apellido, 'Administrador' AS Rol FROM Administrador
        UNION
        SELECT idProfesor AS IdUsuario, nombre, apellido, 'Profesor' AS Rol FROM Profesor
        UNION
        SELECT idCoordinador AS IdUsuario, nombre, apellido, 'Coordinador' AS Rol FROM Coordinador
        UNION
        SELECT idEstudiante AS IdUsuario, nombre, apellido, 'Estudiante' AS Rol FROM Estudiante";

            DAO dAO = new DAO();
            DataSet ds = dAO.ExecuteDataSet(query);
            return ds;
        }

        public static DataSet ListarUsuariosNoBloqueados()
        {
            string query = @"SELECT 'Administrador' AS TipoUsuario, a.correo, a.nombre, a.apellido, a.direccion, a.dni, a.FechaNac-- lista de columnas exactas de Administrador
FROM Administrador AS a
LEFT JOIN BloqueoUsuario AS b ON a.correo = b.mail
WHERE b.bloqueado = 0 OR b.mail IS NULL

UNION

SELECT 'Estudiante' AS TipoUsuario, e.correo, e.nombre, e.apellido, e.direccion, e.dni, e.FechaNac-- lista de columnas exactas de Estudiante
FROM Estudiante AS e
LEFT JOIN BloqueoUsuario AS b ON e.correo = b.mail
WHERE b.bloqueado = 0 OR b.mail IS NULL

UNION

SELECT 'Profesor' AS TipoUsuario, p.correo, p.nombre, p.apellido, p.direccion, p.dni, p.FechaNac-- lista de columnas exactas de Profesor
FROM Profesor AS p
LEFT JOIN BloqueoUsuario AS b ON p.correo = b.mail
WHERE b.bloqueado = 0 OR b.mail IS NULL

UNION

SELECT 'Coordinador' AS TipoUsuario, c.correo, c.nombre, c.apellido, c.direccion, c.dni, c.FechaNac-- lista de columnas exactas de Coordinador
FROM Coordinador AS c
LEFT JOIN BloqueoUsuario AS b ON c.correo = b.mail
WHERE b.bloqueado = 0 OR b.mail IS NULL"
            ;
            DAO d = new DAO();

            return d.ExecuteDataSet(query);
        }

        public static void EliminarUsuario(string correoEncriptado, string rol)
        {
            string query = "Delete " + rol + " from " + rol + " where correo = '" + correoEncriptado + "'";

            DAO d = new DAO();

            d.ExecuteNonQuery(query);
            SeguridadSistemaDAL.CalcularDigitVerif(rol, "id" + rol);


        }

        public static int ObtenerId(string correo, string rol)
        {
            string query = "Select id" + rol + " from " + rol + " where correo = '" + correo + "'";

            DAO d = new DAO();

            return d.ExecuteScalar(query);
        }

        public static void EliminarPatenteUsuario(int idusuario, string rol)
        {
            string query = "Delete Patente" + rol + " from Patente" + rol + " where id" + rol + " = " + idusuario;

            DAO d = new DAO();

            d.ExecuteNonQuery(query);
            SeguridadSistemaDAL.CalcularDigitVerif(rol, "id" + rol);
        }


        public static int VerificarBloqueado(string correo)
        {

            string query = "Select bloqueado from BloqueoUsuario Where mail = '" + correo + "'";
            
            DAO dAO = new DAO();
            return dAO.ExecuteScalar(query);
        }
    }
}
