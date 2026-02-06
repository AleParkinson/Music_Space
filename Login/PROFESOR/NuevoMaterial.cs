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
    public partial class NuevoMaterial : Form,IObserver
    {
        #region ObserverMultidioma
        private ManejadorLenguaje _languageManager = new ManejadorLenguaje();

        public NuevoMaterial(ManejadorLenguaje languageManager)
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
                lbldes.Text = "Descripción";
                lbltipo.Text = "Tipo";
                lblcant.Text = "Cantidad";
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
                lbldes.Text = "Description";
                lbltipo.Text = "Type";
                lblcant.Text = "Quantity";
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
        public int idCurso {  get; set; }
        public int idmaterial {  get; set; }
        public int Modificacion { get; set; }
        public string nombre {  get; set; }
        public string tipo { get; set; }
        public string descripcion {  get; set; }
        public string cantidad { get; set; }

        public string mail { get; set; }
        public string manual { get; private set; }
        public string manual1 { get; private set; }
        public string descarga { get; private set; }
        public string manual2 { get; private set; }
        public string archivo { get; private set; }
        public string manual3 { get; private set; }
        public string ayuda { get; private set; }
        public string descargar { get; private set; }

        MaterialBL m = new MaterialBL();
        #endregion
        private void NuevoMaterial_Load(object sender, EventArgs e)
        {
            if (Modificacion == 1)
            {
                txtname.Text= nombre;
                txtdes.Text= descripcion;
                txttipo.Text= tipo;
                txtcant.Text= cantidad;
            }
        }

        private void btnconfirmar_Click(object sender, EventArgs e)
        {
            if (Modificacion == 1) 
            {
                Material ma = new Material();
                ma.id = idmaterial;
                ma.nombre = txtname.Text;
                ma.tipo = txttipo.Text;
                ma.descripcion = txtdes.Text;
                ma.cantidad = int.Parse(txtcant.Text);
                ma.Idcurso = idCurso;

                m.Modificar(ma);
                Bitacora b = new Bitacora();
                b.Criticidad = 3;
                b.Detalle = "Modificación de Material";
                b.Responsable = mail;

                BitacoraBL.Guardar(b);
                this.Close();


            }
            else
            {
                Material ma = new Material();
                ma.id = m.ProximoId();
                ma.nombre = txtname.Text;
                ma.tipo = txttipo.Text;
                ma.descripcion = txtdes.Text;
                ma.cantidad = int.Parse(txtcant.Text);
                ma.Idcurso = idCurso;

                m.New(ma);
                Bitacora b = new Bitacora();
                b.Criticidad = 3;
                b.Detalle = "Alta de Material";
                b.Responsable = mail;

                BitacoraBL.Guardar(b);

                this.Close();

            }
        }

        private void NuevoMaterial_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                try
                {
                    // Nombre del tema específico (ruta dentro del CHM)
                    string temaEspecifico = @"PantallaMaterialCurso.htm"; // Reemplaza con el tema correcto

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
