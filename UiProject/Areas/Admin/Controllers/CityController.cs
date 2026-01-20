using BussinesLayer.Dto;     // Make sure DtoCity is in this namespace
using BussinesLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using UiProject.Helper; // For MassegSys (assuming this is your helper for messages)

namespace UiProject.Areas.Admin.Controllers
{
    [Authorize]
    [Area("admin")]
    public class CityController : Controller // Changed Controller Name
    {
        Icity _City;
        ICountry _Country;

        public CityController(Icity city, ICountry country)
        {
            _City = city;
            _Country = country;
        }



        public async Task<IActionResult> CityList()
        {
            ViewBag.Contries = await _Country.GetAll();
 
            return View( await _City.getAllCities());
        }


        public async Task<IActionResult> CityForm(Guid? Id)
        {
            ViewBag.Contries = await _Country.GetAll();

            var data = new DtoCity();
            if (Id != null)
            {
                 data = await _City.GetById((Guid)Id);
            }
            return View(data);
        }

         [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> save(DtoCity data)
        {
            try
            {
                if (!ModelState.IsValid)
                {

                    return View("CityForm", data);
                }
             

                if (data.id == Guid.Empty)
                {
                   
                 await   _City.Add(data);
                }
                else
                {
                 await   _City.Update(data);
                }


                TempData["MessageType"] = MassegSys.SaveSuccess;
            }
            catch (Exception ex)
            {

                TempData["MessageType"] = MassegSys.SaveFaild;


            }
            return RedirectToAction("CityList");  
        }

        public async Task<IActionResult> Delete(Guid Id)
        {
            try
            {
               await _City.ChangeStatus(Id);  
                TempData["MessageType"] = MassegSys.DeleteSuccess;
            }
            catch (Exception ex)  
            {
                TempData["MessageType"] = MassegSys.DeleteFaild;
           
            }
            return RedirectToAction("CityList");  
        }
    }
}