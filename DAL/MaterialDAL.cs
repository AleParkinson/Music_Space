using BE;
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class MaterialDAL
    {
        #region ListarMaterial
        public static List<Material> ListarMaterial(int id)
        {
            string consulta = "SELECT IdMaterial,nombreMaterial, tipoMaterial, descripcionMaterial, cantidadMaterial FROM Material WHERE idCurso ="+ id;

            DAO D = new DAO();

            DataSet ds = D.ExecuteDataSet(consulta);

            List<Material> list = new List<Material>();
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    Material e = new Material();
                    Valorizar(e, row);
                    list.Add(e);
                }
            }
            return list;
        }
        #endregion
        #region Valorizar
        public static void Valorizar(Material c, DataRow row)
        {
            c.id = int.Parse(row["IdMaterial"].ToString());
            c.nombre = row["nombreMaterial"].ToString();
            c.descripcion = row["descripcionMaterial"].ToString();
            c.cantidad = int.Parse(row["cantidadMaterial"].ToString());
            c.tipo = row["tipoMaterial"].ToString();
        }
        #endregion

        #region AgregarNuevoMaterial
        public static int CrearNuevoMaterial(Material m) 
        { 
            DAO D = new DAO();
            string consulta= "INSERT INTO Material (IdMaterial, descripcionMaterial, cantidadMaterial, nombreMaterial, IdCurso, tipoMaterial) VALUES ("+m.id+",'"+m.descripcion+"',"+m.cantidad+",'"+ m.nombre+"',"+m.Idcurso+",'"+m.tipo+"')";

            return D.ExecuteNonQuery(consulta);
        }
        #endregion

        #region ProximoId
        static int mcod =0;
        public static int ProximoId()
        {
            DAO d = new DAO();
            if (mcod == 0)
                mcod = d.ObtenerUltimoID("Material");
            mcod = mcod + 1;
            return mcod;
        }
        #endregion


        #region ActualizarMaterial
        public static int ActualizarMaterial(Material m)
        {
            DAO D = new DAO();
            string consulta = "UPDATE Material SET descripcionMaterial = '" + m.descripcion +
                              "', cantidadMaterial = " + m.cantidad +
                              ", nombreMaterial = '" + m.nombre +
                              "', IdCurso = " + m.Idcurso +
                              ", tipoMaterial = '" + m.tipo +
                              "' WHERE IdMaterial = " + m.id;

            return D.ExecuteNonQuery(consulta);
        }

        #endregion

        #region Eliminar

        public static int EliminarMaterial(int id)
        {
            string consulta = "Delete Material where IdMaterial = " + id;
            DAO D = new DAO();
            return D.ExecuteNonQuery(consulta);
        }
        #endregion
    }

}
