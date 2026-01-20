using System.Diagnostics;
using BussinesLayer.Contrect;
using BussinesLayer.Services;
using Microsoft.AspNetCore.Mvc;
using UiProject.Models;
 
namespace UiProject.Controllers
{
    public class HomeController : Controller
    {
        

        private readonly ILogger<HomeController> _logger;  
        IShipmentType _shipmentType;
        IShipmentCommands _shipmentCommands;

        public HomeController(ILogger<HomeController> logger, IShipmentType shipmentType, IShipmentCommands shipmentCommands)
        {
            _shipmentType = shipmentType;
            _logger = logger;
            _shipmentCommands = shipmentCommands;
        }

        public IActionResult Index()
        {
            _shipmentType.GetAll();
            return View();
        }

        public async Task<IActionResult> PayPal(Guid orderId)
        {
            var data = await _shipmentCommands.GetById(orderId);

            return View(data);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}