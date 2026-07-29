using Invoice_Application.Model;
using Invoice_Application.Models;
using Invoice_Application.CreateInvoiceDBO;
using Microsoft.Identity.Client;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Kernel.Font;
using iText.IO.Font.Constants;
using System.IO;
namespace Invoice_Application.Service
{
    public class CreateInvoiceService
    {
        public List<MedicalServicesModel> getMedicalServices()
        {
            try
            {
                CreateInvoiceDBOClass serviceDBO = new CreateInvoiceDBOClass();
                List<MedicalServicesModel> medicalServiceList = serviceDBO.getMedicalServiceList();
                if (medicalServiceList == null)
                {
                    return null;
                }
                return medicalServiceList;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            
        }

        public bool GenerateInvoice(InvoicePlayLoadModel invoiceModel)
        {
            try
            {
                CreateInvoiceDBOClass serviceDBO = new CreateInvoiceDBOClass();
                bool saved = serviceDBO.GenerateInvoiceDBO(invoiceModel);
                if (saved)
                {
                    return true;
                }
                return false;
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

            public byte[] GenerateInvoicePDF(InvoicePlayLoadModel invoiceModel)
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
                catch(Exception ex)
                {
                    
                    throw;
                }
            
            }

        public List<InvoiceClientModel> getInvoiceClients(int UserId)
        {
            try
            {

                CreateInvoiceDBOClass serviceDBO = new CreateInvoiceDBOClass();
                List<InvoiceClientModel> list = serviceDBO.GetInvoiceClients(UserId);
                if (list != null)
                {
                    return list;
                }
                else
                {
                    return null;
                }
            }
            catch(Exception ex)
            {
                
                throw;
            }
        } 
    }
}
