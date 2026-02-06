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
    public class BitacoraBL
    {

        public static void Guardar(Bitacora b)
        {
            SeguridadSistemaBL s = new SeguridadSistemaBL();
            byte[] key = Encoding.UTF8.GetBytes("EstaEsUnaClaveSegura!");

            byte[] ivdetalle = new byte[16];
            byte[] ivcorreo = new byte[16];
            b.Detalle  = s.Cifrado(b.Detalle, key, ivdetalle);
            b.Responsable = s.Cifrado(b.Responsable, key, ivdetalle);
            BitacoraDAL.GuardarBitacora(b);

        }

 
            public static List<Bitacora> Listar()
            {
                DataSet ds = BitacoraDAL.ListarBitacora();
                List<Bitacora> listaBitacora = new List<Bitacora>();

                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow row in ds.Tables[0].Rows)
                {
                    SeguridadSistemaBL s = new SeguridadSistemaBL();
                    byte[] key = Encoding.UTF8.GetBytes("EstaEsUnaClaveSegura!");

                    byte[] ivdetalle = new byte[16];
                    byte[] ivcorreo = new byte[16];
                    Bitacora b = new Bitacora
                    {
                            IdBitacora = Convert.ToInt32(row["idBitacora"]),
                            Criticidad = int.Parse(row["criticidad"].ToString()),
                            Detalle = s.Desencriptar(row["detalle"].ToString(),key,ivdetalle),
                            Responsable = s.Desencriptar(row["responsable"].ToString(),key,ivcorreo),
                            FechaRegistro = DateTime.Parse(row["fecha"].ToString())
                    };
                        listaBitacora.Add(b);
                    }
                }

                return listaBitacora;
            }
        

    }
}
