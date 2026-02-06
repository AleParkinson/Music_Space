using BE;
using BL;
using iTextSharp.text.pdf.codec.wmf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Lifetime;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using System.IO;


namespace Login
{
    public partial class ESTUDIANTE1 : Form, IObserver
    {

        #region ObserverMultiIdioma
        private ManejadorLenguaje _languageManager;

        public ESTUDIANTE1(ManejadorLenguaje languageManager)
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
                direccion = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Primera Pantalla Estudiante Espanol.png";
                direccionperfil = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Pantalla Perfil Estudiante.png";
                this.BackgroundImageLayout = ImageLayout.Stretch;
                btnInscribir.Text = "Inscribir Curso";
                mensajeTusCursos = "Por el momento, no hay inscripciones";
                MensajeConfirmacion = "Modificación exitosa. ¿Desea continuar modificando?";
                titulomensaje = "Confirmación de Cambio";
                lblactualizar.Text = "Actualizar Perfil";
                mensajegrilla = "Porfavor, seleccione un curso para continuar";
                mensajepagocurso = "El curso seleccionado ya está pago";
                mensajenopagos = "No hay pagos para visualizar";
                mensajeseguro = "¿Está seguro/a de que desea darse de baja del curso?";
                mensajeseguro1 = "Solicitud de Baja";
                btnbaja.Text = "Dar de Baja";
                mensaje1 = "En este momento, no se tiene disponibilidad en ningún curso";
                info = "Información";
                lblcerrar.Text = "Cerrar Sesión";

                btncontenidocurso.Text = "Ver Contenido Curso";
                btnpagar.Text = "Pagar Curso";
                nombre = "Nombre";
                descripcion = "Descripción";
                horarioinicio = "Horario Inicio";
                horariofin = "Horario Fin";
                diadispo = "Días Disponibles";
                cupo = "Cupo";
                precio = "Precio";
                fechains = "Fecha Inscripcion";
                cursoid = "Id Curso";
                metodo = "Método de Pago";
                monto = "Monto";
                fechapago = "Fecha de Pago";
                diacurs = "Dia Cursada";


                mensajemail = "Este mail ya existe en el sistema";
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
                direccion = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Primera Pantalla Estudiante Ingles.png";
                direccionperfil = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Pantalla Perfil Estudiante Ingles.png";
                this.BackgroundImage = Image.FromFile(direccion);
                this.BackgroundImageLayout = ImageLayout.Stretch;
                btnInscribir.Text = "Enroll course";
                mensajeTusCursos = "Currently, there are no enrollments";
                MensajeConfirmacion = "Modification successful. Would you like to continue editing?";
                titulomensaje = "Change Confirmation";
                lblactualizar.Text = "Update Profile";
                mensajegrilla = "Please select a course to continue.";
                mensajepagocurso = "The selected course is already paid";
                mensajenopagos = "There are no payments to view";
                mensajeseguro = "Are you sure you want to unenroll from the course?";
                mensajeseguro1 = "Unenrollment Request";
                btnbaja.Text = "Unenroll course";
                mensaje1 = "Currently, there is no availability in any course";
                info = "Information";
                lblcerrar.Text = "Log Out";
                mensajemail = "This email already exists in the system";
                btncontenidocurso.Text = "View Course Content";
                btnpagar.Text = "Pay for Course";
                nombre = "Name";
                descripcion = "Description";
                horarioinicio = "Start Time";
                horariofin = "End Time";
                diadispo = "Available Days";
                cupo = "Capacity";
                precio = "Price";
                fechains = "Enrollment Date";
                cursoid = "Course ID";
                metodo = "Payment Method";
                monto = "Amount";
                fechapago = "Payment Date";
                diacurs = "Course Day";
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

        private void ESTUDIANTE1_FormClosing(object sender, FormClosingEventArgs e)
        {
            _languageManager.Detach(this);
        }


        #endregion

        #region Declaraciones
        CursoBL CursoBL = new CursoBL();
        EstudianteBL est = new EstudianteBL();
        PagoBL PagoBL = new PagoBL();
        PatenteBL patente = new PatenteBL();
        public string mensajeseguro {  get; set; }
        public string mensajeseguro1 { get; set; }

        public string tema {  get; set; }
        public string mensajeTusCursos { get; set; }
        public string MAIL { get; set; }
        public string direccion { get; set; }
        public string direccionperfil { get; set; }

