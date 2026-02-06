using BE;
using BL;
using Login.PROFESOR;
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

namespace Login.Profesor1
{
    public partial class GestionEvaluacionescurso : Form, IObserver
    {
        #region ObserverMultidioma
        private ManejadorLenguaje _languageManager = new ManejadorLenguaje();

        public GestionEvaluacionescurso(ManejadorLenguaje languageManager)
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
                btnAnadir.Text = " Añadir";

                btnmodificar.Text = "Modificar";
                mensajegrilla = "Porfavor, seleccione un curso para continuar";
                lblvolver.Text = "Volver Atras";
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


            }
            else if (language == "en")
            {
                this.Text = "Music's Space";
                this.BackgroundImage = Image.FromFile(@"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Evaluaciones INgles.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;
                btnAnadir.Text = "Add";
                mensajegrilla = "Please select a course to continue.";
                btnmodificar.Text = "Edit";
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
            }
        }

        private void Profesor1_FormClosing(object sender, FormClosingEventArgs e)
        {
            _languageManager.Detach(this); // Desuscribirse cuando el formulario se cierra
        }


        #endregion
        #region Declaraciones
        public int idcurso { get; set; }
        public string rol { get; set; }
        public int idprofe { get; set; }
        public string mail { get; set; }
        public int idestudiante { get; set; }
        public string mensajegrilla { get; set; }
        public string nombre { get; private set; }
        public string tipo { get; private set; }
        public string fecha { get; private set; }
        public string nota { get; private set; }
        public string manual { get; private set; }
        public string manual1 { get; private set; }
        public string descarga { get; private set; }
        public string manual2 { get; private set; }
        public string archivo { get; private set; }
        public string manual3 { get; private set; }
        public string ayuda { get; private set; }
        public string descargar { get; private set; }

        EstudianteBL est = new EstudianteBL();
        ProfesorBL profesor = new ProfesorBL();
        PatenteBL patente = new PatenteBL();
        #endregion
        #region Load
        private void GestionEvaluacionescurso_Load(object sender, EventArgs e)
        {
            grdeval.Columns.Add("idEvaluacion", "idEvaluacion");
            grdeval.Columns["idEvaluacion"].Visible = false;
            grdeval.Columns.Add("nombre", nombre);
            grdeval.Columns.Add("tipo", tipo);
            grdeval.Columns.Add("fecha", fecha);
            grdeval.Columns.Add("nota", nota);
            grdeval.Columns["nota"].Visible = false;
            grdeval.RowHeadersVisible = false;
            grdeval.AllowUserToAddRows = false;
            grdeval.AllowUserToDeleteRows = false;
            grdeval.EditMode = DataGridViewEditMode.EditProgrammatically;
            grdeval.MultiSelect = false;
            grdeval.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grdeval.ReadOnly = true;
 
            grdeval.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            grdeval.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grdeval.ReadOnly = true;

            grdeval.AllowUserToResizeColumns = false;
            grdeval.AllowUserToResizeRows = false;


            if (patente.ValidarPatente(rol, profesor.ObtenerIdProfesor(mail), 18) == 1)
            {
                btnmodificar.Visible = true;
            }
            else
            {
                btnmodificar.Visible = false;
            }

            if (patente.ValidarPatente(rol, profesor.ObtenerIdProfesor(mail), 19) == 1)
            {
                btnAnadir.Visible = true;
            }
            else
            {
                btnAnadir.Visible = false;
            }

            Actualizar();
        }

        #endregion

        #region Grilla Evaluaciones
        public void Actualizar()
        {
            grdeval.Rows.Clear(); // Limpiar todas las filas antes de agregar nuevas
            foreach (Evaluacion m in EvaluacionBL.ListarEval(idcurso))
            {
                grdeval.Rows.Add(m.Id, m.nombre, m.tipo, m.fecha);
            }
        }
        #endregion

        #region Anadir
        private void btnAnadir_Click(object sender, EventArgs e)
        {
            NuevaEvaluacion m = new NuevaEvaluacion(_languageManager);
            m.idCurso = idcurso;
            m.Modificacion = 0;
            m.mail = mail;
            m.ShowDialog();
            Actualizar();
        }
        #endregion

        private void btnmodificar_Click(object sender, EventArgs e)
        {
            int mId = 0; //idevaluacion
            if (grdeval.SelectedRows.Count > 0)
            {
                mId = int.Parse(grdeval.SelectedRows[0].Cells[0].Value.ToString());

                this.Hide();
                NuevaEvaluacion m = new NuevaEvaluacion(_languageManager);
                m.idCurso = idcurso;
                m.Modificacion = 1;
                m.ideval = mId;
                m.mail = mail;
                m.nombre = grdeval.SelectedRows[0].Cells[1].Value.ToString();
                m.tipo = grdeval.SelectedRows[0].Cells[2].Value.ToString();
                m.fecha = DateTime.Parse(grdeval.SelectedRows[0].Cells[3].Value.ToString());
                Actualizar();
                this.Close();
                m.ShowDialog();
            }
            else
            {
                MessageBox.Show(mensajegrilla);
            }
        }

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

        private void GestionEvaluacionescurso_KeyDown(object sender, KeyEventArgs e) 
        { 
                   
            if (e.KeyCode == Keys.F1)
            {
                try
                {
                    // Nombre del tema específico (ruta dentro del CHM)
                    string temaEspecifico = @"PantallaGestionarEvaluaciones.htm"; // Reemplaza con el tema correcto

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


