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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using System.IO;

namespace Login.COORDINADOR
{
    public partial class NuevoContenido : Form,IObserver

    {
        #region Declaraciones
        SeguridadSistemaBL s = new SeguridadSistemaBL();
        UsuarioBL usuario = new UsuarioBL();
        ProfesorBL pro = new ProfesorBL();
        PatenteBL patente = new PatenteBL();
        CoordinadorBL coordinador = new CoordinadorBL();
        public string rol { get; set; }
        public string mail { get; set; }
        public int Modificacion { get; set; }
        public string nombre { get; set; }

        public string descripcion {  get; set; }
        public int idtema {  get; set; }
        public int idcurso {  get; set; }
        public int idcoordinador { get; internal set; }
        public int idmaterial { get; internal set; }
        public string manual { get; private set; }
        public string manual1 { get; private set; }
        public string descarga { get; private set; }
        public string manual2 { get; private set; }
        public string archivo { get; private set; }
        public string manual3 { get; private set; }
        public string ayuda { get; private set; }
        public string descargar { get; private set; }

        #endregion
        #region ObserverMultiIdioma


        private ManejadorLenguaje _languageManager;

        public NuevoContenido(ManejadorLenguaje languageManager)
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

                lblnombre.Text = "Nombre";
                btnconfirmar.Text = "Confirmar";
                lbldes.Text = "Descripción";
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
                btnconfirmar.Text = "Confirm";
                lbldes.Text = "Description";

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

        private void Registrar_FormClosing(object sender, FormClosingEventArgs e)
        {
            _languageManager.Detach(this);
        }


        #endregion

        private void NuevoContenido_Load(object sender, EventArgs e)
        {
            if (Modificacion == 1)
            {
                txtname.Text = nombre;
                txtdes.Text = descripcion;
 
            }
        }

        private void btnconfirmar_Click(object sender, EventArgs e)
        {
            if (Modificacion == 1)
            {
                Tema ma = new Tema();
                ma.Nombre = txtname.Text;
                ma.Descripcion = txtdes.Text;
                ma.IdTema = idtema;
                ma.idcurso = idcurso;

                TemaBL.Modificar(ma);
                Bitacora b = new Bitacora();
                b.Criticidad = 3;
                b.Detalle = "Modificación Tema";
                b.Responsable = mail;

                BitacoraBL.Guardar(b);

                ContenidoCurso c = new ContenidoCurso(_languageManager);
                c.mail = mail;
                c.rol = rol;
                c.idcurso = idcurso;

                this.Hide();
                c.Show();
                this.Close();


            }
            else
            {
                Tema ma = new Tema();
                ma.Nombre = txtname.Text;
                ma.Descripcion = txtdes.Text;
                ma.IdTema = TemaBL.ProximoId();
                ma.idcurso = idcurso;

                TemaBL.New(ma);
                Bitacora b = new Bitacora();
                b.Criticidad = 3;
                b.Detalle = "Alta Tema";
                b.Responsable = mail;

                BitacoraBL.Guardar(b);

                ContenidoCurso c = new ContenidoCurso(_languageManager);
                c.mail = mail;
                c.rol = rol;
                c.idcurso = idcurso;

                this.Hide();
                c.Show();
                this.Close();

                //m.Modificar(ma);
                //this.Close();

            }
        }

        private void NuevoContenido_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                try
                {
                    // Nombre del tema específico (ruta dentro del CHM)
                    string temaEspecifico = @"PantallaContenidoCurso1.htm"; // Reemplaza con el tema correcto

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
