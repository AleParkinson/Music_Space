using BE;
using BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Login
{
    public partial class Material1 : Form, IObserver
    {
        #region ObserverMultidioma
        private ManejadorLenguaje _languageManager = new ManejadorLenguaje();

        public Material1(ManejadorLenguaje languageManager)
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
                this.BackgroundImage = Image.FromFile(@"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Material.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;
                manual = "Manual Ayuda Music's Space ESP.pdf";
                ayuda = "¿Desea descargar el manual de ayuda?";
                descargar = "Descargar Manual de Ayuda";
                manual1 = "El manual de ayuda se ha descargado correctamente en: ";
                descarga = "Descarga Exitosa";
                manual2 = "El manual de ayuda no se encuentra en la carpeta especificada.";
                archivo = "Archivo no encontrado";
                manual3 = "Ocurrió un error al descargar el manual de ayuda: ";

                nombre = "Nombre";
                descripcion = "Descripción";
                tipo = "Tipo";
                cantidad = "Cantidad";
                helpProvider1.HelpNamespace = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Login\bin\Debug\Manual\ManualdeAyuda.chm";

            }
            else if (language == "en")
            {
                this.Text = "Music's Space";
                this.BackgroundImage = Image.FromFile(@"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Material Ingles.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;

                manual = "Help Manual Music's Space EN.pdf";
                manual1 = "The help manual has been successfully downloaded to: ";
                descarga = "Download Successful";
                manual2 = "The help manual was not found in the specified folder.";
                archivo = "File Not Found";
                manual3 = "An error occurred while downloading the help manual: ";
                ayuda = "Would you like to download the help manual?";
                descargar = "Download Help Manual";
                helpProvider1.HelpNamespace = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Login\bin\Debug\Manual\ManualAyudaEN.chm";

                nombre = "Name";
                descripcion = "Description";
                tipo = "Type";
                cantidad = "Quantity";

            }
        }

        private void LogIn_FormClosing(object sender, FormClosingEventArgs e)
        {
            _languageManager.Detach(this); // Desuscribirse cuando el formulario se cierra
        }


        #endregion        
        public int id {  get; set; }
        public string mail {  get; set; }
        public string rol {  get; set; }
        public string manual { get; private set; }
        public string ayuda { get; private set; }
        public string descargar { get; private set; }
        public string manual1 { get; private set; }
        public string descarga { get; private set; }
        public string manual2 { get; private set; }
        public string archivo { get; private set; }
        public string manual3 { get; private set; }
        public string nombre { get; private set; }
        public string tipo { get; private set; }
        public string descripcion { get; private set; }
        public string cantidad { get; private set; }
        public string horarioinicio { get; internal set; }
        public string horariofin { get; internal set; }
        public string dias { get; internal set; }

        MaterialBL m = new MaterialBL();
        private void Material_Load(object sender, EventArgs e)
        {
            grdcursos.Columns.Add("nombreMaterial", nombre);
            grdcursos.Columns.Add("tipoMaterial", tipo);
            grdcursos.Columns.Add("descripcionMaterial", descripcion);
            grdcursos.Columns.Add("cantidadMaterial", cantidad);


            grdcursos.RowHeadersVisible = false;
            grdcursos.AllowUserToAddRows = false;
            grdcursos.AllowUserToDeleteRows = false;
            grdcursos.EditMode = DataGridViewEditMode.EditProgrammatically;
            grdcursos.MultiSelect = false;
            grdcursos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Actualizar();
        }
        #region GrillaCursos

        public void Actualizar()
        {
            grdcursos.Rows.Clear();
            foreach (Material ma in m.ListarMaterial(id))
            {
                grdcursos.Rows.Add(ma.nombre, ma.tipo, ma.descripcion, ma.cantidad);

            }

        }
        #endregion

        private void lblatras_Click(object sender, EventArgs e)
        {
            this.Hide();

            EstudianteInscribirCurso es = new EstudianteInscribirCurso(_languageManager);
            es.mail = mail;
            es.idCurso = id;
            es.rol = rol;
            es.dias = dias;
            es.horarioinicio = horarioinicio;
            es.horariofin = horariofin;
            es.ShowDialog();
           
            this.Close();
        }

        private void Material1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                try
                {
                    // Nombre del tema específico (ruta dentro del CHM)
                    string temaEspecifico = @"PantallaMaterial.htm"; // Reemplaza con el tema correcto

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
