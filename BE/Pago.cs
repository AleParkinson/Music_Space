using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Pago
    {
        public int id {  get; set; }
        public string metodo {  get; set; }
        public float monto { get; set; }
        public DateTime fecha { get; set; } 

        public int idEstudiante {  get; set; } 
        public int idCurso {  get; set; }   
    }
}
