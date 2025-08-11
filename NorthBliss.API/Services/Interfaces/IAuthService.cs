using System.Threading.Tasks;
using NorthBliss.API.DTOs;

namespace NorthBliss.API.Services.Interfaces
{
    public interface IAuthService
    {
        Task<string> RegisterAsync(RegisterDTO model);
        Task<AuthResponseDTO> LoginAsync(LoginDTO model);
    }
}
