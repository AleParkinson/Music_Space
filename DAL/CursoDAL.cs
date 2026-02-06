using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using BE;


namespace DAL
{
    public class CursoDAL
    {

        
        #region Listar
        public static List<Curso> ListarCursos(int id)
        {
            string consulta = "SELECT * FROM Curso";
            DAO D = new DAO();

            DataSet ds = D.ExecuteDataSet(consulta);

            List<Curso> list = new List<Curso>();
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {

                    Curso e = new Curso();
                    Valorizar(e, row);
                    if (ValidarEstudiante(e.IdCurso, id)!=1)
                    {
                        list.Add(e);
                    }
                    
                }
            }
            return list;
        }
        #endregion   
        #region Valorizar
        public static void Valorizar(Curso c, DataRow row)
        {
            c.IdCurso = int.Parse(row["idCurso"].ToString()); // Agregar esta línea para asignar IdCurso
            c.NombreCurso = row["nombreCurso"].ToString();//
            c.Descripcion = row["descripcion"].ToString();//
            c.PrecioCurso = float.Parse(row["precioCurso"].ToString());//
            c.HorarioInicio = row["horarioInicio"].ToString();//
            c.HorarioFin = row["horarioFin"].ToString();//
            c.CupoCurso = int.Parse(row["cupoCurso"].ToString());//
            c.DiasDisponibles = row["diasDisponibles"].ToString();//
           
        }
        #endregion
        #region ValidarEstudianteenCurso
        public static int ValidarEstudiante(int idCurso, int idestudiante) 
        {
            DAO d = new DAO();
            string consulta = "SELECT COUNT (*) From EstudianteCurso Where idCurso = " + idCurso + " and idEstudiante = " + idestudiante;
            return d.ExecuteScalar(consulta);


        }
        #endregion
        #region ListadoTusCursos
        public static List<Curso> MostrarCurso(int id)
        {
            string consulta = "SELECT c.idCurso, c.nombreCurso, c.cupoCurso, c.descripcion, c.HorarioInicio, c.HorarioFin, ec.diaCursada, c.precioCurso,ec.fechaInscripcion FROM Curso c INNER JOIN EstudianteCurso ec ON c.idCurso = ec.idCurso WHERE ec.idEstudiante = " + id;
            DAO D = new DAO();

            DataSet ds = D.ExecuteDataSet(consulta);

            List<Curso> list = new List<Curso>();
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {

                    Curso e = new Curso();
                    Valorizar2(e, row);
                    if (ValidarEstudiante(e.IdCurso, id) == 1)
                    {
                        list.Add(e);
                    }

                }
            }
            return list;
        }
        #endregion


        #region Valorizar
        public static void Valorizar2(Curso c, DataRow row)
        {
            c.IdCurso = int.Parse(row["idCurso"].ToString());
            c.NombreCurso = row["nombreCurso"].ToString();
            c.CupoCurso = int.Parse(row["cupoCurso"].ToString());
            c.Descripcion = row["descripcion"].ToString();
            c.HorarioInicio = row["horarioInicio"].ToString();
            c.HorarioFin = row["horarioFin"].ToString();
            c.DiasDisponibles = row["DiaCursada"].ToString();
            c.PrecioCurso = float.Parse(row["precioCurso"].ToString());
            c.fechainscripcion = DateTime.Parse(row["fechaInscripcion"].ToString());
        }
        #endregion
        #region ActualizarCupo


        public static int ActualizarCupoCurso(int id)
        {
            DAO d = new DAO();
            string consulta = "select cupoCurso from Curso where idCurso = "+ id;
            int cupoactualizado= d.ExecuteScalar(consulta)-1;

            string consultadef= "UPDATE Curso SET cupoCurso = "+cupoactualizado+" WHERE idCurso ="+ id;

            return d.ExecuteNonQuery(consultadef);
        }
        #endregion

        #region ListarCursoProfe

        public static List<Curso> ListarCursosp(int id)
        {
            string consulta = "SELECT c.idCurso, c.nombreCurso, c.descripcion, c.HorarioInicio, c.HorarioFin,c.diasDisponibles,c.precioCurso,c.cupoCurso FROM Curso c INNER JOIN ProfesorCurso ec ON c.idCurso = ec.idCurso WHERE ec.idProfesor = " + id;
            DAO D = new DAO();

            DataSet ds = D.ExecuteDataSet(consulta);

            List<Curso> list = new List<Curso>();
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {

                    Curso e = new Curso();
                    Valorizar(e, row);
                        list.Add(e);

                }
            }
            return list;
        }
        #endregion

        #region ObtenerCantidadAlumnos
        public static int ObtenerCantidadAlumnos(int idCurso)
        {
            DAO d = new DAO();
            string consulta = "SELECT COUNT (*) From EstudianteCurso Where idCurso = " + idCurso;
            return d.ExecuteScalar(consulta);
        }
        #endregion


        #region ListarAlumnos

        public static DataSet ListarAlumnos( int idcurso)
        {
            string consulta = " SELECT e.*\r\nFROM Estudiante e\r\nJOIN EstudianteCurso ec ON e.idEstudiante = ec.idEstudiante\r\nWHERE ec.idCurso = "+ idcurso;

            DAO D = new DAO();

            DataSet ds = D.ExecuteDataSet(consulta);

            return ds;

        }

        #region Listar Cursos
        public static List<Curso> ListarCursos()
        {
            string con = "Select * from Curso";

            DAO D = new DAO();
            DataSet ds = D.ExecuteDataSet(con);

            List<Curso> list = new List<Curso>();
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {

                    Curso e = new Curso();
                    Valorizar(e, row);
                    list.Add(e);

                }
            }
            return list;


        }

        #endregion




        //public static int l
        #endregion

        #region Listar Profes Asignados
        public static DataSet listar(int idcurso)
        {
            string consulta = "SELECT Profesor.idProfesor, Profesor.nombre, Profesor.apellido\r\nFROM ProfesorCurso\r\nINNER JOIN Profesor ON ProfesorCurso.idProfesor = Profesor.idProfesor\r\nWHERE ProfesorCurso.idCurso = "+ idcurso;

            DAO D = new DAO();

            DataSet ds = D.ExecuteDataSet(consulta);

            return ds;

        }

        #endregion

        #region Listar Profes No Asignado

        public static DataSet listar()
        {
            string consulta = "SELECT p.idProfesor, p.nombre, p.apellido\r\nFROM Profesor p\r\nLEFT JOIN ProfesorCurso pc ON p.idProfesor = pc.idProfesor\r\nWHERE pc.idProfesor IS NULL";

            DAO D = new DAO();

            DataSet ds = D.ExecuteDataSet(consulta);

            return ds;

        }
        #endregion
    }
}
