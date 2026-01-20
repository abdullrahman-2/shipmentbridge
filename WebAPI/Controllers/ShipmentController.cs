using BussinesLayer.Contrect;
using BussinesLayer.Dto;
using BussinesLayer.Services;
using BussinesLayer.Services.ManageStatus;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WebAPI.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ShipmentController : ControllerBase
    {
        IShipmentCommands _shipmentCommands;
        IShipmentQuery _shipmentQuery;
        IShipmentStatusFactory _shipmentStatusFactory;

         public ShipmentController(IShipmentCommands shipment  ,IShipmentQuery shipmentQuery, IShipmentStatusFactory shipmentStatusFactory) {
        
            _shipmentCommands = shipment;
             _shipmentStatusFactory = shipmentStatusFactory;
            _shipmentQuery = shipmentQuery;


        }

       
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
             if(id==null)
                return BadRequest( ApiResponse<string>.ErrorResponse("Shipment id is null"));
            var shipment = await _shipmentQuery.GetShippment(id);

            if (shipment == null)
                return BadRequest(ApiResponse<string>.ErrorResponse("Shipment id is null"));

            return Ok(ApiResponse<DtoShippment>.SuccessResponse(shipment, "Shipment retrieved successfully."));

        }


        // POST api/<ShipmentController>
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] DtoShippment data)
        {
            // 1. التحقق من صحة النموذج (Model Validation)
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Where(x => x.Value.Errors.Count > 0)
                    .ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                    );

                // ابعت الـ Dictionary نفسه (errors) مش الـ ToString بتاعه
                return BadRequest(new
                {
                    success = false,
                    errors = errors
                });
            }


            if (data == null)
            {
                 return BadRequest(ApiResponse<string>.ErrorResponse("Shipment data is missing in the request body."));
            }

            try
            {
              await   _shipmentCommands.Create(data);


                
                return Ok(ApiResponse<string>.SuccessResponse("Shipment created successfully."));
                
            }
            catch (Exception ex)
            {
              
                return StatusCode(500, ApiResponse<string>.ErrorResponse($"An unexpected error occurred while creating the shipment. Details: {ex.Message}"));
            }
        }

        [HttpPost("Edit")]  
        public async Task<IActionResult> Edit( DtoShippment data)
        {
             
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Where(x => x.Value.Errors.Count > 0).ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                    );
                return BadRequest(new
                {
                    success = false,
                    errors = errors
                });
            }

            try
            {
              await   _shipmentCommands.Edit(data);

                 return Ok(ApiResponse<string>.SuccessResponse("Shipment updated successfully."));

            }
            catch (Exception ex)
            {
                // ...
                return StatusCode(500, ApiResponse<string>.ErrorResponse($"An unexpected error occurred while updating the shipment. Details: {ex.Message}"));
            }
        }

       


        [HttpPost("ChangeStatus")]
        public async Task<IActionResult> ChangeStatus(DtoShippment data)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Where(x => x.Value.Errors.Count > 0)
                    .ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                    );

                 return BadRequest(new
                {
                    success = false,
                    errors = errors
                });
            }
            try
            {
                var status = (ShippmentStatusEnum) data.CurrentState;

             var result =  await _shipmentStatusFactory.GetShipmentStatusHandler(status);

              await  result.HandleStatusChange(data);
                
                return Ok(ApiResponse<string>.SuccessResponse("Status changed successfully."));
            }
            catch (Exception ex)
            {
                // ...
                return StatusCode(500, ApiResponse<string>.ErrorResponse($"An unexpected error occurred while changing status: {ex.Message}"));
            }
        }

       

    }
}
