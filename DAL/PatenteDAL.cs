using BE;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class PatenteDAL
    {
        #region ValidarPatente
        public static int ValidarPatente(string rol, int idusuario, int idpatente)
        {
            // Consulta para verificar si el usuario tiene la patente asignada directamente
            string consultaDirecta = "SELECT COUNT(*) FROM Patente" + rol + " WHERE IdPatente = " + idpatente + " AND id" + rol + " = " + idusuario;

            DAO dAO = new DAO();
            int tienePatenteDirecta = dAO.ExecuteScalar(consultaDirecta);

            if (tienePatenteDirecta > 0)
            {
                return tienePatenteDirecta; // Si el usuario tiene la patente directamente asignada, retorna 1
            }

            // Consulta para verificar si el usuario tiene una familia con la patente asignada
            string consultaFamilia = @"
        SELECT COUNT(*)
        FROM Familia" + rol + " fr INNER JOIN PatenteFamilia pf ON fr.idFamilia = pf.idFamilia WHERE fr.id" + rol + " = " + idusuario + " AND pf.idPatente = " + idpatente;

            int tienePatenteFamilia = dAO.ExecuteScalar(consultaFamilia);

            return tienePatenteFamilia; // Retorna 1 si la familia tiene la patente, de lo contrario 0
        }


        #endregion
        #region ProximoId
        static int mcod = 0;
        public static int ProximoId()
        {
            DAO d = new DAO();
            if (mcod == 0)
                mcod = d.ObtenerUltimoID("Patente");
            mcod = mcod + 1;
            return mcod;
        }
        #endregion
        #region ProximoId
        static int mcodi = 0;
        public static int ProximoId1()
        {
            DAO d = new DAO();
            if (mcodi == 0)
                mcodi = d.ObtenerUltimoID("PatenteFamilia");
            mcodi = mcodi + 1;
            return mcodi;
        }
        #endregion
        #region ProximoId2
        static int mcod2 = 0;
        public static int ProximoId1(string rol)
        {
            DAO d = new DAO();
            if (mcod2 == 0)
                mcod2 = d.ObtenerUltimoID("Patente" + rol);
            mcod2 = mcod2 + 1;
            return mcod2;
        }
        #endregion
        public static void Asociar(int idfamilia,int idpatente)

        {
            string query = "INSERT INTO PatenteFamilia (idFamilia, idPatente) VALUES (" + idfamilia + ", " + idpatente + ");";

            DAO dAO = new DAO();

            dAO.ExecuteNonQuery(query);
        }

        public static DataTable Obtener(string rol)
        {
            string query = "SELECT idPatente, nombre, tipo, Rol FROM Patente WHERE Rol LIKE '%" + rol + "%'";

            DAO dAO = new DAO();
            DataTable resultado = dAO.ExecuteDataTable(query);
            return resultado;
        }
        #region VerificarPatentesSinAsignar
        public static bool VerificarPatenteSinAsignar(int idpatente)
        {
            string query = @"
    SELECT COUNT(*)
    FROM (
        SELECT idFamilia FROM PatenteFamilia WHERE idPatente = " + idpatente + @"
        UNION  
        SELECT idAdministrador FROM PatenteAdministrador WHERE idPatente = " + idpatente + @"
        UNION 
        SELECT idCoordinador FROM PatenteCoordinador WHERE idPatente = " + idpatente + @"
        UNION 
        SELECT idProfesor FROM PatenteProfesor WHERE idPatente = " + idpatente + @"
        UNION 
        SELECT idEstudiante FROM PatenteEstudiante WHERE idPatente = " + idpatente + @"
    ) AS PatentesAsignadas";

            DAO da = new DAO();
            int cantidadAsignaciones = Convert.ToInt32(da.ExecuteScalar(query));

            // Si la cantidad de asignaciones es mayor a 2, puede eliminarse.
            return cantidadAsignaciones >= 2;
        }

        #endregion

        #region VerificarPatentesSinAsignar
        public static bool VerificarPatenteSinAsignar(int idFamiliaExcluida, int idpatente)
        {
            string query = @"
    SELECT COUNT(*)
    FROM (
        SELECT idFamilia 
        FROM PatenteFamilia 
        WHERE idPatente = " + idpatente + " AND idFamilia != " + idFamiliaExcluida + @" 
        UNION  
        SELECT idAdministrador 
        FROM PatenteAdministrador 
        WHERE idPatente = " + idpatente + @" 
        UNION 
        SELECT idCoordinador 
        FROM PatenteCoordinador 
        WHERE idPatente = " + idpatente + @" 
        UNION 
        SELECT idProfesor 
        FROM PatenteProfesor 
        WHERE idPatente = " + idpatente + @" 
        UNION 
        SELECT idEstudiante 
        FROM PatenteEstudiante 
        WHERE idPatente = " + idpatente + @" 
    ) AS PatentesAsignadas";

            DAO da = new DAO();
            if (da.ExecuteScalar(query) > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        public static List<Patente> ObtenerTodasLasPatentes()
        {
            string query = "SELECT idPatente, nombre\r\nFROM Patente\r\nWHERE idPatente > 27;\r\n";
            DAO dAO = new DAO();
            DataSet ds = dAO.ExecuteDataSet(query);

            List<Patente> patentes = new List<Patente>();
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    Patente patente = new Patente
                    {
                        Id = int.Parse(row["idPatente"].ToString()),
                        Nombre = row["nombre"].ToString()
                    };
                    patentes.Add(patente);
                }
            }

            return patentes;
        }
        public static void ActualizarNombrePatente(int idPatente, string nombreCifrado)
        {
            string query = "UPDATE Patente SET nombre = '" + nombreCifrado + "' WHERE idPatente = " + idPatente;
            DAO dAO = new DAO();
            dAO.ExecuteNonQuery(query);
        }


        #endregion

        #region Obtener patentes Disponibles
        public static DataSet ObtenerPatentesDisponibles(int idFamilia, string tipo)
        {
            string query = @"
        SELECT * FROM Patente
        WHERE idPatente NOT IN (
            SELECT idPatente FROM PatenteFamilia WHERE idFamilia = " + idFamilia + ") AND Rol LIKE '%" + tipo + "%'";
    
        DAO dAO = new DAO();
            DataSet ds = dAO.ExecuteDataSet(query);

            return ds;
        }
        #endregion
        public static DataSet ObtenerPatentesAsignadas(int idFamilia, string tipo)
        {
            string query = @"
        SELECT P.* 
        FROM Patente P
        INNER JOIN PatenteFamilia PF ON P.idPatente = PF.idPatente
        WHERE PF.idFamilia = " + idFamilia + " AND P.Rol LIKE '%" + tipo + "%'";

            DAO dAO = new DAO();
            DataSet ds = dAO.ExecuteDataSet(query);

            return ds;
        }
        public static void AsignarPatenteFlia(int idFamilia, int idPatente)
        {
            string query = "INSERT INTO PatenteFamilia (idFamilia, idPatente) VALUES (" + idFamilia + ", " + idPatente + ")";

            DAO dAO = new DAO();
            dAO.ExecuteNonQuery(query);
            SeguridadSistemaDAL.CalcularDigitVerif("PatenteFamilia", "idFamilia");
        }

        public static void DesasociarPatenteDeFamilia(int idFamilia, int idPatente)
        {
            string query = "DELETE FROM PatenteFamilia WHERE idFamilia = " + idFamilia + " AND idPatente = " + idPatente;
            DAO dAO = new DAO();
            dAO.ExecuteNonQuery(query);
            SeguridadSistemaDAL.CalcularDigitVerif("PatenteFamilia", "idFamilia");

        }

        public static void AsignarPatenteAUsuario(int idUsuario, int idPatente, string rol)
        {
            string query = "INSERT INTO Patente" + rol + " (idPatente"+rol+",id"+rol+", idPatente) VALUES ("+ ProximoId1(rol)+", "+ idUsuario + ", " + idPatente + ")";

            DAO dAO = new DAO();
            dAO.ExecuteNonQuery(query);
            SeguridadSistemaDAL.CalcularDigitVerif("Patente"+rol, "id"+rol);

        }

        public static void DesasociarPatenteDeUsuario(int idUsuario, int idPatente, string rol)
        {
            string query = "DELETE FROM Patente" + rol + " WHERE id"+rol+" = " + idUsuario + " AND idPatente = " + idPatente;

            DAO dAO = new DAO();
            dAO.ExecuteNonQuery(query);
            SeguridadSistemaDAL.CalcularDigitVerif("Patente" + rol, "id" + rol);

        }

        public static DataSet ObtenerPatentesAsignadas1(int idUsuario, string rol)
        {
            string query = @"
        SELECT P.* 
        FROM Patente P
        INNER JOIN Patente"+rol+ " PF ON P.idPatente = PF.idPatente WHERE PF.id"+rol+" = " + idUsuario + " AND P.Rol LIKE '%" + rol + "%'";

            DAO dAO = new DAO();
            DataSet ds = dAO.ExecuteDataSet(query);

            return ds;
        }

        public static DataSet ObtenerPatentesDisponibles1(int idUsuario, string rol)
        {
            string query = @"
        SELECT * FROM Patente
        WHERE idPatente NOT IN (
            SELECT idPatente FROM Patente"+rol+" WHERE id"+rol+" = " + idUsuario + ") AND Rol LIKE '%" + rol + "%'";

            DAO dAO = new DAO();
            DataSet ds = dAO.ExecuteDataSet(query);

            return ds;
        }
    }
}
