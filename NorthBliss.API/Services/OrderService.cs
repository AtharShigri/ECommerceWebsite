using NorthBliss.API.Data;
using NorthBliss.API.DTOs;
using NorthBliss.API.Models;
using NorthBliss.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
public class OrderService : IOrderService
{
    private readonly NorthBlissDBContext _context;

    public OrderService(NorthBlissDBContext context)
    {
        _context = context;
    }

    public async Task<List<OrderDTO>> GetOrdersByUserAsync(string userId)
    {
        return await _context.Orders
            .Where(o => o.UserId == userId)
            .Include(o => o.User)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .Select(o => new OrderDTO
            {
                OrderId = o.OrderId,
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                UserEmail = o.User.Email,
                Items = o.OrderItems.Select(oi => new OrderItemDTO
                {
                    ProductId = oi.ProductId,
                    ProductName = oi.Product.Name,
                    Quantity = oi.Quantity,
                    PriceAtPurchase = oi.PriceAtPurchase,
                    ImageUrl = oi.Product.ImageUrl,

                }).ToList()
            })
            .ToListAsync();
    }

    public async Task<OrderDTO> GetOrderByIdAsync(int orderId)
    {
        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .Include(o => o.User)
            .FirstOrDefaultAsync(o => o.OrderId == orderId);

        if (order == null) return null;

        return new OrderDTO
        {
            OrderId = order.OrderId,
            OrderDate = order.OrderDate,
            TotalAmount = order.TotalAmount,
            UserEmail = order.User.Email,
            Items = order.OrderItems.Select(oi => new OrderItemDTO
            {
                ProductId = oi.ProductId,
                ProductName = oi.Product.Name,
                Quantity = oi.Quantity,
                ImageUrl = oi.Product.ImageUrl,
                PriceAtPurchase = oi.PriceAtPurchase
            }).ToList()
        };
    }

    public async Task<OrderDTO> PlaceOrderAsync(OrderRequestDTO request)
    {
        var cartItems = await _context.CartItems
            .Where(c => c.UserId == request.UserId)
            .Include(c => c.Product)
            .ToListAsync();

        if (!cartItems.Any()) return null;

        var orderItems = cartItems.Select(c => new OrderItem
        {
            ProductId = c.ProductId,
            Quantity = c.Quantity,
            PriceAtPurchase = c.Product.Price,
        }).ToList();

        var totalAmount = orderItems.Sum(oi => oi.PriceAtPurchase * oi.Quantity);

        var order = new Order
        {
            UserId = request.UserId,
            OrderDate = DateTime.UtcNow,
            TotalAmount = totalAmount,
            OrderItems = orderItems
        };

        _context.Orders.Add(order);
        _context.CartItems.RemoveRange(cartItems);
        await _context.SaveChangesAsync();

        return await GetOrderByIdAsync(order.OrderId);
    }
}
