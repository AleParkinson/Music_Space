using BE;
using BL;
using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Login.ADMINISTRADOR
{
    public partial class ADMINISTRADOR1 : Form, IObserver
    {
        #region ObserverMultidioma
        private ManejadorLenguaje _languageManager = new ManejadorLenguaje();

        public string direccionperfil { get; private set; }
        public string direccion { get; private set; }
        public string MensajeConfirmacion { get; private set; }
        public string titulomensaje { get; private set; }
        public string direccionperfil1 { get; private set; }
        public string mensajegrilla { get; private set; }
        public string mensajegrilla1 { get; private set; }
        public string mail { get; internal set; }
        public string rol { get; internal set; }

        public string TemaEspecifico {  get; private set; }

        public ADMINISTRADOR1(ManejadorLenguaje languageManager)
        {
            InitializeComponent();

            _languageManager = languageManager;
            _languageManager.Attach(this); // Suscribirse al LanguageManager

            UpdateLanguage(_languageManager.Language);
            this.KeyPreview = true;
            this.MaximizeBox = false; // Asegurarse de que esté deshabilitado también
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
        }

        public void UpdateLanguage(string language)
        {
            if (language == "es")
            {
                Thread.CurrentThread.CurrentUICulture = new CultureInfo("es-ES");

                this.Text = "Music's Space";
                this.Text = "Music's Space";
                this.BackgroundImage = Image.FromFile(@"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Primer Pantalla ADM.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;
                direccionperfil = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Perfil Pantalla ADM.png";
                MensajeConfirmacion = "Modificación exitosa. ¿Desea continuar modificando?";
                titulomensaje = "Confirmación de Cambio";
                direccionperfil1 = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Primer Pantalla ADM.png";
                mensajegrilla = "Porfavor, seleccione un curso para continuar";
                btnfamilia.Text = "Familia";
                btnPatente.Text = "Patente";
                lblactualizar.Text = "Actualizar Perfil";
                btnuser.Text = "Usuarios";
                direccionp1 = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\adm gest perfiles espanol.png";
                mensaje = "Se detectaron problemas de integridad en una o más tablas. ¿Desea repararlas?";
                problema = "Problemas de Integridad";
                mensaje1 = "Las tablas han sido reparadas correctamente.";
                reparacion = "Reparación Exitosa";
                mensaje2 = "Integridad no reparada. El sistema puede presentar inconsistencias.";
                advertencia = "Advertencia";
                mensaje3 = "La integridad de los datos es válida.";
                integridad = "Integridad Verificada";
                mensaje4 = "¿Desea realizar un backup de la base de datos ahora?";
                backup = "Backup";
                btnbitacora.Text = "Bitácora";
                helpProvider1.HelpNamespace = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Login\bin\Debug\Manual\ManualdeAyuda.chm";


                mensaje5 = "Esto restaurará la base de datos al estado anterior. ¿Desea continuar?";
                confirmar = "Confirmar Restauración";
                restauracion = "Restauración";
                mensaje6 = "Restauración realizada con éxito.";
                mensaje7 = "El archivo de respaldo seleccionado no existe. Por favor, seleccione un archivo válido.";
                archivonoencontrado = "Archivo no encontrado";
                direccion = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\adm gest seg espanol.png";
                sele = "Seleccionar Backup";
                lblcerrar.Text = "Cerrar Sesión";
                mensajemail = "Este mail ya existe en el sistema";
                manual = "Manual Ayuda Music's Space ESP.pdf";
                ayuda = "¿Desea descargar el manual de ayuda?";
                descargar = "Descargar Manual de Ayuda";
                manual1 = "El manual de ayuda se ha descargado correctamente en: ";
                descarga = "Descarga Exitosa";
                manual2 = "El manual de ayuda no se encuentra en la carpeta especificada.";
                archivo = "Archivo no encontrado";
                manual3 = "Ocurrió un error al descargar el manual de ayuda: ";


            }
            else if (language == "en")
            {
                this.Text = "Music's Space";
                this.BackgroundImage = Image.FromFile(@"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Primer Pantalla ADM Ingles.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;
                direccionperfil = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Perfil Pantalla ADM Ingles.png";
                MensajeConfirmacion = "Modification successful. Would you like to continue editing?";
                titulomensaje = "Change Confirmation";
                direccionperfil1 = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Primer Pantalla ADM Ingles.png";
                mensajegrilla = "Please select a course to continue.";
                btnfamilia.Text = "Family";
                btnPatente.Text = "Permission";
                lblactualizar.Text = "Update Profile";
                btnuser.Text = "Users";
                direccionp1 = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\adm gest perfiles ingles.png";
                mensaje = "Integrity issues were detected in one or more tables. Do you want to repair them?";
                problema = "Integrity Issues";
                mensaje1 = "The tables have been successfully repaired.";
                reparacion = "Successful Repair";
                mensaje2 = "Integrity not repaired. The system may present inconsistencies.";
                advertencia = "Warning";
                mensaje3 = "The data integrity is valid.";
                integridad = "Integrity Verified";
                mensaje4 = "Do you want to create a database backup now?";
                backup = "Backup";
                direccion = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\adm gest seg ingles.png";
                mensajemail = "This email already exists in the system";

                mensaje5 = "This will restore the database to the previous state. Do you want to continue?";
                confirmar = "Confirm Restoration";
                restauracion = "Restoration";
                mensaje6 = "Restoration completed successfully.";
                mensaje7 = "The selected backup file does not exist. Please select a valid file.";
                archivonoencontrado = "File Not Found";

                sele = "Select Backup";
                btnbitacora.Text = "Log";
                lblcerrar.Text = "Log Out";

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

        public string direccionp1 { get; set; }
        SeguridadSistemaBL s = new SeguridadSistemaBL();
        public string mensaje { get; set; }
        public string problema { get; private set; }
        public string mensaje1 { get; private set; }
        public string reparacion { get; private set; }
        public string mensaje2 { get; private set; }
        public string advertencia { get; private set; }
        public string mensaje3 { get; private set; }
        public string integridad { get; private set; }
        public string mensaje4 { get; private set; }
        public string backup { get; private set; }
        public string mensaje5 { get; private set; }
        public string confirmar { get; private set; }
        public string restauracion { get; private set; }
        public string mensaje6 { get; private set; }
        public string mensaje7 { get; private set; }
        public string archivonoencontrado { get; private set; }
        public string sele { get; private set; }
        public string mensajemail { get; private set; }
        public string manual { get; private set; }
        public string ayuda { get; private set; }
        public string descargar { get; private set; }
        public string manual1 { get; private set; }
        public string descarga { get; private set; }
        public string manual2 { get; private set; }
        public string archivo { get; private set; }
        public string manual3 { get; private set; }
        #endregion

        #region Load
        private void ADMINISTRADOR1_Load(object sender, EventArgs e)
        {

            byte[] key = Encoding.UTF8.GetBytes("clave1");

            byte[] ivcorreo = new byte[16];
            string correo = s.Cifrado("Data Source=LAPTOP-V64F264U\\SQLEXPRESS;Initial Catalog=\"Music Space\";Integrated Security=True", key, ivcorreo).ToString();

           
            grdcursos.Visible = false;
            // Conserva la posición X actual de cada control
            // Coordenadas iniciales
            int posicionX = txtnombre.Location.X;
            int posicionY = txtnombre.Location.Y;

            int espacioVertical = 21; // Espacio vertical uniforme entre controles
            BotonesVisbilidadPerfil(0);

            // Alinear y posicionar los controles
            txtnombre.Location = new Point(posicionX, posicionY);
            txtapellido.Location = new Point(posicionX, posicionY + espacioVertical * 1);
            txtnumlegajo.Location = new Point(posicionX, posicionY + espacioVertical * 2);
            txtcorreo.Location = new Point(posicionX, posicionY + espacioVertical * 3);
            txtdire.Location = new Point(posicionX, posicionY + espacioVertical * 4);
            txtfecha.Location = new Point(posicionX, posicionY + espacioVertical * 5);
            txtdni.Location = new Point(posicionX, posicionY + espacioVertical * 6);

            txtnombre.Enabled = false;
            txtapellido.Enabled = false;
            txtcorreo.Enabled = false;
            txtdire.Enabled = false;
            txtdni.Enabled = false;
            txtfecha.Enabled = false;
            txtnumlegajo.Enabled = false;
            btnfamilia.Visible = false;
            #region ValidarPatente

            if (patente.ValidarPatente(rol, adm.ObtenerIdAdministrador(mail), 4) >= 1)
            {
                lblmiperfil.BackColor = Color.Transparent;
                lblmiperfil.MouseEnter += lblmiperfil_MouseEnter;
                lblmiperfil.MouseLeave += lblmiperfil_MouseLeave;
                lblmiperfil.Click += lblmiperfil_Click;
            }
            else
            {
                lblmiperfil.BackColor = ColorTranslator.FromHtml("#91a4cf");
                lblmiperfil.MouseEnter -= lblmiperfil_MouseEnter;
                lblmiperfil.MouseLeave -= lblmiperfil_MouseLeave;
                lblmiperfil.Click -= lblmiperfil_Click;
            }
            if (patente.ValidarPatente(rol, adm.ObtenerIdAdministrador(mail), 28) >= 1)
            {
                lblperfiles.BackColor = Color.Transparent;
                lblperfiles.MouseEnter += lblperfiles_MouseEnter;
                lblperfiles.MouseLeave += lblperfiles_MouseLeave;
                lblperfiles.Click += lblperfiles_Click;
            }
            else
            {
                lblperfiles.BackColor = ColorTranslator.FromHtml("#91a4cf");
                lblperfiles.MouseEnter -= lblperfiles_MouseEnter;
                lblperfiles.MouseLeave -= lblperfiles_MouseLeave;
                lblperfiles.Click -= lblperfiles_Click;
            }
            if (patente.ValidarPatente(rol, adm.ObtenerIdAdministrador(mail), 29) >= 1)
            {
                lblseguridad.BackColor = Color.Transparent;
                lblseguridad.MouseEnter += lblseguridad_MouseEnter;
                lblseguridad.MouseLeave += lblseguridad_MouseLeave;
                lblseguridad.Click += lblseguridad_Click;
            }
            else
            {
                lblseguridad.BackColor = ColorTranslator.FromHtml("#91a4cf");
                lblseguridad.MouseEnter -= lblseguridad_MouseEnter;
                lblseguridad.MouseLeave -= lblseguridad_MouseLeave;
                lblseguridad.Click -= lblseguridad_Click;
            }
            #endregion


            btnbackup.Visible = false;
            btnbitacora.Visible = false;
            btnfamilia.Visible = false;
            btnPatente.Visible = false;
            btnuser.Visible = false;
            btnrestore.Visible = false;
        }

        #endregion

        private void btndesbloquearusuario_Click(object sender, EventArgs e)
        {

        }


        #region Mi Perfil

        private void lblmiperfil_Click(object sender, EventArgs e)
        {

            btnbackup.Visible = false;
            btnbitacora.Visible = false;
            btnfamilia.Visible = false;
            btnPatente.Visible = false;
            btnuser.Visible = false;
            btnrestore.Visible = false;
            btnuser.Visible = false;
            grdcursos.Visible = false;
            btnPatente.Visible = false;

            btnuser.Visible = false;
            btnPatente.Visible = false;
            btnfamilia.Visible = false;

            BotonesVisbilidadPerfil(1);
            this.BackgroundImage = Image.FromFile(direccionperfil);
            this.BackgroundImageLayout = ImageLayout.Stretch;
            btnfamilia.Visible = false;

            if (patente.ValidarPatente(rol, adm.ObtenerIdAdministrador(mail), 1) == 1)
            {
                lblactualizar.Visible = true;
            }
            else
            {
                lblactualizar.Visible = false;

            }

            VisualizarPerfil(adm.ObtenerIdAdministrador(mail));

            TemaEspecifico = @"PantallaMiperfil3.htm";
        }
        #endregion

        #region VisualizarPerfil

        public void VisualizarPerfil(int id)
        {
            Administrador profe = adm.Obtener(id);
            txtnombre.Text = profe.Nombre;
            txtapellido.Text = profe.apellido;
            txtcorreo.Text = profe.correo;
            txtdire.Text = profe.Direccion;
            txtdni.Text = profe.Dni;
            txtnumlegajo.Text = profe.FechaContratacion.ToString();
            txtfecha.Text = profe.FechaNac.ToString();
            btncambios.Visible = false;

            Bitacora b = new Bitacora();
            b.Criticidad = 2;
            b.Detalle = "Desencriptación de datos de Usuario";
            b.Responsable = profe.correo;
            BitacoraBL.Guardar(b);
        }
        #endregion

        #region Botones Visibilidad Perfil
        public void BotonesVisbilidadPerfil(int i)
        {
            if (i == 0)
            {
                txtnombre.Visible = false;
                txtapellido.Visible = false;
                txtcorreo.Visible = false;
                txtdire.Visible = false;
                txtdni.Visible = false;
                txtfecha.Visible = false;
                txtnumlegajo.Visible = false;
                lblactualizar.Visible = false;
                btncambios.Visible = false;
            }
            else
            {
                txtnombre.Visible = true;
                txtapellido.Visible = true;
                txtcorreo.Visible = true;
                txtdire.Visible = true;
                txtdni.Visible = true;
                txtfecha.Visible = true;
                txtnumlegajo.Visible = true;
                lblactualizar.Visible = true;
            }
        }
        #endregion

        #region Perfiles
        private void lblperfiles_Click(object sender, EventArgs e)
        {
            BotonesVisbilidadPerfil(0);
            this.BackgroundImage = Image.FromFile(direccionp1);

            btnuser.Visible = true;
            btnPatente.Visible = true;
            btnfamilia.Visible = true;
            grdcursos.Visible = false;

            btnrestore.Visible = false;
            btnbackup.Visible = false;
            btnbitacora.Visible = false;

            if (patente.ValidarPatente(rol, adm.ObtenerIdAdministrador(mail), 34) >= 1)
            {
                btnPatente.Visible = true;
            }
            else
            {
                btnPatente.Visible = false;
            }
            if (patente.ValidarPatente(rol, adm.ObtenerIdAdministrador(mail), 33) >= 1)
            {
                btnuser.Visible = true;
            }
            else
            {
                btnuser.Visible = false;
            }
            if (patente.ValidarPatente(rol, adm.ObtenerIdAdministrador(mail), 35) >= 1)
            {
                btnfamilia.Visible = true;
            }
            else
            {
                btnfamilia.Visible = false;
            }
            TemaEspecifico = @"PantallaGestionPerfiles.htm";
        }
        #endregion

        #region Labels Estetica

        private void lblperfiles_MouseEnter(object sender, EventArgs e)
        {
            lblperfiles.BackColor = Color.FromArgb(128, 155, 179, 232);
        }

        private void lblperfiles_MouseLeave(object sender, EventArgs e)
        {
            lblperfiles.BackColor = Color.Transparent;
        }

        private void lblseguridad_MouseEnter(object sender, EventArgs e)
        {
            lblseguridad.BackColor = Color.FromArgb(128, 155, 179, 232);
        }

        private void lblseguridad_MouseLeave(object sender, EventArgs e)
        {
            lblseguridad.BackColor = Color.Transparent;
        }

        private void lblmiperfil_MouseEnter(object sender, EventArgs e)
        {
            lblmiperfil.BackColor = Color.FromArgb(128, 155, 179, 232);
        }

        private void lblmiperfil_MouseLeave(object sender, EventArgs e)
        {
            lblmiperfil.BackColor = Color.Transparent;
        }

        #endregion


        #region Seguridad
        private void lblseguridad_Click(object sender, EventArgs e)
        {
            BotonesVisbilidadPerfil(0);
            this.BackgroundImage = Image.FromFile(direccion);
            grdcursos.Visible = false;

            btnPatente.Visible = false;
            btnfamilia.Visible = false;
            btnuser.Visible = false;



            btnrestore.Visible = true;
            if (patente.ValidarPatente(rol, adm.ObtenerIdAdministrador(mail), 30) >= 1)
            {
                btnbitacora.Visible = true;
            }
            else
            {
                btnbitacora.Visible = false;
            }
            if (patente.ValidarPatente(rol, adm.ObtenerIdAdministrador(mail), 31) >= 1)
            {
                btnbackup.Visible = true;
            }
            else
            {
                btnbackup.Visible = false;
            }
            if (patente.ValidarPatente(rol, adm.ObtenerIdAdministrador(mail), 32) >= 1)
            {
                btnrestore.Visible = true;
            }
            else
            {
                btnrestore.Visible = false;
            }
            TemaEspecifico = @"PantallaGestionSeguridad.htm";
        }
        #endregion
        #region Boton actualizar

        private void lblactualizar_Click(object sender, EventArgs e)
        {

            txtnombre.Enabled = true;
            txtapellido.Enabled = true;
            txtcorreo.Enabled = true;
            txtdire.Enabled = true;
            txtdni.Enabled = true;
            txtfecha.Enabled = true;
            txtnumlegajo.Enabled = false;//fecha de contratacion
        }

        #endregion

        #region txtindexchange
        private void txtnombre_TextChanged(object sender, EventArgs e)
        {
            btncambios.Visible = true;
        }

        private void txtapellido_TextChanged(object sender, EventArgs e)
        {
            btncambios.Visible = true;

        }


        private void txtnumlegajo_TextChanged(object sender, EventArgs e)
        {
            btncambios.Visible = true;
        }

        private void txtcorreo_TextChanged(object sender, EventArgs e)
        {
            btncambios.Visible = true;
        }

        private void txtdire_TextChanged(object sender, EventArgs e)
        {
            btncambios.Visible = true;

        }

        private void txtfecha_TextChanged(object sender, EventArgs e)
        {
            btncambios.Visible = true;

        }

        private void txtdni_TextChanged(object sender, EventArgs e)
        {
            btncambios.Visible = true;

        }
        #endregion

        private void btncambios_Click(object sender, EventArgs e)
        {
            BE.Administrador profe = new BE.Administrador();
            profe.IdAdministrador = adm.ObtenerIdAdministrador(mail);
            profe.FechaContratacion = DateTime.Parse(txtnumlegajo.Text);
            profe.Dni = txtdni.Text;
            profe.Direccion = txtdire.Text;
            profe.FechaNac = DateTime.Parse(txtfecha.Text);

            if (mail != txtcorreo.Text)
            {

                if (UsuarioBL.IdentificarUsuario(txtcorreo.Text) == -2)
                {
                    Actualizar(profe, txtcorreo.Text, txtnombre.Text, txtapellido.Text);
                    DialogResult resultado = MessageBox.Show(MensajeConfirmacion, titulomensaje,
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                    // Actuar en función de la respuesta del usuario
                    if (resultado == DialogResult.Yes)
                    {

                    }
                    else if (resultado == DialogResult.No)
                    {
                        btncambios.Visible = false;
                        txtnombre.Enabled = false;
                        txtapellido.Enabled = false;
                        txtcorreo.Enabled = false;
                        txtdire.Enabled = false;
                        txtdni.Enabled = false;
                        txtfecha.Enabled = false;


                    }
                }
                else
                {
                    MessageBox.Show(mensajemail);
                    txtcorreo.Text = mail;
                }
            }
            else
            {
                Actualizar(profe, txtcorreo.Text, txtnombre.Text, txtapellido.Text);
                DialogResult resultado = MessageBox.Show(MensajeConfirmacion, titulomensaje,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information);

                // Actuar en función de la respuesta del usuario
                if (resultado == DialogResult.Yes)
                {

                }
                else if (resultado == DialogResult.No)
                {
                    btncambios.Visible = false;
                    txtnombre.Enabled = false;
                    txtapellido.Enabled = false;
                    txtcorreo.Enabled = false;
                    txtdire.Enabled = false;
                    txtdni.Enabled = false;
                    txtfecha.Enabled = false;


                }
            }

        }
        #region Actualizar
        public void Actualizar(BE.Administrador profe, string correo, string nombre, string apellido)
        {
            adm.Actualizar(profe, correo, nombre, apellido);
            Bitacora b = new Bitacora();

            b.Criticidad = 2;
            b.Detalle = "Calculo Digitos Verificadores";
            b.Responsable = mail;
            BitacoraBL.Guardar(b);

            b.Criticidad = 3;
            b.Detalle = "Modificación de Datos de usuario";
            b.Responsable = mail;
            BitacoraBL.Guardar(b);
        }
        #endregion

        #region btnUsuarios

        private void btnuser_Click(object sender, EventArgs e)
        {
            GESTIONUSUARIOS g = new GESTIONUSUARIOS(_languageManager);
            g.rol = rol;
            g.mail = mail;
            this.Hide();
            g.Show();
            this.Close();
        }
        #endregion


        #region btn Familia
        private void btnfamilia_Click(object sender, EventArgs e)
        {
            GESTIONFamilias f = new GESTIONFamilias(_languageManager);
            f.rol = rol;
            f.mail = mail;
            this.Hide();
            f.Show();
            this.Close();
        }
        #endregion


        #region btn Patente
        private void btnPatente_Click(object sender, EventArgs e)
        {
            GESTIONPatente G = new GESTIONPatente(_languageManager);
            G.rol = rol;
            G.mail = mail;
            this.Hide();
            G.Show(); this.Close();



        }
        #endregion

        #region Bitacora
        private void btnbitacora_Click(object sender, EventArgs e)
        {
            ListarBitacora b = new ListarBitacora(_languageManager);
            b.rol = rol;
            b.mail = mail;
            this.Hide();
            b.Show();
            this.Close();
        }
        #endregion
        #region Backup

        private void btnbackup_Click(object sender, EventArgs e)
        {
            // verificar integridad

            bool integridadValida = s.VerificarIntegridad();
            if (!integridadValida)
            {
                DialogResult result = MessageBox.Show(
                    mensaje,
                    problema,
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                Bitacora b = new Bitacora();
                b.Criticidad = 1;
                b.Detalle = "Corrupcion de Datos";
                b.Responsable = mail;
                BitacoraBL.Guardar(b);
                if (result == DialogResult.Yes)
                {
                    s.RepararIntegridad();
                    MessageBox.Show(mensaje1, reparacion, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    b.Criticidad = 1;
                    b.Detalle = "Reparacion de Integridad";
                    b.Responsable = mail;
                    BitacoraBL.Guardar(b);
                }
                else
                {
                    MessageBox.Show(mensaje2, advertencia, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show(mensaje3, integridad, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }


            //preguntar si desea realizar el backup 
            DialogResult backupResult = MessageBox.Show(
            mensaje4,
            backup,
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
                );
            if (backupResult == DialogResult.Yes)
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Archivos de Backup (*.bak)|*.bak";
                saveFileDialog.Title = "Guardar Backup";
                saveFileDialog.FileName = "MusicSpaceBackup.bak";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string backupPath = saveFileDialog.FileName;

                    SeguridadSistemaBL seguridadBL = new SeguridadSistemaBL();
                    seguridadBL.Backup(backupPath);

                    MessageBox.Show("Backup realizado con éxito.", "Backup", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    Bitacora b = new Bitacora();
                    b.Criticidad = 1;
                    b.Detalle = "Realizar Backup";
                    b.Responsable = mail;
                    BitacoraBL.Guardar(b);
                }

            }
        }
        #endregion

        #region Restore
        private void btnrestore_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Archivos de Backup (*.bak)|*.bak";
            openFileDialog.Title = sele;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string backupPath = openFileDialog.FileName;

                // Verificar si el archivo de backup existe
                if (File.Exists(backupPath))
                {
                    DialogResult result = MessageBox.Show(mensaje5, confirmar, MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (result == DialogResult.Yes)
                    {
                        SeguridadSistemaBL seguridadBL = new SeguridadSistemaBL();
                        seguridadBL.Restore(backupPath);

                        MessageBox.Show(mensaje6, restauracion, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Bitacora b = new Bitacora();
                        b.Criticidad = 1;
                        b.Detalle = "Realizar Restore";
                        b.Responsable = mail;
                        BitacoraBL.Guardar(b);
                    }
                }
                else
                {
                    MessageBox.Show(mensaje7, archivonoencontrado, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }
        #endregion

        private void lblcerrar_Click(object sender, EventArgs e)
        {
            LogIn a = new LogIn(_languageManager);
            this.Hide();
            a.Show();
            this.Close();
        }

        private void ADMINISTRADOR1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                try
                {

                    // Abrir el tema específico
                    Help.ShowHelp(this, helpProvider1.HelpNamespace, HelpNavigator.Topic, TemaEspecifico);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al abrir la sección de ayuda: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

    }
}
