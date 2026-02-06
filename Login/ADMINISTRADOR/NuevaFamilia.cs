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

namespace Login.ADMINISTRADOR
{
    public partial class NuevaFamilia : Form,IObserver
    {
        #region ObserverMultidioma
        private ManejadorLenguaje _languageManager = new ManejadorLenguaje();

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.Style &= ~0x10000; // 0x10000 es WS_MAXIMIZEBOX, elimina el botón de maximizar
                return cp;
            }
        }
        public NuevaFamilia(ManejadorLenguaje languageManager)
        {
            InitializeComponent();

            _languageManager = languageManager;
            _languageManager.Attach(this); // Suscribirse al LanguageManager

            UpdateLanguage(_languageManager.Language);
            this.KeyPreview =true;
            this.MaximizeBox = false;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
        }

        public void UpdateLanguage(string language)
        {
            if (language == "es")
            {
                this.Text = "Music's Space";
                lblnombre.Text = "Nombre";
                lblrol.Text = "Rol";
                btnconfirmar.Text = "Confirmar";

                manual = "Manual Ayuda Music's Space ESP.pdf";
                ayuda = "¿Desea descargar el manual de ayuda?";
                descargar = "Descargar Manual de Ayuda";
                manual1 = "El manual de ayuda se ha descargado correctamente en: ";
                descarga = "Descarga Exitosa";
                manual2 = "El manual de ayuda no se encuentra en la carpeta especificada.";
                archivo = "Archivo no encontrado";
                manual3 = "Ocurrió un error al descargar el manual de ayuda: ";

                flia = "No se puede crear la familia porque ya existe una con el mismo nombre.";
                adver = "Advertencia";
            }
            else if (language == "en")
            {
                this.Text = "Music's Space";
                lblnombre.Text = "Name";
                lblrol.Text = "Role";
                btnconfirmar.Text = "Confirm";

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
        public int idCurso { get; set; }
        public int Modificacion { get; set; }
        public string nombre { get; set; }
        public string tipo { get; set; }
        public DateTime fecha { get; set; }
        public int ideval { get; set; }
        public string mail { get; set; }
        public string rol {  get; set; }
        public string manual { get; private set; }
        public string manual1 { get; private set; }
        public string descarga { get; private set; }
        public string manual2 { get; private set; }
        public string archivo { get; private set; }
        public string manual3 { get; private set; }
        public string ayuda { get; private set; }
        public string descargar { get; private set; }
        public string flia { get; private set; }
        public string adver { get; private set; }

        private Dictionary<string, int> _diccionarioPatentes;
        FamiliaBL me = new FamiliaBL();
        private List<Patente> _patentesDisponibles;

        #endregion
        private void NuevaFamilia_Load(object sender, EventArgs e)
        {
            comboBoxRoles.Items.Add("Estudiante");
            comboBoxRoles.Items.Add("Profesor");
            comboBoxRoles.Items.Add("Coordinador");
            comboBoxRoles.Items.Add("Administrador");

            _patentesDisponibles = new List<Patente>();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private List<int> ObtenerPatentesSeleccionadas()
        {
            List<int> idsPatentesSeleccionadas = new List<int>();

            // Recorrer los elementos seleccionados del CheckedListBox
            foreach (string patenteNombre in checkedListBoxPatentes.CheckedItems)
            {
                // Obtener el ID de la patente correspondiente al nombre del diccionario
                if (_diccionarioPatentes.TryGetValue(patenteNombre, out int patenteId))
                {
                    idsPatentesSeleccionadas.Add(patenteId);
                }
            }

            return idsPatentesSeleccionadas;
        }

        private void comboBoxRoles_SelectedIndexChanged(object sender, EventArgs e)
        {
            string rolSeleccionado = comboBoxRoles.SelectedItem.ToString();

            // Obtener todas las patentes
            List<Patente> patentesDisponibles = PatenteBL.Obtener(rolSeleccionado);

            // Filtrar patentes según el rol seleccionado
            var patentesFiltradas = patentesDisponibles.Where(p => p.Rol.Contains(rolSeleccionado)).ToList();
            _diccionarioPatentes = new Dictionary<string, int>();
            // Limpiar el CheckedListBox
            checkedListBoxPatentes.Items.Clear();

            // Llenar el CheckedListBox con las patentes filtradas
            foreach (var patente in patentesFiltradas)
            {
                checkedListBoxPatentes.Items.Add(patente.Nombre);
                _diccionarioPatentes[patente.Nombre] = patente.Id;
            }
            Bitacora b = new Bitacora();
            b.Criticidad = 2;
            b.Detalle = "Desencriptación de datos de Patente";
            b.Responsable = mail;
            BitacoraBL.Guardar(b);
        }

        private void btnconfirmar_Click_1(object sender, EventArgs e)
        {
            Familia ma = new Familia();
            ma.id = FamiliaBL.ProximoId();
            ma.mail = mail;
            ma.nombre = txtname.Text;
            ma.tipo = comboBoxRoles.SelectedItem.ToString();

            if (me.CrearFamilia(ma, ObtenerPatentesSeleccionadas() )== 1)
            {
                MessageBox.Show( flia, adver,
    MessageBoxButtons.OK,
    MessageBoxIcon.Warning
);

                GESTIONFamilias lala = new GESTIONFamilias(_languageManager);
                lala.rol = rol;
                lala.mail = mail;
                this.Hide();
                lala.Show();
                this.Close();

                return;
            }
            Bitacora b = new Bitacora();
            b.Criticidad = 2;
            b.Detalle = "Creacion de familia";
            b.Responsable = mail;

            BitacoraBL.Guardar(b);
      
            b.Criticidad = 2;
            b.Detalle = "Encriptacion Tabla Familia";
            b.Responsable = mail;

            BitacoraBL.Guardar(b);
  
            b.Criticidad = 3;
            b.Detalle = "Alta de familia";
            b.Responsable = mail;

            BitacoraBL.Guardar(b);
            b.Criticidad = 2;
            b.Detalle = "Calculo Digitos Verificadores";
            b.Responsable = mail;

            BitacoraBL.Guardar(b);

            BitacoraBL.Guardar(b);
            b.Criticidad = 2;
            b.Detalle = "Asociación de Familia con patente";
            b.Responsable = mail;

            BitacoraBL.Guardar(b);


            GESTIONFamilias d = new GESTIONFamilias(_languageManager);
            d.rol = rol;
            d.mail = mail;
            this.Hide();
            d.Show();
           this.Close();

        }

        private void checkedListBoxPatentes_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void NuevaFamilia_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                try
                {
                    // Nombre del tema específico (ruta dentro del CHM)
                    string temaEspecifico = @"PantallaCrearFamilia.htm"; // Reemplaza con el tema correcto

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
