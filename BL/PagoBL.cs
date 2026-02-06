using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BE;
using DAL;

namespace BL
{
    public class PagoBL
    {
        public List<Pago> ListarPagos(int id)
        {
            return PagoDAL.BuscarPagos(id);
        }

        public int AltaPago(Pago a)
        {
            return PagoDAL.AltaPago(a);
        }

        public int VerificarPago(int idCurso, int idEstudiante)
        {
            
            
            return PagoDAL.VerificarPago(idCurso, idEstudiante);
        }
    }
}
