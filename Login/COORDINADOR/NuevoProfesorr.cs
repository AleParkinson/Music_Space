using BE;
using BL;
using Login.COORDINADOR;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using System.IO;

namespace Login.PROFESOR
{
    public partial class NuevoProfesorr : Form,IObserver
    {
        #region Declaraciones
        SeguridadSistemaBL s = new SeguridadSistemaBL();
        UsuarioBL usuario = new UsuarioBL();
        ProfesorBL pro = new ProfesorBL();
        PatenteBL patente = new PatenteBL(); 
        CoordinadorBL coordinador = new CoordinadorBL();
        public string rol {  get; set; }
        public string mail { get; set; }
        public int Modificacion { get; set; }
        public string nombre { get; set; }
        public string apellido { get; set; }
        public DateTime fecha { get; set; }
        public string correo { get; set; }
        public string dire { get; set; }
        public string dni { get; set; }
        public string especialidad { get; set; }
        public string mensaje { get; set; }
        public string manual { get; private set; }
        public string manual1 { get; private set; }
        public string descarga { get; private set; }
        public string manual2 { get; private set; }
        public string archivo { get; private set; }
        public string manual3 { get; private set; }
        public string ayuda { get; private set; }
        public string descargar { get; private set; }
        public int idprofesor { get; set; }
        #endregion
        #region ObserverMultiIdioma


        private ManejadorLenguaje _languageManager;

        public NuevoProfesorr(ManejadorLenguaje languageManager)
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
                lblname.Text = "Nombre";
                lblsurname.Text = "Apellido";
                lbldate.Text = "Fecha de nacimiento";
                lblemail.Text = "Correo electrónico";
                lbladdress.Text = "Dirección";
                lbldni.Text = "DNI";
                lblpass.Text = "Contraseña";
                btnconfirmar.Text = "Confirmar";
                groupBox1.Text = "Nuevo Usuario";
                txtfecha1.Format = DateTimePickerFormat.Long;
                lblEspecialidad.Text = "Especialidad";

                // Asegurar que el `DateTimePicker` use la cultura española
                txtfecha1.CustomFormat = "dddd, dd MMMM yyyy";

                mensaje = "Este mail ya se encuentra registrado en el sistema";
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
                lblname.Text = "Name";
                lblsurname.Text = "Surname";
                lbldate.Text = "Date of birth";
                lblemail.Text = "Email";
                lbladdress.Text = "Address";
                lbldni.Text = "DNI";
                lblpass.Text = "Password";
                btnconfirmar.Text = "Confirm";
                groupBox1.Text = "New User";
                lblEspecialidad.Text = "Specialty";
                mensaje = "This email is already registered in the system";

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
        #region BotonConfirmarRegistro


        public void AgregarProfesor(BE.Profesor e)
        {
            pro.NewProfe(e);
            Bitacora b = new Bitacora();

            b.Criticidad = 2;
            b.Detalle = "Calculo Digitos Verificadores";
            b.Responsable = mail;
            BitacoraBL.Guardar(b);

            b.Criticidad = 3;
            b.Detalle = "ALta de Usuario";
            b.Responsable = mail;
            BitacoraBL.Guardar(b);
        }
        #endregion

        private void NuevoProfesorr_Load(object sender, EventArgs e)
        {
            if (Modificacion == 1)
            {
                txtnombre.Text = nombre;
                txtapellido.Text = apellido;
                txtfecha1.Value = fecha;
                txtcorreo.Text = correo;
                txtdire.Text = dire;
                txtdni.Text = dni;
                txtespecialidad.Text = especialidad;
                txtcontra.Visible = false;
                lblpass.Visible = false;

            }

        }
        public static int CalcularEdad(DateTime fechaNac)
        {
            DateTime fechaActual = DateTime.Now;
            int edad = fechaActual.Year - fechaNac.Year;

            // Verificar si la fecha de nacimiento aún no ha ocurrido este año
            if (fechaActual < fechaNac.AddYears(edad))
            {
                edad--;
            }

            return edad;
        }

        #region Confirmar

        private void btnconfirmar_Click(object sender, EventArgs e)
        {
            if (Modificacion == 0)
            {
                if (UsuarioBL.IdentificarUsuario(txtcorreo.Text) == 2)
                {
                    byte[] key = Encoding.UTF8.GetBytes("EstaEsUnaClaveSegura!");

                    byte[] ivcorreo = new byte[16];
                    string correo = s.Cifrado(txtcorreo.Text, key, ivcorreo).ToString();
                    byte[] ivnombre = new byte[16];

                    byte[] ivapellido = new byte[16];

                    BE.Profesor usuario = new BE.Profesor();
                    usuario.Id = pro.ProximoId();
                    usuario.Nombre = s.Cifrado(txtnombre.Text, key, ivnombre).ToString();
                    usuario.apellido = s.Cifrado(txtapellido.Text, key, ivapellido).ToString();
                    usuario.FechaNac = DateTime.Parse(txtfecha1.Text);
                    usuario.correo = correo;
                    usuario.Direccion = txtdire.Text;
                    usuario.Dni = txtdni.Text;
                    usuario.Contrasena = s.Hashing(txtcontra.Text);
                    usuario.FechadeContratacion = DateTime.Now;
                    usuario.especialidad = txtespecialidad.Text;

                    usuario.edad = CalcularEdad(DateTime.Parse(txtfecha1.Text));

                    AgregarProfesor(usuario);
                    COORDINADOR1 c = new COORDINADOR1(_languageManager);
                    c.mail = mail;
                    c.rol = rol;

                    this.Hide();
                    c.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show(mensaje);
                }
            }
            else
            {
                byte[] key = Encoding.UTF8.GetBytes("EstaEsUnaClaveSegura!");

                byte[] ivcorreo = new byte[16];
                string correo = s.Cifrado(txtcorreo.Text, key, ivcorreo).ToString();
                byte[] ivnombre = new byte[16];

                byte[] ivapellido = new byte[16];

                BE.Profesor usuario = new BE.Profesor();
                usuario.Id = idprofesor;
                usuario.Nombre = s.Cifrado(txtnombre.Text, key, ivnombre).ToString();
                usuario.apellido = s.Cifrado(txtapellido.Text, key, ivapellido).ToString();
                usuario.FechaNac = DateTime.Parse(txtfecha1.Text);
                usuario.correo = correo;
                usuario.Direccion = txtdire.Text;
                usuario.Dni = txtdni.Text;
                usuario.especialidad = txtespecialidad.Text;

                usuario.edad = CalcularEdad(DateTime.Parse(txtfecha1.Text));

                Confirmar(usuario);
                COORDINADOR1 c = new COORDINADOR1(_languageManager);
                c.mail = mail;
                c.rol = rol;

                this.Hide();
                c.Show();
                this.Close();
            }
        }
        #endregion


        public void Confirmar(BE.Profesor p)
        {
           pro.Modificar(p);
            Bitacora b = new Bitacora();

            b.Criticidad = 2;
            b.Detalle = "Calculo Digitos Verificadores";
            b.Responsable = mail;
            BitacoraBL.Guardar(b);

            b.Criticidad = 3;
            b.Detalle = "Alta de Usuario";
            b.Responsable = mail;
            BitacoraBL.Guardar(b);

        }

        private void NuevoProfesorr_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {

                try
                {
                    // Nombre del tema específico (ruta dentro del CHM)
                    string temaEspecifico = @"PantallaNuevoProfesor.htm"; // Reemplaza con el tema correcto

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