        public string MensajeConfirmacion { get; set; }
        public string titulomensaje { get; set; }
        public string mensajegrilla { get; set; }
        public string mensajepagocurso { get; set; }
        public string mensajenopagos { get; set; }
        public string rol { get; set; }
        public string mensaje1 { get; private set; }
        public string info { get; private set; }
        public string nombre { get; private set; }
        public string descripcion { get; private set; }
        public string horarioinicio { get; private set; }
        public string horariofin { get; private set; }
        public string diadispo { get; private set; }
        public string cupo { get; private set; }
        public string precio { get; private set; }
        public string fechains { get; private set; }
        public string cursoid { get; private set; }
        public string metodo { get; private set; }
        public string monto { get; private set; }
        public string fechapago { get; private set; }
        public string mensajemail { get; private set; }
        public string manual { get; private set; }
        public string ayuda { get; private set; }
        public string descargar { get; private set; }
        public string manual1 { get; private set; }
        public string descarga { get; private set; }
        public string manual2 { get; private set; }
        public string archivo { get; private set; }
        public string manual3 { get; private set; }
        public string diacurs { get; private set; }
        #endregion
        #region Tuscursos
        private void lbltuscursos_Click(object sender, EventArgs e)
        {
            grdPagos.Visible = false;


            BotonesVisbilidadPerfil(0);
            this.BackgroundImage = Image.FromFile(direccion);
            string nombreColumna = "fechaInscripcion";
            tema = @"PantallaTusCursos.htm";


            // Verificar si la columna ya existe
            if (!grdcursos.Columns.Contains(nombreColumna))
            {
                // Si la columna no existe, crearla
                grdcursos.Columns.Add(nombreColumna, fechains);
            }
            VerInscripciones();
            // Verifica si la grilla tiene filas
            if (grdcursos.Rows.Count == 0) // Si no hay filas, se oculta la grilla
            {
                grdcursos.Visible = false; // Oculta la grilla si no hay cursos
                btnInscribir.Visible = false; // Oculta el botón de inscripción si no hay cursos
                MessageBox.Show(mensajeTusCursos);
            }
            else
            {
                grdcursos.Visible = true; // Muestra la grilla si hay cursos
                if (patente.ValidarPatente(rol, est.ObtenerIdEstudiante(MAIL), 2) == 1)
                {
                    btnpagar.Visible = true;
                }
                else
                {
                    btnpagar.Visible = false;
                }
                if (patente.ValidarPatente(rol, est.ObtenerIdEstudiante(MAIL), 10) == 1)
                {
                    btnbaja.Visible = true;
                }
                else
                {
                    btnbaja.Visible = false;
                }
                if (patente.ValidarPatente(rol, est.ObtenerIdEstudiante(MAIL), 10) == 1)
                {
                    btncontenidocurso.Visible = true;
                }
                else
                { 
                    btncontenidocurso.Visible = false;
                }
            }
        }
        #endregion
        #region Load
        private void ESTUDIANTE1_Load(object sender, EventArgs e)
        {
            grdcursos.Columns.Add("idCurso", "IdCurso");
            grdcursos.Columns["idCurso"].Visible = false;
            grdcursos.Columns.Add("nombreCurso", nombre);
            grdcursos.Columns.Add("descripcion", descripcion);
            grdcursos.Columns.Add("horarioInicio", horarioinicio);
            grdcursos.Columns.Add("horarioFin", horariofin);
            grdcursos.Columns.Add("diasDisponibles", diadispo);
            grdcursos.Columns.Add("cupoCurso", cupo);
            grdcursos.Columns.Add("precioCurso", precio);
            grdcursos.Columns.Add("fechaInscripcion", fechains);
            BotonesVisbilidadPerfil(0);
            grdcursos.RowHeadersVisible = false;
            grdcursos.AllowUserToAddRows = false;
            grdcursos.AllowUserToDeleteRows = false;
            grdcursos.EditMode = DataGridViewEditMode.EditProgrammatically;
            grdcursos.MultiSelect = false;
            grdcursos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grdcursos.Visible = false;
            btnInscribir.Visible = false;
            grdcursos.ReadOnly = true;
            grdcursos.AllowUserToResizeColumns = false;
            grdcursos.AllowUserToResizeRows = false;


            // Conserva la posición X actual de cada control
            // Coordenadas iniciales
            int posicionX = txtnombre.Location.X;
            int posicionY = txtnombre.Location.Y;

            int espacioVertical = 21; // Espacio vertical uniforme entre controles
            BotonesVisbilidadPerfil(0);

            // Alinear y posicionar los controles
            txtnombre.Location = new System.Drawing.Point(posicionX, posicionY);
            txtapellido.Location = new System.Drawing.Point(posicionX, posicionY + espacioVertical * 1);
            txtnumlegajo.Location = new System.Drawing.Point(posicionX, posicionY + espacioVertical * 2);
            txtcorreo.Location = new System.Drawing.Point(posicionX, posicionY + espacioVertical * 3);
            txtdire.Location = new System.Drawing.Point(posicionX, posicionY + espacioVertical * 4);
            txtfecha.Location = new System.Drawing.Point(posicionX, posicionY + espacioVertical * 5);
            txtdni.Location = new System.Drawing.Point(posicionX, posicionY + espacioVertical * 6);


            txtnombre.Enabled = false;
            txtapellido.Enabled = false;
            txtcorreo.Enabled = false;
            txtdire.Enabled = false;
            txtdni.Enabled = false;
            txtfecha.Enabled = false;
            txtnumlegajo.Enabled = false;

            // Agregar columnas al DataGridView de pagos
            grdPagos.Columns.Add("idPago", "IdPago");
            grdPagos.Columns["idPago"].Visible = false; // Ocultar la columna de ID de pago
            grdPagos.Columns.Add("idCurso", cursoid);
            grdPagos.Columns.Add("MetododePago", metodo);
            grdPagos.Columns.Add("monto", monto);
            grdPagos.Columns.Add("idEstudiante", "Id Estudiante");
            grdPagos.Columns["idEstudiante"].Visible = false;
            grdPagos.Columns.Add("fechaPago",fechapago);



            // Configuración adicional del DataGridView
            grdPagos.RowHeadersVisible = false;
            grdPagos.AllowUserToAddRows = false;
            grdPagos.AllowUserToDeleteRows = false;
            grdPagos.EditMode = DataGridViewEditMode.EditProgrammatically;
            grdPagos.MultiSelect = false;
            grdPagos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grdPagos.Visible = false;
            btnpagar.Visible = false;
            grdPagos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            grdPagos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grdPagos.ReadOnly = true;

            grdPagos.AllowUserToResizeColumns = false;
            grdPagos.AllowUserToResizeRows = false;

            #region ValidarPatentePerfil

            if (patente.ValidarPatente(rol, est.ObtenerIdEstudiante(MAIL), 4) == 1)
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

            #endregion

            #region ValidarPatentePagos

            if (patente.ValidarPatente(rol, est.ObtenerIdEstudiante(MAIL), 6) == 1)
            {
                lblpagos.BackColor = Color.Transparent;
                lblpagos.MouseEnter += lblpagos_MouseEnter;  // Usar el manejador de lblpagos
                lblpagos.MouseLeave += lblpagos_MouseLeave;  // Usar el manejador de lblpagos
                lblpagos.Click += lblpagos_Click;            // Usar el manejador de lblpagos
            }
            else
            {
                lblpagos.BackColor = ColorTranslator.FromHtml("#91a4cf");
                lblpagos.MouseEnter -= lblpagos_MouseEnter;
                lblpagos.MouseLeave -= lblpagos_MouseLeave;
                lblpagos.Click -= lblpagos_Click;
            }

            #endregion

            #region ValidarPatenteTusCursos

            if (patente.ValidarPatente(rol, est.ObtenerIdEstudiante(MAIL), 5) == 1)
            {
                lbltuscursos.BackColor = Color.Transparent;
                lbltuscursos.MouseEnter += lbltuscursos_MouseEnter;  // Usar el manejador de lbltuscursos
                lbltuscursos.MouseLeave += lbltuscursos_MouseLeave;  // Usar el manejador de lbltuscursos
                lbltuscursos.Click += lbltuscursos_Click;            // Usar el manejador de lbltuscursos
            }
            else
            {
                lbltuscursos.BackColor = ColorTranslator.FromHtml("#91a4cf");
                lbltuscursos.MouseEnter -= lbltuscursos_MouseEnter;
                lbltuscursos.MouseLeave -= lbltuscursos_MouseLeave;
                lbltuscursos.Click -= lbltuscursos_Click;
            }

            #endregion

            #region ValidarPatenteCursos

            if (patente.ValidarPatente(rol, est.ObtenerIdEstudiante(MAIL), 7) == 1)
            {
                lblcursos.BackColor = Color.Transparent;
                lblcursos.MouseEnter += lblcursos_MouseEnter;  // Usar el manejador de lblcursos
                lblcursos.MouseLeave += lblcursos_MouseLeave;  // Usar el manejador de lblcursos
                lblcursos.Click += lblcursos_Click;            // Usar el manejador de lblcursos
            }
            else
            {
                lblcursos.BackColor = ColorTranslator.FromHtml("#91a4cf");
                lblcursos.MouseEnter -= lblcursos_MouseEnter;
                lblcursos.MouseLeave -= lblcursos_MouseLeave;
                lblcursos.Click -= lblcursos_Click;
            }

            #endregion


            btncontenidocurso.Visible = false;
            btnbaja.Visible = false;

        }
        #endregion
        #region GrillaCursos

