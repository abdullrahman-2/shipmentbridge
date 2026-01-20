using BussinesLayer.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace UiProject.Controllers
{
    public class SettingController : Controller
    {
        ISetting _setting;

        public SettingController(ISetting setting)
        {
            _setting = setting;
        }

        public async Task<IActionResult> AboutUs()
        {
            var setting = await _setting.GetAll();

            return View(setting.FirstOrDefault());
        }
    }
}
