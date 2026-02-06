using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BE;
using DAL;

namespace BL
{
    public class CursoBL
    {
        SeguridadSistemaBL s = new SeguridadSistemaBL();

        #region ListarCursos
        public List<Curso> listarCursos(int id)
        {
            return CursoDAL.ListarCursos(id);
        }
        #endregion
        #region listadoCursosdelEstudiante
        public List<Curso> Lista(int id)
        {
            return CursoDAL.MostrarCurso(id);
        }
        #endregion
        #region ActualizarCupo
        public int ActualizarCupo(int id)
        {
            return CursoDAL.ActualizarCupoCurso(id);
        }
        #endregion
        #region ver contenido curso
        public List<Tema> VerContenidoCurso(int id) 
        { 

            return TemaBL.Listar(id);
        }
        #endregion

        #region GestionarContenido curso
        public List<Tema> ListarTemas(int id)
        {

            return TemaBL.Listar(id);
        }
        #endregion

        #region Listar Cursos Profe
        public List<Curso> listarcursosp(int id) 
        { 
            return CursoDAL.ListarCursosp(id);
        }
        #endregion
        #region ObtenerCantidadAlumnos
        public static int ObtenerCantidadAlumnos(int idCurso)
        { 
            return CursoDAL.ObtenerCantidadAlumnos(idCurso);
        }
        #endregion


        #region ListarAlumnos

        public static List<Estudiante> ListarAlumno(int id)
        {
            DataSet ds = CursoDAL.ListarAlumnos(id);
            List<Estudiante> list = new List<Estudiante>();
            SeguridadSistemaBL s = new SeguridadSistemaBL();
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {

                    Estudiante e = new Estudiante();
                    Valorizar1(e, row, s);
                    list.Add(e);

                }
            }
            return list;
        }

        #region Valorizar
        public static void Valorizar1(Estudiante c, DataRow row, SeguridadSistemaBL s)
        {
            byte[] key = Encoding.UTF8.GetBytes("EstaEsUnaClaveSegura!");

            byte[] ivcorreo = new byte[16];
            byte[] ivnombre = new byte[16];

            byte[] ivapellido = new byte[16];
            c.Id = int.Parse(row["idEstudiante"].ToString());
            c.Nombre = s.Desencriptar(row["nombre"].ToString(), key, ivnombre);
            c.apellido = s.Desencriptar(row["apellido"].ToString(), key, ivapellido);
            c.Direccion = row["direccion"].ToString();
            c.FechaNac = DateTime.Parse(row["FechaNac"].ToString());
            c.correo = s.Desencriptar(row["correo"].ToString(), key, ivcorreo);
            c.Dni = row["dni"].ToString();
            c.Numlegajo = int.Parse(row["numLegajo"].ToString());
        }
        #endregion
        #endregion


        #region Listar Curso
        public static List<Curso> ListarCursos()
        {
            return CursoDAL.ListarCursos();
        }
        #endregion

        public static List<Profesor> ListarProfe(int idcurso)//listado de profesores asignados
        {
            DataSet ds = CursoDAL.listar(idcurso);
            List<Profesor> list = new List<Profesor>();
            SeguridadSistemaBL s = new SeguridadSistemaBL();
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {

                    Profesor e = new Profesor();
                    Valorizar2(e, row, s);
                    list.Add(e);

                }
            }
            return list;
        }
        #region Valorizar
        public static void Valorizar2(Profesor c, DataRow row, SeguridadSistemaBL s)
        {
            byte[] key = Encoding.UTF8.GetBytes("EstaEsUnaClaveSegura!");

            byte[] ivcorreo = new byte[16];
            byte[] ivnombre = new byte[16];

            byte[] ivapellido = new byte[16];
            c.Id = int.Parse(row["idProfesor"].ToString());
            c.Nombre = s.Desencriptar(row["nombre"].ToString(), key, ivnombre);
            c.apellido = s.Desencriptar(row["apellido"].ToString(), key, ivapellido);
         
        }
        #endregion

        public static List<Profesor> ListarProfe()//listado de profesores NO asignados
        {
            DataSet ds = CursoDAL.listar();
            List<Profesor> list = new List<Profesor>();
            SeguridadSistemaBL s = new SeguridadSistemaBL();
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {

                    Profesor e = new Profesor();
                    Valorizar2(e, row, s);
                    list.Add(e);

                }
            }
            return list;
        }

    }

}
