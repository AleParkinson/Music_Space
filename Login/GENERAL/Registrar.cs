using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BE;
using BL;
using System.IO;

namespace Login
{
    public partial class Registrar : Form, IObserver
    {
        #region Declaraciones
        SeguridadSistemaBL s = new SeguridadSistemaBL();
        UsuarioBL usuario = new UsuarioBL();
        EstudianteBL user = new EstudianteBL();
        public string mensaje {  get; set; }
        public string manual { get; private set; }
        public string manual1 { get; private set; }
        public string descarga { get; private set; }
        public string manual2 { get; private set; }
        public string archivo { get; private set; }
        public string manual3 { get; private set; }
        public string ayuda { get; private set; }
        public string descargar { get; private set; }
        #endregion
        #region ObserverMultiIdioma


        private ManejadorLenguaje _languageManager;

            public Registrar(ManejadorLenguaje languageManager)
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
                lblname.Text = "Nombre";
                lblsurname.Text = "Apellido";
                lbldate.Text = "Fecha de nacimiento";
                lblemail.Text = "Correo electrónico";
                lbladdress.Text = "Dirección";
                lbldni.Text = "DNI";
                lblpass.Text= "Contraseña";
                btnconfirmar.Text = "Confirmar";
                groupBox1.Text = "Nuevo Usuario";
                txtfecha1.Format = DateTimePickerFormat.Long;

                // Asegurar que el `DateTimePicker` use la cultura española
                txtfecha1.CustomFormat = "dddd, dd MMMM yyyy";
                mensaje = "Este mail ya se encuentra registrado en el sistema";

                manual = "Manual Ayuda Music's Space ESP.pdf";

                manual1 = "El manual de ayuda se ha descargado correctamente en: ";
                descarga = "Descarga Exitosa";
                manual2 = "El manual de ayuda no se encuentra en la carpeta especificada.";
                archivo = "Archivo no encontrado";
                manual3 = "Ocurrió un error al descargar el manual de ayuda: ";
                ayuda = "¿Desea descargar el manual de ayuda?";
                descargar = "Descargar Manual de Ayuda";

            }
            else if (language == "en")
                {
                lblname.Text = "Name";
                lblsurname.Text = "Surname";
                lbldate.Text = "Date of birth";
                lblemail.Text = "Email";
                lbladdress.Text = "Address";
                lbldni.Text = "DNI";
                lblpass.Text = "Password";
                btnconfirmar.Text = "Confirm";
                groupBox1.Text = "New User";
                mensaje = "This email is already registered in the system";

                manual = "Help Manual Music's Space EN.pdf";

                manual1 = "The help manual has been successfully downloaded to: ";
                descarga = "Download Successful";
                manual2 = "The help manual was not found in the specified folder.";
                archivo = "File Not Found";
                manual3 = "An error occurred while downloading the help manual: ";
                ayuda = "Would you like to download the help manual?";
                descargar = "Download Help Manual";


            }
        }

            private void Registrar_FormClosing(object sender, FormClosingEventArgs e)
            {
                _languageManager.Detach(this);
            }


        #endregion
        #region BotonConfirmarRegistro
        private void btnconfirmar_Click(object sender, EventArgs e)
        {
          
            if (UsuarioBL.IdentificarUsuario(txtcorreo.Text)==-2)
            {
                byte[] key = Encoding.UTF8.GetBytes("EstaEsUnaClaveSegura!");

                byte[] ivcorreo = new byte[16];
                string correo = s.Cifrado(txtcorreo.Text, key, ivcorreo).ToString();
                byte[] ivnombre = new byte[16];

                byte[] ivapellido = new byte[16];

                Estudiante usuario = new Estudiante();
                usuario.Nombre = s.Cifrado(txtnombre.Text, key, ivnombre).ToString();
                usuario.apellido = s.Cifrado(txtapellido.Text, key, ivapellido).ToString();
                usuario.FechaNac = DateTime.Parse(txtfecha1.Text);
                usuario.correo = correo;
                usuario.Direccion = txtdire.Text;
                usuario.Dni = txtdni.Text;
                usuario.Contrasena = s.Hashing(txtcontrasena.Text);

                ConfirmarRegistro(usuario);
                Bitacora b = new Bitacora();

                b.Criticidad = 2;
                b.Detalle = "Calculo Digitos Verificadores";
                b.Responsable = correo; 
                BitacoraBL.Guardar(b);
                b.Criticidad = 2;
                b.Detalle = "Alta de Usuario";
                b.Responsable = correo;
                BitacoraBL.Guardar(b);

                LogIn l = new LogIn(_languageManager);
                this.Hide();
                l.Show();
                this.Close();


            }
            else
            {
                MessageBox.Show(mensaje);
            }

        }
        public void ConfirmarRegistro(Estudiante e)
        {
            user.Alta(e);
        }
        #endregion
        private void Registrar_Load(object sender, EventArgs e)
        {

        }

        private void txtapellido_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtnombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void Registrar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                DialogResult dialogResult = MessageBox.Show(ayuda, descargar, MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dialogResult == DialogResult.Yes)
                {
                    try
                    {
                        // Ruta del archivo local
                        string archivoOrigen = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, manual);

                        // Ruta de destino en la carpeta Descargas del usuario
                        string carpetaDescargas = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + "\\Downloads";
                        string archivoDestino = Path.Combine(carpetaDescargas, manual);

                        // Copiar el archivo
                        if (File.Exists(archivoOrigen))
                        {
                            File.Copy(archivoOrigen, archivoDestino, true);
                            MessageBox.Show(manual + archivoDestino, descarga, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show(manual1, archivo, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(manual3 + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
