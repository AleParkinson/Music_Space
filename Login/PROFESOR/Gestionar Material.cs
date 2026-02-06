using BE;
using BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Login
{
    public partial class Gestionar_Material : Form, IObserver
    {
        #region ObserverMultidioma
        private ManejadorLenguaje _languageManager = new ManejadorLenguaje();

        public Gestionar_Material(ManejadorLenguaje languageManager)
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
                btn_agregar.Text = "Agregar";
                btn_eliminar.Text = "Eliminar";
                btn_modificar.Text = "Modificar";
                mensajegrilla = "Porfavor, seleccione un curso para continuar";
                mensaje = "El material fue eliminado exitosamente.";
                mensajeeliminar = "Confirmación";
                nombre = "Nombre";
                descripcion = "Descripción";
                tipo = "Tipo";
                cant = "Cantidad";

                manual = "Manual Ayuda Music's Space ESP.pdf";
                ayuda = "¿Desea descargar el manual de ayuda?";
                descargar = "Descargar Manual de Ayuda";
                manual1 = "El manual de ayuda se ha descargado correctamente en: ";
                descarga = "Descarga Exitosa";
                manual2 = "El manual de ayuda no se encuentra en la carpeta especificada.";
                archivo = "Archivo no encontrado";
                helpProvider1.HelpNamespace = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Login\bin\Debug\Manual\ManualdeAyuda.chm";

                manual3 = "Ocurrió un error al descargar el manual de ayuda: ";
            }
            else if (language == "en")
            {
                this.Text = "Music's Space";
                this.BackgroundImage = Image.FromFile(@"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Material Ingles.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;
                btn_agregar.Text = "Add";
                btn_eliminar.Text = "Delete";
                btn_modificar.Text = "Modify";
                mensajegrilla = "Please select a course to continue.";
                mensaje = "The material was successfully deleted.";
                mensajeeliminar = "Confirmation";
                nombre = "Name";
                descripcion = "Description";
                tipo = "Type";
                cant = "Quantity";
                helpProvider1.HelpNamespace = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Login\bin\Debug\Manual\ManualAyudaEN.chm";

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
        public string mail { get; set; }
        public string mensaje {  get; set; }
        public string mensajeeliminar {  get; set; }
        public string nombre { get; private set; }
        public string descripcion { get; private set; }
        public string tipo { get; private set; }
        public string cant { get; private set; }
        public string manual { get; private set; }
        public string ayuda { get; private set; }
        public string descargar { get; private set; }
        public string manual1 { get; private set; }
        public string descarga { get; private set; }
        public string manual2 { get; private set; }
        public string archivo { get; private set; }
        public string manual3 { get; private set; }
        public string rol { get; set; }
        public int id { get; set; }
        PatenteBL patente = new PatenteBL();
        ProfesorBL profesor = new ProfesorBL();
        CursoBL CursoBL = new CursoBL();
        public string direccionperfil { get; set; }
        public string MensajeConfirmacion { get; set; }
        public string titulomensaje { get; set; }
        public string direccionperfil1 { get; set; }
        public int idmaterial {  get; set; }
        MaterialBL m = new MaterialBL();
        public string mensajegrilla {  get; set; }
        #endregion
        #region Load
        private void Gestionar_Material_Load(object sender, EventArgs e)
        {
            grdcursos.Columns.Add("IdMaterial", "IdMaterial");
            grdcursos.Columns["IdMaterial"].Visible = false;
            grdcursos.Columns.Add("nombreMaterial", nombre);
            grdcursos.Columns.Add("tipoMaterial", tipo);
            grdcursos.Columns.Add("descripcionMaterial", descripcion);
            grdcursos.Columns.Add("cantidadMaterial", cant);


            grdcursos.RowHeadersVisible = false;
            grdcursos.AllowUserToAddRows = false;
            grdcursos.AllowUserToDeleteRows = false;
            grdcursos.EditMode = DataGridViewEditMode.EditProgrammatically;
            grdcursos.MultiSelect = false;
            grdcursos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;


            Actualizar();


            #region ValidarPatentes
            if (patente.ValidarPatente(rol, profesor.ObtenerIdProfesor(mail), 14) == 1)
            {
                btn_agregar.Visible =true;
            }
            else
            {
                btn_agregar.Visible = false;
            }
            if (patente.ValidarPatente(rol, profesor.ObtenerIdProfesor(mail), 13) == 1)
            {
               btn_modificar.Visible = true;
            }
            else
            {
                btn_modificar.Visible = false;
            }
            if (patente.ValidarPatente(rol, profesor.ObtenerIdProfesor(mail), 15) == 1)
            {
                btn_eliminar.Visible = true;
            }
            else
            {
                btn_eliminar.Visible = false;
            }
            #endregion
        }
        #endregion
        #region GrillaMaterial

        public void Actualizar()
        {
            grdcursos.Rows.Clear();
            foreach (Material ma in m.ListarMaterial(id))
            {
                grdcursos.Rows.Add(ma.id,ma.nombre, ma.tipo, ma.descripcion, ma.cantidad);

            }

        }
        #endregion

        #region boton Agregar
        private void btn_agregar_Click(object sender, EventArgs e)
        {
            NuevoMaterial m = new NuevoMaterial(_languageManager);
            m.idCurso = id;
            m.mail = mail;
            m.Modificacion = 0;
            m.ShowDialog();
            Actualizar();
        }
        #endregion

        #region Eliminar
        private void btn_eliminar_Click(object sender, EventArgs e)
        {
            if (grdcursos.SelectedRows.Count > 0)
            {
                idmaterial = int.Parse(grdcursos.SelectedRows[0].Cells[0].Value.ToString());

                m.Eliminar(idmaterial);
                Bitacora b = new Bitacora();
                b.Criticidad = 3;
                b.Detalle = "Baja de Material";
                b.Responsable = mail;

                BitacoraBL.Guardar(b);
                MessageBox.Show(mensaje, mensajeeliminar, MessageBoxButtons.OK, MessageBoxIcon.Information);

                Actualizar();
            }
            else
            {
                MessageBox.Show(mensajegrilla);
            }
        }
        #endregion
        #region Modificar
        private void btn_modificar_Click(object sender, EventArgs e)
        {
            int mId = 0;
            if (grdcursos.SelectedRows.Count > 0)
            {
                mId = int.Parse(grdcursos.SelectedRows[0].Cells[0].Value.ToString());

                NuevoMaterial m = new NuevoMaterial(_languageManager);
                m.idCurso = id;
                m.Modificacion = 1;
                m.idmaterial = mId;
                m.mail = mail;

                m.nombre = grdcursos.SelectedRows[0].Cells[1].Value.ToString();
                m.tipo = grdcursos.SelectedRows[0].Cells[2].Value.ToString();
                m.descripcion = grdcursos.SelectedRows[0].Cells[3].Value.ToString();
                m.cantidad = grdcursos.SelectedRows[0].Cells[4].Value.ToString();
                m.ShowDialog();
                Actualizar();
            }
            else
            {
                MessageBox.Show(mensajegrilla);
            }
        }
        #endregion

        #region volveratras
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
        #endregion

        private void Gestionar_Material_KeyDown(object sender, KeyEventArgs e)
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
