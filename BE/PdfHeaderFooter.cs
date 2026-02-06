using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    using iTextSharp.text;
    using iTextSharp.text.pdf;

    public class PdfHeaderFooter : PdfPageEventHelper
    {
        private string _titulo;
        private string _language;

        public PdfHeaderFooter(string titulo, string language)
        {
            _titulo = titulo;
            _language = language;
        }

        public override void OnEndPage(PdfWriter writer, Document document)
        {
            // Añadir encabezado
            PdfPTable headerTable = new PdfPTable(1);
            headerTable.TotalWidth = document.PageSize.Width - document.LeftMargin - document.RightMargin;
            headerTable.DefaultCell.Border = Rectangle.NO_BORDER;

            PdfPCell headerCell = new PdfPCell(new Phrase(_titulo, FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14)))
            {
                Border = Rectangle.NO_BORDER,
                HorizontalAlignment = Element.ALIGN_CENTER,
                PaddingBottom = 15 // Espacio entre el encabezado y el contenido
            };
            headerTable.AddCell(headerCell);

            // Posicionar el encabezado
            headerTable.WriteSelectedRows(0, -1, document.LeftMargin, document.PageSize.Height - 20, writer.DirectContent);

            // Añadir número de página en el pie de página
            string pageNumber = _language == "es" ? $"Página {writer.PageNumber}" : $"Page {writer.PageNumber}";
            PdfPTable footerTable = new PdfPTable(1);
            footerTable.TotalWidth = document.PageSize.Width - document.LeftMargin - document.RightMargin;
            footerTable.DefaultCell.Border = Rectangle.NO_BORDER;

            PdfPCell footerCell = new PdfPCell(new Phrase(pageNumber, FontFactory.GetFont(FontFactory.HELVETICA, 10)))
            {
                Border = Rectangle.NO_BORDER,
                HorizontalAlignment = Element.ALIGN_CENTER,
                PaddingTop = 15 // Espacio entre el contenido y el pie de página
            };
            footerTable.AddCell(footerCell);

            // Posicionar el pie de página
            footerTable.WriteSelectedRows(0, -1, document.LeftMargin, document.BottomMargin - 20, writer.DirectContent);
        }
    }


}
