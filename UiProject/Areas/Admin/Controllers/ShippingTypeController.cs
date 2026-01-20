using BussinesLayer.Dto;
using BussinesLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Threading.Tasks;
using UiProject.Helper;

namespace UiProject.Areas.Admin.Controllers
{
    [Authorize]

    [Area("admin")]

    public class ShippingTypeController : Controller
    {
        IShipmentType _shipmentType;
        public ShippingTypeController(IShipmentType shipmentType) {
        
            _shipmentType = shipmentType;
        
        }
        public async Task<IActionResult> ShipmentTypeList()
        {
            
            return View(await _shipmentType.GetAll());
        }

        public async Task<IActionResult> ShippingTypeForm(Guid? ShippingTypeId) {

            var data = new DtoShippingType();
            if (ShippingTypeId != null) {

                data =await _shipmentType.GetById((Guid)ShippingTypeId);
            
            }


        return View(data);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]

        public  async Task<IActionResult> save(DtoShippingType date) {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View("ShippingTypeForm", date);

                }
                if (date.id == Guid.Empty)
                {
                   await _shipmentType.Add(date);

                }
                else
                {
                  await  _shipmentType.Update(date);
                }
                TempData["MessageType"] = MassegSys.SaveSuccess;

            }
            catch {
                TempData["MessageType"] = MassegSys.SaveFaild;
            }
            return RedirectToAction("ShipmentTypeList",date);
          

        } 

        public IActionResult Delete(Guid ShippingTypeId) {
            try {
                _shipmentType.ChangeStatus(ShippingTypeId);
                TempData["MessageType"] = MassegSys.DeleteSuccess;
            }
            catch {

                TempData["MessageType"] = MassegSys.DeleteFaild;
            }
  
            return RedirectToAction("ShipmentTypeList");
        }

    }
}
