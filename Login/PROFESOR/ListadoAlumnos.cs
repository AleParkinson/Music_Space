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

namespace Login.Profesor
{
    public partial class ListadoAlumnos : Form , IObserver
    {
        #region Declaraciones
        public int idcurso {  get; set; }    
        public string rol {  get; set; }
        public int idprofe {  get; set; }   
        public string mail { get; set; }  
        public string mensajegrilla {  get; set; }
        public string mensaje {  get; set; }
        public string info { get; set; }
        public string numlegajo { get; private set; }
        public string nom { get; private set; }
        public string correo { get; private set; }
        public string apellido { get; private set; }
        public string manual { get; private set; }
        public string manual1 { get; private set; }
        public string descarga { get; private set; }
        public string manual2 { get; private set; }
        public string archivo { get; private set; }
        public string manual3 { get; private set; }
        public string ayuda { get; private set; }
        public string descargar { get; private set; }

        PatenteBL patente = new PatenteBL();
        ProfesorBL profesor = new ProfesorBL();
        #endregion
        #region ObserverMultidioma
        private ManejadorLenguaje _languageManager = new ManejadorLenguaje();

        public ListadoAlumnos(ManejadorLenguaje languageManager)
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
                this.BackgroundImage = Image.FromFile(@"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\ListadoAlumnos Espanol.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;
                btnEvaluaciones.Text = "Gestionar evaluaciones";
                mensajegrilla = "Porfavor, seleccione un estudiante para continuar";
                lblvolver.Text = "Volver Atrás";
                mensaje = "No hay alumnos asignados a este curso.";
                info = "Información";
                numlegajo = "Numero de Legajo";
                nom = "Nombre";
                correo = "Correo electronico";
                apellido = "Apellido";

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
                this.BackgroundImage = Image.FromFile(@"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\ListadoAlumnos Ingles.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;
                btnEvaluaciones.Text = "Manage evaluations";
                mensajegrilla = "Please select an student to continue.";
                lblvolver.Text = "Go back";
                mensaje = "There are no students assigned to this course.";
                info = "Information";
                numlegajo = "Record Number";
                nom = "Name";
                correo = "Email";
                apellido = "Last Name";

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

        #region Load
        private void ListadoAlumnos_Load(object sender, EventArgs e)
        {
            grdalumnos.Columns.Add("idEstudiante", "idEstediante");
            grdalumnos.Columns["idEstudiante"].Visible = false;
            grdalumnos.Columns.Add("numLegajo", numlegajo);
            grdalumnos.Columns.Add("nombre",nom);
            grdalumnos.Columns.Add("apellido", apellido);
            grdalumnos.Columns.Add("correo", correo);
      
            grdalumnos.RowHeadersVisible = false;
            grdalumnos.AllowUserToAddRows = false;
            grdalumnos.AllowUserToDeleteRows = false;
            grdalumnos.EditMode = DataGridViewEditMode.EditProgrammatically;
            grdalumnos.MultiSelect = false;
            grdalumnos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
  
            grdalumnos.ReadOnly = true;
            grdalumnos.AllowUserToResizeColumns = false;
            grdalumnos.AllowUserToResizeRows = false;
            Actualizar();

            if (patente.ValidarPatente(rol, profesor.ObtenerIdProfesor(mail), 17) == 1)
            {
                btnEvaluaciones.Visible = true;
            }
            else
            {
                btnEvaluaciones.Visible = false;
            }
        }
        #endregion
        #region Actualizar
        public void Actualizar()
        {
            grdalumnos.Rows.Clear(); // Limpiar todas las filas antes de agregar nuevas

            // Llenar el DataGridView con los estudiantes del curso
            foreach (Estudiante m in CursoBL.ListarAlumno(idcurso))
            {
                grdalumnos.Rows.Add(m.Id, m.Numlegajo, m.Nombre, m.apellido, m.correo);
            }

            // Verificar si el DataGridView está vacío
            if (grdalumnos.Rows.Count == 0)
            {
                string mensaje = "No hay alumnos asignados a este curso.";
                MessageBox.Show(mensaje, info, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        #endregion
        #region Evaluaciones

        private void btnEvaluaciones_Click(object sender, EventArgs e)
        {
            int mId = 0;
            if (grdalumnos.SelectedRows.Count > 0)
            {
                this.Hide();
                mId = int.Parse(grdalumnos.SelectedRows[0].Cells[0].Value.ToString());
                Evaluaciones a = new Evaluaciones(_languageManager);
                a.idestudiante = mId;
                a.idcurso = idcurso;
                a.mail = mail;
                a.rol = rol;
                a.ShowDialog();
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
            Profesor127 profe = new Profesor127(_languageManager);
            profe.rol = rol;
            profe.mail = mail;
            this.Hide();
            // Primero muestra la ventana modal
            profe.ShowDialog();

            // Luego cierra la ventana actual
            this.Close();
        }
        #endregion

        private void ListadoAlumnos_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                
                try
                {
                    // Nombre del tema específico (ruta dentro del CHM)
                    string temaEspecifico = @"PantallaListaEstudiantetes.htm"; // Reemplaza con el tema correcto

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
