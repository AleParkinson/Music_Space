using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Profesor : Usuario
    {
        public string especialidad {  get; set; }
        public DateTime FechadeContratacion { get; set; }
        private int id;
        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        public int edad { get; set; }
    }
}
