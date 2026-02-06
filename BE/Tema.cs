using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Tema
    {
        public int IdTema { get; set; }
        public string Descripcion { get; set; }
        public string Nombre { get; set; }
        public int idcurso { get; set; }
        public int idcoordinador { get; set; }
    }
}
