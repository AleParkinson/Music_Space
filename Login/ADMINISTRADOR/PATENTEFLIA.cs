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
    public partial class PATENTEFLIA : Form, IObserver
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
        public string nombreSeleccionado { get;set; }

        public PATENTEFLIA(ManejadorLenguaje languageManager)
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
                this.BackgroundImage = Image.FromFile(@"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Listado patente espanol.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;
                MensajeConfirmacion = "Modificación exitosa. ¿Desea continuar modificando?";
                titulomensaje = "Confirmación de Cambio";
                mensajegrilla = "Porfavor, seleccione una patente para continuar";
                btnasignar.Text = "Asignar patente";
                btndesasignar.Text = "Quitar patente";
                lblvolver.Text = "Volver Atrás";

                mensaje = $"La patente ";
                mensaje2 = $" no se puede quitar porque no está asignada a ninguna otra familia o usuario.";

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
                this.BackgroundImage = Image.FromFile(@"C:\Users\User\Desktop\CAMPO\TPFINAL\Imagenes\Listado patente  Ingles.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;
                MensajeConfirmacion = "Modification successful. Would you like to continue editing?";
                titulomensaje = "Change Confirmation";
                mensajegrilla = "Please select a permission to continue.";

                btnasignar.Text = "Assign Permission";
                btndesasignar.Text = "Unassign Permission";


                lblvolver.Text = "Go Back";

                helpProvider1.HelpNamespace = @"C:\Users\User\Desktop\CAMPO\TPFINAL\Login\bin\Debug\Manual\ManualAyudaEN.chm";



                mensaje = $"The permission ";
                mensaje2 = " cannot be removed because it is not assigned to any other family or user.";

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



        #endregion

        #region Declaraciones

        PatenteBL patente = new PatenteBL();
        CoordinadorBL coordinador = new CoordinadorBL();
        ProfesorBL profecito = new ProfesorBL();
        public int idFamilia { get; set; }
        public string tipo { get; internal set; }
        public string mensaje { get; private set; }
        public string mensaje2 { get; private set; }
        public string manual { get; private set; }
        public string manual1 { get; private set; }
        public string descarga { get; private set; }
        public string manual2 { get; private set; }
        public string archivo { get; private set; }
        public string manual3 { get; private set; }
        public string ayuda { get; private set; }
        public string descargar { get; private set; }

        List <Patente> patentesDisponibles = new List <Patente>();
        List<Patente> patentesAsignadas = new List <Patente>();
        private Dictionary<string, int> _patentesAsignadasDict = new Dictionary<string, int>();
        private Dictionary<string, int> _patentesDisponiblesDict = new Dictionary<string, int>();

        AdministradorBL adm = new AdministradorBL();


        #endregion

        private void btndesasignar_Click(object sender, EventArgs e)
        {
            if (listboxPatentesAsignadas.SelectedItem != null)
            {
                    string nombreSeleccionado = listboxPatentesAsignadas.SelectedItem.ToString();

                    int idPatente = _patentesAsignadasDict[nombreSeleccionado];

                    // Verificar si se puede quitar la patente
                    bool puedeEliminar = PatenteBL.VerificarPatenteSinAsignar(idPatente, idFamilia);
                    if (!puedeEliminar)
                    {
                    MessageBox.Show(mensaje+nombreSeleccionado+mensaje2);
                    return;
                    }

                    // Desasociar la patente de la familia
                    PatenteBL.DesasociarPatenteDeFamilia(idFamilia, idPatente);

                    // Registrar en la bitácora
                    Bitacora b = new Bitacora();
                    b.Criticidad = 2;
                    b.Detalle = "Calculo Digitos Verificadores";
                    b.Responsable = mail;

                    BitacoraBL.Guardar(b);

                    b.Criticidad = 2;
                    b.Detalle = "Desasignar patente a familia";
                    b.Responsable = mail;

                    BitacoraBL.Guardar(b);

                    // Actualizar las listas
                    CargarPatentes();
                
            }
            else
            {
                MessageBox.Show(mensajegrilla);
            }
        }


        private void PATENTEFLIA_Load(object sender, EventArgs e)
        {
            CargarPatentes();

            if (patente.ValidarPatente(rol, adm.ObtenerIdAdministrador(mail), 44) >= 1)
            {
                btnasignar.Visible = true;
            }
            else
            {
                btnasignar.Visible = false;
            }
            if (patente.ValidarPatente(rol, adm.ObtenerIdAdministrador(mail), 43) >= 1)
            {
                btndesasignar.Visible = true;
            }
            else
            {
                btndesasignar.Visible = false;
            }

        }
        private void CargarPatentes()
        {
            listboxPatentesAsignadas.Items.Clear();
            listBoxPatentesDisponibles.Items.Clear();
            _patentesAsignadasDict.Clear();
            _patentesDisponiblesDict.Clear();

            // Obtener las patentes asignadas
            List<Patente> patentesAsignadas = PatenteBL.ListarPatenteAsignadas(idFamilia, tipo);
            Bitacora b = new Bitacora();
            b.Criticidad = 2;
            b.Detalle = "Desencriptación de datos de Patente";
            b.Responsable = mail;
            BitacoraBL.Guardar(b);

            foreach (Patente patente in patentesAsignadas)
            {
                listboxPatentesAsignadas.Items.Add(patente.Nombre);
                _patentesAsignadasDict[patente.Nombre] = patente.Id;
            }

            // Obtener las patentes disponibles
            List<Patente> patentesDisponibles = PatenteBL.ListarPatenteDisponibles(idFamilia, tipo);
            b.Criticidad = 2;
            b.Detalle = "Desencriptación de datos de Patente";
            b.Responsable = mail;
            BitacoraBL.Guardar(b);
            foreach (Patente patente in patentesDisponibles)
            {
                listBoxPatentesDisponibles.Items.Add(patente.Nombre);
                _patentesDisponiblesDict[patente.Nombre] = patente.Id;
            }
        }


        private void btnasignar_Click(object sender, EventArgs e)
        {
            if (listBoxPatentesDisponibles.SelectedItem != null)
            {
                string nombreSeleccionado = listBoxPatentesDisponibles.SelectedItem.ToString();

                int idPatente = _patentesDisponiblesDict[nombreSeleccionado];
                PatenteBL.AsociarPatenteAFamilia(idFamilia, idPatente);

                Bitacora b = new Bitacora();
                b.Criticidad = 2;
                b.Detalle = "Calculo Digitos Verificadores";
                b.Responsable = mail;

                BitacoraBL.Guardar(b);

                BitacoraBL.Guardar(b);
                b.Criticidad = 2;
                b.Detalle = "Asociación de Familia con patente";
                b.Responsable = mail;

                BitacoraBL.Guardar(b);

                // Actualizar las listas
                CargarPatentes();
            }
            else
            {
                MessageBox.Show(mensajegrilla);
            }
        }

        private void lblvolver_Click(object sender, EventArgs e)
        {
            GESTIONFamilias f = new GESTIONFamilias(_languageManager);
            f.rol = rol;
            f.mail = mail;
            this.Hide();
            f.Show();
            this.Close();
        }

        private void PATENTEFLIA_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                try
                {
                    // Nombre del tema específico (ruta dentro del CHM)
                    string temaEspecifico = @"PantallaAsignarPatenteFamilia.htm"; // Reemplaza con el tema correcto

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
