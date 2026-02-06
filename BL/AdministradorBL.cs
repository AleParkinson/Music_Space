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
    public class AdministradorBL
    {

        SeguridadSistemaBL s = new SeguridadSistemaBL();
        public int ObtenerIdAdministrador(string correologin)
        {
            byte[] key = Encoding.UTF8.GetBytes("EstaEsUnaClaveSegura!");

            byte[] ivcorreo = new byte[16];
            string correo = s.Cifrado(correologin, key, ivcorreo);

            return AdministradorDAL.ObtenerIdAdministrador(correo);
        }

        #region ObtenerAdministrador
        public Administrador Obtener(int idadm)
        {
            DataSet ds = AdministradorDAL.Obtener(idadm);
            Administrador e = new Administrador();

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                DataRow row = ds.Tables[0].Rows[0]; // Obtener la primera fila de la tabla

                Valorizar(e, row, s);

            }
            return e;
        }
        #endregion
        #region Valorizar
        public static void Valorizar(Administrador c, DataRow row, SeguridadSistemaBL s)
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
            c.FechaContratacion= DateTime.Parse(row["fechaContratacion"].ToString());
        }
        #endregion
        #region Actualizar
        public void Actualizar(Administrador profesor, string correo, string nombre, string apellido)
        {
            byte[] key = Encoding.UTF8.GetBytes("EstaEsUnaClaveSegura!");

            byte[] ivcorreo = new byte[16];

            byte[] ivnombre = new byte[16];

            byte[] ivapellido = new byte[16];
            profesor.Nombre = s.Cifrado(nombre, key, ivnombre).ToString();
            profesor.apellido = s.Cifrado(apellido, key, ivapellido).ToString();
            profesor.correo = s.Cifrado(correo, key, ivcorreo).ToString();

            AdministradorDAL.ActualizarUsuario(profesor);
            Bitacora b = new Bitacora();
            b.Criticidad = 2;
            b.Detalle = "Calculo Digitos Verificadores";
            b.Responsable = profesor.correo;

            BitacoraBL.Guardar(b);
            b.Criticidad = 3;
            b.Detalle = "Modificación de Datos de usuario";
            b.Responsable = profesor.correo;

            BitacoraBL.Guardar(b);
        }
        #endregion
    }
}
