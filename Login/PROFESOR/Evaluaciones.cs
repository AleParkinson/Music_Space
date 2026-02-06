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
    public partial class Evaluaciones : Form, IObserver
    {
        #region ObserverMultidioma
        private ManejadorLenguaje _languageManager = new ManejadorLenguaje();

        public Evaluaciones(ManejadorLenguaje languageManager)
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
                this.BackgroundImage = Image.FromFile(@"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Evaluaciones Espanol.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;
                btnCalificarAlumno.Text = "Calificar";
                btncargar.Text = "Cargar Nota";
                mensajegrilla = "Porfavor, seleccione una evaluación";
                mensaje = "Por favor ingrese un valor válido para la nota.";
                lblvolver.Text = "Volver Atrás";
                nombre = "Nombre";
                tipo = "Tipo";
                fecha = "Fecha";
                nota = "Nota";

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
                this.BackgroundImage = Image.FromFile(@"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Evaluaciones INgles.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;
                btnCalificarAlumno.Text = "Grade";
                btncargar.Text = "Load Grade";
                mensajegrilla = "Please select an evaluation";
                mensaje = "Please enter a valid grade.";
                lblvolver.Text = "Go Back"; 
                nombre = "Name";
                tipo = "Type";
                fecha = "Date";
                nota = "Grade";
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
        public string cargar {  get; set; }
        public int idcurso { get; set; }
        public string rol { get; set; }
        public int idprofe { get; set; }
        public string mail { get; set; }
        public int idestudiante {  get; set; }
        public string mensajegrilla { get; private set; }
        public string mensaje { get; private set; }
        public string nombre { get; private set; }
        public string tipo { get; private set; }
        public string fecha { get; private set; }
        public string nota { get; private set; }
        public string manual { get; private set; }
        public string ayuda { get; private set; }
        public string descargar { get; private set; }
        public string manual1 { get; private set; }
        public string descarga { get; private set; }
        public string manual2 { get; private set; }
        public string archivo { get; private set; }
        public string manual3 { get; private set; }

        EstudianteBL est = new EstudianteBL();
        ProfesorBL profesor = new ProfesorBL();
        PatenteBL patente = new PatenteBL();
        EvaluacionBL evaluacion = new EvaluacionBL();
        SeguridadSistemaBL s = new SeguridadSistemaBL();
        #endregion
        #region Load
        private void Evaluaciones_Load(object sender, EventArgs e)
        {
            grdeval.Columns.Add("idEvaluacion", "idEvaluacion");
            grdeval.Columns["idEvaluacion"].Visible = false;
            grdeval.Columns.Add("nombre", nombre);
            grdeval.Columns.Add("tipo", tipo);
            grdeval.Columns.Add("fecha", fecha);
            grdeval.Columns.Add("nota", nota);
            grdeval.RowHeadersVisible = false;
            grdeval.AllowUserToAddRows = false;
            grdeval.AllowUserToDeleteRows = false;
            grdeval.EditMode = DataGridViewEditMode.EditProgrammatically;
            grdeval.MultiSelect = false;
            grdeval.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grdeval.ReadOnly = true;
            grdeval.AllowUserToResizeColumns = false;
            grdeval.AllowUserToResizeRows = false;

            grdeval.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            grdeval.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grdeval.ReadOnly = true;

            grdeval.AllowUserToResizeColumns = false;
            grdeval.AllowUserToResizeRows = false;


            if (patente.ValidarPatente(rol, profesor.ObtenerIdProfesor(mail), 18) == 1)
            {
                btnCalificarAlumno.Visible = true;
            }
            else
            {
                btnCalificarAlumno.Visible = false;
            }

            Actualizar();
            btncargar.Visible = false;
            txtnota.Visible = false;
        }

        #endregion
        #region boton CalificarAlumno

        private void btnCalificarAlumno_Click(object sender, EventArgs e)
        {
            btncargar.Visible=true;
            txtnota.Visible=true;


        }

        #endregion

        #region Grilla Evaluaciones
        public void Actualizar()
        {
            grdeval.Rows.Clear(); // Limpiar todas las filas antes de agregar nuevas
            foreach (Evaluacion m in EvaluacionBL.ListarEval(idcurso,idestudiante))
            {
                grdeval.Rows.Add(m.Id, m.nombre, m.tipo, m.fecha,m.nota);
            }
        }
        #endregion

        #region CargarNota
        private void btncargar_Click(object sender, EventArgs e)
        {
            int mId = 0;
            if (grdeval.SelectedRows.Count > 0)
            {

                mId = int.Parse(grdeval.SelectedRows[0].Cells[0].Value.ToString());
                if (int.TryParse(txtnota.Text, out int nota) && nota >= 1 && nota <= 10)
                {
                    evaluacion.AsignarNota(mId, txtnota.Text, s);
                    Bitacora b = new Bitacora();
                    b.Criticidad = 3;
                    b.Detalle = "Actualización de nota en Tabla Evaluación";
                    b.Responsable = mail;

                    BitacoraBL.Guardar(b);
             
                    btncargar.Visible = false;
                    txtnota.Visible = false;
                    Actualizar();
                    txtnota.Clear();
                }
                else
                {
                    MessageBox.Show(mensaje);
                }
            }
            else
            {
                MessageBox.Show(mensajegrilla);
            }

      }
        #endregion

        private void lblvolver_Click(object sender, EventArgs e)
        {
            ListadoAlumnos es = new ListadoAlumnos(_languageManager);
            es.idcurso = idcurso;
            es.rol = rol;
            es.mail = mail;
            this.Hide();

            es.ShowDialog();

            this.Close();
        }

        private void Evaluaciones_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                try
                {
                    // Nombre del tema específico (ruta dentro del CHM)
                    string temaEspecifico = @"PantallaEvaluaciones.htm"; // Reemplaza con el tema correcto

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
