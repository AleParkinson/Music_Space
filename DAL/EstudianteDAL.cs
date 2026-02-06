using BE;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;


namespace DAL
{
    public class EstudianteDAL
    {
        #region Declaraciones
        static int mcod;
        SeguridadSistemaDAL segL = new SeguridadSistemaDAL();
        #endregion
        #region ProximoId
        public static int ProximoId()
        {
            DAO d = new DAO();
            if (mcod == 0)
                mcod = d.ObtenerUltimoID("Estudiante");
            mcod = mcod + 1;
            return mcod;
        }
        #endregion       
        #region CalculoLegajo
        public static int ProxLegajo()
        {
            DAO d = new DAO();
            if (mcod == 0)
                mcod = d.ObtenerUltimoID("Estudiante");
            mcod = mcod + 001;
            return mcod;
        }
        #endregion
        #region Alta
        public static void Alta(Estudiante e)
        {
            DAO dAO = new DAO();
            e.idUsuario = ProximoId();
            e.Numlegajo = ProxLegajo();


            string consulta = "INSERT INTO Estudiante (idEstudiante, nombre, apellido, direccion, FechaNac, correo, dni, contrasena,numLegajo)VALUES(" + e.idUsuario + ",'" + e.Nombre + "','" + e.apellido + "','" + e.Direccion + "','" + e.FechaNac.ToString("yyyy-M-d") + "','" + e.correo + "','" + e.Dni + "','" + e.Contrasena + "'," + e.Numlegajo + ")";
            dAO.ExecuteNonQuery(consulta);
            SeguridadSistemaDAL.CalcularDigitVerif("Estudiante","idEstudiante");

            
        }
        #endregion
        //public static int IniciarSesion(string correologin, string contrasena)
        //{
        //    DAO dAO = new DAO();
        //    string consulta = "SELECT correo,contrasena FROM Estudiante WHERE correo='" + correologin + "'";
        //    DAO D = new DAO();

        //    DataSet ds = D.ExecuteDataSet(consulta);

        //    if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
        //    {
        //        DataRow row = ds.Tables[0].Rows[0];
        //        string contrasenaAlmacenada = row["contrasena"].ToString();

        //        // Compara la contraseña proporcionada con la almacenada (asegúrate de que ambas estén correctamente codificadas o hasheadas)
        //        if (contrasena == contrasenaAlmacenada)
        //        {
        //            // Inicio de sesión exitoso
        //            return 1;
        //        }
        //        else
        //        {
        //            // Contraseña incorrecta
        //            return 0;
        //        }
        //    }
        //    else
        //    {
        //        // No se encontró el usuario
        //        return -1;
        //    }



        //}

        #region ObtenerIdEstudiante

        public static int ObtenerId(string correo)
        {
            DAO D = new DAO();
            string consulta = " Select idEstudiante from Estudiante where correo ='" + correo + "'";
            return D.ExecuteScalar(consulta);
        }
        #endregion

        #region ConfirmarInscripcion
        public static void ConfirmarInscripcion(int idEstudiante, int IdCurso, DateTime fecha, string Dia)
        {
            DAO dAO = new DAO();
            mcod = dAO.ObtenerUltimoID("EstudianteCurso") + 1;
            string consulta = "INSERT INTO EstudianteCurso (idEstudianteCurso, IdEstudiante, IdCurso, fechaInscripcion,diaCursada) Values (" + mcod + "," + idEstudiante + "," + IdCurso + "," + fecha.ToString("yyyy-M-d") + ",'" + Dia + "')";
            AsignarEvaluaciones(idEstudiante,IdCurso);
       
        }
        #endregion
        #region AsignarEvaluaciones
        private static void AsignarEvaluaciones(int idEstudiante,int idCurso)
        {
            DAO dAO = new DAO();

            // Obtener todas las evaluaciones existentes
            string consultaEvaluaciones = "SELECT idEvaluacion FROM Evaluacion Where idCurso = "+idCurso;
            DataTable evaluaciones = dAO.ExecuteDataTable(consultaEvaluaciones);

            foreach (DataRow row in evaluaciones.Rows)
            {
                int idEvaluacion = Convert.ToInt32(row["idEvaluacion"]);

                // Insertar en EvaluacionesAsignadas
                string insertar = $"INSERT INTO EvaluacionAsignada (idEstudiante, idEvaluacion,idCurso) VALUES ({idEstudiante}, {idEvaluacion},{idCurso})";
                dAO.ExecuteNonQuery(insertar);
            }
        }
        #endregion
        #region BajaCurso
        public static void EliminarAsociacionEstudianteCurso(int idEstudiante, int IdCurso)
        {
            DAO dAO = new DAO();
            string consulta = "Delete EstudianteCurso Where idEstudiante =" + idEstudiante + " AND idCurso =" + IdCurso;
            string con = "Delete EvaluacionAsignada Where idEstudiante = " + idEstudiante;
            dAO.ExecuteNonQuery(con);
            string actualizarCupo = "Update Curso SET cupoCurso = cupoCurso + 1 WHERE idCurso = " + IdCurso;
            dAO.ExecuteNonQuery(actualizarCupo);
          
        }
        #endregion
        #region ValidarEstudiante
        public static int ValidarEstudiante(int idEstudiante, int idcurso)
        {
            DAO d = new DAO();
            string consulta = "SELECT COUNT(*) From EstudianteCurso Where idCurso = " + idcurso + " and idEstudiante = " + idEstudiante;
            return d.ExecuteScalar(consulta);
        }
        #endregion

        #region ObtenerEstudiante

        public static DataSet Obtener(int idEstudiante)
        {
            string consulta = "select nombre, apellido, direccion, FechaNac, correo, dni, numLegajo from Estudiante where idEstudiante =" + idEstudiante;
            DAO D = new DAO();
            
            DataSet ds = D.ExecuteDataSet(consulta);

            return ds;
        }
        #endregion   
        //CONSULTA  


        #region ActualizarEstudiante

        public static void ActualizarUsuario(Estudiante e)
        {
            //string digito = SeguridadSistemaDAL.digito(e.Id + e.Nombre + e.Numlegajo + e.apellido + e.correo + e.Direccion + e.Dni + e.FechaNac + e.Contrasena,"Estudiante");

            string consulta = " UPDATE Estudiante SET nombre = '"+e.Nombre+"', numLegajo = '" +e.Numlegajo+"',  apellido = '"+e.apellido+"', correo = '"+e.correo+"',   direccion = '"+e.Direccion+"', dni = '"+e.Dni+"', FechaNac = '"+e.FechaNac.ToString("yyyy-M-d") + "' WHERE idEstudiante ="+ e.Id+";";
      
            DAO d = new DAO();
            d.ExecuteNonQuery(consulta);

            SeguridadSistemaDAL.CalcularDigitVerif("Estudiante","idEstudiante");


        }
        #endregion
    }



}