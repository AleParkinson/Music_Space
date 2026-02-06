using BL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Login
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Crear una instancia del ManejadorLenguaje
            ManejadorLenguaje languageManager = new ManejadorLenguaje();

            // Crear y mostrar el formulario de inicio (LogIn), pasando el ManejadorLenguaje
            LogIn loginForm = new LogIn(languageManager);

            // Ejecutar la aplicación con el formulario de inicio
            Application.Run(loginForm);
        }
    }
}
