using BE;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class BitacoraDAL
    {
        public static void EncriptarBitacora(Bitacora b)
        {
            throw new NotImplementedException();
        }

        public static void GuardarBitacora(Bitacora bitacora)
        {
            bitacora.FechaRegistro = DateTime.Now;  

            string query = "INSERT INTO Bitacora (criticidad, detalle, responsable, fecha) VALUES ('"
                            + bitacora.Criticidad + "', '"
                            + bitacora.Detalle + "', '"
                            + bitacora.Responsable + "', '"
                            + bitacora.FechaRegistro.ToString("yyyy-MM-dd") + "')";


            DAO dao = new DAO();
                dao.ExecuteNonQuery(query);

            SeguridadSistemaDAL.CalcularDigitVerif("Bitacora", "idBitacora");

        }

        public static DataSet ListarBitacora()
        {
            string query = "SELECT idBitacora, criticidad, detalle, responsable, fecha FROM Bitacora";
            DAO dAO = new DAO();
            return dAO.ExecuteDataSet(query);
        }

    }
}