        public void Actualizar()
        {
            grdcursos.Rows.Clear(); // Limpiar todas las filas antes de agregar nuevas
            foreach (Curso m in CursoBL.listarCursos(est.ObtenerIdEstudiante(MAIL)))
            {
                grdcursos.Rows.Add(m.IdCurso, m.NombreCurso, m.Descripcion, m.HorarioInicio, m.HorarioFin, m.DiasDisponibles, m.CupoCurso, m.PrecioCurso);
            }
            if (grdcursos.Rows.Count == 0)
            {
                MessageBox.Show(mensaje1, info, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        #endregion

        #region GrillaTusCursos

        public void VerInscripciones()
        {
            grdcursos.Rows.Clear();
            grdcursos.Columns["diasDisponibles"].HeaderText = diacurs;


            foreach (Curso m in CursoBL.Lista(est.ObtenerIdEstudiante(MAIL)))
            {
                grdcursos.Rows.Add(m.IdCurso, m.NombreCurso, m.Descripcion, m.HorarioInicio, m.HorarioFin, m.DiasDisponibles, m.CupoCurso, m.PrecioCurso, m.fechainscripcion);

            }

        }
        #endregion
        #region Labels Estetica


        private void lblmiperfil_MouseLeave(object sender, EventArgs e)
        {
            lblmiperfil.BackColor = Color.Transparent;
        }
        private void lbltuscursos_MouseEnter(object sender, EventArgs e)
        {
            lbltuscursos.BackColor = Color.FromArgb(128, 155, 179, 232);
        }

        private void lbltuscursos_MouseLeave(object sender, EventArgs e)
        {
            lbltuscursos.BackColor = Color.Transparent;
        }

        private void lblcursos_MouseEnter(object sender, EventArgs e)
        {
            lblcursos.BackColor = Color.FromArgb(128, 155, 179, 232);
        }

        private void lblcursos_MouseLeave(object sender, EventArgs e)
        {
            lblcursos.BackColor = Color.Transparent;
        }

        private void lblpagos_MouseEnter(object sender, EventArgs e)
        {
            lblpagos.BackColor = Color.FromArgb(128, 155, 179, 232);
        }
        private void lblmiperfil_MouseEnter(object sender, EventArgs e)
        {
            lblmiperfil.BackColor = Color.FromArgb(128, 155, 179, 232);
        }
        private void lblpagos_MouseLeave(object sender, EventArgs e)
        {
            lblpagos.BackColor = Color.Transparent;
        }
        #endregion
        #region BotonCursos
        private void lblcursos_Click(object sender, EventArgs e)
        {
            tema = @"PantallaCursosDisponibles.htm";

            btnbaja.Visible = false;

            grdPagos.Visible = false;
            this.BackgroundImage = Image.FromFile(direccion);
            Actualizar();
            grdcursos.Visible = true;
            if (patente.ValidarPatente(rol, est.ObtenerIdEstudiante(MAIL), 3) == 1)
            {
                btnInscribir.Visible = true;
            }
            else
            {
                btnInscribir.Visible = false;
            }
            if (patente.ValidarPatente(rol, est.ObtenerIdEstudiante(MAIL), 9) == 1)
            {
                btncontenidocurso.Visible = true;
            }
            else
            {
                btncontenidocurso.Visible = false;
            }
            BotonesVisbilidadPerfil(0);
            btnpagar.Visible = false;
        }
        #endregion
        #region botonInscribirCurso
        private void btnInscribir_Click(object sender, EventArgs e)
        {
                BotonesVisbilidadPerfil(0);

                    int mId = 0;
                    if (grdcursos.SelectedRows.Count > 0)
                    {
                        mId = int.Parse(grdcursos.SelectedRows[0].Cells[0].Value.ToString());
                        // Verifica que mId no sea 0
                        string horainicio = grdcursos.SelectedRows[0].Cells["horarioInicio"].Value.ToString();
                        string horafin = grdcursos.SelectedRows[0].Cells["horarioFin"].Value.ToString();
                        string dias = grdcursos.SelectedRows[0].Cells["diasDisponibles"].Value.ToString();
                        this.Hide();
                        EstudianteInscribirCurso F = new EstudianteInscribirCurso(_languageManager);
                        F.idCurso = mId;
                        F.horarioinicio = horainicio;
                        F.horariofin = horafin;
                        F.dias = dias;
                        F.mail = MAIL;
                        F.rol = rol;
                        F.Show();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show(mensajegrilla);
                    }
  
        }
        #endregion
        #region Mi perfil
        private void lblmiperfil_Click(object sender, EventArgs e)
        {
            btnbaja.Visible = false;
            btncontenidocurso.Visible = false;  
            grdcursos.Visible = false;
            grdPagos.Visible = false;
            btnInscribir.Visible = false;
            this.BackgroundImage = Image.FromFile(direccionperfil);
            BotonesVisbilidadPerfil(1);
            VisualizarPerfil(est.ObtenerIdEstudiante(MAIL));
            if (patente.ValidarPatente(rol, est.ObtenerIdEstudiante(MAIL), 1) == 1)
            {
                lblactualizar.Visible = true;
            }
            else
            {
                lblactualizar.Visible = false;

            }

            btnpagar.Visible = false;

            tema = @"PantallaMiPerfil.htm";
        }
        public void VisualizarPerfil(int id)
        {
            Estudiante estudiante = est.Obtener(id);
            txtnombre.Text = estudiante.Nombre;
            txtapellido.Text = estudiante.apellido;
            txtcorreo.Text = estudiante.correo;
            txtdire.Text = estudiante.Direccion;
            txtdni.Text = estudiante.Dni;
            txtnumlegajo.Text = estudiante.Numlegajo.ToString();
            txtfecha.Text = estudiante.FechaNac.ToString();
            btncambios.Visible = false;

            Bitacora bitacora = new Bitacora();
            bitacora.Criticidad = 2;
            bitacora.Detalle = "Desencriptación de datos de Usuario";
            bitacora.Responsable = MAIL;
            BitacoraBL.Guardar(bitacora);
        }
        #endregion
        #region Pagos
        private void lblpagos_Click(object sender, EventArgs e)
        {
            tema = @"PantallaPagos.htm";

            btnbaja.Visible = false;
            this.BackgroundImage = Image.FromFile(direccion);
            grdcursos.Visible = false;
            btncontenidocurso.Visible = false;
            btnInscribir.Visible = false;
            BotonesVisbilidadPerfil(0);
            lblactualizar.Visible = false;
            btncambios.Visible = false;
            grdPagos.Visible = true;
            ActualizarGrillaPagos();
            btnpagar.Visible = false;
            if (grdPagos.Rows.Count == 0) // Si no hay filas, se oculta la grilla
            {
                grdPagos.Visible = false;
                MessageBox.Show(mensajenopagos);
            }
            else
            {
                grdPagos.Visible = true;
            }


        }
        #endregion
        #region Botonesdeperfilvaciado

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

        #region ActualizarPerfil
        private void lblactualizar_Click(object sender, EventArgs e)
        {
            txtnombre.Enabled = true;
            txtapellido.Enabled = true;
            txtcorreo.Enabled = true;
            txtdire.Enabled = true;
            txtdni.Enabled = true;
            txtfecha.Enabled = true;
            txtnumlegajo.Enabled = true;

        }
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
            Estudiante estu = new Estudiante();
            estu.Id = est.ObtenerIdEstudiante(MAIL);
            estu.Numlegajo = int.Parse(txtnumlegajo.Text);
            estu.Dni = txtdni.Text;
            estu.Direccion = txtdire.Text;
            estu.FechaNac = DateTime.Parse(txtfecha.Text);


            if (MAIL != txtcorreo.Text)
            {

                if (UsuarioBL.IdentificarUsuario(txtcorreo.Text) == -2)
                {
                    Actualizar(estu, txtcorreo.Text, txtnombre.Text, txtapellido.Text);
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
                        txtnumlegajo.Enabled = false;

                    }
                }
                else
                {
                    MessageBox.Show(mensajemail);
                    txtcorreo.Text = MAIL;
                }
            }
            else
            {
                Actualizar(estu, txtcorreo.Text, txtnombre.Text, txtapellido.Text);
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
                    txtnumlegajo.Enabled = false;

                }
            }


        }

