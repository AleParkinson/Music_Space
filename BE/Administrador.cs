using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Administrador : Usuario
    {

        private int idAdministrador;
        public int IdAdministrador
        {
            get { return idAdministrador; }
            set { idAdministrador = value; }
        }


        public DateTime FechaContratacion { get; set; }
   

    }
}
