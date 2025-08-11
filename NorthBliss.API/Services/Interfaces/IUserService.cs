using System.Threading.Tasks;
using NorthBliss.API.DTOs;

namespace NorthBliss.API.Services.Interfaces
{
    public interface IUserService
    {
        Task<UserDTO> GetUserByIdAsync(string userId);
        Task<UserDTO> UpdateUserProfileAsync(string userId, UserDTO updatedUser);
    }
}
