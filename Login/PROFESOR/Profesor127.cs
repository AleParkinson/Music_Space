using BE;
using BL;
using Login.Profesor;
using Login.Profesor1;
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

namespace Login
{
    public partial class Profesor127 : Form, IObserver
    {
        #region ObserverMultidioma
        private ManejadorLenguaje _languageManager = new ManejadorLenguaje();

        public Profesor127(ManejadorLenguaje languageManager)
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
                this.Text = "Music's Space";
                this.BackgroundImage = Image.FromFile(@"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Primera Pantalla Profesor Espanol.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;
                direccionperfil = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Pantalla Perfil Profesor Espanol.png";
                MensajeConfirmacion = "Modificación exitosa. ¿Desea continuar modificando?";
                titulomensaje = "Confirmación de Cambio";
                direccionperfil1 = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Primera Pantalla Profesor Espanol.png";
                mensajegrilla = "Porfavor, seleccione un curso para continuar";
                btngestionarmaterial.Text = "Gestionar Material";
                btnGestionarEval.Text = "Gestionar Evaluaciones";
                lblactualizar.Text = "Actualizar Perfil";
                btnAlumnos.Text = "Estudiantes";
                lblcerrar.Text = "Cerrar Sesión";
                mensajemail = "Este mail ya existe en el sistema";
                nombre = "Nombre";
                descripcion = "Descripción";
                horarioinicio = "Horario Inicio";
                horariofin = "Horario Fin";
                diadispo = "Días Asignados";
                cant = "Cantidad Alumnos";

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
                this.BackgroundImage = Image.FromFile(@"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Primera Pantalla Profesor Ingles.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;
                direccionperfil = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Pantalla Perfil Profesor Ingles.png";
                MensajeConfirmacion = "Modification successful. Would you like to continue editing?";
                titulomensaje = "Change Confirmation";
                direccionperfil1 = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Primera Pantalla Profesor Ingles.png";
                mensajegrilla = "Please select a course to continue.";
                btngestionarmaterial.Text = "Manage Materials";
                btnGestionarEval.Text = "Manage Evaluations";
                lblactualizar.Text = "Update Profile";
                btnAlumnos.Text = "Students";
                mensajemail = "This email already exists in the system";

                lblcerrar.Text = "Log Out";
                nombre = "Name";
                descripcion = "Description";
                horarioinicio = "Start Time";
                horariofin = "End Time";
                diadispo = "Assigned Days";
                cant = "Student Quantity";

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

        private void Profesor1_FormClosing(object sender, FormClosingEventArgs e)
        {
            _languageManager.Detach(this); // Desuscribirse cuando el formulario se cierra
        }


        #endregion

        #region Declaraciones
        public string mail { get; set; }
        public string mensajegrilla {  get; set; }
        public string rol { get; set; }
        PatenteBL patente = new PatenteBL();
        ProfesorBL profesor = new ProfesorBL();
        CursoBL CursoBL = new CursoBL();
        public string direccionperfil { get; set; }
        public string MensajeConfirmacion { get; set; }
        public string titulomensaje { get; set; }
        public string direccionperfil1 { get; set; }
        public string mensajemail { get; private set; }
        public string nombre { get; private set; }
        public string descripcion { get; private set; }
        public string horarioinicio { get; private set; }
        public string horariofin { get; private set; }
        public string diadispo { get; private set; }
        public string cant { get; private set; }
        public string manual { get; private set; }
        public string manual1 { get; private set; }
        public string descarga { get; private set; }
        public string manual2 { get; private set; }
        public string archivo { get; private set; }
        public string manual3 { get; private set; }
        public string ayuda { get; private set; }
        public string descargar { get; private set; }
        public string tema { get; private set; }
        #endregion

        #region Load
        private void Profesor1_Load(object sender, EventArgs e)
        {
            grdcursos.Columns.Add("idCurso", "IdCurso");
            grdcursos.Columns["idCurso"].Visible = false;
            grdcursos.Columns.Add("nombreCurso", nombre);
            grdcursos.Columns.Add("descripcion", descripcion);
            grdcursos.Columns.Add("horarioInicio", horarioinicio);
            grdcursos.Columns.Add("horarioFin", horariofin);
            grdcursos.Columns.Add("diasDisponibles", diadispo);
            grdcursos.Columns.Add("cupoCurso", cant);
            grdcursos.RowHeadersVisible = false;
            grdcursos.AllowUserToAddRows = false;
            grdcursos.AllowUserToDeleteRows = false;
            grdcursos.EditMode = DataGridViewEditMode.EditProgrammatically;
            grdcursos.MultiSelect = false;
            grdcursos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grdcursos.Visible = false;
            grdcursos.ReadOnly = true;
            grdcursos.AllowUserToResizeColumns = false;
            grdcursos.AllowUserToResizeRows = false;

            #region ValidarPatentes

            if (patente.ValidarPatente(rol, profesor.ObtenerIdProfesor(mail), 4) == 1)
            {
                lblmiperfil.BackColor = Color.Transparent;
                lblmiperfil.MouseEnter += lblmiperfil_MouseEnter_1;
                lblmiperfil.MouseLeave += lblmiperfil_MouseLeave_1;
                lblmiperfil.Click += lblmiperfil_Click;
            }
            else
            {
                lblmiperfil.BackColor = ColorTranslator.FromHtml("#91a4cf");
                lblmiperfil.MouseEnter -= lblmiperfil_MouseEnter_1;
                lblmiperfil.MouseLeave -= lblmiperfil_MouseLeave_1;
                lblmiperfil.Click -= lblmiperfil_Click;
            }
            if (patente.ValidarPatente(rol, profesor.ObtenerIdProfesor(mail), 11) == 1)
            {
                lblcursos.BackColor = Color.Transparent;
                lblcursos.MouseEnter += lblcursos_MouseEnter_1;
                lblcursos.MouseLeave += lblcursos_MouseLeave_1;
                lblcursos.Click += lblcursos_Click;
            }
            else
            {
                lblcursos.BackColor = ColorTranslator.FromHtml("#91a4cf");
                lblcursos.MouseEnter -= lblcursos_MouseEnter_1;
                lblcursos.MouseLeave -= lblcursos_MouseLeave_1;
                lblcursos.Click -= lblcursos_Click;
            }

            #endregion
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
            btngestionarmaterial.Visible = false;
            Actualizar();

            btnAlumnos.Visible = false;
            btnGestionarEval.Visible = false;
        }
        #endregion
        #region Labels Estetica


        private void lblmiperfil_MouseEnter_1(object sender, EventArgs e)
        {
            lblmiperfil.BackColor = Color.FromArgb(128, 155, 179, 232);
        }

        private void lblmiperfil_MouseLeave_1(object sender, EventArgs e)
        {
            lblmiperfil.BackColor = Color.Transparent;
        }

        private void lblcursos_MouseLeave_1(object sender, EventArgs e)
        {
            lblcursos.BackColor = Color.Transparent;
        }

        private void lblcursos_MouseEnter_1(object sender, EventArgs e)
        {
            lblcursos.BackColor = Color.FromArgb(128, 155, 179, 232);
        }
        #endregion

        #region miperfil
        private void lblmiperfil_Click(object sender, EventArgs e)
        {
            btnAlumnos.Visible=false;
            grdcursos.Visible = false;
            btnGestionarEval.Visible=false;
            BotonesVisbilidadPerfil(1);
            this.BackgroundImage = Image.FromFile(direccionperfil);
            this.BackgroundImageLayout = ImageLayout.Stretch;
            btngestionarmaterial.Visible=false;

            if (patente.ValidarPatente(rol, profesor.ObtenerIdProfesor(mail), 1) == 1)
            {
                lblactualizar.Visible = true;
            }
            else
            {
                lblactualizar.Visible = false;

            }

            tema = @"PantallaMiperfil1.htm";
            VisualizarPerfil(profesor.ObtenerIdProfesor(mail));
        }
        #endregion
        #region Boton Cursos
        private void lblcursos_Click(object sender, EventArgs e)
        {
            btngestionarmaterial.BackColor = SystemColors.ActiveCaption;

            this.BackgroundImage = Image.FromFile(direccionperfil1);
            this.BackgroundImageLayout = ImageLayout.Stretch;
            grdcursos.Visible = true;
            Actualizar();
            BotonesVisbilidadPerfil(0);
            if (patente.ValidarPatente(rol, profesor.ObtenerIdProfesor(mail), 17) == 1)
            {
                btnGestionarEval.Visible = true;
            }
            else
            {
                btnGestionarEval.Visible = false;
            }
            if (patente.ValidarPatente(rol, profesor.ObtenerIdProfesor(mail), 12) == 1)
            {
                btngestionarmaterial.Visible = true;
                btngestionarmaterial.BackColor = SystemColors.ActiveCaption;

            }
            else
            {
                btngestionarmaterial.Visible = false;
            }
            if (patente.ValidarPatente(rol, profesor.ObtenerIdProfesor(mail), 16) == 1)
            {
                btnAlumnos.Visible = true;
            }
            else
            {
                btnAlumnos.Visible = false;
            }
            tema = @"PantallaCursosAsignados.htm";
        }

        #endregion
        #region Grilla Cursos
        public void Actualizar()
        {
            grdcursos.Rows.Clear(); // Limpiar todas las filas antes de agregar nuevas
            foreach (Curso m in CursoBL.listarcursosp(profesor.ObtenerIdProfesor(mail)))
            {
                grdcursos.Rows.Add(m.IdCurso, m.NombreCurso, m.Descripcion, m.HorarioInicio, m.HorarioFin, m.DiasDisponibles, CursoBL.ObtenerCantidadAlumnos(m.IdCurso));
            }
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

        #region VisualizarPerfil

        public void VisualizarPerfil(int id)
        {
            BE.Profesor profe = profesor.Obtener(id);
            txtnombre.Text = profe.Nombre;
            txtapellido.Text = profe.apellido;
            txtcorreo.Text = profe.correo;
            txtdire.Text = profe.Direccion;
            txtdni.Text = profe.Dni;
            txtnumlegajo.Text = profe.FechadeContratacion.ToString();
            txtfecha.Text = profe.FechaNac.ToString();
            btncambios.Visible = false;

            Bitacora bitacora = new Bitacora();
            bitacora.Criticidad = 2;
            bitacora.Detalle = "Desencriptación de datos de Usuario";
            bitacora.Responsable = mail;
            BitacoraBL.Guardar(bitacora);
        }
        #endregion
        #region Boton Actualizar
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

        #region Boton Cambios
        private void btncambios_Click(object sender, EventArgs e)
        {
            BE.Profesor profe = new BE.Profesor();
            profe.Id = profesor.ObtenerIdProfesor(mail);
            profe.FechadeContratacion = DateTime.Parse(txtnumlegajo.Text);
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
        #endregion
        #region Actualizar
        public void Actualizar(BE.Profesor profe, string correo, string nombre, string apellido)
        {
            profesor.Actualizar(profe, correo, nombre, apellido);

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

        #region VerAlumnos
        private void btnAlumnos_Click(object sender, EventArgs e)
        {
            int mId = 0;
            BotonesVisbilidadPerfil(0);
            if (grdcursos.SelectedRows.Count > 0)
            {

                mId = int.Parse(grdcursos.SelectedRows[0].Cells[0].Value.ToString());
                ListadoAlumnos a = new ListadoAlumnos(_languageManager);
                a.idcurso = mId;
                a.mail = mail;
                a.rol = rol;
                this.Hide();
                a.ShowDialog();
                this.Close();
                
            }
            else
            {
                MessageBox.Show(mensajegrilla);
            }

        }
        #endregion
        #region BotonGestionarEvaluaciones
        private void btnGestionarEval_Click(object sender, EventArgs e)
        {
            int mId = 0;
            if (grdcursos.SelectedRows.Count > 0)
            {
                this.Hide();
                mId = int.Parse(grdcursos.SelectedRows[0].Cells[0].Value.ToString());
                GestionEvaluacionescurso a = new GestionEvaluacionescurso(_languageManager);
                a.idcurso = mId;
                a.mail = mail;
                a.rol = rol;
                this.Close();
                a.ShowDialog();
                
            }
            else
            {
                MessageBox.Show(mensajegrilla);
            }
        }
        #endregion

        #region Boton Gestionar Material
        private void btngestionarmaterial_Click_1(object sender, EventArgs e)
        {
            int mId = 0;
            BotonesVisbilidadPerfil(0);
            if (grdcursos.SelectedRows.Count > 0)
            {

                mId = int.Parse(grdcursos.SelectedRows[0].Cells[0].Value.ToString());
                Gestionar_Material me = new Gestionar_Material(_languageManager);
                me.id = mId;
                me.mail = mail;
                me.rol = rol;
                this.Hide();
                me.ShowDialog();
            }
            else
            {
                MessageBox.Show(mensajegrilla);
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

        private void Profesor127_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                DialogResult dialogResult = MessageBox.Show(ayuda, descargar, MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dialogResult == DialogResult.Yes)
                {
                    try
                    {
                        // Nombre del tema específico (ruta dentro del CHM)
                        string temaEspecifico = tema; // Reemplaza con el tema correcto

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
}
