using BussinesLayer.Contrect;
using BussinesLayer.Dto;
using BussinesLayer.Services;
using DataACessing.Exceptions;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WebAPI.Models;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShippingPackgingController : ControllerBase
    {
        IPackgingTypes _packgingTypes;
        public ShippingPackgingController(IPackgingTypes packgingTypes)
        {
            _packgingTypes = packgingTypes;
        }
         [HttpGet]
        public async Task<ActionResult<ApiResponse<List<DtoShipingPackging>>>> Get()
        {
            try
            {
                var data =await _packgingTypes.GetAll();

                return Ok(ApiResponse<List<DtoShipingPackging>>.SuccessResponse(data));
            }
         
            catch(Exception ex)
            {
                return StatusCode(500, ApiResponse<List<DtoShipingPackging>>.ErrorResponse
                    ("general exception", new List<string>() { ex.Message }));
            }

        }

         [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<DtoShipingPackging>>> Get(Guid id)
        {
            try
            {
                var data =await _packgingTypes.GetById(id);

                return Ok(ApiResponse<DtoShipingPackging>.SuccessResponse(data));
            }
         
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<DtoShipingPackging>.ErrorResponse
                    ("general exception", new List<string>() { ex.Message }));
            }
        }
    }
}
