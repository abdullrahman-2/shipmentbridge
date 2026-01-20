using BussinesLayer.Services;
using BussinesLayer.Services.ManageStatus;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WebAPI.Models;

namespace UiProject.Controllers
{
   
    [Authorize]
    public class ShipmentController : Controller
    {
        IShipmentQuery _shipment;

        public ShipmentController(IShipmentQuery shipment) {
        
        
            _shipment = shipment;

        }

        public IActionResult Create()
        {
            return View();
        }
        public IActionResult Edit(Guid ShipmentId)
        {


            return View();
        }

        public IActionResult Show(Guid ShipmentId)
        {


            return View();
        }

        public async Task<IActionResult> List(  int currentPage = 1)
        {
            
            if (currentPage < 1) currentPage = 1;

            var shipments = await _shipment.GetShippmens(currentPage, 10,true,null);
            return View(shipments);
        }

        public async Task<IActionResult> Delete(Guid ShipmentId)
        {
            

            await    _shipment.ChangeStatus(ShipmentId);
             return Redirect("List");
          
        }



    }
}
