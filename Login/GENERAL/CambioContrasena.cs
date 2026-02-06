using BE;
using BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;


namespace Login
{
    public partial class CambioContrasena : Form, IObserver
    {

        #region ObserverMultiIdioma
        private ManejadorLenguaje _languageManager;

        public CambioContrasena(ManejadorLenguaje languageManager)
        {
            InitializeComponent();
            _languageManager = languageManager;
            _languageManager.Attach(this);
            UpdateLanguage(_languageManager.Language);
            this.KeyPreview = true;
        }

        public void UpdateLanguage(string language)
        {
            if (language == "es")
            {
                this.Text = "Music's Space";
                this.BackgroundImage = Image.FromFile(@"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Contrasena Espanol.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;
                mensaje = "El cambio de contraseña se realizo correctamente";
                mensaje1 = "las contraseñas deben coincidir";

                manual = "Manual Ayuda Music's Space ESP.pdf";

                manual1 = "El manual de ayuda se ha descargado correctamente en: ";
                descarga = "Descarga Exitosa";
                manual2 = "El manual de ayuda no se encuentra en la carpeta especificada.";
                archivo = "Archivo no encontrado";
                manual3 = "Ocurrió un error al descargar el manual de ayuda: ";
                ayuda = "¿Desea descargar el manual de ayuda?";
                descargar = "Descargar Manual de Ayuda";
                helpProvider1.HelpNamespace = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Login\bin\Debug\Manual\ManualdeAyuda.chm";

            }
            else if (language == "en")
            {
                this.Text = "Music's Space";
                this.BackgroundImage = Image.FromFile(@"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Contrasena Ingles.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;
                mensaje = "The password was changed successfully";
                mensaje1 = "The passwords must match";
                manual = "Help Manual Music's Space EN.pdf";

                manual1 = "The help manual has been successfully downloaded to: ";
                descarga = "Download Successful";
                manual2 = "The help manual was not found in the specified folder.";
                archivo = "File Not Found";
                manual3 = "An error occurred while downloading the help manual: ";
                ayuda = "Would you like to download the help manual?";
                descargar = "Download Help Manual";
                helpProvider1.HelpNamespace = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Login\bin\Debug\Manual\ManualAyudaEN.chm";

            }
        }

        #endregion

        #region Declaraciones
        public string mail { get; set; }
        public string mensaje { get; set; }
        public string mensaje1 { get; set; }
        public string manual { get; private set; }
        public string manual1 { get; private set; }
        public string descarga { get; private set; }
        public string manual2 { get; private set; }
        public string archivo { get; private set; }
        public string manual3 { get; private set; }
        public string ayuda { get; private set; }
        public string descargar { get; private set; }

        UsuarioBL user = new UsuarioBL();

        #endregion

    
        #region boton Confirmar
        private void lblcofirmar_Click(object sender, EventArgs e)
                {

            bool esValida = Regex.IsMatch(txtcontra.Text, txtnewcontra.Text);

            if (esValida)
            {
                MessageBox.Show(mensaje);
                UsuarioBL.ActualizarContrasena(mail,txtcontra.Text,UsuarioBL.IdentificarUsuario(mail));
                Bitacora b = new Bitacora();
                b.Criticidad = 3;
                b.Detalle = "Cambio de contraseña";
                b.Responsable = mail;

                BitacoraBL.Guardar(b);

            }
            else
            {
                MessageBox.Show(mensaje1);
                Bitacora b = new Bitacora();
                b.Criticidad = 2;
                b.Detalle = "Error de coincidencia de contraseña";
                b.Responsable = mail;

                BitacoraBL.Guardar(b);

            }

            #endregion
        }

        private void CambioContrasena_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {

                try
                {
                    // Nombre del tema específico (ruta dentro del CHM)
                    string temaEspecifico = @"PantallaCambioContrasena.htm"; // Reemplaza con el tema correcto

                    // Abrir el tema específico
                    Help.ShowHelp(this, helpProvider1.HelpNamespace, HelpNavigator.Topic, temaEspecifico);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al abrir la sección de ayuda: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
