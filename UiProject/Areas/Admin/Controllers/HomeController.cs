using BussinesLayer.Contrect;
using BussinesLayer.Services;
using BussinesLayer.Services.ManageStatus;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Threading.Tasks;
using UiProject.Models;

namespace UiProject.Areas.Admin.Controllers
{

    [Authorize]
    [Area("Admin")]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        Icarrier _carrier;
        ICountry _country;
        IShipmentType _shipmentType;
        IShipmentQuery _shipments;
        Icity _Icity;
        IPackgingTypes _packgingTypes;

        public HomeController( ILogger<HomeController> logger, Icarrier carrier, ICountry country,
              IShipmentType shipmentType,
        IShipmentQuery shipments,
        Icity Icity,
        IPackgingTypes packgingTypes
            
            )
        {
            _logger = logger;
            _carrier = carrier;
            _country = country;
            _Icity = Icity;
            _shipments = shipments;
            _shipmentType = shipmentType;
            _packgingTypes = packgingTypes;

        }

        public async Task<IActionResult> Dashbord()
        {
            // 1. Carriers Count
            var carriers = await _carrier.GetAll();
            ViewBag.CarriersCount = carriers.Count;

            // 2. Countries Count
            var countries = await _country.GetAll();
            ViewBag.CountriesCount = countries.Count;

            // 3. Cities Count
            var cities = await _Icity.GetAll();
            ViewBag.CitiesCount = cities.Count;

            // 4. Shipment Types Count
            var types = await _shipmentType.GetAll();
            ViewBag.ShipmentTypesCount = types.Count;

            // 5. Total Shipments
            var allShipments = await _shipments.GetAll();
            ViewBag.ShipmentsCount = allShipments.Count;

            // 6. Shipment Packaging (?? ????? ????? ???)
            var packg = await _packgingTypes.GetAll();
            ViewBag.packgCount = packg.Count;

            return View();
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
