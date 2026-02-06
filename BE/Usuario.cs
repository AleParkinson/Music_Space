using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Usuario
    {
		private int IdUsuario;

		public int idUsuario
		{
			get { return IdUsuario; }
			set { IdUsuario = value; }
		}
		private string nombre;

		public string Nombre
		{
			get { return nombre; }
			set { nombre = value; }
		}

		private string Apellido;

		public string apellido
		{
			get { return Apellido; }
			set { Apellido = value; }
		}

		private string direccion ;

		public string Direccion
		{
			get { return direccion ; }
			set { direccion  = value; }
		}
		private DateTime fechaNac;

		public DateTime FechaNac
		{
			get { return fechaNac; }
			set { fechaNac = value; }
		}

		private string Correo;

		public string correo
		{
			get { return Correo; }
			set { Correo = value; }
		}
		private string dni;

		public string Dni
		{
			get { return dni; }
			set { dni = value; }
		}

		private string contrasena;

		public string Contrasena
		{
			get { return contrasena; }
			set { contrasena = value; }
		}

        public string rol { get; set; }
    }
}
