using Invoice_Application.AllInvoiceDBO;
using Invoice_Application.CreateInvoiceDBO;
using Invoice_Application.Model;
using iText.IO.Font.Constants;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Kernel.Font;
using iText.IO.Font.Constants;
using System.IO;
namespace Invoice_Application.Service
{
    public class AllInvoiceService
    {
        public List<InvoiceClientModel> GetAllInoviceListData(int UserID)
        {
            //ClientDBO.ClientDBOClass dbo = new ClientDBO.ClientDBOClass();
            CreateInvoiceDBOClass dbo = new CreateInvoiceDBOClass();
            try
            {
                var details = dbo.GetInvoiceClients(UserID);
                var invoiceList = new List<InvoiceClientModel>();
                foreach (var item in details)
                {
                    var invoice = new InvoiceClientModel
                    {
                        Id = item.Id,
                        Client = item.Client,
                        Amount = item.Amount.ToString(),
                        Date = item.Date,
                        Status = item.Status
                    };
                    invoiceList.Add(invoice);
                }
                return invoiceList;
            }
            catch (Exception ex)
            {
                return new List<InvoiceClientModel>();
            }
        }

        public InvoicePlayLoadModel getInvoiceDetailsById(string InvoiceID)
        {
            //CreateInvoiceDBOClass dbo = new CreateInvoiceDBOClass();
            AllInvoiceDBOClass dbo = new AllInvoiceDBOClass();
            try
            {
                var item = dbo.GetInvoiceClientByID(InvoiceID);
                if(item != null)
                {
                    return item;
                }
                return null;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public byte[] GenerateInvoicePDFService(InvoicePlayLoadModel invoiceModel)
        {
            try
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    PdfWriter writer = new PdfWriter(ms);
                    PdfDocument pdf = new PdfDocument(writer);
                    Document document = new Document(pdf);

                    PdfFont boldFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);
                    PdfFont normalFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);

                    // TITLE
                    document.Add(new Paragraph("INVOICE")
                        .SetFont(boldFont)
                        .SetFontSize(22)
                        .SetTextAlignment(TextAlignment.CENTER));

                    // BASIC INFO
                    document.Add(new Paragraph($"Invoice No: {invoiceModel.InvoiceNumber}").SetFont(normalFont));
                    //document.Add(new Paragraph($"Client Name:{invoiceModel.I}"))
                    document.Add(new Paragraph($"Invoice Date: {invoiceModel.InvoiceDate:dd-MM-yyyy}"));
                    document.Add(new Paragraph($"Due Date: {invoiceModel.DueDate:dd-MM-yyyy}"));
                    document.Add(new Paragraph($"Patient Id: {invoiceModel.PatientId}"));

                    document.Add(new Paragraph(" ")); // space

                    // TABLE
                    Table table = new Table(5);
                    table.AddHeaderCell("Service");
                    table.AddHeaderCell("Qty");
                    table.AddHeaderCell("Duration");
                    table.AddHeaderCell("Unit Price");
                    table.AddHeaderCell("Total");

                    foreach (var s in invoiceModel.Services)
                    {
                        table.AddCell(s.serviceName);
                        table.AddCell(s.quantity.ToString());
                        table.AddCell(s.duration.ToString());
                        table.AddCell(s.unitPrice.ToString("0.00"));
                        table.AddCell((s.quantity * s.unitPrice).ToString("0.00"));
                    }

                    document.Add(table);

                    document.Add(new Paragraph(" "));

                    // TOTALS
                    document.Add(new Paragraph($"Subtotal: {invoiceModel.ServiceSubTotal:0.00}")
                        .SetTextAlignment(TextAlignment.RIGHT));
                    document.Add(new Paragraph($"Tax: {invoiceModel.ServiceTax:0.00}")
                        .SetTextAlignment(TextAlignment.RIGHT));
                    document.Add(new Paragraph($"Discount: {invoiceModel.ServiceDiscount:0.00}")
                        .SetTextAlignment(TextAlignment.RIGHT));
                    document.Add(new Paragraph($"Grand Total: {invoiceModel.ServiceTotal:0.00}")
                        .SetFont(boldFont)
                        .SetFontSize(14)
                        .SetTextAlignment(TextAlignment.RIGHT));

                    document.Close();

                    return ms.ToArray();
                }
            }
            catch (Exception ex)
            {

                throw;
            }

        }
    }
}
