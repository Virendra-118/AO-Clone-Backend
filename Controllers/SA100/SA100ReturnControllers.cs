using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;
using Tax___Accounts_Module_Clone_Implementation.DTOs.Business;
using Tax___Accounts_Module_Clone_Implementation.DTOs.SA100;
using Tax___Accounts_Module_Clone_Implementation.Models;
using Tax___Accounts_Module_Clone_Implementation.Models.Clients;
using Tax___Accounts_Module_Clone_Implementation.Models.SupplementaryForms;
using Tax___Accounts_Module_Clone_Implementation.Services;
using Tax___Accounts_Module_Clone_Implementation.DTOs.TaxReturn;

namespace Tax___Accounts_Module_Clone_Implementation.Controllers.SA100
{
    [Route("api/{clientId}")]
    public class SA100ReturnControllers : ControllerBase
    {
        private readonly IMongoCollection<SA100Return> _returnformdata;

        public SA100ReturnControllers(MongoDbContext context)
        {
            _returnformdata = context.SA100Returns;
        }


        [HttpPost("NewReturn")]
        public async Task<IActionResult> CreateSA100Return(
            [FromRoute] string clientId,
            [FromBody] TaxReturnDto req)
        {
            try
            {
                if (!ObjectId.TryParse(clientId, out _))
                {
                    return BadRequest(new
                    {
                        message = "Client ID is invalid."
                    });
                }

                if (req == null)
                {
                    return BadRequest(new
                    {
                        message = "Request data is required."
                    });
                }

                var rec = new SA100Return
                {
                    ClientId = clientId,
                    YearId = req.YearId,
                    RefNo = req.RefNo,
                    Description = req.Description
                };

                await _returnformdata.InsertOneAsync(rec);

                return Ok(new
                {
                    message = "SA100 Return created successfully.",
                    data = rec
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


        [HttpPost("UpdateReturn/{returnId}")]
        public async Task<IActionResult> UpdateSA100Return(
    string clientId,
    string returnId,
    [FromBody] CreateSA100ReturnRequest req)
        {
            try
            {
                if (!ObjectId.TryParse(clientId, out _))
                {
                    return BadRequest(new
                    {
                        message = "Client ID is invalid."
                    });
                }

                if (!ObjectId.TryParse(returnId, out _))
                {
                    return BadRequest(new
                    {
                        message = "Return ID is invalid."
                    });
                }

                var filter = Builders<SA100Return>.Filter.Eq(
                    "_id",
                    ObjectId.Parse(returnId));

                var existingReturn = await _returnformdata
                    .Find(filter)
                    .FirstOrDefaultAsync();

                if (existingReturn == null)
                {
                    return NotFound(new
                    {
                        message = "SA100 Return not found."
                    });
                }

                var update = Builders<SA100Return>.Update
                    .Set(x => x.Description, req.Description)
                    .Set(x => x.YearId, req.YearId);

                var reuslt = await _returnformdata.UpdateOneAsync(
                    filter,
                    update);

                return Ok(new
                {
                    message = "SA100 Return updated successfully."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An unexpected error occurred while updating the SA100 Return.",
                    error = ex.Message
                });
            }
        }

        // write for get all returns for a client
        [HttpGet("GetReturnById/{returnId}")]
        public async Task<IActionResult> GetSA100ReturnById(
    [FromRoute] string clientId,
    [FromRoute] string returnId)
        {
            try
            {
                if (!ObjectId.TryParse(clientId, out var clientObjectId))
                {
                    return BadRequest(new
                    {
                        message = "Invalid Client ID."
                    });
                }

                if (!ObjectId.TryParse(returnId, out var returnObjectId))
                {
                    return BadRequest(new
                    {
                        message = "Invalid Return ID."
                    });
                }

                var filter = Builders<SA100Return>.Filter.And(
                    Builders<SA100Return>.Filter.Eq(
                        "_id", returnObjectId),

                    Builders<SA100Return>.Filter.Eq(
                        "ClientId", clientObjectId)
                );

                var existingReturn = await _returnformdata
                    .Find(filter)
                    .FirstOrDefaultAsync();

                if (existingReturn == null)
                {
                    return NotFound(new
                    {
                        message = "Tax Return not found for this client."
                    });
                }

                return Ok(existingReturn);
            }
            catch (Exception)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        message = "An unexpected error occurred while retrieving the Tax Return."
                    });
            }
        }

        //get all returns for a client
        [HttpGet("GetReturnsByClientId")]
        public async Task<IActionResult> GetSA100ReturnsByClientId(
    [FromRoute] string clientId)
        {
            try
            {
                if (!ObjectId.TryParse(clientId, out var clientObjectId))
                {
                    return BadRequest(new
                    {
                        message = "Invalid Client ID."
                    });
                }

                var filter = Builders<SA100Return>.Filter.Eq(
                    "ClientId",
                    clientObjectId
                );

                var existingReturns = await _returnformdata
                    .Find(filter)
                    .ToListAsync();

                return Ok(existingReturns);
            }
            catch (Exception)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        message = "An unexpected error occurred while retrieving Tax Returns."
                    });
            }
        }


        // SA100MainFrom Add DATA
        [HttpPost("AddMainFormData/{returnId}")]
        public async Task<IActionResult> AddMainFormData( string clientId, string returnId, [FromBody] SA100Form formData)
        {
            try
            {
                if (!ObjectId.TryParse(clientId, out _) || !ObjectId.TryParse(returnId, out _))
                {
                    return BadRequest(new
                    {
                        message = "Client ID or ReturnId  is invalid."
                    });
                }

                var filter = Builders<SA100Return>.Filter.Eq(
                    "_id",
                    ObjectId.Parse(returnId));

                var update = Builders<SA100Return>.Update.Set(
                    r => r.SA100,
                    formData);

                var result = await _returnformdata.UpdateOneAsync(
                    filter,
                    update);

                if (result.MatchedCount == 0)
                {
                    return NotFound(new
                    {
                        message = "SA100 Return not found."
                    });
                }

                return Ok(new
                {
                    message = "Main form data added successfully."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An unexpected error occurred while adding the main form data.",
                    error = ex.Message
                });
            }
        }

        [HttpPost("UpdateMainFormData/{returnId}")]
        public async Task<IActionResult> UpdateMainFormData(
    string clientId,
    string returnId,
    [FromBody] SA100Form formData)
        {
            try
            {
                if (!ObjectId.TryParse(clientId, out _))
                {
                    return BadRequest(new
                    {
                        message = "Client ID is invalid."
                    });
                }

                if (!ObjectId.TryParse(returnId, out _))
                {
                    return BadRequest(new
                    {
                        message = "Return ID is invalid."
                    });
                }

                var filter = Builders<SA100Return>.Filter.Eq(
                    "_id",
                    ObjectId.Parse(returnId));

                var existingReturn = await _returnformdata
                    .Find(filter)
                    .FirstOrDefaultAsync();

                if (existingReturn == null)
                {
                    return NotFound(new
                    {
                        message = "SA100 Return not found."
                    });
                }

                var update = Builders<SA100Return>.Update
                    .Set(x => x.SA100, formData);

                var result = await _returnformdata.UpdateOneAsync(
                    filter,
                    update);

                if (result.ModifiedCount == 0)
                {
                    return Ok(new
                    {
                        message = "No changes were made."
                    });
                }

                return Ok(new
                {
                    message = "Main form data updated successfully."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An unexpected error occurred while updating the main form data.",
                    error = ex.Message
                });
            }
        }

        [HttpPost("DeleteMainFormData/{returnId}")]
        public async Task<IActionResult> DeleteMainFormData(
    string clientId,
    string returnId)
        {
            try
            {
                if (!ObjectId.TryParse(clientId, out _))
                {
                    return BadRequest(new
                    {
                        message = "Client ID is invalid."
                    });
                }

                if (!ObjectId.TryParse(returnId, out _))
                {
                    return BadRequest(new
                    {
                        message = "Return ID is invalid."
                    });
                }

                var filter = Builders<SA100Return>.Filter.Eq(
                    "_id",
                    ObjectId.Parse(returnId));

                var existingReturn = await _returnformdata
                    .Find(filter)
                    .FirstOrDefaultAsync();

                if (existingReturn == null)
                {
                    return NotFound(new
                    {
                        message = "SA100 Return not found."
                    });
                }

                var update = Builders<SA100Return>.Update.Unset(
                    x => x.SA100);

                var result = await _returnformdata.UpdateOneAsync(
                    filter,
                    update);

                if (result.ModifiedCount == 0)
                {
                    return Ok(new
                    {
                        message = "No data found to delete."
                    });
                }

                return Ok(new
                {
                    message = "Main form data deleted successfully."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An unexpected error occurred while deleting the main form data.",
                    error = ex.Message
                });
            }
        }

        [HttpGet("GetMainFormData/{returnId}")]
        public async Task<IActionResult> GetMainFormData(
    string clientId,
    string returnId)
        {
            try
            {
                if (!ObjectId.TryParse(clientId, out _))
                {
                    return BadRequest(new
                    {
                        message = "Client ID is invalid."
                    });
                }

                if (!ObjectId.TryParse(returnId, out _))
                {
                    return BadRequest(new
                    {
                        message = "Return ID is invalid."
                    });
                }

                var sa100Return = await _returnformdata
                    .Find(Builders<SA100Return>.Filter.Eq(
                        "_id",
                        ObjectId.Parse(returnId)))
                    .FirstOrDefaultAsync();

                if (sa100Return == null)
                {
                    return NotFound(new
                    {
                        message = "SA100 Return not found."
                    });
                }

                return Ok(new
                {
                    message = "Main form data retrieved successfully.",
                    data = sa100Return.SA100
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An unexpected error occurred while retrieving the main form data.",
                    error = ex.Message
                });
            }
        }


        [HttpPost("SaveSA100Field/{returnId}")]
        public async Task<IActionResult> SaveSA100Field(
            string clientId,
            string returnId,
            [FromBody] SA100FieldUpdateDTO request)
        {
            try
            {
                // Validate IDs
                if (!ObjectId.TryParse(clientId, out _) ||
                    !ObjectId.TryParse(returnId, out _))
                {
                    return BadRequest(new
                    {
                        message = "Invalid client ID or return ID."
                    });
                }

                if (request == null ||
                    string.IsNullOrWhiteSpace(request.FieldName))
                {
                    return BadRequest(new
                    {
                        message = "Section and field name are required."
                    });
                }

                if (request.Value < 0)
                {
                    return BadRequest(new
                    {
                        message = "Amount cannot be negative."
                    });
                }
                string fieldPath = $@"SA100.{request.FieldName}";

                //// Allowed fields for each SA100 section
                //var allowedFields = new Dictionary<string, Dictionary<string, string>>
                //{
                //    ["income"] = new Dictionary<string, string>
                //    {
                //        ["ukTaxedInterest"] = "SA100.income.box1",
                //        ["ukUntaxedInterest"] = "SA100.income.box_1",
                //        ["foreignInterest"] = "SA100.income.box3",
                //        ["dividendIncome"] = "SA100.income.box4",
                //        ["statePension"] = "SA100.income.box4_1"
                //    },

                //    ["taxReliefs"] = new Dictionary<string, string>
                //    {
                //        ["Box1"] = "SA100.taxReliefs.box1",
                //        ["Box1_1per"] = "SA100.taxReliefs.box1_1per",
                //        ["Box1_1"] = "SA100.taxReliefs.box1_1",
                //        ["Box2"] = "SA100.taxReliefs.box2",
                //        ["Box3"] = "SA100.taxReliefs.box3",
                //        ["Box4"] = "SA100.taxReliefs.box4",
                //        ["Box5"] = "SA100.taxReliefs.box5",
                //        ["Box6"] = "SA100.taxReliefs.box6",
                //        ["Box7"] = "SA100.taxReliefs.box7",
                //        ["Box13"] = "SA100.taxReliefs.box13"
                //    }
                //};

                //// Validate section
                //if (!allowedFields.TryGetValue(
                //    request.Section,
                //    out var sectionFields))
                //{
                //    return BadRequest(new
                //    {
                //        message = "Invalid SA100 section."
                //    });

                //}

                //// Validate field name
                //if (!sectionFields.TryGetValue(
                //    request.FieldName,
                //    out var fieldPath))
                //{
                //    return BadRequest(new
                //    {
                //        message = "Invalid field name for this section."
                //    });
                //}

                // Find return belonging to the client
                var filter = Builders<SA100Return>.Filter.And(
                    Builders<SA100Return>.Filter.Eq(x => x.Id, returnId),
                    Builders<SA100Return>.Filter.Eq(x => x.ClientId, clientId)
                );

                // Update only the selected field
                var update = Builders<SA100Return>.Update
                    .Set(fieldPath, request.Value);

                var result = await _returnformdata.UpdateOneAsync(
                    filter,
                    update
                );

                if (result.MatchedCount == 0)
                {
                    return NotFound(new
                    {
                        message = "SA100 return not found for this client."
                    });
                }

                return Ok(new
                {
                    message = "SA100 field saved successfully.",
                    fieldName = request.FieldName,
                    value = request.Value
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while saving SA100 data.",
                    error = ex.Message
                });
            }
        }


        [HttpGet("GetAllReturns")]
        public async Task<IActionResult> GetAllReturns(string clientId)
        {
            try
            {
                if (!ObjectId.TryParse(clientId, out _))
                {
                    return BadRequest(new
                    {
                        message = "Client ID is invalid."
                    });
                }

                var filter = Builders<SA100Return>.Filter
                    .Eq(x => x.ClientId, clientId);

                var returns = await _returnformdata
                    .Find(filter)
                    .ToListAsync();

                if (!returns.Any())
                {
                    return NotFound(new
                    {
                        message = "No tax returns found for this client."
                    });
                }

                return Ok(new
                {
                    message = "Tax returns retrieved successfully.",
                    count = returns.Count,
                    data = returns
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while retrieving tax returns.",
                    error = ex.Message
                });
            }
        }

        // Add the SA102 form data to the SA100Return document
        [HttpPost("AddSA102Form/{returnId}")]
        public async Task<IActionResult> AddSA102Form(
    string clientId,
    string returnId,
    [FromBody] SA102Form sa102Form)
        {
            try
            {
                if (!ObjectId.TryParse(clientId, out _) ||
                    !ObjectId.TryParse(returnId, out _))
                {
                    return BadRequest(new
                    {
                        message = "Client ID or Return ID is invalid."
                    });
                }

                if (sa102Form == null)
                {
                    return BadRequest(new
                    {
                        message = "SA102 form data is required."
                    });
                }

                var filter = Builders<SA100Return>.Filter.And(
                    Builders<SA100Return>.Filter.Eq("_id", ObjectId.Parse(returnId)),
                    Builders<SA100Return>.Filter.Eq(r => r.ClientId, clientId),
                    Builders<SA100Return>.Filter.Eq(r => r.SA102, null)
                );

                var update = Builders<SA100Return>.Update
                    .Set(r => r.SA102, sa102Form);

                var result = await _returnformdata.UpdateOneAsync(filter, update);

                if (result.MatchedCount == 0)
                {
                    return NotFound(new
                    {
                        message = "Return not found or SA102 form already exists."
                    });
                }

                return Ok(new
                {
                    message = "SA102 form data added successfully."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An unexpected error occurred while adding SA102 form data.",
                    error = ex.Message
                });
            }
        }

        //write for updated
        [HttpPost("UpdateSA102Form/{returnId}")]
        public async Task<IActionResult> UpdateSA102Form(string clientId, string returnId, [FromBody] SA102Form sa102Form)
        {
            try
            {
                if (!ObjectId.TryParse(clientId, out _) || !ObjectId.TryParse(returnId, out _))
                {
                    return BadRequest(new
                    {
                        message = "Client ID or Return ID is invalid."
                    });
                }
                var filter = Builders<SA100Return>.Filter.Eq("_id", ObjectId.Parse(returnId));
                var update = Builders<SA100Return>.Update.Set(r => r.SA102, sa102Form);
                var result = await _returnformdata.UpdateOneAsync(filter, update);
                if (result.MatchedCount == 0)
                {
                    return NotFound(new
                    {
                        message = "SA100 Return not found."
                    });
                }
                return Ok(new
                {
                    message = "SA102 form data updated successfully."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An unexpected error occurred while updating the SA102 form data.",
                    error = ex.Message
                });
            }
        }

        // Add the SA103S form data to the SA100Return document
        [HttpPost("AddSA103SForm/{returnId}")]
        public async Task<IActionResult> AddSA103SForm(string clientId, string returnId, [FromBody] SA103SForm sa103SForm)
        {
            try
            {
                if (!ObjectId.TryParse(clientId, out _) || !ObjectId.TryParse(returnId, out _))
                {
                    return BadRequest(new
                    {
                        message = "Client ID or Return ID is invalid."
                    });
                }
                var filter = Builders<SA100Return>.Filter.Eq("_id", ObjectId.Parse(returnId));
                var update = Builders<SA100Return>.Update.Set(r => r.SA103, sa103SForm);
                var result = await _returnformdata.UpdateOneAsync(filter, update);
                if (result.MatchedCount == 0)
                {
                    return NotFound(new
                    {
                        message = "SA100 Return not found."
                    });
                }
                return Ok(new
                {
                    message = "SA103S form data added successfully."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An unexpected error occurred while adding the SA103S form data.",
                    error = ex.Message
                });
            }
        }

        // for update SA103S form data
        [HttpPost("UpdateSA103SForm/{returnId}")]
        public async Task<IActionResult> UpdateSA103SForm(string returnId, [FromBody] SA103SForm sa103SForm)
        {
            try
            {
                if (!ObjectId.TryParse(returnId, out _))
                {
                    return BadRequest(new
                    {
                        message = "Return ID is invalid."
                    });
                }
                var filter = Builders<SA100Return>.Filter.Eq("_id", ObjectId.Parse(returnId));
                var update = Builders<SA100Return>.Update.Set(r => r.SA103, sa103SForm);
                var result = await _returnformdata.UpdateOneAsync(filter, update);
                if (result.MatchedCount == 0)
                {
                    return NotFound(new
                    {
                        message = "SA100 Return not found."
                    });
                }
                return Ok(new
                {
                    message = "SA103S form data updated successfully."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An unexpected error occurred while updating the SA103S form data.",
                    error = ex.Message
                });
            }
        }

    }
}    