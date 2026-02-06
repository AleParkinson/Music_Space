using BE;
using BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Security.Policy;
using System.IO;

namespace Login
{
    public partial class RegenerarContrasena : Form, IObserver
    {
        #region ObserverMultiIdioma
        private ManejadorLenguaje _languageManager;

        public RegenerarContrasena(ManejadorLenguaje languageManager)
        {
            InitializeComponent();
            _languageManager = languageManager;
            _languageManager.Attach(this);
            UpdateLanguage(_languageManager.Language);
            this.KeyPreview=true;
        }

        public void UpdateLanguage(string language)
        {
            if (language == "es")
            {
                this.Text = "Music's Space";
                this.BackgroundImage = Image.FromFile(@"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Regenerar contrasena espanol.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;
                imagen = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Regenerar contrasena espanol 1.png";
                imagen2 = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Regenerar contrasena espanol codigo.png";
                mensajecodigo = "Código incorrecto. Por favor, vuelve a ingresarlo";
                subject = "Código de verificación para restablecer contraseña";
                body = $"Tu código de verificación es: {codigo}. Este código expirará en 10 minutos.";
                mensajetiempo = "Se excedio el tiempo para poner el codigo. Por favor, regenere uno nuevo.";
                mensajeexistencia = "No existe el mail en el sistema";
                mensaje = "Ingrese su mail para poder recibir el codigo de verificacion";
                mensaje1 = "Ayuda contraseña";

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
                this.BackgroundImage = Image.FromFile(@"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Regenerar contrasena ingles.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;
                imagen = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Regenerar contrasena ingles 1.png";
                imagen2 = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Regenerar contrasena ingles codigo.png";
                mensajecodigo = "Incorrect code. Please re-enter it.";

                subject = "Verification code to reset password.";
                mensajetiempo = "The time to enter the code has expired. Please generate a new one.";
                mensajeexistencia = "The email does not exist in the system";
                mensaje = "Enter your email to receive the verification code.";
                mensaje1 = "Password Help";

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

        #region Load
        private void RegenerarContrasena_Load(object sender, EventArgs e)
        {
            txtcodigo.Visible = false;
            lblaceptar.Visible = false;
            lblreenviar.Visible = false;
        }
        #endregion

        #region Declaraciones
        DateTime horarioactual = DateTime.Now;
        public string imagen {  get; set; } 
        public string imagen2 { get; set; } 
        public string codigo { get; set; }
        
        public string mensajecodigo {  get; set; }
        public string subject { get; set; }
        public string body { get; set; }
        public string mensajetiempo { get; set; }   
        
        public string mensajeexistencia {  get; set; }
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
        public string mail {  get; set; }

        UsuarioBL usuariobl = new UsuarioBL();

        #endregion

        #region GenerarCodigoVerificador
        public string GeneradorCodigoAleatorio()
        {
            const string caracteresPermitidos = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

            int longitud = 6;
            Random random = new Random();


            string codigo = new string(Enumerable.Repeat(caracteresPermitidos, longitud)
            .Select(s => s[random.Next(s.Length)]).ToArray());
            return codigo;

        }



        #endregion

        #region EnviarMail 
        public void EnviarCorreo(string destinatario, string codigo)
        {
            MailMessage mail = new MailMessage();
            mail.From = new MailAddress("musicsspace421@gmail.com");
            mail.To.Add(destinatario);
            mail.Subject = subject;
            mail.Body = body;

            SmtpClient smtpClient = new SmtpClient("smtp.gmail.com");
            smtpClient.Port = 587; // Utiliza TLS en el puerto 587
            smtpClient.Credentials = new NetworkCredential("musicsspace421@gmail.com", "qokc dofz wguq klrg"); // Usa la contraseña de aplicación generada
            smtpClient.EnableSsl = true; // Asegúrate de que SSL esté habilitado

            smtpClient.Send(mail);
        }
        #endregion

        #region Regenerar
        private void lblregenerar_Click(object sender, EventArgs e)
        {
                            mail=txtcorreo.Text;

            if (UsuarioBL.IdentificarUsuario(txtcorreo.Text) != 2)
            {
                this.BackgroundImage = Image.FromFile(imagen2);
                codigo = GeneradorCodigoAleatorio();
                if (_languageManager.Language == "es")
                {
                    body = $"Tu código de verificación es: {codigo}. Este código expirará en 10 minutos.";

                }
                if (_languageManager.Language == "en")
                {
                    body = $"Your verification code is: {codigo}. This code will expire in 10 minutes.";

                }
                EnviarCorreo(txtcorreo.Text, codigo);

                txtcorreo.Visible = false;
                txtcodigo.Visible = true;
                lblreenviar.Visible = true;
                lblaceptar.Visible = true;
                this.lblregenerar.Visible = false;
                tcodigo.Start();

            }
            else
            {
                MessageBox.Show(mensajeexistencia);
            }
        }
        #endregion

        #region Timer de Codigo
        private void timer1_Tick(object sender, EventArgs e)
       {
            if ((DateTime.Now - horarioactual).TotalMinutes >= 1)
            {
                lblregenerar.Enabled = false;

                this.BackgroundImageLayout = ImageLayout.Stretch;
                tcodigo.Stop();
                codigo = " ";
                MessageBox.Show(mensajetiempo);
            }
            
        }

        #endregion
        
        #region Boton Aceptar

        private void lblaceptar_Click(object sender, EventArgs e)
                    {
            if (txtcodigo.Text == codigo)
            {
                MessageBox.Show("exitoso");
                CambioContrasena a = new CambioContrasena(_languageManager);
                tcodigo.Stop();
                a.mail=mail;
                a.Show();
            }
            else
            {
                MessageBox.Show(mensajecodigo);
            }
        }
        #endregion

        #region Boton Reenviar

        private void lblreenviar_Click(object sender, EventArgs e)
        {
            codigo = GeneradorCodigoAleatorio();
            if (_languageManager.Language == "es")
            {
                body = $"Tu código de verificación es: {codigo}. Este código expirará en 10 minutos.";
            }
            if (_languageManager.Language == "en")
            {
                body = $"Your verification code is: {codigo}. This code will expire in 10 minutes.";
            }
            EnviarCorreo(txtcorreo.Text, codigo);
            tcodigo.Start();
        }

        #endregion

        private void RegenerarContrasena_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {

                try
                {
                    // Nombre del tema específico (ruta dentro del CHM)
                    string temaEspecifico = @"PantallaRegenerarContrasena.htm"; // Reemplaza con el tema correcto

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
