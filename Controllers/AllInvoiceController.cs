using Invoice_Application.Model;
using Invoice_Application.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;

namespace Invoice_Application.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AllInvoiceController : ControllerBase
    {
        [HttpGet("GetAllInvoicesFromDB")]
        public IActionResult GetAllInoviceListData()
        {
            try
            {
                AllInvoiceService service = new AllInvoiceService();
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                var invoiceList = service.GetAllInoviceListData(userId);
                return Ok(new
                {
                    statuscode = StatusCodes.Status200OK,
                    message = "Client data fetched successfully.",
                    data = invoiceList
                });

            }
            catch(Exception ex)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        statuscode = StatusCodes.Status500InternalServerError,
                        message = "An error occurred while retrieving the invoice data."
                    }
                );
            }
        }
        [HttpGet("GetInvoiceClientByID/{invoiceId}")]
        public IActionResult getInvoiceDetailsById(string InvoiceId)
        {
            try
            {
                AllInvoiceService service = new AllInvoiceService();
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                var invoiceDetails = service.getInvoiceDetailsById(InvoiceId);
                if (invoiceDetails != null)
                {
                    return Ok(new
                    {
                        statuscode = StatusCodes.Status200OK,
                        message = "Invoice details fetched successfully.",
                        data = invoiceDetails
                    });
                }
                else
                {
                    return NotFound(new
                    {
                        statuscode = StatusCodes.Status404NotFound,
                        message = "Invoice not found."
                    });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        statuscode = StatusCodes.Status500InternalServerError,
                        message = "An error occurred while retrieving the invoice data."
                    }
                );
            }
        }
        [HttpPost("GenerateInvoicePDF")]
        public IActionResult GenerateInovicePDF([FromBody] InvoicePlayLoadModel invoiceModel)
        {
            AllInvoiceService AllInvoiceservice = new AllInvoiceService();
            try
            {
                byte[] pdfBytes = AllInvoiceservice.GenerateInvoicePDFService(invoiceModel);

                if (pdfBytes == null || pdfBytes.Length == 0)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError,
                        new
                        {
                            statuscode = 500,
                            message = "PDF generation failed."
                        });
                }

                // RETURN PDF FILE
                return File(
                    pdfBytes,
                    "application/pdf",
                    $"Invoice_{invoiceModel.InvoiceNumber}.pdf"
                );
            }
            catch (Exception ex)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        statuscode = StatusCodes.Status500InternalServerError,
                        message = "An error occurred while generating the invoice PDF."
                    }
                );
            }
        }
    }
}
