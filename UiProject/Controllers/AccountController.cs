using BussinesLayer.Contrect;
using BussinesLayer.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using UiProject.Services;
using WebAPI.Models;
namespace UiProject.Controllers
{
  

    public class AccountController : Controller
    {
        IUserService _userService;
        GenericApiClient _genericApiClient;

        public AccountController(IUserService userService , GenericApiClient genericApiClient)
        {
            _userService = userService;
            _genericApiClient = genericApiClient;

        }

        public IActionResult LoginPage()
        {

            return View( );
        }

        public async Task<IActionResult> Logout()
        {
           await _userService.LogoutAsync();
            return RedirectToAction("LoginPage");
        }

        public IActionResult RegisterPage()
        {

            return View( );
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(UserDto user)
        {
            if(!ModelState.IsValid)
                return RedirectToAction("RegisterPage", user);
         var result = await  _userService.RegisterAsync(user);
            if (result.Success)
            
                return RedirectToRoute(new {   controller = "Account", action = "LoginPage" });

           


            return View();
        }


        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginDto userDto)
        {
            if (!ModelState.IsValid)
         return View("LoginPage", userDto);

            var result = await _userService.LoginAsync(userDto);

            if (result.Success)
            {
               ApiModel resultApi = await _genericApiClient.PostAsync <ApiModel>("api/auth/login", userDto);

                if (resultApi == null)
                { ModelState.AddModelError(string.Empty, "api error");
                    return View("LoginPage");
                }
                
                var accessToken = resultApi?.AccessToken.ToString();

                if (string.IsNullOrEmpty(accessToken)) {
                    ModelState.AddModelError(string.Empty, "invalid Login");
                    return View("LoginPage");

                }

                Response.Cookies.Append("AccessToken", accessToken, new CookieOptions
                {

                    HttpOnly = false,
                    Secure = true,
                    Expires = DateTime.UtcNow.AddMinutes(15)

                });

                Response.Cookies.Append("RefreshToken",resultApi?.RefreshToken, new CookieOptions
                {

                    HttpOnly = true,
                    Secure = true,
                    Expires = DateTime.UtcNow.AddDays(7)

                });
                

            }

            var dbUser = await _userService.GetUserByEmail(userDto.Email);

            if (dbUser==null)
                return RedirectToRoute(new { controller = "Account", action = "AccessDenide" });

            if (dbUser.Role.ToLower() == "admin")
            return RedirectToRoute(new { area = "Admin", controller = "Home", action = "Dashbord" });
            else
                return RedirectToRoute(new {   controller = "Home", action = "Index" });

        }



        public IActionResult AccessDenide()
        {
            return View();
        }
    }
}
