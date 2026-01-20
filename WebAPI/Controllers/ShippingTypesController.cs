using BussinesLayer.Dto;
using BussinesLayer.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShippingTypesController : ControllerBase
    {
        IShipmentType _shipmentType;
        public ShippingTypesController( IShipmentType shipmentType ) {
        
            _shipmentType = shipmentType;
        }


        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<DtoShippingType>>>> Get()
        {
            try
            {
                var data =await  _shipmentType.GetAll();

                return Ok (ApiResponse<List<DtoShippingType>>.SuccessResponse(data));
            }

            catch (Exception ex) { 
            
                return StatusCode(500, ApiResponse<List<DtoShippingType>>.ErrorResponse("GeneralEx",new List<string> {ex.Message }));
            
            }
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<DtoShippingType>>>GetById(Guid id)
        {
            try
            {
                var data =await  _shipmentType.GetById(id);

                return Ok(ApiResponse<DtoShippingType>.SuccessResponse(data));
            }

            catch (Exception ex)
            {

                return StatusCode(500, ApiResponse<DtoShippingType>.ErrorResponse("GeneralEx", new List<string> { ex.Message }));

            }
        }


    }
}
