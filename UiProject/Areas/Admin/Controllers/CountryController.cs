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

    public class CountryController : Controller
    {
        ICountry _Country;
        public CountryController(ICountry country) {
        
            _Country = country;
        
        }
        public async Task<IActionResult> CountryList()
        {
            
            return View(await _Country.GetAll());
        }

        public async Task<IActionResult> CountryForm(Guid? Id) {
            var data = new DtoCountry();
            if (Id != null) {

                data = await _Country.GetById((Guid)Id);
            
            }


        return View(data);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public  async Task<IActionResult> save(DtoCountry date) {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View("CountryForm", date);

                }
                if (date.id == Guid.Empty)
                {
                 await   _Country.Add(date);

                }
                else
                {
                   await _Country.Update(date);
                }
                TempData["MessageType"] = MassegSys.SaveSuccess;

            }
            catch {
                TempData["MessageType"] = MassegSys.SaveFaild;
            }
            return RedirectToAction("CountryList", date);
          

        } 

        public IActionResult Delete(Guid Id) {
            try {
                _Country.ChangeStatus(Id);
                TempData["MessageType"] = MassegSys.DeleteSuccess;
            }
            catch {

                TempData["MessageType"] = MassegSys.DeleteFaild;
            }
  
            return RedirectToAction("CountryList");
        }

    }
}
