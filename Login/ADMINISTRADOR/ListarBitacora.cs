using BE;
using BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using iTextSharp.text;
using iTextSharp.text.pdf;


namespace Login.ADMINISTRADOR
{
    public partial class ListarBitacora : Form,IObserver
    {
        #region ObserverMultidioma
        private ManejadorLenguaje _languageManager = new ManejadorLenguaje();

        public ListarBitacora(ManejadorLenguaje languageManager)
        {
            InitializeComponent();

            _languageManager = languageManager;
            _languageManager.Attach(this); // Suscribirse al LanguageManager

            UpdateLanguage(_languageManager.Language);
            this.KeyPreview=true;
        }

        public void UpdateLanguage(string language)
        {
            if (language == "es")
            {
                this.Text = "Music's Space";
                criticidad = "Criticidad";
                detalle = "Detalle";
                responsable = "Responsable";
                fechas = "Fecha";
                lblvolver.Text = "Volver Atrás";
                fecha.Text = "Fecha";
                label1.Text = "Criticidad";
                label2.Text = "Detalle";
                label3.Text = "Responsable";
                btnAplicarFiltros.Text = "Aplicar Filtros";
                btnLimpiarFiltros.Text = "Limpiar Filtros";
                btnVerReportes.Text = "Ver Reportes";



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
                fechas = "Date";
                criticidad = "Severity";
                detalle = "Detail";
                responsable = "Responsible";
                lblvolver.Text = "Go Back";
                fecha.Text = "Date";
                label1.Text = "Criticality";
                label2.Text = "Detail";
                label3.Text = "Responsible";
                btnAplicarFiltros.Text = "Apply Filters";
                btnLimpiarFiltros.Text = "Clear Filters";
                btnVerReportes.Text = "View Reports";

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

        public string mail { get; set; }
        public string rol { get; set; }
        public string fechas { get; private set; }
        public string criticidad { get; private set; }
        public string detalle { get; private set; }
        public string responsable { get; private set; }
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

        private void lblvolver_Click(object sender, EventArgs e)
        {
            ADMINISTRADOR1 f = new ADMINISTRADOR1(_languageManager);
            f.rol = rol;
            f.mail = mail;
            this.Hide();
            f.Show();
            this.Close();
        }
        private void CargarBitacora()
        {
            List<Bitacora> bitacora = BitacoraBL.Listar();

            grdBitacora.Rows.Clear();
            foreach (Bitacora registro in bitacora)
            {
                grdBitacora.Rows.Add(registro.IdBitacora, registro.Criticidad, registro.Detalle, registro.Responsable,registro.FechaRegistro);
            }
        }

        private void ListarBitacora_Load(object sender, EventArgs e)
        {
            grdBitacora.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grdBitacora.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grdBitacora.MultiSelect = false;
            grdBitacora.ReadOnly = true;
            grdBitacora.AllowUserToAddRows = false;
            grdBitacora.AllowUserToDeleteRows = false;
            foreach (DataGridViewColumn column in grdBitacora.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.Automatic;
            }

            grdBitacora.Columns.Clear();
            grdBitacora.Columns.Add("idBitacora", "ID");
            grdBitacora.Columns.Add("criticidad", criticidad);
            grdBitacora.Columns.Add("detalle", detalle);
            grdBitacora.Columns.Add("responsable", responsable);
            grdBitacora.Columns.Add("fecha", fechas);
            CargarBitacora();
            comboBoxCriticidad.Items.AddRange(new object[] { "1", "2", "3" });
            grdBitacora.ColumnHeaderMouseClick += grdBitacora_ColumnHeaderMouseClick;

            Bitacora b = new Bitacora();
            b.Criticidad = 2;
            b.Responsable = mail;
            b.Detalle = "Listar Bitacora";

            BitacoraBL.Guardar(b);
            b.Criticidad = 2;
            b.Responsable = mail;
            b.Detalle = "Desencriptación Bitacora";
            BitacoraBL.Guardar(b);

        }

        private void btnLimpiarFiltros_Click(object sender, EventArgs e)
        {
            // Limpiar todos los controles de filtro
            txtDetalle.Text = string.Empty;
            txtResponsable.Text = string.Empty;
            comboBoxCriticidad.SelectedIndex = -1; // Deseleccionar criticidad
            dtpFecha.Value = DateTime.Today; // Restablecer fecha al valor predeterminado

            // Recargar todos los registros de la bitácora
            CargarBitacora();
        }


        private void btnAplicarFiltros_Click(object sender, EventArgs e)
        {
            // Supongamos que tienes controles txtDetalle, txtResponsable, dtpFecha y comboBoxCriticidad
            string detalleFiltro = txtDetalle.Text.Trim();
            string responsableFiltro = txtResponsable.Text.Trim();
            string criticidadFiltro = comboBoxCriticidad.SelectedItem?.ToString();
            DateTime? fechaFiltro = dtpFecha.Value;

            // Obtener la lista completa de bitácora
            var bitacora = BitacoraBL.Listar();

            // Filtrar la lista según los valores ingresados por el usuario

            // Filtrar por Detalle
            if (!string.IsNullOrEmpty(detalleFiltro))
            {
                bitacora = bitacora.Where(b => b.Detalle != null && b.Detalle.ToLower().Contains(detalleFiltro.ToLower())).ToList();
            }

            // Filtrar por Responsable
            if (!string.IsNullOrEmpty(responsableFiltro))
            {
                bitacora = bitacora.Where(b => b.Responsable != null && b.Responsable.ToLower().Contains(responsableFiltro.ToLower())).ToList();
            }

            // Filtrar por Criticidad
            if (!string.IsNullOrEmpty(criticidadFiltro))
            {
                if (int.TryParse(criticidadFiltro, out int criticidadInt))
                {
                    bitacora = bitacora.Where(b => b.Criticidad == criticidadInt).ToList();
                }
            }

            // Filtrar por Fecha (considerando solo la parte de la fecha sin la hora)
            if (fechaFiltro.HasValue)
            {
                if (bitacora.FirstOrDefault()?.FechaRegistro!= null)  // Verifica si tienes una propiedad FechaRegistro en tu clase Bitacora
                {
                    bitacora = bitacora.Where(b => b.FechaRegistro.Date == fechaFiltro.Value.Date).ToList();
                }

            }

            // Cargar el resultado filtrado en el DataGridView
            grdBitacora.Rows.Clear();
            foreach (var registro in bitacora)
            {
                grdBitacora.Rows.Add(registro.IdBitacora, registro.Criticidad, registro.Detalle, registro.Responsable,registro.FechaRegistro);
            }
        }

        private void grdBitacora_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string columnName = grdBitacora.Columns[e.ColumnIndex].Name;
            bool isAscending = true;

            // Cambiar la dirección de ordenamiento
            if (grdBitacora.Tag != null && grdBitacora.Tag.ToString() == $"{columnName}_ASC")
            {
                isAscending = false;
                grdBitacora.Tag = $"{columnName}_DESC";
            }
            else
            {
                grdBitacora.Tag = $"{columnName}_ASC";
            }

            var bitacora = BitacoraBL.Listar();

            // Ordenar por la columna seleccionada
            switch (columnName)
            {
                case "idBitacora":
                    bitacora = isAscending ? bitacora.OrderBy(b => b.IdBitacora).ToList() : bitacora.OrderByDescending(b => b.IdBitacora).ToList();
                    break;
                case "criticidad":
                    bitacora = isAscending ? bitacora.OrderBy(b => b.Criticidad).ToList() : bitacora.OrderByDescending(b => b.Criticidad).ToList();
                    break;
                case "detalle":
                    bitacora = isAscending ? bitacora.OrderBy(b => b.Detalle).ToList() : bitacora.OrderByDescending(b => b.Detalle).ToList();
                    break;
                case "responsable":
                    bitacora = isAscending ? bitacora.OrderBy(b => b.Responsable).ToList() : bitacora.OrderByDescending(b => b.Responsable).ToList();
                    break;
            }

            // Cargar el resultado ordenado en el DataGridView
            grdBitacora.Rows.Clear();
            foreach (var registro in bitacora)
            {
                grdBitacora.Rows.Add(registro.IdBitacora, registro.Criticidad, registro.Detalle, registro.Responsable,registro.FechaRegistro);
            }
        }

        private void btnVerReportes_Click(object sender, EventArgs e)
        {
            string mensajeError = _languageManager.Language == "es" ?
                "Ocurrió un error al generar el reporte: " :
                "An error occurred while generating the report: ";

            try
            {
                // Obtener el idioma actual desde el Manejador de Idioma
                string tituloReporte = _languageManager.Language == "es" ? "Reporte de Bitácora" : "Log Report";
                string fechaReporte = _languageManager.Language == "es" ? "Fecha: " : "Date: ";
                string mensajeExito = _languageManager.Language == "es" ?
                    "El reporte ha sido generado con éxito y guardado como 'ReporteBitacora.pdf'." :
                    "The report has been successfully generated and saved as 'LogReport.pdf'.";

                // Crear un documento PDF
                iTextSharp.text.Document documento = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 36, 36, 72, 72);
                string path = _languageManager.Language == "es" ? "ReporteBitacora.pdf" : "LogReport.pdf";

                // Crear el archivo en el sistema
                PdfWriter writer = PdfWriter.GetInstance(documento, new FileStream(path, FileMode.Create));

                // Asignar el evento de página para repetir encabezado y numerar páginas
                PdfHeaderFooter headerFooter = new PdfHeaderFooter(tituloReporte, _languageManager.Language);
                writer.PageEvent = headerFooter;

                // Abrir el documento para empezar a escribir en él
                documento.Open();

                // Añadir fecha de generación del reporte
                documento.Add(new iTextSharp.text.Paragraph(fechaReporte + DateTime.Now.ToString("dd/MM/yyyy HH:mm")));
                documento.Add(new iTextSharp.text.Paragraph(" "));

                // Añadir descripción del reporte
                iTextSharp.text.Font descripcionFont = FontFactory.GetFont(FontFactory.HELVETICA, 12, iTextSharp.text.Font.NORMAL);
                string descripcionReporte = _languageManager.Language == "es" ?
                    "Este documento contiene un reporte detallado de la bitácora del sistema, en el cual se registran todas las actividades importantes realizadas por los usuarios." :
                    "This document contains a detailed report of the system log, which records all significant activities performed by users.";

                documento.Add(new iTextSharp.text.Paragraph(descripcionReporte, descripcionFont));
                documento.Add(new iTextSharp.text.Paragraph(" "));

                // Añadir cada registro de la bitácora en formato texto
                iTextSharp.text.Font registroFont = FontFactory.GetFont(FontFactory.HELVETICA, 10, iTextSharp.text.Font.NORMAL);
                foreach (DataGridViewRow fila in grdBitacora.Rows)
                {
                    if (!fila.IsNewRow) // Omitir la última fila vacía
                    {
                        string fecha = fila.Cells["fecha"].Value?.ToString() ?? "";
                        string detalle = fila.Cells["detalle"].Value?.ToString() ?? "";
                        string criticidad = fila.Cells["criticidad"].Value?.ToString() ?? "";
                        string responsable = fila.Cells["responsable"].Value?.ToString() ?? "";

                        // Formato para el registro en el reporte
                        string registroTexto = _languageManager.Language == "es" ?
                            $"Fecha: {fecha}, Detalle: {detalle}, Criticidad: {criticidad}, Responsable: {responsable}" :
                            $"Date: {fecha}, Detail: {detalle}, Severity: {criticidad}, Responsible: {responsable}";

                        // Añadir el registro al documento
                        documento.Add(new iTextSharp.text.Paragraph(registroTexto, registroFont));
                        documento.Add(new iTextSharp.text.Paragraph(" ")); // Espacio entre registros
                    }
                }

                // Añadir una conclusión al reporte
                string conclusionReporte = _languageManager.Language == "es" ?
                    "La información detallada en este reporte proporciona una visión clara sobre el uso del sistema y los eventos importantes registrados, lo cual es fundamental para la transparencia y la seguridad del sistema." :
                    "The detailed information in this report provides a clear view of system usage and significant events recorded, which is essential for system transparency and security.";

                documento.Add(new iTextSharp.text.Paragraph(" "));
                documento.Add(new iTextSharp.text.Paragraph(conclusionReporte, descripcionFont));

                // Cerrar el documento
                documento.Close();

                // Mostrar mensaje de éxito
                MessageBox.Show(mensajeExito);

                // Opcionalmente, abrir el PDF automáticamente
                System.Diagnostics.Process.Start(path);
            }
            catch (Exception ex)
            {
                MessageBox.Show(mensajeError + ex.Message);
            }
        }




        private void ListarBitacora_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {

                try
                {
                    // Nombre del tema específico (ruta dentro del CHM)
                    string temaEspecifico = @"PantallaBitacora.htm"; // Reemplaza con el tema correcto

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
