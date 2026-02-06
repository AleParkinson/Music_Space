using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Evaluacion
    {
        public int IdProfesor { get; set; }
        public string nombre { get; set;}
        public string tipo { get; set;}

        public int Id {get; set;}
        public int IdEstudiante {get; set;}
        public int IdCurso {get; set;}  
        public DateTime fecha {get; set;}
        public int nota {get; set;}

    }
}
