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
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Login.COORDINADOR
{
    public partial class COORDINADOR1 : Form,IObserver
    {
        #region ObserverMultidioma
        private ManejadorLenguaje _languageManager = new ManejadorLenguaje();

        public string direccionperfil { get; private set; }
        public string MensajeConfirmacion { get; private set; }
        public string titulomensaje { get; private set; }
        public string direccionperfil1 { get; private set; }
        public string mensajegrilla { get; private set; }
        public string mensajegrilla1 { get; private set; }
        public string mail { get; internal set; }
        public string rol { get; internal set; }

        public string temaEspecifico { get; internal set; } 

        public COORDINADOR1(ManejadorLenguaje languageManager)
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
                this.BackgroundImage = Image.FromFile(@"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Primera pantalla Coordinador Espanol.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;
                direccionperfil = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Pantalla mi perfil coordinador Espanol.png";
                MensajeConfirmacion = "Modificación exitosa. ¿Desea continuar modificando?";
                titulomensaje = "Confirmación de Cambio";
                direccionperfil1 = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Primera pantalla Coordinador Espanol.png";
                mensajegrilla = "Porfavor, seleccione un curso para continuar";
                mensajegrilla1 = "Porfavor, seleccione un profesor para continuar";

                lblactualizar.Text = "Actualizar Perfil";
                btnProfesores.Text = "Asignar profesores";
                btnContenidoCurso.Text = "Gestionar programa del curso";
                tituloIdCurso = "IdCurso";
                tituloNombreCurso = "Nombre";
                tituloDescripcion = "Descripción";
                tituloHorarioInicio = "Horario Inicio";
                tituloHorarioFin = "Horario Fin";
                tituloDiasDisponibles = "Días Asignados";
                tituloCupoCurso = "Cupo del curso";
                tituloPrecio = "Precio";

                tituloIdProfesor = "ID Profesor";
                tituloNombreProfesor = "Nombre";
                tituloEspecialidad = "Especialidad";
                tituloFechaContratacion = "Fecha de Contratación";
                tituloCorreoProfesor = "Correo Electrónico";
                tituloDireccionProfesor = "Dirección";
                tituloDniProfesor = "DNI";
                tituloEdadProfesor = "Edad";
                tituloFechaNacProfesor = "Fecha de Nacimiento";
                tituloApellidoProfesor = "Apellido";
                btnagregar.Text = "Agregar";
                btneditar.Text = "Editar";
                btneliminar.Text = "Eliminar";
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
                helpProvider1.HelpNamespace = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Login\bin\Debug\Manual\ManualdeAyuda.chm";


            }
            else if (language == "en")
            {
                Thread.CurrentThread.CurrentUICulture = new CultureInfo("en-US");

                this.Text = "Music's Space";
                this.BackgroundImage = Image.FromFile(@"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Primer pantalla ingles coordinador.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;
                direccionperfil = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\PantallaCoordinador Ingles.png";
                MensajeConfirmacion = "Modification successful. Would you like to continue editing?";
                titulomensaje = "Change Confirmation";
                direccionperfil1=@"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Primer pantalla ingles coordinador.png";
                mensajegrilla = "Please select a course to continue.";
                mensajegrilla1 = "Please select a teacher to continue";

                lblactualizar.Text = "Update Profile";
                btnProfesores.Text = "Assign Teachers";
                mensajemail = "This email already exists in the system";
                btnContenidoCurso.Text = "Manage Course Syllabus";

                tituloIdCurso = "Course ID";
                tituloNombreCurso = "Name";
                tituloDescripcion = "Description";
                tituloHorarioInicio = "Start Time";
                tituloHorarioFin = "End Time";
                tituloDiasDisponibles = "Assigned Days";
                tituloCupoCurso = "Course Capacity";
                tituloPrecio = "Price";

                tituloIdProfesor = "Professor ID";
                tituloNombreProfesor = "Name";
                tituloEspecialidad = "Specialty";
                tituloFechaContratacion = "Hiring Date";
                tituloCorreoProfesor = "Email";
                tituloDireccionProfesor = "Address";
                tituloDniProfesor = "ID Number";
                tituloEdadProfesor = "Age";
                tituloFechaNacProfesor = "Birth Date";
                tituloApellidoProfesor = "Last Name";

                btnagregar.Text = "Add";
                btneditar.Text = "Edit";
                btneliminar.Text = "Delete";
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

        private void Profesor1_FormClosing(object sender, FormClosingEventArgs e)
        {
            _languageManager.Detach(this); // Desuscribirse cuando el formulario se cierra
        }


        #endregion

        #region Declaraciones

        PatenteBL patente = new PatenteBL();
        CoordinadorBL coordinador = new CoordinadorBL();
        public string tituloIdProfesor { get; private set; }
        public string tituloNombreProfesor { get; private set; }
        public string tituloEspecialidad { get; private set; }
        public string tituloFechaContratacion { get; private set; }
        public string tituloCorreoProfesor { get; private set; }
        public string tituloDireccionProfesor { get; private set; }
        public string tituloDniProfesor { get; private set; }
        public string tituloEdadProfesor { get; private set; }
        public string tituloFechaNacProfesor { get; private set; }
        public string tituloApellidoProfesor { get; private set; }
        public string tituloIdCurso { get; private set; }
        public string tituloNombreCurso { get; private set; }
        public string tituloDescripcion { get; private set; }
        public string tituloHorarioInicio { get; private set; }
        public string tituloHorarioFin { get; private set; }
        public string tituloDiasDisponibles { get; private set; }
        public string tituloCupoCurso { get; private set; }
        public string tituloPrecio { get; private set; }
        public string mensajemail { get; private set; }
        public string manual { get; private set; }
        public string manual1 { get; private set; }
        public string descarga { get; private set; }
        public string manual2 { get; private set; }
        public string archivo { get; private set; }
        public string manual3 { get; private set; }
        public string ayuda { get; private set; }
        public string descargar { get; private set; }

        #endregion

        #region Load
        private void COORDINADOR1_Load(object sender, EventArgs e)
        {
            SeguridadSistemaBL seg = new SeguridadSistemaBL();
            
            byte[] key = Encoding.UTF8.GetBytes("EstaEsUnaClaveSegura!");

            byte[] ivcorreo = new byte[16];

            byte[] ivnombre = new byte[16];

            byte[] ivapellido = new byte[16];

            string Nombre = seg.Cifrado("Marta", key, ivnombre).ToString();
            string apellido = seg.Cifrado("Gomez", key, ivapellido).ToString();
            string correo = seg.Cifrado("martagomez@gmail.com", key, ivcorreo).ToString();
            grdcursos.Columns.Add("idCurso", tituloIdCurso); // 1
            grdcursos.Columns.Add("nombreCurso", tituloNombreCurso); // 2
            grdcursos.Columns.Add("descripcion", tituloDescripcion); // 3
            grdcursos.Columns.Add("horarioInicio", tituloHorarioInicio); // 4
            grdcursos.Columns.Add("horarioFin", tituloHorarioFin); // 5
            grdcursos.Columns.Add("diasDisponibles", tituloDiasDisponibles); // 6
            grdcursos.Columns.Add("cupoCurso", tituloCupoCurso); // 7
            grdcursos.Columns.Add("Precio", tituloPrecio); // 8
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

            grdProfes.Columns.Clear();

            grdProfes.Columns.Add("idProfesor", tituloIdProfesor);
            grdProfes.Columns.Add("nombre", tituloNombreProfesor);
            grdProfes.Columns.Add("especialidad", tituloEspecialidad);
            grdProfes.Columns.Add("fechaContratacion", tituloFechaContratacion);
            grdProfes.Columns.Add("correo", tituloCorreoProfesor);
            grdProfes.Columns.Add("direccion", tituloDireccionProfesor);
            grdProfes.Columns.Add("dni", tituloDniProfesor);
            grdProfes.Columns.Add("edad", tituloEdadProfesor);
            grdProfes.Columns.Add("FechaNac", tituloFechaNacProfesor);
            grdProfes.Columns.Add("apellido", tituloApellidoProfesor);

            // Configuraciones adicionales del DataGridView
            grdProfes.RowHeadersVisible = false;
            grdProfes.AllowUserToAddRows = false;
            grdProfes.AllowUserToDeleteRows = false;
            grdProfes.EditMode = DataGridViewEditMode.EditProgrammatically;
            grdProfes.MultiSelect = false;
            grdProfes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grdProfes.Visible = true;
            grdProfes.ReadOnly = true;
            grdProfes.AllowUserToResizeColumns = false;
            grdProfes.AllowUserToResizeRows = false;
            #region ValidarPatentes

            if (patente.ValidarPatente(rol, coordinador.ObtenerIdCoordinador(mail), 4) == 1) //patente de mi perfil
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
            grdcursos.Visible = false;
            // Conserva la posición X actual de cada control
            // Coordenadas iniciales
            int posicionX = txtnombre.Location.X;
            int posicionY = txtnombre.Location.Y;

            int espacioVertical = 26; // Espacio vertical uniforme entre controles
            BotonesVisbilidadPerfil(0);

            // Alinear y posicionar los controles
            txtnombre.Location = new Point(posicionX, posicionY);
            txtapellido.Location = new Point(posicionX, posicionY + espacioVertical * 1);
            txtcorreo.Location = new Point(posicionX, posicionY + espacioVertical * 2);
            txtdire.Location = new Point(posicionX, posicionY + espacioVertical * 3);
            txtfecha.Location = new Point(posicionX, posicionY + espacioVertical * 4);
            txtdni.Location = new Point(posicionX, posicionY + espacioVertical * 5);

            txtnombre.Enabled = false;
            txtcorreo.Enabled = false;
            txtdire.Enabled = false;
            txtdni.Enabled = false;
            txtfecha.Enabled = false;
            txtapellido.Enabled = false;
            btnContenidoCurso.Visible = false;
            btnProfesores.Visible = false;
            grdcursos.Visible = false;


            Actualizar();

            grdProfes.Visible = false;

            label1.Visible = true;

            ActualizarGrillaProfes();
            btnagregar.Visible = false;
            btneditar.Visible = false;
            btneliminar.Visible = false;
            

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
                txtapellido.Visible = false;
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
                txtapellido.Visible = true;
                lblactualizar.Visible = true;
            }
        }
        #endregion

        #region Labels Estetica


        private void lblmiperfil_MouseEnter(object sender, EventArgs e)
        {
            lblmiperfil.BackColor = Color.FromArgb(128, 155, 179, 232);
        }

        private void lblmiperfil_MouseLeave(object sender, EventArgs e)
        {
            lblmiperfil.BackColor = Color.Transparent;
        }

        private void lblcursos_MouseLeave(object sender, EventArgs e)
        {
            lblcursos.BackColor = Color.Transparent;
        }

        private void lblcursos_MouseEnter(object sender, EventArgs e)
        {
            lblcursos.BackColor = Color.FromArgb(128, 155, 179, 232);
        }
        private void label1_MouseEnter(object sender, EventArgs e)
        {
            label1.BackColor = Color.FromArgb(128, 155, 179, 232);
        }

        private void label1_MouseLeave(object sender, EventArgs e)
        {
            label1.BackColor = Color.Transparent;
        }
        #endregion

        #region Mi perfil
        private void lblmiperfil_Click(object sender, EventArgs e)
        {
            btneditar.Visible = false;
            btneliminar.Visible = false;
            btnagregar.Visible = false;
            grdProfes.Visible = false;
            BotonesVisbilidadPerfil(1);
            btnContenidoCurso.Visible = false;
            btnProfesores.Visible = false;
            this.BackgroundImage = Image.FromFile(direccionperfil);
            this.BackgroundImageLayout = ImageLayout.Stretch;

            if (patente.ValidarPatente(rol, coordinador.ObtenerIdCoordinador(mail), 1) == 1) //patente de actualizar perfil
            {
                lblactualizar.Visible = true;
            }
            else
            {
                lblactualizar.Visible = false;

            }
           
            grdcursos.Visible = false;
          
            VisualizarPerfil(coordinador.ObtenerIdCoordinador(mail));

            temaEspecifico = "PantallaMiperfil.htm";
        }
        #endregion

        #region Visualizar Perfil
        public void VisualizarPerfil(int id)
        {
            BE.Coordinador coordin = coordinador.Obtener(id);
            txtnombre.Text = coordin.Nombre;
            txtapellido.Text = coordin.apellido;
            txtcorreo.Text = coordin.correo;
            txtdire.Text = coordin.Direccion;
            txtdni.Text = coordin.Dni;
            txtfecha.Text = coordin.FechaNac.ToString();
            btncambios.Visible = false;

            Bitacora bitacora = new Bitacora();
            bitacora.Criticidad = 2;
            bitacora.Detalle = "Desencriptación de datos de Usuario";
            bitacora.Responsable = mail;
            BitacoraBL.Guardar(bitacora);

        }
        #endregion

        #region Boton Cursos
        private void lblcursos_Click(object sender, EventArgs e)
        {
            grdProfes.Visible = false;
            btneditar.Visible = false;
            btneliminar.Visible = false;
            btnagregar.Visible = false;
            this.BackgroundImage = Image.FromFile(direccionperfil1);
            this.BackgroundImageLayout = ImageLayout.Stretch;
            grdcursos.Visible = true;
            Actualizar();
            BotonesVisbilidadPerfil(0);

            if (patente.ValidarPatente(rol, coordinador.ObtenerIdCoordinador(mail), 21) == 1)
            {
                btnContenidoCurso.Visible = true;
                btnContenidoCurso.BackColor = SystemColors.ActiveCaption;

            }
            else
            {
                btnContenidoCurso.Visible = false;
            }
            if (patente.ValidarPatente(rol, coordinador.ObtenerIdCoordinador(mail), 22) == 1)
            {
                btnProfesores.Visible = true;
            }
            else
            {
                btnProfesores.Visible = false;
            }

            temaEspecifico = "PantallaCursos.htm";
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
        }
        #endregion

        #region Grilla Cursos
        public void Actualizar()
        {
            grdcursos.Rows.Clear(); // Limpiar todas las filas antes de agregar nuevas
            foreach (Curso m in CursoBL.ListarCursos())
            {
                grdcursos.Rows.Add(m.IdCurso, m.NombreCurso, m.Descripcion, m.HorarioInicio, m.HorarioFin, m.DiasDisponibles, m.CupoCurso,m.PrecioCurso);
            }
        }
        #endregion
        private void btnContenidoCurso_Click(object sender, EventArgs e)
        {
            int mId = 0;
            BotonesVisbilidadPerfil(0);
            if (grdcursos.SelectedRows.Count > 0)
            {

                mId = int.Parse(grdcursos.SelectedRows[0].Cells[0].Value.ToString());

                ContenidoCurso c = new ContenidoCurso(_languageManager);
                c.idcurso = mId;
                c.mail = mail;
                c.rol = rol;
                this.Hide();
                c.Show();
                this.Close();



            }
            else
            {
                MessageBox.Show(mensajegrilla);
            }
        }
        #region Boton Cambios
        private void btncambios_Click(object sender, EventArgs e)
        {
            BE.Coordinador coordina = new BE.Coordinador();
            coordina.Id = coordinador.ObtenerIdCoordinador(mail);
            coordina.Dni = txtdni.Text;
            coordina.Direccion = txtdire.Text;
            coordina.FechaNac = DateTime.Parse(txtfecha.Text);


            if (mail != txtcorreo.Text)
            {

                if (UsuarioBL.IdentificarUsuario(txtcorreo.Text) == -2)
                {
                    Actualizar(coordina, txtcorreo.Text, txtnombre.Text, txtapellido.Text);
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
                Actualizar(coordina, txtcorreo.Text, txtnombre.Text, txtapellido.Text);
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
        public void Actualizar(Coordinador coordinador1, string correo, string nombre, string apellido)
        {
            coordinador.Actualizar(coordinador1, correo, nombre, apellido);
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

        #endregion
        #region Text index change
        private void txtapellido_TextChanged(object sender, EventArgs e)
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
        private void txtnombre_TextChanged(object sender, EventArgs e)
        {
            btncambios.Visible = true;

        }
        #endregion

        #region btn profes
        private void btnProfesores_Click(object sender, EventArgs e)
        {
            int mcod = 0;
            if (grdcursos.SelectedRows.Count > 0)
            {
                mcod = int.Parse(grdcursos.SelectedRows[0].Cells[0].Value.ToString());
                ListadosProfes1 profe = new ListadosProfes1(_languageManager);
                profe.mail = mail;
                profe.rol = rol;
                profe.idcurso = mcod;
                this.Hide();
                profe.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show(mensajegrilla);
            }
        }

        #endregion

        #region boton Profesor
        private void label1_Click(object sender, EventArgs e)
        {
            BotonesVisbilidadPerfil(0);
            btnContenidoCurso.Visible = false;
            btnProfesores.Visible = false;
            grdcursos.Visible = false;
            grdProfes.Visible = true;
            ActualizarGrillaProfes();
            if (patente.ValidarPatente(rol, coordinador.ObtenerIdCoordinador(mail), 25) == 1) //patente de mi perfil
            {
                btnagregar.Visible = true;
            }
            else
            {
                btnagregar.Visible = false;
            }
            if (patente.ValidarPatente(rol, coordinador.ObtenerIdCoordinador(mail), 26) == 1) //patente de mi perfil
            {
                btneliminar.Visible = true;
            }
            else
            {
                btneliminar.Visible = false;
            }
            if (patente.ValidarPatente(rol, coordinador.ObtenerIdCoordinador(mail), 27) == 1) //patente de mi perfil
            {
                btneditar.Visible = true;
            }
            else
            {
                btneditar.Visible = false;

            }

            temaEspecifico = "PantallaProfesores.htm";

        }
        #endregion

        #region ActualizarGrillaProfes
        public void ActualizarGrillaProfes()
        {
            grdProfes.Rows.Clear(); // Limpiar todas las filas antes de agregar nuevas
            foreach (BE.Profesor p in ProfesorBL.listar())
            {
                grdProfes.Rows.Add(p.Id, p.Nombre, p.especialidad, p.FechadeContratacion, p.correo, p.Direccion, p.Dni, p.edad, p.FechaNac, p.apellido);

                Bitacora bitacora = new Bitacora();
                bitacora.Criticidad = 2;
                bitacora.Detalle = "Desencriptación de datos de Usuario";
                bitacora.Responsable = mail;
                BitacoraBL.Guardar(bitacora);
            }

        }
        #endregion

        private void btnagregar_Click(object sender, EventArgs e)
        {
            NuevoProfesorr n = new NuevoProfesorr(_languageManager);
            n.mail = mail;
            n.rol = rol;
            this.Hide();
            n.Show();
            this.Close();
        }

        private void btneditar_Click(object sender, EventArgs e)
        {
            int mId = 0; //idprofe
            if (grdProfes.SelectedRows.Count > 0)
            {
                mId = int.Parse(grdProfes.SelectedRows[0].Cells[0].Value.ToString());

                NuevoProfesorr m = new NuevoProfesorr(_languageManager);
                m.idprofesor = mId;
                m.Modificacion = 1;
                m.rol = rol;
                m.mail = mail;
        
                m.nombre = grdProfes.SelectedRows[0].Cells[1].Value.ToString();
                m.especialidad = grdProfes.SelectedRows[0].Cells[2].Value.ToString();
                m.correo = grdProfes.SelectedRows[0].Cells[4].Value.ToString();
                m.dire = grdProfes.SelectedRows[0].Cells[5].Value.ToString();
                m.dni = grdProfes.SelectedRows[0].Cells[6].Value.ToString();
                m.fecha = DateTime.Parse(grdProfes.SelectedRows[0].Cells[8].Value.ToString());
                m.apellido = grdProfes.SelectedRows[0].Cells[9].Value.ToString();
                this.Hide();
                m.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show(mensajegrilla1);
            }
        }

        private void btneliminar_Click(object sender, EventArgs e)
        {
            int mId = 0; //idprofe
            if (grdProfes.SelectedRows.Count > 0)
            {
                mId = int.Parse(grdProfes.SelectedRows[0].Cells[0].Value.ToString());

                
                ProfesorBL.Eliminar(mId);
                Bitacora b = new Bitacora();

                b.Criticidad = 2;
                b.Detalle = "Calculo Digitos Verificadores";
                b.Responsable = mail;
                BitacoraBL.Guardar(b);

                b.Criticidad = 2;
                b.Detalle = "Eliminación Usuario";
                b.Responsable = mail;
                BitacoraBL.Guardar(b);
                ActualizarGrillaProfes();
            }
            else
            {
                MessageBox.Show(mensajegrilla1);
            }
        }

        private void lblcerrar_Click(object sender, EventArgs e)
        {
            LogIn a = new LogIn(_languageManager);
            this.Hide();
            a.Show();
            this.Close();
        }

        private void COORDINADOR1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                DialogResult dialogResult = MessageBox.Show(ayuda, descargar, MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dialogResult == DialogResult.Yes)
                {
                    try
                    { 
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

