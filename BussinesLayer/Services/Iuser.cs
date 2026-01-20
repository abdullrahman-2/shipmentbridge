using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BussinesLayer.Dto;
using DataACessing.UserModel;
using Microsoft.AspNetCore.Identity;

namespace BussinesLayer.Contrect
{
    public interface IUserService
    {
        // Logs in a user
        Task<UserResultDto> LoginAsync(LoginDto loginDto);

        // Registers a new user
        Task<UserResultDto> RegisterAsync(UserDto RegisterDto);

        // Gets a user by their ID
        Task<UserDto> GetUserByIdAsync(string userId);
        Task<UserDto> GetUserByEmail(string userEmail);
        // Gets all users
        Guid GetLoggedInUser(); // Using IQueryable for potential further filtering/pagination

        // Logs out the current user
        Task LogoutAsync();

      
    }
}