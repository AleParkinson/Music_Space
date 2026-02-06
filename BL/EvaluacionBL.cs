using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class EvaluacionBL
    {
        public string correo {  get; set; }
        #region Listar Evaluaciones
        public static List<Evaluacion> ListarEval(int idcurso)
        {
            DataSet ds = EvaluacionDAL.ListarEvaluaciones(idcurso);
            SeguridadSistemaBL s = new SeguridadSistemaBL();
            List<Evaluacion> list = new List<Evaluacion>();
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    Evaluacion e = new Evaluacion();
                    Valorizar(e, row);
                    list.Add(e);
                }
            }
            return list;
        }
        #endregion
        #region Valorizar
        public static void Valorizar(Evaluacion c, DataRow row, SeguridadSistemaBL s)
        {
            byte[] key = Encoding.UTF8.GetBytes("EstaEsUnaClaveSegura!");

            byte [] ivnota = new byte[16];

            c.Id = int.Parse(row["idEvaluacionAsignada"].ToString());
            c.nombre = row["nombre"].ToString();
            if (row["nota"] != DBNull.Value)
            {
                c.nota = int.Parse(s.Desencriptar(row["nota"].ToString(), key, ivnota));
            }
            //c.IdProfesor = int.Parse(row["idProfesor"].ToString());
            //c.IdCurso = int.Parse(row["idCurso"].ToString());
            c.tipo = row["tipo"].ToString();
            c.fecha = Convert.ToDateTime(row["fecha"]);
        }
        #endregion
        #region Valorizar
        public static void Valorizar(Evaluacion c, DataRow row)
        {
            c.Id = int.Parse(row["idEvaluacion"].ToString());
            c.nombre = row["nombre"].ToString();
            c.IdProfesor = int.Parse(row["idProfesor"].ToString());
            c.IdCurso = int.Parse(row["idCurso"].ToString());
            c.tipo = row["tipo"].ToString();
            c.fecha = Convert.ToDateTime(row["fecha"]);
        }
        #endregion

        #region ListarEvaluacionesAlumno
        public static List<Evaluacion> ListarEval(int idcurso,int idestudiante)
        {
            DataSet ds = EvaluacionDAL.ListarEvaluaciones(idcurso,idestudiante);
            SeguridadSistemaBL s = new SeguridadSistemaBL();
            List<Evaluacion> list = new List<Evaluacion>();
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    Evaluacion e = new Evaluacion();
                    Valorizar(e, row, s);
                    list.Add(e);
                }
            }
            return list;
        }
        #endregion
        #region Anadir Evaluacion
        public void agregarEvaluacion( Evaluacion ev)
        {
            EvaluacionDAL.Alta(ev);
            Bitacora b = new Bitacora();

            b.Criticidad = 2;
            b.Detalle = "Calculo Digitos Verificadores";
            b.Responsable = correo;

            BitacoraBL.Guardar(b);
        }
        #endregion

        #region ModificarEvaluacion
        public void EditarEval(Evaluacion ev) 
        { 
            EvaluacionDAL.Modificar(ev);
            Bitacora b = new Bitacora();
            b.Criticidad = 2;
            b.Detalle = "Calculo Digitos Verificadores";
            b.Responsable = correo;

            BitacoraBL.Guardar(b);
        }
        #endregion

        #region AsignarNota
        public void AsignarNota(int ideval, string nota, SeguridadSistemaBL s)
        {
            byte[] key = Encoding.UTF8.GetBytes("EstaEsUnaClaveSegura!");

            byte[] ivnotita= new byte[16];
            string notita = s.Cifrado(nota, key, ivnotita);

            EvaluacionDAL.AsignarNota(ideval, notita);
        }
        #endregion
    }
}
