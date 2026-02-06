using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BL;
using BE;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using Login.COORDINADOR;
using Login.ADMINISTRADOR;
using System.IO;
using System.Threading;
using Org.BouncyCastle.Asn1.Crmf;

namespace Login
{
    public partial class LogIn : Form, IObserver
    { 
     
        
    #region ObserverMultidioma
private ManejadorLenguaje _languageManager = new ManejadorLenguaje();

    public LogIn(ManejadorLenguaje languageManager)
    {
        InitializeComponent();

        _languageManager = languageManager;
        _languageManager.Attach(this); // Suscribirse al LanguageManager
        cmbIdioma.SelectedIndex = 0;
        UpdateLanguage("es");
            this.KeyPreview = true;
        }

    public void UpdateLanguage(string language)
    {
        if (language == "es")
        {
            this.Text = "Music's Space";
            txtcontra.Text = "123456";
            txtcorreo.Text = "raul.fernandez@gmail.com";
            this.BackgroundImage = Image.FromFile(@"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Iniciar Sesion Espanol.png");
            this.BackgroundImageLayout = ImageLayout.Stretch;
            linkLabel1.Text = "Regístrate";
                exito = "Éxito";

                label1.Text = "Idioma";
                mensaje = "Por favor ingrese su usuario y contraseña. Si olvidó su contraseña, haga clic en 'Regenerar contraseña' para recuperarla.";
                mensaje1 = "Ayuda de Inicio Sesion";

                linkLabel1.Location = new Point(416, 226);

                manual = "Manual Ayuda Music's Space ESP.pdf";
                ayuda = "¿Desea descargar el manual de ayuda?";
                descargar = "Descargar Manual de Ayuda";
                manual1 = "El manual de ayuda se ha descargado correctamente en: ";
                descarga = "Descarga Exitosa";
                manual2 = "El manual de ayuda no se encuentra en la carpeta especificada.";
                archivo = "Archivo no encontrado";
                manual3 = "Ocurrió un error al descargar el manual de ayuda: ";

                helpProvider1.HelpNamespace = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Login\bin\Debug\Manual\ManualdeAyuda.chm";
        }
        else if (language == "en")
        {
            this.Text = "Music's Space";
            txtcontra.Text = "123456";
            txtcorreo.Text = "raul.fernandez@gmail.com";
            this.BackgroundImage = Image.FromFile(@"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Iniciar Sesion Ingles.png");
            this.BackgroundImageLayout = ImageLayout.Stretch;
            linkLabel1.Text = "Sign in";
            linkLabel1.Location = new Point(linkLabel1.Location.X - 15, linkLabel1.Location.Y);
                exito = "Success";
                label1.Text = "Language";
             mensaje = "Please enter your username and password. If you forgot your password, click 'Reset Password' to recover it.";
             mensaje1 = "Login Help";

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

    private void LogIn_FormClosing(object sender, FormClosingEventArgs e)
    {
        _languageManager.Detach(this); // Desuscribirse cuando el formulario se cierra
    }

    private void cmbIdioma_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cmbIdioma.SelectedIndex == 0)
        {
            _languageManager.Language = "es";
        }
        if (cmbIdioma.SelectedIndex == 1)
        {
            _languageManager.Language = "en";
        }
    }
    #endregion

    #region Declaraciones
    SeguridadSistemaBL seg = new SeguridadSistemaBL();
    #endregion

           
    private void LogIn_Load(object sender, EventArgs e)
    {
            //PatenteBL.CifrarNombresPatente();
            //seg.CalcularDigitVerif();

            SeguridadSistemaBL.InicializarConexion();
            this.KeyDown += new KeyEventHandler(LogIn_KeyDown);
        }

    #region Intentos Incorrectos
    private Dictionary<string, int> DiccionarioIntentos = new Dictionary<string, int>();
    #endregion

    private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        Registrar();
    }

    public void Registrar()
    {
        Registrar form = new Registrar(_languageManager);
            this.Hide();
        form.ShowDialog();
            this.Close();
    }

    #region Declaraciones
    EstudianteBL user = new EstudianteBL();
    UsuarioBL usuario = new UsuarioBL();
        Bitacora b = new Bitacora();
        public string exito {  get; set; }  
    public string rol { get; set; }
        public string mensaje { get; private set; }
        public string mensaje1 { get; private set; }
        public string manual { get; private set; }
        public string ayuda { get; private set; }
        public string descargar { get; private set; }
        public string manual1 { get; private set; }
        public string descarga { get; private set; }
        public string manual2 { get; private set; }
        public string archivo { get; private set; }
        public string manual3 { get; private set; }
        #endregion

        private void IniciarSesionlbl_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
            UsuarioBL user = new UsuarioBL();
        string correo = txtcorreo.Text;
        string contrasena = txtcontra.Text;

        int resultado = user.IniciarSesion(correo, contrasena);

