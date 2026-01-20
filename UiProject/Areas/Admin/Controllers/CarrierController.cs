using BussinesLayer.Dto;
using BussinesLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AppResources;
using System;
using System.Threading.Tasks;

namespace UiProject.Areas.Admin.Controllers
{
    [Authorize]
    [Area("admin")]
    public class CarriersController : Controller
    {
        Icarrier _Carrier;

        public CarriersController(Icarrier carrier)
        {
            _Carrier = carrier;
        }

        public async Task<IActionResult> CarrierList()
        {
            return View(await _Carrier.GetAll());
        }

        public async Task<IActionResult> CarrierForm(Guid? Id)
        {
            var data = new DtoCarrier();
            if (Id != null)
            {
                data = await _Carrier.GetById((Guid)Id);
            }
            return View(data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> save(DtoCarrier data)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View("CarrierForm", data);
                }

                if (data.id == Guid.Empty)
                {
                    await _Carrier.Add(data);
                }
                else
                {
                    await _Carrier.Update(data);
                }

                TempData["MessageType"] = Messages.SaveSuccess;
            }
            catch (Exception ex)
            {
                TempData["MessageType"] = Messages.SaveFailed;
            }
            return RedirectToAction("CarrierList");
        }

        public async Task<IActionResult> Delete(Guid Id)
        {
            try
            {
                await _Carrier.ChangeStatus(Id);
                TempData["MessageType"] = Messages.SaveSuccess;
            }
            catch (Exception ex)
            {
                TempData["MessageType"] = Messages.DeleteFailed;
            }
            return RedirectToAction("CarrierList");
        }
    }
}