        public void Actualizar(Estudiante estudiante, string correo, string nombre, string apellido)
        {
            est.Actualizar(estudiante, correo, nombre, apellido);
            Bitacora b = new Bitacora();

            b.Criticidad = 2;
            b.Detalle = "Calculo Digitos Verificadores";
            b.Responsable = MAIL;
            BitacoraBL.Guardar(b);

            b.Criticidad = 3;
            b.Detalle = "Modificación de Datos de usuario";
            b.Responsable = MAIL;
            BitacoraBL.Guardar(b);
        }
        #endregion

        #region ActualizarGrillaPagos

        public void ActualizarGrillaPagos()
        {
            grdcursos.Visible = false;
            grdPagos.Rows.Clear(); // Limpiar todas las filas antes de agregar nuevas
            foreach (Pago m in PagoBL.ListarPagos(est.ObtenerIdEstudiante(MAIL)))
            {
                grdPagos.Rows.Add(m.id, m.idCurso, m.metodo, m.monto, m.idEstudiante, m.fecha);
            }

        }

        #endregion

        #region boton PagarCurso
        private void btnpagar_Click(object sender, EventArgs e)
        {
            {
                int mId = 0;
                float monto = 0;

                BotonesVisbilidadPerfil(0);
                if (grdcursos.SelectedRows.Count > 0)
                {

                    if (grdcursos.SelectedRows.Count > 0)
                    {
                        mId = int.Parse(grdcursos.SelectedRows[0].Cells[0].Value.ToString());
                        monto = float.Parse(grdcursos.SelectedRows[0].Cells[7].Value.ToString());
                        // Verifica que mId no sea 0
                    }
                    else
                    {
                        MessageBox.Show(mensajegrilla);
                    }
                    if (PagoBL.VerificarPago(mId, est.ObtenerIdEstudiante(MAIL)) == 0)
                    {
                        PagoCurso F = new PagoCurso(_languageManager);
                        F.IdCurso = mId;
                        F.precio = monto;
                        F.mail = MAIL;
                        F.idEstudiante = est.ObtenerIdEstudiante(MAIL);
                        F.Show();
                    }
                    else
                    {
                        MessageBox.Show(mensajepagocurso);
                    }
                }
                else
                {
                    MessageBox.Show(mensajegrilla);
                }


            }

        }
    #endregion

