using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class FamiliaBL
    {
        public string correo {  get; set; }
        #region ObtenerIdFlia
        public static int ProximoId()
        {
            return FamiliaDAL.ProximoId();
        }
        #endregion
        #region Listar Flia
        public static List<Familia> Listar()
        {
            DataSet ds = FamiliaDAL.ListarFamilia();
            List<Familia> list = new List<Familia>();
            SeguridadSistemaBL s = new SeguridadSistemaBL();
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {

                    Familia e = new Familia();
                    Valorizar2(e, row, s);
                    list.Add(e);

                }
            }
            return list;
        }
        #endregion

        #region Valorizar
        public static void Valorizar2(Familia c, DataRow row, SeguridadSistemaBL s)
        {
            byte[] key = Encoding.UTF8.GetBytes("EstaEsUnaClaveSegura!");


            byte[] ivnombre = new byte[16];


            c.id = int.Parse(row["idFamilia"].ToString());
            c.nombre = s.Desencriptar(row["nombre"].ToString(), key, ivnombre);
            c.tipo = row["tipo"].ToString();


        }
        #endregion

        public int CrearFamilia(Familia familia, List<int> patentes)
        {
            SeguridadSistemaBL s = new SeguridadSistemaBL();
            byte[] key = Encoding.UTF8.GetBytes("EstaEsUnaClaveSegura!");


            byte[] ivnombre = new byte[16];

            familia.nombre = s.Cifrado(familia.nombre, key, ivnombre);

            if (FamiliaDAL.BuscarFliaNombre(familia.nombre) >= 1)
            {
                return 1;
            }

            FamiliaDAL.AltaFlia(familia);

            foreach (int idpatente in patentes)
            {
                PatenteBL.Asociar(familia.id, idpatente);
            }
            SeguridadSistemaDAL.CalcularDigitVerif("PatenteFamilia", "idPatenteFamilia");
            return 0;
        }

        public bool Eliminar(int idfamilia,string rol)
        {
  

            // Obtener la lista de patentes asociadas a la familia
            List<int> patentesAsociadas = ObtenerListadoPatentes(idfamilia);

            // Verificar si las patentes están asignadas a otra familia o usuario
            foreach (int idPatente in patentesAsociadas)
            {
              

                bool estaAsignada = PatenteDAL.VerificarPatenteSinAsignar(idfamilia,idPatente);
                if (!estaAsignada)
                {
                    // Devolver falso si alguna patente no está asignada
                    return false;
                }
            }

            // Eliminar las relaciones de la familia con las patentes
            FamiliaDAL.EliminarFliaPatente(idfamilia);

            // Eliminar la familia
            FamiliaDAL.EliminarFlia(idfamilia,rol);
  

            return true; // Devolver true si la eliminación fue exitosa


        }

        public List<int> ObtenerListadoPatentes (int idfamilia)
        {
            DataSet ds = FamiliaDAL.ListarPatentes(idfamilia);
            List<int> list = new List<int>();
            SeguridadSistemaBL s = new SeguridadSistemaBL();
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    int e = int.Parse(row["idPatente"].ToString());

                    list.Add(e);

                }
            }
            return list;

        }

        public static void Asociar(int idusuario, int idfamilia, string tipo)
        {
 
            // Llamar a la DAL para asignar la familia en la base de datos
            FamiliaDAL.AsignarFamilia(idusuario, idfamilia, tipo);
        }

        public static void Desasociar(int idusuario, int idfamilia, string tipo)
        {
            FamiliaDAL.EliminarFliaUsuario(idusuario, idfamilia, tipo);
        }
    }
}
