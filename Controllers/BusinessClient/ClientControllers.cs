
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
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
        private readonly IMongoCollection<BsonDocument> _counters;

        public ClientControllers(
            MongoDbContext context,
            IMongoDatabase database)
        {
            _clients = context.Clients;

            _counters = database.GetCollection<BsonDocument>("ClientCounters");
        }

        // ================= ADD CLIENT =================

        [HttpPost("add")]
        public async Task<IActionResult> AddClient(
            [FromBody] BusinessClientDto dto)
        {
            try
            {
                if (dto == null)
                {
                    return BadRequest(new { message = "Request data is required." });
                }

                if (string.IsNullOrWhiteSpace(dto.Email))
                {
                    return BadRequest(new { message = "Email is required." });
                }

                string email = dto.Email.Trim().ToLowerInvariant();

                var existingClient = await _clients
                    .Find(c => c.Email == email)
                    .FirstOrDefaultAsync();

                if (existingClient != null)
                {
                    return Conflict(new { message = "Email is already registered." });
                }

                // Generate unique sequential client number

                var filter = Builders<BsonDocument>.Filter.Eq(
                    "_id",
                    "ClientReference"
                );

                var update = Builders<BsonDocument>.Update.Inc(
                    "Sequence",
                    1
                );

                var options = new FindOneAndUpdateOptions<BsonDocument>
                {
                    IsUpsert = true,
                    ReturnDocument = ReturnDocument.After
                };

                var counter = await _counters.FindOneAndUpdateAsync(
                    filter,
                    update,
                    options
                );

                long sequence = counter["Sequence"].ToInt64();

                string clientReference = $"SA-{sequence:D2}";

                // Create new client

                var client = new ClientBusiness
                {
                    ClientReference = clientReference,

                    BusinessName = dto.BusinessName?.Trim() ?? "",

                    BusinessType = dto.BusinessType?.Trim() ?? "",

                    ContactPerson = dto.ContactPerson?.Trim() ?? "",

                    ContactNumber = dto.ContactNumber?.Trim() ?? "",

                    Email = email,

                    Notes = dto.Notes?.Trim() ?? "",

                    Status = "Active",

                    CreatedAt = DateTime.UtcNow,

                    UpdatedAt = DateTime.UtcNow
                };

                await _clients.InsertOneAsync(client);

                return Ok(new
                {
                    message = "Client registered successfully.",
                    clientId = client.Id,
                    clientReference = client.ClientReference
                });
            }
            catch (MongoWriteException ex)
                when (ex.WriteError.Category == ServerErrorCategory.DuplicateKey)
            {
                return Conflict(new
                {
                    message = "A client with the same unique details already exists."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An unexpected error occurred while creating the client.",
                    error = ex.Message
                });
            }
        }

        // ================= UPDATE CLIENT =================

        [HttpPost("update")]
        public async Task<IActionResult> UpdateClient(
            [FromBody] BusinessClientDto dto)
        {
            try
            {
                if (dto == null)
                {
                    return BadRequest(new { message = "Request data is required." });
                }

                if (!ObjectId.TryParse(dto.Id, out _))
                {
                    return BadRequest(new { message = "Invalid Client ID." });
                }

                if (string.IsNullOrWhiteSpace(dto.Email))
                {
                    return BadRequest(new { message = "Email is required." });
                }

                var client = await _clients
                    .Find(c => c.Id == dto.Id)
                    .FirstOrDefaultAsync();

                if (client == null)
                {
                    return NotFound(new { message = "Client not found." });
                }

                string email = dto.Email.Trim().ToLowerInvariant();

                var existingClient = await _clients
                    .Find(c => c.Email == email && c.Id != dto.Id)
                    .FirstOrDefaultAsync();

                if (existingClient != null)
                {
                    return Conflict(new
                    {
                        message = "Email is already registered."
                    });
                }

                client.BusinessName = dto.BusinessName?.Trim() ?? "";

                client.BusinessType = dto.BusinessType?.Trim() ?? "";

                client.ContactPerson = dto.ContactPerson?.Trim() ?? "";

                client.ContactNumber = dto.ContactNumber?.Trim() ?? "";

                client.Email = email;

                client.Notes = dto.Notes?.Trim() ?? "";

                client.UpdatedAt = DateTime.UtcNow;

                // ClientReference remains unchanged

                await _clients.ReplaceOneAsync(
                    c => c.Id == dto.Id,
                    client
                );

                return Ok(new
                {
                    message = "Client updated successfully.",
                    clientId = client.Id,
                    clientReference = client.ClientReference
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An unexpected error occurred while updating the client.",
                    error = ex.Message
                });
            }
        }

        // ================= DELETE CLIENT =================

        [HttpPost("delete")]
        public async Task<IActionResult> DeleteClient(
            [FromQuery] string id)
        {
            try
            {
                if (!ObjectId.TryParse(id, out _))
                {
                    return BadRequest(new { message = "Invalid Client ID." });
                }

                var result = await _clients.DeleteOneAsync(
                    c => c.Id == id
                );

                if (result.DeletedCount == 0)
                {
                    return NotFound(new { message = "Client not found." });
                }

                return Ok(new
                {
                    message = "Client deleted successfully.",
                    deletedClientId = id
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An unexpected error occurred while deleting the client.",
                    error = ex.Message
                });
            }
        }

        // ================= GET CLIENT BY ID =================

        [HttpGet("{id}")]
        public async Task<IActionResult> GetClientById(string id)
        {
            try
            {
                if (!ObjectId.TryParse(id, out _))
                {
                    return BadRequest(new { message = "Invalid Client ID." });
                }

                var client = await _clients
                    .Find(c => c.Id == id)
                    .FirstOrDefaultAsync();

                if (client == null)
                {
                    return NotFound(new { message = "Client not found." });
                }

                return Ok(client);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An unexpected error occurred while retrieving the client.",
                    error = ex.Message
                });
            }
        }

        // ================= GET ALL CLIENTS =================

        [HttpGet("all")]
        public async Task<IActionResult> GetAllClients(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                if (pageNumber < 1 || pageSize < 1 || pageSize > 100)
                {
                    return BadRequest(new
                    {
                        message = "Invalid pagination parameters."
                    });
                }

                var totalRecords = await _clients.CountDocumentsAsync(_ => true);

                var totalPages = (long)Math.Ceiling(
                    (double)totalRecords / pageSize
                );

                var clients = await _clients
                    .Find(_ => true)
                    .SortBy(x => x.Id)
                    .Skip((pageNumber - 1) * pageSize)
                    .Limit(pageSize)
                    .ToListAsync();

                return Ok(new
                {
                    data = clients,
                    pageNumber,
                    pageSize,
                    totalRecords,
                    totalPages
                });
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
