using BussinesLayer.Dto;
using BussinesLayer.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WebAPI.Models;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountriesController : ControllerBase
    {
        ICountry _country;

        public CountriesController(ICountry country)
        {

          _country = country;
        }


        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<DtoCountry>>>> Get()
        {
             try
            {
                var data =await _country.GetAll();

                return Ok(ApiResponse<List<DtoCountry>>.SuccessResponse(data));
            }

            catch (Exception ex)
            {

                return StatusCode(500, ApiResponse<List<DtoCountry>>.ErrorResponse("GeneralEx", new List<string> { ex.Message }));

            }
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<DtoCountry>>> GetById(Guid id)
        {
            try
            {
                var data =await _country.GetById(id);

                return Ok(ApiResponse<DtoCountry>.SuccessResponse(data));
            }

            catch (Exception ex)
            {

                return StatusCode(500, ApiResponse<DtoCountry>.ErrorResponse("GeneralEx", new List<string> { ex.Message }));

            }
        }


    }
}
