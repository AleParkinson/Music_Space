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

namespace Login
{
    public partial class PagoCurso : Form,IObserver
    {
        #region ObserverMultiIdioma
        private ManejadorLenguaje _languageManager;

        public PagoCurso(ManejadorLenguaje languageManager)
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
                label1.Text = "Método de pago";
                lblmontoapagar.Text = "Monto a pagar";
                label2.Text = "Curso";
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
                label1.Text = "Payment method";
                lblmontoapagar.Text = "Amount to pay";
                label2.Text = "Course";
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

        private void PagoCurso_FormClosing(object sender, FormClosingEventArgs e)
        {
            _languageManager.Detach(this);
        }


        #endregion

        #region Declaraciones
        PagoBL pago = new PagoBL();
        public int idEstudiante { get; set; }
        public int IdCurso {  get; set; }
        public float precio { get; set; }
        public string mail { get; set; }
        public string manual { get; private set; }
        public string ayuda { get; private set; }
        public string descargar { get; private set; }
        public string manual1 { get; private set; }
        public string descarga { get; private set; }
        public string manual2 { get; private set; }
        public string archivo { get; private set; }
        public string manual3 { get; private set; }

        Pago pa = new Pago();

        #endregion

        #region Confirmar Pago
        private void btnConfirmarPago_Click(object sender, EventArgs e)
        {

            
            pa.idEstudiante = idEstudiante;
            pa.idCurso = IdCurso;
            pa.monto = precio;
            pa.fecha = DateTime.Now;
            if (cmbmetodo.SelectedItem != null)
            {
                pa.metodo = cmbmetodo.SelectedItem.ToString();
            }


            pago.AltaPago(pa);
            Bitacora b = new Bitacora();
            b.Criticidad = 3;
            b.Detalle = "Alta Pago";
            b.Responsable = mail;

            BitacoraBL.Guardar(b);

            this.Close();
        }
        #endregion

        private void PagoCurso_Load(object sender, EventArgs e)
        {
            txtcurso.Enabled = false;
            txtmonto.Enabled = false;
            txtcurso.Text = IdCurso.ToString();
            txtmonto.Text = precio.ToString();
        }

        private void PagoCurso_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                // Nombre del tema específico (ruta dentro del CHM)
                string temaEspecifico = @"PantallaPagodeCurso.htm"; // Reemplaza con el tema correcto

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
