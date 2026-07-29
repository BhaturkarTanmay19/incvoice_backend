using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Invoice_Application.Model;
using Invoice_Application.Service;
namespace Invoice_Application.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceController : ControllerBase
    {
        [HttpPost("SaveClientsToDataBase")]
        public IActionResult SaveClientsToDataBase([FromBody] ClientModel model)
        {
            try
            {
                ClientService service = new ClientService();
                bool isSaved = service.AddClient(model);
                if (isSaved)
                {
                    return Ok(new
                    {
                        statuscode = StatusCodes.Status200OK,
                        message = "Client data saved successfully."
                    });
                }

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        statuscode = StatusCodes.Status500InternalServerError,
                        message = "Failed to save client data."
                    }
                );
            }
            catch (Exception ex)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        statuscode = StatusCodes.Status500InternalServerError,
                        message = "An error occurred while saving the client data."
                    }
                );
            }
            
        }
        [HttpGet("GetClientListFromDB")]
        public IActionResult GetClientList()
        {
            try
            {
                ClientService service = new ClientService();
                var clientList = service.GetClientListFromDB();
                return Ok(new
                {
                    statuscode = StatusCodes.Status200OK,
                    data = clientList
                });
            }
            catch (Exception ex)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        statuscode = StatusCodes.Status500InternalServerError,
                        message = "An error occurred while retrieving the client list."
                    }
                );
            }
            
        }
        [HttpPut("UpdateClientInDatabase/{id}")]
        public IActionResult UpdateClientInDatabase(string id,[FromBody] ClientModel client)
        {
            try
            {
                ClientService service = new ClientService();
                bool isUpdated = service.UdpateClientInDB(id, client);
                if (isUpdated)
                {
                    return Ok(new
                    {
                        statuscode = StatusCodes.Status200OK,
                        message = "Client data updated successfully."
                    });
                }
            }
            catch(Exception ex)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        statuscode = StatusCodes.Status500InternalServerError,
                        message = "An error occurred while updating the client data."
                    }
                );
            }

            return null;
        }
        [HttpDelete("DeleteClientFromDatabase/{id}")]
        public IActionResult DeleteClientDataFromDB(string id)
        {
            try
            {
                ClientService service = new ClientService();
                bool isDeleted = service.DeleteClientFromDB(id);
                if(isDeleted )
                {
                    return Ok(new
                    {
                        statuscode = StatusCodes.Status200OK,
                        message = "Client data deleted successfully."
                    });
                }
                else
                {
                    return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        new
                        {
                            statuscode = StatusCodes.Status500InternalServerError,
                            message = "Failed to delete client data."
                        }
                    );
                }
            }
            catch(Exception ex)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        statuscode = StatusCodes.Status500InternalServerError,
                        message = "An error occurred while updating the client data."
                    }
                );
            }
        }
    }
}
