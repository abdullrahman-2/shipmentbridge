using System.Security.Claims;
using BussinesLayer.Contrect;
using BussinesLayer.Dto;
using BussinesLayer.Services;
using DataACessing.UserModel;
using Microsoft.AspNetCore.Identity;
using Newtonsoft.Json.Serialization;

namespace UiProject.Services
{
    public class UserService : IUserService
    {
        protected readonly UserManager<ApplicationUser> _userManager;
        protected readonly SignInManager<ApplicationUser> _signInManager;
        protected readonly IHttpContextAccessor _httpContextAccessor;
        protected readonly RefreshTokenRetreval _RefreshTokenRetreval;

        public UserService(UserManager<ApplicationUser> userManager, RefreshTokenRetreval RefreshTokenRetreval, SignInManager<ApplicationUser> signInManager, IHttpContextAccessor httpContextAccessor)
        {


            _signInManager = signInManager;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
            _RefreshTokenRetreval = RefreshTokenRetreval;

        }
        public async Task<UserResultDto> RegisterAsync(UserDto RegisterDto)
        {
            if (RegisterDto.Password != RegisterDto.ConfirmPassword)

            { return new UserResultDto { Success = false, Errors = new[] { "password Dont Much" } }; }

            var user = new ApplicationUser { UserName = RegisterDto.Email, Email = RegisterDto.Email,FirstName = RegisterDto.FirstName,
            LastName = RegisterDto.LastName, Phone = RegisterDto.Phone};
            var result = await _userManager.CreateAsync(user, RegisterDto.Password);

            var roleName = string.IsNullOrEmpty(RegisterDto.Role) ? "User" : RegisterDto.Role;

            var roleResult = await _userManager.AddToRoleAsync(user, roleName);

            if (!roleResult.Succeeded)
            {
                return new UserResultDto { 
               Success = false,
               Errors = roleResult.Errors.Select(e=>e.Description),
               

                };
            
            }

            return new UserResultDto { Success = result.Succeeded, Errors = result.Errors?.Select(e => e.Description) };

        }

        public async Task<UserResultDto> LoginAsync(LoginDto loginDto)
        {
 

            var result = await _signInManager.PasswordSignInAsync(loginDto.Email, loginDto.Password, true, true);

            if (!result.Succeeded)
            { return new UserResultDto { Success = false, Errors = new[] { "Invalid Login" } }; }

            return new UserResultDto { Success = true, Token = "Dummy TokenForNow" };


        }


        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }
        public Guid GetLoggedInUser()
        {
             var UserId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);

            return Guid.Parse(UserId);
        }

        public async Task<UserDto> GetUserByIdAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return null;

            var roles=await  _userManager.GetRolesAsync(user);

            return new UserDto
            {
                id = Guid.Parse(user.Id),
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Phone = user.Phone,
                Role = roles.FirstOrDefault()

            };

        }

        public async Task<UserDto> GetUserByEmail(string userEmail)
        {
            var user = await _userManager.FindByEmailAsync(userEmail);
            if (user == null) return null;

            var roles = await _userManager.GetRolesAsync(user);

            return new UserDto
            {
                id = Guid.Parse(user.Id),
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Phone = user.Phone,
                Role = roles.FirstOrDefault()

            };
        }
    }






}

