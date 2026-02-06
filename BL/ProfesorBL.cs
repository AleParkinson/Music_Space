using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class ProfesorBL
    {
        SeguridadSistemaBL s = new SeguridadSistemaBL();
        public int ObtenerIdProfesor(string correologin)
        {
            byte[] key = Encoding.UTF8.GetBytes("EstaEsUnaClaveSegura!");

            byte[] ivcorreo = new byte[16];
            string correo = s.Cifrado(correologin, key, ivcorreo);

            return ProfesorDAL.ObtenerIdProfesor(correo);
        }

        #region ObtenerProfesor 
        public Profesor Obtener(int idprofe)
        {
            DataSet ds = ProfesorDAL.Obtener(idprofe);
            Profesor e = new Profesor();

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                DataRow row = ds.Tables[0].Rows[0]; // Obtener la primera fila de la tabla

                Valorizar(e, row, s);

            }
            return e;
        }
        #endregion
        #region Valorizar
        public static void Valorizar(Profesor c, DataRow row, SeguridadSistemaBL s)
        {
            byte[] key = Encoding.UTF8.GetBytes("EstaEsUnaClaveSegura!");

            byte[] ivcorreo = new byte[16];
            byte[] ivnombre = new byte[16];

            byte[] ivapellido = new byte[16];
            c.Nombre = s.Desencriptar(row["nombre"].ToString(), key, ivnombre);
            c.apellido = s.Desencriptar(row["apellido"].ToString(), key, ivapellido);
            c.Direccion = row["direccion"].ToString();
            c.FechaNac = DateTime.Parse(row["FechaNac"].ToString());
            c.correo = s.Desencriptar(row["correo"].ToString(), key, ivcorreo);
            c.Dni = row["dni"].ToString();
            c.FechadeContratacion = DateTime.Parse(row["fechaContratacion"].ToString());
        }
        #endregion

        #region Actualizar
        public int Actualizar(Profesor profesor, string correo, string nombre, string apellido)
        {
            byte[] key = Encoding.UTF8.GetBytes("EstaEsUnaClaveSegura!");

            byte[] ivcorreo = new byte[16];

            byte[] ivnombre = new byte[16];

            byte[] ivapellido = new byte[16];
            profesor.Nombre = s.Cifrado(nombre, key, ivnombre).ToString();
            profesor.apellido = s.Cifrado(apellido, key, ivapellido).ToString();
            profesor.correo = s.Cifrado(correo, key, ivcorreo).ToString();

            return ProfesorDAL.ActualizarUsuario(profesor);
        }
        #endregion

        public List<Profesor> ListarProfe(int IdCurso)
        {
            return CursoBL.ListarProfe(IdCurso);
        }
        public List<Profesor> ListarProfe()
        {
            return CursoBL.ListarProfe();
        }

        #region AsignarProfeCurso 
        public int Asociar(int idProfesor, int Idcurso)
        {
            return ProfesorDAL.AltaProfeCurso(idProfesor, Idcurso);
        }
        #endregion

        #region Desasociar
        public int Desasociar(int idProfesor, int Idcurso)
        {
            return ProfesorDAL.BajaProfeCurso(idProfesor, Idcurso);
        }
        #endregion

        public static List<Profesor> listar()
        {
            DataSet ds = ProfesorDAL.ListarProfesores();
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
        public static void Valorizar2(Profesor c, DataRow row, SeguridadSistemaBL s)
        {
            byte[] key = Encoding.UTF8.GetBytes("EstaEsUnaClaveSegura!");

            byte[] ivcorreo = new byte[16];
            byte[] ivnombre = new byte[16];

            byte[] ivapellido = new byte[16];
            c.Id = int.Parse(row["idProfesor"].ToString());
            c.Nombre = s.Desencriptar(row["nombre"].ToString(), key, ivnombre);
            c.apellido = s.Desencriptar(row["apellido"].ToString(), key, ivapellido);
            c.correo = s.Desencriptar(row["correo"].ToString(), key, ivcorreo);
            c.Direccion = row["direccion"].ToString();
            c.Dni = row["dni"].ToString();
            c.especialidad = row["especialidad"].ToString();
            c.FechadeContratacion = DateTime.Parse(row["fechaContratacion"].ToString());
            c.FechaNac = DateTime.Parse(row["FechaNac"].ToString());

        }


        public void NewProfe(Profesor e)
        {
            UsuarioBL.Alta(e);
        }

        public int ProximoId()
        {
            return ProfesorDAL.ProximoId();
        }
        public void Modificar(Profesor p)
        {
            UsuarioBL.Actualizar(p);

        }

        public static void Eliminar(int mId)
        {
            UsuarioBL.Eliminar(mId);
        }
    }
}
