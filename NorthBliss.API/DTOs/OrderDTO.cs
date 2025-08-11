namespace NorthBliss.API.DTOs
{
    public class OrderItemDTO
    {
        public int OrderItemId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal PriceAtPurchase { get; set; }
        public string ImageUrl { get; set; }  

    }

    public class OrderDTO
    {
        public int OrderId { get; set; }
        public string UserEmail { get; set; }
        public DateTime? OrderDate { get; set; }
        public List<OrderItemDTO> Items { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class OrderRequestDTO
    {
        public List<int> CartItemIds { get; set; }
        public string UserId { get; set; }
    }

}
