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
    public partial class contenido : Form,IObserver
    {
        #region ObserverMultidioma
        private ManejadorLenguaje _languageManager = new ManejadorLenguaje();

        public contenido(ManejadorLenguaje languageManager)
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
                this.BackgroundImage = Image.FromFile(@"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Contenido Espanol.png");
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
                helpProvider1.HelpNamespace = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Login\bin\Debug\Manual\ManualdeAyuda.chm";

            }
            else if (language == "en")
            {
                this.Text = "Music's Space";
                this.BackgroundImage = Image.FromFile(@"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Contenido Ingles.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;
                manual = "Help Manual Music's Space EN.pdf";

                manual1 = "The help manual has been successfully downloaded to: ";
                descarga = "Download Successful";
                manual2 = "The help manual was not found in the specified folder.";
                archivo = "File Not Found";
                manual3 = "An error occurred while downloading the help manual: ";

                ayuda = "Would you like to download the help manual?";
                descargar = "Download Help Manual";
                nombre = "Name";
                descripcion = "Description";
                helpProvider1.HelpNamespace = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Login\bin\Debug\Manual\ManualAyudaEN.chm";

            }
        }

        private void LogIn_FormClosing(object sender, FormClosingEventArgs e)
        {
            _languageManager.Detach(this); // Desuscribirse cuando el formulario se cierra
        }


        #endregion
        #region Declaraciones
        public int idcurso {  get; set; }
        public string mail { get; set; }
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
        public string descripcion { get; private set; }

        CursoBL curso = new CursoBL();
        #endregion
        private void contenido_Load(object sender, EventArgs e)
        {
            grdcontenido.Columns.Add("nombre", nombre);
            grdcontenido.Columns.Add("descripcion", descripcion);
            grdcontenido.ReadOnly = true;
            grdcontenido.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grdcontenido.MultiSelect = false;
            grdcontenido.AllowUserToAddRows = false;
            grdcontenido.CellBorderStyle = DataGridViewCellBorderStyle.Single;

            grdcontenido.ColumnHeadersDefaultCellStyle.BackColor = Color.LightBlue;
            grdcontenido.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grdcontenido.DefaultCellStyle.BackColor = Color.Beige;
            grdcontenido.DefaultCellStyle.SelectionBackColor = Color.LightGray;
            grdcontenido.DefaultCellStyle.SelectionForeColor = Color.Black;
            //int height = grdcontenido.ColumnHeadersHeight;

            //foreach (DataGridViewRow row in grdcontenido.Rows)
            //{
            //    height += row.Height;
            //}

            //// Establece una altura mínima para que no sea demasiado pequeña
            //int alturaMinima = 150;
            //grdcontenido.Height = Math.Max(height + grdcontenido.Margin.Vertical, alturaMinima);
            VerContenidoCurso(idcurso);

        }
        public void VerContenidoCurso(int idcurso)
        {
            grdcontenido.Rows.Clear();
            foreach (Tema ma in curso.VerContenidoCurso(idcurso))
            {
                grdcontenido.Rows.Add(ma.Nombre,  ma.Descripcion);

            }
        }

        private void lblvolver_Click(object sender, EventArgs e)
        {
            ESTUDIANTE1 es = new ESTUDIANTE1(_languageManager);
            es.MAIL = mail;
            es.rol = rol;
            es.Show();

            this.Close();
        }

        private void contenido_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                try
                {
                    // Nombre del tema específico (ruta dentro del CHM)
                    string temaEspecifico = @"PantallaContenidoCurso.htm"; // Reemplaza con el tema correcto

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
