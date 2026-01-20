using BL.Dtos;
using BussinesLayer.Dto;
using BussinesLayer.Services.PayPalServices;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAPI.Controllers
{
    [Route("api/orders")]  
    [ApiController]
    public class PayPalOrderController : ControllerBase
    {

        IPayPalService _payPalGateway;
        public PayPalOrderController(PaymentFactory payPalGateway)
        {
            _payPalGateway = payPalGateway.CreatePaymentGateway("US");

        }

    

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreatePaymentRequest data)
        {
             var result = await _payPalGateway.CreateOrder(data);
            if (result.Item1==null||!result.Item2)
            {
                return BadRequest("Could not create PayPal order.");
            }
            return Ok(new {id= result.Item1 });

        }

 
        [HttpPost("{orderId}/capture")]
        public async Task<IActionResult> CaptureOrder(string orderId)
        {
             try
            {
                var result = await _payPalGateway.CaptureOrder(orderId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


    }
}
