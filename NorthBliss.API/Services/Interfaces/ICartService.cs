using System.Collections.Generic;
using System.Threading.Tasks;
using Azure.Core;
using NorthBliss.API.DTOs;
using NorthBliss.API.Models;

namespace NorthBliss.API.Services.Interfaces
{
    public interface ICartService
    {
        Task<List<CartItemDTO>> GetCartItemsAsync(string userId);
        Task<bool> AddToCartAsync(string userId, int productId, int quantity);
        Task<bool> RemoveCartItemAsync(int cartItemId);
        Task<bool> ClearCartAsync(string userId);
        Task<bool> UpdateQuantityAsync(string userId, int productId, int quantity);
    }
}
