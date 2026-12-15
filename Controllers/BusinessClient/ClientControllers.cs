using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using Tax___Accounts_Module_Clone_Implementation.DTOs.Business;
using Tax___Accounts_Module_Clone_Implementation.Models.Clients;
using Tax___Accounts_Module_Clone_Implementation.Services;

namespace Tax___Accounts_Module_Clone_Implementation.Controllers.BusinessClient
{
    [Route("api/[controller]")]
    [ApiController]

    public class ClientControllers : ControllerBase
    {
        private readonly IMongoCollection<ClientBusiness> _clients;

        public ClientControllers(MongoDbContext context)
        {
            _clients = context.Clients;
        }

        [HttpPost("add")]

        //Business Client Registration

        [HttpPost]
        public async Task<IActionResult> AddClient([FromBody] BusinessClientDto dto)
        {
            try
            {
                if (dto == null)
                {
                    return BadRequest(new
                    {
                        message = "Request data is required."
                    });
                }

                string email = dto.Email.Trim().ToLowerInvariant();

                var existingClient = await _clients
                    .Find(c => c.Email == email)
                    .FirstOrDefaultAsync();

                if (existingClient != null)
                {
                    return Conflict(new
                    {
                        message = "Email is already registered."
                    });
                }

                var client = new ClientBusiness
                {
                    BusinessName = dto.BusinessName.Trim(),
                    BusinessType = dto.BusinessType.Trim(),
                    ContactPerson = dto.ContactPerson.Trim(),
                    ContactNumber = dto.ContactNumber.Trim(),
                    Email = email,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                await _clients.InsertOneAsync(client);

                return Ok(new
                {
                    message = "Client registered successfully.",
                    clientId = client.Id
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An unexpected error occurred while creating the client.",
                    error = ex.Message
                });
            }
        }

        // Update the data 
        [HttpPost("update")]
        public async Task<IActionResult> UpdateClient([FromBody] BusinessClientDto dto)
        {
            try
            {
                if (dto == null)
                {
                    return BadRequest(new
                    {
                        message = "Request data is required."
                    });
                }

                var client = await _clients
                    .Find(c => c.Id == dto.Id)
                    .FirstOrDefaultAsync();

                if (client == null)
                {
                    return NotFound(new
                    {
                        message = $"Client with ID '{dto.Id}' was not found."
                    });
                }

                client.BusinessName = dto.BusinessName.Trim();
                client.BusinessType = dto.BusinessType.Trim();
                client.ContactPerson = dto.ContactPerson.Trim();
                client.ContactNumber = dto.ContactNumber.Trim();
                client.Email = dto.Email.Trim().ToLowerInvariant();
                client.FirstName = dto.FirstName.Trim();
                client.LastName = dto.LastName.Trim();

                await _clients.ReplaceOneAsync(c => c.Id == dto.Id, client);

                return Ok(new
                {
                    message = "Client updated successfully."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An unexpected error occurred while updating the client.",
                    error = ex.Message
                });
            }
        }

        [HttpPost("delete")]
        public async Task<IActionResult> DeleteClient(string id)
        {
            var client = await _clients
                .Find(c => c.Id == id)
                .FirstOrDefaultAsync();

            if (client == null)
            {
                return NotFound(new
                {
                    message = "Client not found."
                });
            }

            await _clients.DeleteOneAsync(c => c.Id == id);

            return Ok(new
            {
                message = "Client deleted successfully.",
                deletedClientId = id
            });
        }

        // Business Client Retrieval by ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetClientById(string id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(id))
                {
                    return BadRequest(new
                    {
                        message = "Client ID is required."
                    });
                }

                var client = await _clients
                    .Find(c => c.Id == id)
                    .FirstOrDefaultAsync();

                if (client == null)
                {
                    return NotFound(new
                    {
                        message = $"Client with ID '{id}' was not found."
                    });
                }

                return Ok(client);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An unexpected error occurred while retrieving the client.",
                    error = ex.Message
                });
            }
        }


        [HttpGet("all")]
        public async Task<IActionResult> GetAllClients()
        {
            try
            {
                var clients = await _clients.Find(_ => true).ToListAsync();

                if (clients == null)
                {
                    throw new Exception("Failed to retrieve clients.");
                }

                return Ok(clients);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while retrieving clients.",
                    error = ex.Message
                });
            }
        }
    }
}
