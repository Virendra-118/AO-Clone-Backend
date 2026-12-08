using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using Tax___Accounts_Module_Clone_Implementation.DTOs.Business;
using Tax___Accounts_Module_Clone_Implementation.Models;
using Tax___Accounts_Module_Clone_Implementation.Models.Clients;
using Tax___Accounts_Module_Clone_Implementation.Services;

namespace Tax___Accounts_Module_Clone_Implementation.Controllers.SA100
{
    public class SA100ReturnControllers : ControllerBase
    {
        private readonly IMongoCollection<SA100Return> _returnformdata;

        public SA100ReturnControllers(MongoDbContext context)
        {
            _returnformdata = context.SA100Returns;
        }

        [HttpPost("api/sa100return")]
        public async Task<IActionResult> CreateSA100Return([FromBody] SA100Return sa100Return)
        {
            try
            {
                if (sa100Return == null)
                {
                    return BadRequest(new
                    {
                        message = "SA100 Return data is required."
                    });
                }

                await _returnformdata.InsertOneAsync(sa100Return);

                return Ok(new
                {
                    message = "SA100 Return created successfully.",
                    data = sa100Return
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An unexpected error occurred while saving the SA100 Return.",
                    error = ex.Message
                });
            }
        }
    }
}
    