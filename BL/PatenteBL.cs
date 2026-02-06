using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BE;
using DAL;

namespace BL
{
    public class PatenteBL
    {
        #region Cifrar Nombres Patente
        public static void CifrarNombresPatente()
        {
            SeguridadSistemaBL seguridad = new SeguridadSistemaBL();
            byte[] key = Encoding.UTF8.GetBytes("EstaEsUnaClaveSegura!");
            byte[] iv = new byte[16];

            // Obtener todas las patentes
            List<Patente> patentes = PatenteDAL.ObtenerTodasLasPatentes();

            foreach (Patente patente in patentes)
            {
                string nombreCifrado = seguridad.Cifrado(patente.Nombre, key, iv);

                // Actualizar el nombre cifrado en la base de datos
                PatenteDAL.ActualizarNombrePatente(patente.Id, nombreCifrado);
            }
        }

        #endregion


        #region Obtener lIstado de Patentes por Rol
        public static List<Patente> Obtener(string rol)
        {
            DataTable resultado = PatenteDAL.Obtener(rol);
            List<Patente> patentes = new List<Patente>();

            foreach (DataRow fila in resultado.Rows)
            {
                SeguridadSistemaBL s = new SeguridadSistemaBL();
                byte[] key = Encoding.UTF8.GetBytes("EstaEsUnaClaveSegura!");

                byte[] nombre = new byte[16];
                Patente patente = new Patente
                {
                    Id = Convert.ToInt32(fila["idPatente"]),
                    Nombre = s.Desencriptar(fila["nombre"].ToString(), key, nombre),
                    Tipo = fila["tipo"].ToString(),
                    Rol = fila["Rol"].ToString()
                };
                patentes.Add(patente);
            }

            return patentes;
        }

        #endregion

        #region Asociar
        internal static void Asociar(int idfamilia, int idpatente)

        {

            PatenteDAL.Asociar(idfamilia, idpatente);
        }
        #endregion

        #region Validar Patente
        public int ValidarPatente(string rol, int idusuario, int idpatente)
        {
            if(PatenteDAL.ValidarPatente(rol, idusuario, idpatente)>=1) 
            {
                return 1;
            }
            else
            {
                return 0;
            }
        }
        #endregion

        #region Listar Patentes Asignadas Flia
        public static List<Patente> ListarPatenteAsignadas(int idFamilia,string tipo)
        {
            List<Patente> patentes = new List<Patente>();

            DataSet ds = PatenteDAL.ObtenerPatentesAsignadas(idFamilia,tipo);

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {

                    SeguridadSistemaBL s = new SeguridadSistemaBL();

                    byte[] key = Encoding.UTF8.GetBytes("EstaEsUnaClaveSegura!");

                    byte[] nombre = new byte[16];
                    Patente patente = new Patente
                    {
                        Id = int.Parse(row["idPatente"].ToString()),
                        Nombre = s.Desencriptar(row["nombre"].ToString(), key, nombre),
                        Tipo = row["tipo"].ToString()
                    };
                    patentes.Add(patente);
                }
            }

            return patentes;
        }
        #endregion

        #region Listar Patentes Disponibles FLIA
        public static List<Patente> ListarPatenteDisponibles(int idFamilia,string tipo)
        {
            List<Patente> patentes = new List<Patente>();

            DataSet ds = PatenteDAL.ObtenerPatentesDisponibles(idFamilia,tipo);

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    SeguridadSistemaBL s = new SeguridadSistemaBL();

                    byte[] key = Encoding.UTF8.GetBytes("EstaEsUnaClaveSegura!");

                    byte[] nombre = new byte[16];
                    Patente patente = new Patente
                    {
                        Id = int.Parse(row["idPatente"].ToString()),
                        Nombre = s.Desencriptar(row["nombre"].ToString(), key, nombre),
                        Tipo = row["tipo"].ToString()
                    };
                    patentes.Add(patente);
                }
            }

            return patentes;
        }

        #endregion
        #region Asociar Patente Flia
        public static void AsociarPatenteAFamilia(int idFamilia, int idPatente)
        {
            PatenteDAL.AsignarPatenteFlia(idFamilia, idPatente);
        }
        #endregion

        #region Desasociar Patente de Flia
        public static void DesasociarPatenteDeFamilia(int idFamilia, int id)
        {
            PatenteDAL.DesasociarPatenteDeFamilia(idFamilia,id);
        }
        #endregion

        #region VerificarPatenteSinAsignarFLIA
        public static bool VerificarPatenteSinAsignar(int idpatente, int idFamiliaExcluida)
        {
            return PatenteDAL.VerificarPatenteSinAsignar(idpatente);
        }
        #endregion

        #region VerificarPatenteSinAsignar
        public static bool VerificarPatenteSinAsignar(int idpatente) 
        {
            return PatenteDAL.VerificarPatenteSinAsignar(idpatente);

        }
        #endregion
        #region ListarPatenteUusario
        public static List<Patente> ListarPatenteAsignadas1(int idUsuario, string rol)
        {
            List<Patente> patentes = new List<Patente>();

            DataSet ds = PatenteDAL.ObtenerPatentesAsignadas1(idUsuario, rol);

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {

                    SeguridadSistemaBL s = new SeguridadSistemaBL();

                    byte[] key = Encoding.UTF8.GetBytes("EstaEsUnaClaveSegura!");

                    byte[] nombre = new byte[16];
                    Patente patente = new Patente
                    {
                        Id = int.Parse(row["idPatente"].ToString()),
                        Nombre = s.Desencriptar(row["nombre"].ToString(), key, nombre),
                        Tipo = row["tipo"].ToString()
                    };
                    patentes.Add(patente);
                }
            }

            return patentes;
        }
        #endregion


        #region Listar Patentes Disponibles Usuario
        public static List<Patente> ListarPatenteDisponibles1(int idUsuario, string tipo)
        {
            List<Patente> patentes = new List<Patente>();

            DataSet ds = PatenteDAL.ObtenerPatentesDisponibles1(idUsuario, tipo);

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    SeguridadSistemaBL s = new SeguridadSistemaBL();

                    byte[] key = Encoding.UTF8.GetBytes("EstaEsUnaClaveSegura!");

                    byte[] nombre = new byte[16];
                    Patente patente = new Patente
                    {
                        Id = int.Parse(row["idPatente"].ToString()),
                        Nombre = s.Desencriptar(row["nombre"].ToString(), key, nombre),
                        Tipo = row["tipo"].ToString()
                    };
                    patentes.Add(patente);
                }
            }

            return patentes;
        }
        #endregion

        #region Asociar Patente Usuario
        public static void AsociarPatenteUsuario(int idUsuario, string rol,int idpatente)
        {
            PatenteDAL.AsignarPatenteAUsuario(idUsuario, idpatente, rol);
        }

        #endregion

        #region
        public static void DesasociarPatenteUsuario(int idUsuario, string rol, int idpatente)
        {
            PatenteDAL.DesasociarPatenteDeUsuario(idUsuario, idpatente, rol);
        }

        #endregion

       

    }
}
