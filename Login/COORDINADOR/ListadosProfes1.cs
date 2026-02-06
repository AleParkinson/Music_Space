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

namespace Login.COORDINADOR
{
    public partial class ListadosProfes1 : Form,IObserver
    {
        #region ObserverMultidioma
        private ManejadorLenguaje _languageManager = new ManejadorLenguaje();

        public string direccionperfil { get; private set; }
        public string MensajeConfirmacion { get; private set; }
        public string titulomensaje { get; private set; }
        public string direccionperfil1 { get; private set; }
        public string mensajegrilla { get; private set; }
        public string mail { get; internal set; }
        public string rol { get; internal set; }
        public object idCurso { get; private set; }

        public string mensaje {  get; set; }
        public string mensaje2 { get; private set; }

        public ListadosProfes1(ManejadorLenguaje languageManager)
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
                this.BackgroundImage = Image.FromFile(@"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\listado prfes asignacion espanol.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;
                direccionperfil = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Pantalla mi perfil coordinador Espanol.png";
                MensajeConfirmacion = "Modificación exitosa. ¿Desea continuar modificando?";
                titulomensaje = "Confirmación de Cambio";
                direccionperfil1 = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Primera pantalla Coordinador Espanol.png";
                mensajegrilla = "Porfavor, seleccione un profesor para continuar";
                btnasignar.Text = "Asignar profesor";
                btndesasignar.Text = "Desasignar profesor";
                lblvolver.Text = "Volver Atrás";
                mensaje = "No hay profesores disponibles para asignar a este curso.";
                mensaje2 = "No hay profesores asignados a este curso.";
                info = "Información.";


                manual = "Manual Ayuda Music's Space ESP.pdf";
                ayuda = "¿Desea descargar el manual de ayuda?";
                descargar = "Descargar Manual de Ayuda";
                manual1 = "El manual de ayuda se ha descargado correctamente en: ";
                descarga = "Descarga Exitosa";
                manual2 = "El manual de ayuda no se encuentra en la carpeta especificada.";
                archivo = "Archivo no encontrado";
                manual3 = "Ocurrió un error al descargar el manual de ayuda: ";

                id = "Id";
                nombre = "Nombre";
                Apellido = "Apellido";
                helpProvider1.HelpNamespace = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Login\bin\Debug\Manual\ManualdeAyuda.chm";


            }
            else if (language == "en")
            {
                this.Text = "Music's Space";
                this.BackgroundImage = Image.FromFile(@"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Listado profes  Ingles.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;
                direccionperfil = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\PantallaCoordinador Ingles.png";
                MensajeConfirmacion = "Modification successful. Would you like to continue editing?";
                titulomensaje = "Change Confirmation";
                direccionperfil1 = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Primer pantalla ingles coordinador.png";
                mensajegrilla = "Please select a teacher to continue.";

                btnasignar.Text = "Assign Teacher";
                btndesasignar.Text = "Unassign Teacher";


                lblvolver.Text = "Go Back";
                mensaje = "There are no teachers available to assign to this course.";
                mensaje2 = "There are no teachers assigned to this course.";
                info = "Information.";
                manual = "Help Manual Music's Space EN.pdf";
                manual1 = "The help manual has been successfully downloaded to: ";
                descarga = "Download Successful";
                manual2 = "The help manual was not found in the specified folder.";
                archivo = "File Not Found";
                manual3 = "An error occurred while downloading the help manual: ";
                ayuda = "Would you like to download the help manual?";
                descargar = "Download Help Manual";


                id = "Id";
                nombre = "Name";
                Apellido = "Last Name";

                helpProvider1.HelpNamespace = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Login\bin\Debug\Manual\ManualAyudaEN.chm";

            }
        }

        private void Profesor1_FormClosing(object sender, FormClosingEventArgs e)
        {
            _languageManager.Detach(this); // Desuscribirse cuando el formulario se cierra
        }


        #endregion

        #region Declaraciones

        PatenteBL patente = new PatenteBL();
        CoordinadorBL coordinador = new CoordinadorBL();
        ProfesorBL profecito = new ProfesorBL();
        public int idcurso {  get; set; }
        public string info { get; private set; }
        public string manual { get; private set; }
        public string manual1 { get; private set; }
        public string descarga { get; private set; }
        public string manual2 { get; private set; }
        public string archivo { get; private set; }
        public string manual3 { get; private set; }
        public string id { get; private set; }
        public string nombre { get; private set; }

        private string Apellido;

