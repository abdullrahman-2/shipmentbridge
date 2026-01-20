using BussinesLayer.Dto;
using BussinesLayer.Services;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WebAPI.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarrierController : ControllerBase
    {
        Icarrier _carrier;
        public CarrierController(Icarrier icarrier ) { 
        
            _carrier = icarrier;
        
        }


        [HttpGet]
        public async Task<IActionResult> Get()
        {
           
            try
            {
                var data =await _carrier.GetAll();

                return   Ok(ApiResponse<List<DtoCarrier>>.SuccessResponse(data));
            }

            catch (Exception ex)
            {

                return StatusCode(500, ApiResponse<List<DtoCarrier>>.ErrorResponse("GeneralEx", new List<string> { ex.Message }));

            }
        }

        // GET api/<CarriersController>/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            try
            {
                var data =await _carrier.GetById(id);

                return Ok(ApiResponse<DtoCarrier>.SuccessResponse(data));
            }

            catch (Exception ex)
            {

                return StatusCode(500, ApiResponse<DtoCarrier>.ErrorResponse("GeneralEx", new List<string> { ex.Message }));

            }
        }



       
    }
}
