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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.IO;

namespace Login
{
    public partial class EstudianteInscribirCurso : Form, IObserver
    {
        #region ObserverMultidioma

        private ManejadorLenguaje _languageManager;


        public EstudianteInscribirCurso(ManejadorLenguaje languageManager)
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
                gbinscripcion.Text = "Inscripción";
                lbldias.Text = "Dias";
                label1.Text = "Horarios";
                btnmaterial.Text = "Ver Material Necesario";
                btninscripcion.Text = "Confirmar Inscripción";
                mensajito = "Debe seleccionar un día";
                mensajito1 = "Debe seleccionar un horario";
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
                gbinscripcion.Text = "Enrollment";
                lbldias.Text = "Days";
                label1.Text = "Schedules";
                btnmaterial.Text = "View Required Materials";
                btninscripcion.Text = "Confirm Enrollment";
                mensajito = "You must select a day";
                mensajito1 = "You must select a schedule";
                manual = "Help Manual Music's Space EN.pdf";

                manual1 = "The help manual has been successfully downloaded to: ";
                descarga = "Download Successful";
                manual2 = "The help manual was not found in the specified folder.";
                archivo = "File Not Found";
                manual3 = "An error occurred while downloading the help manual: ";
                helpProvider1.HelpNamespace = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Login\bin\Debug\Manual\ManualAyudaEN.chm";

                ayuda = "Would you like to download the help manual?";
                descargar = "Download Help Manual";
            }
        }

        private void EstudianteInscribirCurso_FormClosing(object sender, FormClosingEventArgs e)
        {
            _languageManager.Detach(this); // Desuscribirse cuando el formulario se cierra
        }


        #endregion
        #region Declaraciones
        public int idCurso { get; set; }  
        public string horarioinicio { get; set; }
        public string horariofin { get; set; }
        public string dias { get; set; }
        public string mail {  get; set; }

        public DateTime fecha { get; set; }

        public string DiaCursada {  get; set; } 
        public string mensajito1 { get; set; }
        public string manual { get; private set; }
        public string ayuda { get; private set; }
        public string descargar { get; private set; }
        public string manual1 { get; private set; }
        public string descarga { get; private set; }
        public string manual2 { get; private set; }
        public string archivo { get; private set; }
        public string manual3 { get; private set; }
        public string rol {  get; set; }

        EstudianteBL es = new EstudianteBL();
        CursoBL curso = new CursoBL();
        PatenteBL patente = new PatenteBL();
        public string mensajito {  get; set; }
        #endregion
        #region load
        private void EstudianteInscribirCurso_Load(object sender, EventArgs e)
        {
            #region Dias Disponibles
            if (!string.IsNullOrEmpty(dias))
            {
                // Dividir los días por coma
                string[] diasArray = dias.Split(',');

                // Agregar los días al CheckedListBox
                foreach (string dias in diasArray)
                {
                    cmbdias.Items.Add(dias.Trim()); // Trim() para eliminar espacios adicionales
                }
            }
            #endregion
            if (patente.ValidarPatente(rol, es.ObtenerIdEstudiante(mail), 8) == 1)
            {
                btnmaterial.Visible = true;
            }
            else
            {
                btnmaterial.Visible = false;
            }

        }
        #endregion
        #region Cambios en el comboBoxDias
        private void cmbdias_SelectedIndexChanged(object sender, EventArgs e)
        {

            #region Horarios Disponibles

            cmbhorarios.Items.Clear();
            cmbhorarios.Items.Add((horarioinicio.Replace(":00:00", "hs")) + "-" + (horariofin.Replace(":00:00", "hs")));
            #endregion
        }
        #endregion
        #region BotonConfirmar
        private void btninscripcion_Click(object sender, EventArgs e)
        {
            if (cmbdias.SelectedIndex != -1) 
            {
                if (cmbhorarios.SelectedIndex != -1)
                {
                    fecha = DateTime.Now;
                    DiaCursada = cmbdias.Text;

                    if (es.ConsultarEstudiante(es.ObtenerIdEstudiante(mail), idCurso) == 0)
                    {
                        ConfirmarInscripcion(es.ObtenerIdEstudiante(mail), idCurso, fecha, DiaCursada);
                        curso.ActualizarCupo(idCurso);
                        Bitacora b = new Bitacora();
                        b.Criticidad = 2;
                        b.Detalle = "Alta Estudiante Curso";
                        b.Responsable = mail;

                        BitacoraBL.Guardar(b);
                        b.Criticidad = 2;
                        b.Detalle = "Actualización Cupo Curso";
                        b.Responsable = mail;

                        BitacoraBL.Guardar(b);
                    }
                    this.Close();

                    ESTUDIANTE1 est = new ESTUDIANTE1(_languageManager);
                    est.MAIL = mail;
                    est.rol = rol;
                    est.Show();
                }
                else
                {
                    MessageBox.Show(mensajito1);
                }
            }
            else
            {
                MessageBox.Show(mensajito);
            }
            
        }
        #endregion
        #region metodoconfirmar
        public void ConfirmarInscripcion(int idEstudiante, int idCurso,DateTime fecha, string Dia) 
        { 
            es.ConfirmarInscripcion(idEstudiante, idCurso,fecha, Dia);
        }
        #endregion
        #region BotonMaterial
        private void btnmaterial_Click(object sender, EventArgs e)
        {
            this.Hide();
            Material1 me = new Material1(_languageManager);
            me.id = idCurso;
            me.mail = mail;
            me.rol = rol;
            me.dias = dias;
            me.horarioinicio = horarioinicio;
            me.horariofin = horariofin;
            me.Show(); 
            this.Close();
        }
        #endregion

        private void EstudianteInscribirCurso_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                try
                {
                    // Nombre del tema específico (ruta dentro del CHM)
                    string temaEspecifico = @"PantallaInscripcionCurso.htm"; // Reemplaza con el tema correcto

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
