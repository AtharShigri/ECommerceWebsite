using System.Collections.Generic;
using System.Threading.Tasks;
using NorthBliss.API.DTOs;

namespace NorthBliss.API.Services.Interfaces
{
    public interface IOrderService
    {
        Task<List<OrderDTO>> GetOrdersByUserAsync(string userId);
        Task<OrderDTO> PlaceOrderAsync(OrderRequestDTO orderRequest);
        Task<OrderDTO> GetOrderByIdAsync(int orderId);
    }
}
