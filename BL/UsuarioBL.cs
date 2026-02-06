using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using BE;
using DAL;
using Microsoft.SqlServer.Server;

namespace BL
{
    public class UsuarioBL
    {

        public static int IdentificarUsuario(string correologin)
        {
            SeguridadSistemaBL s = new SeguridadSistemaBL();

            byte[] key = Encoding.UTF8.GetBytes("EstaEsUnaClaveSegura!");

            byte[] ivcorreo = new byte[16];
            string correo = s.Cifrado(correologin, key, ivcorreo);
            return UsuarioDAL.IdentificarUsuario(correo);
        }

        public static int ActualizarContrasena(string correologin, string contrasena, int i)
        {
            SeguridadSistemaBL s = new SeguridadSistemaBL();

            byte[] key = Encoding.UTF8.GetBytes("EstaEsUnaClaveSegura!");

            byte[] ivcorreo = new byte[16];
            string correo = s.Cifrado(correologin, key, ivcorreo);
            string contra = s.Hashing(contrasena);

            return UsuarioDAL.ActualizarContrasena(correo, i, contra);
        }

        public static void Actualizar(Profesor p)
        {
            UsuarioDAL.ActualizarUsuario(p);
        }

        public static void Eliminar(int mId)
        {
            UsuarioDAL.BajaUsuario(mId);
        }

        public int Alta(Usuario e)
        {
            return UsuarioDAL.AltaUsuario(e);
        }
        public static void Alta(Profesor e)
        {
            UsuarioDAL.AltaUsuario(e);
        }

        SeguridadSistemaBL s = new SeguridadSistemaBL();
        SeguridadSistemaDAL sistemaDAL = new SeguridadSistemaDAL();

        public int IniciarSesion(string corre, string contra)
        {

            byte[] key = Encoding.UTF8.GetBytes("EstaEsUnaClaveSegura!");

            byte[] ivcorreo = new byte[16];
            string correo = s.Cifrado(corre, key, ivcorreo);
            string contrasena = s.Hashing(contra);
            
            int ale = UsuarioDAL.VerificarBloqueado(correo);
            if (ale == 1)
            {
                return -2;
            }


            DataSet ds = UsuarioDAL.IniciarSesion(contrasena, correo);

          


            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                DataRow row = ds.Tables[0].Rows[0];
                string contrasenaAlmacenada = row["contrasena"].ToString();

                if (contrasena == contrasenaAlmacenada)
                {
                    // Restablecer intentos fallidos si la autenticación es exitosa
                    sistemaDAL.RestablecerIntentosFallidos(correo);
                    return 1; // Inicio de sesión exitoso
                }
                else
                {
                    // Contraseña incorrecta, incrementar intentos fallidos
                    int intentos = sistemaDAL.IncrementarIntentosFallidos(correo);

                    if (intentos >= 3)
                    {
                        // Bloquear usuario si los intentos fallidos alcanzan 3
                        SeguridadSistemaBL seguridad = new SeguridadSistemaBL();
                        seguridad.BlockUser(correo);
                        return -2; // Cuenta bloqueada
                    }

                    return 0; // Contraseña incorrecta
                }
            }
            else
            {
                return -1; // Usuario no encontrado
            }
        }


