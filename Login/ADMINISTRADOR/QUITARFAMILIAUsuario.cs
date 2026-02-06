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

namespace Login.ADMINISTRADOR
{
    public partial class QUITARFAMILIAUsuario : Form,IObserver
    {
        #region ObserverMultidioma
        private ManejadorLenguaje _languageManager = new ManejadorLenguaje();

        public QUITARFAMILIAUsuario(ManejadorLenguaje languageManager)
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
                this.BackgroundImage = Image.FromFile(@"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\ADM ASIGFLIUSER ESPANOL.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;
                id = "Id";
                nombre = "Nombre";
                apellido = "Apellido";
                direccion = "Dirección";
                mail = "Correo";
                fechanac = "Fecha de Nacimiento";
                dni = "DNI";
                mensajegrilla = "Por favor, seleccione un usuario para continuar";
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
                this.BackgroundImage = Image.FromFile(@"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\ADM ASIGFLIUSER ingles.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;
                id = "ID";
                nombre = "Name";
                apellido = "Last Name";
                direccion = "Address";
                mail = "Email";
                fechanac = "Date of Birth";
                dni = "National ID";
                mensajegrilla = "Please select a user to continue";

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

        public string nombre { get; set; }
        public string tipo { get; set; }

        public int idfamilia { get; set; }
        public string mail { get; set; }
        public string rol { get; set; }
        public string id { get; private set; }
        public string apellido { get; private set; }
        public string dni { get; private set; }
        public string mensajegrilla { get; private set; }
        public string direccion { get; private set; }
        public string fechanac { get; private set; }
        public string manual { get; private set; }
        public string manual1 { get; private set; }
        public string descarga { get; private set; }
        public string manual2 { get; private set; }
        public string archivo { get; private set; }
        public string manual3 { get; private set; }
        public string ayuda { get; private set; }
        public string descargar { get; private set; }

        FamiliaBL me = new FamiliaBL();
        

        #endregion

        #region Confirmar
        private void btnconfirmar_Click(object sender, EventArgs e)
        {
            if (grdusers.SelectedRows.Count > 0)
            {
                int idusuario = int.Parse(grdusers.SelectedRows[0].Cells[0].Value.ToString());
   

                    FamiliaBL.Desasociar(idusuario, idfamilia, tipo);
                    Bitacora b = new Bitacora();
                    b.Criticidad = 2;
                    b.Detalle = "Calculo Digitos Verificadores";
                    b.Responsable = mail;
                    BitacoraBL.Guardar(b);
                    b.Criticidad = 2;
                    b.Detalle = "Desasignar familia a usuario";
                    b.Responsable = mail;
                    BitacoraBL.Guardar(b);

                    ADMINISTRADOR1 f = new ADMINISTRADOR1(_languageManager);
                    f.rol = rol;
                    f.mail = mail;
                    this.Hide();
                    f.Show();
                    this.Close();

            }
            else
            {
                MessageBox.Show(mensajegrilla);
            }
        }
        #endregion

        #region Volver
        private void lblvolver_Click(object sender, EventArgs e)
        {
            GESTIONFamilias d = new GESTIONFamilias(_languageManager);
            d.rol = rol;
            d.mail = mail;
            this.Hide();
            d.Show();
            this.Close();
        }
        #endregion

        #region load
        private void QUITARFAMILIAUsuario_Load(object sender, EventArgs e)
        {
            grdusers.Columns.Add("idUsuario", id);
            grdusers.Columns.Add("Nombre", nombre);
            grdusers.Columns.Add("Apellido", apellido);
            grdusers.Columns.Add("Dni", dni);
            grdusers.Columns.Add("Direccion", direccion);
            grdusers.Columns.Add("FechaNac", fechanac);

            grdusers.RowHeadersVisible = false;
            grdusers.AllowUserToAddRows = false;
            grdusers.AllowUserToDeleteRows = false;
            grdusers.EditMode = DataGridViewEditMode.EditProgrammatically;
            grdusers.MultiSelect = false;
            grdusers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            grdusers.ReadOnly = true;
            grdusers.AllowUserToResizeColumns = false;
            grdusers.AllowUserToResizeRows = false;
            List<Usuario> usuarios = UsuarioBL.ListarUsuario(tipo, idfamilia);

            grdusers.Rows.Clear();
            foreach (Usuario usuario in usuarios)
            {
                grdusers.Rows.Add(usuario.idUsuario, usuario.Nombre, usuario.apellido, usuario.Dni, usuario.Direccion, usuario.FechaNac);
            }
            Bitacora bitacora = new Bitacora();
            bitacora.Criticidad = 2;
            bitacora.Detalle = "Desencriptación de datos de Usuario";
            bitacora.Responsable = mail;
            BitacoraBL.Guardar(bitacora);
        }
        #endregion

        private void QUITARFAMILIAUsuario_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                try
                {
                    // Nombre del tema específico (ruta dentro del CHM)
                    string temaEspecifico = @"PantallaDesasignarFamiliaUsuario.htm"; // Reemplaza con el tema correcto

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
