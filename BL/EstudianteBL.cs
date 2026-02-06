using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BE;
using DAL;
using System.Data;
using System.Runtime.Remoting.Messaging;


namespace BL
{
   public class EstudianteBL:UsuarioBL
    {
        SeguridadSistemaBL s = new SeguridadSistemaBL();
        public void Alta(Estudiante e)
        {
            EstudianteDAL.Alta(e);

        }
        public int ObtenerIdEstudiante(string correologin)
        {
            byte[] key = Encoding.UTF8.GetBytes("EstaEsUnaClaveSegura!");

            byte[] ivcorreo = new byte[16];
            string correo = s.Cifrado(correologin, key, ivcorreo);

            return  EstudianteDAL.ObtenerId(correo);
        }
        #region ConfirmarInscripcion

        public void ConfirmarInscripcion(int idEstudiante, int IdCurso, DateTime fecha, string Dia) 
        {
            EstudianteDAL.ConfirmarInscripcion(idEstudiante,IdCurso,fecha,Dia);
        }
        #endregion
        #region Validar
        public int ConsultarEstudiante(int idEstudiante, int idcurso)
        {
            return EstudianteDAL.ValidarEstudiante(idEstudiante, idcurso);
        }
        #endregion
        #region ObtenerEstudiante
        public Estudiante Obtener(int idEstudiante) 
        {
            DataSet ds = EstudianteDAL.Obtener(idEstudiante);
            Estudiante e = new Estudiante();
           
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                DataRow row = ds.Tables[0].Rows[0]; // Obtener la primera fila de la tabla

                Valorizar(e, row,s);

            }
            return e;
        }
        #region Valorizar
        public static void Valorizar(Estudiante c, DataRow row, SeguridadSistemaBL s)
        {
            byte[] key = Encoding.UTF8.GetBytes("EstaEsUnaClaveSegura!");

            byte[] ivcorreo = new byte[16];
            byte[] ivnombre = new byte[16];

            byte[] ivapellido = new byte[16];
            c.Nombre = s.Desencriptar(row["nombre"].ToString(),key,ivnombre);
            c.apellido = s.Desencriptar(row["apellido"].ToString(), key, ivapellido);
            c.Direccion = row["direccion"].ToString();
            c.FechaNac = DateTime.Parse(row["FechaNac"].ToString());
            c.correo = s.Desencriptar(row["correo"].ToString(),key,ivcorreo);
            c.Dni = row["dni"].ToString();
            c.Numlegajo = int.Parse(row["numLegajo"].ToString());
        }
        #endregion

        #endregion

        #region ActualizarEstudiante
        public void Actualizar (Estudiante estudiante, string correo, string nombre, string apellido)
        {
            byte[] key = Encoding.UTF8.GetBytes("EstaEsUnaClaveSegura!");

            byte[] ivcorreo = new byte[16];
  
            byte[] ivnombre = new byte[16];

            byte[] ivapellido = new byte[16];
            estudiante.Nombre = s.Cifrado(nombre, key, ivnombre).ToString();
            estudiante.apellido = s.Cifrado(apellido, key, ivapellido).ToString();
            estudiante.correo = s.Cifrado(correo, key, ivcorreo).ToString();

            EstudianteDAL.ActualizarUsuario (estudiante);


        }

        #endregion

        #region Dar de Baja
        public void Eliminar(int idEstudiante, int IdCurso)
        {
            EstudianteDAL.EliminarAsociacionEstudianteCurso (idEstudiante, IdCurso);
        }
        #endregion

        #region Listar Evaluaciones

        public List<Evaluacion> ListarEval(int idcurso)
        {
            return EvaluacionBL.ListarEval (idcurso);
        }
        #endregion

    }
}
