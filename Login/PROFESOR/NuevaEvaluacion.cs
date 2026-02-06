using BE;
using BL;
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

namespace Login.PROFESOR
{
    public partial class NuevaEvaluacion : Form,IObserver
    {
        #region ObserverMultidioma
        private ManejadorLenguaje _languageManager = new ManejadorLenguaje();

        public NuevaEvaluacion(ManejadorLenguaje languageManager)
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
                lblnombre.Text = "Nombre";
                lbldes.Text = "Fecha";
                lbltipo.Text = "Tipo";
                btnconfirmar.Text = "Confirmar";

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
                lblnombre.Text = "Name";
                lbldes.Text = "Date";
                lbltipo.Text = "Type";
                btnconfirmar.Text = "Confirm";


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
        public int idCurso { get; set; }
        public int Modificacion { get; set; }
        public string nombre { get; set; }
        public string tipo { get; set; }
        public DateTime fecha { get; set; }
        public int ideval {  get; set; }
        public string mail { get; set; }
        public string manual { get; private set; }
        public string manual1 { get; private set; }
        public string descarga { get; private set; }
        public string manual2 { get; private set; }
        public string archivo { get; private set; }
        public string manual3 { get; private set; }
        public string ayuda { get; private set; }
        public string descargar { get; private set; }

        ProfesorBL profesor = new ProfesorBL();
        EvaluacionBL m = new EvaluacionBL();
        #endregion

        private void btnconfirmar_Click(object sender, EventArgs e)
        {
            if (Modificacion == 1)
            {
                Evaluacion ma = new Evaluacion();
                ma.Id = ideval;
                ma.IdCurso =idCurso;
                ma.nombre = txtname.Text;
                ma.tipo = txttipo.Text;
                ma.fecha = txtfecha1.Value;

                GestionEvaluacionescurso es = new GestionEvaluacionescurso(_languageManager);
                es.idcurso = idCurso;
                es.ShowDialog();

                m.EditarEval(ma);
                this.Close();


            }
            else
            {
                Evaluacion ma = new Evaluacion();
                ma.Id = ideval;
                ma.IdCurso = idCurso;
                ma.nombre = txtname.Text;
                ma.tipo = txttipo.Text;
                ma.fecha = txtfecha1.Value;
                ma.IdCurso = idCurso;
                ma.IdProfesor = profesor.ObtenerIdProfesor(mail);
                EvaluacionBL b = new EvaluacionBL();
                b.correo= mail;
                m.agregarEvaluacion(ma);
                GestionEvaluacionescurso es = new GestionEvaluacionescurso(_languageManager);
                es.idcurso = idCurso;
                es.ShowDialog();
                this.Close();

            }
        }

        private void NuevaEvaluacion_Load(object sender, EventArgs e)
        {
            if (Modificacion == 1)
            {
                txtname.Text = nombre;
                
                txttipo.Text = tipo;

                txtfecha1.Value = fecha; // Asignar el valor al DateTimePicker
               
            }
        }

        private void NuevaEvaluacion_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                DialogResult dialogResult = MessageBox.Show(ayuda, descargar, MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dialogResult == DialogResult.Yes)
                {
                    try
                    {
                        // Ruta del archivo local
                        string archivoOrigen = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, manual);

                        // Ruta de destino en la carpeta Descargas del usuario
                        string carpetaDescargas = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + "\\Downloads";
                        string archivoDestino = Path.Combine(carpetaDescargas, manual);

                        // Copiar el archivo
                        if (File.Exists(archivoOrigen))
                        {
                            File.Copy(archivoOrigen, archivoDestino, true);
                            MessageBox.Show(manual + archivoDestino, descarga, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show(manual1, archivo, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(manual3 + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
    }

