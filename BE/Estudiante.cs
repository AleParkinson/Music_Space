using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Estudiante : Usuario
    {
		private int id;

		public int Id
		{                                       
			get { return id; }
			set { id = value; }
		}
		private int numlegajo;

		public int Numlegajo
		{
			get { return numlegajo; }
			set { numlegajo = value; }
		}


    }
}
