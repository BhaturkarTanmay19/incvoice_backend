using Invoice_Application.Model;
using Invoice_Application.Models;
using Invoice_Application.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Invoice_Application.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CreateInvoiceController : ControllerBase
    {
        [HttpGet("GetMedicalServicesFromDB")]
        public IActionResult getMedicalServices()
        {
            CreateInvoiceService createInvoiceService = new CreateInvoiceService();
            try
            {
                var medicalServices = createInvoiceService.getMedicalServices();
                if(medicalServices == null || medicalServices.Count == 0)
                {
                    return NotFound(new
                    {
                        statuscode = StatusCodes.Status404NotFound,
                        message = "No medical services found."
                    });
                }
                else
                {
                    return Ok(new
                    {
                        statuscode = StatusCodes.Status200OK,
                        message = "Medical services retrieved successfully.",
                        data = medicalServices
                    });
                }
            }
            catch (Exception ex) { 
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        statuscode = StatusCodes.Status500InternalServerError,
                        message = "An error occurred while processing the request."
                    }
                );
            }
          
        }
        [HttpPost("GenerateInvoice")]
        public IActionResult GenerateInvoice([FromBody] InvoicePlayLoadModel invoiceModel)
        {
            CreateInvoiceService createService = new CreateInvoiceService();

            try
            {
                bool saved = createService.GenerateInvoice(invoiceModel);

                if (!saved)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError,
                        new
                        {
                            statuscode = 500,
                            message = "Failed to save invoice."
                        });
                }

                byte[] pdfBytes = createService.GenerateInvoicePDF(invoiceModel);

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
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new
                    {
                        statuscode = 500,
                        message = "An error occurred while processing the request."
                    });
            }
        }

        [HttpGet("GetInvoiceClientData")]
        public IActionResult GetInvoiceClientData()
        {
            try
            {
                CreateInvoiceService service = new CreateInvoiceService();
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                List<InvoiceClientModel> list = service.getInvoiceClients(userId);
                if (list != null && list.Count > 0)
                {
                    return Ok(new
                    {
                        statuscode = StatusCodes.Status200OK,
                        message = "Client data fetched successfully.",
                        data = list
                    });
                }
                else
                {
                    return NotFound(new
                    {
                        statuscode = StatusCodes.Status404NotFound,
                        message = "No client data found."
                    });
                }

            }

            catch(Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new
                    {
                        statuscode = 500,
                        message = "An error occurred while processing the request."
                    });
            }
        }

    }
}
