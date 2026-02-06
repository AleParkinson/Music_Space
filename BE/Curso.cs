using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Curso
    {

        public int IdCurso { get; set; }
        public string NombreCurso { get; set; }
        public string Descripcion { get; set; }
        public string HorarioInicio { get; set; } // Actualizado de DiaCurso
        public string HorarioFin { get; set; } // Nueva propiedad
        public string DiasDisponibles { get; set; } // Nueva propiedad
        public int? CupoCurso { get; set; } // Nullable
        public float PrecioCurso { get; set; }

        public DateTime? fechainscripcion { get; set; }
    }
}
