using System.IO;
using iText.Html2pdf;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;

namespace IPTS.Services
{
    public class PdfPrintService
    {
        public byte[] GeneratePdf(string htmlContent, string title = "Report")
        {
            using MemoryStream ms = new();
            ConverterProperties props = new ConverterProperties();
            HtmlConverter.ConvertToPdf(htmlContent, ms, props);
            return ms.ToArray();
        }
    }
}