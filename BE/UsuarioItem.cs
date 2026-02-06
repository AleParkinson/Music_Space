using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class UsuarioItem
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; }
        public string Rol { get; set; }

        // Sobrescribir ToString para que el ListBox muestre el NombreCompleto
        public override string ToString()
        {
            return NombreCompleto;
        }
    }
}
