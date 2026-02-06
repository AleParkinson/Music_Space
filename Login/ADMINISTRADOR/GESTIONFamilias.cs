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

namespace Login.ADMINISTRADOR
{
    public partial class GESTIONFamilias : Form,IObserver
    {
        #region ObserverMultidioma
        private ManejadorLenguaje _languageManager = new ManejadorLenguaje();


        // Variables para encabezados del DataGridView
        private string headerId;
        private string headerNombre;
        private string headerTipo;

        public string manual { get; private set; }
        public string ayuda { get; private set; }
        public string descargar { get; private set; }
        public string manual1 { get; private set; }
        public string descarga { get; private set; }
        public string manual2 { get; private set; }
        public string archivo { get; private set; }
        public string manual3 { get; private set; }

        public GESTIONFamilias(ManejadorLenguaje languageManager)
        {
            InitializeComponent();

            _languageManager = languageManager;
            _languageManager.Attach(this); // Suscribirse al LanguageManager

            UpdateLanguage(_languageManager.Language);
            ConfigurarGrillaUsuarios(); // Configurar las columnas del DataGridView
            this.KeyPreview = true;
        }

        public void UpdateLanguage(string language)
        {
            if (language == "es")
            {

                this.Text = "Music's Space";
                this.BackgroundImage = Image.FromFile(@"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\ADMGESTIONFAMILIAS Espanol.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;
                direccionperfil = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Perfil Pantalla ADM.png";
                MensajeConfirmacion = "Modificación exitosa. ¿Desea continuar modificando?";
                titulomensaje = "Confirmación de Cambio";
                direccionperfil1 = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Primer Pantalla ADM.png";
                mensajegrilla = "Por favor, seleccione una familia para continuar";
                direccionp1 = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Primer Pantalla ADM.png";
                mensaje = "La familia fue eliminada exitosamente.";
                mensajeeliminar = "Confirmación";
                mensaje1 = "No se pudo eliminar la familia porque alguna patente no está asignada a ninguna otra familia o usuario.";
                mesajenoeliminado = "Error";
                // Asignar encabezados en español
                headerId = "Id";
                headerNombre = "Nombre";
                lblvolver.Text = "Volver Atrás";
                headerTipo = "Tipo";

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
                this.BackgroundImage = Image.FromFile(@"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\ADMGESTIONFAMILIAS Ingles.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;
                direccionperfil = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Perfil Pantalla ADM Ingles.png";
                MensajeConfirmacion = "Modification successful. Would you like to continue editing?";
                titulomensaje = "Change Confirmation";
                direccionperfil1 = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Primer Pantalla ADM Ingles.png";
                mensajegrilla = "Please select a family to continue.";
                direccionp1 = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Primer Pantalla ADM Ingles.png";
                mensaje = "The family was successfully deleted.";
                mensajeeliminar = "Confirmation";
                // Asignar encabezados en inglés
                headerId = "Id";
                headerNombre = "Nambe";
                headerTipo = "Type";
                mensaje1 = "The family could not be deleted because some patents are not assigned to any other family or user.";
                mesajenoeliminado = "Error";
                lblvolver.Text = "Go Back";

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
            ActualizarEncabezadosGrillaUsuarios();
        }

        private void ConfigurarGrillaUsuarios()
        {
            grdflias.Columns.Clear();

            // Configurar las columnas comunes a todos los usuarios
            grdflias.Columns.Add("idFamilia", headerId);
            grdflias.Columns.Add("nombre", headerNombre);
            grdflias.Columns.Add("tipo", headerTipo);
   

            // Configurar propiedades del DataGridView
            grdflias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grdflias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grdflias.MultiSelect = false;
            grdflias.ReadOnly = true;
            grdflias.AllowUserToAddRows = false;
            grdflias.AllowUserToDeleteRows = false;
        }

        private void ActualizarEncabezadosGrillaUsuarios()
        {
            if (grdflias.Columns.Count > 0)
            {
                grdflias.Columns["idFamilia"].HeaderText = headerId;
                grdflias.Columns["nombre"].HeaderText = headerNombre;
                grdflias.Columns["tipo"].HeaderText = headerTipo;
      
            }
        }

        #endregion

        #region Declaraciones
        AdministradorBL adm = new AdministradorBL();
        PatenteBL patente = new PatenteBL();
        SeguridadSistemaBL seg = new SeguridadSistemaBL();
        FamiliaBL familia = new FamiliaBL();
        private int idflia;

        public string rol1 { get; private set; }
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
        #endregion

        #region Load
        private void GESTIONUSUARIOS_Load(object sender, EventArgs e)
        {
            Actualizar();
        }
        #endregion

        #region Desbloquear Usuarios
        private void btndesbloquearusuario_Click(object sender, EventArgs e)
        {
            string mcorreo = "";

            if (grdflias.SelectedRows.Count > 0)
            {
                mcorreo = grdflias.SelectedRows[0].Cells[2].Value.ToString();

                seg.UnbLockUser(mcorreo);
                Actualizar();
            }
            else
            {
                MessageBox.Show(mensajegrilla);
            }


        }
        #endregion
        #region Actualizar
        public void Actualizar()
        {
            grdflias.Rows.Clear();

            foreach (Familia flia in FamiliaBL.Listar())
            {
                grdflias.Rows.Add(
                    flia.id,
                    flia.nombre,
                    flia.tipo
                );

                Bitacora b = new Bitacora();
                b.Criticidad = 3;
                b.Detalle = "Desencriptación Tabla Familia";
                b.Responsable = mail;

                BitacoraBL.Guardar(b);
            }

        }
        #endregion

        private void GESTIONFamilias_Load(object sender, EventArgs e)
        {
            Actualizar();

            if (patente.ValidarPatente(rol, adm.ObtenerIdAdministrador(mail), 38) >= 1)
            {
                lbleliminar.BackColor = Color.Transparent;
                lbleliminar.MouseEnter += lbleliminar_MouseEnter;
                lbleliminar.MouseLeave += lbleliminar_MouseLeave;
                lbleliminar.Click -= lblcrearflia_Click;
                lbleliminar.Click += lblcrearflia_Click;
            }
            else
            {
                lbleliminar.BackColor = ColorTranslator.FromHtml("#91a4cf");
                lbleliminar.MouseEnter -= lbleliminar_MouseEnter;
                lbleliminar.MouseLeave -= lbleliminar_MouseLeave;
                lbleliminar.Click -= lblcrearflia_Click;
            }
            if (patente.ValidarPatente(rol, adm.ObtenerIdAdministrador(mail), 39) >= 1) //patente crear flia
            {
                lblasignar.BackColor = Color.Transparent;
                lblasignar.MouseEnter += lblasignar_MouseEnter;
                lblasignar.MouseLeave += lblasignar_MouseLeave;
                lblasignar.Click -= lblasignar_Click;
                lblasignar.Click += lblasignar_Click;
            }
            else
            {
                lblasignar.BackColor = ColorTranslator.FromHtml("#91a4cf");
                lblasignar.MouseEnter -= lblasignar_MouseEnter;
                lblasignar.MouseLeave -= lblasignar_MouseLeave;
                lblasignar.Click -= lblasignar_Click;
            }
            if (patente.ValidarPatente(rol, adm.ObtenerIdAdministrador(mail), 40) >= 1)//patente asignar flia a usuario
            {
                lblcrearflia.BackColor = Color.Transparent;
                lblcrearflia.MouseEnter += lblcrearflia_MouseEnter;
                lblcrearflia.MouseLeave += lblcrearflia_MouseLeave;
                lblcrearflia.Click -= lblcrearflia_Click_1;
                lblcrearflia.Click += lblcrearflia_Click_1;
            }
            else
            {
                lblcrearflia.BackColor = ColorTranslator.FromHtml("#91a4cf");
                lblcrearflia.MouseEnter -= lblcrearflia_MouseEnter;
                lblcrearflia.MouseLeave -= lblcrearflia_MouseLeave;
                lblcrearflia.Click -= lblcrearflia_Click_1;
            }
            if (patente.ValidarPatente(rol, adm.ObtenerIdAdministrador(mail), 41) >= 1)//gestion patente
            {
                lblpatente.BackColor = Color.Transparent;
                lblpatente.MouseEnter += lblpatente_MouseEnter;
                lblpatente.MouseLeave += lblpatente_MouseLeave;
                lblpatente.Click -= lblpatente_Click;
                lblpatente.Click += lblpatente_Click;
            }
            else
            {
                lblpatente.BackColor = ColorTranslator.FromHtml("#91a4cf");
                lblpatente.MouseEnter -= lblpatente_MouseEnter;
                lblpatente.MouseLeave -= lblpatente_MouseLeave;
                lblpatente.Click -= lblpatente_Click;
            }

            if (patente.ValidarPatente(rol, adm.ObtenerIdAdministrador(mail), 42) >= 1)//Desagsignar flia a usuario
            {
                lblremove.BackColor = Color.Transparent;
                lblremove.MouseEnter += lblremove_MouseEnter;
                lblremove.MouseLeave += lblremove_MouseLeave;
                lblremove.Click -= lblremove_Click;
                lblremove.Click += lblremove_Click;
            }
            else
            {
                lblremove.BackColor = ColorTranslator.FromHtml("#91a4cf");
                lblremove.MouseEnter -= lblremove_MouseEnter;
                lblremove.MouseLeave -= lblremove_MouseLeave;
                lblremove.Click -= lblremove_Click;
            }
        }

        private void lblcrearflia_Click(object sender, EventArgs e) //este es el eliminar 
        {
            if (grdflias.SelectedRows.Count > 0)
            {
                idflia = int.Parse(grdflias.SelectedRows[0].Cells[0].Value.ToString());
                rol1 = grdflias.SelectedRows[0].Cells[2].Value.ToString();

                bool eliminacionExitosa = familia.Eliminar(idflia, rol1);

                if (eliminacionExitosa)
                {
                    MessageBox.Show(mensaje, mensajeeliminar, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Bitacora b = new Bitacora();
                    b.Criticidad = 3;
                    b.Detalle = "Eliminación Familia";
                    b.Responsable = mail;

                    BitacoraBL.Guardar(b);
                    
                    b.Criticidad = 2;
                    b.Detalle = "Calculo Digitos Verificadores";
                    b.Responsable = mail;

                    BitacoraBL.Guardar(b);

                    b.Criticidad = 2;
                    b.Detalle = "Baja de Familia";
                    b.Responsable = mail;

                    BitacoraBL.Guardar(b);
                    b.Criticidad = 2;
                    b.Detalle = "Desasignar patente a familia";
                    b.Responsable = mail;

                    BitacoraBL.Guardar(b);
                }
                else
                {
                    MessageBox.Show(mensaje1, mesajenoeliminado, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                Actualizar();
            }
            else
            {
                MessageBox.Show(mensajegrilla);
            }
        }

        private void lblcrearflia_Click_1(object sender, EventArgs e)
        {
            if (grdflias.SelectedRows.Count > 0)
            {
                // Obtener la familia seleccionada
                int idFamilia = Convert.ToInt32(grdflias.SelectedRows[0].Cells[0].Value);
                string rolFamilia = grdflias.SelectedRows[0].Cells[2].Value.ToString();


                ASIGNARFLIAUSUARIO A =new ASIGNARFLIAUSUARIO(_languageManager);
                A.rol = rol;
                A.mail = mail;
                A.idfamilia = idFamilia;
                A.tipo = rolFamilia;

                this.Hide();
                A.Show();
                this.Close();

          
            }
            else
            {
                MessageBox.Show(mensajegrilla);
            }
        }

        #region ESTETCA LABELS
        private void lblremove_MouseEnter(object sender, EventArgs e)
        {
            lblremove.BackColor = Color.FromArgb(128, 155, 179, 232);
            lblremove.Cursor = Cursors.Hand;
        }

        private void lblremove_MouseLeave(object sender, EventArgs e)
        {
            lblremove.BackColor = Color.Transparent;
        }
        private void lbleliminar_MouseEnter(object sender, EventArgs e)
        {
            lbleliminar.BackColor = Color.FromArgb(128, 155, 179, 232);
            lbleliminar.Cursor = Cursors.Hand;
        }

        private void lbleliminar_MouseLeave(object sender, EventArgs e)
        {
            lbleliminar.BackColor = Color.Transparent;
        }

        private void lblasignar_MouseEnter(object sender, EventArgs e)
        {
            lblasignar.BackColor = Color.FromArgb(128, 155, 179, 232);
            lblasignar.Cursor = Cursors.Hand;
        }

        private void lblasignar_MouseLeave(object sender, EventArgs e)
        {
            lblasignar.BackColor = Color.Transparent;
        }

        private void lblcrearflia_MouseEnter(object sender, EventArgs e)
        {
            lblcrearflia.BackColor = Color.FromArgb(128, 155, 179, 232);
            lblcrearflia.Cursor = Cursors.Hand;
        }

        private void lblcrearflia_MouseLeave(object sender, EventArgs e)
        {
            lblcrearflia.BackColor = Color.Transparent;
        }
        private void lblpatente_MouseEnter(object sender, EventArgs e)
        {
            lblpatente.BackColor = Color.FromArgb(128, 155, 179, 232);
            lblpatente.Cursor = Cursors.Hand;
        }

        private void lblpatente_MouseLeave(object sender, EventArgs e)
        {
            lblpatente.BackColor = Color.Transparent;

        }

        #endregion

        private void lblasignar_Click(object sender, EventArgs e)
        {
            NuevaFamilia nue = new NuevaFamilia(_languageManager);
            nue.rol = rol;
            nue.mail = mail;
            this.Hide();
            nue.Show();
            this.Close();
            

        }

        private void lblpatente_Click(object sender, EventArgs e)
        {
            if (grdflias.SelectedRows.Count > 0)
            {
                // Obtener la familia seleccionada
                int idFamilia = Convert.ToInt32(grdflias.SelectedRows[0].Cells[0].Value);
                string rolFamilia = grdflias.SelectedRows[0].Cells[2].Value.ToString();


                PATENTEFLIA A = new PATENTEFLIA(_languageManager);
                A.rol = rol;
                A.mail = mail;
                A.idFamilia = idFamilia;
                A.tipo = rolFamilia;
                this.Hide();
                A.Show();
                this.Close();


            }
            else
            {
                MessageBox.Show(mensajegrilla);
            }
        }

        private void lblvolver_Click(object sender, EventArgs e)
        {
            ADMINISTRADOR1 f = new ADMINISTRADOR1(_languageManager);
            f.rol = rol;
            f.mail = mail;
            this.Hide();
            f.Show();
            this.Close();
        }

        private void lblremove_Click(object sender, EventArgs e)
        {
            if (grdflias.SelectedRows.Count > 0)
            {
                // Obtener la familia seleccionada
                int idFamilia = Convert.ToInt32(grdflias.SelectedRows[0].Cells[0].Value);
                string rolFamilia = grdflias.SelectedRows[0].Cells[2].Value.ToString();


                QUITARFAMILIAUsuario A = new QUITARFAMILIAUsuario(_languageManager);
                A.rol = rol;
                A.mail = mail;
                A.idfamilia = idFamilia;
                A.tipo = rolFamilia;

                this.Hide();
                A.Show();
                this.Close();


            }
            else
            {
                MessageBox.Show(mensajegrilla);
            }
        }

        private void GESTIONFamilias_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {

                try
                {
                    // Nombre del tema específico (ruta dentro del CHM)
                    string temaEspecifico = @"PantallaFamilia.htm"; // Reemplaza con el tema correcto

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
