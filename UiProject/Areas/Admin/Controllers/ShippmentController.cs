using BussinesLayer.Services;
using BussinesLayer.Services.ManageStatus;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace UiProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class ShippmentController : Controller
    {
        IShipmentQuery _shipment;

        public ShippmentController(IShipmentQuery shipment)
        {


            _shipment = shipment;

        }
        public async Task<IActionResult> List(int currentPage = 1)
        {
            ShippmentStatusEnum? status = ShippmentStatusEnum.created;
          if (User.IsInRole("admin"))
          status = null;
          else if (User.IsInRole("Reviewer"))
              status = ShippmentStatusEnum.created;
          else if (User.IsInRole("Operation"))
              status = ShippmentStatusEnum.Approved;
          else if (User.IsInRole("Operation Manager"))
              status = ShippmentStatusEnum.ReadyForShipment;


            if (currentPage < 1) currentPage = 1;

            var shipments = await _shipment.GetShippmens(currentPage, 10,false,status);
            return View(shipments);
        }
 

        public IActionResult Edit(Guid? id)
        {
            return View();
        }
    }
}
