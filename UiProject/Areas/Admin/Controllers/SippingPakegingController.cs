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
    public class ShippingPackegingController : Controller
    {
        IPackgingTypes _packgingTypes;

        public ShippingPackegingController(IPackgingTypes packgingTypes)
        {
            _packgingTypes = packgingTypes;
        }

        public async Task<IActionResult> packgingTypesList()
        {
            return View(await _packgingTypes.GetAll());
        }

        public async Task<IActionResult> packgingTypesForm(Guid? Id)
        {
            var data = new DtoShipingPackging();
            if (Id != null)
            {
                data = await _packgingTypes.GetById((Guid)Id);
            }
            return View(data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> save(DtoShipingPackging data)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View("packgingTypesForm", data);
                }

                if (data.id == Guid.Empty)
                {
                    await _packgingTypes.Add(data);
                }
                else
                {
                    await _packgingTypes.Update(data);
                }

                TempData["MessageType"] = Messages.SaveSuccess;
            }
            catch (Exception ex)
            {
                TempData["MessageType"] = Messages.SaveFailed;
            }
            return RedirectToAction("packgingTypesList");
        }

        public async Task<IActionResult> Delete(Guid Id)
        {
            try
            {
                await _packgingTypes.ChangeStatus(Id);
                TempData["MessageType"] = Messages.SaveSuccess;
            }
            catch (Exception ex)
            {
                TempData["MessageType"] = Messages.DeleteFailed;
            }
            return RedirectToAction("packgingTypesList");
        }
    }
}