using BE;
using BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Login.ADMINISTRADOR
{
    public partial class GESTIONPatente : Form,IObserver
    {
        #region ObserverMultidioma
        private ManejadorLenguaje _languageManager = new ManejadorLenguaje();


        // Variables para encabezados del DataGridView
   
   


        public GESTIONPatente(ManejadorLenguaje languageManager)
        {
            InitializeComponent();

            _languageManager = languageManager;
            _languageManager.Attach(this); // Suscribirse al LanguageManager

            UpdateLanguage(_languageManager.Language);
            this.KeyPreview=true;
        }

        public void UpdateLanguage(string language)
        {
            if (language == "es")
            {

                this.Text = "Music's Space";
                this.BackgroundImage = Image.FromFile(@"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\ADMPATENTE ESPANOL.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;
                MensajeConfirmacion = "Modificación exitosa. ¿Desea continuar modificando?";
                titulomensaje = "Confirmación de Cambio";
                direccionperfil1 = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Primer Pantalla ADM.png";
                mensajegrilla = "Por favor, seleccione un usuario para continuar";
                direccionp1 = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Primer Pantalla ADM.png";
                mensaje = "La familia fue eliminada exitosamente.";
                mensajeeliminar = "Confirmación";
                mensaje1 = "No se pudo eliminar la familia porque alguna patente no está asignada a ninguna otra familia o usuario.";
                mesajenoeliminado = "Error";
                // Asignar encabezados en español
                lblvolver.Text = "Volver Atrás";


                label1.Text = "Listado de usuarios";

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
                this.BackgroundImage = Image.FromFile(@"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\ADMPATENTE INGLES.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;
                MensajeConfirmacion = "Modification successful. Would you like to continue editing?";
                titulomensaje = "Change Confirmation";
                direccionperfil1 = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Primer Pantalla ADM Ingles.png";
                mensajegrilla = "Please select a user to continue.";
                direccionp1 = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Primer Pantalla ADM Ingles.png";
                mensaje = "The family was successfully deleted.";
                mensajeeliminar = "Confirmation";
                // Asignar encabezados en inglés
                lblvolver.Text = "Go Back";
                mensaje1 = "The family could not be deleted because some patents are not assigned to any other family or user.";
                mesajenoeliminado = "Error";
                label1.Text = "List of users";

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

            // Actualizar encabezados del DataGridView después de cambiar el idioma
        }



        #endregion

        #region Declaraciones
        AdministradorBL adm = new AdministradorBL();
        PatenteBL patente = new PatenteBL();
        SeguridadSistemaBL seg = new SeguridadSistemaBL();
        FamiliaBL familia = new FamiliaBL();

        public string direccionperfil { get; private set; }
        public string MensajeConfirmacion { get; private set; }
        public string titulomensaje { get; private set; }
        public string direccionperfil1 { get; private set; }
        public string mensajegrilla { get; private set; }
        public string mensajegrilla1 { get; private set; }
        public string mail { get; internal set; }
        public string rol { get; internal set; }
        public string direccionp1 { get; set; }
        public string mensaje { get; private set; }
        public string mensajeeliminar { get; private set; }
        public string mensaje1 { get; private set; }
        public string mesajenoeliminado { get; private set; }

        public int idusuario { get; set; }
        public string rolusuario { get; set; }
        public string manual { get; private set; }
        public string manual1 { get; private set; }
        public string descarga { get; private set; }
        public string manual2 { get; private set; }
        public string archivo { get; private set; }
        public string manual3 { get; private set; }
        public string ayuda { get; private set; }
        public string descargar { get; private set; }
        #endregion

        private void GESTIONPatente_Load(object sender, EventArgs e)
        {
            CargarUsuarios();
            if (patente.ValidarPatente(rol, adm.ObtenerIdAdministrador(mail), 48) >= 1)
            {
                btngestionar.BackColor = Color.Transparent;
                btngestionar.MouseEnter += btnasignar_MouseEnter;
                btngestionar.MouseLeave += btnasignar_MouseLeave;
                btngestionar.Click -= btnasignar_Click;
                btngestionar.Click += btnasignar_Click;
            }
            else
            {
                btngestionar.BackColor = ColorTranslator.FromHtml("#91a4cf");
                btngestionar.MouseEnter -= btnasignar_MouseEnter;
                btngestionar.MouseLeave -= btnasignar_MouseLeave;
                btngestionar.Click -= btnasignar_Click;
            }


        }
        private void CargarUsuarios()
        {
            // Obtener la lista de todos los usuarios
            List<Usuario> usuarios = UsuarioBL.ListarUsuarios();

            // Limpiar el ListBox antes de cargar nuevos datos
            listBoxUsuarios.Items.Clear();

            // Llenar el ListBox con los objetos UsuarioItem
            foreach (Usuario usuario in usuarios)
            {
                listBoxUsuarios.Items.Add(new UsuarioItem
                {
                    Id = usuario.idUsuario,
                    NombreCompleto = $"{usuario.Nombre} {usuario.apellido}",
                    Rol = usuario.rol
                });
            }

            // Configurar el ListBox para usar la propiedad NombreCompleto como el texto mostrado
            listBoxUsuarios.DisplayMember = "NombreCompleto";
            listBoxUsuarios.ValueMember = "Id";
        }


        private void listBoxUsuarios_SelectedIndexChanged(object sender, EventArgs e)
        {
                // Verificar si hay un elemento seleccionado
                if (listBoxUsuarios.SelectedItem != null)
                {
                    // Obtener el elemento seleccionado
                    UsuarioItem usuarioSeleccionado = (UsuarioItem)listBoxUsuarios.SelectedItem;

                    // Acceder a la información del usuario seleccionado
                    int idUsuario = usuarioSeleccionado.Id;
                    string rolUsuario = usuarioSeleccionado.Rol;

                }
        }

        #region Labels Estetica

        private void btnasignar_MouseEnter(object sender, EventArgs e)
        {
            btngestionar.BackColor = Color.FromArgb(128, 155, 179, 232);

        }

        private void btnasignar_MouseLeave(object sender, EventArgs e)
        {
            btngestionar.BackColor = Color.Transparent;
        }




        #endregion
        private bool isPatenteOpened = false;
        private bool isProcessingClick = false;

        private void btnasignar_Click(object sender, EventArgs e)
        {
            if (isProcessingClick)
                return; // Si ya está procesando, salimos

            isProcessingClick = true; // Indicamos que el evento está siendo procesado

            try
            {
                if (listBoxUsuarios.SelectedItem != null && !isPatenteOpened)
                {
                    isPatenteOpened = true;

                    UsuarioItem usuarioSeleccionado = (UsuarioItem)listBoxUsuarios.SelectedItem;

                    idusuario = usuarioSeleccionado.Id;
                    rolusuario = usuarioSeleccionado.Rol;

                    GestPatente p = new GestPatente(_languageManager);
                    p.rolusuario = rolusuario;
                    p.idusuario = idusuario;
                    p.mail = mail;
                    p.rol = rol;

                    this.Hide();
                    p.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show(mensajegrilla);
                }
            }
            finally
            {
                isProcessingClick = false; // Liberamos el indicador
            }
        }




        private void lblvolver_Click(object sender, EventArgs e)
        {
            ADMINISTRADOR1 a = new ADMINISTRADOR1(_languageManager);
            a.rol = rol;
            a.mail = mail;
            this.Hide();
            a.Show();
            this.Close();   
        }

        private void GESTIONPatente_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                try
                {
                    // Nombre del tema específico (ruta dentro del CHM)
                    string temaEspecifico = @"PantallaGestionPatentes.htm"; // Reemplaza con el tema correcto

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
