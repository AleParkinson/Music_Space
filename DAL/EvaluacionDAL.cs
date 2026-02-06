using BE;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class EvaluacionDAL
    {

        #region Listar
        public static DataSet ListarEvaluaciones(int idcurso)
        {
            string con = "SELECT * \r\nFROM Evaluacion \r\nWHERE idCurso = " + idcurso;


            DAO D = new DAO();

            DataSet ds = D.ExecuteDataSet(con);

            return ds;
        }
        #endregion
       
        #region ProximoId
        static int mcod = 0;
        public static int ProximoId()
        {
            DAO d = new DAO();
            if (mcod == 0)
                mcod = d.ObtenerUltimoID("Evaluacion");
            mcod = mcod + 1;
            return mcod;
        }
        #endregion
        #region ProximoId2
        static int mcodo = 0;
        public static int ProximoId2()
        {
            DAO d = new DAO();
            if (mcodo == 0)
                mcodo = d.ObtenerUltimoID("EvaluacionAsignada");
            mcodo = mcod + 1;
            return mcodo;
        }
        #endregion

        #region AltaEvaluacion
        public static void Alta(Evaluacion ev)
        {
            int cod= ProximoId();
            string con = "INSERT INTO Evaluacion (idEvaluacion,fecha, idProfesor, idCurso, nombre, tipo)VALUES("+cod+",'"+ ev.fecha.ToString("yyyy-M-d") + "'," +ev.IdProfesor+","+ev.IdCurso+",'"+ev.nombre+"','"+ev.tipo+"')";
            
            DAO d = new DAO();
            d.ExecuteNonQuery(con);
            SeguridadSistemaDAL.CalcularDigitVerif("Evaluacion", "idEvaluacion");

            AsignarEvaluacionesAEstudiantes(ev.IdCurso, cod);

            
        }
        #endregion

        #region AsignarEvaluacionesAEstudiantes
        private static void AsignarEvaluacionesAEstudiantes(int idCurso, int idEvaluacion)
        {
            DAO dAO = new DAO();

            // Obtener todos los estudiantes inscritos en el curso
            string consultaEstudiantes = "SELECT idEstudiante FROM EstudianteCurso WHERE idCurso = " + idCurso;
            DataTable estudiantes = dAO.ExecuteDataTable(consultaEstudiantes);

            // Recorrer todos los estudiantes inscritos y asignarles la evaluación
            foreach (DataRow row in estudiantes.Rows)
            {
                int idEstudiante = Convert.ToInt32(row["idEstudiante"]);

                // Insertar en EvaluacionesAsignadas
                string insertar = "INSERT INTO EvaluacionAsignada (idEstudiante, idEvaluacion, idCurso) " +
                  "VALUES (" + idEstudiante + ", " + idEvaluacion + ", " + idCurso + ")";


                dAO.ExecuteNonQuery(insertar);
            }
        }
        #endregion

        #region ModificaeEvaluacion
        public static void Modificar(Evaluacion ev)
        {
            string con = "UPDATE Evaluacion SET " +
             "fecha = '" + ev.fecha.ToString("yyyy-MM-dd") + "', " +
             "nombre = '" + ev.nombre + "', " +
             "tipo = '" + ev.tipo + "' WHERE idEvaluacion = " + ev.Id;

            DAO d = new DAO();
            d.ExecuteNonQuery(con);
            SeguridadSistemaDAL.CalcularDigitVerif("Evaluacion", "idEvaluacion");

        }
        #endregion



        #region ListarEvaluaciones
        public static DataSet ListarEvaluaciones(int idcurso, int idEstudiante)
        {
            string con = "SELECT \r\n    ea.idEvaluacionAsignada, \r\n    e.idEvaluacion, \r\n    e.fecha, \r\n    e.nombre, \r\n    e.tipo, \r\n    ea.nota\r\nFROM \r\n    Evaluacion e\r\nJOIN \r\n    EvaluacionAsignada ea ON e.idEvaluacion = ea.idEvaluacion\r\nWHERE \r\n    ea.idEstudiante = "+idEstudiante+"   AND ea.idCurso = "+idcurso;
            DAO D = new DAO();

            DataSet ds = D.ExecuteDataSet(con);

            return ds;
        }

        #endregion


        #region Asignar Nota

        public static void AsignarNota(int ideval, string nota)
        {
            string con = "UPDATE EvaluacionAsignada\r\nSET nota = '" + nota + "' WHERE idEvaluacionAsignada = " + ideval;
            DAO d = new DAO();
            d.ExecuteNonQuery(con);
            SeguridadSistemaDAL.CalcularDigitVerif("EvaluacionAsignada", "idEvaluacionAsignada");
        
        }
        #endregion




    }
}

