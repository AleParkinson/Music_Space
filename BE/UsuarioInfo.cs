using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class UsuarioInfo
    {
        public string Correo { get; set; }
        public string NombreCompleto { get; set; }

        public UsuarioInfo(string correo, string nombre, string apellido)
        {
            Correo = correo;
            NombreCompleto = $"{nombre} {apellido}";
        }

        public override string ToString()
        {
            return NombreCompleto;
        }
    }
}