        public string ayuda { get; private set; }
        public string descargar { get; private set; }




        #endregion

        #region ListadoProfes


        #endregion

        private void ListadosProfes1_Load(object sender, EventArgs e)
        {
            listProfeAsignado.Columns.Add(id, 0);
            listProfeAsignado.Columns.Add(nombre, 100);
            listProfeAsignado.Columns.Add(Apellido, 100);
            listProfeAsignado.FullRowSelect = true;
            listProfeAsignado.View = View.Details;
            listProfeNoAsinados.Columns.Add(id, 0);
            listProfeNoAsinados.Columns.Add(nombre, 150);
            listProfeNoAsinados.Columns.Add(Apellido, 150);
            listProfeNoAsinados.FullRowSelect= true;
            listProfeNoAsinados.View = View.Details;

            CargarProfesoresAsignados();
            CargarProfesoresNoAsignados();
            if (patente.ValidarPatente(rol, coordinador.ObtenerIdCoordinador(mail), 23) == 1) //patente de Desagsignar
            {
                btnasignar.Visible = true;
            }
            else
            {
                btnasignar.Visible = false;

            }
            CargarProfesoresNoAsignados();
            if (patente.ValidarPatente(rol, coordinador.ObtenerIdCoordinador(mail), 24 ) == 1) //patente de Asignar
            {
                btndesasignar.Visible = true;
            }
            else
            {
                btndesasignar.Visible = false;

            }

        }

        void CargarProfesoresAsignados()
        {
            List<BE.Profesor> profesoresAsignados = profecito.ListarProfe(idcurso); // Reemplaza con el ID del curso
            listProfeAsignado.Items.Clear();

            foreach (BE.Profesor profesor in profesoresAsignados)
            {
                ListViewItem item = new ListViewItem(profesor.Id.ToString()); // Agregar ID
                item.SubItems.Add(profesor.Nombre); // Agregar nombre
                item.SubItems.Add(profesor.apellido); // Agregar apellido
                listProfeAsignado.Items.Add(item); // Añadir al ListView
            }
            if (profesoresAsignados.Count == 0)
            {
                MessageBox.Show(mensaje2, info, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        void CargarProfesoresNoAsignados()
        {
            List<BE.Profesor> profesoresNoAsignados = profecito.ListarProfe();
            listProfeNoAsinados.Items.Clear();

            foreach (BE.Profesor profesor in profesoresNoAsignados)
            {
                ListViewItem item = new ListViewItem(profesor.Id.ToString()); // Agregar ID
                item.SubItems.Add(profesor.Nombre); // Agregar nombre
                item.SubItems.Add(profesor.apellido); // Agregar apellido
                listProfeNoAsinados.Items.Add(item); // Añadir al ListView
            }
            if (profesoresNoAsignados.Count == 0)
            {
                MessageBox.Show(mensaje, info, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        #region Asignar
        private void btnasignar_Click(object sender, EventArgs e)
        {
            int mcod = 0;
            if (listProfeNoAsinados.SelectedItems.Count > 0)
            {
                mcod = int.Parse(listProfeNoAsinados.SelectedItems[0].SubItems[0].Text);
                profecito.Asociar(mcod, idcurso);

                Bitacora b = new Bitacora();
                b.Criticidad = 3;
                b.Detalle = "Asignacion de Profesor a Curso";
                b.Responsable = mail;

                BitacoraBL.Guardar(b);
                CargarProfesoresAsignados();
                CargarProfesoresNoAsignados();
            }
            else
            {
                MessageBox.Show(mensajegrilla);
            }
        }
        #endregion
        #region Desasignar
        private void btndesasignar_Click(object sender, EventArgs e)
        {
            int mcod = 0;
            if (listProfeAsignado.SelectedItems.Count > 0)
            {
                mcod = int.Parse(listProfeAsignado.SelectedItems[0].SubItems[0].Text);
                profecito.Desasociar(mcod, idcurso);
                CargarProfesoresAsignados();
                CargarProfesoresNoAsignados();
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
            COORDINADOR1 es = new COORDINADOR1(_languageManager);
            es.mail = mail;
            es.rol = rol;
            this.Hide();
            es.Show();

            this.Close();
        }
        #endregion

        private void listProfeAsignado_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ListadosProfes1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                try
                {
                    
                    // Nombre del tema específico (ruta dentro del CHM)

                    string temaEspecifico = @"PantallaAsignacionProfesores.htm"; // Reemplaza con el tema correcto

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
