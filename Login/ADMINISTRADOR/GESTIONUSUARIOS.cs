using BE;
using BL;
using Login.PROFESOR;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Login.ADMINISTRADOR
{
    public partial class GESTIONUSUARIOS : Form, IObserver
    {
        #region ObserverMultidioma
        private ManejadorLenguaje _languageManager = new ManejadorLenguaje();

        public string MensajeConfirmacion { get; private set; }
        public string titulomensaje { get; private set; }
        public string mensajegrilla { get; private set; }
        public string mail { get; internal set; }
        public string rol { get; internal set; }
        public string mensaje { get; private set; }
        public string mensaje2 { get; private set; }
        public string manual { get; private set; }
        public string manual1 { get; private set; }
        public string descarga { get; private set; }
        public string manual2 { get; private set; }
        public string archivo { get; private set; }
        public string manual3 { get; private set; }
        public string ayuda { get; private set; }
        public string descargar { get; private set; }

        public GESTIONUSUARIOS(ManejadorLenguaje languageManager)
        {
            InitializeComponent();

            _languageManager = languageManager;
            _languageManager.Attach(this); // Suscribirse al LanguageManager

            UpdateLanguage(_languageManager.Language);
            this.KeyPreview = true;
        }

        public void UpdateLanguage(string language)
        {
            if (language == "es")
            {
                Thread.CurrentThread.CurrentUICulture = new CultureInfo("es-ES");

                this.Text = "Music's Space";
                this.BackgroundImage = Image.FromFile(@"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Listado usuarios ADM ESPANOL.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;

                MensajeConfirmacion = "¿Desea eliminar este usuario?";
                titulomensaje = "Confirmación de Eliminación";

                mensajegrilla = "Por favor, seleccione un usuario para continuar";

                button1.Text = "Bloquear Usuario";
                btndesbloquearusuario.Text = "Desbloquear Usuario";
                lblvolver.Text = "Volver Atrás";
                btneliminarusuario.Text = "Eliminar Usuario";
                mensaje = $" No se puede eliminar este usuario porque la patente ";
                mensaje2 = $" no se puede desagsignar porque no está asignada a ninguna otra familia o usuario.";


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
                this.BackgroundImage = Image.FromFile(@"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Listado usuarios ADM  INGLES.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;

                MensajeConfirmacion = "Would you like to delete this user?";
                titulomensaje = "Delete Confirmation";

                mensajegrilla = "Please select a user to continue.";

                button1.Text = "Block User";
                btndesbloquearusuario.Text = "Unblock User";
                lblvolver.Text = "Go Back";
                btneliminarusuario.Text = "Delete User";

                mensaje = $"This user cannot be deleted because the permission ";
                mensaje2 = $" cannot be unassigned because it is not assigned to any other family or user.";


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
        AdministradorBL adm = new AdministradorBL();
        PatenteBL patente = new PatenteBL();
        SeguridadSistemaBL seg = new SeguridadSistemaBL();

     
        #endregion

        #region Load
        private void GESTIONUSUARIOS_Load(object sender, EventArgs e)
        {
            Actualizar();

            if (patente.ValidarPatente(rol, adm.ObtenerIdAdministrador(mail), 36) >= 1)
            {
                button1.Visible = true;
            }
            else
            {
                button1.Visible = false;
            }
            if (patente.ValidarPatente(rol, adm.ObtenerIdAdministrador(mail), 37) >= 1)
            {
                btndesbloquearusuario.Visible = true;
            }
            else
            {
                btndesbloquearusuario.Visible = false;
            }
            if (patente.ValidarPatente(rol, adm.ObtenerIdAdministrador(mail), 47) >= 1)
            {
                btneliminarusuario.Visible = true;
            }
            else
            {
                btneliminarusuario.Visible = false;
            }
        }
        #endregion

        #region Desbloquear Usuarios
        private void btndesbloquearusuario_Click(object sender, EventArgs e)
        {
            if (listBoxBloqueados.SelectedItem != null)
            {
                UsuarioInfo seleccionado = (UsuarioInfo)listBoxBloqueados.SelectedItem;
                string correo = seleccionado.Correo;

                seg.UnbLockUser(correo);

                Bitacora b = new Bitacora
                {
                    Criticidad = 2,
                    Detalle = "Desbloqueo de Usuario",
                    Responsable = mail
                };
                BitacoraBL.Guardar(b);

                Actualizar();
            }
            else
            {
                MessageBox.Show(mensajegrilla);
            }
        }

        #endregion

        #region Actualizar ListBox Bloqueados
        public void Actualizar()
        {
            listBoxBloqueados.Items.Clear();
            listBoxDesbloqueados.Items.Clear();

            foreach (Usuario usuario in UsuarioBL.ListarUsuarioBloqueados())
            {
                listBoxBloqueados.Items.Add(new UsuarioInfo(usuario.correo, usuario.Nombre, usuario.apellido));
            }

            foreach (Usuario usuario in UsuarioBL.ListarUsuarioNoBloqueados())
            {
                listBoxDesbloqueados.Items.Add(new UsuarioInfo(usuario.correo, usuario.Nombre, usuario.apellido));
            }

            // Registro en bitácora de la desencriptación de datos
            Bitacora bitacora = new Bitacora
            {
                Criticidad = 2,
                Detalle = "Desencriptación de datos de Usuario",
                Responsable = mail
            };
            BitacoraBL.Guardar(bitacora);
        }


        #endregion

        #region Bloquear
        private void button1_Click(object sender, EventArgs e)
        {
            if (listBoxDesbloqueados.SelectedItem != null)
            {
                UsuarioInfo seleccionado = (UsuarioInfo)listBoxDesbloqueados.SelectedItem;
                string mcorreo = seleccionado.Correo;

                SeguridadSistemaBL s = new SeguridadSistemaBL();
                byte[] key = Encoding.UTF8.GetBytes("EstaEsUnaClaveSegura!");
                byte[] ivcorreo = new byte[16];

                string correoCifrado = s.Cifrado(mcorreo, key, ivcorreo);
                seg.BlockUser(correoCifrado);

                Bitacora b = new Bitacora
                {
                    Criticidad = 2,
                    Detalle = "Bloqueo de Usuario",
                    Responsable = mail
                };
                BitacoraBL.Guardar(b);

                Actualizar();
            }
            else
            {
                MessageBox.Show(mensajegrilla);
            }
        }

        #endregion

        #region Volver
        private void lblvolver_Click(object sender, EventArgs e)
        {
            ADMINISTRADOR1 adm = new ADMINISTRADOR1(_languageManager);
            adm.rol=rol;
            adm.mail=mail;
            this.Hide();
            adm.Show();
            this.Close();
        }
        #endregion

        #region Elimnar
        private void btneliminarusuario_Click(object sender, EventArgs e)
        {
            UsuarioInfo usuarioSeleccionado = null;

            // Verificar cuál de los ListBox tiene un usuario seleccionado
            if (listBoxBloqueados.SelectedItem != null && listBoxDesbloqueados.SelectedItem == null)
            {
                usuarioSeleccionado = (UsuarioInfo)listBoxBloqueados.SelectedItem;
            }
            else if (listBoxDesbloqueados.SelectedItem != null && listBoxBloqueados.SelectedItem == null)
            {
                usuarioSeleccionado = (UsuarioInfo)listBoxDesbloqueados.SelectedItem;
            }
            else if (listBoxBloqueados.SelectedItem != null && listBoxDesbloqueados.SelectedItem != null)
            {
                MessageBox.Show("Seleccione un usuario de un solo listado para continuar.");
                return;
            }
            else
            {
                MessageBox.Show(mensajegrilla);
                return;
            }

            string correoSeleccionado = usuarioSeleccionado.Correo;

            // Determinar el tipo de usuario utilizando el correo
            string tipousuario;
            int tipoUsuarioId = UsuarioBL.IdentificarUsuario(correoSeleccionado);

            if (tipoUsuarioId == -1)
            {
                tipousuario = "Estudiante";
            }
            else if (tipoUsuarioId == 0)
            {
                tipousuario = "Profesor";
            }
            else if (tipoUsuarioId == 1)
            {
                tipousuario = "Coordinador";
            }
            else if (tipoUsuarioId == 3)
            {
                tipousuario = "Administrador";
            }
            else
            {
                tipousuario = "Usuario no encontrado";
            }

            int idusuario = UsuarioBL.ObtenerId(correoSeleccionado, tipousuario);

            // Confirmación de eliminación
            DialogResult result = MessageBox.Show(MensajeConfirmacion, titulomensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                UsuarioBL user = new UsuarioBL();  // Objeto para manipular usuarios

                // Obtener la lista de patentes asociadas al usuario seleccionado
                List<Patente> patentesAsignadas = PatenteBL.ListarPatenteAsignadas1(idusuario, tipousuario);

                foreach (Patente patente in patentesAsignadas)
                {
                    // Verificar si la patente se puede eliminar
                    bool puedeEliminar = PatenteBL.VerificarPatenteSinAsignar(patente.Id);
                    if (!puedeEliminar)
                    {
                        MessageBox.Show(mensaje + patente.Nombre + mensaje2);
                        return;
                    }
                }

                // Desasociar las patentes del usuario y eliminar al usuario
                UsuarioBL.EliminarUsuario(correoSeleccionado, tipousuario); // Llamada al método en la DAL para eliminar el usuario
                UsuarioBL.EliminarPatenteUsuario(idusuario, tipousuario);

                // Registrar en bitácora la eliminación
                Bitacora b = new Bitacora
                {
                    Criticidad = 2,
                    Detalle = "Eliminación Usuario",
                    Responsable = mail
                };
                BitacoraBL.Guardar(b);

                // Registrar en bitácora el cálculo de dígitos verificadores
                b.Criticidad = 2;
                b.Detalle = "Calculo Digitos Verificadores";
                b.Responsable = mail;
                BitacoraBL.Guardar(b);

                // Actualizar listas
                Actualizar();
            }
        }
        #endregion

        #region F1
        private void GESTIONUSUARIOS_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                try
                {
                    // Nombre del tema específico (ruta dentro del CHM)
                    string temaEspecifico = @"PantallaListaUsuarios.htm"; // Reemplaza con el tema correcto

                    // Abrir el tema específico
                    Help.ShowHelp(this, helpProvider1.HelpNamespace, HelpNavigator.Topic, temaEspecifico);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al abrir la sección de ayuda: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        #endregion
    }
}
