using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Bitacora
    {
        public int IdBitacora { get; set; } // Identificador único para la bitácora
        public int Criticidad { get; set; } // Nivel de criticidad del evento registrado
        public string Detalle { get; set; } // Detalle del evento registrado
        public string Responsable { get; set; } // Persona responsable del evento
        public DateTime FechaRegistro { get; set; }

        // Constructor por defecto
        public Bitacora() { }

        // Constructor parametrizado
        public Bitacora(int idBitacora, int criticidad, string detalle, string responsable)
        {
            IdBitacora = idBitacora;
            Criticidad = criticidad;
            Detalle = detalle;
            Responsable = responsable;
        }
    }

}
