using BE;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class FamiliaDAL
    {
        #region ProximoId
        static int mcod = 0;
        public static int ProximoId()
        {
            DAO d = new DAO();
            if (mcod == 0)
                mcod = d.ObtenerUltimoID("Familia");
            mcod = mcod + 1;
            return mcod;
        }
        #endregion
        #region Alta Flia
        public static void AltaFlia(Familia familia)
        {
            string query = "INSERT INTO Familia (idFamilia,nombre, tipo) VALUES ("+familia.id+",'" + familia.nombre + "', '" + familia.tipo + "')";

            DAO dAO = new DAO();

            dAO.ExecuteNonQuery(query);
            SeguridadSistemaDAL.CalcularDigitVerif("Familia", "idFamilia");

        }
        #endregion
        #region ListarFamilia
        public static DataSet ListarFamilia()
        {
            string con = "select * from Familia";
            DAO d  = new DAO();
            return d.ExecuteDataSet(con);
        }
        #endregion
        #region Eliminar Familia
        public static void EliminarFlia(int idFamilia,string rol)
        {
            string query1 = "DELETE FROM Familia"+rol+" WHERE idFamilia = " + idFamilia;

            string query = "DELETE FROM Familia WHERE idFamilia = "+idFamilia;

            DAO dAO = new DAO();
            dAO.ExecuteNonQuery(query1);
            dAO.ExecuteNonQuery(query);

            SeguridadSistemaDAL.CalcularDigitVerif("Familia","idFamilia");
            SeguridadSistemaDAL.CalcularDigitVerif("Familia"+rol, "idFamilia"+rol);

        }
        #endregion
        #region Eliminar Familia Patente
        public static void EliminarFliaPatente(int idFamilia)
        {
            string query = "DELETE FROM PatenteFamilia WHERE idFamilia = " + idFamilia;

            DAO dAO = new DAO();
            dAO.ExecuteNonQuery(query);
            SeguridadSistemaDAL.CalcularDigitVerif("PatenteFamilia", "idPatenteFamilia");
        }
        #endregion


        #region Obtener Listado de Patentes por Familia
        public static DataSet ListarPatentes(int idFamilia)
        {
            string query = "SELECT idPatente FROM PatenteFamilia WHERE idFamilia = " + idFamilia;
            DAO dAO= new DAO();

            return dAO.ExecuteDataSet(query);

        }

        public static void AsignarFamilia(int idusuario, int idFamilia, string tipo)
        {
            string query = "INSERT INTO Familia"+tipo.Trim()+" (id"+tipo.Trim()+", idFamilia) VALUES (" + idusuario + ", " + idFamilia + ")";

            DAO dao = new DAO();
            dao.ExecuteNonQuery(query);

            SeguridadSistemaDAL.CalcularDigitVerif("Familia"+tipo.Trim(), "idFamilia" + tipo.Trim());

        }

        public static void EliminarFliaUsuario(int idusuario, int idfamilia, string tipo)
        {
            // Nombre de la tabla basada en el tipo de usuario
            string tablaFamiliaTipo = "Familia" + tipo;

            // Consulta para eliminar el registro en la tabla correspondiente
            string consulta = $@"
        DELETE FROM Familia"+tipo+" WHERE id"+tipo+" = "+idusuario+"AND idFamilia = "+idfamilia;

            // Crear instancia de la clase DAO para ejecutar la consulta
            DAO D = new DAO();

            // Agregar parámetros para evitar inyección de SQL
       

            // Ejecutar la consulta
            D.ExecuteNonQuery(consulta);

            SeguridadSistemaDAL.CalcularDigitVerif("Familia" + tipo.Trim(), "idFamilia" + tipo.Trim());

        }

        public static int BuscarFliaNombre(string nombre)
        {
            string i= "SELECT COUNT(*) FROM Familia WHERE nombre = '" + nombre+"'";

            DAO DAO = new DAO();

            return DAO.ExecuteScalar(i);

        }

        #endregion
    }
}