        public static List<Usuario> ListarUsuarioBloqueados()
        {
            DataSet ds = UsuarioDAL.ListarUsuariosBloqueados();
            List<Usuario> list = new List<Usuario>();
            SeguridadSistemaBL s = new SeguridadSistemaBL();
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows) //
                {

                    Usuario e = new Usuario();
                    Valorizar2(e, row, s);
                    list.Add(e);

                }
            }
            return list;
        }
        public static List<Usuario> ListarUsuarioNoBloqueados()
        {
            DataSet ds = UsuarioDAL.ListarUsuariosNoBloqueados();
            List<Usuario> list = new List<Usuario>();
            SeguridadSistemaBL s = new SeguridadSistemaBL();
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows) //
                {

                    Usuario e = new Usuario();
                    Valorizar2(e, row, s);
                    list.Add(e);

                }
            }
            return list;
        }
        public static void Valorizar2(Usuario c, DataRow row, SeguridadSistemaBL s)
        {
            byte[] key = Encoding.UTF8.GetBytes("EstaEsUnaClaveSegura!");

            byte[] ivcorreo = new byte[16];
            byte[] ivnombre = new byte[16];

            byte[] ivapellido = new byte[16];
            c.Nombre = s.Desencriptar(row["nombre"].ToString(), key, ivnombre);
            c.apellido = s.Desencriptar(row["apellido"].ToString(), key, ivapellido);
            c.correo = s.Desencriptar(row["correo"].ToString(), key, ivcorreo);
            c.Direccion = row["direccion"].ToString();
            c.Dni = row["dni"].ToString();
            c.FechaNac = DateTime.Parse(row["FechaNac"].ToString());

        }

        public static List<Usuario> Listar(string rol, int idflia)
        {
            DataSet ds = UsuarioDAL.ListarUsuario(rol,idflia);

            List<Usuario> list = new List<Usuario>();
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    Usuario e = new Usuario();
                    Valorizar(e, row,rol);
                    list.Add(e);
                }
            }
            return list;
        }

        public static List<Usuario> ListarUsuario(string rol, int idflia)
        {
            DataSet ds = UsuarioDAL.Listar(rol, idflia);

            List<Usuario> list = new List<Usuario>();
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    Usuario e = new Usuario();
                    Valorizar(e, row, rol);
                    list.Add(e);
                }
            }
            return list;
        }

        #region Valorizar
        public static void Valorizar(Usuario e, DataRow row,string rol)
        {
            SeguridadSistemaBL s = new SeguridadSistemaBL();
            byte[] key = Encoding.UTF8.GetBytes("EstaEsUnaClaveSegura!");

            byte[] ivcorreo = new byte[16];
            byte[] ivnombre = new byte[16];

            byte[] ivapellido = new byte[16];
            e.idUsuario = int.Parse(row["id" + rol.Trim()].ToString());
            e.Nombre = s.Desencriptar(row["nombre"].ToString(), key, ivnombre);
            e.apellido = s.Desencriptar(row["apellido"].ToString(), key, ivapellido);
            e.correo = s.Desencriptar(row["correo"].ToString(), key, ivcorreo);
            e.FechaNac = Convert.ToDateTime(row["fechaNac"].ToString());
            e.Dni = row["dni"].ToString();
            e.Direccion = row["direccion"].ToString();
        }

        #endregion

        public static List<Usuario> ListarUsuarios()
        {
            DataSet ds = UsuarioDAL.ListarUsuarios();
            List<Usuario> usuarios = new List<Usuario>();

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    SeguridadSistemaBL s = new SeguridadSistemaBL();
                    byte[] key = Encoding.UTF8.GetBytes("EstaEsUnaClaveSegura!");

                    byte[] ivnombre = new byte[16];

                    byte[] ivapellido = new byte[16];

                    Usuario usuario = new Usuario
                    {
                        idUsuario = int.Parse(row["idUsuario"].ToString()),
                        Nombre = s.Desencriptar(row["nombre"].ToString(), key, ivnombre),
                        apellido = s.Desencriptar(row["apellido"].ToString(), key, ivapellido),
                        rol = row["rol"].ToString()
                    };
                    
                    usuarios.Add(usuario);
                }
            }
            return usuarios;
        }
        public static void EliminarUsuario(string correo,string tipousuario)
        {
            // Encriptar correo antes de enviarlo a la DAL
            byte[] key = Encoding.UTF8.GetBytes("EstaEsUnaClaveSegura!");
            byte[] ivcorreo = new byte[16];
            SeguridadSistemaBL seguridad = new SeguridadSistemaBL();
            string correoEncriptado = seguridad.Cifrado(correo, key, ivcorreo);

            // Llamar a la DAL para eliminar el usuario
            UsuarioDAL.EliminarUsuario(correoEncriptado,tipousuario);
            
        }
        public static void EliminarPatenteUsuario(int idusuario, string tipousuario) 
        { 
            UsuarioDAL.EliminarPatenteUsuario(idusuario, tipousuario);
        }
        public static int ObtenerId(string correo,string rol)
        {
            byte[] key = Encoding.UTF8.GetBytes("EstaEsUnaClaveSegura!");
            byte[] ivcorreo = new byte[16];
            SeguridadSistemaBL seguridad = new SeguridadSistemaBL();
            string correoEncriptado = seguridad.Cifrado(correo, key, ivcorreo);
            return UsuarioDAL.ObtenerId(correoEncriptado, rol);
        }
    }
}