        switch (resultado)
        {
            case 1:
                // Inicio de sesión exitoso
                MessageBox.Show(_languageManager.GetMensaje("inicioSesionExitoso"), exito, MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Determinar el rol del usuario
                int rolUsuario = UsuarioBL.IdentificarUsuario(correo);

                if (rolUsuario == -1)
                {
                    MessageBox.Show(_languageManager.GetMensaje("estudiante"));
                    ESTUDIANTE1 estudianteForm = new ESTUDIANTE1(_languageManager);
                    estudianteForm.MAIL = correo;
                    estudianteForm.rol = "Estudiante";
                        Bitacora b = new Bitacora();
                        b.Criticidad = 2;
                        b.Detalle = "Inicio de Sesion";
                        b.Responsable = txtcorreo.Text;
                        BitacoraBL.Guardar(b);
                        this.Hide();
                        estudianteForm.Show();
             

                    }
                else if (rolUsuario == 0)
                {
                    MessageBox.Show(_languageManager.GetMensaje("profesor"));
                    Profesor127 profesorForm = new Profesor127(_languageManager);
                    profesorForm.mail = correo;
                    profesorForm.rol = "Profesor";
                        Bitacora b = new Bitacora();
                        b.Criticidad = 2;
                        b.Detalle = "Inicio de Sesion";
                        b.Responsable = txtcorreo.Text;
                        BitacoraBL.Guardar(b);
                        this.Hide();

                        profesorForm.Show();
                 
                }
                else if (rolUsuario == 1)
                {
                    MessageBox.Show(_languageManager.GetMensaje("coordinador"));
                    COORDINADOR1 coordinadorForm = new COORDINADOR1(_languageManager);
                    coordinadorForm.mail = correo;
                    coordinadorForm.rol = "Coordinador";
                        Bitacora b = new Bitacora();
                        b.Criticidad = 2;
                        b.Detalle = "Inicio de Sesion";
                        b.Responsable = txtcorreo.Text;
                        BitacoraBL.Guardar(b);
                        this.Hide();
                        coordinadorForm.Show();
                     
                }
                else if (rolUsuario == 3)
                {
                    MessageBox.Show(_languageManager.GetMensaje("administrador"));
                    ADMINISTRADOR1 adminForm = new ADMINISTRADOR1(_languageManager);
                    adminForm.mail = correo;
                    adminForm.rol = "Administrador";
                        Bitacora b = new Bitacora();
                        b.Criticidad = 2;
                        b.Detalle = "Inicio de Sesion";
                        b.Responsable = txtcorreo.Text;
                        BitacoraBL.Guardar(b);
                        this.Hide();
                        adminForm.Show();
                       
                }
                break;

            case 0:
                // Contraseña incorrecta
                MessageBox.Show(_languageManager.GetMensaje("contraseñaIncorrecta"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    b.Criticidad = 2;
                    b.Detalle = "Error de coincidencia de contraseña";
                    b.Responsable = txtcorreo.Text;

                    BitacoraBL.Guardar(b);
                    break;


            case -1:
                // Usuario no encontrado
                MessageBox.Show(_languageManager.GetMensaje("usuarioNoEncontrado"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
 
                    break;

            case -2:
                // Usuario bloqueado
                MessageBox.Show(_languageManager.GetMensaje("cuentaBloqueada"), "Cuenta bloqueada", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    b.Criticidad = 2;
                    b.Detalle = "Bloqueo de Usuario";
                    b.Responsable = txtcorreo.Text;

                    BitacoraBL.Guardar(b);
                    break;

            case -3:
                // Usuario bloqueado después de tres intentos fallidos
                MessageBox.Show(_languageManager.GetMensaje("cuentaBloqueadaIntentos"), "Cuenta bloqueada", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    b.Criticidad = 2;
                    b.Detalle = "Bloqueo de Usuario";
                    b.Responsable = txtcorreo.Text;

                    BitacoraBL.Guardar(b);
                    break;

            default:
                // Error inesperado
                MessageBox.Show("Ha ocurrido un error inesperado. Por favor, intenta nuevamente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
                    break;
        }
    }

    #region LimpiezadeTxt
    private void txtcorreo_Click(object sender, EventArgs e)
    {
        txtcorreo.Text = "";
    }

    private void txtcontra_Click(object sender, EventArgs e)
    {
        txtcontra.Text = "";
    }

    private void txtcontra_TextChanged(object sender, EventArgs e)
    {

    }

    private void LimpiarTxt()
    {
        txtcorreo.Clear();
        txtcontra.Clear();
    }

    private void txtcontra_Click_1(object sender, EventArgs e)
    {
        txtcontra.Text = "";
    }
    #endregion

    private void lblregenerarcontrasena_Click(object sender, EventArgs e)
    {
            this.Hide();
            RegenerarContrasena re = new RegenerarContrasena(_languageManager);
            re.ShowDialog();
        }

    private void label1_Click(object sender, EventArgs e)
    {

    }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void LogIn_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                try
                {
                    // Nombre del tema específico (ruta dentro del CHM)
                    string temaEspecifico = @"PantallaInicioSesion.htm"; // Reemplaza con el tema correcto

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