        #region Boton Bajaa
        private void btnbaja_Click(object sender, EventArgs e)
        {
            {
                int mId = 0;

                BotonesVisbilidadPerfil(0);
                if (grdcursos.SelectedRows.Count > 0)
                {
                    mId = int.Parse(grdcursos.SelectedRows[0].Cells[0].Value.ToString());
                    // Verifica que mId no sea 0

                    DialogResult result = MessageBox.Show(mensajeseguro, mensajeseguro1, MessageBoxButtons.YesNo);

                    // Verifica la respuesta del usuario
                    if (result == DialogResult.Yes)
                    {
                        
                        est.Eliminar(est.ObtenerIdEstudiante(MAIL),mId);
                        Bitacora b = new Bitacora();
                        b.Criticidad = 3;
                        b.Detalle = "Baja Estudiante de Curso";
                        b.Responsable = MAIL;

                        BitacoraBL.Guardar(b);
                        b.Criticidad = 2;
                        b.Detalle = "Actualización Cupo Curso";
                        b.Responsable = MAIL;

                        BitacoraBL.Guardar(b);

                        VerInscripciones();
                    }
                }
                else
                {
                    MessageBox.Show(mensajegrilla);
                }

            }
        }
        #endregion


        #region VerContenidoCurso
        private void btncontenidocurso_Click(object sender, EventArgs e)
        {
            int mId = 0;
            BotonesVisbilidadPerfil(0);
            if (grdcursos.SelectedRows.Count > 0)
            {
  
                mId = int.Parse(grdcursos.SelectedRows[0].Cells[0].Value.ToString());
                this.Hide();
               
                contenido c = new contenido(_languageManager);
                c.idcurso = mId;
                c.mail = MAIL;
                c.rol = rol;
                c.Show();

                this.Close();
    

                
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

        private void ESTUDIANTE1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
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

