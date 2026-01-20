using BussinesLayer.Dto;
using BussinesLayer.Services;
using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using UiProject.Helper;

namespace UiProject.Areas.Admin.Controllers
{
    [Area("admin")]
    [Authorize]
    public class SettingController : Controller
    {
        ISetting _setting;
        public SettingController(ISetting setting ) {
        
            _setting = setting;
        
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> save( DtoSetting data)
        {
            if (!ModelState.IsValid)
            {
                return View("SettingForm", data);
            }

            bool result;
             if (data.id == Guid.Empty || data.id == null)
                result = await _setting.Add(data);
            else
                result = await _setting.Update(data);

            if (result)
            {
                TempData["MessageType"] = (int)MassegSys.SaveSuccess;
                 return RedirectToAction("SettingForm");
            }
            else
            {
                TempData["MessageType"] = (int)MassegSys.SaveFaild;
                return View("SettingForm", data);
            }

        }


       

        public async Task<IActionResult> SettingForm( )
        {
            var settingsList = await _setting.GetAll();

             var singleSetting = settingsList.FirstOrDefault();

            if (singleSetting == null)
            {
                 return View(new DtoSetting());
            }

            return View(singleSetting);
        }
    }
}
