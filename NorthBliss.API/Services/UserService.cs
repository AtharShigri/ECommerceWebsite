using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using NorthBliss.API.DTOs;
using NorthBliss.API.Models;
using NorthBliss.API.Services.Interfaces;

namespace NorthBliss.API.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<User> _userManager;

        public UserService(UserManager<User> userManager)
        {
            _userManager = userManager;
        }

        public async Task<UserDTO> GetUserByIdAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return null;

            return new UserDTO
            {
                Id = user.Id,
                Email = user.Email,
                FullName = user.FullName
            };
        }

        public async Task<UserDTO> UpdateUserProfileAsync(string userId, UserDTO updatedUser)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return null;

            user.FullName = updatedUser.FullName;
            user.Email = updatedUser.Email;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded) return null;

            return new UserDTO
            {
                Id = user.Id,
                Email = user.Email,
                FullName = user.FullName
            };
        }
    }
}
