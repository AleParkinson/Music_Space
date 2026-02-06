using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class TemaBL
    {

        #region ListarTemas
        public static List<Tema> Listar(int id)
        {

            return TemaDAL.ListarTemasCursos(id);
        }

        public static int New(Tema tema)
        {
           return TemaDAL.AltaTema(tema);
        }

        public static int ProximoId()
        {
            return TemaDAL.ProximoId1();
        }
        #endregion

        public static int Eliminar(int id)
        {
            return TemaDAL.BajaTema(id);
        }
        public static int Modificar(Tema t)
        {
            return TemaDAL.ActualizarTema(t);
        }
    }
}
