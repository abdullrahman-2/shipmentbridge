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
    public class CitiesController : ControllerBase
    {
        Icity _city;

        public CitiesController(Icity city)
        {

         _city = city;

        }


        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<DtoCity>>>> Get()
        {
             try
            {
                var data =await _city.getAllCities();

                return Ok(ApiResponse<List<DtoCity>>.SuccessResponse(data));
            }

            catch (Exception ex)
            {

                return StatusCode(500, ApiResponse<List<DtoCity>>.ErrorResponse("GeneralEx", new List<string> { ex.Message }));

            }
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<DtoCity>>> GetById(Guid id)
        {
            try
            {
                var data =await _city.GetById(id);

                return Ok(ApiResponse<DtoCity>.SuccessResponse(data));
            }

            catch (Exception ex)
            {

                return StatusCode(500, ApiResponse<DtoCity>.ErrorResponse("GeneralEx", new List<string> { ex.Message }));

            }
        }


        [HttpGet("GetByCountryId/{id}")]
        public async Task<ActionResult<ApiResponse<DtoCity>>> GetByCountryId(Guid id)
        {
            try
            {
                var data =await _city.getCitiesByCountryId(id);

                return Ok(ApiResponse<List <DtoCity>>.SuccessResponse(data));
            }

            catch (Exception ex)
            {

                return StatusCode(500, ApiResponse<DtoCity>.ErrorResponse("GeneralEx", new List<string> { ex.Message }));

            }
        }



    }
}
