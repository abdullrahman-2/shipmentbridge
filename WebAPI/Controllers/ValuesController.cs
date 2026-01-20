using BussinesLayer.Dto;
using BussinesLayer.Services;
 using Microsoft.AspNetCore.Mvc;
using WebAPI.Models;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarriersController : ControllerBase
    {
        Icarrier _cariier;
        public CarriersController(Icarrier carrier)
        {
            _cariier = carrier;
        }
        // GET: api/<countryController>
        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<DtoCarrier>>>> Get()
        {
            try
            {
                var data = await   _cariier.GetAll();

                return Ok(ApiResponse<List<DtoCarrier>>.SuccessResponse(data));
            }
           
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<List<DtoCarrier>>.ErrorResponse
                    ("general exception", new List<string>() { ex.Message }));
            }

        }

        // GET api/<countryController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<DtoCarrier>>> Get(Guid id)
        {
            try
            {
                var data = await   _cariier.GetById(id);

                return Ok(ApiResponse<DtoCarrier>.SuccessResponse(data));
            }
          
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<DtoCarrier>.ErrorResponse
                    ("general exception", new List<string>() { ex.Message }));
            }
        }
    }
}
